namespace OpenCVForUnity.Extensions.SourceToMat.Options
{
    /// <summary>
    /// One-shot open options for video file sources.
    /// </summary>
    public sealed class VideoFileOpenOptions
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
    }
}
