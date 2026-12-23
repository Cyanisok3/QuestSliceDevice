
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.FeaturesModule
{
    public partial class DISK : Feature2D
    {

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
        public static DISK create(string modelPath, int maxKeypoints, float scoreThreshold, in Vec2d imageSize, int backendId, int targetId)
        {

            return DISK.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_DISK_create_10(modelPath, maxKeypoints, scoreThreshold, imageSize.Item1, imageSize.Item2, backendId, targetId)));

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
        public static DISK create(string modelPath, int maxKeypoints, float scoreThreshold, in Vec2d imageSize, int backendId)
        {

            return DISK.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_DISK_create_11(modelPath, maxKeypoints, scoreThreshold, imageSize.Item1, imageSize.Item2, backendId)));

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
        public static DISK create(string modelPath, int maxKeypoints, float scoreThreshold, in Vec2d imageSize)
        {

            return DISK.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_DISK_create_12(modelPath, maxKeypoints, scoreThreshold, imageSize.Item1, imageSize.Item2)));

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
        public static DISK createFromMemory(MatOfByte bufferModel, int maxKeypoints, float scoreThreshold, in Vec2d imageSize, int backendId, int targetId)
        {
            bufferModel?.ThrowIfDisposed();
            Mat bufferModel_mat = bufferModel;
            return DISK.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_DISK_createFromMemory_10(bufferModel_mat._nativeObj, maxKeypoints, scoreThreshold, imageSize.Item1, imageSize.Item2, backendId, targetId)));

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
        public static DISK createFromMemory(MatOfByte bufferModel, int maxKeypoints, float scoreThreshold, in Vec2d imageSize, int backendId)
        {
            bufferModel?.ThrowIfDisposed();
            Mat bufferModel_mat = bufferModel;
            return DISK.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_DISK_createFromMemory_11(bufferModel_mat._nativeObj, maxKeypoints, scoreThreshold, imageSize.Item1, imageSize.Item2, backendId)));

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
        public static DISK createFromMemory(MatOfByte bufferModel, int maxKeypoints, float scoreThreshold, in Vec2d imageSize)
        {
            bufferModel?.ThrowIfDisposed();
            Mat bufferModel_mat = bufferModel;
            return DISK.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_DISK_createFromMemory_12(bufferModel_mat._nativeObj, maxKeypoints, scoreThreshold, imageSize.Item1, imageSize.Item2)));

        }

        //
        // C++:  void cv::DISK::setImageSize(Size size)
        //

        public void setImageSize(in Vec2d size)
        {
            ThrowIfDisposed();

            features_DISK_setImageSize_10(_nativeObj, size.Item1, size.Item2);

        }

        //
        // C++:  Size cv::DISK::getImageSize()
        //

        public Vec2d getImageSizeAsVec2d()
        {
            ThrowIfDisposed();

            double[] tmpArray = new double[2];
            features_DISK_getImageSize_10(_nativeObj, tmpArray);
            Vec2d retVal = new Vec2d(tmpArray[0], tmpArray[1]);

            return retVal;
        }
    }
}
