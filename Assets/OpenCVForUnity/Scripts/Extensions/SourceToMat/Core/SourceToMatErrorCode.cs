namespace OpenCVForUnity.Extensions.SourceToMat
{
    /// <summary>
    /// Error codes reported by SourceToMat sources through the error event.
    /// Expected runtime failures use these codes instead of <see cref="SourceToMatException"/>.
    /// </summary>
    public enum SourceToMatErrorCode : int
    {
        /// <summary>
        /// Unclassified failure. Use when no more specific code applies; details belong in the event message.
        /// </summary>
        UNKNOWN = 0,

        // --- Camera (init / device) ---

        /// <summary>
        /// No camera devices are available.
        /// </summary>
        CAMERA_DEVICE_NOT_EXIST,

        /// <summary>
        /// Camera access was denied by the platform (permission not granted).
        /// </summary>
        CAMERA_PERMISSION_DENIED,

        /// <summary>
        /// The requested camera device name or index was not found in the device list.
        /// </summary>
        CAMERA_DEVICE_NOT_FOUND,

        /// <summary>
        /// A camera device exists but could not be opened (for example, the host capture API or OpenCV <c>VideoCapture.open</c> failed).
        /// </summary>
        CAMERA_CANT_OPEN,

        /// <summary>
        /// The requested width, height, or frame rate is not supported by the selected camera device.
        /// </summary>
        CAMERA_RESOLUTION_UNSUPPORTED,

        /// <summary>
        /// Camera capture was created but did not start delivering frames (other than init timeout).
        /// </summary>
        CAMERA_START_FAILED,

        // --- Video file (OpenCV / path) ---

        /// <summary>
        /// The requested video file path does not resolve to an existing file.
        /// </summary>
        VIDEO_FILE_NOT_EXIST,

        /// <summary>
        /// The video file exists but could not be opened (for example, OpenCV <c>VideoCapture.isOpened()</c> is false).
        /// </summary>
        VIDEO_FILE_CANT_OPEN,

        /// <summary>
        /// The file path string is set but the full path could not be resolved by the host environment.
        /// </summary>
        FILE_PATH_NOT_RESOLVED,

        // --- Image file ---

        /// <summary>
        /// The requested image file path does not resolve to an existing file.
        /// </summary>
        IMAGE_FILE_NOT_EXIST,

        /// <summary>
        /// The image file exists but could not be read (for example, <c>Imgcodecs.imread</c> failed).
        /// </summary>
        IMAGE_FILE_CANT_OPEN,

        /// <summary>
        /// The image file exists but decoded to an empty or invalid matrix (corrupt or unsupported image data).
        /// </summary>
        IMAGE_FILE_INVALID,

        // --- Host video pipeline ---

        /// <summary>
        /// The host video player reported an error during prepare or playback.
        /// </summary>
        HOST_VIDEO_ERROR,

        /// <summary>
        /// Host video prepare did not complete successfully before initialization finished or timed out.
        /// </summary>
        HOST_VIDEO_PREPARE_FAILED,

        /// <summary>
        /// A host video player required by the grabber could not be found or created.
        /// </summary>
        HOST_VIDEO_UNAVAILABLE,

        // --- Texture / GPU readback ---

        /// <summary>
        /// The source texture reference is null at initialization.
        /// </summary>
        SOURCE_TEXTURE_IS_NULL,

        /// <summary>
        /// The source texture pixel format is not supported for GPU readback or conversion.
        /// </summary>
        SOURCE_TEXTURE_FORMAT_UNSUPPORTED,

        /// <summary>
        /// GPU readback is not supported on the current platform or device.
        /// </summary>
        GPU_READBACK_UNSUPPORTED,

        /// <summary>
        /// A GPU readback operation failed during initialization or frame acquisition.
        /// </summary>
        GPU_READBACK_FAILED,

        /// <summary>
        /// The render target graphics format is not supported for the chosen readback path.
        /// </summary>
        RENDER_TARGET_FORMAT_UNSUPPORTED,

        /// <summary>
        /// A render target required for frame capture could not be created.
        /// </summary>
        RENDER_TARGET_CREATE_FAILED,

        // --- Runtime / pipeline ---

        /// <summary>
        /// Initialization did not complete within <c>InitTimeoutMs</c>.
        /// </summary>
        TIMEOUT,

        /// <summary>
        /// An async operation was canceled via <see cref="System.Threading.CancellationToken"/>.
        /// </summary>
        OPERATION_CANCELED,

        /// <summary>
        /// Frame acquisition failed persistently while the source is playing.
        /// A single <c>IFrameGrabber.TryGrab</c> returning <see langword="false"/> (no new frame) is not this error.
        /// </summary>
        FRAME_GRAB_FAILED,

        /// <summary>
        /// The capture source was lost during playback (for example, camera unplugged or handle invalidated).
        /// </summary>
        SOURCE_LOST,
    }
}
