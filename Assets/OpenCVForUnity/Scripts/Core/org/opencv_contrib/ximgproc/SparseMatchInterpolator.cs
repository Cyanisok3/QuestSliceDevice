
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.StereoModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.XimgprocModule
{

    // C++: class SparseMatchInterpolator
    /// <summary>
    ///  Main interface for all filters, that take sparse matches as an
    ///  input and produce a dense per-pixel matching (optical flow) as an output.
    /// </summary>
    public class SparseMatchInterpolator : Algorithm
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
                        ximgproc_SparseMatchInterpolator_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal SparseMatchInterpolator(IntPtr addr) : base(addr)
        {

        }

        // internal usage only
        public static new SparseMatchInterpolator __fromPtr__(IntPtr addr)
        {
            return new SparseMatchInterpolator(addr);
        }

        //
        // C++:  void cv::ximgproc::SparseMatchInterpolator::interpolate(Mat from_image, Mat from_points, Mat to_image, Mat to_points, Mat& dense_flow)
        //

        /// <summary>
        ///  Interpolate input sparse matches.
        /// </summary>
        /// <param name="from_image">
        /// first of the two matched images, 8-bit single-channel or three-channel.
        /// </param>
        /// <param name="from_points">
        /// points of the from_image for which there are correspondences in the
        ///      to_image (Point2f vector or Mat of depth CV_32F)
        /// </param>
        /// <param name="to_image">
        /// second of the two matched images, 8-bit single-channel or three-channel.
        /// </param>
        /// <param name="to_points">
        /// points in the to_image corresponding to from_points
        ///      (Point2f vector or Mat of depth CV_32F)
        /// </param>
        /// <param name="dense_flow">
        /// output dense matching (two-channel CV_32F image)
        /// </param>
        public void interpolate(Mat from_image, Mat from_points, Mat to_image, Mat to_points, Mat dense_flow)
        {
            ThrowIfDisposed();
            from_image?.ThrowIfDisposed();
            from_points?.ThrowIfDisposed();
            to_image?.ThrowIfDisposed();
            to_points?.ThrowIfDisposed();
            dense_flow?.ThrowIfDisposed();

            ximgproc_SparseMatchInterpolator_interpolate_10(_nativeObj, from_image._nativeObj, from_points._nativeObj, to_image._nativeObj, to_points._nativeObj, dense_flow._nativeObj);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:  void cv::ximgproc::SparseMatchInterpolator::interpolate(Mat from_image, Mat from_points, Mat to_image, Mat to_points, Mat& dense_flow)
        [DllImport(LIBNAME)]
        private static extern void ximgproc_SparseMatchInterpolator_interpolate_10(IntPtr nativeObj, IntPtr from_image_nativeObj, IntPtr from_points_nativeObj, IntPtr to_image_nativeObj, IntPtr to_points_nativeObj, IntPtr dense_flow_nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void ximgproc_SparseMatchInterpolator_delete(IntPtr nativeObj);

    }
}
