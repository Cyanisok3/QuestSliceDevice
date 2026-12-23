namespace OpenCVForUnity.Extensions.SourceToMat
{
    /// <summary>
    /// OpenCV <c>VideoCapture</c>-specific capabilities for file-based video sources.
    /// </summary>
    public interface IVideoCaptureMatSource : IVideoFileMatSource
    {
        // Public Properties
        /// <summary>
        /// Gets the OpenCV <c>Videoio</c> API preference used when opening the capture.
        /// Set only via <see cref="Options.VideoCaptureOpenOptions"/> during initialization.
        /// </summary>
        public int ApiPreference { get; }
    }
}
