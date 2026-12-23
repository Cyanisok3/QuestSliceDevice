using System;
using System.Threading;
using System.Threading.Tasks;

namespace OpenCVForUnity.Extensions.SourceToMat
{
    /// <summary>
    /// Shared helpers for captured main-thread affinity and marshaling in host-integrated SourceToMat grabbers.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Two layers after <c>ConfigureAwait(false)</c>:</b>
    /// </para>
    /// <list type="table">
    /// <listheader>
    /// <term>Layer</term>
    /// <description>Symptom and API</description>
    /// </listheader>
    /// <item>
    /// <term>1 — Marshaling</term>
    /// <description>
    /// The managed thread id may already match the captured main thread, but
    /// <see cref="SynchronizationContext.Current"/> no longer matches the captured context. Post-based waits can
    /// deadlock on single-threaded hosts. Use <see cref="EnsureCapturedMainThreadAsync"/> and
    /// <see cref="RunOnCapturedMainThreadAsync"/> (thread-id-first). These APIs do <b>not</b> restore
    /// <see cref="SynchronizationContext.Current"/> and do <b>not</b> advance the host message loop.
    /// </description>
    /// </item>
    /// <item>
    /// <term>2 — Host loop</term>
    /// <description>
    /// Bare <see cref="Task.Yield"/> does not advance host state that updates once per message-loop tick.
    /// Use <see cref="ResolveCapturedSynchronizationContext"/>,
    /// <see cref="SourceToMatSynchronizationContextScope"/>, and host-loop ticks via
    /// <see cref="SourceToMatHostWait"/> or <see cref="YieldCapturedSynchronizationContextAsync"/> inside the scope.
    /// </description>
    /// </item>
    /// </list>
    /// <para>
    /// <b>Wait loops:</b> Do not write timeout <c>while</c> loops by hand. Use
    /// <see cref="SourceToMatHostWait.WaitUntilOnHostLoopAsync"/> (loop contract:
    /// <see cref="SourceToMatWait"/>). This type is the marshaling and one-tick yield primitive;
    /// <see cref="SourceToMatHostWait"/> owns host-loop predicate waits.
    /// </para>
    /// <para>
    /// <b>Host-integrated grabbers:</b> capture <see cref="Thread.ManagedThreadId"/> and
    /// <see cref="SynchronizationContext.Current"/> in the constructor on the host main thread. Use
    /// <see cref="RunOnCapturedMainThreadAsync"/> for short host API work outside host-loop waits (for example
    /// <c>CloseAsync</c>; scope is not required for close). When <c>OpenAsync</c> depends on the message loop,
    /// <c>await EnsureCapturedMainThreadAsync</c> (Layer 1), resolve context with
    /// <see cref="ResolveCapturedSynchronizationContext"/>, then wrap the full Open body in
    /// <see cref="SourceToMatSynchronizationContextScope"/> (Layer 2).
    /// </para>
    /// <para>
    /// Product-specific Open sequences (which events to wait on, permission prompts, GPU readiness, and similar)
    /// belong in host integration documentation for your runtime (not in Extensions). This type documents only
    /// shared marshaling and host-loop primitives.
    /// </para>
    /// <para>
    /// <b>Anti-patterns:</b>
    /// </para>
    /// <list type="bullet">
    /// <item><description>
    /// Relying on Layer 1 alone for Open waits (<see cref="EnsureCapturedMainThreadAsync"/> does not advance the
    /// host message loop).
    /// </description></item>
    /// <item><description>
    /// Bare <see cref="Task.Yield"/> or <see cref="YieldCapturedSynchronizationContextAsync"/> without
    /// <see cref="SourceToMatSynchronizationContextScope"/> (single-threaded hosts can deadlock or spin).
    /// </description></item>
    /// <item><description>
    /// Using <see cref="InitTimeoutBudget.Token"/> as a timeout signal (see <see cref="SourceToMatWait"/>).
    /// </description></item>
    /// <item><description>
    /// Calling host APIs on paths where <see cref="SynchronizationContext.Current"/> is not the captured context.
    /// </description></item>
    /// </list>
    /// </remarks>
    public static class SourceToMatHostMarshaling
    {
        // Public Methods
        /// <summary>
        /// Returns whether the current <see cref="Thread.ManagedThreadId"/> matches the captured main thread.
        /// </summary>
        /// <remarks>
        /// Used by thread-id-first grabber marshaling (<see cref="RunOnCapturedMainThreadAsync"/>,
        /// <see cref="EnsureCapturedMainThreadAsync"/>). This check does not validate
        /// <see cref="SynchronizationContext.Current"/>.
        /// </remarks>
        /// <param name="mainThreadId">Managed thread id captured on the host main thread.</param>
        /// <returns><see langword="true"/> when the ids match; otherwise <see langword="false"/>.</returns>
        public static bool IsCapturedMainThreadId(int mainThreadId)
        {
            return mainThreadId != 0 && Thread.CurrentThread.ManagedThreadId == mainThreadId;
        }

        /// <summary>
        /// Resolves the <see cref="SynchronizationContext"/> used for grabber <c>OpenAsync</c> host-loop waits.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Call at the start of grabber <c>OpenAsync</c> after Layer 1 marshaling. Pass the result to
        /// <see cref="SourceToMatSynchronizationContextScope"/> and
        /// <see cref="YieldCapturedSynchronizationContextAsync"/> instead of using the raw constructor capture when
        /// <c>ConfigureAwait(false)</c> may have run.
        /// </para>
        /// <para>
        /// Prefer the context captured in the grabber constructor on the host main thread. When that capture is
        /// <see langword="null"/> but execution is already on the captured main thread (for example after
        /// <see cref="EnsureCapturedMainThreadAsync"/>), falls back to <see cref="SynchronizationContext.Current"/>.
        /// </para>
        /// <para>
        /// Re-apply <see cref="SourceToMatSynchronizationContextScope"/> before a host-loop yield when an await
        /// inside the Open body may clear <see cref="SynchronizationContext.Current"/> (for example nested
        /// permission polling).
        /// </para>
        /// </remarks>
        /// <param name="mainThreadId">Managed thread id captured on the host main thread.</param>
        /// <param name="capturedMainThreadContext">
        /// Synchronization context captured on the main thread; may be <see langword="null"/>.
        /// </param>
        /// <returns>
        /// The context to pass to <see cref="SourceToMatSynchronizationContextScope"/> and
        /// <see cref="YieldCapturedSynchronizationContextAsync"/>, or <see langword="null"/> when none is available.
        /// </returns>
        public static SynchronizationContext ResolveCapturedSynchronizationContext(
            int mainThreadId,
            SynchronizationContext capturedMainThreadContext)
        {
            if (capturedMainThreadContext != null)
            {
                return capturedMainThreadContext;
            }

            if (!IsCapturedMainThreadId(mainThreadId))
            {
                return null;
            }

            return SynchronizationContext.Current;
        }

        /// <summary>
        /// Waits until execution is on the captured main thread identified by <paramref name="mainThreadId"/>.
        /// </summary>
        /// <remarks>
        /// <para>
        /// <b>Layer 1 (marshaling) only.</b> Does not restore <see cref="SynchronizationContext.Current"/> and does
        /// not advance the host message loop. Pair with <see cref="SourceToMatSynchronizationContextScope"/> for
        /// host-loop waits in <c>OpenAsync</c>.
        /// </para>
        /// <para>
        /// When the current managed thread id already matches, completes immediately without posting, even if
        /// <see cref="SynchronizationContext.Current"/> differs. Otherwise posts to
        /// <paramref name="mainThreadContext"/> when available. After this task completes, the awaiter continuation
        /// may still run off the captured synchronization context.
        /// </para>
        /// </remarks>
        /// <param name="mainThreadId">Managed thread id of the captured main thread.</param>
        /// <param name="mainThreadContext">
        /// Synchronization context captured on the main thread; may be <see langword="null"/>.
        /// </param>
        /// <param name="cancellationToken">Token used to cancel the wait.</param>
        /// <returns>A task that completes when the caller is on the main thread.</returns>
        public static Task EnsureCapturedMainThreadAsync(
            int mainThreadId,
            SynchronizationContext mainThreadContext,
            CancellationToken cancellationToken)
        {
            if (IsCapturedMainThreadId(mainThreadId))
            {
                return Task.CompletedTask;
            }

            cancellationToken.ThrowIfCancellationRequested();

            if (mainThreadContext == null)
            {
                return EnsureCapturedMainThreadByYieldAsync(mainThreadId, cancellationToken);
            }

            var tcs = new TaskCompletionSource<bool>();
            mainThreadContext.Post(
                _ => tcs.TrySetResult(true),
                null);

            if (!cancellationToken.CanBeCanceled)
            {
                return tcs.Task;
            }

            return WaitWithCancellationAsync(tcs, cancellationToken);
        }

        /// <summary>
        /// Runs <paramref name="action"/> on the captured main thread.
        /// </summary>
        /// <remarks>
        /// <para>
        /// <b>Layer 1 (marshaling) only.</b> Typical use: grabber <c>CloseAsync</c> and other short host API work
        /// that does not wait across host-loop ticks. Does not restore <see cref="SynchronizationContext.Current"/>.
        /// </para>
        /// <para>
        /// When the current managed thread id already matches, runs <paramref name="action"/> synchronously without
        /// posting, even if <see cref="SynchronizationContext.Current"/> differs. Otherwise posts to
        /// <paramref name="mainThreadContext"/> so host APIs are safe.
        /// </para>
        /// </remarks>
        /// <param name="mainThreadId">Managed thread id of the captured main thread.</param>
        /// <param name="mainThreadContext">
        /// Synchronization context captured on the main thread when the grabber was constructed.
        /// </param>
        /// <param name="action">The action to run on the main thread.</param>
        /// <param name="cancellationToken">Token used to cancel before the action runs.</param>
        /// <returns>A task that completes when <paramref name="action"/> has finished.</returns>
        public static Task RunOnCapturedMainThreadAsync(
            int mainThreadId,
            SynchronizationContext mainThreadContext,
            Action action,
            CancellationToken cancellationToken)
        {
            if (action == null)
            {
                throw new ArgumentNullException(nameof(action));
            }

            if (IsCapturedMainThreadId(mainThreadId))
            {
                cancellationToken.ThrowIfCancellationRequested();
                action();
                return Task.CompletedTask;
            }

            cancellationToken.ThrowIfCancellationRequested();

            if (mainThreadContext == null)
            {
                throw new InvalidOperationException(
                    "Captured SynchronizationContext was not available. Construct the grabber on the host main thread with a captured context.");
            }

            var tcs = new TaskCompletionSource<bool>();
            mainThreadContext.Post(
                _ =>
                {
                    try
                    {
                        if (cancellationToken.IsCancellationRequested)
                        {
                            tcs.TrySetCanceled(cancellationToken);
                            return;
                        }

                        action();
                        tcs.TrySetResult(true);
                    }
                    catch (OperationCanceledException operationCanceledException)
                    {
                        tcs.TrySetCanceled(operationCanceledException.CancellationToken);
                    }
                    catch (Exception exception)
                    {
                        tcs.TrySetException(exception);
                    }
                },
                null);

            return tcs.Task;
        }

        /// <summary>
        /// Yields until the captured <see cref="SynchronizationContext"/> processes one posted continuation.
        /// </summary>
        /// <remarks>
        /// <para>
        /// <b>Layer 2 — host-loop tick.</b> One message-loop advance via the captured
        /// <see cref="SynchronizationContext"/>. Used by <see cref="SourceToMatHostWait"/> each iteration
        /// (predicate polling and event-driven outer waits on <c>tcs.Task.IsCompleted</c>).
        /// </para>
        /// <para>
        /// Call inside <see cref="SourceToMatSynchronizationContextScope"/> (or a nested scope when an inner await
        /// may clear <see cref="SynchronizationContext.Current"/>) while on the captured main thread so posting does
        /// not deadlock on single-threaded hosts. Pass the context from
        /// <see cref="ResolveCapturedSynchronizationContext"/>. When <paramref name="mainThreadContext"/> is
        /// <see langword="null"/>, falls back to <see cref="Task.Yield"/>, which does not satisfy Layer 2 after
        /// <c>ConfigureAwait(false)</c>.
        /// </para>
        /// <para>
        /// For predicate loops with timeout, prefer <see cref="SourceToMatHostWait.WaitUntilOnHostLoopAsync"/>
        /// instead of a hand-written <c>while</c> around this method.
        /// </para>
        /// </remarks>
        /// <param name="mainThreadContext">
        /// Synchronization context captured on the host main thread; when <see langword="null"/>, falls back to
        /// <see cref="Task.Yield"/>.
        /// </param>
        /// <param name="cancellationToken">Token used to cancel the wait.</param>
        /// <returns>A task that completes after the synchronization context pumps one continuation.</returns>
        public static async Task YieldCapturedSynchronizationContextAsync(
            SynchronizationContext mainThreadContext,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (mainThreadContext == null)
            {
                await Task.Yield();
                return;
            }

            var tcs = new TaskCompletionSource<bool>();
            mainThreadContext.Post(_ => tcs.TrySetResult(true), null);

            if (!cancellationToken.CanBeCanceled)
            {
                await tcs.Task;
                return;
            }

            await WaitWithCancellationAsync(tcs, cancellationToken);
        }

        // Private Methods
        private static async Task EnsureCapturedMainThreadByYieldAsync(
            int mainThreadId,
            CancellationToken cancellationToken)
        {
            while (!IsCapturedMainThreadId(mainThreadId))
            {
                cancellationToken.ThrowIfCancellationRequested();
                await Task.Yield();
            }
        }

        private static async Task WaitWithCancellationAsync(
            TaskCompletionSource<bool> tcs,
            CancellationToken cancellationToken)
        {
            using (cancellationToken.Register(
                () => tcs.TrySetCanceled(cancellationToken)))
            {
                await tcs.Task;
            }
        }
    }

    /// <summary>
    /// Temporarily restores a captured <see cref="SynchronizationContext"/> for the current async flow.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Layer 2 (host loop).</b> Wrap the full host-loop-dependent body of grabber
    /// <see cref="Grabbers.IFrameGrabber.OpenAsync"/> in this scope. Use
    /// <see cref="SourceToMatHostMarshaling.ResolveCapturedSynchronizationContext"/> for the
    /// <paramref name="captured"/> argument.
    /// </para>
    /// <para>
    /// Host-loop ticks via <see cref="SourceToMatHostWait"/> or
    /// <see cref="SourceToMatHostMarshaling.YieldCapturedSynchronizationContextAsync"/> run inside this scope (or a
    /// nested scope when an inner await may clear <see cref="SynchronizationContext.Current"/>).
    /// </para>
    /// <para>
    /// When <paramref name="captured"/> is <see langword="null"/>, the scope is a no-op (nothing is saved or
    /// restored). Prefer constructing grabbers on the host main thread so a non-null context is captured.
    /// </para>
    /// <para>
    /// Always dispose (for example <c>using</c>) so <see cref="SynchronizationContext.Current"/> is restored.
    /// Nesting is supported: each scope saves and restores its own previous context.
    /// </para>
    /// </remarks>
    public readonly struct SourceToMatSynchronizationContextScope : IDisposable
    {
        private readonly SynchronizationContext _previousContext;
        private readonly bool _isActive;

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceToMatSynchronizationContextScope"/> struct.
        /// </summary>
        /// <param name="captured">
        /// Synchronization context captured on the main thread; <see langword="null"/> makes the scope a no-op.
        /// </param>
        public SourceToMatSynchronizationContextScope(SynchronizationContext captured)
        {
            if (captured == null)
            {
                _previousContext = null;
                _isActive = false;
                return;
            }

            _previousContext = SynchronizationContext.Current;
            SynchronizationContext.SetSynchronizationContext(captured);
            _isActive = true;
        }

        /// <summary>
        /// Restores <see cref="SynchronizationContext.Current"/> to the value from before this scope was created.
        /// </summary>
        public void Dispose()
        {
            if (!_isActive)
            {
                return;
            }

            SynchronizationContext.SetSynchronizationContext(_previousContext);
        }
    }
}
