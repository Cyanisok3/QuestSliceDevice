#if !UNITY_WSA_10_0

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.DnnModule
{
    // C++: class Dnn

    public partial class Dnn
    {

        /// <summary>
        /// C++: enum ActivationType (cv.dnn.ActivationType)
        /// </summary>
        public const int ACTIV_NONE = 0;

        /// <summary>
        /// C++: enum ActivationType (cv.dnn.ActivationType)
        /// </summary>
        public const int ACTIV_MISH = 0 + 1;

        /// <summary>
        /// C++: enum ActivationType (cv.dnn.ActivationType)
        /// </summary>
        public const int ACTIV_SWISH = 0 + 2;

        /// <summary>
        /// C++: enum ActivationType (cv.dnn.ActivationType)
        /// </summary>
        public const int ACTIV_SIGMOID = 0 + 3;

        /// <summary>
        /// C++: enum ActivationType (cv.dnn.ActivationType)
        /// </summary>
        public const int ACTIV_TANH = 0 + 4;

        /// <summary>
        /// C++: enum ActivationType (cv.dnn.ActivationType)
        /// </summary>
        public const int ACTIV_ELU = 0 + 5;

        /// <summary>
        /// C++: enum ActivationType (cv.dnn.ActivationType)
        /// </summary>
        public const int ACTIV_HARDSWISH = 0 + 6;

        /// <summary>
        /// C++: enum ActivationType (cv.dnn.ActivationType)
        /// </summary>
        public const int ACTIV_HARDSIGMOID = 0 + 7;

        /// <summary>
        /// C++: enum ActivationType (cv.dnn.ActivationType)
        /// </summary>
        public const int ACTIV_GELU = 0 + 8;

        /// <summary>
        /// C++: enum ActivationType (cv.dnn.ActivationType)
        /// </summary>
        public const int ACTIV_GELU_APPROX = 0 + 9;

        /// <summary>
        /// C++: enum ActivationType (cv.dnn.ActivationType)
        /// </summary>
        public const int ACTIV_RELU = 0 + 10;

        /// <summary>
        /// C++: enum ActivationType (cv.dnn.ActivationType)
        /// </summary>
        public const int ACTIV_CLIP = 0 + 11;

        /// <summary>
        /// C++: enum ActivationType (cv.dnn.ActivationType)
        /// </summary>
        public const int ACTIV_LOG = 0 + 12;

        /// <summary>
        /// C++: enum ActivationType (cv.dnn.ActivationType)
        /// </summary>
        public const int ACTIV_ERF = 0 + 13;

        /// <summary>
        /// C++: enum ActivationType (cv.dnn.ActivationType)
        /// </summary>
        public const int ACTIV_EXP = 0 + 14;

        /// <summary>
        /// C++: enum ActivationType (cv.dnn.ActivationType)
        /// </summary>
        public const int ACTIV_SIN = 0 + 15;

        /// <summary>
        /// C++: enum ActivationType (cv.dnn.ActivationType)
        /// </summary>
        public const int ACTIV_COS = 0 + 16;

        /// <summary>
        /// C++: enum ActivationType (cv.dnn.ActivationType)
        /// </summary>
        public const int ACTIV_SINH = 0 + 17;

        /// <summary>
        /// C++: enum ActivationType (cv.dnn.ActivationType)
        /// </summary>
        public const int ACTIV_COSH = 0 + 18;

        /// <summary>
        /// C++: enum ActivationType (cv.dnn.ActivationType)
        /// </summary>
        public const int ACTIV_TAN = 0 + 19;

        /// <summary>
        /// C++: enum ActivationType (cv.dnn.ActivationType)
        /// </summary>
        public const int ACTIV_SOFTPLUS = 0 + 20;

        /// <summary>
        /// C++: enum ActivationType (cv.dnn.ActivationType)
        /// </summary>
        public const int ACTIV_BNLL = 0 + 21;

        /// <summary>
        /// C++: enum ActivationType (cv.dnn.ActivationType)
        /// </summary>
        public const int ACTIV_ASINH = 0 + 22;

        /// <summary>
        /// C++: enum ActivationType (cv.dnn.ActivationType)
        /// </summary>
        public const int ACTIV_ACOSH = 0 + 23;

        /// <summary>
        /// C++: enum ActivationType (cv.dnn.ActivationType)
        /// </summary>
        public const int ACTIV_ATANH = 0 + 24;

        /// <summary>
        /// C++: enum ArgKind (cv.dnn.ArgKind)
        /// </summary>
        public const int DNN_ARG_EMPTY = 0;

        /// <summary>
        /// C++: enum ArgKind (cv.dnn.ArgKind)
        /// </summary>
        public const int DNN_ARG_CONST = 1;

        /// <summary>
        /// C++: enum ArgKind (cv.dnn.ArgKind)
        /// </summary>
        public const int DNN_ARG_INPUT = 2;

        /// <summary>
        /// C++: enum ArgKind (cv.dnn.ArgKind)
        /// </summary>
        public const int DNN_ARG_OUTPUT = 3;

        /// <summary>
        /// C++: enum ArgKind (cv.dnn.ArgKind)
        /// </summary>
        public const int DNN_ARG_TEMP = 4;

        /// <summary>
        /// C++: enum ArgKind (cv.dnn.ArgKind)
        /// </summary>
        public const int DNN_ARG_PATTERN = 5;

        /// <summary>
        /// C++: enum AutoPadding (cv.dnn.AutoPadding)
        /// </summary>
        public const int AUTO_PAD_NONE = 0;

        /// <summary>
        /// C++: enum AutoPadding (cv.dnn.AutoPadding)
        /// </summary>
        public const int AUTO_PAD_SAME_UPPER = 1;

        /// <summary>
        /// C++: enum AutoPadding (cv.dnn.AutoPadding)
        /// </summary>
        public const int AUTO_PAD_SAME_LOWER = 2;

        /// <summary>
        /// C++: enum AutoPadding (cv.dnn.AutoPadding)
        /// </summary>
        public const int AUTO_PAD_VALID = 3;

        /// <summary>
        /// C++: enum Backend (cv.dnn.Backend)
        /// </summary>
        public const int DNN_BACKEND_DEFAULT = 0;

        /// <summary>
        /// C++: enum Backend (cv.dnn.Backend)
        /// </summary>
        public const int DNN_BACKEND_INFERENCE_ENGINE = 2;

        /// <summary>
        /// C++: enum Backend (cv.dnn.Backend)
        /// </summary>
        public const int DNN_BACKEND_OPENCV = 2 + 1;

        /// <summary>
        /// C++: enum Backend (cv.dnn.Backend)
        /// </summary>
        public const int DNN_BACKEND_VKCOM = 2 + 2;

        /// <summary>
        /// C++: enum Backend (cv.dnn.Backend)
        /// </summary>
        public const int DNN_BACKEND_CUDA = 2 + 3;

        /// <summary>
        /// C++: enum Backend (cv.dnn.Backend)
        /// </summary>
        public const int DNN_BACKEND_WEBNN = 2 + 4;

        /// <summary>
        /// C++: enum Backend (cv.dnn.Backend)
        /// </summary>
        public const int DNN_BACKEND_TIMVX = 2 + 5;

        /// <summary>
        /// C++: enum Backend (cv.dnn.Backend)
        /// </summary>
        public const int DNN_BACKEND_CANN = 2 + 6;

        /// <summary>
        /// C++: enum EngineType (cv.dnn.EngineType)
        /// </summary>
        public const int ENGINE_AUTO = 0;

        /// <summary>
        /// C++: enum EngineType (cv.dnn.EngineType)
        /// </summary>
        public const int ENGINE_OPENCV = 1;

        /// <summary>
        /// C++: enum EngineType (cv.dnn.EngineType)
        /// </summary>
        public const int ENGINE_ORT = 2;

        /// <summary>
        /// C++: enum ImagePaddingMode (cv.dnn.ImagePaddingMode)
        /// </summary>
        public const int DNN_PMODE_NULL = 0;

        /// <summary>
        /// C++: enum ImagePaddingMode (cv.dnn.ImagePaddingMode)
        /// </summary>
        public const int DNN_PMODE_CROP_CENTER = 1;

        /// <summary>
        /// C++: enum ImagePaddingMode (cv.dnn.ImagePaddingMode)
        /// </summary>
        public const int DNN_PMODE_LETTERBOX = 2;

        /// <summary>
        /// C++: enum LossReduction (cv.dnn.LossReduction)
        /// </summary>
        public const int LOSS_REDUCTION_NONE = 0;

        /// <summary>
        /// C++: enum LossReduction (cv.dnn.LossReduction)
        /// </summary>
        public const int LOSS_REDUCTION_MEAN = 1;

        /// <summary>
        /// C++: enum LossReduction (cv.dnn.LossReduction)
        /// </summary>
        public const int LOSS_REDUCTION_SUM = 2;

        /// <summary>
        /// C++: enum ModelFormat (cv.dnn.ModelFormat)
        /// </summary>
        public const int DNN_MODEL_GENERIC = 0;

        /// <summary>
        /// C++: enum ModelFormat (cv.dnn.ModelFormat)
        /// </summary>
        public const int DNN_MODEL_ONNX = 1;

        /// <summary>
        /// C++: enum ModelFormat (cv.dnn.ModelFormat)
        /// </summary>
        public const int DNN_MODEL_TFLITE = 2;

        /// <summary>
        /// C++: enum OPERATION (cv.dnn.NaryEltwiseLayer.OPERATION)
        /// </summary>
        public const int OPERATION_AND = 0;

        /// <summary>
        /// C++: enum OPERATION (cv.dnn.NaryEltwiseLayer.OPERATION)
        /// </summary>
        public const int OPERATION_EQUAL = 0 + 1;

        /// <summary>
        /// C++: enum OPERATION (cv.dnn.NaryEltwiseLayer.OPERATION)
        /// </summary>
        public const int OPERATION_GREATER = 0 + 2;

        /// <summary>
        /// C++: enum OPERATION (cv.dnn.NaryEltwiseLayer.OPERATION)
        /// </summary>
        public const int OPERATION_GREATER_EQUAL = 0 + 3;

        /// <summary>
        /// C++: enum OPERATION (cv.dnn.NaryEltwiseLayer.OPERATION)
        /// </summary>
        public const int OPERATION_LESS = 0 + 4;

        /// <summary>
        /// C++: enum OPERATION (cv.dnn.NaryEltwiseLayer.OPERATION)
        /// </summary>
        public const int OPERATION_LESS_EQUAL = 0 + 5;

        /// <summary>
        /// C++: enum OPERATION (cv.dnn.NaryEltwiseLayer.OPERATION)
        /// </summary>
        public const int OPERATION_OR = 0 + 6;

        /// <summary>
        /// C++: enum OPERATION (cv.dnn.NaryEltwiseLayer.OPERATION)
        /// </summary>
        public const int OPERATION_POW = 0 + 7;

        /// <summary>
        /// C++: enum OPERATION (cv.dnn.NaryEltwiseLayer.OPERATION)
        /// </summary>
        public const int OPERATION_XOR = 0 + 8;

        /// <summary>
        /// C++: enum OPERATION (cv.dnn.NaryEltwiseLayer.OPERATION)
        /// </summary>
        public const int OPERATION_BITSHIFT = 0 + 9;

        /// <summary>
        /// C++: enum OPERATION (cv.dnn.NaryEltwiseLayer.OPERATION)
        /// </summary>
        public const int OPERATION_MAX = 0 + 10;

        /// <summary>
        /// C++: enum OPERATION (cv.dnn.NaryEltwiseLayer.OPERATION)
        /// </summary>
        public const int OPERATION_MEAN = 0 + 11;

        /// <summary>
        /// C++: enum OPERATION (cv.dnn.NaryEltwiseLayer.OPERATION)
        /// </summary>
        public const int OPERATION_MIN = 0 + 12;

        /// <summary>
        /// C++: enum OPERATION (cv.dnn.NaryEltwiseLayer.OPERATION)
        /// </summary>
        public const int OPERATION_MOD = 0 + 13;

        /// <summary>
        /// C++: enum OPERATION (cv.dnn.NaryEltwiseLayer.OPERATION)
        /// </summary>
        public const int OPERATION_FMOD = 0 + 14;

        /// <summary>
        /// C++: enum OPERATION (cv.dnn.NaryEltwiseLayer.OPERATION)
        /// </summary>
        public const int OPERATION_PROD = 0 + 15;

        /// <summary>
        /// C++: enum OPERATION (cv.dnn.NaryEltwiseLayer.OPERATION)
        /// </summary>
        public const int OPERATION_SUB = 0 + 16;

        /// <summary>
        /// C++: enum OPERATION (cv.dnn.NaryEltwiseLayer.OPERATION)
        /// </summary>
        public const int OPERATION_SUM = 0 + 17;

        /// <summary>
        /// C++: enum OPERATION (cv.dnn.NaryEltwiseLayer.OPERATION)
        /// </summary>
        public const int OPERATION_ADD = 0 + 18;

        /// <summary>
        /// C++: enum OPERATION (cv.dnn.NaryEltwiseLayer.OPERATION)
        /// </summary>
        public const int OPERATION_DIV = 0 + 19;

        /// <summary>
        /// C++: enum OPERATION (cv.dnn.NaryEltwiseLayer.OPERATION)
        /// </summary>
        public const int OPERATION_WHERE = 0 + 20;

        /// <summary>
        /// C++: enum OPERATION (cv.dnn.NaryEltwiseLayer.OPERATION)
        /// </summary>
        public const int OPERATION_BITWISE_AND = 0 + 21;

        /// <summary>
        /// C++: enum OPERATION (cv.dnn.NaryEltwiseLayer.OPERATION)
        /// </summary>
        public const int OPERATION_BITWISE_OR = 0 + 22;

        /// <summary>
        /// C++: enum OPERATION (cv.dnn.NaryEltwiseLayer.OPERATION)
        /// </summary>
        public const int OPERATION_BITWISE_XOR = 0 + 23;

        /// <summary>
        /// C++: enum OPERATION (cv.dnn.NaryEltwiseLayer.OPERATION)
        /// </summary>
        public const int OPERATION_NOT_EQUAL = 0 + 24;

        /// <summary>
        /// C++: enum OPERATION (cv.dnn.NaryEltwiseLayer.OPERATION)
        /// </summary>
        public const int OPERATION_PRELU = 0 + 25;

        /// <summary>
        /// C++: enum ProfilingMode (cv.dnn.ProfilingMode)
        /// </summary>
        public const int DNN_PROFILE_NONE = 0;

        /// <summary>
        /// C++: enum ProfilingMode (cv.dnn.ProfilingMode)
        /// </summary>
        public const int DNN_PROFILE_SUMMARY = 1;

        /// <summary>
        /// C++: enum ProfilingMode (cv.dnn.ProfilingMode)
        /// </summary>
        public const int DNN_PROFILE_DETAILED = 2;

        /// <summary>
        /// C++: enum ReduceType (cv.dnn.Reduce2Layer.ReduceType)
        /// </summary>
        public const int ReduceType_MAX = 0;

        /// <summary>
        /// C++: enum ReduceType (cv.dnn.Reduce2Layer.ReduceType)
        /// </summary>
        public const int ReduceType_MIN = 1;

        /// <summary>
        /// C++: enum ReduceType (cv.dnn.Reduce2Layer.ReduceType)
        /// </summary>
        public const int ReduceType_MEAN = 2;

        /// <summary>
        /// C++: enum ReduceType (cv.dnn.Reduce2Layer.ReduceType)
        /// </summary>
        public const int ReduceType_SUM = 3;

        /// <summary>
        /// C++: enum ReduceType (cv.dnn.Reduce2Layer.ReduceType)
        /// </summary>
        public const int ReduceType_L1 = 4;

        /// <summary>
        /// C++: enum ReduceType (cv.dnn.Reduce2Layer.ReduceType)
        /// </summary>
        public const int ReduceType_L2 = 5;

        /// <summary>
        /// C++: enum ReduceType (cv.dnn.Reduce2Layer.ReduceType)
        /// </summary>
        public const int ReduceType_PROD = 6;

        /// <summary>
        /// C++: enum ReduceType (cv.dnn.Reduce2Layer.ReduceType)
        /// </summary>
        public const int ReduceType_SUM_SQUARE = 7;

        /// <summary>
        /// C++: enum ReduceType (cv.dnn.Reduce2Layer.ReduceType)
        /// </summary>
        public const int ReduceType_LOG_SUM = 8;

        /// <summary>
        /// C++: enum ReduceType (cv.dnn.Reduce2Layer.ReduceType)
        /// </summary>
        public const int ReduceType_LOG_SUM_EXP = 9;

        /// <summary>
        /// C++: enum SoftNMSMethod (cv.dnn.SoftNMSMethod)
        /// </summary>
        public const int SoftNMSMethod_SOFTNMS_LINEAR = 1;

        /// <summary>
        /// C++: enum SoftNMSMethod (cv.dnn.SoftNMSMethod)
        /// </summary>
        public const int SoftNMSMethod_SOFTNMS_GAUSSIAN = 2;

        /// <summary>
        /// C++: enum Target (cv.dnn.Target)
        /// </summary>
        public const int DNN_TARGET_CPU = 0;

        /// <summary>
        /// C++: enum Target (cv.dnn.Target)
        /// </summary>
        public const int DNN_TARGET_OPENCL = 0 + 1;

        /// <summary>
        /// C++: enum Target (cv.dnn.Target)
        /// </summary>
        public const int DNN_TARGET_OPENCL_FP16 = 0 + 2;

        /// <summary>
        /// C++: enum Target (cv.dnn.Target)
        /// </summary>
        public const int DNN_TARGET_MYRIAD = 0 + 3;

        /// <summary>
        /// C++: enum Target (cv.dnn.Target)
        /// </summary>
        public const int DNN_TARGET_VULKAN = 0 + 4;

        /// <summary>
        /// C++: enum Target (cv.dnn.Target)
        /// </summary>
        public const int DNN_TARGET_FPGA = 0 + 5;

        /// <summary>
        /// C++: enum Target (cv.dnn.Target)
        /// </summary>
        public const int DNN_TARGET_CUDA = 0 + 6;

        /// <summary>
        /// C++: enum Target (cv.dnn.Target)
        /// </summary>
        public const int DNN_TARGET_CUDA_FP16 = 0 + 7;

        /// <summary>
        /// C++: enum Target (cv.dnn.Target)
        /// </summary>
        public const int DNN_TARGET_HDDL = 0 + 8;

        /// <summary>
        /// C++: enum Target (cv.dnn.Target)
        /// </summary>
        public const int DNN_TARGET_NPU = 0 + 9;

        /// <summary>
        /// C++: enum Target (cv.dnn.Target)
        /// </summary>
        public const int DNN_TARGET_CPU_FP16 = 0 + 10;

        /// <summary>
        /// C++: enum TracingMode (cv.dnn.TracingMode)
        /// </summary>
        public const int DNN_TRACE_NONE = 0;

        /// <summary>
        /// C++: enum TracingMode (cv.dnn.TracingMode)
        /// </summary>
        public const int DNN_TRACE_ALL = 1;

        /// <summary>
        /// C++: enum TracingMode (cv.dnn.TracingMode)
        /// </summary>
        public const int DNN_TRACE_OP = 2;

        //
        // C++:  vector_Target cv::dnn::getAvailableTargets(dnn_Backend be)
        //

        public static List<int> getAvailableTargets(int be)
        {

            List<int> retVal = new List<int>();
            Mat retValMat = new Mat(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_getAvailableTargets_10(be)));
            Converters.Mat_to_vector_Target(retValMat, retVal);
            return retVal;
        }

        //
        // C++:  Net cv::dnn::readNetFromTFLite(String model, int engine = ENGINE_AUTO)
        //

        /// <summary>
        ///  Reads a network model stored in <a href="https://www.tensorflow.org/lite">TFLite</a> framework's format.
        /// </summary>
        /// <param name="model">
        /// path to the .tflite file with binary flatbuffers description of the network architecture
        /// </param>
        /// <param name="engine">
        /// select DNN engine to be used. ENGINE_AUTO (the default) resolves to ENGINE_OPENCV; ENGINE_ORT selects the ONNX Runtime wrapper (ONNX models only, requires WITH_ONNXRUNTIME=ON).
        ///          Please pay attention that the new DNN does not support non-CPU back-ends for now.
        /// </param>
        /// <returns>
        ///  Net object.
        /// </returns>
        public static Net readNetFromTFLite(string model, int engine)
        {

            return new Net(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_readNetFromTFLite_10(model, engine)));

        }

        /// <summary>
        ///  Reads a network model stored in <a href="https://www.tensorflow.org/lite">TFLite</a> framework's format.
        /// </summary>
        /// <param name="model">
        /// path to the .tflite file with binary flatbuffers description of the network architecture
        /// </param>
        /// <param name="engine">
        /// select DNN engine to be used. ENGINE_AUTO (the default) resolves to ENGINE_OPENCV; ENGINE_ORT selects the ONNX Runtime wrapper (ONNX models only, requires WITH_ONNXRUNTIME=ON).
        ///          Please pay attention that the new DNN does not support non-CPU back-ends for now.
        /// </param>
        /// <returns>
        ///  Net object.
        /// </returns>
        public static Net readNetFromTFLite(string model)
        {

            return new Net(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_readNetFromTFLite_11(model)));

        }

        //
        // C++:  Net cv::dnn::readNetFromTFLite(vector_uchar bufferModel, int engine = ENGINE_AUTO)
        //

        /// <summary>
        ///  Reads a network model stored in <a href="https://www.tensorflow.org/lite">TFLite</a> framework's format.
        /// </summary>
        /// <param name="bufferModel">
        /// buffer containing the content of the tflite file
        /// </param>
        /// <param name="engine">
        /// select DNN engine to be used. ENGINE_AUTO (the default) resolves to ENGINE_OPENCV; ENGINE_ORT selects the ONNX Runtime wrapper (ONNX models only, requires WITH_ONNXRUNTIME=ON).
        ///          Please pay attention that the new DNN does not support non-CPU back-ends for now.
        /// </param>
        /// <returns>
        ///  Net object.
        /// </returns>
        public static Net readNetFromTFLite(MatOfByte bufferModel, int engine)
        {
            bufferModel?.ThrowIfDisposed();
            Mat bufferModel_mat = bufferModel;
            return new Net(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_readNetFromTFLite_12(bufferModel_mat._nativeObj, engine)));

        }

        /// <summary>
        ///  Reads a network model stored in <a href="https://www.tensorflow.org/lite">TFLite</a> framework's format.
        /// </summary>
        /// <param name="bufferModel">
        /// buffer containing the content of the tflite file
        /// </param>
        /// <param name="engine">
        /// select DNN engine to be used. ENGINE_AUTO (the default) resolves to ENGINE_OPENCV; ENGINE_ORT selects the ONNX Runtime wrapper (ONNX models only, requires WITH_ONNXRUNTIME=ON).
        ///          Please pay attention that the new DNN does not support non-CPU back-ends for now.
        /// </param>
        /// <returns>
        ///  Net object.
        /// </returns>
        public static Net readNetFromTFLite(MatOfByte bufferModel)
        {
            bufferModel?.ThrowIfDisposed();
            Mat bufferModel_mat = bufferModel;
            return new Net(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_readNetFromTFLite_13(bufferModel_mat._nativeObj)));

        }

        //
        // C++:  Net cv::dnn::readNet(String model, String config = "", String framework = "", int engine = ENGINE_AUTO)
        //

        /// <summary>
        ///  Read deep learning network represented in one of the supported formats.
        /// </summary>
        /// <param name="model">
        /// Binary file contains trained weights. The following file
        ///                           extensions are expected for models from different frameworks:
        ///                           * `*.bin` | `*.onnx` (OpenVINO, https://software.intel.com/openvino-toolkit)
        ///                           * `*.onnx` (ONNX, https://onnx.ai/)
        /// </param>
        /// <param name="config">
        /// Text file contains network configuration. It could be a
        ///                            file with the following extensions:
        ///                           * `*.xml` (OpenVINO, https://software.intel.com/openvino-toolkit)
        /// </param>
        /// <param name="framework">
        /// Explicit framework name tag to determine a format.
        /// </param>
        /// <param name="engine">
        /// select DNN engine to be used. ENGINE_AUTO (the default) resolves to ENGINE_OPENCV; ENGINE_ORT selects the ONNX Runtime wrapper (ONNX models only, requires WITH_ONNXRUNTIME=ON).
        ///          Please pay attention that the new DNN does not support non-CPU back-ends for now.
        /// </param>
        /// <returns>
        ///  Net object.
        /// </returns>
        /// <remarks>
        ///          This function automatically detects an origin framework of trained model
        ///          and calls an appropriate function such @ref readNetFromONNX.
        ///          An order of @p model and @p config arguments does not matter.
        /// </remarks>
        public static Net readNet(string model, string config, string framework, int engine)
        {

            return new Net(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_readNet_10(model, config, framework, engine)));

        }

        /// <summary>
        ///  Read deep learning network represented in one of the supported formats.
        /// </summary>
        /// <param name="model">
        /// Binary file contains trained weights. The following file
        ///                           extensions are expected for models from different frameworks:
        ///                           * `*.bin` | `*.onnx` (OpenVINO, https://software.intel.com/openvino-toolkit)
        ///                           * `*.onnx` (ONNX, https://onnx.ai/)
        /// </param>
        /// <param name="config">
        /// Text file contains network configuration. It could be a
        ///                            file with the following extensions:
        ///                           * `*.xml` (OpenVINO, https://software.intel.com/openvino-toolkit)
        /// </param>
        /// <param name="framework">
        /// Explicit framework name tag to determine a format.
        /// </param>
        /// <param name="engine">
        /// select DNN engine to be used. ENGINE_AUTO (the default) resolves to ENGINE_OPENCV; ENGINE_ORT selects the ONNX Runtime wrapper (ONNX models only, requires WITH_ONNXRUNTIME=ON).
        ///          Please pay attention that the new DNN does not support non-CPU back-ends for now.
        /// </param>
        /// <returns>
        ///  Net object.
        /// </returns>
        /// <remarks>
        ///          This function automatically detects an origin framework of trained model
        ///          and calls an appropriate function such @ref readNetFromONNX.
        ///          An order of @p model and @p config arguments does not matter.
        /// </remarks>
        public static Net readNet(string model, string config, string framework)
        {

            return new Net(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_readNet_11(model, config, framework)));

        }

        /// <summary>
        ///  Read deep learning network represented in one of the supported formats.
        /// </summary>
        /// <param name="model">
        /// Binary file contains trained weights. The following file
        ///                           extensions are expected for models from different frameworks:
        ///                           * `*.bin` | `*.onnx` (OpenVINO, https://software.intel.com/openvino-toolkit)
        ///                           * `*.onnx` (ONNX, https://onnx.ai/)
        /// </param>
        /// <param name="config">
        /// Text file contains network configuration. It could be a
        ///                            file with the following extensions:
        ///                           * `*.xml` (OpenVINO, https://software.intel.com/openvino-toolkit)
        /// </param>
        /// <param name="framework">
        /// Explicit framework name tag to determine a format.
        /// </param>
        /// <param name="engine">
        /// select DNN engine to be used. ENGINE_AUTO (the default) resolves to ENGINE_OPENCV; ENGINE_ORT selects the ONNX Runtime wrapper (ONNX models only, requires WITH_ONNXRUNTIME=ON).
        ///          Please pay attention that the new DNN does not support non-CPU back-ends for now.
        /// </param>
        /// <returns>
        ///  Net object.
        /// </returns>
        /// <remarks>
        ///          This function automatically detects an origin framework of trained model
        ///          and calls an appropriate function such @ref readNetFromONNX.
        ///          An order of @p model and @p config arguments does not matter.
        /// </remarks>
        public static Net readNet(string model, string config)
        {

            return new Net(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_readNet_12(model, config)));

        }

        /// <summary>
        ///  Read deep learning network represented in one of the supported formats.
        /// </summary>
        /// <param name="model">
        /// Binary file contains trained weights. The following file
        ///                           extensions are expected for models from different frameworks:
        ///                           * `*.bin` | `*.onnx` (OpenVINO, https://software.intel.com/openvino-toolkit)
        ///                           * `*.onnx` (ONNX, https://onnx.ai/)
        /// </param>
        /// <param name="config">
        /// Text file contains network configuration. It could be a
        ///                            file with the following extensions:
        ///                           * `*.xml` (OpenVINO, https://software.intel.com/openvino-toolkit)
        /// </param>
        /// <param name="framework">
        /// Explicit framework name tag to determine a format.
        /// </param>
        /// <param name="engine">
        /// select DNN engine to be used. ENGINE_AUTO (the default) resolves to ENGINE_OPENCV; ENGINE_ORT selects the ONNX Runtime wrapper (ONNX models only, requires WITH_ONNXRUNTIME=ON).
        ///          Please pay attention that the new DNN does not support non-CPU back-ends for now.
        /// </param>
        /// <returns>
        ///  Net object.
        /// </returns>
        /// <remarks>
        ///          This function automatically detects an origin framework of trained model
        ///          and calls an appropriate function such @ref readNetFromONNX.
        ///          An order of @p model and @p config arguments does not matter.
        /// </remarks>
        public static Net readNet(string model)
        {

            return new Net(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_readNet_13(model)));

        }

        //
        // C++:  Net cv::dnn::readNet(String framework, vector_uchar bufferModel, vector_uchar bufferConfig = std::vector<uchar>(), int engine = ENGINE_AUTO)
        //

        /// <summary>
        ///  Read deep learning network represented in one of the supported formats.
        ///          @details This is an overloaded member function, provided for convenience.
        ///                   It differs from the above function only in what argument(s) it accepts.
        /// </summary>
        /// <param name="framework">
        /// Name of origin framework.
        /// </param>
        /// <param name="bufferModel">
        /// A buffer with a content of binary file with weights
        /// </param>
        /// <param name="bufferConfig">
        /// A buffer with a content of text file contains network configuration.
        /// </param>
        /// <param name="engine">
        /// select DNN engine to be used. ENGINE_AUTO (the default) resolves to ENGINE_OPENCV; ENGINE_ORT selects the ONNX Runtime wrapper (ONNX models only, requires WITH_ONNXRUNTIME=ON).
        ///          Please pay attention that the new DNN does not support non-CPU back-ends for now.
        /// </param>
        /// <returns>
        ///  Net object.
        /// </returns>
        public static Net readNet(string framework, MatOfByte bufferModel, MatOfByte bufferConfig, int engine)
        {
            bufferModel?.ThrowIfDisposed();
            bufferConfig?.ThrowIfDisposed();
            Mat bufferModel_mat = bufferModel;
            Mat bufferConfig_mat = bufferConfig;
            return new Net(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_readNet_14(framework, bufferModel_mat._nativeObj, bufferConfig_mat._nativeObj, engine)));

        }

        /// <summary>
        ///  Read deep learning network represented in one of the supported formats.
        ///          @details This is an overloaded member function, provided for convenience.
        ///                   It differs from the above function only in what argument(s) it accepts.
        /// </summary>
        /// <param name="framework">
        /// Name of origin framework.
        /// </param>
        /// <param name="bufferModel">
        /// A buffer with a content of binary file with weights
        /// </param>
        /// <param name="bufferConfig">
        /// A buffer with a content of text file contains network configuration.
        /// </param>
        /// <param name="engine">
        /// select DNN engine to be used. ENGINE_AUTO (the default) resolves to ENGINE_OPENCV; ENGINE_ORT selects the ONNX Runtime wrapper (ONNX models only, requires WITH_ONNXRUNTIME=ON).
        ///          Please pay attention that the new DNN does not support non-CPU back-ends for now.
        /// </param>
        /// <returns>
        ///  Net object.
        /// </returns>
        public static Net readNet(string framework, MatOfByte bufferModel, MatOfByte bufferConfig)
        {
            bufferModel?.ThrowIfDisposed();
            bufferConfig?.ThrowIfDisposed();
            Mat bufferModel_mat = bufferModel;
            Mat bufferConfig_mat = bufferConfig;
            return new Net(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_readNet_15(framework, bufferModel_mat._nativeObj, bufferConfig_mat._nativeObj)));

        }

        /// <summary>
        ///  Read deep learning network represented in one of the supported formats.
        ///          @details This is an overloaded member function, provided for convenience.
        ///                   It differs from the above function only in what argument(s) it accepts.
        /// </summary>
        /// <param name="framework">
        /// Name of origin framework.
        /// </param>
        /// <param name="bufferModel">
        /// A buffer with a content of binary file with weights
        /// </param>
        /// <param name="bufferConfig">
        /// A buffer with a content of text file contains network configuration.
        /// </param>
        /// <param name="engine">
        /// select DNN engine to be used. ENGINE_AUTO (the default) resolves to ENGINE_OPENCV; ENGINE_ORT selects the ONNX Runtime wrapper (ONNX models only, requires WITH_ONNXRUNTIME=ON).
        ///          Please pay attention that the new DNN does not support non-CPU back-ends for now.
        /// </param>
        /// <returns>
        ///  Net object.
        /// </returns>
        public static Net readNet(string framework, MatOfByte bufferModel)
        {
            bufferModel?.ThrowIfDisposed();
            Mat bufferModel_mat = bufferModel;
            return new Net(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_readNet_16(framework, bufferModel_mat._nativeObj)));

        }

        //
        // C++:  Net cv::dnn::readNetFromModelOptimizer(String xml, String bin = "")
        //

        /// <summary>
        ///  Load a network from Intel's Model Optimizer intermediate representation.
        /// </summary>
        /// <param name="xml">
        /// XML configuration file with network's topology.
        /// </param>
        /// <param name="bin">
        /// Binary file with trained weights.
        /// </param>
        /// <returns>
        ///  Net object.
        ///          Networks imported from Intel's Model Optimizer are launched in Intel's Inference Engine
        ///          backend.
        /// </returns>
        public static Net readNetFromModelOptimizer(string xml, string bin)
        {

            return new Net(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_readNetFromModelOptimizer_10(xml, bin)));

        }

        /// <summary>
        ///  Load a network from Intel's Model Optimizer intermediate representation.
        /// </summary>
        /// <param name="xml">
        /// XML configuration file with network's topology.
        /// </param>
        /// <param name="bin">
        /// Binary file with trained weights.
        /// </param>
        /// <returns>
        ///  Net object.
        ///          Networks imported from Intel's Model Optimizer are launched in Intel's Inference Engine
        ///          backend.
        /// </returns>
        public static Net readNetFromModelOptimizer(string xml)
        {

            return new Net(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_readNetFromModelOptimizer_11(xml)));

        }

        //
        // C++:  Net cv::dnn::readNetFromModelOptimizer(vector_uchar bufferModelConfig, vector_uchar bufferWeights)
        //

        /// <summary>
        ///  Load a network from Intel's Model Optimizer intermediate representation.
        /// </summary>
        /// <param name="bufferModelConfig">
        /// Buffer contains XML configuration with network's topology.
        /// </param>
        /// <param name="bufferWeights">
        /// Buffer contains binary data with trained weights.
        /// </param>
        /// <returns>
        ///  Net object.
        ///          Networks imported from Intel's Model Optimizer are launched in Intel's Inference Engine
        ///          backend.
        /// </returns>
        public static Net readNetFromModelOptimizer(MatOfByte bufferModelConfig, MatOfByte bufferWeights)
        {
            bufferModelConfig?.ThrowIfDisposed();
            bufferWeights?.ThrowIfDisposed();
            Mat bufferModelConfig_mat = bufferModelConfig;
            Mat bufferWeights_mat = bufferWeights;
            return new Net(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_readNetFromModelOptimizer_12(bufferModelConfig_mat._nativeObj, bufferWeights_mat._nativeObj)));

        }

        //
        // C++:  Net cv::dnn::readNetFromONNX(String onnxFile, int engine = ENGINE_AUTO)
        //

        /// <summary>
        ///  Reads a network model <a href="https://onnx.ai/">ONNX</a>.
        /// </summary>
        /// <param name="onnxFile">
        /// path to the .onnx file with text description of the network architecture.
        /// </param>
        /// <param name="engine">
        /// select DNN engine to be used. ENGINE_AUTO (the default) resolves to ENGINE_OPENCV; ENGINE_ORT selects the ONNX Runtime wrapper (ONNX models only, requires WITH_ONNXRUNTIME=ON).
        ///          Please pay attention that the new DNN does not support non-CPU back-ends for now.
        /// </param>
        /// <returns>
        ///  Network object that ready to do forward, throw an exception in failure cases.
        /// </returns>
        public static Net readNetFromONNX(string onnxFile, int engine)
        {

            return new Net(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_readNetFromONNX_10(onnxFile, engine)));

        }

        /// <summary>
        ///  Reads a network model <a href="https://onnx.ai/">ONNX</a>.
        /// </summary>
        /// <param name="onnxFile">
        /// path to the .onnx file with text description of the network architecture.
        /// </param>
        /// <param name="engine">
        /// select DNN engine to be used. ENGINE_AUTO (the default) resolves to ENGINE_OPENCV; ENGINE_ORT selects the ONNX Runtime wrapper (ONNX models only, requires WITH_ONNXRUNTIME=ON).
        ///          Please pay attention that the new DNN does not support non-CPU back-ends for now.
        /// </param>
        /// <returns>
        ///  Network object that ready to do forward, throw an exception in failure cases.
        /// </returns>
        public static Net readNetFromONNX(string onnxFile)
        {

            return new Net(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_readNetFromONNX_11(onnxFile)));

        }

        //
        // C++:  Net cv::dnn::readNetFromONNX(String onnxFile, int engine, bool mapExternalData)
        //

        /// <summary>
        ///  Reads a network model <a href="https://onnx.ai/">ONNX</a>, optionally
        ///          memory-mapping the weights that are held in external data files.
        /// </summary>
        /// <param name="onnxFile">
        /// path to the .onnx file with text description of the network architecture.
        /// </param>
        /// <param name="engine">
        /// select DNN engine to be used, as in the overload above.
        /// </param>
        /// <param name="mapExternalData">
        /// true maps each initializer's byte range into the address space with
        ///          the platform's memory-mapping call rather than reading the bytes into memory:
        ///          CreateFileMapping() with MapViewOfFile() on Windows, mmap() on Linux, Android, macOS, iOS
        ///          and other Unix-like platforms. The pages are faulted in on demand, so the data files must
        ///          stay in place and unmodified for as long as the Net is alive; the overload above reads
        ///          them, so only a caller that passes true here takes on that requirement. A platform that
        ///          supplies no mapping of its own reads the data instead and reports that in the log, as does
        ///          a file the platform refuses to map. Where OpenCV is built without filesystem support, such
        ///          as Emscripten or WinRT, external data is not supported at all, with or without this flag.
        ///          OPENCV_DNN_ONNX_MMAP_EXTERNAL_DATA, an environment variable read once when the first model
        ///          is loaded, forces reading for every model when set to 0.
        /// </param>
        /// <returns>
        ///  Network object that ready to do forward, throw an exception in failure cases.
        /// </returns>
        public static Net readNetFromONNX(string onnxFile, int engine, bool mapExternalData)
        {

            return new Net(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_readNetFromONNX_12(onnxFile, engine, mapExternalData)));

        }

        //
        // C++:  Net cv::dnn::readNetFromONNX(vector_uchar buffer, int engine = ENGINE_AUTO)
        //

        /// <summary>
        ///  Reads a network model from <a href="https://onnx.ai/">ONNX</a>
        ///                 in-memory buffer.
        /// </summary>
        /// <param name="buffer">
        /// in-memory buffer that stores the ONNX model bytes.
        /// </param>
        /// <param name="engine">
        /// select DNN engine to be used. ENGINE_AUTO (the default) resolves to ENGINE_OPENCV; ENGINE_ORT selects the ONNX Runtime wrapper (ONNX models only, requires WITH_ONNXRUNTIME=ON).
        ///          Please pay attention that the new DNN does not support non-CPU back-ends for now.
        /// </param>
        /// <returns>
        ///  Network object that ready to do forward, throw an exception
        ///                in failure cases.
        /// </returns>
        public static Net readNetFromONNX(MatOfByte buffer, int engine)
        {
            buffer?.ThrowIfDisposed();
            Mat buffer_mat = buffer;
            return new Net(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_readNetFromONNX_13(buffer_mat._nativeObj, engine)));

        }

        /// <summary>
        ///  Reads a network model from <a href="https://onnx.ai/">ONNX</a>
        ///                 in-memory buffer.
        /// </summary>
        /// <param name="buffer">
        /// in-memory buffer that stores the ONNX model bytes.
        /// </param>
        /// <param name="engine">
        /// select DNN engine to be used. ENGINE_AUTO (the default) resolves to ENGINE_OPENCV; ENGINE_ORT selects the ONNX Runtime wrapper (ONNX models only, requires WITH_ONNXRUNTIME=ON).
        ///          Please pay attention that the new DNN does not support non-CPU back-ends for now.
        /// </param>
        /// <returns>
        ///  Network object that ready to do forward, throw an exception
        ///                in failure cases.
        /// </returns>
        public static Net readNetFromONNX(MatOfByte buffer)
        {
            buffer?.ThrowIfDisposed();
            Mat buffer_mat = buffer;
            return new Net(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_readNetFromONNX_14(buffer_mat._nativeObj)));

        }

        //
        // C++:  Mat cv::dnn::readTensorFromONNX(String path)
        //

        /// <summary>
        ///  Creates blob from .pb file.
        /// </summary>
        /// <param name="path">
        /// to the .pb file with input tensor.
        /// </param>
        /// <returns>
        ///  Mat.
        /// </returns>
        public static Mat readTensorFromONNX(string path)
        {

            return new Mat(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_readTensorFromONNX_10(path)));

        }

        //
        // C++:  Mat cv::dnn::blobFromImage(Mat image, double scalefactor = 1.0, Size size = Size(), Scalar mean = Scalar(), bool swapRB = false, bool crop = false, int ddepth = CV_32F, int interpolation = cv::INTER_LINEAR)
        //

        /// <summary>
        ///  Creates 4-dimensional blob from image. Optionally resizes and crops @p image from center,
        ///          subtract @p mean values, scales values by @p scalefactor, swap Blue and Red channels.
        /// </summary>
        /// <param name="image">
        /// input image (with 1-, 3- or 4-channels).
        /// </param>
        /// <param name="scalefactor">
        /// multiplier for @p images values.
        /// </param>
        /// <param name="size">
        /// spatial size for output image
        /// </param>
        /// <param name="mean">
        /// scalar with mean values which are subtracted from channels. Values are intended
        ///          to be in (mean-R, mean-G, mean-B) order if @p image has BGR ordering and @p swapRB is true.
        /// </param>
        /// <param name="swapRB">
        /// flag which indicates that swap first and last channels
        ///          in 3-channel image is necessary.
        /// </param>
        /// <param name="crop">
        /// flag which indicates whether image will be cropped after resize or not
        /// </param>
        /// <param name="ddepth">
        /// Depth of output blob. Choose CV_32F or CV_8U.
        /// </param>
        /// <param name="interpolation">
        /// resize interpolation mode. Default: INTER_LINEAR.
        ///          @details if @p crop is true, input image is resized so one side after resize is equal to corresponding
        ///          dimension in @p size and another one is equal or larger. Then, crop from the center is performed.
        ///          If @p crop is false, direct resize without cropping and preserving aspect ratio is performed.
        /// </param>
        /// <returns>
        ///  4-dimensional Mat with NCHW dimensions order.
        /// </returns>
        /// <remarks>
        ///         @note
        ///         The order and usage of `scalefactor` and `mean` are (input - mean) * scalefactor.
        /// </remarks>
        public static Mat blobFromImage(Mat image, double scalefactor, Size size, Scalar mean, bool swapRB, bool crop, int ddepth, int interpolation)
        {
            image?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_blobFromImage_10(image._nativeObj, scalefactor, size.width, size.height, mean.val[0], mean.val[1], mean.val[2], mean.val[3], swapRB, crop, ddepth, interpolation)));

        }

        /// <summary>
        ///  Creates 4-dimensional blob from image. Optionally resizes and crops @p image from center,
        ///          subtract @p mean values, scales values by @p scalefactor, swap Blue and Red channels.
        /// </summary>
        /// <param name="image">
        /// input image (with 1-, 3- or 4-channels).
        /// </param>
        /// <param name="scalefactor">
        /// multiplier for @p images values.
        /// </param>
        /// <param name="size">
        /// spatial size for output image
        /// </param>
        /// <param name="mean">
        /// scalar with mean values which are subtracted from channels. Values are intended
        ///          to be in (mean-R, mean-G, mean-B) order if @p image has BGR ordering and @p swapRB is true.
        /// </param>
        /// <param name="swapRB">
        /// flag which indicates that swap first and last channels
        ///          in 3-channel image is necessary.
        /// </param>
        /// <param name="crop">
        /// flag which indicates whether image will be cropped after resize or not
        /// </param>
        /// <param name="ddepth">
        /// Depth of output blob. Choose CV_32F or CV_8U.
        /// </param>
        /// <param name="interpolation">
        /// resize interpolation mode. Default: INTER_LINEAR.
        ///          @details if @p crop is true, input image is resized so one side after resize is equal to corresponding
        ///          dimension in @p size and another one is equal or larger. Then, crop from the center is performed.
        ///          If @p crop is false, direct resize without cropping and preserving aspect ratio is performed.
        /// </param>
        /// <returns>
        ///  4-dimensional Mat with NCHW dimensions order.
        /// </returns>
        /// <remarks>
        ///         @note
        ///         The order and usage of `scalefactor` and `mean` are (input - mean) * scalefactor.
        /// </remarks>
        public static Mat blobFromImage(Mat image, double scalefactor, Size size, Scalar mean, bool swapRB, bool crop, int ddepth)
        {
            image?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_blobFromImage_11(image._nativeObj, scalefactor, size.width, size.height, mean.val[0], mean.val[1], mean.val[2], mean.val[3], swapRB, crop, ddepth)));

        }

        /// <summary>
        ///  Creates 4-dimensional blob from image. Optionally resizes and crops @p image from center,
        ///          subtract @p mean values, scales values by @p scalefactor, swap Blue and Red channels.
        /// </summary>
        /// <param name="image">
        /// input image (with 1-, 3- or 4-channels).
        /// </param>
        /// <param name="scalefactor">
        /// multiplier for @p images values.
        /// </param>
        /// <param name="size">
        /// spatial size for output image
        /// </param>
        /// <param name="mean">
        /// scalar with mean values which are subtracted from channels. Values are intended
        ///          to be in (mean-R, mean-G, mean-B) order if @p image has BGR ordering and @p swapRB is true.
        /// </param>
        /// <param name="swapRB">
        /// flag which indicates that swap first and last channels
        ///          in 3-channel image is necessary.
        /// </param>
        /// <param name="crop">
        /// flag which indicates whether image will be cropped after resize or not
        /// </param>
        /// <param name="ddepth">
        /// Depth of output blob. Choose CV_32F or CV_8U.
        /// </param>
        /// <param name="interpolation">
        /// resize interpolation mode. Default: INTER_LINEAR.
        ///          @details if @p crop is true, input image is resized so one side after resize is equal to corresponding
        ///          dimension in @p size and another one is equal or larger. Then, crop from the center is performed.
        ///          If @p crop is false, direct resize without cropping and preserving aspect ratio is performed.
        /// </param>
        /// <returns>
        ///  4-dimensional Mat with NCHW dimensions order.
        /// </returns>
        /// <remarks>
        ///         @note
        ///         The order and usage of `scalefactor` and `mean` are (input - mean) * scalefactor.
        /// </remarks>
        public static Mat blobFromImage(Mat image, double scalefactor, Size size, Scalar mean, bool swapRB, bool crop)
        {
            image?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_blobFromImage_12(image._nativeObj, scalefactor, size.width, size.height, mean.val[0], mean.val[1], mean.val[2], mean.val[3], swapRB, crop)));

        }

        /// <summary>
        ///  Creates 4-dimensional blob from image. Optionally resizes and crops @p image from center,
        ///          subtract @p mean values, scales values by @p scalefactor, swap Blue and Red channels.
        /// </summary>
        /// <param name="image">
        /// input image (with 1-, 3- or 4-channels).
        /// </param>
        /// <param name="scalefactor">
        /// multiplier for @p images values.
        /// </param>
        /// <param name="size">
        /// spatial size for output image
        /// </param>
        /// <param name="mean">
        /// scalar with mean values which are subtracted from channels. Values are intended
        ///          to be in (mean-R, mean-G, mean-B) order if @p image has BGR ordering and @p swapRB is true.
        /// </param>
        /// <param name="swapRB">
        /// flag which indicates that swap first and last channels
        ///          in 3-channel image is necessary.
        /// </param>
        /// <param name="crop">
        /// flag which indicates whether image will be cropped after resize or not
        /// </param>
        /// <param name="ddepth">
        /// Depth of output blob. Choose CV_32F or CV_8U.
        /// </param>
        /// <param name="interpolation">
        /// resize interpolation mode. Default: INTER_LINEAR.
        ///          @details if @p crop is true, input image is resized so one side after resize is equal to corresponding
        ///          dimension in @p size and another one is equal or larger. Then, crop from the center is performed.
        ///          If @p crop is false, direct resize without cropping and preserving aspect ratio is performed.
        /// </param>
        /// <returns>
        ///  4-dimensional Mat with NCHW dimensions order.
        /// </returns>
        /// <remarks>
        ///         @note
        ///         The order and usage of `scalefactor` and `mean` are (input - mean) * scalefactor.
        /// </remarks>
        public static Mat blobFromImage(Mat image, double scalefactor, Size size, Scalar mean, bool swapRB)
        {
            image?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_blobFromImage_13(image._nativeObj, scalefactor, size.width, size.height, mean.val[0], mean.val[1], mean.val[2], mean.val[3], swapRB)));

        }

        /// <summary>
        ///  Creates 4-dimensional blob from image. Optionally resizes and crops @p image from center,
        ///          subtract @p mean values, scales values by @p scalefactor, swap Blue and Red channels.
        /// </summary>
        /// <param name="image">
        /// input image (with 1-, 3- or 4-channels).
        /// </param>
        /// <param name="scalefactor">
        /// multiplier for @p images values.
        /// </param>
        /// <param name="size">
        /// spatial size for output image
        /// </param>
        /// <param name="mean">
        /// scalar with mean values which are subtracted from channels. Values are intended
        ///          to be in (mean-R, mean-G, mean-B) order if @p image has BGR ordering and @p swapRB is true.
        /// </param>
        /// <param name="swapRB">
        /// flag which indicates that swap first and last channels
        ///          in 3-channel image is necessary.
        /// </param>
        /// <param name="crop">
        /// flag which indicates whether image will be cropped after resize or not
        /// </param>
        /// <param name="ddepth">
        /// Depth of output blob. Choose CV_32F or CV_8U.
        /// </param>
        /// <param name="interpolation">
        /// resize interpolation mode. Default: INTER_LINEAR.
        ///          @details if @p crop is true, input image is resized so one side after resize is equal to corresponding
        ///          dimension in @p size and another one is equal or larger. Then, crop from the center is performed.
        ///          If @p crop is false, direct resize without cropping and preserving aspect ratio is performed.
        /// </param>
        /// <returns>
        ///  4-dimensional Mat with NCHW dimensions order.
        /// </returns>
        /// <remarks>
        ///         @note
        ///         The order and usage of `scalefactor` and `mean` are (input - mean) * scalefactor.
        /// </remarks>
        public static Mat blobFromImage(Mat image, double scalefactor, Size size, Scalar mean)
        {
            image?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_blobFromImage_14(image._nativeObj, scalefactor, size.width, size.height, mean.val[0], mean.val[1], mean.val[2], mean.val[3])));

        }

        /// <summary>
        ///  Creates 4-dimensional blob from image. Optionally resizes and crops @p image from center,
        ///          subtract @p mean values, scales values by @p scalefactor, swap Blue and Red channels.
        /// </summary>
        /// <param name="image">
        /// input image (with 1-, 3- or 4-channels).
        /// </param>
        /// <param name="scalefactor">
        /// multiplier for @p images values.
        /// </param>
        /// <param name="size">
        /// spatial size for output image
        /// </param>
        /// <param name="mean">
        /// scalar with mean values which are subtracted from channels. Values are intended
        ///          to be in (mean-R, mean-G, mean-B) order if @p image has BGR ordering and @p swapRB is true.
        /// </param>
        /// <param name="swapRB">
        /// flag which indicates that swap first and last channels
        ///          in 3-channel image is necessary.
        /// </param>
        /// <param name="crop">
        /// flag which indicates whether image will be cropped after resize or not
        /// </param>
        /// <param name="ddepth">
        /// Depth of output blob. Choose CV_32F or CV_8U.
        /// </param>
        /// <param name="interpolation">
        /// resize interpolation mode. Default: INTER_LINEAR.
        ///          @details if @p crop is true, input image is resized so one side after resize is equal to corresponding
        ///          dimension in @p size and another one is equal or larger. Then, crop from the center is performed.
        ///          If @p crop is false, direct resize without cropping and preserving aspect ratio is performed.
        /// </param>
        /// <returns>
        ///  4-dimensional Mat with NCHW dimensions order.
        /// </returns>
        /// <remarks>
        ///         @note
        ///         The order and usage of `scalefactor` and `mean` are (input - mean) * scalefactor.
        /// </remarks>
        public static Mat blobFromImage(Mat image, double scalefactor, Size size)
        {
            image?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_blobFromImage_15(image._nativeObj, scalefactor, size.width, size.height)));

        }

        /// <summary>
        ///  Creates 4-dimensional blob from image. Optionally resizes and crops @p image from center,
        ///          subtract @p mean values, scales values by @p scalefactor, swap Blue and Red channels.
        /// </summary>
        /// <param name="image">
        /// input image (with 1-, 3- or 4-channels).
        /// </param>
        /// <param name="scalefactor">
        /// multiplier for @p images values.
        /// </param>
        /// <param name="size">
        /// spatial size for output image
        /// </param>
        /// <param name="mean">
        /// scalar with mean values which are subtracted from channels. Values are intended
        ///          to be in (mean-R, mean-G, mean-B) order if @p image has BGR ordering and @p swapRB is true.
        /// </param>
        /// <param name="swapRB">
        /// flag which indicates that swap first and last channels
        ///          in 3-channel image is necessary.
        /// </param>
        /// <param name="crop">
        /// flag which indicates whether image will be cropped after resize or not
        /// </param>
        /// <param name="ddepth">
        /// Depth of output blob. Choose CV_32F or CV_8U.
        /// </param>
        /// <param name="interpolation">
        /// resize interpolation mode. Default: INTER_LINEAR.
        ///          @details if @p crop is true, input image is resized so one side after resize is equal to corresponding
        ///          dimension in @p size and another one is equal or larger. Then, crop from the center is performed.
        ///          If @p crop is false, direct resize without cropping and preserving aspect ratio is performed.
        /// </param>
        /// <returns>
        ///  4-dimensional Mat with NCHW dimensions order.
        /// </returns>
        /// <remarks>
        ///         @note
        ///         The order and usage of `scalefactor` and `mean` are (input - mean) * scalefactor.
        /// </remarks>
        public static Mat blobFromImage(Mat image, double scalefactor)
        {
            image?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_blobFromImage_16(image._nativeObj, scalefactor)));

        }

        /// <summary>
        ///  Creates 4-dimensional blob from image. Optionally resizes and crops @p image from center,
        ///          subtract @p mean values, scales values by @p scalefactor, swap Blue and Red channels.
        /// </summary>
        /// <param name="image">
        /// input image (with 1-, 3- or 4-channels).
        /// </param>
        /// <param name="scalefactor">
        /// multiplier for @p images values.
        /// </param>
        /// <param name="size">
        /// spatial size for output image
        /// </param>
        /// <param name="mean">
        /// scalar with mean values which are subtracted from channels. Values are intended
        ///          to be in (mean-R, mean-G, mean-B) order if @p image has BGR ordering and @p swapRB is true.
        /// </param>
        /// <param name="swapRB">
        /// flag which indicates that swap first and last channels
        ///          in 3-channel image is necessary.
        /// </param>
        /// <param name="crop">
        /// flag which indicates whether image will be cropped after resize or not
        /// </param>
        /// <param name="ddepth">
        /// Depth of output blob. Choose CV_32F or CV_8U.
        /// </param>
        /// <param name="interpolation">
        /// resize interpolation mode. Default: INTER_LINEAR.
        ///          @details if @p crop is true, input image is resized so one side after resize is equal to corresponding
        ///          dimension in @p size and another one is equal or larger. Then, crop from the center is performed.
        ///          If @p crop is false, direct resize without cropping and preserving aspect ratio is performed.
        /// </param>
        /// <returns>
        ///  4-dimensional Mat with NCHW dimensions order.
        /// </returns>
        /// <remarks>
        ///         @note
        ///         The order and usage of `scalefactor` and `mean` are (input - mean) * scalefactor.
        /// </remarks>
        public static Mat blobFromImage(Mat image)
        {
            image?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_blobFromImage_17(image._nativeObj)));

        }

        //
        // C++:  Mat cv::dnn::blobFromImages(vector_Mat images, double scalefactor = 1.0, Size size = Size(), Scalar mean = Scalar(), bool swapRB = false, bool crop = false, int ddepth = CV_32F, int interpolation = cv::INTER_LINEAR)
        //

        /// <summary>
        ///  Creates 4-dimensional blob from series of images. Optionally resizes and
        ///          crops @p images from center, subtract @p mean values, scales values by @p scalefactor,
        ///          swap Blue and Red channels.
        /// </summary>
        /// <param name="images">
        /// input images (all with 1-, 3- or 4-channels).
        /// </param>
        /// <param name="size">
        /// spatial size for output image
        /// </param>
        /// <param name="mean">
        /// scalar with mean values which are subtracted from channels. Values are intended
        ///          to be in (mean-R, mean-G, mean-B) order if @p image has BGR ordering and @p swapRB is true.
        /// </param>
        /// <param name="scalefactor">
        /// multiplier for @p images values.
        /// </param>
        /// <param name="swapRB">
        /// flag which indicates that swap first and last channels
        ///          in 3-channel image is necessary.
        /// </param>
        /// <param name="crop">
        /// flag which indicates whether image will be cropped after resize or not
        /// </param>
        /// <param name="ddepth">
        /// Depth of output blob. Choose CV_32F or CV_8U.
        /// </param>
        /// <param name="interpolation">
        /// resize interpolation mode. Default: INTER_LINEAR.
        ///          @details if @p crop is true, input image is resized so one side after resize is equal to corresponding
        ///          dimension in @p size and another one is equal or larger. Then, crop from the center is performed.
        ///          If @p crop is false, direct resize without cropping and preserving aspect ratio is performed.
        /// </param>
        /// <returns>
        ///  4-dimensional Mat with NCHW dimensions order.
        /// </returns>
        /// <remarks>
        ///         @note
        ///         The order and usage of `scalefactor` and `mean` are (input - mean) * scalefactor.
        /// </remarks>
        public static Mat blobFromImages(List<Mat> images, double scalefactor, Size size, Scalar mean, bool swapRB, bool crop, int ddepth, int interpolation)
        {

            using Mat images_mat = Converters.vector_Mat_to_Mat(images);
            return new Mat(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_blobFromImages_10(images_mat._nativeObj, scalefactor, size.width, size.height, mean.val[0], mean.val[1], mean.val[2], mean.val[3], swapRB, crop, ddepth, interpolation)));

        }

        /// <summary>
        ///  Creates 4-dimensional blob from series of images. Optionally resizes and
        ///          crops @p images from center, subtract @p mean values, scales values by @p scalefactor,
        ///          swap Blue and Red channels.
        /// </summary>
        /// <param name="images">
        /// input images (all with 1-, 3- or 4-channels).
        /// </param>
        /// <param name="size">
        /// spatial size for output image
        /// </param>
        /// <param name="mean">
        /// scalar with mean values which are subtracted from channels. Values are intended
        ///          to be in (mean-R, mean-G, mean-B) order if @p image has BGR ordering and @p swapRB is true.
        /// </param>
        /// <param name="scalefactor">
        /// multiplier for @p images values.
        /// </param>
        /// <param name="swapRB">
        /// flag which indicates that swap first and last channels
        ///          in 3-channel image is necessary.
        /// </param>
        /// <param name="crop">
        /// flag which indicates whether image will be cropped after resize or not
        /// </param>
        /// <param name="ddepth">
        /// Depth of output blob. Choose CV_32F or CV_8U.
        /// </param>
        /// <param name="interpolation">
        /// resize interpolation mode. Default: INTER_LINEAR.
        ///          @details if @p crop is true, input image is resized so one side after resize is equal to corresponding
        ///          dimension in @p size and another one is equal or larger. Then, crop from the center is performed.
        ///          If @p crop is false, direct resize without cropping and preserving aspect ratio is performed.
        /// </param>
        /// <returns>
        ///  4-dimensional Mat with NCHW dimensions order.
        /// </returns>
        /// <remarks>
        ///         @note
        ///         The order and usage of `scalefactor` and `mean` are (input - mean) * scalefactor.
        /// </remarks>
        public static Mat blobFromImages(List<Mat> images, double scalefactor, Size size, Scalar mean, bool swapRB, bool crop, int ddepth)
        {

            using Mat images_mat = Converters.vector_Mat_to_Mat(images);
            return new Mat(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_blobFromImages_11(images_mat._nativeObj, scalefactor, size.width, size.height, mean.val[0], mean.val[1], mean.val[2], mean.val[3], swapRB, crop, ddepth)));

        }

        /// <summary>
        ///  Creates 4-dimensional blob from series of images. Optionally resizes and
        ///          crops @p images from center, subtract @p mean values, scales values by @p scalefactor,
        ///          swap Blue and Red channels.
        /// </summary>
        /// <param name="images">
        /// input images (all with 1-, 3- or 4-channels).
        /// </param>
        /// <param name="size">
        /// spatial size for output image
        /// </param>
        /// <param name="mean">
        /// scalar with mean values which are subtracted from channels. Values are intended
        ///          to be in (mean-R, mean-G, mean-B) order if @p image has BGR ordering and @p swapRB is true.
        /// </param>
        /// <param name="scalefactor">
        /// multiplier for @p images values.
        /// </param>
        /// <param name="swapRB">
        /// flag which indicates that swap first and last channels
        ///          in 3-channel image is necessary.
        /// </param>
        /// <param name="crop">
        /// flag which indicates whether image will be cropped after resize or not
        /// </param>
        /// <param name="ddepth">
        /// Depth of output blob. Choose CV_32F or CV_8U.
        /// </param>
        /// <param name="interpolation">
        /// resize interpolation mode. Default: INTER_LINEAR.
        ///          @details if @p crop is true, input image is resized so one side after resize is equal to corresponding
        ///          dimension in @p size and another one is equal or larger. Then, crop from the center is performed.
        ///          If @p crop is false, direct resize without cropping and preserving aspect ratio is performed.
        /// </param>
        /// <returns>
        ///  4-dimensional Mat with NCHW dimensions order.
        /// </returns>
        /// <remarks>
        ///         @note
        ///         The order and usage of `scalefactor` and `mean` are (input - mean) * scalefactor.
        /// </remarks>
        public static Mat blobFromImages(List<Mat> images, double scalefactor, Size size, Scalar mean, bool swapRB, bool crop)
        {

            using Mat images_mat = Converters.vector_Mat_to_Mat(images);
            return new Mat(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_blobFromImages_12(images_mat._nativeObj, scalefactor, size.width, size.height, mean.val[0], mean.val[1], mean.val[2], mean.val[3], swapRB, crop)));

        }

        /// <summary>
        ///  Creates 4-dimensional blob from series of images. Optionally resizes and
        ///          crops @p images from center, subtract @p mean values, scales values by @p scalefactor,
        ///          swap Blue and Red channels.
        /// </summary>
        /// <param name="images">
        /// input images (all with 1-, 3- or 4-channels).
        /// </param>
        /// <param name="size">
        /// spatial size for output image
        /// </param>
        /// <param name="mean">
        /// scalar with mean values which are subtracted from channels. Values are intended
        ///          to be in (mean-R, mean-G, mean-B) order if @p image has BGR ordering and @p swapRB is true.
        /// </param>
        /// <param name="scalefactor">
        /// multiplier for @p images values.
        /// </param>
        /// <param name="swapRB">
        /// flag which indicates that swap first and last channels
        ///          in 3-channel image is necessary.
        /// </param>
        /// <param name="crop">
        /// flag which indicates whether image will be cropped after resize or not
        /// </param>
        /// <param name="ddepth">
        /// Depth of output blob. Choose CV_32F or CV_8U.
        /// </param>
        /// <param name="interpolation">
        /// resize interpolation mode. Default: INTER_LINEAR.
        ///          @details if @p crop is true, input image is resized so one side after resize is equal to corresponding
        ///          dimension in @p size and another one is equal or larger. Then, crop from the center is performed.
        ///          If @p crop is false, direct resize without cropping and preserving aspect ratio is performed.
        /// </param>
        /// <returns>
        ///  4-dimensional Mat with NCHW dimensions order.
        /// </returns>
        /// <remarks>
        ///         @note
        ///         The order and usage of `scalefactor` and `mean` are (input - mean) * scalefactor.
        /// </remarks>
        public static Mat blobFromImages(List<Mat> images, double scalefactor, Size size, Scalar mean, bool swapRB)
        {

            using Mat images_mat = Converters.vector_Mat_to_Mat(images);
            return new Mat(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_blobFromImages_13(images_mat._nativeObj, scalefactor, size.width, size.height, mean.val[0], mean.val[1], mean.val[2], mean.val[3], swapRB)));

        }

        /// <summary>
        ///  Creates 4-dimensional blob from series of images. Optionally resizes and
        ///          crops @p images from center, subtract @p mean values, scales values by @p scalefactor,
        ///          swap Blue and Red channels.
        /// </summary>
        /// <param name="images">
        /// input images (all with 1-, 3- or 4-channels).
        /// </param>
        /// <param name="size">
        /// spatial size for output image
        /// </param>
        /// <param name="mean">
        /// scalar with mean values which are subtracted from channels. Values are intended
        ///          to be in (mean-R, mean-G, mean-B) order if @p image has BGR ordering and @p swapRB is true.
        /// </param>
        /// <param name="scalefactor">
        /// multiplier for @p images values.
        /// </param>
        /// <param name="swapRB">
        /// flag which indicates that swap first and last channels
        ///          in 3-channel image is necessary.
        /// </param>
        /// <param name="crop">
        /// flag which indicates whether image will be cropped after resize or not
        /// </param>
        /// <param name="ddepth">
        /// Depth of output blob. Choose CV_32F or CV_8U.
        /// </param>
        /// <param name="interpolation">
        /// resize interpolation mode. Default: INTER_LINEAR.
        ///          @details if @p crop is true, input image is resized so one side after resize is equal to corresponding
        ///          dimension in @p size and another one is equal or larger. Then, crop from the center is performed.
        ///          If @p crop is false, direct resize without cropping and preserving aspect ratio is performed.
        /// </param>
        /// <returns>
        ///  4-dimensional Mat with NCHW dimensions order.
        /// </returns>
        /// <remarks>
        ///         @note
        ///         The order and usage of `scalefactor` and `mean` are (input - mean) * scalefactor.
        /// </remarks>
        public static Mat blobFromImages(List<Mat> images, double scalefactor, Size size, Scalar mean)
        {

            using Mat images_mat = Converters.vector_Mat_to_Mat(images);
            return new Mat(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_blobFromImages_14(images_mat._nativeObj, scalefactor, size.width, size.height, mean.val[0], mean.val[1], mean.val[2], mean.val[3])));

        }

        /// <summary>
        ///  Creates 4-dimensional blob from series of images. Optionally resizes and
        ///          crops @p images from center, subtract @p mean values, scales values by @p scalefactor,
        ///          swap Blue and Red channels.
        /// </summary>
        /// <param name="images">
        /// input images (all with 1-, 3- or 4-channels).
        /// </param>
        /// <param name="size">
        /// spatial size for output image
        /// </param>
        /// <param name="mean">
        /// scalar with mean values which are subtracted from channels. Values are intended
        ///          to be in (mean-R, mean-G, mean-B) order if @p image has BGR ordering and @p swapRB is true.
        /// </param>
        /// <param name="scalefactor">
        /// multiplier for @p images values.
        /// </param>
        /// <param name="swapRB">
        /// flag which indicates that swap first and last channels
        ///          in 3-channel image is necessary.
        /// </param>
        /// <param name="crop">
        /// flag which indicates whether image will be cropped after resize or not
        /// </param>
        /// <param name="ddepth">
        /// Depth of output blob. Choose CV_32F or CV_8U.
        /// </param>
        /// <param name="interpolation">
        /// resize interpolation mode. Default: INTER_LINEAR.
        ///          @details if @p crop is true, input image is resized so one side after resize is equal to corresponding
        ///          dimension in @p size and another one is equal or larger. Then, crop from the center is performed.
        ///          If @p crop is false, direct resize without cropping and preserving aspect ratio is performed.
        /// </param>
        /// <returns>
        ///  4-dimensional Mat with NCHW dimensions order.
        /// </returns>
        /// <remarks>
        ///         @note
        ///         The order and usage of `scalefactor` and `mean` are (input - mean) * scalefactor.
        /// </remarks>
        public static Mat blobFromImages(List<Mat> images, double scalefactor, Size size)
        {

            using Mat images_mat = Converters.vector_Mat_to_Mat(images);
            return new Mat(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_blobFromImages_15(images_mat._nativeObj, scalefactor, size.width, size.height)));

        }

        /// <summary>
        ///  Creates 4-dimensional blob from series of images. Optionally resizes and
        ///          crops @p images from center, subtract @p mean values, scales values by @p scalefactor,
        ///          swap Blue and Red channels.
        /// </summary>
        /// <param name="images">
        /// input images (all with 1-, 3- or 4-channels).
        /// </param>
        /// <param name="size">
        /// spatial size for output image
        /// </param>
        /// <param name="mean">
        /// scalar with mean values which are subtracted from channels. Values are intended
        ///          to be in (mean-R, mean-G, mean-B) order if @p image has BGR ordering and @p swapRB is true.
        /// </param>
        /// <param name="scalefactor">
        /// multiplier for @p images values.
        /// </param>
        /// <param name="swapRB">
        /// flag which indicates that swap first and last channels
        ///          in 3-channel image is necessary.
        /// </param>
        /// <param name="crop">
        /// flag which indicates whether image will be cropped after resize or not
        /// </param>
        /// <param name="ddepth">
        /// Depth of output blob. Choose CV_32F or CV_8U.
        /// </param>
        /// <param name="interpolation">
        /// resize interpolation mode. Default: INTER_LINEAR.
        ///          @details if @p crop is true, input image is resized so one side after resize is equal to corresponding
        ///          dimension in @p size and another one is equal or larger. Then, crop from the center is performed.
        ///          If @p crop is false, direct resize without cropping and preserving aspect ratio is performed.
        /// </param>
        /// <returns>
        ///  4-dimensional Mat with NCHW dimensions order.
        /// </returns>
        /// <remarks>
        ///         @note
        ///         The order and usage of `scalefactor` and `mean` are (input - mean) * scalefactor.
        /// </remarks>
        public static Mat blobFromImages(List<Mat> images, double scalefactor)
        {

            using Mat images_mat = Converters.vector_Mat_to_Mat(images);
            return new Mat(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_blobFromImages_16(images_mat._nativeObj, scalefactor)));

        }

        /// <summary>
        ///  Creates 4-dimensional blob from series of images. Optionally resizes and
        ///          crops @p images from center, subtract @p mean values, scales values by @p scalefactor,
        ///          swap Blue and Red channels.
        /// </summary>
        /// <param name="images">
        /// input images (all with 1-, 3- or 4-channels).
        /// </param>
        /// <param name="size">
        /// spatial size for output image
        /// </param>
        /// <param name="mean">
        /// scalar with mean values which are subtracted from channels. Values are intended
        ///          to be in (mean-R, mean-G, mean-B) order if @p image has BGR ordering and @p swapRB is true.
        /// </param>
        /// <param name="scalefactor">
        /// multiplier for @p images values.
        /// </param>
        /// <param name="swapRB">
        /// flag which indicates that swap first and last channels
        ///          in 3-channel image is necessary.
        /// </param>
        /// <param name="crop">
        /// flag which indicates whether image will be cropped after resize or not
        /// </param>
        /// <param name="ddepth">
        /// Depth of output blob. Choose CV_32F or CV_8U.
        /// </param>
        /// <param name="interpolation">
        /// resize interpolation mode. Default: INTER_LINEAR.
        ///          @details if @p crop is true, input image is resized so one side after resize is equal to corresponding
        ///          dimension in @p size and another one is equal or larger. Then, crop from the center is performed.
        ///          If @p crop is false, direct resize without cropping and preserving aspect ratio is performed.
        /// </param>
        /// <returns>
        ///  4-dimensional Mat with NCHW dimensions order.
        /// </returns>
        /// <remarks>
        ///         @note
        ///         The order and usage of `scalefactor` and `mean` are (input - mean) * scalefactor.
        /// </remarks>
        public static Mat blobFromImages(List<Mat> images)
        {

            using Mat images_mat = Converters.vector_Mat_to_Mat(images);
            return new Mat(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_blobFromImages_17(images_mat._nativeObj)));

        }

        //
        // C++:  Mat cv::dnn::blobFromImageWithParams(Mat image, Image2BlobParams param = Image2BlobParams())
        //

        /// <summary>
        ///  Creates 4-dimensional blob from image with given params.
        /// </summary>
        /// <remarks>
        ///          @details This function is an extension of @ref blobFromImage to meet more image preprocess needs.
        ///          Given input image and preprocessing parameters, and function outputs the blob.
        /// </remarks>
        /// <param name="image">
        /// input image (all with 1-, 3- or 4-channels).
        /// </param>
        /// <param name="param">
        /// struct of Image2BlobParams, contains all parameters needed by processing of image to blob.
        /// </param>
        /// <returns>
        ///  4-dimensional Mat.
        /// </returns>
        public static Mat blobFromImageWithParams(Mat image, Image2BlobParams param)
        {
            image?.ThrowIfDisposed();
            param?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_blobFromImageWithParams_10(image._nativeObj, param.getNativeObjAddr())));

        }

        /// <summary>
        ///  Creates 4-dimensional blob from image with given params.
        /// </summary>
        /// <remarks>
        ///          @details This function is an extension of @ref blobFromImage to meet more image preprocess needs.
        ///          Given input image and preprocessing parameters, and function outputs the blob.
        /// </remarks>
        /// <param name="image">
        /// input image (all with 1-, 3- or 4-channels).
        /// </param>
        /// <param name="param">
        /// struct of Image2BlobParams, contains all parameters needed by processing of image to blob.
        /// </param>
        /// <returns>
        ///  4-dimensional Mat.
        /// </returns>
        public static Mat blobFromImageWithParams(Mat image)
        {
            image?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_blobFromImageWithParams_11(image._nativeObj)));

        }

        //
        // C++:  void cv::dnn::blobFromImageWithParams(Mat image, Mat& blob, Image2BlobParams param = Image2BlobParams())
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static void blobFromImageWithParams(Mat image, Mat blob, Image2BlobParams param)
        {
            image?.ThrowIfDisposed();
            blob?.ThrowIfDisposed();
            param?.ThrowIfDisposed();

            dnn_Dnn_blobFromImageWithParams_12(image._nativeObj, blob._nativeObj, param.getNativeObjAddr());

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static void blobFromImageWithParams(Mat image, Mat blob)
        {
            image?.ThrowIfDisposed();
            blob?.ThrowIfDisposed();

            dnn_Dnn_blobFromImageWithParams_13(image._nativeObj, blob._nativeObj);

        }

        //
        // C++:  Mat cv::dnn::blobFromImagesWithParams(vector_Mat images, Image2BlobParams param = Image2BlobParams())
        //

        /// <summary>
        ///  Creates 4-dimensional blob from series of images with given params.
        /// </summary>
        /// <remarks>
        ///          @details This function is an extension of @ref blobFromImages to meet more image preprocess needs.
        ///          Given input image and preprocessing parameters, and function outputs the blob.
        /// </remarks>
        /// <param name="images">
        /// input image (all with 1-, 3- or 4-channels).
        /// </param>
        /// <param name="param">
        /// struct of Image2BlobParams, contains all parameters needed by processing of image to blob.
        /// </param>
        /// <returns>
        ///  4-dimensional Mat.
        /// </returns>
        public static Mat blobFromImagesWithParams(List<Mat> images, Image2BlobParams param)
        {
            param?.ThrowIfDisposed();
            using Mat images_mat = Converters.vector_Mat_to_Mat(images);
            return new Mat(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_blobFromImagesWithParams_10(images_mat._nativeObj, param.getNativeObjAddr())));

        }

        /// <summary>
        ///  Creates 4-dimensional blob from series of images with given params.
        /// </summary>
        /// <remarks>
        ///          @details This function is an extension of @ref blobFromImages to meet more image preprocess needs.
        ///          Given input image and preprocessing parameters, and function outputs the blob.
        /// </remarks>
        /// <param name="images">
        /// input image (all with 1-, 3- or 4-channels).
        /// </param>
        /// <param name="param">
        /// struct of Image2BlobParams, contains all parameters needed by processing of image to blob.
        /// </param>
        /// <returns>
        ///  4-dimensional Mat.
        /// </returns>
        public static Mat blobFromImagesWithParams(List<Mat> images)
        {

            using Mat images_mat = Converters.vector_Mat_to_Mat(images);
            return new Mat(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_blobFromImagesWithParams_11(images_mat._nativeObj)));

        }

        //
        // C++:  void cv::dnn::blobFromImagesWithParams(vector_Mat images, Mat& blob, Image2BlobParams param = Image2BlobParams())
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static void blobFromImagesWithParams(List<Mat> images, Mat blob, Image2BlobParams param)
        {
            blob?.ThrowIfDisposed();
            param?.ThrowIfDisposed();
            using Mat images_mat = Converters.vector_Mat_to_Mat(images);
            dnn_Dnn_blobFromImagesWithParams_12(images_mat._nativeObj, blob._nativeObj, param.getNativeObjAddr());

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static void blobFromImagesWithParams(List<Mat> images, Mat blob)
        {
            blob?.ThrowIfDisposed();
            using Mat images_mat = Converters.vector_Mat_to_Mat(images);
            dnn_Dnn_blobFromImagesWithParams_13(images_mat._nativeObj, blob._nativeObj);

        }

        //
        // C++:  void cv::dnn::imagesFromBlob(Mat blob_, vector_Mat& images_)
        //

        /// <summary>
        ///  Parse a 4D blob and output the images it contains as 2D arrays through a simpler data structure
        ///          (std::vector&lt;cv::Mat&gt;).
        /// </summary>
        /// <param name="blob_">
        /// 4 dimensional array (images, channels, height, width) in floating point precision (CV_32F) from
        ///          which you would like to extract the images.
        /// </param>
        /// <param name="images_">
        /// array of 2D Mat containing the images extracted from the blob in floating point precision
        ///          (CV_32F). They are non normalized neither mean added. The number of returned images equals the first dimension
        ///          of the blob (batch size). Every image has a number of channels equals to the second dimension of the blob (depth).
        /// </param>
        public static void imagesFromBlob(Mat blob_, List<Mat> images_)
        {
            blob_?.ThrowIfDisposed();
            using Mat images__mat = new Mat();
            dnn_Dnn_imagesFromBlob_10(blob_._nativeObj, images__mat._nativeObj);
            Converters.Mat_to_vector_Mat(images__mat, images_);

        }

        //
        // C++:  void cv::dnn::NMSBoxes(vector_Rect2d bboxes, vector_float scores, float score_threshold, float nms_threshold, vector_int& indices, float eta = 1.f, int top_k = 0)
        //

        /// <summary>
        ///  Performs non maximum suppression given boxes and corresponding scores.
        /// </summary>
        /// <param name="bboxes">
        /// a set of bounding boxes to apply NMS.
        /// </param>
        /// <param name="scores">
        /// a set of corresponding confidences.
        /// </param>
        /// <param name="score_threshold">
        /// a threshold used to filter boxes by score.
        /// </param>
        /// <param name="nms_threshold">
        /// a threshold used in non maximum suppression.
        /// </param>
        /// <param name="indices">
        /// the kept indices of bboxes after NMS.
        /// </param>
        /// <param name="eta">
        /// a coefficient in adaptive threshold formula: \f$nms\_threshold_{i+1}=eta\cdot nms\_threshold_i\f$.
        /// </param>
        /// <param name="top_k">
        /// if `>0`, keep at most @p top_k picked indices.
        /// </param>
        public static void NMSBoxes(MatOfRect2d bboxes, MatOfFloat scores, float score_threshold, float nms_threshold, MatOfInt indices, float eta, int top_k)
        {
            bboxes?.ThrowIfDisposed();
            scores?.ThrowIfDisposed();
            indices?.ThrowIfDisposed();
            Mat bboxes_mat = bboxes;
            Mat scores_mat = scores;
            Mat indices_mat = indices;
            dnn_Dnn_NMSBoxes_10(bboxes_mat._nativeObj, scores_mat._nativeObj, score_threshold, nms_threshold, indices_mat._nativeObj, eta, top_k);

        }

        /// <summary>
        ///  Performs non maximum suppression given boxes and corresponding scores.
        /// </summary>
        /// <param name="bboxes">
        /// a set of bounding boxes to apply NMS.
        /// </param>
        /// <param name="scores">
        /// a set of corresponding confidences.
        /// </param>
        /// <param name="score_threshold">
        /// a threshold used to filter boxes by score.
        /// </param>
        /// <param name="nms_threshold">
        /// a threshold used in non maximum suppression.
        /// </param>
        /// <param name="indices">
        /// the kept indices of bboxes after NMS.
        /// </param>
        /// <param name="eta">
        /// a coefficient in adaptive threshold formula: \f$nms\_threshold_{i+1}=eta\cdot nms\_threshold_i\f$.
        /// </param>
        /// <param name="top_k">
        /// if `>0`, keep at most @p top_k picked indices.
        /// </param>
        public static void NMSBoxes(MatOfRect2d bboxes, MatOfFloat scores, float score_threshold, float nms_threshold, MatOfInt indices, float eta)
        {
            bboxes?.ThrowIfDisposed();
            scores?.ThrowIfDisposed();
            indices?.ThrowIfDisposed();
            Mat bboxes_mat = bboxes;
            Mat scores_mat = scores;
            Mat indices_mat = indices;
            dnn_Dnn_NMSBoxes_11(bboxes_mat._nativeObj, scores_mat._nativeObj, score_threshold, nms_threshold, indices_mat._nativeObj, eta);

        }

        /// <summary>
        ///  Performs non maximum suppression given boxes and corresponding scores.
        /// </summary>
        /// <param name="bboxes">
        /// a set of bounding boxes to apply NMS.
        /// </param>
        /// <param name="scores">
        /// a set of corresponding confidences.
        /// </param>
        /// <param name="score_threshold">
        /// a threshold used to filter boxes by score.
        /// </param>
        /// <param name="nms_threshold">
        /// a threshold used in non maximum suppression.
        /// </param>
        /// <param name="indices">
        /// the kept indices of bboxes after NMS.
        /// </param>
        /// <param name="eta">
        /// a coefficient in adaptive threshold formula: \f$nms\_threshold_{i+1}=eta\cdot nms\_threshold_i\f$.
        /// </param>
        /// <param name="top_k">
        /// if `>0`, keep at most @p top_k picked indices.
        /// </param>
        public static void NMSBoxes(MatOfRect2d bboxes, MatOfFloat scores, float score_threshold, float nms_threshold, MatOfInt indices)
        {
            bboxes?.ThrowIfDisposed();
            scores?.ThrowIfDisposed();
            indices?.ThrowIfDisposed();
            Mat bboxes_mat = bboxes;
            Mat scores_mat = scores;
            Mat indices_mat = indices;
            dnn_Dnn_NMSBoxes_12(bboxes_mat._nativeObj, scores_mat._nativeObj, score_threshold, nms_threshold, indices_mat._nativeObj);

        }

        //
        // C++:  void cv::dnn::NMSBoxes(vector_RotatedRect bboxes, vector_float scores, float score_threshold, float nms_threshold, vector_int& indices, float eta = 1.f, int top_k = 0)
        //

        public static void NMSBoxesRotated(MatOfRotatedRect bboxes, MatOfFloat scores, float score_threshold, float nms_threshold, MatOfInt indices, float eta, int top_k)
        {
            bboxes?.ThrowIfDisposed();
            scores?.ThrowIfDisposed();
            indices?.ThrowIfDisposed();
            Mat bboxes_mat = bboxes;
            Mat scores_mat = scores;
            Mat indices_mat = indices;
            dnn_Dnn_NMSBoxesRotated_10(bboxes_mat._nativeObj, scores_mat._nativeObj, score_threshold, nms_threshold, indices_mat._nativeObj, eta, top_k);

        }

        public static void NMSBoxesRotated(MatOfRotatedRect bboxes, MatOfFloat scores, float score_threshold, float nms_threshold, MatOfInt indices, float eta)
        {
            bboxes?.ThrowIfDisposed();
            scores?.ThrowIfDisposed();
            indices?.ThrowIfDisposed();
            Mat bboxes_mat = bboxes;
            Mat scores_mat = scores;
            Mat indices_mat = indices;
            dnn_Dnn_NMSBoxesRotated_11(bboxes_mat._nativeObj, scores_mat._nativeObj, score_threshold, nms_threshold, indices_mat._nativeObj, eta);

        }

        public static void NMSBoxesRotated(MatOfRotatedRect bboxes, MatOfFloat scores, float score_threshold, float nms_threshold, MatOfInt indices)
        {
            bboxes?.ThrowIfDisposed();
            scores?.ThrowIfDisposed();
            indices?.ThrowIfDisposed();
            Mat bboxes_mat = bboxes;
            Mat scores_mat = scores;
            Mat indices_mat = indices;
            dnn_Dnn_NMSBoxesRotated_12(bboxes_mat._nativeObj, scores_mat._nativeObj, score_threshold, nms_threshold, indices_mat._nativeObj);

        }

        //
        // C++:  void cv::dnn::NMSBoxesBatched(vector_Rect2d bboxes, vector_float scores, vector_int class_ids, float score_threshold, float nms_threshold, vector_int& indices, float eta = 1.f, int top_k = 0)
        //

        /// <summary>
        ///  Performs batched non maximum suppression on given boxes and corresponding scores across different classes.
        /// </summary>
        /// <param name="bboxes">
        /// a set of bounding boxes to apply NMS.
        /// </param>
        /// <param name="scores">
        /// a set of corresponding confidences.
        /// </param>
        /// <param name="class_ids">
        /// a set of corresponding class ids. Ids are integer and usually start from 0.
        /// </param>
        /// <param name="score_threshold">
        /// a threshold used to filter boxes by score.
        /// </param>
        /// <param name="nms_threshold">
        /// a threshold used in non maximum suppression.
        /// </param>
        /// <param name="indices">
        /// the kept indices of bboxes after NMS.
        /// </param>
        /// <param name="eta">
        /// a coefficient in adaptive threshold formula: \f$nms\_threshold_{i+1}=eta\cdot nms\_threshold_i\f$.
        /// </param>
        /// <param name="top_k">
        /// if `>0`, keep at most @p top_k picked indices.
        /// </param>
        public static void NMSBoxesBatched(MatOfRect2d bboxes, MatOfFloat scores, MatOfInt class_ids, float score_threshold, float nms_threshold, MatOfInt indices, float eta, int top_k)
        {
            bboxes?.ThrowIfDisposed();
            scores?.ThrowIfDisposed();
            class_ids?.ThrowIfDisposed();
            indices?.ThrowIfDisposed();
            Mat bboxes_mat = bboxes;
            Mat scores_mat = scores;
            Mat class_ids_mat = class_ids;
            Mat indices_mat = indices;
            dnn_Dnn_NMSBoxesBatched_10(bboxes_mat._nativeObj, scores_mat._nativeObj, class_ids_mat._nativeObj, score_threshold, nms_threshold, indices_mat._nativeObj, eta, top_k);

        }

        /// <summary>
        ///  Performs batched non maximum suppression on given boxes and corresponding scores across different classes.
        /// </summary>
        /// <param name="bboxes">
        /// a set of bounding boxes to apply NMS.
        /// </param>
        /// <param name="scores">
        /// a set of corresponding confidences.
        /// </param>
        /// <param name="class_ids">
        /// a set of corresponding class ids. Ids are integer and usually start from 0.
        /// </param>
        /// <param name="score_threshold">
        /// a threshold used to filter boxes by score.
        /// </param>
        /// <param name="nms_threshold">
        /// a threshold used in non maximum suppression.
        /// </param>
        /// <param name="indices">
        /// the kept indices of bboxes after NMS.
        /// </param>
        /// <param name="eta">
        /// a coefficient in adaptive threshold formula: \f$nms\_threshold_{i+1}=eta\cdot nms\_threshold_i\f$.
        /// </param>
        /// <param name="top_k">
        /// if `>0`, keep at most @p top_k picked indices.
        /// </param>
        public static void NMSBoxesBatched(MatOfRect2d bboxes, MatOfFloat scores, MatOfInt class_ids, float score_threshold, float nms_threshold, MatOfInt indices, float eta)
        {
            bboxes?.ThrowIfDisposed();
            scores?.ThrowIfDisposed();
            class_ids?.ThrowIfDisposed();
            indices?.ThrowIfDisposed();
            Mat bboxes_mat = bboxes;
            Mat scores_mat = scores;
            Mat class_ids_mat = class_ids;
            Mat indices_mat = indices;
            dnn_Dnn_NMSBoxesBatched_11(bboxes_mat._nativeObj, scores_mat._nativeObj, class_ids_mat._nativeObj, score_threshold, nms_threshold, indices_mat._nativeObj, eta);

        }

        /// <summary>
        ///  Performs batched non maximum suppression on given boxes and corresponding scores across different classes.
        /// </summary>
        /// <param name="bboxes">
        /// a set of bounding boxes to apply NMS.
        /// </param>
        /// <param name="scores">
        /// a set of corresponding confidences.
        /// </param>
        /// <param name="class_ids">
        /// a set of corresponding class ids. Ids are integer and usually start from 0.
        /// </param>
        /// <param name="score_threshold">
        /// a threshold used to filter boxes by score.
        /// </param>
        /// <param name="nms_threshold">
        /// a threshold used in non maximum suppression.
        /// </param>
        /// <param name="indices">
        /// the kept indices of bboxes after NMS.
        /// </param>
        /// <param name="eta">
        /// a coefficient in adaptive threshold formula: \f$nms\_threshold_{i+1}=eta\cdot nms\_threshold_i\f$.
        /// </param>
        /// <param name="top_k">
        /// if `>0`, keep at most @p top_k picked indices.
        /// </param>
        public static void NMSBoxesBatched(MatOfRect2d bboxes, MatOfFloat scores, MatOfInt class_ids, float score_threshold, float nms_threshold, MatOfInt indices)
        {
            bboxes?.ThrowIfDisposed();
            scores?.ThrowIfDisposed();
            class_ids?.ThrowIfDisposed();
            indices?.ThrowIfDisposed();
            Mat bboxes_mat = bboxes;
            Mat scores_mat = scores;
            Mat class_ids_mat = class_ids;
            Mat indices_mat = indices;
            dnn_Dnn_NMSBoxesBatched_12(bboxes_mat._nativeObj, scores_mat._nativeObj, class_ids_mat._nativeObj, score_threshold, nms_threshold, indices_mat._nativeObj);

        }

        //
        // C++:  void cv::dnn::softNMSBoxes(vector_Rect bboxes, vector_float scores, vector_float& updated_scores, float score_threshold, float nms_threshold, vector_int& indices, size_t top_k = 0, float sigma = 0.5, SoftNMSMethod method = SoftNMSMethod::SOFTNMS_GAUSSIAN)
        //

        /// <summary>
        ///  Performs soft non maximum suppression given boxes and corresponding scores.
        ///         Reference: https://arxiv.org/abs/1704.04503
        /// </summary>
        /// <param name="bboxes">
        /// a set of bounding boxes to apply Soft NMS.
        /// </param>
        /// <param name="scores">
        /// a set of corresponding confidences.
        /// </param>
        /// <param name="updated_scores">
        /// a set of corresponding updated confidences.
        /// </param>
        /// <param name="score_threshold">
        /// a threshold used to filter boxes by score.
        /// </param>
        /// <param name="nms_threshold">
        /// a threshold used in non maximum suppression.
        /// </param>
        /// <param name="indices">
        /// the kept indices of bboxes after NMS.
        /// </param>
        /// <param name="top_k">
        /// keep at most @p top_k picked indices.
        /// </param>
        /// <param name="sigma">
        /// parameter of Gaussian weighting.
        /// </param>
        /// <param name="method">
        /// Gaussian or linear.
        ///         @see SoftNMSMethod
        /// </param>
        public static void softNMSBoxes(MatOfRect bboxes, MatOfFloat scores, MatOfFloat updated_scores, float score_threshold, float nms_threshold, MatOfInt indices, long top_k, float sigma)
        {
            bboxes?.ThrowIfDisposed();
            scores?.ThrowIfDisposed();
            updated_scores?.ThrowIfDisposed();
            indices?.ThrowIfDisposed();
            Mat bboxes_mat = bboxes;
            Mat scores_mat = scores;
            Mat updated_scores_mat = updated_scores;
            Mat indices_mat = indices;
            dnn_Dnn_softNMSBoxes_10(bboxes_mat._nativeObj, scores_mat._nativeObj, updated_scores_mat._nativeObj, score_threshold, nms_threshold, indices_mat._nativeObj, top_k, sigma);

        }

        /// <summary>
        ///  Performs soft non maximum suppression given boxes and corresponding scores.
        ///         Reference: https://arxiv.org/abs/1704.04503
        /// </summary>
        /// <param name="bboxes">
        /// a set of bounding boxes to apply Soft NMS.
        /// </param>
        /// <param name="scores">
        /// a set of corresponding confidences.
        /// </param>
        /// <param name="updated_scores">
        /// a set of corresponding updated confidences.
        /// </param>
        /// <param name="score_threshold">
        /// a threshold used to filter boxes by score.
        /// </param>
        /// <param name="nms_threshold">
        /// a threshold used in non maximum suppression.
        /// </param>
        /// <param name="indices">
        /// the kept indices of bboxes after NMS.
        /// </param>
        /// <param name="top_k">
        /// keep at most @p top_k picked indices.
        /// </param>
        /// <param name="sigma">
        /// parameter of Gaussian weighting.
        /// </param>
        /// <param name="method">
        /// Gaussian or linear.
        ///         @see SoftNMSMethod
        /// </param>
        public static void softNMSBoxes(MatOfRect bboxes, MatOfFloat scores, MatOfFloat updated_scores, float score_threshold, float nms_threshold, MatOfInt indices, long top_k)
        {
            bboxes?.ThrowIfDisposed();
            scores?.ThrowIfDisposed();
            updated_scores?.ThrowIfDisposed();
            indices?.ThrowIfDisposed();
            Mat bboxes_mat = bboxes;
            Mat scores_mat = scores;
            Mat updated_scores_mat = updated_scores;
            Mat indices_mat = indices;
            dnn_Dnn_softNMSBoxes_12(bboxes_mat._nativeObj, scores_mat._nativeObj, updated_scores_mat._nativeObj, score_threshold, nms_threshold, indices_mat._nativeObj, top_k);

        }

        /// <summary>
        ///  Performs soft non maximum suppression given boxes and corresponding scores.
        ///         Reference: https://arxiv.org/abs/1704.04503
        /// </summary>
        /// <param name="bboxes">
        /// a set of bounding boxes to apply Soft NMS.
        /// </param>
        /// <param name="scores">
        /// a set of corresponding confidences.
        /// </param>
        /// <param name="updated_scores">
        /// a set of corresponding updated confidences.
        /// </param>
        /// <param name="score_threshold">
        /// a threshold used to filter boxes by score.
        /// </param>
        /// <param name="nms_threshold">
        /// a threshold used in non maximum suppression.
        /// </param>
        /// <param name="indices">
        /// the kept indices of bboxes after NMS.
        /// </param>
        /// <param name="top_k">
        /// keep at most @p top_k picked indices.
        /// </param>
        /// <param name="sigma">
        /// parameter of Gaussian weighting.
        /// </param>
        /// <param name="method">
        /// Gaussian or linear.
        ///         @see SoftNMSMethod
        /// </param>
        public static void softNMSBoxes(MatOfRect bboxes, MatOfFloat scores, MatOfFloat updated_scores, float score_threshold, float nms_threshold, MatOfInt indices)
        {
            bboxes?.ThrowIfDisposed();
            scores?.ThrowIfDisposed();
            updated_scores?.ThrowIfDisposed();
            indices?.ThrowIfDisposed();
            Mat bboxes_mat = bboxes;
            Mat scores_mat = scores;
            Mat updated_scores_mat = updated_scores;
            Mat indices_mat = indices;
            dnn_Dnn_softNMSBoxes_13(bboxes_mat._nativeObj, scores_mat._nativeObj, updated_scores_mat._nativeObj, score_threshold, nms_threshold, indices_mat._nativeObj);

        }

        //
        // C++:  String cv::dnn::getInferenceEngineBackendType()
        //

        /// <summary>
        ///  Returns Inference Engine internal backend API.
        /// </summary>
        /// <remarks>
        ///     See values of `CV_DNN_BACKEND_INFERENCE_ENGINE_*` macros.
        ///    
        ///     `OPENCV_DNN_BACKEND_INFERENCE_ENGINE_TYPE` runtime parameter (environment variable) is ignored since 4.6.0.
        ///    
        ///     @deprecated
        /// </remarks>
        [Obsolete("This method is deprecated.")]
        public static string getInferenceEngineBackendType()
        {

            IntPtr strPtr = DisposableObject.ThrowIfNullIntPtr(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_getInferenceEngineBackendType_10()));
            string retVal = Marshal.PtrToStringAnsi(strPtr);
            InternalUtils.FreeStringCopy(strPtr);

            return retVal;
        }

        //
        // C++:  String cv::dnn::setInferenceEngineBackendType(String newBackendType)
        //

        /// <summary>
        ///  Specify Inference Engine internal backend API.
        /// </summary>
        /// <remarks>
        ///     See values of `CV_DNN_BACKEND_INFERENCE_ENGINE_*` macros.
        /// </remarks>
        /// <returns>
        ///  previous value of internal backend API
        /// </returns>
        /// <remarks>
        ///     @deprecated
        /// </remarks>
        [Obsolete("This method is deprecated.")]
        public static string setInferenceEngineBackendType(string newBackendType)
        {

            IntPtr strPtr = DisposableObject.ThrowIfNullIntPtr(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_setInferenceEngineBackendType_10(newBackendType)));
            string retVal = Marshal.PtrToStringAnsi(strPtr);
            InternalUtils.FreeStringCopy(strPtr);

            return retVal;
        }

        //
        // C++:  void cv::dnn::resetMyriadDevice()
        //

        /// <summary>
        ///  Release a Myriad device (binded by OpenCV).
        /// </summary>
        /// <remarks>
        ///     Single Myriad device cannot be shared across multiple processes which uses
        ///     Inference Engine's Myriad plugin.
        /// </remarks>
        public static void resetMyriadDevice()
        {

            dnn_Dnn_resetMyriadDevice_10();

        }

        //
        // C++:  String cv::dnn::getInferenceEngineVPUType()
        //

        /// <summary>
        ///  Returns Inference Engine VPU type.
        /// </summary>
        /// <remarks>
        ///     See values of `CV_DNN_INFERENCE_ENGINE_VPU_TYPE_*` macros.
        /// </remarks>
        public static string getInferenceEngineVPUType()
        {

            IntPtr strPtr = DisposableObject.ThrowIfNullIntPtr(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_getInferenceEngineVPUType_10()));
            string retVal = Marshal.PtrToStringAnsi(strPtr);
            InternalUtils.FreeStringCopy(strPtr);

            return retVal;
        }

        //
        // C++:  String cv::dnn::getInferenceEngineCPUType()
        //

        /// <summary>
        ///  Returns Inference Engine CPU type.
        /// </summary>
        /// <remarks>
        ///     Specify OpenVINO plugin: CPU or ARM.
        /// </remarks>
        public static string getInferenceEngineCPUType()
        {

            IntPtr strPtr = DisposableObject.ThrowIfNullIntPtr(DisposableObject.ThrowIfNullIntPtr(dnn_Dnn_getInferenceEngineCPUType_10()));
            string retVal = Marshal.PtrToStringAnsi(strPtr);
            InternalUtils.FreeStringCopy(strPtr);

            return retVal;
        }

        //
        // C++:  void cv::dnn::releaseHDDLPlugin()
        //

        /// <summary>
        ///  Release a HDDL plugin.
        /// </summary>
        public static void releaseHDDLPlugin()
        {

            dnn_Dnn_releaseHDDLPlugin_10();

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:  vector_Target cv::dnn::getAvailableTargets(dnn_Backend be)
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_getAvailableTargets_10(int be);

        // C++:  Net cv::dnn::readNetFromTFLite(String model, int engine = ENGINE_AUTO)
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_readNetFromTFLite_10(string model, int engine);
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_readNetFromTFLite_11(string model);

        // C++:  Net cv::dnn::readNetFromTFLite(vector_uchar bufferModel, int engine = ENGINE_AUTO)
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_readNetFromTFLite_12(IntPtr bufferModel_mat_nativeObj, int engine);
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_readNetFromTFLite_13(IntPtr bufferModel_mat_nativeObj);

        // C++:  Net cv::dnn::readNet(String model, String config = "", String framework = "", int engine = ENGINE_AUTO)
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_readNet_10(string model, string config, string framework, int engine);
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_readNet_11(string model, string config, string framework);
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_readNet_12(string model, string config);
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_readNet_13(string model);

        // C++:  Net cv::dnn::readNet(String framework, vector_uchar bufferModel, vector_uchar bufferConfig = std::vector<uchar>(), int engine = ENGINE_AUTO)
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_readNet_14(string framework, IntPtr bufferModel_mat_nativeObj, IntPtr bufferConfig_mat_nativeObj, int engine);
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_readNet_15(string framework, IntPtr bufferModel_mat_nativeObj, IntPtr bufferConfig_mat_nativeObj);
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_readNet_16(string framework, IntPtr bufferModel_mat_nativeObj);

        // C++:  Net cv::dnn::readNetFromModelOptimizer(String xml, String bin = "")
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_readNetFromModelOptimizer_10(string xml, string bin);
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_readNetFromModelOptimizer_11(string xml);

        // C++:  Net cv::dnn::readNetFromModelOptimizer(vector_uchar bufferModelConfig, vector_uchar bufferWeights)
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_readNetFromModelOptimizer_12(IntPtr bufferModelConfig_mat_nativeObj, IntPtr bufferWeights_mat_nativeObj);

        // C++:  Net cv::dnn::readNetFromONNX(String onnxFile, int engine = ENGINE_AUTO)
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_readNetFromONNX_10(string onnxFile, int engine);
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_readNetFromONNX_11(string onnxFile);

        // C++:  Net cv::dnn::readNetFromONNX(String onnxFile, int engine, bool mapExternalData)
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_readNetFromONNX_12(string onnxFile, int engine, [MarshalAs(UnmanagedType.U1)] bool mapExternalData);

        // C++:  Net cv::dnn::readNetFromONNX(vector_uchar buffer, int engine = ENGINE_AUTO)
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_readNetFromONNX_13(IntPtr buffer_mat_nativeObj, int engine);
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_readNetFromONNX_14(IntPtr buffer_mat_nativeObj);

        // C++:  Mat cv::dnn::readTensorFromONNX(String path)
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_readTensorFromONNX_10(string path);

        // C++:  Mat cv::dnn::blobFromImage(Mat image, double scalefactor = 1.0, Size size = Size(), Scalar mean = Scalar(), bool swapRB = false, bool crop = false, int ddepth = CV_32F, int interpolation = cv::INTER_LINEAR)
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_blobFromImage_10(IntPtr image_nativeObj, double scalefactor, double size_width, double size_height, double mean_val0, double mean_val1, double mean_val2, double mean_val3, [MarshalAs(UnmanagedType.U1)] bool swapRB, [MarshalAs(UnmanagedType.U1)] bool crop, int ddepth, int interpolation);
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_blobFromImage_11(IntPtr image_nativeObj, double scalefactor, double size_width, double size_height, double mean_val0, double mean_val1, double mean_val2, double mean_val3, [MarshalAs(UnmanagedType.U1)] bool swapRB, [MarshalAs(UnmanagedType.U1)] bool crop, int ddepth);
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_blobFromImage_12(IntPtr image_nativeObj, double scalefactor, double size_width, double size_height, double mean_val0, double mean_val1, double mean_val2, double mean_val3, [MarshalAs(UnmanagedType.U1)] bool swapRB, [MarshalAs(UnmanagedType.U1)] bool crop);
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_blobFromImage_13(IntPtr image_nativeObj, double scalefactor, double size_width, double size_height, double mean_val0, double mean_val1, double mean_val2, double mean_val3, [MarshalAs(UnmanagedType.U1)] bool swapRB);
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_blobFromImage_14(IntPtr image_nativeObj, double scalefactor, double size_width, double size_height, double mean_val0, double mean_val1, double mean_val2, double mean_val3);
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_blobFromImage_15(IntPtr image_nativeObj, double scalefactor, double size_width, double size_height);
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_blobFromImage_16(IntPtr image_nativeObj, double scalefactor);
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_blobFromImage_17(IntPtr image_nativeObj);

        // C++:  Mat cv::dnn::blobFromImages(vector_Mat images, double scalefactor = 1.0, Size size = Size(), Scalar mean = Scalar(), bool swapRB = false, bool crop = false, int ddepth = CV_32F, int interpolation = cv::INTER_LINEAR)
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_blobFromImages_10(IntPtr images_mat_nativeObj, double scalefactor, double size_width, double size_height, double mean_val0, double mean_val1, double mean_val2, double mean_val3, [MarshalAs(UnmanagedType.U1)] bool swapRB, [MarshalAs(UnmanagedType.U1)] bool crop, int ddepth, int interpolation);
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_blobFromImages_11(IntPtr images_mat_nativeObj, double scalefactor, double size_width, double size_height, double mean_val0, double mean_val1, double mean_val2, double mean_val3, [MarshalAs(UnmanagedType.U1)] bool swapRB, [MarshalAs(UnmanagedType.U1)] bool crop, int ddepth);
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_blobFromImages_12(IntPtr images_mat_nativeObj, double scalefactor, double size_width, double size_height, double mean_val0, double mean_val1, double mean_val2, double mean_val3, [MarshalAs(UnmanagedType.U1)] bool swapRB, [MarshalAs(UnmanagedType.U1)] bool crop);
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_blobFromImages_13(IntPtr images_mat_nativeObj, double scalefactor, double size_width, double size_height, double mean_val0, double mean_val1, double mean_val2, double mean_val3, [MarshalAs(UnmanagedType.U1)] bool swapRB);
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_blobFromImages_14(IntPtr images_mat_nativeObj, double scalefactor, double size_width, double size_height, double mean_val0, double mean_val1, double mean_val2, double mean_val3);
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_blobFromImages_15(IntPtr images_mat_nativeObj, double scalefactor, double size_width, double size_height);
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_blobFromImages_16(IntPtr images_mat_nativeObj, double scalefactor);
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_blobFromImages_17(IntPtr images_mat_nativeObj);

        // C++:  Mat cv::dnn::blobFromImageWithParams(Mat image, Image2BlobParams param = Image2BlobParams())
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_blobFromImageWithParams_10(IntPtr image_nativeObj, IntPtr param_nativeObj);
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_blobFromImageWithParams_11(IntPtr image_nativeObj);

        // C++:  void cv::dnn::blobFromImageWithParams(Mat image, Mat& blob, Image2BlobParams param = Image2BlobParams())
        [DllImport(LIBNAME)]
        private static extern void dnn_Dnn_blobFromImageWithParams_12(IntPtr image_nativeObj, IntPtr blob_nativeObj, IntPtr param_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void dnn_Dnn_blobFromImageWithParams_13(IntPtr image_nativeObj, IntPtr blob_nativeObj);

        // C++:  Mat cv::dnn::blobFromImagesWithParams(vector_Mat images, Image2BlobParams param = Image2BlobParams())
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_blobFromImagesWithParams_10(IntPtr images_mat_nativeObj, IntPtr param_nativeObj);
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_blobFromImagesWithParams_11(IntPtr images_mat_nativeObj);

        // C++:  void cv::dnn::blobFromImagesWithParams(vector_Mat images, Mat& blob, Image2BlobParams param = Image2BlobParams())
        [DllImport(LIBNAME)]
        private static extern void dnn_Dnn_blobFromImagesWithParams_12(IntPtr images_mat_nativeObj, IntPtr blob_nativeObj, IntPtr param_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void dnn_Dnn_blobFromImagesWithParams_13(IntPtr images_mat_nativeObj, IntPtr blob_nativeObj);

        // C++:  void cv::dnn::imagesFromBlob(Mat blob_, vector_Mat& images_)
        [DllImport(LIBNAME)]
        private static extern void dnn_Dnn_imagesFromBlob_10(IntPtr blob__nativeObj, IntPtr images__mat_nativeObj);

        // C++:  void cv::dnn::NMSBoxes(vector_Rect2d bboxes, vector_float scores, float score_threshold, float nms_threshold, vector_int& indices, float eta = 1.f, int top_k = 0)
        [DllImport(LIBNAME)]
        private static extern void dnn_Dnn_NMSBoxes_10(IntPtr bboxes_mat_nativeObj, IntPtr scores_mat_nativeObj, float score_threshold, float nms_threshold, IntPtr indices_mat_nativeObj, float eta, int top_k);
        [DllImport(LIBNAME)]
        private static extern void dnn_Dnn_NMSBoxes_11(IntPtr bboxes_mat_nativeObj, IntPtr scores_mat_nativeObj, float score_threshold, float nms_threshold, IntPtr indices_mat_nativeObj, float eta);
        [DllImport(LIBNAME)]
        private static extern void dnn_Dnn_NMSBoxes_12(IntPtr bboxes_mat_nativeObj, IntPtr scores_mat_nativeObj, float score_threshold, float nms_threshold, IntPtr indices_mat_nativeObj);

        // C++:  void cv::dnn::NMSBoxes(vector_RotatedRect bboxes, vector_float scores, float score_threshold, float nms_threshold, vector_int& indices, float eta = 1.f, int top_k = 0)
        [DllImport(LIBNAME)]
        private static extern void dnn_Dnn_NMSBoxesRotated_10(IntPtr bboxes_mat_nativeObj, IntPtr scores_mat_nativeObj, float score_threshold, float nms_threshold, IntPtr indices_mat_nativeObj, float eta, int top_k);
        [DllImport(LIBNAME)]
        private static extern void dnn_Dnn_NMSBoxesRotated_11(IntPtr bboxes_mat_nativeObj, IntPtr scores_mat_nativeObj, float score_threshold, float nms_threshold, IntPtr indices_mat_nativeObj, float eta);
        [DllImport(LIBNAME)]
        private static extern void dnn_Dnn_NMSBoxesRotated_12(IntPtr bboxes_mat_nativeObj, IntPtr scores_mat_nativeObj, float score_threshold, float nms_threshold, IntPtr indices_mat_nativeObj);

        // C++:  void cv::dnn::NMSBoxesBatched(vector_Rect2d bboxes, vector_float scores, vector_int class_ids, float score_threshold, float nms_threshold, vector_int& indices, float eta = 1.f, int top_k = 0)
        [DllImport(LIBNAME)]
        private static extern void dnn_Dnn_NMSBoxesBatched_10(IntPtr bboxes_mat_nativeObj, IntPtr scores_mat_nativeObj, IntPtr class_ids_mat_nativeObj, float score_threshold, float nms_threshold, IntPtr indices_mat_nativeObj, float eta, int top_k);
        [DllImport(LIBNAME)]
        private static extern void dnn_Dnn_NMSBoxesBatched_11(IntPtr bboxes_mat_nativeObj, IntPtr scores_mat_nativeObj, IntPtr class_ids_mat_nativeObj, float score_threshold, float nms_threshold, IntPtr indices_mat_nativeObj, float eta);
        [DllImport(LIBNAME)]
        private static extern void dnn_Dnn_NMSBoxesBatched_12(IntPtr bboxes_mat_nativeObj, IntPtr scores_mat_nativeObj, IntPtr class_ids_mat_nativeObj, float score_threshold, float nms_threshold, IntPtr indices_mat_nativeObj);

        // C++:  void cv::dnn::softNMSBoxes(vector_Rect bboxes, vector_float scores, vector_float& updated_scores, float score_threshold, float nms_threshold, vector_int& indices, size_t top_k = 0, float sigma = 0.5, SoftNMSMethod method = SoftNMSMethod::SOFTNMS_GAUSSIAN)
        [DllImport(LIBNAME)]
        private static extern void dnn_Dnn_softNMSBoxes_10(IntPtr bboxes_mat_nativeObj, IntPtr scores_mat_nativeObj, IntPtr updated_scores_mat_nativeObj, float score_threshold, float nms_threshold, IntPtr indices_mat_nativeObj, long top_k, float sigma);
        [DllImport(LIBNAME)]
        private static extern void dnn_Dnn_softNMSBoxes_12(IntPtr bboxes_mat_nativeObj, IntPtr scores_mat_nativeObj, IntPtr updated_scores_mat_nativeObj, float score_threshold, float nms_threshold, IntPtr indices_mat_nativeObj, long top_k);
        [DllImport(LIBNAME)]
        private static extern void dnn_Dnn_softNMSBoxes_13(IntPtr bboxes_mat_nativeObj, IntPtr scores_mat_nativeObj, IntPtr updated_scores_mat_nativeObj, float score_threshold, float nms_threshold, IntPtr indices_mat_nativeObj);

        // C++:  String cv::dnn::getInferenceEngineBackendType()
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_getInferenceEngineBackendType_10();

        // C++:  String cv::dnn::setInferenceEngineBackendType(String newBackendType)
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_setInferenceEngineBackendType_10(string newBackendType);

        // C++:  void cv::dnn::resetMyriadDevice()
        [DllImport(LIBNAME)]
        private static extern void dnn_Dnn_resetMyriadDevice_10();

        // C++:  String cv::dnn::getInferenceEngineVPUType()
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_getInferenceEngineVPUType_10();

        // C++:  String cv::dnn::getInferenceEngineCPUType()
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Dnn_getInferenceEngineCPUType_10();

        // C++:  void cv::dnn::releaseHDDLPlugin()
        [DllImport(LIBNAME)]
        private static extern void dnn_Dnn_releaseHDDLPlugin_10();

    }
}

#endif
