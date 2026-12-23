namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat
{
    /// <summary>
    /// Helper-facing controls for image-file sources.
    /// Custom helpers that wrap an image-file mat source should implement this so UI and tools
    /// can change requests through the helper public API (not by writing <c>MatSource</c> directly).
    /// </summary>
    /// <remarks>
    /// Minimal control-panel API for image path and <see cref="Repeat"/>.
    /// Mat-update rate is on <see cref="IMatUpdateFPSToMatHelperControls"/> (separate contract).
    /// </remarks>
    public interface IImageFileToMatHelperControls
    {
        // Public Properties
        /// <summary>
        /// Gets or sets the requested image file path.
        /// </summary>
        public string RequestedImageFilePath { get; set; }

        /// <summary>
        /// Gets or sets whether to repeat delivering the same frame while playing.
        /// </summary>
        public bool Repeat { get; set; }
    }
}
