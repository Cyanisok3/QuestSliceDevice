using System;
using OpenCVForUnity.Extensions.SourceToMat;
using UnityEngine;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat
{
    /// <summary>
    /// Unity-serializable common inspector settings shared by <see cref="SourceToMatHelperBase"/>
    /// and <see cref="MultiSourceToMatHelper"/>.
    /// </summary>
    /// <remarks>
    /// Field order matches <see cref="SourceToMatHelperBase"/> (Transform, Output, then Tick).
    /// </remarks>
    [Serializable]
    public sealed class SourceToMatCommonInspectorSettings
    {
        private const int DEFAULT_INIT_TIMEOUT_MS = 20000;

        [Tooltip("Rotate the output image 90 degrees clockwise.")]
        public bool Rotate90Degree;

        [Tooltip("Flip the output image vertically.")]
        public bool FlipVertical;

        [Tooltip("Flip the output image horizontally.")]
        public bool FlipHorizontal;

        [Tooltip("Output pixel format for FrameMat.")]
        public SourceToMatColorFormat OutputColorFormat = SourceToMatColorFormat.RGBA;

        [Tooltip("Initialization wait timeout in milliseconds.")]
        public int InitTimeoutMs = DEFAULT_INIT_TIMEOUT_MS;

        [Tooltip("When enabled, Update advances the wrapped source each frame. When disabled, call Tick() or Tick(float) manually.")]
        public bool AutoTick = true;

        /// <summary>
        /// Copies all fields from <paramref name="source"/>.
        /// </summary>
        /// <param name="source">The settings to copy from.</param>
        public void CopyFrom(SourceToMatCommonInspectorSettings source)
        {
            if (source == null)
            {
                return;
            }

            Rotate90Degree = source.Rotate90Degree;
            FlipVertical = source.FlipVertical;
            FlipHorizontal = source.FlipHorizontal;
            OutputColorFormat = source.OutputColorFormat;
            InitTimeoutMs = source.InitTimeoutMs;
            AutoTick = source.AutoTick;
        }

        /// <summary>
        /// Clamps <see cref="InitTimeoutMs"/> to a non-negative value.
        /// </summary>
        public void ClampInitTimeoutMs()
        {
            InitTimeoutMs = Mathf.Max(0, InitTimeoutMs);
        }
    }
}
