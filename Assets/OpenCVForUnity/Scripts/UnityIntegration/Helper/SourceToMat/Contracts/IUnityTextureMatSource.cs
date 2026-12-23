using OpenCVForUnity.Extensions.SourceToMat;
using UnityEngine;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat
{
    /// <summary>
    /// Texture-backed <see cref="IMatSource"/> capabilities for Unity integration helpers.
    /// </summary>
    public interface IUnityTextureMatSource : IMatSource, IMatUpdateFPSControllable
    {
        // Public Properties
        /// <summary>
        /// Gets or sets the source texture read by the wrapped grabber.
        /// </summary>
        public Texture SourceTexture { get; set; }
    }
}
