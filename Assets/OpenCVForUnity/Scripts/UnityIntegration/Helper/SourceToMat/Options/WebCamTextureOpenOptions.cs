using System;
using OpenCVForUnity.Extensions.SourceToMat;
using OpenCVForUnity.Extensions.SourceToMat.Options;
using UnityEngine;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat.Options
{
    /// <summary>
    /// One-shot open options for Unity <c>WebCamTexture</c>-backed camera sources.
    /// </summary>
    /// <remarks>
    /// Facing and <see cref="Kind"/> belong on <see cref="WebCamTextureOpenOptions"/> and the WebCam grabber
    /// open settings, not on <see cref="CameraOpenOptions"/> or capability interfaces as <c>RequestedKind</c>.
    /// </remarks>
    public sealed class WebCamTextureOpenOptions
    {
        // Public Properties
        /// <summary>
        /// Gets or sets the requested device name or index string.
        /// </summary>
        public string DeviceName { get; set; }

        /// <summary>
        /// Gets or sets the requested frame width in pixels.
        /// </summary>
        public int Width { get; set; } = 640;

        /// <summary>
        /// Gets or sets the requested frame height in pixels.
        /// </summary>
        public int Height { get; set; } = 480;

        /// <summary>
        /// Gets or sets the requested frame rate in frames per second.
        /// Values less than 0 omit the FPS argument when creating <c>WebCamTexture</c>.
        /// </summary>
        public float FPS { get; set; } = 30f;

        /// <summary>
        /// Gets or sets whether the front-facing camera is preferred when resolving a device.
        /// </summary>
        public bool IsFrontFacing { get; set; }

        /// <summary>
        /// Gets or sets the preferred Unity WebCam device kind used when resolving a device by facing.
        /// </summary>
        public WebCamKind Kind { get; set; } = WebCamKind.WideAngle;
    }

    /// <summary>
    /// Projects <see cref="WebCamTextureOpenOptions"/> onto camera / facing targets and grabber open settings.
    /// </summary>
    public static class WebCamTextureOpenOptionsProjection
    {
        // Public Methods
        /// <summary>
        /// Copies common camera fields onto <see cref="ICameraMatSource"/> and facing onto
        /// <see cref="ICameraFacingControllable"/>.
        /// </summary>
        /// <param name="options">The WebCam open options to apply.</param>
        /// <param name="cameraTarget">The camera source that receives device name, size, and FPS.</param>
        /// <param name="facingTarget">The facing target that receives <see cref="WebCamTextureOpenOptions.IsFrontFacing"/>.</param>
        public static void Apply(
            WebCamTextureOpenOptions options,
            ICameraMatSource cameraTarget,
            ICameraFacingControllable facingTarget)
        {
            if (options == null)
            {
                throw new ArgumentNullException(nameof(options));
            }

            if (cameraTarget == null)
            {
                throw new ArgumentNullException(nameof(cameraTarget));
            }

            if (facingTarget == null)
            {
                throw new ArgumentNullException(nameof(facingTarget));
            }

            SourceToMatOpenOptionsProjection.Apply(new CameraOpenOptions
            {
                DeviceName = options.DeviceName,
                Width = options.Width,
                Height = options.Height,
                FPS = options.FPS
            }, cameraTarget);

            facingTarget.RequestedIsFrontFacing = options.IsFrontFacing;
        }
    }
}
