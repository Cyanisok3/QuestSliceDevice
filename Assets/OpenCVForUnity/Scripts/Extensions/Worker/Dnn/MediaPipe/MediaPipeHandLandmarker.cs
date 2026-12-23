#if !UNITY_WSA_10_0

using System;
using System.Collections.Generic;
using OpenCVForUnity.DnnModule;

namespace OpenCVForUnity.Extensions.Worker.DnnModule.MediaPipe
{
    /// <summary>
    /// MediaPipe HandLandmarker using OpenCV DNN via <see cref="OpenCVDnnInferenceNet"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Concrete entry point for <see cref="MediaPipeHandLandmarkerBase{TNet}"/> that loads palm detection and
    /// hand landmark models through OpenCV <see cref="Net"/>.
    /// </para>
    /// <para>
    /// Referring to:
    /// https://github.com/google-ai-edge/mediapipe
    /// </para>
    /// <para>
    /// [Tested Models]
    /// hand_detector.onnx https://raw.githubusercontent.com/EnoxSoftware/OpenCVForUnityExampleAssets/f4f791d5f330cdef388369f78120457f23f8998d/dnn/MediaPipeHandLandmarkerExample/hand_detector.onnx
    /// hand_landmarks_detector.onnx https://raw.githubusercontent.com/EnoxSoftware/OpenCVForUnityExampleAssets/f4f791d5f330cdef388369f78120457f23f8998d/dnn/MediaPipeHandLandmarkerExample/hand_landmarks_detector.onnx
    /// </para>
    /// </remarks>
    public class MediaPipeHandLandmarker : MediaPipeHandLandmarkerBase<OpenCVDnnInferenceNet>
    {
        // Public Methods
        /// <summary>
        /// Creates a hand landmarker worker backed by a palm detector model and a hand landmark model.
        /// </summary>
        /// <param name="palmModelFilepath">File path to the palm detection model (typically an ONNX file).</param>
        /// <param name="handLandmarksModelFilepath">File path to the hand landmark model (typically an ONNX file).</param>
        /// <param name="runningMode">Task running mode.</param>
        /// <param name="numHands">Maximum number of hands to return.</param>
        /// <param name="minHandDetectionConfidence">Minimum confidence for palm detections.</param>
        /// <param name="minHandPresenceConfidence">Minimum presence confidence for landmark results.</param>
        /// <param name="minTrackingConfidence">Minimum tracking confidence to reuse the previous-frame rectangle.</param>
        /// <param name="backend">OpenCV <see cref="Dnn"/> <c>DNN_BACKEND_*</c> constant.</param>
        /// <param name="target">OpenCV <see cref="Dnn"/> <c>DNN_TARGET_*</c> constant.</param>
        /// <param name="engine">
        /// OpenCV <see cref="Dnn"/> <c>ENGINE_*</c> constant used when loading models (default: <c>ENGINE_AUTO</c>).
        /// <c>ENGINE_AUTO</c> resolves to <c>ENGINE_OPENCV</c>. <c>ENGINE_OPENCV</c> does not support non-CPU backends.
        /// Use <c>ENGINE_ORT</c> for the ONNX Runtime wrapper (ONNX models only; requires an OpenCV build with ONNX Runtime).
        /// </param>
        public MediaPipeHandLandmarker(
            string palmModelFilepath,
            string handLandmarksModelFilepath,
            MediaPipeHandRunningMode runningMode = MediaPipeHandRunningMode.IMAGE,
            int numHands = 1,
            float minHandDetectionConfidence = 0.5f,
            float minHandPresenceConfidence = 0.5f,
            float minTrackingConfidence = 0.5f,
            int backend = Dnn.DNN_BACKEND_OPENCV,
            int target = Dnn.DNN_TARGET_CPU,
            int engine = Dnn.ENGINE_AUTO)
            : base(backend, target, engine)
        {
            if (string.IsNullOrEmpty(palmModelFilepath))
            {
                throw new ArgumentException("The palm detection model file path is not specified.", nameof(palmModelFilepath));
            }

            if (string.IsNullOrEmpty(handLandmarksModelFilepath))
            {
                throw new ArgumentException("The hand landmarks model file path is not specified.", nameof(handLandmarksModelFilepath));
            }

            try
            {
                OpenCVDnnInferenceNet palmNet = OpenCVDnnInferenceDnn.ReadNet(palmModelFilepath, DnnEngine);
                palmNet.SetPreferableBackend(DnnBackend);
                palmNet.SetPreferableTarget(DnnTarget);
                List<string> palmOutLayerNames = palmNet.GetUnconnectedOutLayersNames();

                OpenCVDnnInferenceNet handLandmarksNet = OpenCVDnnInferenceDnn.ReadNet(handLandmarksModelFilepath, DnnEngine);
                handLandmarksNet.SetPreferableBackend(DnnBackend);
                handLandmarksNet.SetPreferableTarget(DnnTarget);
                List<string> handLandmarksOutLayerNames = handLandmarksNet.GetUnconnectedOutLayersNames();

                InitializeHandLandmarkerCore(
                    palmNet,
                    handLandmarksNet,
                    palmOutLayerNames,
                    handLandmarksOutLayerNames,
                    runningMode,
                    numHands,
                    minHandDetectionConfidence,
                    minHandPresenceConfidence,
                    minTrackingConfidence);
            }
            catch (Exception e)
            {
                throw new ArgumentException(
                    "Failed to initialize the DNN models for Hand Landmarker. Check the model paths and file contents.", e);
            }
        }

        /// <summary>
        /// Creates a hand landmarker worker using typed OpenCV inference settings (recommended).
        /// </summary>
        /// <inheritdoc cref="MediaPipeHandLandmarker(string, string, MediaPipeHandRunningMode, int, float, float, float, int, int, int)"/>
        /// <param name="backend">OpenCV DNN backend kind.</param>
        /// <param name="target">OpenCV DNN target kind.</param>
        /// <param name="engine">OpenCV DNN engine kind used when loading models.</param>
        public MediaPipeHandLandmarker(
            string palmModelFilepath,
            string handLandmarksModelFilepath,
            MediaPipeHandRunningMode runningMode,
            int numHands,
            float minHandDetectionConfidence,
            float minHandPresenceConfidence,
            float minTrackingConfidence,
            OpenCVDnnInferenceBackendKind backend,
            OpenCVDnnInferenceTargetKind target,
            OpenCVDnnInferenceEngineKind engine = OpenCVDnnInferenceEngineKind.Auto)
            : this(palmModelFilepath, handLandmarksModelFilepath, runningMode, numHands,
                minHandDetectionConfidence, minHandPresenceConfidence, minTrackingConfidence,
                OpenCVDnnInferenceUtils.ToBackendId(backend),
                OpenCVDnnInferenceUtils.ToTargetId(target),
                OpenCVDnnInferenceUtils.ToEngineId(engine))
        {
        }
    }
}

#endif
