namespace OpenCVForUnity.Extensions.SourceToMat.Grabbers
{
    /// <summary>
    /// Optional capability for <see cref="IFrameGrabber"/> implementations that expose open state.
    /// </summary>
    public interface IFrameGrabberOpenState
    {
        /// <summary>
        /// Gets whether <see cref="IFrameGrabber.OpenAsync"/> completed successfully and the source is ready for <see cref="IFrameGrabber.TryGrab"/>.
        /// </summary>
        public bool IsOpen { get; }
    }
}
