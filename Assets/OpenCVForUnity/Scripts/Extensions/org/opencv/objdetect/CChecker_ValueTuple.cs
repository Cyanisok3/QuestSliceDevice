
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
#if !UNITY_WSA_10_0
using OpenCVForUnity.DnnModule;
#endif
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.ObjdetectModule
{
    public partial class CChecker : Algorithm
    {

        //
        // C++:  void cv::mcc::CChecker::setCenter(Point2f _center)
        //

        public void setCenter(in (double x, double y) _center)
        {
            ThrowIfDisposed();

            objdetect_CChecker_setCenter_10(_nativeObj, _center.x, _center.y);

        }

        //
        // C++:  Point2f cv::mcc::CChecker::getCenter()
        //

        public (double x, double y) getCenterAsValueTuple()
        {
            ThrowIfDisposed();

            double[] tmpArray = new double[2];
            objdetect_CChecker_getCenter_10(_nativeObj, tmpArray);
            (double x, double y) retVal = (tmpArray[0], tmpArray[1]);

            return retVal;
        }
    }
}
