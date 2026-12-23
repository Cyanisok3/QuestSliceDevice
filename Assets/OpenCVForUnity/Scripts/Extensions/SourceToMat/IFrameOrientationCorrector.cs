using OpenCVForUnity.CoreModule;
using OpenCVForUnity.Extensions.SourceToMat.Grabbers;

namespace OpenCVForUnity.Extensions.SourceToMat
{
    /// <summary>
    /// Applies source-specific orientation correction after <see cref="IFrameGrabber.TryGrab"/>.
    /// </summary>
    public interface IFrameOrientationCorrector
    {
        // Public Methods
        /// <summary>
        /// Returns whether a secondary buffer sized for 90-degree rotation is required.
        /// </summary>
        /// <param name="grabber">The active frame grabber supplying orientation metadata.</param>
        /// <returns><see langword="true"/> when a rotated buffer is required; otherwise <see langword="false"/>.</returns>
        public bool NeedsRotatedBuffer(IFrameGrabber grabber);

        /// <summary>
        /// Applies orientation correction to the working frame.
        /// </summary>
        /// <param name="workingMat">
        /// The frame to correct. May be modified in place when <paramref name="rotatedBuffer"/> is not used.
        /// Do not pass a grabber-owned buffer that must remain raw for a later layout re-establishment.
        /// </param>
        /// <param name="rotatedBuffer">A reusable buffer for 90-degree rotation, or <see langword="null"/> when not required.</param>
        /// <param name="grabber">The active frame grabber supplying orientation metadata.</param>
        /// <returns>The <see cref="Mat"/> to pass to the color-conversion pipeline.</returns>
        public Mat Apply(Mat workingMat, Mat rotatedBuffer, IFrameGrabber grabber);

        /// <summary>
        /// Notifies the corrector that the host display orientation changed.
        /// </summary>
        /// <param name="orientation">The host display-orientation enumeration raw value.</param>
        public void NotifyDisplayOrientationChanged(int orientation);
    }
}
