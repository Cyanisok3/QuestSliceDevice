
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.StereoModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.XimgprocModule
{

    // C++: class DisparityFilter
    /// <summary>
    ///  Main interface for all disparity map filters.
    /// </summary>
    public partial class DisparityFilter : Algorithm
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
                        ximgproc_DisparityFilter_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal DisparityFilter(IntPtr addr) : base(addr)
        {

        }

        // internal usage only
        public static new DisparityFilter __fromPtr__(IntPtr addr)
        {
            return new DisparityFilter(addr);
        }

        //
        // C++:  void cv::ximgproc::DisparityFilter::filter(Mat disparity_map_left, Mat left_view, Mat& filtered_disparity_map, Mat disparity_map_right = Mat(), Rect ROI = Rect(), Mat right_view = Mat())
        //

        /// <summary>
        ///  Apply filtering to the disparity map.
        /// </summary>
        /// <param name="disparity_map_left">
        /// disparity map of the left view, 1 channel, CV_16S type. Implicitly assumes that disparity
        ///      values are scaled by 16 (one-pixel disparity corresponds to the value of 16 in the disparity map). Disparity map
        ///      can have any resolution, it will be automatically resized to fit left_view resolution.
        /// </param>
        /// <param name="left_view">
        /// left view of the original stereo-pair to guide the filtering process, 8-bit single-channel
        ///      or three-channel image.
        /// </param>
        /// <param name="filtered_disparity_map">
        /// output disparity map, single-channel CV_16S type,
        ///      with disparity values scaled by 16.
        /// </param>
        /// <param name="disparity_map_right">
        /// optional argument, some implementations might also use the disparity map
        ///      of the right view to compute confidence maps. If provided, it must be a single-channel CV_16S matrix.
        ///      Disparity values are expected to be scaled by 16 (one-pixel disparity corresponds to the value of 16).
        /// </param>
        /// <param name="ROI">
        /// region of the disparity map to filter. Optional, usually it should be set automatically.
        /// </param>
        /// <param name="right_view">
        /// optional argument, some implementations might also use the right view of the original
        ///      stereo-pair.
        /// </param>
        public void filter(Mat disparity_map_left, Mat left_view, Mat filtered_disparity_map, Mat disparity_map_right, Rect ROI, Mat right_view)
        {
            ThrowIfDisposed();
            disparity_map_left?.ThrowIfDisposed();
            left_view?.ThrowIfDisposed();
            filtered_disparity_map?.ThrowIfDisposed();
            disparity_map_right?.ThrowIfDisposed();
            right_view?.ThrowIfDisposed();

            ximgproc_DisparityFilter_filter_10(_nativeObj, disparity_map_left._nativeObj, left_view._nativeObj, filtered_disparity_map._nativeObj, disparity_map_right._nativeObj, ROI.x, ROI.y, ROI.width, ROI.height, right_view._nativeObj);

        }

        /// <summary>
        ///  Apply filtering to the disparity map.
        /// </summary>
        /// <param name="disparity_map_left">
        /// disparity map of the left view, 1 channel, CV_16S type. Implicitly assumes that disparity
        ///      values are scaled by 16 (one-pixel disparity corresponds to the value of 16 in the disparity map). Disparity map
        ///      can have any resolution, it will be automatically resized to fit left_view resolution.
        /// </param>
        /// <param name="left_view">
        /// left view of the original stereo-pair to guide the filtering process, 8-bit single-channel
        ///      or three-channel image.
        /// </param>
        /// <param name="filtered_disparity_map">
        /// output disparity map, single-channel CV_16S type,
        ///      with disparity values scaled by 16.
        /// </param>
        /// <param name="disparity_map_right">
        /// optional argument, some implementations might also use the disparity map
        ///      of the right view to compute confidence maps. If provided, it must be a single-channel CV_16S matrix.
        ///      Disparity values are expected to be scaled by 16 (one-pixel disparity corresponds to the value of 16).
        /// </param>
        /// <param name="ROI">
        /// region of the disparity map to filter. Optional, usually it should be set automatically.
        /// </param>
        /// <param name="right_view">
        /// optional argument, some implementations might also use the right view of the original
        ///      stereo-pair.
        /// </param>
        public void filter(Mat disparity_map_left, Mat left_view, Mat filtered_disparity_map, Mat disparity_map_right, Rect ROI)
        {
            ThrowIfDisposed();
            disparity_map_left?.ThrowIfDisposed();
            left_view?.ThrowIfDisposed();
            filtered_disparity_map?.ThrowIfDisposed();
            disparity_map_right?.ThrowIfDisposed();

            ximgproc_DisparityFilter_filter_11(_nativeObj, disparity_map_left._nativeObj, left_view._nativeObj, filtered_disparity_map._nativeObj, disparity_map_right._nativeObj, ROI.x, ROI.y, ROI.width, ROI.height);

        }

        /// <summary>
        ///  Apply filtering to the disparity map.
        /// </summary>
        /// <param name="disparity_map_left">
        /// disparity map of the left view, 1 channel, CV_16S type. Implicitly assumes that disparity
        ///      values are scaled by 16 (one-pixel disparity corresponds to the value of 16 in the disparity map). Disparity map
        ///      can have any resolution, it will be automatically resized to fit left_view resolution.
        /// </param>
        /// <param name="left_view">
        /// left view of the original stereo-pair to guide the filtering process, 8-bit single-channel
        ///      or three-channel image.
        /// </param>
        /// <param name="filtered_disparity_map">
        /// output disparity map, single-channel CV_16S type,
        ///      with disparity values scaled by 16.
        /// </param>
        /// <param name="disparity_map_right">
        /// optional argument, some implementations might also use the disparity map
        ///      of the right view to compute confidence maps. If provided, it must be a single-channel CV_16S matrix.
        ///      Disparity values are expected to be scaled by 16 (one-pixel disparity corresponds to the value of 16).
        /// </param>
        /// <param name="ROI">
        /// region of the disparity map to filter. Optional, usually it should be set automatically.
        /// </param>
        /// <param name="right_view">
        /// optional argument, some implementations might also use the right view of the original
        ///      stereo-pair.
        /// </param>
        public void filter(Mat disparity_map_left, Mat left_view, Mat filtered_disparity_map, Mat disparity_map_right)
        {
            ThrowIfDisposed();
            disparity_map_left?.ThrowIfDisposed();
            left_view?.ThrowIfDisposed();
            filtered_disparity_map?.ThrowIfDisposed();
            disparity_map_right?.ThrowIfDisposed();

            ximgproc_DisparityFilter_filter_12(_nativeObj, disparity_map_left._nativeObj, left_view._nativeObj, filtered_disparity_map._nativeObj, disparity_map_right._nativeObj);

        }

        /// <summary>
        ///  Apply filtering to the disparity map.
        /// </summary>
        /// <param name="disparity_map_left">
        /// disparity map of the left view, 1 channel, CV_16S type. Implicitly assumes that disparity
        ///      values are scaled by 16 (one-pixel disparity corresponds to the value of 16 in the disparity map). Disparity map
        ///      can have any resolution, it will be automatically resized to fit left_view resolution.
        /// </param>
        /// <param name="left_view">
        /// left view of the original stereo-pair to guide the filtering process, 8-bit single-channel
        ///      or three-channel image.
        /// </param>
        /// <param name="filtered_disparity_map">
        /// output disparity map, single-channel CV_16S type,
        ///      with disparity values scaled by 16.
        /// </param>
        /// <param name="disparity_map_right">
        /// optional argument, some implementations might also use the disparity map
        ///      of the right view to compute confidence maps. If provided, it must be a single-channel CV_16S matrix.
        ///      Disparity values are expected to be scaled by 16 (one-pixel disparity corresponds to the value of 16).
        /// </param>
        /// <param name="ROI">
        /// region of the disparity map to filter. Optional, usually it should be set automatically.
        /// </param>
        /// <param name="right_view">
        /// optional argument, some implementations might also use the right view of the original
        ///      stereo-pair.
        /// </param>
        public void filter(Mat disparity_map_left, Mat left_view, Mat filtered_disparity_map)
        {
            ThrowIfDisposed();
            disparity_map_left?.ThrowIfDisposed();
            left_view?.ThrowIfDisposed();
            filtered_disparity_map?.ThrowIfDisposed();

            ximgproc_DisparityFilter_filter_13(_nativeObj, disparity_map_left._nativeObj, left_view._nativeObj, filtered_disparity_map._nativeObj);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:  void cv::ximgproc::DisparityFilter::filter(Mat disparity_map_left, Mat left_view, Mat& filtered_disparity_map, Mat disparity_map_right = Mat(), Rect ROI = Rect(), Mat right_view = Mat())
        [DllImport(LIBNAME)]
        private static extern void ximgproc_DisparityFilter_filter_10(IntPtr nativeObj, IntPtr disparity_map_left_nativeObj, IntPtr left_view_nativeObj, IntPtr filtered_disparity_map_nativeObj, IntPtr disparity_map_right_nativeObj, int ROI_x, int ROI_y, int ROI_width, int ROI_height, IntPtr right_view_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void ximgproc_DisparityFilter_filter_11(IntPtr nativeObj, IntPtr disparity_map_left_nativeObj, IntPtr left_view_nativeObj, IntPtr filtered_disparity_map_nativeObj, IntPtr disparity_map_right_nativeObj, int ROI_x, int ROI_y, int ROI_width, int ROI_height);
        [DllImport(LIBNAME)]
        private static extern void ximgproc_DisparityFilter_filter_12(IntPtr nativeObj, IntPtr disparity_map_left_nativeObj, IntPtr left_view_nativeObj, IntPtr filtered_disparity_map_nativeObj, IntPtr disparity_map_right_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void ximgproc_DisparityFilter_filter_13(IntPtr nativeObj, IntPtr disparity_map_left_nativeObj, IntPtr left_view_nativeObj, IntPtr filtered_disparity_map_nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void ximgproc_DisparityFilter_delete(IntPtr nativeObj);

    }
}
