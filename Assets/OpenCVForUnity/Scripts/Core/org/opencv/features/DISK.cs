
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.FeaturesModule
{

    // C++: class DISK
    /// <summary>
    ///  DISK feature detector and descriptor, based on a DNN model.
    /// </summary>
    /// <remarks>
    ///  DISK (Deep Image Structure and Keypoints) is a learned local-feature pipeline that produces
    ///  keypoints and 128-D L2-normalized descriptors via a single forward pass through a fully
    ///  convolutional network. This class wraps an ONNX export of the pre-trained DISK model through
    ///  cv::dnn::Net and exposes it under the standard cv::Feature2D interface so it can be used as
    ///  a drop-in alternative to SIFT/ORB.
    ///  
    ///  The class assumes the ONNX model has a single input named `image` taking an N×3×H×W float32
    ///  tensor in [0, 1] (RGB channel order) and three outputs named `keypoints` (N×2), `scores` (N)
    ///  and `descriptors` (N×128).
    /// </remarks>
    public partial class DISK : Feature2D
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
                        features_DISK_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal DISK(IntPtr addr) : base(addr)
        {

        }

        // internal usage only
        public static new DISK __fromPtr__(IntPtr addr)
        {
            return new DISK(addr);
        }

        //
        // C++: static Ptr_DISK cv::DISK::create(String modelPath, int maxKeypoints = -1, float scoreThreshold = 0.0f, Size imageSize = Size(), int backendId = 0, int targetId = 0)
        //

        /// <summary>
        ///  Creates a DISK detector.
        /// </summary>
        /// <param name="modelPath">
        /// Path to the DISK ONNX model.
        /// </param>
        /// <param name="maxKeypoints">
        /// Maximum number of keypoints to return per image. The strongest
        ///                          responses (by network score) are kept; -1 keeps all detections.
        /// </param>
        /// <param name="scoreThreshold">
        /// Discard keypoints with network score strictly below this value.
        /// </param>
        /// <param name="imageSize">
        /// Target input size (width, height) fed to the network. Use Size()
        ///                       (the default) to fall back to the network's expected fixed input
        ///                       shape of 1024x1024. When overriding, both dimensions must be
        ///                       positive multiples of 16, since DISK downsamples by a factor of 16.
        /// </param>
        /// <param name="backendId">
        /// DNN backend identifier (see cv::dnn::Backend); 0 = DNN_BACKEND_DEFAULT.
        /// </param>
        /// <param name="targetId">
        /// DNN target identifier (see cv::dnn::Target);  0 = DNN_TARGET_CPU.
        /// </param>
        public static DISK create(string modelPath, int maxKeypoints, float scoreThreshold, Size imageSize, int backendId, int targetId)
        {

            return DISK.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_DISK_create_10(modelPath, maxKeypoints, scoreThreshold, imageSize.width, imageSize.height, backendId, targetId)));

        }

        /// <summary>
        ///  Creates a DISK detector.
        /// </summary>
        /// <param name="modelPath">
        /// Path to the DISK ONNX model.
        /// </param>
        /// <param name="maxKeypoints">
        /// Maximum number of keypoints to return per image. The strongest
        ///                          responses (by network score) are kept; -1 keeps all detections.
        /// </param>
        /// <param name="scoreThreshold">
        /// Discard keypoints with network score strictly below this value.
        /// </param>
        /// <param name="imageSize">
        /// Target input size (width, height) fed to the network. Use Size()
        ///                       (the default) to fall back to the network's expected fixed input
        ///                       shape of 1024x1024. When overriding, both dimensions must be
        ///                       positive multiples of 16, since DISK downsamples by a factor of 16.
        /// </param>
        /// <param name="backendId">
        /// DNN backend identifier (see cv::dnn::Backend); 0 = DNN_BACKEND_DEFAULT.
        /// </param>
        /// <param name="targetId">
        /// DNN target identifier (see cv::dnn::Target);  0 = DNN_TARGET_CPU.
        /// </param>
        public static DISK create(string modelPath, int maxKeypoints, float scoreThreshold, Size imageSize, int backendId)
        {

            return DISK.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_DISK_create_11(modelPath, maxKeypoints, scoreThreshold, imageSize.width, imageSize.height, backendId)));

        }

        /// <summary>
        ///  Creates a DISK detector.
        /// </summary>
        /// <param name="modelPath">
        /// Path to the DISK ONNX model.
        /// </param>
        /// <param name="maxKeypoints">
        /// Maximum number of keypoints to return per image. The strongest
        ///                          responses (by network score) are kept; -1 keeps all detections.
        /// </param>
        /// <param name="scoreThreshold">
        /// Discard keypoints with network score strictly below this value.
        /// </param>
        /// <param name="imageSize">
        /// Target input size (width, height) fed to the network. Use Size()
        ///                       (the default) to fall back to the network's expected fixed input
        ///                       shape of 1024x1024. When overriding, both dimensions must be
        ///                       positive multiples of 16, since DISK downsamples by a factor of 16.
        /// </param>
        /// <param name="backendId">
        /// DNN backend identifier (see cv::dnn::Backend); 0 = DNN_BACKEND_DEFAULT.
        /// </param>
        /// <param name="targetId">
        /// DNN target identifier (see cv::dnn::Target);  0 = DNN_TARGET_CPU.
        /// </param>
        public static DISK create(string modelPath, int maxKeypoints, float scoreThreshold, Size imageSize)
        {

            return DISK.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_DISK_create_12(modelPath, maxKeypoints, scoreThreshold, imageSize.width, imageSize.height)));

        }

        /// <summary>
        ///  Creates a DISK detector.
        /// </summary>
        /// <param name="modelPath">
        /// Path to the DISK ONNX model.
        /// </param>
        /// <param name="maxKeypoints">
        /// Maximum number of keypoints to return per image. The strongest
        ///                          responses (by network score) are kept; -1 keeps all detections.
        /// </param>
        /// <param name="scoreThreshold">
        /// Discard keypoints with network score strictly below this value.
        /// </param>
        /// <param name="imageSize">
        /// Target input size (width, height) fed to the network. Use Size()
        ///                       (the default) to fall back to the network's expected fixed input
        ///                       shape of 1024x1024. When overriding, both dimensions must be
        ///                       positive multiples of 16, since DISK downsamples by a factor of 16.
        /// </param>
        /// <param name="backendId">
        /// DNN backend identifier (see cv::dnn::Backend); 0 = DNN_BACKEND_DEFAULT.
        /// </param>
        /// <param name="targetId">
        /// DNN target identifier (see cv::dnn::Target);  0 = DNN_TARGET_CPU.
        /// </param>
        public static DISK create(string modelPath, int maxKeypoints, float scoreThreshold)
        {

            return DISK.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_DISK_create_13(modelPath, maxKeypoints, scoreThreshold)));

        }

        /// <summary>
        ///  Creates a DISK detector.
        /// </summary>
        /// <param name="modelPath">
        /// Path to the DISK ONNX model.
        /// </param>
        /// <param name="maxKeypoints">
        /// Maximum number of keypoints to return per image. The strongest
        ///                          responses (by network score) are kept; -1 keeps all detections.
        /// </param>
        /// <param name="scoreThreshold">
        /// Discard keypoints with network score strictly below this value.
        /// </param>
        /// <param name="imageSize">
        /// Target input size (width, height) fed to the network. Use Size()
        ///                       (the default) to fall back to the network's expected fixed input
        ///                       shape of 1024x1024. When overriding, both dimensions must be
        ///                       positive multiples of 16, since DISK downsamples by a factor of 16.
        /// </param>
        /// <param name="backendId">
        /// DNN backend identifier (see cv::dnn::Backend); 0 = DNN_BACKEND_DEFAULT.
        /// </param>
        /// <param name="targetId">
        /// DNN target identifier (see cv::dnn::Target);  0 = DNN_TARGET_CPU.
        /// </param>
        public static DISK create(string modelPath, int maxKeypoints)
        {

            return DISK.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_DISK_create_14(modelPath, maxKeypoints)));

        }

        /// <summary>
        ///  Creates a DISK detector.
        /// </summary>
        /// <param name="modelPath">
        /// Path to the DISK ONNX model.
        /// </param>
        /// <param name="maxKeypoints">
        /// Maximum number of keypoints to return per image. The strongest
        ///                          responses (by network score) are kept; -1 keeps all detections.
        /// </param>
        /// <param name="scoreThreshold">
        /// Discard keypoints with network score strictly below this value.
        /// </param>
        /// <param name="imageSize">
        /// Target input size (width, height) fed to the network. Use Size()
        ///                       (the default) to fall back to the network's expected fixed input
        ///                       shape of 1024x1024. When overriding, both dimensions must be
        ///                       positive multiples of 16, since DISK downsamples by a factor of 16.
        /// </param>
        /// <param name="backendId">
        /// DNN backend identifier (see cv::dnn::Backend); 0 = DNN_BACKEND_DEFAULT.
        /// </param>
        /// <param name="targetId">
        /// DNN target identifier (see cv::dnn::Target);  0 = DNN_TARGET_CPU.
        /// </param>
        public static DISK create(string modelPath)
        {

            return DISK.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_DISK_create_15(modelPath)));

        }

        //
        // C++: static Ptr_DISK cv::DISK::create(vector_uchar bufferModel, int maxKeypoints = -1, float scoreThreshold = 0.0f, Size imageSize = Size(), int backendId = 0, int targetId = 0)
        //

        /// <summary>
        ///  Creates a DISK detector from an in-memory model buffer.
        /// </summary>
        /// <remarks>
        ///      This overload loads the DISK ONNX model from a buffer instead of a file on disk. It is
        ///      intended for cases where the model is read from application resources (for example Android
        ///      assets) and is not available as a path on the filesystem.
        /// </remarks>
        /// <param name="bufferModel">
        /// A buffer containing the contents of the DISK ONNX model.
        /// </param>
        /// <param name="maxKeypoints">
        /// Maximum number of keypoints to return per image. The strongest
        ///                          responses (by network score) are kept; -1 keeps all detections.
        /// </param>
        /// <param name="scoreThreshold">
        /// Discard keypoints with network score strictly below this value.
        /// </param>
        /// <param name="imageSize">
        /// Target input size (width, height) fed to the network. Use Size()
        ///                       (the default) to fall back to the network's expected fixed input
        ///                       shape of 1024x1024. When overriding, both dimensions must be
        ///                       positive multiples of 16, since DISK downsamples by a factor of 16.
        /// </param>
        /// <param name="backendId">
        /// DNN backend identifier (see cv::dnn::Backend); 0 = DNN_BACKEND_DEFAULT.
        /// </param>
        /// <param name="targetId">
        /// DNN target identifier (see cv::dnn::Target);  0 = DNN_TARGET_CPU.
        /// </param>
        /// <remarks>
        ///      @note In C++ this is an overload of @ref create. The Python/Java/Objective-C bindings expose
        ///            it as `createFromMemory`, because Objective-C selectors are not disambiguated by argument
        ///            type and would otherwise clash with the file-path @ref create.
        /// </remarks>
        public static DISK createFromMemory(MatOfByte bufferModel, int maxKeypoints, float scoreThreshold, Size imageSize, int backendId, int targetId)
        {
            bufferModel?.ThrowIfDisposed();
            Mat bufferModel_mat = bufferModel;
            return DISK.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_DISK_createFromMemory_10(bufferModel_mat._nativeObj, maxKeypoints, scoreThreshold, imageSize.width, imageSize.height, backendId, targetId)));

        }

        /// <summary>
        ///  Creates a DISK detector from an in-memory model buffer.
        /// </summary>
        /// <remarks>
        ///      This overload loads the DISK ONNX model from a buffer instead of a file on disk. It is
        ///      intended for cases where the model is read from application resources (for example Android
        ///      assets) and is not available as a path on the filesystem.
        /// </remarks>
        /// <param name="bufferModel">
        /// A buffer containing the contents of the DISK ONNX model.
        /// </param>
        /// <param name="maxKeypoints">
        /// Maximum number of keypoints to return per image. The strongest
        ///                          responses (by network score) are kept; -1 keeps all detections.
        /// </param>
        /// <param name="scoreThreshold">
        /// Discard keypoints with network score strictly below this value.
        /// </param>
        /// <param name="imageSize">
        /// Target input size (width, height) fed to the network. Use Size()
        ///                       (the default) to fall back to the network's expected fixed input
        ///                       shape of 1024x1024. When overriding, both dimensions must be
        ///                       positive multiples of 16, since DISK downsamples by a factor of 16.
        /// </param>
        /// <param name="backendId">
        /// DNN backend identifier (see cv::dnn::Backend); 0 = DNN_BACKEND_DEFAULT.
        /// </param>
        /// <param name="targetId">
        /// DNN target identifier (see cv::dnn::Target);  0 = DNN_TARGET_CPU.
        /// </param>
        /// <remarks>
        ///      @note In C++ this is an overload of @ref create. The Python/Java/Objective-C bindings expose
        ///            it as `createFromMemory`, because Objective-C selectors are not disambiguated by argument
        ///            type and would otherwise clash with the file-path @ref create.
        /// </remarks>
        public static DISK createFromMemory(MatOfByte bufferModel, int maxKeypoints, float scoreThreshold, Size imageSize, int backendId)
        {
            bufferModel?.ThrowIfDisposed();
            Mat bufferModel_mat = bufferModel;
            return DISK.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_DISK_createFromMemory_11(bufferModel_mat._nativeObj, maxKeypoints, scoreThreshold, imageSize.width, imageSize.height, backendId)));

        }

        /// <summary>
        ///  Creates a DISK detector from an in-memory model buffer.
        /// </summary>
        /// <remarks>
        ///      This overload loads the DISK ONNX model from a buffer instead of a file on disk. It is
        ///      intended for cases where the model is read from application resources (for example Android
        ///      assets) and is not available as a path on the filesystem.
        /// </remarks>
        /// <param name="bufferModel">
        /// A buffer containing the contents of the DISK ONNX model.
        /// </param>
        /// <param name="maxKeypoints">
        /// Maximum number of keypoints to return per image. The strongest
        ///                          responses (by network score) are kept; -1 keeps all detections.
        /// </param>
        /// <param name="scoreThreshold">
        /// Discard keypoints with network score strictly below this value.
        /// </param>
        /// <param name="imageSize">
        /// Target input size (width, height) fed to the network. Use Size()
        ///                       (the default) to fall back to the network's expected fixed input
        ///                       shape of 1024x1024. When overriding, both dimensions must be
        ///                       positive multiples of 16, since DISK downsamples by a factor of 16.
        /// </param>
        /// <param name="backendId">
        /// DNN backend identifier (see cv::dnn::Backend); 0 = DNN_BACKEND_DEFAULT.
        /// </param>
        /// <param name="targetId">
        /// DNN target identifier (see cv::dnn::Target);  0 = DNN_TARGET_CPU.
        /// </param>
        /// <remarks>
        ///      @note In C++ this is an overload of @ref create. The Python/Java/Objective-C bindings expose
        ///            it as `createFromMemory`, because Objective-C selectors are not disambiguated by argument
        ///            type and would otherwise clash with the file-path @ref create.
        /// </remarks>
        public static DISK createFromMemory(MatOfByte bufferModel, int maxKeypoints, float scoreThreshold, Size imageSize)
        {
            bufferModel?.ThrowIfDisposed();
            Mat bufferModel_mat = bufferModel;
            return DISK.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_DISK_createFromMemory_12(bufferModel_mat._nativeObj, maxKeypoints, scoreThreshold, imageSize.width, imageSize.height)));

        }

        /// <summary>
        ///  Creates a DISK detector from an in-memory model buffer.
        /// </summary>
        /// <remarks>
        ///      This overload loads the DISK ONNX model from a buffer instead of a file on disk. It is
        ///      intended for cases where the model is read from application resources (for example Android
        ///      assets) and is not available as a path on the filesystem.
        /// </remarks>
        /// <param name="bufferModel">
        /// A buffer containing the contents of the DISK ONNX model.
        /// </param>
        /// <param name="maxKeypoints">
        /// Maximum number of keypoints to return per image. The strongest
        ///                          responses (by network score) are kept; -1 keeps all detections.
        /// </param>
        /// <param name="scoreThreshold">
        /// Discard keypoints with network score strictly below this value.
        /// </param>
        /// <param name="imageSize">
        /// Target input size (width, height) fed to the network. Use Size()
        ///                       (the default) to fall back to the network's expected fixed input
        ///                       shape of 1024x1024. When overriding, both dimensions must be
        ///                       positive multiples of 16, since DISK downsamples by a factor of 16.
        /// </param>
        /// <param name="backendId">
        /// DNN backend identifier (see cv::dnn::Backend); 0 = DNN_BACKEND_DEFAULT.
        /// </param>
        /// <param name="targetId">
        /// DNN target identifier (see cv::dnn::Target);  0 = DNN_TARGET_CPU.
        /// </param>
        /// <remarks>
        ///      @note In C++ this is an overload of @ref create. The Python/Java/Objective-C bindings expose
        ///            it as `createFromMemory`, because Objective-C selectors are not disambiguated by argument
        ///            type and would otherwise clash with the file-path @ref create.
        /// </remarks>
        public static DISK createFromMemory(MatOfByte bufferModel, int maxKeypoints, float scoreThreshold)
        {
            bufferModel?.ThrowIfDisposed();
            Mat bufferModel_mat = bufferModel;
            return DISK.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_DISK_createFromMemory_13(bufferModel_mat._nativeObj, maxKeypoints, scoreThreshold)));

        }

        /// <summary>
        ///  Creates a DISK detector from an in-memory model buffer.
        /// </summary>
        /// <remarks>
        ///      This overload loads the DISK ONNX model from a buffer instead of a file on disk. It is
        ///      intended for cases where the model is read from application resources (for example Android
        ///      assets) and is not available as a path on the filesystem.
        /// </remarks>
        /// <param name="bufferModel">
        /// A buffer containing the contents of the DISK ONNX model.
        /// </param>
        /// <param name="maxKeypoints">
        /// Maximum number of keypoints to return per image. The strongest
        ///                          responses (by network score) are kept; -1 keeps all detections.
        /// </param>
        /// <param name="scoreThreshold">
        /// Discard keypoints with network score strictly below this value.
        /// </param>
        /// <param name="imageSize">
        /// Target input size (width, height) fed to the network. Use Size()
        ///                       (the default) to fall back to the network's expected fixed input
        ///                       shape of 1024x1024. When overriding, both dimensions must be
        ///                       positive multiples of 16, since DISK downsamples by a factor of 16.
        /// </param>
        /// <param name="backendId">
        /// DNN backend identifier (see cv::dnn::Backend); 0 = DNN_BACKEND_DEFAULT.
        /// </param>
        /// <param name="targetId">
        /// DNN target identifier (see cv::dnn::Target);  0 = DNN_TARGET_CPU.
        /// </param>
        /// <remarks>
        ///      @note In C++ this is an overload of @ref create. The Python/Java/Objective-C bindings expose
        ///            it as `createFromMemory`, because Objective-C selectors are not disambiguated by argument
        ///            type and would otherwise clash with the file-path @ref create.
        /// </remarks>
        public static DISK createFromMemory(MatOfByte bufferModel, int maxKeypoints)
        {
            bufferModel?.ThrowIfDisposed();
            Mat bufferModel_mat = bufferModel;
            return DISK.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_DISK_createFromMemory_14(bufferModel_mat._nativeObj, maxKeypoints)));

        }

        /// <summary>
        ///  Creates a DISK detector from an in-memory model buffer.
        /// </summary>
        /// <remarks>
        ///      This overload loads the DISK ONNX model from a buffer instead of a file on disk. It is
        ///      intended for cases where the model is read from application resources (for example Android
        ///      assets) and is not available as a path on the filesystem.
        /// </remarks>
        /// <param name="bufferModel">
        /// A buffer containing the contents of the DISK ONNX model.
        /// </param>
        /// <param name="maxKeypoints">
        /// Maximum number of keypoints to return per image. The strongest
        ///                          responses (by network score) are kept; -1 keeps all detections.
        /// </param>
        /// <param name="scoreThreshold">
        /// Discard keypoints with network score strictly below this value.
        /// </param>
        /// <param name="imageSize">
        /// Target input size (width, height) fed to the network. Use Size()
        ///                       (the default) to fall back to the network's expected fixed input
        ///                       shape of 1024x1024. When overriding, both dimensions must be
        ///                       positive multiples of 16, since DISK downsamples by a factor of 16.
        /// </param>
        /// <param name="backendId">
        /// DNN backend identifier (see cv::dnn::Backend); 0 = DNN_BACKEND_DEFAULT.
        /// </param>
        /// <param name="targetId">
        /// DNN target identifier (see cv::dnn::Target);  0 = DNN_TARGET_CPU.
        /// </param>
        /// <remarks>
        ///      @note In C++ this is an overload of @ref create. The Python/Java/Objective-C bindings expose
        ///            it as `createFromMemory`, because Objective-C selectors are not disambiguated by argument
        ///            type and would otherwise clash with the file-path @ref create.
        /// </remarks>
        public static DISK createFromMemory(MatOfByte bufferModel)
        {
            bufferModel?.ThrowIfDisposed();
            Mat bufferModel_mat = bufferModel;
            return DISK.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_DISK_createFromMemory_15(bufferModel_mat._nativeObj)));

        }

        //
        // C++:  void cv::DISK::setMaxKeypoints(int maxKeypoints)
        //

        public void setMaxKeypoints(int maxKeypoints)
        {
            ThrowIfDisposed();

            features_DISK_setMaxKeypoints_10(_nativeObj, maxKeypoints);

        }

        //
        // C++:  int cv::DISK::getMaxKeypoints()
        //

        public int getMaxKeypoints()
        {
            ThrowIfDisposed();

            return features_DISK_getMaxKeypoints_10(_nativeObj);

        }

        //
        // C++:  void cv::DISK::setScoreThreshold(float threshold)
        //

        public void setScoreThreshold(float threshold)
        {
            ThrowIfDisposed();

            features_DISK_setScoreThreshold_10(_nativeObj, threshold);

        }

        //
        // C++:  float cv::DISK::getScoreThreshold()
        //

        public float getScoreThreshold()
        {
            ThrowIfDisposed();

            return features_DISK_getScoreThreshold_10(_nativeObj);

        }

        //
        // C++:  void cv::DISK::setImageSize(Size size)
        //

        public void setImageSize(Size size)
        {
            ThrowIfDisposed();

            features_DISK_setImageSize_10(_nativeObj, size.width, size.height);

        }

        //
        // C++:  Size cv::DISK::getImageSize()
        //

        public Size getImageSize()
        {
            ThrowIfDisposed();

            double[] tmpArray = new double[2];
            features_DISK_getImageSize_10(_nativeObj, tmpArray);
            Size retVal = new Size(tmpArray);

            return retVal;
        }

        //
        // C++:  String cv::DISK::getDefaultName()
        //

        public override string getDefaultName()
        {
            ThrowIfDisposed();

            IntPtr strPtr = DisposableObject.ThrowIfNullIntPtr(DisposableObject.ThrowIfNullIntPtr(features_DISK_getDefaultName_10(_nativeObj)));
            string retVal = Marshal.PtrToStringAnsi(strPtr);
            InternalUtils.FreeStringCopy(strPtr);

            return retVal;
        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++: static Ptr_DISK cv::DISK::create(String modelPath, int maxKeypoints = -1, float scoreThreshold = 0.0f, Size imageSize = Size(), int backendId = 0, int targetId = 0)
        [DllImport(LIBNAME)]
        private static extern IntPtr features_DISK_create_10(string modelPath, int maxKeypoints, float scoreThreshold, double imageSize_width, double imageSize_height, int backendId, int targetId);
        [DllImport(LIBNAME)]
        private static extern IntPtr features_DISK_create_11(string modelPath, int maxKeypoints, float scoreThreshold, double imageSize_width, double imageSize_height, int backendId);
        [DllImport(LIBNAME)]
        private static extern IntPtr features_DISK_create_12(string modelPath, int maxKeypoints, float scoreThreshold, double imageSize_width, double imageSize_height);
        [DllImport(LIBNAME)]
        private static extern IntPtr features_DISK_create_13(string modelPath, int maxKeypoints, float scoreThreshold);
        [DllImport(LIBNAME)]
        private static extern IntPtr features_DISK_create_14(string modelPath, int maxKeypoints);
        [DllImport(LIBNAME)]
        private static extern IntPtr features_DISK_create_15(string modelPath);

        // C++: static Ptr_DISK cv::DISK::create(vector_uchar bufferModel, int maxKeypoints = -1, float scoreThreshold = 0.0f, Size imageSize = Size(), int backendId = 0, int targetId = 0)
        [DllImport(LIBNAME)]
        private static extern IntPtr features_DISK_createFromMemory_10(IntPtr bufferModel_mat_nativeObj, int maxKeypoints, float scoreThreshold, double imageSize_width, double imageSize_height, int backendId, int targetId);
        [DllImport(LIBNAME)]
        private static extern IntPtr features_DISK_createFromMemory_11(IntPtr bufferModel_mat_nativeObj, int maxKeypoints, float scoreThreshold, double imageSize_width, double imageSize_height, int backendId);
        [DllImport(LIBNAME)]
        private static extern IntPtr features_DISK_createFromMemory_12(IntPtr bufferModel_mat_nativeObj, int maxKeypoints, float scoreThreshold, double imageSize_width, double imageSize_height);
        [DllImport(LIBNAME)]
        private static extern IntPtr features_DISK_createFromMemory_13(IntPtr bufferModel_mat_nativeObj, int maxKeypoints, float scoreThreshold);
        [DllImport(LIBNAME)]
        private static extern IntPtr features_DISK_createFromMemory_14(IntPtr bufferModel_mat_nativeObj, int maxKeypoints);
        [DllImport(LIBNAME)]
        private static extern IntPtr features_DISK_createFromMemory_15(IntPtr bufferModel_mat_nativeObj);

        // C++:  void cv::DISK::setMaxKeypoints(int maxKeypoints)
        [DllImport(LIBNAME)]
        private static extern void features_DISK_setMaxKeypoints_10(IntPtr nativeObj, int maxKeypoints);

        // C++:  int cv::DISK::getMaxKeypoints()
        [DllImport(LIBNAME)]
        private static extern int features_DISK_getMaxKeypoints_10(IntPtr nativeObj);

        // C++:  void cv::DISK::setScoreThreshold(float threshold)
        [DllImport(LIBNAME)]
        private static extern void features_DISK_setScoreThreshold_10(IntPtr nativeObj, float threshold);

        // C++:  float cv::DISK::getScoreThreshold()
        [DllImport(LIBNAME)]
        private static extern float features_DISK_getScoreThreshold_10(IntPtr nativeObj);

        // C++:  void cv::DISK::setImageSize(Size size)
        [DllImport(LIBNAME)]
        private static extern void features_DISK_setImageSize_10(IntPtr nativeObj, double size_width, double size_height);

        // C++:  Size cv::DISK::getImageSize()
        [DllImport(LIBNAME)]
        private static extern void features_DISK_getImageSize_10(IntPtr nativeObj, double[] retVal);

        // C++:  String cv::DISK::getDefaultName()
        [DllImport(LIBNAME)]
        private static extern IntPtr features_DISK_getDefaultName_10(IntPtr nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void features_DISK_delete(IntPtr nativeObj);

    }
}
