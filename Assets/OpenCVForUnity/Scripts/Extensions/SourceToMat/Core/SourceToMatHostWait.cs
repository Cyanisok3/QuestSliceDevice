using System;
using System.Threading;
using System.Threading.Tasks;

namespace OpenCVForUnity.Extensions.SourceToMat
{
    /// <summary>
    /// Host message-loop wait loop for SourceToMat grabber Open waits.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Host-loop implementation of the wait loop contract in <see cref="SourceToMatWait"/> (timeout is
    /// <see cref="InitTimeoutBudget.IsExpired"/>; user <see cref="CancellationToken"/> is cooperative cancellation
    /// only). Do not use <see cref="InitTimeoutBudget.Token"/> as a timeout signal.
    /// </para>
    /// <para>
    /// Each tick restores the captured <see cref="SynchronizationContext"/> with
    /// <see cref="SourceToMatSynchronizationContextScope"/> and then calls
    /// <see cref="SourceToMatHostMarshaling.YieldCapturedSynchronizationContextAsync"/>. Nested scopes are
    /// supported, so <see cref="WaitUntilOnHostLoopAsync"/> may be called from inside an Open
    /// <see cref="SourceToMatSynchronizationContextScope"/>.
    /// </para>
    /// <para>
    /// Prefer <see cref="WaitUntilOnHostLoopAsync"/> over a hand-written <c>while</c> around
    /// <see cref="SourceToMatHostMarshaling.YieldCapturedSynchronizationContextAsync"/>.
    /// </para>
    /// <para>
    /// Event-based waits may use <see cref="TaskCompletionSource{TResult}"/> and
    /// <c>CancellationToken.Register</c> on the <em>user</em> token. Drive the outer wait with
    /// <see cref="WaitUntilOnHostLoopAsync"/> on <c>tcs.Task.IsCompleted</c>. When the budget expires, call
    /// <c>TrySetCanceled</c> on the source; do not rely on <c>CancelAfter</c> to unblock the wait.
    /// </para>
    /// </remarks>
    public static class SourceToMatHostWait
    {
        // Public Methods
        /// <summary>
        /// Waits until <paramref name="predicate"/> is <see langword="true"/>, pumping the host message loop each tick.
        /// </summary>
        /// <param name="predicate">Returns <see langword="true"/> when the wait should complete. Must not be <see langword="null"/>.</param>
        /// <param name="budget">Shared initialization timeout budget. Must not be <see langword="null"/>.</param>
        /// <param name="userToken">Cooperative user cancellation token. Not a timeout signal.</param>
        /// <param name="hostLoopContext">
        /// Captured <see cref="SynchronizationContext"/> from
        /// <see cref="SourceToMatHostMarshaling.ResolveCapturedSynchronizationContext"/>; may be
        /// <see langword="null"/>.
        /// </param>
        /// <returns>
        /// <see langword="true"/> when <paramref name="predicate"/> became <see langword="true"/>;
        /// <see langword="false"/> when <see cref="InitTimeoutBudget.IsExpired"/> became <see langword="true"/>.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="predicate"/> or <paramref name="budget"/> is <see langword="null"/>.
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// Thrown when <paramref name="userToken"/> is canceled.
        /// </exception>
        public static Task<bool> WaitUntilOnHostLoopAsync(
            Func<bool> predicate,
            InitTimeoutBudget budget,
            CancellationToken userToken,
            SynchronizationContext hostLoopContext)
        {
            if (predicate == null)
            {
                throw new ArgumentNullException(nameof(predicate));
            }

            if (budget == null)
            {
                throw new ArgumentNullException(nameof(budget));
            }

            return SourceToMatWait.WaitUntilAsync(
                predicate,
                budget,
                userToken,
                token => YieldHostLoopTickAsync(hostLoopContext, token));
        }

        /// <summary>
        /// Yields one host-loop tick under <see cref="SourceToMatSynchronizationContextScope"/>.
        /// </summary>
        /// <remarks>
        /// Used by <see cref="WaitUntilOnHostLoopAsync"/>. Call directly only when a single host-loop tick is
        /// required (for example to resume the loop after <c>ConfigureAwait(false)</c>) and a predicate wait is not
        /// appropriate. Polling loops should use <see cref="WaitUntilOnHostLoopAsync"/>.
        /// </remarks>
        /// <param name="hostLoopContext">
        /// Captured <see cref="SynchronizationContext"/> for the yield; may be <see langword="null"/>.
        /// </param>
        /// <param name="userToken">Cooperative user cancellation token.</param>
        /// <returns>A task that completes after one host-loop continuation.</returns>
        public static async Task YieldHostLoopTickAsync(
            SynchronizationContext hostLoopContext,
            CancellationToken userToken)
        {
            using (new SourceToMatSynchronizationContextScope(hostLoopContext))
            {
                await SourceToMatHostMarshaling.YieldCapturedSynchronizationContextAsync(
                    hostLoopContext,
                    userToken);
            }
        }
    }
}
