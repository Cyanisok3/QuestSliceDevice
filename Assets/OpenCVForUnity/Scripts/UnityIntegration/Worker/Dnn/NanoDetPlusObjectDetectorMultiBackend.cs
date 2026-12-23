#if !UNITY_WSA_10_0

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.DnnModule;
using OpenCVForUnity.Extensions.Worker.DnnModule;

namespace OpenCVForUnity.UnityIntegration.Worker.DnnModule
{
    /// <summary>
    /// NanoDetPlus object detector with Unity multi-backend inference (OpenCV DNN and Sentis).
    /// </summary>
    /// <remarks>
    /// <para>
    /// This is the primary Unity entry point for NanoDetPlus object detection. Inference runs through
    /// <see cref="MultiBackendNet"/>, which supports OpenCV DNN and Unity Sentis backends.
    /// For OpenCV-DNN-only usage, use
    /// <see cref="OpenCVForUnity.Extensions.Worker.DnnModule.NanoDetPlusObjectDetector"/> instead.
    /// </para>
    /// <para>
    /// Referring to:
    /// https://github.com/RangiLyu/nanodet
    /// https://github.com/RangiLyu/nanodet/blob/main/nanodet/model/head/nanodet_plus_head.py
    /// https://github.com/hpc203/nanodet-plus-opencv
    /// </para>
    /// <para>
    /// [Tested Models]
    /// nanodet-plus-m_320.onnx https://github.com/RangiLyu/nanodet/releases/download/v1.0.0-alpha-1/nanodet-plus-m_320.onnx
    /// nanodet-plus-m_416.onnx https://github.com/RangiLyu/nanodet/releases/download/v1.0.0-alpha-1/nanodet-plus-m_416.onnx
    /// nanodet-plus-m-1.5x_320.onnx https://github.com/RangiLyu/nanodet/releases/download/v1.0.0-alpha-1/nanodet-plus-m-1.5x_320.onnx
    /// nanodet-plus-m-1.5x_416.onnx https://github.com/RangiLyu/nanodet/releases/download/v1.0.0-alpha-1/nanodet-plus-m-1.5x_416.onnx
    /// </para>
    /// </remarks>
    public class NanoDetPlusObjectDetectorMultiBackend : NanoDetPlusObjectDetectorBase<MultiBackendNet>
    {
        // Public Methods
        /// <summary>
        /// Initializes a new instance of the <see cref="NanoDetPlusObjectDetectorMultiBackend"/> class.
        /// </summary>
        /// <param name="modelFilepath">Path to the model file. For OpenCV, typically an ONNX file; when <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/>, a serialized path that <see cref="Unity.InferenceEngine.ModelLoader.Load(string)"/> can load.</param>
        /// <param name="classesFilepath">Path to the text file containing class names.</param>
        /// <param name="inputSize">Input size for the network (default: 416x416).</param>
        /// <param name="confThreshold">Confidence threshold for filtering detections.</param>
        /// <param name="nmsThreshold">Non-maximum suppression threshold.</param>
        /// <param name="topK">Maximum number of output detections.</param>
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
        public NanoDetPlusObjectDetectorMultiBackend(string modelFilepath, string classesFilepath, Size inputSize,
            float confThreshold = 0.35f, float nmsThreshold = 0.6f, int topK = 300,
            int backend = Dnn.DNN_BACKEND_OPENCV, int target = Dnn.DNN_TARGET_CPU,
            int engine = Dnn.ENGINE_AUTO)
            : base(backend, target, engine)
        {
            if (string.IsNullOrEmpty(modelFilepath))
            {
                throw new ArgumentException("Model filepath cannot be empty.", nameof(modelFilepath));
            }

            if (inputSize == null)
            {
                throw new ArgumentNullException(nameof(inputSize), "Input size cannot be null.");
            }

            List<string> cachedUnconnectedOutLayersNames;
            MultiBackendNet objectDetectionNet;
            try
            {
                objectDetectionNet = MultiBackendDnn.ReadNet(modelFilepath, DnnEngine);
                objectDetectionNet.SetPreferableBackend(DnnBackend);
                objectDetectionNet.SetPreferableTarget(DnnTarget);
                cachedUnconnectedOutLayersNames = objectDetectionNet.GetUnconnectedOutLayersNames();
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

            InitializeNanoDetPlusCore(objectDetectionNet, cachedUnconnectedOutLayersNames, classesFilepath, inputSize,
                confThreshold, nmsThreshold, topK);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NanoDetPlusObjectDetectorMultiBackend"/> class using typed OpenCV inference settings (recommended).
        /// </summary>
        /// <inheritdoc cref="NanoDetPlusObjectDetectorMultiBackend(string, string, Size, float, float, int, int, int, int)"/>
        /// <param name="backend">OpenCV DNN backend kind.</param>
        /// <param name="target">OpenCV DNN target kind.</param>
        /// <param name="engine">OpenCV DNN engine kind used when loading the OpenCV path.</param>
        public NanoDetPlusObjectDetectorMultiBackend(string modelFilepath, string classesFilepath, Size inputSize,
            float confThreshold, float nmsThreshold, int topK,
            OpenCVDnnInferenceBackendKind backend,
            OpenCVDnnInferenceTargetKind target,
            OpenCVDnnInferenceEngineKind engine = OpenCVDnnInferenceEngineKind.Auto)
            : this(modelFilepath, classesFilepath, inputSize, confThreshold, nmsThreshold, topK,
                OpenCVDnnInferenceUtils.ToBackendId(backend),
                OpenCVDnnInferenceUtils.ToTargetId(target),
                OpenCVDnnInferenceUtils.ToEngineId(engine))
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NanoDetPlusObjectDetectorMultiBackend"/> class using typed Unity Sentis inference settings (recommended).
        /// </summary>
        /// <inheritdoc cref="NanoDetPlusObjectDetectorMultiBackend(string, string, Size, float, float, int, int, int, int)"/>
        /// <param name="backend">Sentis inference backend kind.</param>
        /// <param name="target">Sentis inference target kind.</param>
        public NanoDetPlusObjectDetectorMultiBackend(string modelFilepath, string classesFilepath, Size inputSize,
            float confThreshold, float nmsThreshold, int topK,
            SentisInferenceBackendKind backend,
            SentisInferenceTargetKind target)
            : this(modelFilepath, classesFilepath, inputSize, confThreshold, nmsThreshold, topK,
                SentisInferenceUtils.ToBackendId(backend),
                SentisInferenceUtils.ToTargetId(target),
                Dnn.ENGINE_AUTO)
        {
        }

        // Protected Methods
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
            if (_objectDetectionNet.ActiveInferenceFramework == InferenceFrameworkKind.UnitySentis
                && _objectDetectionNet is IDnnAsyncInferenceNet)
            {
                ThrowIfDisposed();

                Mat image = GetValidatedSingleBgrInput(inputs);

                using (Mat inputBlob = PreProcess(image))
                {
                    _forwardOutputList.Clear();
                    _objectDetectionNet.SetInput(inputBlob);
                    await _objectDetectionNet.ForwardAsync(_forwardOutputList, _cachedUnconnectedOutLayersNames, cancellationToken);
                }

                Mat submat = PostProcess(_forwardOutputList[0], image.sizeAsValueTuple());

                return new Mat[] { submat };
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
    }
}
#endif
