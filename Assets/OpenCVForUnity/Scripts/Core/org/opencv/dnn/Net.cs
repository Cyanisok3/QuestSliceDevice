#if !UNITY_WSA_10_0

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.DnnModule
{
    // C++: class Net
    /// <summary>
    ///  This class allows to create and manipulate comprehensive artificial neural networks.
    /// </summary>
    /// <remarks>
    ///         Neural network is presented as directed acyclic graph (DAG), where vertices are Layer instances,
    ///         and edges specify relationships between layers inputs and outputs.
    ///        
    ///         Each network layer has unique integer id and unique string name inside its network.
    ///         LayerId can store either layer name or layer id.
    ///        
    ///         This class supports reference counting of its instances, i. e. copies point to the same instance.
    /// </remarks>
    public partial class Net : DisposableOpenCVObject
    {

        protected override void Dispose(bool disposing)
        {

            try
            {
                if (disposing)
                {
                }
                if (IsEnabledDispose)
                {
                    if (_nativeObj != IntPtr.Zero)
                    {
                        dnn_Net_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal Net(IntPtr addr) : base(addr)
        {

        }

        public IntPtr getNativeObjAddr()
        {
            return _nativeObj;
        }

        // internal usage only
        public static Net __fromPtr__(IntPtr addr)
        {
            return new Net(addr);
        }

        //
        // C++:   cv::dnn::Net::Net()
        //

        public Net()
        {

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(dnn_Net_Net_10());

        }

        //
        // C++: static Net cv::dnn::Net::readFromModelOptimizer(String xml, String bin)
        //

        /// <summary>
        ///  Create a network from Intel's Model Optimizer intermediate representation (IR).
        /// </summary>
        /// <param name="xml">
        /// XML configuration file with network's topology.
        /// </param>
        /// <param name="bin">
        /// Binary file with trained weights.
        ///              Networks imported from Intel's Model Optimizer are launched in Intel's Inference Engine
        ///              backend.
        /// </param>
        public static Net readFromModelOptimizer(string xml, string bin)
        {

            return new Net(DisposableObject.ThrowIfNullIntPtr(dnn_Net_readFromModelOptimizer_10(xml, bin)));

        }

        //
        // C++: static Net cv::dnn::Net::readFromModelOptimizer(vector_uchar bufferModelConfig, vector_uchar bufferWeights)
        //

        /// <summary>
        ///  Create a network from Intel's Model Optimizer in-memory buffers with intermediate representation (IR).
        /// </summary>
        /// <param name="bufferModelConfig">
        /// buffer with model's configuration.
        /// </param>
        /// <param name="bufferWeights">
        /// buffer with model's trained weights.
        /// </param>
        /// <returns>
        ///  Net object.
        /// </returns>
        public static Net readFromModelOptimizer(MatOfByte bufferModelConfig, MatOfByte bufferWeights)
        {
            bufferModelConfig?.ThrowIfDisposed();
            bufferWeights?.ThrowIfDisposed();
            Mat bufferModelConfig_mat = bufferModelConfig;
            Mat bufferWeights_mat = bufferWeights;
            return new Net(DisposableObject.ThrowIfNullIntPtr(dnn_Net_readFromModelOptimizer_11(bufferModelConfig_mat._nativeObj, bufferWeights_mat._nativeObj)));

        }

        //
        // C++:  bool cv::dnn::Net::empty()
        //

        /// <remarks>
        ///  Returns true if there are no layers in the network.
        /// </remarks>
        public bool empty()
        {
            ThrowIfDisposed();

            return dnn_Net_empty_10(_nativeObj);

        }

        //
        // C++:  String cv::dnn::Net::dump()
        //

        /// <summary>
        ///  Dump net to String
        /// </summary>
        /// <returns>
        ///  String with structure, hyperparameters, backend, target and fusion
        ///              Call method after setInput(). To see correct backend, target and fusion run after forward().
        /// </returns>
        public string dump()
        {
            ThrowIfDisposed();

            IntPtr strPtr = DisposableObject.ThrowIfNullIntPtr(DisposableObject.ThrowIfNullIntPtr(dnn_Net_dump_10(_nativeObj)));
            string retVal = Marshal.PtrToStringAnsi(strPtr);
            InternalUtils.FreeStringCopy(strPtr);

            return retVal;
        }

        //
        // C++:  void cv::dnn::Net::dumpToFile(String path)
        //

        /// <summary>
        ///  Dump net structure, hyperparameters, backend, target and fusion to dot file
        /// </summary>
        /// <param name="path">
        /// path to output file with .dot extension
        ///              @see dump()
        /// </param>
        public void dumpToFile(string path)
        {
            ThrowIfDisposed();

            dnn_Net_dumpToFile_10(_nativeObj, path);

        }

        //
        // C++:  void cv::dnn::Net::dumpToPbtxt(String path)
        //

        /// <summary>
        ///  Dump net structure, hyperparameters, backend, target and fusion to pbtxt file
        /// </summary>
        /// <param name="path">
        /// path to output file with .pbtxt extension
        /// </param>
        /// <remarks>
        ///              Use Netron (https://netron.app) to open the target file to visualize the model.
        ///              Call method after setInput(). To see correct backend, target and fusion run after forward().
        /// </remarks>
        public void dumpToPbtxt(string path)
        {
            ThrowIfDisposed();

            dnn_Net_dumpToPbtxt_10(_nativeObj, path);

        }

        //
        // C++:  int cv::dnn::Net::addLayer(String name, String type, int dtype, LayerParams _params)
        //

        // Unknown type 'LayerParams' (I), skipping the function

        //
        // C++:  int cv::dnn::Net::addLayerToPrev(String name, String type, int dtype, LayerParams _params)
        //

        // Unknown type 'LayerParams' (I), skipping the function

        //
        // C++:  int cv::dnn::Net::getLayerId(String layer)
        //

        /// <summary>
        ///  Converts string name of the layer to the integer identifier.
        /// </summary>
        /// <returns>
        ///  id of the layer, or -1 if the layer wasn't found.
        /// </returns>
        public int getLayerId(string layer)
        {
            ThrowIfDisposed();

            return dnn_Net_getLayerId_10(_nativeObj, layer);

        }

        //
        // C++:  vector_String cv::dnn::Net::getLayerNames()
        //

        public List<string> getLayerNames()
        {
            ThrowIfDisposed();
            List<string> retVal = new List<string>();
            Mat retValMat = new Mat(DisposableObject.ThrowIfNullIntPtr(dnn_Net_getLayerNames_10(_nativeObj)));
            Converters.Mat_to_vector_String(retValMat, retVal);
            return retVal;
        }

        //
        // C++:  Ptr_Layer cv::dnn::Net::getLayer(int layerId)
        //

        /// <summary>
        ///  Returns pointer to layer with specified id or name which the network use.
        /// </summary>
        public Layer getLayer(int layerId)
        {
            ThrowIfDisposed();

            return Layer.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(dnn_Net_getLayer_10(_nativeObj, layerId)));

        }

        //
        // C++:  Ptr_Layer cv::dnn::Net::getLayer(String layerName)
        //

        /// <remarks>
        ///  @overload
        ///              @deprecated Use int getLayerId(const String &amp;layer)
        /// </remarks>
        [Obsolete("This method is deprecated.")]
        public Layer getLayer(string layerName)
        {
            ThrowIfDisposed();

            return Layer.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(dnn_Net_getLayer_11(_nativeObj, layerName)));

        }

        //
        // C++:  Ptr_Layer cv::dnn::Net::getLayer(LayerId layerId)
        //

        /// <remarks>
        ///  @overload
        ///              @deprecated to be removed
        /// </remarks>
        [Obsolete("This method is deprecated.")]
        public Layer getLayer(DictValue layerId)
        {
            ThrowIfDisposed();
            layerId?.ThrowIfDisposed();

            return Layer.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(dnn_Net_getLayer_12(_nativeObj, layerId.getNativeObjAddr())));

        }

        //
        // C++:  void cv::dnn::Net::connect(String outPin, String inpPin)
        //

        /// <summary>
        ///  Connects output of the first layer to input of the second layer.
        /// </summary>
        /// <param name="outPin">
        /// descriptor of the first layer output.
        /// </param>
        /// <param name="inpPin">
        /// descriptor of the second layer input.
        /// </param>
        /// <remarks>
        ///             Descriptors have the following template <DFN>&lt;layer_name&gt;[.input_number]</DFN>:
        ///             - the first part of the template <DFN>layer_name</DFN> is string name of the added layer.
        ///               If this part is empty then the network input pseudo layer will be used;
        ///             - the second optional part of the template <DFN>input_number</DFN>
        ///               is either number of the layer input, either label one.
        ///               If this part is omitted then the first layer input will be used.
        ///            
        ///              @see setNetInputs(), Layer::inputNameToIndex(), Layer::outputNameToIndex()
        /// </remarks>
        public void connect(string outPin, string inpPin)
        {
            ThrowIfDisposed();

            dnn_Net_connect_10(_nativeObj, outPin, inpPin);

        }

        //
        // C++:  int cv::dnn::Net::registerOutput(string outputName, int layerId, int outputPort)
        //

        /// <summary>
        ///  Registers network output with name
        /// </summary>
        /// <remarks>
        ///              Function may create additional 'Identity' layer.
        /// </remarks>
        /// <param name="outputName">
        /// identifier of the output
        /// </param>
        /// <param name="layerId">
        /// identifier of the second layer
        /// </param>
        /// <param name="outputPort">
        /// number of the second layer input
        /// </param>
        /// <returns>
        ///  index of bound layer (the same as layerId or newly created)
        /// </returns>
        public int registerOutput(string outputName, int layerId, int outputPort)
        {
            ThrowIfDisposed();

            return dnn_Net_registerOutput_10(_nativeObj, outputName, layerId, outputPort);

        }

        //
        // C++:  void cv::dnn::Net::setInputsNames(vector_String inputBlobNames)
        //

        /// <summary>
        ///  Sets outputs names of the network input pseudo layer.
        /// </summary>
        /// <remarks>
        ///             Each net always has special own the network input pseudo layer with id=0.
        ///             This layer stores the user blobs only and don't make any computations.
        ///             In fact, this layer provides the only way to pass user data into the network.
        ///             As any other layer, this layer can label its outputs and this function provides an easy way to do this.
        /// </remarks>
        public void setInputsNames(List<string> inputBlobNames)
        {
            ThrowIfDisposed();
            using Mat inputBlobNames_mat = Converters.vector_String_to_Mat(inputBlobNames);
            dnn_Net_setInputsNames_10(_nativeObj, inputBlobNames_mat._nativeObj);

        }

        //
        // C++:  void cv::dnn::Net::setInputShape(String inputName, MatShape shape)
        //

        /// <summary>
        ///  Specify shape of network input.
        /// </summary>
        /// <remarks>
        ///             Must be called before the first forward(). With the new engine, shape computations that depend
        ///             on a pinned input are folded into constants; on the CUDA backend a model left with no dynamic
        ///             shapes then runs each forward() as one replayed CUDA Graph instead of one launch per layer.
        /// </remarks>
        public void setInputShape(string inputName, MatOfInt shape)
        {
            ThrowIfDisposed();
            shape?.ThrowIfDisposed();
            Mat shape_mat = shape;
            dnn_Net_setInputShape_10(_nativeObj, inputName, shape_mat._nativeObj);

        }

        //
        // C++:  Mat cv::dnn::Net::forward(String outputName = String())
        //

        /// <summary>
        ///  Runs forward pass to compute output of layer with name @p outputName.
        /// </summary>
        /// <param name="outputName">
        /// name for layer which output is needed to get
        /// </param>
        /// <returns>
        ///  blob for first output of specified layer.
        ///              @details By default runs forward pass for the whole network.
        ///              @note In Python, CV_16BF / CV_8F_E4M3FN / CV_8F_E4M3FNUZ output blobs are
        ///              returned as NumPy float32 arrays by default. To preserve their exact dtypes,
        ///              import the optional ml_dtypes package and call
        ///              `cv.setUseExactNumpyDtypes(True)` before forward(). This process-wide
        ///              setting affects outputs only; registered bfloat16 / float8 input arrays are
        ///              accepted regardless of it. It belongs to the application: libraries should not
        ///              change it. See @ref tutorial_py_bindings_basics for details.
        /// </returns>
        public Mat forward(string outputName)
        {
            ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(dnn_Net_forward_10(_nativeObj, outputName)));

        }

        /// <summary>
        ///  Runs forward pass to compute output of layer with name @p outputName.
        /// </summary>
        /// <param name="outputName">
        /// name for layer which output is needed to get
        /// </param>
        /// <returns>
        ///  blob for first output of specified layer.
        ///              @details By default runs forward pass for the whole network.
        ///              @note In Python, CV_16BF / CV_8F_E4M3FN / CV_8F_E4M3FNUZ output blobs are
        ///              returned as NumPy float32 arrays by default. To preserve their exact dtypes,
        ///              import the optional ml_dtypes package and call
        ///              `cv.setUseExactNumpyDtypes(True)` before forward(). This process-wide
        ///              setting affects outputs only; registered bfloat16 / float8 input arrays are
        ///              accepted regardless of it. It belongs to the application: libraries should not
        ///              change it. See @ref tutorial_py_bindings_basics for details.
        /// </returns>
        public Mat forward()
        {
            ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(dnn_Net_forward_11(_nativeObj)));

        }

        //
        // C++:  AsyncArray cv::dnn::Net::forwardAsync(String outputName = String())
        //

        // Return type 'AsyncArray' is not supported, skipping the function

        //
        // C++:  void cv::dnn::Net::forward(vector_Mat& outputBlobs, String outputName = String())
        //

        /// <summary>
        ///  Runs forward pass to compute output of layer with name @p outputName.
        /// </summary>
        /// <param name="outputBlobs">
        /// contains all output blobs for specified layer.
        /// </param>
        /// <param name="outputName">
        /// name for layer which output is needed to get
        ///              @details If @p outputName is empty, runs forward pass for the whole network.
        ///              @note Python output dtype handling is described in forward(const String&amp;).
        /// </param>
        public void forward(List<Mat> outputBlobs, string outputName)
        {
            ThrowIfDisposed();
            using Mat outputBlobs_mat = new Mat();
            dnn_Net_forward_12(_nativeObj, outputBlobs_mat._nativeObj, outputName);
            Converters.Mat_to_vector_Mat(outputBlobs_mat, outputBlobs);

        }

        /// <summary>
        ///  Runs forward pass to compute output of layer with name @p outputName.
        /// </summary>
        /// <param name="outputBlobs">
        /// contains all output blobs for specified layer.
        /// </param>
        /// <param name="outputName">
        /// name for layer which output is needed to get
        ///              @details If @p outputName is empty, runs forward pass for the whole network.
        ///              @note Python output dtype handling is described in forward(const String&amp;).
        /// </param>
        public void forward(List<Mat> outputBlobs)
        {
            ThrowIfDisposed();
            using Mat outputBlobs_mat = new Mat();
            dnn_Net_forward_13(_nativeObj, outputBlobs_mat._nativeObj);
            Converters.Mat_to_vector_Mat(outputBlobs_mat, outputBlobs);

        }

        //
        // C++:  void cv::dnn::Net::forward(vector_Mat& outputBlobs, vector_String outBlobNames)
        //

        /// <summary>
        ///  Runs forward pass to compute outputs of layers listed in @p outBlobNames.
        /// </summary>
        /// <param name="outputBlobs">
        /// contains blobs for first outputs of specified layers.
        /// </param>
        /// <param name="outBlobNames">
        /// names for layers which outputs are needed to get
        ///              @note Python output dtype handling is described in forward(const String&amp;).
        /// </param>
        public void forward(List<Mat> outputBlobs, List<string> outBlobNames)
        {
            ThrowIfDisposed();
            using Mat outputBlobs_mat = new Mat();
            using Mat outBlobNames_mat = Converters.vector_String_to_Mat(outBlobNames);
            dnn_Net_forward_14(_nativeObj, outputBlobs_mat._nativeObj, outBlobNames_mat._nativeObj);
            Converters.Mat_to_vector_Mat(outputBlobs_mat, outputBlobs);

        }

        //
        // C++:  void cv::dnn::Net::forward(vector_vector_Mat& outputBlobs, vector_String outBlobNames)
        //

        /// <summary>
        ///  Runs forward pass to compute outputs of layers listed in @p outBlobNames.
        /// </summary>
        /// <param name="outputBlobs">
        /// contains all output blobs for each layer specified in @p outBlobNames.
        /// </param>
        /// <param name="outBlobNames">
        /// names for layers which outputs are needed to get
        ///              @note Python output dtype handling is described in forward(const String&amp;).
        /// </param>
        public void forwardAndRetrieve(List<List<Mat>> outputBlobs, List<string> outBlobNames)
        {
            ThrowIfDisposed();
            using Mat outputBlobs_mat = new Mat();
            using Mat outBlobNames_mat = Converters.vector_String_to_Mat(outBlobNames);
            dnn_Net_forwardAndRetrieve_10(_nativeObj, outputBlobs_mat._nativeObj, outBlobNames_mat._nativeObj);
            Converters.Mat_to_vector_vector_Mat(outputBlobs_mat, outputBlobs);

        }

        //
        // C++:  void cv::dnn::Net::setPreferableBackend(int backendId)
        //

        /// <summary>
        ///  Ask network to use specific computation backend where it supported.
        /// </summary>
        /// <param name="backendId">
        /// backend identifier.
        ///             @see Backend
        /// </param>
        public void setPreferableBackend(int backendId)
        {
            ThrowIfDisposed();

            dnn_Net_setPreferableBackend_10(_nativeObj, backendId);

        }

        //
        // C++:  void cv::dnn::Net::setPreferableTarget(int targetId)
        //

        /// <summary>
        ///  Ask network to make computations on specific target device.
        /// </summary>
        /// <param name="targetId">
        /// target identifier.
        ///             @see Target
        /// </param>
        /// <remarks>
        ///             List of supported combinations backend / target:
        ///             |                        | DNN_BACKEND_OPENCV | DNN_BACKEND_INFERENCE_ENGINE |  DNN_BACKEND_CUDA |
        ///             |------------------------|--------------------|------------------------------|-------------------|
        ///             | DNN_TARGET_CPU         |                  + |                            + |                   |
        ///             | DNN_TARGET_OPENCL      |                  + |                            + |                   |
        ///             | DNN_TARGET_OPENCL_FP16 |                  + |                            + |                   |
        ///             | DNN_TARGET_MYRIAD      |                    |                            + |                   |
        ///             | DNN_TARGET_FPGA        |                    |                            + |                   |
        ///             | DNN_TARGET_CUDA        |                    |                              |                 + |
        ///             | DNN_TARGET_CUDA_FP16   |                    |                              |                 + |
        ///             | DNN_TARGET_HDDL        |                    |                            + |                   |
        /// </remarks>
        public void setPreferableTarget(int targetId)
        {
            ThrowIfDisposed();

            dnn_Net_setPreferableTarget_10(_nativeObj, targetId);

        }

        //
        // C++:  void cv::dnn::Net::finalizeNet()
        //

        /// <summary>
        ///  Finalizes the network configuration and prepares it for inference.
        /// </summary>
        /// <remarks>
        ///             This method must be called after setting backend/target via
        ///             setPreferableBackend() and setPreferableTarget(), and before the first
        ///             forward() call. It creates the underlying execution session (e.g. ONNX
        ///             Runtime session) on the configured backend/target. If not called
        ///             explicitly, the first forward() will call it automatically.
        ///            
        ///             Calling finalizeNet() early lets you pay the one-time setup cost at a
        ///             predictable point and catch configuration errors before inference.
        /// </remarks>
        public void finalizeNet()
        {
            ThrowIfDisposed();

            dnn_Net_finalizeNet_10(_nativeObj);

        }

        //
        // C++:  void cv::dnn::Net::setTracingMode(TracingMode tracingMode)
        //

        // Unknown type 'TracingMode' (I), skipping the function

        //
        // C++:  TracingMode cv::dnn::Net::getTracingMode()
        //

        // Return type 'TracingMode' is not supported, skipping the function

        //
        // C++:  void cv::dnn::Net::setProfilingMode(ProfilingMode profilingMode)
        //

        // Unknown type 'ProfilingMode' (I), skipping the function

        //
        // C++:  ProfilingMode cv::dnn::Net::getProfilingMode()
        //

        // Return type 'ProfilingMode' is not supported, skipping the function

        //
        // C++:  ModelFormat cv::dnn::Net::getModelFormat()
        //

        // Return type 'ModelFormat' is not supported, skipping the function

        //
        // C++:  void cv::dnn::Net::setInput(Mat blob, String name = "", double scalefactor = 1.0, Scalar mean = Scalar())
        //

        /// <summary>
        ///  Sets the new input value for the network
        /// </summary>
        /// <param name="blob">
        /// A new blob. Should have CV_32F or CV_8U depth.
        /// </param>
        /// <param name="name">
        /// A name of input layer.
        /// </param>
        /// <param name="scalefactor">
        /// An optional normalization scale.
        /// </param>
        /// <param name="mean">
        /// An optional mean subtraction values.
        ///              @see connect(String, String) to know format of the descriptor.
        /// </param>
        /// <remarks>
        ///              If scale or mean values are specified, a final input blob is computed
        ///              as:
        ///             \f[input(n,c,h,w) = scalefactor \times (blob(n,c,h,w) - mean_c)\f]
        /// </remarks>
        public void setInput(Mat blob, string name, double scalefactor, Scalar mean)
        {
            ThrowIfDisposed();
            blob?.ThrowIfDisposed();

            dnn_Net_setInput_10(_nativeObj, blob._nativeObj, name, scalefactor, mean.val[0], mean.val[1], mean.val[2], mean.val[3]);

        }

        /// <summary>
        ///  Sets the new input value for the network
        /// </summary>
        /// <param name="blob">
        /// A new blob. Should have CV_32F or CV_8U depth.
        /// </param>
        /// <param name="name">
        /// A name of input layer.
        /// </param>
        /// <param name="scalefactor">
        /// An optional normalization scale.
        /// </param>
        /// <param name="mean">
        /// An optional mean subtraction values.
        ///              @see connect(String, String) to know format of the descriptor.
        /// </param>
        /// <remarks>
        ///              If scale or mean values are specified, a final input blob is computed
        ///              as:
        ///             \f[input(n,c,h,w) = scalefactor \times (blob(n,c,h,w) - mean_c)\f]
        /// </remarks>
        public void setInput(Mat blob, string name, double scalefactor)
        {
            ThrowIfDisposed();
            blob?.ThrowIfDisposed();

            dnn_Net_setInput_11(_nativeObj, blob._nativeObj, name, scalefactor);

        }

        /// <summary>
        ///  Sets the new input value for the network
        /// </summary>
        /// <param name="blob">
        /// A new blob. Should have CV_32F or CV_8U depth.
        /// </param>
        /// <param name="name">
        /// A name of input layer.
        /// </param>
        /// <param name="scalefactor">
        /// An optional normalization scale.
        /// </param>
        /// <param name="mean">
        /// An optional mean subtraction values.
        ///              @see connect(String, String) to know format of the descriptor.
        /// </param>
        /// <remarks>
        ///              If scale or mean values are specified, a final input blob is computed
        ///              as:
        ///             \f[input(n,c,h,w) = scalefactor \times (blob(n,c,h,w) - mean_c)\f]
        /// </remarks>
        public void setInput(Mat blob, string name)
        {
            ThrowIfDisposed();
            blob?.ThrowIfDisposed();

            dnn_Net_setInput_12(_nativeObj, blob._nativeObj, name);

        }

        /// <summary>
        ///  Sets the new input value for the network
        /// </summary>
        /// <param name="blob">
        /// A new blob. Should have CV_32F or CV_8U depth.
        /// </param>
        /// <param name="name">
        /// A name of input layer.
        /// </param>
        /// <param name="scalefactor">
        /// An optional normalization scale.
        /// </param>
        /// <param name="mean">
        /// An optional mean subtraction values.
        ///              @see connect(String, String) to know format of the descriptor.
        /// </param>
        /// <remarks>
        ///              If scale or mean values are specified, a final input blob is computed
        ///              as:
        ///             \f[input(n,c,h,w) = scalefactor \times (blob(n,c,h,w) - mean_c)\f]
        /// </remarks>
        public void setInput(Mat blob)
        {
            ThrowIfDisposed();
            blob?.ThrowIfDisposed();

            dnn_Net_setInput_13(_nativeObj, blob._nativeObj);

        }

        //
        // C++:  void cv::dnn::Net::setParam(int layer, int numParam, Mat blob)
        //

        /// <summary>
        ///  Sets the new value for the learned param of the layer.
        /// </summary>
        /// <param name="layer">
        /// name or id of the layer.
        /// </param>
        /// <param name="numParam">
        /// index of the layer parameter in the Layer::blobs array.
        /// </param>
        /// <param name="blob">
        /// the new value.
        ///              @see Layer::blobs
        ///              @note If shape of the new blob differs from the previous shape,
        ///              then the following forward pass may fail.
        /// </param>
        public void setParam(int layer, int numParam, Mat blob)
        {
            ThrowIfDisposed();
            blob?.ThrowIfDisposed();

            dnn_Net_setParam_10(_nativeObj, layer, numParam, blob._nativeObj);

        }

        //
        // C++:  void cv::dnn::Net::setParam(String layerName, int numParam, Mat blob)
        //

        /// <summary>
        ///  Sets the parameter blob of a layer identified by its name or output tensor name.
        /// </summary>
        /// <param name="layerName">
        /// raw ONNX output tensor name (ENGINE_OPENCV).
        /// </param>
        /// <param name="numParam">
        /// index of the constant weight input to update (0 = kernel, 1 = bias, etc.).
        /// </param>
        /// <param name="blob">
        /// the new parameter value.
        /// </param>
        public void setParam(string layerName, int numParam, Mat blob)
        {
            ThrowIfDisposed();
            blob?.ThrowIfDisposed();

            dnn_Net_setParam_11(_nativeObj, layerName, numParam, blob._nativeObj);

        }

        //
        // C++:  Mat cv::dnn::Net::getParam(int layer, int numParam = 0)
        //

        /// <summary>
        ///  Returns parameter blob of the layer.
        /// </summary>
        /// <param name="layer">
        /// name or id of the layer.
        /// </param>
        /// <param name="numParam">
        /// index of the layer parameter in the Layer::blobs array.
        ///              @see Layer::blobs
        /// </param>
        public Mat getParam(int layer, int numParam)
        {
            ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(dnn_Net_getParam_10(_nativeObj, layer, numParam)));

        }

        /// <summary>
        ///  Returns parameter blob of the layer.
        /// </summary>
        /// <param name="layer">
        /// name or id of the layer.
        /// </param>
        /// <param name="numParam">
        /// index of the layer parameter in the Layer::blobs array.
        ///              @see Layer::blobs
        /// </param>
        public Mat getParam(int layer)
        {
            ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(dnn_Net_getParam_11(_nativeObj, layer)));

        }

        //
        // C++:  Mat cv::dnn::Net::getParam(String layerName, int numParam = 0)
        //

        public Mat getParam(string layerName, int numParam)
        {
            ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(dnn_Net_getParam_12(_nativeObj, layerName, numParam)));

        }

        public Mat getParam(string layerName)
        {
            ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(dnn_Net_getParam_13(_nativeObj, layerName)));

        }

        //
        // C++:  vector_int cv::dnn::Net::getUnconnectedOutLayers()
        //

        /// <summary>
        ///  Returns indexes of layers with unconnected outputs.
        /// </summary>
        /// <remarks>
        ///             FIXIT: Rework API to registerOutput() approach, deprecate this call
        /// </remarks>
        public MatOfInt getUnconnectedOutLayers()
        {
            ThrowIfDisposed();

            return MatOfInt.fromNativeAddr(DisposableObject.ThrowIfNullIntPtr(dnn_Net_getUnconnectedOutLayers_10(_nativeObj)));

        }

        //
        // C++:  vector_String cv::dnn::Net::getUnconnectedOutLayersNames()
        //

        /// <summary>
        ///  Returns names of layers with unconnected outputs.
        /// </summary>
        /// <remarks>
        ///             FIXIT: Rework API to registerOutput() approach, deprecate this call
        /// </remarks>
        public List<string> getUnconnectedOutLayersNames()
        {
            ThrowIfDisposed();
            List<string> retVal = new List<string>();
            Mat retValMat = new Mat(DisposableObject.ThrowIfNullIntPtr(dnn_Net_getUnconnectedOutLayersNames_10(_nativeObj)));
            Converters.Mat_to_vector_String(retValMat, retVal);
            return retVal;
        }

        //
        // C++:  void cv::dnn::Net::getLayerShapes(vector_MatShape netInputShapes, vector_int netInputTypes, int layerId, vector_MatShape& inLayerShapes, vector_MatShape& outLayerShapes)
        //

        /// <remarks>
        ///  @overload
        ///            
        ///             The only overload of getLayerShapes that should be kept in 5.x
        /// </remarks>
        public void getLayerShapes(List<MatOfInt> netInputShapes, MatOfInt netInputTypes, int layerId, List<MatOfInt> inLayerShapes, List<MatOfInt> outLayerShapes)
        {
            ThrowIfDisposed();
            netInputTypes?.ThrowIfDisposed();
            using Mat netInputShapes_mat = Converters.vector_MatShape_to_Mat(netInputShapes);
            Mat netInputTypes_mat = netInputTypes;
            using Mat inLayerShapes_mat = new Mat();
            using Mat outLayerShapes_mat = new Mat();
            dnn_Net_getLayerShapes_10(_nativeObj, netInputShapes_mat._nativeObj, netInputTypes_mat._nativeObj, layerId, inLayerShapes_mat._nativeObj, outLayerShapes_mat._nativeObj);
            Converters.Mat_to_vector_MatShape(inLayerShapes_mat, inLayerShapes);
            Converters.Mat_to_vector_MatShape(outLayerShapes_mat, outLayerShapes);

        }

        //
        // C++:  int64 cv::dnn::Net::getFLOPS(vector_MatShape netInputShapes, vector_int netInputTypes)
        //

        /// <summary>
        ///  Computes FLOP for whole loaded model with specified input shapes.
        /// </summary>
        /// <param name="netInputShapes">
        /// vector of shapes for all net inputs.
        /// </param>
        /// <param name="netInputTypes">
        /// vector of types for all net inputs.
        /// </param>
        /// <returns>
        ///  computed FLOP.
        /// </returns>
        public long getFLOPS(List<MatOfInt> netInputShapes, MatOfInt netInputTypes)
        {
            ThrowIfDisposed();
            netInputTypes?.ThrowIfDisposed();
            using Mat netInputShapes_mat = Converters.vector_MatShape_to_Mat(netInputShapes);
            Mat netInputTypes_mat = netInputTypes;
            return dnn_Net_getFLOPS_10(_nativeObj, netInputShapes_mat._nativeObj, netInputTypes_mat._nativeObj);

        }

        //
        // C++:  void cv::dnn::Net::getLayerTypes(vector_String& layersTypes)
        //

        /// <summary>
        ///  Returns list of types for layer used in model.
        /// </summary>
        /// <param name="layersTypes">
        /// output parameter for returning types.
        /// </param>
        public void getLayerTypes(List<string> layersTypes)
        {
            ThrowIfDisposed();
            using Mat layersTypes_mat = new Mat();
            dnn_Net_getLayerTypes_10(_nativeObj, layersTypes_mat._nativeObj);
            Converters.Mat_to_vector_String(layersTypes_mat, layersTypes);

        }

        //
        // C++:  int cv::dnn::Net::getLayersCount(String layerType)
        //

        /// <summary>
        ///  Returns count of layers of specified type.
        /// </summary>
        /// <param name="layerType">
        /// type.
        /// </param>
        /// <returns>
        ///  count of layers
        /// </returns>
        public int getLayersCount(string layerType)
        {
            ThrowIfDisposed();

            return dnn_Net_getLayersCount_10(_nativeObj, layerType);

        }

        //
        // C++:  void cv::dnn::Net::getMemoryConsumption(vector_MatShape netInputShapes, vector_int netInputTypes, size_t& weights, size_t& blobs)
        //

        /// <summary>
        ///  Computes bytes number which are required to store
        ///             all weights and intermediate blobs for model.
        /// </summary>
        /// <param name="netInputShapes">
        /// vector of shapes for all net inputs.
        /// </param>
        /// <param name="netInputTypes">
        /// vector of types for all net inputs.
        /// </param>
        /// <param name="weights">
        /// output parameter to store resulting bytes for weights.
        /// </param>
        /// <param name="blobs">
        /// output parameter to store resulting bytes for intermediate blobs.
        /// </param>
        public void getMemoryConsumption(List<MatOfInt> netInputShapes, MatOfInt netInputTypes, long[] weights, long[] blobs)
        {
            ThrowIfDisposed();
            netInputTypes?.ThrowIfDisposed();
            using Mat netInputShapes_mat = Converters.vector_MatShape_to_Mat(netInputShapes);
            Mat netInputTypes_mat = netInputTypes;
            double[] weights_out = new double[1];
            double[] blobs_out = new double[1];
            dnn_Net_getMemoryConsumption_10(_nativeObj, netInputShapes_mat._nativeObj, netInputTypes_mat._nativeObj, weights_out, blobs_out);
            if (weights != null)
            {
                weights[0] = (long)weights_out[0];
            }

            if (blobs != null)
            {
                blobs[0] = (long)blobs_out[0];
            }
        }

        //
        // C++:  void cv::dnn::Net::enableFusion(bool fusion)
        //

        /// <summary>
        ///  Enables or disables layer fusion in the network.
        /// </summary>
        /// <param name="fusion">
        /// true to enable the fusion, false to disable. The fusion is enabled by default.
        /// </param>
        public void enableFusion(bool fusion)
        {
            ThrowIfDisposed();

            dnn_Net_enableFusion_10(_nativeObj, fusion);

        }

        //
        // C++:  void cv::dnn::Net::enableWinograd(bool useWinograd)
        //

        /// <summary>
        ///  Enables or disables the Winograd compute branch. The Winograd compute branch can speed up
        ///             3x3 Convolution at a small loss of accuracy.
        /// </summary>
        /// <param name="useWinograd">
        /// true to enable the Winograd compute branch. The default is true.
        /// </param>
        public void enableWinograd(bool useWinograd)
        {
            ThrowIfDisposed();

            dnn_Net_enableWinograd_10(_nativeObj, useWinograd);

        }

        //
        // C++:  void cv::dnn::Net::enableTF32(bool useTF32)
        //

        /// <summary>
        ///  Enables or disables TF32 Tensor Core math for FP32 convolutions and GEMMs on DNN_TARGET_CUDA.
        ///             TF32 is faster on compute capability 8.0 and newer, but rounds the inputs to a 10-bit mantissa.
        /// </summary>
        /// <param name="useTF32">
        /// true to allow TF32 math. The default is true; set false for exact FP32 math.
        /// </param>
        public void enableTF32(bool useTF32)
        {
            ThrowIfDisposed();

            dnn_Net_enableTF32_10(_nativeObj, useTF32);

        }

        //
        // C++:  int64 cv::dnn::Net::getPerfProfile(vector_double& timings)
        //

        /// <summary>
        ///  Returns overall time for inference and timings (in ticks) for layers.
        /// </summary>
        /// <remarks>
        ///             Indexes in returned vector correspond to layers ids. Some layers can be fused with others,
        ///             in this case zero ticks count will be return for that skipped layers. Supported by DNN_BACKEND_OPENCV on DNN_TARGET_CPU only.
        /// </remarks>
        /// <param name="timings">
        /// vector for tick timings for all layers.
        /// </param>
        /// <returns>
        ///  overall ticks for model inference.
        /// </returns>
        public long getPerfProfile(MatOfDouble timings)
        {
            ThrowIfDisposed();
            timings?.ThrowIfDisposed();
            Mat timings_mat = timings;
            return dnn_Net_getPerfProfile_10(_nativeObj, timings_mat._nativeObj);

        }

        //
        // C++:  void cv::dnn::Net::enableKVCache()
        //

        /// <summary>
        ///  Enables KV-Cache for all AttentionOnnxI layers
        /// </summary>
        public void enableKVCache()
        {
            ThrowIfDisposed();

            dnn_Net_enableKVCache_10(_nativeObj);

        }

        //
        // C++:  void cv::dnn::Net::disableKVCache()
        //

        /// <summary>
        ///  Disables KV-Cache for all AttentionOnnxI layers
        /// </summary>
        public void disableKVCache()
        {
            ThrowIfDisposed();

            dnn_Net_disableKVCache_10(_nativeObj);

        }

        //
        // C++:  void cv::dnn::Net::resetKVCache()
        //

        /// <summary>
        ///  Resets KV-Cache for all AttentionOnnxI layers
        /// </summary>
        public void resetKVCache()
        {
            ThrowIfDisposed();

            dnn_Net_resetKVCache_10(_nativeObj);

        }

        //
        // C++:  void cv::dnn::Net::reserveKVCache(int maxSequenceLength)
        //

        /// <summary>
        ///  Pre-allocates KV-Cache pages for up to @p maxSequenceLength tokens.
        /// </summary>
        /// <remarks>
        ///             Call after enableKVCache() and before the prefill forward, so no page allocation
        ///             happens during generation. A hint, not a limit: going past @p maxSequenceLength
        ///             still grows the cache. resetKVCache() drops the reservation.
        ///            
        ///             Only models whose attention imports as a single fused op (ONNX Attention,
        ///             com.microsoft MultiHeadAttention / GroupQueryAttention) use the paged cache;
        ///    otherwise this warns and does nothing.
        /// </remarks>
        public void reserveKVCache(int maxSequenceLength)
        {
            ThrowIfDisposed();

            dnn_Net_reserveKVCache_10(_nativeObj, maxSequenceLength);

        }

        //
        // C++:  void cv::dnn::Net::getPerfProfile(vector_string& names, vector_string& timems, vector_string& counts)
        //

        /// <summary>
        ///  Returns profiling data captured during the last forward pass.
        /// </summary>
        /// <remarks>
        ///             Entries are sorted by time in descending order. Empty vectors are returned
        ///             if profiling is disabled (DNN_PROFILE_NONE).
        /// </remarks>
        public void getPerfProfile(List<string> names, List<string> timems, List<string> counts)
        {
            ThrowIfDisposed();
            using Mat names_mat = new Mat();
            using Mat timems_mat = new Mat();
            using Mat counts_mat = new Mat();
            dnn_Net_getPerfProfile_11(_nativeObj, names_mat._nativeObj, timems_mat._nativeObj, counts_mat._nativeObj);
            Converters.Mat_to_vector_string(names_mat, names);
            Converters.Mat_to_vector_string(timems_mat, timems);
            Converters.Mat_to_vector_string(counts_mat, counts);

        }

        //
        // C++:  void cv::dnn::Net::printPerfProfile()
        //

        /// <summary>
        ///  Prints the profile captured during the last forward pass in a formatted table using CV_LOG_INFO.
        /// </summary>
        /// <remarks>
        ///             In DNN_PROFILE_DETAILED mode, prints per-layer label, time, and percentage.
        ///             In DNN_PROFILE_SUMMARY mode, prints per-type count, time, and percentage.
        ///             Does nothing if profiling is disabled (DNN_PROFILE_NONE) or all timings are zero.
        /// </remarks>
        public void printPerfProfile()
        {
            ThrowIfDisposed();

            dnn_Net_printPerfProfile_10(_nativeObj);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:   cv::dnn::Net::Net()
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Net_Net_10();

        // C++: static Net cv::dnn::Net::readFromModelOptimizer(String xml, String bin)
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Net_readFromModelOptimizer_10(string xml, string bin);

        // C++: static Net cv::dnn::Net::readFromModelOptimizer(vector_uchar bufferModelConfig, vector_uchar bufferWeights)
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Net_readFromModelOptimizer_11(IntPtr bufferModelConfig_mat_nativeObj, IntPtr bufferWeights_mat_nativeObj);

        // C++:  bool cv::dnn::Net::empty()
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool dnn_Net_empty_10(IntPtr nativeObj);

        // C++:  String cv::dnn::Net::dump()
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Net_dump_10(IntPtr nativeObj);

        // C++:  void cv::dnn::Net::dumpToFile(String path)
        [DllImport(LIBNAME)]
        private static extern void dnn_Net_dumpToFile_10(IntPtr nativeObj, string path);

        // C++:  void cv::dnn::Net::dumpToPbtxt(String path)
        [DllImport(LIBNAME)]
        private static extern void dnn_Net_dumpToPbtxt_10(IntPtr nativeObj, string path);

        // C++:  int cv::dnn::Net::getLayerId(String layer)
        [DllImport(LIBNAME)]
        private static extern int dnn_Net_getLayerId_10(IntPtr nativeObj, string layer);

        // C++:  vector_String cv::dnn::Net::getLayerNames()
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Net_getLayerNames_10(IntPtr nativeObj);

        // C++:  Ptr_Layer cv::dnn::Net::getLayer(int layerId)
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Net_getLayer_10(IntPtr nativeObj, int layerId);

        // C++:  Ptr_Layer cv::dnn::Net::getLayer(String layerName)
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Net_getLayer_11(IntPtr nativeObj, string layerName);

        // C++:  Ptr_Layer cv::dnn::Net::getLayer(LayerId layerId)
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Net_getLayer_12(IntPtr nativeObj, IntPtr layerId_nativeObj);

        // C++:  void cv::dnn::Net::connect(String outPin, String inpPin)
        [DllImport(LIBNAME)]
        private static extern void dnn_Net_connect_10(IntPtr nativeObj, string outPin, string inpPin);

        // C++:  int cv::dnn::Net::registerOutput(string outputName, int layerId, int outputPort)
        [DllImport(LIBNAME)]
        private static extern int dnn_Net_registerOutput_10(IntPtr nativeObj, string outputName, int layerId, int outputPort);

        // C++:  void cv::dnn::Net::setInputsNames(vector_String inputBlobNames)
        [DllImport(LIBNAME)]
        private static extern void dnn_Net_setInputsNames_10(IntPtr nativeObj, IntPtr inputBlobNames_mat_nativeObj);

        // C++:  void cv::dnn::Net::setInputShape(String inputName, MatShape shape)
        [DllImport(LIBNAME)]
        private static extern void dnn_Net_setInputShape_10(IntPtr nativeObj, string inputName, IntPtr shape_mat_nativeObj);

        // C++:  Mat cv::dnn::Net::forward(String outputName = String())
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Net_forward_10(IntPtr nativeObj, string outputName);
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Net_forward_11(IntPtr nativeObj);

        // C++:  void cv::dnn::Net::forward(vector_Mat& outputBlobs, String outputName = String())
        [DllImport(LIBNAME)]
        private static extern void dnn_Net_forward_12(IntPtr nativeObj, IntPtr outputBlobs_mat_nativeObj, string outputName);
        [DllImport(LIBNAME)]
        private static extern void dnn_Net_forward_13(IntPtr nativeObj, IntPtr outputBlobs_mat_nativeObj);

        // C++:  void cv::dnn::Net::forward(vector_Mat& outputBlobs, vector_String outBlobNames)
        [DllImport(LIBNAME)]
        private static extern void dnn_Net_forward_14(IntPtr nativeObj, IntPtr outputBlobs_mat_nativeObj, IntPtr outBlobNames_mat_nativeObj);

        // C++:  void cv::dnn::Net::forward(vector_vector_Mat& outputBlobs, vector_String outBlobNames)
        [DllImport(LIBNAME)]
        private static extern void dnn_Net_forwardAndRetrieve_10(IntPtr nativeObj, IntPtr outputBlobs_mat_nativeObj, IntPtr outBlobNames_mat_nativeObj);

        // C++:  void cv::dnn::Net::setPreferableBackend(int backendId)
        [DllImport(LIBNAME)]
        private static extern void dnn_Net_setPreferableBackend_10(IntPtr nativeObj, int backendId);

        // C++:  void cv::dnn::Net::setPreferableTarget(int targetId)
        [DllImport(LIBNAME)]
        private static extern void dnn_Net_setPreferableTarget_10(IntPtr nativeObj, int targetId);

        // C++:  void cv::dnn::Net::finalizeNet()
        [DllImport(LIBNAME)]
        private static extern void dnn_Net_finalizeNet_10(IntPtr nativeObj);

        // C++:  void cv::dnn::Net::setInput(Mat blob, String name = "", double scalefactor = 1.0, Scalar mean = Scalar())
        [DllImport(LIBNAME)]
        private static extern void dnn_Net_setInput_10(IntPtr nativeObj, IntPtr blob_nativeObj, string name, double scalefactor, double mean_val0, double mean_val1, double mean_val2, double mean_val3);
        [DllImport(LIBNAME)]
        private static extern void dnn_Net_setInput_11(IntPtr nativeObj, IntPtr blob_nativeObj, string name, double scalefactor);
        [DllImport(LIBNAME)]
        private static extern void dnn_Net_setInput_12(IntPtr nativeObj, IntPtr blob_nativeObj, string name);
        [DllImport(LIBNAME)]
        private static extern void dnn_Net_setInput_13(IntPtr nativeObj, IntPtr blob_nativeObj);

        // C++:  void cv::dnn::Net::setParam(int layer, int numParam, Mat blob)
        [DllImport(LIBNAME)]
        private static extern void dnn_Net_setParam_10(IntPtr nativeObj, int layer, int numParam, IntPtr blob_nativeObj);

        // C++:  void cv::dnn::Net::setParam(String layerName, int numParam, Mat blob)
        [DllImport(LIBNAME)]
        private static extern void dnn_Net_setParam_11(IntPtr nativeObj, string layerName, int numParam, IntPtr blob_nativeObj);

        // C++:  Mat cv::dnn::Net::getParam(int layer, int numParam = 0)
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Net_getParam_10(IntPtr nativeObj, int layer, int numParam);
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Net_getParam_11(IntPtr nativeObj, int layer);

        // C++:  Mat cv::dnn::Net::getParam(String layerName, int numParam = 0)
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Net_getParam_12(IntPtr nativeObj, string layerName, int numParam);
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Net_getParam_13(IntPtr nativeObj, string layerName);

        // C++:  vector_int cv::dnn::Net::getUnconnectedOutLayers()
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Net_getUnconnectedOutLayers_10(IntPtr nativeObj);

        // C++:  vector_String cv::dnn::Net::getUnconnectedOutLayersNames()
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Net_getUnconnectedOutLayersNames_10(IntPtr nativeObj);

        // C++:  void cv::dnn::Net::getLayerShapes(vector_MatShape netInputShapes, vector_int netInputTypes, int layerId, vector_MatShape& inLayerShapes, vector_MatShape& outLayerShapes)
        [DllImport(LIBNAME)]
        private static extern void dnn_Net_getLayerShapes_10(IntPtr nativeObj, IntPtr netInputShapes_mat_nativeObj, IntPtr netInputTypes_mat_nativeObj, int layerId, IntPtr inLayerShapes_mat_nativeObj, IntPtr outLayerShapes_mat_nativeObj);

        // C++:  int64 cv::dnn::Net::getFLOPS(vector_MatShape netInputShapes, vector_int netInputTypes)
        [DllImport(LIBNAME)]
        private static extern long dnn_Net_getFLOPS_10(IntPtr nativeObj, IntPtr netInputShapes_mat_nativeObj, IntPtr netInputTypes_mat_nativeObj);

        // C++:  void cv::dnn::Net::getLayerTypes(vector_String& layersTypes)
        [DllImport(LIBNAME)]
        private static extern void dnn_Net_getLayerTypes_10(IntPtr nativeObj, IntPtr layersTypes_mat_nativeObj);

        // C++:  int cv::dnn::Net::getLayersCount(String layerType)
        [DllImport(LIBNAME)]
        private static extern int dnn_Net_getLayersCount_10(IntPtr nativeObj, string layerType);

        // C++:  void cv::dnn::Net::getMemoryConsumption(vector_MatShape netInputShapes, vector_int netInputTypes, size_t& weights, size_t& blobs)
        [DllImport(LIBNAME)]
        private static extern void dnn_Net_getMemoryConsumption_10(IntPtr nativeObj, IntPtr netInputShapes_mat_nativeObj, IntPtr netInputTypes_mat_nativeObj, double[] weights_out, double[] blobs_out);

        // C++:  void cv::dnn::Net::enableFusion(bool fusion)
        [DllImport(LIBNAME)]
        private static extern void dnn_Net_enableFusion_10(IntPtr nativeObj, [MarshalAs(UnmanagedType.U1)] bool fusion);

        // C++:  void cv::dnn::Net::enableWinograd(bool useWinograd)
        [DllImport(LIBNAME)]
        private static extern void dnn_Net_enableWinograd_10(IntPtr nativeObj, [MarshalAs(UnmanagedType.U1)] bool useWinograd);

        // C++:  void cv::dnn::Net::enableTF32(bool useTF32)
        [DllImport(LIBNAME)]
        private static extern void dnn_Net_enableTF32_10(IntPtr nativeObj, [MarshalAs(UnmanagedType.U1)] bool useTF32);

        // C++:  int64 cv::dnn::Net::getPerfProfile(vector_double& timings)
        [DllImport(LIBNAME)]
        private static extern long dnn_Net_getPerfProfile_10(IntPtr nativeObj, IntPtr timings_mat_nativeObj);

        // C++:  void cv::dnn::Net::enableKVCache()
        [DllImport(LIBNAME)]
        private static extern void dnn_Net_enableKVCache_10(IntPtr nativeObj);

        // C++:  void cv::dnn::Net::disableKVCache()
        [DllImport(LIBNAME)]
        private static extern void dnn_Net_disableKVCache_10(IntPtr nativeObj);

        // C++:  void cv::dnn::Net::resetKVCache()
        [DllImport(LIBNAME)]
        private static extern void dnn_Net_resetKVCache_10(IntPtr nativeObj);

        // C++:  void cv::dnn::Net::reserveKVCache(int maxSequenceLength)
        [DllImport(LIBNAME)]
        private static extern void dnn_Net_reserveKVCache_10(IntPtr nativeObj, int maxSequenceLength);

        // C++:  void cv::dnn::Net::getPerfProfile(vector_string& names, vector_string& timems, vector_string& counts)
        [DllImport(LIBNAME)]
        private static extern void dnn_Net_getPerfProfile_11(IntPtr nativeObj, IntPtr names_mat_nativeObj, IntPtr timems_mat_nativeObj, IntPtr counts_mat_nativeObj);

        // C++:  void cv::dnn::Net::printPerfProfile()
        [DllImport(LIBNAME)]
        private static extern void dnn_Net_printPerfProfile_10(IntPtr nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void dnn_Net_delete(IntPtr nativeObj);

    }
}

#endif
