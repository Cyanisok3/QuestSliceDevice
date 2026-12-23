#if !UNITY_WSA_10_0

using System;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.DnnModule;

namespace OpenCVForUnity.UnityIntegration.Worker.DnnModule.YOLOv8
{
    /// <summary>
    /// Obsolete compatibility alias for <see cref="YOLOv8InstanceSegmenterMultiBackend"/>.
    /// </summary>
    [Obsolete("Use YOLOv8InstanceSegmenterMultiBackend instead.")]
    public class YOLOv8InstanceSegmenter : YOLOv8InstanceSegmenterMultiBackend
    {
        // Public Methods
        /// <summary>
        /// Initializes a new instance of the <see cref="YOLOv8InstanceSegmenter"/> class.
        /// </summary>
        /// <param name="modelFilepath">Path to the ONNX model file. For OpenCV, typically an ONNX file; when <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/>, a serialized path that <see cref="Unity.InferenceEngine.ModelLoader.Load(string)"/> can load.</param>
        /// <param name="classesFilepath">Path to the text file containing class names.</param>
        /// <param name="inputSize">Input size for the network (default: 640x640).</param>
        /// <param name="confThreshold">Confidence threshold for filtering detections.</param>
        /// <param name="nmsThreshold">Non-maximum suppression threshold.</param>
        /// <param name="topK">Maximum number of output detections.</param>
        /// <param name="backend">
        /// Preferred DNN backend: an OpenCV <see cref="Dnn"/> <c>DNN_BACKEND_*</c> constant, or <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/>.
        /// When <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/> is selected, Sentis availability is validated by <see cref="MultiBackendNet.SetPreferableBackend"/>.
        /// </param>
        /// <param name="target">
        /// Preferred DNN target: an OpenCV <see cref="Dnn"/> <c>DNN_TARGET_*</c> constant, or when <paramref name="backend"/> is
        /// <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/>, a Sentis runtime backend target id (e.g. from <see cref="SentisInferenceUtils.ToTargetId"/>).
        /// </param>
        public YOLOv8InstanceSegmenter(string modelFilepath, string classesFilepath, Size inputSize,
            float confThreshold = 0.25f, float nmsThreshold = 0.45f, int topK = 300,
            int backend = Dnn.DNN_BACKEND_OPENCV, int target = Dnn.DNN_TARGET_CPU)
            : base(modelFilepath, classesFilepath, inputSize, confThreshold, nmsThreshold, topK, backend, target)
        {
        }
    }
}
#endif
