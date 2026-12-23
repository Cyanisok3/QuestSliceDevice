using UnityEngine;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat
{
    /// <summary>
    /// Unity camera pose matrices for camera <see cref="OpenCVForUnity.Extensions.SourceToMat.IMatSource"/> implementations.
    /// </summary>
    /// <remarks>
    /// Facing selection is provided separately by
    /// <see cref="OpenCVForUnity.Extensions.SourceToMat.ICameraFacingControllable"/>.
    /// WebCam device enumeration is provided separately by <see cref="IUnityCameraMatSource"/>.
    /// </remarks>
    public interface IUnityCameraPoseProvider
    {
        // Public Properties
        /// <summary>
        /// Gets the camera-to-world matrix.
        /// </summary>
        public Matrix4x4 CameraToWorldMatrix { get; }

        /// <summary>
        /// Gets the projection matrix.
        /// </summary>
        public Matrix4x4 ProjectionMatrix { get; }
    }
}
