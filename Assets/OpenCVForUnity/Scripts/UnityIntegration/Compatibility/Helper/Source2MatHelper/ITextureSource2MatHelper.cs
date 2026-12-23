using System;
using UnityEngine;

namespace OpenCVForUnity.UnityIntegration.Helper.Source2Mat
{
    /// <summary>
    /// Interface to provide conversion from texture source to Mat.
    /// </summary>
    [Obsolete("Use IUnityTextureMatSource instead.", false)]
    public interface ITextureSource2MatHelper : ISource2MatHelper
    {
        // Public Properties
        /// <summary>
        /// Gets or sets the source texture.
        /// </summary>
        public Texture SourceTexture { get; set; }
    }
}
