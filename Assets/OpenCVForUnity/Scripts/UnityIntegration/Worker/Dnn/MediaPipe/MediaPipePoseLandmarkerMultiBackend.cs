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
    /// MediaPipe PoseLandmarker with Unity multi-backend inference (OpenCV DNN and Sentis).
    /// </summary>
    /// <remarks>
    /// <para>
    /// This is the primary Unity entry point for MediaPipe PoseLandmarker. Inference runs through
    /// <see cref="MultiBackendNet"/>, which supports OpenCV DNN and Unity Sentis backends.
    /// For OpenCV-DNN-only usage, use
    /// <see cref="OpenCVForUnity.Extensions.Worker.DnnModule.MediaPipe.MediaPipePoseLandmarker"/> instead.
    /// </para>
    /// </remarks>
    public class MediaPipePoseLandmarkerMultiBackend : MediaPipePoseLandmarkerBase<MultiBackendNet>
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
        /// <param name="engine">
        /// OpenCV <see cref="Dnn"/> <c>ENGINE_*</c> constant used when loading the OpenCV path (default: <c>ENGINE_AUTO</c>).
        /// Ignored when <paramref name="dnnBackend"/> is <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/>.
        /// <c>ENGINE_AUTO</c> resolves to <c>ENGINE_OPENCV</c>. <c>ENGINE_OPENCV</c> does not support non-CPU backends.
        /// Use <c>ENGINE_ORT</c> for the ONNX Runtime wrapper (ONNX models only; requires an OpenCV build with ONNX Runtime).
        /// </param>
        public MediaPipePoseLandmarkerMultiBackend(
            string poseDetectorModelFilepath,
            string poseLandmarksModelFilepath,
            MediaPipePoseRunningMode runningMode = MediaPipePoseRunningMode.IMAGE,
            int numPoses = 1,
            float minPoseDetectionConfidence = 0.5f,
            float minPosePresenceConfidence = 0.5f,
            float minTrackingConfidence = 0.5f,
            bool outputSegmentationMasks = false,
            int dnnBackend = Dnn.DNN_BACKEND_OPENCV,
            int dnnTarget = Dnn.DNN_TARGET_CPU,
            int engine = Dnn.ENGINE_AUTO)
            : base(dnnBackend, dnnTarget, engine)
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
                MultiBackendNet poseDetectorNet = MultiBackendDnn.ReadNet(poseDetectorModelFilepath, DnnEngine);
                poseDetectorNet.SetPreferableBackend(DnnBackend);
                poseDetectorNet.SetPreferableTarget(DnnTarget);
                List<string> poseDetectorOutLayerNames = poseDetectorNet.GetUnconnectedOutLayersNames();

                MultiBackendNet poseLandmarksNet = MultiBackendDnn.ReadNet(poseLandmarksModelFilepath, DnnEngine);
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
            catch (NotSupportedException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new ArgumentException("Failed to initialize the DNN models for Pose Landmarker. Check the model paths and file contents.", e);
            }
        }

        /// <summary>
        /// Creates a pose landmarker worker using typed OpenCV inference settings (recommended).
        /// </summary>
        /// <inheritdoc cref="MediaPipePoseLandmarkerMultiBackend(string, string, MediaPipePoseRunningMode, int, float, float, float, bool, int, int, int)"/>
        /// <param name="dnnBackend">OpenCV DNN backend kind.</param>
        /// <param name="dnnTarget">OpenCV DNN target kind.</param>
        /// <param name="engine">OpenCV DNN engine kind used when loading the OpenCV path.</param>
        public MediaPipePoseLandmarkerMultiBackend(
            string poseDetectorModelFilepath,
            string poseLandmarksModelFilepath,
            MediaPipePoseRunningMode runningMode,
            int numPoses,
            float minPoseDetectionConfidence,
            float minPosePresenceConfidence,
            float minTrackingConfidence,
            bool outputSegmentationMasks,
            OpenCVDnnInferenceBackendKind dnnBackend,
            OpenCVDnnInferenceTargetKind dnnTarget,
            OpenCVDnnInferenceEngineKind engine = OpenCVDnnInferenceEngineKind.Auto)
            : this(poseDetectorModelFilepath, poseLandmarksModelFilepath, runningMode, numPoses,
                minPoseDetectionConfidence, minPosePresenceConfidence, minTrackingConfidence, outputSegmentationMasks,
                OpenCVDnnInferenceUtils.ToBackendId(dnnBackend),
                OpenCVDnnInferenceUtils.ToTargetId(dnnTarget),
                OpenCVDnnInferenceUtils.ToEngineId(engine))
        {
        }

        /// <summary>
        /// Creates a pose landmarker worker using typed Unity Sentis inference settings (recommended).
        /// </summary>
        /// <inheritdoc cref="MediaPipePoseLandmarkerMultiBackend(string, string, MediaPipePoseRunningMode, int, float, float, float, bool, int, int, int)"/>
        /// <param name="dnnBackend">Sentis inference backend kind.</param>
        /// <param name="dnnTarget">Sentis inference target kind.</param>
        public MediaPipePoseLandmarkerMultiBackend(
            string poseDetectorModelFilepath,
            string poseLandmarksModelFilepath,
            MediaPipePoseRunningMode runningMode,
            int numPoses,
            float minPoseDetectionConfidence,
            float minPosePresenceConfidence,
            float minTrackingConfidence,
            bool outputSegmentationMasks,
            SentisInferenceBackendKind dnnBackend,
            SentisInferenceTargetKind dnnTarget)
            : this(poseDetectorModelFilepath, poseLandmarksModelFilepath, runningMode, numPoses,
                minPoseDetectionConfidence, minPosePresenceConfidence, minTrackingConfidence, outputSegmentationMasks,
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

        /// <inheritdoc />
        protected override async Task<List<Mat>> InferenceSubgraph_PoseDetectionAsync(Mat inputBlob, CancellationToken cancellationToken)
        {
            _poseDetectorForwardOutputList.Clear();
            _poseDetectorNet.SetInput(inputBlob);
            await _poseDetectorNet.ForwardAsync(_poseDetectorForwardOutputList, _poseDetectorOutLayerNames, cancellationToken);
            return _poseDetectorForwardOutputList;
        }

        /// <inheritdoc />
        protected override async Task<List<Mat>> InferenceSubgraph_PoseLandmarksAsync(Mat poseBlob, CancellationToken cancellationToken)
        {
            _poseLandmarksForwardOutputList.Clear();
            _poseLandmarksNet.SetInput(poseBlob);
            await _poseLandmarksNet.ForwardAsync(_poseLandmarksForwardOutputList, _poseLandmarksNetOutLayerNames, cancellationToken);
            return _poseLandmarksForwardOutputList;
        }
    }
}

#endif
