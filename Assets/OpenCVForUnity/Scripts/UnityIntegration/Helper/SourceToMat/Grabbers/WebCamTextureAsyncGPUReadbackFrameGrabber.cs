#if !OPENCV_DONT_USE_WEBCAMTEXTURE_API

using System;
using System.Threading;
using System.Threading.Tasks;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.Extensions.SourceToMat;
using OpenCVForUnity.Extensions.SourceToMat.Grabbers;
using OpenCVForUnity.UnityIntegration.Helper.SourceToMat.Options;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat.Grabbers
{
    /// <summary>
    /// <c>AsyncGPUReadback</c>-based <see cref="WebCamTexture"/> <see cref="IFrameGrabber"/>.
    /// Returns a new frame from <see cref="TryGrab"/> only when a capture request has completed
    /// (or when delivering the first frame captured during <see cref="OpenAsync"/>).
    /// The Open body runs inside <see cref="SourceToMatSynchronizationContextScope"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// WebCam frame pipeline (hot path):
    /// </para>
    /// <list type="number">
    /// <item><description>
    /// <see cref="TryBeginCaptureFromWebCamUpdate"/> calls <see cref="BeginCapture"/> when
    /// <see cref="WebCamTexture.didUpdateThisFrame"/> is true.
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
    /// Capture dedup: at most one readback is issued per Unity frame while
    /// <see cref="WebCamTexture.didUpdateThisFrame"/> is true. Parallel readbacks across different Unity
    /// frames are allowed. <see cref="_readbackGeneration"/> invalidates in-flight readbacks on pause,
    /// stop, and close.
    /// </para>
    /// </remarks>
    public sealed class WebCamTextureAsyncGPUReadbackFrameGrabber :
        IFrameGrabber,
        IFrameGrabberLayoutFrame,
        IFrameGrabberOpenState,
        IWebCamFrameGrabMetadata,
        IMatMetaProperties,
        ISourceToMatErrorSource,
        IUnityFrameGrabberPlayback
    {
        // Constants
#if UNITY_6000_5_OR_NEWER
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
        private static readonly Vector2 BLIT_FLIP_SCALE = new Vector2(1f, -1f);
#if UNITY_6000_5_OR_NEWER
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
        private static readonly Vector2 BLIT_FLIP_OFFSET = new Vector2(0f, 1f);

        // Private Fields
        private readonly int _mainThreadId;
        private readonly SynchronizationContext _mainThreadContext;

        private WebCamTexture _webCamTexture;
        private WebCamDevice _webCamDevice;
        private RenderTexture _renderTexture;
        private Mat _frameMat;
        private bool _isOpen;
        private bool _isPlaybackActive;
        private bool _hasUnreportedFrame;
        private bool _hasPendingFrame;
        private long _lastDeliveredCaptureSequence = -1;
        private long _captureSequence;
        private int _inFlightCaptureUnityFrame = -1;
        private long _pendingCommitSequence = -1;
        private volatile bool _isAsyncReadbackComplete;
        private int _readbackGeneration;
        private AsyncGPUReadbackRequest _asyncGpuReadbackRequest;
        private bool _disposed;
        private int _cachedVideoRotationAngle;
        private bool _cachedVideoVerticallyMirrored;

        // Public Properties
        /// <summary>
        /// Gets or sets the requested device name or index string. Must be set before <see cref="OpenAsync"/>.
        /// </summary>
        public string DeviceName { get; set; }

        /// <summary>
        /// Gets or sets the requested frame width in pixels. Must be set before <see cref="OpenAsync"/>.
        /// </summary>
        public int Width { get; set; } = 640;

        /// <summary>
        /// Gets or sets the requested frame height in pixels. Must be set before <see cref="OpenAsync"/>.
        /// </summary>
        public int Height { get; set; } = 480;

        /// <summary>
        /// Gets or sets the requested frame rate. Values less than 0 omit the FPS constructor argument.
        /// </summary>
        public float FPS { get; set; } = 30f;

        /// <summary>
        /// Gets or sets whether the front-facing camera is preferred when resolving a device.
        /// </summary>
        public bool RequestedIsFrontFacing { get; set; }

        /// <summary>
        /// Gets or sets the preferred Unity WebCam device kind used when resolving a device by facing.
        /// </summary>
        public WebCamKind Kind { get; set; } = WebCamKind.WideAngle;

        /// <summary>
        /// Gets the effective device name after a successful open; otherwise the requested <see cref="DeviceName"/>.
        /// </summary>
        public string ActiveDeviceName =>
            _webCamTexture != null ? _webCamTexture.deviceName : (DeviceName ?? string.Empty);

        /// <summary>
        /// Gets the effective requested FPS reported by the active <see cref="WebCamTexture"/> after open.
        /// </summary>
        public float EffectiveFPS => _webCamTexture != null ? _webCamTexture.requestedFPS : 0f;

        /// <inheritdoc/>
        public bool IsOpen => _isOpen;

        /// <inheritdoc/>
        public int VideoRotationAngle => _cachedVideoRotationAngle;

        /// <inheritdoc/>
        public bool IsFrontFacing => _isOpen && _webCamDevice.isFrontFacing;

        /// <inheritdoc/>
        public bool VideoVerticallyMirrored => _cachedVideoVerticallyMirrored;

        // Public Events
        /// <inheritdoc/>
        public event Action<SourceToMatErrorCode, string> ErrorOccurred;

        // Constructors
        /// <summary>
        /// Initializes a new instance of the <see cref="WebCamTextureAsyncGPUReadbackFrameGrabber"/> class.
        /// </summary>
        public WebCamTextureAsyncGPUReadbackFrameGrabber()
        {
            _mainThreadId = Thread.CurrentThread.ManagedThreadId;
            _mainThreadContext = SynchronizationContext.Current;
        }

        // Public Methods
        /// <summary>
        /// Applies one-shot open options onto this grabber's open settings.
        /// </summary>
        /// <param name="options">The options to apply.</param>
        public void ApplyOpenOptions(WebCamTextureOpenOptions options)
        {
            if (options == null)
            {
                throw new ArgumentNullException(nameof(options));
            }

            DeviceName = options.DeviceName;
            Width = options.Width;
            Height = options.Height;
            FPS = options.FPS;
            RequestedIsFrontFacing = options.IsFrontFacing;
            Kind = options.Kind;
        }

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

                    if (!SystemInfo.supportsAsyncGPUReadback)
                    {
                        RaiseError(SourceToMatErrorCode.GPU_READBACK_UNSUPPORTED, string.Empty);
                        return;
                    }

                    bool granted = await budget.RunOutsideTimeoutAsync(
                        ct => WebCamTextureGrabberUtils.WaitForCameraPermissionAsync(hostLoopContext, ct),
                        cancellationToken);
                    if (!granted)
                    {
                        RaiseError(SourceToMatErrorCode.CAMERA_PERMISSION_DENIED, string.Empty);
                        return;
                    }

                    cancellationToken.ThrowIfCancellationRequested();
                    if (budget.IsExpired)
                    {
                        throw new OperationCanceledException();
                    }

                    if (!WebCamTextureGrabberUtils.TryCreateWebCamTexture(
                            DeviceName,
                            Width,
                            Height,
                            FPS,
                            RequestedIsFrontFacing,
                            Kind,
                            out _webCamDevice,
                            out _webCamTexture,
                            out SourceToMatErrorCode errorCode,
                            out string errorMessage))
                    {
                        RaiseError(errorCode, errorMessage);
                        return;
                    }

                    _webCamTexture.Play();

                    bool didUpdate = await SourceToMatHostWait.WaitUntilOnHostLoopAsync(
                        () => _webCamTexture.didUpdateThisFrame,
                        budget,
                        cancellationToken,
                        hostLoopContext);
                    if (!didUpdate)
                    {
                        throw new OperationCanceledException();
                    }

                    if (!CreateFrameResources())
                    {
                        CloseInternal();
                        return;
                    }

                    if (!await CaptureFirstFrameAsync(budget, cancellationToken, hostLoopContext))
                    {
                        CloseInternal();
                        return;
                    }

                    _webCamTexture.Stop();
                    _isPlaybackActive = false;
                    ResetCapturePipelineState();
                    _readbackGeneration = 0;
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
        /// During playback, begins capture when <see cref="WebCamTexture.didUpdateThisFrame"/> is true, then
        /// commits the latest completed readback when available. Returns <see langword="false"/> when no new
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

            if (!_isPlaybackActive)
            {
                return false;
            }

            if (IsOnMainThread())
            {
                TryBeginCaptureFromWebCamUpdate();

                if (TryCommitPendingCapture(out frame))
                {
                    return true;
                }
            }

            return false;
        }

        /// <inheritdoc/>
        /// <remarks>
        /// Returns the latest committed readback buffer without starting a new capture.
        /// <see cref="MatSourceBase"/> copies this buffer before orientation correction so the held
        /// readback stays raw for a later layout re-establishment.
        /// </remarks>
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

        /// <inheritdoc/>
        public bool TryGetMeta(string key, out object value)
        {
            return WebCamTextureGrabberUtils.TryGetMeta(key, _isOpen, _webCamTexture, _webCamDevice, out value);
        }

        /// <inheritdoc/>
        public bool TrySetMeta(string key, object value)
        {
            return WebCamTextureGrabberUtils.TrySetMeta(key, value, _isOpen, _webCamTexture, _webCamDevice);
        }

        /// <summary>
        /// Starts or resumes WebCam playback and frame delivery.
        /// </summary>
        public void BeginPlayback()
        {
            if (!_isOpen || _webCamTexture == null)
            {
                return;
            }

            _isPlaybackActive = true;
            ResetCapturePipelineState();
            _webCamTexture.Play();
        }

        /// <summary>
        /// Starts or resumes WebCam playback on the Unity main thread.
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
        /// Pauses WebCam playback while keeping the current frame buffer.
        /// </summary>
        public void PausePlayback()
        {
            if (!_isOpen || _webCamTexture == null)
            {
                return;
            }

            _isPlaybackActive = false;
            ResetCapturePipelineState();
            _readbackGeneration++;
            _webCamTexture.Pause();
        }

        /// <summary>
        /// Pauses WebCam playback on the Unity main thread.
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
        /// Stops WebCam playback and clears pending readback state.
        /// </summary>
        public void StopPlayback()
        {
            if (!_isOpen || _webCamTexture == null)
            {
                return;
            }

            _isPlaybackActive = false;
            _hasUnreportedFrame = false;
            ResetCapturePipelineState();
            _readbackGeneration++;
            _webCamTexture.Stop();
        }

        /// <summary>
        /// Stops WebCam playback on the Unity main thread.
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

        private bool IsOnMainThread()
        {
            return Thread.CurrentThread.ManagedThreadId == _mainThreadId;
        }

        private void RefreshOrientationMetadata()
        {
            if (!IsOnMainThread())
            {
                return;
            }

            WebCamTextureGrabberUtils.ReadOrientationMetadata(
                _webCamTexture,
                out _cachedVideoRotationAngle,
                out _cachedVideoVerticallyMirrored);
        }

        private bool CreateFrameResources()
        {
            if (_webCamTexture == null)
            {
                RaiseError(SourceToMatErrorCode.CAMERA_START_FAILED, ActiveDeviceName);
                return false;
            }

            int frameWidth = _webCamTexture.width;
            int frameHeight = _webCamTexture.height;
            if (frameWidth <= 0 || frameHeight <= 0)
            {
                RaiseError(SourceToMatErrorCode.CAMERA_START_FAILED, ActiveDeviceName);
                return false;
            }

            _renderTexture = new RenderTexture(frameWidth, frameHeight, 0, GraphicsFormat.R8G8B8A8_SRGB);
#if UNITY_2023_2_OR_NEWER
            if (!SystemInfo.IsFormatSupported(_renderTexture.graphicsFormat, GraphicsFormatUsage.ReadPixels))
#else
            if (!SystemInfo.IsFormatSupported(_renderTexture.graphicsFormat, FormatUsage.ReadPixels))
#endif
            {
                RaiseError(
                    SourceToMatErrorCode.RENDER_TARGET_FORMAT_UNSUPPORTED,
                    "graphicsFormat " + _renderTexture.graphicsFormat);
                return false;
            }

            _frameMat?.Dispose();
            _frameMat = new Mat(frameHeight, frameWidth, CvType.CV_8UC4);
            return true;
        }

        private async Task<bool> CaptureFirstFrameAsync(
            InitTimeoutBudget budget,
            CancellationToken cancellationToken,
            SynchronizationContext hostLoopContext)
        {
            if (_webCamTexture == null || _renderTexture == null || _frameMat == null || _frameMat.IsDisposed)
            {
                return false;
            }

            BlitWebCamToRenderTexture();

            var wait = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            AsyncGPUReadbackRequest request = default;

            AsyncGPUReadback.Request(_renderTexture, 0, completedRequest =>
            {
                request = completedRequest;
                wait.TrySetResult(true);
            });

            using (cancellationToken.Register(() => wait.TrySetCanceled(cancellationToken)))
            {
                bool completed = await SourceToMatHostWait.WaitUntilOnHostLoopAsync(
                    () => wait.Task.IsCompleted,
                    budget,
                    cancellationToken,
                    hostLoopContext);
                if (!completed)
                {
                    wait.TrySetCanceled();
                    throw new OperationCanceledException();
                }

                await wait.Task;
            }

            if (!CopyAsyncReadbackRequestToFrameMat(request))
            {
                return false;
            }

            RefreshOrientationMetadata();
            return true;
        }

        // Playback frame pipeline (see class remarks):
        //   BeginCapture -> OnAsyncReadbackComplete -> TryCommitPendingCapture (from TryGrab)

        private void TryBeginCaptureFromWebCamUpdate()
        {
            if (_webCamTexture == null || !_webCamTexture.isPlaying || !_webCamTexture.didUpdateThisFrame)
            {
                return;
            }

            BeginCapture();
        }

        /// <summary>
        /// Issues a GPU readback for the current WebCam frame when no capture is already in flight for this
        /// Unity frame.
        /// </summary>
        private void BeginCapture()
        {
            if (_webCamTexture == null || _renderTexture == null)
            {
                return;
            }

            int unityFrame = Time.frameCount;
            if (unityFrame == _inFlightCaptureUnityFrame)
            {
                return;
            }

            _inFlightCaptureUnityFrame = unityFrame;
            long captureSequence = ++_captureSequence;

            RefreshOrientationMetadata();
            BlitWebCamToRenderTexture();

            int generation = _readbackGeneration;
            AsyncGPUReadback.Request(_renderTexture, 0, request =>
            {
                OnAsyncReadbackComplete(request, generation, captureSequence);
            });
        }

        private void BlitWebCamToRenderTexture()
        {
#if UNITY_IOS && !UNITY_EDITOR
            Graphics.Blit(_webCamTexture, _renderTexture);
#else
            Graphics.Blit(_webCamTexture, _renderTexture, BLIT_FLIP_SCALE, BLIT_FLIP_OFFSET);
#endif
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

            if (!_isAsyncReadbackComplete)
            {
                return false;
            }

            if (!CopyAsyncReadbackRequestToFrameMat(_asyncGpuReadbackRequest))
            {
                ResetCapturePipelineState();
                return false;
            }

            _lastDeliveredCaptureSequence = _pendingCommitSequence;
            ResetCapturePipelineState();
            frame = _frameMat;
            return !frame.empty();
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
            _inFlightCaptureUnityFrame = -1;
            _pendingCommitSequence = -1;
        }

        private bool CopyAsyncReadbackRequestToFrameMat(AsyncGPUReadbackRequest request)
        {
            if (request.hasError)
            {
                RaiseError(SourceToMatErrorCode.GPU_READBACK_FAILED, "GPU readback failed while copying a WebCamTexture frame.");
                return false;
            }

            if (!request.done || _frameMat == null || _frameMat.IsDisposed)
            {
                return false;
            }

            MatBufferUtils.CopyToMat(request.GetData<byte>(), _frameMat);
            return !_frameMat.empty();
        }

        private void CloseInternal()
        {
            _isOpen = false;
            _isPlaybackActive = false;
            _hasUnreportedFrame = false;
            _lastDeliveredCaptureSequence = -1;
            _captureSequence = 0;
            _readbackGeneration = 0;
            _asyncGpuReadbackRequest = default;
            _cachedVideoRotationAngle = 0;
            _cachedVideoVerticallyMirrored = false;
            ResetCapturePipelineState();

            if (_webCamTexture != null)
            {
                WebCamTextureGrabberUtils.StopAndDestroyWebCamTexture(_webCamTexture);
                _webCamTexture = null;
            }

            if (_renderTexture != null)
            {
                _renderTexture.Release();
                UnityEngine.Object.DestroyImmediate(_renderTexture);
                _renderTexture = null;
            }

            _webCamDevice = default;
            _frameMat?.Dispose();
            _frameMat = null;
        }

        private void RaiseError(SourceToMatErrorCode errorCode, string message)
        {
            ErrorOccurred?.Invoke(errorCode, message);
        }
    }
}

#endif // !OPENCV_DONT_USE_WEBCAMTEXTURE_API
