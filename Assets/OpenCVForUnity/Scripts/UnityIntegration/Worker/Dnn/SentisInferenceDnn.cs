using System;

#if OPENCV_SENTIS_AVAILABLE
using Unity.InferenceEngine;
#endif

namespace OpenCVForUnity.UnityIntegration.Worker.DnnModule
{
    /// <summary>
    /// Factory for Sentis (Unity Inference Engine) inference nets, parallel to OpenCV Dnn.readNet.
    /// </summary>
    /// <remarks>
    /// Call order: <see cref="ReadNet"/> → <see cref="SentisInferenceNet.SetPreferableBackend"/> (no-op) →
    /// <see cref="SentisInferenceNet.SetPreferableTarget"/> → inference.
    /// <see cref="ReadNet"/> loads the Sentis <c>Model</c> immediately when Sentis integration is available;
    /// the Sentis <c>Worker</c> is created on <see cref="SentisInferenceNet.SetPreferableTarget"/>.
    /// When integration is unavailable, <see cref="ReadNet"/> throws <see cref="NotSupportedException"/>.
    /// <see cref="DNN_BACKEND_UNITY_SENTIS"/> is the canonical Sentis backend discriminator passed to
    /// <see cref="MultiBackendNet.SetPreferableBackend"/>. <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/>
    /// is a public alias for MultiBackend callers.
    /// </remarks>
    public static class SentisInferenceDnn
    {
        // Constants
        /// <summary>
        /// Backend id for Sentis inference when using <see cref="MultiBackendNet.SetPreferableBackend"/>.
        /// Not an OpenCV <c>DNN_BACKEND_*</c> value and not OpenCV/Intel
        /// <see cref="OpenCVForUnity.DnnModule.Dnn.DNN_BACKEND_INFERENCE_ENGINE"/>.
        /// </summary>
        public const int DNN_BACKEND_UNITY_SENTIS = 100;

        internal const string UNAVAILABLE_MESSAGE =
            "Unity Sentis integration is not available in this OpenCV for Unity build. " +
            "Install com.unity.ai.inference 2.6.1 or newer and enable Sentis integration in the OpenCV for Unity Editor settings.";

        // Public Methods
        /// <summary>
        /// Loads a Sentis model from <paramref name="model"/> and returns a <see cref="SentisInferenceNet"/>
        /// without creating a Sentis <c>Worker</c> yet.
        /// </summary>
        /// <param name="model">
        /// Filesystem path to a Sentis or ONNX model loadable by <c>ModelLoader.Load</c> when Sentis is integrated.
        /// Paths ending with <c>.onnx</c> (case-insensitive) are rewritten to <c>.sentis</c> before load.
        /// </param>
        /// <returns>A <see cref="SentisInferenceNet"/> that owns the loaded Sentis <c>Model</c>.</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="model"/> is null or empty.</exception>
        /// <exception cref="NotSupportedException">Thrown when Sentis integration is unavailable.</exception>
        public static SentisInferenceNet ReadNet(string model)
        {
            if (string.IsNullOrEmpty(model))
            {
                throw new ArgumentException("Model path is null or empty.", nameof(model));
            }

            ThrowIfUnavailable();

#if OPENCV_SENTIS_AVAILABLE
            model = SentisCompanionModelPath.FromOnnxPath(model);

            var loaded = ModelLoader.Load(model);
            return new SentisInferenceNet(loaded);
#else
            throw new NotSupportedException(UNAVAILABLE_MESSAGE);
#endif
        }

        /// <summary>
        /// Same as <see cref="MultiBackendDnn.ResolveSentisModelPathFromOnnxPath"/>.
        /// If <paramref name="modelPath"/> ends with <c>.onnx</c> (case-insensitive),
        /// returns the same path with extension <c>.sentis</c>; otherwise returns <paramref name="modelPath"/> unchanged.
        /// </summary>
        /// <param name="modelPath">Model path (StreamingAssets-relative or absolute filesystem path).</param>
        /// <returns>Companion <c>.sentis</c> path when the input ends with <c>.onnx</c>; otherwise the original path.</returns>
        public static string ResolveSentisModelPathFromOnnxPath(string modelPath)
        {
            return SentisCompanionModelPath.FromOnnxPath(modelPath);
        }

        // Internal Methods
        internal static void ThrowIfUnavailable()
        {
            if (!OpenCVForUnityEnv.IsSentisIntegrationAvailable)
            {
                throw new NotSupportedException(UNAVAILABLE_MESSAGE);
            }
        }
    }
}
