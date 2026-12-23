using System;
using System.Threading;
using System.Threading.Tasks;
using OpenCVForUnity.Extensions.SourceToMat;
using UnityEngine;
using UnityEngine.Rendering;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat.Grabbers
{
    /// <summary>
    /// Waits until a probe <see cref="AsyncGPUReadback"/> on the assigned <see cref="Texture"/> succeeds.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Intermediate <see cref="AsyncGPUReadbackRequest.hasError"/> means the source texture is not ready for
    /// readback yet, not a terminal failure. The wait retries until the request completes without error,
    /// <see cref="InitTimeoutBudget.IsExpired"/> is <see langword="true"/>, or the user cancellation token is
    /// canceled. Timeout uses <see cref="InitTimeoutBudget.IsExpired"/> (stopwatch). Do not treat
    /// <see cref="InitTimeoutBudget.Token"/> as a timeout signal; on some runtimes (for example WebGL)
    /// <c>CancellationTokenSource.CancelAfter</c> does not fire.
    /// </para>
    /// <para>
    /// Host-loop waits go through <see cref="SourceToMatHostWait"/>. Probe callbacks use a
    /// <see cref="TaskCompletionSource{TResult}"/>; the outer wait is
    /// <see cref="SourceToMatHostWait.WaitUntilOnHostLoopAsync"/> on <c>Task.IsCompleted</c>. When the budget
    /// expires, the source is canceled with <c>TrySetCanceled</c>.
    /// </para>
    /// <para>
    /// Requires <see cref="RenderTexture.IsCreated"/> to already be <see langword="true"/> (see
    /// <see cref="AsyncGPUReadbackRenderTextureCreateWait"/> when it is not). Ready means the probe
    /// completed without <see cref="AsyncGPUReadbackRequest.hasError"/>, not that a camera finished
    /// rendering meaningful pixels.
    /// </para>
    /// <para>
    /// Call from inside <see cref="SourceToMatSynchronizationContextScope"/> during
    /// <see cref="AsyncGPUReadbackFrameGrabber.OpenAsync"/>.
    /// </para>
    /// </remarks>
    internal sealed class AsyncGPUReadbackOpenWait
    {
        private readonly SynchronizationContext _hostLoopContext;

        /// <summary>
        /// Initializes a new instance of the <see cref="AsyncGPUReadbackOpenWait"/> class.
        /// </summary>
        /// <param name="hostLoopContext">
        /// Captured <see cref="SynchronizationContext"/> for host-loop yields; may be <see langword="null"/>.
        /// </param>
        public AsyncGPUReadbackOpenWait(SynchronizationContext hostLoopContext)
        {
            _hostLoopContext = hostLoopContext;
        }

        /// <summary>
        /// Waits until a probe <see cref="AsyncGPUReadback"/> on <paramref name="sourceTexture"/> succeeds.
        /// </summary>
        /// <param name="sourceTexture">Texture to probe; must not be <see langword="null"/>.</param>
        /// <param name="budget">Shared initialization timeout budget for <see cref="AsyncGPUReadbackFrameGrabber.OpenAsync"/>.</param>
        /// <returns>
        /// The successful readback request, or <see langword="null"/> when <paramref name="sourceTexture"/> is
        /// <see langword="null"/> or the wait times out or is canceled without completing a successful probe.
        /// </returns>
        public async Task<AsyncGPUReadbackRequest?> WaitUntilFirstReadbackSucceedsAsync(
            Texture sourceTexture,
            InitTimeoutBudget budget)
        {
            if (sourceTexture == null)
            {
                return null;
            }

            if (budget == null)
            {
                throw new ArgumentNullException(nameof(budget));
            }

            if (budget.IsExpired)
            {
                return null;
            }

            CancellationToken userToken = budget.Token;
            if (userToken.IsCancellationRequested)
            {
                return null;
            }

            if (!await AsyncGPUReadbackHostLoopWaitUtils.TryYieldHostLoopTickAsync(
                    _hostLoopContext,
                    budget,
                    userToken))
            {
                return null;
            }

            while (!budget.IsExpired)
            {
                userToken.ThrowIfCancellationRequested();

                AsyncGPUReadbackRequest? request;
                try
                {
                    request = await WaitForProbeReadbackAsync(sourceTexture, budget, userToken);
                }
                catch (OperationCanceledException)
                {
                    return null;
                }

                if (!request.HasValue)
                {
                    return null;
                }

                if (!request.Value.hasError && request.Value.done)
                {
                    return request;
                }

                if (!await AsyncGPUReadbackHostLoopWaitUtils.TryYieldHostLoopTickAsync(
                        _hostLoopContext,
                        budget,
                        userToken))
                {
                    return null;
                }
            }

            return null;
        }

        // Private Methods
        private async Task<AsyncGPUReadbackRequest?> WaitForProbeReadbackAsync(
            Texture sourceTexture,
            InitTimeoutBudget budget,
            CancellationToken userToken)
        {
            if (budget.IsExpired)
            {
                return null;
            }

            var wait = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            AsyncGPUReadbackRequest request = default;

            AsyncGPUReadback.Request(sourceTexture, 0, TextureFormat.RGBA32, completedRequest =>
            {
                request = completedRequest;
                wait.TrySetResult(true);
            });

            using (userToken.Register(() => wait.TrySetCanceled(userToken)))
            {
                bool completed = await SourceToMatHostWait.WaitUntilOnHostLoopAsync(
                    () => wait.Task.IsCompleted,
                    budget,
                    userToken,
                    _hostLoopContext);

                if (!completed)
                {
                    wait.TrySetCanceled();
                    return null;
                }
            }

            if (wait.Task.IsCanceled || wait.Task.IsFaulted)
            {
                return null;
            }

            return request;
        }
    }
}
