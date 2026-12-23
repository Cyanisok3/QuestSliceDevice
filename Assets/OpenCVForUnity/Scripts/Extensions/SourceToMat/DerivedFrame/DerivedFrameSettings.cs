namespace OpenCVForUnity.Extensions.SourceToMat.DerivedFrame
{
    /// <summary>
    /// Configuration for a single derived frame (spatial scale, color, and frame/tick rate control).
    /// </summary>
    public sealed class DerivedFrameSettings
    {
        /// <summary>
        /// Gets or sets the derived frame identifier.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the spatial scale factor (<c>1</c> = same size, values below <c>1</c> shrink, above <c>1</c> enlarge).
        /// </summary>
        public float ScaleRatio { get; set; } = 1f;

        /// <summary>
        /// Gets or sets the output color format.
        /// When <see langword="null"/>, the source layer output color format is used.
        /// </summary>
        public SourceToMatColorFormat? OutputColorFormat { get; set; }

        /// <summary>
        /// Gets or sets how often <see cref="DerivedFrameDecision.Recompute"/> runs relative to source frame updates.
        /// The first source update always recomputes; afterward every Nth source update recomputes and intermediate updates skip.
        /// </summary>
        public int ProcessEveryNFrames { get; set; } = 1;
    }
}
