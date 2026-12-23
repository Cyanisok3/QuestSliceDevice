using System.Collections.Generic;
using OpenCVForUnity.Extensions.SourceToMat;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat
{
    /// <summary>
    /// Unity WebCam device enumeration capabilities for camera <see cref="IMatSource"/> implementations.
    /// </summary>
    /// <remarks>
    /// Facing selection is provided separately by <see cref="ICameraFacingControllable"/>.
    /// Pose matrices are provided separately by <see cref="IUnityCameraPoseProvider"/>.
    /// Engine-agnostic device listing remains available via <see cref="ICameraMatSource.SupportedDevices"/>.
    /// </remarks>
    public interface IUnityCameraMatSource : ICameraMatSource
    {
        // Public Properties
        /// <summary>
        /// Gets the list of connected Unity WebCam devices, including facing and kind.
        /// May be empty when enumeration is unsupported or unavailable.
        /// </summary>
        public IReadOnlyList<UnityCameraDeviceInfo> SupportedUnityDevices { get; }
    }
}
