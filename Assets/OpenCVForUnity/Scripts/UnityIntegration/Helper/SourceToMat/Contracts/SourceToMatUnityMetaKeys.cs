using UnityEngine;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat
{
    /// <summary>
    /// Unity-specific meta property keys for <see cref="OpenCVForUnity.Extensions.SourceToMat.IMatMetaProperties"/>.
    /// </summary>
    /// <remarks>
    /// Engine-independent keys belong in <see cref="OpenCVForUnity.Extensions.SourceToMat.SourceToMatMetaKeys"/>.
    /// These keys are not exposed on capability interfaces, Inspector fields, or required open options.
    /// </remarks>
    public static class SourceToMatUnityMetaKeys
    {
        // Constants
        /// <summary>
        /// Meta key for <see cref="WebCamTexture.autoFocusPoint"/>.
        /// Value type: <see cref="Vector2"/>? (<see langword="null"/> = continuous autofocus).
        /// Coordinates are texture-relative in the range 0..1 with the origin at the bottom-left.
        /// </summary>
        public const string AUTO_FOCUS_POINT = "unity.webcam.autoFocusPoint";

        /// <summary>
        /// Meta key for read-only support of autofocus point control.
        /// Value type: <see langword="bool"/> (<see cref="WebCamDevice.isAutoFocusPointSupported"/>).
        /// </summary>
        public const string IS_AUTO_FOCUS_POINT_SUPPORTED = "unity.webcam.isAutoFocusPointSupported";
    }
}
