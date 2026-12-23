using System;
using System.Threading;
using System.Threading.Tasks;
using OpenCVForUnity.Extensions.SourceToMat.Grabbers;
using OpenCVForUnity.Extensions.SourceToMat.Options;

namespace OpenCVForUnity.Extensions.SourceToMat
{
    /// <summary>
    /// OpenCV <c>VideoCapture</c>-backed <see cref="MatSourceBase"/> that implements <see cref="IVideoCaptureMatSource"/>.
    /// </summary>
    /// <remarks>
    /// <c>ConfigureAwait(false)</c> is used only after <see cref="MatSourceBase.PlayAsync"/>,
    /// <see cref="MatSourceBase.PauseAsync"/>, and <see cref="MatSourceBase.StopAsync"/> complete
    /// (post-restore playback-state chain). It is not used before grabber open/close on initialization paths.
    /// </remarks>
    public sealed class VideoCaptureMatSource : MatSourceBase, IVideoCaptureMatSource
    {
        private readonly VideoCaptureFrameGrabber _videoGrabber;

        /// <summary>
        /// Initializes a new instance of the <see cref="VideoCaptureMatSource"/> class.
        /// </summary>
        /// <param name="grabber">The OpenCV video capture grabber.</param>
        /// <param name="orientationCorrector">Optional orientation corrector.</param>
        public VideoCaptureMatSource(VideoCaptureFrameGrabber grabber, IFrameOrientationCorrector orientationCorrector = null)
            : base(grabber, orientationCorrector)
        {
            _videoGrabber = grabber ?? throw new ArgumentNullException(nameof(grabber));
            _videoGrabber.ErrorOccurred += OnGrabberError;
        }

        // Public Properties
        /// <inheritdoc/>
        public string RequestedVideoFilePath { get; set; } = string.Empty;

        /// <inheritdoc/>
        public bool Loop
        {
            get { return _videoGrabber.Loop; }
            set { _videoGrabber.Loop = value; }
        }

        /// <inheritdoc/>
        public int ApiPreference => _videoGrabber.ApiPreference;

        /// <inheritdoc/>
        public float FPS => _videoGrabber.FPS;

        /// <inheritdoc/>
        public float FramePosRatio
        {
            get { return _videoGrabber.FramePosRatio; }
            set { _videoGrabber.FramePosRatio = value; }
        }

        /// <inheritdoc/>
        public int FrameIndex
        {
            get { return _videoGrabber.FrameIndex; }
            set { _videoGrabber.FrameIndex = value; }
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
        /// Initializes the source using one-shot video capture open options projected onto
        /// <see cref="RequestedVideoFilePath"/>, <see cref="Loop"/>, and <see cref="ApiPreference"/>.
        /// </summary>
        /// <param name="options">Video capture open options to project before initialization.</param>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>A task that completes when initialization finishes.</returns>
        public Task InitializeAsync(VideoCaptureOpenOptions options, CancellationToken cancellationToken = default)
        {
            if (options != null)
            {
                SourceToMatOpenOptionsProjection.Apply(options, this);
            }

            return InitializeAsync(cancellationToken);
        }

        /// <inheritdoc/>
        public override async Task PlayAsync(CancellationToken cancellationToken = default)
        {
            if (IsInitializing)
            {
                await base.PlayAsync(cancellationToken).ConfigureAwait(false);
                return;
            }

            bool seekToStart = State == MatSourceState.Ready;
            bool resumeFromPause = State == MatSourceState.Paused;
            await base.PlayAsync(cancellationToken).ConfigureAwait(false);

            if (seekToStart)
            {
                _videoGrabber.SeekToStart();
                _videoGrabber.ClearEndReached();
                _videoGrabber.ResumePlaybackPacing();
            }
            else if (resumeFromPause)
            {
                _videoGrabber.ResumePlayback();
            }
        }

        /// <inheritdoc/>
        public override async Task PauseAsync(CancellationToken cancellationToken = default)
        {
            if (IsInitializing)
            {
                await base.PauseAsync(cancellationToken).ConfigureAwait(false);
                return;
            }

            await base.PauseAsync(cancellationToken).ConfigureAwait(false);
            _videoGrabber.PausePlayback();
        }

        /// <inheritdoc/>
        public override async Task StopAsync(CancellationToken cancellationToken = default)
        {
            if (IsInitializing)
            {
                await base.StopAsync(cancellationToken).ConfigureAwait(false);
                return;
            }

            await base.StopAsync(cancellationToken).ConfigureAwait(false);
            _videoGrabber.PausePlayback();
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
            _videoGrabber.VideoFilePath = RequestedVideoFilePath;
        }

        // Internal Methods
        /// <summary>
        /// Applies the OpenCV Videoio API preference from one-shot open options before the next open.
        /// </summary>
        /// <param name="apiPreference">The API preference value.</param>
        internal void ApplyApiPreferenceForOpen(int apiPreference)
        {
            _videoGrabber.ApiPreference = apiPreference;
        }

        // Private Methods
        private void OnGrabberError(SourceToMatErrorCode errorCode, string message)
        {
            RaiseError(errorCode, message);
        }
    }
}
