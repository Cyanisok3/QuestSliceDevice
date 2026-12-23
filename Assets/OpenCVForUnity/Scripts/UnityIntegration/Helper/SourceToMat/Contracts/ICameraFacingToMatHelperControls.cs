namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat
{
    /// <summary>
    /// Helper-facing controls for front or back camera facing selection.
    /// Custom camera helpers that support facing should implement this so UI and tools
    /// can change the request through the helper public API (not by writing <c>MatSource</c> directly).
    /// </summary>
    public interface ICameraFacingToMatHelperControls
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
