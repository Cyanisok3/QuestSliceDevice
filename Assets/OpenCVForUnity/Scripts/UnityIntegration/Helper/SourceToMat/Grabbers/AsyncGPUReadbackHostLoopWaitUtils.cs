using System;
using System.Threading;
using System.Threading.Tasks;
using OpenCVForUnity.Extensions.SourceToMat;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat.Grabbers
{
    /// <summary>
    /// Shared host-loop yield helpers for <see cref="AsyncGPUReadbackOpenWait"/> and
    /// <see cref="AsyncGPUReadbackRenderTextureCreateWait"/>.
    /// </summary>
    internal static class AsyncGPUReadbackHostLoopWaitUtils
    {
        /// <summary>
        /// Yields one host-loop tick when the budget is active and the user token is not canceled.
        /// </summary>
        /// <returns>
        /// <see langword="false"/> when the budget expired, the user token was canceled, or yield was canceled;
        /// otherwise <see langword="true"/>.
        /// </returns>
        public static async Task<bool> TryYieldHostLoopTickAsync(
            SynchronizationContext hostLoopContext,
            InitTimeoutBudget budget,
            CancellationToken userToken)
        {
            if (budget.IsExpired)
            {
                return false;
            }

            if (userToken.IsCancellationRequested)
            {
                return false;
            }

            try
            {
                await SourceToMatHostWait.YieldHostLoopTickAsync(hostLoopContext, userToken);
            }
            catch (OperationCanceledException)
            {
                return false;
            }

            return !budget.IsExpired && !userToken.IsCancellationRequested;
        }
    }
}
