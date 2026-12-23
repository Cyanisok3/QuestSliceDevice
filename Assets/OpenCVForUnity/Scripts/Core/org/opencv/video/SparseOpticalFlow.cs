
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
#if !UNITY_WSA_10_0
using OpenCVForUnity.DnnModule;
#endif
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.VideoModule
{

    // C++: class SparseOpticalFlow
    /// <summary>
    ///  Base interface for sparse optical flow algorithms.
    /// </summary>
    public class SparseOpticalFlow : Algorithm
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
                        video_SparseOpticalFlow_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal SparseOpticalFlow(IntPtr addr) : base(addr)
        {

        }

        // internal usage only
        public static new SparseOpticalFlow __fromPtr__(IntPtr addr)
        {
            return new SparseOpticalFlow(addr);
        }

        //
        // C++:  void cv::SparseOpticalFlow::calc(Mat prevImg, Mat nextImg, Mat prevPts, Mat& nextPts, Mat& status, Mat& err = cv::Mat())
        //

        /// <summary>
        ///  Calculates a sparse optical flow.
        /// </summary>
        /// <param name="prevImg">
        /// First input image.
        /// </param>
        /// <param name="nextImg">
        /// Second input image of the same size and the same type as prevImg.
        /// </param>
        /// <param name="prevPts">
        /// Vector of 2D points for which the flow needs to be found.
        /// </param>
        /// <param name="nextPts">
        /// Output vector of 2D points containing the calculated new positions of input features in the second image.
        /// </param>
        /// <param name="status">
        /// Output status vector. Each element of the vector is set to 1 if the
        ///                    flow for the corresponding features has been found. Otherwise, it is set to 0.
        /// </param>
        /// <param name="err">
        /// Optional output vector that contains error response for each point (inverse confidence).
        /// </param>
        public void calc(Mat prevImg, Mat nextImg, Mat prevPts, Mat nextPts, Mat status, Mat err)
        {
            ThrowIfDisposed();
            prevImg?.ThrowIfDisposed();
            nextImg?.ThrowIfDisposed();
            prevPts?.ThrowIfDisposed();
            nextPts?.ThrowIfDisposed();
            status?.ThrowIfDisposed();
            err?.ThrowIfDisposed();

            video_SparseOpticalFlow_calc_10(_nativeObj, prevImg._nativeObj, nextImg._nativeObj, prevPts._nativeObj, nextPts._nativeObj, status._nativeObj, err._nativeObj);

        }

        /// <summary>
        ///  Calculates a sparse optical flow.
        /// </summary>
        /// <param name="prevImg">
        /// First input image.
        /// </param>
        /// <param name="nextImg">
        /// Second input image of the same size and the same type as prevImg.
        /// </param>
        /// <param name="prevPts">
        /// Vector of 2D points for which the flow needs to be found.
        /// </param>
        /// <param name="nextPts">
        /// Output vector of 2D points containing the calculated new positions of input features in the second image.
        /// </param>
        /// <param name="status">
        /// Output status vector. Each element of the vector is set to 1 if the
        ///                    flow for the corresponding features has been found. Otherwise, it is set to 0.
        /// </param>
        /// <param name="err">
        /// Optional output vector that contains error response for each point (inverse confidence).
        /// </param>
        public void calc(Mat prevImg, Mat nextImg, Mat prevPts, Mat nextPts, Mat status)
        {
            ThrowIfDisposed();
            prevImg?.ThrowIfDisposed();
            nextImg?.ThrowIfDisposed();
            prevPts?.ThrowIfDisposed();
            nextPts?.ThrowIfDisposed();
            status?.ThrowIfDisposed();

            video_SparseOpticalFlow_calc_11(_nativeObj, prevImg._nativeObj, nextImg._nativeObj, prevPts._nativeObj, nextPts._nativeObj, status._nativeObj);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:  void cv::SparseOpticalFlow::calc(Mat prevImg, Mat nextImg, Mat prevPts, Mat& nextPts, Mat& status, Mat& err = cv::Mat())
        [DllImport(LIBNAME)]
        private static extern void video_SparseOpticalFlow_calc_10(IntPtr nativeObj, IntPtr prevImg_nativeObj, IntPtr nextImg_nativeObj, IntPtr prevPts_nativeObj, IntPtr nextPts_nativeObj, IntPtr status_nativeObj, IntPtr err_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void video_SparseOpticalFlow_calc_11(IntPtr nativeObj, IntPtr prevImg_nativeObj, IntPtr nextImg_nativeObj, IntPtr prevPts_nativeObj, IntPtr nextPts_nativeObj, IntPtr status_nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void video_SparseOpticalFlow_delete(IntPtr nativeObj);

    }
}
