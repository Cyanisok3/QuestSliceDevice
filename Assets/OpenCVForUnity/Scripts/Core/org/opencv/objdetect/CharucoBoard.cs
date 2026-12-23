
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

    // C++: class CharucoBoard
    /// <summary>
    ///  ChArUco board is a planar chessboard where the markers are placed inside the white squares of a chessboard.
    /// </summary>
    /// <remarks>
    ///     The benefits of ChArUco boards is that they provide both, ArUco markers versatility and chessboard corner precision,
    ///     which is important for calibration and pose estimation. The board image can be drawn using generateImage() method.
    /// </remarks>
    public partial class CharucoBoard : Board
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
                        objdetect_CharucoBoard_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal CharucoBoard(IntPtr addr) : base(addr)
        {

        }

        // internal usage only
        public static new CharucoBoard __fromPtr__(IntPtr addr)
        {
            return new CharucoBoard(addr);
        }

        //
        // C++:   cv::aruco::CharucoBoard::CharucoBoard(Size size, float squareLength, float markerLength, Dictionary dictionary, Mat ids = Mat())
        //

        /// <summary>
        ///  CharucoBoard constructor
        /// </summary>
        /// <param name="size">
        /// number of chessboard squares in x and y directions
        /// </param>
        /// <param name="squareLength">
        /// squareLength chessboard square side length (normally in meters)
        /// </param>
        /// <param name="markerLength">
        /// marker side length (same unit than squareLength)
        /// </param>
        /// <param name="dictionary">
        /// dictionary of markers indicating the type of markers
        /// </param>
        /// <param name="ids">
        /// array of id used markers
        ///         The first markers in the dictionary are used to fill the white chessboard squares.
        /// </param>
        public CharucoBoard(Size size, float squareLength, float markerLength, Dictionary dictionary, Mat ids) :
                    base(DisposableObject.ThrowIfNullIntPtr(objdetect_CharucoBoard_CharucoBoard_10(size.width, size.height, squareLength, markerLength, dictionary.getNativeObjAddr(), ids._nativeObj)))
        {

        }

        /// <summary>
        ///  CharucoBoard constructor
        /// </summary>
        /// <param name="size">
        /// number of chessboard squares in x and y directions
        /// </param>
        /// <param name="squareLength">
        /// squareLength chessboard square side length (normally in meters)
        /// </param>
        /// <param name="markerLength">
        /// marker side length (same unit than squareLength)
        /// </param>
        /// <param name="dictionary">
        /// dictionary of markers indicating the type of markers
        /// </param>
        /// <param name="ids">
        /// array of id used markers
        ///         The first markers in the dictionary are used to fill the white chessboard squares.
        /// </param>
        public CharucoBoard(Size size, float squareLength, float markerLength, Dictionary dictionary) :
                    base(DisposableObject.ThrowIfNullIntPtr(objdetect_CharucoBoard_CharucoBoard_11(size.width, size.height, squareLength, markerLength, dictionary.getNativeObjAddr())))
        {

        }

        //
        // C++:  void cv::aruco::CharucoBoard::setLegacyPattern(bool legacyPattern)
        //

        /// <summary>
        ///  set legacy chessboard pattern.
        /// </summary>
        /// <remarks>
        ///         In OpenCV 4.6.0 the ChArUco pattern generation algorithm changed in an incompatible way for
        ///         boards with an even number of rows. Enable this setting to interpret a board that was created
        ///         with an OpenCV version older than 4.6.0, or with a third-party generator that follows the same
        ///         convention; boards from calib.io, for example, use the legacy layout.
        ///        
        ///         The legacy layout starts the chessboard with a white box in the upper left corner when the row
        ///         count is even, whereas the current layout starts with a black box. The two layouts differ only
        ///         in that case: when `size.height` is odd they are identical, so this setting has no effect on
        ///         boards with an odd number of rows.
        ///        
        ///         @note Getting this wrong fails quietly. The ArUco markers are still detected normally, but the
        ///         corners they imply do not match the board, so CharucoDetector::detectBoard() returns zero
        ///         ChArUco corners while reporting a full set of marker detections. The only trace is a
        ///         `CV_LOG_DEBUG` message, which is not shown at the default log level. If you see detected
        ///         markers and no corners on a board with an even row count, try toggling this setting before
        ///         looking anywhere else.
        ///        
        ///         See https://github.com/opencv/opencv/issues/23152.
        ///        
        ///         Default value: false.
        /// </remarks>
        public void setLegacyPattern(bool legacyPattern)
        {
            ThrowIfDisposed();

            objdetect_CharucoBoard_setLegacyPattern_10(_nativeObj, legacyPattern);

        }

        //
        // C++:  bool cv::aruco::CharucoBoard::getLegacyPattern()
        //

        public bool getLegacyPattern()
        {
            ThrowIfDisposed();

            return objdetect_CharucoBoard_getLegacyPattern_10(_nativeObj);

        }

        //
        // C++:  Size cv::aruco::CharucoBoard::getChessboardSize()
        //

        public Size getChessboardSize()
        {
            ThrowIfDisposed();

            double[] tmpArray = new double[2];
            objdetect_CharucoBoard_getChessboardSize_10(_nativeObj, tmpArray);
            Size retVal = new Size(tmpArray);

            return retVal;
        }

        //
        // C++:  float cv::aruco::CharucoBoard::getSquareLength()
        //

        public float getSquareLength()
        {
            ThrowIfDisposed();

            return objdetect_CharucoBoard_getSquareLength_10(_nativeObj);

        }

        //
        // C++:  float cv::aruco::CharucoBoard::getMarkerLength()
        //

        public float getMarkerLength()
        {
            ThrowIfDisposed();

            return objdetect_CharucoBoard_getMarkerLength_10(_nativeObj);

        }

        //
        // C++:  vector_Point3f cv::aruco::CharucoBoard::getChessboardCorners()
        //

        /// <summary>
        ///  get CharucoBoard::chessboardCorners
        /// </summary>
        public MatOfPoint3f getChessboardCorners()
        {
            ThrowIfDisposed();

            return MatOfPoint3f.fromNativeAddr(DisposableObject.ThrowIfNullIntPtr(objdetect_CharucoBoard_getChessboardCorners_10(_nativeObj)));

        }

        //
        // C++:  bool cv::aruco::CharucoBoard::checkCharucoCornersCollinear(Mat charucoIds)
        //

        /// <summary>
        ///  check whether the ChArUco markers are collinear
        /// </summary>
        /// <param name="charucoIds">
        /// list of identifiers for each corner in charucoCorners per frame.
        /// </param>
        /// <returns>
        ///  bool value, 1 (true) if detected corners form a line, 0 (false) if they do not.
        ///         solvePnP, calibration functions will fail if the corners are collinear (true).
        /// </returns>
        /// <remarks>
        ///         The number of ids in charucoIDs should be &lt;= the number of chessboard corners in the board.
        ///         This functions checks whether the charuco corners are on a straight line (returns true, if so), or not (false).
        ///         Axis parallel, as well as diagonal and other straight lines detected.  Degenerate cases:
        ///         for number of charucoIDs &lt;= 2,the function returns true.
        /// </remarks>
        public bool checkCharucoCornersCollinear(Mat charucoIds)
        {
            ThrowIfDisposed();
            charucoIds?.ThrowIfDisposed();

            return objdetect_CharucoBoard_checkCharucoCornersCollinear_10(_nativeObj, charucoIds._nativeObj);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:   cv::aruco::CharucoBoard::CharucoBoard(Size size, float squareLength, float markerLength, Dictionary dictionary, Mat ids = Mat())
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_CharucoBoard_CharucoBoard_10(double size_width, double size_height, float squareLength, float markerLength, IntPtr dictionary_nativeObj, IntPtr ids_nativeObj);
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_CharucoBoard_CharucoBoard_11(double size_width, double size_height, float squareLength, float markerLength, IntPtr dictionary_nativeObj);

        // C++:  void cv::aruco::CharucoBoard::setLegacyPattern(bool legacyPattern)
        [DllImport(LIBNAME)]
        private static extern void objdetect_CharucoBoard_setLegacyPattern_10(IntPtr nativeObj, [MarshalAs(UnmanagedType.U1)] bool legacyPattern);

        // C++:  bool cv::aruco::CharucoBoard::getLegacyPattern()
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool objdetect_CharucoBoard_getLegacyPattern_10(IntPtr nativeObj);

        // C++:  Size cv::aruco::CharucoBoard::getChessboardSize()
        [DllImport(LIBNAME)]
        private static extern void objdetect_CharucoBoard_getChessboardSize_10(IntPtr nativeObj, double[] retVal);

        // C++:  float cv::aruco::CharucoBoard::getSquareLength()
        [DllImport(LIBNAME)]
        private static extern float objdetect_CharucoBoard_getSquareLength_10(IntPtr nativeObj);

        // C++:  float cv::aruco::CharucoBoard::getMarkerLength()
        [DllImport(LIBNAME)]
        private static extern float objdetect_CharucoBoard_getMarkerLength_10(IntPtr nativeObj);

        // C++:  vector_Point3f cv::aruco::CharucoBoard::getChessboardCorners()
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_CharucoBoard_getChessboardCorners_10(IntPtr nativeObj);

        // C++:  bool cv::aruco::CharucoBoard::checkCharucoCornersCollinear(Mat charucoIds)
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool objdetect_CharucoBoard_checkCharucoCornersCollinear_10(IntPtr nativeObj, IntPtr charucoIds_nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void objdetect_CharucoBoard_delete(IntPtr nativeObj);

    }
}
