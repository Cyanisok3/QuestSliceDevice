
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.PhotoModule
{

    // C++: class MergeDebevec
    /// <summary>
    ///  The resulting HDR image is calculated as weighted average of the exposures considering exposure
    ///  values and camera response.
    /// </summary>
    /// <remarks>
    ///  For more information see @cite DM97 .
    /// </remarks>
    public class MergeDebevec : MergeExposures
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
                        photo_MergeDebevec_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal MergeDebevec(IntPtr addr) : base(addr)
        {

        }

        // internal usage only
        public static new MergeDebevec __fromPtr__(IntPtr addr)
        {
            return new MergeDebevec(addr);
        }

        //
        // C++:  void cv::MergeDebevec::process(vector_Mat src, Mat& dst, Mat times, Mat response)
        //

        public override void process(List<Mat> src, Mat dst, Mat times, Mat response)
        {
            ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            times?.ThrowIfDisposed();
            response?.ThrowIfDisposed();
            using Mat src_mat = Converters.vector_Mat_to_Mat(src);
            photo_MergeDebevec_process_10(_nativeObj, src_mat._nativeObj, dst._nativeObj, times._nativeObj, response._nativeObj);

        }

        //
        // C++:  void cv::MergeDebevec::process(vector_Mat src, Mat& dst, Mat times)
        //

        public void process(List<Mat> src, Mat dst, Mat times)
        {
            ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            times?.ThrowIfDisposed();
            using Mat src_mat = Converters.vector_Mat_to_Mat(src);
            photo_MergeDebevec_process_11(_nativeObj, src_mat._nativeObj, dst._nativeObj, times._nativeObj);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:  void cv::MergeDebevec::process(vector_Mat src, Mat& dst, Mat times, Mat response)
        [DllImport(LIBNAME)]
        private static extern void photo_MergeDebevec_process_10(IntPtr nativeObj, IntPtr src_mat_nativeObj, IntPtr dst_nativeObj, IntPtr times_nativeObj, IntPtr response_nativeObj);

        // C++:  void cv::MergeDebevec::process(vector_Mat src, Mat& dst, Mat times)
        [DllImport(LIBNAME)]
        private static extern void photo_MergeDebevec_process_11(IntPtr nativeObj, IntPtr src_mat_nativeObj, IntPtr dst_nativeObj, IntPtr times_nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void photo_MergeDebevec_delete(IntPtr nativeObj);

    }
}
