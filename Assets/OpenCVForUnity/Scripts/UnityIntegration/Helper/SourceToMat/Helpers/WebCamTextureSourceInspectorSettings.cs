#if !OPENCV_DONT_USE_WEBCAMTEXTURE_API

using System;
using UnityEngine;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat
{
    /// <summary>
    /// Unity-serializable source inspector settings for <see cref="WebCamTextureToMatHelper"/>.
    /// </summary>
    [Serializable]
    public sealed class WebCamTextureSourceInspectorSettings
    {
        [Tooltip("Name of the camera device to use, or a device index string.")]
        public string RequestedDeviceName = string.Empty;

        [Tooltip("Requested camera frame width in pixels.")]
        public int RequestedWidth = 640;

        [Tooltip("Requested camera frame height in pixels.")]
        public int RequestedHeight = 480;

        [Tooltip("Requested camera frame rate in frames per second. Values less than 0 omit the FPS argument.")]
        public float RequestedFPS = 30f;

        [Tooltip("When enabled, prefers a front-facing camera when resolving by kind.")]
        public bool RequestedIsFrontFacing;

        [Tooltip(
            "When enabled, uses AsyncGPUReadback for WebCam frames. " +
            "On WebGPU this is always forced on regardless of this setting.")]
        public bool RequestedUseAsyncGPUReadback;

        /// <summary>
        /// Copies all fields from <paramref name="source"/>.
        /// </summary>
        /// <param name="source">The settings to copy from.</param>
        public void CopyFrom(WebCamTextureSourceInspectorSettings source)
        {
            if (source == null)
            {
                return;
            }

            RequestedDeviceName = source.RequestedDeviceName ?? string.Empty;
            RequestedWidth = source.RequestedWidth;
            RequestedHeight = source.RequestedHeight;
            RequestedFPS = source.RequestedFPS;
            RequestedIsFrontFacing = source.RequestedIsFrontFacing;
            RequestedUseAsyncGPUReadback = source.RequestedUseAsyncGPUReadback;
        }

        /// <summary>
        /// Clamps width, height, and FPS to valid values.
        /// </summary>
        public void ClampDimensions()
        {
            RequestedWidth = (int)Mathf.Clamp(RequestedWidth, 0f, float.MaxValue);
            RequestedHeight = (int)Mathf.Clamp(RequestedHeight, 0f, float.MaxValue);
            RequestedFPS = Mathf.Clamp(RequestedFPS, -1f, float.MaxValue);
        }
    }
}

#endif
