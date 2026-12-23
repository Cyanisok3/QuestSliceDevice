using System;

#if !UNITY_WSA_10_0

using OpenCVForUnity.DnnModule;

#endif

namespace OpenCVForUnity.UnityIntegration.Worker.DnnModule
{
    /// <summary>
    /// Subset of OpenCV <see cref="OpenCVForUnity.DnnModule.Dnn"/> for loading models that may run on either
    /// OpenCV DNN or Sentis (<c>com.unity.ai.inference</c>).
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Backend id <see cref="DNN_BACKEND_UNITY_SENTIS"/> / <see cref="DNN_BACKEND_UNITY_INFERENCE_ENGINE"/></b> aliases
    /// <see cref="SentisInferenceDnn.DNN_BACKEND_UNITY_SENTIS"/> for Sentis. It is <b>not</b> the same value as OpenCV’s Intel OpenVINO backend constant
    /// <see cref="OpenCVForUnity.DnnModule.Dnn.DNN_BACKEND_INFERENCE_ENGINE"/> (different numeric id and vendor).
    /// </para>
    /// <para>
    /// <b>Call order</b> must follow classic DNN usage:
    /// <see cref="ReadNet"/> → <see cref="MultiBackendNet.SetPreferableBackend"/> → <see cref="MultiBackendNet.SetPreferableTarget"/> →
    /// <see cref="MultiBackendNet.GetUnconnectedOutLayersNames"/> before inference
    /// (<see cref="MultiBackendNet.SetInput"/> / <see cref="MultiBackendNet.Forward"/>).
    /// Calling <see cref="MultiBackendNet.GetUnconnectedOutLayersNames"/> before both <c>SetPreferable*</c> calls will fail.
    /// </para>
    /// <para>
    /// <see cref="ReadNet(string)"/> and <see cref="ReadNet(string, int)"/> only store the model path and engine;
    /// they do not load an OpenCV <see cref="OpenCVForUnity.DnnModule.Net"/>
    /// or construct a Sentis <c>Worker</c> until the backend and target are set on <see cref="MultiBackendNet"/>
    /// (see that type for deferred initialization details). The engine is applied on the OpenCV path only and
    /// is ignored on the Sentis path. The default engine is OpenCV <c>ENGINE_AUTO</c>, which resolves to
    /// <c>ENGINE_OPENCV</c>. <c>ENGINE_OPENCV</c> does not support non-CPU backends. Use <c>ENGINE_ORT</c>
    /// for the ONNX Runtime wrapper on the OpenCV path (ONNX models only; requires an OpenCV build with ONNX Runtime).
    /// </para>
    /// </remarks>
    public static class MultiBackendDnn
    {
        // Constants
        /// <summary>
        /// Alias of <see cref="SentisInferenceDnn.DNN_BACKEND_UNITY_SENTIS"/> for MultiBackend API callers.
        /// Use with <c>com.unity.ai.inference</c> 2.6.1 or newer and the <c>OPENCV_SENTIS_AVAILABLE</c> script define.
        /// Not the OpenCV/Intel <see cref="OpenCVForUnity.DnnModule.Dnn.DNN_BACKEND_INFERENCE_ENGINE"/> id.
        /// </summary>
        public const int DNN_BACKEND_UNITY_SENTIS = SentisInferenceDnn.DNN_BACKEND_UNITY_SENTIS;

        /// <summary>
        /// Alias of <see cref="DNN_BACKEND_UNITY_SENTIS"/> for the Sentis path. This is the same <b>discriminator
        /// value</b> as <see cref="DNN_BACKEND_UNITY_SENTIS"/>; it is unrelated to OpenCV’s
        /// <see cref="OpenCVForUnity.DnnModule.Dnn.DNN_BACKEND_INFERENCE_ENGINE"/> (Intel OpenVINO).
        /// </summary>
        public const int DNN_BACKEND_UNITY_INFERENCE_ENGINE = DNN_BACKEND_UNITY_SENTIS;

        // Public Methods
        /// <summary>
        /// Factory with the same signature as <see cref="OpenCVForUnity.DnnModule.Dnn.readNet(string)"/>; returns
        /// <see cref="MultiBackendNet"/>, which does <b>not</b> construct an OpenCV <see cref="OpenCVForUnity.DnnModule.Net"/>
        /// or a Sentis <c>Worker</c> at this point—initialization is deferred until
        /// <see cref="MultiBackendNet.SetPreferableBackend"/> and <see cref="MultiBackendNet.SetPreferableTarget"/> (see
        /// <see cref="MultiBackendNet"/> remarks).
        /// </summary>
        /// <param name="model">Filesystem path to the model (e.g. ONNX for OpenCV, serialized model for Sentis when that path is used).</param>
        public static MultiBackendNet ReadNet(string model)
        {
#if !UNITY_WSA_10_0
            return ReadNet(model, Dnn.ENGINE_AUTO);
#else
            // Same numeric value as OpenCV Dnn.ENGINE_AUTO (Dnn module is not compiled on UWP).
            return ReadNet(model, 0);
#endif
        }

        /// <summary>
        /// Factory matching <see cref="ReadNet(string)"/> with an OpenCV DNN engine for the OpenCV path.
        /// </summary>
        /// <param name="model">Filesystem path to the model (e.g. ONNX for OpenCV, serialized model for Sentis when that path is used).</param>
        /// <param name="engine">
        /// OpenCV <c>ENGINE_*</c> constant stored until the OpenCV path actually loads the graph.
        /// Ignored on the Sentis path. <c>ENGINE_AUTO</c> resolves to <c>ENGINE_OPENCV</c>.
        /// <c>ENGINE_OPENCV</c> does not support non-CPU backends. Use <c>ENGINE_ORT</c> for the
        /// ONNX Runtime wrapper (ONNX models only; requires an OpenCV build with ONNX Runtime).
        /// </param>
        public static MultiBackendNet ReadNet(string model, int engine)
        {
            return new MultiBackendNet(model, engine);
        }

        /// <summary>
        /// If <paramref name="modelPath"/> ends with <c>.onnx</c> (case-insensitive),
        /// returns the same path with extension <c>.sentis</c>; otherwise returns <paramref name="modelPath"/> unchanged.
        /// Null or empty paths are returned as-is.
        /// </summary>
        /// <param name="modelPath">Model path (StreamingAssets-relative or absolute filesystem path).</param>
        /// <returns>Companion <c>.sentis</c> path when the input ends with <c>.onnx</c>; otherwise the original path.</returns>
        public static string ResolveSentisModelPathFromOnnxPath(string modelPath)
        {
            return SentisCompanionModelPath.FromOnnxPath(modelPath);
        }

        /// <summary>
        /// <c>@deprecated</c> Use <see cref="ReadNet(string)"/>.
        /// </summary>
        /// <param name="model">Filesystem path to the model.</param>
        [Obsolete("Use ReadNet() instead.")]
        public static MultiBackendNet readNet(string model) => ReadNet(model);

        /// <summary>
        /// Returns a short human-readable label for a DNN backend id (OpenCV <c>DNN_BACKEND_*</c> or
        /// <see cref="DNN_BACKEND_UNITY_SENTIS"/> / <see cref="DNN_BACKEND_UNITY_INFERENCE_ENGINE"/>; same Sentis discriminator), e.g. for UI overlays or logs.
        /// </summary>
        /// <param name="dnnBackend">Value from <see cref="OpenCVForUnity.Extensions.Worker.DnnModule.DnnInferenceWorkerBase.DnnBackend"/> or equivalent.</param>
        [Obsolete("Use MultiBackendNet.GetBackendDisplayString instead.")]
        public static string GetBackendDisplayString(int dnnBackend) =>
            MultiBackendNet.GetBackendDisplayString(dnnBackend);

        /// <summary>
        /// Returns a short human-readable label for a target id. Delegates to <see cref="MultiBackendNet.GetTargetDisplayString"/>.
        /// </summary>
        /// <param name="dnnTarget">Value from <see cref="OpenCVForUnity.Extensions.Worker.DnnModule.DnnInferenceWorkerBase.DnnTarget"/> or equivalent.</param>
        [Obsolete("Use MultiBackendNet.GetTargetDisplayString instead.")]
        public static string GetTargetDisplayString(int dnnTarget) =>
            MultiBackendNet.GetTargetDisplayString(dnnTarget);
    }
}
