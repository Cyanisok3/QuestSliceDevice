
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.FeaturesModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.PtcloudModule
{
    // C++: class VisualOdometry
    /// <summary>
    ///  Monocular visual odometry pipeline.
    /// </summary>
    /// <remarks>
    ///  State machine: NOT_INITIALIZED → INITIALIZING (H/F two-view bootstrap) → TRACKING
    ///  (per-frame PnP + local-map refinement). Tracking failure rewinds to INITIALIZING.
    /// 
    ///  Purely in-memory: feed images with @ref processFrame and read back the trajectory
    ///  and map with @ref getTrajectory / @ref getMap. See samples/slam for driving this
    ///  from a directory of images and writing the result to disk (e.g. COLMAP format).
    /// </remarks>
    public class VisualOdometry : DisposableOpenCVObject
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
                        ptcloud_VisualOdometry_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal VisualOdometry(IntPtr addr) : base(addr)
        {

        }

        public IntPtr getNativeObjAddr()
        {
            return _nativeObj;
        }

        // internal usage only
        public static VisualOdometry __fromPtr__(IntPtr addr)
        {
            return new VisualOdometry(addr);
        }

        //
        // C++: static Ptr_VisualOdometry cv::slam::VisualOdometry::create(Ptr_Feature2D detector, Ptr_DescriptorMatcher matcher, Mat cameraMatrix, Mat distCoeffs = Mat(), OdometryParams _params = OdometryParams())
        //

        public static VisualOdometry create(Feature2D detector, DescriptorMatcher matcher, Mat cameraMatrix, Mat distCoeffs, OdometryParams _params)
        {
            detector?.ThrowIfDisposed();
            matcher?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            _params?.ThrowIfDisposed();

            return VisualOdometry.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(ptcloud_VisualOdometry_create_10(detector.getNativeObjAddr(), matcher.getNativeObjAddr(), cameraMatrix._nativeObj, distCoeffs._nativeObj, _params.getNativeObjAddr())));

        }

        public static VisualOdometry create(Feature2D detector, DescriptorMatcher matcher, Mat cameraMatrix, Mat distCoeffs)
        {
            detector?.ThrowIfDisposed();
            matcher?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();

            return VisualOdometry.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(ptcloud_VisualOdometry_create_11(detector.getNativeObjAddr(), matcher.getNativeObjAddr(), cameraMatrix._nativeObj, distCoeffs._nativeObj)));

        }

        public static VisualOdometry create(Feature2D detector, DescriptorMatcher matcher, Mat cameraMatrix)
        {
            detector?.ThrowIfDisposed();
            matcher?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();

            return VisualOdometry.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(ptcloud_VisualOdometry_create_12(detector.getNativeObjAddr(), matcher.getNativeObjAddr(), cameraMatrix._nativeObj)));

        }

        //
        // C++:  bool cv::slam::VisualOdometry::processFrame(Mat image)
        //

        /// <summary>
        ///  Feed one image. Returns true if a pose was emitted.
        /// </summary>
        public bool processFrame(Mat image)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();

            return ptcloud_VisualOdometry_processFrame_10(_nativeObj, image._nativeObj);

        }

        //
        // C++:  void cv::slam::VisualOdometry::reset()
        //

        /// <summary>
        ///  Reset to NOT_INITIALIZED, clearing map and trajectory.
        /// </summary>
        public void reset()
        {
            ThrowIfDisposed();

            ptcloud_VisualOdometry_reset_10(_nativeObj);

        }

        //
        // C++:  OdometryState cv::slam::VisualOdometry::getState()
        //

        // Return type 'OdometryState' is not supported, skipping the function

        //
        // C++:  Matx44d cv::slam::VisualOdometry::getLastPose()
        //

        // Return type 'Matx44d' is not supported, skipping the function

        //
        // C++:  int cv::slam::VisualOdometry::getNumKeyframes()
        //

        public int getNumKeyframes()
        {
            ThrowIfDisposed();

            return ptcloud_VisualOdometry_getNumKeyframes_10(_nativeObj);

        }

        //
        // C++:  int cv::slam::VisualOdometry::getNumMapPoints()
        //

        public int getNumMapPoints()
        {
            ThrowIfDisposed();

            return ptcloud_VisualOdometry_getNumMapPoints_10(_nativeObj);

        }

        //
        // C++:  vector_Matx44d cv::slam::VisualOdometry::getTrajectory()
        //

        // Return type 'vector_Matx44d' is not supported, skipping the function

        //
        // C++:  OdometryParams cv::slam::VisualOdometry::getParams()
        //

        public OdometryParams getParams()
        {
            ThrowIfDisposed();

            return new OdometryParams(DisposableObject.ThrowIfNullIntPtr(ptcloud_VisualOdometry_getParams_10(_nativeObj)));

        }

        //
        // C++:  void cv::slam::VisualOdometry::setParams(OdometryParams _params)
        //

        public void setParams(OdometryParams _params)
        {
            ThrowIfDisposed();
            _params?.ThrowIfDisposed();

            ptcloud_VisualOdometry_setParams_10(_nativeObj, _params.getNativeObjAddr());

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++: static Ptr_VisualOdometry cv::slam::VisualOdometry::create(Ptr_Feature2D detector, Ptr_DescriptorMatcher matcher, Mat cameraMatrix, Mat distCoeffs = Mat(), OdometryParams _params = OdometryParams())
        [DllImport(LIBNAME)]
        private static extern IntPtr ptcloud_VisualOdometry_create_10(IntPtr detector_nativeObj, IntPtr matcher_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr _params_nativeObj);
        [DllImport(LIBNAME)]
        private static extern IntPtr ptcloud_VisualOdometry_create_11(IntPtr detector_nativeObj, IntPtr matcher_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj);
        [DllImport(LIBNAME)]
        private static extern IntPtr ptcloud_VisualOdometry_create_12(IntPtr detector_nativeObj, IntPtr matcher_nativeObj, IntPtr cameraMatrix_nativeObj);

        // C++:  bool cv::slam::VisualOdometry::processFrame(Mat image)
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool ptcloud_VisualOdometry_processFrame_10(IntPtr nativeObj, IntPtr image_nativeObj);

        // C++:  void cv::slam::VisualOdometry::reset()
        [DllImport(LIBNAME)]
        private static extern void ptcloud_VisualOdometry_reset_10(IntPtr nativeObj);

        // C++:  int cv::slam::VisualOdometry::getNumKeyframes()
        [DllImport(LIBNAME)]
        private static extern int ptcloud_VisualOdometry_getNumKeyframes_10(IntPtr nativeObj);

        // C++:  int cv::slam::VisualOdometry::getNumMapPoints()
        [DllImport(LIBNAME)]
        private static extern int ptcloud_VisualOdometry_getNumMapPoints_10(IntPtr nativeObj);

        // C++:  OdometryParams cv::slam::VisualOdometry::getParams()
        [DllImport(LIBNAME)]
        private static extern IntPtr ptcloud_VisualOdometry_getParams_10(IntPtr nativeObj);

        // C++:  void cv::slam::VisualOdometry::setParams(OdometryParams _params)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_VisualOdometry_setParams_10(IntPtr nativeObj, IntPtr _params_nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void ptcloud_VisualOdometry_delete(IntPtr nativeObj);

    }
}
