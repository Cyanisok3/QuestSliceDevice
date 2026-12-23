using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace OpenCVForUnity.Extensions.SourceToMat
{
    /// <summary>
    /// Shared initialization timeout budget for <see cref="Grabbers.IFrameGrabber.OpenAsync"/> and first-frame wait.
    /// Time spent inside <see cref="RunOutsideTimeoutAsync"/> does not consume the budget
    /// (for example long-running host prompts such as OS permission dialogs). A timeout of zero or less means unlimited.
    /// </summary>
    public sealed class InitTimeoutBudget : IDisposable
    {
        // Private Fields
        private readonly int _timeoutMs;
        private readonly CancellationToken _userToken;
        private readonly Stopwatch _stopwatch;
        private long _pausedElapsedMs;
        private bool _isOutsideTimeout;
        private bool _disposed;

        // Public Properties
        /// <summary>
        /// Gets the cooperative user cancellation token passed to <see cref="FromMilliseconds"/>.
        /// This token is not canceled when the wall-clock budget is exhausted; use <see cref="IsExpired"/>
        /// as the Open / first-frame deadline. Do not use this token as a timeout signal.
        /// </summary>
        public CancellationToken Token
        {
            get
            {
                ThrowIfDisposed();
                return _userToken;
            }
        }

        /// <summary>
        /// Gets whether the Open / first-frame wall-clock budget has been exhausted.
        /// Always <see langword="false"/> when the timeout is unlimited.
        /// This is the only timeout signal; <see cref="Token"/> is not canceled when the budget expires.
        /// </summary>
        public bool IsExpired
        {
            get
            {
                ThrowIfDisposed();
                if (_timeoutMs <= 0)
                {
                    return false;
                }

                return GetEffectiveElapsedMs() >= _timeoutMs;
            }
        }

        /// <summary>
        /// Gets the remaining budget in milliseconds, or <see cref="int.MaxValue"/> when unlimited.
        /// </summary>
        public int RemainingMilliseconds
        {
            get
            {
                ThrowIfDisposed();
                if (_timeoutMs <= 0)
                {
                    return int.MaxValue;
                }

                long remaining = _timeoutMs - GetEffectiveElapsedMs();
                if (remaining <= 0)
                {
                    return 0;
                }

                return remaining > int.MaxValue ? int.MaxValue : (int)remaining;
            }
        }

        // Constructors
        private InitTimeoutBudget(int timeoutMs, CancellationToken userToken)
        {
            _timeoutMs = timeoutMs;
            _userToken = userToken;
            _stopwatch = Stopwatch.StartNew();
        }

        // Public Methods
        /// <summary>
        /// Creates a budget with the specified total timeout in milliseconds.
        /// A value less than or equal to zero means no timeout (unlimited).
        /// </summary>
        /// <param name="timeoutMs">Total shared budget in milliseconds for open and first-frame wait.</param>
        /// <param name="cancellationToken">User cancellation token exposed as <see cref="Token"/>.</param>
        /// <returns>A new <see cref="InitTimeoutBudget"/> instance.</returns>
        public static InitTimeoutBudget FromMilliseconds(int timeoutMs, CancellationToken cancellationToken = default)
        {
            return new InitTimeoutBudget(timeoutMs, cancellationToken);
        }

        /// <summary>
        /// Runs <paramref name="action"/> without consuming the timeout budget.
        /// User cancellation is still honored via <paramref name="cancellationToken"/>.
        /// Nested calls are not supported.
        /// </summary>
        /// <remarks>
        /// Do not use <c>ConfigureAwait(false)</c> on the inner await. Callers that depend on
        /// <see cref="SynchronizationContext"/> marshaling must resume on the same context after
        /// <paramref name="action"/> completes (including after long-running host work such as OS permission prompts).
        /// Deadline checks remain <see cref="IsExpired"/> (the stopwatch is paused); <see cref="Token"/> is not
        /// canceled by elapsed time.
        /// </remarks>
        /// <param name="action">The asynchronous work to run outside the timeout budget.</param>
        /// <param name="cancellationToken">Cancellation token for the outside work (typically the user token).</param>
        /// <returns>A task that completes when <paramref name="action"/> completes.</returns>
        public async Task RunOutsideTimeoutAsync(Func<CancellationToken, Task> action, CancellationToken cancellationToken)
        {
            if (action == null)
            {
                throw new ArgumentNullException(nameof(action));
            }

            ThrowIfDisposed();
            BeginOutsideTimeout();
            try
            {
                await action(cancellationToken);
            }
            finally
            {
                EndOutsideTimeout();
            }
        }

        /// <summary>
        /// Runs <paramref name="action"/> without consuming the timeout budget and returns its result.
        /// User cancellation is still honored via <paramref name="cancellationToken"/>.
        /// Nested calls are not supported.
        /// </summary>
        /// <remarks>
        /// Do not use <c>ConfigureAwait(false)</c> on the inner await. Callers that depend on
        /// <see cref="SynchronizationContext"/> marshaling must resume on the same context after
        /// <paramref name="action"/> completes (including after long-running host work such as OS permission prompts).
        /// Deadline checks remain <see cref="IsExpired"/> (the stopwatch is paused); <see cref="Token"/> is not
        /// canceled by elapsed time.
        /// </remarks>
        /// <typeparam name="T">The result type of <paramref name="action"/>.</typeparam>
        /// <param name="action">The asynchronous work to run outside the timeout budget.</param>
        /// <param name="cancellationToken">Cancellation token for the outside work (typically the user token).</param>
        /// <returns>A task that produces the result of <paramref name="action"/>.</returns>
        public async Task<T> RunOutsideTimeoutAsync<T>(Func<CancellationToken, Task<T>> action, CancellationToken cancellationToken)
        {
            if (action == null)
            {
                throw new ArgumentNullException(nameof(action));
            }

            ThrowIfDisposed();
            BeginOutsideTimeout();
            try
            {
                return await action(cancellationToken);
            }
            finally
            {
                EndOutsideTimeout();
            }
        }

        /// <summary>
        /// Stops the budget stopwatch and marks this instance disposed.
        /// </summary>
        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _stopwatch.Stop();
        }

        // Private Methods
        private long GetEffectiveElapsedMs()
        {
            if (_isOutsideTimeout)
            {
                return _pausedElapsedMs;
            }

            return _pausedElapsedMs + _stopwatch.ElapsedMilliseconds;
        }

        private void BeginOutsideTimeout()
        {
            if (_isOutsideTimeout)
            {
                throw new InvalidOperationException("Nested RunOutsideTimeoutAsync calls are not supported.");
            }

            _pausedElapsedMs += _stopwatch.ElapsedMilliseconds;
            _stopwatch.Reset();
            _isOutsideTimeout = true;
        }

        private void EndOutsideTimeout()
        {
            if (_disposed || !_isOutsideTimeout)
            {
                return;
            }

            _isOutsideTimeout = false;
            _stopwatch.Restart();
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(InitTimeoutBudget));
            }
        }
    }
}
