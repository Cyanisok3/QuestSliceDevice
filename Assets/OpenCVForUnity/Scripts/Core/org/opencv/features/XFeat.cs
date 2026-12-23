
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.FeaturesModule
{

    // C++: class XFeat
    /// <summary>
    ///  XFeat feature detector and descriptor, based on a DNN model.
    /// </summary>
    /// <remarks>
    ///  XFeat is a compact learned local-feature extractor. This class wraps an ONNX export through
    ///  cv::dnn::Net and exposes score-map detections with 64-D float descriptors under the standard
    ///  cv::Feature2D interface.
    ///  
    ///  The class assumes the ONNX model has a single grayscale input tensor N×1×H×W in [0, 1] and
    ///  returns descriptor and score maps. The descriptor map must have 64 channels, and the keypoint
    ///  logit map must have either 64 channels (no extra class) or 65 channels, where the last channel
    ///  is treated as a dustbin/background class used only in softmax normalization. Images are resized
    ///  with preserved aspect ratio and padded to the configured network input size.
    /// </remarks>
    public partial class XFeat : Feature2D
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
                        features_XFeat_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal XFeat(IntPtr addr) : base(addr)
        {

        }

        // internal usage only
        public static new XFeat __fromPtr__(IntPtr addr)
        {
            return new XFeat(addr);
        }

        //
        // C++: static Ptr_XFeat cv::XFeat::create(String modelPath, int maxKeypoints = -1, float scoreThreshold = 0.5f, Size inputSize = Size(640, 640), int backendId = 0, int targetId = 0)
        //

        /// <summary>
        ///  Creates an XFeat detector.
        /// </summary>
        /// <param name="modelPath">
        /// Path to the XFeat ONNX model.
        /// </param>
        /// <param name="maxKeypoints">
        /// Maximum number of keypoints to return per image. The strongest
        ///                          responses are kept; -1 keeps all detections.
        /// </param>
        /// <param name="scoreThreshold">
        /// Discard keypoints with network score not greater than this value.
        /// </param>
        /// <param name="inputSize">
        /// Input size fed to the network, default Size(640, 640).
        /// </param>
        /// <param name="backendId">
        /// DNN backend identifier (see cv::dnn::Backend); 0 = DNN_BACKEND_DEFAULT.
        /// </param>
        /// <param name="targetId">
        /// DNN target identifier (see cv::dnn::Target);  0 = DNN_TARGET_CPU.
        /// </param>
        public static XFeat create(string modelPath, int maxKeypoints, float scoreThreshold, Size inputSize, int backendId, int targetId)
        {

            return XFeat.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_XFeat_create_10(modelPath, maxKeypoints, scoreThreshold, inputSize.width, inputSize.height, backendId, targetId)));

        }

        /// <summary>
        ///  Creates an XFeat detector.
        /// </summary>
        /// <param name="modelPath">
        /// Path to the XFeat ONNX model.
        /// </param>
        /// <param name="maxKeypoints">
        /// Maximum number of keypoints to return per image. The strongest
        ///                          responses are kept; -1 keeps all detections.
        /// </param>
        /// <param name="scoreThreshold">
        /// Discard keypoints with network score not greater than this value.
        /// </param>
        /// <param name="inputSize">
        /// Input size fed to the network, default Size(640, 640).
        /// </param>
        /// <param name="backendId">
        /// DNN backend identifier (see cv::dnn::Backend); 0 = DNN_BACKEND_DEFAULT.
        /// </param>
        /// <param name="targetId">
        /// DNN target identifier (see cv::dnn::Target);  0 = DNN_TARGET_CPU.
        /// </param>
        public static XFeat create(string modelPath, int maxKeypoints, float scoreThreshold, Size inputSize, int backendId)
        {

            return XFeat.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_XFeat_create_11(modelPath, maxKeypoints, scoreThreshold, inputSize.width, inputSize.height, backendId)));

        }

        /// <summary>
        ///  Creates an XFeat detector.
        /// </summary>
        /// <param name="modelPath">
        /// Path to the XFeat ONNX model.
        /// </param>
        /// <param name="maxKeypoints">
        /// Maximum number of keypoints to return per image. The strongest
        ///                          responses are kept; -1 keeps all detections.
        /// </param>
        /// <param name="scoreThreshold">
        /// Discard keypoints with network score not greater than this value.
        /// </param>
        /// <param name="inputSize">
        /// Input size fed to the network, default Size(640, 640).
        /// </param>
        /// <param name="backendId">
        /// DNN backend identifier (see cv::dnn::Backend); 0 = DNN_BACKEND_DEFAULT.
        /// </param>
        /// <param name="targetId">
        /// DNN target identifier (see cv::dnn::Target);  0 = DNN_TARGET_CPU.
        /// </param>
        public static XFeat create(string modelPath, int maxKeypoints, float scoreThreshold, Size inputSize)
        {

            return XFeat.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_XFeat_create_12(modelPath, maxKeypoints, scoreThreshold, inputSize.width, inputSize.height)));

        }

        /// <summary>
        ///  Creates an XFeat detector.
        /// </summary>
        /// <param name="modelPath">
        /// Path to the XFeat ONNX model.
        /// </param>
        /// <param name="maxKeypoints">
        /// Maximum number of keypoints to return per image. The strongest
        ///                          responses are kept; -1 keeps all detections.
        /// </param>
        /// <param name="scoreThreshold">
        /// Discard keypoints with network score not greater than this value.
        /// </param>
        /// <param name="inputSize">
        /// Input size fed to the network, default Size(640, 640).
        /// </param>
        /// <param name="backendId">
        /// DNN backend identifier (see cv::dnn::Backend); 0 = DNN_BACKEND_DEFAULT.
        /// </param>
        /// <param name="targetId">
        /// DNN target identifier (see cv::dnn::Target);  0 = DNN_TARGET_CPU.
        /// </param>
        public static XFeat create(string modelPath, int maxKeypoints, float scoreThreshold)
        {

            return XFeat.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_XFeat_create_13(modelPath, maxKeypoints, scoreThreshold)));

        }

        /// <summary>
        ///  Creates an XFeat detector.
        /// </summary>
        /// <param name="modelPath">
        /// Path to the XFeat ONNX model.
        /// </param>
        /// <param name="maxKeypoints">
        /// Maximum number of keypoints to return per image. The strongest
        ///                          responses are kept; -1 keeps all detections.
        /// </param>
        /// <param name="scoreThreshold">
        /// Discard keypoints with network score not greater than this value.
        /// </param>
        /// <param name="inputSize">
        /// Input size fed to the network, default Size(640, 640).
        /// </param>
        /// <param name="backendId">
        /// DNN backend identifier (see cv::dnn::Backend); 0 = DNN_BACKEND_DEFAULT.
        /// </param>
        /// <param name="targetId">
        /// DNN target identifier (see cv::dnn::Target);  0 = DNN_TARGET_CPU.
        /// </param>
        public static XFeat create(string modelPath, int maxKeypoints)
        {

            return XFeat.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_XFeat_create_14(modelPath, maxKeypoints)));

        }

        /// <summary>
        ///  Creates an XFeat detector.
        /// </summary>
        /// <param name="modelPath">
        /// Path to the XFeat ONNX model.
        /// </param>
        /// <param name="maxKeypoints">
        /// Maximum number of keypoints to return per image. The strongest
        ///                          responses are kept; -1 keeps all detections.
        /// </param>
        /// <param name="scoreThreshold">
        /// Discard keypoints with network score not greater than this value.
        /// </param>
        /// <param name="inputSize">
        /// Input size fed to the network, default Size(640, 640).
        /// </param>
        /// <param name="backendId">
        /// DNN backend identifier (see cv::dnn::Backend); 0 = DNN_BACKEND_DEFAULT.
        /// </param>
        /// <param name="targetId">
        /// DNN target identifier (see cv::dnn::Target);  0 = DNN_TARGET_CPU.
        /// </param>
        public static XFeat create(string modelPath)
        {

            return XFeat.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_XFeat_create_15(modelPath)));

        }

        //
        // C++: static Ptr_XFeat cv::XFeat::create(vector_uchar bufferModel, int maxKeypoints = -1, float scoreThreshold = 0.5f, Size inputSize = Size(640, 640), int backendId = 0, int targetId = 0)
        //

        /// <summary>
        ///  Creates an XFeat detector from an in-memory model buffer.
        /// </summary>
        public static XFeat createFromMemory(MatOfByte bufferModel, int maxKeypoints, float scoreThreshold, Size inputSize, int backendId, int targetId)
        {
            bufferModel?.ThrowIfDisposed();
            Mat bufferModel_mat = bufferModel;
            return XFeat.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_XFeat_createFromMemory_10(bufferModel_mat._nativeObj, maxKeypoints, scoreThreshold, inputSize.width, inputSize.height, backendId, targetId)));

        }

        /// <summary>
        ///  Creates an XFeat detector from an in-memory model buffer.
        /// </summary>
        public static XFeat createFromMemory(MatOfByte bufferModel, int maxKeypoints, float scoreThreshold, Size inputSize, int backendId)
        {
            bufferModel?.ThrowIfDisposed();
            Mat bufferModel_mat = bufferModel;
            return XFeat.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_XFeat_createFromMemory_11(bufferModel_mat._nativeObj, maxKeypoints, scoreThreshold, inputSize.width, inputSize.height, backendId)));

        }

        /// <summary>
        ///  Creates an XFeat detector from an in-memory model buffer.
        /// </summary>
        public static XFeat createFromMemory(MatOfByte bufferModel, int maxKeypoints, float scoreThreshold, Size inputSize)
        {
            bufferModel?.ThrowIfDisposed();
            Mat bufferModel_mat = bufferModel;
            return XFeat.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_XFeat_createFromMemory_12(bufferModel_mat._nativeObj, maxKeypoints, scoreThreshold, inputSize.width, inputSize.height)));

        }

        /// <summary>
        ///  Creates an XFeat detector from an in-memory model buffer.
        /// </summary>
        public static XFeat createFromMemory(MatOfByte bufferModel, int maxKeypoints, float scoreThreshold)
        {
            bufferModel?.ThrowIfDisposed();
            Mat bufferModel_mat = bufferModel;
            return XFeat.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_XFeat_createFromMemory_13(bufferModel_mat._nativeObj, maxKeypoints, scoreThreshold)));

        }

        /// <summary>
        ///  Creates an XFeat detector from an in-memory model buffer.
        /// </summary>
        public static XFeat createFromMemory(MatOfByte bufferModel, int maxKeypoints)
        {
            bufferModel?.ThrowIfDisposed();
            Mat bufferModel_mat = bufferModel;
            return XFeat.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_XFeat_createFromMemory_14(bufferModel_mat._nativeObj, maxKeypoints)));

        }

        /// <summary>
        ///  Creates an XFeat detector from an in-memory model buffer.
        /// </summary>
        public static XFeat createFromMemory(MatOfByte bufferModel)
        {
            bufferModel?.ThrowIfDisposed();
            Mat bufferModel_mat = bufferModel;
            return XFeat.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_XFeat_createFromMemory_15(bufferModel_mat._nativeObj)));

        }

        //
        // C++:  void cv::XFeat::setMaxKeypoints(int maxKeypoints)
        //

        public void setMaxKeypoints(int maxKeypoints)
        {
            ThrowIfDisposed();

            features_XFeat_setMaxKeypoints_10(_nativeObj, maxKeypoints);

        }

        //
        // C++:  int cv::XFeat::getMaxKeypoints()
        //

        public int getMaxKeypoints()
        {
            ThrowIfDisposed();

            return features_XFeat_getMaxKeypoints_10(_nativeObj);

        }

        //
        // C++:  void cv::XFeat::setScoreThreshold(float threshold)
        //

        public void setScoreThreshold(float threshold)
        {
            ThrowIfDisposed();

            features_XFeat_setScoreThreshold_10(_nativeObj, threshold);

        }

        //
        // C++:  float cv::XFeat::getScoreThreshold()
        //

        public float getScoreThreshold()
        {
            ThrowIfDisposed();

            return features_XFeat_getScoreThreshold_10(_nativeObj);

        }

        //
        // C++:  void cv::XFeat::setInputSize(Size inputSize)
        //

        public void setInputSize(Size inputSize)
        {
            ThrowIfDisposed();

            features_XFeat_setInputSize_10(_nativeObj, inputSize.width, inputSize.height);

        }

        //
        // C++:  Size cv::XFeat::getInputSize()
        //

        public Size getInputSize()
        {
            ThrowIfDisposed();

            double[] tmpArray = new double[2];
            features_XFeat_getInputSize_10(_nativeObj, tmpArray);
            Size retVal = new Size(tmpArray);

            return retVal;
        }

        //
        // C++:  String cv::XFeat::getDefaultName()
        //

        public override string getDefaultName()
        {
            ThrowIfDisposed();

            IntPtr strPtr = DisposableObject.ThrowIfNullIntPtr(DisposableObject.ThrowIfNullIntPtr(features_XFeat_getDefaultName_10(_nativeObj)));
            string retVal = Marshal.PtrToStringAnsi(strPtr);
            InternalUtils.FreeStringCopy(strPtr);

            return retVal;
        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++: static Ptr_XFeat cv::XFeat::create(String modelPath, int maxKeypoints = -1, float scoreThreshold = 0.5f, Size inputSize = Size(640, 640), int backendId = 0, int targetId = 0)
        [DllImport(LIBNAME)]
        private static extern IntPtr features_XFeat_create_10(string modelPath, int maxKeypoints, float scoreThreshold, double inputSize_width, double inputSize_height, int backendId, int targetId);
        [DllImport(LIBNAME)]
        private static extern IntPtr features_XFeat_create_11(string modelPath, int maxKeypoints, float scoreThreshold, double inputSize_width, double inputSize_height, int backendId);
        [DllImport(LIBNAME)]
        private static extern IntPtr features_XFeat_create_12(string modelPath, int maxKeypoints, float scoreThreshold, double inputSize_width, double inputSize_height);
        [DllImport(LIBNAME)]
        private static extern IntPtr features_XFeat_create_13(string modelPath, int maxKeypoints, float scoreThreshold);
        [DllImport(LIBNAME)]
        private static extern IntPtr features_XFeat_create_14(string modelPath, int maxKeypoints);
        [DllImport(LIBNAME)]
        private static extern IntPtr features_XFeat_create_15(string modelPath);

        // C++: static Ptr_XFeat cv::XFeat::create(vector_uchar bufferModel, int maxKeypoints = -1, float scoreThreshold = 0.5f, Size inputSize = Size(640, 640), int backendId = 0, int targetId = 0)
        [DllImport(LIBNAME)]
        private static extern IntPtr features_XFeat_createFromMemory_10(IntPtr bufferModel_mat_nativeObj, int maxKeypoints, float scoreThreshold, double inputSize_width, double inputSize_height, int backendId, int targetId);
        [DllImport(LIBNAME)]
        private static extern IntPtr features_XFeat_createFromMemory_11(IntPtr bufferModel_mat_nativeObj, int maxKeypoints, float scoreThreshold, double inputSize_width, double inputSize_height, int backendId);
        [DllImport(LIBNAME)]
        private static extern IntPtr features_XFeat_createFromMemory_12(IntPtr bufferModel_mat_nativeObj, int maxKeypoints, float scoreThreshold, double inputSize_width, double inputSize_height);
        [DllImport(LIBNAME)]
        private static extern IntPtr features_XFeat_createFromMemory_13(IntPtr bufferModel_mat_nativeObj, int maxKeypoints, float scoreThreshold);
        [DllImport(LIBNAME)]
        private static extern IntPtr features_XFeat_createFromMemory_14(IntPtr bufferModel_mat_nativeObj, int maxKeypoints);
        [DllImport(LIBNAME)]
        private static extern IntPtr features_XFeat_createFromMemory_15(IntPtr bufferModel_mat_nativeObj);

        // C++:  void cv::XFeat::setMaxKeypoints(int maxKeypoints)
        [DllImport(LIBNAME)]
        private static extern void features_XFeat_setMaxKeypoints_10(IntPtr nativeObj, int maxKeypoints);

        // C++:  int cv::XFeat::getMaxKeypoints()
        [DllImport(LIBNAME)]
        private static extern int features_XFeat_getMaxKeypoints_10(IntPtr nativeObj);

        // C++:  void cv::XFeat::setScoreThreshold(float threshold)
        [DllImport(LIBNAME)]
        private static extern void features_XFeat_setScoreThreshold_10(IntPtr nativeObj, float threshold);

        // C++:  float cv::XFeat::getScoreThreshold()
        [DllImport(LIBNAME)]
        private static extern float features_XFeat_getScoreThreshold_10(IntPtr nativeObj);

        // C++:  void cv::XFeat::setInputSize(Size inputSize)
        [DllImport(LIBNAME)]
        private static extern void features_XFeat_setInputSize_10(IntPtr nativeObj, double inputSize_width, double inputSize_height);

        // C++:  Size cv::XFeat::getInputSize()
        [DllImport(LIBNAME)]
        private static extern void features_XFeat_getInputSize_10(IntPtr nativeObj, double[] retVal);

        // C++:  String cv::XFeat::getDefaultName()
        [DllImport(LIBNAME)]
        private static extern IntPtr features_XFeat_getDefaultName_10(IntPtr nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void features_XFeat_delete(IntPtr nativeObj);

    }
}
