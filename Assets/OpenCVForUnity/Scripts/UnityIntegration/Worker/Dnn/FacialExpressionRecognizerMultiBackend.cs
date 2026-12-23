#if !UNITY_WSA_10_0

using System;
using System.Threading;
using System.Threading.Tasks;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.DnnModule;
using OpenCVForUnity.Extensions.Worker.DnnModule;

namespace OpenCVForUnity.UnityIntegration.Worker.DnnModule
{
    /// <summary>
    /// Facial expression recognizer with Unity multi-backend inference (OpenCV DNN and Sentis).
    /// </summary>
    /// <remarks>
    /// <para>
    /// This is the primary Unity entry point for facial expression recognition. Inference runs through
    /// <see cref="MultiBackendNet"/>, which supports OpenCV DNN and Unity Sentis backends.
    /// For OpenCV-DNN-only usage, use
    /// <see cref="OpenCVForUnity.Extensions.Worker.DnnModule.FacialExpressionRecognizer"/> instead.
    /// </para>
    /// <para>
    /// Referring to:
    /// https://github.com/opencv/opencv_zoo/tree/main/models/facial_expression_recognition
    /// </para>
    /// <para>
    /// [Tested Models]
    /// facial_expression_recognition_mobilefacenet_2022july.onnx https://github.com/opencv/opencv_zoo/blob/main/models/facial_expression_recognition/facial_expression_recognition_mobilefacenet_2022july.onnx
    /// </para>
    /// </remarks>
    public class FacialExpressionRecognizerMultiBackend : FacialExpressionRecognizerBase<MultiBackendNet>
    {
        // Public Methods
        /// <summary>
        /// Initializes a new instance of the <see cref="FacialExpressionRecognizerMultiBackend"/> class.
        /// </summary>
        /// <param name="modelFilepath">Path to the model file. For OpenCV, typically an ONNX file; when <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/>, a serialized path that <see cref="Unity.InferenceEngine.ModelLoader.Load(string)"/> can load.</param>
        /// <param name="backend">
        /// Preferred DNN backend: an OpenCV <see cref="Dnn"/> <c>DNN_BACKEND_*</c> constant, or <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/>.
        /// When <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/> is selected, Sentis availability is validated by <see cref="MultiBackendNet.SetPreferableBackend"/>.
        /// </param>
        /// <param name="target">
        /// Preferred DNN target: an OpenCV <see cref="Dnn"/> <c>DNN_TARGET_*</c> constant, or when <paramref name="backend"/> is
        /// <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/>, a Sentis runtime backend target id (e.g. from <see cref="SentisInferenceUtils.ToTargetId"/>).
        /// </param>
        /// <param name="engine">
        /// OpenCV <see cref="Dnn"/> <c>ENGINE_*</c> constant used when loading the OpenCV path (default: <c>ENGINE_AUTO</c>).
        /// Ignored when <paramref name="backend"/> is <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/>.
        /// <c>ENGINE_AUTO</c> resolves to <c>ENGINE_OPENCV</c>. <c>ENGINE_OPENCV</c> does not support non-CPU backends.
        /// Use <c>ENGINE_ORT</c> for the ONNX Runtime wrapper (ONNX models only; requires an OpenCV build with ONNX Runtime).
        /// </param>
        public FacialExpressionRecognizerMultiBackend(string modelFilepath,
            int backend = Dnn.DNN_BACKEND_OPENCV, int target = Dnn.DNN_TARGET_CPU,
            int engine = Dnn.ENGINE_AUTO)
            : base(backend, target, engine)
        {
            if (string.IsNullOrEmpty(modelFilepath))
            {
                throw new ArgumentException("Model filepath cannot be empty.", nameof(modelFilepath));
            }

            MultiBackendNet recognitionNet;
            try
            {
                recognitionNet = MultiBackendDnn.ReadNet(modelFilepath, DnnEngine);
                recognitionNet.SetPreferableBackend(DnnBackend);
                recognitionNet.SetPreferableTarget(DnnTarget);
            }
            catch (NotSupportedException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new ArgumentException(
                    "Failed to initialize DNN model. Invalid model file path or corrupted model file.", e);
            }

            InitializeFacialExpressionCore(recognitionNet);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FacialExpressionRecognizerMultiBackend"/> class using typed OpenCV inference settings (recommended).
        /// </summary>
        /// <inheritdoc cref="FacialExpressionRecognizerMultiBackend(string, int, int, int)"/>
        /// <param name="backend">OpenCV DNN backend kind.</param>
        /// <param name="target">OpenCV DNN target kind.</param>
        /// <param name="engine">OpenCV DNN engine kind used when loading the OpenCV path.</param>
        public FacialExpressionRecognizerMultiBackend(string modelFilepath,
            OpenCVDnnInferenceBackendKind backend,
            OpenCVDnnInferenceTargetKind target,
            OpenCVDnnInferenceEngineKind engine = OpenCVDnnInferenceEngineKind.Auto)
            : this(modelFilepath,
                OpenCVDnnInferenceUtils.ToBackendId(backend),
                OpenCVDnnInferenceUtils.ToTargetId(target),
                OpenCVDnnInferenceUtils.ToEngineId(engine))
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FacialExpressionRecognizerMultiBackend"/> class using typed Unity Sentis inference settings (recommended).
        /// </summary>
        /// <inheritdoc cref="FacialExpressionRecognizerMultiBackend(string, int, int, int)"/>
        /// <param name="backend">Sentis inference backend kind.</param>
        /// <param name="target">Sentis inference target kind.</param>
        public FacialExpressionRecognizerMultiBackend(string modelFilepath,
            SentisInferenceBackendKind backend,
            SentisInferenceTargetKind target)
            : this(modelFilepath,
                SentisInferenceUtils.ToBackendId(backend),
                SentisInferenceUtils.ToTargetId(target),
                Dnn.ENGINE_AUTO)
        {
        }

        // Protected Methods
        /// <inheritdoc />
        protected override Mat[] RunCoreProcessing(Mat[] inputs)
        {
            if (_recognitionNet.ActiveInferenceFramework == InferenceFrameworkKind.UnitySentis
                && _recognitionNet is IDnnAsyncNamedOutputInferenceNet)
            {
                ThrowIfDisposed();

                (Mat image, Mat faceBox) = GetValidatedFacialExpressionInputs(inputs);
                return RunCoreProcessingSentis(image, faceBox);
            }

            return base.RunCoreProcessing(inputs);
        }

        /// <summary>
        /// Asynchronous variant of <see cref="RunCoreProcessing"/> for Unity multi-backend inference.
        /// </summary>
        /// <remarks>
        /// When Sentis is active, runs preprocess / <c>ForwardAsync</c> / postprocess on the async path.
        /// On WebGL builds without thread pools, falls back to synchronous <see cref="RunCoreProcessing"/> on the caller thread.
        /// Otherwise delegates to the base background-thread implementation.
        /// </remarks>
        protected override async Task<Mat[]> RunCoreProcessingAsync(Mat[] inputs, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (_recognitionNet.ActiveInferenceFramework == InferenceFrameworkKind.UnitySentis
                && _recognitionNet is IDnnAsyncNamedOutputInferenceNet)
            {
                ThrowIfDisposed();

                (Mat image, Mat faceBox) = GetValidatedFacialExpressionInputs(inputs);
                return await RunCoreProcessingSentisAsync(image, faceBox, cancellationToken);
            }

            cancellationToken.ThrowIfCancellationRequested();
#if UNITY_WEBGL && !UNITY_EDITOR
            return await Task.FromResult(RunCoreProcessing(inputs));
#else
            return await Task.Run(() =>
            {
                cancellationToken.ThrowIfCancellationRequested();
                return RunCoreProcessing(inputs);
            }, cancellationToken);
#endif
        }

        // Private Methods
        /// <summary>
        /// Returns the number of Sentis forward passes. The Sentis model is batch=1, so <see cref="PreProcess"/> runs once per face (or once for the full image).
        /// </summary>
        private static int GetSentisInferenceCount(Mat faceBox) => faceBox != null ? faceBox.rows() : 1;

        private Mat[] RunCoreProcessingSentis(Mat image, Mat faceBox)
        {
            int inferenceCount = GetSentisInferenceCount(faceBox);
            Mat submat = null;

            for (int i = 0; i < inferenceCount; i++)
            {
                Mat faceRow = faceBox != null ? faceBox.row(i) : null;
                using (Mat inputBlob = PreProcess(image, faceRow))
                {
                    _recognitionNet.SetInput(inputBlob, INPUT_NAME);
                    Mat outputBlob = _recognitionNet.Forward(OUTPUT_NAME);
                    outputBlob = PostProcess(outputBlob);

                    lock (_lockObject)
                    {
                        if (_output0Buffer == null
                            || _output0Buffer.rows() < inferenceCount
                            || _output0Buffer.cols() < outputBlob.cols())
                        {
                            _output0Buffer.create(inferenceCount, outputBlob.cols(), outputBlob.type());
                        }

                        outputBlob.row(0).copyTo(_output0Buffer.row(i));
                        submat = _output0Buffer.rowRange(0, inferenceCount);
                    }

                    // Do not dispose outputBlob: Sentis Forward returns a reused internal buffer owned by MultiBackendNet.
                }
            }

            return new Mat[] { submat };
        }

        private async Task<Mat[]> RunCoreProcessingSentisAsync(
            Mat image, Mat faceBox, CancellationToken cancellationToken)
        {
            int inferenceCount = GetSentisInferenceCount(faceBox);
            Mat submat = null;

            for (int i = 0; i < inferenceCount; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                Mat faceRow = faceBox != null ? faceBox.row(i) : null;
                using (Mat inputBlob = PreProcess(image, faceRow))
                {
                    _recognitionNet.SetInput(inputBlob, INPUT_NAME);
                    Mat outputBlob = await _recognitionNet.ForwardAsync(OUTPUT_NAME, cancellationToken);
                    outputBlob = PostProcess(outputBlob);

                    lock (_lockObject)
                    {
                        if (_output0Buffer == null
                            || _output0Buffer.rows() < inferenceCount
                            || _output0Buffer.cols() < outputBlob.cols())
                        {
                            _output0Buffer.create(inferenceCount, outputBlob.cols(), outputBlob.type());
                        }

                        outputBlob.row(0).copyTo(_output0Buffer.row(i));
                        submat = _output0Buffer.rowRange(0, inferenceCount);
                    }

                    // Do not dispose outputBlob: ForwardAsync returns a reused internal buffer owned by MultiBackendNet.
                }
            }

            return new Mat[] { submat };
        }
    }
}
#endif
