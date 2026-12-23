namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat.Grabbers
{
    /// <summary>
    /// Read-only WebCam frame metadata for orientation correction.
    /// </summary>
    /// <remarks>
    /// Does not include autofocus meta keys; those use <see cref="SourceToMatUnityMetaKeys"/> via
    /// <see cref="OpenCVForUnity.Extensions.SourceToMat.IMatMetaProperties"/>.
    /// </remarks>
    public interface IWebCamFrameGrabMetadata
    {
        // Public Properties
        /// <summary>
        /// Gets the video rotation angle in degrees reported by the active <c>WebCamTexture</c>.
        /// </summary>
        public int VideoRotationAngle { get; }

        /// <summary>
        /// Gets a value indicating whether the active camera device is front-facing.
        /// </summary>
        public bool IsFrontFacing { get; }

        /// <summary>
        /// Gets a value indicating whether the video is vertically mirrored.
        /// </summary>
        public bool VideoVerticallyMirrored { get; }
    }
}
