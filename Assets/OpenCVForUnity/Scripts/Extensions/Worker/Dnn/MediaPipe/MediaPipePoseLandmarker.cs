#if !UNITY_WSA_10_0

using System;
using System.Collections.Generic;
using OpenCVForUnity.DnnModule;

namespace OpenCVForUnity.Extensions.Worker.DnnModule.MediaPipe
{
    /// <summary>
    /// MediaPipe PoseLandmarker using OpenCV DNN via <see cref="OpenCVDnnInferenceNet"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Concrete entry point for <see cref="MediaPipePoseLandmarkerBase{TNet}"/> that loads pose detection and
    /// pose landmark models through OpenCV <see cref="Net"/>.
    /// </para>
    /// <para>
    /// Referring to:
    /// https://github.com/google-ai-edge/mediapipe
    /// </para>
    /// <para>
    /// [Tested Models]
    /// pose_detector.onnx https://raw.githubusercontent.com/EnoxSoftware/OpenCVForUnityExampleAssets/f4f791d5f330cdef388369f78120457f23f8998d/dnn/MediaPipePoseLandmarkerExample/pose_detector.onnx
    /// full_pose_landmarks_detector.onnx https://raw.githubusercontent.com/EnoxSoftware/OpenCVForUnityExampleAssets/f4f791d5f330cdef388369f78120457f23f8998d/dnn/MediaPipePoseLandmarkerExample/full_pose_landmarks_detector.onnx
    /// heavy_pose_landmarks_detector.onnx https://raw.githubusercontent.com/EnoxSoftware/OpenCVForUnityExampleAssets/f4f791d5f330cdef388369f78120457f23f8998d/dnn/MediaPipePoseLandmarkerExample/heavy_pose_landmarks_detector.onnx
    /// lite_pose_landmarks_detector.onnx https://raw.githubusercontent.com/EnoxSoftware/OpenCVForUnityExampleAssets/f4f791d5f330cdef388369f78120457f23f8998d/dnn/MediaPipePoseLandmarkerExample/lite_pose_landmarks_detector.onnx
    /// </para>
    /// </remarks>
    public class MediaPipePoseLandmarker : MediaPipePoseLandmarkerBase<OpenCVDnnInferenceNet>
    {
        // Public Methods
        /// <summary>
        /// Creates a pose landmarker worker backed by a pose detector model and a pose landmark model.
        /// </summary>
        /// <param name="poseDetectorModelFilepath">File path to the pose detection model (typically an ONNX file).</param>
        /// <param name="poseLandmarksModelFilepath">File path to the pose landmark model (typically an ONNX file).</param>
        /// <param name="runningMode">Task running mode.</param>
        /// <param name="numPoses">Maximum number of poses to return.</param>
        /// <param name="minPoseDetectionConfidence">Minimum confidence for pose detections.</param>
        /// <param name="minPosePresenceConfidence">Minimum presence confidence for landmark results.</param>
        /// <param name="minTrackingConfidence">Minimum tracking confidence to reuse the previous-frame rectangle.</param>
        /// <param name="outputSegmentationMasks">When true, enables per-pose segmentation mask output.</param>
        /// <param name="backend">OpenCV <see cref="Dnn"/> <c>DNN_BACKEND_*</c> constant.</param>
        /// <param name="target">OpenCV <see cref="Dnn"/> <c>DNN_TARGET_*</c> constant.</param>
        /// <param name="engine">
        /// OpenCV <see cref="Dnn"/> <c>ENGINE_*</c> constant used when loading models (default: <c>ENGINE_AUTO</c>).
        /// <c>ENGINE_AUTO</c> resolves to <c>ENGINE_OPENCV</c>. <c>ENGINE_OPENCV</c> does not support non-CPU backends.
        /// Use <c>ENGINE_ORT</c> for the ONNX Runtime wrapper (ONNX models only; requires an OpenCV build with ONNX Runtime).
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
            int backend = Dnn.DNN_BACKEND_OPENCV,
            int target = Dnn.DNN_TARGET_CPU,
            int engine = Dnn.ENGINE_AUTO)
            : base(backend, target, engine)
        {
            if (string.IsNullOrEmpty(poseDetectorModelFilepath))
            {
                throw new ArgumentException("The pose detection model file path is not specified.", nameof(poseDetectorModelFilepath));
            }

            if (string.IsNullOrEmpty(poseLandmarksModelFilepath))
            {
                throw new ArgumentException("The pose landmarks model file path is not specified.", nameof(poseLandmarksModelFilepath));
            }

            try
            {
                OpenCVDnnInferenceNet poseDetectorNet = OpenCVDnnInferenceDnn.ReadNet(poseDetectorModelFilepath, DnnEngine);
                poseDetectorNet.SetPreferableBackend(DnnBackend);
                poseDetectorNet.SetPreferableTarget(DnnTarget);
                List<string> poseDetectorOutLayerNames = poseDetectorNet.GetUnconnectedOutLayersNames();

                OpenCVDnnInferenceNet poseLandmarksNet = OpenCVDnnInferenceDnn.ReadNet(poseLandmarksModelFilepath, DnnEngine);
                poseLandmarksNet.SetPreferableBackend(DnnBackend);
                poseLandmarksNet.SetPreferableTarget(DnnTarget);
                List<string> poseLandmarksOutLayerNames = poseLandmarksNet.GetUnconnectedOutLayersNames();

                InitializePoseLandmarkerCore(
                    poseDetectorNet,
                    poseLandmarksNet,
                    poseDetectorOutLayerNames,
                    poseLandmarksOutLayerNames,
                    runningMode,
                    numPoses,
                    minPoseDetectionConfidence,
                    minPosePresenceConfidence,
                    minTrackingConfidence,
                    outputSegmentationMasks);
            }
            catch (Exception e)
            {
                throw new ArgumentException(
                    "Failed to initialize the DNN models for Pose Landmarker. Check the model paths and file contents.", e);
            }
        }

        /// <summary>
        /// Creates a pose landmarker worker using typed OpenCV inference settings (recommended).
        /// </summary>
        /// <inheritdoc cref="MediaPipePoseLandmarker(string, string, MediaPipePoseRunningMode, int, float, float, float, bool, int, int, int)"/>
        /// <param name="backend">OpenCV DNN backend kind.</param>
        /// <param name="target">OpenCV DNN target kind.</param>
        /// <param name="engine">OpenCV DNN engine kind used when loading models.</param>
        public MediaPipePoseLandmarker(
            string poseDetectorModelFilepath,
            string poseLandmarksModelFilepath,
            MediaPipePoseRunningMode runningMode,
            int numPoses,
            float minPoseDetectionConfidence,
            float minPosePresenceConfidence,
            float minTrackingConfidence,
            bool outputSegmentationMasks,
            OpenCVDnnInferenceBackendKind backend,
            OpenCVDnnInferenceTargetKind target,
            OpenCVDnnInferenceEngineKind engine = OpenCVDnnInferenceEngineKind.Auto)
            : this(poseDetectorModelFilepath, poseLandmarksModelFilepath, runningMode, numPoses,
                minPoseDetectionConfidence, minPosePresenceConfidence, minTrackingConfidence, outputSegmentationMasks,
                OpenCVDnnInferenceUtils.ToBackendId(backend),
                OpenCVDnnInferenceUtils.ToTargetId(target),
                OpenCVDnnInferenceUtils.ToEngineId(engine))
        {
        }
    }
}

#endif
