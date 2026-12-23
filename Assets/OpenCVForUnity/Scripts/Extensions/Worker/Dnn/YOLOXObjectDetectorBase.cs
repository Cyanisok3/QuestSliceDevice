#if !UNITY_WSA_10_0

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.DnnModule;
using OpenCVForUnity.Extensions.Worker.DataStruct;
using OpenCVForUnity.Extensions.Worker.Utils;
using OpenCVForUnity.ImgprocModule;

namespace OpenCVForUnity.Extensions.Worker.DnnModule
{
    /// <summary>
    /// Shared YOLOX object-detection algorithm implementation for any <see cref="IDnnInferenceNet"/> backend.
    /// </summary>
    /// <typeparam name="TNet">Inference engine type.</typeparam>
    /// <remarks>
    /// <para>
    /// Referring to:
    /// https://github.com/opencv/opencv_zoo/tree/master/models/object_detection_yolox
    /// https://github.com/Megvii-BaseDetection/YOLOX
    /// https://github.com/Megvii-BaseDetection/YOLOX/tree/main/demo/ONNXRuntime
    /// </para>
    /// </remarks>
    public abstract class YOLOXObjectDetectorBase<TNet> : DnnInferenceWorkerBase
        where TNet : IDnnInferenceNet
    {
        // Enums
        public enum NMSStrategy
        {
            /// <summary>
            /// Performs NMS ignoring class information (class-agnostic).
            /// </summary>
            ClassAgnostic,

            /// <summary>
            /// Performs NMS with OpenCV's NMSBoxesBatched, where multi-class boxes may still suppress each other
            /// if their IoU is high, as suppression is not strictly class-wise.
            /// </summary>
            OpenCVNMSBoxesBatched,

            /// <summary>
            /// Performs NMS separately for each class (YOLO style).
            /// </summary>
            ClassWise
        }

        // Constants
#if UNITY_6000_5_OR_NEWER
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
        protected static readonly int[] STRIDES = new int[] { 8, 16, 32 };
#if UNITY_6000_5_OR_NEWER
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
        protected static readonly Scalar SCALAR_WHITE = new Scalar(255, 255, 255, 255);
#if UNITY_6000_5_OR_NEWER
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
        protected static readonly Scalar SCALAR_114 = new Scalar(114, 114, 114, 114);
#if UNITY_6000_5_OR_NEWER
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
        protected static readonly Scalar SCALAR_0 = new Scalar(0, 0, 0, 0);
#if UNITY_6000_5_OR_NEWER
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
        protected static readonly Scalar[] SCALAR_PALETTE = new Scalar[]
        {
            new(255, 56, 56, 255),
            new(255, 157, 151, 255),
            new(255, 112, 31, 255),
            new(255, 178, 29, 255),
            new(207, 210, 49, 255),
            new(72, 249, 10, 255),
            new(146, 204, 23, 255),
            new(61, 219, 134, 255),
            new(26, 147, 52, 255),
            new(0, 212, 187, 255),
            new(44, 153, 168, 255),
            new(0, 194, 255, 255),
            new(52, 69, 147, 255),
            new(100, 115, 255, 255),
            new(0, 24, 236, 255),
            new(132, 56, 255, 255),
            new(82, 0, 133, 255),
            new(203, 56, 255, 255),
            new(255, 149, 200, 255),
            new(255, 55, 199, 255)
        };
        protected const int BOUNDING_BOX_COLUMNS = 4;
        protected const int DETECTION_RESULT_COLUMNS = 6;
        protected const int DETECTION_BOX_START_INDEX = 0;
        protected const int DETECTION_CONFIDENCE_INDEX = 4;
        protected const int DETECTION_CLASS_ID_INDEX = 5;

        // Protected Fields
        protected Size _inputSize;
        protected float _confThreshold;
        protected float _nmsThreshold;
        protected int _topK;
        protected int _numClasses = 80;
        protected TNet _objectDetectionNet;
        /// <summary>Output layer names for inference. Cached to avoid calling <c>GetUnconnectedOutLayersNames()</c> every frame.</summary>
        protected List<string> _cachedUnconnectedOutLayersNames;
        /// <summary>Reusable list for <see cref="IDnnInferenceNet.Forward"/> outputs.</summary>
        protected readonly List<Mat> _forwardOutputList = new List<Mat>();
        protected readonly StringBuilder _visualizeLabelBuilder = new StringBuilder(64);
        protected List<string> _classNames;
        protected Mat _grids;
        protected Mat _expandedStrides;
        protected Mat _paddedImg;
        protected Mat _preNMS_Nx6;
        protected Mat _preNMS_box_xywh;
        protected MatOfRect2d _nms_boxes;
        protected MatOfFloat _nms_confidences;
        protected MatOfInt _nms_classIds;
        protected Mat _output0Buffer;

        // Public Properties
        /// <summary>
        /// Gets or sets the NMS strategy to use for object detection.
        /// </summary>
        public NMSStrategy SelectedNMSStrategy { get; set; } = NMSStrategy.ClassWise;

        // Public Methods
        /// <summary>
        /// Visualizes detection result on the input image.
        /// </summary>
        /// <param name="image">The input image to draw on.</param>
        /// <param name="result">The result Mat returned by Detect method.</param>
        /// <param name="printResult">Whether to print result to console.</param>
        /// <param name="isRGB">Whether the image is in RGB format (vs BGR).</param>
        public override void Visualize(Mat image, Mat result, bool printResult = false, bool isRGB = false)
        {
            ThrowIfDisposed();

            image?.ThrowIfDisposed();
            result?.ThrowIfDisposed();
            if (result.empty())
            {
                return;
            }

            if (result.cols() < DETECTION_RESULT_COLUMNS)
            {
                throw new ArgumentException("Invalid result matrix. It must have at least 6 columns.");
            }

            ReadOnlySpan<ObjectDetectionData> data = ToStructuredDataAsSpan(result);

            int[] baseLine = new int[1];

            for (int i = 0; i < data.Length; i++)
            {
                ref readonly var d = ref data[i];
                float left = d.X1;
                float top = d.Y1;
                float right = d.X2;
                float bottom = d.Y2;
                float conf = d.Confidence;
                int classId = d.ClassId;

                var c = SCALAR_PALETTE[classId % SCALAR_PALETTE.Length].ToValueTuple();
                var color = isRGB ? c : (c.v2, c.v1, c.v0, c.v3);

                Imgproc.rectangle(image, (left, top), (right, bottom), color, 2);

                _visualizeLabelBuilder.Clear();
                _visualizeLabelBuilder.Append(GetClassLabel(classId)).Append(", ");
                _visualizeLabelBuilder.Append(conf.ToString("F2"));
                string label = _visualizeLabelBuilder.ToString();

                var labelSize = Imgproc.getTextSizeAsValueTuple(label, Imgproc.FONT_HERSHEY_SIMPLEX, 0.5, 1, baseLine);

                top = Math.Max(top, (float)labelSize.height);
                Imgproc.rectangle(image, (left, top - labelSize.height),
                    (left + labelSize.width, top + baseLine[0]), color, Core.FILLED);
                Imgproc.putText(image, label, (left, top), Imgproc.FONT_HERSHEY_SIMPLEX, 0.5, SCALAR_WHITE.ToValueTuple(), 1, Imgproc.LINE_AA);
            }

            if (printResult)
            {
                StringBuilder sb = new StringBuilder(512);

                for (int i = 0; i < data.Length; ++i)
                {
                    ref readonly var d = ref data[i];
                    sb.AppendFormat("-----------object {0}-----------", i + 1);
                    sb.AppendLine();
                    sb.Append("Class: ").Append(GetClassLabel(d.ClassId));
                    sb.AppendLine();
                    sb.AppendFormat("Confidence: {0:F4}", d.Confidence);
                    sb.AppendLine();
                    sb.AppendFormat("Box: ({0:F3}, {1:F3}, {2:F3}, {3:F3})", d.X1, d.Y1, d.X2, d.Y2);
                    sb.AppendLine();
                }

                EngineLog.Log(sb.ToString());
            }
        }

        /// <summary>
        /// Detects objects in the input image.
        /// </summary>
        /// <remarks>
        /// This is a specialized method for object detection that:
        /// - Takes a single BGR image as input
        /// - Returns a Mat containing detection result (6 columns per detection)
        ///
        /// The returned Mat format:
        /// - Each row represents one detection
        /// - Columns: [x1, y1, x2, y2, confidence, classId]
        /// - Use ToStructuredData() or ToStructuredDataAsSpan() to convert to a more convenient format
        ///
        /// Output options:
        /// - useCopyOutput = false (default): Returns a reference to internal buffer (faster but unsafe across executions)
        /// - useCopyOutput = true: Returns a new copy of the result (thread-safe but slightly slower)
        ///
        /// For better performance in async scenarios, use <see cref="DetectAsync(Mat, CancellationToken)"/>.
        /// </remarks>
        /// <param name="image">Input image in BGR format.</param>
        /// <param name="useCopyOutput">Whether to return a copy of the output (true) or a reference (false).</param>
        /// <returns>A Mat containing detection result. The caller is responsible for disposing this Mat.</returns>
        public virtual Mat Detect(Mat image, bool useCopyOutput = false)
        {
            Execute(image);
            return useCopyOutput ? CopyOutput() : PeekOutput();
        }

        /// <summary>
        /// Detects objects in the input image asynchronously.
        /// </summary>
        /// <remarks>
        /// This is a specialized async method for object detection that:
        /// - Takes a single BGR image as input
        /// - Returns a Mat containing detection result (6 columns per detection)
        ///
        /// The returned Mat format:
        /// - Each row represents one detection
        /// - Columns: [x1, y1, x2, y2, confidence, classId]
        /// - Use ToStructuredData() or ToStructuredDataAsSpan() to convert to a more convenient format
        ///
        /// Only one detection operation can run at a time.
        ///
        /// The default implementation schedules synchronous inference on a background thread.
        /// Derived types may override asynchronous inference when a backend-specific async API is available.
        /// </remarks>
        /// <param name="image">Input image in BGR format.</param>
        /// <param name="cancellationToken">Optional token to cancel the operation.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a Mat with detection result. The caller is responsible for disposing this Mat.</returns>
        public virtual async Task<Mat> DetectAsync(Mat image, CancellationToken cancellationToken = default)
        {
            await ExecuteAsync(image, cancellationToken);
            return CopyOutput(); // Always create copy for async safety
        }

        /// <summary>
        /// Detects objects in the input image asynchronously.
        /// </summary>
        /// <remarks>
        /// <c>@deprecated</c> Use <see cref="DetectAsync(Mat, CancellationToken)"/>.
        /// </remarks>
        [Obsolete("Use DetectAsync(). DetectTaskAsync() is obsolete.")]
        public virtual Task<Mat> DetectTaskAsync(Mat image, CancellationToken cancellationToken = default) =>
            DetectAsync(image, cancellationToken);

        /// <summary>
        /// Converts the detection result matrix to an array of ObjectDetectionData structures.
        /// </summary>
        /// <param name="result">Detection result matrix from Detect method.</param>
        /// <returns>Array of ObjectDetectionData structures containing object detection information.</returns>
        public virtual ObjectDetectionData[] ToStructuredData(Mat result)
        {
            ThrowIfDisposed();

            result?.ThrowIfDisposed();
            if (result.empty())
            {
                return new ObjectDetectionData[0];
            }

            if (result.cols() < DETECTION_RESULT_COLUMNS)
            {
                throw new ArgumentException("Invalid result matrix. It must have at least 6 columns.");
            }

            var dst = new ObjectDetectionData[result.rows()];
            MatBufferUtils.CopyFromMat(result, dst);

            return dst;
        }

        /// <summary>
        /// Converts the detection result matrix to a span of ObjectDetectionData structures.
        /// </summary>
        /// <param name="result">Detection result matrix from Detect method.</param>
        /// <returns>Span of ObjectDetectionData structures containing object detection information.</returns>
        public virtual Span<ObjectDetectionData> ToStructuredDataAsSpan(Mat result)
        {
            ThrowIfDisposed();

            result?.ThrowIfDisposed();
            if (result.empty())
            {
                return Span<ObjectDetectionData>.Empty;
            }

            if (result.cols() < DETECTION_RESULT_COLUMNS)
            {
                throw new ArgumentException("Invalid result matrix. It must have at least 6 columns.");
            }

            if (!result.isContinuous())
            {
                throw new ArgumentException("result is not continuous.");
            }

            return result.AsSpan<ObjectDetectionData>();
        }

        /// <summary>
        /// Gets the class label for the given class ID.
        /// </summary>
        /// <param name="id">Class ID.</param>
        /// <returns>Class label string. Returns the ID as string if no label is found.</returns>
        public virtual string GetClassLabel(float id)
        {
            ThrowIfDisposed();

            return ClassLabelUtils.GetClassLabel(id, _classNames);
        }

        /// <summary>
        /// Gets all class labels.
        /// </summary>
        /// <returns>Array of class label strings.</returns>
        public virtual string[] GetClassLabels()
        {
            ThrowIfDisposed();

            return _classNames.ToArray();
        }

        // Protected Methods
        /// <summary>
        /// Initializes shared YOLOX state after the inference network has been constructed by a derived type.
        /// </summary>
        protected void InitializeYOLOXCore(
            TNet objectDetectionNet,
            List<string> cachedUnconnectedOutLayersNames,
            string classesFilepath,
            Size inputSize,
            float confThreshold,
            float nmsThreshold,
            int topK)
        {
            _objectDetectionNet = objectDetectionNet ?? throw new ArgumentNullException(nameof(objectDetectionNet));
            _cachedUnconnectedOutLayersNames = cachedUnconnectedOutLayersNames
                ?? throw new ArgumentNullException(nameof(cachedUnconnectedOutLayersNames));

            _inputSize = new Size(inputSize.width > 0 ? inputSize.width : 416, inputSize.height > 0 ? inputSize.height : 416);
            _confThreshold = Math.Clamp(confThreshold, 0f, 1f);
            _nmsThreshold = Math.Clamp(nmsThreshold, 0f, 1f);
            _topK = Math.Max(1, topK);

            _output0Buffer = new Mat(_topK, DETECTION_RESULT_COLUMNS, CvType.CV_32FC1);

            if (!string.IsNullOrEmpty(classesFilepath))
            {
                _classNames = ReadClassNames(classesFilepath);
                _numClasses = _classNames.Count;
            }
            else
            {
                _classNames = new List<string>();
            }

            GenerateAnchors(out _grids, out _expandedStrides);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="YOLOXObjectDetectorBase{TNet}"/> class.
        /// </summary>
        /// <param name="dnnBackend">Inference backend discriminator.</param>
        /// <param name="dnnTarget">Inference target discriminator.</param>
        /// <param name="dnnEngine">OpenCV <c>ENGINE_*</c> constant used when loading the model (default: <c>ENGINE_AUTO</c>).</param>
        protected YOLOXObjectDetectorBase(int dnnBackend, int dnnTarget, int dnnEngine = Dnn.ENGINE_AUTO)
            : base(dnnBackend, dnnTarget, dnnEngine)
        {
        }

        /// <summary>
        /// Validates <paramref name="inputs"/> and returns the single BGR image at index 0.
        /// </summary>
        /// <param name="inputs">Input array containing a BGR image Mat at index 0.</param>
        /// <returns>The validated BGR image Mat.</returns>
        protected static Mat GetValidatedSingleBgrInput(Mat[] inputs)
        {
            if (inputs == null || inputs.Length < 1)
            {
                throw new ArgumentNullException(nameof(inputs), "Inputs cannot be null or have less than 1 elements.");
            }

            if (inputs[0] == null)
            {
                throw new ArgumentNullException(nameof(inputs), "inputs[0] cannot be null.");
            }

            Mat image = inputs[0];

            image.ThrowIfDisposed();
            if (image.channels() != 3)
            {
                throw new ArgumentException("The input image must be in BGR format.");
            }

            return image;
        }

        /// <inheritdoc cref="OpenCVForUnity.Extensions.Worker.ProcessingWorkerBase"/>
        protected override Mat[] RunCoreProcessing(Mat[] inputs)
        {
            ThrowIfDisposed();

            Mat image = GetValidatedSingleBgrInput(inputs);

            using (Mat inputBlob = PreProcess(image))
            {
                _forwardOutputList.Clear();
                _objectDetectionNet.SetInput(inputBlob);
                _objectDetectionNet.Forward(_forwardOutputList, _cachedUnconnectedOutLayersNames);
            }

            Mat submat = PostProcess(_forwardOutputList, image.sizeAsValueTuple());

            return new Mat[] { submat };
        }

        /// <summary>
        /// Asynchronous variant of <see cref="RunCoreProcessing"/>; schedules synchronous inference on a background thread.
        /// </summary>
        protected override Task<Mat[]> RunCoreProcessingAsync(Mat[] inputs, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
#if UNITY_WEBGL && !UNITY_EDITOR
            return Task.FromResult(RunCoreProcessing(inputs));
#else
            return Task.Run(() =>
            {
                cancellationToken.ThrowIfCancellationRequested();
                return RunCoreProcessing(inputs);
            }, cancellationToken);
#endif
        }

        protected virtual Mat PreProcess(Mat image)
        {
            // https://github.com/Megvii-BaseDetection/YOLOX/blob/ac58e0a5e68e57454b7b9ac822aced493b553c53/yolox/data/data_augment.py#L142

            // Add padding to make it input size.
            // (padding on the bottom and right side)
            float ratio = Math.Max((float)image.cols() / (float)_inputSize.width, (float)image.rows() / (float)_inputSize.height);
            int paddedImgW = (int)MathF.Ceiling((float)_inputSize.width * ratio);
            int paddedImgH = (int)MathF.Ceiling((float)_inputSize.height * ratio);

            if (_paddedImg == null || _paddedImg.width() != paddedImgW || _paddedImg.height() != paddedImgH)
            {
                _paddedImg ??= new Mat();
                _paddedImg.create(paddedImgH, paddedImgW, image.type());
                _paddedImg.setTo(SCALAR_114);
            }

            using (Mat paddedImg_roi = new Mat(_paddedImg, (0, 0, image.cols(), image.rows())))
            {
                image.copyTo(paddedImg_roi);
            }

            // Create a 4D blob from a frame.
            // YOLOX is scalefactor = 1.0, swapRB = false
            Mat blob = Dnn.blobFromImage(_paddedImg, 1.0, _inputSize, SCALAR_0, false, false, CvType.CV_32F); // HWC to NCHW, BGR

            return blob; // [1, 3, h, w]
        }

        protected virtual Mat PostProcess(List<Mat> outputBlobs, (double width, double height) originalSize)
        {
            Mat outputBlob_0 = outputBlobs[0]; // 1 * N * (5 + _numClasses)

            if (outputBlob_0.size(2) != 5 + _numClasses)
            {
                EngineLog.LogWarning("The number of classes and output shapes are different. " +
                                "( outputBlob_0.size(2):" + outputBlob_0.size(2) + " != 5 + numClasses:" + _numClasses + " )\n" +
                                "When using a custom model, be sure to set the correct number of classes by loading the appropriate custom classesFile.");

                _numClasses = outputBlob_0.size(2) - 5;
            }

            int num = outputBlob_0.size(1);
            using (Mat outputBlob_0_NxBoxConfClsconfs = outputBlob_0.reshape(1, num))
            {
                // Decode boxes from YOLOX output format:
                // 1. Add grid offsets to center coordinates (xy)
                // 2. Multiply center coordinates by stride
                // 3. Exponentiate width/height predictions
                // 4. Multiply width/height by stride
                using (Mat box_cols = outputBlob_0_NxBoxConfClsconfs.colRange((0, 4)))
                using (Mat box_cols_cxy = box_cols.colRange((0, 2)))
                using (Mat box_cols_wh = box_cols.colRange((2, 4)))
                using (Mat grids_Nx2 = _grids.reshape(1, num))
                using (Mat expanded_strides_Nx2 = _expandedStrides.reshape(1, num))
                {
                    Core.add(box_cols_cxy, grids_Nx2, box_cols_cxy);
                    Core.multiply(box_cols_cxy, expanded_strides_Nx2, box_cols_cxy);
                    Core.exp(box_cols_wh, box_cols_wh);
                    Core.multiply(box_cols_wh, expanded_strides_Nx2, box_cols_wh);
                }

                // pre-NMS
                PreNMS_BoxConfClsconfs_CXCYWHtoX1Y1X2Y2(outputBlob_0_NxBoxConfClsconfs, ref _preNMS_Nx6, _confThreshold, _topK);
            }

            Mat result = null;
            using (MatOfInt indices = new MatOfInt())
            {
                // NMS
                NMS(_preNMS_Nx6, _confThreshold, _nmsThreshold, indices, 1f, _topK, SelectedNMSStrategy);

                lock (_lockObject)
                {
                    // Create result
                    result = CreateResultFromBuffer(_preNMS_Nx6, indices, _output0Buffer);

                    // Scale boxes
                    ScaleBoxes_PaddingOnBottomRight(result, _inputSize.ToValueTuple(), originalSize);
                }
            }

            // [
            //   [xyxy, conf, cls]
            //   ...
            //   [xyxy, conf, cls]
            // ]
            return result;
        }

        protected virtual void PreNMS_BoxConfClsconfs_CXCYWHtoX1Y1X2Y2(Mat boxConfClsconfs, ref Mat preNMS_Nx6, float score_threshold, int top_k = 300)
        {
            if (!boxConfClsconfs.isContinuous())
            {
                throw new ArgumentException("boxConfClsconfs is not continuous.");
            }

            const int CONFIDENCE_INDEX = 4;
            const int CLASS_CONFIDENCES_INDEX = 5;

            int boxConfClsconfs_rows = boxConfClsconfs.rows();
            int boxConfClsconfs_cols = boxConfClsconfs.cols();

            if (preNMS_Nx6 == null || preNMS_Nx6.rows() < top_k)
            {
                preNMS_Nx6 ??= new Mat();
                preNMS_Nx6.create(top_k, DETECTION_RESULT_COLUMNS, CvType.CV_32FC1);
                preNMS_Nx6.setTo(SCALAR_0);
            }
            int num_preNMS = preNMS_Nx6.rows();

            // Initialize output data (confidences only)
            using (Mat preNMS_Nx6_col_4 = preNMS_Nx6.col(DETECTION_CONFIDENCE_INDEX))
            {
                preNMS_Nx6_col_4.setTo(SCALAR_0);
            }

            ReadOnlySpan<float> allBoxConfClsconfs = boxConfClsconfs.AsSpan<float>();
            Span<float> allPreNMS = preNMS_Nx6.AsSpan<float>();

            int ind = 0;
            for (int i = 0; i < boxConfClsconfs_rows; ++i)
            {
                float confidence = allBoxConfClsconfs[i * boxConfClsconfs_cols + CONFIDENCE_INDEX];
                if (confidence > score_threshold)
                {
                    // If we've reached the capacity of our pre-NMS buffer, double its size to accommodate more detections.
                    if (ind >= num_preNMS)
                    {
                        Mat new_preNMS_Nx6 = new Mat(num_preNMS * 2, DETECTION_RESULT_COLUMNS, CvType.CV_32FC1, SCALAR_0.ToValueTuple());
                        using (Mat new_preNMS_Nx6_roi = new_preNMS_Nx6.rowRange(0, num_preNMS))
                        {
                            preNMS_Nx6.copyTo(new_preNMS_Nx6_roi);
                        }
                        preNMS_Nx6.Dispose();
                        preNMS_Nx6 = new_preNMS_Nx6;
                        num_preNMS = preNMS_Nx6.rows();

                        allPreNMS = preNMS_Nx6.AsSpan<float>();
                    }

                    float maxVal = float.MinValue;
                    int maxIdx = -1;
                    int baseIdx = i * boxConfClsconfs_cols + CLASS_CONFIDENCES_INDEX;
                    for (int j = 0; j < _numClasses; ++j)
                    {
                        float conf = allBoxConfClsconfs[baseIdx + j];
                        if (conf > maxVal)
                        {
                            maxVal = conf;
                            maxIdx = j;
                        }
                    }

                    int boxIdx = i * boxConfClsconfs_cols;
                    int preNMSIdx = ind * DETECTION_RESULT_COLUMNS;

                    // Convert from [cx,cy,w,h] to [x1,y1,x2,y2]
                    float cx = allBoxConfClsconfs[boxIdx];
                    float cy = allBoxConfClsconfs[boxIdx + 1];
                    float w = allBoxConfClsconfs[boxIdx + 2];
                    float h = allBoxConfClsconfs[boxIdx + 3];

                    float x1 = cx - w / 2;
                    float y1 = cy - h / 2;
                    float x2 = cx + w / 2;
                    float y2 = cy + h / 2;

                    allPreNMS[preNMSIdx] = x1;
                    allPreNMS[preNMSIdx + 1] = y1;
                    allPreNMS[preNMSIdx + 2] = x2;
                    allPreNMS[preNMSIdx + 3] = y2;
                    allPreNMS[preNMSIdx + DETECTION_CONFIDENCE_INDEX] = maxVal * confidence;
                    allPreNMS[preNMSIdx + DETECTION_CLASS_ID_INDEX] = maxIdx;

                    ind++;
                }
            }
        }

        protected virtual void NMS(Mat preNMS_Nx6, float score_threshold, float nms_threshold, MatOfInt indices,
                                     float eta = 1f, int top_k = 300, NMSStrategy nmsStrategy = NMSStrategy.ClassWise)
        {
            if (indices == null)
            {
                throw new ArgumentNullException("indices");
            }

            int num_preNMS = preNMS_Nx6.rows();
            using (Mat preNMS_box = preNMS_Nx6.colRange((DETECTION_BOX_START_INDEX, BOUNDING_BOX_COLUMNS)))
            using (Mat preNMS_confidence = preNMS_Nx6.colRange((DETECTION_CONFIDENCE_INDEX, DETECTION_CONFIDENCE_INDEX + 1)))
            {
                // Convert boxes from [x1, y1, x2, y2] to [x, y, w, h] where Rect2d data style.
                if (_preNMS_box_xywh == null || _preNMS_box_xywh.rows() != num_preNMS)
                {
                    _preNMS_box_xywh ??= new Mat();
                    _preNMS_box_xywh.create(num_preNMS, BOUNDING_BOX_COLUMNS, CvType.CV_32FC1);
                }
                using (Mat preNMS_xy1 = preNMS_box.colRange((0, 2)))
                using (Mat preNMS_xy2 = preNMS_box.colRange((2, 4)))
                using (Mat preNMS_box_xywh_xy = _preNMS_box_xywh.colRange((0, 2)))
                using (Mat preNMS_box_xywh_wh = _preNMS_box_xywh.colRange((2, 4)))
                {
                    preNMS_xy1.copyTo(preNMS_box_xywh_xy);
                    Core.subtract(preNMS_xy2, preNMS_xy1, preNMS_box_xywh_wh);
                }

                if (_nms_boxes == null || _nms_boxes.rows() != num_preNMS)
                {
                    _nms_boxes ??= new MatOfRect2d();
                    _nms_boxes.create(num_preNMS, 1, CvType.CV_64FC4);
                }
                if (_nms_confidences == null || _nms_confidences.rows() != num_preNMS)
                {
                    _nms_confidences ??= new MatOfFloat();
                    _nms_confidences.create(num_preNMS, 1, CvType.CV_32FC1);
                }

                using (Mat boxes_m_c1 = _nms_boxes.reshape(1, num_preNMS))
                {
                    _preNMS_box_xywh.convertTo(boxes_m_c1, CvType.CV_64F);
                }
                preNMS_confidence.copyTo(_nms_confidences);

                if (nmsStrategy == NMSStrategy.ClassAgnostic)
                {
                    Dnn.NMSBoxes(_nms_boxes, _nms_confidences, score_threshold, nms_threshold, indices, eta, top_k);

                    return;
                }

                if (_nms_classIds == null || _nms_classIds.rows() != num_preNMS)
                {
                    _nms_classIds ??= new MatOfInt();
                    _nms_classIds.create(num_preNMS, 1, CvType.CV_32SC1);
                }

                using (Mat preNMS_classIds = preNMS_Nx6.colRange((DETECTION_CLASS_ID_INDEX, DETECTION_CLASS_ID_INDEX + 1)))
                {
                    preNMS_classIds.convertTo(_nms_classIds, CvType.CV_32S);
                }

                if (nmsStrategy == NMSStrategy.OpenCVNMSBoxesBatched)
                {
                    Dnn.NMSBoxesBatched(_nms_boxes, _nms_confidences, _nms_classIds, score_threshold, nms_threshold, indices, eta, top_k);
                }
                else if (nmsStrategy == NMSStrategy.ClassWise)
                {
                    DnnNmsUtils.NMSBoxesClassWise(_nms_boxes, _nms_confidences, _nms_classIds, score_threshold, nms_threshold, indices, eta, top_k);
                }
            }
        }

        protected virtual Mat CreateResultFromBuffer(Mat preNMS_Nx6, MatOfInt indices, Mat buffer)
        {
            if (!preNMS_Nx6.isContinuous())
            {
                throw new ArgumentException("preNMS_Nx6 is not continuous.");
            }

            if (!buffer.isContinuous())
            {
                throw new ArgumentException("buffer is not continuous.");
            }

            int num = (int)indices.total();

            if (num > buffer.rows())
            {
                throw new ArgumentException("indices element count exceeds buffer.rows().");
            }

            Mat result = buffer.rowRange(0, num);

            if (num == 0)
            {
                return result;
            }

            ReadOnlySpan<float> allPreNMS = preNMS_Nx6.AsSpan<float>();
            ReadOnlySpan<int> allIndices = indices.AsSpan<int>();
            Span<float> allResult = result.AsSpan<float>();

            for (int i = 0; i < num; ++i)
            {
                int idx = allIndices[i];
                int resultOffset = i * DETECTION_RESULT_COLUMNS;
                int preNMSOffset = idx * DETECTION_RESULT_COLUMNS;

                allPreNMS.Slice(preNMSOffset, DETECTION_RESULT_COLUMNS).CopyTo(allResult.Slice(resultOffset, DETECTION_RESULT_COLUMNS));
            }

            return result;
        }

        protected virtual void ScaleBoxes_PaddingOnBottomRight(Mat result, (double width, double height) inputSize,
                                                                 (double width, double height) originalSize)
        {
            if (result.empty())
            {
                return;
            }

            if (!result.isContinuous())
            {
                throw new ArgumentException("result is not continuous.");
            }

            int num = result.rows();

            float input_w = (float)inputSize.width;
            float input_h = (float)inputSize.height;
            float original_w = (float)originalSize.width;
            float original_h = (float)originalSize.height;

            float gain = Math.Min(input_w / original_w, input_h / original_h);
            float pad_w = 0;
            float pad_h = 0;

            Span<float> allResult = result.AsSpan<float>();

            for (int i = 0; i < num; ++i)
            {
                int resultOffset = i * DETECTION_RESULT_COLUMNS;
                float x1 = (allResult[resultOffset] - pad_w) / gain;
                float y1 = (allResult[resultOffset + 1] - pad_h) / gain;
                float x2 = (allResult[resultOffset + 2] - pad_w) / gain;
                float y2 = (allResult[resultOffset + 3] - pad_h) / gain;

                x1 = Math.Clamp(x1, 0f, original_w);
                y1 = Math.Clamp(y1, 0f, original_h);
                x2 = Math.Clamp(x2, 0f, original_w);
                y2 = Math.Clamp(y2, 0f, original_h);

                allResult[resultOffset] = x1;
                allResult[resultOffset + 1] = y1;
                allResult[resultOffset + 2] = x2;
                allResult[resultOffset + 3] = y2;
            }
        }

        protected virtual List<string> ReadClassNames(string filename)
        {
            return ClassLabelUtils.ReadClassNames(filename);
        }

        protected virtual void GenerateAnchors(out Mat grids, out Mat expandedStrides)
        {
            int num = 0;

            int[] hsizes = new int[STRIDES.Length];// stride for stride in self.strides
            int[] wsizes = new int[STRIDES.Length];// stride for stride in self.strides
            for (int i = 0; i < STRIDES.Length; i++)
            {
                hsizes[i] = (int)(_inputSize.height / STRIDES[i]);
                wsizes[i] = (int)(_inputSize.width / STRIDES[i]);

                num += hsizes[i] * wsizes[i];
            }

            grids = new Mat(new int[] { 1, num, 2 }, CvType.CV_32FC1);
            expandedStrides = new Mat(new int[] { 1, num, 2 }, CvType.CV_32FC1);

            using (Mat grids_Nx2 = grids.reshape(1, num))//num*2*CV_32FC1
            using (Mat expanded_strides_Nx2 = expandedStrides.reshape(1, num))//num*2*CV_32FC1
            {
                int index = 0;

                for (int i = 0; i < STRIDES.Length; i++)
                {
                    int hsize = hsizes[i];
                    int wsize = wsizes[i];
                    int stride = STRIDES[i];

                    // #xv, yv = np.meshgrid(np.arange(hsize), np.arange(wsize))
                    using (Mat w_arange = Arange(0, wsize))
                    using (Mat h_arange = Arange(0, hsize).t())
                    using (Mat xv = new Mat(hsize, wsize, CvType.CV_32FC1))
                    using (Mat yv = new Mat(hsize, wsize, CvType.CV_32FC1))
                    {
                        Tile(w_arange, hsize, 1, xv);
                        Tile(h_arange, 1, wsize, yv);

                        // #grid = np.stack((xv, yv), 2).reshape(1, -1, 2)
                        // #self.grids.append(grid)
                        using (Mat xv_totalx1 = xv.reshape(1, (int)xv.total()))//total*1*CV_32FC1
                        using (Mat grid_roi = new Mat(grids_Nx2, (0, index, 1, (int)xv.total())))//total*1*CV_32FC1
                        {
                            xv_totalx1.copyTo(grid_roi);
                        }
                        using (Mat yv_totalx1 = yv.reshape(1, (int)yv.total()))//total*1*CV_32FC1
                        using (Mat grid_roi = new Mat(grids_Nx2, (1, index, 1, (int)yv.total())))//total*1*CV_32FC1
                        {
                            yv_totalx1.copyTo(grid_roi);
                        }

                        // #shap = e = grid.shape[:2]
                        // #self.expanded_strides.append(np.full((*shape, 1), stride))
                        int shape = hsize * wsize;
                        using (Mat expanded_strides_roi = expanded_strides_Nx2.rowRange(index, index + shape))
                        {
                            Imgproc.rectangle(expanded_strides_roi, (0, 0, 2, shape), (stride, stride, stride, stride));
                        }
                    }

                    index += hsize * wsize;
                }
            }
        }

        protected virtual Mat Arange(int start, int stop)
        {
            if (start < 0 || stop < 0 || stop < start || stop == start)
            {
                throw new ArgumentException("start < 0 || stop < 0 || stop < start || stop == start");
            }

            float[] data = Enumerable.Range(start, stop).Select(i => (float)i).ToArray();
            Mat dst = new Mat(1, stop - start, CvType.CV_32FC1);
            dst.put(0, 0, data);

            return dst;
        }

        protected virtual void Tile(Mat a, int ny, int nx, Mat dst)
        {
            if (a == null)
            {
                throw new ArgumentNullException("a");
            }

            a?.ThrowIfDisposed();

            if (dst == null)
            {
                throw new ArgumentNullException("dst");
            }

            dst?.ThrowIfDisposed();
            if (dst.rows() != a.rows() * ny || dst.cols() != a.cols() * nx || dst.type() != a.type())
            {
                throw new ArgumentException("dst.rows() != a.rows() * ny || dst.cols() != a.cols() * nx || dst.type() != a.type()");
            }

            Core.repeat(a, ny, nx, dst);
        }

        protected override void Dispose(bool disposing)
        {
            if (_disposed)
            {
                return;
            }

            if (disposing)
            {
                _objectDetectionNet?.Dispose();
                _objectDetectionNet = default;
                _forwardOutputList.Clear();
                _grids?.Dispose();
                _grids = null;
                _expandedStrides?.Dispose();
                _expandedStrides = null;
                _paddedImg?.Dispose();
                _paddedImg = null;
                _preNMS_Nx6?.Dispose();
                _preNMS_Nx6 = null;
                _preNMS_box_xywh?.Dispose();
                _preNMS_box_xywh = null;
                _nms_boxes?.Dispose();
                _nms_boxes = null;
                _nms_confidences?.Dispose();
                _nms_confidences = null;
                _nms_classIds?.Dispose();
                _nms_classIds = null;
                _output0Buffer?.Dispose();
                _output0Buffer = null;
            }

            base.Dispose(disposing);
        }
    }
}

#endif
