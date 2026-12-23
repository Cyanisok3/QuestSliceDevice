using System.Threading;
using System.Threading.Tasks;
using OpenCVForUnity.Extensions.SourceToMat;
using OpenCVForUnity.Extensions.SourceToMat.Grabbers;
using OpenCVForUnity.Extensions.SourceToMat.Options;
using UnityEngine;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat
{
    /// <summary>
    /// Unity helper that reads video files via OpenCV <c>VideoCapture</c> and exposes frames through <see cref="VideoCaptureMatSource"/>.
    /// Primary Unity entry for OpenCV VideoCapture files; use <see cref="SourceToMatHelperBase.MatSource"/> for advanced access; use <see cref="MultiSourceToMatHelper"/> to switch helper kinds.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Source naming:</b> file paths use <c>Requested*</c> (here <see cref="RequestedVideoFilePath"/>); Unity object references use <c>Source*</c>.
    /// </para>
    /// <para>
    /// <b>Cross-platform video format:</b> Whether OpenCV <c>VideoCapture</c> can open a file depends on the
    /// <c>Videoio</c> backend used on each platform (see <see cref="ApiPreference"/>).
    /// On Windows and macOS, formats such as MP4/H.264 often work when the active backend supports them;
    /// playback and seek behavior may vary by environment.
    /// On WebGL and mobile (Android/iOS), formats other than MJPEG are typically unavailable.
    /// </para>
    /// <para>
    /// Regardless of backend, the only format verified for playback across all supported build targets is
    /// <b>AVI container with MJPEG video</b> (Motion JPEG).
    /// </para>
    /// <para>
    /// Example conversion:
    /// <c>ffmpeg -i input.mp4 -c:v mjpeg -q:v 3 -vtag MJPG -an -f avi output.avi</c>
    /// </para>
    /// <para>
    /// For MP4 or platform-native playback, use <see cref="UnityVideoPlayerToMatHelper"/>.
    /// </para>
    /// <see cref="RequestedVideoFilePath"/> is relative to the <c>StreamingAssets</c> folder or an absolute path/URI.
    /// Initialization completes in <see cref="MatSourceState.Ready"/>; call <see cref="SourceToMatHelperBase.Play"/> or
    /// <see cref="SourceToMatHelperBase.PlayAsync"/> to start delivering frames.
    /// <see cref="SourceToMatHelperBase.OnInitialized"/> is raised once the initialization cycle finishes and the
    /// playback state (<see cref="MatSourceState.Ready"/>, <see cref="MatSourceState.Playing"/>, or <see cref="MatSourceState.Paused"/>) is established.
    /// OpenCV <c>Videoio</c> API preference is set only via <see cref="InitializeAsync(VideoCaptureOpenOptions, CancellationToken)"/>.
    /// During Play mode, inspector changes are applied as follows:
    /// <list type="bullet">
    /// <item><description><see cref="RequestedVideoFilePath"/>: release and re-initialize the wrapped source. When already <see cref="MatSourceState.Playing"/> or <see cref="MatSourceState.Paused"/>, that state is restored before <see cref="SourceToMatHelperBase.OnInitialized"/> is raised.</description></item>
    /// <item><description><see cref="SourceToMatHelperBase.Rotate90Degree"/>, <see cref="SourceToMatHelperBase.OutputColorFormat"/>: sync to the wrapped source, which re-establishes the output layout and raises <see cref="SourceToMatHelperBase.OnFrameMatLayoutChanged"/>.</description></item>
    /// <item><description><see cref="Loop"/>, <see cref="SourceToMatHelperBase.FlipVertical"/>, <see cref="SourceToMatHelperBase.FlipHorizontal"/>, <see cref="SourceToMatHelperBase.InitTimeoutMs"/>: applied in place without re-initialization.</description></item>
    /// <item><description><see cref="SourceToMatHelperBase.DerivedFrameSettings"/>: synchronized by <see cref="SourceToMatHelperBase"/>; layout-affecting settings fields may raise <see cref="SourceToMatHelperBase.OnDerivedFrameLayoutChanged"/>.</description></item>
    /// </list>
    /// </remarks>
    public class VideoCaptureToMatHelper : SourceToMatHelperBase, IVideoFileToMatHelperControls
    {
        private VideoCaptureFrameGrabber _grabber;
        private VideoCaptureMatSource _videoCaptureMatSource;

        private string _appliedVideoFilePath;
        private bool _appliedLoop;

        [Header("Source")]

        [SerializeField]
        [Tooltip("Source-specific inspector settings for the video capture grabber.")]
        private VideoCaptureSourceInspectorSettings _sourceSettings = new VideoCaptureSourceInspectorSettings();

        /// <summary>
        /// Gets the source inspector settings stored on this helper.
        /// </summary>
        internal VideoCaptureSourceInspectorSettings GetSourceInspectorSettings()
        {
            EnsureSourceSettings();
            return _sourceSettings;
        }

        /// <summary>
        /// Gets or sets the requested video file path relative to StreamingAssets or as an absolute path/URI.
        /// File paths use <c>Requested*</c>; Unity object references use <c>Source*</c>.
        /// </summary>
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
        /// Gets the OpenCV <c>Videoio</c> API preference used when opening the capture.
        /// Returns <c>0</c> when the source is not wired.
        /// </summary>
        public int ApiPreference =>
            _videoCaptureMatSource != null ? _videoCaptureMatSource.ApiPreference : 0;

        /// <summary>
        /// Gets the playback frame rate reported by the wrapped source in frames per second.
        /// Returns <c>-1</c> when the source is not wired.
        /// </summary>
        public float FPS =>
            _videoCaptureMatSource != null ? _videoCaptureMatSource.FPS : -1f;

        /// <summary>
        /// Gets or sets the current frame position as a ratio from 0.0 to 1.0.
        /// Returns <c>0</c> when the source is not wired; the setter is ignored.
        /// </summary>
        public float FramePosRatio
        {
            get => _videoCaptureMatSource != null ? _videoCaptureMatSource.FramePosRatio : 0f;
            set
            {
                if (_videoCaptureMatSource != null)
                {
                    _videoCaptureMatSource.FramePosRatio = value;
                }
            }
        }

        /// <summary>
        /// Gets or sets the current frame index.
        /// Returns <c>0</c> when the source is not wired; the setter is ignored.
        /// </summary>
        public int FrameIndex
        {
            get => _videoCaptureMatSource != null ? _videoCaptureMatSource.FrameIndex : 0;
            set
            {
                if (_videoCaptureMatSource != null)
                {
                    _videoCaptureMatSource.FrameIndex = value;
                }
            }
        }

        /// <summary>
        /// Gets the total frame count of the video.
        /// Returns <c>0</c> when the source is not wired.
        /// </summary>
        public int FrameCount =>
            _videoCaptureMatSource != null ? _videoCaptureMatSource.FrameCount : 0;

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
        /// Initializes the helper from one-shot video capture open options without awaiting completion.
        /// Playback remains in the ready state until <see cref="SourceToMatHelperBase.Play"/> or
        /// <see cref="SourceToMatHelperBase.PlayAsync"/> is called.
        /// </summary>
        /// <param name="options">Video capture open options to project before initialization.</param>
        public void Initialize(VideoCaptureOpenOptions options)
        {
            _ = InitializeAsync(options);
        }

        /// <summary>
        /// Initializes the helper from one-shot video capture open options asynchronously.
        /// Playback remains in the ready state until <see cref="SourceToMatHelperBase.PlayAsync"/> is called.
        /// When initialization is already in progress, the call is ignored.
        /// </summary>
        /// <param name="options">Video capture open options to project before initialization.</param>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>A task that completes when initialization finishes, or immediately when initialization is already in progress.</returns>
        public async Task InitializeAsync(VideoCaptureOpenOptions options, CancellationToken cancellationToken = default)
        {
            if (_isInitializing)
            {
                return;
            }

            EnsureMatSourceWired();

            if (options != null)
            {
                EnsureSourceSettings();
                _sourceSettings.RequestedVideoFilePath = options.VideoFilePath;
                _sourceSettings.Loop = options.Loop;
            }

            await ResolveAndSyncVideoPathAsync(cancellationToken);

            if (options != null)
            {
                _grabber.ApiPreference = options.ApiPreference;
            }

            await RunInitializeAsync(PlaybackRestoreMode.Ready, cancellationToken);
            SyncCommonSettingsAndCaptureAppliedSnapshot();
        }

        protected override bool HasHeavyRequestedChanges()
        {
            EnsureSourceSettings();
            return _sourceSettings.RequestedVideoFilePath != _appliedVideoFilePath;
        }

        protected override bool HasCheapRequestedChanges()
        {
            EnsureSourceSettings();
            return base.HasCheapRequestedChanges()
                || _sourceSettings.Loop != _appliedLoop;
        }

        protected override void ApplyCheapRequestedChanges()
        {
            SyncVideoCaptureCheapSettingsToMatSource();
            base.ApplyCheapRequestedChanges();
            CaptureVideoCaptureCheapSettingsAppliedSnapshot();
        }

        protected override async Task ApplyHeavyRequestedChangesAsync(CancellationToken cancellationToken = default)
        {
            EnsureSourceSettings();
            string applyingVideoFilePath = _sourceSettings.RequestedVideoFilePath;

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
            }
        }

        private void EnsureMatSourceWired()
        {
            if (_videoCaptureMatSource != null)
            {
                return;
            }

            _grabber = new VideoCaptureFrameGrabber();
            _videoCaptureMatSource = new VideoCaptureMatSource(_grabber);
            SetMatSource(_videoCaptureMatSource);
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

            string resolvedPath = await SourceToMatUnityPath.ResolvePathAsync(
                _sourceSettings.RequestedVideoFilePath,
                cancellationToken: cancellationToken);
            _videoCaptureMatSource.RequestedVideoFilePath = resolvedPath ?? string.Empty;
        }

        private void SyncInspectorToMatSource()
        {
            if (_videoCaptureMatSource == null)
            {
                return;
            }

            SyncVideoCaptureCheapSettingsToMatSource();
            SyncCommonSettingsToMatSource();
            SyncDerivedFramesToMatSource();
        }

        private void SyncVideoCaptureCheapSettingsToMatSource()
        {
            if (_videoCaptureMatSource == null)
            {
                return;
            }

            _videoCaptureMatSource.Loop = _sourceSettings.Loop;
        }

        private void EnsureSourceSettings()
        {
            if (_sourceSettings == null)
            {
                _sourceSettings = new VideoCaptureSourceInspectorSettings();
            }
        }

        protected override void CaptureAppliedSnapshot()
        {
            EnsureSourceSettings();
            _appliedVideoFilePath = _sourceSettings.RequestedVideoFilePath;
            CaptureVideoCaptureCheapSettingsAppliedSnapshot();
            base.CaptureAppliedSnapshot();
        }

        private void CaptureVideoCaptureCheapSettingsAppliedSnapshot()
        {
            EnsureSourceSettings();
            _appliedLoop = _sourceSettings.Loop;
        }
    }
}
