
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
    public partial class CirclesGridFinderParameters : DisposableOpenCVObject
    {

        //
        // C++: Size2f CirclesGridFinderParameters::densityNeighborhoodSize
        //

        public (double width, double height) get_densityNeighborhoodSizeAsValueTuple()
        {
            ThrowIfDisposed();

            double[] tmpArray = new double[2];
            objdetect_CirclesGridFinderParameters_get_1densityNeighborhoodSize_10(_nativeObj, tmpArray);
            (double width, double height) retVal = (tmpArray[0], tmpArray[1]);

            return retVal;
        }

        //
        // C++: void CirclesGridFinderParameters::densityNeighborhoodSize
        //

        public void set_densityNeighborhoodSize(in (double width, double height) densityNeighborhoodSize)
        {
            ThrowIfDisposed();

            objdetect_CirclesGridFinderParameters_set_1densityNeighborhoodSize_10(_nativeObj, densityNeighborhoodSize.width, densityNeighborhoodSize.height);

        }
    }
}
