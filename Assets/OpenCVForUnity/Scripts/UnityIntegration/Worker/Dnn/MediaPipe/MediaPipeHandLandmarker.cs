#if !UNITY_WSA_10_0

using System;
using OpenCVForUnity.DnnModule;

namespace OpenCVForUnity.UnityIntegration.Worker.DnnModule.MediaPipe
{
    /// <summary>
    /// Obsolete compatibility alias for <see cref="MediaPipeHandLandmarkerMultiBackend"/>.
    /// </summary>
    [Obsolete("Use MediaPipeHandLandmarkerMultiBackend instead.")]
    public class MediaPipeHandLandmarker : MediaPipeHandLandmarkerMultiBackend
    {
        // Public Methods
        /// <summary>
        /// Creates a hand landmarker worker backed by a palm detector model and a hand landmark model.
        /// </summary>
        /// <param name="palmModelFilepath">
        /// File path to the palm detector model.
        /// When <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/>, pass the full path to a serialized model that <see cref="Unity.InferenceEngine.ModelLoader.Load(string)"/> can load (e.g. <c>.sentis</c>); the caller may rewrite the path from ONNX.
        /// </param>
        /// <param name="handLandmarksModelFilepath">
        /// File path to the hand landmarks model.
        /// When <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/>, as for palm, pass the full path to the Inference Engine serialized model.
        /// </param>
        /// <param name="runningMode">Task running mode.</param>
        /// <param name="numHands">Maximum number of hands to return.</param>
        /// <param name="minHandDetectionConfidence">Minimum confidence for palm detections.</param>
        /// <param name="minHandPresenceConfidence">Minimum presence confidence for landmark results.</param>
        /// <param name="minTrackingConfidence">Minimum tracking confidence to reuse the previous-frame rectangle.</param>
        /// <param name="dnnBackend">
        /// Inference backend: an OpenCV <see cref="Dnn"/> <c>DNN_BACKEND_*</c> constant, or <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/>.
        /// When <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/> is selected, Sentis availability is validated by <see cref="MultiBackendNet.SetPreferableBackend"/>.
        /// </param>
        /// <param name="dnnTarget">
        /// Preferred DNN target: an OpenCV <see cref="Dnn"/> <c>DNN_TARGET_*</c> constant, or when <paramref name="dnnBackend"/> is
        /// <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/>, a Sentis runtime backend target id (e.g. from <see cref="SentisInferenceUtils.ToTargetId"/>).
        /// </param>
        public MediaPipeHandLandmarker(
            string palmModelFilepath,
            string handLandmarksModelFilepath,
            MediaPipeHandRunningMode runningMode = MediaPipeHandRunningMode.IMAGE,
            int numHands = 1,
            float minHandDetectionConfidence = 0.5f,
            float minHandPresenceConfidence = 0.5f,
            float minTrackingConfidence = 0.5f,
            int dnnBackend = Dnn.DNN_BACKEND_OPENCV,
            int dnnTarget = Dnn.DNN_TARGET_CPU)
            : base(
                palmModelFilepath,
                handLandmarksModelFilepath,
                runningMode,
                numHands,
                minHandDetectionConfidence,
                minHandPresenceConfidence,
                minTrackingConfidence,
                dnnBackend,
                dnnTarget)
        {
        }
    }
}

#endif
