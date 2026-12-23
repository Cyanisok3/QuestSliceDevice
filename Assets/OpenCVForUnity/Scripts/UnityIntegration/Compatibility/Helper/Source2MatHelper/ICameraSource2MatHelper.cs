using System;
using UnityEngine;

namespace OpenCVForUnity.UnityIntegration.Helper.Source2Mat
{
    /// <summary>
    /// Interface to provide conversion from camera source to Mat.
    /// </summary>
    [Obsolete("Use ICameraMatSource with ICameraFacingControllable, IUnityCameraPoseProvider, and (for WebCam) IUnityCameraMatSource instead.", false)]
    public interface ICameraSource2MatHelper : ISource2MatHelper
    {
        // Public Properties
        /// <summary>
        /// Gets or sets the requested device name.
        /// </summary>
        public string RequestedDeviceName { get; set; }

        /// <summary>
        /// Gets or sets the requested width.
        /// </summary>
        public int RequestedWidth { get; set; }

        /// <summary>
        /// Gets or sets the requested height.
        /// </summary>
        public int RequestedHeight { get; set; }

        /// <summary>
        /// Gets or sets whether to use the front-facing camera.
        /// </summary>
        public bool RequestedIsFrontFacing { get; set; }

        /// <summary>
        /// Gets or sets the requested frame rate (FPS).
        /// </summary>
        public float RequestedFPS { get; set; }

        // Public Methods
        /// <summary>
        /// Gets whether the front-facing camera is being used.
        /// </summary>
        /// <returns>True if using the front-facing camera</returns>
        public bool IsFrontFacing();

        /// <summary>
        /// Gets the current frame rate (FPS).
        /// </summary>
        /// <returns>The current FPS</returns>
        public float GetFPS();

        /// <summary>
        /// Gets the camera to world space transformation matrix.
        /// </summary>
        /// <returns>The camera to world space transformation matrix</returns>
        public Matrix4x4 GetCameraToWorldMatrix();

        /// <summary>
        /// Gets the camera projection matrix.
        /// </summary>
        /// <returns>The camera projection matrix</returns>
        public Matrix4x4 GetProjectionMatrix();
    }
}
