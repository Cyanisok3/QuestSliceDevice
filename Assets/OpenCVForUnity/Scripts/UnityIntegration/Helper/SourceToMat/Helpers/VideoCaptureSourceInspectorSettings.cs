using System;
using UnityEngine;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat
{
    /// <summary>
    /// Unity-serializable source inspector settings for <see cref="VideoCaptureToMatHelper"/>.
    /// </summary>
    [Serializable]
    public sealed class VideoCaptureSourceInspectorSettings
    {
        [Tooltip("Video file path relative to the StreamingAssets folder, or an absolute path/URI.")]
        public string RequestedVideoFilePath = string.Empty;

        [Tooltip("When enabled, playback loops after the last frame.")]
        public bool Loop = true;

        /// <summary>
        /// Copies all fields from <paramref name="source"/>.
        /// </summary>
        /// <param name="source">The settings to copy from.</param>
        public void CopyFrom(VideoCaptureSourceInspectorSettings source)
        {
            if (source == null)
            {
                return;
            }

            RequestedVideoFilePath = source.RequestedVideoFilePath ?? string.Empty;
            Loop = source.Loop;
        }
    }
}
