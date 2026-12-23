using System;
using System.Threading;
using System.Threading.Tasks;

namespace OpenCVForUnity.Extensions.SourceToMat
{
    /// <summary>
    /// Shared wait loop for SourceToMat initialization and first-frame waits.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Timeout is <see cref="InitTimeoutBudget.IsExpired"/> (stopwatch / wall-clock remaining budget).
    /// Do not use <see cref="InitTimeoutBudget.Token"/> as the loop condition, as a
    /// <c>CancellationToken.Register</c> timeout, or as the only
    /// <see cref="CancellationToken.ThrowIfCancellationRequested"/> deadline.
    /// <see cref="InitTimeoutBudget.Token"/> is cooperative user cancellation only. On some single-threaded
    /// hosts, time-based token cancellation such as
    /// <c>CancellationTokenSource.CancelAfter</c> does not fire, so a loop that waits only on that token never ends.
    /// </para>
    /// <para>
    /// Loop contract:
    /// </para>
    /// <list type="bullet">
    /// <item><description>
    /// While <see cref="InitTimeoutBudget.IsExpired"/> is <see langword="false"/>, throw if the user token is
    /// canceled, return <see langword="true"/> when the predicate is <see langword="true"/>, otherwise await one tick.
    /// </description></item>
    /// <item><description>
    /// Return <see langword="false"/> when the budget expires before the predicate becomes <see langword="true"/>
    /// (timeout).
    /// </description></item>
    /// <item><description>
    /// Throw <see cref="OperationCanceledException"/> when the user token is canceled.
    /// </description></item>
    /// </list>
    /// <para>
    /// The caller supplies <c>yieldOneTickAsync</c>: one scheduling step per loop iteration.
    /// Host integrations that must pump the main message loop should inject a tick that advances that loop.
    /// Callers already on a compatible <see cref="SynchronizationContext"/> may pass a delegate that awaits
    /// <see cref="Task.Yield"/>. Do not use <c>Task.Delay</c> (including a delay of zero) as the tick.
    /// </para>
    /// </remarks>
    public static class SourceToMatWait
    {
        // Public Methods
        /// <summary>
        /// Waits until <paramref name="predicate"/> is <see langword="true"/>, the budget expires, or
        /// <paramref name="userToken"/> is canceled.
        /// </summary>
        /// <param name="predicate">Returns <see langword="true"/> when the wait should complete. Must not be <see langword="null"/>.</param>
        /// <param name="budget">Shared initialization timeout budget. Must not be <see langword="null"/>.</param>
        /// <param name="userToken">Cooperative user cancellation token. Not a timeout signal.</param>
        /// <param name="yieldOneTickAsync">
        /// Awaits one scheduling tick per loop iteration. The host integration chooses whether that tick advances the
        /// main message loop or yields to the current <see cref="SynchronizationContext"/> (for example via
        /// <see cref="Task.Yield"/>). Must not be <see langword="null"/>.
        /// </param>
        /// <returns>
        /// <see langword="true"/> when <paramref name="predicate"/> became <see langword="true"/>;
        /// <see langword="false"/> when <see cref="InitTimeoutBudget.IsExpired"/> became <see langword="true"/>.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="predicate"/>, <paramref name="budget"/>, or
        /// <paramref name="yieldOneTickAsync"/> is <see langword="null"/>.
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// Thrown when <paramref name="userToken"/> is canceled.
        /// </exception>
        public static async Task<bool> WaitUntilAsync(
            Func<bool> predicate,
            InitTimeoutBudget budget,
            CancellationToken userToken,
            Func<CancellationToken, Task> yieldOneTickAsync)
        {
            if (predicate == null)
            {
                throw new ArgumentNullException(nameof(predicate));
            }

            if (budget == null)
            {
                throw new ArgumentNullException(nameof(budget));
            }

            if (yieldOneTickAsync == null)
            {
                throw new ArgumentNullException(nameof(yieldOneTickAsync));
            }

            while (!budget.IsExpired)
            {
                userToken.ThrowIfCancellationRequested();
                if (predicate())
                {
                    return true;
                }

                await yieldOneTickAsync(userToken);
            }

            return false;
        }
    }
}
