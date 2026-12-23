using System;
using System.Threading;
using System.Threading.Tasks;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.Extensions.SourceToMat;
using OpenCVForUnity.Extensions.SourceToMat.Options;
using OpenCVForUnity.UnityIntegration.Helper.SourceToMat.Grabbers;
using OpenCVForUnity.UnityIntegration.Helper.SourceToMat.Options;
using UnityEngine.Video;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat
{
    /// <summary>
    /// Unity <c>VideoPlayer</c>-backed <see cref="MatSourceBase"/> that implements <see cref="IUnityVideoFileMatSource"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <see cref="RequestedVideoFilePath"/> is forwarded to the grabber as
    /// <see cref="UnityVideoPlayerFrameGrabber.VideoFilePath"/> during open.
    /// <see cref="UnityVideoPlayerToMatHelper"/> resolves relative paths through
    /// <see cref="SourceToMatUnityPath.ResolveVideoPlayerPath"/> before setting this property.
    /// Direct <see cref="InitializeAsync"/> callers must resolve paths themselves or supply an absolute URI.
    /// </para>
    /// </remarks>
    public sealed class UnityVideoPlayerMatSource : MatSourceBase, IUnityVideoFileMatSource
    {
        private readonly UnityVideoPlayerFrameGrabber _videoGrabber;

        /// <summary>
        /// Initializes a new instance of the <see cref="UnityVideoPlayerMatSource"/> class.
        /// </summary>
        /// <param name="grabber">The Unity video player grabber.</param>
        public UnityVideoPlayerMatSource(UnityVideoPlayerFrameGrabber grabber)
            : base(grabber, orientationCorrector: null)
        {
            _videoGrabber = grabber ?? throw new ArgumentNullException(nameof(grabber));
            _videoGrabber.ErrorOccurred += OnGrabberError;
        }

        // Public Properties
        /// <inheritdoc/>
        public VideoPlayer SourceVideoPlayer
        {
            get => _videoGrabber.SourceVideoPlayer;
            set => _videoGrabber.SourceVideoPlayer = value;
        }

        /// <summary>
        /// Gets or sets the video URL or path forwarded to the grabber at open.
        /// </summary>
        /// <remarks>
        /// When set from <see cref="UnityVideoPlayerToMatHelper"/>, values are already resolved by
        /// <see cref="SourceToMatUnityPath.ResolveVideoPlayerPath"/>. Relative <c>StreamingAssets</c> inputs must
        /// be resolved before direct <see cref="InitializeAsync"/> use.
        /// </remarks>
        public string RequestedVideoFilePath { get; set; } = string.Empty;

        /// <inheritdoc/>
        public bool Loop
        {
            get => _videoGrabber.Loop;
            set => _videoGrabber.Loop = value;
        }

        /// <inheritdoc/>
        public float FPS => _videoGrabber.FPS;

        /// <inheritdoc/>
        public float FramePosRatio
        {
            get => _videoGrabber.FramePosRatio;
            set => _videoGrabber.FramePosRatio = value;
        }

        /// <inheritdoc/>
        public int FrameIndex
        {
            get => _videoGrabber.FrameIndex;
            set => _videoGrabber.FrameIndex = value;
        }

        /// <inheritdoc/>
        public int FrameCount => _videoGrabber.FrameCount;

        // Public Methods
        /// <summary>
        /// Initializes the source using one-shot video file open options projected onto
        /// <see cref="RequestedVideoFilePath"/> and <see cref="Loop"/>.
        /// </summary>
        /// <param name="options">Video file open options to project before initialization.</param>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>A task that completes when initialization finishes.</returns>
        public Task InitializeAsync(VideoFileOpenOptions options, CancellationToken cancellationToken = default)
        {
            if (options != null)
            {
                SourceToMatOpenOptionsProjection.Apply(options, this);
            }

            return InitializeAsync(cancellationToken);
        }

        /// <summary>
        /// Initializes the source using one-shot Unity video player open options projected onto
        /// <see cref="SourceVideoPlayer"/>, <see cref="RequestedVideoFilePath"/>, and <see cref="Loop"/>.
        /// </summary>
        /// <param name="options">Unity video player open options to project before initialization.</param>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>A task that completes when initialization finishes.</returns>
        public Task InitializeAsync(UnityVideoPlayerOpenOptions options, CancellationToken cancellationToken = default)
        {
            if (options != null)
            {
                SourceVideoPlayer = options.VideoPlayer;
                RequestedVideoFilePath = options.VideoFilePath;
                Loop = options.Loop;
            }

            return InitializeAsync(cancellationToken);
        }

        /// <inheritdoc/>
        public override async Task PlayAsync(CancellationToken cancellationToken = default)
        {
            if (IsInitializing)
            {
                await base.PlayAsync(cancellationToken);
                return;
            }

            if (State == MatSourceState.Playing)
            {
                cancellationToken.ThrowIfCancellationRequested();
                await _videoGrabber.BeginPlaybackAsync(cancellationToken);
                return;
            }

            bool startFromReady = State == MatSourceState.Ready;
            bool resumeFromPause = State == MatSourceState.Paused;
            await base.PlayAsync(cancellationToken);

            if (startFromReady)
            {
                _videoGrabber.SeekToStart();
                _videoGrabber.ClearEndReached();
                await _videoGrabber.BeginPlaybackAsync(cancellationToken);
            }
            else if (resumeFromPause)
            {
                await _videoGrabber.BeginPlaybackAsync(cancellationToken);
            }
        }

        /// <inheritdoc/>
        public override async Task PauseAsync(CancellationToken cancellationToken = default)
        {
            if (IsInitializing)
            {
                await base.PauseAsync(cancellationToken);
                return;
            }

            await base.PauseAsync(cancellationToken);
            await _videoGrabber.PausePlaybackAsync(cancellationToken);
        }

        /// <inheritdoc/>
        public override async Task StopAsync(CancellationToken cancellationToken = default)
        {
            if (IsInitializing)
            {
                await base.StopAsync(cancellationToken);
                return;
            }

            await base.StopAsync(cancellationToken);
            await _videoGrabber.StopPlaybackAsync(cancellationToken);
        }

        /// <inheritdoc/>
        public override void Tick(float deltaTime)
        {
            base.Tick(deltaTime);

            if (IsPlaying && _videoGrabber.HasReachedEndWithoutLoop)
            {
                StopPlayingCore();
            }
        }

        /// <inheritdoc/>
        protected override void SyncGrabberBeforeOpen()
        {
            _videoGrabber.SourceVideoPlayer = SourceVideoPlayer;
            _videoGrabber.VideoFilePath = RequestedVideoFilePath;
            _videoGrabber.Loop = Loop;
        }

        /// <inheritdoc/>
        protected override SourceToMatColorFormat InferGrabberColorFormat(Mat workingMat)
        {
            return SourceToMatColorFormat.RGBA;
        }

        // Private Methods
        private void OnGrabberError(SourceToMatErrorCode errorCode, string message)
        {
            RaiseError(errorCode, message);
        }
    }
}
