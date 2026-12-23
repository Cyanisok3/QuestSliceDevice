namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat
{
    /// <summary>
    /// Helper-facing controls for mat-update FPS throttling on sources without a native frame rate.
    /// Custom helpers that expose mat-update FPS should implement this so UI and tools
    /// can change the request through the helper public API (not by writing <c>MatSource</c> directly).
    /// </summary>
    public interface IMatUpdateFPSToMatHelperControls
    {
        // Public Properties
        /// <summary>
        /// Gets or sets the requested frame update rate in frames per second.
        /// Values of 0 or less mean update every tick.
        /// </summary>
        public float RequestedMatUpdateFPS { get; set; }

        /// <summary>
        /// Gets the effective frame update rate in frames per second.
        /// </summary>
        public float MatUpdateFPS { get; }
    }
}
