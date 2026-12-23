using System;
using UnityEngine;
using UnityEngine.Video;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat
{
    /// <summary>
    /// Unity-serializable source inspector settings for <see cref="UnityVideoPlayerToMatHelper"/>.
    /// </summary>
    [Serializable]
    public sealed class UnityVideoPlayerSourceInspectorSettings
    {
        [Tooltip("Optional VideoPlayer used to read frames. When not set, a player is created or reused on this GameObject.")]
        public VideoPlayer SourceVideoPlayer;

        [Tooltip("Video file path relative to the StreamingAssets folder, or an absolute path/URI.")]
        public string RequestedVideoFilePath = string.Empty;

        [Tooltip("When enabled, playback loops after the last frame.")]
        public bool Loop = true;

        [Tooltip(
            "When enabled, capture uses AsyncGPUReadback during open and playback. " +
            "When disabled, synchronous render-texture copy is used even on platforms that support async readback.")]
        public bool RequestedUseAsyncGPUReadback = true;

        /// <summary>
        /// Copies all fields from <paramref name="source"/>.
        /// </summary>
        /// <param name="source">The settings to copy from.</param>
        public void CopyFrom(UnityVideoPlayerSourceInspectorSettings source)
        {
            if (source == null)
            {
                return;
            }

            SourceVideoPlayer = source.SourceVideoPlayer;
            RequestedVideoFilePath = source.RequestedVideoFilePath ?? string.Empty;
            Loop = source.Loop;
            RequestedUseAsyncGPUReadback = source.RequestedUseAsyncGPUReadback;
        }
    }
}
