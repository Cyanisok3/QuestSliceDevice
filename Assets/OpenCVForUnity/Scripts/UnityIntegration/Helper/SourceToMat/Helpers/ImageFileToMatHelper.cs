using System.Threading;
using System.Threading.Tasks;
using OpenCVForUnity.Extensions.SourceToMat;
using OpenCVForUnity.Extensions.SourceToMat.Grabbers;
using OpenCVForUnity.Extensions.SourceToMat.Options;
using UnityEngine;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat
{
    /// <summary>
    /// Unity helper that loads a still image file via <see cref="ImageFileFrameGrabber"/> and exposes frames through <see cref="ImageFileMatSource"/>.
    /// Primary Unity entry for image files; use <see cref="SourceToMatHelperBase.MatSource"/> for advanced access; use <see cref="MultiSourceToMatHelper"/> to switch helper kinds.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Source naming:</b> file paths use <c>Requested*</c> (here <see cref="RequestedImageFilePath"/>); Unity object references use <c>Source*</c>.
    /// </para>
    /// <see cref="RequestedImageFilePath"/> is relative to the <c>StreamingAssets</c> folder or an absolute path/URI.
    /// Initialization completes in <see cref="MatSourceState.Ready"/>; call <see cref="SourceToMatHelperBase.Play"/> or
    /// <see cref="SourceToMatHelperBase.PlayAsync"/> to start delivering frames.
    /// <see cref="SourceToMatHelperBase.OnInitialized"/> is raised once the initialization cycle finishes and the
    /// playback state (<see cref="MatSourceState.Ready"/>, <see cref="MatSourceState.Playing"/>, or <see cref="MatSourceState.Paused"/>) is established.
    /// During Play mode, inspector changes are applied as follows:
    /// <list type="bullet">
    /// <item><description><see cref="RequestedImageFilePath"/>: release and re-initialize the wrapped source. When already <see cref="MatSourceState.Playing"/> or <see cref="MatSourceState.Paused"/>, that state is restored before <see cref="SourceToMatHelperBase.OnInitialized"/> is raised.</description></item>
    /// <item><description><see cref="SourceToMatHelperBase.Rotate90Degree"/>, <see cref="SourceToMatHelperBase.OutputColorFormat"/>: sync to the wrapped source, which re-establishes the output layout and raises <see cref="SourceToMatHelperBase.OnFrameMatLayoutChanged"/>.</description></item>
    /// <item><description><see cref="RequestedMatUpdateFPS"/>, <see cref="Repeat"/>, <see cref="SourceToMatHelperBase.FlipVertical"/>, <see cref="SourceToMatHelperBase.FlipHorizontal"/>, <see cref="SourceToMatHelperBase.InitTimeoutMs"/>: applied in place without re-initialization. Mat-update throttling and repeat delivery are inactive while <see cref="MatSourceState.Paused"/>.</description></item>
    /// <item><description><see cref="SourceToMatHelperBase.DerivedFrameSettings"/>: synchronized by <see cref="SourceToMatHelperBase"/>; layout-affecting settings fields may raise <see cref="SourceToMatHelperBase.OnDerivedFrameLayoutChanged"/>.</description></item>
    /// </list>
    /// </remarks>
    public class ImageFileToMatHelper : SourceToMatHelperBase, IImageFileToMatHelperControls, IMatUpdateFPSToMatHelperControls
    {
        private ImageFileFrameGrabber _grabber;
        private ImageFileMatSource _imageFileMatSource;

        private string _appliedImageFilePath;
        private float _appliedMatUpdateFPS;
        private bool _appliedRepeat;

        [Header("Source")]

        [SerializeField]
        [Tooltip("Source-specific inspector settings for the image file grabber.")]
        private ImageFileSourceInspectorSettings _sourceSettings = new ImageFileSourceInspectorSettings();

        /// <summary>
        /// Gets the source inspector settings stored on this helper.
        /// </summary>
        internal ImageFileSourceInspectorSettings GetSourceInspectorSettings()
        {
            EnsureSourceSettings();
            return _sourceSettings;
        }

        /// <summary>
        /// Gets or sets the requested image file path relative to StreamingAssets or as an absolute path/URI.
        /// File paths use <c>Requested*</c>; Unity object references use <c>Source*</c>.
        /// </summary>
        public string RequestedImageFilePath
        {
            get
            {
                EnsureSourceSettings();
                return _sourceSettings.RequestedImageFilePath;
            }
            set
            {
                EnsureSourceSettings();
                if (_sourceSettings.RequestedImageFilePath != value)
                {
                    _sourceSettings.RequestedImageFilePath = value;
                    RequestApplyChanges();
                }
            }
        }

        /// <summary>
        /// Gets or sets the requested Mat update frame rate while <see cref="MatSourceState.Playing"/>.
        /// Throttling is inactive while <see cref="MatSourceState.Paused"/>.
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
        /// Gets or sets whether the image source repeats updates while <see cref="MatSourceState.Playing"/>.
        /// Repeat delivery is inactive while <see cref="MatSourceState.Paused"/>.
        /// </summary>
        public bool Repeat
        {
            get
            {
                EnsureSourceSettings();
                return _sourceSettings.Repeat;
            }
            set
            {
                EnsureSourceSettings();
                if (_sourceSettings.Repeat != value)
                {
                    _sourceSettings.Repeat = value;
                    RequestApplyChanges();
                }
            }
        }

        /// <summary>
        /// Gets the active Mat update frame rate reported by the wrapped source.
        /// Returns <c>-1</c> when the source is not wired.
        /// </summary>
        public float MatUpdateFPS =>
            _imageFileMatSource != null ? _imageFileMatSource.MatUpdateFPS : -1f;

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
            await PreparePathAndInitializeCoreAsync(cancellationToken, PlaybackRestoreMode.Ready);
            SyncCommonSettingsAndCaptureAppliedSnapshot();
        }

        /// <summary>
        /// Initializes the helper from one-shot open options without awaiting completion.
        /// Playback remains in the ready state until <see cref="SourceToMatHelperBase.Play"/> or
        /// <see cref="SourceToMatHelperBase.PlayAsync"/> is called.
        /// </summary>
        /// <param name="options">Image open options to project before initialization.</param>
        public void Initialize(ImageFileOpenOptions options)
        {
            _ = InitializeAsync(options);
        }

        /// <summary>
        /// Initializes the helper from one-shot open options asynchronously.
        /// Playback remains in the ready state until <see cref="SourceToMatHelperBase.PlayAsync"/> is called.
        /// When initialization is already in progress, the call is ignored.
        /// </summary>
        /// <param name="options">Image open options to project before initialization.</param>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>A task that completes when initialization finishes, or immediately when initialization is already in progress.</returns>
        public async Task InitializeAsync(ImageFileOpenOptions options, CancellationToken cancellationToken = default)
        {
            if (options != null)
            {
                EnsureSourceSettings();
                _sourceSettings.RequestedImageFilePath = options.ImageFilePath;
                _sourceSettings.Repeat = options.Repeat;
            }

            await InitializeAsync(cancellationToken);
        }

        protected override bool HasHeavyRequestedChanges()
        {
            EnsureSourceSettings();
            return _sourceSettings.RequestedImageFilePath != _appliedImageFilePath;
        }

        protected override bool HasCheapRequestedChanges()
        {
            EnsureSourceSettings();
            return base.HasCheapRequestedChanges()
                || !Mathf.Approximately(_sourceSettings.RequestedMatUpdateFPS, _appliedMatUpdateFPS)
                || _sourceSettings.Repeat != _appliedRepeat;
        }

        protected override void ApplyCheapRequestedChanges()
        {
            SyncImageFileCheapSettingsToMatSource();
            base.ApplyCheapRequestedChanges();
            CaptureImageFileCheapSettingsAppliedSnapshot();
        }

        protected override async Task ApplyHeavyRequestedChangesAsync(CancellationToken cancellationToken = default)
        {
            EnsureSourceSettings();
            string applyingImageFilePath = _sourceSettings.RequestedImageFilePath;

            try
            {
                if (!IsInitialized)
                {
                    if (_hasCompletedInitialize)
                    {
                        await ResolveAndSyncImagePathAsync(cancellationToken);
                        await RecoverInitializeForHeavyApplyAsync(cancellationToken);
                    }
                    else
                    {
                        SyncInspectorToMatSource();
                    }

                    return;
                }

                PlaybackRestoreMode mode = CapturePlaybackRestoreMode();
                await RunHeavyReinitializeAsync(mode, cancellationToken);
            }
            finally
            {
                SyncCommonSettingsAndCaptureAppliedSnapshot();
                _appliedImageFilePath = applyingImageFilePath;
            }
        }

        private void EnsureMatSourceWired()
        {
            if (_imageFileMatSource != null)
            {
                return;
            }

            _grabber = new ImageFileFrameGrabber();
            _imageFileMatSource = new ImageFileMatSource(_grabber);
            SetMatSource(_imageFileMatSource);
        }

        private async Task PreparePathAndInitializeCoreAsync(
            CancellationToken cancellationToken,
            PlaybackRestoreMode playbackRestoreMode)
        {
            await ResolveAndSyncImagePathAsync(cancellationToken);
            await RunInitializeAsync(playbackRestoreMode, cancellationToken);
        }

        private async Task RunHeavyReinitializeAsync(
            PlaybackRestoreMode playbackRestoreMode,
            CancellationToken cancellationToken)
        {
            await ResolveAndSyncImagePathAsync(cancellationToken);
            await RunReinitializeAsync(playbackRestoreMode, cancellationToken);
        }

        private async Task ResolveAndSyncImagePathAsync(CancellationToken cancellationToken)
        {
            SyncInspectorToMatSource();

            string resolvedPath = await SourceToMatUnityPath.ResolvePathAsync(
                _sourceSettings.RequestedImageFilePath,
                cancellationToken: cancellationToken);
            _imageFileMatSource.RequestedImageFilePath = resolvedPath ?? string.Empty;
        }

        private void SyncInspectorToMatSource()
        {
            if (_imageFileMatSource == null)
            {
                return;
            }

            SyncImageFileCheapSettingsToMatSource();
            SyncCommonSettingsToMatSource();
            SyncDerivedFramesToMatSource();
        }

        private void SyncImageFileCheapSettingsToMatSource()
        {
            if (_imageFileMatSource == null)
            {
                return;
            }

            _imageFileMatSource.Repeat = _sourceSettings.Repeat;
            _imageFileMatSource.RequestedMatUpdateFPS = _sourceSettings.RequestedMatUpdateFPS;
        }

        private void EnsureSourceSettings()
        {
            if (_sourceSettings == null)
            {
                _sourceSettings = new ImageFileSourceInspectorSettings();
            }
        }

        protected override void CaptureAppliedSnapshot()
        {
            EnsureSourceSettings();
            _appliedImageFilePath = _sourceSettings.RequestedImageFilePath;
            CaptureImageFileCheapSettingsAppliedSnapshot();
            base.CaptureAppliedSnapshot();
        }

        private void CaptureImageFileCheapSettingsAppliedSnapshot()
        {
            EnsureSourceSettings();
            _appliedMatUpdateFPS = _sourceSettings.RequestedMatUpdateFPS;
            _appliedRepeat = _sourceSettings.Repeat;
        }
    }
}
