using OpenCVForUnity.Extensions.SourceToMat.DerivedFrame;

namespace OpenCVForUnity.Extensions.SourceToMat
{
    /// <summary>
    /// Optional derived frame outputs registered on a <see cref="IMatSource"/> implementation.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Not part of <see cref="IMatSource"/>. Implemented by <see cref="MatSourceBase"/>.
    /// Hosts that register or read optional derived outputs consume this interface on the concrete source.
    /// </para>
    /// <para>
    /// When the collection is empty, tick processing matches the source layer only.
    /// </para>
    /// </remarks>
    public interface IMatSourceDerivedFrames
    {
        // Public Properties
        /// <summary>
        /// Gets the optional derived frame collection.
        /// When empty, tick processing matches the source layer only.
        /// </summary>
        public DerivedFrameCollection DerivedFrames { get; }
    }
}
