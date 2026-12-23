namespace OpenCVForUnity.Extensions.SourceToMat
{
    /// <summary>
    /// Lifecycle state of an <see cref="IMatSource"/> implementation.
    /// </summary>
    public enum MatSourceState
    {
        /// <summary>
        /// Idle state after the underlying grabber has been closed.
        /// Initialization in progress is represented by <see cref="Initializing"/>.
        /// Re-initialization is allowed from this state.
        /// </summary>
        Uninitialized = 0,

        /// <summary>
        /// Initialize pipeline is in progress (including grabber open).
        /// </summary>
        Initializing,

        /// <summary>
        /// Initialized and ready. Frame acquisition is stopped.
        /// </summary>
        Ready,

        /// <summary>
        /// Frame acquisition is active.
        /// </summary>
        Playing,

        /// <summary>
        /// Frame acquisition is paused.
        /// </summary>
        Paused,

        /// <summary>
        /// Disposed. No further operations are allowed.
        /// </summary>
        Destroyed,
    }
}
