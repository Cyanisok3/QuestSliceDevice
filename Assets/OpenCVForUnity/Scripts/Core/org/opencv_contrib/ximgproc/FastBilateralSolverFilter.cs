
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.StereoModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.XimgprocModule
{

    // C++: class FastBilateralSolverFilter
    /// <summary>
    ///  Interface for implementations of Fast Bilateral Solver.
    /// </summary>
    /// <remarks>
    ///  For more details about this solver see @cite BarronPoole2016 .
    /// </remarks>
    public class FastBilateralSolverFilter : Algorithm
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
                        ximgproc_FastBilateralSolverFilter_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal FastBilateralSolverFilter(IntPtr addr) : base(addr)
        {

        }

        // internal usage only
        public static new FastBilateralSolverFilter __fromPtr__(IntPtr addr)
        {
            return new FastBilateralSolverFilter(addr);
        }

        //
        // C++:  void cv::ximgproc::FastBilateralSolverFilter::filter(Mat src, Mat confidence, Mat& dst)
        //

        /// <summary>
        ///  Apply smoothing operation to the source image.
        /// </summary>
        /// <param name="src">
        /// source image for filtering with unsigned 8-bit or signed 16-bit or floating-point 32-bit depth and up to 3 channels.
        /// </param>
        /// <param name="confidence">
        /// confidence image with unsigned 8-bit or floating-point 32-bit confidence and 1 channel.
        /// </param>
        /// <param name="dst">
        /// destination image.
        /// </param>
        /// <remarks>
        ///      @note Confidence images with CV_8U depth are expected to in [0, 255] and CV_32F in [0, 1] range.
        /// </remarks>
        public void filter(Mat src, Mat confidence, Mat dst)
        {
            ThrowIfDisposed();
            src?.ThrowIfDisposed();
            confidence?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            ximgproc_FastBilateralSolverFilter_filter_10(_nativeObj, src._nativeObj, confidence._nativeObj, dst._nativeObj);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:  void cv::ximgproc::FastBilateralSolverFilter::filter(Mat src, Mat confidence, Mat& dst)
        [DllImport(LIBNAME)]
        private static extern void ximgproc_FastBilateralSolverFilter_filter_10(IntPtr nativeObj, IntPtr src_nativeObj, IntPtr confidence_nativeObj, IntPtr dst_nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void ximgproc_FastBilateralSolverFilter_delete(IntPtr nativeObj);

    }
}
