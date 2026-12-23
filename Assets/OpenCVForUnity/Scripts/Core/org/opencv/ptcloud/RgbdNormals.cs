
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.PtcloudModule
{
    // C++: class RgbdNormals
    /// <remarks>
    ///  Object that can compute the normals in an image.
    ///     It is an object as it can cache data for speed efficiency
    ///     The implemented methods are either:
    ///     - FALS (the fastest) and SRI from
    ///     ``Fast and Accurate Computation of Surface Normals from Range Images``
    ///     by H. Badino, D. Huber, Y. Park and T. Kanade
    ///     - the normals with bilateral filtering on a depth image from
    ///     ``Gradient Response Maps for Real-Time Detection of Texture-Less Objects``
    ///     by S. Hinterstoisser, C. Cagniart, S. Ilic, P. Sturm, N. Navab, P. Fua, and V. Lepetit
    /// </remarks>
    public class RgbdNormals : DisposableOpenCVObject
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
                        ptcloud_RgbdNormals_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal RgbdNormals(IntPtr addr) : base(addr)
        {

        }

        public IntPtr getNativeObjAddr()
        {
            return _nativeObj;
        }

        // internal usage only
        public static RgbdNormals __fromPtr__(IntPtr addr)
        {
            return new RgbdNormals(addr);
        }

        /// <summary>
        /// C++: enum RgbdNormalsMethod (cv.RgbdNormals.RgbdNormalsMethod)
        /// </summary>
        public const int RGBD_NORMALS_METHOD_FALS = 0;

        /// <summary>
        /// C++: enum RgbdNormalsMethod (cv.RgbdNormals.RgbdNormalsMethod)
        /// </summary>
        public const int RGBD_NORMALS_METHOD_LINEMOD = 1;

        /// <summary>
        /// C++: enum RgbdNormalsMethod (cv.RgbdNormals.RgbdNormalsMethod)
        /// </summary>
        public const int RGBD_NORMALS_METHOD_SRI = 2;

        /// <summary>
        /// C++: enum RgbdNormalsMethod (cv.RgbdNormals.RgbdNormalsMethod)
        /// </summary>
        public const int RGBD_NORMALS_METHOD_CROSS_PRODUCT = 3;

        //
        // C++: static Ptr_RgbdNormals cv::RgbdNormals::create(int rows = 0, int cols = 0, int depth = 0, Mat K = Mat(), int window_size = 5, float diff_threshold = 50.f, RgbdNormals_RgbdNormalsMethod method = RgbdNormals::RgbdNormalsMethod::RGBD_NORMALS_METHOD_FALS)
        //

        /// <remarks>
        ///  Creates new RgbdNormals object
        /// </remarks>
        /// <param name="rows">
        /// the number of rows of the depth image normals will be computed on
        /// </param>
        /// <param name="cols">
        /// the number of cols of the depth image normals will be computed on
        /// </param>
        /// <param name="depth">
        /// the depth of the normals (only CV_32F or CV_64F)
        /// </param>
        /// <param name="K">
        /// the calibration matrix to use
        /// </param>
        /// <param name="window_size">
        /// the window size to compute the normals: can only be 1,3,5 or 7
        /// </param>
        /// <param name="diff_threshold">
        /// threshold in depth difference, used in LINEMOD algirithm
        /// </param>
        /// <param name="method">
        /// one of the methods to use: RGBD_NORMALS_METHOD_SRI, RGBD_NORMALS_METHOD_FALS
        /// </param>
        public static RgbdNormals create(int rows, int cols, int depth, Mat K, int window_size, float diff_threshold, int method)
        {
            K?.ThrowIfDisposed();

            return RgbdNormals.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(ptcloud_RgbdNormals_create_10(rows, cols, depth, K._nativeObj, window_size, diff_threshold, method)));

        }

        /// <remarks>
        ///  Creates new RgbdNormals object
        /// </remarks>
        /// <param name="rows">
        /// the number of rows of the depth image normals will be computed on
        /// </param>
        /// <param name="cols">
        /// the number of cols of the depth image normals will be computed on
        /// </param>
        /// <param name="depth">
        /// the depth of the normals (only CV_32F or CV_64F)
        /// </param>
        /// <param name="K">
        /// the calibration matrix to use
        /// </param>
        /// <param name="window_size">
        /// the window size to compute the normals: can only be 1,3,5 or 7
        /// </param>
        /// <param name="diff_threshold">
        /// threshold in depth difference, used in LINEMOD algirithm
        /// </param>
        /// <param name="method">
        /// one of the methods to use: RGBD_NORMALS_METHOD_SRI, RGBD_NORMALS_METHOD_FALS
        /// </param>
        public static RgbdNormals create(int rows, int cols, int depth, Mat K, int window_size, float diff_threshold)
        {
            K?.ThrowIfDisposed();

            return RgbdNormals.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(ptcloud_RgbdNormals_create_11(rows, cols, depth, K._nativeObj, window_size, diff_threshold)));

        }

        /// <remarks>
        ///  Creates new RgbdNormals object
        /// </remarks>
        /// <param name="rows">
        /// the number of rows of the depth image normals will be computed on
        /// </param>
        /// <param name="cols">
        /// the number of cols of the depth image normals will be computed on
        /// </param>
        /// <param name="depth">
        /// the depth of the normals (only CV_32F or CV_64F)
        /// </param>
        /// <param name="K">
        /// the calibration matrix to use
        /// </param>
        /// <param name="window_size">
        /// the window size to compute the normals: can only be 1,3,5 or 7
        /// </param>
        /// <param name="diff_threshold">
        /// threshold in depth difference, used in LINEMOD algirithm
        /// </param>
        /// <param name="method">
        /// one of the methods to use: RGBD_NORMALS_METHOD_SRI, RGBD_NORMALS_METHOD_FALS
        /// </param>
        public static RgbdNormals create(int rows, int cols, int depth, Mat K, int window_size)
        {
            K?.ThrowIfDisposed();

            return RgbdNormals.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(ptcloud_RgbdNormals_create_12(rows, cols, depth, K._nativeObj, window_size)));

        }

        /// <remarks>
        ///  Creates new RgbdNormals object
        /// </remarks>
        /// <param name="rows">
        /// the number of rows of the depth image normals will be computed on
        /// </param>
        /// <param name="cols">
        /// the number of cols of the depth image normals will be computed on
        /// </param>
        /// <param name="depth">
        /// the depth of the normals (only CV_32F or CV_64F)
        /// </param>
        /// <param name="K">
        /// the calibration matrix to use
        /// </param>
        /// <param name="window_size">
        /// the window size to compute the normals: can only be 1,3,5 or 7
        /// </param>
        /// <param name="diff_threshold">
        /// threshold in depth difference, used in LINEMOD algirithm
        /// </param>
        /// <param name="method">
        /// one of the methods to use: RGBD_NORMALS_METHOD_SRI, RGBD_NORMALS_METHOD_FALS
        /// </param>
        public static RgbdNormals create(int rows, int cols, int depth, Mat K)
        {
            K?.ThrowIfDisposed();

            return RgbdNormals.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(ptcloud_RgbdNormals_create_13(rows, cols, depth, K._nativeObj)));

        }

        /// <remarks>
        ///  Creates new RgbdNormals object
        /// </remarks>
        /// <param name="rows">
        /// the number of rows of the depth image normals will be computed on
        /// </param>
        /// <param name="cols">
        /// the number of cols of the depth image normals will be computed on
        /// </param>
        /// <param name="depth">
        /// the depth of the normals (only CV_32F or CV_64F)
        /// </param>
        /// <param name="K">
        /// the calibration matrix to use
        /// </param>
        /// <param name="window_size">
        /// the window size to compute the normals: can only be 1,3,5 or 7
        /// </param>
        /// <param name="diff_threshold">
        /// threshold in depth difference, used in LINEMOD algirithm
        /// </param>
        /// <param name="method">
        /// one of the methods to use: RGBD_NORMALS_METHOD_SRI, RGBD_NORMALS_METHOD_FALS
        /// </param>
        public static RgbdNormals create(int rows, int cols, int depth)
        {

            return RgbdNormals.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(ptcloud_RgbdNormals_create_14(rows, cols, depth)));

        }

        /// <remarks>
        ///  Creates new RgbdNormals object
        /// </remarks>
        /// <param name="rows">
        /// the number of rows of the depth image normals will be computed on
        /// </param>
        /// <param name="cols">
        /// the number of cols of the depth image normals will be computed on
        /// </param>
        /// <param name="depth">
        /// the depth of the normals (only CV_32F or CV_64F)
        /// </param>
        /// <param name="K">
        /// the calibration matrix to use
        /// </param>
        /// <param name="window_size">
        /// the window size to compute the normals: can only be 1,3,5 or 7
        /// </param>
        /// <param name="diff_threshold">
        /// threshold in depth difference, used in LINEMOD algirithm
        /// </param>
        /// <param name="method">
        /// one of the methods to use: RGBD_NORMALS_METHOD_SRI, RGBD_NORMALS_METHOD_FALS
        /// </param>
        public static RgbdNormals create(int rows, int cols)
        {

            return RgbdNormals.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(ptcloud_RgbdNormals_create_15(rows, cols)));

        }

        /// <remarks>
        ///  Creates new RgbdNormals object
        /// </remarks>
        /// <param name="rows">
        /// the number of rows of the depth image normals will be computed on
        /// </param>
        /// <param name="cols">
        /// the number of cols of the depth image normals will be computed on
        /// </param>
        /// <param name="depth">
        /// the depth of the normals (only CV_32F or CV_64F)
        /// </param>
        /// <param name="K">
        /// the calibration matrix to use
        /// </param>
        /// <param name="window_size">
        /// the window size to compute the normals: can only be 1,3,5 or 7
        /// </param>
        /// <param name="diff_threshold">
        /// threshold in depth difference, used in LINEMOD algirithm
        /// </param>
        /// <param name="method">
        /// one of the methods to use: RGBD_NORMALS_METHOD_SRI, RGBD_NORMALS_METHOD_FALS
        /// </param>
        public static RgbdNormals create(int rows)
        {

            return RgbdNormals.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(ptcloud_RgbdNormals_create_16(rows)));

        }

        /// <remarks>
        ///  Creates new RgbdNormals object
        /// </remarks>
        /// <param name="rows">
        /// the number of rows of the depth image normals will be computed on
        /// </param>
        /// <param name="cols">
        /// the number of cols of the depth image normals will be computed on
        /// </param>
        /// <param name="depth">
        /// the depth of the normals (only CV_32F or CV_64F)
        /// </param>
        /// <param name="K">
        /// the calibration matrix to use
        /// </param>
        /// <param name="window_size">
        /// the window size to compute the normals: can only be 1,3,5 or 7
        /// </param>
        /// <param name="diff_threshold">
        /// threshold in depth difference, used in LINEMOD algirithm
        /// </param>
        /// <param name="method">
        /// one of the methods to use: RGBD_NORMALS_METHOD_SRI, RGBD_NORMALS_METHOD_FALS
        /// </param>
        public static RgbdNormals create()
        {

            return RgbdNormals.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(ptcloud_RgbdNormals_create_17()));

        }

        //
        // C++:  void cv::RgbdNormals::apply(Mat points, Mat& normals)
        //

        /// <remarks>
        ///  Given a set of 3d points in a depth image, compute the normals at each point.
        /// </remarks>
        /// <param name="points">
        /// a rows x cols x 3 matrix of CV_32F/CV64F or a rows x cols x 1 CV_U16S
        /// </param>
        /// <param name="normals">
        /// a rows x cols x 3 matrix
        /// </param>
        public void apply(Mat points, Mat normals)
        {
            ThrowIfDisposed();
            points?.ThrowIfDisposed();
            normals?.ThrowIfDisposed();

            ptcloud_RgbdNormals_apply_10(_nativeObj, points._nativeObj, normals._nativeObj);

        }

        //
        // C++:  void cv::RgbdNormals::cache()
        //

        /// <remarks>
        ///  Prepares cached data required for calculation
        ///        If not called by user, called automatically at first calculation
        /// </remarks>
        public void cache()
        {
            ThrowIfDisposed();

            ptcloud_RgbdNormals_cache_10(_nativeObj);

        }

        //
        // C++:  int cv::RgbdNormals::getRows()
        //

        public int getRows()
        {
            ThrowIfDisposed();

            return ptcloud_RgbdNormals_getRows_10(_nativeObj);

        }

        //
        // C++:  void cv::RgbdNormals::setRows(int val)
        //

        public void setRows(int val)
        {
            ThrowIfDisposed();

            ptcloud_RgbdNormals_setRows_10(_nativeObj, val);

        }

        //
        // C++:  int cv::RgbdNormals::getCols()
        //

        public int getCols()
        {
            ThrowIfDisposed();

            return ptcloud_RgbdNormals_getCols_10(_nativeObj);

        }

        //
        // C++:  void cv::RgbdNormals::setCols(int val)
        //

        public void setCols(int val)
        {
            ThrowIfDisposed();

            ptcloud_RgbdNormals_setCols_10(_nativeObj, val);

        }

        //
        // C++:  int cv::RgbdNormals::getWindowSize()
        //

        public int getWindowSize()
        {
            ThrowIfDisposed();

            return ptcloud_RgbdNormals_getWindowSize_10(_nativeObj);

        }

        //
        // C++:  void cv::RgbdNormals::setWindowSize(int val)
        //

        public void setWindowSize(int val)
        {
            ThrowIfDisposed();

            ptcloud_RgbdNormals_setWindowSize_10(_nativeObj, val);

        }

        //
        // C++:  int cv::RgbdNormals::getDepth()
        //

        public int getDepth()
        {
            ThrowIfDisposed();

            return ptcloud_RgbdNormals_getDepth_10(_nativeObj);

        }

        //
        // C++:  void cv::RgbdNormals::getK(Mat& val)
        //

        public void getK(Mat val)
        {
            ThrowIfDisposed();
            val?.ThrowIfDisposed();

            ptcloud_RgbdNormals_getK_10(_nativeObj, val._nativeObj);

        }

        //
        // C++:  void cv::RgbdNormals::setK(Mat val)
        //

        public void setK(Mat val)
        {
            ThrowIfDisposed();
            val?.ThrowIfDisposed();

            ptcloud_RgbdNormals_setK_10(_nativeObj, val._nativeObj);

        }

        //
        // C++:  RgbdNormals_RgbdNormalsMethod cv::RgbdNormals::getMethod()
        //

        public int getMethod()
        {
            ThrowIfDisposed();

            return ptcloud_RgbdNormals_getMethod_10(_nativeObj);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++: static Ptr_RgbdNormals cv::RgbdNormals::create(int rows = 0, int cols = 0, int depth = 0, Mat K = Mat(), int window_size = 5, float diff_threshold = 50.f, RgbdNormals_RgbdNormalsMethod method = RgbdNormals::RgbdNormalsMethod::RGBD_NORMALS_METHOD_FALS)
        [DllImport(LIBNAME)]
        private static extern IntPtr ptcloud_RgbdNormals_create_10(int rows, int cols, int depth, IntPtr K_nativeObj, int window_size, float diff_threshold, int method);
        [DllImport(LIBNAME)]
        private static extern IntPtr ptcloud_RgbdNormals_create_11(int rows, int cols, int depth, IntPtr K_nativeObj, int window_size, float diff_threshold);
        [DllImport(LIBNAME)]
        private static extern IntPtr ptcloud_RgbdNormals_create_12(int rows, int cols, int depth, IntPtr K_nativeObj, int window_size);
        [DllImport(LIBNAME)]
        private static extern IntPtr ptcloud_RgbdNormals_create_13(int rows, int cols, int depth, IntPtr K_nativeObj);
        [DllImport(LIBNAME)]
        private static extern IntPtr ptcloud_RgbdNormals_create_14(int rows, int cols, int depth);
        [DllImport(LIBNAME)]
        private static extern IntPtr ptcloud_RgbdNormals_create_15(int rows, int cols);
        [DllImport(LIBNAME)]
        private static extern IntPtr ptcloud_RgbdNormals_create_16(int rows);
        [DllImport(LIBNAME)]
        private static extern IntPtr ptcloud_RgbdNormals_create_17();

        // C++:  void cv::RgbdNormals::apply(Mat points, Mat& normals)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_RgbdNormals_apply_10(IntPtr nativeObj, IntPtr points_nativeObj, IntPtr normals_nativeObj);

        // C++:  void cv::RgbdNormals::cache()
        [DllImport(LIBNAME)]
        private static extern void ptcloud_RgbdNormals_cache_10(IntPtr nativeObj);

        // C++:  int cv::RgbdNormals::getRows()
        [DllImport(LIBNAME)]
        private static extern int ptcloud_RgbdNormals_getRows_10(IntPtr nativeObj);

        // C++:  void cv::RgbdNormals::setRows(int val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_RgbdNormals_setRows_10(IntPtr nativeObj, int val);

        // C++:  int cv::RgbdNormals::getCols()
        [DllImport(LIBNAME)]
        private static extern int ptcloud_RgbdNormals_getCols_10(IntPtr nativeObj);

        // C++:  void cv::RgbdNormals::setCols(int val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_RgbdNormals_setCols_10(IntPtr nativeObj, int val);

        // C++:  int cv::RgbdNormals::getWindowSize()
        [DllImport(LIBNAME)]
        private static extern int ptcloud_RgbdNormals_getWindowSize_10(IntPtr nativeObj);

        // C++:  void cv::RgbdNormals::setWindowSize(int val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_RgbdNormals_setWindowSize_10(IntPtr nativeObj, int val);

        // C++:  int cv::RgbdNormals::getDepth()
        [DllImport(LIBNAME)]
        private static extern int ptcloud_RgbdNormals_getDepth_10(IntPtr nativeObj);

        // C++:  void cv::RgbdNormals::getK(Mat& val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_RgbdNormals_getK_10(IntPtr nativeObj, IntPtr val_nativeObj);

        // C++:  void cv::RgbdNormals::setK(Mat val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_RgbdNormals_setK_10(IntPtr nativeObj, IntPtr val_nativeObj);

        // C++:  RgbdNormals_RgbdNormalsMethod cv::RgbdNormals::getMethod()
        [DllImport(LIBNAME)]
        private static extern int ptcloud_RgbdNormals_getMethod_10(IntPtr nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void ptcloud_RgbdNormals_delete(IntPtr nativeObj);

    }
}
