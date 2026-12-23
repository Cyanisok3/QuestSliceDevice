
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

    // C++: class CChecker
    /// <remarks>
    ///  CChecker
    /// </remarks>
    /// <summary>
    ///  checker object
    /// </summary>
    /// <remarks>
    ///         This class contains the information about the detected checkers,i.e, their
    ///         type, the corners of the chart, the color profile, the cost, centers chart,
    ///         etc.
    /// </remarks>
    public partial class CChecker : Algorithm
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
                        objdetect_CChecker_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal CChecker(IntPtr addr) : base(addr)
        {

        }

        // internal usage only
        public static new CChecker __fromPtr__(IntPtr addr)
        {
            return new CChecker(addr);
        }

        //
        // C++: static Ptr_CChecker cv::mcc::CChecker::create()
        //

        /// <summary>
        ///  Create a new CChecker object.
        /// </summary>
        /// <returns>
        ///  A pointer to the implementation of the CChecker
        /// </returns>
        public static CChecker create()
        {

            return CChecker.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(objdetect_CChecker_create_10()));

        }

        //
        // C++:  void cv::mcc::CChecker::setTarget(ColorChart _target)
        //

        // Unknown type 'ColorChart' (I), skipping the function

        //
        // C++:  void cv::mcc::CChecker::setBox(vector_Point2f _box)
        //

        public void setBox(MatOfPoint2f _box)
        {
            ThrowIfDisposed();
            _box?.ThrowIfDisposed();
            Mat _box_mat = _box;
            objdetect_CChecker_setBox_10(_nativeObj, _box_mat._nativeObj);

        }

        //
        // C++:  void cv::mcc::CChecker::setChartsRGB(Mat _chartsRGB)
        //

        public void setChartsRGB(Mat _chartsRGB)
        {
            ThrowIfDisposed();
            _chartsRGB?.ThrowIfDisposed();

            objdetect_CChecker_setChartsRGB_10(_nativeObj, _chartsRGB._nativeObj);

        }

        //
        // C++:  void cv::mcc::CChecker::setChartsYCbCr(Mat _chartsYCbCr)
        //

        public void setChartsYCbCr(Mat _chartsYCbCr)
        {
            ThrowIfDisposed();
            _chartsYCbCr?.ThrowIfDisposed();

            objdetect_CChecker_setChartsYCbCr_10(_nativeObj, _chartsYCbCr._nativeObj);

        }

        //
        // C++:  void cv::mcc::CChecker::setCost(float _cost)
        //

        public void setCost(float _cost)
        {
            ThrowIfDisposed();

            objdetect_CChecker_setCost_10(_nativeObj, _cost);

        }

        //
        // C++:  void cv::mcc::CChecker::setCenter(Point2f _center)
        //

        public void setCenter(Point _center)
        {
            ThrowIfDisposed();

            objdetect_CChecker_setCenter_10(_nativeObj, _center.x, _center.y);

        }

        //
        // C++:  ColorChart cv::mcc::CChecker::getTarget()
        //

        // Return type 'ColorChart' is not supported, skipping the function

        //
        // C++:  vector_Point2f cv::mcc::CChecker::getBox()
        //

        public MatOfPoint2f getBox()
        {
            ThrowIfDisposed();

            return MatOfPoint2f.fromNativeAddr(DisposableObject.ThrowIfNullIntPtr(objdetect_CChecker_getBox_10(_nativeObj)));

        }

        //
        // C++:  vector_Point2f cv::mcc::CChecker::getColorCharts()
        //

        /// <summary>
        ///  Computes and returns the coordinates of the central parts of the charts modules.
        /// </summary>
        /// <remarks>
        ///         This method computes transformation matrix from the checkers's coordinates (`CChecker::getBox()`)
        ///         and find by this the coordinates of the central parts of the charts modules.
        ///         It is used in `CCheckerDetector::draw()` and in `ChartsRGB` calculation.
        /// </remarks>
        public MatOfPoint2f getColorCharts()
        {
            ThrowIfDisposed();

            return MatOfPoint2f.fromNativeAddr(DisposableObject.ThrowIfNullIntPtr(objdetect_CChecker_getColorCharts_10(_nativeObj)));

        }

        //
        // C++:  Mat cv::mcc::CChecker::getChartsRGB(bool getStats = true)
        //

        public Mat getChartsRGB(bool getStats)
        {
            ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(objdetect_CChecker_getChartsRGB_10(_nativeObj, getStats)));

        }

        public Mat getChartsRGB()
        {
            ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(objdetect_CChecker_getChartsRGB_11(_nativeObj)));

        }

        //
        // C++:  Mat cv::mcc::CChecker::getChartsYCbCr()
        //

        public Mat getChartsYCbCr()
        {
            ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(objdetect_CChecker_getChartsYCbCr_10(_nativeObj)));

        }

        //
        // C++:  float cv::mcc::CChecker::getCost()
        //

        public float getCost()
        {
            ThrowIfDisposed();

            return objdetect_CChecker_getCost_10(_nativeObj);

        }

        //
        // C++:  Point2f cv::mcc::CChecker::getCenter()
        //

        public Point getCenter()
        {
            ThrowIfDisposed();

            double[] tmpArray = new double[2];
            objdetect_CChecker_getCenter_10(_nativeObj, tmpArray);
            Point retVal = new Point(tmpArray);

            return retVal;
        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++: static Ptr_CChecker cv::mcc::CChecker::create()
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_CChecker_create_10();

        // C++:  void cv::mcc::CChecker::setBox(vector_Point2f _box)
        [DllImport(LIBNAME)]
        private static extern void objdetect_CChecker_setBox_10(IntPtr nativeObj, IntPtr _box_mat_nativeObj);

        // C++:  void cv::mcc::CChecker::setChartsRGB(Mat _chartsRGB)
        [DllImport(LIBNAME)]
        private static extern void objdetect_CChecker_setChartsRGB_10(IntPtr nativeObj, IntPtr _chartsRGB_nativeObj);

        // C++:  void cv::mcc::CChecker::setChartsYCbCr(Mat _chartsYCbCr)
        [DllImport(LIBNAME)]
        private static extern void objdetect_CChecker_setChartsYCbCr_10(IntPtr nativeObj, IntPtr _chartsYCbCr_nativeObj);

        // C++:  void cv::mcc::CChecker::setCost(float _cost)
        [DllImport(LIBNAME)]
        private static extern void objdetect_CChecker_setCost_10(IntPtr nativeObj, float _cost);

        // C++:  void cv::mcc::CChecker::setCenter(Point2f _center)
        [DllImport(LIBNAME)]
        private static extern void objdetect_CChecker_setCenter_10(IntPtr nativeObj, double _center_x, double _center_y);

        // C++:  vector_Point2f cv::mcc::CChecker::getBox()
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_CChecker_getBox_10(IntPtr nativeObj);

        // C++:  vector_Point2f cv::mcc::CChecker::getColorCharts()
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_CChecker_getColorCharts_10(IntPtr nativeObj);

        // C++:  Mat cv::mcc::CChecker::getChartsRGB(bool getStats = true)
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_CChecker_getChartsRGB_10(IntPtr nativeObj, [MarshalAs(UnmanagedType.U1)] bool getStats);
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_CChecker_getChartsRGB_11(IntPtr nativeObj);

        // C++:  Mat cv::mcc::CChecker::getChartsYCbCr()
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_CChecker_getChartsYCbCr_10(IntPtr nativeObj);

        // C++:  float cv::mcc::CChecker::getCost()
        [DllImport(LIBNAME)]
        private static extern float objdetect_CChecker_getCost_10(IntPtr nativeObj);

        // C++:  Point2f cv::mcc::CChecker::getCenter()
        [DllImport(LIBNAME)]
        private static extern void objdetect_CChecker_getCenter_10(IntPtr nativeObj, double[] retVal);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void objdetect_CChecker_delete(IntPtr nativeObj);

    }
}
