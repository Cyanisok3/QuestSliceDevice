
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.PtcloudModule
{
    public partial class Octree : DisposableOpenCVObject
    {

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
        public static Octree createWithDepth(int maxDepth, double size, in (double x, double y, double z) origin, bool withColors)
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
        public static Octree createWithDepth(int maxDepth, double size, in (double x, double y, double z) origin)
        {

            return Octree.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(ptcloud_Octree_createWithDepth_11(maxDepth, size, origin.x, origin.y, origin.z)));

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
        public static Octree createWithResolution(double resolution, double size, in (double x, double y, double z) origin, bool withColors)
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
        public static Octree createWithResolution(double resolution, double size, in (double x, double y, double z) origin)
        {

            return Octree.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(ptcloud_Octree_createWithResolution_11(resolution, size, origin.x, origin.y, origin.z)));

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
        public bool insertPoint(in (double x, double y, double z) point, in (double x, double y, double z) color)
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
        public bool insertPoint(in (double x, double y, double z) point)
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
        public bool isPointInBound(in (double x, double y, double z) point)
        {
            ThrowIfDisposed();

            return ptcloud_Octree_isPointInBound_10(_nativeObj, point.x, point.y, point.z);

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
        public bool deletePoint(in (double x, double y, double z) point)
        {
            ThrowIfDisposed();

            return ptcloud_Octree_deletePoint_10(_nativeObj, point.x, point.y, point.z);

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
        public int radiusNNSearch(in (double x, double y, double z) query, float radius, Mat points, Mat squareDists)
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
        public int radiusNNSearch(in (double x, double y, double z) query, float radius, Mat points)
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
        public int radiusNNSearch(in (double x, double y, double z) query, float radius, Mat points, Mat colors, Mat squareDists)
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
        public void KNNSearch(in (double x, double y, double z) query, int K, Mat points, Mat squareDists)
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
        public void KNNSearch(in (double x, double y, double z) query, int K, Mat points)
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
        public void KNNSearch(in (double x, double y, double z) query, int K, Mat points, Mat colors, Mat squareDists)
        {
            ThrowIfDisposed();
            points?.ThrowIfDisposed();
            colors?.ThrowIfDisposed();
            squareDists?.ThrowIfDisposed();

            ptcloud_Octree_KNNSearch_12(_nativeObj, query.x, query.y, query.z, K, points._nativeObj, colors._nativeObj, squareDists._nativeObj);

        }
    }
}
