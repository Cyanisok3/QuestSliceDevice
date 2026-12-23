using System.Threading;
using System.Threading.Tasks;
using OpenCVForUnity.Extensions.SourceToMat;
using OpenCVForUnity.Extensions.SourceToMat.Options;
using OpenCVForUnity.UnityIntegration.Helper.SourceToMat.Grabbers;
using OpenCVForUnity.UnityIntegration.Helper.SourceToMat.Options;
using UnityEngine;
using UnityEngine.Video;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat
{
    /// <summary>
    /// Unity helper that reads video files via <c>VideoPlayer</c> and exposes frames through <see cref="UnityVideoPlayerMatSource"/>
    /// implementing <see cref="IUnityVideoFileMatSource"/>.
    /// Primary Unity entry for Unity VideoPlayer files; use <see cref="SourceToMatHelperBase.MatSource"/> for advanced access; use <see cref="MultiSourceToMatHelper"/> to switch helper kinds.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Source naming:</b> Unity object references use <c>Source*</c> (for example <see cref="SourceVideoPlayer"/>); file paths use <c>Requested*</c> (for example <see cref="RequestedVideoFilePath"/>).
    /// </para>
    /// <para>
    /// <see cref="RequestedVideoFilePath"/> accepts a path relative to the <c>StreamingAssets</c> folder or an
    /// absolute URI. Before initialization, the helper resolves it through
    /// <see cref="SourceToMatUnityPath.ResolveVideoPlayerPath"/> (not <see cref="SourceToMatUnityPath.ResolvePath"/>).
    /// On WebGL, relative paths become <c>StreamingAssets</c> HTTP(S) URLs suitable for <c>VideoPlayer.url</c>.
    /// </para>
    /// Initialization completes in <see cref="MatSourceState.Ready"/>; call <see cref="SourceToMatHelperBase.Play"/> or
    /// <see cref="SourceToMatHelperBase.PlayAsync"/> to start delivering frames.
    /// <see cref="SourceToMatHelperBase.OnInitialized"/> is raised once the initialization cycle finishes and the
    /// playback state (<see cref="MatSourceState.Ready"/>, <see cref="MatSourceState.Playing"/>, or <see cref="MatSourceState.Paused"/>) is established.
    /// During Play mode, inspector changes are applied as follows:
    /// <list type="bullet">
    /// <item><description><see cref="SourceVideoPlayer"/>, <see cref="RequestedVideoFilePath"/>, and <see cref="RequestedUseAsyncGPUReadback"/>: release and re-initialize the wrapped source. When already <see cref="MatSourceState.Playing"/> or <see cref="MatSourceState.Paused"/>, that state is restored before <see cref="SourceToMatHelperBase.OnInitialized"/> is raised.</description></item>
    /// <item><description><see cref="SourceToMatHelperBase.Rotate90Degree"/>, <see cref="SourceToMatHelperBase.OutputColorFormat"/>: sync to the wrapped source, which re-establishes the output layout and raises <see cref="SourceToMatHelperBase.OnFrameMatLayoutChanged"/>.</description></item>
    /// <item><description><see cref="Loop"/>, <see cref="SourceToMatHelperBase.FlipVertical"/>, <see cref="SourceToMatHelperBase.FlipHorizontal"/>, <see cref="SourceToMatHelperBase.InitTimeoutMs"/>: applied in place without re-initialization.</description></item>
    /// <item><description><see cref="SourceToMatHelperBase.DerivedFrameSettings"/>: synchronized by <see cref="SourceToMatHelperBase"/>; layout-affecting settings fields may raise <see cref="SourceToMatHelperBase.OnDerivedFrameLayoutChanged"/>.</description></item>
    /// </list>
    /// </remarks>
    public class UnityVideoPlayerToMatHelper : SourceToMatHelperBase, IVideoFileToMatHelperControls
    {
        private UnityVideoPlayerFrameGrabber _grabber;
        private UnityVideoPlayerMatSource _unityVideoPlayerMatSource;

        private string _appliedVideoFilePath;
        private bool _appliedLoop;
        private bool _appliedRequestedUseAsyncGPUReadback;
        private VideoPlayer _appliedSourceVideoPlayer;

        [Header("Source")]

        [SerializeField]
        [Tooltip("Source-specific inspector settings for the Unity VideoPlayer grabber.")]
        private UnityVideoPlayerSourceInspectorSettings _sourceSettings = new UnityVideoPlayerSourceInspectorSettings();

        /// <summary>
        /// Gets the source inspector settings stored on this helper.
        /// </summary>
        internal UnityVideoPlayerSourceInspectorSettings GetSourceInspectorSettings()
        {
            EnsureSourceSettings();
            return _sourceSettings;
        }

        /// <summary>
        /// Gets or sets the source <see cref="VideoPlayer"/> used to read frames.
        /// Unity object references use <c>Source*</c> (not <c>Requested*</c>); file paths use <c>Requested*</c>.
        /// When <see langword="null"/>, a player is created or reused on this <see cref="GameObject"/>.
        /// After initialization, the getter returns the <see cref="VideoPlayer"/> currently wired to the wrapped source.
        /// </summary>
        public VideoPlayer SourceVideoPlayer
        {
            get
            {
                if (IsInitialized && _unityVideoPlayerMatSource != null)
                {
                    return _unityVideoPlayerMatSource.SourceVideoPlayer;
                }

                EnsureSourceSettings();
                return _sourceSettings.SourceVideoPlayer;
            }
            set
            {
                EnsureSourceSettings();
                if (_sourceSettings.SourceVideoPlayer != value)
                {
                    _sourceSettings.SourceVideoPlayer = value;
                    RequestApplyChanges();
                }
            }
        }

        /// <summary>
        /// Gets or sets the requested video file path relative to StreamingAssets or as an absolute URI.
        /// </summary>
        /// <remarks>
        /// File paths use <c>Requested*</c>; Unity object references use <c>Source*</c>.
        /// The helper resolves this value through <see cref="SourceToMatUnityPath.ResolveVideoPlayerPath"/> before
        /// opening the wrapped source. For resolution rules (including WebGL HTTP URLs), see that method.
        /// </remarks>
        public string RequestedVideoFilePath
        {
            get
            {
                EnsureSourceSettings();
                return _sourceSettings.RequestedVideoFilePath;
            }
            set
            {
                EnsureSourceSettings();
                if (_sourceSettings.RequestedVideoFilePath != value)
                {
                    _sourceSettings.RequestedVideoFilePath = value;
                    RequestApplyChanges();
                }
            }
        }

        /// <summary>
        /// Gets or sets whether playback loops after the last frame.
        /// </summary>
        public bool Loop
        {
            get
            {
                EnsureSourceSettings();
                return _sourceSettings.Loop;
            }
            set
            {
                EnsureSourceSettings();
                if (_sourceSettings.Loop != value)
                {
                    _sourceSettings.Loop = value;
                    RequestApplyChanges();
                }
            }
        }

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

        /// <summary>
        /// Gets the playback frame rate reported by the wrapped source in frames per second.
        /// Returns <c>-1</c> when the source is not wired.
        /// </summary>
        public float FPS =>
            _unityVideoPlayerMatSource != null ? _unityVideoPlayerMatSource.FPS : -1f;

        /// <summary>
        /// Gets or sets the current frame position as a ratio from 0.0 to 1.0.
        /// Returns <c>0</c> when the source is not wired; the setter is ignored.
        /// </summary>
        public float FramePosRatio
        {
            get => _unityVideoPlayerMatSource != null ? _unityVideoPlayerMatSource.FramePosRatio : 0f;
            set
            {
                if (_unityVideoPlayerMatSource != null)
                {
                    _unityVideoPlayerMatSource.FramePosRatio = value;
                }
            }
        }

        /// <summary>
        /// Gets or sets the current frame index.
        /// Returns <c>0</c> when the source is not wired; the setter is ignored.
        /// </summary>
        public int FrameIndex
        {
            get => _unityVideoPlayerMatSource != null ? _unityVideoPlayerMatSource.FrameIndex : 0;
            set
            {
                if (_unityVideoPlayerMatSource != null)
                {
                    _unityVideoPlayerMatSource.FrameIndex = value;
                }
            }
        }

        /// <summary>
        /// Gets the total frame count of the video.
        /// Returns <c>0</c> when the source is not wired.
        /// </summary>
        public int FrameCount =>
            _unityVideoPlayerMatSource != null ? _unityVideoPlayerMatSource.FrameCount : 0;

        protected virtual void Awake()
        {
            EnsureMatSourceWired();
            SyncInspectorToMatSource();
            CaptureAppliedSnapshot();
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
        /// Initializes the helper from one-shot video file open options without awaiting completion.
        /// Playback remains in the ready state until <see cref="SourceToMatHelperBase.Play"/> or
        /// <see cref="SourceToMatHelperBase.PlayAsync"/> is called.
        /// </summary>
        /// <param name="options">Video file open options to project before initialization.</param>
        public void Initialize(VideoFileOpenOptions options)
        {
            _ = InitializeAsync(options);
        }

        /// <summary>
        /// Initializes the helper from one-shot video file open options asynchronously.
        /// Playback remains in the ready state until <see cref="SourceToMatHelperBase.PlayAsync"/> is called.
        /// When initialization is already in progress, the call is ignored.
        /// </summary>
        /// <param name="options">Video file open options to project before initialization.</param>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>A task that completes when initialization finishes, or immediately when initialization is already in progress.</returns>
        public async Task InitializeAsync(VideoFileOpenOptions options, CancellationToken cancellationToken = default)
        {
            if (options != null)
            {
                EnsureSourceSettings();
                _sourceSettings.RequestedVideoFilePath = options.VideoFilePath;
                _sourceSettings.Loop = options.Loop;
            }

            await InitializeAsync(cancellationToken);
        }

        /// <summary>
        /// Initializes the helper from one-shot Unity video player open options without awaiting completion.
        /// Playback remains in the ready state until <see cref="SourceToMatHelperBase.Play"/> or
        /// <see cref="SourceToMatHelperBase.PlayAsync"/> is called.
        /// </summary>
        /// <param name="options">Unity video player open options to project before initialization.</param>
        public void Initialize(UnityVideoPlayerOpenOptions options)
        {
            _ = InitializeAsync(options);
        }

        /// <summary>
        /// Initializes the helper from one-shot Unity video player open options asynchronously.
        /// Playback remains in the ready state until <see cref="SourceToMatHelperBase.PlayAsync"/> is called.
        /// When initialization is already in progress, the call is ignored.
        /// </summary>
        /// <param name="options">Unity video player open options to project before initialization.</param>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>A task that completes when initialization finishes, or immediately when initialization is already in progress.</returns>
        public async Task InitializeAsync(UnityVideoPlayerOpenOptions options, CancellationToken cancellationToken = default)
        {
            if (options != null)
            {
                EnsureSourceSettings();
                _sourceSettings.RequestedVideoFilePath = options.VideoFilePath;
                _sourceSettings.Loop = options.Loop;
                _sourceSettings.SourceVideoPlayer = options.VideoPlayer;
            }

            await InitializeAsync(cancellationToken);
        }

        protected override bool HasHeavyRequestedChanges()
        {
            EnsureSourceSettings();
            return _sourceSettings.RequestedVideoFilePath != _appliedVideoFilePath
                || _sourceSettings.SourceVideoPlayer != _appliedSourceVideoPlayer
                || _sourceSettings.RequestedUseAsyncGPUReadback != _appliedRequestedUseAsyncGPUReadback;
        }

        protected override bool HasCheapRequestedChanges()
        {
            EnsureSourceSettings();
            return base.HasCheapRequestedChanges()
                || _sourceSettings.Loop != _appliedLoop;
        }

        protected override void ApplyCheapRequestedChanges()
        {
            SyncVideoPlayerCheapSettingsToMatSource();
            base.ApplyCheapRequestedChanges();
            CaptureVideoPlayerCheapSettingsAppliedSnapshot();
        }

        protected override async Task ApplyHeavyRequestedChangesAsync(CancellationToken cancellationToken = default)
        {
            EnsureSourceSettings();
            string applyingVideoFilePath = _sourceSettings.RequestedVideoFilePath;
            VideoPlayer applyingSourceVideoPlayer = _sourceSettings.SourceVideoPlayer;

            try
            {
                if (!IsInitialized)
                {
                    if (_hasCompletedInitialize)
                    {
                        await ResolveAndSyncVideoPathAsync(cancellationToken);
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
                _appliedVideoFilePath = applyingVideoFilePath;
                _appliedSourceVideoPlayer = applyingSourceVideoPlayer;
            }
        }

        private void EnsureMatSourceWired()
        {
            if (_unityVideoPlayerMatSource != null)
            {
                return;
            }

            _grabber = new UnityVideoPlayerFrameGrabber(gameObject);
            SyncReadbackPreferenceToGrabberIfClosed();
            _unityVideoPlayerMatSource = new UnityVideoPlayerMatSource(_grabber);
            SetMatSource(_unityVideoPlayerMatSource);
        }

        private async Task PreparePathAndInitializeCoreAsync(
            CancellationToken cancellationToken,
            PlaybackRestoreMode playbackRestoreMode)
        {
            await ResolveAndSyncVideoPathAsync(cancellationToken);
            await RunInitializeAsync(playbackRestoreMode, cancellationToken);
        }

        private async Task RunHeavyReinitializeAsync(
            PlaybackRestoreMode playbackRestoreMode,
            CancellationToken cancellationToken)
        {
            await ResolveAndSyncVideoPathAsync(cancellationToken);
            await RunReinitializeAsync(playbackRestoreMode, cancellationToken);
        }

        private async Task ResolveAndSyncVideoPathAsync(CancellationToken cancellationToken)
        {
            SyncInspectorToMatSource();

            string resolvedPath = await SourceToMatUnityPath.ResolveVideoPlayerPathAsync(
                _sourceSettings.RequestedVideoFilePath,
                cancellationToken: cancellationToken);
            _unityVideoPlayerMatSource.RequestedVideoFilePath = resolvedPath ?? string.Empty;
        }

        private void SyncInspectorToMatSource()
        {
            if (_unityVideoPlayerMatSource == null)
            {
                return;
            }

            SyncVideoPlayerCheapSettingsToMatSource();
            SyncReadbackPreferenceToGrabberIfClosed();
            SyncCommonSettingsToMatSource();
            SyncDerivedFramesToMatSource();
            _unityVideoPlayerMatSource.SourceVideoPlayer = _sourceSettings.SourceVideoPlayer;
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

        private void SyncVideoPlayerCheapSettingsToMatSource()
        {
            if (_unityVideoPlayerMatSource == null)
            {
                return;
            }

            _unityVideoPlayerMatSource.Loop = _sourceSettings.Loop;
        }

        private void EnsureSourceSettings()
        {
            if (_sourceSettings == null)
            {
                _sourceSettings = new UnityVideoPlayerSourceInspectorSettings();
            }
        }

        protected override void CaptureAppliedSnapshot()
        {
            EnsureSourceSettings();
            _appliedVideoFilePath = _sourceSettings.RequestedVideoFilePath;
            _appliedSourceVideoPlayer = _sourceSettings.SourceVideoPlayer;
            _appliedRequestedUseAsyncGPUReadback = _sourceSettings.RequestedUseAsyncGPUReadback;
            CaptureVideoPlayerCheapSettingsAppliedSnapshot();
            base.CaptureAppliedSnapshot();
        }

        private void CaptureVideoPlayerCheapSettingsAppliedSnapshot()
        {
            EnsureSourceSettings();
            _appliedLoop = _sourceSettings.Loop;
        }
    }
}
