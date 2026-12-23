using System.Collections.Generic;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat
{
    /// <summary>
    /// Helper-facing Unity WebCam device enumeration.
    /// Optional supplement to <see cref="ICameraToMatHelperControls"/> when Unity device metadata is available.
    /// </summary>
    public interface IUnityCameraToMatHelperControls
    {
        // Public Properties
        /// <summary>
        /// Gets the list of connected Unity WebCam devices, including facing and kind.
        /// May be empty when enumeration is unsupported or unavailable.
        /// </summary>
        public IReadOnlyList<UnityCameraDeviceInfo> SupportedUnityDevices { get; }
    }
}
