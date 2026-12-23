#if !UNITY_WSA_10_0

using System;
using System.Collections.Generic;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.DnnModule;

namespace OpenCVForUnity.Extensions.Worker.DnnModule.YOLOv8
{
    /// <summary>
    /// YOLOv8 instance segmenter using OpenCV DNN via <see cref="OpenCVDnnInferenceNet"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Concrete entry point for <see cref="YOLOv8InstanceSegmenterBase{TNet}"/> that loads the segmentation model through OpenCV <see cref="Net"/>.
    /// Also supports YOLOv5u, YOLOv9, YOLOv11, and YOLOv12 instance-segmentation models that share YOLOv8 input/output shapes.
    /// </para>
    /// <para>
    /// [Tested Models]
    /// yolov8n-seg.onnx
    /// yolov9c-seg.onnx
    /// yolov11n-seg.onnx
    /// </para>
    /// </remarks>
    public class YOLOv8InstanceSegmenter : YOLOv8InstanceSegmenterBase<OpenCVDnnInferenceNet>
    {
        // Public Methods
        /// <summary>
        /// Initializes a new instance of the <see cref="YOLOv8InstanceSegmenter"/> class.
        /// </summary>
        /// <param name="modelFilepath">Path to the model file (typically an ONNX file).</param>
        /// <param name="classesFilepath">Path to the text file containing class names.</param>
        /// <param name="inputSize">Input size for the network (default: 640x640).</param>
        /// <param name="confThreshold">Confidence threshold for filtering detections.</param>
        /// <param name="nmsThreshold">Non-maximum suppression threshold.</param>
        /// <param name="topK">Maximum number of output detections.</param>
        /// <param name="backend">OpenCV <see cref="Dnn"/> <c>DNN_BACKEND_*</c> constant.</param>
        /// <param name="target">OpenCV <see cref="Dnn"/> <c>DNN_TARGET_*</c> constant.</param>
        /// <param name="engine">
        /// OpenCV <see cref="Dnn"/> <c>ENGINE_*</c> constant used when loading the model (default: <c>ENGINE_AUTO</c>).
        /// <c>ENGINE_AUTO</c> resolves to <c>ENGINE_OPENCV</c>. <c>ENGINE_OPENCV</c> does not support non-CPU backends.
        /// Use <c>ENGINE_ORT</c> for the ONNX Runtime wrapper (ONNX models only; requires an OpenCV build with ONNX Runtime).
        /// </param>
        public YOLOv8InstanceSegmenter(string modelFilepath, string classesFilepath, Size inputSize,
            float confThreshold = 0.25f, float nmsThreshold = 0.45f, int topK = 300,
            int backend = Dnn.DNN_BACKEND_OPENCV, int target = Dnn.DNN_TARGET_CPU,
            int engine = Dnn.ENGINE_AUTO)
            : base(backend, target, engine)
        {
            if (string.IsNullOrEmpty(modelFilepath))
            {
                throw new ArgumentException("Model filepath cannot be empty.", nameof(modelFilepath));
            }

            if (inputSize == null)
            {
                throw new ArgumentNullException(nameof(inputSize), "Input size cannot be null.");
            }

            List<string> cachedUnconnectedOutLayersNames;
            OpenCVDnnInferenceNet segmentPredictionNet;
            try
            {
                segmentPredictionNet = OpenCVDnnInferenceDnn.ReadNet(modelFilepath, DnnEngine);
                segmentPredictionNet.SetPreferableBackend(DnnBackend);
                segmentPredictionNet.SetPreferableTarget(DnnTarget);
                cachedUnconnectedOutLayersNames = segmentPredictionNet.GetUnconnectedOutLayersNames();
            }
            catch (Exception e)
            {
                throw new ArgumentException(
                    "Failed to initialize DNN model. Invalid model file path or corrupted model file.", e);
            }

            InitializeYOLOv8InstanceSegmenterCore(segmentPredictionNet, cachedUnconnectedOutLayersNames, classesFilepath, inputSize,
                confThreshold, nmsThreshold, topK);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="YOLOv8InstanceSegmenter"/> class using typed OpenCV inference settings (recommended).
        /// </summary>
        /// <inheritdoc cref="YOLOv8InstanceSegmenter(string, string, Size, float, float, int, int, int, int)"/>
        /// <param name="backend">OpenCV DNN backend kind.</param>
        /// <param name="target">OpenCV DNN target kind.</param>
        /// <param name="engine">OpenCV DNN engine kind used when loading the model.</param>
        public YOLOv8InstanceSegmenter(string modelFilepath, string classesFilepath, Size inputSize,
            float confThreshold, float nmsThreshold, int topK,
            OpenCVDnnInferenceBackendKind backend,
            OpenCVDnnInferenceTargetKind target,
            OpenCVDnnInferenceEngineKind engine = OpenCVDnnInferenceEngineKind.Auto)
            : this(modelFilepath, classesFilepath, inputSize, confThreshold, nmsThreshold, topK,
                OpenCVDnnInferenceUtils.ToBackendId(backend),
                OpenCVDnnInferenceUtils.ToTargetId(target),
                OpenCVDnnInferenceUtils.ToEngineId(engine))
        {
        }
    }
}

#endif
