
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.PtcloudModule
{
    // C++: class Ptcloud

    public partial class Ptcloud
    {

        /// <summary>
        /// C++: enum GaussianSplatLayout (cv.GaussianSplatLayout)
        /// </summary>
        public const int GAUSSIAN_SPLAT_STRIDE = 13;

        /// <summary>
        /// C++: enum GaussianSplatLayout (cv.GaussianSplatLayout)
        /// </summary>
        public const int GAUSSIAN_SPLAT_POS = 0;

        /// <summary>
        /// C++: enum GaussianSplatLayout (cv.GaussianSplatLayout)
        /// </summary>
        public const int GAUSSIAN_SPLAT_COV = 3;

        /// <summary>
        /// C++: enum GaussianSplatLayout (cv.GaussianSplatLayout)
        /// </summary>
        public const int GAUSSIAN_SPLAT_RGB = 9;

        /// <summary>
        /// C++: enum GaussianSplatLayout (cv.GaussianSplatLayout)
        /// </summary>
        public const int GAUSSIAN_SPLAT_ALPHA = 12;

        /// <summary>
        /// C++: enum OdometryAlgoType (cv.OdometryAlgoType)
        /// </summary>
        public const int OdometryAlgoType_COMMON = 0;

        /// <summary>
        /// C++: enum OdometryAlgoType (cv.OdometryAlgoType)
        /// </summary>
        public const int OdometryAlgoType_FAST = 1;

        /// <summary>
        /// C++: enum OdometryFramePyramidType (cv.OdometryFramePyramidType)
        /// </summary>
        public const int PYR_IMAGE = 0;

        /// <summary>
        /// C++: enum OdometryFramePyramidType (cv.OdometryFramePyramidType)
        /// </summary>
        public const int PYR_DEPTH = 1;

        /// <summary>
        /// C++: enum OdometryFramePyramidType (cv.OdometryFramePyramidType)
        /// </summary>
        public const int PYR_MASK = 2;

        /// <summary>
        /// C++: enum OdometryFramePyramidType (cv.OdometryFramePyramidType)
        /// </summary>
        public const int PYR_CLOUD = 3;

        /// <summary>
        /// C++: enum OdometryFramePyramidType (cv.OdometryFramePyramidType)
        /// </summary>
        public const int PYR_DIX = 4;

        /// <summary>
        /// C++: enum OdometryFramePyramidType (cv.OdometryFramePyramidType)
        /// </summary>
        public const int PYR_DIY = 5;

        /// <summary>
        /// C++: enum OdometryFramePyramidType (cv.OdometryFramePyramidType)
        /// </summary>
        public const int PYR_TEXMASK = 6;

        /// <summary>
        /// C++: enum OdometryFramePyramidType (cv.OdometryFramePyramidType)
        /// </summary>
        public const int PYR_NORM = 7;

        /// <summary>
        /// C++: enum OdometryFramePyramidType (cv.OdometryFramePyramidType)
        /// </summary>
        public const int PYR_NORMMASK = 8;

        /// <summary>
        /// C++: enum OdometryFramePyramidType (cv.OdometryFramePyramidType)
        /// </summary>
        public const int N_PYRAMIDS = 8 + 1;

        /// <summary>
        /// C++: enum OdometryType (cv.OdometryType)
        /// </summary>
        public const int OdometryType_DEPTH = 0;

        /// <summary>
        /// C++: enum OdometryType (cv.OdometryType)
        /// </summary>
        public const int OdometryType_RGB = 1;

        /// <summary>
        /// C++: enum OdometryType (cv.OdometryType)
        /// </summary>
        public const int OdometryType_RGB_DEPTH = 2;

        /// <summary>
        /// C++: enum RgbdPlaneMethod (cv.RgbdPlaneMethod)
        /// </summary>
        public const int RGBD_PLANE_METHOD_DEFAULT = 0;

        /// <summary>
        /// C++: enum TriangleCullingMode (cv.TriangleCullingMode)
        /// </summary>
        public const int RASTERIZE_CULLING_NONE = 0;

        /// <summary>
        /// C++: enum TriangleCullingMode (cv.TriangleCullingMode)
        /// </summary>
        public const int RASTERIZE_CULLING_CW = 1;

        /// <summary>
        /// C++: enum TriangleCullingMode (cv.TriangleCullingMode)
        /// </summary>
        public const int RASTERIZE_CULLING_CCW = 2;

        /// <summary>
        /// C++: enum TriangleGlCompatibleMode (cv.TriangleGlCompatibleMode)
        /// </summary>
        public const int RASTERIZE_COMPAT_DISABLED = 0;

        /// <summary>
        /// C++: enum TriangleGlCompatibleMode (cv.TriangleGlCompatibleMode)
        /// </summary>
        public const int RASTERIZE_COMPAT_INVDEPTH = 1;

        /// <summary>
        /// C++: enum TriangleShadingType (cv.TriangleShadingType)
        /// </summary>
        public const int RASTERIZE_SHADING_WHITE = 0;

        /// <summary>
        /// C++: enum TriangleShadingType (cv.TriangleShadingType)
        /// </summary>
        public const int RASTERIZE_SHADING_FLAT = 1;

        /// <summary>
        /// C++: enum TriangleShadingType (cv.TriangleShadingType)
        /// </summary>
        public const int RASTERIZE_SHADING_SHADED = 2;

        /// <summary>
        /// C++: enum VolumeType (cv.VolumeType)
        /// </summary>
        public const int VolumeType_TSDF = 0;

        /// <summary>
        /// C++: enum VolumeType (cv.VolumeType)
        /// </summary>
        public const int VolumeType_HashTSDF = 1;

        /// <summary>
        /// C++: enum VolumeType (cv.VolumeType)
        /// </summary>
        public const int VolumeType_ColorTSDF = 2;

        /// <summary>
        /// C++: enum VolumeType (cv.VolumeType)
        /// </summary>
        public const int VolumeType_ColorHashTSDF = 3;

        /// <summary>
        /// C++: enum OdometryState (cv.slam.OdometryState)
        /// </summary>
        public const int NOT_INITIALIZED = 0;

        /// <summary>
        /// C++: enum OdometryState (cv.slam.OdometryState)
        /// </summary>
        public const int INITIALIZING = 1;

        /// <summary>
        /// C++: enum OdometryState (cv.slam.OdometryState)
        /// </summary>
        public const int TRACKING = 2;

        /// <summary>
        /// C++: enum RenderMode (cv.viz3d.RenderMode)
        /// </summary>
        public const int RENDER_SIMPLE = 0;

        /// <summary>
        /// C++: enum RenderMode (cv.viz3d.RenderMode)
        /// </summary>
        public const int RENDER_SHADING = 1;

        /// <summary>
        /// C++: enum RenderMode (cv.viz3d.RenderMode)
        /// </summary>
        public const int RENDER_WIREFRAME = 2;

        //
        // C++:  void cv::loadPointCloud(String filename, Mat& vertices, Mat& normals = Mat(), Mat& rgb = Mat())
        //

        /// <summary>
        ///  Loads a point cloud from a file.
        /// </summary>
        /// <remarks>
        ///     The function loads point cloud from the specified file and returns it.
        ///     If the cloud cannot be read, throws an error.
        ///     Vertex coordinates, normals and colors are returned as they are saved in the file
        ///     even if these arrays have different sizes and their elements do not correspond to each other
        ///     (which is typical for OBJ files for example)
        ///    
        ///     Currently, the following file formats are supported:
        ///     -  [Wavefront obj file *.obj](https://en.wikipedia.org/wiki/Wavefront_.obj_file)
        ///     -  [Polygon File Format *.ply](https://en.wikipedia.org/wiki/PLY_(file_format))
        /// </remarks>
        /// <param name="filename">
        /// Name of the file
        /// </param>
        /// <param name="vertices">
        /// vertex coordinates, each value contains 3 floats
        /// </param>
        /// <param name="normals">
        /// per-vertex normals, each value contains 3 floats
        /// </param>
        /// <param name="rgb">
        /// per-vertex colors, each value contains 3 floats
        /// </param>
        public static void loadPointCloud(string filename, Mat vertices, Mat normals, Mat rgb)
        {
            vertices?.ThrowIfDisposed();
            normals?.ThrowIfDisposed();
            rgb?.ThrowIfDisposed();

            ptcloud_Ptcloud_loadPointCloud_10(filename, vertices._nativeObj, normals._nativeObj, rgb._nativeObj);

        }

        /// <summary>
        ///  Loads a point cloud from a file.
        /// </summary>
        /// <remarks>
        ///     The function loads point cloud from the specified file and returns it.
        ///     If the cloud cannot be read, throws an error.
        ///     Vertex coordinates, normals and colors are returned as they are saved in the file
        ///     even if these arrays have different sizes and their elements do not correspond to each other
        ///     (which is typical for OBJ files for example)
        ///    
        ///     Currently, the following file formats are supported:
        ///     -  [Wavefront obj file *.obj](https://en.wikipedia.org/wiki/Wavefront_.obj_file)
        ///     -  [Polygon File Format *.ply](https://en.wikipedia.org/wiki/PLY_(file_format))
        /// </remarks>
        /// <param name="filename">
        /// Name of the file
        /// </param>
        /// <param name="vertices">
        /// vertex coordinates, each value contains 3 floats
        /// </param>
        /// <param name="normals">
        /// per-vertex normals, each value contains 3 floats
        /// </param>
        /// <param name="rgb">
        /// per-vertex colors, each value contains 3 floats
        /// </param>
        public static void loadPointCloud(string filename, Mat vertices, Mat normals)
        {
            vertices?.ThrowIfDisposed();
            normals?.ThrowIfDisposed();

            ptcloud_Ptcloud_loadPointCloud_11(filename, vertices._nativeObj, normals._nativeObj);

        }

        /// <summary>
        ///  Loads a point cloud from a file.
        /// </summary>
        /// <remarks>
        ///     The function loads point cloud from the specified file and returns it.
        ///     If the cloud cannot be read, throws an error.
        ///     Vertex coordinates, normals and colors are returned as they are saved in the file
        ///     even if these arrays have different sizes and their elements do not correspond to each other
        ///     (which is typical for OBJ files for example)
        ///    
        ///     Currently, the following file formats are supported:
        ///     -  [Wavefront obj file *.obj](https://en.wikipedia.org/wiki/Wavefront_.obj_file)
        ///     -  [Polygon File Format *.ply](https://en.wikipedia.org/wiki/PLY_(file_format))
        /// </remarks>
        /// <param name="filename">
        /// Name of the file
        /// </param>
        /// <param name="vertices">
        /// vertex coordinates, each value contains 3 floats
        /// </param>
        /// <param name="normals">
        /// per-vertex normals, each value contains 3 floats
        /// </param>
        /// <param name="rgb">
        /// per-vertex colors, each value contains 3 floats
        /// </param>
        public static void loadPointCloud(string filename, Mat vertices)
        {
            vertices?.ThrowIfDisposed();

            ptcloud_Ptcloud_loadPointCloud_12(filename, vertices._nativeObj);

        }

        //
        // C++:  void cv::savePointCloud(String filename, Mat vertices, Mat normals = Mat(), Mat rgb = Mat())
        //

        /// <summary>
        ///  Saves a point cloud to a specified file.
        /// </summary>
        /// <remarks>
        ///     The function saves point cloud to the specified file.
        ///     File format is chosen based on the filename extension.
        /// </remarks>
        /// <param name="filename">
        /// Name of the file
        /// </param>
        /// <param name="vertices">
        /// vertex coordinates, each value contains 3 floats
        /// </param>
        /// <param name="normals">
        /// per-vertex normals, each value contains 3 floats
        /// </param>
        /// <param name="rgb">
        /// per-vertex colors, each value contains 3 floats
        /// </param>
        public static void savePointCloud(string filename, Mat vertices, Mat normals, Mat rgb)
        {
            vertices?.ThrowIfDisposed();
            normals?.ThrowIfDisposed();
            rgb?.ThrowIfDisposed();

            ptcloud_Ptcloud_savePointCloud_10(filename, vertices._nativeObj, normals._nativeObj, rgb._nativeObj);

        }

        /// <summary>
        ///  Saves a point cloud to a specified file.
        /// </summary>
        /// <remarks>
        ///     The function saves point cloud to the specified file.
        ///     File format is chosen based on the filename extension.
        /// </remarks>
        /// <param name="filename">
        /// Name of the file
        /// </param>
        /// <param name="vertices">
        /// vertex coordinates, each value contains 3 floats
        /// </param>
        /// <param name="normals">
        /// per-vertex normals, each value contains 3 floats
        /// </param>
        /// <param name="rgb">
        /// per-vertex colors, each value contains 3 floats
        /// </param>
        public static void savePointCloud(string filename, Mat vertices, Mat normals)
        {
            vertices?.ThrowIfDisposed();
            normals?.ThrowIfDisposed();

            ptcloud_Ptcloud_savePointCloud_11(filename, vertices._nativeObj, normals._nativeObj);

        }

        /// <summary>
        ///  Saves a point cloud to a specified file.
        /// </summary>
        /// <remarks>
        ///     The function saves point cloud to the specified file.
        ///     File format is chosen based on the filename extension.
        /// </remarks>
        /// <param name="filename">
        /// Name of the file
        /// </param>
        /// <param name="vertices">
        /// vertex coordinates, each value contains 3 floats
        /// </param>
        /// <param name="normals">
        /// per-vertex normals, each value contains 3 floats
        /// </param>
        /// <param name="rgb">
        /// per-vertex colors, each value contains 3 floats
        /// </param>
        public static void savePointCloud(string filename, Mat vertices)
        {
            vertices?.ThrowIfDisposed();

            ptcloud_Ptcloud_savePointCloud_12(filename, vertices._nativeObj);

        }

        //
        // C++:  void cv::removeStatisticalOutliers(Mat inputCloud, Mat& outputCloud, int meanK = 20, double stddevMulThresh = 2.0, Mat& keptIndices = Mat())
        //

        /// <summary>
        ///  Removes statistical outliers from a point cloud.
        /// </summary>
        /// <remarks>
        ///     For each point the mean distance to its @p meanK nearest neighbors is computed. Points whose
        ///     mean distance exceeds `global_mean + stddevMulThresh * global_stddev` are treated as outliers
        ///     and dropped. This targets sparse noise scattered around the surface.
        /// </remarks>
        /// <param name="inputCloud">
        /// Input point cloud, 3-channel float array (CV_32FC3), or an Nx3 / 3xN CV_32F matrix.
        /// </param>
        /// <param name="outputCloud">
        /// Output filtered point cloud, Nx1 CV_32FC3.
        /// </param>
        /// <param name="meanK">
        /// Number of nearest neighbors used to estimate the mean distance of each point.
        /// </param>
        /// <param name="stddevMulThresh">
        /// Standard-deviation multiplier for the distance threshold.
        /// </param>
        /// <param name="keptIndices">
        /// Optional output, indices (CV_32S) into the input cloud of the points that were kept.
        /// </param>
        public static void removeStatisticalOutliers(Mat inputCloud, Mat outputCloud, int meanK, double stddevMulThresh, Mat keptIndices)
        {
            inputCloud?.ThrowIfDisposed();
            outputCloud?.ThrowIfDisposed();
            keptIndices?.ThrowIfDisposed();

            ptcloud_Ptcloud_removeStatisticalOutliers_10(inputCloud._nativeObj, outputCloud._nativeObj, meanK, stddevMulThresh, keptIndices._nativeObj);

        }

        /// <summary>
        ///  Removes statistical outliers from a point cloud.
        /// </summary>
        /// <remarks>
        ///     For each point the mean distance to its @p meanK nearest neighbors is computed. Points whose
        ///     mean distance exceeds `global_mean + stddevMulThresh * global_stddev` are treated as outliers
        ///     and dropped. This targets sparse noise scattered around the surface.
        /// </remarks>
        /// <param name="inputCloud">
        /// Input point cloud, 3-channel float array (CV_32FC3), or an Nx3 / 3xN CV_32F matrix.
        /// </param>
        /// <param name="outputCloud">
        /// Output filtered point cloud, Nx1 CV_32FC3.
        /// </param>
        /// <param name="meanK">
        /// Number of nearest neighbors used to estimate the mean distance of each point.
        /// </param>
        /// <param name="stddevMulThresh">
        /// Standard-deviation multiplier for the distance threshold.
        /// </param>
        /// <param name="keptIndices">
        /// Optional output, indices (CV_32S) into the input cloud of the points that were kept.
        /// </param>
        public static void removeStatisticalOutliers(Mat inputCloud, Mat outputCloud, int meanK, double stddevMulThresh)
        {
            inputCloud?.ThrowIfDisposed();
            outputCloud?.ThrowIfDisposed();

            ptcloud_Ptcloud_removeStatisticalOutliers_11(inputCloud._nativeObj, outputCloud._nativeObj, meanK, stddevMulThresh);

        }

        /// <summary>
        ///  Removes statistical outliers from a point cloud.
        /// </summary>
        /// <remarks>
        ///     For each point the mean distance to its @p meanK nearest neighbors is computed. Points whose
        ///     mean distance exceeds `global_mean + stddevMulThresh * global_stddev` are treated as outliers
        ///     and dropped. This targets sparse noise scattered around the surface.
        /// </remarks>
        /// <param name="inputCloud">
        /// Input point cloud, 3-channel float array (CV_32FC3), or an Nx3 / 3xN CV_32F matrix.
        /// </param>
        /// <param name="outputCloud">
        /// Output filtered point cloud, Nx1 CV_32FC3.
        /// </param>
        /// <param name="meanK">
        /// Number of nearest neighbors used to estimate the mean distance of each point.
        /// </param>
        /// <param name="stddevMulThresh">
        /// Standard-deviation multiplier for the distance threshold.
        /// </param>
        /// <param name="keptIndices">
        /// Optional output, indices (CV_32S) into the input cloud of the points that were kept.
        /// </param>
        public static void removeStatisticalOutliers(Mat inputCloud, Mat outputCloud, int meanK)
        {
            inputCloud?.ThrowIfDisposed();
            outputCloud?.ThrowIfDisposed();

            ptcloud_Ptcloud_removeStatisticalOutliers_12(inputCloud._nativeObj, outputCloud._nativeObj, meanK);

        }

        /// <summary>
        ///  Removes statistical outliers from a point cloud.
        /// </summary>
        /// <remarks>
        ///     For each point the mean distance to its @p meanK nearest neighbors is computed. Points whose
        ///     mean distance exceeds `global_mean + stddevMulThresh * global_stddev` are treated as outliers
        ///     and dropped. This targets sparse noise scattered around the surface.
        /// </remarks>
        /// <param name="inputCloud">
        /// Input point cloud, 3-channel float array (CV_32FC3), or an Nx3 / 3xN CV_32F matrix.
        /// </param>
        /// <param name="outputCloud">
        /// Output filtered point cloud, Nx1 CV_32FC3.
        /// </param>
        /// <param name="meanK">
        /// Number of nearest neighbors used to estimate the mean distance of each point.
        /// </param>
        /// <param name="stddevMulThresh">
        /// Standard-deviation multiplier for the distance threshold.
        /// </param>
        /// <param name="keptIndices">
        /// Optional output, indices (CV_32S) into the input cloud of the points that were kept.
        /// </param>
        public static void removeStatisticalOutliers(Mat inputCloud, Mat outputCloud)
        {
            inputCloud?.ThrowIfDisposed();
            outputCloud?.ThrowIfDisposed();

            ptcloud_Ptcloud_removeStatisticalOutliers_13(inputCloud._nativeObj, outputCloud._nativeObj);

        }

        //
        // C++:  void cv::removeRadiusOutliers(Mat inputCloud, Mat& outputCloud, double radius, int minNeighbors = 16, Mat& keptIndices = Mat())
        //

        /// <summary>
        ///  Removes radius outliers from a point cloud.
        /// </summary>
        /// <remarks>
        ///     Any point that has fewer than @p minNeighbors other points within @p radius is treated as an
        ///     isolated outlier and dropped.
        /// </remarks>
        /// <param name="inputCloud">
        /// Input point cloud, 3-channel float array (CV_32FC3), or an Nx3 / 3xN CV_32F matrix.
        /// </param>
        /// <param name="outputCloud">
        /// Output filtered point cloud, Nx1 CV_32FC3.
        /// </param>
        /// <param name="radius">
        /// Search radius.
        /// </param>
        /// <param name="minNeighbors">
        /// Minimum number of neighbors (not counting the point itself) required to keep a point.
        /// </param>
        /// <param name="keptIndices">
        /// Optional output, indices (CV_32S) into the input cloud of the points that were kept.
        /// </param>
        public static void removeRadiusOutliers(Mat inputCloud, Mat outputCloud, double radius, int minNeighbors, Mat keptIndices)
        {
            inputCloud?.ThrowIfDisposed();
            outputCloud?.ThrowIfDisposed();
            keptIndices?.ThrowIfDisposed();

            ptcloud_Ptcloud_removeRadiusOutliers_10(inputCloud._nativeObj, outputCloud._nativeObj, radius, minNeighbors, keptIndices._nativeObj);

        }

        /// <summary>
        ///  Removes radius outliers from a point cloud.
        /// </summary>
        /// <remarks>
        ///     Any point that has fewer than @p minNeighbors other points within @p radius is treated as an
        ///     isolated outlier and dropped.
        /// </remarks>
        /// <param name="inputCloud">
        /// Input point cloud, 3-channel float array (CV_32FC3), or an Nx3 / 3xN CV_32F matrix.
        /// </param>
        /// <param name="outputCloud">
        /// Output filtered point cloud, Nx1 CV_32FC3.
        /// </param>
        /// <param name="radius">
        /// Search radius.
        /// </param>
        /// <param name="minNeighbors">
        /// Minimum number of neighbors (not counting the point itself) required to keep a point.
        /// </param>
        /// <param name="keptIndices">
        /// Optional output, indices (CV_32S) into the input cloud of the points that were kept.
        /// </param>
        public static void removeRadiusOutliers(Mat inputCloud, Mat outputCloud, double radius, int minNeighbors)
        {
            inputCloud?.ThrowIfDisposed();
            outputCloud?.ThrowIfDisposed();

            ptcloud_Ptcloud_removeRadiusOutliers_11(inputCloud._nativeObj, outputCloud._nativeObj, radius, minNeighbors);

        }

        /// <summary>
        ///  Removes radius outliers from a point cloud.
        /// </summary>
        /// <remarks>
        ///     Any point that has fewer than @p minNeighbors other points within @p radius is treated as an
        ///     isolated outlier and dropped.
        /// </remarks>
        /// <param name="inputCloud">
        /// Input point cloud, 3-channel float array (CV_32FC3), or an Nx3 / 3xN CV_32F matrix.
        /// </param>
        /// <param name="outputCloud">
        /// Output filtered point cloud, Nx1 CV_32FC3.
        /// </param>
        /// <param name="radius">
        /// Search radius.
        /// </param>
        /// <param name="minNeighbors">
        /// Minimum number of neighbors (not counting the point itself) required to keep a point.
        /// </param>
        /// <param name="keptIndices">
        /// Optional output, indices (CV_32S) into the input cloud of the points that were kept.
        /// </param>
        public static void removeRadiusOutliers(Mat inputCloud, Mat outputCloud, double radius)
        {
            inputCloud?.ThrowIfDisposed();
            outputCloud?.ThrowIfDisposed();

            ptcloud_Ptcloud_removeRadiusOutliers_12(inputCloud._nativeObj, outputCloud._nativeObj, radius);

        }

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
        public static void orientNormals(Mat inputCloud, Mat normals, Point3 viewpoint)
        {
            inputCloud?.ThrowIfDisposed();
            normals?.ThrowIfDisposed();

            ptcloud_Ptcloud_orientNormals_10(inputCloud._nativeObj, normals._nativeObj, viewpoint.x, viewpoint.y, viewpoint.z);

        }

        //
        // C++:  void cv::orientNormalsConsistent(Mat inputCloud, Mat& normals, int k = 30)
        //

        /// <summary>
        ///  Orients point-cloud normals consistently across the whole cloud.
        /// </summary>
        /// <remarks>
        ///     Builds a Riemannian graph over the k nearest neighbors (edge weight 1 - |n_i . n_j|), computes
        ///     its minimum spanning tree with cv::buildMST, and propagates a consistent sign along the tree
        ///     from a seed point (Hoppe et al. 1992). If the neighbor graph is disconnected the normals are
        ///     oriented outward about the centroid instead. Estimate the normals first with cv::normalEstimate.
        /// </remarks>
        /// <param name="inputCloud">
        /// Input point cloud, 3-channel float array (CV_32FC3), or an Nx3 / 3xN CV_32F matrix.
        /// </param>
        /// <param name="normals">
        /// Per-point normals to orient in place, Nx1 CV_32FC3 (as from cv::normalEstimate).
        /// </param>
        /// <param name="k">
        /// Number of nearest neighbors used to build the graph.
        /// </param>
        public static void orientNormalsConsistent(Mat inputCloud, Mat normals, int k)
        {
            inputCloud?.ThrowIfDisposed();
            normals?.ThrowIfDisposed();

            ptcloud_Ptcloud_orientNormalsConsistent_10(inputCloud._nativeObj, normals._nativeObj, k);

        }

        /// <summary>
        ///  Orients point-cloud normals consistently across the whole cloud.
        /// </summary>
        /// <remarks>
        ///     Builds a Riemannian graph over the k nearest neighbors (edge weight 1 - |n_i . n_j|), computes
        ///     its minimum spanning tree with cv::buildMST, and propagates a consistent sign along the tree
        ///     from a seed point (Hoppe et al. 1992). If the neighbor graph is disconnected the normals are
        ///     oriented outward about the centroid instead. Estimate the normals first with cv::normalEstimate.
        /// </remarks>
        /// <param name="inputCloud">
        /// Input point cloud, 3-channel float array (CV_32FC3), or an Nx3 / 3xN CV_32F matrix.
        /// </param>
        /// <param name="normals">
        /// Per-point normals to orient in place, Nx1 CV_32FC3 (as from cv::normalEstimate).
        /// </param>
        /// <param name="k">
        /// Number of nearest neighbors used to build the graph.
        /// </param>
        public static void orientNormalsConsistent(Mat inputCloud, Mat normals)
        {
            inputCloud?.ThrowIfDisposed();
            normals?.ThrowIfDisposed();

            ptcloud_Ptcloud_orientNormalsConsistent_11(inputCloud._nativeObj, normals._nativeObj);

        }

        //
        // C++:  float cv::estimateMedianSpacing(Mat inputCloud)
        //

        /// <summary>
        ///  Estimates the median spacing between neighboring points of a point cloud.
        /// </summary>
        /// <remarks>
        ///     Returns the median distance from a sampled set of points to their nearest neighbor. Useful for
        ///     picking a ball radius for cv::createMeshBPA.
        /// </remarks>
        /// <param name="inputCloud">
        /// Input point cloud, 3-channel float array (CV_32FC3), or an Nx3 / 3xN CV_32F matrix.
        /// </param>
        /// <returns>
        ///  Median nearest-neighbor distance, or 0 if the cloud has fewer than 2 points.
        /// </returns>
        public static float estimateMedianSpacing(Mat inputCloud)
        {
            inputCloud?.ThrowIfDisposed();

            return ptcloud_Ptcloud_estimateMedianSpacing_10(inputCloud._nativeObj);

        }

        //
        // C++:  void cv::createMeshBPA(Mat inputCloud, Mat normals, Mat& vertices, Mat& triangles, Mat radii = Mat())
        //

        /// <summary>
        ///  Reconstructs a triangle mesh from an oriented point cloud using Ball-Pivoting.
        /// </summary>
        /// <remarks>
        ///     Implements the Ball-Pivoting Algorithm @cite Bernardini1999 : a ball of a given radius is
        ///     rolled over the points; whenever it rests on three points without containing any other, those
        ///     points form a triangle. Several radii are used in ascending order so larger balls bridge the
        ///     gaps left by smaller ones. The algorithm is interpolating — the mesh vertices are the input
        ///     points — so estimate and orient the normals first (cv::normalEstimate, cv::orientNormalsConsistent).
        /// </remarks>
        /// <param name="inputCloud">
        /// Input point cloud, 3-channel float array (CV_32FC3), or an Nx3 / 3xN CV_32F matrix.
        /// </param>
        /// <param name="normals">
        /// Per-point normals, Nx1 CV_32FC3 (same count as the cloud).
        /// </param>
        /// <param name="vertices">
        /// Output mesh vertices (a copy of the input points), Nx1 CV_32FC3.
        /// </param>
        /// <param name="triangles">
        /// Output triangle vertex indices, Mx3 CV_32S.
        /// </param>
        /// <param name="radii">
        /// Optional ball radii (1D CV_32F/CV_64F). If empty, radii are derived from
        ///                  cv::estimateMedianSpacing as {1x, 2x, 4x} the median spacing.
        /// </param>
        public static void createMeshBPA(Mat inputCloud, Mat normals, Mat vertices, Mat triangles, Mat radii)
        {
            inputCloud?.ThrowIfDisposed();
            normals?.ThrowIfDisposed();
            vertices?.ThrowIfDisposed();
            triangles?.ThrowIfDisposed();
            radii?.ThrowIfDisposed();

            ptcloud_Ptcloud_createMeshBPA_10(inputCloud._nativeObj, normals._nativeObj, vertices._nativeObj, triangles._nativeObj, radii._nativeObj);

        }

        /// <summary>
        ///  Reconstructs a triangle mesh from an oriented point cloud using Ball-Pivoting.
        /// </summary>
        /// <remarks>
        ///     Implements the Ball-Pivoting Algorithm @cite Bernardini1999 : a ball of a given radius is
        ///     rolled over the points; whenever it rests on three points without containing any other, those
        ///     points form a triangle. Several radii are used in ascending order so larger balls bridge the
        ///     gaps left by smaller ones. The algorithm is interpolating — the mesh vertices are the input
        ///     points — so estimate and orient the normals first (cv::normalEstimate, cv::orientNormalsConsistent).
        /// </remarks>
        /// <param name="inputCloud">
        /// Input point cloud, 3-channel float array (CV_32FC3), or an Nx3 / 3xN CV_32F matrix.
        /// </param>
        /// <param name="normals">
        /// Per-point normals, Nx1 CV_32FC3 (same count as the cloud).
        /// </param>
        /// <param name="vertices">
        /// Output mesh vertices (a copy of the input points), Nx1 CV_32FC3.
        /// </param>
        /// <param name="triangles">
        /// Output triangle vertex indices, Mx3 CV_32S.
        /// </param>
        /// <param name="radii">
        /// Optional ball radii (1D CV_32F/CV_64F). If empty, radii are derived from
        ///                  cv::estimateMedianSpacing as {1x, 2x, 4x} the median spacing.
        /// </param>
        public static void createMeshBPA(Mat inputCloud, Mat normals, Mat vertices, Mat triangles)
        {
            inputCloud?.ThrowIfDisposed();
            normals?.ThrowIfDisposed();
            vertices?.ThrowIfDisposed();
            triangles?.ThrowIfDisposed();

            ptcloud_Ptcloud_createMeshBPA_11(inputCloud._nativeObj, normals._nativeObj, vertices._nativeObj, triangles._nativeObj);

        }

        //
        // C++:  void cv::boundingBox3D(Mat inputCloud, Mat& minBound, Mat& maxBound)
        //

        /// <summary>
        ///  Computes the axis-aligned bounding box (AABB) of a point cloud.
        /// </summary>
        /// <param name="inputCloud">
        /// Input point cloud, 3-channel float array (CV_32FC3), or an Nx3 / 3xN CV_32F matrix.
        /// </param>
        /// <param name="minBound">
        /// Output minimum corner (x,y,z), 3x1 CV_32F.
        /// </param>
        /// <param name="maxBound">
        /// Output maximum corner (x,y,z), 3x1 CV_32F.
        /// </param>
        public static void boundingBox3D(Mat inputCloud, Mat minBound, Mat maxBound)
        {
            inputCloud?.ThrowIfDisposed();
            minBound?.ThrowIfDisposed();
            maxBound?.ThrowIfDisposed();

            ptcloud_Ptcloud_boundingBox3D_10(inputCloud._nativeObj, minBound._nativeObj, maxBound._nativeObj);

        }

        //
        // C++:  void cv::orientedBoundingBox3D(Mat inputCloud, Mat& center, Mat& axes, Mat& halfExtents)
        //

        /// <summary>
        ///  Computes a PCA-based oriented bounding box (OBB) of a point cloud.
        /// </summary>
        /// <remarks>
        ///     The box axes are the principal axes of the cloud (covariance eigenvectors). This is the common
        ///     practical OBB (as in Open3D); it is not guaranteed to be the minimum-volume OBB.
        ///     A point p is inside the box iff `abs(axes * (p - center))` is `<= halfExtents` component-wise.
        /// </remarks>
        /// <param name="inputCloud">
        /// Input point cloud, 3-channel float array (CV_32FC3), or an Nx3 / 3xN CV_32F matrix.
        /// </param>
        /// <param name="center">
        /// Output box center (x,y,z), 3x1 CV_32F.
        /// </param>
        /// <param name="axes">
        /// Output 3x3 CV_32F; each row is a unit box axis.
        /// </param>
        /// <param name="halfExtents">
        /// Output half-size along each axis, 3x1 CV_32F.
        /// </param>
        public static void orientedBoundingBox3D(Mat inputCloud, Mat center, Mat axes, Mat halfExtents)
        {
            inputCloud?.ThrowIfDisposed();
            center?.ThrowIfDisposed();
            axes?.ThrowIfDisposed();
            halfExtents?.ThrowIfDisposed();

            ptcloud_Ptcloud_orientedBoundingBox3D_10(inputCloud._nativeObj, center._nativeObj, axes._nativeObj, halfExtents._nativeObj);

        }

        //
        // C++:  double cv::approxEnclosingSphere3D(Mat inputCloud, Mat& center)
        //

        /// <summary>
        ///  Computes an approximate minimum enclosing sphere of a point cloud (Ritter's algorithm).
        /// </summary>
        /// <param name="inputCloud">
        /// Input point cloud, 3-channel float array (CV_32FC3), or an Nx3 / 3xN CV_32F matrix.
        /// </param>
        /// <param name="center">
        /// Output sphere center (x,y,z), 3x1 CV_32F.
        /// </param>
        /// <returns>
        ///  Sphere radius, or 0 if the cloud is empty.
        /// </returns>
        public static double approxEnclosingSphere3D(Mat inputCloud, Mat center)
        {
            inputCloud?.ThrowIfDisposed();
            center?.ThrowIfDisposed();

            return ptcloud_Ptcloud_approxEnclosingSphere3D_10(inputCloud._nativeObj, center._nativeObj);

        }

        //
        // C++:  vector_String cv::getGaussianSplatPlyPropNames()
        //

        /// <summary>
        ///  Returns the PLY vertex property names cv::loadGaussianSplats reads by default.
        /// </summary>
        /// <remarks>
        ///     The order of the names is the column order cv::decodeGaussianSplats expects. Pass a renamed copy
        ///     of this list to cv::loadGaussianSplats to read a scene whose exporter spells the properties
        ///     differently, keeping the same order.
        /// </remarks>
        public static List<string> getGaussianSplatPlyPropNames()
        {

            List<string> retVal = new List<string>();
            Mat retValMat = new Mat(DisposableObject.ThrowIfNullIntPtr(ptcloud_Ptcloud_getGaussianSplatPlyPropNames_10()));
            Converters.Mat_to_vector_String(retValMat, retVal);
            return retVal;
        }

        //
        // C++:  void cv::decodeGaussianSplats(Mat attributes, Mat& splats)
        //

        /// <summary>
        ///  Decodes 3D Gaussian Splatting attributes into a renderable scene.
        /// </summary>
        /// <remarks>
        ///     Scales are exponentiated, opacity is put through a sigmoid, the quaternion and scales are
        ///     combined into a 3D covariance, and the zeroth order harmonic is evaluated to an RGB color.
        ///    
        ///     Use this when the attributes do not come from a file cv::loadGaussianSplats can open, for
        ///     instance when they are held in memory, arrive from a training run, or are read from a resource
        ///     on a platform without filesystem access.
        /// </remarks>
        /// <param name="attributes">
        /// CV_32F matrix with one row per Gaussian and one column per name of
        ///     cv::getGaussianSplatPlyPropNames, in that order.
        /// </param>
        /// <param name="splats">
        /// Decoded scene, see #GaussianSplatLayout.
        /// </param>
        public static void decodeGaussianSplats(Mat attributes, Mat splats)
        {
            attributes?.ThrowIfDisposed();
            splats?.ThrowIfDisposed();

            ptcloud_Ptcloud_decodeGaussianSplats_10(attributes._nativeObj, splats._nativeObj);

        }

        //
        // C++:  void cv::decodeGaussianSplatsPacked(Mat buf, Mat& splats)
        //

        /// <summary>
        ///  Decodes the contents of a `.splat` file into a renderable scene.
        /// </summary>
        /// <remarks>
        ///     A `.splat` file is a headerless array of 32 byte records, one per Gaussian, holding position,
        ///     scale, color and rotation. The values are already activated, so only the covariance is built.
        ///     Being headerless makes this the in memory counterpart of cv::loadGaussianSplats for platforms
        ///     without filesystem access, or for scenes shipped as application resources.
        /// </remarks>
        /// <param name="buf">
        /// CV_8U buffer holding the bytes of a `.splat` file.
        /// </param>
        /// <param name="splats">
        /// Decoded scene, see #GaussianSplatLayout.
        /// </param>
        public static void decodeGaussianSplatsPacked(Mat buf, Mat splats)
        {
            buf?.ThrowIfDisposed();
            splats?.ThrowIfDisposed();

            ptcloud_Ptcloud_decodeGaussianSplatsPacked_10(buf._nativeObj, splats._nativeObj);

        }

        //
        // C++:  void cv::loadGaussianSplats(String filename, Mat& splats, vector_String ply_properties = std::vector<String>())
        //

        /// <summary>
        ///  Loads a 3D Gaussian Splatting scene from a PLY or `.splat` file.
        /// </summary>
        /// <remarks>
        ///     Requires a trained scene, i.e. a PLY whose vertices carry `f_dc_0..2`, `opacity`, `scale_0..2`
        ///     and `rot_0..3` alongside `x`, `y`, `z`, or a `.splat` file of 32 byte records. Higher order
        ///     `f_rest_*` harmonics are ignored.
        ///    
        ///     The attributes are decoded on load, see cv::decodeGaussianSplats and
        ///     cv::decodeGaussianSplatsPacked.
        /// </remarks>
        /// <param name="filename">
        /// Name of the file, the format is chosen from its extension.
        /// </param>
        /// <param name="splats">
        /// Decoded scene in the layout cv::viz3d::showGaussianSplats expects, see
        ///     #GaussianSplatLayout, or empty on failure.
        /// </param>
        /// <param name="ply_properties">
        /// Vertex property names to read from a PLY file, in the column order of
        ///     cv::getGaussianSplatPlyPropNames. Empty selects that default list. Unused for `.splat` files.
        /// </param>
        public static void loadGaussianSplats(string filename, Mat splats, List<string> ply_properties)
        {
            splats?.ThrowIfDisposed();
            using Mat ply_properties_mat = Converters.vector_String_to_Mat(ply_properties);
            ptcloud_Ptcloud_loadGaussianSplats_10(filename, splats._nativeObj, ply_properties_mat._nativeObj);

        }

        /// <summary>
        ///  Loads a 3D Gaussian Splatting scene from a PLY or `.splat` file.
        /// </summary>
        /// <remarks>
        ///     Requires a trained scene, i.e. a PLY whose vertices carry `f_dc_0..2`, `opacity`, `scale_0..2`
        ///     and `rot_0..3` alongside `x`, `y`, `z`, or a `.splat` file of 32 byte records. Higher order
        ///     `f_rest_*` harmonics are ignored.
        ///    
        ///     The attributes are decoded on load, see cv::decodeGaussianSplats and
        ///     cv::decodeGaussianSplatsPacked.
        /// </remarks>
        /// <param name="filename">
        /// Name of the file, the format is chosen from its extension.
        /// </param>
        /// <param name="splats">
        /// Decoded scene in the layout cv::viz3d::showGaussianSplats expects, see
        ///     #GaussianSplatLayout, or empty on failure.
        /// </param>
        /// <param name="ply_properties">
        /// Vertex property names to read from a PLY file, in the column order of
        ///     cv::getGaussianSplatPlyPropNames. Empty selects that default list. Unused for `.splat` files.
        /// </param>
        public static void loadGaussianSplats(string filename, Mat splats)
        {
            splats?.ThrowIfDisposed();

            ptcloud_Ptcloud_loadGaussianSplats_11(filename, splats._nativeObj);

        }

        //
        // C++:  void cv::loadMesh(String filename, Mat& vertices, vector_Mat& indices, Mat& normals = Mat(), Mat& colors = Mat(), Mat& texCoords = Mat())
        //

        /// <summary>
        ///  Loads a mesh from a file.
        /// </summary>
        /// <remarks>
        ///     The function loads mesh from the specified file and returns it.
        ///     If the mesh cannot be read, throws an error
        ///     Vertex attributes (i.e. space and texture coodinates, normals and colors) are returned in same-sized
        ///     arrays with corresponding elements having the same indices.
        ///     This means that if a face uses a vertex with a normal or a texture coordinate with different indices
        ///     (which is typical for OBJ files for example), this vertex will be duplicated for each face it uses.
        ///    
        ///     Currently, the following file formats are supported:
        ///     -  [Wavefront obj file *.obj](https://en.wikipedia.org/wiki/Wavefront_.obj_file) (ONLY TRIANGULATED FACES)
        ///     -  [Polygon File Format *.ply](https://en.wikipedia.org/wiki/PLY_(file_format))
        /// </remarks>
        /// <param name="filename">
        /// Name of the file
        /// </param>
        /// <param name="vertices">
        /// vertex coordinates, each value contains 3 floats
        /// </param>
        /// <param name="indices">
        /// per-face list of vertices, each value is a vector of ints
        /// </param>
        /// <param name="normals">
        /// per-vertex normals, each value contains 3 floats
        /// </param>
        /// <param name="colors">
        /// per-vertex colors, each value contains 3 floats
        /// </param>
        /// <param name="texCoords">
        /// per-vertex texture coordinates, each value contains 2 or 3 floats
        /// </param>
        public static void loadMesh(string filename, Mat vertices, List<Mat> indices, Mat normals, Mat colors, Mat texCoords)
        {
            vertices?.ThrowIfDisposed();
            normals?.ThrowIfDisposed();
            colors?.ThrowIfDisposed();
            texCoords?.ThrowIfDisposed();
            using Mat indices_mat = new Mat();
            ptcloud_Ptcloud_loadMesh_10(filename, vertices._nativeObj, indices_mat._nativeObj, normals._nativeObj, colors._nativeObj, texCoords._nativeObj);
            Converters.Mat_to_vector_Mat(indices_mat, indices);

        }

        /// <summary>
        ///  Loads a mesh from a file.
        /// </summary>
        /// <remarks>
        ///     The function loads mesh from the specified file and returns it.
        ///     If the mesh cannot be read, throws an error
        ///     Vertex attributes (i.e. space and texture coodinates, normals and colors) are returned in same-sized
        ///     arrays with corresponding elements having the same indices.
        ///     This means that if a face uses a vertex with a normal or a texture coordinate with different indices
        ///     (which is typical for OBJ files for example), this vertex will be duplicated for each face it uses.
        ///    
        ///     Currently, the following file formats are supported:
        ///     -  [Wavefront obj file *.obj](https://en.wikipedia.org/wiki/Wavefront_.obj_file) (ONLY TRIANGULATED FACES)
        ///     -  [Polygon File Format *.ply](https://en.wikipedia.org/wiki/PLY_(file_format))
        /// </remarks>
        /// <param name="filename">
        /// Name of the file
        /// </param>
        /// <param name="vertices">
        /// vertex coordinates, each value contains 3 floats
        /// </param>
        /// <param name="indices">
        /// per-face list of vertices, each value is a vector of ints
        /// </param>
        /// <param name="normals">
        /// per-vertex normals, each value contains 3 floats
        /// </param>
        /// <param name="colors">
        /// per-vertex colors, each value contains 3 floats
        /// </param>
        /// <param name="texCoords">
        /// per-vertex texture coordinates, each value contains 2 or 3 floats
        /// </param>
        public static void loadMesh(string filename, Mat vertices, List<Mat> indices, Mat normals, Mat colors)
        {
            vertices?.ThrowIfDisposed();
            normals?.ThrowIfDisposed();
            colors?.ThrowIfDisposed();
            using Mat indices_mat = new Mat();
            ptcloud_Ptcloud_loadMesh_11(filename, vertices._nativeObj, indices_mat._nativeObj, normals._nativeObj, colors._nativeObj);
            Converters.Mat_to_vector_Mat(indices_mat, indices);

        }

        /// <summary>
        ///  Loads a mesh from a file.
        /// </summary>
        /// <remarks>
        ///     The function loads mesh from the specified file and returns it.
        ///     If the mesh cannot be read, throws an error
        ///     Vertex attributes (i.e. space and texture coodinates, normals and colors) are returned in same-sized
        ///     arrays with corresponding elements having the same indices.
        ///     This means that if a face uses a vertex with a normal or a texture coordinate with different indices
        ///     (which is typical for OBJ files for example), this vertex will be duplicated for each face it uses.
        ///    
        ///     Currently, the following file formats are supported:
        ///     -  [Wavefront obj file *.obj](https://en.wikipedia.org/wiki/Wavefront_.obj_file) (ONLY TRIANGULATED FACES)
        ///     -  [Polygon File Format *.ply](https://en.wikipedia.org/wiki/PLY_(file_format))
        /// </remarks>
        /// <param name="filename">
        /// Name of the file
        /// </param>
        /// <param name="vertices">
        /// vertex coordinates, each value contains 3 floats
        /// </param>
        /// <param name="indices">
        /// per-face list of vertices, each value is a vector of ints
        /// </param>
        /// <param name="normals">
        /// per-vertex normals, each value contains 3 floats
        /// </param>
        /// <param name="colors">
        /// per-vertex colors, each value contains 3 floats
        /// </param>
        /// <param name="texCoords">
        /// per-vertex texture coordinates, each value contains 2 or 3 floats
        /// </param>
        public static void loadMesh(string filename, Mat vertices, List<Mat> indices, Mat normals)
        {
            vertices?.ThrowIfDisposed();
            normals?.ThrowIfDisposed();
            using Mat indices_mat = new Mat();
            ptcloud_Ptcloud_loadMesh_12(filename, vertices._nativeObj, indices_mat._nativeObj, normals._nativeObj);
            Converters.Mat_to_vector_Mat(indices_mat, indices);

        }

        /// <summary>
        ///  Loads a mesh from a file.
        /// </summary>
        /// <remarks>
        ///     The function loads mesh from the specified file and returns it.
        ///     If the mesh cannot be read, throws an error
        ///     Vertex attributes (i.e. space and texture coodinates, normals and colors) are returned in same-sized
        ///     arrays with corresponding elements having the same indices.
        ///     This means that if a face uses a vertex with a normal or a texture coordinate with different indices
        ///     (which is typical for OBJ files for example), this vertex will be duplicated for each face it uses.
        ///    
        ///     Currently, the following file formats are supported:
        ///     -  [Wavefront obj file *.obj](https://en.wikipedia.org/wiki/Wavefront_.obj_file) (ONLY TRIANGULATED FACES)
        ///     -  [Polygon File Format *.ply](https://en.wikipedia.org/wiki/PLY_(file_format))
        /// </remarks>
        /// <param name="filename">
        /// Name of the file
        /// </param>
        /// <param name="vertices">
        /// vertex coordinates, each value contains 3 floats
        /// </param>
        /// <param name="indices">
        /// per-face list of vertices, each value is a vector of ints
        /// </param>
        /// <param name="normals">
        /// per-vertex normals, each value contains 3 floats
        /// </param>
        /// <param name="colors">
        /// per-vertex colors, each value contains 3 floats
        /// </param>
        /// <param name="texCoords">
        /// per-vertex texture coordinates, each value contains 2 or 3 floats
        /// </param>
        public static void loadMesh(string filename, Mat vertices, List<Mat> indices)
        {
            vertices?.ThrowIfDisposed();
            using Mat indices_mat = new Mat();
            ptcloud_Ptcloud_loadMesh_13(filename, vertices._nativeObj, indices_mat._nativeObj);
            Converters.Mat_to_vector_Mat(indices_mat, indices);

        }

        //
        // C++:  void cv::saveMesh(String filename, Mat vertices, vector_Mat indices, Mat normals = Mat(), Mat colors = Mat(), Mat texCoords = Mat())
        //

        /// <summary>
        ///  Saves a mesh to a specified file.
        /// </summary>
        /// <remarks>
        ///     The function saves mesh to the specified file.
        ///     File format is chosen based on the filename extension.
        /// </remarks>
        /// <param name="filename">
        /// Name of the file.
        /// </param>
        /// <param name="vertices">
        /// vertex coordinates, each value contains 3 floats
        /// </param>
        /// <param name="indices">
        /// per-face list of vertices, each value is a vector of ints
        /// </param>
        /// <param name="normals">
        /// per-vertex normals, each value contains 3 floats
        /// </param>
        /// <param name="colors">
        /// per-vertex colors, each value contains 3 floats
        /// </param>
        /// <param name="texCoords">
        /// per-vertex texture coordinates, each value contains 2 or 3 floats
        /// </param>
        public static void saveMesh(string filename, Mat vertices, List<Mat> indices, Mat normals, Mat colors, Mat texCoords)
        {
            vertices?.ThrowIfDisposed();
            normals?.ThrowIfDisposed();
            colors?.ThrowIfDisposed();
            texCoords?.ThrowIfDisposed();
            using Mat indices_mat = Converters.vector_Mat_to_Mat(indices);
            ptcloud_Ptcloud_saveMesh_10(filename, vertices._nativeObj, indices_mat._nativeObj, normals._nativeObj, colors._nativeObj, texCoords._nativeObj);

        }

        /// <summary>
        ///  Saves a mesh to a specified file.
        /// </summary>
        /// <remarks>
        ///     The function saves mesh to the specified file.
        ///     File format is chosen based on the filename extension.
        /// </remarks>
        /// <param name="filename">
        /// Name of the file.
        /// </param>
        /// <param name="vertices">
        /// vertex coordinates, each value contains 3 floats
        /// </param>
        /// <param name="indices">
        /// per-face list of vertices, each value is a vector of ints
        /// </param>
        /// <param name="normals">
        /// per-vertex normals, each value contains 3 floats
        /// </param>
        /// <param name="colors">
        /// per-vertex colors, each value contains 3 floats
        /// </param>
        /// <param name="texCoords">
        /// per-vertex texture coordinates, each value contains 2 or 3 floats
        /// </param>
        public static void saveMesh(string filename, Mat vertices, List<Mat> indices, Mat normals, Mat colors)
        {
            vertices?.ThrowIfDisposed();
            normals?.ThrowIfDisposed();
            colors?.ThrowIfDisposed();
            using Mat indices_mat = Converters.vector_Mat_to_Mat(indices);
            ptcloud_Ptcloud_saveMesh_11(filename, vertices._nativeObj, indices_mat._nativeObj, normals._nativeObj, colors._nativeObj);

        }

        /// <summary>
        ///  Saves a mesh to a specified file.
        /// </summary>
        /// <remarks>
        ///     The function saves mesh to the specified file.
        ///     File format is chosen based on the filename extension.
        /// </remarks>
        /// <param name="filename">
        /// Name of the file.
        /// </param>
        /// <param name="vertices">
        /// vertex coordinates, each value contains 3 floats
        /// </param>
        /// <param name="indices">
        /// per-face list of vertices, each value is a vector of ints
        /// </param>
        /// <param name="normals">
        /// per-vertex normals, each value contains 3 floats
        /// </param>
        /// <param name="colors">
        /// per-vertex colors, each value contains 3 floats
        /// </param>
        /// <param name="texCoords">
        /// per-vertex texture coordinates, each value contains 2 or 3 floats
        /// </param>
        public static void saveMesh(string filename, Mat vertices, List<Mat> indices, Mat normals)
        {
            vertices?.ThrowIfDisposed();
            normals?.ThrowIfDisposed();
            using Mat indices_mat = Converters.vector_Mat_to_Mat(indices);
            ptcloud_Ptcloud_saveMesh_12(filename, vertices._nativeObj, indices_mat._nativeObj, normals._nativeObj);

        }

        /// <summary>
        ///  Saves a mesh to a specified file.
        /// </summary>
        /// <remarks>
        ///     The function saves mesh to the specified file.
        ///     File format is chosen based on the filename extension.
        /// </remarks>
        /// <param name="filename">
        /// Name of the file.
        /// </param>
        /// <param name="vertices">
        /// vertex coordinates, each value contains 3 floats
        /// </param>
        /// <param name="indices">
        /// per-face list of vertices, each value is a vector of ints
        /// </param>
        /// <param name="normals">
        /// per-vertex normals, each value contains 3 floats
        /// </param>
        /// <param name="colors">
        /// per-vertex colors, each value contains 3 floats
        /// </param>
        /// <param name="texCoords">
        /// per-vertex texture coordinates, each value contains 2 or 3 floats
        /// </param>
        public static void saveMesh(string filename, Mat vertices, List<Mat> indices)
        {
            vertices?.ThrowIfDisposed();
            using Mat indices_mat = Converters.vector_Mat_to_Mat(indices);
            ptcloud_Ptcloud_saveMesh_13(filename, vertices._nativeObj, indices_mat._nativeObj);

        }

        //
        // C++:  void cv::triangleRasterize(Mat vertices, Mat indices, Mat colors, Mat& colorBuf, Mat& depthBuf, Mat world2cam, double fovY, double zNear, double zFar, TriangleRasterizeSettings settings = TriangleRasterizeSettings())
        //

        /// <summary>
        ///  Renders a set of triangles on a depth and color image
        /// </summary>
        /// <remarks>
        ///     Triangles can be drawn white (1.0, 1.0, 1.0), flat-shaded or with a color interpolation between vertices.
        ///     In flat-shaded mode the 1st vertex color of each triangle is used to fill the whole triangle.
        ///    
        ///     The world2cam is an inverted camera pose matrix in fact. It transforms vertices from world to
        ///     camera coordinate system.
        ///    
        ///     The camera coordinate system emulates the OpenGL's coordinate system having coordinate origin in a screen center,
        ///     X axis pointing right, Y axis pointing up and Z axis pointing towards the viewer
        ///     except that image is vertically flipped after the render.
        ///     This means that all visible objects are placed in z-negative area, or exactly in -zNear &gt; z &gt; -zFar since
        ///     zNear and zFar are positive.
        ///     For example, at fovY = PI/2 the point (0, 1, -1) will be projected to (width/2, 0) screen point,
        ///     (1, 0, -1) to (width/2 + height/2, height/2). Increasing fovY makes projection smaller and vice versa.
        ///    
        ///     The function does not create or clear output images before the rendering. This means that it can be used
        ///     for drawing over an existing image or for rendering a model into a 3D scene using pre-filled Z-buffer.
        ///    
        ///     Empty scene results in a depth buffer filled by the maximum value since every pixel is infinitely far from the camera.
        ///     Therefore, before rendering anything from scratch the depthBuf should be filled by zFar values (or by ones in INVDEPTH mode).
        ///    
        ///     There are special versions of this function named triangleRasterizeDepth and triangleRasterizeColor
        ///     for cases if a user needs a color image or a depth image alone; they may run slightly faster.
        /// </remarks>
        /// <param name="vertices">
        /// vertices coordinates array. Should contain values of CV_32FC3 type or a compatible one (e.g. cv::Vec3f, etc.)
        /// </param>
        /// <param name="indices">
        /// triangle vertices index array, 3 per triangle. Each index indicates a vertex in a vertices array.
        ///     Should contain CV_32SC3 values or compatible
        /// </param>
        /// <param name="colors">
        /// per-vertex colors of CV_32FC3 type or compatible. Can be empty or the same size as vertices array.
        ///     If the values are out of [0; 1] range, the result correctness is not guaranteed
        /// </param>
        /// <param name="colorBuf">
        /// an array representing the final rendered image. Should containt CV_32FC3 values and be the same size as depthBuf.
        ///     Not cleared before rendering, i.e. the content is reused as there is some pre-rendered scene.
        /// </param>
        /// <param name="depthBuf">
        /// an array of floats containing resulting Z buffer. Should contain float values and be the same size as colorBuf.
        ///     Not cleared before rendering, i.e. the content is reused as there is some pre-rendered scene.
        ///     Empty scene corresponds to all values set to zFar (or to 1.0 in INVDEPTH mode)
        /// </param>
        /// <param name="world2cam">
        /// a 4x3 or 4x4 float or double matrix containing inverted (sic!) camera pose
        /// </param>
        /// <param name="fovY">
        /// field of view in vertical direction, given in radians
        /// </param>
        /// <param name="zNear">
        /// minimum Z value to render, everything closer is clipped
        /// </param>
        /// <param name="zFar">
        /// maximum Z value to render, everything farther is clipped
        /// </param>
        /// <param name="settings">
        /// see TriangleRasterizeSettings. By default the smooth shading is on,
        ///     with CW culling and with disabled GL compatibility
        /// </param>
        public static void triangleRasterize(Mat vertices, Mat indices, Mat colors, Mat colorBuf, Mat depthBuf, Mat world2cam, double fovY, double zNear, double zFar, TriangleRasterizeSettings settings)
        {
            vertices?.ThrowIfDisposed();
            indices?.ThrowIfDisposed();
            colors?.ThrowIfDisposed();
            colorBuf?.ThrowIfDisposed();
            depthBuf?.ThrowIfDisposed();
            world2cam?.ThrowIfDisposed();
            settings?.ThrowIfDisposed();

            ptcloud_Ptcloud_triangleRasterize_10(vertices._nativeObj, indices._nativeObj, colors._nativeObj, colorBuf._nativeObj, depthBuf._nativeObj, world2cam._nativeObj, fovY, zNear, zFar, settings.getNativeObjAddr());

        }

        /// <summary>
        ///  Renders a set of triangles on a depth and color image
        /// </summary>
        /// <remarks>
        ///     Triangles can be drawn white (1.0, 1.0, 1.0), flat-shaded or with a color interpolation between vertices.
        ///     In flat-shaded mode the 1st vertex color of each triangle is used to fill the whole triangle.
        ///    
        ///     The world2cam is an inverted camera pose matrix in fact. It transforms vertices from world to
        ///     camera coordinate system.
        ///    
        ///     The camera coordinate system emulates the OpenGL's coordinate system having coordinate origin in a screen center,
        ///     X axis pointing right, Y axis pointing up and Z axis pointing towards the viewer
        ///     except that image is vertically flipped after the render.
        ///     This means that all visible objects are placed in z-negative area, or exactly in -zNear &gt; z &gt; -zFar since
        ///     zNear and zFar are positive.
        ///     For example, at fovY = PI/2 the point (0, 1, -1) will be projected to (width/2, 0) screen point,
        ///     (1, 0, -1) to (width/2 + height/2, height/2). Increasing fovY makes projection smaller and vice versa.
        ///    
        ///     The function does not create or clear output images before the rendering. This means that it can be used
        ///     for drawing over an existing image or for rendering a model into a 3D scene using pre-filled Z-buffer.
        ///    
        ///     Empty scene results in a depth buffer filled by the maximum value since every pixel is infinitely far from the camera.
        ///     Therefore, before rendering anything from scratch the depthBuf should be filled by zFar values (or by ones in INVDEPTH mode).
        ///    
        ///     There are special versions of this function named triangleRasterizeDepth and triangleRasterizeColor
        ///     for cases if a user needs a color image or a depth image alone; they may run slightly faster.
        /// </remarks>
        /// <param name="vertices">
        /// vertices coordinates array. Should contain values of CV_32FC3 type or a compatible one (e.g. cv::Vec3f, etc.)
        /// </param>
        /// <param name="indices">
        /// triangle vertices index array, 3 per triangle. Each index indicates a vertex in a vertices array.
        ///     Should contain CV_32SC3 values or compatible
        /// </param>
        /// <param name="colors">
        /// per-vertex colors of CV_32FC3 type or compatible. Can be empty or the same size as vertices array.
        ///     If the values are out of [0; 1] range, the result correctness is not guaranteed
        /// </param>
        /// <param name="colorBuf">
        /// an array representing the final rendered image. Should containt CV_32FC3 values and be the same size as depthBuf.
        ///     Not cleared before rendering, i.e. the content is reused as there is some pre-rendered scene.
        /// </param>
        /// <param name="depthBuf">
        /// an array of floats containing resulting Z buffer. Should contain float values and be the same size as colorBuf.
        ///     Not cleared before rendering, i.e. the content is reused as there is some pre-rendered scene.
        ///     Empty scene corresponds to all values set to zFar (or to 1.0 in INVDEPTH mode)
        /// </param>
        /// <param name="world2cam">
        /// a 4x3 or 4x4 float or double matrix containing inverted (sic!) camera pose
        /// </param>
        /// <param name="fovY">
        /// field of view in vertical direction, given in radians
        /// </param>
        /// <param name="zNear">
        /// minimum Z value to render, everything closer is clipped
        /// </param>
        /// <param name="zFar">
        /// maximum Z value to render, everything farther is clipped
        /// </param>
        /// <param name="settings">
        /// see TriangleRasterizeSettings. By default the smooth shading is on,
        ///     with CW culling and with disabled GL compatibility
        /// </param>
        public static void triangleRasterize(Mat vertices, Mat indices, Mat colors, Mat colorBuf, Mat depthBuf, Mat world2cam, double fovY, double zNear, double zFar)
        {
            vertices?.ThrowIfDisposed();
            indices?.ThrowIfDisposed();
            colors?.ThrowIfDisposed();
            colorBuf?.ThrowIfDisposed();
            depthBuf?.ThrowIfDisposed();
            world2cam?.ThrowIfDisposed();

            ptcloud_Ptcloud_triangleRasterize_11(vertices._nativeObj, indices._nativeObj, colors._nativeObj, colorBuf._nativeObj, depthBuf._nativeObj, world2cam._nativeObj, fovY, zNear, zFar);

        }

        //
        // C++:  void cv::triangleRasterizeDepth(Mat vertices, Mat indices, Mat& depthBuf, Mat world2cam, double fovY, double zNear, double zFar, TriangleRasterizeSettings settings = TriangleRasterizeSettings())
        //

        /// <summary>
        ///  Overloaded version of triangleRasterize() with depth-only rendering
        /// </summary>
        /// <param name="vertices">
        /// vertices coordinates array. Should contain values of CV_32FC3 type or a compatible one (e.g. cv::Vec3f, etc.)
        /// </param>
        /// <param name="indices">
        /// triangle vertices index array, 3 per triangle. Each index indicates a vertex in a vertices array.
        ///     Should contain CV_32SC3 values or compatible
        /// </param>
        /// <param name="depthBuf">
        /// an array of floats containing resulting Z buffer. Should contain float values and be the same size as colorBuf.
        ///     Not cleared before rendering, i.e. the content is reused as there is some pre-rendered scene.
        ///     Empty scene corresponds to all values set to zFar (or to 1.0 in INVDEPTH mode)
        /// </param>
        /// <param name="world2cam">
        /// a 4x3 or 4x4 float or double matrix containing inverted (sic!) camera pose
        /// </param>
        /// <param name="fovY">
        /// field of view in vertical direction, given in radians
        /// </param>
        /// <param name="zNear">
        /// minimum Z value to render, everything closer is clipped
        /// </param>
        /// <param name="zFar">
        /// maximum Z value to render, everything farther is clipped
        /// </param>
        /// <param name="settings">
        /// see TriangleRasterizeSettings. By default the smooth shading is on,
        ///     with CW culling and with disabled GL compatibility
        /// </param>
        public static void triangleRasterizeDepth(Mat vertices, Mat indices, Mat depthBuf, Mat world2cam, double fovY, double zNear, double zFar, TriangleRasterizeSettings settings)
        {
            vertices?.ThrowIfDisposed();
            indices?.ThrowIfDisposed();
            depthBuf?.ThrowIfDisposed();
            world2cam?.ThrowIfDisposed();
            settings?.ThrowIfDisposed();

            ptcloud_Ptcloud_triangleRasterizeDepth_10(vertices._nativeObj, indices._nativeObj, depthBuf._nativeObj, world2cam._nativeObj, fovY, zNear, zFar, settings.getNativeObjAddr());

        }

        /// <summary>
        ///  Overloaded version of triangleRasterize() with depth-only rendering
        /// </summary>
        /// <param name="vertices">
        /// vertices coordinates array. Should contain values of CV_32FC3 type or a compatible one (e.g. cv::Vec3f, etc.)
        /// </param>
        /// <param name="indices">
        /// triangle vertices index array, 3 per triangle. Each index indicates a vertex in a vertices array.
        ///     Should contain CV_32SC3 values or compatible
        /// </param>
        /// <param name="depthBuf">
        /// an array of floats containing resulting Z buffer. Should contain float values and be the same size as colorBuf.
        ///     Not cleared before rendering, i.e. the content is reused as there is some pre-rendered scene.
        ///     Empty scene corresponds to all values set to zFar (or to 1.0 in INVDEPTH mode)
        /// </param>
        /// <param name="world2cam">
        /// a 4x3 or 4x4 float or double matrix containing inverted (sic!) camera pose
        /// </param>
        /// <param name="fovY">
        /// field of view in vertical direction, given in radians
        /// </param>
        /// <param name="zNear">
        /// minimum Z value to render, everything closer is clipped
        /// </param>
        /// <param name="zFar">
        /// maximum Z value to render, everything farther is clipped
        /// </param>
        /// <param name="settings">
        /// see TriangleRasterizeSettings. By default the smooth shading is on,
        ///     with CW culling and with disabled GL compatibility
        /// </param>
        public static void triangleRasterizeDepth(Mat vertices, Mat indices, Mat depthBuf, Mat world2cam, double fovY, double zNear, double zFar)
        {
            vertices?.ThrowIfDisposed();
            indices?.ThrowIfDisposed();
            depthBuf?.ThrowIfDisposed();
            world2cam?.ThrowIfDisposed();

            ptcloud_Ptcloud_triangleRasterizeDepth_11(vertices._nativeObj, indices._nativeObj, depthBuf._nativeObj, world2cam._nativeObj, fovY, zNear, zFar);

        }

        //
        // C++:  void cv::triangleRasterizeColor(Mat vertices, Mat indices, Mat colors, Mat& colorBuf, Mat world2cam, double fovY, double zNear, double zFar, TriangleRasterizeSettings settings = TriangleRasterizeSettings())
        //

        /// <summary>
        ///  Overloaded version of triangleRasterize() with color-only rendering
        /// </summary>
        /// <param name="vertices">
        /// vertices coordinates array. Should contain values of CV_32FC3 type or a compatible one (e.g. cv::Vec3f, etc.)
        /// </param>
        /// <param name="indices">
        /// triangle vertices index array, 3 per triangle. Each index indicates a vertex in a vertices array.
        ///     Should contain CV_32SC3 values or compatible
        /// </param>
        /// <param name="colors">
        /// per-vertex colors of CV_32FC3 type or compatible. Can be empty or the same size as vertices array.
        ///     If the values are out of [0; 1] range, the result correctness is not guaranteed
        /// </param>
        /// <param name="colorBuf">
        /// an array representing the final rendered image. Should containt CV_32FC3 values and be the same size as depthBuf.
        ///     Not cleared before rendering, i.e. the content is reused as there is some pre-rendered scene.
        /// </param>
        /// <param name="world2cam">
        /// a 4x3 or 4x4 float or double matrix containing inverted (sic!) camera pose
        /// </param>
        /// <param name="fovY">
        /// field of view in vertical direction, given in radians
        /// </param>
        /// <param name="zNear">
        /// minimum Z value to render, everything closer is clipped
        /// </param>
        /// <param name="zFar">
        /// maximum Z value to render, everything farther is clipped
        /// </param>
        /// <param name="settings">
        /// see TriangleRasterizeSettings. By default the smooth shading is on,
        ///     with CW culling and with disabled GL compatibility
        /// </param>
        public static void triangleRasterizeColor(Mat vertices, Mat indices, Mat colors, Mat colorBuf, Mat world2cam, double fovY, double zNear, double zFar, TriangleRasterizeSettings settings)
        {
            vertices?.ThrowIfDisposed();
            indices?.ThrowIfDisposed();
            colors?.ThrowIfDisposed();
            colorBuf?.ThrowIfDisposed();
            world2cam?.ThrowIfDisposed();
            settings?.ThrowIfDisposed();

            ptcloud_Ptcloud_triangleRasterizeColor_10(vertices._nativeObj, indices._nativeObj, colors._nativeObj, colorBuf._nativeObj, world2cam._nativeObj, fovY, zNear, zFar, settings.getNativeObjAddr());

        }

        /// <summary>
        ///  Overloaded version of triangleRasterize() with color-only rendering
        /// </summary>
        /// <param name="vertices">
        /// vertices coordinates array. Should contain values of CV_32FC3 type or a compatible one (e.g. cv::Vec3f, etc.)
        /// </param>
        /// <param name="indices">
        /// triangle vertices index array, 3 per triangle. Each index indicates a vertex in a vertices array.
        ///     Should contain CV_32SC3 values or compatible
        /// </param>
        /// <param name="colors">
        /// per-vertex colors of CV_32FC3 type or compatible. Can be empty or the same size as vertices array.
        ///     If the values are out of [0; 1] range, the result correctness is not guaranteed
        /// </param>
        /// <param name="colorBuf">
        /// an array representing the final rendered image. Should containt CV_32FC3 values and be the same size as depthBuf.
        ///     Not cleared before rendering, i.e. the content is reused as there is some pre-rendered scene.
        /// </param>
        /// <param name="world2cam">
        /// a 4x3 or 4x4 float or double matrix containing inverted (sic!) camera pose
        /// </param>
        /// <param name="fovY">
        /// field of view in vertical direction, given in radians
        /// </param>
        /// <param name="zNear">
        /// minimum Z value to render, everything closer is clipped
        /// </param>
        /// <param name="zFar">
        /// maximum Z value to render, everything farther is clipped
        /// </param>
        /// <param name="settings">
        /// see TriangleRasterizeSettings. By default the smooth shading is on,
        ///     with CW culling and with disabled GL compatibility
        /// </param>
        public static void triangleRasterizeColor(Mat vertices, Mat indices, Mat colors, Mat colorBuf, Mat world2cam, double fovY, double zNear, double zFar)
        {
            vertices?.ThrowIfDisposed();
            indices?.ThrowIfDisposed();
            colors?.ThrowIfDisposed();
            colorBuf?.ThrowIfDisposed();
            world2cam?.ThrowIfDisposed();

            ptcloud_Ptcloud_triangleRasterizeColor_11(vertices._nativeObj, indices._nativeObj, colors._nativeObj, colorBuf._nativeObj, world2cam._nativeObj, fovY, zNear, zFar);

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
        public static void registerDepth(Mat unregisteredCameraMatrix, Mat registeredCameraMatrix, Mat registeredDistCoeffs, Mat Rt, Mat unregisteredDepth, Size outputImagePlaneSize, Mat registeredDepth, bool depthDilation)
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
        public static void registerDepth(Mat unregisteredCameraMatrix, Mat registeredCameraMatrix, Mat registeredDistCoeffs, Mat Rt, Mat unregisteredDepth, Size outputImagePlaneSize, Mat registeredDepth)
        {
            unregisteredCameraMatrix?.ThrowIfDisposed();
            registeredCameraMatrix?.ThrowIfDisposed();
            registeredDistCoeffs?.ThrowIfDisposed();
            Rt?.ThrowIfDisposed();
            unregisteredDepth?.ThrowIfDisposed();
            registeredDepth?.ThrowIfDisposed();

            ptcloud_Ptcloud_registerDepth_11(unregisteredCameraMatrix._nativeObj, registeredCameraMatrix._nativeObj, registeredDistCoeffs._nativeObj, Rt._nativeObj, unregisteredDepth._nativeObj, outputImagePlaneSize.width, outputImagePlaneSize.height, registeredDepth._nativeObj);

        }

        //
        // C++:  void cv::depthTo3dSparse(Mat depth, Mat in_K, Mat in_points, Mat& points3d)
        //

        /// <param name="depth">
        /// the depth image
        /// </param>
        /// <param name="in_K">
        /// 
        /// </param>
        /// <param name="in_points">
        /// the list of xy coordinates
        /// </param>
        /// <param name="points3d">
        /// the resulting 3d points (point is represented by 4 chanels value [x, y, z, 0])
        /// </param>
        public static void depthTo3dSparse(Mat depth, Mat in_K, Mat in_points, Mat points3d)
        {
            depth?.ThrowIfDisposed();
            in_K?.ThrowIfDisposed();
            in_points?.ThrowIfDisposed();
            points3d?.ThrowIfDisposed();

            ptcloud_Ptcloud_depthTo3dSparse_10(depth._nativeObj, in_K._nativeObj, in_points._nativeObj, points3d._nativeObj);

        }

        //
        // C++:  void cv::depthTo3d(Mat depth, Mat K, Mat& points3d, Mat mask = Mat())
        //

        /// <remarks>
        ///  Converts a depth image to 3d points. If the mask is empty then the resulting array has the same dimensions as `depth`,
        ///     otherwise it is 1d vector containing mask-enabled values only.
        ///     The coordinate system is x pointing left, y down and z away from the camera
        /// </remarks>
        /// <param name="depth">
        /// the depth image (if given as short int CV_U, it is assumed to be the depth in millimeters
        ///                  (as done with the Microsoft Kinect), otherwise, if given as CV_32F or CV_64F, it is assumed in meters)
        /// </param>
        /// <param name="K">
        /// The calibration matrix
        /// </param>
        /// <param name="points3d">
        /// the resulting 3d points (point is represented by 4 channels value [x, y, z, 0]). They are of the same depth as `depth` if it is CV_32F or CV_64F, and the
        ///            depth of `K` if `depth` is of depth CV_16U or CV_16S
        /// </param>
        /// <param name="mask">
        /// the mask of the points to consider (can be empty)
        /// </param>
        public static void depthTo3d(Mat depth, Mat K, Mat points3d, Mat mask)
        {
            depth?.ThrowIfDisposed();
            K?.ThrowIfDisposed();
            points3d?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();

            ptcloud_Ptcloud_depthTo3d_10(depth._nativeObj, K._nativeObj, points3d._nativeObj, mask._nativeObj);

        }

        /// <remarks>
        ///  Converts a depth image to 3d points. If the mask is empty then the resulting array has the same dimensions as `depth`,
        ///     otherwise it is 1d vector containing mask-enabled values only.
        ///     The coordinate system is x pointing left, y down and z away from the camera
        /// </remarks>
        /// <param name="depth">
        /// the depth image (if given as short int CV_U, it is assumed to be the depth in millimeters
        ///                  (as done with the Microsoft Kinect), otherwise, if given as CV_32F or CV_64F, it is assumed in meters)
        /// </param>
        /// <param name="K">
        /// The calibration matrix
        /// </param>
        /// <param name="points3d">
        /// the resulting 3d points (point is represented by 4 channels value [x, y, z, 0]). They are of the same depth as `depth` if it is CV_32F or CV_64F, and the
        ///            depth of `K` if `depth` is of depth CV_16U or CV_16S
        /// </param>
        /// <param name="mask">
        /// the mask of the points to consider (can be empty)
        /// </param>
        public static void depthTo3d(Mat depth, Mat K, Mat points3d)
        {
            depth?.ThrowIfDisposed();
            K?.ThrowIfDisposed();
            points3d?.ThrowIfDisposed();

            ptcloud_Ptcloud_depthTo3d_11(depth._nativeObj, K._nativeObj, points3d._nativeObj);

        }

        //
        // C++:  void cv::rescaleDepth(Mat _in, int type, Mat& _out, double depth_factor = 1000.0)
        //

        /// <remarks>
        ///  If the input image is of type CV_16UC1 (like the Kinect one), the image is converted to floats, divided
        ///     by depth_factor to get a depth in meters, and the values 0 are converted to std::numeric_limits<float>::quiet_NaN()
        ///     Otherwise, the image is simply converted to floats
        /// </remarks>
        /// <param name="in">
        /// the depth image (if given as short int CV_U, it is assumed to be the depth in millimeters
        ///                  (as done with the Microsoft Kinect), it is assumed in meters)
        /// </param>
        /// <param name="type">
        /// the desired output depth (CV_32F or CV_64F)
        /// </param>
        /// <param name="out">
        /// The rescaled float depth image
        /// </param>
        /// <param name="depth_factor">
        /// (optional) factor by which depth is converted to distance (by default = 1000.0 for Kinect sensor)
        /// </param>
        public static void rescaleDepth(Mat _in, int type, Mat _out, double depth_factor)
        {
            _in?.ThrowIfDisposed();
            _out?.ThrowIfDisposed();

            ptcloud_Ptcloud_rescaleDepth_10(_in._nativeObj, type, _out._nativeObj, depth_factor);

        }

        /// <remarks>
        ///  If the input image is of type CV_16UC1 (like the Kinect one), the image is converted to floats, divided
        ///     by depth_factor to get a depth in meters, and the values 0 are converted to std::numeric_limits<float>::quiet_NaN()
        ///     Otherwise, the image is simply converted to floats
        /// </remarks>
        /// <param name="in">
        /// the depth image (if given as short int CV_U, it is assumed to be the depth in millimeters
        ///                  (as done with the Microsoft Kinect), it is assumed in meters)
        /// </param>
        /// <param name="type">
        /// the desired output depth (CV_32F or CV_64F)
        /// </param>
        /// <param name="out">
        /// The rescaled float depth image
        /// </param>
        /// <param name="depth_factor">
        /// (optional) factor by which depth is converted to distance (by default = 1000.0 for Kinect sensor)
        /// </param>
        public static void rescaleDepth(Mat _in, int type, Mat _out)
        {
            _in?.ThrowIfDisposed();
            _out?.ThrowIfDisposed();

            ptcloud_Ptcloud_rescaleDepth_11(_in._nativeObj, type, _out._nativeObj);

        }

        //
        // C++:  void cv::warpFrame(Mat depth, Mat image, Mat mask, Mat Rt, Mat cameraMatrix, Mat& warpedDepth = Mat(), Mat& warpedImage = Mat(), Mat& warpedMask = Mat())
        //

        /// <remarks>
        ///  Warps depth or RGB-D image by reprojecting it in 3d, applying Rt transformation
        ///     and then projecting it back onto the image plane.
        ///     This function can be used to visualize the results of the Odometry algorithm.
        /// </remarks>
        /// <param name="depth">
        /// Depth data, should be 1-channel CV_16U, CV_16S, CV_32F or CV_64F
        /// </param>
        /// <param name="image">
        /// RGB image (optional), should be 1-, 3- or 4-channel CV_8U
        /// </param>
        /// <param name="mask">
        /// Mask of used pixels (optional), should be CV_8UC1, CV_8SC1 or CV_BoolC1
        /// </param>
        /// <param name="Rt">
        /// Rotation+translation matrix (3x4 or 4x4) to be applied to depth points
        /// </param>
        /// <param name="cameraMatrix">
        /// Camera intrinsics matrix (3x3)
        /// </param>
        /// <param name="warpedDepth">
        /// The warped depth data (optional)
        /// </param>
        /// <param name="warpedImage">
        /// The warped RGB image (optional)
        /// </param>
        /// <param name="warpedMask">
        /// The mask of valid pixels in warped image (optional)
        /// </param>
        public static void warpFrame(Mat depth, Mat image, Mat mask, Mat Rt, Mat cameraMatrix, Mat warpedDepth, Mat warpedImage, Mat warpedMask)
        {
            depth?.ThrowIfDisposed();
            image?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            Rt?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            warpedDepth?.ThrowIfDisposed();
            warpedImage?.ThrowIfDisposed();
            warpedMask?.ThrowIfDisposed();

            ptcloud_Ptcloud_warpFrame_10(depth._nativeObj, image._nativeObj, mask._nativeObj, Rt._nativeObj, cameraMatrix._nativeObj, warpedDepth._nativeObj, warpedImage._nativeObj, warpedMask._nativeObj);

        }

        /// <remarks>
        ///  Warps depth or RGB-D image by reprojecting it in 3d, applying Rt transformation
        ///     and then projecting it back onto the image plane.
        ///     This function can be used to visualize the results of the Odometry algorithm.
        /// </remarks>
        /// <param name="depth">
        /// Depth data, should be 1-channel CV_16U, CV_16S, CV_32F or CV_64F
        /// </param>
        /// <param name="image">
        /// RGB image (optional), should be 1-, 3- or 4-channel CV_8U
        /// </param>
        /// <param name="mask">
        /// Mask of used pixels (optional), should be CV_8UC1, CV_8SC1 or CV_BoolC1
        /// </param>
        /// <param name="Rt">
        /// Rotation+translation matrix (3x4 or 4x4) to be applied to depth points
        /// </param>
        /// <param name="cameraMatrix">
        /// Camera intrinsics matrix (3x3)
        /// </param>
        /// <param name="warpedDepth">
        /// The warped depth data (optional)
        /// </param>
        /// <param name="warpedImage">
        /// The warped RGB image (optional)
        /// </param>
        /// <param name="warpedMask">
        /// The mask of valid pixels in warped image (optional)
        /// </param>
        public static void warpFrame(Mat depth, Mat image, Mat mask, Mat Rt, Mat cameraMatrix, Mat warpedDepth, Mat warpedImage)
        {
            depth?.ThrowIfDisposed();
            image?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            Rt?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            warpedDepth?.ThrowIfDisposed();
            warpedImage?.ThrowIfDisposed();

            ptcloud_Ptcloud_warpFrame_11(depth._nativeObj, image._nativeObj, mask._nativeObj, Rt._nativeObj, cameraMatrix._nativeObj, warpedDepth._nativeObj, warpedImage._nativeObj);

        }

        /// <remarks>
        ///  Warps depth or RGB-D image by reprojecting it in 3d, applying Rt transformation
        ///     and then projecting it back onto the image plane.
        ///     This function can be used to visualize the results of the Odometry algorithm.
        /// </remarks>
        /// <param name="depth">
        /// Depth data, should be 1-channel CV_16U, CV_16S, CV_32F or CV_64F
        /// </param>
        /// <param name="image">
        /// RGB image (optional), should be 1-, 3- or 4-channel CV_8U
        /// </param>
        /// <param name="mask">
        /// Mask of used pixels (optional), should be CV_8UC1, CV_8SC1 or CV_BoolC1
        /// </param>
        /// <param name="Rt">
        /// Rotation+translation matrix (3x4 or 4x4) to be applied to depth points
        /// </param>
        /// <param name="cameraMatrix">
        /// Camera intrinsics matrix (3x3)
        /// </param>
        /// <param name="warpedDepth">
        /// The warped depth data (optional)
        /// </param>
        /// <param name="warpedImage">
        /// The warped RGB image (optional)
        /// </param>
        /// <param name="warpedMask">
        /// The mask of valid pixels in warped image (optional)
        /// </param>
        public static void warpFrame(Mat depth, Mat image, Mat mask, Mat Rt, Mat cameraMatrix, Mat warpedDepth)
        {
            depth?.ThrowIfDisposed();
            image?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            Rt?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            warpedDepth?.ThrowIfDisposed();

            ptcloud_Ptcloud_warpFrame_12(depth._nativeObj, image._nativeObj, mask._nativeObj, Rt._nativeObj, cameraMatrix._nativeObj, warpedDepth._nativeObj);

        }

        /// <remarks>
        ///  Warps depth or RGB-D image by reprojecting it in 3d, applying Rt transformation
        ///     and then projecting it back onto the image plane.
        ///     This function can be used to visualize the results of the Odometry algorithm.
        /// </remarks>
        /// <param name="depth">
        /// Depth data, should be 1-channel CV_16U, CV_16S, CV_32F or CV_64F
        /// </param>
        /// <param name="image">
        /// RGB image (optional), should be 1-, 3- or 4-channel CV_8U
        /// </param>
        /// <param name="mask">
        /// Mask of used pixels (optional), should be CV_8UC1, CV_8SC1 or CV_BoolC1
        /// </param>
        /// <param name="Rt">
        /// Rotation+translation matrix (3x4 or 4x4) to be applied to depth points
        /// </param>
        /// <param name="cameraMatrix">
        /// Camera intrinsics matrix (3x3)
        /// </param>
        /// <param name="warpedDepth">
        /// The warped depth data (optional)
        /// </param>
        /// <param name="warpedImage">
        /// The warped RGB image (optional)
        /// </param>
        /// <param name="warpedMask">
        /// The mask of valid pixels in warped image (optional)
        /// </param>
        public static void warpFrame(Mat depth, Mat image, Mat mask, Mat Rt, Mat cameraMatrix)
        {
            depth?.ThrowIfDisposed();
            image?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            Rt?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();

            ptcloud_Ptcloud_warpFrame_13(depth._nativeObj, image._nativeObj, mask._nativeObj, Rt._nativeObj, cameraMatrix._nativeObj);

        }

        //
        // C++:  void cv::findPlanes(Mat points3d, Mat normals, Mat& mask, Mat& plane_coefficients, int block_size = 40, int min_size = 40*40, double threshold = 0.01, double sensor_error_a = 0, double sensor_error_b = 0, double sensor_error_c = 0, RgbdPlaneMethod method = RGBD_PLANE_METHOD_DEFAULT)
        //

        /// <remarks>
        ///  Find the planes in a depth image
        /// </remarks>
        /// <param name="points3d">
        /// the 3d points organized like the depth image: rows x cols with 3 channels
        /// </param>
        /// <param name="normals">
        /// the normals for every point in the depth image; optional, can be empty
        /// </param>
        /// <param name="mask">
        /// An image where each pixel is labeled with the plane it belongs to
        ///            and 255 if it does not belong to any plane
        /// </param>
        /// <param name="plane_coefficients">
        /// the coefficients of the corresponding planes (a,b,c,d) such that ax+by+cz+d=0, norm(a,b,c)=1
        ///            and c &lt; 0 (so that the normal points towards the camera)
        /// </param>
        /// <param name="block_size">
        /// The size of the blocks to look at for a stable MSE
        /// </param>
        /// <param name="min_size">
        /// The minimum size of a cluster to be considered a plane
        /// </param>
        /// <param name="threshold">
        /// The maximum distance of a point from a plane to belong to it (in meters)
        /// </param>
        /// <param name="sensor_error_a">
        /// coefficient of the sensor error. 0 by default, use 0.0075 for a Kinect
        /// </param>
        /// <param name="sensor_error_b">
        /// coefficient of the sensor error. 0 by default
        /// </param>
        /// <param name="sensor_error_c">
        /// coefficient of the sensor error. 0 by default
        /// </param>
        /// <param name="method">
        /// The method to use to compute the planes.
        /// </param>
        public static void findPlanes(Mat points3d, Mat normals, Mat mask, Mat plane_coefficients, int block_size, int min_size, double threshold, double sensor_error_a, double sensor_error_b, double sensor_error_c, int method)
        {
            points3d?.ThrowIfDisposed();
            normals?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            plane_coefficients?.ThrowIfDisposed();

            ptcloud_Ptcloud_findPlanes_10(points3d._nativeObj, normals._nativeObj, mask._nativeObj, plane_coefficients._nativeObj, block_size, min_size, threshold, sensor_error_a, sensor_error_b, sensor_error_c, method);

        }

        /// <remarks>
        ///  Find the planes in a depth image
        /// </remarks>
        /// <param name="points3d">
        /// the 3d points organized like the depth image: rows x cols with 3 channels
        /// </param>
        /// <param name="normals">
        /// the normals for every point in the depth image; optional, can be empty
        /// </param>
        /// <param name="mask">
        /// An image where each pixel is labeled with the plane it belongs to
        ///            and 255 if it does not belong to any plane
        /// </param>
        /// <param name="plane_coefficients">
        /// the coefficients of the corresponding planes (a,b,c,d) such that ax+by+cz+d=0, norm(a,b,c)=1
        ///            and c &lt; 0 (so that the normal points towards the camera)
        /// </param>
        /// <param name="block_size">
        /// The size of the blocks to look at for a stable MSE
        /// </param>
        /// <param name="min_size">
        /// The minimum size of a cluster to be considered a plane
        /// </param>
        /// <param name="threshold">
        /// The maximum distance of a point from a plane to belong to it (in meters)
        /// </param>
        /// <param name="sensor_error_a">
        /// coefficient of the sensor error. 0 by default, use 0.0075 for a Kinect
        /// </param>
        /// <param name="sensor_error_b">
        /// coefficient of the sensor error. 0 by default
        /// </param>
        /// <param name="sensor_error_c">
        /// coefficient of the sensor error. 0 by default
        /// </param>
        /// <param name="method">
        /// The method to use to compute the planes.
        /// </param>
        public static void findPlanes(Mat points3d, Mat normals, Mat mask, Mat plane_coefficients, int block_size, int min_size, double threshold, double sensor_error_a, double sensor_error_b, double sensor_error_c)
        {
            points3d?.ThrowIfDisposed();
            normals?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            plane_coefficients?.ThrowIfDisposed();

            ptcloud_Ptcloud_findPlanes_11(points3d._nativeObj, normals._nativeObj, mask._nativeObj, plane_coefficients._nativeObj, block_size, min_size, threshold, sensor_error_a, sensor_error_b, sensor_error_c);

        }

        /// <remarks>
        ///  Find the planes in a depth image
        /// </remarks>
        /// <param name="points3d">
        /// the 3d points organized like the depth image: rows x cols with 3 channels
        /// </param>
        /// <param name="normals">
        /// the normals for every point in the depth image; optional, can be empty
        /// </param>
        /// <param name="mask">
        /// An image where each pixel is labeled with the plane it belongs to
        ///            and 255 if it does not belong to any plane
        /// </param>
        /// <param name="plane_coefficients">
        /// the coefficients of the corresponding planes (a,b,c,d) such that ax+by+cz+d=0, norm(a,b,c)=1
        ///            and c &lt; 0 (so that the normal points towards the camera)
        /// </param>
        /// <param name="block_size">
        /// The size of the blocks to look at for a stable MSE
        /// </param>
        /// <param name="min_size">
        /// The minimum size of a cluster to be considered a plane
        /// </param>
        /// <param name="threshold">
        /// The maximum distance of a point from a plane to belong to it (in meters)
        /// </param>
        /// <param name="sensor_error_a">
        /// coefficient of the sensor error. 0 by default, use 0.0075 for a Kinect
        /// </param>
        /// <param name="sensor_error_b">
        /// coefficient of the sensor error. 0 by default
        /// </param>
        /// <param name="sensor_error_c">
        /// coefficient of the sensor error. 0 by default
        /// </param>
        /// <param name="method">
        /// The method to use to compute the planes.
        /// </param>
        public static void findPlanes(Mat points3d, Mat normals, Mat mask, Mat plane_coefficients, int block_size, int min_size, double threshold, double sensor_error_a, double sensor_error_b)
        {
            points3d?.ThrowIfDisposed();
            normals?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            plane_coefficients?.ThrowIfDisposed();

            ptcloud_Ptcloud_findPlanes_12(points3d._nativeObj, normals._nativeObj, mask._nativeObj, plane_coefficients._nativeObj, block_size, min_size, threshold, sensor_error_a, sensor_error_b);

        }

        /// <remarks>
        ///  Find the planes in a depth image
        /// </remarks>
        /// <param name="points3d">
        /// the 3d points organized like the depth image: rows x cols with 3 channels
        /// </param>
        /// <param name="normals">
        /// the normals for every point in the depth image; optional, can be empty
        /// </param>
        /// <param name="mask">
        /// An image where each pixel is labeled with the plane it belongs to
        ///            and 255 if it does not belong to any plane
        /// </param>
        /// <param name="plane_coefficients">
        /// the coefficients of the corresponding planes (a,b,c,d) such that ax+by+cz+d=0, norm(a,b,c)=1
        ///            and c &lt; 0 (so that the normal points towards the camera)
        /// </param>
        /// <param name="block_size">
        /// The size of the blocks to look at for a stable MSE
        /// </param>
        /// <param name="min_size">
        /// The minimum size of a cluster to be considered a plane
        /// </param>
        /// <param name="threshold">
        /// The maximum distance of a point from a plane to belong to it (in meters)
        /// </param>
        /// <param name="sensor_error_a">
        /// coefficient of the sensor error. 0 by default, use 0.0075 for a Kinect
        /// </param>
        /// <param name="sensor_error_b">
        /// coefficient of the sensor error. 0 by default
        /// </param>
        /// <param name="sensor_error_c">
        /// coefficient of the sensor error. 0 by default
        /// </param>
        /// <param name="method">
        /// The method to use to compute the planes.
        /// </param>
        public static void findPlanes(Mat points3d, Mat normals, Mat mask, Mat plane_coefficients, int block_size, int min_size, double threshold, double sensor_error_a)
        {
            points3d?.ThrowIfDisposed();
            normals?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            plane_coefficients?.ThrowIfDisposed();

            ptcloud_Ptcloud_findPlanes_13(points3d._nativeObj, normals._nativeObj, mask._nativeObj, plane_coefficients._nativeObj, block_size, min_size, threshold, sensor_error_a);

        }

        /// <remarks>
        ///  Find the planes in a depth image
        /// </remarks>
        /// <param name="points3d">
        /// the 3d points organized like the depth image: rows x cols with 3 channels
        /// </param>
        /// <param name="normals">
        /// the normals for every point in the depth image; optional, can be empty
        /// </param>
        /// <param name="mask">
        /// An image where each pixel is labeled with the plane it belongs to
        ///            and 255 if it does not belong to any plane
        /// </param>
        /// <param name="plane_coefficients">
        /// the coefficients of the corresponding planes (a,b,c,d) such that ax+by+cz+d=0, norm(a,b,c)=1
        ///            and c &lt; 0 (so that the normal points towards the camera)
        /// </param>
        /// <param name="block_size">
        /// The size of the blocks to look at for a stable MSE
        /// </param>
        /// <param name="min_size">
        /// The minimum size of a cluster to be considered a plane
        /// </param>
        /// <param name="threshold">
        /// The maximum distance of a point from a plane to belong to it (in meters)
        /// </param>
        /// <param name="sensor_error_a">
        /// coefficient of the sensor error. 0 by default, use 0.0075 for a Kinect
        /// </param>
        /// <param name="sensor_error_b">
        /// coefficient of the sensor error. 0 by default
        /// </param>
        /// <param name="sensor_error_c">
        /// coefficient of the sensor error. 0 by default
        /// </param>
        /// <param name="method">
        /// The method to use to compute the planes.
        /// </param>
        public static void findPlanes(Mat points3d, Mat normals, Mat mask, Mat plane_coefficients, int block_size, int min_size, double threshold)
        {
            points3d?.ThrowIfDisposed();
            normals?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            plane_coefficients?.ThrowIfDisposed();

            ptcloud_Ptcloud_findPlanes_14(points3d._nativeObj, normals._nativeObj, mask._nativeObj, plane_coefficients._nativeObj, block_size, min_size, threshold);

        }

        /// <remarks>
        ///  Find the planes in a depth image
        /// </remarks>
        /// <param name="points3d">
        /// the 3d points organized like the depth image: rows x cols with 3 channels
        /// </param>
        /// <param name="normals">
        /// the normals for every point in the depth image; optional, can be empty
        /// </param>
        /// <param name="mask">
        /// An image where each pixel is labeled with the plane it belongs to
        ///            and 255 if it does not belong to any plane
        /// </param>
        /// <param name="plane_coefficients">
        /// the coefficients of the corresponding planes (a,b,c,d) such that ax+by+cz+d=0, norm(a,b,c)=1
        ///            and c &lt; 0 (so that the normal points towards the camera)
        /// </param>
        /// <param name="block_size">
        /// The size of the blocks to look at for a stable MSE
        /// </param>
        /// <param name="min_size">
        /// The minimum size of a cluster to be considered a plane
        /// </param>
        /// <param name="threshold">
        /// The maximum distance of a point from a plane to belong to it (in meters)
        /// </param>
        /// <param name="sensor_error_a">
        /// coefficient of the sensor error. 0 by default, use 0.0075 for a Kinect
        /// </param>
        /// <param name="sensor_error_b">
        /// coefficient of the sensor error. 0 by default
        /// </param>
        /// <param name="sensor_error_c">
        /// coefficient of the sensor error. 0 by default
        /// </param>
        /// <param name="method">
        /// The method to use to compute the planes.
        /// </param>
        public static void findPlanes(Mat points3d, Mat normals, Mat mask, Mat plane_coefficients, int block_size, int min_size)
        {
            points3d?.ThrowIfDisposed();
            normals?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            plane_coefficients?.ThrowIfDisposed();

            ptcloud_Ptcloud_findPlanes_15(points3d._nativeObj, normals._nativeObj, mask._nativeObj, plane_coefficients._nativeObj, block_size, min_size);

        }

        /// <remarks>
        ///  Find the planes in a depth image
        /// </remarks>
        /// <param name="points3d">
        /// the 3d points organized like the depth image: rows x cols with 3 channels
        /// </param>
        /// <param name="normals">
        /// the normals for every point in the depth image; optional, can be empty
        /// </param>
        /// <param name="mask">
        /// An image where each pixel is labeled with the plane it belongs to
        ///            and 255 if it does not belong to any plane
        /// </param>
        /// <param name="plane_coefficients">
        /// the coefficients of the corresponding planes (a,b,c,d) such that ax+by+cz+d=0, norm(a,b,c)=1
        ///            and c &lt; 0 (so that the normal points towards the camera)
        /// </param>
        /// <param name="block_size">
        /// The size of the blocks to look at for a stable MSE
        /// </param>
        /// <param name="min_size">
        /// The minimum size of a cluster to be considered a plane
        /// </param>
        /// <param name="threshold">
        /// The maximum distance of a point from a plane to belong to it (in meters)
        /// </param>
        /// <param name="sensor_error_a">
        /// coefficient of the sensor error. 0 by default, use 0.0075 for a Kinect
        /// </param>
        /// <param name="sensor_error_b">
        /// coefficient of the sensor error. 0 by default
        /// </param>
        /// <param name="sensor_error_c">
        /// coefficient of the sensor error. 0 by default
        /// </param>
        /// <param name="method">
        /// The method to use to compute the planes.
        /// </param>
        public static void findPlanes(Mat points3d, Mat normals, Mat mask, Mat plane_coefficients, int block_size)
        {
            points3d?.ThrowIfDisposed();
            normals?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            plane_coefficients?.ThrowIfDisposed();

            ptcloud_Ptcloud_findPlanes_16(points3d._nativeObj, normals._nativeObj, mask._nativeObj, plane_coefficients._nativeObj, block_size);

        }

        /// <remarks>
        ///  Find the planes in a depth image
        /// </remarks>
        /// <param name="points3d">
        /// the 3d points organized like the depth image: rows x cols with 3 channels
        /// </param>
        /// <param name="normals">
        /// the normals for every point in the depth image; optional, can be empty
        /// </param>
        /// <param name="mask">
        /// An image where each pixel is labeled with the plane it belongs to
        ///            and 255 if it does not belong to any plane
        /// </param>
        /// <param name="plane_coefficients">
        /// the coefficients of the corresponding planes (a,b,c,d) such that ax+by+cz+d=0, norm(a,b,c)=1
        ///            and c &lt; 0 (so that the normal points towards the camera)
        /// </param>
        /// <param name="block_size">
        /// The size of the blocks to look at for a stable MSE
        /// </param>
        /// <param name="min_size">
        /// The minimum size of a cluster to be considered a plane
        /// </param>
        /// <param name="threshold">
        /// The maximum distance of a point from a plane to belong to it (in meters)
        /// </param>
        /// <param name="sensor_error_a">
        /// coefficient of the sensor error. 0 by default, use 0.0075 for a Kinect
        /// </param>
        /// <param name="sensor_error_b">
        /// coefficient of the sensor error. 0 by default
        /// </param>
        /// <param name="sensor_error_c">
        /// coefficient of the sensor error. 0 by default
        /// </param>
        /// <param name="method">
        /// The method to use to compute the planes.
        /// </param>
        public static void findPlanes(Mat points3d, Mat normals, Mat mask, Mat plane_coefficients)
        {
            points3d?.ThrowIfDisposed();
            normals?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            plane_coefficients?.ThrowIfDisposed();

            ptcloud_Ptcloud_findPlanes_17(points3d._nativeObj, normals._nativeObj, mask._nativeObj, plane_coefficients._nativeObj);

        }

        //
        // C++:  void cv::viz3d::setPerspective(String win_name, float fov, float z_near, float z_far)
        //

        /// <summary>
        ///  Sets the view's perspective on a viz3d window.
        /// </summary>
        /// <param name="win_name">
        /// Name of the viz3d window.
        /// </param>
        /// <param name="fov">
        /// Vertical field of view in radians.
        /// </param>
        /// <param name="z_near">
        /// Minimum clip distance.
        /// </param>
        /// <param name="z_far">
        /// Maximum clip distance.
        /// </param>
        public static void setPerspective(string win_name, float fov, float z_near, float z_far)
        {

            ptcloud_Ptcloud_setPerspective_10(win_name, fov, z_near, z_far);

        }

        //
        // C++:  void cv::viz3d::setGridVisible(String win_name, bool visible)
        //

        /// <summary>
        ///  Hides or shows the grid on a viz3d window.
        /// </summary>
        /// <param name="win_name">
        /// Name of the viz3d window.
        /// </param>
        /// <param name="visible">
        /// Should the grid be shown?
        /// </param>
        public static void setGridVisible(string win_name, bool visible)
        {

            ptcloud_Ptcloud_setGridVisible_10(win_name, visible);

        }

        //
        // C++:  void cv::viz3d::setSun(String win_name, Vec3f direction, Vec3f ambient, Vec3f diffuse)
        //

        // Unknown type 'Vec3f' (I), skipping the function

        //
        // C++:  void cv::viz3d::setSky(String win_name, Vec3f color)
        //

        // Unknown type 'Vec3f' (I), skipping the function

        //
        // C++:  void cv::viz3d::showBox(String win_name, String obj_name, Vec3f size, Vec3f color, RenderMode mode = RENDER_SIMPLE)
        //

        // Unknown type 'Vec3f' (I), skipping the function

        //
        // C++:  void cv::viz3d::showPlane(String win_name, String obj_name, Vec2f size, Vec3f color, RenderMode mode = RENDER_SIMPLE)
        //

        // Unknown type 'Vec2f' (I), skipping the function

        //
        // C++:  void cv::viz3d::showSphere(String win_name, String obj_name, float radius, Vec3f color, RenderMode mode = RENDER_SIMPLE, int divs = 3)
        //

        // Unknown type 'Vec3f' (I), skipping the function

        //
        // C++:  void cv::viz3d::showMesh(String win_name, String obj_name, Mat verts)
        //

        /// <remarks>
        ///  @overload Shows a mesh object in the specified viz3d window. See cv::viz3d::destroyObject.
        ///  
        ///  The vertices array must be 2D, where each row has a width of 3 (xyz), 6 (xyz, rgb) or 9 (xyz, rgb, uvw)
        ///  where uvw is the normal, so that each row represents a vertex. Shading is only enabled when using normals.
        ///  Points are grouped in triplets to make triangles (points 1, 2 and 3, points 4, 5 and 6, etc).
        /// </remarks>
        /// <param name="win_name">
        /// Name of the viz3d window.
        /// </param>
        /// <param name="obj_name">
        /// Name of the object.
        /// </param>
        /// <param name="verts">
        /// Vertices input array.
        /// </param>
        /// <param name="indices">
        /// Indices input array.
        /// </param>
        public static void showMesh2(string win_name, string obj_name, Mat verts)
        {
            verts?.ThrowIfDisposed();

            ptcloud_Ptcloud_showMesh2_10(win_name, obj_name, verts._nativeObj);

        }

        //
        // C++:  void cv::viz3d::showPoints(String win_name, String obj_name, Mat points)
        //

        /// <summary>
        ///  Shows a point cloud object in the specified viz3d window. See cv::viz3d::destroyObject.
        /// </summary>
        /// <remarks>
        ///  The points array must be 2D, where each row has either a width of 6 (xyz, rgb), so that
        ///  each row represents a point.
        /// </remarks>
        /// <param name="win_name">
        /// Name of the viz3d window.
        /// </param>
        /// <param name="obj_name">
        /// Name of the object.
        /// </param>
        /// <param name="points">
        /// Vertices input array.
        /// </param>
        public static void showPoints(string win_name, string obj_name, Mat points)
        {
            points?.ThrowIfDisposed();

            ptcloud_Ptcloud_showPoints_10(win_name, obj_name, points._nativeObj);

        }

        //
        // C++:  void cv::viz3d::showGaussianSplats(String win_name, String obj_name, Mat splats)
        //

        /// <summary>
        ///  Shows a 3D Gaussian Splatting scene in the specified viz3d window. See cv::viz3d::destroyObject.
        /// </summary>
        /// <remarks>
        ///  Splats are alpha blended, sorted back to front by camera-space depth on the CPU whenever the view
        ///  changes, and drawn after all opaque objects in the same window.
        ///  
        ///  Several splat objects in one window are drawn back to front by the depth of their centers. This is
        ///  correct for scenes that are apart from each other, but scenes that interpenetrate can blend in the
        ///  wrong order where they overlap. Merge such scenes into a single object instead.
        /// </remarks>
        /// <param name="win_name">
        /// Name of the viz3d window.
        /// </param>
        /// <param name="obj_name">
        /// Name of the object.
        /// </param>
        /// <param name="splats">
        /// One row per Gaussian, 13 floats wide: position (3), upper triangle of the symmetric
        ///  3D covariance (6: xx, xy, xz, yy, yz, zz), color (3), opacity (1). As produced by
        ///  cv::loadGaussianSplats or cv::decodeGaussianSplats, see cv::GaussianSplatLayout.
        /// </param>
        public static void showGaussianSplats(string win_name, string obj_name, Mat splats)
        {
            splats?.ThrowIfDisposed();

            ptcloud_Ptcloud_showGaussianSplats_10(win_name, obj_name, splats._nativeObj);

        }

        //
        // C++:  void cv::viz3d::showRGBD(String win_name, String obj_name, Mat img, Matx33f intrinsics, float scale = 1.0f)
        //

        // Unknown type 'Matx33f' (I), skipping the function

        //
        // C++:  void cv::viz3d::showLines(String win_name, String obj_name, Mat points)
        //

        /// <summary>
        ///  Shows a lines object in the specified viz3d window. See cv::viz3d::destroyObject.
        /// </summary>
        /// <remarks>
        ///  The points array must be 2D, where each row has either a width of 6 (xyz, rgb), so that
        ///  each row represents a point. Points are grouped in pairs to make lines (points 1 and 2,
        ///  points 3 and 4, etc).
        /// </remarks>
        /// <param name="win_name">
        /// Name of the viz3d window.
        /// </param>
        /// <param name="obj_name">
        /// Name of the object.
        /// </param>
        /// <param name="points">
        /// Vertices input array.
        /// </param>
        public static void showLines(string win_name, string obj_name, Mat points)
        {
            points?.ThrowIfDisposed();

            ptcloud_Ptcloud_showLines_10(win_name, obj_name, points._nativeObj);

        }

        //
        // C++:  void cv::viz3d::setObjectPosition(String win_name, String obj_name, Vec3f position)
        //

        // Unknown type 'Vec3f' (I), skipping the function

        //
        // C++:  void cv::viz3d::setObjectRotation(String win_name, String obj_name, Vec3f rotation)
        //

        // Unknown type 'Vec3f' (I), skipping the function

        //
        // C++:  void cv::viz3d::destroyObject(String win_name, String obj_name)
        //

        /// <summary>
        ///  Destroys an object created with cv::viz3d::showMesh or cv::viz3d::showPoints.
        /// </summary>
        /// <param name="win_name">
        /// Name of the viz3d window.
        /// </param>
        /// <param name="obj_name">
        /// Name of the object.
        /// </param>
        public static void destroyObject(string win_name, string obj_name)
        {

            ptcloud_Ptcloud_destroyObject_10(win_name, obj_name);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:  void cv::loadPointCloud(String filename, Mat& vertices, Mat& normals = Mat(), Mat& rgb = Mat())
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_loadPointCloud_10(string filename, IntPtr vertices_nativeObj, IntPtr normals_nativeObj, IntPtr rgb_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_loadPointCloud_11(string filename, IntPtr vertices_nativeObj, IntPtr normals_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_loadPointCloud_12(string filename, IntPtr vertices_nativeObj);

        // C++:  void cv::savePointCloud(String filename, Mat vertices, Mat normals = Mat(), Mat rgb = Mat())
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_savePointCloud_10(string filename, IntPtr vertices_nativeObj, IntPtr normals_nativeObj, IntPtr rgb_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_savePointCloud_11(string filename, IntPtr vertices_nativeObj, IntPtr normals_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_savePointCloud_12(string filename, IntPtr vertices_nativeObj);

        // C++:  void cv::removeStatisticalOutliers(Mat inputCloud, Mat& outputCloud, int meanK = 20, double stddevMulThresh = 2.0, Mat& keptIndices = Mat())
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_removeStatisticalOutliers_10(IntPtr inputCloud_nativeObj, IntPtr outputCloud_nativeObj, int meanK, double stddevMulThresh, IntPtr keptIndices_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_removeStatisticalOutliers_11(IntPtr inputCloud_nativeObj, IntPtr outputCloud_nativeObj, int meanK, double stddevMulThresh);
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_removeStatisticalOutliers_12(IntPtr inputCloud_nativeObj, IntPtr outputCloud_nativeObj, int meanK);
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_removeStatisticalOutliers_13(IntPtr inputCloud_nativeObj, IntPtr outputCloud_nativeObj);

        // C++:  void cv::removeRadiusOutliers(Mat inputCloud, Mat& outputCloud, double radius, int minNeighbors = 16, Mat& keptIndices = Mat())
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_removeRadiusOutliers_10(IntPtr inputCloud_nativeObj, IntPtr outputCloud_nativeObj, double radius, int minNeighbors, IntPtr keptIndices_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_removeRadiusOutliers_11(IntPtr inputCloud_nativeObj, IntPtr outputCloud_nativeObj, double radius, int minNeighbors);
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_removeRadiusOutliers_12(IntPtr inputCloud_nativeObj, IntPtr outputCloud_nativeObj, double radius);

        // C++:  void cv::orientNormals(Mat inputCloud, Mat& normals, Point3f viewpoint)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_orientNormals_10(IntPtr inputCloud_nativeObj, IntPtr normals_nativeObj, double viewpoint_x, double viewpoint_y, double viewpoint_z);

        // C++:  void cv::orientNormalsConsistent(Mat inputCloud, Mat& normals, int k = 30)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_orientNormalsConsistent_10(IntPtr inputCloud_nativeObj, IntPtr normals_nativeObj, int k);
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_orientNormalsConsistent_11(IntPtr inputCloud_nativeObj, IntPtr normals_nativeObj);

        // C++:  float cv::estimateMedianSpacing(Mat inputCloud)
        [DllImport(LIBNAME)]
        private static extern float ptcloud_Ptcloud_estimateMedianSpacing_10(IntPtr inputCloud_nativeObj);

        // C++:  void cv::createMeshBPA(Mat inputCloud, Mat normals, Mat& vertices, Mat& triangles, Mat radii = Mat())
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_createMeshBPA_10(IntPtr inputCloud_nativeObj, IntPtr normals_nativeObj, IntPtr vertices_nativeObj, IntPtr triangles_nativeObj, IntPtr radii_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_createMeshBPA_11(IntPtr inputCloud_nativeObj, IntPtr normals_nativeObj, IntPtr vertices_nativeObj, IntPtr triangles_nativeObj);

        // C++:  void cv::boundingBox3D(Mat inputCloud, Mat& minBound, Mat& maxBound)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_boundingBox3D_10(IntPtr inputCloud_nativeObj, IntPtr minBound_nativeObj, IntPtr maxBound_nativeObj);

        // C++:  void cv::orientedBoundingBox3D(Mat inputCloud, Mat& center, Mat& axes, Mat& halfExtents)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_orientedBoundingBox3D_10(IntPtr inputCloud_nativeObj, IntPtr center_nativeObj, IntPtr axes_nativeObj, IntPtr halfExtents_nativeObj);

        // C++:  double cv::approxEnclosingSphere3D(Mat inputCloud, Mat& center)
        [DllImport(LIBNAME)]
        private static extern double ptcloud_Ptcloud_approxEnclosingSphere3D_10(IntPtr inputCloud_nativeObj, IntPtr center_nativeObj);

        // C++:  vector_String cv::getGaussianSplatPlyPropNames()
        [DllImport(LIBNAME)]
        private static extern IntPtr ptcloud_Ptcloud_getGaussianSplatPlyPropNames_10();

        // C++:  void cv::decodeGaussianSplats(Mat attributes, Mat& splats)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_decodeGaussianSplats_10(IntPtr attributes_nativeObj, IntPtr splats_nativeObj);

        // C++:  void cv::decodeGaussianSplatsPacked(Mat buf, Mat& splats)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_decodeGaussianSplatsPacked_10(IntPtr buf_nativeObj, IntPtr splats_nativeObj);

        // C++:  void cv::loadGaussianSplats(String filename, Mat& splats, vector_String ply_properties = std::vector<String>())
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_loadGaussianSplats_10(string filename, IntPtr splats_nativeObj, IntPtr ply_properties_mat_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_loadGaussianSplats_11(string filename, IntPtr splats_nativeObj);

        // C++:  void cv::loadMesh(String filename, Mat& vertices, vector_Mat& indices, Mat& normals = Mat(), Mat& colors = Mat(), Mat& texCoords = Mat())
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_loadMesh_10(string filename, IntPtr vertices_nativeObj, IntPtr indices_mat_nativeObj, IntPtr normals_nativeObj, IntPtr colors_nativeObj, IntPtr texCoords_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_loadMesh_11(string filename, IntPtr vertices_nativeObj, IntPtr indices_mat_nativeObj, IntPtr normals_nativeObj, IntPtr colors_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_loadMesh_12(string filename, IntPtr vertices_nativeObj, IntPtr indices_mat_nativeObj, IntPtr normals_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_loadMesh_13(string filename, IntPtr vertices_nativeObj, IntPtr indices_mat_nativeObj);

        // C++:  void cv::saveMesh(String filename, Mat vertices, vector_Mat indices, Mat normals = Mat(), Mat colors = Mat(), Mat texCoords = Mat())
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_saveMesh_10(string filename, IntPtr vertices_nativeObj, IntPtr indices_mat_nativeObj, IntPtr normals_nativeObj, IntPtr colors_nativeObj, IntPtr texCoords_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_saveMesh_11(string filename, IntPtr vertices_nativeObj, IntPtr indices_mat_nativeObj, IntPtr normals_nativeObj, IntPtr colors_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_saveMesh_12(string filename, IntPtr vertices_nativeObj, IntPtr indices_mat_nativeObj, IntPtr normals_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_saveMesh_13(string filename, IntPtr vertices_nativeObj, IntPtr indices_mat_nativeObj);

        // C++:  void cv::triangleRasterize(Mat vertices, Mat indices, Mat colors, Mat& colorBuf, Mat& depthBuf, Mat world2cam, double fovY, double zNear, double zFar, TriangleRasterizeSettings settings = TriangleRasterizeSettings())
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_triangleRasterize_10(IntPtr vertices_nativeObj, IntPtr indices_nativeObj, IntPtr colors_nativeObj, IntPtr colorBuf_nativeObj, IntPtr depthBuf_nativeObj, IntPtr world2cam_nativeObj, double fovY, double zNear, double zFar, IntPtr settings_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_triangleRasterize_11(IntPtr vertices_nativeObj, IntPtr indices_nativeObj, IntPtr colors_nativeObj, IntPtr colorBuf_nativeObj, IntPtr depthBuf_nativeObj, IntPtr world2cam_nativeObj, double fovY, double zNear, double zFar);

        // C++:  void cv::triangleRasterizeDepth(Mat vertices, Mat indices, Mat& depthBuf, Mat world2cam, double fovY, double zNear, double zFar, TriangleRasterizeSettings settings = TriangleRasterizeSettings())
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_triangleRasterizeDepth_10(IntPtr vertices_nativeObj, IntPtr indices_nativeObj, IntPtr depthBuf_nativeObj, IntPtr world2cam_nativeObj, double fovY, double zNear, double zFar, IntPtr settings_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_triangleRasterizeDepth_11(IntPtr vertices_nativeObj, IntPtr indices_nativeObj, IntPtr depthBuf_nativeObj, IntPtr world2cam_nativeObj, double fovY, double zNear, double zFar);

        // C++:  void cv::triangleRasterizeColor(Mat vertices, Mat indices, Mat colors, Mat& colorBuf, Mat world2cam, double fovY, double zNear, double zFar, TriangleRasterizeSettings settings = TriangleRasterizeSettings())
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_triangleRasterizeColor_10(IntPtr vertices_nativeObj, IntPtr indices_nativeObj, IntPtr colors_nativeObj, IntPtr colorBuf_nativeObj, IntPtr world2cam_nativeObj, double fovY, double zNear, double zFar, IntPtr settings_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_triangleRasterizeColor_11(IntPtr vertices_nativeObj, IntPtr indices_nativeObj, IntPtr colors_nativeObj, IntPtr colorBuf_nativeObj, IntPtr world2cam_nativeObj, double fovY, double zNear, double zFar);

        // C++:  void cv::registerDepth(Mat unregisteredCameraMatrix, Mat registeredCameraMatrix, Mat registeredDistCoeffs, Mat Rt, Mat unregisteredDepth, Size outputImagePlaneSize, Mat& registeredDepth, bool depthDilation = false)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_registerDepth_10(IntPtr unregisteredCameraMatrix_nativeObj, IntPtr registeredCameraMatrix_nativeObj, IntPtr registeredDistCoeffs_nativeObj, IntPtr Rt_nativeObj, IntPtr unregisteredDepth_nativeObj, double outputImagePlaneSize_width, double outputImagePlaneSize_height, IntPtr registeredDepth_nativeObj, [MarshalAs(UnmanagedType.U1)] bool depthDilation);
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_registerDepth_11(IntPtr unregisteredCameraMatrix_nativeObj, IntPtr registeredCameraMatrix_nativeObj, IntPtr registeredDistCoeffs_nativeObj, IntPtr Rt_nativeObj, IntPtr unregisteredDepth_nativeObj, double outputImagePlaneSize_width, double outputImagePlaneSize_height, IntPtr registeredDepth_nativeObj);

        // C++:  void cv::depthTo3dSparse(Mat depth, Mat in_K, Mat in_points, Mat& points3d)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_depthTo3dSparse_10(IntPtr depth_nativeObj, IntPtr in_K_nativeObj, IntPtr in_points_nativeObj, IntPtr points3d_nativeObj);

        // C++:  void cv::depthTo3d(Mat depth, Mat K, Mat& points3d, Mat mask = Mat())
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_depthTo3d_10(IntPtr depth_nativeObj, IntPtr K_nativeObj, IntPtr points3d_nativeObj, IntPtr mask_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_depthTo3d_11(IntPtr depth_nativeObj, IntPtr K_nativeObj, IntPtr points3d_nativeObj);

        // C++:  void cv::rescaleDepth(Mat _in, int type, Mat& _out, double depth_factor = 1000.0)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_rescaleDepth_10(IntPtr _in_nativeObj, int type, IntPtr _out_nativeObj, double depth_factor);
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_rescaleDepth_11(IntPtr _in_nativeObj, int type, IntPtr _out_nativeObj);

        // C++:  void cv::warpFrame(Mat depth, Mat image, Mat mask, Mat Rt, Mat cameraMatrix, Mat& warpedDepth = Mat(), Mat& warpedImage = Mat(), Mat& warpedMask = Mat())
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_warpFrame_10(IntPtr depth_nativeObj, IntPtr image_nativeObj, IntPtr mask_nativeObj, IntPtr Rt_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr warpedDepth_nativeObj, IntPtr warpedImage_nativeObj, IntPtr warpedMask_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_warpFrame_11(IntPtr depth_nativeObj, IntPtr image_nativeObj, IntPtr mask_nativeObj, IntPtr Rt_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr warpedDepth_nativeObj, IntPtr warpedImage_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_warpFrame_12(IntPtr depth_nativeObj, IntPtr image_nativeObj, IntPtr mask_nativeObj, IntPtr Rt_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr warpedDepth_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_warpFrame_13(IntPtr depth_nativeObj, IntPtr image_nativeObj, IntPtr mask_nativeObj, IntPtr Rt_nativeObj, IntPtr cameraMatrix_nativeObj);

        // C++:  void cv::findPlanes(Mat points3d, Mat normals, Mat& mask, Mat& plane_coefficients, int block_size = 40, int min_size = 40*40, double threshold = 0.01, double sensor_error_a = 0, double sensor_error_b = 0, double sensor_error_c = 0, RgbdPlaneMethod method = RGBD_PLANE_METHOD_DEFAULT)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_findPlanes_10(IntPtr points3d_nativeObj, IntPtr normals_nativeObj, IntPtr mask_nativeObj, IntPtr plane_coefficients_nativeObj, int block_size, int min_size, double threshold, double sensor_error_a, double sensor_error_b, double sensor_error_c, int method);
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_findPlanes_11(IntPtr points3d_nativeObj, IntPtr normals_nativeObj, IntPtr mask_nativeObj, IntPtr plane_coefficients_nativeObj, int block_size, int min_size, double threshold, double sensor_error_a, double sensor_error_b, double sensor_error_c);
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_findPlanes_12(IntPtr points3d_nativeObj, IntPtr normals_nativeObj, IntPtr mask_nativeObj, IntPtr plane_coefficients_nativeObj, int block_size, int min_size, double threshold, double sensor_error_a, double sensor_error_b);
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_findPlanes_13(IntPtr points3d_nativeObj, IntPtr normals_nativeObj, IntPtr mask_nativeObj, IntPtr plane_coefficients_nativeObj, int block_size, int min_size, double threshold, double sensor_error_a);
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_findPlanes_14(IntPtr points3d_nativeObj, IntPtr normals_nativeObj, IntPtr mask_nativeObj, IntPtr plane_coefficients_nativeObj, int block_size, int min_size, double threshold);
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_findPlanes_15(IntPtr points3d_nativeObj, IntPtr normals_nativeObj, IntPtr mask_nativeObj, IntPtr plane_coefficients_nativeObj, int block_size, int min_size);
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_findPlanes_16(IntPtr points3d_nativeObj, IntPtr normals_nativeObj, IntPtr mask_nativeObj, IntPtr plane_coefficients_nativeObj, int block_size);
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_findPlanes_17(IntPtr points3d_nativeObj, IntPtr normals_nativeObj, IntPtr mask_nativeObj, IntPtr plane_coefficients_nativeObj);

        // C++:  void cv::viz3d::setPerspective(String win_name, float fov, float z_near, float z_far)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_setPerspective_10(string win_name, float fov, float z_near, float z_far);

        // C++:  void cv::viz3d::setGridVisible(String win_name, bool visible)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_setGridVisible_10(string win_name, [MarshalAs(UnmanagedType.U1)] bool visible);

        // C++:  void cv::viz3d::showMesh(String win_name, String obj_name, Mat verts)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_showMesh2_10(string win_name, string obj_name, IntPtr verts_nativeObj);

        // C++:  void cv::viz3d::showPoints(String win_name, String obj_name, Mat points)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_showPoints_10(string win_name, string obj_name, IntPtr points_nativeObj);

        // C++:  void cv::viz3d::showGaussianSplats(String win_name, String obj_name, Mat splats)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_showGaussianSplats_10(string win_name, string obj_name, IntPtr splats_nativeObj);

        // C++:  void cv::viz3d::showLines(String win_name, String obj_name, Mat points)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_showLines_10(string win_name, string obj_name, IntPtr points_nativeObj);

        // C++:  void cv::viz3d::destroyObject(String win_name, String obj_name)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Ptcloud_destroyObject_10(string win_name, string obj_name);

    }
}
