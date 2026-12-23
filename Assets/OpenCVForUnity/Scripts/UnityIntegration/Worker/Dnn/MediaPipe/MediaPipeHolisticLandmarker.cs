#if !UNITY_WSA_10_0

using System;
using OpenCVForUnity.DnnModule;

namespace OpenCVForUnity.UnityIntegration.Worker.DnnModule.MediaPipe
{
    /// <summary>
    /// Obsolete compatibility alias for <see cref="MediaPipeHolisticLandmarkerMultiBackend"/>.
    /// </summary>
    [Obsolete("Use MediaPipeHolisticLandmarkerMultiBackend instead.")]
    public class MediaPipeHolisticLandmarker : MediaPipeHolisticLandmarkerMultiBackend
    {
        // Public Methods
        /// <summary>
        /// Creates a holistic landmarker worker backed by pose, hand, and face models.
        /// </summary>
        /// <param name="poseDetectorModelFilepath">
        /// File path to the pose detector model.
        /// When <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/>, pass a path loadable by <c>Unity.InferenceEngine.ModelLoader.Load</c> (e.g. <c>.sentis</c>).
        /// </param>
        /// <param name="poseLandmarksModelFilepath">
        /// File path to the pose landmark model.
        /// When <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/>, same as the detector path convention.
        /// </param>
        /// <param name="handLandmarksModelFilepath">
        /// File path to the hand landmark model. <c>null</c> or empty disables hand-related outputs.
        /// </param>
        /// <param name="handRoiRefinementModelFilepath">
        /// File path to the hand ROI refinement model. <c>null</c> or empty disables hand-related outputs.
        /// </param>
        /// <param name="faceDetectorModelFilepath">
        /// File path to the face detector model. <c>null</c> or empty disables face-related outputs.
        /// </param>
        /// <param name="faceLandmarksModelFilepath">
        /// File path to the face landmark model. <c>null</c> or empty disables face-related outputs.
        /// </param>
        /// <param name="runningMode">Task running mode.</param>
        /// <param name="outputPoseSegmentationMasks">Whether pose segmentation masks are exposed in slot 4.</param>
        /// <param name="outputFaceBlendshapes">Whether face blendshapes are exposed in slot 5.</param>
        /// <param name="faceBlendshapesModelFilepath">File path to the face blendshapes model when blendshapes are enabled.</param>
        /// <param name="minFaceDetectionConfidence">Minimum confidence for face detections.</param>
        /// <param name="minFaceSuppressionThreshold">Suppression threshold for face detection filtering.</param>
        /// <param name="minFacePresenceConfidence">Minimum presence confidence for face landmark results.</param>
        /// <param name="minHandLandmarksConfidence">Minimum confidence for hand landmark results.</param>
        /// <param name="minPoseDetectionConfidence">Minimum confidence for pose detections.</param>
        /// <param name="minPoseSuppressionThreshold">Suppression threshold for pose detection filtering.</param>
        /// <param name="minPosePresenceConfidence">Minimum presence confidence for pose landmark results.</param>
        /// <param name="dnnBackend">
        /// Inference backend: an OpenCV <see cref="Dnn"/> <c>DNN_BACKEND_*</c> constant, or <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/>.
        /// When <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/> is selected, Sentis availability is validated by <see cref="MultiBackendNet.SetPreferableBackend"/>.
        /// </param>
        /// <param name="dnnTarget">
        /// Preferred DNN target: an OpenCV <see cref="Dnn"/> <c>DNN_TARGET_*</c> constant, or when <paramref name="dnnBackend"/> is
        /// <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/>, a Sentis runtime backend target id (e.g. from <see cref="SentisInferenceUtils.ToTargetId"/>).
        /// </param>
        public MediaPipeHolisticLandmarker(
            string poseDetectorModelFilepath,
            string poseLandmarksModelFilepath,
            string handLandmarksModelFilepath,
            string handRoiRefinementModelFilepath,
            string faceDetectorModelFilepath,
            string faceLandmarksModelFilepath,
            MediaPipeHolisticRunningMode runningMode = MediaPipeHolisticRunningMode.IMAGE,
            bool outputPoseSegmentationMasks = false,
            bool outputFaceBlendshapes = false,
            string faceBlendshapesModelFilepath = null,
            float minFaceDetectionConfidence = 0.5f,
            float minFaceSuppressionThreshold = 0.3f,
            float minFacePresenceConfidence = 0.5f,
            float minHandLandmarksConfidence = 0.5f,
            float minPoseDetectionConfidence = 0.5f,
            float minPoseSuppressionThreshold = 0.3f,
            float minPosePresenceConfidence = 0.5f,
            int dnnBackend = Dnn.DNN_BACKEND_OPENCV,
            int dnnTarget = Dnn.DNN_TARGET_CPU)
            : base(
                poseDetectorModelFilepath,
                poseLandmarksModelFilepath,
                handLandmarksModelFilepath,
                handRoiRefinementModelFilepath,
                faceDetectorModelFilepath,
                faceLandmarksModelFilepath,
                runningMode,
                outputPoseSegmentationMasks,
                outputFaceBlendshapes,
                faceBlendshapesModelFilepath,
                minFaceDetectionConfidence,
                minFaceSuppressionThreshold,
                minFacePresenceConfidence,
                minHandLandmarksConfidence,
                minPoseDetectionConfidence,
                minPoseSuppressionThreshold,
                minPosePresenceConfidence,
                dnnBackend,
                dnnTarget)
        {
        }
    }
}
#endif
