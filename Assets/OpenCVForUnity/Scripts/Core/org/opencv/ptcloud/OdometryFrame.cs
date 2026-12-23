
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.PtcloudModule
{
    // C++: class OdometryFrame
    /// <summary>
    ///  An object that keeps per-frame data for Odometry algorithms from user-provided images to algorithm-specific precalculated data.
    ///     When not empty, it contains a depth image, a mask of valid pixels and a set of pyramids generated from that data.
    ///     A BGR/Gray image and normals are optional.
    ///     OdometryFrame is made to be used together with Odometry class to reuse precalculated data between Rt data calculations.
    ///     A correct way to do that is to call Odometry::prepareFrames() on prev and next frames and then pass them to Odometry::compute() method.
    /// </summary>
    public class OdometryFrame : DisposableOpenCVObject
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
                        ptcloud_OdometryFrame_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal OdometryFrame(IntPtr addr) : base(addr)
        {

        }

        public IntPtr getNativeObjAddr()
        {
            return _nativeObj;
        }

        // internal usage only
        public static OdometryFrame __fromPtr__(IntPtr addr)
        {
            return new OdometryFrame(addr);
        }

        //
        // C++:   cv::OdometryFrame::OdometryFrame(Mat depth = Mat(), Mat image = Mat(), Mat mask = Mat(), Mat normals = Mat())
        //

        /// <summary>
        ///  Construct a new OdometryFrame object. All non-empty images should have the same size.
        /// </summary>
        /// <param name="depth">
        /// A depth image, should be CV_8UC1
        /// </param>
        /// <param name="image">
        /// An BGR or grayscale image (or noArray() if it's not required for used ICP algorithm).
        ///         Should be CV_8UC3 or CV_8C4 if it's BGR image or CV_8UC1 if it's grayscale. If it's BGR then it's converted to grayscale
        ///         image automatically.
        /// </param>
        /// <param name="mask">
        /// A user-provided mask of valid pixels, should be CV_8UC1
        /// </param>
        /// <param name="normals">
        /// A user-provided normals to the depth surface, should be CV_32FC4
        /// </param>
        public OdometryFrame(Mat depth, Mat image, Mat mask, Mat normals)
        {
            depth?.ThrowIfDisposed();
            image?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            normals?.ThrowIfDisposed();

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(ptcloud_OdometryFrame_OdometryFrame_10(depth._nativeObj, image._nativeObj, mask._nativeObj, normals._nativeObj));

        }

        /// <summary>
        ///  Construct a new OdometryFrame object. All non-empty images should have the same size.
        /// </summary>
        /// <param name="depth">
        /// A depth image, should be CV_8UC1
        /// </param>
        /// <param name="image">
        /// An BGR or grayscale image (or noArray() if it's not required for used ICP algorithm).
        ///         Should be CV_8UC3 or CV_8C4 if it's BGR image or CV_8UC1 if it's grayscale. If it's BGR then it's converted to grayscale
        ///         image automatically.
        /// </param>
        /// <param name="mask">
        /// A user-provided mask of valid pixels, should be CV_8UC1
        /// </param>
        /// <param name="normals">
        /// A user-provided normals to the depth surface, should be CV_32FC4
        /// </param>
        public OdometryFrame(Mat depth, Mat image, Mat mask)
        {
            depth?.ThrowIfDisposed();
            image?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(ptcloud_OdometryFrame_OdometryFrame_11(depth._nativeObj, image._nativeObj, mask._nativeObj));

        }

        /// <summary>
        ///  Construct a new OdometryFrame object. All non-empty images should have the same size.
        /// </summary>
        /// <param name="depth">
        /// A depth image, should be CV_8UC1
        /// </param>
        /// <param name="image">
        /// An BGR or grayscale image (or noArray() if it's not required for used ICP algorithm).
        ///         Should be CV_8UC3 or CV_8C4 if it's BGR image or CV_8UC1 if it's grayscale. If it's BGR then it's converted to grayscale
        ///         image automatically.
        /// </param>
        /// <param name="mask">
        /// A user-provided mask of valid pixels, should be CV_8UC1
        /// </param>
        /// <param name="normals">
        /// A user-provided normals to the depth surface, should be CV_32FC4
        /// </param>
        public OdometryFrame(Mat depth, Mat image)
        {
            depth?.ThrowIfDisposed();
            image?.ThrowIfDisposed();

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(ptcloud_OdometryFrame_OdometryFrame_12(depth._nativeObj, image._nativeObj));

        }

        /// <summary>
        ///  Construct a new OdometryFrame object. All non-empty images should have the same size.
        /// </summary>
        /// <param name="depth">
        /// A depth image, should be CV_8UC1
        /// </param>
        /// <param name="image">
        /// An BGR or grayscale image (or noArray() if it's not required for used ICP algorithm).
        ///         Should be CV_8UC3 or CV_8C4 if it's BGR image or CV_8UC1 if it's grayscale. If it's BGR then it's converted to grayscale
        ///         image automatically.
        /// </param>
        /// <param name="mask">
        /// A user-provided mask of valid pixels, should be CV_8UC1
        /// </param>
        /// <param name="normals">
        /// A user-provided normals to the depth surface, should be CV_32FC4
        /// </param>
        public OdometryFrame(Mat depth)
        {
            depth?.ThrowIfDisposed();

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(ptcloud_OdometryFrame_OdometryFrame_13(depth._nativeObj));

        }

        /// <summary>
        ///  Construct a new OdometryFrame object. All non-empty images should have the same size.
        /// </summary>
        /// <param name="depth">
        /// A depth image, should be CV_8UC1
        /// </param>
        /// <param name="image">
        /// An BGR or grayscale image (or noArray() if it's not required for used ICP algorithm).
        ///         Should be CV_8UC3 or CV_8C4 if it's BGR image or CV_8UC1 if it's grayscale. If it's BGR then it's converted to grayscale
        ///         image automatically.
        /// </param>
        /// <param name="mask">
        /// A user-provided mask of valid pixels, should be CV_8UC1
        /// </param>
        /// <param name="normals">
        /// A user-provided normals to the depth surface, should be CV_32FC4
        /// </param>
        public OdometryFrame()
        {

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(ptcloud_OdometryFrame_OdometryFrame_14());

        }

        //
        // C++:  void cv::OdometryFrame::getImage(Mat& image)
        //

        /// <summary>
        ///  Get the original user-provided BGR/Gray image
        /// </summary>
        /// <param name="image">
        /// Output image
        /// </param>
        public void getImage(Mat image)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();

            ptcloud_OdometryFrame_getImage_10(_nativeObj, image._nativeObj);

        }

        //
        // C++:  void cv::OdometryFrame::getGrayImage(Mat& image)
        //

        /// <summary>
        ///  Get the gray image generated from the user-provided BGR/Gray image
        /// </summary>
        /// <param name="image">
        /// Output image
        /// </param>
        public void getGrayImage(Mat image)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();

            ptcloud_OdometryFrame_getGrayImage_10(_nativeObj, image._nativeObj);

        }

        //
        // C++:  void cv::OdometryFrame::getDepth(Mat& depth)
        //

        /// <summary>
        ///  Get the original user-provided depth image
        /// </summary>
        /// <param name="depth">
        /// Output image
        /// </param>
        public void getDepth(Mat depth)
        {
            ThrowIfDisposed();
            depth?.ThrowIfDisposed();

            ptcloud_OdometryFrame_getDepth_10(_nativeObj, depth._nativeObj);

        }

        //
        // C++:  void cv::OdometryFrame::getProcessedDepth(Mat& depth)
        //

        /// <summary>
        ///  Get the depth image generated from the user-provided one after conversion, rescale or filtering for ICP algorithm needs
        /// </summary>
        /// <param name="depth">
        /// Output image
        /// </param>
        public void getProcessedDepth(Mat depth)
        {
            ThrowIfDisposed();
            depth?.ThrowIfDisposed();

            ptcloud_OdometryFrame_getProcessedDepth_10(_nativeObj, depth._nativeObj);

        }

        //
        // C++:  void cv::OdometryFrame::getMask(Mat& mask)
        //

        /// <summary>
        ///  Get the valid pixels mask generated for the ICP calculations intersected with the user-provided mask
        /// </summary>
        /// <param name="mask">
        /// Output image
        /// </param>
        public void getMask(Mat mask)
        {
            ThrowIfDisposed();
            mask?.ThrowIfDisposed();

            ptcloud_OdometryFrame_getMask_10(_nativeObj, mask._nativeObj);

        }

        //
        // C++:  void cv::OdometryFrame::getNormals(Mat& normals)
        //

        /// <summary>
        ///  Get the normals image either generated for the ICP calculations or user-provided
        /// </summary>
        /// <param name="normals">
        /// Output image
        /// </param>
        public void getNormals(Mat normals)
        {
            ThrowIfDisposed();
            normals?.ThrowIfDisposed();

            ptcloud_OdometryFrame_getNormals_10(_nativeObj, normals._nativeObj);

        }

        //
        // C++:  int cv::OdometryFrame::getPyramidLevels()
        //

        /// <summary>
        ///  Get the amount of levels in pyramids (all of them if not empty should have the same number of levels)
        ///         or 0 if no pyramids were prepared yet
        /// </summary>
        public int getPyramidLevels()
        {
            ThrowIfDisposed();

            return ptcloud_OdometryFrame_getPyramidLevels_10(_nativeObj);

        }

        //
        // C++:  void cv::OdometryFrame::getPyramidAt(Mat& img, OdometryFramePyramidType pyrType, size_t level)
        //

        /// <summary>
        ///  Get the image generated for the ICP calculations from one of the pyramids specified by pyrType. Returns empty image if
        ///         the pyramid is empty or there's no such pyramid level
        /// </summary>
        /// <param name="img">
        /// Output image
        /// </param>
        /// <param name="pyrType">
        /// Type of pyramid
        /// </param>
        /// <param name="level">
        /// Level in the pyramid
        /// </param>
        public void getPyramidAt(Mat img, int pyrType, long level)
        {
            ThrowIfDisposed();
            img?.ThrowIfDisposed();

            ptcloud_OdometryFrame_getPyramidAt_10(_nativeObj, img._nativeObj, pyrType, level);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:   cv::OdometryFrame::OdometryFrame(Mat depth = Mat(), Mat image = Mat(), Mat mask = Mat(), Mat normals = Mat())
        [DllImport(LIBNAME)]
        private static extern IntPtr ptcloud_OdometryFrame_OdometryFrame_10(IntPtr depth_nativeObj, IntPtr image_nativeObj, IntPtr mask_nativeObj, IntPtr normals_nativeObj);
        [DllImport(LIBNAME)]
        private static extern IntPtr ptcloud_OdometryFrame_OdometryFrame_11(IntPtr depth_nativeObj, IntPtr image_nativeObj, IntPtr mask_nativeObj);
        [DllImport(LIBNAME)]
        private static extern IntPtr ptcloud_OdometryFrame_OdometryFrame_12(IntPtr depth_nativeObj, IntPtr image_nativeObj);
        [DllImport(LIBNAME)]
        private static extern IntPtr ptcloud_OdometryFrame_OdometryFrame_13(IntPtr depth_nativeObj);
        [DllImport(LIBNAME)]
        private static extern IntPtr ptcloud_OdometryFrame_OdometryFrame_14();

        // C++:  void cv::OdometryFrame::getImage(Mat& image)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometryFrame_getImage_10(IntPtr nativeObj, IntPtr image_nativeObj);

        // C++:  void cv::OdometryFrame::getGrayImage(Mat& image)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometryFrame_getGrayImage_10(IntPtr nativeObj, IntPtr image_nativeObj);

        // C++:  void cv::OdometryFrame::getDepth(Mat& depth)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometryFrame_getDepth_10(IntPtr nativeObj, IntPtr depth_nativeObj);

        // C++:  void cv::OdometryFrame::getProcessedDepth(Mat& depth)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometryFrame_getProcessedDepth_10(IntPtr nativeObj, IntPtr depth_nativeObj);

        // C++:  void cv::OdometryFrame::getMask(Mat& mask)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometryFrame_getMask_10(IntPtr nativeObj, IntPtr mask_nativeObj);

        // C++:  void cv::OdometryFrame::getNormals(Mat& normals)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometryFrame_getNormals_10(IntPtr nativeObj, IntPtr normals_nativeObj);

        // C++:  int cv::OdometryFrame::getPyramidLevels()
        [DllImport(LIBNAME)]
        private static extern int ptcloud_OdometryFrame_getPyramidLevels_10(IntPtr nativeObj);

        // C++:  void cv::OdometryFrame::getPyramidAt(Mat& img, OdometryFramePyramidType pyrType, size_t level)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometryFrame_getPyramidAt_10(IntPtr nativeObj, IntPtr img_nativeObj, int pyrType, long level);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometryFrame_delete(IntPtr nativeObj);

    }
}
