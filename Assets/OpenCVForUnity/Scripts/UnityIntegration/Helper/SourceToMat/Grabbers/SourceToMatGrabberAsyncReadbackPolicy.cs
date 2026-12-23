using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat.Grabbers
{
    /// <summary>
    /// Resolves whether a grabber should use async GPU readback from a requested preference and platform capabilities.
    /// </summary>
    internal static class SourceToMatGrabberAsyncReadbackPolicy
    {
        /// <summary>
        /// Computes the effective async GPU readback mode for capture.
        /// </summary>
        /// <param name="requested">User-requested async readback preference.</param>
        /// <param name="sourceTextureForFormatCheck">
        /// Optional source texture used to evaluate async readback format support. When <see langword="null"/>, only
        /// platform support is considered.
        /// </param>
        internal static bool ComputeEffectiveUseAsyncGPUReadback(bool requested, Texture sourceTextureForFormatCheck)
        {
            if (!requested)
            {
                return false;
            }

            if (!SystemInfo.supportsAsyncGPUReadback)
            {
                return false;
            }

            if (sourceTextureForFormatCheck != null
                && !IsSourceTextureFormatSupportedForAsyncReadback(sourceTextureForFormatCheck))
            {
                return false;
            }

            return true;
        }

        private static bool IsSourceTextureFormatSupportedForAsyncReadback(Texture sourceTexture)
        {
#if UNITY_2023_2_OR_NEWER
            return SystemInfo.IsFormatSupported(sourceTexture.graphicsFormat, GraphicsFormatUsage.ReadPixels);
#else
            return SystemInfo.IsFormatSupported(sourceTexture.graphicsFormat, FormatUsage.ReadPixels);
#endif
        }
    }
}
