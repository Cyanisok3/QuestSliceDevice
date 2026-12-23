using System.Collections.Generic;
using OpenCVForUnity.UnityIntegration.Helper.SourceToMat;
using UnityEngine;

namespace OpenCVForUnity.UnityIntegration.Helper.UI
{
    /// <summary>
    /// Inspector-default capability snapshots used by <see cref="SourceToMatControlPanel"/> dropdown rows labeled <c>Default:</c>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <see cref="CaptureFrom"/> is invoked when the panel binds a target or when
    /// <see cref="SourceToMatControlTarget.GetCaptureIdentity"/> changes. It is not refreshed on
    /// <see cref="SourceToMatHelperBase.OnInitialized"/> or routine capability edits.
    /// </para>
    /// <para>
    /// <b>Single helper:</b> reads the active helper control contracts at capture time.
    /// <b>Multi built-in kinds:</b> reads <see cref="MultiSourceToMatHelper.PerKindSettings"/> per
    /// <see cref="MultiSourceHelperKind"/> so each kind keeps its own default snapshot.
    /// <b>Multi Custom:</b> reads <see cref="MultiSourceToMatHelper.CustomHelperComponent"/> because Custom is
    /// excluded from per-kind Pull/Push caches.
    /// </para>
    /// <para>
    /// Default rows are always prepended when a capability applies, including empty paths and null textures.
    /// Presets may duplicate the same underlying value; both labels remain in the dropdown.
    /// Empty default camera device names are omitted from the dropdown because <c>Auto</c> already represents them.
    /// </para>
    /// </remarks>
    public sealed class SourceToMatControlPanelDefaults
    {
        // Nested Types
        /// <summary>
        /// Captured default values for one helper kind or a single-helper target.
        /// </summary>
        public sealed class CapabilitySnapshot
        {
            public bool HasImagePath;
            public string ImagePath = string.Empty;

            public bool HasVideoPath;
            public string VideoPath = string.Empty;

            public bool HasDeviceName;
            public string DeviceName = string.Empty;

            public bool HasResolution;
            public int ResolutionWidth;
            public int ResolutionHeight;
            public float ResolutionFps;

            public bool HasSourceTexture;
            public Texture SourceTexture;

            public bool HasMatUpdateFPS;
            public float MatUpdateFPS;
        }

        // Private Fields
        private readonly Dictionary<MultiSourceHelperKind, CapabilitySnapshot> _multiSnapshots =
            new Dictionary<MultiSourceHelperKind, CapabilitySnapshot>();

        private CapabilitySnapshot _singleSnapshot;
        private bool _isCaptured;

        // Public Properties
        /// <summary>
        /// Gets whether <see cref="CaptureFrom"/> has completed at least once with a valid target.
        /// </summary>
        public bool IsCaptured => _isCaptured;

        // Public Methods
        /// <summary>
        /// Replaces all snapshots with inspector defaults from <paramref name="target"/>.
        /// </summary>
        /// <param name="target">The resolved control target.</param>
        /// <remarks>
        /// No-op when <paramref name="target"/> is unresolved. For multi targets, captures every built-in kind from
        /// <see cref="MultiSourceToMatHelper.PerKindSettings"/> and Custom from
        /// <see cref="MultiSourceToMatHelper.CustomHelperComponent"/> when assigned.
        /// </remarks>
        public void CaptureFrom(SourceToMatControlTarget target)
        {
            _multiSnapshots.Clear();
            _singleSnapshot = null;
            _isCaptured = false;

            if (target == null || !target.IsValid)
            {
                return;
            }

            if (target.IsMulti)
            {
                CaptureMultiDefaults(target);
            }
            else
            {
                _singleSnapshot = CaptureFromHelper(target.Helper);
            }

            _isCaptured = true;
        }

        /// <summary>
        /// Tries to read the default image path for the active target context.
        /// </summary>
        public bool TryGetDefaultImagePath(SourceToMatControlTarget target, out string path)
        {
            CapabilitySnapshot snapshot = GetSnapshotForTarget(target);
            if (snapshot == null || !snapshot.HasImagePath)
            {
                path = null;
                return false;
            }

            path = snapshot.ImagePath;
            return true;
        }

        /// <summary>
        /// Tries to read the default video path for the active target context.
        /// </summary>
        public bool TryGetDefaultVideoPath(SourceToMatControlTarget target, out string path)
        {
            CapabilitySnapshot snapshot = GetSnapshotForTarget(target);
            if (snapshot == null || !snapshot.HasVideoPath)
            {
                path = null;
                return false;
            }

            path = snapshot.VideoPath;
            return true;
        }

        /// <summary>
        /// Tries to read the default camera device name for the active target context.
        /// An empty name means auto device selection.
        /// </summary>
        public bool TryGetDefaultDeviceName(SourceToMatControlTarget target, out string deviceName)
        {
            CapabilitySnapshot snapshot = GetSnapshotForTarget(target);
            if (snapshot == null || !snapshot.HasDeviceName)
            {
                deviceName = null;
                return false;
            }

            deviceName = snapshot.DeviceName;
            return true;
        }

        /// <summary>
        /// Tries to read the default camera resolution for the active target context.
        /// </summary>
        public bool TryGetDefaultResolution(
            SourceToMatControlTarget target,
            out int width,
            out int height,
            out float fps)
        {
            CapabilitySnapshot snapshot = GetSnapshotForTarget(target);
            if (snapshot == null || !snapshot.HasResolution)
            {
                width = 0;
                height = 0;
                fps = 0f;
                return false;
            }

            width = snapshot.ResolutionWidth;
            height = snapshot.ResolutionHeight;
            fps = snapshot.ResolutionFps;
            return true;
        }

        /// <summary>
        /// Tries to read the default source texture for the active target context.
        /// </summary>
        public bool TryGetDefaultSourceTexture(SourceToMatControlTarget target, out Texture texture)
        {
            CapabilitySnapshot snapshot = GetSnapshotForTarget(target);
            if (snapshot == null || !snapshot.HasSourceTexture)
            {
                texture = null;
                return false;
            }

            texture = snapshot.SourceTexture;
            return true;
        }

        /// <summary>
        /// Tries to read the default mat-update FPS for the active target context.
        /// </summary>
        public bool TryGetDefaultMatUpdateFPS(SourceToMatControlTarget target, out float fps)
        {
            CapabilitySnapshot snapshot = GetSnapshotForTarget(target);
            if (snapshot == null || !snapshot.HasMatUpdateFPS)
            {
                fps = 0f;
                return false;
            }

            fps = snapshot.MatUpdateFPS;
            return true;
        }

        // Private Methods
        private void CaptureMultiDefaults(SourceToMatControlTarget target)
        {
            MultiSourceToMatHelper multi = target.Multi;
            if (multi == null)
            {
                return;
            }

            MultiSourcePerKindSettings perKind = multi.PerKindSettings;
            if (perKind == null)
            {
                return;
            }

            perKind.EnsureCaches();

#if !OPENCV_DONT_USE_WEBCAMTEXTURE_API
            CaptureWebCamTextureDefaults(
                perKind.WebCamTexture,
                GetOrCreateSnapshot(MultiSourceHelperKind.WebCamTexture));
#endif

            CaptureImageFileDefaults(perKind.ImageFile, GetOrCreateSnapshot(MultiSourceHelperKind.ImageFile));
            CaptureVideoCaptureDefaults(perKind.VideoCapture, GetOrCreateSnapshot(MultiSourceHelperKind.VideoCapture));
            CaptureUnityVideoPlayerDefaults(
                perKind.UnityVideoPlayer,
                GetOrCreateSnapshot(MultiSourceHelperKind.UnityVideoPlayer));
            CaptureAsyncGpuDefaults(
                perKind.AsyncGPUReadback,
                GetOrCreateSnapshot(MultiSourceHelperKind.AsyncGPUReadback));

            SourceToMatHelperBase customHelper = multi.CustomHelperComponent;
            if (customHelper != null)
            {
                _multiSnapshots[MultiSourceHelperKind.Custom] = CaptureFromHelper(customHelper);
            }
        }

        private CapabilitySnapshot GetOrCreateSnapshot(MultiSourceHelperKind kind)
        {
            if (!_multiSnapshots.TryGetValue(kind, out CapabilitySnapshot snapshot))
            {
                snapshot = new CapabilitySnapshot();
                _multiSnapshots[kind] = snapshot;
            }

            return snapshot;
        }

        private static void CaptureImageFileDefaults(
            ImageFileSourceInspectorSettings settings,
            CapabilitySnapshot snapshot)
        {
            if (settings == null || snapshot == null)
            {
                return;
            }

            snapshot.HasImagePath = true;
            snapshot.ImagePath = settings.RequestedImageFilePath ?? string.Empty;
            snapshot.HasMatUpdateFPS = true;
            snapshot.MatUpdateFPS = settings.RequestedMatUpdateFPS;
        }

        private static void CaptureVideoCaptureDefaults(
            VideoCaptureSourceInspectorSettings settings,
            CapabilitySnapshot snapshot)
        {
            if (settings == null || snapshot == null)
            {
                return;
            }

            snapshot.HasVideoPath = true;
            snapshot.VideoPath = settings.RequestedVideoFilePath ?? string.Empty;
        }

        private static void CaptureUnityVideoPlayerDefaults(
            UnityVideoPlayerSourceInspectorSettings settings,
            CapabilitySnapshot snapshot)
        {
            if (settings == null || snapshot == null)
            {
                return;
            }

            snapshot.HasVideoPath = true;
            snapshot.VideoPath = settings.RequestedVideoFilePath ?? string.Empty;
        }

#if !OPENCV_DONT_USE_WEBCAMTEXTURE_API
        private static void CaptureWebCamTextureDefaults(
            WebCamTextureSourceInspectorSettings settings,
            CapabilitySnapshot snapshot)
        {
            if (settings == null || snapshot == null)
            {
                return;
            }

            snapshot.HasDeviceName = true;
            snapshot.DeviceName = settings.RequestedDeviceName ?? string.Empty;
            snapshot.HasResolution = true;
            snapshot.ResolutionWidth = settings.RequestedWidth;
            snapshot.ResolutionHeight = settings.RequestedHeight;
            snapshot.ResolutionFps = settings.RequestedFPS;
        }
#endif

        private static void CaptureAsyncGpuDefaults(
            AsyncGPUReadbackSourceInspectorSettings settings,
            CapabilitySnapshot snapshot)
        {
            if (settings == null || snapshot == null)
            {
                return;
            }

            snapshot.HasSourceTexture = true;
            snapshot.SourceTexture = settings.SourceTexture;
            snapshot.HasMatUpdateFPS = true;
            snapshot.MatUpdateFPS = settings.RequestedMatUpdateFPS;
        }

        private static CapabilitySnapshot CaptureFromHelper(SourceToMatHelperBase helper)
        {
            CapabilitySnapshot snapshot = new CapabilitySnapshot();
            if (helper == null)
            {
                return snapshot;
            }

            if (helper is IImageFileToMatHelperControls imageHelper)
            {
                snapshot.HasImagePath = true;
                snapshot.ImagePath = imageHelper.RequestedImageFilePath ?? string.Empty;
            }

            if (helper is IVideoFileToMatHelperControls videoHelper)
            {
                snapshot.HasVideoPath = true;
                snapshot.VideoPath = videoHelper.RequestedVideoFilePath ?? string.Empty;
            }

            if (helper is ICameraToMatHelperControls cameraHelper)
            {
                snapshot.HasDeviceName = true;
                snapshot.DeviceName = cameraHelper.RequestedDeviceName ?? string.Empty;
                snapshot.HasResolution = true;
                snapshot.ResolutionWidth = cameraHelper.RequestedWidth;
                snapshot.ResolutionHeight = cameraHelper.RequestedHeight;
                snapshot.ResolutionFps = cameraHelper.RequestedFPS;
            }

            if (helper is IUnityTextureToMatHelperControls textureHelper)
            {
                snapshot.HasSourceTexture = true;
                snapshot.SourceTexture = textureHelper.SourceTexture;
            }

            if (helper is IMatUpdateFPSToMatHelperControls matUpdateFpsHelper)
            {
                snapshot.HasMatUpdateFPS = true;
                snapshot.MatUpdateFPS = matUpdateFpsHelper.RequestedMatUpdateFPS;
            }

            return snapshot;
        }

        private CapabilitySnapshot GetSnapshotForTarget(SourceToMatControlTarget target)
        {
            if (target == null || !target.IsValid || !_isCaptured)
            {
                return null;
            }

            if (target.IsMulti)
            {
                if (!_multiSnapshots.TryGetValue(target.RequestedHelperKind, out CapabilitySnapshot snapshot))
                {
                    return null;
                }

                return snapshot;
            }

            return _singleSnapshot;
        }
    }
}
