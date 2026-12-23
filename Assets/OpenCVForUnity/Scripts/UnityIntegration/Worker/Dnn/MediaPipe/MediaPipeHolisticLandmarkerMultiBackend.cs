#if !UNITY_WSA_10_0

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.DnnModule;
using OpenCVForUnity.Extensions.Worker.DnnModule;
using OpenCVForUnity.Extensions.Worker.DnnModule.MediaPipe;

namespace OpenCVForUnity.UnityIntegration.Worker.DnnModule.MediaPipe
{
    /// <summary>
    /// MediaPipe HolisticLandmarker with Unity multi-backend inference (OpenCV DNN and Sentis).
    /// </summary>
    /// <remarks>
    /// <para>
    /// This is the primary Unity entry point for MediaPipe HolisticLandmarker. Inference runs through
    /// <see cref="MultiBackendNet"/>, which supports OpenCV DNN and Unity Sentis backends.
    /// For OpenCV-DNN-only usage, use
    /// <see cref="OpenCVForUnity.Extensions.Worker.DnnModule.MediaPipe.MediaPipeHolisticLandmarker"/> instead.
    /// </para>
    /// </remarks>
    public partial class MediaPipeHolisticLandmarkerMultiBackend : MediaPipeHolisticLandmarkerBase<MultiBackendNet>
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
        /// <param name="engine">
        /// OpenCV <see cref="Dnn"/> <c>ENGINE_*</c> constant used when loading the OpenCV path (default: <c>ENGINE_AUTO</c>).
        /// Ignored when <paramref name="dnnBackend"/> is <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/>.
        /// <c>ENGINE_AUTO</c> resolves to <c>ENGINE_OPENCV</c>. <c>ENGINE_OPENCV</c> does not support non-CPU backends.
        /// Use <c>ENGINE_ORT</c> for the ONNX Runtime wrapper (ONNX models only; requires an OpenCV build with ONNX Runtime).
        /// </param>
        public MediaPipeHolisticLandmarkerMultiBackend(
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
            int dnnTarget = Dnn.DNN_TARGET_CPU,
            int engine = Dnn.ENGINE_AUTO)
            : base(dnnBackend, dnnTarget, engine)
        {
            if (string.IsNullOrEmpty(poseDetectorModelFilepath))
            {
                throw new ArgumentException("The pose detector model filepath is not specified.", nameof(poseDetectorModelFilepath));
            }

            if (string.IsNullOrEmpty(poseLandmarksModelFilepath))
            {
                throw new ArgumentException("The pose landmarks model filepath is not specified.", nameof(poseLandmarksModelFilepath));
            }

            bool handsNeeded = !string.IsNullOrWhiteSpace(handLandmarksModelFilepath)
                && !string.IsNullOrWhiteSpace(handRoiRefinementModelFilepath);
            bool faceNeeded = !string.IsNullOrWhiteSpace(faceDetectorModelFilepath)
                && !string.IsNullOrWhiteSpace(faceLandmarksModelFilepath);
            bool blendshapesNeeded = outputFaceBlendshapes
                && faceNeeded
                && !string.IsNullOrWhiteSpace(faceBlendshapesModelFilepath);

            try
            {
                MultiBackendNet poseDetectorNet = MultiBackendDnn.ReadNet(poseDetectorModelFilepath, DnnEngine);
                poseDetectorNet.SetPreferableBackend(DnnBackend);
                poseDetectorNet.SetPreferableTarget(DnnTarget);

                MultiBackendNet poseLandmarksNet = MultiBackendDnn.ReadNet(poseLandmarksModelFilepath, DnnEngine);
                poseLandmarksNet.SetPreferableBackend(DnnBackend);
                poseLandmarksNet.SetPreferableTarget(DnnTarget);

                MultiBackendNet handLandmarksNet = null;
                MultiBackendNet handRoiRefinementNet = null;
                List<string> handLandmarksNetOutLayerNames = null;
                List<string> handRoiRefinementNetOutLayerNames = null;
                if (handsNeeded)
                {
                    handLandmarksNet = MultiBackendDnn.ReadNet(handLandmarksModelFilepath, DnnEngine);
                    handLandmarksNet.SetPreferableBackend(DnnBackend);
                    handLandmarksNet.SetPreferableTarget(DnnTarget);
                    handLandmarksNetOutLayerNames = handLandmarksNet.GetUnconnectedOutLayersNames();

                    handRoiRefinementNet = MultiBackendDnn.ReadNet(handRoiRefinementModelFilepath, DnnEngine);
                    handRoiRefinementNet.SetPreferableBackend(DnnBackend);
                    handRoiRefinementNet.SetPreferableTarget(DnnTarget);
                    handRoiRefinementNetOutLayerNames = handRoiRefinementNet.GetUnconnectedOutLayersNames();
                }

                MultiBackendNet faceDetectorNet = null;
                MultiBackendNet faceLandmarksNet = null;
                List<string> hfFaceDetectorOutLayerNames = null;
                List<string> hfFaceLandmarksNetOutLayerNames = null;
                if (faceNeeded)
                {
                    faceDetectorNet = MultiBackendDnn.ReadNet(faceDetectorModelFilepath, DnnEngine);
                    faceDetectorNet.SetPreferableBackend(DnnBackend);
                    faceDetectorNet.SetPreferableTarget(DnnTarget);

                    faceLandmarksNet = MultiBackendDnn.ReadNet(faceLandmarksModelFilepath, DnnEngine);
                    faceLandmarksNet.SetPreferableBackend(DnnBackend);
                    faceLandmarksNet.SetPreferableTarget(DnnTarget);

                    hfFaceDetectorOutLayerNames = faceDetectorNet.GetUnconnectedOutLayersNames();
                    hfFaceLandmarksNetOutLayerNames = faceLandmarksNet.GetUnconnectedOutLayersNames();
                }

                MultiBackendNet faceBlendshapesNet = null;
                List<string> hfFaceBlendshapesNetOutLayerNames = null;
                if (blendshapesNeeded)
                {
                    faceBlendshapesNet = MultiBackendDnn.ReadNet(faceBlendshapesModelFilepath, DnnEngine);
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
            catch (NotSupportedException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new ArgumentException("Failed to initialize the DNN models for Holistic Landmarker. Check the model paths and file contents.", e);
            }
        }

        /// <summary>
        /// Creates a holistic landmarker worker using typed OpenCV inference settings (recommended).
        /// </summary>
        /// <inheritdoc cref="MediaPipeHolisticLandmarkerMultiBackend(string, string, string, string, string, string, MediaPipeHolisticRunningMode, bool, bool, string, float, float, float, float, float, float, float, int, int, int)"/>
        /// <param name="dnnBackend">OpenCV DNN backend kind.</param>
        /// <param name="dnnTarget">OpenCV DNN target kind.</param>
        /// <param name="engine">OpenCV DNN engine kind used when loading the OpenCV path.</param>
        public MediaPipeHolisticLandmarkerMultiBackend(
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
            OpenCVDnnInferenceBackendKind dnnBackend,
            OpenCVDnnInferenceTargetKind dnnTarget,
            OpenCVDnnInferenceEngineKind engine = OpenCVDnnInferenceEngineKind.Auto)
            : this(poseDetectorModelFilepath, poseLandmarksModelFilepath, handLandmarksModelFilepath,
                handRoiRefinementModelFilepath, faceDetectorModelFilepath, faceLandmarksModelFilepath,
                runningMode, outputPoseSegmentationMasks, outputFaceBlendshapes, faceBlendshapesModelFilepath,
                minFaceDetectionConfidence, minFaceSuppressionThreshold, minFacePresenceConfidence,
                minHandLandmarksConfidence, minPoseDetectionConfidence, minPoseSuppressionThreshold,
                minPosePresenceConfidence,
                OpenCVDnnInferenceUtils.ToBackendId(dnnBackend),
                OpenCVDnnInferenceUtils.ToTargetId(dnnTarget),
                OpenCVDnnInferenceUtils.ToEngineId(engine))
        {
        }

        /// <summary>
        /// Creates a holistic landmarker worker using typed Unity Sentis inference settings (recommended).
        /// </summary>
        /// <inheritdoc cref="MediaPipeHolisticLandmarkerMultiBackend(string, string, string, string, string, string, MediaPipeHolisticRunningMode, bool, bool, string, float, float, float, float, float, float, float, int, int, int)"/>
        /// <param name="dnnBackend">Sentis inference backend kind.</param>
        /// <param name="dnnTarget">Sentis inference target kind.</param>
        public MediaPipeHolisticLandmarkerMultiBackend(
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
            SentisInferenceBackendKind dnnBackend,
            SentisInferenceTargetKind dnnTarget)
            : this(poseDetectorModelFilepath, poseLandmarksModelFilepath, handLandmarksModelFilepath,
                handRoiRefinementModelFilepath, faceDetectorModelFilepath, faceLandmarksModelFilepath,
                runningMode, outputPoseSegmentationMasks, outputFaceBlendshapes, faceBlendshapesModelFilepath,
                minFaceDetectionConfidence, minFaceSuppressionThreshold, minFacePresenceConfidence,
                minHandLandmarksConfidence, minPoseDetectionConfidence, minPoseSuppressionThreshold,
                minPosePresenceConfidence,
                SentisInferenceUtils.ToBackendId(dnnBackend),
                SentisInferenceUtils.ToTargetId(dnnTarget),
                Dnn.ENGINE_AUTO)
        {
        }

        // Protected Methods
        /// <summary>
        /// Asynchronous variant of <see cref="RunCoreProcessing"/> for Unity multi-backend inference.
        /// </summary>
        /// <remarks>
        /// When Sentis is active, delegates to <see cref="RunAsyncGraphCoreProcessingAsync"/>.
        /// Otherwise falls back to the base implementation (background-thread <see cref="RunCoreProcessing"/>; WebGL runs synchronously on the caller thread).
        /// </remarks>
        protected override async Task<Mat[]> RunCoreProcessingAsync(Mat[] inputs, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (_poseLandmarksNet.ActiveInferenceFramework == InferenceFrameworkKind.UnitySentis
                && _poseLandmarksNet is IDnnAsyncInferenceNet)
            {
                return await RunAsyncGraphCoreProcessingAsync(inputs, cancellationToken);
            }

            return await base.RunCoreProcessingAsync(inputs, cancellationToken);
        }
    }
}
#endif
