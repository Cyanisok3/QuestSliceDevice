using System;
using System.Threading;
using System.Threading.Tasks;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.Extensions.SourceToMat;
using OpenCVForUnity.Extensions.SourceToMat.Grabbers;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Video;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat.Grabbers
{
    /// <summary>
    /// Unity <see cref="VideoPlayer"/>-based <see cref="IFrameGrabber"/> for video files.
    /// Returns a new frame from <see cref="TryGrab"/> only when the player advances to a new frame.
    /// During playback, <see cref="TryGrab"/> also polls <see cref="VideoPlayer.frame"/> so frame delivery
    /// continues when <see cref="VideoPlayer.frameReady"/> events are not delivered.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Playback frame pipeline (hot path):
    /// </para>
    /// <list type="number">
    /// <item><description>
    /// <see cref="HandleFrameReady"/> or <see cref="TryBeginCaptureFromPlaybackPoll"/> calls
    /// <see cref="BeginCaptureForFrame"/> to issue a GPU readback for a new <see cref="VideoPlayer.frame"/> index.
    /// </description></item>
    /// <item><description>
    /// <see cref="OnAsyncReadbackComplete"/> stores the latest completed readback in
    /// <see cref="_asyncGpuReadbackRequest"/> and marks it ready to commit.
    /// </description></item>
    /// <item><description>
    /// <see cref="TryGrab"/> calls <see cref="TryCommitPendingCapture"/> at most once per tick to copy the
    /// latest completed frame into <see cref="_frameMat"/> and return it.
    /// </description></item>
    /// </list>
    /// <para>
    /// Frame-index dedup: at most one capture per video frame index is in flight, and a frame index is
    /// delivered at most once until playback wraps or seeks backward
    /// (<see cref="ResetDeliveryTrackingForPlaybackWrap"/>).
    /// <see cref="_readbackGeneration"/> invalidates in-flight readbacks on pause, stop, close, seek, and loop.
    /// </para>
    /// <para>
    /// <see cref="CloseAsync"/> stops playback and releases frame buffers but keeps the bound
    /// <see cref="VideoPlayer"/> component for reuse. A player created by this grabber is destroyed only from
    /// <see cref="Dispose"/>. Externally assigned players are never destroyed.
    /// </para>
    /// <para>
    /// <see cref="OpenAsync"/> uses <see cref="UnityVideoPlayerOpenWait"/> (Unity event + task waits) so Open
    /// suspends across player-loop frames after <c>ConfigureAwait(false)</c>. Pause/seek uses
    /// <see cref="UnityVideoPlayerOpenWait.WaitForPostPauseSettleAsync"/> (post-pause player-loop tick counts).
    /// Play-time first frame wait uses <see cref="UnityVideoPlayerOpenWait.WaitForFrameIndexAsync"/>.
    /// The Open body runs inside <see cref="SourceToMatSynchronizationContextScope"/>.
    /// </para>
    /// <para>
    /// Set <see cref="RequestedUseAsyncGPUReadback"/> before <see cref="OpenAsync"/> to request async GPU readback.
    /// Read <see cref="EffectiveUseAsyncGPUReadback"/> after open to observe the applied capture mode. When async
    /// readback is not requested or unsupported on the platform, synchronous render-texture copy is used instead.
    /// </para>
    /// <para>
    /// <b>Video file path:</b> <see cref="VideoFilePath"/> is assigned to <see cref="VideoPlayer.url"/> during
    /// <see cref="OpenAsync"/>. It must be a <c>VideoPlayer</c>-loadable URL or absolute path before open.
    /// <see cref="UnityVideoPlayerToMatHelper"/> resolves inspector and API paths through
    /// <see cref="SourceToMatUnityPath.ResolveVideoPlayerPath"/> before initialization; callers that use this grabber
    /// or <see cref="UnityVideoPlayerMatSource"/> directly must resolve paths the same way or supply an absolute URI.
    /// See <see cref="SourceToMatUnityPath.ResolveVideoPlayerPath"/> for WebGL <c>StreamingAssets</c> HTTP URL rules
    /// and the difference from OpenCV <see cref="SourceToMatUnityPath.ResolvePath"/>.
    /// </para>
    /// <para>
    /// <b>Loop-off end-of-stream:</b> When <see cref="Loop"/> is <see langword="false"/>, reaching the end of the
    /// stream sets <see cref="HasReachedEndWithoutLoop"/> to <see langword="true"/>, holds the last displayed frame
    /// (does not seek to the start), and subsequent <see cref="TryGrab"/> calls return <see langword="false"/> until
    /// playback is restarted (for example via <see cref="SeekToStart"/> and <see cref="ClearEndReached"/>).
    /// </para>
    /// </remarks>
    public sealed class UnityVideoPlayerFrameGrabber :
        IFrameGrabber,
        IFrameGrabberLayoutFrame,
        IFrameGrabberOpenState,
        ISourceToMatErrorSource,
        IUnityFrameGrabberPlayback
    {
        // Private Fields
        // Host / main-thread affinity
        private readonly GameObject _hostGameObject;
        private readonly int _mainThreadId;
        private readonly SynchronizationContext _mainThreadContext;

        // VideoPlayer and frame buffers
        private VideoPlayer _videoPlayer;
        private VideoPlayer _configuredSourceVideoPlayer;
        private RenderTexture _renderTexture;
        private Texture2D _texture2DBuffer;
        private Mat _frameMat;
        private bool _isOpen;
        private bool _ownsVideoPlayer;
        private bool _disposed;

        // Playback and delivery flags
        private bool _isPlaybackActive;
        private bool _hasUnreportedFrame; // Open/seek priming: returned once from TryGrab without a new capture
        private bool _hasPendingFrame; // A completed capture is waiting for TryCommitPendingCapture
        private bool _hasReachedEndWithoutLoop;

        // Frame-index tracking (monotonic during normal forward playback)
        private long _lastDeliveredFrameIndex = -1; // Last index committed via TryGrab
        private long _inFlightCaptureFrameIndex = -1; // Index currently being read back (blocks duplicate capture)
        private long _pendingCommitFrameIndex = -1; // Index attached to the pending completed readback
        private float _fps;
        private bool _loop = true;

        // AsyncGPU readback
        private bool _requestedUseAsyncGPUReadback = true;
        private bool _useAsyncGPUReadback;
        private volatile bool _isAsyncReadbackComplete;
        private AsyncGPUReadbackRequest _asyncGpuReadbackRequest;
        private int _readbackGeneration; // Bumped on pause/stop/close/seek/loop to drop stale callbacks

        // Open lifecycle
        private bool _isOpening;
        private volatile bool _openAbortedByVideoError;
        private UnityVideoPlayerOpenWait _openWait;

        /// <summary>
        /// Initializes a new instance of the <see cref="UnityVideoPlayerFrameGrabber"/> class.
        /// </summary>
        /// <param name="hostGameObject">GameObject that hosts or receives the <see cref="VideoPlayer"/> component when <see cref="SourceVideoPlayer"/> is not set.</param>
        public UnityVideoPlayerFrameGrabber(GameObject hostGameObject)
        {
            if (hostGameObject == null)
            {
                throw new ArgumentNullException(nameof(hostGameObject));
            }

            _hostGameObject = hostGameObject;
            _mainThreadId = Thread.CurrentThread.ManagedThreadId;
            _mainThreadContext = SynchronizationContext.Current;
        }

        // Public Properties
        /// <summary>
        /// Gets or sets the <see cref="VideoPlayer"/> used to read frames.
        /// When <see langword="null"/>, <see cref="OpenAsync"/> creates or reuses a player on the host <see cref="GameObject"/>.
        /// After open, the getter returns the player currently wired to the grabber.
        /// </summary>
        public VideoPlayer SourceVideoPlayer
        {
            get => _videoPlayer != null ? _videoPlayer : _configuredSourceVideoPlayer;
            set => _configuredSourceVideoPlayer = value;
        }

        /// <summary>
        /// Gets or sets the video URL or path passed to <see cref="VideoPlayer.url"/> during <see cref="OpenAsync"/>.
        /// </summary>
        /// <remarks>
        /// Must be a <c>VideoPlayer</c>-loadable absolute URI or host-resolved path before <see cref="OpenAsync"/>.
        /// When used via <see cref="UnityVideoPlayerToMatHelper"/> or <see cref="UnityVideoPlayerMatSource"/> with a helper,
        /// relative <c>StreamingAssets</c> paths are resolved by <see cref="SourceToMatUnityPath.ResolveVideoPlayerPath"/>.
        /// Direct grabber users must call that resolver (or pass an absolute URI) themselves.
        /// On WebGL, resolved <c>StreamingAssets</c> paths are typically HTTP(S) URLs; see
        /// <see cref="SourceToMatUnityPath.ResolveVideoPlayerPath"/>.
        /// </remarks>
        public string VideoFilePath { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets whether playback loops after the last frame.
        /// </summary>
        public bool Loop
        {
            get => _loop;
            set
            {
                _loop = value;
                if (_videoPlayer != null)
                {
                    // Issue observed on Unity 6+ on Windows: isLooping breaks backward seek;
                    // use manual looping in HandleLoopPointReached.
                    _videoPlayer.isLooping = false;
                }
            }
        }

        /// <inheritdoc/>
        public bool IsOpen => _isOpen;

        /// <summary>
        /// Gets or sets whether async GPU readback is requested before <see cref="OpenAsync"/>.
        /// When <see langword="false"/>, capture uses synchronous render-texture copy even on platforms that support async readback.
        /// Changes while <see cref="IsOpen"/> are ignored until the next open.
        /// </summary>
        public bool RequestedUseAsyncGPUReadback
        {
            get => _requestedUseAsyncGPUReadback;
            set
            {
                if (_isOpen)
                {
                    return;
                }

                _requestedUseAsyncGPUReadback = value;
            }
        }

        /// <summary>
        /// Gets the effective async GPU readback mode applied during the last successful <see cref="OpenAsync"/>,
        /// or the value that would apply before open from <see cref="RequestedUseAsyncGPUReadback"/> and platform capabilities.
        /// </summary>
        public bool EffectiveUseAsyncGPUReadback =>
            _isOpen
                ? _useAsyncGPUReadback
                : SourceToMatGrabberAsyncReadbackPolicy.ComputeEffectiveUseAsyncGPUReadback(
                    _requestedUseAsyncGPUReadback,
                    sourceTextureForFormatCheck: null);

        /// <summary>
        /// Gets whether the stream reached the end while <see cref="Loop"/> is <see langword="false"/>.
        /// </summary>
        public bool HasReachedEndWithoutLoop => _hasReachedEndWithoutLoop;

        /// <summary>
        /// Gets the effective frame rate in frames per second reported by the player.
        /// </summary>
        public float FPS => _fps;

        /// <summary>
        /// Gets or sets the current frame position as a ratio from 0.0 to 1.0.
        /// </summary>
        public float FramePosRatio
        {
            get
            {
                if (_videoPlayer == null || _videoPlayer.frameCount <= 0)
                {
                    return 0f;
                }

                return (float)_videoPlayer.frame / _videoPlayer.frameCount;
            }
            set
            {
                if (_videoPlayer == null || _videoPlayer.frameCount <= 0)
                {
                    return;
                }

                float ratio = Mathf.Clamp01(value);
                ulong frameCount = _videoPlayer.frameCount;
                ulong frameIndex = (ulong)(ratio * frameCount);
                if (frameIndex >= frameCount)
                {
                    frameIndex = frameCount - 1;
                }

                _videoPlayer.frame = (long)frameIndex;
                PrimeHeldFrameAfterSeek(publishAsUnreportedFrame: true);
            }
        }

        /// <summary>
        /// Gets or sets the current frame index.
        /// </summary>
        public int FrameIndex
        {
            get => _videoPlayer != null ? (int)_videoPlayer.frame : 0;
            set
            {
                if (_videoPlayer == null || _videoPlayer.frameCount <= 0)
                {
                    return;
                }

                int frameIndex = Mathf.Clamp(value, 0, (int)_videoPlayer.frameCount - 1);
                _videoPlayer.frame = frameIndex;
                PrimeHeldFrameAfterSeek(publishAsUnreportedFrame: true);
            }
        }

        /// <summary>
        /// Gets the total frame count reported by the player.
        /// </summary>
        public int FrameCount => _videoPlayer != null ? (int)_videoPlayer.frameCount : 0;

        // Public Events
        /// <inheritdoc/>
        public event Action<SourceToMatErrorCode, string> ErrorOccurred;

        // Public Methods
        /// <inheritdoc/>
        public async Task OpenAsync(InitTimeoutBudget budget, CancellationToken cancellationToken = default)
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

            await EnsureMainThreadAsync(cancellationToken);

            SynchronizationContext hostLoopContext =
                SourceToMatHostMarshaling.ResolveCapturedSynchronizationContext(
                    _mainThreadId,
                    _mainThreadContext);

            _openWait = new UnityVideoPlayerOpenWait(() => _openAbortedByVideoError, hostLoopContext, budget);
            try
            {
                using (new SourceToMatSynchronizationContextScope(hostLoopContext))
                {
                    await _openWait.WaitForPlayerLoopTickAsync(cancellationToken);

                    CloseInternal();

                    if (string.IsNullOrEmpty(VideoFilePath))
                    {
                        RaiseError(SourceToMatErrorCode.FILE_PATH_NOT_RESOLVED, VideoFilePath ?? string.Empty);
                        return;
                    }

                    if (_hostGameObject == null)
                    {
                        RaiseError(SourceToMatErrorCode.HOST_VIDEO_UNAVAILABLE, "Host GameObject is not available.");
                        return;
                    }

                    if (!TryEnsureVideoPlayer())
                    {
                        return;
                    }

                    _useAsyncGPUReadback = SourceToMatGrabberAsyncReadbackPolicy.ComputeEffectiveUseAsyncGPUReadback(
                        _requestedUseAsyncGPUReadback,
                        sourceTextureForFormatCheck: null);
                    _isOpening = true;
                    _openAbortedByVideoError = false;

                    try
                    {
                        if (!await PrepareVideoAsync(cancellationToken))
                        {
                            return;
                        }

                        int frameWidth = (int)_videoPlayer.width;
                        int frameHeight = (int)_videoPlayer.height;
                        if (frameWidth <= 0 || frameHeight <= 0)
                        {
                            RaiseError(SourceToMatErrorCode.HOST_VIDEO_PREPARE_FAILED, VideoFilePath);
                            CloseInternal();
                            return;
                        }

                        if (!CreateFrameResources(frameWidth, frameHeight))
                        {
                            CloseInternal();
                            return;
                        }

                        if (!await CaptureInitialFrameAsync(cancellationToken))
                        {
                            if (!_openAbortedByVideoError)
                            {
                                RaiseError(SourceToMatErrorCode.HOST_VIDEO_PREPARE_FAILED, VideoFilePath);
                            }

                            CloseInternal();
                            return;
                        }

                        _fps = _videoPlayer.frameRate > 0f ? _videoPlayer.frameRate : 30f;
                        _hasReachedEndWithoutLoop = false;
                        _hasUnreportedFrame = true;
                        _lastDeliveredFrameIndex = _videoPlayer.frame;
                        _isOpen = true;
                    }
                    finally
                    {
                        _isOpening = false;
                    }
                }
            }
            finally
            {
                _openWait = null;
            }
        }

        /// <inheritdoc/>
        public Task CloseAsync(CancellationToken cancellationToken = default)
        {
            return SourceToMatHostMarshaling.RunOnCapturedMainThreadAsync(
                _mainThreadId,
                _mainThreadContext,
                CloseInternal,
                cancellationToken);
        }

        /// <inheritdoc/>
        /// <remarks>
        /// During playback, begins capture from a <see cref="VideoPlayer.frame"/> poll, then commits the
        /// latest completed readback when available. Returns <see langword="false"/> when no new frame was
        /// delivered this tick (not an error).
        /// </remarks>
        public bool TryGrab(out Mat frame)
        {
            frame = null;

            if (!_isOpen || _hasReachedEndWithoutLoop)
            {
                return false;
            }

            if (_hasUnreportedFrame)
            {
                _hasUnreportedFrame = false;
                frame = _frameMat;
                return frame != null && !frame.IsDisposed && !frame.empty();
            }

            if (!_isPlaybackActive)
            {
                return false;
            }

            if (IsOnMainThread())
            {
                TryBeginCaptureFromPlaybackPoll();

                if (TryCommitPendingCapture(out frame))
                {
                    return true;
                }
            }

            return false;
        }

        /// <inheritdoc/>
        public bool TryGetLayoutFrame(out Mat frame)
        {
            frame = null;

            if (!_isOpen || _frameMat == null || _frameMat.IsDisposed || _frameMat.empty())
            {
                return false;
            }

            frame = _frameMat;
            return true;
        }

        /// <summary>
        /// Seeks playback to the first frame.
        /// </summary>
        public void SeekToStart()
        {
            if (_videoPlayer == null)
            {
                return;
            }

            _videoPlayer.frame = 0;
            PrimeHeldFrameAfterSeek(publishAsUnreportedFrame: false);
        }

        /// <summary>
        /// Clears the end-of-stream flag set when <see cref="Loop"/> is <see langword="false"/>.
        /// </summary>
        public void ClearEndReached()
        {
            _hasReachedEndWithoutLoop = false;
        }

        /// <summary>
        /// Starts or resumes Unity playback and frame delivery.
        /// Prefer <see cref="BeginPlaybackAsync"/> when calling from async paths that may use
        /// <c>ConfigureAwait(false)</c>.
        /// </summary>
        public void BeginPlayback()
        {
            if (_videoPlayer == null)
            {
                return;
            }

            _isPlaybackActive = true;
            ResetCapturePipelineState();
            _videoPlayer.Play();
        }

        /// <summary>
        /// Starts or resumes Unity playback on the Unity main thread.
        /// </summary>
        /// <param name="cancellationToken">A token used to cancel the wait for the main thread.</param>
        /// <returns>A task that completes when playback has been started.</returns>
        public Task BeginPlaybackAsync(CancellationToken cancellationToken = default)
        {
            return SourceToMatHostMarshaling.RunOnCapturedMainThreadAsync(
                _mainThreadId,
                _mainThreadContext,
                BeginPlayback,
                cancellationToken);
        }

        /// <summary>
        /// Pauses Unity playback and frame delivery while keeping the current frame position.
        /// Prefer <see cref="PausePlaybackAsync"/> when calling from async paths that may use
        /// <c>ConfigureAwait(false)</c>.
        /// </summary>
        public void PausePlayback()
        {
            if (_videoPlayer == null)
            {
                return;
            }

            _isPlaybackActive = false;
            ResetCapturePipelineState();
            _readbackGeneration++;
            _videoPlayer.Pause();
        }

        /// <summary>
        /// Pauses Unity playback on the Unity main thread.
        /// </summary>
        /// <param name="cancellationToken">A token used to cancel the wait for the main thread.</param>
        /// <returns>A task that completes when playback has been paused.</returns>
        public Task PausePlaybackAsync(CancellationToken cancellationToken = default)
        {
            return SourceToMatHostMarshaling.RunOnCapturedMainThreadAsync(
                _mainThreadId,
                _mainThreadContext,
                PausePlayback,
                cancellationToken);
        }

        /// <summary>
        /// Stops Unity playback, seeks to the first frame, and clears pending frame flags.
        /// Prefer <see cref="StopPlaybackAsync"/> when calling from async paths that may use
        /// <c>ConfigureAwait(false)</c>.
        /// </summary>
        public void StopPlayback()
        {
            if (_videoPlayer == null)
            {
                return;
            }

            _isPlaybackActive = false;
            _hasUnreportedFrame = false;
            ResetCapturePipelineState();
            _readbackGeneration++;
            _videoPlayer.Stop();
            _videoPlayer.frame = 0;
            PrimeHeldFrameAfterSeek(publishAsUnreportedFrame: false);
        }

        /// <summary>
        /// Stops Unity playback on the Unity main thread.
        /// </summary>
        /// <param name="cancellationToken">A token used to cancel the wait for the main thread.</param>
        /// <returns>A task that completes when playback has been stopped.</returns>
        public Task StopPlaybackAsync(CancellationToken cancellationToken = default)
        {
            return SourceToMatHostMarshaling.RunOnCapturedMainThreadAsync(
                _mainThreadId,
                _mainThreadContext,
                StopPlayback,
                cancellationToken);
        }

        /// <summary>
        /// Releases native and Unity resources owned by the grabber.
        /// </summary>
        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            CloseInternal();

            if (_ownsVideoPlayer && _videoPlayer != null)
            {
                UnityEngine.Object.Destroy(_videoPlayer);
                _videoPlayer = null;
                _ownsVideoPlayer = false;
            }

            _disposed = true;
            GC.SuppressFinalize(this);
        }

        // Private Methods
        private Task EnsureMainThreadAsync(CancellationToken cancellationToken)
        {
            return SourceToMatHostMarshaling.EnsureCapturedMainThreadAsync(
                _mainThreadId,
                _mainThreadContext,
                cancellationToken);
        }

        private async Task<bool> PrepareVideoAsync(CancellationToken cancellationToken)
        {
            ConfigureVideoPlayer(VideoFilePath);
            _videoPlayer.Prepare();

            if (!await _openWait.WaitForPrepareAsync(_videoPlayer, cancellationToken))
            {
                if (!_openAbortedByVideoError)
                {
                    RaiseError(SourceToMatErrorCode.HOST_VIDEO_PREPARE_FAILED, VideoFilePath);
                }

                CloseInternal();
                return false;
            }

            return true;
        }

        private bool IsOnMainThread()
        {
            return Thread.CurrentThread.ManagedThreadId == _mainThreadId;
        }

        private bool TryEnsureVideoPlayer()
        {
            VideoPlayer requestedPlayer = _configuredSourceVideoPlayer;
            if (requestedPlayer != null)
            {
                if (_videoPlayer != requestedPlayer)
                {
                    UnsubscribeVideoPlayerEvents(_videoPlayer);
                    _videoPlayer = requestedPlayer;
                    _ownsVideoPlayer = false;
                }
            }
            else
            {
                if (_videoPlayer != null && _videoPlayer.gameObject != _hostGameObject)
                {
                    UnsubscribeVideoPlayerEvents(_videoPlayer);
                    _videoPlayer = null;
                    _ownsVideoPlayer = false;
                }

                if (_videoPlayer == null)
                {
                    _videoPlayer = _hostGameObject.GetComponent<VideoPlayer>();
                    if (_videoPlayer == null)
                    {
                        _videoPlayer = _hostGameObject.AddComponent<VideoPlayer>();
                        _ownsVideoPlayer = true;
                    }
                    else
                    {
                        _ownsVideoPlayer = false;
                    }
                }
            }

            if (_videoPlayer == null)
            {
                RaiseError(SourceToMatErrorCode.HOST_VIDEO_UNAVAILABLE, _hostGameObject.name);
                return false;
            }

            if (!_videoPlayer.enabled)
            {
                _videoPlayer.enabled = true;
            }

            return true;
        }

        private void ConfigureVideoPlayer(string videoUrl)
        {
            UnsubscribeVideoPlayerEvents(_videoPlayer);
            _videoPlayer.Stop();
            _videoPlayer.source = VideoSource.Url;
            _videoPlayer.url = videoUrl;
            _videoPlayer.playOnAwake = false;
            _videoPlayer.waitForFirstFrame = true;
            // Issue observed on Unity 6+ on Windows: skipOnDrop=false avoids post-start stalls.
            if (_videoPlayer.canSetSkipOnDrop)
            {
                _videoPlayer.skipOnDrop = false;
            }

            // Issue observed on Unity 6+ on Windows: isLooping breaks backward seek;
            // use manual looping in HandleLoopPointReached.
            _videoPlayer.isLooping = false;
            _videoPlayer.renderMode = VideoRenderMode.RenderTexture;
            _videoPlayer.audioOutputMode = VideoAudioOutputMode.None;
            _videoPlayer.sendFrameReadyEvents = true;
            _videoPlayer.errorReceived += HandleErrorReceived;
            _videoPlayer.loopPointReached += HandleLoopPointReached;
            _videoPlayer.frameReady += HandleFrameReady;
        }

        private bool CreateFrameResources(int frameWidth, int frameHeight)
        {
            _renderTexture = new RenderTexture(frameWidth, frameHeight, 0, RenderTextureFormat.ARGB32);
            _renderTexture.Create();
            _videoPlayer.targetTexture = _renderTexture;

            // Sync path only: AsyncGPUReadback copies via GetData and does not need a Texture2D.
            if (!_useAsyncGPUReadback)
            {
                _texture2DBuffer = new Texture2D(frameWidth, frameHeight, TextureFormat.RGBA32, false);
            }

            _frameMat = new Mat(frameHeight, frameWidth, CvType.CV_8UC4);
            return _renderTexture != null
                && _frameMat != null
                && (_useAsyncGPUReadback || _texture2DBuffer != null);
        }

        private async Task<bool> CaptureInitialFrameAsync(CancellationToken cancellationToken)
        {
            if (_videoPlayer == null)
            {
                return false;
            }

            _isPlaybackActive = true;
            _videoPlayer.Play();

            if (!await _openWait.WaitForFrameIndexAsync(_videoPlayer, cancellationToken))
            {
                _isPlaybackActive = false;
                return false;
            }

            if (_openAbortedByVideoError)
            {
                _isPlaybackActive = false;
                return false;
            }

#if !(UNITY_WEBGL && !UNITY_EDITOR)
            if (!await _openWait.WaitForPlayerLoopTickAsync(cancellationToken))
            {
                _isPlaybackActive = false;
                return false;
            }
#endif

            _videoPlayer.Pause();

            if (!await _openWait.WaitForPostPauseSettleAsync(
                _videoPlayer,
                () => _videoPlayer.frame = 0,
                cancellationToken))
            {
                _isPlaybackActive = false;
                return false;
            }

            if (_useAsyncGPUReadback)
            {
                AsyncGPUReadbackRequest? readbackRequest =
                    await _openWait.WaitForRenderTextureReadbackAsync(_renderTexture, cancellationToken);
                if (readbackRequest == null || !CopyAsyncReadbackRequestToFrameMat(readbackRequest.Value))
                {
                    _isPlaybackActive = false;
                    return false;
                }
            }
            else if (!CopyRenderTextureToSyncBufferAndFrameMat())
            {
                _isPlaybackActive = false;
                return false;
            }

            _isPlaybackActive = false;
            ResetCapturePipelineState();
            return true;
        }

        // Playback frame pipeline (see class remarks):
        //   BeginCaptureForFrame -> OnAsyncReadbackComplete -> TryCommitPendingCapture (from TryGrab)

        private void TryBeginCaptureFromPlaybackPoll()
        {
            if (_videoPlayer == null || !_videoPlayer.isPlaying)
            {
                return;
            }

            long currentFrame = _videoPlayer.frame;
            if (currentFrame < 0)
            {
                return;
            }

            BeginCaptureForFrame(currentFrame);
        }

        /// <summary>
        /// Issues a capture for the given video frame index when it has not yet been delivered.
        /// Skips duplicate captures for the same index while a readback is in flight.
        /// </summary>
        private void BeginCaptureForFrame(long frameIndex)
        {
            EnsureDeliveryTrackingAcceptsFrame(frameIndex);

            if (frameIndex <= _lastDeliveredFrameIndex && !_hasUnreportedFrame)
            {
                return;
            }

            if (frameIndex == _inFlightCaptureFrameIndex)
            {
                return;
            }

            _inFlightCaptureFrameIndex = frameIndex;

            if (_useAsyncGPUReadback)
            {
                int generation = _readbackGeneration;
                AsyncGPUReadback.Request(_renderTexture, 0, TextureFormat.RGBA32, request =>
                {
                    OnAsyncReadbackComplete(request, generation, frameIndex);
                });
                return;
            }

            OpenCVMatUnityUtils.TextureToTexture2D(_renderTexture, _texture2DBuffer);
            _pendingCommitFrameIndex = frameIndex;
            _hasPendingFrame = true;
        }

        private bool TryCommitPendingCapture(out Mat frame)
        {
            frame = null;

            if (!_hasPendingFrame)
            {
                return false;
            }

            if (_pendingCommitFrameIndex <= _lastDeliveredFrameIndex)
            {
                ResetCapturePipelineState();
                return false;
            }

            if (_useAsyncGPUReadback)
            {
                if (!_isAsyncReadbackComplete)
                {
                    return false;
                }

                if (!CopyAsyncReadbackRequestToFrameMat(_asyncGpuReadbackRequest))
                {
                    ResetCapturePipelineState();
                    return false;
                }
            }
            else if (!CopySyncTextureBufferToFrameMat())
            {
                return false;
            }

            _lastDeliveredFrameIndex = _pendingCommitFrameIndex;
            ResetCapturePipelineState();
            frame = _frameMat;
            return frame != null && !frame.IsDisposed && !frame.empty();
        }

        private bool CopyRenderTextureToSyncBufferAndFrameMat()
        {
            if (_renderTexture == null || _texture2DBuffer == null || _frameMat == null || _frameMat.IsDisposed)
            {
                return false;
            }

            OpenCVMatUnityUtils.TextureToTexture2D(_renderTexture, _texture2DBuffer);
            return CopySyncTextureBufferToFrameMat();
        }

        private bool CopySyncTextureBufferToFrameMat()
        {
            if (_texture2DBuffer == null || _frameMat == null || _frameMat.IsDisposed)
            {
                return false;
            }

            OpenCVMatUnityUtils.Texture2DToMatRaw(_texture2DBuffer, _frameMat);
            return !_frameMat.empty();
        }

        private bool CopyAsyncReadbackRequestToFrameMat(AsyncGPUReadbackRequest request)
        {
            if (request.hasError)
            {
                RaiseError(SourceToMatErrorCode.GPU_READBACK_FAILED, "GPU readback failed while copying a video frame.");
                return false;
            }

            if (!request.done || _frameMat == null || _frameMat.IsDisposed)
            {
                return false;
            }

            MatBufferUtils.CopyToMat(request.GetData<byte>(), _frameMat);
            Core.flip(_frameMat, _frameMat, 0);
            return !_frameMat.empty();
        }

        /// <summary>
        /// Copies the current <see cref="RenderTexture"/> into <see cref="_frameMat"/> for seek/stop priming.
        /// AsyncGPU path uses a blocking readback (rare, not the per-frame hot path).
        /// </summary>
        private bool TryCopyCurrentRenderTextureToFrameMat()
        {
            if (_useAsyncGPUReadback)
            {
                return TryCopyRenderTextureViaBlockingAsyncReadback();
            }

            return CopyRenderTextureToSyncBufferAndFrameMat();
        }

        private bool TryCopyRenderTextureViaBlockingAsyncReadback()
        {
            if (_renderTexture == null || _frameMat == null || _frameMat.IsDisposed)
            {
                return false;
            }

#if UNITY_WEBGL && !UNITY_EDITOR
            // WaitForCompletion is unavailable on WebGL; keep the previously held frame.
            return !_frameMat.empty();
#else
            AsyncGPUReadbackRequest request = AsyncGPUReadback.Request(_renderTexture, 0, TextureFormat.RGBA32);
            request.WaitForCompletion();
            return CopyAsyncReadbackRequestToFrameMat(request);
#endif
        }

        /// <summary>
        /// Copies the current <see cref="RenderTexture"/> into <see cref="_frameMat"/> after a seek or stop.
        /// Uses a blocking readback on the async path; not used on the per-frame playback hot path.
        /// </summary>
        private void PrimeHeldFrameAfterSeek(bool publishAsUnreportedFrame)
        {
            if (!_isOpen)
            {
                return;
            }

            if (!TryCopyCurrentRenderTextureToFrameMat())
            {
                return;
            }

            if (publishAsUnreportedFrame)
            {
                _hasUnreportedFrame = true;
            }

            ResetCapturePipelineState();
            _readbackGeneration++;
            _lastDeliveredFrameIndex = _videoPlayer != null ? _videoPlayer.frame : -1;
        }

        /// <summary>
        /// Clears in-flight and pending capture state without changing the last delivered frame index.
        /// </summary>
        private void ResetCapturePipelineState()
        {
            _hasPendingFrame = false;
            _isAsyncReadbackComplete = false;
            _inFlightCaptureFrameIndex = -1;
            _pendingCommitFrameIndex = -1;
        }

        /// <summary>
        /// Resets delivery tracking when frame indices wrap (loop) or move backward (seek),
        /// so monotonic frame-index dedup accepts the new range.
        /// </summary>
        private void ResetDeliveryTrackingForPlaybackWrap()
        {
            ResetCapturePipelineState();
            _readbackGeneration++;
            _lastDeliveredFrameIndex = -1;
        }

        private void EnsureDeliveryTrackingAcceptsFrame(long frameIndex)
        {
            if (_lastDeliveredFrameIndex >= 0 && frameIndex < _lastDeliveredFrameIndex)
            {
                ResetDeliveryTrackingForPlaybackWrap();
            }
        }

        private void ClearInFlightCaptureIfMatches(long frameIndex)
        {
            if (frameIndex == _inFlightCaptureFrameIndex)
            {
                _inFlightCaptureFrameIndex = -1;
            }
        }

        private void HandleErrorReceived(VideoPlayer source, string message)
        {
            RaiseError(SourceToMatErrorCode.HOST_VIDEO_ERROR, message ?? string.Empty);
            if (_isOpening)
            {
                // Abort OpenAsync prepare/first-frame waits instead of spinning until InitTimeout.
                _openAbortedByVideoError = true;
                _openWait?.NotifyAborted();
            }
        }

        private void HandleLoopPointReached(VideoPlayer source)
        {
            if (Loop)
            {
                // Invalidate in-flight readbacks from the previous pass before frame indices wrap.
                if (_lastDeliveredFrameIndex >= 0)
                {
                    ResetDeliveryTrackingForPlaybackWrap();
                }

                if (!_isPlaybackActive || source == null)
                {
                    return;
                }

                // Issue observed on Unity 6+ on Windows: use frame 0 + Play without Stop()
                // for manual looping.
                if (source.isPlaying)
                {
                    source.Pause();
                }

                source.frame = 0;
                source.Play();
                return;
            }

            _hasReachedEndWithoutLoop = true;
            PausePlayback();
        }

        private void HandleFrameReady(VideoPlayer source, long frameIndex)
        {
            if (!_isOpen || !_isPlaybackActive || _videoPlayer == null)
            {
                return;
            }

            BeginCaptureForFrame(frameIndex);
        }

        private void OnAsyncReadbackComplete(AsyncGPUReadbackRequest request, int generation, long frameIndex)
        {
            ClearInFlightCaptureIfMatches(frameIndex);

            if (generation != _readbackGeneration)
            {
                return; // Pause/stop/seek/loop invalidated this request.
            }

            if (frameIndex <= _lastDeliveredFrameIndex)
            {
                return; // Stale or duplicate completion for an already delivered index.
            }

            if (_hasPendingFrame && frameIndex < _pendingCommitFrameIndex)
            {
                return;
            }

            _asyncGpuReadbackRequest = request;
            _pendingCommitFrameIndex = frameIndex;
            _isAsyncReadbackComplete = true;
            _hasPendingFrame = true;
        }

        private void CloseInternal()
        {
            _isOpen = false;
            _useAsyncGPUReadback = false;
            _isPlaybackActive = false;
            _hasUnreportedFrame = false;
            _hasPendingFrame = false;
            _hasReachedEndWithoutLoop = false;
            _lastDeliveredFrameIndex = -1;
            _fps = 0f;
            ResetCapturePipelineState();
            _readbackGeneration = 0;
            _asyncGpuReadbackRequest = default;

            UnsubscribeVideoPlayerEvents(_videoPlayer);
            if (_videoPlayer != null)
            {
                _videoPlayer.Stop();
                _videoPlayer.targetTexture = null;
            }

            if (_renderTexture != null)
            {
                if (RenderTexture.active == _renderTexture)
                {
                    RenderTexture.active = null;
                }

                _renderTexture.Release();
                UnityEngine.Object.DestroyImmediate(_renderTexture);
                _renderTexture = null;
            }

            if (_texture2DBuffer != null)
            {
                UnityEngine.Object.DestroyImmediate(_texture2DBuffer);
                _texture2DBuffer = null;
            }

            _frameMat?.Dispose();
            _frameMat = null;
        }

        private void UnsubscribeVideoPlayerEvents(VideoPlayer videoPlayer)
        {
            if (videoPlayer == null)
            {
                return;
            }

            videoPlayer.sendFrameReadyEvents = false;
            videoPlayer.errorReceived -= HandleErrorReceived;
            videoPlayer.loopPointReached -= HandleLoopPointReached;
            videoPlayer.frameReady -= HandleFrameReady;
        }

        private void RaiseError(SourceToMatErrorCode errorCode, string message)
        {
            ErrorOccurred?.Invoke(errorCode, message);
        }
    }
}
