using UnityEngine;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat
{
    /// <summary>
    /// Helper-facing controls for Unity texture-backed sources.
    /// Custom helpers that wrap a texture mat source should implement this so UI and tools
    /// can change the source through the helper public API (not by writing <c>MatSource</c> directly).
    /// </summary>
    public interface IUnityTextureToMatHelperControls
    {
        // Public Properties
        /// <summary>
        /// Gets or sets the source <see cref="Texture"/>.
        /// </summary>
        public Texture SourceTexture { get; set; }
    }
}
