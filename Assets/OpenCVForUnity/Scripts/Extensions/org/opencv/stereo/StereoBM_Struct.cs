
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.StereoModule
{
    public partial class StereoBM : StereoMatcher
    {

        //
        // C++:  Rect cv::StereoBM::getROI1()
        //

        public Vec4i getROI1AsVec4i()
        {
            ThrowIfDisposed();

            double[] tmpArray = new double[4];
            stereo_StereoBM_getROI1_10(_nativeObj, tmpArray);
            Vec4i retVal = new Vec4i((int)tmpArray[0], (int)tmpArray[1], (int)tmpArray[2], (int)tmpArray[3]);

            return retVal;
        }

        //
        // C++:  void cv::StereoBM::setROI1(Rect roi1)
        //

        public void setROI1(in Vec4i roi1)
        {
            ThrowIfDisposed();

            stereo_StereoBM_setROI1_10(_nativeObj, roi1.Item1, roi1.Item2, roi1.Item3, roi1.Item4);

        }

        //
        // C++:  Rect cv::StereoBM::getROI2()
        //

        public Vec4i getROI2AsVec4i()
        {
            ThrowIfDisposed();

            double[] tmpArray = new double[4];
            stereo_StereoBM_getROI2_10(_nativeObj, tmpArray);
            Vec4i retVal = new Vec4i((int)tmpArray[0], (int)tmpArray[1], (int)tmpArray[2], (int)tmpArray[3]);

            return retVal;
        }

        //
        // C++:  void cv::StereoBM::setROI2(Rect roi2)
        //

        public void setROI2(in Vec4i roi2)
        {
            ThrowIfDisposed();

            stereo_StereoBM_setROI2_10(_nativeObj, roi2.Item1, roi2.Item2, roi2.Item3, roi2.Item4);

        }
    }
}
