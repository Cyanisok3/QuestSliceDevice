using System.Collections.Generic;
using OpenCVForUnity.Extensions.SourceToMat;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat
{
    /// <summary>
    /// Helper-facing controls for camera sources (device, resolution, and FPS requests).
    /// Custom helpers that wrap a camera mat source should implement this so UI and tools
    /// can change requests through the helper public API (not by writing <c>MatSource</c> directly).
    /// Facing selection is provided separately by <see cref="ICameraFacingToMatHelperControls"/>.
    /// </summary>
    /// <remarks>
    /// Request-oriented control-panel API.
    /// Effective device name and frame rate are not exposed here; read them from concrete helpers or from
    /// <see cref="ICameraMatSource"/> via <c>MatSource</c> (<see cref="ICameraMatSource.DeviceName"/>,
    /// <see cref="ICameraMatSource.FPS"/>).
    /// </remarks>
    public interface ICameraToMatHelperControls
    {
        // Public Properties
        /// <summary>
        /// Gets or sets the requested device name or index string.
        /// </summary>
        public string RequestedDeviceName { get; set; }

        /// <summary>
        /// Gets or sets the requested frame width in pixels.
        /// </summary>
        public int RequestedWidth { get; set; }

        /// <summary>
        /// Gets or sets the requested frame height in pixels.
        /// </summary>
        public int RequestedHeight { get; set; }

        /// <summary>
        /// Gets or sets the requested frame rate in frames per second.
        /// </summary>
        public float RequestedFPS { get; set; }

        /// <summary>
        /// Gets the list of connected camera devices. May be empty when enumeration is unsupported or unavailable.
        /// </summary>
        public IReadOnlyList<CameraDeviceInfo> SupportedDevices { get; }

        /// <summary>
        /// Gets supported resolutions for the currently resolved device.
        /// </summary>
        public IReadOnlyList<CameraResolution> SupportedResolutions { get; }

        // Public Methods
        /// <summary>
        /// Gets supported resolutions for the specified device name or index string.
        /// </summary>
        /// <param name="deviceNameOrIndex">A device name or index string.</param>
        /// <returns>
        /// Supported resolutions for the device, or an empty list when the device is unknown,
        /// unsupported, or the backend does not enumerate capture modes (platform-dependent).
        /// </returns>
        public IReadOnlyList<CameraResolution> GetSupportedResolutions(string deviceNameOrIndex);
    }
}
