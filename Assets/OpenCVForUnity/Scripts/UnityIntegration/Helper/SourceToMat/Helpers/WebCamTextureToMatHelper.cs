#if !OPENCV_DONT_USE_WEBCAMTEXTURE_API

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using OpenCVForUnity.Extensions.SourceToMat;
using OpenCVForUnity.Extensions.SourceToMat.Grabbers;
using OpenCVForUnity.UnityIntegration.Helper.SourceToMat.Grabbers;
using OpenCVForUnity.UnityIntegration.Helper.SourceToMat.Options;
using OpenCVForUnity.UnityIntegration.Helper.SourceToMat.Orientation;
using UnityEngine;
using UnityEngine.Rendering;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat
{
    /// <summary>
    /// Unity helper that reads WebCam frames via <c>WebCamTexture</c> and exposes them through
    /// <see cref="WebCamTextureMatSource"/> implementing <see cref="IUnityCameraMatSource"/>.
    /// Primary Unity entry for webcam capture; use <see cref="SourceToMatHelperBase.MatSource"/> for advanced access; use <see cref="MultiSourceToMatHelper"/> to switch helper kinds.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Source naming:</b> Unity object references use <c>Source*</c>; device/size request strings and values use <c>Requested*</c>.
    /// </para>
    /// Sync and AsyncGPUReadback capture share this single helper. Choose the path with
    /// <see cref="RequestedUseAsyncGPUReadback"/>; <see cref="EffectiveUseAsyncGPUReadback"/> is the value used when
    /// building the grabber.
    /// On WebGPU (<c>UNITY_6000_0_OR_NEWER</c> and <see cref="GraphicsDeviceType.WebGPU"/>), synchronous
    /// pixel readback is unavailable, so <see cref="EffectiveUseAsyncGPUReadback"/> is forced to
    /// <see langword="true"/> and the AsyncGPUReadback grabber is always selected.
    /// Initialization completes in <see cref="MatSourceState.Ready"/>; call <see cref="SourceToMatHelperBase.Play"/> or
    /// <see cref="SourceToMatHelperBase.PlayAsync"/> to start delivering frames.
    /// <see cref="SourceToMatHelperBase.OnInitialized"/> is raised once the initialization cycle finishes and the
    /// playback state (<see cref="MatSourceState.Ready"/>, <see cref="MatSourceState.Playing"/>, or <see cref="MatSourceState.Paused"/>) is established.
    /// During Play mode, inspector changes are applied as follows:
    /// <list type="bullet">
    /// <item><description>
    /// <see cref="RequestedDeviceName"/>, <see cref="RequestedWidth"/>, <see cref="RequestedHeight"/>,
    /// <see cref="RequestedFPS"/>, <see cref="RequestedIsFrontFacing"/>, and
    /// <see cref="RequestedUseAsyncGPUReadback"/> (when the effective grabber path changes): release and re-initialize
    /// the wrapped source. When already <see cref="MatSourceState.Playing"/> or <see cref="MatSourceState.Paused"/>, that state is restored before
    /// <see cref="SourceToMatHelperBase.OnInitialized"/> is raised.
    /// Device kind is an init-time hint on <see cref="WebCamTextureOpenOptions.Kind"/> only (not an Inspector field).
    /// </description></item>
    /// <item><description>
    /// <see cref="SourceToMatHelperBase.Rotate90Degree"/>, <see cref="SourceToMatHelperBase.OutputColorFormat"/>:
    /// sync to the wrapped source, which re-establishes the output layout and raises
    /// <see cref="SourceToMatHelperBase.OnFrameMatLayoutChanged"/>.
    /// </description></item>
    /// <item><description>
    /// <see cref="SourceToMatHelperBase.FlipVertical"/>, <see cref="SourceToMatHelperBase.FlipHorizontal"/>,
    /// <see cref="SourceToMatHelperBase.InitTimeoutMs"/>: applied in place without re-initialization.
    /// </description></item>
    /// <item><description>
    /// <see cref="SourceToMatHelperBase.DerivedFrameSettings"/>: synchronized by <see cref="SourceToMatHelperBase"/>;
    /// layout-affecting settings fields may raise <see cref="SourceToMatHelperBase.OnDerivedFrameLayoutChanged"/>.
    /// </description></item>
    /// </list>
    /// </remarks>
    public class WebCamTextureToMatHelper : SourceToMatHelperBase,
        ICameraToMatHelperControls,
        ICameraFacingToMatHelperControls,
        IUnityCameraToMatHelperControls
    {
        // Private Fields
        private WebCamTextureMatSource _webCamTextureMatSource;
        private WebCamFrameOrientationCorrector _orientationCorrector;

        private string _appliedDeviceName;
        private int _appliedWidth;
        private int _appliedHeight;
        private float _appliedFPS;
        private bool _appliedIsFrontFacing;
        private bool _appliedEffectiveUseAsyncGPUReadback;
        private bool _wiredUseAsyncGPUReadback;

        private ScreenOrientation _lastScreenOrientation;
        private bool _hasLoggedWebGpuAsyncGPUReadbackForce;

        [Header("Source")]

        [SerializeField]
        [Tooltip("Source-specific inspector settings for the WebCam texture grabber.")]
        private WebCamTextureSourceInspectorSettings _sourceSettings = new WebCamTextureSourceInspectorSettings();

        /// <summary>
        /// Gets the source inspector settings stored on this helper.
        /// </summary>
        internal WebCamTextureSourceInspectorSettings GetSourceInspectorSettings()
        {
            EnsureSourceSettings();
            return _sourceSettings;
        }

        // Public Properties
        /// <summary>
        /// Gets or sets the requested camera device name or index string.
        /// </summary>
        public string RequestedDeviceName
        {
            get
            {
                EnsureSourceSettings();
                return _sourceSettings.RequestedDeviceName;
            }
            set
            {
                EnsureSourceSettings();
                if (_sourceSettings.RequestedDeviceName != value)
                {
                    _sourceSettings.RequestedDeviceName = value;
                    RequestApplyChanges();
                }
            }
        }

        /// <summary>
        /// Gets or sets the requested camera frame width in pixels.
        /// </summary>
        public int RequestedWidth
        {
            get
            {
                EnsureSourceSettings();
                return _sourceSettings.RequestedWidth;
            }
            set
            {
                EnsureSourceSettings();
                int clampedValue = (int)Mathf.Clamp(value, 0f, float.MaxValue);
                if (_sourceSettings.RequestedWidth != clampedValue)
                {
                    _sourceSettings.RequestedWidth = clampedValue;
                    RequestApplyChanges();
                }
            }
        }

        /// <summary>
        /// Gets or sets the requested camera frame height in pixels.
        /// </summary>
        public int RequestedHeight
        {
            get
            {
                EnsureSourceSettings();
                return _sourceSettings.RequestedHeight;
            }
            set
            {
                EnsureSourceSettings();
                int clampedValue = (int)Mathf.Clamp(value, 0f, float.MaxValue);
                if (_sourceSettings.RequestedHeight != clampedValue)
                {
                    _sourceSettings.RequestedHeight = clampedValue;
                    RequestApplyChanges();
                }
            }
        }

        /// <summary>
        /// Gets or sets the requested camera frame rate in frames per second.
        /// </summary>
        public float RequestedFPS
        {
            get
            {
                EnsureSourceSettings();
                return _sourceSettings.RequestedFPS;
            }
            set
            {
                EnsureSourceSettings();
                float clampedValue = Mathf.Clamp(value, -1f, float.MaxValue);
                if (!Mathf.Approximately(_sourceSettings.RequestedFPS, clampedValue))
                {
                    _sourceSettings.RequestedFPS = clampedValue;
                    RequestApplyChanges();
                }
            }
        }

        /// <summary>
        /// Gets or sets whether the front-facing camera is requested.
        /// </summary>
        public bool RequestedIsFrontFacing
        {
            get
            {
                EnsureSourceSettings();
                return _sourceSettings.RequestedIsFrontFacing;
            }
            set
            {
                EnsureSourceSettings();
                if (_sourceSettings.RequestedIsFrontFacing != value)
                {
                    _sourceSettings.RequestedIsFrontFacing = value;
                    RequestApplyChanges();
                }
            }
        }

        /// <summary>
        /// Gets or sets whether AsyncGPU readback is requested for WebCam capture.
        /// </summary>
        /// <remarks>
        /// When <see cref="RequiresAsyncGPUReadback"/> is <see langword="true"/>, setting this to
        /// <see langword="false"/> is ignored and <see cref="EffectiveUseAsyncGPUReadback"/> remains
        /// <see langword="true"/>.
        /// </remarks>
        public bool RequestedUseAsyncGPUReadback
        {
            get
            {
                EnsureSourceSettings();
                return _sourceSettings.RequestedUseAsyncGPUReadback;
            }
            set
            {
                if (RequiresAsyncGPUReadback && !value)
                {
                    return;
                }

                EnsureSourceSettings();
                if (_sourceSettings.RequestedUseAsyncGPUReadback != value)
                {
                    _sourceSettings.RequestedUseAsyncGPUReadback = value;
                    RequestApplyChanges();
                }
            }
        }

        /// <summary>
        /// Gets whether this environment requires AsyncGPU readback (WebGPU).
        /// </summary>
        public static bool RequiresAsyncGPUReadback
        {
            get
            {
#if UNITY_6000_0_OR_NEWER
                return SystemInfo.graphicsDeviceType == GraphicsDeviceType.WebGPU;
#else
                return false;
#endif
            }
        }

        /// <summary>
        /// Gets whether the AsyncGPU grabber is selected for the next (or current) wiring.
        /// </summary>
        public bool EffectiveUseAsyncGPUReadback => RequestedUseAsyncGPUReadback || RequiresAsyncGPUReadback;

        /// <summary>
        /// Gets the effective device name after initialization.
        /// Returns an empty string when the source is not wired.
        /// </summary>
        public string DeviceName =>
            _webCamTextureMatSource != null ? _webCamTextureMatSource.DeviceName : string.Empty;

        /// <summary>
        /// Gets the effective frame rate reported by the wrapped source.
        /// Returns <c>-1</c> when the source is not wired.
        /// </summary>
        public float FPS =>
            _webCamTextureMatSource != null ? _webCamTextureMatSource.FPS : -1f;

        /// <summary>
        /// Gets a value indicating whether the front-facing camera is active.
        /// Returns <see langword="false"/> when the source is not wired.
        /// </summary>
        public bool IsFrontFacing =>
            _webCamTextureMatSource != null && _webCamTextureMatSource.IsFrontFacing;

        /// <summary>
        /// Gets the camera-to-world matrix from the wrapped <see cref="IUnityCameraPoseProvider"/>.
        /// Returns <see cref="Matrix4x4.identity"/> when the source is not wired.
        /// </summary>
        public Matrix4x4 CameraToWorldMatrix =>
            _webCamTextureMatSource != null
                ? _webCamTextureMatSource.CameraToWorldMatrix
                : Matrix4x4.identity;

        /// <summary>
        /// Gets the projection matrix from the wrapped <see cref="IUnityCameraPoseProvider"/>.
        /// Returns <see cref="Matrix4x4.identity"/> when the source is not wired.
        /// </summary>
        public Matrix4x4 ProjectionMatrix =>
            _webCamTextureMatSource != null
                ? _webCamTextureMatSource.ProjectionMatrix
                : Matrix4x4.identity;

        /// <summary>
        /// Gets connected camera devices (engine-agnostic index and name).
        /// Returns an empty list when the wrapped source is not wired.
        /// </summary>
        public IReadOnlyList<CameraDeviceInfo> SupportedDevices =>
            _webCamTextureMatSource != null
                ? _webCamTextureMatSource.SupportedDevices
                : Array.Empty<CameraDeviceInfo>();

        /// <summary>
        /// Gets connected Unity WebCam devices (index, name, facing, and kind).
        /// Returns an empty list when the wrapped source is not wired.
        /// </summary>
        public IReadOnlyList<UnityCameraDeviceInfo> SupportedUnityDevices =>
            _webCamTextureMatSource != null
                ? _webCamTextureMatSource.SupportedUnityDevices
                : Array.Empty<UnityCameraDeviceInfo>();

        /// <summary>
        /// Gets supported resolutions for the device implied by <see cref="RequestedDeviceName"/>.
        /// Returns an empty list when the wrapped source is not wired.
        /// </summary>
        /// <remarks>
        /// Forwards to <see cref="WebCamTextureMatSource.SupportedResolutions"/>.
        /// See <see cref="WebCamTextureMatSource.GetSupportedResolutions(string)"/> for platform enumeration behavior.
        /// </remarks>
        public IReadOnlyList<CameraResolution> SupportedResolutions =>
            _webCamTextureMatSource != null
                ? _webCamTextureMatSource.SupportedResolutions
                : Array.Empty<CameraResolution>();

        /// <summary>
        /// Gets supported resolutions for the specified device name or index string.
        /// Returns an empty list when the wrapped source is not wired.
        /// </summary>
        /// <param name="deviceNameOrIndex">A device name or index string.</param>
        /// <remarks>
        /// Forwards to <see cref="WebCamTextureMatSource.GetSupportedResolutions(string)"/>.
        /// </remarks>
        public IReadOnlyList<CameraResolution> GetSupportedResolutions(string deviceNameOrIndex) =>
            _webCamTextureMatSource != null
                ? _webCamTextureMatSource.GetSupportedResolutions(deviceNameOrIndex)
                : Array.Empty<CameraResolution>();

        // Unity Lifecycle Methods
        protected virtual void Awake()
        {
            _lastScreenOrientation = Screen.orientation;
            EnsureMatSourceWired();
            if (_orientationCorrector != null)
            {
                _orientationCorrector.NotifyDisplayOrientationChanged((int)_lastScreenOrientation);
            }

            SyncInspectorToMatSource();
            CaptureAppliedSnapshot();
            LogWebGpuAsyncGPUReadbackForceOnce();
        }

        protected override void Update()
        {
            ScreenOrientation currentOrientation = Screen.orientation;
            if (_lastScreenOrientation != currentOrientation)
            {
                _lastScreenOrientation = currentOrientation;
                if (_orientationCorrector != null)
                {
                    _orientationCorrector.NotifyDisplayOrientationChanged((int)currentOrientation);
                }
            }

            base.Update();
        }

        protected override void OnValidate()
        {
            EnsureSourceSettings();
            _sourceSettings.ClampDimensions();

            base.OnValidate();
        }

        // Public Methods
        /// <summary>
        /// Initializes the helper without awaiting completion.
        /// Playback remains in the ready state until <see cref="SourceToMatHelperBase.Play"/> or
        /// <see cref="SourceToMatHelperBase.PlayAsync"/> is called.
        /// </summary>
        public new void Initialize()
        {
            _ = InitializeAsync();
        }

        /// <summary>
        /// Initializes the helper asynchronously.
        /// Playback remains in the ready state until <see cref="SourceToMatHelperBase.PlayAsync"/> is called.
        /// When initialization is already in progress, the call is ignored.
        /// </summary>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>A task that completes when initialization finishes, or immediately when initialization is already in progress.</returns>
        public new async Task InitializeAsync(CancellationToken cancellationToken = default)
        {
            if (_isInitializing)
            {
                return;
            }

            LogWebGpuAsyncGPUReadbackForceOnce();
            EnsureMatSourceWired();
            SyncInspectorToMatSource();
            await RunInitializeAsync(PlaybackRestoreMode.Ready, cancellationToken);
            SyncCommonSettingsAndCaptureAppliedSnapshot();
        }

        /// <summary>
        /// Initializes the helper from one-shot WebCam open options without awaiting completion.
        /// Playback remains in the ready state until <see cref="SourceToMatHelperBase.Play"/> or
        /// <see cref="SourceToMatHelperBase.PlayAsync"/> is called.
        /// </summary>
        /// <param name="options">WebCam open options to project before initialization.</param>
        public void Initialize(WebCamTextureOpenOptions options)
        {
            _ = InitializeAsync(options);
        }

        /// <summary>
        /// Initializes the helper from one-shot WebCam open options asynchronously.
        /// Playback remains in the ready state until <see cref="SourceToMatHelperBase.PlayAsync"/> is called.
        /// When initialization is already in progress, the call is ignored.
        /// </summary>
        /// <param name="options">WebCam open options to project before initialization.</param>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>A task that completes when initialization finishes, or immediately when initialization is already in progress.</returns>
        public async Task InitializeAsync(WebCamTextureOpenOptions options, CancellationToken cancellationToken = default)
        {
            if (_isInitializing)
            {
                return;
            }

            if (options != null)
            {
                EnsureSourceSettings();
                _sourceSettings.RequestedDeviceName = options.DeviceName;
                _sourceSettings.RequestedWidth = options.Width;
                _sourceSettings.RequestedHeight = options.Height;
                _sourceSettings.RequestedFPS = options.FPS;
                _sourceSettings.RequestedIsFrontFacing = options.IsFrontFacing;
            }

            LogWebGpuAsyncGPUReadbackForceOnce();
            EnsureMatSourceWired();
            SyncInspectorToMatSource();
            if (options != null && _webCamTextureMatSource != null)
            {
                _webCamTextureMatSource.SetGrabberDeviceKind(options.Kind);
            }

            await RunInitializeAsync(PlaybackRestoreMode.Ready, cancellationToken);
            SyncCommonSettingsAndCaptureAppliedSnapshot();
        }

        // Protected Methods
        protected override bool HasHeavyRequestedChanges()
        {
            EnsureSourceSettings();
            return _sourceSettings.RequestedDeviceName != _appliedDeviceName
                || _sourceSettings.RequestedWidth != _appliedWidth
                || _sourceSettings.RequestedHeight != _appliedHeight
                || !Mathf.Approximately(_sourceSettings.RequestedFPS, _appliedFPS)
                || _sourceSettings.RequestedIsFrontFacing != _appliedIsFrontFacing
                || EffectiveUseAsyncGPUReadback != _appliedEffectiveUseAsyncGPUReadback;
        }

        protected override async Task ApplyHeavyRequestedChangesAsync(CancellationToken cancellationToken = default)
        {
            EnsureSourceSettings();
            string applyingDeviceName = _sourceSettings.RequestedDeviceName;
            int applyingWidth = _sourceSettings.RequestedWidth;
            int applyingHeight = _sourceSettings.RequestedHeight;
            float applyingFPS = _sourceSettings.RequestedFPS;
            bool applyingIsFrontFacing = _sourceSettings.RequestedIsFrontFacing;
            bool applyingEffectiveUseAsyncGPUReadback = EffectiveUseAsyncGPUReadback;

            try
            {
                if (!IsInitialized)
                {
                    RewireMatSourceIfGrabberPathChanged();
                    SyncInspectorToMatSource();
                    if (_hasCompletedInitialize)
                    {
                        await RecoverInitializeForHeavyApplyAsync(cancellationToken);
                    }

                    return;
                }

                PlaybackRestoreMode mode = CapturePlaybackRestoreMode();
                bool needsGrabberRewire = EffectiveUseAsyncGPUReadback != _wiredUseAsyncGPUReadback;

                if (needsGrabberRewire)
                {
                    if (MatSource != null && MatSource.IsInitialized)
                    {
                        await MatSource.ReleaseAsync(cancellationToken);
                    }

                    RewireMatSourceIfGrabberPathChanged();
                    SyncInspectorToMatSource();
                    await RunInitializeAsync(mode, cancellationToken);
                }
                else
                {
                    SyncInspectorToMatSource();
                    await RunReinitializeAsync(mode, cancellationToken);
                }
            }
            finally
            {
                SyncCommonSettingsAndCaptureAppliedSnapshot();
                _appliedDeviceName = applyingDeviceName;
                _appliedWidth = applyingWidth;
                _appliedHeight = applyingHeight;
                _appliedFPS = applyingFPS;
                _appliedIsFrontFacing = applyingIsFrontFacing;
                _appliedEffectiveUseAsyncGPUReadback = applyingEffectiveUseAsyncGPUReadback;
            }
        }

        // Private Methods
        private void RewireMatSourceIfGrabberPathChanged()
        {
            if (_webCamTextureMatSource != null && EffectiveUseAsyncGPUReadback == _wiredUseAsyncGPUReadback)
            {
                return;
            }

            WebCamKind preservedKind = _webCamTextureMatSource != null
                ? _webCamTextureMatSource.GetGrabberDeviceKind()
                : WebCamKind.WideAngle;
            IMatSource previousMatSource = MatSource;
            EnsureMatSourceWired(forceRewire: true);
            if (_webCamTextureMatSource != null)
            {
                _webCamTextureMatSource.SetGrabberDeviceKind(preservedKind);
            }

            if (previousMatSource != null && !ReferenceEquals(previousMatSource, MatSource))
            {
                previousMatSource.Dispose();
            }
        }

        private void EnsureMatSourceWired(bool forceRewire = false)
        {
            bool wantAsyncGPUReadback = EffectiveUseAsyncGPUReadback;
            if (!forceRewire && _webCamTextureMatSource != null && _wiredUseAsyncGPUReadback == wantAsyncGPUReadback)
            {
                return;
            }

            if (_orientationCorrector == null)
            {
                _orientationCorrector = new WebCamFrameOrientationCorrector();
            }

            IFrameGrabber grabber;
            if (wantAsyncGPUReadback)
            {
                grabber = new WebCamTextureAsyncGPUReadbackFrameGrabber();
            }
            else
            {
                grabber = new WebCamTextureFrameGrabber();
            }

            _webCamTextureMatSource = new WebCamTextureMatSource(grabber, _orientationCorrector);
            _wiredUseAsyncGPUReadback = wantAsyncGPUReadback;
            SetMatSource(_webCamTextureMatSource);
        }

        private void SyncInspectorToMatSource()
        {
            if (_webCamTextureMatSource == null)
            {
                return;
            }

            _webCamTextureMatSource.RequestedDeviceName = _sourceSettings.RequestedDeviceName;
            _webCamTextureMatSource.RequestedWidth = _sourceSettings.RequestedWidth;
            _webCamTextureMatSource.RequestedHeight = _sourceSettings.RequestedHeight;
            _webCamTextureMatSource.RequestedFPS = _sourceSettings.RequestedFPS;
            _webCamTextureMatSource.RequestedIsFrontFacing = _sourceSettings.RequestedIsFrontFacing;
            SyncCommonSettingsToMatSource();
            SyncDerivedFramesToMatSource();
        }

        private void EnsureSourceSettings()
        {
            if (_sourceSettings == null)
            {
                _sourceSettings = new WebCamTextureSourceInspectorSettings();
            }
        }

        protected override void CaptureAppliedSnapshot()
        {
            EnsureSourceSettings();
            _appliedDeviceName = _sourceSettings.RequestedDeviceName;
            _appliedWidth = _sourceSettings.RequestedWidth;
            _appliedHeight = _sourceSettings.RequestedHeight;
            _appliedFPS = _sourceSettings.RequestedFPS;
            _appliedIsFrontFacing = _sourceSettings.RequestedIsFrontFacing;
            _appliedEffectiveUseAsyncGPUReadback = EffectiveUseAsyncGPUReadback;
            base.CaptureAppliedSnapshot();
        }

        private void LogWebGpuAsyncGPUReadbackForceOnce()
        {
            if (!RequiresAsyncGPUReadback || _hasLoggedWebGpuAsyncGPUReadbackForce)
            {
                return;
            }

            _hasLoggedWebGpuAsyncGPUReadbackForce = true;
            Debug.Log(
                "WebCamTextureToMatHelper: WebGPU requires AsyncGPU readback; EffectiveUseAsyncGPUReadback is forced to true.",
                this);
        }
    }
}

#endif // !OPENCV_DONT_USE_WEBCAMTEXTURE_API
