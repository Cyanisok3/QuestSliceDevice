using System;
using System.Threading;
using System.Threading.Tasks;
using OpenCVForUnity.Extensions.SourceToMat;
using UnityEngine;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat.Grabbers
{
    /// <summary>
    /// Waits until a <see cref="RenderTexture"/> is created on the GPU before async-readback capability is evaluated.
    /// </summary>
    /// <remarks>
    /// <para>
    /// An uncreated <see cref="RenderTexture"/> can report an unsupported graphics format and cause an immediate
    /// sync fallback even though async readback would work after <see cref="RenderTexture.Create"/>.
    /// This wait uses <see cref="SourceToMatHostWait.WaitUntilOnHostLoopAsync"/> on
    /// <see cref="RenderTexture.IsCreated"/> after one host-loop tick until creation completes,
    /// <paramref name="budget"/> is exhausted, or the user cancellation token is canceled.
    /// Loop exit uses <see cref="InitTimeoutBudget.IsExpired"/> (stopwatch-based) so timeouts are honored on
    /// runtimes where <c>CancellationTokenSource.CancelAfter</c> does not fire reliably (for example WebGL).
    /// Do not treat <see cref="InitTimeoutBudget.Token"/> as a timeout signal.
    /// </para>
    /// <para>
    /// Call from inside <see cref="SourceToMatSynchronizationContextScope"/> during
    /// <see cref="AsyncGPUReadbackFrameGrabber.OpenAsync"/>.
    /// </para>
    /// </remarks>
    internal sealed class AsyncGPUReadbackRenderTextureCreateWait
    {
        private readonly SynchronizationContext _hostLoopContext;

        /// <summary>
        /// Initializes a new instance of the <see cref="AsyncGPUReadbackRenderTextureCreateWait"/> class.
        /// </summary>
        /// <param name="hostLoopContext">
        /// Captured <see cref="SynchronizationContext"/> for host-loop yields; may be <see langword="null"/>.
        /// </param>
        public AsyncGPUReadbackRenderTextureCreateWait(SynchronizationContext hostLoopContext)
        {
            _hostLoopContext = hostLoopContext;
        }

        /// <summary>
        /// Waits until <paramref name="renderTexture"/> is created on the GPU.
        /// </summary>
        /// <param name="renderTexture">Texture to poll; must not be <see langword="null"/>.</param>
        /// <param name="budget">Shared initialization timeout budget for <see cref="AsyncGPUReadbackFrameGrabber.OpenAsync"/>.</param>
        /// <returns>
        /// <see langword="true"/> when <see cref="RenderTexture.IsCreated"/> is <see langword="true"/>;
        /// otherwise <see langword="false"/> when <paramref name="renderTexture"/> is <see langword="null"/> or the
        /// wait is canceled before creation completes.
        /// </returns>
        public async Task<bool> WaitUntilCreatedAsync(
            RenderTexture renderTexture,
            InitTimeoutBudget budget)
        {
            if (renderTexture == null)
            {
                return false;
            }

            if (budget == null)
            {
                throw new ArgumentNullException(nameof(budget));
            }

            if (renderTexture.IsCreated())
            {
                return true;
            }

            if (budget.IsExpired)
            {
                return false;
            }

            CancellationToken userToken = budget.Token;
            if (userToken.IsCancellationRequested)
            {
                return false;
            }

            if (!await AsyncGPUReadbackHostLoopWaitUtils.TryYieldHostLoopTickAsync(
                    _hostLoopContext,
                    budget,
                    userToken))
            {
                return false;
            }

            return await SourceToMatHostWait.WaitUntilOnHostLoopAsync(
                () => renderTexture.IsCreated(),
                budget,
                userToken,
                _hostLoopContext);
        }
    }
}
