using System;
using System.Threading;
using System.Threading.Tasks;
using OpenCVForUnity.Extensions.SourceToMat;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Video;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat.Grabbers
{
    /// <summary>
    /// Event-based waits used during <see cref="UnityVideoPlayerFrameGrabber.OpenAsync"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// After <c>ConfigureAwait(false)</c>, <see cref="Task.Yield"/> polling does not advance the Unity player
    /// loop. Waits here use <see cref="VideoPlayer"/> events and GPU readback callbacks with
    /// <see cref="TaskCompletionSource{TResult}"/> so <c>OpenAsync</c> suspends until Unity signals progress.
    /// </para>
    /// <para>
    /// For polling-based Open waits (for example <see cref="WebCamTexture.didUpdateThisFrame"/>), use
    /// <see cref="SourceToMatHostWait.WaitUntilOnHostLoopAsync"/> instead.
    /// </para>
    /// <para>
    /// After <see cref="VideoPlayer.Pause"/> and seek, use <see cref="WaitForPostPauseSettleAsync"/> for
    /// post-pause player-loop tick counts only (three on WebGL runtime, one otherwise).
    /// </para>
    /// <para>
    /// Event waits register only the user cancellation token. The outer wait uses
    /// <see cref="SourceToMatHostWait.WaitUntilOnHostLoopAsync"/> so the deadline is
    /// <see cref="InitTimeoutBudget.IsExpired"/>, not <see cref="InitTimeoutBudget.Token"/>.
    /// </para>
    /// </remarks>
    internal sealed class UnityVideoPlayerOpenWait
    {
        private const int WEBGL_POST_PAUSE_TICK_COUNT = 3;
        private const int DEFAULT_POST_PAUSE_TICK_COUNT = 1;

        private TaskCompletionSource<bool> _activeWait;
        private readonly Func<bool> _isAborted;
        private readonly SynchronizationContext _hostLoopContext;
        private readonly InitTimeoutBudget _budget;

        /// <summary>
        /// Initializes a new instance of the <see cref="UnityVideoPlayerOpenWait"/> class.
        /// </summary>
        /// <param name="isAborted">Returns whether Open was aborted (for example by <see cref="VideoPlayer.errorReceived"/>).</param>
        /// <param name="hostLoopContext">
        /// Captured <see cref="SynchronizationContext"/> for <see cref="WaitForPlayerLoopTickAsync"/>; may be
        /// <see langword="null"/>.
        /// </param>
        /// <param name="budget">Shared initialization timeout budget for <see cref="UnityVideoPlayerFrameGrabber.OpenAsync"/>.</param>
        public UnityVideoPlayerOpenWait(
            Func<bool> isAborted,
            SynchronizationContext hostLoopContext,
            InitTimeoutBudget budget)
        {
            _isAborted = isAborted ?? throw new ArgumentNullException(nameof(isAborted));
            _hostLoopContext = hostLoopContext;
            _budget = budget ?? throw new ArgumentNullException(nameof(budget));
        }

        /// <summary>
        /// Unblocks any in-flight wait with failure when Open is aborted by a video error.
        /// </summary>
        public void NotifyAborted()
        {
            _activeWait?.TrySetResult(false);
        }

        /// <summary>
        /// Waits until <paramref name="player"/> reports <see cref="VideoPlayer.isPrepared"/>.
        /// </summary>
        public Task<bool> WaitForPrepareAsync(VideoPlayer player, CancellationToken cancellationToken)
        {
            if (player == null || _isAborted())
            {
                return Task.FromResult(false);
            }

            if (player.isPrepared)
            {
                return Task.FromResult(true);
            }

            return WaitForPrepareCoreAsync(player, cancellationToken);
        }

        /// <summary>
        /// Waits until <paramref name="player"/> delivers a frame index of zero or greater.
        /// </summary>
        public Task<bool> WaitForFrameIndexAsync(VideoPlayer player, CancellationToken cancellationToken)
        {
            return WaitForFrameReadyConditionAsync(
                player,
                () => player != null && player.frame >= 0,
                cancellationToken);
        }

        /// <summary>
        /// Yields one player-loop tick via <see cref="SourceToMatHostWait.YieldHostLoopTickAsync"/>.
        /// </summary>
        /// <remarks>
        /// Use after pause/seek when <see cref="VideoPlayer.frameReady"/> is unreliable, and optionally once at
        /// the start of <c>OpenAsync</c> so work continues after <c>ConfigureAwait(false)</c>.
        /// </remarks>
        public async Task<bool> WaitForPlayerLoopTickAsync(CancellationToken cancellationToken)
        {
            if (_isAborted())
            {
                return false;
            }

            cancellationToken.ThrowIfCancellationRequested();
            if (_budget.IsExpired)
            {
                throw new OperationCanceledException();
            }

            await SourceToMatHostWait.YieldHostLoopTickAsync(_hostLoopContext, cancellationToken);

            return !_isAborted();
        }

        /// <summary>
        /// Waits after pause/seek using platform-specific post-pause player-loop tick counts.
        /// </summary>
        /// <remarks>
        /// <paramref name="seekAction"/> runs before post-pause ticks. Tick count is three on WebGL runtime
        /// (<c>UNITY_WEBGL &amp;&amp; !UNITY_EDITOR</c>), one otherwise.
        /// </remarks>
        /// <param name="player">Prepared player being opened.</param>
        /// <param name="seekAction">Seek action (for example <c>frame = 0</c>).</param>
        /// <param name="cancellationToken">Token used to cancel the wait.</param>
        public async Task<bool> WaitForPostPauseSettleAsync(
            VideoPlayer player,
            Action seekAction,
            CancellationToken cancellationToken)
        {
            if (player == null || _isAborted())
            {
                return false;
            }

            seekAction?.Invoke();
            if (!await WaitForPlayerLoopTicksAsync(GetPostPauseTickCount(), cancellationToken))
            {
                return false;
            }

            return !_isAborted();
        }

        private static int GetPostPauseTickCount()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            return WEBGL_POST_PAUSE_TICK_COUNT;
#else
            return DEFAULT_POST_PAUSE_TICK_COUNT;
#endif
        }

        private async Task<bool> WaitForPlayerLoopTicksAsync(int tickCount, CancellationToken cancellationToken)
        {
            for (int i = 0; i < tickCount; i++)
            {
                if (!await WaitForPlayerLoopTickAsync(cancellationToken))
                {
                    return false;
                }
            }

            return !_isAborted();
        }

        /// <summary>
        /// Issues an async GPU readback for <paramref name="renderTexture"/> and waits for completion.
        /// </summary>
        /// <returns>The completed request, or <see langword="null"/> when the wait fails or is aborted.</returns>
        public async Task<AsyncGPUReadbackRequest?> WaitForRenderTextureReadbackAsync(
            RenderTexture renderTexture,
            CancellationToken cancellationToken)
        {
            if (renderTexture == null || _isAborted())
            {
                return null;
            }

            TaskCompletionSource<bool> wait = BeginWait();
            AsyncGPUReadbackRequest request = default;

            AsyncGPUReadback.Request(renderTexture, 0, TextureFormat.RGBA32, completedRequest =>
            {
                request = completedRequest;
                wait.TrySetResult(true);
            });

            try
            {
                if (!await AwaitWaitAsync(wait, cancellationToken))
                {
                    return null;
                }
            }
            finally
            {
                EndWait(wait);
            }

            return request;
        }

        // Private Methods
        private async Task<bool> WaitForPrepareCoreAsync(VideoPlayer player, CancellationToken cancellationToken)
        {
            TaskCompletionSource<bool> wait = BeginWait();

            VideoPlayer.EventHandler onPrepared = null;
            onPrepared = _ =>
            {
                player.prepareCompleted -= onPrepared;
                wait.TrySetResult(true);
            };
            player.prepareCompleted += onPrepared;

            if (player.isPrepared)
            {
                player.prepareCompleted -= onPrepared;
                EndWait(wait);
                return true;
            }

            try
            {
                if (!await AwaitWaitAsync(wait, cancellationToken))
                {
                    return false;
                }
            }
            finally
            {
                player.prepareCompleted -= onPrepared;
                EndWait(wait);
            }

            return player != null && player.isPrepared && !_isAborted();
        }

        private Task<bool> WaitForFrameReadyConditionAsync(
            VideoPlayer player,
            Func<bool> isSatisfied,
            CancellationToken cancellationToken)
        {
            if (isSatisfied == null)
            {
                throw new ArgumentNullException(nameof(isSatisfied));
            }

            if (_isAborted())
            {
                return Task.FromResult(false);
            }

            if (isSatisfied())
            {
                return Task.FromResult(true);
            }

            if (player == null)
            {
                return Task.FromResult(false);
            }

            return WaitForFrameReadyConditionCoreAsync(player, isSatisfied, cancellationToken);
        }

        private async Task<bool> WaitForFrameReadyConditionCoreAsync(
            VideoPlayer player,
            Func<bool> isSatisfied,
            CancellationToken cancellationToken)
        {
            TaskCompletionSource<bool> wait = BeginWait();

            VideoPlayer.FrameReadyEventHandler onFrameReady = null;
            onFrameReady = (_, __) =>
            {
                if (!isSatisfied())
                {
                    return;
                }

                player.frameReady -= onFrameReady;
                wait.TrySetResult(true);
            };
            player.frameReady += onFrameReady;

            if (isSatisfied())
            {
                player.frameReady -= onFrameReady;
                EndWait(wait);
                return !_isAborted();
            }

            try
            {
                if (!await AwaitWaitAsync(wait, cancellationToken))
                {
                    return false;
                }
            }
            finally
            {
                player.frameReady -= onFrameReady;
                EndWait(wait);
            }

            return isSatisfied() && !_isAborted();
        }

        private TaskCompletionSource<bool> BeginWait()
        {
            var wait = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            _activeWait = wait;
            return wait;
        }

        private void EndWait(TaskCompletionSource<bool> wait)
        {
            if (ReferenceEquals(_activeWait, wait))
            {
                _activeWait = null;
            }
        }

        private async Task<bool> AwaitWaitAsync(
            TaskCompletionSource<bool> wait,
            CancellationToken cancellationToken)
        {
            if (_isAborted())
            {
                return false;
            }

            if (_budget.IsExpired)
            {
                throw new OperationCanceledException();
            }

            try
            {
                using (cancellationToken.Register(() => wait.TrySetCanceled(cancellationToken)))
                {
                    bool completed = await SourceToMatHostWait.WaitUntilOnHostLoopAsync(
                        () => wait.Task.IsCompleted,
                        _budget,
                        cancellationToken,
                        _hostLoopContext);

                    if (!completed)
                    {
                        wait.TrySetCanceled();
                        throw new OperationCanceledException();
                    }

                    if (!await wait.Task)
                    {
                        return false;
                    }
                }
            }
            catch (OperationCanceledException)
            {
                if (_isAborted())
                {
                    return false;
                }

                throw;
            }

            return !_isAborted();
        }
    }
}
