#if !UNITY_WSA_10_0

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.DnnModule;
using OpenCVForUnity.Extensions.Worker.DnnModule;
using OpenCVForUnity.Extensions.Worker.DnnModule.MediaPipe;
using OpenCVForUnity.ImgprocModule;

namespace OpenCVForUnity.UnityIntegration.Worker.DnnModule.MediaPipe
{
    /// <summary>
    /// MediaPipe HandLandmarker with Unity multi-backend inference (OpenCV DNN and Sentis).
    /// </summary>
    /// <remarks>
    /// <para>
    /// This is the primary Unity entry point for MediaPipe HandLandmarker. Inference runs through
    /// <see cref="MultiBackendNet"/>, which supports OpenCV DNN and Unity Sentis backends.
    /// For OpenCV-DNN-only usage, use
    /// <see cref="OpenCVForUnity.Extensions.Worker.DnnModule.MediaPipe.MediaPipeHandLandmarker"/> instead.
    /// </para>
    /// </remarks>
    public class MediaPipeHandLandmarkerMultiBackend : MediaPipeHandLandmarkerBase<MultiBackendNet>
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
        /// <param name="engine">
        /// OpenCV <see cref="Dnn"/> <c>ENGINE_*</c> constant used when loading the OpenCV path (default: <c>ENGINE_AUTO</c>).
        /// Ignored when <paramref name="dnnBackend"/> is <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/>.
        /// <c>ENGINE_AUTO</c> resolves to <c>ENGINE_OPENCV</c>. <c>ENGINE_OPENCV</c> does not support non-CPU backends.
        /// Use <c>ENGINE_ORT</c> for the ONNX Runtime wrapper (ONNX models only; requires an OpenCV build with ONNX Runtime).
        /// </param>
        public MediaPipeHandLandmarkerMultiBackend(
            string palmModelFilepath,
            string handLandmarksModelFilepath,
            MediaPipeHandRunningMode runningMode = MediaPipeHandRunningMode.IMAGE,
            int numHands = 1,
            float minHandDetectionConfidence = 0.5f,
            float minHandPresenceConfidence = 0.5f,
            float minTrackingConfidence = 0.5f,
            int dnnBackend = Dnn.DNN_BACKEND_OPENCV,
            int dnnTarget = Dnn.DNN_TARGET_CPU,
            int engine = Dnn.ENGINE_AUTO)
            : base(dnnBackend, dnnTarget, engine)
        {
            if (string.IsNullOrEmpty(palmModelFilepath))
            {
                throw new ArgumentException("The palm detection model file path is not specified.", nameof(palmModelFilepath));
            }

            if (string.IsNullOrEmpty(handLandmarksModelFilepath))
            {
                throw new ArgumentException("The Hand Landmarker model file path is not specified.", nameof(handLandmarksModelFilepath));
            }

            try
            {
                MultiBackendNet palmNet = MultiBackendDnn.ReadNet(palmModelFilepath, DnnEngine);
                palmNet.SetPreferableBackend(DnnBackend);
                palmNet.SetPreferableTarget(DnnTarget);
                List<string> palmOutLayerNames = palmNet.GetUnconnectedOutLayersNames();

                MultiBackendNet handLandmarksNet = MultiBackendDnn.ReadNet(handLandmarksModelFilepath, DnnEngine);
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
            catch (NotSupportedException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new ArgumentException("Failed to initialize the DNN models for Hand Landmarker. Check the model paths and file contents.", e);
            }
        }

        /// <summary>
        /// Creates a hand landmarker worker using typed OpenCV inference settings (recommended).
        /// </summary>
        /// <inheritdoc cref="MediaPipeHandLandmarkerMultiBackend(string, string, MediaPipeHandRunningMode, int, float, float, float, int, int, int)"/>
        /// <param name="dnnBackend">OpenCV DNN backend kind.</param>
        /// <param name="dnnTarget">OpenCV DNN target kind.</param>
        /// <param name="engine">OpenCV DNN engine kind used when loading the OpenCV path.</param>
        public MediaPipeHandLandmarkerMultiBackend(
            string palmModelFilepath,
            string handLandmarksModelFilepath,
            MediaPipeHandRunningMode runningMode,
            int numHands,
            float minHandDetectionConfidence,
            float minHandPresenceConfidence,
            float minTrackingConfidence,
            OpenCVDnnInferenceBackendKind dnnBackend,
            OpenCVDnnInferenceTargetKind dnnTarget,
            OpenCVDnnInferenceEngineKind engine = OpenCVDnnInferenceEngineKind.Auto)
            : this(palmModelFilepath, handLandmarksModelFilepath, runningMode, numHands,
                minHandDetectionConfidence, minHandPresenceConfidence, minTrackingConfidence,
                OpenCVDnnInferenceUtils.ToBackendId(dnnBackend),
                OpenCVDnnInferenceUtils.ToTargetId(dnnTarget),
                OpenCVDnnInferenceUtils.ToEngineId(engine))
        {
        }

        /// <summary>
        /// Creates a hand landmarker worker using typed Unity Sentis inference settings (recommended).
        /// </summary>
        /// <inheritdoc cref="MediaPipeHandLandmarkerMultiBackend(string, string, MediaPipeHandRunningMode, int, float, float, float, int, int, int)"/>
        /// <param name="dnnBackend">Sentis inference backend kind.</param>
        /// <param name="dnnTarget">Sentis inference target kind.</param>
        public MediaPipeHandLandmarkerMultiBackend(
            string palmModelFilepath,
            string handLandmarksModelFilepath,
            MediaPipeHandRunningMode runningMode,
            int numHands,
            float minHandDetectionConfidence,
            float minHandPresenceConfidence,
            float minTrackingConfidence,
            SentisInferenceBackendKind dnnBackend,
            SentisInferenceTargetKind dnnTarget)
            : this(palmModelFilepath, handLandmarksModelFilepath, runningMode, numHands,
                minHandDetectionConfidence, minHandPresenceConfidence, minTrackingConfidence,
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
            if (_handLandmarksNet.ActiveInferenceFramework == InferenceFrameworkKind.UnitySentis
                && _handLandmarksNet is IDnnAsyncInferenceNet)
            {
                return await RunAsyncGraphCoreProcessingAsync(inputs, cancellationToken);
            }

            return await base.RunCoreProcessingAsync(inputs, cancellationToken);
        }

        /// <inheritdoc />
        protected override async Task<List<Mat>> InferenceSubgraph_PalmDetectionAsync(Mat preprocessedImage, CancellationToken cancellationToken)
        {
            const int PALM_H = 192;
            const int PALM_W = 192;
            const int PALM_C = 3;

            if (_palmInferenceBlob == null)
            {
                _palmInferenceBlob = new Mat(new int[] { 1, PALM_H, PALM_W, PALM_C }, CvType.CV_32FC1);
                _palmInferenceBlobHxW = _palmInferenceBlob.reshape(PALM_C, new int[] { PALM_H, PALM_W });
                _palmInferenceInput8u = new Mat((PALM_W, PALM_H), CvType.CV_8UC3);
            }

            Imgproc.cvtColor(preprocessedImage, _palmInferenceInput8u, Imgproc.COLOR_BGR2RGB);
            _palmInferenceInput8u.convertTo(_palmInferenceBlobHxW, CvType.CV_32F, 1.0 / 255.0);

            _palmForwardOutputList.Clear();
            _palmNet.SetInput(_palmInferenceBlob);
            await _palmNet.ForwardAsync(_palmForwardOutputList, _palmNetOutLayerNames, cancellationToken);
            return _palmForwardOutputList;
        }

        /// <inheritdoc />
        protected override async Task<List<Mat>> InferenceSubgraph_SingleHandLandmarksAsync(Mat handBlob, CancellationToken cancellationToken)
        {
            _handLandmarksForwardOutputList.Clear();
            _handLandmarksNet.SetInput(handBlob);
            await _handLandmarksNet.ForwardAsync(_handLandmarksForwardOutputList, _handLandmarksNetOutLayerNames, cancellationToken);
            return _handLandmarksForwardOutputList;
        }
    }
}

#endif
