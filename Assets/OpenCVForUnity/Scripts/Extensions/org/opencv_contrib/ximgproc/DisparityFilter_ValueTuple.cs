
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.StereoModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.XimgprocModule
{
    public partial class DisparityFilter : Algorithm
    {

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
        public void filter(Mat disparity_map_left, Mat left_view, Mat filtered_disparity_map, Mat disparity_map_right, in (int x, int y, int width, int height) ROI, Mat right_view)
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
        public void filter(Mat disparity_map_left, Mat left_view, Mat filtered_disparity_map, Mat disparity_map_right, in (int x, int y, int width, int height) ROI)
        {
            ThrowIfDisposed();
            disparity_map_left?.ThrowIfDisposed();
            left_view?.ThrowIfDisposed();
            filtered_disparity_map?.ThrowIfDisposed();
            disparity_map_right?.ThrowIfDisposed();

            ximgproc_DisparityFilter_filter_11(_nativeObj, disparity_map_left._nativeObj, left_view._nativeObj, filtered_disparity_map._nativeObj, disparity_map_right._nativeObj, ROI.x, ROI.y, ROI.width, ROI.height);

        }
    }
}
