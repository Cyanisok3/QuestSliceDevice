
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
#if !UNITY_WSA_10_0
using OpenCVForUnity.DnnModule;
#endif
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.VideoModule
{
    public partial class ECCParameters : DisposableOpenCVObject
    {

        //
        // C++: TermCriteria ECCParameters::criteria
        //

        public (double type, double maxCount, double epsilon) get_criteriaAsValueTuple()
        {
            ThrowIfDisposed();

            double[] tmpArray = new double[3];
            video_ECCParameters_get_1criteria_10(_nativeObj, tmpArray);
            (double type, double maxCount, double epsilon) retVal = (tmpArray[0], tmpArray[1], tmpArray[2]);

            return retVal;
        }

        //
        // C++: void ECCParameters::criteria
        //

        public void set_criteria(in (double type, double maxCount, double epsilon) criteria)
        {
            ThrowIfDisposed();

            video_ECCParameters_set_1criteria_10(_nativeObj, (int)criteria.type, (int)criteria.maxCount, criteria.epsilon);

        }
    }
}
