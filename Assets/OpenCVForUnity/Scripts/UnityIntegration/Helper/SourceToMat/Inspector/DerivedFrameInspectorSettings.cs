using System;
using OpenCVForUnity.Extensions.SourceToMat;
using OpenCVForUnity.Extensions.SourceToMat.DerivedFrame;
using UnityEngine;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat
{
    /// <summary>
    /// Unity-serializable derived frame settings for <see cref="SourceToMatHelperBase"/>.
    /// </summary>
    [Serializable]
    public sealed class DerivedFrameInspectorSettings
    {
        private const string DEFAULT_SETTINGS_NAME = "default";
        private const float DEFAULT_SCALE_RATIO = 1f;
        private const float MIN_SCALE_RATIO = 0.0001f;
        private const int DEFAULT_PROCESS_EVERY_N_FRAMES = 1;
#if UNITY_6000_5_OR_NEWER
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
        private static readonly SourceToMatColorFormat DEFAULT_OUTPUT_COLOR_FORMAT = SourceToMatColorFormat.RGBA;

        [Tooltip("When enabled, this derived frame is registered on the wrapped source.")]
        public bool Enabled = true;

        [Tooltip("Derived frame identifier. Must be unique within the helper settings list.")]
        public string Name = DEFAULT_SETTINGS_NAME;

        [Tooltip("Spatial scale applied by this derived frame.")]
        public float ScaleRatio = 1f;

        [Tooltip("When enabled, the derived frame output color format matches the source layer.")]
        public bool UseSourceOutputColorFormat = true;

        [Tooltip("Output pixel format for this derived frame. Used only when not matching the source layer.")]
        public SourceToMatColorFormat OutputColorFormat = SourceToMatColorFormat.RGBA;

        [Tooltip("Recompute on the first source update, then every Nth source update. Intermediate updates skip.")]
        public int ProcessEveryNFrames = 1;

        /// <summary>
        /// Gets the resolved derived frame name, substituting a default when <see cref="Name"/> is empty.
        /// </summary>
        /// <returns>The resolved derived frame name.</returns>
        public string GetResolvedName()
        {
            return string.IsNullOrEmpty(Name) ? DEFAULT_SETTINGS_NAME : Name;
        }

        /// <summary>
        /// Creates a runtime <see cref="DerivedFrameSettings"/> from these inspector settings.
        /// </summary>
        /// <returns>The derived frame configuration.</returns>
        public DerivedFrameSettings ToSettings()
        {
            return new DerivedFrameSettings
            {
                Name = GetResolvedName(),
                ScaleRatio = ScaleRatio,
                OutputColorFormat = UseSourceOutputColorFormat ? null : OutputColorFormat,
                ProcessEveryNFrames = ProcessEveryNFrames,
            };
        }

        /// <summary>
        /// Clamps inspector-editable values to supported ranges.
        /// Unity array elements are zero-initialized and ignore field initializers; defaults are restored when detected.
        /// </summary>
        public void NormalizeInspectorValues()
        {
            if (LooksLikeUninitializedInspectorElement())
            {
                ApplyInspectorDefaults();
                return;
            }

            if (ScaleRatio <= 0f)
            {
                ScaleRatio = DEFAULT_SCALE_RATIO;
            }
            else
            {
                ScaleRatio = Mathf.Max(MIN_SCALE_RATIO, ScaleRatio);
            }

            ProcessEveryNFrames = Mathf.Max(DEFAULT_PROCESS_EVERY_N_FRAMES, ProcessEveryNFrames);
            if (string.IsNullOrEmpty(Name))
            {
                Name = DEFAULT_SETTINGS_NAME;
            }
        }

        private bool LooksLikeUninitializedInspectorElement()
        {
            if (ScaleRatio <= 0f
                && ProcessEveryNFrames <= 0
                && !Enabled
                && string.IsNullOrEmpty(Name))
            {
                return true;
            }

            return Mathf.Approximately(ScaleRatio, MIN_SCALE_RATIO)
                && ProcessEveryNFrames == DEFAULT_PROCESS_EVERY_N_FRAMES
                && !Enabled
                && Name == DEFAULT_SETTINGS_NAME
                && !UseSourceOutputColorFormat
                && OutputColorFormat == SourceToMatColorFormat.GRAY;
        }

        private void ApplyInspectorDefaults()
        {
            Enabled = true;
            Name = DEFAULT_SETTINGS_NAME;
            ScaleRatio = DEFAULT_SCALE_RATIO;
            UseSourceOutputColorFormat = true;
            OutputColorFormat = DEFAULT_OUTPUT_COLOR_FORMAT;
            ProcessEveryNFrames = DEFAULT_PROCESS_EVERY_N_FRAMES;
        }

        /// <summary>
        /// Returns whether layout-affecting inspector fields match <paramref name="other"/>.
        /// Ignores <see cref="ProcessEveryNFrames"/>.
        /// </summary>
        /// <param name="other">The settings to compare.</param>
        /// <returns><see langword="true"/> when layout-affecting fields are equivalent; otherwise <see langword="false"/>.</returns>
        public bool LayoutContentEquals(DerivedFrameInspectorSettings other)
        {
            if (other == null)
            {
                return false;
            }

            return Enabled == other.Enabled
                && GetResolvedName() == other.GetResolvedName()
                && Mathf.Approximately(ScaleRatio, other.ScaleRatio)
                && UseSourceOutputColorFormat == other.UseSourceOutputColorFormat
                && OutputColorFormat == other.OutputColorFormat;
        }

        /// <summary>
        /// Returns whether all serialized fields match <paramref name="other"/>.
        /// </summary>
        /// <param name="other">The settings to compare.</param>
        /// <returns><see langword="true"/> when equivalent; otherwise <see langword="false"/>.</returns>
        public bool ContentEquals(DerivedFrameInspectorSettings other)
        {
            if (other == null)
            {
                return false;
            }

            return LayoutContentEquals(other)
                && ProcessEveryNFrames == other.ProcessEveryNFrames;
        }

        /// <summary>
        /// Creates a shallow copy of these settings.
        /// </summary>
        /// <returns>A new settings instance with the same values.</returns>
        public DerivedFrameInspectorSettings Clone()
        {
            return new DerivedFrameInspectorSettings
            {
                Enabled = Enabled,
                Name = Name,
                ScaleRatio = ScaleRatio,
                UseSourceOutputColorFormat = UseSourceOutputColorFormat,
                OutputColorFormat = OutputColorFormat,
                ProcessEveryNFrames = ProcessEveryNFrames,
            };
        }
    }
}
