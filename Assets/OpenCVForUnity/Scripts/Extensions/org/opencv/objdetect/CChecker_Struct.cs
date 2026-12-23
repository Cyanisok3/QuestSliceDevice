
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
#if !UNITY_WSA_10_0
using OpenCVForUnity.DnnModule;
#endif
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.ObjdetectModule
{
    public partial class CChecker : Algorithm
    {

        //
        // C++:  void cv::mcc::CChecker::setCenter(Point2f _center)
        //

        public void setCenter(in Vec2d _center)
        {
            ThrowIfDisposed();

            objdetect_CChecker_setCenter_10(_nativeObj, _center.Item1, _center.Item2);

        }

        //
        // C++:  Point2f cv::mcc::CChecker::getCenter()
        //

        public Vec2d getCenterAsVec2d()
        {
            ThrowIfDisposed();

            double[] tmpArray = new double[2];
            objdetect_CChecker_getCenter_10(_nativeObj, tmpArray);
            Vec2d retVal = new Vec2d(tmpArray[0], tmpArray[1]);

            return retVal;
        }
    }
}
