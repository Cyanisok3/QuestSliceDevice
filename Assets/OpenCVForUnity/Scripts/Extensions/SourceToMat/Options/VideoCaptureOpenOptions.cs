namespace OpenCVForUnity.Extensions.SourceToMat.Options
{
    /// <summary>
    /// One-shot open options for OpenCV <c>VideoCapture</c> file sources.
    /// </summary>
    public sealed class VideoCaptureOpenOptions
    {
        // Public Properties
        /// <summary>
        /// Gets or sets the video file path.
        /// </summary>
        public string VideoFilePath { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets whether the video loops after reaching the end.
        /// </summary>
        public bool Loop { get; set; }

        /// <summary>
        /// Gets or sets the OpenCV <c>Videoio</c> API preference used when opening the capture.
        /// The default is <c>0</c> (<c>CAP_ANY</c>).
        /// </summary>
        public int ApiPreference { get; set; }
    }
}
