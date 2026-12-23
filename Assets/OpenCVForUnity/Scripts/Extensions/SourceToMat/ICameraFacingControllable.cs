namespace OpenCVForUnity.Extensions.SourceToMat
{
    /// <summary>
    /// Front or back camera facing selection for camera sources.
    /// </summary>
    public interface ICameraFacingControllable
    {
        // Public Properties
        /// <summary>
        /// Gets or sets whether the front-facing camera is requested.
        /// </summary>
        public bool RequestedIsFrontFacing { get; set; }

        /// <summary>
        /// Gets a value indicating whether the front-facing camera is active.
        /// </summary>
        public bool IsFrontFacing { get; }
    }
}
