using System;
using UnityEngine;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat
{
    /// <summary>
    /// Unity-serializable source inspector settings for <see cref="ImageFileToMatHelper"/>.
    /// </summary>
    [Serializable]
    public sealed class ImageFileSourceInspectorSettings
    {
        [Tooltip("Image file path relative to the StreamingAssets folder, or an absolute path/URI.")]
        public string RequestedImageFilePath = string.Empty;

        [Tooltip("Frame rate at which FrameMat is updated while playing. Throttling pauses while the source is paused. Use -1 for every Unity frame.")]
        public float RequestedMatUpdateFPS = 30f;

        [Tooltip("When enabled, the image source repeats updates while playing. Repeat delivery pauses while the source is paused.")]
        public bool Repeat = true;

        /// <summary>
        /// Copies all fields from <paramref name="source"/>.
        /// </summary>
        /// <param name="source">The settings to copy from.</param>
        public void CopyFrom(ImageFileSourceInspectorSettings source)
        {
            if (source == null)
            {
                return;
            }

            RequestedImageFilePath = source.RequestedImageFilePath ?? string.Empty;
            RequestedMatUpdateFPS = source.RequestedMatUpdateFPS;
            Repeat = source.Repeat;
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
