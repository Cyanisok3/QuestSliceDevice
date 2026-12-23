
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
    public partial class CirclesGridFinderParameters : DisposableOpenCVObject
    {

        //
        // C++: Size2f CirclesGridFinderParameters::densityNeighborhoodSize
        //

        public Vec2d get_densityNeighborhoodSizeAsVec2d()
        {
            ThrowIfDisposed();

            double[] tmpArray = new double[2];
            objdetect_CirclesGridFinderParameters_get_1densityNeighborhoodSize_10(_nativeObj, tmpArray);
            Vec2d retVal = new Vec2d(tmpArray[0], tmpArray[1]);

            return retVal;
        }

        //
        // C++: void CirclesGridFinderParameters::densityNeighborhoodSize
        //

        public void set_densityNeighborhoodSize(in Vec2d densityNeighborhoodSize)
        {
            ThrowIfDisposed();

            objdetect_CirclesGridFinderParameters_set_1densityNeighborhoodSize_10(_nativeObj, densityNeighborhoodSize.Item1, densityNeighborhoodSize.Item2);

        }
    }
}
