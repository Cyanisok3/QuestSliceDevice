using OpenCVForUnity.CoreModule;

namespace OpenCVForUnity.Extensions.SourceToMat.Grabbers
{
    /// <summary>
    /// Optional capability for <see cref="IFrameGrabber"/> implementations that can expose the current
    /// held frame for output layout changes without advancing playback.
    /// </summary>
    public interface IFrameGrabberLayoutFrame
    {
        /// <summary>
        /// Attempts to get the grabber-owned frame buffer used for layout re-establishment
        /// while playing or paused, without advancing playback.
        /// </summary>
        /// <param name="frame">
        /// When this method returns <see langword="true"/>, the held frame buffer owned by the grabber.
        /// Callers must treat this <see cref="Mat"/> as read-only and must not modify it in place.
        /// When this method returns <see langword="false"/>, <paramref name="frame"/> is undefined.
        /// </param>
        /// <returns>
        /// <see langword="true"/> when a held frame is available;
        /// otherwise <see langword="false"/>.
        /// </returns>
        public bool TryGetLayoutFrame(out Mat frame);
    }
}
