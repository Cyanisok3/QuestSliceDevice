
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.StereoModule
{

    // C++: class StereoBM
    /// <summary>
    ///  Class for computing stereo correspondence using the block matching algorithm, introduced and
    ///  contributed to OpenCV by K. Konolige.
    /// </summary>
    public partial class StereoBM : StereoMatcher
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
                        stereo_StereoBM_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal StereoBM(IntPtr addr) : base(addr)
        {

        }

        // internal usage only
        public static new StereoBM __fromPtr__(IntPtr addr)
        {
            return new StereoBM(addr);
        }

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int PREFILTER_NORMALIZED_RESPONSE = 0;

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int PREFILTER_XSOBEL = 1;

        //
        // C++:  int cv::StereoBM::getPreFilterType()
        //

        public int getPreFilterType()
        {
            ThrowIfDisposed();

            return stereo_StereoBM_getPreFilterType_10(_nativeObj);

        }

        //
        // C++:  void cv::StereoBM::setPreFilterType(int preFilterType)
        //

        public void setPreFilterType(int preFilterType)
        {
            ThrowIfDisposed();

            stereo_StereoBM_setPreFilterType_10(_nativeObj, preFilterType);

        }

        //
        // C++:  int cv::StereoBM::getPreFilterSize()
        //

        public int getPreFilterSize()
        {
            ThrowIfDisposed();

            return stereo_StereoBM_getPreFilterSize_10(_nativeObj);

        }

        //
        // C++:  void cv::StereoBM::setPreFilterSize(int preFilterSize)
        //

        public void setPreFilterSize(int preFilterSize)
        {
            ThrowIfDisposed();

            stereo_StereoBM_setPreFilterSize_10(_nativeObj, preFilterSize);

        }

        //
        // C++:  int cv::StereoBM::getPreFilterCap()
        //

        public int getPreFilterCap()
        {
            ThrowIfDisposed();

            return stereo_StereoBM_getPreFilterCap_10(_nativeObj);

        }

        //
        // C++:  void cv::StereoBM::setPreFilterCap(int preFilterCap)
        //

        public void setPreFilterCap(int preFilterCap)
        {
            ThrowIfDisposed();

            stereo_StereoBM_setPreFilterCap_10(_nativeObj, preFilterCap);

        }

        //
        // C++:  int cv::StereoBM::getTextureThreshold()
        //

        public int getTextureThreshold()
        {
            ThrowIfDisposed();

            return stereo_StereoBM_getTextureThreshold_10(_nativeObj);

        }

        //
        // C++:  void cv::StereoBM::setTextureThreshold(int textureThreshold)
        //

        public void setTextureThreshold(int textureThreshold)
        {
            ThrowIfDisposed();

            stereo_StereoBM_setTextureThreshold_10(_nativeObj, textureThreshold);

        }

        //
        // C++:  int cv::StereoBM::getUniquenessRatio()
        //

        public int getUniquenessRatio()
        {
            ThrowIfDisposed();

            return stereo_StereoBM_getUniquenessRatio_10(_nativeObj);

        }

        //
        // C++:  void cv::StereoBM::setUniquenessRatio(int uniquenessRatio)
        //

        public void setUniquenessRatio(int uniquenessRatio)
        {
            ThrowIfDisposed();

            stereo_StereoBM_setUniquenessRatio_10(_nativeObj, uniquenessRatio);

        }

        //
        // C++:  int cv::StereoBM::getSmallerBlockSize()
        //

        public int getSmallerBlockSize()
        {
            ThrowIfDisposed();

            return stereo_StereoBM_getSmallerBlockSize_10(_nativeObj);

        }

        //
        // C++:  void cv::StereoBM::setSmallerBlockSize(int blockSize)
        //

        public void setSmallerBlockSize(int blockSize)
        {
            ThrowIfDisposed();

            stereo_StereoBM_setSmallerBlockSize_10(_nativeObj, blockSize);

        }

        //
        // C++:  Rect cv::StereoBM::getROI1()
        //

        public Rect getROI1()
        {
            ThrowIfDisposed();

            double[] tmpArray = new double[4];
            stereo_StereoBM_getROI1_10(_nativeObj, tmpArray);
            Rect retVal = new Rect(tmpArray);

            return retVal;
        }

        //
        // C++:  void cv::StereoBM::setROI1(Rect roi1)
        //

        public void setROI1(Rect roi1)
        {
            ThrowIfDisposed();

            stereo_StereoBM_setROI1_10(_nativeObj, roi1.x, roi1.y, roi1.width, roi1.height);

        }

        //
        // C++:  Rect cv::StereoBM::getROI2()
        //

        public Rect getROI2()
        {
            ThrowIfDisposed();

            double[] tmpArray = new double[4];
            stereo_StereoBM_getROI2_10(_nativeObj, tmpArray);
            Rect retVal = new Rect(tmpArray);

            return retVal;
        }

        //
        // C++:  void cv::StereoBM::setROI2(Rect roi2)
        //

        public void setROI2(Rect roi2)
        {
            ThrowIfDisposed();

            stereo_StereoBM_setROI2_10(_nativeObj, roi2.x, roi2.y, roi2.width, roi2.height);

        }

        //
        // C++: static Ptr_StereoBM cv::StereoBM::create(int numDisparities = 0, int blockSize = 21)
        //

        /// <summary>
        ///  Creates StereoBM object
        /// </summary>
        /// <param name="numDisparities">
        /// the disparity search range. For each pixel algorithm will find the best
        ///      disparity from 0 (default minimum disparity) to numDisparities. The search range can then be
        ///      shifted by changing the minimum disparity.
        /// </param>
        /// <param name="blockSize">
        /// the linear size of the blocks compared by the algorithm. The size should be odd
        ///      (as the block is centered at the current pixel). Larger block size implies smoother, though less
        ///      accurate disparity map. Smaller block size gives more detailed disparity map, but there is higher
        ///      chance for algorithm to find a wrong correspondence.
        /// </param>
        /// <remarks>
        ///      The function create StereoBM object. You can then call StereoBM::compute() to compute disparity for
        ///      a specific stereo pair.
        /// </remarks>
        public static StereoBM create(int numDisparities, int blockSize)
        {

            return StereoBM.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(stereo_StereoBM_create_10(numDisparities, blockSize)));

        }

        /// <summary>
        ///  Creates StereoBM object
        /// </summary>
        /// <param name="numDisparities">
        /// the disparity search range. For each pixel algorithm will find the best
        ///      disparity from 0 (default minimum disparity) to numDisparities. The search range can then be
        ///      shifted by changing the minimum disparity.
        /// </param>
        /// <param name="blockSize">
        /// the linear size of the blocks compared by the algorithm. The size should be odd
        ///      (as the block is centered at the current pixel). Larger block size implies smoother, though less
        ///      accurate disparity map. Smaller block size gives more detailed disparity map, but there is higher
        ///      chance for algorithm to find a wrong correspondence.
        /// </param>
        /// <remarks>
        ///      The function create StereoBM object. You can then call StereoBM::compute() to compute disparity for
        ///      a specific stereo pair.
        /// </remarks>
        public static StereoBM create(int numDisparities)
        {

            return StereoBM.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(stereo_StereoBM_create_11(numDisparities)));

        }

        /// <summary>
        ///  Creates StereoBM object
        /// </summary>
        /// <param name="numDisparities">
        /// the disparity search range. For each pixel algorithm will find the best
        ///      disparity from 0 (default minimum disparity) to numDisparities. The search range can then be
        ///      shifted by changing the minimum disparity.
        /// </param>
        /// <param name="blockSize">
        /// the linear size of the blocks compared by the algorithm. The size should be odd
        ///      (as the block is centered at the current pixel). Larger block size implies smoother, though less
        ///      accurate disparity map. Smaller block size gives more detailed disparity map, but there is higher
        ///      chance for algorithm to find a wrong correspondence.
        /// </param>
        /// <remarks>
        ///      The function create StereoBM object. You can then call StereoBM::compute() to compute disparity for
        ///      a specific stereo pair.
        /// </remarks>
        public static StereoBM create()
        {

            return StereoBM.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(stereo_StereoBM_create_12()));

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:  int cv::StereoBM::getPreFilterType()
        [DllImport(LIBNAME)]
        private static extern int stereo_StereoBM_getPreFilterType_10(IntPtr nativeObj);

        // C++:  void cv::StereoBM::setPreFilterType(int preFilterType)
        [DllImport(LIBNAME)]
        private static extern void stereo_StereoBM_setPreFilterType_10(IntPtr nativeObj, int preFilterType);

        // C++:  int cv::StereoBM::getPreFilterSize()
        [DllImport(LIBNAME)]
        private static extern int stereo_StereoBM_getPreFilterSize_10(IntPtr nativeObj);

        // C++:  void cv::StereoBM::setPreFilterSize(int preFilterSize)
        [DllImport(LIBNAME)]
        private static extern void stereo_StereoBM_setPreFilterSize_10(IntPtr nativeObj, int preFilterSize);

        // C++:  int cv::StereoBM::getPreFilterCap()
        [DllImport(LIBNAME)]
        private static extern int stereo_StereoBM_getPreFilterCap_10(IntPtr nativeObj);

        // C++:  void cv::StereoBM::setPreFilterCap(int preFilterCap)
        [DllImport(LIBNAME)]
        private static extern void stereo_StereoBM_setPreFilterCap_10(IntPtr nativeObj, int preFilterCap);

        // C++:  int cv::StereoBM::getTextureThreshold()
        [DllImport(LIBNAME)]
        private static extern int stereo_StereoBM_getTextureThreshold_10(IntPtr nativeObj);

        // C++:  void cv::StereoBM::setTextureThreshold(int textureThreshold)
        [DllImport(LIBNAME)]
        private static extern void stereo_StereoBM_setTextureThreshold_10(IntPtr nativeObj, int textureThreshold);

        // C++:  int cv::StereoBM::getUniquenessRatio()
        [DllImport(LIBNAME)]
        private static extern int stereo_StereoBM_getUniquenessRatio_10(IntPtr nativeObj);

        // C++:  void cv::StereoBM::setUniquenessRatio(int uniquenessRatio)
        [DllImport(LIBNAME)]
        private static extern void stereo_StereoBM_setUniquenessRatio_10(IntPtr nativeObj, int uniquenessRatio);

        // C++:  int cv::StereoBM::getSmallerBlockSize()
        [DllImport(LIBNAME)]
        private static extern int stereo_StereoBM_getSmallerBlockSize_10(IntPtr nativeObj);

        // C++:  void cv::StereoBM::setSmallerBlockSize(int blockSize)
        [DllImport(LIBNAME)]
        private static extern void stereo_StereoBM_setSmallerBlockSize_10(IntPtr nativeObj, int blockSize);

        // C++:  Rect cv::StereoBM::getROI1()
        [DllImport(LIBNAME)]
        private static extern void stereo_StereoBM_getROI1_10(IntPtr nativeObj, double[] retVal);

        // C++:  void cv::StereoBM::setROI1(Rect roi1)
        [DllImport(LIBNAME)]
        private static extern void stereo_StereoBM_setROI1_10(IntPtr nativeObj, int roi1_x, int roi1_y, int roi1_width, int roi1_height);

        // C++:  Rect cv::StereoBM::getROI2()
        [DllImport(LIBNAME)]
        private static extern void stereo_StereoBM_getROI2_10(IntPtr nativeObj, double[] retVal);

        // C++:  void cv::StereoBM::setROI2(Rect roi2)
        [DllImport(LIBNAME)]
        private static extern void stereo_StereoBM_setROI2_10(IntPtr nativeObj, int roi2_x, int roi2_y, int roi2_width, int roi2_height);

        // C++: static Ptr_StereoBM cv::StereoBM::create(int numDisparities = 0, int blockSize = 21)
        [DllImport(LIBNAME)]
        private static extern IntPtr stereo_StereoBM_create_10(int numDisparities, int blockSize);
        [DllImport(LIBNAME)]
        private static extern IntPtr stereo_StereoBM_create_11(int numDisparities);
        [DllImport(LIBNAME)]
        private static extern IntPtr stereo_StereoBM_create_12();

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void stereo_StereoBM_delete(IntPtr nativeObj);

    }
}
