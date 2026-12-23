using OpenCVForUnity.Extensions.SourceToMat;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat
{
    /// <summary>
    /// Helper-facing controls for video-file sources.
    /// Custom helpers that wrap a video-file mat source should implement this so UI and tools
    /// can change requests through the helper public API (not by writing <c>MatSource</c> directly).
    /// </summary>
    /// <remarks>
    /// Minimal control-panel API: <see cref="RequestedVideoFilePath"/>, <see cref="Loop"/>, and
    /// <see cref="FramePosRatio"/> only.
    /// Read-only playback state and diagnostics such as <c>FPS</c>, <c>FrameIndex</c>, and <c>FrameCount</c>
    /// are on concrete helpers or on <see cref="IVideoFileMatSource"/> via <c>MatSource</c>.
    /// </remarks>
    public interface IVideoFileToMatHelperControls
    {
        // Public Properties
        /// <summary>
        /// Gets or sets the requested video file path.
        /// </summary>
        public string RequestedVideoFilePath { get; set; }

        /// <summary>
        /// Gets or sets whether the video loops after reaching the end.
        /// </summary>
        public bool Loop { get; set; }

        /// <summary>
        /// Gets or sets the current frame position as a ratio from 0.0 to 1.0.
        /// </summary>
        public float FramePosRatio { get; set; }
    }
}
