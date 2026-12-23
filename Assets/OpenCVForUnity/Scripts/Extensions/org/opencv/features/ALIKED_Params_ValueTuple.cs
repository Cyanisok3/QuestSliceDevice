
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.FeaturesModule
{
    public partial class ALIKED_Params : DisposableOpenCVObject
    {

        //
        // C++: Size ALIKED_Params::inputSize
        //

        public (double width, double height) get_inputSizeAsValueTuple()
        {
            ThrowIfDisposed();

            double[] tmpArray = new double[2];
            features_ALIKED_1Params_get_1inputSize_10(_nativeObj, tmpArray);
            (double width, double height) retVal = (tmpArray[0], tmpArray[1]);

            return retVal;
        }

        //
        // C++: void ALIKED_Params::inputSize
        //

        public void set_inputSize(in (double width, double height) inputSize)
        {
            ThrowIfDisposed();

            features_ALIKED_1Params_set_1inputSize_10(_nativeObj, inputSize.width, inputSize.height);

        }
    }
}
