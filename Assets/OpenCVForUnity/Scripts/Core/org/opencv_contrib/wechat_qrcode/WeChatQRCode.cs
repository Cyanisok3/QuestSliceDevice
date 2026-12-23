#if !UNITY_WSA_10_0

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.Wechat_qrcodeModule
{
    // C++: class WeChatQRCode
    /// <summary>
    ///   WeChat QRCode includes two CNN-based models:
    ///     A object detection model and a super resolution model.
    ///     Object detection model is applied to detect QRCode with the bounding box.
    ///     super resolution model is applied to zoom in QRCode when it is small.
    /// </summary>
    public class WeChatQRCode : DisposableOpenCVObject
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
                        wechat_1qrcode_WeChatQRCode_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal WeChatQRCode(IntPtr addr) : base(addr)
        {

        }

        public IntPtr getNativeObjAddr()
        {
            return _nativeObj;
        }

        // internal usage only
        public static WeChatQRCode __fromPtr__(IntPtr addr)
        {
            return new WeChatQRCode(addr);
        }

        //
        // C++:   cv::wechat_qrcode::WeChatQRCode::WeChatQRCode(string detector_model_path = "", string super_resolution_model_path = "")
        //

        /// <summary>
        ///  Initialize the WeChatQRCode.
        ///         It includes two CNN-based models in ONNX format:
        ///         a detector model and a super resolution model.
        /// </summary>
        /// <param name="detector_model_path">
        /// onnx model file path for the detector
        /// </param>
        /// <param name="super_resolution_model_path">
        /// onnx model file path for the super resolution model
        /// </param>
        public WeChatQRCode(string detector_model_path, string super_resolution_model_path)
        {

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(wechat_1qrcode_WeChatQRCode_WeChatQRCode_10(detector_model_path, super_resolution_model_path));

        }

        /// <summary>
        ///  Initialize the WeChatQRCode.
        ///         It includes two CNN-based models in ONNX format:
        ///         a detector model and a super resolution model.
        /// </summary>
        /// <param name="detector_model_path">
        /// onnx model file path for the detector
        /// </param>
        /// <param name="super_resolution_model_path">
        /// onnx model file path for the super resolution model
        /// </param>
        public WeChatQRCode(string detector_model_path)
        {

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(wechat_1qrcode_WeChatQRCode_WeChatQRCode_11(detector_model_path));

        }

        /// <summary>
        ///  Initialize the WeChatQRCode.
        ///         It includes two CNN-based models in ONNX format:
        ///         a detector model and a super resolution model.
        /// </summary>
        /// <param name="detector_model_path">
        /// onnx model file path for the detector
        /// </param>
        /// <param name="super_resolution_model_path">
        /// onnx model file path for the super resolution model
        /// </param>
        public WeChatQRCode()
        {

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(wechat_1qrcode_WeChatQRCode_WeChatQRCode_12());

        }

        //
        // C++:  vector_string cv::wechat_qrcode::WeChatQRCode::detectAndDecode(Mat img, vector_Mat& points = vector_Mat())
        //

        /// <summary>
        ///   Both detects and decodes QR code.
        ///         To simplify the usage, there is a only API: detectAndDecode
        /// </summary>
        /// <param name="img">
        /// supports grayscale or color (BGR) image.
        /// </param>
        /// <param name="points">
        /// optional output array of vertices of the found QR code quadrangle. Will be
        ///         empty if not found.
        /// </param>
        /// <returns>
        ///  list of decoded string.
        /// </returns>
        public List<string> detectAndDecode(Mat img, List<Mat> points)
        {
            ThrowIfDisposed();
            img?.ThrowIfDisposed();
            using Mat points_mat = new Mat();
            List<string> retVal = new List<string>();
            Mat retValMat = new Mat(DisposableObject.ThrowIfNullIntPtr(wechat_1qrcode_WeChatQRCode_detectAndDecode_10(_nativeObj, img._nativeObj, points_mat._nativeObj)));
            Converters.Mat_to_vector_Mat(points_mat, points);
            Converters.Mat_to_vector_string(retValMat, retVal);
            return retVal;
        }

        /// <summary>
        ///   Both detects and decodes QR code.
        ///         To simplify the usage, there is a only API: detectAndDecode
        /// </summary>
        /// <param name="img">
        /// supports grayscale or color (BGR) image.
        /// </param>
        /// <param name="points">
        /// optional output array of vertices of the found QR code quadrangle. Will be
        ///         empty if not found.
        /// </param>
        /// <returns>
        ///  list of decoded string.
        /// </returns>
        public List<string> detectAndDecode(Mat img)
        {
            ThrowIfDisposed();
            img?.ThrowIfDisposed();
            List<string> retVal = new List<string>();
            Mat retValMat = new Mat(DisposableObject.ThrowIfNullIntPtr(wechat_1qrcode_WeChatQRCode_detectAndDecode_11(_nativeObj, img._nativeObj)));
            Converters.Mat_to_vector_string(retValMat, retVal);
            return retVal;
        }

        //
        // C++:  void cv::wechat_qrcode::WeChatQRCode::setScaleFactor(float _scalingFactor)
        //

        /// <summary>
        ///  set scale factor
        ///        QR code detector use neural network to detect QR.
        ///        Before running the neural network, the input image is pre-processed by scaling.
        ///        By default, the input image is scaled to an image with an area of 160000 pixels.
        ///        The scale factor allows to use custom scale the input image:
        ///        width = scaleFactor*width
        ///        height = scaleFactor*width
        /// </summary>
        /// <remarks>
        ///        scaleFactor valuse must be &gt; 0 and &lt;= 1, otherwise the scaleFactor value is set to -1
        ///        and use default scaled to an image with an area of 160000 pixels.
        /// </remarks>
        public void setScaleFactor(float _scalingFactor)
        {
            ThrowIfDisposed();

            wechat_1qrcode_WeChatQRCode_setScaleFactor_10(_nativeObj, _scalingFactor);

        }

        //
        // C++:  float cv::wechat_qrcode::WeChatQRCode::getScaleFactor()
        //

        public float getScaleFactor()
        {
            ThrowIfDisposed();

            return wechat_1qrcode_WeChatQRCode_getScaleFactor_10(_nativeObj);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:   cv::wechat_qrcode::WeChatQRCode::WeChatQRCode(string detector_model_path = "", string super_resolution_model_path = "")
        [DllImport(LIBNAME)]
        private static extern IntPtr wechat_1qrcode_WeChatQRCode_WeChatQRCode_10(string detector_model_path, string super_resolution_model_path);
        [DllImport(LIBNAME)]
        private static extern IntPtr wechat_1qrcode_WeChatQRCode_WeChatQRCode_11(string detector_model_path);
        [DllImport(LIBNAME)]
        private static extern IntPtr wechat_1qrcode_WeChatQRCode_WeChatQRCode_12();

        // C++:  vector_string cv::wechat_qrcode::WeChatQRCode::detectAndDecode(Mat img, vector_Mat& points = vector_Mat())
        [DllImport(LIBNAME)]
        private static extern IntPtr wechat_1qrcode_WeChatQRCode_detectAndDecode_10(IntPtr nativeObj, IntPtr img_nativeObj, IntPtr points_mat_nativeObj);
        [DllImport(LIBNAME)]
        private static extern IntPtr wechat_1qrcode_WeChatQRCode_detectAndDecode_11(IntPtr nativeObj, IntPtr img_nativeObj);

        // C++:  void cv::wechat_qrcode::WeChatQRCode::setScaleFactor(float _scalingFactor)
        [DllImport(LIBNAME)]
        private static extern void wechat_1qrcode_WeChatQRCode_setScaleFactor_10(IntPtr nativeObj, float _scalingFactor);

        // C++:  float cv::wechat_qrcode::WeChatQRCode::getScaleFactor()
        [DllImport(LIBNAME)]
        private static extern float wechat_1qrcode_WeChatQRCode_getScaleFactor_10(IntPtr nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void wechat_1qrcode_WeChatQRCode_delete(IntPtr nativeObj);

    }
}

#endif
