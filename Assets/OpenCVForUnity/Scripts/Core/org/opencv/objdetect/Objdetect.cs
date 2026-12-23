
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
#if !UNITY_WSA_10_0
using OpenCVForUnity.DnnModule;
#endif
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.ObjdetectModule
{
    // C++: class Objdetect

    public partial class Objdetect
    {

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CALIB_CB_ADAPTIVE_THRESH = 1;

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CALIB_CB_NORMALIZE_IMAGE = 2;

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CALIB_CB_FILTER_QUADS = 4;

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CALIB_CB_FAST_CHECK = 8;

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CALIB_CB_EXHAUSTIVE = 16;

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CALIB_CB_ACCURACY = 32;

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CALIB_CB_LARGER = 64;

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CALIB_CB_MARKER = 128;

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CALIB_CB_PLAIN = 256;

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CALIB_CB_SYMMETRIC_GRID = 1;

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CALIB_CB_ASYMMETRIC_GRID = 2;

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CALIB_CB_CLUSTERING = 4;

        /// <summary>
        /// C++: enum CornerRefineMethod (cv.aruco.CornerRefineMethod)
        /// </summary>
        public const int CORNER_REFINE_NONE = 0;

        /// <summary>
        /// C++: enum CornerRefineMethod (cv.aruco.CornerRefineMethod)
        /// </summary>
        public const int CORNER_REFINE_SUBPIX = 1;

        /// <summary>
        /// C++: enum CornerRefineMethod (cv.aruco.CornerRefineMethod)
        /// </summary>
        public const int CORNER_REFINE_CONTOUR = 2;

        /// <summary>
        /// C++: enum CornerRefineMethod (cv.aruco.CornerRefineMethod)
        /// </summary>
        public const int CORNER_REFINE_APRILTAG = 3;

        /// <summary>
        /// C++: enum PredefinedDictionaryType (cv.aruco.PredefinedDictionaryType)
        /// </summary>
        public const int DICT_4X4_50 = 0;

        /// <summary>
        /// C++: enum PredefinedDictionaryType (cv.aruco.PredefinedDictionaryType)
        /// </summary>
        public const int DICT_4X4_100 = 0 + 1;

        /// <summary>
        /// C++: enum PredefinedDictionaryType (cv.aruco.PredefinedDictionaryType)
        /// </summary>
        public const int DICT_4X4_250 = 0 + 2;

        /// <summary>
        /// C++: enum PredefinedDictionaryType (cv.aruco.PredefinedDictionaryType)
        /// </summary>
        public const int DICT_4X4_1000 = 0 + 3;

        /// <summary>
        /// C++: enum PredefinedDictionaryType (cv.aruco.PredefinedDictionaryType)
        /// </summary>
        public const int DICT_5X5_50 = 0 + 4;

        /// <summary>
        /// C++: enum PredefinedDictionaryType (cv.aruco.PredefinedDictionaryType)
        /// </summary>
        public const int DICT_5X5_100 = 0 + 5;

        /// <summary>
        /// C++: enum PredefinedDictionaryType (cv.aruco.PredefinedDictionaryType)
        /// </summary>
        public const int DICT_5X5_250 = 0 + 6;

        /// <summary>
        /// C++: enum PredefinedDictionaryType (cv.aruco.PredefinedDictionaryType)
        /// </summary>
        public const int DICT_5X5_1000 = 0 + 7;

        /// <summary>
        /// C++: enum PredefinedDictionaryType (cv.aruco.PredefinedDictionaryType)
        /// </summary>
        public const int DICT_6X6_50 = 0 + 8;

        /// <summary>
        /// C++: enum PredefinedDictionaryType (cv.aruco.PredefinedDictionaryType)
        /// </summary>
        public const int DICT_6X6_100 = 0 + 9;

        /// <summary>
        /// C++: enum PredefinedDictionaryType (cv.aruco.PredefinedDictionaryType)
        /// </summary>
        public const int DICT_6X6_250 = 0 + 10;

        /// <summary>
        /// C++: enum PredefinedDictionaryType (cv.aruco.PredefinedDictionaryType)
        /// </summary>
        public const int DICT_6X6_1000 = 0 + 11;

        /// <summary>
        /// C++: enum PredefinedDictionaryType (cv.aruco.PredefinedDictionaryType)
        /// </summary>
        public const int DICT_7X7_50 = 0 + 12;

        /// <summary>
        /// C++: enum PredefinedDictionaryType (cv.aruco.PredefinedDictionaryType)
        /// </summary>
        public const int DICT_7X7_100 = 0 + 13;

        /// <summary>
        /// C++: enum PredefinedDictionaryType (cv.aruco.PredefinedDictionaryType)
        /// </summary>
        public const int DICT_7X7_250 = 0 + 14;

        /// <summary>
        /// C++: enum PredefinedDictionaryType (cv.aruco.PredefinedDictionaryType)
        /// </summary>
        public const int DICT_7X7_1000 = 0 + 15;

        /// <summary>
        /// C++: enum PredefinedDictionaryType (cv.aruco.PredefinedDictionaryType)
        /// </summary>
        public const int DICT_ARUCO_ORIGINAL = 0 + 16;

        /// <summary>
        /// C++: enum PredefinedDictionaryType (cv.aruco.PredefinedDictionaryType)
        /// </summary>
        public const int DICT_APRILTAG_16h5 = 0 + 17;

        /// <summary>
        /// C++: enum PredefinedDictionaryType (cv.aruco.PredefinedDictionaryType)
        /// </summary>
        public const int DICT_APRILTAG_25h9 = 0 + 18;

        /// <summary>
        /// C++: enum PredefinedDictionaryType (cv.aruco.PredefinedDictionaryType)
        /// </summary>
        public const int DICT_APRILTAG_36h10 = 0 + 19;

        /// <summary>
        /// C++: enum PredefinedDictionaryType (cv.aruco.PredefinedDictionaryType)
        /// </summary>
        public const int DICT_APRILTAG_36h11 = 0 + 20;

        /// <summary>
        /// C++: enum PredefinedDictionaryType (cv.aruco.PredefinedDictionaryType)
        /// </summary>
        public const int DICT_ARUCO_MIP_36h12 = 0 + 21;

        /// <summary>
        /// C++: enum ColorChart (cv.mcc.ColorChart)
        /// </summary>
        public const int MCC24 = 0;

        /// <summary>
        /// C++: enum ColorChart (cv.mcc.ColorChart)
        /// </summary>
        public const int SG140 = 0 + 1;

        /// <summary>
        /// C++: enum ColorChart (cv.mcc.ColorChart)
        /// </summary>
        public const int VINYL18 = 0 + 2;

        //
        // C++:  bool cv::findChessboardCorners(Mat image, Size patternSize, vector_Point2f& corners, int flags = CALIB_CB_ADAPTIVE_THRESH + CALIB_CB_NORMALIZE_IMAGE)
        //

        /// <summary>
        ///  Finds the positions of internal corners of the chessboard.
        /// </summary>
        /// <param name="image">
        /// Source chessboard view. It must be an 8-bit grayscale or color image.
        /// </param>
        /// <param name="patternSize">
        /// Number of inner corners per a chessboard row and column
        ///  ( patternSize = cv::Size(points_per_row,points_per_column) = cv::Size(columns,rows) ).
        /// </param>
        /// <param name="corners">
        /// Output array of detected corners.
        /// </param>
        /// <param name="flags">
        /// Various operation flags that can be zero or a combination of the following values:
        ///  -   @ref CALIB_CB_ADAPTIVE_THRESH Use adaptive thresholding to convert the image to black
        ///  and white, rather than a fixed threshold level (computed from the average image brightness).
        ///  -   @ref CALIB_CB_NORMALIZE_IMAGE Normalize the image gamma with equalizeHist before
        ///  applying fixed or adaptive thresholding.
        ///  -   @ref CALIB_CB_FILTER_QUADS Use additional criteria (like contour area, perimeter,
        ///  square-like shape) to filter out false quads extracted at the contour retrieval stage.
        ///  -   @ref CALIB_CB_FAST_CHECK Run a fast check on the image that looks for chessboard corners,
        ///  and shortcut the call if none is found. This can drastically speed up the call in the
        ///  degenerate condition when no chessboard is observed.
        ///  -   @ref CALIB_CB_PLAIN All other flags are ignored. The input image is taken as is.
        ///  No image processing is done to improve to find the checkerboard. This has the effect of speeding up the
        ///  execution of the function but could lead to not recognizing the checkerboard if the image
        ///  is not previously binarized in the appropriate manner.
        /// </param>
        /// <returns>
        ///  True if all of the corners are found and placed in a certain order (row by row,
        ///  left to right in every row). Otherwise, if the function fails to find all the corners or reorder them,
        ///  it returns false.
        /// </returns>
        /// <remarks>
        ///  The function attempts to determine whether the input image is a view of the chessboard pattern and
        ///  locate the internal chessboard corners. For example, a regular chessboard has 8 x 8 squares and
        ///  7 x 7 internal corners, that is, points where the black squares touch each other. The detected
        ///  coordinates are approximate, and to determine their positions more accurately, the function
        ///  calls #cornerSubPix. You also may use the function #cornerSubPix with different parameters if
        ///  returned coordinates are not accurate enough.
        ///  
        ///  Sample usage of detecting and drawing chessboard corners: :
        /// </remarks>
        /// <code language="c++">
        ///      Size patternsize(8,6); //interior number of corners
        ///      Mat gray = ....; //source image
        ///      vector<Point2f> corners; //this will be filled by the detected corners
        ///  
        ///      //CALIB_CB_FAST_CHECK saves a lot of time on images
        ///      //that do not contain any chessboard corners
        ///      bool patternfound = findChessboardCorners(gray, patternsize, corners,
        ///              CALIB_CB_ADAPTIVE_THRESH + CALIB_CB_NORMALIZE_IMAGE
        ///              + CALIB_CB_FAST_CHECK);
        ///  
        ///      if(patternfound)
        ///        cornerSubPix(gray, corners, Size(11, 11), Size(-1, -1),
        ///          TermCriteria(CV_TERMCRIT_EPS + CV_TERMCRIT_ITER, 30, 0.1));
        ///  
        ///      drawChessboardCorners(img, patternsize, Mat(corners), patternfound);
        /// </code>
        /// <remarks>
        ///  @note The function requires white space (like a square-thick border, the wider the better) around
        ///  the board to make the detection more robust in various environments. Otherwise, if there is no
        ///  border and the background is dark, the outer black squares cannot be segmented properly and so the
        ///  square grouping and ordering algorithm fails.
        ///  
        ///  @note The corners are returned row by row and left to right within each row, but whether that order
        ///  pins down a unique physical corner of the board depends on `patternSize`. The detector builds its
        ///  grid from the dark squares only, so it recognises a rotated board only when the rotation maps dark
        ///  squares onto dark squares. For a `patternSize` of w x h interior corners the squares form a
        ///  (w+1) x (h+1) grid, and a rotation by 180 degrees preserves that colouring exactly when w and h have
        ///  the same parity. Three cases follow. If w and h have different parity, as on the common 9x6 board,
        ///  the origin is unique and the ordering is repeatable across views. If w and h have the same parity
        ///  but differ, as on the 8x6 board used in the example above, the order is fixed only up to a rotation
        ///  by 180 degrees. If w equals h, the detector cannot tell rows from columns either, and the order is
        ///  fixed only up to a rotation by 90 degrees. Where the order is ambiguous, which one you get depends
        ///  on how the board happens to lie in the image. That does not affect camera calibration, since each
        ///  view absorbs the rotation into its own pose and the intrinsics come out the same, but it breaks
        ///  anything that assumes a fixed board coordinate frame across views, hand-eye calibration being the
        ///  usual case, where a flipped view silently corrupts the estimated transform. A plain chessboard image
        ///  does not carry the information needed to resolve the rotation, so it has to come from the pattern:
        ///  choose a board whose two dimensions have different parity, or use #findChessboardCornersSB with
        ///  @ref CALIB_CB_MARKER, whose `meta` output identifies the origin, or a ChArUco board, where the
        ///  markers make the orientation unambiguous.
        ///  
        ///  Use the `generate_pattern.py` Python script (@ref tutorial_camera_calibration_pattern)
        ///  to create the desired checkerboard pattern.
        /// </remarks>
        public static bool findChessboardCorners(Mat image, Size patternSize, MatOfPoint2f corners, int flags)
        {
            image?.ThrowIfDisposed();
            corners?.ThrowIfDisposed();
            Mat corners_mat = corners;
            return objdetect_Objdetect_findChessboardCorners_10(image._nativeObj, patternSize.width, patternSize.height, corners_mat._nativeObj, flags);

        }

        /// <summary>
        ///  Finds the positions of internal corners of the chessboard.
        /// </summary>
        /// <param name="image">
        /// Source chessboard view. It must be an 8-bit grayscale or color image.
        /// </param>
        /// <param name="patternSize">
        /// Number of inner corners per a chessboard row and column
        ///  ( patternSize = cv::Size(points_per_row,points_per_column) = cv::Size(columns,rows) ).
        /// </param>
        /// <param name="corners">
        /// Output array of detected corners.
        /// </param>
        /// <param name="flags">
        /// Various operation flags that can be zero or a combination of the following values:
        ///  -   @ref CALIB_CB_ADAPTIVE_THRESH Use adaptive thresholding to convert the image to black
        ///  and white, rather than a fixed threshold level (computed from the average image brightness).
        ///  -   @ref CALIB_CB_NORMALIZE_IMAGE Normalize the image gamma with equalizeHist before
        ///  applying fixed or adaptive thresholding.
        ///  -   @ref CALIB_CB_FILTER_QUADS Use additional criteria (like contour area, perimeter,
        ///  square-like shape) to filter out false quads extracted at the contour retrieval stage.
        ///  -   @ref CALIB_CB_FAST_CHECK Run a fast check on the image that looks for chessboard corners,
        ///  and shortcut the call if none is found. This can drastically speed up the call in the
        ///  degenerate condition when no chessboard is observed.
        ///  -   @ref CALIB_CB_PLAIN All other flags are ignored. The input image is taken as is.
        ///  No image processing is done to improve to find the checkerboard. This has the effect of speeding up the
        ///  execution of the function but could lead to not recognizing the checkerboard if the image
        ///  is not previously binarized in the appropriate manner.
        /// </param>
        /// <returns>
        ///  True if all of the corners are found and placed in a certain order (row by row,
        ///  left to right in every row). Otherwise, if the function fails to find all the corners or reorder them,
        ///  it returns false.
        /// </returns>
        /// <remarks>
        ///  The function attempts to determine whether the input image is a view of the chessboard pattern and
        ///  locate the internal chessboard corners. For example, a regular chessboard has 8 x 8 squares and
        ///  7 x 7 internal corners, that is, points where the black squares touch each other. The detected
        ///  coordinates are approximate, and to determine their positions more accurately, the function
        ///  calls #cornerSubPix. You also may use the function #cornerSubPix with different parameters if
        ///  returned coordinates are not accurate enough.
        ///  
        ///  Sample usage of detecting and drawing chessboard corners: :
        /// </remarks>
        /// <code language="c++">
        ///      Size patternsize(8,6); //interior number of corners
        ///      Mat gray = ....; //source image
        ///      vector<Point2f> corners; //this will be filled by the detected corners
        ///  
        ///      //CALIB_CB_FAST_CHECK saves a lot of time on images
        ///      //that do not contain any chessboard corners
        ///      bool patternfound = findChessboardCorners(gray, patternsize, corners,
        ///              CALIB_CB_ADAPTIVE_THRESH + CALIB_CB_NORMALIZE_IMAGE
        ///              + CALIB_CB_FAST_CHECK);
        ///  
        ///      if(patternfound)
        ///        cornerSubPix(gray, corners, Size(11, 11), Size(-1, -1),
        ///          TermCriteria(CV_TERMCRIT_EPS + CV_TERMCRIT_ITER, 30, 0.1));
        ///  
        ///      drawChessboardCorners(img, patternsize, Mat(corners), patternfound);
        /// </code>
        /// <remarks>
        ///  @note The function requires white space (like a square-thick border, the wider the better) around
        ///  the board to make the detection more robust in various environments. Otherwise, if there is no
        ///  border and the background is dark, the outer black squares cannot be segmented properly and so the
        ///  square grouping and ordering algorithm fails.
        ///  
        ///  @note The corners are returned row by row and left to right within each row, but whether that order
        ///  pins down a unique physical corner of the board depends on `patternSize`. The detector builds its
        ///  grid from the dark squares only, so it recognises a rotated board only when the rotation maps dark
        ///  squares onto dark squares. For a `patternSize` of w x h interior corners the squares form a
        ///  (w+1) x (h+1) grid, and a rotation by 180 degrees preserves that colouring exactly when w and h have
        ///  the same parity. Three cases follow. If w and h have different parity, as on the common 9x6 board,
        ///  the origin is unique and the ordering is repeatable across views. If w and h have the same parity
        ///  but differ, as on the 8x6 board used in the example above, the order is fixed only up to a rotation
        ///  by 180 degrees. If w equals h, the detector cannot tell rows from columns either, and the order is
        ///  fixed only up to a rotation by 90 degrees. Where the order is ambiguous, which one you get depends
        ///  on how the board happens to lie in the image. That does not affect camera calibration, since each
        ///  view absorbs the rotation into its own pose and the intrinsics come out the same, but it breaks
        ///  anything that assumes a fixed board coordinate frame across views, hand-eye calibration being the
        ///  usual case, where a flipped view silently corrupts the estimated transform. A plain chessboard image
        ///  does not carry the information needed to resolve the rotation, so it has to come from the pattern:
        ///  choose a board whose two dimensions have different parity, or use #findChessboardCornersSB with
        ///  @ref CALIB_CB_MARKER, whose `meta` output identifies the origin, or a ChArUco board, where the
        ///  markers make the orientation unambiguous.
        ///  
        ///  Use the `generate_pattern.py` Python script (@ref tutorial_camera_calibration_pattern)
        ///  to create the desired checkerboard pattern.
        /// </remarks>
        public static bool findChessboardCorners(Mat image, Size patternSize, MatOfPoint2f corners)
        {
            image?.ThrowIfDisposed();
            corners?.ThrowIfDisposed();
            Mat corners_mat = corners;
            return objdetect_Objdetect_findChessboardCorners_11(image._nativeObj, patternSize.width, patternSize.height, corners_mat._nativeObj);

        }

        //
        // C++:  bool cv::checkChessboard(Mat img, Size size)
        //

        /// <summary>
        ///  Checks whether the image contains chessboard of the specific size or not.
        /// </summary>
        /// <param name="img">
        /// Source chessboard view.
        /// </param>
        /// <param name="size">
        /// Size of the chessboard.
        /// </param>
        /// <returns>
        ///  Whether a chessboard was found.
        /// </returns>
        public static bool checkChessboard(Mat img, Size size)
        {
            img?.ThrowIfDisposed();

            return objdetect_Objdetect_checkChessboard_10(img._nativeObj, size.width, size.height);

        }

        //
        // C++:  bool cv::findChessboardCornersSB(Mat image, Size patternSize, Mat& corners, int flags, Mat& meta)
        //

        /// <summary>
        ///  Finds the positions of internal corners of the chessboard using a sector based approach.
        /// </summary>
        /// <param name="image">
        /// Source chessboard view. It must be an 8-bit grayscale or color image.
        /// </param>
        /// <param name="patternSize">
        /// Number of inner corners per a chessboard row and column
        ///  ( patternSize = cv::Size(points_per_row,points_per_column) = cv::Size(columns,rows) ).
        /// </param>
        /// <param name="corners">
        /// Output array of detected corners.
        /// </param>
        /// <param name="flags">
        /// Various operation flags that can be zero or a combination of the following values:
        ///  -   @ref CALIB_CB_NORMALIZE_IMAGE Normalize the image gamma with equalizeHist before detection.
        ///  -   @ref CALIB_CB_EXHAUSTIVE Run an exhaustive search to improve detection rate.
        ///  -   @ref CALIB_CB_ACCURACY Up sample input image to improve sub-pixel accuracy due to aliasing effects.
        ///  -   @ref CALIB_CB_LARGER The detected pattern is allowed to be larger than patternSize (see description).
        ///  -   @ref CALIB_CB_MARKER The detected pattern must have a marker (see description).
        ///  This should be used if an accurate camera calibration is required.
        /// </param>
        /// <param name="meta">
        /// Optional output array of detected corners (CV_8UC1 and size = cv::Size(columns,rows)).
        ///  Each entry stands for one corner of the pattern and can have one of the following values:
        ///  -   0 = no meta data attached
        ///  -   1 = left-top corner of a black cell
        ///  -   2 = left-top corner of a white cell
        ///  -   3 = left-top corner of a black cell with a white marker dot
        ///  -   4 = left-top corner of a white cell with a black marker dot (pattern origin in case of markers otherwise first corner)
        /// </param>
        /// <remarks>
        ///  The function is analog to #findChessboardCorners but uses a localized radon
        ///  transformation approximated by box filters being more robust to all sort of
        ///  noise, faster on larger images and is able to directly return the sub-pixel
        ///  position of the internal chessboard corners. The Method is based on the paper
        ///  @cite duda2018 "Accurate Detection and Localization of Checkerboard Corners for
        ///  Calibration" demonstrating that the returned sub-pixel positions are more
        ///  accurate than the one returned by cornerSubPix allowing a precise camera
        ///  calibration for demanding applications.
        ///  
        ///  In the case, the flags @ref CALIB_CB_LARGER or @ref CALIB_CB_MARKER are given,
        ///  the result can be recovered from the optional meta array. Both flags are
        ///  helpful to use calibration patterns exceeding the field of view of the camera.
        ///  These oversized patterns allow more accurate calibrations as corners can be
        ///  utilized, which are as close as possible to the image borders.  For a
        ///  consistent coordinate system across all images, the optional marker (see image
        ///  below) can be used to move the origin of the board to the location where the
        ///  black circle is located.
        ///  
        ///  @note The function requires a white boarder with roughly the same width as one
        ///  of the checkerboard fields around the whole board to improve the detection in
        ///  various environments. In addition, because of the localized radon
        ///  transformation it is beneficial to use round corners for the field corners
        ///  which are located on the outside of the board. The following figure illustrates
        ///  a sample checkerboard optimized for the detection. However, any other checkerboard
        ///  can be used as well.
        ///  
        ///  Use the `generate_pattern.py` Python script (@ref tutorial_camera_calibration_pattern)
        ///  to create the corresponding checkerboard pattern:
        ///  \image html pics/checkerboard_radon.png width=60%
        /// </remarks>
        public static bool findChessboardCornersSBWithMeta(Mat image, Size patternSize, Mat corners, int flags, Mat meta)
        {
            image?.ThrowIfDisposed();
            corners?.ThrowIfDisposed();
            meta?.ThrowIfDisposed();

            return objdetect_Objdetect_findChessboardCornersSBWithMeta_10(image._nativeObj, patternSize.width, patternSize.height, corners._nativeObj, flags, meta._nativeObj);

        }

        //
        // C++:  bool cv::findChessboardCornersSB(Mat image, Size patternSize, Mat& corners, int flags = 0)
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static bool findChessboardCornersSB(Mat image, Size patternSize, Mat corners, int flags)
        {
            image?.ThrowIfDisposed();
            corners?.ThrowIfDisposed();

            return objdetect_Objdetect_findChessboardCornersSB_10(image._nativeObj, patternSize.width, patternSize.height, corners._nativeObj, flags);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static bool findChessboardCornersSB(Mat image, Size patternSize, Mat corners)
        {
            image?.ThrowIfDisposed();
            corners?.ThrowIfDisposed();

            return objdetect_Objdetect_findChessboardCornersSB_11(image._nativeObj, patternSize.width, patternSize.height, corners._nativeObj);

        }

        //
        // C++:  Scalar cv::estimateChessboardSharpness(Mat image, Size patternSize, Mat corners, float rise_distance = 0.8F, bool vertical = false, Mat& sharpness = Mat())
        //

        /// <summary>
        ///  Estimates the sharpness of a detected chessboard.
        /// </summary>
        /// <remarks>
        ///  Image sharpness, as well as brightness, are a critical parameter for accuracte
        ///  camera calibration. For accessing these parameters for filtering out
        ///  problematic calibraiton images, this method calculates edge profiles by traveling from
        ///  black to white chessboard cell centers. Based on this, the number of pixels is
        ///  calculated required to transit from black to white. This width of the
        ///  transition area is a good indication of how sharp the chessboard is imaged
        ///  and should be below ~3.0 pixels.
        /// </remarks>
        /// <param name="image">
        /// Gray image used to find chessboard corners
        /// </param>
        /// <param name="patternSize">
        /// Size of a found chessboard pattern
        /// </param>
        /// <param name="corners">
        /// Corners found by #findChessboardCornersSB
        /// </param>
        /// <param name="rise_distance">
        /// Rise distance 0.8 means 10% ... 90% of the final signal strength
        /// </param>
        /// <param name="vertical">
        /// By default edge responses for horizontal lines are calculated
        /// </param>
        /// <param name="sharpness">
        /// Optional output array with a sharpness value for calculated edge responses (see description)
        /// </param>
        /// <remarks>
        ///  The optional sharpness array is of type CV_32FC1 and has for each calculated
        ///  profile one row with the following five entries:
        ///    0 = x coordinate of the underlying edge in the image
        ///    1 = y coordinate of the underlying edge in the image
        ///    2 = width of the transition area (sharpness)
        ///    3 = signal strength in the black cell (min brightness)
        ///    4 = signal strength in the white cell (max brightness)
        /// </remarks>
        /// <returns>
        ///  Scalar(average sharpness, average min brightness, average max brightness,0)
        /// </returns>
        public static Scalar estimateChessboardSharpness(Mat image, Size patternSize, Mat corners, float rise_distance, bool vertical, Mat sharpness)
        {
            image?.ThrowIfDisposed();
            corners?.ThrowIfDisposed();
            sharpness?.ThrowIfDisposed();

            double[] tmpArray = new double[4];
            objdetect_Objdetect_estimateChessboardSharpness_10(image._nativeObj, patternSize.width, patternSize.height, corners._nativeObj, rise_distance, vertical, sharpness._nativeObj, tmpArray);
            Scalar retVal = new Scalar(tmpArray);

            return retVal;
        }

        /// <summary>
        ///  Estimates the sharpness of a detected chessboard.
        /// </summary>
        /// <remarks>
        ///  Image sharpness, as well as brightness, are a critical parameter for accuracte
        ///  camera calibration. For accessing these parameters for filtering out
        ///  problematic calibraiton images, this method calculates edge profiles by traveling from
        ///  black to white chessboard cell centers. Based on this, the number of pixels is
        ///  calculated required to transit from black to white. This width of the
        ///  transition area is a good indication of how sharp the chessboard is imaged
        ///  and should be below ~3.0 pixels.
        /// </remarks>
        /// <param name="image">
        /// Gray image used to find chessboard corners
        /// </param>
        /// <param name="patternSize">
        /// Size of a found chessboard pattern
        /// </param>
        /// <param name="corners">
        /// Corners found by #findChessboardCornersSB
        /// </param>
        /// <param name="rise_distance">
        /// Rise distance 0.8 means 10% ... 90% of the final signal strength
        /// </param>
        /// <param name="vertical">
        /// By default edge responses for horizontal lines are calculated
        /// </param>
        /// <param name="sharpness">
        /// Optional output array with a sharpness value for calculated edge responses (see description)
        /// </param>
        /// <remarks>
        ///  The optional sharpness array is of type CV_32FC1 and has for each calculated
        ///  profile one row with the following five entries:
        ///    0 = x coordinate of the underlying edge in the image
        ///    1 = y coordinate of the underlying edge in the image
        ///    2 = width of the transition area (sharpness)
        ///    3 = signal strength in the black cell (min brightness)
        ///    4 = signal strength in the white cell (max brightness)
        /// </remarks>
        /// <returns>
        ///  Scalar(average sharpness, average min brightness, average max brightness,0)
        /// </returns>
        public static Scalar estimateChessboardSharpness(Mat image, Size patternSize, Mat corners, float rise_distance, bool vertical)
        {
            image?.ThrowIfDisposed();
            corners?.ThrowIfDisposed();

            double[] tmpArray = new double[4];
            objdetect_Objdetect_estimateChessboardSharpness_11(image._nativeObj, patternSize.width, patternSize.height, corners._nativeObj, rise_distance, vertical, tmpArray);
            Scalar retVal = new Scalar(tmpArray);

            return retVal;
        }

        /// <summary>
        ///  Estimates the sharpness of a detected chessboard.
        /// </summary>
        /// <remarks>
        ///  Image sharpness, as well as brightness, are a critical parameter for accuracte
        ///  camera calibration. For accessing these parameters for filtering out
        ///  problematic calibraiton images, this method calculates edge profiles by traveling from
        ///  black to white chessboard cell centers. Based on this, the number of pixels is
        ///  calculated required to transit from black to white. This width of the
        ///  transition area is a good indication of how sharp the chessboard is imaged
        ///  and should be below ~3.0 pixels.
        /// </remarks>
        /// <param name="image">
        /// Gray image used to find chessboard corners
        /// </param>
        /// <param name="patternSize">
        /// Size of a found chessboard pattern
        /// </param>
        /// <param name="corners">
        /// Corners found by #findChessboardCornersSB
        /// </param>
        /// <param name="rise_distance">
        /// Rise distance 0.8 means 10% ... 90% of the final signal strength
        /// </param>
        /// <param name="vertical">
        /// By default edge responses for horizontal lines are calculated
        /// </param>
        /// <param name="sharpness">
        /// Optional output array with a sharpness value for calculated edge responses (see description)
        /// </param>
        /// <remarks>
        ///  The optional sharpness array is of type CV_32FC1 and has for each calculated
        ///  profile one row with the following five entries:
        ///    0 = x coordinate of the underlying edge in the image
        ///    1 = y coordinate of the underlying edge in the image
        ///    2 = width of the transition area (sharpness)
        ///    3 = signal strength in the black cell (min brightness)
        ///    4 = signal strength in the white cell (max brightness)
        /// </remarks>
        /// <returns>
        ///  Scalar(average sharpness, average min brightness, average max brightness,0)
        /// </returns>
        public static Scalar estimateChessboardSharpness(Mat image, Size patternSize, Mat corners, float rise_distance)
        {
            image?.ThrowIfDisposed();
            corners?.ThrowIfDisposed();

            double[] tmpArray = new double[4];
            objdetect_Objdetect_estimateChessboardSharpness_12(image._nativeObj, patternSize.width, patternSize.height, corners._nativeObj, rise_distance, tmpArray);
            Scalar retVal = new Scalar(tmpArray);

            return retVal;
        }

        /// <summary>
        ///  Estimates the sharpness of a detected chessboard.
        /// </summary>
        /// <remarks>
        ///  Image sharpness, as well as brightness, are a critical parameter for accuracte
        ///  camera calibration. For accessing these parameters for filtering out
        ///  problematic calibraiton images, this method calculates edge profiles by traveling from
        ///  black to white chessboard cell centers. Based on this, the number of pixels is
        ///  calculated required to transit from black to white. This width of the
        ///  transition area is a good indication of how sharp the chessboard is imaged
        ///  and should be below ~3.0 pixels.
        /// </remarks>
        /// <param name="image">
        /// Gray image used to find chessboard corners
        /// </param>
        /// <param name="patternSize">
        /// Size of a found chessboard pattern
        /// </param>
        /// <param name="corners">
        /// Corners found by #findChessboardCornersSB
        /// </param>
        /// <param name="rise_distance">
        /// Rise distance 0.8 means 10% ... 90% of the final signal strength
        /// </param>
        /// <param name="vertical">
        /// By default edge responses for horizontal lines are calculated
        /// </param>
        /// <param name="sharpness">
        /// Optional output array with a sharpness value for calculated edge responses (see description)
        /// </param>
        /// <remarks>
        ///  The optional sharpness array is of type CV_32FC1 and has for each calculated
        ///  profile one row with the following five entries:
        ///    0 = x coordinate of the underlying edge in the image
        ///    1 = y coordinate of the underlying edge in the image
        ///    2 = width of the transition area (sharpness)
        ///    3 = signal strength in the black cell (min brightness)
        ///    4 = signal strength in the white cell (max brightness)
        /// </remarks>
        /// <returns>
        ///  Scalar(average sharpness, average min brightness, average max brightness,0)
        /// </returns>
        public static Scalar estimateChessboardSharpness(Mat image, Size patternSize, Mat corners)
        {
            image?.ThrowIfDisposed();
            corners?.ThrowIfDisposed();

            double[] tmpArray = new double[4];
            objdetect_Objdetect_estimateChessboardSharpness_13(image._nativeObj, patternSize.width, patternSize.height, corners._nativeObj, tmpArray);
            Scalar retVal = new Scalar(tmpArray);

            return retVal;
        }

        //
        // C++:  bool cv::find4QuadCornerSubpix(Mat img, Mat& corners, Size region_size)
        //

        public static bool find4QuadCornerSubpix(Mat img, Mat corners, Size region_size)
        {
            img?.ThrowIfDisposed();
            corners?.ThrowIfDisposed();

            return objdetect_Objdetect_find4QuadCornerSubpix_10(img._nativeObj, corners._nativeObj, region_size.width, region_size.height);

        }

        //
        // C++:  void cv::drawChessboardCorners(Mat& image, Size patternSize, vector_Point2f corners, bool patternWasFound)
        //

        /// <summary>
        ///  Renders the detected chessboard corners.
        /// </summary>
        /// <param name="image">
        /// Destination image. It must be an 8-bit color image.
        /// </param>
        /// <param name="patternSize">
        /// Number of inner corners per a chessboard row and column
        ///  (patternSize = cv::Size(points_per_row,points_per_column)).
        /// </param>
        /// <param name="corners">
        /// Array of detected corners, the output of #findChessboardCorners.
        /// </param>
        /// <param name="patternWasFound">
        /// Parameter indicating whether the complete board was found or not. The
        ///  return value of #findChessboardCorners should be passed here.
        /// </param>
        /// <remarks>
        ///  The function draws individual chessboard corners detected either as red circles if the board was not
        ///  found, or as colored corners connected with lines if the board was found.
        /// </remarks>
        public static void drawChessboardCorners(Mat image, Size patternSize, MatOfPoint2f corners, bool patternWasFound)
        {
            image?.ThrowIfDisposed();
            corners?.ThrowIfDisposed();
            Mat corners_mat = corners;
            objdetect_Objdetect_drawChessboardCorners_10(image._nativeObj, patternSize.width, patternSize.height, corners_mat._nativeObj, patternWasFound);

        }

        //
        // C++:  bool cv::findCirclesGrid(Mat image, Size patternSize, Mat& centers, int flags, Ptr_FeatureDetector blobDetector, CirclesGridFinderParameters parameters)
        //

        // Unknown type 'Ptr_FeatureDetector' (I), skipping the function

        //
        // C++:  bool cv::findCirclesGrid(Mat image, Size patternSize, Mat& centers, int flags = CALIB_CB_SYMMETRIC_GRID, Ptr_FeatureDetector blobDetector = cv::SimpleBlobDetector::create())
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static bool findCirclesGrid(Mat image, Size patternSize, Mat centers, int flags)
        {
            image?.ThrowIfDisposed();
            centers?.ThrowIfDisposed();

            return objdetect_Objdetect_findCirclesGrid_10(image._nativeObj, patternSize.width, patternSize.height, centers._nativeObj, flags);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static bool findCirclesGrid(Mat image, Size patternSize, Mat centers)
        {
            image?.ThrowIfDisposed();
            centers?.ThrowIfDisposed();

            return objdetect_Objdetect_findCirclesGrid_12(image._nativeObj, patternSize.width, patternSize.height, centers._nativeObj);

        }

        //
        // C++:  void cv::aruco::drawDetectedMarkers(Mat& image, vector_Mat corners, Mat ids = Mat(), Scalar borderColor = Scalar(0, 255, 0))
        //

        /// <summary>
        ///  Draw detected markers in image
        /// </summary>
        /// <param name="image">
        /// input/output image. It must have 1 or 3 channels. The number of channels is not altered.
        /// </param>
        /// <param name="corners">
        /// positions of marker corners on input image.
        ///     (e.g std::vector&lt;std::vector&lt;cv::Point2f&gt; &gt; ). For N detected markers, the dimensions of
        ///     this array should be Nx4. The order of the corners should be clockwise.
        /// </param>
        /// <param name="ids">
        /// vector of identifiers for markers in markersCorners .
        ///     Optional, if not provided, ids are not painted.
        /// </param>
        /// <param name="borderColor">
        /// color of marker borders. Rest of colors (text color and first corner color)
        ///     are calculated based on this one to improve visualization.
        /// </param>
        /// <remarks>
        ///     Given an array of detected marker corners and its corresponding ids, this functions draws
        ///     the markers in the image. The marker borders are painted and the markers identifiers if provided.
        ///     Useful for debugging purposes.
        /// </remarks>
        public static void drawDetectedMarkers(Mat image, List<Mat> corners, Mat ids, Scalar borderColor)
        {
            image?.ThrowIfDisposed();
            ids?.ThrowIfDisposed();
            using Mat corners_mat = Converters.vector_Mat_to_Mat(corners);
            objdetect_Objdetect_drawDetectedMarkers_10(image._nativeObj, corners_mat._nativeObj, ids._nativeObj, borderColor.val[0], borderColor.val[1], borderColor.val[2], borderColor.val[3]);

        }

        /// <summary>
        ///  Draw detected markers in image
        /// </summary>
        /// <param name="image">
        /// input/output image. It must have 1 or 3 channels. The number of channels is not altered.
        /// </param>
        /// <param name="corners">
        /// positions of marker corners on input image.
        ///     (e.g std::vector&lt;std::vector&lt;cv::Point2f&gt; &gt; ). For N detected markers, the dimensions of
        ///     this array should be Nx4. The order of the corners should be clockwise.
        /// </param>
        /// <param name="ids">
        /// vector of identifiers for markers in markersCorners .
        ///     Optional, if not provided, ids are not painted.
        /// </param>
        /// <param name="borderColor">
        /// color of marker borders. Rest of colors (text color and first corner color)
        ///     are calculated based on this one to improve visualization.
        /// </param>
        /// <remarks>
        ///     Given an array of detected marker corners and its corresponding ids, this functions draws
        ///     the markers in the image. The marker borders are painted and the markers identifiers if provided.
        ///     Useful for debugging purposes.
        /// </remarks>
        public static void drawDetectedMarkers(Mat image, List<Mat> corners, Mat ids)
        {
            image?.ThrowIfDisposed();
            ids?.ThrowIfDisposed();
            using Mat corners_mat = Converters.vector_Mat_to_Mat(corners);
            objdetect_Objdetect_drawDetectedMarkers_11(image._nativeObj, corners_mat._nativeObj, ids._nativeObj);

        }

        /// <summary>
        ///  Draw detected markers in image
        /// </summary>
        /// <param name="image">
        /// input/output image. It must have 1 or 3 channels. The number of channels is not altered.
        /// </param>
        /// <param name="corners">
        /// positions of marker corners on input image.
        ///     (e.g std::vector&lt;std::vector&lt;cv::Point2f&gt; &gt; ). For N detected markers, the dimensions of
        ///     this array should be Nx4. The order of the corners should be clockwise.
        /// </param>
        /// <param name="ids">
        /// vector of identifiers for markers in markersCorners .
        ///     Optional, if not provided, ids are not painted.
        /// </param>
        /// <param name="borderColor">
        /// color of marker borders. Rest of colors (text color and first corner color)
        ///     are calculated based on this one to improve visualization.
        /// </param>
        /// <remarks>
        ///     Given an array of detected marker corners and its corresponding ids, this functions draws
        ///     the markers in the image. The marker borders are painted and the markers identifiers if provided.
        ///     Useful for debugging purposes.
        /// </remarks>
        public static void drawDetectedMarkers(Mat image, List<Mat> corners)
        {
            image?.ThrowIfDisposed();
            using Mat corners_mat = Converters.vector_Mat_to_Mat(corners);
            objdetect_Objdetect_drawDetectedMarkers_12(image._nativeObj, corners_mat._nativeObj);

        }

        //
        // C++:  void cv::aruco::generateImageMarker(Dictionary dictionary, int id, int sidePixels, Mat& img, int borderBits = 1)
        //

        /// <summary>
        ///  Generate a canonical marker image
        /// </summary>
        /// <param name="dictionary">
        /// dictionary of markers indicating the type of markers
        /// </param>
        /// <param name="id">
        /// identifier of the marker that will be returned. It has to be a valid id in the specified dictionary.
        /// </param>
        /// <param name="sidePixels">
        /// size of the image in pixels
        /// </param>
        /// <param name="img">
        /// output image with the marker
        /// </param>
        /// <param name="borderBits">
        /// width of the marker border.
        /// </param>
        /// <remarks>
        ///     This function returns a marker image in its canonical form (i.e. ready to be printed)
        /// </remarks>
        public static void generateImageMarker(Dictionary dictionary, int id, int sidePixels, Mat img, int borderBits)
        {
            dictionary?.ThrowIfDisposed();
            img?.ThrowIfDisposed();

            objdetect_Objdetect_generateImageMarker_10(dictionary.getNativeObjAddr(), id, sidePixels, img._nativeObj, borderBits);

        }

        /// <summary>
        ///  Generate a canonical marker image
        /// </summary>
        /// <param name="dictionary">
        /// dictionary of markers indicating the type of markers
        /// </param>
        /// <param name="id">
        /// identifier of the marker that will be returned. It has to be a valid id in the specified dictionary.
        /// </param>
        /// <param name="sidePixels">
        /// size of the image in pixels
        /// </param>
        /// <param name="img">
        /// output image with the marker
        /// </param>
        /// <param name="borderBits">
        /// width of the marker border.
        /// </param>
        /// <remarks>
        ///     This function returns a marker image in its canonical form (i.e. ready to be printed)
        /// </remarks>
        public static void generateImageMarker(Dictionary dictionary, int id, int sidePixels, Mat img)
        {
            dictionary?.ThrowIfDisposed();
            img?.ThrowIfDisposed();

            objdetect_Objdetect_generateImageMarker_11(dictionary.getNativeObjAddr(), id, sidePixels, img._nativeObj);

        }

        //
        // C++:  Dictionary cv::aruco::getPredefinedDictionary(int dict)
        //

        /// <summary>
        ///  Returns one of the predefined dictionaries referenced by DICT_*.
        /// </summary>
        public static Dictionary getPredefinedDictionary(int dict)
        {

            return new Dictionary(DisposableObject.ThrowIfNullIntPtr(objdetect_Objdetect_getPredefinedDictionary_10(dict)));

        }

        //
        // C++:  Dictionary cv::aruco::extendDictionary(int nMarkers, int markerSize, Dictionary baseDictionary = Dictionary(), int randomSeed = 0)
        //

        /// <summary>
        ///  Extend base dictionary by new nMarkers
        /// </summary>
        /// <param name="nMarkers">
        /// number of markers in the dictionary
        /// </param>
        /// <param name="markerSize">
        /// number of bits per dimension of each markers
        /// </param>
        /// <param name="baseDictionary">
        /// Include the markers in this dictionary at the beginning (optional)
        /// </param>
        /// <param name="randomSeed">
        /// a user supplied seed for theRNG()
        /// </param>
        /// <remarks>
        ///      This function creates a new dictionary composed by nMarkers markers and each markers composed
        ///      by markerSize x markerSize bits. If baseDictionary is provided, its markers are directly
        ///      included and the rest are generated based on them. If the size of baseDictionary is higher
        ///      than nMarkers, only the first nMarkers in baseDictionary are taken and no new marker is added.
        /// </remarks>
        public static Dictionary extendDictionary(int nMarkers, int markerSize, Dictionary baseDictionary, int randomSeed)
        {
            baseDictionary?.ThrowIfDisposed();

            return new Dictionary(DisposableObject.ThrowIfNullIntPtr(objdetect_Objdetect_extendDictionary_10(nMarkers, markerSize, baseDictionary.getNativeObjAddr(), randomSeed)));

        }

        /// <summary>
        ///  Extend base dictionary by new nMarkers
        /// </summary>
        /// <param name="nMarkers">
        /// number of markers in the dictionary
        /// </param>
        /// <param name="markerSize">
        /// number of bits per dimension of each markers
        /// </param>
        /// <param name="baseDictionary">
        /// Include the markers in this dictionary at the beginning (optional)
        /// </param>
        /// <param name="randomSeed">
        /// a user supplied seed for theRNG()
        /// </param>
        /// <remarks>
        ///      This function creates a new dictionary composed by nMarkers markers and each markers composed
        ///      by markerSize x markerSize bits. If baseDictionary is provided, its markers are directly
        ///      included and the rest are generated based on them. If the size of baseDictionary is higher
        ///      than nMarkers, only the first nMarkers in baseDictionary are taken and no new marker is added.
        /// </remarks>
        public static Dictionary extendDictionary(int nMarkers, int markerSize, Dictionary baseDictionary)
        {
            baseDictionary?.ThrowIfDisposed();

            return new Dictionary(DisposableObject.ThrowIfNullIntPtr(objdetect_Objdetect_extendDictionary_11(nMarkers, markerSize, baseDictionary.getNativeObjAddr())));

        }

        /// <summary>
        ///  Extend base dictionary by new nMarkers
        /// </summary>
        /// <param name="nMarkers">
        /// number of markers in the dictionary
        /// </param>
        /// <param name="markerSize">
        /// number of bits per dimension of each markers
        /// </param>
        /// <param name="baseDictionary">
        /// Include the markers in this dictionary at the beginning (optional)
        /// </param>
        /// <param name="randomSeed">
        /// a user supplied seed for theRNG()
        /// </param>
        /// <remarks>
        ///      This function creates a new dictionary composed by nMarkers markers and each markers composed
        ///      by markerSize x markerSize bits. If baseDictionary is provided, its markers are directly
        ///      included and the rest are generated based on them. If the size of baseDictionary is higher
        ///      than nMarkers, only the first nMarkers in baseDictionary are taken and no new marker is added.
        /// </remarks>
        public static Dictionary extendDictionary(int nMarkers, int markerSize)
        {

            return new Dictionary(DisposableObject.ThrowIfNullIntPtr(objdetect_Objdetect_extendDictionary_12(nMarkers, markerSize)));

        }

        //
        // C++:  void cv::aruco::drawDetectedCornersCharuco(Mat& image, Mat charucoCorners, Mat charucoIds = Mat(), Scalar cornerColor = Scalar(255, 0, 0))
        //

        /// <summary>
        ///  Draws a set of Charuco corners
        /// </summary>
        /// <param name="image">
        /// input/output image. It must have 1 or 3 channels. The number of channels is not
        ///     altered.
        /// </param>
        /// <param name="charucoCorners">
        /// vector of detected charuco corners
        /// </param>
        /// <param name="charucoIds">
        /// list of identifiers for each corner in charucoCorners
        /// </param>
        /// <param name="cornerColor">
        /// color of the square surrounding each corner
        /// </param>
        /// <remarks>
        ///     This function draws a set of detected Charuco corners. If identifiers vector is provided, it also
        ///     draws the id of each corner.
        /// </remarks>
        public static void drawDetectedCornersCharuco(Mat image, Mat charucoCorners, Mat charucoIds, Scalar cornerColor)
        {
            image?.ThrowIfDisposed();
            charucoCorners?.ThrowIfDisposed();
            charucoIds?.ThrowIfDisposed();

            objdetect_Objdetect_drawDetectedCornersCharuco_10(image._nativeObj, charucoCorners._nativeObj, charucoIds._nativeObj, cornerColor.val[0], cornerColor.val[1], cornerColor.val[2], cornerColor.val[3]);

        }

        /// <summary>
        ///  Draws a set of Charuco corners
        /// </summary>
        /// <param name="image">
        /// input/output image. It must have 1 or 3 channels. The number of channels is not
        ///     altered.
        /// </param>
        /// <param name="charucoCorners">
        /// vector of detected charuco corners
        /// </param>
        /// <param name="charucoIds">
        /// list of identifiers for each corner in charucoCorners
        /// </param>
        /// <param name="cornerColor">
        /// color of the square surrounding each corner
        /// </param>
        /// <remarks>
        ///     This function draws a set of detected Charuco corners. If identifiers vector is provided, it also
        ///     draws the id of each corner.
        /// </remarks>
        public static void drawDetectedCornersCharuco(Mat image, Mat charucoCorners, Mat charucoIds)
        {
            image?.ThrowIfDisposed();
            charucoCorners?.ThrowIfDisposed();
            charucoIds?.ThrowIfDisposed();

            objdetect_Objdetect_drawDetectedCornersCharuco_11(image._nativeObj, charucoCorners._nativeObj, charucoIds._nativeObj);

        }

        /// <summary>
        ///  Draws a set of Charuco corners
        /// </summary>
        /// <param name="image">
        /// input/output image. It must have 1 or 3 channels. The number of channels is not
        ///     altered.
        /// </param>
        /// <param name="charucoCorners">
        /// vector of detected charuco corners
        /// </param>
        /// <param name="charucoIds">
        /// list of identifiers for each corner in charucoCorners
        /// </param>
        /// <param name="cornerColor">
        /// color of the square surrounding each corner
        /// </param>
        /// <remarks>
        ///     This function draws a set of detected Charuco corners. If identifiers vector is provided, it also
        ///     draws the id of each corner.
        /// </remarks>
        public static void drawDetectedCornersCharuco(Mat image, Mat charucoCorners)
        {
            image?.ThrowIfDisposed();
            charucoCorners?.ThrowIfDisposed();

            objdetect_Objdetect_drawDetectedCornersCharuco_12(image._nativeObj, charucoCorners._nativeObj);

        }

        //
        // C++:  void cv::aruco::drawDetectedDiamonds(Mat& image, vector_Mat diamondCorners, Mat diamondIds = Mat(), Scalar borderColor = Scalar(0, 0, 255))
        //

        /// <summary>
        ///  Draw a set of detected ChArUco Diamond markers
        /// </summary>
        /// <param name="image">
        /// input/output image. It must have 1 or 3 channels. The number of channels is not
        ///     altered.
        /// </param>
        /// <param name="diamondCorners">
        /// positions of diamond corners in the same format returned by
        ///     detectCharucoDiamond(). (e.g std::vector&lt;std::vector&lt;cv::Point2f&gt; &gt; ). For N detected markers,
        ///     the dimensions of this array should be Nx4. The order of the corners should be clockwise.
        /// </param>
        /// <param name="diamondIds">
        /// vector of identifiers for diamonds in diamondCorners, in the same format
        ///     returned by detectCharucoDiamond() (e.g. std::vector<Vec4i>).
        ///     Optional, if not provided, ids are not painted.
        /// </param>
        /// <param name="borderColor">
        /// color of marker borders. Rest of colors (text color and first corner color)
        ///     are calculated based on this one.
        /// </param>
        /// <remarks>
        ///     Given an array of detected diamonds, this functions draws them in the image. The marker borders
        ///     are painted and the markers identifiers if provided.
        ///     Useful for debugging purposes.
        /// </remarks>
        public static void drawDetectedDiamonds(Mat image, List<Mat> diamondCorners, Mat diamondIds, Scalar borderColor)
        {
            image?.ThrowIfDisposed();
            diamondIds?.ThrowIfDisposed();
            using Mat diamondCorners_mat = Converters.vector_Mat_to_Mat(diamondCorners);
            objdetect_Objdetect_drawDetectedDiamonds_10(image._nativeObj, diamondCorners_mat._nativeObj, diamondIds._nativeObj, borderColor.val[0], borderColor.val[1], borderColor.val[2], borderColor.val[3]);

        }

        /// <summary>
        ///  Draw a set of detected ChArUco Diamond markers
        /// </summary>
        /// <param name="image">
        /// input/output image. It must have 1 or 3 channels. The number of channels is not
        ///     altered.
        /// </param>
        /// <param name="diamondCorners">
        /// positions of diamond corners in the same format returned by
        ///     detectCharucoDiamond(). (e.g std::vector&lt;std::vector&lt;cv::Point2f&gt; &gt; ). For N detected markers,
        ///     the dimensions of this array should be Nx4. The order of the corners should be clockwise.
        /// </param>
        /// <param name="diamondIds">
        /// vector of identifiers for diamonds in diamondCorners, in the same format
        ///     returned by detectCharucoDiamond() (e.g. std::vector<Vec4i>).
        ///     Optional, if not provided, ids are not painted.
        /// </param>
        /// <param name="borderColor">
        /// color of marker borders. Rest of colors (text color and first corner color)
        ///     are calculated based on this one.
        /// </param>
        /// <remarks>
        ///     Given an array of detected diamonds, this functions draws them in the image. The marker borders
        ///     are painted and the markers identifiers if provided.
        ///     Useful for debugging purposes.
        /// </remarks>
        public static void drawDetectedDiamonds(Mat image, List<Mat> diamondCorners, Mat diamondIds)
        {
            image?.ThrowIfDisposed();
            diamondIds?.ThrowIfDisposed();
            using Mat diamondCorners_mat = Converters.vector_Mat_to_Mat(diamondCorners);
            objdetect_Objdetect_drawDetectedDiamonds_11(image._nativeObj, diamondCorners_mat._nativeObj, diamondIds._nativeObj);

        }

        /// <summary>
        ///  Draw a set of detected ChArUco Diamond markers
        /// </summary>
        /// <param name="image">
        /// input/output image. It must have 1 or 3 channels. The number of channels is not
        ///     altered.
        /// </param>
        /// <param name="diamondCorners">
        /// positions of diamond corners in the same format returned by
        ///     detectCharucoDiamond(). (e.g std::vector&lt;std::vector&lt;cv::Point2f&gt; &gt; ). For N detected markers,
        ///     the dimensions of this array should be Nx4. The order of the corners should be clockwise.
        /// </param>
        /// <param name="diamondIds">
        /// vector of identifiers for diamonds in diamondCorners, in the same format
        ///     returned by detectCharucoDiamond() (e.g. std::vector<Vec4i>).
        ///     Optional, if not provided, ids are not painted.
        /// </param>
        /// <param name="borderColor">
        /// color of marker borders. Rest of colors (text color and first corner color)
        ///     are calculated based on this one.
        /// </param>
        /// <remarks>
        ///     Given an array of detected diamonds, this functions draws them in the image. The marker borders
        ///     are painted and the markers identifiers if provided.
        ///     Useful for debugging purposes.
        /// </remarks>
        public static void drawDetectedDiamonds(Mat image, List<Mat> diamondCorners)
        {
            image?.ThrowIfDisposed();
            using Mat diamondCorners_mat = Converters.vector_Mat_to_Mat(diamondCorners);
            objdetect_Objdetect_drawDetectedDiamonds_12(image._nativeObj, diamondCorners_mat._nativeObj);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:  bool cv::findChessboardCorners(Mat image, Size patternSize, vector_Point2f& corners, int flags = CALIB_CB_ADAPTIVE_THRESH + CALIB_CB_NORMALIZE_IMAGE)
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool objdetect_Objdetect_findChessboardCorners_10(IntPtr image_nativeObj, double patternSize_width, double patternSize_height, IntPtr corners_mat_nativeObj, int flags);
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool objdetect_Objdetect_findChessboardCorners_11(IntPtr image_nativeObj, double patternSize_width, double patternSize_height, IntPtr corners_mat_nativeObj);

        // C++:  bool cv::checkChessboard(Mat img, Size size)
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool objdetect_Objdetect_checkChessboard_10(IntPtr img_nativeObj, double size_width, double size_height);

        // C++:  bool cv::findChessboardCornersSB(Mat image, Size patternSize, Mat& corners, int flags, Mat& meta)
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool objdetect_Objdetect_findChessboardCornersSBWithMeta_10(IntPtr image_nativeObj, double patternSize_width, double patternSize_height, IntPtr corners_nativeObj, int flags, IntPtr meta_nativeObj);

        // C++:  bool cv::findChessboardCornersSB(Mat image, Size patternSize, Mat& corners, int flags = 0)
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool objdetect_Objdetect_findChessboardCornersSB_10(IntPtr image_nativeObj, double patternSize_width, double patternSize_height, IntPtr corners_nativeObj, int flags);
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool objdetect_Objdetect_findChessboardCornersSB_11(IntPtr image_nativeObj, double patternSize_width, double patternSize_height, IntPtr corners_nativeObj);

        // C++:  Scalar cv::estimateChessboardSharpness(Mat image, Size patternSize, Mat corners, float rise_distance = 0.8F, bool vertical = false, Mat& sharpness = Mat())
        [DllImport(LIBNAME)]
        private static extern void objdetect_Objdetect_estimateChessboardSharpness_10(IntPtr image_nativeObj, double patternSize_width, double patternSize_height, IntPtr corners_nativeObj, float rise_distance, [MarshalAs(UnmanagedType.U1)] bool vertical, IntPtr sharpness_nativeObj, double[] retVal);
        [DllImport(LIBNAME)]
        private static extern void objdetect_Objdetect_estimateChessboardSharpness_11(IntPtr image_nativeObj, double patternSize_width, double patternSize_height, IntPtr corners_nativeObj, float rise_distance, [MarshalAs(UnmanagedType.U1)] bool vertical, double[] retVal);
        [DllImport(LIBNAME)]
        private static extern void objdetect_Objdetect_estimateChessboardSharpness_12(IntPtr image_nativeObj, double patternSize_width, double patternSize_height, IntPtr corners_nativeObj, float rise_distance, double[] retVal);
        [DllImport(LIBNAME)]
        private static extern void objdetect_Objdetect_estimateChessboardSharpness_13(IntPtr image_nativeObj, double patternSize_width, double patternSize_height, IntPtr corners_nativeObj, double[] retVal);

        // C++:  bool cv::find4QuadCornerSubpix(Mat img, Mat& corners, Size region_size)
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool objdetect_Objdetect_find4QuadCornerSubpix_10(IntPtr img_nativeObj, IntPtr corners_nativeObj, double region_size_width, double region_size_height);

        // C++:  void cv::drawChessboardCorners(Mat& image, Size patternSize, vector_Point2f corners, bool patternWasFound)
        [DllImport(LIBNAME)]
        private static extern void objdetect_Objdetect_drawChessboardCorners_10(IntPtr image_nativeObj, double patternSize_width, double patternSize_height, IntPtr corners_mat_nativeObj, [MarshalAs(UnmanagedType.U1)] bool patternWasFound);

        // C++:  bool cv::findCirclesGrid(Mat image, Size patternSize, Mat& centers, int flags = CALIB_CB_SYMMETRIC_GRID, Ptr_FeatureDetector blobDetector = cv::SimpleBlobDetector::create())
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool objdetect_Objdetect_findCirclesGrid_10(IntPtr image_nativeObj, double patternSize_width, double patternSize_height, IntPtr centers_nativeObj, int flags);
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool objdetect_Objdetect_findCirclesGrid_12(IntPtr image_nativeObj, double patternSize_width, double patternSize_height, IntPtr centers_nativeObj);

        // C++:  void cv::aruco::drawDetectedMarkers(Mat& image, vector_Mat corners, Mat ids = Mat(), Scalar borderColor = Scalar(0, 255, 0))
        [DllImport(LIBNAME)]
        private static extern void objdetect_Objdetect_drawDetectedMarkers_10(IntPtr image_nativeObj, IntPtr corners_mat_nativeObj, IntPtr ids_nativeObj, double borderColor_val0, double borderColor_val1, double borderColor_val2, double borderColor_val3);
        [DllImport(LIBNAME)]
        private static extern void objdetect_Objdetect_drawDetectedMarkers_11(IntPtr image_nativeObj, IntPtr corners_mat_nativeObj, IntPtr ids_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void objdetect_Objdetect_drawDetectedMarkers_12(IntPtr image_nativeObj, IntPtr corners_mat_nativeObj);

        // C++:  void cv::aruco::generateImageMarker(Dictionary dictionary, int id, int sidePixels, Mat& img, int borderBits = 1)
        [DllImport(LIBNAME)]
        private static extern void objdetect_Objdetect_generateImageMarker_10(IntPtr dictionary_nativeObj, int id, int sidePixels, IntPtr img_nativeObj, int borderBits);
        [DllImport(LIBNAME)]
        private static extern void objdetect_Objdetect_generateImageMarker_11(IntPtr dictionary_nativeObj, int id, int sidePixels, IntPtr img_nativeObj);

        // C++:  Dictionary cv::aruco::getPredefinedDictionary(int dict)
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_Objdetect_getPredefinedDictionary_10(int dict);

        // C++:  Dictionary cv::aruco::extendDictionary(int nMarkers, int markerSize, Dictionary baseDictionary = Dictionary(), int randomSeed = 0)
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_Objdetect_extendDictionary_10(int nMarkers, int markerSize, IntPtr baseDictionary_nativeObj, int randomSeed);
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_Objdetect_extendDictionary_11(int nMarkers, int markerSize, IntPtr baseDictionary_nativeObj);
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_Objdetect_extendDictionary_12(int nMarkers, int markerSize);

        // C++:  void cv::aruco::drawDetectedCornersCharuco(Mat& image, Mat charucoCorners, Mat charucoIds = Mat(), Scalar cornerColor = Scalar(255, 0, 0))
        [DllImport(LIBNAME)]
        private static extern void objdetect_Objdetect_drawDetectedCornersCharuco_10(IntPtr image_nativeObj, IntPtr charucoCorners_nativeObj, IntPtr charucoIds_nativeObj, double cornerColor_val0, double cornerColor_val1, double cornerColor_val2, double cornerColor_val3);
        [DllImport(LIBNAME)]
        private static extern void objdetect_Objdetect_drawDetectedCornersCharuco_11(IntPtr image_nativeObj, IntPtr charucoCorners_nativeObj, IntPtr charucoIds_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void objdetect_Objdetect_drawDetectedCornersCharuco_12(IntPtr image_nativeObj, IntPtr charucoCorners_nativeObj);

        // C++:  void cv::aruco::drawDetectedDiamonds(Mat& image, vector_Mat diamondCorners, Mat diamondIds = Mat(), Scalar borderColor = Scalar(0, 0, 255))
        [DllImport(LIBNAME)]
        private static extern void objdetect_Objdetect_drawDetectedDiamonds_10(IntPtr image_nativeObj, IntPtr diamondCorners_mat_nativeObj, IntPtr diamondIds_nativeObj, double borderColor_val0, double borderColor_val1, double borderColor_val2, double borderColor_val3);
        [DllImport(LIBNAME)]
        private static extern void objdetect_Objdetect_drawDetectedDiamonds_11(IntPtr image_nativeObj, IntPtr diamondCorners_mat_nativeObj, IntPtr diamondIds_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void objdetect_Objdetect_drawDetectedDiamonds_12(IntPtr image_nativeObj, IntPtr diamondCorners_mat_nativeObj);

    }
}
