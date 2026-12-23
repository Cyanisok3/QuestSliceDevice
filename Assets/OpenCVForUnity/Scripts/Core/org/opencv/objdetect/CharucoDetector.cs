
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

    // C++: class CharucoDetector

    public class CharucoDetector : Algorithm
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
                        objdetect_CharucoDetector_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal CharucoDetector(IntPtr addr) : base(addr)
        {

        }

        // internal usage only
        public static new CharucoDetector __fromPtr__(IntPtr addr)
        {
            return new CharucoDetector(addr);
        }

        //
        // C++:   cv::aruco::CharucoDetector::CharucoDetector(CharucoBoard board, CharucoParameters charucoParams = CharucoParameters(), DetectorParameters detectorParams = DetectorParameters(), RefineParameters refineParams = RefineParameters())
        //

        /// <summary>
        ///  Basic CharucoDetector constructor
        /// </summary>
        /// <param name="board">
        /// ChAruco board
        /// </param>
        /// <param name="charucoParams">
        /// charuco detection parameters
        /// </param>
        /// <param name="detectorParams">
        /// marker detection parameters
        /// </param>
        /// <param name="refineParams">
        /// marker refine detection parameters
        /// </param>
        public CharucoDetector(CharucoBoard board, CharucoParameters charucoParams, DetectorParameters detectorParams, RefineParameters refineParams) :
                    base(DisposableObject.ThrowIfNullIntPtr(objdetect_CharucoDetector_CharucoDetector_10(board.getNativeObjAddr(), charucoParams.getNativeObjAddr(), detectorParams.getNativeObjAddr(), refineParams.getNativeObjAddr())))
        {

        }

        /// <summary>
        ///  Basic CharucoDetector constructor
        /// </summary>
        /// <param name="board">
        /// ChAruco board
        /// </param>
        /// <param name="charucoParams">
        /// charuco detection parameters
        /// </param>
        /// <param name="detectorParams">
        /// marker detection parameters
        /// </param>
        /// <param name="refineParams">
        /// marker refine detection parameters
        /// </param>
        public CharucoDetector(CharucoBoard board, CharucoParameters charucoParams, DetectorParameters detectorParams) :
                    base(DisposableObject.ThrowIfNullIntPtr(objdetect_CharucoDetector_CharucoDetector_11(board.getNativeObjAddr(), charucoParams.getNativeObjAddr(), detectorParams.getNativeObjAddr())))
        {

        }

        /// <summary>
        ///  Basic CharucoDetector constructor
        /// </summary>
        /// <param name="board">
        /// ChAruco board
        /// </param>
        /// <param name="charucoParams">
        /// charuco detection parameters
        /// </param>
        /// <param name="detectorParams">
        /// marker detection parameters
        /// </param>
        /// <param name="refineParams">
        /// marker refine detection parameters
        /// </param>
        public CharucoDetector(CharucoBoard board, CharucoParameters charucoParams) :
                    base(DisposableObject.ThrowIfNullIntPtr(objdetect_CharucoDetector_CharucoDetector_12(board.getNativeObjAddr(), charucoParams.getNativeObjAddr())))
        {

        }

        /// <summary>
        ///  Basic CharucoDetector constructor
        /// </summary>
        /// <param name="board">
        /// ChAruco board
        /// </param>
        /// <param name="charucoParams">
        /// charuco detection parameters
        /// </param>
        /// <param name="detectorParams">
        /// marker detection parameters
        /// </param>
        /// <param name="refineParams">
        /// marker refine detection parameters
        /// </param>
        public CharucoDetector(CharucoBoard board) :
                    base(DisposableObject.ThrowIfNullIntPtr(objdetect_CharucoDetector_CharucoDetector_13(board.getNativeObjAddr())))
        {

        }

        //
        // C++:  CharucoBoard cv::aruco::CharucoDetector::getBoard()
        //

        public CharucoBoard getBoard()
        {
            ThrowIfDisposed();

            return new CharucoBoard(DisposableObject.ThrowIfNullIntPtr(objdetect_CharucoDetector_getBoard_10(_nativeObj)));

        }

        //
        // C++:  void cv::aruco::CharucoDetector::setBoard(CharucoBoard board)
        //

        public void setBoard(CharucoBoard board)
        {
            ThrowIfDisposed();
            board?.ThrowIfDisposed();

            objdetect_CharucoDetector_setBoard_10(_nativeObj, board.getNativeObjAddr());

        }

        //
        // C++:  CharucoParameters cv::aruco::CharucoDetector::getCharucoParameters()
        //

        public CharucoParameters getCharucoParameters()
        {
            ThrowIfDisposed();

            return new CharucoParameters(DisposableObject.ThrowIfNullIntPtr(objdetect_CharucoDetector_getCharucoParameters_10(_nativeObj)));

        }

        //
        // C++:  void cv::aruco::CharucoDetector::setCharucoParameters(CharucoParameters charucoParameters)
        //

        public void setCharucoParameters(CharucoParameters charucoParameters)
        {
            ThrowIfDisposed();
            charucoParameters?.ThrowIfDisposed();

            objdetect_CharucoDetector_setCharucoParameters_10(_nativeObj, charucoParameters.getNativeObjAddr());

        }

        //
        // C++:  DetectorParameters cv::aruco::CharucoDetector::getDetectorParameters()
        //

        public DetectorParameters getDetectorParameters()
        {
            ThrowIfDisposed();

            return new DetectorParameters(DisposableObject.ThrowIfNullIntPtr(objdetect_CharucoDetector_getDetectorParameters_10(_nativeObj)));

        }

        //
        // C++:  void cv::aruco::CharucoDetector::setDetectorParameters(DetectorParameters detectorParameters)
        //

        public void setDetectorParameters(DetectorParameters detectorParameters)
        {
            ThrowIfDisposed();
            detectorParameters?.ThrowIfDisposed();

            objdetect_CharucoDetector_setDetectorParameters_10(_nativeObj, detectorParameters.getNativeObjAddr());

        }

        //
        // C++:  RefineParameters cv::aruco::CharucoDetector::getRefineParameters()
        //

        public RefineParameters getRefineParameters()
        {
            ThrowIfDisposed();

            return new RefineParameters(DisposableObject.ThrowIfNullIntPtr(objdetect_CharucoDetector_getRefineParameters_10(_nativeObj)));

        }

        //
        // C++:  void cv::aruco::CharucoDetector::setRefineParameters(RefineParameters refineParameters)
        //

        public void setRefineParameters(RefineParameters refineParameters)
        {
            ThrowIfDisposed();
            refineParameters?.ThrowIfDisposed();

            objdetect_CharucoDetector_setRefineParameters_10(_nativeObj, refineParameters.getNativeObjAddr());

        }

        //
        // C++:  void cv::aruco::CharucoDetector::detectBoard(Mat image, Mat& charucoCorners, Mat& charucoIds, vector_Mat& markerCorners = vector_Mat(), Mat& markerIds = Mat())
        //

        /// <summary>
        ///  detect aruco markers and interpolate position of ChArUco board corners
        /// </summary>
        /// <param name="image">
        /// input image necessary for corner refinement. Note that markers are not detected and
        ///         should be sent in corners and ids parameters.
        /// </param>
        /// <param name="charucoCorners">
        /// interpolated chessboard corners.
        /// </param>
        /// <param name="charucoIds">
        /// interpolated chessboard corners identifiers.
        /// </param>
        /// <param name="markerCorners">
        /// vector of already detected markers corners. For each marker, its four
        ///         corners are provided, (e.g std::vector&lt;std::vector&lt;cv::Point2f&gt; &gt; ). For N detected markers, the
        ///         dimensions of this array should be Nx4. The order of the corners should be clockwise.
        ///         If markerCorners and markerCorners are empty, the function detect aruco markers and ids.
        /// </param>
        /// <param name="markerIds">
        /// list of identifiers for each marker in corners.
        ///          If markerCorners and markerCorners are empty, the function detect aruco markers and ids.
        /// </param>
        /// <remarks>
        ///         This function receives the detected markers and returns the 2D position of the chessboard corners
        ///         from a ChArUco board using the detected Aruco markers.
        ///        
        ///         If markerCorners and markerCorners are empty, the detectMarkers() will run and detect aruco markers and ids.
        ///        
        ///         If camera parameters are provided, the process is based in an approximated pose estimation, else it is based on local homography.
        ///         Only visible corners are returned. For each corner, its corresponding identifier is also returned in charucoIds.
        ///         @sa findChessboardCorners
        ///         @note In OpenCV 4.6.0 there was an incompatible change in the ChArUco pattern generation algorithm for even row counts.
        ///         Use cv::aruco::CharucoBoard::setLegacyPattern() to ensure compatibility with patterns created using OpenCV versions
        ///         older than 4.6.0, or with third-party generators such as calib.io that follow the same convention. Boards with an odd
        ///         number of rows are unaffected. A mismatch is silent: the markers are still detected, but this function returns zero
        ///         ChArUco corners and logs only a CV_LOG_DEBUG message.
        ///         For more information, see the issue: https://github.com/opencv/opencv/issues/23152
        /// </remarks>
        public void detectBoard(Mat image, Mat charucoCorners, Mat charucoIds, List<Mat> markerCorners, Mat markerIds)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            charucoCorners?.ThrowIfDisposed();
            charucoIds?.ThrowIfDisposed();
            markerIds?.ThrowIfDisposed();
            using Mat markerCorners_mat = Converters.vector_Mat_to_Mat(markerCorners);
            objdetect_CharucoDetector_detectBoard_10(_nativeObj, image._nativeObj, charucoCorners._nativeObj, charucoIds._nativeObj, markerCorners_mat._nativeObj, markerIds._nativeObj);
            Converters.Mat_to_vector_Mat(markerCorners_mat, markerCorners);

        }

        /// <summary>
        ///  detect aruco markers and interpolate position of ChArUco board corners
        /// </summary>
        /// <param name="image">
        /// input image necessary for corner refinement. Note that markers are not detected and
        ///         should be sent in corners and ids parameters.
        /// </param>
        /// <param name="charucoCorners">
        /// interpolated chessboard corners.
        /// </param>
        /// <param name="charucoIds">
        /// interpolated chessboard corners identifiers.
        /// </param>
        /// <param name="markerCorners">
        /// vector of already detected markers corners. For each marker, its four
        ///         corners are provided, (e.g std::vector&lt;std::vector&lt;cv::Point2f&gt; &gt; ). For N detected markers, the
        ///         dimensions of this array should be Nx4. The order of the corners should be clockwise.
        ///         If markerCorners and markerCorners are empty, the function detect aruco markers and ids.
        /// </param>
        /// <param name="markerIds">
        /// list of identifiers for each marker in corners.
        ///          If markerCorners and markerCorners are empty, the function detect aruco markers and ids.
        /// </param>
        /// <remarks>
        ///         This function receives the detected markers and returns the 2D position of the chessboard corners
        ///         from a ChArUco board using the detected Aruco markers.
        ///        
        ///         If markerCorners and markerCorners are empty, the detectMarkers() will run and detect aruco markers and ids.
        ///        
        ///         If camera parameters are provided, the process is based in an approximated pose estimation, else it is based on local homography.
        ///         Only visible corners are returned. For each corner, its corresponding identifier is also returned in charucoIds.
        ///         @sa findChessboardCorners
        ///         @note In OpenCV 4.6.0 there was an incompatible change in the ChArUco pattern generation algorithm for even row counts.
        ///         Use cv::aruco::CharucoBoard::setLegacyPattern() to ensure compatibility with patterns created using OpenCV versions
        ///         older than 4.6.0, or with third-party generators such as calib.io that follow the same convention. Boards with an odd
        ///         number of rows are unaffected. A mismatch is silent: the markers are still detected, but this function returns zero
        ///         ChArUco corners and logs only a CV_LOG_DEBUG message.
        ///         For more information, see the issue: https://github.com/opencv/opencv/issues/23152
        /// </remarks>
        public void detectBoard(Mat image, Mat charucoCorners, Mat charucoIds, List<Mat> markerCorners)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            charucoCorners?.ThrowIfDisposed();
            charucoIds?.ThrowIfDisposed();
            using Mat markerCorners_mat = Converters.vector_Mat_to_Mat(markerCorners);
            objdetect_CharucoDetector_detectBoard_11(_nativeObj, image._nativeObj, charucoCorners._nativeObj, charucoIds._nativeObj, markerCorners_mat._nativeObj);
            Converters.Mat_to_vector_Mat(markerCorners_mat, markerCorners);

        }

        /// <summary>
        ///  detect aruco markers and interpolate position of ChArUco board corners
        /// </summary>
        /// <param name="image">
        /// input image necessary for corner refinement. Note that markers are not detected and
        ///         should be sent in corners and ids parameters.
        /// </param>
        /// <param name="charucoCorners">
        /// interpolated chessboard corners.
        /// </param>
        /// <param name="charucoIds">
        /// interpolated chessboard corners identifiers.
        /// </param>
        /// <param name="markerCorners">
        /// vector of already detected markers corners. For each marker, its four
        ///         corners are provided, (e.g std::vector&lt;std::vector&lt;cv::Point2f&gt; &gt; ). For N detected markers, the
        ///         dimensions of this array should be Nx4. The order of the corners should be clockwise.
        ///         If markerCorners and markerCorners are empty, the function detect aruco markers and ids.
        /// </param>
        /// <param name="markerIds">
        /// list of identifiers for each marker in corners.
        ///          If markerCorners and markerCorners are empty, the function detect aruco markers and ids.
        /// </param>
        /// <remarks>
        ///         This function receives the detected markers and returns the 2D position of the chessboard corners
        ///         from a ChArUco board using the detected Aruco markers.
        ///        
        ///         If markerCorners and markerCorners are empty, the detectMarkers() will run and detect aruco markers and ids.
        ///        
        ///         If camera parameters are provided, the process is based in an approximated pose estimation, else it is based on local homography.
        ///         Only visible corners are returned. For each corner, its corresponding identifier is also returned in charucoIds.
        ///         @sa findChessboardCorners
        ///         @note In OpenCV 4.6.0 there was an incompatible change in the ChArUco pattern generation algorithm for even row counts.
        ///         Use cv::aruco::CharucoBoard::setLegacyPattern() to ensure compatibility with patterns created using OpenCV versions
        ///         older than 4.6.0, or with third-party generators such as calib.io that follow the same convention. Boards with an odd
        ///         number of rows are unaffected. A mismatch is silent: the markers are still detected, but this function returns zero
        ///         ChArUco corners and logs only a CV_LOG_DEBUG message.
        ///         For more information, see the issue: https://github.com/opencv/opencv/issues/23152
        /// </remarks>
        public void detectBoard(Mat image, Mat charucoCorners, Mat charucoIds)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            charucoCorners?.ThrowIfDisposed();
            charucoIds?.ThrowIfDisposed();

            objdetect_CharucoDetector_detectBoard_12(_nativeObj, image._nativeObj, charucoCorners._nativeObj, charucoIds._nativeObj);

        }

        //
        // C++:  void cv::aruco::CharucoDetector::detectDiamonds(Mat image, vector_Mat& diamondCorners, Mat& diamondIds, vector_Mat& markerCorners = vector_Mat(), Mat& markerIds = Mat())
        //

        /// <summary>
        ///  Detect ChArUco Diamond markers
        /// </summary>
        /// <param name="image">
        /// input image necessary for corner subpixel.
        /// </param>
        /// <param name="diamondCorners">
        /// output list of detected diamond corners (4 corners per diamond). The order
        ///         is the same than in marker corners: top left, top right, bottom right and bottom left. Similar
        ///         format than the corners returned by detectMarkers (e.g std::vector&lt;std::vector&lt;cv::Point2f&gt; &gt; ).
        /// </param>
        /// <param name="diamondIds">
        /// ids of the diamonds in diamondCorners. The id of each diamond is in fact of
        ///         type Vec4i, so each diamond has 4 ids, which are the ids of the aruco markers composing the
        ///         diamond.
        /// </param>
        /// <param name="markerCorners">
        /// list of detected marker corners from detectMarkers function.
        ///         If markerCorners and markerCorners are empty, the function detect aruco markers and ids.
        /// </param>
        /// <param name="markerIds">
        /// list of marker ids in markerCorners.
        ///         If markerCorners and markerCorners are empty, the function detect aruco markers and ids.
        /// </param>
        /// <remarks>
        ///         This function detects Diamond markers from the previous detected ArUco markers. The diamonds
        ///         are returned in the diamondCorners and diamondIds parameters. If camera calibration parameters
        ///         are provided, the diamond search is based on reprojection. If not, diamond search is based on
        ///         homography. Homography is faster than reprojection, but less accurate.
        /// </remarks>
        public void detectDiamonds(Mat image, List<Mat> diamondCorners, Mat diamondIds, List<Mat> markerCorners, Mat markerIds)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            diamondIds?.ThrowIfDisposed();
            markerIds?.ThrowIfDisposed();
            using Mat diamondCorners_mat = new Mat();
            using Mat markerCorners_mat = Converters.vector_Mat_to_Mat(markerCorners);
            objdetect_CharucoDetector_detectDiamonds_10(_nativeObj, image._nativeObj, diamondCorners_mat._nativeObj, diamondIds._nativeObj, markerCorners_mat._nativeObj, markerIds._nativeObj);
            Converters.Mat_to_vector_Mat(diamondCorners_mat, diamondCorners);
            Converters.Mat_to_vector_Mat(markerCorners_mat, markerCorners);

        }

        /// <summary>
        ///  Detect ChArUco Diamond markers
        /// </summary>
        /// <param name="image">
        /// input image necessary for corner subpixel.
        /// </param>
        /// <param name="diamondCorners">
        /// output list of detected diamond corners (4 corners per diamond). The order
        ///         is the same than in marker corners: top left, top right, bottom right and bottom left. Similar
        ///         format than the corners returned by detectMarkers (e.g std::vector&lt;std::vector&lt;cv::Point2f&gt; &gt; ).
        /// </param>
        /// <param name="diamondIds">
        /// ids of the diamonds in diamondCorners. The id of each diamond is in fact of
        ///         type Vec4i, so each diamond has 4 ids, which are the ids of the aruco markers composing the
        ///         diamond.
        /// </param>
        /// <param name="markerCorners">
        /// list of detected marker corners from detectMarkers function.
        ///         If markerCorners and markerCorners are empty, the function detect aruco markers and ids.
        /// </param>
        /// <param name="markerIds">
        /// list of marker ids in markerCorners.
        ///         If markerCorners and markerCorners are empty, the function detect aruco markers and ids.
        /// </param>
        /// <remarks>
        ///         This function detects Diamond markers from the previous detected ArUco markers. The diamonds
        ///         are returned in the diamondCorners and diamondIds parameters. If camera calibration parameters
        ///         are provided, the diamond search is based on reprojection. If not, diamond search is based on
        ///         homography. Homography is faster than reprojection, but less accurate.
        /// </remarks>
        public void detectDiamonds(Mat image, List<Mat> diamondCorners, Mat diamondIds, List<Mat> markerCorners)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            diamondIds?.ThrowIfDisposed();
            using Mat diamondCorners_mat = new Mat();
            using Mat markerCorners_mat = Converters.vector_Mat_to_Mat(markerCorners);
            objdetect_CharucoDetector_detectDiamonds_11(_nativeObj, image._nativeObj, diamondCorners_mat._nativeObj, diamondIds._nativeObj, markerCorners_mat._nativeObj);
            Converters.Mat_to_vector_Mat(diamondCorners_mat, diamondCorners);
            Converters.Mat_to_vector_Mat(markerCorners_mat, markerCorners);

        }

        /// <summary>
        ///  Detect ChArUco Diamond markers
        /// </summary>
        /// <param name="image">
        /// input image necessary for corner subpixel.
        /// </param>
        /// <param name="diamondCorners">
        /// output list of detected diamond corners (4 corners per diamond). The order
        ///         is the same than in marker corners: top left, top right, bottom right and bottom left. Similar
        ///         format than the corners returned by detectMarkers (e.g std::vector&lt;std::vector&lt;cv::Point2f&gt; &gt; ).
        /// </param>
        /// <param name="diamondIds">
        /// ids of the diamonds in diamondCorners. The id of each diamond is in fact of
        ///         type Vec4i, so each diamond has 4 ids, which are the ids of the aruco markers composing the
        ///         diamond.
        /// </param>
        /// <param name="markerCorners">
        /// list of detected marker corners from detectMarkers function.
        ///         If markerCorners and markerCorners are empty, the function detect aruco markers and ids.
        /// </param>
        /// <param name="markerIds">
        /// list of marker ids in markerCorners.
        ///         If markerCorners and markerCorners are empty, the function detect aruco markers and ids.
        /// </param>
        /// <remarks>
        ///         This function detects Diamond markers from the previous detected ArUco markers. The diamonds
        ///         are returned in the diamondCorners and diamondIds parameters. If camera calibration parameters
        ///         are provided, the diamond search is based on reprojection. If not, diamond search is based on
        ///         homography. Homography is faster than reprojection, but less accurate.
        /// </remarks>
        public void detectDiamonds(Mat image, List<Mat> diamondCorners, Mat diamondIds)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            diamondIds?.ThrowIfDisposed();
            using Mat diamondCorners_mat = new Mat();
            objdetect_CharucoDetector_detectDiamonds_12(_nativeObj, image._nativeObj, diamondCorners_mat._nativeObj, diamondIds._nativeObj);
            Converters.Mat_to_vector_Mat(diamondCorners_mat, diamondCorners);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:   cv::aruco::CharucoDetector::CharucoDetector(CharucoBoard board, CharucoParameters charucoParams = CharucoParameters(), DetectorParameters detectorParams = DetectorParameters(), RefineParameters refineParams = RefineParameters())
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_CharucoDetector_CharucoDetector_10(IntPtr board_nativeObj, IntPtr charucoParams_nativeObj, IntPtr detectorParams_nativeObj, IntPtr refineParams_nativeObj);
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_CharucoDetector_CharucoDetector_11(IntPtr board_nativeObj, IntPtr charucoParams_nativeObj, IntPtr detectorParams_nativeObj);
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_CharucoDetector_CharucoDetector_12(IntPtr board_nativeObj, IntPtr charucoParams_nativeObj);
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_CharucoDetector_CharucoDetector_13(IntPtr board_nativeObj);

        // C++:  CharucoBoard cv::aruco::CharucoDetector::getBoard()
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_CharucoDetector_getBoard_10(IntPtr nativeObj);

        // C++:  void cv::aruco::CharucoDetector::setBoard(CharucoBoard board)
        [DllImport(LIBNAME)]
        private static extern void objdetect_CharucoDetector_setBoard_10(IntPtr nativeObj, IntPtr board_nativeObj);

        // C++:  CharucoParameters cv::aruco::CharucoDetector::getCharucoParameters()
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_CharucoDetector_getCharucoParameters_10(IntPtr nativeObj);

        // C++:  void cv::aruco::CharucoDetector::setCharucoParameters(CharucoParameters charucoParameters)
        [DllImport(LIBNAME)]
        private static extern void objdetect_CharucoDetector_setCharucoParameters_10(IntPtr nativeObj, IntPtr charucoParameters_nativeObj);

        // C++:  DetectorParameters cv::aruco::CharucoDetector::getDetectorParameters()
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_CharucoDetector_getDetectorParameters_10(IntPtr nativeObj);

        // C++:  void cv::aruco::CharucoDetector::setDetectorParameters(DetectorParameters detectorParameters)
        [DllImport(LIBNAME)]
        private static extern void objdetect_CharucoDetector_setDetectorParameters_10(IntPtr nativeObj, IntPtr detectorParameters_nativeObj);

        // C++:  RefineParameters cv::aruco::CharucoDetector::getRefineParameters()
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_CharucoDetector_getRefineParameters_10(IntPtr nativeObj);

        // C++:  void cv::aruco::CharucoDetector::setRefineParameters(RefineParameters refineParameters)
        [DllImport(LIBNAME)]
        private static extern void objdetect_CharucoDetector_setRefineParameters_10(IntPtr nativeObj, IntPtr refineParameters_nativeObj);

        // C++:  void cv::aruco::CharucoDetector::detectBoard(Mat image, Mat& charucoCorners, Mat& charucoIds, vector_Mat& markerCorners = vector_Mat(), Mat& markerIds = Mat())
        [DllImport(LIBNAME)]
        private static extern void objdetect_CharucoDetector_detectBoard_10(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr charucoCorners_nativeObj, IntPtr charucoIds_nativeObj, IntPtr markerCorners_mat_nativeObj, IntPtr markerIds_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void objdetect_CharucoDetector_detectBoard_11(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr charucoCorners_nativeObj, IntPtr charucoIds_nativeObj, IntPtr markerCorners_mat_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void objdetect_CharucoDetector_detectBoard_12(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr charucoCorners_nativeObj, IntPtr charucoIds_nativeObj);

        // C++:  void cv::aruco::CharucoDetector::detectDiamonds(Mat image, vector_Mat& diamondCorners, Mat& diamondIds, vector_Mat& markerCorners = vector_Mat(), Mat& markerIds = Mat())
        [DllImport(LIBNAME)]
        private static extern void objdetect_CharucoDetector_detectDiamonds_10(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr diamondCorners_mat_nativeObj, IntPtr diamondIds_nativeObj, IntPtr markerCorners_mat_nativeObj, IntPtr markerIds_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void objdetect_CharucoDetector_detectDiamonds_11(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr diamondCorners_mat_nativeObj, IntPtr diamondIds_nativeObj, IntPtr markerCorners_mat_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void objdetect_CharucoDetector_detectDiamonds_12(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr diamondCorners_mat_nativeObj, IntPtr diamondIds_nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void objdetect_CharucoDetector_delete(IntPtr nativeObj);

    }
}
