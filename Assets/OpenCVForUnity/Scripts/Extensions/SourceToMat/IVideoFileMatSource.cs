namespace OpenCVForUnity.Extensions.SourceToMat
{
    /// <summary>
    /// Video-file playback capabilities shared by file-based video sources.
    /// </summary>
    public interface IVideoFileMatSource : IMatSource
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
        /// Gets the current playback frame rate in frames per second.
        /// </summary>
        public float FPS { get; }

        /// <summary>
        /// Gets or sets the current frame position as a ratio from 0.0 to 1.0.
        /// </summary>
        public float FramePosRatio { get; set; }

        /// <summary>
        /// Gets or sets the current frame index.
        /// </summary>
        public int FrameIndex { get; set; }

        /// <summary>
        /// Gets the total frame count of the video.
        /// </summary>
        public int FrameCount { get; }
    }
}
