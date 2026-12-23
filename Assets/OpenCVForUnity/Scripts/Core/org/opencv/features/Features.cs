
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.FeaturesModule
{
    // C++: class Features

    public partial class Features
    {

        /// <summary>
        /// C++: enum DrawMatchesFlags (cv.DrawMatchesFlags)
        /// </summary>
        public const int DrawMatchesFlags_DEFAULT = 0;

        /// <summary>
        /// C++: enum DrawMatchesFlags (cv.DrawMatchesFlags)
        /// </summary>
        public const int DrawMatchesFlags_DRAW_OVER_OUTIMG = 1;

        /// <summary>
        /// C++: enum DrawMatchesFlags (cv.DrawMatchesFlags)
        /// </summary>
        public const int DrawMatchesFlags_NOT_DRAW_SINGLE_POINTS = 2;

        /// <summary>
        /// C++: enum DrawMatchesFlags (cv.DrawMatchesFlags)
        /// </summary>
        public const int DrawMatchesFlags_DRAW_RICH_KEYPOINTS = 4;

        /// <summary>
        /// C++: enum LightGlueNormalization (cv.LightGlueNormalization)
        /// </summary>
        public const int LG_NORM_MODEL = 0;

        /// <summary>
        /// C++: enum LightGlueNormalization (cv.LightGlueNormalization)
        /// </summary>
        public const int LG_NORM_MAX_SIDE = 1;

        /// <summary>
        /// C++: enum LightGlueType (cv.LightGlueType)
        /// </summary>
        public const int LG_ALIKED = 0;

        /// <summary>
        /// C++: enum LightGlueType (cv.LightGlueType)
        /// </summary>
        public const int LG_DISK = 1;

        //
        // C++:  void cv::goodFeaturesToTrack(Mat image, vector_Point& corners, int maxCorners, double qualityLevel, double minDistance, Mat mask = Mat(), int blockSize = 3, bool useHarrisDetector = false, double k = 0.04)
        //

        /// <summary>
        ///  Determines strong corners on an image.
        /// </summary>
        /// <remarks>
        ///  The function finds the most prominent corners in the image or in the specified image region, as
        ///  described in @cite Shi94
        ///  
        ///  -   Function calculates the corner quality measure at every source image pixel using the
        ///      #cornerMinEigenVal or #cornerHarris .
        ///  -   Function performs a non-maximum suppression (the local maximums in *3 x 3* neighborhood are
        ///      retained).
        ///  -   The corners with the minimal eigenvalue less than
        ///      \f$\texttt{qualityLevel} \cdot \max_{x,y} qualityMeasureMap(x,y)\f$ are rejected.
        ///  -   The remaining corners are sorted by the quality measure in the descending order.
        ///  -   Function throws away each corner for which there is a stronger corner at a distance less than
        ///      maxDistance.
        ///  
        ///  The function can be used to initialize a point-based tracker of an object.
        ///  
        ///  @note If the function is called with different values A and B of the parameter qualityLevel , and
        ///  A &gt; B, the vector of returned corners with qualityLevel=A will be the prefix of the output vector
        ///  with qualityLevel=B .
        /// </remarks>
        /// <param name="image">
        /// Input 8-bit or floating-point 32-bit, single-channel image.
        /// </param>
        /// <param name="corners">
        /// Output vector of detected corners.
        /// </param>
        /// <param name="maxCorners">
        /// Maximum number of corners to return. If there are more corners than are found,
        ///  the strongest of them is returned. `maxCorners <= 0` implies that no limit on the maximum is set
        ///  and all detected corners are returned.
        /// </param>
        /// <param name="qualityLevel">
        /// Parameter characterizing the minimal accepted quality of image corners. The
        ///  parameter value is multiplied by the best corner quality measure, which is the minimal eigenvalue
        ///  (see #cornerMinEigenVal ) or the Harris function response (see #cornerHarris ). The corners with the
        ///  quality measure less than the product are rejected. For example, if the best corner has the
        ///  quality measure = 1500, and the qualityLevel=0.01 , then all the corners with the quality measure
        ///  less than 15 are rejected.
        /// </param>
        /// <param name="minDistance">
        /// Minimum possible Euclidean distance between the returned corners.
        /// </param>
        /// <param name="mask">
        /// Optional region of interest. If the image is not empty (it needs to have the type
        ///  CV_8UC1 and the same size as image ), it specifies the region in which the corners are detected.
        /// </param>
        /// <param name="blockSize">
        /// Size of an average block for computing a derivative covariation matrix over each
        ///  pixel neighborhood. See cornerEigenValsAndVecs .
        /// </param>
        /// <param name="useHarrisDetector">
        /// Parameter indicating whether to use a Harris detector (see #cornerHarris)
        ///  or #cornerMinEigenVal.
        /// </param>
        /// <param name="k">
        /// Free parameter of the Harris detector.
        /// </param>
        /// <remarks>
        ///  @sa  cornerMinEigenVal, cornerHarris, calcOpticalFlowPyrLK, estimateRigidTransform,
        /// </remarks>
        public static void goodFeaturesToTrack(Mat image, MatOfPoint corners, int maxCorners, double qualityLevel, double minDistance, Mat mask, int blockSize, bool useHarrisDetector, double k)
        {
            image?.ThrowIfDisposed();
            corners?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            Mat corners_mat = corners;
            features_Features_goodFeaturesToTrack_10(image._nativeObj, corners_mat._nativeObj, maxCorners, qualityLevel, minDistance, mask._nativeObj, blockSize, useHarrisDetector, k);

        }

        /// <summary>
        ///  Determines strong corners on an image.
        /// </summary>
        /// <remarks>
        ///  The function finds the most prominent corners in the image or in the specified image region, as
        ///  described in @cite Shi94
        ///  
        ///  -   Function calculates the corner quality measure at every source image pixel using the
        ///      #cornerMinEigenVal or #cornerHarris .
        ///  -   Function performs a non-maximum suppression (the local maximums in *3 x 3* neighborhood are
        ///      retained).
        ///  -   The corners with the minimal eigenvalue less than
        ///      \f$\texttt{qualityLevel} \cdot \max_{x,y} qualityMeasureMap(x,y)\f$ are rejected.
        ///  -   The remaining corners are sorted by the quality measure in the descending order.
        ///  -   Function throws away each corner for which there is a stronger corner at a distance less than
        ///      maxDistance.
        ///  
        ///  The function can be used to initialize a point-based tracker of an object.
        ///  
        ///  @note If the function is called with different values A and B of the parameter qualityLevel , and
        ///  A &gt; B, the vector of returned corners with qualityLevel=A will be the prefix of the output vector
        ///  with qualityLevel=B .
        /// </remarks>
        /// <param name="image">
        /// Input 8-bit or floating-point 32-bit, single-channel image.
        /// </param>
        /// <param name="corners">
        /// Output vector of detected corners.
        /// </param>
        /// <param name="maxCorners">
        /// Maximum number of corners to return. If there are more corners than are found,
        ///  the strongest of them is returned. `maxCorners <= 0` implies that no limit on the maximum is set
        ///  and all detected corners are returned.
        /// </param>
        /// <param name="qualityLevel">
        /// Parameter characterizing the minimal accepted quality of image corners. The
        ///  parameter value is multiplied by the best corner quality measure, which is the minimal eigenvalue
        ///  (see #cornerMinEigenVal ) or the Harris function response (see #cornerHarris ). The corners with the
        ///  quality measure less than the product are rejected. For example, if the best corner has the
        ///  quality measure = 1500, and the qualityLevel=0.01 , then all the corners with the quality measure
        ///  less than 15 are rejected.
        /// </param>
        /// <param name="minDistance">
        /// Minimum possible Euclidean distance between the returned corners.
        /// </param>
        /// <param name="mask">
        /// Optional region of interest. If the image is not empty (it needs to have the type
        ///  CV_8UC1 and the same size as image ), it specifies the region in which the corners are detected.
        /// </param>
        /// <param name="blockSize">
        /// Size of an average block for computing a derivative covariation matrix over each
        ///  pixel neighborhood. See cornerEigenValsAndVecs .
        /// </param>
        /// <param name="useHarrisDetector">
        /// Parameter indicating whether to use a Harris detector (see #cornerHarris)
        ///  or #cornerMinEigenVal.
        /// </param>
        /// <param name="k">
        /// Free parameter of the Harris detector.
        /// </param>
        /// <remarks>
        ///  @sa  cornerMinEigenVal, cornerHarris, calcOpticalFlowPyrLK, estimateRigidTransform,
        /// </remarks>
        public static void goodFeaturesToTrack(Mat image, MatOfPoint corners, int maxCorners, double qualityLevel, double minDistance, Mat mask, int blockSize, bool useHarrisDetector)
        {
            image?.ThrowIfDisposed();
            corners?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            Mat corners_mat = corners;
            features_Features_goodFeaturesToTrack_11(image._nativeObj, corners_mat._nativeObj, maxCorners, qualityLevel, minDistance, mask._nativeObj, blockSize, useHarrisDetector);

        }

        /// <summary>
        ///  Determines strong corners on an image.
        /// </summary>
        /// <remarks>
        ///  The function finds the most prominent corners in the image or in the specified image region, as
        ///  described in @cite Shi94
        ///  
        ///  -   Function calculates the corner quality measure at every source image pixel using the
        ///      #cornerMinEigenVal or #cornerHarris .
        ///  -   Function performs a non-maximum suppression (the local maximums in *3 x 3* neighborhood are
        ///      retained).
        ///  -   The corners with the minimal eigenvalue less than
        ///      \f$\texttt{qualityLevel} \cdot \max_{x,y} qualityMeasureMap(x,y)\f$ are rejected.
        ///  -   The remaining corners are sorted by the quality measure in the descending order.
        ///  -   Function throws away each corner for which there is a stronger corner at a distance less than
        ///      maxDistance.
        ///  
        ///  The function can be used to initialize a point-based tracker of an object.
        ///  
        ///  @note If the function is called with different values A and B of the parameter qualityLevel , and
        ///  A &gt; B, the vector of returned corners with qualityLevel=A will be the prefix of the output vector
        ///  with qualityLevel=B .
        /// </remarks>
        /// <param name="image">
        /// Input 8-bit or floating-point 32-bit, single-channel image.
        /// </param>
        /// <param name="corners">
        /// Output vector of detected corners.
        /// </param>
        /// <param name="maxCorners">
        /// Maximum number of corners to return. If there are more corners than are found,
        ///  the strongest of them is returned. `maxCorners <= 0` implies that no limit on the maximum is set
        ///  and all detected corners are returned.
        /// </param>
        /// <param name="qualityLevel">
        /// Parameter characterizing the minimal accepted quality of image corners. The
        ///  parameter value is multiplied by the best corner quality measure, which is the minimal eigenvalue
        ///  (see #cornerMinEigenVal ) or the Harris function response (see #cornerHarris ). The corners with the
        ///  quality measure less than the product are rejected. For example, if the best corner has the
        ///  quality measure = 1500, and the qualityLevel=0.01 , then all the corners with the quality measure
        ///  less than 15 are rejected.
        /// </param>
        /// <param name="minDistance">
        /// Minimum possible Euclidean distance between the returned corners.
        /// </param>
        /// <param name="mask">
        /// Optional region of interest. If the image is not empty (it needs to have the type
        ///  CV_8UC1 and the same size as image ), it specifies the region in which the corners are detected.
        /// </param>
        /// <param name="blockSize">
        /// Size of an average block for computing a derivative covariation matrix over each
        ///  pixel neighborhood. See cornerEigenValsAndVecs .
        /// </param>
        /// <param name="useHarrisDetector">
        /// Parameter indicating whether to use a Harris detector (see #cornerHarris)
        ///  or #cornerMinEigenVal.
        /// </param>
        /// <param name="k">
        /// Free parameter of the Harris detector.
        /// </param>
        /// <remarks>
        ///  @sa  cornerMinEigenVal, cornerHarris, calcOpticalFlowPyrLK, estimateRigidTransform,
        /// </remarks>
        public static void goodFeaturesToTrack(Mat image, MatOfPoint corners, int maxCorners, double qualityLevel, double minDistance, Mat mask, int blockSize)
        {
            image?.ThrowIfDisposed();
            corners?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            Mat corners_mat = corners;
            features_Features_goodFeaturesToTrack_12(image._nativeObj, corners_mat._nativeObj, maxCorners, qualityLevel, minDistance, mask._nativeObj, blockSize);

        }

        /// <summary>
        ///  Determines strong corners on an image.
        /// </summary>
        /// <remarks>
        ///  The function finds the most prominent corners in the image or in the specified image region, as
        ///  described in @cite Shi94
        ///  
        ///  -   Function calculates the corner quality measure at every source image pixel using the
        ///      #cornerMinEigenVal or #cornerHarris .
        ///  -   Function performs a non-maximum suppression (the local maximums in *3 x 3* neighborhood are
        ///      retained).
        ///  -   The corners with the minimal eigenvalue less than
        ///      \f$\texttt{qualityLevel} \cdot \max_{x,y} qualityMeasureMap(x,y)\f$ are rejected.
        ///  -   The remaining corners are sorted by the quality measure in the descending order.
        ///  -   Function throws away each corner for which there is a stronger corner at a distance less than
        ///      maxDistance.
        ///  
        ///  The function can be used to initialize a point-based tracker of an object.
        ///  
        ///  @note If the function is called with different values A and B of the parameter qualityLevel , and
        ///  A &gt; B, the vector of returned corners with qualityLevel=A will be the prefix of the output vector
        ///  with qualityLevel=B .
        /// </remarks>
        /// <param name="image">
        /// Input 8-bit or floating-point 32-bit, single-channel image.
        /// </param>
        /// <param name="corners">
        /// Output vector of detected corners.
        /// </param>
        /// <param name="maxCorners">
        /// Maximum number of corners to return. If there are more corners than are found,
        ///  the strongest of them is returned. `maxCorners <= 0` implies that no limit on the maximum is set
        ///  and all detected corners are returned.
        /// </param>
        /// <param name="qualityLevel">
        /// Parameter characterizing the minimal accepted quality of image corners. The
        ///  parameter value is multiplied by the best corner quality measure, which is the minimal eigenvalue
        ///  (see #cornerMinEigenVal ) or the Harris function response (see #cornerHarris ). The corners with the
        ///  quality measure less than the product are rejected. For example, if the best corner has the
        ///  quality measure = 1500, and the qualityLevel=0.01 , then all the corners with the quality measure
        ///  less than 15 are rejected.
        /// </param>
        /// <param name="minDistance">
        /// Minimum possible Euclidean distance between the returned corners.
        /// </param>
        /// <param name="mask">
        /// Optional region of interest. If the image is not empty (it needs to have the type
        ///  CV_8UC1 and the same size as image ), it specifies the region in which the corners are detected.
        /// </param>
        /// <param name="blockSize">
        /// Size of an average block for computing a derivative covariation matrix over each
        ///  pixel neighborhood. See cornerEigenValsAndVecs .
        /// </param>
        /// <param name="useHarrisDetector">
        /// Parameter indicating whether to use a Harris detector (see #cornerHarris)
        ///  or #cornerMinEigenVal.
        /// </param>
        /// <param name="k">
        /// Free parameter of the Harris detector.
        /// </param>
        /// <remarks>
        ///  @sa  cornerMinEigenVal, cornerHarris, calcOpticalFlowPyrLK, estimateRigidTransform,
        /// </remarks>
        public static void goodFeaturesToTrack(Mat image, MatOfPoint corners, int maxCorners, double qualityLevel, double minDistance, Mat mask)
        {
            image?.ThrowIfDisposed();
            corners?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            Mat corners_mat = corners;
            features_Features_goodFeaturesToTrack_13(image._nativeObj, corners_mat._nativeObj, maxCorners, qualityLevel, minDistance, mask._nativeObj);

        }

        /// <summary>
        ///  Determines strong corners on an image.
        /// </summary>
        /// <remarks>
        ///  The function finds the most prominent corners in the image or in the specified image region, as
        ///  described in @cite Shi94
        ///  
        ///  -   Function calculates the corner quality measure at every source image pixel using the
        ///      #cornerMinEigenVal or #cornerHarris .
        ///  -   Function performs a non-maximum suppression (the local maximums in *3 x 3* neighborhood are
        ///      retained).
        ///  -   The corners with the minimal eigenvalue less than
        ///      \f$\texttt{qualityLevel} \cdot \max_{x,y} qualityMeasureMap(x,y)\f$ are rejected.
        ///  -   The remaining corners are sorted by the quality measure in the descending order.
        ///  -   Function throws away each corner for which there is a stronger corner at a distance less than
        ///      maxDistance.
        ///  
        ///  The function can be used to initialize a point-based tracker of an object.
        ///  
        ///  @note If the function is called with different values A and B of the parameter qualityLevel , and
        ///  A &gt; B, the vector of returned corners with qualityLevel=A will be the prefix of the output vector
        ///  with qualityLevel=B .
        /// </remarks>
        /// <param name="image">
        /// Input 8-bit or floating-point 32-bit, single-channel image.
        /// </param>
        /// <param name="corners">
        /// Output vector of detected corners.
        /// </param>
        /// <param name="maxCorners">
        /// Maximum number of corners to return. If there are more corners than are found,
        ///  the strongest of them is returned. `maxCorners <= 0` implies that no limit on the maximum is set
        ///  and all detected corners are returned.
        /// </param>
        /// <param name="qualityLevel">
        /// Parameter characterizing the minimal accepted quality of image corners. The
        ///  parameter value is multiplied by the best corner quality measure, which is the minimal eigenvalue
        ///  (see #cornerMinEigenVal ) or the Harris function response (see #cornerHarris ). The corners with the
        ///  quality measure less than the product are rejected. For example, if the best corner has the
        ///  quality measure = 1500, and the qualityLevel=0.01 , then all the corners with the quality measure
        ///  less than 15 are rejected.
        /// </param>
        /// <param name="minDistance">
        /// Minimum possible Euclidean distance between the returned corners.
        /// </param>
        /// <param name="mask">
        /// Optional region of interest. If the image is not empty (it needs to have the type
        ///  CV_8UC1 and the same size as image ), it specifies the region in which the corners are detected.
        /// </param>
        /// <param name="blockSize">
        /// Size of an average block for computing a derivative covariation matrix over each
        ///  pixel neighborhood. See cornerEigenValsAndVecs .
        /// </param>
        /// <param name="useHarrisDetector">
        /// Parameter indicating whether to use a Harris detector (see #cornerHarris)
        ///  or #cornerMinEigenVal.
        /// </param>
        /// <param name="k">
        /// Free parameter of the Harris detector.
        /// </param>
        /// <remarks>
        ///  @sa  cornerMinEigenVal, cornerHarris, calcOpticalFlowPyrLK, estimateRigidTransform,
        /// </remarks>
        public static void goodFeaturesToTrack(Mat image, MatOfPoint corners, int maxCorners, double qualityLevel, double minDistance)
        {
            image?.ThrowIfDisposed();
            corners?.ThrowIfDisposed();
            Mat corners_mat = corners;
            features_Features_goodFeaturesToTrack_14(image._nativeObj, corners_mat._nativeObj, maxCorners, qualityLevel, minDistance);

        }

        //
        // C++:  void cv::goodFeaturesToTrack(Mat image, vector_Point& corners, int maxCorners, double qualityLevel, double minDistance, Mat mask, int blockSize, int gradientSize, bool useHarrisDetector = false, double k = 0.04)
        //

        public static void goodFeaturesToTrack(Mat image, MatOfPoint corners, int maxCorners, double qualityLevel, double minDistance, Mat mask, int blockSize, int gradientSize, bool useHarrisDetector, double k)
        {
            image?.ThrowIfDisposed();
            corners?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            Mat corners_mat = corners;
            features_Features_goodFeaturesToTrack_15(image._nativeObj, corners_mat._nativeObj, maxCorners, qualityLevel, minDistance, mask._nativeObj, blockSize, gradientSize, useHarrisDetector, k);

        }

        public static void goodFeaturesToTrack(Mat image, MatOfPoint corners, int maxCorners, double qualityLevel, double minDistance, Mat mask, int blockSize, int gradientSize, bool useHarrisDetector)
        {
            image?.ThrowIfDisposed();
            corners?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            Mat corners_mat = corners;
            features_Features_goodFeaturesToTrack_16(image._nativeObj, corners_mat._nativeObj, maxCorners, qualityLevel, minDistance, mask._nativeObj, blockSize, gradientSize, useHarrisDetector);

        }

        public static void goodFeaturesToTrack(Mat image, MatOfPoint corners, int maxCorners, double qualityLevel, double minDistance, Mat mask, int blockSize, int gradientSize)
        {
            image?.ThrowIfDisposed();
            corners?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            Mat corners_mat = corners;
            features_Features_goodFeaturesToTrack_17(image._nativeObj, corners_mat._nativeObj, maxCorners, qualityLevel, minDistance, mask._nativeObj, blockSize, gradientSize);

        }

        //
        // C++:  void cv::goodFeaturesToTrack(Mat image, Mat& corners, int maxCorners, double qualityLevel, double minDistance, Mat mask, Mat& cornersQuality, int blockSize = 3, int gradientSize = 3, bool useHarrisDetector = false, double k = 0.04)
        //

        /// <summary>
        ///  Same as above, but returns also quality measure of the detected corners.
        /// </summary>
        /// <param name="image">
        /// Input 8-bit or floating-point 32-bit, single-channel image.
        /// </param>
        /// <param name="corners">
        /// Output vector of detected corners.
        /// </param>
        /// <param name="maxCorners">
        /// Maximum number of corners to return. If there are more corners than are found,
        ///  the strongest of them is returned. `maxCorners <= 0` implies that no limit on the maximum is set
        ///  and all detected corners are returned.
        /// </param>
        /// <param name="qualityLevel">
        /// Parameter characterizing the minimal accepted quality of image corners. The
        ///  parameter value is multiplied by the best corner quality measure, which is the minimal eigenvalue
        ///  (see #cornerMinEigenVal ) or the Harris function response (see #cornerHarris ). The corners with the
        ///  quality measure less than the product are rejected. For example, if the best corner has the
        ///  quality measure = 1500, and the qualityLevel=0.01 , then all the corners with the quality measure
        ///  less than 15 are rejected.
        /// </param>
        /// <param name="minDistance">
        /// Minimum possible Euclidean distance between the returned corners.
        /// </param>
        /// <param name="mask">
        /// Region of interest. If the image is not empty (it needs to have the type
        ///  CV_8UC1 and the same size as image ), it specifies the region in which the corners are detected.
        /// </param>
        /// <param name="cornersQuality">
        /// Output vector of quality measure of the detected corners.
        /// </param>
        /// <param name="blockSize">
        /// Size of an average block for computing a derivative covariation matrix over each
        ///  pixel neighborhood. See cornerEigenValsAndVecs .
        /// </param>
        /// <param name="gradientSize">
        /// Aperture parameter for the Sobel operator used for derivatives computation.
        ///  See cornerEigenValsAndVecs .
        /// </param>
        /// <param name="useHarrisDetector">
        /// Parameter indicating whether to use a Harris detector (see #cornerHarris)
        ///  or #cornerMinEigenVal.
        /// </param>
        /// <param name="k">
        /// Free parameter of the Harris detector.
        /// </param>
        public static void goodFeaturesToTrackWithQuality(Mat image, Mat corners, int maxCorners, double qualityLevel, double minDistance, Mat mask, Mat cornersQuality, int blockSize, int gradientSize, bool useHarrisDetector, double k)
        {
            image?.ThrowIfDisposed();
            corners?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            cornersQuality?.ThrowIfDisposed();

            features_Features_goodFeaturesToTrackWithQuality_10(image._nativeObj, corners._nativeObj, maxCorners, qualityLevel, minDistance, mask._nativeObj, cornersQuality._nativeObj, blockSize, gradientSize, useHarrisDetector, k);

        }

        /// <summary>
        ///  Same as above, but returns also quality measure of the detected corners.
        /// </summary>
        /// <param name="image">
        /// Input 8-bit or floating-point 32-bit, single-channel image.
        /// </param>
        /// <param name="corners">
        /// Output vector of detected corners.
        /// </param>
        /// <param name="maxCorners">
        /// Maximum number of corners to return. If there are more corners than are found,
        ///  the strongest of them is returned. `maxCorners <= 0` implies that no limit on the maximum is set
        ///  and all detected corners are returned.
        /// </param>
        /// <param name="qualityLevel">
        /// Parameter characterizing the minimal accepted quality of image corners. The
        ///  parameter value is multiplied by the best corner quality measure, which is the minimal eigenvalue
        ///  (see #cornerMinEigenVal ) or the Harris function response (see #cornerHarris ). The corners with the
        ///  quality measure less than the product are rejected. For example, if the best corner has the
        ///  quality measure = 1500, and the qualityLevel=0.01 , then all the corners with the quality measure
        ///  less than 15 are rejected.
        /// </param>
        /// <param name="minDistance">
        /// Minimum possible Euclidean distance between the returned corners.
        /// </param>
        /// <param name="mask">
        /// Region of interest. If the image is not empty (it needs to have the type
        ///  CV_8UC1 and the same size as image ), it specifies the region in which the corners are detected.
        /// </param>
        /// <param name="cornersQuality">
        /// Output vector of quality measure of the detected corners.
        /// </param>
        /// <param name="blockSize">
        /// Size of an average block for computing a derivative covariation matrix over each
        ///  pixel neighborhood. See cornerEigenValsAndVecs .
        /// </param>
        /// <param name="gradientSize">
        /// Aperture parameter for the Sobel operator used for derivatives computation.
        ///  See cornerEigenValsAndVecs .
        /// </param>
        /// <param name="useHarrisDetector">
        /// Parameter indicating whether to use a Harris detector (see #cornerHarris)
        ///  or #cornerMinEigenVal.
        /// </param>
        /// <param name="k">
        /// Free parameter of the Harris detector.
        /// </param>
        public static void goodFeaturesToTrackWithQuality(Mat image, Mat corners, int maxCorners, double qualityLevel, double minDistance, Mat mask, Mat cornersQuality, int blockSize, int gradientSize, bool useHarrisDetector)
        {
            image?.ThrowIfDisposed();
            corners?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            cornersQuality?.ThrowIfDisposed();

            features_Features_goodFeaturesToTrackWithQuality_11(image._nativeObj, corners._nativeObj, maxCorners, qualityLevel, minDistance, mask._nativeObj, cornersQuality._nativeObj, blockSize, gradientSize, useHarrisDetector);

        }

        /// <summary>
        ///  Same as above, but returns also quality measure of the detected corners.
        /// </summary>
        /// <param name="image">
        /// Input 8-bit or floating-point 32-bit, single-channel image.
        /// </param>
        /// <param name="corners">
        /// Output vector of detected corners.
        /// </param>
        /// <param name="maxCorners">
        /// Maximum number of corners to return. If there are more corners than are found,
        ///  the strongest of them is returned. `maxCorners <= 0` implies that no limit on the maximum is set
        ///  and all detected corners are returned.
        /// </param>
        /// <param name="qualityLevel">
        /// Parameter characterizing the minimal accepted quality of image corners. The
        ///  parameter value is multiplied by the best corner quality measure, which is the minimal eigenvalue
        ///  (see #cornerMinEigenVal ) or the Harris function response (see #cornerHarris ). The corners with the
        ///  quality measure less than the product are rejected. For example, if the best corner has the
        ///  quality measure = 1500, and the qualityLevel=0.01 , then all the corners with the quality measure
        ///  less than 15 are rejected.
        /// </param>
        /// <param name="minDistance">
        /// Minimum possible Euclidean distance between the returned corners.
        /// </param>
        /// <param name="mask">
        /// Region of interest. If the image is not empty (it needs to have the type
        ///  CV_8UC1 and the same size as image ), it specifies the region in which the corners are detected.
        /// </param>
        /// <param name="cornersQuality">
        /// Output vector of quality measure of the detected corners.
        /// </param>
        /// <param name="blockSize">
        /// Size of an average block for computing a derivative covariation matrix over each
        ///  pixel neighborhood. See cornerEigenValsAndVecs .
        /// </param>
        /// <param name="gradientSize">
        /// Aperture parameter for the Sobel operator used for derivatives computation.
        ///  See cornerEigenValsAndVecs .
        /// </param>
        /// <param name="useHarrisDetector">
        /// Parameter indicating whether to use a Harris detector (see #cornerHarris)
        ///  or #cornerMinEigenVal.
        /// </param>
        /// <param name="k">
        /// Free parameter of the Harris detector.
        /// </param>
        public static void goodFeaturesToTrackWithQuality(Mat image, Mat corners, int maxCorners, double qualityLevel, double minDistance, Mat mask, Mat cornersQuality, int blockSize, int gradientSize)
        {
            image?.ThrowIfDisposed();
            corners?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            cornersQuality?.ThrowIfDisposed();

            features_Features_goodFeaturesToTrackWithQuality_12(image._nativeObj, corners._nativeObj, maxCorners, qualityLevel, minDistance, mask._nativeObj, cornersQuality._nativeObj, blockSize, gradientSize);

        }

        /// <summary>
        ///  Same as above, but returns also quality measure of the detected corners.
        /// </summary>
        /// <param name="image">
        /// Input 8-bit or floating-point 32-bit, single-channel image.
        /// </param>
        /// <param name="corners">
        /// Output vector of detected corners.
        /// </param>
        /// <param name="maxCorners">
        /// Maximum number of corners to return. If there are more corners than are found,
        ///  the strongest of them is returned. `maxCorners <= 0` implies that no limit on the maximum is set
        ///  and all detected corners are returned.
        /// </param>
        /// <param name="qualityLevel">
        /// Parameter characterizing the minimal accepted quality of image corners. The
        ///  parameter value is multiplied by the best corner quality measure, which is the minimal eigenvalue
        ///  (see #cornerMinEigenVal ) or the Harris function response (see #cornerHarris ). The corners with the
        ///  quality measure less than the product are rejected. For example, if the best corner has the
        ///  quality measure = 1500, and the qualityLevel=0.01 , then all the corners with the quality measure
        ///  less than 15 are rejected.
        /// </param>
        /// <param name="minDistance">
        /// Minimum possible Euclidean distance between the returned corners.
        /// </param>
        /// <param name="mask">
        /// Region of interest. If the image is not empty (it needs to have the type
        ///  CV_8UC1 and the same size as image ), it specifies the region in which the corners are detected.
        /// </param>
        /// <param name="cornersQuality">
        /// Output vector of quality measure of the detected corners.
        /// </param>
        /// <param name="blockSize">
        /// Size of an average block for computing a derivative covariation matrix over each
        ///  pixel neighborhood. See cornerEigenValsAndVecs .
        /// </param>
        /// <param name="gradientSize">
        /// Aperture parameter for the Sobel operator used for derivatives computation.
        ///  See cornerEigenValsAndVecs .
        /// </param>
        /// <param name="useHarrisDetector">
        /// Parameter indicating whether to use a Harris detector (see #cornerHarris)
        ///  or #cornerMinEigenVal.
        /// </param>
        /// <param name="k">
        /// Free parameter of the Harris detector.
        /// </param>
        public static void goodFeaturesToTrackWithQuality(Mat image, Mat corners, int maxCorners, double qualityLevel, double minDistance, Mat mask, Mat cornersQuality, int blockSize)
        {
            image?.ThrowIfDisposed();
            corners?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            cornersQuality?.ThrowIfDisposed();

            features_Features_goodFeaturesToTrackWithQuality_13(image._nativeObj, corners._nativeObj, maxCorners, qualityLevel, minDistance, mask._nativeObj, cornersQuality._nativeObj, blockSize);

        }

        /// <summary>
        ///  Same as above, but returns also quality measure of the detected corners.
        /// </summary>
        /// <param name="image">
        /// Input 8-bit or floating-point 32-bit, single-channel image.
        /// </param>
        /// <param name="corners">
        /// Output vector of detected corners.
        /// </param>
        /// <param name="maxCorners">
        /// Maximum number of corners to return. If there are more corners than are found,
        ///  the strongest of them is returned. `maxCorners <= 0` implies that no limit on the maximum is set
        ///  and all detected corners are returned.
        /// </param>
        /// <param name="qualityLevel">
        /// Parameter characterizing the minimal accepted quality of image corners. The
        ///  parameter value is multiplied by the best corner quality measure, which is the minimal eigenvalue
        ///  (see #cornerMinEigenVal ) or the Harris function response (see #cornerHarris ). The corners with the
        ///  quality measure less than the product are rejected. For example, if the best corner has the
        ///  quality measure = 1500, and the qualityLevel=0.01 , then all the corners with the quality measure
        ///  less than 15 are rejected.
        /// </param>
        /// <param name="minDistance">
        /// Minimum possible Euclidean distance between the returned corners.
        /// </param>
        /// <param name="mask">
        /// Region of interest. If the image is not empty (it needs to have the type
        ///  CV_8UC1 and the same size as image ), it specifies the region in which the corners are detected.
        /// </param>
        /// <param name="cornersQuality">
        /// Output vector of quality measure of the detected corners.
        /// </param>
        /// <param name="blockSize">
        /// Size of an average block for computing a derivative covariation matrix over each
        ///  pixel neighborhood. See cornerEigenValsAndVecs .
        /// </param>
        /// <param name="gradientSize">
        /// Aperture parameter for the Sobel operator used for derivatives computation.
        ///  See cornerEigenValsAndVecs .
        /// </param>
        /// <param name="useHarrisDetector">
        /// Parameter indicating whether to use a Harris detector (see #cornerHarris)
        ///  or #cornerMinEigenVal.
        /// </param>
        /// <param name="k">
        /// Free parameter of the Harris detector.
        /// </param>
        public static void goodFeaturesToTrackWithQuality(Mat image, Mat corners, int maxCorners, double qualityLevel, double minDistance, Mat mask, Mat cornersQuality)
        {
            image?.ThrowIfDisposed();
            corners?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            cornersQuality?.ThrowIfDisposed();

            features_Features_goodFeaturesToTrackWithQuality_14(image._nativeObj, corners._nativeObj, maxCorners, qualityLevel, minDistance, mask._nativeObj, cornersQuality._nativeObj);

        }

        //
        // C++:  void cv::drawKeypoints(Mat image, vector_KeyPoint keypoints, Mat& outImage, Scalar color = Scalar::all(-1), DrawMatchesFlags flags = DrawMatchesFlags::DEFAULT)
        //

        /// <summary>
        ///  Draws keypoints.
        /// </summary>
        /// <param name="image">
        /// Source image.
        /// </param>
        /// <param name="keypoints">
        /// Keypoints from the source image.
        /// </param>
        /// <param name="outImage">
        /// Output image. Its content depends on the flags value defining what is drawn in the
        ///  output image. See possible flags bit values below.
        /// </param>
        /// <param name="color">
        /// Color of keypoints.
        /// </param>
        /// <param name="flags">
        /// Flags setting drawing features. Possible flags bit values are defined by
        ///  DrawMatchesFlags. See details above in drawMatches .
        /// </param>
        /// <remarks>
        ///  @note
        ///  For Python API, flags are modified as cv.DRAW_MATCHES_FLAGS_DEFAULT,
        ///  cv.DRAW_MATCHES_FLAGS_DRAW_RICH_KEYPOINTS, cv.DRAW_MATCHES_FLAGS_DRAW_OVER_OUTIMG,
        ///  cv.DRAW_MATCHES_FLAGS_NOT_DRAW_SINGLE_POINTS
        /// </remarks>
        public static void drawKeypoints(Mat image, MatOfKeyPoint keypoints, Mat outImage, Scalar color, int flags)
        {
            image?.ThrowIfDisposed();
            keypoints?.ThrowIfDisposed();
            outImage?.ThrowIfDisposed();
            Mat keypoints_mat = keypoints;
            features_Features_drawKeypoints_10(image._nativeObj, keypoints_mat._nativeObj, outImage._nativeObj, color.val[0], color.val[1], color.val[2], color.val[3], flags);

        }

        /// <summary>
        ///  Draws keypoints.
        /// </summary>
        /// <param name="image">
        /// Source image.
        /// </param>
        /// <param name="keypoints">
        /// Keypoints from the source image.
        /// </param>
        /// <param name="outImage">
        /// Output image. Its content depends on the flags value defining what is drawn in the
        ///  output image. See possible flags bit values below.
        /// </param>
        /// <param name="color">
        /// Color of keypoints.
        /// </param>
        /// <param name="flags">
        /// Flags setting drawing features. Possible flags bit values are defined by
        ///  DrawMatchesFlags. See details above in drawMatches .
        /// </param>
        /// <remarks>
        ///  @note
        ///  For Python API, flags are modified as cv.DRAW_MATCHES_FLAGS_DEFAULT,
        ///  cv.DRAW_MATCHES_FLAGS_DRAW_RICH_KEYPOINTS, cv.DRAW_MATCHES_FLAGS_DRAW_OVER_OUTIMG,
        ///  cv.DRAW_MATCHES_FLAGS_NOT_DRAW_SINGLE_POINTS
        /// </remarks>
        public static void drawKeypoints(Mat image, MatOfKeyPoint keypoints, Mat outImage, Scalar color)
        {
            image?.ThrowIfDisposed();
            keypoints?.ThrowIfDisposed();
            outImage?.ThrowIfDisposed();
            Mat keypoints_mat = keypoints;
            features_Features_drawKeypoints_11(image._nativeObj, keypoints_mat._nativeObj, outImage._nativeObj, color.val[0], color.val[1], color.val[2], color.val[3]);

        }

        /// <summary>
        ///  Draws keypoints.
        /// </summary>
        /// <param name="image">
        /// Source image.
        /// </param>
        /// <param name="keypoints">
        /// Keypoints from the source image.
        /// </param>
        /// <param name="outImage">
        /// Output image. Its content depends on the flags value defining what is drawn in the
        ///  output image. See possible flags bit values below.
        /// </param>
        /// <param name="color">
        /// Color of keypoints.
        /// </param>
        /// <param name="flags">
        /// Flags setting drawing features. Possible flags bit values are defined by
        ///  DrawMatchesFlags. See details above in drawMatches .
        /// </param>
        /// <remarks>
        ///  @note
        ///  For Python API, flags are modified as cv.DRAW_MATCHES_FLAGS_DEFAULT,
        ///  cv.DRAW_MATCHES_FLAGS_DRAW_RICH_KEYPOINTS, cv.DRAW_MATCHES_FLAGS_DRAW_OVER_OUTIMG,
        ///  cv.DRAW_MATCHES_FLAGS_NOT_DRAW_SINGLE_POINTS
        /// </remarks>
        public static void drawKeypoints(Mat image, MatOfKeyPoint keypoints, Mat outImage)
        {
            image?.ThrowIfDisposed();
            keypoints?.ThrowIfDisposed();
            outImage?.ThrowIfDisposed();
            Mat keypoints_mat = keypoints;
            features_Features_drawKeypoints_12(image._nativeObj, keypoints_mat._nativeObj, outImage._nativeObj);

        }

        //
        // C++:  void cv::drawMatches(Mat img1, vector_KeyPoint keypoints1, Mat img2, vector_KeyPoint keypoints2, vector_DMatch matches1to2, Mat& outImg, Scalar matchColor = Scalar::all(-1), Scalar singlePointColor = Scalar::all(-1), vector_char matchesMask = std::vector<char>(), DrawMatchesFlags flags = DrawMatchesFlags::DEFAULT)
        //

        /// <summary>
        ///  Draws the found matches of keypoints from two images.
        /// </summary>
        /// <param name="img1">
        /// First source image.
        /// </param>
        /// <param name="keypoints1">
        /// Keypoints from the first source image.
        /// </param>
        /// <param name="img2">
        /// Second source image.
        /// </param>
        /// <param name="keypoints2">
        /// Keypoints from the second source image.
        /// </param>
        /// <param name="matches1to2">
        /// Matches from the first image to the second one, which means that keypoints1[i]
        ///  has a corresponding point in keypoints2[matches[i]] .
        /// </param>
        /// <param name="outImg">
        /// Output image. Its content depends on the flags value defining what is drawn in the
        ///  output image. See possible flags bit values below.
        /// </param>
        /// <param name="matchColor">
        /// Color of matches (lines and connected keypoints). If matchColor==Scalar::all(-1)
        ///  , the color is generated randomly.
        /// </param>
        /// <param name="singlePointColor">
        /// Color of single keypoints (circles), which means that keypoints do not
        ///  have the matches. If singlePointColor==Scalar::all(-1) , the color is generated randomly.
        /// </param>
        /// <param name="matchesMask">
        /// Mask determining which matches are drawn. If the mask is empty, all matches are
        ///  drawn.
        /// </param>
        /// <param name="flags">
        /// Flags setting drawing features. Possible flags bit values are defined by
        ///  DrawMatchesFlags.
        /// </param>
        /// <remarks>
        ///  This function draws matches of keypoints from two images in the output image. Match is a line
        ///  connecting two keypoints (circles). See cv::DrawMatchesFlags.
        /// </remarks>
        public static void drawMatches(Mat img1, MatOfKeyPoint keypoints1, Mat img2, MatOfKeyPoint keypoints2, MatOfDMatch matches1to2, Mat outImg, Scalar matchColor, Scalar singlePointColor, MatOfByte matchesMask, int flags)
        {
            img1?.ThrowIfDisposed();
            keypoints1?.ThrowIfDisposed();
            img2?.ThrowIfDisposed();
            keypoints2?.ThrowIfDisposed();
            matches1to2?.ThrowIfDisposed();
            outImg?.ThrowIfDisposed();
            matchesMask?.ThrowIfDisposed();
            Mat keypoints1_mat = keypoints1;
            Mat keypoints2_mat = keypoints2;
            Mat matches1to2_mat = matches1to2;
            Mat matchesMask_mat = matchesMask;
            features_Features_drawMatches_10(img1._nativeObj, keypoints1_mat._nativeObj, img2._nativeObj, keypoints2_mat._nativeObj, matches1to2_mat._nativeObj, outImg._nativeObj, matchColor.val[0], matchColor.val[1], matchColor.val[2], matchColor.val[3], singlePointColor.val[0], singlePointColor.val[1], singlePointColor.val[2], singlePointColor.val[3], matchesMask_mat._nativeObj, flags);

        }

        /// <summary>
        ///  Draws the found matches of keypoints from two images.
        /// </summary>
        /// <param name="img1">
        /// First source image.
        /// </param>
        /// <param name="keypoints1">
        /// Keypoints from the first source image.
        /// </param>
        /// <param name="img2">
        /// Second source image.
        /// </param>
        /// <param name="keypoints2">
        /// Keypoints from the second source image.
        /// </param>
        /// <param name="matches1to2">
        /// Matches from the first image to the second one, which means that keypoints1[i]
        ///  has a corresponding point in keypoints2[matches[i]] .
        /// </param>
        /// <param name="outImg">
        /// Output image. Its content depends on the flags value defining what is drawn in the
        ///  output image. See possible flags bit values below.
        /// </param>
        /// <param name="matchColor">
        /// Color of matches (lines and connected keypoints). If matchColor==Scalar::all(-1)
        ///  , the color is generated randomly.
        /// </param>
        /// <param name="singlePointColor">
        /// Color of single keypoints (circles), which means that keypoints do not
        ///  have the matches. If singlePointColor==Scalar::all(-1) , the color is generated randomly.
        /// </param>
        /// <param name="matchesMask">
        /// Mask determining which matches are drawn. If the mask is empty, all matches are
        ///  drawn.
        /// </param>
        /// <param name="flags">
        /// Flags setting drawing features. Possible flags bit values are defined by
        ///  DrawMatchesFlags.
        /// </param>
        /// <remarks>
        ///  This function draws matches of keypoints from two images in the output image. Match is a line
        ///  connecting two keypoints (circles). See cv::DrawMatchesFlags.
        /// </remarks>
        public static void drawMatches(Mat img1, MatOfKeyPoint keypoints1, Mat img2, MatOfKeyPoint keypoints2, MatOfDMatch matches1to2, Mat outImg, Scalar matchColor, Scalar singlePointColor, MatOfByte matchesMask)
        {
            img1?.ThrowIfDisposed();
            keypoints1?.ThrowIfDisposed();
            img2?.ThrowIfDisposed();
            keypoints2?.ThrowIfDisposed();
            matches1to2?.ThrowIfDisposed();
            outImg?.ThrowIfDisposed();
            matchesMask?.ThrowIfDisposed();
            Mat keypoints1_mat = keypoints1;
            Mat keypoints2_mat = keypoints2;
            Mat matches1to2_mat = matches1to2;
            Mat matchesMask_mat = matchesMask;
            features_Features_drawMatches_11(img1._nativeObj, keypoints1_mat._nativeObj, img2._nativeObj, keypoints2_mat._nativeObj, matches1to2_mat._nativeObj, outImg._nativeObj, matchColor.val[0], matchColor.val[1], matchColor.val[2], matchColor.val[3], singlePointColor.val[0], singlePointColor.val[1], singlePointColor.val[2], singlePointColor.val[3], matchesMask_mat._nativeObj);

        }

        /// <summary>
        ///  Draws the found matches of keypoints from two images.
        /// </summary>
        /// <param name="img1">
        /// First source image.
        /// </param>
        /// <param name="keypoints1">
        /// Keypoints from the first source image.
        /// </param>
        /// <param name="img2">
        /// Second source image.
        /// </param>
        /// <param name="keypoints2">
        /// Keypoints from the second source image.
        /// </param>
        /// <param name="matches1to2">
        /// Matches from the first image to the second one, which means that keypoints1[i]
        ///  has a corresponding point in keypoints2[matches[i]] .
        /// </param>
        /// <param name="outImg">
        /// Output image. Its content depends on the flags value defining what is drawn in the
        ///  output image. See possible flags bit values below.
        /// </param>
        /// <param name="matchColor">
        /// Color of matches (lines and connected keypoints). If matchColor==Scalar::all(-1)
        ///  , the color is generated randomly.
        /// </param>
        /// <param name="singlePointColor">
        /// Color of single keypoints (circles), which means that keypoints do not
        ///  have the matches. If singlePointColor==Scalar::all(-1) , the color is generated randomly.
        /// </param>
        /// <param name="matchesMask">
        /// Mask determining which matches are drawn. If the mask is empty, all matches are
        ///  drawn.
        /// </param>
        /// <param name="flags">
        /// Flags setting drawing features. Possible flags bit values are defined by
        ///  DrawMatchesFlags.
        /// </param>
        /// <remarks>
        ///  This function draws matches of keypoints from two images in the output image. Match is a line
        ///  connecting two keypoints (circles). See cv::DrawMatchesFlags.
        /// </remarks>
        public static void drawMatches(Mat img1, MatOfKeyPoint keypoints1, Mat img2, MatOfKeyPoint keypoints2, MatOfDMatch matches1to2, Mat outImg, Scalar matchColor, Scalar singlePointColor)
        {
            img1?.ThrowIfDisposed();
            keypoints1?.ThrowIfDisposed();
            img2?.ThrowIfDisposed();
            keypoints2?.ThrowIfDisposed();
            matches1to2?.ThrowIfDisposed();
            outImg?.ThrowIfDisposed();
            Mat keypoints1_mat = keypoints1;
            Mat keypoints2_mat = keypoints2;
            Mat matches1to2_mat = matches1to2;
            features_Features_drawMatches_12(img1._nativeObj, keypoints1_mat._nativeObj, img2._nativeObj, keypoints2_mat._nativeObj, matches1to2_mat._nativeObj, outImg._nativeObj, matchColor.val[0], matchColor.val[1], matchColor.val[2], matchColor.val[3], singlePointColor.val[0], singlePointColor.val[1], singlePointColor.val[2], singlePointColor.val[3]);

        }

        /// <summary>
        ///  Draws the found matches of keypoints from two images.
        /// </summary>
        /// <param name="img1">
        /// First source image.
        /// </param>
        /// <param name="keypoints1">
        /// Keypoints from the first source image.
        /// </param>
        /// <param name="img2">
        /// Second source image.
        /// </param>
        /// <param name="keypoints2">
        /// Keypoints from the second source image.
        /// </param>
        /// <param name="matches1to2">
        /// Matches from the first image to the second one, which means that keypoints1[i]
        ///  has a corresponding point in keypoints2[matches[i]] .
        /// </param>
        /// <param name="outImg">
        /// Output image. Its content depends on the flags value defining what is drawn in the
        ///  output image. See possible flags bit values below.
        /// </param>
        /// <param name="matchColor">
        /// Color of matches (lines and connected keypoints). If matchColor==Scalar::all(-1)
        ///  , the color is generated randomly.
        /// </param>
        /// <param name="singlePointColor">
        /// Color of single keypoints (circles), which means that keypoints do not
        ///  have the matches. If singlePointColor==Scalar::all(-1) , the color is generated randomly.
        /// </param>
        /// <param name="matchesMask">
        /// Mask determining which matches are drawn. If the mask is empty, all matches are
        ///  drawn.
        /// </param>
        /// <param name="flags">
        /// Flags setting drawing features. Possible flags bit values are defined by
        ///  DrawMatchesFlags.
        /// </param>
        /// <remarks>
        ///  This function draws matches of keypoints from two images in the output image. Match is a line
        ///  connecting two keypoints (circles). See cv::DrawMatchesFlags.
        /// </remarks>
        public static void drawMatches(Mat img1, MatOfKeyPoint keypoints1, Mat img2, MatOfKeyPoint keypoints2, MatOfDMatch matches1to2, Mat outImg, Scalar matchColor)
        {
            img1?.ThrowIfDisposed();
            keypoints1?.ThrowIfDisposed();
            img2?.ThrowIfDisposed();
            keypoints2?.ThrowIfDisposed();
            matches1to2?.ThrowIfDisposed();
            outImg?.ThrowIfDisposed();
            Mat keypoints1_mat = keypoints1;
            Mat keypoints2_mat = keypoints2;
            Mat matches1to2_mat = matches1to2;
            features_Features_drawMatches_13(img1._nativeObj, keypoints1_mat._nativeObj, img2._nativeObj, keypoints2_mat._nativeObj, matches1to2_mat._nativeObj, outImg._nativeObj, matchColor.val[0], matchColor.val[1], matchColor.val[2], matchColor.val[3]);

        }

        /// <summary>
        ///  Draws the found matches of keypoints from two images.
        /// </summary>
        /// <param name="img1">
        /// First source image.
        /// </param>
        /// <param name="keypoints1">
        /// Keypoints from the first source image.
        /// </param>
        /// <param name="img2">
        /// Second source image.
        /// </param>
        /// <param name="keypoints2">
        /// Keypoints from the second source image.
        /// </param>
        /// <param name="matches1to2">
        /// Matches from the first image to the second one, which means that keypoints1[i]
        ///  has a corresponding point in keypoints2[matches[i]] .
        /// </param>
        /// <param name="outImg">
        /// Output image. Its content depends on the flags value defining what is drawn in the
        ///  output image. See possible flags bit values below.
        /// </param>
        /// <param name="matchColor">
        /// Color of matches (lines and connected keypoints). If matchColor==Scalar::all(-1)
        ///  , the color is generated randomly.
        /// </param>
        /// <param name="singlePointColor">
        /// Color of single keypoints (circles), which means that keypoints do not
        ///  have the matches. If singlePointColor==Scalar::all(-1) , the color is generated randomly.
        /// </param>
        /// <param name="matchesMask">
        /// Mask determining which matches are drawn. If the mask is empty, all matches are
        ///  drawn.
        /// </param>
        /// <param name="flags">
        /// Flags setting drawing features. Possible flags bit values are defined by
        ///  DrawMatchesFlags.
        /// </param>
        /// <remarks>
        ///  This function draws matches of keypoints from two images in the output image. Match is a line
        ///  connecting two keypoints (circles). See cv::DrawMatchesFlags.
        /// </remarks>
        public static void drawMatches(Mat img1, MatOfKeyPoint keypoints1, Mat img2, MatOfKeyPoint keypoints2, MatOfDMatch matches1to2, Mat outImg)
        {
            img1?.ThrowIfDisposed();
            keypoints1?.ThrowIfDisposed();
            img2?.ThrowIfDisposed();
            keypoints2?.ThrowIfDisposed();
            matches1to2?.ThrowIfDisposed();
            outImg?.ThrowIfDisposed();
            Mat keypoints1_mat = keypoints1;
            Mat keypoints2_mat = keypoints2;
            Mat matches1to2_mat = matches1to2;
            features_Features_drawMatches_14(img1._nativeObj, keypoints1_mat._nativeObj, img2._nativeObj, keypoints2_mat._nativeObj, matches1to2_mat._nativeObj, outImg._nativeObj);

        }

        //
        // C++:  void cv::drawMatches(Mat img1, vector_KeyPoint keypoints1, Mat img2, vector_KeyPoint keypoints2, vector_DMatch matches1to2, Mat& outImg, int matchesThickness, Scalar matchColor = Scalar::all(-1), Scalar singlePointColor = Scalar::all(-1), vector_char matchesMask = std::vector<char>(), DrawMatchesFlags flags = DrawMatchesFlags::DEFAULT)
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static void drawMatches(Mat img1, MatOfKeyPoint keypoints1, Mat img2, MatOfKeyPoint keypoints2, MatOfDMatch matches1to2, Mat outImg, int matchesThickness, Scalar matchColor, Scalar singlePointColor, MatOfByte matchesMask, int flags)
        {
            img1?.ThrowIfDisposed();
            keypoints1?.ThrowIfDisposed();
            img2?.ThrowIfDisposed();
            keypoints2?.ThrowIfDisposed();
            matches1to2?.ThrowIfDisposed();
            outImg?.ThrowIfDisposed();
            matchesMask?.ThrowIfDisposed();
            Mat keypoints1_mat = keypoints1;
            Mat keypoints2_mat = keypoints2;
            Mat matches1to2_mat = matches1to2;
            Mat matchesMask_mat = matchesMask;
            features_Features_drawMatches_15(img1._nativeObj, keypoints1_mat._nativeObj, img2._nativeObj, keypoints2_mat._nativeObj, matches1to2_mat._nativeObj, outImg._nativeObj, matchesThickness, matchColor.val[0], matchColor.val[1], matchColor.val[2], matchColor.val[3], singlePointColor.val[0], singlePointColor.val[1], singlePointColor.val[2], singlePointColor.val[3], matchesMask_mat._nativeObj, flags);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static void drawMatches(Mat img1, MatOfKeyPoint keypoints1, Mat img2, MatOfKeyPoint keypoints2, MatOfDMatch matches1to2, Mat outImg, int matchesThickness, Scalar matchColor, Scalar singlePointColor, MatOfByte matchesMask)
        {
            img1?.ThrowIfDisposed();
            keypoints1?.ThrowIfDisposed();
            img2?.ThrowIfDisposed();
            keypoints2?.ThrowIfDisposed();
            matches1to2?.ThrowIfDisposed();
            outImg?.ThrowIfDisposed();
            matchesMask?.ThrowIfDisposed();
            Mat keypoints1_mat = keypoints1;
            Mat keypoints2_mat = keypoints2;
            Mat matches1to2_mat = matches1to2;
            Mat matchesMask_mat = matchesMask;
            features_Features_drawMatches_16(img1._nativeObj, keypoints1_mat._nativeObj, img2._nativeObj, keypoints2_mat._nativeObj, matches1to2_mat._nativeObj, outImg._nativeObj, matchesThickness, matchColor.val[0], matchColor.val[1], matchColor.val[2], matchColor.val[3], singlePointColor.val[0], singlePointColor.val[1], singlePointColor.val[2], singlePointColor.val[3], matchesMask_mat._nativeObj);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static void drawMatches(Mat img1, MatOfKeyPoint keypoints1, Mat img2, MatOfKeyPoint keypoints2, MatOfDMatch matches1to2, Mat outImg, int matchesThickness, Scalar matchColor, Scalar singlePointColor)
        {
            img1?.ThrowIfDisposed();
            keypoints1?.ThrowIfDisposed();
            img2?.ThrowIfDisposed();
            keypoints2?.ThrowIfDisposed();
            matches1to2?.ThrowIfDisposed();
            outImg?.ThrowIfDisposed();
            Mat keypoints1_mat = keypoints1;
            Mat keypoints2_mat = keypoints2;
            Mat matches1to2_mat = matches1to2;
            features_Features_drawMatches_17(img1._nativeObj, keypoints1_mat._nativeObj, img2._nativeObj, keypoints2_mat._nativeObj, matches1to2_mat._nativeObj, outImg._nativeObj, matchesThickness, matchColor.val[0], matchColor.val[1], matchColor.val[2], matchColor.val[3], singlePointColor.val[0], singlePointColor.val[1], singlePointColor.val[2], singlePointColor.val[3]);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static void drawMatches(Mat img1, MatOfKeyPoint keypoints1, Mat img2, MatOfKeyPoint keypoints2, MatOfDMatch matches1to2, Mat outImg, int matchesThickness, Scalar matchColor)
        {
            img1?.ThrowIfDisposed();
            keypoints1?.ThrowIfDisposed();
            img2?.ThrowIfDisposed();
            keypoints2?.ThrowIfDisposed();
            matches1to2?.ThrowIfDisposed();
            outImg?.ThrowIfDisposed();
            Mat keypoints1_mat = keypoints1;
            Mat keypoints2_mat = keypoints2;
            Mat matches1to2_mat = matches1to2;
            features_Features_drawMatches_18(img1._nativeObj, keypoints1_mat._nativeObj, img2._nativeObj, keypoints2_mat._nativeObj, matches1to2_mat._nativeObj, outImg._nativeObj, matchesThickness, matchColor.val[0], matchColor.val[1], matchColor.val[2], matchColor.val[3]);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static void drawMatches(Mat img1, MatOfKeyPoint keypoints1, Mat img2, MatOfKeyPoint keypoints2, MatOfDMatch matches1to2, Mat outImg, int matchesThickness)
        {
            img1?.ThrowIfDisposed();
            keypoints1?.ThrowIfDisposed();
            img2?.ThrowIfDisposed();
            keypoints2?.ThrowIfDisposed();
            matches1to2?.ThrowIfDisposed();
            outImg?.ThrowIfDisposed();
            Mat keypoints1_mat = keypoints1;
            Mat keypoints2_mat = keypoints2;
            Mat matches1to2_mat = matches1to2;
            features_Features_drawMatches_19(img1._nativeObj, keypoints1_mat._nativeObj, img2._nativeObj, keypoints2_mat._nativeObj, matches1to2_mat._nativeObj, outImg._nativeObj, matchesThickness);

        }

        //
        // C++:  void cv::drawMatches(Mat img1, vector_KeyPoint keypoints1, Mat img2, vector_KeyPoint keypoints2, vector_vector_DMatch matches1to2, Mat& outImg, Scalar matchColor = Scalar::all(-1), Scalar singlePointColor = Scalar::all(-1), vector_vector_char matchesMask = std::vector<std::vector<char> >(), DrawMatchesFlags flags = DrawMatchesFlags::DEFAULT)
        //

        public static void drawMatchesKnn(Mat img1, MatOfKeyPoint keypoints1, Mat img2, MatOfKeyPoint keypoints2, List<MatOfDMatch> matches1to2, Mat outImg, Scalar matchColor, Scalar singlePointColor, List<MatOfByte> matchesMask, int flags)
        {
            img1?.ThrowIfDisposed();
            keypoints1?.ThrowIfDisposed();
            img2?.ThrowIfDisposed();
            keypoints2?.ThrowIfDisposed();
            outImg?.ThrowIfDisposed();
            Mat keypoints1_mat = keypoints1;
            Mat keypoints2_mat = keypoints2;
            using Mat matches1to2_mat = Converters.vector_vector_DMatch_to_Mat(matches1to2);
            using Mat matchesMask_mat = Converters.vector_vector_char_to_Mat(matchesMask);
            features_Features_drawMatchesKnn_10(img1._nativeObj, keypoints1_mat._nativeObj, img2._nativeObj, keypoints2_mat._nativeObj, matches1to2_mat._nativeObj, outImg._nativeObj, matchColor.val[0], matchColor.val[1], matchColor.val[2], matchColor.val[3], singlePointColor.val[0], singlePointColor.val[1], singlePointColor.val[2], singlePointColor.val[3], matchesMask_mat._nativeObj, flags);

        }

        public static void drawMatchesKnn(Mat img1, MatOfKeyPoint keypoints1, Mat img2, MatOfKeyPoint keypoints2, List<MatOfDMatch> matches1to2, Mat outImg, Scalar matchColor, Scalar singlePointColor, List<MatOfByte> matchesMask)
        {
            img1?.ThrowIfDisposed();
            keypoints1?.ThrowIfDisposed();
            img2?.ThrowIfDisposed();
            keypoints2?.ThrowIfDisposed();
            outImg?.ThrowIfDisposed();
            Mat keypoints1_mat = keypoints1;
            Mat keypoints2_mat = keypoints2;
            using Mat matches1to2_mat = Converters.vector_vector_DMatch_to_Mat(matches1to2);
            using Mat matchesMask_mat = Converters.vector_vector_char_to_Mat(matchesMask);
            features_Features_drawMatchesKnn_11(img1._nativeObj, keypoints1_mat._nativeObj, img2._nativeObj, keypoints2_mat._nativeObj, matches1to2_mat._nativeObj, outImg._nativeObj, matchColor.val[0], matchColor.val[1], matchColor.val[2], matchColor.val[3], singlePointColor.val[0], singlePointColor.val[1], singlePointColor.val[2], singlePointColor.val[3], matchesMask_mat._nativeObj);

        }

        public static void drawMatchesKnn(Mat img1, MatOfKeyPoint keypoints1, Mat img2, MatOfKeyPoint keypoints2, List<MatOfDMatch> matches1to2, Mat outImg, Scalar matchColor, Scalar singlePointColor)
        {
            img1?.ThrowIfDisposed();
            keypoints1?.ThrowIfDisposed();
            img2?.ThrowIfDisposed();
            keypoints2?.ThrowIfDisposed();
            outImg?.ThrowIfDisposed();
            Mat keypoints1_mat = keypoints1;
            Mat keypoints2_mat = keypoints2;
            using Mat matches1to2_mat = Converters.vector_vector_DMatch_to_Mat(matches1to2);
            features_Features_drawMatchesKnn_12(img1._nativeObj, keypoints1_mat._nativeObj, img2._nativeObj, keypoints2_mat._nativeObj, matches1to2_mat._nativeObj, outImg._nativeObj, matchColor.val[0], matchColor.val[1], matchColor.val[2], matchColor.val[3], singlePointColor.val[0], singlePointColor.val[1], singlePointColor.val[2], singlePointColor.val[3]);

        }

        public static void drawMatchesKnn(Mat img1, MatOfKeyPoint keypoints1, Mat img2, MatOfKeyPoint keypoints2, List<MatOfDMatch> matches1to2, Mat outImg, Scalar matchColor)
        {
            img1?.ThrowIfDisposed();
            keypoints1?.ThrowIfDisposed();
            img2?.ThrowIfDisposed();
            keypoints2?.ThrowIfDisposed();
            outImg?.ThrowIfDisposed();
            Mat keypoints1_mat = keypoints1;
            Mat keypoints2_mat = keypoints2;
            using Mat matches1to2_mat = Converters.vector_vector_DMatch_to_Mat(matches1to2);
            features_Features_drawMatchesKnn_13(img1._nativeObj, keypoints1_mat._nativeObj, img2._nativeObj, keypoints2_mat._nativeObj, matches1to2_mat._nativeObj, outImg._nativeObj, matchColor.val[0], matchColor.val[1], matchColor.val[2], matchColor.val[3]);

        }

        public static void drawMatchesKnn(Mat img1, MatOfKeyPoint keypoints1, Mat img2, MatOfKeyPoint keypoints2, List<MatOfDMatch> matches1to2, Mat outImg)
        {
            img1?.ThrowIfDisposed();
            keypoints1?.ThrowIfDisposed();
            img2?.ThrowIfDisposed();
            keypoints2?.ThrowIfDisposed();
            outImg?.ThrowIfDisposed();
            Mat keypoints1_mat = keypoints1;
            Mat keypoints2_mat = keypoints2;
            using Mat matches1to2_mat = Converters.vector_vector_DMatch_to_Mat(matches1to2);
            features_Features_drawMatchesKnn_14(img1._nativeObj, keypoints1_mat._nativeObj, img2._nativeObj, keypoints2_mat._nativeObj, matches1to2_mat._nativeObj, outImg._nativeObj);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:  void cv::goodFeaturesToTrack(Mat image, vector_Point& corners, int maxCorners, double qualityLevel, double minDistance, Mat mask = Mat(), int blockSize = 3, bool useHarrisDetector = false, double k = 0.04)
        [DllImport(LIBNAME)]
        private static extern void features_Features_goodFeaturesToTrack_10(IntPtr image_nativeObj, IntPtr corners_mat_nativeObj, int maxCorners, double qualityLevel, double minDistance, IntPtr mask_nativeObj, int blockSize, [MarshalAs(UnmanagedType.U1)] bool useHarrisDetector, double k);
        [DllImport(LIBNAME)]
        private static extern void features_Features_goodFeaturesToTrack_11(IntPtr image_nativeObj, IntPtr corners_mat_nativeObj, int maxCorners, double qualityLevel, double minDistance, IntPtr mask_nativeObj, int blockSize, [MarshalAs(UnmanagedType.U1)] bool useHarrisDetector);
        [DllImport(LIBNAME)]
        private static extern void features_Features_goodFeaturesToTrack_12(IntPtr image_nativeObj, IntPtr corners_mat_nativeObj, int maxCorners, double qualityLevel, double minDistance, IntPtr mask_nativeObj, int blockSize);
        [DllImport(LIBNAME)]
        private static extern void features_Features_goodFeaturesToTrack_13(IntPtr image_nativeObj, IntPtr corners_mat_nativeObj, int maxCorners, double qualityLevel, double minDistance, IntPtr mask_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void features_Features_goodFeaturesToTrack_14(IntPtr image_nativeObj, IntPtr corners_mat_nativeObj, int maxCorners, double qualityLevel, double minDistance);

        // C++:  void cv::goodFeaturesToTrack(Mat image, vector_Point& corners, int maxCorners, double qualityLevel, double minDistance, Mat mask, int blockSize, int gradientSize, bool useHarrisDetector = false, double k = 0.04)
        [DllImport(LIBNAME)]
        private static extern void features_Features_goodFeaturesToTrack_15(IntPtr image_nativeObj, IntPtr corners_mat_nativeObj, int maxCorners, double qualityLevel, double minDistance, IntPtr mask_nativeObj, int blockSize, int gradientSize, [MarshalAs(UnmanagedType.U1)] bool useHarrisDetector, double k);
        [DllImport(LIBNAME)]
        private static extern void features_Features_goodFeaturesToTrack_16(IntPtr image_nativeObj, IntPtr corners_mat_nativeObj, int maxCorners, double qualityLevel, double minDistance, IntPtr mask_nativeObj, int blockSize, int gradientSize, [MarshalAs(UnmanagedType.U1)] bool useHarrisDetector);
        [DllImport(LIBNAME)]
        private static extern void features_Features_goodFeaturesToTrack_17(IntPtr image_nativeObj, IntPtr corners_mat_nativeObj, int maxCorners, double qualityLevel, double minDistance, IntPtr mask_nativeObj, int blockSize, int gradientSize);

        // C++:  void cv::goodFeaturesToTrack(Mat image, Mat& corners, int maxCorners, double qualityLevel, double minDistance, Mat mask, Mat& cornersQuality, int blockSize = 3, int gradientSize = 3, bool useHarrisDetector = false, double k = 0.04)
        [DllImport(LIBNAME)]
        private static extern void features_Features_goodFeaturesToTrackWithQuality_10(IntPtr image_nativeObj, IntPtr corners_nativeObj, int maxCorners, double qualityLevel, double minDistance, IntPtr mask_nativeObj, IntPtr cornersQuality_nativeObj, int blockSize, int gradientSize, [MarshalAs(UnmanagedType.U1)] bool useHarrisDetector, double k);
        [DllImport(LIBNAME)]
        private static extern void features_Features_goodFeaturesToTrackWithQuality_11(IntPtr image_nativeObj, IntPtr corners_nativeObj, int maxCorners, double qualityLevel, double minDistance, IntPtr mask_nativeObj, IntPtr cornersQuality_nativeObj, int blockSize, int gradientSize, [MarshalAs(UnmanagedType.U1)] bool useHarrisDetector);
        [DllImport(LIBNAME)]
        private static extern void features_Features_goodFeaturesToTrackWithQuality_12(IntPtr image_nativeObj, IntPtr corners_nativeObj, int maxCorners, double qualityLevel, double minDistance, IntPtr mask_nativeObj, IntPtr cornersQuality_nativeObj, int blockSize, int gradientSize);
        [DllImport(LIBNAME)]
        private static extern void features_Features_goodFeaturesToTrackWithQuality_13(IntPtr image_nativeObj, IntPtr corners_nativeObj, int maxCorners, double qualityLevel, double minDistance, IntPtr mask_nativeObj, IntPtr cornersQuality_nativeObj, int blockSize);
        [DllImport(LIBNAME)]
        private static extern void features_Features_goodFeaturesToTrackWithQuality_14(IntPtr image_nativeObj, IntPtr corners_nativeObj, int maxCorners, double qualityLevel, double minDistance, IntPtr mask_nativeObj, IntPtr cornersQuality_nativeObj);

        // C++:  void cv::drawKeypoints(Mat image, vector_KeyPoint keypoints, Mat& outImage, Scalar color = Scalar::all(-1), DrawMatchesFlags flags = DrawMatchesFlags::DEFAULT)
        [DllImport(LIBNAME)]
        private static extern void features_Features_drawKeypoints_10(IntPtr image_nativeObj, IntPtr keypoints_mat_nativeObj, IntPtr outImage_nativeObj, double color_val0, double color_val1, double color_val2, double color_val3, int flags);
        [DllImport(LIBNAME)]
        private static extern void features_Features_drawKeypoints_11(IntPtr image_nativeObj, IntPtr keypoints_mat_nativeObj, IntPtr outImage_nativeObj, double color_val0, double color_val1, double color_val2, double color_val3);
        [DllImport(LIBNAME)]
        private static extern void features_Features_drawKeypoints_12(IntPtr image_nativeObj, IntPtr keypoints_mat_nativeObj, IntPtr outImage_nativeObj);

        // C++:  void cv::drawMatches(Mat img1, vector_KeyPoint keypoints1, Mat img2, vector_KeyPoint keypoints2, vector_DMatch matches1to2, Mat& outImg, Scalar matchColor = Scalar::all(-1), Scalar singlePointColor = Scalar::all(-1), vector_char matchesMask = std::vector<char>(), DrawMatchesFlags flags = DrawMatchesFlags::DEFAULT)
        [DllImport(LIBNAME)]
        private static extern void features_Features_drawMatches_10(IntPtr img1_nativeObj, IntPtr keypoints1_mat_nativeObj, IntPtr img2_nativeObj, IntPtr keypoints2_mat_nativeObj, IntPtr matches1to2_mat_nativeObj, IntPtr outImg_nativeObj, double matchColor_val0, double matchColor_val1, double matchColor_val2, double matchColor_val3, double singlePointColor_val0, double singlePointColor_val1, double singlePointColor_val2, double singlePointColor_val3, IntPtr matchesMask_mat_nativeObj, int flags);
        [DllImport(LIBNAME)]
        private static extern void features_Features_drawMatches_11(IntPtr img1_nativeObj, IntPtr keypoints1_mat_nativeObj, IntPtr img2_nativeObj, IntPtr keypoints2_mat_nativeObj, IntPtr matches1to2_mat_nativeObj, IntPtr outImg_nativeObj, double matchColor_val0, double matchColor_val1, double matchColor_val2, double matchColor_val3, double singlePointColor_val0, double singlePointColor_val1, double singlePointColor_val2, double singlePointColor_val3, IntPtr matchesMask_mat_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void features_Features_drawMatches_12(IntPtr img1_nativeObj, IntPtr keypoints1_mat_nativeObj, IntPtr img2_nativeObj, IntPtr keypoints2_mat_nativeObj, IntPtr matches1to2_mat_nativeObj, IntPtr outImg_nativeObj, double matchColor_val0, double matchColor_val1, double matchColor_val2, double matchColor_val3, double singlePointColor_val0, double singlePointColor_val1, double singlePointColor_val2, double singlePointColor_val3);
        [DllImport(LIBNAME)]
        private static extern void features_Features_drawMatches_13(IntPtr img1_nativeObj, IntPtr keypoints1_mat_nativeObj, IntPtr img2_nativeObj, IntPtr keypoints2_mat_nativeObj, IntPtr matches1to2_mat_nativeObj, IntPtr outImg_nativeObj, double matchColor_val0, double matchColor_val1, double matchColor_val2, double matchColor_val3);
        [DllImport(LIBNAME)]
        private static extern void features_Features_drawMatches_14(IntPtr img1_nativeObj, IntPtr keypoints1_mat_nativeObj, IntPtr img2_nativeObj, IntPtr keypoints2_mat_nativeObj, IntPtr matches1to2_mat_nativeObj, IntPtr outImg_nativeObj);

        // C++:  void cv::drawMatches(Mat img1, vector_KeyPoint keypoints1, Mat img2, vector_KeyPoint keypoints2, vector_DMatch matches1to2, Mat& outImg, int matchesThickness, Scalar matchColor = Scalar::all(-1), Scalar singlePointColor = Scalar::all(-1), vector_char matchesMask = std::vector<char>(), DrawMatchesFlags flags = DrawMatchesFlags::DEFAULT)
        [DllImport(LIBNAME)]
        private static extern void features_Features_drawMatches_15(IntPtr img1_nativeObj, IntPtr keypoints1_mat_nativeObj, IntPtr img2_nativeObj, IntPtr keypoints2_mat_nativeObj, IntPtr matches1to2_mat_nativeObj, IntPtr outImg_nativeObj, int matchesThickness, double matchColor_val0, double matchColor_val1, double matchColor_val2, double matchColor_val3, double singlePointColor_val0, double singlePointColor_val1, double singlePointColor_val2, double singlePointColor_val3, IntPtr matchesMask_mat_nativeObj, int flags);
        [DllImport(LIBNAME)]
        private static extern void features_Features_drawMatches_16(IntPtr img1_nativeObj, IntPtr keypoints1_mat_nativeObj, IntPtr img2_nativeObj, IntPtr keypoints2_mat_nativeObj, IntPtr matches1to2_mat_nativeObj, IntPtr outImg_nativeObj, int matchesThickness, double matchColor_val0, double matchColor_val1, double matchColor_val2, double matchColor_val3, double singlePointColor_val0, double singlePointColor_val1, double singlePointColor_val2, double singlePointColor_val3, IntPtr matchesMask_mat_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void features_Features_drawMatches_17(IntPtr img1_nativeObj, IntPtr keypoints1_mat_nativeObj, IntPtr img2_nativeObj, IntPtr keypoints2_mat_nativeObj, IntPtr matches1to2_mat_nativeObj, IntPtr outImg_nativeObj, int matchesThickness, double matchColor_val0, double matchColor_val1, double matchColor_val2, double matchColor_val3, double singlePointColor_val0, double singlePointColor_val1, double singlePointColor_val2, double singlePointColor_val3);
        [DllImport(LIBNAME)]
        private static extern void features_Features_drawMatches_18(IntPtr img1_nativeObj, IntPtr keypoints1_mat_nativeObj, IntPtr img2_nativeObj, IntPtr keypoints2_mat_nativeObj, IntPtr matches1to2_mat_nativeObj, IntPtr outImg_nativeObj, int matchesThickness, double matchColor_val0, double matchColor_val1, double matchColor_val2, double matchColor_val3);
        [DllImport(LIBNAME)]
        private static extern void features_Features_drawMatches_19(IntPtr img1_nativeObj, IntPtr keypoints1_mat_nativeObj, IntPtr img2_nativeObj, IntPtr keypoints2_mat_nativeObj, IntPtr matches1to2_mat_nativeObj, IntPtr outImg_nativeObj, int matchesThickness);

        // C++:  void cv::drawMatches(Mat img1, vector_KeyPoint keypoints1, Mat img2, vector_KeyPoint keypoints2, vector_vector_DMatch matches1to2, Mat& outImg, Scalar matchColor = Scalar::all(-1), Scalar singlePointColor = Scalar::all(-1), vector_vector_char matchesMask = std::vector<std::vector<char> >(), DrawMatchesFlags flags = DrawMatchesFlags::DEFAULT)
        [DllImport(LIBNAME)]
        private static extern void features_Features_drawMatchesKnn_10(IntPtr img1_nativeObj, IntPtr keypoints1_mat_nativeObj, IntPtr img2_nativeObj, IntPtr keypoints2_mat_nativeObj, IntPtr matches1to2_mat_nativeObj, IntPtr outImg_nativeObj, double matchColor_val0, double matchColor_val1, double matchColor_val2, double matchColor_val3, double singlePointColor_val0, double singlePointColor_val1, double singlePointColor_val2, double singlePointColor_val3, IntPtr matchesMask_mat_nativeObj, int flags);
        [DllImport(LIBNAME)]
        private static extern void features_Features_drawMatchesKnn_11(IntPtr img1_nativeObj, IntPtr keypoints1_mat_nativeObj, IntPtr img2_nativeObj, IntPtr keypoints2_mat_nativeObj, IntPtr matches1to2_mat_nativeObj, IntPtr outImg_nativeObj, double matchColor_val0, double matchColor_val1, double matchColor_val2, double matchColor_val3, double singlePointColor_val0, double singlePointColor_val1, double singlePointColor_val2, double singlePointColor_val3, IntPtr matchesMask_mat_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void features_Features_drawMatchesKnn_12(IntPtr img1_nativeObj, IntPtr keypoints1_mat_nativeObj, IntPtr img2_nativeObj, IntPtr keypoints2_mat_nativeObj, IntPtr matches1to2_mat_nativeObj, IntPtr outImg_nativeObj, double matchColor_val0, double matchColor_val1, double matchColor_val2, double matchColor_val3, double singlePointColor_val0, double singlePointColor_val1, double singlePointColor_val2, double singlePointColor_val3);
        [DllImport(LIBNAME)]
        private static extern void features_Features_drawMatchesKnn_13(IntPtr img1_nativeObj, IntPtr keypoints1_mat_nativeObj, IntPtr img2_nativeObj, IntPtr keypoints2_mat_nativeObj, IntPtr matches1to2_mat_nativeObj, IntPtr outImg_nativeObj, double matchColor_val0, double matchColor_val1, double matchColor_val2, double matchColor_val3);
        [DllImport(LIBNAME)]
        private static extern void features_Features_drawMatchesKnn_14(IntPtr img1_nativeObj, IntPtr keypoints1_mat_nativeObj, IntPtr img2_nativeObj, IntPtr keypoints2_mat_nativeObj, IntPtr matches1to2_mat_nativeObj, IntPtr outImg_nativeObj);

    }
}
