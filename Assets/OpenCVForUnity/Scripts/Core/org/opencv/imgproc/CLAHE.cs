
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;
using Range = OpenCVForUnity.CoreModule.Range;

namespace OpenCVForUnity.ImgprocModule
{

    // C++: class CLAHE
    /// <summary>
    ///  Base class for Contrast Limited Adaptive Histogram Equalization.
    /// </summary>
    public partial class CLAHE : Algorithm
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
                        imgproc_CLAHE_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal CLAHE(IntPtr addr) : base(addr)
        {

        }

        // internal usage only
        public static new CLAHE __fromPtr__(IntPtr addr)
        {
            return new CLAHE(addr);
        }

        //
        // C++:  void cv::CLAHE::apply(Mat src, Mat& dst)
        //

        /// <summary>
        ///  Equalizes the histogram of a grayscale image using Contrast Limited Adaptive Histogram Equalization.
        /// </summary>
        /// <param name="src">
        /// Source image of type CV_8UC1 or CV_16UC1.
        /// </param>
        /// <param name="dst">
        /// Destination image.
        /// </param>
        public void apply(Mat src, Mat dst)
        {
            ThrowIfDisposed();
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_CLAHE_apply_10(_nativeObj, src._nativeObj, dst._nativeObj);

        }

        //
        // C++:  void cv::CLAHE::setClipLimit(double clipLimit)
        //

        /// <summary>
        ///  Sets threshold for contrast limiting.
        /// </summary>
        /// <param name="clipLimit">
        /// threshold value.
        /// </param>
        public void setClipLimit(double clipLimit)
        {
            ThrowIfDisposed();

            imgproc_CLAHE_setClipLimit_10(_nativeObj, clipLimit);

        }

        //
        // C++:  double cv::CLAHE::getClipLimit()
        //

        public double getClipLimit()
        {
            ThrowIfDisposed();

            return imgproc_CLAHE_getClipLimit_10(_nativeObj);

        }

        //
        // C++:  void cv::CLAHE::setTilesGridSize(Size tileGridSize)
        //

        /// <summary>
        ///  Sets size of grid for histogram equalization. Input image will be divided into
        ///      equally sized rectangular tiles.
        /// </summary>
        /// <param name="tileGridSize">
        /// defines the number of tiles in row and column.
        /// </param>
        public void setTilesGridSize(Size tileGridSize)
        {
            ThrowIfDisposed();

            imgproc_CLAHE_setTilesGridSize_10(_nativeObj, tileGridSize.width, tileGridSize.height);

        }

        //
        // C++:  Size cv::CLAHE::getTilesGridSize()
        //

        public Size getTilesGridSize()
        {
            ThrowIfDisposed();

            double[] tmpArray = new double[2];
            imgproc_CLAHE_getTilesGridSize_10(_nativeObj, tmpArray);
            Size retVal = new Size(tmpArray);

            return retVal;
        }

        //
        // C++:  void cv::CLAHE::setBitShift(int bitShift)
        //

        /// <summary>
        ///  Sets bit shift parameter for histogram bins.
        /// </summary>
        /// <param name="bitShift">
        /// bit shift value (default is 0).
        /// </param>
        public void setBitShift(int bitShift)
        {
            ThrowIfDisposed();

            imgproc_CLAHE_setBitShift_10(_nativeObj, bitShift);

        }

        //
        // C++:  int cv::CLAHE::getBitShift()
        //

        /// <summary>
        ///  Returns the bit shift parameter for histogram bins.
        /// </summary>
        /// <returns>
        ///  current bit shift value.
        /// </returns>
        public int getBitShift()
        {
            ThrowIfDisposed();

            return imgproc_CLAHE_getBitShift_10(_nativeObj);

        }

        //
        // C++:  void cv::CLAHE::collectGarbage()
        //

        public void collectGarbage()
        {
            ThrowIfDisposed();

            imgproc_CLAHE_collectGarbage_10(_nativeObj);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:  void cv::CLAHE::apply(Mat src, Mat& dst)
        [DllImport(LIBNAME)]
        private static extern void imgproc_CLAHE_apply_10(IntPtr nativeObj, IntPtr src_nativeObj, IntPtr dst_nativeObj);

        // C++:  void cv::CLAHE::setClipLimit(double clipLimit)
        [DllImport(LIBNAME)]
        private static extern void imgproc_CLAHE_setClipLimit_10(IntPtr nativeObj, double clipLimit);

        // C++:  double cv::CLAHE::getClipLimit()
        [DllImport(LIBNAME)]
        private static extern double imgproc_CLAHE_getClipLimit_10(IntPtr nativeObj);

        // C++:  void cv::CLAHE::setTilesGridSize(Size tileGridSize)
        [DllImport(LIBNAME)]
        private static extern void imgproc_CLAHE_setTilesGridSize_10(IntPtr nativeObj, double tileGridSize_width, double tileGridSize_height);

        // C++:  Size cv::CLAHE::getTilesGridSize()
        [DllImport(LIBNAME)]
        private static extern void imgproc_CLAHE_getTilesGridSize_10(IntPtr nativeObj, double[] retVal);

        // C++:  void cv::CLAHE::setBitShift(int bitShift)
        [DllImport(LIBNAME)]
        private static extern void imgproc_CLAHE_setBitShift_10(IntPtr nativeObj, int bitShift);

        // C++:  int cv::CLAHE::getBitShift()
        [DllImport(LIBNAME)]
        private static extern int imgproc_CLAHE_getBitShift_10(IntPtr nativeObj);

        // C++:  void cv::CLAHE::collectGarbage()
        [DllImport(LIBNAME)]
        private static extern void imgproc_CLAHE_collectGarbage_10(IntPtr nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void imgproc_CLAHE_delete(IntPtr nativeObj);

    }
}
