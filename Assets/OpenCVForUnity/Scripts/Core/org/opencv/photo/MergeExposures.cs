
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.PhotoModule
{

    // C++: class MergeExposures
    /// <summary>
    ///  The base class algorithms that can merge exposure sequence to a single image.
    /// </summary>
    public class MergeExposures : Algorithm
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
                        photo_MergeExposures_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal MergeExposures(IntPtr addr) : base(addr)
        {

        }

        // internal usage only
        public static new MergeExposures __fromPtr__(IntPtr addr)
        {
            return new MergeExposures(addr);
        }

        //
        // C++:  void cv::MergeExposures::process(vector_Mat src, Mat& dst, Mat times, Mat response)
        //

        /// <summary>
        ///  Merges images.
        /// </summary>
        /// <param name="src">
        /// vector of input images
        /// </param>
        /// <param name="dst">
        /// result image
        /// </param>
        /// <param name="times">
        /// vector of exposure time values for each image
        /// </param>
        /// <param name="response">
        /// 256x1 matrix with inverse camera response function for each pixel value, it should
        ///      have the same number of channels as images.
        /// </param>
        public virtual void process(List<Mat> src, Mat dst, Mat times, Mat response)
        {
            ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            times?.ThrowIfDisposed();
            response?.ThrowIfDisposed();
            using Mat src_mat = Converters.vector_Mat_to_Mat(src);
            photo_MergeExposures_process_10(_nativeObj, src_mat._nativeObj, dst._nativeObj, times._nativeObj, response._nativeObj);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:  void cv::MergeExposures::process(vector_Mat src, Mat& dst, Mat times, Mat response)
        [DllImport(LIBNAME)]
        private static extern void photo_MergeExposures_process_10(IntPtr nativeObj, IntPtr src_mat_nativeObj, IntPtr dst_nativeObj, IntPtr times_nativeObj, IntPtr response_nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void photo_MergeExposures_delete(IntPtr nativeObj);

    }
}
