
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.PhotoModule
{
    public partial class AlignMTB : AlignExposures
    {

        //
        // C++:  Point cv::AlignMTB::calculateShift(Mat img0, Mat img1)
        //

        /// <summary>
        ///  Calculates shift between two images, i. e. how to shift the second image to correspond it with the
        ///      first.
        /// </summary>
        /// <param name="img0">
        /// first image
        /// </param>
        /// <param name="img1">
        /// second image
        /// </param>
        public Vec2d calculateShiftAsVec2d(Mat img0, Mat img1)
        {
            ThrowIfDisposed();
            img0?.ThrowIfDisposed();
            img1?.ThrowIfDisposed();

            double[] tmpArray = new double[2];
            photo_AlignMTB_calculateShift_10(_nativeObj, img0._nativeObj, img1._nativeObj, tmpArray);
            Vec2d retVal = new Vec2d(tmpArray[0], tmpArray[1]);

            return retVal;
        }

        //
        // C++:  void cv::AlignMTB::shiftMat(Mat src, Mat& dst, Point shift)
        //

        /// <summary>
        ///  Helper function, that shift Mat filling new regions with zeros.
        /// </summary>
        /// <param name="src">
        /// input image
        /// </param>
        /// <param name="dst">
        /// result image
        /// </param>
        /// <param name="shift">
        /// shift value
        /// </param>
        public void shiftMat(Mat src, Mat dst, in Vec2d shift)
        {
            ThrowIfDisposed();
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            photo_AlignMTB_shiftMat_10(_nativeObj, src._nativeObj, dst._nativeObj, shift.Item1, shift.Item2);

        }
    }
}
