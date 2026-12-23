namespace OpenCVForUnity.Extensions.SourceToMat
{
    /// <summary>
    /// Target playback state to restore after an initialization or re-initialization cycle.
    /// </summary>
    public enum PlaybackRestoreMode
    {
        /// <summary>
        /// Leave the source in <see cref="MatSourceState.Ready"/> after initialization (no playback restore).
        /// </summary>
        Ready,

        /// <summary>
        /// Start playback after initialization completes.
        /// </summary>
        Playing,

        /// <summary>
        /// Start playback and then pause after initialization completes.
        /// </summary>
        Paused,
    }
}
