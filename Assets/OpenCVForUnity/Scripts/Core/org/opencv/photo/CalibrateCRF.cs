
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.PhotoModule
{

    // C++: class CalibrateCRF
    /// <summary>
    ///  The base class for camera response calibration algorithms.
    /// </summary>
    public class CalibrateCRF : Algorithm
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
                        photo_CalibrateCRF_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal CalibrateCRF(IntPtr addr) : base(addr)
        {

        }

        // internal usage only
        public static new CalibrateCRF __fromPtr__(IntPtr addr)
        {
            return new CalibrateCRF(addr);
        }

        //
        // C++:  void cv::CalibrateCRF::process(vector_Mat src, Mat& dst, Mat times)
        //

        /// <summary>
        ///  Recovers inverse camera response.
        /// </summary>
        /// <param name="src">
        /// vector of input images
        /// </param>
        /// <param name="dst">
        /// 256x1 matrix with inverse camera response function
        /// </param>
        /// <param name="times">
        /// vector of exposure time values for each image
        /// </param>
        public void process(List<Mat> src, Mat dst, Mat times)
        {
            ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            times?.ThrowIfDisposed();
            using Mat src_mat = Converters.vector_Mat_to_Mat(src);
            photo_CalibrateCRF_process_10(_nativeObj, src_mat._nativeObj, dst._nativeObj, times._nativeObj);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:  void cv::CalibrateCRF::process(vector_Mat src, Mat& dst, Mat times)
        [DllImport(LIBNAME)]
        private static extern void photo_CalibrateCRF_process_10(IntPtr nativeObj, IntPtr src_mat_nativeObj, IntPtr dst_nativeObj, IntPtr times_nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void photo_CalibrateCRF_delete(IntPtr nativeObj);

    }
}
