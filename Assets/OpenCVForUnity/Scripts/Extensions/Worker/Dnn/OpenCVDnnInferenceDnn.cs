#if !UNITY_WSA_10_0

using System;
using OpenCVForUnity.DnnModule;

namespace OpenCVForUnity.Extensions.Worker.DnnModule
{
    /// <summary>
    /// Factory for OpenCV DNN graphs, analogous to <see cref="Dnn"/> for <see cref="OpenCVDnnInferenceNet"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <see cref="ReadNet(string)"/> and <see cref="ReadNet(string, int)"/> /
    /// <see cref="ReadNet(string, OpenCVDnnInferenceEngineKind)"/> load immediately via
    /// <see cref="Dnn.readNet(string)"/> / <see cref="Dnn.readNet(string, string, string, int)"/>
    /// and return a wrapped <see cref="OpenCVDnnInferenceNet"/>. The default engine is OpenCV
    /// <c>ENGINE_AUTO</c>, which resolves to <c>ENGINE_OPENCV</c>.
    /// <c>ENGINE_OPENCV</c> does not support non-CPU backends. Use <c>ENGINE_ORT</c> for the
    /// ONNX Runtime wrapper (ONNX models only; requires an OpenCV build with ONNX Runtime).
    /// Apply <see cref="IDnnInferenceNet.SetPreferableBackend"/> and
    /// <see cref="IDnnInferenceNet.SetPreferableTarget"/> on the returned net before inference.
    /// </para>
    /// </remarks>
    public static class OpenCVDnnInferenceDnn
    {
        // Public Methods
        /// <summary>
        /// Loads a model from disk and returns a wrapped OpenCV <see cref="Net"/>.
        /// </summary>
        /// <param name="model">Filesystem path to the model (e.g. ONNX).</param>
        /// <returns>An <see cref="OpenCVDnnInferenceNet"/> that owns the loaded <see cref="Net"/>.</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="model"/> is null or empty.</exception>
        public static OpenCVDnnInferenceNet ReadNet(string model)
        {
            return ReadNet(model, Dnn.ENGINE_AUTO);
        }

        /// <summary>
        /// Loads a model from disk with the given OpenCV DNN engine and returns a wrapped OpenCV <see cref="Net"/>.
        /// </summary>
        /// <param name="model">Filesystem path to the model (e.g. ONNX).</param>
        /// <param name="engine">
        /// OpenCV <c>ENGINE_*</c> constant. <c>ENGINE_AUTO</c> resolves to <c>ENGINE_OPENCV</c>.
        /// <c>ENGINE_OPENCV</c> does not support non-CPU backends. Use <c>ENGINE_ORT</c> for the
        /// ONNX Runtime wrapper (ONNX models only; requires an OpenCV build with ONNX Runtime).
        /// </param>
        /// <returns>An <see cref="OpenCVDnnInferenceNet"/> that owns the loaded <see cref="Net"/>.</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="model"/> is null or empty.</exception>
        public static OpenCVDnnInferenceNet ReadNet(string model, int engine)
        {
            if (string.IsNullOrEmpty(model))
            {
                throw new ArgumentException("Model path is null or empty.", nameof(model));
            }

            Net net = Dnn.readNet(model, "", "", engine);
            return new OpenCVDnnInferenceNet(net);
        }

        /// <summary>
        /// Loads a model from disk with the given OpenCV DNN engine and returns a wrapped OpenCV <see cref="Net"/>.
        /// </summary>
        /// <param name="model">Filesystem path to the model (e.g. ONNX).</param>
        /// <param name="engine">
        /// OpenCV DNN engine kind. <see cref="OpenCVDnnInferenceEngineKind.Auto"/> resolves to
        /// <see cref="OpenCVDnnInferenceEngineKind.OpenCv"/>.
        /// <see cref="OpenCVDnnInferenceEngineKind.OpenCv"/> does not support non-CPU backends. Use
        /// <see cref="OpenCVDnnInferenceEngineKind.Ort"/> for the ONNX Runtime wrapper
        /// (ONNX models only; requires an OpenCV build with ONNX Runtime).
        /// </param>
        /// <returns>An <see cref="OpenCVDnnInferenceNet"/> that owns the loaded <see cref="Net"/>.</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="model"/> is null or empty.</exception>
        public static OpenCVDnnInferenceNet ReadNet(string model, OpenCVDnnInferenceEngineKind engine)
        {
            return ReadNet(model, OpenCVDnnInferenceUtils.ToEngineId(engine));
        }

        /// <summary>
        /// Returns whether <paramref name="dnnEngine"/> is a known OpenCV <c>ENGINE_*</c> constant.
        /// </summary>
        /// <param name="dnnEngine">OpenCV <c>ENGINE_*</c> constant.</param>
        public static bool IsKnownEngineId(int dnnEngine)
        {
            return dnnEngine == Dnn.ENGINE_AUTO
                || dnnEngine == Dnn.ENGINE_OPENCV
                || dnnEngine == Dnn.ENGINE_ORT;
        }

        /// <summary>
        /// Returns a short human-readable label for an OpenCV <c>ENGINE_*</c> id, e.g. for UI overlays or logs.
        /// </summary>
        /// <param name="dnnEngine">OpenCV <c>ENGINE_*</c> constant.</param>
        public static string GetEngineDisplayString(int dnnEngine)
        {
            if (dnnEngine == Dnn.ENGINE_AUTO)
            {
                return "AUTO";
            }

            if (dnnEngine == Dnn.ENGINE_OPENCV)
            {
                return "OPENCV";
            }

            if (dnnEngine == Dnn.ENGINE_ORT)
            {
                return "ORT";
            }

            return dnnEngine.ToString();
        }
    }
}

#endif
