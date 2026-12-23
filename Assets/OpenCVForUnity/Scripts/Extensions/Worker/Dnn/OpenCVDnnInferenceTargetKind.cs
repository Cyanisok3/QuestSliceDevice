#if !UNITY_WSA_10_0

using OpenCVForUnity.DnnModule;

namespace OpenCVForUnity.Extensions.Worker.DnnModule
{
    /// <summary>
    /// OpenCV DNN target kind for <see cref="OpenCVDnnInferenceNet.SetPreferableTarget"/>.
    /// </summary>
    /// <remarks>
    /// Underlying values match OpenCV <c>DNN_TARGET_*</c> constants in <see cref="Dnn"/>.
    /// </remarks>
    public enum OpenCVDnnInferenceTargetKind
    {
        /// <summary>CPU target.</summary>
        Cpu = Dnn.DNN_TARGET_CPU,

        /// <summary>CPU target with FP16 precision.</summary>
        CpuFp16 = Dnn.DNN_TARGET_CPU_FP16,

        /// <summary>OpenCL target.</summary>
        OpenCl = Dnn.DNN_TARGET_OPENCL,

        /// <summary>OpenCL target with FP16 precision.</summary>
        OpenClFp16 = Dnn.DNN_TARGET_OPENCL_FP16,

        /// <summary>CUDA target.</summary>
        Cuda = Dnn.DNN_TARGET_CUDA,

        /// <summary>CUDA target with FP16 precision.</summary>
        CudaFp16 = Dnn.DNN_TARGET_CUDA_FP16,

        /// <summary>Vulkan target.</summary>
        Vulkan = Dnn.DNN_TARGET_VULKAN,
    }
}

#endif
