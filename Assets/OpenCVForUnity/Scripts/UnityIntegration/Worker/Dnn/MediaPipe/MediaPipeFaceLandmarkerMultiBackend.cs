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
    /// MediaPipe FaceLandmarker with Unity multi-backend inference (OpenCV DNN and Sentis).
    /// </summary>
    /// <remarks>
    /// <para>
    /// This is the primary Unity entry point for MediaPipe FaceLandmarker. Inference runs through
    /// <see cref="MultiBackendNet"/>, which supports OpenCV DNN and Unity Sentis backends.
    /// For OpenCV-DNN-only usage, use
    /// <see cref="OpenCVForUnity.Extensions.Worker.DnnModule.MediaPipe.MediaPipeFaceLandmarker"/> instead.
    /// </para>
    /// </remarks>
    public class MediaPipeFaceLandmarkerMultiBackend : MediaPipeFaceLandmarkerBase<MultiBackendNet>
    {
        // Public Methods
        /// <summary>
        /// Creates a face landmarker worker backed by a face detector model and a face landmark model.
        /// </summary>
        /// <param name="faceDetectorModelFilepath">
        /// File path to the face detector model.
        /// When <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/>, pass the full path to a serialized model that <see cref="Unity.InferenceEngine.ModelLoader.Load(string)"/> can load (e.g. <c>.sentis</c>).
        /// </param>
        /// <param name="faceLandmarksModelFilepath">
        /// File path to the face landmarks model.
        /// When <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/>, pass the full path to the Inference Engine serialized model.
        /// </param>
        /// <param name="runningMode">Task running mode.</param>
        /// <param name="numFaces">Maximum number of faces to return.</param>
        /// <param name="minFaceDetectionConfidence">Minimum confidence for face detections.</param>
        /// <param name="minFacePresenceConfidence">Minimum presence confidence for landmark results.</param>
        /// <param name="minTrackingConfidence">Minimum tracking confidence to reuse the previous-frame rectangle.</param>
        /// <param name="outputFaceBlendshapes">When true, enables blendshape output.</param>
        /// <param name="faceBlendshapesModelFilepath">File path to the face blendshapes model when blendshapes are enabled.</param>
        /// <param name="outputFacialTransformationMatrixes">When true, enables facial transformation matrix output.</param>
        /// <param name="faceGeometryPipelineMetadataFilepath">Path to geometry pipeline metadata pbtxt when facial pose output is enabled.</param>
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
        public MediaPipeFaceLandmarkerMultiBackend(
            string faceDetectorModelFilepath,
            string faceLandmarksModelFilepath,
            MediaPipeFaceRunningMode runningMode = MediaPipeFaceRunningMode.IMAGE,
            int numFaces = 1,
            float minFaceDetectionConfidence = DEFAULT_MIN_FACE_DETECTION_CONFIDENCE,
            float minFacePresenceConfidence = DEFAULT_MIN_FACE_PRESENCE_CONFIDENCE,
            float minTrackingConfidence = DEFAULT_MIN_FACE_TRACKING_CONFIDENCE,
            bool outputFaceBlendshapes = false,
            string faceBlendshapesModelFilepath = null,
            bool outputFacialTransformationMatrixes = false,
            string faceGeometryPipelineMetadataFilepath = null,
            int dnnBackend = Dnn.DNN_BACKEND_OPENCV,
            int dnnTarget = Dnn.DNN_TARGET_CPU,
            int engine = Dnn.ENGINE_AUTO)
            : base(dnnBackend, dnnTarget, engine)
        {
            if (string.IsNullOrEmpty(faceDetectorModelFilepath))
            {
                throw new ArgumentException("The face detector model file path is not specified.", nameof(faceDetectorModelFilepath));
            }

            if (string.IsNullOrEmpty(faceLandmarksModelFilepath))
            {
                throw new ArgumentException("The face landmarks model file path is not specified.", nameof(faceLandmarksModelFilepath));
            }

            if (outputFaceBlendshapes && string.IsNullOrWhiteSpace(faceBlendshapesModelFilepath))
            {
                throw new ArgumentException(
                    "A face_blendshapes model path is required when output_face_blendshapes is true, matching the upstream Task InvalidArgument intent.",
                    nameof(faceBlendshapesModelFilepath));
            }

            if (outputFacialTransformationMatrixes &&
                string.IsNullOrWhiteSpace(faceGeometryPipelineMetadataFilepath))
            {
                throw new ArgumentException(
                    "A geometry metadata pbtxt path is required when output_facial_transformation_matrixes is true.",
                    nameof(faceGeometryPipelineMetadataFilepath));
            }

            try
            {
                MultiBackendNet faceDetectorNet = MultiBackendDnn.ReadNet(faceDetectorModelFilepath, DnnEngine);
                faceDetectorNet.SetPreferableBackend(DnnBackend);
                faceDetectorNet.SetPreferableTarget(DnnTarget);
                List<string> faceDetectorOutLayerNames = faceDetectorNet.GetUnconnectedOutLayersNames();

                MultiBackendNet faceLandmarksNet = MultiBackendDnn.ReadNet(faceLandmarksModelFilepath, DnnEngine);
                faceLandmarksNet.SetPreferableBackend(DnnBackend);
                faceLandmarksNet.SetPreferableTarget(DnnTarget);
                List<string> faceLandmarksNetOutLayerNames = faceLandmarksNet.GetUnconnectedOutLayersNames();

                MultiBackendNet faceBlendshapesNet = null;
                List<string> faceBlendshapesNetOutLayerNames = new List<string>();
                bool hasFaceBlendshapesInference = false;
                if (outputFaceBlendshapes)
                {
                    faceBlendshapesNet = MultiBackendDnn.ReadNet(faceBlendshapesModelFilepath, DnnEngine);
                    faceBlendshapesNet.SetPreferableBackend(DnnBackend);
                    faceBlendshapesNet.SetPreferableTarget(DnnTarget);
                    faceBlendshapesNetOutLayerNames = faceBlendshapesNet.GetUnconnectedOutLayersNames();
                    hasFaceBlendshapesInference = true;
                }

                InitializeFaceLandmarkerCore(
                    faceDetectorNet,
                    faceLandmarksNet,
                    faceBlendshapesNet,
                    faceDetectorOutLayerNames,
                    faceLandmarksNetOutLayerNames,
                    faceBlendshapesNetOutLayerNames,
                    hasFaceBlendshapesInference,
                    runningMode,
                    numFaces,
                    minFaceDetectionConfidence,
                    minFacePresenceConfidence,
                    minTrackingConfidence,
                    outputFaceBlendshapes,
                    outputFacialTransformationMatrixes,
                    faceBlendshapesModelFilepath,
                    faceGeometryPipelineMetadataFilepath,
                    faceDetectorModelFilepath,
                    faceLandmarksModelFilepath);
            }
            catch (NotSupportedException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new ArgumentException("Failed to initialize the Face Landmarker DNN models. Check the model paths and file contents.", e);
            }
        }

        /// <summary>
        /// Creates a face landmarker worker using typed OpenCV inference settings (recommended).
        /// </summary>
        /// <inheritdoc cref="MediaPipeFaceLandmarkerMultiBackend(string, string, MediaPipeFaceRunningMode, int, float, float, float, bool, string, bool, string, int, int, int)"/>
        /// <param name="dnnBackend">OpenCV DNN backend kind.</param>
        /// <param name="dnnTarget">OpenCV DNN target kind.</param>
        /// <param name="engine">OpenCV DNN engine kind used when loading the OpenCV path.</param>
        public MediaPipeFaceLandmarkerMultiBackend(
            string faceDetectorModelFilepath,
            string faceLandmarksModelFilepath,
            MediaPipeFaceRunningMode runningMode,
            int numFaces,
            float minFaceDetectionConfidence,
            float minFacePresenceConfidence,
            float minTrackingConfidence,
            bool outputFaceBlendshapes,
            string faceBlendshapesModelFilepath,
            bool outputFacialTransformationMatrixes,
            string faceGeometryPipelineMetadataFilepath,
            OpenCVDnnInferenceBackendKind dnnBackend,
            OpenCVDnnInferenceTargetKind dnnTarget,
            OpenCVDnnInferenceEngineKind engine = OpenCVDnnInferenceEngineKind.Auto)
            : this(faceDetectorModelFilepath, faceLandmarksModelFilepath, runningMode, numFaces,
                minFaceDetectionConfidence, minFacePresenceConfidence, minTrackingConfidence,
                outputFaceBlendshapes, faceBlendshapesModelFilepath, outputFacialTransformationMatrixes,
                faceGeometryPipelineMetadataFilepath,
                OpenCVDnnInferenceUtils.ToBackendId(dnnBackend),
                OpenCVDnnInferenceUtils.ToTargetId(dnnTarget),
                OpenCVDnnInferenceUtils.ToEngineId(engine))
        {
        }

        /// <summary>
        /// Creates a face landmarker worker using typed Unity Sentis inference settings (recommended).
        /// </summary>
        /// <inheritdoc cref="MediaPipeFaceLandmarkerMultiBackend(string, string, MediaPipeFaceRunningMode, int, float, float, float, bool, string, bool, string, int, int, int)"/>
        /// <param name="dnnBackend">Sentis inference backend kind.</param>
        /// <param name="dnnTarget">Sentis inference target kind.</param>
        public MediaPipeFaceLandmarkerMultiBackend(
            string faceDetectorModelFilepath,
            string faceLandmarksModelFilepath,
            MediaPipeFaceRunningMode runningMode,
            int numFaces,
            float minFaceDetectionConfidence,
            float minFacePresenceConfidence,
            float minTrackingConfidence,
            bool outputFaceBlendshapes,
            string faceBlendshapesModelFilepath,
            bool outputFacialTransformationMatrixes,
            string faceGeometryPipelineMetadataFilepath,
            SentisInferenceBackendKind dnnBackend,
            SentisInferenceTargetKind dnnTarget)
            : this(faceDetectorModelFilepath, faceLandmarksModelFilepath, runningMode, numFaces,
                minFaceDetectionConfidence, minFacePresenceConfidence, minTrackingConfidence,
                outputFaceBlendshapes, faceBlendshapesModelFilepath, outputFacialTransformationMatrixes,
                faceGeometryPipelineMetadataFilepath,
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
            if (_faceLandmarksNet.ActiveInferenceFramework == InferenceFrameworkKind.UnitySentis
                && _faceLandmarksNet is IDnnAsyncInferenceNet)
            {
                return await RunAsyncGraphCoreProcessingAsync(inputs, cancellationToken);
            }

            return await base.RunCoreProcessingAsync(inputs, cancellationToken);
        }

        /// <inheritdoc />
        protected override async Task<List<Mat>> InferenceSubgraph_FaceDetectionAsync(CancellationToken cancellationToken)
        {
            Mat letterboxBgr = _faceDetectorLetterboxBgr;
            int detH = _faceDetectorTensorSize;
            int detW = _faceDetectorTensorSize;
            const int DET_C = 3;
            const float IMAGE_TO_TENSOR_DIVISOR = 127.5f;

            if (detH > 0 && detW > 0)
            {
                if (_faceDetectorInferenceBlob == null
                    || _faceDetectorInferenceRgb8u == null
                    || _faceDetectorInferenceRgb8u.rows() != detH
                    || _faceDetectorInferenceRgb8u.cols() != detW)
                {
                    _faceDetectorInferenceRgb8u?.Dispose();
                    _faceDetectorInferenceBlob?.Dispose();
                    _faceDetectorInferenceRgb8u = null;
                    _faceDetectorInferenceBlob = null;
                    _faceDetectorInferenceBlobHxW = null;

                    _faceDetectorInferenceRgb8u = new Mat(detH, detW, CvType.CV_8UC3);
                    _faceDetectorInferenceBlob = new Mat(new int[] { 1, detH, detW, DET_C }, CvType.CV_32FC1);
                    _faceDetectorInferenceBlobHxW =
                        _faceDetectorInferenceBlob.reshape(DET_C, new int[] { detH, detW });
                }

                if (letterboxBgr != null && !letterboxBgr.empty())
                {
                    Imgproc.cvtColor(letterboxBgr, _faceDetectorInferenceRgb8u, Imgproc.COLOR_BGR2RGB);
                    _faceDetectorInferenceRgb8u.convertTo(_faceDetectorInferenceBlobHxW, CvType.CV_32F,
                        1.0 / IMAGE_TO_TENSOR_DIVISOR, -1.0);
                }
            }

            if (_faceDetectorOutLayerNames == null || _faceDetectorOutLayerNames.Count == 0)
            {
                _faceDetectorOutLayerNames = _faceDetectorNet.GetUnconnectedOutLayersNames();
            }

            _faceDetectorForwardOutputList.Clear();
            _faceDetectorNet.SetInput(_faceDetectorInferenceBlob);
            await _faceDetectorNet.ForwardAsync(_faceDetectorForwardOutputList, _faceDetectorOutLayerNames, cancellationToken);
            return _faceDetectorForwardOutputList;
        }

        /// <inheritdoc />
        protected override async Task<List<Mat>> InferenceSubgraph_SingleFaceLandmarksAsync(Mat faceBlob, CancellationToken cancellationToken)
        {
            if (_faceLandmarksNetOutLayerNames == null || _faceLandmarksNetOutLayerNames.Count == 0)
            {
                _faceLandmarksNetOutLayerNames = _faceLandmarksNet.GetUnconnectedOutLayersNames();
            }

            _faceLandmarksForwardOutputList.Clear();
            _faceLandmarksNet.SetInput(faceBlob);
            await _faceLandmarksNet.ForwardAsync(_faceLandmarksForwardOutputList, _faceLandmarksNetOutLayerNames, cancellationToken);
            return _faceLandmarksForwardOutputList;
        }

        /// <inheritdoc />
        protected override async Task<List<Mat>> InferenceSubgraph_FaceBlendshapesAsync(CancellationToken cancellationToken)
        {
            if (_faceBlendshapesNet == null)
            {
                return _faceBlendshapesForwardOutputList;
            }

            if (_faceBlendshapesNetOutLayerNames == null || _faceBlendshapesNetOutLayerNames.Count == 0)
            {
                _faceBlendshapesNetOutLayerNames = _faceBlendshapesNet.GetUnconnectedOutLayersNames();
            }

            _faceBlendshapesForwardOutputList.Clear();
            _faceBlendshapesNet.SetInput(_faceBlendshapesInputBlob);
            await _faceBlendshapesNet.ForwardAsync(_faceBlendshapesForwardOutputList, _faceBlendshapesNetOutLayerNames, cancellationToken);
            return _faceBlendshapesForwardOutputList;
        }
    }
}

#endif
