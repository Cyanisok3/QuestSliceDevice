#if !OPENCV_DONT_USE_WEBCAMTEXTURE_API

using OpenCVForUnity.CoreModule;
using OpenCVForUnity.Extensions.SourceToMat;
using OpenCVForUnity.Extensions.SourceToMat.Grabbers;
#if !UNITY_EDITOR && UNITY_WEBGL
using OpenCVForUnity.ImgprocModule;
#endif
using OpenCVForUnity.UnityIntegration.Helper.SourceToMat.Grabbers;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat.Orientation
{
    /// <summary>
    /// Applies WebCam-specific orientation correction after <see cref="IFrameGrabber.TryGrab"/>.
    /// </summary>
    /// <remarks>
    /// Applies flip and rotation for WebCam grabber frames after <see cref="IFrameGrabber.TryGrab"/>
    /// (<c>FlipAndRotateMat</c> / <c>FlipMat</c> / <c>NeedsRotatedFrameMat</c>).
    /// When a rotated buffer is supplied, in-place flips on the source are undone after the rotate/resize
    /// so the source Mat can remain a raw grabber frame.
    /// User-specified <c>FlipVertical</c> / <c>FlipHorizontal</c> / <c>Rotate90Degree</c> are not applied here;
    /// those remain on <see cref="IMatTransformable"/> / <see cref="MatSourceBase"/>.
    /// Display orientation prefers <see cref="NotifyDisplayOrientationChanged"/>; when never notified,
    /// <see cref="Apply"/> falls back to <see cref="Screen.orientation"/>.
    /// Sync and AsyncGPU WebCam grabbers share one corrector instance; AsyncGPU uses the same pixel-order
    /// offsets as the sync grabber path.
    /// </remarks>
    public sealed class WebCamFrameOrientationCorrector : IFrameOrientationCorrector
    {
        // Private Fields
        private bool _hasNotifiedDisplayOrientation;
        private int _notifiedDisplayOrientation;
        // Cached on the Unity main thread (NotifyDisplayOrientationChanged). ProcessFrame may run
        // off-thread during AsyncGPU init and must not call FindObjectsOfTypeAll / Screen.orientation.
        private bool _isScreenOrientationCorrect = ResolveDefaultIsScreenOrientationCorrect();

        // Public Methods
        /// <summary>
        /// Returns whether a secondary buffer sized for 90-degree rotation is required.
        /// </summary>
        /// <param name="grabber">The active frame grabber supplying orientation metadata.</param>
        /// <returns><see langword="true"/> when a rotated buffer is required; otherwise <see langword="false"/>.</returns>
        public bool NeedsRotatedBuffer(IFrameGrabber grabber)
        {
            if (!TryGetWebCamMetadata(grabber, out _, out _, out _))
            {
                return false;
            }

            ScreenOrientation screenOrientation = ResolveScreenOrientation();
            return NeedsRotatedBufferForScreenOrientation(screenOrientation);
        }

        /// <summary>
        /// Applies orientation correction to the working frame.
        /// </summary>
        /// <param name="workingMat">
        /// The frame to correct. May be modified in place when <paramref name="rotatedBuffer"/> is not used.
        /// Do not pass a grabber-owned buffer that must remain raw for a later layout re-establishment.
        /// </param>
        /// <param name="rotatedBuffer">A reusable buffer for 90-degree rotation, or <see langword="null"/> when not required.</param>
        /// <param name="grabber">The active frame grabber supplying orientation metadata.</param>
        /// <returns>The <see cref="Mat"/> to pass to the color-conversion pipeline.</returns>
        public Mat Apply(Mat workingMat, Mat rotatedBuffer, IFrameGrabber grabber)
        {
            if (workingMat == null)
            {
                throw new System.ArgumentNullException(nameof(workingMat), "Parameter cannot be null.");
            }

            if (!TryGetWebCamMetadata(grabber, out int videoRotationAngle, out bool isFrontFacing, out _))
            {
                return workingMat;
            }

            ScreenOrientation screenOrientation = ResolveScreenOrientation();
            bool needsRotatedBuffer = NeedsRotatedBufferForScreenOrientation(screenOrientation);
            ResolveAdditionalFlips(grabber, needsRotatedBuffer, out bool flipVertical, out bool flipHorizontal);

            // Caller supplies a swapped-size dest only when this corrector needs a 90-degree buffer.
            // User Rotate90Degree uses a separate MatSourceBase buffer and is not passed here.
            Mat orientationRotatedBuffer = needsRotatedBuffer ? rotatedBuffer : null;

            return FlipAndRotateMat(
                workingMat,
                orientationRotatedBuffer,
                flipVertical,
                flipHorizontal,
                isFrontFacing,
                videoRotationAngle,
                screenOrientation,
                _isScreenOrientationCorrect,
                IsVideoRotationAngleCorrect());
        }

        /// <summary>
        /// Notifies the corrector that the host display orientation changed.
        /// Must be called from the Unity main thread.
        /// </summary>
        /// <param name="orientation">The host display-orientation enumeration raw value.</param>
        public void NotifyDisplayOrientationChanged(int orientation)
        {
            _hasNotifiedDisplayOrientation = true;
            _notifiedDisplayOrientation = orientation;
            RefreshScreenOrientationCorrectCache();
        }

        // Private Methods
        private ScreenOrientation ResolveScreenOrientation()
        {
            if (_hasNotifiedDisplayOrientation)
            {
                return (ScreenOrientation)_notifiedDisplayOrientation;
            }

            // Fallback only when the host has not notified yet; prefer NotifyDisplayOrientationChanged.
            return Screen.orientation;
        }

        private bool NeedsRotatedBufferForScreenOrientation(ScreenOrientation screenOrientation)
        {
#if !UNITY_EDITOR && UNITY_WEBGL
            return screenOrientation == ScreenOrientation.Portrait
                || screenOrientation == ScreenOrientation.PortraitUpsideDown;
#else
            if (!_isScreenOrientationCorrect)
            {
                return false;
            }

            return screenOrientation == ScreenOrientation.Portrait
                || screenOrientation == ScreenOrientation.PortraitUpsideDown;
#endif
        }

        private void RefreshScreenOrientationCorrectCache()
        {
            _isScreenOrientationCorrect = ResolveDefaultIsScreenOrientationCorrect();
#if UNITY_EDITOR
            if (IsDeviceSimulatorActive())
            {
                _isScreenOrientationCorrect = true;
            }
#endif
        }

        private static bool ResolveDefaultIsScreenOrientationCorrect()
        {
#if UNITY_EDITOR || UNITY_STANDALONE
            return false;
#else
            return true;
#endif
        }

        private static bool IsVideoRotationAngleCorrect()
        {
#if UNITY_EDITOR || UNITY_STANDALONE || UNITY_WEBGL
            return false;
#else
            return true;
#endif
        }

        private static void ResolveAdditionalFlips(
            IFrameGrabber grabber,
            bool needsRotatedBuffer,
            out bool flipVertical,
            out bool flipHorizontal)
        {
            // AsyncGPU readback already applies a vertical flip via Graphics.Blit (except iOS).
            // Match WebCamTextureAsyncGPUReadbackFrameGrabber flip offsets when user flips are false.
            if (!(grabber is WebCamTextureAsyncGPUReadbackFrameGrabber))
            {
                flipVertical = false;
                flipHorizontal = false;
                return;
            }

#if (UNITY_IOS || UNITY_ANDROID) && !UNITY_EDITOR
            if (needsRotatedBuffer)
            {
                flipVertical = false;
                flipHorizontal = true;
            }
            else
            {
                flipVertical = true;
                flipHorizontal = false;
            }
#else
            flipVertical = true;
            flipHorizontal = false;
#endif
        }

        private static bool TryGetWebCamMetadata(
            IFrameGrabber grabber,
            out int videoRotationAngle,
            out bool isFrontFacing,
            out bool videoVerticallyMirrored)
        {
            if (grabber is IWebCamFrameGrabMetadata metadata)
            {
                videoRotationAngle = metadata.VideoRotationAngle;
                isFrontFacing = metadata.IsFrontFacing;
                videoVerticallyMirrored = metadata.VideoVerticallyMirrored;
                return true;
            }

            videoRotationAngle = 0;
            isFrontFacing = false;
            videoVerticallyMirrored = false;
            return false;
        }

        private static Mat FlipAndRotateMat(
            Mat frameMat,
            Mat rotatedFrameMat,
            bool flipVertical,
            bool flipHorizontal,
            bool isFrontFacing,
            int videoRotationAngle,
            ScreenOrientation screenOrientation,
            bool isScreenOrientationCorrect,
            bool isVideoRotationAngleCorrect)
        {
#if !UNITY_EDITOR && UNITY_WEBGL
            FlipMat(frameMat, flipVertical, flipHorizontal, isFrontFacing, videoRotationAngle);

            bool isPortrait = screenOrientation == ScreenOrientation.Portrait
                || screenOrientation == ScreenOrientation.PortraitUpsideDown;
            if (!isPortrait)
            {
                return frameMat;
            }

            if (rotatedFrameMat == null)
            {
                return frameMat;
            }

            Imgproc.resize(frameMat, rotatedFrameMat, rotatedFrameMat.size());
            FlipMat(frameMat, flipVertical, flipHorizontal, isFrontFacing, videoRotationAngle);
            return rotatedFrameMat;
#else
            if (isScreenOrientationCorrect && isVideoRotationAngleCorrect)
            {
                if (rotatedFrameMat != null)
                {
                    if (screenOrientation == ScreenOrientation.Portrait
                        || screenOrientation == ScreenOrientation.PortraitUpsideDown)
                    {
                        if (isFrontFacing)
                        {
                            FlipMat(frameMat, !flipHorizontal, !flipVertical, isFrontFacing, videoRotationAngle);
                        }
                        else
                        {
                            FlipMat(frameMat, flipHorizontal, flipVertical, isFrontFacing, videoRotationAngle);
                        }
                    }
                    else
                    {
                        FlipMat(frameMat, flipVertical, flipHorizontal, isFrontFacing, videoRotationAngle);
                    }

                    Core.rotate(frameMat, rotatedFrameMat, Core.ROTATE_90_CLOCKWISE);
                    RestoreFlipAfterRotatedOutput(
                        frameMat,
                        flipVertical,
                        flipHorizontal,
                        isFrontFacing,
                        videoRotationAngle,
                        screenOrientation,
                        isScreenOrientationCorrect,
                        isVideoRotationAngleCorrect);
                    return rotatedFrameMat;
                }

                if (screenOrientation == ScreenOrientation.Portrait
                    || screenOrientation == ScreenOrientation.PortraitUpsideDown)
                {
                    if (isFrontFacing)
                    {
                        FlipMat(frameMat, flipHorizontal, flipVertical, isFrontFacing, videoRotationAngle);
                    }
                    else
                    {
                        FlipMat(frameMat, !flipHorizontal, !flipVertical, isFrontFacing, videoRotationAngle);
                    }
                }
                else
                {
                    FlipMat(frameMat, flipVertical, flipHorizontal, isFrontFacing, videoRotationAngle);
                }

                return frameMat;
            }

            FlipMat(frameMat, flipVertical, flipHorizontal, isFrontFacing, videoRotationAngle);
            if (rotatedFrameMat != null)
            {
                Core.rotate(frameMat, rotatedFrameMat, Core.ROTATE_90_CLOCKWISE);
                FlipMat(frameMat, flipVertical, flipHorizontal, isFrontFacing, videoRotationAngle);
                return rotatedFrameMat;
            }

            return frameMat;
#endif
        }

#if UNITY_EDITOR || !UNITY_WEBGL
        /// <summary>
        /// Re-applies the same in-place flip used before writing <c>rotatedFrameMat</c> so the source stays raw.
        /// </summary>
        private static void RestoreFlipAfterRotatedOutput(
            Mat frameMat,
            bool flipVertical,
            bool flipHorizontal,
            bool isFrontFacing,
            int videoRotationAngle,
            ScreenOrientation screenOrientation,
            bool isScreenOrientationCorrect,
            bool isVideoRotationAngleCorrect)
        {
            if (!(isScreenOrientationCorrect && isVideoRotationAngleCorrect))
            {
                FlipMat(frameMat, flipVertical, flipHorizontal, isFrontFacing, videoRotationAngle);
                return;
            }

            if (screenOrientation == ScreenOrientation.Portrait
                || screenOrientation == ScreenOrientation.PortraitUpsideDown)
            {
                if (isFrontFacing)
                {
                    FlipMat(frameMat, !flipHorizontal, !flipVertical, isFrontFacing, videoRotationAngle);
                }
                else
                {
                    FlipMat(frameMat, flipHorizontal, flipVertical, isFrontFacing, videoRotationAngle);
                }

                return;
            }

            FlipMat(frameMat, flipVertical, flipHorizontal, isFrontFacing, videoRotationAngle);
        }
#endif

        /// <summary>
        /// Flips the input Mat for WebCamTexture / Mat pixel-order and facing / rotation metadata.
        /// The initial flipCode is 0 (vertical flip) because WebCamTexture and Mat pixel order are reversed.
        /// </summary>
        private static void FlipMat(
            Mat mat,
            bool flipVertical,
            bool flipHorizontal,
            bool isFrontFacing,
            int videoRotationAngle)
        {
            // Flip code constants for OpenCV Core.flip.
            const int FLIP_NONE = 0;
            const int FLIP_VERTICAL = 1;
            const int FLIP_HORIZONTAL = -1;
            const int FLIP_BOTH = int.MinValue;

            int flipCode = FLIP_NONE;

            if (isFrontFacing)
            {
                if (videoRotationAngle == 0 || videoRotationAngle == 90)
                {
                    flipCode = FLIP_HORIZONTAL;
                }
                else if (videoRotationAngle == 180 || videoRotationAngle == 270)
                {
                    flipCode = FLIP_BOTH;
                }
            }
            else
            {
                if (videoRotationAngle == 180 || videoRotationAngle == 270)
                {
                    flipCode = FLIP_VERTICAL;
                }
            }

            if (flipVertical)
            {
                if (flipCode == FLIP_BOTH)
                {
                    flipCode = FLIP_NONE;
                }
                else if (flipCode == FLIP_NONE)
                {
                    flipCode = FLIP_BOTH;
                }
                else if (flipCode == FLIP_VERTICAL)
                {
                    flipCode = FLIP_HORIZONTAL;
                }
                else if (flipCode == FLIP_HORIZONTAL)
                {
                    flipCode = FLIP_VERTICAL;
                }
            }

            if (flipHorizontal)
            {
                if (flipCode == FLIP_BOTH)
                {
                    flipCode = FLIP_VERTICAL;
                }
                else if (flipCode == FLIP_NONE)
                {
                    flipCode = FLIP_HORIZONTAL;
                }
                else if (flipCode == FLIP_VERTICAL)
                {
                    flipCode = FLIP_BOTH;
                }
                else if (flipCode == FLIP_HORIZONTAL)
                {
                    flipCode = FLIP_NONE;
                }
            }

            if (flipCode > FLIP_BOTH)
            {
                Core.flip(mat, mat, flipCode);
            }
        }

#if UNITY_EDITOR
        private static bool IsDeviceSimulatorActive()
        {
            foreach (EditorWindow window in Resources.FindObjectsOfTypeAll<EditorWindow>())
            {
                string windowType = window.GetType().ToString();
                if (windowType.Contains("DeviceSimulator") || window.titleContent.text.Contains("Simulator"))
                {
                    return true;
                }
            }

            return false;
        }
#endif
    }
}

#endif // !OPENCV_DONT_USE_WEBCAMTEXTURE_API
