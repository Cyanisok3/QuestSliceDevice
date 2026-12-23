namespace OpenCVForUnity.Extensions.SourceToMat.Options
{
    /// <summary>
    /// One-shot open options for still-image file sources.
    /// </summary>
    public sealed class ImageFileOpenOptions
    {
        // Public Properties
        /// <summary>
        /// Gets or sets the image file path.
        /// </summary>
        public string ImageFilePath { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets whether the image source repeats updates while <see cref="MatSourceState.Playing"/>.
        /// Repeat delivery is inactive while <see cref="MatSourceState.Paused"/>.
        /// </summary>
        public bool Repeat { get; set; }
    }
}
