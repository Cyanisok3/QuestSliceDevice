
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.FeaturesModule
{
    public partial class LightGlueMatcher : DescriptorMatcher
    {

        //
        // C++:  void cv::LightGlueMatcher::setPairInfo(Mat queryKpts, Mat trainKpts, Size queryImageSize = Size(), Size trainImageSize = Size())
        //

        /// <summary>
        ///  Sets the keypoint and image size context for the next match() call.
        /// </summary>
        /// <remarks>
        ///      This provides the spatial context that LightGlue needs in addition to descriptors.
        ///      Must be called before match()/knnMatch(), or use setImagePairInfo().
        ///      Pixel coordinates are normalized according to the LightGlueType selected at creation, or as
        ///      selected by setKeypointNormalization().
        ///      For keypoints already normalized for that model, leave the corresponding image size empty.
        /// </remarks>
        /// <param name="queryKpts">
        /// Query image keypoints (Nx2 float matrix with x,y coordinates).
        /// </param>
        /// <param name="trainKpts">
        /// Train image keypoints (Nx2 float matrix with x,y coordinates).
        /// </param>
        /// <param name="queryImageSize">
        /// Size of the query image, or Size() for normalized query keypoints.
        /// </param>
        /// <param name="trainImageSize">
        /// Size of the train image, or Size() for normalized train keypoints.
        /// </param>
        public void setPairInfo(Mat queryKpts, Mat trainKpts, in (double width, double height) queryImageSize, in (double width, double height) trainImageSize)
        {
            ThrowIfDisposed();
            queryKpts?.ThrowIfDisposed();
            trainKpts?.ThrowIfDisposed();

            features_LightGlueMatcher_setPairInfo_10(_nativeObj, queryKpts._nativeObj, trainKpts._nativeObj, queryImageSize.width, queryImageSize.height, trainImageSize.width, trainImageSize.height);

        }

        /// <summary>
        ///  Sets the keypoint and image size context for the next match() call.
        /// </summary>
        /// <remarks>
        ///      This provides the spatial context that LightGlue needs in addition to descriptors.
        ///      Must be called before match()/knnMatch(), or use setImagePairInfo().
        ///      Pixel coordinates are normalized according to the LightGlueType selected at creation, or as
        ///      selected by setKeypointNormalization().
        ///      For keypoints already normalized for that model, leave the corresponding image size empty.
        /// </remarks>
        /// <param name="queryKpts">
        /// Query image keypoints (Nx2 float matrix with x,y coordinates).
        /// </param>
        /// <param name="trainKpts">
        /// Train image keypoints (Nx2 float matrix with x,y coordinates).
        /// </param>
        /// <param name="queryImageSize">
        /// Size of the query image, or Size() for normalized query keypoints.
        /// </param>
        /// <param name="trainImageSize">
        /// Size of the train image, or Size() for normalized train keypoints.
        /// </param>
        public void setPairInfo(Mat queryKpts, Mat trainKpts, in (double width, double height) queryImageSize)
        {
            ThrowIfDisposed();
            queryKpts?.ThrowIfDisposed();
            trainKpts?.ThrowIfDisposed();

            features_LightGlueMatcher_setPairInfo_11(_nativeObj, queryKpts._nativeObj, trainKpts._nativeObj, queryImageSize.width, queryImageSize.height);

        }

        //
        // C++:  void cv::LightGlueMatcher::setImagePairInfo(vector_KeyPoint queryKpts, vector_KeyPoint trainKpts, Size queryImageSize = Size(), Size trainImageSize = Size())
        //

        /// <summary>
        ///  Convenience overload of setPairInfo() taking keypoints directly.
        ///      Uses the same model-specific normalization and image size convention as setPairInfo().
        /// </summary>
        public override void setImagePairInfo(MatOfKeyPoint queryKpts, MatOfKeyPoint trainKpts, in (double width, double height) queryImageSize, in (double width, double height) trainImageSize)
        {
            ThrowIfDisposed();
            queryKpts?.ThrowIfDisposed();
            trainKpts?.ThrowIfDisposed();
            Mat queryKpts_mat = queryKpts;
            Mat trainKpts_mat = trainKpts;
            features_LightGlueMatcher_setImagePairInfo_10(_nativeObj, queryKpts_mat._nativeObj, trainKpts_mat._nativeObj, queryImageSize.width, queryImageSize.height, trainImageSize.width, trainImageSize.height);

        }

        /// <summary>
        ///  Convenience overload of setPairInfo() taking keypoints directly.
        ///      Uses the same model-specific normalization and image size convention as setPairInfo().
        /// </summary>
        public override void setImagePairInfo(MatOfKeyPoint queryKpts, MatOfKeyPoint trainKpts, in (double width, double height) queryImageSize)
        {
            ThrowIfDisposed();
            queryKpts?.ThrowIfDisposed();
            trainKpts?.ThrowIfDisposed();
            Mat queryKpts_mat = queryKpts;
            Mat trainKpts_mat = trainKpts;
            features_LightGlueMatcher_setImagePairInfo_11(_nativeObj, queryKpts_mat._nativeObj, trainKpts_mat._nativeObj, queryImageSize.width, queryImageSize.height);

        }
    }
}
