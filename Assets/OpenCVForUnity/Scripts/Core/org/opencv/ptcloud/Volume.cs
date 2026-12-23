
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.PtcloudModule
{
    // C++: class Volume

    public class Volume : DisposableOpenCVObject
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
                        ptcloud_Volume_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal Volume(IntPtr addr) : base(addr)
        {

        }

        public IntPtr getNativeObjAddr()
        {
            return _nativeObj;
        }

        // internal usage only
        public static Volume __fromPtr__(IntPtr addr)
        {
            return new Volume(addr);
        }

        /// <summary>
        /// C++: enum BoundingBoxPrecision (cv.Volume.BoundingBoxPrecision)
        /// </summary>
        public const int VOLUME_UNIT = 0;

        /// <summary>
        /// C++: enum BoundingBoxPrecision (cv.Volume.BoundingBoxPrecision)
        /// </summary>
        public const int VOXEL = 1;

        //
        // C++:   cv::Volume::Volume(VolumeType vtype = VolumeType::TSDF, VolumeSettings settings = VolumeSettings(VolumeType::TSDF))
        //

        /// <summary>
        ///  Constructor of custom volume.
        /// </summary>
        /// <param name="vtype">
        /// the volume type [TSDF, HashTSDF, ColorTSDF, ColorHashTSDF].
        /// </param>
        /// <param name="settings">
        /// the custom settings for volume.
        /// </param>
        public Volume(int vtype, VolumeSettings settings)
        {
            settings?.ThrowIfDisposed();

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(ptcloud_Volume_Volume_10(vtype, settings.getNativeObjAddr()));

        }

        /// <summary>
        ///  Constructor of custom volume.
        /// </summary>
        /// <param name="vtype">
        /// the volume type [TSDF, HashTSDF, ColorTSDF, ColorHashTSDF].
        /// </param>
        /// <param name="settings">
        /// the custom settings for volume.
        /// </param>
        public Volume(int vtype)
        {

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(ptcloud_Volume_Volume_11(vtype));

        }

        /// <summary>
        ///  Constructor of custom volume.
        /// </summary>
        /// <param name="vtype">
        /// the volume type [TSDF, HashTSDF, ColorTSDF, ColorHashTSDF].
        /// </param>
        /// <param name="settings">
        /// the custom settings for volume.
        /// </param>
        public Volume()
        {

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(ptcloud_Volume_Volume_12());

        }

        //
        // C++:  void cv::Volume::integrate(OdometryFrame frame, Mat pose)
        //

        /// <summary>
        ///  Integrates the input data to the volume.
        /// </summary>
        /// <remarks>
        ///      Camera intrinsics are taken from volume settings structure.
        /// </remarks>
        /// <param name="frame">
        /// the object from which to take depth and image data.
        ///        For color TSDF a depth data should be registered with color data, i.e. have the same intrinsics &amp; camera pose.
        ///        This can be done using function registerDepth() from 3d module.
        /// </param>
        /// <param name="pose">
        /// the pose of camera in global coordinates.
        /// </param>
        public void integrateFrame(OdometryFrame frame, Mat pose)
        {
            ThrowIfDisposed();
            frame?.ThrowIfDisposed();
            pose?.ThrowIfDisposed();

            ptcloud_Volume_integrateFrame_10(_nativeObj, frame.getNativeObjAddr(), pose._nativeObj);

        }

        //
        // C++:  void cv::Volume::integrate(Mat depth, Mat pose)
        //

        /// <summary>
        ///  Integrates the input data to the volume.
        /// </summary>
        /// <remarks>
        ///      Camera intrinsics are taken from volume settings structure.
        /// </remarks>
        /// <param name="depth">
        /// the depth image.
        /// </param>
        /// <param name="pose">
        /// the pose of camera in global coordinates.
        /// </param>
        public void integrate(Mat depth, Mat pose)
        {
            ThrowIfDisposed();
            depth?.ThrowIfDisposed();
            pose?.ThrowIfDisposed();

            ptcloud_Volume_integrate_10(_nativeObj, depth._nativeObj, pose._nativeObj);

        }

        //
        // C++:  void cv::Volume::integrate(Mat depth, Mat image, Mat pose)
        //

        /// <summary>
        ///  Integrates the input data to the volume.
        /// </summary>
        /// <remarks>
        ///      Camera intrinsics are taken from volume settings structure.
        /// </remarks>
        /// <param name="depth">
        /// the depth image.
        /// </param>
        /// <param name="image">
        /// the color image (only for ColorTSDF and ColorHashTSDF).
        ///        For color TSDF a depth data should be registered with color data, i.e. have the same intrinsics &amp; camera pose.
        ///        This can be done using function registerDepth() from 3d module.
        /// </param>
        /// <param name="pose">
        /// the pose of camera in global coordinates.
        /// </param>
        public void integrateColor(Mat depth, Mat image, Mat pose)
        {
            ThrowIfDisposed();
            depth?.ThrowIfDisposed();
            image?.ThrowIfDisposed();
            pose?.ThrowIfDisposed();

            ptcloud_Volume_integrateColor_10(_nativeObj, depth._nativeObj, image._nativeObj, pose._nativeObj);

        }

        //
        // C++:  void cv::Volume::raycast(Mat cameraPose, Mat& points, Mat& normals)
        //

        /// <summary>
        ///  Renders the volume contents into an image. The resulting points and normals are in camera's coordinate system.
        /// </summary>
        /// <remarks>
        ///      Rendered image size and camera intrinsics are taken from volume settings structure.
        /// </remarks>
        /// <param name="cameraPose">
        /// the pose of camera in global coordinates.
        /// </param>
        /// <param name="points">
        /// image to store rendered points.
        /// </param>
        /// <param name="normals">
        /// image to store rendered normals corresponding to points.
        /// </param>
        public void raycast(Mat cameraPose, Mat points, Mat normals)
        {
            ThrowIfDisposed();
            cameraPose?.ThrowIfDisposed();
            points?.ThrowIfDisposed();
            normals?.ThrowIfDisposed();

            ptcloud_Volume_raycast_10(_nativeObj, cameraPose._nativeObj, points._nativeObj, normals._nativeObj);

        }

        //
        // C++:  void cv::Volume::raycast(Mat cameraPose, Mat& points, Mat& normals, Mat& colors)
        //

        /// <summary>
        ///  Renders the volume contents into an image. The resulting points and normals are in camera's coordinate system.
        /// </summary>
        /// <remarks>
        ///      Rendered image size and camera intrinsics are taken from volume settings structure.
        /// </remarks>
        /// <param name="cameraPose">
        /// the pose of camera in global coordinates.
        /// </param>
        /// <param name="points">
        /// image to store rendered points.
        /// </param>
        /// <param name="normals">
        /// image to store rendered normals corresponding to points.
        /// </param>
        /// <param name="colors">
        /// image to store rendered colors corresponding to points (only for ColorTSDF and ColorHashTSDF).
        /// </param>
        public void raycastColor(Mat cameraPose, Mat points, Mat normals, Mat colors)
        {
            ThrowIfDisposed();
            cameraPose?.ThrowIfDisposed();
            points?.ThrowIfDisposed();
            normals?.ThrowIfDisposed();
            colors?.ThrowIfDisposed();

            ptcloud_Volume_raycastColor_10(_nativeObj, cameraPose._nativeObj, points._nativeObj, normals._nativeObj, colors._nativeObj);

        }

        //
        // C++:  void cv::Volume::raycast(Mat cameraPose, int height, int width, Mat K, Mat& points, Mat& normals)
        //

        /// <summary>
        ///  Renders the volume contents into an image. The resulting points and normals are in camera's coordinate system.
        /// </summary>
        /// <remarks>
        ///      Rendered image size and camera intrinsics are taken from volume settings structure.
        /// </remarks>
        /// <param name="cameraPose">
        /// the pose of camera in global coordinates.
        /// </param>
        /// <param name="height">
        /// the height of result image
        /// </param>
        /// <param name="width">
        /// the width of result image
        /// </param>
        /// <param name="K">
        /// camera raycast intrinsics
        /// </param>
        /// <param name="points">
        /// image to store rendered points.
        /// </param>
        /// <param name="normals">
        /// image to store rendered normals corresponding to points.
        /// </param>
        public void raycastEx(Mat cameraPose, int height, int width, Mat K, Mat points, Mat normals)
        {
            ThrowIfDisposed();
            cameraPose?.ThrowIfDisposed();
            K?.ThrowIfDisposed();
            points?.ThrowIfDisposed();
            normals?.ThrowIfDisposed();

            ptcloud_Volume_raycastEx_10(_nativeObj, cameraPose._nativeObj, height, width, K._nativeObj, points._nativeObj, normals._nativeObj);

        }

        //
        // C++:  void cv::Volume::raycast(Mat cameraPose, int height, int width, Mat K, Mat& points, Mat& normals, Mat& colors)
        //

        /// <summary>
        ///  Renders the volume contents into an image. The resulting points and normals are in camera's coordinate system.
        /// </summary>
        /// <remarks>
        ///      Rendered image size and camera intrinsics are taken from volume settings structure.
        /// </remarks>
        /// <param name="cameraPose">
        /// the pose of camera in global coordinates.
        /// </param>
        /// <param name="height">
        /// the height of result image
        /// </param>
        /// <param name="width">
        /// the width of result image
        /// </param>
        /// <param name="K">
        /// camera raycast intrinsics
        /// </param>
        /// <param name="points">
        /// image to store rendered points.
        /// </param>
        /// <param name="normals">
        /// image to store rendered normals corresponding to points.
        /// </param>
        /// <param name="colors">
        /// image to store rendered colors corresponding to points (only for ColorTSDF and ColorHashTSDF).
        /// </param>
        public void raycastExColor(Mat cameraPose, int height, int width, Mat K, Mat points, Mat normals, Mat colors)
        {
            ThrowIfDisposed();
            cameraPose?.ThrowIfDisposed();
            K?.ThrowIfDisposed();
            points?.ThrowIfDisposed();
            normals?.ThrowIfDisposed();
            colors?.ThrowIfDisposed();

            ptcloud_Volume_raycastExColor_10(_nativeObj, cameraPose._nativeObj, height, width, K._nativeObj, points._nativeObj, normals._nativeObj, colors._nativeObj);

        }

        //
        // C++:  void cv::Volume::fetchNormals(Mat points, Mat& normals)
        //

        /// <summary>
        ///  Extract the all data from volume.
        /// </summary>
        /// <param name="points">
        /// the input exist point.
        /// </param>
        /// <param name="normals">
        /// the storage of normals (corresponding to input points) in the image.
        /// </param>
        public void fetchNormals(Mat points, Mat normals)
        {
            ThrowIfDisposed();
            points?.ThrowIfDisposed();
            normals?.ThrowIfDisposed();

            ptcloud_Volume_fetchNormals_10(_nativeObj, points._nativeObj, normals._nativeObj);

        }

        //
        // C++:  void cv::Volume::fetchPointsNormals(Mat& points, Mat& normals)
        //

        /// <summary>
        ///  Extract the all data from volume.
        /// </summary>
        /// <param name="points">
        /// the storage of all points.
        /// </param>
        /// <param name="normals">
        /// the storage of all normals, corresponding to points.
        /// </param>
        public void fetchPointsNormals(Mat points, Mat normals)
        {
            ThrowIfDisposed();
            points?.ThrowIfDisposed();
            normals?.ThrowIfDisposed();

            ptcloud_Volume_fetchPointsNormals_10(_nativeObj, points._nativeObj, normals._nativeObj);

        }

        //
        // C++:  void cv::Volume::fetchPointsNormalsColors(Mat& points, Mat& normals, Mat& colors)
        //

        /// <summary>
        ///  Extract the all data from volume.
        /// </summary>
        /// <param name="points">
        /// the storage of all points.
        /// </param>
        /// <param name="normals">
        /// the storage of all normals, corresponding to points.
        /// </param>
        /// <param name="colors">
        /// the storage of all colors, corresponding to points (only for ColorTSDF and ColorHashTSDF).
        /// </param>
        public void fetchPointsNormalsColors(Mat points, Mat normals, Mat colors)
        {
            ThrowIfDisposed();
            points?.ThrowIfDisposed();
            normals?.ThrowIfDisposed();
            colors?.ThrowIfDisposed();

            ptcloud_Volume_fetchPointsNormalsColors_10(_nativeObj, points._nativeObj, normals._nativeObj, colors._nativeObj);

        }

        //
        // C++:  void cv::Volume::reset()
        //

        /// <summary>
        ///  clear all data in volume.
        /// </summary>
        public void reset()
        {
            ThrowIfDisposed();

            ptcloud_Volume_reset_10(_nativeObj);

        }

        //
        // C++:  int cv::Volume::getVisibleBlocks()
        //

        /// <summary>
        ///  return visible blocks in volume.
        /// </summary>
        public int getVisibleBlocks()
        {
            ThrowIfDisposed();

            return ptcloud_Volume_getVisibleBlocks_10(_nativeObj);

        }

        //
        // C++:  size_t cv::Volume::getTotalVolumeUnits()
        //

        /// <summary>
        ///  return number of volume units in volume.
        /// </summary>
        public long getTotalVolumeUnits()
        {
            ThrowIfDisposed();

            return ptcloud_Volume_getTotalVolumeUnits_10(_nativeObj);

        }

        //
        // C++:  void cv::Volume::getBoundingBox(Mat& bb, int precision)
        //

        /// <summary>
        ///  Gets bounding box in volume coordinates with given precision:
        ///         VOLUME_UNIT - up to volume unit
        ///         VOXEL - up to voxel (currently not supported)
        /// </summary>
        /// <param name="bb">
        /// 6-float 1d array containing (min_x, min_y, min_z, max_x, max_y, max_z) in volume coordinates
        /// </param>
        /// <param name="precision">
        /// bounding box calculation precision
        /// </param>
        public void getBoundingBox(Mat bb, int precision)
        {
            ThrowIfDisposed();
            bb?.ThrowIfDisposed();

            ptcloud_Volume_getBoundingBox_10(_nativeObj, bb._nativeObj, precision);

        }

        //
        // C++:  void cv::Volume::setEnableGrowth(bool v)
        //

        /// <summary>
        ///  Enables or disables new volume unit allocation during integration.
        ///         Makes sense for HashTSDF and ColorHashTSDF only.
        /// </summary>
        public void setEnableGrowth(bool v)
        {
            ThrowIfDisposed();

            ptcloud_Volume_setEnableGrowth_10(_nativeObj, v);

        }

        //
        // C++:  bool cv::Volume::getEnableGrowth()
        //

        /// <summary>
        ///  Returns if new volume units are allocated during integration or not.
        ///         Makes sense for HashTSDF and ColorHashTSDF only.
        /// </summary>
        public bool getEnableGrowth()
        {
            ThrowIfDisposed();

            return ptcloud_Volume_getEnableGrowth_10(_nativeObj);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:   cv::Volume::Volume(VolumeType vtype = VolumeType::TSDF, VolumeSettings settings = VolumeSettings(VolumeType::TSDF))
        [DllImport(LIBNAME)]
        private static extern IntPtr ptcloud_Volume_Volume_10(int vtype, IntPtr settings_nativeObj);
        [DllImport(LIBNAME)]
        private static extern IntPtr ptcloud_Volume_Volume_11(int vtype);
        [DllImport(LIBNAME)]
        private static extern IntPtr ptcloud_Volume_Volume_12();

        // C++:  void cv::Volume::integrate(OdometryFrame frame, Mat pose)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Volume_integrateFrame_10(IntPtr nativeObj, IntPtr frame_nativeObj, IntPtr pose_nativeObj);

        // C++:  void cv::Volume::integrate(Mat depth, Mat pose)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Volume_integrate_10(IntPtr nativeObj, IntPtr depth_nativeObj, IntPtr pose_nativeObj);

        // C++:  void cv::Volume::integrate(Mat depth, Mat image, Mat pose)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Volume_integrateColor_10(IntPtr nativeObj, IntPtr depth_nativeObj, IntPtr image_nativeObj, IntPtr pose_nativeObj);

        // C++:  void cv::Volume::raycast(Mat cameraPose, Mat& points, Mat& normals)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Volume_raycast_10(IntPtr nativeObj, IntPtr cameraPose_nativeObj, IntPtr points_nativeObj, IntPtr normals_nativeObj);

        // C++:  void cv::Volume::raycast(Mat cameraPose, Mat& points, Mat& normals, Mat& colors)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Volume_raycastColor_10(IntPtr nativeObj, IntPtr cameraPose_nativeObj, IntPtr points_nativeObj, IntPtr normals_nativeObj, IntPtr colors_nativeObj);

        // C++:  void cv::Volume::raycast(Mat cameraPose, int height, int width, Mat K, Mat& points, Mat& normals)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Volume_raycastEx_10(IntPtr nativeObj, IntPtr cameraPose_nativeObj, int height, int width, IntPtr K_nativeObj, IntPtr points_nativeObj, IntPtr normals_nativeObj);

        // C++:  void cv::Volume::raycast(Mat cameraPose, int height, int width, Mat K, Mat& points, Mat& normals, Mat& colors)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Volume_raycastExColor_10(IntPtr nativeObj, IntPtr cameraPose_nativeObj, int height, int width, IntPtr K_nativeObj, IntPtr points_nativeObj, IntPtr normals_nativeObj, IntPtr colors_nativeObj);

        // C++:  void cv::Volume::fetchNormals(Mat points, Mat& normals)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Volume_fetchNormals_10(IntPtr nativeObj, IntPtr points_nativeObj, IntPtr normals_nativeObj);

        // C++:  void cv::Volume::fetchPointsNormals(Mat& points, Mat& normals)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Volume_fetchPointsNormals_10(IntPtr nativeObj, IntPtr points_nativeObj, IntPtr normals_nativeObj);

        // C++:  void cv::Volume::fetchPointsNormalsColors(Mat& points, Mat& normals, Mat& colors)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Volume_fetchPointsNormalsColors_10(IntPtr nativeObj, IntPtr points_nativeObj, IntPtr normals_nativeObj, IntPtr colors_nativeObj);

        // C++:  void cv::Volume::reset()
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Volume_reset_10(IntPtr nativeObj);

        // C++:  int cv::Volume::getVisibleBlocks()
        [DllImport(LIBNAME)]
        private static extern int ptcloud_Volume_getVisibleBlocks_10(IntPtr nativeObj);

        // C++:  size_t cv::Volume::getTotalVolumeUnits()
        [DllImport(LIBNAME)]
        private static extern long ptcloud_Volume_getTotalVolumeUnits_10(IntPtr nativeObj);

        // C++:  void cv::Volume::getBoundingBox(Mat& bb, int precision)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Volume_getBoundingBox_10(IntPtr nativeObj, IntPtr bb_nativeObj, int precision);

        // C++:  void cv::Volume::setEnableGrowth(bool v)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Volume_setEnableGrowth_10(IntPtr nativeObj, [MarshalAs(UnmanagedType.U1)] bool v);

        // C++:  bool cv::Volume::getEnableGrowth()
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool ptcloud_Volume_getEnableGrowth_10(IntPtr nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Volume_delete(IntPtr nativeObj);

    }
}
