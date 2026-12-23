namespace OpenCVForUnity.Extensions.SourceToMat
{
    /// <summary>
    /// Per-tick frame acquisition for a <see cref="IMatSource"/> implementation.
    /// </summary>
    /// <remarks>
    /// Not part of <see cref="IMatSource"/>. Implemented by <see cref="MatSourceBase"/>.
    /// Hosts that drive per-tick acquisition consume this interface on the concrete source.
    /// </remarks>
    public interface IMatSourceTickable
    {
        // Public Methods
        /// <summary>
        /// Advances frame acquisition when the source is playing.
        /// Sets <see cref="IMatSource.DidUpdateThisFrame"/> only when a new frame is acquired
        /// into the owned output buffer.
        /// </summary>
        /// <param name="deltaTime">Elapsed time since the previous tick, in seconds.</param>
        public void Tick(float deltaTime = 0f);
    }
}
