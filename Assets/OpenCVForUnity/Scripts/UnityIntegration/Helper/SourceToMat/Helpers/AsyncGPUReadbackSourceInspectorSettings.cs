using System;
using UnityEngine;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat
{
    /// <summary>
    /// Unity-serializable source inspector settings for <see cref="AsyncGPUReadbackToMatHelper"/>.
    /// </summary>
    [Serializable]
    public sealed class AsyncGPUReadbackSourceInspectorSettings
    {
        [Tooltip("Source texture read back into OpenCV Mat buffers.")]
        public Texture SourceTexture;

        [Tooltip("Frame rate at which FrameMat is updated while playing. Use -1 for every Unity frame.")]
        public float RequestedMatUpdateFPS = 30f;

        [Tooltip(
            "When enabled, capture uses AsyncGPUReadback during open and playback. " +
            "When disabled, synchronous texture copy is used even on platforms that support async readback.")]
        public bool RequestedUseAsyncGPUReadback = true;

        /// <summary>
        /// Copies all fields from <paramref name="source"/>.
        /// </summary>
        /// <param name="source">The settings to copy from.</param>
        public void CopyFrom(AsyncGPUReadbackSourceInspectorSettings source)
        {
            if (source == null)
            {
                return;
            }

            SourceTexture = source.SourceTexture;
            RequestedMatUpdateFPS = source.RequestedMatUpdateFPS;
            RequestedUseAsyncGPUReadback = source.RequestedUseAsyncGPUReadback;
        }

        /// <summary>
        /// Clamps <see cref="RequestedMatUpdateFPS"/> to valid values.
        /// </summary>
        public void ClampRequestedMatUpdateFPS()
        {
            RequestedMatUpdateFPS = Mathf.Clamp(RequestedMatUpdateFPS, -1f, float.MaxValue);
        }
    }
}
