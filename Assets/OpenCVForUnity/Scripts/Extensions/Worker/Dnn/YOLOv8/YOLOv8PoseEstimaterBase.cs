#if !UNITY_WSA_10_0

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.DnnModule;
using OpenCVForUnity.Extensions.Worker.DataStruct;
using OpenCVForUnity.Extensions.Worker.Utils;
using OpenCVForUnity.ImgprocModule;

namespace OpenCVForUnity.Extensions.Worker.DnnModule.YOLOv8
{
    /// <summary>
    /// Shared YOLOv8 pose-estimation algorithm implementation for any <see cref="IDnnInferenceNet"/> backend.
    /// </summary>
    /// <typeparam name="TNet">Inference engine type.</typeparam>
    /// <remarks>
    /// <para>
    /// This implementation also supports YOLOv5u, YOLOv9, YOLOv11, and YOLOv12 pose-estimation models exported for OpenCV DNN
    /// with the same input/output tensor shapes as YOLOv8.
    /// </para>
    /// </remarks>
    public abstract class YOLOv8PoseEstimaterBase<TNet> : DnnInferenceWorkerBase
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
        protected static readonly Scalar SCALAR_1 = new Scalar(1, 1, 1, 1);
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
#if UNITY_6000_5_OR_NEWER
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
        protected static readonly Scalar[] POSE_PALETTE = new Scalar[] {
            new(0, 128, 255, 255),
            new(51, 153, 255, 255),
            new(102, 178, 255, 255),
            new(0, 230, 230, 255),
            new(255, 153, 255, 255),
            new(255, 204, 153, 255),
            new(255, 102, 255, 255),
            new(255, 51, 255, 255),
            new(255, 178, 102, 255),
            new(255, 153, 51, 255),
            new(153, 153, 255, 255),
            new(102, 102, 255, 255),
            new(51, 51, 255, 255),
            new(153, 255, 153, 255),
            new(102, 255, 102, 255),
            new(51, 255, 51, 255),
            new(0, 255, 0, 255),
            new(255, 0, 0, 255),
            new(0, 0, 255, 255),
            new(255, 255, 255, 255)
        };
#if UNITY_6000_5_OR_NEWER
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
        protected static readonly int[,] SKELETON = new int[,] { { 16, 14 }, { 14, 12 }, { 17, 15 }, { 15, 13 }, { 12, 13 },
                                                                 { 6, 12 }, { 7, 13 }, { 6, 7 }, { 6, 8 }, {7, 9 },
                                                                 { 8, 10 }, {9, 11 }, {2, 3 }, {1, 2 }, {1, 3 },
                                                                 {2, 4 }, {3, 5 }, {4, 6 }, {5, 7 } };
#if UNITY_6000_5_OR_NEWER
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
        protected static readonly int[] LIMB_COLOR_INDEX = new int[] { 9, 9, 9, 9, 7, 7, 7, 0, 0, 0, 0, 0, 16, 16, 16, 16, 16, 16, 16 };
#if UNITY_6000_5_OR_NEWER
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
        protected static readonly int[] KPT_COLOR_INDEX = new int[] { 16, 16, 16, 16, 16, 0, 0, 0, 0, 0, 0, 9, 9, 9, 9, 9, 9 };
        protected const int BOUNDING_BOX_COLUMNS = 4;
        protected const int DETECTION_RESULT_COLUMNS = 6;
        protected const int DETECTION_BOX_START_INDEX = 0;
        protected const int DETECTION_CONFIDENCE_INDEX = 4;
        protected const int DETECTION_CLASS_ID_INDEX = 5;
        protected const int KPTS_COLUMNS = 51; // 17*3
        protected const int POSE_RESULT_COLUMNS = DETECTION_RESULT_COLUMNS + KPTS_COLUMNS;

        // Protected Fields
        protected Size _inputSize;
        protected float _confThreshold;
        protected float _nmsThreshold;
        protected int _topK;
        protected int _numClasses = 1;
        protected TNet _poseEstimationNet;
        /// <summary>Output layer names for inference. Cached to avoid calling <c>GetUnconnectedOutLayersNames()</c> every frame.</summary>
        protected List<string> _cachedUnconnectedOutLayersNames;
        /// <summary>Reusable list for <see cref="IDnnInferenceNet.Forward"/> outputs.</summary>
        protected readonly List<Mat> _forwardOutputList = new List<Mat>();
        protected readonly StringBuilder _visualizeLabelBuilder = new StringBuilder(64);
        protected List<string> _classNames;
        protected Mat _paddedImg;
        protected Mat _preNMS_Nx57;
        protected Mat _preNMS_box_xywh;
        protected MatOfRect2d _nms_boxes;
        protected MatOfFloat _nms_confidences;
        protected MatOfInt _nms_classIds;
        protected Mat _output0Buffer;

        // Public Properties
        /// <summary>
        /// Gets or sets the NMS strategy to use for pose estimation.
        /// </summary>
        public NMSStrategy SelectedNMSStrategy { get; set; } = NMSStrategy.ClassWise;

        // Public Methods
        /// <summary>
        /// Visualizes pose estimation result on the input image.
        /// </summary>
        /// <param name="image">The input image to draw on.</param>
        /// <param name="result">The result Mat returned by Estimate method.</param>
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

            if (result.cols() < POSE_RESULT_COLUMNS)
            {
                throw new ArgumentException($"Invalid result matrix. It must have at least {POSE_RESULT_COLUMNS} columns.");
            }

            ReadOnlySpan<PoseEstimationCOCO17Data> data = ToStructuredDataAsSpan(result);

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

                // draw points
                int radius = 5;
                ReadOnlySpan<OpenCVForUnity.Extensions.Vec3f> landmarks = d.GetLandmarks();
                for (int j = 0; j < landmarks.Length; j++)
                {
                    var point_c = POSE_PALETTE[KPT_COLOR_INDEX[j]].ToValueTuple();
                    var color_k = isRGB ? point_c : (point_c.v2, point_c.v1, point_c.v0, point_c.v3);

                    ref readonly var landmark = ref landmarks[j];
                    float x_coord = landmark.Item1;
                    float y_coord = landmark.Item2;

                    if (x_coord % image.width() != 0 && y_coord % image.height() != 0)
                    {
                        float point_conf = landmark.Item3;
                        if (point_conf < 0.5)
                        {
                            continue;
                        }

                        Imgproc.circle(image, (x_coord, y_coord), radius, color_k, -1, Imgproc.LINE_AA);
                    }
                }

                // draw lines
                for (int j = 0; j < SKELETON.GetLength(0); j++)
                {
                    ref readonly var landmark1 = ref landmarks[SKELETON[j, 0] - 1];
                    float pos1_x = landmark1.Item1;
                    float pos1_y = landmark1.Item2;
                    float conf1 = landmark1.Item3;
                    ref readonly var landmark2 = ref landmarks[SKELETON[j, 1] - 1];
                    float pos2_x = landmark2.Item1;
                    float pos2_y = landmark2.Item2;
                    float conf2 = landmark2.Item3;

                    if (conf1 < 0.5f || conf2 < 0.5f)
                    {
                        continue;
                    }

                    if (pos1_x % image.width() == 0 || pos1_y % image.height() == 0 || pos1_x < 0 || pos1_y < 0)
                    {
                        continue;
                    }

                    if (pos2_x % image.width() == 0 || pos2_y % image.height() == 0 || pos2_x < 0 || pos2_y < 0)
                    {
                        continue;
                    }

                    var line_c = POSE_PALETTE[LIMB_COLOR_INDEX[j]].ToValueTuple();
                    var color_k = isRGB ? line_c : (line_c.v2, line_c.v1, line_c.v0, line_c.v3);

                    Imgproc.line(image, (pos1_x, pos1_y), (pos2_x, pos2_y), color_k, 2, Imgproc.LINE_AA);
                }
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
                    ReadOnlySpan<OpenCVForUnity.Extensions.Vec3f> landmarks = d.GetLandmarks();
                    sb.Append("Landmarks: ");
                    sb.Append("{");
                    for (int j = 0; j < landmarks.Length; j++)
                    {
                        ref readonly var p = ref landmarks[j];
                        sb.AppendFormat("({0:F3}, {1:F3}, {2:F3})", p.Item1, p.Item2, p.Item3);
                        if (j < landmarks.Length - 1)
                        {
                            sb.Append(", ");
                        }
                    }
                    sb.Append("}");
                    sb.AppendLine();
                }

                EngineLog.Log(sb.ToString());
            }
        }

        /// <summary>
        /// Estimates poses in the input image.
        /// </summary>
        /// <remarks>
        /// This is a specialized method for pose estimation that:
        /// - Takes a single BGR image as input
        /// - Returns a Mat containing pose estimation result (57 columns per detection)
        ///
        /// The returned Mat format:
        /// - Each row represents one detected person
        /// - Columns: [x1, y1, x2, y2, confidence, classId, kpt0_x, kpt0_y, kpt0_conf, ... kpt16_x, kpt16_y, kpt16_conf]
        /// - Keypoint columns: 51 values (17 keypoints × 3: x, y, confidence)
        /// - Use ToStructuredData() or ToStructuredDataAsSpan() to convert to a more convenient format
        ///
        /// Output options:
        /// - useCopyOutput = false (default): Returns a reference to internal buffer (faster but unsafe across executions)
        /// - useCopyOutput = true: Returns a new copy of the result (thread-safe but slightly slower)
        ///
        /// For better performance in async scenarios, use <see cref="EstimateAsync(Mat, CancellationToken)"/>.
        /// </remarks>
        /// <param name="image">Input image in BGR format.</param>
        /// <param name="useCopyOutput">Whether to return a copy of the output (true) or a reference (false).</param>
        /// <returns>A Mat containing pose estimation result. The caller is responsible for disposing this Mat.</returns>
        public virtual Mat Estimate(Mat image, bool useCopyOutput = false)
        {
            Execute(image);
            return useCopyOutput ? CopyOutput() : PeekOutput();
        }

        /// <summary>
        /// Estimates poses in the input image asynchronously.
        /// </summary>
        /// <remarks>
        /// This is a specialized async method for pose estimation that:
        /// - Takes a single BGR image as input
        /// - Returns a Mat containing pose estimation result (57 columns per detection)
        ///
        /// The returned Mat format:
        /// - Each row represents one detected person
        /// - Columns: [x1, y1, x2, y2, confidence, classId, kpt0_x, kpt0_y, kpt0_conf, ... kpt16_x, kpt16_y, kpt16_conf]
        /// - Keypoint columns: 51 values (17 keypoints × 3: x, y, confidence)
        /// - Use ToStructuredData() or ToStructuredDataAsSpan() to convert to a more convenient format
        ///
        /// Only one pose estimation operation can run at a time.
        ///
        /// The default implementation schedules synchronous inference on a background thread.
        /// Derived types may override asynchronous inference when a backend-specific async API is available.
        /// </remarks>
        /// <param name="image">Input image in BGR format.</param>
        /// <param name="cancellationToken">Optional token to cancel the operation.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a Mat with pose estimation result. The caller is responsible for disposing this Mat.</returns>
        public virtual async Task<Mat> EstimateAsync(Mat image, CancellationToken cancellationToken = default)
        {
            await ExecuteAsync(image, cancellationToken);
            return CopyOutput();
        }

        /// <summary>
        /// Estimates poses in the input image asynchronously.
        /// </summary>
        /// <remarks>
        /// <c>@deprecated</c> Use <see cref="EstimateAsync(Mat, CancellationToken)"/>.
        /// </remarks>
        [Obsolete("Use EstimateAsync(). EstimateTaskAsync() is obsolete.")]
        public virtual Task<Mat> EstimateTaskAsync(Mat image, CancellationToken cancellationToken = default) =>
            EstimateAsync(image, cancellationToken);

        /// <summary>
        /// Converts the pose estimation result matrix to an array of PoseEstimationCOCO17Data structures.
        /// </summary>
        /// <param name="result">Pose estimation result matrix from Estimate method.</param>
        /// <returns>Array of PoseEstimationCOCO17Data structures containing pose estimation information.</returns>
        public virtual PoseEstimationCOCO17Data[] ToStructuredData(Mat result)
        {
            ThrowIfDisposed();

            result?.ThrowIfDisposed();
            if (result.empty())
            {
                return new PoseEstimationCOCO17Data[0];
            }

            if (result.cols() < POSE_RESULT_COLUMNS)
            {
                throw new ArgumentException($"Invalid result matrix. It must have at least {POSE_RESULT_COLUMNS} columns.");
            }

            var dst = new PoseEstimationCOCO17Data[result.rows()];
            for (int i = 0; i < result.rows(); i++)
            {
                using (Mat row = result.row(i))
                {
                    dst[i] = Marshal.PtrToStructure<PoseEstimationCOCO17Data>((IntPtr)row.dataAddr());
                }
            }

            return dst;
        }

        /// <summary>
        /// Converts the pose estimation result matrix to a span of PoseEstimationCOCO17Data structures.
        /// </summary>
        /// <param name="result">Pose estimation result matrix from Estimate method.</param>
        /// <returns>Span of PoseEstimationCOCO17Data structures containing pose estimation information.</returns>
        public virtual Span<PoseEstimationCOCO17Data> ToStructuredDataAsSpan(Mat result)
        {
            ThrowIfDisposed();

            result?.ThrowIfDisposed();
            if (result.empty())
            {
                return Span<PoseEstimationCOCO17Data>.Empty;
            }

            if (result.cols() < POSE_RESULT_COLUMNS)
            {
                throw new ArgumentException($"Invalid result matrix. It must have at least {POSE_RESULT_COLUMNS} columns.");
            }

            if (!result.isContinuous())
            {
                throw new ArgumentException("result is not continuous.");
            }

            return result.AsSpan<PoseEstimationCOCO17Data>();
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
        /// Initializes shared YOLOv8 pose-estimation state after the inference network has been constructed by a derived type.
        /// </summary>
        protected void InitializeYOLOv8PoseEstimaterCore(
            TNet poseEstimationNet,
            List<string> cachedUnconnectedOutLayersNames,
            string classesFilepath,
            Size inputSize,
            float confThreshold,
            float nmsThreshold,
            int topK)
        {
            _poseEstimationNet = poseEstimationNet ?? throw new ArgumentNullException(nameof(poseEstimationNet));
            _cachedUnconnectedOutLayersNames = cachedUnconnectedOutLayersNames
                ?? throw new ArgumentNullException(nameof(cachedUnconnectedOutLayersNames));

            _inputSize = new Size(inputSize.width > 0 ? inputSize.width : 640, inputSize.height > 0 ? inputSize.height : 640);
            _confThreshold = Math.Clamp(confThreshold, 0f, 1f);
            _nmsThreshold = Math.Clamp(nmsThreshold, 0f, 1f);
            _topK = Math.Max(1, topK);

            _output0Buffer = new Mat(_topK, POSE_RESULT_COLUMNS, CvType.CV_32FC1);

            if (!string.IsNullOrEmpty(classesFilepath))
            {
                _classNames = ReadClassNames(classesFilepath);
                _numClasses = _classNames.Count;
            }
            else
            {
                _classNames = new List<string>();
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="YOLOv8PoseEstimaterBase{TNet}"/> class.
        /// </summary>
        /// <param name="dnnBackend">Inference backend discriminator.</param>
        /// <param name="dnnTarget">Inference target discriminator.</param>
        /// <param name="dnnEngine">OpenCV <c>ENGINE_*</c> constant used when loading the model (default: <c>ENGINE_AUTO</c>).</param>
        protected YOLOv8PoseEstimaterBase(int dnnBackend, int dnnTarget, int dnnEngine = Dnn.ENGINE_AUTO)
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
                _poseEstimationNet.SetInput(inputBlob);
                _poseEstimationNet.Forward(_forwardOutputList, _cachedUnconnectedOutLayersNames);
            }

            // Postprocess
            Mat submat = PostProcess(_forwardOutputList, image.sizeAsValueTuple()); // submat of _output0Buffer is returned

            // Any rewriting of buffer data must be done within the lock statement
            // Do not return the buffer itself because it will be destroyed,
            // but return a submat of the same size as the result extracted using rowRange

            return new Mat[] { submat }; // [n, 57] (xyxy, conf, cls, kpts)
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
            // Add padding to make it input size.
            // (padding to center the image)
            float ratio = Math.Max((float)image.cols() / (float)_inputSize.width, (float)image.rows() / (float)_inputSize.height);
            int paddedImgW = (int)MathF.Ceiling((float)_inputSize.width * ratio);
            int paddedImgH = (int)MathF.Ceiling((float)_inputSize.height * ratio);

            if (_paddedImg == null || _paddedImg.width() != paddedImgW || _paddedImg.height() != paddedImgH)
            {
                _paddedImg ??= new Mat();
                _paddedImg.create(paddedImgH, paddedImgW, image.type());
                _paddedImg.setTo(SCALAR_114);
            }

            using (Mat paddedImg_roi = new Mat(_paddedImg,
                ((_paddedImg.cols() - image.cols()) / 2, (_paddedImg.rows() - image.rows()) / 2, image.cols(), image.rows())))
            {
                image.copyTo(paddedImg_roi);
            }

            // Create a 4D blob from a frame.
            // YOLOv8 is scalefactor = 1.0 / 255.0, swapRB = true
            Mat blob = Dnn.blobFromImage(_paddedImg, 1.0 / 255.0, _inputSize, SCALAR_0, true, false, CvType.CV_32F); // HWC to NCHW, BGR to RGB

            return blob; // [1, 3, h, w]
        }

        protected virtual Mat PostProcess(List<Mat> outputBlobs, (double width, double height) originalSize)
        {
            Mat outputBlob_0 = outputBlobs[0]; // 1 * (4 + _numClasses + 51) * N

            if (outputBlob_0.size(1) != 4 + _numClasses + KPTS_COLUMNS)
            {
                EngineLog.LogWarning("The number of classes and output shapes are different. " +
                                "( outputBlob_0.size(1):" + outputBlob_0.size(1) + " != 4 + numClasses:" + _numClasses + " + KPTS_COLUMNS:" + KPTS_COLUMNS + " )\n" +
                                "When using a custom model, be sure to set the correct number of classes by loading the appropriate custom classesFile.");

                _numClasses = outputBlob_0.size(1) - 4 - KPTS_COLUMNS;
            }

            int num = outputBlob_0.size(1);
            using (Mat outputBlob_NxBoxConfClsconfsKpts = outputBlob_0.reshape(1, num))
            {
                // pre-NMS
                PreNMS_BoxClsconfsKpts_CXCYWHtoX1Y1X2Y2_YOLOv8(outputBlob_NxBoxConfClsconfsKpts, ref _preNMS_Nx57, _confThreshold, _topK);
            }

            Mat result = null;
            using (MatOfInt indices = new MatOfInt())
            {
                // NMS
                NMS(_preNMS_Nx57, _confThreshold, _nmsThreshold, indices, 1f, _topK, SelectedNMSStrategy);

                lock (_lockObject)
                {
                    // Create result
                    result = CreateResultFromBuffer_Nx57(_preNMS_Nx57, indices, _output0Buffer);

                    // Scale boxes and landmarks
                    ScaleBoxesAndKpts(result, _inputSize.ToValueTuple(), originalSize);
                }
            }

            // [
            //   [xyxy, conf, cls, kpts]
            //   ...
            //   [xyxy, conf, cls, kpts]
            // ]
            return result;
        }

        protected virtual void PreNMS_BoxClsconfsKpts_CXCYWHtoX1Y1X2Y2_YOLOv8(Mat boxClsconfsKpts, ref Mat preNMS_Nx57, float score_threshold, int top_k = 300)
        {
            if (!boxClsconfsKpts.isContinuous())
            {
                throw new ArgumentException("boxClsconfsKpts is not continuous.");
            }

            const int CLASS_CONFIDENCES_INDEX = 4;

            int boxClsconfsKpts_rows = boxClsconfsKpts.rows();
            int boxClsconfsKpts_cols = boxClsconfsKpts.cols();

            if (preNMS_Nx57 == null || preNMS_Nx57.rows() < top_k)
            {
                preNMS_Nx57 ??= new Mat();
                preNMS_Nx57.create(top_k, POSE_RESULT_COLUMNS, CvType.CV_32FC1);
                preNMS_Nx57.setTo(SCALAR_0);
            }
            int num_preNMS = preNMS_Nx57.rows();

            // Initialize output data (confidences only)
            using (Mat preNMS_Nx57_col_4 = preNMS_Nx57.col(DETECTION_CONFIDENCE_INDEX))
            {
                preNMS_Nx57_col_4.setTo(SCALAR_0);
            }

            ReadOnlySpan<float> allBoxClsconfsKpts = boxClsconfsKpts.AsSpan<float>();
            Span<float> allPreNMS = preNMS_Nx57.AsSpan<float>();

            int ind = 0;
            for (int i = 0; i < boxClsconfsKpts_cols; ++i)
            {
                float maxVal = float.MinValue;
                int maxIdx = -1;
                for (int j = 0; j < _numClasses; ++j)
                {
                    float conf = allBoxClsconfsKpts[(CLASS_CONFIDENCES_INDEX + j) * boxClsconfsKpts_cols + i];
                    if (conf > maxVal)
                    {
                        maxVal = conf;
                        maxIdx = j;
                    }
                }

                if (maxVal > score_threshold)
                {
                    // If we've reached the capacity of our pre-NMS buffer, double its size to accommodate more detections.
                    if (ind >= num_preNMS)
                    {
                        Mat new_preNMS_Nx57 = new Mat(num_preNMS * 2, POSE_RESULT_COLUMNS, CvType.CV_32FC1, SCALAR_0.ToValueTuple());
                        using (Mat new_preNMS_Nx57_roi = new_preNMS_Nx57.rowRange(0, num_preNMS))
                        {
                            preNMS_Nx57.copyTo(new_preNMS_Nx57_roi);
                        }
                        preNMS_Nx57.Dispose();
                        preNMS_Nx57 = new_preNMS_Nx57;
                        num_preNMS = preNMS_Nx57.rows();

                        allPreNMS = preNMS_Nx57.AsSpan<float>();
                    }

                    int preNMSIdx = ind * (POSE_RESULT_COLUMNS);

                    // Convert from [cx,cy,w,h] to [x1,y1,x2,y2]
                    float cx = allBoxClsconfsKpts[0 * boxClsconfsKpts_cols + i];
                    float cy = allBoxClsconfsKpts[1 * boxClsconfsKpts_cols + i];
                    float w = allBoxClsconfsKpts[2 * boxClsconfsKpts_cols + i];
                    float h = allBoxClsconfsKpts[3 * boxClsconfsKpts_cols + i];

                    float x1 = cx - w / 2;
                    float y1 = cy - h / 2;
                    float x2 = cx + w / 2;
                    float y2 = cy + h / 2;

                    allPreNMS[preNMSIdx] = x1;
                    allPreNMS[preNMSIdx + 1] = y1;
                    allPreNMS[preNMSIdx + 2] = x2;
                    allPreNMS[preNMSIdx + 3] = y2;
                    allPreNMS[preNMSIdx + DETECTION_CONFIDENCE_INDEX] = maxVal;
                    allPreNMS[preNMSIdx + DETECTION_CLASS_ID_INDEX] = maxIdx;

                    // Copy kpts data
                    int kptsIdx = (CLASS_CONFIDENCES_INDEX + _numClasses) * boxClsconfsKpts_cols + i;
                    for (int k = 0; k < KPTS_COLUMNS; ++k)
                    {
                        allPreNMS[preNMSIdx + DETECTION_RESULT_COLUMNS + k] = allBoxClsconfsKpts[kptsIdx + k * boxClsconfsKpts_cols];
                    }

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

        protected virtual Mat CreateResultFromBuffer_Nx57(Mat preNMS_Nx57, MatOfInt indices, Mat output0Buffer)
        {
            if (!preNMS_Nx57.isContinuous())
            {
                throw new ArgumentException("preNMS_Nx57 is not continuous.");
            }

            if (!output0Buffer.isContinuous())
            {
                throw new ArgumentException("output0Buffer is not continuous.");
            }

            int num = (int)indices.total();

            if (num > output0Buffer.rows())
            {
                throw new ArgumentException("indices element count exceeds output0Buffer.rows().");
            }

            Mat result = output0Buffer.rowRange(0, num);

            if (num == 0)
            {
                return result;
            }

            ReadOnlySpan<float> allPreNMS = preNMS_Nx57.AsSpan<float>();
            ReadOnlySpan<int> allIndices = indices.AsSpan<int>();
            Span<float> allResult = result.AsSpan<float>();

            for (int i = 0; i < num; ++i)
            {
                int idx = allIndices[i];
                int resultOffset = i * (POSE_RESULT_COLUMNS);
                int preNMSOffset = idx * (POSE_RESULT_COLUMNS);

                // Copy detection and kpts data
                allPreNMS.Slice(preNMSOffset, POSE_RESULT_COLUMNS).CopyTo(allResult.Slice(resultOffset, POSE_RESULT_COLUMNS));
            }

            return result;
        }

        protected virtual void ScaleBoxesAndKpts(Mat result, (double width, double height) inputSize, (double width, double height) originalSize)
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

            float gain = MathF.Min(input_w / original_w, input_h / original_h);
            float pad_w = (input_w - original_w * gain) / 2;
            float pad_h = (input_h - original_h * gain) / 2;

            Span<float> allResult = result.AsSpan<float>();

            for (int i = 0; i < num; ++i)
            {
                int resultOffset = i * (POSE_RESULT_COLUMNS);
                float x1 = (allResult[resultOffset] - pad_w) / gain;
                float y1 = (allResult[resultOffset + 1] - pad_h) / gain;
                float x2 = (allResult[resultOffset + 2] - pad_w) / gain;
                float y2 = (allResult[resultOffset + 3] - pad_h) / gain;

                x1 = Math.Clamp(x1, 0, original_w);
                y1 = Math.Clamp(y1, 0, original_h);
                x2 = Math.Clamp(x2, 0, original_w);
                y2 = Math.Clamp(y2, 0, original_h);

                allResult[resultOffset] = x1;
                allResult[resultOffset + 1] = y1;
                allResult[resultOffset + 2] = x2;
                allResult[resultOffset + 3] = y2;

                int kptOffset = resultOffset + DETECTION_RESULT_COLUMNS;
                for (int j = 0; j < KPTS_COLUMNS; j += 3)
                {
                    allResult[kptOffset + j] = (allResult[kptOffset + j] - pad_w) / gain;
                    allResult[kptOffset + j + 1] = (allResult[kptOffset + j + 1] - pad_h) / gain;
                }
            }
        }

        protected virtual List<string> ReadClassNames(string filename)
        {
            return ClassLabelUtils.ReadClassNames(filename);
        }

        protected override void Dispose(bool disposing)
        {
            if (_disposed)
            {
                return;
            }

            if (disposing)
            {
                _poseEstimationNet?.Dispose();
                _poseEstimationNet = default;
                _forwardOutputList.Clear();
                _paddedImg?.Dispose();
                _paddedImg = null;
                _preNMS_Nx57?.Dispose();
                _preNMS_Nx57 = null;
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
