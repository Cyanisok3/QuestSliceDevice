#if !UNITY_WSA_10_0

using System;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.DnnModule;

namespace OpenCVForUnity.UnityIntegration.Worker.DnnModule
{
    /// <summary>
    /// Obsolete compatibility alias for <see cref="OpenCVForUnity.Extensions.Worker.DnnModule.YuNetV2FaceDetector"/>.
    /// </summary>
    [Obsolete("Use OpenCVForUnity.Extensions.Worker.DnnModule.YuNetV2FaceDetector. This compatibility type will be removed in a future version.")]
    public class YuNetV2FaceDetector : OpenCVForUnity.Extensions.Worker.DnnModule.YuNetV2FaceDetector
    {
        // Public Methods
        /// <summary>
        /// Initializes a new instance of the YuNetV2FaceDetector class.
        /// </summary>
        /// <param name="modelFilepath">Path to the model file.</param>
        /// <param name="configFilepath">Path to the config file.</param>
        /// <param name="inputSize">Input size for the network (default: 320x320).</param>
        /// <param name="confThreshold">Confidence threshold for filtering detections.</param>
        /// <param name="nmsThreshold">Non-maximum suppression threshold.</param>
        /// <param name="topK">Maximum number of output detections.</param>
        /// <param name="backend">Preferred DNN backend.</param>
        /// <param name="target">Preferred DNN target device.</param>
        public YuNetV2FaceDetector(string modelFilepath, string configFilepath, Size inputSize, float confThreshold = 0.6f,
            float nmsThreshold = 0.3f, int topK = 100,
            int backend = Dnn.DNN_BACKEND_OPENCV, int target = Dnn.DNN_TARGET_CPU)
            : base(modelFilepath, configFilepath, inputSize, confThreshold, nmsThreshold, topK, backend, target)
        {
        }
    }
}
#endif
