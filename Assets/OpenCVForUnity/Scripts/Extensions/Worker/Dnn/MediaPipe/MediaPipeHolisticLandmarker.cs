#if !UNITY_WSA_10_0

using System;
using System.Collections.Generic;
using OpenCVForUnity.DnnModule;

namespace OpenCVForUnity.Extensions.Worker.DnnModule.MediaPipe
{
    /// <summary>
    /// MediaPipe HolisticLandmarker using OpenCV DNN via <see cref="OpenCVDnnInferenceNet"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Concrete entry point for <see cref="MediaPipeHolisticLandmarkerBase{TNet}"/> that loads pose, hand, and face
    /// models through OpenCV <see cref="Net"/>. Pose models are required; hand and face models are optional and
    /// enabled when both paths in each pair are non-empty.
    /// </para>
    /// <para>
    /// Referring to:
    /// https://github.com/google-ai-edge/mediapipe
    /// </para>
    /// <para>
    /// [Tested Models]
    /// pose_detector.onnx https://raw.githubusercontent.com/EnoxSoftware/OpenCVForUnityExampleAssets/f4f791d5f330cdef388369f78120457f23f8998d/dnn/MediaPipeHolisticLandmarkerExample/pose_detector.onnx
    /// lite_pose_landmarks_detector.onnx https://raw.githubusercontent.com/EnoxSoftware/OpenCVForUnityExampleAssets/f4f791d5f330cdef388369f78120457f23f8998d/dnn/MediaPipeHolisticLandmarkerExample/lite_pose_landmarks_detector.onnx
    /// hand_landmarks_detector.onnx https://raw.githubusercontent.com/EnoxSoftware/OpenCVForUnityExampleAssets/f4f791d5f330cdef388369f78120457f23f8998d/dnn/MediaPipeHolisticLandmarkerExample/hand_landmarks_detector.onnx
    /// hand_roi_refinement.onnx https://raw.githubusercontent.com/EnoxSoftware/OpenCVForUnityExampleAssets/f4f791d5f330cdef388369f78120457f23f8998d/dnn/MediaPipeHolisticLandmarkerExample/hand_roi_refinement.onnx
    /// face_detector.onnx https://raw.githubusercontent.com/EnoxSoftware/OpenCVForUnityExampleAssets/f4f791d5f330cdef388369f78120457f23f8998d/dnn/MediaPipeHolisticLandmarkerExample/face_detector.onnx
    /// face_landmarks_detector.onnx https://raw.githubusercontent.com/EnoxSoftware/OpenCVForUnityExampleAssets/f4f791d5f330cdef388369f78120457f23f8998d/dnn/MediaPipeHolisticLandmarkerExample/face_landmarks_detector.onnx
    /// face_blendshapes.onnx https://raw.githubusercontent.com/EnoxSoftware/OpenCVForUnityExampleAssets/f4f791d5f330cdef388369f78120457f23f8998d/dnn/MediaPipeHolisticLandmarkerExample/face_blendshapes.onnx
    /// </para>
    /// </remarks>
    public class MediaPipeHolisticLandmarker : MediaPipeHolisticLandmarkerBase<OpenCVDnnInferenceNet>
    {
        // Public Methods
        /// <summary>
        /// Creates a holistic landmarker worker backed by pose, hand, and face models.
        /// </summary>
        /// <param name="poseDetectorModelFilepath">File path to the pose detector model (typically an ONNX file).</param>
        /// <param name="poseLandmarksModelFilepath">File path to the pose landmark model (typically an ONNX file).</param>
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
        /// <param name="backend">OpenCV <see cref="Dnn"/> <c>DNN_BACKEND_*</c> constant.</param>
        /// <param name="target">OpenCV <see cref="Dnn"/> <c>DNN_TARGET_*</c> constant.</param>
        /// <param name="engine">
        /// OpenCV <see cref="Dnn"/> <c>ENGINE_*</c> constant used when loading models (default: <c>ENGINE_AUTO</c>).
        /// <c>ENGINE_AUTO</c> resolves to <c>ENGINE_OPENCV</c>. <c>ENGINE_OPENCV</c> does not support non-CPU backends.
        /// Use <c>ENGINE_ORT</c> for the ONNX Runtime wrapper (ONNX models only; requires an OpenCV build with ONNX Runtime).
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
            int backend = Dnn.DNN_BACKEND_OPENCV,
            int target = Dnn.DNN_TARGET_CPU,
            int engine = Dnn.ENGINE_AUTO)
            : base(backend, target, engine)
        {
            if (string.IsNullOrEmpty(poseDetectorModelFilepath))
            {
                throw new ArgumentException("The pose detector model file path is not specified.", nameof(poseDetectorModelFilepath));
            }

            if (string.IsNullOrEmpty(poseLandmarksModelFilepath))
            {
                throw new ArgumentException("The pose landmarks model file path is not specified.", nameof(poseLandmarksModelFilepath));
            }

            bool handsNeeded = !string.IsNullOrWhiteSpace(handLandmarksModelFilepath)
                && !string.IsNullOrWhiteSpace(handRoiRefinementModelFilepath);
            bool faceNeeded = !string.IsNullOrWhiteSpace(faceDetectorModelFilepath)
                && !string.IsNullOrWhiteSpace(faceLandmarksModelFilepath);
            bool blendshapesNeeded = outputFaceBlendshapes
                && faceNeeded
                && !string.IsNullOrWhiteSpace(faceBlendshapesModelFilepath);

            if (outputFaceBlendshapes && faceNeeded && string.IsNullOrWhiteSpace(faceBlendshapesModelFilepath))
            {
                throw new ArgumentException(
                    "A face_blendshapes model path is required when output_face_blendshapes is true, matching the upstream Task InvalidArgument intent.",
                    nameof(faceBlendshapesModelFilepath));
            }

            try
            {
                OpenCVDnnInferenceNet poseDetectorNet = OpenCVDnnInferenceDnn.ReadNet(poseDetectorModelFilepath, DnnEngine);
                poseDetectorNet.SetPreferableBackend(DnnBackend);
                poseDetectorNet.SetPreferableTarget(DnnTarget);
                OpenCVDnnInferenceNet poseLandmarksNet = OpenCVDnnInferenceDnn.ReadNet(poseLandmarksModelFilepath, DnnEngine);
                poseLandmarksNet.SetPreferableBackend(DnnBackend);
                poseLandmarksNet.SetPreferableTarget(DnnTarget);

                OpenCVDnnInferenceNet handLandmarksNet = null;
                OpenCVDnnInferenceNet handRoiRefinementNet = null;
                List<string> handLandmarksNetOutLayerNames = null;
                List<string> handRoiRefinementNetOutLayerNames = null;
                if (handsNeeded)
                {
                    handLandmarksNet = OpenCVDnnInferenceDnn.ReadNet(handLandmarksModelFilepath, DnnEngine);
                    handLandmarksNet.SetPreferableBackend(DnnBackend);
                    handLandmarksNet.SetPreferableTarget(DnnTarget);
                    handLandmarksNetOutLayerNames = handLandmarksNet.GetUnconnectedOutLayersNames();

                    handRoiRefinementNet = OpenCVDnnInferenceDnn.ReadNet(handRoiRefinementModelFilepath, DnnEngine);
                    handRoiRefinementNet.SetPreferableBackend(DnnBackend);
                    handRoiRefinementNet.SetPreferableTarget(DnnTarget);
                    handRoiRefinementNetOutLayerNames = handRoiRefinementNet.GetUnconnectedOutLayersNames();
                }

                OpenCVDnnInferenceNet faceDetectorNet = null;
                OpenCVDnnInferenceNet faceLandmarksNet = null;
                List<string> hfFaceDetectorOutLayerNames = null;
                List<string> hfFaceLandmarksNetOutLayerNames = null;
                if (faceNeeded)
                {
                    faceDetectorNet = OpenCVDnnInferenceDnn.ReadNet(faceDetectorModelFilepath, DnnEngine);
                    faceDetectorNet.SetPreferableBackend(DnnBackend);
                    faceDetectorNet.SetPreferableTarget(DnnTarget);
                    faceLandmarksNet = OpenCVDnnInferenceDnn.ReadNet(faceLandmarksModelFilepath, DnnEngine);
                    faceLandmarksNet.SetPreferableBackend(DnnBackend);
                    faceLandmarksNet.SetPreferableTarget(DnnTarget);

                    hfFaceDetectorOutLayerNames = faceDetectorNet.GetUnconnectedOutLayersNames();
                    hfFaceLandmarksNetOutLayerNames = faceLandmarksNet.GetUnconnectedOutLayersNames();
                }

                OpenCVDnnInferenceNet faceBlendshapesNet = null;
                List<string> hfFaceBlendshapesNetOutLayerNames = null;
                if (blendshapesNeeded)
                {
                    faceBlendshapesNet = OpenCVDnnInferenceDnn.ReadNet(faceBlendshapesModelFilepath, DnnEngine);
                    faceBlendshapesNet.SetPreferableBackend(DnnBackend);
                    faceBlendshapesNet.SetPreferableTarget(DnnTarget);
                    hfFaceBlendshapesNetOutLayerNames = faceBlendshapesNet.GetUnconnectedOutLayersNames();
                }

                InitializeHolisticLandmarkerCore(
                    poseDetectorNet,
                    poseLandmarksNet,
                    handLandmarksNet,
                    handRoiRefinementNet,
                    faceDetectorNet,
                    faceLandmarksNet,
                    faceBlendshapesNet,
                    handLandmarksNetOutLayerNames,
                    handRoiRefinementNetOutLayerNames,
                    hfFaceDetectorOutLayerNames,
                    hfFaceLandmarksNetOutLayerNames,
                    hfFaceBlendshapesNetOutLayerNames,
                    runningMode,
                    outputPoseSegmentationMasks,
                    outputFaceBlendshapes,
                    minFaceDetectionConfidence,
                    minFaceSuppressionThreshold,
                    minFacePresenceConfidence,
                    minHandLandmarksConfidence,
                    minPoseDetectionConfidence,
                    minPoseSuppressionThreshold,
                    minPosePresenceConfidence);
            }
            catch (Exception e)
            {
                throw new ArgumentException(
                    "Failed to initialize the DNN models for Holistic Landmarker. Check the model paths and file contents.", e);
            }
        }

        /// <summary>
        /// Creates a holistic landmarker worker using typed OpenCV inference settings (recommended).
        /// </summary>
        /// <inheritdoc cref="MediaPipeHolisticLandmarker(string, string, string, string, string, string, MediaPipeHolisticRunningMode, bool, bool, string, float, float, float, float, float, float, float, int, int, int)"/>
        /// <param name="backend">OpenCV DNN backend kind.</param>
        /// <param name="target">OpenCV DNN target kind.</param>
        /// <param name="engine">OpenCV DNN engine kind used when loading models.</param>
        public MediaPipeHolisticLandmarker(
            string poseDetectorModelFilepath,
            string poseLandmarksModelFilepath,
            string handLandmarksModelFilepath,
            string handRoiRefinementModelFilepath,
            string faceDetectorModelFilepath,
            string faceLandmarksModelFilepath,
            MediaPipeHolisticRunningMode runningMode,
            bool outputPoseSegmentationMasks,
            bool outputFaceBlendshapes,
            string faceBlendshapesModelFilepath,
            float minFaceDetectionConfidence,
            float minFaceSuppressionThreshold,
            float minFacePresenceConfidence,
            float minHandLandmarksConfidence,
            float minPoseDetectionConfidence,
            float minPoseSuppressionThreshold,
            float minPosePresenceConfidence,
            OpenCVDnnInferenceBackendKind backend,
            OpenCVDnnInferenceTargetKind target,
            OpenCVDnnInferenceEngineKind engine = OpenCVDnnInferenceEngineKind.Auto)
            : this(poseDetectorModelFilepath, poseLandmarksModelFilepath, handLandmarksModelFilepath,
                handRoiRefinementModelFilepath, faceDetectorModelFilepath, faceLandmarksModelFilepath,
                runningMode, outputPoseSegmentationMasks, outputFaceBlendshapes, faceBlendshapesModelFilepath,
                minFaceDetectionConfidence, minFaceSuppressionThreshold, minFacePresenceConfidence,
                minHandLandmarksConfidence, minPoseDetectionConfidence, minPoseSuppressionThreshold,
                minPosePresenceConfidence,
                OpenCVDnnInferenceUtils.ToBackendId(backend),
                OpenCVDnnInferenceUtils.ToTargetId(target),
                OpenCVDnnInferenceUtils.ToEngineId(engine))
        {
        }
    }
}

#endif
