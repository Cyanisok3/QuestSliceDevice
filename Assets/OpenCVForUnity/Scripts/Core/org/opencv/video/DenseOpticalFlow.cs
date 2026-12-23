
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

    // C++: class DenseOpticalFlow
    /// <remarks>
    ///  Base class for dense optical flow algorithms
    /// </remarks>
    public class DenseOpticalFlow : Algorithm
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
                        video_DenseOpticalFlow_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal DenseOpticalFlow(IntPtr addr) : base(addr)
        {

        }

        // internal usage only
        public static new DenseOpticalFlow __fromPtr__(IntPtr addr)
        {
            return new DenseOpticalFlow(addr);
        }

        //
        // C++:  void cv::DenseOpticalFlow::calc(Mat I0, Mat I1, Mat& flow)
        //

        /// <summary>
        ///  Calculates an optical flow.
        /// </summary>
        /// <param name="I0">
        /// first 8-bit single-channel input image.
        /// </param>
        /// <param name="I1">
        /// second input image of the same size and the same type as prev.
        /// </param>
        /// <param name="flow">
        /// computed flow image that has the same size as prev and type CV_32FC2.
        /// </param>
        public void calc(Mat I0, Mat I1, Mat flow)
        {
            ThrowIfDisposed();
            I0?.ThrowIfDisposed();
            I1?.ThrowIfDisposed();
            flow?.ThrowIfDisposed();

            video_DenseOpticalFlow_calc_10(_nativeObj, I0._nativeObj, I1._nativeObj, flow._nativeObj);

        }

        //
        // C++:  void cv::DenseOpticalFlow::collectGarbage()
        //

        /// <summary>
        ///  Releases all inner buffers.
        /// </summary>
        public void collectGarbage()
        {
            ThrowIfDisposed();

            video_DenseOpticalFlow_collectGarbage_10(_nativeObj);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:  void cv::DenseOpticalFlow::calc(Mat I0, Mat I1, Mat& flow)
        [DllImport(LIBNAME)]
        private static extern void video_DenseOpticalFlow_calc_10(IntPtr nativeObj, IntPtr I0_nativeObj, IntPtr I1_nativeObj, IntPtr flow_nativeObj);

        // C++:  void cv::DenseOpticalFlow::collectGarbage()
        [DllImport(LIBNAME)]
        private static extern void video_DenseOpticalFlow_collectGarbage_10(IntPtr nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void video_DenseOpticalFlow_delete(IntPtr nativeObj);

    }
}
