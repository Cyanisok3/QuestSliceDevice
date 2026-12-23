
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.XobjdetectModule
{
    // C++: class Xobjdetect

    public class Xobjdetect
    {

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CASCADE_DO_CANNY_PRUNING = 1;

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CASCADE_SCALE_IMAGE = 2;

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CASCADE_FIND_BIGGEST_OBJECT = 4;

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CASCADE_DO_ROUGH_SEARCH = 8;

        /// <summary>
        /// C++: enum ObjectStatus (cv.DetectionBasedTracker.ObjectStatus)
        /// </summary>
        public const int DetectionBasedTracker_DETECTED_NOT_SHOWN_YET = 0;

        /// <summary>
        /// C++: enum ObjectStatus (cv.DetectionBasedTracker.ObjectStatus)
        /// </summary>
        public const int DetectionBasedTracker_DETECTED = 1;

        /// <summary>
        /// C++: enum ObjectStatus (cv.DetectionBasedTracker.ObjectStatus)
        /// </summary>
        public const int DetectionBasedTracker_DETECTED_TEMPORARY_LOST = 2;

        /// <summary>
        /// C++: enum ObjectStatus (cv.DetectionBasedTracker.ObjectStatus)
        /// </summary>
        public const int DetectionBasedTracker_WRONG_OBJECT = 3;

        //
        // C++:  void cv::groupRectangles(vector_Rect& rectList, vector_int& weights, int groupThreshold, double eps = 0.2)
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static void groupRectangles(MatOfRect rectList, MatOfInt weights, int groupThreshold, double eps)
        {
            rectList?.ThrowIfDisposed();
            weights?.ThrowIfDisposed();
            Mat rectList_mat = rectList;
            Mat weights_mat = weights;
            xobjdetect_Xobjdetect_groupRectangles_10(rectList_mat._nativeObj, weights_mat._nativeObj, groupThreshold, eps);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static void groupRectangles(MatOfRect rectList, MatOfInt weights, int groupThreshold)
        {
            rectList?.ThrowIfDisposed();
            weights?.ThrowIfDisposed();
            Mat rectList_mat = rectList;
            Mat weights_mat = weights;
            xobjdetect_Xobjdetect_groupRectangles_11(rectList_mat._nativeObj, weights_mat._nativeObj, groupThreshold);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:  void cv::groupRectangles(vector_Rect& rectList, vector_int& weights, int groupThreshold, double eps = 0.2)
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_Xobjdetect_groupRectangles_10(IntPtr rectList_mat_nativeObj, IntPtr weights_mat_nativeObj, int groupThreshold, double eps);
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_Xobjdetect_groupRectangles_11(IntPtr rectList_mat_nativeObj, IntPtr weights_mat_nativeObj, int groupThreshold);

    }
}
