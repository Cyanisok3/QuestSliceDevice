#if !UNITY_WSA_10_0

using System;
using OpenCVForUnity.DnnModule;

namespace OpenCVForUnity.UnityIntegration.Worker.DnnModule.MediaPipe
{
    /// <summary>
    /// Obsolete compatibility alias for <see cref="MediaPipePoseLandmarkerMultiBackend"/>.
    /// </summary>
    [Obsolete("Use MediaPipePoseLandmarkerMultiBackend instead.")]
    public class MediaPipePoseLandmarker : MediaPipePoseLandmarkerMultiBackend
    {
        // Public Methods
        /// <summary>
        /// Creates a pose landmarker worker backed by a pose detector model and a pose landmark model.
        /// </summary>
        /// <param name="poseDetectorModelFilepath">
        /// File path to the pose detection model.
        /// When <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/>, pass the full path to a serialized model that <see cref="Unity.InferenceEngine.ModelLoader.Load(string)"/> can load (e.g. <c>.sentis</c>); the caller may rewrite the path from ONNX.
        /// </param>
        /// <param name="poseLandmarksModelFilepath">
        /// File path to the pose landmark model.
        /// When <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/>, as for the detector, pass the full path to the Inference Engine serialized model.
        /// </param>
        /// <param name="runningMode">Task running mode.</param>
        /// <param name="numPoses">Maximum number of poses to return.</param>
        /// <param name="minPoseDetectionConfidence">Minimum confidence for pose detections.</param>
        /// <param name="minPosePresenceConfidence">Minimum presence confidence for landmark results.</param>
        /// <param name="minTrackingConfidence">Minimum tracking confidence to reuse the previous-frame rectangle.</param>
        /// <param name="outputSegmentationMasks">When true, enables per-pose segmentation mask output.</param>
        /// <param name="dnnBackend">
        /// Inference backend: an OpenCV <see cref="Dnn"/> <c>DNN_BACKEND_*</c> constant, or <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/>.
        /// When <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/> is selected, Sentis availability is validated by <see cref="MultiBackendNet.SetPreferableBackend"/>.
        /// </param>
        /// <param name="dnnTarget">
        /// Preferred DNN target: an OpenCV <see cref="Dnn"/> <c>DNN_TARGET_*</c> constant, or when <paramref name="dnnBackend"/> is
        /// <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/>, a Sentis runtime backend target id (e.g. from <see cref="SentisInferenceUtils.ToTargetId"/>).
        /// </param>
        public MediaPipePoseLandmarker(
            string poseDetectorModelFilepath,
            string poseLandmarksModelFilepath,
            MediaPipePoseRunningMode runningMode = MediaPipePoseRunningMode.IMAGE,
            int numPoses = 1,
            float minPoseDetectionConfidence = 0.5f,
            float minPosePresenceConfidence = 0.5f,
            float minTrackingConfidence = 0.5f,
            bool outputSegmentationMasks = false,
            int dnnBackend = Dnn.DNN_BACKEND_OPENCV,
            int dnnTarget = Dnn.DNN_TARGET_CPU)
            : base(
                poseDetectorModelFilepath,
                poseLandmarksModelFilepath,
                runningMode,
                numPoses,
                minPoseDetectionConfidence,
                minPosePresenceConfidence,
                minTrackingConfidence,
                outputSegmentationMasks,
                dnnBackend,
                dnnTarget)
        {
        }
    }
}

#endif
