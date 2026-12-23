
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.FeaturesModule
{

    // C++: class DescriptorMatcher
    /// <summary>
    ///  Abstract base class for matching keypoint descriptors.
    /// </summary>
    /// <remarks>
    ///  It has two groups of match methods: for matching descriptors of an image with another image or with
    ///  an image set.
    /// </remarks>
    public partial class DescriptorMatcher : Algorithm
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
                        features_DescriptorMatcher_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal DescriptorMatcher(IntPtr addr) : base(addr)
        {

        }

        // internal usage only
        public static new DescriptorMatcher __fromPtr__(IntPtr addr)
        {
            return new DescriptorMatcher(addr);
        }

        /// <summary>
        /// C++: enum MatcherType (cv.DescriptorMatcher.MatcherType)
        /// </summary>
        public const int FLANNBASED = 1;

        /// <summary>
        /// C++: enum MatcherType (cv.DescriptorMatcher.MatcherType)
        /// </summary>
        public const int BRUTEFORCE = 2;

        /// <summary>
        /// C++: enum MatcherType (cv.DescriptorMatcher.MatcherType)
        /// </summary>
        public const int BRUTEFORCE_L1 = 3;

        /// <summary>
        /// C++: enum MatcherType (cv.DescriptorMatcher.MatcherType)
        /// </summary>
        public const int BRUTEFORCE_HAMMING = 4;

        /// <summary>
        /// C++: enum MatcherType (cv.DescriptorMatcher.MatcherType)
        /// </summary>
        public const int BRUTEFORCE_HAMMINGLUT = 5;

        /// <summary>
        /// C++: enum MatcherType (cv.DescriptorMatcher.MatcherType)
        /// </summary>
        public const int BRUTEFORCE_SL2 = 6;

        //
        // C++:  void cv::DescriptorMatcher::add(vector_Mat descriptors)
        //

        /// <summary>
        ///  Adds descriptors to train a CPU(trainDescCollectionis) or GPU(utrainDescCollectionis) descriptor
        ///      collection.
        /// </summary>
        /// <remarks>
        ///      If the collection is not empty, the new descriptors are added to existing train descriptors.
        /// </remarks>
        /// <param name="descriptors">
        /// Descriptors to add. Each descriptors[i] is a set of descriptors from the same
        ///      train image.
        /// </param>
        public void add(List<Mat> descriptors)
        {
            ThrowIfDisposed();
            using Mat descriptors_mat = Converters.vector_Mat_to_Mat(descriptors);
            features_DescriptorMatcher_add_10(_nativeObj, descriptors_mat._nativeObj);

        }

        //
        // C++:  vector_Mat cv::DescriptorMatcher::getTrainDescriptors()
        //

        /// <summary>
        ///  Returns a constant link to the train descriptor collection trainDescCollection .
        /// </summary>
        public List<Mat> getTrainDescriptors()
        {
            ThrowIfDisposed();
            List<Mat> retVal = new List<Mat>();
            Mat retValMat = new Mat(DisposableObject.ThrowIfNullIntPtr(features_DescriptorMatcher_getTrainDescriptors_10(_nativeObj)));
            Converters.Mat_to_vector_Mat(retValMat, retVal);
            return retVal;
        }

        //
        // C++:  void cv::DescriptorMatcher::clear()
        //

        /// <summary>
        ///  Clears the train descriptor collections.
        /// </summary>
        public override void clear()
        {
            ThrowIfDisposed();

            features_DescriptorMatcher_clear_10(_nativeObj);

        }

        //
        // C++:  bool cv::DescriptorMatcher::empty()
        //

        /// <summary>
        ///  Returns true if there are no train descriptors in the both collections.
        /// </summary>
        public override bool empty()
        {
            ThrowIfDisposed();

            return features_DescriptorMatcher_empty_10(_nativeObj);

        }

        //
        // C++:  bool cv::DescriptorMatcher::isMaskSupported()
        //

        /// <summary>
        ///  Returns true if the descriptor matcher supports masking permissible matches.
        /// </summary>
        public bool isMaskSupported()
        {
            ThrowIfDisposed();

            return features_DescriptorMatcher_isMaskSupported_10(_nativeObj);

        }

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
        public virtual void setImagePairInfo(MatOfKeyPoint queryKpts, MatOfKeyPoint trainKpts, Size queryImageSize, Size trainImageSize)
        {
            ThrowIfDisposed();
            queryKpts?.ThrowIfDisposed();
            trainKpts?.ThrowIfDisposed();
            Mat queryKpts_mat = queryKpts;
            Mat trainKpts_mat = trainKpts;
            features_DescriptorMatcher_setImagePairInfo_10(_nativeObj, queryKpts_mat._nativeObj, trainKpts_mat._nativeObj, queryImageSize.width, queryImageSize.height, trainImageSize.width, trainImageSize.height);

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
        public virtual void setImagePairInfo(MatOfKeyPoint queryKpts, MatOfKeyPoint trainKpts, Size queryImageSize)
        {
            ThrowIfDisposed();
            queryKpts?.ThrowIfDisposed();
            trainKpts?.ThrowIfDisposed();
            Mat queryKpts_mat = queryKpts;
            Mat trainKpts_mat = trainKpts;
            features_DescriptorMatcher_setImagePairInfo_11(_nativeObj, queryKpts_mat._nativeObj, trainKpts_mat._nativeObj, queryImageSize.width, queryImageSize.height);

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
        public virtual void setImagePairInfo(MatOfKeyPoint queryKpts, MatOfKeyPoint trainKpts)
        {
            ThrowIfDisposed();
            queryKpts?.ThrowIfDisposed();
            trainKpts?.ThrowIfDisposed();
            Mat queryKpts_mat = queryKpts;
            Mat trainKpts_mat = trainKpts;
            features_DescriptorMatcher_setImagePairInfo_12(_nativeObj, queryKpts_mat._nativeObj, trainKpts_mat._nativeObj);

        }

        //
        // C++:  void cv::DescriptorMatcher::train()
        //

        /// <summary>
        ///  Trains a descriptor matcher
        /// </summary>
        /// <remarks>
        ///      Trains a descriptor matcher (for example, the flann index). In all methods to match, the method
        ///      train() is run every time before matching. Some descriptor matchers (for example, BruteForceMatcher)
        ///      have an empty implementation of this method. Other matchers really train their inner structures (for
        ///      example, FlannBasedMatcher trains flann::Index ).
        /// </remarks>
        public void train()
        {
            ThrowIfDisposed();

            features_DescriptorMatcher_train_10(_nativeObj);

        }

        //
        // C++:  void cv::DescriptorMatcher::match(Mat queryDescriptors, Mat trainDescriptors, vector_DMatch& matches, Mat mask = Mat())
        //

        /// <summary>
        ///  Finds the best match for each descriptor from a query set.
        /// </summary>
        /// <param name="queryDescriptors">
        /// Query set of descriptors.
        /// </param>
        /// <param name="trainDescriptors">
        /// Train set of descriptors. This set is not added to the train descriptors
        ///      collection stored in the class object.
        /// </param>
        /// <param name="matches">
        /// Matches. If a query descriptor is masked out in mask , no match is added for this
        ///      descriptor. So, matches size may be smaller than the query descriptors count.
        /// </param>
        /// <param name="mask">
        /// Mask specifying permissible matches between an input query and train matrices of
        ///      descriptors.
        /// </param>
        /// <remarks>
        ///      In the first variant of this method, the train descriptors are passed as an input argument. In the
        ///      second variant of the method, train descriptors collection that was set by DescriptorMatcher::add is
        ///      used. Optional mask (or masks) can be passed to specify which query and training descriptors can be
        ///      matched. Namely, queryDescriptors[i] can be matched with trainDescriptors[j] only if
        ///      mask.at&lt;uchar&gt;(i,j) is non-zero.
        /// </remarks>
        public void match(Mat queryDescriptors, Mat trainDescriptors, MatOfDMatch matches, Mat mask)
        {
            ThrowIfDisposed();
            queryDescriptors?.ThrowIfDisposed();
            trainDescriptors?.ThrowIfDisposed();
            matches?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            Mat matches_mat = matches;
            features_DescriptorMatcher_match_10(_nativeObj, queryDescriptors._nativeObj, trainDescriptors._nativeObj, matches_mat._nativeObj, mask._nativeObj);

        }

        /// <summary>
        ///  Finds the best match for each descriptor from a query set.
        /// </summary>
        /// <param name="queryDescriptors">
        /// Query set of descriptors.
        /// </param>
        /// <param name="trainDescriptors">
        /// Train set of descriptors. This set is not added to the train descriptors
        ///      collection stored in the class object.
        /// </param>
        /// <param name="matches">
        /// Matches. If a query descriptor is masked out in mask , no match is added for this
        ///      descriptor. So, matches size may be smaller than the query descriptors count.
        /// </param>
        /// <param name="mask">
        /// Mask specifying permissible matches between an input query and train matrices of
        ///      descriptors.
        /// </param>
        /// <remarks>
        ///      In the first variant of this method, the train descriptors are passed as an input argument. In the
        ///      second variant of the method, train descriptors collection that was set by DescriptorMatcher::add is
        ///      used. Optional mask (or masks) can be passed to specify which query and training descriptors can be
        ///      matched. Namely, queryDescriptors[i] can be matched with trainDescriptors[j] only if
        ///      mask.at&lt;uchar&gt;(i,j) is non-zero.
        /// </remarks>
        public void match(Mat queryDescriptors, Mat trainDescriptors, MatOfDMatch matches)
        {
            ThrowIfDisposed();
            queryDescriptors?.ThrowIfDisposed();
            trainDescriptors?.ThrowIfDisposed();
            matches?.ThrowIfDisposed();
            Mat matches_mat = matches;
            features_DescriptorMatcher_match_11(_nativeObj, queryDescriptors._nativeObj, trainDescriptors._nativeObj, matches_mat._nativeObj);

        }

        //
        // C++:  void cv::DescriptorMatcher::knnMatch(Mat queryDescriptors, Mat trainDescriptors, vector_vector_DMatch& matches, int k, Mat mask = Mat(), bool compactResult = false)
        //

        /// <summary>
        ///  Finds the k best matches for each descriptor from a query set.
        /// </summary>
        /// <param name="queryDescriptors">
        /// Query set of descriptors.
        /// </param>
        /// <param name="trainDescriptors">
        /// Train set of descriptors. This set is not added to the train descriptors
        ///      collection stored in the class object.
        /// </param>
        /// <param name="mask">
        /// Mask specifying permissible matches between an input query and train matrices of
        ///      descriptors.
        /// </param>
        /// <param name="matches">
        /// Matches. Each matches[i] is k or less matches for the same query descriptor.
        /// </param>
        /// <param name="k">
        /// Count of best matches found per each query descriptor or less if a query descriptor has
        ///      less than k possible matches in total.
        /// </param>
        /// <param name="compactResult">
        /// Parameter used when the mask (or masks) is not empty. If compactResult is
        ///      false, the matches vector has the same size as queryDescriptors rows. If compactResult is true,
        ///      the matches vector does not contain matches for fully masked-out query descriptors.
        /// </param>
        /// <remarks>
        ///      These extended variants of DescriptorMatcher::match methods find several best matches for each query
        ///      descriptor. The matches are returned in the distance increasing order. See DescriptorMatcher::match
        ///      for the details about query and train descriptors.
        /// </remarks>
        public void knnMatch(Mat queryDescriptors, Mat trainDescriptors, List<MatOfDMatch> matches, int k, Mat mask, bool compactResult)
        {
            ThrowIfDisposed();
            queryDescriptors?.ThrowIfDisposed();
            trainDescriptors?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            using Mat matches_mat = new Mat();
            features_DescriptorMatcher_knnMatch_10(_nativeObj, queryDescriptors._nativeObj, trainDescriptors._nativeObj, matches_mat._nativeObj, k, mask._nativeObj, compactResult);
            Converters.Mat_to_vector_vector_DMatch(matches_mat, matches);

        }

        /// <summary>
        ///  Finds the k best matches for each descriptor from a query set.
        /// </summary>
        /// <param name="queryDescriptors">
        /// Query set of descriptors.
        /// </param>
        /// <param name="trainDescriptors">
        /// Train set of descriptors. This set is not added to the train descriptors
        ///      collection stored in the class object.
        /// </param>
        /// <param name="mask">
        /// Mask specifying permissible matches between an input query and train matrices of
        ///      descriptors.
        /// </param>
        /// <param name="matches">
        /// Matches. Each matches[i] is k or less matches for the same query descriptor.
        /// </param>
        /// <param name="k">
        /// Count of best matches found per each query descriptor or less if a query descriptor has
        ///      less than k possible matches in total.
        /// </param>
        /// <param name="compactResult">
        /// Parameter used when the mask (or masks) is not empty. If compactResult is
        ///      false, the matches vector has the same size as queryDescriptors rows. If compactResult is true,
        ///      the matches vector does not contain matches for fully masked-out query descriptors.
        /// </param>
        /// <remarks>
        ///      These extended variants of DescriptorMatcher::match methods find several best matches for each query
        ///      descriptor. The matches are returned in the distance increasing order. See DescriptorMatcher::match
        ///      for the details about query and train descriptors.
        /// </remarks>
        public void knnMatch(Mat queryDescriptors, Mat trainDescriptors, List<MatOfDMatch> matches, int k, Mat mask)
        {
            ThrowIfDisposed();
            queryDescriptors?.ThrowIfDisposed();
            trainDescriptors?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            using Mat matches_mat = new Mat();
            features_DescriptorMatcher_knnMatch_11(_nativeObj, queryDescriptors._nativeObj, trainDescriptors._nativeObj, matches_mat._nativeObj, k, mask._nativeObj);
            Converters.Mat_to_vector_vector_DMatch(matches_mat, matches);

        }

        /// <summary>
        ///  Finds the k best matches for each descriptor from a query set.
        /// </summary>
        /// <param name="queryDescriptors">
        /// Query set of descriptors.
        /// </param>
        /// <param name="trainDescriptors">
        /// Train set of descriptors. This set is not added to the train descriptors
        ///      collection stored in the class object.
        /// </param>
        /// <param name="mask">
        /// Mask specifying permissible matches between an input query and train matrices of
        ///      descriptors.
        /// </param>
        /// <param name="matches">
        /// Matches. Each matches[i] is k or less matches for the same query descriptor.
        /// </param>
        /// <param name="k">
        /// Count of best matches found per each query descriptor or less if a query descriptor has
        ///      less than k possible matches in total.
        /// </param>
        /// <param name="compactResult">
        /// Parameter used when the mask (or masks) is not empty. If compactResult is
        ///      false, the matches vector has the same size as queryDescriptors rows. If compactResult is true,
        ///      the matches vector does not contain matches for fully masked-out query descriptors.
        /// </param>
        /// <remarks>
        ///      These extended variants of DescriptorMatcher::match methods find several best matches for each query
        ///      descriptor. The matches are returned in the distance increasing order. See DescriptorMatcher::match
        ///      for the details about query and train descriptors.
        /// </remarks>
        public void knnMatch(Mat queryDescriptors, Mat trainDescriptors, List<MatOfDMatch> matches, int k)
        {
            ThrowIfDisposed();
            queryDescriptors?.ThrowIfDisposed();
            trainDescriptors?.ThrowIfDisposed();
            using Mat matches_mat = new Mat();
            features_DescriptorMatcher_knnMatch_12(_nativeObj, queryDescriptors._nativeObj, trainDescriptors._nativeObj, matches_mat._nativeObj, k);
            Converters.Mat_to_vector_vector_DMatch(matches_mat, matches);

        }

        //
        // C++:  void cv::DescriptorMatcher::radiusMatch(Mat queryDescriptors, Mat trainDescriptors, vector_vector_DMatch& matches, float maxDistance, Mat mask = Mat(), bool compactResult = false)
        //

        /// <summary>
        ///  For each query descriptor, finds the training descriptors not farther than the specified distance.
        /// </summary>
        /// <param name="queryDescriptors">
        /// Query set of descriptors.
        /// </param>
        /// <param name="trainDescriptors">
        /// Train set of descriptors. This set is not added to the train descriptors
        ///      collection stored in the class object.
        /// </param>
        /// <param name="matches">
        /// Found matches.
        /// </param>
        /// <param name="compactResult">
        /// Parameter used when the mask (or masks) is not empty. If compactResult is
        ///      false, the matches vector has the same size as queryDescriptors rows. If compactResult is true,
        ///      the matches vector does not contain matches for fully masked-out query descriptors.
        /// </param>
        /// <param name="maxDistance">
        /// Threshold for the distance between matched descriptors. Distance means here
        ///      metric distance (e.g. Hamming distance), not the distance between coordinates (which is measured
        ///      in Pixels)!
        /// </param>
        /// <param name="mask">
        /// Mask specifying permissible matches between an input query and train matrices of
        ///      descriptors.
        /// </param>
        /// <remarks>
        ///      For each query descriptor, the methods find such training descriptors that the distance between the
        ///      query descriptor and the training descriptor is equal or smaller than maxDistance. Found matches are
        ///      returned in the distance increasing order.
        /// </remarks>
        public void radiusMatch(Mat queryDescriptors, Mat trainDescriptors, List<MatOfDMatch> matches, float maxDistance, Mat mask, bool compactResult)
        {
            ThrowIfDisposed();
            queryDescriptors?.ThrowIfDisposed();
            trainDescriptors?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            using Mat matches_mat = new Mat();
            features_DescriptorMatcher_radiusMatch_10(_nativeObj, queryDescriptors._nativeObj, trainDescriptors._nativeObj, matches_mat._nativeObj, maxDistance, mask._nativeObj, compactResult);
            Converters.Mat_to_vector_vector_DMatch(matches_mat, matches);

        }

        /// <summary>
        ///  For each query descriptor, finds the training descriptors not farther than the specified distance.
        /// </summary>
        /// <param name="queryDescriptors">
        /// Query set of descriptors.
        /// </param>
        /// <param name="trainDescriptors">
        /// Train set of descriptors. This set is not added to the train descriptors
        ///      collection stored in the class object.
        /// </param>
        /// <param name="matches">
        /// Found matches.
        /// </param>
        /// <param name="compactResult">
        /// Parameter used when the mask (or masks) is not empty. If compactResult is
        ///      false, the matches vector has the same size as queryDescriptors rows. If compactResult is true,
        ///      the matches vector does not contain matches for fully masked-out query descriptors.
        /// </param>
        /// <param name="maxDistance">
        /// Threshold for the distance between matched descriptors. Distance means here
        ///      metric distance (e.g. Hamming distance), not the distance between coordinates (which is measured
        ///      in Pixels)!
        /// </param>
        /// <param name="mask">
        /// Mask specifying permissible matches between an input query and train matrices of
        ///      descriptors.
        /// </param>
        /// <remarks>
        ///      For each query descriptor, the methods find such training descriptors that the distance between the
        ///      query descriptor and the training descriptor is equal or smaller than maxDistance. Found matches are
        ///      returned in the distance increasing order.
        /// </remarks>
        public void radiusMatch(Mat queryDescriptors, Mat trainDescriptors, List<MatOfDMatch> matches, float maxDistance, Mat mask)
        {
            ThrowIfDisposed();
            queryDescriptors?.ThrowIfDisposed();
            trainDescriptors?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            using Mat matches_mat = new Mat();
            features_DescriptorMatcher_radiusMatch_11(_nativeObj, queryDescriptors._nativeObj, trainDescriptors._nativeObj, matches_mat._nativeObj, maxDistance, mask._nativeObj);
            Converters.Mat_to_vector_vector_DMatch(matches_mat, matches);

        }

        /// <summary>
        ///  For each query descriptor, finds the training descriptors not farther than the specified distance.
        /// </summary>
        /// <param name="queryDescriptors">
        /// Query set of descriptors.
        /// </param>
        /// <param name="trainDescriptors">
        /// Train set of descriptors. This set is not added to the train descriptors
        ///      collection stored in the class object.
        /// </param>
        /// <param name="matches">
        /// Found matches.
        /// </param>
        /// <param name="compactResult">
        /// Parameter used when the mask (or masks) is not empty. If compactResult is
        ///      false, the matches vector has the same size as queryDescriptors rows. If compactResult is true,
        ///      the matches vector does not contain matches for fully masked-out query descriptors.
        /// </param>
        /// <param name="maxDistance">
        /// Threshold for the distance between matched descriptors. Distance means here
        ///      metric distance (e.g. Hamming distance), not the distance between coordinates (which is measured
        ///      in Pixels)!
        /// </param>
        /// <param name="mask">
        /// Mask specifying permissible matches between an input query and train matrices of
        ///      descriptors.
        /// </param>
        /// <remarks>
        ///      For each query descriptor, the methods find such training descriptors that the distance between the
        ///      query descriptor and the training descriptor is equal or smaller than maxDistance. Found matches are
        ///      returned in the distance increasing order.
        /// </remarks>
        public void radiusMatch(Mat queryDescriptors, Mat trainDescriptors, List<MatOfDMatch> matches, float maxDistance)
        {
            ThrowIfDisposed();
            queryDescriptors?.ThrowIfDisposed();
            trainDescriptors?.ThrowIfDisposed();
            using Mat matches_mat = new Mat();
            features_DescriptorMatcher_radiusMatch_12(_nativeObj, queryDescriptors._nativeObj, trainDescriptors._nativeObj, matches_mat._nativeObj, maxDistance);
            Converters.Mat_to_vector_vector_DMatch(matches_mat, matches);

        }

        //
        // C++:  void cv::DescriptorMatcher::match(Mat queryDescriptors, vector_DMatch& matches, vector_Mat masks = vector_Mat())
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="queryDescriptors">
        /// Query set of descriptors.
        /// </param>
        /// <param name="matches">
        /// Matches. If a query descriptor is masked out in mask , no match is added for this
        ///      descriptor. So, matches size may be smaller than the query descriptors count.
        /// </param>
        /// <param name="masks">
        /// Set of masks. Each masks[i] specifies permissible matches between the input query
        ///      descriptors and stored train descriptors from the i-th image trainDescCollection[i].
        /// </param>
        public void match(Mat queryDescriptors, MatOfDMatch matches, List<Mat> masks)
        {
            ThrowIfDisposed();
            queryDescriptors?.ThrowIfDisposed();
            matches?.ThrowIfDisposed();
            Mat matches_mat = matches;
            using Mat masks_mat = Converters.vector_Mat_to_Mat(masks);
            features_DescriptorMatcher_match_12(_nativeObj, queryDescriptors._nativeObj, matches_mat._nativeObj, masks_mat._nativeObj);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="queryDescriptors">
        /// Query set of descriptors.
        /// </param>
        /// <param name="matches">
        /// Matches. If a query descriptor is masked out in mask , no match is added for this
        ///      descriptor. So, matches size may be smaller than the query descriptors count.
        /// </param>
        /// <param name="masks">
        /// Set of masks. Each masks[i] specifies permissible matches between the input query
        ///      descriptors and stored train descriptors from the i-th image trainDescCollection[i].
        /// </param>
        public void match(Mat queryDescriptors, MatOfDMatch matches)
        {
            ThrowIfDisposed();
            queryDescriptors?.ThrowIfDisposed();
            matches?.ThrowIfDisposed();
            Mat matches_mat = matches;
            features_DescriptorMatcher_match_13(_nativeObj, queryDescriptors._nativeObj, matches_mat._nativeObj);

        }

        //
        // C++:  void cv::DescriptorMatcher::knnMatch(Mat queryDescriptors, vector_vector_DMatch& matches, int k, vector_Mat masks = vector_Mat(), bool compactResult = false)
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="queryDescriptors">
        /// Query set of descriptors.
        /// </param>
        /// <param name="matches">
        /// Matches. Each matches[i] is k or less matches for the same query descriptor.
        /// </param>
        /// <param name="k">
        /// Count of best matches found per each query descriptor or less if a query descriptor has
        ///      less than k possible matches in total.
        /// </param>
        /// <param name="masks">
        /// Set of masks. Each masks[i] specifies permissible matches between the input query
        ///      descriptors and stored train descriptors from the i-th image trainDescCollection[i].
        /// </param>
        /// <param name="compactResult">
        /// Parameter used when the mask (or masks) is not empty. If compactResult is
        ///      false, the matches vector has the same size as queryDescriptors rows. If compactResult is true,
        ///      the matches vector does not contain matches for fully masked-out query descriptors.
        /// </param>
        public void knnMatch(Mat queryDescriptors, List<MatOfDMatch> matches, int k, List<Mat> masks, bool compactResult)
        {
            ThrowIfDisposed();
            queryDescriptors?.ThrowIfDisposed();
            using Mat matches_mat = new Mat();
            using Mat masks_mat = Converters.vector_Mat_to_Mat(masks);
            features_DescriptorMatcher_knnMatch_13(_nativeObj, queryDescriptors._nativeObj, matches_mat._nativeObj, k, masks_mat._nativeObj, compactResult);
            Converters.Mat_to_vector_vector_DMatch(matches_mat, matches);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="queryDescriptors">
        /// Query set of descriptors.
        /// </param>
        /// <param name="matches">
        /// Matches. Each matches[i] is k or less matches for the same query descriptor.
        /// </param>
        /// <param name="k">
        /// Count of best matches found per each query descriptor or less if a query descriptor has
        ///      less than k possible matches in total.
        /// </param>
        /// <param name="masks">
        /// Set of masks. Each masks[i] specifies permissible matches between the input query
        ///      descriptors and stored train descriptors from the i-th image trainDescCollection[i].
        /// </param>
        /// <param name="compactResult">
        /// Parameter used when the mask (or masks) is not empty. If compactResult is
        ///      false, the matches vector has the same size as queryDescriptors rows. If compactResult is true,
        ///      the matches vector does not contain matches for fully masked-out query descriptors.
        /// </param>
        public void knnMatch(Mat queryDescriptors, List<MatOfDMatch> matches, int k, List<Mat> masks)
        {
            ThrowIfDisposed();
            queryDescriptors?.ThrowIfDisposed();
            using Mat matches_mat = new Mat();
            using Mat masks_mat = Converters.vector_Mat_to_Mat(masks);
            features_DescriptorMatcher_knnMatch_14(_nativeObj, queryDescriptors._nativeObj, matches_mat._nativeObj, k, masks_mat._nativeObj);
            Converters.Mat_to_vector_vector_DMatch(matches_mat, matches);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="queryDescriptors">
        /// Query set of descriptors.
        /// </param>
        /// <param name="matches">
        /// Matches. Each matches[i] is k or less matches for the same query descriptor.
        /// </param>
        /// <param name="k">
        /// Count of best matches found per each query descriptor or less if a query descriptor has
        ///      less than k possible matches in total.
        /// </param>
        /// <param name="masks">
        /// Set of masks. Each masks[i] specifies permissible matches between the input query
        ///      descriptors and stored train descriptors from the i-th image trainDescCollection[i].
        /// </param>
        /// <param name="compactResult">
        /// Parameter used when the mask (or masks) is not empty. If compactResult is
        ///      false, the matches vector has the same size as queryDescriptors rows. If compactResult is true,
        ///      the matches vector does not contain matches for fully masked-out query descriptors.
        /// </param>
        public void knnMatch(Mat queryDescriptors, List<MatOfDMatch> matches, int k)
        {
            ThrowIfDisposed();
            queryDescriptors?.ThrowIfDisposed();
            using Mat matches_mat = new Mat();
            features_DescriptorMatcher_knnMatch_15(_nativeObj, queryDescriptors._nativeObj, matches_mat._nativeObj, k);
            Converters.Mat_to_vector_vector_DMatch(matches_mat, matches);

        }

        //
        // C++:  void cv::DescriptorMatcher::radiusMatch(Mat queryDescriptors, vector_vector_DMatch& matches, float maxDistance, vector_Mat masks = vector_Mat(), bool compactResult = false)
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="queryDescriptors">
        /// Query set of descriptors.
        /// </param>
        /// <param name="matches">
        /// Found matches.
        /// </param>
        /// <param name="maxDistance">
        /// Threshold for the distance between matched descriptors. Distance means here
        ///      metric distance (e.g. Hamming distance), not the distance between coordinates (which is measured
        ///      in Pixels)!
        /// </param>
        /// <param name="masks">
        /// Set of masks. Each masks[i] specifies permissible matches between the input query
        ///      descriptors and stored train descriptors from the i-th image trainDescCollection[i].
        /// </param>
        /// <param name="compactResult">
        /// Parameter used when the mask (or masks) is not empty. If compactResult is
        ///      false, the matches vector has the same size as queryDescriptors rows. If compactResult is true,
        ///      the matches vector does not contain matches for fully masked-out query descriptors.
        /// </param>
        public void radiusMatch(Mat queryDescriptors, List<MatOfDMatch> matches, float maxDistance, List<Mat> masks, bool compactResult)
        {
            ThrowIfDisposed();
            queryDescriptors?.ThrowIfDisposed();
            using Mat matches_mat = new Mat();
            using Mat masks_mat = Converters.vector_Mat_to_Mat(masks);
            features_DescriptorMatcher_radiusMatch_13(_nativeObj, queryDescriptors._nativeObj, matches_mat._nativeObj, maxDistance, masks_mat._nativeObj, compactResult);
            Converters.Mat_to_vector_vector_DMatch(matches_mat, matches);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="queryDescriptors">
        /// Query set of descriptors.
        /// </param>
        /// <param name="matches">
        /// Found matches.
        /// </param>
        /// <param name="maxDistance">
        /// Threshold for the distance between matched descriptors. Distance means here
        ///      metric distance (e.g. Hamming distance), not the distance between coordinates (which is measured
        ///      in Pixels)!
        /// </param>
        /// <param name="masks">
        /// Set of masks. Each masks[i] specifies permissible matches between the input query
        ///      descriptors and stored train descriptors from the i-th image trainDescCollection[i].
        /// </param>
        /// <param name="compactResult">
        /// Parameter used when the mask (or masks) is not empty. If compactResult is
        ///      false, the matches vector has the same size as queryDescriptors rows. If compactResult is true,
        ///      the matches vector does not contain matches for fully masked-out query descriptors.
        /// </param>
        public void radiusMatch(Mat queryDescriptors, List<MatOfDMatch> matches, float maxDistance, List<Mat> masks)
        {
            ThrowIfDisposed();
            queryDescriptors?.ThrowIfDisposed();
            using Mat matches_mat = new Mat();
            using Mat masks_mat = Converters.vector_Mat_to_Mat(masks);
            features_DescriptorMatcher_radiusMatch_14(_nativeObj, queryDescriptors._nativeObj, matches_mat._nativeObj, maxDistance, masks_mat._nativeObj);
            Converters.Mat_to_vector_vector_DMatch(matches_mat, matches);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="queryDescriptors">
        /// Query set of descriptors.
        /// </param>
        /// <param name="matches">
        /// Found matches.
        /// </param>
        /// <param name="maxDistance">
        /// Threshold for the distance between matched descriptors. Distance means here
        ///      metric distance (e.g. Hamming distance), not the distance between coordinates (which is measured
        ///      in Pixels)!
        /// </param>
        /// <param name="masks">
        /// Set of masks. Each masks[i] specifies permissible matches between the input query
        ///      descriptors and stored train descriptors from the i-th image trainDescCollection[i].
        /// </param>
        /// <param name="compactResult">
        /// Parameter used when the mask (or masks) is not empty. If compactResult is
        ///      false, the matches vector has the same size as queryDescriptors rows. If compactResult is true,
        ///      the matches vector does not contain matches for fully masked-out query descriptors.
        /// </param>
        public void radiusMatch(Mat queryDescriptors, List<MatOfDMatch> matches, float maxDistance)
        {
            ThrowIfDisposed();
            queryDescriptors?.ThrowIfDisposed();
            using Mat matches_mat = new Mat();
            features_DescriptorMatcher_radiusMatch_15(_nativeObj, queryDescriptors._nativeObj, matches_mat._nativeObj, maxDistance);
            Converters.Mat_to_vector_vector_DMatch(matches_mat, matches);

        }

        //
        // C++:  void cv::DescriptorMatcher::write(String fileName)
        //

        public void write(string fileName)
        {
            ThrowIfDisposed();

            features_DescriptorMatcher_write_10(_nativeObj, fileName);

        }

        //
        // C++:  void cv::DescriptorMatcher::read(String fileName)
        //

        public void read(string fileName)
        {
            ThrowIfDisposed();

            features_DescriptorMatcher_read_10(_nativeObj, fileName);

        }

        //
        // C++:  void cv::DescriptorMatcher::read(FileNode arg1)
        //

        // Unknown type 'FileNode' (I), skipping the function

        //
        // C++:  Ptr_DescriptorMatcher cv::DescriptorMatcher::clone(bool emptyTrainData = false)
        //

        /// <summary>
        ///  Clones the matcher.
        /// </summary>
        /// <param name="emptyTrainData">
        /// If emptyTrainData is false, the method creates a deep copy of the object,
        ///      that is, copies both parameters and train data. If emptyTrainData is true, the method creates an
        ///      object copy with the current parameters but with empty train data.
        /// </param>
        public DescriptorMatcher clone(bool emptyTrainData)
        {
            ThrowIfDisposed();

            return DescriptorMatcher.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_DescriptorMatcher_clone_10(_nativeObj, emptyTrainData)));

        }

        /// <summary>
        ///  Clones the matcher.
        /// </summary>
        /// <param name="emptyTrainData">
        /// If emptyTrainData is false, the method creates a deep copy of the object,
        ///      that is, copies both parameters and train data. If emptyTrainData is true, the method creates an
        ///      object copy with the current parameters but with empty train data.
        /// </param>
        public DescriptorMatcher clone()
        {
            ThrowIfDisposed();

            return DescriptorMatcher.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_DescriptorMatcher_clone_11(_nativeObj)));

        }

        //
        // C++: static Ptr_DescriptorMatcher cv::DescriptorMatcher::create(String descriptorMatcherType)
        //

        /// <summary>
        ///  Creates a descriptor matcher of a given type with the default parameters (using default
        ///      constructor).
        /// </summary>
        /// <param name="descriptorMatcherType">
        /// Descriptor matcher type. Now the following matcher types are
        ///      supported:
        ///      -   `BruteForce` (it uses L2 )
        ///      -   `BruteForce-L1`
        ///      -   `BruteForce-Hamming`
        ///      -   `BruteForce-Hamming(2)`
        ///      -   `FlannBased`
        /// </param>
        public static DescriptorMatcher create(string descriptorMatcherType)
        {

            return DescriptorMatcher.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_DescriptorMatcher_create_10(descriptorMatcherType)));

        }

        //
        // C++: static Ptr_DescriptorMatcher cv::DescriptorMatcher::create(DescriptorMatcher_MatcherType matcherType)
        //

        public static DescriptorMatcher create(int matcherType)
        {

            return DescriptorMatcher.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_DescriptorMatcher_create_11(matcherType)));

        }

        //
        // C++:  void cv::DescriptorMatcher::write(FileStorage fs, String name)
        //

        // Unknown type 'FileStorage' (I), skipping the function

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:  void cv::DescriptorMatcher::add(vector_Mat descriptors)
        [DllImport(LIBNAME)]
        private static extern void features_DescriptorMatcher_add_10(IntPtr nativeObj, IntPtr descriptors_mat_nativeObj);

        // C++:  vector_Mat cv::DescriptorMatcher::getTrainDescriptors()
        [DllImport(LIBNAME)]
        private static extern IntPtr features_DescriptorMatcher_getTrainDescriptors_10(IntPtr nativeObj);

        // C++:  void cv::DescriptorMatcher::clear()
        [DllImport(LIBNAME)]
        private static extern void features_DescriptorMatcher_clear_10(IntPtr nativeObj);

        // C++:  bool cv::DescriptorMatcher::empty()
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool features_DescriptorMatcher_empty_10(IntPtr nativeObj);

        // C++:  bool cv::DescriptorMatcher::isMaskSupported()
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool features_DescriptorMatcher_isMaskSupported_10(IntPtr nativeObj);

        // C++:  void cv::DescriptorMatcher::setImagePairInfo(vector_KeyPoint queryKpts, vector_KeyPoint trainKpts, Size queryImageSize = Size(), Size trainImageSize = Size())
        [DllImport(LIBNAME)]
        private static extern void features_DescriptorMatcher_setImagePairInfo_10(IntPtr nativeObj, IntPtr queryKpts_mat_nativeObj, IntPtr trainKpts_mat_nativeObj, double queryImageSize_width, double queryImageSize_height, double trainImageSize_width, double trainImageSize_height);
        [DllImport(LIBNAME)]
        private static extern void features_DescriptorMatcher_setImagePairInfo_11(IntPtr nativeObj, IntPtr queryKpts_mat_nativeObj, IntPtr trainKpts_mat_nativeObj, double queryImageSize_width, double queryImageSize_height);
        [DllImport(LIBNAME)]
        private static extern void features_DescriptorMatcher_setImagePairInfo_12(IntPtr nativeObj, IntPtr queryKpts_mat_nativeObj, IntPtr trainKpts_mat_nativeObj);

        // C++:  void cv::DescriptorMatcher::train()
        [DllImport(LIBNAME)]
        private static extern void features_DescriptorMatcher_train_10(IntPtr nativeObj);

        // C++:  void cv::DescriptorMatcher::match(Mat queryDescriptors, Mat trainDescriptors, vector_DMatch& matches, Mat mask = Mat())
        [DllImport(LIBNAME)]
        private static extern void features_DescriptorMatcher_match_10(IntPtr nativeObj, IntPtr queryDescriptors_nativeObj, IntPtr trainDescriptors_nativeObj, IntPtr matches_mat_nativeObj, IntPtr mask_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void features_DescriptorMatcher_match_11(IntPtr nativeObj, IntPtr queryDescriptors_nativeObj, IntPtr trainDescriptors_nativeObj, IntPtr matches_mat_nativeObj);

        // C++:  void cv::DescriptorMatcher::knnMatch(Mat queryDescriptors, Mat trainDescriptors, vector_vector_DMatch& matches, int k, Mat mask = Mat(), bool compactResult = false)
        [DllImport(LIBNAME)]
        private static extern void features_DescriptorMatcher_knnMatch_10(IntPtr nativeObj, IntPtr queryDescriptors_nativeObj, IntPtr trainDescriptors_nativeObj, IntPtr matches_mat_nativeObj, int k, IntPtr mask_nativeObj, [MarshalAs(UnmanagedType.U1)] bool compactResult);
        [DllImport(LIBNAME)]
        private static extern void features_DescriptorMatcher_knnMatch_11(IntPtr nativeObj, IntPtr queryDescriptors_nativeObj, IntPtr trainDescriptors_nativeObj, IntPtr matches_mat_nativeObj, int k, IntPtr mask_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void features_DescriptorMatcher_knnMatch_12(IntPtr nativeObj, IntPtr queryDescriptors_nativeObj, IntPtr trainDescriptors_nativeObj, IntPtr matches_mat_nativeObj, int k);

        // C++:  void cv::DescriptorMatcher::radiusMatch(Mat queryDescriptors, Mat trainDescriptors, vector_vector_DMatch& matches, float maxDistance, Mat mask = Mat(), bool compactResult = false)
        [DllImport(LIBNAME)]
        private static extern void features_DescriptorMatcher_radiusMatch_10(IntPtr nativeObj, IntPtr queryDescriptors_nativeObj, IntPtr trainDescriptors_nativeObj, IntPtr matches_mat_nativeObj, float maxDistance, IntPtr mask_nativeObj, [MarshalAs(UnmanagedType.U1)] bool compactResult);
        [DllImport(LIBNAME)]
        private static extern void features_DescriptorMatcher_radiusMatch_11(IntPtr nativeObj, IntPtr queryDescriptors_nativeObj, IntPtr trainDescriptors_nativeObj, IntPtr matches_mat_nativeObj, float maxDistance, IntPtr mask_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void features_DescriptorMatcher_radiusMatch_12(IntPtr nativeObj, IntPtr queryDescriptors_nativeObj, IntPtr trainDescriptors_nativeObj, IntPtr matches_mat_nativeObj, float maxDistance);

        // C++:  void cv::DescriptorMatcher::match(Mat queryDescriptors, vector_DMatch& matches, vector_Mat masks = vector_Mat())
        [DllImport(LIBNAME)]
        private static extern void features_DescriptorMatcher_match_12(IntPtr nativeObj, IntPtr queryDescriptors_nativeObj, IntPtr matches_mat_nativeObj, IntPtr masks_mat_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void features_DescriptorMatcher_match_13(IntPtr nativeObj, IntPtr queryDescriptors_nativeObj, IntPtr matches_mat_nativeObj);

        // C++:  void cv::DescriptorMatcher::knnMatch(Mat queryDescriptors, vector_vector_DMatch& matches, int k, vector_Mat masks = vector_Mat(), bool compactResult = false)
        [DllImport(LIBNAME)]
        private static extern void features_DescriptorMatcher_knnMatch_13(IntPtr nativeObj, IntPtr queryDescriptors_nativeObj, IntPtr matches_mat_nativeObj, int k, IntPtr masks_mat_nativeObj, [MarshalAs(UnmanagedType.U1)] bool compactResult);
        [DllImport(LIBNAME)]
        private static extern void features_DescriptorMatcher_knnMatch_14(IntPtr nativeObj, IntPtr queryDescriptors_nativeObj, IntPtr matches_mat_nativeObj, int k, IntPtr masks_mat_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void features_DescriptorMatcher_knnMatch_15(IntPtr nativeObj, IntPtr queryDescriptors_nativeObj, IntPtr matches_mat_nativeObj, int k);

        // C++:  void cv::DescriptorMatcher::radiusMatch(Mat queryDescriptors, vector_vector_DMatch& matches, float maxDistance, vector_Mat masks = vector_Mat(), bool compactResult = false)
        [DllImport(LIBNAME)]
        private static extern void features_DescriptorMatcher_radiusMatch_13(IntPtr nativeObj, IntPtr queryDescriptors_nativeObj, IntPtr matches_mat_nativeObj, float maxDistance, IntPtr masks_mat_nativeObj, [MarshalAs(UnmanagedType.U1)] bool compactResult);
        [DllImport(LIBNAME)]
        private static extern void features_DescriptorMatcher_radiusMatch_14(IntPtr nativeObj, IntPtr queryDescriptors_nativeObj, IntPtr matches_mat_nativeObj, float maxDistance, IntPtr masks_mat_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void features_DescriptorMatcher_radiusMatch_15(IntPtr nativeObj, IntPtr queryDescriptors_nativeObj, IntPtr matches_mat_nativeObj, float maxDistance);

        // C++:  void cv::DescriptorMatcher::write(String fileName)
        [DllImport(LIBNAME)]
        private static extern void features_DescriptorMatcher_write_10(IntPtr nativeObj, string fileName);

        // C++:  void cv::DescriptorMatcher::read(String fileName)
        [DllImport(LIBNAME)]
        private static extern void features_DescriptorMatcher_read_10(IntPtr nativeObj, string fileName);

        // C++:  Ptr_DescriptorMatcher cv::DescriptorMatcher::clone(bool emptyTrainData = false)
        [DllImport(LIBNAME)]
        private static extern IntPtr features_DescriptorMatcher_clone_10(IntPtr nativeObj, [MarshalAs(UnmanagedType.U1)] bool emptyTrainData);
        [DllImport(LIBNAME)]
        private static extern IntPtr features_DescriptorMatcher_clone_11(IntPtr nativeObj);

        // C++: static Ptr_DescriptorMatcher cv::DescriptorMatcher::create(String descriptorMatcherType)
        [DllImport(LIBNAME)]
        private static extern IntPtr features_DescriptorMatcher_create_10(string descriptorMatcherType);

        // C++: static Ptr_DescriptorMatcher cv::DescriptorMatcher::create(DescriptorMatcher_MatcherType matcherType)
        [DllImport(LIBNAME)]
        private static extern IntPtr features_DescriptorMatcher_create_11(int matcherType);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void features_DescriptorMatcher_delete(IntPtr nativeObj);

    }
}
