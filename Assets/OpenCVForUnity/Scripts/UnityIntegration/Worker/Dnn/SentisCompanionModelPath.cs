using System;
using System.IO;

namespace OpenCVForUnity.UnityIntegration.Worker.DnnModule
{
    /// <summary>
    /// Derives companion <c>.sentis</c> model paths from ONNX paths (shared by MultiBackend / Sentis factories).
    /// </summary>
    /// <remarks>
    /// Always compiled; does not reference Sentis types. Public callers use
    /// <see cref="MultiBackendDnn.ResolveSentisModelPathFromOnnxPath"/>
    /// (and <c>SentisInferenceDnn.ResolveSentisModelPathFromOnnxPath</c> when Sentis is available).
    /// </remarks>
    internal static class SentisCompanionModelPath
    {
        /// <summary>
        /// If <paramref name="modelPath"/> ends with <c>.onnx</c> (case-insensitive),
        /// returns the same path with extension <c>.sentis</c>; otherwise returns <paramref name="modelPath"/> unchanged.
        /// Null or empty paths are returned as-is.
        /// </summary>
        /// <param name="modelPath">Model path (StreamingAssets-relative or absolute filesystem path).</param>
        /// <returns>Companion <c>.sentis</c> path when the input ends with <c>.onnx</c>; otherwise the original path.</returns>
        internal static string FromOnnxPath(string modelPath)
        {
            if (string.IsNullOrEmpty(modelPath))
            {
                return modelPath;
            }

            if (!modelPath.EndsWith(".onnx", StringComparison.OrdinalIgnoreCase))
            {
                return modelPath;
            }

            return Path.ChangeExtension(modelPath, ".sentis");
        }
    }
}
