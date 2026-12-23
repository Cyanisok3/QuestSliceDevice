namespace OpenCVForUnity.Extensions.SourceToMat
{
    /// <summary>
    /// User-controlled rotation and flip operations applied to the output <see cref="IMatSource.FrameMat"/>.
    /// </summary>
    public interface IMatTransformable
    {
        // Public Properties
        /// <summary>
        /// Gets or sets whether to rotate the image 90 degrees clockwise.
        /// When changed after initialization, the output <see cref="IMatSource.FrameMat"/> layout (width, height) changes
        /// and implementations that raise <see cref="IMatSourceEvents.OnFrameMatLayoutChanged"/> do so after the new layout is committed.
        /// </summary>
        public bool Rotate90Degree { get; set; }

        /// <summary>
        /// Gets or sets whether to flip the image vertically.
        /// </summary>
        public bool FlipVertical { get; set; }

        /// <summary>
        /// Gets or sets whether to flip the image horizontally.
        /// </summary>
        public bool FlipHorizontal { get; set; }
    }
}
