namespace OpenCVForUnity.Extensions.SourceToMat
{
    /// <summary>
    /// Controls how often the output <see cref="IMatSource.FrameMat"/> is updated while playing,
    /// for sources that have no native frame rate (for example still images or arbitrary texture readback).
    /// </summary>
    /// <remarks>
    /// Do not add to <see cref="MatSourceBase"/> or to camera / video-file sources.
    /// Camera sources use <see cref="ICameraMatSource.RequestedFPS"/>; video sources use
    /// <see cref="IVideoFileMatSource.FPS"/>.
    /// Implement on derived mat sources such as <see cref="ImageFileMatSource"/> that throttle
    /// <see cref="IMatSourceTickable.Tick"/> via <see cref="FPSThrottle"/>.
    /// Integration-layer mat sources that read arbitrary textures without a native frame rate may also implement this interface.
    /// <para>FPS vocabulary:</para>
    /// <list type="table">
    /// <listheader><term>Term</term><description>Used by</description><description>Meaning</description></listheader>
    /// <item><term><see cref="RequestedMatUpdateFPS"/> / <see cref="MatUpdateFPS"/></term><description>Sources without a native frame rate (for example still images or texture readback)</description><description>Requested / effective tick thinning rate</description></item>
    /// <item><term><see cref="ICameraMatSource.RequestedFPS"/> / <see cref="ICameraMatSource.FPS"/></term><description>Camera sources</description><description>Requested / device frame rate</description></item>
    /// <item><term><see cref="IVideoFileMatSource.FPS"/></term><description>Video file sources</description><description>File playback frame rate</description></item>
    /// <item><term><see cref="FPSThrottle"/></term><description>Internal throttling utility</description><description>Wall-clock interval helper used by image sources and video grabbers</description></item>
    /// </list>
    /// </remarks>
    public interface IMatUpdateFPSControllable
    {
        // Public Properties
        /// <summary>
        /// Gets or sets the requested frame update rate in frames per second.
        /// Values of 0 or less mean update every tick.
        /// </summary>
        public float RequestedMatUpdateFPS { get; set; }

        /// <summary>
        /// Gets the effective frame update rate in frames per second.
        /// </summary>
        public float MatUpdateFPS { get; }
    }
}
