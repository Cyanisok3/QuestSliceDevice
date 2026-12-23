using System;

namespace OpenCVForUnity.UnityIntegration.Helper.Source2Mat
{
    /// <summary>
    /// Interface to provide conversion from image source to Mat.
    /// </summary>
    [Obsolete("Use IImageFileMatSource via ImageFileToMatHelper (MatSource) instead.", false)]
    public interface IImageSource2MatHelper : ISource2MatHelper
    {
        // Public Properties
        /// <summary>
        /// Gets or sets the requested image file path.
        /// </summary>
        public string RequestedImageFilePath { get; set; }

        /// <summary>
        /// Gets or sets whether to repeat the image.
        /// </summary>
        public bool Repeat { get; set; }
    }
}
