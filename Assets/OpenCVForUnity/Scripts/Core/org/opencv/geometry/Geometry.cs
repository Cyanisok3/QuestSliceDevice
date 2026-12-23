
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.ImgprocModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.GeometryModule
{
    // C++: class Geometry

    public partial class Geometry
    {

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int LMEDS = 4;

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int RANSAC = 8;

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int RHO = 16;

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int USAC_DEFAULT = 32;

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int USAC_PARALLEL = 33;

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int USAC_FM_8PTS = 34;

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int USAC_FAST = 35;

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int USAC_ACCURATE = 36;

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int USAC_PROSAC = 37;

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int USAC_MAGSAC = 38;

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int FM_7POINT = 1;

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int FM_8POINT = 2;

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int FM_LMEDS = 4;

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int FM_RANSAC = 8;

        /// <summary>
        /// C++: enum DistanceTypes (cv.DistanceTypes)
        /// </summary>
        public const int DIST_USER = -1;

        /// <summary>
        /// C++: enum DistanceTypes (cv.DistanceTypes)
        /// </summary>
        public const int DIST_L1 = 1;

        /// <summary>
        /// C++: enum DistanceTypes (cv.DistanceTypes)
        /// </summary>
        public const int DIST_L2 = 2;

        /// <summary>
        /// C++: enum DistanceTypes (cv.DistanceTypes)
        /// </summary>
        public const int DIST_C = 3;

        /// <summary>
        /// C++: enum DistanceTypes (cv.DistanceTypes)
        /// </summary>
        public const int DIST_L12 = 4;

        /// <summary>
        /// C++: enum DistanceTypes (cv.DistanceTypes)
        /// </summary>
        public const int DIST_FAIR = 5;

        /// <summary>
        /// C++: enum DistanceTypes (cv.DistanceTypes)
        /// </summary>
        public const int DIST_WELSCH = 6;

        /// <summary>
        /// C++: enum DistanceTypes (cv.DistanceTypes)
        /// </summary>
        public const int DIST_HUBER = 7;

        /// <summary>
        /// C++: enum LocalOptimMethod (cv.LocalOptimMethod)
        /// </summary>
        public const int LOCAL_OPTIM_NULL = 0;

        /// <summary>
        /// C++: enum LocalOptimMethod (cv.LocalOptimMethod)
        /// </summary>
        public const int LOCAL_OPTIM_INNER_LO = 1;

        /// <summary>
        /// C++: enum LocalOptimMethod (cv.LocalOptimMethod)
        /// </summary>
        public const int LOCAL_OPTIM_INNER_AND_ITER_LO = 2;

        /// <summary>
        /// C++: enum LocalOptimMethod (cv.LocalOptimMethod)
        /// </summary>
        public const int LOCAL_OPTIM_GC = 3;

        /// <summary>
        /// C++: enum LocalOptimMethod (cv.LocalOptimMethod)
        /// </summary>
        public const int LOCAL_OPTIM_SIGMA = 4;

        /// <summary>
        /// C++: enum MSTAlgorithm (cv.MSTAlgorithm)
        /// </summary>
        public const int MST_PRIM = 0;

        /// <summary>
        /// C++: enum MSTAlgorithm (cv.MSTAlgorithm)
        /// </summary>
        public const int MST_KRUSKAL = 1;

        /// <summary>
        /// C++: enum MatrixType (cv.MatrixType)
        /// </summary>
        public const int MatrixType_AUTO = 0;

        /// <summary>
        /// C++: enum MatrixType (cv.MatrixType)
        /// </summary>
        public const int MatrixType_DENSE = 1;

        /// <summary>
        /// C++: enum MatrixType (cv.MatrixType)
        /// </summary>
        public const int MatrixType_SPARSE = 2;

        /// <summary>
        /// C++: enum NeighborSearchMethod (cv.NeighborSearchMethod)
        /// </summary>
        public const int NEIGH_FLANN_KNN = 0;

        /// <summary>
        /// C++: enum NeighborSearchMethod (cv.NeighborSearchMethod)
        /// </summary>
        public const int NEIGH_GRID = 1;

        /// <summary>
        /// C++: enum NeighborSearchMethod (cv.NeighborSearchMethod)
        /// </summary>
        public const int NEIGH_FLANN_RADIUS = 2;

        /// <summary>
        /// C++: enum PolishingMethod (cv.PolishingMethod)
        /// </summary>
        public const int NONE_POLISHER = 0;

        /// <summary>
        /// C++: enum PolishingMethod (cv.PolishingMethod)
        /// </summary>
        public const int LSQ_POLISHER = 1;

        /// <summary>
        /// C++: enum PolishingMethod (cv.PolishingMethod)
        /// </summary>
        public const int MAGSAC = 2;

        /// <summary>
        /// C++: enum PolishingMethod (cv.PolishingMethod)
        /// </summary>
        public const int COV_POLISHER = 3;

        /// <summary>
        /// C++: enum RectanglesIntersectTypes (cv.RectanglesIntersectTypes)
        /// </summary>
        public const int INTERSECT_NONE = 0;

        /// <summary>
        /// C++: enum RectanglesIntersectTypes (cv.RectanglesIntersectTypes)
        /// </summary>
        public const int INTERSECT_PARTIAL = 1;

        /// <summary>
        /// C++: enum RectanglesIntersectTypes (cv.RectanglesIntersectTypes)
        /// </summary>
        public const int INTERSECT_FULL = 2;

        /// <summary>
        /// C++: enum SacMethod (cv.SacMethod)
        /// </summary>
        public const int SAC_METHOD_RANSAC = 0;

        /// <summary>
        /// C++: enum SacModelType (cv.SacModelType)
        /// </summary>
        public const int SAC_MODEL_PLANE = 0;

        /// <summary>
        /// C++: enum SacModelType (cv.SacModelType)
        /// </summary>
        public const int SAC_MODEL_SPHERE = 1;

        /// <summary>
        /// C++: enum SamplingMethod (cv.SamplingMethod)
        /// </summary>
        public const int SAMPLING_UNIFORM = 0;

        /// <summary>
        /// C++: enum SamplingMethod (cv.SamplingMethod)
        /// </summary>
        public const int SAMPLING_PROGRESSIVE_NAPSAC = 1;

        /// <summary>
        /// C++: enum SamplingMethod (cv.SamplingMethod)
        /// </summary>
        public const int SAMPLING_NAPSAC = 2;

        /// <summary>
        /// C++: enum SamplingMethod (cv.SamplingMethod)
        /// </summary>
        public const int SAMPLING_PROSAC = 3;

        /// <summary>
        /// C++: enum ScoreMethod (cv.ScoreMethod)
        /// </summary>
        public const int SCORE_METHOD_RANSAC = 0;

        /// <summary>
        /// C++: enum ScoreMethod (cv.ScoreMethod)
        /// </summary>
        public const int SCORE_METHOD_MSAC = 1;

        /// <summary>
        /// C++: enum ScoreMethod (cv.ScoreMethod)
        /// </summary>
        public const int SCORE_METHOD_MAGSAC = 2;

        /// <summary>
        /// C++: enum ScoreMethod (cv.ScoreMethod)
        /// </summary>
        public const int SCORE_METHOD_LMEDS = 3;

        /// <summary>
        /// C++: enum SolvePnPMethod (cv.SolvePnPMethod)
        /// </summary>
        public const int SOLVEPNP_ITERATIVE = 0;

        /// <summary>
        /// C++: enum SolvePnPMethod (cv.SolvePnPMethod)
        /// </summary>
        public const int SOLVEPNP_EPNP = 1;

        /// <summary>
        /// C++: enum SolvePnPMethod (cv.SolvePnPMethod)
        /// </summary>
        public const int SOLVEPNP_P3P = 2;

        /// <summary>
        /// C++: enum SolvePnPMethod (cv.SolvePnPMethod)
        /// </summary>
        public const int SOLVEPNP_AP3P = 3;

        /// <summary>
        /// C++: enum SolvePnPMethod (cv.SolvePnPMethod)
        /// </summary>
        public const int SOLVEPNP_IPPE = 4;

        /// <summary>
        /// C++: enum SolvePnPMethod (cv.SolvePnPMethod)
        /// </summary>
        public const int SOLVEPNP_IPPE_SQUARE = 5;

        /// <summary>
        /// C++: enum SolvePnPMethod (cv.SolvePnPMethod)
        /// </summary>
        public const int SOLVEPNP_SQPNP = 6;

        /// <summary>
        /// C++: enum SolvePnPMethod (cv.SolvePnPMethod)
        /// </summary>
        public const int SOLVEPNP_MAX_COUNT = 6 + 1;

        /// <summary>
        /// C++: enum VariableType (cv.VariableType)
        /// </summary>
        public const int VariableType_LINEAR = 0;

        /// <summary>
        /// C++: enum VariableType (cv.VariableType)
        /// </summary>
        public const int VariableType_SO3 = 1;

        /// <summary>
        /// C++: enum VariableType (cv.VariableType)
        /// </summary>
        public const int VariableType_SE3 = 2;

        //
        // C++:  void cv::approxPolyDP(vector_Point2f curve, vector_Point2f& approxCurve, double epsilon, bool closed)
        //

        /// <summary>
        ///  Approximates a polygonal curve(s) with the specified precision.
        /// </summary>
        /// <remarks>
        ///   T he function cv::approxPolyDP approximates a curve or a p*olygon with another curve/polygon with less
        ///   vertices so that the distance between them is less or equal to the specified precision. It uses the
        ///   Douglas-Peucker algorithm &lt;https://en.wikipedia.org/wiki/Ramer-Douglas-Peucker_algorithm&gt;
        /// </remarks>
        /// <param name="curve">
        /// Input vector of a 2D point stored in std::vector or Mat
        /// </param>
        /// <param name="approxCurve">
        /// Result of the approximation. The type should match the type of the input curve.
        /// </param>
        /// <param name="epsilon">
        /// Parameter specifying the approximation accuracy. This is the maximum distance
        ///   between the original curve and its approximation.
        /// </param>
        /// <param name="closed">
        /// If true, the approximated curve is closed (its first and last vertices are
        ///   connected). Otherwise, it is not closed.
        /// </param>
        public static void approxPolyDP(MatOfPoint2f curve, MatOfPoint2f approxCurve, double epsilon, bool closed)
        {
            curve?.ThrowIfDisposed();
            approxCurve?.ThrowIfDisposed();
            Mat curve_mat = curve;
            Mat approxCurve_mat = approxCurve;
            geometry_Geometry_approxPolyDP_10(curve_mat._nativeObj, approxCurve_mat._nativeObj, epsilon, closed);

        }

        //
        // C++:  void cv::approxPolyN(Mat curve, Mat& approxCurve, int nsides, float epsilon_percentage = -1.0, bool ensure_convex = true)
        //

        /// <summary>
        ///  Approximates a polygon with a convex hull with a specified accuracy and number of sides.
        /// </summary>
        /// <remarks>
        ///   T he cv::approxPolyN function approximates a polygon with *a convex hull
        ///   so that the difference between the contour area of the original contour and the new polygon is minimal.
        ///   It uses a greedy algorithm for contracting two vertices into one in such a way that the additional area is minimal.
        ///   Straight lines formed by each edge of the convex contour are drawn and the areas of the resulting triangles are considered.
        ///   Each vertex will lie either on the original contour or outside it.
        /// 
        ///   The algorithm based on the paper @cite LowIlie2003 .
        /// </remarks>
        /// <param name="curve">
        /// Input vector of a 2D points stored in std::vector or Mat, points must be float or integer.
        /// </param>
        /// <param name="approxCurve">
        /// Result of the approximation. The type is vector of a 2D point (Point2f or Point) in std::vector or Mat.
        /// </param>
        /// <param name="nsides">
        /// The parameter defines the number of sides of the result polygon.
        /// </param>
        /// <param name="epsilon_percentage">
        /// defines the percentage of the maximum of additional area.
        ///   If it equals -1, it is not used. Otherwise algorithm stops if additional area is greater than contourArea(_curve) * percentage.
        ///   If additional area exceeds the limit, algorithm returns as many vertices as there were at the moment the limit was exceeded.
        /// </param>
        /// <param name="ensure_convex">
        /// If it is true, algorithm creates a convex hull of input contour. Otherwise input vector should be convex.
        /// </param>
        public static void approxPolyN(Mat curve, Mat approxCurve, int nsides, float epsilon_percentage, bool ensure_convex)
        {
            curve?.ThrowIfDisposed();
            approxCurve?.ThrowIfDisposed();

            geometry_Geometry_approxPolyN_10(curve._nativeObj, approxCurve._nativeObj, nsides, epsilon_percentage, ensure_convex);

        }

        /// <summary>
        ///  Approximates a polygon with a convex hull with a specified accuracy and number of sides.
        /// </summary>
        /// <remarks>
        ///   T he cv::approxPolyN function approximates a polygon with *a convex hull
        ///   so that the difference between the contour area of the original contour and the new polygon is minimal.
        ///   It uses a greedy algorithm for contracting two vertices into one in such a way that the additional area is minimal.
        ///   Straight lines formed by each edge of the convex contour are drawn and the areas of the resulting triangles are considered.
        ///   Each vertex will lie either on the original contour or outside it.
        /// 
        ///   The algorithm based on the paper @cite LowIlie2003 .
        /// </remarks>
        /// <param name="curve">
        /// Input vector of a 2D points stored in std::vector or Mat, points must be float or integer.
        /// </param>
        /// <param name="approxCurve">
        /// Result of the approximation. The type is vector of a 2D point (Point2f or Point) in std::vector or Mat.
        /// </param>
        /// <param name="nsides">
        /// The parameter defines the number of sides of the result polygon.
        /// </param>
        /// <param name="epsilon_percentage">
        /// defines the percentage of the maximum of additional area.
        ///   If it equals -1, it is not used. Otherwise algorithm stops if additional area is greater than contourArea(_curve) * percentage.
        ///   If additional area exceeds the limit, algorithm returns as many vertices as there were at the moment the limit was exceeded.
        /// </param>
        /// <param name="ensure_convex">
        /// If it is true, algorithm creates a convex hull of input contour. Otherwise input vector should be convex.
        /// </param>
        public static void approxPolyN(Mat curve, Mat approxCurve, int nsides, float epsilon_percentage)
        {
            curve?.ThrowIfDisposed();
            approxCurve?.ThrowIfDisposed();

            geometry_Geometry_approxPolyN_11(curve._nativeObj, approxCurve._nativeObj, nsides, epsilon_percentage);

        }

        /// <summary>
        ///  Approximates a polygon with a convex hull with a specified accuracy and number of sides.
        /// </summary>
        /// <remarks>
        ///   T he cv::approxPolyN function approximates a polygon with *a convex hull
        ///   so that the difference between the contour area of the original contour and the new polygon is minimal.
        ///   It uses a greedy algorithm for contracting two vertices into one in such a way that the additional area is minimal.
        ///   Straight lines formed by each edge of the convex contour are drawn and the areas of the resulting triangles are considered.
        ///   Each vertex will lie either on the original contour or outside it.
        /// 
        ///   The algorithm based on the paper @cite LowIlie2003 .
        /// </remarks>
        /// <param name="curve">
        /// Input vector of a 2D points stored in std::vector or Mat, points must be float or integer.
        /// </param>
        /// <param name="approxCurve">
        /// Result of the approximation. The type is vector of a 2D point (Point2f or Point) in std::vector or Mat.
        /// </param>
        /// <param name="nsides">
        /// The parameter defines the number of sides of the result polygon.
        /// </param>
        /// <param name="epsilon_percentage">
        /// defines the percentage of the maximum of additional area.
        ///   If it equals -1, it is not used. Otherwise algorithm stops if additional area is greater than contourArea(_curve) * percentage.
        ///   If additional area exceeds the limit, algorithm returns as many vertices as there were at the moment the limit was exceeded.
        /// </param>
        /// <param name="ensure_convex">
        /// If it is true, algorithm creates a convex hull of input contour. Otherwise input vector should be convex.
        /// </param>
        public static void approxPolyN(Mat curve, Mat approxCurve, int nsides)
        {
            curve?.ThrowIfDisposed();
            approxCurve?.ThrowIfDisposed();

            geometry_Geometry_approxPolyN_12(curve._nativeObj, approxCurve._nativeObj, nsides);

        }

        //
        // C++:  RotatedRect cv::minAreaRect(vector_Point2f points)
        //

        /// <summary>
        ///  Finds a rotated rectangle of the minimum area enclosing the input 2D point set.
        /// </summary>
        /// <remarks>
        ///     The function calculates and returns the minimum-area bounding rectangle (possibly rotated) for a
        ///     specified point set. The angle of rotation represents the angle between the line connecting the starting
        ///     and ending points (based on the clockwise order with greatest index for the corner with greatest \f$y\f$)
        ///     and the horizontal axis. This angle always falls between \f$[-90, 0)\f$ because, if the object
        ///     rotates more than a rect angle, the next edge is used to measure the angle. The starting and ending points change
        ///     as the object rotates.Developer should keep in mind that the returned RotatedRect can contain negative
        ///     indices when data is close to the containing Mat element boundary.
        /// </remarks>
        /// <param name="points">
        /// Input vector of 2D points, stored in std::vector&lt;&gt; or Mat
        /// </param>
        public static RotatedRect minAreaRect(MatOfPoint2f points)
        {
            points?.ThrowIfDisposed();
            Mat points_mat = points;
            double[] tmpArray = new double[5];
            geometry_Geometry_minAreaRect_10(points_mat._nativeObj, tmpArray);
            RotatedRect retVal = new RotatedRect(tmpArray);

            return retVal;
        }

        //
        // C++:  void cv::boxPoints(RotatedRect box, Mat& points)
        //

        /// <summary>
        ///  Finds the four vertices of a rotated rect. Useful to draw the rotated rectangle.
        /// </summary>
        /// <remarks>
        ///     The function finds the four vertices of a rotated rectangle. The four vertices are returned
        ///     in clockwise order starting from the point with greatest \f$y\f$. If two points have the
        ///     same \f$y\f$ coordinate the rightmost is the starting point. This function is useful to draw the
        ///     rectangle. In C++, instead of using this function, you can directly use RotatedRect::points method. Please
        ///     visit the @ref tutorial_bounding_rotated_ellipses "tutorial on Creating Bounding rotated boxes and ellipses
        ///     for contours" for more information.
        /// </remarks>
        /// <param name="box">
        /// The input rotated rectangle. It may be the output of @ref minAreaRect.
        /// </param>
        /// <param name="points">
        /// The output array of four vertices of rectangles.
        /// </param>
        public static void boxPoints(RotatedRect box, Mat points)
        {
            points?.ThrowIfDisposed();

            geometry_Geometry_boxPoints_10(box.center.x, box.center.y, box.size.width, box.size.height, box.angle, points._nativeObj);

        }

        //
        // C++:  void cv::minEnclosingCircle(vector_Point2f points, Point2f& center, float& radius)
        //

        /// <summary>
        ///  Finds a circle of the minimum area enclosing a 2D point set.
        /// </summary>
        /// <remarks>
        ///     The function finds the minimal enclosing circle of a 2D point set using an iterative algorithm.
        /// </remarks>
        /// <param name="points">
        /// Input vector of 2D points, stored in std::vector&lt;&gt; or Mat
        /// </param>
        /// <param name="center">
        /// Output center of the circle.
        /// </param>
        /// <param name="radius">
        /// Output radius of the circle.
        /// </param>
        public static void minEnclosingCircle(MatOfPoint2f points, Point center, float[] radius)
        {
            points?.ThrowIfDisposed();
            Mat points_mat = points;
            double[] center_out = new double[2];
            double[] radius_out = new double[1];
            geometry_Geometry_minEnclosingCircle_10(points_mat._nativeObj, center_out, radius_out);
            if (center != null) { center.x = center_out[0]; center.y = center_out[1]; }
            if (radius != null)
            {
                radius[0] = (float)radius_out[0];
            }
        }

        //
        // C++:  double cv::minEnclosingTriangle(Mat points, Mat& triangle)
        //

        /// <summary>
        ///  Finds a triangle of minimum area enclosing a 2D point set and returns its area.
        /// </summary>
        /// <remarks>
        ///     The function finds a triangle of minimum area enclosing the given set of 2D points and returns its
        ///     area. The output for a given 2D point set is shown in the image below. 2D points are depicted in
        ///    red* and the enclosing triangle in *yellow*.
        ///    
        ///     ![Sample output of the minimum enclosing triangle function](pics/minenclosingtriangle.png)
        ///    
        ///     The implementation of the algorithm is based on O'Rourke's @cite ORourke86 and Klee and Laskowski's
        ///     @cite KleeLaskowski85 papers. O'Rourke provides a \f$\theta(n)\f$ algorithm for finding the minimal
        ///     enclosing triangle of a 2D convex polygon with n vertices. Since the #minEnclosingTriangle function
        ///     takes a 2D point set as input an additional preprocessing step of computing the convex hull of the
        ///     2D point set is required. The complexity of the #convexHull function is \f$O(n log(n))\f$ which is higher
        ///     than \f$\theta(n)\f$. Thus the overall complexity of the function is \f$O(n log(n))\f$.
        /// </remarks>
        /// <param name="points">
        /// Input vector of 2D points with depth CV_32S or CV_32F, stored in std::vector&lt;&gt; or Mat
        /// </param>
        /// <param name="triangle">
        /// Output vector of three 2D points defining the vertices of the triangle. The depth
        ///     of the OutputArray must be CV_32F.
        /// </param>
        public static double minEnclosingTriangle(Mat points, Mat triangle)
        {
            points?.ThrowIfDisposed();
            triangle?.ThrowIfDisposed();

            return geometry_Geometry_minEnclosingTriangle_10(points._nativeObj, triangle._nativeObj);

        }

        //
        // C++:  double cv::minEnclosingConvexPolygon(Mat points, Mat& polygon, int k)
        //

        /// <summary>
        ///  Finds a convex polygon of minimum area enclosing a 2D point set and returns its area.
        /// </summary>
        /// <remarks>
        ///     This function takes a given set of 2D points and finds the enclosing polygon with k vertices and minimal
        ///     area. It takes the set of points and the parameter k as input and returns the area of the minimal
        ///     enclosing polygon.
        ///    
        ///     The Implementation is based on a paper by Aggarwal, Chang and Yap @cite Aggarwal1985. They
        ///     provide a \f$\theta(n²log(n)log(k))\f$ algorithm for finding the minimal convex polygon with k
        ///     vertices enclosing a 2D convex polygon with n vertices (k &lt; n). Since the #minEnclosingConvexPolygon
        ///     function takes a 2D point set as input, an additional preprocessing step of computing the convex hull
        ///     of the 2D point set is required. The complexity of the #convexHull function is \f$O(n log(n))\f$ which
        ///     is lower than \f$\theta(n²log(n)log(k))\f$. Thus the overall complexity of the function is
        ///     \f$O(n²log(n)log(k))\f$.
        /// </remarks>
        /// <param name="points">
        /// Input vector of 2D points, stored in std::vector&lt;&gt; or Mat
        /// </param>
        /// <param name="polygon">
        /// Output vector of 2D points defining the vertices of the enclosing polygon
        /// </param>
        /// <param name="k">
        /// Number of vertices of the output polygon
        /// </param>
        public static double minEnclosingConvexPolygon(Mat points, Mat polygon, int k)
        {
            points?.ThrowIfDisposed();
            polygon?.ThrowIfDisposed();

            return geometry_Geometry_minEnclosingConvexPolygon_10(points._nativeObj, polygon._nativeObj, k);

        }

        //
        // C++:  Moments cv::moments(Mat array, bool binaryImage = false)
        //

        /// <summary>
        ///  Calculates all of the moments up to the third order of a polygon or rasterized shape.
        /// </summary>
        /// <remarks>
        ///     The function computes moments, up to the 3rd order, of a vector shape or a rasterized shape. The
        ///     results are returned in the structure cv::Moments.
        /// </remarks>
        /// <param name="array">
        /// Single channel raster image (CV_8U, CV_16U, CV_16S, CV_32F, CV_64F) or an array (
        ///     \f$1 \times N\f$ or \f$N \times 1\f$ ) of 2D points (Point or Point2f).
        /// </param>
        /// <param name="binaryImage">
        /// If it is true, all non-zero image pixels are treated as 1's. The parameter is
        ///     used for images only.
        /// </param>
        /// <returns>
        ///  moments.
        /// </returns>
        /// <remarks>
        ///     @note Only applicable to contour moments calculations from Python bindings: Note that the numpy
        ///     type for the input array should be either np.int32 or np.float32.
        ///    
        ///     @note For contour-based moments, the zeroth-order moment \c m00 represents
        ///     the contour area.
        ///    
        ///     If the input contour is degenerate (for example, a single point or all points
        ///     are collinear), the area is zero and therefore \c m00 == 0.
        ///    
        ///     In this case, the centroid coordinates (\c m10/m00, \c m01/m00) are undefined
        ///     and must be handled explicitly by the caller.
        ///    
        ///     A common workaround is to compute the center using cv::boundingRect() or by
        ///     averaging the input points.
        ///    
        ///     @sa  contourArea, arcLength
        /// </remarks>
        public static Moments moments(Mat array, bool binaryImage)
        {
            array?.ThrowIfDisposed();

            double[] tmpArray = new double[10];
            geometry_Geometry_moments_10(array._nativeObj, binaryImage, tmpArray);
            Moments retVal = new Moments(tmpArray);

            return retVal;
        }

        /// <summary>
        ///  Calculates all of the moments up to the third order of a polygon or rasterized shape.
        /// </summary>
        /// <remarks>
        ///     The function computes moments, up to the 3rd order, of a vector shape or a rasterized shape. The
        ///     results are returned in the structure cv::Moments.
        /// </remarks>
        /// <param name="array">
        /// Single channel raster image (CV_8U, CV_16U, CV_16S, CV_32F, CV_64F) or an array (
        ///     \f$1 \times N\f$ or \f$N \times 1\f$ ) of 2D points (Point or Point2f).
        /// </param>
        /// <param name="binaryImage">
        /// If it is true, all non-zero image pixels are treated as 1's. The parameter is
        ///     used for images only.
        /// </param>
        /// <returns>
        ///  moments.
        /// </returns>
        /// <remarks>
        ///     @note Only applicable to contour moments calculations from Python bindings: Note that the numpy
        ///     type for the input array should be either np.int32 or np.float32.
        ///    
        ///     @note For contour-based moments, the zeroth-order moment \c m00 represents
        ///     the contour area.
        ///    
        ///     If the input contour is degenerate (for example, a single point or all points
        ///     are collinear), the area is zero and therefore \c m00 == 0.
        ///    
        ///     In this case, the centroid coordinates (\c m10/m00, \c m01/m00) are undefined
        ///     and must be handled explicitly by the caller.
        ///    
        ///     A common workaround is to compute the center using cv::boundingRect() or by
        ///     averaging the input points.
        ///    
        ///     @sa  contourArea, arcLength
        /// </remarks>
        public static Moments moments(Mat array)
        {
            array?.ThrowIfDisposed();

            double[] tmpArray = new double[10];
            geometry_Geometry_moments_11(array._nativeObj, tmpArray);
            Moments retVal = new Moments(tmpArray);

            return retVal;
        }

        //
        // C++:  void cv::HuMoments(Moments m, Mat& hu)
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static void HuMoments(Moments m, Mat hu)
        {
            hu?.ThrowIfDisposed();

            geometry_Geometry_HuMoments_10(m.m00, m.m10, m.m01, m.m20, m.m11, m.m02, m.m30, m.m21, m.m12, m.m03, hu._nativeObj);

        }

        //
        // C++:  double cv::matchShapes(Mat contour1, Mat contour2, int method, double parameter)
        //

        /// <summary>
        ///  Compares two shapes.
        /// </summary>
        /// <remarks>
        ///     The function compares two shapes. All three implemented methods use the Hu invariants (see #HuMoments)
        /// </remarks>
        /// <param name="contour1">
        /// First contour or grayscale image.
        /// </param>
        /// <param name="contour2">
        /// Second contour or grayscale image.
        /// </param>
        /// <param name="method">
        /// Comparison method, see #ShapeMatchModes
        /// </param>
        /// <param name="parameter">
        /// Method-specific parameter (not supported now).
        /// </param>
        public static double matchShapes(Mat contour1, Mat contour2, int method, double parameter)
        {
            contour1?.ThrowIfDisposed();
            contour2?.ThrowIfDisposed();

            return geometry_Geometry_matchShapes_10(contour1._nativeObj, contour2._nativeObj, method, parameter);

        }

        //
        // C++:  void cv::convexHull(vector_Point points, vector_int& hull, bool clockwise = false,  _hidden_  returnPoints = true)
        //

        /// <summary>
        ///  Finds the convex hull of a point set.
        /// </summary>
        /// <remarks>
        ///     The function cv::convexHull finds the convex hull of a 2D point set using the Sklansky's algorithm @cite Sklansky82
        ///     that has *O(N logN)* complexity in the current implementation.
        /// </remarks>
        /// <param name="points">
        /// Input 2D point set, stored in std::vector or Mat.
        /// </param>
        /// <param name="hull">
        /// Output convex hull. It is either an integer vector of indices or vector of points. In
        ///     the first case, the hull elements are 0-based indices of the convex hull points in the original
        ///     array (since the set of convex hull points is a subset of the original point set). In the second
        ///     case, hull elements are the convex hull points themselves.
        /// </param>
        /// <param name="clockwise">
        /// Orientation flag. If it is true, the output convex hull is oriented clockwise.
        ///     Otherwise, it is oriented counter-clockwise. The assumed coordinate system has its X axis pointing
        ///     to the right, and its Y axis pointing upwards.
        /// </param>
        /// <param name="returnPoints">
        /// Operation flag. In case of a matrix, when the flag is true, the function
        ///     returns convex hull points. Otherwise, it returns indices of the convex hull points. When the
        ///     output array is std::vector, the flag is ignored, and the output depends on the type of the
        ///     vector: std::vector&lt;int&gt; implies returnPoints=false, std::vector&lt;Point&gt; implies
        ///     returnPoints=true.
        /// </param>
        /// <remarks>
        ///     @note `points` and `hull` should be different arrays, inplace processing isn't supported.
        ///    
        ///     Check @ref tutorial_hull "the corresponding tutorial" for more details.
        ///    
        ///     useful links:
        ///    
        ///     https://www.learnopencv.com/convex-hull-using-opencv-in-python-and-c/
        /// </remarks>
        public static void convexHull(MatOfPoint points, MatOfInt hull, bool clockwise)
        {
            points?.ThrowIfDisposed();
            hull?.ThrowIfDisposed();
            Mat points_mat = points;
            Mat hull_mat = hull;
            geometry_Geometry_convexHull_10(points_mat._nativeObj, hull_mat._nativeObj, clockwise);

        }

        /// <summary>
        ///  Finds the convex hull of a point set.
        /// </summary>
        /// <remarks>
        ///     The function cv::convexHull finds the convex hull of a 2D point set using the Sklansky's algorithm @cite Sklansky82
        ///     that has *O(N logN)* complexity in the current implementation.
        /// </remarks>
        /// <param name="points">
        /// Input 2D point set, stored in std::vector or Mat.
        /// </param>
        /// <param name="hull">
        /// Output convex hull. It is either an integer vector of indices or vector of points. In
        ///     the first case, the hull elements are 0-based indices of the convex hull points in the original
        ///     array (since the set of convex hull points is a subset of the original point set). In the second
        ///     case, hull elements are the convex hull points themselves.
        /// </param>
        /// <param name="clockwise">
        /// Orientation flag. If it is true, the output convex hull is oriented clockwise.
        ///     Otherwise, it is oriented counter-clockwise. The assumed coordinate system has its X axis pointing
        ///     to the right, and its Y axis pointing upwards.
        /// </param>
        /// <param name="returnPoints">
        /// Operation flag. In case of a matrix, when the flag is true, the function
        ///     returns convex hull points. Otherwise, it returns indices of the convex hull points. When the
        ///     output array is std::vector, the flag is ignored, and the output depends on the type of the
        ///     vector: std::vector&lt;int&gt; implies returnPoints=false, std::vector&lt;Point&gt; implies
        ///     returnPoints=true.
        /// </param>
        /// <remarks>
        ///     @note `points` and `hull` should be different arrays, inplace processing isn't supported.
        ///    
        ///     Check @ref tutorial_hull "the corresponding tutorial" for more details.
        ///    
        ///     useful links:
        ///    
        ///     https://www.learnopencv.com/convex-hull-using-opencv-in-python-and-c/
        /// </remarks>
        public static void convexHull(MatOfPoint points, MatOfInt hull)
        {
            points?.ThrowIfDisposed();
            hull?.ThrowIfDisposed();
            Mat points_mat = points;
            Mat hull_mat = hull;
            geometry_Geometry_convexHull_12(points_mat._nativeObj, hull_mat._nativeObj);

        }

        //
        // C++:  void cv::convexityDefects(vector_Point contour, vector_int convexhull, vector_Vec4i& convexityDefects)
        //

        /// <summary>
        ///  Finds the convexity defects of a contour.
        /// </summary>
        /// <remarks>
        ///     The figure below displays convexity defects of a hand contour:
        ///    
        ///     ![image](pics/defects.png)
        /// </remarks>
        /// <param name="contour">
        /// Input contour.
        /// </param>
        /// <param name="convexhull">
        /// Convex hull obtained using convexHull that should contain indices of the contour
        ///     points that make the hull.
        /// </param>
        /// <param name="convexityDefects">
        /// The output vector of convexity defects. In C++ and the new Python/Java
        ///     interface each convexity defect is represented as 4-element integer vector (a.k.a. #Vec4i):
        ///     (start_index, end_index, farthest_pt_index, fixpt_depth), where indices are 0-based indices
        ///     in the original contour of the convexity defect beginning, end and the farthest point, and
        ///     fixpt_depth is fixed-point approximation (with 8 fractional bits) of the distance between the
        ///     farthest contour point and the hull. That is, to get the floating-point value of the depth will be
        ///     fixpt_depth/256.0.
        /// </param>
        public static void convexityDefects(MatOfPoint contour, MatOfInt convexhull, MatOfInt4 convexityDefects)
        {
            contour?.ThrowIfDisposed();
            convexhull?.ThrowIfDisposed();
            convexityDefects?.ThrowIfDisposed();
            Mat contour_mat = contour;
            Mat convexhull_mat = convexhull;
            Mat convexityDefects_mat = convexityDefects;
            geometry_Geometry_convexityDefects_10(contour_mat._nativeObj, convexhull_mat._nativeObj, convexityDefects_mat._nativeObj);

        }

        //
        // C++:  bool cv::isContourConvex(vector_Point contour)
        //

        /// <summary>
        ///  Tests a contour convexity.
        /// </summary>
        /// <remarks>
        ///     The function tests whether the input contour is convex or not. The contour must be simple, that is,
        ///     without self-intersections. Otherwise, the function output is undefined.
        /// </remarks>
        /// <param name="contour">
        /// Input vector of 2D points, stored in std::vector&lt;&gt; or Mat
        /// </param>
        public static bool isContourConvex(MatOfPoint contour)
        {
            contour?.ThrowIfDisposed();
            Mat contour_mat = contour;
            return geometry_Geometry_isContourConvex_10(contour_mat._nativeObj);

        }

        //
        // C++:  float cv::intersectConvexConvex(Mat p1, Mat p2, Mat& p12, bool handleNested = true)
        //

        /// <summary>
        ///  Finds intersection of two convex polygons
        /// </summary>
        /// <param name="p1">
        /// First polygon
        /// </param>
        /// <param name="p2">
        /// Second polygon
        /// </param>
        /// <param name="p12">
        /// Output polygon describing the intersecting area
        /// </param>
        /// <param name="handleNested">
        /// When true, an intersection is found if one of the polygons is fully enclosed in the other.
        ///     When false, no intersection is found. If the polygons share a side or the vertex of one polygon lies on an edge
        ///     of the other, they are not considered nested and an intersection will be found regardless of the value of handleNested.
        /// </param>
        /// <returns>
        ///  Area of intersecting polygon. May be negative, if algorithm has not converged, e.g. non-convex input.
        /// </returns>
        /// <remarks>
        ///     @note intersectConvexConvex doesn't confirm that both polygons are convex and will return invalid results if they aren't.
        /// </remarks>
        public static float intersectConvexConvex(Mat p1, Mat p2, Mat p12, bool handleNested)
        {
            p1?.ThrowIfDisposed();
            p2?.ThrowIfDisposed();
            p12?.ThrowIfDisposed();

            return geometry_Geometry_intersectConvexConvex_10(p1._nativeObj, p2._nativeObj, p12._nativeObj, handleNested);

        }

        /// <summary>
        ///  Finds intersection of two convex polygons
        /// </summary>
        /// <param name="p1">
        /// First polygon
        /// </param>
        /// <param name="p2">
        /// Second polygon
        /// </param>
        /// <param name="p12">
        /// Output polygon describing the intersecting area
        /// </param>
        /// <param name="handleNested">
        /// When true, an intersection is found if one of the polygons is fully enclosed in the other.
        ///     When false, no intersection is found. If the polygons share a side or the vertex of one polygon lies on an edge
        ///     of the other, they are not considered nested and an intersection will be found regardless of the value of handleNested.
        /// </param>
        /// <returns>
        ///  Area of intersecting polygon. May be negative, if algorithm has not converged, e.g. non-convex input.
        /// </returns>
        /// <remarks>
        ///     @note intersectConvexConvex doesn't confirm that both polygons are convex and will return invalid results if they aren't.
        /// </remarks>
        public static float intersectConvexConvex(Mat p1, Mat p2, Mat p12)
        {
            p1?.ThrowIfDisposed();
            p2?.ThrowIfDisposed();
            p12?.ThrowIfDisposed();

            return geometry_Geometry_intersectConvexConvex_11(p1._nativeObj, p2._nativeObj, p12._nativeObj);

        }

        //
        // C++:  RotatedRect cv::fitEllipse(vector_Point2f points)
        //

        /// <summary>
        ///  Fits an ellipse around a set of 2D points.
        /// </summary>
        /// <remarks>
        ///     The function calculates the ellipse that fits (in a least-squares sense) a set of 2D points best of
        ///     all. It returns the rotated rectangle in which the ellipse is inscribed. The first algorithm described by @cite Fitzgibbon95
        ///     is used. Developer should keep in mind that it is possible that the returned
        ///     ellipse/rotatedRect data contains negative indices, due to the data points being close to the
        ///     border of the containing Mat element.
        /// </remarks>
        /// <param name="points">
        /// Input 2D point set, stored in std::vector&lt;&gt; or Mat
        /// </param>
        /// <remarks>
        ///     @note Input point types are @ref Point2i or @ref Point2f and at least 5 points are required.
        ///     @note @ref getClosestEllipsePoints function can be used to compute the ellipse fitting error.
        /// </remarks>
        public static RotatedRect fitEllipse(MatOfPoint2f points)
        {
            points?.ThrowIfDisposed();
            Mat points_mat = points;
            double[] tmpArray = new double[5];
            geometry_Geometry_fitEllipse_10(points_mat._nativeObj, tmpArray);
            RotatedRect retVal = new RotatedRect(tmpArray);

            return retVal;
        }

        //
        // C++:  RotatedRect cv::fitEllipseAMS(Mat points)
        //

        /// <summary>
        ///  Fits an ellipse around a set of 2D points.
        /// </summary>
        /// <remarks>
        ///     The function calculates the ellipse that fits a set of 2D points.
        ///     It returns the rotated rectangle in which the ellipse is inscribed.
        ///     The Approximate Mean Square (AMS) proposed by @cite Taubin1991 is used.
        ///    
        ///     For an ellipse, this basis set is \f$ \chi= \left(x^2, x y, y^2, x, y, 1\right) \f$,
        ///     which is a set of six free coefficients \f$ A^T=\left\{A_{\text{xx}},A_{\text{xy}},A_{\text{yy}},A_x,A_y,A_0\right\} \f$.
        ///     However, to specify an ellipse, all that is needed is five numbers; the major and minor axes lengths \f$ (a,b) \f$,
        ///     the position \f$ (x_0,y_0) \f$, and the orientation \f$ \theta \f$. This is because the basis set includes lines,
        ///     quadratics, parabolic and hyperbolic functions as well as elliptical functions as possible fits.
        ///     If the fit is found to be a parabolic or hyperbolic function then the standard #fitEllipse method is used.
        ///     The AMS method restricts the fit to parabolic, hyperbolic and elliptical curves
        ///     by imposing the condition that \f$ A^T ( D_x^T D_x  +   D_y^T D_y) A = 1 \f$ where
        ///     the matrices \f$ Dx \f$ and \f$ Dy \f$ are the partial derivatives of the design matrix \f$ D \f$ with
        ///     respect to x and y. The matrices are formed row by row applying the following to
        ///     each of the points in the set:
        ///     \f{align*}{
        ///     D(i,:)&amp;=\left\{x_i^2, x_i y_i, y_i^2, x_i, y_i, 1\right\} &amp;
        ///     D_x(i,:)&amp;=\left\{2 x_i,y_i,0,1,0,0\right\} &amp;
        ///     D_y(i,:)&amp;=\left\{0,x_i,2 y_i,0,1,0\right\}
        ///     \f}
        ///     The AMS method minimizes the cost function
        ///     \f{equation*}{
        ///     \epsilon ^2=\frac{ A^T D^T D A }{ A^T (D_x^T D_x +  D_y^T D_y) A^T }
        ///     \f}
        ///    
        ///     The minimum cost is found by solving the generalized eigenvalue problem.
        ///    
        ///     \f{equation*}{
        ///     D^T D A = \lambda  \left( D_x^T D_x +  D_y^T D_y\right) A
        ///     \f}
        /// </remarks>
        /// <param name="points">
        /// Input 2D point set, stored in std::vector&lt;&gt; or Mat
        /// </param>
        /// <remarks>
        ///     @note Input point types are @ref Point2i or @ref Point2f and at least 5 points are required.
        ///     @note @ref getClosestEllipsePoints function can be used to compute the ellipse fitting error.
        /// </remarks>
        public static RotatedRect fitEllipseAMS(Mat points)
        {
            points?.ThrowIfDisposed();

            double[] tmpArray = new double[5];
            geometry_Geometry_fitEllipseAMS_10(points._nativeObj, tmpArray);
            RotatedRect retVal = new RotatedRect(tmpArray);

            return retVal;
        }

        //
        // C++:  RotatedRect cv::fitEllipseDirect(Mat points)
        //

        /// <summary>
        ///  Fits an ellipse around a set of 2D points.
        /// </summary>
        /// <remarks>
        ///     The function calculates the ellipse that fits a set of 2D points.
        ///     It returns the rotated rectangle in which the ellipse is inscribed.
        ///     The Direct least square (Direct) method by @cite oy1998NumericallySD is used.
        ///    
        ///     For an ellipse, this basis set is \f$ \chi= \left(x^2, x y, y^2, x, y, 1\right) \f$,
        ///     which is a set of six free coefficients \f$ A^T=\left\{A_{\text{xx}},A_{\text{xy}},A_{\text{yy}},A_x,A_y,A_0\right\} \f$.
        ///     However, to specify an ellipse, all that is needed is five numbers; the major and minor axes lengths \f$ (a,b) \f$,
        ///     the position \f$ (x_0,y_0) \f$, and the orientation \f$ \theta \f$. This is because the basis set includes lines,
        ///     quadratics, parabolic and hyperbolic functions as well as elliptical functions as possible fits.
        ///     The Direct method confines the fit to ellipses by ensuring that \f$ 4 A_{xx} A_{yy}- A_{xy}^2 > 0 \f$.
        ///     The condition imposed is that \f$ 4 A_{xx} A_{yy}- A_{xy}^2=1 \f$ which satisfies the inequality
        ///     and as the coefficients can be arbitrarily scaled is not overly restrictive.
        ///    
        ///     \f{equation*}{
        ///     \epsilon ^2= A^T D^T D A \quad \text{with} \quad A^T C A =1 \quad \text{and} \quad C=\left(\begin{matrix}
        ///     0 &amp; 0  &amp; 2  &amp; 0  &amp; 0  &amp;  0  \\
        ///     0 &amp; -1  &amp; 0  &amp; 0  &amp; 0  &amp;  0 \\
        ///     2 &amp; 0  &amp; 0  &amp; 0  &amp; 0  &amp;  0 \\
        ///     0 &amp; 0  &amp; 0  &amp; 0  &amp; 0  &amp;  0 \\
        ///     0 &amp; 0  &amp; 0  &amp; 0  &amp; 0  &amp;  0 \\
        ///     0 &amp; 0  &amp; 0  &amp; 0  &amp; 0  &amp;  0
        ///     \end{matrix} \right)
        ///     \f}
        ///    
        ///     The minimum cost is found by solving the generalized eigenvalue problem.
        ///    
        ///     \f{equation*}{
        ///     D^T D A = \lambda  \left( C\right) A
        ///     \f}
        ///    
        ///     The system produces only one positive eigenvalue \f$ \lambda\f$ which is chosen as the solution
        ///     with its eigenvector \f$\mathbf{u}\f$. These are used to find the coefficients
        ///    
        ///     \f{equation*}{
        ///     A = \sqrt{\frac{1}{\mathbf{u}^T C \mathbf{u}}}  \mathbf{u}
        ///     \f}
        ///     The scaling factor guarantees that  \f$A^T C A =1\f$.
        /// </remarks>
        /// <param name="points">
        /// Input 2D point set, stored in std::vector&lt;&gt; or Mat
        /// </param>
        /// <remarks>
        ///     @note Input point types are @ref Point2i or @ref Point2f and at least 5 points are required.
        ///     @note @ref getClosestEllipsePoints function can be used to compute the ellipse fitting error.
        /// </remarks>
        public static RotatedRect fitEllipseDirect(Mat points)
        {
            points?.ThrowIfDisposed();

            double[] tmpArray = new double[5];
            geometry_Geometry_fitEllipseDirect_10(points._nativeObj, tmpArray);
            RotatedRect retVal = new RotatedRect(tmpArray);

            return retVal;
        }

        //
        // C++:  void cv::getClosestEllipsePoints(RotatedRect ellipse_params, Mat points, Mat& closest_pts)
        //

        /// <summary>
        ///  Compute for each 2d point the nearest 2d point located on a given ellipse.
        /// </summary>
        /// <remarks>
        ///     The function computes the nearest 2d location on a given ellipse for a vector of 2d points and is based on @cite Chatfield2017 code.
        ///     This function can be used to compute for instance the ellipse fitting error.
        /// </remarks>
        /// <param name="ellipse_params">
        /// Ellipse parameters
        /// </param>
        /// <param name="points">
        /// Input 2d points
        /// </param>
        /// <param name="closest_pts">
        /// For each 2d point, their corresponding closest 2d point located on a given ellipse
        /// </param>
        /// <remarks>
        ///     @note Input point types are @ref Point2i or @ref Point2f
        ///     @see fitEllipse, fitEllipseAMS, fitEllipseDirect
        /// </remarks>
        public static void getClosestEllipsePoints(RotatedRect ellipse_params, Mat points, Mat closest_pts)
        {
            points?.ThrowIfDisposed();
            closest_pts?.ThrowIfDisposed();

            geometry_Geometry_getClosestEllipsePoints_10(ellipse_params.center.x, ellipse_params.center.y, ellipse_params.size.width, ellipse_params.size.height, ellipse_params.angle, points._nativeObj, closest_pts._nativeObj);

        }

        //
        // C++:  void cv::fitLine(Mat points, Mat& line, int distType, double param, double reps, double aeps)
        //

        /// <summary>
        ///  Fits a line to a 2D or 3D point set.
        /// </summary>
        /// <remarks>
        ///     The function fitLine fits a line to a 2D or 3D point set by minimizing \f$\sum_i \rho(r_i)\f$ where
        ///     \f$r_i\f$ is a distance between the \f$i^{th}\f$ point, the line and \f$\rho(r)\f$ is a distance function, one
        ///     of the following:
        ///     -  DIST_L2
        ///     \f[\rho (r) = r^2/2  \quad \text{(the simplest and the fastest least-squares method)}\f]
        ///     - DIST_L1
        ///     \f[\rho (r) = r\f]
        ///     - DIST_L12
        ///     \f[\rho (r) = 2  \cdot ( \sqrt{1 + \frac{r^2}{2}} - 1)\f]
        ///     - DIST_FAIR
        ///     \f[\rho \left (r \right ) = C^2  \cdot \left (  \frac{r}{C} -  \log{\left(1 + \frac{r}{C}\right)} \right )  \quad \text{where} \quad C=1.3998\f]
        ///     - DIST_WELSCH
        ///     \f[\rho \left (r \right ) =  \frac{C^2}{2} \cdot \left ( 1 -  \exp{\left(-\left(\frac{r}{C}\right)^2\right)} \right )  \quad \text{where} \quad C=2.9846\f]
        ///     - DIST_HUBER
        ///     \f[\rho (r) =  \fork{r^2/2}{if \(r < C\)}{C \cdot (r-C/2)}{otherwise} \quad \text{where} \quad C=1.345\f]
        ///    
        ///     The algorithm is based on the M-estimator ( &lt;https://en.wikipedia.org/wiki/M-estimator&gt; ) technique
        ///     that iteratively fits the line using the weighted least-squares algorithm. After each iteration the
        ///     weights \f$w_i\f$ are adjusted to be inversely proportional to \f$\rho(r_i)\f$ .
        /// </remarks>
        /// <param name="points">
        /// Input vector of 2D or 3D points, stored in std::vector&lt;&gt; or Mat.
        /// </param>
        /// <param name="line">
        /// Output line parameters. In case of 2D fitting, it should be a vector of 4 elements
        ///     (like Vec4f) - (vx, vy, x0, y0), where (vx, vy) is a normalized vector collinear to the line and
        ///     (x0, y0) is a point on the line. In case of 3D fitting, it should be a vector of 6 elements (like
        ///     Vec6f) - (vx, vy, vz, x0, y0, z0), where (vx, vy, vz) is a normalized vector collinear to the line
        ///     and (x0, y0, z0) is a point on the line.
        /// </param>
        /// <param name="distType">
        /// Distance used by the M-estimator, see #DistanceTypes
        /// </param>
        /// <param name="param">
        /// Numerical parameter ( C ) for some types of distances. If it is 0, an optimal value
        ///     is chosen.
        /// </param>
        /// <param name="reps">
        /// Sufficient accuracy for the radius (distance between the coordinate origin and the line).
        /// </param>
        /// <param name="aeps">
        /// Sufficient accuracy for the angle. 0.01 would be a good default value for reps and aeps.
        /// </param>
        public static void fitLine(Mat points, Mat line, int distType, double param, double reps, double aeps)
        {
            points?.ThrowIfDisposed();
            line?.ThrowIfDisposed();

            geometry_Geometry_fitLine_10(points._nativeObj, line._nativeObj, distType, param, reps, aeps);

        }

        //
        // C++:  double cv::pointPolygonTest(vector_Point2f contour, Point2f pt, bool measureDist)
        //

        /// <summary>
        ///  Performs a point-in-contour test.
        /// </summary>
        /// <remarks>
        ///     The function determines whether the point is inside a contour, outside, or lies on an edge (or
        ///     coincides with a vertex). It returns positive (inside), negative (outside), or zero (on an edge)
        ///     value, correspondingly. When measureDist=false , the return value is +1, -1, and 0, respectively.
        ///     Otherwise, the return value is a signed distance between the point and the nearest contour edge.
        ///    
        ///     See below a sample output of the function where each image pixel is tested against the contour:
        ///    
        ///     ![sample output](pics/pointpolygon.png)
        /// </remarks>
        /// <param name="contour">
        /// Input contour.
        /// </param>
        /// <param name="pt">
        /// Point tested against the contour.
        /// </param>
        /// <param name="measureDist">
        /// If true, the function estimates the signed distance from the point to the
        ///     nearest contour edge. Otherwise, the function only checks if the point is inside a contour or not.
        /// </param>
        public static double pointPolygonTest(MatOfPoint2f contour, Point pt, bool measureDist)
        {
            contour?.ThrowIfDisposed();
            Mat contour_mat = contour;
            return geometry_Geometry_pointPolygonTest_10(contour_mat._nativeObj, pt.x, pt.y, measureDist);

        }

        //
        // C++:  int cv::rotatedRectangleIntersection(RotatedRect rect1, RotatedRect rect2, Mat& intersectingRegion)
        //

        /// <summary>
        ///  Finds out if there is any intersection between two rotated rectangles.
        /// </summary>
        /// <remarks>
        ///     If there is then the vertices of the intersecting region are returned as well.
        ///    
        ///     Below are some examples of intersection configurations. The hatched pattern indicates the
        ///     intersecting region and the red vertices are returned by the function.
        ///    
        ///     ![intersection examples](pics/intersection.png)
        /// </remarks>
        /// <param name="rect1">
        /// First rectangle
        /// </param>
        /// <param name="rect2">
        /// Second rectangle
        /// </param>
        /// <param name="intersectingRegion">
        /// The output array of the vertices of the intersecting region. It returns
        ///     at most 8 vertices. Stored as std::vector&lt;cv::Point2f&gt; or cv::Mat as Mx1 of type CV_32FC2.
        /// </param>
        /// <returns>
        ///  One of #RectanglesIntersectTypes
        /// </returns>
        public static int rotatedRectangleIntersection(RotatedRect rect1, RotatedRect rect2, Mat intersectingRegion)
        {
            intersectingRegion?.ThrowIfDisposed();

            return geometry_Geometry_rotatedRectangleIntersection_10(rect1.center.x, rect1.center.y, rect1.size.width, rect1.size.height, rect1.angle, rect2.center.x, rect2.center.y, rect2.size.width, rect2.size.height, rect2.angle, intersectingRegion._nativeObj);

        }

        //
        // C++:  double cv::arcLength(vector_Point2f curve, bool closed)
        //

        /// <summary>
        ///  Calculates a contour perimeter or a curve length.
        /// </summary>
        /// <remarks>
        ///     The function computes a curve length or a closed contour perimeter.
        /// </remarks>
        /// <param name="curve">
        /// Input vector of 2D points, stored in std::vector or Mat.
        /// </param>
        /// <param name="closed">
        /// Flag indicating whether the curve is closed or not.
        /// </param>
        public static double arcLength(MatOfPoint2f curve, bool closed)
        {
            curve?.ThrowIfDisposed();
            Mat curve_mat = curve;
            return geometry_Geometry_arcLength_10(curve_mat._nativeObj, closed);

        }

        //
        // C++:  double cv::contourArea(Mat contour, bool oriented = false)
        //

        /// <summary>
        ///  Calculates a contour area.
        /// </summary>
        /// <remarks>
        ///     The function computes a contour area. Similarly to moments , the area is computed using the Green
        ///     formula. Thus, the returned area and the number of non-zero pixels, if you draw the contour using
        ///     #drawContours or #fillPoly , can be different. Also, the function will most certainly give a wrong
        ///     results for contours with self-intersections.
        ///    
        ///     Example:
        /// </remarks>
        /// <code language="c++">
        ///        vector<Point> contour;
        ///        contour.push_back(Point2f(0, 0));
        ///        contour.push_back(Point2f(10, 0));
        ///        contour.push_back(Point2f(10, 10));
        ///        contour.push_back(Point2f(5, 4));
        ///    
        ///        double area0 = contourArea(contour);
        ///        vector<Point> approx;
        ///        approxPolyDP(contour, approx, 5, true);
        ///        double area1 = contourArea(approx);
        ///    
        ///        cout << "area0 =" << area0 << endl <<
        ///                "area1 =" << area1 << endl <<
        ///                "approx poly vertices" << approx.size() << endl;
        /// </code>
        /// <param name="contour">
        /// Input vector of 2D points (contour vertices), stored in std::vector or Mat.
        /// </param>
        /// <param name="oriented">
        /// Oriented area flag. If it is true, the function returns a signed area value,
        ///     depending on the contour orientation (clockwise or counter-clockwise). Using this feature you can
        ///     determine orientation of a contour by taking the sign of an area. By default, the parameter is
        ///     false, which means that the absolute value is returned.
        /// </param>
        public static double contourArea(Mat contour, bool oriented)
        {
            contour?.ThrowIfDisposed();

            return geometry_Geometry_contourArea_10(contour._nativeObj, oriented);

        }

        /// <summary>
        ///  Calculates a contour area.
        /// </summary>
        /// <remarks>
        ///     The function computes a contour area. Similarly to moments , the area is computed using the Green
        ///     formula. Thus, the returned area and the number of non-zero pixels, if you draw the contour using
        ///     #drawContours or #fillPoly , can be different. Also, the function will most certainly give a wrong
        ///     results for contours with self-intersections.
        ///    
        ///     Example:
        /// </remarks>
        /// <code language="c++">
        ///        vector<Point> contour;
        ///        contour.push_back(Point2f(0, 0));
        ///        contour.push_back(Point2f(10, 0));
        ///        contour.push_back(Point2f(10, 10));
        ///        contour.push_back(Point2f(5, 4));
        ///    
        ///        double area0 = contourArea(contour);
        ///        vector<Point> approx;
        ///        approxPolyDP(contour, approx, 5, true);
        ///        double area1 = contourArea(approx);
        ///    
        ///        cout << "area0 =" << area0 << endl <<
        ///                "area1 =" << area1 << endl <<
        ///                "approx poly vertices" << approx.size() << endl;
        /// </code>
        /// <param name="contour">
        /// Input vector of 2D points (contour vertices), stored in std::vector or Mat.
        /// </param>
        /// <param name="oriented">
        /// Oriented area flag. If it is true, the function returns a signed area value,
        ///     depending on the contour orientation (clockwise or counter-clockwise). Using this feature you can
        ///     determine orientation of a contour by taking the sign of an area. By default, the parameter is
        ///     false, which means that the absolute value is returned.
        /// </param>
        public static double contourArea(Mat contour)
        {
            contour?.ThrowIfDisposed();

            return geometry_Geometry_contourArea_11(contour._nativeObj);

        }

        //
        // C++:  Rect cv::boundingRect(Mat array)
        //

        /// <summary>
        ///  Calculates the up-right bounding rectangle of a point set or non-zero pixels of gray-scale image.
        /// </summary>
        /// <remarks>
        ///     The function calculates and returns the minimal up-right bounding rectangle for the specified point set or
        ///     non-zero pixels of gray-scale image.
        /// </remarks>
        /// <param name="array">
        /// Input gray-scale image or 2D point set, stored in std::vector or Mat.
        /// </param>
        /// <remarks>
        ///     @note Point coordinates that the resulting Rect cannot represent - outside of the int range,
        ///     or infinite - are saturated to INT_MIN / INT_MAX, and its width and height are clamped to INT_MAX.
        /// </remarks>
        public static Rect boundingRect(Mat array)
        {
            array?.ThrowIfDisposed();

            double[] tmpArray = new double[4];
            geometry_Geometry_boundingRect_10(array._nativeObj, tmpArray);
            Rect retVal = new Rect(tmpArray);

            return retVal;
        }

        //
        // C++:  Mat cv::getRotationMatrix2D(Point2f center, double angle, double scale)
        //

        /// <summary>
        ///  Calculates an affine matrix of 2D rotation.
        /// </summary>
        /// <remarks>
        ///  The function calculates the following matrix:
        /// 
        ///  \f[\begin{bmatrix} \alpha &  \beta & (1- \alpha )  \cdot \texttt{center.x} -  \beta \cdot \texttt{center.y} \\ - \beta &  \alpha &  \beta \cdot \texttt{center.x} + (1- \alpha )  \cdot \texttt{center.y} \end{bmatrix}\f]
        /// 
        ///  where
        /// 
        ///  \f[\begin{array}{l} \alpha =  \texttt{scale} \cdot \cos \texttt{angle} , \\ \beta =  \texttt{scale} \cdot \sin \texttt{angle} \end{array}\f]
        /// 
        ///  The transformation maps the rotation center to itself. If this is not the target, adjust the shift.
        /// </remarks>
        /// <param name="center">
        /// Center of the rotation in the source image.
        /// </param>
        /// <param name="angle">
        /// Rotation angle in degrees. Positive values mean counter-clockwise rotation (the
        ///  coordinate origin is assumed to be the top-left corner).
        /// </param>
        /// <param name="scale">
        /// Isotropic scale factor.
        /// </param>
        /// <remarks>
        ///  @sa  getAffineTransform, warpAffine, transform
        /// </remarks>
        public static Mat getRotationMatrix2D(Point center, double angle, double scale)
        {

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_getRotationMatrix2D_10(center.x, center.y, angle, scale)));

        }

        //
        // C++:  void cv::invertAffineTransform(Mat M, Mat& iM)
        //

        /// <summary>
        ///  Inverts an affine transformation.
        /// </summary>
        /// <remarks>
        ///     The function computes an inverse affine transformation represented by \f$2 \times 3\f$ matrix M:
        ///    
        ///     \f[\begin{bmatrix} a_{11} & a_{12} & b_1  \\ a_{21} & a_{22} & b_2 \end{bmatrix}\f]
        ///    
        ///     The result is also a \f$2 \times 3\f$ matrix of the same type as M.
        /// </remarks>
        /// <param name="M">
        /// Original affine transformation.
        /// </param>
        /// <param name="iM">
        /// Output reverse affine transformation.
        /// </param>
        public static void invertAffineTransform(Mat M, Mat iM)
        {
            M?.ThrowIfDisposed();
            iM?.ThrowIfDisposed();

            geometry_Geometry_invertAffineTransform_10(M._nativeObj, iM._nativeObj);

        }

        //
        // C++:  Mat cv::getPerspectiveTransform(Mat src, Mat dst, int solveMethod = DECOMP_LU)
        //

        /// <summary>
        ///  Calculates a perspective transform from four pairs of the corresponding points.
        /// </summary>
        /// <remarks>
        ///     The function calculates the \f$3 \times 3\f$ matrix of a perspective transform so that:
        ///    
        ///     \f[\begin{bmatrix} t_i x'_i \\ t_i y'_i \\ t_i \end{bmatrix} = \texttt{map_matrix} \cdot \begin{bmatrix} x_i \\ y_i \\ 1 \end{bmatrix}\f]
        ///    
        ///     where
        ///    
        ///     \f[dst(i)=(x'_i,y'_i), src(i)=(x_i, y_i), i=0,1,2,3\f]
        /// </remarks>
        /// <param name="src">
        /// Coordinates of quadrangle vertices in the source image.
        /// </param>
        /// <param name="dst">
        /// Coordinates of the corresponding quadrangle vertices in the destination image.
        /// </param>
        /// <param name="solveMethod">
        /// method passed to cv::solve (#DecompTypes)
        /// </param>
        /// <remarks>
        ///     @sa  findHomography, warpPerspective, perspectiveTransform
        /// </remarks>
        public static Mat getPerspectiveTransform(Mat src, Mat dst, int solveMethod)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_getPerspectiveTransform_10(src._nativeObj, dst._nativeObj, solveMethod)));

        }

        /// <summary>
        ///  Calculates a perspective transform from four pairs of the corresponding points.
        /// </summary>
        /// <remarks>
        ///     The function calculates the \f$3 \times 3\f$ matrix of a perspective transform so that:
        ///    
        ///     \f[\begin{bmatrix} t_i x'_i \\ t_i y'_i \\ t_i \end{bmatrix} = \texttt{map_matrix} \cdot \begin{bmatrix} x_i \\ y_i \\ 1 \end{bmatrix}\f]
        ///    
        ///     where
        ///    
        ///     \f[dst(i)=(x'_i,y'_i), src(i)=(x_i, y_i), i=0,1,2,3\f]
        /// </remarks>
        /// <param name="src">
        /// Coordinates of quadrangle vertices in the source image.
        /// </param>
        /// <param name="dst">
        /// Coordinates of the corresponding quadrangle vertices in the destination image.
        /// </param>
        /// <param name="solveMethod">
        /// method passed to cv::solve (#DecompTypes)
        /// </param>
        /// <remarks>
        ///     @sa  findHomography, warpPerspective, perspectiveTransform
        /// </remarks>
        public static Mat getPerspectiveTransform(Mat src, Mat dst)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_getPerspectiveTransform_11(src._nativeObj, dst._nativeObj)));

        }

        //
        // C++:  Mat cv::getAffineTransform(vector_Point2f src, vector_Point2f dst)
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static Mat getAffineTransform(MatOfPoint2f src, MatOfPoint2f dst)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            Mat src_mat = src;
            Mat dst_mat = dst;
            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_getAffineTransform_10(src_mat._nativeObj, dst_mat._nativeObj)));

        }

        //
        // C++:  void cv::Rodrigues(Mat src, Mat& dst, Mat& jacobian = Mat())
        //

        /// <summary>
        ///  Converts a rotation matrix to a rotation vector or vice versa.
        /// </summary>
        /// <param name="src">
        /// Input rotation vector (3x1 or 1x3) or rotation matrix (3x3).
        /// </param>
        /// <param name="dst">
        /// Output rotation matrix (3x3) or rotation vector (3x1 or 1x3), respectively.
        /// </param>
        /// <param name="jacobian">
        /// Optional output Jacobian matrix, 3x9 or 9x3, which is a matrix of partial
        ///  derivatives of the output array components with respect to the input array components.
        /// </param>
        /// <remarks>
        ///  \f[\begin{array}{l} \theta \leftarrow norm(r) \\ r  \leftarrow r/ \theta \\ R =  \cos(\theta) I + (1- \cos{\theta} ) r r^T +  \sin(\theta) \vecthreethree{0}{-r_z}{r_y}{r_z}{0}{-r_x}{-r_y}{r_x}{0} \end{array}\f]
        /// 
        ///  Inverse transformation can be also done easily, since
        /// 
        ///  \f[\sin ( \theta ) \vecthreethree{0}{-r_z}{r_y}{r_z}{0}{-r_x}{-r_y}{r_x}{0} = \frac{R - R^T}{2}\f]
        /// 
        ///  A rotation vector is a convenient and most compact representation of a rotation matrix (since any
        ///  rotation matrix has just 3 degrees of freedom). The representation is used in the global 3D geometry
        ///  optimization procedures like @ref calibrateCamera, @ref stereoCalibrate, or @ref solvePnP .
        /// 
        ///  @note More information about the computation of the derivative of a 3D rotation matrix with respect to its exponential coordinate
        ///  can be found in:
        ///      - A Compact Formula for the Derivative of a 3-D Rotation in Exponential Coordinates, Guillermo Gallego, Anthony J. Yezzi @cite Gallego2014ACF
        /// 
        ///  @note Useful information on SE(3) and Lie Groups can be found in:
        ///      - A tutorial on SE(3) transformation parameterizations and on-manifold optimization, Jose-Luis Blanco @cite blanco2010tutorial
        ///      - Lie Groups for 2D and 3D Transformation, Ethan Eade @cite Eade17
        ///      - A micro Lie theory for state estimation in robotics, Joan Solà, Jérémie Deray, Dinesh Atchuthan @cite Sol2018AML
        /// </remarks>
        public static void Rodrigues(Mat src, Mat dst, Mat jacobian)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            jacobian?.ThrowIfDisposed();

            geometry_Geometry_Rodrigues_10(src._nativeObj, dst._nativeObj, jacobian._nativeObj);

        }

        /// <summary>
        ///  Converts a rotation matrix to a rotation vector or vice versa.
        /// </summary>
        /// <param name="src">
        /// Input rotation vector (3x1 or 1x3) or rotation matrix (3x3).
        /// </param>
        /// <param name="dst">
        /// Output rotation matrix (3x3) or rotation vector (3x1 or 1x3), respectively.
        /// </param>
        /// <param name="jacobian">
        /// Optional output Jacobian matrix, 3x9 or 9x3, which is a matrix of partial
        ///  derivatives of the output array components with respect to the input array components.
        /// </param>
        /// <remarks>
        ///  \f[\begin{array}{l} \theta \leftarrow norm(r) \\ r  \leftarrow r/ \theta \\ R =  \cos(\theta) I + (1- \cos{\theta} ) r r^T +  \sin(\theta) \vecthreethree{0}{-r_z}{r_y}{r_z}{0}{-r_x}{-r_y}{r_x}{0} \end{array}\f]
        /// 
        ///  Inverse transformation can be also done easily, since
        /// 
        ///  \f[\sin ( \theta ) \vecthreethree{0}{-r_z}{r_y}{r_z}{0}{-r_x}{-r_y}{r_x}{0} = \frac{R - R^T}{2}\f]
        /// 
        ///  A rotation vector is a convenient and most compact representation of a rotation matrix (since any
        ///  rotation matrix has just 3 degrees of freedom). The representation is used in the global 3D geometry
        ///  optimization procedures like @ref calibrateCamera, @ref stereoCalibrate, or @ref solvePnP .
        /// 
        ///  @note More information about the computation of the derivative of a 3D rotation matrix with respect to its exponential coordinate
        ///  can be found in:
        ///      - A Compact Formula for the Derivative of a 3-D Rotation in Exponential Coordinates, Guillermo Gallego, Anthony J. Yezzi @cite Gallego2014ACF
        /// 
        ///  @note Useful information on SE(3) and Lie Groups can be found in:
        ///      - A tutorial on SE(3) transformation parameterizations and on-manifold optimization, Jose-Luis Blanco @cite blanco2010tutorial
        ///      - Lie Groups for 2D and 3D Transformation, Ethan Eade @cite Eade17
        ///      - A micro Lie theory for state estimation in robotics, Joan Solà, Jérémie Deray, Dinesh Atchuthan @cite Sol2018AML
        /// </remarks>
        public static void Rodrigues(Mat src, Mat dst)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            geometry_Geometry_Rodrigues_11(src._nativeObj, dst._nativeObj);

        }

        //
        // C++:  Mat cv::findHomography(vector_Point2f srcPoints, vector_Point2f dstPoints, int method = 0, double ransacReprojThreshold = 3, Mat& mask = Mat(), int maxIters = 2000, double confidence = 0.995)
        //

        /// <summary>
        ///  Finds a perspective transformation between two planes.
        /// </summary>
        /// <param name="srcPoints">
        /// Coordinates of the points in the original plane, a matrix of the type CV_32FC2
        ///  or vector&lt;Point2f&gt; .
        /// </param>
        /// <param name="dstPoints">
        /// Coordinates of the points in the target plane, a matrix of the type CV_32FC2 or
        ///  a vector&lt;Point2f&gt; .
        /// </param>
        /// <param name="method">
        /// Method used to compute a homography matrix. The following methods are possible:
        ///  -   **0** - a regular method using all the points, i.e., the least squares method
        ///  -   @ref RANSAC - RANSAC-based robust method
        ///  -   @ref LMEDS - Least-Median robust method
        ///  -   @ref RHO - PROSAC-based robust method
        /// </param>
        /// <param name="ransacReprojThreshold">
        /// Maximum allowed reprojection error to treat a point pair as an inlier
        ///  (used in the RANSAC and RHO methods only). That is, if
        ///  \f[\| \texttt{dstPoints} _i -  \texttt{convertPointsHomogeneous} ( \texttt{H} \cdot \texttt{srcPoints} _i) \|_2  >  \texttt{ransacReprojThreshold}\f]
        ///  then the point \f$i\f$ is considered as an outlier. If srcPoints and dstPoints are measured in pixels,
        ///  it usually makes sense to set this parameter somewhere in the range of 1 to 10.
        /// </param>
        /// <param name="mask">
        /// Optional output mask set by a robust method ( RANSAC or LMeDS ). Note that the input
        ///  mask values are ignored.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of RANSAC iterations.
        /// </param>
        /// <param name="confidence">
        /// Confidence level, between 0 and 1.
        /// </param>
        /// <remarks>
        ///  The function finds and returns the perspective transformation \f$H\f$ between the source and the
        ///  destination planes:
        /// 
        ///  \f[s_i  \vecthree{x'_i}{y'_i}{1} \sim H  \vecthree{x_i}{y_i}{1}\f]
        /// 
        ///  so that the back-projection error
        /// 
        ///  \f[\sum _i \left ( x'_i- \frac{h_{11} x_i + h_{12} y_i + h_{13}}{h_{31} x_i + h_{32} y_i + h_{33}} \right )^2+ \left ( y'_i- \frac{h_{21} x_i + h_{22} y_i + h_{23}}{h_{31} x_i + h_{32} y_i + h_{33}} \right )^2\f]
        /// 
        ///  is minimized. If the parameter method is set to the default value 0, the function uses all the point
        ///  pairs to compute an initial homography estimate with a simple least-squares scheme.
        /// 
        ///  However, if not all of the point pairs ( \f$srcPoints_i\f$, \f$dstPoints_i\f$ ) fit the rigid perspective
        ///  transformation (that is, there are some outliers), this initial estimate will be poor. In this case,
        ///  you can use one of the three robust methods. The methods RANSAC, LMeDS and RHO try many different
        ///  random subsets of the corresponding point pairs (of four pairs each, collinear pairs are discarded), estimate the homography matrix
        ///  using this subset and a simple least-squares algorithm, and then compute the quality/goodness of the
        ///  computed homography (which is the number of inliers for RANSAC or the least median re-projection error for
        ///  LMeDS). The best subset is then used to produce the initial estimate of the homography matrix and
        ///  the mask of inliers/outliers.
        /// 
        ///  Regardless of the method, robust or not, the computed homography matrix is refined further (using
        ///  inliers only in case of a robust method) with the Levenberg-Marquardt method to reduce the
        ///  re-projection error even more.
        /// 
        ///  The methods RANSAC and RHO can handle practically any ratio of outliers but need a threshold to
        ///  distinguish inliers from outliers. The method LMeDS does not need any threshold but it works
        ///  correctly only when there are more than 50% of inliers. Finally, if there are no outliers and the
        ///  noise is rather small, use the default method (method=0).
        /// 
        ///  The function is used to find initial intrinsic and extrinsic matrices. Homography matrix is
        ///  determined up to a scale. If \f$h_{33}\f$ is non-zero, the matrix is normalized so that \f$h_{33}=1\f$.
        ///  @note Whenever an \f$H\f$ matrix cannot be estimated, an empty one will be returned.
        /// 
        ///  @sa
        ///  getAffineTransform, estimateAffine2D, estimateAffinePartial2D, getPerspectiveTransform, warpPerspective,
        ///  perspectiveTransform
        /// </remarks>
        public static Mat findHomography(MatOfPoint2f srcPoints, MatOfPoint2f dstPoints, int method, double ransacReprojThreshold, Mat mask, int maxIters, double confidence)
        {
            srcPoints?.ThrowIfDisposed();
            dstPoints?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            Mat srcPoints_mat = srcPoints;
            Mat dstPoints_mat = dstPoints;
            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_findHomography_10(srcPoints_mat._nativeObj, dstPoints_mat._nativeObj, method, ransacReprojThreshold, mask._nativeObj, maxIters, confidence)));

        }

        /// <summary>
        ///  Finds a perspective transformation between two planes.
        /// </summary>
        /// <param name="srcPoints">
        /// Coordinates of the points in the original plane, a matrix of the type CV_32FC2
        ///  or vector&lt;Point2f&gt; .
        /// </param>
        /// <param name="dstPoints">
        /// Coordinates of the points in the target plane, a matrix of the type CV_32FC2 or
        ///  a vector&lt;Point2f&gt; .
        /// </param>
        /// <param name="method">
        /// Method used to compute a homography matrix. The following methods are possible:
        ///  -   **0** - a regular method using all the points, i.e., the least squares method
        ///  -   @ref RANSAC - RANSAC-based robust method
        ///  -   @ref LMEDS - Least-Median robust method
        ///  -   @ref RHO - PROSAC-based robust method
        /// </param>
        /// <param name="ransacReprojThreshold">
        /// Maximum allowed reprojection error to treat a point pair as an inlier
        ///  (used in the RANSAC and RHO methods only). That is, if
        ///  \f[\| \texttt{dstPoints} _i -  \texttt{convertPointsHomogeneous} ( \texttt{H} \cdot \texttt{srcPoints} _i) \|_2  >  \texttt{ransacReprojThreshold}\f]
        ///  then the point \f$i\f$ is considered as an outlier. If srcPoints and dstPoints are measured in pixels,
        ///  it usually makes sense to set this parameter somewhere in the range of 1 to 10.
        /// </param>
        /// <param name="mask">
        /// Optional output mask set by a robust method ( RANSAC or LMeDS ). Note that the input
        ///  mask values are ignored.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of RANSAC iterations.
        /// </param>
        /// <param name="confidence">
        /// Confidence level, between 0 and 1.
        /// </param>
        /// <remarks>
        ///  The function finds and returns the perspective transformation \f$H\f$ between the source and the
        ///  destination planes:
        /// 
        ///  \f[s_i  \vecthree{x'_i}{y'_i}{1} \sim H  \vecthree{x_i}{y_i}{1}\f]
        /// 
        ///  so that the back-projection error
        /// 
        ///  \f[\sum _i \left ( x'_i- \frac{h_{11} x_i + h_{12} y_i + h_{13}}{h_{31} x_i + h_{32} y_i + h_{33}} \right )^2+ \left ( y'_i- \frac{h_{21} x_i + h_{22} y_i + h_{23}}{h_{31} x_i + h_{32} y_i + h_{33}} \right )^2\f]
        /// 
        ///  is minimized. If the parameter method is set to the default value 0, the function uses all the point
        ///  pairs to compute an initial homography estimate with a simple least-squares scheme.
        /// 
        ///  However, if not all of the point pairs ( \f$srcPoints_i\f$, \f$dstPoints_i\f$ ) fit the rigid perspective
        ///  transformation (that is, there are some outliers), this initial estimate will be poor. In this case,
        ///  you can use one of the three robust methods. The methods RANSAC, LMeDS and RHO try many different
        ///  random subsets of the corresponding point pairs (of four pairs each, collinear pairs are discarded), estimate the homography matrix
        ///  using this subset and a simple least-squares algorithm, and then compute the quality/goodness of the
        ///  computed homography (which is the number of inliers for RANSAC or the least median re-projection error for
        ///  LMeDS). The best subset is then used to produce the initial estimate of the homography matrix and
        ///  the mask of inliers/outliers.
        /// 
        ///  Regardless of the method, robust or not, the computed homography matrix is refined further (using
        ///  inliers only in case of a robust method) with the Levenberg-Marquardt method to reduce the
        ///  re-projection error even more.
        /// 
        ///  The methods RANSAC and RHO can handle practically any ratio of outliers but need a threshold to
        ///  distinguish inliers from outliers. The method LMeDS does not need any threshold but it works
        ///  correctly only when there are more than 50% of inliers. Finally, if there are no outliers and the
        ///  noise is rather small, use the default method (method=0).
        /// 
        ///  The function is used to find initial intrinsic and extrinsic matrices. Homography matrix is
        ///  determined up to a scale. If \f$h_{33}\f$ is non-zero, the matrix is normalized so that \f$h_{33}=1\f$.
        ///  @note Whenever an \f$H\f$ matrix cannot be estimated, an empty one will be returned.
        /// 
        ///  @sa
        ///  getAffineTransform, estimateAffine2D, estimateAffinePartial2D, getPerspectiveTransform, warpPerspective,
        ///  perspectiveTransform
        /// </remarks>
        public static Mat findHomography(MatOfPoint2f srcPoints, MatOfPoint2f dstPoints, int method, double ransacReprojThreshold, Mat mask, int maxIters)
        {
            srcPoints?.ThrowIfDisposed();
            dstPoints?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            Mat srcPoints_mat = srcPoints;
            Mat dstPoints_mat = dstPoints;
            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_findHomography_11(srcPoints_mat._nativeObj, dstPoints_mat._nativeObj, method, ransacReprojThreshold, mask._nativeObj, maxIters)));

        }

        /// <summary>
        ///  Finds a perspective transformation between two planes.
        /// </summary>
        /// <param name="srcPoints">
        /// Coordinates of the points in the original plane, a matrix of the type CV_32FC2
        ///  or vector&lt;Point2f&gt; .
        /// </param>
        /// <param name="dstPoints">
        /// Coordinates of the points in the target plane, a matrix of the type CV_32FC2 or
        ///  a vector&lt;Point2f&gt; .
        /// </param>
        /// <param name="method">
        /// Method used to compute a homography matrix. The following methods are possible:
        ///  -   **0** - a regular method using all the points, i.e., the least squares method
        ///  -   @ref RANSAC - RANSAC-based robust method
        ///  -   @ref LMEDS - Least-Median robust method
        ///  -   @ref RHO - PROSAC-based robust method
        /// </param>
        /// <param name="ransacReprojThreshold">
        /// Maximum allowed reprojection error to treat a point pair as an inlier
        ///  (used in the RANSAC and RHO methods only). That is, if
        ///  \f[\| \texttt{dstPoints} _i -  \texttt{convertPointsHomogeneous} ( \texttt{H} \cdot \texttt{srcPoints} _i) \|_2  >  \texttt{ransacReprojThreshold}\f]
        ///  then the point \f$i\f$ is considered as an outlier. If srcPoints and dstPoints are measured in pixels,
        ///  it usually makes sense to set this parameter somewhere in the range of 1 to 10.
        /// </param>
        /// <param name="mask">
        /// Optional output mask set by a robust method ( RANSAC or LMeDS ). Note that the input
        ///  mask values are ignored.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of RANSAC iterations.
        /// </param>
        /// <param name="confidence">
        /// Confidence level, between 0 and 1.
        /// </param>
        /// <remarks>
        ///  The function finds and returns the perspective transformation \f$H\f$ between the source and the
        ///  destination planes:
        /// 
        ///  \f[s_i  \vecthree{x'_i}{y'_i}{1} \sim H  \vecthree{x_i}{y_i}{1}\f]
        /// 
        ///  so that the back-projection error
        /// 
        ///  \f[\sum _i \left ( x'_i- \frac{h_{11} x_i + h_{12} y_i + h_{13}}{h_{31} x_i + h_{32} y_i + h_{33}} \right )^2+ \left ( y'_i- \frac{h_{21} x_i + h_{22} y_i + h_{23}}{h_{31} x_i + h_{32} y_i + h_{33}} \right )^2\f]
        /// 
        ///  is minimized. If the parameter method is set to the default value 0, the function uses all the point
        ///  pairs to compute an initial homography estimate with a simple least-squares scheme.
        /// 
        ///  However, if not all of the point pairs ( \f$srcPoints_i\f$, \f$dstPoints_i\f$ ) fit the rigid perspective
        ///  transformation (that is, there are some outliers), this initial estimate will be poor. In this case,
        ///  you can use one of the three robust methods. The methods RANSAC, LMeDS and RHO try many different
        ///  random subsets of the corresponding point pairs (of four pairs each, collinear pairs are discarded), estimate the homography matrix
        ///  using this subset and a simple least-squares algorithm, and then compute the quality/goodness of the
        ///  computed homography (which is the number of inliers for RANSAC or the least median re-projection error for
        ///  LMeDS). The best subset is then used to produce the initial estimate of the homography matrix and
        ///  the mask of inliers/outliers.
        /// 
        ///  Regardless of the method, robust or not, the computed homography matrix is refined further (using
        ///  inliers only in case of a robust method) with the Levenberg-Marquardt method to reduce the
        ///  re-projection error even more.
        /// 
        ///  The methods RANSAC and RHO can handle practically any ratio of outliers but need a threshold to
        ///  distinguish inliers from outliers. The method LMeDS does not need any threshold but it works
        ///  correctly only when there are more than 50% of inliers. Finally, if there are no outliers and the
        ///  noise is rather small, use the default method (method=0).
        /// 
        ///  The function is used to find initial intrinsic and extrinsic matrices. Homography matrix is
        ///  determined up to a scale. If \f$h_{33}\f$ is non-zero, the matrix is normalized so that \f$h_{33}=1\f$.
        ///  @note Whenever an \f$H\f$ matrix cannot be estimated, an empty one will be returned.
        /// 
        ///  @sa
        ///  getAffineTransform, estimateAffine2D, estimateAffinePartial2D, getPerspectiveTransform, warpPerspective,
        ///  perspectiveTransform
        /// </remarks>
        public static Mat findHomography(MatOfPoint2f srcPoints, MatOfPoint2f dstPoints, int method, double ransacReprojThreshold, Mat mask)
        {
            srcPoints?.ThrowIfDisposed();
            dstPoints?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            Mat srcPoints_mat = srcPoints;
            Mat dstPoints_mat = dstPoints;
            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_findHomography_12(srcPoints_mat._nativeObj, dstPoints_mat._nativeObj, method, ransacReprojThreshold, mask._nativeObj)));

        }

        /// <summary>
        ///  Finds a perspective transformation between two planes.
        /// </summary>
        /// <param name="srcPoints">
        /// Coordinates of the points in the original plane, a matrix of the type CV_32FC2
        ///  or vector&lt;Point2f&gt; .
        /// </param>
        /// <param name="dstPoints">
        /// Coordinates of the points in the target plane, a matrix of the type CV_32FC2 or
        ///  a vector&lt;Point2f&gt; .
        /// </param>
        /// <param name="method">
        /// Method used to compute a homography matrix. The following methods are possible:
        ///  -   **0** - a regular method using all the points, i.e., the least squares method
        ///  -   @ref RANSAC - RANSAC-based robust method
        ///  -   @ref LMEDS - Least-Median robust method
        ///  -   @ref RHO - PROSAC-based robust method
        /// </param>
        /// <param name="ransacReprojThreshold">
        /// Maximum allowed reprojection error to treat a point pair as an inlier
        ///  (used in the RANSAC and RHO methods only). That is, if
        ///  \f[\| \texttt{dstPoints} _i -  \texttt{convertPointsHomogeneous} ( \texttt{H} \cdot \texttt{srcPoints} _i) \|_2  >  \texttt{ransacReprojThreshold}\f]
        ///  then the point \f$i\f$ is considered as an outlier. If srcPoints and dstPoints are measured in pixels,
        ///  it usually makes sense to set this parameter somewhere in the range of 1 to 10.
        /// </param>
        /// <param name="mask">
        /// Optional output mask set by a robust method ( RANSAC or LMeDS ). Note that the input
        ///  mask values are ignored.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of RANSAC iterations.
        /// </param>
        /// <param name="confidence">
        /// Confidence level, between 0 and 1.
        /// </param>
        /// <remarks>
        ///  The function finds and returns the perspective transformation \f$H\f$ between the source and the
        ///  destination planes:
        /// 
        ///  \f[s_i  \vecthree{x'_i}{y'_i}{1} \sim H  \vecthree{x_i}{y_i}{1}\f]
        /// 
        ///  so that the back-projection error
        /// 
        ///  \f[\sum _i \left ( x'_i- \frac{h_{11} x_i + h_{12} y_i + h_{13}}{h_{31} x_i + h_{32} y_i + h_{33}} \right )^2+ \left ( y'_i- \frac{h_{21} x_i + h_{22} y_i + h_{23}}{h_{31} x_i + h_{32} y_i + h_{33}} \right )^2\f]
        /// 
        ///  is minimized. If the parameter method is set to the default value 0, the function uses all the point
        ///  pairs to compute an initial homography estimate with a simple least-squares scheme.
        /// 
        ///  However, if not all of the point pairs ( \f$srcPoints_i\f$, \f$dstPoints_i\f$ ) fit the rigid perspective
        ///  transformation (that is, there are some outliers), this initial estimate will be poor. In this case,
        ///  you can use one of the three robust methods. The methods RANSAC, LMeDS and RHO try many different
        ///  random subsets of the corresponding point pairs (of four pairs each, collinear pairs are discarded), estimate the homography matrix
        ///  using this subset and a simple least-squares algorithm, and then compute the quality/goodness of the
        ///  computed homography (which is the number of inliers for RANSAC or the least median re-projection error for
        ///  LMeDS). The best subset is then used to produce the initial estimate of the homography matrix and
        ///  the mask of inliers/outliers.
        /// 
        ///  Regardless of the method, robust or not, the computed homography matrix is refined further (using
        ///  inliers only in case of a robust method) with the Levenberg-Marquardt method to reduce the
        ///  re-projection error even more.
        /// 
        ///  The methods RANSAC and RHO can handle practically any ratio of outliers but need a threshold to
        ///  distinguish inliers from outliers. The method LMeDS does not need any threshold but it works
        ///  correctly only when there are more than 50% of inliers. Finally, if there are no outliers and the
        ///  noise is rather small, use the default method (method=0).
        /// 
        ///  The function is used to find initial intrinsic and extrinsic matrices. Homography matrix is
        ///  determined up to a scale. If \f$h_{33}\f$ is non-zero, the matrix is normalized so that \f$h_{33}=1\f$.
        ///  @note Whenever an \f$H\f$ matrix cannot be estimated, an empty one will be returned.
        /// 
        ///  @sa
        ///  getAffineTransform, estimateAffine2D, estimateAffinePartial2D, getPerspectiveTransform, warpPerspective,
        ///  perspectiveTransform
        /// </remarks>
        public static Mat findHomography(MatOfPoint2f srcPoints, MatOfPoint2f dstPoints, int method, double ransacReprojThreshold)
        {
            srcPoints?.ThrowIfDisposed();
            dstPoints?.ThrowIfDisposed();
            Mat srcPoints_mat = srcPoints;
            Mat dstPoints_mat = dstPoints;
            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_findHomography_13(srcPoints_mat._nativeObj, dstPoints_mat._nativeObj, method, ransacReprojThreshold)));

        }

        /// <summary>
        ///  Finds a perspective transformation between two planes.
        /// </summary>
        /// <param name="srcPoints">
        /// Coordinates of the points in the original plane, a matrix of the type CV_32FC2
        ///  or vector&lt;Point2f&gt; .
        /// </param>
        /// <param name="dstPoints">
        /// Coordinates of the points in the target plane, a matrix of the type CV_32FC2 or
        ///  a vector&lt;Point2f&gt; .
        /// </param>
        /// <param name="method">
        /// Method used to compute a homography matrix. The following methods are possible:
        ///  -   **0** - a regular method using all the points, i.e., the least squares method
        ///  -   @ref RANSAC - RANSAC-based robust method
        ///  -   @ref LMEDS - Least-Median robust method
        ///  -   @ref RHO - PROSAC-based robust method
        /// </param>
        /// <param name="ransacReprojThreshold">
        /// Maximum allowed reprojection error to treat a point pair as an inlier
        ///  (used in the RANSAC and RHO methods only). That is, if
        ///  \f[\| \texttt{dstPoints} _i -  \texttt{convertPointsHomogeneous} ( \texttt{H} \cdot \texttt{srcPoints} _i) \|_2  >  \texttt{ransacReprojThreshold}\f]
        ///  then the point \f$i\f$ is considered as an outlier. If srcPoints and dstPoints are measured in pixels,
        ///  it usually makes sense to set this parameter somewhere in the range of 1 to 10.
        /// </param>
        /// <param name="mask">
        /// Optional output mask set by a robust method ( RANSAC or LMeDS ). Note that the input
        ///  mask values are ignored.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of RANSAC iterations.
        /// </param>
        /// <param name="confidence">
        /// Confidence level, between 0 and 1.
        /// </param>
        /// <remarks>
        ///  The function finds and returns the perspective transformation \f$H\f$ between the source and the
        ///  destination planes:
        /// 
        ///  \f[s_i  \vecthree{x'_i}{y'_i}{1} \sim H  \vecthree{x_i}{y_i}{1}\f]
        /// 
        ///  so that the back-projection error
        /// 
        ///  \f[\sum _i \left ( x'_i- \frac{h_{11} x_i + h_{12} y_i + h_{13}}{h_{31} x_i + h_{32} y_i + h_{33}} \right )^2+ \left ( y'_i- \frac{h_{21} x_i + h_{22} y_i + h_{23}}{h_{31} x_i + h_{32} y_i + h_{33}} \right )^2\f]
        /// 
        ///  is minimized. If the parameter method is set to the default value 0, the function uses all the point
        ///  pairs to compute an initial homography estimate with a simple least-squares scheme.
        /// 
        ///  However, if not all of the point pairs ( \f$srcPoints_i\f$, \f$dstPoints_i\f$ ) fit the rigid perspective
        ///  transformation (that is, there are some outliers), this initial estimate will be poor. In this case,
        ///  you can use one of the three robust methods. The methods RANSAC, LMeDS and RHO try many different
        ///  random subsets of the corresponding point pairs (of four pairs each, collinear pairs are discarded), estimate the homography matrix
        ///  using this subset and a simple least-squares algorithm, and then compute the quality/goodness of the
        ///  computed homography (which is the number of inliers for RANSAC or the least median re-projection error for
        ///  LMeDS). The best subset is then used to produce the initial estimate of the homography matrix and
        ///  the mask of inliers/outliers.
        /// 
        ///  Regardless of the method, robust or not, the computed homography matrix is refined further (using
        ///  inliers only in case of a robust method) with the Levenberg-Marquardt method to reduce the
        ///  re-projection error even more.
        /// 
        ///  The methods RANSAC and RHO can handle practically any ratio of outliers but need a threshold to
        ///  distinguish inliers from outliers. The method LMeDS does not need any threshold but it works
        ///  correctly only when there are more than 50% of inliers. Finally, if there are no outliers and the
        ///  noise is rather small, use the default method (method=0).
        /// 
        ///  The function is used to find initial intrinsic and extrinsic matrices. Homography matrix is
        ///  determined up to a scale. If \f$h_{33}\f$ is non-zero, the matrix is normalized so that \f$h_{33}=1\f$.
        ///  @note Whenever an \f$H\f$ matrix cannot be estimated, an empty one will be returned.
        /// 
        ///  @sa
        ///  getAffineTransform, estimateAffine2D, estimateAffinePartial2D, getPerspectiveTransform, warpPerspective,
        ///  perspectiveTransform
        /// </remarks>
        public static Mat findHomography(MatOfPoint2f srcPoints, MatOfPoint2f dstPoints, int method)
        {
            srcPoints?.ThrowIfDisposed();
            dstPoints?.ThrowIfDisposed();
            Mat srcPoints_mat = srcPoints;
            Mat dstPoints_mat = dstPoints;
            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_findHomography_14(srcPoints_mat._nativeObj, dstPoints_mat._nativeObj, method)));

        }

        /// <summary>
        ///  Finds a perspective transformation between two planes.
        /// </summary>
        /// <param name="srcPoints">
        /// Coordinates of the points in the original plane, a matrix of the type CV_32FC2
        ///  or vector&lt;Point2f&gt; .
        /// </param>
        /// <param name="dstPoints">
        /// Coordinates of the points in the target plane, a matrix of the type CV_32FC2 or
        ///  a vector&lt;Point2f&gt; .
        /// </param>
        /// <param name="method">
        /// Method used to compute a homography matrix. The following methods are possible:
        ///  -   **0** - a regular method using all the points, i.e., the least squares method
        ///  -   @ref RANSAC - RANSAC-based robust method
        ///  -   @ref LMEDS - Least-Median robust method
        ///  -   @ref RHO - PROSAC-based robust method
        /// </param>
        /// <param name="ransacReprojThreshold">
        /// Maximum allowed reprojection error to treat a point pair as an inlier
        ///  (used in the RANSAC and RHO methods only). That is, if
        ///  \f[\| \texttt{dstPoints} _i -  \texttt{convertPointsHomogeneous} ( \texttt{H} \cdot \texttt{srcPoints} _i) \|_2  >  \texttt{ransacReprojThreshold}\f]
        ///  then the point \f$i\f$ is considered as an outlier. If srcPoints and dstPoints are measured in pixels,
        ///  it usually makes sense to set this parameter somewhere in the range of 1 to 10.
        /// </param>
        /// <param name="mask">
        /// Optional output mask set by a robust method ( RANSAC or LMeDS ). Note that the input
        ///  mask values are ignored.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of RANSAC iterations.
        /// </param>
        /// <param name="confidence">
        /// Confidence level, between 0 and 1.
        /// </param>
        /// <remarks>
        ///  The function finds and returns the perspective transformation \f$H\f$ between the source and the
        ///  destination planes:
        /// 
        ///  \f[s_i  \vecthree{x'_i}{y'_i}{1} \sim H  \vecthree{x_i}{y_i}{1}\f]
        /// 
        ///  so that the back-projection error
        /// 
        ///  \f[\sum _i \left ( x'_i- \frac{h_{11} x_i + h_{12} y_i + h_{13}}{h_{31} x_i + h_{32} y_i + h_{33}} \right )^2+ \left ( y'_i- \frac{h_{21} x_i + h_{22} y_i + h_{23}}{h_{31} x_i + h_{32} y_i + h_{33}} \right )^2\f]
        /// 
        ///  is minimized. If the parameter method is set to the default value 0, the function uses all the point
        ///  pairs to compute an initial homography estimate with a simple least-squares scheme.
        /// 
        ///  However, if not all of the point pairs ( \f$srcPoints_i\f$, \f$dstPoints_i\f$ ) fit the rigid perspective
        ///  transformation (that is, there are some outliers), this initial estimate will be poor. In this case,
        ///  you can use one of the three robust methods. The methods RANSAC, LMeDS and RHO try many different
        ///  random subsets of the corresponding point pairs (of four pairs each, collinear pairs are discarded), estimate the homography matrix
        ///  using this subset and a simple least-squares algorithm, and then compute the quality/goodness of the
        ///  computed homography (which is the number of inliers for RANSAC or the least median re-projection error for
        ///  LMeDS). The best subset is then used to produce the initial estimate of the homography matrix and
        ///  the mask of inliers/outliers.
        /// 
        ///  Regardless of the method, robust or not, the computed homography matrix is refined further (using
        ///  inliers only in case of a robust method) with the Levenberg-Marquardt method to reduce the
        ///  re-projection error even more.
        /// 
        ///  The methods RANSAC and RHO can handle practically any ratio of outliers but need a threshold to
        ///  distinguish inliers from outliers. The method LMeDS does not need any threshold but it works
        ///  correctly only when there are more than 50% of inliers. Finally, if there are no outliers and the
        ///  noise is rather small, use the default method (method=0).
        /// 
        ///  The function is used to find initial intrinsic and extrinsic matrices. Homography matrix is
        ///  determined up to a scale. If \f$h_{33}\f$ is non-zero, the matrix is normalized so that \f$h_{33}=1\f$.
        ///  @note Whenever an \f$H\f$ matrix cannot be estimated, an empty one will be returned.
        /// 
        ///  @sa
        ///  getAffineTransform, estimateAffine2D, estimateAffinePartial2D, getPerspectiveTransform, warpPerspective,
        ///  perspectiveTransform
        /// </remarks>
        public static Mat findHomography(MatOfPoint2f srcPoints, MatOfPoint2f dstPoints)
        {
            srcPoints?.ThrowIfDisposed();
            dstPoints?.ThrowIfDisposed();
            Mat srcPoints_mat = srcPoints;
            Mat dstPoints_mat = dstPoints;
            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_findHomography_15(srcPoints_mat._nativeObj, dstPoints_mat._nativeObj)));

        }

        //
        // C++:  Mat cv::findHomography(vector_Point2f srcPoints, vector_Point2f dstPoints, Mat& mask, UsacParams _params)
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static Mat findHomography(MatOfPoint2f srcPoints, MatOfPoint2f dstPoints, Mat mask, UsacParams _params)
        {
            srcPoints?.ThrowIfDisposed();
            dstPoints?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            _params?.ThrowIfDisposed();
            Mat srcPoints_mat = srcPoints;
            Mat dstPoints_mat = dstPoints;
            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_findHomography_16(srcPoints_mat._nativeObj, dstPoints_mat._nativeObj, mask._nativeObj, _params.getNativeObjAddr())));

        }

        //
        // C++:  Vec3d cv::RQDecomp3x3(Mat src, Mat& mtxR, Mat& mtxQ, Mat& Qx = Mat(), Mat& Qy = Mat(), Mat& Qz = Mat())
        //

        /// <summary>
        ///  Computes an RQ decomposition of 3x3 matrices.
        /// </summary>
        /// <param name="src">
        /// 3x3 input matrix.
        /// </param>
        /// <param name="mtxR">
        /// Output 3x3 upper-triangular matrix.
        /// </param>
        /// <param name="mtxQ">
        /// Output 3x3 orthogonal matrix.
        /// </param>
        /// <param name="Qx">
        /// Optional output 3x3 rotation matrix around x-axis.
        /// </param>
        /// <param name="Qy">
        /// Optional output 3x3 rotation matrix around y-axis.
        /// </param>
        /// <param name="Qz">
        /// Optional output 3x3 rotation matrix around z-axis.
        /// </param>
        /// <remarks>
        ///  The function computes a RQ decomposition using the given rotations. This function is used in
        ///  #decomposeProjectionMatrix to decompose the left 3x3 submatrix of a projection matrix into a camera
        ///  and a rotation matrix.
        /// 
        ///  It optionally returns three rotation matrices, one for each axis, and the three Euler angles in
        ///  degrees (as the return value) that could be used in OpenGL. Note, there is always more than one
        ///  sequence of rotations about the three principal axes that results in the same orientation of an
        ///  object, e.g. see @cite Slabaugh . Returned three rotation matrices and corresponding three Euler angles
        ///  are only one of the possible solutions.
        /// </remarks>
        public static double[] RQDecomp3x3(Mat src, Mat mtxR, Mat mtxQ, Mat Qx, Mat Qy, Mat Qz)
        {
            src?.ThrowIfDisposed();
            mtxR?.ThrowIfDisposed();
            mtxQ?.ThrowIfDisposed();
            Qx?.ThrowIfDisposed();
            Qy?.ThrowIfDisposed();
            Qz?.ThrowIfDisposed();

            double[] retVal = new double[3];
            geometry_Geometry_RQDecomp3x3_10(src._nativeObj, mtxR._nativeObj, mtxQ._nativeObj, Qx._nativeObj, Qy._nativeObj, Qz._nativeObj, retVal);

            return retVal;
        }

        /// <summary>
        ///  Computes an RQ decomposition of 3x3 matrices.
        /// </summary>
        /// <param name="src">
        /// 3x3 input matrix.
        /// </param>
        /// <param name="mtxR">
        /// Output 3x3 upper-triangular matrix.
        /// </param>
        /// <param name="mtxQ">
        /// Output 3x3 orthogonal matrix.
        /// </param>
        /// <param name="Qx">
        /// Optional output 3x3 rotation matrix around x-axis.
        /// </param>
        /// <param name="Qy">
        /// Optional output 3x3 rotation matrix around y-axis.
        /// </param>
        /// <param name="Qz">
        /// Optional output 3x3 rotation matrix around z-axis.
        /// </param>
        /// <remarks>
        ///  The function computes a RQ decomposition using the given rotations. This function is used in
        ///  #decomposeProjectionMatrix to decompose the left 3x3 submatrix of a projection matrix into a camera
        ///  and a rotation matrix.
        /// 
        ///  It optionally returns three rotation matrices, one for each axis, and the three Euler angles in
        ///  degrees (as the return value) that could be used in OpenGL. Note, there is always more than one
        ///  sequence of rotations about the three principal axes that results in the same orientation of an
        ///  object, e.g. see @cite Slabaugh . Returned three rotation matrices and corresponding three Euler angles
        ///  are only one of the possible solutions.
        /// </remarks>
        public static double[] RQDecomp3x3(Mat src, Mat mtxR, Mat mtxQ, Mat Qx, Mat Qy)
        {
            src?.ThrowIfDisposed();
            mtxR?.ThrowIfDisposed();
            mtxQ?.ThrowIfDisposed();
            Qx?.ThrowIfDisposed();
            Qy?.ThrowIfDisposed();

            double[] retVal = new double[3];
            geometry_Geometry_RQDecomp3x3_11(src._nativeObj, mtxR._nativeObj, mtxQ._nativeObj, Qx._nativeObj, Qy._nativeObj, retVal);

            return retVal;
        }

        /// <summary>
        ///  Computes an RQ decomposition of 3x3 matrices.
        /// </summary>
        /// <param name="src">
        /// 3x3 input matrix.
        /// </param>
        /// <param name="mtxR">
        /// Output 3x3 upper-triangular matrix.
        /// </param>
        /// <param name="mtxQ">
        /// Output 3x3 orthogonal matrix.
        /// </param>
        /// <param name="Qx">
        /// Optional output 3x3 rotation matrix around x-axis.
        /// </param>
        /// <param name="Qy">
        /// Optional output 3x3 rotation matrix around y-axis.
        /// </param>
        /// <param name="Qz">
        /// Optional output 3x3 rotation matrix around z-axis.
        /// </param>
        /// <remarks>
        ///  The function computes a RQ decomposition using the given rotations. This function is used in
        ///  #decomposeProjectionMatrix to decompose the left 3x3 submatrix of a projection matrix into a camera
        ///  and a rotation matrix.
        /// 
        ///  It optionally returns three rotation matrices, one for each axis, and the three Euler angles in
        ///  degrees (as the return value) that could be used in OpenGL. Note, there is always more than one
        ///  sequence of rotations about the three principal axes that results in the same orientation of an
        ///  object, e.g. see @cite Slabaugh . Returned three rotation matrices and corresponding three Euler angles
        ///  are only one of the possible solutions.
        /// </remarks>
        public static double[] RQDecomp3x3(Mat src, Mat mtxR, Mat mtxQ, Mat Qx)
        {
            src?.ThrowIfDisposed();
            mtxR?.ThrowIfDisposed();
            mtxQ?.ThrowIfDisposed();
            Qx?.ThrowIfDisposed();

            double[] retVal = new double[3];
            geometry_Geometry_RQDecomp3x3_12(src._nativeObj, mtxR._nativeObj, mtxQ._nativeObj, Qx._nativeObj, retVal);

            return retVal;
        }

        /// <summary>
        ///  Computes an RQ decomposition of 3x3 matrices.
        /// </summary>
        /// <param name="src">
        /// 3x3 input matrix.
        /// </param>
        /// <param name="mtxR">
        /// Output 3x3 upper-triangular matrix.
        /// </param>
        /// <param name="mtxQ">
        /// Output 3x3 orthogonal matrix.
        /// </param>
        /// <param name="Qx">
        /// Optional output 3x3 rotation matrix around x-axis.
        /// </param>
        /// <param name="Qy">
        /// Optional output 3x3 rotation matrix around y-axis.
        /// </param>
        /// <param name="Qz">
        /// Optional output 3x3 rotation matrix around z-axis.
        /// </param>
        /// <remarks>
        ///  The function computes a RQ decomposition using the given rotations. This function is used in
        ///  #decomposeProjectionMatrix to decompose the left 3x3 submatrix of a projection matrix into a camera
        ///  and a rotation matrix.
        /// 
        ///  It optionally returns three rotation matrices, one for each axis, and the three Euler angles in
        ///  degrees (as the return value) that could be used in OpenGL. Note, there is always more than one
        ///  sequence of rotations about the three principal axes that results in the same orientation of an
        ///  object, e.g. see @cite Slabaugh . Returned three rotation matrices and corresponding three Euler angles
        ///  are only one of the possible solutions.
        /// </remarks>
        public static double[] RQDecomp3x3(Mat src, Mat mtxR, Mat mtxQ)
        {
            src?.ThrowIfDisposed();
            mtxR?.ThrowIfDisposed();
            mtxQ?.ThrowIfDisposed();

            double[] retVal = new double[3];
            geometry_Geometry_RQDecomp3x3_13(src._nativeObj, mtxR._nativeObj, mtxQ._nativeObj, retVal);

            return retVal;
        }

        //
        // C++:  void cv::decomposeProjectionMatrix(Mat projMatrix, Mat& cameraMatrix, Mat& rotMatrix, Mat& transVect, Mat& rotMatrixX = Mat(), Mat& rotMatrixY = Mat(), Mat& rotMatrixZ = Mat(), Mat& eulerAngles = Mat())
        //

        /// <summary>
        ///  Decomposes a projection matrix into a rotation matrix and a camera intrinsic matrix.
        /// </summary>
        /// <param name="projMatrix">
        /// 3x4 input projection matrix P.
        /// </param>
        /// <param name="cameraMatrix">
        /// Output 3x3 camera intrinsic matrix \f$\cameramatrix{A}\f$.
        /// </param>
        /// <param name="rotMatrix">
        /// Output 3x3 external rotation matrix R.
        /// </param>
        /// <param name="transVect">
        /// Output 4x1 vector representing the camera position in homogeneous coordinates.
        ///  To obtain the translation vector, use t = -rotMatrix * transVect[:3]
        /// </param>
        /// <param name="rotMatrixX">
        /// Optional 3x3 rotation matrix around x-axis.
        /// </param>
        /// <param name="rotMatrixY">
        /// Optional 3x3 rotation matrix around y-axis.
        /// </param>
        /// <param name="rotMatrixZ">
        /// Optional 3x3 rotation matrix around z-axis.
        /// </param>
        /// <param name="eulerAngles">
        /// Optional three-element vector containing three Euler angles of rotation in
        ///  degrees.
        /// </param>
        /// <remarks>
        ///  The function computes a decomposition of a projection matrix into a calibration and a rotation
        ///  matrix and the position of a camera.
        /// 
        ///  It optionally returns three rotation matrices, one for each axis, and three Euler angles that could
        ///  be used in OpenGL. Note, there is always more than one sequence of rotations about the three
        ///  principal axes that results in the same orientation of an object, e.g. see @cite Slabaugh . Returned
        ///  three rotation matrices and corresponding three Euler angles are only one of the possible solutions.
        /// 
        ///  The function is based on #RQDecomp3x3 .
        /// </remarks>
        public static void decomposeProjectionMatrix(Mat projMatrix, Mat cameraMatrix, Mat rotMatrix, Mat transVect, Mat rotMatrixX, Mat rotMatrixY, Mat rotMatrixZ, Mat eulerAngles)
        {
            projMatrix?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            rotMatrix?.ThrowIfDisposed();
            transVect?.ThrowIfDisposed();
            rotMatrixX?.ThrowIfDisposed();
            rotMatrixY?.ThrowIfDisposed();
            rotMatrixZ?.ThrowIfDisposed();
            eulerAngles?.ThrowIfDisposed();

            geometry_Geometry_decomposeProjectionMatrix_10(projMatrix._nativeObj, cameraMatrix._nativeObj, rotMatrix._nativeObj, transVect._nativeObj, rotMatrixX._nativeObj, rotMatrixY._nativeObj, rotMatrixZ._nativeObj, eulerAngles._nativeObj);

        }

        /// <summary>
        ///  Decomposes a projection matrix into a rotation matrix and a camera intrinsic matrix.
        /// </summary>
        /// <param name="projMatrix">
        /// 3x4 input projection matrix P.
        /// </param>
        /// <param name="cameraMatrix">
        /// Output 3x3 camera intrinsic matrix \f$\cameramatrix{A}\f$.
        /// </param>
        /// <param name="rotMatrix">
        /// Output 3x3 external rotation matrix R.
        /// </param>
        /// <param name="transVect">
        /// Output 4x1 vector representing the camera position in homogeneous coordinates.
        ///  To obtain the translation vector, use t = -rotMatrix * transVect[:3]
        /// </param>
        /// <param name="rotMatrixX">
        /// Optional 3x3 rotation matrix around x-axis.
        /// </param>
        /// <param name="rotMatrixY">
        /// Optional 3x3 rotation matrix around y-axis.
        /// </param>
        /// <param name="rotMatrixZ">
        /// Optional 3x3 rotation matrix around z-axis.
        /// </param>
        /// <param name="eulerAngles">
        /// Optional three-element vector containing three Euler angles of rotation in
        ///  degrees.
        /// </param>
        /// <remarks>
        ///  The function computes a decomposition of a projection matrix into a calibration and a rotation
        ///  matrix and the position of a camera.
        /// 
        ///  It optionally returns three rotation matrices, one for each axis, and three Euler angles that could
        ///  be used in OpenGL. Note, there is always more than one sequence of rotations about the three
        ///  principal axes that results in the same orientation of an object, e.g. see @cite Slabaugh . Returned
        ///  three rotation matrices and corresponding three Euler angles are only one of the possible solutions.
        /// 
        ///  The function is based on #RQDecomp3x3 .
        /// </remarks>
        public static void decomposeProjectionMatrix(Mat projMatrix, Mat cameraMatrix, Mat rotMatrix, Mat transVect, Mat rotMatrixX, Mat rotMatrixY, Mat rotMatrixZ)
        {
            projMatrix?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            rotMatrix?.ThrowIfDisposed();
            transVect?.ThrowIfDisposed();
            rotMatrixX?.ThrowIfDisposed();
            rotMatrixY?.ThrowIfDisposed();
            rotMatrixZ?.ThrowIfDisposed();

            geometry_Geometry_decomposeProjectionMatrix_11(projMatrix._nativeObj, cameraMatrix._nativeObj, rotMatrix._nativeObj, transVect._nativeObj, rotMatrixX._nativeObj, rotMatrixY._nativeObj, rotMatrixZ._nativeObj);

        }

        /// <summary>
        ///  Decomposes a projection matrix into a rotation matrix and a camera intrinsic matrix.
        /// </summary>
        /// <param name="projMatrix">
        /// 3x4 input projection matrix P.
        /// </param>
        /// <param name="cameraMatrix">
        /// Output 3x3 camera intrinsic matrix \f$\cameramatrix{A}\f$.
        /// </param>
        /// <param name="rotMatrix">
        /// Output 3x3 external rotation matrix R.
        /// </param>
        /// <param name="transVect">
        /// Output 4x1 vector representing the camera position in homogeneous coordinates.
        ///  To obtain the translation vector, use t = -rotMatrix * transVect[:3]
        /// </param>
        /// <param name="rotMatrixX">
        /// Optional 3x3 rotation matrix around x-axis.
        /// </param>
        /// <param name="rotMatrixY">
        /// Optional 3x3 rotation matrix around y-axis.
        /// </param>
        /// <param name="rotMatrixZ">
        /// Optional 3x3 rotation matrix around z-axis.
        /// </param>
        /// <param name="eulerAngles">
        /// Optional three-element vector containing three Euler angles of rotation in
        ///  degrees.
        /// </param>
        /// <remarks>
        ///  The function computes a decomposition of a projection matrix into a calibration and a rotation
        ///  matrix and the position of a camera.
        /// 
        ///  It optionally returns three rotation matrices, one for each axis, and three Euler angles that could
        ///  be used in OpenGL. Note, there is always more than one sequence of rotations about the three
        ///  principal axes that results in the same orientation of an object, e.g. see @cite Slabaugh . Returned
        ///  three rotation matrices and corresponding three Euler angles are only one of the possible solutions.
        /// 
        ///  The function is based on #RQDecomp3x3 .
        /// </remarks>
        public static void decomposeProjectionMatrix(Mat projMatrix, Mat cameraMatrix, Mat rotMatrix, Mat transVect, Mat rotMatrixX, Mat rotMatrixY)
        {
            projMatrix?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            rotMatrix?.ThrowIfDisposed();
            transVect?.ThrowIfDisposed();
            rotMatrixX?.ThrowIfDisposed();
            rotMatrixY?.ThrowIfDisposed();

            geometry_Geometry_decomposeProjectionMatrix_12(projMatrix._nativeObj, cameraMatrix._nativeObj, rotMatrix._nativeObj, transVect._nativeObj, rotMatrixX._nativeObj, rotMatrixY._nativeObj);

        }

        /// <summary>
        ///  Decomposes a projection matrix into a rotation matrix and a camera intrinsic matrix.
        /// </summary>
        /// <param name="projMatrix">
        /// 3x4 input projection matrix P.
        /// </param>
        /// <param name="cameraMatrix">
        /// Output 3x3 camera intrinsic matrix \f$\cameramatrix{A}\f$.
        /// </param>
        /// <param name="rotMatrix">
        /// Output 3x3 external rotation matrix R.
        /// </param>
        /// <param name="transVect">
        /// Output 4x1 vector representing the camera position in homogeneous coordinates.
        ///  To obtain the translation vector, use t = -rotMatrix * transVect[:3]
        /// </param>
        /// <param name="rotMatrixX">
        /// Optional 3x3 rotation matrix around x-axis.
        /// </param>
        /// <param name="rotMatrixY">
        /// Optional 3x3 rotation matrix around y-axis.
        /// </param>
        /// <param name="rotMatrixZ">
        /// Optional 3x3 rotation matrix around z-axis.
        /// </param>
        /// <param name="eulerAngles">
        /// Optional three-element vector containing three Euler angles of rotation in
        ///  degrees.
        /// </param>
        /// <remarks>
        ///  The function computes a decomposition of a projection matrix into a calibration and a rotation
        ///  matrix and the position of a camera.
        /// 
        ///  It optionally returns three rotation matrices, one for each axis, and three Euler angles that could
        ///  be used in OpenGL. Note, there is always more than one sequence of rotations about the three
        ///  principal axes that results in the same orientation of an object, e.g. see @cite Slabaugh . Returned
        ///  three rotation matrices and corresponding three Euler angles are only one of the possible solutions.
        /// 
        ///  The function is based on #RQDecomp3x3 .
        /// </remarks>
        public static void decomposeProjectionMatrix(Mat projMatrix, Mat cameraMatrix, Mat rotMatrix, Mat transVect, Mat rotMatrixX)
        {
            projMatrix?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            rotMatrix?.ThrowIfDisposed();
            transVect?.ThrowIfDisposed();
            rotMatrixX?.ThrowIfDisposed();

            geometry_Geometry_decomposeProjectionMatrix_13(projMatrix._nativeObj, cameraMatrix._nativeObj, rotMatrix._nativeObj, transVect._nativeObj, rotMatrixX._nativeObj);

        }

        /// <summary>
        ///  Decomposes a projection matrix into a rotation matrix and a camera intrinsic matrix.
        /// </summary>
        /// <param name="projMatrix">
        /// 3x4 input projection matrix P.
        /// </param>
        /// <param name="cameraMatrix">
        /// Output 3x3 camera intrinsic matrix \f$\cameramatrix{A}\f$.
        /// </param>
        /// <param name="rotMatrix">
        /// Output 3x3 external rotation matrix R.
        /// </param>
        /// <param name="transVect">
        /// Output 4x1 vector representing the camera position in homogeneous coordinates.
        ///  To obtain the translation vector, use t = -rotMatrix * transVect[:3]
        /// </param>
        /// <param name="rotMatrixX">
        /// Optional 3x3 rotation matrix around x-axis.
        /// </param>
        /// <param name="rotMatrixY">
        /// Optional 3x3 rotation matrix around y-axis.
        /// </param>
        /// <param name="rotMatrixZ">
        /// Optional 3x3 rotation matrix around z-axis.
        /// </param>
        /// <param name="eulerAngles">
        /// Optional three-element vector containing three Euler angles of rotation in
        ///  degrees.
        /// </param>
        /// <remarks>
        ///  The function computes a decomposition of a projection matrix into a calibration and a rotation
        ///  matrix and the position of a camera.
        /// 
        ///  It optionally returns three rotation matrices, one for each axis, and three Euler angles that could
        ///  be used in OpenGL. Note, there is always more than one sequence of rotations about the three
        ///  principal axes that results in the same orientation of an object, e.g. see @cite Slabaugh . Returned
        ///  three rotation matrices and corresponding three Euler angles are only one of the possible solutions.
        /// 
        ///  The function is based on #RQDecomp3x3 .
        /// </remarks>
        public static void decomposeProjectionMatrix(Mat projMatrix, Mat cameraMatrix, Mat rotMatrix, Mat transVect)
        {
            projMatrix?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            rotMatrix?.ThrowIfDisposed();
            transVect?.ThrowIfDisposed();

            geometry_Geometry_decomposeProjectionMatrix_14(projMatrix._nativeObj, cameraMatrix._nativeObj, rotMatrix._nativeObj, transVect._nativeObj);

        }

        //
        // C++:  void cv::matMulDeriv(Mat A, Mat B, Mat& dABdA, Mat& dABdB)
        //

        /// <summary>
        ///  Computes partial derivatives of the matrix product for each multiplied matrix.
        /// </summary>
        /// <param name="A">
        /// First multiplied matrix.
        /// </param>
        /// <param name="B">
        /// Second multiplied matrix.
        /// </param>
        /// <param name="dABdA">
        /// First output derivative matrix d(A\*B)/dA of size
        ///  \f$\texttt{A.rows*B.cols} \times {A.rows*A.cols}\f$ .
        /// </param>
        /// <param name="dABdB">
        /// Second output derivative matrix d(A\*B)/dB of size
        ///  \f$\texttt{A.rows*B.cols} \times {B.rows*B.cols}\f$ .
        /// </param>
        /// <remarks>
        ///  The function computes partial derivatives of the elements of the matrix product \f$A*B\f$ with regard to
        ///  the elements of each of the two input matrices. The function is used to compute the Jacobian
        ///  matrices in #stereoCalibrate but can also be used in any other similar optimization function.
        /// </remarks>
        public static void matMulDeriv(Mat A, Mat B, Mat dABdA, Mat dABdB)
        {
            A?.ThrowIfDisposed();
            B?.ThrowIfDisposed();
            dABdA?.ThrowIfDisposed();
            dABdB?.ThrowIfDisposed();

            geometry_Geometry_matMulDeriv_10(A._nativeObj, B._nativeObj, dABdA._nativeObj, dABdB._nativeObj);

        }

        //
        // C++:  void cv::composeRT(Mat rvec1, Mat tvec1, Mat rvec2, Mat tvec2, Mat& rvec3, Mat& tvec3, Mat& dr3dr1 = Mat(), Mat& dr3dt1 = Mat(), Mat& dr3dr2 = Mat(), Mat& dr3dt2 = Mat(), Mat& dt3dr1 = Mat(), Mat& dt3dt1 = Mat(), Mat& dt3dr2 = Mat(), Mat& dt3dt2 = Mat())
        //

        /// <summary>
        ///  Combines two rotation-and-shift transformations.
        /// </summary>
        /// <param name="rvec1">
        /// First rotation vector.
        /// </param>
        /// <param name="tvec1">
        /// First translation vector.
        /// </param>
        /// <param name="rvec2">
        /// Second rotation vector.
        /// </param>
        /// <param name="tvec2">
        /// Second translation vector.
        /// </param>
        /// <param name="rvec3">
        /// Output rotation vector of the superposition.
        /// </param>
        /// <param name="tvec3">
        /// Output translation vector of the superposition.
        /// </param>
        /// <param name="dr3dr1">
        /// Optional output derivative of rvec3 with regard to rvec1
        /// </param>
        /// <param name="dr3dt1">
        /// Optional output derivative of rvec3 with regard to tvec1
        /// </param>
        /// <param name="dr3dr2">
        /// Optional output derivative of rvec3 with regard to rvec2
        /// </param>
        /// <param name="dr3dt2">
        /// Optional output derivative of rvec3 with regard to tvec2
        /// </param>
        /// <param name="dt3dr1">
        /// Optional output derivative of tvec3 with regard to rvec1
        /// </param>
        /// <param name="dt3dt1">
        /// Optional output derivative of tvec3 with regard to tvec1
        /// </param>
        /// <param name="dt3dr2">
        /// Optional output derivative of tvec3 with regard to rvec2
        /// </param>
        /// <param name="dt3dt2">
        /// Optional output derivative of tvec3 with regard to tvec2
        /// </param>
        /// <remarks>
        ///  The functions compute:
        /// 
        ///  \f[\begin{array}{l} \texttt{rvec3} =  \mathrm{rodrigues} ^{-1} \left ( \mathrm{rodrigues} ( \texttt{rvec2} )  \cdot \mathrm{rodrigues} ( \texttt{rvec1} ) \right )  \\ \texttt{tvec3} =  \mathrm{rodrigues} ( \texttt{rvec2} )  \cdot \texttt{tvec1} +  \texttt{tvec2} \end{array} ,\f]
        /// 
        ///  where \f$\mathrm{rodrigues}\f$ denotes a rotation vector to a rotation matrix transformation, and
        ///  \f$\mathrm{rodrigues}^{-1}\f$ denotes the inverse transformation. See #Rodrigues for details.
        /// 
        ///  Also, the functions can compute the derivatives of the output vectors with regards to the input
        ///  vectors (see #matMulDeriv ). The functions are used inside #stereoCalibrate but can also be used in
        ///  your own code where Levenberg-Marquardt or another gradient-based solver is used to optimize a
        ///  function that contains a matrix multiplication.
        /// </remarks>
        public static void composeRT(Mat rvec1, Mat tvec1, Mat rvec2, Mat tvec2, Mat rvec3, Mat tvec3, Mat dr3dr1, Mat dr3dt1, Mat dr3dr2, Mat dr3dt2, Mat dt3dr1, Mat dt3dt1, Mat dt3dr2, Mat dt3dt2)
        {
            rvec1?.ThrowIfDisposed();
            tvec1?.ThrowIfDisposed();
            rvec2?.ThrowIfDisposed();
            tvec2?.ThrowIfDisposed();
            rvec3?.ThrowIfDisposed();
            tvec3?.ThrowIfDisposed();
            dr3dr1?.ThrowIfDisposed();
            dr3dt1?.ThrowIfDisposed();
            dr3dr2?.ThrowIfDisposed();
            dr3dt2?.ThrowIfDisposed();
            dt3dr1?.ThrowIfDisposed();
            dt3dt1?.ThrowIfDisposed();
            dt3dr2?.ThrowIfDisposed();
            dt3dt2?.ThrowIfDisposed();

            geometry_Geometry_composeRT_10(rvec1._nativeObj, tvec1._nativeObj, rvec2._nativeObj, tvec2._nativeObj, rvec3._nativeObj, tvec3._nativeObj, dr3dr1._nativeObj, dr3dt1._nativeObj, dr3dr2._nativeObj, dr3dt2._nativeObj, dt3dr1._nativeObj, dt3dt1._nativeObj, dt3dr2._nativeObj, dt3dt2._nativeObj);

        }

        /// <summary>
        ///  Combines two rotation-and-shift transformations.
        /// </summary>
        /// <param name="rvec1">
        /// First rotation vector.
        /// </param>
        /// <param name="tvec1">
        /// First translation vector.
        /// </param>
        /// <param name="rvec2">
        /// Second rotation vector.
        /// </param>
        /// <param name="tvec2">
        /// Second translation vector.
        /// </param>
        /// <param name="rvec3">
        /// Output rotation vector of the superposition.
        /// </param>
        /// <param name="tvec3">
        /// Output translation vector of the superposition.
        /// </param>
        /// <param name="dr3dr1">
        /// Optional output derivative of rvec3 with regard to rvec1
        /// </param>
        /// <param name="dr3dt1">
        /// Optional output derivative of rvec3 with regard to tvec1
        /// </param>
        /// <param name="dr3dr2">
        /// Optional output derivative of rvec3 with regard to rvec2
        /// </param>
        /// <param name="dr3dt2">
        /// Optional output derivative of rvec3 with regard to tvec2
        /// </param>
        /// <param name="dt3dr1">
        /// Optional output derivative of tvec3 with regard to rvec1
        /// </param>
        /// <param name="dt3dt1">
        /// Optional output derivative of tvec3 with regard to tvec1
        /// </param>
        /// <param name="dt3dr2">
        /// Optional output derivative of tvec3 with regard to rvec2
        /// </param>
        /// <param name="dt3dt2">
        /// Optional output derivative of tvec3 with regard to tvec2
        /// </param>
        /// <remarks>
        ///  The functions compute:
        /// 
        ///  \f[\begin{array}{l} \texttt{rvec3} =  \mathrm{rodrigues} ^{-1} \left ( \mathrm{rodrigues} ( \texttt{rvec2} )  \cdot \mathrm{rodrigues} ( \texttt{rvec1} ) \right )  \\ \texttt{tvec3} =  \mathrm{rodrigues} ( \texttt{rvec2} )  \cdot \texttt{tvec1} +  \texttt{tvec2} \end{array} ,\f]
        /// 
        ///  where \f$\mathrm{rodrigues}\f$ denotes a rotation vector to a rotation matrix transformation, and
        ///  \f$\mathrm{rodrigues}^{-1}\f$ denotes the inverse transformation. See #Rodrigues for details.
        /// 
        ///  Also, the functions can compute the derivatives of the output vectors with regards to the input
        ///  vectors (see #matMulDeriv ). The functions are used inside #stereoCalibrate but can also be used in
        ///  your own code where Levenberg-Marquardt or another gradient-based solver is used to optimize a
        ///  function that contains a matrix multiplication.
        /// </remarks>
        public static void composeRT(Mat rvec1, Mat tvec1, Mat rvec2, Mat tvec2, Mat rvec3, Mat tvec3, Mat dr3dr1, Mat dr3dt1, Mat dr3dr2, Mat dr3dt2, Mat dt3dr1, Mat dt3dt1, Mat dt3dr2)
        {
            rvec1?.ThrowIfDisposed();
            tvec1?.ThrowIfDisposed();
            rvec2?.ThrowIfDisposed();
            tvec2?.ThrowIfDisposed();
            rvec3?.ThrowIfDisposed();
            tvec3?.ThrowIfDisposed();
            dr3dr1?.ThrowIfDisposed();
            dr3dt1?.ThrowIfDisposed();
            dr3dr2?.ThrowIfDisposed();
            dr3dt2?.ThrowIfDisposed();
            dt3dr1?.ThrowIfDisposed();
            dt3dt1?.ThrowIfDisposed();
            dt3dr2?.ThrowIfDisposed();

            geometry_Geometry_composeRT_11(rvec1._nativeObj, tvec1._nativeObj, rvec2._nativeObj, tvec2._nativeObj, rvec3._nativeObj, tvec3._nativeObj, dr3dr1._nativeObj, dr3dt1._nativeObj, dr3dr2._nativeObj, dr3dt2._nativeObj, dt3dr1._nativeObj, dt3dt1._nativeObj, dt3dr2._nativeObj);

        }

        /// <summary>
        ///  Combines two rotation-and-shift transformations.
        /// </summary>
        /// <param name="rvec1">
        /// First rotation vector.
        /// </param>
        /// <param name="tvec1">
        /// First translation vector.
        /// </param>
        /// <param name="rvec2">
        /// Second rotation vector.
        /// </param>
        /// <param name="tvec2">
        /// Second translation vector.
        /// </param>
        /// <param name="rvec3">
        /// Output rotation vector of the superposition.
        /// </param>
        /// <param name="tvec3">
        /// Output translation vector of the superposition.
        /// </param>
        /// <param name="dr3dr1">
        /// Optional output derivative of rvec3 with regard to rvec1
        /// </param>
        /// <param name="dr3dt1">
        /// Optional output derivative of rvec3 with regard to tvec1
        /// </param>
        /// <param name="dr3dr2">
        /// Optional output derivative of rvec3 with regard to rvec2
        /// </param>
        /// <param name="dr3dt2">
        /// Optional output derivative of rvec3 with regard to tvec2
        /// </param>
        /// <param name="dt3dr1">
        /// Optional output derivative of tvec3 with regard to rvec1
        /// </param>
        /// <param name="dt3dt1">
        /// Optional output derivative of tvec3 with regard to tvec1
        /// </param>
        /// <param name="dt3dr2">
        /// Optional output derivative of tvec3 with regard to rvec2
        /// </param>
        /// <param name="dt3dt2">
        /// Optional output derivative of tvec3 with regard to tvec2
        /// </param>
        /// <remarks>
        ///  The functions compute:
        /// 
        ///  \f[\begin{array}{l} \texttt{rvec3} =  \mathrm{rodrigues} ^{-1} \left ( \mathrm{rodrigues} ( \texttt{rvec2} )  \cdot \mathrm{rodrigues} ( \texttt{rvec1} ) \right )  \\ \texttt{tvec3} =  \mathrm{rodrigues} ( \texttt{rvec2} )  \cdot \texttt{tvec1} +  \texttt{tvec2} \end{array} ,\f]
        /// 
        ///  where \f$\mathrm{rodrigues}\f$ denotes a rotation vector to a rotation matrix transformation, and
        ///  \f$\mathrm{rodrigues}^{-1}\f$ denotes the inverse transformation. See #Rodrigues for details.
        /// 
        ///  Also, the functions can compute the derivatives of the output vectors with regards to the input
        ///  vectors (see #matMulDeriv ). The functions are used inside #stereoCalibrate but can also be used in
        ///  your own code where Levenberg-Marquardt or another gradient-based solver is used to optimize a
        ///  function that contains a matrix multiplication.
        /// </remarks>
        public static void composeRT(Mat rvec1, Mat tvec1, Mat rvec2, Mat tvec2, Mat rvec3, Mat tvec3, Mat dr3dr1, Mat dr3dt1, Mat dr3dr2, Mat dr3dt2, Mat dt3dr1, Mat dt3dt1)
        {
            rvec1?.ThrowIfDisposed();
            tvec1?.ThrowIfDisposed();
            rvec2?.ThrowIfDisposed();
            tvec2?.ThrowIfDisposed();
            rvec3?.ThrowIfDisposed();
            tvec3?.ThrowIfDisposed();
            dr3dr1?.ThrowIfDisposed();
            dr3dt1?.ThrowIfDisposed();
            dr3dr2?.ThrowIfDisposed();
            dr3dt2?.ThrowIfDisposed();
            dt3dr1?.ThrowIfDisposed();
            dt3dt1?.ThrowIfDisposed();

            geometry_Geometry_composeRT_12(rvec1._nativeObj, tvec1._nativeObj, rvec2._nativeObj, tvec2._nativeObj, rvec3._nativeObj, tvec3._nativeObj, dr3dr1._nativeObj, dr3dt1._nativeObj, dr3dr2._nativeObj, dr3dt2._nativeObj, dt3dr1._nativeObj, dt3dt1._nativeObj);

        }

        /// <summary>
        ///  Combines two rotation-and-shift transformations.
        /// </summary>
        /// <param name="rvec1">
        /// First rotation vector.
        /// </param>
        /// <param name="tvec1">
        /// First translation vector.
        /// </param>
        /// <param name="rvec2">
        /// Second rotation vector.
        /// </param>
        /// <param name="tvec2">
        /// Second translation vector.
        /// </param>
        /// <param name="rvec3">
        /// Output rotation vector of the superposition.
        /// </param>
        /// <param name="tvec3">
        /// Output translation vector of the superposition.
        /// </param>
        /// <param name="dr3dr1">
        /// Optional output derivative of rvec3 with regard to rvec1
        /// </param>
        /// <param name="dr3dt1">
        /// Optional output derivative of rvec3 with regard to tvec1
        /// </param>
        /// <param name="dr3dr2">
        /// Optional output derivative of rvec3 with regard to rvec2
        /// </param>
        /// <param name="dr3dt2">
        /// Optional output derivative of rvec3 with regard to tvec2
        /// </param>
        /// <param name="dt3dr1">
        /// Optional output derivative of tvec3 with regard to rvec1
        /// </param>
        /// <param name="dt3dt1">
        /// Optional output derivative of tvec3 with regard to tvec1
        /// </param>
        /// <param name="dt3dr2">
        /// Optional output derivative of tvec3 with regard to rvec2
        /// </param>
        /// <param name="dt3dt2">
        /// Optional output derivative of tvec3 with regard to tvec2
        /// </param>
        /// <remarks>
        ///  The functions compute:
        /// 
        ///  \f[\begin{array}{l} \texttt{rvec3} =  \mathrm{rodrigues} ^{-1} \left ( \mathrm{rodrigues} ( \texttt{rvec2} )  \cdot \mathrm{rodrigues} ( \texttt{rvec1} ) \right )  \\ \texttt{tvec3} =  \mathrm{rodrigues} ( \texttt{rvec2} )  \cdot \texttt{tvec1} +  \texttt{tvec2} \end{array} ,\f]
        /// 
        ///  where \f$\mathrm{rodrigues}\f$ denotes a rotation vector to a rotation matrix transformation, and
        ///  \f$\mathrm{rodrigues}^{-1}\f$ denotes the inverse transformation. See #Rodrigues for details.
        /// 
        ///  Also, the functions can compute the derivatives of the output vectors with regards to the input
        ///  vectors (see #matMulDeriv ). The functions are used inside #stereoCalibrate but can also be used in
        ///  your own code where Levenberg-Marquardt or another gradient-based solver is used to optimize a
        ///  function that contains a matrix multiplication.
        /// </remarks>
        public static void composeRT(Mat rvec1, Mat tvec1, Mat rvec2, Mat tvec2, Mat rvec3, Mat tvec3, Mat dr3dr1, Mat dr3dt1, Mat dr3dr2, Mat dr3dt2, Mat dt3dr1)
        {
            rvec1?.ThrowIfDisposed();
            tvec1?.ThrowIfDisposed();
            rvec2?.ThrowIfDisposed();
            tvec2?.ThrowIfDisposed();
            rvec3?.ThrowIfDisposed();
            tvec3?.ThrowIfDisposed();
            dr3dr1?.ThrowIfDisposed();
            dr3dt1?.ThrowIfDisposed();
            dr3dr2?.ThrowIfDisposed();
            dr3dt2?.ThrowIfDisposed();
            dt3dr1?.ThrowIfDisposed();

            geometry_Geometry_composeRT_13(rvec1._nativeObj, tvec1._nativeObj, rvec2._nativeObj, tvec2._nativeObj, rvec3._nativeObj, tvec3._nativeObj, dr3dr1._nativeObj, dr3dt1._nativeObj, dr3dr2._nativeObj, dr3dt2._nativeObj, dt3dr1._nativeObj);

        }

        /// <summary>
        ///  Combines two rotation-and-shift transformations.
        /// </summary>
        /// <param name="rvec1">
        /// First rotation vector.
        /// </param>
        /// <param name="tvec1">
        /// First translation vector.
        /// </param>
        /// <param name="rvec2">
        /// Second rotation vector.
        /// </param>
        /// <param name="tvec2">
        /// Second translation vector.
        /// </param>
        /// <param name="rvec3">
        /// Output rotation vector of the superposition.
        /// </param>
        /// <param name="tvec3">
        /// Output translation vector of the superposition.
        /// </param>
        /// <param name="dr3dr1">
        /// Optional output derivative of rvec3 with regard to rvec1
        /// </param>
        /// <param name="dr3dt1">
        /// Optional output derivative of rvec3 with regard to tvec1
        /// </param>
        /// <param name="dr3dr2">
        /// Optional output derivative of rvec3 with regard to rvec2
        /// </param>
        /// <param name="dr3dt2">
        /// Optional output derivative of rvec3 with regard to tvec2
        /// </param>
        /// <param name="dt3dr1">
        /// Optional output derivative of tvec3 with regard to rvec1
        /// </param>
        /// <param name="dt3dt1">
        /// Optional output derivative of tvec3 with regard to tvec1
        /// </param>
        /// <param name="dt3dr2">
        /// Optional output derivative of tvec3 with regard to rvec2
        /// </param>
        /// <param name="dt3dt2">
        /// Optional output derivative of tvec3 with regard to tvec2
        /// </param>
        /// <remarks>
        ///  The functions compute:
        /// 
        ///  \f[\begin{array}{l} \texttt{rvec3} =  \mathrm{rodrigues} ^{-1} \left ( \mathrm{rodrigues} ( \texttt{rvec2} )  \cdot \mathrm{rodrigues} ( \texttt{rvec1} ) \right )  \\ \texttt{tvec3} =  \mathrm{rodrigues} ( \texttt{rvec2} )  \cdot \texttt{tvec1} +  \texttt{tvec2} \end{array} ,\f]
        /// 
        ///  where \f$\mathrm{rodrigues}\f$ denotes a rotation vector to a rotation matrix transformation, and
        ///  \f$\mathrm{rodrigues}^{-1}\f$ denotes the inverse transformation. See #Rodrigues for details.
        /// 
        ///  Also, the functions can compute the derivatives of the output vectors with regards to the input
        ///  vectors (see #matMulDeriv ). The functions are used inside #stereoCalibrate but can also be used in
        ///  your own code where Levenberg-Marquardt or another gradient-based solver is used to optimize a
        ///  function that contains a matrix multiplication.
        /// </remarks>
        public static void composeRT(Mat rvec1, Mat tvec1, Mat rvec2, Mat tvec2, Mat rvec3, Mat tvec3, Mat dr3dr1, Mat dr3dt1, Mat dr3dr2, Mat dr3dt2)
        {
            rvec1?.ThrowIfDisposed();
            tvec1?.ThrowIfDisposed();
            rvec2?.ThrowIfDisposed();
            tvec2?.ThrowIfDisposed();
            rvec3?.ThrowIfDisposed();
            tvec3?.ThrowIfDisposed();
            dr3dr1?.ThrowIfDisposed();
            dr3dt1?.ThrowIfDisposed();
            dr3dr2?.ThrowIfDisposed();
            dr3dt2?.ThrowIfDisposed();

            geometry_Geometry_composeRT_14(rvec1._nativeObj, tvec1._nativeObj, rvec2._nativeObj, tvec2._nativeObj, rvec3._nativeObj, tvec3._nativeObj, dr3dr1._nativeObj, dr3dt1._nativeObj, dr3dr2._nativeObj, dr3dt2._nativeObj);

        }

        /// <summary>
        ///  Combines two rotation-and-shift transformations.
        /// </summary>
        /// <param name="rvec1">
        /// First rotation vector.
        /// </param>
        /// <param name="tvec1">
        /// First translation vector.
        /// </param>
        /// <param name="rvec2">
        /// Second rotation vector.
        /// </param>
        /// <param name="tvec2">
        /// Second translation vector.
        /// </param>
        /// <param name="rvec3">
        /// Output rotation vector of the superposition.
        /// </param>
        /// <param name="tvec3">
        /// Output translation vector of the superposition.
        /// </param>
        /// <param name="dr3dr1">
        /// Optional output derivative of rvec3 with regard to rvec1
        /// </param>
        /// <param name="dr3dt1">
        /// Optional output derivative of rvec3 with regard to tvec1
        /// </param>
        /// <param name="dr3dr2">
        /// Optional output derivative of rvec3 with regard to rvec2
        /// </param>
        /// <param name="dr3dt2">
        /// Optional output derivative of rvec3 with regard to tvec2
        /// </param>
        /// <param name="dt3dr1">
        /// Optional output derivative of tvec3 with regard to rvec1
        /// </param>
        /// <param name="dt3dt1">
        /// Optional output derivative of tvec3 with regard to tvec1
        /// </param>
        /// <param name="dt3dr2">
        /// Optional output derivative of tvec3 with regard to rvec2
        /// </param>
        /// <param name="dt3dt2">
        /// Optional output derivative of tvec3 with regard to tvec2
        /// </param>
        /// <remarks>
        ///  The functions compute:
        /// 
        ///  \f[\begin{array}{l} \texttt{rvec3} =  \mathrm{rodrigues} ^{-1} \left ( \mathrm{rodrigues} ( \texttt{rvec2} )  \cdot \mathrm{rodrigues} ( \texttt{rvec1} ) \right )  \\ \texttt{tvec3} =  \mathrm{rodrigues} ( \texttt{rvec2} )  \cdot \texttt{tvec1} +  \texttt{tvec2} \end{array} ,\f]
        /// 
        ///  where \f$\mathrm{rodrigues}\f$ denotes a rotation vector to a rotation matrix transformation, and
        ///  \f$\mathrm{rodrigues}^{-1}\f$ denotes the inverse transformation. See #Rodrigues for details.
        /// 
        ///  Also, the functions can compute the derivatives of the output vectors with regards to the input
        ///  vectors (see #matMulDeriv ). The functions are used inside #stereoCalibrate but can also be used in
        ///  your own code where Levenberg-Marquardt or another gradient-based solver is used to optimize a
        ///  function that contains a matrix multiplication.
        /// </remarks>
        public static void composeRT(Mat rvec1, Mat tvec1, Mat rvec2, Mat tvec2, Mat rvec3, Mat tvec3, Mat dr3dr1, Mat dr3dt1, Mat dr3dr2)
        {
            rvec1?.ThrowIfDisposed();
            tvec1?.ThrowIfDisposed();
            rvec2?.ThrowIfDisposed();
            tvec2?.ThrowIfDisposed();
            rvec3?.ThrowIfDisposed();
            tvec3?.ThrowIfDisposed();
            dr3dr1?.ThrowIfDisposed();
            dr3dt1?.ThrowIfDisposed();
            dr3dr2?.ThrowIfDisposed();

            geometry_Geometry_composeRT_15(rvec1._nativeObj, tvec1._nativeObj, rvec2._nativeObj, tvec2._nativeObj, rvec3._nativeObj, tvec3._nativeObj, dr3dr1._nativeObj, dr3dt1._nativeObj, dr3dr2._nativeObj);

        }

        /// <summary>
        ///  Combines two rotation-and-shift transformations.
        /// </summary>
        /// <param name="rvec1">
        /// First rotation vector.
        /// </param>
        /// <param name="tvec1">
        /// First translation vector.
        /// </param>
        /// <param name="rvec2">
        /// Second rotation vector.
        /// </param>
        /// <param name="tvec2">
        /// Second translation vector.
        /// </param>
        /// <param name="rvec3">
        /// Output rotation vector of the superposition.
        /// </param>
        /// <param name="tvec3">
        /// Output translation vector of the superposition.
        /// </param>
        /// <param name="dr3dr1">
        /// Optional output derivative of rvec3 with regard to rvec1
        /// </param>
        /// <param name="dr3dt1">
        /// Optional output derivative of rvec3 with regard to tvec1
        /// </param>
        /// <param name="dr3dr2">
        /// Optional output derivative of rvec3 with regard to rvec2
        /// </param>
        /// <param name="dr3dt2">
        /// Optional output derivative of rvec3 with regard to tvec2
        /// </param>
        /// <param name="dt3dr1">
        /// Optional output derivative of tvec3 with regard to rvec1
        /// </param>
        /// <param name="dt3dt1">
        /// Optional output derivative of tvec3 with regard to tvec1
        /// </param>
        /// <param name="dt3dr2">
        /// Optional output derivative of tvec3 with regard to rvec2
        /// </param>
        /// <param name="dt3dt2">
        /// Optional output derivative of tvec3 with regard to tvec2
        /// </param>
        /// <remarks>
        ///  The functions compute:
        /// 
        ///  \f[\begin{array}{l} \texttt{rvec3} =  \mathrm{rodrigues} ^{-1} \left ( \mathrm{rodrigues} ( \texttt{rvec2} )  \cdot \mathrm{rodrigues} ( \texttt{rvec1} ) \right )  \\ \texttt{tvec3} =  \mathrm{rodrigues} ( \texttt{rvec2} )  \cdot \texttt{tvec1} +  \texttt{tvec2} \end{array} ,\f]
        /// 
        ///  where \f$\mathrm{rodrigues}\f$ denotes a rotation vector to a rotation matrix transformation, and
        ///  \f$\mathrm{rodrigues}^{-1}\f$ denotes the inverse transformation. See #Rodrigues for details.
        /// 
        ///  Also, the functions can compute the derivatives of the output vectors with regards to the input
        ///  vectors (see #matMulDeriv ). The functions are used inside #stereoCalibrate but can also be used in
        ///  your own code where Levenberg-Marquardt or another gradient-based solver is used to optimize a
        ///  function that contains a matrix multiplication.
        /// </remarks>
        public static void composeRT(Mat rvec1, Mat tvec1, Mat rvec2, Mat tvec2, Mat rvec3, Mat tvec3, Mat dr3dr1, Mat dr3dt1)
        {
            rvec1?.ThrowIfDisposed();
            tvec1?.ThrowIfDisposed();
            rvec2?.ThrowIfDisposed();
            tvec2?.ThrowIfDisposed();
            rvec3?.ThrowIfDisposed();
            tvec3?.ThrowIfDisposed();
            dr3dr1?.ThrowIfDisposed();
            dr3dt1?.ThrowIfDisposed();

            geometry_Geometry_composeRT_16(rvec1._nativeObj, tvec1._nativeObj, rvec2._nativeObj, tvec2._nativeObj, rvec3._nativeObj, tvec3._nativeObj, dr3dr1._nativeObj, dr3dt1._nativeObj);

        }

        /// <summary>
        ///  Combines two rotation-and-shift transformations.
        /// </summary>
        /// <param name="rvec1">
        /// First rotation vector.
        /// </param>
        /// <param name="tvec1">
        /// First translation vector.
        /// </param>
        /// <param name="rvec2">
        /// Second rotation vector.
        /// </param>
        /// <param name="tvec2">
        /// Second translation vector.
        /// </param>
        /// <param name="rvec3">
        /// Output rotation vector of the superposition.
        /// </param>
        /// <param name="tvec3">
        /// Output translation vector of the superposition.
        /// </param>
        /// <param name="dr3dr1">
        /// Optional output derivative of rvec3 with regard to rvec1
        /// </param>
        /// <param name="dr3dt1">
        /// Optional output derivative of rvec3 with regard to tvec1
        /// </param>
        /// <param name="dr3dr2">
        /// Optional output derivative of rvec3 with regard to rvec2
        /// </param>
        /// <param name="dr3dt2">
        /// Optional output derivative of rvec3 with regard to tvec2
        /// </param>
        /// <param name="dt3dr1">
        /// Optional output derivative of tvec3 with regard to rvec1
        /// </param>
        /// <param name="dt3dt1">
        /// Optional output derivative of tvec3 with regard to tvec1
        /// </param>
        /// <param name="dt3dr2">
        /// Optional output derivative of tvec3 with regard to rvec2
        /// </param>
        /// <param name="dt3dt2">
        /// Optional output derivative of tvec3 with regard to tvec2
        /// </param>
        /// <remarks>
        ///  The functions compute:
        /// 
        ///  \f[\begin{array}{l} \texttt{rvec3} =  \mathrm{rodrigues} ^{-1} \left ( \mathrm{rodrigues} ( \texttt{rvec2} )  \cdot \mathrm{rodrigues} ( \texttt{rvec1} ) \right )  \\ \texttt{tvec3} =  \mathrm{rodrigues} ( \texttt{rvec2} )  \cdot \texttt{tvec1} +  \texttt{tvec2} \end{array} ,\f]
        /// 
        ///  where \f$\mathrm{rodrigues}\f$ denotes a rotation vector to a rotation matrix transformation, and
        ///  \f$\mathrm{rodrigues}^{-1}\f$ denotes the inverse transformation. See #Rodrigues for details.
        /// 
        ///  Also, the functions can compute the derivatives of the output vectors with regards to the input
        ///  vectors (see #matMulDeriv ). The functions are used inside #stereoCalibrate but can also be used in
        ///  your own code where Levenberg-Marquardt or another gradient-based solver is used to optimize a
        ///  function that contains a matrix multiplication.
        /// </remarks>
        public static void composeRT(Mat rvec1, Mat tvec1, Mat rvec2, Mat tvec2, Mat rvec3, Mat tvec3, Mat dr3dr1)
        {
            rvec1?.ThrowIfDisposed();
            tvec1?.ThrowIfDisposed();
            rvec2?.ThrowIfDisposed();
            tvec2?.ThrowIfDisposed();
            rvec3?.ThrowIfDisposed();
            tvec3?.ThrowIfDisposed();
            dr3dr1?.ThrowIfDisposed();

            geometry_Geometry_composeRT_17(rvec1._nativeObj, tvec1._nativeObj, rvec2._nativeObj, tvec2._nativeObj, rvec3._nativeObj, tvec3._nativeObj, dr3dr1._nativeObj);

        }

        /// <summary>
        ///  Combines two rotation-and-shift transformations.
        /// </summary>
        /// <param name="rvec1">
        /// First rotation vector.
        /// </param>
        /// <param name="tvec1">
        /// First translation vector.
        /// </param>
        /// <param name="rvec2">
        /// Second rotation vector.
        /// </param>
        /// <param name="tvec2">
        /// Second translation vector.
        /// </param>
        /// <param name="rvec3">
        /// Output rotation vector of the superposition.
        /// </param>
        /// <param name="tvec3">
        /// Output translation vector of the superposition.
        /// </param>
        /// <param name="dr3dr1">
        /// Optional output derivative of rvec3 with regard to rvec1
        /// </param>
        /// <param name="dr3dt1">
        /// Optional output derivative of rvec3 with regard to tvec1
        /// </param>
        /// <param name="dr3dr2">
        /// Optional output derivative of rvec3 with regard to rvec2
        /// </param>
        /// <param name="dr3dt2">
        /// Optional output derivative of rvec3 with regard to tvec2
        /// </param>
        /// <param name="dt3dr1">
        /// Optional output derivative of tvec3 with regard to rvec1
        /// </param>
        /// <param name="dt3dt1">
        /// Optional output derivative of tvec3 with regard to tvec1
        /// </param>
        /// <param name="dt3dr2">
        /// Optional output derivative of tvec3 with regard to rvec2
        /// </param>
        /// <param name="dt3dt2">
        /// Optional output derivative of tvec3 with regard to tvec2
        /// </param>
        /// <remarks>
        ///  The functions compute:
        /// 
        ///  \f[\begin{array}{l} \texttt{rvec3} =  \mathrm{rodrigues} ^{-1} \left ( \mathrm{rodrigues} ( \texttt{rvec2} )  \cdot \mathrm{rodrigues} ( \texttt{rvec1} ) \right )  \\ \texttt{tvec3} =  \mathrm{rodrigues} ( \texttt{rvec2} )  \cdot \texttt{tvec1} +  \texttt{tvec2} \end{array} ,\f]
        /// 
        ///  where \f$\mathrm{rodrigues}\f$ denotes a rotation vector to a rotation matrix transformation, and
        ///  \f$\mathrm{rodrigues}^{-1}\f$ denotes the inverse transformation. See #Rodrigues for details.
        /// 
        ///  Also, the functions can compute the derivatives of the output vectors with regards to the input
        ///  vectors (see #matMulDeriv ). The functions are used inside #stereoCalibrate but can also be used in
        ///  your own code where Levenberg-Marquardt or another gradient-based solver is used to optimize a
        ///  function that contains a matrix multiplication.
        /// </remarks>
        public static void composeRT(Mat rvec1, Mat tvec1, Mat rvec2, Mat tvec2, Mat rvec3, Mat tvec3)
        {
            rvec1?.ThrowIfDisposed();
            tvec1?.ThrowIfDisposed();
            rvec2?.ThrowIfDisposed();
            tvec2?.ThrowIfDisposed();
            rvec3?.ThrowIfDisposed();
            tvec3?.ThrowIfDisposed();

            geometry_Geometry_composeRT_18(rvec1._nativeObj, tvec1._nativeObj, rvec2._nativeObj, tvec2._nativeObj, rvec3._nativeObj, tvec3._nativeObj);

        }

        //
        // C++:  void cv::projectPoints(vector_Point3f objectPoints, Mat rvec, Mat tvec, Mat cameraMatrix, vector_double distCoeffs, vector_Point2f& imagePoints, Mat& jacobian = Mat(), double aspectRatio = 0)
        //

        /// <summary>
        ///  Projects 3D points to an image plane.
        /// </summary>
        /// <remarks>
        ///  The function computes the 2D projections of 3D points to the image plane, given intrinsic and
        ///  extrinsic camera parameters. Optionally, the function computes Jacobians -matrices of partial
        ///  derivatives of image points coordinates (as functions of all the input parameters) with respect to
        ///  the particular parameters, intrinsic and/or extrinsic. The Jacobians are used during the global
        ///  optimization in @ref calibrateCamera, @ref solvePnP, and @ref stereoCalibrate. The function itself
        ///  can also be used to compute a re-projection error, given the current intrinsic and extrinsic
        ///  parameters.
        /// 
        ///  @note **Coordinate Systems:**
        ///  - **Input (`objectPoints`)**: 3D points in the **world coordinate frame**.
        ///  - **Output (`imagePoints`)**: 2D projections in **pixel coordinates** of the image plane, with distortion applied.
        ///    The coordinates \f$(u, v)\f$ are measured in pixels from the top-left corner of the image.
        /// 
        ///  The transformation chain is: World coordinates → Camera coordinates (via rvec/tvec) → Normalized camera coordinates
        ///  → Distortion applied → Pixel coordinates (via cameraMatrix).
        /// </remarks>
        /// <param name="objectPoints">
        /// Array of object points expressed wrt. the world coordinate frame. A 3xN/Nx3
        ///  1-channel or 1xN/Nx1 3-channel (or vector&lt;Point3f&gt; ), where N is the number of points in the view.
        /// </param>
        /// <param name="rvec">
        /// The rotation vector (@ref Rodrigues) that, together with tvec, performs a change of
        ///  basis from world to camera coordinate system, see @ref calibrateCamera for details.
        /// </param>
        /// <param name="tvec">
        /// The translation vector, see parameter description above.
        /// </param>
        /// <param name="cameraMatrix">
        /// Camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients
        ///  \f$\distcoeffs\f$ . If the vector is empty, the zero distortion coefficients are assumed.
        /// </param>
        /// <param name="imagePoints">
        /// Output array of image points in **pixel coordinates**, 1xN/Nx1 2-channel, or
        ///  vector&lt;Point2f&gt; .
        /// </param>
        /// <param name="jacobian">
        /// Optional output 2Nx(10+&lt;numDistCoeffs&gt;) jacobian matrix of derivatives of image
        ///  points with respect to components of the rotation vector, translation vector, focal lengths,
        ///  coordinates of the principal point and the distortion coefficients. In the old interface different
        ///  components of the jacobian are returned via different output parameters.
        /// </param>
        /// <param name="aspectRatio">
        /// Optional "fixed aspect ratio" parameter. If the parameter is not 0, the
        ///  function assumes that the aspect ratio (\f$f_x / f_y\f$) is fixed and correspondingly adjusts the
        ///  jacobian matrix.
        /// </param>
        /// <remarks>
        ///  @note By setting rvec = tvec = \f$[0, 0, 0]\f$, or by setting cameraMatrix to a 3x3 identity matrix,
        ///  or by passing zero distortion coefficients, one can get various useful partial cases of the
        ///  function. This means, one can compute the distorted coordinates for a sparse set of points or apply
        ///  a perspective transformation (and also compute the derivatives) in the ideal zero-distortion setup.
        /// </remarks>
        public static void projectPoints(MatOfPoint3f objectPoints, Mat rvec, Mat tvec, Mat cameraMatrix, MatOfDouble distCoeffs, MatOfPoint2f imagePoints, Mat jacobian, double aspectRatio)
        {
            objectPoints?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            jacobian?.ThrowIfDisposed();
            Mat objectPoints_mat = objectPoints;
            Mat distCoeffs_mat = distCoeffs;
            Mat imagePoints_mat = imagePoints;
            geometry_Geometry_projectPoints_10(objectPoints_mat._nativeObj, rvec._nativeObj, tvec._nativeObj, cameraMatrix._nativeObj, distCoeffs_mat._nativeObj, imagePoints_mat._nativeObj, jacobian._nativeObj, aspectRatio);

        }

        /// <summary>
        ///  Projects 3D points to an image plane.
        /// </summary>
        /// <remarks>
        ///  The function computes the 2D projections of 3D points to the image plane, given intrinsic and
        ///  extrinsic camera parameters. Optionally, the function computes Jacobians -matrices of partial
        ///  derivatives of image points coordinates (as functions of all the input parameters) with respect to
        ///  the particular parameters, intrinsic and/or extrinsic. The Jacobians are used during the global
        ///  optimization in @ref calibrateCamera, @ref solvePnP, and @ref stereoCalibrate. The function itself
        ///  can also be used to compute a re-projection error, given the current intrinsic and extrinsic
        ///  parameters.
        /// 
        ///  @note **Coordinate Systems:**
        ///  - **Input (`objectPoints`)**: 3D points in the **world coordinate frame**.
        ///  - **Output (`imagePoints`)**: 2D projections in **pixel coordinates** of the image plane, with distortion applied.
        ///    The coordinates \f$(u, v)\f$ are measured in pixels from the top-left corner of the image.
        /// 
        ///  The transformation chain is: World coordinates → Camera coordinates (via rvec/tvec) → Normalized camera coordinates
        ///  → Distortion applied → Pixel coordinates (via cameraMatrix).
        /// </remarks>
        /// <param name="objectPoints">
        /// Array of object points expressed wrt. the world coordinate frame. A 3xN/Nx3
        ///  1-channel or 1xN/Nx1 3-channel (or vector&lt;Point3f&gt; ), where N is the number of points in the view.
        /// </param>
        /// <param name="rvec">
        /// The rotation vector (@ref Rodrigues) that, together with tvec, performs a change of
        ///  basis from world to camera coordinate system, see @ref calibrateCamera for details.
        /// </param>
        /// <param name="tvec">
        /// The translation vector, see parameter description above.
        /// </param>
        /// <param name="cameraMatrix">
        /// Camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients
        ///  \f$\distcoeffs\f$ . If the vector is empty, the zero distortion coefficients are assumed.
        /// </param>
        /// <param name="imagePoints">
        /// Output array of image points in **pixel coordinates**, 1xN/Nx1 2-channel, or
        ///  vector&lt;Point2f&gt; .
        /// </param>
        /// <param name="jacobian">
        /// Optional output 2Nx(10+&lt;numDistCoeffs&gt;) jacobian matrix of derivatives of image
        ///  points with respect to components of the rotation vector, translation vector, focal lengths,
        ///  coordinates of the principal point and the distortion coefficients. In the old interface different
        ///  components of the jacobian are returned via different output parameters.
        /// </param>
        /// <param name="aspectRatio">
        /// Optional "fixed aspect ratio" parameter. If the parameter is not 0, the
        ///  function assumes that the aspect ratio (\f$f_x / f_y\f$) is fixed and correspondingly adjusts the
        ///  jacobian matrix.
        /// </param>
        /// <remarks>
        ///  @note By setting rvec = tvec = \f$[0, 0, 0]\f$, or by setting cameraMatrix to a 3x3 identity matrix,
        ///  or by passing zero distortion coefficients, one can get various useful partial cases of the
        ///  function. This means, one can compute the distorted coordinates for a sparse set of points or apply
        ///  a perspective transformation (and also compute the derivatives) in the ideal zero-distortion setup.
        /// </remarks>
        public static void projectPoints(MatOfPoint3f objectPoints, Mat rvec, Mat tvec, Mat cameraMatrix, MatOfDouble distCoeffs, MatOfPoint2f imagePoints, Mat jacobian)
        {
            objectPoints?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            jacobian?.ThrowIfDisposed();
            Mat objectPoints_mat = objectPoints;
            Mat distCoeffs_mat = distCoeffs;
            Mat imagePoints_mat = imagePoints;
            geometry_Geometry_projectPoints_11(objectPoints_mat._nativeObj, rvec._nativeObj, tvec._nativeObj, cameraMatrix._nativeObj, distCoeffs_mat._nativeObj, imagePoints_mat._nativeObj, jacobian._nativeObj);

        }

        /// <summary>
        ///  Projects 3D points to an image plane.
        /// </summary>
        /// <remarks>
        ///  The function computes the 2D projections of 3D points to the image plane, given intrinsic and
        ///  extrinsic camera parameters. Optionally, the function computes Jacobians -matrices of partial
        ///  derivatives of image points coordinates (as functions of all the input parameters) with respect to
        ///  the particular parameters, intrinsic and/or extrinsic. The Jacobians are used during the global
        ///  optimization in @ref calibrateCamera, @ref solvePnP, and @ref stereoCalibrate. The function itself
        ///  can also be used to compute a re-projection error, given the current intrinsic and extrinsic
        ///  parameters.
        /// 
        ///  @note **Coordinate Systems:**
        ///  - **Input (`objectPoints`)**: 3D points in the **world coordinate frame**.
        ///  - **Output (`imagePoints`)**: 2D projections in **pixel coordinates** of the image plane, with distortion applied.
        ///    The coordinates \f$(u, v)\f$ are measured in pixels from the top-left corner of the image.
        /// 
        ///  The transformation chain is: World coordinates → Camera coordinates (via rvec/tvec) → Normalized camera coordinates
        ///  → Distortion applied → Pixel coordinates (via cameraMatrix).
        /// </remarks>
        /// <param name="objectPoints">
        /// Array of object points expressed wrt. the world coordinate frame. A 3xN/Nx3
        ///  1-channel or 1xN/Nx1 3-channel (or vector&lt;Point3f&gt; ), where N is the number of points in the view.
        /// </param>
        /// <param name="rvec">
        /// The rotation vector (@ref Rodrigues) that, together with tvec, performs a change of
        ///  basis from world to camera coordinate system, see @ref calibrateCamera for details.
        /// </param>
        /// <param name="tvec">
        /// The translation vector, see parameter description above.
        /// </param>
        /// <param name="cameraMatrix">
        /// Camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients
        ///  \f$\distcoeffs\f$ . If the vector is empty, the zero distortion coefficients are assumed.
        /// </param>
        /// <param name="imagePoints">
        /// Output array of image points in **pixel coordinates**, 1xN/Nx1 2-channel, or
        ///  vector&lt;Point2f&gt; .
        /// </param>
        /// <param name="jacobian">
        /// Optional output 2Nx(10+&lt;numDistCoeffs&gt;) jacobian matrix of derivatives of image
        ///  points with respect to components of the rotation vector, translation vector, focal lengths,
        ///  coordinates of the principal point and the distortion coefficients. In the old interface different
        ///  components of the jacobian are returned via different output parameters.
        /// </param>
        /// <param name="aspectRatio">
        /// Optional "fixed aspect ratio" parameter. If the parameter is not 0, the
        ///  function assumes that the aspect ratio (\f$f_x / f_y\f$) is fixed and correspondingly adjusts the
        ///  jacobian matrix.
        /// </param>
        /// <remarks>
        ///  @note By setting rvec = tvec = \f$[0, 0, 0]\f$, or by setting cameraMatrix to a 3x3 identity matrix,
        ///  or by passing zero distortion coefficients, one can get various useful partial cases of the
        ///  function. This means, one can compute the distorted coordinates for a sparse set of points or apply
        ///  a perspective transformation (and also compute the derivatives) in the ideal zero-distortion setup.
        /// </remarks>
        public static void projectPoints(MatOfPoint3f objectPoints, Mat rvec, Mat tvec, Mat cameraMatrix, MatOfDouble distCoeffs, MatOfPoint2f imagePoints)
        {
            objectPoints?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            Mat objectPoints_mat = objectPoints;
            Mat distCoeffs_mat = distCoeffs;
            Mat imagePoints_mat = imagePoints;
            geometry_Geometry_projectPoints_12(objectPoints_mat._nativeObj, rvec._nativeObj, tvec._nativeObj, cameraMatrix._nativeObj, distCoeffs_mat._nativeObj, imagePoints_mat._nativeObj);

        }

        //
        // C++:  void cv::projectPoints(Mat objectPoints, Mat rvec, Mat tvec, Mat cameraMatrix, Mat distCoeffs, Mat& imagePoints, Mat& dpdr, Mat& dpdt, Mat& dpdf = Mat(), Mat& dpdc = Mat(), Mat& dpdk = Mat(), Mat& dpdo = Mat(), double aspectRatio = 0.)
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static void projectPointsSepJ(Mat objectPoints, Mat rvec, Mat tvec, Mat cameraMatrix, Mat distCoeffs, Mat imagePoints, Mat dpdr, Mat dpdt, Mat dpdf, Mat dpdc, Mat dpdk, Mat dpdo, double aspectRatio)
        {
            objectPoints?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            dpdr?.ThrowIfDisposed();
            dpdt?.ThrowIfDisposed();
            dpdf?.ThrowIfDisposed();
            dpdc?.ThrowIfDisposed();
            dpdk?.ThrowIfDisposed();
            dpdo?.ThrowIfDisposed();

            geometry_Geometry_projectPointsSepJ_10(objectPoints._nativeObj, rvec._nativeObj, tvec._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, imagePoints._nativeObj, dpdr._nativeObj, dpdt._nativeObj, dpdf._nativeObj, dpdc._nativeObj, dpdk._nativeObj, dpdo._nativeObj, aspectRatio);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static void projectPointsSepJ(Mat objectPoints, Mat rvec, Mat tvec, Mat cameraMatrix, Mat distCoeffs, Mat imagePoints, Mat dpdr, Mat dpdt, Mat dpdf, Mat dpdc, Mat dpdk, Mat dpdo)
        {
            objectPoints?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            dpdr?.ThrowIfDisposed();
            dpdt?.ThrowIfDisposed();
            dpdf?.ThrowIfDisposed();
            dpdc?.ThrowIfDisposed();
            dpdk?.ThrowIfDisposed();
            dpdo?.ThrowIfDisposed();

            geometry_Geometry_projectPointsSepJ_11(objectPoints._nativeObj, rvec._nativeObj, tvec._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, imagePoints._nativeObj, dpdr._nativeObj, dpdt._nativeObj, dpdf._nativeObj, dpdc._nativeObj, dpdk._nativeObj, dpdo._nativeObj);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static void projectPointsSepJ(Mat objectPoints, Mat rvec, Mat tvec, Mat cameraMatrix, Mat distCoeffs, Mat imagePoints, Mat dpdr, Mat dpdt, Mat dpdf, Mat dpdc, Mat dpdk)
        {
            objectPoints?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            dpdr?.ThrowIfDisposed();
            dpdt?.ThrowIfDisposed();
            dpdf?.ThrowIfDisposed();
            dpdc?.ThrowIfDisposed();
            dpdk?.ThrowIfDisposed();

            geometry_Geometry_projectPointsSepJ_12(objectPoints._nativeObj, rvec._nativeObj, tvec._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, imagePoints._nativeObj, dpdr._nativeObj, dpdt._nativeObj, dpdf._nativeObj, dpdc._nativeObj, dpdk._nativeObj);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static void projectPointsSepJ(Mat objectPoints, Mat rvec, Mat tvec, Mat cameraMatrix, Mat distCoeffs, Mat imagePoints, Mat dpdr, Mat dpdt, Mat dpdf, Mat dpdc)
        {
            objectPoints?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            dpdr?.ThrowIfDisposed();
            dpdt?.ThrowIfDisposed();
            dpdf?.ThrowIfDisposed();
            dpdc?.ThrowIfDisposed();

            geometry_Geometry_projectPointsSepJ_13(objectPoints._nativeObj, rvec._nativeObj, tvec._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, imagePoints._nativeObj, dpdr._nativeObj, dpdt._nativeObj, dpdf._nativeObj, dpdc._nativeObj);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static void projectPointsSepJ(Mat objectPoints, Mat rvec, Mat tvec, Mat cameraMatrix, Mat distCoeffs, Mat imagePoints, Mat dpdr, Mat dpdt, Mat dpdf)
        {
            objectPoints?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            dpdr?.ThrowIfDisposed();
            dpdt?.ThrowIfDisposed();
            dpdf?.ThrowIfDisposed();

            geometry_Geometry_projectPointsSepJ_14(objectPoints._nativeObj, rvec._nativeObj, tvec._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, imagePoints._nativeObj, dpdr._nativeObj, dpdt._nativeObj, dpdf._nativeObj);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static void projectPointsSepJ(Mat objectPoints, Mat rvec, Mat tvec, Mat cameraMatrix, Mat distCoeffs, Mat imagePoints, Mat dpdr, Mat dpdt)
        {
            objectPoints?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            dpdr?.ThrowIfDisposed();
            dpdt?.ThrowIfDisposed();

            geometry_Geometry_projectPointsSepJ_15(objectPoints._nativeObj, rvec._nativeObj, tvec._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, imagePoints._nativeObj, dpdr._nativeObj, dpdt._nativeObj);

        }

        //
        // C++:  bool cv::solvePnP(vector_Point3f objectPoints, vector_Point2f imagePoints, Mat cameraMatrix, vector_double distCoeffs, Mat& rvec, Mat& tvec, bool useExtrinsicGuess = false, int flags = SOLVEPNP_ITERATIVE)
        //

        /// <summary>
        ///  Finds an object pose \f$ {}^{c}\mathbf{T}_o \f$ from 3D-2D point correspondences:
        /// </summary>
        /// <remarks>
        ///  ![Perspective projection, from object to camera frame](pics/pinhole_homogeneous_transformation.jpg){ width=50% }
        /// 
        ///  @see @ref calib3d_solvePnP
        /// 
        ///  This function returns the rotation and the translation vectors that transform a 3D point expressed in the object
        ///  coordinate frame to the camera coordinate frame, using different methods:
        ///  - P3P methods (@ref SOLVEPNP_P3P, @ref SOLVEPNP_AP3P): need 4 input points to return a unique solution.
        ///  - @ref SOLVEPNP_IPPE Input points must be &gt;= 4 and object points must be coplanar.
        ///  - @ref SOLVEPNP_IPPE_SQUARE Special case suitable for marker pose estimation.
        ///  Number of input points must be 4. Object points must be defined in the following order:
        ///    - point 0: [-squareLength / 2,  squareLength / 2, 0]
        ///    - point 1: [ squareLength / 2,  squareLength / 2, 0]
        ///    - point 2: [ squareLength / 2, -squareLength / 2, 0]
        ///    - point 3: [-squareLength / 2, -squareLength / 2, 0]
        ///  - for all the other flags, number of input points must be &gt;= 4 and object points can be in any configuration.
        /// </remarks>
        /// <param name="objectPoints">
        /// Array of object points in the object coordinate space, Nx3 1-channel or
        ///  1xN/Nx1 3-channel, where N is the number of points. vector&lt;Point3d&gt; can be also passed here.
        /// </param>
        /// <param name="imagePoints">
        /// Array of corresponding image points, Nx2 1-channel or 1xN/Nx1 2-channel,
        ///  where N is the number of points. vector&lt;Point2d&gt; can be also passed here.
        /// </param>
        /// <param name="cameraMatrix">
        /// Input camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients
        ///  \f$\distcoeffs\f$. If the vector is NULL/empty, the zero distortion coefficients are
        ///  assumed.
        /// </param>
        /// <param name="rvec">
        /// Output rotation vector (see @ref Rodrigues ) that, together with tvec, brings points from
        ///  the model coordinate system to the camera coordinate system.
        /// </param>
        /// <param name="tvec">
        /// Output translation vector.
        /// </param>
        /// <param name="useExtrinsicGuess">
        /// Parameter used for #SOLVEPNP_ITERATIVE. If true (1), the function uses
        ///  the provided rvec and tvec values as initial approximations of the rotation and translation
        ///  vectors, respectively, and further optimizes them.
        /// </param>
        /// <param name="flags">
        /// Method for solving a PnP problem: see @ref calib3d_solvePnP_flags
        /// </param>
        /// <remarks>
        ///  More information about Perspective-n-Points is described in @ref calib3d_solvePnP
        /// 
        ///  @note
        ///     -   An example of how to use solvePnP for planar augmented reality can be found at
        ///          opencv_source_code/samples/python/plane_ar.py
        ///     -   If you are using Python:
        ///          - Numpy array slices won't work as input because solvePnP requires contiguous
        ///          arrays (enforced by the assertion using cv::Mat::checkVector() around line 55 of
        ///          modules/3d/src/solvepnp.cpp version 2.4.9)
        ///          - The P3P algorithm requires image points to be in an array of shape (N,1,2) due
        ///          to its calling of #undistortPoints (around line 75 of modules/3d/src/solvepnp.cpp version 2.4.9)
        ///          which requires 2-channel information.
        ///          - Thus, given some data D = np.array(...) where D.shape = (N,M), in order to use a subset of
        ///          it as, e.g., imagePoints, one must effectively copy it into a new array: imagePoints =
        ///          np.ascontiguousarray(D[:,:2]).reshape((N,1,2))
        ///     -   The minimum number of points is 4 in the general case. In the case of @ref SOLVEPNP_P3P and @ref SOLVEPNP_AP3P
        ///         methods, it is required to use exactly 4 points (the first 3 points are used to estimate all the solutions
        ///         of the P3P problem, the last one is used to retain the best solution that minimizes the reprojection error).
        ///     -   With @ref SOLVEPNP_ITERATIVE method and `useExtrinsicGuess=true`, the minimum number of points is 3 (3 points
        ///         are sufficient to compute a pose but there are up to 4 solutions). The initial solution should be close to the
        ///         global solution to converge. The function returns true if some solution is found. User code is responsible for
        ///         solution quality assessment.
        ///     -   With @ref SOLVEPNP_IPPE input points must be &gt;= 4 and object points must be coplanar.
        ///     -   With @ref SOLVEPNP_IPPE_SQUARE this is a special case suitable for marker pose estimation.
        ///         Number of input points must be 4. Object points must be defined in the following order:
        ///           - point 0: [-squareLength / 2,  squareLength / 2, 0]
        ///           - point 1: [ squareLength / 2,  squareLength / 2, 0]
        ///           - point 2: [ squareLength / 2, -squareLength / 2, 0]
        ///           - point 3: [-squareLength / 2, -squareLength / 2, 0]
        ///      -  With @ref SOLVEPNP_SQPNP input points must be &gt;= 3
        /// </remarks>
        public static bool solvePnP(MatOfPoint3f objectPoints, MatOfPoint2f imagePoints, Mat cameraMatrix, MatOfDouble distCoeffs, Mat rvec, Mat tvec, bool useExtrinsicGuess, int flags)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();
            Mat objectPoints_mat = objectPoints;
            Mat imagePoints_mat = imagePoints;
            Mat distCoeffs_mat = distCoeffs;
            return geometry_Geometry_solvePnP_10(objectPoints_mat._nativeObj, imagePoints_mat._nativeObj, cameraMatrix._nativeObj, distCoeffs_mat._nativeObj, rvec._nativeObj, tvec._nativeObj, useExtrinsicGuess, flags);

        }

        /// <summary>
        ///  Finds an object pose \f$ {}^{c}\mathbf{T}_o \f$ from 3D-2D point correspondences:
        /// </summary>
        /// <remarks>
        ///  ![Perspective projection, from object to camera frame](pics/pinhole_homogeneous_transformation.jpg){ width=50% }
        /// 
        ///  @see @ref calib3d_solvePnP
        /// 
        ///  This function returns the rotation and the translation vectors that transform a 3D point expressed in the object
        ///  coordinate frame to the camera coordinate frame, using different methods:
        ///  - P3P methods (@ref SOLVEPNP_P3P, @ref SOLVEPNP_AP3P): need 4 input points to return a unique solution.
        ///  - @ref SOLVEPNP_IPPE Input points must be &gt;= 4 and object points must be coplanar.
        ///  - @ref SOLVEPNP_IPPE_SQUARE Special case suitable for marker pose estimation.
        ///  Number of input points must be 4. Object points must be defined in the following order:
        ///    - point 0: [-squareLength / 2,  squareLength / 2, 0]
        ///    - point 1: [ squareLength / 2,  squareLength / 2, 0]
        ///    - point 2: [ squareLength / 2, -squareLength / 2, 0]
        ///    - point 3: [-squareLength / 2, -squareLength / 2, 0]
        ///  - for all the other flags, number of input points must be &gt;= 4 and object points can be in any configuration.
        /// </remarks>
        /// <param name="objectPoints">
        /// Array of object points in the object coordinate space, Nx3 1-channel or
        ///  1xN/Nx1 3-channel, where N is the number of points. vector&lt;Point3d&gt; can be also passed here.
        /// </param>
        /// <param name="imagePoints">
        /// Array of corresponding image points, Nx2 1-channel or 1xN/Nx1 2-channel,
        ///  where N is the number of points. vector&lt;Point2d&gt; can be also passed here.
        /// </param>
        /// <param name="cameraMatrix">
        /// Input camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients
        ///  \f$\distcoeffs\f$. If the vector is NULL/empty, the zero distortion coefficients are
        ///  assumed.
        /// </param>
        /// <param name="rvec">
        /// Output rotation vector (see @ref Rodrigues ) that, together with tvec, brings points from
        ///  the model coordinate system to the camera coordinate system.
        /// </param>
        /// <param name="tvec">
        /// Output translation vector.
        /// </param>
        /// <param name="useExtrinsicGuess">
        /// Parameter used for #SOLVEPNP_ITERATIVE. If true (1), the function uses
        ///  the provided rvec and tvec values as initial approximations of the rotation and translation
        ///  vectors, respectively, and further optimizes them.
        /// </param>
        /// <param name="flags">
        /// Method for solving a PnP problem: see @ref calib3d_solvePnP_flags
        /// </param>
        /// <remarks>
        ///  More information about Perspective-n-Points is described in @ref calib3d_solvePnP
        /// 
        ///  @note
        ///     -   An example of how to use solvePnP for planar augmented reality can be found at
        ///          opencv_source_code/samples/python/plane_ar.py
        ///     -   If you are using Python:
        ///          - Numpy array slices won't work as input because solvePnP requires contiguous
        ///          arrays (enforced by the assertion using cv::Mat::checkVector() around line 55 of
        ///          modules/3d/src/solvepnp.cpp version 2.4.9)
        ///          - The P3P algorithm requires image points to be in an array of shape (N,1,2) due
        ///          to its calling of #undistortPoints (around line 75 of modules/3d/src/solvepnp.cpp version 2.4.9)
        ///          which requires 2-channel information.
        ///          - Thus, given some data D = np.array(...) where D.shape = (N,M), in order to use a subset of
        ///          it as, e.g., imagePoints, one must effectively copy it into a new array: imagePoints =
        ///          np.ascontiguousarray(D[:,:2]).reshape((N,1,2))
        ///     -   The minimum number of points is 4 in the general case. In the case of @ref SOLVEPNP_P3P and @ref SOLVEPNP_AP3P
        ///         methods, it is required to use exactly 4 points (the first 3 points are used to estimate all the solutions
        ///         of the P3P problem, the last one is used to retain the best solution that minimizes the reprojection error).
        ///     -   With @ref SOLVEPNP_ITERATIVE method and `useExtrinsicGuess=true`, the minimum number of points is 3 (3 points
        ///         are sufficient to compute a pose but there are up to 4 solutions). The initial solution should be close to the
        ///         global solution to converge. The function returns true if some solution is found. User code is responsible for
        ///         solution quality assessment.
        ///     -   With @ref SOLVEPNP_IPPE input points must be &gt;= 4 and object points must be coplanar.
        ///     -   With @ref SOLVEPNP_IPPE_SQUARE this is a special case suitable for marker pose estimation.
        ///         Number of input points must be 4. Object points must be defined in the following order:
        ///           - point 0: [-squareLength / 2,  squareLength / 2, 0]
        ///           - point 1: [ squareLength / 2,  squareLength / 2, 0]
        ///           - point 2: [ squareLength / 2, -squareLength / 2, 0]
        ///           - point 3: [-squareLength / 2, -squareLength / 2, 0]
        ///      -  With @ref SOLVEPNP_SQPNP input points must be &gt;= 3
        /// </remarks>
        public static bool solvePnP(MatOfPoint3f objectPoints, MatOfPoint2f imagePoints, Mat cameraMatrix, MatOfDouble distCoeffs, Mat rvec, Mat tvec, bool useExtrinsicGuess)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();
            Mat objectPoints_mat = objectPoints;
            Mat imagePoints_mat = imagePoints;
            Mat distCoeffs_mat = distCoeffs;
            return geometry_Geometry_solvePnP_11(objectPoints_mat._nativeObj, imagePoints_mat._nativeObj, cameraMatrix._nativeObj, distCoeffs_mat._nativeObj, rvec._nativeObj, tvec._nativeObj, useExtrinsicGuess);

        }

        /// <summary>
        ///  Finds an object pose \f$ {}^{c}\mathbf{T}_o \f$ from 3D-2D point correspondences:
        /// </summary>
        /// <remarks>
        ///  ![Perspective projection, from object to camera frame](pics/pinhole_homogeneous_transformation.jpg){ width=50% }
        /// 
        ///  @see @ref calib3d_solvePnP
        /// 
        ///  This function returns the rotation and the translation vectors that transform a 3D point expressed in the object
        ///  coordinate frame to the camera coordinate frame, using different methods:
        ///  - P3P methods (@ref SOLVEPNP_P3P, @ref SOLVEPNP_AP3P): need 4 input points to return a unique solution.
        ///  - @ref SOLVEPNP_IPPE Input points must be &gt;= 4 and object points must be coplanar.
        ///  - @ref SOLVEPNP_IPPE_SQUARE Special case suitable for marker pose estimation.
        ///  Number of input points must be 4. Object points must be defined in the following order:
        ///    - point 0: [-squareLength / 2,  squareLength / 2, 0]
        ///    - point 1: [ squareLength / 2,  squareLength / 2, 0]
        ///    - point 2: [ squareLength / 2, -squareLength / 2, 0]
        ///    - point 3: [-squareLength / 2, -squareLength / 2, 0]
        ///  - for all the other flags, number of input points must be &gt;= 4 and object points can be in any configuration.
        /// </remarks>
        /// <param name="objectPoints">
        /// Array of object points in the object coordinate space, Nx3 1-channel or
        ///  1xN/Nx1 3-channel, where N is the number of points. vector&lt;Point3d&gt; can be also passed here.
        /// </param>
        /// <param name="imagePoints">
        /// Array of corresponding image points, Nx2 1-channel or 1xN/Nx1 2-channel,
        ///  where N is the number of points. vector&lt;Point2d&gt; can be also passed here.
        /// </param>
        /// <param name="cameraMatrix">
        /// Input camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients
        ///  \f$\distcoeffs\f$. If the vector is NULL/empty, the zero distortion coefficients are
        ///  assumed.
        /// </param>
        /// <param name="rvec">
        /// Output rotation vector (see @ref Rodrigues ) that, together with tvec, brings points from
        ///  the model coordinate system to the camera coordinate system.
        /// </param>
        /// <param name="tvec">
        /// Output translation vector.
        /// </param>
        /// <param name="useExtrinsicGuess">
        /// Parameter used for #SOLVEPNP_ITERATIVE. If true (1), the function uses
        ///  the provided rvec and tvec values as initial approximations of the rotation and translation
        ///  vectors, respectively, and further optimizes them.
        /// </param>
        /// <param name="flags">
        /// Method for solving a PnP problem: see @ref calib3d_solvePnP_flags
        /// </param>
        /// <remarks>
        ///  More information about Perspective-n-Points is described in @ref calib3d_solvePnP
        /// 
        ///  @note
        ///     -   An example of how to use solvePnP for planar augmented reality can be found at
        ///          opencv_source_code/samples/python/plane_ar.py
        ///     -   If you are using Python:
        ///          - Numpy array slices won't work as input because solvePnP requires contiguous
        ///          arrays (enforced by the assertion using cv::Mat::checkVector() around line 55 of
        ///          modules/3d/src/solvepnp.cpp version 2.4.9)
        ///          - The P3P algorithm requires image points to be in an array of shape (N,1,2) due
        ///          to its calling of #undistortPoints (around line 75 of modules/3d/src/solvepnp.cpp version 2.4.9)
        ///          which requires 2-channel information.
        ///          - Thus, given some data D = np.array(...) where D.shape = (N,M), in order to use a subset of
        ///          it as, e.g., imagePoints, one must effectively copy it into a new array: imagePoints =
        ///          np.ascontiguousarray(D[:,:2]).reshape((N,1,2))
        ///     -   The minimum number of points is 4 in the general case. In the case of @ref SOLVEPNP_P3P and @ref SOLVEPNP_AP3P
        ///         methods, it is required to use exactly 4 points (the first 3 points are used to estimate all the solutions
        ///         of the P3P problem, the last one is used to retain the best solution that minimizes the reprojection error).
        ///     -   With @ref SOLVEPNP_ITERATIVE method and `useExtrinsicGuess=true`, the minimum number of points is 3 (3 points
        ///         are sufficient to compute a pose but there are up to 4 solutions). The initial solution should be close to the
        ///         global solution to converge. The function returns true if some solution is found. User code is responsible for
        ///         solution quality assessment.
        ///     -   With @ref SOLVEPNP_IPPE input points must be &gt;= 4 and object points must be coplanar.
        ///     -   With @ref SOLVEPNP_IPPE_SQUARE this is a special case suitable for marker pose estimation.
        ///         Number of input points must be 4. Object points must be defined in the following order:
        ///           - point 0: [-squareLength / 2,  squareLength / 2, 0]
        ///           - point 1: [ squareLength / 2,  squareLength / 2, 0]
        ///           - point 2: [ squareLength / 2, -squareLength / 2, 0]
        ///           - point 3: [-squareLength / 2, -squareLength / 2, 0]
        ///      -  With @ref SOLVEPNP_SQPNP input points must be &gt;= 3
        /// </remarks>
        public static bool solvePnP(MatOfPoint3f objectPoints, MatOfPoint2f imagePoints, Mat cameraMatrix, MatOfDouble distCoeffs, Mat rvec, Mat tvec)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();
            Mat objectPoints_mat = objectPoints;
            Mat imagePoints_mat = imagePoints;
            Mat distCoeffs_mat = distCoeffs;
            return geometry_Geometry_solvePnP_12(objectPoints_mat._nativeObj, imagePoints_mat._nativeObj, cameraMatrix._nativeObj, distCoeffs_mat._nativeObj, rvec._nativeObj, tvec._nativeObj);

        }

        //
        // C++:  bool cv::solvePnPRansac(vector_Point3f objectPoints, vector_Point2f imagePoints, Mat cameraMatrix, vector_double distCoeffs, Mat& rvec, Mat& tvec, bool useExtrinsicGuess = false, int iterationsCount = 100, float reprojectionError = 8.0, double confidence = 0.99, Mat& inliers = Mat(), int flags = SOLVEPNP_ITERATIVE)
        //

        /// <summary>
        ///  Finds an object pose \f$ {}^{c}\mathbf{T}_o \f$ from 3D-2D point correspondences using the RANSAC scheme to deal with bad matches.
        /// </summary>
        /// <remarks>
        ///  ![Perspective projection, from object to camera frame](pics/pinhole_homogeneous_transformation.jpg){ width=50% }
        /// 
        ///  @see @ref calib3d_solvePnP
        /// </remarks>
        /// <param name="objectPoints">
        /// Array of object points in the object coordinate space, Nx3 1-channel or
        ///  1xN/Nx1 3-channel, where N is the number of points. vector&lt;Point3d&gt; can be also passed here.
        /// </param>
        /// <param name="imagePoints">
        /// Array of corresponding image points, Nx2 1-channel or 1xN/Nx1 2-channel,
        ///  where N is the number of points. vector&lt;Point2d&gt; can be also passed here.
        /// </param>
        /// <param name="cameraMatrix">
        /// Input camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients
        ///  \f$\distcoeffs\f$. If the vector is NULL/empty, the zero distortion coefficients are
        ///  assumed.
        /// </param>
        /// <param name="rvec">
        /// Output rotation vector (see @ref Rodrigues ) that, together with tvec, brings points from
        ///  the model coordinate system to the camera coordinate system.
        /// </param>
        /// <param name="tvec">
        /// Output translation vector.
        /// </param>
        /// <param name="useExtrinsicGuess">
        /// Parameter used for @ref SOLVEPNP_ITERATIVE. If true (1), the function uses
        ///  the provided rvec and tvec values as initial approximations of the rotation and translation
        ///  vectors, respectively, and further optimizes them.
        /// </param>
        /// <param name="iterationsCount">
        /// Number of iterations.
        /// </param>
        /// <param name="reprojectionError">
        /// Inlier threshold value used by the RANSAC procedure. The parameter value
        ///  is the maximum allowed distance between the observed and computed point projections to consider it
        ///  an inlier.
        /// </param>
        /// <param name="confidence">
        /// The probability that the algorithm produces a useful result.
        /// </param>
        /// <param name="inliers">
        /// Output vector that contains indices of inliers in objectPoints and imagePoints .
        /// </param>
        /// <param name="flags">
        /// Method for solving a PnP problem (see @ref solvePnP ).
        /// </param>
        /// <remarks>
        ///  The function estimates an object pose given a set of object points, their corresponding image
        ///  projections, as well as the camera intrinsic matrix and the distortion coefficients. This function finds such
        ///  a pose that minimizes reprojection error, that is, the sum of squared distances between the observed
        ///  projections imagePoints and the projected (using @ref projectPoints ) objectPoints. The use of RANSAC
        ///  makes the function resistant to outliers.
        /// 
        ///  @note
        ///     -   An example of how to use solvePnPRansac for object detection can be found at
        ///          @ref tutorial_real_time_pose
        ///     -   The default method used to estimate the camera pose for the Minimal Sample Sets step
        ///         is #SOLVEPNP_EPNP. Exceptions are:
        ///           - if you choose #SOLVEPNP_P3P or #SOLVEPNP_AP3P, these methods will be used.
        ///           - if the number of input points is equal to 4, #SOLVEPNP_P3P is used.
        ///     -   The method used to estimate the camera pose using all the inliers is defined by the
        ///         flags parameters unless it is equal to #SOLVEPNP_P3P or #SOLVEPNP_AP3P. In this case,
        ///         the method #SOLVEPNP_EPNP will be used instead.
        /// </remarks>
        public static bool solvePnPRansac(MatOfPoint3f objectPoints, MatOfPoint2f imagePoints, Mat cameraMatrix, MatOfDouble distCoeffs, Mat rvec, Mat tvec, bool useExtrinsicGuess, int iterationsCount, float reprojectionError, double confidence, Mat inliers, int flags)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();
            inliers?.ThrowIfDisposed();
            Mat objectPoints_mat = objectPoints;
            Mat imagePoints_mat = imagePoints;
            Mat distCoeffs_mat = distCoeffs;
            return geometry_Geometry_solvePnPRansac_10(objectPoints_mat._nativeObj, imagePoints_mat._nativeObj, cameraMatrix._nativeObj, distCoeffs_mat._nativeObj, rvec._nativeObj, tvec._nativeObj, useExtrinsicGuess, iterationsCount, reprojectionError, confidence, inliers._nativeObj, flags);

        }

        /// <summary>
        ///  Finds an object pose \f$ {}^{c}\mathbf{T}_o \f$ from 3D-2D point correspondences using the RANSAC scheme to deal with bad matches.
        /// </summary>
        /// <remarks>
        ///  ![Perspective projection, from object to camera frame](pics/pinhole_homogeneous_transformation.jpg){ width=50% }
        /// 
        ///  @see @ref calib3d_solvePnP
        /// </remarks>
        /// <param name="objectPoints">
        /// Array of object points in the object coordinate space, Nx3 1-channel or
        ///  1xN/Nx1 3-channel, where N is the number of points. vector&lt;Point3d&gt; can be also passed here.
        /// </param>
        /// <param name="imagePoints">
        /// Array of corresponding image points, Nx2 1-channel or 1xN/Nx1 2-channel,
        ///  where N is the number of points. vector&lt;Point2d&gt; can be also passed here.
        /// </param>
        /// <param name="cameraMatrix">
        /// Input camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients
        ///  \f$\distcoeffs\f$. If the vector is NULL/empty, the zero distortion coefficients are
        ///  assumed.
        /// </param>
        /// <param name="rvec">
        /// Output rotation vector (see @ref Rodrigues ) that, together with tvec, brings points from
        ///  the model coordinate system to the camera coordinate system.
        /// </param>
        /// <param name="tvec">
        /// Output translation vector.
        /// </param>
        /// <param name="useExtrinsicGuess">
        /// Parameter used for @ref SOLVEPNP_ITERATIVE. If true (1), the function uses
        ///  the provided rvec and tvec values as initial approximations of the rotation and translation
        ///  vectors, respectively, and further optimizes them.
        /// </param>
        /// <param name="iterationsCount">
        /// Number of iterations.
        /// </param>
        /// <param name="reprojectionError">
        /// Inlier threshold value used by the RANSAC procedure. The parameter value
        ///  is the maximum allowed distance between the observed and computed point projections to consider it
        ///  an inlier.
        /// </param>
        /// <param name="confidence">
        /// The probability that the algorithm produces a useful result.
        /// </param>
        /// <param name="inliers">
        /// Output vector that contains indices of inliers in objectPoints and imagePoints .
        /// </param>
        /// <param name="flags">
        /// Method for solving a PnP problem (see @ref solvePnP ).
        /// </param>
        /// <remarks>
        ///  The function estimates an object pose given a set of object points, their corresponding image
        ///  projections, as well as the camera intrinsic matrix and the distortion coefficients. This function finds such
        ///  a pose that minimizes reprojection error, that is, the sum of squared distances between the observed
        ///  projections imagePoints and the projected (using @ref projectPoints ) objectPoints. The use of RANSAC
        ///  makes the function resistant to outliers.
        /// 
        ///  @note
        ///     -   An example of how to use solvePnPRansac for object detection can be found at
        ///          @ref tutorial_real_time_pose
        ///     -   The default method used to estimate the camera pose for the Minimal Sample Sets step
        ///         is #SOLVEPNP_EPNP. Exceptions are:
        ///           - if you choose #SOLVEPNP_P3P or #SOLVEPNP_AP3P, these methods will be used.
        ///           - if the number of input points is equal to 4, #SOLVEPNP_P3P is used.
        ///     -   The method used to estimate the camera pose using all the inliers is defined by the
        ///         flags parameters unless it is equal to #SOLVEPNP_P3P or #SOLVEPNP_AP3P. In this case,
        ///         the method #SOLVEPNP_EPNP will be used instead.
        /// </remarks>
        public static bool solvePnPRansac(MatOfPoint3f objectPoints, MatOfPoint2f imagePoints, Mat cameraMatrix, MatOfDouble distCoeffs, Mat rvec, Mat tvec, bool useExtrinsicGuess, int iterationsCount, float reprojectionError, double confidence, Mat inliers)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();
            inliers?.ThrowIfDisposed();
            Mat objectPoints_mat = objectPoints;
            Mat imagePoints_mat = imagePoints;
            Mat distCoeffs_mat = distCoeffs;
            return geometry_Geometry_solvePnPRansac_11(objectPoints_mat._nativeObj, imagePoints_mat._nativeObj, cameraMatrix._nativeObj, distCoeffs_mat._nativeObj, rvec._nativeObj, tvec._nativeObj, useExtrinsicGuess, iterationsCount, reprojectionError, confidence, inliers._nativeObj);

        }

        /// <summary>
        ///  Finds an object pose \f$ {}^{c}\mathbf{T}_o \f$ from 3D-2D point correspondences using the RANSAC scheme to deal with bad matches.
        /// </summary>
        /// <remarks>
        ///  ![Perspective projection, from object to camera frame](pics/pinhole_homogeneous_transformation.jpg){ width=50% }
        /// 
        ///  @see @ref calib3d_solvePnP
        /// </remarks>
        /// <param name="objectPoints">
        /// Array of object points in the object coordinate space, Nx3 1-channel or
        ///  1xN/Nx1 3-channel, where N is the number of points. vector&lt;Point3d&gt; can be also passed here.
        /// </param>
        /// <param name="imagePoints">
        /// Array of corresponding image points, Nx2 1-channel or 1xN/Nx1 2-channel,
        ///  where N is the number of points. vector&lt;Point2d&gt; can be also passed here.
        /// </param>
        /// <param name="cameraMatrix">
        /// Input camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients
        ///  \f$\distcoeffs\f$. If the vector is NULL/empty, the zero distortion coefficients are
        ///  assumed.
        /// </param>
        /// <param name="rvec">
        /// Output rotation vector (see @ref Rodrigues ) that, together with tvec, brings points from
        ///  the model coordinate system to the camera coordinate system.
        /// </param>
        /// <param name="tvec">
        /// Output translation vector.
        /// </param>
        /// <param name="useExtrinsicGuess">
        /// Parameter used for @ref SOLVEPNP_ITERATIVE. If true (1), the function uses
        ///  the provided rvec and tvec values as initial approximations of the rotation and translation
        ///  vectors, respectively, and further optimizes them.
        /// </param>
        /// <param name="iterationsCount">
        /// Number of iterations.
        /// </param>
        /// <param name="reprojectionError">
        /// Inlier threshold value used by the RANSAC procedure. The parameter value
        ///  is the maximum allowed distance between the observed and computed point projections to consider it
        ///  an inlier.
        /// </param>
        /// <param name="confidence">
        /// The probability that the algorithm produces a useful result.
        /// </param>
        /// <param name="inliers">
        /// Output vector that contains indices of inliers in objectPoints and imagePoints .
        /// </param>
        /// <param name="flags">
        /// Method for solving a PnP problem (see @ref solvePnP ).
        /// </param>
        /// <remarks>
        ///  The function estimates an object pose given a set of object points, their corresponding image
        ///  projections, as well as the camera intrinsic matrix and the distortion coefficients. This function finds such
        ///  a pose that minimizes reprojection error, that is, the sum of squared distances between the observed
        ///  projections imagePoints and the projected (using @ref projectPoints ) objectPoints. The use of RANSAC
        ///  makes the function resistant to outliers.
        /// 
        ///  @note
        ///     -   An example of how to use solvePnPRansac for object detection can be found at
        ///          @ref tutorial_real_time_pose
        ///     -   The default method used to estimate the camera pose for the Minimal Sample Sets step
        ///         is #SOLVEPNP_EPNP. Exceptions are:
        ///           - if you choose #SOLVEPNP_P3P or #SOLVEPNP_AP3P, these methods will be used.
        ///           - if the number of input points is equal to 4, #SOLVEPNP_P3P is used.
        ///     -   The method used to estimate the camera pose using all the inliers is defined by the
        ///         flags parameters unless it is equal to #SOLVEPNP_P3P or #SOLVEPNP_AP3P. In this case,
        ///         the method #SOLVEPNP_EPNP will be used instead.
        /// </remarks>
        public static bool solvePnPRansac(MatOfPoint3f objectPoints, MatOfPoint2f imagePoints, Mat cameraMatrix, MatOfDouble distCoeffs, Mat rvec, Mat tvec, bool useExtrinsicGuess, int iterationsCount, float reprojectionError, double confidence)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();
            Mat objectPoints_mat = objectPoints;
            Mat imagePoints_mat = imagePoints;
            Mat distCoeffs_mat = distCoeffs;
            return geometry_Geometry_solvePnPRansac_12(objectPoints_mat._nativeObj, imagePoints_mat._nativeObj, cameraMatrix._nativeObj, distCoeffs_mat._nativeObj, rvec._nativeObj, tvec._nativeObj, useExtrinsicGuess, iterationsCount, reprojectionError, confidence);

        }

        /// <summary>
        ///  Finds an object pose \f$ {}^{c}\mathbf{T}_o \f$ from 3D-2D point correspondences using the RANSAC scheme to deal with bad matches.
        /// </summary>
        /// <remarks>
        ///  ![Perspective projection, from object to camera frame](pics/pinhole_homogeneous_transformation.jpg){ width=50% }
        /// 
        ///  @see @ref calib3d_solvePnP
        /// </remarks>
        /// <param name="objectPoints">
        /// Array of object points in the object coordinate space, Nx3 1-channel or
        ///  1xN/Nx1 3-channel, where N is the number of points. vector&lt;Point3d&gt; can be also passed here.
        /// </param>
        /// <param name="imagePoints">
        /// Array of corresponding image points, Nx2 1-channel or 1xN/Nx1 2-channel,
        ///  where N is the number of points. vector&lt;Point2d&gt; can be also passed here.
        /// </param>
        /// <param name="cameraMatrix">
        /// Input camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients
        ///  \f$\distcoeffs\f$. If the vector is NULL/empty, the zero distortion coefficients are
        ///  assumed.
        /// </param>
        /// <param name="rvec">
        /// Output rotation vector (see @ref Rodrigues ) that, together with tvec, brings points from
        ///  the model coordinate system to the camera coordinate system.
        /// </param>
        /// <param name="tvec">
        /// Output translation vector.
        /// </param>
        /// <param name="useExtrinsicGuess">
        /// Parameter used for @ref SOLVEPNP_ITERATIVE. If true (1), the function uses
        ///  the provided rvec and tvec values as initial approximations of the rotation and translation
        ///  vectors, respectively, and further optimizes them.
        /// </param>
        /// <param name="iterationsCount">
        /// Number of iterations.
        /// </param>
        /// <param name="reprojectionError">
        /// Inlier threshold value used by the RANSAC procedure. The parameter value
        ///  is the maximum allowed distance between the observed and computed point projections to consider it
        ///  an inlier.
        /// </param>
        /// <param name="confidence">
        /// The probability that the algorithm produces a useful result.
        /// </param>
        /// <param name="inliers">
        /// Output vector that contains indices of inliers in objectPoints and imagePoints .
        /// </param>
        /// <param name="flags">
        /// Method for solving a PnP problem (see @ref solvePnP ).
        /// </param>
        /// <remarks>
        ///  The function estimates an object pose given a set of object points, their corresponding image
        ///  projections, as well as the camera intrinsic matrix and the distortion coefficients. This function finds such
        ///  a pose that minimizes reprojection error, that is, the sum of squared distances between the observed
        ///  projections imagePoints and the projected (using @ref projectPoints ) objectPoints. The use of RANSAC
        ///  makes the function resistant to outliers.
        /// 
        ///  @note
        ///     -   An example of how to use solvePnPRansac for object detection can be found at
        ///          @ref tutorial_real_time_pose
        ///     -   The default method used to estimate the camera pose for the Minimal Sample Sets step
        ///         is #SOLVEPNP_EPNP. Exceptions are:
        ///           - if you choose #SOLVEPNP_P3P or #SOLVEPNP_AP3P, these methods will be used.
        ///           - if the number of input points is equal to 4, #SOLVEPNP_P3P is used.
        ///     -   The method used to estimate the camera pose using all the inliers is defined by the
        ///         flags parameters unless it is equal to #SOLVEPNP_P3P or #SOLVEPNP_AP3P. In this case,
        ///         the method #SOLVEPNP_EPNP will be used instead.
        /// </remarks>
        public static bool solvePnPRansac(MatOfPoint3f objectPoints, MatOfPoint2f imagePoints, Mat cameraMatrix, MatOfDouble distCoeffs, Mat rvec, Mat tvec, bool useExtrinsicGuess, int iterationsCount, float reprojectionError)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();
            Mat objectPoints_mat = objectPoints;
            Mat imagePoints_mat = imagePoints;
            Mat distCoeffs_mat = distCoeffs;
            return geometry_Geometry_solvePnPRansac_13(objectPoints_mat._nativeObj, imagePoints_mat._nativeObj, cameraMatrix._nativeObj, distCoeffs_mat._nativeObj, rvec._nativeObj, tvec._nativeObj, useExtrinsicGuess, iterationsCount, reprojectionError);

        }

        /// <summary>
        ///  Finds an object pose \f$ {}^{c}\mathbf{T}_o \f$ from 3D-2D point correspondences using the RANSAC scheme to deal with bad matches.
        /// </summary>
        /// <remarks>
        ///  ![Perspective projection, from object to camera frame](pics/pinhole_homogeneous_transformation.jpg){ width=50% }
        /// 
        ///  @see @ref calib3d_solvePnP
        /// </remarks>
        /// <param name="objectPoints">
        /// Array of object points in the object coordinate space, Nx3 1-channel or
        ///  1xN/Nx1 3-channel, where N is the number of points. vector&lt;Point3d&gt; can be also passed here.
        /// </param>
        /// <param name="imagePoints">
        /// Array of corresponding image points, Nx2 1-channel or 1xN/Nx1 2-channel,
        ///  where N is the number of points. vector&lt;Point2d&gt; can be also passed here.
        /// </param>
        /// <param name="cameraMatrix">
        /// Input camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients
        ///  \f$\distcoeffs\f$. If the vector is NULL/empty, the zero distortion coefficients are
        ///  assumed.
        /// </param>
        /// <param name="rvec">
        /// Output rotation vector (see @ref Rodrigues ) that, together with tvec, brings points from
        ///  the model coordinate system to the camera coordinate system.
        /// </param>
        /// <param name="tvec">
        /// Output translation vector.
        /// </param>
        /// <param name="useExtrinsicGuess">
        /// Parameter used for @ref SOLVEPNP_ITERATIVE. If true (1), the function uses
        ///  the provided rvec and tvec values as initial approximations of the rotation and translation
        ///  vectors, respectively, and further optimizes them.
        /// </param>
        /// <param name="iterationsCount">
        /// Number of iterations.
        /// </param>
        /// <param name="reprojectionError">
        /// Inlier threshold value used by the RANSAC procedure. The parameter value
        ///  is the maximum allowed distance between the observed and computed point projections to consider it
        ///  an inlier.
        /// </param>
        /// <param name="confidence">
        /// The probability that the algorithm produces a useful result.
        /// </param>
        /// <param name="inliers">
        /// Output vector that contains indices of inliers in objectPoints and imagePoints .
        /// </param>
        /// <param name="flags">
        /// Method for solving a PnP problem (see @ref solvePnP ).
        /// </param>
        /// <remarks>
        ///  The function estimates an object pose given a set of object points, their corresponding image
        ///  projections, as well as the camera intrinsic matrix and the distortion coefficients. This function finds such
        ///  a pose that minimizes reprojection error, that is, the sum of squared distances between the observed
        ///  projections imagePoints and the projected (using @ref projectPoints ) objectPoints. The use of RANSAC
        ///  makes the function resistant to outliers.
        /// 
        ///  @note
        ///     -   An example of how to use solvePnPRansac for object detection can be found at
        ///          @ref tutorial_real_time_pose
        ///     -   The default method used to estimate the camera pose for the Minimal Sample Sets step
        ///         is #SOLVEPNP_EPNP. Exceptions are:
        ///           - if you choose #SOLVEPNP_P3P or #SOLVEPNP_AP3P, these methods will be used.
        ///           - if the number of input points is equal to 4, #SOLVEPNP_P3P is used.
        ///     -   The method used to estimate the camera pose using all the inliers is defined by the
        ///         flags parameters unless it is equal to #SOLVEPNP_P3P or #SOLVEPNP_AP3P. In this case,
        ///         the method #SOLVEPNP_EPNP will be used instead.
        /// </remarks>
        public static bool solvePnPRansac(MatOfPoint3f objectPoints, MatOfPoint2f imagePoints, Mat cameraMatrix, MatOfDouble distCoeffs, Mat rvec, Mat tvec, bool useExtrinsicGuess, int iterationsCount)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();
            Mat objectPoints_mat = objectPoints;
            Mat imagePoints_mat = imagePoints;
            Mat distCoeffs_mat = distCoeffs;
            return geometry_Geometry_solvePnPRansac_14(objectPoints_mat._nativeObj, imagePoints_mat._nativeObj, cameraMatrix._nativeObj, distCoeffs_mat._nativeObj, rvec._nativeObj, tvec._nativeObj, useExtrinsicGuess, iterationsCount);

        }

        /// <summary>
        ///  Finds an object pose \f$ {}^{c}\mathbf{T}_o \f$ from 3D-2D point correspondences using the RANSAC scheme to deal with bad matches.
        /// </summary>
        /// <remarks>
        ///  ![Perspective projection, from object to camera frame](pics/pinhole_homogeneous_transformation.jpg){ width=50% }
        /// 
        ///  @see @ref calib3d_solvePnP
        /// </remarks>
        /// <param name="objectPoints">
        /// Array of object points in the object coordinate space, Nx3 1-channel or
        ///  1xN/Nx1 3-channel, where N is the number of points. vector&lt;Point3d&gt; can be also passed here.
        /// </param>
        /// <param name="imagePoints">
        /// Array of corresponding image points, Nx2 1-channel or 1xN/Nx1 2-channel,
        ///  where N is the number of points. vector&lt;Point2d&gt; can be also passed here.
        /// </param>
        /// <param name="cameraMatrix">
        /// Input camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients
        ///  \f$\distcoeffs\f$. If the vector is NULL/empty, the zero distortion coefficients are
        ///  assumed.
        /// </param>
        /// <param name="rvec">
        /// Output rotation vector (see @ref Rodrigues ) that, together with tvec, brings points from
        ///  the model coordinate system to the camera coordinate system.
        /// </param>
        /// <param name="tvec">
        /// Output translation vector.
        /// </param>
        /// <param name="useExtrinsicGuess">
        /// Parameter used for @ref SOLVEPNP_ITERATIVE. If true (1), the function uses
        ///  the provided rvec and tvec values as initial approximations of the rotation and translation
        ///  vectors, respectively, and further optimizes them.
        /// </param>
        /// <param name="iterationsCount">
        /// Number of iterations.
        /// </param>
        /// <param name="reprojectionError">
        /// Inlier threshold value used by the RANSAC procedure. The parameter value
        ///  is the maximum allowed distance between the observed and computed point projections to consider it
        ///  an inlier.
        /// </param>
        /// <param name="confidence">
        /// The probability that the algorithm produces a useful result.
        /// </param>
        /// <param name="inliers">
        /// Output vector that contains indices of inliers in objectPoints and imagePoints .
        /// </param>
        /// <param name="flags">
        /// Method for solving a PnP problem (see @ref solvePnP ).
        /// </param>
        /// <remarks>
        ///  The function estimates an object pose given a set of object points, their corresponding image
        ///  projections, as well as the camera intrinsic matrix and the distortion coefficients. This function finds such
        ///  a pose that minimizes reprojection error, that is, the sum of squared distances between the observed
        ///  projections imagePoints and the projected (using @ref projectPoints ) objectPoints. The use of RANSAC
        ///  makes the function resistant to outliers.
        /// 
        ///  @note
        ///     -   An example of how to use solvePnPRansac for object detection can be found at
        ///          @ref tutorial_real_time_pose
        ///     -   The default method used to estimate the camera pose for the Minimal Sample Sets step
        ///         is #SOLVEPNP_EPNP. Exceptions are:
        ///           - if you choose #SOLVEPNP_P3P or #SOLVEPNP_AP3P, these methods will be used.
        ///           - if the number of input points is equal to 4, #SOLVEPNP_P3P is used.
        ///     -   The method used to estimate the camera pose using all the inliers is defined by the
        ///         flags parameters unless it is equal to #SOLVEPNP_P3P or #SOLVEPNP_AP3P. In this case,
        ///         the method #SOLVEPNP_EPNP will be used instead.
        /// </remarks>
        public static bool solvePnPRansac(MatOfPoint3f objectPoints, MatOfPoint2f imagePoints, Mat cameraMatrix, MatOfDouble distCoeffs, Mat rvec, Mat tvec, bool useExtrinsicGuess)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();
            Mat objectPoints_mat = objectPoints;
            Mat imagePoints_mat = imagePoints;
            Mat distCoeffs_mat = distCoeffs;
            return geometry_Geometry_solvePnPRansac_15(objectPoints_mat._nativeObj, imagePoints_mat._nativeObj, cameraMatrix._nativeObj, distCoeffs_mat._nativeObj, rvec._nativeObj, tvec._nativeObj, useExtrinsicGuess);

        }

        /// <summary>
        ///  Finds an object pose \f$ {}^{c}\mathbf{T}_o \f$ from 3D-2D point correspondences using the RANSAC scheme to deal with bad matches.
        /// </summary>
        /// <remarks>
        ///  ![Perspective projection, from object to camera frame](pics/pinhole_homogeneous_transformation.jpg){ width=50% }
        /// 
        ///  @see @ref calib3d_solvePnP
        /// </remarks>
        /// <param name="objectPoints">
        /// Array of object points in the object coordinate space, Nx3 1-channel or
        ///  1xN/Nx1 3-channel, where N is the number of points. vector&lt;Point3d&gt; can be also passed here.
        /// </param>
        /// <param name="imagePoints">
        /// Array of corresponding image points, Nx2 1-channel or 1xN/Nx1 2-channel,
        ///  where N is the number of points. vector&lt;Point2d&gt; can be also passed here.
        /// </param>
        /// <param name="cameraMatrix">
        /// Input camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients
        ///  \f$\distcoeffs\f$. If the vector is NULL/empty, the zero distortion coefficients are
        ///  assumed.
        /// </param>
        /// <param name="rvec">
        /// Output rotation vector (see @ref Rodrigues ) that, together with tvec, brings points from
        ///  the model coordinate system to the camera coordinate system.
        /// </param>
        /// <param name="tvec">
        /// Output translation vector.
        /// </param>
        /// <param name="useExtrinsicGuess">
        /// Parameter used for @ref SOLVEPNP_ITERATIVE. If true (1), the function uses
        ///  the provided rvec and tvec values as initial approximations of the rotation and translation
        ///  vectors, respectively, and further optimizes them.
        /// </param>
        /// <param name="iterationsCount">
        /// Number of iterations.
        /// </param>
        /// <param name="reprojectionError">
        /// Inlier threshold value used by the RANSAC procedure. The parameter value
        ///  is the maximum allowed distance between the observed and computed point projections to consider it
        ///  an inlier.
        /// </param>
        /// <param name="confidence">
        /// The probability that the algorithm produces a useful result.
        /// </param>
        /// <param name="inliers">
        /// Output vector that contains indices of inliers in objectPoints and imagePoints .
        /// </param>
        /// <param name="flags">
        /// Method for solving a PnP problem (see @ref solvePnP ).
        /// </param>
        /// <remarks>
        ///  The function estimates an object pose given a set of object points, their corresponding image
        ///  projections, as well as the camera intrinsic matrix and the distortion coefficients. This function finds such
        ///  a pose that minimizes reprojection error, that is, the sum of squared distances between the observed
        ///  projections imagePoints and the projected (using @ref projectPoints ) objectPoints. The use of RANSAC
        ///  makes the function resistant to outliers.
        /// 
        ///  @note
        ///     -   An example of how to use solvePnPRansac for object detection can be found at
        ///          @ref tutorial_real_time_pose
        ///     -   The default method used to estimate the camera pose for the Minimal Sample Sets step
        ///         is #SOLVEPNP_EPNP. Exceptions are:
        ///           - if you choose #SOLVEPNP_P3P or #SOLVEPNP_AP3P, these methods will be used.
        ///           - if the number of input points is equal to 4, #SOLVEPNP_P3P is used.
        ///     -   The method used to estimate the camera pose using all the inliers is defined by the
        ///         flags parameters unless it is equal to #SOLVEPNP_P3P or #SOLVEPNP_AP3P. In this case,
        ///         the method #SOLVEPNP_EPNP will be used instead.
        /// </remarks>
        public static bool solvePnPRansac(MatOfPoint3f objectPoints, MatOfPoint2f imagePoints, Mat cameraMatrix, MatOfDouble distCoeffs, Mat rvec, Mat tvec)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();
            Mat objectPoints_mat = objectPoints;
            Mat imagePoints_mat = imagePoints;
            Mat distCoeffs_mat = distCoeffs;
            return geometry_Geometry_solvePnPRansac_16(objectPoints_mat._nativeObj, imagePoints_mat._nativeObj, cameraMatrix._nativeObj, distCoeffs_mat._nativeObj, rvec._nativeObj, tvec._nativeObj);

        }

        //
        // C++:  bool cv::solvePnPRansac(vector_Point3f objectPoints, vector_Point2f imagePoints, Mat& cameraMatrix, vector_double distCoeffs, Mat& rvec, Mat& tvec, Mat& inliers, UsacParams _params = UsacParams())
        //

        public static bool solvePnPRansac(MatOfPoint3f objectPoints, MatOfPoint2f imagePoints, Mat cameraMatrix, MatOfDouble distCoeffs, Mat rvec, Mat tvec, Mat inliers, UsacParams _params)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();
            inliers?.ThrowIfDisposed();
            _params?.ThrowIfDisposed();
            Mat objectPoints_mat = objectPoints;
            Mat imagePoints_mat = imagePoints;
            Mat distCoeffs_mat = distCoeffs;
            return geometry_Geometry_solvePnPRansac_17(objectPoints_mat._nativeObj, imagePoints_mat._nativeObj, cameraMatrix._nativeObj, distCoeffs_mat._nativeObj, rvec._nativeObj, tvec._nativeObj, inliers._nativeObj, _params.getNativeObjAddr());

        }

        public static bool solvePnPRansac(MatOfPoint3f objectPoints, MatOfPoint2f imagePoints, Mat cameraMatrix, MatOfDouble distCoeffs, Mat rvec, Mat tvec, Mat inliers)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();
            inliers?.ThrowIfDisposed();
            Mat objectPoints_mat = objectPoints;
            Mat imagePoints_mat = imagePoints;
            Mat distCoeffs_mat = distCoeffs;
            return geometry_Geometry_solvePnPRansac_18(objectPoints_mat._nativeObj, imagePoints_mat._nativeObj, cameraMatrix._nativeObj, distCoeffs_mat._nativeObj, rvec._nativeObj, tvec._nativeObj, inliers._nativeObj);

        }

        //
        // C++:  int cv::solveP3P(Mat objectPoints, Mat imagePoints, Mat cameraMatrix, Mat distCoeffs, vector_Mat& rvecs, vector_Mat& tvecs, int flags)
        //

        /// <summary>
        ///  Finds an object pose \f$ {}^{c}\mathbf{T}_o \f$ from **3** 3D-2D point correspondences.
        /// </summary>
        /// <remarks>
        ///  ![Perspective projection, from object to camera frame](pics/pinhole_homogeneous_transformation.jpg){ width=50% }
        /// 
        ///  @see @ref calib3d_solvePnP
        /// </remarks>
        /// <param name="objectPoints">
        /// Array of object points in the object coordinate space, 3x3 1-channel or
        ///  1x3/3x1 3-channel. vector&lt;Point3f&gt; can be also passed here.
        /// </param>
        /// <param name="imagePoints">
        /// Array of corresponding image points, 3x2 1-channel or 1x3/3x1 2-channel.
        ///   vector&lt;Point2f&gt; can be also passed here.
        /// </param>
        /// <param name="cameraMatrix">
        /// Input camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients
        ///  \f$\distcoeffs\f$. If the vector is NULL/empty, the zero distortion coefficients are
        ///  assumed.
        /// </param>
        /// <param name="rvecs">
        /// Output rotation vectors (see @ref Rodrigues ) that, together with tvecs, brings points from
        ///  the model coordinate system to the camera coordinate system. A P3P problem has up to 4 solutions.
        /// </param>
        /// <param name="tvecs">
        /// Output translation vectors.
        /// </param>
        /// <param name="flags">
        /// Method for solving a P3P problem:
        ///  -   @ref SOLVEPNP_P3P Method is based on the paper of Ding, Y., Yang, J., Larsson, V., Olsson, C., &amp; Åstrom, K.
        ///  "Revisiting the P3P Problem" (@cite ding2023revisiting).
        ///  -   @ref SOLVEPNP_AP3P Method is based on the paper of T. Ke and S. Roumeliotis.
        ///  "An Efficient Algebraic Solution to the Perspective-Three-Point Problem" (@cite Ke17).
        /// </param>
        /// <remarks>
        ///  The function estimates the object pose given 3 object points, their corresponding image
        ///  projections, as well as the camera intrinsic matrix and the distortion coefficients.
        /// 
        ///  @note
        ///  The solutions are sorted by reprojection errors (lowest to highest).
        /// </remarks>
        public static int solveP3P(Mat objectPoints, Mat imagePoints, Mat cameraMatrix, Mat distCoeffs, List<Mat> rvecs, List<Mat> tvecs, int flags)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            using Mat rvecs_mat = new Mat();
            using Mat tvecs_mat = new Mat();
            int retVal = geometry_Geometry_solveP3P_10(objectPoints._nativeObj, imagePoints._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvecs_mat._nativeObj, tvecs_mat._nativeObj, flags);
            Converters.Mat_to_vector_Mat(rvecs_mat, rvecs);
            Converters.Mat_to_vector_Mat(tvecs_mat, tvecs);
            return retVal;
        }

        //
        // C++:  void cv::solvePnPRefineLM(Mat objectPoints, Mat imagePoints, Mat cameraMatrix, Mat distCoeffs, Mat& rvec, Mat& tvec, TermCriteria criteria = TermCriteria(TermCriteria::EPS + TermCriteria::COUNT, 20, FLT_EPSILON))
        //

        /// <summary>
        ///  Refine a pose (the translation and the rotation that transform a 3D point expressed in the object coordinate frame
        ///  to the camera coordinate frame) from a 3D-2D point correspondences and starting from an initial solution.
        /// </summary>
        /// <remarks>
        ///  @see @ref calib3d_solvePnP
        /// </remarks>
        /// <param name="objectPoints">
        /// Array of object points in the object coordinate space, Nx3 1-channel or 1xN/Nx1 3-channel,
        ///  where N is the number of points. vector&lt;Point3d&gt; can also be passed here.
        /// </param>
        /// <param name="imagePoints">
        /// Array of corresponding image points, Nx2 1-channel or 1xN/Nx1 2-channel,
        ///  where N is the number of points. vector&lt;Point2d&gt; can also be passed here.
        /// </param>
        /// <param name="cameraMatrix">
        /// Input camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients
        ///  \f$\distcoeffs\f$. If the vector is NULL/empty, the zero distortion coefficients are
        ///  assumed.
        /// </param>
        /// <param name="rvec">
        /// Input/Output rotation vector (see @ref Rodrigues ) that, together with tvec, brings points from
        ///  the model coordinate system to the camera coordinate system. Input values are used as an initial solution.
        /// </param>
        /// <param name="tvec">
        /// Input/Output translation vector. Input values are used as an initial solution.
        /// </param>
        /// <param name="criteria">
        /// Criteria when to stop the Levenberg-Marquard iterative algorithm.
        /// </param>
        /// <remarks>
        ///  The function refines the object pose given at least 3 object points, their corresponding image
        ///  projections, an initial solution for the rotation and translation vector,
        ///  as well as the camera intrinsic matrix and the distortion coefficients.
        ///  The function minimizes the projection error with respect to the rotation and the translation vectors, according
        ///  to a Levenberg-Marquardt iterative minimization @cite Madsen04 @cite Eade13 process.
        /// </remarks>
        public static void solvePnPRefineLM(Mat objectPoints, Mat imagePoints, Mat cameraMatrix, Mat distCoeffs, Mat rvec, Mat tvec, TermCriteria criteria)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();

            geometry_Geometry_solvePnPRefineLM_10(objectPoints._nativeObj, imagePoints._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvec._nativeObj, tvec._nativeObj, criteria.type, criteria.maxCount, criteria.epsilon);

        }

        /// <summary>
        ///  Refine a pose (the translation and the rotation that transform a 3D point expressed in the object coordinate frame
        ///  to the camera coordinate frame) from a 3D-2D point correspondences and starting from an initial solution.
        /// </summary>
        /// <remarks>
        ///  @see @ref calib3d_solvePnP
        /// </remarks>
        /// <param name="objectPoints">
        /// Array of object points in the object coordinate space, Nx3 1-channel or 1xN/Nx1 3-channel,
        ///  where N is the number of points. vector&lt;Point3d&gt; can also be passed here.
        /// </param>
        /// <param name="imagePoints">
        /// Array of corresponding image points, Nx2 1-channel or 1xN/Nx1 2-channel,
        ///  where N is the number of points. vector&lt;Point2d&gt; can also be passed here.
        /// </param>
        /// <param name="cameraMatrix">
        /// Input camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients
        ///  \f$\distcoeffs\f$. If the vector is NULL/empty, the zero distortion coefficients are
        ///  assumed.
        /// </param>
        /// <param name="rvec">
        /// Input/Output rotation vector (see @ref Rodrigues ) that, together with tvec, brings points from
        ///  the model coordinate system to the camera coordinate system. Input values are used as an initial solution.
        /// </param>
        /// <param name="tvec">
        /// Input/Output translation vector. Input values are used as an initial solution.
        /// </param>
        /// <param name="criteria">
        /// Criteria when to stop the Levenberg-Marquard iterative algorithm.
        /// </param>
        /// <remarks>
        ///  The function refines the object pose given at least 3 object points, their corresponding image
        ///  projections, an initial solution for the rotation and translation vector,
        ///  as well as the camera intrinsic matrix and the distortion coefficients.
        ///  The function minimizes the projection error with respect to the rotation and the translation vectors, according
        ///  to a Levenberg-Marquardt iterative minimization @cite Madsen04 @cite Eade13 process.
        /// </remarks>
        public static void solvePnPRefineLM(Mat objectPoints, Mat imagePoints, Mat cameraMatrix, Mat distCoeffs, Mat rvec, Mat tvec)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();

            geometry_Geometry_solvePnPRefineLM_11(objectPoints._nativeObj, imagePoints._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvec._nativeObj, tvec._nativeObj);

        }

        //
        // C++:  void cv::solvePnPRefineVVS(Mat objectPoints, Mat imagePoints, Mat cameraMatrix, Mat distCoeffs, Mat& rvec, Mat& tvec, TermCriteria criteria = TermCriteria(TermCriteria::EPS + TermCriteria::COUNT, 20, FLT_EPSILON), double VVSlambda = 1)
        //

        /// <summary>
        ///  Refine a pose (the translation and the rotation that transform a 3D point expressed in the object coordinate frame
        ///  to the camera coordinate frame) from a 3D-2D point correspondences and starting from an initial solution.
        /// </summary>
        /// <remarks>
        ///  @see @ref calib3d_solvePnP
        /// </remarks>
        /// <param name="objectPoints">
        /// Array of object points in the object coordinate space, Nx3 1-channel or 1xN/Nx1 3-channel,
        ///  where N is the number of points. vector&lt;Point3d&gt; can also be passed here.
        /// </param>
        /// <param name="imagePoints">
        /// Array of corresponding image points, Nx2 1-channel or 1xN/Nx1 2-channel,
        ///  where N is the number of points. vector&lt;Point2d&gt; can also be passed here.
        /// </param>
        /// <param name="cameraMatrix">
        /// Input camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients
        ///  \f$\distcoeffs\f$. If the vector is NULL/empty, the zero distortion coefficients are
        ///  assumed.
        /// </param>
        /// <param name="rvec">
        /// Input/Output rotation vector (see @ref Rodrigues ) that, together with tvec, brings points from
        ///  the model coordinate system to the camera coordinate system. Input values are used as an initial solution.
        /// </param>
        /// <param name="tvec">
        /// Input/Output translation vector. Input values are used as an initial solution.
        /// </param>
        /// <param name="criteria">
        /// Criteria when to stop the Levenberg-Marquard iterative algorithm.
        /// </param>
        /// <param name="VVSlambda">
        /// Gain for the virtual visual servoing control law, equivalent to the \f$\alpha\f$
        ///  gain in the Damped Gauss-Newton formulation.
        /// </param>
        /// <remarks>
        ///  The function refines the object pose given at least 3 object points, their corresponding image
        ///  projections, an initial solution for the rotation and translation vector,
        ///  as well as the camera intrinsic matrix and the distortion coefficients.
        ///  The function minimizes the projection error with respect to the rotation and the translation vectors, using a
        ///  virtual visual servoing (VVS) @cite Chaumette06 @cite Marchand16 scheme.
        /// </remarks>
        public static void solvePnPRefineVVS(Mat objectPoints, Mat imagePoints, Mat cameraMatrix, Mat distCoeffs, Mat rvec, Mat tvec, TermCriteria criteria, double VVSlambda)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();

            geometry_Geometry_solvePnPRefineVVS_10(objectPoints._nativeObj, imagePoints._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvec._nativeObj, tvec._nativeObj, criteria.type, criteria.maxCount, criteria.epsilon, VVSlambda);

        }

        /// <summary>
        ///  Refine a pose (the translation and the rotation that transform a 3D point expressed in the object coordinate frame
        ///  to the camera coordinate frame) from a 3D-2D point correspondences and starting from an initial solution.
        /// </summary>
        /// <remarks>
        ///  @see @ref calib3d_solvePnP
        /// </remarks>
        /// <param name="objectPoints">
        /// Array of object points in the object coordinate space, Nx3 1-channel or 1xN/Nx1 3-channel,
        ///  where N is the number of points. vector&lt;Point3d&gt; can also be passed here.
        /// </param>
        /// <param name="imagePoints">
        /// Array of corresponding image points, Nx2 1-channel or 1xN/Nx1 2-channel,
        ///  where N is the number of points. vector&lt;Point2d&gt; can also be passed here.
        /// </param>
        /// <param name="cameraMatrix">
        /// Input camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients
        ///  \f$\distcoeffs\f$. If the vector is NULL/empty, the zero distortion coefficients are
        ///  assumed.
        /// </param>
        /// <param name="rvec">
        /// Input/Output rotation vector (see @ref Rodrigues ) that, together with tvec, brings points from
        ///  the model coordinate system to the camera coordinate system. Input values are used as an initial solution.
        /// </param>
        /// <param name="tvec">
        /// Input/Output translation vector. Input values are used as an initial solution.
        /// </param>
        /// <param name="criteria">
        /// Criteria when to stop the Levenberg-Marquard iterative algorithm.
        /// </param>
        /// <param name="VVSlambda">
        /// Gain for the virtual visual servoing control law, equivalent to the \f$\alpha\f$
        ///  gain in the Damped Gauss-Newton formulation.
        /// </param>
        /// <remarks>
        ///  The function refines the object pose given at least 3 object points, their corresponding image
        ///  projections, an initial solution for the rotation and translation vector,
        ///  as well as the camera intrinsic matrix and the distortion coefficients.
        ///  The function minimizes the projection error with respect to the rotation and the translation vectors, using a
        ///  virtual visual servoing (VVS) @cite Chaumette06 @cite Marchand16 scheme.
        /// </remarks>
        public static void solvePnPRefineVVS(Mat objectPoints, Mat imagePoints, Mat cameraMatrix, Mat distCoeffs, Mat rvec, Mat tvec, TermCriteria criteria)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();

            geometry_Geometry_solvePnPRefineVVS_11(objectPoints._nativeObj, imagePoints._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvec._nativeObj, tvec._nativeObj, criteria.type, criteria.maxCount, criteria.epsilon);

        }

        /// <summary>
        ///  Refine a pose (the translation and the rotation that transform a 3D point expressed in the object coordinate frame
        ///  to the camera coordinate frame) from a 3D-2D point correspondences and starting from an initial solution.
        /// </summary>
        /// <remarks>
        ///  @see @ref calib3d_solvePnP
        /// </remarks>
        /// <param name="objectPoints">
        /// Array of object points in the object coordinate space, Nx3 1-channel or 1xN/Nx1 3-channel,
        ///  where N is the number of points. vector&lt;Point3d&gt; can also be passed here.
        /// </param>
        /// <param name="imagePoints">
        /// Array of corresponding image points, Nx2 1-channel or 1xN/Nx1 2-channel,
        ///  where N is the number of points. vector&lt;Point2d&gt; can also be passed here.
        /// </param>
        /// <param name="cameraMatrix">
        /// Input camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients
        ///  \f$\distcoeffs\f$. If the vector is NULL/empty, the zero distortion coefficients are
        ///  assumed.
        /// </param>
        /// <param name="rvec">
        /// Input/Output rotation vector (see @ref Rodrigues ) that, together with tvec, brings points from
        ///  the model coordinate system to the camera coordinate system. Input values are used as an initial solution.
        /// </param>
        /// <param name="tvec">
        /// Input/Output translation vector. Input values are used as an initial solution.
        /// </param>
        /// <param name="criteria">
        /// Criteria when to stop the Levenberg-Marquard iterative algorithm.
        /// </param>
        /// <param name="VVSlambda">
        /// Gain for the virtual visual servoing control law, equivalent to the \f$\alpha\f$
        ///  gain in the Damped Gauss-Newton formulation.
        /// </param>
        /// <remarks>
        ///  The function refines the object pose given at least 3 object points, their corresponding image
        ///  projections, an initial solution for the rotation and translation vector,
        ///  as well as the camera intrinsic matrix and the distortion coefficients.
        ///  The function minimizes the projection error with respect to the rotation and the translation vectors, using a
        ///  virtual visual servoing (VVS) @cite Chaumette06 @cite Marchand16 scheme.
        /// </remarks>
        public static void solvePnPRefineVVS(Mat objectPoints, Mat imagePoints, Mat cameraMatrix, Mat distCoeffs, Mat rvec, Mat tvec)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();

            geometry_Geometry_solvePnPRefineVVS_12(objectPoints._nativeObj, imagePoints._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvec._nativeObj, tvec._nativeObj);

        }

        //
        // C++:  int cv::solvePnPGeneric(Mat objectPoints, Mat imagePoints, Mat cameraMatrix, Mat distCoeffs, vector_Mat& rvecs, vector_Mat& tvecs, bool useExtrinsicGuess = false, int flags = SOLVEPNP_ITERATIVE, Mat rvec = Mat(), Mat tvec = Mat(), Mat& reprojectionError = Mat())
        //

        /// <summary>
        ///  Finds an object pose \f$ {}^{c}\mathbf{T}_o \f$ from 3D-2D point correspondences.
        /// </summary>
        /// <remarks>
        ///  ![Perspective projection, from object to camera frame](pics/pinhole_homogeneous_transformation.jpg){ width=50% }
        /// 
        ///  @see @ref calib3d_solvePnP
        /// 
        ///  This function returns a list of all the possible solutions (a solution is a <rotation vector, translation vector>
        ///  couple), depending on the number of input points and the chosen method:
        ///  - P3P methods (@ref SOLVEPNP_P3P, @ref SOLVEPNP_AP3P): 3 or 4 input points. Number of returned solutions can be between 0 and 4 with 3 input points.
        ///  - @ref SOLVEPNP_IPPE Input points must be &gt;= 4 and object points must be coplanar. Returns 2 solutions.
        ///  - @ref SOLVEPNP_IPPE_SQUARE Special case suitable for marker pose estimation.
        ///  Number of input points must be 4 and 2 solutions are returned. Object points must be defined in the following order:
        ///    - point 0: [-squareLength / 2,  squareLength / 2, 0]
        ///    - point 1: [ squareLength / 2,  squareLength / 2, 0]
        ///    - point 2: [ squareLength / 2, -squareLength / 2, 0]
        ///    - point 3: [-squareLength / 2, -squareLength / 2, 0]
        ///  - for all the other flags, number of input points must be &gt;= 4 and object points can be in any configuration.
        ///  Only 1 solution is returned.
        /// </remarks>
        /// <param name="objectPoints">
        /// Array of object points in the object coordinate space, Nx3 1-channel or
        ///  1xN/Nx1 3-channel, where N is the number of points. vector&lt;Point3d&gt; can be also passed here.
        /// </param>
        /// <param name="imagePoints">
        /// Array of corresponding image points, Nx2 1-channel or 1xN/Nx1 2-channel,
        ///  where N is the number of points. vector&lt;Point2d&gt; can be also passed here.
        /// </param>
        /// <param name="cameraMatrix">
        /// Input camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients
        ///  \f$\distcoeffs\f$. If the vector is NULL/empty, the zero distortion coefficients are
        ///  assumed.
        /// </param>
        /// <param name="rvecs">
        /// Vector of output rotation vectors (see @ref Rodrigues ) that, together with tvecs, brings points from
        ///  the model coordinate system to the camera coordinate system.
        /// </param>
        /// <param name="tvecs">
        /// Vector of output translation vectors.
        /// </param>
        /// <param name="useExtrinsicGuess">
        /// Parameter used for #SOLVEPNP_ITERATIVE. If true (1), the function uses
        ///  the provided rvec and tvec values as initial approximations of the rotation and translation
        ///  vectors, respectively, and further optimizes them.
        /// </param>
        /// <param name="flags">
        /// Method for solving a PnP problem: see @ref calib3d_solvePnP_flags
        /// </param>
        /// <param name="rvec">
        /// Rotation vector used to initialize an iterative PnP refinement algorithm, when flag is @ref SOLVEPNP_ITERATIVE
        ///  and useExtrinsicGuess is set to true.
        /// </param>
        /// <param name="tvec">
        /// Translation vector used to initialize an iterative PnP refinement algorithm, when flag is @ref SOLVEPNP_ITERATIVE
        ///  and useExtrinsicGuess is set to true.
        /// </param>
        /// <param name="reprojectionError">
        /// Optional vector of reprojection error, that is the RMS error
        ///  (\f$ \text{RMSE} = \sqrt{\frac{\sum_{i}^{N} \left ( \hat{y_i} - y_i \right )^2}{N}} \f$) between the input image points
        ///  and the 3D object points projected with the estimated pose.
        /// </param>
        /// <remarks>
        ///  More information is described in @ref calib3d_solvePnP
        /// 
        ///  @note
        ///     -   An example of how to use solvePnP for planar augmented reality can be found at
        ///          opencv_source_code/samples/python/plane_ar.py
        ///     -   If you are using Python:
        ///          - Numpy array slices won't work as input because solvePnP requires contiguous
        ///          arrays (enforced by the assertion using cv::Mat::checkVector() around line 55 of
        ///          modules/3d/src/solvepnp.cpp version 2.4.9)
        ///          - The P3P algorithm requires image points to be in an array of shape (N,1,2) due
        ///          to its calling of #undistortPoints (around line 75 of modules/3d/src/solvepnp.cpp version 2.4.9)
        ///          which requires 2-channel information.
        ///          - Thus, given some data D = np.array(...) where D.shape = (N,M), in order to use a subset of
        ///          it as, e.g., imagePoints, one must effectively copy it into a new array: imagePoints =
        ///          np.ascontiguousarray(D[:,:2]).reshape((N,1,2))
        ///     -   The minimum number of points is 4 in the general case. In the case of @ref SOLVEPNP_P3P and @ref SOLVEPNP_AP3P
        ///         methods, it is required to use exactly 4 points (the first 3 points are used to estimate all the solutions
        ///         of the P3P problem, the last one is used to retain the best solution that minimizes the reprojection error).
        ///     -   With @ref SOLVEPNP_ITERATIVE method and `useExtrinsicGuess=true`, the minimum number of points is 3 (3 points
        ///         are sufficient to compute a pose but there are up to 4 solutions). The initial solution should be close to the
        ///         global solution to converge.
        ///     -   With @ref SOLVEPNP_IPPE input points must be &gt;= 4 and object points must be coplanar.
        ///     -   With @ref SOLVEPNP_IPPE_SQUARE this is a special case suitable for marker pose estimation.
        ///         Number of input points must be 4. Object points must be defined in the following order:
        ///           - point 0: [-squareLength / 2,  squareLength / 2, 0]
        ///           - point 1: [ squareLength / 2,  squareLength / 2, 0]
        ///           - point 2: [ squareLength / 2, -squareLength / 2, 0]
        ///           - point 3: [-squareLength / 2, -squareLength / 2, 0]
        ///     -   With @ref SOLVEPNP_SQPNP input points must be &gt;= 3
        /// </remarks>
        public static int solvePnPGeneric(Mat objectPoints, Mat imagePoints, Mat cameraMatrix, Mat distCoeffs, List<Mat> rvecs, List<Mat> tvecs, bool useExtrinsicGuess, int flags, Mat rvec, Mat tvec, Mat reprojectionError)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();
            reprojectionError?.ThrowIfDisposed();
            using Mat rvecs_mat = new Mat();
            using Mat tvecs_mat = new Mat();
            int retVal = geometry_Geometry_solvePnPGeneric_10(objectPoints._nativeObj, imagePoints._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvecs_mat._nativeObj, tvecs_mat._nativeObj, useExtrinsicGuess, flags, rvec._nativeObj, tvec._nativeObj, reprojectionError._nativeObj);
            Converters.Mat_to_vector_Mat(rvecs_mat, rvecs);
            Converters.Mat_to_vector_Mat(tvecs_mat, tvecs);
            return retVal;
        }

        /// <summary>
        ///  Finds an object pose \f$ {}^{c}\mathbf{T}_o \f$ from 3D-2D point correspondences.
        /// </summary>
        /// <remarks>
        ///  ![Perspective projection, from object to camera frame](pics/pinhole_homogeneous_transformation.jpg){ width=50% }
        /// 
        ///  @see @ref calib3d_solvePnP
        /// 
        ///  This function returns a list of all the possible solutions (a solution is a <rotation vector, translation vector>
        ///  couple), depending on the number of input points and the chosen method:
        ///  - P3P methods (@ref SOLVEPNP_P3P, @ref SOLVEPNP_AP3P): 3 or 4 input points. Number of returned solutions can be between 0 and 4 with 3 input points.
        ///  - @ref SOLVEPNP_IPPE Input points must be &gt;= 4 and object points must be coplanar. Returns 2 solutions.
        ///  - @ref SOLVEPNP_IPPE_SQUARE Special case suitable for marker pose estimation.
        ///  Number of input points must be 4 and 2 solutions are returned. Object points must be defined in the following order:
        ///    - point 0: [-squareLength / 2,  squareLength / 2, 0]
        ///    - point 1: [ squareLength / 2,  squareLength / 2, 0]
        ///    - point 2: [ squareLength / 2, -squareLength / 2, 0]
        ///    - point 3: [-squareLength / 2, -squareLength / 2, 0]
        ///  - for all the other flags, number of input points must be &gt;= 4 and object points can be in any configuration.
        ///  Only 1 solution is returned.
        /// </remarks>
        /// <param name="objectPoints">
        /// Array of object points in the object coordinate space, Nx3 1-channel or
        ///  1xN/Nx1 3-channel, where N is the number of points. vector&lt;Point3d&gt; can be also passed here.
        /// </param>
        /// <param name="imagePoints">
        /// Array of corresponding image points, Nx2 1-channel or 1xN/Nx1 2-channel,
        ///  where N is the number of points. vector&lt;Point2d&gt; can be also passed here.
        /// </param>
        /// <param name="cameraMatrix">
        /// Input camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients
        ///  \f$\distcoeffs\f$. If the vector is NULL/empty, the zero distortion coefficients are
        ///  assumed.
        /// </param>
        /// <param name="rvecs">
        /// Vector of output rotation vectors (see @ref Rodrigues ) that, together with tvecs, brings points from
        ///  the model coordinate system to the camera coordinate system.
        /// </param>
        /// <param name="tvecs">
        /// Vector of output translation vectors.
        /// </param>
        /// <param name="useExtrinsicGuess">
        /// Parameter used for #SOLVEPNP_ITERATIVE. If true (1), the function uses
        ///  the provided rvec and tvec values as initial approximations of the rotation and translation
        ///  vectors, respectively, and further optimizes them.
        /// </param>
        /// <param name="flags">
        /// Method for solving a PnP problem: see @ref calib3d_solvePnP_flags
        /// </param>
        /// <param name="rvec">
        /// Rotation vector used to initialize an iterative PnP refinement algorithm, when flag is @ref SOLVEPNP_ITERATIVE
        ///  and useExtrinsicGuess is set to true.
        /// </param>
        /// <param name="tvec">
        /// Translation vector used to initialize an iterative PnP refinement algorithm, when flag is @ref SOLVEPNP_ITERATIVE
        ///  and useExtrinsicGuess is set to true.
        /// </param>
        /// <param name="reprojectionError">
        /// Optional vector of reprojection error, that is the RMS error
        ///  (\f$ \text{RMSE} = \sqrt{\frac{\sum_{i}^{N} \left ( \hat{y_i} - y_i \right )^2}{N}} \f$) between the input image points
        ///  and the 3D object points projected with the estimated pose.
        /// </param>
        /// <remarks>
        ///  More information is described in @ref calib3d_solvePnP
        /// 
        ///  @note
        ///     -   An example of how to use solvePnP for planar augmented reality can be found at
        ///          opencv_source_code/samples/python/plane_ar.py
        ///     -   If you are using Python:
        ///          - Numpy array slices won't work as input because solvePnP requires contiguous
        ///          arrays (enforced by the assertion using cv::Mat::checkVector() around line 55 of
        ///          modules/3d/src/solvepnp.cpp version 2.4.9)
        ///          - The P3P algorithm requires image points to be in an array of shape (N,1,2) due
        ///          to its calling of #undistortPoints (around line 75 of modules/3d/src/solvepnp.cpp version 2.4.9)
        ///          which requires 2-channel information.
        ///          - Thus, given some data D = np.array(...) where D.shape = (N,M), in order to use a subset of
        ///          it as, e.g., imagePoints, one must effectively copy it into a new array: imagePoints =
        ///          np.ascontiguousarray(D[:,:2]).reshape((N,1,2))
        ///     -   The minimum number of points is 4 in the general case. In the case of @ref SOLVEPNP_P3P and @ref SOLVEPNP_AP3P
        ///         methods, it is required to use exactly 4 points (the first 3 points are used to estimate all the solutions
        ///         of the P3P problem, the last one is used to retain the best solution that minimizes the reprojection error).
        ///     -   With @ref SOLVEPNP_ITERATIVE method and `useExtrinsicGuess=true`, the minimum number of points is 3 (3 points
        ///         are sufficient to compute a pose but there are up to 4 solutions). The initial solution should be close to the
        ///         global solution to converge.
        ///     -   With @ref SOLVEPNP_IPPE input points must be &gt;= 4 and object points must be coplanar.
        ///     -   With @ref SOLVEPNP_IPPE_SQUARE this is a special case suitable for marker pose estimation.
        ///         Number of input points must be 4. Object points must be defined in the following order:
        ///           - point 0: [-squareLength / 2,  squareLength / 2, 0]
        ///           - point 1: [ squareLength / 2,  squareLength / 2, 0]
        ///           - point 2: [ squareLength / 2, -squareLength / 2, 0]
        ///           - point 3: [-squareLength / 2, -squareLength / 2, 0]
        ///     -   With @ref SOLVEPNP_SQPNP input points must be &gt;= 3
        /// </remarks>
        public static int solvePnPGeneric(Mat objectPoints, Mat imagePoints, Mat cameraMatrix, Mat distCoeffs, List<Mat> rvecs, List<Mat> tvecs, bool useExtrinsicGuess, int flags, Mat rvec, Mat tvec)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();
            using Mat rvecs_mat = new Mat();
            using Mat tvecs_mat = new Mat();
            int retVal = geometry_Geometry_solvePnPGeneric_11(objectPoints._nativeObj, imagePoints._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvecs_mat._nativeObj, tvecs_mat._nativeObj, useExtrinsicGuess, flags, rvec._nativeObj, tvec._nativeObj);
            Converters.Mat_to_vector_Mat(rvecs_mat, rvecs);
            Converters.Mat_to_vector_Mat(tvecs_mat, tvecs);
            return retVal;
        }

        /// <summary>
        ///  Finds an object pose \f$ {}^{c}\mathbf{T}_o \f$ from 3D-2D point correspondences.
        /// </summary>
        /// <remarks>
        ///  ![Perspective projection, from object to camera frame](pics/pinhole_homogeneous_transformation.jpg){ width=50% }
        /// 
        ///  @see @ref calib3d_solvePnP
        /// 
        ///  This function returns a list of all the possible solutions (a solution is a <rotation vector, translation vector>
        ///  couple), depending on the number of input points and the chosen method:
        ///  - P3P methods (@ref SOLVEPNP_P3P, @ref SOLVEPNP_AP3P): 3 or 4 input points. Number of returned solutions can be between 0 and 4 with 3 input points.
        ///  - @ref SOLVEPNP_IPPE Input points must be &gt;= 4 and object points must be coplanar. Returns 2 solutions.
        ///  - @ref SOLVEPNP_IPPE_SQUARE Special case suitable for marker pose estimation.
        ///  Number of input points must be 4 and 2 solutions are returned. Object points must be defined in the following order:
        ///    - point 0: [-squareLength / 2,  squareLength / 2, 0]
        ///    - point 1: [ squareLength / 2,  squareLength / 2, 0]
        ///    - point 2: [ squareLength / 2, -squareLength / 2, 0]
        ///    - point 3: [-squareLength / 2, -squareLength / 2, 0]
        ///  - for all the other flags, number of input points must be &gt;= 4 and object points can be in any configuration.
        ///  Only 1 solution is returned.
        /// </remarks>
        /// <param name="objectPoints">
        /// Array of object points in the object coordinate space, Nx3 1-channel or
        ///  1xN/Nx1 3-channel, where N is the number of points. vector&lt;Point3d&gt; can be also passed here.
        /// </param>
        /// <param name="imagePoints">
        /// Array of corresponding image points, Nx2 1-channel or 1xN/Nx1 2-channel,
        ///  where N is the number of points. vector&lt;Point2d&gt; can be also passed here.
        /// </param>
        /// <param name="cameraMatrix">
        /// Input camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients
        ///  \f$\distcoeffs\f$. If the vector is NULL/empty, the zero distortion coefficients are
        ///  assumed.
        /// </param>
        /// <param name="rvecs">
        /// Vector of output rotation vectors (see @ref Rodrigues ) that, together with tvecs, brings points from
        ///  the model coordinate system to the camera coordinate system.
        /// </param>
        /// <param name="tvecs">
        /// Vector of output translation vectors.
        /// </param>
        /// <param name="useExtrinsicGuess">
        /// Parameter used for #SOLVEPNP_ITERATIVE. If true (1), the function uses
        ///  the provided rvec and tvec values as initial approximations of the rotation and translation
        ///  vectors, respectively, and further optimizes them.
        /// </param>
        /// <param name="flags">
        /// Method for solving a PnP problem: see @ref calib3d_solvePnP_flags
        /// </param>
        /// <param name="rvec">
        /// Rotation vector used to initialize an iterative PnP refinement algorithm, when flag is @ref SOLVEPNP_ITERATIVE
        ///  and useExtrinsicGuess is set to true.
        /// </param>
        /// <param name="tvec">
        /// Translation vector used to initialize an iterative PnP refinement algorithm, when flag is @ref SOLVEPNP_ITERATIVE
        ///  and useExtrinsicGuess is set to true.
        /// </param>
        /// <param name="reprojectionError">
        /// Optional vector of reprojection error, that is the RMS error
        ///  (\f$ \text{RMSE} = \sqrt{\frac{\sum_{i}^{N} \left ( \hat{y_i} - y_i \right )^2}{N}} \f$) between the input image points
        ///  and the 3D object points projected with the estimated pose.
        /// </param>
        /// <remarks>
        ///  More information is described in @ref calib3d_solvePnP
        /// 
        ///  @note
        ///     -   An example of how to use solvePnP for planar augmented reality can be found at
        ///          opencv_source_code/samples/python/plane_ar.py
        ///     -   If you are using Python:
        ///          - Numpy array slices won't work as input because solvePnP requires contiguous
        ///          arrays (enforced by the assertion using cv::Mat::checkVector() around line 55 of
        ///          modules/3d/src/solvepnp.cpp version 2.4.9)
        ///          - The P3P algorithm requires image points to be in an array of shape (N,1,2) due
        ///          to its calling of #undistortPoints (around line 75 of modules/3d/src/solvepnp.cpp version 2.4.9)
        ///          which requires 2-channel information.
        ///          - Thus, given some data D = np.array(...) where D.shape = (N,M), in order to use a subset of
        ///          it as, e.g., imagePoints, one must effectively copy it into a new array: imagePoints =
        ///          np.ascontiguousarray(D[:,:2]).reshape((N,1,2))
        ///     -   The minimum number of points is 4 in the general case. In the case of @ref SOLVEPNP_P3P and @ref SOLVEPNP_AP3P
        ///         methods, it is required to use exactly 4 points (the first 3 points are used to estimate all the solutions
        ///         of the P3P problem, the last one is used to retain the best solution that minimizes the reprojection error).
        ///     -   With @ref SOLVEPNP_ITERATIVE method and `useExtrinsicGuess=true`, the minimum number of points is 3 (3 points
        ///         are sufficient to compute a pose but there are up to 4 solutions). The initial solution should be close to the
        ///         global solution to converge.
        ///     -   With @ref SOLVEPNP_IPPE input points must be &gt;= 4 and object points must be coplanar.
        ///     -   With @ref SOLVEPNP_IPPE_SQUARE this is a special case suitable for marker pose estimation.
        ///         Number of input points must be 4. Object points must be defined in the following order:
        ///           - point 0: [-squareLength / 2,  squareLength / 2, 0]
        ///           - point 1: [ squareLength / 2,  squareLength / 2, 0]
        ///           - point 2: [ squareLength / 2, -squareLength / 2, 0]
        ///           - point 3: [-squareLength / 2, -squareLength / 2, 0]
        ///     -   With @ref SOLVEPNP_SQPNP input points must be &gt;= 3
        /// </remarks>
        public static int solvePnPGeneric(Mat objectPoints, Mat imagePoints, Mat cameraMatrix, Mat distCoeffs, List<Mat> rvecs, List<Mat> tvecs, bool useExtrinsicGuess, int flags, Mat rvec)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            using Mat rvecs_mat = new Mat();
            using Mat tvecs_mat = new Mat();
            int retVal = geometry_Geometry_solvePnPGeneric_12(objectPoints._nativeObj, imagePoints._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvecs_mat._nativeObj, tvecs_mat._nativeObj, useExtrinsicGuess, flags, rvec._nativeObj);
            Converters.Mat_to_vector_Mat(rvecs_mat, rvecs);
            Converters.Mat_to_vector_Mat(tvecs_mat, tvecs);
            return retVal;
        }

        /// <summary>
        ///  Finds an object pose \f$ {}^{c}\mathbf{T}_o \f$ from 3D-2D point correspondences.
        /// </summary>
        /// <remarks>
        ///  ![Perspective projection, from object to camera frame](pics/pinhole_homogeneous_transformation.jpg){ width=50% }
        /// 
        ///  @see @ref calib3d_solvePnP
        /// 
        ///  This function returns a list of all the possible solutions (a solution is a <rotation vector, translation vector>
        ///  couple), depending on the number of input points and the chosen method:
        ///  - P3P methods (@ref SOLVEPNP_P3P, @ref SOLVEPNP_AP3P): 3 or 4 input points. Number of returned solutions can be between 0 and 4 with 3 input points.
        ///  - @ref SOLVEPNP_IPPE Input points must be &gt;= 4 and object points must be coplanar. Returns 2 solutions.
        ///  - @ref SOLVEPNP_IPPE_SQUARE Special case suitable for marker pose estimation.
        ///  Number of input points must be 4 and 2 solutions are returned. Object points must be defined in the following order:
        ///    - point 0: [-squareLength / 2,  squareLength / 2, 0]
        ///    - point 1: [ squareLength / 2,  squareLength / 2, 0]
        ///    - point 2: [ squareLength / 2, -squareLength / 2, 0]
        ///    - point 3: [-squareLength / 2, -squareLength / 2, 0]
        ///  - for all the other flags, number of input points must be &gt;= 4 and object points can be in any configuration.
        ///  Only 1 solution is returned.
        /// </remarks>
        /// <param name="objectPoints">
        /// Array of object points in the object coordinate space, Nx3 1-channel or
        ///  1xN/Nx1 3-channel, where N is the number of points. vector&lt;Point3d&gt; can be also passed here.
        /// </param>
        /// <param name="imagePoints">
        /// Array of corresponding image points, Nx2 1-channel or 1xN/Nx1 2-channel,
        ///  where N is the number of points. vector&lt;Point2d&gt; can be also passed here.
        /// </param>
        /// <param name="cameraMatrix">
        /// Input camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients
        ///  \f$\distcoeffs\f$. If the vector is NULL/empty, the zero distortion coefficients are
        ///  assumed.
        /// </param>
        /// <param name="rvecs">
        /// Vector of output rotation vectors (see @ref Rodrigues ) that, together with tvecs, brings points from
        ///  the model coordinate system to the camera coordinate system.
        /// </param>
        /// <param name="tvecs">
        /// Vector of output translation vectors.
        /// </param>
        /// <param name="useExtrinsicGuess">
        /// Parameter used for #SOLVEPNP_ITERATIVE. If true (1), the function uses
        ///  the provided rvec and tvec values as initial approximations of the rotation and translation
        ///  vectors, respectively, and further optimizes them.
        /// </param>
        /// <param name="flags">
        /// Method for solving a PnP problem: see @ref calib3d_solvePnP_flags
        /// </param>
        /// <param name="rvec">
        /// Rotation vector used to initialize an iterative PnP refinement algorithm, when flag is @ref SOLVEPNP_ITERATIVE
        ///  and useExtrinsicGuess is set to true.
        /// </param>
        /// <param name="tvec">
        /// Translation vector used to initialize an iterative PnP refinement algorithm, when flag is @ref SOLVEPNP_ITERATIVE
        ///  and useExtrinsicGuess is set to true.
        /// </param>
        /// <param name="reprojectionError">
        /// Optional vector of reprojection error, that is the RMS error
        ///  (\f$ \text{RMSE} = \sqrt{\frac{\sum_{i}^{N} \left ( \hat{y_i} - y_i \right )^2}{N}} \f$) between the input image points
        ///  and the 3D object points projected with the estimated pose.
        /// </param>
        /// <remarks>
        ///  More information is described in @ref calib3d_solvePnP
        /// 
        ///  @note
        ///     -   An example of how to use solvePnP for planar augmented reality can be found at
        ///          opencv_source_code/samples/python/plane_ar.py
        ///     -   If you are using Python:
        ///          - Numpy array slices won't work as input because solvePnP requires contiguous
        ///          arrays (enforced by the assertion using cv::Mat::checkVector() around line 55 of
        ///          modules/3d/src/solvepnp.cpp version 2.4.9)
        ///          - The P3P algorithm requires image points to be in an array of shape (N,1,2) due
        ///          to its calling of #undistortPoints (around line 75 of modules/3d/src/solvepnp.cpp version 2.4.9)
        ///          which requires 2-channel information.
        ///          - Thus, given some data D = np.array(...) where D.shape = (N,M), in order to use a subset of
        ///          it as, e.g., imagePoints, one must effectively copy it into a new array: imagePoints =
        ///          np.ascontiguousarray(D[:,:2]).reshape((N,1,2))
        ///     -   The minimum number of points is 4 in the general case. In the case of @ref SOLVEPNP_P3P and @ref SOLVEPNP_AP3P
        ///         methods, it is required to use exactly 4 points (the first 3 points are used to estimate all the solutions
        ///         of the P3P problem, the last one is used to retain the best solution that minimizes the reprojection error).
        ///     -   With @ref SOLVEPNP_ITERATIVE method and `useExtrinsicGuess=true`, the minimum number of points is 3 (3 points
        ///         are sufficient to compute a pose but there are up to 4 solutions). The initial solution should be close to the
        ///         global solution to converge.
        ///     -   With @ref SOLVEPNP_IPPE input points must be &gt;= 4 and object points must be coplanar.
        ///     -   With @ref SOLVEPNP_IPPE_SQUARE this is a special case suitable for marker pose estimation.
        ///         Number of input points must be 4. Object points must be defined in the following order:
        ///           - point 0: [-squareLength / 2,  squareLength / 2, 0]
        ///           - point 1: [ squareLength / 2,  squareLength / 2, 0]
        ///           - point 2: [ squareLength / 2, -squareLength / 2, 0]
        ///           - point 3: [-squareLength / 2, -squareLength / 2, 0]
        ///     -   With @ref SOLVEPNP_SQPNP input points must be &gt;= 3
        /// </remarks>
        public static int solvePnPGeneric(Mat objectPoints, Mat imagePoints, Mat cameraMatrix, Mat distCoeffs, List<Mat> rvecs, List<Mat> tvecs, bool useExtrinsicGuess, int flags)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            using Mat rvecs_mat = new Mat();
            using Mat tvecs_mat = new Mat();
            int retVal = geometry_Geometry_solvePnPGeneric_13(objectPoints._nativeObj, imagePoints._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvecs_mat._nativeObj, tvecs_mat._nativeObj, useExtrinsicGuess, flags);
            Converters.Mat_to_vector_Mat(rvecs_mat, rvecs);
            Converters.Mat_to_vector_Mat(tvecs_mat, tvecs);
            return retVal;
        }

        /// <summary>
        ///  Finds an object pose \f$ {}^{c}\mathbf{T}_o \f$ from 3D-2D point correspondences.
        /// </summary>
        /// <remarks>
        ///  ![Perspective projection, from object to camera frame](pics/pinhole_homogeneous_transformation.jpg){ width=50% }
        /// 
        ///  @see @ref calib3d_solvePnP
        /// 
        ///  This function returns a list of all the possible solutions (a solution is a <rotation vector, translation vector>
        ///  couple), depending on the number of input points and the chosen method:
        ///  - P3P methods (@ref SOLVEPNP_P3P, @ref SOLVEPNP_AP3P): 3 or 4 input points. Number of returned solutions can be between 0 and 4 with 3 input points.
        ///  - @ref SOLVEPNP_IPPE Input points must be &gt;= 4 and object points must be coplanar. Returns 2 solutions.
        ///  - @ref SOLVEPNP_IPPE_SQUARE Special case suitable for marker pose estimation.
        ///  Number of input points must be 4 and 2 solutions are returned. Object points must be defined in the following order:
        ///    - point 0: [-squareLength / 2,  squareLength / 2, 0]
        ///    - point 1: [ squareLength / 2,  squareLength / 2, 0]
        ///    - point 2: [ squareLength / 2, -squareLength / 2, 0]
        ///    - point 3: [-squareLength / 2, -squareLength / 2, 0]
        ///  - for all the other flags, number of input points must be &gt;= 4 and object points can be in any configuration.
        ///  Only 1 solution is returned.
        /// </remarks>
        /// <param name="objectPoints">
        /// Array of object points in the object coordinate space, Nx3 1-channel or
        ///  1xN/Nx1 3-channel, where N is the number of points. vector&lt;Point3d&gt; can be also passed here.
        /// </param>
        /// <param name="imagePoints">
        /// Array of corresponding image points, Nx2 1-channel or 1xN/Nx1 2-channel,
        ///  where N is the number of points. vector&lt;Point2d&gt; can be also passed here.
        /// </param>
        /// <param name="cameraMatrix">
        /// Input camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients
        ///  \f$\distcoeffs\f$. If the vector is NULL/empty, the zero distortion coefficients are
        ///  assumed.
        /// </param>
        /// <param name="rvecs">
        /// Vector of output rotation vectors (see @ref Rodrigues ) that, together with tvecs, brings points from
        ///  the model coordinate system to the camera coordinate system.
        /// </param>
        /// <param name="tvecs">
        /// Vector of output translation vectors.
        /// </param>
        /// <param name="useExtrinsicGuess">
        /// Parameter used for #SOLVEPNP_ITERATIVE. If true (1), the function uses
        ///  the provided rvec and tvec values as initial approximations of the rotation and translation
        ///  vectors, respectively, and further optimizes them.
        /// </param>
        /// <param name="flags">
        /// Method for solving a PnP problem: see @ref calib3d_solvePnP_flags
        /// </param>
        /// <param name="rvec">
        /// Rotation vector used to initialize an iterative PnP refinement algorithm, when flag is @ref SOLVEPNP_ITERATIVE
        ///  and useExtrinsicGuess is set to true.
        /// </param>
        /// <param name="tvec">
        /// Translation vector used to initialize an iterative PnP refinement algorithm, when flag is @ref SOLVEPNP_ITERATIVE
        ///  and useExtrinsicGuess is set to true.
        /// </param>
        /// <param name="reprojectionError">
        /// Optional vector of reprojection error, that is the RMS error
        ///  (\f$ \text{RMSE} = \sqrt{\frac{\sum_{i}^{N} \left ( \hat{y_i} - y_i \right )^2}{N}} \f$) between the input image points
        ///  and the 3D object points projected with the estimated pose.
        /// </param>
        /// <remarks>
        ///  More information is described in @ref calib3d_solvePnP
        /// 
        ///  @note
        ///     -   An example of how to use solvePnP for planar augmented reality can be found at
        ///          opencv_source_code/samples/python/plane_ar.py
        ///     -   If you are using Python:
        ///          - Numpy array slices won't work as input because solvePnP requires contiguous
        ///          arrays (enforced by the assertion using cv::Mat::checkVector() around line 55 of
        ///          modules/3d/src/solvepnp.cpp version 2.4.9)
        ///          - The P3P algorithm requires image points to be in an array of shape (N,1,2) due
        ///          to its calling of #undistortPoints (around line 75 of modules/3d/src/solvepnp.cpp version 2.4.9)
        ///          which requires 2-channel information.
        ///          - Thus, given some data D = np.array(...) where D.shape = (N,M), in order to use a subset of
        ///          it as, e.g., imagePoints, one must effectively copy it into a new array: imagePoints =
        ///          np.ascontiguousarray(D[:,:2]).reshape((N,1,2))
        ///     -   The minimum number of points is 4 in the general case. In the case of @ref SOLVEPNP_P3P and @ref SOLVEPNP_AP3P
        ///         methods, it is required to use exactly 4 points (the first 3 points are used to estimate all the solutions
        ///         of the P3P problem, the last one is used to retain the best solution that minimizes the reprojection error).
        ///     -   With @ref SOLVEPNP_ITERATIVE method and `useExtrinsicGuess=true`, the minimum number of points is 3 (3 points
        ///         are sufficient to compute a pose but there are up to 4 solutions). The initial solution should be close to the
        ///         global solution to converge.
        ///     -   With @ref SOLVEPNP_IPPE input points must be &gt;= 4 and object points must be coplanar.
        ///     -   With @ref SOLVEPNP_IPPE_SQUARE this is a special case suitable for marker pose estimation.
        ///         Number of input points must be 4. Object points must be defined in the following order:
        ///           - point 0: [-squareLength / 2,  squareLength / 2, 0]
        ///           - point 1: [ squareLength / 2,  squareLength / 2, 0]
        ///           - point 2: [ squareLength / 2, -squareLength / 2, 0]
        ///           - point 3: [-squareLength / 2, -squareLength / 2, 0]
        ///     -   With @ref SOLVEPNP_SQPNP input points must be &gt;= 3
        /// </remarks>
        public static int solvePnPGeneric(Mat objectPoints, Mat imagePoints, Mat cameraMatrix, Mat distCoeffs, List<Mat> rvecs, List<Mat> tvecs, bool useExtrinsicGuess)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            using Mat rvecs_mat = new Mat();
            using Mat tvecs_mat = new Mat();
            int retVal = geometry_Geometry_solvePnPGeneric_14(objectPoints._nativeObj, imagePoints._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvecs_mat._nativeObj, tvecs_mat._nativeObj, useExtrinsicGuess);
            Converters.Mat_to_vector_Mat(rvecs_mat, rvecs);
            Converters.Mat_to_vector_Mat(tvecs_mat, tvecs);
            return retVal;
        }

        /// <summary>
        ///  Finds an object pose \f$ {}^{c}\mathbf{T}_o \f$ from 3D-2D point correspondences.
        /// </summary>
        /// <remarks>
        ///  ![Perspective projection, from object to camera frame](pics/pinhole_homogeneous_transformation.jpg){ width=50% }
        /// 
        ///  @see @ref calib3d_solvePnP
        /// 
        ///  This function returns a list of all the possible solutions (a solution is a <rotation vector, translation vector>
        ///  couple), depending on the number of input points and the chosen method:
        ///  - P3P methods (@ref SOLVEPNP_P3P, @ref SOLVEPNP_AP3P): 3 or 4 input points. Number of returned solutions can be between 0 and 4 with 3 input points.
        ///  - @ref SOLVEPNP_IPPE Input points must be &gt;= 4 and object points must be coplanar. Returns 2 solutions.
        ///  - @ref SOLVEPNP_IPPE_SQUARE Special case suitable for marker pose estimation.
        ///  Number of input points must be 4 and 2 solutions are returned. Object points must be defined in the following order:
        ///    - point 0: [-squareLength / 2,  squareLength / 2, 0]
        ///    - point 1: [ squareLength / 2,  squareLength / 2, 0]
        ///    - point 2: [ squareLength / 2, -squareLength / 2, 0]
        ///    - point 3: [-squareLength / 2, -squareLength / 2, 0]
        ///  - for all the other flags, number of input points must be &gt;= 4 and object points can be in any configuration.
        ///  Only 1 solution is returned.
        /// </remarks>
        /// <param name="objectPoints">
        /// Array of object points in the object coordinate space, Nx3 1-channel or
        ///  1xN/Nx1 3-channel, where N is the number of points. vector&lt;Point3d&gt; can be also passed here.
        /// </param>
        /// <param name="imagePoints">
        /// Array of corresponding image points, Nx2 1-channel or 1xN/Nx1 2-channel,
        ///  where N is the number of points. vector&lt;Point2d&gt; can be also passed here.
        /// </param>
        /// <param name="cameraMatrix">
        /// Input camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients
        ///  \f$\distcoeffs\f$. If the vector is NULL/empty, the zero distortion coefficients are
        ///  assumed.
        /// </param>
        /// <param name="rvecs">
        /// Vector of output rotation vectors (see @ref Rodrigues ) that, together with tvecs, brings points from
        ///  the model coordinate system to the camera coordinate system.
        /// </param>
        /// <param name="tvecs">
        /// Vector of output translation vectors.
        /// </param>
        /// <param name="useExtrinsicGuess">
        /// Parameter used for #SOLVEPNP_ITERATIVE. If true (1), the function uses
        ///  the provided rvec and tvec values as initial approximations of the rotation and translation
        ///  vectors, respectively, and further optimizes them.
        /// </param>
        /// <param name="flags">
        /// Method for solving a PnP problem: see @ref calib3d_solvePnP_flags
        /// </param>
        /// <param name="rvec">
        /// Rotation vector used to initialize an iterative PnP refinement algorithm, when flag is @ref SOLVEPNP_ITERATIVE
        ///  and useExtrinsicGuess is set to true.
        /// </param>
        /// <param name="tvec">
        /// Translation vector used to initialize an iterative PnP refinement algorithm, when flag is @ref SOLVEPNP_ITERATIVE
        ///  and useExtrinsicGuess is set to true.
        /// </param>
        /// <param name="reprojectionError">
        /// Optional vector of reprojection error, that is the RMS error
        ///  (\f$ \text{RMSE} = \sqrt{\frac{\sum_{i}^{N} \left ( \hat{y_i} - y_i \right )^2}{N}} \f$) between the input image points
        ///  and the 3D object points projected with the estimated pose.
        /// </param>
        /// <remarks>
        ///  More information is described in @ref calib3d_solvePnP
        /// 
        ///  @note
        ///     -   An example of how to use solvePnP for planar augmented reality can be found at
        ///          opencv_source_code/samples/python/plane_ar.py
        ///     -   If you are using Python:
        ///          - Numpy array slices won't work as input because solvePnP requires contiguous
        ///          arrays (enforced by the assertion using cv::Mat::checkVector() around line 55 of
        ///          modules/3d/src/solvepnp.cpp version 2.4.9)
        ///          - The P3P algorithm requires image points to be in an array of shape (N,1,2) due
        ///          to its calling of #undistortPoints (around line 75 of modules/3d/src/solvepnp.cpp version 2.4.9)
        ///          which requires 2-channel information.
        ///          - Thus, given some data D = np.array(...) where D.shape = (N,M), in order to use a subset of
        ///          it as, e.g., imagePoints, one must effectively copy it into a new array: imagePoints =
        ///          np.ascontiguousarray(D[:,:2]).reshape((N,1,2))
        ///     -   The minimum number of points is 4 in the general case. In the case of @ref SOLVEPNP_P3P and @ref SOLVEPNP_AP3P
        ///         methods, it is required to use exactly 4 points (the first 3 points are used to estimate all the solutions
        ///         of the P3P problem, the last one is used to retain the best solution that minimizes the reprojection error).
        ///     -   With @ref SOLVEPNP_ITERATIVE method and `useExtrinsicGuess=true`, the minimum number of points is 3 (3 points
        ///         are sufficient to compute a pose but there are up to 4 solutions). The initial solution should be close to the
        ///         global solution to converge.
        ///     -   With @ref SOLVEPNP_IPPE input points must be &gt;= 4 and object points must be coplanar.
        ///     -   With @ref SOLVEPNP_IPPE_SQUARE this is a special case suitable for marker pose estimation.
        ///         Number of input points must be 4. Object points must be defined in the following order:
        ///           - point 0: [-squareLength / 2,  squareLength / 2, 0]
        ///           - point 1: [ squareLength / 2,  squareLength / 2, 0]
        ///           - point 2: [ squareLength / 2, -squareLength / 2, 0]
        ///           - point 3: [-squareLength / 2, -squareLength / 2, 0]
        ///     -   With @ref SOLVEPNP_SQPNP input points must be &gt;= 3
        /// </remarks>
        public static int solvePnPGeneric(Mat objectPoints, Mat imagePoints, Mat cameraMatrix, Mat distCoeffs, List<Mat> rvecs, List<Mat> tvecs)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            using Mat rvecs_mat = new Mat();
            using Mat tvecs_mat = new Mat();
            int retVal = geometry_Geometry_solvePnPGeneric_15(objectPoints._nativeObj, imagePoints._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvecs_mat._nativeObj, tvecs_mat._nativeObj);
            Converters.Mat_to_vector_Mat(rvecs_mat, rvecs);
            Converters.Mat_to_vector_Mat(tvecs_mat, tvecs);
            return retVal;
        }

        //
        // C++:  void cv::convertPointsToHomogeneous(Mat src, Mat& dst, int dtype = -1)
        //

        /// <summary>
        ///  Converts points from Euclidean to homogeneous space.
        /// </summary>
        /// <param name="src">
        /// Input vector of N-dimensional points.
        /// </param>
        /// <param name="dst">
        /// Output vector of N+1-dimensional points.
        /// </param>
        /// <param name="dtype">
        /// The desired output array depth (either CV_32F or CV_64F are currently supported).
        ///      If it's -1, then it's set automatically to CV_32F or CV_64F, depending on the input depth.
        /// </param>
        /// <remarks>
        ///  The function converts points from Euclidean to homogeneous space by appending 1's to the tuple of
        ///  point coordinates. That is, each point (x1, x2, ..., xn) is converted to (x1, x2, ..., xn, 1).
        /// </remarks>
        public static void convertPointsToHomogeneous(Mat src, Mat dst, int dtype)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            geometry_Geometry_convertPointsToHomogeneous_10(src._nativeObj, dst._nativeObj, dtype);

        }

        /// <summary>
        ///  Converts points from Euclidean to homogeneous space.
        /// </summary>
        /// <param name="src">
        /// Input vector of N-dimensional points.
        /// </param>
        /// <param name="dst">
        /// Output vector of N+1-dimensional points.
        /// </param>
        /// <param name="dtype">
        /// The desired output array depth (either CV_32F or CV_64F are currently supported).
        ///      If it's -1, then it's set automatically to CV_32F or CV_64F, depending on the input depth.
        /// </param>
        /// <remarks>
        ///  The function converts points from Euclidean to homogeneous space by appending 1's to the tuple of
        ///  point coordinates. That is, each point (x1, x2, ..., xn) is converted to (x1, x2, ..., xn, 1).
        /// </remarks>
        public static void convertPointsToHomogeneous(Mat src, Mat dst)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            geometry_Geometry_convertPointsToHomogeneous_11(src._nativeObj, dst._nativeObj);

        }

        //
        // C++:  void cv::convertPointsFromHomogeneous(Mat src, Mat& dst, int dtype = -1)
        //

        /// <summary>
        ///  Converts points from homogeneous to Euclidean space.
        /// </summary>
        /// <param name="src">
        /// Input vector of N-dimensional points.
        /// </param>
        /// <param name="dst">
        /// Output vector of N-1-dimensional points.
        /// </param>
        /// <param name="dtype">
        /// The desired output array depth (either CV_32F or CV_64F are currently supported).
        ///      If it's -1, then it's set automatically to CV_32F or CV_64F, depending on the input depth.
        /// </param>
        /// <remarks>
        ///  The function converts points homogeneous to Euclidean space using perspective projection. That is,
        ///  each point (x1, x2, ... x(n-1), xn) is converted to (x1/xn, x2/xn, ..., x(n-1)/xn). When xn=0, the
        ///  output point coordinates will be (0,0,0,...).
        /// </remarks>
        public static void convertPointsFromHomogeneous(Mat src, Mat dst, int dtype)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            geometry_Geometry_convertPointsFromHomogeneous_10(src._nativeObj, dst._nativeObj, dtype);

        }

        /// <summary>
        ///  Converts points from homogeneous to Euclidean space.
        /// </summary>
        /// <param name="src">
        /// Input vector of N-dimensional points.
        /// </param>
        /// <param name="dst">
        /// Output vector of N-1-dimensional points.
        /// </param>
        /// <param name="dtype">
        /// The desired output array depth (either CV_32F or CV_64F are currently supported).
        ///      If it's -1, then it's set automatically to CV_32F or CV_64F, depending on the input depth.
        /// </param>
        /// <remarks>
        ///  The function converts points homogeneous to Euclidean space using perspective projection. That is,
        ///  each point (x1, x2, ... x(n-1), xn) is converted to (x1/xn, x2/xn, ..., x(n-1)/xn). When xn=0, the
        ///  output point coordinates will be (0,0,0,...).
        /// </remarks>
        public static void convertPointsFromHomogeneous(Mat src, Mat dst)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            geometry_Geometry_convertPointsFromHomogeneous_11(src._nativeObj, dst._nativeObj);

        }

        //
        // C++:  Mat cv::findFundamentalMat(vector_Point2f points1, vector_Point2f points2, int method, double ransacReprojThreshold, double confidence, int maxIters, Mat& mask = Mat())
        //

        /// <summary>
        ///  Calculates a fundamental matrix from the corresponding points in two images.
        /// </summary>
        /// <param name="points1">
        /// Array of N points from the first image. The point coordinates should be
        ///  floating-point (single or double precision).
        /// </param>
        /// <param name="points2">
        /// Array of the second image points of the same size and format as points1 .
        /// </param>
        /// <param name="method">
        /// Method for computing a fundamental matrix.
        ///  -   @ref FM_7POINT for a 7-point algorithm. \f$N = 7\f$
        ///  -   @ref FM_8POINT for an 8-point algorithm. \f$N \ge 8\f$
        ///  -   @ref FM_RANSAC for the RANSAC algorithm. \f$N \ge 8\f$
        ///  -   @ref FM_LMEDS for the LMedS algorithm. \f$N \ge 8\f$
        /// </param>
        /// <param name="ransacReprojThreshold">
        /// Parameter used only for RANSAC. It is the maximum distance from a point to an epipolar
        ///  line in pixels, beyond which the point is considered an outlier and is not used for computing the
        ///  final fundamental matrix. It can be set to something like 1-3, depending on the accuracy of the
        ///  point localization, image resolution, and the image noise.
        /// </param>
        /// <param name="confidence">
        /// Parameter used for the RANSAC and LMedS methods only. It specifies a desirable level
        ///  of confidence (probability) that the estimated matrix is correct.
        /// </param>
        /// <param name="mask">
        /// optional output mask
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of robust method iterations.
        /// </param>
        /// <remarks>
        ///  The epipolar geometry is described by the following equation:
        /// 
        ///  \f[[p_2; 1]^T F [p_1; 1] = 0\f]
        /// 
        ///  where \f$F\f$ is a fundamental matrix, \f$p_1\f$ and \f$p_2\f$ are corresponding points in the first and the
        ///  second images, respectively.
        /// 
        ///  The function calculates the fundamental matrix using one of four methods listed above and returns
        ///  the found fundamental matrix. Normally just one matrix is found. But in case of the 7-point
        ///  algorithm, the function may return up to 3 solutions ( \f$9 \times 3\f$ matrix that stores all 3
        ///  matrices sequentially).
        /// 
        ///  The calculated fundamental matrix may be passed further to #computeCorrespondEpilines that finds the
        ///  epipolar lines corresponding to the specified points. It can also be passed to
        ///  #stereoRectifyUncalibrated to compute the rectification transformation. :
        /// </remarks>
        /// <code language="c++">
        ///      // Example. Estimation of fundamental matrix using the RANSAC algorithm
        ///      int point_count = 100;
        ///      vector<Point2f> points1(point_count);
        ///      vector<Point2f> points2(point_count);
        /// 
        ///      // initialize the points here ...
        ///      for( int i = 0; i < point_count; i++ )
        ///      {
        ///          points1[i] = ...;
        ///          points2[i] = ...;
        ///      }
        /// 
        ///      Mat fundamental_matrix =
        ///       findFundamentalMat(points1, points2, FM_RANSAC, 3, 0.99);
        /// </code>
        public static Mat findFundamentalMat(MatOfPoint2f points1, MatOfPoint2f points2, int method, double ransacReprojThreshold, double confidence, int maxIters, Mat mask)
        {
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            Mat points1_mat = points1;
            Mat points2_mat = points2;
            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_findFundamentalMat_10(points1_mat._nativeObj, points2_mat._nativeObj, method, ransacReprojThreshold, confidence, maxIters, mask._nativeObj)));

        }

        /// <summary>
        ///  Calculates a fundamental matrix from the corresponding points in two images.
        /// </summary>
        /// <param name="points1">
        /// Array of N points from the first image. The point coordinates should be
        ///  floating-point (single or double precision).
        /// </param>
        /// <param name="points2">
        /// Array of the second image points of the same size and format as points1 .
        /// </param>
        /// <param name="method">
        /// Method for computing a fundamental matrix.
        ///  -   @ref FM_7POINT for a 7-point algorithm. \f$N = 7\f$
        ///  -   @ref FM_8POINT for an 8-point algorithm. \f$N \ge 8\f$
        ///  -   @ref FM_RANSAC for the RANSAC algorithm. \f$N \ge 8\f$
        ///  -   @ref FM_LMEDS for the LMedS algorithm. \f$N \ge 8\f$
        /// </param>
        /// <param name="ransacReprojThreshold">
        /// Parameter used only for RANSAC. It is the maximum distance from a point to an epipolar
        ///  line in pixels, beyond which the point is considered an outlier and is not used for computing the
        ///  final fundamental matrix. It can be set to something like 1-3, depending on the accuracy of the
        ///  point localization, image resolution, and the image noise.
        /// </param>
        /// <param name="confidence">
        /// Parameter used for the RANSAC and LMedS methods only. It specifies a desirable level
        ///  of confidence (probability) that the estimated matrix is correct.
        /// </param>
        /// <param name="mask">
        /// optional output mask
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of robust method iterations.
        /// </param>
        /// <remarks>
        ///  The epipolar geometry is described by the following equation:
        /// 
        ///  \f[[p_2; 1]^T F [p_1; 1] = 0\f]
        /// 
        ///  where \f$F\f$ is a fundamental matrix, \f$p_1\f$ and \f$p_2\f$ are corresponding points in the first and the
        ///  second images, respectively.
        /// 
        ///  The function calculates the fundamental matrix using one of four methods listed above and returns
        ///  the found fundamental matrix. Normally just one matrix is found. But in case of the 7-point
        ///  algorithm, the function may return up to 3 solutions ( \f$9 \times 3\f$ matrix that stores all 3
        ///  matrices sequentially).
        /// 
        ///  The calculated fundamental matrix may be passed further to #computeCorrespondEpilines that finds the
        ///  epipolar lines corresponding to the specified points. It can also be passed to
        ///  #stereoRectifyUncalibrated to compute the rectification transformation. :
        /// </remarks>
        /// <code language="c++">
        ///      // Example. Estimation of fundamental matrix using the RANSAC algorithm
        ///      int point_count = 100;
        ///      vector<Point2f> points1(point_count);
        ///      vector<Point2f> points2(point_count);
        /// 
        ///      // initialize the points here ...
        ///      for( int i = 0; i < point_count; i++ )
        ///      {
        ///          points1[i] = ...;
        ///          points2[i] = ...;
        ///      }
        /// 
        ///      Mat fundamental_matrix =
        ///       findFundamentalMat(points1, points2, FM_RANSAC, 3, 0.99);
        /// </code>
        public static Mat findFundamentalMat(MatOfPoint2f points1, MatOfPoint2f points2, int method, double ransacReprojThreshold, double confidence, int maxIters)
        {
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();
            Mat points1_mat = points1;
            Mat points2_mat = points2;
            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_findFundamentalMat_11(points1_mat._nativeObj, points2_mat._nativeObj, method, ransacReprojThreshold, confidence, maxIters)));

        }

        //
        // C++:  Mat cv::findFundamentalMat(vector_Point2f points1, vector_Point2f points2, int method = FM_RANSAC, double ransacReprojThreshold = 3., double confidence = 0.99, Mat& mask = Mat())
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static Mat findFundamentalMat(MatOfPoint2f points1, MatOfPoint2f points2, int method, double ransacReprojThreshold, double confidence, Mat mask)
        {
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            Mat points1_mat = points1;
            Mat points2_mat = points2;
            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_findFundamentalMat_12(points1_mat._nativeObj, points2_mat._nativeObj, method, ransacReprojThreshold, confidence, mask._nativeObj)));

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static Mat findFundamentalMat(MatOfPoint2f points1, MatOfPoint2f points2, int method, double ransacReprojThreshold, double confidence)
        {
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();
            Mat points1_mat = points1;
            Mat points2_mat = points2;
            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_findFundamentalMat_13(points1_mat._nativeObj, points2_mat._nativeObj, method, ransacReprojThreshold, confidence)));

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static Mat findFundamentalMat(MatOfPoint2f points1, MatOfPoint2f points2, int method, double ransacReprojThreshold)
        {
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();
            Mat points1_mat = points1;
            Mat points2_mat = points2;
            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_findFundamentalMat_14(points1_mat._nativeObj, points2_mat._nativeObj, method, ransacReprojThreshold)));

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static Mat findFundamentalMat(MatOfPoint2f points1, MatOfPoint2f points2, int method)
        {
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();
            Mat points1_mat = points1;
            Mat points2_mat = points2;
            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_findFundamentalMat_15(points1_mat._nativeObj, points2_mat._nativeObj, method)));

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static Mat findFundamentalMat(MatOfPoint2f points1, MatOfPoint2f points2)
        {
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();
            Mat points1_mat = points1;
            Mat points2_mat = points2;
            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_findFundamentalMat_16(points1_mat._nativeObj, points2_mat._nativeObj)));

        }

        //
        // C++:  Mat cv::findFundamentalMat(vector_Point2f points1, vector_Point2f points2, Mat& mask, UsacParams _params)
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static Mat findFundamentalMat(MatOfPoint2f points1, MatOfPoint2f points2, Mat mask, UsacParams _params)
        {
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            _params?.ThrowIfDisposed();
            Mat points1_mat = points1;
            Mat points2_mat = points2;
            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_findFundamentalMat_17(points1_mat._nativeObj, points2_mat._nativeObj, mask._nativeObj, _params.getNativeObjAddr())));

        }

        //
        // C++:  Mat cv::findEssentialMat(Mat points1, Mat points2, Mat cameraMatrix, int method = RANSAC, double prob = 0.999, double threshold = 1.0, int maxIters = 1000, Mat& mask = Mat())
        //

        /// <summary>
        ///  Calculates an essential matrix from the corresponding points in two images.
        /// </summary>
        /// <param name="points1">
        /// Array of N (N &gt;= 5) 2D points from the first image. The point coordinates should
        ///  be floating-point (single or double precision).
        /// </param>
        /// <param name="points2">
        /// Array of the second image points of the same size and format as points1.
        /// </param>
        /// <param name="cameraMatrix">
        /// Camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        ///  Note that this function assumes that points1 and points2 are feature points from cameras with the
        ///  same camera intrinsic matrix. If this assumption does not hold for your use case, use another
        ///  function overload or #undistortPoints with `P = cv::NoArray()` for both cameras to transform image
        ///  points to normalized image coordinates, which are valid for the identity camera intrinsic matrix.
        ///  When passing these coordinates, pass the identity matrix for this parameter.
        /// </param>
        /// <param name="method">
        /// Method for computing an essential matrix.
        ///  -   @ref RANSAC for the RANSAC algorithm.
        ///  -   @ref LMEDS for the LMedS algorithm.
        /// </param>
        /// <param name="prob">
        /// Parameter used for the RANSAC or LMedS methods only. It specifies a desirable level of
        ///  confidence (probability) that the estimated matrix is correct.
        /// </param>
        /// <param name="threshold">
        /// Parameter used for RANSAC. It is the maximum distance from a point to an epipolar
        ///  line in pixels, beyond which the point is considered an outlier and is not used for computing the
        ///  final fundamental matrix. It can be set to something like 1-3, depending on the accuracy of the
        ///  point localization, image resolution, and the image noise.
        /// </param>
        /// <param name="mask">
        /// Output array of N elements, every element of which is set to 0 for outliers and to 1
        ///  for the other points. The array is computed only in the RANSAC and LMedS methods.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of robust method iterations.
        /// </param>
        /// <remarks>
        ///  This function estimates essential matrix based on the five-point algorithm solver in @cite Nister03 .
        ///  @cite SteweniusCFS is also a related. The epipolar geometry is described by the following equation:
        /// 
        ///  \f[[p_2; 1]^T K^{-T} E K^{-1} [p_1; 1] = 0\f]
        /// 
        ///  where \f$E\f$ is an essential matrix, \f$p_1\f$ and \f$p_2\f$ are corresponding points in the first and the
        ///  second images, respectively. The result of this function may be passed further to
        ///  #decomposeEssentialMat or #recoverPose to recover the relative pose between cameras.
        /// </remarks>
        public static Mat findEssentialMat(Mat points1, Mat points2, Mat cameraMatrix, int method, double prob, double threshold, int maxIters, Mat mask)
        {
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_findEssentialMat_10(points1._nativeObj, points2._nativeObj, cameraMatrix._nativeObj, method, prob, threshold, maxIters, mask._nativeObj)));

        }

        /// <summary>
        ///  Calculates an essential matrix from the corresponding points in two images.
        /// </summary>
        /// <param name="points1">
        /// Array of N (N &gt;= 5) 2D points from the first image. The point coordinates should
        ///  be floating-point (single or double precision).
        /// </param>
        /// <param name="points2">
        /// Array of the second image points of the same size and format as points1.
        /// </param>
        /// <param name="cameraMatrix">
        /// Camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        ///  Note that this function assumes that points1 and points2 are feature points from cameras with the
        ///  same camera intrinsic matrix. If this assumption does not hold for your use case, use another
        ///  function overload or #undistortPoints with `P = cv::NoArray()` for both cameras to transform image
        ///  points to normalized image coordinates, which are valid for the identity camera intrinsic matrix.
        ///  When passing these coordinates, pass the identity matrix for this parameter.
        /// </param>
        /// <param name="method">
        /// Method for computing an essential matrix.
        ///  -   @ref RANSAC for the RANSAC algorithm.
        ///  -   @ref LMEDS for the LMedS algorithm.
        /// </param>
        /// <param name="prob">
        /// Parameter used for the RANSAC or LMedS methods only. It specifies a desirable level of
        ///  confidence (probability) that the estimated matrix is correct.
        /// </param>
        /// <param name="threshold">
        /// Parameter used for RANSAC. It is the maximum distance from a point to an epipolar
        ///  line in pixels, beyond which the point is considered an outlier and is not used for computing the
        ///  final fundamental matrix. It can be set to something like 1-3, depending on the accuracy of the
        ///  point localization, image resolution, and the image noise.
        /// </param>
        /// <param name="mask">
        /// Output array of N elements, every element of which is set to 0 for outliers and to 1
        ///  for the other points. The array is computed only in the RANSAC and LMedS methods.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of robust method iterations.
        /// </param>
        /// <remarks>
        ///  This function estimates essential matrix based on the five-point algorithm solver in @cite Nister03 .
        ///  @cite SteweniusCFS is also a related. The epipolar geometry is described by the following equation:
        /// 
        ///  \f[[p_2; 1]^T K^{-T} E K^{-1} [p_1; 1] = 0\f]
        /// 
        ///  where \f$E\f$ is an essential matrix, \f$p_1\f$ and \f$p_2\f$ are corresponding points in the first and the
        ///  second images, respectively. The result of this function may be passed further to
        ///  #decomposeEssentialMat or #recoverPose to recover the relative pose between cameras.
        /// </remarks>
        public static Mat findEssentialMat(Mat points1, Mat points2, Mat cameraMatrix, int method, double prob, double threshold, int maxIters)
        {
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_findEssentialMat_11(points1._nativeObj, points2._nativeObj, cameraMatrix._nativeObj, method, prob, threshold, maxIters)));

        }

        /// <summary>
        ///  Calculates an essential matrix from the corresponding points in two images.
        /// </summary>
        /// <param name="points1">
        /// Array of N (N &gt;= 5) 2D points from the first image. The point coordinates should
        ///  be floating-point (single or double precision).
        /// </param>
        /// <param name="points2">
        /// Array of the second image points of the same size and format as points1.
        /// </param>
        /// <param name="cameraMatrix">
        /// Camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        ///  Note that this function assumes that points1 and points2 are feature points from cameras with the
        ///  same camera intrinsic matrix. If this assumption does not hold for your use case, use another
        ///  function overload or #undistortPoints with `P = cv::NoArray()` for both cameras to transform image
        ///  points to normalized image coordinates, which are valid for the identity camera intrinsic matrix.
        ///  When passing these coordinates, pass the identity matrix for this parameter.
        /// </param>
        /// <param name="method">
        /// Method for computing an essential matrix.
        ///  -   @ref RANSAC for the RANSAC algorithm.
        ///  -   @ref LMEDS for the LMedS algorithm.
        /// </param>
        /// <param name="prob">
        /// Parameter used for the RANSAC or LMedS methods only. It specifies a desirable level of
        ///  confidence (probability) that the estimated matrix is correct.
        /// </param>
        /// <param name="threshold">
        /// Parameter used for RANSAC. It is the maximum distance from a point to an epipolar
        ///  line in pixels, beyond which the point is considered an outlier and is not used for computing the
        ///  final fundamental matrix. It can be set to something like 1-3, depending on the accuracy of the
        ///  point localization, image resolution, and the image noise.
        /// </param>
        /// <param name="mask">
        /// Output array of N elements, every element of which is set to 0 for outliers and to 1
        ///  for the other points. The array is computed only in the RANSAC and LMedS methods.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of robust method iterations.
        /// </param>
        /// <remarks>
        ///  This function estimates essential matrix based on the five-point algorithm solver in @cite Nister03 .
        ///  @cite SteweniusCFS is also a related. The epipolar geometry is described by the following equation:
        /// 
        ///  \f[[p_2; 1]^T K^{-T} E K^{-1} [p_1; 1] = 0\f]
        /// 
        ///  where \f$E\f$ is an essential matrix, \f$p_1\f$ and \f$p_2\f$ are corresponding points in the first and the
        ///  second images, respectively. The result of this function may be passed further to
        ///  #decomposeEssentialMat or #recoverPose to recover the relative pose between cameras.
        /// </remarks>
        public static Mat findEssentialMat(Mat points1, Mat points2, Mat cameraMatrix, int method, double prob, double threshold)
        {
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_findEssentialMat_12(points1._nativeObj, points2._nativeObj, cameraMatrix._nativeObj, method, prob, threshold)));

        }

        /// <summary>
        ///  Calculates an essential matrix from the corresponding points in two images.
        /// </summary>
        /// <param name="points1">
        /// Array of N (N &gt;= 5) 2D points from the first image. The point coordinates should
        ///  be floating-point (single or double precision).
        /// </param>
        /// <param name="points2">
        /// Array of the second image points of the same size and format as points1.
        /// </param>
        /// <param name="cameraMatrix">
        /// Camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        ///  Note that this function assumes that points1 and points2 are feature points from cameras with the
        ///  same camera intrinsic matrix. If this assumption does not hold for your use case, use another
        ///  function overload or #undistortPoints with `P = cv::NoArray()` for both cameras to transform image
        ///  points to normalized image coordinates, which are valid for the identity camera intrinsic matrix.
        ///  When passing these coordinates, pass the identity matrix for this parameter.
        /// </param>
        /// <param name="method">
        /// Method for computing an essential matrix.
        ///  -   @ref RANSAC for the RANSAC algorithm.
        ///  -   @ref LMEDS for the LMedS algorithm.
        /// </param>
        /// <param name="prob">
        /// Parameter used for the RANSAC or LMedS methods only. It specifies a desirable level of
        ///  confidence (probability) that the estimated matrix is correct.
        /// </param>
        /// <param name="threshold">
        /// Parameter used for RANSAC. It is the maximum distance from a point to an epipolar
        ///  line in pixels, beyond which the point is considered an outlier and is not used for computing the
        ///  final fundamental matrix. It can be set to something like 1-3, depending on the accuracy of the
        ///  point localization, image resolution, and the image noise.
        /// </param>
        /// <param name="mask">
        /// Output array of N elements, every element of which is set to 0 for outliers and to 1
        ///  for the other points. The array is computed only in the RANSAC and LMedS methods.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of robust method iterations.
        /// </param>
        /// <remarks>
        ///  This function estimates essential matrix based on the five-point algorithm solver in @cite Nister03 .
        ///  @cite SteweniusCFS is also a related. The epipolar geometry is described by the following equation:
        /// 
        ///  \f[[p_2; 1]^T K^{-T} E K^{-1} [p_1; 1] = 0\f]
        /// 
        ///  where \f$E\f$ is an essential matrix, \f$p_1\f$ and \f$p_2\f$ are corresponding points in the first and the
        ///  second images, respectively. The result of this function may be passed further to
        ///  #decomposeEssentialMat or #recoverPose to recover the relative pose between cameras.
        /// </remarks>
        public static Mat findEssentialMat(Mat points1, Mat points2, Mat cameraMatrix, int method, double prob)
        {
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_findEssentialMat_13(points1._nativeObj, points2._nativeObj, cameraMatrix._nativeObj, method, prob)));

        }

        /// <summary>
        ///  Calculates an essential matrix from the corresponding points in two images.
        /// </summary>
        /// <param name="points1">
        /// Array of N (N &gt;= 5) 2D points from the first image. The point coordinates should
        ///  be floating-point (single or double precision).
        /// </param>
        /// <param name="points2">
        /// Array of the second image points of the same size and format as points1.
        /// </param>
        /// <param name="cameraMatrix">
        /// Camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        ///  Note that this function assumes that points1 and points2 are feature points from cameras with the
        ///  same camera intrinsic matrix. If this assumption does not hold for your use case, use another
        ///  function overload or #undistortPoints with `P = cv::NoArray()` for both cameras to transform image
        ///  points to normalized image coordinates, which are valid for the identity camera intrinsic matrix.
        ///  When passing these coordinates, pass the identity matrix for this parameter.
        /// </param>
        /// <param name="method">
        /// Method for computing an essential matrix.
        ///  -   @ref RANSAC for the RANSAC algorithm.
        ///  -   @ref LMEDS for the LMedS algorithm.
        /// </param>
        /// <param name="prob">
        /// Parameter used for the RANSAC or LMedS methods only. It specifies a desirable level of
        ///  confidence (probability) that the estimated matrix is correct.
        /// </param>
        /// <param name="threshold">
        /// Parameter used for RANSAC. It is the maximum distance from a point to an epipolar
        ///  line in pixels, beyond which the point is considered an outlier and is not used for computing the
        ///  final fundamental matrix. It can be set to something like 1-3, depending on the accuracy of the
        ///  point localization, image resolution, and the image noise.
        /// </param>
        /// <param name="mask">
        /// Output array of N elements, every element of which is set to 0 for outliers and to 1
        ///  for the other points. The array is computed only in the RANSAC and LMedS methods.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of robust method iterations.
        /// </param>
        /// <remarks>
        ///  This function estimates essential matrix based on the five-point algorithm solver in @cite Nister03 .
        ///  @cite SteweniusCFS is also a related. The epipolar geometry is described by the following equation:
        /// 
        ///  \f[[p_2; 1]^T K^{-T} E K^{-1} [p_1; 1] = 0\f]
        /// 
        ///  where \f$E\f$ is an essential matrix, \f$p_1\f$ and \f$p_2\f$ are corresponding points in the first and the
        ///  second images, respectively. The result of this function may be passed further to
        ///  #decomposeEssentialMat or #recoverPose to recover the relative pose between cameras.
        /// </remarks>
        public static Mat findEssentialMat(Mat points1, Mat points2, Mat cameraMatrix, int method)
        {
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_findEssentialMat_14(points1._nativeObj, points2._nativeObj, cameraMatrix._nativeObj, method)));

        }

        /// <summary>
        ///  Calculates an essential matrix from the corresponding points in two images.
        /// </summary>
        /// <param name="points1">
        /// Array of N (N &gt;= 5) 2D points from the first image. The point coordinates should
        ///  be floating-point (single or double precision).
        /// </param>
        /// <param name="points2">
        /// Array of the second image points of the same size and format as points1.
        /// </param>
        /// <param name="cameraMatrix">
        /// Camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        ///  Note that this function assumes that points1 and points2 are feature points from cameras with the
        ///  same camera intrinsic matrix. If this assumption does not hold for your use case, use another
        ///  function overload or #undistortPoints with `P = cv::NoArray()` for both cameras to transform image
        ///  points to normalized image coordinates, which are valid for the identity camera intrinsic matrix.
        ///  When passing these coordinates, pass the identity matrix for this parameter.
        /// </param>
        /// <param name="method">
        /// Method for computing an essential matrix.
        ///  -   @ref RANSAC for the RANSAC algorithm.
        ///  -   @ref LMEDS for the LMedS algorithm.
        /// </param>
        /// <param name="prob">
        /// Parameter used for the RANSAC or LMedS methods only. It specifies a desirable level of
        ///  confidence (probability) that the estimated matrix is correct.
        /// </param>
        /// <param name="threshold">
        /// Parameter used for RANSAC. It is the maximum distance from a point to an epipolar
        ///  line in pixels, beyond which the point is considered an outlier and is not used for computing the
        ///  final fundamental matrix. It can be set to something like 1-3, depending on the accuracy of the
        ///  point localization, image resolution, and the image noise.
        /// </param>
        /// <param name="mask">
        /// Output array of N elements, every element of which is set to 0 for outliers and to 1
        ///  for the other points. The array is computed only in the RANSAC and LMedS methods.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of robust method iterations.
        /// </param>
        /// <remarks>
        ///  This function estimates essential matrix based on the five-point algorithm solver in @cite Nister03 .
        ///  @cite SteweniusCFS is also a related. The epipolar geometry is described by the following equation:
        /// 
        ///  \f[[p_2; 1]^T K^{-T} E K^{-1} [p_1; 1] = 0\f]
        /// 
        ///  where \f$E\f$ is an essential matrix, \f$p_1\f$ and \f$p_2\f$ are corresponding points in the first and the
        ///  second images, respectively. The result of this function may be passed further to
        ///  #decomposeEssentialMat or #recoverPose to recover the relative pose between cameras.
        /// </remarks>
        public static Mat findEssentialMat(Mat points1, Mat points2, Mat cameraMatrix)
        {
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_findEssentialMat_15(points1._nativeObj, points2._nativeObj, cameraMatrix._nativeObj)));

        }

        //
        // C++:  Mat cv::findEssentialMat(Mat points1, Mat points2, double focal = 1.0, Point2d pp = Point2d(0, 0), int method = RANSAC, double prob = 0.999, double threshold = 1.0, int maxIters = 1000, Mat& mask = Mat())
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="points1">
        /// Array of N (N &gt;= 5) 2D points from the first image. The point coordinates should
        ///  be floating-point (single or double precision).
        /// </param>
        /// <param name="points2">
        /// Array of the second image points of the same size and format as points1 .
        /// </param>
        /// <param name="focal">
        /// focal length of the camera. Note that this function assumes that points1 and points2
        ///  are feature points from cameras with same focal length and principal point.
        /// </param>
        /// <param name="pp">
        /// principal point of the camera.
        /// </param>
        /// <param name="method">
        /// Method for computing a fundamental matrix.
        ///  -   @ref RANSAC for the RANSAC algorithm.
        ///  -   @ref LMEDS for the LMedS algorithm.
        /// </param>
        /// <param name="threshold">
        /// Parameter used for RANSAC. It is the maximum distance from a point to an epipolar
        ///  line in pixels, beyond which the point is considered an outlier and is not used for computing the
        ///  final fundamental matrix. It can be set to something like 1-3, depending on the accuracy of the
        ///  point localization, image resolution, and the image noise.
        /// </param>
        /// <param name="prob">
        /// Parameter used for the RANSAC or LMedS methods only. It specifies a desirable level of
        ///  confidence (probability) that the estimated matrix is correct.
        /// </param>
        /// <param name="mask">
        /// Output array of N elements, every element of which is set to 0 for outliers and to 1
        ///  for the other points. The array is computed only in the RANSAC and LMedS methods.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of robust method iterations.
        /// </param>
        /// <remarks>
        ///  This function differs from the one above that it computes camera intrinsic matrix from focal length and
        ///  principal point:
        /// 
        ///  \f[A =
        ///  \begin{bmatrix}
        ///  f & 0 & x_{pp}  \\
        ///  0 & f & y_{pp}  \\
        ///  0 & 0 & 1
        ///  \end{bmatrix}\f]
        /// </remarks>
        public static Mat findEssentialMat(Mat points1, Mat points2, double focal, Point pp, int method, double prob, double threshold, int maxIters, Mat mask)
        {
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_findEssentialMat_16(points1._nativeObj, points2._nativeObj, focal, pp.x, pp.y, method, prob, threshold, maxIters, mask._nativeObj)));

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="points1">
        /// Array of N (N &gt;= 5) 2D points from the first image. The point coordinates should
        ///  be floating-point (single or double precision).
        /// </param>
        /// <param name="points2">
        /// Array of the second image points of the same size and format as points1 .
        /// </param>
        /// <param name="focal">
        /// focal length of the camera. Note that this function assumes that points1 and points2
        ///  are feature points from cameras with same focal length and principal point.
        /// </param>
        /// <param name="pp">
        /// principal point of the camera.
        /// </param>
        /// <param name="method">
        /// Method for computing a fundamental matrix.
        ///  -   @ref RANSAC for the RANSAC algorithm.
        ///  -   @ref LMEDS for the LMedS algorithm.
        /// </param>
        /// <param name="threshold">
        /// Parameter used for RANSAC. It is the maximum distance from a point to an epipolar
        ///  line in pixels, beyond which the point is considered an outlier and is not used for computing the
        ///  final fundamental matrix. It can be set to something like 1-3, depending on the accuracy of the
        ///  point localization, image resolution, and the image noise.
        /// </param>
        /// <param name="prob">
        /// Parameter used for the RANSAC or LMedS methods only. It specifies a desirable level of
        ///  confidence (probability) that the estimated matrix is correct.
        /// </param>
        /// <param name="mask">
        /// Output array of N elements, every element of which is set to 0 for outliers and to 1
        ///  for the other points. The array is computed only in the RANSAC and LMedS methods.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of robust method iterations.
        /// </param>
        /// <remarks>
        ///  This function differs from the one above that it computes camera intrinsic matrix from focal length and
        ///  principal point:
        /// 
        ///  \f[A =
        ///  \begin{bmatrix}
        ///  f & 0 & x_{pp}  \\
        ///  0 & f & y_{pp}  \\
        ///  0 & 0 & 1
        ///  \end{bmatrix}\f]
        /// </remarks>
        public static Mat findEssentialMat(Mat points1, Mat points2, double focal, Point pp, int method, double prob, double threshold, int maxIters)
        {
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_findEssentialMat_17(points1._nativeObj, points2._nativeObj, focal, pp.x, pp.y, method, prob, threshold, maxIters)));

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="points1">
        /// Array of N (N &gt;= 5) 2D points from the first image. The point coordinates should
        ///  be floating-point (single or double precision).
        /// </param>
        /// <param name="points2">
        /// Array of the second image points of the same size and format as points1 .
        /// </param>
        /// <param name="focal">
        /// focal length of the camera. Note that this function assumes that points1 and points2
        ///  are feature points from cameras with same focal length and principal point.
        /// </param>
        /// <param name="pp">
        /// principal point of the camera.
        /// </param>
        /// <param name="method">
        /// Method for computing a fundamental matrix.
        ///  -   @ref RANSAC for the RANSAC algorithm.
        ///  -   @ref LMEDS for the LMedS algorithm.
        /// </param>
        /// <param name="threshold">
        /// Parameter used for RANSAC. It is the maximum distance from a point to an epipolar
        ///  line in pixels, beyond which the point is considered an outlier and is not used for computing the
        ///  final fundamental matrix. It can be set to something like 1-3, depending on the accuracy of the
        ///  point localization, image resolution, and the image noise.
        /// </param>
        /// <param name="prob">
        /// Parameter used for the RANSAC or LMedS methods only. It specifies a desirable level of
        ///  confidence (probability) that the estimated matrix is correct.
        /// </param>
        /// <param name="mask">
        /// Output array of N elements, every element of which is set to 0 for outliers and to 1
        ///  for the other points. The array is computed only in the RANSAC and LMedS methods.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of robust method iterations.
        /// </param>
        /// <remarks>
        ///  This function differs from the one above that it computes camera intrinsic matrix from focal length and
        ///  principal point:
        /// 
        ///  \f[A =
        ///  \begin{bmatrix}
        ///  f & 0 & x_{pp}  \\
        ///  0 & f & y_{pp}  \\
        ///  0 & 0 & 1
        ///  \end{bmatrix}\f]
        /// </remarks>
        public static Mat findEssentialMat(Mat points1, Mat points2, double focal, Point pp, int method, double prob, double threshold)
        {
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_findEssentialMat_18(points1._nativeObj, points2._nativeObj, focal, pp.x, pp.y, method, prob, threshold)));

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="points1">
        /// Array of N (N &gt;= 5) 2D points from the first image. The point coordinates should
        ///  be floating-point (single or double precision).
        /// </param>
        /// <param name="points2">
        /// Array of the second image points of the same size and format as points1 .
        /// </param>
        /// <param name="focal">
        /// focal length of the camera. Note that this function assumes that points1 and points2
        ///  are feature points from cameras with same focal length and principal point.
        /// </param>
        /// <param name="pp">
        /// principal point of the camera.
        /// </param>
        /// <param name="method">
        /// Method for computing a fundamental matrix.
        ///  -   @ref RANSAC for the RANSAC algorithm.
        ///  -   @ref LMEDS for the LMedS algorithm.
        /// </param>
        /// <param name="threshold">
        /// Parameter used for RANSAC. It is the maximum distance from a point to an epipolar
        ///  line in pixels, beyond which the point is considered an outlier and is not used for computing the
        ///  final fundamental matrix. It can be set to something like 1-3, depending on the accuracy of the
        ///  point localization, image resolution, and the image noise.
        /// </param>
        /// <param name="prob">
        /// Parameter used for the RANSAC or LMedS methods only. It specifies a desirable level of
        ///  confidence (probability) that the estimated matrix is correct.
        /// </param>
        /// <param name="mask">
        /// Output array of N elements, every element of which is set to 0 for outliers and to 1
        ///  for the other points. The array is computed only in the RANSAC and LMedS methods.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of robust method iterations.
        /// </param>
        /// <remarks>
        ///  This function differs from the one above that it computes camera intrinsic matrix from focal length and
        ///  principal point:
        /// 
        ///  \f[A =
        ///  \begin{bmatrix}
        ///  f & 0 & x_{pp}  \\
        ///  0 & f & y_{pp}  \\
        ///  0 & 0 & 1
        ///  \end{bmatrix}\f]
        /// </remarks>
        public static Mat findEssentialMat(Mat points1, Mat points2, double focal, Point pp, int method, double prob)
        {
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_findEssentialMat_19(points1._nativeObj, points2._nativeObj, focal, pp.x, pp.y, method, prob)));

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="points1">
        /// Array of N (N &gt;= 5) 2D points from the first image. The point coordinates should
        ///  be floating-point (single or double precision).
        /// </param>
        /// <param name="points2">
        /// Array of the second image points of the same size and format as points1 .
        /// </param>
        /// <param name="focal">
        /// focal length of the camera. Note that this function assumes that points1 and points2
        ///  are feature points from cameras with same focal length and principal point.
        /// </param>
        /// <param name="pp">
        /// principal point of the camera.
        /// </param>
        /// <param name="method">
        /// Method for computing a fundamental matrix.
        ///  -   @ref RANSAC for the RANSAC algorithm.
        ///  -   @ref LMEDS for the LMedS algorithm.
        /// </param>
        /// <param name="threshold">
        /// Parameter used for RANSAC. It is the maximum distance from a point to an epipolar
        ///  line in pixels, beyond which the point is considered an outlier and is not used for computing the
        ///  final fundamental matrix. It can be set to something like 1-3, depending on the accuracy of the
        ///  point localization, image resolution, and the image noise.
        /// </param>
        /// <param name="prob">
        /// Parameter used for the RANSAC or LMedS methods only. It specifies a desirable level of
        ///  confidence (probability) that the estimated matrix is correct.
        /// </param>
        /// <param name="mask">
        /// Output array of N elements, every element of which is set to 0 for outliers and to 1
        ///  for the other points. The array is computed only in the RANSAC and LMedS methods.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of robust method iterations.
        /// </param>
        /// <remarks>
        ///  This function differs from the one above that it computes camera intrinsic matrix from focal length and
        ///  principal point:
        /// 
        ///  \f[A =
        ///  \begin{bmatrix}
        ///  f & 0 & x_{pp}  \\
        ///  0 & f & y_{pp}  \\
        ///  0 & 0 & 1
        ///  \end{bmatrix}\f]
        /// </remarks>
        public static Mat findEssentialMat(Mat points1, Mat points2, double focal, Point pp, int method)
        {
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_findEssentialMat_110(points1._nativeObj, points2._nativeObj, focal, pp.x, pp.y, method)));

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="points1">
        /// Array of N (N &gt;= 5) 2D points from the first image. The point coordinates should
        ///  be floating-point (single or double precision).
        /// </param>
        /// <param name="points2">
        /// Array of the second image points of the same size and format as points1 .
        /// </param>
        /// <param name="focal">
        /// focal length of the camera. Note that this function assumes that points1 and points2
        ///  are feature points from cameras with same focal length and principal point.
        /// </param>
        /// <param name="pp">
        /// principal point of the camera.
        /// </param>
        /// <param name="method">
        /// Method for computing a fundamental matrix.
        ///  -   @ref RANSAC for the RANSAC algorithm.
        ///  -   @ref LMEDS for the LMedS algorithm.
        /// </param>
        /// <param name="threshold">
        /// Parameter used for RANSAC. It is the maximum distance from a point to an epipolar
        ///  line in pixels, beyond which the point is considered an outlier and is not used for computing the
        ///  final fundamental matrix. It can be set to something like 1-3, depending on the accuracy of the
        ///  point localization, image resolution, and the image noise.
        /// </param>
        /// <param name="prob">
        /// Parameter used for the RANSAC or LMedS methods only. It specifies a desirable level of
        ///  confidence (probability) that the estimated matrix is correct.
        /// </param>
        /// <param name="mask">
        /// Output array of N elements, every element of which is set to 0 for outliers and to 1
        ///  for the other points. The array is computed only in the RANSAC and LMedS methods.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of robust method iterations.
        /// </param>
        /// <remarks>
        ///  This function differs from the one above that it computes camera intrinsic matrix from focal length and
        ///  principal point:
        /// 
        ///  \f[A =
        ///  \begin{bmatrix}
        ///  f & 0 & x_{pp}  \\
        ///  0 & f & y_{pp}  \\
        ///  0 & 0 & 1
        ///  \end{bmatrix}\f]
        /// </remarks>
        public static Mat findEssentialMat(Mat points1, Mat points2, double focal, Point pp)
        {
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_findEssentialMat_111(points1._nativeObj, points2._nativeObj, focal, pp.x, pp.y)));

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="points1">
        /// Array of N (N &gt;= 5) 2D points from the first image. The point coordinates should
        ///  be floating-point (single or double precision).
        /// </param>
        /// <param name="points2">
        /// Array of the second image points of the same size and format as points1 .
        /// </param>
        /// <param name="focal">
        /// focal length of the camera. Note that this function assumes that points1 and points2
        ///  are feature points from cameras with same focal length and principal point.
        /// </param>
        /// <param name="pp">
        /// principal point of the camera.
        /// </param>
        /// <param name="method">
        /// Method for computing a fundamental matrix.
        ///  -   @ref RANSAC for the RANSAC algorithm.
        ///  -   @ref LMEDS for the LMedS algorithm.
        /// </param>
        /// <param name="threshold">
        /// Parameter used for RANSAC. It is the maximum distance from a point to an epipolar
        ///  line in pixels, beyond which the point is considered an outlier and is not used for computing the
        ///  final fundamental matrix. It can be set to something like 1-3, depending on the accuracy of the
        ///  point localization, image resolution, and the image noise.
        /// </param>
        /// <param name="prob">
        /// Parameter used for the RANSAC or LMedS methods only. It specifies a desirable level of
        ///  confidence (probability) that the estimated matrix is correct.
        /// </param>
        /// <param name="mask">
        /// Output array of N elements, every element of which is set to 0 for outliers and to 1
        ///  for the other points. The array is computed only in the RANSAC and LMedS methods.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of robust method iterations.
        /// </param>
        /// <remarks>
        ///  This function differs from the one above that it computes camera intrinsic matrix from focal length and
        ///  principal point:
        /// 
        ///  \f[A =
        ///  \begin{bmatrix}
        ///  f & 0 & x_{pp}  \\
        ///  0 & f & y_{pp}  \\
        ///  0 & 0 & 1
        ///  \end{bmatrix}\f]
        /// </remarks>
        public static Mat findEssentialMat(Mat points1, Mat points2, double focal)
        {
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_findEssentialMat_112(points1._nativeObj, points2._nativeObj, focal)));

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="points1">
        /// Array of N (N &gt;= 5) 2D points from the first image. The point coordinates should
        ///  be floating-point (single or double precision).
        /// </param>
        /// <param name="points2">
        /// Array of the second image points of the same size and format as points1 .
        /// </param>
        /// <param name="focal">
        /// focal length of the camera. Note that this function assumes that points1 and points2
        ///  are feature points from cameras with same focal length and principal point.
        /// </param>
        /// <param name="pp">
        /// principal point of the camera.
        /// </param>
        /// <param name="method">
        /// Method for computing a fundamental matrix.
        ///  -   @ref RANSAC for the RANSAC algorithm.
        ///  -   @ref LMEDS for the LMedS algorithm.
        /// </param>
        /// <param name="threshold">
        /// Parameter used for RANSAC. It is the maximum distance from a point to an epipolar
        ///  line in pixels, beyond which the point is considered an outlier and is not used for computing the
        ///  final fundamental matrix. It can be set to something like 1-3, depending on the accuracy of the
        ///  point localization, image resolution, and the image noise.
        /// </param>
        /// <param name="prob">
        /// Parameter used for the RANSAC or LMedS methods only. It specifies a desirable level of
        ///  confidence (probability) that the estimated matrix is correct.
        /// </param>
        /// <param name="mask">
        /// Output array of N elements, every element of which is set to 0 for outliers and to 1
        ///  for the other points. The array is computed only in the RANSAC and LMedS methods.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of robust method iterations.
        /// </param>
        /// <remarks>
        ///  This function differs from the one above that it computes camera intrinsic matrix from focal length and
        ///  principal point:
        /// 
        ///  \f[A =
        ///  \begin{bmatrix}
        ///  f & 0 & x_{pp}  \\
        ///  0 & f & y_{pp}  \\
        ///  0 & 0 & 1
        ///  \end{bmatrix}\f]
        /// </remarks>
        public static Mat findEssentialMat(Mat points1, Mat points2)
        {
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_findEssentialMat_113(points1._nativeObj, points2._nativeObj)));

        }

        //
        // C++:  Mat cv::findEssentialMat(Mat points1, Mat points2, Mat cameraMatrix1, Mat distCoeffs1, Mat cameraMatrix2, Mat distCoeffs2, int method = RANSAC, double prob = 0.999, double threshold = 1.0, Mat& mask = Mat())
        //

        /// <summary>
        ///  Calculates an essential matrix from the corresponding points in two images from potentially two different cameras.
        /// </summary>
        /// <param name="points1">
        /// Array of N (N &gt;= 5) 2D points from the first image. The point coordinates should
        ///  be floating-point (single or double precision).
        /// </param>
        /// <param name="points2">
        /// Array of the second image points of the same size and format as points1.
        /// </param>
        /// <param name="cameraMatrix1">
        /// Camera matrix for the first camera \f$K = \vecthreethree{f_x}{0}{c_x}{0}{f_y}{c_y}{0}{0}{1}\f$ .
        /// </param>
        /// <param name="cameraMatrix2">
        /// Camera matrix for the second camera \f$K = \vecthreethree{f_x}{0}{c_x}{0}{f_y}{c_y}{0}{0}{1}\f$ .
        /// </param>
        /// <param name="distCoeffs1">
        /// Input vector of distortion coefficients for the first camera
        ///  \f$(k_1, k_2, p_1, p_2[, k_3[, k_4, k_5, k_6[, s_1, s_2, s_3, s_4[, \tau_x, \tau_y]]]])\f$
        ///  of 4, 5, 8, 12 or 14 elements. If the vector is NULL/empty, the zero distortion coefficients are assumed.
        /// </param>
        /// <param name="distCoeffs2">
        /// Input vector of distortion coefficients for the second camera
        ///  \f$(k_1, k_2, p_1, p_2[, k_3[, k_4, k_5, k_6[, s_1, s_2, s_3, s_4[, \tau_x, \tau_y]]]])\f$
        ///  of 4, 5, 8, 12 or 14 elements. If the vector is NULL/empty, the zero distortion coefficients are assumed.
        /// </param>
        /// <param name="method">
        /// Method for computing an essential matrix.
        ///  -   @ref RANSAC for the RANSAC algorithm.
        ///  -   @ref LMEDS for the LMedS algorithm.
        /// </param>
        /// <param name="prob">
        /// Parameter used for the RANSAC or LMedS methods only. It specifies a desirable level of
        ///  confidence (probability) that the estimated matrix is correct.
        /// </param>
        /// <param name="threshold">
        /// Parameter used for RANSAC. It is the maximum distance from a point to an epipolar
        ///  line in pixels, beyond which the point is considered an outlier and is not used for computing the
        ///  final fundamental matrix. It can be set to something like 1-3, depending on the accuracy of the
        ///  point localization, image resolution, and the image noise.
        /// </param>
        /// <param name="mask">
        /// Output array of N elements, every element of which is set to 0 for outliers and to 1
        ///  for the other points. The array is computed only in the RANSAC and LMedS methods.
        /// </param>
        /// <remarks>
        ///  This function estimates essential matrix based on the five-point algorithm solver in @cite Nister03 .
        ///  @cite SteweniusCFS is also a related. The epipolar geometry is described by the following equation:
        /// 
        ///  \f[[p_2; 1]^T K^{-T} E K^{-1} [p_1; 1] = 0\f]
        /// 
        ///  where \f$E\f$ is an essential matrix, \f$p_1\f$ and \f$p_2\f$ are corresponding points in the first and the
        ///  second images, respectively. The result of this function may be passed further to
        ///  #decomposeEssentialMat or  #recoverPose to recover the relative pose between cameras.
        /// </remarks>
        public static Mat findEssentialMat(Mat points1, Mat points2, Mat cameraMatrix1, Mat distCoeffs1, Mat cameraMatrix2, Mat distCoeffs2, int method, double prob, double threshold, Mat mask)
        {
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();
            cameraMatrix1?.ThrowIfDisposed();
            distCoeffs1?.ThrowIfDisposed();
            cameraMatrix2?.ThrowIfDisposed();
            distCoeffs2?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_findEssentialMat_114(points1._nativeObj, points2._nativeObj, cameraMatrix1._nativeObj, distCoeffs1._nativeObj, cameraMatrix2._nativeObj, distCoeffs2._nativeObj, method, prob, threshold, mask._nativeObj)));

        }

        /// <summary>
        ///  Calculates an essential matrix from the corresponding points in two images from potentially two different cameras.
        /// </summary>
        /// <param name="points1">
        /// Array of N (N &gt;= 5) 2D points from the first image. The point coordinates should
        ///  be floating-point (single or double precision).
        /// </param>
        /// <param name="points2">
        /// Array of the second image points of the same size and format as points1.
        /// </param>
        /// <param name="cameraMatrix1">
        /// Camera matrix for the first camera \f$K = \vecthreethree{f_x}{0}{c_x}{0}{f_y}{c_y}{0}{0}{1}\f$ .
        /// </param>
        /// <param name="cameraMatrix2">
        /// Camera matrix for the second camera \f$K = \vecthreethree{f_x}{0}{c_x}{0}{f_y}{c_y}{0}{0}{1}\f$ .
        /// </param>
        /// <param name="distCoeffs1">
        /// Input vector of distortion coefficients for the first camera
        ///  \f$(k_1, k_2, p_1, p_2[, k_3[, k_4, k_5, k_6[, s_1, s_2, s_3, s_4[, \tau_x, \tau_y]]]])\f$
        ///  of 4, 5, 8, 12 or 14 elements. If the vector is NULL/empty, the zero distortion coefficients are assumed.
        /// </param>
        /// <param name="distCoeffs2">
        /// Input vector of distortion coefficients for the second camera
        ///  \f$(k_1, k_2, p_1, p_2[, k_3[, k_4, k_5, k_6[, s_1, s_2, s_3, s_4[, \tau_x, \tau_y]]]])\f$
        ///  of 4, 5, 8, 12 or 14 elements. If the vector is NULL/empty, the zero distortion coefficients are assumed.
        /// </param>
        /// <param name="method">
        /// Method for computing an essential matrix.
        ///  -   @ref RANSAC for the RANSAC algorithm.
        ///  -   @ref LMEDS for the LMedS algorithm.
        /// </param>
        /// <param name="prob">
        /// Parameter used for the RANSAC or LMedS methods only. It specifies a desirable level of
        ///  confidence (probability) that the estimated matrix is correct.
        /// </param>
        /// <param name="threshold">
        /// Parameter used for RANSAC. It is the maximum distance from a point to an epipolar
        ///  line in pixels, beyond which the point is considered an outlier and is not used for computing the
        ///  final fundamental matrix. It can be set to something like 1-3, depending on the accuracy of the
        ///  point localization, image resolution, and the image noise.
        /// </param>
        /// <param name="mask">
        /// Output array of N elements, every element of which is set to 0 for outliers and to 1
        ///  for the other points. The array is computed only in the RANSAC and LMedS methods.
        /// </param>
        /// <remarks>
        ///  This function estimates essential matrix based on the five-point algorithm solver in @cite Nister03 .
        ///  @cite SteweniusCFS is also a related. The epipolar geometry is described by the following equation:
        /// 
        ///  \f[[p_2; 1]^T K^{-T} E K^{-1} [p_1; 1] = 0\f]
        /// 
        ///  where \f$E\f$ is an essential matrix, \f$p_1\f$ and \f$p_2\f$ are corresponding points in the first and the
        ///  second images, respectively. The result of this function may be passed further to
        ///  #decomposeEssentialMat or  #recoverPose to recover the relative pose between cameras.
        /// </remarks>
        public static Mat findEssentialMat(Mat points1, Mat points2, Mat cameraMatrix1, Mat distCoeffs1, Mat cameraMatrix2, Mat distCoeffs2, int method, double prob, double threshold)
        {
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();
            cameraMatrix1?.ThrowIfDisposed();
            distCoeffs1?.ThrowIfDisposed();
            cameraMatrix2?.ThrowIfDisposed();
            distCoeffs2?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_findEssentialMat_115(points1._nativeObj, points2._nativeObj, cameraMatrix1._nativeObj, distCoeffs1._nativeObj, cameraMatrix2._nativeObj, distCoeffs2._nativeObj, method, prob, threshold)));

        }

        /// <summary>
        ///  Calculates an essential matrix from the corresponding points in two images from potentially two different cameras.
        /// </summary>
        /// <param name="points1">
        /// Array of N (N &gt;= 5) 2D points from the first image. The point coordinates should
        ///  be floating-point (single or double precision).
        /// </param>
        /// <param name="points2">
        /// Array of the second image points of the same size and format as points1.
        /// </param>
        /// <param name="cameraMatrix1">
        /// Camera matrix for the first camera \f$K = \vecthreethree{f_x}{0}{c_x}{0}{f_y}{c_y}{0}{0}{1}\f$ .
        /// </param>
        /// <param name="cameraMatrix2">
        /// Camera matrix for the second camera \f$K = \vecthreethree{f_x}{0}{c_x}{0}{f_y}{c_y}{0}{0}{1}\f$ .
        /// </param>
        /// <param name="distCoeffs1">
        /// Input vector of distortion coefficients for the first camera
        ///  \f$(k_1, k_2, p_1, p_2[, k_3[, k_4, k_5, k_6[, s_1, s_2, s_3, s_4[, \tau_x, \tau_y]]]])\f$
        ///  of 4, 5, 8, 12 or 14 elements. If the vector is NULL/empty, the zero distortion coefficients are assumed.
        /// </param>
        /// <param name="distCoeffs2">
        /// Input vector of distortion coefficients for the second camera
        ///  \f$(k_1, k_2, p_1, p_2[, k_3[, k_4, k_5, k_6[, s_1, s_2, s_3, s_4[, \tau_x, \tau_y]]]])\f$
        ///  of 4, 5, 8, 12 or 14 elements. If the vector is NULL/empty, the zero distortion coefficients are assumed.
        /// </param>
        /// <param name="method">
        /// Method for computing an essential matrix.
        ///  -   @ref RANSAC for the RANSAC algorithm.
        ///  -   @ref LMEDS for the LMedS algorithm.
        /// </param>
        /// <param name="prob">
        /// Parameter used for the RANSAC or LMedS methods only. It specifies a desirable level of
        ///  confidence (probability) that the estimated matrix is correct.
        /// </param>
        /// <param name="threshold">
        /// Parameter used for RANSAC. It is the maximum distance from a point to an epipolar
        ///  line in pixels, beyond which the point is considered an outlier and is not used for computing the
        ///  final fundamental matrix. It can be set to something like 1-3, depending on the accuracy of the
        ///  point localization, image resolution, and the image noise.
        /// </param>
        /// <param name="mask">
        /// Output array of N elements, every element of which is set to 0 for outliers and to 1
        ///  for the other points. The array is computed only in the RANSAC and LMedS methods.
        /// </param>
        /// <remarks>
        ///  This function estimates essential matrix based on the five-point algorithm solver in @cite Nister03 .
        ///  @cite SteweniusCFS is also a related. The epipolar geometry is described by the following equation:
        /// 
        ///  \f[[p_2; 1]^T K^{-T} E K^{-1} [p_1; 1] = 0\f]
        /// 
        ///  where \f$E\f$ is an essential matrix, \f$p_1\f$ and \f$p_2\f$ are corresponding points in the first and the
        ///  second images, respectively. The result of this function may be passed further to
        ///  #decomposeEssentialMat or  #recoverPose to recover the relative pose between cameras.
        /// </remarks>
        public static Mat findEssentialMat(Mat points1, Mat points2, Mat cameraMatrix1, Mat distCoeffs1, Mat cameraMatrix2, Mat distCoeffs2, int method, double prob)
        {
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();
            cameraMatrix1?.ThrowIfDisposed();
            distCoeffs1?.ThrowIfDisposed();
            cameraMatrix2?.ThrowIfDisposed();
            distCoeffs2?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_findEssentialMat_116(points1._nativeObj, points2._nativeObj, cameraMatrix1._nativeObj, distCoeffs1._nativeObj, cameraMatrix2._nativeObj, distCoeffs2._nativeObj, method, prob)));

        }

        /// <summary>
        ///  Calculates an essential matrix from the corresponding points in two images from potentially two different cameras.
        /// </summary>
        /// <param name="points1">
        /// Array of N (N &gt;= 5) 2D points from the first image. The point coordinates should
        ///  be floating-point (single or double precision).
        /// </param>
        /// <param name="points2">
        /// Array of the second image points of the same size and format as points1.
        /// </param>
        /// <param name="cameraMatrix1">
        /// Camera matrix for the first camera \f$K = \vecthreethree{f_x}{0}{c_x}{0}{f_y}{c_y}{0}{0}{1}\f$ .
        /// </param>
        /// <param name="cameraMatrix2">
        /// Camera matrix for the second camera \f$K = \vecthreethree{f_x}{0}{c_x}{0}{f_y}{c_y}{0}{0}{1}\f$ .
        /// </param>
        /// <param name="distCoeffs1">
        /// Input vector of distortion coefficients for the first camera
        ///  \f$(k_1, k_2, p_1, p_2[, k_3[, k_4, k_5, k_6[, s_1, s_2, s_3, s_4[, \tau_x, \tau_y]]]])\f$
        ///  of 4, 5, 8, 12 or 14 elements. If the vector is NULL/empty, the zero distortion coefficients are assumed.
        /// </param>
        /// <param name="distCoeffs2">
        /// Input vector of distortion coefficients for the second camera
        ///  \f$(k_1, k_2, p_1, p_2[, k_3[, k_4, k_5, k_6[, s_1, s_2, s_3, s_4[, \tau_x, \tau_y]]]])\f$
        ///  of 4, 5, 8, 12 or 14 elements. If the vector is NULL/empty, the zero distortion coefficients are assumed.
        /// </param>
        /// <param name="method">
        /// Method for computing an essential matrix.
        ///  -   @ref RANSAC for the RANSAC algorithm.
        ///  -   @ref LMEDS for the LMedS algorithm.
        /// </param>
        /// <param name="prob">
        /// Parameter used for the RANSAC or LMedS methods only. It specifies a desirable level of
        ///  confidence (probability) that the estimated matrix is correct.
        /// </param>
        /// <param name="threshold">
        /// Parameter used for RANSAC. It is the maximum distance from a point to an epipolar
        ///  line in pixels, beyond which the point is considered an outlier and is not used for computing the
        ///  final fundamental matrix. It can be set to something like 1-3, depending on the accuracy of the
        ///  point localization, image resolution, and the image noise.
        /// </param>
        /// <param name="mask">
        /// Output array of N elements, every element of which is set to 0 for outliers and to 1
        ///  for the other points. The array is computed only in the RANSAC and LMedS methods.
        /// </param>
        /// <remarks>
        ///  This function estimates essential matrix based on the five-point algorithm solver in @cite Nister03 .
        ///  @cite SteweniusCFS is also a related. The epipolar geometry is described by the following equation:
        /// 
        ///  \f[[p_2; 1]^T K^{-T} E K^{-1} [p_1; 1] = 0\f]
        /// 
        ///  where \f$E\f$ is an essential matrix, \f$p_1\f$ and \f$p_2\f$ are corresponding points in the first and the
        ///  second images, respectively. The result of this function may be passed further to
        ///  #decomposeEssentialMat or  #recoverPose to recover the relative pose between cameras.
        /// </remarks>
        public static Mat findEssentialMat(Mat points1, Mat points2, Mat cameraMatrix1, Mat distCoeffs1, Mat cameraMatrix2, Mat distCoeffs2, int method)
        {
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();
            cameraMatrix1?.ThrowIfDisposed();
            distCoeffs1?.ThrowIfDisposed();
            cameraMatrix2?.ThrowIfDisposed();
            distCoeffs2?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_findEssentialMat_117(points1._nativeObj, points2._nativeObj, cameraMatrix1._nativeObj, distCoeffs1._nativeObj, cameraMatrix2._nativeObj, distCoeffs2._nativeObj, method)));

        }

        /// <summary>
        ///  Calculates an essential matrix from the corresponding points in two images from potentially two different cameras.
        /// </summary>
        /// <param name="points1">
        /// Array of N (N &gt;= 5) 2D points from the first image. The point coordinates should
        ///  be floating-point (single or double precision).
        /// </param>
        /// <param name="points2">
        /// Array of the second image points of the same size and format as points1.
        /// </param>
        /// <param name="cameraMatrix1">
        /// Camera matrix for the first camera \f$K = \vecthreethree{f_x}{0}{c_x}{0}{f_y}{c_y}{0}{0}{1}\f$ .
        /// </param>
        /// <param name="cameraMatrix2">
        /// Camera matrix for the second camera \f$K = \vecthreethree{f_x}{0}{c_x}{0}{f_y}{c_y}{0}{0}{1}\f$ .
        /// </param>
        /// <param name="distCoeffs1">
        /// Input vector of distortion coefficients for the first camera
        ///  \f$(k_1, k_2, p_1, p_2[, k_3[, k_4, k_5, k_6[, s_1, s_2, s_3, s_4[, \tau_x, \tau_y]]]])\f$
        ///  of 4, 5, 8, 12 or 14 elements. If the vector is NULL/empty, the zero distortion coefficients are assumed.
        /// </param>
        /// <param name="distCoeffs2">
        /// Input vector of distortion coefficients for the second camera
        ///  \f$(k_1, k_2, p_1, p_2[, k_3[, k_4, k_5, k_6[, s_1, s_2, s_3, s_4[, \tau_x, \tau_y]]]])\f$
        ///  of 4, 5, 8, 12 or 14 elements. If the vector is NULL/empty, the zero distortion coefficients are assumed.
        /// </param>
        /// <param name="method">
        /// Method for computing an essential matrix.
        ///  -   @ref RANSAC for the RANSAC algorithm.
        ///  -   @ref LMEDS for the LMedS algorithm.
        /// </param>
        /// <param name="prob">
        /// Parameter used for the RANSAC or LMedS methods only. It specifies a desirable level of
        ///  confidence (probability) that the estimated matrix is correct.
        /// </param>
        /// <param name="threshold">
        /// Parameter used for RANSAC. It is the maximum distance from a point to an epipolar
        ///  line in pixels, beyond which the point is considered an outlier and is not used for computing the
        ///  final fundamental matrix. It can be set to something like 1-3, depending on the accuracy of the
        ///  point localization, image resolution, and the image noise.
        /// </param>
        /// <param name="mask">
        /// Output array of N elements, every element of which is set to 0 for outliers and to 1
        ///  for the other points. The array is computed only in the RANSAC and LMedS methods.
        /// </param>
        /// <remarks>
        ///  This function estimates essential matrix based on the five-point algorithm solver in @cite Nister03 .
        ///  @cite SteweniusCFS is also a related. The epipolar geometry is described by the following equation:
        /// 
        ///  \f[[p_2; 1]^T K^{-T} E K^{-1} [p_1; 1] = 0\f]
        /// 
        ///  where \f$E\f$ is an essential matrix, \f$p_1\f$ and \f$p_2\f$ are corresponding points in the first and the
        ///  second images, respectively. The result of this function may be passed further to
        ///  #decomposeEssentialMat or  #recoverPose to recover the relative pose between cameras.
        /// </remarks>
        public static Mat findEssentialMat(Mat points1, Mat points2, Mat cameraMatrix1, Mat distCoeffs1, Mat cameraMatrix2, Mat distCoeffs2)
        {
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();
            cameraMatrix1?.ThrowIfDisposed();
            distCoeffs1?.ThrowIfDisposed();
            cameraMatrix2?.ThrowIfDisposed();
            distCoeffs2?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_findEssentialMat_118(points1._nativeObj, points2._nativeObj, cameraMatrix1._nativeObj, distCoeffs1._nativeObj, cameraMatrix2._nativeObj, distCoeffs2._nativeObj)));

        }

        //
        // C++:  Mat cv::findEssentialMat(Mat points1, Mat points2, Mat cameraMatrix1, Mat cameraMatrix2, Mat dist_coeff1, Mat dist_coeff2, Mat& mask, UsacParams _params)
        //

        public static Mat findEssentialMat(Mat points1, Mat points2, Mat cameraMatrix1, Mat cameraMatrix2, Mat dist_coeff1, Mat dist_coeff2, Mat mask, UsacParams _params)
        {
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();
            cameraMatrix1?.ThrowIfDisposed();
            cameraMatrix2?.ThrowIfDisposed();
            dist_coeff1?.ThrowIfDisposed();
            dist_coeff2?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            _params?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_findEssentialMat_119(points1._nativeObj, points2._nativeObj, cameraMatrix1._nativeObj, cameraMatrix2._nativeObj, dist_coeff1._nativeObj, dist_coeff2._nativeObj, mask._nativeObj, _params.getNativeObjAddr())));

        }

        //
        // C++:  void cv::decomposeEssentialMat(Mat E, Mat& R1, Mat& R2, Mat& t)
        //

        /// <summary>
        ///  Decompose an essential matrix to possible rotations and translation.
        /// </summary>
        /// <param name="E">
        /// The input essential matrix.
        /// </param>
        /// <param name="R1">
        /// One possible rotation matrix.
        /// </param>
        /// <param name="R2">
        /// Another possible rotation matrix.
        /// </param>
        /// <param name="t">
        /// One possible translation.
        /// </param>
        /// <remarks>
        ///  This function decomposes the essential matrix E using svd decomposition @cite HartleyZ00. In
        ///  general, four possible poses exist for the decomposition of E. They are \f$[R_1, t]\f$,
        ///  \f$[R_1, -t]\f$, \f$[R_2, t]\f$, \f$[R_2, -t]\f$.
        /// 
        ///  If E gives the epipolar constraint \f$[p_2; 1]^T A^{-T} E A^{-1} [p_1; 1] = 0\f$ between the image
        ///  points \f$p_1\f$ in the first image and \f$p_2\f$ in second image, then any of the tuples
        ///  \f$[R_1, t]\f$, \f$[R_1, -t]\f$, \f$[R_2, t]\f$, \f$[R_2, -t]\f$ is a change of basis from the first
        ///  camera's coordinate system to the second camera's coordinate system. However, by decomposing E, one
        ///  can only get the direction of the translation. For this reason, the translation t is returned with
        ///  unit length.
        /// </remarks>
        public static void decomposeEssentialMat(Mat E, Mat R1, Mat R2, Mat t)
        {
            E?.ThrowIfDisposed();
            R1?.ThrowIfDisposed();
            R2?.ThrowIfDisposed();
            t?.ThrowIfDisposed();

            geometry_Geometry_decomposeEssentialMat_10(E._nativeObj, R1._nativeObj, R2._nativeObj, t._nativeObj);

        }

        //
        // C++:  int cv::recoverPose(Mat points1, Mat points2, Mat cameraMatrix1, Mat distCoeffs1, Mat cameraMatrix2, Mat distCoeffs2, Mat& E, Mat& R, Mat& t, int method = cv::RANSAC, double prob = 0.999, double threshold = 1.0, Mat& mask = Mat())
        //

        /// <summary>
        ///  Recovers the relative camera rotation and the translation from corresponding points in two images from two different cameras, using chirality check. Returns the number of
        ///  inliers that pass the check.
        /// </summary>
        /// <param name="points1">
        /// Array of N 2D points from the first image. The point coordinates should be
        ///  floating-point (single or double precision).
        /// </param>
        /// <param name="points2">
        /// Array of the second image points of the same size and format as points1 .
        /// </param>
        /// <param name="cameraMatrix1">
        /// Input/output camera matrix for the first camera, the same as in
        ///  @ref calibrateCamera. Furthermore, for the stereo case, additional flags may be used, see below.
        /// </param>
        /// <param name="distCoeffs1">
        /// Input/output vector of distortion coefficients, the same as in
        ///  @ref calibrateCamera.
        /// </param>
        /// <param name="cameraMatrix2">
        /// Input/output camera matrix for the first camera, the same as in
        ///  @ref calibrateCamera. Furthermore, for the stereo case, additional flags may be used, see below.
        /// </param>
        /// <param name="distCoeffs2">
        /// Input/output vector of distortion coefficients, the same as in
        ///  @ref calibrateCamera.
        /// </param>
        /// <param name="E">
        /// The output essential matrix.
        /// </param>
        /// <param name="R">
        /// Output rotation matrix. Together with the translation vector, this matrix makes up a tuple
        ///  that performs a change of basis from the first camera's coordinate system to the second camera's
        ///  coordinate system. Note that, in general, t can not be used for this tuple, see the parameter
        ///  described below.
        /// </param>
        /// <param name="t">
        /// Output translation vector. This vector is obtained by @ref decomposeEssentialMat and
        ///  therefore is only known up to scale, i.e. t is the direction of the translation vector and has unit
        ///  length.
        /// </param>
        /// <param name="method">
        /// Method for computing an essential matrix.
        ///  -   @ref RANSAC for the RANSAC algorithm.
        ///  -   @ref LMEDS for the LMedS algorithm.
        /// </param>
        /// <param name="prob">
        /// Parameter used for the RANSAC or LMedS methods only. It specifies a desirable level of
        ///  confidence (probability) that the estimated matrix is correct.
        /// </param>
        /// <param name="threshold">
        /// Parameter used for RANSAC. It is the maximum distance from a point to an epipolar
        ///  line in pixels, beyond which the point is considered an outlier and is not used for computing the
        ///  final fundamental matrix. It can be set to something like 1-3, depending on the accuracy of the
        ///  point localization, image resolution, and the image noise.
        /// </param>
        /// <param name="mask">
        /// Input/output mask for inliers in points1 and points2. If it is not empty, then it marks
        ///  inliers in points1 and points2 for the given essential matrix E. Only these inliers will be used to
        ///  recover pose. In the output mask only inliers which pass the chirality check.
        /// </param>
        /// <remarks>
        ///  This function decomposes an essential matrix using @ref decomposeEssentialMat and then verifies
        ///  possible pose hypotheses by doing chirality check. The chirality check means that the
        ///  triangulated 3D points should have positive depth. Some details can be found in @cite Nister03.
        /// 
        ///  This function can be used to process the output E and mask from @ref findEssentialMat. In this
        ///  scenario, points1 and points2 are the same input for findEssentialMat.:
        /// </remarks>
        /// <code language="c++">
        ///      // Example. Estimation of fundamental matrix using the RANSAC algorithm
        ///      int point_count = 100;
        ///      vector<Point2f> points1(point_count);
        ///      vector<Point2f> points2(point_count);
        /// 
        ///      // initialize the points here ...
        ///      for( int i = 0; i < point_count; i++ )
        ///      {
        ///          points1[i] = ...;
        ///          points2[i] = ...;
        ///      }
        /// 
        ///      // Input: camera calibration of both cameras, for example using intrinsic chessboard calibration.
        ///      Mat cameraMatrix1, distCoeffs1, cameraMatrix2, distCoeffs2;
        /// 
        ///      // Output: Essential matrix, relative rotation and relative translation.
        ///      Mat E, R, t, mask;
        /// 
        ///      recoverPose(points1, points2, cameraMatrix1, distCoeffs1, cameraMatrix2, distCoeffs2, E, R, t, mask);
        /// </code>
        public static int recoverPose(Mat points1, Mat points2, Mat cameraMatrix1, Mat distCoeffs1, Mat cameraMatrix2, Mat distCoeffs2, Mat E, Mat R, Mat t, int method, double prob, double threshold, Mat mask)
        {
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();
            cameraMatrix1?.ThrowIfDisposed();
            distCoeffs1?.ThrowIfDisposed();
            cameraMatrix2?.ThrowIfDisposed();
            distCoeffs2?.ThrowIfDisposed();
            E?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            t?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();

            return geometry_Geometry_recoverPose_10(points1._nativeObj, points2._nativeObj, cameraMatrix1._nativeObj, distCoeffs1._nativeObj, cameraMatrix2._nativeObj, distCoeffs2._nativeObj, E._nativeObj, R._nativeObj, t._nativeObj, method, prob, threshold, mask._nativeObj);

        }

        /// <summary>
        ///  Recovers the relative camera rotation and the translation from corresponding points in two images from two different cameras, using chirality check. Returns the number of
        ///  inliers that pass the check.
        /// </summary>
        /// <param name="points1">
        /// Array of N 2D points from the first image. The point coordinates should be
        ///  floating-point (single or double precision).
        /// </param>
        /// <param name="points2">
        /// Array of the second image points of the same size and format as points1 .
        /// </param>
        /// <param name="cameraMatrix1">
        /// Input/output camera matrix for the first camera, the same as in
        ///  @ref calibrateCamera. Furthermore, for the stereo case, additional flags may be used, see below.
        /// </param>
        /// <param name="distCoeffs1">
        /// Input/output vector of distortion coefficients, the same as in
        ///  @ref calibrateCamera.
        /// </param>
        /// <param name="cameraMatrix2">
        /// Input/output camera matrix for the first camera, the same as in
        ///  @ref calibrateCamera. Furthermore, for the stereo case, additional flags may be used, see below.
        /// </param>
        /// <param name="distCoeffs2">
        /// Input/output vector of distortion coefficients, the same as in
        ///  @ref calibrateCamera.
        /// </param>
        /// <param name="E">
        /// The output essential matrix.
        /// </param>
        /// <param name="R">
        /// Output rotation matrix. Together with the translation vector, this matrix makes up a tuple
        ///  that performs a change of basis from the first camera's coordinate system to the second camera's
        ///  coordinate system. Note that, in general, t can not be used for this tuple, see the parameter
        ///  described below.
        /// </param>
        /// <param name="t">
        /// Output translation vector. This vector is obtained by @ref decomposeEssentialMat and
        ///  therefore is only known up to scale, i.e. t is the direction of the translation vector and has unit
        ///  length.
        /// </param>
        /// <param name="method">
        /// Method for computing an essential matrix.
        ///  -   @ref RANSAC for the RANSAC algorithm.
        ///  -   @ref LMEDS for the LMedS algorithm.
        /// </param>
        /// <param name="prob">
        /// Parameter used for the RANSAC or LMedS methods only. It specifies a desirable level of
        ///  confidence (probability) that the estimated matrix is correct.
        /// </param>
        /// <param name="threshold">
        /// Parameter used for RANSAC. It is the maximum distance from a point to an epipolar
        ///  line in pixels, beyond which the point is considered an outlier and is not used for computing the
        ///  final fundamental matrix. It can be set to something like 1-3, depending on the accuracy of the
        ///  point localization, image resolution, and the image noise.
        /// </param>
        /// <param name="mask">
        /// Input/output mask for inliers in points1 and points2. If it is not empty, then it marks
        ///  inliers in points1 and points2 for the given essential matrix E. Only these inliers will be used to
        ///  recover pose. In the output mask only inliers which pass the chirality check.
        /// </param>
        /// <remarks>
        ///  This function decomposes an essential matrix using @ref decomposeEssentialMat and then verifies
        ///  possible pose hypotheses by doing chirality check. The chirality check means that the
        ///  triangulated 3D points should have positive depth. Some details can be found in @cite Nister03.
        /// 
        ///  This function can be used to process the output E and mask from @ref findEssentialMat. In this
        ///  scenario, points1 and points2 are the same input for findEssentialMat.:
        /// </remarks>
        /// <code language="c++">
        ///      // Example. Estimation of fundamental matrix using the RANSAC algorithm
        ///      int point_count = 100;
        ///      vector<Point2f> points1(point_count);
        ///      vector<Point2f> points2(point_count);
        /// 
        ///      // initialize the points here ...
        ///      for( int i = 0; i < point_count; i++ )
        ///      {
        ///          points1[i] = ...;
        ///          points2[i] = ...;
        ///      }
        /// 
        ///      // Input: camera calibration of both cameras, for example using intrinsic chessboard calibration.
        ///      Mat cameraMatrix1, distCoeffs1, cameraMatrix2, distCoeffs2;
        /// 
        ///      // Output: Essential matrix, relative rotation and relative translation.
        ///      Mat E, R, t, mask;
        /// 
        ///      recoverPose(points1, points2, cameraMatrix1, distCoeffs1, cameraMatrix2, distCoeffs2, E, R, t, mask);
        /// </code>
        public static int recoverPose(Mat points1, Mat points2, Mat cameraMatrix1, Mat distCoeffs1, Mat cameraMatrix2, Mat distCoeffs2, Mat E, Mat R, Mat t, int method, double prob, double threshold)
        {
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();
            cameraMatrix1?.ThrowIfDisposed();
            distCoeffs1?.ThrowIfDisposed();
            cameraMatrix2?.ThrowIfDisposed();
            distCoeffs2?.ThrowIfDisposed();
            E?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            t?.ThrowIfDisposed();

            return geometry_Geometry_recoverPose_11(points1._nativeObj, points2._nativeObj, cameraMatrix1._nativeObj, distCoeffs1._nativeObj, cameraMatrix2._nativeObj, distCoeffs2._nativeObj, E._nativeObj, R._nativeObj, t._nativeObj, method, prob, threshold);

        }

        /// <summary>
        ///  Recovers the relative camera rotation and the translation from corresponding points in two images from two different cameras, using chirality check. Returns the number of
        ///  inliers that pass the check.
        /// </summary>
        /// <param name="points1">
        /// Array of N 2D points from the first image. The point coordinates should be
        ///  floating-point (single or double precision).
        /// </param>
        /// <param name="points2">
        /// Array of the second image points of the same size and format as points1 .
        /// </param>
        /// <param name="cameraMatrix1">
        /// Input/output camera matrix for the first camera, the same as in
        ///  @ref calibrateCamera. Furthermore, for the stereo case, additional flags may be used, see below.
        /// </param>
        /// <param name="distCoeffs1">
        /// Input/output vector of distortion coefficients, the same as in
        ///  @ref calibrateCamera.
        /// </param>
        /// <param name="cameraMatrix2">
        /// Input/output camera matrix for the first camera, the same as in
        ///  @ref calibrateCamera. Furthermore, for the stereo case, additional flags may be used, see below.
        /// </param>
        /// <param name="distCoeffs2">
        /// Input/output vector of distortion coefficients, the same as in
        ///  @ref calibrateCamera.
        /// </param>
        /// <param name="E">
        /// The output essential matrix.
        /// </param>
        /// <param name="R">
        /// Output rotation matrix. Together with the translation vector, this matrix makes up a tuple
        ///  that performs a change of basis from the first camera's coordinate system to the second camera's
        ///  coordinate system. Note that, in general, t can not be used for this tuple, see the parameter
        ///  described below.
        /// </param>
        /// <param name="t">
        /// Output translation vector. This vector is obtained by @ref decomposeEssentialMat and
        ///  therefore is only known up to scale, i.e. t is the direction of the translation vector and has unit
        ///  length.
        /// </param>
        /// <param name="method">
        /// Method for computing an essential matrix.
        ///  -   @ref RANSAC for the RANSAC algorithm.
        ///  -   @ref LMEDS for the LMedS algorithm.
        /// </param>
        /// <param name="prob">
        /// Parameter used for the RANSAC or LMedS methods only. It specifies a desirable level of
        ///  confidence (probability) that the estimated matrix is correct.
        /// </param>
        /// <param name="threshold">
        /// Parameter used for RANSAC. It is the maximum distance from a point to an epipolar
        ///  line in pixels, beyond which the point is considered an outlier and is not used for computing the
        ///  final fundamental matrix. It can be set to something like 1-3, depending on the accuracy of the
        ///  point localization, image resolution, and the image noise.
        /// </param>
        /// <param name="mask">
        /// Input/output mask for inliers in points1 and points2. If it is not empty, then it marks
        ///  inliers in points1 and points2 for the given essential matrix E. Only these inliers will be used to
        ///  recover pose. In the output mask only inliers which pass the chirality check.
        /// </param>
        /// <remarks>
        ///  This function decomposes an essential matrix using @ref decomposeEssentialMat and then verifies
        ///  possible pose hypotheses by doing chirality check. The chirality check means that the
        ///  triangulated 3D points should have positive depth. Some details can be found in @cite Nister03.
        /// 
        ///  This function can be used to process the output E and mask from @ref findEssentialMat. In this
        ///  scenario, points1 and points2 are the same input for findEssentialMat.:
        /// </remarks>
        /// <code language="c++">
        ///      // Example. Estimation of fundamental matrix using the RANSAC algorithm
        ///      int point_count = 100;
        ///      vector<Point2f> points1(point_count);
        ///      vector<Point2f> points2(point_count);
        /// 
        ///      // initialize the points here ...
        ///      for( int i = 0; i < point_count; i++ )
        ///      {
        ///          points1[i] = ...;
        ///          points2[i] = ...;
        ///      }
        /// 
        ///      // Input: camera calibration of both cameras, for example using intrinsic chessboard calibration.
        ///      Mat cameraMatrix1, distCoeffs1, cameraMatrix2, distCoeffs2;
        /// 
        ///      // Output: Essential matrix, relative rotation and relative translation.
        ///      Mat E, R, t, mask;
        /// 
        ///      recoverPose(points1, points2, cameraMatrix1, distCoeffs1, cameraMatrix2, distCoeffs2, E, R, t, mask);
        /// </code>
        public static int recoverPose(Mat points1, Mat points2, Mat cameraMatrix1, Mat distCoeffs1, Mat cameraMatrix2, Mat distCoeffs2, Mat E, Mat R, Mat t, int method, double prob)
        {
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();
            cameraMatrix1?.ThrowIfDisposed();
            distCoeffs1?.ThrowIfDisposed();
            cameraMatrix2?.ThrowIfDisposed();
            distCoeffs2?.ThrowIfDisposed();
            E?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            t?.ThrowIfDisposed();

            return geometry_Geometry_recoverPose_12(points1._nativeObj, points2._nativeObj, cameraMatrix1._nativeObj, distCoeffs1._nativeObj, cameraMatrix2._nativeObj, distCoeffs2._nativeObj, E._nativeObj, R._nativeObj, t._nativeObj, method, prob);

        }

        /// <summary>
        ///  Recovers the relative camera rotation and the translation from corresponding points in two images from two different cameras, using chirality check. Returns the number of
        ///  inliers that pass the check.
        /// </summary>
        /// <param name="points1">
        /// Array of N 2D points from the first image. The point coordinates should be
        ///  floating-point (single or double precision).
        /// </param>
        /// <param name="points2">
        /// Array of the second image points of the same size and format as points1 .
        /// </param>
        /// <param name="cameraMatrix1">
        /// Input/output camera matrix for the first camera, the same as in
        ///  @ref calibrateCamera. Furthermore, for the stereo case, additional flags may be used, see below.
        /// </param>
        /// <param name="distCoeffs1">
        /// Input/output vector of distortion coefficients, the same as in
        ///  @ref calibrateCamera.
        /// </param>
        /// <param name="cameraMatrix2">
        /// Input/output camera matrix for the first camera, the same as in
        ///  @ref calibrateCamera. Furthermore, for the stereo case, additional flags may be used, see below.
        /// </param>
        /// <param name="distCoeffs2">
        /// Input/output vector of distortion coefficients, the same as in
        ///  @ref calibrateCamera.
        /// </param>
        /// <param name="E">
        /// The output essential matrix.
        /// </param>
        /// <param name="R">
        /// Output rotation matrix. Together with the translation vector, this matrix makes up a tuple
        ///  that performs a change of basis from the first camera's coordinate system to the second camera's
        ///  coordinate system. Note that, in general, t can not be used for this tuple, see the parameter
        ///  described below.
        /// </param>
        /// <param name="t">
        /// Output translation vector. This vector is obtained by @ref decomposeEssentialMat and
        ///  therefore is only known up to scale, i.e. t is the direction of the translation vector and has unit
        ///  length.
        /// </param>
        /// <param name="method">
        /// Method for computing an essential matrix.
        ///  -   @ref RANSAC for the RANSAC algorithm.
        ///  -   @ref LMEDS for the LMedS algorithm.
        /// </param>
        /// <param name="prob">
        /// Parameter used for the RANSAC or LMedS methods only. It specifies a desirable level of
        ///  confidence (probability) that the estimated matrix is correct.
        /// </param>
        /// <param name="threshold">
        /// Parameter used for RANSAC. It is the maximum distance from a point to an epipolar
        ///  line in pixels, beyond which the point is considered an outlier and is not used for computing the
        ///  final fundamental matrix. It can be set to something like 1-3, depending on the accuracy of the
        ///  point localization, image resolution, and the image noise.
        /// </param>
        /// <param name="mask">
        /// Input/output mask for inliers in points1 and points2. If it is not empty, then it marks
        ///  inliers in points1 and points2 for the given essential matrix E. Only these inliers will be used to
        ///  recover pose. In the output mask only inliers which pass the chirality check.
        /// </param>
        /// <remarks>
        ///  This function decomposes an essential matrix using @ref decomposeEssentialMat and then verifies
        ///  possible pose hypotheses by doing chirality check. The chirality check means that the
        ///  triangulated 3D points should have positive depth. Some details can be found in @cite Nister03.
        /// 
        ///  This function can be used to process the output E and mask from @ref findEssentialMat. In this
        ///  scenario, points1 and points2 are the same input for findEssentialMat.:
        /// </remarks>
        /// <code language="c++">
        ///      // Example. Estimation of fundamental matrix using the RANSAC algorithm
        ///      int point_count = 100;
        ///      vector<Point2f> points1(point_count);
        ///      vector<Point2f> points2(point_count);
        /// 
        ///      // initialize the points here ...
        ///      for( int i = 0; i < point_count; i++ )
        ///      {
        ///          points1[i] = ...;
        ///          points2[i] = ...;
        ///      }
        /// 
        ///      // Input: camera calibration of both cameras, for example using intrinsic chessboard calibration.
        ///      Mat cameraMatrix1, distCoeffs1, cameraMatrix2, distCoeffs2;
        /// 
        ///      // Output: Essential matrix, relative rotation and relative translation.
        ///      Mat E, R, t, mask;
        /// 
        ///      recoverPose(points1, points2, cameraMatrix1, distCoeffs1, cameraMatrix2, distCoeffs2, E, R, t, mask);
        /// </code>
        public static int recoverPose(Mat points1, Mat points2, Mat cameraMatrix1, Mat distCoeffs1, Mat cameraMatrix2, Mat distCoeffs2, Mat E, Mat R, Mat t, int method)
        {
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();
            cameraMatrix1?.ThrowIfDisposed();
            distCoeffs1?.ThrowIfDisposed();
            cameraMatrix2?.ThrowIfDisposed();
            distCoeffs2?.ThrowIfDisposed();
            E?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            t?.ThrowIfDisposed();

            return geometry_Geometry_recoverPose_13(points1._nativeObj, points2._nativeObj, cameraMatrix1._nativeObj, distCoeffs1._nativeObj, cameraMatrix2._nativeObj, distCoeffs2._nativeObj, E._nativeObj, R._nativeObj, t._nativeObj, method);

        }

        /// <summary>
        ///  Recovers the relative camera rotation and the translation from corresponding points in two images from two different cameras, using chirality check. Returns the number of
        ///  inliers that pass the check.
        /// </summary>
        /// <param name="points1">
        /// Array of N 2D points from the first image. The point coordinates should be
        ///  floating-point (single or double precision).
        /// </param>
        /// <param name="points2">
        /// Array of the second image points of the same size and format as points1 .
        /// </param>
        /// <param name="cameraMatrix1">
        /// Input/output camera matrix for the first camera, the same as in
        ///  @ref calibrateCamera. Furthermore, for the stereo case, additional flags may be used, see below.
        /// </param>
        /// <param name="distCoeffs1">
        /// Input/output vector of distortion coefficients, the same as in
        ///  @ref calibrateCamera.
        /// </param>
        /// <param name="cameraMatrix2">
        /// Input/output camera matrix for the first camera, the same as in
        ///  @ref calibrateCamera. Furthermore, for the stereo case, additional flags may be used, see below.
        /// </param>
        /// <param name="distCoeffs2">
        /// Input/output vector of distortion coefficients, the same as in
        ///  @ref calibrateCamera.
        /// </param>
        /// <param name="E">
        /// The output essential matrix.
        /// </param>
        /// <param name="R">
        /// Output rotation matrix. Together with the translation vector, this matrix makes up a tuple
        ///  that performs a change of basis from the first camera's coordinate system to the second camera's
        ///  coordinate system. Note that, in general, t can not be used for this tuple, see the parameter
        ///  described below.
        /// </param>
        /// <param name="t">
        /// Output translation vector. This vector is obtained by @ref decomposeEssentialMat and
        ///  therefore is only known up to scale, i.e. t is the direction of the translation vector and has unit
        ///  length.
        /// </param>
        /// <param name="method">
        /// Method for computing an essential matrix.
        ///  -   @ref RANSAC for the RANSAC algorithm.
        ///  -   @ref LMEDS for the LMedS algorithm.
        /// </param>
        /// <param name="prob">
        /// Parameter used for the RANSAC or LMedS methods only. It specifies a desirable level of
        ///  confidence (probability) that the estimated matrix is correct.
        /// </param>
        /// <param name="threshold">
        /// Parameter used for RANSAC. It is the maximum distance from a point to an epipolar
        ///  line in pixels, beyond which the point is considered an outlier and is not used for computing the
        ///  final fundamental matrix. It can be set to something like 1-3, depending on the accuracy of the
        ///  point localization, image resolution, and the image noise.
        /// </param>
        /// <param name="mask">
        /// Input/output mask for inliers in points1 and points2. If it is not empty, then it marks
        ///  inliers in points1 and points2 for the given essential matrix E. Only these inliers will be used to
        ///  recover pose. In the output mask only inliers which pass the chirality check.
        /// </param>
        /// <remarks>
        ///  This function decomposes an essential matrix using @ref decomposeEssentialMat and then verifies
        ///  possible pose hypotheses by doing chirality check. The chirality check means that the
        ///  triangulated 3D points should have positive depth. Some details can be found in @cite Nister03.
        /// 
        ///  This function can be used to process the output E and mask from @ref findEssentialMat. In this
        ///  scenario, points1 and points2 are the same input for findEssentialMat.:
        /// </remarks>
        /// <code language="c++">
        ///      // Example. Estimation of fundamental matrix using the RANSAC algorithm
        ///      int point_count = 100;
        ///      vector<Point2f> points1(point_count);
        ///      vector<Point2f> points2(point_count);
        /// 
        ///      // initialize the points here ...
        ///      for( int i = 0; i < point_count; i++ )
        ///      {
        ///          points1[i] = ...;
        ///          points2[i] = ...;
        ///      }
        /// 
        ///      // Input: camera calibration of both cameras, for example using intrinsic chessboard calibration.
        ///      Mat cameraMatrix1, distCoeffs1, cameraMatrix2, distCoeffs2;
        /// 
        ///      // Output: Essential matrix, relative rotation and relative translation.
        ///      Mat E, R, t, mask;
        /// 
        ///      recoverPose(points1, points2, cameraMatrix1, distCoeffs1, cameraMatrix2, distCoeffs2, E, R, t, mask);
        /// </code>
        public static int recoverPose(Mat points1, Mat points2, Mat cameraMatrix1, Mat distCoeffs1, Mat cameraMatrix2, Mat distCoeffs2, Mat E, Mat R, Mat t)
        {
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();
            cameraMatrix1?.ThrowIfDisposed();
            distCoeffs1?.ThrowIfDisposed();
            cameraMatrix2?.ThrowIfDisposed();
            distCoeffs2?.ThrowIfDisposed();
            E?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            t?.ThrowIfDisposed();

            return geometry_Geometry_recoverPose_14(points1._nativeObj, points2._nativeObj, cameraMatrix1._nativeObj, distCoeffs1._nativeObj, cameraMatrix2._nativeObj, distCoeffs2._nativeObj, E._nativeObj, R._nativeObj, t._nativeObj);

        }

        //
        // C++:  int cv::recoverPose(Mat E, Mat points1, Mat points2, Mat cameraMatrix, Mat& R, Mat& t, Mat& mask = Mat())
        //

        /// <summary>
        ///  Recovers the relative camera rotation and the translation from an estimated essential
        ///  matrix and the corresponding points in two images, using chirality check. Returns the number of
        ///  inliers that pass the check.
        /// </summary>
        /// <param name="E">
        /// The input essential matrix.
        /// </param>
        /// <param name="points1">
        /// Array of N 2D points from the first image. The point coordinates should be
        ///  floating-point (single or double precision).
        /// </param>
        /// <param name="points2">
        /// Array of the second image points of the same size and format as points1 .
        /// </param>
        /// <param name="cameraMatrix">
        /// Camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        ///  Note that this function assumes that points1 and points2 are feature points from cameras with the
        ///  same camera intrinsic matrix.
        /// </param>
        /// <param name="R">
        /// Output rotation matrix. Together with the translation vector, this matrix makes up a tuple
        ///  that performs a change of basis from the first camera's coordinate system to the second camera's
        ///  coordinate system. Note that, in general, t can not be used for this tuple, see the parameter
        ///  described below.
        /// </param>
        /// <param name="t">
        /// Output translation vector. This vector is obtained by @ref decomposeEssentialMat and
        ///  therefore is only known up to scale, i.e. t is the direction of the translation vector and has unit
        ///  length.
        /// </param>
        /// <param name="mask">
        /// Input/output mask for inliers in points1 and points2. If it is not empty, then it marks
        ///  inliers in points1 and points2 for the given essential matrix E. Only these inliers will be used to
        ///  recover pose. In the output mask only inliers which pass the chirality check.
        /// </param>
        /// <remarks>
        ///  This function decomposes an essential matrix using @ref decomposeEssentialMat and then verifies
        ///  possible pose hypotheses by doing chirality check. The chirality check means that the
        ///  triangulated 3D points should have positive depth. Some details can be found in @cite Nister03.
        /// 
        ///  This function can be used to process the output E and mask from @ref findEssentialMat. In this
        ///  scenario, points1 and points2 are the same input for #findEssentialMat :
        /// </remarks>
        /// <code language="c++">
        ///      // Example. Estimation of fundamental matrix using the RANSAC algorithm
        ///      int point_count = 100;
        ///      vector<Point2f> points1(point_count);
        ///      vector<Point2f> points2(point_count);
        /// 
        ///      // initialize the points here ...
        ///      for( int i = 0; i < point_count; i++ )
        ///      {
        ///          points1[i] = ...;
        ///          points2[i] = ...;
        ///      }
        /// 
        ///      // cametra matrix with both focal lengths = 1, and principal point = (0, 0)
        ///      Mat cameraMatrix = Mat::eye(3, 3, CV_64F);
        /// 
        ///      Mat E, R, t, mask;
        /// 
        ///      E = findEssentialMat(points1, points2, cameraMatrix, RANSAC, 0.999, 1.0, mask);
        ///      recoverPose(E, points1, points2, cameraMatrix, R, t, mask);
        /// </code>
        public static int recoverPose(Mat E, Mat points1, Mat points2, Mat cameraMatrix, Mat R, Mat t, Mat mask)
        {
            E?.ThrowIfDisposed();
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            t?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();

            return geometry_Geometry_recoverPose_15(E._nativeObj, points1._nativeObj, points2._nativeObj, cameraMatrix._nativeObj, R._nativeObj, t._nativeObj, mask._nativeObj);

        }

        /// <summary>
        ///  Recovers the relative camera rotation and the translation from an estimated essential
        ///  matrix and the corresponding points in two images, using chirality check. Returns the number of
        ///  inliers that pass the check.
        /// </summary>
        /// <param name="E">
        /// The input essential matrix.
        /// </param>
        /// <param name="points1">
        /// Array of N 2D points from the first image. The point coordinates should be
        ///  floating-point (single or double precision).
        /// </param>
        /// <param name="points2">
        /// Array of the second image points of the same size and format as points1 .
        /// </param>
        /// <param name="cameraMatrix">
        /// Camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        ///  Note that this function assumes that points1 and points2 are feature points from cameras with the
        ///  same camera intrinsic matrix.
        /// </param>
        /// <param name="R">
        /// Output rotation matrix. Together with the translation vector, this matrix makes up a tuple
        ///  that performs a change of basis from the first camera's coordinate system to the second camera's
        ///  coordinate system. Note that, in general, t can not be used for this tuple, see the parameter
        ///  described below.
        /// </param>
        /// <param name="t">
        /// Output translation vector. This vector is obtained by @ref decomposeEssentialMat and
        ///  therefore is only known up to scale, i.e. t is the direction of the translation vector and has unit
        ///  length.
        /// </param>
        /// <param name="mask">
        /// Input/output mask for inliers in points1 and points2. If it is not empty, then it marks
        ///  inliers in points1 and points2 for the given essential matrix E. Only these inliers will be used to
        ///  recover pose. In the output mask only inliers which pass the chirality check.
        /// </param>
        /// <remarks>
        ///  This function decomposes an essential matrix using @ref decomposeEssentialMat and then verifies
        ///  possible pose hypotheses by doing chirality check. The chirality check means that the
        ///  triangulated 3D points should have positive depth. Some details can be found in @cite Nister03.
        /// 
        ///  This function can be used to process the output E and mask from @ref findEssentialMat. In this
        ///  scenario, points1 and points2 are the same input for #findEssentialMat :
        /// </remarks>
        /// <code language="c++">
        ///      // Example. Estimation of fundamental matrix using the RANSAC algorithm
        ///      int point_count = 100;
        ///      vector<Point2f> points1(point_count);
        ///      vector<Point2f> points2(point_count);
        /// 
        ///      // initialize the points here ...
        ///      for( int i = 0; i < point_count; i++ )
        ///      {
        ///          points1[i] = ...;
        ///          points2[i] = ...;
        ///      }
        /// 
        ///      // cametra matrix with both focal lengths = 1, and principal point = (0, 0)
        ///      Mat cameraMatrix = Mat::eye(3, 3, CV_64F);
        /// 
        ///      Mat E, R, t, mask;
        /// 
        ///      E = findEssentialMat(points1, points2, cameraMatrix, RANSAC, 0.999, 1.0, mask);
        ///      recoverPose(E, points1, points2, cameraMatrix, R, t, mask);
        /// </code>
        public static int recoverPose(Mat E, Mat points1, Mat points2, Mat cameraMatrix, Mat R, Mat t)
        {
            E?.ThrowIfDisposed();
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            t?.ThrowIfDisposed();

            return geometry_Geometry_recoverPose_16(E._nativeObj, points1._nativeObj, points2._nativeObj, cameraMatrix._nativeObj, R._nativeObj, t._nativeObj);

        }

        //
        // C++:  int cv::recoverPose(Mat E, Mat points1, Mat points2, Mat& R, Mat& t, double focal = 1.0, Point2d pp = Point2d(0, 0), Mat& mask = Mat())
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="E">
        /// The input essential matrix.
        /// </param>
        /// <param name="points1">
        /// Array of N 2D points from the first image. The point coordinates should be
        ///  floating-point (single or double precision).
        /// </param>
        /// <param name="points2">
        /// Array of the second image points of the same size and format as points1 .
        /// </param>
        /// <param name="R">
        /// Output rotation matrix. Together with the translation vector, this matrix makes up a tuple
        ///  that performs a change of basis from the first camera's coordinate system to the second camera's
        ///  coordinate system. Note that, in general, t can not be used for this tuple, see the parameter
        ///  description below.
        /// </param>
        /// <param name="t">
        /// Output translation vector. This vector is obtained by @ref decomposeEssentialMat and
        ///  therefore is only known up to scale, i.e. t is the direction of the translation vector and has unit
        ///  length.
        /// </param>
        /// <param name="focal">
        /// Focal length of the camera. Note that this function assumes that points1 and points2
        ///  are feature points from cameras with same focal length and principal point.
        /// </param>
        /// <param name="pp">
        /// principal point of the camera.
        /// </param>
        /// <param name="mask">
        /// Input/output mask for inliers in points1 and points2. If it is not empty, then it marks
        ///  inliers in points1 and points2 for the given essential matrix E. Only these inliers will be used to
        ///  recover pose. In the output mask only inliers which pass the chirality check.
        /// </param>
        /// <remarks>
        ///  This function differs from the one above that it computes camera intrinsic matrix from focal length and
        ///  principal point:
        /// 
        ///  \f[A =
        ///  \begin{bmatrix}
        ///  f & 0 & x_{pp}  \\
        ///  0 & f & y_{pp}  \\
        ///  0 & 0 & 1
        ///  \end{bmatrix}\f]
        /// </remarks>
        public static int recoverPose(Mat E, Mat points1, Mat points2, Mat R, Mat t, double focal, Point pp, Mat mask)
        {
            E?.ThrowIfDisposed();
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            t?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();

            return geometry_Geometry_recoverPose_17(E._nativeObj, points1._nativeObj, points2._nativeObj, R._nativeObj, t._nativeObj, focal, pp.x, pp.y, mask._nativeObj);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="E">
        /// The input essential matrix.
        /// </param>
        /// <param name="points1">
        /// Array of N 2D points from the first image. The point coordinates should be
        ///  floating-point (single or double precision).
        /// </param>
        /// <param name="points2">
        /// Array of the second image points of the same size and format as points1 .
        /// </param>
        /// <param name="R">
        /// Output rotation matrix. Together with the translation vector, this matrix makes up a tuple
        ///  that performs a change of basis from the first camera's coordinate system to the second camera's
        ///  coordinate system. Note that, in general, t can not be used for this tuple, see the parameter
        ///  description below.
        /// </param>
        /// <param name="t">
        /// Output translation vector. This vector is obtained by @ref decomposeEssentialMat and
        ///  therefore is only known up to scale, i.e. t is the direction of the translation vector and has unit
        ///  length.
        /// </param>
        /// <param name="focal">
        /// Focal length of the camera. Note that this function assumes that points1 and points2
        ///  are feature points from cameras with same focal length and principal point.
        /// </param>
        /// <param name="pp">
        /// principal point of the camera.
        /// </param>
        /// <param name="mask">
        /// Input/output mask for inliers in points1 and points2. If it is not empty, then it marks
        ///  inliers in points1 and points2 for the given essential matrix E. Only these inliers will be used to
        ///  recover pose. In the output mask only inliers which pass the chirality check.
        /// </param>
        /// <remarks>
        ///  This function differs from the one above that it computes camera intrinsic matrix from focal length and
        ///  principal point:
        /// 
        ///  \f[A =
        ///  \begin{bmatrix}
        ///  f & 0 & x_{pp}  \\
        ///  0 & f & y_{pp}  \\
        ///  0 & 0 & 1
        ///  \end{bmatrix}\f]
        /// </remarks>
        public static int recoverPose(Mat E, Mat points1, Mat points2, Mat R, Mat t, double focal, Point pp)
        {
            E?.ThrowIfDisposed();
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            t?.ThrowIfDisposed();

            return geometry_Geometry_recoverPose_18(E._nativeObj, points1._nativeObj, points2._nativeObj, R._nativeObj, t._nativeObj, focal, pp.x, pp.y);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="E">
        /// The input essential matrix.
        /// </param>
        /// <param name="points1">
        /// Array of N 2D points from the first image. The point coordinates should be
        ///  floating-point (single or double precision).
        /// </param>
        /// <param name="points2">
        /// Array of the second image points of the same size and format as points1 .
        /// </param>
        /// <param name="R">
        /// Output rotation matrix. Together with the translation vector, this matrix makes up a tuple
        ///  that performs a change of basis from the first camera's coordinate system to the second camera's
        ///  coordinate system. Note that, in general, t can not be used for this tuple, see the parameter
        ///  description below.
        /// </param>
        /// <param name="t">
        /// Output translation vector. This vector is obtained by @ref decomposeEssentialMat and
        ///  therefore is only known up to scale, i.e. t is the direction of the translation vector and has unit
        ///  length.
        /// </param>
        /// <param name="focal">
        /// Focal length of the camera. Note that this function assumes that points1 and points2
        ///  are feature points from cameras with same focal length and principal point.
        /// </param>
        /// <param name="pp">
        /// principal point of the camera.
        /// </param>
        /// <param name="mask">
        /// Input/output mask for inliers in points1 and points2. If it is not empty, then it marks
        ///  inliers in points1 and points2 for the given essential matrix E. Only these inliers will be used to
        ///  recover pose. In the output mask only inliers which pass the chirality check.
        /// </param>
        /// <remarks>
        ///  This function differs from the one above that it computes camera intrinsic matrix from focal length and
        ///  principal point:
        /// 
        ///  \f[A =
        ///  \begin{bmatrix}
        ///  f & 0 & x_{pp}  \\
        ///  0 & f & y_{pp}  \\
        ///  0 & 0 & 1
        ///  \end{bmatrix}\f]
        /// </remarks>
        public static int recoverPose(Mat E, Mat points1, Mat points2, Mat R, Mat t, double focal)
        {
            E?.ThrowIfDisposed();
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            t?.ThrowIfDisposed();

            return geometry_Geometry_recoverPose_19(E._nativeObj, points1._nativeObj, points2._nativeObj, R._nativeObj, t._nativeObj, focal);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="E">
        /// The input essential matrix.
        /// </param>
        /// <param name="points1">
        /// Array of N 2D points from the first image. The point coordinates should be
        ///  floating-point (single or double precision).
        /// </param>
        /// <param name="points2">
        /// Array of the second image points of the same size and format as points1 .
        /// </param>
        /// <param name="R">
        /// Output rotation matrix. Together with the translation vector, this matrix makes up a tuple
        ///  that performs a change of basis from the first camera's coordinate system to the second camera's
        ///  coordinate system. Note that, in general, t can not be used for this tuple, see the parameter
        ///  description below.
        /// </param>
        /// <param name="t">
        /// Output translation vector. This vector is obtained by @ref decomposeEssentialMat and
        ///  therefore is only known up to scale, i.e. t is the direction of the translation vector and has unit
        ///  length.
        /// </param>
        /// <param name="focal">
        /// Focal length of the camera. Note that this function assumes that points1 and points2
        ///  are feature points from cameras with same focal length and principal point.
        /// </param>
        /// <param name="pp">
        /// principal point of the camera.
        /// </param>
        /// <param name="mask">
        /// Input/output mask for inliers in points1 and points2. If it is not empty, then it marks
        ///  inliers in points1 and points2 for the given essential matrix E. Only these inliers will be used to
        ///  recover pose. In the output mask only inliers which pass the chirality check.
        /// </param>
        /// <remarks>
        ///  This function differs from the one above that it computes camera intrinsic matrix from focal length and
        ///  principal point:
        /// 
        ///  \f[A =
        ///  \begin{bmatrix}
        ///  f & 0 & x_{pp}  \\
        ///  0 & f & y_{pp}  \\
        ///  0 & 0 & 1
        ///  \end{bmatrix}\f]
        /// </remarks>
        public static int recoverPose(Mat E, Mat points1, Mat points2, Mat R, Mat t)
        {
            E?.ThrowIfDisposed();
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            t?.ThrowIfDisposed();

            return geometry_Geometry_recoverPose_110(E._nativeObj, points1._nativeObj, points2._nativeObj, R._nativeObj, t._nativeObj);

        }

        //
        // C++:  int cv::recoverPose(Mat E, Mat points1, Mat points2, Mat cameraMatrix, Mat& R, Mat& t, double distanceThresh, Mat& mask = Mat(), Mat& triangulatedPoints = Mat())
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="E">
        /// The input essential matrix.
        /// </param>
        /// <param name="points1">
        /// Array of N 2D points from the first image. The point coordinates should be
        ///  floating-point (single or double precision).
        /// </param>
        /// <param name="points2">
        /// Array of the second image points of the same size and format as points1.
        /// </param>
        /// <param name="cameraMatrix">
        /// Camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        ///  Note that this function assumes that points1 and points2 are feature points from cameras with the
        ///  same camera intrinsic matrix.
        /// </param>
        /// <param name="R">
        /// Output rotation matrix. Together with the translation vector, this matrix makes up a tuple
        ///  that performs a change of basis from the first camera's coordinate system to the second camera's
        ///  coordinate system. Note that, in general, t can not be used for this tuple, see the parameter
        ///  description below.
        /// </param>
        /// <param name="t">
        /// Output translation vector. This vector is obtained by @ref decomposeEssentialMat and
        ///  therefore is only known up to scale, i.e. t is the direction of the translation vector and has unit
        ///  length.
        /// </param>
        /// <param name="distanceThresh">
        /// threshold distance which is used to filter out far away points (i.e. infinite
        ///  points).
        /// </param>
        /// <param name="mask">
        /// Input/output mask for inliers in points1 and points2. If it is not empty, then it marks
        ///  inliers in points1 and points2 for the given essential matrix E. Only these inliers will be used to
        ///  recover pose. In the output mask only inliers which pass the chirality check.
        /// </param>
        /// <param name="triangulatedPoints">
        /// 3D points which were reconstructed by triangulation.
        /// </param>
        /// <remarks>
        ///  This function differs from the one above that it outputs the triangulated 3D point that are used for
        ///  the chirality check.
        /// </remarks>
        public static int recoverPose(Mat E, Mat points1, Mat points2, Mat cameraMatrix, Mat R, Mat t, double distanceThresh, Mat mask, Mat triangulatedPoints)
        {
            E?.ThrowIfDisposed();
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            t?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            triangulatedPoints?.ThrowIfDisposed();

            return geometry_Geometry_recoverPose_111(E._nativeObj, points1._nativeObj, points2._nativeObj, cameraMatrix._nativeObj, R._nativeObj, t._nativeObj, distanceThresh, mask._nativeObj, triangulatedPoints._nativeObj);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="E">
        /// The input essential matrix.
        /// </param>
        /// <param name="points1">
        /// Array of N 2D points from the first image. The point coordinates should be
        ///  floating-point (single or double precision).
        /// </param>
        /// <param name="points2">
        /// Array of the second image points of the same size and format as points1.
        /// </param>
        /// <param name="cameraMatrix">
        /// Camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        ///  Note that this function assumes that points1 and points2 are feature points from cameras with the
        ///  same camera intrinsic matrix.
        /// </param>
        /// <param name="R">
        /// Output rotation matrix. Together with the translation vector, this matrix makes up a tuple
        ///  that performs a change of basis from the first camera's coordinate system to the second camera's
        ///  coordinate system. Note that, in general, t can not be used for this tuple, see the parameter
        ///  description below.
        /// </param>
        /// <param name="t">
        /// Output translation vector. This vector is obtained by @ref decomposeEssentialMat and
        ///  therefore is only known up to scale, i.e. t is the direction of the translation vector and has unit
        ///  length.
        /// </param>
        /// <param name="distanceThresh">
        /// threshold distance which is used to filter out far away points (i.e. infinite
        ///  points).
        /// </param>
        /// <param name="mask">
        /// Input/output mask for inliers in points1 and points2. If it is not empty, then it marks
        ///  inliers in points1 and points2 for the given essential matrix E. Only these inliers will be used to
        ///  recover pose. In the output mask only inliers which pass the chirality check.
        /// </param>
        /// <param name="triangulatedPoints">
        /// 3D points which were reconstructed by triangulation.
        /// </param>
        /// <remarks>
        ///  This function differs from the one above that it outputs the triangulated 3D point that are used for
        ///  the chirality check.
        /// </remarks>
        public static int recoverPose(Mat E, Mat points1, Mat points2, Mat cameraMatrix, Mat R, Mat t, double distanceThresh, Mat mask)
        {
            E?.ThrowIfDisposed();
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            t?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();

            return geometry_Geometry_recoverPose_112(E._nativeObj, points1._nativeObj, points2._nativeObj, cameraMatrix._nativeObj, R._nativeObj, t._nativeObj, distanceThresh, mask._nativeObj);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="E">
        /// The input essential matrix.
        /// </param>
        /// <param name="points1">
        /// Array of N 2D points from the first image. The point coordinates should be
        ///  floating-point (single or double precision).
        /// </param>
        /// <param name="points2">
        /// Array of the second image points of the same size and format as points1.
        /// </param>
        /// <param name="cameraMatrix">
        /// Camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        ///  Note that this function assumes that points1 and points2 are feature points from cameras with the
        ///  same camera intrinsic matrix.
        /// </param>
        /// <param name="R">
        /// Output rotation matrix. Together with the translation vector, this matrix makes up a tuple
        ///  that performs a change of basis from the first camera's coordinate system to the second camera's
        ///  coordinate system. Note that, in general, t can not be used for this tuple, see the parameter
        ///  description below.
        /// </param>
        /// <param name="t">
        /// Output translation vector. This vector is obtained by @ref decomposeEssentialMat and
        ///  therefore is only known up to scale, i.e. t is the direction of the translation vector and has unit
        ///  length.
        /// </param>
        /// <param name="distanceThresh">
        /// threshold distance which is used to filter out far away points (i.e. infinite
        ///  points).
        /// </param>
        /// <param name="mask">
        /// Input/output mask for inliers in points1 and points2. If it is not empty, then it marks
        ///  inliers in points1 and points2 for the given essential matrix E. Only these inliers will be used to
        ///  recover pose. In the output mask only inliers which pass the chirality check.
        /// </param>
        /// <param name="triangulatedPoints">
        /// 3D points which were reconstructed by triangulation.
        /// </param>
        /// <remarks>
        ///  This function differs from the one above that it outputs the triangulated 3D point that are used for
        ///  the chirality check.
        /// </remarks>
        public static int recoverPose(Mat E, Mat points1, Mat points2, Mat cameraMatrix, Mat R, Mat t, double distanceThresh)
        {
            E?.ThrowIfDisposed();
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            t?.ThrowIfDisposed();

            return geometry_Geometry_recoverPose_113(E._nativeObj, points1._nativeObj, points2._nativeObj, cameraMatrix._nativeObj, R._nativeObj, t._nativeObj, distanceThresh);

        }

        //
        // C++:  void cv::computeCorrespondEpilines(Mat points, int whichImage, Mat F, Mat& lines)
        //

        /// <summary>
        ///  For points in an image of a stereo pair, computes the corresponding epilines in the other image.
        /// </summary>
        /// <param name="points">
        /// Input points. \f$N \times 1\f$ or \f$1 \times N\f$ matrix of type CV_32FC2 or
        ///  vector&lt;Point2f&gt; .
        /// </param>
        /// <param name="whichImage">
        /// Index of the image (1 or 2) that contains the points .
        /// </param>
        /// <param name="F">
        /// Fundamental matrix that can be estimated using #findFundamentalMat or #stereoRectify .
        /// </param>
        /// <param name="lines">
        /// Output vector of the epipolar lines corresponding to the points in the other image.
        ///  Each line \f$ax + by + c=0\f$ is encoded by 3 numbers \f$(a, b, c)\f$ .
        /// </param>
        /// <remarks>
        ///  For every point in one of the two images of a stereo pair, the function finds the equation of the
        ///  corresponding epipolar line in the other image.
        /// 
        ///  From the fundamental matrix definition (see #findFundamentalMat ), line \f$l^{(2)}_i\f$ in the second
        ///  image for the point \f$p^{(1)}_i\f$ in the first image (when whichImage=1 ) is computed as:
        /// 
        ///  \f[l^{(2)}_i = F p^{(1)}_i\f]
        /// 
        ///  And vice versa, when whichImage=2, \f$l^{(1)}_i\f$ is computed from \f$p^{(2)}_i\f$ as:
        /// 
        ///  \f[l^{(1)}_i = F^T p^{(2)}_i\f]
        /// 
        ///  Line coefficients are defined up to a scale. They are normalized so that \f$a_i^2+b_i^2=1\f$ .
        /// </remarks>
        public static void computeCorrespondEpilines(Mat points, int whichImage, Mat F, Mat lines)
        {
            points?.ThrowIfDisposed();
            F?.ThrowIfDisposed();
            lines?.ThrowIfDisposed();

            geometry_Geometry_computeCorrespondEpilines_10(points._nativeObj, whichImage, F._nativeObj, lines._nativeObj);

        }

        //
        // C++:  void cv::triangulatePoints(Mat projMatr1, Mat projMatr2, Mat projPoints1, Mat projPoints2, Mat& points4D)
        //

        /// <summary>
        ///  This function reconstructs 3-dimensional points (in homogeneous coordinates) by using
        ///  their observations with a stereo camera.
        /// </summary>
        /// <param name="projMatr1">
        /// 3x4 projection matrix of the first camera, i.e. this matrix projects 3D points
        ///  given in the world's coordinate system into the first image.
        /// </param>
        /// <param name="projMatr2">
        /// 3x4 projection matrix of the second camera, i.e. this matrix projects 3D points
        ///  given in the world's coordinate system into the second image.
        /// </param>
        /// <param name="projPoints1">
        /// 2xN array of feature points in the first image. In the case of the c++ version,
        ///  it can be also a vector of feature points or two-channel matrix of size 1xN or Nx1.
        /// </param>
        /// <param name="projPoints2">
        /// 2xN array of corresponding points in the second image. In the case of the c++
        ///  version, it can be also a vector of feature points or two-channel matrix of size 1xN or Nx1.
        /// </param>
        /// <param name="points4D">
        /// 4xN array of reconstructed points in homogeneous coordinates. These points are
        ///  returned in the world's coordinate system.
        /// </param>
        /// <remarks>
        ///  @note
        ///     Keep in mind that all input data should be of float type in order for this function to work.
        /// 
        ///  @note
        ///     If the projection matrices from @ref stereoRectify are used, then the returned points are
        ///     represented in the first camera's rectified coordinate system.
        /// 
        ///  @sa
        ///     reprojectImageTo3D
        /// </remarks>
        public static void triangulatePoints(Mat projMatr1, Mat projMatr2, Mat projPoints1, Mat projPoints2, Mat points4D)
        {
            projMatr1?.ThrowIfDisposed();
            projMatr2?.ThrowIfDisposed();
            projPoints1?.ThrowIfDisposed();
            projPoints2?.ThrowIfDisposed();
            points4D?.ThrowIfDisposed();

            geometry_Geometry_triangulatePoints_10(projMatr1._nativeObj, projMatr2._nativeObj, projPoints1._nativeObj, projPoints2._nativeObj, points4D._nativeObj);

        }

        //
        // C++:  void cv::correctMatches(Mat F, Mat points1, Mat points2, Mat& newPoints1, Mat& newPoints2)
        //

        /// <summary>
        ///  Refines coordinates of corresponding points.
        /// </summary>
        /// <param name="F">
        /// 3x3 fundamental matrix.
        /// </param>
        /// <param name="points1">
        /// 1xN array containing the first set of points.
        /// </param>
        /// <param name="points2">
        /// 1xN array containing the second set of points.
        /// </param>
        /// <param name="newPoints1">
        /// The optimized points1.
        /// </param>
        /// <param name="newPoints2">
        /// The optimized points2.
        /// </param>
        /// <remarks>
        ///  The function implements the Optimal Triangulation Method (see Multiple View Geometry @cite HartleyZ00 for details).
        ///  For each given point correspondence points1[i] &lt;-&gt; points2[i], and a fundamental matrix F, it
        ///  computes the corrected correspondences newPoints1[i] &lt;-&gt; newPoints2[i] that minimize the geometric
        ///  error \f$d(points1[i], newPoints1[i])^2 + d(points2[i],newPoints2[i])^2\f$ (where \f$d(a,b)\f$ is the
        ///  geometric distance between points \f$a\f$ and \f$b\f$ ) subject to the epipolar constraint
        ///  \f$newPoints2^T \cdot F \cdot newPoints1 = 0\f$ .
        /// </remarks>
        public static void correctMatches(Mat F, Mat points1, Mat points2, Mat newPoints1, Mat newPoints2)
        {
            F?.ThrowIfDisposed();
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();
            newPoints1?.ThrowIfDisposed();
            newPoints2?.ThrowIfDisposed();

            geometry_Geometry_correctMatches_10(F._nativeObj, points1._nativeObj, points2._nativeObj, newPoints1._nativeObj, newPoints2._nativeObj);

        }

        //
        // C++:  double cv::sampsonDistance(Mat pt1, Mat pt2, Mat F)
        //

        /// <summary>
        ///  Calculates the Sampson Distance between two points.
        /// </summary>
        /// <remarks>
        ///  The function cv::sampsonDistance calculates and returns the first order approximation of the geometric error as:
        ///  \f[
        ///  sd( \texttt{pt1} , \texttt{pt2} )=
        ///  \frac{(\texttt{pt2}^t \cdot \texttt{F} \cdot \texttt{pt1})^2}
        ///  {((\texttt{F} \cdot \texttt{pt1})(0))^2 +
        ///  ((\texttt{F} \cdot \texttt{pt1})(1))^2 +
        ///  ((\texttt{F}^t \cdot \texttt{pt2})(0))^2 +
        ///  ((\texttt{F}^t \cdot \texttt{pt2})(1))^2}
        ///  \f]
        ///  The fundamental matrix may be calculated using the #findFundamentalMat function. See @cite HartleyZ00 11.4.3 for details.
        /// </remarks>
        /// <param name="pt1">
        /// first homogeneous 2d point
        /// </param>
        /// <param name="pt2">
        /// second homogeneous 2d point
        /// </param>
        /// <param name="F">
        /// fundamental matrix
        /// </param>
        /// <returns>
        ///  The computed Sampson distance.
        /// </returns>
        public static double sampsonDistance(Mat pt1, Mat pt2, Mat F)
        {
            pt1?.ThrowIfDisposed();
            pt2?.ThrowIfDisposed();
            F?.ThrowIfDisposed();

            return geometry_Geometry_sampsonDistance_10(pt1._nativeObj, pt2._nativeObj, F._nativeObj);

        }

        //
        // C++:  bool cv::estimateAffine3D(Mat src, Mat dst, Mat& _out, Mat& inliers, double ransacThreshold = 3, double confidence = 0.99)
        //

        /// <summary>
        ///  Computes an optimal affine transformation between two 3D point sets.
        /// </summary>
        /// <remarks>
        ///  It computes
        ///  \f[
        ///  \begin{bmatrix}
        ///  x\\
        ///  y\\
        ///  z\\
        ///  \end{bmatrix}
        ///  =
        ///  \begin{bmatrix}
        ///  a_{11} & a_{12} & a_{13}\\
        ///  a_{21} & a_{22} & a_{23}\\
        ///  a_{31} & a_{32} & a_{33}\\
        ///  \end{bmatrix}
        ///  \begin{bmatrix}
        ///  X\\
        ///  Y\\
        ///  Z\\
        ///  \end{bmatrix}
        ///  +
        ///  \begin{bmatrix}
        ///  b_1\\
        ///  b_2\\
        ///  b_3\\
        ///  \end{bmatrix}
        ///  \f]
        /// </remarks>
        /// <param name="src">
        /// First input 3D point set containing \f$(X,Y,Z)\f$.
        /// </param>
        /// <param name="dst">
        /// Second input 3D point set containing \f$(x,y,z)\f$.
        /// </param>
        /// <param name="out">
        /// Output 3D affine transformation matrix \f$3 \times 4\f$ of the form
        ///  \f[
        ///  \begin{bmatrix}
        ///  a_{11} & a_{12} & a_{13} & b_1\\
        ///  a_{21} & a_{22} & a_{23} & b_2\\
        ///  a_{31} & a_{32} & a_{33} & b_3\\
        ///  \end{bmatrix}
        ///  \f]
        /// </param>
        /// <param name="inliers">
        /// Output vector indicating which points are inliers (1-inlier, 0-outlier).
        /// </param>
        /// <param name="ransacThreshold">
        /// Maximum reprojection error in the RANSAC algorithm to consider a point as
        ///  an inlier.
        /// </param>
        /// <param name="confidence">
        /// Confidence level, between 0 and 1, for the estimated transformation. Anything
        ///  between 0.95 and 0.99 is usually good enough. Values too close to 1 can slow down the estimation
        ///  significantly. Values lower than 0.8-0.9 can result in an incorrectly estimated transformation.
        /// </param>
        /// <returns>
        ///  Whether a solution was found.
        /// </returns>
        /// <remarks>
        ///  The function estimates an optimal 3D affine transformation between two 3D point sets using the
        ///  RANSAC algorithm.
        /// </remarks>
        public static bool estimateAffine3D(Mat src, Mat dst, Mat _out, Mat inliers, double ransacThreshold, double confidence)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            _out?.ThrowIfDisposed();
            inliers?.ThrowIfDisposed();

            return geometry_Geometry_estimateAffine3D_10(src._nativeObj, dst._nativeObj, _out._nativeObj, inliers._nativeObj, ransacThreshold, confidence);

        }

        /// <summary>
        ///  Computes an optimal affine transformation between two 3D point sets.
        /// </summary>
        /// <remarks>
        ///  It computes
        ///  \f[
        ///  \begin{bmatrix}
        ///  x\\
        ///  y\\
        ///  z\\
        ///  \end{bmatrix}
        ///  =
        ///  \begin{bmatrix}
        ///  a_{11} & a_{12} & a_{13}\\
        ///  a_{21} & a_{22} & a_{23}\\
        ///  a_{31} & a_{32} & a_{33}\\
        ///  \end{bmatrix}
        ///  \begin{bmatrix}
        ///  X\\
        ///  Y\\
        ///  Z\\
        ///  \end{bmatrix}
        ///  +
        ///  \begin{bmatrix}
        ///  b_1\\
        ///  b_2\\
        ///  b_3\\
        ///  \end{bmatrix}
        ///  \f]
        /// </remarks>
        /// <param name="src">
        /// First input 3D point set containing \f$(X,Y,Z)\f$.
        /// </param>
        /// <param name="dst">
        /// Second input 3D point set containing \f$(x,y,z)\f$.
        /// </param>
        /// <param name="out">
        /// Output 3D affine transformation matrix \f$3 \times 4\f$ of the form
        ///  \f[
        ///  \begin{bmatrix}
        ///  a_{11} & a_{12} & a_{13} & b_1\\
        ///  a_{21} & a_{22} & a_{23} & b_2\\
        ///  a_{31} & a_{32} & a_{33} & b_3\\
        ///  \end{bmatrix}
        ///  \f]
        /// </param>
        /// <param name="inliers">
        /// Output vector indicating which points are inliers (1-inlier, 0-outlier).
        /// </param>
        /// <param name="ransacThreshold">
        /// Maximum reprojection error in the RANSAC algorithm to consider a point as
        ///  an inlier.
        /// </param>
        /// <param name="confidence">
        /// Confidence level, between 0 and 1, for the estimated transformation. Anything
        ///  between 0.95 and 0.99 is usually good enough. Values too close to 1 can slow down the estimation
        ///  significantly. Values lower than 0.8-0.9 can result in an incorrectly estimated transformation.
        /// </param>
        /// <returns>
        ///  Whether a solution was found.
        /// </returns>
        /// <remarks>
        ///  The function estimates an optimal 3D affine transformation between two 3D point sets using the
        ///  RANSAC algorithm.
        /// </remarks>
        public static bool estimateAffine3D(Mat src, Mat dst, Mat _out, Mat inliers, double ransacThreshold)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            _out?.ThrowIfDisposed();
            inliers?.ThrowIfDisposed();

            return geometry_Geometry_estimateAffine3D_11(src._nativeObj, dst._nativeObj, _out._nativeObj, inliers._nativeObj, ransacThreshold);

        }

        /// <summary>
        ///  Computes an optimal affine transformation between two 3D point sets.
        /// </summary>
        /// <remarks>
        ///  It computes
        ///  \f[
        ///  \begin{bmatrix}
        ///  x\\
        ///  y\\
        ///  z\\
        ///  \end{bmatrix}
        ///  =
        ///  \begin{bmatrix}
        ///  a_{11} & a_{12} & a_{13}\\
        ///  a_{21} & a_{22} & a_{23}\\
        ///  a_{31} & a_{32} & a_{33}\\
        ///  \end{bmatrix}
        ///  \begin{bmatrix}
        ///  X\\
        ///  Y\\
        ///  Z\\
        ///  \end{bmatrix}
        ///  +
        ///  \begin{bmatrix}
        ///  b_1\\
        ///  b_2\\
        ///  b_3\\
        ///  \end{bmatrix}
        ///  \f]
        /// </remarks>
        /// <param name="src">
        /// First input 3D point set containing \f$(X,Y,Z)\f$.
        /// </param>
        /// <param name="dst">
        /// Second input 3D point set containing \f$(x,y,z)\f$.
        /// </param>
        /// <param name="out">
        /// Output 3D affine transformation matrix \f$3 \times 4\f$ of the form
        ///  \f[
        ///  \begin{bmatrix}
        ///  a_{11} & a_{12} & a_{13} & b_1\\
        ///  a_{21} & a_{22} & a_{23} & b_2\\
        ///  a_{31} & a_{32} & a_{33} & b_3\\
        ///  \end{bmatrix}
        ///  \f]
        /// </param>
        /// <param name="inliers">
        /// Output vector indicating which points are inliers (1-inlier, 0-outlier).
        /// </param>
        /// <param name="ransacThreshold">
        /// Maximum reprojection error in the RANSAC algorithm to consider a point as
        ///  an inlier.
        /// </param>
        /// <param name="confidence">
        /// Confidence level, between 0 and 1, for the estimated transformation. Anything
        ///  between 0.95 and 0.99 is usually good enough. Values too close to 1 can slow down the estimation
        ///  significantly. Values lower than 0.8-0.9 can result in an incorrectly estimated transformation.
        /// </param>
        /// <returns>
        ///  Whether a solution was found.
        /// </returns>
        /// <remarks>
        ///  The function estimates an optimal 3D affine transformation between two 3D point sets using the
        ///  RANSAC algorithm.
        /// </remarks>
        public static bool estimateAffine3D(Mat src, Mat dst, Mat _out, Mat inliers)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            _out?.ThrowIfDisposed();
            inliers?.ThrowIfDisposed();

            return geometry_Geometry_estimateAffine3D_12(src._nativeObj, dst._nativeObj, _out._nativeObj, inliers._nativeObj);

        }

        //
        // C++:  Mat cv::estimateAffine3D(Mat src, Mat dst, double* scale = nullptr, bool force_rotation = true)
        //

        /// <summary>
        ///  Computes an optimal affine transformation between two 3D point sets.
        /// </summary>
        /// <remarks>
        ///  It computes \f$R,s,t\f$ minimizing \f$\sum{i} dst_i - c \cdot R \cdot src_i \f$
        ///  where \f$R\f$ is a 3x3 rotation matrix, \f$t\f$ is a 3x1 translation vector and \f$s\f$ is a
        ///  scalar size value. This is an implementation of the algorithm by Umeyama \cite umeyama1991least .
        ///  The estimated affine transform has a homogeneous scale which is a subclass of affine
        ///  transformations with 7 degrees of freedom. The paired point sets need to comprise at least 3
        ///  points each.
        /// </remarks>
        /// <param name="src">
        /// First input 3D point set.
        /// </param>
        /// <param name="dst">
        /// Second input 3D point set.
        /// </param>
        /// <param name="scale">
        /// If null is passed, the scale parameter c will be assumed to be 1.0.
        ///  Else the pointed-to variable will be set to the optimal scale.
        /// </param>
        /// <param name="force_rotation">
        /// If true, the returned rotation will never be a reflection.
        ///  This might be unwanted, e.g. when optimizing a transform between a right- and a
        ///  left-handed coordinate system.
        /// </param>
        /// <returns>
        ///  3D affine transformation matrix \f$3 \times 4\f$ of the form
        ///  \f[T =
        ///  \begin{bmatrix}
        ///  R & t\\
        ///  \end{bmatrix}
        ///  \f]
        /// </returns>
        public static Mat estimateAffine3D(Mat src, Mat dst, double[] scale, bool force_rotation)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            double[] scale_out = new double[1];
            Mat retVal = new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_estimateAffine3D_13(src._nativeObj, dst._nativeObj, scale_out, force_rotation)));
            if (scale != null)
            {
                scale[0] = (double)scale_out[0];
            }

            return retVal;
        }

        /// <summary>
        ///  Computes an optimal affine transformation between two 3D point sets.
        /// </summary>
        /// <remarks>
        ///  It computes \f$R,s,t\f$ minimizing \f$\sum{i} dst_i - c \cdot R \cdot src_i \f$
        ///  where \f$R\f$ is a 3x3 rotation matrix, \f$t\f$ is a 3x1 translation vector and \f$s\f$ is a
        ///  scalar size value. This is an implementation of the algorithm by Umeyama \cite umeyama1991least .
        ///  The estimated affine transform has a homogeneous scale which is a subclass of affine
        ///  transformations with 7 degrees of freedom. The paired point sets need to comprise at least 3
        ///  points each.
        /// </remarks>
        /// <param name="src">
        /// First input 3D point set.
        /// </param>
        /// <param name="dst">
        /// Second input 3D point set.
        /// </param>
        /// <param name="scale">
        /// If null is passed, the scale parameter c will be assumed to be 1.0.
        ///  Else the pointed-to variable will be set to the optimal scale.
        /// </param>
        /// <param name="force_rotation">
        /// If true, the returned rotation will never be a reflection.
        ///  This might be unwanted, e.g. when optimizing a transform between a right- and a
        ///  left-handed coordinate system.
        /// </param>
        /// <returns>
        ///  3D affine transformation matrix \f$3 \times 4\f$ of the form
        ///  \f[T =
        ///  \begin{bmatrix}
        ///  R & t\\
        ///  \end{bmatrix}
        ///  \f]
        /// </returns>
        public static Mat estimateAffine3D(Mat src, Mat dst, double[] scale)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            double[] scale_out = new double[1];
            Mat retVal = new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_estimateAffine3D_14(src._nativeObj, dst._nativeObj, scale_out)));
            if (scale != null)
            {
                scale[0] = (double)scale_out[0];
            }

            return retVal;
        }

        /// <summary>
        ///  Computes an optimal affine transformation between two 3D point sets.
        /// </summary>
        /// <remarks>
        ///  It computes \f$R,s,t\f$ minimizing \f$\sum{i} dst_i - c \cdot R \cdot src_i \f$
        ///  where \f$R\f$ is a 3x3 rotation matrix, \f$t\f$ is a 3x1 translation vector and \f$s\f$ is a
        ///  scalar size value. This is an implementation of the algorithm by Umeyama \cite umeyama1991least .
        ///  The estimated affine transform has a homogeneous scale which is a subclass of affine
        ///  transformations with 7 degrees of freedom. The paired point sets need to comprise at least 3
        ///  points each.
        /// </remarks>
        /// <param name="src">
        /// First input 3D point set.
        /// </param>
        /// <param name="dst">
        /// Second input 3D point set.
        /// </param>
        /// <param name="scale">
        /// If null is passed, the scale parameter c will be assumed to be 1.0.
        ///  Else the pointed-to variable will be set to the optimal scale.
        /// </param>
        /// <param name="force_rotation">
        /// If true, the returned rotation will never be a reflection.
        ///  This might be unwanted, e.g. when optimizing a transform between a right- and a
        ///  left-handed coordinate system.
        /// </param>
        /// <returns>
        ///  3D affine transformation matrix \f$3 \times 4\f$ of the form
        ///  \f[T =
        ///  \begin{bmatrix}
        ///  R & t\\
        ///  \end{bmatrix}
        ///  \f]
        /// </returns>
        public static Mat estimateAffine3D(Mat src, Mat dst)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_estimateAffine3D_15(src._nativeObj, dst._nativeObj)));

        }

        //
        // C++:  bool cv::estimateTranslation3D(Mat src, Mat dst, Mat& _out, Mat& inliers, double ransacThreshold = 3, double confidence = 0.99)
        //

        /// <summary>
        ///  Computes an optimal translation between two 3D point sets.
        /// </summary>
        /// <remarks>
        ///     It computes
        ///     \f[
        ///     \begin{bmatrix}
        ///     x\\
        ///     y\\
        ///     z\\
        ///     \end{bmatrix}
        ///     =
        ///     \begin{bmatrix}
        ///     X\\
        ///     Y\\
        ///     Z\\
        ///     \end{bmatrix}
        ///     +
        ///     \begin{bmatrix}
        ///     b_1\\
        ///     b_2\\
        ///     b_3\\
        ///     \end{bmatrix}
        ///     \f]
        /// </remarks>
        /// <param name="src">
        /// First input 3D point set containing \f$(X,Y,Z)\f$.
        /// </param>
        /// <param name="dst">
        /// Second input 3D point set containing \f$(x,y,z)\f$.
        /// </param>
        /// <param name="out">
        /// Output 3D translation vector \f$3 \times 1\f$ of the form
        ///     \f[
        ///     \begin{bmatrix}
        ///     b_1 \\
        ///     b_2 \\
        ///     b_3 \\
        ///     \end{bmatrix}
        ///     \f]
        /// </param>
        /// <param name="inliers">
        /// Output vector indicating which points are inliers (1-inlier, 0-outlier).
        /// </param>
        /// <param name="ransacThreshold">
        /// Maximum reprojection error in the RANSAC algorithm to consider a point as
        ///     an inlier.
        /// </param>
        /// <param name="confidence">
        /// Confidence level, between 0 and 1, for the estimated transformation. Anything
        ///     between 0.95 and 0.99 is usually good enough. Values too close to 1 can slow down the estimation
        ///     significantly. Values lower than 0.8-0.9 can result in an incorrectly estimated transformation.
        /// </param>
        /// <returns>
        ///  Whether a translation was found.
        /// </returns>
        /// <remarks>
        ///     The function estimates an optimal 3D translation between two 3D point sets using the
        ///     RANSAC algorithm.
        /// </remarks>
        public static bool estimateTranslation3D(Mat src, Mat dst, Mat _out, Mat inliers, double ransacThreshold, double confidence)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            _out?.ThrowIfDisposed();
            inliers?.ThrowIfDisposed();

            return geometry_Geometry_estimateTranslation3D_10(src._nativeObj, dst._nativeObj, _out._nativeObj, inliers._nativeObj, ransacThreshold, confidence);

        }

        /// <summary>
        ///  Computes an optimal translation between two 3D point sets.
        /// </summary>
        /// <remarks>
        ///     It computes
        ///     \f[
        ///     \begin{bmatrix}
        ///     x\\
        ///     y\\
        ///     z\\
        ///     \end{bmatrix}
        ///     =
        ///     \begin{bmatrix}
        ///     X\\
        ///     Y\\
        ///     Z\\
        ///     \end{bmatrix}
        ///     +
        ///     \begin{bmatrix}
        ///     b_1\\
        ///     b_2\\
        ///     b_3\\
        ///     \end{bmatrix}
        ///     \f]
        /// </remarks>
        /// <param name="src">
        /// First input 3D point set containing \f$(X,Y,Z)\f$.
        /// </param>
        /// <param name="dst">
        /// Second input 3D point set containing \f$(x,y,z)\f$.
        /// </param>
        /// <param name="out">
        /// Output 3D translation vector \f$3 \times 1\f$ of the form
        ///     \f[
        ///     \begin{bmatrix}
        ///     b_1 \\
        ///     b_2 \\
        ///     b_3 \\
        ///     \end{bmatrix}
        ///     \f]
        /// </param>
        /// <param name="inliers">
        /// Output vector indicating which points are inliers (1-inlier, 0-outlier).
        /// </param>
        /// <param name="ransacThreshold">
        /// Maximum reprojection error in the RANSAC algorithm to consider a point as
        ///     an inlier.
        /// </param>
        /// <param name="confidence">
        /// Confidence level, between 0 and 1, for the estimated transformation. Anything
        ///     between 0.95 and 0.99 is usually good enough. Values too close to 1 can slow down the estimation
        ///     significantly. Values lower than 0.8-0.9 can result in an incorrectly estimated transformation.
        /// </param>
        /// <returns>
        ///  Whether a translation was found.
        /// </returns>
        /// <remarks>
        ///     The function estimates an optimal 3D translation between two 3D point sets using the
        ///     RANSAC algorithm.
        /// </remarks>
        public static bool estimateTranslation3D(Mat src, Mat dst, Mat _out, Mat inliers, double ransacThreshold)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            _out?.ThrowIfDisposed();
            inliers?.ThrowIfDisposed();

            return geometry_Geometry_estimateTranslation3D_11(src._nativeObj, dst._nativeObj, _out._nativeObj, inliers._nativeObj, ransacThreshold);

        }

        /// <summary>
        ///  Computes an optimal translation between two 3D point sets.
        /// </summary>
        /// <remarks>
        ///     It computes
        ///     \f[
        ///     \begin{bmatrix}
        ///     x\\
        ///     y\\
        ///     z\\
        ///     \end{bmatrix}
        ///     =
        ///     \begin{bmatrix}
        ///     X\\
        ///     Y\\
        ///     Z\\
        ///     \end{bmatrix}
        ///     +
        ///     \begin{bmatrix}
        ///     b_1\\
        ///     b_2\\
        ///     b_3\\
        ///     \end{bmatrix}
        ///     \f]
        /// </remarks>
        /// <param name="src">
        /// First input 3D point set containing \f$(X,Y,Z)\f$.
        /// </param>
        /// <param name="dst">
        /// Second input 3D point set containing \f$(x,y,z)\f$.
        /// </param>
        /// <param name="out">
        /// Output 3D translation vector \f$3 \times 1\f$ of the form
        ///     \f[
        ///     \begin{bmatrix}
        ///     b_1 \\
        ///     b_2 \\
        ///     b_3 \\
        ///     \end{bmatrix}
        ///     \f]
        /// </param>
        /// <param name="inliers">
        /// Output vector indicating which points are inliers (1-inlier, 0-outlier).
        /// </param>
        /// <param name="ransacThreshold">
        /// Maximum reprojection error in the RANSAC algorithm to consider a point as
        ///     an inlier.
        /// </param>
        /// <param name="confidence">
        /// Confidence level, between 0 and 1, for the estimated transformation. Anything
        ///     between 0.95 and 0.99 is usually good enough. Values too close to 1 can slow down the estimation
        ///     significantly. Values lower than 0.8-0.9 can result in an incorrectly estimated transformation.
        /// </param>
        /// <returns>
        ///  Whether a translation was found.
        /// </returns>
        /// <remarks>
        ///     The function estimates an optimal 3D translation between two 3D point sets using the
        ///     RANSAC algorithm.
        /// </remarks>
        public static bool estimateTranslation3D(Mat src, Mat dst, Mat _out, Mat inliers)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            _out?.ThrowIfDisposed();
            inliers?.ThrowIfDisposed();

            return geometry_Geometry_estimateTranslation3D_12(src._nativeObj, dst._nativeObj, _out._nativeObj, inliers._nativeObj);

        }

        //
        // C++:  Mat cv::estimateAffine2D(Mat from, Mat to, Mat& inliers = Mat(), int method = RANSAC, double ransacReprojThreshold = 3, size_t maxIters = 2000, double confidence = 0.99, size_t refineIters = 10)
        //

        /// <summary>
        ///  Computes an optimal affine transformation between two 2D point sets.
        /// </summary>
        /// <remarks>
        ///  It computes
        ///  \f[
        ///  \begin{bmatrix}
        ///  x\\
        ///  y\\
        ///  \end{bmatrix}
        ///  =
        ///  \begin{bmatrix}
        ///  a_{11} & a_{12}\\
        ///  a_{21} & a_{22}\\
        ///  \end{bmatrix}
        ///  \begin{bmatrix}
        ///  X\\
        ///  Y\\
        ///  \end{bmatrix}
        ///  +
        ///  \begin{bmatrix}
        ///  b_1\\
        ///  b_2\\
        ///  \end{bmatrix}
        ///  \f]
        /// </remarks>
        /// <param name="from">
        /// First input 2D point set containing \f$(X,Y)\f$.
        /// </param>
        /// <param name="to">
        /// Second input 2D point set containing \f$(x,y)\f$.
        /// </param>
        /// <param name="inliers">
        /// Output vector indicating which points are inliers (1-inlier, 0-outlier).
        /// </param>
        /// <param name="method">
        /// Robust method used to compute transformation. The following methods are possible:
        ///  -   @ref RANSAC - RANSAC-based robust method
        ///  -   @ref LMEDS - Least-Median robust method
        ///  RANSAC is the default method.
        /// </param>
        /// <param name="ransacReprojThreshold">
        /// Maximum reprojection error in the RANSAC algorithm to consider
        ///  a point as an inlier. Applies only to RANSAC.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of robust method iterations.
        /// </param>
        /// <param name="confidence">
        /// Confidence level, between 0 and 1, for the estimated transformation. Anything
        ///  between 0.95 and 0.99 is usually good enough. Values too close to 1 can slow down the estimation
        ///  significantly. Values lower than 0.8-0.9 can result in an incorrectly estimated transformation.
        /// </param>
        /// <param name="refineIters">
        /// Maximum number of iterations of refining algorithm (Levenberg-Marquardt).
        ///  Passing 0 will disable refining, so the output matrix will be output of robust method.
        /// </param>
        /// <returns>
        ///  Output 2D affine transformation matrix \f$2 \times 3\f$ or empty matrix if transformation
        ///  could not be estimated. The returned matrix has the following form:
        ///  \f[
        ///  \begin{bmatrix}
        ///  a_{11} & a_{12} & b_1\\
        ///  a_{21} & a_{22} & b_2\\
        ///  \end{bmatrix}
        ///  \f]
        /// </returns>
        /// <remarks>
        ///  The function estimates an optimal 2D affine transformation between two 2D point sets using the
        ///  selected robust algorithm.
        /// 
        ///  The computed transformation is then refined further (using only inliers) with the
        ///  Levenberg-Marquardt method to reduce the re-projection error even more.
        /// 
        ///  @note
        ///  The RANSAC method can handle practically any ratio of outliers but needs a threshold to
        ///  distinguish inliers from outliers. The method LMeDS does not need any threshold but it works
        ///  correctly only when there are more than 50% of inliers.
        /// 
        ///  @sa estimateAffinePartial2D, getAffineTransform
        /// </remarks>
        public static Mat estimateAffine2D(Mat from, Mat to, Mat inliers, int method, double ransacReprojThreshold, long maxIters, double confidence, long refineIters)
        {
            from?.ThrowIfDisposed();
            to?.ThrowIfDisposed();
            inliers?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_estimateAffine2D_10(from._nativeObj, to._nativeObj, inliers._nativeObj, method, ransacReprojThreshold, maxIters, confidence, refineIters)));

        }

        /// <summary>
        ///  Computes an optimal affine transformation between two 2D point sets.
        /// </summary>
        /// <remarks>
        ///  It computes
        ///  \f[
        ///  \begin{bmatrix}
        ///  x\\
        ///  y\\
        ///  \end{bmatrix}
        ///  =
        ///  \begin{bmatrix}
        ///  a_{11} & a_{12}\\
        ///  a_{21} & a_{22}\\
        ///  \end{bmatrix}
        ///  \begin{bmatrix}
        ///  X\\
        ///  Y\\
        ///  \end{bmatrix}
        ///  +
        ///  \begin{bmatrix}
        ///  b_1\\
        ///  b_2\\
        ///  \end{bmatrix}
        ///  \f]
        /// </remarks>
        /// <param name="from">
        /// First input 2D point set containing \f$(X,Y)\f$.
        /// </param>
        /// <param name="to">
        /// Second input 2D point set containing \f$(x,y)\f$.
        /// </param>
        /// <param name="inliers">
        /// Output vector indicating which points are inliers (1-inlier, 0-outlier).
        /// </param>
        /// <param name="method">
        /// Robust method used to compute transformation. The following methods are possible:
        ///  -   @ref RANSAC - RANSAC-based robust method
        ///  -   @ref LMEDS - Least-Median robust method
        ///  RANSAC is the default method.
        /// </param>
        /// <param name="ransacReprojThreshold">
        /// Maximum reprojection error in the RANSAC algorithm to consider
        ///  a point as an inlier. Applies only to RANSAC.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of robust method iterations.
        /// </param>
        /// <param name="confidence">
        /// Confidence level, between 0 and 1, for the estimated transformation. Anything
        ///  between 0.95 and 0.99 is usually good enough. Values too close to 1 can slow down the estimation
        ///  significantly. Values lower than 0.8-0.9 can result in an incorrectly estimated transformation.
        /// </param>
        /// <param name="refineIters">
        /// Maximum number of iterations of refining algorithm (Levenberg-Marquardt).
        ///  Passing 0 will disable refining, so the output matrix will be output of robust method.
        /// </param>
        /// <returns>
        ///  Output 2D affine transformation matrix \f$2 \times 3\f$ or empty matrix if transformation
        ///  could not be estimated. The returned matrix has the following form:
        ///  \f[
        ///  \begin{bmatrix}
        ///  a_{11} & a_{12} & b_1\\
        ///  a_{21} & a_{22} & b_2\\
        ///  \end{bmatrix}
        ///  \f]
        /// </returns>
        /// <remarks>
        ///  The function estimates an optimal 2D affine transformation between two 2D point sets using the
        ///  selected robust algorithm.
        /// 
        ///  The computed transformation is then refined further (using only inliers) with the
        ///  Levenberg-Marquardt method to reduce the re-projection error even more.
        /// 
        ///  @note
        ///  The RANSAC method can handle practically any ratio of outliers but needs a threshold to
        ///  distinguish inliers from outliers. The method LMeDS does not need any threshold but it works
        ///  correctly only when there are more than 50% of inliers.
        /// 
        ///  @sa estimateAffinePartial2D, getAffineTransform
        /// </remarks>
        public static Mat estimateAffine2D(Mat from, Mat to, Mat inliers, int method, double ransacReprojThreshold, long maxIters, double confidence)
        {
            from?.ThrowIfDisposed();
            to?.ThrowIfDisposed();
            inliers?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_estimateAffine2D_11(from._nativeObj, to._nativeObj, inliers._nativeObj, method, ransacReprojThreshold, maxIters, confidence)));

        }

        /// <summary>
        ///  Computes an optimal affine transformation between two 2D point sets.
        /// </summary>
        /// <remarks>
        ///  It computes
        ///  \f[
        ///  \begin{bmatrix}
        ///  x\\
        ///  y\\
        ///  \end{bmatrix}
        ///  =
        ///  \begin{bmatrix}
        ///  a_{11} & a_{12}\\
        ///  a_{21} & a_{22}\\
        ///  \end{bmatrix}
        ///  \begin{bmatrix}
        ///  X\\
        ///  Y\\
        ///  \end{bmatrix}
        ///  +
        ///  \begin{bmatrix}
        ///  b_1\\
        ///  b_2\\
        ///  \end{bmatrix}
        ///  \f]
        /// </remarks>
        /// <param name="from">
        /// First input 2D point set containing \f$(X,Y)\f$.
        /// </param>
        /// <param name="to">
        /// Second input 2D point set containing \f$(x,y)\f$.
        /// </param>
        /// <param name="inliers">
        /// Output vector indicating which points are inliers (1-inlier, 0-outlier).
        /// </param>
        /// <param name="method">
        /// Robust method used to compute transformation. The following methods are possible:
        ///  -   @ref RANSAC - RANSAC-based robust method
        ///  -   @ref LMEDS - Least-Median robust method
        ///  RANSAC is the default method.
        /// </param>
        /// <param name="ransacReprojThreshold">
        /// Maximum reprojection error in the RANSAC algorithm to consider
        ///  a point as an inlier. Applies only to RANSAC.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of robust method iterations.
        /// </param>
        /// <param name="confidence">
        /// Confidence level, between 0 and 1, for the estimated transformation. Anything
        ///  between 0.95 and 0.99 is usually good enough. Values too close to 1 can slow down the estimation
        ///  significantly. Values lower than 0.8-0.9 can result in an incorrectly estimated transformation.
        /// </param>
        /// <param name="refineIters">
        /// Maximum number of iterations of refining algorithm (Levenberg-Marquardt).
        ///  Passing 0 will disable refining, so the output matrix will be output of robust method.
        /// </param>
        /// <returns>
        ///  Output 2D affine transformation matrix \f$2 \times 3\f$ or empty matrix if transformation
        ///  could not be estimated. The returned matrix has the following form:
        ///  \f[
        ///  \begin{bmatrix}
        ///  a_{11} & a_{12} & b_1\\
        ///  a_{21} & a_{22} & b_2\\
        ///  \end{bmatrix}
        ///  \f]
        /// </returns>
        /// <remarks>
        ///  The function estimates an optimal 2D affine transformation between two 2D point sets using the
        ///  selected robust algorithm.
        /// 
        ///  The computed transformation is then refined further (using only inliers) with the
        ///  Levenberg-Marquardt method to reduce the re-projection error even more.
        /// 
        ///  @note
        ///  The RANSAC method can handle practically any ratio of outliers but needs a threshold to
        ///  distinguish inliers from outliers. The method LMeDS does not need any threshold but it works
        ///  correctly only when there are more than 50% of inliers.
        /// 
        ///  @sa estimateAffinePartial2D, getAffineTransform
        /// </remarks>
        public static Mat estimateAffine2D(Mat from, Mat to, Mat inliers, int method, double ransacReprojThreshold, long maxIters)
        {
            from?.ThrowIfDisposed();
            to?.ThrowIfDisposed();
            inliers?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_estimateAffine2D_12(from._nativeObj, to._nativeObj, inliers._nativeObj, method, ransacReprojThreshold, maxIters)));

        }

        /// <summary>
        ///  Computes an optimal affine transformation between two 2D point sets.
        /// </summary>
        /// <remarks>
        ///  It computes
        ///  \f[
        ///  \begin{bmatrix}
        ///  x\\
        ///  y\\
        ///  \end{bmatrix}
        ///  =
        ///  \begin{bmatrix}
        ///  a_{11} & a_{12}\\
        ///  a_{21} & a_{22}\\
        ///  \end{bmatrix}
        ///  \begin{bmatrix}
        ///  X\\
        ///  Y\\
        ///  \end{bmatrix}
        ///  +
        ///  \begin{bmatrix}
        ///  b_1\\
        ///  b_2\\
        ///  \end{bmatrix}
        ///  \f]
        /// </remarks>
        /// <param name="from">
        /// First input 2D point set containing \f$(X,Y)\f$.
        /// </param>
        /// <param name="to">
        /// Second input 2D point set containing \f$(x,y)\f$.
        /// </param>
        /// <param name="inliers">
        /// Output vector indicating which points are inliers (1-inlier, 0-outlier).
        /// </param>
        /// <param name="method">
        /// Robust method used to compute transformation. The following methods are possible:
        ///  -   @ref RANSAC - RANSAC-based robust method
        ///  -   @ref LMEDS - Least-Median robust method
        ///  RANSAC is the default method.
        /// </param>
        /// <param name="ransacReprojThreshold">
        /// Maximum reprojection error in the RANSAC algorithm to consider
        ///  a point as an inlier. Applies only to RANSAC.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of robust method iterations.
        /// </param>
        /// <param name="confidence">
        /// Confidence level, between 0 and 1, for the estimated transformation. Anything
        ///  between 0.95 and 0.99 is usually good enough. Values too close to 1 can slow down the estimation
        ///  significantly. Values lower than 0.8-0.9 can result in an incorrectly estimated transformation.
        /// </param>
        /// <param name="refineIters">
        /// Maximum number of iterations of refining algorithm (Levenberg-Marquardt).
        ///  Passing 0 will disable refining, so the output matrix will be output of robust method.
        /// </param>
        /// <returns>
        ///  Output 2D affine transformation matrix \f$2 \times 3\f$ or empty matrix if transformation
        ///  could not be estimated. The returned matrix has the following form:
        ///  \f[
        ///  \begin{bmatrix}
        ///  a_{11} & a_{12} & b_1\\
        ///  a_{21} & a_{22} & b_2\\
        ///  \end{bmatrix}
        ///  \f]
        /// </returns>
        /// <remarks>
        ///  The function estimates an optimal 2D affine transformation between two 2D point sets using the
        ///  selected robust algorithm.
        /// 
        ///  The computed transformation is then refined further (using only inliers) with the
        ///  Levenberg-Marquardt method to reduce the re-projection error even more.
        /// 
        ///  @note
        ///  The RANSAC method can handle practically any ratio of outliers but needs a threshold to
        ///  distinguish inliers from outliers. The method LMeDS does not need any threshold but it works
        ///  correctly only when there are more than 50% of inliers.
        /// 
        ///  @sa estimateAffinePartial2D, getAffineTransform
        /// </remarks>
        public static Mat estimateAffine2D(Mat from, Mat to, Mat inliers, int method, double ransacReprojThreshold)
        {
            from?.ThrowIfDisposed();
            to?.ThrowIfDisposed();
            inliers?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_estimateAffine2D_13(from._nativeObj, to._nativeObj, inliers._nativeObj, method, ransacReprojThreshold)));

        }

        /// <summary>
        ///  Computes an optimal affine transformation between two 2D point sets.
        /// </summary>
        /// <remarks>
        ///  It computes
        ///  \f[
        ///  \begin{bmatrix}
        ///  x\\
        ///  y\\
        ///  \end{bmatrix}
        ///  =
        ///  \begin{bmatrix}
        ///  a_{11} & a_{12}\\
        ///  a_{21} & a_{22}\\
        ///  \end{bmatrix}
        ///  \begin{bmatrix}
        ///  X\\
        ///  Y\\
        ///  \end{bmatrix}
        ///  +
        ///  \begin{bmatrix}
        ///  b_1\\
        ///  b_2\\
        ///  \end{bmatrix}
        ///  \f]
        /// </remarks>
        /// <param name="from">
        /// First input 2D point set containing \f$(X,Y)\f$.
        /// </param>
        /// <param name="to">
        /// Second input 2D point set containing \f$(x,y)\f$.
        /// </param>
        /// <param name="inliers">
        /// Output vector indicating which points are inliers (1-inlier, 0-outlier).
        /// </param>
        /// <param name="method">
        /// Robust method used to compute transformation. The following methods are possible:
        ///  -   @ref RANSAC - RANSAC-based robust method
        ///  -   @ref LMEDS - Least-Median robust method
        ///  RANSAC is the default method.
        /// </param>
        /// <param name="ransacReprojThreshold">
        /// Maximum reprojection error in the RANSAC algorithm to consider
        ///  a point as an inlier. Applies only to RANSAC.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of robust method iterations.
        /// </param>
        /// <param name="confidence">
        /// Confidence level, between 0 and 1, for the estimated transformation. Anything
        ///  between 0.95 and 0.99 is usually good enough. Values too close to 1 can slow down the estimation
        ///  significantly. Values lower than 0.8-0.9 can result in an incorrectly estimated transformation.
        /// </param>
        /// <param name="refineIters">
        /// Maximum number of iterations of refining algorithm (Levenberg-Marquardt).
        ///  Passing 0 will disable refining, so the output matrix will be output of robust method.
        /// </param>
        /// <returns>
        ///  Output 2D affine transformation matrix \f$2 \times 3\f$ or empty matrix if transformation
        ///  could not be estimated. The returned matrix has the following form:
        ///  \f[
        ///  \begin{bmatrix}
        ///  a_{11} & a_{12} & b_1\\
        ///  a_{21} & a_{22} & b_2\\
        ///  \end{bmatrix}
        ///  \f]
        /// </returns>
        /// <remarks>
        ///  The function estimates an optimal 2D affine transformation between two 2D point sets using the
        ///  selected robust algorithm.
        /// 
        ///  The computed transformation is then refined further (using only inliers) with the
        ///  Levenberg-Marquardt method to reduce the re-projection error even more.
        /// 
        ///  @note
        ///  The RANSAC method can handle practically any ratio of outliers but needs a threshold to
        ///  distinguish inliers from outliers. The method LMeDS does not need any threshold but it works
        ///  correctly only when there are more than 50% of inliers.
        /// 
        ///  @sa estimateAffinePartial2D, getAffineTransform
        /// </remarks>
        public static Mat estimateAffine2D(Mat from, Mat to, Mat inliers, int method)
        {
            from?.ThrowIfDisposed();
            to?.ThrowIfDisposed();
            inliers?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_estimateAffine2D_14(from._nativeObj, to._nativeObj, inliers._nativeObj, method)));

        }

        /// <summary>
        ///  Computes an optimal affine transformation between two 2D point sets.
        /// </summary>
        /// <remarks>
        ///  It computes
        ///  \f[
        ///  \begin{bmatrix}
        ///  x\\
        ///  y\\
        ///  \end{bmatrix}
        ///  =
        ///  \begin{bmatrix}
        ///  a_{11} & a_{12}\\
        ///  a_{21} & a_{22}\\
        ///  \end{bmatrix}
        ///  \begin{bmatrix}
        ///  X\\
        ///  Y\\
        ///  \end{bmatrix}
        ///  +
        ///  \begin{bmatrix}
        ///  b_1\\
        ///  b_2\\
        ///  \end{bmatrix}
        ///  \f]
        /// </remarks>
        /// <param name="from">
        /// First input 2D point set containing \f$(X,Y)\f$.
        /// </param>
        /// <param name="to">
        /// Second input 2D point set containing \f$(x,y)\f$.
        /// </param>
        /// <param name="inliers">
        /// Output vector indicating which points are inliers (1-inlier, 0-outlier).
        /// </param>
        /// <param name="method">
        /// Robust method used to compute transformation. The following methods are possible:
        ///  -   @ref RANSAC - RANSAC-based robust method
        ///  -   @ref LMEDS - Least-Median robust method
        ///  RANSAC is the default method.
        /// </param>
        /// <param name="ransacReprojThreshold">
        /// Maximum reprojection error in the RANSAC algorithm to consider
        ///  a point as an inlier. Applies only to RANSAC.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of robust method iterations.
        /// </param>
        /// <param name="confidence">
        /// Confidence level, between 0 and 1, for the estimated transformation. Anything
        ///  between 0.95 and 0.99 is usually good enough. Values too close to 1 can slow down the estimation
        ///  significantly. Values lower than 0.8-0.9 can result in an incorrectly estimated transformation.
        /// </param>
        /// <param name="refineIters">
        /// Maximum number of iterations of refining algorithm (Levenberg-Marquardt).
        ///  Passing 0 will disable refining, so the output matrix will be output of robust method.
        /// </param>
        /// <returns>
        ///  Output 2D affine transformation matrix \f$2 \times 3\f$ or empty matrix if transformation
        ///  could not be estimated. The returned matrix has the following form:
        ///  \f[
        ///  \begin{bmatrix}
        ///  a_{11} & a_{12} & b_1\\
        ///  a_{21} & a_{22} & b_2\\
        ///  \end{bmatrix}
        ///  \f]
        /// </returns>
        /// <remarks>
        ///  The function estimates an optimal 2D affine transformation between two 2D point sets using the
        ///  selected robust algorithm.
        /// 
        ///  The computed transformation is then refined further (using only inliers) with the
        ///  Levenberg-Marquardt method to reduce the re-projection error even more.
        /// 
        ///  @note
        ///  The RANSAC method can handle practically any ratio of outliers but needs a threshold to
        ///  distinguish inliers from outliers. The method LMeDS does not need any threshold but it works
        ///  correctly only when there are more than 50% of inliers.
        /// 
        ///  @sa estimateAffinePartial2D, getAffineTransform
        /// </remarks>
        public static Mat estimateAffine2D(Mat from, Mat to, Mat inliers)
        {
            from?.ThrowIfDisposed();
            to?.ThrowIfDisposed();
            inliers?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_estimateAffine2D_15(from._nativeObj, to._nativeObj, inliers._nativeObj)));

        }

        /// <summary>
        ///  Computes an optimal affine transformation between two 2D point sets.
        /// </summary>
        /// <remarks>
        ///  It computes
        ///  \f[
        ///  \begin{bmatrix}
        ///  x\\
        ///  y\\
        ///  \end{bmatrix}
        ///  =
        ///  \begin{bmatrix}
        ///  a_{11} & a_{12}\\
        ///  a_{21} & a_{22}\\
        ///  \end{bmatrix}
        ///  \begin{bmatrix}
        ///  X\\
        ///  Y\\
        ///  \end{bmatrix}
        ///  +
        ///  \begin{bmatrix}
        ///  b_1\\
        ///  b_2\\
        ///  \end{bmatrix}
        ///  \f]
        /// </remarks>
        /// <param name="from">
        /// First input 2D point set containing \f$(X,Y)\f$.
        /// </param>
        /// <param name="to">
        /// Second input 2D point set containing \f$(x,y)\f$.
        /// </param>
        /// <param name="inliers">
        /// Output vector indicating which points are inliers (1-inlier, 0-outlier).
        /// </param>
        /// <param name="method">
        /// Robust method used to compute transformation. The following methods are possible:
        ///  -   @ref RANSAC - RANSAC-based robust method
        ///  -   @ref LMEDS - Least-Median robust method
        ///  RANSAC is the default method.
        /// </param>
        /// <param name="ransacReprojThreshold">
        /// Maximum reprojection error in the RANSAC algorithm to consider
        ///  a point as an inlier. Applies only to RANSAC.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of robust method iterations.
        /// </param>
        /// <param name="confidence">
        /// Confidence level, between 0 and 1, for the estimated transformation. Anything
        ///  between 0.95 and 0.99 is usually good enough. Values too close to 1 can slow down the estimation
        ///  significantly. Values lower than 0.8-0.9 can result in an incorrectly estimated transformation.
        /// </param>
        /// <param name="refineIters">
        /// Maximum number of iterations of refining algorithm (Levenberg-Marquardt).
        ///  Passing 0 will disable refining, so the output matrix will be output of robust method.
        /// </param>
        /// <returns>
        ///  Output 2D affine transformation matrix \f$2 \times 3\f$ or empty matrix if transformation
        ///  could not be estimated. The returned matrix has the following form:
        ///  \f[
        ///  \begin{bmatrix}
        ///  a_{11} & a_{12} & b_1\\
        ///  a_{21} & a_{22} & b_2\\
        ///  \end{bmatrix}
        ///  \f]
        /// </returns>
        /// <remarks>
        ///  The function estimates an optimal 2D affine transformation between two 2D point sets using the
        ///  selected robust algorithm.
        /// 
        ///  The computed transformation is then refined further (using only inliers) with the
        ///  Levenberg-Marquardt method to reduce the re-projection error even more.
        /// 
        ///  @note
        ///  The RANSAC method can handle practically any ratio of outliers but needs a threshold to
        ///  distinguish inliers from outliers. The method LMeDS does not need any threshold but it works
        ///  correctly only when there are more than 50% of inliers.
        /// 
        ///  @sa estimateAffinePartial2D, getAffineTransform
        /// </remarks>
        public static Mat estimateAffine2D(Mat from, Mat to)
        {
            from?.ThrowIfDisposed();
            to?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_estimateAffine2D_16(from._nativeObj, to._nativeObj)));

        }

        //
        // C++:  Mat cv::estimateAffine2D(Mat pts1, Mat pts2, Mat& inliers, UsacParams _params)
        //

        public static Mat estimateAffine2D(Mat pts1, Mat pts2, Mat inliers, UsacParams _params)
        {
            pts1?.ThrowIfDisposed();
            pts2?.ThrowIfDisposed();
            inliers?.ThrowIfDisposed();
            _params?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_estimateAffine2D_17(pts1._nativeObj, pts2._nativeObj, inliers._nativeObj, _params.getNativeObjAddr())));

        }

        //
        // C++:  Mat cv::estimateAffinePartial2D(Mat from, Mat to, Mat& inliers = Mat(), int method = RANSAC, double ransacReprojThreshold = 3, size_t maxIters = 2000, double confidence = 0.99, size_t refineIters = 10)
        //

        /// <summary>
        ///  Computes an optimal limited affine transformation with 4 degrees of freedom between
        ///  two 2D point sets.
        /// </summary>
        /// <param name="from">
        /// First input 2D point set.
        /// </param>
        /// <param name="to">
        /// Second input 2D point set.
        /// </param>
        /// <param name="inliers">
        /// Output vector indicating which points are inliers.
        /// </param>
        /// <param name="method">
        /// Robust method used to compute transformation. The following methods are possible:
        ///  -   @ref RANSAC - RANSAC-based robust method
        ///  -   @ref LMEDS - Least-Median robust method
        ///  RANSAC is the default method.
        /// </param>
        /// <param name="ransacReprojThreshold">
        /// Maximum reprojection error in the RANSAC algorithm to consider
        ///  a point as an inlier. Applies only to RANSAC.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of robust method iterations.
        /// </param>
        /// <param name="confidence">
        /// Confidence level, between 0 and 1, for the estimated transformation. Anything
        ///  between 0.95 and 0.99 is usually good enough. Values too close to 1 can slow down the estimation
        ///  significantly. Values lower than 0.8-0.9 can result in an incorrectly estimated transformation.
        /// </param>
        /// <param name="refineIters">
        /// Maximum number of iterations of refining algorithm (Levenberg-Marquardt).
        ///  Passing 0 will disable refining, so the output matrix will be output of robust method.
        /// </param>
        /// <returns>
        ///  Output 2D affine transformation (4 degrees of freedom) matrix \f$2 \times 3\f$ or
        ///  empty matrix if transformation could not be estimated.
        /// </returns>
        /// <remarks>
        ///  The function estimates an optimal 2D affine transformation with 4 degrees of freedom limited to
        ///  combinations of translation, rotation, and uniform scaling. Uses the selected algorithm for robust
        ///  estimation.
        /// 
        ///  The computed transformation is then refined further (using only inliers) with the
        ///  Levenberg-Marquardt method to reduce the re-projection error even more.
        /// 
        ///  Estimated transformation matrix is:
        ///  \f[ \begin{bmatrix} \cos(\theta) \cdot s & -\sin(\theta) \cdot s & t_x \\
        ///                  \sin(\theta) \cdot s & \cos(\theta) \cdot s & t_y
        ///  \end{bmatrix} \f]
        ///  Where \f$ \theta \f$ is the rotation angle, \f$ s \f$ the scaling factor and \f$ t_x, t_y \f$ are
        ///  translations in \f$ x, y \f$ axes respectively.
        /// 
        ///  @note
        ///  The RANSAC method can handle practically any ratio of outliers but need a threshold to
        ///  distinguish inliers from outliers. The method LMeDS does not need any threshold but it works
        ///  correctly only when there are more than 50% of inliers.
        /// 
        ///  @sa estimateAffine2D, getAffineTransform
        /// </remarks>
        public static Mat estimateAffinePartial2D(Mat from, Mat to, Mat inliers, int method, double ransacReprojThreshold, long maxIters, double confidence, long refineIters)
        {
            from?.ThrowIfDisposed();
            to?.ThrowIfDisposed();
            inliers?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_estimateAffinePartial2D_10(from._nativeObj, to._nativeObj, inliers._nativeObj, method, ransacReprojThreshold, maxIters, confidence, refineIters)));

        }

        /// <summary>
        ///  Computes an optimal limited affine transformation with 4 degrees of freedom between
        ///  two 2D point sets.
        /// </summary>
        /// <param name="from">
        /// First input 2D point set.
        /// </param>
        /// <param name="to">
        /// Second input 2D point set.
        /// </param>
        /// <param name="inliers">
        /// Output vector indicating which points are inliers.
        /// </param>
        /// <param name="method">
        /// Robust method used to compute transformation. The following methods are possible:
        ///  -   @ref RANSAC - RANSAC-based robust method
        ///  -   @ref LMEDS - Least-Median robust method
        ///  RANSAC is the default method.
        /// </param>
        /// <param name="ransacReprojThreshold">
        /// Maximum reprojection error in the RANSAC algorithm to consider
        ///  a point as an inlier. Applies only to RANSAC.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of robust method iterations.
        /// </param>
        /// <param name="confidence">
        /// Confidence level, between 0 and 1, for the estimated transformation. Anything
        ///  between 0.95 and 0.99 is usually good enough. Values too close to 1 can slow down the estimation
        ///  significantly. Values lower than 0.8-0.9 can result in an incorrectly estimated transformation.
        /// </param>
        /// <param name="refineIters">
        /// Maximum number of iterations of refining algorithm (Levenberg-Marquardt).
        ///  Passing 0 will disable refining, so the output matrix will be output of robust method.
        /// </param>
        /// <returns>
        ///  Output 2D affine transformation (4 degrees of freedom) matrix \f$2 \times 3\f$ or
        ///  empty matrix if transformation could not be estimated.
        /// </returns>
        /// <remarks>
        ///  The function estimates an optimal 2D affine transformation with 4 degrees of freedom limited to
        ///  combinations of translation, rotation, and uniform scaling. Uses the selected algorithm for robust
        ///  estimation.
        /// 
        ///  The computed transformation is then refined further (using only inliers) with the
        ///  Levenberg-Marquardt method to reduce the re-projection error even more.
        /// 
        ///  Estimated transformation matrix is:
        ///  \f[ \begin{bmatrix} \cos(\theta) \cdot s & -\sin(\theta) \cdot s & t_x \\
        ///                  \sin(\theta) \cdot s & \cos(\theta) \cdot s & t_y
        ///  \end{bmatrix} \f]
        ///  Where \f$ \theta \f$ is the rotation angle, \f$ s \f$ the scaling factor and \f$ t_x, t_y \f$ are
        ///  translations in \f$ x, y \f$ axes respectively.
        /// 
        ///  @note
        ///  The RANSAC method can handle practically any ratio of outliers but need a threshold to
        ///  distinguish inliers from outliers. The method LMeDS does not need any threshold but it works
        ///  correctly only when there are more than 50% of inliers.
        /// 
        ///  @sa estimateAffine2D, getAffineTransform
        /// </remarks>
        public static Mat estimateAffinePartial2D(Mat from, Mat to, Mat inliers, int method, double ransacReprojThreshold, long maxIters, double confidence)
        {
            from?.ThrowIfDisposed();
            to?.ThrowIfDisposed();
            inliers?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_estimateAffinePartial2D_11(from._nativeObj, to._nativeObj, inliers._nativeObj, method, ransacReprojThreshold, maxIters, confidence)));

        }

        /// <summary>
        ///  Computes an optimal limited affine transformation with 4 degrees of freedom between
        ///  two 2D point sets.
        /// </summary>
        /// <param name="from">
        /// First input 2D point set.
        /// </param>
        /// <param name="to">
        /// Second input 2D point set.
        /// </param>
        /// <param name="inliers">
        /// Output vector indicating which points are inliers.
        /// </param>
        /// <param name="method">
        /// Robust method used to compute transformation. The following methods are possible:
        ///  -   @ref RANSAC - RANSAC-based robust method
        ///  -   @ref LMEDS - Least-Median robust method
        ///  RANSAC is the default method.
        /// </param>
        /// <param name="ransacReprojThreshold">
        /// Maximum reprojection error in the RANSAC algorithm to consider
        ///  a point as an inlier. Applies only to RANSAC.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of robust method iterations.
        /// </param>
        /// <param name="confidence">
        /// Confidence level, between 0 and 1, for the estimated transformation. Anything
        ///  between 0.95 and 0.99 is usually good enough. Values too close to 1 can slow down the estimation
        ///  significantly. Values lower than 0.8-0.9 can result in an incorrectly estimated transformation.
        /// </param>
        /// <param name="refineIters">
        /// Maximum number of iterations of refining algorithm (Levenberg-Marquardt).
        ///  Passing 0 will disable refining, so the output matrix will be output of robust method.
        /// </param>
        /// <returns>
        ///  Output 2D affine transformation (4 degrees of freedom) matrix \f$2 \times 3\f$ or
        ///  empty matrix if transformation could not be estimated.
        /// </returns>
        /// <remarks>
        ///  The function estimates an optimal 2D affine transformation with 4 degrees of freedom limited to
        ///  combinations of translation, rotation, and uniform scaling. Uses the selected algorithm for robust
        ///  estimation.
        /// 
        ///  The computed transformation is then refined further (using only inliers) with the
        ///  Levenberg-Marquardt method to reduce the re-projection error even more.
        /// 
        ///  Estimated transformation matrix is:
        ///  \f[ \begin{bmatrix} \cos(\theta) \cdot s & -\sin(\theta) \cdot s & t_x \\
        ///                  \sin(\theta) \cdot s & \cos(\theta) \cdot s & t_y
        ///  \end{bmatrix} \f]
        ///  Where \f$ \theta \f$ is the rotation angle, \f$ s \f$ the scaling factor and \f$ t_x, t_y \f$ are
        ///  translations in \f$ x, y \f$ axes respectively.
        /// 
        ///  @note
        ///  The RANSAC method can handle practically any ratio of outliers but need a threshold to
        ///  distinguish inliers from outliers. The method LMeDS does not need any threshold but it works
        ///  correctly only when there are more than 50% of inliers.
        /// 
        ///  @sa estimateAffine2D, getAffineTransform
        /// </remarks>
        public static Mat estimateAffinePartial2D(Mat from, Mat to, Mat inliers, int method, double ransacReprojThreshold, long maxIters)
        {
            from?.ThrowIfDisposed();
            to?.ThrowIfDisposed();
            inliers?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_estimateAffinePartial2D_12(from._nativeObj, to._nativeObj, inliers._nativeObj, method, ransacReprojThreshold, maxIters)));

        }

        /// <summary>
        ///  Computes an optimal limited affine transformation with 4 degrees of freedom between
        ///  two 2D point sets.
        /// </summary>
        /// <param name="from">
        /// First input 2D point set.
        /// </param>
        /// <param name="to">
        /// Second input 2D point set.
        /// </param>
        /// <param name="inliers">
        /// Output vector indicating which points are inliers.
        /// </param>
        /// <param name="method">
        /// Robust method used to compute transformation. The following methods are possible:
        ///  -   @ref RANSAC - RANSAC-based robust method
        ///  -   @ref LMEDS - Least-Median robust method
        ///  RANSAC is the default method.
        /// </param>
        /// <param name="ransacReprojThreshold">
        /// Maximum reprojection error in the RANSAC algorithm to consider
        ///  a point as an inlier. Applies only to RANSAC.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of robust method iterations.
        /// </param>
        /// <param name="confidence">
        /// Confidence level, between 0 and 1, for the estimated transformation. Anything
        ///  between 0.95 and 0.99 is usually good enough. Values too close to 1 can slow down the estimation
        ///  significantly. Values lower than 0.8-0.9 can result in an incorrectly estimated transformation.
        /// </param>
        /// <param name="refineIters">
        /// Maximum number of iterations of refining algorithm (Levenberg-Marquardt).
        ///  Passing 0 will disable refining, so the output matrix will be output of robust method.
        /// </param>
        /// <returns>
        ///  Output 2D affine transformation (4 degrees of freedom) matrix \f$2 \times 3\f$ or
        ///  empty matrix if transformation could not be estimated.
        /// </returns>
        /// <remarks>
        ///  The function estimates an optimal 2D affine transformation with 4 degrees of freedom limited to
        ///  combinations of translation, rotation, and uniform scaling. Uses the selected algorithm for robust
        ///  estimation.
        /// 
        ///  The computed transformation is then refined further (using only inliers) with the
        ///  Levenberg-Marquardt method to reduce the re-projection error even more.
        /// 
        ///  Estimated transformation matrix is:
        ///  \f[ \begin{bmatrix} \cos(\theta) \cdot s & -\sin(\theta) \cdot s & t_x \\
        ///                  \sin(\theta) \cdot s & \cos(\theta) \cdot s & t_y
        ///  \end{bmatrix} \f]
        ///  Where \f$ \theta \f$ is the rotation angle, \f$ s \f$ the scaling factor and \f$ t_x, t_y \f$ are
        ///  translations in \f$ x, y \f$ axes respectively.
        /// 
        ///  @note
        ///  The RANSAC method can handle practically any ratio of outliers but need a threshold to
        ///  distinguish inliers from outliers. The method LMeDS does not need any threshold but it works
        ///  correctly only when there are more than 50% of inliers.
        /// 
        ///  @sa estimateAffine2D, getAffineTransform
        /// </remarks>
        public static Mat estimateAffinePartial2D(Mat from, Mat to, Mat inliers, int method, double ransacReprojThreshold)
        {
            from?.ThrowIfDisposed();
            to?.ThrowIfDisposed();
            inliers?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_estimateAffinePartial2D_13(from._nativeObj, to._nativeObj, inliers._nativeObj, method, ransacReprojThreshold)));

        }

        /// <summary>
        ///  Computes an optimal limited affine transformation with 4 degrees of freedom between
        ///  two 2D point sets.
        /// </summary>
        /// <param name="from">
        /// First input 2D point set.
        /// </param>
        /// <param name="to">
        /// Second input 2D point set.
        /// </param>
        /// <param name="inliers">
        /// Output vector indicating which points are inliers.
        /// </param>
        /// <param name="method">
        /// Robust method used to compute transformation. The following methods are possible:
        ///  -   @ref RANSAC - RANSAC-based robust method
        ///  -   @ref LMEDS - Least-Median robust method
        ///  RANSAC is the default method.
        /// </param>
        /// <param name="ransacReprojThreshold">
        /// Maximum reprojection error in the RANSAC algorithm to consider
        ///  a point as an inlier. Applies only to RANSAC.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of robust method iterations.
        /// </param>
        /// <param name="confidence">
        /// Confidence level, between 0 and 1, for the estimated transformation. Anything
        ///  between 0.95 and 0.99 is usually good enough. Values too close to 1 can slow down the estimation
        ///  significantly. Values lower than 0.8-0.9 can result in an incorrectly estimated transformation.
        /// </param>
        /// <param name="refineIters">
        /// Maximum number of iterations of refining algorithm (Levenberg-Marquardt).
        ///  Passing 0 will disable refining, so the output matrix will be output of robust method.
        /// </param>
        /// <returns>
        ///  Output 2D affine transformation (4 degrees of freedom) matrix \f$2 \times 3\f$ or
        ///  empty matrix if transformation could not be estimated.
        /// </returns>
        /// <remarks>
        ///  The function estimates an optimal 2D affine transformation with 4 degrees of freedom limited to
        ///  combinations of translation, rotation, and uniform scaling. Uses the selected algorithm for robust
        ///  estimation.
        /// 
        ///  The computed transformation is then refined further (using only inliers) with the
        ///  Levenberg-Marquardt method to reduce the re-projection error even more.
        /// 
        ///  Estimated transformation matrix is:
        ///  \f[ \begin{bmatrix} \cos(\theta) \cdot s & -\sin(\theta) \cdot s & t_x \\
        ///                  \sin(\theta) \cdot s & \cos(\theta) \cdot s & t_y
        ///  \end{bmatrix} \f]
        ///  Where \f$ \theta \f$ is the rotation angle, \f$ s \f$ the scaling factor and \f$ t_x, t_y \f$ are
        ///  translations in \f$ x, y \f$ axes respectively.
        /// 
        ///  @note
        ///  The RANSAC method can handle practically any ratio of outliers but need a threshold to
        ///  distinguish inliers from outliers. The method LMeDS does not need any threshold but it works
        ///  correctly only when there are more than 50% of inliers.
        /// 
        ///  @sa estimateAffine2D, getAffineTransform
        /// </remarks>
        public static Mat estimateAffinePartial2D(Mat from, Mat to, Mat inliers, int method)
        {
            from?.ThrowIfDisposed();
            to?.ThrowIfDisposed();
            inliers?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_estimateAffinePartial2D_14(from._nativeObj, to._nativeObj, inliers._nativeObj, method)));

        }

        /// <summary>
        ///  Computes an optimal limited affine transformation with 4 degrees of freedom between
        ///  two 2D point sets.
        /// </summary>
        /// <param name="from">
        /// First input 2D point set.
        /// </param>
        /// <param name="to">
        /// Second input 2D point set.
        /// </param>
        /// <param name="inliers">
        /// Output vector indicating which points are inliers.
        /// </param>
        /// <param name="method">
        /// Robust method used to compute transformation. The following methods are possible:
        ///  -   @ref RANSAC - RANSAC-based robust method
        ///  -   @ref LMEDS - Least-Median robust method
        ///  RANSAC is the default method.
        /// </param>
        /// <param name="ransacReprojThreshold">
        /// Maximum reprojection error in the RANSAC algorithm to consider
        ///  a point as an inlier. Applies only to RANSAC.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of robust method iterations.
        /// </param>
        /// <param name="confidence">
        /// Confidence level, between 0 and 1, for the estimated transformation. Anything
        ///  between 0.95 and 0.99 is usually good enough. Values too close to 1 can slow down the estimation
        ///  significantly. Values lower than 0.8-0.9 can result in an incorrectly estimated transformation.
        /// </param>
        /// <param name="refineIters">
        /// Maximum number of iterations of refining algorithm (Levenberg-Marquardt).
        ///  Passing 0 will disable refining, so the output matrix will be output of robust method.
        /// </param>
        /// <returns>
        ///  Output 2D affine transformation (4 degrees of freedom) matrix \f$2 \times 3\f$ or
        ///  empty matrix if transformation could not be estimated.
        /// </returns>
        /// <remarks>
        ///  The function estimates an optimal 2D affine transformation with 4 degrees of freedom limited to
        ///  combinations of translation, rotation, and uniform scaling. Uses the selected algorithm for robust
        ///  estimation.
        /// 
        ///  The computed transformation is then refined further (using only inliers) with the
        ///  Levenberg-Marquardt method to reduce the re-projection error even more.
        /// 
        ///  Estimated transformation matrix is:
        ///  \f[ \begin{bmatrix} \cos(\theta) \cdot s & -\sin(\theta) \cdot s & t_x \\
        ///                  \sin(\theta) \cdot s & \cos(\theta) \cdot s & t_y
        ///  \end{bmatrix} \f]
        ///  Where \f$ \theta \f$ is the rotation angle, \f$ s \f$ the scaling factor and \f$ t_x, t_y \f$ are
        ///  translations in \f$ x, y \f$ axes respectively.
        /// 
        ///  @note
        ///  The RANSAC method can handle practically any ratio of outliers but need a threshold to
        ///  distinguish inliers from outliers. The method LMeDS does not need any threshold but it works
        ///  correctly only when there are more than 50% of inliers.
        /// 
        ///  @sa estimateAffine2D, getAffineTransform
        /// </remarks>
        public static Mat estimateAffinePartial2D(Mat from, Mat to, Mat inliers)
        {
            from?.ThrowIfDisposed();
            to?.ThrowIfDisposed();
            inliers?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_estimateAffinePartial2D_15(from._nativeObj, to._nativeObj, inliers._nativeObj)));

        }

        /// <summary>
        ///  Computes an optimal limited affine transformation with 4 degrees of freedom between
        ///  two 2D point sets.
        /// </summary>
        /// <param name="from">
        /// First input 2D point set.
        /// </param>
        /// <param name="to">
        /// Second input 2D point set.
        /// </param>
        /// <param name="inliers">
        /// Output vector indicating which points are inliers.
        /// </param>
        /// <param name="method">
        /// Robust method used to compute transformation. The following methods are possible:
        ///  -   @ref RANSAC - RANSAC-based robust method
        ///  -   @ref LMEDS - Least-Median robust method
        ///  RANSAC is the default method.
        /// </param>
        /// <param name="ransacReprojThreshold">
        /// Maximum reprojection error in the RANSAC algorithm to consider
        ///  a point as an inlier. Applies only to RANSAC.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of robust method iterations.
        /// </param>
        /// <param name="confidence">
        /// Confidence level, between 0 and 1, for the estimated transformation. Anything
        ///  between 0.95 and 0.99 is usually good enough. Values too close to 1 can slow down the estimation
        ///  significantly. Values lower than 0.8-0.9 can result in an incorrectly estimated transformation.
        /// </param>
        /// <param name="refineIters">
        /// Maximum number of iterations of refining algorithm (Levenberg-Marquardt).
        ///  Passing 0 will disable refining, so the output matrix will be output of robust method.
        /// </param>
        /// <returns>
        ///  Output 2D affine transformation (4 degrees of freedom) matrix \f$2 \times 3\f$ or
        ///  empty matrix if transformation could not be estimated.
        /// </returns>
        /// <remarks>
        ///  The function estimates an optimal 2D affine transformation with 4 degrees of freedom limited to
        ///  combinations of translation, rotation, and uniform scaling. Uses the selected algorithm for robust
        ///  estimation.
        /// 
        ///  The computed transformation is then refined further (using only inliers) with the
        ///  Levenberg-Marquardt method to reduce the re-projection error even more.
        /// 
        ///  Estimated transformation matrix is:
        ///  \f[ \begin{bmatrix} \cos(\theta) \cdot s & -\sin(\theta) \cdot s & t_x \\
        ///                  \sin(\theta) \cdot s & \cos(\theta) \cdot s & t_y
        ///  \end{bmatrix} \f]
        ///  Where \f$ \theta \f$ is the rotation angle, \f$ s \f$ the scaling factor and \f$ t_x, t_y \f$ are
        ///  translations in \f$ x, y \f$ axes respectively.
        /// 
        ///  @note
        ///  The RANSAC method can handle practically any ratio of outliers but need a threshold to
        ///  distinguish inliers from outliers. The method LMeDS does not need any threshold but it works
        ///  correctly only when there are more than 50% of inliers.
        /// 
        ///  @sa estimateAffine2D, getAffineTransform
        /// </remarks>
        public static Mat estimateAffinePartial2D(Mat from, Mat to)
        {
            from?.ThrowIfDisposed();
            to?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_estimateAffinePartial2D_16(from._nativeObj, to._nativeObj)));

        }

        //
        // C++:  Vec2d cv::estimateTranslation2D(Mat from, Mat to, Mat& inliers = Mat(), int method = RANSAC, double ransacReprojThreshold = 3, size_t maxIters = 2000, double confidence = 0.99, size_t refineIters = 0)
        //

        /// <summary>
        ///  Computes a pure 2D translation between two 2D point sets.
        /// </summary>
        /// <remarks>
        ///  It computes
        ///  \f[
        ///  \begin{bmatrix}
        ///  x\\
        ///  y
        ///  \end{bmatrix}
        ///  =
        ///  \begin{bmatrix}
        ///  1 & 0\\
        ///  0 & 1
        ///  \end{bmatrix}
        ///  \begin{bmatrix}
        ///  X\\
        ///  Y
        ///  \end{bmatrix}
        ///  +
        ///  \begin{bmatrix}
        ///  t_x\\
        ///  t_y
        ///  \end{bmatrix}.
        ///  \f]
        /// </remarks>
        /// <param name="from">
        /// First input 2D point set containing \f$(X,Y)\f$.
        /// </param>
        /// <param name="to">
        /// Second input 2D point set containing \f$(x,y)\f$.
        /// </param>
        /// <param name="inliers">
        /// Output vector indicating which points are inliers (1-inlier, 0-outlier).
        /// </param>
        /// <param name="method">
        /// Robust method used to compute the transformation. The following methods are possible:
        ///  -   @ref RANSAC - RANSAC-based robust method
        ///  -   @ref LMEDS - Least-Median robust method
        ///  RANSAC is the default method.
        /// </param>
        /// <param name="ransacReprojThreshold">
        /// Maximum reprojection error in the RANSAC algorithm to consider
        ///  a point as an inlier. Applies only to RANSAC.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of robust method iterations.
        /// </param>
        /// <param name="confidence">
        /// Confidence level, between 0 and 1, for the estimated transformation. Anything
        ///  between 0.95 and 0.99 is usually good enough. Values too close to 1 can slow down the estimation
        ///  significantly. Values lower than 0.8–0.9 can result in an incorrectly estimated transformation.
        /// </param>
        /// <param name="refineIters">
        /// Maximum number of iterations of the refining algorithm. For pure translation
        ///  the least-squares solution on inliers is closed-form, so passing 0 is recommended (no additional refine).
        /// </param>
        /// <returns>
        ///  A 2D translation vector \f$[t_x, t_y]^T\f$ as `cv::Vec2d`. If the translation could not be
        ///  estimated, both components are set to NaN and, if @p inliers is provided, the mask is filled with zeros.
        /// </returns>
        /// <remarks>
        ///  \par Converting to a 2x3 transformation matrix:
        ///  \f[
        ///  \begin{bmatrix}
        ///  1 & 0 & t_x\\
        ///  0 & 1 & t_y
        ///  \end{bmatrix}
        ///  \f]
        /// </remarks>
        /// <code language="c++">
        ///  cv::Vec2d t = cv::estimateTranslation2D(from, to, inliers);
        ///  cv::Mat T = cv::Mat_<double>({2,3}, {1,0,t[0], 0,1,t[1]});
        /// </code>
        /// <remarks>
        ///  The function estimates a pure 2D translation between two 2D point sets using the selected robust
        ///  algorithm. Inliers are determined by the reprojection error threshold.
        /// 
        ///  @note
        ///  The RANSAC method can handle practically any ratio of outliers but needs a threshold to
        ///  distinguish inliers from outliers. The method LMeDS does not need any threshold but works
        ///  correctly only when there are more than 50% inliers.
        /// 
        ///  @sa estimateAffine2D, estimateAffinePartial2D, getAffineTransform
        /// </remarks>
        public static double[] estimateTranslation2D(Mat from, Mat to, Mat inliers, int method, double ransacReprojThreshold, long maxIters, double confidence, long refineIters)
        {
            from?.ThrowIfDisposed();
            to?.ThrowIfDisposed();
            inliers?.ThrowIfDisposed();

            double[] retVal = new double[2];
            geometry_Geometry_estimateTranslation2D_10(from._nativeObj, to._nativeObj, inliers._nativeObj, method, ransacReprojThreshold, maxIters, confidence, refineIters, retVal);

            return retVal;
        }

        /// <summary>
        ///  Computes a pure 2D translation between two 2D point sets.
        /// </summary>
        /// <remarks>
        ///  It computes
        ///  \f[
        ///  \begin{bmatrix}
        ///  x\\
        ///  y
        ///  \end{bmatrix}
        ///  =
        ///  \begin{bmatrix}
        ///  1 & 0\\
        ///  0 & 1
        ///  \end{bmatrix}
        ///  \begin{bmatrix}
        ///  X\\
        ///  Y
        ///  \end{bmatrix}
        ///  +
        ///  \begin{bmatrix}
        ///  t_x\\
        ///  t_y
        ///  \end{bmatrix}.
        ///  \f]
        /// </remarks>
        /// <param name="from">
        /// First input 2D point set containing \f$(X,Y)\f$.
        /// </param>
        /// <param name="to">
        /// Second input 2D point set containing \f$(x,y)\f$.
        /// </param>
        /// <param name="inliers">
        /// Output vector indicating which points are inliers (1-inlier, 0-outlier).
        /// </param>
        /// <param name="method">
        /// Robust method used to compute the transformation. The following methods are possible:
        ///  -   @ref RANSAC - RANSAC-based robust method
        ///  -   @ref LMEDS - Least-Median robust method
        ///  RANSAC is the default method.
        /// </param>
        /// <param name="ransacReprojThreshold">
        /// Maximum reprojection error in the RANSAC algorithm to consider
        ///  a point as an inlier. Applies only to RANSAC.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of robust method iterations.
        /// </param>
        /// <param name="confidence">
        /// Confidence level, between 0 and 1, for the estimated transformation. Anything
        ///  between 0.95 and 0.99 is usually good enough. Values too close to 1 can slow down the estimation
        ///  significantly. Values lower than 0.8–0.9 can result in an incorrectly estimated transformation.
        /// </param>
        /// <param name="refineIters">
        /// Maximum number of iterations of the refining algorithm. For pure translation
        ///  the least-squares solution on inliers is closed-form, so passing 0 is recommended (no additional refine).
        /// </param>
        /// <returns>
        ///  A 2D translation vector \f$[t_x, t_y]^T\f$ as `cv::Vec2d`. If the translation could not be
        ///  estimated, both components are set to NaN and, if @p inliers is provided, the mask is filled with zeros.
        /// </returns>
        /// <remarks>
        ///  \par Converting to a 2x3 transformation matrix:
        ///  \f[
        ///  \begin{bmatrix}
        ///  1 & 0 & t_x\\
        ///  0 & 1 & t_y
        ///  \end{bmatrix}
        ///  \f]
        /// </remarks>
        /// <code language="c++">
        ///  cv::Vec2d t = cv::estimateTranslation2D(from, to, inliers);
        ///  cv::Mat T = cv::Mat_<double>({2,3}, {1,0,t[0], 0,1,t[1]});
        /// </code>
        /// <remarks>
        ///  The function estimates a pure 2D translation between two 2D point sets using the selected robust
        ///  algorithm. Inliers are determined by the reprojection error threshold.
        /// 
        ///  @note
        ///  The RANSAC method can handle practically any ratio of outliers but needs a threshold to
        ///  distinguish inliers from outliers. The method LMeDS does not need any threshold but works
        ///  correctly only when there are more than 50% inliers.
        /// 
        ///  @sa estimateAffine2D, estimateAffinePartial2D, getAffineTransform
        /// </remarks>
        public static double[] estimateTranslation2D(Mat from, Mat to, Mat inliers, int method, double ransacReprojThreshold, long maxIters, double confidence)
        {
            from?.ThrowIfDisposed();
            to?.ThrowIfDisposed();
            inliers?.ThrowIfDisposed();

            double[] retVal = new double[2];
            geometry_Geometry_estimateTranslation2D_11(from._nativeObj, to._nativeObj, inliers._nativeObj, method, ransacReprojThreshold, maxIters, confidence, retVal);

            return retVal;
        }

        /// <summary>
        ///  Computes a pure 2D translation between two 2D point sets.
        /// </summary>
        /// <remarks>
        ///  It computes
        ///  \f[
        ///  \begin{bmatrix}
        ///  x\\
        ///  y
        ///  \end{bmatrix}
        ///  =
        ///  \begin{bmatrix}
        ///  1 & 0\\
        ///  0 & 1
        ///  \end{bmatrix}
        ///  \begin{bmatrix}
        ///  X\\
        ///  Y
        ///  \end{bmatrix}
        ///  +
        ///  \begin{bmatrix}
        ///  t_x\\
        ///  t_y
        ///  \end{bmatrix}.
        ///  \f]
        /// </remarks>
        /// <param name="from">
        /// First input 2D point set containing \f$(X,Y)\f$.
        /// </param>
        /// <param name="to">
        /// Second input 2D point set containing \f$(x,y)\f$.
        /// </param>
        /// <param name="inliers">
        /// Output vector indicating which points are inliers (1-inlier, 0-outlier).
        /// </param>
        /// <param name="method">
        /// Robust method used to compute the transformation. The following methods are possible:
        ///  -   @ref RANSAC - RANSAC-based robust method
        ///  -   @ref LMEDS - Least-Median robust method
        ///  RANSAC is the default method.
        /// </param>
        /// <param name="ransacReprojThreshold">
        /// Maximum reprojection error in the RANSAC algorithm to consider
        ///  a point as an inlier. Applies only to RANSAC.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of robust method iterations.
        /// </param>
        /// <param name="confidence">
        /// Confidence level, between 0 and 1, for the estimated transformation. Anything
        ///  between 0.95 and 0.99 is usually good enough. Values too close to 1 can slow down the estimation
        ///  significantly. Values lower than 0.8–0.9 can result in an incorrectly estimated transformation.
        /// </param>
        /// <param name="refineIters">
        /// Maximum number of iterations of the refining algorithm. For pure translation
        ///  the least-squares solution on inliers is closed-form, so passing 0 is recommended (no additional refine).
        /// </param>
        /// <returns>
        ///  A 2D translation vector \f$[t_x, t_y]^T\f$ as `cv::Vec2d`. If the translation could not be
        ///  estimated, both components are set to NaN and, if @p inliers is provided, the mask is filled with zeros.
        /// </returns>
        /// <remarks>
        ///  \par Converting to a 2x3 transformation matrix:
        ///  \f[
        ///  \begin{bmatrix}
        ///  1 & 0 & t_x\\
        ///  0 & 1 & t_y
        ///  \end{bmatrix}
        ///  \f]
        /// </remarks>
        /// <code language="c++">
        ///  cv::Vec2d t = cv::estimateTranslation2D(from, to, inliers);
        ///  cv::Mat T = cv::Mat_<double>({2,3}, {1,0,t[0], 0,1,t[1]});
        /// </code>
        /// <remarks>
        ///  The function estimates a pure 2D translation between two 2D point sets using the selected robust
        ///  algorithm. Inliers are determined by the reprojection error threshold.
        /// 
        ///  @note
        ///  The RANSAC method can handle practically any ratio of outliers but needs a threshold to
        ///  distinguish inliers from outliers. The method LMeDS does not need any threshold but works
        ///  correctly only when there are more than 50% inliers.
        /// 
        ///  @sa estimateAffine2D, estimateAffinePartial2D, getAffineTransform
        /// </remarks>
        public static double[] estimateTranslation2D(Mat from, Mat to, Mat inliers, int method, double ransacReprojThreshold, long maxIters)
        {
            from?.ThrowIfDisposed();
            to?.ThrowIfDisposed();
            inliers?.ThrowIfDisposed();

            double[] retVal = new double[2];
            geometry_Geometry_estimateTranslation2D_12(from._nativeObj, to._nativeObj, inliers._nativeObj, method, ransacReprojThreshold, maxIters, retVal);

            return retVal;
        }

        /// <summary>
        ///  Computes a pure 2D translation between two 2D point sets.
        /// </summary>
        /// <remarks>
        ///  It computes
        ///  \f[
        ///  \begin{bmatrix}
        ///  x\\
        ///  y
        ///  \end{bmatrix}
        ///  =
        ///  \begin{bmatrix}
        ///  1 & 0\\
        ///  0 & 1
        ///  \end{bmatrix}
        ///  \begin{bmatrix}
        ///  X\\
        ///  Y
        ///  \end{bmatrix}
        ///  +
        ///  \begin{bmatrix}
        ///  t_x\\
        ///  t_y
        ///  \end{bmatrix}.
        ///  \f]
        /// </remarks>
        /// <param name="from">
        /// First input 2D point set containing \f$(X,Y)\f$.
        /// </param>
        /// <param name="to">
        /// Second input 2D point set containing \f$(x,y)\f$.
        /// </param>
        /// <param name="inliers">
        /// Output vector indicating which points are inliers (1-inlier, 0-outlier).
        /// </param>
        /// <param name="method">
        /// Robust method used to compute the transformation. The following methods are possible:
        ///  -   @ref RANSAC - RANSAC-based robust method
        ///  -   @ref LMEDS - Least-Median robust method
        ///  RANSAC is the default method.
        /// </param>
        /// <param name="ransacReprojThreshold">
        /// Maximum reprojection error in the RANSAC algorithm to consider
        ///  a point as an inlier. Applies only to RANSAC.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of robust method iterations.
        /// </param>
        /// <param name="confidence">
        /// Confidence level, between 0 and 1, for the estimated transformation. Anything
        ///  between 0.95 and 0.99 is usually good enough. Values too close to 1 can slow down the estimation
        ///  significantly. Values lower than 0.8–0.9 can result in an incorrectly estimated transformation.
        /// </param>
        /// <param name="refineIters">
        /// Maximum number of iterations of the refining algorithm. For pure translation
        ///  the least-squares solution on inliers is closed-form, so passing 0 is recommended (no additional refine).
        /// </param>
        /// <returns>
        ///  A 2D translation vector \f$[t_x, t_y]^T\f$ as `cv::Vec2d`. If the translation could not be
        ///  estimated, both components are set to NaN and, if @p inliers is provided, the mask is filled with zeros.
        /// </returns>
        /// <remarks>
        ///  \par Converting to a 2x3 transformation matrix:
        ///  \f[
        ///  \begin{bmatrix}
        ///  1 & 0 & t_x\\
        ///  0 & 1 & t_y
        ///  \end{bmatrix}
        ///  \f]
        /// </remarks>
        /// <code language="c++">
        ///  cv::Vec2d t = cv::estimateTranslation2D(from, to, inliers);
        ///  cv::Mat T = cv::Mat_<double>({2,3}, {1,0,t[0], 0,1,t[1]});
        /// </code>
        /// <remarks>
        ///  The function estimates a pure 2D translation between two 2D point sets using the selected robust
        ///  algorithm. Inliers are determined by the reprojection error threshold.
        /// 
        ///  @note
        ///  The RANSAC method can handle practically any ratio of outliers but needs a threshold to
        ///  distinguish inliers from outliers. The method LMeDS does not need any threshold but works
        ///  correctly only when there are more than 50% inliers.
        /// 
        ///  @sa estimateAffine2D, estimateAffinePartial2D, getAffineTransform
        /// </remarks>
        public static double[] estimateTranslation2D(Mat from, Mat to, Mat inliers, int method, double ransacReprojThreshold)
        {
            from?.ThrowIfDisposed();
            to?.ThrowIfDisposed();
            inliers?.ThrowIfDisposed();

            double[] retVal = new double[2];
            geometry_Geometry_estimateTranslation2D_13(from._nativeObj, to._nativeObj, inliers._nativeObj, method, ransacReprojThreshold, retVal);

            return retVal;
        }

        /// <summary>
        ///  Computes a pure 2D translation between two 2D point sets.
        /// </summary>
        /// <remarks>
        ///  It computes
        ///  \f[
        ///  \begin{bmatrix}
        ///  x\\
        ///  y
        ///  \end{bmatrix}
        ///  =
        ///  \begin{bmatrix}
        ///  1 & 0\\
        ///  0 & 1
        ///  \end{bmatrix}
        ///  \begin{bmatrix}
        ///  X\\
        ///  Y
        ///  \end{bmatrix}
        ///  +
        ///  \begin{bmatrix}
        ///  t_x\\
        ///  t_y
        ///  \end{bmatrix}.
        ///  \f]
        /// </remarks>
        /// <param name="from">
        /// First input 2D point set containing \f$(X,Y)\f$.
        /// </param>
        /// <param name="to">
        /// Second input 2D point set containing \f$(x,y)\f$.
        /// </param>
        /// <param name="inliers">
        /// Output vector indicating which points are inliers (1-inlier, 0-outlier).
        /// </param>
        /// <param name="method">
        /// Robust method used to compute the transformation. The following methods are possible:
        ///  -   @ref RANSAC - RANSAC-based robust method
        ///  -   @ref LMEDS - Least-Median robust method
        ///  RANSAC is the default method.
        /// </param>
        /// <param name="ransacReprojThreshold">
        /// Maximum reprojection error in the RANSAC algorithm to consider
        ///  a point as an inlier. Applies only to RANSAC.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of robust method iterations.
        /// </param>
        /// <param name="confidence">
        /// Confidence level, between 0 and 1, for the estimated transformation. Anything
        ///  between 0.95 and 0.99 is usually good enough. Values too close to 1 can slow down the estimation
        ///  significantly. Values lower than 0.8–0.9 can result in an incorrectly estimated transformation.
        /// </param>
        /// <param name="refineIters">
        /// Maximum number of iterations of the refining algorithm. For pure translation
        ///  the least-squares solution on inliers is closed-form, so passing 0 is recommended (no additional refine).
        /// </param>
        /// <returns>
        ///  A 2D translation vector \f$[t_x, t_y]^T\f$ as `cv::Vec2d`. If the translation could not be
        ///  estimated, both components are set to NaN and, if @p inliers is provided, the mask is filled with zeros.
        /// </returns>
        /// <remarks>
        ///  \par Converting to a 2x3 transformation matrix:
        ///  \f[
        ///  \begin{bmatrix}
        ///  1 & 0 & t_x\\
        ///  0 & 1 & t_y
        ///  \end{bmatrix}
        ///  \f]
        /// </remarks>
        /// <code language="c++">
        ///  cv::Vec2d t = cv::estimateTranslation2D(from, to, inliers);
        ///  cv::Mat T = cv::Mat_<double>({2,3}, {1,0,t[0], 0,1,t[1]});
        /// </code>
        /// <remarks>
        ///  The function estimates a pure 2D translation between two 2D point sets using the selected robust
        ///  algorithm. Inliers are determined by the reprojection error threshold.
        /// 
        ///  @note
        ///  The RANSAC method can handle practically any ratio of outliers but needs a threshold to
        ///  distinguish inliers from outliers. The method LMeDS does not need any threshold but works
        ///  correctly only when there are more than 50% inliers.
        /// 
        ///  @sa estimateAffine2D, estimateAffinePartial2D, getAffineTransform
        /// </remarks>
        public static double[] estimateTranslation2D(Mat from, Mat to, Mat inliers, int method)
        {
            from?.ThrowIfDisposed();
            to?.ThrowIfDisposed();
            inliers?.ThrowIfDisposed();

            double[] retVal = new double[2];
            geometry_Geometry_estimateTranslation2D_14(from._nativeObj, to._nativeObj, inliers._nativeObj, method, retVal);

            return retVal;
        }

        /// <summary>
        ///  Computes a pure 2D translation between two 2D point sets.
        /// </summary>
        /// <remarks>
        ///  It computes
        ///  \f[
        ///  \begin{bmatrix}
        ///  x\\
        ///  y
        ///  \end{bmatrix}
        ///  =
        ///  \begin{bmatrix}
        ///  1 & 0\\
        ///  0 & 1
        ///  \end{bmatrix}
        ///  \begin{bmatrix}
        ///  X\\
        ///  Y
        ///  \end{bmatrix}
        ///  +
        ///  \begin{bmatrix}
        ///  t_x\\
        ///  t_y
        ///  \end{bmatrix}.
        ///  \f]
        /// </remarks>
        /// <param name="from">
        /// First input 2D point set containing \f$(X,Y)\f$.
        /// </param>
        /// <param name="to">
        /// Second input 2D point set containing \f$(x,y)\f$.
        /// </param>
        /// <param name="inliers">
        /// Output vector indicating which points are inliers (1-inlier, 0-outlier).
        /// </param>
        /// <param name="method">
        /// Robust method used to compute the transformation. The following methods are possible:
        ///  -   @ref RANSAC - RANSAC-based robust method
        ///  -   @ref LMEDS - Least-Median robust method
        ///  RANSAC is the default method.
        /// </param>
        /// <param name="ransacReprojThreshold">
        /// Maximum reprojection error in the RANSAC algorithm to consider
        ///  a point as an inlier. Applies only to RANSAC.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of robust method iterations.
        /// </param>
        /// <param name="confidence">
        /// Confidence level, between 0 and 1, for the estimated transformation. Anything
        ///  between 0.95 and 0.99 is usually good enough. Values too close to 1 can slow down the estimation
        ///  significantly. Values lower than 0.8–0.9 can result in an incorrectly estimated transformation.
        /// </param>
        /// <param name="refineIters">
        /// Maximum number of iterations of the refining algorithm. For pure translation
        ///  the least-squares solution on inliers is closed-form, so passing 0 is recommended (no additional refine).
        /// </param>
        /// <returns>
        ///  A 2D translation vector \f$[t_x, t_y]^T\f$ as `cv::Vec2d`. If the translation could not be
        ///  estimated, both components are set to NaN and, if @p inliers is provided, the mask is filled with zeros.
        /// </returns>
        /// <remarks>
        ///  \par Converting to a 2x3 transformation matrix:
        ///  \f[
        ///  \begin{bmatrix}
        ///  1 & 0 & t_x\\
        ///  0 & 1 & t_y
        ///  \end{bmatrix}
        ///  \f]
        /// </remarks>
        /// <code language="c++">
        ///  cv::Vec2d t = cv::estimateTranslation2D(from, to, inliers);
        ///  cv::Mat T = cv::Mat_<double>({2,3}, {1,0,t[0], 0,1,t[1]});
        /// </code>
        /// <remarks>
        ///  The function estimates a pure 2D translation between two 2D point sets using the selected robust
        ///  algorithm. Inliers are determined by the reprojection error threshold.
        /// 
        ///  @note
        ///  The RANSAC method can handle practically any ratio of outliers but needs a threshold to
        ///  distinguish inliers from outliers. The method LMeDS does not need any threshold but works
        ///  correctly only when there are more than 50% inliers.
        /// 
        ///  @sa estimateAffine2D, estimateAffinePartial2D, getAffineTransform
        /// </remarks>
        public static double[] estimateTranslation2D(Mat from, Mat to, Mat inliers)
        {
            from?.ThrowIfDisposed();
            to?.ThrowIfDisposed();
            inliers?.ThrowIfDisposed();

            double[] retVal = new double[2];
            geometry_Geometry_estimateTranslation2D_15(from._nativeObj, to._nativeObj, inliers._nativeObj, retVal);

            return retVal;
        }

        /// <summary>
        ///  Computes a pure 2D translation between two 2D point sets.
        /// </summary>
        /// <remarks>
        ///  It computes
        ///  \f[
        ///  \begin{bmatrix}
        ///  x\\
        ///  y
        ///  \end{bmatrix}
        ///  =
        ///  \begin{bmatrix}
        ///  1 & 0\\
        ///  0 & 1
        ///  \end{bmatrix}
        ///  \begin{bmatrix}
        ///  X\\
        ///  Y
        ///  \end{bmatrix}
        ///  +
        ///  \begin{bmatrix}
        ///  t_x\\
        ///  t_y
        ///  \end{bmatrix}.
        ///  \f]
        /// </remarks>
        /// <param name="from">
        /// First input 2D point set containing \f$(X,Y)\f$.
        /// </param>
        /// <param name="to">
        /// Second input 2D point set containing \f$(x,y)\f$.
        /// </param>
        /// <param name="inliers">
        /// Output vector indicating which points are inliers (1-inlier, 0-outlier).
        /// </param>
        /// <param name="method">
        /// Robust method used to compute the transformation. The following methods are possible:
        ///  -   @ref RANSAC - RANSAC-based robust method
        ///  -   @ref LMEDS - Least-Median robust method
        ///  RANSAC is the default method.
        /// </param>
        /// <param name="ransacReprojThreshold">
        /// Maximum reprojection error in the RANSAC algorithm to consider
        ///  a point as an inlier. Applies only to RANSAC.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of robust method iterations.
        /// </param>
        /// <param name="confidence">
        /// Confidence level, between 0 and 1, for the estimated transformation. Anything
        ///  between 0.95 and 0.99 is usually good enough. Values too close to 1 can slow down the estimation
        ///  significantly. Values lower than 0.8–0.9 can result in an incorrectly estimated transformation.
        /// </param>
        /// <param name="refineIters">
        /// Maximum number of iterations of the refining algorithm. For pure translation
        ///  the least-squares solution on inliers is closed-form, so passing 0 is recommended (no additional refine).
        /// </param>
        /// <returns>
        ///  A 2D translation vector \f$[t_x, t_y]^T\f$ as `cv::Vec2d`. If the translation could not be
        ///  estimated, both components are set to NaN and, if @p inliers is provided, the mask is filled with zeros.
        /// </returns>
        /// <remarks>
        ///  \par Converting to a 2x3 transformation matrix:
        ///  \f[
        ///  \begin{bmatrix}
        ///  1 & 0 & t_x\\
        ///  0 & 1 & t_y
        ///  \end{bmatrix}
        ///  \f]
        /// </remarks>
        /// <code language="c++">
        ///  cv::Vec2d t = cv::estimateTranslation2D(from, to, inliers);
        ///  cv::Mat T = cv::Mat_<double>({2,3}, {1,0,t[0], 0,1,t[1]});
        /// </code>
        /// <remarks>
        ///  The function estimates a pure 2D translation between two 2D point sets using the selected robust
        ///  algorithm. Inliers are determined by the reprojection error threshold.
        /// 
        ///  @note
        ///  The RANSAC method can handle practically any ratio of outliers but needs a threshold to
        ///  distinguish inliers from outliers. The method LMeDS does not need any threshold but works
        ///  correctly only when there are more than 50% inliers.
        /// 
        ///  @sa estimateAffine2D, estimateAffinePartial2D, getAffineTransform
        /// </remarks>
        public static double[] estimateTranslation2D(Mat from, Mat to)
        {
            from?.ThrowIfDisposed();
            to?.ThrowIfDisposed();

            double[] retVal = new double[2];
            geometry_Geometry_estimateTranslation2D_16(from._nativeObj, to._nativeObj, retVal);

            return retVal;
        }

        //
        // C++:  int cv::decomposeHomographyMat(Mat H, Mat K, vector_Mat& rotations, vector_Mat& translations, vector_Mat& normals)
        //

        /// <summary>
        ///  Decompose a homography matrix to rotation(s), translation(s) and plane normal(s).
        /// </summary>
        /// <param name="H">
        /// The input homography matrix between two images.
        /// </param>
        /// <param name="K">
        /// The input camera intrinsic matrix.
        /// </param>
        /// <param name="rotations">
        /// Array of rotation matrices.
        /// </param>
        /// <param name="translations">
        /// Array of translation matrices.
        /// </param>
        /// <param name="normals">
        /// Array of plane normal matrices.
        /// </param>
        /// <remarks>
        ///  This function extracts relative camera motion between two views of a planar object and returns up to
        ///  four mathematical solution tuples of rotation, translation, and plane normal. The decomposition of
        ///  the homography matrix H is described in detail in @cite Malis2007.
        /// 
        ///  If the homography H, induced by the plane, gives the constraint
        ///  \f[s_i \vecthree{x'_i}{y'_i}{1} \sim H \vecthree{x_i}{y_i}{1}\f] on the source image points
        ///  \f$p_i\f$ and the destination image points \f$p'_i\f$, then the tuple of rotations[k] and
        ///  translations[k] is a change of basis from the source camera's coordinate system to the destination
        ///  camera's coordinate system. However, by decomposing H, one can only get the translation normalized
        ///  by the (typically unknown) depth of the scene, i.e. its direction but with normalized length.
        /// 
        ///  If point correspondences are available, at least two solutions may further be invalidated, by
        ///  applying positive depth constraint, i.e. all points must be in front of the camera.
        /// </remarks>
        public static int decomposeHomographyMat(Mat H, Mat K, List<Mat> rotations, List<Mat> translations, List<Mat> normals)
        {
            H?.ThrowIfDisposed();
            K?.ThrowIfDisposed();
            using Mat rotations_mat = new Mat();
            using Mat translations_mat = new Mat();
            using Mat normals_mat = new Mat();
            int retVal = geometry_Geometry_decomposeHomographyMat_10(H._nativeObj, K._nativeObj, rotations_mat._nativeObj, translations_mat._nativeObj, normals_mat._nativeObj);
            Converters.Mat_to_vector_Mat(rotations_mat, rotations);
            Converters.Mat_to_vector_Mat(translations_mat, translations);
            Converters.Mat_to_vector_Mat(normals_mat, normals);
            return retVal;
        }

        //
        // C++:  void cv::filterHomographyDecompByVisibleRefpoints(vector_Mat rotations, vector_Mat normals, Mat beforePoints, Mat afterPoints, Mat& possibleSolutions, Mat pointsMask = Mat())
        //

        /// <summary>
        ///  Filters homography decompositions based on additional information.
        /// </summary>
        /// <param name="rotations">
        /// Vector of rotation matrices.
        /// </param>
        /// <param name="normals">
        /// Vector of plane normal matrices.
        /// </param>
        /// <param name="beforePoints">
        /// Vector of (rectified) visible reference points before the homography is applied
        /// </param>
        /// <param name="afterPoints">
        /// Vector of (rectified) visible reference points after the homography is applied
        /// </param>
        /// <param name="possibleSolutions">
        /// Vector of int indices representing the viable solution set after filtering
        /// </param>
        /// <param name="pointsMask">
        /// optional Mat/Vector of CV_8U, CV_8S or CV_Bool type representing the mask for the inliers
        ///  as given by the #findHomography function
        /// </param>
        /// <remarks>
        ///  This function is intended to filter the output of the #decomposeHomographyMat based on additional
        ///  information as described in @cite Malis2007 . The summary of the method: the #decomposeHomographyMat function
        ///  returns 2 unique solutions and their "opposites" for a total of 4 solutions. If we have access to the
        ///  sets of points visible in the camera frame before and after the homography transformation is applied,
        ///  we can determine which are the true potential solutions and which are the opposites by verifying which
        ///  homographies are consistent with all visible reference points being in front of the camera. The inputs
        ///  are left unchanged; the filtered solution set is returned as indices into the existing one.
        /// </remarks>
        public static void filterHomographyDecompByVisibleRefpoints(List<Mat> rotations, List<Mat> normals, Mat beforePoints, Mat afterPoints, Mat possibleSolutions, Mat pointsMask)
        {
            beforePoints?.ThrowIfDisposed();
            afterPoints?.ThrowIfDisposed();
            possibleSolutions?.ThrowIfDisposed();
            pointsMask?.ThrowIfDisposed();
            using Mat rotations_mat = Converters.vector_Mat_to_Mat(rotations);
            using Mat normals_mat = Converters.vector_Mat_to_Mat(normals);
            geometry_Geometry_filterHomographyDecompByVisibleRefpoints_10(rotations_mat._nativeObj, normals_mat._nativeObj, beforePoints._nativeObj, afterPoints._nativeObj, possibleSolutions._nativeObj, pointsMask._nativeObj);

        }

        /// <summary>
        ///  Filters homography decompositions based on additional information.
        /// </summary>
        /// <param name="rotations">
        /// Vector of rotation matrices.
        /// </param>
        /// <param name="normals">
        /// Vector of plane normal matrices.
        /// </param>
        /// <param name="beforePoints">
        /// Vector of (rectified) visible reference points before the homography is applied
        /// </param>
        /// <param name="afterPoints">
        /// Vector of (rectified) visible reference points after the homography is applied
        /// </param>
        /// <param name="possibleSolutions">
        /// Vector of int indices representing the viable solution set after filtering
        /// </param>
        /// <param name="pointsMask">
        /// optional Mat/Vector of CV_8U, CV_8S or CV_Bool type representing the mask for the inliers
        ///  as given by the #findHomography function
        /// </param>
        /// <remarks>
        ///  This function is intended to filter the output of the #decomposeHomographyMat based on additional
        ///  information as described in @cite Malis2007 . The summary of the method: the #decomposeHomographyMat function
        ///  returns 2 unique solutions and their "opposites" for a total of 4 solutions. If we have access to the
        ///  sets of points visible in the camera frame before and after the homography transformation is applied,
        ///  we can determine which are the true potential solutions and which are the opposites by verifying which
        ///  homographies are consistent with all visible reference points being in front of the camera. The inputs
        ///  are left unchanged; the filtered solution set is returned as indices into the existing one.
        /// </remarks>
        public static void filterHomographyDecompByVisibleRefpoints(List<Mat> rotations, List<Mat> normals, Mat beforePoints, Mat afterPoints, Mat possibleSolutions)
        {
            beforePoints?.ThrowIfDisposed();
            afterPoints?.ThrowIfDisposed();
            possibleSolutions?.ThrowIfDisposed();
            using Mat rotations_mat = Converters.vector_Mat_to_Mat(rotations);
            using Mat normals_mat = Converters.vector_Mat_to_Mat(normals);
            geometry_Geometry_filterHomographyDecompByVisibleRefpoints_11(rotations_mat._nativeObj, normals_mat._nativeObj, beforePoints._nativeObj, afterPoints._nativeObj, possibleSolutions._nativeObj);

        }

        //
        // C++:  void cv::calibrationMatrixValues(Mat cameraMatrix, Size imageSize, double apertureWidth, double apertureHeight, double& fovx, double& fovy, double& focalLength, Point2d& principalPoint, double& aspectRatio)
        //

        /// <summary>
        ///  Computes useful camera characteristics from the camera intrinsic matrix.
        /// </summary>
        /// <param name="cameraMatrix">
        /// Input camera intrinsic matrix that can be estimated by #calibrateCamera or
        ///     #stereoCalibrate .
        /// </param>
        /// <param name="imageSize">
        /// Input image size in pixels.
        /// </param>
        /// <param name="apertureWidth">
        /// Physical width in mm of the sensor.
        /// </param>
        /// <param name="apertureHeight">
        /// Physical height in mm of the sensor.
        /// </param>
        /// <param name="fovx">
        /// Output field of view in degrees along the horizontal sensor axis.
        /// </param>
        /// <param name="fovy">
        /// Output field of view in degrees along the vertical sensor axis.
        /// </param>
        /// <param name="focalLength">
        /// Focal length of the lens in mm.
        /// </param>
        /// <param name="principalPoint">
        /// Principal point in mm.
        /// </param>
        /// <param name="aspectRatio">
        /// \f$f_y/f_x\f$
        /// </param>
        /// <remarks>
        ///     The function computes various useful camera characteristics from the previously estimated camera
        ///     matrix.
        ///    
        ///     @note
        ///       Do keep in mind that the unity measure 'mm' stands for whatever unit of measure one chooses for
        ///        the chessboard pitch (it can thus be any value).
        /// </remarks>
        public static void calibrationMatrixValues(Mat cameraMatrix, Size imageSize, double apertureWidth, double apertureHeight, double[] fovx, double[] fovy, double[] focalLength, Point principalPoint, double[] aspectRatio)
        {
            cameraMatrix?.ThrowIfDisposed();
            double[] fovx_out = new double[1];
            double[] fovy_out = new double[1];
            double[] focalLength_out = new double[1];
            double[] principalPoint_out = new double[2];
            double[] aspectRatio_out = new double[1];
            geometry_Geometry_calibrationMatrixValues_10(cameraMatrix._nativeObj, imageSize.width, imageSize.height, apertureWidth, apertureHeight, fovx_out, fovy_out, focalLength_out, principalPoint_out, aspectRatio_out);
            if (fovx != null)
            {
                fovx[0] = (double)fovx_out[0];
            }

            if (fovy != null)
            {
                fovy[0] = (double)fovy_out[0];
            }

            if (focalLength != null)
            {
                focalLength[0] = (double)focalLength_out[0];
            }

            if (principalPoint != null) { principalPoint.x = principalPoint_out[0]; principalPoint.y = principalPoint_out[1]; }
            if (aspectRatio != null)
            {
                aspectRatio[0] = (double)aspectRatio_out[0];
            }
        }

        //
        // C++:  Mat cv::getDefaultNewCameraMatrix(Mat cameraMatrix, Size imgsize = Size(), bool centerPrincipalPoint = false)
        //

        /// <summary>
        ///  Returns the default new camera matrix.
        /// </summary>
        /// <remarks>
        ///  The function returns the camera matrix that is either an exact copy of the input cameraMatrix (when
        ///  centerPrinicipalPoint=false ), or the modified one (when centerPrincipalPoint=true).
        /// 
        ///  In the latter case, the new camera matrix will be:
        /// 
        ///  \f[\begin{bmatrix} f_x && 0 && ( \texttt{imgSize.width} -1)*0.5  \\ 0 && f_y && ( \texttt{imgSize.height} -1)*0.5  \\ 0 && 0 && 1 \end{bmatrix} ,\f]
        /// 
        ///  where \f$f_x\f$ and \f$f_y\f$ are \f$(0,0)\f$ and \f$(1,1)\f$ elements of cameraMatrix, respectively.
        /// 
        ///  By default, the undistortion functions in OpenCV (see #initUndistortRectifyMap, #undistort) do not
        ///  move the principal point. However, when you work with stereo, it is important to move the principal
        ///  points in both views to the same y-coordinate (which is required by most of stereo correspondence
        ///  algorithms), and may be to the same x-coordinate too. So, you can form the new camera matrix for
        ///  each view where the principal points are located at the center.
        /// </remarks>
        /// <param name="cameraMatrix">
        /// Input camera matrix.
        /// </param>
        /// <param name="imgsize">
        /// Camera view image size in pixels.
        /// </param>
        /// <param name="centerPrincipalPoint">
        /// Location of the principal point in the new camera matrix. The
        ///  parameter indicates whether this location should be at the image center or not.
        /// </param>
        public static Mat getDefaultNewCameraMatrix(Mat cameraMatrix, Size imgsize, bool centerPrincipalPoint)
        {
            cameraMatrix?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_getDefaultNewCameraMatrix_10(cameraMatrix._nativeObj, imgsize.width, imgsize.height, centerPrincipalPoint)));

        }

        /// <summary>
        ///  Returns the default new camera matrix.
        /// </summary>
        /// <remarks>
        ///  The function returns the camera matrix that is either an exact copy of the input cameraMatrix (when
        ///  centerPrinicipalPoint=false ), or the modified one (when centerPrincipalPoint=true).
        /// 
        ///  In the latter case, the new camera matrix will be:
        /// 
        ///  \f[\begin{bmatrix} f_x && 0 && ( \texttt{imgSize.width} -1)*0.5  \\ 0 && f_y && ( \texttt{imgSize.height} -1)*0.5  \\ 0 && 0 && 1 \end{bmatrix} ,\f]
        /// 
        ///  where \f$f_x\f$ and \f$f_y\f$ are \f$(0,0)\f$ and \f$(1,1)\f$ elements of cameraMatrix, respectively.
        /// 
        ///  By default, the undistortion functions in OpenCV (see #initUndistortRectifyMap, #undistort) do not
        ///  move the principal point. However, when you work with stereo, it is important to move the principal
        ///  points in both views to the same y-coordinate (which is required by most of stereo correspondence
        ///  algorithms), and may be to the same x-coordinate too. So, you can form the new camera matrix for
        ///  each view where the principal points are located at the center.
        /// </remarks>
        /// <param name="cameraMatrix">
        /// Input camera matrix.
        /// </param>
        /// <param name="imgsize">
        /// Camera view image size in pixels.
        /// </param>
        /// <param name="centerPrincipalPoint">
        /// Location of the principal point in the new camera matrix. The
        ///  parameter indicates whether this location should be at the image center or not.
        /// </param>
        public static Mat getDefaultNewCameraMatrix(Mat cameraMatrix, Size imgsize)
        {
            cameraMatrix?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_getDefaultNewCameraMatrix_11(cameraMatrix._nativeObj, imgsize.width, imgsize.height)));

        }

        /// <summary>
        ///  Returns the default new camera matrix.
        /// </summary>
        /// <remarks>
        ///  The function returns the camera matrix that is either an exact copy of the input cameraMatrix (when
        ///  centerPrinicipalPoint=false ), or the modified one (when centerPrincipalPoint=true).
        /// 
        ///  In the latter case, the new camera matrix will be:
        /// 
        ///  \f[\begin{bmatrix} f_x && 0 && ( \texttt{imgSize.width} -1)*0.5  \\ 0 && f_y && ( \texttt{imgSize.height} -1)*0.5  \\ 0 && 0 && 1 \end{bmatrix} ,\f]
        /// 
        ///  where \f$f_x\f$ and \f$f_y\f$ are \f$(0,0)\f$ and \f$(1,1)\f$ elements of cameraMatrix, respectively.
        /// 
        ///  By default, the undistortion functions in OpenCV (see #initUndistortRectifyMap, #undistort) do not
        ///  move the principal point. However, when you work with stereo, it is important to move the principal
        ///  points in both views to the same y-coordinate (which is required by most of stereo correspondence
        ///  algorithms), and may be to the same x-coordinate too. So, you can form the new camera matrix for
        ///  each view where the principal points are located at the center.
        /// </remarks>
        /// <param name="cameraMatrix">
        /// Input camera matrix.
        /// </param>
        /// <param name="imgsize">
        /// Camera view image size in pixels.
        /// </param>
        /// <param name="centerPrincipalPoint">
        /// Location of the principal point in the new camera matrix. The
        ///  parameter indicates whether this location should be at the image center or not.
        /// </param>
        public static Mat getDefaultNewCameraMatrix(Mat cameraMatrix)
        {
            cameraMatrix?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_getDefaultNewCameraMatrix_12(cameraMatrix._nativeObj)));

        }

        //
        // C++:  Mat cv::getOptimalNewCameraMatrix(Mat cameraMatrix, Mat distCoeffs, Size imageSize, double alpha, Size newImgSize = Size(), Rect* validPixROI = 0, bool centerPrincipalPoint = false)
        //

        /// <summary>
        ///  Returns the new camera intrinsic matrix based on the free scaling parameter.
        /// </summary>
        /// <param name="cameraMatrix">
        /// Input camera intrinsic matrix.
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients
        ///  \f$\distcoeffs\f$. If the vector is NULL/empty, the zero distortion coefficients are
        ///  assumed.
        /// </param>
        /// <param name="imageSize">
        /// Original image size.
        /// </param>
        /// <param name="alpha">
        /// Free scaling parameter between 0 (when all the pixels in the undistorted image are
        ///  valid) and 1 (when all the source image pixels are retained in the undistorted image). See
        ///  #stereoRectify for details.
        /// </param>
        /// <param name="newImgSize">
        /// Image size after rectification. By default, it is set to imageSize .
        /// </param>
        /// <param name="validPixROI">
        /// Optional output rectangle that outlines all-good-pixels region in the
        ///  undistorted image. See roi1, roi2 description in #stereoRectify .
        /// </param>
        /// <param name="centerPrincipalPoint">
        /// Optional flag that indicates whether in the new camera intrinsic matrix the
        ///  principal point should be at the image center or not. By default, the principal point is chosen to
        ///  best fit a subset of the source image (determined by alpha) to the corrected image.
        /// </param>
        /// <returns>
        ///  new_camera_matrix Output new camera intrinsic matrix.
        /// </returns>
        /// <remarks>
        ///  The function computes and returns the optimal new camera intrinsic matrix based on the free scaling parameter.
        ///  By varying this parameter, you may retrieve only sensible pixels alpha=0 , keep all the original
        ///  image pixels if there is valuable information in the corners alpha=1 , or get something in between.
        ///  When alpha&gt;0 , the undistorted result is likely to have some black pixels corresponding to
        ///  "virtual" pixels outside of the captured distorted image. The original camera intrinsic matrix, distortion
        ///  coefficients, the computed new camera intrinsic matrix, and newImageSize should be passed to
        ///  #initUndistortRectifyMap to produce the maps for #remap .
        /// </remarks>
        public static Mat getOptimalNewCameraMatrix(Mat cameraMatrix, Mat distCoeffs, Size imageSize, double alpha, Size newImgSize, Rect validPixROI, bool centerPrincipalPoint)
        {
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            double[] validPixROI_out = new double[4];
            Mat retVal = new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_getOptimalNewCameraMatrix_10(cameraMatrix._nativeObj, distCoeffs._nativeObj, imageSize.width, imageSize.height, alpha, newImgSize.width, newImgSize.height, validPixROI_out, centerPrincipalPoint)));
            if (validPixROI != null) { validPixROI.x = (int)validPixROI_out[0]; validPixROI.y = (int)validPixROI_out[1]; validPixROI.width = (int)validPixROI_out[2]; validPixROI.height = (int)validPixROI_out[3]; }
            return retVal;
        }

        /// <summary>
        ///  Returns the new camera intrinsic matrix based on the free scaling parameter.
        /// </summary>
        /// <param name="cameraMatrix">
        /// Input camera intrinsic matrix.
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients
        ///  \f$\distcoeffs\f$. If the vector is NULL/empty, the zero distortion coefficients are
        ///  assumed.
        /// </param>
        /// <param name="imageSize">
        /// Original image size.
        /// </param>
        /// <param name="alpha">
        /// Free scaling parameter between 0 (when all the pixels in the undistorted image are
        ///  valid) and 1 (when all the source image pixels are retained in the undistorted image). See
        ///  #stereoRectify for details.
        /// </param>
        /// <param name="newImgSize">
        /// Image size after rectification. By default, it is set to imageSize .
        /// </param>
        /// <param name="validPixROI">
        /// Optional output rectangle that outlines all-good-pixels region in the
        ///  undistorted image. See roi1, roi2 description in #stereoRectify .
        /// </param>
        /// <param name="centerPrincipalPoint">
        /// Optional flag that indicates whether in the new camera intrinsic matrix the
        ///  principal point should be at the image center or not. By default, the principal point is chosen to
        ///  best fit a subset of the source image (determined by alpha) to the corrected image.
        /// </param>
        /// <returns>
        ///  new_camera_matrix Output new camera intrinsic matrix.
        /// </returns>
        /// <remarks>
        ///  The function computes and returns the optimal new camera intrinsic matrix based on the free scaling parameter.
        ///  By varying this parameter, you may retrieve only sensible pixels alpha=0 , keep all the original
        ///  image pixels if there is valuable information in the corners alpha=1 , or get something in between.
        ///  When alpha&gt;0 , the undistorted result is likely to have some black pixels corresponding to
        ///  "virtual" pixels outside of the captured distorted image. The original camera intrinsic matrix, distortion
        ///  coefficients, the computed new camera intrinsic matrix, and newImageSize should be passed to
        ///  #initUndistortRectifyMap to produce the maps for #remap .
        /// </remarks>
        public static Mat getOptimalNewCameraMatrix(Mat cameraMatrix, Mat distCoeffs, Size imageSize, double alpha, Size newImgSize, Rect validPixROI)
        {
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            double[] validPixROI_out = new double[4];
            Mat retVal = new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_getOptimalNewCameraMatrix_11(cameraMatrix._nativeObj, distCoeffs._nativeObj, imageSize.width, imageSize.height, alpha, newImgSize.width, newImgSize.height, validPixROI_out)));
            if (validPixROI != null) { validPixROI.x = (int)validPixROI_out[0]; validPixROI.y = (int)validPixROI_out[1]; validPixROI.width = (int)validPixROI_out[2]; validPixROI.height = (int)validPixROI_out[3]; }
            return retVal;
        }

        /// <summary>
        ///  Returns the new camera intrinsic matrix based on the free scaling parameter.
        /// </summary>
        /// <param name="cameraMatrix">
        /// Input camera intrinsic matrix.
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients
        ///  \f$\distcoeffs\f$. If the vector is NULL/empty, the zero distortion coefficients are
        ///  assumed.
        /// </param>
        /// <param name="imageSize">
        /// Original image size.
        /// </param>
        /// <param name="alpha">
        /// Free scaling parameter between 0 (when all the pixels in the undistorted image are
        ///  valid) and 1 (when all the source image pixels are retained in the undistorted image). See
        ///  #stereoRectify for details.
        /// </param>
        /// <param name="newImgSize">
        /// Image size after rectification. By default, it is set to imageSize .
        /// </param>
        /// <param name="validPixROI">
        /// Optional output rectangle that outlines all-good-pixels region in the
        ///  undistorted image. See roi1, roi2 description in #stereoRectify .
        /// </param>
        /// <param name="centerPrincipalPoint">
        /// Optional flag that indicates whether in the new camera intrinsic matrix the
        ///  principal point should be at the image center or not. By default, the principal point is chosen to
        ///  best fit a subset of the source image (determined by alpha) to the corrected image.
        /// </param>
        /// <returns>
        ///  new_camera_matrix Output new camera intrinsic matrix.
        /// </returns>
        /// <remarks>
        ///  The function computes and returns the optimal new camera intrinsic matrix based on the free scaling parameter.
        ///  By varying this parameter, you may retrieve only sensible pixels alpha=0 , keep all the original
        ///  image pixels if there is valuable information in the corners alpha=1 , or get something in between.
        ///  When alpha&gt;0 , the undistorted result is likely to have some black pixels corresponding to
        ///  "virtual" pixels outside of the captured distorted image. The original camera intrinsic matrix, distortion
        ///  coefficients, the computed new camera intrinsic matrix, and newImageSize should be passed to
        ///  #initUndistortRectifyMap to produce the maps for #remap .
        /// </remarks>
        public static Mat getOptimalNewCameraMatrix(Mat cameraMatrix, Mat distCoeffs, Size imageSize, double alpha, Size newImgSize)
        {
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_getOptimalNewCameraMatrix_12(cameraMatrix._nativeObj, distCoeffs._nativeObj, imageSize.width, imageSize.height, alpha, newImgSize.width, newImgSize.height)));

        }

        /// <summary>
        ///  Returns the new camera intrinsic matrix based on the free scaling parameter.
        /// </summary>
        /// <param name="cameraMatrix">
        /// Input camera intrinsic matrix.
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients
        ///  \f$\distcoeffs\f$. If the vector is NULL/empty, the zero distortion coefficients are
        ///  assumed.
        /// </param>
        /// <param name="imageSize">
        /// Original image size.
        /// </param>
        /// <param name="alpha">
        /// Free scaling parameter between 0 (when all the pixels in the undistorted image are
        ///  valid) and 1 (when all the source image pixels are retained in the undistorted image). See
        ///  #stereoRectify for details.
        /// </param>
        /// <param name="newImgSize">
        /// Image size after rectification. By default, it is set to imageSize .
        /// </param>
        /// <param name="validPixROI">
        /// Optional output rectangle that outlines all-good-pixels region in the
        ///  undistorted image. See roi1, roi2 description in #stereoRectify .
        /// </param>
        /// <param name="centerPrincipalPoint">
        /// Optional flag that indicates whether in the new camera intrinsic matrix the
        ///  principal point should be at the image center or not. By default, the principal point is chosen to
        ///  best fit a subset of the source image (determined by alpha) to the corrected image.
        /// </param>
        /// <returns>
        ///  new_camera_matrix Output new camera intrinsic matrix.
        /// </returns>
        /// <remarks>
        ///  The function computes and returns the optimal new camera intrinsic matrix based on the free scaling parameter.
        ///  By varying this parameter, you may retrieve only sensible pixels alpha=0 , keep all the original
        ///  image pixels if there is valuable information in the corners alpha=1 , or get something in between.
        ///  When alpha&gt;0 , the undistorted result is likely to have some black pixels corresponding to
        ///  "virtual" pixels outside of the captured distorted image. The original camera intrinsic matrix, distortion
        ///  coefficients, the computed new camera intrinsic matrix, and newImageSize should be passed to
        ///  #initUndistortRectifyMap to produce the maps for #remap .
        /// </remarks>
        public static Mat getOptimalNewCameraMatrix(Mat cameraMatrix, Mat distCoeffs, Size imageSize, double alpha)
        {
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_getOptimalNewCameraMatrix_13(cameraMatrix._nativeObj, distCoeffs._nativeObj, imageSize.width, imageSize.height, alpha)));

        }

        //
        // C++:  void cv::undistortPoints(vector_Point2f src, vector_Point2f& dst, Mat cameraMatrix, Mat distCoeffs, Mat R = Mat(), Mat P = Mat(), TermCriteria criteria = TermCriteria(TermCriteria::MAX_ITER, 5, 0.01))
        //

        /// <summary>
        ///  Computes the ideal point coordinates from the observed point coordinates.
        /// </summary>
        /// <remarks>
        ///  The function is similar to #undistort and #initUndistortRectifyMap but it operates on a
        ///  sparse set of points instead of a raster image. Also the function performs a reverse transformation
        ///  to  #projectPoints. In case of a 3D object, it does not reconstruct its 3D coordinates, but for a
        ///  planar object, it does, up to a translation vector, if the proper R is specified.
        /// 
        ///  For each observed point coordinate \f$(u, v)\f$ the function computes:
        ///  \f[
        ///  \begin{array}{l}
        ///  x^{"}  \leftarrow (u - c_x)/f_x  \\
        ///  y^{"}  \leftarrow (v - c_y)/f_y  \\
        ///  (x',y') = undistort(x^{"},y^{"}, \texttt{distCoeffs}) \\
        ///  {[X\,Y\,W]} ^T  \leftarrow R*[x' \, y' \, 1]^T  \\
        ///  x  \leftarrow X/W  \\
        ///  y  \leftarrow Y/W  \\
        ///  \text{only performed if P is specified:} \\
        ///  u'  \leftarrow x {f'}_x + {c'}_x  \\
        ///  v'  \leftarrow y {f'}_y + {c'}_y
        ///  \end{array}
        ///  \f]
        /// 
        ///  where *undistort* is an approximate iterative algorithm that estimates the normalized original
        ///  point coordinates out of the normalized distorted point coordinates ("normalized" means that the
        ///  coordinates do not depend on the camera matrix).
        /// 
        ///  The function can be used for both a stereo camera head or a monocular camera (when R is empty).
        /// 
        ///  @note By default the function runs exactly 5 iterations and does not check convergence: the
        ///  error is computed only when TermCriteria::EPS is set, so the 0.01 in the default criteria is not
        ///  used. With strong distortion this leaves a visible error towards the image corners. To iterate
        ///  until convergence, pass for example `TermCriteria(TermCriteria::COUNT + TermCriteria::EPS, 20, 1e-6)`.
        ///  #fisheye::undistortPoints uses `TermCriteria(TermCriteria::MAX_ITER + TermCriteria::EPS, 10, 1e-8)`
        ///  by default; note that its epsilon is a threshold on the angle \f$ \theta \f$ (radians), not a pixel
        ///  reprojection error like this function's, so the two numbers are not directly comparable.
        /// 
        ///  @note **Coordinate Systems:**
        ///  - **Input (`src`)**: Points are expected in **pixel coordinates** of the distorted image, i.e.,
        ///    coordinates \f$(u, v)\f$ measured in pixels from the top-left corner of the image.
        ///  - **Output (`dst`)**: The coordinate system of output points depends on parameter `P`:
        ///    - If `P` is provided (not empty): Output points are in **pixel coordinates** of the rectified/undistorted image plane, using the camera matrix `P`.
        ///    - If `P` is empty or identity: Output points are in **normalized camera coordinates** (also called "normalized image coordinates"),
        ///      which are dimensionless coordinates \f$(x, y)\f$ in the camera's focal plane, related to pixel coordinates by:
        ///      \f$x = (u - c_x) / f_x\f$ and \f$y = (v - c_y) / f_y\f$. These normalized coordinates are independent of the camera's intrinsic parameters and are useful for 3D reconstruction or epipolar geometry.
        /// </remarks>
        /// <param name="src">
        /// Observed point coordinates in **pixel coordinates** of the distorted image, 2xN/Nx2 1-channel or 1xN/Nx1 2-channel (CV_32FC2 or CV_64FC2) (or
        ///  vector&lt;Point2f&gt; ).
        /// </param>
        /// <param name="dst">
        /// Output ideal point coordinates (1xN/Nx1 2-channel or vector&lt;Point2f&gt; ) after undistortion and reverse perspective
        ///  transformation. If matrix P is identity or omitted, dst will contain normalized point coordinates.
        /// </param>
        /// <param name="cameraMatrix">
        /// Camera matrix \f$\vecthreethree{f_x}{0}{c_x}{0}{f_y}{c_y}{0}{0}{1}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients
        ///  \f$(k_1, k_2, p_1, p_2[, k_3[, k_4, k_5, k_6[, s_1, s_2, s_3, s_4[, \tau_x, \tau_y]]]])\f$
        ///  of 4, 5, 8, 12 or 14 elements. If the vector is NULL/empty, the zero distortion coefficients are assumed.
        /// </param>
        /// <param name="R">
        /// Rectification transformation in the object space (3x3 matrix). R1 or R2 computed by
        ///  #stereoRectify can be passed here. If the matrix is empty, the identity transformation is used.
        /// </param>
        /// <param name="P">
        /// New camera matrix (3x3) or new projection matrix (3x4) \f$\begin{bmatrix} {f'}_x & 0 & {c'}_x & t_x \\ 0 & {f'}_y & {c'}_y & t_y \\ 0 & 0 & 1 & t_z \end{bmatrix}\f$. P1 or P2 computed by
        ///  #stereoRectify can be passed here. If the matrix is empty, the identity new camera matrix is used and output will be in normalized coordinates.
        /// </param>
        /// <param name="criteria">
        /// Termination criteria for the iterative point undistortion algorithm. The default runs a
        ///  fixed 5 iterations, see the note above. Keep TermCriteria::COUNT in the type when using
        ///  TermCriteria::EPS: with EPS alone there is no iteration limit.
        /// </param>
        public static void undistortPoints(MatOfPoint2f src, MatOfPoint2f dst, Mat cameraMatrix, Mat distCoeffs, Mat R, Mat P, TermCriteria criteria)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            P?.ThrowIfDisposed();
            Mat src_mat = src;
            Mat dst_mat = dst;
            geometry_Geometry_undistortPoints_10(src_mat._nativeObj, dst_mat._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, R._nativeObj, P._nativeObj, criteria.type, criteria.maxCount, criteria.epsilon);

        }

        /// <summary>
        ///  Computes the ideal point coordinates from the observed point coordinates.
        /// </summary>
        /// <remarks>
        ///  The function is similar to #undistort and #initUndistortRectifyMap but it operates on a
        ///  sparse set of points instead of a raster image. Also the function performs a reverse transformation
        ///  to  #projectPoints. In case of a 3D object, it does not reconstruct its 3D coordinates, but for a
        ///  planar object, it does, up to a translation vector, if the proper R is specified.
        /// 
        ///  For each observed point coordinate \f$(u, v)\f$ the function computes:
        ///  \f[
        ///  \begin{array}{l}
        ///  x^{"}  \leftarrow (u - c_x)/f_x  \\
        ///  y^{"}  \leftarrow (v - c_y)/f_y  \\
        ///  (x',y') = undistort(x^{"},y^{"}, \texttt{distCoeffs}) \\
        ///  {[X\,Y\,W]} ^T  \leftarrow R*[x' \, y' \, 1]^T  \\
        ///  x  \leftarrow X/W  \\
        ///  y  \leftarrow Y/W  \\
        ///  \text{only performed if P is specified:} \\
        ///  u'  \leftarrow x {f'}_x + {c'}_x  \\
        ///  v'  \leftarrow y {f'}_y + {c'}_y
        ///  \end{array}
        ///  \f]
        /// 
        ///  where *undistort* is an approximate iterative algorithm that estimates the normalized original
        ///  point coordinates out of the normalized distorted point coordinates ("normalized" means that the
        ///  coordinates do not depend on the camera matrix).
        /// 
        ///  The function can be used for both a stereo camera head or a monocular camera (when R is empty).
        /// 
        ///  @note By default the function runs exactly 5 iterations and does not check convergence: the
        ///  error is computed only when TermCriteria::EPS is set, so the 0.01 in the default criteria is not
        ///  used. With strong distortion this leaves a visible error towards the image corners. To iterate
        ///  until convergence, pass for example `TermCriteria(TermCriteria::COUNT + TermCriteria::EPS, 20, 1e-6)`.
        ///  #fisheye::undistortPoints uses `TermCriteria(TermCriteria::MAX_ITER + TermCriteria::EPS, 10, 1e-8)`
        ///  by default; note that its epsilon is a threshold on the angle \f$ \theta \f$ (radians), not a pixel
        ///  reprojection error like this function's, so the two numbers are not directly comparable.
        /// 
        ///  @note **Coordinate Systems:**
        ///  - **Input (`src`)**: Points are expected in **pixel coordinates** of the distorted image, i.e.,
        ///    coordinates \f$(u, v)\f$ measured in pixels from the top-left corner of the image.
        ///  - **Output (`dst`)**: The coordinate system of output points depends on parameter `P`:
        ///    - If `P` is provided (not empty): Output points are in **pixel coordinates** of the rectified/undistorted image plane, using the camera matrix `P`.
        ///    - If `P` is empty or identity: Output points are in **normalized camera coordinates** (also called "normalized image coordinates"),
        ///      which are dimensionless coordinates \f$(x, y)\f$ in the camera's focal plane, related to pixel coordinates by:
        ///      \f$x = (u - c_x) / f_x\f$ and \f$y = (v - c_y) / f_y\f$. These normalized coordinates are independent of the camera's intrinsic parameters and are useful for 3D reconstruction or epipolar geometry.
        /// </remarks>
        /// <param name="src">
        /// Observed point coordinates in **pixel coordinates** of the distorted image, 2xN/Nx2 1-channel or 1xN/Nx1 2-channel (CV_32FC2 or CV_64FC2) (or
        ///  vector&lt;Point2f&gt; ).
        /// </param>
        /// <param name="dst">
        /// Output ideal point coordinates (1xN/Nx1 2-channel or vector&lt;Point2f&gt; ) after undistortion and reverse perspective
        ///  transformation. If matrix P is identity or omitted, dst will contain normalized point coordinates.
        /// </param>
        /// <param name="cameraMatrix">
        /// Camera matrix \f$\vecthreethree{f_x}{0}{c_x}{0}{f_y}{c_y}{0}{0}{1}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients
        ///  \f$(k_1, k_2, p_1, p_2[, k_3[, k_4, k_5, k_6[, s_1, s_2, s_3, s_4[, \tau_x, \tau_y]]]])\f$
        ///  of 4, 5, 8, 12 or 14 elements. If the vector is NULL/empty, the zero distortion coefficients are assumed.
        /// </param>
        /// <param name="R">
        /// Rectification transformation in the object space (3x3 matrix). R1 or R2 computed by
        ///  #stereoRectify can be passed here. If the matrix is empty, the identity transformation is used.
        /// </param>
        /// <param name="P">
        /// New camera matrix (3x3) or new projection matrix (3x4) \f$\begin{bmatrix} {f'}_x & 0 & {c'}_x & t_x \\ 0 & {f'}_y & {c'}_y & t_y \\ 0 & 0 & 1 & t_z \end{bmatrix}\f$. P1 or P2 computed by
        ///  #stereoRectify can be passed here. If the matrix is empty, the identity new camera matrix is used and output will be in normalized coordinates.
        /// </param>
        /// <param name="criteria">
        /// Termination criteria for the iterative point undistortion algorithm. The default runs a
        ///  fixed 5 iterations, see the note above. Keep TermCriteria::COUNT in the type when using
        ///  TermCriteria::EPS: with EPS alone there is no iteration limit.
        /// </param>
        public static void undistortPoints(MatOfPoint2f src, MatOfPoint2f dst, Mat cameraMatrix, Mat distCoeffs, Mat R, Mat P)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            P?.ThrowIfDisposed();
            Mat src_mat = src;
            Mat dst_mat = dst;
            geometry_Geometry_undistortPoints_11(src_mat._nativeObj, dst_mat._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, R._nativeObj, P._nativeObj);

        }

        /// <summary>
        ///  Computes the ideal point coordinates from the observed point coordinates.
        /// </summary>
        /// <remarks>
        ///  The function is similar to #undistort and #initUndistortRectifyMap but it operates on a
        ///  sparse set of points instead of a raster image. Also the function performs a reverse transformation
        ///  to  #projectPoints. In case of a 3D object, it does not reconstruct its 3D coordinates, but for a
        ///  planar object, it does, up to a translation vector, if the proper R is specified.
        /// 
        ///  For each observed point coordinate \f$(u, v)\f$ the function computes:
        ///  \f[
        ///  \begin{array}{l}
        ///  x^{"}  \leftarrow (u - c_x)/f_x  \\
        ///  y^{"}  \leftarrow (v - c_y)/f_y  \\
        ///  (x',y') = undistort(x^{"},y^{"}, \texttt{distCoeffs}) \\
        ///  {[X\,Y\,W]} ^T  \leftarrow R*[x' \, y' \, 1]^T  \\
        ///  x  \leftarrow X/W  \\
        ///  y  \leftarrow Y/W  \\
        ///  \text{only performed if P is specified:} \\
        ///  u'  \leftarrow x {f'}_x + {c'}_x  \\
        ///  v'  \leftarrow y {f'}_y + {c'}_y
        ///  \end{array}
        ///  \f]
        /// 
        ///  where *undistort* is an approximate iterative algorithm that estimates the normalized original
        ///  point coordinates out of the normalized distorted point coordinates ("normalized" means that the
        ///  coordinates do not depend on the camera matrix).
        /// 
        ///  The function can be used for both a stereo camera head or a monocular camera (when R is empty).
        /// 
        ///  @note By default the function runs exactly 5 iterations and does not check convergence: the
        ///  error is computed only when TermCriteria::EPS is set, so the 0.01 in the default criteria is not
        ///  used. With strong distortion this leaves a visible error towards the image corners. To iterate
        ///  until convergence, pass for example `TermCriteria(TermCriteria::COUNT + TermCriteria::EPS, 20, 1e-6)`.
        ///  #fisheye::undistortPoints uses `TermCriteria(TermCriteria::MAX_ITER + TermCriteria::EPS, 10, 1e-8)`
        ///  by default; note that its epsilon is a threshold on the angle \f$ \theta \f$ (radians), not a pixel
        ///  reprojection error like this function's, so the two numbers are not directly comparable.
        /// 
        ///  @note **Coordinate Systems:**
        ///  - **Input (`src`)**: Points are expected in **pixel coordinates** of the distorted image, i.e.,
        ///    coordinates \f$(u, v)\f$ measured in pixels from the top-left corner of the image.
        ///  - **Output (`dst`)**: The coordinate system of output points depends on parameter `P`:
        ///    - If `P` is provided (not empty): Output points are in **pixel coordinates** of the rectified/undistorted image plane, using the camera matrix `P`.
        ///    - If `P` is empty or identity: Output points are in **normalized camera coordinates** (also called "normalized image coordinates"),
        ///      which are dimensionless coordinates \f$(x, y)\f$ in the camera's focal plane, related to pixel coordinates by:
        ///      \f$x = (u - c_x) / f_x\f$ and \f$y = (v - c_y) / f_y\f$. These normalized coordinates are independent of the camera's intrinsic parameters and are useful for 3D reconstruction or epipolar geometry.
        /// </remarks>
        /// <param name="src">
        /// Observed point coordinates in **pixel coordinates** of the distorted image, 2xN/Nx2 1-channel or 1xN/Nx1 2-channel (CV_32FC2 or CV_64FC2) (or
        ///  vector&lt;Point2f&gt; ).
        /// </param>
        /// <param name="dst">
        /// Output ideal point coordinates (1xN/Nx1 2-channel or vector&lt;Point2f&gt; ) after undistortion and reverse perspective
        ///  transformation. If matrix P is identity or omitted, dst will contain normalized point coordinates.
        /// </param>
        /// <param name="cameraMatrix">
        /// Camera matrix \f$\vecthreethree{f_x}{0}{c_x}{0}{f_y}{c_y}{0}{0}{1}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients
        ///  \f$(k_1, k_2, p_1, p_2[, k_3[, k_4, k_5, k_6[, s_1, s_2, s_3, s_4[, \tau_x, \tau_y]]]])\f$
        ///  of 4, 5, 8, 12 or 14 elements. If the vector is NULL/empty, the zero distortion coefficients are assumed.
        /// </param>
        /// <param name="R">
        /// Rectification transformation in the object space (3x3 matrix). R1 or R2 computed by
        ///  #stereoRectify can be passed here. If the matrix is empty, the identity transformation is used.
        /// </param>
        /// <param name="P">
        /// New camera matrix (3x3) or new projection matrix (3x4) \f$\begin{bmatrix} {f'}_x & 0 & {c'}_x & t_x \\ 0 & {f'}_y & {c'}_y & t_y \\ 0 & 0 & 1 & t_z \end{bmatrix}\f$. P1 or P2 computed by
        ///  #stereoRectify can be passed here. If the matrix is empty, the identity new camera matrix is used and output will be in normalized coordinates.
        /// </param>
        /// <param name="criteria">
        /// Termination criteria for the iterative point undistortion algorithm. The default runs a
        ///  fixed 5 iterations, see the note above. Keep TermCriteria::COUNT in the type when using
        ///  TermCriteria::EPS: with EPS alone there is no iteration limit.
        /// </param>
        public static void undistortPoints(MatOfPoint2f src, MatOfPoint2f dst, Mat cameraMatrix, Mat distCoeffs, Mat R)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            Mat src_mat = src;
            Mat dst_mat = dst;
            geometry_Geometry_undistortPoints_12(src_mat._nativeObj, dst_mat._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, R._nativeObj);

        }

        /// <summary>
        ///  Computes the ideal point coordinates from the observed point coordinates.
        /// </summary>
        /// <remarks>
        ///  The function is similar to #undistort and #initUndistortRectifyMap but it operates on a
        ///  sparse set of points instead of a raster image. Also the function performs a reverse transformation
        ///  to  #projectPoints. In case of a 3D object, it does not reconstruct its 3D coordinates, but for a
        ///  planar object, it does, up to a translation vector, if the proper R is specified.
        /// 
        ///  For each observed point coordinate \f$(u, v)\f$ the function computes:
        ///  \f[
        ///  \begin{array}{l}
        ///  x^{"}  \leftarrow (u - c_x)/f_x  \\
        ///  y^{"}  \leftarrow (v - c_y)/f_y  \\
        ///  (x',y') = undistort(x^{"},y^{"}, \texttt{distCoeffs}) \\
        ///  {[X\,Y\,W]} ^T  \leftarrow R*[x' \, y' \, 1]^T  \\
        ///  x  \leftarrow X/W  \\
        ///  y  \leftarrow Y/W  \\
        ///  \text{only performed if P is specified:} \\
        ///  u'  \leftarrow x {f'}_x + {c'}_x  \\
        ///  v'  \leftarrow y {f'}_y + {c'}_y
        ///  \end{array}
        ///  \f]
        /// 
        ///  where *undistort* is an approximate iterative algorithm that estimates the normalized original
        ///  point coordinates out of the normalized distorted point coordinates ("normalized" means that the
        ///  coordinates do not depend on the camera matrix).
        /// 
        ///  The function can be used for both a stereo camera head or a monocular camera (when R is empty).
        /// 
        ///  @note By default the function runs exactly 5 iterations and does not check convergence: the
        ///  error is computed only when TermCriteria::EPS is set, so the 0.01 in the default criteria is not
        ///  used. With strong distortion this leaves a visible error towards the image corners. To iterate
        ///  until convergence, pass for example `TermCriteria(TermCriteria::COUNT + TermCriteria::EPS, 20, 1e-6)`.
        ///  #fisheye::undistortPoints uses `TermCriteria(TermCriteria::MAX_ITER + TermCriteria::EPS, 10, 1e-8)`
        ///  by default; note that its epsilon is a threshold on the angle \f$ \theta \f$ (radians), not a pixel
        ///  reprojection error like this function's, so the two numbers are not directly comparable.
        /// 
        ///  @note **Coordinate Systems:**
        ///  - **Input (`src`)**: Points are expected in **pixel coordinates** of the distorted image, i.e.,
        ///    coordinates \f$(u, v)\f$ measured in pixels from the top-left corner of the image.
        ///  - **Output (`dst`)**: The coordinate system of output points depends on parameter `P`:
        ///    - If `P` is provided (not empty): Output points are in **pixel coordinates** of the rectified/undistorted image plane, using the camera matrix `P`.
        ///    - If `P` is empty or identity: Output points are in **normalized camera coordinates** (also called "normalized image coordinates"),
        ///      which are dimensionless coordinates \f$(x, y)\f$ in the camera's focal plane, related to pixel coordinates by:
        ///      \f$x = (u - c_x) / f_x\f$ and \f$y = (v - c_y) / f_y\f$. These normalized coordinates are independent of the camera's intrinsic parameters and are useful for 3D reconstruction or epipolar geometry.
        /// </remarks>
        /// <param name="src">
        /// Observed point coordinates in **pixel coordinates** of the distorted image, 2xN/Nx2 1-channel or 1xN/Nx1 2-channel (CV_32FC2 or CV_64FC2) (or
        ///  vector&lt;Point2f&gt; ).
        /// </param>
        /// <param name="dst">
        /// Output ideal point coordinates (1xN/Nx1 2-channel or vector&lt;Point2f&gt; ) after undistortion and reverse perspective
        ///  transformation. If matrix P is identity or omitted, dst will contain normalized point coordinates.
        /// </param>
        /// <param name="cameraMatrix">
        /// Camera matrix \f$\vecthreethree{f_x}{0}{c_x}{0}{f_y}{c_y}{0}{0}{1}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients
        ///  \f$(k_1, k_2, p_1, p_2[, k_3[, k_4, k_5, k_6[, s_1, s_2, s_3, s_4[, \tau_x, \tau_y]]]])\f$
        ///  of 4, 5, 8, 12 or 14 elements. If the vector is NULL/empty, the zero distortion coefficients are assumed.
        /// </param>
        /// <param name="R">
        /// Rectification transformation in the object space (3x3 matrix). R1 or R2 computed by
        ///  #stereoRectify can be passed here. If the matrix is empty, the identity transformation is used.
        /// </param>
        /// <param name="P">
        /// New camera matrix (3x3) or new projection matrix (3x4) \f$\begin{bmatrix} {f'}_x & 0 & {c'}_x & t_x \\ 0 & {f'}_y & {c'}_y & t_y \\ 0 & 0 & 1 & t_z \end{bmatrix}\f$. P1 or P2 computed by
        ///  #stereoRectify can be passed here. If the matrix is empty, the identity new camera matrix is used and output will be in normalized coordinates.
        /// </param>
        /// <param name="criteria">
        /// Termination criteria for the iterative point undistortion algorithm. The default runs a
        ///  fixed 5 iterations, see the note above. Keep TermCriteria::COUNT in the type when using
        ///  TermCriteria::EPS: with EPS alone there is no iteration limit.
        /// </param>
        public static void undistortPoints(MatOfPoint2f src, MatOfPoint2f dst, Mat cameraMatrix, Mat distCoeffs)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            Mat src_mat = src;
            Mat dst_mat = dst;
            geometry_Geometry_undistortPoints_13(src_mat._nativeObj, dst_mat._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj);

        }

        //
        // C++:  void cv::undistortImagePoints(Mat src, Mat& dst, Mat cameraMatrix, Mat distCoeffs, TermCriteria criteria = TermCriteria(TermCriteria::MAX_ITER, 5, 0.01))
        //

        /// <summary>
        ///  Compute undistorted image points position
        /// </summary>
        /// <param name="src">
        /// Observed points position, 2xN/Nx2 1-channel or 1xN/Nx1 2-channel (CV_32FC2 or CV_64FC2) (or vector&lt;Point2f&gt; ).
        /// </param>
        /// <param name="dst">
        /// Output undistorted points position (1xN/Nx1 2-channel or vector&lt;Point2f&gt; ).
        /// </param>
        /// <param name="cameraMatrix">
        /// Camera matrix \f$\vecthreethree{f_x}{0}{c_x}{0}{f_y}{c_y}{0}{0}{1}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Distortion coefficients
        /// </param>
        /// <param name="criteria">
        /// Termination criteria for the iterative undistortion, as in #undistortPoints.
        ///     The default runs a fixed 5 iterations and ignores epsilon.
        /// </param>
        public static void undistortImagePoints(Mat src, Mat dst, Mat cameraMatrix, Mat distCoeffs, TermCriteria criteria)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();

            geometry_Geometry_undistortImagePoints_10(src._nativeObj, dst._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, criteria.type, criteria.maxCount, criteria.epsilon);

        }

        /// <summary>
        ///  Compute undistorted image points position
        /// </summary>
        /// <param name="src">
        /// Observed points position, 2xN/Nx2 1-channel or 1xN/Nx1 2-channel (CV_32FC2 or CV_64FC2) (or vector&lt;Point2f&gt; ).
        /// </param>
        /// <param name="dst">
        /// Output undistorted points position (1xN/Nx1 2-channel or vector&lt;Point2f&gt; ).
        /// </param>
        /// <param name="cameraMatrix">
        /// Camera matrix \f$\vecthreethree{f_x}{0}{c_x}{0}{f_y}{c_y}{0}{0}{1}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Distortion coefficients
        /// </param>
        /// <param name="criteria">
        /// Termination criteria for the iterative undistortion, as in #undistortPoints.
        ///     The default runs a fixed 5 iterations and ignores epsilon.
        /// </param>
        public static void undistortImagePoints(Mat src, Mat dst, Mat cameraMatrix, Mat distCoeffs)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();

            geometry_Geometry_undistortImagePoints_11(src._nativeObj, dst._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj);

        }

        //
        // C++:  void cv::fisheye::projectPoints(Mat objectPoints, Mat& imagePoints, Mat rvec, Mat tvec, Mat K, Mat D, double alpha = 0, Mat& jacobian = Mat())
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static void fisheye_projectPoints(Mat objectPoints, Mat imagePoints, Mat rvec, Mat tvec, Mat K, Mat D, double alpha, Mat jacobian)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();
            K?.ThrowIfDisposed();
            D?.ThrowIfDisposed();
            jacobian?.ThrowIfDisposed();

            geometry_Geometry_fisheye_1projectPoints_10(objectPoints._nativeObj, imagePoints._nativeObj, rvec._nativeObj, tvec._nativeObj, K._nativeObj, D._nativeObj, alpha, jacobian._nativeObj);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static void fisheye_projectPoints(Mat objectPoints, Mat imagePoints, Mat rvec, Mat tvec, Mat K, Mat D, double alpha)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();
            K?.ThrowIfDisposed();
            D?.ThrowIfDisposed();

            geometry_Geometry_fisheye_1projectPoints_11(objectPoints._nativeObj, imagePoints._nativeObj, rvec._nativeObj, tvec._nativeObj, K._nativeObj, D._nativeObj, alpha);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static void fisheye_projectPoints(Mat objectPoints, Mat imagePoints, Mat rvec, Mat tvec, Mat K, Mat D)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();
            K?.ThrowIfDisposed();
            D?.ThrowIfDisposed();

            geometry_Geometry_fisheye_1projectPoints_12(objectPoints._nativeObj, imagePoints._nativeObj, rvec._nativeObj, tvec._nativeObj, K._nativeObj, D._nativeObj);

        }

        //
        // C++:  void cv::fisheye::distortPoints(Mat undistorted, Mat& distorted, Mat K, Mat D, double alpha = 0)
        //

        /// <summary>
        ///  Distorts 2D points using fisheye model.
        /// </summary>
        /// <param name="undistorted">
        /// Array of object points, 1xN/Nx1 2-channel (or vector&lt;Point2f&gt; ), where N is
        ///  the number of points in the view.
        /// </param>
        /// <param name="K">
        /// Camera intrinsic matrix \f$cameramatrix{K}\f$.
        /// </param>
        /// <param name="D">
        /// Input vector of distortion coefficients \f$\distcoeffsfisheye\f$.
        /// </param>
        /// <param name="alpha">
        /// The skew coefficient.
        /// </param>
        /// <param name="distorted">
        /// Output array of image points, 1xN/Nx1 2-channel, or vector&lt;Point2f&gt; .
        /// </param>
        /// <remarks>
        ///  Note that the function assumes the camera intrinsic matrix of the undistorted points to be identity.
        ///  This means if you want to distort image points you have to multiply them with \f$K^{-1}\f$ or
        ///  use another function overload.
        /// </remarks>
        public static void fisheye_distortPoints(Mat undistorted, Mat distorted, Mat K, Mat D, double alpha)
        {
            undistorted?.ThrowIfDisposed();
            distorted?.ThrowIfDisposed();
            K?.ThrowIfDisposed();
            D?.ThrowIfDisposed();

            geometry_Geometry_fisheye_1distortPoints_10(undistorted._nativeObj, distorted._nativeObj, K._nativeObj, D._nativeObj, alpha);

        }

        /// <summary>
        ///  Distorts 2D points using fisheye model.
        /// </summary>
        /// <param name="undistorted">
        /// Array of object points, 1xN/Nx1 2-channel (or vector&lt;Point2f&gt; ), where N is
        ///  the number of points in the view.
        /// </param>
        /// <param name="K">
        /// Camera intrinsic matrix \f$cameramatrix{K}\f$.
        /// </param>
        /// <param name="D">
        /// Input vector of distortion coefficients \f$\distcoeffsfisheye\f$.
        /// </param>
        /// <param name="alpha">
        /// The skew coefficient.
        /// </param>
        /// <param name="distorted">
        /// Output array of image points, 1xN/Nx1 2-channel, or vector&lt;Point2f&gt; .
        /// </param>
        /// <remarks>
        ///  Note that the function assumes the camera intrinsic matrix of the undistorted points to be identity.
        ///  This means if you want to distort image points you have to multiply them with \f$K^{-1}\f$ or
        ///  use another function overload.
        /// </remarks>
        public static void fisheye_distortPoints(Mat undistorted, Mat distorted, Mat K, Mat D)
        {
            undistorted?.ThrowIfDisposed();
            distorted?.ThrowIfDisposed();
            K?.ThrowIfDisposed();
            D?.ThrowIfDisposed();

            geometry_Geometry_fisheye_1distortPoints_11(undistorted._nativeObj, distorted._nativeObj, K._nativeObj, D._nativeObj);

        }

        //
        // C++:  void cv::fisheye::distortPoints(Mat undistorted, Mat& distorted, Mat Kundistorted, Mat K, Mat D, double alpha = 0)
        //

        /// <remarks>
        ///  @overload
        ///  Overload of distortPoints function to handle cases when undistorted points are got with non-identity
        ///  camera matrix, e.g. output of #estimateNewCameraMatrixForUndistortRectify.
        /// </remarks>
        /// <param name="undistorted">
        /// Array of object points, 1xN/Nx1 2-channel (or vector&lt;Point2f&gt; ), where N is
        ///  the number of points in the view.
        /// </param>
        /// <param name="Kundistorted">
        /// Camera intrinsic matrix used as new camera matrix for undistortion.
        /// </param>
        /// <param name="K">
        /// Camera intrinsic matrix \f$cameramatrix{K}\f$.
        /// </param>
        /// <param name="D">
        /// Input vector of distortion coefficients \f$\distcoeffsfisheye\f$.
        /// </param>
        /// <param name="alpha">
        /// The skew coefficient.
        /// </param>
        /// <param name="distorted">
        /// Output array of image points, 1xN/Nx1 2-channel, or vector&lt;Point2f&gt; .
        ///  @sa estimateNewCameraMatrixForUndistortRectify
        /// </param>
        public static void fisheye_distortPoints(Mat undistorted, Mat distorted, Mat Kundistorted, Mat K, Mat D, double alpha)
        {
            undistorted?.ThrowIfDisposed();
            distorted?.ThrowIfDisposed();
            Kundistorted?.ThrowIfDisposed();
            K?.ThrowIfDisposed();
            D?.ThrowIfDisposed();

            geometry_Geometry_fisheye_1distortPoints_12(undistorted._nativeObj, distorted._nativeObj, Kundistorted._nativeObj, K._nativeObj, D._nativeObj, alpha);

        }

        /// <remarks>
        ///  @overload
        ///  Overload of distortPoints function to handle cases when undistorted points are got with non-identity
        ///  camera matrix, e.g. output of #estimateNewCameraMatrixForUndistortRectify.
        /// </remarks>
        /// <param name="undistorted">
        /// Array of object points, 1xN/Nx1 2-channel (or vector&lt;Point2f&gt; ), where N is
        ///  the number of points in the view.
        /// </param>
        /// <param name="Kundistorted">
        /// Camera intrinsic matrix used as new camera matrix for undistortion.
        /// </param>
        /// <param name="K">
        /// Camera intrinsic matrix \f$cameramatrix{K}\f$.
        /// </param>
        /// <param name="D">
        /// Input vector of distortion coefficients \f$\distcoeffsfisheye\f$.
        /// </param>
        /// <param name="alpha">
        /// The skew coefficient.
        /// </param>
        /// <param name="distorted">
        /// Output array of image points, 1xN/Nx1 2-channel, or vector&lt;Point2f&gt; .
        ///  @sa estimateNewCameraMatrixForUndistortRectify
        /// </param>
        public static void fisheye_distortPoints(Mat undistorted, Mat distorted, Mat Kundistorted, Mat K, Mat D)
        {
            undistorted?.ThrowIfDisposed();
            distorted?.ThrowIfDisposed();
            Kundistorted?.ThrowIfDisposed();
            K?.ThrowIfDisposed();
            D?.ThrowIfDisposed();

            geometry_Geometry_fisheye_1distortPoints_13(undistorted._nativeObj, distorted._nativeObj, Kundistorted._nativeObj, K._nativeObj, D._nativeObj);

        }

        //
        // C++:  void cv::fisheye::undistortPoints(Mat distorted, Mat& undistorted, Mat K, Mat D, Mat R = Mat(), Mat P = Mat(), TermCriteria criteria = TermCriteria(TermCriteria::MAX_ITER + TermCriteria::EPS, 10, 1e-8))
        //

        /// <summary>
        ///  Undistorts 2D points using fisheye camera model
        /// </summary>
        /// <remarks>
        ///  This function performs undistortion for fisheye camera models, which use a different distortion model
        ///  compared to the standard pinhole camera model used by #undistortPoints. The fisheye model is suitable
        ///  for wide-angle cameras.
        /// 
        ///  The function transforms points from the distorted fisheye image to undistorted coordinates, optionally
        ///  applying a rectification transformation (R) and projecting to a new image plane (P).
        /// 
        ///  @note **Coordinate Systems:**
        ///  - **Input (`distorted`)**: Points are expected in **pixel coordinates** of the distorted fisheye image,
        ///      i.e., coordinates measured in pixels from the top-left corner of the image.
        ///  - **Output (`undistorted`)**: The coordinate system depends on parameter `P`:
        ///      - If `P` is provided (not empty): Output points are in **pixel coordinates** of the rectified/undistorted
        ///      image plane, using the camera matrix `P`.
        ///      - If `P` is empty or identity: Output points are in **normalized camera coordinates** (normalized image coordinates),
        ///      which are dimensionless coordinates in the camera's focal plane, independent of intrinsic parameters.
        /// 
        ///  @note **Fisheye vs. Standard Model:**
        ///  Use this function (#cv::fisheye::undistortPoints) for fisheye cameras (wide-angle lenses).
        ///  For standard pinhole cameras, use #undistortPoints instead. The fisheye model uses a different distortion
        ///  parameterization (4 coefficients) compared to the standard model (4-14 coefficients).
        /// </remarks>
        /// <param name="distorted">
        /// Array of distorted point coordinates in **pixel coordinates** of the fisheye image,
        ///  1xN/Nx1 2-channel (or vector&lt;Point2f&gt; ), where N is the number of points in the view.
        /// </param>
        /// <param name="K">
        /// Camera intrinsic matrix \f$\cameramatrix{K}\f$ of the fisheye camera.
        /// </param>
        /// <param name="D">
        /// Input vector of fisheye distortion coefficients \f$\distcoeffsfisheye\f$ (must contain exactly 4 coefficients).
        /// </param>
        /// <param name="R">
        /// Rectification transformation in the object space: 3x3 1-channel, or vector: 3x1/1x3
        ///  1-channel or 1x1 3-channel. If empty, the identity transformation is used.
        /// </param>
        /// <param name="P">
        /// New camera intrinsic matrix (3x3) or new projection matrix (3x4). If empty or identity,
        ///  output will be in normalized camera coordinates.
        /// </param>
        /// <param name="criteria">
        /// Termination criteria for the iterative undistortion algorithm.
        /// </param>
        /// <param name="undistorted">
        /// Output array of undistorted image points, 1xN/Nx1 2-channel, or vector&lt;Point2f&gt; .
        ///  The coordinate system depends on parameter P (see above).
        /// </param>
        public static void fisheye_undistortPoints(Mat distorted, Mat undistorted, Mat K, Mat D, Mat R, Mat P, TermCriteria criteria)
        {
            distorted?.ThrowIfDisposed();
            undistorted?.ThrowIfDisposed();
            K?.ThrowIfDisposed();
            D?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            P?.ThrowIfDisposed();

            geometry_Geometry_fisheye_1undistortPoints_10(distorted._nativeObj, undistorted._nativeObj, K._nativeObj, D._nativeObj, R._nativeObj, P._nativeObj, criteria.type, criteria.maxCount, criteria.epsilon);

        }

        /// <summary>
        ///  Undistorts 2D points using fisheye camera model
        /// </summary>
        /// <remarks>
        ///  This function performs undistortion for fisheye camera models, which use a different distortion model
        ///  compared to the standard pinhole camera model used by #undistortPoints. The fisheye model is suitable
        ///  for wide-angle cameras.
        /// 
        ///  The function transforms points from the distorted fisheye image to undistorted coordinates, optionally
        ///  applying a rectification transformation (R) and projecting to a new image plane (P).
        /// 
        ///  @note **Coordinate Systems:**
        ///  - **Input (`distorted`)**: Points are expected in **pixel coordinates** of the distorted fisheye image,
        ///      i.e., coordinates measured in pixels from the top-left corner of the image.
        ///  - **Output (`undistorted`)**: The coordinate system depends on parameter `P`:
        ///      - If `P` is provided (not empty): Output points are in **pixel coordinates** of the rectified/undistorted
        ///      image plane, using the camera matrix `P`.
        ///      - If `P` is empty or identity: Output points are in **normalized camera coordinates** (normalized image coordinates),
        ///      which are dimensionless coordinates in the camera's focal plane, independent of intrinsic parameters.
        /// 
        ///  @note **Fisheye vs. Standard Model:**
        ///  Use this function (#cv::fisheye::undistortPoints) for fisheye cameras (wide-angle lenses).
        ///  For standard pinhole cameras, use #undistortPoints instead. The fisheye model uses a different distortion
        ///  parameterization (4 coefficients) compared to the standard model (4-14 coefficients).
        /// </remarks>
        /// <param name="distorted">
        /// Array of distorted point coordinates in **pixel coordinates** of the fisheye image,
        ///  1xN/Nx1 2-channel (or vector&lt;Point2f&gt; ), where N is the number of points in the view.
        /// </param>
        /// <param name="K">
        /// Camera intrinsic matrix \f$\cameramatrix{K}\f$ of the fisheye camera.
        /// </param>
        /// <param name="D">
        /// Input vector of fisheye distortion coefficients \f$\distcoeffsfisheye\f$ (must contain exactly 4 coefficients).
        /// </param>
        /// <param name="R">
        /// Rectification transformation in the object space: 3x3 1-channel, or vector: 3x1/1x3
        ///  1-channel or 1x1 3-channel. If empty, the identity transformation is used.
        /// </param>
        /// <param name="P">
        /// New camera intrinsic matrix (3x3) or new projection matrix (3x4). If empty or identity,
        ///  output will be in normalized camera coordinates.
        /// </param>
        /// <param name="criteria">
        /// Termination criteria for the iterative undistortion algorithm.
        /// </param>
        /// <param name="undistorted">
        /// Output array of undistorted image points, 1xN/Nx1 2-channel, or vector&lt;Point2f&gt; .
        ///  The coordinate system depends on parameter P (see above).
        /// </param>
        public static void fisheye_undistortPoints(Mat distorted, Mat undistorted, Mat K, Mat D, Mat R, Mat P)
        {
            distorted?.ThrowIfDisposed();
            undistorted?.ThrowIfDisposed();
            K?.ThrowIfDisposed();
            D?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            P?.ThrowIfDisposed();

            geometry_Geometry_fisheye_1undistortPoints_11(distorted._nativeObj, undistorted._nativeObj, K._nativeObj, D._nativeObj, R._nativeObj, P._nativeObj);

        }

        /// <summary>
        ///  Undistorts 2D points using fisheye camera model
        /// </summary>
        /// <remarks>
        ///  This function performs undistortion for fisheye camera models, which use a different distortion model
        ///  compared to the standard pinhole camera model used by #undistortPoints. The fisheye model is suitable
        ///  for wide-angle cameras.
        /// 
        ///  The function transforms points from the distorted fisheye image to undistorted coordinates, optionally
        ///  applying a rectification transformation (R) and projecting to a new image plane (P).
        /// 
        ///  @note **Coordinate Systems:**
        ///  - **Input (`distorted`)**: Points are expected in **pixel coordinates** of the distorted fisheye image,
        ///      i.e., coordinates measured in pixels from the top-left corner of the image.
        ///  - **Output (`undistorted`)**: The coordinate system depends on parameter `P`:
        ///      - If `P` is provided (not empty): Output points are in **pixel coordinates** of the rectified/undistorted
        ///      image plane, using the camera matrix `P`.
        ///      - If `P` is empty or identity: Output points are in **normalized camera coordinates** (normalized image coordinates),
        ///      which are dimensionless coordinates in the camera's focal plane, independent of intrinsic parameters.
        /// 
        ///  @note **Fisheye vs. Standard Model:**
        ///  Use this function (#cv::fisheye::undistortPoints) for fisheye cameras (wide-angle lenses).
        ///  For standard pinhole cameras, use #undistortPoints instead. The fisheye model uses a different distortion
        ///  parameterization (4 coefficients) compared to the standard model (4-14 coefficients).
        /// </remarks>
        /// <param name="distorted">
        /// Array of distorted point coordinates in **pixel coordinates** of the fisheye image,
        ///  1xN/Nx1 2-channel (or vector&lt;Point2f&gt; ), where N is the number of points in the view.
        /// </param>
        /// <param name="K">
        /// Camera intrinsic matrix \f$\cameramatrix{K}\f$ of the fisheye camera.
        /// </param>
        /// <param name="D">
        /// Input vector of fisheye distortion coefficients \f$\distcoeffsfisheye\f$ (must contain exactly 4 coefficients).
        /// </param>
        /// <param name="R">
        /// Rectification transformation in the object space: 3x3 1-channel, or vector: 3x1/1x3
        ///  1-channel or 1x1 3-channel. If empty, the identity transformation is used.
        /// </param>
        /// <param name="P">
        /// New camera intrinsic matrix (3x3) or new projection matrix (3x4). If empty or identity,
        ///  output will be in normalized camera coordinates.
        /// </param>
        /// <param name="criteria">
        /// Termination criteria for the iterative undistortion algorithm.
        /// </param>
        /// <param name="undistorted">
        /// Output array of undistorted image points, 1xN/Nx1 2-channel, or vector&lt;Point2f&gt; .
        ///  The coordinate system depends on parameter P (see above).
        /// </param>
        public static void fisheye_undistortPoints(Mat distorted, Mat undistorted, Mat K, Mat D, Mat R)
        {
            distorted?.ThrowIfDisposed();
            undistorted?.ThrowIfDisposed();
            K?.ThrowIfDisposed();
            D?.ThrowIfDisposed();
            R?.ThrowIfDisposed();

            geometry_Geometry_fisheye_1undistortPoints_12(distorted._nativeObj, undistorted._nativeObj, K._nativeObj, D._nativeObj, R._nativeObj);

        }

        /// <summary>
        ///  Undistorts 2D points using fisheye camera model
        /// </summary>
        /// <remarks>
        ///  This function performs undistortion for fisheye camera models, which use a different distortion model
        ///  compared to the standard pinhole camera model used by #undistortPoints. The fisheye model is suitable
        ///  for wide-angle cameras.
        /// 
        ///  The function transforms points from the distorted fisheye image to undistorted coordinates, optionally
        ///  applying a rectification transformation (R) and projecting to a new image plane (P).
        /// 
        ///  @note **Coordinate Systems:**
        ///  - **Input (`distorted`)**: Points are expected in **pixel coordinates** of the distorted fisheye image,
        ///      i.e., coordinates measured in pixels from the top-left corner of the image.
        ///  - **Output (`undistorted`)**: The coordinate system depends on parameter `P`:
        ///      - If `P` is provided (not empty): Output points are in **pixel coordinates** of the rectified/undistorted
        ///      image plane, using the camera matrix `P`.
        ///      - If `P` is empty or identity: Output points are in **normalized camera coordinates** (normalized image coordinates),
        ///      which are dimensionless coordinates in the camera's focal plane, independent of intrinsic parameters.
        /// 
        ///  @note **Fisheye vs. Standard Model:**
        ///  Use this function (#cv::fisheye::undistortPoints) for fisheye cameras (wide-angle lenses).
        ///  For standard pinhole cameras, use #undistortPoints instead. The fisheye model uses a different distortion
        ///  parameterization (4 coefficients) compared to the standard model (4-14 coefficients).
        /// </remarks>
        /// <param name="distorted">
        /// Array of distorted point coordinates in **pixel coordinates** of the fisheye image,
        ///  1xN/Nx1 2-channel (or vector&lt;Point2f&gt; ), where N is the number of points in the view.
        /// </param>
        /// <param name="K">
        /// Camera intrinsic matrix \f$\cameramatrix{K}\f$ of the fisheye camera.
        /// </param>
        /// <param name="D">
        /// Input vector of fisheye distortion coefficients \f$\distcoeffsfisheye\f$ (must contain exactly 4 coefficients).
        /// </param>
        /// <param name="R">
        /// Rectification transformation in the object space: 3x3 1-channel, or vector: 3x1/1x3
        ///  1-channel or 1x1 3-channel. If empty, the identity transformation is used.
        /// </param>
        /// <param name="P">
        /// New camera intrinsic matrix (3x3) or new projection matrix (3x4). If empty or identity,
        ///  output will be in normalized camera coordinates.
        /// </param>
        /// <param name="criteria">
        /// Termination criteria for the iterative undistortion algorithm.
        /// </param>
        /// <param name="undistorted">
        /// Output array of undistorted image points, 1xN/Nx1 2-channel, or vector&lt;Point2f&gt; .
        ///  The coordinate system depends on parameter P (see above).
        /// </param>
        public static void fisheye_undistortPoints(Mat distorted, Mat undistorted, Mat K, Mat D)
        {
            distorted?.ThrowIfDisposed();
            undistorted?.ThrowIfDisposed();
            K?.ThrowIfDisposed();
            D?.ThrowIfDisposed();

            geometry_Geometry_fisheye_1undistortPoints_13(distorted._nativeObj, undistorted._nativeObj, K._nativeObj, D._nativeObj);

        }

        //
        // C++:  void cv::fisheye::estimateNewCameraMatrixForUndistortRectify(Mat K, Mat D, Size image_size, Mat R, Mat& P, double balance = 0.0, Size new_size = Size(), double fov_scale = 1.0)
        //

        /// <summary>
        ///  Estimates new camera intrinsic matrix for undistortion or rectification.
        /// </summary>
        /// <param name="K">
        /// Camera intrinsic matrix \f$cameramatrix{K}\f$.
        /// </param>
        /// <param name="image_size">
        /// Size of the image
        /// </param>
        /// <param name="D">
        /// Input vector of distortion coefficients \f$\distcoeffsfisheye\f$.
        /// </param>
        /// <param name="R">
        /// Rectification transformation in the object space: 3x3 1-channel, or vector: 3x1/1x3
        ///  1-channel or 1x1 3-channel
        /// </param>
        /// <param name="P">
        /// New camera intrinsic matrix (3x3) or new projection matrix (3x4)
        /// </param>
        /// <param name="balance">
        /// Sets the new focal length in range between the min focal length and the max focal
        ///  length. Balance is in range of [0, 1].
        /// </param>
        /// <param name="new_size">
        /// the new size
        /// </param>
        /// <param name="fov_scale">
        /// Divisor for new focal length.
        /// </param>
        public static void fisheye_estimateNewCameraMatrixForUndistortRectify(Mat K, Mat D, Size image_size, Mat R, Mat P, double balance, Size new_size, double fov_scale)
        {
            K?.ThrowIfDisposed();
            D?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            P?.ThrowIfDisposed();

            geometry_Geometry_fisheye_1estimateNewCameraMatrixForUndistortRectify_10(K._nativeObj, D._nativeObj, image_size.width, image_size.height, R._nativeObj, P._nativeObj, balance, new_size.width, new_size.height, fov_scale);

        }

        /// <summary>
        ///  Estimates new camera intrinsic matrix for undistortion or rectification.
        /// </summary>
        /// <param name="K">
        /// Camera intrinsic matrix \f$cameramatrix{K}\f$.
        /// </param>
        /// <param name="image_size">
        /// Size of the image
        /// </param>
        /// <param name="D">
        /// Input vector of distortion coefficients \f$\distcoeffsfisheye\f$.
        /// </param>
        /// <param name="R">
        /// Rectification transformation in the object space: 3x3 1-channel, or vector: 3x1/1x3
        ///  1-channel or 1x1 3-channel
        /// </param>
        /// <param name="P">
        /// New camera intrinsic matrix (3x3) or new projection matrix (3x4)
        /// </param>
        /// <param name="balance">
        /// Sets the new focal length in range between the min focal length and the max focal
        ///  length. Balance is in range of [0, 1].
        /// </param>
        /// <param name="new_size">
        /// the new size
        /// </param>
        /// <param name="fov_scale">
        /// Divisor for new focal length.
        /// </param>
        public static void fisheye_estimateNewCameraMatrixForUndistortRectify(Mat K, Mat D, Size image_size, Mat R, Mat P, double balance, Size new_size)
        {
            K?.ThrowIfDisposed();
            D?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            P?.ThrowIfDisposed();

            geometry_Geometry_fisheye_1estimateNewCameraMatrixForUndistortRectify_11(K._nativeObj, D._nativeObj, image_size.width, image_size.height, R._nativeObj, P._nativeObj, balance, new_size.width, new_size.height);

        }

        /// <summary>
        ///  Estimates new camera intrinsic matrix for undistortion or rectification.
        /// </summary>
        /// <param name="K">
        /// Camera intrinsic matrix \f$cameramatrix{K}\f$.
        /// </param>
        /// <param name="image_size">
        /// Size of the image
        /// </param>
        /// <param name="D">
        /// Input vector of distortion coefficients \f$\distcoeffsfisheye\f$.
        /// </param>
        /// <param name="R">
        /// Rectification transformation in the object space: 3x3 1-channel, or vector: 3x1/1x3
        ///  1-channel or 1x1 3-channel
        /// </param>
        /// <param name="P">
        /// New camera intrinsic matrix (3x3) or new projection matrix (3x4)
        /// </param>
        /// <param name="balance">
        /// Sets the new focal length in range between the min focal length and the max focal
        ///  length. Balance is in range of [0, 1].
        /// </param>
        /// <param name="new_size">
        /// the new size
        /// </param>
        /// <param name="fov_scale">
        /// Divisor for new focal length.
        /// </param>
        public static void fisheye_estimateNewCameraMatrixForUndistortRectify(Mat K, Mat D, Size image_size, Mat R, Mat P, double balance)
        {
            K?.ThrowIfDisposed();
            D?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            P?.ThrowIfDisposed();

            geometry_Geometry_fisheye_1estimateNewCameraMatrixForUndistortRectify_12(K._nativeObj, D._nativeObj, image_size.width, image_size.height, R._nativeObj, P._nativeObj, balance);

        }

        /// <summary>
        ///  Estimates new camera intrinsic matrix for undistortion or rectification.
        /// </summary>
        /// <param name="K">
        /// Camera intrinsic matrix \f$cameramatrix{K}\f$.
        /// </param>
        /// <param name="image_size">
        /// Size of the image
        /// </param>
        /// <param name="D">
        /// Input vector of distortion coefficients \f$\distcoeffsfisheye\f$.
        /// </param>
        /// <param name="R">
        /// Rectification transformation in the object space: 3x3 1-channel, or vector: 3x1/1x3
        ///  1-channel or 1x1 3-channel
        /// </param>
        /// <param name="P">
        /// New camera intrinsic matrix (3x3) or new projection matrix (3x4)
        /// </param>
        /// <param name="balance">
        /// Sets the new focal length in range between the min focal length and the max focal
        ///  length. Balance is in range of [0, 1].
        /// </param>
        /// <param name="new_size">
        /// the new size
        /// </param>
        /// <param name="fov_scale">
        /// Divisor for new focal length.
        /// </param>
        public static void fisheye_estimateNewCameraMatrixForUndistortRectify(Mat K, Mat D, Size image_size, Mat R, Mat P)
        {
            K?.ThrowIfDisposed();
            D?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            P?.ThrowIfDisposed();

            geometry_Geometry_fisheye_1estimateNewCameraMatrixForUndistortRectify_13(K._nativeObj, D._nativeObj, image_size.width, image_size.height, R._nativeObj, P._nativeObj);

        }

        //
        // C++:  bool cv::fisheye::solvePnP(Mat objectPoints, Mat imagePoints, Mat cameraMatrix, Mat distCoeffs, Mat& rvec, Mat& tvec, bool useExtrinsicGuess = false, int flags = SOLVEPNP_ITERATIVE, TermCriteria criteria = TermCriteria(TermCriteria::MAX_ITER + TermCriteria::EPS, 10, 1e-8))
        //

        /// <summary>
        ///  Finds an object pose from 3D-2D point correspondences for fisheye camera model.
        /// </summary>
        /// <param name="objectPoints">
        /// Array of object points in the object coordinate space, Nx3 1-channel or
        ///  1xN/Nx1 3-channel, where N is the number of points. vector&lt;Point3d&gt; can also be passed here.
        /// </param>
        /// <param name="imagePoints">
        /// Array of corresponding image points, Nx2 1-channel or 1xN/Nx1 2-channel,
        ///  where N is the number of points. vector&lt;Point2d&gt; can also be passed here.
        /// </param>
        /// <param name="cameraMatrix">
        /// Input camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients (4x1/1x4).
        /// </param>
        /// <param name="rvec">
        /// Output rotation vector (see @ref Rodrigues ) that, together with tvec, brings points from
        ///  the model coordinate system to the camera coordinate system.
        /// </param>
        /// <param name="tvec">
        /// Output translation vector.
        /// </param>
        /// <param name="useExtrinsicGuess">
        /// Parameter used for #SOLVEPNP_ITERATIVE. If true (1), the function uses
        ///  the provided rvec and tvec values as initial approximations of the rotation and translation
        ///  vectors, respectively, and further optimizes them.
        /// </param>
        /// <param name="flags">
        /// Method for solving a PnP problem: see @ref calib3d_solvePnP_flags
        ///  This function returns the rotation and the translation vectors that transform a 3D point expressed in the object
        ///  coordinate frame to the camera coordinate frame, using different methods:
        ///  - P3P methods (@ref SOLVEPNP_P3P, @ref SOLVEPNP_AP3P): need 4 input points to return a unique solution.
        ///  - @ref SOLVEPNP_IPPE Input points must be &gt;= 4 and object points must be coplanar.
        ///  - @ref SOLVEPNP_IPPE_SQUARE Special case suitable for marker pose estimation.
        ///  Number of input points must be 4. Object points must be defined in the following order:
        ///  - point 0: [-squareLength / 2,  squareLength / 2, 0]
        ///  - point 1: [ squareLength / 2,  squareLength / 2, 0]
        ///  - point 2: [ squareLength / 2, -squareLength / 2, 0]
        ///  - point 3: [-squareLength / 2, -squareLength / 2, 0]
        ///  - for all the other flags, number of input points must be &gt;= 4 and object points can be in any configuration.
        /// </param>
        /// <param name="criteria">
        /// Termination criteria for internal undistortPoints call.
        ///  The function internally undistorts points with @ref undistortPoints and call @ref cv::solvePnP,
        ///  thus the input are very similar. Check there and Perspective-n-Points is described in @ref calib3d_solvePnP
        ///  for more information.
        /// </param>
        public static bool fisheye_solvePnP(Mat objectPoints, Mat imagePoints, Mat cameraMatrix, Mat distCoeffs, Mat rvec, Mat tvec, bool useExtrinsicGuess, int flags, TermCriteria criteria)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();

            return geometry_Geometry_fisheye_1solvePnP_10(objectPoints._nativeObj, imagePoints._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvec._nativeObj, tvec._nativeObj, useExtrinsicGuess, flags, criteria.type, criteria.maxCount, criteria.epsilon);

        }

        /// <summary>
        ///  Finds an object pose from 3D-2D point correspondences for fisheye camera model.
        /// </summary>
        /// <param name="objectPoints">
        /// Array of object points in the object coordinate space, Nx3 1-channel or
        ///  1xN/Nx1 3-channel, where N is the number of points. vector&lt;Point3d&gt; can also be passed here.
        /// </param>
        /// <param name="imagePoints">
        /// Array of corresponding image points, Nx2 1-channel or 1xN/Nx1 2-channel,
        ///  where N is the number of points. vector&lt;Point2d&gt; can also be passed here.
        /// </param>
        /// <param name="cameraMatrix">
        /// Input camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients (4x1/1x4).
        /// </param>
        /// <param name="rvec">
        /// Output rotation vector (see @ref Rodrigues ) that, together with tvec, brings points from
        ///  the model coordinate system to the camera coordinate system.
        /// </param>
        /// <param name="tvec">
        /// Output translation vector.
        /// </param>
        /// <param name="useExtrinsicGuess">
        /// Parameter used for #SOLVEPNP_ITERATIVE. If true (1), the function uses
        ///  the provided rvec and tvec values as initial approximations of the rotation and translation
        ///  vectors, respectively, and further optimizes them.
        /// </param>
        /// <param name="flags">
        /// Method for solving a PnP problem: see @ref calib3d_solvePnP_flags
        ///  This function returns the rotation and the translation vectors that transform a 3D point expressed in the object
        ///  coordinate frame to the camera coordinate frame, using different methods:
        ///  - P3P methods (@ref SOLVEPNP_P3P, @ref SOLVEPNP_AP3P): need 4 input points to return a unique solution.
        ///  - @ref SOLVEPNP_IPPE Input points must be &gt;= 4 and object points must be coplanar.
        ///  - @ref SOLVEPNP_IPPE_SQUARE Special case suitable for marker pose estimation.
        ///  Number of input points must be 4. Object points must be defined in the following order:
        ///  - point 0: [-squareLength / 2,  squareLength / 2, 0]
        ///  - point 1: [ squareLength / 2,  squareLength / 2, 0]
        ///  - point 2: [ squareLength / 2, -squareLength / 2, 0]
        ///  - point 3: [-squareLength / 2, -squareLength / 2, 0]
        ///  - for all the other flags, number of input points must be &gt;= 4 and object points can be in any configuration.
        /// </param>
        /// <param name="criteria">
        /// Termination criteria for internal undistortPoints call.
        ///  The function internally undistorts points with @ref undistortPoints and call @ref cv::solvePnP,
        ///  thus the input are very similar. Check there and Perspective-n-Points is described in @ref calib3d_solvePnP
        ///  for more information.
        /// </param>
        public static bool fisheye_solvePnP(Mat objectPoints, Mat imagePoints, Mat cameraMatrix, Mat distCoeffs, Mat rvec, Mat tvec, bool useExtrinsicGuess, int flags)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();

            return geometry_Geometry_fisheye_1solvePnP_11(objectPoints._nativeObj, imagePoints._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvec._nativeObj, tvec._nativeObj, useExtrinsicGuess, flags);

        }

        /// <summary>
        ///  Finds an object pose from 3D-2D point correspondences for fisheye camera model.
        /// </summary>
        /// <param name="objectPoints">
        /// Array of object points in the object coordinate space, Nx3 1-channel or
        ///  1xN/Nx1 3-channel, where N is the number of points. vector&lt;Point3d&gt; can also be passed here.
        /// </param>
        /// <param name="imagePoints">
        /// Array of corresponding image points, Nx2 1-channel or 1xN/Nx1 2-channel,
        ///  where N is the number of points. vector&lt;Point2d&gt; can also be passed here.
        /// </param>
        /// <param name="cameraMatrix">
        /// Input camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients (4x1/1x4).
        /// </param>
        /// <param name="rvec">
        /// Output rotation vector (see @ref Rodrigues ) that, together with tvec, brings points from
        ///  the model coordinate system to the camera coordinate system.
        /// </param>
        /// <param name="tvec">
        /// Output translation vector.
        /// </param>
        /// <param name="useExtrinsicGuess">
        /// Parameter used for #SOLVEPNP_ITERATIVE. If true (1), the function uses
        ///  the provided rvec and tvec values as initial approximations of the rotation and translation
        ///  vectors, respectively, and further optimizes them.
        /// </param>
        /// <param name="flags">
        /// Method for solving a PnP problem: see @ref calib3d_solvePnP_flags
        ///  This function returns the rotation and the translation vectors that transform a 3D point expressed in the object
        ///  coordinate frame to the camera coordinate frame, using different methods:
        ///  - P3P methods (@ref SOLVEPNP_P3P, @ref SOLVEPNP_AP3P): need 4 input points to return a unique solution.
        ///  - @ref SOLVEPNP_IPPE Input points must be &gt;= 4 and object points must be coplanar.
        ///  - @ref SOLVEPNP_IPPE_SQUARE Special case suitable for marker pose estimation.
        ///  Number of input points must be 4. Object points must be defined in the following order:
        ///  - point 0: [-squareLength / 2,  squareLength / 2, 0]
        ///  - point 1: [ squareLength / 2,  squareLength / 2, 0]
        ///  - point 2: [ squareLength / 2, -squareLength / 2, 0]
        ///  - point 3: [-squareLength / 2, -squareLength / 2, 0]
        ///  - for all the other flags, number of input points must be &gt;= 4 and object points can be in any configuration.
        /// </param>
        /// <param name="criteria">
        /// Termination criteria for internal undistortPoints call.
        ///  The function internally undistorts points with @ref undistortPoints and call @ref cv::solvePnP,
        ///  thus the input are very similar. Check there and Perspective-n-Points is described in @ref calib3d_solvePnP
        ///  for more information.
        /// </param>
        public static bool fisheye_solvePnP(Mat objectPoints, Mat imagePoints, Mat cameraMatrix, Mat distCoeffs, Mat rvec, Mat tvec, bool useExtrinsicGuess)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();

            return geometry_Geometry_fisheye_1solvePnP_12(objectPoints._nativeObj, imagePoints._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvec._nativeObj, tvec._nativeObj, useExtrinsicGuess);

        }

        /// <summary>
        ///  Finds an object pose from 3D-2D point correspondences for fisheye camera model.
        /// </summary>
        /// <param name="objectPoints">
        /// Array of object points in the object coordinate space, Nx3 1-channel or
        ///  1xN/Nx1 3-channel, where N is the number of points. vector&lt;Point3d&gt; can also be passed here.
        /// </param>
        /// <param name="imagePoints">
        /// Array of corresponding image points, Nx2 1-channel or 1xN/Nx1 2-channel,
        ///  where N is the number of points. vector&lt;Point2d&gt; can also be passed here.
        /// </param>
        /// <param name="cameraMatrix">
        /// Input camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients (4x1/1x4).
        /// </param>
        /// <param name="rvec">
        /// Output rotation vector (see @ref Rodrigues ) that, together with tvec, brings points from
        ///  the model coordinate system to the camera coordinate system.
        /// </param>
        /// <param name="tvec">
        /// Output translation vector.
        /// </param>
        /// <param name="useExtrinsicGuess">
        /// Parameter used for #SOLVEPNP_ITERATIVE. If true (1), the function uses
        ///  the provided rvec and tvec values as initial approximations of the rotation and translation
        ///  vectors, respectively, and further optimizes them.
        /// </param>
        /// <param name="flags">
        /// Method for solving a PnP problem: see @ref calib3d_solvePnP_flags
        ///  This function returns the rotation and the translation vectors that transform a 3D point expressed in the object
        ///  coordinate frame to the camera coordinate frame, using different methods:
        ///  - P3P methods (@ref SOLVEPNP_P3P, @ref SOLVEPNP_AP3P): need 4 input points to return a unique solution.
        ///  - @ref SOLVEPNP_IPPE Input points must be &gt;= 4 and object points must be coplanar.
        ///  - @ref SOLVEPNP_IPPE_SQUARE Special case suitable for marker pose estimation.
        ///  Number of input points must be 4. Object points must be defined in the following order:
        ///  - point 0: [-squareLength / 2,  squareLength / 2, 0]
        ///  - point 1: [ squareLength / 2,  squareLength / 2, 0]
        ///  - point 2: [ squareLength / 2, -squareLength / 2, 0]
        ///  - point 3: [-squareLength / 2, -squareLength / 2, 0]
        ///  - for all the other flags, number of input points must be &gt;= 4 and object points can be in any configuration.
        /// </param>
        /// <param name="criteria">
        /// Termination criteria for internal undistortPoints call.
        ///  The function internally undistorts points with @ref undistortPoints and call @ref cv::solvePnP,
        ///  thus the input are very similar. Check there and Perspective-n-Points is described in @ref calib3d_solvePnP
        ///  for more information.
        /// </param>
        public static bool fisheye_solvePnP(Mat objectPoints, Mat imagePoints, Mat cameraMatrix, Mat distCoeffs, Mat rvec, Mat tvec)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();

            return geometry_Geometry_fisheye_1solvePnP_13(objectPoints._nativeObj, imagePoints._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvec._nativeObj, tvec._nativeObj);

        }

        //
        // C++:  bool cv::fisheye::solvePnPRansac(Mat objectPoints, Mat imagePoints, Mat cameraMatrix, Mat distCoeffs, Mat& rvec, Mat& tvec, bool useExtrinsicGuess = false, int iterationsCount = 100, float reprojectionError = 8.0, double confidence = 0.99, Mat& inliers = Mat(), int flags = SOLVEPNP_ITERATIVE, TermCriteria criteria = TermCriteria(TermCriteria::MAX_ITER + TermCriteria::EPS, 10, 1e-8))
        //

        /// <summary>
        ///  Finds an object pose from 3D-2D point correspondences using the RANSAC scheme for fisheye camera moodel.
        /// </summary>
        /// <param name="objectPoints">
        /// Array of object points in the object coordinate space, Nx3 1-channel or
        ///  1xN/Nx1 3-channel, where N is the number of points. vector&lt;Point3d&gt; can be also passed here.
        /// </param>
        /// <param name="imagePoints">
        /// Array of corresponding image points, Nx2 1-channel or 1xN/Nx1 2-channel,
        ///  where N is the number of points. vector&lt;Point2d&gt; can be also passed here.
        /// </param>
        /// <param name="cameraMatrix">
        /// Input camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients (4x1/1x4).
        /// </param>
        /// <param name="rvec">
        /// Output rotation vector (see @ref Rodrigues ) that, together with tvec, brings points from
        ///  the model coordinate system to the camera coordinate system.
        /// </param>
        /// <param name="tvec">
        /// Output translation vector.
        /// </param>
        /// <param name="useExtrinsicGuess">
        /// Parameter used for #SOLVEPNP_ITERATIVE. If true (1), the function uses
        ///  the provided rvec and tvec values as initial approximations of the rotation and translation
        ///  vectors, respectively, and further optimizes them.
        /// </param>
        /// <param name="iterationsCount">
        /// Number of iterations.
        /// </param>
        /// <param name="reprojectionError">
        /// Inlier threshold value used by the RANSAC procedure. The parameter value
        ///  is the maximum allowed distance between the observed and computed point projections to consider it
        ///  an inlier.
        /// </param>
        /// <param name="confidence">
        /// The probability that the algorithm produces a useful result.
        /// </param>
        /// <param name="inliers">
        /// Output vector that contains indices of inliers in objectPoints and imagePoints .
        /// </param>
        /// <param name="flags">
        /// Method for solving a PnP problem: see @ref calib3d_solvePnP_flags
        /// </param>
        /// <param name="criteria">
        /// Termination criteria for internal undistortPoints call.
        ///  The function interally undistorts points with @ref undistortPoints and call @ref cv::solvePnP,
        ///  thus the input are very similar. More information about Perspective-n-Points is described in @ref calib3d_solvePnP
        ///  for more information.
        /// </param>
        public static bool fisheye_solvePnPRansac(Mat objectPoints, Mat imagePoints, Mat cameraMatrix, Mat distCoeffs, Mat rvec, Mat tvec, bool useExtrinsicGuess, int iterationsCount, float reprojectionError, double confidence, Mat inliers, int flags, TermCriteria criteria)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();
            inliers?.ThrowIfDisposed();

            return geometry_Geometry_fisheye_1solvePnPRansac_10(objectPoints._nativeObj, imagePoints._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvec._nativeObj, tvec._nativeObj, useExtrinsicGuess, iterationsCount, reprojectionError, confidence, inliers._nativeObj, flags, criteria.type, criteria.maxCount, criteria.epsilon);

        }

        /// <summary>
        ///  Finds an object pose from 3D-2D point correspondences using the RANSAC scheme for fisheye camera moodel.
        /// </summary>
        /// <param name="objectPoints">
        /// Array of object points in the object coordinate space, Nx3 1-channel or
        ///  1xN/Nx1 3-channel, where N is the number of points. vector&lt;Point3d&gt; can be also passed here.
        /// </param>
        /// <param name="imagePoints">
        /// Array of corresponding image points, Nx2 1-channel or 1xN/Nx1 2-channel,
        ///  where N is the number of points. vector&lt;Point2d&gt; can be also passed here.
        /// </param>
        /// <param name="cameraMatrix">
        /// Input camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients (4x1/1x4).
        /// </param>
        /// <param name="rvec">
        /// Output rotation vector (see @ref Rodrigues ) that, together with tvec, brings points from
        ///  the model coordinate system to the camera coordinate system.
        /// </param>
        /// <param name="tvec">
        /// Output translation vector.
        /// </param>
        /// <param name="useExtrinsicGuess">
        /// Parameter used for #SOLVEPNP_ITERATIVE. If true (1), the function uses
        ///  the provided rvec and tvec values as initial approximations of the rotation and translation
        ///  vectors, respectively, and further optimizes them.
        /// </param>
        /// <param name="iterationsCount">
        /// Number of iterations.
        /// </param>
        /// <param name="reprojectionError">
        /// Inlier threshold value used by the RANSAC procedure. The parameter value
        ///  is the maximum allowed distance between the observed and computed point projections to consider it
        ///  an inlier.
        /// </param>
        /// <param name="confidence">
        /// The probability that the algorithm produces a useful result.
        /// </param>
        /// <param name="inliers">
        /// Output vector that contains indices of inliers in objectPoints and imagePoints .
        /// </param>
        /// <param name="flags">
        /// Method for solving a PnP problem: see @ref calib3d_solvePnP_flags
        /// </param>
        /// <param name="criteria">
        /// Termination criteria for internal undistortPoints call.
        ///  The function interally undistorts points with @ref undistortPoints and call @ref cv::solvePnP,
        ///  thus the input are very similar. More information about Perspective-n-Points is described in @ref calib3d_solvePnP
        ///  for more information.
        /// </param>
        public static bool fisheye_solvePnPRansac(Mat objectPoints, Mat imagePoints, Mat cameraMatrix, Mat distCoeffs, Mat rvec, Mat tvec, bool useExtrinsicGuess, int iterationsCount, float reprojectionError, double confidence, Mat inliers, int flags)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();
            inliers?.ThrowIfDisposed();

            return geometry_Geometry_fisheye_1solvePnPRansac_11(objectPoints._nativeObj, imagePoints._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvec._nativeObj, tvec._nativeObj, useExtrinsicGuess, iterationsCount, reprojectionError, confidence, inliers._nativeObj, flags);

        }

        /// <summary>
        ///  Finds an object pose from 3D-2D point correspondences using the RANSAC scheme for fisheye camera moodel.
        /// </summary>
        /// <param name="objectPoints">
        /// Array of object points in the object coordinate space, Nx3 1-channel or
        ///  1xN/Nx1 3-channel, where N is the number of points. vector&lt;Point3d&gt; can be also passed here.
        /// </param>
        /// <param name="imagePoints">
        /// Array of corresponding image points, Nx2 1-channel or 1xN/Nx1 2-channel,
        ///  where N is the number of points. vector&lt;Point2d&gt; can be also passed here.
        /// </param>
        /// <param name="cameraMatrix">
        /// Input camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients (4x1/1x4).
        /// </param>
        /// <param name="rvec">
        /// Output rotation vector (see @ref Rodrigues ) that, together with tvec, brings points from
        ///  the model coordinate system to the camera coordinate system.
        /// </param>
        /// <param name="tvec">
        /// Output translation vector.
        /// </param>
        /// <param name="useExtrinsicGuess">
        /// Parameter used for #SOLVEPNP_ITERATIVE. If true (1), the function uses
        ///  the provided rvec and tvec values as initial approximations of the rotation and translation
        ///  vectors, respectively, and further optimizes them.
        /// </param>
        /// <param name="iterationsCount">
        /// Number of iterations.
        /// </param>
        /// <param name="reprojectionError">
        /// Inlier threshold value used by the RANSAC procedure. The parameter value
        ///  is the maximum allowed distance between the observed and computed point projections to consider it
        ///  an inlier.
        /// </param>
        /// <param name="confidence">
        /// The probability that the algorithm produces a useful result.
        /// </param>
        /// <param name="inliers">
        /// Output vector that contains indices of inliers in objectPoints and imagePoints .
        /// </param>
        /// <param name="flags">
        /// Method for solving a PnP problem: see @ref calib3d_solvePnP_flags
        /// </param>
        /// <param name="criteria">
        /// Termination criteria for internal undistortPoints call.
        ///  The function interally undistorts points with @ref undistortPoints and call @ref cv::solvePnP,
        ///  thus the input are very similar. More information about Perspective-n-Points is described in @ref calib3d_solvePnP
        ///  for more information.
        /// </param>
        public static bool fisheye_solvePnPRansac(Mat objectPoints, Mat imagePoints, Mat cameraMatrix, Mat distCoeffs, Mat rvec, Mat tvec, bool useExtrinsicGuess, int iterationsCount, float reprojectionError, double confidence, Mat inliers)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();
            inliers?.ThrowIfDisposed();

            return geometry_Geometry_fisheye_1solvePnPRansac_12(objectPoints._nativeObj, imagePoints._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvec._nativeObj, tvec._nativeObj, useExtrinsicGuess, iterationsCount, reprojectionError, confidence, inliers._nativeObj);

        }

        /// <summary>
        ///  Finds an object pose from 3D-2D point correspondences using the RANSAC scheme for fisheye camera moodel.
        /// </summary>
        /// <param name="objectPoints">
        /// Array of object points in the object coordinate space, Nx3 1-channel or
        ///  1xN/Nx1 3-channel, where N is the number of points. vector&lt;Point3d&gt; can be also passed here.
        /// </param>
        /// <param name="imagePoints">
        /// Array of corresponding image points, Nx2 1-channel or 1xN/Nx1 2-channel,
        ///  where N is the number of points. vector&lt;Point2d&gt; can be also passed here.
        /// </param>
        /// <param name="cameraMatrix">
        /// Input camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients (4x1/1x4).
        /// </param>
        /// <param name="rvec">
        /// Output rotation vector (see @ref Rodrigues ) that, together with tvec, brings points from
        ///  the model coordinate system to the camera coordinate system.
        /// </param>
        /// <param name="tvec">
        /// Output translation vector.
        /// </param>
        /// <param name="useExtrinsicGuess">
        /// Parameter used for #SOLVEPNP_ITERATIVE. If true (1), the function uses
        ///  the provided rvec and tvec values as initial approximations of the rotation and translation
        ///  vectors, respectively, and further optimizes them.
        /// </param>
        /// <param name="iterationsCount">
        /// Number of iterations.
        /// </param>
        /// <param name="reprojectionError">
        /// Inlier threshold value used by the RANSAC procedure. The parameter value
        ///  is the maximum allowed distance between the observed and computed point projections to consider it
        ///  an inlier.
        /// </param>
        /// <param name="confidence">
        /// The probability that the algorithm produces a useful result.
        /// </param>
        /// <param name="inliers">
        /// Output vector that contains indices of inliers in objectPoints and imagePoints .
        /// </param>
        /// <param name="flags">
        /// Method for solving a PnP problem: see @ref calib3d_solvePnP_flags
        /// </param>
        /// <param name="criteria">
        /// Termination criteria for internal undistortPoints call.
        ///  The function interally undistorts points with @ref undistortPoints and call @ref cv::solvePnP,
        ///  thus the input are very similar. More information about Perspective-n-Points is described in @ref calib3d_solvePnP
        ///  for more information.
        /// </param>
        public static bool fisheye_solvePnPRansac(Mat objectPoints, Mat imagePoints, Mat cameraMatrix, Mat distCoeffs, Mat rvec, Mat tvec, bool useExtrinsicGuess, int iterationsCount, float reprojectionError, double confidence)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();

            return geometry_Geometry_fisheye_1solvePnPRansac_13(objectPoints._nativeObj, imagePoints._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvec._nativeObj, tvec._nativeObj, useExtrinsicGuess, iterationsCount, reprojectionError, confidence);

        }

        /// <summary>
        ///  Finds an object pose from 3D-2D point correspondences using the RANSAC scheme for fisheye camera moodel.
        /// </summary>
        /// <param name="objectPoints">
        /// Array of object points in the object coordinate space, Nx3 1-channel or
        ///  1xN/Nx1 3-channel, where N is the number of points. vector&lt;Point3d&gt; can be also passed here.
        /// </param>
        /// <param name="imagePoints">
        /// Array of corresponding image points, Nx2 1-channel or 1xN/Nx1 2-channel,
        ///  where N is the number of points. vector&lt;Point2d&gt; can be also passed here.
        /// </param>
        /// <param name="cameraMatrix">
        /// Input camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients (4x1/1x4).
        /// </param>
        /// <param name="rvec">
        /// Output rotation vector (see @ref Rodrigues ) that, together with tvec, brings points from
        ///  the model coordinate system to the camera coordinate system.
        /// </param>
        /// <param name="tvec">
        /// Output translation vector.
        /// </param>
        /// <param name="useExtrinsicGuess">
        /// Parameter used for #SOLVEPNP_ITERATIVE. If true (1), the function uses
        ///  the provided rvec and tvec values as initial approximations of the rotation and translation
        ///  vectors, respectively, and further optimizes them.
        /// </param>
        /// <param name="iterationsCount">
        /// Number of iterations.
        /// </param>
        /// <param name="reprojectionError">
        /// Inlier threshold value used by the RANSAC procedure. The parameter value
        ///  is the maximum allowed distance between the observed and computed point projections to consider it
        ///  an inlier.
        /// </param>
        /// <param name="confidence">
        /// The probability that the algorithm produces a useful result.
        /// </param>
        /// <param name="inliers">
        /// Output vector that contains indices of inliers in objectPoints and imagePoints .
        /// </param>
        /// <param name="flags">
        /// Method for solving a PnP problem: see @ref calib3d_solvePnP_flags
        /// </param>
        /// <param name="criteria">
        /// Termination criteria for internal undistortPoints call.
        ///  The function interally undistorts points with @ref undistortPoints and call @ref cv::solvePnP,
        ///  thus the input are very similar. More information about Perspective-n-Points is described in @ref calib3d_solvePnP
        ///  for more information.
        /// </param>
        public static bool fisheye_solvePnPRansac(Mat objectPoints, Mat imagePoints, Mat cameraMatrix, Mat distCoeffs, Mat rvec, Mat tvec, bool useExtrinsicGuess, int iterationsCount, float reprojectionError)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();

            return geometry_Geometry_fisheye_1solvePnPRansac_14(objectPoints._nativeObj, imagePoints._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvec._nativeObj, tvec._nativeObj, useExtrinsicGuess, iterationsCount, reprojectionError);

        }

        /// <summary>
        ///  Finds an object pose from 3D-2D point correspondences using the RANSAC scheme for fisheye camera moodel.
        /// </summary>
        /// <param name="objectPoints">
        /// Array of object points in the object coordinate space, Nx3 1-channel or
        ///  1xN/Nx1 3-channel, where N is the number of points. vector&lt;Point3d&gt; can be also passed here.
        /// </param>
        /// <param name="imagePoints">
        /// Array of corresponding image points, Nx2 1-channel or 1xN/Nx1 2-channel,
        ///  where N is the number of points. vector&lt;Point2d&gt; can be also passed here.
        /// </param>
        /// <param name="cameraMatrix">
        /// Input camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients (4x1/1x4).
        /// </param>
        /// <param name="rvec">
        /// Output rotation vector (see @ref Rodrigues ) that, together with tvec, brings points from
        ///  the model coordinate system to the camera coordinate system.
        /// </param>
        /// <param name="tvec">
        /// Output translation vector.
        /// </param>
        /// <param name="useExtrinsicGuess">
        /// Parameter used for #SOLVEPNP_ITERATIVE. If true (1), the function uses
        ///  the provided rvec and tvec values as initial approximations of the rotation and translation
        ///  vectors, respectively, and further optimizes them.
        /// </param>
        /// <param name="iterationsCount">
        /// Number of iterations.
        /// </param>
        /// <param name="reprojectionError">
        /// Inlier threshold value used by the RANSAC procedure. The parameter value
        ///  is the maximum allowed distance between the observed and computed point projections to consider it
        ///  an inlier.
        /// </param>
        /// <param name="confidence">
        /// The probability that the algorithm produces a useful result.
        /// </param>
        /// <param name="inliers">
        /// Output vector that contains indices of inliers in objectPoints and imagePoints .
        /// </param>
        /// <param name="flags">
        /// Method for solving a PnP problem: see @ref calib3d_solvePnP_flags
        /// </param>
        /// <param name="criteria">
        /// Termination criteria for internal undistortPoints call.
        ///  The function interally undistorts points with @ref undistortPoints and call @ref cv::solvePnP,
        ///  thus the input are very similar. More information about Perspective-n-Points is described in @ref calib3d_solvePnP
        ///  for more information.
        /// </param>
        public static bool fisheye_solvePnPRansac(Mat objectPoints, Mat imagePoints, Mat cameraMatrix, Mat distCoeffs, Mat rvec, Mat tvec, bool useExtrinsicGuess, int iterationsCount)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();

            return geometry_Geometry_fisheye_1solvePnPRansac_15(objectPoints._nativeObj, imagePoints._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvec._nativeObj, tvec._nativeObj, useExtrinsicGuess, iterationsCount);

        }

        /// <summary>
        ///  Finds an object pose from 3D-2D point correspondences using the RANSAC scheme for fisheye camera moodel.
        /// </summary>
        /// <param name="objectPoints">
        /// Array of object points in the object coordinate space, Nx3 1-channel or
        ///  1xN/Nx1 3-channel, where N is the number of points. vector&lt;Point3d&gt; can be also passed here.
        /// </param>
        /// <param name="imagePoints">
        /// Array of corresponding image points, Nx2 1-channel or 1xN/Nx1 2-channel,
        ///  where N is the number of points. vector&lt;Point2d&gt; can be also passed here.
        /// </param>
        /// <param name="cameraMatrix">
        /// Input camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients (4x1/1x4).
        /// </param>
        /// <param name="rvec">
        /// Output rotation vector (see @ref Rodrigues ) that, together with tvec, brings points from
        ///  the model coordinate system to the camera coordinate system.
        /// </param>
        /// <param name="tvec">
        /// Output translation vector.
        /// </param>
        /// <param name="useExtrinsicGuess">
        /// Parameter used for #SOLVEPNP_ITERATIVE. If true (1), the function uses
        ///  the provided rvec and tvec values as initial approximations of the rotation and translation
        ///  vectors, respectively, and further optimizes them.
        /// </param>
        /// <param name="iterationsCount">
        /// Number of iterations.
        /// </param>
        /// <param name="reprojectionError">
        /// Inlier threshold value used by the RANSAC procedure. The parameter value
        ///  is the maximum allowed distance between the observed and computed point projections to consider it
        ///  an inlier.
        /// </param>
        /// <param name="confidence">
        /// The probability that the algorithm produces a useful result.
        /// </param>
        /// <param name="inliers">
        /// Output vector that contains indices of inliers in objectPoints and imagePoints .
        /// </param>
        /// <param name="flags">
        /// Method for solving a PnP problem: see @ref calib3d_solvePnP_flags
        /// </param>
        /// <param name="criteria">
        /// Termination criteria for internal undistortPoints call.
        ///  The function interally undistorts points with @ref undistortPoints and call @ref cv::solvePnP,
        ///  thus the input are very similar. More information about Perspective-n-Points is described in @ref calib3d_solvePnP
        ///  for more information.
        /// </param>
        public static bool fisheye_solvePnPRansac(Mat objectPoints, Mat imagePoints, Mat cameraMatrix, Mat distCoeffs, Mat rvec, Mat tvec, bool useExtrinsicGuess)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();

            return geometry_Geometry_fisheye_1solvePnPRansac_16(objectPoints._nativeObj, imagePoints._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvec._nativeObj, tvec._nativeObj, useExtrinsicGuess);

        }

        /// <summary>
        ///  Finds an object pose from 3D-2D point correspondences using the RANSAC scheme for fisheye camera moodel.
        /// </summary>
        /// <param name="objectPoints">
        /// Array of object points in the object coordinate space, Nx3 1-channel or
        ///  1xN/Nx1 3-channel, where N is the number of points. vector&lt;Point3d&gt; can be also passed here.
        /// </param>
        /// <param name="imagePoints">
        /// Array of corresponding image points, Nx2 1-channel or 1xN/Nx1 2-channel,
        ///  where N is the number of points. vector&lt;Point2d&gt; can be also passed here.
        /// </param>
        /// <param name="cameraMatrix">
        /// Input camera intrinsic matrix \f$\cameramatrix{A}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients (4x1/1x4).
        /// </param>
        /// <param name="rvec">
        /// Output rotation vector (see @ref Rodrigues ) that, together with tvec, brings points from
        ///  the model coordinate system to the camera coordinate system.
        /// </param>
        /// <param name="tvec">
        /// Output translation vector.
        /// </param>
        /// <param name="useExtrinsicGuess">
        /// Parameter used for #SOLVEPNP_ITERATIVE. If true (1), the function uses
        ///  the provided rvec and tvec values as initial approximations of the rotation and translation
        ///  vectors, respectively, and further optimizes them.
        /// </param>
        /// <param name="iterationsCount">
        /// Number of iterations.
        /// </param>
        /// <param name="reprojectionError">
        /// Inlier threshold value used by the RANSAC procedure. The parameter value
        ///  is the maximum allowed distance between the observed and computed point projections to consider it
        ///  an inlier.
        /// </param>
        /// <param name="confidence">
        /// The probability that the algorithm produces a useful result.
        /// </param>
        /// <param name="inliers">
        /// Output vector that contains indices of inliers in objectPoints and imagePoints .
        /// </param>
        /// <param name="flags">
        /// Method for solving a PnP problem: see @ref calib3d_solvePnP_flags
        /// </param>
        /// <param name="criteria">
        /// Termination criteria for internal undistortPoints call.
        ///  The function interally undistorts points with @ref undistortPoints and call @ref cv::solvePnP,
        ///  thus the input are very similar. More information about Perspective-n-Points is described in @ref calib3d_solvePnP
        ///  for more information.
        /// </param>
        public static bool fisheye_solvePnPRansac(Mat objectPoints, Mat imagePoints, Mat cameraMatrix, Mat distCoeffs, Mat rvec, Mat tvec)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();

            return geometry_Geometry_fisheye_1solvePnPRansac_17(objectPoints._nativeObj, imagePoints._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvec._nativeObj, tvec._nativeObj);

        }

        //
        // C++:  bool cv::buildMST(int numNodes, vector_MSTEdge inputEdges, vector_MSTEdge& resultingEdges, MSTAlgorithm algorithm, int root = 0)
        //

        // Unknown type 'vector_MSTEdge' (I), skipping the function

        //
        // C++:  void cv::normalEstimate(Mat& normals, Mat& curvatures, Mat input_pts, vector_Mat nn_idx, int max_neighbor_num = 0)
        //

        /// <summary>
        ///  Estimate the normal and curvature of each point in point cloud from NN results.
        /// </summary>
        /// <remarks>
        ///     Normal estimation by PCA:
        ///     + Input: Nearest neighbor points of a specific point: \f$ pt\_set \f$
        ///     + Step:
        ///         1. Calculate the \f$ mean(\bar{x},\bar{y},\bar{z}) \f$ of \f$ pt\_set \f$;
        ///         2. A 3x3 covariance matrix \f$ cov \f$ is obtained by \f$ mean^T \cdot mean \f$;
        ///         3. Calculate the eigenvalues(\f$ λ_2 \ge λ_1 \ge λ_0 \f$) and corresponding
        ///            eigenvectors(\f$ v_2, v_1, v_0 \f$) of \f$ cov \f$;
        ///         4. \f$ v0 \f$ is the normal of the specific point,
        ///            \f$ \frac{λ_0}{λ_0 + λ_1 + λ_2} \f$ is the curvature of the specific point;
        ///     + Output: Normal and curvature of the specific point.
        /// </remarks>
        /// <param name="normals">
        /// Normal of each point, support vector<Point3f> and Mat of size Nx3.
        /// </param>
        /// <param name="curvatures">
        /// Curvature of each point, support vector<float> and Mat.
        /// </param>
        /// <param name="input_pts">
        /// Original point cloud, support vector<Point3f> and Mat of size Nx3/3xN.
        /// </param>
        /// <param name="nn_idx">
        /// Index information of nearest neighbors of all points. The first nearest neighbor of
        ///                   each point is itself. Support vector&lt;vector<int>&gt;, vector<Mat> and Mat of size NxK.
        ///                   If the information in a row is [0, 2, 1, -5, -1, 4, 7 ... negative number], it will
        ///                   use only non-negative indexes until it meets a negative number or bound of this row
        ///                   i.e. [0, 2, 1]. If left empty (noArray()), the neighbors are computed internally with
        ///                   a kd-tree and @p max_neighbor_num is used as the number of neighbors k (must be &gt;= 2).
        /// </param>
        /// <param name="max_neighbor_num">
        /// The maximum number of neighbors want to use including itself. Setting to
        ///                   a non-positive number or default will use the information from nn_idx. When @p nn_idx
        ///                   is empty this is the number of neighbors k to search for and must be &gt;= 2.
        /// </param>
        public static void normalEstimate(Mat normals, Mat curvatures, Mat input_pts, List<Mat> nn_idx, int max_neighbor_num)
        {
            normals?.ThrowIfDisposed();
            curvatures?.ThrowIfDisposed();
            input_pts?.ThrowIfDisposed();
            using Mat nn_idx_mat = Converters.vector_Mat_to_Mat(nn_idx);
            geometry_Geometry_normalEstimate_10(normals._nativeObj, curvatures._nativeObj, input_pts._nativeObj, nn_idx_mat._nativeObj, max_neighbor_num);

        }

        /// <summary>
        ///  Estimate the normal and curvature of each point in point cloud from NN results.
        /// </summary>
        /// <remarks>
        ///     Normal estimation by PCA:
        ///     + Input: Nearest neighbor points of a specific point: \f$ pt\_set \f$
        ///     + Step:
        ///         1. Calculate the \f$ mean(\bar{x},\bar{y},\bar{z}) \f$ of \f$ pt\_set \f$;
        ///         2. A 3x3 covariance matrix \f$ cov \f$ is obtained by \f$ mean^T \cdot mean \f$;
        ///         3. Calculate the eigenvalues(\f$ λ_2 \ge λ_1 \ge λ_0 \f$) and corresponding
        ///            eigenvectors(\f$ v_2, v_1, v_0 \f$) of \f$ cov \f$;
        ///         4. \f$ v0 \f$ is the normal of the specific point,
        ///            \f$ \frac{λ_0}{λ_0 + λ_1 + λ_2} \f$ is the curvature of the specific point;
        ///     + Output: Normal and curvature of the specific point.
        /// </remarks>
        /// <param name="normals">
        /// Normal of each point, support vector<Point3f> and Mat of size Nx3.
        /// </param>
        /// <param name="curvatures">
        /// Curvature of each point, support vector<float> and Mat.
        /// </param>
        /// <param name="input_pts">
        /// Original point cloud, support vector<Point3f> and Mat of size Nx3/3xN.
        /// </param>
        /// <param name="nn_idx">
        /// Index information of nearest neighbors of all points. The first nearest neighbor of
        ///                   each point is itself. Support vector&lt;vector<int>&gt;, vector<Mat> and Mat of size NxK.
        ///                   If the information in a row is [0, 2, 1, -5, -1, 4, 7 ... negative number], it will
        ///                   use only non-negative indexes until it meets a negative number or bound of this row
        ///                   i.e. [0, 2, 1]. If left empty (noArray()), the neighbors are computed internally with
        ///                   a kd-tree and @p max_neighbor_num is used as the number of neighbors k (must be &gt;= 2).
        /// </param>
        /// <param name="max_neighbor_num">
        /// The maximum number of neighbors want to use including itself. Setting to
        ///                   a non-positive number or default will use the information from nn_idx. When @p nn_idx
        ///                   is empty this is the number of neighbors k to search for and must be &gt;= 2.
        /// </param>
        public static void normalEstimate(Mat normals, Mat curvatures, Mat input_pts, List<Mat> nn_idx)
        {
            normals?.ThrowIfDisposed();
            curvatures?.ThrowIfDisposed();
            input_pts?.ThrowIfDisposed();
            using Mat nn_idx_mat = Converters.vector_Mat_to_Mat(nn_idx);
            geometry_Geometry_normalEstimate_11(normals._nativeObj, curvatures._nativeObj, input_pts._nativeObj, nn_idx_mat._nativeObj);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:  void cv::approxPolyDP(vector_Point2f curve, vector_Point2f& approxCurve, double epsilon, bool closed)
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_approxPolyDP_10(IntPtr curve_mat_nativeObj, IntPtr approxCurve_mat_nativeObj, double epsilon, [MarshalAs(UnmanagedType.U1)] bool closed);

        // C++:  void cv::approxPolyN(Mat curve, Mat& approxCurve, int nsides, float epsilon_percentage = -1.0, bool ensure_convex = true)
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_approxPolyN_10(IntPtr curve_nativeObj, IntPtr approxCurve_nativeObj, int nsides, float epsilon_percentage, [MarshalAs(UnmanagedType.U1)] bool ensure_convex);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_approxPolyN_11(IntPtr curve_nativeObj, IntPtr approxCurve_nativeObj, int nsides, float epsilon_percentage);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_approxPolyN_12(IntPtr curve_nativeObj, IntPtr approxCurve_nativeObj, int nsides);

        // C++:  RotatedRect cv::minAreaRect(vector_Point2f points)
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_minAreaRect_10(IntPtr points_mat_nativeObj, double[] retVal);

        // C++:  void cv::boxPoints(RotatedRect box, Mat& points)
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_boxPoints_10(double box_center_x, double box_center_y, double box_size_width, double box_size_height, double box_angle, IntPtr points_nativeObj);

        // C++:  void cv::minEnclosingCircle(vector_Point2f points, Point2f& center, float& radius)
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_minEnclosingCircle_10(IntPtr points_mat_nativeObj, double[] center_out, double[] radius_out);

        // C++:  double cv::minEnclosingTriangle(Mat points, Mat& triangle)
        [DllImport(LIBNAME)]
        private static extern double geometry_Geometry_minEnclosingTriangle_10(IntPtr points_nativeObj, IntPtr triangle_nativeObj);

        // C++:  double cv::minEnclosingConvexPolygon(Mat points, Mat& polygon, int k)
        [DllImport(LIBNAME)]
        private static extern double geometry_Geometry_minEnclosingConvexPolygon_10(IntPtr points_nativeObj, IntPtr polygon_nativeObj, int k);

        // C++:  Moments cv::moments(Mat array, bool binaryImage = false)
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_moments_10(IntPtr array_nativeObj, [MarshalAs(UnmanagedType.U1)] bool binaryImage, double[] retVal);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_moments_11(IntPtr array_nativeObj, double[] retVal);

        // C++:  void cv::HuMoments(Moments m, Mat& hu)
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_HuMoments_10(double m_m00, double m_m10, double m_m01, double m_m20, double m_m11, double m_m02, double m_m30, double m_m21, double m_m12, double m_m03, IntPtr hu_nativeObj);

        // C++:  double cv::matchShapes(Mat contour1, Mat contour2, int method, double parameter)
        [DllImport(LIBNAME)]
        private static extern double geometry_Geometry_matchShapes_10(IntPtr contour1_nativeObj, IntPtr contour2_nativeObj, int method, double parameter);

        // C++:  void cv::convexHull(vector_Point points, vector_int& hull, bool clockwise = false,  _hidden_  returnPoints = true)
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_convexHull_10(IntPtr points_mat_nativeObj, IntPtr hull_mat_nativeObj, [MarshalAs(UnmanagedType.U1)] bool clockwise);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_convexHull_12(IntPtr points_mat_nativeObj, IntPtr hull_mat_nativeObj);

        // C++:  void cv::convexityDefects(vector_Point contour, vector_int convexhull, vector_Vec4i& convexityDefects)
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_convexityDefects_10(IntPtr contour_mat_nativeObj, IntPtr convexhull_mat_nativeObj, IntPtr convexityDefects_mat_nativeObj);

        // C++:  bool cv::isContourConvex(vector_Point contour)
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool geometry_Geometry_isContourConvex_10(IntPtr contour_mat_nativeObj);

        // C++:  float cv::intersectConvexConvex(Mat p1, Mat p2, Mat& p12, bool handleNested = true)
        [DllImport(LIBNAME)]
        private static extern float geometry_Geometry_intersectConvexConvex_10(IntPtr p1_nativeObj, IntPtr p2_nativeObj, IntPtr p12_nativeObj, [MarshalAs(UnmanagedType.U1)] bool handleNested);
        [DllImport(LIBNAME)]
        private static extern float geometry_Geometry_intersectConvexConvex_11(IntPtr p1_nativeObj, IntPtr p2_nativeObj, IntPtr p12_nativeObj);

        // C++:  RotatedRect cv::fitEllipse(vector_Point2f points)
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_fitEllipse_10(IntPtr points_mat_nativeObj, double[] retVal);

        // C++:  RotatedRect cv::fitEllipseAMS(Mat points)
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_fitEllipseAMS_10(IntPtr points_nativeObj, double[] retVal);

        // C++:  RotatedRect cv::fitEllipseDirect(Mat points)
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_fitEllipseDirect_10(IntPtr points_nativeObj, double[] retVal);

        // C++:  void cv::getClosestEllipsePoints(RotatedRect ellipse_params, Mat points, Mat& closest_pts)
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_getClosestEllipsePoints_10(double ellipse_params_center_x, double ellipse_params_center_y, double ellipse_params_size_width, double ellipse_params_size_height, double ellipse_params_angle, IntPtr points_nativeObj, IntPtr closest_pts_nativeObj);

        // C++:  void cv::fitLine(Mat points, Mat& line, int distType, double param, double reps, double aeps)
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_fitLine_10(IntPtr points_nativeObj, IntPtr line_nativeObj, int distType, double param, double reps, double aeps);

        // C++:  double cv::pointPolygonTest(vector_Point2f contour, Point2f pt, bool measureDist)
        [DllImport(LIBNAME)]
        private static extern double geometry_Geometry_pointPolygonTest_10(IntPtr contour_mat_nativeObj, double pt_x, double pt_y, [MarshalAs(UnmanagedType.U1)] bool measureDist);

        // C++:  int cv::rotatedRectangleIntersection(RotatedRect rect1, RotatedRect rect2, Mat& intersectingRegion)
        [DllImport(LIBNAME)]
        private static extern int geometry_Geometry_rotatedRectangleIntersection_10(double rect1_center_x, double rect1_center_y, double rect1_size_width, double rect1_size_height, double rect1_angle, double rect2_center_x, double rect2_center_y, double rect2_size_width, double rect2_size_height, double rect2_angle, IntPtr intersectingRegion_nativeObj);

        // C++:  double cv::arcLength(vector_Point2f curve, bool closed)
        [DllImport(LIBNAME)]
        private static extern double geometry_Geometry_arcLength_10(IntPtr curve_mat_nativeObj, [MarshalAs(UnmanagedType.U1)] bool closed);

        // C++:  double cv::contourArea(Mat contour, bool oriented = false)
        [DllImport(LIBNAME)]
        private static extern double geometry_Geometry_contourArea_10(IntPtr contour_nativeObj, [MarshalAs(UnmanagedType.U1)] bool oriented);
        [DllImport(LIBNAME)]
        private static extern double geometry_Geometry_contourArea_11(IntPtr contour_nativeObj);

        // C++:  Rect cv::boundingRect(Mat array)
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_boundingRect_10(IntPtr array_nativeObj, double[] retVal);

        // C++:  Mat cv::getRotationMatrix2D(Point2f center, double angle, double scale)
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_getRotationMatrix2D_10(double center_x, double center_y, double angle, double scale);

        // C++:  void cv::invertAffineTransform(Mat M, Mat& iM)
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_invertAffineTransform_10(IntPtr M_nativeObj, IntPtr iM_nativeObj);

        // C++:  Mat cv::getPerspectiveTransform(Mat src, Mat dst, int solveMethod = DECOMP_LU)
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_getPerspectiveTransform_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, int solveMethod);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_getPerspectiveTransform_11(IntPtr src_nativeObj, IntPtr dst_nativeObj);

        // C++:  Mat cv::getAffineTransform(vector_Point2f src, vector_Point2f dst)
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_getAffineTransform_10(IntPtr src_mat_nativeObj, IntPtr dst_mat_nativeObj);

        // C++:  void cv::Rodrigues(Mat src, Mat& dst, Mat& jacobian = Mat())
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_Rodrigues_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr jacobian_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_Rodrigues_11(IntPtr src_nativeObj, IntPtr dst_nativeObj);

        // C++:  Mat cv::findHomography(vector_Point2f srcPoints, vector_Point2f dstPoints, int method = 0, double ransacReprojThreshold = 3, Mat& mask = Mat(), int maxIters = 2000, double confidence = 0.995)
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_findHomography_10(IntPtr srcPoints_mat_nativeObj, IntPtr dstPoints_mat_nativeObj, int method, double ransacReprojThreshold, IntPtr mask_nativeObj, int maxIters, double confidence);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_findHomography_11(IntPtr srcPoints_mat_nativeObj, IntPtr dstPoints_mat_nativeObj, int method, double ransacReprojThreshold, IntPtr mask_nativeObj, int maxIters);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_findHomography_12(IntPtr srcPoints_mat_nativeObj, IntPtr dstPoints_mat_nativeObj, int method, double ransacReprojThreshold, IntPtr mask_nativeObj);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_findHomography_13(IntPtr srcPoints_mat_nativeObj, IntPtr dstPoints_mat_nativeObj, int method, double ransacReprojThreshold);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_findHomography_14(IntPtr srcPoints_mat_nativeObj, IntPtr dstPoints_mat_nativeObj, int method);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_findHomography_15(IntPtr srcPoints_mat_nativeObj, IntPtr dstPoints_mat_nativeObj);

        // C++:  Mat cv::findHomography(vector_Point2f srcPoints, vector_Point2f dstPoints, Mat& mask, UsacParams _params)
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_findHomography_16(IntPtr srcPoints_mat_nativeObj, IntPtr dstPoints_mat_nativeObj, IntPtr mask_nativeObj, IntPtr _params_nativeObj);

        // C++:  Vec3d cv::RQDecomp3x3(Mat src, Mat& mtxR, Mat& mtxQ, Mat& Qx = Mat(), Mat& Qy = Mat(), Mat& Qz = Mat())
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_RQDecomp3x3_10(IntPtr src_nativeObj, IntPtr mtxR_nativeObj, IntPtr mtxQ_nativeObj, IntPtr Qx_nativeObj, IntPtr Qy_nativeObj, IntPtr Qz_nativeObj, double[] retVal);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_RQDecomp3x3_11(IntPtr src_nativeObj, IntPtr mtxR_nativeObj, IntPtr mtxQ_nativeObj, IntPtr Qx_nativeObj, IntPtr Qy_nativeObj, double[] retVal);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_RQDecomp3x3_12(IntPtr src_nativeObj, IntPtr mtxR_nativeObj, IntPtr mtxQ_nativeObj, IntPtr Qx_nativeObj, double[] retVal);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_RQDecomp3x3_13(IntPtr src_nativeObj, IntPtr mtxR_nativeObj, IntPtr mtxQ_nativeObj, double[] retVal);

        // C++:  void cv::decomposeProjectionMatrix(Mat projMatrix, Mat& cameraMatrix, Mat& rotMatrix, Mat& transVect, Mat& rotMatrixX = Mat(), Mat& rotMatrixY = Mat(), Mat& rotMatrixZ = Mat(), Mat& eulerAngles = Mat())
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_decomposeProjectionMatrix_10(IntPtr projMatrix_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr rotMatrix_nativeObj, IntPtr transVect_nativeObj, IntPtr rotMatrixX_nativeObj, IntPtr rotMatrixY_nativeObj, IntPtr rotMatrixZ_nativeObj, IntPtr eulerAngles_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_decomposeProjectionMatrix_11(IntPtr projMatrix_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr rotMatrix_nativeObj, IntPtr transVect_nativeObj, IntPtr rotMatrixX_nativeObj, IntPtr rotMatrixY_nativeObj, IntPtr rotMatrixZ_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_decomposeProjectionMatrix_12(IntPtr projMatrix_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr rotMatrix_nativeObj, IntPtr transVect_nativeObj, IntPtr rotMatrixX_nativeObj, IntPtr rotMatrixY_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_decomposeProjectionMatrix_13(IntPtr projMatrix_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr rotMatrix_nativeObj, IntPtr transVect_nativeObj, IntPtr rotMatrixX_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_decomposeProjectionMatrix_14(IntPtr projMatrix_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr rotMatrix_nativeObj, IntPtr transVect_nativeObj);

        // C++:  void cv::matMulDeriv(Mat A, Mat B, Mat& dABdA, Mat& dABdB)
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_matMulDeriv_10(IntPtr A_nativeObj, IntPtr B_nativeObj, IntPtr dABdA_nativeObj, IntPtr dABdB_nativeObj);

        // C++:  void cv::composeRT(Mat rvec1, Mat tvec1, Mat rvec2, Mat tvec2, Mat& rvec3, Mat& tvec3, Mat& dr3dr1 = Mat(), Mat& dr3dt1 = Mat(), Mat& dr3dr2 = Mat(), Mat& dr3dt2 = Mat(), Mat& dt3dr1 = Mat(), Mat& dt3dt1 = Mat(), Mat& dt3dr2 = Mat(), Mat& dt3dt2 = Mat())
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_composeRT_10(IntPtr rvec1_nativeObj, IntPtr tvec1_nativeObj, IntPtr rvec2_nativeObj, IntPtr tvec2_nativeObj, IntPtr rvec3_nativeObj, IntPtr tvec3_nativeObj, IntPtr dr3dr1_nativeObj, IntPtr dr3dt1_nativeObj, IntPtr dr3dr2_nativeObj, IntPtr dr3dt2_nativeObj, IntPtr dt3dr1_nativeObj, IntPtr dt3dt1_nativeObj, IntPtr dt3dr2_nativeObj, IntPtr dt3dt2_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_composeRT_11(IntPtr rvec1_nativeObj, IntPtr tvec1_nativeObj, IntPtr rvec2_nativeObj, IntPtr tvec2_nativeObj, IntPtr rvec3_nativeObj, IntPtr tvec3_nativeObj, IntPtr dr3dr1_nativeObj, IntPtr dr3dt1_nativeObj, IntPtr dr3dr2_nativeObj, IntPtr dr3dt2_nativeObj, IntPtr dt3dr1_nativeObj, IntPtr dt3dt1_nativeObj, IntPtr dt3dr2_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_composeRT_12(IntPtr rvec1_nativeObj, IntPtr tvec1_nativeObj, IntPtr rvec2_nativeObj, IntPtr tvec2_nativeObj, IntPtr rvec3_nativeObj, IntPtr tvec3_nativeObj, IntPtr dr3dr1_nativeObj, IntPtr dr3dt1_nativeObj, IntPtr dr3dr2_nativeObj, IntPtr dr3dt2_nativeObj, IntPtr dt3dr1_nativeObj, IntPtr dt3dt1_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_composeRT_13(IntPtr rvec1_nativeObj, IntPtr tvec1_nativeObj, IntPtr rvec2_nativeObj, IntPtr tvec2_nativeObj, IntPtr rvec3_nativeObj, IntPtr tvec3_nativeObj, IntPtr dr3dr1_nativeObj, IntPtr dr3dt1_nativeObj, IntPtr dr3dr2_nativeObj, IntPtr dr3dt2_nativeObj, IntPtr dt3dr1_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_composeRT_14(IntPtr rvec1_nativeObj, IntPtr tvec1_nativeObj, IntPtr rvec2_nativeObj, IntPtr tvec2_nativeObj, IntPtr rvec3_nativeObj, IntPtr tvec3_nativeObj, IntPtr dr3dr1_nativeObj, IntPtr dr3dt1_nativeObj, IntPtr dr3dr2_nativeObj, IntPtr dr3dt2_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_composeRT_15(IntPtr rvec1_nativeObj, IntPtr tvec1_nativeObj, IntPtr rvec2_nativeObj, IntPtr tvec2_nativeObj, IntPtr rvec3_nativeObj, IntPtr tvec3_nativeObj, IntPtr dr3dr1_nativeObj, IntPtr dr3dt1_nativeObj, IntPtr dr3dr2_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_composeRT_16(IntPtr rvec1_nativeObj, IntPtr tvec1_nativeObj, IntPtr rvec2_nativeObj, IntPtr tvec2_nativeObj, IntPtr rvec3_nativeObj, IntPtr tvec3_nativeObj, IntPtr dr3dr1_nativeObj, IntPtr dr3dt1_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_composeRT_17(IntPtr rvec1_nativeObj, IntPtr tvec1_nativeObj, IntPtr rvec2_nativeObj, IntPtr tvec2_nativeObj, IntPtr rvec3_nativeObj, IntPtr tvec3_nativeObj, IntPtr dr3dr1_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_composeRT_18(IntPtr rvec1_nativeObj, IntPtr tvec1_nativeObj, IntPtr rvec2_nativeObj, IntPtr tvec2_nativeObj, IntPtr rvec3_nativeObj, IntPtr tvec3_nativeObj);

        // C++:  void cv::projectPoints(vector_Point3f objectPoints, Mat rvec, Mat tvec, Mat cameraMatrix, vector_double distCoeffs, vector_Point2f& imagePoints, Mat& jacobian = Mat(), double aspectRatio = 0)
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_projectPoints_10(IntPtr objectPoints_mat_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_mat_nativeObj, IntPtr imagePoints_mat_nativeObj, IntPtr jacobian_nativeObj, double aspectRatio);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_projectPoints_11(IntPtr objectPoints_mat_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_mat_nativeObj, IntPtr imagePoints_mat_nativeObj, IntPtr jacobian_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_projectPoints_12(IntPtr objectPoints_mat_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_mat_nativeObj, IntPtr imagePoints_mat_nativeObj);

        // C++:  void cv::projectPoints(Mat objectPoints, Mat rvec, Mat tvec, Mat cameraMatrix, Mat distCoeffs, Mat& imagePoints, Mat& dpdr, Mat& dpdt, Mat& dpdf = Mat(), Mat& dpdc = Mat(), Mat& dpdk = Mat(), Mat& dpdo = Mat(), double aspectRatio = 0.)
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_projectPointsSepJ_10(IntPtr objectPoints_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr imagePoints_nativeObj, IntPtr dpdr_nativeObj, IntPtr dpdt_nativeObj, IntPtr dpdf_nativeObj, IntPtr dpdc_nativeObj, IntPtr dpdk_nativeObj, IntPtr dpdo_nativeObj, double aspectRatio);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_projectPointsSepJ_11(IntPtr objectPoints_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr imagePoints_nativeObj, IntPtr dpdr_nativeObj, IntPtr dpdt_nativeObj, IntPtr dpdf_nativeObj, IntPtr dpdc_nativeObj, IntPtr dpdk_nativeObj, IntPtr dpdo_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_projectPointsSepJ_12(IntPtr objectPoints_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr imagePoints_nativeObj, IntPtr dpdr_nativeObj, IntPtr dpdt_nativeObj, IntPtr dpdf_nativeObj, IntPtr dpdc_nativeObj, IntPtr dpdk_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_projectPointsSepJ_13(IntPtr objectPoints_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr imagePoints_nativeObj, IntPtr dpdr_nativeObj, IntPtr dpdt_nativeObj, IntPtr dpdf_nativeObj, IntPtr dpdc_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_projectPointsSepJ_14(IntPtr objectPoints_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr imagePoints_nativeObj, IntPtr dpdr_nativeObj, IntPtr dpdt_nativeObj, IntPtr dpdf_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_projectPointsSepJ_15(IntPtr objectPoints_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr imagePoints_nativeObj, IntPtr dpdr_nativeObj, IntPtr dpdt_nativeObj);

        // C++:  bool cv::solvePnP(vector_Point3f objectPoints, vector_Point2f imagePoints, Mat cameraMatrix, vector_double distCoeffs, Mat& rvec, Mat& tvec, bool useExtrinsicGuess = false, int flags = SOLVEPNP_ITERATIVE)
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool geometry_Geometry_solvePnP_10(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints_mat_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_mat_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj, [MarshalAs(UnmanagedType.U1)] bool useExtrinsicGuess, int flags);
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool geometry_Geometry_solvePnP_11(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints_mat_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_mat_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj, [MarshalAs(UnmanagedType.U1)] bool useExtrinsicGuess);
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool geometry_Geometry_solvePnP_12(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints_mat_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_mat_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj);

        // C++:  bool cv::solvePnPRansac(vector_Point3f objectPoints, vector_Point2f imagePoints, Mat cameraMatrix, vector_double distCoeffs, Mat& rvec, Mat& tvec, bool useExtrinsicGuess = false, int iterationsCount = 100, float reprojectionError = 8.0, double confidence = 0.99, Mat& inliers = Mat(), int flags = SOLVEPNP_ITERATIVE)
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool geometry_Geometry_solvePnPRansac_10(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints_mat_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_mat_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj, [MarshalAs(UnmanagedType.U1)] bool useExtrinsicGuess, int iterationsCount, float reprojectionError, double confidence, IntPtr inliers_nativeObj, int flags);
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool geometry_Geometry_solvePnPRansac_11(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints_mat_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_mat_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj, [MarshalAs(UnmanagedType.U1)] bool useExtrinsicGuess, int iterationsCount, float reprojectionError, double confidence, IntPtr inliers_nativeObj);
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool geometry_Geometry_solvePnPRansac_12(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints_mat_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_mat_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj, [MarshalAs(UnmanagedType.U1)] bool useExtrinsicGuess, int iterationsCount, float reprojectionError, double confidence);
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool geometry_Geometry_solvePnPRansac_13(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints_mat_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_mat_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj, [MarshalAs(UnmanagedType.U1)] bool useExtrinsicGuess, int iterationsCount, float reprojectionError);
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool geometry_Geometry_solvePnPRansac_14(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints_mat_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_mat_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj, [MarshalAs(UnmanagedType.U1)] bool useExtrinsicGuess, int iterationsCount);
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool geometry_Geometry_solvePnPRansac_15(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints_mat_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_mat_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj, [MarshalAs(UnmanagedType.U1)] bool useExtrinsicGuess);
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool geometry_Geometry_solvePnPRansac_16(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints_mat_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_mat_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj);

        // C++:  bool cv::solvePnPRansac(vector_Point3f objectPoints, vector_Point2f imagePoints, Mat& cameraMatrix, vector_double distCoeffs, Mat& rvec, Mat& tvec, Mat& inliers, UsacParams _params = UsacParams())
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool geometry_Geometry_solvePnPRansac_17(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints_mat_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_mat_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj, IntPtr inliers_nativeObj, IntPtr _params_nativeObj);
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool geometry_Geometry_solvePnPRansac_18(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints_mat_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_mat_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj, IntPtr inliers_nativeObj);

        // C++:  int cv::solveP3P(Mat objectPoints, Mat imagePoints, Mat cameraMatrix, Mat distCoeffs, vector_Mat& rvecs, vector_Mat& tvecs, int flags)
        [DllImport(LIBNAME)]
        private static extern int geometry_Geometry_solveP3P_10(IntPtr objectPoints_nativeObj, IntPtr imagePoints_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr rvecs_mat_nativeObj, IntPtr tvecs_mat_nativeObj, int flags);

        // C++:  void cv::solvePnPRefineLM(Mat objectPoints, Mat imagePoints, Mat cameraMatrix, Mat distCoeffs, Mat& rvec, Mat& tvec, TermCriteria criteria = TermCriteria(TermCriteria::EPS + TermCriteria::COUNT, 20, FLT_EPSILON))
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_solvePnPRefineLM_10(IntPtr objectPoints_nativeObj, IntPtr imagePoints_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj, int criteria_type, int criteria_maxCount, double criteria_epsilon);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_solvePnPRefineLM_11(IntPtr objectPoints_nativeObj, IntPtr imagePoints_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj);

        // C++:  void cv::solvePnPRefineVVS(Mat objectPoints, Mat imagePoints, Mat cameraMatrix, Mat distCoeffs, Mat& rvec, Mat& tvec, TermCriteria criteria = TermCriteria(TermCriteria::EPS + TermCriteria::COUNT, 20, FLT_EPSILON), double VVSlambda = 1)
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_solvePnPRefineVVS_10(IntPtr objectPoints_nativeObj, IntPtr imagePoints_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj, int criteria_type, int criteria_maxCount, double criteria_epsilon, double VVSlambda);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_solvePnPRefineVVS_11(IntPtr objectPoints_nativeObj, IntPtr imagePoints_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj, int criteria_type, int criteria_maxCount, double criteria_epsilon);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_solvePnPRefineVVS_12(IntPtr objectPoints_nativeObj, IntPtr imagePoints_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj);

        // C++:  int cv::solvePnPGeneric(Mat objectPoints, Mat imagePoints, Mat cameraMatrix, Mat distCoeffs, vector_Mat& rvecs, vector_Mat& tvecs, bool useExtrinsicGuess = false, int flags = SOLVEPNP_ITERATIVE, Mat rvec = Mat(), Mat tvec = Mat(), Mat& reprojectionError = Mat())
        [DllImport(LIBNAME)]
        private static extern int geometry_Geometry_solvePnPGeneric_10(IntPtr objectPoints_nativeObj, IntPtr imagePoints_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr rvecs_mat_nativeObj, IntPtr tvecs_mat_nativeObj, [MarshalAs(UnmanagedType.U1)] bool useExtrinsicGuess, int flags, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj, IntPtr reprojectionError_nativeObj);
        [DllImport(LIBNAME)]
        private static extern int geometry_Geometry_solvePnPGeneric_11(IntPtr objectPoints_nativeObj, IntPtr imagePoints_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr rvecs_mat_nativeObj, IntPtr tvecs_mat_nativeObj, [MarshalAs(UnmanagedType.U1)] bool useExtrinsicGuess, int flags, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj);
        [DllImport(LIBNAME)]
        private static extern int geometry_Geometry_solvePnPGeneric_12(IntPtr objectPoints_nativeObj, IntPtr imagePoints_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr rvecs_mat_nativeObj, IntPtr tvecs_mat_nativeObj, [MarshalAs(UnmanagedType.U1)] bool useExtrinsicGuess, int flags, IntPtr rvec_nativeObj);
        [DllImport(LIBNAME)]
        private static extern int geometry_Geometry_solvePnPGeneric_13(IntPtr objectPoints_nativeObj, IntPtr imagePoints_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr rvecs_mat_nativeObj, IntPtr tvecs_mat_nativeObj, [MarshalAs(UnmanagedType.U1)] bool useExtrinsicGuess, int flags);
        [DllImport(LIBNAME)]
        private static extern int geometry_Geometry_solvePnPGeneric_14(IntPtr objectPoints_nativeObj, IntPtr imagePoints_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr rvecs_mat_nativeObj, IntPtr tvecs_mat_nativeObj, [MarshalAs(UnmanagedType.U1)] bool useExtrinsicGuess);
        [DllImport(LIBNAME)]
        private static extern int geometry_Geometry_solvePnPGeneric_15(IntPtr objectPoints_nativeObj, IntPtr imagePoints_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr rvecs_mat_nativeObj, IntPtr tvecs_mat_nativeObj);

        // C++:  void cv::convertPointsToHomogeneous(Mat src, Mat& dst, int dtype = -1)
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_convertPointsToHomogeneous_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, int dtype);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_convertPointsToHomogeneous_11(IntPtr src_nativeObj, IntPtr dst_nativeObj);

        // C++:  void cv::convertPointsFromHomogeneous(Mat src, Mat& dst, int dtype = -1)
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_convertPointsFromHomogeneous_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, int dtype);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_convertPointsFromHomogeneous_11(IntPtr src_nativeObj, IntPtr dst_nativeObj);

        // C++:  Mat cv::findFundamentalMat(vector_Point2f points1, vector_Point2f points2, int method, double ransacReprojThreshold, double confidence, int maxIters, Mat& mask = Mat())
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_findFundamentalMat_10(IntPtr points1_mat_nativeObj, IntPtr points2_mat_nativeObj, int method, double ransacReprojThreshold, double confidence, int maxIters, IntPtr mask_nativeObj);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_findFundamentalMat_11(IntPtr points1_mat_nativeObj, IntPtr points2_mat_nativeObj, int method, double ransacReprojThreshold, double confidence, int maxIters);

        // C++:  Mat cv::findFundamentalMat(vector_Point2f points1, vector_Point2f points2, int method = FM_RANSAC, double ransacReprojThreshold = 3., double confidence = 0.99, Mat& mask = Mat())
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_findFundamentalMat_12(IntPtr points1_mat_nativeObj, IntPtr points2_mat_nativeObj, int method, double ransacReprojThreshold, double confidence, IntPtr mask_nativeObj);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_findFundamentalMat_13(IntPtr points1_mat_nativeObj, IntPtr points2_mat_nativeObj, int method, double ransacReprojThreshold, double confidence);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_findFundamentalMat_14(IntPtr points1_mat_nativeObj, IntPtr points2_mat_nativeObj, int method, double ransacReprojThreshold);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_findFundamentalMat_15(IntPtr points1_mat_nativeObj, IntPtr points2_mat_nativeObj, int method);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_findFundamentalMat_16(IntPtr points1_mat_nativeObj, IntPtr points2_mat_nativeObj);

        // C++:  Mat cv::findFundamentalMat(vector_Point2f points1, vector_Point2f points2, Mat& mask, UsacParams _params)
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_findFundamentalMat_17(IntPtr points1_mat_nativeObj, IntPtr points2_mat_nativeObj, IntPtr mask_nativeObj, IntPtr _params_nativeObj);

        // C++:  Mat cv::findEssentialMat(Mat points1, Mat points2, Mat cameraMatrix, int method = RANSAC, double prob = 0.999, double threshold = 1.0, int maxIters = 1000, Mat& mask = Mat())
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_findEssentialMat_10(IntPtr points1_nativeObj, IntPtr points2_nativeObj, IntPtr cameraMatrix_nativeObj, int method, double prob, double threshold, int maxIters, IntPtr mask_nativeObj);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_findEssentialMat_11(IntPtr points1_nativeObj, IntPtr points2_nativeObj, IntPtr cameraMatrix_nativeObj, int method, double prob, double threshold, int maxIters);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_findEssentialMat_12(IntPtr points1_nativeObj, IntPtr points2_nativeObj, IntPtr cameraMatrix_nativeObj, int method, double prob, double threshold);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_findEssentialMat_13(IntPtr points1_nativeObj, IntPtr points2_nativeObj, IntPtr cameraMatrix_nativeObj, int method, double prob);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_findEssentialMat_14(IntPtr points1_nativeObj, IntPtr points2_nativeObj, IntPtr cameraMatrix_nativeObj, int method);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_findEssentialMat_15(IntPtr points1_nativeObj, IntPtr points2_nativeObj, IntPtr cameraMatrix_nativeObj);

        // C++:  Mat cv::findEssentialMat(Mat points1, Mat points2, double focal = 1.0, Point2d pp = Point2d(0, 0), int method = RANSAC, double prob = 0.999, double threshold = 1.0, int maxIters = 1000, Mat& mask = Mat())
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_findEssentialMat_16(IntPtr points1_nativeObj, IntPtr points2_nativeObj, double focal, double pp_x, double pp_y, int method, double prob, double threshold, int maxIters, IntPtr mask_nativeObj);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_findEssentialMat_17(IntPtr points1_nativeObj, IntPtr points2_nativeObj, double focal, double pp_x, double pp_y, int method, double prob, double threshold, int maxIters);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_findEssentialMat_18(IntPtr points1_nativeObj, IntPtr points2_nativeObj, double focal, double pp_x, double pp_y, int method, double prob, double threshold);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_findEssentialMat_19(IntPtr points1_nativeObj, IntPtr points2_nativeObj, double focal, double pp_x, double pp_y, int method, double prob);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_findEssentialMat_110(IntPtr points1_nativeObj, IntPtr points2_nativeObj, double focal, double pp_x, double pp_y, int method);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_findEssentialMat_111(IntPtr points1_nativeObj, IntPtr points2_nativeObj, double focal, double pp_x, double pp_y);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_findEssentialMat_112(IntPtr points1_nativeObj, IntPtr points2_nativeObj, double focal);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_findEssentialMat_113(IntPtr points1_nativeObj, IntPtr points2_nativeObj);

        // C++:  Mat cv::findEssentialMat(Mat points1, Mat points2, Mat cameraMatrix1, Mat distCoeffs1, Mat cameraMatrix2, Mat distCoeffs2, int method = RANSAC, double prob = 0.999, double threshold = 1.0, Mat& mask = Mat())
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_findEssentialMat_114(IntPtr points1_nativeObj, IntPtr points2_nativeObj, IntPtr cameraMatrix1_nativeObj, IntPtr distCoeffs1_nativeObj, IntPtr cameraMatrix2_nativeObj, IntPtr distCoeffs2_nativeObj, int method, double prob, double threshold, IntPtr mask_nativeObj);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_findEssentialMat_115(IntPtr points1_nativeObj, IntPtr points2_nativeObj, IntPtr cameraMatrix1_nativeObj, IntPtr distCoeffs1_nativeObj, IntPtr cameraMatrix2_nativeObj, IntPtr distCoeffs2_nativeObj, int method, double prob, double threshold);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_findEssentialMat_116(IntPtr points1_nativeObj, IntPtr points2_nativeObj, IntPtr cameraMatrix1_nativeObj, IntPtr distCoeffs1_nativeObj, IntPtr cameraMatrix2_nativeObj, IntPtr distCoeffs2_nativeObj, int method, double prob);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_findEssentialMat_117(IntPtr points1_nativeObj, IntPtr points2_nativeObj, IntPtr cameraMatrix1_nativeObj, IntPtr distCoeffs1_nativeObj, IntPtr cameraMatrix2_nativeObj, IntPtr distCoeffs2_nativeObj, int method);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_findEssentialMat_118(IntPtr points1_nativeObj, IntPtr points2_nativeObj, IntPtr cameraMatrix1_nativeObj, IntPtr distCoeffs1_nativeObj, IntPtr cameraMatrix2_nativeObj, IntPtr distCoeffs2_nativeObj);

        // C++:  Mat cv::findEssentialMat(Mat points1, Mat points2, Mat cameraMatrix1, Mat cameraMatrix2, Mat dist_coeff1, Mat dist_coeff2, Mat& mask, UsacParams _params)
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_findEssentialMat_119(IntPtr points1_nativeObj, IntPtr points2_nativeObj, IntPtr cameraMatrix1_nativeObj, IntPtr cameraMatrix2_nativeObj, IntPtr dist_coeff1_nativeObj, IntPtr dist_coeff2_nativeObj, IntPtr mask_nativeObj, IntPtr _params_nativeObj);

        // C++:  void cv::decomposeEssentialMat(Mat E, Mat& R1, Mat& R2, Mat& t)
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_decomposeEssentialMat_10(IntPtr E_nativeObj, IntPtr R1_nativeObj, IntPtr R2_nativeObj, IntPtr t_nativeObj);

        // C++:  int cv::recoverPose(Mat points1, Mat points2, Mat cameraMatrix1, Mat distCoeffs1, Mat cameraMatrix2, Mat distCoeffs2, Mat& E, Mat& R, Mat& t, int method = cv::RANSAC, double prob = 0.999, double threshold = 1.0, Mat& mask = Mat())
        [DllImport(LIBNAME)]
        private static extern int geometry_Geometry_recoverPose_10(IntPtr points1_nativeObj, IntPtr points2_nativeObj, IntPtr cameraMatrix1_nativeObj, IntPtr distCoeffs1_nativeObj, IntPtr cameraMatrix2_nativeObj, IntPtr distCoeffs2_nativeObj, IntPtr E_nativeObj, IntPtr R_nativeObj, IntPtr t_nativeObj, int method, double prob, double threshold, IntPtr mask_nativeObj);
        [DllImport(LIBNAME)]
        private static extern int geometry_Geometry_recoverPose_11(IntPtr points1_nativeObj, IntPtr points2_nativeObj, IntPtr cameraMatrix1_nativeObj, IntPtr distCoeffs1_nativeObj, IntPtr cameraMatrix2_nativeObj, IntPtr distCoeffs2_nativeObj, IntPtr E_nativeObj, IntPtr R_nativeObj, IntPtr t_nativeObj, int method, double prob, double threshold);
        [DllImport(LIBNAME)]
        private static extern int geometry_Geometry_recoverPose_12(IntPtr points1_nativeObj, IntPtr points2_nativeObj, IntPtr cameraMatrix1_nativeObj, IntPtr distCoeffs1_nativeObj, IntPtr cameraMatrix2_nativeObj, IntPtr distCoeffs2_nativeObj, IntPtr E_nativeObj, IntPtr R_nativeObj, IntPtr t_nativeObj, int method, double prob);
        [DllImport(LIBNAME)]
        private static extern int geometry_Geometry_recoverPose_13(IntPtr points1_nativeObj, IntPtr points2_nativeObj, IntPtr cameraMatrix1_nativeObj, IntPtr distCoeffs1_nativeObj, IntPtr cameraMatrix2_nativeObj, IntPtr distCoeffs2_nativeObj, IntPtr E_nativeObj, IntPtr R_nativeObj, IntPtr t_nativeObj, int method);
        [DllImport(LIBNAME)]
        private static extern int geometry_Geometry_recoverPose_14(IntPtr points1_nativeObj, IntPtr points2_nativeObj, IntPtr cameraMatrix1_nativeObj, IntPtr distCoeffs1_nativeObj, IntPtr cameraMatrix2_nativeObj, IntPtr distCoeffs2_nativeObj, IntPtr E_nativeObj, IntPtr R_nativeObj, IntPtr t_nativeObj);

        // C++:  int cv::recoverPose(Mat E, Mat points1, Mat points2, Mat cameraMatrix, Mat& R, Mat& t, Mat& mask = Mat())
        [DllImport(LIBNAME)]
        private static extern int geometry_Geometry_recoverPose_15(IntPtr E_nativeObj, IntPtr points1_nativeObj, IntPtr points2_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr R_nativeObj, IntPtr t_nativeObj, IntPtr mask_nativeObj);
        [DllImport(LIBNAME)]
        private static extern int geometry_Geometry_recoverPose_16(IntPtr E_nativeObj, IntPtr points1_nativeObj, IntPtr points2_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr R_nativeObj, IntPtr t_nativeObj);

        // C++:  int cv::recoverPose(Mat E, Mat points1, Mat points2, Mat& R, Mat& t, double focal = 1.0, Point2d pp = Point2d(0, 0), Mat& mask = Mat())
        [DllImport(LIBNAME)]
        private static extern int geometry_Geometry_recoverPose_17(IntPtr E_nativeObj, IntPtr points1_nativeObj, IntPtr points2_nativeObj, IntPtr R_nativeObj, IntPtr t_nativeObj, double focal, double pp_x, double pp_y, IntPtr mask_nativeObj);
        [DllImport(LIBNAME)]
        private static extern int geometry_Geometry_recoverPose_18(IntPtr E_nativeObj, IntPtr points1_nativeObj, IntPtr points2_nativeObj, IntPtr R_nativeObj, IntPtr t_nativeObj, double focal, double pp_x, double pp_y);
        [DllImport(LIBNAME)]
        private static extern int geometry_Geometry_recoverPose_19(IntPtr E_nativeObj, IntPtr points1_nativeObj, IntPtr points2_nativeObj, IntPtr R_nativeObj, IntPtr t_nativeObj, double focal);
        [DllImport(LIBNAME)]
        private static extern int geometry_Geometry_recoverPose_110(IntPtr E_nativeObj, IntPtr points1_nativeObj, IntPtr points2_nativeObj, IntPtr R_nativeObj, IntPtr t_nativeObj);

        // C++:  int cv::recoverPose(Mat E, Mat points1, Mat points2, Mat cameraMatrix, Mat& R, Mat& t, double distanceThresh, Mat& mask = Mat(), Mat& triangulatedPoints = Mat())
        [DllImport(LIBNAME)]
        private static extern int geometry_Geometry_recoverPose_111(IntPtr E_nativeObj, IntPtr points1_nativeObj, IntPtr points2_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr R_nativeObj, IntPtr t_nativeObj, double distanceThresh, IntPtr mask_nativeObj, IntPtr triangulatedPoints_nativeObj);
        [DllImport(LIBNAME)]
        private static extern int geometry_Geometry_recoverPose_112(IntPtr E_nativeObj, IntPtr points1_nativeObj, IntPtr points2_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr R_nativeObj, IntPtr t_nativeObj, double distanceThresh, IntPtr mask_nativeObj);
        [DllImport(LIBNAME)]
        private static extern int geometry_Geometry_recoverPose_113(IntPtr E_nativeObj, IntPtr points1_nativeObj, IntPtr points2_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr R_nativeObj, IntPtr t_nativeObj, double distanceThresh);

        // C++:  void cv::computeCorrespondEpilines(Mat points, int whichImage, Mat F, Mat& lines)
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_computeCorrespondEpilines_10(IntPtr points_nativeObj, int whichImage, IntPtr F_nativeObj, IntPtr lines_nativeObj);

        // C++:  void cv::triangulatePoints(Mat projMatr1, Mat projMatr2, Mat projPoints1, Mat projPoints2, Mat& points4D)
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_triangulatePoints_10(IntPtr projMatr1_nativeObj, IntPtr projMatr2_nativeObj, IntPtr projPoints1_nativeObj, IntPtr projPoints2_nativeObj, IntPtr points4D_nativeObj);

        // C++:  void cv::correctMatches(Mat F, Mat points1, Mat points2, Mat& newPoints1, Mat& newPoints2)
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_correctMatches_10(IntPtr F_nativeObj, IntPtr points1_nativeObj, IntPtr points2_nativeObj, IntPtr newPoints1_nativeObj, IntPtr newPoints2_nativeObj);

        // C++:  double cv::sampsonDistance(Mat pt1, Mat pt2, Mat F)
        [DllImport(LIBNAME)]
        private static extern double geometry_Geometry_sampsonDistance_10(IntPtr pt1_nativeObj, IntPtr pt2_nativeObj, IntPtr F_nativeObj);

        // C++:  bool cv::estimateAffine3D(Mat src, Mat dst, Mat& _out, Mat& inliers, double ransacThreshold = 3, double confidence = 0.99)
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool geometry_Geometry_estimateAffine3D_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr _out_nativeObj, IntPtr inliers_nativeObj, double ransacThreshold, double confidence);
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool geometry_Geometry_estimateAffine3D_11(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr _out_nativeObj, IntPtr inliers_nativeObj, double ransacThreshold);
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool geometry_Geometry_estimateAffine3D_12(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr _out_nativeObj, IntPtr inliers_nativeObj);

        // C++:  Mat cv::estimateAffine3D(Mat src, Mat dst, double* scale = nullptr, bool force_rotation = true)
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_estimateAffine3D_13(IntPtr src_nativeObj, IntPtr dst_nativeObj, double[] scale_out, [MarshalAs(UnmanagedType.U1)] bool force_rotation);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_estimateAffine3D_14(IntPtr src_nativeObj, IntPtr dst_nativeObj, double[] scale_out);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_estimateAffine3D_15(IntPtr src_nativeObj, IntPtr dst_nativeObj);

        // C++:  bool cv::estimateTranslation3D(Mat src, Mat dst, Mat& _out, Mat& inliers, double ransacThreshold = 3, double confidence = 0.99)
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool geometry_Geometry_estimateTranslation3D_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr _out_nativeObj, IntPtr inliers_nativeObj, double ransacThreshold, double confidence);
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool geometry_Geometry_estimateTranslation3D_11(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr _out_nativeObj, IntPtr inliers_nativeObj, double ransacThreshold);
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool geometry_Geometry_estimateTranslation3D_12(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr _out_nativeObj, IntPtr inliers_nativeObj);

        // C++:  Mat cv::estimateAffine2D(Mat from, Mat to, Mat& inliers = Mat(), int method = RANSAC, double ransacReprojThreshold = 3, size_t maxIters = 2000, double confidence = 0.99, size_t refineIters = 10)
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_estimateAffine2D_10(IntPtr from_nativeObj, IntPtr to_nativeObj, IntPtr inliers_nativeObj, int method, double ransacReprojThreshold, long maxIters, double confidence, long refineIters);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_estimateAffine2D_11(IntPtr from_nativeObj, IntPtr to_nativeObj, IntPtr inliers_nativeObj, int method, double ransacReprojThreshold, long maxIters, double confidence);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_estimateAffine2D_12(IntPtr from_nativeObj, IntPtr to_nativeObj, IntPtr inliers_nativeObj, int method, double ransacReprojThreshold, long maxIters);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_estimateAffine2D_13(IntPtr from_nativeObj, IntPtr to_nativeObj, IntPtr inliers_nativeObj, int method, double ransacReprojThreshold);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_estimateAffine2D_14(IntPtr from_nativeObj, IntPtr to_nativeObj, IntPtr inliers_nativeObj, int method);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_estimateAffine2D_15(IntPtr from_nativeObj, IntPtr to_nativeObj, IntPtr inliers_nativeObj);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_estimateAffine2D_16(IntPtr from_nativeObj, IntPtr to_nativeObj);

        // C++:  Mat cv::estimateAffine2D(Mat pts1, Mat pts2, Mat& inliers, UsacParams _params)
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_estimateAffine2D_17(IntPtr pts1_nativeObj, IntPtr pts2_nativeObj, IntPtr inliers_nativeObj, IntPtr _params_nativeObj);

        // C++:  Mat cv::estimateAffinePartial2D(Mat from, Mat to, Mat& inliers = Mat(), int method = RANSAC, double ransacReprojThreshold = 3, size_t maxIters = 2000, double confidence = 0.99, size_t refineIters = 10)
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_estimateAffinePartial2D_10(IntPtr from_nativeObj, IntPtr to_nativeObj, IntPtr inliers_nativeObj, int method, double ransacReprojThreshold, long maxIters, double confidence, long refineIters);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_estimateAffinePartial2D_11(IntPtr from_nativeObj, IntPtr to_nativeObj, IntPtr inliers_nativeObj, int method, double ransacReprojThreshold, long maxIters, double confidence);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_estimateAffinePartial2D_12(IntPtr from_nativeObj, IntPtr to_nativeObj, IntPtr inliers_nativeObj, int method, double ransacReprojThreshold, long maxIters);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_estimateAffinePartial2D_13(IntPtr from_nativeObj, IntPtr to_nativeObj, IntPtr inliers_nativeObj, int method, double ransacReprojThreshold);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_estimateAffinePartial2D_14(IntPtr from_nativeObj, IntPtr to_nativeObj, IntPtr inliers_nativeObj, int method);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_estimateAffinePartial2D_15(IntPtr from_nativeObj, IntPtr to_nativeObj, IntPtr inliers_nativeObj);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_estimateAffinePartial2D_16(IntPtr from_nativeObj, IntPtr to_nativeObj);

        // C++:  Vec2d cv::estimateTranslation2D(Mat from, Mat to, Mat& inliers = Mat(), int method = RANSAC, double ransacReprojThreshold = 3, size_t maxIters = 2000, double confidence = 0.99, size_t refineIters = 0)
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_estimateTranslation2D_10(IntPtr from_nativeObj, IntPtr to_nativeObj, IntPtr inliers_nativeObj, int method, double ransacReprojThreshold, long maxIters, double confidence, long refineIters, double[] retVal);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_estimateTranslation2D_11(IntPtr from_nativeObj, IntPtr to_nativeObj, IntPtr inliers_nativeObj, int method, double ransacReprojThreshold, long maxIters, double confidence, double[] retVal);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_estimateTranslation2D_12(IntPtr from_nativeObj, IntPtr to_nativeObj, IntPtr inliers_nativeObj, int method, double ransacReprojThreshold, long maxIters, double[] retVal);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_estimateTranslation2D_13(IntPtr from_nativeObj, IntPtr to_nativeObj, IntPtr inliers_nativeObj, int method, double ransacReprojThreshold, double[] retVal);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_estimateTranslation2D_14(IntPtr from_nativeObj, IntPtr to_nativeObj, IntPtr inliers_nativeObj, int method, double[] retVal);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_estimateTranslation2D_15(IntPtr from_nativeObj, IntPtr to_nativeObj, IntPtr inliers_nativeObj, double[] retVal);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_estimateTranslation2D_16(IntPtr from_nativeObj, IntPtr to_nativeObj, double[] retVal);

        // C++:  int cv::decomposeHomographyMat(Mat H, Mat K, vector_Mat& rotations, vector_Mat& translations, vector_Mat& normals)
        [DllImport(LIBNAME)]
        private static extern int geometry_Geometry_decomposeHomographyMat_10(IntPtr H_nativeObj, IntPtr K_nativeObj, IntPtr rotations_mat_nativeObj, IntPtr translations_mat_nativeObj, IntPtr normals_mat_nativeObj);

        // C++:  void cv::filterHomographyDecompByVisibleRefpoints(vector_Mat rotations, vector_Mat normals, Mat beforePoints, Mat afterPoints, Mat& possibleSolutions, Mat pointsMask = Mat())
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_filterHomographyDecompByVisibleRefpoints_10(IntPtr rotations_mat_nativeObj, IntPtr normals_mat_nativeObj, IntPtr beforePoints_nativeObj, IntPtr afterPoints_nativeObj, IntPtr possibleSolutions_nativeObj, IntPtr pointsMask_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_filterHomographyDecompByVisibleRefpoints_11(IntPtr rotations_mat_nativeObj, IntPtr normals_mat_nativeObj, IntPtr beforePoints_nativeObj, IntPtr afterPoints_nativeObj, IntPtr possibleSolutions_nativeObj);

        // C++:  void cv::calibrationMatrixValues(Mat cameraMatrix, Size imageSize, double apertureWidth, double apertureHeight, double& fovx, double& fovy, double& focalLength, Point2d& principalPoint, double& aspectRatio)
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_calibrationMatrixValues_10(IntPtr cameraMatrix_nativeObj, double imageSize_width, double imageSize_height, double apertureWidth, double apertureHeight, double[] fovx_out, double[] fovy_out, double[] focalLength_out, double[] principalPoint_out, double[] aspectRatio_out);

        // C++:  Mat cv::getDefaultNewCameraMatrix(Mat cameraMatrix, Size imgsize = Size(), bool centerPrincipalPoint = false)
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_getDefaultNewCameraMatrix_10(IntPtr cameraMatrix_nativeObj, double imgsize_width, double imgsize_height, [MarshalAs(UnmanagedType.U1)] bool centerPrincipalPoint);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_getDefaultNewCameraMatrix_11(IntPtr cameraMatrix_nativeObj, double imgsize_width, double imgsize_height);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_getDefaultNewCameraMatrix_12(IntPtr cameraMatrix_nativeObj);

        // C++:  Mat cv::getOptimalNewCameraMatrix(Mat cameraMatrix, Mat distCoeffs, Size imageSize, double alpha, Size newImgSize = Size(), Rect* validPixROI = 0, bool centerPrincipalPoint = false)
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_getOptimalNewCameraMatrix_10(IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, double imageSize_width, double imageSize_height, double alpha, double newImgSize_width, double newImgSize_height, double[] validPixROI_out, [MarshalAs(UnmanagedType.U1)] bool centerPrincipalPoint);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_getOptimalNewCameraMatrix_11(IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, double imageSize_width, double imageSize_height, double alpha, double newImgSize_width, double newImgSize_height, double[] validPixROI_out);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_getOptimalNewCameraMatrix_12(IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, double imageSize_width, double imageSize_height, double alpha, double newImgSize_width, double newImgSize_height);
        [DllImport(LIBNAME)]
        private static extern IntPtr geometry_Geometry_getOptimalNewCameraMatrix_13(IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, double imageSize_width, double imageSize_height, double alpha);

        // C++:  void cv::undistortPoints(vector_Point2f src, vector_Point2f& dst, Mat cameraMatrix, Mat distCoeffs, Mat R = Mat(), Mat P = Mat(), TermCriteria criteria = TermCriteria(TermCriteria::MAX_ITER, 5, 0.01))
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_undistortPoints_10(IntPtr src_mat_nativeObj, IntPtr dst_mat_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr R_nativeObj, IntPtr P_nativeObj, int criteria_type, int criteria_maxCount, double criteria_epsilon);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_undistortPoints_11(IntPtr src_mat_nativeObj, IntPtr dst_mat_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr R_nativeObj, IntPtr P_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_undistortPoints_12(IntPtr src_mat_nativeObj, IntPtr dst_mat_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr R_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_undistortPoints_13(IntPtr src_mat_nativeObj, IntPtr dst_mat_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj);

        // C++:  void cv::undistortImagePoints(Mat src, Mat& dst, Mat cameraMatrix, Mat distCoeffs, TermCriteria criteria = TermCriteria(TermCriteria::MAX_ITER, 5, 0.01))
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_undistortImagePoints_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, int criteria_type, int criteria_maxCount, double criteria_epsilon);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_undistortImagePoints_11(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj);

        // C++:  void cv::fisheye::projectPoints(Mat objectPoints, Mat& imagePoints, Mat rvec, Mat tvec, Mat K, Mat D, double alpha = 0, Mat& jacobian = Mat())
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_fisheye_1projectPoints_10(IntPtr objectPoints_nativeObj, IntPtr imagePoints_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj, IntPtr K_nativeObj, IntPtr D_nativeObj, double alpha, IntPtr jacobian_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_fisheye_1projectPoints_11(IntPtr objectPoints_nativeObj, IntPtr imagePoints_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj, IntPtr K_nativeObj, IntPtr D_nativeObj, double alpha);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_fisheye_1projectPoints_12(IntPtr objectPoints_nativeObj, IntPtr imagePoints_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj, IntPtr K_nativeObj, IntPtr D_nativeObj);

        // C++:  void cv::fisheye::distortPoints(Mat undistorted, Mat& distorted, Mat K, Mat D, double alpha = 0)
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_fisheye_1distortPoints_10(IntPtr undistorted_nativeObj, IntPtr distorted_nativeObj, IntPtr K_nativeObj, IntPtr D_nativeObj, double alpha);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_fisheye_1distortPoints_11(IntPtr undistorted_nativeObj, IntPtr distorted_nativeObj, IntPtr K_nativeObj, IntPtr D_nativeObj);

        // C++:  void cv::fisheye::distortPoints(Mat undistorted, Mat& distorted, Mat Kundistorted, Mat K, Mat D, double alpha = 0)
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_fisheye_1distortPoints_12(IntPtr undistorted_nativeObj, IntPtr distorted_nativeObj, IntPtr Kundistorted_nativeObj, IntPtr K_nativeObj, IntPtr D_nativeObj, double alpha);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_fisheye_1distortPoints_13(IntPtr undistorted_nativeObj, IntPtr distorted_nativeObj, IntPtr Kundistorted_nativeObj, IntPtr K_nativeObj, IntPtr D_nativeObj);

        // C++:  void cv::fisheye::undistortPoints(Mat distorted, Mat& undistorted, Mat K, Mat D, Mat R = Mat(), Mat P = Mat(), TermCriteria criteria = TermCriteria(TermCriteria::MAX_ITER + TermCriteria::EPS, 10, 1e-8))
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_fisheye_1undistortPoints_10(IntPtr distorted_nativeObj, IntPtr undistorted_nativeObj, IntPtr K_nativeObj, IntPtr D_nativeObj, IntPtr R_nativeObj, IntPtr P_nativeObj, int criteria_type, int criteria_maxCount, double criteria_epsilon);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_fisheye_1undistortPoints_11(IntPtr distorted_nativeObj, IntPtr undistorted_nativeObj, IntPtr K_nativeObj, IntPtr D_nativeObj, IntPtr R_nativeObj, IntPtr P_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_fisheye_1undistortPoints_12(IntPtr distorted_nativeObj, IntPtr undistorted_nativeObj, IntPtr K_nativeObj, IntPtr D_nativeObj, IntPtr R_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_fisheye_1undistortPoints_13(IntPtr distorted_nativeObj, IntPtr undistorted_nativeObj, IntPtr K_nativeObj, IntPtr D_nativeObj);

        // C++:  void cv::fisheye::estimateNewCameraMatrixForUndistortRectify(Mat K, Mat D, Size image_size, Mat R, Mat& P, double balance = 0.0, Size new_size = Size(), double fov_scale = 1.0)
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_fisheye_1estimateNewCameraMatrixForUndistortRectify_10(IntPtr K_nativeObj, IntPtr D_nativeObj, double image_size_width, double image_size_height, IntPtr R_nativeObj, IntPtr P_nativeObj, double balance, double new_size_width, double new_size_height, double fov_scale);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_fisheye_1estimateNewCameraMatrixForUndistortRectify_11(IntPtr K_nativeObj, IntPtr D_nativeObj, double image_size_width, double image_size_height, IntPtr R_nativeObj, IntPtr P_nativeObj, double balance, double new_size_width, double new_size_height);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_fisheye_1estimateNewCameraMatrixForUndistortRectify_12(IntPtr K_nativeObj, IntPtr D_nativeObj, double image_size_width, double image_size_height, IntPtr R_nativeObj, IntPtr P_nativeObj, double balance);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_fisheye_1estimateNewCameraMatrixForUndistortRectify_13(IntPtr K_nativeObj, IntPtr D_nativeObj, double image_size_width, double image_size_height, IntPtr R_nativeObj, IntPtr P_nativeObj);

        // C++:  bool cv::fisheye::solvePnP(Mat objectPoints, Mat imagePoints, Mat cameraMatrix, Mat distCoeffs, Mat& rvec, Mat& tvec, bool useExtrinsicGuess = false, int flags = SOLVEPNP_ITERATIVE, TermCriteria criteria = TermCriteria(TermCriteria::MAX_ITER + TermCriteria::EPS, 10, 1e-8))
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool geometry_Geometry_fisheye_1solvePnP_10(IntPtr objectPoints_nativeObj, IntPtr imagePoints_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj, [MarshalAs(UnmanagedType.U1)] bool useExtrinsicGuess, int flags, int criteria_type, int criteria_maxCount, double criteria_epsilon);
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool geometry_Geometry_fisheye_1solvePnP_11(IntPtr objectPoints_nativeObj, IntPtr imagePoints_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj, [MarshalAs(UnmanagedType.U1)] bool useExtrinsicGuess, int flags);
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool geometry_Geometry_fisheye_1solvePnP_12(IntPtr objectPoints_nativeObj, IntPtr imagePoints_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj, [MarshalAs(UnmanagedType.U1)] bool useExtrinsicGuess);
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool geometry_Geometry_fisheye_1solvePnP_13(IntPtr objectPoints_nativeObj, IntPtr imagePoints_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj);

        // C++:  bool cv::fisheye::solvePnPRansac(Mat objectPoints, Mat imagePoints, Mat cameraMatrix, Mat distCoeffs, Mat& rvec, Mat& tvec, bool useExtrinsicGuess = false, int iterationsCount = 100, float reprojectionError = 8.0, double confidence = 0.99, Mat& inliers = Mat(), int flags = SOLVEPNP_ITERATIVE, TermCriteria criteria = TermCriteria(TermCriteria::MAX_ITER + TermCriteria::EPS, 10, 1e-8))
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool geometry_Geometry_fisheye_1solvePnPRansac_10(IntPtr objectPoints_nativeObj, IntPtr imagePoints_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj, [MarshalAs(UnmanagedType.U1)] bool useExtrinsicGuess, int iterationsCount, float reprojectionError, double confidence, IntPtr inliers_nativeObj, int flags, int criteria_type, int criteria_maxCount, double criteria_epsilon);
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool geometry_Geometry_fisheye_1solvePnPRansac_11(IntPtr objectPoints_nativeObj, IntPtr imagePoints_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj, [MarshalAs(UnmanagedType.U1)] bool useExtrinsicGuess, int iterationsCount, float reprojectionError, double confidence, IntPtr inliers_nativeObj, int flags);
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool geometry_Geometry_fisheye_1solvePnPRansac_12(IntPtr objectPoints_nativeObj, IntPtr imagePoints_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj, [MarshalAs(UnmanagedType.U1)] bool useExtrinsicGuess, int iterationsCount, float reprojectionError, double confidence, IntPtr inliers_nativeObj);
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool geometry_Geometry_fisheye_1solvePnPRansac_13(IntPtr objectPoints_nativeObj, IntPtr imagePoints_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj, [MarshalAs(UnmanagedType.U1)] bool useExtrinsicGuess, int iterationsCount, float reprojectionError, double confidence);
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool geometry_Geometry_fisheye_1solvePnPRansac_14(IntPtr objectPoints_nativeObj, IntPtr imagePoints_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj, [MarshalAs(UnmanagedType.U1)] bool useExtrinsicGuess, int iterationsCount, float reprojectionError);
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool geometry_Geometry_fisheye_1solvePnPRansac_15(IntPtr objectPoints_nativeObj, IntPtr imagePoints_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj, [MarshalAs(UnmanagedType.U1)] bool useExtrinsicGuess, int iterationsCount);
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool geometry_Geometry_fisheye_1solvePnPRansac_16(IntPtr objectPoints_nativeObj, IntPtr imagePoints_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj, [MarshalAs(UnmanagedType.U1)] bool useExtrinsicGuess);
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool geometry_Geometry_fisheye_1solvePnPRansac_17(IntPtr objectPoints_nativeObj, IntPtr imagePoints_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj);

        // C++:  void cv::normalEstimate(Mat& normals, Mat& curvatures, Mat input_pts, vector_Mat nn_idx, int max_neighbor_num = 0)
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_normalEstimate_10(IntPtr normals_nativeObj, IntPtr curvatures_nativeObj, IntPtr input_pts_nativeObj, IntPtr nn_idx_mat_nativeObj, int max_neighbor_num);
        [DllImport(LIBNAME)]
        private static extern void geometry_Geometry_normalEstimate_11(IntPtr normals_nativeObj, IntPtr curvatures_nativeObj, IntPtr input_pts_nativeObj, IntPtr nn_idx_mat_nativeObj);

    }
}
