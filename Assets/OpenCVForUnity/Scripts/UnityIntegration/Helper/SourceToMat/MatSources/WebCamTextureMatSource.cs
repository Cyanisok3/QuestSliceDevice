#if !OPENCV_DONT_USE_WEBCAMTEXTURE_API

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.Extensions.SourceToMat;
using OpenCVForUnity.Extensions.SourceToMat.Grabbers;
using OpenCVForUnity.UnityIntegration.Helper.SourceToMat.Grabbers;
using OpenCVForUnity.UnityIntegration.Helper.SourceToMat.Options;
using UnityEngine;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat
{
    /// <summary>
    /// Unity <c>WebCamTexture</c>-backed <see cref="MatSourceBase"/> that implements
    /// <see cref="IUnityCameraMatSource"/>, <see cref="ICameraFacingControllable"/>, and
    /// <see cref="IUnityCameraPoseProvider"/>.
    /// </summary>
    /// <remarks>
    /// Camera permission handling lives in the WebCam grabber <c>OpenAsync</c> path, not here.
    /// Orientation correction is applied through the injected <see cref="IFrameOrientationCorrector"/>.
    /// </remarks>
    public sealed class WebCamTextureMatSource :
        MatSourceBase,
        IUnityCameraMatSource,
        ICameraFacingControllable,
        IUnityCameraPoseProvider
    {
        // Private Fields
        private readonly IFrameGrabber _webCamGrabber;

        // Constructors
        /// <summary>
        /// Initializes a new instance of the <see cref="WebCamTextureMatSource"/> class.
        /// </summary>
        /// <param name="grabber">
        /// A <see cref="WebCamTextureFrameGrabber"/> or <see cref="WebCamTextureAsyncGPUReadbackFrameGrabber"/>.
        /// </param>
        /// <param name="orientationCorrector">
        /// Orientation corrector applied after grab. Must not be <see langword="null"/> for WebCam sources.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="grabber"/> or <paramref name="orientationCorrector"/> is <see langword="null"/>.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// <paramref name="grabber"/> is not a supported WebCam grabber type.
        /// </exception>
        public WebCamTextureMatSource(IFrameGrabber grabber, IFrameOrientationCorrector orientationCorrector)
            : base(grabber, orientationCorrector)
        {
            if (orientationCorrector == null)
            {
                throw new ArgumentNullException(nameof(orientationCorrector), "Parameter cannot be null.");
            }

            if (!(grabber is WebCamTextureFrameGrabber) && !(grabber is WebCamTextureAsyncGPUReadbackFrameGrabber))
            {
                throw new ArgumentException(
                    "Grabber must be WebCamTextureFrameGrabber or WebCamTextureAsyncGPUReadbackFrameGrabber.",
                    nameof(grabber));
            }

            _webCamGrabber = grabber;

            if (_webCamGrabber is ISourceToMatErrorSource errorSource)
            {
                errorSource.ErrorOccurred += OnGrabberError;
            }
        }

        // Public Properties
        /// <inheritdoc/>
        public string DeviceName
        {
            get
            {
                if (_webCamGrabber is WebCamTextureFrameGrabber syncGrabber)
                {
                    return syncGrabber.ActiveDeviceName;
                }

                if (_webCamGrabber is WebCamTextureAsyncGPUReadbackFrameGrabber asyncGrabber)
                {
                    return asyncGrabber.ActiveDeviceName;
                }

                return RequestedDeviceName ?? string.Empty;
            }
        }

        /// <inheritdoc/>
        public string RequestedDeviceName { get; set; } = string.Empty;

        /// <inheritdoc/>
        public int RequestedWidth { get; set; } = 640;

        /// <inheritdoc/>
        public int RequestedHeight { get; set; } = 480;

        /// <inheritdoc/>
        public float RequestedFPS { get; set; } = 30f;

        /// <inheritdoc/>
        public float FPS
        {
            get
            {
                if (_webCamGrabber is WebCamTextureFrameGrabber syncGrabber)
                {
                    return syncGrabber.EffectiveFPS;
                }

                if (_webCamGrabber is WebCamTextureAsyncGPUReadbackFrameGrabber asyncGrabber)
                {
                    return asyncGrabber.EffectiveFPS;
                }

                return 0f;
            }
        }

        /// <inheritdoc/>
        public bool RequestedIsFrontFacing { get; set; }

        /// <inheritdoc/>
        public bool IsFrontFacing =>
            _webCamGrabber is IWebCamFrameGrabMetadata metadata && metadata.IsFrontFacing;

        /// <inheritdoc/>
        public IReadOnlyList<CameraDeviceInfo> SupportedDevices =>
            WebCamTextureGrabberUtils.GetSupportedDevices();

        /// <inheritdoc/>
        public IReadOnlyList<UnityCameraDeviceInfo> SupportedUnityDevices =>
            WebCamTextureGrabberUtils.GetSupportedUnityDevices();

        /// <inheritdoc />
        /// <remarks>
        /// Shortcut for <see cref="GetSupportedResolutions(string)"/> with <see cref="RequestedDeviceName"/>.
        /// </remarks>
        public IReadOnlyList<CameraResolution> SupportedResolutions =>
            GetSupportedResolutions(RequestedDeviceName);

        /// <inheritdoc/>
        public Matrix4x4 CameraToWorldMatrix
        {
            get
            {
                Camera mainCamera = Camera.main;
                return mainCamera != null ? mainCamera.cameraToWorldMatrix : Matrix4x4.identity;
            }
        }

        /// <inheritdoc/>
        public Matrix4x4 ProjectionMatrix
        {
            get
            {
                Camera mainCamera = Camera.main;
                return mainCamera != null ? mainCamera.projectionMatrix : Matrix4x4.identity;
            }
        }

        // Public Methods
        /// <inheritdoc />
        /// <remarks>
        /// Reads modes from <see cref="WebCamDevice.availableResolutions"/>.
        /// Unity documents that property as available on iOS and Android only; on desktop and most
        /// other platforms it is <see langword="null"/>, so this method returns an empty list.
        /// When enumeration is unavailable, use <see cref="RequestedWidth"/>, <see cref="RequestedHeight"/>,
        /// and <see cref="RequestedFPS"/> to request a capture size via <c>WebCamTexture</c> construction.
        /// </remarks>
        public IReadOnlyList<CameraResolution> GetSupportedResolutions(string deviceNameOrIndex)
        {
            WebCamDevice[] devices = WebCamTexture.devices;
            if (devices == null || devices.Length == 0)
            {
                return Array.Empty<CameraResolution>();
            }

            if (!TryResolveDevice(devices, deviceNameOrIndex, out WebCamDevice device))
            {
                return Array.Empty<CameraResolution>();
            }

            Resolution[] resolutions = device.availableResolutions;
            if (resolutions == null || resolutions.Length == 0)
            {
                return Array.Empty<CameraResolution>();
            }

            var result = new CameraResolution[resolutions.Length];
            for (int i = 0; i < resolutions.Length; i++)
            {
                Resolution resolution = resolutions[i];
                result[i] = new CameraResolution(
                    resolution.width,
                    resolution.height,
#if UNITY_2022_2_OR_NEWER
                    (float)resolution.refreshRateRatio.value);
#else
                    (float)resolution.refreshRate);
#endif
            }

            return result;
        }

        /// <summary>
        /// Initializes the source using one-shot WebCam open options projected onto camera and facing settings.
        /// </summary>
        /// <param name="options">WebCam open options to project before initialization.</param>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>A task that completes when initialization finishes.</returns>
        public Task InitializeAsync(WebCamTextureOpenOptions options, CancellationToken cancellationToken = default)
        {
            if (options != null)
            {
                WebCamTextureOpenOptionsProjection.Apply(options, this, this);
                ApplyOpenOptionsToGrabber(options);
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
                await BeginGrabberPlaybackAsync(cancellationToken);
                return;
            }

            bool startFromReady = State == MatSourceState.Ready;
            bool resumeFromPause = State == MatSourceState.Paused;
            await base.PlayAsync(cancellationToken);

            if (startFromReady || resumeFromPause)
            {
                await BeginGrabberPlaybackAsync(cancellationToken);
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
            await PauseGrabberPlaybackAsync(cancellationToken);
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
            await StopGrabberPlaybackAsync(cancellationToken);
        }

        /// <inheritdoc/>
        protected override void SyncGrabberBeforeOpen()
        {
            var options = new WebCamTextureOpenOptions
            {
                DeviceName = RequestedDeviceName,
                Width = RequestedWidth,
                Height = RequestedHeight,
                FPS = RequestedFPS,
                IsFrontFacing = RequestedIsFrontFacing,
                Kind = ReadGrabberKind()
            };

            ApplyOpenOptionsToGrabber(options);
        }

        /// <inheritdoc/>
        protected override SourceToMatColorFormat InferGrabberColorFormat(Mat workingMat)
        {
            return SourceToMatColorFormat.RGBA;
        }

        // Internal Methods (Helper grabber rewire)
        /// <summary>
        /// Reads device kind from the injected grabber. Used when re-wiring grabbers in the helper.
        /// </summary>
        internal WebCamKind GetGrabberDeviceKind()
        {
            return ReadGrabberKind();
        }

        /// <summary>
        /// Writes device kind onto the injected grabber. Used when re-wiring grabbers in the helper.
        /// </summary>
        /// <param name="kind">Preferred Unity WebCam device kind.</param>
        internal void SetGrabberDeviceKind(WebCamKind kind)
        {
            if (_webCamGrabber is WebCamTextureFrameGrabber syncGrabber)
            {
                syncGrabber.Kind = kind;
                return;
            }

            if (_webCamGrabber is WebCamTextureAsyncGPUReadbackFrameGrabber asyncGrabber)
            {
                asyncGrabber.Kind = kind;
            }
        }

        // Private Methods
        private void ApplyOpenOptionsToGrabber(WebCamTextureOpenOptions options)
        {
            if (options == null)
            {
                throw new ArgumentNullException(nameof(options), "Parameter cannot be null.");
            }

            if (_webCamGrabber is WebCamTextureFrameGrabber syncGrabber)
            {
                syncGrabber.ApplyOpenOptions(options);
                return;
            }

            if (_webCamGrabber is WebCamTextureAsyncGPUReadbackFrameGrabber asyncGrabber)
            {
                asyncGrabber.ApplyOpenOptions(options);
            }
        }

        private WebCamKind ReadGrabberKind()
        {
            if (_webCamGrabber is WebCamTextureFrameGrabber syncGrabber)
            {
                return syncGrabber.Kind;
            }

            if (_webCamGrabber is WebCamTextureAsyncGPUReadbackFrameGrabber asyncGrabber)
            {
                return asyncGrabber.Kind;
            }

            return WebCamKind.WideAngle;
        }

        private Task BeginGrabberPlaybackAsync(CancellationToken cancellationToken)
        {
            if (_webCamGrabber is IUnityFrameGrabberPlayback playback)
            {
                return playback.BeginPlaybackAsync(cancellationToken);
            }

            return Task.CompletedTask;
        }

        private Task PauseGrabberPlaybackAsync(CancellationToken cancellationToken)
        {
            if (_webCamGrabber is IUnityFrameGrabberPlayback playback)
            {
                return playback.PausePlaybackAsync(cancellationToken);
            }

            return Task.CompletedTask;
        }

        private Task StopGrabberPlaybackAsync(CancellationToken cancellationToken)
        {
            if (_webCamGrabber is IUnityFrameGrabberPlayback playback)
            {
                return playback.StopPlaybackAsync(cancellationToken);
            }

            return Task.CompletedTask;
        }

        private static bool TryResolveDevice(
            WebCamDevice[] devices,
            string deviceNameOrIndex,
            out WebCamDevice device)
        {
            device = default;

            if (!string.IsNullOrEmpty(deviceNameOrIndex))
            {
                if (int.TryParse(deviceNameOrIndex, out int requestedDeviceIndex))
                {
                    if (requestedDeviceIndex >= 0 && requestedDeviceIndex < devices.Length)
                    {
                        device = devices[requestedDeviceIndex];
                        return true;
                    }
                }
                else
                {
                    for (int i = 0; i < devices.Length; i++)
                    {
                        if (devices[i].name == deviceNameOrIndex)
                        {
                            device = devices[i];
                            return true;
                        }
                    }
                }

                return false;
            }

            device = devices[0];
            return true;
        }

        private void OnGrabberError(SourceToMatErrorCode errorCode, string message)
        {
            RaiseError(errorCode, message);
        }
    }
}

#endif // !OPENCV_DONT_USE_WEBCAMTEXTURE_API
