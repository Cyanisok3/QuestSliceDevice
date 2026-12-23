using System.Threading;
using System.Threading.Tasks;
using OpenCVForUnity.Extensions.SourceToMat;
using OpenCVForUnity.UnityIntegration.Helper.SourceToMat.Grabbers;
using OpenCVForUnity.UnityIntegration.Helper.SourceToMat.Options;
using UnityEngine;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat
{
    /// <summary>
    /// Unity helper that reads <see cref="Texture"/> sources via <c>AsyncGPUReadback</c> and exposes frames through
    /// <see cref="AsyncGPUReadbackMatSource"/>.
    /// Primary Unity entry for texture readback; use <see cref="SourceToMatHelperBase.MatSource"/> for advanced access; use <see cref="MultiSourceToMatHelper"/> to switch helper kinds.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Source naming:</b> Unity object references use <c>Source*</c> (here <see cref="SourceTexture"/>); file paths use <c>Requested*</c>.
    /// </para>
    /// Assign a <see cref="RenderTexture"/>, <see cref="Texture2D"/>, or other readable texture to
    /// <see cref="SourceTexture"/> before initialization.
    /// Initialization completes in <see cref="MatSourceState.Ready"/>; call <see cref="SourceToMatHelperBase.Play"/> or
    /// <see cref="SourceToMatHelperBase.PlayAsync"/> to start delivering frames.
    /// <see cref="SourceToMatHelperBase.OnInitialized"/> is raised once the initialization cycle finishes and the
    /// playback state (<see cref="MatSourceState.Ready"/>, <see cref="MatSourceState.Playing"/>, or <see cref="MatSourceState.Paused"/>) is established.
    /// During Play mode, inspector changes are applied as follows:
    /// <list type="bullet">
    /// <item><description><see cref="SourceTexture"/> and <see cref="RequestedUseAsyncGPUReadback"/>: release and re-initialize the wrapped source. When already <see cref="MatSourceState.Playing"/> or <see cref="MatSourceState.Paused"/>, that state is restored before <see cref="SourceToMatHelperBase.OnInitialized"/> is raised.</description></item>
    /// <item><description><see cref="SourceToMatHelperBase.Rotate90Degree"/>, <see cref="SourceToMatHelperBase.OutputColorFormat"/>: sync to the wrapped source, which re-establishes the output layout and raises <see cref="SourceToMatHelperBase.OnFrameMatLayoutChanged"/>.</description></item>
    /// <item><description><see cref="RequestedMatUpdateFPS"/>, <see cref="SourceToMatHelperBase.FlipVertical"/>, <see cref="SourceToMatHelperBase.FlipHorizontal"/>, <see cref="SourceToMatHelperBase.InitTimeoutMs"/>: applied in place without re-initialization.</description></item>
    /// <item><description><see cref="SourceToMatHelperBase.DerivedFrameSettings"/>: synchronized by <see cref="SourceToMatHelperBase"/>; layout-affecting settings fields may raise <see cref="SourceToMatHelperBase.OnDerivedFrameLayoutChanged"/>.</description></item>
    /// </list>
    /// </remarks>
    public class AsyncGPUReadbackToMatHelper : SourceToMatHelperBase, IUnityTextureToMatHelperControls, IMatUpdateFPSToMatHelperControls
    {
        private AsyncGPUReadbackFrameGrabber _grabber;
        private AsyncGPUReadbackMatSource _asyncGpuReadbackMatSource;

        private Texture _appliedSourceTexture;
        private bool _appliedRequestedUseAsyncGPUReadback;
        private float _appliedMatUpdateFPS;

        [Header("Source")]

        [SerializeField]
        [Tooltip("Source-specific inspector settings for the AsyncGPU readback grabber.")]
        private AsyncGPUReadbackSourceInspectorSettings _sourceSettings = new AsyncGPUReadbackSourceInspectorSettings();

        /// <summary>
        /// Gets the source inspector settings stored on this helper.
        /// </summary>
        internal AsyncGPUReadbackSourceInspectorSettings GetSourceInspectorSettings()
        {
            EnsureSourceSettings();
            return _sourceSettings;
        }

        /// <summary>
        /// Gets or sets the source texture read by the wrapped grabber.
        /// Unity object references use <c>Source*</c> (not <c>Requested*</c>); file paths use <c>Requested*</c>.
        /// After initialization, the getter returns the texture currently wired to the wrapped source.
        /// </summary>
        public Texture SourceTexture
        {
            get
            {
                if (IsInitialized && _asyncGpuReadbackMatSource != null)
                {
                    return _asyncGpuReadbackMatSource.SourceTexture;
                }

                EnsureSourceSettings();
                return _sourceSettings.SourceTexture;
            }
            set
            {
                EnsureSourceSettings();
                if (_sourceSettings.SourceTexture != value)
                {
                    _sourceSettings.SourceTexture = value;
                    RequestApplyChanges();
                }
            }
        }

        /// <summary>
        /// Gets or sets the requested Mat update frame rate while playing.
        /// </summary>
        public float RequestedMatUpdateFPS
        {
            get
            {
                EnsureSourceSettings();
                return _sourceSettings.RequestedMatUpdateFPS;
            }
            set
            {
                EnsureSourceSettings();
                float clampedValue = Mathf.Clamp(value, -1f, float.MaxValue);
                if (!Mathf.Approximately(_sourceSettings.RequestedMatUpdateFPS, clampedValue))
                {
                    _sourceSettings.RequestedMatUpdateFPS = clampedValue;
                    RequestApplyChanges();
                }
            }
        }

        /// <summary>
        /// Gets the active Mat update frame rate reported by the wrapped source.
        /// Returns <c>-1</c> when the source is not wired.
        /// </summary>
        public float MatUpdateFPS =>
            _asyncGpuReadbackMatSource != null ? _asyncGpuReadbackMatSource.MatUpdateFPS : -1f;

        /// <summary>
        /// Gets or sets whether AsyncGPUReadback is requested before open and playback capture.
        /// </summary>
        /// <remarks>
        /// Changes while the wrapped grabber is open are ignored until the next release and re-initialize cycle.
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
                EnsureSourceSettings();
                if (_sourceSettings.RequestedUseAsyncGPUReadback != value)
                {
                    _sourceSettings.RequestedUseAsyncGPUReadback = value;
                    RequestApplyChanges();
                }
            }
        }

        /// <summary>
        /// Gets the effective AsyncGPUReadback mode applied during the last successful open,
        /// or the value that would apply before open from <see cref="RequestedUseAsyncGPUReadback"/> and platform capabilities.
        /// </summary>
        public bool EffectiveUseAsyncGPUReadback
        {
            get
            {
                EnsureMatSourceWired();
                SyncReadbackPreferenceToGrabberIfClosed();
                return _grabber.EffectiveUseAsyncGPUReadback;
            }
        }

        protected virtual void Awake()
        {
            EnsureMatSourceWired();
            SyncInspectorToMatSource();
            CaptureAppliedSnapshot();
        }

        protected override void OnValidate()
        {
            EnsureSourceSettings();
            _sourceSettings.ClampRequestedMatUpdateFPS();
            base.OnValidate();
        }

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

            EnsureMatSourceWired();
            SyncInspectorToMatSource();
            await RunInitializeAsync(PlaybackRestoreMode.Ready, cancellationToken);
            SyncCommonSettingsAndCaptureAppliedSnapshot();
        }

        /// <summary>
        /// Initializes the helper from one-shot open options without awaiting completion.
        /// Playback remains in the ready state until <see cref="SourceToMatHelperBase.Play"/> or
        /// <see cref="SourceToMatHelperBase.PlayAsync"/> is called.
        /// </summary>
        /// <param name="options">Async GPU readback open options to project before initialization.</param>
        public void Initialize(AsyncGPUReadbackOpenOptions options)
        {
            _ = InitializeAsync(options);
        }

        /// <summary>
        /// Initializes the helper from one-shot open options asynchronously.
        /// Playback remains in the ready state until <see cref="SourceToMatHelperBase.PlayAsync"/> is called.
        /// When initialization is already in progress, the call is ignored.
        /// </summary>
        /// <param name="options">Async GPU readback open options to project before initialization.</param>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>A task that completes when initialization finishes, or immediately when initialization is already in progress.</returns>
        public async Task InitializeAsync(AsyncGPUReadbackOpenOptions options, CancellationToken cancellationToken = default)
        {
            if (options != null)
            {
                EnsureSourceSettings();
                _sourceSettings.SourceTexture = options.SourceTexture;
                _sourceSettings.RequestedMatUpdateFPS = options.MatUpdateFPS;
            }

            await InitializeAsync(cancellationToken);
        }

        protected override bool HasHeavyRequestedChanges()
        {
            EnsureSourceSettings();
            return _sourceSettings.SourceTexture != _appliedSourceTexture
                || _sourceSettings.RequestedUseAsyncGPUReadback != _appliedRequestedUseAsyncGPUReadback;
        }

        protected override bool HasCheapRequestedChanges()
        {
            EnsureSourceSettings();
            return base.HasCheapRequestedChanges()
                || !Mathf.Approximately(_sourceSettings.RequestedMatUpdateFPS, _appliedMatUpdateFPS);
        }

        protected override void ApplyCheapRequestedChanges()
        {
            SyncAsyncGpuCheapSettingsToMatSource();
            base.ApplyCheapRequestedChanges();
            CaptureAsyncGpuCheapSettingsAppliedSnapshot();
        }

        protected override async Task ApplyHeavyRequestedChangesAsync(CancellationToken cancellationToken = default)
        {
            EnsureSourceSettings();
            Texture applyingSourceTexture = _sourceSettings.SourceTexture;

            try
            {
                if (!IsInitialized)
                {
                    SyncInspectorToMatSource();
                    if (_hasCompletedInitialize)
                    {
                        await RecoverInitializeForHeavyApplyAsync(cancellationToken);
                    }

                    return;
                }

                PlaybackRestoreMode mode = CapturePlaybackRestoreMode();
                await RunHeavyReinitializeAsync(mode, cancellationToken);
            }
            finally
            {
                SyncCommonSettingsAndCaptureAppliedSnapshot();
                _appliedSourceTexture = applyingSourceTexture;
            }
        }

        private void EnsureMatSourceWired()
        {
            if (_asyncGpuReadbackMatSource != null)
            {
                return;
            }

            _grabber = new AsyncGPUReadbackFrameGrabber();
            SyncReadbackPreferenceToGrabberIfClosed();
            _asyncGpuReadbackMatSource = new AsyncGPUReadbackMatSource(_grabber);
            SetMatSource(_asyncGpuReadbackMatSource);
        }

        private async Task RunHeavyReinitializeAsync(
            PlaybackRestoreMode playbackRestoreMode,
            CancellationToken cancellationToken)
        {
            SyncInspectorToMatSource();
            await RunReinitializeAsync(playbackRestoreMode, cancellationToken);
        }

        private void SyncInspectorToMatSource()
        {
            if (_asyncGpuReadbackMatSource == null)
            {
                return;
            }

            SyncAsyncGpuCheapSettingsToMatSource();
            SyncReadbackPreferenceToGrabberIfClosed();
            SyncCommonSettingsToMatSource();
            SyncDerivedFramesToMatSource();
            _asyncGpuReadbackMatSource.SourceTexture = _sourceSettings.SourceTexture;
        }

        private void SyncReadbackPreferenceToGrabberIfClosed()
        {
            if (_grabber == null || _grabber.IsOpen)
            {
                return;
            }

            EnsureSourceSettings();
            _grabber.RequestedUseAsyncGPUReadback = _sourceSettings.RequestedUseAsyncGPUReadback;
        }

        private void SyncAsyncGpuCheapSettingsToMatSource()
        {
            if (_asyncGpuReadbackMatSource == null)
            {
                return;
            }

            _asyncGpuReadbackMatSource.RequestedMatUpdateFPS = _sourceSettings.RequestedMatUpdateFPS;
        }

        private void EnsureSourceSettings()
        {
            if (_sourceSettings == null)
            {
                _sourceSettings = new AsyncGPUReadbackSourceInspectorSettings();
            }
        }

        protected override void CaptureAppliedSnapshot()
        {
            EnsureSourceSettings();
            _appliedSourceTexture = _sourceSettings.SourceTexture;
            _appliedRequestedUseAsyncGPUReadback = _sourceSettings.RequestedUseAsyncGPUReadback;
            CaptureAsyncGpuCheapSettingsAppliedSnapshot();
            base.CaptureAppliedSnapshot();
        }

        private void CaptureAsyncGpuCheapSettingsAppliedSnapshot()
        {
            EnsureSourceSettings();
            _appliedMatUpdateFPS = _sourceSettings.RequestedMatUpdateFPS;
        }
    }
}
