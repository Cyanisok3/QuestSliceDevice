using System.Collections.Generic;

namespace OpenCVForUnity.Extensions.SourceToMat
{
    /// <summary>
    /// Camera-specific capabilities for <see cref="IMatSource"/>.
    /// </summary>
    public interface ICameraMatSource : IMatSource
    {
        // Public Properties
        /// <summary>
        /// Gets the effective device name after initialization.
        /// </summary>
        public string DeviceName { get; }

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
        /// Gets the effective frame rate in frames per second.
        /// </summary>
        public float FPS { get; }

        /// <summary>
        /// Gets the list of connected camera devices. May be empty when enumeration is unsupported or unavailable.
        /// </summary>
        public IReadOnlyList<CameraDeviceInfo> SupportedDevices { get; }

        /// <summary>
        /// Gets supported resolutions for the currently resolved device.
        /// </summary>
        /// <remarks>
        /// Resolution for the device implied by <see cref="RequestedDeviceName"/> when set;
        /// otherwise the platform default first candidate.
        /// May be empty when the backend does not enumerate capture modes (platform-dependent).
        /// Order is platform-defined. For UI lists, use <see cref="CameraResolutionUtils.NormalizeDistinctSorted"/>.
        /// </remarks>
        public IReadOnlyList<CameraResolution> SupportedResolutions { get; }

        // Public Methods
        /// <summary>
        /// Gets supported resolutions for the specified device name or index string.
        /// </summary>
        /// <param name="deviceNameOrIndex">A device name or index string.</param>
        /// <returns>
        /// Supported resolutions for the device, or an empty list when the device is unknown,
        /// unsupported, or the backend does not enumerate capture modes (platform-dependent).
        /// Order is platform-defined. For UI lists, use <see cref="CameraResolutionUtils.NormalizeDistinctSorted"/>.
        /// </returns>
        public IReadOnlyList<CameraResolution> GetSupportedResolutions(string deviceNameOrIndex);
    }
}
