using System;
using System.Threading;
using System.Threading.Tasks;
using OpenCVForUnity.CoreModule;

namespace OpenCVForUnity.Extensions.SourceToMat.Grabbers
{
    /// <summary>
    /// Pull-based frame acquisition from a concrete media backend.
    /// </summary>
    /// <remarks>
    /// Also implements <see cref="IDisposable"/>. <see cref="IDisposable.Dispose"/> performs a synchronous
    /// best-effort close (typically the same internal close path used by <see cref="CloseAsync"/>) and must be
    /// idempotent. <see cref="MatSourceBase"/> may call <see cref="IDisposable.Dispose"/> after waiting for
    /// <see cref="CloseAsync"/> during mat-source disposal.
    /// </remarks>
    public interface IFrameGrabber : IDisposable
    {
        // Public Methods
        /// <summary>
        /// Opens the underlying capture source asynchronously.
        /// </summary>
        /// <param name="budget">
        /// Shared initialization timeout budget for this open and the subsequent first-frame wait.
        /// Implementations may pause the budget with <see cref="InitTimeoutBudget.RunOutsideTimeoutAsync"/>
        /// for work that must not consume <c>InitTimeoutMs</c> (for example camera permission dialogs).
        /// Timed open work should honor <see cref="InitTimeoutBudget.IsExpired"/> as the deadline.
        /// <see cref="InitTimeoutBudget.Token"/> is cooperative user cancellation only (the same signal as
        /// <paramref name="cancellationToken"/> when the budget was created with that token).
        /// </param>
        /// <param name="cancellationToken">A token used to cancel the operation (user cancellation; typically passed to budget-outside work).</param>
        /// <returns>A task that completes when the open operation finishes.</returns>
        public Task OpenAsync(InitTimeoutBudget budget, CancellationToken cancellationToken = default);

        /// <summary>
        /// Closes the underlying capture source asynchronously.
        /// </summary>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>A task that completes when the close operation finishes.</returns>
        public Task CloseAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Attempts to grab a newly available frame into a working buffer owned by the grabber.
        /// </summary>
        /// <param name="frame">
        /// When this method returns <see langword="true"/>, the grabbed frame buffer owned by the grabber.
        /// Callers such as <c>MatSourceBase</c> treat this <see cref="Mat"/> as read-only and must not modify it in place.
        /// When this method returns <see langword="false"/>, <paramref name="frame"/> is undefined.
        /// </param>
        /// <returns>
        /// <see langword="true"/> when a new frame was grabbed and is ready for the pipeline;
        /// <see langword="false"/> when no new frame is available for this call (normal for video / camera sources between frame updates).
        /// Returning <see langword="false"/> is not an error by itself.
        /// </returns>
        public bool TryGrab(out Mat frame);
    }
}
