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
    /// Shared NanoDetPlus object-detection algorithm implementation for any <see cref="IDnnInferenceNet"/> backend.
    /// </summary>
    /// <typeparam name="TNet">Inference engine type.</typeparam>
    /// <remarks>
    /// <para>
    /// Referring to:
    /// https://github.com/RangiLyu/nanodet
    /// https://github.com/RangiLyu/nanodet/blob/main/nanodet/model/head/nanodet_plus_head.py
    /// https://github.com/hpc203/nanodet-plus-opencv
    /// </para>
    /// </remarks>
    public abstract class NanoDetPlusObjectDetectorBase<TNet> : DnnInferenceWorkerBase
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
        protected static readonly int[] STRIDES = new int[] { 8, 16, 32, 64 };
        protected const int REG_MAX = 7;
#if UNITY_6000_5_OR_NEWER
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
        protected static readonly Scalar MEAN = new Scalar(103.53, 116.28, 123.675); // BGR mean
#if UNITY_6000_5_OR_NEWER
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
        protected static readonly Scalar STD = new Scalar(57.375, 57.12, 58.395); // BGR standard deviation
#if UNITY_6000_5_OR_NEWER
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
        protected static readonly Scalar SIMPLIFIED_MEAN = new Scalar(103.33, 116.28, 121.96); // BGR mean
        protected const double SIMPLIFIED_STD = 1.0 / 57.12; // BGR standard deviation
#if UNITY_6000_5_OR_NEWER
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
        protected static readonly Scalar SCALAR_WHITE = new Scalar(255, 255, 255, 255);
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
        protected const int BBOX_DIST_COLUMNS = 32;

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
        protected Mat _project;
        protected float[] _project_arr;
        protected int[] _hsizes;
        protected int[] _wsizes;
        protected Mat _mlvlAnchors;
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

        /// <summary>
        /// Whether to use simplified normalization.
        /// </summary>
        /// <remarks>
        /// In exchange for a slight speedup in PreProcess, there will be a 2-3% error from the originally expected input tensor,
        /// but this is unlikely to make a significant difference in the final object detection result.
        /// (To the extent that there is a pixel difference in the rectangle)
        /// </remarks>
        public bool UseSimplifiedNormalization { get; set; } = true;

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
        /// Initializes shared NanoDetPlus state after the inference network has been constructed by a derived type.
        /// </summary>
        protected void InitializeNanoDetPlusCore(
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

            GenerateAnchors(out _mlvlAnchors);

            _project = Arange(0, REG_MAX + 1);
            _project_arr = new float[_project.cols()];
            _project.get(0, 0, _project_arr);

            _hsizes = new int[STRIDES.Length];
            _wsizes = new int[STRIDES.Length];
            for (int i = 0; i < STRIDES.Length; i++)
            {
                _hsizes[i] = (int)MathF.Ceiling((float)_inputSize.height / STRIDES[i]);
                _wsizes[i] = (int)MathF.Ceiling((float)_inputSize.width / STRIDES[i]);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NanoDetPlusObjectDetectorBase{TNet}"/> class.
        /// </summary>
        /// <param name="dnnBackend">Inference backend discriminator.</param>
        /// <param name="dnnTarget">Inference target discriminator.</param>
        /// <param name="dnnEngine">OpenCV <c>ENGINE_*</c> constant used when loading the model (default: <c>ENGINE_AUTO</c>).</param>
        protected NanoDetPlusObjectDetectorBase(int dnnBackend, int dnnTarget, int dnnEngine = Dnn.ENGINE_AUTO)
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

            // Preprocess
            using (Mat inputBlob = PreProcess(image))
            {
                _forwardOutputList.Clear();
                _objectDetectionNet.SetInput(inputBlob);
                _objectDetectionNet.Forward(_forwardOutputList, _cachedUnconnectedOutLayersNames);
            }

            // Postprocess
            Mat submat = PostProcess(_forwardOutputList[0], image.sizeAsValueTuple()); // submat of _output0Buffer is returned

            // Any rewriting of buffer data must be done within the lock statement
            // Do not return the buffer itself because it will be destroyed,
            // but return a submat of the same size as the result extracted using rowRange

            return new Mat[] { submat }; // [n, 6] (xyxy, conf, cls)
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
            // Create a 4D blob from a frame.
            // NanoDetPlus is swapRB = false
            Mat blob;

            if (UseSimplifiedNormalization)
            {
                blob = Dnn.blobFromImage(image, SIMPLIFIED_STD, _inputSize, SIMPLIFIED_MEAN, false, false, CvType.CV_32F); // HWC to NCHW, BGR
            }
            else
            {
                blob = Dnn.blobFromImage(image, 1.0, _inputSize, SCALAR_0, false, false, CvType.CV_32F); // HWC to NCHW, BGR

                int c = image.channels();
                int h = (int)_inputSize.height;
                int w = (int)_inputSize.width;

                using (Mat blob_CxHxW = blob.reshape(1, new int[] { c, h, w })) // [c, h, w]
                {
                    for (int i = 0; i < c; ++i)
                    {
                        using (Mat blob_CxHxW_row = blob_CxHxW.row(i))
                        using (Mat blob_1xHW = blob_CxHxW_row.reshape(1, 1)) // [1, h, w] => [1, h * w]
                        {
                            // Subtract blob by mean.
                            Core.subtract(blob_1xHW, (MEAN.val[i], 0, 0, 0), blob_1xHW);
                            // Divide blob by std.
                            Core.divide(blob_1xHW, (STD.val[i], 0, 0, 0), blob_1xHW);
                        }
                    }
                }
            }

            return blob; // [1, 3, h, w]
        }

        protected virtual Mat PostProcess(Mat outputBlob, (double width, double height) originalSize)
        {
            Mat outputBlob_0 = outputBlob; // 1 * N * (_numClasses + 32)

            if (outputBlob_0.size(2) != BBOX_DIST_COLUMNS + _numClasses)
            {
                EngineLog.LogWarning("The number of classes and output shapes are different. " +
                "( outputBlob_0.size(2):" + outputBlob_0.size(2) + " != 32 + numClasses:" + _numClasses + " )\n" +
                "When using a custom model, be sure to set the correct number of classes by loading the appropriate custom classesFile.");

                _numClasses = outputBlob_0.size(2) - BBOX_DIST_COLUMNS;
            }

            // pre-NMS
            int num = outputBlob_0.size(1);
            using (Mat outputBlob_0_NxClsconfsBBoxdist = outputBlob_0.reshape(1, num))
            {
                if (_preNMS_Nx6 == null || _preNMS_Nx6.rows() < _topK)
                {
                    _preNMS_Nx6 ??= new Mat();
                    _preNMS_Nx6.create(_topK, DETECTION_RESULT_COLUMNS, CvType.CV_32FC1);
                    _preNMS_Nx6.setTo(SCALAR_0);
                }

                // Initialize output data (confidences only)
                using (Mat preNMS_Nx6_col_4 = _preNMS_Nx6.col(DETECTION_CONFIDENCE_INDEX))
                {
                    preNMS_Nx6_col_4.setTo(SCALAR_0);
                }

                int preNMS_index = 0;
                int index = 0;

                for (int i = 0; i < STRIDES.Length; i++)
                {
                    int feat_h = _hsizes[i];
                    int feat_w = _wsizes[i];
                    int stride = STRIDES[i];

                    int num_anchors = feat_h * feat_w;

                    int start_row = index;
                    int end_row = index + num_anchors;
                    using (Mat current_clsconfsBBoxdist = outputBlob_0_NxClsconfsBBoxdist.rowRange((start_row, end_row)))
                    using (Mat current_anchors = _mlvlAnchors.rowRange((start_row, end_row)))
                    {
                        PreNMS_NanoDetPlus(current_clsconfsBBoxdist, current_anchors,
                                            ref _preNMS_Nx6, ref preNMS_index, stride, _confThreshold);
                    }

                    index += num_anchors;
                }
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
                    ScaleBoxes_DIRECT_SCALING(result, _inputSize.ToValueTuple(), originalSize);
                }
            }

            // [
            //   [xyxy, conf, cls]
            //   ...
            //   [xyxy, conf, cls]
            // ]
            return result;
        }

        protected virtual void PreNMS_NanoDetPlus(Mat clsconfsBBoxdist, Mat anchors, ref Mat preNMS_Nx6,
                                                     ref int preNMS_index, int box_stride, float score_threshold = 0)
        {
            if (!clsconfsBBoxdist.isContinuous())
            {
                throw new ArgumentException("clsconfsBBoxdist is not continuous.");
            }

            if (!anchors.isContinuous())
            {
                throw new ArgumentException("anchors is not continuous.");
            }

            int clsconfsBBoxdist_rows = clsconfsBBoxdist.rows();
            int clsconfsBBoxdist_cols = clsconfsBBoxdist.cols();
            int num_preNMS = preNMS_Nx6.rows();

            ReadOnlySpan<float> allClsconfsBBoxdist = clsconfsBBoxdist.AsSpan<float>();
            ReadOnlySpan<float> allAnchors = anchors.AsSpan<float>();
            Span<float> allPreNMS = preNMS_Nx6.AsSpan<float>();

            Span<float> p_dot = stackalloc float[4];
            Span<float> bbox_pred_p_arr = stackalloc float[8];

            for (int i = 0; i < clsconfsBBoxdist_rows; ++i)
            {
                float maxVal = float.MinValue;
                int maxIdx = -1;
                int baseIdx = i * clsconfsBBoxdist_cols;
                for (int j = 0; j < _numClasses; ++j)
                {
                    float conf = allClsconfsBBoxdist[baseIdx + j];
                    if (conf > maxVal)
                    {
                        maxVal = conf;
                        maxIdx = j;
                    }
                }

                if (maxVal > score_threshold)
                {
                    if (preNMS_index >= num_preNMS)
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

                    int bboxDistBaseIdx = baseIdx + _numClasses;

                    for (int p = 0; p < 4; p++)
                    {
                        int bboxDistIdx = bboxDistBaseIdx + p * 8;
                        for (int k = 0; k < 8; k++)
                        {
                            bbox_pred_p_arr[k] = allClsconfsBBoxdist[bboxDistIdx + k];
                        }

                        // Softmax
                        float maxValue = bbox_pred_p_arr[0];
                        for (int k = 1; k < 8; k++)
                        {
                            if (bbox_pred_p_arr[k] > maxValue)
                            {
                                maxValue = bbox_pred_p_arr[k];
                            }
                        }

                        float sum = 0;
                        for (int k = 0; k < 8; k++)
                        {
                            bbox_pred_p_arr[k] = MathF.Exp(bbox_pred_p_arr[k] - maxValue);
                            sum += bbox_pred_p_arr[k];
                        }

                        float invSum = 1.0f / sum;
                        for (int k = 0; k < 8; k++)
                        {
                            bbox_pred_p_arr[k] *= invSum;
                        }

                        // Inner product calculation with _project
                        float dotProduct = 0;
                        for (int k = 0; k < 8; k++)
                        {
                            dotProduct += bbox_pred_p_arr[k] * _project_arr[k];
                        }
                        p_dot[p] = dotProduct;
                    }

                    p_dot[0] *= box_stride;
                    p_dot[1] *= box_stride;
                    p_dot[2] *= box_stride;
                    p_dot[3] *= box_stride;

                    // distance2bbox
                    int anchorIdx = i * 2;
                    float x1 = allAnchors[anchorIdx] - p_dot[0];
                    float y1 = allAnchors[anchorIdx + 1] - p_dot[1];
                    float x2 = allAnchors[anchorIdx] + p_dot[2];
                    float y2 = allAnchors[anchorIdx + 1] + p_dot[3];

                    x1 = Math.Clamp(x1, 0f, (float)_inputSize.width);
                    y1 = Math.Clamp(y1, 0f, (float)_inputSize.height);
                    x2 = Math.Clamp(x2, 0f, (float)_inputSize.width);
                    y2 = Math.Clamp(y2, 0f, (float)_inputSize.height);

                    int preNMSIdx = preNMS_index * DETECTION_RESULT_COLUMNS;
                    allPreNMS[preNMSIdx] = x1;
                    allPreNMS[preNMSIdx + 1] = y1;
                    allPreNMS[preNMSIdx + 2] = x2;
                    allPreNMS[preNMSIdx + 3] = y2;
                    allPreNMS[preNMSIdx + DETECTION_CONFIDENCE_INDEX] = maxVal;
                    allPreNMS[preNMSIdx + DETECTION_CLASS_ID_INDEX] = maxIdx;

                    preNMS_index++;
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

        protected virtual void ScaleBoxes_DIRECT_SCALING(Mat result, (double width, double height) inputSize,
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

            float gain_x = input_w / original_w;
            float gain_y = input_h / original_h;
            float pad_w = 0;
            float pad_h = 0;

            Span<float> allResult = result.AsSpan<float>();

            for (int i = 0; i < num; ++i)
            {
                int resultOffset = i * DETECTION_RESULT_COLUMNS;
                float x1 = (allResult[resultOffset] - pad_w) / gain_x;
                float y1 = (allResult[resultOffset + 1] - pad_h) / gain_y;
                float x2 = (allResult[resultOffset + 2] - pad_w) / gain_x;
                float y2 = (allResult[resultOffset + 3] - pad_h) / gain_y;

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

        protected virtual void GenerateAnchors(out Mat mlvlAnchors)
        {
            int num = 0;

            int[] hsizes = new int[STRIDES.Length]; // stride for stride in self.strides
            int[] wsizes = new int[STRIDES.Length]; // stride for stride in self.strides
            for (int i = 0; i < STRIDES.Length; i++)
            {
                hsizes[i] = (int)MathF.Ceiling((float)_inputSize.height / STRIDES[i]);
                wsizes[i] = (int)MathF.Ceiling((float)_inputSize.width / STRIDES[i]);

                num += hsizes[i] * wsizes[i];
            }

            mlvlAnchors = new Mat(num, 2, CvType.CV_32FC1); // num*2*CV_32FC1
            int index = 0;

            for (int i = 0; i < STRIDES.Length; i++)
            {
                int feat_h = hsizes[i];
                int feat_w = wsizes[i];
                int stride = STRIDES[i];

                // #shift_x = np.arange(0, feat_w) * stride
                // #shift_y = np.arange(0, feat_h) * stride
                using (Mat shift_x = Arange(0, feat_w))
                using (Mat shift_y = Arange(0, feat_h).t())
                {
                    Core.multiply(shift_x, (stride, stride, stride, stride), shift_x);
                    Core.multiply(shift_y, (stride, stride, stride, stride), shift_y);

                    // #xv, yv = np.meshgrid(shift_x, shift_y)
                    using (Mat xv = new Mat(feat_h, feat_w, CvType.CV_32FC1))
                    using (Mat yv = new Mat(feat_h, feat_w, CvType.CV_32FC1))
                    {
                        Tile(shift_x, feat_h, 1, xv);
                        Tile(shift_y, 1, feat_w, yv);

                        // #np.stack((xv, yv), axis=-1)
                        using (Mat xv_totalx1 = xv.reshape(1, (int)xv.total())) // total*1*CV_32FC1
                        using (Mat grid_roi = new Mat(mlvlAnchors, (0, index, 1, (int)xv.total()))) // total*1*CV_32FC1
                        {
                            xv_totalx1.copyTo(grid_roi);
                        }
                        using (Mat yv_totalx1 = yv.reshape(1, (int)yv.total())) // total*1*CV_32FC1
                        using (Mat grid_roi = new Mat(mlvlAnchors, (1, index, 1, (int)yv.total()))) // total*1*CV_32FC1
                        {
                            yv_totalx1.copyTo(grid_roi);
                        }
                    }
                }

                index += feat_h * feat_w;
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
                _project?.Dispose();
                _project = null;
                _mlvlAnchors?.Dispose();
                _mlvlAnchors = null;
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
