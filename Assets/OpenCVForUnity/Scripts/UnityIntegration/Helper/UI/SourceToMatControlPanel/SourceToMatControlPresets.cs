using System;
using UnityEngine;

namespace OpenCVForUnity.UnityIntegration.Helper.UI
{
    /// <summary>
    /// Inspector presets used by <see cref="SourceToMatControlPanel"/> capability sections
    /// (image/video paths, camera device/resolution, source textures, and mat-update FPS).
    /// </summary>
    /// <remarks>
    /// Presets are optional shortcuts listed after each leading <c>Default:</c> dropdown row.
    /// They are not required for a section to appear; inspector defaults are always exposed as
    /// <c>Default:</c> entries by <see cref="SourceToMatControlPanelDefaults"/> even when preset arrays are empty.
    /// A preset may reference the same value as the default; both rows remain visible so users can distinguish
    /// restoring the scene default from choosing a named shortcut.
    /// </remarks>
    [Serializable]
    public sealed class SourceToMatControlPresets
    {
        // Nested Types
        /// <summary>
        /// Labeled file path preset (image or video).
        /// </summary>
        [Serializable]
        public sealed class PathPreset
        {
            [Tooltip("Display label shown in the control panel dropdown.")]
            public string Label = string.Empty;

            [Tooltip("File path relative to StreamingAssets, or an absolute path/URI.")]
            public string Path = string.Empty;
        }

        /// <summary>
        /// Labeled camera resolution and FPS preset.
        /// </summary>
        [Serializable]
        public sealed class ResolutionPreset
        {
            [Tooltip("Display label shown in the control panel dropdown.")]
            public string Label = string.Empty;

            [Tooltip("Requested capture width in pixels.")]
            public int Width;

            [Tooltip("Requested capture height in pixels.")]
            public int Height;

            [Tooltip("Requested capture frame rate.")]
            public float Fps;
        }

        /// <summary>
        /// Labeled camera device override or favorite entry.
        /// </summary>
        [Serializable]
        public sealed class DevicePreset
        {
            [Tooltip("Display label shown in the control panel dropdown.")]
            public string Label = string.Empty;

            [Tooltip("Device name or index string assigned to RequestedDeviceName. Empty entries are skipped; the panel always offers Auto for an empty request.")]
            public string DeviceNameOrIndex = string.Empty;
        }

        /// <summary>
        /// Labeled <see cref="Texture"/> preset for Unity texture-backed helpers.
        /// </summary>
        [Serializable]
        public sealed class TexturePreset
        {
            [Tooltip("Display label shown in the control panel dropdown.")]
            public string Label = string.Empty;

            [Tooltip("Texture assigned to SourceTexture on the helper.")]
            public Texture Texture;
        }

        /// <summary>
        /// Labeled mat-update FPS preset for helpers that implement mat-update FPS control.
        /// </summary>
        [Serializable]
        public sealed class MatUpdateFPSPreset
        {
            [Tooltip("Display label shown in the control panel dropdown.")]
            public string Label = string.Empty;

            [Tooltip("Requested mat-update rate in frames per second. Values of 0 or less mean update every tick.")]
            public float Fps;
        }

        // Constants
        /// <summary>
        /// Built-in camera resolution presets used when SupportedResolutions and
        /// <see cref="CameraResolutionPresets"/> are both empty.
        /// Includes 320 / 640 / 1280 / 1920 / 2560 widths at 15 FPS then 30 FPS per size,
        /// plus 640x480 @ 60 FPS.
        /// </summary>
#if UNITY_6000_5_OR_NEWER
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
        public static readonly ResolutionPreset[] BUILT_IN_CAMERA_RESOLUTION_PRESETS =
        {
            CreateBuiltInResolutionPreset(320, 240, 15f),
            CreateBuiltInResolutionPreset(320, 240, 30f),
            CreateBuiltInResolutionPreset(640, 480, 15f),
            CreateBuiltInResolutionPreset(640, 480, 30f),
            CreateBuiltInResolutionPreset(640, 480, 60f),
            CreateBuiltInResolutionPreset(1280, 720, 15f),
            CreateBuiltInResolutionPreset(1280, 720, 30f),
            CreateBuiltInResolutionPreset(1920, 1080, 15f),
            CreateBuiltInResolutionPreset(1920, 1080, 30f),
            CreateBuiltInResolutionPreset(2560, 1440, 15f),
            CreateBuiltInResolutionPreset(2560, 1440, 30f),
        };

        /// <summary>
        /// Built-in mat-update FPS presets used when <see cref="MatUpdateFPSPresets"/> is empty.
        /// </summary>
#if UNITY_6000_5_OR_NEWER
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
        public static readonly MatUpdateFPSPreset[] BUILT_IN_MAT_UPDATE_FPS_PRESETS =
        {
            CreateBuiltInMatUpdateFPSPreset("Every Tick", -1f),
            CreateBuiltInMatUpdateFPSPreset("15", 15f),
            CreateBuiltInMatUpdateFPSPreset("30", 30f),
            CreateBuiltInMatUpdateFPSPreset("60", 60f),
        };

        // Public Fields
        [Tooltip("Image file path presets for image-backed helpers.")]
        public PathPreset[] ImagePathPresets = Array.Empty<PathPreset>();

        [Tooltip("Video file path presets for video-backed helpers.")]
        public PathPreset[] VideoPathPresets = Array.Empty<PathPreset>();

        [Tooltip("Optional camera device presets. Used when PreferSupportedDevices is false or runtime enumeration is empty.")]
        public DevicePreset[] CameraDevicePresets = Array.Empty<DevicePreset>();

        [Tooltip("Optional camera resolution presets. Used when PreferSupportedResolutions is false or runtime enumeration is empty. When empty, built-in resolution presets are used.")]
        public ResolutionPreset[] CameraResolutionPresets = Array.Empty<ResolutionPreset>();

        [Tooltip("Source texture presets for texture-backed helpers (for example AsyncGPUReadbackToMatHelper).")]
        public TexturePreset[] SourceTexturePresets = Array.Empty<TexturePreset>();

        [Tooltip("Optional mat-update FPS presets. When empty, built-in mat-update FPS presets are used.")]
        public MatUpdateFPSPreset[] MatUpdateFPSPresets = Array.Empty<MatUpdateFPSPreset>();

        [Tooltip("When enabled, prefer runtime SupportedDevices / SupportedUnityDevices over CameraDevicePresets.")]
        public bool PreferSupportedDevices = true;

        [Tooltip("When enabled, prefer runtime SupportedResolutions over CameraResolutionPresets / built-in presets.")]
        public bool PreferSupportedResolutions = true;

        // Private Methods
        private static ResolutionPreset CreateBuiltInResolutionPreset(int width, int height, float fps)
        {
            return new ResolutionPreset
            {
                Width = width,
                Height = height,
                Fps = fps,
                Label = fps > 0f ? $"{width}x{height} @ {fps:0.###}" : $"{width}x{height} @ (Unknown)",
            };
        }

        private static MatUpdateFPSPreset CreateBuiltInMatUpdateFPSPreset(string label, float fps)
        {
            return new MatUpdateFPSPreset
            {
                Label = label,
                Fps = fps,
            };
        }
    }
}
