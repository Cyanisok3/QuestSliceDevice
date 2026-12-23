
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.PtcloudModule
{
    public partial class Ptcloud
    {

        //
        // C++:  void cv::orientNormals(Mat inputCloud, Mat& normals, Point3f viewpoint)
        //

        /// <summary>
        ///  Flips point-cloud normals so that they face a given viewpoint.
        /// </summary>
        /// <remarks>
        ///     Each normal whose direction points away from @p viewpoint is negated. Useful when the sensor
        ///     position is known. Estimate the normals first with cv::normalEstimate.
        /// </remarks>
        /// <param name="inputCloud">
        /// Input point cloud, 3-channel float array (CV_32FC3), or an Nx3 / 3xN CV_32F matrix.
        /// </param>
        /// <param name="normals">
        /// Per-point normals to orient in place, Nx1 CV_32FC3 (as from cv::normalEstimate).
        /// </param>
        /// <param name="viewpoint">
        /// Point the normals should face towards (e.g. the camera center).
        /// </param>
        public static void orientNormals(Mat inputCloud, Mat normals, in (double x, double y, double z) viewpoint)
        {
            inputCloud?.ThrowIfDisposed();
            normals?.ThrowIfDisposed();

            ptcloud_Ptcloud_orientNormals_10(inputCloud._nativeObj, normals._nativeObj, viewpoint.x, viewpoint.y, viewpoint.z);

        }

        //
        // C++:  void cv::registerDepth(Mat unregisteredCameraMatrix, Mat registeredCameraMatrix, Mat registeredDistCoeffs, Mat Rt, Mat unregisteredDepth, Size outputImagePlaneSize, Mat& registeredDepth, bool depthDilation = false)
        //

        /// <remarks>
        ///  Registers depth data to an external camera
        ///     Registration is performed by creating a depth cloud, transforming the cloud by
        ///     the rigid body transformation between the cameras, and then projecting the
        ///     transformed points into the RGB camera.
        ///    
        ///     uv_rgb = K_rgb * [R | t] * z * inv(K_ir) * uv_ir
        ///    
        ///     Currently does not check for negative depth values.
        /// </remarks>
        /// <param name="unregisteredCameraMatrix">
        /// the camera matrix of the depth camera
        /// </param>
        /// <param name="registeredCameraMatrix">
        /// the camera matrix of the external camera
        /// </param>
        /// <param name="registeredDistCoeffs">
        /// the distortion coefficients of the external camera
        /// </param>
        /// <param name="Rt">
        /// the rigid body transform between the cameras. Transforms points from depth camera frame to external camera frame.
        /// </param>
        /// <param name="unregisteredDepth">
        /// the input depth data
        /// </param>
        /// <param name="outputImagePlaneSize">
        /// the image plane dimensions of the external camera (width, height)
        /// </param>
        /// <param name="registeredDepth">
        /// the result of transforming the depth into the external camera
        /// </param>
        /// <param name="depthDilation">
        /// whether or not the depth is dilated to avoid holes and occlusion errors (optional)
        /// </param>
        public static void registerDepth(Mat unregisteredCameraMatrix, Mat registeredCameraMatrix, Mat registeredDistCoeffs, Mat Rt, Mat unregisteredDepth, in (double width, double height) outputImagePlaneSize, Mat registeredDepth, bool depthDilation)
        {
            unregisteredCameraMatrix?.ThrowIfDisposed();
            registeredCameraMatrix?.ThrowIfDisposed();
            registeredDistCoeffs?.ThrowIfDisposed();
            Rt?.ThrowIfDisposed();
            unregisteredDepth?.ThrowIfDisposed();
            registeredDepth?.ThrowIfDisposed();

            ptcloud_Ptcloud_registerDepth_10(unregisteredCameraMatrix._nativeObj, registeredCameraMatrix._nativeObj, registeredDistCoeffs._nativeObj, Rt._nativeObj, unregisteredDepth._nativeObj, outputImagePlaneSize.width, outputImagePlaneSize.height, registeredDepth._nativeObj, depthDilation);

        }

        /// <remarks>
        ///  Registers depth data to an external camera
        ///     Registration is performed by creating a depth cloud, transforming the cloud by
        ///     the rigid body transformation between the cameras, and then projecting the
        ///     transformed points into the RGB camera.
        ///    
        ///     uv_rgb = K_rgb * [R | t] * z * inv(K_ir) * uv_ir
        ///    
        ///     Currently does not check for negative depth values.
        /// </remarks>
        /// <param name="unregisteredCameraMatrix">
        /// the camera matrix of the depth camera
        /// </param>
        /// <param name="registeredCameraMatrix">
        /// the camera matrix of the external camera
        /// </param>
        /// <param name="registeredDistCoeffs">
        /// the distortion coefficients of the external camera
        /// </param>
        /// <param name="Rt">
        /// the rigid body transform between the cameras. Transforms points from depth camera frame to external camera frame.
        /// </param>
        /// <param name="unregisteredDepth">
        /// the input depth data
        /// </param>
        /// <param name="outputImagePlaneSize">
        /// the image plane dimensions of the external camera (width, height)
        /// </param>
        /// <param name="registeredDepth">
        /// the result of transforming the depth into the external camera
        /// </param>
        /// <param name="depthDilation">
        /// whether or not the depth is dilated to avoid holes and occlusion errors (optional)
        /// </param>
        public static void registerDepth(Mat unregisteredCameraMatrix, Mat registeredCameraMatrix, Mat registeredDistCoeffs, Mat Rt, Mat unregisteredDepth, in (double width, double height) outputImagePlaneSize, Mat registeredDepth)
        {
            unregisteredCameraMatrix?.ThrowIfDisposed();
            registeredCameraMatrix?.ThrowIfDisposed();
            registeredDistCoeffs?.ThrowIfDisposed();
            Rt?.ThrowIfDisposed();
            unregisteredDepth?.ThrowIfDisposed();
            registeredDepth?.ThrowIfDisposed();

            ptcloud_Ptcloud_registerDepth_11(unregisteredCameraMatrix._nativeObj, registeredCameraMatrix._nativeObj, registeredDistCoeffs._nativeObj, Rt._nativeObj, unregisteredDepth._nativeObj, outputImagePlaneSize.width, outputImagePlaneSize.height, registeredDepth._nativeObj);

        }
    }
}
