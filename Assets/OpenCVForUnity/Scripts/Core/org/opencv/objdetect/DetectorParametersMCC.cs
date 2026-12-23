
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
    // C++: class DetectorParametersMCC
    /// <summary>
    ///  struct DetectorParametersMCC is used by CCheckerDetector
    /// </summary>
    public class DetectorParametersMCC : DisposableOpenCVObject
    {

        protected override void Dispose(bool disposing)
        {

            try
            {
                if (disposing)
                {
                }
                if (IsEnabledDispose)
                {
                    if (_nativeObj != IntPtr.Zero)
                    {
                        objdetect_DetectorParametersMCC_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal DetectorParametersMCC(IntPtr addr) : base(addr)
        {

        }

        public IntPtr getNativeObjAddr()
        {
            return _nativeObj;
        }

        // internal usage only
        public static DetectorParametersMCC __fromPtr__(IntPtr addr)
        {
            return new DetectorParametersMCC(addr);
        }

        //
        // C++:   cv::mcc::DetectorParametersMCC::DetectorParametersMCC()
        //

        public DetectorParametersMCC()
        {

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(objdetect_DetectorParametersMCC_DetectorParametersMCC_10());

        }

        //
        // C++: int DetectorParametersMCC::adaptiveThreshWinSizeMin
        //

        public int get_adaptiveThreshWinSizeMin()
        {
            ThrowIfDisposed();

            return objdetect_DetectorParametersMCC_get_1adaptiveThreshWinSizeMin_10(_nativeObj);

        }

        //
        // C++: void DetectorParametersMCC::adaptiveThreshWinSizeMin
        //

        public void set_adaptiveThreshWinSizeMin(int adaptiveThreshWinSizeMin)
        {
            ThrowIfDisposed();

            objdetect_DetectorParametersMCC_set_1adaptiveThreshWinSizeMin_10(_nativeObj, adaptiveThreshWinSizeMin);

        }

        //
        // C++: int DetectorParametersMCC::adaptiveThreshWinSizeMax
        //

        public int get_adaptiveThreshWinSizeMax()
        {
            ThrowIfDisposed();

            return objdetect_DetectorParametersMCC_get_1adaptiveThreshWinSizeMax_10(_nativeObj);

        }

        //
        // C++: void DetectorParametersMCC::adaptiveThreshWinSizeMax
        //

        public void set_adaptiveThreshWinSizeMax(int adaptiveThreshWinSizeMax)
        {
            ThrowIfDisposed();

            objdetect_DetectorParametersMCC_set_1adaptiveThreshWinSizeMax_10(_nativeObj, adaptiveThreshWinSizeMax);

        }

        //
        // C++: int DetectorParametersMCC::adaptiveThreshWinSizeStep
        //

        public int get_adaptiveThreshWinSizeStep()
        {
            ThrowIfDisposed();

            return objdetect_DetectorParametersMCC_get_1adaptiveThreshWinSizeStep_10(_nativeObj);

        }

        //
        // C++: void DetectorParametersMCC::adaptiveThreshWinSizeStep
        //

        public void set_adaptiveThreshWinSizeStep(int adaptiveThreshWinSizeStep)
        {
            ThrowIfDisposed();

            objdetect_DetectorParametersMCC_set_1adaptiveThreshWinSizeStep_10(_nativeObj, adaptiveThreshWinSizeStep);

        }

        //
        // C++: double DetectorParametersMCC::adaptiveThreshConstant
        //

        public double get_adaptiveThreshConstant()
        {
            ThrowIfDisposed();

            return objdetect_DetectorParametersMCC_get_1adaptiveThreshConstant_10(_nativeObj);

        }

        //
        // C++: void DetectorParametersMCC::adaptiveThreshConstant
        //

        public void set_adaptiveThreshConstant(double adaptiveThreshConstant)
        {
            ThrowIfDisposed();

            objdetect_DetectorParametersMCC_set_1adaptiveThreshConstant_10(_nativeObj, adaptiveThreshConstant);

        }

        //
        // C++: double DetectorParametersMCC::minContoursAreaRate
        //

        public double get_minContoursAreaRate()
        {
            ThrowIfDisposed();

            return objdetect_DetectorParametersMCC_get_1minContoursAreaRate_10(_nativeObj);

        }

        //
        // C++: void DetectorParametersMCC::minContoursAreaRate
        //

        public void set_minContoursAreaRate(double minContoursAreaRate)
        {
            ThrowIfDisposed();

            objdetect_DetectorParametersMCC_set_1minContoursAreaRate_10(_nativeObj, minContoursAreaRate);

        }

        //
        // C++: double DetectorParametersMCC::minContoursArea
        //

        public double get_minContoursArea()
        {
            ThrowIfDisposed();

            return objdetect_DetectorParametersMCC_get_1minContoursArea_10(_nativeObj);

        }

        //
        // C++: void DetectorParametersMCC::minContoursArea
        //

        public void set_minContoursArea(double minContoursArea)
        {
            ThrowIfDisposed();

            objdetect_DetectorParametersMCC_set_1minContoursArea_10(_nativeObj, minContoursArea);

        }

        //
        // C++: double DetectorParametersMCC::confidenceThreshold
        //

        public double get_confidenceThreshold()
        {
            ThrowIfDisposed();

            return objdetect_DetectorParametersMCC_get_1confidenceThreshold_10(_nativeObj);

        }

        //
        // C++: void DetectorParametersMCC::confidenceThreshold
        //

        public void set_confidenceThreshold(double confidenceThreshold)
        {
            ThrowIfDisposed();

            objdetect_DetectorParametersMCC_set_1confidenceThreshold_10(_nativeObj, confidenceThreshold);

        }

        //
        // C++: double DetectorParametersMCC::minContourSolidity
        //

        public double get_minContourSolidity()
        {
            ThrowIfDisposed();

            return objdetect_DetectorParametersMCC_get_1minContourSolidity_10(_nativeObj);

        }

        //
        // C++: void DetectorParametersMCC::minContourSolidity
        //

        public void set_minContourSolidity(double minContourSolidity)
        {
            ThrowIfDisposed();

            objdetect_DetectorParametersMCC_set_1minContourSolidity_10(_nativeObj, minContourSolidity);

        }

        //
        // C++: double DetectorParametersMCC::findCandidatesApproxPolyDPEpsMultiplier
        //

        public double get_findCandidatesApproxPolyDPEpsMultiplier()
        {
            ThrowIfDisposed();

            return objdetect_DetectorParametersMCC_get_1findCandidatesApproxPolyDPEpsMultiplier_10(_nativeObj);

        }

        //
        // C++: void DetectorParametersMCC::findCandidatesApproxPolyDPEpsMultiplier
        //

        public void set_findCandidatesApproxPolyDPEpsMultiplier(double findCandidatesApproxPolyDPEpsMultiplier)
        {
            ThrowIfDisposed();

            objdetect_DetectorParametersMCC_set_1findCandidatesApproxPolyDPEpsMultiplier_10(_nativeObj, findCandidatesApproxPolyDPEpsMultiplier);

        }

        //
        // C++: int DetectorParametersMCC::borderWidth
        //

        public int get_borderWidth()
        {
            ThrowIfDisposed();

            return objdetect_DetectorParametersMCC_get_1borderWidth_10(_nativeObj);

        }

        //
        // C++: void DetectorParametersMCC::borderWidth
        //

        public void set_borderWidth(int borderWidth)
        {
            ThrowIfDisposed();

            objdetect_DetectorParametersMCC_set_1borderWidth_10(_nativeObj, borderWidth);

        }

        //
        // C++: float DetectorParametersMCC::B0factor
        //

        public float get_B0factor()
        {
            ThrowIfDisposed();

            return objdetect_DetectorParametersMCC_get_1B0factor_10(_nativeObj);

        }

        //
        // C++: void DetectorParametersMCC::B0factor
        //

        public void set_B0factor(float B0factor)
        {
            ThrowIfDisposed();

            objdetect_DetectorParametersMCC_set_1B0factor_10(_nativeObj, B0factor);

        }

        //
        // C++: float DetectorParametersMCC::maxError
        //

        public float get_maxError()
        {
            ThrowIfDisposed();

            return objdetect_DetectorParametersMCC_get_1maxError_10(_nativeObj);

        }

        //
        // C++: void DetectorParametersMCC::maxError
        //

        public void set_maxError(float maxError)
        {
            ThrowIfDisposed();

            objdetect_DetectorParametersMCC_set_1maxError_10(_nativeObj, maxError);

        }

        //
        // C++: int DetectorParametersMCC::minContourPointsAllowed
        //

        public int get_minContourPointsAllowed()
        {
            ThrowIfDisposed();

            return objdetect_DetectorParametersMCC_get_1minContourPointsAllowed_10(_nativeObj);

        }

        //
        // C++: void DetectorParametersMCC::minContourPointsAllowed
        //

        public void set_minContourPointsAllowed(int minContourPointsAllowed)
        {
            ThrowIfDisposed();

            objdetect_DetectorParametersMCC_set_1minContourPointsAllowed_10(_nativeObj, minContourPointsAllowed);

        }

        //
        // C++: int DetectorParametersMCC::minContourLengthAllowed
        //

        public int get_minContourLengthAllowed()
        {
            ThrowIfDisposed();

            return objdetect_DetectorParametersMCC_get_1minContourLengthAllowed_10(_nativeObj);

        }

        //
        // C++: void DetectorParametersMCC::minContourLengthAllowed
        //

        public void set_minContourLengthAllowed(int minContourLengthAllowed)
        {
            ThrowIfDisposed();

            objdetect_DetectorParametersMCC_set_1minContourLengthAllowed_10(_nativeObj, minContourLengthAllowed);

        }

        //
        // C++: int DetectorParametersMCC::minInterContourDistance
        //

        public int get_minInterContourDistance()
        {
            ThrowIfDisposed();

            return objdetect_DetectorParametersMCC_get_1minInterContourDistance_10(_nativeObj);

        }

        //
        // C++: void DetectorParametersMCC::minInterContourDistance
        //

        public void set_minInterContourDistance(int minInterContourDistance)
        {
            ThrowIfDisposed();

            objdetect_DetectorParametersMCC_set_1minInterContourDistance_10(_nativeObj, minInterContourDistance);

        }

        //
        // C++: int DetectorParametersMCC::minInterCheckerDistance
        //

        public int get_minInterCheckerDistance()
        {
            ThrowIfDisposed();

            return objdetect_DetectorParametersMCC_get_1minInterCheckerDistance_10(_nativeObj);

        }

        //
        // C++: void DetectorParametersMCC::minInterCheckerDistance
        //

        public void set_minInterCheckerDistance(int minInterCheckerDistance)
        {
            ThrowIfDisposed();

            objdetect_DetectorParametersMCC_set_1minInterCheckerDistance_10(_nativeObj, minInterCheckerDistance);

        }

        //
        // C++: int DetectorParametersMCC::minImageSize
        //

        public int get_minImageSize()
        {
            ThrowIfDisposed();

            return objdetect_DetectorParametersMCC_get_1minImageSize_10(_nativeObj);

        }

        //
        // C++: void DetectorParametersMCC::minImageSize
        //

        public void set_minImageSize(int minImageSize)
        {
            ThrowIfDisposed();

            objdetect_DetectorParametersMCC_set_1minImageSize_10(_nativeObj, minImageSize);

        }

        //
        // C++: int DetectorParametersMCC::minGroupSize
        //

        public int get_minGroupSize()
        {
            ThrowIfDisposed();

            return objdetect_DetectorParametersMCC_get_1minGroupSize_10(_nativeObj);

        }

        //
        // C++: void DetectorParametersMCC::minGroupSize
        //

        public void set_minGroupSize(int minGroupSize)
        {
            ThrowIfDisposed();

            objdetect_DetectorParametersMCC_set_1minGroupSize_10(_nativeObj, minGroupSize);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:   cv::mcc::DetectorParametersMCC::DetectorParametersMCC()
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_DetectorParametersMCC_DetectorParametersMCC_10();

        // C++: int DetectorParametersMCC::adaptiveThreshWinSizeMin
        [DllImport(LIBNAME)]
        private static extern int objdetect_DetectorParametersMCC_get_1adaptiveThreshWinSizeMin_10(IntPtr nativeObj);

        // C++: void DetectorParametersMCC::adaptiveThreshWinSizeMin
        [DllImport(LIBNAME)]
        private static extern void objdetect_DetectorParametersMCC_set_1adaptiveThreshWinSizeMin_10(IntPtr nativeObj, int adaptiveThreshWinSizeMin);

        // C++: int DetectorParametersMCC::adaptiveThreshWinSizeMax
        [DllImport(LIBNAME)]
        private static extern int objdetect_DetectorParametersMCC_get_1adaptiveThreshWinSizeMax_10(IntPtr nativeObj);

        // C++: void DetectorParametersMCC::adaptiveThreshWinSizeMax
        [DllImport(LIBNAME)]
        private static extern void objdetect_DetectorParametersMCC_set_1adaptiveThreshWinSizeMax_10(IntPtr nativeObj, int adaptiveThreshWinSizeMax);

        // C++: int DetectorParametersMCC::adaptiveThreshWinSizeStep
        [DllImport(LIBNAME)]
        private static extern int objdetect_DetectorParametersMCC_get_1adaptiveThreshWinSizeStep_10(IntPtr nativeObj);

        // C++: void DetectorParametersMCC::adaptiveThreshWinSizeStep
        [DllImport(LIBNAME)]
        private static extern void objdetect_DetectorParametersMCC_set_1adaptiveThreshWinSizeStep_10(IntPtr nativeObj, int adaptiveThreshWinSizeStep);

        // C++: double DetectorParametersMCC::adaptiveThreshConstant
        [DllImport(LIBNAME)]
        private static extern double objdetect_DetectorParametersMCC_get_1adaptiveThreshConstant_10(IntPtr nativeObj);

        // C++: void DetectorParametersMCC::adaptiveThreshConstant
        [DllImport(LIBNAME)]
        private static extern void objdetect_DetectorParametersMCC_set_1adaptiveThreshConstant_10(IntPtr nativeObj, double adaptiveThreshConstant);

        // C++: double DetectorParametersMCC::minContoursAreaRate
        [DllImport(LIBNAME)]
        private static extern double objdetect_DetectorParametersMCC_get_1minContoursAreaRate_10(IntPtr nativeObj);

        // C++: void DetectorParametersMCC::minContoursAreaRate
        [DllImport(LIBNAME)]
        private static extern void objdetect_DetectorParametersMCC_set_1minContoursAreaRate_10(IntPtr nativeObj, double minContoursAreaRate);

        // C++: double DetectorParametersMCC::minContoursArea
        [DllImport(LIBNAME)]
        private static extern double objdetect_DetectorParametersMCC_get_1minContoursArea_10(IntPtr nativeObj);

        // C++: void DetectorParametersMCC::minContoursArea
        [DllImport(LIBNAME)]
        private static extern void objdetect_DetectorParametersMCC_set_1minContoursArea_10(IntPtr nativeObj, double minContoursArea);

        // C++: double DetectorParametersMCC::confidenceThreshold
        [DllImport(LIBNAME)]
        private static extern double objdetect_DetectorParametersMCC_get_1confidenceThreshold_10(IntPtr nativeObj);

        // C++: void DetectorParametersMCC::confidenceThreshold
        [DllImport(LIBNAME)]
        private static extern void objdetect_DetectorParametersMCC_set_1confidenceThreshold_10(IntPtr nativeObj, double confidenceThreshold);

        // C++: double DetectorParametersMCC::minContourSolidity
        [DllImport(LIBNAME)]
        private static extern double objdetect_DetectorParametersMCC_get_1minContourSolidity_10(IntPtr nativeObj);

        // C++: void DetectorParametersMCC::minContourSolidity
        [DllImport(LIBNAME)]
        private static extern void objdetect_DetectorParametersMCC_set_1minContourSolidity_10(IntPtr nativeObj, double minContourSolidity);

        // C++: double DetectorParametersMCC::findCandidatesApproxPolyDPEpsMultiplier
        [DllImport(LIBNAME)]
        private static extern double objdetect_DetectorParametersMCC_get_1findCandidatesApproxPolyDPEpsMultiplier_10(IntPtr nativeObj);

        // C++: void DetectorParametersMCC::findCandidatesApproxPolyDPEpsMultiplier
        [DllImport(LIBNAME)]
        private static extern void objdetect_DetectorParametersMCC_set_1findCandidatesApproxPolyDPEpsMultiplier_10(IntPtr nativeObj, double findCandidatesApproxPolyDPEpsMultiplier);

        // C++: int DetectorParametersMCC::borderWidth
        [DllImport(LIBNAME)]
        private static extern int objdetect_DetectorParametersMCC_get_1borderWidth_10(IntPtr nativeObj);

        // C++: void DetectorParametersMCC::borderWidth
        [DllImport(LIBNAME)]
        private static extern void objdetect_DetectorParametersMCC_set_1borderWidth_10(IntPtr nativeObj, int borderWidth);

        // C++: float DetectorParametersMCC::B0factor
        [DllImport(LIBNAME)]
        private static extern float objdetect_DetectorParametersMCC_get_1B0factor_10(IntPtr nativeObj);

        // C++: void DetectorParametersMCC::B0factor
        [DllImport(LIBNAME)]
        private static extern void objdetect_DetectorParametersMCC_set_1B0factor_10(IntPtr nativeObj, float B0factor);

        // C++: float DetectorParametersMCC::maxError
        [DllImport(LIBNAME)]
        private static extern float objdetect_DetectorParametersMCC_get_1maxError_10(IntPtr nativeObj);

        // C++: void DetectorParametersMCC::maxError
        [DllImport(LIBNAME)]
        private static extern void objdetect_DetectorParametersMCC_set_1maxError_10(IntPtr nativeObj, float maxError);

        // C++: int DetectorParametersMCC::minContourPointsAllowed
        [DllImport(LIBNAME)]
        private static extern int objdetect_DetectorParametersMCC_get_1minContourPointsAllowed_10(IntPtr nativeObj);

        // C++: void DetectorParametersMCC::minContourPointsAllowed
        [DllImport(LIBNAME)]
        private static extern void objdetect_DetectorParametersMCC_set_1minContourPointsAllowed_10(IntPtr nativeObj, int minContourPointsAllowed);

        // C++: int DetectorParametersMCC::minContourLengthAllowed
        [DllImport(LIBNAME)]
        private static extern int objdetect_DetectorParametersMCC_get_1minContourLengthAllowed_10(IntPtr nativeObj);

        // C++: void DetectorParametersMCC::minContourLengthAllowed
        [DllImport(LIBNAME)]
        private static extern void objdetect_DetectorParametersMCC_set_1minContourLengthAllowed_10(IntPtr nativeObj, int minContourLengthAllowed);

        // C++: int DetectorParametersMCC::minInterContourDistance
        [DllImport(LIBNAME)]
        private static extern int objdetect_DetectorParametersMCC_get_1minInterContourDistance_10(IntPtr nativeObj);

        // C++: void DetectorParametersMCC::minInterContourDistance
        [DllImport(LIBNAME)]
        private static extern void objdetect_DetectorParametersMCC_set_1minInterContourDistance_10(IntPtr nativeObj, int minInterContourDistance);

        // C++: int DetectorParametersMCC::minInterCheckerDistance
        [DllImport(LIBNAME)]
        private static extern int objdetect_DetectorParametersMCC_get_1minInterCheckerDistance_10(IntPtr nativeObj);

        // C++: void DetectorParametersMCC::minInterCheckerDistance
        [DllImport(LIBNAME)]
        private static extern void objdetect_DetectorParametersMCC_set_1minInterCheckerDistance_10(IntPtr nativeObj, int minInterCheckerDistance);

        // C++: int DetectorParametersMCC::minImageSize
        [DllImport(LIBNAME)]
        private static extern int objdetect_DetectorParametersMCC_get_1minImageSize_10(IntPtr nativeObj);

        // C++: void DetectorParametersMCC::minImageSize
        [DllImport(LIBNAME)]
        private static extern void objdetect_DetectorParametersMCC_set_1minImageSize_10(IntPtr nativeObj, int minImageSize);

        // C++: int DetectorParametersMCC::minGroupSize
        [DllImport(LIBNAME)]
        private static extern int objdetect_DetectorParametersMCC_get_1minGroupSize_10(IntPtr nativeObj);

        // C++: void DetectorParametersMCC::minGroupSize
        [DllImport(LIBNAME)]
        private static extern void objdetect_DetectorParametersMCC_set_1minGroupSize_10(IntPtr nativeObj, int minGroupSize);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void objdetect_DetectorParametersMCC_delete(IntPtr nativeObj);

    }
}
