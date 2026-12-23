using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.Extensions.SourceToMat.DerivedFrame;
using OpenCVForUnity.Extensions.SourceToMat.Grabbers;

namespace OpenCVForUnity.Extensions.SourceToMat
{
    /// <summary>
    /// Concrete <see cref="IMatSource"/> that drives an injected <see cref="IFrameGrabber"/> and an optional
    /// <see cref="IFrameOrientationCorrector"/>.
    /// Owns <c>_frameMat</c>, a lazy <c>_rotatedBuffer</c> used when <see cref="EffectiveRotate90Degree"/>
    /// is <see langword="true"/>,
    /// and a lazy orientation scratch used only when orientation correction needs a swapped-size
    /// buffer and the output color format differs from the grabber.
    /// When that 90-degree output swap is off, <c>_rotatedBuffer</c> is released.
    /// When the orientation scratch is not required, it is released.
    /// Grabber frames from <see cref="IFrameGrabber.TryGrab"/> are treated as read-only.
    /// Implements <see cref="IMatTransformable"/> only; <see cref="IMatUpdateFPSControllable"/> is implemented by derived sources such as <see cref="ImageFileMatSource"/> and by integration-layer mat sources that throttle texture readback.
    /// Also implements <see cref="IMatSourceEvents"/>, <see cref="IMatSourceTickable"/>, <see cref="IMatSourceReinitializable"/>, and <see cref="IMatSourceDerivedFrames"/> for host event subscription, per-tick acquisition, source-swap re-initialization, and derived frame registration.
    /// </summary>
    /// <remarks>
    /// Lifecycle events:
    /// <list type="bullet">
    /// <item><description>
    /// <see cref="OnInitialized"/> is raised on the thread that completes the underlying <c>await</c> continuation
    /// (for example after <see cref="InitializeAsync"/>).
    /// </description></item>
    /// <item><description>
    /// <see cref="OnFrameMatLayoutChanged"/> is raised on the thread that commits the layout change (for example during
    /// <see cref="Tick"/> or initialization).
    /// </description></item>
    /// <item><description>
    /// Layout-affecting settings (<see cref="IMatTransformable.Rotate90Degree"/>, <see cref="IMatSource.OutputColorFormat"/>)
    /// re-establish the output <see cref="FrameMat"/> layout and raise <see cref="OnFrameMatLayoutChanged"/> when the
    /// source is initialized, without requiring a new grab.
    /// When derived frames are registered, stale derived output buffers are synced to the new primary layout
    /// before <see cref="OnFrameMatLayoutChanged"/> is raised so handlers may read derived outputs safely.
    /// <see cref="OnDerivedFrameLayoutChanged"/> follows when a derived output layout changed.
    /// </description></item>
    /// <item><description>
    /// <see cref="OnFrameMatUpdated"/> is raised at the end of <see cref="Tick"/> when <see cref="DidUpdateThisFrame"/>
    /// is <see langword="true"/> for that tick, after any registered derived frames are evaluated.
    /// Not raised by layout-only paths such as <c>ReestablishFrameMatLayout</c> outside <see cref="Tick"/>.
    /// </description></item>
    /// <item><description>
    /// <see cref="OnDerivedFrameLayoutChanged"/> is raised when a registered derived frame's output layout
    /// (columns, rows, type) changes after the primary output layout is established during initialization,
    /// including immediately after layout-affecting
    /// <see cref="DerivedFrameCollection.AddOrUpdateSettings"/> while this source is initialized
    /// (without waiting for the next <see cref="Tick"/>).
    /// The first derived layout commit during initialization is silent, matching <see cref="OnFrameMatLayoutChanged"/>.
    /// </description></item>
    /// <item><description>
    /// <see cref="OnReleased"/> is raised when <see cref="ReleaseAsync"/> completes and the source returns to
    /// <see cref="MatSourceState.Uninitialized"/>, including when initialization was in progress before
    /// <see cref="OnInitialized"/>. Does not require a valid <see cref="FrameMat"/>.
    /// </description></item>
    /// <item><description>
    /// <see cref="OnDisposed"/> is raised on the thread that completes <see cref="Dispose"/> or <see cref="DisposeAsync"/>
    /// (for example the caller thread for synchronous <see cref="Dispose"/>, or the continuation thread for <see cref="DisposeAsync"/>).
    /// </description></item>
    /// <item><description>
    /// <see cref="OnErrorOccurred"/> is raised on the thread that detected the failure.
    /// </description></item>
    /// </list>
    /// Async lifecycle handlers may run on a different thread than the caller when internal paths use
    /// <c>ConfigureAwait(false)</c>. Do not use host main-thread-only APIs in the handler unless you know the completion thread; marshal if needed.
    /// </remarks>
    public class MatSourceBase : IMatSource, IMatTransformable, IMatSourceEvents, IMatSourceTickable, IMatSourceReinitializable, IMatSourceDerivedFrames
    {
        private const int DEFAULT_INIT_TIMEOUT_MS = 20000;
        private const byte READY_PLACEHOLDER_VALUE = 0;
        private const string PLAYBACK_IGNORED_DURING_INIT_WARNING =
            "[MatSourceBase] Play/Pause/Stop was called while initialization is in progress. " +
            "The call was ignored. Wait for OnInitialized or use PlayAsync after initialization completes.";

#if UNITY_6000_5_OR_NEWER
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
        private static readonly TimeSpan DEFAULT_DISPOSE_OPERATION_WAIT_TIMEOUT = TimeSpan.FromMilliseconds(500);
#if UNITY_6000_5_OR_NEWER
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
        private static bool _playDuringInitWarningLogged;
#if UNITY_6000_5_OR_NEWER
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
        private static bool _pauseDuringInitWarningLogged;
#if UNITY_6000_5_OR_NEWER
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
        private static bool _stopDuringInitWarningLogged;

        private readonly IFrameGrabber _grabber;
        private readonly IFrameOrientationCorrector _orientationCorrector;
        private readonly DerivedFrameCollection _derivedFrames;
        private readonly List<string> _pendingDerivedLayoutChanges = new List<string>();

        private MatSourceState _state = MatSourceState.Uninitialized;
        private Mat _frameMat;
        private Mat _rotatedBuffer;
        private Mat _orientationScratch;
        private SourceToMatColorFormat _baseColorFormat = SourceToMatColorFormat.BGR;
        private SourceToMatColorFormat _outputColorFormat = SourceToMatColorFormat.BGR;
        private bool _rotate90Degree;
        private bool _updateFrameMatOnTick = true;
        private FrameMatLayoutSignature _committedLayout;
        private bool _layoutEstablished;
        private int _frameWidth;
        private int _frameHeight;
        private bool _didUpdateThisFrame;
        private int _sourceUpdateIndex;
        private int _playingTickIndex;
        private bool _disposed;
        private Task _lifecycleTask = Task.CompletedTask;
        private CancellationTokenSource _initCts;

        /// <summary>
        /// Initializes a new instance of the <see cref="MatSourceBase"/> class.
        /// </summary>
        /// <param name="grabber">The frame grabber that supplies raw frames.</param>
        /// <param name="orientationCorrector">
        /// Optional orientation corrector applied after <see cref="IFrameGrabber.TryGrab"/>.
        /// When <see langword="null"/>, frames pass through without orientation correction.
        /// </param>
        public MatSourceBase(
            IFrameGrabber grabber,
            IFrameOrientationCorrector orientationCorrector = null)
        {
            if (grabber == null)
            {
                throw new ArgumentNullException(nameof(grabber), "Grabber cannot be null.");
            }

            _grabber = grabber;
            _orientationCorrector = orientationCorrector;
            _derivedFrames = new DerivedFrameCollection();
            _derivedFrames.LayoutChanged += HandleDerivedFrameLayoutChanged;
            _derivedFrames.LayoutAffectingSettingsChanged += HandleDerivedFrameLayoutAffectingSettingsChanged;
            InitTimeoutMs = DEFAULT_INIT_TIMEOUT_MS;
        }

        // Public Properties
        /// <inheritdoc/>
        public SourceToMatColorFormat OutputColorFormat
        {
            get => _outputColorFormat;
            set
            {
                if (_outputColorFormat == value)
                {
                    return;
                }

                _outputColorFormat = value;
                ReestablishFrameMatLayoutIfInitialized();
            }
        }

        /// <inheritdoc/>
        public SourceToMatColorFormat BaseColorFormat => _baseColorFormat;

        /// <inheritdoc/>
        public int InitTimeoutMs { get; set; }

        /// <inheritdoc/>
        public bool IsInitialized =>
            _state == MatSourceState.Ready ||
            _state == MatSourceState.Playing ||
            _state == MatSourceState.Paused;

        /// <inheritdoc/>
        public bool IsInitializing => _state == MatSourceState.Initializing;

        /// <inheritdoc/>
        public bool IsPlaying => _state == MatSourceState.Playing;

        /// <inheritdoc/>
        public bool IsPaused => _state == MatSourceState.Paused;

        /// <inheritdoc/>
        /// <remarks>
        /// <see langword="true"/> only when <see cref="IFrameGrabber.TryGrab"/> succeeds during the most recent
        /// <see cref="Tick"/> and the owned <see cref="FrameMat"/> pipeline ran
        /// (<see cref="UpdateFrameMatOnTick"/> is <see langword="true"/> or derived frames are registered).
        /// Failed grabs, and ticks that skip that pipeline, leave this <see langword="false"/>.
        /// </remarks>
        public bool DidUpdateThisFrame => _didUpdateThisFrame;

        /// <inheritdoc/>
        /// <remarks>
        /// Always matches <see cref="FrameMat"/> column count when the source is initialized.
        /// </remarks>
        public int Width => _frameWidth;

        /// <inheritdoc/>
        /// <remarks>
        /// Always matches <see cref="FrameMat"/> row count when the source is initialized.
        /// </remarks>
        public int Height => _frameHeight;

        /// <inheritdoc/>
        /// <remarks>
        /// When <see cref="State"/> is <see cref="MatSourceState.Ready"/>, returns a black placeholder buffer
        /// with the current output layout and transforms applied.
        /// When <see cref="UpdateFrameMatOnTick"/> is <see langword="false"/> and no derived frames are registered,
        /// Playing ticks also leave this buffer as that placeholder.
        /// When <see cref="State"/> is <see cref="MatSourceState.Initializing"/>, uninitialized, or released,
        /// returns <see langword="null"/>.
        /// </remarks>
        public Mat FrameMat
        {
            get
            {
                ThrowIfDestroyed();
                if (IsInitializing)
                {
                    return null;
                }

                return GetOutputMat();
            }
        }

        /// <summary>
        /// Gets the current lifecycle state.
        /// </summary>
        public MatSourceState State
        {
            get
            {
                ThrowIfDestroyed();
                return _state;
            }
        }

        /// <summary>
        /// Gets a task that completes when the current lifecycle operation finishes.
        /// Queued operations run sequentially; this reflects the tail of that chain.
        /// </summary>
        public Task LifecycleTask => _lifecycleTask;

        /// <inheritdoc/>
        public bool Rotate90Degree
        {
            get => _rotate90Degree;
            set
            {
                if (_rotate90Degree == value)
                {
                    return;
                }

                _rotate90Degree = value;
                OnRotate90DegreeChanged();
                ReestablishFrameMatLayoutIfInitialized();
            }
        }

        /// <summary>
        /// Gets whether the owned output <see cref="FrameMat"/> layout is swapped 90 degrees relative to the
        /// grabber working frame.
        /// </summary>
        /// <remarks>
        /// Defaults to <see cref="Rotate90Degree"/>. Derived sources may override this when grabber-side
        /// rotation already combines display orientation with <see cref="Rotate90Degree"/>.
        /// </remarks>
        protected virtual bool EffectiveRotate90Degree => _rotate90Degree;

        /// <inheritdoc/>
        public bool FlipVertical { get; set; }

        /// <inheritdoc/>
        public bool FlipHorizontal { get; set; }

        /// <summary>
        /// Gets or sets whether Playing ticks copy grabber frames into the owned <see cref="FrameMat"/>.
        /// </summary>
        /// <remarks>
        /// Default is <see langword="true"/>. When <see langword="false"/> and no derived frames are registered,
        /// <see cref="Tick"/> still calls <see cref="IFrameGrabber.TryGrab"/> but does not run the output pipeline,
        /// leaves <see cref="DidUpdateThisFrame"/> <see langword="false"/>, and does not raise
        /// <see cref="OnFrameMatUpdated"/>. <see cref="FrameMat"/> keeps the output layout as a placeholder.
        /// Layout-affecting settings still re-establish that layout and raise <see cref="OnFrameMatLayoutChanged"/>.
        /// When <see cref="DerivedFrames"/> has entries, ticks still process the owned buffer even if this is
        /// <see langword="false"/>. Changing this to <see langword="false"/> while initialized replaces owned
        /// pixels with the placeholder.
        /// </remarks>
        public bool UpdateFrameMatOnTick
        {
            get => _updateFrameMatOnTick;
            set
            {
                if (_updateFrameMatOnTick == value)
                {
                    return;
                }

                _updateFrameMatOnTick = value;
                if (!_updateFrameMatOnTick && IsInitialized)
                {
                    _didUpdateThisFrame = false;
                    ApplyReadyPlaceholder();
                }
            }
        }

        /// <inheritdoc/>
        public DerivedFrameCollection DerivedFrames => _derivedFrames;

        // Public Events
        /// <inheritdoc/>
        public event Action OnInitialized;

        /// <inheritdoc/>
        public event Action OnFrameMatLayoutChanged;

        /// <inheritdoc/>
        public event Action OnFrameMatUpdated;

        /// <inheritdoc/>
        public event Action<string> OnDerivedFrameLayoutChanged;

        /// <inheritdoc/>
        public event Action OnReleased;

        /// <inheritdoc/>
        public event Action OnDisposed;

        /// <inheritdoc/>
        public event Action<SourceToMatErrorCode, string> OnErrorOccurred;

        // Public Methods
        /// <inheritdoc/>
        public Task InitializeAsync(CancellationToken cancellationToken = default)
        {
            return InitializeAsync(PlaybackRestoreMode.Ready, cancellationToken);
        }

        /// <inheritdoc/>
        public Task InitializeAsync(PlaybackRestoreMode playbackRestoreMode, CancellationToken cancellationToken = default)
        {
            ThrowIfDestroyed();

            bool needsRelease = IsInitialized || IsGrabberOpen();

            if (_state == MatSourceState.Uninitialized && !cancellationToken.IsCancellationRequested)
            {
                MarkInitializing(cancellationToken);
            }

            return EnqueueLifecycleAsync(
                ct => InitializeAsyncCore(needsRelease, playbackRestoreMode, ct),
                cancellationToken);
        }

        /// <inheritdoc/>
        public Task ReinitializeAsync(PlaybackRestoreMode playbackRestoreMode, CancellationToken cancellationToken = default)
        {
            ThrowIfDestroyed();

            bool needsRelease = IsInitialized || IsGrabberOpen();

            return EnqueueLifecycleAsync(
                ct => InitializeAsyncCore(needsRelease, playbackRestoreMode, ct),
                cancellationToken);
        }

        /// <inheritdoc/>
        public PlaybackRestoreMode CapturePlaybackRestoreMode()
        {
            ThrowIfDestroyed();

            if (IsPlaying)
            {
                return PlaybackRestoreMode.Playing;
            }

            if (IsPaused)
            {
                return PlaybackRestoreMode.Paused;
            }

            return PlaybackRestoreMode.Ready;
        }

        /// <inheritdoc/>
        /// <remarks>
        /// When <see cref="State"/> is <see cref="MatSourceState.Initializing"/>, completes immediately without
        /// changing state and logs a one-time warning per process.
        /// </remarks>
        public virtual Task PlayAsync(CancellationToken cancellationToken = default)
        {
            ThrowIfDestroyed();

            if (_state == MatSourceState.Initializing)
            {
                cancellationToken.ThrowIfCancellationRequested();
                LogPlaybackIgnoredDuringInitWarningOnce(ref _playDuringInitWarningLogged);
                return Task.CompletedTask;
            }

            if (_state == MatSourceState.Playing)
            {
                cancellationToken.ThrowIfCancellationRequested();
                return Task.CompletedTask;
            }

            EnsureState(MatSourceState.Ready, MatSourceState.Paused);

            cancellationToken.ThrowIfCancellationRequested();
            if (_state == MatSourceState.Ready)
            {
                _derivedFrames.ResetAllTickState();
            }

            _state = MatSourceState.Playing;
            return Task.CompletedTask;
        }

        /// <inheritdoc/>
        /// <remarks>
        /// When <see cref="State"/> is <see cref="MatSourceState.Initializing"/>, completes immediately without
        /// changing state and logs a one-time warning per process.
        /// </remarks>
        public virtual Task PauseAsync(CancellationToken cancellationToken = default)
        {
            ThrowIfDestroyed();

            if (_state == MatSourceState.Initializing)
            {
                cancellationToken.ThrowIfCancellationRequested();
                LogPlaybackIgnoredDuringInitWarningOnce(ref _pauseDuringInitWarningLogged);
                return Task.CompletedTask;
            }

            if (_state == MatSourceState.Paused)
            {
                cancellationToken.ThrowIfCancellationRequested();
                return Task.CompletedTask;
            }

            EnsureState(MatSourceState.Playing);

            cancellationToken.ThrowIfCancellationRequested();
            _state = MatSourceState.Paused;
            return Task.CompletedTask;
        }

        /// <inheritdoc/>
        /// <remarks>
        /// When <see cref="State"/> is <see cref="MatSourceState.Initializing"/>, completes immediately without
        /// changing state and logs a one-time warning per process.
        /// </remarks>
        public virtual Task StopAsync(CancellationToken cancellationToken = default)
        {
            ThrowIfDestroyed();

            if (_state == MatSourceState.Initializing)
            {
                cancellationToken.ThrowIfCancellationRequested();
                LogPlaybackIgnoredDuringInitWarningOnce(ref _stopDuringInitWarningLogged);
                return Task.CompletedTask;
            }

            if (_state == MatSourceState.Ready)
            {
                cancellationToken.ThrowIfCancellationRequested();
                return Task.CompletedTask;
            }

            EnsureState(MatSourceState.Playing, MatSourceState.Paused);

            cancellationToken.ThrowIfCancellationRequested();
            StopPlayingCore();
            return Task.CompletedTask;
        }

        /// <inheritdoc/>
        /// <remarks>
        /// When already <see cref="MatSourceState.Uninitialized"/> and the grabber is closed, completes immediately
        /// without error. When <see cref="State"/> is <see cref="MatSourceState.Initializing"/>, cancels in-flight
        /// initialization and still completes release (<see cref="OnReleased"/>).
        /// </remarks>
        public Task ReleaseAsync(CancellationToken cancellationToken = default)
        {
            ThrowIfDestroyed();

            bool interruptingInit = _state == MatSourceState.Initializing;

            return EnqueueLifecycleAsync(
                ct => ReleaseAsyncCore(ct, interruptingInit),
                cancellationToken,
                cancelInitBeforeEnqueue: true);
        }

        /// <inheritdoc/>
        public bool TryGetMeta(string key, out object value)
        {
            ThrowIfDestroyed();

            if (_grabber is IMatMetaProperties metaGrabber)
            {
                return metaGrabber.TryGetMeta(key, out value);
            }

            value = null;
            return false;
        }

        /// <inheritdoc/>
        public bool TrySetMeta(string key, object value)
        {
            ThrowIfDestroyed();

            if (_grabber is IMatMetaProperties metaGrabber)
            {
                return metaGrabber.TrySetMeta(key, value);
            }

            return false;
        }

        /// <inheritdoc/>
        /// <remarks>
        /// Always calls <see cref="IFrameGrabber.TryGrab"/> while playing.
        /// Sets <see cref="DidUpdateThisFrame"/> only when that grab succeeds and the owned
        /// <see cref="FrameMat"/> pipeline runs (<see cref="UpdateFrameMatOnTick"/> is <see langword="true"/>
        /// or derived frames are registered).
        /// When the pipeline is skipped, a successful grab still re-establishes the output layout
        /// (<see cref="Width"/> / <see cref="Height"/> / <see cref="FrameMat"/> size) if it differs,
        /// without copying grabber pixels into the owned buffer.
        /// When <see cref="IFrameGrabber.TryGrab"/> returns <see langword="false"/>, this tick is a no-op (not an error).
        /// Does not call <see cref="IFrameOrientationCorrector.NotifyDisplayOrientationChanged"/>; the host is responsible for that.
        /// Registered <see cref="DerivedFrames"/> are still evaluated when <see cref="IFrameGrabber.TryGrab"/>
        /// does not succeed so per-tick derived-frame flags such as <see cref="IDerivedFrame.DidUpdateThisFrame"/> stay in sync.
        /// Sources without a native frame rate (for example still images) may throttle <see cref="Tick"/> in a
        /// derived type that implements <see cref="IMatUpdateFPSControllable"/>.
        /// </remarks>
        public virtual void Tick(float deltaTime = 0f)
        {
            ThrowIfDestroyed();

            _didUpdateThisFrame = false;

            if (_state != MatSourceState.Playing)
            {
                return;
            }

            _playingTickIndex++;

            bool sourceDidUpdateThisFrame = false;
            bool shouldProcessFrame = ShouldProcessFrameOnTick();
            // false = no new frame this tick (video / camera between updates). Not FRAME_GRAB_FAILED.
            if (_grabber.TryGrab(out Mat workingMat))
            {
                if (shouldProcessFrame)
                {
                    ProcessFrame(workingMat);
                    _didUpdateThisFrame = true;
                    sourceDidUpdateThisFrame = true;
                    _sourceUpdateIndex++;
                }
                else
                {
                    EnsureOutputLayoutMatchesWorkingMat(workingMat);
                }
            }

            if (_derivedFrames.Count > 0)
            {
                NotifyDerivedFrames(deltaTime, sourceDidUpdateThisFrame);
            }

            if (_didUpdateThisFrame)
            {
                OnFrameMatUpdated?.Invoke();
            }
        }

        /// <inheritdoc/>
        /// <remarks>
        /// <para>
        /// <b>Single-threaded hosts:</b> This method performs synchronous blocking waits, which can cause deadlocks or hangs on runtimes without a thread pool (for example browser/WebAssembly targets).
        /// On such hosts, product teardown must call <see cref="DisposeAsync"/>; do not use this method.
        /// There is no safe way to wait for incomplete async work on a single-threaded host from
        /// <see cref="IDisposable.Dispose"/>.
        /// </para>
        /// <para>
        /// Cancels in-flight initialization, waits for <see cref="LifecycleTask"/> (including on timeout), then waits for
        /// <see cref="IFrameGrabber.CloseAsync"/> (including on timeout). Also disposes the grabber when it implements
        /// <see cref="IDisposable"/> so native / device resources are released even if close did not finish.
        /// </para>
        /// </remarks>
        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            CancelInitCts();

            Task lifecycleTask = _lifecycleTask;
            if (!TryWaitForTaskUntilCompleteOrTimeout(lifecycleTask, DEFAULT_DISPOSE_OPERATION_WAIT_TIMEOUT))
            {
                EngineLog.LogWarning(
                    $"[{GetType().Name}] Dispose lifecycle wait timeout: LifecycleTask did not complete within {DEFAULT_DISPOSE_OPERATION_WAIT_TIMEOUT.TotalMilliseconds:0}ms. This may indicate a performance issue or deadlock.");
            }
            else if (lifecycleTask.IsFaulted)
            {
                _ = lifecycleTask.Exception;
            }

            Task closeTask = _grabber.CloseAsync();
            if (!TryWaitForTaskUntilCompleteOrTimeout(closeTask, DEFAULT_DISPOSE_OPERATION_WAIT_TIMEOUT))
            {
                EngineLog.LogWarning($"[{GetType().Name}] Dispose timeout: Operation did not complete within {DEFAULT_DISPOSE_OPERATION_WAIT_TIMEOUT.TotalMilliseconds:0}ms. This may indicate a performance issue or deadlock.");
            }
            else if (closeTask.IsFaulted)
            {
                _ = closeTask.Exception;
            }

            DisposeGrabberBestEffort();
            DisposeCore();
            OnDisposed?.Invoke();
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Asynchronously releases resources. Required on single-threaded hosts (for example browser/WebAssembly
        /// targets); do not use <see cref="Dispose"/> on those hosts.
        /// </summary>
        /// <remarks>
        /// Cancels in-flight initialization, waits for <see cref="LifecycleTask"/> (including on timeout), then waits for
        /// <see cref="IFrameGrabber.CloseAsync"/> (including on timeout). Also disposes the grabber when it implements
        /// <see cref="IDisposable"/> so native / device resources are released even if close did not finish.
        /// <para>
        /// Unlike <see cref="ReleaseAsync"/>, close is not awaited directly; a poll loop with <see cref="Task.Yield"/>
        /// lets the host <see cref="SynchronizationContext"/> pump while waiting. Do not use
        /// <c>ConfigureAwait(false)</c> on these waits so single-threaded hosts can resume on the
        /// captured host <see cref="SynchronizationContext"/>.
        /// </para>
        /// </remarks>
        public async ValueTask DisposeAsync()
        {
            if (_disposed)
            {
                return;
            }

            CancelInitCts();

            Task lifecycleTask = _lifecycleTask;
            if (!await TryWaitForTaskUntilCompleteOrTimeoutAsync(lifecycleTask, DEFAULT_DISPOSE_OPERATION_WAIT_TIMEOUT))
            {
                EngineLog.LogWarning(
                    $"[{GetType().Name}] DisposeAsync lifecycle wait timeout: LifecycleTask did not complete within {DEFAULT_DISPOSE_OPERATION_WAIT_TIMEOUT.TotalMilliseconds:0}ms. This may indicate a performance issue or deadlock.");
            }
            else if (lifecycleTask.IsFaulted)
            {
                _ = lifecycleTask.Exception;
            }

            // CloseAsync is not awaited directly: poll + Task.Yield lets the SynchronizationContext pump (unlike ReleaseAsync).
            Task closeTask = _grabber.CloseAsync();
            if (!await TryWaitForTaskUntilCompleteOrTimeoutAsync(closeTask, DEFAULT_DISPOSE_OPERATION_WAIT_TIMEOUT))
            {
                EngineLog.LogWarning($"[{GetType().Name}] DisposeAsync timeout: Operation did not complete within {DEFAULT_DISPOSE_OPERATION_WAIT_TIMEOUT.TotalMilliseconds:0}ms. This may indicate a performance issue or deadlock.");
            }
            else if (closeTask.IsFaulted)
            {
                _ = closeTask.Exception;
            }

            DisposeGrabberBestEffort();
            DisposeCore();
            OnDisposed?.Invoke();
            GC.SuppressFinalize(this);
        }

        // Private Methods
        private Task EnqueueLifecycleAsync(
            Func<CancellationToken, Task> work,
            CancellationToken callerCancellationToken,
            bool cancelInitBeforeEnqueue = false)
        {
            if (cancelInitBeforeEnqueue)
            {
                CancelInitCts();
            }

            Task previous = _lifecycleTask;
            Task next = RunLifecycleOperationAsync(previous, work, callerCancellationToken);
            _lifecycleTask = next;
            return next;
        }

        private static async Task RunLifecycleOperationAsync(
            Task previous,
            Func<CancellationToken, Task> work,
            CancellationToken callerCancellationToken)
        {
            await ObservePreviousLifecycleTask(previous);
            await work(callerCancellationToken);
        }

        private static async Task ObservePreviousLifecycleTask(Task previous)
        {
            try
            {
                await previous;
            }
            catch (OperationCanceledException)
            {
                // Canceled lifecycle operations are normal; subsequent operations continue.
            }
            catch (Exception ex)
            {
                // Observe faulted predecessors so later Release can recover the chain.
                _ = ex;
            }
        }

        private static void LogPlaybackIgnoredDuringInitWarningOnce(ref bool gate)
        {
            if (gate)
            {
                return;
            }

            gate = true;
            EngineLog.LogWarning(PLAYBACK_IGNORED_DURING_INIT_WARNING);
        }

        private void MarkInitializing(CancellationToken callerCancellationToken)
        {
            if (_state == MatSourceState.Initializing)
            {
                return;
            }

            callerCancellationToken.ThrowIfCancellationRequested();
            CancelInitCts();
            _initCts = CancellationTokenSource.CreateLinkedTokenSource(callerCancellationToken);
            _state = MatSourceState.Initializing;
        }

        private void EnsureInitializing(CancellationToken callerCancellationToken, bool forceRecreateCts)
        {
            callerCancellationToken.ThrowIfCancellationRequested();

            if (forceRecreateCts || _state != MatSourceState.Initializing || _initCts == null)
            {
                CancelInitCts();
                _initCts = CancellationTokenSource.CreateLinkedTokenSource(callerCancellationToken);
                _state = MatSourceState.Initializing;
            }
        }

        private void CancelInitCts()
        {
            if (_initCts == null)
            {
                return;
            }

            try
            {
                _initCts.Cancel();
            }
            catch (ObjectDisposedException)
            {
                // Best-effort cooperative cancellation.
            }
        }

        private void DisposeInitCts()
        {
            if (_initCts == null)
            {
                return;
            }

            _initCts.Dispose();
            _initCts = null;
        }

        private bool IsInitCtsCancellation(CancellationToken callerCancellationToken)
        {
            return _initCts != null
                && _initCts.IsCancellationRequested
                && !callerCancellationToken.IsCancellationRequested;
        }

        private bool IsGrabberOpen()
        {
            if (_grabber is IFrameGrabberOpenState openState)
            {
                return openState.IsOpen;
            }

            // Open state unknown — assume open so Close is attempted when needed.
            return true;
        }

        private async Task InitializeAsyncCore(
            bool needsRelease,
            PlaybackRestoreMode playbackRestoreMode,
            CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
            {
                await CompleteCallerCanceledInitializeAsync(cancellationToken);
                return;
            }

            bool didRelease = needsRelease || IsInitialized || IsGrabberOpen();
            if (didRelease)
            {
                await ReleaseAsyncCore(cancellationToken);
            }

            try
            {
                EnsureInitializing(cancellationToken, forceRecreateCts: didRelease);

                // Avoid ConfigureAwait(false) before grabber Open/Close on this chain (host marshaling).
                if (!await InitializeCoreAsync(_initCts.Token))
                {
                    _state = MatSourceState.Uninitialized;
                    return;
                }

                await ApplyPlaybackRestoreAsync(playbackRestoreMode, cancellationToken);
                OnInitialized?.Invoke();
            }
            catch (OperationCanceledException) when (IsInitCtsCancellation(cancellationToken))
            {
                _state = MatSourceState.Uninitialized;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                _state = MatSourceState.Uninitialized;
                RaiseError(SourceToMatErrorCode.OPERATION_CANCELED, "Initialization was canceled.");
                await SafeCloseGrabberAsync(cancellationToken);
            }
            catch (OperationCanceledException)
            {
                _state = MatSourceState.Uninitialized;
                RaiseError(SourceToMatErrorCode.TIMEOUT, "Initialization timed out.");
                await SafeCloseGrabberAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                _state = MatSourceState.Uninitialized;
                EngineLog.LogException(ex);
                RaiseError(SourceToMatErrorCode.UNKNOWN, ex.Message);
                await SafeCloseGrabberAsync(cancellationToken);
            }
            finally
            {
                DisposeInitCts();
                if (_state == MatSourceState.Initializing)
                {
                    _state = MatSourceState.Uninitialized;
                }
            }
        }

        private async Task CompleteCallerCanceledInitializeAsync(CancellationToken cancellationToken)
        {
            RaiseError(SourceToMatErrorCode.OPERATION_CANCELED, "Initialization was canceled.");
            if (_state == MatSourceState.Initializing)
            {
                _state = MatSourceState.Uninitialized;
                await SafeCloseGrabberAsync(cancellationToken);
            }

            DisposeInitCts();
        }

        private async Task ReleaseAsyncCore(CancellationToken cancellationToken, bool interruptingInit = false)
        {
            if (!interruptingInit && _state == MatSourceState.Uninitialized && !IsGrabberOpen())
            {
                return;
            }

            cancellationToken.ThrowIfCancellationRequested();

            _state = MatSourceState.Uninitialized;
            _didUpdateThisFrame = false;
            _sourceUpdateIndex = 0;
            _playingTickIndex = 0;
            DisposeWorkingBuffers();

            try
            {
                // Avoid ConfigureAwait(false) before CloseAsync (host marshaling).
                await _grabber.CloseAsync(cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                RaiseError(SourceToMatErrorCode.OPERATION_CANCELED, "Release was canceled.");
                throw;
            }

            OnReleased?.Invoke();
        }

        /// <remarks>
        /// Do not use <c>ConfigureAwait(false)</c> before <see cref="IFrameGrabber.OpenAsync"/> or
        /// <see cref="SafeCloseGrabberAsync"/> on this path.
        /// </remarks>
        private async Task<bool> InitializeCoreAsync(CancellationToken cancellationToken)
        {
            using (var budget = InitTimeoutBudget.FromMilliseconds(InitTimeoutMs, cancellationToken))
            {
                SyncGrabberBeforeOpen();
                await _grabber.OpenAsync(budget, cancellationToken);

                if (_grabber is IFrameGrabberOpenState openState && !openState.IsOpen)
                {
                    await SafeCloseGrabberAsync(cancellationToken);
                    return false;
                }

                if (!await WaitForFirstFrameAsync(budget, cancellationToken))
                {
                    RaiseError(SourceToMatErrorCode.TIMEOUT, "Initialization timed out before the first frame was available.");
                    await SafeCloseGrabberAsync(cancellationToken);
                    return false;
                }
            }

            _state = MatSourceState.Ready;
            _layoutEstablished = true;
            _sourceUpdateIndex = 1;
            _playingTickIndex = 0;
            ApplyReadyPlaceholder();
            return true;
        }

        private async Task ApplyPlaybackRestoreAsync(PlaybackRestoreMode playbackRestoreMode, CancellationToken cancellationToken)
        {
            switch (playbackRestoreMode)
            {
                case PlaybackRestoreMode.Ready:
                    return;
                case PlaybackRestoreMode.Playing:
                    await PlayAsync(cancellationToken);
                    return;
                case PlaybackRestoreMode.Paused:
                    await PlayAsync(cancellationToken);
                    await PauseAsync(cancellationToken);
                    return;
                default:
                    throw new ArgumentOutOfRangeException(nameof(playbackRestoreMode), playbackRestoreMode, null);
            }
        }

        /// <summary>
        /// Waits until the grabber can supply the first frame, or the budget expires.
        /// </summary>
        /// <remarks>
        /// Timeout is <see cref="InitTimeoutBudget.IsExpired"/>. Cooperative cancellation uses
        /// <paramref name="cancellationToken"/>, not <see cref="InitTimeoutBudget.Token"/>.
        /// Yields with <see cref="Task.Yield"/> because Unity grabbers complete player-loop waits in
        /// <see cref="IFrameGrabber.OpenAsync"/>; this wait is a short CPU grab poll.
        /// </remarks>
        /// <param name="budget">Shared initialization timeout budget.</param>
        /// <param name="cancellationToken">Cooperative user cancellation token. Not a timeout signal.</param>
        /// <returns>
        /// <see langword="true"/> when the first frame was grabbed and the output layout was established;
        /// <see langword="false"/> when <see cref="InitTimeoutBudget.IsExpired"/> became <see langword="true"/>.
        /// </returns>
        private async Task<bool> WaitForFirstFrameAsync(InitTimeoutBudget budget, CancellationToken cancellationToken)
        {
            Mat workingMat = null;
            bool grabbed = await SourceToMatWait.WaitUntilAsync(
                () => _grabber.TryGrab(out workingMat),
                budget,
                cancellationToken,
                YieldFirstFrameTickAsync);

            if (!grabbed)
            {
                return false;
            }

            _baseColorFormat = ResolveGrabberColorFormat(workingMat);
            if (ShouldProcessFrameOnTick())
            {
                ProcessFrame(workingMat);
            }
            else
            {
                EstablishFrameMatLayoutFromWorkingMatWithoutPixels(workingMat);
            }

            return true;
        }

        private static async Task YieldFirstFrameTickAsync(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await Task.Yield();
        }

        /// <summary>
        /// Stops playback without async overhead. Shared by <see cref="StopAsync"/> and derived <see cref="Tick"/> handlers.
        /// </summary>
        protected void StopPlayingCore()
        {
            _state = MatSourceState.Ready;
            _didUpdateThisFrame = false;
            ApplyReadyPlaceholder();
        }

        private void DisposeCore()
        {
            _disposed = true;
            _state = MatSourceState.Destroyed;
            _didUpdateThisFrame = false;
            _derivedFrames.LayoutChanged -= HandleDerivedFrameLayoutChanged;
            _derivedFrames.LayoutAffectingSettingsChanged -= HandleDerivedFrameLayoutAffectingSettingsChanged;
            _derivedFrames.Dispose();
            DisposeWorkingBuffers();
        }

        /// <summary>
        /// Best-effort synchronous grabber dispose after <see cref="IFrameGrabber.CloseAsync"/>.
        /// Covers timeout / incomplete close paths; <see cref="IDisposable.Dispose"/> on the grabber is expected to be idempotent.
        /// </summary>
        private void DisposeGrabberBestEffort()
        {
            try
            {
                _grabber.Dispose();
            }
            catch (Exception exception)
            {
                EngineLog.LogWarning(
                    $"[{GetType().Name}] Grabber Dispose failed after CloseAsync: {exception.Message}");
            }
        }

        private void ProcessFrame(Mat workingMat)
        {
            int outputMatType = GetOutputMatType();
            bool orientationNeedsRotatedBuffer = false;

            // Copy off the grabber buffer before in-place orientation so TryGetLayoutFrame
            // can reprocess the same raw frame without applying correction twice.
            if (_orientationCorrector != null)
            {
                orientationNeedsRotatedBuffer = _orientationCorrector.NeedsRotatedBuffer(_grabber);
                ApplyOrientationToFrameMat(workingMat, outputMatType, orientationNeedsRotatedBuffer);
            }
            else
            {
                EnsureFrameMat(workingMat.cols(), workingMat.rows(), outputMatType);
                CopyOrConvertColor(workingMat, _frameMat);
            }

            int pipelineWidth = _frameMat.cols();
            int pipelineHeight = _frameMat.rows();

            Mat rotated90Mat = null;
            if (EffectiveRotate90Degree)
            {
                EnsureRotatedBuffer(pipelineHeight, pipelineWidth, outputMatType);
                rotated90Mat = _rotatedBuffer;
            }
            else
            {
                ReleaseRotatedBuffer();
            }

            SourceToMatUtils.ApplyMatTransformations(_frameMat, rotated90Mat, FlipVertical, FlipHorizontal);
            UpdateFrameDimensions(pipelineWidth, pipelineHeight);

            if (_state == MatSourceState.Ready)
            {
                ApplyReadyPlaceholder();
            }

            CommitLayoutChangesAndRaiseEvents();
        }

        /// <summary>
        /// Applies <see cref="IFrameOrientationCorrector"/> without mutating grabber-owned buffers.
        /// When a swapped-size orientation dest is required and the output color format matches the grabber,
        /// the corrector writes directly into <see cref="_frameMat"/>. A color conversion uses
        /// <see cref="_orientationScratch"/> then converts into <see cref="_frameMat"/>.
        /// User 90-degree rotation uses <see cref="_rotatedBuffer"/> and is not applied here.
        /// </summary>
        /// <param name="workingMat">The grabber frame treated as read-only.</param>
        /// <param name="outputMatType">Destination <see cref="Mat"/> type for <see cref="_frameMat"/>.</param>
        /// <param name="orientationNeedsRotatedBuffer">
        /// <see langword="true"/> when the corrector writes a swapped-size result.
        /// </param>
        private void ApplyOrientationToFrameMat(Mat workingMat, int outputMatType, bool orientationNeedsRotatedBuffer)
        {
            if (orientationNeedsRotatedBuffer)
            {
                if (_baseColorFormat == OutputColorFormat)
                {
                    ReleaseOrientationScratch();
                    EnsureFrameMat(workingMat.rows(), workingMat.cols(), outputMatType);
                    Mat orientedMat = _orientationCorrector.Apply(workingMat, _frameMat, _grabber);
                    if (orientedMat != _frameMat)
                    {
                        EnsureFrameMat(orientedMat.cols(), orientedMat.rows(), outputMatType);
                        CopyOrConvertColor(orientedMat, _frameMat);
                    }

                    return;
                }

                EnsureOrientationScratch(workingMat.rows(), workingMat.cols(), workingMat.type());
                Mat convertedOrientedMat = _orientationCorrector.Apply(workingMat, _orientationScratch, _grabber);
                EnsureFrameMat(convertedOrientedMat.cols(), convertedOrientedMat.rows(), outputMatType);
                CopyOrConvertColor(convertedOrientedMat, _frameMat);
                return;
            }

            ReleaseOrientationScratch();
            EnsureFrameMat(workingMat.cols(), workingMat.rows(), outputMatType);
            CopyOrConvertColor(workingMat, _frameMat);
            Mat correctedMat = _orientationCorrector.Apply(_frameMat, rotatedBuffer: null, _grabber);
            if (correctedMat != _frameMat)
            {
                EnsureFrameMat(correctedMat.cols(), correctedMat.rows(), outputMatType);
                CopyOrConvertColor(correctedMat, _frameMat);
            }
        }

        private void ReestablishFrameMatLayoutIfInitialized()
        {
            if (_disposed || !IsInitialized)
            {
                return;
            }

            ReestablishFrameMatLayout();
        }

        private void ReestablishFrameMatLayout()
        {
            _didUpdateThisFrame = false;

            if (_state == MatSourceState.Ready || !ShouldProcessFrameOnTick())
            {
                if (TryGetLayoutFrameFromGrabber(out Mat layoutFrame))
                {
                    EstablishFrameMatLayoutFromWorkingMatWithoutPixels(layoutFrame);
                    return;
                }

                ReestablishFrameMatLayoutWithoutFrame();
                return;
            }

            if (_state != MatSourceState.Ready && TryGetLayoutFrameFromGrabber(out Mat layoutMat))
            {
                ProcessFrame(layoutMat);
                return;
            }

            if (_grabber.TryGrab(out Mat workingMat))
            {
                ProcessFrame(workingMat);
                return;
            }

            ReestablishFrameMatLayoutWithoutFrame();
        }

        private bool TryGetLayoutFrameFromGrabber(out Mat layoutMat)
        {
            if (_grabber is IFrameGrabberLayoutFrame layoutFrameGrabber)
            {
                return layoutFrameGrabber.TryGetLayoutFrame(out layoutMat);
            }

            layoutMat = null;
            return false;
        }

        private void ReestablishFrameMatLayoutWithoutFrame()
        {
            if (_frameMat == null)
            {
                return;
            }

            int pipelineWidth = _frameMat.cols();
            int pipelineHeight = _frameMat.rows();
            int outputMatType = GetOutputMatType();

            EnsureFrameMat(pipelineWidth, pipelineHeight, outputMatType);

            if (EffectiveRotate90Degree)
            {
                EnsureRotatedBuffer(pipelineHeight, pipelineWidth, outputMatType);
            }
            else
            {
                ReleaseRotatedBuffer();
            }

            UpdateFrameDimensions(pipelineWidth, pipelineHeight);
            ApplyReadyPlaceholderIfReady();
            ApplyReadyPlaceholderIfPausedLayoutFallback();
            ApplyReadyPlaceholderIfTickPipelineSkipped();
            CommitLayoutChangesAndRaiseEvents();
        }

        private void EnsureOutputLayoutMatchesWorkingMat(Mat workingMat)
        {
            if (workingMat == null || workingMat.IsDisposed || workingMat.empty())
            {
                return;
            }

            ResolvePipelineSizeFromWorkingMat(workingMat, out int pipelineWidth, out int pipelineHeight);
            int outputWidth = EffectiveRotate90Degree ? pipelineHeight : pipelineWidth;
            int outputHeight = EffectiveRotate90Degree ? pipelineWidth : pipelineHeight;
            int outputMatType = GetOutputMatType();

            Mat outputMat = GetOutputMat();
            if (outputMat != null
                && !outputMat.IsDisposed
                && outputMat.cols() == outputWidth
                && outputMat.rows() == outputHeight
                && outputMat.type() == outputMatType
                && _frameWidth == outputWidth
                && _frameHeight == outputHeight)
            {
                return;
            }

            EstablishFrameMatLayoutFromWorkingMatWithoutPixels(workingMat);
        }

        private void EstablishFrameMatLayoutFromWorkingMatWithoutPixels(Mat workingMat)
        {
            int outputMatType = GetOutputMatType();
            ResolvePipelineSizeFromWorkingMat(workingMat, out int pipelineWidth, out int pipelineHeight);

            EnsureFrameMat(pipelineWidth, pipelineHeight, outputMatType);

            if (EffectiveRotate90Degree)
            {
                EnsureRotatedBuffer(pipelineHeight, pipelineWidth, outputMatType);
            }
            else
            {
                ReleaseRotatedBuffer();
            }

            UpdateFrameDimensions(pipelineWidth, pipelineHeight);
            ApplyReadyPlaceholder();
            CommitLayoutChangesAndRaiseEvents();
        }

        private void ResolvePipelineSizeFromWorkingMat(Mat workingMat, out int pipelineWidth, out int pipelineHeight)
        {
            pipelineWidth = workingMat.cols();
            pipelineHeight = workingMat.rows();
            if (_orientationCorrector != null && _orientationCorrector.NeedsRotatedBuffer(_grabber))
            {
                pipelineWidth = workingMat.rows();
                pipelineHeight = workingMat.cols();
            }
        }

        private void ApplyReadyPlaceholderIfPausedLayoutFallback()
        {
            if (_state == MatSourceState.Paused)
            {
                ApplyReadyPlaceholder();
            }
        }

        private void ApplyReadyPlaceholderIfTickPipelineSkipped()
        {
            if (_state == MatSourceState.Playing && !ShouldProcessFrameOnTick())
            {
                ApplyReadyPlaceholder();
            }
        }

        private bool ShouldProcessFrameOnTick()
        {
            return _updateFrameMatOnTick || _derivedFrames.Count > 0;
        }

        private void ApplyReadyPlaceholderIfReady()
        {
            if (_state == MatSourceState.Ready)
            {
                ApplyReadyPlaceholder();
            }
        }

        private void ApplyReadyPlaceholder()
        {
            if (_frameMat == null)
            {
                return;
            }

            _frameMat.setTo(GetReadyPlaceholderScalar());

            Mat rotated90Mat = null;
            if (EffectiveRotate90Degree && _rotatedBuffer != null)
            {
                rotated90Mat = _rotatedBuffer;
            }

            SourceToMatUtils.ApplyMatTransformations(_frameMat, rotated90Mat, FlipVertical, FlipHorizontal);
            ApplyDerivedFramesFromCurrentOutput();
        }

        private void ApplyDerivedFramesFromCurrentOutput()
        {
            if (_derivedFrames.Count == 0)
            {
                return;
            }

            Mat sourceFrameMat = GetOutputMat();
            if (sourceFrameMat == null)
            {
                return;
            }

            var context = new DerivedFrameContext(
                _didUpdateThisFrame,
                _sourceUpdateIndex,
                _playingTickIndex,
                0f,
                OutputColorFormat);

            _derivedFrames.ApplyAll(sourceFrameMat, in context);
        }

        private Scalar GetReadyPlaceholderScalar()
        {
            switch (OutputColorFormat)
            {
                case SourceToMatColorFormat.GRAY:
                    return new Scalar(READY_PLACEHOLDER_VALUE);
                case SourceToMatColorFormat.RGB:
                case SourceToMatColorFormat.BGR:
                    return new Scalar(READY_PLACEHOLDER_VALUE, READY_PLACEHOLDER_VALUE, READY_PLACEHOLDER_VALUE);
                case SourceToMatColorFormat.RGBA:
                case SourceToMatColorFormat.BGRA:
                    return new Scalar(READY_PLACEHOLDER_VALUE, READY_PLACEHOLDER_VALUE, READY_PLACEHOLDER_VALUE, 255);
                default:
                    return new Scalar(READY_PLACEHOLDER_VALUE, READY_PLACEHOLDER_VALUE, READY_PLACEHOLDER_VALUE);
            }
        }

        private void NotifyDerivedFrames(float deltaTime, bool sourceDidUpdateThisFrame)
        {
            Mat sourceFrameMat = GetOutputMat();
            if (sourceFrameMat == null)
            {
                return;
            }

            var context = new DerivedFrameContext(
                sourceDidUpdateThisFrame,
                _sourceUpdateIndex,
                _playingTickIndex,
                deltaTime,
                OutputColorFormat);

            _derivedFrames.TickAll(sourceFrameMat, in context);
        }

        /// <summary>
        /// Re-applies derived frame outputs whose buffers are stale relative to the current source layout
        /// or derived settings.
        /// </summary>
        /// <remarks>
        /// Called automatically after primary layout re-establishment and after layout-affecting
        /// <see cref="DerivedFrameCollection.AddOrUpdateSettings"/> while this source is initialized.
        /// Does not depend on <see cref="Tick"/> or <see cref="DidUpdateThisFrame"/>, so
        /// <see cref="DerivedFrameSettings.ProcessEveryNFrames"/> skip slots cannot delay layout sync.
        /// When <paramref name="pendingLayoutChanges"/> is non-null, changed derived frame names are appended
        /// instead of raising <see cref="OnDerivedFrameLayoutChanged"/> immediately.
        /// </remarks>
        /// <param name="pendingLayoutChanges">
        /// When non-null, collects derived frame names whose output layout changed instead of raising events.
        /// </param>
        public void SyncDerivedFrameBuffersIfStale(IList<string> pendingLayoutChanges = null)
        {
            if (_disposed || _derivedFrames.Count == 0)
            {
                return;
            }

            Mat sourceFrameMat = GetOutputMat();
            if (sourceFrameMat == null)
            {
                return;
            }

            var context = new DerivedFrameContext(
                _didUpdateThisFrame,
                _sourceUpdateIndex,
                _playingTickIndex,
                0f,
                OutputColorFormat);

            _derivedFrames.SyncBuffersIfStale(sourceFrameMat, in context, pendingLayoutChanges);
        }

        private void CommitLayoutChangesAndRaiseEvents()
        {
            bool primaryLayoutChanged = TryCommitOutputLayoutSilently();

            if (_derivedFrames.Count > 0)
            {
                _pendingDerivedLayoutChanges.Clear();
                SyncDerivedFrameBuffersIfStale(_pendingDerivedLayoutChanges);

                if (primaryLayoutChanged)
                {
                    RaiseFrameMatLayoutChangedIfEstablished();
                }

                RaisePendingDerivedFrameLayoutChanges(_pendingDerivedLayoutChanges);
                return;
            }

            if (primaryLayoutChanged)
            {
                RaiseFrameMatLayoutChangedIfEstablished();
            }
        }

        private bool TryCommitOutputLayoutSilently()
        {
            if (!TryGetCurrentOutputLayoutSignature(out FrameMatLayoutSignature currentLayout))
            {
                return false;
            }

            if (!_layoutEstablished)
            {
                _committedLayout = currentLayout;
                return false;
            }

            if (currentLayout.Equals(_committedLayout))
            {
                return false;
            }

            _committedLayout = currentLayout;
            return true;
        }

        private void RaiseFrameMatLayoutChangedIfEstablished()
        {
            if (!_layoutEstablished)
            {
                return;
            }

            OnFrameMatLayoutChanged?.Invoke();
        }

        private void RaisePendingDerivedFrameLayoutChanges(IList<string> pendingLayoutChanges)
        {
            if (pendingLayoutChanges == null || pendingLayoutChanges.Count == 0)
            {
                return;
            }

            for (int i = 0; i < pendingLayoutChanges.Count; i++)
            {
                HandleDerivedFrameLayoutChanged(pendingLayoutChanges[i]);
            }
        }

        private void HandleDerivedFrameLayoutChanged(string derivedFrameName)
        {
            if (!_layoutEstablished)
            {
                return;
            }

            OnDerivedFrameLayoutChanged?.Invoke(derivedFrameName);
        }

        private void HandleDerivedFrameLayoutAffectingSettingsChanged()
        {
            if (_disposed || !IsInitialized)
            {
                return;
            }

            if (_derivedFrames.Count == 0)
            {
                return;
            }

            _pendingDerivedLayoutChanges.Clear();
            SyncDerivedFrameBuffersIfStale(_pendingDerivedLayoutChanges);
            RaisePendingDerivedFrameLayoutChanges(_pendingDerivedLayoutChanges);
        }

        private bool TryGetCurrentOutputLayoutSignature(out FrameMatLayoutSignature layoutSignature)
        {
            Mat outputMat = GetOutputMat();
            if (outputMat == null)
            {
                layoutSignature = default;
                return false;
            }

            layoutSignature = new FrameMatLayoutSignature(outputMat.cols(), outputMat.rows(), outputMat.type());
            return true;
        }

        private void ResetLayoutState()
        {
            _layoutEstablished = false;
            _committedLayout = default;
            _derivedFrames.ResetCommittedLayouts();
        }

        private Mat GetOutputMat()
        {
            if (EffectiveRotate90Degree && _rotatedBuffer != null)
            {
                return _rotatedBuffer;
            }

            return _frameMat;
        }

        private void CopyOrConvertColor(Mat sourceMat, Mat destinationMat)
        {
            if (!SourceToMatUtils.TryCopyOrConvertColor(sourceMat, destinationMat, _baseColorFormat, OutputColorFormat))
            {
                RaiseError(SourceToMatErrorCode.UNKNOWN, "Unsupported color conversion.");
                sourceMat.copyTo(destinationMat);
            }
        }

        private const string FRAME_MAT_DISPOSED_WARNING =
            "MatSourceBase:: Please do not dispose of the Mat returned by FrameMat as it will be reused.";

        private void EnsureFrameMat(int width, int height, int matType)
        {
            if (_frameMat != null && _frameMat.IsDisposed)
            {
                EngineLog.LogWarning(FRAME_MAT_DISPOSED_WARNING);
                _frameMat = null;
            }

            if (_frameMat == null ||
                _frameMat.cols() != width ||
                _frameMat.rows() != height ||
                _frameMat.type() != matType)
            {
                _frameMat?.Dispose();
                _frameMat = new Mat(height, width, matType);
            }
        }

        private void EnsureRotatedBuffer(int width, int height, int matType)
        {
            if (_rotatedBuffer != null && _rotatedBuffer.IsDisposed)
            {
                EngineLog.LogWarning(FRAME_MAT_DISPOSED_WARNING);
                _rotatedBuffer = null;
            }

            if (_rotatedBuffer == null ||
                _rotatedBuffer.cols() != width ||
                _rotatedBuffer.rows() != height ||
                _rotatedBuffer.type() != matType)
            {
                _rotatedBuffer?.Dispose();
                _rotatedBuffer = new Mat(height, width, matType);
            }
        }

        private void EnsureOrientationScratch(int width, int height, int matType)
        {
            if (_orientationScratch != null && _orientationScratch.IsDisposed)
            {
                _orientationScratch = null;
            }

            if (_orientationScratch == null ||
                _orientationScratch.cols() != width ||
                _orientationScratch.rows() != height ||
                _orientationScratch.type() != matType)
            {
                _orientationScratch?.Dispose();
                _orientationScratch = new Mat(height, width, matType);
            }
        }

        private void ReleaseRotatedBuffer()
        {
            _rotatedBuffer?.Dispose();
            _rotatedBuffer = null;
        }

        private void ReleaseOrientationScratch()
        {
            _orientationScratch?.Dispose();
            _orientationScratch = null;
        }

        private void UpdateFrameDimensions(int pipelineWidth, int pipelineHeight)
        {
            Mat outputMat = GetOutputMat();
            if (outputMat != null)
            {
                _frameWidth = outputMat.cols();
                _frameHeight = outputMat.rows();
            }
            else if (EffectiveRotate90Degree)
            {
                _frameWidth = pipelineHeight;
                _frameHeight = pipelineWidth;
            }
            else
            {
                _frameWidth = pipelineWidth;
                _frameHeight = pipelineHeight;
            }
        }

        private int GetOutputMatType()
        {
            return CvType.CV_8UC(SourceToMatUtils.Channels(OutputColorFormat));
        }

        private async Task SafeCloseGrabberAsync(CancellationToken cancellationToken)
        {
            try
            {
                // Avoid ConfigureAwait(false) before CloseAsync (host marshaling).
                await _grabber.CloseAsync(cancellationToken);
            }
            catch
            {
                // Best-effort cleanup after a failed initialization.
            }
        }

        private void DisposeWorkingBuffers()
        {
            _frameMat?.Dispose();
            _frameMat = null;
            ReleaseRotatedBuffer();
            ReleaseOrientationScratch();
            _frameWidth = 0;
            _frameHeight = 0;
            _derivedFrames.ResetAllTickState();
            ResetLayoutState();
        }

        /// <summary>
        /// Clears <see cref="DidUpdateThisFrame"/> for the current tick.
        /// </summary>
        protected void ClearDidUpdateThisFrame()
        {
            _didUpdateThisFrame = false;
        }

        /// <summary>
        /// Called after <see cref="Rotate90Degree"/> changes and before the output layout is re-established.
        /// </summary>
        protected virtual void OnRotate90DegreeChanged()
        {
        }

        /// <summary>
        /// Copies source-specific <c>Requested*</c> settings onto the injected grabber immediately before <see cref="IFrameGrabber.OpenAsync"/>.
        /// Derived file-based sources override this hook; the default is a no-op.
        /// </summary>
        protected virtual void SyncGrabberBeforeOpen()
        {
        }

        /// <summary>
        /// Raises <see cref="OnErrorOccurred"/> with the specified error code and message.
        /// </summary>
        /// <param name="errorCode">The expected runtime error code.</param>
        /// <param name="message">A human-readable error message.</param>
        protected void RaiseError(SourceToMatErrorCode errorCode, string message)
        {
            OnErrorOccurred?.Invoke(errorCode, message);
        }

        private void ThrowIfDestroyed()
        {
            if (_disposed || _state == MatSourceState.Destroyed)
            {
                throw new SourceToMatException("The source has been disposed.");
            }
        }

        private void EnsureState(params MatSourceState[] allowedStates)
        {
            for (int i = 0; i < allowedStates.Length; i++)
            {
                if (_state == allowedStates[i])
                {
                    return;
                }
            }

            throw new SourceToMatException("Invalid state transition from {0}.", _state);
        }

        private static SourceToMatColorFormat InferColorFormat(Mat mat)
        {
            switch (mat.channels())
            {
                case 1:
                    return SourceToMatColorFormat.GRAY;
                case 3:
                    return SourceToMatColorFormat.BGR;
                case 4:
                    return SourceToMatColorFormat.BGRA;
                default:
                    return SourceToMatColorFormat.BGR;
            }
        }

        private SourceToMatColorFormat ResolveGrabberColorFormat(Mat workingMat)
        {
            return InferGrabberColorFormat(workingMat);
        }

        /// <summary>
        /// Resolves the grabber frame color format used for output conversion.
        /// Override in derived sources when channel order is known and differs from <see cref="InferColorFormat"/>.
        /// </summary>
        /// <param name="workingMat">The frame returned by the grabber.</param>
        /// <returns>The source color format of <paramref name="workingMat"/>.</returns>
        protected virtual SourceToMatColorFormat InferGrabberColorFormat(Mat workingMat)
        {
            return InferColorFormat(workingMat);
        }

        /// <summary>
        /// For the existing synchronous <see cref="Dispose"/> path only. Polls on each iteration while yielding via
        /// <see cref="Task.Yield"/>. Do not add new call sites; single-threaded hosts must use <see cref="DisposeAsync"/>.
        /// </summary>
        /// <param name="timeout">When <see langword="null"/>, waits indefinitely.</param>
        /// <returns><see langword="true"/> when the task completed; <see langword="false"/> on timeout.</returns>
        private static bool TryWaitForTaskUntilCompleteOrTimeout(Task task, TimeSpan? timeout) =>
            PollUntilTaskCompleteOrTimeout(task, timeout, () => Task.Yield().GetAwaiter().GetResult());

        /// <summary>
        /// For asynchronous APIs. Polls on each iteration with <see cref="Task.Yield"/> so the host message loop or scheduler can advance (avoids starving single-threaded runtimes).
        /// </summary>
        /// <param name="timeout">When <see langword="null"/>, waits indefinitely.</param>
        /// <returns><see langword="true"/> when the task completed; <see langword="false"/> on timeout.</returns>
        private static Task<bool> TryWaitForTaskUntilCompleteOrTimeoutAsync(Task task, TimeSpan? timeout) =>
            PollUntilTaskCompleteOrTimeoutAsync(task, timeout);

        /// <summary>
        /// Polls until <paramref name="task"/> completes or <paramref name="timeout"/> elapses (synchronous yield).
        /// Existing <see cref="Dispose"/> path only. Do not add new call sites.
        /// </summary>
        private static bool PollUntilTaskCompleteOrTimeout(Task task, TimeSpan? timeout, Action yieldStep)
        {
            if (!timeout.HasValue)
            {
                while (!task.IsCompleted)
                {
                    yieldStep();
                }

                return true;
            }

            Stopwatch stopwatch = Stopwatch.StartNew();

            while (!task.IsCompleted)
            {
                if (stopwatch.Elapsed >= timeout.Value)
                {
                    return false;
                }

                yieldStep();
            }

            return true;
        }

        /// <summary>
        /// Polls until <paramref name="task"/> completes or <paramref name="timeout"/> elapses (asynchronous yield).
        /// </summary>
        private static async Task<bool> PollUntilTaskCompleteOrTimeoutAsync(Task task, TimeSpan? timeout)
        {
            if (!timeout.HasValue)
            {
                while (!task.IsCompleted)
                {
                    await Task.Yield();
                }

                return true;
            }

            Stopwatch stopwatch = Stopwatch.StartNew();

            while (!task.IsCompleted)
            {
                if (stopwatch.Elapsed >= timeout.Value)
                {
                    return false;
                }

                await Task.Yield();
            }

            return true;
        }
    }
}
