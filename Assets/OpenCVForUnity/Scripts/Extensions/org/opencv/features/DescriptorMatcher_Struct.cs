
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.FeaturesModule
{
    public partial class DescriptorMatcher : Algorithm
    {

        //
        // C++:  void cv::DescriptorMatcher::setImagePairInfo(vector_KeyPoint queryKpts, vector_KeyPoint trainKpts, Size queryImageSize = Size(), Size trainImageSize = Size())
        //

        /// <summary>
        ///  Provides keypoint and image-size context for matchers that need it (e.g. LightGlueMatcher).
        /// </summary>
        /// <remarks>
        ///      Must be called before match()/knnMatch()/radiusMatch() for matchers that require this context.
        ///      Matchers that don't need it (e.g. BFMatcher, FlannBasedMatcher) ignore the call.
        /// </remarks>
        /// <param name="queryKpts">
        /// Query image keypoints.
        /// </param>
        /// <param name="trainKpts">
        /// Train image keypoints.
        /// </param>
        /// <param name="queryImageSize">
        /// Size of the query image (width, height).
        /// </param>
        /// <param name="trainImageSize">
        /// Size of the train image (width, height).
        /// </param>
        public virtual void setImagePairInfo(MatOfKeyPoint queryKpts, MatOfKeyPoint trainKpts, in Vec2d queryImageSize, in Vec2d trainImageSize)
        {
            ThrowIfDisposed();
            queryKpts?.ThrowIfDisposed();
            trainKpts?.ThrowIfDisposed();
            Mat queryKpts_mat = queryKpts;
            Mat trainKpts_mat = trainKpts;
            features_DescriptorMatcher_setImagePairInfo_10(_nativeObj, queryKpts_mat._nativeObj, trainKpts_mat._nativeObj, queryImageSize.Item1, queryImageSize.Item2, trainImageSize.Item1, trainImageSize.Item2);

        }

        /// <summary>
        ///  Provides keypoint and image-size context for matchers that need it (e.g. LightGlueMatcher).
        /// </summary>
        /// <remarks>
        ///      Must be called before match()/knnMatch()/radiusMatch() for matchers that require this context.
        ///      Matchers that don't need it (e.g. BFMatcher, FlannBasedMatcher) ignore the call.
        /// </remarks>
        /// <param name="queryKpts">
        /// Query image keypoints.
        /// </param>
        /// <param name="trainKpts">
        /// Train image keypoints.
        /// </param>
        /// <param name="queryImageSize">
        /// Size of the query image (width, height).
        /// </param>
        /// <param name="trainImageSize">
        /// Size of the train image (width, height).
        /// </param>
        public virtual void setImagePairInfo(MatOfKeyPoint queryKpts, MatOfKeyPoint trainKpts, in Vec2d queryImageSize)
        {
            ThrowIfDisposed();
            queryKpts?.ThrowIfDisposed();
            trainKpts?.ThrowIfDisposed();
            Mat queryKpts_mat = queryKpts;
            Mat trainKpts_mat = trainKpts;
            features_DescriptorMatcher_setImagePairInfo_11(_nativeObj, queryKpts_mat._nativeObj, trainKpts_mat._nativeObj, queryImageSize.Item1, queryImageSize.Item2);

        }
    }
}
