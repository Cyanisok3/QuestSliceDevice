
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.FeaturesModule
{
    public partial class XFeat : Feature2D
    {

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
        public static XFeat create(string modelPath, int maxKeypoints, float scoreThreshold, in Vec2d inputSize, int backendId, int targetId)
        {

            return XFeat.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_XFeat_create_10(modelPath, maxKeypoints, scoreThreshold, inputSize.Item1, inputSize.Item2, backendId, targetId)));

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
        public static XFeat create(string modelPath, int maxKeypoints, float scoreThreshold, in Vec2d inputSize, int backendId)
        {

            return XFeat.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_XFeat_create_11(modelPath, maxKeypoints, scoreThreshold, inputSize.Item1, inputSize.Item2, backendId)));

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
        public static XFeat create(string modelPath, int maxKeypoints, float scoreThreshold, in Vec2d inputSize)
        {

            return XFeat.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_XFeat_create_12(modelPath, maxKeypoints, scoreThreshold, inputSize.Item1, inputSize.Item2)));

        }

        //
        // C++: static Ptr_XFeat cv::XFeat::create(vector_uchar bufferModel, int maxKeypoints = -1, float scoreThreshold = 0.5f, Size inputSize = Size(640, 640), int backendId = 0, int targetId = 0)
        //

        /// <summary>
        ///  Creates an XFeat detector from an in-memory model buffer.
        /// </summary>
        public static XFeat createFromMemory(MatOfByte bufferModel, int maxKeypoints, float scoreThreshold, in Vec2d inputSize, int backendId, int targetId)
        {
            bufferModel?.ThrowIfDisposed();
            Mat bufferModel_mat = bufferModel;
            return XFeat.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_XFeat_createFromMemory_10(bufferModel_mat._nativeObj, maxKeypoints, scoreThreshold, inputSize.Item1, inputSize.Item2, backendId, targetId)));

        }

        /// <summary>
        ///  Creates an XFeat detector from an in-memory model buffer.
        /// </summary>
        public static XFeat createFromMemory(MatOfByte bufferModel, int maxKeypoints, float scoreThreshold, in Vec2d inputSize, int backendId)
        {
            bufferModel?.ThrowIfDisposed();
            Mat bufferModel_mat = bufferModel;
            return XFeat.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_XFeat_createFromMemory_11(bufferModel_mat._nativeObj, maxKeypoints, scoreThreshold, inputSize.Item1, inputSize.Item2, backendId)));

        }

        /// <summary>
        ///  Creates an XFeat detector from an in-memory model buffer.
        /// </summary>
        public static XFeat createFromMemory(MatOfByte bufferModel, int maxKeypoints, float scoreThreshold, in Vec2d inputSize)
        {
            bufferModel?.ThrowIfDisposed();
            Mat bufferModel_mat = bufferModel;
            return XFeat.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_XFeat_createFromMemory_12(bufferModel_mat._nativeObj, maxKeypoints, scoreThreshold, inputSize.Item1, inputSize.Item2)));

        }

        //
        // C++:  void cv::XFeat::setInputSize(Size inputSize)
        //

        public void setInputSize(in Vec2d inputSize)
        {
            ThrowIfDisposed();

            features_XFeat_setInputSize_10(_nativeObj, inputSize.Item1, inputSize.Item2);

        }

        //
        // C++:  Size cv::XFeat::getInputSize()
        //

        public Vec2d getInputSizeAsVec2d()
        {
            ThrowIfDisposed();

            double[] tmpArray = new double[2];
            features_XFeat_getInputSize_10(_nativeObj, tmpArray);
            Vec2d retVal = new Vec2d(tmpArray[0], tmpArray[1]);

            return retVal;
        }
    }
}
