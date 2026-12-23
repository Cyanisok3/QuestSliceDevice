#if !OPENCV_DONT_USE_WEBCAMTEXTURE_API

using System;
using System.Threading;
using System.Threading.Tasks;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.Extensions.SourceToMat;
using OpenCVForUnity.Extensions.SourceToMat.Grabbers;
using OpenCVForUnity.UnityIntegration.Helper.SourceToMat.Options;
using UnityEngine;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat.Grabbers
{
    /// <summary>
    /// Synchronous <see cref="WebCamTexture"/>-based <see cref="IFrameGrabber"/>.
    /// Returns a new frame from <see cref="TryGrab"/> only when <see cref="WebCamTexture.didUpdateThisFrame"/> is true
    /// (or when delivering the first frame captured during <see cref="OpenAsync"/>).
    /// The Open body runs inside <see cref="SourceToMatSynchronizationContextScope"/>.
    /// </summary>
    public sealed class WebCamTextureFrameGrabber :
        IFrameGrabber,
        IFrameGrabberLayoutFrame,
        IFrameGrabberOpenState,
        IWebCamFrameGrabMetadata,
        IMatMetaProperties,
        ISourceToMatErrorSource,
        IUnityFrameGrabberPlayback
    {
        // Private Fields
        private readonly int _mainThreadId;
        private readonly SynchronizationContext _mainThreadContext;

        private WebCamTexture _webCamTexture;
        private WebCamDevice _webCamDevice;
        private Color32[] _colors;
        private Mat _frameMat;
        private bool _isOpen;
        private bool _isPlaybackActive;
        private bool _hasUnreportedFrame;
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
        /// Initializes a new instance of the <see cref="WebCamTextureFrameGrabber"/> class.
        /// </summary>
        public WebCamTextureFrameGrabber()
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

                    if (!CreateFrameBufferFromTexture())
                    {
                        RaiseError(SourceToMatErrorCode.CAMERA_START_FAILED, ActiveDeviceName);
                        CloseInternal();
                        return;
                    }

                    OpenCVMatUnityUtils.WebCamTextureToMat(_webCamTexture, _frameMat, _colors, false);
                    RefreshOrientationMetadata();

                    _webCamTexture.Stop();
                    _isPlaybackActive = false;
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

            if (!_isPlaybackActive || _webCamTexture == null || !_webCamTexture.isPlaying)
            {
                return false;
            }

            if (!_webCamTexture.didUpdateThisFrame)
            {
                return false;
            }

            if (!IsOnMainThread())
            {
                return false;
            }

            if (!TryCopyWebCamTextureToFrameMat())
            {
                return false;
            }

            frame = _frameMat;
            return true;
        }

        /// <inheritdoc/>
        /// <remarks>
        /// Refreshes the held buffer from the current <see cref="WebCamTexture"/> on the main thread
        /// without waiting for <see cref="WebCamTexture.didUpdateThisFrame"/>, so layout re-establishment
        /// receives raw camera pixels rather than a previously orientation-corrected buffer.
        /// </remarks>
        public bool TryGetLayoutFrame(out Mat frame)
        {
            frame = null;

            if (!_isOpen || _frameMat == null || _frameMat.IsDisposed || _frameMat.empty())
            {
                return false;
            }

            TryCopyWebCamTextureToFrameMat();
            frame = _frameMat;
            return !frame.empty();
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
        /// Stops WebCam playback and clears the unreported-frame flag.
        /// </summary>
        public void StopPlayback()
        {
            if (!_isOpen || _webCamTexture == null)
            {
                return;
            }

            _isPlaybackActive = false;
            _hasUnreportedFrame = false;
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

        /// <summary>
        /// Copies the current <see cref="WebCamTexture"/> into <c>_frameMat</c> when called on the main thread.
        /// </summary>
        /// <returns>
        /// <see langword="true"/> when the copy succeeded and the buffer is non-empty;
        /// otherwise <see langword="false"/>.
        /// </returns>
        private bool TryCopyWebCamTextureToFrameMat()
        {
            if (!IsOnMainThread() || _webCamTexture == null || _frameMat == null || _frameMat.IsDisposed)
            {
                return false;
            }

            RefreshOrientationMetadata();
            OpenCVMatUnityUtils.WebCamTextureToMat(_webCamTexture, _frameMat, _colors, false);
            return !_frameMat.empty();
        }

        private bool CreateFrameBufferFromTexture()
        {
            if (_webCamTexture == null)
            {
                return false;
            }

            int frameWidth = _webCamTexture.width;
            int frameHeight = _webCamTexture.height;
            if (frameWidth <= 0 || frameHeight <= 0)
            {
                return false;
            }

            int pixelCount = frameWidth * frameHeight;
            if (_colors == null || _colors.Length != pixelCount)
            {
                _colors = new Color32[pixelCount];
            }

            _frameMat?.Dispose();
            _frameMat = new Mat(frameHeight, frameWidth, CvType.CV_8UC4);
            return true;
        }

        private void CloseInternal()
        {
            _isOpen = false;
            _isPlaybackActive = false;
            _hasUnreportedFrame = false;
            _cachedVideoRotationAngle = 0;
            _cachedVideoVerticallyMirrored = false;

            if (_webCamTexture != null)
            {
                WebCamTextureGrabberUtils.StopAndDestroyWebCamTexture(_webCamTexture);
                _webCamTexture = null;
            }

            _webCamDevice = default;
            _colors = null;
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
