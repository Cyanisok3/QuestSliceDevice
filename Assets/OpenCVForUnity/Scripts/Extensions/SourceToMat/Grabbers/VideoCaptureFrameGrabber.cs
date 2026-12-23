using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.VideoioModule;

namespace OpenCVForUnity.Extensions.SourceToMat.Grabbers
{
    /// <summary>
    /// OpenCV <see cref="VideoCapture"/>-based <see cref="IFrameGrabber"/> for video files.
    /// Returns a new frame from <see cref="TryGrab"/> only when the source advances at the video frame rate.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Cross-platform video format:</b> Whether OpenCV <see cref="VideoCapture"/> can open a file depends on the
    /// <c>Videoio</c> backend used on each platform (see <see cref="ApiPreference"/>).
    /// On Windows and macOS, formats such as MP4/H.264 often work when the active backend supports them;
    /// playback and seek behavior may vary by environment.
    /// On browser/WASM hosts and mobile (Android/iOS), formats other than MJPEG are typically unavailable.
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
    /// <b>Loop-off end-of-stream:</b> When <see cref="Loop"/> is <see langword="false"/>, reaching the end of the
    /// stream sets <see cref="HasReachedEndWithoutLoop"/> to <see langword="true"/>, holds the last displayed frame
    /// (does not seek to the start), and subsequent <see cref="TryGrab"/> calls return <see langword="false"/> until
    /// playback is restarted (for example via <see cref="SeekToStart"/> and <see cref="ClearEndReached"/>).
    /// </para>
    /// </remarks>
    public sealed class VideoCaptureFrameGrabber : IFrameGrabber, IFrameGrabberLayoutFrame, IFrameGrabberOpenState, ISourceToMatErrorSource
    {
        private enum PositionReportingMode
        {
            Frame,
            Ratio,
            Unavailable,
        }

        private const double DEFAULT_FPS_WHEN_UNKNOWN = 10.0;
        private const float MAX_PACING_DELTA_FRAME_MULTIPLIER = 3f;
        private const double PROBE_SEEK_RATIO = 0.25d;
        private const double END_OF_STREAM_RATIO_THRESHOLD = 0.99d;
        private static readonly TimeSpan READER_THREAD_EXIT_TIMEOUT = TimeSpan.FromSeconds(1d);

        private readonly object _captureLock = new object();

        private VideoCapture _videoCapture;
        private Mat _frameMat;
        private Mat _readBuffer;
        private FPSThrottle _fpsThrottle;
        private Stopwatch _tryGrabStopwatch;
        private bool _isOpen;
        private volatile bool _hasReachedEndWithoutLoop;
        private bool _hasUnreportedFrame;
        private float _fps;
        private PositionReportingMode _positionReportingMode = PositionReportingMode.Unavailable;
        private int _cachedFrameCount = -1;

#if !UNITY_WEBGL || UNITY_EDITOR
        private Thread _readerThread;
        private CancellationTokenSource _readerCts;
        private ManualResetEventSlim _readRequested;
        private ManualResetEventSlim _frameReady;
        private volatile bool _readerPaused;
#endif

        /// <summary>
        /// Initializes a new instance of the <see cref="VideoCaptureFrameGrabber"/> class.
        /// </summary>
        public VideoCaptureFrameGrabber()
        {
#if UNITY_VISIONOS && !UNITY_EDITOR
            // Use the built-in Motion JPEG backend on visionOS to avoid AVFoundation
            // lifetime conflicts with Unity VideoPlayer.
            ApiPreference = Videoio.CAP_OPENCV_MJPEG;
#else
            ApiPreference = Videoio.CAP_ANY;
#endif
        }

        // Public Properties
        /// <summary>
        /// Gets or sets the video file path. Must be an absolute or host-resolved path before <see cref="OpenAsync"/>.
        /// </summary>
        public string VideoFilePath { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets whether playback loops after the last frame.
        /// </summary>
        public bool Loop { get; set; }

        /// <summary>
        /// Gets or sets the OpenCV <see cref="Videoio"/> API preference used when opening the capture.
        /// </summary>
        public int ApiPreference { get; set; }

        /// <inheritdoc/>
        public bool IsOpen => _isOpen;

        /// <summary>
        /// Gets whether the stream reached the end while <see cref="Loop"/> is <see langword="false"/>.
        /// </summary>
        public bool HasReachedEndWithoutLoop => _hasReachedEndWithoutLoop;

        /// <summary>
        /// Gets the effective frame rate in frames per second reported by the capture.
        /// </summary>
        public float FPS => _fps;

        /// <summary>
        /// Gets whether position reporting and seek were verified during <see cref="OpenAsync"/>.
        /// </summary>
        public bool SupportsPositionReporting => _positionReportingMode != PositionReportingMode.Unavailable;

        /// <summary>
        /// Gets or sets the current frame position as a ratio from 0.0 to 1.0.
        /// The getter and setter follow the position axis selected by the open-time capability probe
        /// (<c>CAP_PROP_POS_FRAMES</c> / <c>CAP_PROP_FRAME_COUNT</c> or <c>CAP_PROP_POS_AVI_RATIO</c>).
        /// </summary>
        public float FramePosRatio
        {
            get
            {
                lock (_captureLock)
                {
                    return GetFramePosRatioCore();
                }
            }
            set
            {
                SeekAndPrimeUnreportedFrame(() => SetFramePosRatioCore(value));
            }
        }

        /// <summary>
        /// Gets or sets the current frame index.
        /// When only ratio-based seek is available, the getter may derive an index from
        /// <see cref="FrameCount"/> and <see cref="FramePosRatio"/>, or return <c>-1</c> when unknown.
        /// </summary>
        public int FrameIndex
        {
            get
            {
                lock (_captureLock)
                {
                    return GetFrameIndexCore();
                }
            }
            set
            {
                SeekAndPrimeUnreportedFrame(() => SetFrameIndexCore(value));
            }
        }

        /// <summary>
        /// Gets the total frame count reported by the capture.
        /// Returns <c>0</c> when the count is unknown or the capture is closed.
        /// </summary>
        public int FrameCount
        {
            get
            {
                lock (_captureLock)
                {
                    return GetFrameCountCore();
                }
            }
        }

        // Public Events
        /// <inheritdoc/>
        public event Action<SourceToMatErrorCode, string> ErrorOccurred;

        // Public Methods
        /// <inheritdoc/>
        public Task OpenAsync(InitTimeoutBudget budget, CancellationToken cancellationToken = default)
        {
            if (budget == null)
            {
                throw new ArgumentNullException(nameof(budget));
            }

            cancellationToken.ThrowIfCancellationRequested();
            if (budget.IsExpired)
            {
                throw new OperationCanceledException();
            }

            CloseInternal();

            if (string.IsNullOrEmpty(VideoFilePath))
            {
                RaiseError(SourceToMatErrorCode.FILE_PATH_NOT_RESOLVED, VideoFilePath ?? string.Empty);
                return Task.CompletedTask;
            }

            if (!File.Exists(VideoFilePath))
            {
                RaiseError(SourceToMatErrorCode.VIDEO_FILE_NOT_EXIST, VideoFilePath);
                return Task.CompletedTask;
            }

            _videoCapture = new VideoCapture();
            _videoCapture.open(VideoFilePath, ApiPreference);

            if (!_videoCapture.isOpened())
            {
                RaiseError(SourceToMatErrorCode.VIDEO_FILE_CANT_OPEN, VideoFilePath);
                _videoCapture.Dispose();
                _videoCapture = null;
                return Task.CompletedTask;
            }

            _frameMat = new Mat();
            if (!_videoCapture.read(_frameMat) || _frameMat.empty())
            {
                RaiseError(SourceToMatErrorCode.VIDEO_FILE_CANT_OPEN, VideoFilePath);
                CloseInternal();
                return Task.CompletedTask;
            }

            lock (_captureLock)
            {
                ProbePositionCapabilities();
                if (!_videoCapture.read(_frameMat) || _frameMat.empty())
                {
                    RaiseError(SourceToMatErrorCode.VIDEO_FILE_CANT_OPEN, VideoFilePath);
                    CloseInternal();
                    return Task.CompletedTask;
                }
            }

            if (_positionReportingMode == PositionReportingMode.Unavailable)
            {
                LogPositionCapabilitiesWarning();
            }

            double reportedFps = _videoCapture.get(Videoio.CAP_PROP_FPS);
            _fps = (float)(reportedFps > 0d ? reportedFps : DEFAULT_FPS_WHEN_UNKNOWN);
            _fpsThrottle = new FPSThrottle(_fps);
            _tryGrabStopwatch = Stopwatch.StartNew();
            _hasReachedEndWithoutLoop = false;
            _hasUnreportedFrame = true;
            _isOpen = true;

#if !UNITY_WEBGL || UNITY_EDITOR
            StartReaderThread();
#endif

            return Task.CompletedTask;
        }

        /// <inheritdoc/>
        public Task CloseAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            CloseInternal();
            return Task.CompletedTask;
        }

        /// <inheritdoc/>
        public bool TryGrab(out Mat frame)
        {
            frame = null;

            if (!_isOpen || _hasReachedEndWithoutLoop)
            {
                return false;
            }

            if (_hasUnreportedFrame && _frameMat != null && !_frameMat.IsDisposed && !_frameMat.empty())
            {
                _hasUnreportedFrame = false;
                frame = _frameMat;
                _tryGrabStopwatch?.Restart();
                return true;
            }

            float deltaTime = GetDeltaTimeSeconds();

#if UNITY_WEBGL && !UNITY_EDITOR
            bool frameUpdated = false;

            if (_fpsThrottle.Update(deltaTime, () => frameUpdated = ReadNextFrame()))
            {
                if (frameUpdated && _frameMat != null && !_frameMat.IsDisposed && !_frameMat.empty())
                {
                    frame = _frameMat;
                    return true;
                }
            }

            return false;
#else
            if (!_fpsThrottle.Update(deltaTime, () => { }))
            {
                return false;
            }

            if (_frameReady == null || !_frameReady.IsSet)
            {
                return false;
            }

            if (_readBuffer == null || _readBuffer.IsDisposed || _readBuffer.empty())
            {
                return false;
            }

            _readBuffer.copyTo(_frameMat);
            _frameReady.Reset();
            _readRequested.Set();
            frame = _frameMat;
            return true;
#endif
        }

        /// <inheritdoc/>
        public bool TryGetLayoutFrame(out Mat frame)
        {
            frame = null;

            if (!_isOpen)
            {
                return false;
            }

            lock (_captureLock)
            {
                if (_videoCapture == null || _videoCapture.IsDisposed
                    || _frameMat == null || _frameMat.IsDisposed || _frameMat.empty())
                {
                    return false;
                }

                frame = _frameMat;
                return true;
            }
        }

        /// <summary>
        /// Seeks playback to the first frame.
        /// </summary>
        public void SeekToStart()
        {
            SeekAndPrimeUnreportedFrame(TrySeekToStartCore);
        }

        /// <summary>
        /// Clears the end-of-stream flag set when <see cref="Loop"/> is <see langword="false"/>.
        /// </summary>
        public void ClearEndReached()
        {
            _hasReachedEndWithoutLoop = false;
        }

        /// <summary>
        /// Pauses playback pacing and background frame reads while the host source is paused or stopped.
        /// </summary>
        public void PausePlayback()
        {
            if (_fpsThrottle != null)
            {
                _fpsThrottle.IsPaused = true;
            }

#if !UNITY_WEBGL || UNITY_EDITOR
            PauseReaderForSeek();
#endif
        }

        /// <summary>
        /// Resumes playback pacing after pause or stop.
        /// Resets the FPS timer and delta-time stopwatch so paused wall time does not advance the stream.
        /// Does not signal the reader thread; use after <see cref="SeekToStart"/> / seek paths that already resumed the reader.
        /// </summary>
        public void ResumePlaybackPacing()
        {
            if (_fpsThrottle != null)
            {
                _fpsThrottle.IsPaused = false;
            }

            _tryGrabStopwatch?.Restart();
        }

        /// <summary>
        /// Resumes playback pacing and background frame reads after pause.
        /// Resets the FPS timer and delta-time stopwatch so paused wall time does not advance the stream.
        /// </summary>
        public void ResumePlayback()
        {
            ResumePlaybackPacing();

#if !UNITY_WEBGL || UNITY_EDITOR
            ResumeReaderAfterSeek();
#endif
        }

        /// <summary>
        /// Releases native capture resources.
        /// </summary>
        /// <remarks>
        /// Browser/WebAssembly player builds do not start a reader thread; this method does not join a background thread.
        /// On Editor and other multi-threaded players, close joins the reader thread. That join is compiled out of
        /// WebGL player builds. Do not copy that join onto WebGL product teardown; use
        /// <see cref="IAsyncDisposable.DisposeAsync"/> on <see cref="IMatSource"/> instead.
        /// </remarks>
        public void Dispose()
        {
            CloseInternal();
        }

        // Private Methods
#if !UNITY_WEBGL || UNITY_EDITOR
        private void StartReaderThread()
        {
            _readBuffer = new Mat();
            _readRequested = new ManualResetEventSlim(false);
            _frameReady = new ManualResetEventSlim(false);
            _readerPaused = false;
            _readerCts = new CancellationTokenSource();
            _readerThread = new Thread(ReaderLoop)
            {
                IsBackground = true,
                Name = "VideoCaptureFrameGrabber-Reader",
            };
            _readerThread.Start();
            _readRequested.Set();
        }

        private void ReaderLoop()
        {
            CancellationToken cancellationToken = _readerCts.Token;

            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    if (!_readRequested.Wait(Timeout.Infinite, cancellationToken))
                    {
                        continue;
                    }
                }
                catch (OperationCanceledException)
                {
                    break;
                }

                if (cancellationToken.IsCancellationRequested)
                {
                    break;
                }

                _readRequested.Reset();

                if (!_readerPaused && ReadNextFrameInto(_readBuffer))
                {
                    _frameReady.Set();
                }
            }
        }

        private void PauseReaderForSeek()
        {
            _readerPaused = true;
            _frameReady?.Reset();
            _readRequested?.Reset();
        }

        private void ResumeReaderAfterSeek()
        {
            _readerPaused = false;
            _frameReady?.Reset();
            _readRequested?.Set();
        }

        /// <summary>
        /// Joins the background reader thread, yielding until the thread exits or <paramref name="timeout"/> elapses.
        /// </summary>
        /// <remarks>
        /// Compiled only when a reader thread exists (<c>!UNITY_WEBGL || UNITY_EDITOR</c>).
        /// WebGL player builds have no reader thread and never call this method.
        /// The yield keeps <see cref="CloseInternal"/> synchronous on Editor and standalone players.
        /// Do not add this pattern to WebGL product teardown; use
        /// <see cref="IAsyncDisposable.DisposeAsync"/> on <see cref="IMatSource"/> instead.
        /// </remarks>
        private static bool TryWaitForReaderThreadUntilExitOrTimeout(Thread thread, TimeSpan timeout)
        {
            if (thread == null || !thread.IsAlive)
            {
                return true;
            }

            Stopwatch stopwatch = Stopwatch.StartNew();

            while (thread.IsAlive)
            {
                if (stopwatch.Elapsed >= timeout)
                {
                    return false;
                }

                Task.Yield().GetAwaiter().GetResult();
            }

            return true;
        }

        private void StopReaderThread()
        {
            if (_readerThread == null)
            {
                return;
            }

            _readerCts?.Cancel();
            _readRequested?.Set();
            TryWaitForReaderThreadUntilExitOrTimeout(_readerThread, READER_THREAD_EXIT_TIMEOUT);

            _readerCts?.Dispose();
            _readerCts = null;
            _readRequested?.Dispose();
            _readRequested = null;
            _frameReady?.Dispose();
            _frameReady = null;
            _readerThread = null;
            _readerPaused = false;
        }
#endif

        private void SeekAndPrimeUnreportedFrame(Action seekAction)
        {
#if !UNITY_WEBGL || UNITY_EDITOR
            PauseReaderForSeek();
#endif

            lock (_captureLock)
            {
                if (_videoCapture == null || _videoCapture.IsDisposed)
                {
                    return;
                }

                seekAction();

                if (_frameMat == null || _frameMat.IsDisposed)
                {
                    _frameMat = new Mat();
                }

                _videoCapture.read(_frameMat);
            }

            _hasReachedEndWithoutLoop = false;
            _hasUnreportedFrame = _frameMat != null && !_frameMat.IsDisposed && !_frameMat.empty();
            _fpsThrottle?.Reset();
            _tryGrabStopwatch?.Restart();

#if !UNITY_WEBGL || UNITY_EDITOR
            ResumeReaderAfterSeek();
#endif
        }

        private bool ReadNextFrame()
        {
            return ReadNextFrameInto(_frameMat);
        }

        private bool ReadNextFrameInto(Mat destination)
        {
            lock (_captureLock)
            {
                if (_videoCapture == null || _videoCapture.IsDisposed || destination == null || destination.IsDisposed)
                {
                    return false;
                }

                if (IsAtEndByMetadata())
                {
                    return HandleEndOfStream(destination);
                }

                if (!_videoCapture.read(destination) || destination.empty())
                {
                    return HandleEndOfStream(destination);
                }

                return true;
            }
        }

        private void ProbePositionCapabilities()
        {
            _positionReportingMode = PositionReportingMode.Unavailable;
            _cachedFrameCount = -1;

            if (_videoCapture == null || _videoCapture.IsDisposed)
            {
                return;
            }

            double frameCount = _videoCapture.get(Videoio.CAP_PROP_FRAME_COUNT);
            if (frameCount > 0d)
            {
                _cachedFrameCount = (int)frameCount;
            }

            using Mat probeMat = new Mat();
            bool frameSeekVerified = _cachedFrameCount > 1 && TryVerifyFrameSeek(probeMat);
            bool ratioSeekVerified = !frameSeekVerified && TryVerifyRatioSeek(probeMat);

            if (frameSeekVerified)
            {
                _positionReportingMode = PositionReportingMode.Frame;
            }
            else if (ratioSeekVerified)
            {
                _positionReportingMode = PositionReportingMode.Ratio;
            }

            TrySeekToStartCore();
        }

        private bool TryVerifyRatioSeek(Mat probeMat)
        {
            TrySeekToStartCore();

            double ratioBefore = _videoCapture.get(Videoio.CAP_PROP_POS_AVI_RATIO);
            _videoCapture.set(Videoio.CAP_PROP_POS_AVI_RATIO, PROBE_SEEK_RATIO);
            _videoCapture.read(probeMat);

            if (probeMat.empty())
            {
                TrySeekToStartCore();
                return false;
            }

            double ratioAfter = _videoCapture.get(Videoio.CAP_PROP_POS_AVI_RATIO);
            bool ratioMoved = ratioAfter >= PROBE_SEEK_RATIO * 0.5d
                && ratioAfter <= 1d
                && Math.Abs(ratioAfter - ratioBefore) > 0.01d;

            TrySeekToStartCore();
            return ratioMoved;
        }

        private bool TryVerifyFrameSeek(Mat probeMat)
        {
            TrySeekToStartCore();

            int targetIndex = Math.Min(5, _cachedFrameCount - 1);
            if (targetIndex <= 0)
            {
                return false;
            }

            double frameIndexBefore = _videoCapture.get(Videoio.CAP_PROP_POS_FRAMES);
            _videoCapture.set(Videoio.CAP_PROP_POS_FRAMES, targetIndex);
            _videoCapture.read(probeMat);

            if (probeMat.empty())
            {
                TrySeekToStartCore();
                return false;
            }

            double frameIndexAfter = _videoCapture.get(Videoio.CAP_PROP_POS_FRAMES);
            bool frameMoved = frameIndexAfter >= 0d
                && frameIndexAfter > frameIndexBefore
                && frameIndexAfter >= targetIndex * 0.5d;

            TrySeekToStartCore();
            return frameMoved;
        }

        private void LogPositionCapabilitiesWarning()
        {
            double frameCount = _videoCapture != null && !_videoCapture.IsDisposed
                ? _videoCapture.get(Videoio.CAP_PROP_FRAME_COUNT)
                : -1d;
            double posFrames = _videoCapture != null && !_videoCapture.IsDisposed
                ? _videoCapture.get(Videoio.CAP_PROP_POS_FRAMES)
                : -1d;
            double ratio = _videoCapture != null && !_videoCapture.IsDisposed
                ? _videoCapture.get(Videoio.CAP_PROP_POS_AVI_RATIO)
                : -1d;

            EngineLog.LogWarning(
                $"[VideoCaptureFrameGrabber] Video position metadata and seek are unavailable for '{VideoFilePath}'. "
                + $"frameCount={frameCount}, posFrames={posFrames}, ratio={ratio}. "
                + "FrameIndex/seek UI may not work. For reliable seek on constrained platforms, use a host integration based on the platform video player.");
        }

        private float GetFramePosRatioCore()
        {
            if (_videoCapture == null || _videoCapture.IsDisposed)
            {
                return 0f;
            }

            switch (_positionReportingMode)
            {
                case PositionReportingMode.Ratio:
                    return GetRatioPositionCore();
                case PositionReportingMode.Frame:
                    return GetFramePosRatioFromFrameMode();
                default:
                    return 0f;
            }
        }

        private float GetFramePosRatioFromFrameMode()
        {
            double frameCount = GetEffectiveFrameCount();
            if (frameCount <= 0d)
            {
                return 0f;
            }

            double frameIndex = _videoCapture.get(Videoio.CAP_PROP_POS_FRAMES);
            if (frameIndex < 0d)
            {
                return 0f;
            }

            return (float)(frameIndex / frameCount);
        }

        private void SetFramePosRatioCore(float value)
        {
            if (_videoCapture == null || _videoCapture.IsDisposed)
            {
                return;
            }

            float ratio = Math.Clamp(value, 0f, 1f);

            switch (_positionReportingMode)
            {
                case PositionReportingMode.Ratio:
                    TrySeekByRatio(ratio);
                    break;
                case PositionReportingMode.Frame:
                    TrySeekByFrameIndexFromRatio(ratio);
                    break;
            }
        }

        private int GetFrameIndexCore()
        {
            if (_videoCapture == null || _videoCapture.IsDisposed)
            {
                return 0;
            }

            switch (_positionReportingMode)
            {
                case PositionReportingMode.Frame:
                    return GetFrameIndexFromFrameMode();
                case PositionReportingMode.Ratio:
                    return GetFrameIndexFromRatioMode();
                default:
                    return -1;
            }
        }

        private int GetFrameIndexFromFrameMode()
        {
            double frameIndex = _videoCapture.get(Videoio.CAP_PROP_POS_FRAMES);
            return frameIndex < 0d ? -1 : (int)frameIndex;
        }

        private int GetFrameIndexFromRatioMode()
        {
            double frameCount = GetEffectiveFrameCount();
            if (frameCount <= 0d)
            {
                return -1;
            }

            double ratio = GetRatioPositionCore();
            return (int)(ratio * frameCount);
        }

        private void SetFrameIndexCore(int value)
        {
            if (_videoCapture == null || _videoCapture.IsDisposed)
            {
                return;
            }

            switch (_positionReportingMode)
            {
                case PositionReportingMode.Frame:
                    TrySeekByFrameIndex(value);
                    break;
                case PositionReportingMode.Ratio:
                    TrySeekByFrameIndexUsingRatioMode(value);
                    break;
            }
        }

        private void TrySeekByFrameIndexUsingRatioMode(int value)
        {
            double frameCount = GetEffectiveFrameCount();
            if (frameCount <= 0d)
            {
                return;
            }

            float ratio = (float)((double)Math.Clamp(value, 0, (int)frameCount - 1) / frameCount);
            TrySeekByRatio(ratio);
        }

        private int GetFrameCountCore()
        {
            if (_videoCapture == null || _videoCapture.IsDisposed)
            {
                return 0;
            }

            if (_cachedFrameCount > 0)
            {
                return _cachedFrameCount;
            }

            double frameCount = _videoCapture.get(Videoio.CAP_PROP_FRAME_COUNT);
            return frameCount > 0d ? (int)frameCount : 0;
        }

        private double GetEffectiveFrameCount()
        {
            if (_cachedFrameCount > 0)
            {
                return _cachedFrameCount;
            }

            if (_videoCapture == null || _videoCapture.IsDisposed)
            {
                return 0d;
            }

            double frameCount = _videoCapture.get(Videoio.CAP_PROP_FRAME_COUNT);
            return frameCount > 0d ? frameCount : 0d;
        }

        private float GetRatioPositionCore()
        {
            double ratio = _videoCapture.get(Videoio.CAP_PROP_POS_AVI_RATIO);
            if (ratio < 0d || ratio > 1d)
            {
                return 0f;
            }

            return (float)ratio;
        }

        private void TrySeekByRatio(double ratio)
        {
            double clampedRatio = Math.Clamp(ratio, 0d, 1d);
            if (!_videoCapture.set(Videoio.CAP_PROP_POS_AVI_RATIO, clampedRatio))
            {
                TrySeekByFrameIndexFromRatio((float)clampedRatio);
            }
        }

        private void TrySeekByFrameIndexFromRatio(float ratio)
        {
            double frameCount = GetEffectiveFrameCount();
            if (frameCount <= 0d)
            {
                return;
            }

            int frameIndex = (int)(ratio * frameCount);
            if (frameIndex >= (int)frameCount)
            {
                frameIndex = (int)frameCount - 1;
            }

            TrySeekByFrameIndex(frameIndex);
        }

        private void TrySeekByFrameIndex(int frameIndex)
        {
            double frameCount = GetEffectiveFrameCount();
            if (frameCount <= 0d)
            {
                return;
            }

            int index = Math.Clamp(frameIndex, 0, (int)frameCount - 1);
            if (!_videoCapture.set(Videoio.CAP_PROP_POS_FRAMES, index))
            {
                float ratio = (float)((double)index / frameCount);
                _videoCapture.set(Videoio.CAP_PROP_POS_AVI_RATIO, ratio);
            }
        }

        private void TrySeekToStartCore()
        {
            if (_videoCapture == null || _videoCapture.IsDisposed)
            {
                return;
            }

            switch (_positionReportingMode)
            {
                case PositionReportingMode.Ratio:
                    if (!_videoCapture.set(Videoio.CAP_PROP_POS_AVI_RATIO, 0d))
                    {
                        _videoCapture.set(Videoio.CAP_PROP_POS_FRAMES, 0);
                    }

                    break;
                case PositionReportingMode.Frame:
                    if (!_videoCapture.set(Videoio.CAP_PROP_POS_FRAMES, 0))
                    {
                        _videoCapture.set(Videoio.CAP_PROP_POS_AVI_RATIO, 0d);
                    }

                    break;
                default:
                    if (!_videoCapture.set(Videoio.CAP_PROP_POS_FRAMES, 0))
                    {
                        _videoCapture.set(Videoio.CAP_PROP_POS_AVI_RATIO, 0d);
                    }

                    break;
            }
        }

        private bool IsAtEndByMetadata()
        {
            switch (_positionReportingMode)
            {
                case PositionReportingMode.Frame:
                    return IsAtEndByFrameMetadata();
                case PositionReportingMode.Ratio:
                    return IsAtEndByRatioMetadata();
                default:
                    return false;
            }
        }

        private bool IsAtEndByFrameMetadata()
        {
            double frameCount = GetEffectiveFrameCount();
            if (frameCount <= 0d)
            {
                return false;
            }

            double currentFrame = _videoCapture.get(Videoio.CAP_PROP_POS_FRAMES);
            return currentFrame >= frameCount;
        }

        private bool IsAtEndByRatioMetadata()
        {
            double ratio = _videoCapture.get(Videoio.CAP_PROP_POS_AVI_RATIO);
            return ratio >= END_OF_STREAM_RATIO_THRESHOLD;
        }

        private bool HandleEndOfStream(Mat destination)
        {
            if (Loop)
            {
                TrySeekToStartCore();
                if (!_videoCapture.read(destination) || destination.empty())
                {
                    return false;
                }

                return true;
            }

            _hasReachedEndWithoutLoop = true;
            return false;
        }

        private float GetDeltaTimeSeconds()
        {
            if (_tryGrabStopwatch == null)
            {
                return 0f;
            }

            float deltaTime = _tryGrabStopwatch.ElapsedTicks / (float)Stopwatch.Frequency;
            _tryGrabStopwatch.Restart();

            if (_fps > 0f)
            {
                float maxDeltaTime = MAX_PACING_DELTA_FRAME_MULTIPLIER / _fps;
                if (deltaTime > maxDeltaTime)
                {
                    deltaTime = maxDeltaTime;
                }
            }

            return deltaTime;
        }

        private void CloseInternal()
        {
#if !UNITY_WEBGL || UNITY_EDITOR
            StopReaderThread();
#endif

            lock (_captureLock)
            {
                _videoCapture?.Dispose();
                _videoCapture = null;
            }

            _frameMat?.Dispose();
            _frameMat = null;
            _readBuffer?.Dispose();
            _readBuffer = null;
            _fpsThrottle = null;
            _tryGrabStopwatch = null;
            _fps = 0f;
            _isOpen = false;
            _hasReachedEndWithoutLoop = false;
            _hasUnreportedFrame = false;
            _positionReportingMode = PositionReportingMode.Unavailable;
            _cachedFrameCount = -1;
        }

        private void RaiseError(SourceToMatErrorCode errorCode, string message)
        {
            ErrorOccurred?.Invoke(errorCode, message);
        }
    }
}
