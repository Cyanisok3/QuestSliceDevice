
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

    // C++: class CCheckerDetector
    /// <summary>
    ///  A class to find the positions of the ColorCharts in the image.
    /// </summary>
    public class CCheckerDetector : Algorithm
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
                        objdetect_CCheckerDetector_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal CCheckerDetector(IntPtr addr) : base(addr)
        {

        }

        // internal usage only
        public static new CCheckerDetector __fromPtr__(IntPtr addr)
        {
            return new CCheckerDetector(addr);
        }

        //
        // C++:  bool cv::mcc::CCheckerDetector::process(Mat image, vector_Rect regionsOfInterest, int nc = 1)
        //

        /// <summary>
        ///  Find the ColorCharts in the given image.
        /// </summary>
        /// <remarks>
        ///        The found charts are not returned but instead stored in the
        ///        detector, these can be accessed later on using getBestColorChecker()
        ///        and getListColorChecker()
        /// </remarks>
        /// <param name="image">
        /// image in color space BGR
        /// </param>
        /// <param name="regionsOfInterest">
        /// regions of image to look for the chart, if
        ///                                 it is empty, charts are looked for in the
        ///                                 entire image
        /// </param>
        /// <param name="nc">
        /// number of charts in the image, if you don't know the exact
        ///                  then keeping this number high helps.
        /// </param>
        /// <returns>
        ///  true if atleast one chart is detected otherwise false
        /// </returns>
        public bool processWithROI(Mat image, MatOfRect regionsOfInterest, int nc)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            regionsOfInterest?.ThrowIfDisposed();
            Mat regionsOfInterest_mat = regionsOfInterest;
            return objdetect_CCheckerDetector_processWithROI_10(_nativeObj, image._nativeObj, regionsOfInterest_mat._nativeObj, nc);

        }

        /// <summary>
        ///  Find the ColorCharts in the given image.
        /// </summary>
        /// <remarks>
        ///        The found charts are not returned but instead stored in the
        ///        detector, these can be accessed later on using getBestColorChecker()
        ///        and getListColorChecker()
        /// </remarks>
        /// <param name="image">
        /// image in color space BGR
        /// </param>
        /// <param name="regionsOfInterest">
        /// regions of image to look for the chart, if
        ///                                 it is empty, charts are looked for in the
        ///                                 entire image
        /// </param>
        /// <param name="nc">
        /// number of charts in the image, if you don't know the exact
        ///                  then keeping this number high helps.
        /// </param>
        /// <returns>
        ///  true if atleast one chart is detected otherwise false
        /// </returns>
        public bool processWithROI(Mat image, MatOfRect regionsOfInterest)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            regionsOfInterest?.ThrowIfDisposed();
            Mat regionsOfInterest_mat = regionsOfInterest;
            return objdetect_CCheckerDetector_processWithROI_11(_nativeObj, image._nativeObj, regionsOfInterest_mat._nativeObj);

        }

        //
        // C++:  bool cv::mcc::CCheckerDetector::process(Mat image, int nc = 1)
        //

        /// <summary>
        ///  Find the ColorCharts in the given image.
        /// </summary>
        /// <remarks>
        ///        Differs from the above one only in the arguments.
        ///       
        ///        This version searches for the chart in the full image.
        ///       
        ///        The found charts are not returned but instead stored in the
        ///        detector, these can be accessed later on using getBestColorChecker()
        ///        and getListColorChecker()
        /// </remarks>
        /// <param name="image">
        /// image in color space BGR
        /// </param>
        /// <param name="nc">
        /// number of charts in the image, if you don't know the exact
        ///                  then keeping this number high helps.
        /// </param>
        /// <returns>
        ///  true if atleast one chart is detected otherwise false
        /// </returns>
        public bool process(Mat image, int nc)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();

            return objdetect_CCheckerDetector_process_10(_nativeObj, image._nativeObj, nc);

        }

        /// <summary>
        ///  Find the ColorCharts in the given image.
        /// </summary>
        /// <remarks>
        ///        Differs from the above one only in the arguments.
        ///       
        ///        This version searches for the chart in the full image.
        ///       
        ///        The found charts are not returned but instead stored in the
        ///        detector, these can be accessed later on using getBestColorChecker()
        ///        and getListColorChecker()
        /// </remarks>
        /// <param name="image">
        /// image in color space BGR
        /// </param>
        /// <param name="nc">
        /// number of charts in the image, if you don't know the exact
        ///                  then keeping this number high helps.
        /// </param>
        /// <returns>
        ///  true if atleast one chart is detected otherwise false
        /// </returns>
        public bool process(Mat image)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();

            return objdetect_CCheckerDetector_process_11(_nativeObj, image._nativeObj);

        }

        //
        // C++:  Ptr_mcc_CChecker cv::mcc::CCheckerDetector::getBestColorChecker()
        //

        // Return type 'Ptr_mcc_CChecker' is not supported, skipping the function

        //
        // C++:  vector_Ptr_CChecker cv::mcc::CCheckerDetector::getListColorChecker()
        //

        // Return type 'vector_Ptr_CChecker' is not supported, skipping the function

        //
        // C++: static Ptr_CCheckerDetector cv::mcc::CCheckerDetector::create()
        //

        /// <summary>
        ///  Returns the implementation of the CCheckerDetector.
        /// </summary>
        public static CCheckerDetector create()
        {

            return CCheckerDetector.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(objdetect_CCheckerDetector_create_10()));

        }

#if !UNITY_WSA_10_0

        //
        // C++: static Ptr_CCheckerDetector cv::mcc::CCheckerDetector::create(Net net)
        //

        /// <summary>
        ///  Set the net which will be used to find the approximate
        ///                bounding boxes for the color charts. And returns the implementation of the CCheckerDetector.
        /// </summary>
        /// <remarks>
        ///        It is not necessary to use this, but this usually results in
        ///        better detection rate.
        /// </remarks>
        /// <param name="net">
        /// the neural network, if the network in empty, then
        ///                   the function will return false.
        /// </param>
        public static CCheckerDetector create(Net net)
        {
            net?.ThrowIfDisposed();

            return CCheckerDetector.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(objdetect_CCheckerDetector_create_11(net.getNativeObjAddr())));

        }

#endif

        //
        // C++:  void cv::mcc::CCheckerDetector::draw(vector_Ptr_CChecker checkers, Mat& img, Scalar color = CV_RGB(0,250,0), int thickness = 2)
        //

        // Unknown type 'vector_Ptr_CChecker' (I), skipping the function

        //
        // C++:  Mat cv::mcc::CCheckerDetector::getRefColors()
        //

        /// <summary>
        ///  Gets the reference color for chart.
        /// </summary>
        public Mat getRefColors()
        {
            ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(objdetect_CCheckerDetector_getRefColors_10(_nativeObj)));

        }

        //
        // C++:  void cv::mcc::CCheckerDetector::setDetectionParams(DetectorParametersMCC _params)
        //

        /// <summary>
        ///  Sets the detection paramaters for mcc.
        /// </summary>
        /// <param name="params">
        /// DetectorParametersMCC structure containing detection configuration parameters.
        /// </param>
        public void setDetectionParams(DetectorParametersMCC _params)
        {
            ThrowIfDisposed();
            _params?.ThrowIfDisposed();

            objdetect_CCheckerDetector_setDetectionParams_10(_nativeObj, _params.getNativeObjAddr());

        }

        //
        // C++:  void cv::mcc::CCheckerDetector::setColorChartType(ColorChart chartType)
        //

        // Unknown type 'ColorChart' (I), skipping the function

        //
        // C++:  void cv::mcc::CCheckerDetector::setUseDnnModel(bool useDnn)
        //

        /// <summary>
        ///  Enables or disables the use of the neural network for detection.
        /// </summary>
        /// <param name="useDnn">
        /// Boolean flag to indicate whether to use neural network (true) or not (false).
        /// </param>
        public void setUseDnnModel(bool useDnn)
        {
            ThrowIfDisposed();

            objdetect_CCheckerDetector_setUseDnnModel_10(_nativeObj, useDnn);

        }

        //
        // C++:  bool cv::mcc::CCheckerDetector::getUseDnnModel()
        //

        public bool getUseDnnModel()
        {
            ThrowIfDisposed();

            return objdetect_CCheckerDetector_getUseDnnModel_10(_nativeObj);

        }

        //
        // C++:  DetectorParametersMCC cv::mcc::CCheckerDetector::getDetectionParams()
        //

        public DetectorParametersMCC getDetectionParams()
        {
            ThrowIfDisposed();

            return new DetectorParametersMCC(DisposableObject.ThrowIfNullIntPtr(objdetect_CCheckerDetector_getDetectionParams_10(_nativeObj)));

        }

        //
        // C++:  ColorChart cv::mcc::CCheckerDetector::getColorChartType()
        //

        // Return type 'ColorChart' is not supported, skipping the function

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:  bool cv::mcc::CCheckerDetector::process(Mat image, vector_Rect regionsOfInterest, int nc = 1)
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool objdetect_CCheckerDetector_processWithROI_10(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr regionsOfInterest_mat_nativeObj, int nc);
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool objdetect_CCheckerDetector_processWithROI_11(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr regionsOfInterest_mat_nativeObj);

        // C++:  bool cv::mcc::CCheckerDetector::process(Mat image, int nc = 1)
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool objdetect_CCheckerDetector_process_10(IntPtr nativeObj, IntPtr image_nativeObj, int nc);
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool objdetect_CCheckerDetector_process_11(IntPtr nativeObj, IntPtr image_nativeObj);

        // C++: static Ptr_CCheckerDetector cv::mcc::CCheckerDetector::create()
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_CCheckerDetector_create_10();

        // C++: static Ptr_CCheckerDetector cv::mcc::CCheckerDetector::create(Net net)
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_CCheckerDetector_create_11(IntPtr net_nativeObj);

        // C++:  Mat cv::mcc::CCheckerDetector::getRefColors()
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_CCheckerDetector_getRefColors_10(IntPtr nativeObj);

        // C++:  void cv::mcc::CCheckerDetector::setDetectionParams(DetectorParametersMCC _params)
        [DllImport(LIBNAME)]
        private static extern void objdetect_CCheckerDetector_setDetectionParams_10(IntPtr nativeObj, IntPtr _params_nativeObj);

        // C++:  void cv::mcc::CCheckerDetector::setUseDnnModel(bool useDnn)
        [DllImport(LIBNAME)]
        private static extern void objdetect_CCheckerDetector_setUseDnnModel_10(IntPtr nativeObj, [MarshalAs(UnmanagedType.U1)] bool useDnn);

        // C++:  bool cv::mcc::CCheckerDetector::getUseDnnModel()
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool objdetect_CCheckerDetector_getUseDnnModel_10(IntPtr nativeObj);

        // C++:  DetectorParametersMCC cv::mcc::CCheckerDetector::getDetectionParams()
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_CCheckerDetector_getDetectionParams_10(IntPtr nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void objdetect_CCheckerDetector_delete(IntPtr nativeObj);

    }
}
