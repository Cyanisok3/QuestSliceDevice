#if !UNITY_WSA_10_0

using System;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.DnnModule;

namespace OpenCVForUnity.UnityIntegration.Worker.DnnModule.YOLOv5
{
    /// <summary>
    /// Obsolete compatibility alias for <see cref="YOLOv5ImageClassifierMultiBackend"/>.
    /// </summary>
    [Obsolete("Use YOLOv5ImageClassifierMultiBackend instead.")]
    public class YOLOv5ImageClassifier : YOLOv5ImageClassifierMultiBackend
    {
        // Public Methods
        /// <summary>
        /// Initializes a new instance of the <see cref="YOLOv5ImageClassifier"/> class.
        /// </summary>
        /// <param name="modelFilepath">Path to the ONNX model file. For OpenCV, typically an ONNX file; when <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/>, a serialized path that <see cref="Unity.InferenceEngine.ModelLoader.Load(string)"/> can load.</param>
        /// <param name="classesFilepath">Path to the text file containing class names.</param>
        /// <param name="inputSize">Input size for the network (default: 224x224).</param>
        /// <param name="backend">
        /// Preferred DNN backend: an OpenCV <see cref="Dnn"/> <c>DNN_BACKEND_*</c> constant, or <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/>.
        /// When <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/> is selected, Sentis availability is validated by <see cref="MultiBackendNet.SetPreferableBackend"/>.
        /// </param>
        /// <param name="target">
        /// Preferred DNN target: an OpenCV <see cref="Dnn"/> <c>DNN_TARGET_*</c> constant, or when <paramref name="backend"/> is
        /// <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/>, a Sentis runtime backend target id (e.g. from <see cref="SentisInferenceUtils.ToTargetId"/>).
        /// </param>
        public YOLOv5ImageClassifier(string modelFilepath, string classesFilepath, Size inputSize,
            int backend = Dnn.DNN_BACKEND_OPENCV, int target = Dnn.DNN_TARGET_CPU)
            : base(modelFilepath, classesFilepath, inputSize, backend, target)
        {
        }
    }
}
#endif
