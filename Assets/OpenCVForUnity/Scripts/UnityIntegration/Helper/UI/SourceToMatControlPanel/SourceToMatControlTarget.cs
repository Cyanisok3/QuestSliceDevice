using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using OpenCVForUnity.Extensions.SourceToMat;
using OpenCVForUnity.UnityIntegration.Helper.SourceToMat;
using UnityEngine;
using UnityEngine.Events;

namespace OpenCVForUnity.UnityIntegration.Helper.UI
{
    /// <summary>
    /// Thin facade that resolves either a <see cref="MultiSourceToMatHelper"/> or a
    /// <see cref="SourceToMatHelperBase"/> and forwards transport, transform, and read-only
    /// <see cref="MatSource"/> access through the helper public API.
    /// </summary>
    /// <remarks>
    /// Prefer assigning a <see cref="MultiSourceToMatHelper"/> when both components exist on the same
    /// GameObject. Capability get/set for the control panel goes through helper control contracts
    /// (<see cref="IImageFileToMatHelperControls"/>, <see cref="IVideoFileToMatHelperControls"/>,
    /// <see cref="ICameraToMatHelperControls"/>, <see cref="ICameraFacingToMatHelperControls"/>,
    /// <see cref="IUnityTextureToMatHelperControls"/>, <see cref="IMatUpdateFPSToMatHelperControls"/>),
    /// not by writing <see cref="MatSource"/> directly.
    /// <para>
    /// <b>Controls contracts:</b> <c>*ToMatHelperControls</c> interfaces are minimal mutation APIs for UI
    /// (path, loop, seek, device requests, and so on). Read-only values and diagnostics are not duplicated there;
    /// use concrete helper properties or <see cref="MatSource"/> capability interfaces instead.
    /// </para>
    /// <para>
    /// <b>Control panel defaults:</b> <see cref="SourceToMatControlPanel"/> snapshots inspector defaults through
    /// <see cref="SourceToMatControlPanelDefaults"/>. Use <see cref="GetCaptureIdentity"/> to detect when the
    /// resolved multi helper or single helper instance changes and defaults should be re-captured.
    /// </para>
    /// </remarks>
    public sealed class SourceToMatControlTarget
    {
        // Private Fields
        private readonly MultiSourceToMatHelper _multi;
        private readonly SourceToMatHelperBase _helper;

        // Constructors
        private SourceToMatControlTarget(MultiSourceToMatHelper multi)
        {
            _multi = multi;
            _helper = null;
        }

        private SourceToMatControlTarget(SourceToMatHelperBase helper)
        {
            _multi = null;
            _helper = helper;
        }

        // Public Properties
        /// <summary>
        /// Gets whether the resolved Unity target is still valid.
        /// </summary>
        public bool IsValid => _multi != null || _helper != null;

        /// <summary>
        /// Gets whether the resolved target is a <see cref="MultiSourceToMatHelper"/>.
        /// </summary>
        public bool IsMulti => _multi != null;

        /// <summary>
        /// Gets the resolved <see cref="MultiSourceToMatHelper"/>, or <see langword="null"/> when a single helper is used.
        /// </summary>
        public MultiSourceToMatHelper Multi => _multi;

        /// <summary>
        /// Gets the active <see cref="SourceToMatHelperBase"/>.
        /// When targeting a multi helper, returns <see cref="MultiSourceToMatHelper.ActiveHelper"/>.
        /// </summary>
        public SourceToMatHelperBase Helper
        {
            get
            {
                if (_multi != null)
                {
                    return _multi.ActiveHelper;
                }

                return _helper;
            }
        }

        /// <summary>
        /// Gets the wrapped <see cref="IMatSource"/> for read-only source access.
        /// Do not write source-specific request properties through this reference;
        /// use the helper control contracts instead.
        /// </summary>
        public IMatSource MatSource
        {
            get
            {
                if (_multi != null)
                {
                    return _multi.MatSource;
                }

                if (_helper != null)
                {
                    return _helper.MatSource;
                }

                return null;
            }
        }

        /// <summary>
        /// Gets whether the wrapped source has completed initialization.
        /// </summary>
        public bool IsInitialized
        {
            get
            {
                if (_multi != null)
                {
                    return _multi.IsInitialized;
                }

                if (_helper != null)
                {
                    return _helper.IsInitialized;
                }

                return false;
            }
        }

        /// <summary>
        /// Gets whether playback is active.
        /// </summary>
        public bool IsPlaying
        {
            get
            {
                if (_multi != null)
                {
                    return _multi.IsPlaying;
                }

                if (_helper != null)
                {
                    return _helper.IsPlaying;
                }

                return false;
            }
        }

        /// <summary>
        /// Gets whether playback is paused.
        /// </summary>
        public bool IsPaused
        {
            get
            {
                if (_multi != null)
                {
                    return _multi.IsPaused;
                }

                if (_helper != null)
                {
                    return _helper.IsPaused;
                }

                return false;
            }
        }

        /// <summary>
        /// Gets or sets whether to rotate the output image 90 degrees clockwise.
        /// </summary>
        public bool Rotate90Degree
        {
            get
            {
                if (_multi != null)
                {
                    return _multi.Rotate90Degree;
                }

                if (_helper != null)
                {
                    return _helper.Rotate90Degree;
                }

                return false;
            }
            set
            {
                if (_multi != null)
                {
                    _multi.Rotate90Degree = value;
                    return;
                }

                if (_helper != null)
                {
                    _helper.Rotate90Degree = value;
                }
            }
        }

        /// <summary>
        /// Gets or sets whether to flip the output image vertically.
        /// </summary>
        public bool FlipVertical
        {
            get
            {
                if (_multi != null)
                {
                    return _multi.FlipVertical;
                }

                if (_helper != null)
                {
                    return _helper.FlipVertical;
                }

                return false;
            }
            set
            {
                if (_multi != null)
                {
                    _multi.FlipVertical = value;
                    return;
                }

                if (_helper != null)
                {
                    _helper.FlipVertical = value;
                }
            }
        }

        /// <summary>
        /// Gets or sets whether to flip the output image horizontally.
        /// </summary>
        public bool FlipHorizontal
        {
            get
            {
                if (_multi != null)
                {
                    return _multi.FlipHorizontal;
                }

                if (_helper != null)
                {
                    return _helper.FlipHorizontal;
                }

                return false;
            }
            set
            {
                if (_multi != null)
                {
                    _multi.FlipHorizontal = value;
                    return;
                }

                if (_helper != null)
                {
                    _helper.FlipHorizontal = value;
                }
            }
        }

        /// <summary>
        /// Gets whether helper-kind control is available (<see cref="MultiSourceToMatHelper"/> only).
        /// </summary>
        public bool HasRequestedHelperKind => _multi != null;

        /// <summary>
        /// Gets or sets the requested built-in helper kind when targeting a multi helper.
        /// Has no effect when the target is a single helper.
        /// </summary>
        public MultiSourceHelperKind RequestedHelperKind
        {
            get
            {
                if (_multi != null)
                {
                    return _multi.RequestedHelperKind;
                }

                return default;
            }
            set
            {
                if (_multi != null)
                {
                    _multi.RequestedHelperKind = value;
                }
            }
        }

        /// <summary>
        /// Gets the initialization UnityEvent on the resolved target, or <see langword="null"/> when unresolved.
        /// </summary>
        public UnityEvent OnInitialized
        {
            get
            {
                if (_multi != null)
                {
                    return _multi.OnInitialized;
                }

                if (_helper != null)
                {
                    return _helper.OnInitialized;
                }

                return null;
            }
        }

        /// <summary>
        /// Gets the error UnityEvent on the resolved target, or <see langword="null"/> when unresolved.
        /// </summary>
        public SourceToMatErrorUnityEvent OnErrorOccurred
        {
            get
            {
                if (_multi != null)
                {
                    return _multi.OnErrorOccurred;
                }

                if (_helper != null)
                {
                    return _helper.OnErrorOccurred;
                }

                return null;
            }
        }

        /// <summary>
        /// Gets whether <see cref="Helper"/> already matches <see cref="RequestedHelperKind"/> (multi target),
        /// or always <see langword="true"/> for a single helper target.
        /// </summary>
        public bool IsActiveHelperMatchingRequestedKind
        {
            get
            {
                if (_multi == null)
                {
                    return _helper != null;
                }

                SourceToMatHelperBase active = Helper;
                if (active == null)
                {
                    return false;
                }

                switch (RequestedHelperKind)
                {
                    case MultiSourceHelperKind.WebCamTexture:
                        return active is WebCamTextureToMatHelper;
                    case MultiSourceHelperKind.VideoCapture:
                        return active is VideoCaptureToMatHelper;
                    case MultiSourceHelperKind.UnityVideoPlayer:
                        return active is UnityVideoPlayerToMatHelper;
                    case MultiSourceHelperKind.ImageFile:
                        return active is ImageFileToMatHelper;
                    case MultiSourceHelperKind.AsyncGPUReadback:
                        return active is AsyncGPUReadbackToMatHelper;
                    case MultiSourceHelperKind.Custom:
                        return true;
                    default:
                        return false;
                }
            }
        }

        // Public Methods
        /// <summary>
        /// Tries to resolve a control target from an optional preferred component, then from
        /// <paramref name="hostFallback"/>'s GameObject.
        /// </summary>
        /// <param name="preferredTarget">
        /// Preferred multi helper, concrete helper, or any component on the same GameObject as the helper.
        /// </param>
        /// <param name="hostFallback">
        /// Fallback host (typically the control panel). When preferred is unset, resolution uses this GameObject.
        /// </param>
        /// <param name="target">The resolved facade when successful.</param>
        /// <returns><see langword="true"/> when a multi or helper target was resolved.</returns>
        public static bool TryResolve(Component preferredTarget, Component hostFallback, out SourceToMatControlTarget target)
        {
            target = null;

            if (preferredTarget != null && TryResolveFromComponent(preferredTarget, out target))
            {
                return true;
            }

            if (hostFallback != null && TryResolveFromGameObject(hostFallback.gameObject, out target))
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Resolves a control target from an optional preferred component, then from
        /// <paramref name="hostFallback"/>'s GameObject.
        /// </summary>
        /// <param name="preferredTarget">Preferred multi helper, concrete helper, or sibling component.</param>
        /// <param name="hostFallback">Fallback host used when preferred is unset or unresolved.</param>
        /// <returns>The resolved facade, or <see langword="null"/> when none was found.</returns>
        public static SourceToMatControlTarget Resolve(Component preferredTarget, Component hostFallback)
        {
            TryResolve(preferredTarget, hostFallback, out SourceToMatControlTarget target);
            return target;
        }

        /// <summary>
        /// Gets a stable object identity used to detect when capability default snapshots should be re-captured.
        /// </summary>
        /// <remarks>
        /// Returns the resolved <see cref="MultiSourceToMatHelper"/> or single <see cref="SourceToMatHelperBase"/>
        /// identity, or the default value when unresolved.
        /// Unity 6.4+ uses <see cref="Object.GetEntityId"/>; earlier versions use <see cref="Object.GetInstanceID"/>.
        /// </remarks>
#if UNITY_6000_5_OR_NEWER
        public EntityId GetCaptureIdentity()
        {
            if (_multi != null)
            {
                return _multi.GetEntityId();
            }

            if (_helper != null)
            {
                return _helper.GetEntityId();
            }

            return default;
        }
#else
        public int GetCaptureIdentity()
        {
            if (_multi != null)
            {
                return _multi.GetInstanceID();
            }

            if (_helper != null)
            {
                return _helper.GetInstanceID();
            }

            return 0;
        }
#endif

        /// <summary>
        /// Pulls per-kind inspector settings from the active child helper into
        /// <see cref="MultiSourceToMatHelper.PerKindSettings"/> when the resolved target is a multi helper.
        /// No-op for a single-helper target.
        /// </summary>
        /// <remarks>
        /// Runtime UI (for example <see cref="SourceToMatControlPanel"/>) should call this after mutating
        /// per-kind <c>Requested*</c> values on the active helper so a subsequent
        /// <see cref="MultiSourceToMatHelper.InitializeAsync"/> Push does not overwrite panel changes with a stale cache.
        /// </remarks>
        public void PullPerKindSettingsFromActiveHelper()
        {
            if (_multi != null)
            {
                _multi.PullPerKindSettingsFromActiveHelper();
            }
        }

        /// <summary>
        /// Returns whether <paramref name="kind"/> should appear in the helper-kind dropdown.
        /// <see cref="MultiSourceHelperKind.Custom"/> is omitted when
        /// <see cref="MultiSourceToMatHelper.CustomHelperComponent"/> is unset.
        /// </summary>
        /// <param name="kind">The helper kind to evaluate.</param>
        public bool ShouldShowHelperKindInDropdown(MultiSourceHelperKind kind)
        {
            if (_multi == null)
            {
                return false;
            }

            if (kind == MultiSourceHelperKind.Custom)
            {
                return _multi.CustomHelperComponent != null;
            }

            return true;
        }

        /// <summary>
        /// Returns whether the per-kind cache for <paramref name="kind"/> has the minimum settings
        /// required to initialize that helper kind.
        /// </summary>
        /// <param name="kind">The helper kind to evaluate.</param>
        public bool IsHelperKindConfigured(MultiSourceHelperKind kind)
        {
            if (_multi == null)
            {
                return false;
            }

            MultiSourcePerKindSettings perKind = _multi.PerKindSettings;

            switch (kind)
            {
                case MultiSourceHelperKind.WebCamTexture:
                    return true;

                case MultiSourceHelperKind.VideoCapture:
                    return !string.IsNullOrEmpty(perKind.VideoCapture.RequestedVideoFilePath);

                case MultiSourceHelperKind.UnityVideoPlayer:
                    return !string.IsNullOrEmpty(perKind.UnityVideoPlayer.RequestedVideoFilePath);

                case MultiSourceHelperKind.ImageFile:
                    return !string.IsNullOrEmpty(perKind.ImageFile.RequestedImageFilePath);

                case MultiSourceHelperKind.AsyncGPUReadback:
                    return perKind.AsyncGPUReadback.SourceTexture != null;

                case MultiSourceHelperKind.Custom:
                    return _multi.CustomHelperComponent != null;

                default:
                    return false;
            }
        }

        /// <summary>
        /// Initializes the resolved helper or multi helper without awaiting completion.
        /// </summary>
        public void Initialize()
        {
            if (_multi != null)
            {
                _multi.Initialize();
                return;
            }

            if (_helper != null)
            {
                _helper.Initialize();
            }
        }

        /// <summary>
        /// Initializes the resolved helper or multi helper and returns a <see cref="Task"/> that completes
        /// when initialization finishes.
        /// </summary>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        public Task InitializeAsync(CancellationToken cancellationToken = default)
        {
            if (_multi != null)
            {
                return _multi.InitializeAsync(cancellationToken);
            }

            if (_helper != null)
            {
                return _helper.InitializeAsync(cancellationToken);
            }

            return Task.CompletedTask;
        }

        /// <summary>
        /// Starts or resumes playback without awaiting completion.
        /// </summary>
        public void Play()
        {
            if (_multi != null)
            {
                _multi.Play();
                return;
            }

            if (_helper != null)
            {
                _helper.Play();
            }
        }

        /// <summary>
        /// Starts or resumes playback and returns a <see cref="Task"/> that completes when the operation finishes.
        /// </summary>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        public Task PlayAsync(CancellationToken cancellationToken = default)
        {
            if (_multi != null)
            {
                return _multi.PlayAsync(cancellationToken);
            }

            if (_helper != null)
            {
                return _helper.PlayAsync(cancellationToken);
            }

            return Task.CompletedTask;
        }

        /// <summary>
        /// Pauses playback without awaiting completion.
        /// </summary>
        public void Pause()
        {
            if (_multi != null)
            {
                _multi.Pause();
                return;
            }

            if (_helper != null)
            {
                _helper.Pause();
            }
        }

        /// <summary>
        /// Pauses playback and returns a <see cref="Task"/> that completes when the operation finishes.
        /// </summary>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        public Task PauseAsync(CancellationToken cancellationToken = default)
        {
            if (_multi != null)
            {
                return _multi.PauseAsync(cancellationToken);
            }

            if (_helper != null)
            {
                return _helper.PauseAsync(cancellationToken);
            }

            return Task.CompletedTask;
        }

        /// <summary>
        /// Stops playback without awaiting completion.
        /// </summary>
        public void Stop()
        {
            if (_multi != null)
            {
                _multi.Stop();
                return;
            }

            if (_helper != null)
            {
                _helper.Stop();
            }
        }

        /// <summary>
        /// Stops playback and returns a <see cref="Task"/> that completes when the operation finishes.
        /// </summary>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        public Task StopAsync(CancellationToken cancellationToken = default)
        {
            if (_multi != null)
            {
                return _multi.StopAsync(cancellationToken);
            }

            if (_helper != null)
            {
                return _helper.StopAsync(cancellationToken);
            }

            return Task.CompletedTask;
        }

        /// <summary>
        /// Releases the resolved helper or multi helper without awaiting completion.
        /// </summary>
        public void Release()
        {
            if (_multi != null)
            {
                _multi.Release();
                return;
            }

            if (_helper != null)
            {
                _helper.Release();
            }
        }

        /// <summary>
        /// Releases the resolved helper or multi helper and returns a <see cref="Task"/> that completes
        /// when the operation finishes.
        /// </summary>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        public Task ReleaseAsync(CancellationToken cancellationToken = default)
        {
            if (_multi != null)
            {
                return _multi.ReleaseAsync(cancellationToken);
            }

            if (_helper != null)
            {
                return _helper.ReleaseAsync(cancellationToken);
            }

            return Task.CompletedTask;
        }

        /// <summary>
        /// Gets whether the active helper exposes image-file controls.
        /// </summary>
        public bool HasImageFileCapability => Helper is IImageFileToMatHelperControls;

        /// <summary>
        /// Gets whether the active helper exposes video-file controls.
        /// </summary>
        public bool HasVideoFileCapability => Helper is IVideoFileToMatHelperControls;

        /// <summary>
        /// Gets whether the active helper exposes camera device/resolution controls.
        /// </summary>
        public bool HasCameraCapability => Helper is ICameraToMatHelperControls;

        /// <summary>
        /// Gets whether the active helper exposes camera facing controls.
        /// </summary>
        public bool HasCameraFacingCapability => Helper is ICameraFacingToMatHelperControls;

        /// <summary>
        /// Gets whether the active helper exposes Unity texture source controls.
        /// </summary>
        public bool HasTextureCapability => Helper is IUnityTextureToMatHelperControls;

        /// <summary>
        /// Gets whether the active helper exposes mat-update FPS controls.
        /// </summary>
        public bool HasMatUpdateFPSCapability => Helper is IMatUpdateFPSToMatHelperControls;

        /// <summary>
        /// Tries to read <see cref="IImageFileToMatHelperControls.RequestedImageFilePath"/> from the active helper.
        /// </summary>
        public bool TryGetRequestedImageFilePath(out string path)
        {
            if (Helper is IImageFileToMatHelperControls imageHelper)
            {
                path = imageHelper.RequestedImageFilePath;
                return true;
            }

            path = null;
            return false;
        }

        /// <summary>
        /// Tries to set <see cref="IImageFileToMatHelperControls.RequestedImageFilePath"/> on the active helper.
        /// </summary>
        public bool TrySetRequestedImageFilePath(string path)
        {
            if (Helper is IImageFileToMatHelperControls imageHelper)
            {
                imageHelper.RequestedImageFilePath = path ?? string.Empty;
                return true;
            }

            return false;
        }

        /// <summary>
        /// Tries to read <see cref="IImageFileToMatHelperControls.Repeat"/> from the active helper.
        /// </summary>
        public bool TryGetRepeat(out bool repeat)
        {
            if (Helper is IImageFileToMatHelperControls imageHelper)
            {
                repeat = imageHelper.Repeat;
                return true;
            }

            repeat = false;
            return false;
        }

        /// <summary>
        /// Tries to set <see cref="IImageFileToMatHelperControls.Repeat"/> on the active helper.
        /// </summary>
        public bool TrySetRepeat(bool repeat)
        {
            if (Helper is IImageFileToMatHelperControls imageHelper)
            {
                imageHelper.Repeat = repeat;
                return true;
            }

            return false;
        }

        /// <summary>
        /// Tries to read the requested video file path from the active video helper.
        /// </summary>
        public bool TryGetRequestedVideoFilePath(out string path)
        {
            if (Helper is IVideoFileToMatHelperControls videoHelper)
            {
                path = videoHelper.RequestedVideoFilePath;
                return true;
            }

            path = null;
            return false;
        }

        /// <summary>
        /// Tries to set the requested video file path on the active video helper.
        /// </summary>
        public bool TrySetRequestedVideoFilePath(string path)
        {
            if (Helper is IVideoFileToMatHelperControls videoHelper)
            {
                videoHelper.RequestedVideoFilePath = path ?? string.Empty;
                return true;
            }

            return false;
        }

        /// <summary>
        /// Tries to read Loop from the active video helper.
        /// </summary>
        public bool TryGetLoop(out bool loop)
        {
            if (Helper is IVideoFileToMatHelperControls videoHelper)
            {
                loop = videoHelper.Loop;
                return true;
            }

            loop = false;
            return false;
        }

        /// <summary>
        /// Tries to set Loop on the active video helper.
        /// </summary>
        public bool TrySetLoop(bool loop)
        {
            if (Helper is IVideoFileToMatHelperControls videoHelper)
            {
                videoHelper.Loop = loop;
                return true;
            }

            return false;
        }

        /// <summary>
        /// Tries to read camera request properties from the active camera helper.
        /// </summary>
        public bool TryGetCameraRequest(
            out string deviceName,
            out int width,
            out int height,
            out float fps)
        {
            if (Helper is ICameraToMatHelperControls cameraHelper)
            {
                deviceName = cameraHelper.RequestedDeviceName;
                width = cameraHelper.RequestedWidth;
                height = cameraHelper.RequestedHeight;
                fps = cameraHelper.RequestedFPS;
                return true;
            }

            deviceName = null;
            width = 0;
            height = 0;
            fps = 0f;
            return false;
        }

        /// <summary>
        /// Tries to set <see cref="ICameraToMatHelperControls.RequestedDeviceName"/> on the active helper.
        /// </summary>
        public bool TrySetRequestedDeviceName(string deviceName)
        {
            if (Helper is ICameraToMatHelperControls cameraHelper)
            {
                cameraHelper.RequestedDeviceName = deviceName ?? string.Empty;
                return true;
            }

            return false;
        }

        /// <summary>
        /// Tries to set requested width, height, and optional FPS on the active camera helper.
        /// </summary>
        /// <param name="width">Requested width in pixels.</param>
        /// <param name="height">Requested height in pixels.</param>
        /// <param name="fps">
        /// Requested FPS. When less than or equal to zero, the current
        /// <see cref="ICameraToMatHelperControls.RequestedFPS"/> is left unchanged.
        /// </param>
        public bool TrySetRequestedCameraResolution(int width, int height, float fps)
        {
            if (Helper is ICameraToMatHelperControls cameraHelper)
            {
                cameraHelper.RequestedWidth = width;
                cameraHelper.RequestedHeight = height;
                if (fps > 0f)
                {
                    cameraHelper.RequestedFPS = fps;
                }

                return true;
            }

            return false;
        }

        /// <summary>
        /// Tries to read <see cref="ICameraFacingToMatHelperControls.RequestedIsFrontFacing"/> from the active helper.
        /// </summary>
        public bool TryGetRequestedIsFrontFacing(out bool isFrontFacing)
        {
            if (Helper is ICameraFacingToMatHelperControls facingHelper)
            {
                isFrontFacing = facingHelper.RequestedIsFrontFacing;
                return true;
            }

            isFrontFacing = false;
            return false;
        }

        /// <summary>
        /// Tries to set <see cref="ICameraFacingToMatHelperControls.RequestedIsFrontFacing"/> on the active helper.
        /// </summary>
        public bool TrySetRequestedIsFrontFacing(bool isFrontFacing)
        {
            if (Helper is ICameraFacingToMatHelperControls facingHelper)
            {
                facingHelper.RequestedIsFrontFacing = isFrontFacing;
                return true;
            }

            return false;
        }

        /// <summary>
        /// Gets engine-agnostic supported camera devices from the active camera helper.
        /// </summary>
        public IReadOnlyList<CameraDeviceInfo> GetSupportedDevices()
        {
            if (Helper is ICameraToMatHelperControls cameraHelper)
            {
                return cameraHelper.SupportedDevices;
            }

            return Array.Empty<CameraDeviceInfo>();
        }

        /// <summary>
        /// Gets Unity WebCam devices (facing/kind) from the active camera helper.
        /// </summary>
        public IReadOnlyList<UnityCameraDeviceInfo> GetSupportedUnityDevices()
        {
            if (Helper is IUnityCameraToMatHelperControls unityCameraHelper)
            {
                return unityCameraHelper.SupportedUnityDevices;
            }

            return Array.Empty<UnityCameraDeviceInfo>();
        }

        /// <summary>
        /// Gets supported resolutions for the device implied by the current request.
        /// </summary>
        public IReadOnlyList<CameraResolution> GetSupportedResolutions()
        {
            if (Helper is ICameraToMatHelperControls cameraHelper)
            {
                return cameraHelper.SupportedResolutions;
            }

            return Array.Empty<CameraResolution>();
        }

        /// <summary>
        /// Tries to read <see cref="IUnityTextureToMatHelperControls.SourceTexture"/> from the active helper.
        /// </summary>
        public bool TryGetSourceTexture(out Texture texture)
        {
            if (Helper is IUnityTextureToMatHelperControls textureHelper)
            {
                texture = textureHelper.SourceTexture;
                return true;
            }

            texture = null;
            return false;
        }

        /// <summary>
        /// Tries to set <see cref="IUnityTextureToMatHelperControls.SourceTexture"/> on the active helper.
        /// </summary>
        public bool TrySetSourceTexture(Texture texture)
        {
            if (Helper is IUnityTextureToMatHelperControls textureHelper)
            {
                textureHelper.SourceTexture = texture;
                return true;
            }

            return false;
        }

        /// <summary>
        /// Tries to read requested mat-update FPS from the active helper.
        /// </summary>
        public bool TryGetRequestedMatUpdateFPS(out float fps)
        {
            if (Helper is IMatUpdateFPSToMatHelperControls matUpdateFPSHelper)
            {
                fps = matUpdateFPSHelper.RequestedMatUpdateFPS;
                return true;
            }

            fps = 0f;
            return false;
        }

        /// <summary>
        /// Tries to set requested mat-update FPS on the active helper.
        /// </summary>
        public bool TrySetRequestedMatUpdateFPS(float fps)
        {
            if (Helper is IMatUpdateFPSToMatHelperControls matUpdateFPSHelper)
            {
                matUpdateFPSHelper.RequestedMatUpdateFPS = fps;
                return true;
            }

            return false;
        }

        /// <summary>
        /// Tries to read <see cref="IVideoFileToMatHelperControls.FramePosRatio"/> from the active video helper.
        /// </summary>
        public bool TryGetFramePosRatio(out float ratio)
        {
            if (Helper is IVideoFileToMatHelperControls videoHelper)
            {
                ratio = videoHelper.FramePosRatio;
                return true;
            }

            ratio = 0f;
            return false;
        }

        /// <summary>
        /// Tries to set <see cref="IVideoFileToMatHelperControls.FramePosRatio"/> on the active video helper.
        /// </summary>
        public bool TrySetFramePosRatio(float ratio)
        {
            if (Helper is IVideoFileToMatHelperControls videoHelper)
            {
                videoHelper.FramePosRatio = Mathf.Clamp01(ratio);
                return true;
            }

            return false;
        }

        // Private Methods
        private static bool TryResolveFromComponent(Component component, out SourceToMatControlTarget target)
        {
            target = null;
            if (component == null)
            {
                return false;
            }

            if (component is MultiSourceToMatHelper multi)
            {
                target = new SourceToMatControlTarget(multi);
                return true;
            }

            if (component is SourceToMatHelperBase helper)
            {
                target = new SourceToMatControlTarget(helper);
                return true;
            }

            return TryResolveFromGameObject(component.gameObject, out target);
        }

        private static bool TryResolveFromGameObject(GameObject gameObject, out SourceToMatControlTarget target)
        {
            target = null;
            if (gameObject == null)
            {
                return false;
            }

            MultiSourceToMatHelper multi = gameObject.GetComponent<MultiSourceToMatHelper>();
            if (multi != null)
            {
                target = new SourceToMatControlTarget(multi);
                return true;
            }

            SourceToMatHelperBase helper = gameObject.GetComponent<SourceToMatHelperBase>();
            if (helper != null)
            {
                target = new SourceToMatControlTarget(helper);
                return true;
            }

            return false;
        }
    }
}
