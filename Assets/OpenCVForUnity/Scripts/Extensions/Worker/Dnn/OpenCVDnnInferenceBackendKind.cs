#if !UNITY_WSA_10_0

using OpenCVForUnity.DnnModule;

namespace OpenCVForUnity.Extensions.Worker.DnnModule
{
    /// <summary>
    /// OpenCV DNN backend kind for <see cref="OpenCVDnnInferenceNet.SetPreferableBackend"/>.
    /// </summary>
    /// <remarks>
    /// Underlying values match OpenCV <c>DNN_BACKEND_*</c> constants in <see cref="Dnn"/>.
    /// </remarks>
    public enum OpenCVDnnInferenceBackendKind
    {
        /// <summary>OpenCV default backend selection.</summary>
        Default = Dnn.DNN_BACKEND_DEFAULT,

        /// <summary>Intel Inference Engine backend.</summary>
        InferenceEngine = Dnn.DNN_BACKEND_INFERENCE_ENGINE,

        /// <summary>OpenCV built-in DNN backend.</summary>
        OpenCv = Dnn.DNN_BACKEND_OPENCV,

        /// <summary>Vulkan compute backend.</summary>
        VkCom = Dnn.DNN_BACKEND_VKCOM,

        /// <summary>NVIDIA CUDA backend.</summary>
        Cuda = Dnn.DNN_BACKEND_CUDA,

        /// <summary>WebNN backend.</summary>
        WebNN = Dnn.DNN_BACKEND_WEBNN,

        /// <summary>TimVX backend.</summary>
        TimVX = Dnn.DNN_BACKEND_TIMVX,

        /// <summary>CANN backend.</summary>
        Cann = Dnn.DNN_BACKEND_CANN,
    }
}

#endif
