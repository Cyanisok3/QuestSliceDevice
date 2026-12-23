
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.PhotoModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.XphotoModule
{

    // C++: class WhiteBalancer
    /// <summary>
    ///  The base class for auto white balance algorithms.
    /// </summary>
    public class WhiteBalancer : Algorithm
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
                        xphoto_WhiteBalancer_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal WhiteBalancer(IntPtr addr) : base(addr)
        {

        }

        // internal usage only
        public static new WhiteBalancer __fromPtr__(IntPtr addr)
        {
            return new WhiteBalancer(addr);
        }

        //
        // C++:  void cv::xphoto::WhiteBalancer::balanceWhite(Mat src, Mat& dst)
        //

        /// <summary>
        ///  Applies white balancing to the input image
        /// </summary>
        /// <param name="src">
        /// Input image
        /// </param>
        /// <param name="dst">
        /// White balancing result
        ///      @sa cvtColor, equalizeHist
        /// </param>
        public void balanceWhite(Mat src, Mat dst)
        {
            ThrowIfDisposed();
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            xphoto_WhiteBalancer_balanceWhite_10(_nativeObj, src._nativeObj, dst._nativeObj);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:  void cv::xphoto::WhiteBalancer::balanceWhite(Mat src, Mat& dst)
        [DllImport(LIBNAME)]
        private static extern void xphoto_WhiteBalancer_balanceWhite_10(IntPtr nativeObj, IntPtr src_nativeObj, IntPtr dst_nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void xphoto_WhiteBalancer_delete(IntPtr nativeObj);

    }
}
