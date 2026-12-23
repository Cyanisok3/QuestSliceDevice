namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat
{
    /// <summary>
    /// Built-in <see cref="SourceToMatHelperBase"/> kinds that <see cref="MultiSourceToMatHelper"/> can attach
    /// as the single active helper on its GameObject.
    /// </summary>
    /// <remarks>
    /// WebCam Sync and AsyncGPU readback share <see cref="MultiSourceHelperKind.WebCamTexture"/>;
    /// AsyncGPU preference is stored in the WebCam per-kind cache
    /// (<see cref="WebCamTextureSourceInspectorSettings.RequestedUseAsyncGPUReadback"/>) rather than as a separate enum value.
    /// </remarks>
    public enum MultiSourceHelperKind : int
    {
        /// <summary>
        /// <see cref="WebCamTextureToMatHelper"/>.
        /// </summary>
        WebCamTexture = 0,

        /// <summary>
        /// <see cref="VideoCaptureToMatHelper"/>.
        /// </summary>
        VideoCapture,

        /// <summary>
        /// <see cref="UnityVideoPlayerToMatHelper"/>.
        /// </summary>
        UnityVideoPlayer,

        /// <summary>
        /// <see cref="ImageFileToMatHelper"/>.
        /// </summary>
        ImageFile,

        /// <summary>
        /// <see cref="AsyncGPUReadbackToMatHelper"/>.
        /// </summary>
        AsyncGPUReadback,

        /// <summary>
        /// User-supplied helper component reference on <see cref="MultiSourceToMatHelper"/> (no per-kind cache DTO).
        /// </summary>
        Custom,
    }
}
