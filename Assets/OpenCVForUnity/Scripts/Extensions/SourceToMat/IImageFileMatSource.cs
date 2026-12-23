namespace OpenCVForUnity.Extensions.SourceToMat
{
    /// <summary>
    /// Still-image-specific capabilities for <see cref="IMatSource"/>.
    /// </summary>
    public interface IImageFileMatSource : IMatSource
    {
        // Public Properties
        /// <summary>
        /// Gets or sets the requested image file path.
        /// </summary>
        public string RequestedImageFilePath { get; set; }

        /// <summary>
        /// Gets or sets whether the image source repeats updates while <see cref="MatSourceState.Playing"/>.
        /// Repeat delivery is inactive while <see cref="MatSourceState.Paused"/>.
        /// </summary>
        public bool Repeat { get; set; }
    }
}
