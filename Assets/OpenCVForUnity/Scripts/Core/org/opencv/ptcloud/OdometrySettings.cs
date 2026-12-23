
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.PtcloudModule
{
    // C++: class OdometrySettings

    public class OdometrySettings : DisposableOpenCVObject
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
                        ptcloud_OdometrySettings_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal OdometrySettings(IntPtr addr) : base(addr)
        {

        }

        public IntPtr getNativeObjAddr()
        {
            return _nativeObj;
        }

        // internal usage only
        public static OdometrySettings __fromPtr__(IntPtr addr)
        {
            return new OdometrySettings(addr);
        }

        //
        // C++:   cv::OdometrySettings::OdometrySettings()
        //

        public OdometrySettings()
        {

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(ptcloud_OdometrySettings_OdometrySettings_10());

        }

        //
        // C++:  void cv::OdometrySettings::setCameraMatrix(Mat val)
        //

        public void setCameraMatrix(Mat val)
        {
            ThrowIfDisposed();
            val?.ThrowIfDisposed();

            ptcloud_OdometrySettings_setCameraMatrix_10(_nativeObj, val._nativeObj);

        }

        //
        // C++:  void cv::OdometrySettings::getCameraMatrix(Mat& val)
        //

        public void getCameraMatrix(Mat val)
        {
            ThrowIfDisposed();
            val?.ThrowIfDisposed();

            ptcloud_OdometrySettings_getCameraMatrix_10(_nativeObj, val._nativeObj);

        }

        //
        // C++:  void cv::OdometrySettings::setIterCounts(Mat val)
        //

        public void setIterCounts(Mat val)
        {
            ThrowIfDisposed();
            val?.ThrowIfDisposed();

            ptcloud_OdometrySettings_setIterCounts_10(_nativeObj, val._nativeObj);

        }

        //
        // C++:  void cv::OdometrySettings::getIterCounts(Mat& val)
        //

        public void getIterCounts(Mat val)
        {
            ThrowIfDisposed();
            val?.ThrowIfDisposed();

            ptcloud_OdometrySettings_getIterCounts_10(_nativeObj, val._nativeObj);

        }

        //
        // C++:  void cv::OdometrySettings::setMinDepth(float val)
        //

        public void setMinDepth(float val)
        {
            ThrowIfDisposed();

            ptcloud_OdometrySettings_setMinDepth_10(_nativeObj, val);

        }

        //
        // C++:  float cv::OdometrySettings::getMinDepth()
        //

        public float getMinDepth()
        {
            ThrowIfDisposed();

            return ptcloud_OdometrySettings_getMinDepth_10(_nativeObj);

        }

        //
        // C++:  void cv::OdometrySettings::setMaxDepth(float val)
        //

        public void setMaxDepth(float val)
        {
            ThrowIfDisposed();

            ptcloud_OdometrySettings_setMaxDepth_10(_nativeObj, val);

        }

        //
        // C++:  float cv::OdometrySettings::getMaxDepth()
        //

        public float getMaxDepth()
        {
            ThrowIfDisposed();

            return ptcloud_OdometrySettings_getMaxDepth_10(_nativeObj);

        }

        //
        // C++:  void cv::OdometrySettings::setMaxDepthDiff(float val)
        //

        public void setMaxDepthDiff(float val)
        {
            ThrowIfDisposed();

            ptcloud_OdometrySettings_setMaxDepthDiff_10(_nativeObj, val);

        }

        //
        // C++:  float cv::OdometrySettings::getMaxDepthDiff()
        //

        public float getMaxDepthDiff()
        {
            ThrowIfDisposed();

            return ptcloud_OdometrySettings_getMaxDepthDiff_10(_nativeObj);

        }

        //
        // C++:  void cv::OdometrySettings::setMaxPointsPart(float val)
        //

        public void setMaxPointsPart(float val)
        {
            ThrowIfDisposed();

            ptcloud_OdometrySettings_setMaxPointsPart_10(_nativeObj, val);

        }

        //
        // C++:  float cv::OdometrySettings::getMaxPointsPart()
        //

        public float getMaxPointsPart()
        {
            ThrowIfDisposed();

            return ptcloud_OdometrySettings_getMaxPointsPart_10(_nativeObj);

        }

        //
        // C++:  void cv::OdometrySettings::setSobelSize(int val)
        //

        public void setSobelSize(int val)
        {
            ThrowIfDisposed();

            ptcloud_OdometrySettings_setSobelSize_10(_nativeObj, val);

        }

        //
        // C++:  int cv::OdometrySettings::getSobelSize()
        //

        public int getSobelSize()
        {
            ThrowIfDisposed();

            return ptcloud_OdometrySettings_getSobelSize_10(_nativeObj);

        }

        //
        // C++:  void cv::OdometrySettings::setSobelScale(double val)
        //

        public void setSobelScale(double val)
        {
            ThrowIfDisposed();

            ptcloud_OdometrySettings_setSobelScale_10(_nativeObj, val);

        }

        //
        // C++:  double cv::OdometrySettings::getSobelScale()
        //

        public double getSobelScale()
        {
            ThrowIfDisposed();

            return ptcloud_OdometrySettings_getSobelScale_10(_nativeObj);

        }

        //
        // C++:  void cv::OdometrySettings::setNormalWinSize(int val)
        //

        public void setNormalWinSize(int val)
        {
            ThrowIfDisposed();

            ptcloud_OdometrySettings_setNormalWinSize_10(_nativeObj, val);

        }

        //
        // C++:  int cv::OdometrySettings::getNormalWinSize()
        //

        public int getNormalWinSize()
        {
            ThrowIfDisposed();

            return ptcloud_OdometrySettings_getNormalWinSize_10(_nativeObj);

        }

        //
        // C++:  void cv::OdometrySettings::setNormalDiffThreshold(float val)
        //

        public void setNormalDiffThreshold(float val)
        {
            ThrowIfDisposed();

            ptcloud_OdometrySettings_setNormalDiffThreshold_10(_nativeObj, val);

        }

        //
        // C++:  float cv::OdometrySettings::getNormalDiffThreshold()
        //

        public float getNormalDiffThreshold()
        {
            ThrowIfDisposed();

            return ptcloud_OdometrySettings_getNormalDiffThreshold_10(_nativeObj);

        }

        //
        // C++:  void cv::OdometrySettings::setNormalMethod(RgbdNormals_RgbdNormalsMethod nm)
        //

        public void setNormalMethod(int nm)
        {
            ThrowIfDisposed();

            ptcloud_OdometrySettings_setNormalMethod_10(_nativeObj, nm);

        }

        //
        // C++:  RgbdNormals_RgbdNormalsMethod cv::OdometrySettings::getNormalMethod()
        //

        public int getNormalMethod()
        {
            ThrowIfDisposed();

            return ptcloud_OdometrySettings_getNormalMethod_10(_nativeObj);

        }

        //
        // C++:  void cv::OdometrySettings::setAngleThreshold(float val)
        //

        public void setAngleThreshold(float val)
        {
            ThrowIfDisposed();

            ptcloud_OdometrySettings_setAngleThreshold_10(_nativeObj, val);

        }

        //
        // C++:  float cv::OdometrySettings::getAngleThreshold()
        //

        public float getAngleThreshold()
        {
            ThrowIfDisposed();

            return ptcloud_OdometrySettings_getAngleThreshold_10(_nativeObj);

        }

        //
        // C++:  void cv::OdometrySettings::setMaxTranslation(float val)
        //

        public void setMaxTranslation(float val)
        {
            ThrowIfDisposed();

            ptcloud_OdometrySettings_setMaxTranslation_10(_nativeObj, val);

        }

        //
        // C++:  float cv::OdometrySettings::getMaxTranslation()
        //

        public float getMaxTranslation()
        {
            ThrowIfDisposed();

            return ptcloud_OdometrySettings_getMaxTranslation_10(_nativeObj);

        }

        //
        // C++:  void cv::OdometrySettings::setMaxRotation(float val)
        //

        public void setMaxRotation(float val)
        {
            ThrowIfDisposed();

            ptcloud_OdometrySettings_setMaxRotation_10(_nativeObj, val);

        }

        //
        // C++:  float cv::OdometrySettings::getMaxRotation()
        //

        public float getMaxRotation()
        {
            ThrowIfDisposed();

            return ptcloud_OdometrySettings_getMaxRotation_10(_nativeObj);

        }

        //
        // C++:  void cv::OdometrySettings::setMinGradientMagnitude(float val)
        //

        public void setMinGradientMagnitude(float val)
        {
            ThrowIfDisposed();

            ptcloud_OdometrySettings_setMinGradientMagnitude_10(_nativeObj, val);

        }

        //
        // C++:  float cv::OdometrySettings::getMinGradientMagnitude()
        //

        public float getMinGradientMagnitude()
        {
            ThrowIfDisposed();

            return ptcloud_OdometrySettings_getMinGradientMagnitude_10(_nativeObj);

        }

        //
        // C++:  void cv::OdometrySettings::setMinGradientMagnitudes(Mat val)
        //

        public void setMinGradientMagnitudes(Mat val)
        {
            ThrowIfDisposed();
            val?.ThrowIfDisposed();

            ptcloud_OdometrySettings_setMinGradientMagnitudes_10(_nativeObj, val._nativeObj);

        }

        //
        // C++:  void cv::OdometrySettings::getMinGradientMagnitudes(Mat& val)
        //

        public void getMinGradientMagnitudes(Mat val)
        {
            ThrowIfDisposed();
            val?.ThrowIfDisposed();

            ptcloud_OdometrySettings_getMinGradientMagnitudes_10(_nativeObj, val._nativeObj);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:   cv::OdometrySettings::OdometrySettings()
        [DllImport(LIBNAME)]
        private static extern IntPtr ptcloud_OdometrySettings_OdometrySettings_10();

        // C++:  void cv::OdometrySettings::setCameraMatrix(Mat val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometrySettings_setCameraMatrix_10(IntPtr nativeObj, IntPtr val_nativeObj);

        // C++:  void cv::OdometrySettings::getCameraMatrix(Mat& val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometrySettings_getCameraMatrix_10(IntPtr nativeObj, IntPtr val_nativeObj);

        // C++:  void cv::OdometrySettings::setIterCounts(Mat val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometrySettings_setIterCounts_10(IntPtr nativeObj, IntPtr val_nativeObj);

        // C++:  void cv::OdometrySettings::getIterCounts(Mat& val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometrySettings_getIterCounts_10(IntPtr nativeObj, IntPtr val_nativeObj);

        // C++:  void cv::OdometrySettings::setMinDepth(float val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometrySettings_setMinDepth_10(IntPtr nativeObj, float val);

        // C++:  float cv::OdometrySettings::getMinDepth()
        [DllImport(LIBNAME)]
        private static extern float ptcloud_OdometrySettings_getMinDepth_10(IntPtr nativeObj);

        // C++:  void cv::OdometrySettings::setMaxDepth(float val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometrySettings_setMaxDepth_10(IntPtr nativeObj, float val);

        // C++:  float cv::OdometrySettings::getMaxDepth()
        [DllImport(LIBNAME)]
        private static extern float ptcloud_OdometrySettings_getMaxDepth_10(IntPtr nativeObj);

        // C++:  void cv::OdometrySettings::setMaxDepthDiff(float val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometrySettings_setMaxDepthDiff_10(IntPtr nativeObj, float val);

        // C++:  float cv::OdometrySettings::getMaxDepthDiff()
        [DllImport(LIBNAME)]
        private static extern float ptcloud_OdometrySettings_getMaxDepthDiff_10(IntPtr nativeObj);

        // C++:  void cv::OdometrySettings::setMaxPointsPart(float val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometrySettings_setMaxPointsPart_10(IntPtr nativeObj, float val);

        // C++:  float cv::OdometrySettings::getMaxPointsPart()
        [DllImport(LIBNAME)]
        private static extern float ptcloud_OdometrySettings_getMaxPointsPart_10(IntPtr nativeObj);

        // C++:  void cv::OdometrySettings::setSobelSize(int val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometrySettings_setSobelSize_10(IntPtr nativeObj, int val);

        // C++:  int cv::OdometrySettings::getSobelSize()
        [DllImport(LIBNAME)]
        private static extern int ptcloud_OdometrySettings_getSobelSize_10(IntPtr nativeObj);

        // C++:  void cv::OdometrySettings::setSobelScale(double val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometrySettings_setSobelScale_10(IntPtr nativeObj, double val);

        // C++:  double cv::OdometrySettings::getSobelScale()
        [DllImport(LIBNAME)]
        private static extern double ptcloud_OdometrySettings_getSobelScale_10(IntPtr nativeObj);

        // C++:  void cv::OdometrySettings::setNormalWinSize(int val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometrySettings_setNormalWinSize_10(IntPtr nativeObj, int val);

        // C++:  int cv::OdometrySettings::getNormalWinSize()
        [DllImport(LIBNAME)]
        private static extern int ptcloud_OdometrySettings_getNormalWinSize_10(IntPtr nativeObj);

        // C++:  void cv::OdometrySettings::setNormalDiffThreshold(float val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometrySettings_setNormalDiffThreshold_10(IntPtr nativeObj, float val);

        // C++:  float cv::OdometrySettings::getNormalDiffThreshold()
        [DllImport(LIBNAME)]
        private static extern float ptcloud_OdometrySettings_getNormalDiffThreshold_10(IntPtr nativeObj);

        // C++:  void cv::OdometrySettings::setNormalMethod(RgbdNormals_RgbdNormalsMethod nm)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometrySettings_setNormalMethod_10(IntPtr nativeObj, int nm);

        // C++:  RgbdNormals_RgbdNormalsMethod cv::OdometrySettings::getNormalMethod()
        [DllImport(LIBNAME)]
        private static extern int ptcloud_OdometrySettings_getNormalMethod_10(IntPtr nativeObj);

        // C++:  void cv::OdometrySettings::setAngleThreshold(float val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometrySettings_setAngleThreshold_10(IntPtr nativeObj, float val);

        // C++:  float cv::OdometrySettings::getAngleThreshold()
        [DllImport(LIBNAME)]
        private static extern float ptcloud_OdometrySettings_getAngleThreshold_10(IntPtr nativeObj);

        // C++:  void cv::OdometrySettings::setMaxTranslation(float val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometrySettings_setMaxTranslation_10(IntPtr nativeObj, float val);

        // C++:  float cv::OdometrySettings::getMaxTranslation()
        [DllImport(LIBNAME)]
        private static extern float ptcloud_OdometrySettings_getMaxTranslation_10(IntPtr nativeObj);

        // C++:  void cv::OdometrySettings::setMaxRotation(float val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometrySettings_setMaxRotation_10(IntPtr nativeObj, float val);

        // C++:  float cv::OdometrySettings::getMaxRotation()
        [DllImport(LIBNAME)]
        private static extern float ptcloud_OdometrySettings_getMaxRotation_10(IntPtr nativeObj);

        // C++:  void cv::OdometrySettings::setMinGradientMagnitude(float val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometrySettings_setMinGradientMagnitude_10(IntPtr nativeObj, float val);

        // C++:  float cv::OdometrySettings::getMinGradientMagnitude()
        [DllImport(LIBNAME)]
        private static extern float ptcloud_OdometrySettings_getMinGradientMagnitude_10(IntPtr nativeObj);

        // C++:  void cv::OdometrySettings::setMinGradientMagnitudes(Mat val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometrySettings_setMinGradientMagnitudes_10(IntPtr nativeObj, IntPtr val_nativeObj);

        // C++:  void cv::OdometrySettings::getMinGradientMagnitudes(Mat& val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometrySettings_getMinGradientMagnitudes_10(IntPtr nativeObj, IntPtr val_nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometrySettings_delete(IntPtr nativeObj);

    }
}
