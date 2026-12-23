using OpenCVForUnity.Extensions.SourceToMat;
using UnityEngine;
using UnityEngine.Video;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat
{
    /// <summary>
    /// Unity <c>VideoPlayer</c>-backed video-file <see cref="IMatSource"/> capabilities.
    /// </summary>
    /// <remarks>
    /// When <see cref="SourceVideoPlayer"/> is <see langword="null"/>, the helper or grabber host creates or reuses
    /// a <see cref="VideoPlayer"/> on the host <see cref="GameObject"/>. When a <see cref="VideoPlayer"/> is assigned,
    /// the grabber configures it but never destroys it.
    /// </remarks>
    public interface IUnityVideoFileMatSource : IVideoFileMatSource
    {
        // Public Properties
        /// <summary>
        /// Gets or sets the <see cref="VideoPlayer"/> used to read frames.
        /// When <see langword="null"/>, the grabber creates or reuses a player on the host <see cref="GameObject"/>.
        /// </summary>
        public VideoPlayer SourceVideoPlayer { get; set; }
    }
}
