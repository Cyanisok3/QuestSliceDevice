using System;

namespace OpenCVForUnity.UnityIntegration.Helper.Source2Mat
{
    /// <summary>
    /// Interface to provide conversion from video source to Mat.
    /// </summary>
    [Obsolete("Use IVideoFileMatSource or IVideoCaptureMatSource via the corresponding SourceToMat helper MatSource instead.", false)]
    public interface IVideoSource2MatHelper : ISource2MatHelper
    {
        // Public Properties
        /// <summary>
        /// Gets or sets the requested video file path.
        /// </summary>
        public string RequestedVideoFilePath { get; set; }

        /// <summary>
        /// Gets or sets whether to loop the video.
        /// </summary>
        public bool Loop { get; set; }

        // Public Methods
        /// <summary>
        /// Gets the current frame rate (FPS).
        /// </summary>
        /// <returns>The current FPS</returns>
        public float GetFPS();

        /// <summary>
        /// Gets the current frame position ratio.
        /// </summary>
        /// <returns>The frame position ratio (0.0 to 1.0)</returns>
        public float GetFramePosRatio();

        /// <summary>
        /// Sets the frame position ratio.
        /// </summary>
        /// <param name="ratio">The frame position ratio (0.0 to 1.0)</param>
        public void SetFramePosRatio(float ratio);

        /// <summary>
        /// Gets the current frame index.
        /// </summary>
        /// <returns>The frame index</returns>
        public int GetFrameIndex();

        /// <summary>
        /// Sets the frame index.
        /// </summary>
        /// <param name="index">The frame index</param>
        public void SetFrameIndex(int index);

        /// <summary>
        /// Gets the total frame count.
        /// </summary>
        /// <returns>The total frame count</returns>
        public int GetFrameCount();
    }
}
