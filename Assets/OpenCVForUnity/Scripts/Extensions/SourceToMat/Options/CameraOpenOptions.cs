namespace OpenCVForUnity.Extensions.SourceToMat.Options
{
    /// <summary>
    /// One-shot open options for camera sources.
    /// </summary>
    /// <remarks>
    /// Does not include <c>IsFrontFacing</c> or <c>Kind</c>; use <see cref="ICameraFacingControllable"/>
    /// or host-specific open options for those settings.
    /// </remarks>
    public sealed class CameraOpenOptions
    {
        // Public Properties
        /// <summary>
        /// Gets or sets the requested frame width in pixels.
        /// </summary>
        public int Width { get; set; } = 640;

        /// <summary>
        /// Gets or sets the requested frame height in pixels.
        /// </summary>
        public int Height { get; set; } = 480;

        /// <summary>
        /// Gets or sets the requested frame rate in frames per second.
        /// </summary>
        public float FPS { get; set; } = 30f;

        /// <summary>
        /// Gets or sets the requested device name or index string.
        /// </summary>
        public string DeviceName { get; set; }
    }
}
