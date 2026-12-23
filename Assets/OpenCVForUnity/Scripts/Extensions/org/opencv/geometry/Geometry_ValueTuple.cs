
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.ImgprocModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.GeometryModule
{
    public partial class Geometry
    {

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
        public static (double x, double y, double width, double height, double angle) minAreaRectAsValueTuple(MatOfPoint2f points)
        {
            points?.ThrowIfDisposed();
            Mat points_mat = points;
            double[] tmpArray = new double[5];
            geometry_Geometry_minAreaRect_10(points_mat._nativeObj, tmpArray);
            (double x, double y, double width, double height, double angle) retVal = (tmpArray[0], tmpArray[1], tmpArray[2], tmpArray[3], tmpArray[4]);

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
        public static void boxPoints(in (double x, double y, double width, double height, double angle) box, Mat points)
        {
            points?.ThrowIfDisposed();

            geometry_Geometry_boxPoints_10(box.x, box.y, box.width, box.height, box.angle, points._nativeObj);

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
        public static void minEnclosingCircle(MatOfPoint2f points, out (double x, double y) center, float[] radius)
        {
            points?.ThrowIfDisposed();
            Mat points_mat = points;
            double[] center_out = new double[2];
            double[] radius_out = new double[1];
            geometry_Geometry_minEnclosingCircle_10(points_mat._nativeObj, center_out, radius_out);
            { center.x = center_out[0]; center.y = center_out[1]; }
            if (radius != null)
            {
                radius[0] = (float)radius_out[0];
            }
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
        public static (double m00, double m10, double m01, double m20, double m11, double m02, double m30, double m21, double m12, double m03) momentsAsValueTuple(Mat array, bool binaryImage)
        {
            array?.ThrowIfDisposed();

            double[] tmpArray = new double[10];
            geometry_Geometry_moments_10(array._nativeObj, binaryImage, tmpArray);
            (double m00, double m10, double m01, double m20, double m11, double m02, double m30, double m21, double m12, double m03) retVal = (tmpArray[0], tmpArray[1], tmpArray[2], tmpArray[3], tmpArray[4], tmpArray[5], tmpArray[6], tmpArray[7], tmpArray[8], tmpArray[9]);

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
        public static (double m00, double m10, double m01, double m20, double m11, double m02, double m30, double m21, double m12, double m03) momentsAsValueTuple(Mat array)
        {
            array?.ThrowIfDisposed();

            double[] tmpArray = new double[10];
            geometry_Geometry_moments_11(array._nativeObj, tmpArray);
            (double m00, double m10, double m01, double m20, double m11, double m02, double m30, double m21, double m12, double m03) retVal = (tmpArray[0], tmpArray[1], tmpArray[2], tmpArray[3], tmpArray[4], tmpArray[5], tmpArray[6], tmpArray[7], tmpArray[8], tmpArray[9]);

            return retVal;
        }

        //
        // C++:  void cv::HuMoments(Moments m, Mat& hu)
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static void HuMoments(in (double m00, double m10, double m01, double m20, double m11, double m02, double m30, double m21, double m12, double m03) m, Mat hu)
        {
            hu?.ThrowIfDisposed();

            geometry_Geometry_HuMoments_10(m.m00, m.m10, m.m01, m.m20, m.m11, m.m02, m.m30, m.m21, m.m12, m.m03, hu._nativeObj);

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
        public static (double x, double y, double width, double height, double angle) fitEllipseAsValueTuple(MatOfPoint2f points)
        {
            points?.ThrowIfDisposed();
            Mat points_mat = points;
            double[] tmpArray = new double[5];
            geometry_Geometry_fitEllipse_10(points_mat._nativeObj, tmpArray);
            (double x, double y, double width, double height, double angle) retVal = (tmpArray[0], tmpArray[1], tmpArray[2], tmpArray[3], tmpArray[4]);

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
        public static (double x, double y, double width, double height, double angle) fitEllipseAMSAsValueTuple(Mat points)
        {
            points?.ThrowIfDisposed();

            double[] tmpArray = new double[5];
            geometry_Geometry_fitEllipseAMS_10(points._nativeObj, tmpArray);
            (double x, double y, double width, double height, double angle) retVal = (tmpArray[0], tmpArray[1], tmpArray[2], tmpArray[3], tmpArray[4]);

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
        public static (double x, double y, double width, double height, double angle) fitEllipseDirectAsValueTuple(Mat points)
        {
            points?.ThrowIfDisposed();

            double[] tmpArray = new double[5];
            geometry_Geometry_fitEllipseDirect_10(points._nativeObj, tmpArray);
            (double x, double y, double width, double height, double angle) retVal = (tmpArray[0], tmpArray[1], tmpArray[2], tmpArray[3], tmpArray[4]);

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
        public static void getClosestEllipsePoints(in (double x, double y, double width, double height, double angle) ellipse_params, Mat points, Mat closest_pts)
        {
            points?.ThrowIfDisposed();
            closest_pts?.ThrowIfDisposed();

            geometry_Geometry_getClosestEllipsePoints_10(ellipse_params.x, ellipse_params.y, ellipse_params.width, ellipse_params.height, ellipse_params.angle, points._nativeObj, closest_pts._nativeObj);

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
        public static double pointPolygonTest(MatOfPoint2f contour, in (double x, double y) pt, bool measureDist)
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
        public static int rotatedRectangleIntersection(in (double x, double y, double width, double height, double angle) rect1, in (double x, double y, double width, double height, double angle) rect2, Mat intersectingRegion)
        {
            intersectingRegion?.ThrowIfDisposed();

            return geometry_Geometry_rotatedRectangleIntersection_10(rect1.x, rect1.y, rect1.width, rect1.height, rect1.angle, rect2.x, rect2.y, rect2.width, rect2.height, rect2.angle, intersectingRegion._nativeObj);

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
        public static (int x, int y, int width, int height) boundingRectAsValueTuple(Mat array)
        {
            array?.ThrowIfDisposed();

            double[] tmpArray = new double[4];
            geometry_Geometry_boundingRect_10(array._nativeObj, tmpArray);
            (int x, int y, int width, int height) retVal = ((int)tmpArray[0], (int)tmpArray[1], (int)tmpArray[2], (int)tmpArray[3]);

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
        public static Mat getRotationMatrix2D(in (double x, double y) center, double angle, double scale)
        {

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_getRotationMatrix2D_10(center.x, center.y, angle, scale)));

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
        public static void solvePnPRefineLM(Mat objectPoints, Mat imagePoints, Mat cameraMatrix, Mat distCoeffs, Mat rvec, Mat tvec, in (double type, double maxCount, double epsilon) criteria)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();

            geometry_Geometry_solvePnPRefineLM_10(objectPoints._nativeObj, imagePoints._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvec._nativeObj, tvec._nativeObj, (int)criteria.type, (int)criteria.maxCount, criteria.epsilon);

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
        public static void solvePnPRefineVVS(Mat objectPoints, Mat imagePoints, Mat cameraMatrix, Mat distCoeffs, Mat rvec, Mat tvec, in (double type, double maxCount, double epsilon) criteria, double VVSlambda)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();

            geometry_Geometry_solvePnPRefineVVS_10(objectPoints._nativeObj, imagePoints._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvec._nativeObj, tvec._nativeObj, (int)criteria.type, (int)criteria.maxCount, criteria.epsilon, VVSlambda);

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
        public static void solvePnPRefineVVS(Mat objectPoints, Mat imagePoints, Mat cameraMatrix, Mat distCoeffs, Mat rvec, Mat tvec, in (double type, double maxCount, double epsilon) criteria)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();

            geometry_Geometry_solvePnPRefineVVS_11(objectPoints._nativeObj, imagePoints._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvec._nativeObj, tvec._nativeObj, (int)criteria.type, (int)criteria.maxCount, criteria.epsilon);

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
        public static Mat findEssentialMat(Mat points1, Mat points2, double focal, in (double x, double y) pp, int method, double prob, double threshold, int maxIters, Mat mask)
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
        public static Mat findEssentialMat(Mat points1, Mat points2, double focal, in (double x, double y) pp, int method, double prob, double threshold, int maxIters)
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
        public static Mat findEssentialMat(Mat points1, Mat points2, double focal, in (double x, double y) pp, int method, double prob, double threshold)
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
        public static Mat findEssentialMat(Mat points1, Mat points2, double focal, in (double x, double y) pp, int method, double prob)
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
        public static Mat findEssentialMat(Mat points1, Mat points2, double focal, in (double x, double y) pp, int method)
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
        public static Mat findEssentialMat(Mat points1, Mat points2, double focal, in (double x, double y) pp)
        {
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_findEssentialMat_111(points1._nativeObj, points2._nativeObj, focal, pp.x, pp.y)));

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
        public static int recoverPose(Mat E, Mat points1, Mat points2, Mat R, Mat t, double focal, in (double x, double y) pp, Mat mask)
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
        public static int recoverPose(Mat E, Mat points1, Mat points2, Mat R, Mat t, double focal, in (double x, double y) pp)
        {
            E?.ThrowIfDisposed();
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            t?.ThrowIfDisposed();

            return geometry_Geometry_recoverPose_18(E._nativeObj, points1._nativeObj, points2._nativeObj, R._nativeObj, t._nativeObj, focal, pp.x, pp.y);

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
        public static void calibrationMatrixValues(Mat cameraMatrix, in (double width, double height) imageSize, double apertureWidth, double apertureHeight, double[] fovx, double[] fovy, double[] focalLength, out (double x, double y) principalPoint, double[] aspectRatio)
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

            { principalPoint.x = principalPoint_out[0]; principalPoint.y = principalPoint_out[1]; }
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
        public static Mat getDefaultNewCameraMatrix(Mat cameraMatrix, in (double width, double height) imgsize, bool centerPrincipalPoint)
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
        public static Mat getDefaultNewCameraMatrix(Mat cameraMatrix, in (double width, double height) imgsize)
        {
            cameraMatrix?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_getDefaultNewCameraMatrix_11(cameraMatrix._nativeObj, imgsize.width, imgsize.height)));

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
        public static Mat getOptimalNewCameraMatrix(Mat cameraMatrix, Mat distCoeffs, in (double width, double height) imageSize, double alpha, in (double width, double height) newImgSize, out (int x, int y, int width, int height) validPixROI, bool centerPrincipalPoint)
        {
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            double[] validPixROI_out = new double[4];
            Mat retVal = new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_getOptimalNewCameraMatrix_10(cameraMatrix._nativeObj, distCoeffs._nativeObj, imageSize.width, imageSize.height, alpha, newImgSize.width, newImgSize.height, validPixROI_out, centerPrincipalPoint)));
            { validPixROI.x = (int)validPixROI_out[0]; validPixROI.y = (int)validPixROI_out[1]; validPixROI.width = (int)validPixROI_out[2]; validPixROI.height = (int)validPixROI_out[3]; }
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
        public static Mat getOptimalNewCameraMatrix(Mat cameraMatrix, Mat distCoeffs, in (double width, double height) imageSize, double alpha, in (double width, double height) newImgSize, out (int x, int y, int width, int height) validPixROI)
        {
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            double[] validPixROI_out = new double[4];
            Mat retVal = new Mat(DisposableObject.ThrowIfNullIntPtr(geometry_Geometry_getOptimalNewCameraMatrix_11(cameraMatrix._nativeObj, distCoeffs._nativeObj, imageSize.width, imageSize.height, alpha, newImgSize.width, newImgSize.height, validPixROI_out)));
            { validPixROI.x = (int)validPixROI_out[0]; validPixROI.y = (int)validPixROI_out[1]; validPixROI.width = (int)validPixROI_out[2]; validPixROI.height = (int)validPixROI_out[3]; }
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
        public static Mat getOptimalNewCameraMatrix(Mat cameraMatrix, Mat distCoeffs, in (double width, double height) imageSize, double alpha, in (double width, double height) newImgSize)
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
        public static Mat getOptimalNewCameraMatrix(Mat cameraMatrix, Mat distCoeffs, in (double width, double height) imageSize, double alpha)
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
        public static void undistortPoints(MatOfPoint2f src, MatOfPoint2f dst, Mat cameraMatrix, Mat distCoeffs, Mat R, Mat P, in (double type, double maxCount, double epsilon) criteria)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            P?.ThrowIfDisposed();
            Mat src_mat = src;
            Mat dst_mat = dst;
            geometry_Geometry_undistortPoints_10(src_mat._nativeObj, dst_mat._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, R._nativeObj, P._nativeObj, (int)criteria.type, (int)criteria.maxCount, criteria.epsilon);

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
        public static void undistortImagePoints(Mat src, Mat dst, Mat cameraMatrix, Mat distCoeffs, in (double type, double maxCount, double epsilon) criteria)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();

            geometry_Geometry_undistortImagePoints_10(src._nativeObj, dst._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, (int)criteria.type, (int)criteria.maxCount, criteria.epsilon);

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
        public static void fisheye_undistortPoints(Mat distorted, Mat undistorted, Mat K, Mat D, Mat R, Mat P, in (double type, double maxCount, double epsilon) criteria)
        {
            distorted?.ThrowIfDisposed();
            undistorted?.ThrowIfDisposed();
            K?.ThrowIfDisposed();
            D?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            P?.ThrowIfDisposed();

            geometry_Geometry_fisheye_1undistortPoints_10(distorted._nativeObj, undistorted._nativeObj, K._nativeObj, D._nativeObj, R._nativeObj, P._nativeObj, (int)criteria.type, (int)criteria.maxCount, criteria.epsilon);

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
        public static void fisheye_estimateNewCameraMatrixForUndistortRectify(Mat K, Mat D, in (double width, double height) image_size, Mat R, Mat P, double balance, in (double width, double height) new_size, double fov_scale)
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
        public static void fisheye_estimateNewCameraMatrixForUndistortRectify(Mat K, Mat D, in (double width, double height) image_size, Mat R, Mat P, double balance, in (double width, double height) new_size)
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
        public static void fisheye_estimateNewCameraMatrixForUndistortRectify(Mat K, Mat D, in (double width, double height) image_size, Mat R, Mat P, double balance)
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
        public static void fisheye_estimateNewCameraMatrixForUndistortRectify(Mat K, Mat D, in (double width, double height) image_size, Mat R, Mat P)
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
        public static bool fisheye_solvePnP(Mat objectPoints, Mat imagePoints, Mat cameraMatrix, Mat distCoeffs, Mat rvec, Mat tvec, bool useExtrinsicGuess, int flags, in (double type, double maxCount, double epsilon) criteria)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();

            return geometry_Geometry_fisheye_1solvePnP_10(objectPoints._nativeObj, imagePoints._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvec._nativeObj, tvec._nativeObj, useExtrinsicGuess, flags, (int)criteria.type, (int)criteria.maxCount, criteria.epsilon);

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
        public static bool fisheye_solvePnPRansac(Mat objectPoints, Mat imagePoints, Mat cameraMatrix, Mat distCoeffs, Mat rvec, Mat tvec, bool useExtrinsicGuess, int iterationsCount, float reprojectionError, double confidence, Mat inliers, int flags, in (double type, double maxCount, double epsilon) criteria)
        {
            objectPoints?.ThrowIfDisposed();
            imagePoints?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();
            inliers?.ThrowIfDisposed();

            return geometry_Geometry_fisheye_1solvePnPRansac_10(objectPoints._nativeObj, imagePoints._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvec._nativeObj, tvec._nativeObj, useExtrinsicGuess, iterationsCount, reprojectionError, confidence, inliers._nativeObj, flags, (int)criteria.type, (int)criteria.maxCount, criteria.epsilon);

        }
    }
}
