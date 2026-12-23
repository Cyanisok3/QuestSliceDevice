
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.FeaturesModule
{
    public partial class ALIKED_Params : DisposableOpenCVObject
    {

        //
        // C++: Size ALIKED_Params::inputSize
        //

        public Vec2d get_inputSizeAsVec2d()
        {
            ThrowIfDisposed();

            double[] tmpArray = new double[2];
            features_ALIKED_1Params_get_1inputSize_10(_nativeObj, tmpArray);
            Vec2d retVal = new Vec2d(tmpArray[0], tmpArray[1]);

            return retVal;
        }

        //
        // C++: void ALIKED_Params::inputSize
        //

        public void set_inputSize(in Vec2d inputSize)
        {
            ThrowIfDisposed();

            features_ALIKED_1Params_set_1inputSize_10(_nativeObj, inputSize.Item1, inputSize.Item2);

        }
    }
}
