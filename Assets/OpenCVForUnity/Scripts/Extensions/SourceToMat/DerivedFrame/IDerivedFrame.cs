using OpenCVForUnity.CoreModule;

namespace OpenCVForUnity.Extensions.SourceToMat.DerivedFrame
{
    /// <summary>
    /// Read-only view of a derived frame's published buffer and layout metadata.
    /// Configuration lives on <see cref="IDerivedFrameProcessor"/>; obtain it via <see cref="DerivedFrameCollection.GetProcessor(string)"/>.
    /// </summary>
    public interface IDerivedFrame
    {
        /// <summary>
        /// Gets the derived frame name.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Gets the processed output <see cref="Mat"/>.
        /// Do not dispose this buffer; it is reused across ticks.
        /// </summary>
        public Mat FrameMat { get; }

        /// <summary>
        /// Gets whether this derived frame published an update this tick.
        /// </summary>
        public bool DidUpdateThisFrame { get; }

        /// <summary>
        /// Gets the output width in pixels.
        /// </summary>
        public int Width { get; }

        /// <summary>
        /// Gets the output height in pixels.
        /// </summary>
        public int Height { get; }

        /// <summary>
        /// Gets the effective output color format for this derived frame.
        /// </summary>
        public SourceToMatColorFormat OutputColorFormat { get; }
    }
}
