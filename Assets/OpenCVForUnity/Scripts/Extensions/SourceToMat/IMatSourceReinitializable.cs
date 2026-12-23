using System.Threading;
using System.Threading.Tasks;

namespace OpenCVForUnity.Extensions.SourceToMat
{
    /// <summary>
    /// Initialization and re-initialization with playback state restoration for a <see cref="IMatSource"/> implementation.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Not part of <see cref="IMatSource"/>. Implemented by <see cref="MatSourceBase"/>.
    /// Hosts that release and re-initialize to apply source-swap changes (for example a new path or texture)
    /// while restoring playback state consume this interface on the concrete source.
    /// </para>
    /// <para>
    /// End users should call <see cref="IMatSource.InitializeAsync(System.Threading.CancellationToken)"/> and then
    /// <see cref="IMatSource.PlayAsync(System.Threading.CancellationToken)"/>. Mode-aware initialization is intended for
    /// those source-swap re-initialization paths by advanced hosts.
    /// </para>
    /// </remarks>
    public interface IMatSourceReinitializable
    {
        // Public Methods
        /// <summary>
        /// Initializes the source asynchronously and restores the requested playback state before
        /// <see cref="IMatSourceEvents.OnInitialized"/> is raised.
        /// </summary>
        /// <param name="playbackRestoreMode">Playback state to apply after the grabber is ready.</param>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>A task that completes when initialization finishes.</returns>
        public Task InitializeAsync(PlaybackRestoreMode playbackRestoreMode, CancellationToken cancellationToken = default);

        /// <summary>
        /// Releases the source when initialized, then initializes again with the requested playback restore mode.
        /// </summary>
        /// <param name="playbackRestoreMode">Playback state to apply after the grabber is ready.</param>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>A task that completes when re-initialization finishes.</returns>
        public Task ReinitializeAsync(PlaybackRestoreMode playbackRestoreMode, CancellationToken cancellationToken = default);

        /// <summary>
        /// Captures the current playback state as a <see cref="PlaybackRestoreMode"/> for re-initialization.
        /// </summary>
        /// <returns>
        /// <see cref="PlaybackRestoreMode.Playing"/> when playing,
        /// <see cref="PlaybackRestoreMode.Paused"/> when paused,
        /// otherwise <see cref="PlaybackRestoreMode.Ready"/>.
        /// </returns>
        public PlaybackRestoreMode CapturePlaybackRestoreMode();
    }
}
