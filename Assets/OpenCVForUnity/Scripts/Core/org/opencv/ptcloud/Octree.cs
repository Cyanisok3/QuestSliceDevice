
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.PtcloudModule
{
    // C++: class Octree
    /// <summary>
    ///  Octree for 3D vision.
    /// </summary>
    /// <remarks>
    ///     In 3D vision filed, the Octree is used to process and accelerate the pointcloud data. The class Octree represents
    ///     the Octree data structure. Each Octree will have a fixed depth. The depth of Octree refers to the distance from
    ///     the root node to the leaf node.All OctreeNodes will not exceed this depth.Increasing the depth will increase
    ///     the amount of calculation exponentially. And the small number of depth refers low resolution of Octree.
    ///     Each node contains 8 children, which are used to divide the space cube into eight parts. Each octree node represents
    ///     a cube. And these eight children will have a fixed order, the order is described as follows:
    ///    
    ///     For illustration, assume,
    ///    
    ///     rootNode: origin == (0, 0, 0), size == 2
    ///    
    ///     Then,
    ///    
    ///     children[0]: origin == (0, 0, 0), size == 1
    ///    
    ///     children[1]: origin == (1, 0, 0), size == 1, along X-axis next to child 0
    ///    
    ///     children[2]: origin == (0, 1, 0), size == 1, along Y-axis next to child 0
    ///    
    ///     children[3]: origin == (1, 1, 0), size == 1, in X-Y plane
    ///    
    ///     children[4]: origin == (0, 0, 1), size == 1, along Z-axis next to child 0
    ///    
    ///     children[5]: origin == (1, 0, 1), size == 1, in X-Z plane
    ///    
    ///     children[6]: origin == (0, 1, 1), size == 1, in Y-Z plane
    ///    
    ///     children[7]: origin == (1, 1, 1), size == 1, furthest from child 0
    /// </remarks>
    public partial class Octree : DisposableOpenCVObject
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
                        ptcloud_Octree_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal Octree(IntPtr addr) : base(addr)
        {

        }

        public IntPtr getNativeObjAddr()
        {
            return _nativeObj;
        }

        // internal usage only
        public static Octree __fromPtr__(IntPtr addr)
        {
            return new Octree(addr);
        }

        //
        // C++: static Ptr_Octree cv::Octree::createWithDepth(int maxDepth, double size, Point3f origin = { }, bool withColors = false)
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <summary>
        ///  Creates an empty Octree with given maximum depth
        /// </summary>
        /// <param name="maxDepth">
        /// The max depth of the Octree
        /// </param>
        /// <param name="size">
        /// bounding box size for the Octree
        /// </param>
        /// <param name="origin">
        /// Initial center coordinate
        /// </param>
        /// <param name="withColors">
        /// Whether to keep per-point colors or not
        /// </param>
        /// <returns>
        ///  resulting Octree
        /// </returns>
        public static Octree createWithDepth(int maxDepth, double size, Point3 origin, bool withColors)
        {

            return Octree.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(ptcloud_Octree_createWithDepth_10(maxDepth, size, origin.x, origin.y, origin.z, withColors)));

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <summary>
        ///  Creates an empty Octree with given maximum depth
        /// </summary>
        /// <param name="maxDepth">
        /// The max depth of the Octree
        /// </param>
        /// <param name="size">
        /// bounding box size for the Octree
        /// </param>
        /// <param name="origin">
        /// Initial center coordinate
        /// </param>
        /// <param name="withColors">
        /// Whether to keep per-point colors or not
        /// </param>
        /// <returns>
        ///  resulting Octree
        /// </returns>
        public static Octree createWithDepth(int maxDepth, double size, Point3 origin)
        {

            return Octree.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(ptcloud_Octree_createWithDepth_11(maxDepth, size, origin.x, origin.y, origin.z)));

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <summary>
        ///  Creates an empty Octree with given maximum depth
        /// </summary>
        /// <param name="maxDepth">
        /// The max depth of the Octree
        /// </param>
        /// <param name="size">
        /// bounding box size for the Octree
        /// </param>
        /// <param name="origin">
        /// Initial center coordinate
        /// </param>
        /// <param name="withColors">
        /// Whether to keep per-point colors or not
        /// </param>
        /// <returns>
        ///  resulting Octree
        /// </returns>
        public static Octree createWithDepth(int maxDepth, double size)
        {

            return Octree.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(ptcloud_Octree_createWithDepth_12(maxDepth, size)));

        }

        //
        // C++: static Ptr_Octree cv::Octree::createWithDepth(int maxDepth, Mat pointCloud, Mat colors = Mat())
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <summary>
        ///  Create an Octree from the PointCloud data with the specific maxDepth
        /// </summary>
        /// <param name="maxDepth">
        /// Max depth of the octree
        /// </param>
        /// <param name="pointCloud">
        /// point cloud data, should be 3-channel float array
        /// </param>
        /// <param name="colors">
        /// color attribute of point cloud in the same 3-channel float format
        /// </param>
        /// <returns>
        ///  resulting Octree
        /// </returns>
        public static Octree createWithDepth(int maxDepth, Mat pointCloud, Mat colors)
        {
            pointCloud?.ThrowIfDisposed();
            colors?.ThrowIfDisposed();

            return Octree.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(ptcloud_Octree_createWithDepth_13(maxDepth, pointCloud._nativeObj, colors._nativeObj)));

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <summary>
        ///  Create an Octree from the PointCloud data with the specific maxDepth
        /// </summary>
        /// <param name="maxDepth">
        /// Max depth of the octree
        /// </param>
        /// <param name="pointCloud">
        /// point cloud data, should be 3-channel float array
        /// </param>
        /// <param name="colors">
        /// color attribute of point cloud in the same 3-channel float format
        /// </param>
        /// <returns>
        ///  resulting Octree
        /// </returns>
        public static Octree createWithDepth(int maxDepth, Mat pointCloud)
        {
            pointCloud?.ThrowIfDisposed();

            return Octree.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(ptcloud_Octree_createWithDepth_14(maxDepth, pointCloud._nativeObj)));

        }

        //
        // C++: static Ptr_Octree cv::Octree::createWithResolution(double resolution, double size, Point3f origin = { }, bool withColors = false)
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <summary>
        ///  Creates an empty Octree with given resolution
        /// </summary>
        /// <param name="resolution">
        /// The size of the octree leaf node
        /// </param>
        /// <param name="size">
        /// bounding box size for the Octree
        /// </param>
        /// <param name="origin">
        /// Initial center coordinate
        /// </param>
        /// <param name="withColors">
        /// Whether to keep per-point colors or not
        /// </param>
        /// <returns>
        ///  resulting Octree
        /// </returns>
        public static Octree createWithResolution(double resolution, double size, Point3 origin, bool withColors)
        {

            return Octree.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(ptcloud_Octree_createWithResolution_10(resolution, size, origin.x, origin.y, origin.z, withColors)));

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <summary>
        ///  Creates an empty Octree with given resolution
        /// </summary>
        /// <param name="resolution">
        /// The size of the octree leaf node
        /// </param>
        /// <param name="size">
        /// bounding box size for the Octree
        /// </param>
        /// <param name="origin">
        /// Initial center coordinate
        /// </param>
        /// <param name="withColors">
        /// Whether to keep per-point colors or not
        /// </param>
        /// <returns>
        ///  resulting Octree
        /// </returns>
        public static Octree createWithResolution(double resolution, double size, Point3 origin)
        {

            return Octree.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(ptcloud_Octree_createWithResolution_11(resolution, size, origin.x, origin.y, origin.z)));

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <summary>
        ///  Creates an empty Octree with given resolution
        /// </summary>
        /// <param name="resolution">
        /// The size of the octree leaf node
        /// </param>
        /// <param name="size">
        /// bounding box size for the Octree
        /// </param>
        /// <param name="origin">
        /// Initial center coordinate
        /// </param>
        /// <param name="withColors">
        /// Whether to keep per-point colors or not
        /// </param>
        /// <returns>
        ///  resulting Octree
        /// </returns>
        public static Octree createWithResolution(double resolution, double size)
        {

            return Octree.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(ptcloud_Octree_createWithResolution_12(resolution, size)));

        }

        //
        // C++: static Ptr_Octree cv::Octree::createWithResolution(double resolution, Mat pointCloud, Mat colors = Mat())
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <summary>
        ///  Create an Octree from the PointCloud data with the specific resolution
        /// </summary>
        /// <param name="resolution">
        /// The size of the octree leaf node
        /// </param>
        /// <param name="pointCloud">
        /// point cloud data, should be 3-channel float array
        /// </param>
        /// <param name="colors">
        /// color attribute of point cloud in the same 3-channel float format
        /// </param>
        /// <returns>
        ///  resulting octree
        /// </returns>
        public static Octree createWithResolution(double resolution, Mat pointCloud, Mat colors)
        {
            pointCloud?.ThrowIfDisposed();
            colors?.ThrowIfDisposed();

            return Octree.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(ptcloud_Octree_createWithResolution_13(resolution, pointCloud._nativeObj, colors._nativeObj)));

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <summary>
        ///  Create an Octree from the PointCloud data with the specific resolution
        /// </summary>
        /// <param name="resolution">
        /// The size of the octree leaf node
        /// </param>
        /// <param name="pointCloud">
        /// point cloud data, should be 3-channel float array
        /// </param>
        /// <param name="colors">
        /// color attribute of point cloud in the same 3-channel float format
        /// </param>
        /// <returns>
        ///  resulting octree
        /// </returns>
        public static Octree createWithResolution(double resolution, Mat pointCloud)
        {
            pointCloud?.ThrowIfDisposed();

            return Octree.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(ptcloud_Octree_createWithResolution_14(resolution, pointCloud._nativeObj)));

        }

        //
        // C++:  bool cv::Octree::insertPoint(Point3f point, Point3f color = { })
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <summary>
        ///  Insert a point data with color to a OctreeNode.
        /// </summary>
        /// <param name="point">
        /// The point data in Point3f format.
        /// </param>
        /// <param name="color">
        /// The color attribute of point in Point3f format.
        /// </param>
        /// <returns>
        ///  Returns whether the insertion is successful.
        /// </returns>
        public bool insertPoint(Point3 point, Point3 color)
        {
            ThrowIfDisposed();

            return ptcloud_Octree_insertPoint_10(_nativeObj, point.x, point.y, point.z, color.x, color.y, color.z);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <summary>
        ///  Insert a point data with color to a OctreeNode.
        /// </summary>
        /// <param name="point">
        /// The point data in Point3f format.
        /// </param>
        /// <param name="color">
        /// The color attribute of point in Point3f format.
        /// </param>
        /// <returns>
        ///  Returns whether the insertion is successful.
        /// </returns>
        public bool insertPoint(Point3 point)
        {
            ThrowIfDisposed();

            return ptcloud_Octree_insertPoint_11(_nativeObj, point.x, point.y, point.z);

        }

        //
        // C++:  bool cv::Octree::isPointInBound(Point3f point)
        //

        /// <summary>
        ///  Determine whether the point is within the space range of the specific cube.
        /// </summary>
        /// <param name="point">
        /// The point coordinates.
        /// </param>
        /// <returns>
        ///  If point is in bound, return ture. Otherwise, false.
        /// </returns>
        public bool isPointInBound(Point3 point)
        {
            ThrowIfDisposed();

            return ptcloud_Octree_isPointInBound_10(_nativeObj, point.x, point.y, point.z);

        }

        //
        // C++:  bool cv::Octree::empty()
        //

        public bool empty()
        {
            ThrowIfDisposed();

            return ptcloud_Octree_empty_10(_nativeObj);

        }

        //
        // C++:  void cv::Octree::clear()
        //

        /// <summary>
        ///  Reset all octree parameter.
        /// </summary>
        /// <remarks>
        ///          Clear all the nodes of the octree and initialize the parameters.
        /// </remarks>
        public void clear()
        {
            ThrowIfDisposed();

            ptcloud_Octree_clear_10(_nativeObj);

        }

        //
        // C++:  bool cv::Octree::deletePoint(Point3f point)
        //

        /// <summary>
        ///  Delete a given point from the Octree.
        /// </summary>
        /// <remarks>
        ///         Delete the corresponding element from the pointList in the corresponding leaf node. If the leaf node
        ///         does not contain other points after deletion, this node will be deleted. In the same way,
        ///         its parent node may also be deleted if its last child is deleted.
        /// </remarks>
        /// <param name="point">
        /// The point coordinates, comparison is epsilon-based
        /// </param>
        /// <returns>
        ///  return ture if the point is deleted successfully.
        /// </returns>
        public bool deletePoint(Point3 point)
        {
            ThrowIfDisposed();

            return ptcloud_Octree_deletePoint_10(_nativeObj, point.x, point.y, point.z);

        }

        //
        // C++:  void cv::Octree::getPointCloudByOctree(Mat& restoredPointCloud, Mat& restoredColor = Mat())
        //

        /// <summary>
        ///  restore point cloud data from Octree.
        /// </summary>
        /// <remarks>
        ///         Restore the point cloud data from existing octree. The points in same leaf node will be seen as the same point.
        ///         This point is the center of the leaf node. If the resolution is small, it will work as a downSampling function.
        /// </remarks>
        /// <param name="restoredPointCloud">
        /// The output point cloud data, can be replaced by noArray() if not needed
        /// </param>
        /// <param name="restoredColor">
        /// The color attribute of point cloud data, can be omitted if not needed
        /// </param>
        public void getPointCloudByOctree(Mat restoredPointCloud, Mat restoredColor)
        {
            ThrowIfDisposed();
            restoredPointCloud?.ThrowIfDisposed();
            restoredColor?.ThrowIfDisposed();

            ptcloud_Octree_getPointCloudByOctree_10(_nativeObj, restoredPointCloud._nativeObj, restoredColor._nativeObj);

        }

        /// <summary>
        ///  restore point cloud data from Octree.
        /// </summary>
        /// <remarks>
        ///         Restore the point cloud data from existing octree. The points in same leaf node will be seen as the same point.
        ///         This point is the center of the leaf node. If the resolution is small, it will work as a downSampling function.
        /// </remarks>
        /// <param name="restoredPointCloud">
        /// The output point cloud data, can be replaced by noArray() if not needed
        /// </param>
        /// <param name="restoredColor">
        /// The color attribute of point cloud data, can be omitted if not needed
        /// </param>
        public void getPointCloudByOctree(Mat restoredPointCloud)
        {
            ThrowIfDisposed();
            restoredPointCloud?.ThrowIfDisposed();

            ptcloud_Octree_getPointCloudByOctree_11(_nativeObj, restoredPointCloud._nativeObj);

        }

        //
        // C++:  int cv::Octree::radiusNNSearch(Point3f query, float radius, Mat& points, Mat& squareDists = Mat())
        //

        /// <summary>
        ///  Radius Nearest Neighbor Search in Octree.
        /// </summary>
        /// <remarks>
        ///         Search all points that are less than or equal to radius.
        ///         And return the number of searched points.
        /// </remarks>
        /// <param name="query">
        /// Query point.
        /// </param>
        /// <param name="radius">
        /// Retrieved radius value.
        /// </param>
        /// <param name="points">
        /// Point output. Contains searched points in 3-float format, and output vector is not in order,
        ///         can be replaced by noArray() if not needed
        /// </param>
        /// <param name="squareDists">
        /// Dist output. Contains searched squared distance in floats, and output vector is not in order,
        ///         can be omitted if not needed
        /// </param>
        /// <returns>
        ///  the number of searched points.
        /// </returns>
        public int radiusNNSearch(Point3 query, float radius, Mat points, Mat squareDists)
        {
            ThrowIfDisposed();
            points?.ThrowIfDisposed();
            squareDists?.ThrowIfDisposed();

            return ptcloud_Octree_radiusNNSearch_10(_nativeObj, query.x, query.y, query.z, radius, points._nativeObj, squareDists._nativeObj);

        }

        /// <summary>
        ///  Radius Nearest Neighbor Search in Octree.
        /// </summary>
        /// <remarks>
        ///         Search all points that are less than or equal to radius.
        ///         And return the number of searched points.
        /// </remarks>
        /// <param name="query">
        /// Query point.
        /// </param>
        /// <param name="radius">
        /// Retrieved radius value.
        /// </param>
        /// <param name="points">
        /// Point output. Contains searched points in 3-float format, and output vector is not in order,
        ///         can be replaced by noArray() if not needed
        /// </param>
        /// <param name="squareDists">
        /// Dist output. Contains searched squared distance in floats, and output vector is not in order,
        ///         can be omitted if not needed
        /// </param>
        /// <returns>
        ///  the number of searched points.
        /// </returns>
        public int radiusNNSearch(Point3 query, float radius, Mat points)
        {
            ThrowIfDisposed();
            points?.ThrowIfDisposed();

            return ptcloud_Octree_radiusNNSearch_11(_nativeObj, query.x, query.y, query.z, radius, points._nativeObj);

        }

        //
        // C++:  int cv::Octree::radiusNNSearch(Point3f query, float radius, Mat& points, Mat& colors, Mat& squareDists)
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <summary>
        ///  Radius Nearest Neighbor Search in Octree.
        /// </summary>
        /// <remarks>
        ///         Search all points that are less than or equal to radius.
        ///         And return the number of searched points.
        /// </remarks>
        /// <param name="query">
        /// Query point.
        /// </param>
        /// <param name="radius">
        /// Retrieved radius value.
        /// </param>
        /// <param name="points">
        /// Point output. Contains searched points in 3-float format, and output vector is not in order,
        ///         can be replaced by noArray() if not needed
        /// </param>
        /// <param name="colors">
        /// Color output. Contains colors corresponding to points in pointSet, can be replaced by noArray() if not needed
        /// </param>
        /// <param name="squareDists">
        /// Dist output. Contains searched squared distance in floats, and output vector is not in order,
        ///         can be replaced by noArray() if not needed
        /// </param>
        /// <returns>
        ///  the number of searched points.
        /// </returns>
        public int radiusNNSearch(Point3 query, float radius, Mat points, Mat colors, Mat squareDists)
        {
            ThrowIfDisposed();
            points?.ThrowIfDisposed();
            colors?.ThrowIfDisposed();
            squareDists?.ThrowIfDisposed();

            return ptcloud_Octree_radiusNNSearch_12(_nativeObj, query.x, query.y, query.z, radius, points._nativeObj, colors._nativeObj, squareDists._nativeObj);

        }

        //
        // C++:  void cv::Octree::KNNSearch(Point3f query, int K, Mat& points, Mat& squareDists = Mat())
        //

        /// <summary>
        ///  K Nearest Neighbor Search in Octree.
        /// </summary>
        /// <remarks>
        ///         Find the K nearest neighbors to the query point.
        /// </remarks>
        /// <param name="query">
        /// Query point.
        /// </param>
        /// <param name="K">
        /// amount of nearest neighbors to find
        /// </param>
        /// <param name="points">
        /// Point output. Contains K points in 3-float format, arranged in order of distance from near to far,
        ///         can be replaced by noArray() if not needed
        /// </param>
        /// <param name="squareDists">
        /// Dist output. Contains K squared distance in floats, arranged in order of distance from near to far,
        ///         can be omitted if not needed
        /// </param>
        public void KNNSearch(Point3 query, int K, Mat points, Mat squareDists)
        {
            ThrowIfDisposed();
            points?.ThrowIfDisposed();
            squareDists?.ThrowIfDisposed();

            ptcloud_Octree_KNNSearch_10(_nativeObj, query.x, query.y, query.z, K, points._nativeObj, squareDists._nativeObj);

        }

        /// <summary>
        ///  K Nearest Neighbor Search in Octree.
        /// </summary>
        /// <remarks>
        ///         Find the K nearest neighbors to the query point.
        /// </remarks>
        /// <param name="query">
        /// Query point.
        /// </param>
        /// <param name="K">
        /// amount of nearest neighbors to find
        /// </param>
        /// <param name="points">
        /// Point output. Contains K points in 3-float format, arranged in order of distance from near to far,
        ///         can be replaced by noArray() if not needed
        /// </param>
        /// <param name="squareDists">
        /// Dist output. Contains K squared distance in floats, arranged in order of distance from near to far,
        ///         can be omitted if not needed
        /// </param>
        public void KNNSearch(Point3 query, int K, Mat points)
        {
            ThrowIfDisposed();
            points?.ThrowIfDisposed();

            ptcloud_Octree_KNNSearch_11(_nativeObj, query.x, query.y, query.z, K, points._nativeObj);

        }

        //
        // C++:  void cv::Octree::KNNSearch(Point3f query, int K, Mat& points, Mat& colors, Mat& squareDists)
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <summary>
        ///  K Nearest Neighbor Search in Octree.
        /// </summary>
        /// <remarks>
        ///         Find the K nearest neighbors to the query point.
        /// </remarks>
        /// <param name="query">
        /// Query point.
        /// </param>
        /// <param name="K">
        /// amount of nearest neighbors to find
        /// </param>
        /// <param name="points">
        /// Point output. Contains K points in 3-float format, arranged in order of distance from near to far,
        ///         can be replaced by noArray() if not needed
        /// </param>
        /// <param name="colors">
        /// Color output. Contains colors corresponding to points in pointSet, can be replaced by noArray() if not needed
        /// </param>
        /// <param name="squareDists">
        /// Dist output. Contains K squared distance in floats, arranged in order of distance from near to far,
        ///         can be replaced by noArray() if not needed
        /// </param>
        public void KNNSearch(Point3 query, int K, Mat points, Mat colors, Mat squareDists)
        {
            ThrowIfDisposed();
            points?.ThrowIfDisposed();
            colors?.ThrowIfDisposed();
            squareDists?.ThrowIfDisposed();

            ptcloud_Octree_KNNSearch_12(_nativeObj, query.x, query.y, query.z, K, points._nativeObj, colors._nativeObj, squareDists._nativeObj);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++: static Ptr_Octree cv::Octree::createWithDepth(int maxDepth, double size, Point3f origin = { }, bool withColors = false)
        [DllImport(LIBNAME)]
        private static extern IntPtr ptcloud_Octree_createWithDepth_10(int maxDepth, double size, double origin_x, double origin_y, double origin_z, [MarshalAs(UnmanagedType.U1)] bool withColors);
        [DllImport(LIBNAME)]
        private static extern IntPtr ptcloud_Octree_createWithDepth_11(int maxDepth, double size, double origin_x, double origin_y, double origin_z);
        [DllImport(LIBNAME)]
        private static extern IntPtr ptcloud_Octree_createWithDepth_12(int maxDepth, double size);

        // C++: static Ptr_Octree cv::Octree::createWithDepth(int maxDepth, Mat pointCloud, Mat colors = Mat())
        [DllImport(LIBNAME)]
        private static extern IntPtr ptcloud_Octree_createWithDepth_13(int maxDepth, IntPtr pointCloud_nativeObj, IntPtr colors_nativeObj);
        [DllImport(LIBNAME)]
        private static extern IntPtr ptcloud_Octree_createWithDepth_14(int maxDepth, IntPtr pointCloud_nativeObj);

        // C++: static Ptr_Octree cv::Octree::createWithResolution(double resolution, double size, Point3f origin = { }, bool withColors = false)
        [DllImport(LIBNAME)]
        private static extern IntPtr ptcloud_Octree_createWithResolution_10(double resolution, double size, double origin_x, double origin_y, double origin_z, [MarshalAs(UnmanagedType.U1)] bool withColors);
        [DllImport(LIBNAME)]
        private static extern IntPtr ptcloud_Octree_createWithResolution_11(double resolution, double size, double origin_x, double origin_y, double origin_z);
        [DllImport(LIBNAME)]
        private static extern IntPtr ptcloud_Octree_createWithResolution_12(double resolution, double size);

        // C++: static Ptr_Octree cv::Octree::createWithResolution(double resolution, Mat pointCloud, Mat colors = Mat())
        [DllImport(LIBNAME)]
        private static extern IntPtr ptcloud_Octree_createWithResolution_13(double resolution, IntPtr pointCloud_nativeObj, IntPtr colors_nativeObj);
        [DllImport(LIBNAME)]
        private static extern IntPtr ptcloud_Octree_createWithResolution_14(double resolution, IntPtr pointCloud_nativeObj);

        // C++:  bool cv::Octree::insertPoint(Point3f point, Point3f color = { })
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool ptcloud_Octree_insertPoint_10(IntPtr nativeObj, double point_x, double point_y, double point_z, double color_x, double color_y, double color_z);
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool ptcloud_Octree_insertPoint_11(IntPtr nativeObj, double point_x, double point_y, double point_z);

        // C++:  bool cv::Octree::isPointInBound(Point3f point)
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool ptcloud_Octree_isPointInBound_10(IntPtr nativeObj, double point_x, double point_y, double point_z);

        // C++:  bool cv::Octree::empty()
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool ptcloud_Octree_empty_10(IntPtr nativeObj);

        // C++:  void cv::Octree::clear()
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Octree_clear_10(IntPtr nativeObj);

        // C++:  bool cv::Octree::deletePoint(Point3f point)
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool ptcloud_Octree_deletePoint_10(IntPtr nativeObj, double point_x, double point_y, double point_z);

        // C++:  void cv::Octree::getPointCloudByOctree(Mat& restoredPointCloud, Mat& restoredColor = Mat())
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Octree_getPointCloudByOctree_10(IntPtr nativeObj, IntPtr restoredPointCloud_nativeObj, IntPtr restoredColor_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Octree_getPointCloudByOctree_11(IntPtr nativeObj, IntPtr restoredPointCloud_nativeObj);

        // C++:  int cv::Octree::radiusNNSearch(Point3f query, float radius, Mat& points, Mat& squareDists = Mat())
        [DllImport(LIBNAME)]
        private static extern int ptcloud_Octree_radiusNNSearch_10(IntPtr nativeObj, double query_x, double query_y, double query_z, float radius, IntPtr points_nativeObj, IntPtr squareDists_nativeObj);
        [DllImport(LIBNAME)]
        private static extern int ptcloud_Octree_radiusNNSearch_11(IntPtr nativeObj, double query_x, double query_y, double query_z, float radius, IntPtr points_nativeObj);

        // C++:  int cv::Octree::radiusNNSearch(Point3f query, float radius, Mat& points, Mat& colors, Mat& squareDists)
        [DllImport(LIBNAME)]
        private static extern int ptcloud_Octree_radiusNNSearch_12(IntPtr nativeObj, double query_x, double query_y, double query_z, float radius, IntPtr points_nativeObj, IntPtr colors_nativeObj, IntPtr squareDists_nativeObj);

        // C++:  void cv::Octree::KNNSearch(Point3f query, int K, Mat& points, Mat& squareDists = Mat())
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Octree_KNNSearch_10(IntPtr nativeObj, double query_x, double query_y, double query_z, int K, IntPtr points_nativeObj, IntPtr squareDists_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Octree_KNNSearch_11(IntPtr nativeObj, double query_x, double query_y, double query_z, int K, IntPtr points_nativeObj);

        // C++:  void cv::Octree::KNNSearch(Point3f query, int K, Mat& points, Mat& colors, Mat& squareDists)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Octree_KNNSearch_12(IntPtr nativeObj, double query_x, double query_y, double query_z, int K, IntPtr points_nativeObj, IntPtr colors_nativeObj, IntPtr squareDists_nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void ptcloud_Octree_delete(IntPtr nativeObj);

    }
}
