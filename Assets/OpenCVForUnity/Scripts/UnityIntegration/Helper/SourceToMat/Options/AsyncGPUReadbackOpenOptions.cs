using UnityEngine;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat.Options
{
    /// <summary>
    /// One-shot open options for <c>AsyncGPUReadback</c>-backed texture sources.
    /// </summary>
    public sealed class AsyncGPUReadbackOpenOptions
    {
        // Public Properties
        /// <summary>
        /// Gets or sets the source texture to read back into OpenCV <c>Mat</c> buffers.
        /// </summary>
        public Texture SourceTexture { get; set; }

        /// <summary>
        /// Gets or sets the requested Mat update frame rate while playing.
        /// Values of 0 or less mean update every tick.
        /// </summary>
        public float MatUpdateFPS { get; set; } = 30f;
    }
}
