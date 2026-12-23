using System;

namespace OpenCVForUnity.Extensions.SourceToMat
{
    /// <summary>
    /// Lifecycle, frame, and error events raised by a <see cref="IMatSource"/> implementation.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Not part of <see cref="IMatSource"/>. Implemented by <see cref="MatSourceBase"/>.
    /// Hosts that bridge lifecycle, frame, and error notifications consume this interface on the concrete source.
    /// </para>
    /// <para>
    /// Handlers may run on the thread that completes the underlying async operation or detects the failure.
    /// Host-owned UI or scene objects should only be touched from the main thread; marshal from the handler when
    /// the completion thread may differ.
    /// From Unity UI or scene code, prefer helper UnityEvents (main-thread marshaling built in) rather than
    /// subscribing to this interface directly.
    /// </para>
    /// </remarks>
    public interface IMatSourceEvents
    {
        // Public Events
        /// <summary>
        /// Occurs when an initialization cycle completes and playback state (Ready / Playing / Paused) is determined,
        /// on the thread that completes the underlying async operation.
        /// </summary>
        public event Action OnInitialized;

        /// <summary>
        /// Occurs after initialization when the output <see cref="IMatSource.FrameMat"/> layout (cols, rows, type) changes
        /// without a full release cycle, on the thread that commits the layout change.
        /// Not raised on the first layout establishment during <see cref="IMatSource.InitializeAsync"/>.
        /// When derived frames are registered, their output buffers are synced to the new primary layout before this event is raised.
        /// </summary>
        public event Action OnFrameMatLayoutChanged;

        /// <summary>
        /// Occurs at the end of <see cref="IMatSourceTickable.Tick"/> when <see cref="IMatSource.DidUpdateThisFrame"/> is
        /// <see langword="true"/> for that tick, after any registered derived frames are evaluated.
        /// </summary>
        /// <remarks>
        /// Use this event to consume <see cref="IMatSource.FrameMat"/> after each successful source grab during playback.
        /// For layout-only changes without a new grab, use <see cref="OnFrameMatLayoutChanged"/> instead.
        /// </remarks>
        public event Action OnFrameMatUpdated;

        /// <summary>
        /// Occurs after initialization when a derived frame output layout (columns, rows, type) changes
        /// without removing the derived frame, on the thread that commits the layout change.
        /// Not raised on the first derived layout establishment during <see cref="IMatSource.InitializeAsync"/>.
        /// At invocation, the derived frame's <c>FrameMat</c> matches the committed output layout.
        /// Layout-affecting settings updates may commit immediately without waiting for the next <see cref="IMatSourceTickable.Tick"/>.
        /// </summary>
        public event Action<string> OnDerivedFrameLayoutChanged;

        /// <summary>
        /// Occurs when <see cref="IMatSource.ReleaseAsync"/> completes and the source returns to
        /// <see cref="MatSourceState.Uninitialized"/>, on the thread that completes the underlying async operation.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Raised when <see cref="IMatSource.ReleaseAsync"/> completes, including when initialization was
        /// in progress (<see cref="MatSourceState.Initializing"/>) and before <see cref="OnInitialized"/> was raised.
        /// Does not imply <see cref="IMatSource.FrameMat"/> was valid; handlers must not assume a prior successful initialization.
        /// </para>
        /// <para>
        /// Not raised when initialization fails without a release request (<see cref="OnErrorOccurred"/> instead).
        /// Not raised by <see cref="IDisposable.Dispose"/> or <see cref="IAsyncDisposable.DisposeAsync"/> (see <see cref="OnDisposed"/>).
        /// </para>
        /// </remarks>
        public event Action OnReleased;

        /// <summary>
        /// Occurs when <see cref="IDisposable.Dispose"/> or <see cref="IAsyncDisposable.DisposeAsync"/> completes and the
        /// source enters <see cref="MatSourceState.Destroyed"/>.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Not raised by <see cref="IMatSource.ReleaseAsync"/>. When the source is initialized and disposed without a prior
        /// release, <see cref="OnReleased"/> is not raised.
        /// </para>
        /// <para>
        /// On single-threaded hosts (for example browser/WebAssembly targets), product teardown must call
        /// <see cref="IAsyncDisposable.DisposeAsync"/>; do not use <see cref="IDisposable.Dispose"/>.
        /// </para>
        /// </remarks>
        public event Action OnDisposed;

        /// <summary>
        /// Occurs for expected runtime failures with a <see cref="SourceToMatErrorCode"/> and message,
        /// on the thread that detected the failure.
        /// </summary>
        public event Action<SourceToMatErrorCode, string> OnErrorOccurred;
    }
}
