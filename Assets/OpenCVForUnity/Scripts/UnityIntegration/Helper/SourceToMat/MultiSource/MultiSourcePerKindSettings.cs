using System;
using UnityEngine;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat
{
    /// <summary>
    /// Per-kind inspector setting cache used by <see cref="MultiSourceToMatHelper"/> when swapping the
    /// active child helper (Pull before destroy, Push after add).
    /// </summary>
    /// <remarks>
    /// Field names match <see cref="MultiSourceHelperKind"/> values.
    /// Fields mirror each concrete helper's <c>*SourceInspectorSettings</c> types.
    /// Custom helpers use a component reference on <see cref="MultiSourceToMatHelper"/> and have no cache entry here.
    /// </remarks>
    [Serializable]
    public sealed class MultiSourcePerKindSettings
    {
#if !OPENCV_DONT_USE_WEBCAMTEXTURE_API
        [Tooltip("Cached inspector settings for WebCamTextureToMatHelper.")]
        public WebCamTextureSourceInspectorSettings WebCamTexture = new WebCamTextureSourceInspectorSettings();
#endif

        [Tooltip("Cached inspector settings for VideoCaptureToMatHelper.")]
        public VideoCaptureSourceInspectorSettings VideoCapture = new VideoCaptureSourceInspectorSettings();

        [Tooltip("Cached inspector settings for UnityVideoPlayerToMatHelper.")]
        public UnityVideoPlayerSourceInspectorSettings UnityVideoPlayer = new UnityVideoPlayerSourceInspectorSettings();

        [Tooltip("Cached inspector settings for ImageFileToMatHelper.")]
        public ImageFileSourceInspectorSettings ImageFile = new ImageFileSourceInspectorSettings();

        [Tooltip("Cached inspector settings for AsyncGPUReadbackToMatHelper.")]
        public AsyncGPUReadbackSourceInspectorSettings AsyncGPUReadback = new AsyncGPUReadbackSourceInspectorSettings();

        /// <summary>
        /// Ensures nested per-kind cache instances are non-null after deserialization.
        /// </summary>
        public void EnsureCaches()
        {
#if !OPENCV_DONT_USE_WEBCAMTEXTURE_API
            if (WebCamTexture == null)
            {
                WebCamTexture = new WebCamTextureSourceInspectorSettings();
            }
#endif

            if (VideoCapture == null)
            {
                VideoCapture = new VideoCaptureSourceInspectorSettings();
            }

            if (UnityVideoPlayer == null)
            {
                UnityVideoPlayer = new UnityVideoPlayerSourceInspectorSettings();
            }

            if (ImageFile == null)
            {
                ImageFile = new ImageFileSourceInspectorSettings();
            }

            if (AsyncGPUReadback == null)
            {
                AsyncGPUReadback = new AsyncGPUReadbackSourceInspectorSettings();
            }
        }
    }
}
