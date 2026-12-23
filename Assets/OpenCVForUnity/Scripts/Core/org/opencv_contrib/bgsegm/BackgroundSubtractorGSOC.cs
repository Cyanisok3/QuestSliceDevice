
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;
using OpenCVForUnity.VideoModule;

namespace OpenCVForUnity.BgsegmModule
{

    // C++: class BackgroundSubtractorGSOC
    /// <summary>
    ///  Implementation of the different yet better algorithm which is called GSOC, as it was implemented during GSOC and was not originated from any paper.
    /// </summary>
    /// <remarks>
    ///  This algorithm demonstrates better performance on CDNET 2014 dataset compared to other algorithms in OpenCV.
    /// </remarks>
    public class BackgroundSubtractorGSOC : BackgroundSubtractor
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
                        bgsegm_BackgroundSubtractorGSOC_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal BackgroundSubtractorGSOC(IntPtr addr) : base(addr)
        {

        }

        // internal usage only
        public static new BackgroundSubtractorGSOC __fromPtr__(IntPtr addr)
        {
            return new BackgroundSubtractorGSOC(addr);
        }

        //
        // C++:  void cv::bgsegm::BackgroundSubtractorGSOC::apply(Mat image, Mat& fgmask, double learningRate = -1)
        //

        public override void apply(Mat image, Mat fgmask, double learningRate)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            fgmask?.ThrowIfDisposed();

            bgsegm_BackgroundSubtractorGSOC_apply_10(_nativeObj, image._nativeObj, fgmask._nativeObj, learningRate);

        }

        public override void apply(Mat image, Mat fgmask)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            fgmask?.ThrowIfDisposed();

            bgsegm_BackgroundSubtractorGSOC_apply_11(_nativeObj, image._nativeObj, fgmask._nativeObj);

        }

        //
        // C++:  void cv::bgsegm::BackgroundSubtractorGSOC::apply(Mat image, Mat knownForegroundMask, Mat& fgmask, double learningRate = -1)
        //

        public override void apply(Mat image, Mat knownForegroundMask, Mat fgmask, double learningRate)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            knownForegroundMask?.ThrowIfDisposed();
            fgmask?.ThrowIfDisposed();

            bgsegm_BackgroundSubtractorGSOC_apply_12(_nativeObj, image._nativeObj, knownForegroundMask._nativeObj, fgmask._nativeObj, learningRate);

        }

        public override void apply(Mat image, Mat knownForegroundMask, Mat fgmask)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            knownForegroundMask?.ThrowIfDisposed();
            fgmask?.ThrowIfDisposed();

            bgsegm_BackgroundSubtractorGSOC_apply_13(_nativeObj, image._nativeObj, knownForegroundMask._nativeObj, fgmask._nativeObj);

        }

        //
        // C++:  void cv::bgsegm::BackgroundSubtractorGSOC::getBackgroundImage(Mat& backgroundImage)
        //

        public override void getBackgroundImage(Mat backgroundImage)
        {
            ThrowIfDisposed();
            backgroundImage?.ThrowIfDisposed();

            bgsegm_BackgroundSubtractorGSOC_getBackgroundImage_10(_nativeObj, backgroundImage._nativeObj);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:  void cv::bgsegm::BackgroundSubtractorGSOC::apply(Mat image, Mat& fgmask, double learningRate = -1)
        [DllImport(LIBNAME)]
        private static extern void bgsegm_BackgroundSubtractorGSOC_apply_10(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr fgmask_nativeObj, double learningRate);
        [DllImport(LIBNAME)]
        private static extern void bgsegm_BackgroundSubtractorGSOC_apply_11(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr fgmask_nativeObj);

        // C++:  void cv::bgsegm::BackgroundSubtractorGSOC::apply(Mat image, Mat knownForegroundMask, Mat& fgmask, double learningRate = -1)
        [DllImport(LIBNAME)]
        private static extern void bgsegm_BackgroundSubtractorGSOC_apply_12(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr knownForegroundMask_nativeObj, IntPtr fgmask_nativeObj, double learningRate);
        [DllImport(LIBNAME)]
        private static extern void bgsegm_BackgroundSubtractorGSOC_apply_13(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr knownForegroundMask_nativeObj, IntPtr fgmask_nativeObj);

        // C++:  void cv::bgsegm::BackgroundSubtractorGSOC::getBackgroundImage(Mat& backgroundImage)
        [DllImport(LIBNAME)]
        private static extern void bgsegm_BackgroundSubtractorGSOC_getBackgroundImage_10(IntPtr nativeObj, IntPtr backgroundImage_nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void bgsegm_BackgroundSubtractorGSOC_delete(IntPtr nativeObj);

    }
}
