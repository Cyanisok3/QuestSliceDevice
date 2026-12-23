#if !UNITY_WSA_10_0

using OpenCVForUnity.DnnModule;

namespace OpenCVForUnity.Extensions.Worker.DnnModule
{
    /// <summary>
    /// OpenCV DNN engine kind for <see cref="OpenCVDnnInferenceDnn.ReadNet(string, int)"/>.
    /// </summary>
    /// <remarks>
    /// Underlying values match OpenCV <c>ENGINE_*</c> constants in <see cref="Dnn"/>.
    /// </remarks>
    public enum OpenCVDnnInferenceEngineKind
    {
        /// <summary>
        /// Automatic engine selection. Resolves to <see cref="OpenCv"/>.
        /// </summary>
        Auto = Dnn.ENGINE_AUTO,

        /// <summary>
        /// OpenCV built-in DNN engine. Non-CPU backends are not supported.
        /// </summary>
        OpenCv = Dnn.ENGINE_OPENCV,

        /// <summary>
        /// ONNX Runtime engine. ONNX models only; requires an OpenCV build with ONNX Runtime.
        /// </summary>
        Ort = Dnn.ENGINE_ORT,
    }
}

#endif
