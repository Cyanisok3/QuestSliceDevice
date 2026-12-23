#if !OPENCV_DONT_USE_WEBCAMTEXTURE_API

using System;
using System.Threading;
using System.Threading.Tasks;
using OpenCVForUnity.Extensions.SourceToMat;
using UnityEngine;

#if UNITY_ANDROID && !UNITY_EDITOR
using UnityEngine.Android;
#endif

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat.Grabbers
{
    /// <summary>
    /// Shared WebCam permission, device resolution, enumeration, and autofocus meta helpers for WebCam grabbers.
    /// </summary>
    public static class WebCamTextureGrabberUtils
    {
        // Constants
        private const float PERMISSION_SETTLE_SECONDS = 0.25f;

#if UNITY_6000_5_OR_NEWER
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
        private static readonly WebCamKind[] PRIORITIZED_KINDS =
        {
            WebCamKind.WideAngle,
            WebCamKind.Telephoto,
            WebCamKind.UltraWideAngle,
            WebCamKind.ColorAndDepth
        };

        // Public Methods
        /// <summary>
        /// Waits for camera permission on platforms that require it.
        /// Editor and unsupported platforms return <see langword="true"/> immediately.
        /// </summary>
        /// <param name="hostLoopContext">
        /// Host-loop <see cref="SynchronizationContext"/> from
        /// <see cref="SourceToMatHostMarshaling.ResolveCapturedSynchronizationContext"/>.
        /// Used with <see cref="SourceToMatSynchronizationContextScope"/> and
        /// <see cref="SourceToMatHostMarshaling.YieldCapturedSynchronizationContextAsync"/> while polling
        /// <see cref="Application.RequestUserAuthorization"/> on WebGL and mobile.
        /// </param>
        /// <param name="cancellationToken">Cancellation token for the wait.</param>
        /// <returns><see langword="true"/> when camera access is authorized; otherwise <see langword="false"/>.</returns>
        public static async Task<bool> WaitForCameraPermissionAsync(
            SynchronizationContext hostLoopContext,
            CancellationToken cancellationToken)
        {
#if (UNITY_IOS || UNITY_WEBGL || UNITY_ANDROID) && !UNITY_EDITOR
#if (UNITY_IOS || UNITY_WEBGL) && UNITY_2018_1_OR_NEWER
            UserAuthorization mode = UserAuthorization.WebCam;
            if (!Application.HasUserAuthorization(mode))
            {
                using (new SourceToMatSynchronizationContextScope(hostLoopContext))
                {
                    AsyncOperation request = Application.RequestUserAuthorization(mode);
                    while (request != null && !request.isDone)
                    {
                        cancellationToken.ThrowIfCancellationRequested();
                        await SourceToMatHostMarshaling.YieldCapturedSynchronizationContextAsync(
                            hostLoopContext,
                            cancellationToken);
                    }

                    await WaitBriefPermissionSettleAsync(hostLoopContext, cancellationToken);
                }
            }

            return Application.HasUserAuthorization(mode);
#elif UNITY_ANDROID && UNITY_2018_3_OR_NEWER
            string permission = Permission.Camera;
            if (!Permission.HasUserAuthorizedPermission(permission))
            {
                Permission.RequestUserPermission(permission);
                using (new SourceToMatSynchronizationContextScope(hostLoopContext))
                {
                    await WaitBriefPermissionSettleAsync(hostLoopContext, cancellationToken);
                }
            }

            return Permission.HasUserAuthorizedPermission(permission);
#else
            await Task.CompletedTask;
            return true;
#endif
#else
            await Task.CompletedTask;
            return true;
#endif
        }

        /// <summary>
        /// Resolves a WebCam device and creates a <see cref="WebCamTexture"/> from open settings.
        /// </summary>
        /// <param name="deviceName">Requested device name or index string; may be null or empty.</param>
        /// <param name="width">Requested width.</param>
        /// <param name="height">Requested height.</param>
        /// <param name="fps">Requested FPS; values less than 0 omit the FPS constructor argument.</param>
        /// <param name="isFrontFacing">Preferred facing when resolving by kind.</param>
        /// <param name="kind">Preferred kind tried before the default kind priority list.</param>
        /// <param name="webCamDevice">When this method returns <see langword="true"/>, the selected device.</param>
        /// <param name="webCamTexture">When this method returns <see langword="true"/>, the created texture (not yet playing).</param>
        /// <param name="errorCode">When this method returns <see langword="false"/>, the failure code.</param>
        /// <param name="errorMessage">When this method returns <see langword="false"/>, an optional message.</param>
        /// <returns><see langword="true"/> when a texture was created; otherwise <see langword="false"/>.</returns>
        public static bool TryCreateWebCamTexture(
            string deviceName,
            int width,
            int height,
            float fps,
            bool isFrontFacing,
            WebCamKind kind,
            out WebCamDevice webCamDevice,
            out WebCamTexture webCamTexture,
            out SourceToMatErrorCode errorCode,
            out string errorMessage)
        {
            webCamDevice = default;
            webCamTexture = null;
            errorCode = SourceToMatErrorCode.UNKNOWN;
            errorMessage = string.Empty;

            WebCamDevice[] devices = WebCamTexture.devices;
            if (devices == null || devices.Length == 0)
            {
                errorCode = SourceToMatErrorCode.CAMERA_DEVICE_NOT_EXIST;
                errorMessage = deviceName ?? string.Empty;
                return false;
            }

            if (!string.IsNullOrEmpty(deviceName))
            {
                if (int.TryParse(deviceName, out int requestedDeviceIndex))
                {
                    if (requestedDeviceIndex >= 0 && requestedDeviceIndex < devices.Length)
                    {
                        webCamDevice = devices[requestedDeviceIndex];
                        webCamTexture = CreateTexture(webCamDevice.name, width, height, fps);
                        return true;
                    }
                }
                else
                {
                    for (int cameraIndex = 0; cameraIndex < devices.Length; cameraIndex++)
                    {
                        if (devices[cameraIndex].name == deviceName)
                        {
                            webCamDevice = devices[cameraIndex];
                            webCamTexture = CreateTexture(webCamDevice.name, width, height, fps);
                            return true;
                        }
                    }
                }
            }

            if (TryFindDeviceByKindAndFacing(devices, kind, isFrontFacing, out webCamDevice))
            {
                webCamTexture = CreateTexture(webCamDevice.name, width, height, fps);
                return true;
            }

            for (int i = 0; i < PRIORITIZED_KINDS.Length; i++)
            {
                WebCamKind prioritizedKind = PRIORITIZED_KINDS[i];
                if (prioritizedKind == kind)
                {
                    continue;
                }

                if (TryFindDeviceByKindAndFacing(devices, prioritizedKind, isFrontFacing, out webCamDevice))
                {
                    webCamTexture = CreateTexture(webCamDevice.name, width, height, fps);
                    return true;
                }
            }

            webCamDevice = devices[0];
            webCamTexture = CreateTexture(webCamDevice.name, width, height, fps);
            return true;
        }

        /// <summary>
        /// Enumerates Unity WebCam devices as <see cref="UnityCameraDeviceInfo"/> entries.
        /// </summary>
        /// <returns>A new array of device infos; empty when no devices are available.</returns>
        public static UnityCameraDeviceInfo[] GetSupportedUnityDevices()
        {
            WebCamDevice[] devices = WebCamTexture.devices;
            if (devices == null || devices.Length == 0)
            {
                return Array.Empty<UnityCameraDeviceInfo>();
            }

            var result = new UnityCameraDeviceInfo[devices.Length];
            for (int i = 0; i < devices.Length; i++)
            {
                WebCamDevice device = devices[i];
                result[i] = new UnityCameraDeviceInfo(i, device.name, device.isFrontFacing, device.kind);
            }

            return result;
        }

        /// <summary>
        /// Reads orientation metadata from an active <see cref="WebCamTexture"/>.
        /// Must be called from the Unity main thread.
        /// </summary>
        /// <param name="webCamTexture">The active texture; may be <see langword="null"/>.</param>
        /// <param name="videoRotationAngle">The reported rotation angle in degrees.</param>
        /// <param name="videoVerticallyMirrored">Whether the video is vertically mirrored.</param>
        public static void ReadOrientationMetadata(
            WebCamTexture webCamTexture,
            out int videoRotationAngle,
            out bool videoVerticallyMirrored)
        {
            if (webCamTexture == null)
            {
                videoRotationAngle = 0;
                videoVerticallyMirrored = false;
                return;
            }

            videoRotationAngle = webCamTexture.videoRotationAngle;
            videoVerticallyMirrored = webCamTexture.videoVerticallyMirrored;
        }

        /// <summary>
        /// Stops and destroys a <see cref="WebCamTexture"/> so the exclusive camera device is released.
        /// </summary>
        /// <remarks>
        /// Always calls <see cref="WebCamTexture.Stop"/> before <see cref="UnityEngine.Object.DestroyImmediate(UnityEngine.Object)"/>.
        /// During scene unload, <see cref="WebCamTexture.isPlaying"/> can be <see langword="false"/> while the OS
        /// device is still held; gating Stop on <c>isPlaying</c> leaves the camera locked across <c>LoadScene</c>.
        /// Pause also leaves <c>isPlaying</c> false without releasing the device.
        /// Immediate destroy is required so Heavy re-init and PlayMode tests can reopen without waiting for
        /// end-of-frame <see cref="UnityEngine.Object.Destroy(UnityEngine.Object)"/>.
        /// </remarks>
        /// <param name="webCamTexture">The texture to stop and destroy; ignored when null.</param>
        public static void StopAndDestroyWebCamTexture(WebCamTexture webCamTexture)
        {
            if (webCamTexture == null)
            {
                return;
            }

            // Do not gate on isPlaying: scene unload / Pause can report false while the device is held.
            webCamTexture.Stop();
            UnityEngine.Object.DestroyImmediate(webCamTexture);
        }

        /// <summary>
        /// Enumerates WebCam devices as engine-agnostic <see cref="CameraDeviceInfo"/> entries.
        /// </summary>
        /// <returns>A new array of device infos; empty when no devices are available.</returns>
        public static CameraDeviceInfo[] GetSupportedDevices()
        {
            WebCamDevice[] devices = WebCamTexture.devices;
            if (devices == null || devices.Length == 0)
            {
                return Array.Empty<CameraDeviceInfo>();
            }

            var result = new CameraDeviceInfo[devices.Length];
            for (int i = 0; i < devices.Length; i++)
            {
                result[i] = new CameraDeviceInfo(i, devices[i].name);
            }

            return result;
        }

        /// <summary>
        /// Attempts to get a WebCam autofocus meta value.
        /// </summary>
        /// <param name="key">Meta key.</param>
        /// <param name="isOpen">Whether the grabber is open.</param>
        /// <param name="webCamTexture">Active texture; may be null.</param>
        /// <param name="webCamDevice">Active device.</param>
        /// <param name="value">Retrieved value when this method returns <see langword="true"/>.</param>
        /// <returns><see langword="true"/> when the key is supported and a value is available.</returns>
        public static bool TryGetMeta(
            string key,
            bool isOpen,
            WebCamTexture webCamTexture,
            WebCamDevice webCamDevice,
            out object value)
        {
            value = null;

            if (string.IsNullOrEmpty(key))
            {
                return false;
            }

            if (key == SourceToMatUnityMetaKeys.IS_AUTO_FOCUS_POINT_SUPPORTED)
            {
                if (!isOpen)
                {
                    return false;
                }

                value = webCamDevice.isAutoFocusPointSupported;
                return true;
            }

            if (key == SourceToMatUnityMetaKeys.AUTO_FOCUS_POINT)
            {
                if (!isOpen || webCamTexture == null || !webCamTexture.isPlaying)
                {
                    return false;
                }

                if (!webCamDevice.isAutoFocusPointSupported)
                {
                    return false;
                }

                value = webCamTexture.autoFocusPoint;
                return true;
            }

            return false;
        }

        /// <summary>
        /// Attempts to set a WebCam autofocus meta value.
        /// </summary>
        /// <param name="key">Meta key.</param>
        /// <param name="value">Value to set; <see langword="null"/> means continuous autofocus for the autofocus point key.</param>
        /// <param name="isOpen">Whether the grabber is open.</param>
        /// <param name="webCamTexture">Active texture; may be null.</param>
        /// <param name="webCamDevice">Active device.</param>
        /// <returns><see langword="true"/> when the key is supported and the value was applied.</returns>
        public static bool TrySetMeta(
            string key,
            object value,
            bool isOpen,
            WebCamTexture webCamTexture,
            WebCamDevice webCamDevice)
        {
            if (string.IsNullOrEmpty(key))
            {
                return false;
            }

            if (key == SourceToMatUnityMetaKeys.IS_AUTO_FOCUS_POINT_SUPPORTED)
            {
                return false;
            }

            if (key == SourceToMatUnityMetaKeys.AUTO_FOCUS_POINT)
            {
                if (!isOpen || webCamTexture == null || !webCamTexture.isPlaying)
                {
                    return false;
                }

                if (!webCamDevice.isAutoFocusPointSupported)
                {
                    return false;
                }

                if (value == null)
                {
                    webCamTexture.autoFocusPoint = null;
                    return true;
                }

                if (value is Vector2 point)
                {
                    webCamTexture.autoFocusPoint = point;
                    return true;
                }

                return false;
            }

            return false;
        }

        // Private Methods
        private static async Task WaitBriefPermissionSettleAsync(
            SynchronizationContext hostLoopContext,
            CancellationToken cancellationToken)
        {
            float timeElapsed = 0f;
            while (timeElapsed <= PERMISSION_SETTLE_SECONDS)
            {
                cancellationToken.ThrowIfCancellationRequested();
                await SourceToMatHostMarshaling.YieldCapturedSynchronizationContextAsync(
                    hostLoopContext,
                    cancellationToken);

                timeElapsed += Time.deltaTime;
            }
        }

        private static bool TryFindDeviceByKindAndFacing(
            WebCamDevice[] devices,
            WebCamKind kind,
            bool isFrontFacing,
            out WebCamDevice webCamDevice)
        {
            for (int i = 0; i < devices.Length; i++)
            {
                WebCamDevice device = devices[i];
                if (device.kind == kind && device.isFrontFacing == isFrontFacing)
                {
                    webCamDevice = device;
                    return true;
                }
            }

            webCamDevice = default;
            return false;
        }

        private static WebCamTexture CreateTexture(string deviceName, int width, int height, float fps)
        {
            if (fps < 0f)
            {
                return new WebCamTexture(deviceName, width, height);
            }

            return new WebCamTexture(deviceName, width, height, (int)fps);
        }
    }
}

#endif // !OPENCV_DONT_USE_WEBCAMTEXTURE_API
