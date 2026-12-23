
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;
using OpenCVForUnity.VideoModule;

namespace OpenCVForUnity.BgsegmModule
{

    // C++: class BackgroundSubtractorLSBP
    /// <summary>
    ///  Background Subtraction using Local SVD Binary Pattern. More details about the algorithm can be found at @cite LGuo2016
    /// </summary>
    public class BackgroundSubtractorLSBP : BackgroundSubtractor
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
                        bgsegm_BackgroundSubtractorLSBP_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal BackgroundSubtractorLSBP(IntPtr addr) : base(addr)
        {

        }

        // internal usage only
        public static new BackgroundSubtractorLSBP __fromPtr__(IntPtr addr)
        {
            return new BackgroundSubtractorLSBP(addr);
        }

        //
        // C++:  void cv::bgsegm::BackgroundSubtractorLSBP::apply(Mat image, Mat& fgmask, double learningRate = -1)
        //

        public override void apply(Mat image, Mat fgmask, double learningRate)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            fgmask?.ThrowIfDisposed();

            bgsegm_BackgroundSubtractorLSBP_apply_10(_nativeObj, image._nativeObj, fgmask._nativeObj, learningRate);

        }

        public override void apply(Mat image, Mat fgmask)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            fgmask?.ThrowIfDisposed();

            bgsegm_BackgroundSubtractorLSBP_apply_11(_nativeObj, image._nativeObj, fgmask._nativeObj);

        }

        //
        // C++:  void cv::bgsegm::BackgroundSubtractorLSBP::apply(Mat image, Mat knownForegroundMask, Mat& fgmask, double learningRate = -1)
        //

        public override void apply(Mat image, Mat knownForegroundMask, Mat fgmask, double learningRate)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            knownForegroundMask?.ThrowIfDisposed();
            fgmask?.ThrowIfDisposed();

            bgsegm_BackgroundSubtractorLSBP_apply_12(_nativeObj, image._nativeObj, knownForegroundMask._nativeObj, fgmask._nativeObj, learningRate);

        }

        public override void apply(Mat image, Mat knownForegroundMask, Mat fgmask)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            knownForegroundMask?.ThrowIfDisposed();
            fgmask?.ThrowIfDisposed();

            bgsegm_BackgroundSubtractorLSBP_apply_13(_nativeObj, image._nativeObj, knownForegroundMask._nativeObj, fgmask._nativeObj);

        }

        //
        // C++:  void cv::bgsegm::BackgroundSubtractorLSBP::getBackgroundImage(Mat& backgroundImage)
        //

        public override void getBackgroundImage(Mat backgroundImage)
        {
            ThrowIfDisposed();
            backgroundImage?.ThrowIfDisposed();

            bgsegm_BackgroundSubtractorLSBP_getBackgroundImage_10(_nativeObj, backgroundImage._nativeObj);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:  void cv::bgsegm::BackgroundSubtractorLSBP::apply(Mat image, Mat& fgmask, double learningRate = -1)
        [DllImport(LIBNAME)]
        private static extern void bgsegm_BackgroundSubtractorLSBP_apply_10(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr fgmask_nativeObj, double learningRate);
        [DllImport(LIBNAME)]
        private static extern void bgsegm_BackgroundSubtractorLSBP_apply_11(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr fgmask_nativeObj);

        // C++:  void cv::bgsegm::BackgroundSubtractorLSBP::apply(Mat image, Mat knownForegroundMask, Mat& fgmask, double learningRate = -1)
        [DllImport(LIBNAME)]
        private static extern void bgsegm_BackgroundSubtractorLSBP_apply_12(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr knownForegroundMask_nativeObj, IntPtr fgmask_nativeObj, double learningRate);
        [DllImport(LIBNAME)]
        private static extern void bgsegm_BackgroundSubtractorLSBP_apply_13(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr knownForegroundMask_nativeObj, IntPtr fgmask_nativeObj);

        // C++:  void cv::bgsegm::BackgroundSubtractorLSBP::getBackgroundImage(Mat& backgroundImage)
        [DllImport(LIBNAME)]
        private static extern void bgsegm_BackgroundSubtractorLSBP_getBackgroundImage_10(IntPtr nativeObj, IntPtr backgroundImage_nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void bgsegm_BackgroundSubtractorLSBP_delete(IntPtr nativeObj);

    }
}
