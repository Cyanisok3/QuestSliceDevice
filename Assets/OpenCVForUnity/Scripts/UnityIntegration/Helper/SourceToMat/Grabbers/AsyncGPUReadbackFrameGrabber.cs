using System;
using System.Threading;
using System.Threading.Tasks;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.Extensions.SourceToMat;
using OpenCVForUnity.Extensions.SourceToMat.Grabbers;
using UnityEngine;
using UnityEngine.Rendering;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat.Grabbers
{
    /// <summary>
    /// <c>AsyncGPUReadback</c>-based <see cref="IFrameGrabber"/> for Unity <see cref="Texture"/> sources.
    /// Returns a new frame from <see cref="TryGrab"/> only when a capture request has completed
    /// (or when delivering the first frame captured during <see cref="OpenAsync"/>).
    /// The Open body runs inside <see cref="SourceToMatSynchronizationContextScope"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Texture frame pipeline (hot path):
    /// </para>
    /// <list type="number">
    /// <item><description>
    /// <see cref="RequestCapture"/> calls <see cref="BeginCaptureFromRequest"/> to issue a GPU readback for
    /// the current source texture.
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
    /// Parallel readbacks are allowed across capture requests. Only the latest completed capture is committed,
    /// at most once per <see cref="TryGrab"/> call. <see cref="_readbackGeneration"/> invalidates in-flight
    /// readbacks on pause, stop, and close.
    /// </para>
    /// <para>
    /// During <see cref="OpenAsync"/>, an uncreated <see cref="RenderTexture"/> source is polled until
    /// <see cref="RenderTexture.IsCreated"/> before async-readback support is evaluated. Set
    /// <see cref="RequestedUseAsyncGPUReadback"/> before open to request async readback; read
    /// <see cref="EffectiveUseAsyncGPUReadback"/> after open to observe the applied mode. Sync fallback is chosen
    /// when async readback is not requested, unsupported on the platform, or unsupported for the source texture format.
    /// </para>
    /// </remarks>
    public sealed class AsyncGPUReadbackFrameGrabber : IFrameGrabber, IFrameGrabberLayoutFrame, IFrameGrabberOpenState, ISourceToMatErrorSource
    {
        private readonly int _mainThreadId;
        private readonly SynchronizationContext _mainThreadContext;

        private Texture _sourceTexture;
        private Texture2D _texture2DBuffer;
        private Mat _frameMat;
        private bool _isOpen;
        private bool _isCaptureActive;
        private bool _requestedUseAsyncGPUReadback = true;
        private bool _useAsyncGPUReadback;
        private bool _hasUnreportedFrame;
        private bool _hasPendingFrame;
        private long _lastDeliveredCaptureSequence = -1;
        private long _captureSequence;
        private long _pendingCommitSequence = -1;
        private volatile bool _isAsyncReadbackComplete;
        private int _readbackGeneration;
        private AsyncGPUReadbackRequest _asyncGpuReadbackRequest;
        private int _openedWidth;
        private int _openedHeight;
        private bool _disposed;

        /// <summary>
        /// Initializes a new instance of the <see cref="AsyncGPUReadbackFrameGrabber"/> class.
        /// Construct on the Unity main thread so the synchronization context is captured.
        /// </summary>
        public AsyncGPUReadbackFrameGrabber()
        {
            _mainThreadId = Thread.CurrentThread.ManagedThreadId;
            _mainThreadContext = SynchronizationContext.Current;
        }

        // Public Properties
        /// <summary>
        /// Gets or sets the source texture. Must be assigned before <see cref="OpenAsync"/>.
        /// </summary>
        public Texture SourceTexture
        {
            get => _sourceTexture;
            set => _sourceTexture = value;
        }

        /// <inheritdoc/>
        public bool IsOpen => _isOpen;

        /// <summary>
        /// Gets or sets whether async GPU readback is requested before <see cref="OpenAsync"/>.
        /// When <see langword="false"/>, capture uses synchronous texture copy even on platforms that support async readback.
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
                    _sourceTexture);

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

            try
            {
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

                using (new SourceToMatSynchronizationContextScope(hostLoopContext))
                {
                    CloseInternal();

                    if (_sourceTexture == null)
                    {
                        RaiseError(SourceToMatErrorCode.SOURCE_TEXTURE_IS_NULL, string.Empty);
                        return;
                    }

                    if (!await WaitForRenderTextureCreatedIfNeededAsync(hostLoopContext, budget))
                    {
                        RaiseError(
                            SourceToMatErrorCode.TIMEOUT,
                            "RenderTexture was not created before initialization timed out.");
                        return;
                    }

                    _useAsyncGPUReadback = SourceToMatGrabberAsyncReadbackPolicy.ComputeEffectiveUseAsyncGPUReadback(
                        _requestedUseAsyncGPUReadback,
                        _sourceTexture);

                    int frameWidth = _sourceTexture.width;
                    int frameHeight = _sourceTexture.height;
                    if (frameWidth <= 0 || frameHeight <= 0)
                    {
                        RaiseError(SourceToMatErrorCode.SOURCE_TEXTURE_FORMAT_UNSUPPORTED, "Source texture dimensions are invalid.");
                        return;
                    }

                    // Sync path only: AsyncGPUReadback copies via GetData and does not need a Texture2D.
                    if (!_useAsyncGPUReadback)
                    {
                        _texture2DBuffer = new Texture2D(frameWidth, frameHeight, TextureFormat.RGBA32, false);
                    }

                    _frameMat = new Mat(frameHeight, frameWidth, CvType.CV_8UC4);
                    _openedWidth = frameWidth;
                    _openedHeight = frameHeight;
                    ResetCapturePipelineState();
                    _readbackGeneration = 0;

                    if (_useAsyncGPUReadback)
                    {
                        if (!await CaptureFirstFrameViaAsyncGPUReadbackOpenWaitAsync(
                                hostLoopContext,
                                budget))
                        {
                            CloseInternal();
                            return;
                        }
                    }
                    else if (!await CaptureFirstFrameAsync(cancellationToken))
                    {
                        CloseInternal();
                        return;
                    }

                    _hasUnreportedFrame = true;
                    _isOpen = true;
                }
            }
            catch (OperationCanceledException)
            {
                CloseInternal();
                throw;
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
        /// Commits the latest completed readback when available. Returns <see langword="false"/> when no new
        /// frame was delivered this tick (not an error).
        /// </remarks>
        public bool TryGrab(out Mat frame)
        {
            frame = null;

            if (!_isOpen || _frameMat == null || _frameMat.IsDisposed)
            {
                return false;
            }

            if (_hasUnreportedFrame)
            {
                _hasUnreportedFrame = false;
                frame = _frameMat;
                return !frame.empty();
            }

            if (!_isCaptureActive)
            {
                return false;
            }

            if (IsOnMainThread())
            {
                if (TryCommitPendingCapture(out frame))
                {
                    return true;
                }
            }
            else if (_useAsyncGPUReadback && _hasPendingFrame && _isAsyncReadbackComplete)
            {
                // MatSourceBase may poll TryGrab off the main thread during initialization.
                // Defer readback commit until the next main-thread tick.
                return false;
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
        /// Starts or resumes texture capture requests.
        /// </summary>
        public void BeginCapture()
        {
            _isCaptureActive = true;
            ResetCapturePipelineState();
        }

        /// <summary>
        /// Pauses texture capture requests while keeping the current frame buffer.
        /// </summary>
        public void PauseCapture()
        {
            _isCaptureActive = false;
            ResetCapturePipelineState();
            _readbackGeneration++;
        }

        /// <summary>
        /// Stops texture capture requests and clears pending readback state.
        /// </summary>
        public void StopCapture()
        {
            _isCaptureActive = false;
            _hasUnreportedFrame = false;
            ResetCapturePipelineState();
            _readbackGeneration++;
        }

        /// <summary>
        /// Requests a new texture capture when capture is active.
        /// Call this at the throttled Mat update rate while playing.
        /// </summary>
        public void RequestCapture()
        {
            if (!IsOnMainThread())
            {
                return;
            }

            if (!_isOpen || !_isCaptureActive || _sourceTexture == null)
            {
                return;
            }

            if (!IsSourceTextureSizeStable())
            {
                return;
            }

            BeginCaptureFromRequest();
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

        private async Task<bool> WaitForRenderTextureCreatedIfNeededAsync(
            SynchronizationContext hostLoopContext,
            InitTimeoutBudget budget)
        {
            if (!(_sourceTexture is RenderTexture renderTexture) || renderTexture.IsCreated())
            {
                return true;
            }

            var createWait = new AsyncGPUReadbackRenderTextureCreateWait(hostLoopContext);
            return await createWait.WaitUntilCreatedAsync(renderTexture, budget);
        }

        private async Task<bool> CaptureFirstFrameViaAsyncGPUReadbackOpenWaitAsync(
            SynchronizationContext hostLoopContext,
            InitTimeoutBudget budget)
        {
            var openWait = new AsyncGPUReadbackOpenWait(hostLoopContext);
            AsyncGPUReadbackRequest? request =
                await openWait.WaitUntilFirstReadbackSucceedsAsync(_sourceTexture, budget);

            if (!request.HasValue)
            {
                RaiseError(
                    SourceToMatErrorCode.TIMEOUT,
                    "Source texture was not ready for GPU readback before initialization timed out.");
                return false;
            }

            return CopyAsyncReadbackRequestToFrameMat(request.Value);
        }

        private Task<bool> CaptureFirstFrameAsync(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(CopySyncTextureToFrameMat());
        }

        // Texture frame pipeline (see class remarks):
        //   BeginCaptureFromRequest -> OnAsyncReadbackComplete -> TryCommitPendingCapture (from TryGrab)

        /// <summary>
        /// Issues a GPU readback for the current source texture. Parallel readbacks across capture requests
        /// are allowed.
        /// </summary>
        private void BeginCaptureFromRequest()
        {
            if (_sourceTexture == null)
            {
                return;
            }

            long captureSequence = ++_captureSequence;

            if (_useAsyncGPUReadback)
            {
                int generation = _readbackGeneration;
                AsyncGPUReadback.Request(_sourceTexture, 0, TextureFormat.RGBA32, request =>
                {
                    OnAsyncReadbackComplete(request, generation, captureSequence);
                });
                return;
            }

            if (CopySyncTextureToFrameMat())
            {
                _pendingCommitSequence = captureSequence;
                _isAsyncReadbackComplete = true;
                _hasPendingFrame = true;
            }
        }

        private bool TryCommitPendingCapture(out Mat frame)
        {
            frame = null;

            if (!_hasPendingFrame)
            {
                return false;
            }

            if (_pendingCommitSequence <= _lastDeliveredCaptureSequence)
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

            _lastDeliveredCaptureSequence = _pendingCommitSequence;
            ResetCapturePipelineState();
            frame = _frameMat;
            return !frame.empty();
        }

        private bool CopyAsyncReadbackRequestToFrameMat(AsyncGPUReadbackRequest request)
        {
            if (request.hasError)
            {
                RaiseError(SourceToMatErrorCode.GPU_READBACK_FAILED, "GPU readback failed while copying a texture frame.");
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

        private bool CopySyncTextureToFrameMat()
        {
            if (_sourceTexture == null || _texture2DBuffer == null || _frameMat == null || _frameMat.IsDisposed)
            {
                return false;
            }

            OpenCVMatUnityUtils.TextureToTexture2D(_sourceTexture, _texture2DBuffer);
            OpenCVMatUnityUtils.Texture2DToMatRaw(_texture2DBuffer, _frameMat);
            return !_frameMat.empty();
        }

        private void OnAsyncReadbackComplete(AsyncGPUReadbackRequest request, int generation, long captureSequence)
        {
            if (generation != _readbackGeneration)
            {
                return;
            }

            if (captureSequence <= _lastDeliveredCaptureSequence)
            {
                return;
            }

            if (_hasPendingFrame && captureSequence < _pendingCommitSequence)
            {
                return;
            }

            _asyncGpuReadbackRequest = request;
            _pendingCommitSequence = captureSequence;
            _isAsyncReadbackComplete = true;
            _hasPendingFrame = true;
        }

        /// <summary>
        /// Clears in-flight and pending capture state without changing the last delivered capture sequence.
        /// </summary>
        private void ResetCapturePipelineState()
        {
            _hasPendingFrame = false;
            _isAsyncReadbackComplete = false;
            _pendingCommitSequence = -1;
        }

        private bool IsOnMainThread()
        {
            return Thread.CurrentThread.ManagedThreadId == _mainThreadId;
        }

        private bool IsSourceTextureSizeStable()
        {
            if (_sourceTexture == null)
            {
                return false;
            }

            return _sourceTexture.width == _openedWidth && _sourceTexture.height == _openedHeight;
        }

        private void CloseInternal()
        {
            _isOpen = false;
            _useAsyncGPUReadback = false;
            _isCaptureActive = false;
            _hasUnreportedFrame = false;
            _lastDeliveredCaptureSequence = -1;
            _captureSequence = 0;
            _readbackGeneration = 0;
            _asyncGpuReadbackRequest = default;
            _openedWidth = 0;
            _openedHeight = 0;
            ResetCapturePipelineState();

            if (_texture2DBuffer != null)
            {
                UnityEngine.Object.DestroyImmediate(_texture2DBuffer);
                _texture2DBuffer = null;
            }

            _frameMat?.Dispose();
            _frameMat = null;
        }

        private void RaiseError(SourceToMatErrorCode errorCode, string message)
        {
            ErrorOccurred?.Invoke(errorCode, message);
        }
    }
}
