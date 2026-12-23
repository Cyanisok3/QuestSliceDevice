using System;

namespace OpenCVForUnity.UnityIntegration.Helper.Source2Mat
{
    /// <summary>
    /// Interface to define rotation and flip operations for image processing.
    /// </summary>
    [Obsolete("Use IMatTransformable instead.", false)]
    public interface IMatTransformationProvider
    {
        // Public Properties
        /// <summary>
        /// Gets or sets whether to rotate the image 90 degrees clockwise.
        /// </summary>
        public bool Rotate90Degree { get; set; }

        /// <summary>
        /// Gets or sets whether to flip the image vertically.
        /// </summary>
        public bool FlipVertical { get; set; }

        /// <summary>
        /// Gets or sets whether to flip the image horizontally.
        /// </summary>
        public bool FlipHorizontal { get; set; }
    }
}
