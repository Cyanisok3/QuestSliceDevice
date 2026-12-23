
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
#if !UNITY_WSA_10_0
using OpenCVForUnity.DnnModule;
#endif
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.VideoModule
{
    public partial class ECCParameters : DisposableOpenCVObject
    {

        //
        // C++: TermCriteria ECCParameters::criteria
        //

        public Vec3d get_criteriaAsVec3d()
        {
            ThrowIfDisposed();

            double[] tmpArray = new double[3];
            video_ECCParameters_get_1criteria_10(_nativeObj, tmpArray);
            Vec3d retVal = new Vec3d(tmpArray[0], tmpArray[1], tmpArray[2]);

            return retVal;
        }

        //
        // C++: void ECCParameters::criteria
        //

        public void set_criteria(in Vec3d criteria)
        {
            ThrowIfDisposed();

            video_ECCParameters_set_1criteria_10(_nativeObj, (int)criteria.Item1, (int)criteria.Item2, criteria.Item3);

        }
    }
}
