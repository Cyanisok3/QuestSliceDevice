
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.PtcloudModule
{
    // C++: class Odometry

    public class Odometry : DisposableOpenCVObject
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
                        ptcloud_Odometry_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal Odometry(IntPtr addr) : base(addr)
        {

        }

        public IntPtr getNativeObjAddr()
        {
            return _nativeObj;
        }

        // internal usage only
        public static Odometry __fromPtr__(IntPtr addr)
        {
            return new Odometry(addr);
        }

        //
        // C++:   cv::Odometry::Odometry()
        //

        public Odometry()
        {

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(ptcloud_Odometry_Odometry_10());

        }

        //
        // C++:   cv::Odometry::Odometry(OdometryType otype)
        //

        public Odometry(int otype)
        {

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(ptcloud_Odometry_Odometry_11(otype));

        }

        //
        // C++:   cv::Odometry::Odometry(OdometryType otype, OdometrySettings settings, OdometryAlgoType algtype)
        //

        public Odometry(int otype, OdometrySettings settings, int algtype)
        {
            settings?.ThrowIfDisposed();

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(ptcloud_Odometry_Odometry_12(otype, settings.getNativeObjAddr(), algtype));

        }

        //
        // C++:  void cv::Odometry::prepareFrame(OdometryFrame frame)
        //

        /// <remarks>
        ///  Prepare frame for odometry calculation
        /// </remarks>
        /// <param name="frame">
        /// odometry prepare this frame as src frame and dst frame simultaneously
        /// </param>
        public void prepareFrame(OdometryFrame frame)
        {
            ThrowIfDisposed();
            frame?.ThrowIfDisposed();

            ptcloud_Odometry_prepareFrame_10(_nativeObj, frame.getNativeObjAddr());

        }

        //
        // C++:  void cv::Odometry::prepareFrames(OdometryFrame srcFrame, OdometryFrame dstFrame)
        //

        /// <remarks>
        ///  Prepare frame for odometry calculation
        /// </remarks>
        /// <param name="srcFrame">
        /// frame will be prepared as src frame ("original" image)
        /// </param>
        /// <param name="dstFrame">
        /// frame will be prepared as dsr frame ("rotated" image)
        /// </param>
        public void prepareFrames(OdometryFrame srcFrame, OdometryFrame dstFrame)
        {
            ThrowIfDisposed();
            srcFrame?.ThrowIfDisposed();
            dstFrame?.ThrowIfDisposed();

            ptcloud_Odometry_prepareFrames_10(_nativeObj, srcFrame.getNativeObjAddr(), dstFrame.getNativeObjAddr());

        }

        //
        // C++:  bool cv::Odometry::compute(OdometryFrame srcFrame, OdometryFrame dstFrame, Mat& Rt)
        //

        /// <remarks>
        ///  Compute Rigid Transformation between two frames so that Rt * src = dst
        ///         Both frames, source and destination, should have been prepared by calling prepareFrame() first
        /// </remarks>
        /// <param name="srcFrame">
        /// src frame ("original" image)
        /// </param>
        /// <param name="dstFrame">
        /// dst frame ("rotated" image)
        /// </param>
        /// <param name="Rt">
        /// Rigid transformation, which will be calculated, in form:
        ///         { R_11 R_12 R_13 t_1
        ///           R_21 R_22 R_23 t_2
        ///           R_31 R_32 R_33 t_3
        ///           0    0    0    1  }
        /// </param>
        /// <returns>
        ///  true on success, false if failed to find the transformation
        /// </returns>
        public bool compute(OdometryFrame srcFrame, OdometryFrame dstFrame, Mat Rt)
        {
            ThrowIfDisposed();
            srcFrame?.ThrowIfDisposed();
            dstFrame?.ThrowIfDisposed();
            Rt?.ThrowIfDisposed();

            return ptcloud_Odometry_compute_10(_nativeObj, srcFrame.getNativeObjAddr(), dstFrame.getNativeObjAddr(), Rt._nativeObj);

        }

        //
        // C++:  bool cv::Odometry::compute(Mat srcDepth, Mat dstDepth, Mat& Rt)
        //

        /// <summary>
        ///  Compute Rigid Transformation between two frames so that Rt * src = dst
        /// </summary>
        /// <param name="srcDepth">
        /// source depth ("original" image)
        /// </param>
        /// <param name="dstDepth">
        /// destination depth ("rotated" image)
        /// </param>
        /// <param name="Rt">
        /// Rigid transformation, which will be calculated, in form:
        ///         { R_11 R_12 R_13 t_1
        ///           R_21 R_22 R_23 t_2
        ///           R_31 R_32 R_33 t_3
        ///           0    0    0    1  }
        /// </param>
        /// <returns>
        ///  true on success, false if failed to find the transformation
        /// </returns>
        public bool compute(Mat srcDepth, Mat dstDepth, Mat Rt)
        {
            ThrowIfDisposed();
            srcDepth?.ThrowIfDisposed();
            dstDepth?.ThrowIfDisposed();
            Rt?.ThrowIfDisposed();

            return ptcloud_Odometry_compute_11(_nativeObj, srcDepth._nativeObj, dstDepth._nativeObj, Rt._nativeObj);

        }

        //
        // C++:  bool cv::Odometry::compute(Mat srcDepth, Mat srcRGB, Mat dstDepth, Mat dstRGB, Mat& Rt)
        //

        /// <summary>
        ///  Compute Rigid Transformation between two frames so that Rt * src = dst
        /// </summary>
        /// <param name="srcDepth">
        /// source depth ("original" image)
        /// </param>
        /// <param name="srcRGB">
        /// source RGB
        /// </param>
        /// <param name="dstDepth">
        /// destination depth ("rotated" image)
        /// </param>
        /// <param name="dstRGB">
        /// destination RGB
        /// </param>
        /// <param name="Rt">
        /// Rigid transformation, which will be calculated, in form:
        ///         { R_11 R_12 R_13 t_1
        ///           R_21 R_22 R_23 t_2
        ///           R_31 R_32 R_33 t_3
        ///           0    0    0    1  }
        /// </param>
        /// <returns>
        ///  true on success, false if failed to find the transformation
        /// </returns>
        public bool compute(Mat srcDepth, Mat srcRGB, Mat dstDepth, Mat dstRGB, Mat Rt)
        {
            ThrowIfDisposed();
            srcDepth?.ThrowIfDisposed();
            srcRGB?.ThrowIfDisposed();
            dstDepth?.ThrowIfDisposed();
            dstRGB?.ThrowIfDisposed();
            Rt?.ThrowIfDisposed();

            return ptcloud_Odometry_compute_12(_nativeObj, srcDepth._nativeObj, srcRGB._nativeObj, dstDepth._nativeObj, dstRGB._nativeObj, Rt._nativeObj);

        }

        //
        // C++:  Ptr_RgbdNormals cv::Odometry::getNormalsComputer()
        //

        /// <summary>
        ///  Get the normals computer object used for normals calculation (if presented).
        ///         The normals computer is generated at first need during prepareFrame when normals are required for the ICP algorithm
        ///         but not presented by a user. Re-generated each time the related settings change or a new frame arrives with the different size.
        /// </summary>
        public RgbdNormals getNormalsComputer()
        {
            ThrowIfDisposed();

            return RgbdNormals.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(ptcloud_Odometry_getNormalsComputer_10(_nativeObj)));

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:   cv::Odometry::Odometry()
        [DllImport(LIBNAME)]
        private static extern IntPtr ptcloud_Odometry_Odometry_10();

        // C++:   cv::Odometry::Odometry(OdometryType otype)
        [DllImport(LIBNAME)]
        private static extern IntPtr ptcloud_Odometry_Odometry_11(int otype);

        // C++:   cv::Odometry::Odometry(OdometryType otype, OdometrySettings settings, OdometryAlgoType algtype)
        [DllImport(LIBNAME)]
        private static extern IntPtr ptcloud_Odometry_Odometry_12(int otype, IntPtr settings_nativeObj, int algtype);

        // C++:  void cv::Odometry::prepareFrame(OdometryFrame frame)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Odometry_prepareFrame_10(IntPtr nativeObj, IntPtr frame_nativeObj);

        // C++:  void cv::Odometry::prepareFrames(OdometryFrame srcFrame, OdometryFrame dstFrame)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Odometry_prepareFrames_10(IntPtr nativeObj, IntPtr srcFrame_nativeObj, IntPtr dstFrame_nativeObj);

        // C++:  bool cv::Odometry::compute(OdometryFrame srcFrame, OdometryFrame dstFrame, Mat& Rt)
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool ptcloud_Odometry_compute_10(IntPtr nativeObj, IntPtr srcFrame_nativeObj, IntPtr dstFrame_nativeObj, IntPtr Rt_nativeObj);

        // C++:  bool cv::Odometry::compute(Mat srcDepth, Mat dstDepth, Mat& Rt)
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool ptcloud_Odometry_compute_11(IntPtr nativeObj, IntPtr srcDepth_nativeObj, IntPtr dstDepth_nativeObj, IntPtr Rt_nativeObj);

        // C++:  bool cv::Odometry::compute(Mat srcDepth, Mat srcRGB, Mat dstDepth, Mat dstRGB, Mat& Rt)
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool ptcloud_Odometry_compute_12(IntPtr nativeObj, IntPtr srcDepth_nativeObj, IntPtr srcRGB_nativeObj, IntPtr dstDepth_nativeObj, IntPtr dstRGB_nativeObj, IntPtr Rt_nativeObj);

        // C++:  Ptr_RgbdNormals cv::Odometry::getNormalsComputer()
        [DllImport(LIBNAME)]
        private static extern IntPtr ptcloud_Odometry_getNormalsComputer_10(IntPtr nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Odometry_delete(IntPtr nativeObj);

    }
}
