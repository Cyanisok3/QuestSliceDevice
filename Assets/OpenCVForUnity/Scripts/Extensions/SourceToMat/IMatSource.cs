using System;
using System.Threading;
using System.Threading.Tasks;
using OpenCVForUnity.CoreModule;

namespace OpenCVForUnity.Extensions.SourceToMat
{
    /// <summary>
    /// Base contract for converting a media source into an owned, reusable <see cref="FrameMat"/> buffer.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Single-threaded hosts:</b> Product teardown must call <see cref="IAsyncDisposable.DisposeAsync"/>;
    /// do not use <see cref="IDisposable.Dispose"/> on browser/WebAssembly targets.
    /// <see cref="IDisposable.Dispose"/> remains for Editor and other multi-threaded hosts.
    /// There is no safe way to wait for incomplete async work on a single-threaded host from
    /// <see cref="IDisposable.Dispose"/>.
    /// </para>
    /// </remarks>
    public interface IMatSource : IDisposable, IAsyncDisposable, IMatMetaProperties
    {
        // Public Properties
        /// <summary>
        /// Gets or sets the output color format.
        /// When changed after initialization, the output <see cref="FrameMat"/> channel layout (Mat type) may change
        /// and implementations that raise <see cref="IMatSourceEvents.OnFrameMatLayoutChanged"/> do so after the new layout is committed.
        /// </summary>
        public SourceToMatColorFormat OutputColorFormat { get; set; }

        /// <summary>
        /// Gets the native color format produced by the underlying grabber before output conversion.
        /// </summary>
        public SourceToMatColorFormat BaseColorFormat { get; }

        /// <summary>
        /// Gets or sets the initialization wait timeout in milliseconds.
        /// </summary>
        public int InitTimeoutMs { get; set; }

        /// <summary>
        /// Gets a value indicating whether the source has been initialized and is ready for playback control.
        /// Does not include <see cref="MatSourceState.Initializing"/>.
        /// </summary>
        public bool IsInitialized { get; }

        /// <summary>
        /// Gets a value indicating whether initialization is in progress
        /// (<see cref="MatSourceState.Initializing"/>).
        /// </summary>
        public bool IsInitializing { get; }

        /// <summary>
        /// Gets a value indicating whether frame acquisition is active.
        /// </summary>
        public bool IsPlaying { get; }

        /// <summary>
        /// Gets a value indicating whether frame acquisition is paused.
        /// </summary>
        public bool IsPaused { get; }

        /// <summary>
        /// Gets a value indicating whether <see cref="FrameMat"/> was updated during the most recent tick.
        /// </summary>
        public bool DidUpdateThisFrame { get; }

        /// <summary>
        /// Gets the current frame width in pixels.
        /// </summary>
        public int Width { get; }

        /// <summary>
        /// Gets the current frame height in pixels.
        /// </summary>
        public int Height { get; }

        /// <summary>
        /// Gets the owned reusable output buffer. Do not dispose this <see cref="Mat"/>.
        /// </summary>
        /// <remarks>
        /// The returned <see cref="Mat"/> is reused every frame. Disposing it is unsupported.
        /// Implementations may log a warning and recreate the buffer on the next update when it was disposed accidentally.
        /// While <see cref="MatSourceState.Initializing"/>, uninitialized, or released, returns <see langword="null"/>.
        /// </remarks>
        public Mat FrameMat { get; }

        // Public Methods
        /// <summary>
        /// Initializes the source asynchronously and leaves playback in <see cref="MatSourceState.Ready"/>.
        /// </summary>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>A task that completes when initialization finishes.</returns>
        public Task InitializeAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Starts or resumes frame acquisition asynchronously.
        /// When already playing, completes immediately without error.
        /// When <see cref="MatSourceState.Initializing"/>, completes immediately without changing state.
        /// </summary>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>A task that completes when playback has started.</returns>
        public Task PlayAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Pauses frame acquisition asynchronously.
        /// When already paused, completes immediately without error.
        /// When <see cref="MatSourceState.Initializing"/>, completes immediately without changing state.
        /// </summary>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>A task that completes when playback has been paused.</returns>
        public Task PauseAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Stops frame acquisition asynchronously.
        /// When already in the ready (not playing) state, completes immediately without error.
        /// When <see cref="MatSourceState.Initializing"/>, completes immediately without changing state.
        /// </summary>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>A task that completes when playback has stopped.</returns>
        public Task StopAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Releases underlying resources and returns the source to an uninitialized state.
        /// When already uninitialized and the grabber is closed, completes immediately without error.
        /// </summary>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>A task that completes when resources have been released.</returns>
        public Task ReleaseAsync(CancellationToken cancellationToken = default);
    }
}
