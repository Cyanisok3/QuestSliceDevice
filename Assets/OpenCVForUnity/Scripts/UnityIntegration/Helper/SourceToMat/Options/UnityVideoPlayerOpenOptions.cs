using UnityEngine.Video;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat.Options
{
    /// <summary>
    /// One-shot open options for Unity <c>VideoPlayer</c>-backed video file sources.
    /// </summary>
    /// <remarks>
    /// <see cref="VideoFilePath"/> is relative to the <c>StreamingAssets</c> folder or an absolute path/URI
    /// when used from a Unity helper. Extensions-layer options do not document StreamingAssets resolution rules.
    /// </remarks>
    public sealed class UnityVideoPlayerOpenOptions
    {
        // Public Properties
        /// <summary>
        /// Gets or sets the video file path relative to StreamingAssets or as an absolute path/URI.
        /// </summary>
        public string VideoFilePath { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets whether playback loops after the last frame.
        /// </summary>
        public bool Loop { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="VideoPlayer"/> used to read frames.
        /// When <see langword="null"/>, the helper creates or reuses a player on the host <see cref="UnityEngine.GameObject"/>.
        /// </summary>
        public VideoPlayer VideoPlayer { get; set; }
    }
}
