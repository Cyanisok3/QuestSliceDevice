
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.CalibModule
{
    // C++: class Calib

    public partial class Calib
    {

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CALIB_USE_INTRINSIC_GUESS = (1 << 0);

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CALIB_FIX_ASPECT_RATIO = (1 << 1);

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CALIB_FIX_PRINCIPAL_POINT = (1 << 2);

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CALIB_ZERO_TANGENT_DIST = (1 << 3);

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CALIB_FIX_FOCAL_LENGTH = (1 << 4);

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CALIB_FIX_K1 = (1 << 5);

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CALIB_FIX_K2 = (1 << 6);

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CALIB_FIX_K3 = (1 << 7);

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CALIB_FIX_K4 = (1 << 11);

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CALIB_FIX_K5 = (1 << 12);

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CALIB_FIX_K6 = (1 << 13);

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CALIB_RATIONAL_MODEL = (1 << 14);

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CALIB_THIN_PRISM_MODEL = (1 << 15);

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CALIB_FIX_S1_S2_S3_S4 = (1 << 16);

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CALIB_TILTED_MODEL = (1 << 18);

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CALIB_FIX_TAUX_TAUY = (1 << 19);

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CALIB_USE_QR = (1 << 20);

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CALIB_FIX_TANGENT_DIST = (1 << 21);

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CALIB_FIX_INTRINSIC = (1 << 8);

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CALIB_SAME_FOCAL_LENGTH = (1 << 9);

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CALIB_ZERO_DISPARITY = (1 << 10);

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CALIB_USE_LU = (1 << 17);

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CALIB_DISABLE_SCHUR_COMPLEMENT = (1 << 27);

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CALIB_USE_EXTRINSIC_GUESS = (1 << 22);

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CALIB_RECOMPUTE_EXTRINSIC = (1 << 23);

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CALIB_CHECK_COND = (1 << 24);

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CALIB_FIX_SKEW = (1 << 25);

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int CALIB_STEREO_REGISTRATION = (1 << 26);

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int fisheye_CALIB_USE_INTRINSIC_GUESS = (1 << 0);

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int fisheye_CALIB_RECOMPUTE_EXTRINSIC = (1 << 23);

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int fisheye_CALIB_CHECK_COND = (1 << 24);

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int fisheye_CALIB_FIX_SKEW = (1 << 25);

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int fisheye_CALIB_FIX_K1 = (1 << 5);

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int fisheye_CALIB_FIX_K2 = (1 << 6);

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int fisheye_CALIB_FIX_K3 = (1 << 7);

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int fisheye_CALIB_FIX_K4 = (1 << 11);

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int fisheye_CALIB_FIX_INTRINSIC = (1 << 8);

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int fisheye_CALIB_FIX_PRINCIPAL_POINT = (1 << 2);

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int fisheye_CALIB_ZERO_DISPARITY = (1 << 10);

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int fisheye_CALIB_FIX_FOCAL_LENGTH = (1 << 4);

        /// <summary>
        /// C++: enum CameraModel (cv.CameraModel)
        /// </summary>
        public const int CALIB_MODEL_PINHOLE = 0;

        /// <summary>
        /// C++: enum CameraModel (cv.CameraModel)
        /// </summary>
        public const int CALIB_MODEL_FISHEYE = 1;

        /// <summary>
        /// C++: enum HandEyeCalibrationMethod (cv.HandEyeCalibrationMethod)
        /// </summary>
        public const int CALIB_HAND_EYE_TSAI = 0;

        /// <summary>
        /// C++: enum HandEyeCalibrationMethod (cv.HandEyeCalibrationMethod)
        /// </summary>
        public const int CALIB_HAND_EYE_PARK = 1;

        /// <summary>
        /// C++: enum HandEyeCalibrationMethod (cv.HandEyeCalibrationMethod)
        /// </summary>
        public const int CALIB_HAND_EYE_HORAUD = 2;

        /// <summary>
        /// C++: enum HandEyeCalibrationMethod (cv.HandEyeCalibrationMethod)
        /// </summary>
        public const int CALIB_HAND_EYE_ANDREFF = 3;

        /// <summary>
        /// C++: enum HandEyeCalibrationMethod (cv.HandEyeCalibrationMethod)
        /// </summary>
        public const int CALIB_HAND_EYE_DANIILIDIS = 4;

        /// <summary>
        /// C++: enum RobotWorldHandEyeCalibrationMethod (cv.RobotWorldHandEyeCalibrationMethod)
        /// </summary>
        public const int CALIB_ROBOT_WORLD_HAND_EYE_SHAH = 0;

        /// <summary>
        /// C++: enum RobotWorldHandEyeCalibrationMethod (cv.RobotWorldHandEyeCalibrationMethod)
        /// </summary>
        public const int CALIB_ROBOT_WORLD_HAND_EYE_LI = 1;

        //
        // C++:  Mat cv::initCameraMatrix2D(vector_vector_Point3f objectPoints, vector_vector_Point2f imagePoints, Size imageSize, double aspectRatio = 1.0)
        //

        /// <summary>
        ///  Finds an initial camera intrinsic matrix from 3D-2D point correspondences.
        /// </summary>
        /// <param name="objectPoints">
        /// Vector of vectors of the calibration pattern points in the calibration pattern
        ///  coordinate space. In the old interface all the per-view vectors are concatenated. See
        ///  #calibrateCamera for details.
        /// </param>
        /// <param name="imagePoints">
        /// Vector of vectors of the projections of the calibration pattern points. In the
        ///  old interface all the per-view vectors are concatenated.
        /// </param>
        /// <param name="imageSize">
        /// Image size in pixels used to initialize the principal point.
        /// </param>
        /// <param name="aspectRatio">
        /// If it is zero or negative, both \f$f_x\f$ and \f$f_y\f$ are estimated independently.
        ///  Otherwise, \f$f_x = f_y \cdot \texttt{aspectRatio}\f$ .
        /// </param>
        /// <remarks>
        ///  The function estimates and returns an initial camera intrinsic matrix for the camera calibration process.
        ///  Currently, the function only supports planar calibration patterns, which are patterns where each
        ///  object point has z-coordinate =0.
        /// </remarks>
        public static Mat initCameraMatrix2D(List<MatOfPoint3f> objectPoints, List<MatOfPoint2f> imagePoints, Size imageSize, double aspectRatio)
        {

            using Mat objectPoints_mat = Converters.vector_vector_Point3f_to_Mat(objectPoints);
            using Mat imagePoints_mat = Converters.vector_vector_Point2f_to_Mat(imagePoints);
            return new Mat(DisposableObject.ThrowIfNullIntPtr(calib_Calib_initCameraMatrix2D_10(objectPoints_mat._nativeObj, imagePoints_mat._nativeObj, imageSize.width, imageSize.height, aspectRatio)));

        }

        /// <summary>
        ///  Finds an initial camera intrinsic matrix from 3D-2D point correspondences.
        /// </summary>
        /// <param name="objectPoints">
        /// Vector of vectors of the calibration pattern points in the calibration pattern
        ///  coordinate space. In the old interface all the per-view vectors are concatenated. See
        ///  #calibrateCamera for details.
        /// </param>
        /// <param name="imagePoints">
        /// Vector of vectors of the projections of the calibration pattern points. In the
        ///  old interface all the per-view vectors are concatenated.
        /// </param>
        /// <param name="imageSize">
        /// Image size in pixels used to initialize the principal point.
        /// </param>
        /// <param name="aspectRatio">
        /// If it is zero or negative, both \f$f_x\f$ and \f$f_y\f$ are estimated independently.
        ///  Otherwise, \f$f_x = f_y \cdot \texttt{aspectRatio}\f$ .
        /// </param>
        /// <remarks>
        ///  The function estimates and returns an initial camera intrinsic matrix for the camera calibration process.
        ///  Currently, the function only supports planar calibration patterns, which are patterns where each
        ///  object point has z-coordinate =0.
        /// </remarks>
        public static Mat initCameraMatrix2D(List<MatOfPoint3f> objectPoints, List<MatOfPoint2f> imagePoints, Size imageSize)
        {

            using Mat objectPoints_mat = Converters.vector_vector_Point3f_to_Mat(objectPoints);
            using Mat imagePoints_mat = Converters.vector_vector_Point2f_to_Mat(imagePoints);
            return new Mat(DisposableObject.ThrowIfNullIntPtr(calib_Calib_initCameraMatrix2D_11(objectPoints_mat._nativeObj, imagePoints_mat._nativeObj, imageSize.width, imageSize.height)));

        }

        //
        // C++:  double cv::calibrateCamera(vector_Mat objectPoints, vector_Mat imagePoints, Size imageSize, Mat& cameraMatrix, Mat& distCoeffs, vector_Mat& rvecs, vector_Mat& tvecs, Mat& stdDeviationsIntrinsics, Mat& stdDeviationsExtrinsics, Mat& perViewErrors, int flags = 0, TermCriteria criteria = TermCriteria( TermCriteria::COUNT + TermCriteria::EPS, 500, DBL_EPSILON))
        //

        /// <summary>
        ///  Finds the camera intrinsic and extrinsic parameters from several views of a calibration
        ///  pattern.
        /// </summary>
        /// <param name="objectPoints">
        /// In the new interface it is a vector of vectors of calibration pattern points in
        ///  the calibration pattern coordinate space (e.g. std::vector&lt;std::vector&lt;cv::Vec3f&gt;&gt; or
        ///  std::vector&lt;std::vector&lt;cv::Vec3d&gt;&gt;). Both single and double precision points are accepted. The outer
        ///  vector contains as many elements as the number of pattern views. If the same calibration pattern
        ///  is shown in each view and it is fully visible, all the vectors will be the same. Although, it is
        ///  possible to use partially occluded patterns or even different patterns in different views. Then,
        ///  the vectors will be different. Although the points are 3D, they all lie in the calibration pattern's
        ///  XY coordinate plane (thus 0 in the Z-coordinate), if the used calibration pattern is a planar rig.
        ///  In the old interface all the vectors of object points from different views are concatenated
        ///  together.
        /// </param>
        /// <param name="imagePoints">
        /// In the new interface it is a vector of vectors of the projections of calibration
        ///  pattern points (e.g. std::vector&lt;std::vector&lt;cv::Vec2f&gt;&gt; or std::vector&lt;std::vector&lt;cv::Vec2d&gt;&gt;).
        ///  Both single and double precision points are accepted. imagePoints.size() and
        ///  objectPoints.size(), and imagePoints[i].size() and objectPoints[i].size() for each i, must be equal,
        ///  respectively. In the old interface all the vectors of object points from different views are
        ///  concatenated together.
        /// </param>
        /// <param name="imageSize">
        /// Size of the image used only to initialize the camera intrinsic matrix.
        /// </param>
        /// <param name="cameraMatrix">
        /// Input/output 3x3 floating-point camera intrinsic matrix
        ///  \f$\cameramatrix{A}\f$ . If @ref CALIB_USE_INTRINSIC_GUESS
        ///  and/or @ref CALIB_FIX_ASPECT_RATIO, @ref CALIB_FIX_PRINCIPAL_POINT or @ref CALIB_FIX_FOCAL_LENGTH
        ///  are specified, some or all of fx, fy, cx, cy must be initialized before calling the function.
        /// </param>
        /// <param name="distCoeffs">
        /// Input/output vector of distortion coefficients
        ///  \f$\distcoeffs\f$.
        /// </param>
        /// <param name="rvecs">
        /// Output vector of rotation vectors (@ref Rodrigues ) estimated for each pattern view
        ///  (e.g. std::vector&lt;cv::Mat&gt;&gt;). That is, each i-th rotation vector together with the corresponding
        ///  i-th translation vector (see the next output parameter description) brings the calibration pattern
        ///  from the object coordinate space (in which object points are specified) to the camera coordinate
        ///  space. In more technical terms, the tuple of the i-th rotation and translation vector performs
        ///  a change of basis from object coordinate space to camera coordinate space. Due to its duality, this
        ///  tuple is equivalent to the position of the calibration pattern with respect to the camera coordinate
        ///  space.
        /// </param>
        /// <param name="tvecs">
        /// Output vector of translation vectors estimated for each pattern view, see parameter
        ///  description above.
        /// </param>
        /// <param name="stdDeviationsIntrinsics">
        /// Output vector of standard deviations estimated for intrinsic
        ///  parameters. Order of deviations values:
        ///  \f$(f_x, f_y, c_x, c_y, k_1, k_2, p_1, p_2, k_3, k_4, k_5, k_6 , s_1, s_2, s_3,
        ///   s_4, \tau_x, \tau_y)\f$ If one of parameters is not estimated, it's deviation is equals to zero.
        /// </param>
        /// <param name="stdDeviationsExtrinsics">
        /// Output vector of standard deviations estimated for extrinsic
        ///  parameters. Order of deviations values: \f$(R_0, T_0, \dotsc , R_{M - 1}, T_{M - 1})\f$ where M is
        ///  the number of pattern views. \f$R_i, T_i\f$ are concatenated 1x3 vectors.
        /// </param>
        /// <param name="perViewErrors">
        /// Output vector of the RMS re-projection error estimated for each pattern view.
        /// </param>
        /// <param name="flags">
        /// Different flags that may be zero or a combination of the following values:
        ///  -   @ref CALIB_USE_INTRINSIC_GUESS cameraMatrix contains valid initial values of
        ///  fx, fy, cx, cy that are optimized further. Otherwise, (cx, cy) is initially set to the image
        ///  center ( imageSize is used), and focal distances are computed in a least-squares fashion.
        ///  Note, that if intrinsic parameters are known, there is no need to use this function just to
        ///  estimate extrinsic parameters. Use @ref solvePnP instead.
        ///  -   @ref CALIB_DISABLE_SCHUR_COMPLEMENT Disable Schur complement and use the Bouguet calibration engine (@cite Zhang2000, @cite BouguetMCT).
        ///  -   @ref CALIB_FIX_PRINCIPAL_POINT The principal point is not changed during the global
        ///  optimization. It stays at the center or at a different location specified when
        ///   @ref CALIB_USE_INTRINSIC_GUESS is set too.
        ///  -   @ref CALIB_FIX_ASPECT_RATIO The functions consider only fy as a free parameter. The
        ///  ratio fx/fy stays the same as in the input cameraMatrix . When
        ///   @ref CALIB_USE_INTRINSIC_GUESS is not set, the actual input values of fx and fy are
        ///  ignored, only their ratio is computed and used further.
        ///  -   @ref CALIB_ZERO_TANGENT_DIST Tangential distortion coefficients \f$(p_1, p_2)\f$ are set
        ///  to zeros and stay zero.
        ///  -   @ref CALIB_FIX_FOCAL_LENGTH The focal length is not changed during the global optimization if
        ///   @ref CALIB_USE_INTRINSIC_GUESS is set.
        ///  -   @ref CALIB_FIX_K1,..., @ref CALIB_FIX_K6 The corresponding radial distortion
        ///  coefficient is not changed during the optimization. If @ref CALIB_USE_INTRINSIC_GUESS is
        ///  set, the coefficient from the supplied distCoeffs matrix is used. Otherwise, it is set to 0.
        ///  -   @ref CALIB_RATIONAL_MODEL Coefficients k4, k5, and k6 are enabled. To provide the
        ///  backward compatibility, this extra flag should be explicitly specified to make the
        ///  calibration function use the rational model and return 8 coefficients or more.
        ///  -   @ref CALIB_THIN_PRISM_MODEL Coefficients s1, s2, s3 and s4 are enabled. To provide the
        ///  backward compatibility, this extra flag should be explicitly specified to make the
        ///  calibration function use the thin prism model and return 12 coefficients or more.
        ///  -   @ref CALIB_FIX_S1_S2_S3_S4 The thin prism distortion coefficients are not changed during
        ///  the optimization. If @ref CALIB_USE_INTRINSIC_GUESS is set, the coefficient from the
        ///  supplied distCoeffs matrix is used. Otherwise, it is set to 0.
        ///  -   @ref CALIB_TILTED_MODEL Coefficients tauX and tauY are enabled. To provide the
        ///  backward compatibility, this extra flag should be explicitly specified to make the
        ///  calibration function use the tilted sensor model and return 14 coefficients.
        ///  -   @ref CALIB_FIX_TAUX_TAUY The coefficients of the tilted sensor model are not changed during
        ///  the optimization. If @ref CALIB_USE_INTRINSIC_GUESS is set, the coefficient from the
        ///  supplied distCoeffs matrix is used. Otherwise, it is set to 0.
        /// </param>
        /// <param name="criteria">
        /// Termination criteria for the iterative optimization algorithm.
        /// </param>
        /// <returns>
        ///  the overall RMS re-projection error.
        /// </returns>
        /// <remarks>
        ///  The function estimates the intrinsic camera parameters and extrinsic parameters for each of the
        ///  views. By default, the optimization follows a sparse bundle adjustment formulation with Schur
        ///  complement; see @cite Triggs2000_bundle_adjustment and @cite Lourakis2009_sba for background. Use
        ///  @ref CALIB_DISABLE_SCHUR_COMPLEMENT to switch to the Bouguet calibration engine. The coordinates of 3D object
        ///  points and their corresponding 2D projections in each view must be specified. That may be achieved
        ///  by using an object with known geometry and easily detectable feature points. Such an object is
        ///  called a calibration rig or calibration pattern, and OpenCV has built-in support for a chessboard as
        ///  a calibration rig (see @ref findChessboardCorners). Currently, initialization of intrinsic
        ///  parameters (when @ref CALIB_USE_INTRINSIC_GUESS is not set) is only implemented for planar calibration
        ///  patterns (where Z-coordinates of the object points must be all zeros). 3D calibration rigs can also
        ///  be used as long as initial cameraMatrix is provided.
        ///  
        ///  The algorithm performs the following steps:
        ///  
        ///  -   Compute the initial intrinsic parameters (the option only available for planar calibration
        ///      patterns) or read them from the input parameters. The distortion coefficients are all set to
        ///      zeros initially unless some of CALIB_FIX_K? are specified.
        ///  
        ///  -   Estimate the initial camera pose as if the intrinsic parameters have been already known. This is
        ///      done using @ref solvePnP .
        ///  
        ///  -   Run the global Levenberg-Marquardt optimization algorithm to minimize the reprojection error,
        ///      that is, the total sum of squared distances between the observed feature points imagePoints and
        ///      the projected (using the current estimates for camera parameters and the poses) object points
        ///      objectPoints. See @ref projectPoints for details.
        ///  
        ///  -   In practice, robust acquisition is essential for stable results: use multiple board poses with
        ///      significant tilt, avoid collecting all views at a single working distance, span the expected
        ///      working-distance range (a larger board with larger squares can help for longer distances).
        ///  
        ///  @note
        ///      If you use a non-square (i.e. non-N-by-N) grid and @ref findChessboardCorners for calibration,
        ///      and @ref calibrateCamera returns bad values (zero distortion coefficients, \f$c_x\f$ and
        ///      \f$c_y\f$ very far from the image center, and/or large differences between \f$f_x\f$ and
        ///      \f$f_y\f$ (ratios of 10:1 or more)), then you are probably using patternSize=cvSize(rows,cols)
        ///      instead of using patternSize=cvSize(cols,rows) in @ref findChessboardCorners.
        ///  
        ///  @note
        ///      The function may throw exceptions, if unsupported combination of parameters is provided or
        ///      the system is underconstrained.
        ///  
        ///  @note
        ///      With the default Schur complement engine, the per-view contributions are summed in parallel in
        ///      an order that depends on thread scheduling, so repeated calls with the same input can return
        ///      results that differ in the last bits. For repeatable results, call cv::setNumThreads(1) before
        ///      calibrating. The engine selected by @ref CALIB_DISABLE_SCHUR_COMPLEMENT does not sum in parallel.
        ///  
        ///  @sa
        ///     calibrateCameraRO, findChessboardCorners, solvePnP, initCameraMatrix2D, stereoCalibrate,
        ///     undistort
        /// </remarks>
        public static double calibrateCameraExtended(List<Mat> objectPoints, List<Mat> imagePoints, Size imageSize, Mat cameraMatrix, Mat distCoeffs, List<Mat> rvecs, List<Mat> tvecs, Mat stdDeviationsIntrinsics, Mat stdDeviationsExtrinsics, Mat perViewErrors, int flags, TermCriteria criteria)
        {
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            stdDeviationsIntrinsics?.ThrowIfDisposed();
            stdDeviationsExtrinsics?.ThrowIfDisposed();
            perViewErrors?.ThrowIfDisposed();
            using Mat objectPoints_mat = Converters.vector_Mat_to_Mat(objectPoints);
            using Mat imagePoints_mat = Converters.vector_Mat_to_Mat(imagePoints);
            using Mat rvecs_mat = new Mat();
            using Mat tvecs_mat = new Mat();
            double retVal = calib_Calib_calibrateCameraExtended_10(objectPoints_mat._nativeObj, imagePoints_mat._nativeObj, imageSize.width, imageSize.height, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvecs_mat._nativeObj, tvecs_mat._nativeObj, stdDeviationsIntrinsics._nativeObj, stdDeviationsExtrinsics._nativeObj, perViewErrors._nativeObj, flags, criteria.type, criteria.maxCount, criteria.epsilon);
            Converters.Mat_to_vector_Mat(rvecs_mat, rvecs);
            Converters.Mat_to_vector_Mat(tvecs_mat, tvecs);
            return retVal;
        }

        /// <summary>
        ///  Finds the camera intrinsic and extrinsic parameters from several views of a calibration
        ///  pattern.
        /// </summary>
        /// <param name="objectPoints">
        /// In the new interface it is a vector of vectors of calibration pattern points in
        ///  the calibration pattern coordinate space (e.g. std::vector&lt;std::vector&lt;cv::Vec3f&gt;&gt; or
        ///  std::vector&lt;std::vector&lt;cv::Vec3d&gt;&gt;). Both single and double precision points are accepted. The outer
        ///  vector contains as many elements as the number of pattern views. If the same calibration pattern
        ///  is shown in each view and it is fully visible, all the vectors will be the same. Although, it is
        ///  possible to use partially occluded patterns or even different patterns in different views. Then,
        ///  the vectors will be different. Although the points are 3D, they all lie in the calibration pattern's
        ///  XY coordinate plane (thus 0 in the Z-coordinate), if the used calibration pattern is a planar rig.
        ///  In the old interface all the vectors of object points from different views are concatenated
        ///  together.
        /// </param>
        /// <param name="imagePoints">
        /// In the new interface it is a vector of vectors of the projections of calibration
        ///  pattern points (e.g. std::vector&lt;std::vector&lt;cv::Vec2f&gt;&gt; or std::vector&lt;std::vector&lt;cv::Vec2d&gt;&gt;).
        ///  Both single and double precision points are accepted. imagePoints.size() and
        ///  objectPoints.size(), and imagePoints[i].size() and objectPoints[i].size() for each i, must be equal,
        ///  respectively. In the old interface all the vectors of object points from different views are
        ///  concatenated together.
        /// </param>
        /// <param name="imageSize">
        /// Size of the image used only to initialize the camera intrinsic matrix.
        /// </param>
        /// <param name="cameraMatrix">
        /// Input/output 3x3 floating-point camera intrinsic matrix
        ///  \f$\cameramatrix{A}\f$ . If @ref CALIB_USE_INTRINSIC_GUESS
        ///  and/or @ref CALIB_FIX_ASPECT_RATIO, @ref CALIB_FIX_PRINCIPAL_POINT or @ref CALIB_FIX_FOCAL_LENGTH
        ///  are specified, some or all of fx, fy, cx, cy must be initialized before calling the function.
        /// </param>
        /// <param name="distCoeffs">
        /// Input/output vector of distortion coefficients
        ///  \f$\distcoeffs\f$.
        /// </param>
        /// <param name="rvecs">
        /// Output vector of rotation vectors (@ref Rodrigues ) estimated for each pattern view
        ///  (e.g. std::vector&lt;cv::Mat&gt;&gt;). That is, each i-th rotation vector together with the corresponding
        ///  i-th translation vector (see the next output parameter description) brings the calibration pattern
        ///  from the object coordinate space (in which object points are specified) to the camera coordinate
        ///  space. In more technical terms, the tuple of the i-th rotation and translation vector performs
        ///  a change of basis from object coordinate space to camera coordinate space. Due to its duality, this
        ///  tuple is equivalent to the position of the calibration pattern with respect to the camera coordinate
        ///  space.
        /// </param>
        /// <param name="tvecs">
        /// Output vector of translation vectors estimated for each pattern view, see parameter
        ///  description above.
        /// </param>
        /// <param name="stdDeviationsIntrinsics">
        /// Output vector of standard deviations estimated for intrinsic
        ///  parameters. Order of deviations values:
        ///  \f$(f_x, f_y, c_x, c_y, k_1, k_2, p_1, p_2, k_3, k_4, k_5, k_6 , s_1, s_2, s_3,
        ///   s_4, \tau_x, \tau_y)\f$ If one of parameters is not estimated, it's deviation is equals to zero.
        /// </param>
        /// <param name="stdDeviationsExtrinsics">
        /// Output vector of standard deviations estimated for extrinsic
        ///  parameters. Order of deviations values: \f$(R_0, T_0, \dotsc , R_{M - 1}, T_{M - 1})\f$ where M is
        ///  the number of pattern views. \f$R_i, T_i\f$ are concatenated 1x3 vectors.
        /// </param>
        /// <param name="perViewErrors">
        /// Output vector of the RMS re-projection error estimated for each pattern view.
        /// </param>
        /// <param name="flags">
        /// Different flags that may be zero or a combination of the following values:
        ///  -   @ref CALIB_USE_INTRINSIC_GUESS cameraMatrix contains valid initial values of
        ///  fx, fy, cx, cy that are optimized further. Otherwise, (cx, cy) is initially set to the image
        ///  center ( imageSize is used), and focal distances are computed in a least-squares fashion.
        ///  Note, that if intrinsic parameters are known, there is no need to use this function just to
        ///  estimate extrinsic parameters. Use @ref solvePnP instead.
        ///  -   @ref CALIB_DISABLE_SCHUR_COMPLEMENT Disable Schur complement and use the Bouguet calibration engine (@cite Zhang2000, @cite BouguetMCT).
        ///  -   @ref CALIB_FIX_PRINCIPAL_POINT The principal point is not changed during the global
        ///  optimization. It stays at the center or at a different location specified when
        ///   @ref CALIB_USE_INTRINSIC_GUESS is set too.
        ///  -   @ref CALIB_FIX_ASPECT_RATIO The functions consider only fy as a free parameter. The
        ///  ratio fx/fy stays the same as in the input cameraMatrix . When
        ///   @ref CALIB_USE_INTRINSIC_GUESS is not set, the actual input values of fx and fy are
        ///  ignored, only their ratio is computed and used further.
        ///  -   @ref CALIB_ZERO_TANGENT_DIST Tangential distortion coefficients \f$(p_1, p_2)\f$ are set
        ///  to zeros and stay zero.
        ///  -   @ref CALIB_FIX_FOCAL_LENGTH The focal length is not changed during the global optimization if
        ///   @ref CALIB_USE_INTRINSIC_GUESS is set.
        ///  -   @ref CALIB_FIX_K1,..., @ref CALIB_FIX_K6 The corresponding radial distortion
        ///  coefficient is not changed during the optimization. If @ref CALIB_USE_INTRINSIC_GUESS is
        ///  set, the coefficient from the supplied distCoeffs matrix is used. Otherwise, it is set to 0.
        ///  -   @ref CALIB_RATIONAL_MODEL Coefficients k4, k5, and k6 are enabled. To provide the
        ///  backward compatibility, this extra flag should be explicitly specified to make the
        ///  calibration function use the rational model and return 8 coefficients or more.
        ///  -   @ref CALIB_THIN_PRISM_MODEL Coefficients s1, s2, s3 and s4 are enabled. To provide the
        ///  backward compatibility, this extra flag should be explicitly specified to make the
        ///  calibration function use the thin prism model and return 12 coefficients or more.
        ///  -   @ref CALIB_FIX_S1_S2_S3_S4 The thin prism distortion coefficients are not changed during
        ///  the optimization. If @ref CALIB_USE_INTRINSIC_GUESS is set, the coefficient from the
        ///  supplied distCoeffs matrix is used. Otherwise, it is set to 0.
        ///  -   @ref CALIB_TILTED_MODEL Coefficients tauX and tauY are enabled. To provide the
        ///  backward compatibility, this extra flag should be explicitly specified to make the
        ///  calibration function use the tilted sensor model and return 14 coefficients.
        ///  -   @ref CALIB_FIX_TAUX_TAUY The coefficients of the tilted sensor model are not changed during
        ///  the optimization. If @ref CALIB_USE_INTRINSIC_GUESS is set, the coefficient from the
        ///  supplied distCoeffs matrix is used. Otherwise, it is set to 0.
        /// </param>
        /// <param name="criteria">
        /// Termination criteria for the iterative optimization algorithm.
        /// </param>
        /// <returns>
        ///  the overall RMS re-projection error.
        /// </returns>
        /// <remarks>
        ///  The function estimates the intrinsic camera parameters and extrinsic parameters for each of the
        ///  views. By default, the optimization follows a sparse bundle adjustment formulation with Schur
        ///  complement; see @cite Triggs2000_bundle_adjustment and @cite Lourakis2009_sba for background. Use
        ///  @ref CALIB_DISABLE_SCHUR_COMPLEMENT to switch to the Bouguet calibration engine. The coordinates of 3D object
        ///  points and their corresponding 2D projections in each view must be specified. That may be achieved
        ///  by using an object with known geometry and easily detectable feature points. Such an object is
        ///  called a calibration rig or calibration pattern, and OpenCV has built-in support for a chessboard as
        ///  a calibration rig (see @ref findChessboardCorners). Currently, initialization of intrinsic
        ///  parameters (when @ref CALIB_USE_INTRINSIC_GUESS is not set) is only implemented for planar calibration
        ///  patterns (where Z-coordinates of the object points must be all zeros). 3D calibration rigs can also
        ///  be used as long as initial cameraMatrix is provided.
        ///  
        ///  The algorithm performs the following steps:
        ///  
        ///  -   Compute the initial intrinsic parameters (the option only available for planar calibration
        ///      patterns) or read them from the input parameters. The distortion coefficients are all set to
        ///      zeros initially unless some of CALIB_FIX_K? are specified.
        ///  
        ///  -   Estimate the initial camera pose as if the intrinsic parameters have been already known. This is
        ///      done using @ref solvePnP .
        ///  
        ///  -   Run the global Levenberg-Marquardt optimization algorithm to minimize the reprojection error,
        ///      that is, the total sum of squared distances between the observed feature points imagePoints and
        ///      the projected (using the current estimates for camera parameters and the poses) object points
        ///      objectPoints. See @ref projectPoints for details.
        ///  
        ///  -   In practice, robust acquisition is essential for stable results: use multiple board poses with
        ///      significant tilt, avoid collecting all views at a single working distance, span the expected
        ///      working-distance range (a larger board with larger squares can help for longer distances).
        ///  
        ///  @note
        ///      If you use a non-square (i.e. non-N-by-N) grid and @ref findChessboardCorners for calibration,
        ///      and @ref calibrateCamera returns bad values (zero distortion coefficients, \f$c_x\f$ and
        ///      \f$c_y\f$ very far from the image center, and/or large differences between \f$f_x\f$ and
        ///      \f$f_y\f$ (ratios of 10:1 or more)), then you are probably using patternSize=cvSize(rows,cols)
        ///      instead of using patternSize=cvSize(cols,rows) in @ref findChessboardCorners.
        ///  
        ///  @note
        ///      The function may throw exceptions, if unsupported combination of parameters is provided or
        ///      the system is underconstrained.
        ///  
        ///  @note
        ///      With the default Schur complement engine, the per-view contributions are summed in parallel in
        ///      an order that depends on thread scheduling, so repeated calls with the same input can return
        ///      results that differ in the last bits. For repeatable results, call cv::setNumThreads(1) before
        ///      calibrating. The engine selected by @ref CALIB_DISABLE_SCHUR_COMPLEMENT does not sum in parallel.
        ///  
        ///  @sa
        ///     calibrateCameraRO, findChessboardCorners, solvePnP, initCameraMatrix2D, stereoCalibrate,
        ///     undistort
        /// </remarks>
        public static double calibrateCameraExtended(List<Mat> objectPoints, List<Mat> imagePoints, Size imageSize, Mat cameraMatrix, Mat distCoeffs, List<Mat> rvecs, List<Mat> tvecs, Mat stdDeviationsIntrinsics, Mat stdDeviationsExtrinsics, Mat perViewErrors, int flags)
        {
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            stdDeviationsIntrinsics?.ThrowIfDisposed();
            stdDeviationsExtrinsics?.ThrowIfDisposed();
            perViewErrors?.ThrowIfDisposed();
            using Mat objectPoints_mat = Converters.vector_Mat_to_Mat(objectPoints);
            using Mat imagePoints_mat = Converters.vector_Mat_to_Mat(imagePoints);
            using Mat rvecs_mat = new Mat();
            using Mat tvecs_mat = new Mat();
            double retVal = calib_Calib_calibrateCameraExtended_11(objectPoints_mat._nativeObj, imagePoints_mat._nativeObj, imageSize.width, imageSize.height, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvecs_mat._nativeObj, tvecs_mat._nativeObj, stdDeviationsIntrinsics._nativeObj, stdDeviationsExtrinsics._nativeObj, perViewErrors._nativeObj, flags);
            Converters.Mat_to_vector_Mat(rvecs_mat, rvecs);
            Converters.Mat_to_vector_Mat(tvecs_mat, tvecs);
            return retVal;
        }

        /// <summary>
        ///  Finds the camera intrinsic and extrinsic parameters from several views of a calibration
        ///  pattern.
        /// </summary>
        /// <param name="objectPoints">
        /// In the new interface it is a vector of vectors of calibration pattern points in
        ///  the calibration pattern coordinate space (e.g. std::vector&lt;std::vector&lt;cv::Vec3f&gt;&gt; or
        ///  std::vector&lt;std::vector&lt;cv::Vec3d&gt;&gt;). Both single and double precision points are accepted. The outer
        ///  vector contains as many elements as the number of pattern views. If the same calibration pattern
        ///  is shown in each view and it is fully visible, all the vectors will be the same. Although, it is
        ///  possible to use partially occluded patterns or even different patterns in different views. Then,
        ///  the vectors will be different. Although the points are 3D, they all lie in the calibration pattern's
        ///  XY coordinate plane (thus 0 in the Z-coordinate), if the used calibration pattern is a planar rig.
        ///  In the old interface all the vectors of object points from different views are concatenated
        ///  together.
        /// </param>
        /// <param name="imagePoints">
        /// In the new interface it is a vector of vectors of the projections of calibration
        ///  pattern points (e.g. std::vector&lt;std::vector&lt;cv::Vec2f&gt;&gt; or std::vector&lt;std::vector&lt;cv::Vec2d&gt;&gt;).
        ///  Both single and double precision points are accepted. imagePoints.size() and
        ///  objectPoints.size(), and imagePoints[i].size() and objectPoints[i].size() for each i, must be equal,
        ///  respectively. In the old interface all the vectors of object points from different views are
        ///  concatenated together.
        /// </param>
        /// <param name="imageSize">
        /// Size of the image used only to initialize the camera intrinsic matrix.
        /// </param>
        /// <param name="cameraMatrix">
        /// Input/output 3x3 floating-point camera intrinsic matrix
        ///  \f$\cameramatrix{A}\f$ . If @ref CALIB_USE_INTRINSIC_GUESS
        ///  and/or @ref CALIB_FIX_ASPECT_RATIO, @ref CALIB_FIX_PRINCIPAL_POINT or @ref CALIB_FIX_FOCAL_LENGTH
        ///  are specified, some or all of fx, fy, cx, cy must be initialized before calling the function.
        /// </param>
        /// <param name="distCoeffs">
        /// Input/output vector of distortion coefficients
        ///  \f$\distcoeffs\f$.
        /// </param>
        /// <param name="rvecs">
        /// Output vector of rotation vectors (@ref Rodrigues ) estimated for each pattern view
        ///  (e.g. std::vector&lt;cv::Mat&gt;&gt;). That is, each i-th rotation vector together with the corresponding
        ///  i-th translation vector (see the next output parameter description) brings the calibration pattern
        ///  from the object coordinate space (in which object points are specified) to the camera coordinate
        ///  space. In more technical terms, the tuple of the i-th rotation and translation vector performs
        ///  a change of basis from object coordinate space to camera coordinate space. Due to its duality, this
        ///  tuple is equivalent to the position of the calibration pattern with respect to the camera coordinate
        ///  space.
        /// </param>
        /// <param name="tvecs">
        /// Output vector of translation vectors estimated for each pattern view, see parameter
        ///  description above.
        /// </param>
        /// <param name="stdDeviationsIntrinsics">
        /// Output vector of standard deviations estimated for intrinsic
        ///  parameters. Order of deviations values:
        ///  \f$(f_x, f_y, c_x, c_y, k_1, k_2, p_1, p_2, k_3, k_4, k_5, k_6 , s_1, s_2, s_3,
        ///   s_4, \tau_x, \tau_y)\f$ If one of parameters is not estimated, it's deviation is equals to zero.
        /// </param>
        /// <param name="stdDeviationsExtrinsics">
        /// Output vector of standard deviations estimated for extrinsic
        ///  parameters. Order of deviations values: \f$(R_0, T_0, \dotsc , R_{M - 1}, T_{M - 1})\f$ where M is
        ///  the number of pattern views. \f$R_i, T_i\f$ are concatenated 1x3 vectors.
        /// </param>
        /// <param name="perViewErrors">
        /// Output vector of the RMS re-projection error estimated for each pattern view.
        /// </param>
        /// <param name="flags">
        /// Different flags that may be zero or a combination of the following values:
        ///  -   @ref CALIB_USE_INTRINSIC_GUESS cameraMatrix contains valid initial values of
        ///  fx, fy, cx, cy that are optimized further. Otherwise, (cx, cy) is initially set to the image
        ///  center ( imageSize is used), and focal distances are computed in a least-squares fashion.
        ///  Note, that if intrinsic parameters are known, there is no need to use this function just to
        ///  estimate extrinsic parameters. Use @ref solvePnP instead.
        ///  -   @ref CALIB_DISABLE_SCHUR_COMPLEMENT Disable Schur complement and use the Bouguet calibration engine (@cite Zhang2000, @cite BouguetMCT).
        ///  -   @ref CALIB_FIX_PRINCIPAL_POINT The principal point is not changed during the global
        ///  optimization. It stays at the center or at a different location specified when
        ///   @ref CALIB_USE_INTRINSIC_GUESS is set too.
        ///  -   @ref CALIB_FIX_ASPECT_RATIO The functions consider only fy as a free parameter. The
        ///  ratio fx/fy stays the same as in the input cameraMatrix . When
        ///   @ref CALIB_USE_INTRINSIC_GUESS is not set, the actual input values of fx and fy are
        ///  ignored, only their ratio is computed and used further.
        ///  -   @ref CALIB_ZERO_TANGENT_DIST Tangential distortion coefficients \f$(p_1, p_2)\f$ are set
        ///  to zeros and stay zero.
        ///  -   @ref CALIB_FIX_FOCAL_LENGTH The focal length is not changed during the global optimization if
        ///   @ref CALIB_USE_INTRINSIC_GUESS is set.
        ///  -   @ref CALIB_FIX_K1,..., @ref CALIB_FIX_K6 The corresponding radial distortion
        ///  coefficient is not changed during the optimization. If @ref CALIB_USE_INTRINSIC_GUESS is
        ///  set, the coefficient from the supplied distCoeffs matrix is used. Otherwise, it is set to 0.
        ///  -   @ref CALIB_RATIONAL_MODEL Coefficients k4, k5, and k6 are enabled. To provide the
        ///  backward compatibility, this extra flag should be explicitly specified to make the
        ///  calibration function use the rational model and return 8 coefficients or more.
        ///  -   @ref CALIB_THIN_PRISM_MODEL Coefficients s1, s2, s3 and s4 are enabled. To provide the
        ///  backward compatibility, this extra flag should be explicitly specified to make the
        ///  calibration function use the thin prism model and return 12 coefficients or more.
        ///  -   @ref CALIB_FIX_S1_S2_S3_S4 The thin prism distortion coefficients are not changed during
        ///  the optimization. If @ref CALIB_USE_INTRINSIC_GUESS is set, the coefficient from the
        ///  supplied distCoeffs matrix is used. Otherwise, it is set to 0.
        ///  -   @ref CALIB_TILTED_MODEL Coefficients tauX and tauY are enabled. To provide the
        ///  backward compatibility, this extra flag should be explicitly specified to make the
        ///  calibration function use the tilted sensor model and return 14 coefficients.
        ///  -   @ref CALIB_FIX_TAUX_TAUY The coefficients of the tilted sensor model are not changed during
        ///  the optimization. If @ref CALIB_USE_INTRINSIC_GUESS is set, the coefficient from the
        ///  supplied distCoeffs matrix is used. Otherwise, it is set to 0.
        /// </param>
        /// <param name="criteria">
        /// Termination criteria for the iterative optimization algorithm.
        /// </param>
        /// <returns>
        ///  the overall RMS re-projection error.
        /// </returns>
        /// <remarks>
        ///  The function estimates the intrinsic camera parameters and extrinsic parameters for each of the
        ///  views. By default, the optimization follows a sparse bundle adjustment formulation with Schur
        ///  complement; see @cite Triggs2000_bundle_adjustment and @cite Lourakis2009_sba for background. Use
        ///  @ref CALIB_DISABLE_SCHUR_COMPLEMENT to switch to the Bouguet calibration engine. The coordinates of 3D object
        ///  points and their corresponding 2D projections in each view must be specified. That may be achieved
        ///  by using an object with known geometry and easily detectable feature points. Such an object is
        ///  called a calibration rig or calibration pattern, and OpenCV has built-in support for a chessboard as
        ///  a calibration rig (see @ref findChessboardCorners). Currently, initialization of intrinsic
        ///  parameters (when @ref CALIB_USE_INTRINSIC_GUESS is not set) is only implemented for planar calibration
        ///  patterns (where Z-coordinates of the object points must be all zeros). 3D calibration rigs can also
        ///  be used as long as initial cameraMatrix is provided.
        ///  
        ///  The algorithm performs the following steps:
        ///  
        ///  -   Compute the initial intrinsic parameters (the option only available for planar calibration
        ///      patterns) or read them from the input parameters. The distortion coefficients are all set to
        ///      zeros initially unless some of CALIB_FIX_K? are specified.
        ///  
        ///  -   Estimate the initial camera pose as if the intrinsic parameters have been already known. This is
        ///      done using @ref solvePnP .
        ///  
        ///  -   Run the global Levenberg-Marquardt optimization algorithm to minimize the reprojection error,
        ///      that is, the total sum of squared distances between the observed feature points imagePoints and
        ///      the projected (using the current estimates for camera parameters and the poses) object points
        ///      objectPoints. See @ref projectPoints for details.
        ///  
        ///  -   In practice, robust acquisition is essential for stable results: use multiple board poses with
        ///      significant tilt, avoid collecting all views at a single working distance, span the expected
        ///      working-distance range (a larger board with larger squares can help for longer distances).
        ///  
        ///  @note
        ///      If you use a non-square (i.e. non-N-by-N) grid and @ref findChessboardCorners for calibration,
        ///      and @ref calibrateCamera returns bad values (zero distortion coefficients, \f$c_x\f$ and
        ///      \f$c_y\f$ very far from the image center, and/or large differences between \f$f_x\f$ and
        ///      \f$f_y\f$ (ratios of 10:1 or more)), then you are probably using patternSize=cvSize(rows,cols)
        ///      instead of using patternSize=cvSize(cols,rows) in @ref findChessboardCorners.
        ///  
        ///  @note
        ///      The function may throw exceptions, if unsupported combination of parameters is provided or
        ///      the system is underconstrained.
        ///  
        ///  @note
        ///      With the default Schur complement engine, the per-view contributions are summed in parallel in
        ///      an order that depends on thread scheduling, so repeated calls with the same input can return
        ///      results that differ in the last bits. For repeatable results, call cv::setNumThreads(1) before
        ///      calibrating. The engine selected by @ref CALIB_DISABLE_SCHUR_COMPLEMENT does not sum in parallel.
        ///  
        ///  @sa
        ///     calibrateCameraRO, findChessboardCorners, solvePnP, initCameraMatrix2D, stereoCalibrate,
        ///     undistort
        /// </remarks>
        public static double calibrateCameraExtended(List<Mat> objectPoints, List<Mat> imagePoints, Size imageSize, Mat cameraMatrix, Mat distCoeffs, List<Mat> rvecs, List<Mat> tvecs, Mat stdDeviationsIntrinsics, Mat stdDeviationsExtrinsics, Mat perViewErrors)
        {
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            stdDeviationsIntrinsics?.ThrowIfDisposed();
            stdDeviationsExtrinsics?.ThrowIfDisposed();
            perViewErrors?.ThrowIfDisposed();
            using Mat objectPoints_mat = Converters.vector_Mat_to_Mat(objectPoints);
            using Mat imagePoints_mat = Converters.vector_Mat_to_Mat(imagePoints);
            using Mat rvecs_mat = new Mat();
            using Mat tvecs_mat = new Mat();
            double retVal = calib_Calib_calibrateCameraExtended_12(objectPoints_mat._nativeObj, imagePoints_mat._nativeObj, imageSize.width, imageSize.height, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvecs_mat._nativeObj, tvecs_mat._nativeObj, stdDeviationsIntrinsics._nativeObj, stdDeviationsExtrinsics._nativeObj, perViewErrors._nativeObj);
            Converters.Mat_to_vector_Mat(rvecs_mat, rvecs);
            Converters.Mat_to_vector_Mat(tvecs_mat, tvecs);
            return retVal;
        }

        //
        // C++:  double cv::calibrateCamera(vector_Mat objectPoints, vector_Mat imagePoints, Size imageSize, Mat& cameraMatrix, Mat& distCoeffs, vector_Mat& rvecs, vector_Mat& tvecs, int flags = 0, TermCriteria criteria = TermCriteria( TermCriteria::COUNT + TermCriteria::EPS, 500, DBL_EPSILON))
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static double calibrateCamera(List<Mat> objectPoints, List<Mat> imagePoints, Size imageSize, Mat cameraMatrix, Mat distCoeffs, List<Mat> rvecs, List<Mat> tvecs, int flags, TermCriteria criteria)
        {
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            using Mat objectPoints_mat = Converters.vector_Mat_to_Mat(objectPoints);
            using Mat imagePoints_mat = Converters.vector_Mat_to_Mat(imagePoints);
            using Mat rvecs_mat = new Mat();
            using Mat tvecs_mat = new Mat();
            double retVal = calib_Calib_calibrateCamera_10(objectPoints_mat._nativeObj, imagePoints_mat._nativeObj, imageSize.width, imageSize.height, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvecs_mat._nativeObj, tvecs_mat._nativeObj, flags, criteria.type, criteria.maxCount, criteria.epsilon);
            Converters.Mat_to_vector_Mat(rvecs_mat, rvecs);
            Converters.Mat_to_vector_Mat(tvecs_mat, tvecs);
            return retVal;
        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static double calibrateCamera(List<Mat> objectPoints, List<Mat> imagePoints, Size imageSize, Mat cameraMatrix, Mat distCoeffs, List<Mat> rvecs, List<Mat> tvecs, int flags)
        {
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            using Mat objectPoints_mat = Converters.vector_Mat_to_Mat(objectPoints);
            using Mat imagePoints_mat = Converters.vector_Mat_to_Mat(imagePoints);
            using Mat rvecs_mat = new Mat();
            using Mat tvecs_mat = new Mat();
            double retVal = calib_Calib_calibrateCamera_11(objectPoints_mat._nativeObj, imagePoints_mat._nativeObj, imageSize.width, imageSize.height, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvecs_mat._nativeObj, tvecs_mat._nativeObj, flags);
            Converters.Mat_to_vector_Mat(rvecs_mat, rvecs);
            Converters.Mat_to_vector_Mat(tvecs_mat, tvecs);
            return retVal;
        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static double calibrateCamera(List<Mat> objectPoints, List<Mat> imagePoints, Size imageSize, Mat cameraMatrix, Mat distCoeffs, List<Mat> rvecs, List<Mat> tvecs)
        {
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            using Mat objectPoints_mat = Converters.vector_Mat_to_Mat(objectPoints);
            using Mat imagePoints_mat = Converters.vector_Mat_to_Mat(imagePoints);
            using Mat rvecs_mat = new Mat();
            using Mat tvecs_mat = new Mat();
            double retVal = calib_Calib_calibrateCamera_12(objectPoints_mat._nativeObj, imagePoints_mat._nativeObj, imageSize.width, imageSize.height, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvecs_mat._nativeObj, tvecs_mat._nativeObj);
            Converters.Mat_to_vector_Mat(rvecs_mat, rvecs);
            Converters.Mat_to_vector_Mat(tvecs_mat, tvecs);
            return retVal;
        }

        //
        // C++:  double cv::calibrateCameraRO(vector_Mat objectPoints, vector_Mat imagePoints, Size imageSize, int iFixedPoint, Mat& cameraMatrix, Mat& distCoeffs, vector_Mat& rvecs, vector_Mat& tvecs, Mat& newObjPoints, Mat& stdDeviationsIntrinsics, Mat& stdDeviationsExtrinsics, Mat& stdDeviationsObjPoints, Mat& perViewErrors, int flags = 0, TermCriteria criteria = TermCriteria( TermCriteria::COUNT + TermCriteria::EPS, 500, DBL_EPSILON))
        //

        /// <summary>
        ///  Finds the camera intrinsic and extrinsic parameters from several views of a calibration pattern.
        /// </summary>
        /// <remarks>
        ///  This function is an extension of #calibrateCamera with the method of releasing object which was
        ///  proposed in @cite strobl2011iccv. In many common cases with inaccurate, unmeasured, roughly planar
        ///  targets (calibration plates), this method can dramatically improve the precision of the estimated
        ///  camera parameters. Both the object-releasing method and standard method are supported by this
        ///  function. Use the parameter **iFixedPoint** for method selection. In the internal implementation,
        ///  #calibrateCamera is a wrapper for this function.
        /// </remarks>
        /// <param name="objectPoints">
        /// Vector of vectors of calibration pattern points in the calibration pattern
        ///  coordinate space. See #calibrateCamera for details. If the method of releasing object to be used,
        ///  the identical calibration board must be used in each view and it must be fully visible, and all
        ///  objectPoints[i] must be the same and all points should be roughly close to a plane. **The calibration
        ///  target has to be rigid, or at least static if the camera (rather than the calibration target) is
        ///  shifted for grabbing images.**
        /// </param>
        /// <param name="imagePoints">
        /// Vector of vectors of the projections of calibration pattern points. See
        ///  #calibrateCamera for details.
        /// </param>
        /// <param name="imageSize">
        /// Size of the image used only to initialize the intrinsic camera matrix.
        /// </param>
        /// <param name="iFixedPoint">
        /// The index of the 3D object point in objectPoints[0] to be fixed. It also acts as
        ///  a switch for calibration method selection. If object-releasing method to be used, pass in the
        ///  parameter in the range of [1, objectPoints[0].size()-2], otherwise a value out of this range will
        ///  make standard calibration method selected. Usually the top-right corner point of the calibration
        ///  board grid is recommended to be fixed when object-releasing method being utilized. According to
        ///  \cite strobl2011iccv, two other points are also fixed. In this implementation, objectPoints[0].front
        ///  and objectPoints[0].back.z are used. With object-releasing method, accurate rvecs, tvecs and
        ///  newObjPoints are only possible if coordinates of these three fixed points are accurate enough.
        /// </param>
        /// <param name="cameraMatrix">
        /// Output 3x3 floating-point camera matrix. See #calibrateCamera for details.
        /// </param>
        /// <param name="distCoeffs">
        /// Output vector of distortion coefficients. See #calibrateCamera for details.
        /// </param>
        /// <param name="rvecs">
        /// Output vector of rotation vectors estimated for each pattern view. See #calibrateCamera
        ///  for details.
        /// </param>
        /// <param name="tvecs">
        /// Output vector of translation vectors estimated for each pattern view.
        /// </param>
        /// <param name="newObjPoints">
        /// The updated output vector of calibration pattern points. The coordinates might
        ///  be scaled based on three fixed points. The returned coordinates are accurate only if the above
        ///  mentioned three fixed points are accurate. If not needed, noArray() can be passed in. This parameter
        ///  is ignored with standard calibration method. The output has the same depth as objectPoints[0]
        ///  (CV_32F or CV_64F).
        /// </param>
        /// <param name="stdDeviationsIntrinsics">
        /// Output vector of standard deviations estimated for intrinsic parameters.
        ///  See #calibrateCamera for details.
        /// </param>
        /// <param name="stdDeviationsExtrinsics">
        /// Output vector of standard deviations estimated for extrinsic parameters.
        ///  See #calibrateCamera for details.
        /// </param>
        /// <param name="stdDeviationsObjPoints">
        /// Output vector of standard deviations estimated for refined coordinates
        ///  of calibration pattern points. It has the same size and order as objectPoints[0] vector. This
        ///  parameter is ignored with standard calibration method.
        /// </param>
        /// <param name="perViewErrors">
        /// Output vector of the RMS re-projection error estimated for each pattern view.
        /// </param>
        /// <param name="flags">
        /// Different flags that may be zero or a combination of some predefined values. See
        ///  #calibrateCamera for details. If the method of releasing object is used, the calibration time may
        ///  be much longer. CALIB_USE_QR or CALIB_USE_LU could be used for faster calibration with potentially
        ///  less precise and less stable in some rare cases.
        /// </param>
        /// <param name="criteria">
        /// Termination criteria for the iterative optimization algorithm.
        /// </param>
        /// <returns>
        ///  the overall RMS re-projection error.
        /// </returns>
        /// <remarks>
        ///  The function estimates the intrinsic camera parameters and extrinsic parameters for each of the
        ///  views. The object-releasing extension follows @cite strobl2011iccv and uses the same optimization
        ///  core as #calibrateCamera. See #calibrateCamera for other detailed explanations.
        ///  @sa
        ///     calibrateCamera, findChessboardCorners, solvePnP, initCameraMatrix2D, stereoCalibrate, undistort
        /// </remarks>
        public static double calibrateCameraROExtended(List<Mat> objectPoints, List<Mat> imagePoints, Size imageSize, int iFixedPoint, Mat cameraMatrix, Mat distCoeffs, List<Mat> rvecs, List<Mat> tvecs, Mat newObjPoints, Mat stdDeviationsIntrinsics, Mat stdDeviationsExtrinsics, Mat stdDeviationsObjPoints, Mat perViewErrors, int flags, TermCriteria criteria)
        {
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            newObjPoints?.ThrowIfDisposed();
            stdDeviationsIntrinsics?.ThrowIfDisposed();
            stdDeviationsExtrinsics?.ThrowIfDisposed();
            stdDeviationsObjPoints?.ThrowIfDisposed();
            perViewErrors?.ThrowIfDisposed();
            using Mat objectPoints_mat = Converters.vector_Mat_to_Mat(objectPoints);
            using Mat imagePoints_mat = Converters.vector_Mat_to_Mat(imagePoints);
            using Mat rvecs_mat = new Mat();
            using Mat tvecs_mat = new Mat();
            double retVal = calib_Calib_calibrateCameraROExtended_10(objectPoints_mat._nativeObj, imagePoints_mat._nativeObj, imageSize.width, imageSize.height, iFixedPoint, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvecs_mat._nativeObj, tvecs_mat._nativeObj, newObjPoints._nativeObj, stdDeviationsIntrinsics._nativeObj, stdDeviationsExtrinsics._nativeObj, stdDeviationsObjPoints._nativeObj, perViewErrors._nativeObj, flags, criteria.type, criteria.maxCount, criteria.epsilon);
            Converters.Mat_to_vector_Mat(rvecs_mat, rvecs);
            Converters.Mat_to_vector_Mat(tvecs_mat, tvecs);
            return retVal;
        }

        /// <summary>
        ///  Finds the camera intrinsic and extrinsic parameters from several views of a calibration pattern.
        /// </summary>
        /// <remarks>
        ///  This function is an extension of #calibrateCamera with the method of releasing object which was
        ///  proposed in @cite strobl2011iccv. In many common cases with inaccurate, unmeasured, roughly planar
        ///  targets (calibration plates), this method can dramatically improve the precision of the estimated
        ///  camera parameters. Both the object-releasing method and standard method are supported by this
        ///  function. Use the parameter **iFixedPoint** for method selection. In the internal implementation,
        ///  #calibrateCamera is a wrapper for this function.
        /// </remarks>
        /// <param name="objectPoints">
        /// Vector of vectors of calibration pattern points in the calibration pattern
        ///  coordinate space. See #calibrateCamera for details. If the method of releasing object to be used,
        ///  the identical calibration board must be used in each view and it must be fully visible, and all
        ///  objectPoints[i] must be the same and all points should be roughly close to a plane. **The calibration
        ///  target has to be rigid, or at least static if the camera (rather than the calibration target) is
        ///  shifted for grabbing images.**
        /// </param>
        /// <param name="imagePoints">
        /// Vector of vectors of the projections of calibration pattern points. See
        ///  #calibrateCamera for details.
        /// </param>
        /// <param name="imageSize">
        /// Size of the image used only to initialize the intrinsic camera matrix.
        /// </param>
        /// <param name="iFixedPoint">
        /// The index of the 3D object point in objectPoints[0] to be fixed. It also acts as
        ///  a switch for calibration method selection. If object-releasing method to be used, pass in the
        ///  parameter in the range of [1, objectPoints[0].size()-2], otherwise a value out of this range will
        ///  make standard calibration method selected. Usually the top-right corner point of the calibration
        ///  board grid is recommended to be fixed when object-releasing method being utilized. According to
        ///  \cite strobl2011iccv, two other points are also fixed. In this implementation, objectPoints[0].front
        ///  and objectPoints[0].back.z are used. With object-releasing method, accurate rvecs, tvecs and
        ///  newObjPoints are only possible if coordinates of these three fixed points are accurate enough.
        /// </param>
        /// <param name="cameraMatrix">
        /// Output 3x3 floating-point camera matrix. See #calibrateCamera for details.
        /// </param>
        /// <param name="distCoeffs">
        /// Output vector of distortion coefficients. See #calibrateCamera for details.
        /// </param>
        /// <param name="rvecs">
        /// Output vector of rotation vectors estimated for each pattern view. See #calibrateCamera
        ///  for details.
        /// </param>
        /// <param name="tvecs">
        /// Output vector of translation vectors estimated for each pattern view.
        /// </param>
        /// <param name="newObjPoints">
        /// The updated output vector of calibration pattern points. The coordinates might
        ///  be scaled based on three fixed points. The returned coordinates are accurate only if the above
        ///  mentioned three fixed points are accurate. If not needed, noArray() can be passed in. This parameter
        ///  is ignored with standard calibration method. The output has the same depth as objectPoints[0]
        ///  (CV_32F or CV_64F).
        /// </param>
        /// <param name="stdDeviationsIntrinsics">
        /// Output vector of standard deviations estimated for intrinsic parameters.
        ///  See #calibrateCamera for details.
        /// </param>
        /// <param name="stdDeviationsExtrinsics">
        /// Output vector of standard deviations estimated for extrinsic parameters.
        ///  See #calibrateCamera for details.
        /// </param>
        /// <param name="stdDeviationsObjPoints">
        /// Output vector of standard deviations estimated for refined coordinates
        ///  of calibration pattern points. It has the same size and order as objectPoints[0] vector. This
        ///  parameter is ignored with standard calibration method.
        /// </param>
        /// <param name="perViewErrors">
        /// Output vector of the RMS re-projection error estimated for each pattern view.
        /// </param>
        /// <param name="flags">
        /// Different flags that may be zero or a combination of some predefined values. See
        ///  #calibrateCamera for details. If the method of releasing object is used, the calibration time may
        ///  be much longer. CALIB_USE_QR or CALIB_USE_LU could be used for faster calibration with potentially
        ///  less precise and less stable in some rare cases.
        /// </param>
        /// <param name="criteria">
        /// Termination criteria for the iterative optimization algorithm.
        /// </param>
        /// <returns>
        ///  the overall RMS re-projection error.
        /// </returns>
        /// <remarks>
        ///  The function estimates the intrinsic camera parameters and extrinsic parameters for each of the
        ///  views. The object-releasing extension follows @cite strobl2011iccv and uses the same optimization
        ///  core as #calibrateCamera. See #calibrateCamera for other detailed explanations.
        ///  @sa
        ///     calibrateCamera, findChessboardCorners, solvePnP, initCameraMatrix2D, stereoCalibrate, undistort
        /// </remarks>
        public static double calibrateCameraROExtended(List<Mat> objectPoints, List<Mat> imagePoints, Size imageSize, int iFixedPoint, Mat cameraMatrix, Mat distCoeffs, List<Mat> rvecs, List<Mat> tvecs, Mat newObjPoints, Mat stdDeviationsIntrinsics, Mat stdDeviationsExtrinsics, Mat stdDeviationsObjPoints, Mat perViewErrors, int flags)
        {
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            newObjPoints?.ThrowIfDisposed();
            stdDeviationsIntrinsics?.ThrowIfDisposed();
            stdDeviationsExtrinsics?.ThrowIfDisposed();
            stdDeviationsObjPoints?.ThrowIfDisposed();
            perViewErrors?.ThrowIfDisposed();
            using Mat objectPoints_mat = Converters.vector_Mat_to_Mat(objectPoints);
            using Mat imagePoints_mat = Converters.vector_Mat_to_Mat(imagePoints);
            using Mat rvecs_mat = new Mat();
            using Mat tvecs_mat = new Mat();
            double retVal = calib_Calib_calibrateCameraROExtended_11(objectPoints_mat._nativeObj, imagePoints_mat._nativeObj, imageSize.width, imageSize.height, iFixedPoint, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvecs_mat._nativeObj, tvecs_mat._nativeObj, newObjPoints._nativeObj, stdDeviationsIntrinsics._nativeObj, stdDeviationsExtrinsics._nativeObj, stdDeviationsObjPoints._nativeObj, perViewErrors._nativeObj, flags);
            Converters.Mat_to_vector_Mat(rvecs_mat, rvecs);
            Converters.Mat_to_vector_Mat(tvecs_mat, tvecs);
            return retVal;
        }

        /// <summary>
        ///  Finds the camera intrinsic and extrinsic parameters from several views of a calibration pattern.
        /// </summary>
        /// <remarks>
        ///  This function is an extension of #calibrateCamera with the method of releasing object which was
        ///  proposed in @cite strobl2011iccv. In many common cases with inaccurate, unmeasured, roughly planar
        ///  targets (calibration plates), this method can dramatically improve the precision of the estimated
        ///  camera parameters. Both the object-releasing method and standard method are supported by this
        ///  function. Use the parameter **iFixedPoint** for method selection. In the internal implementation,
        ///  #calibrateCamera is a wrapper for this function.
        /// </remarks>
        /// <param name="objectPoints">
        /// Vector of vectors of calibration pattern points in the calibration pattern
        ///  coordinate space. See #calibrateCamera for details. If the method of releasing object to be used,
        ///  the identical calibration board must be used in each view and it must be fully visible, and all
        ///  objectPoints[i] must be the same and all points should be roughly close to a plane. **The calibration
        ///  target has to be rigid, or at least static if the camera (rather than the calibration target) is
        ///  shifted for grabbing images.**
        /// </param>
        /// <param name="imagePoints">
        /// Vector of vectors of the projections of calibration pattern points. See
        ///  #calibrateCamera for details.
        /// </param>
        /// <param name="imageSize">
        /// Size of the image used only to initialize the intrinsic camera matrix.
        /// </param>
        /// <param name="iFixedPoint">
        /// The index of the 3D object point in objectPoints[0] to be fixed. It also acts as
        ///  a switch for calibration method selection. If object-releasing method to be used, pass in the
        ///  parameter in the range of [1, objectPoints[0].size()-2], otherwise a value out of this range will
        ///  make standard calibration method selected. Usually the top-right corner point of the calibration
        ///  board grid is recommended to be fixed when object-releasing method being utilized. According to
        ///  \cite strobl2011iccv, two other points are also fixed. In this implementation, objectPoints[0].front
        ///  and objectPoints[0].back.z are used. With object-releasing method, accurate rvecs, tvecs and
        ///  newObjPoints are only possible if coordinates of these three fixed points are accurate enough.
        /// </param>
        /// <param name="cameraMatrix">
        /// Output 3x3 floating-point camera matrix. See #calibrateCamera for details.
        /// </param>
        /// <param name="distCoeffs">
        /// Output vector of distortion coefficients. See #calibrateCamera for details.
        /// </param>
        /// <param name="rvecs">
        /// Output vector of rotation vectors estimated for each pattern view. See #calibrateCamera
        ///  for details.
        /// </param>
        /// <param name="tvecs">
        /// Output vector of translation vectors estimated for each pattern view.
        /// </param>
        /// <param name="newObjPoints">
        /// The updated output vector of calibration pattern points. The coordinates might
        ///  be scaled based on three fixed points. The returned coordinates are accurate only if the above
        ///  mentioned three fixed points are accurate. If not needed, noArray() can be passed in. This parameter
        ///  is ignored with standard calibration method. The output has the same depth as objectPoints[0]
        ///  (CV_32F or CV_64F).
        /// </param>
        /// <param name="stdDeviationsIntrinsics">
        /// Output vector of standard deviations estimated for intrinsic parameters.
        ///  See #calibrateCamera for details.
        /// </param>
        /// <param name="stdDeviationsExtrinsics">
        /// Output vector of standard deviations estimated for extrinsic parameters.
        ///  See #calibrateCamera for details.
        /// </param>
        /// <param name="stdDeviationsObjPoints">
        /// Output vector of standard deviations estimated for refined coordinates
        ///  of calibration pattern points. It has the same size and order as objectPoints[0] vector. This
        ///  parameter is ignored with standard calibration method.
        /// </param>
        /// <param name="perViewErrors">
        /// Output vector of the RMS re-projection error estimated for each pattern view.
        /// </param>
        /// <param name="flags">
        /// Different flags that may be zero or a combination of some predefined values. See
        ///  #calibrateCamera for details. If the method of releasing object is used, the calibration time may
        ///  be much longer. CALIB_USE_QR or CALIB_USE_LU could be used for faster calibration with potentially
        ///  less precise and less stable in some rare cases.
        /// </param>
        /// <param name="criteria">
        /// Termination criteria for the iterative optimization algorithm.
        /// </param>
        /// <returns>
        ///  the overall RMS re-projection error.
        /// </returns>
        /// <remarks>
        ///  The function estimates the intrinsic camera parameters and extrinsic parameters for each of the
        ///  views. The object-releasing extension follows @cite strobl2011iccv and uses the same optimization
        ///  core as #calibrateCamera. See #calibrateCamera for other detailed explanations.
        ///  @sa
        ///     calibrateCamera, findChessboardCorners, solvePnP, initCameraMatrix2D, stereoCalibrate, undistort
        /// </remarks>
        public static double calibrateCameraROExtended(List<Mat> objectPoints, List<Mat> imagePoints, Size imageSize, int iFixedPoint, Mat cameraMatrix, Mat distCoeffs, List<Mat> rvecs, List<Mat> tvecs, Mat newObjPoints, Mat stdDeviationsIntrinsics, Mat stdDeviationsExtrinsics, Mat stdDeviationsObjPoints, Mat perViewErrors)
        {
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            newObjPoints?.ThrowIfDisposed();
            stdDeviationsIntrinsics?.ThrowIfDisposed();
            stdDeviationsExtrinsics?.ThrowIfDisposed();
            stdDeviationsObjPoints?.ThrowIfDisposed();
            perViewErrors?.ThrowIfDisposed();
            using Mat objectPoints_mat = Converters.vector_Mat_to_Mat(objectPoints);
            using Mat imagePoints_mat = Converters.vector_Mat_to_Mat(imagePoints);
            using Mat rvecs_mat = new Mat();
            using Mat tvecs_mat = new Mat();
            double retVal = calib_Calib_calibrateCameraROExtended_12(objectPoints_mat._nativeObj, imagePoints_mat._nativeObj, imageSize.width, imageSize.height, iFixedPoint, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvecs_mat._nativeObj, tvecs_mat._nativeObj, newObjPoints._nativeObj, stdDeviationsIntrinsics._nativeObj, stdDeviationsExtrinsics._nativeObj, stdDeviationsObjPoints._nativeObj, perViewErrors._nativeObj);
            Converters.Mat_to_vector_Mat(rvecs_mat, rvecs);
            Converters.Mat_to_vector_Mat(tvecs_mat, tvecs);
            return retVal;
        }

        //
        // C++:  double cv::calibrateCameraRO(vector_Mat objectPoints, vector_Mat imagePoints, Size imageSize, int iFixedPoint, Mat& cameraMatrix, Mat& distCoeffs, vector_Mat& rvecs, vector_Mat& tvecs, Mat& newObjPoints, int flags = 0, TermCriteria criteria = TermCriteria( TermCriteria::COUNT + TermCriteria::EPS, 500, DBL_EPSILON))
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static double calibrateCameraRO(List<Mat> objectPoints, List<Mat> imagePoints, Size imageSize, int iFixedPoint, Mat cameraMatrix, Mat distCoeffs, List<Mat> rvecs, List<Mat> tvecs, Mat newObjPoints, int flags, TermCriteria criteria)
        {
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            newObjPoints?.ThrowIfDisposed();
            using Mat objectPoints_mat = Converters.vector_Mat_to_Mat(objectPoints);
            using Mat imagePoints_mat = Converters.vector_Mat_to_Mat(imagePoints);
            using Mat rvecs_mat = new Mat();
            using Mat tvecs_mat = new Mat();
            double retVal = calib_Calib_calibrateCameraRO_10(objectPoints_mat._nativeObj, imagePoints_mat._nativeObj, imageSize.width, imageSize.height, iFixedPoint, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvecs_mat._nativeObj, tvecs_mat._nativeObj, newObjPoints._nativeObj, flags, criteria.type, criteria.maxCount, criteria.epsilon);
            Converters.Mat_to_vector_Mat(rvecs_mat, rvecs);
            Converters.Mat_to_vector_Mat(tvecs_mat, tvecs);
            return retVal;
        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static double calibrateCameraRO(List<Mat> objectPoints, List<Mat> imagePoints, Size imageSize, int iFixedPoint, Mat cameraMatrix, Mat distCoeffs, List<Mat> rvecs, List<Mat> tvecs, Mat newObjPoints, int flags)
        {
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            newObjPoints?.ThrowIfDisposed();
            using Mat objectPoints_mat = Converters.vector_Mat_to_Mat(objectPoints);
            using Mat imagePoints_mat = Converters.vector_Mat_to_Mat(imagePoints);
            using Mat rvecs_mat = new Mat();
            using Mat tvecs_mat = new Mat();
            double retVal = calib_Calib_calibrateCameraRO_11(objectPoints_mat._nativeObj, imagePoints_mat._nativeObj, imageSize.width, imageSize.height, iFixedPoint, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvecs_mat._nativeObj, tvecs_mat._nativeObj, newObjPoints._nativeObj, flags);
            Converters.Mat_to_vector_Mat(rvecs_mat, rvecs);
            Converters.Mat_to_vector_Mat(tvecs_mat, tvecs);
            return retVal;
        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static double calibrateCameraRO(List<Mat> objectPoints, List<Mat> imagePoints, Size imageSize, int iFixedPoint, Mat cameraMatrix, Mat distCoeffs, List<Mat> rvecs, List<Mat> tvecs, Mat newObjPoints)
        {
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            newObjPoints?.ThrowIfDisposed();
            using Mat objectPoints_mat = Converters.vector_Mat_to_Mat(objectPoints);
            using Mat imagePoints_mat = Converters.vector_Mat_to_Mat(imagePoints);
            using Mat rvecs_mat = new Mat();
            using Mat tvecs_mat = new Mat();
            double retVal = calib_Calib_calibrateCameraRO_12(objectPoints_mat._nativeObj, imagePoints_mat._nativeObj, imageSize.width, imageSize.height, iFixedPoint, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvecs_mat._nativeObj, tvecs_mat._nativeObj, newObjPoints._nativeObj);
            Converters.Mat_to_vector_Mat(rvecs_mat, rvecs);
            Converters.Mat_to_vector_Mat(tvecs_mat, tvecs);
            return retVal;
        }

        //
        // C++:  double cv::stereoCalibrate(vector_Mat objectPoints, vector_Mat imagePoints1, vector_Mat imagePoints2, Mat& cameraMatrix1, Mat& distCoeffs1, Mat& cameraMatrix2, Mat& distCoeffs2, Size imageSize, Mat& R, Mat& T, Mat& E, Mat& F, vector_Mat& rvecs, vector_Mat& tvecs, Mat& perViewErrors, int flags = CALIB_FIX_INTRINSIC, TermCriteria criteria = TermCriteria(TermCriteria::COUNT+TermCriteria::EPS, 100, 1e-6))
        //

        /// <summary>
        ///  Calibrates a stereo camera set up. This function finds the intrinsic parameters
        ///  for each of the two cameras and the extrinsic parameters between the two cameras.
        /// </summary>
        /// <param name="objectPoints">
        /// Vector of vectors of the calibration pattern points. The same structure as
        ///  in @ref calibrateCamera. For each pattern view, both cameras need to see the same object
        ///  points. Therefore, objectPoints.size(), imagePoints1.size(), and imagePoints2.size() need to be
        ///  equal as well as objectPoints[i].size(), imagePoints1[i].size(), and imagePoints2[i].size() need to
        ///  be equal for each i.
        /// </param>
        /// <param name="imagePoints1">
        /// Vector of vectors of the projections of the calibration pattern points,
        ///  observed by the first camera. The same structure as in @ref calibrateCamera.
        /// </param>
        /// <param name="imagePoints2">
        /// Vector of vectors of the projections of the calibration pattern points,
        ///  observed by the second camera. The same structure as in @ref calibrateCamera.
        /// </param>
        /// <param name="cameraMatrix1">
        /// Input/output camera intrinsic matrix for the first camera, the same as in
        ///  @ref calibrateCamera. Furthermore, for the stereo case, additional flags may be used, see below.
        /// </param>
        /// <param name="distCoeffs1">
        /// Input/output vector of distortion coefficients, the same as in
        ///  @ref calibrateCamera.
        /// </param>
        /// <param name="cameraMatrix2">
        /// Input/output second camera intrinsic matrix for the second camera. See description for
        ///  cameraMatrix1.
        /// </param>
        /// <param name="distCoeffs2">
        /// Input/output lens distortion coefficients for the second camera. See
        ///  description for distCoeffs1.
        /// </param>
        /// <param name="imageSize">
        /// Size of the image used only to initialize the camera intrinsic matrices.
        /// </param>
        /// <param name="R">
        /// Output rotation matrix. Together with the translation vector T, this matrix brings
        ///  points given in the first camera's coordinate system to points in the second camera's
        ///  coordinate system. In more technical terms, the tuple of R and T performs a change of basis
        ///  from the first camera's coordinate system to the second camera's coordinate system. Due to its
        ///  duality, this tuple is equivalent to the position of the first camera with respect to the
        ///  second camera coordinate system.
        /// </param>
        /// <param name="T">
        /// Output translation vector, see description above.
        /// </param>
        /// <param name="E">
        /// Output essential matrix.
        /// </param>
        /// <param name="F">
        /// Output fundamental matrix.
        /// </param>
        /// <param name="rvecs">
        /// Output vector of rotation vectors ( @ref Rodrigues ) estimated for each pattern view in the
        ///  coordinate system of the first camera of the stereo pair (e.g. std::vector&lt;cv::Mat&gt;). More in detail, each
        ///  i-th rotation vector together with the corresponding i-th translation vector (see the next output parameter
        ///  description) brings the calibration pattern from the object coordinate space (in which object points are
        ///  specified) to the camera coordinate space of the first camera of the stereo pair. In more technical terms,
        ///  the tuple of the i-th rotation and translation vector performs a change of basis from object coordinate space
        ///  to camera coordinate space of the first camera of the stereo pair.
        /// </param>
        /// <param name="tvecs">
        /// Output vector of translation vectors estimated for each pattern view, see parameter description
        ///  of previous output parameter ( rvecs ).
        /// </param>
        /// <param name="perViewErrors">
        /// Output vector of the RMS re-projection error estimated for each pattern view.
        /// </param>
        /// <param name="flags">
        /// Different flags that may be zero or a combination of the following values:
        ///  -   @ref CALIB_FIX_INTRINSIC Fix cameraMatrix? and distCoeffs? so that only R, T, E, and F
        ///  matrices are estimated.
        ///  -   @ref CALIB_USE_INTRINSIC_GUESS Optimize some or all of the intrinsic parameters
        ///  according to the specified flags. Initial values are provided by the user.
        ///  -   @ref CALIB_USE_EXTRINSIC_GUESS R and T contain valid initial values that are optimized further.
        ///  Otherwise R and T are initialized to the median value of the pattern views (each dimension separately).
        ///  -   @ref CALIB_FIX_PRINCIPAL_POINT Fix the principal points during the optimization.
        ///  -   @ref CALIB_FIX_FOCAL_LENGTH Fix \f$f^{(j)}_x\f$ and \f$f^{(j)}_y\f$ .
        ///  -   @ref CALIB_FIX_ASPECT_RATIO Optimize \f$f^{(j)}_y\f$ . Fix the ratio \f$f^{(j)}_x/f^{(j)}_y\f$
        ///  .
        ///  -   @ref CALIB_SAME_FOCAL_LENGTH Enforce \f$f^{(0)}_x=f^{(1)}_x\f$ and \f$f^{(0)}_y=f^{(1)}_y\f$ .
        ///  -   @ref CALIB_ZERO_TANGENT_DIST Set tangential distortion coefficients for each camera to
        ///  zeros and fix there.
        ///  -   @ref CALIB_FIX_K1,..., @ref CALIB_FIX_K6 Do not change the corresponding radial
        ///  distortion coefficient during the optimization. If @ref CALIB_USE_INTRINSIC_GUESS is set,
        ///  the coefficient from the supplied distCoeffs matrix is used. Otherwise, it is set to 0.
        ///  -   @ref CALIB_RATIONAL_MODEL Enable coefficients k4, k5, and k6. To provide the backward
        ///  compatibility, this extra flag should be explicitly specified to make the calibration
        ///  function use the rational model and return 8 coefficients. If the flag is not set, the
        ///  function computes and returns only 5 distortion coefficients.
        ///  -   @ref CALIB_THIN_PRISM_MODEL Coefficients s1, s2, s3 and s4 are enabled. To provide the
        ///  backward compatibility, this extra flag should be explicitly specified to make the
        ///  calibration function use the thin prism model and return 12 coefficients. If the flag is not
        ///  set, the function computes and returns only 5 distortion coefficients.
        ///  -   @ref CALIB_FIX_S1_S2_S3_S4 The thin prism distortion coefficients are not changed during
        ///  the optimization. If @ref CALIB_USE_INTRINSIC_GUESS is set, the coefficient from the
        ///  supplied distCoeffs matrix is used. Otherwise, it is set to 0.
        ///  -   @ref CALIB_TILTED_MODEL Coefficients tauX and tauY are enabled. To provide the
        ///  backward compatibility, this extra flag should be explicitly specified to make the
        ///  calibration function use the tilted sensor model and return 14 coefficients. If the flag is not
        ///  set, the function computes and returns only 5 distortion coefficients.
        ///  -   @ref CALIB_FIX_TAUX_TAUY The coefficients of the tilted sensor model are not changed during
        ///  the optimization. If @ref CALIB_USE_INTRINSIC_GUESS is set, the coefficient from the
        ///  supplied distCoeffs matrix is used. Otherwise, it is set to 0.
        /// </param>
        /// <param name="criteria">
        /// Termination criteria for the iterative optimization algorithm.
        /// </param>
        /// <remarks>
        ///  The function estimates the transformation between two cameras making a stereo pair. If one computes
        ///  the poses of an object relative to the first camera and to the second camera,
        ///  ( \f$R_1\f$,\f$T_1\f$ ) and (\f$R_2\f$,\f$T_2\f$), respectively, for a stereo camera where the
        ///  relative position and orientation between the two cameras are fixed, then those poses definitely
        ///  relate to each other. This means, if the relative position and orientation (\f$R\f$,\f$T\f$) of the
        ///  two cameras is known, it is possible to compute (\f$R_2\f$,\f$T_2\f$) when (\f$R_1\f$,\f$T_1\f$) is
        ///  given. This is what the described function does. It computes (\f$R\f$,\f$T\f$) such that:
        ///  
        ///  \f[R_2=R R_1\f]
        ///  \f[T_2=R T_1 + T.\f]
        ///  
        ///  Therefore, one can compute the coordinate representation of a 3D point for the second camera's
        ///  coordinate system when given the point's coordinate representation in the first camera's coordinate
        ///  system:
        ///  
        ///  \f[\begin{bmatrix}
        ///  X_2 \\
        ///  Y_2 \\
        ///  Z_2 \\
        ///  1
        ///  \end{bmatrix} = \begin{bmatrix}
        ///  R & T \\
        ///  0 & 1
        ///  \end{bmatrix} \begin{bmatrix}
        ///  X_1 \\
        ///  Y_1 \\
        ///  Z_1 \\
        ///  1
        ///  \end{bmatrix}.\f]
        ///  
        ///  
        ///  Optionally, it computes the essential matrix E:
        ///  
        ///  \f[E= \vecthreethree{0}{-T_2}{T_1}{T_2}{0}{-T_0}{-T_1}{T_0}{0} R\f]
        ///  
        ///  where \f$T_i\f$ are components of the translation vector \f$T\f$ : \f$T=[T_0, T_1, T_2]^T\f$ .
        ///  And the function can also compute the fundamental matrix F:
        ///  
        ///  \f[F = cameraMatrix2^{-T}\cdot E \cdot cameraMatrix1^{-1}\f]
        ///  
        ///  Besides the stereo-related information, the function can also perform a full calibration of each of
        ///  the two cameras. However, due to the high dimensionality of the parameter space and noise in the
        ///  input data, the function can diverge from the correct solution. If the intrinsic parameters can be
        ///  estimated with high accuracy for each of the cameras individually (for example, using
        ///  #calibrateCamera ), you are recommended to do so and then pass @ref CALIB_FIX_INTRINSIC flag to the
        ///  function along with the computed intrinsic parameters. Otherwise, if all the parameters are
        ///  estimated at once, it makes sense to restrict some parameters, for example, pass
        ///   @ref CALIB_SAME_FOCAL_LENGTH and @ref CALIB_ZERO_TANGENT_DIST flags, which is usually a
        ///  reasonable assumption.
        ///  
        ///  Similarly to #calibrateCamera, the function minimizes the total re-projection error for all the
        ///  points in all the available views from both cameras. The function returns the final value of the
        ///  re-projection error.
        /// </remarks>
        public static double stereoCalibrateExtended(List<Mat> objectPoints, List<Mat> imagePoints1, List<Mat> imagePoints2, Mat cameraMatrix1, Mat distCoeffs1, Mat cameraMatrix2, Mat distCoeffs2, Size imageSize, Mat R, Mat T, Mat E, Mat F, List<Mat> rvecs, List<Mat> tvecs, Mat perViewErrors, int flags, TermCriteria criteria)
        {
            cameraMatrix1?.ThrowIfDisposed();
            distCoeffs1?.ThrowIfDisposed();
            cameraMatrix2?.ThrowIfDisposed();
            distCoeffs2?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            T?.ThrowIfDisposed();
            E?.ThrowIfDisposed();
            F?.ThrowIfDisposed();
            perViewErrors?.ThrowIfDisposed();
            using Mat objectPoints_mat = Converters.vector_Mat_to_Mat(objectPoints);
            using Mat imagePoints1_mat = Converters.vector_Mat_to_Mat(imagePoints1);
            using Mat imagePoints2_mat = Converters.vector_Mat_to_Mat(imagePoints2);
            using Mat rvecs_mat = new Mat();
            using Mat tvecs_mat = new Mat();
            double retVal = calib_Calib_stereoCalibrateExtended_10(objectPoints_mat._nativeObj, imagePoints1_mat._nativeObj, imagePoints2_mat._nativeObj, cameraMatrix1._nativeObj, distCoeffs1._nativeObj, cameraMatrix2._nativeObj, distCoeffs2._nativeObj, imageSize.width, imageSize.height, R._nativeObj, T._nativeObj, E._nativeObj, F._nativeObj, rvecs_mat._nativeObj, tvecs_mat._nativeObj, perViewErrors._nativeObj, flags, criteria.type, criteria.maxCount, criteria.epsilon);
            Converters.Mat_to_vector_Mat(rvecs_mat, rvecs);
            Converters.Mat_to_vector_Mat(tvecs_mat, tvecs);
            return retVal;
        }

        /// <summary>
        ///  Calibrates a stereo camera set up. This function finds the intrinsic parameters
        ///  for each of the two cameras and the extrinsic parameters between the two cameras.
        /// </summary>
        /// <param name="objectPoints">
        /// Vector of vectors of the calibration pattern points. The same structure as
        ///  in @ref calibrateCamera. For each pattern view, both cameras need to see the same object
        ///  points. Therefore, objectPoints.size(), imagePoints1.size(), and imagePoints2.size() need to be
        ///  equal as well as objectPoints[i].size(), imagePoints1[i].size(), and imagePoints2[i].size() need to
        ///  be equal for each i.
        /// </param>
        /// <param name="imagePoints1">
        /// Vector of vectors of the projections of the calibration pattern points,
        ///  observed by the first camera. The same structure as in @ref calibrateCamera.
        /// </param>
        /// <param name="imagePoints2">
        /// Vector of vectors of the projections of the calibration pattern points,
        ///  observed by the second camera. The same structure as in @ref calibrateCamera.
        /// </param>
        /// <param name="cameraMatrix1">
        /// Input/output camera intrinsic matrix for the first camera, the same as in
        ///  @ref calibrateCamera. Furthermore, for the stereo case, additional flags may be used, see below.
        /// </param>
        /// <param name="distCoeffs1">
        /// Input/output vector of distortion coefficients, the same as in
        ///  @ref calibrateCamera.
        /// </param>
        /// <param name="cameraMatrix2">
        /// Input/output second camera intrinsic matrix for the second camera. See description for
        ///  cameraMatrix1.
        /// </param>
        /// <param name="distCoeffs2">
        /// Input/output lens distortion coefficients for the second camera. See
        ///  description for distCoeffs1.
        /// </param>
        /// <param name="imageSize">
        /// Size of the image used only to initialize the camera intrinsic matrices.
        /// </param>
        /// <param name="R">
        /// Output rotation matrix. Together with the translation vector T, this matrix brings
        ///  points given in the first camera's coordinate system to points in the second camera's
        ///  coordinate system. In more technical terms, the tuple of R and T performs a change of basis
        ///  from the first camera's coordinate system to the second camera's coordinate system. Due to its
        ///  duality, this tuple is equivalent to the position of the first camera with respect to the
        ///  second camera coordinate system.
        /// </param>
        /// <param name="T">
        /// Output translation vector, see description above.
        /// </param>
        /// <param name="E">
        /// Output essential matrix.
        /// </param>
        /// <param name="F">
        /// Output fundamental matrix.
        /// </param>
        /// <param name="rvecs">
        /// Output vector of rotation vectors ( @ref Rodrigues ) estimated for each pattern view in the
        ///  coordinate system of the first camera of the stereo pair (e.g. std::vector&lt;cv::Mat&gt;). More in detail, each
        ///  i-th rotation vector together with the corresponding i-th translation vector (see the next output parameter
        ///  description) brings the calibration pattern from the object coordinate space (in which object points are
        ///  specified) to the camera coordinate space of the first camera of the stereo pair. In more technical terms,
        ///  the tuple of the i-th rotation and translation vector performs a change of basis from object coordinate space
        ///  to camera coordinate space of the first camera of the stereo pair.
        /// </param>
        /// <param name="tvecs">
        /// Output vector of translation vectors estimated for each pattern view, see parameter description
        ///  of previous output parameter ( rvecs ).
        /// </param>
        /// <param name="perViewErrors">
        /// Output vector of the RMS re-projection error estimated for each pattern view.
        /// </param>
        /// <param name="flags">
        /// Different flags that may be zero or a combination of the following values:
        ///  -   @ref CALIB_FIX_INTRINSIC Fix cameraMatrix? and distCoeffs? so that only R, T, E, and F
        ///  matrices are estimated.
        ///  -   @ref CALIB_USE_INTRINSIC_GUESS Optimize some or all of the intrinsic parameters
        ///  according to the specified flags. Initial values are provided by the user.
        ///  -   @ref CALIB_USE_EXTRINSIC_GUESS R and T contain valid initial values that are optimized further.
        ///  Otherwise R and T are initialized to the median value of the pattern views (each dimension separately).
        ///  -   @ref CALIB_FIX_PRINCIPAL_POINT Fix the principal points during the optimization.
        ///  -   @ref CALIB_FIX_FOCAL_LENGTH Fix \f$f^{(j)}_x\f$ and \f$f^{(j)}_y\f$ .
        ///  -   @ref CALIB_FIX_ASPECT_RATIO Optimize \f$f^{(j)}_y\f$ . Fix the ratio \f$f^{(j)}_x/f^{(j)}_y\f$
        ///  .
        ///  -   @ref CALIB_SAME_FOCAL_LENGTH Enforce \f$f^{(0)}_x=f^{(1)}_x\f$ and \f$f^{(0)}_y=f^{(1)}_y\f$ .
        ///  -   @ref CALIB_ZERO_TANGENT_DIST Set tangential distortion coefficients for each camera to
        ///  zeros and fix there.
        ///  -   @ref CALIB_FIX_K1,..., @ref CALIB_FIX_K6 Do not change the corresponding radial
        ///  distortion coefficient during the optimization. If @ref CALIB_USE_INTRINSIC_GUESS is set,
        ///  the coefficient from the supplied distCoeffs matrix is used. Otherwise, it is set to 0.
        ///  -   @ref CALIB_RATIONAL_MODEL Enable coefficients k4, k5, and k6. To provide the backward
        ///  compatibility, this extra flag should be explicitly specified to make the calibration
        ///  function use the rational model and return 8 coefficients. If the flag is not set, the
        ///  function computes and returns only 5 distortion coefficients.
        ///  -   @ref CALIB_THIN_PRISM_MODEL Coefficients s1, s2, s3 and s4 are enabled. To provide the
        ///  backward compatibility, this extra flag should be explicitly specified to make the
        ///  calibration function use the thin prism model and return 12 coefficients. If the flag is not
        ///  set, the function computes and returns only 5 distortion coefficients.
        ///  -   @ref CALIB_FIX_S1_S2_S3_S4 The thin prism distortion coefficients are not changed during
        ///  the optimization. If @ref CALIB_USE_INTRINSIC_GUESS is set, the coefficient from the
        ///  supplied distCoeffs matrix is used. Otherwise, it is set to 0.
        ///  -   @ref CALIB_TILTED_MODEL Coefficients tauX and tauY are enabled. To provide the
        ///  backward compatibility, this extra flag should be explicitly specified to make the
        ///  calibration function use the tilted sensor model and return 14 coefficients. If the flag is not
        ///  set, the function computes and returns only 5 distortion coefficients.
        ///  -   @ref CALIB_FIX_TAUX_TAUY The coefficients of the tilted sensor model are not changed during
        ///  the optimization. If @ref CALIB_USE_INTRINSIC_GUESS is set, the coefficient from the
        ///  supplied distCoeffs matrix is used. Otherwise, it is set to 0.
        /// </param>
        /// <param name="criteria">
        /// Termination criteria for the iterative optimization algorithm.
        /// </param>
        /// <remarks>
        ///  The function estimates the transformation between two cameras making a stereo pair. If one computes
        ///  the poses of an object relative to the first camera and to the second camera,
        ///  ( \f$R_1\f$,\f$T_1\f$ ) and (\f$R_2\f$,\f$T_2\f$), respectively, for a stereo camera where the
        ///  relative position and orientation between the two cameras are fixed, then those poses definitely
        ///  relate to each other. This means, if the relative position and orientation (\f$R\f$,\f$T\f$) of the
        ///  two cameras is known, it is possible to compute (\f$R_2\f$,\f$T_2\f$) when (\f$R_1\f$,\f$T_1\f$) is
        ///  given. This is what the described function does. It computes (\f$R\f$,\f$T\f$) such that:
        ///  
        ///  \f[R_2=R R_1\f]
        ///  \f[T_2=R T_1 + T.\f]
        ///  
        ///  Therefore, one can compute the coordinate representation of a 3D point for the second camera's
        ///  coordinate system when given the point's coordinate representation in the first camera's coordinate
        ///  system:
        ///  
        ///  \f[\begin{bmatrix}
        ///  X_2 \\
        ///  Y_2 \\
        ///  Z_2 \\
        ///  1
        ///  \end{bmatrix} = \begin{bmatrix}
        ///  R & T \\
        ///  0 & 1
        ///  \end{bmatrix} \begin{bmatrix}
        ///  X_1 \\
        ///  Y_1 \\
        ///  Z_1 \\
        ///  1
        ///  \end{bmatrix}.\f]
        ///  
        ///  
        ///  Optionally, it computes the essential matrix E:
        ///  
        ///  \f[E= \vecthreethree{0}{-T_2}{T_1}{T_2}{0}{-T_0}{-T_1}{T_0}{0} R\f]
        ///  
        ///  where \f$T_i\f$ are components of the translation vector \f$T\f$ : \f$T=[T_0, T_1, T_2]^T\f$ .
        ///  And the function can also compute the fundamental matrix F:
        ///  
        ///  \f[F = cameraMatrix2^{-T}\cdot E \cdot cameraMatrix1^{-1}\f]
        ///  
        ///  Besides the stereo-related information, the function can also perform a full calibration of each of
        ///  the two cameras. However, due to the high dimensionality of the parameter space and noise in the
        ///  input data, the function can diverge from the correct solution. If the intrinsic parameters can be
        ///  estimated with high accuracy for each of the cameras individually (for example, using
        ///  #calibrateCamera ), you are recommended to do so and then pass @ref CALIB_FIX_INTRINSIC flag to the
        ///  function along with the computed intrinsic parameters. Otherwise, if all the parameters are
        ///  estimated at once, it makes sense to restrict some parameters, for example, pass
        ///   @ref CALIB_SAME_FOCAL_LENGTH and @ref CALIB_ZERO_TANGENT_DIST flags, which is usually a
        ///  reasonable assumption.
        ///  
        ///  Similarly to #calibrateCamera, the function minimizes the total re-projection error for all the
        ///  points in all the available views from both cameras. The function returns the final value of the
        ///  re-projection error.
        /// </remarks>
        public static double stereoCalibrateExtended(List<Mat> objectPoints, List<Mat> imagePoints1, List<Mat> imagePoints2, Mat cameraMatrix1, Mat distCoeffs1, Mat cameraMatrix2, Mat distCoeffs2, Size imageSize, Mat R, Mat T, Mat E, Mat F, List<Mat> rvecs, List<Mat> tvecs, Mat perViewErrors, int flags)
        {
            cameraMatrix1?.ThrowIfDisposed();
            distCoeffs1?.ThrowIfDisposed();
            cameraMatrix2?.ThrowIfDisposed();
            distCoeffs2?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            T?.ThrowIfDisposed();
            E?.ThrowIfDisposed();
            F?.ThrowIfDisposed();
            perViewErrors?.ThrowIfDisposed();
            using Mat objectPoints_mat = Converters.vector_Mat_to_Mat(objectPoints);
            using Mat imagePoints1_mat = Converters.vector_Mat_to_Mat(imagePoints1);
            using Mat imagePoints2_mat = Converters.vector_Mat_to_Mat(imagePoints2);
            using Mat rvecs_mat = new Mat();
            using Mat tvecs_mat = new Mat();
            double retVal = calib_Calib_stereoCalibrateExtended_11(objectPoints_mat._nativeObj, imagePoints1_mat._nativeObj, imagePoints2_mat._nativeObj, cameraMatrix1._nativeObj, distCoeffs1._nativeObj, cameraMatrix2._nativeObj, distCoeffs2._nativeObj, imageSize.width, imageSize.height, R._nativeObj, T._nativeObj, E._nativeObj, F._nativeObj, rvecs_mat._nativeObj, tvecs_mat._nativeObj, perViewErrors._nativeObj, flags);
            Converters.Mat_to_vector_Mat(rvecs_mat, rvecs);
            Converters.Mat_to_vector_Mat(tvecs_mat, tvecs);
            return retVal;
        }

        /// <summary>
        ///  Calibrates a stereo camera set up. This function finds the intrinsic parameters
        ///  for each of the two cameras and the extrinsic parameters between the two cameras.
        /// </summary>
        /// <param name="objectPoints">
        /// Vector of vectors of the calibration pattern points. The same structure as
        ///  in @ref calibrateCamera. For each pattern view, both cameras need to see the same object
        ///  points. Therefore, objectPoints.size(), imagePoints1.size(), and imagePoints2.size() need to be
        ///  equal as well as objectPoints[i].size(), imagePoints1[i].size(), and imagePoints2[i].size() need to
        ///  be equal for each i.
        /// </param>
        /// <param name="imagePoints1">
        /// Vector of vectors of the projections of the calibration pattern points,
        ///  observed by the first camera. The same structure as in @ref calibrateCamera.
        /// </param>
        /// <param name="imagePoints2">
        /// Vector of vectors of the projections of the calibration pattern points,
        ///  observed by the second camera. The same structure as in @ref calibrateCamera.
        /// </param>
        /// <param name="cameraMatrix1">
        /// Input/output camera intrinsic matrix for the first camera, the same as in
        ///  @ref calibrateCamera. Furthermore, for the stereo case, additional flags may be used, see below.
        /// </param>
        /// <param name="distCoeffs1">
        /// Input/output vector of distortion coefficients, the same as in
        ///  @ref calibrateCamera.
        /// </param>
        /// <param name="cameraMatrix2">
        /// Input/output second camera intrinsic matrix for the second camera. See description for
        ///  cameraMatrix1.
        /// </param>
        /// <param name="distCoeffs2">
        /// Input/output lens distortion coefficients for the second camera. See
        ///  description for distCoeffs1.
        /// </param>
        /// <param name="imageSize">
        /// Size of the image used only to initialize the camera intrinsic matrices.
        /// </param>
        /// <param name="R">
        /// Output rotation matrix. Together with the translation vector T, this matrix brings
        ///  points given in the first camera's coordinate system to points in the second camera's
        ///  coordinate system. In more technical terms, the tuple of R and T performs a change of basis
        ///  from the first camera's coordinate system to the second camera's coordinate system. Due to its
        ///  duality, this tuple is equivalent to the position of the first camera with respect to the
        ///  second camera coordinate system.
        /// </param>
        /// <param name="T">
        /// Output translation vector, see description above.
        /// </param>
        /// <param name="E">
        /// Output essential matrix.
        /// </param>
        /// <param name="F">
        /// Output fundamental matrix.
        /// </param>
        /// <param name="rvecs">
        /// Output vector of rotation vectors ( @ref Rodrigues ) estimated for each pattern view in the
        ///  coordinate system of the first camera of the stereo pair (e.g. std::vector&lt;cv::Mat&gt;). More in detail, each
        ///  i-th rotation vector together with the corresponding i-th translation vector (see the next output parameter
        ///  description) brings the calibration pattern from the object coordinate space (in which object points are
        ///  specified) to the camera coordinate space of the first camera of the stereo pair. In more technical terms,
        ///  the tuple of the i-th rotation and translation vector performs a change of basis from object coordinate space
        ///  to camera coordinate space of the first camera of the stereo pair.
        /// </param>
        /// <param name="tvecs">
        /// Output vector of translation vectors estimated for each pattern view, see parameter description
        ///  of previous output parameter ( rvecs ).
        /// </param>
        /// <param name="perViewErrors">
        /// Output vector of the RMS re-projection error estimated for each pattern view.
        /// </param>
        /// <param name="flags">
        /// Different flags that may be zero or a combination of the following values:
        ///  -   @ref CALIB_FIX_INTRINSIC Fix cameraMatrix? and distCoeffs? so that only R, T, E, and F
        ///  matrices are estimated.
        ///  -   @ref CALIB_USE_INTRINSIC_GUESS Optimize some or all of the intrinsic parameters
        ///  according to the specified flags. Initial values are provided by the user.
        ///  -   @ref CALIB_USE_EXTRINSIC_GUESS R and T contain valid initial values that are optimized further.
        ///  Otherwise R and T are initialized to the median value of the pattern views (each dimension separately).
        ///  -   @ref CALIB_FIX_PRINCIPAL_POINT Fix the principal points during the optimization.
        ///  -   @ref CALIB_FIX_FOCAL_LENGTH Fix \f$f^{(j)}_x\f$ and \f$f^{(j)}_y\f$ .
        ///  -   @ref CALIB_FIX_ASPECT_RATIO Optimize \f$f^{(j)}_y\f$ . Fix the ratio \f$f^{(j)}_x/f^{(j)}_y\f$
        ///  .
        ///  -   @ref CALIB_SAME_FOCAL_LENGTH Enforce \f$f^{(0)}_x=f^{(1)}_x\f$ and \f$f^{(0)}_y=f^{(1)}_y\f$ .
        ///  -   @ref CALIB_ZERO_TANGENT_DIST Set tangential distortion coefficients for each camera to
        ///  zeros and fix there.
        ///  -   @ref CALIB_FIX_K1,..., @ref CALIB_FIX_K6 Do not change the corresponding radial
        ///  distortion coefficient during the optimization. If @ref CALIB_USE_INTRINSIC_GUESS is set,
        ///  the coefficient from the supplied distCoeffs matrix is used. Otherwise, it is set to 0.
        ///  -   @ref CALIB_RATIONAL_MODEL Enable coefficients k4, k5, and k6. To provide the backward
        ///  compatibility, this extra flag should be explicitly specified to make the calibration
        ///  function use the rational model and return 8 coefficients. If the flag is not set, the
        ///  function computes and returns only 5 distortion coefficients.
        ///  -   @ref CALIB_THIN_PRISM_MODEL Coefficients s1, s2, s3 and s4 are enabled. To provide the
        ///  backward compatibility, this extra flag should be explicitly specified to make the
        ///  calibration function use the thin prism model and return 12 coefficients. If the flag is not
        ///  set, the function computes and returns only 5 distortion coefficients.
        ///  -   @ref CALIB_FIX_S1_S2_S3_S4 The thin prism distortion coefficients are not changed during
        ///  the optimization. If @ref CALIB_USE_INTRINSIC_GUESS is set, the coefficient from the
        ///  supplied distCoeffs matrix is used. Otherwise, it is set to 0.
        ///  -   @ref CALIB_TILTED_MODEL Coefficients tauX and tauY are enabled. To provide the
        ///  backward compatibility, this extra flag should be explicitly specified to make the
        ///  calibration function use the tilted sensor model and return 14 coefficients. If the flag is not
        ///  set, the function computes and returns only 5 distortion coefficients.
        ///  -   @ref CALIB_FIX_TAUX_TAUY The coefficients of the tilted sensor model are not changed during
        ///  the optimization. If @ref CALIB_USE_INTRINSIC_GUESS is set, the coefficient from the
        ///  supplied distCoeffs matrix is used. Otherwise, it is set to 0.
        /// </param>
        /// <param name="criteria">
        /// Termination criteria for the iterative optimization algorithm.
        /// </param>
        /// <remarks>
        ///  The function estimates the transformation between two cameras making a stereo pair. If one computes
        ///  the poses of an object relative to the first camera and to the second camera,
        ///  ( \f$R_1\f$,\f$T_1\f$ ) and (\f$R_2\f$,\f$T_2\f$), respectively, for a stereo camera where the
        ///  relative position and orientation between the two cameras are fixed, then those poses definitely
        ///  relate to each other. This means, if the relative position and orientation (\f$R\f$,\f$T\f$) of the
        ///  two cameras is known, it is possible to compute (\f$R_2\f$,\f$T_2\f$) when (\f$R_1\f$,\f$T_1\f$) is
        ///  given. This is what the described function does. It computes (\f$R\f$,\f$T\f$) such that:
        ///  
        ///  \f[R_2=R R_1\f]
        ///  \f[T_2=R T_1 + T.\f]
        ///  
        ///  Therefore, one can compute the coordinate representation of a 3D point for the second camera's
        ///  coordinate system when given the point's coordinate representation in the first camera's coordinate
        ///  system:
        ///  
        ///  \f[\begin{bmatrix}
        ///  X_2 \\
        ///  Y_2 \\
        ///  Z_2 \\
        ///  1
        ///  \end{bmatrix} = \begin{bmatrix}
        ///  R & T \\
        ///  0 & 1
        ///  \end{bmatrix} \begin{bmatrix}
        ///  X_1 \\
        ///  Y_1 \\
        ///  Z_1 \\
        ///  1
        ///  \end{bmatrix}.\f]
        ///  
        ///  
        ///  Optionally, it computes the essential matrix E:
        ///  
        ///  \f[E= \vecthreethree{0}{-T_2}{T_1}{T_2}{0}{-T_0}{-T_1}{T_0}{0} R\f]
        ///  
        ///  where \f$T_i\f$ are components of the translation vector \f$T\f$ : \f$T=[T_0, T_1, T_2]^T\f$ .
        ///  And the function can also compute the fundamental matrix F:
        ///  
        ///  \f[F = cameraMatrix2^{-T}\cdot E \cdot cameraMatrix1^{-1}\f]
        ///  
        ///  Besides the stereo-related information, the function can also perform a full calibration of each of
        ///  the two cameras. However, due to the high dimensionality of the parameter space and noise in the
        ///  input data, the function can diverge from the correct solution. If the intrinsic parameters can be
        ///  estimated with high accuracy for each of the cameras individually (for example, using
        ///  #calibrateCamera ), you are recommended to do so and then pass @ref CALIB_FIX_INTRINSIC flag to the
        ///  function along with the computed intrinsic parameters. Otherwise, if all the parameters are
        ///  estimated at once, it makes sense to restrict some parameters, for example, pass
        ///   @ref CALIB_SAME_FOCAL_LENGTH and @ref CALIB_ZERO_TANGENT_DIST flags, which is usually a
        ///  reasonable assumption.
        ///  
        ///  Similarly to #calibrateCamera, the function minimizes the total re-projection error for all the
        ///  points in all the available views from both cameras. The function returns the final value of the
        ///  re-projection error.
        /// </remarks>
        public static double stereoCalibrateExtended(List<Mat> objectPoints, List<Mat> imagePoints1, List<Mat> imagePoints2, Mat cameraMatrix1, Mat distCoeffs1, Mat cameraMatrix2, Mat distCoeffs2, Size imageSize, Mat R, Mat T, Mat E, Mat F, List<Mat> rvecs, List<Mat> tvecs, Mat perViewErrors)
        {
            cameraMatrix1?.ThrowIfDisposed();
            distCoeffs1?.ThrowIfDisposed();
            cameraMatrix2?.ThrowIfDisposed();
            distCoeffs2?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            T?.ThrowIfDisposed();
            E?.ThrowIfDisposed();
            F?.ThrowIfDisposed();
            perViewErrors?.ThrowIfDisposed();
            using Mat objectPoints_mat = Converters.vector_Mat_to_Mat(objectPoints);
            using Mat imagePoints1_mat = Converters.vector_Mat_to_Mat(imagePoints1);
            using Mat imagePoints2_mat = Converters.vector_Mat_to_Mat(imagePoints2);
            using Mat rvecs_mat = new Mat();
            using Mat tvecs_mat = new Mat();
            double retVal = calib_Calib_stereoCalibrateExtended_12(objectPoints_mat._nativeObj, imagePoints1_mat._nativeObj, imagePoints2_mat._nativeObj, cameraMatrix1._nativeObj, distCoeffs1._nativeObj, cameraMatrix2._nativeObj, distCoeffs2._nativeObj, imageSize.width, imageSize.height, R._nativeObj, T._nativeObj, E._nativeObj, F._nativeObj, rvecs_mat._nativeObj, tvecs_mat._nativeObj, perViewErrors._nativeObj);
            Converters.Mat_to_vector_Mat(rvecs_mat, rvecs);
            Converters.Mat_to_vector_Mat(tvecs_mat, tvecs);
            return retVal;
        }

        //
        // C++:  double cv::stereoCalibrate(vector_Mat objectPoints, vector_Mat imagePoints1, vector_Mat imagePoints2, Mat& cameraMatrix1, Mat& distCoeffs1, Mat& cameraMatrix2, Mat& distCoeffs2, Size imageSize, Mat& R, Mat& T, Mat& E, Mat& F, int flags = CALIB_FIX_INTRINSIC, TermCriteria criteria = TermCriteria(TermCriteria::COUNT+TermCriteria::EPS, 100, 1e-6))
        //

        public static double stereoCalibrate(List<Mat> objectPoints, List<Mat> imagePoints1, List<Mat> imagePoints2, Mat cameraMatrix1, Mat distCoeffs1, Mat cameraMatrix2, Mat distCoeffs2, Size imageSize, Mat R, Mat T, Mat E, Mat F, int flags, TermCriteria criteria)
        {
            cameraMatrix1?.ThrowIfDisposed();
            distCoeffs1?.ThrowIfDisposed();
            cameraMatrix2?.ThrowIfDisposed();
            distCoeffs2?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            T?.ThrowIfDisposed();
            E?.ThrowIfDisposed();
            F?.ThrowIfDisposed();
            using Mat objectPoints_mat = Converters.vector_Mat_to_Mat(objectPoints);
            using Mat imagePoints1_mat = Converters.vector_Mat_to_Mat(imagePoints1);
            using Mat imagePoints2_mat = Converters.vector_Mat_to_Mat(imagePoints2);
            return calib_Calib_stereoCalibrate_10(objectPoints_mat._nativeObj, imagePoints1_mat._nativeObj, imagePoints2_mat._nativeObj, cameraMatrix1._nativeObj, distCoeffs1._nativeObj, cameraMatrix2._nativeObj, distCoeffs2._nativeObj, imageSize.width, imageSize.height, R._nativeObj, T._nativeObj, E._nativeObj, F._nativeObj, flags, criteria.type, criteria.maxCount, criteria.epsilon);

        }

        public static double stereoCalibrate(List<Mat> objectPoints, List<Mat> imagePoints1, List<Mat> imagePoints2, Mat cameraMatrix1, Mat distCoeffs1, Mat cameraMatrix2, Mat distCoeffs2, Size imageSize, Mat R, Mat T, Mat E, Mat F, int flags)
        {
            cameraMatrix1?.ThrowIfDisposed();
            distCoeffs1?.ThrowIfDisposed();
            cameraMatrix2?.ThrowIfDisposed();
            distCoeffs2?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            T?.ThrowIfDisposed();
            E?.ThrowIfDisposed();
            F?.ThrowIfDisposed();
            using Mat objectPoints_mat = Converters.vector_Mat_to_Mat(objectPoints);
            using Mat imagePoints1_mat = Converters.vector_Mat_to_Mat(imagePoints1);
            using Mat imagePoints2_mat = Converters.vector_Mat_to_Mat(imagePoints2);
            return calib_Calib_stereoCalibrate_11(objectPoints_mat._nativeObj, imagePoints1_mat._nativeObj, imagePoints2_mat._nativeObj, cameraMatrix1._nativeObj, distCoeffs1._nativeObj, cameraMatrix2._nativeObj, distCoeffs2._nativeObj, imageSize.width, imageSize.height, R._nativeObj, T._nativeObj, E._nativeObj, F._nativeObj, flags);

        }

        public static double stereoCalibrate(List<Mat> objectPoints, List<Mat> imagePoints1, List<Mat> imagePoints2, Mat cameraMatrix1, Mat distCoeffs1, Mat cameraMatrix2, Mat distCoeffs2, Size imageSize, Mat R, Mat T, Mat E, Mat F)
        {
            cameraMatrix1?.ThrowIfDisposed();
            distCoeffs1?.ThrowIfDisposed();
            cameraMatrix2?.ThrowIfDisposed();
            distCoeffs2?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            T?.ThrowIfDisposed();
            E?.ThrowIfDisposed();
            F?.ThrowIfDisposed();
            using Mat objectPoints_mat = Converters.vector_Mat_to_Mat(objectPoints);
            using Mat imagePoints1_mat = Converters.vector_Mat_to_Mat(imagePoints1);
            using Mat imagePoints2_mat = Converters.vector_Mat_to_Mat(imagePoints2);
            return calib_Calib_stereoCalibrate_12(objectPoints_mat._nativeObj, imagePoints1_mat._nativeObj, imagePoints2_mat._nativeObj, cameraMatrix1._nativeObj, distCoeffs1._nativeObj, cameraMatrix2._nativeObj, distCoeffs2._nativeObj, imageSize.width, imageSize.height, R._nativeObj, T._nativeObj, E._nativeObj, F._nativeObj);

        }

        //
        // C++:  double cv::stereoCalibrate(vector_Mat objectPoints, vector_Mat imagePoints1, vector_Mat imagePoints2, Mat& cameraMatrix1, Mat& distCoeffs1, Mat& cameraMatrix2, Mat& distCoeffs2, Size imageSize, Mat& R, Mat& T, Mat& E, Mat& F, Mat& perViewErrors, int flags = CALIB_FIX_INTRINSIC, TermCriteria criteria = TermCriteria(TermCriteria::COUNT+TermCriteria::EPS, 30, 1e-6))
        //

        public static double stereoCalibrate(List<Mat> objectPoints, List<Mat> imagePoints1, List<Mat> imagePoints2, Mat cameraMatrix1, Mat distCoeffs1, Mat cameraMatrix2, Mat distCoeffs2, Size imageSize, Mat R, Mat T, Mat E, Mat F, Mat perViewErrors, int flags, TermCriteria criteria)
        {
            cameraMatrix1?.ThrowIfDisposed();
            distCoeffs1?.ThrowIfDisposed();
            cameraMatrix2?.ThrowIfDisposed();
            distCoeffs2?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            T?.ThrowIfDisposed();
            E?.ThrowIfDisposed();
            F?.ThrowIfDisposed();
            perViewErrors?.ThrowIfDisposed();
            using Mat objectPoints_mat = Converters.vector_Mat_to_Mat(objectPoints);
            using Mat imagePoints1_mat = Converters.vector_Mat_to_Mat(imagePoints1);
            using Mat imagePoints2_mat = Converters.vector_Mat_to_Mat(imagePoints2);
            return calib_Calib_stereoCalibrate_13(objectPoints_mat._nativeObj, imagePoints1_mat._nativeObj, imagePoints2_mat._nativeObj, cameraMatrix1._nativeObj, distCoeffs1._nativeObj, cameraMatrix2._nativeObj, distCoeffs2._nativeObj, imageSize.width, imageSize.height, R._nativeObj, T._nativeObj, E._nativeObj, F._nativeObj, perViewErrors._nativeObj, flags, criteria.type, criteria.maxCount, criteria.epsilon);

        }

        public static double stereoCalibrate(List<Mat> objectPoints, List<Mat> imagePoints1, List<Mat> imagePoints2, Mat cameraMatrix1, Mat distCoeffs1, Mat cameraMatrix2, Mat distCoeffs2, Size imageSize, Mat R, Mat T, Mat E, Mat F, Mat perViewErrors, int flags)
        {
            cameraMatrix1?.ThrowIfDisposed();
            distCoeffs1?.ThrowIfDisposed();
            cameraMatrix2?.ThrowIfDisposed();
            distCoeffs2?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            T?.ThrowIfDisposed();
            E?.ThrowIfDisposed();
            F?.ThrowIfDisposed();
            perViewErrors?.ThrowIfDisposed();
            using Mat objectPoints_mat = Converters.vector_Mat_to_Mat(objectPoints);
            using Mat imagePoints1_mat = Converters.vector_Mat_to_Mat(imagePoints1);
            using Mat imagePoints2_mat = Converters.vector_Mat_to_Mat(imagePoints2);
            return calib_Calib_stereoCalibrate_14(objectPoints_mat._nativeObj, imagePoints1_mat._nativeObj, imagePoints2_mat._nativeObj, cameraMatrix1._nativeObj, distCoeffs1._nativeObj, cameraMatrix2._nativeObj, distCoeffs2._nativeObj, imageSize.width, imageSize.height, R._nativeObj, T._nativeObj, E._nativeObj, F._nativeObj, perViewErrors._nativeObj, flags);

        }

        public static double stereoCalibrate(List<Mat> objectPoints, List<Mat> imagePoints1, List<Mat> imagePoints2, Mat cameraMatrix1, Mat distCoeffs1, Mat cameraMatrix2, Mat distCoeffs2, Size imageSize, Mat R, Mat T, Mat E, Mat F, Mat perViewErrors)
        {
            cameraMatrix1?.ThrowIfDisposed();
            distCoeffs1?.ThrowIfDisposed();
            cameraMatrix2?.ThrowIfDisposed();
            distCoeffs2?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            T?.ThrowIfDisposed();
            E?.ThrowIfDisposed();
            F?.ThrowIfDisposed();
            perViewErrors?.ThrowIfDisposed();
            using Mat objectPoints_mat = Converters.vector_Mat_to_Mat(objectPoints);
            using Mat imagePoints1_mat = Converters.vector_Mat_to_Mat(imagePoints1);
            using Mat imagePoints2_mat = Converters.vector_Mat_to_Mat(imagePoints2);
            return calib_Calib_stereoCalibrate_15(objectPoints_mat._nativeObj, imagePoints1_mat._nativeObj, imagePoints2_mat._nativeObj, cameraMatrix1._nativeObj, distCoeffs1._nativeObj, cameraMatrix2._nativeObj, distCoeffs2._nativeObj, imageSize.width, imageSize.height, R._nativeObj, T._nativeObj, E._nativeObj, F._nativeObj, perViewErrors._nativeObj);

        }

        //
        // C++:  double cv::registerCameras(vector_Mat objectPoints1, vector_Mat objectPoints2, vector_Mat imagePoints1, vector_Mat imagePoints2, Mat cameraMatrix1, Mat distCoeffs1, CameraModel cameraModel1, Mat cameraMatrix2, Mat distCoeffs2, CameraModel cameraModel2, Mat& R, Mat& T, Mat& E, Mat& F, vector_Mat& rvecs, vector_Mat& tvecs, Mat& perViewErrors, int flags = 0, TermCriteria criteria = TermCriteria(TermCriteria::COUNT+TermCriteria::EPS, 100, 1e-6))
        //

        /// <summary>
        ///  Calibrates a camera pair set up. This function finds the extrinsic parameters between the two cameras.
        /// </summary>
        /// <param name="objectPoints1">
        /// Vector of vectors of the calibration pattern points for camera 1.
        ///  A similar structure as objectPoints in @ref calibrateCamera and for each pattern view,
        ///  both cameras do not need to see the same object points. objectPoints1.size(), imagePoints1.size()
        ///  nees to be equal,as well as objectPoints1[i].size(), imagePoints1[i].size() need to be equal for each i.
        /// </param>
        /// <param name="objectPoints2">
        /// Vector of vectors of the calibration pattern points for camera 2.
        ///  A similar structure as objectPoints1. objectPoints2.size(), and imagePoints2.size() nees to be equal,
        ///  as well as objectPoints2[i].size(), imagePoints2[i].size() need to be equal for each i.
        ///  However, objectPoints1[i].size() and objectPoints2[i].size() are not required to be equal.
        /// </param>
        /// <param name="imagePoints1">
        /// Vector of vectors of the projections of the calibration pattern points,
        ///  observed by the first camera. The same structure as in @ref calibrateCamera.
        /// </param>
        /// <param name="imagePoints2">
        /// Vector of vectors of the projections of the calibration pattern points,
        ///  observed by the second camera. The same structure as in @ref calibrateCamera.
        /// </param>
        /// <param name="cameraMatrix1">
        /// Input/output camera intrinsic matrix for the first camera, the same as in
        ///  @ref calibrateCamera. Furthermore, for the stereo case, additional flags may be used, see below.
        /// </param>
        /// <param name="distCoeffs1">
        /// Input/output vector of distortion coefficients, the same as in
        ///  @ref calibrateCamera.
        /// </param>
        /// <param name="cameraModel1">
        /// Flag reflecting the type of model for camera 1 (pinhole / fisheye):
        ///  - @ref CALIB_MODEL_PINHOLE pinhole camera model
        ///  - @ref CALIB_MODEL_FISHEYE fisheye camera model
        /// </param>
        /// <param name="cameraMatrix2">
        /// Input/output second camera intrinsic matrix for the second camera.
        ///  See description for cameraMatrix1.
        /// </param>
        /// <param name="distCoeffs2">
        /// Input/output lens distortion coefficients for the second camera. See
        ///  description for distCoeffs1.
        /// </param>
        /// <param name="cameraModel2">
        /// Flag reflecting the type of model for camera 2 (pinhole / fisheye).
        ///  See description for cameraModel1.
        /// </param>
        /// <param name="R">
        /// Output rotation matrix. Together with the translation vector T, this matrix brings
        ///  points given in the first camera's coordinate system to points in the second camera's
        ///  coordinate system. In more technical terms, the tuple of R and T performs a change of basis
        ///  from the first camera's coordinate system to the second camera's coordinate system. Due to its
        ///  duality, this tuple is equivalent to the position of the first camera with respect to the
        ///  second camera coordinate system.
        /// </param>
        /// <param name="T">
        /// Output translation vector, see description above.
        /// </param>
        /// <param name="E">
        /// Output essential matrix.
        /// </param>
        /// <param name="F">
        /// Output fundamental matrix.
        /// </param>
        /// <param name="rvecs">
        /// Output vector of rotation vectors ( @ref Rodrigues ) estimated for each pattern view in the
        ///  coordinate system of the first camera of the stereo pair (e.g. std::vector&lt;cv::Mat&gt;). More in detail, each
        ///  i-th rotation vector together with the corresponding i-th translation vector (see the next output parameter
        ///  description) brings the calibration pattern from the object coordinate space (in which object points are
        ///  specified) to the camera coordinate space of the first camera of the stereo pair. In more technical terms,
        ///  the tuple of the i-th rotation and translation vector performs a change of basis from object coordinate space
        ///  to the camera coordinate space of the first camera of the stereo pair.
        /// </param>
        /// <param name="tvecs">
        /// Output vector of translation vectors estimated for each pattern view, see parameter description
        ///  of previous output parameter ( rvecs ).
        /// </param>
        /// <param name="perViewErrors">
        /// Output vector of the RMS re-projection error estimated for each pattern view.
        /// </param>
        /// <param name="flags">
        /// Different flags that may be zero or a combination of the following values:
        ///  -   @ref CALIB_USE_EXTRINSIC_GUESS R and T contain valid initial values that are optimized further.
        /// </param>
        /// <param name="criteria">
        /// Termination criteria for the iterative optimization algorithm.
        /// </param>
        /// <remarks>
        ///  The function estimates the transformation between two cameras similar to stereo pair calibration.
        ///  The principle follows closely to @ref stereoCalibrate. To understand the problem of estimating the
        ///  relative pose between a camera pair, please refer to the description there. The difference for
        ///  this function is that, camera intrinsics are not optimized and two cameras are not required
        ///  to have overlapping fields of view as long as they are observing the same calibration target
        ///  and the absolute positions of each object point are known.
        ///  ![](pics/register_pair.png)
        ///  The above illustration shows an example where such a case may become relevant.
        ///  Additionally, it supports a camera pair with the mixed model (pinhole / fisheye).
        ///  Similarly to #calibrateCamera, the function minimizes the total re-projection error for all the
        ///  points in all the available views from both cameras.
        /// </remarks>
        /// <returns>
        ///  the final value of the re-projection error.
        /// </returns>
        /// <remarks>
        ///  @sa calibrateCamera, stereoCalibrate
        /// </remarks>
        public static double registerCamerasExtended(List<Mat> objectPoints1, List<Mat> objectPoints2, List<Mat> imagePoints1, List<Mat> imagePoints2, Mat cameraMatrix1, Mat distCoeffs1, int cameraModel1, Mat cameraMatrix2, Mat distCoeffs2, int cameraModel2, Mat R, Mat T, Mat E, Mat F, List<Mat> rvecs, List<Mat> tvecs, Mat perViewErrors, int flags, TermCriteria criteria)
        {
            cameraMatrix1?.ThrowIfDisposed();
            distCoeffs1?.ThrowIfDisposed();
            cameraMatrix2?.ThrowIfDisposed();
            distCoeffs2?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            T?.ThrowIfDisposed();
            E?.ThrowIfDisposed();
            F?.ThrowIfDisposed();
            perViewErrors?.ThrowIfDisposed();
            using Mat objectPoints1_mat = Converters.vector_Mat_to_Mat(objectPoints1);
            using Mat objectPoints2_mat = Converters.vector_Mat_to_Mat(objectPoints2);
            using Mat imagePoints1_mat = Converters.vector_Mat_to_Mat(imagePoints1);
            using Mat imagePoints2_mat = Converters.vector_Mat_to_Mat(imagePoints2);
            using Mat rvecs_mat = new Mat();
            using Mat tvecs_mat = new Mat();
            double retVal = calib_Calib_registerCamerasExtended_10(objectPoints1_mat._nativeObj, objectPoints2_mat._nativeObj, imagePoints1_mat._nativeObj, imagePoints2_mat._nativeObj, cameraMatrix1._nativeObj, distCoeffs1._nativeObj, cameraModel1, cameraMatrix2._nativeObj, distCoeffs2._nativeObj, cameraModel2, R._nativeObj, T._nativeObj, E._nativeObj, F._nativeObj, rvecs_mat._nativeObj, tvecs_mat._nativeObj, perViewErrors._nativeObj, flags, criteria.type, criteria.maxCount, criteria.epsilon);
            Converters.Mat_to_vector_Mat(rvecs_mat, rvecs);
            Converters.Mat_to_vector_Mat(tvecs_mat, tvecs);
            return retVal;
        }

        /// <summary>
        ///  Calibrates a camera pair set up. This function finds the extrinsic parameters between the two cameras.
        /// </summary>
        /// <param name="objectPoints1">
        /// Vector of vectors of the calibration pattern points for camera 1.
        ///  A similar structure as objectPoints in @ref calibrateCamera and for each pattern view,
        ///  both cameras do not need to see the same object points. objectPoints1.size(), imagePoints1.size()
        ///  nees to be equal,as well as objectPoints1[i].size(), imagePoints1[i].size() need to be equal for each i.
        /// </param>
        /// <param name="objectPoints2">
        /// Vector of vectors of the calibration pattern points for camera 2.
        ///  A similar structure as objectPoints1. objectPoints2.size(), and imagePoints2.size() nees to be equal,
        ///  as well as objectPoints2[i].size(), imagePoints2[i].size() need to be equal for each i.
        ///  However, objectPoints1[i].size() and objectPoints2[i].size() are not required to be equal.
        /// </param>
        /// <param name="imagePoints1">
        /// Vector of vectors of the projections of the calibration pattern points,
        ///  observed by the first camera. The same structure as in @ref calibrateCamera.
        /// </param>
        /// <param name="imagePoints2">
        /// Vector of vectors of the projections of the calibration pattern points,
        ///  observed by the second camera. The same structure as in @ref calibrateCamera.
        /// </param>
        /// <param name="cameraMatrix1">
        /// Input/output camera intrinsic matrix for the first camera, the same as in
        ///  @ref calibrateCamera. Furthermore, for the stereo case, additional flags may be used, see below.
        /// </param>
        /// <param name="distCoeffs1">
        /// Input/output vector of distortion coefficients, the same as in
        ///  @ref calibrateCamera.
        /// </param>
        /// <param name="cameraModel1">
        /// Flag reflecting the type of model for camera 1 (pinhole / fisheye):
        ///  - @ref CALIB_MODEL_PINHOLE pinhole camera model
        ///  - @ref CALIB_MODEL_FISHEYE fisheye camera model
        /// </param>
        /// <param name="cameraMatrix2">
        /// Input/output second camera intrinsic matrix for the second camera.
        ///  See description for cameraMatrix1.
        /// </param>
        /// <param name="distCoeffs2">
        /// Input/output lens distortion coefficients for the second camera. See
        ///  description for distCoeffs1.
        /// </param>
        /// <param name="cameraModel2">
        /// Flag reflecting the type of model for camera 2 (pinhole / fisheye).
        ///  See description for cameraModel1.
        /// </param>
        /// <param name="R">
        /// Output rotation matrix. Together with the translation vector T, this matrix brings
        ///  points given in the first camera's coordinate system to points in the second camera's
        ///  coordinate system. In more technical terms, the tuple of R and T performs a change of basis
        ///  from the first camera's coordinate system to the second camera's coordinate system. Due to its
        ///  duality, this tuple is equivalent to the position of the first camera with respect to the
        ///  second camera coordinate system.
        /// </param>
        /// <param name="T">
        /// Output translation vector, see description above.
        /// </param>
        /// <param name="E">
        /// Output essential matrix.
        /// </param>
        /// <param name="F">
        /// Output fundamental matrix.
        /// </param>
        /// <param name="rvecs">
        /// Output vector of rotation vectors ( @ref Rodrigues ) estimated for each pattern view in the
        ///  coordinate system of the first camera of the stereo pair (e.g. std::vector&lt;cv::Mat&gt;). More in detail, each
        ///  i-th rotation vector together with the corresponding i-th translation vector (see the next output parameter
        ///  description) brings the calibration pattern from the object coordinate space (in which object points are
        ///  specified) to the camera coordinate space of the first camera of the stereo pair. In more technical terms,
        ///  the tuple of the i-th rotation and translation vector performs a change of basis from object coordinate space
        ///  to the camera coordinate space of the first camera of the stereo pair.
        /// </param>
        /// <param name="tvecs">
        /// Output vector of translation vectors estimated for each pattern view, see parameter description
        ///  of previous output parameter ( rvecs ).
        /// </param>
        /// <param name="perViewErrors">
        /// Output vector of the RMS re-projection error estimated for each pattern view.
        /// </param>
        /// <param name="flags">
        /// Different flags that may be zero or a combination of the following values:
        ///  -   @ref CALIB_USE_EXTRINSIC_GUESS R and T contain valid initial values that are optimized further.
        /// </param>
        /// <param name="criteria">
        /// Termination criteria for the iterative optimization algorithm.
        /// </param>
        /// <remarks>
        ///  The function estimates the transformation between two cameras similar to stereo pair calibration.
        ///  The principle follows closely to @ref stereoCalibrate. To understand the problem of estimating the
        ///  relative pose between a camera pair, please refer to the description there. The difference for
        ///  this function is that, camera intrinsics are not optimized and two cameras are not required
        ///  to have overlapping fields of view as long as they are observing the same calibration target
        ///  and the absolute positions of each object point are known.
        ///  ![](pics/register_pair.png)
        ///  The above illustration shows an example where such a case may become relevant.
        ///  Additionally, it supports a camera pair with the mixed model (pinhole / fisheye).
        ///  Similarly to #calibrateCamera, the function minimizes the total re-projection error for all the
        ///  points in all the available views from both cameras.
        /// </remarks>
        /// <returns>
        ///  the final value of the re-projection error.
        /// </returns>
        /// <remarks>
        ///  @sa calibrateCamera, stereoCalibrate
        /// </remarks>
        public static double registerCamerasExtended(List<Mat> objectPoints1, List<Mat> objectPoints2, List<Mat> imagePoints1, List<Mat> imagePoints2, Mat cameraMatrix1, Mat distCoeffs1, int cameraModel1, Mat cameraMatrix2, Mat distCoeffs2, int cameraModel2, Mat R, Mat T, Mat E, Mat F, List<Mat> rvecs, List<Mat> tvecs, Mat perViewErrors, int flags)
        {
            cameraMatrix1?.ThrowIfDisposed();
            distCoeffs1?.ThrowIfDisposed();
            cameraMatrix2?.ThrowIfDisposed();
            distCoeffs2?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            T?.ThrowIfDisposed();
            E?.ThrowIfDisposed();
            F?.ThrowIfDisposed();
            perViewErrors?.ThrowIfDisposed();
            using Mat objectPoints1_mat = Converters.vector_Mat_to_Mat(objectPoints1);
            using Mat objectPoints2_mat = Converters.vector_Mat_to_Mat(objectPoints2);
            using Mat imagePoints1_mat = Converters.vector_Mat_to_Mat(imagePoints1);
            using Mat imagePoints2_mat = Converters.vector_Mat_to_Mat(imagePoints2);
            using Mat rvecs_mat = new Mat();
            using Mat tvecs_mat = new Mat();
            double retVal = calib_Calib_registerCamerasExtended_11(objectPoints1_mat._nativeObj, objectPoints2_mat._nativeObj, imagePoints1_mat._nativeObj, imagePoints2_mat._nativeObj, cameraMatrix1._nativeObj, distCoeffs1._nativeObj, cameraModel1, cameraMatrix2._nativeObj, distCoeffs2._nativeObj, cameraModel2, R._nativeObj, T._nativeObj, E._nativeObj, F._nativeObj, rvecs_mat._nativeObj, tvecs_mat._nativeObj, perViewErrors._nativeObj, flags);
            Converters.Mat_to_vector_Mat(rvecs_mat, rvecs);
            Converters.Mat_to_vector_Mat(tvecs_mat, tvecs);
            return retVal;
        }

        /// <summary>
        ///  Calibrates a camera pair set up. This function finds the extrinsic parameters between the two cameras.
        /// </summary>
        /// <param name="objectPoints1">
        /// Vector of vectors of the calibration pattern points for camera 1.
        ///  A similar structure as objectPoints in @ref calibrateCamera and for each pattern view,
        ///  both cameras do not need to see the same object points. objectPoints1.size(), imagePoints1.size()
        ///  nees to be equal,as well as objectPoints1[i].size(), imagePoints1[i].size() need to be equal for each i.
        /// </param>
        /// <param name="objectPoints2">
        /// Vector of vectors of the calibration pattern points for camera 2.
        ///  A similar structure as objectPoints1. objectPoints2.size(), and imagePoints2.size() nees to be equal,
        ///  as well as objectPoints2[i].size(), imagePoints2[i].size() need to be equal for each i.
        ///  However, objectPoints1[i].size() and objectPoints2[i].size() are not required to be equal.
        /// </param>
        /// <param name="imagePoints1">
        /// Vector of vectors of the projections of the calibration pattern points,
        ///  observed by the first camera. The same structure as in @ref calibrateCamera.
        /// </param>
        /// <param name="imagePoints2">
        /// Vector of vectors of the projections of the calibration pattern points,
        ///  observed by the second camera. The same structure as in @ref calibrateCamera.
        /// </param>
        /// <param name="cameraMatrix1">
        /// Input/output camera intrinsic matrix for the first camera, the same as in
        ///  @ref calibrateCamera. Furthermore, for the stereo case, additional flags may be used, see below.
        /// </param>
        /// <param name="distCoeffs1">
        /// Input/output vector of distortion coefficients, the same as in
        ///  @ref calibrateCamera.
        /// </param>
        /// <param name="cameraModel1">
        /// Flag reflecting the type of model for camera 1 (pinhole / fisheye):
        ///  - @ref CALIB_MODEL_PINHOLE pinhole camera model
        ///  - @ref CALIB_MODEL_FISHEYE fisheye camera model
        /// </param>
        /// <param name="cameraMatrix2">
        /// Input/output second camera intrinsic matrix for the second camera.
        ///  See description for cameraMatrix1.
        /// </param>
        /// <param name="distCoeffs2">
        /// Input/output lens distortion coefficients for the second camera. See
        ///  description for distCoeffs1.
        /// </param>
        /// <param name="cameraModel2">
        /// Flag reflecting the type of model for camera 2 (pinhole / fisheye).
        ///  See description for cameraModel1.
        /// </param>
        /// <param name="R">
        /// Output rotation matrix. Together with the translation vector T, this matrix brings
        ///  points given in the first camera's coordinate system to points in the second camera's
        ///  coordinate system. In more technical terms, the tuple of R and T performs a change of basis
        ///  from the first camera's coordinate system to the second camera's coordinate system. Due to its
        ///  duality, this tuple is equivalent to the position of the first camera with respect to the
        ///  second camera coordinate system.
        /// </param>
        /// <param name="T">
        /// Output translation vector, see description above.
        /// </param>
        /// <param name="E">
        /// Output essential matrix.
        /// </param>
        /// <param name="F">
        /// Output fundamental matrix.
        /// </param>
        /// <param name="rvecs">
        /// Output vector of rotation vectors ( @ref Rodrigues ) estimated for each pattern view in the
        ///  coordinate system of the first camera of the stereo pair (e.g. std::vector&lt;cv::Mat&gt;). More in detail, each
        ///  i-th rotation vector together with the corresponding i-th translation vector (see the next output parameter
        ///  description) brings the calibration pattern from the object coordinate space (in which object points are
        ///  specified) to the camera coordinate space of the first camera of the stereo pair. In more technical terms,
        ///  the tuple of the i-th rotation and translation vector performs a change of basis from object coordinate space
        ///  to the camera coordinate space of the first camera of the stereo pair.
        /// </param>
        /// <param name="tvecs">
        /// Output vector of translation vectors estimated for each pattern view, see parameter description
        ///  of previous output parameter ( rvecs ).
        /// </param>
        /// <param name="perViewErrors">
        /// Output vector of the RMS re-projection error estimated for each pattern view.
        /// </param>
        /// <param name="flags">
        /// Different flags that may be zero or a combination of the following values:
        ///  -   @ref CALIB_USE_EXTRINSIC_GUESS R and T contain valid initial values that are optimized further.
        /// </param>
        /// <param name="criteria">
        /// Termination criteria for the iterative optimization algorithm.
        /// </param>
        /// <remarks>
        ///  The function estimates the transformation between two cameras similar to stereo pair calibration.
        ///  The principle follows closely to @ref stereoCalibrate. To understand the problem of estimating the
        ///  relative pose between a camera pair, please refer to the description there. The difference for
        ///  this function is that, camera intrinsics are not optimized and two cameras are not required
        ///  to have overlapping fields of view as long as they are observing the same calibration target
        ///  and the absolute positions of each object point are known.
        ///  ![](pics/register_pair.png)
        ///  The above illustration shows an example where such a case may become relevant.
        ///  Additionally, it supports a camera pair with the mixed model (pinhole / fisheye).
        ///  Similarly to #calibrateCamera, the function minimizes the total re-projection error for all the
        ///  points in all the available views from both cameras.
        /// </remarks>
        /// <returns>
        ///  the final value of the re-projection error.
        /// </returns>
        /// <remarks>
        ///  @sa calibrateCamera, stereoCalibrate
        /// </remarks>
        public static double registerCamerasExtended(List<Mat> objectPoints1, List<Mat> objectPoints2, List<Mat> imagePoints1, List<Mat> imagePoints2, Mat cameraMatrix1, Mat distCoeffs1, int cameraModel1, Mat cameraMatrix2, Mat distCoeffs2, int cameraModel2, Mat R, Mat T, Mat E, Mat F, List<Mat> rvecs, List<Mat> tvecs, Mat perViewErrors)
        {
            cameraMatrix1?.ThrowIfDisposed();
            distCoeffs1?.ThrowIfDisposed();
            cameraMatrix2?.ThrowIfDisposed();
            distCoeffs2?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            T?.ThrowIfDisposed();
            E?.ThrowIfDisposed();
            F?.ThrowIfDisposed();
            perViewErrors?.ThrowIfDisposed();
            using Mat objectPoints1_mat = Converters.vector_Mat_to_Mat(objectPoints1);
            using Mat objectPoints2_mat = Converters.vector_Mat_to_Mat(objectPoints2);
            using Mat imagePoints1_mat = Converters.vector_Mat_to_Mat(imagePoints1);
            using Mat imagePoints2_mat = Converters.vector_Mat_to_Mat(imagePoints2);
            using Mat rvecs_mat = new Mat();
            using Mat tvecs_mat = new Mat();
            double retVal = calib_Calib_registerCamerasExtended_12(objectPoints1_mat._nativeObj, objectPoints2_mat._nativeObj, imagePoints1_mat._nativeObj, imagePoints2_mat._nativeObj, cameraMatrix1._nativeObj, distCoeffs1._nativeObj, cameraModel1, cameraMatrix2._nativeObj, distCoeffs2._nativeObj, cameraModel2, R._nativeObj, T._nativeObj, E._nativeObj, F._nativeObj, rvecs_mat._nativeObj, tvecs_mat._nativeObj, perViewErrors._nativeObj);
            Converters.Mat_to_vector_Mat(rvecs_mat, rvecs);
            Converters.Mat_to_vector_Mat(tvecs_mat, tvecs);
            return retVal;
        }

        //
        // C++:  double cv::registerCameras(vector_Mat objectPoints1, vector_Mat objectPoints2, vector_Mat imagePoints1, vector_Mat imagePoints2, Mat cameraMatrix1, Mat distCoeffs1, CameraModel cameraModel1, Mat cameraMatrix2, Mat distCoeffs2, CameraModel cameraModel2, Mat& R, Mat& T, Mat& E, Mat& F, Mat& perViewErrors, int flags = 0, TermCriteria criteria = TermCriteria(TermCriteria::COUNT+TermCriteria::EPS, 100, 1e-6))
        //

        public static double registerCameras(List<Mat> objectPoints1, List<Mat> objectPoints2, List<Mat> imagePoints1, List<Mat> imagePoints2, Mat cameraMatrix1, Mat distCoeffs1, int cameraModel1, Mat cameraMatrix2, Mat distCoeffs2, int cameraModel2, Mat R, Mat T, Mat E, Mat F, Mat perViewErrors, int flags, TermCriteria criteria)
        {
            cameraMatrix1?.ThrowIfDisposed();
            distCoeffs1?.ThrowIfDisposed();
            cameraMatrix2?.ThrowIfDisposed();
            distCoeffs2?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            T?.ThrowIfDisposed();
            E?.ThrowIfDisposed();
            F?.ThrowIfDisposed();
            perViewErrors?.ThrowIfDisposed();
            using Mat objectPoints1_mat = Converters.vector_Mat_to_Mat(objectPoints1);
            using Mat objectPoints2_mat = Converters.vector_Mat_to_Mat(objectPoints2);
            using Mat imagePoints1_mat = Converters.vector_Mat_to_Mat(imagePoints1);
            using Mat imagePoints2_mat = Converters.vector_Mat_to_Mat(imagePoints2);
            return calib_Calib_registerCameras_10(objectPoints1_mat._nativeObj, objectPoints2_mat._nativeObj, imagePoints1_mat._nativeObj, imagePoints2_mat._nativeObj, cameraMatrix1._nativeObj, distCoeffs1._nativeObj, cameraModel1, cameraMatrix2._nativeObj, distCoeffs2._nativeObj, cameraModel2, R._nativeObj, T._nativeObj, E._nativeObj, F._nativeObj, perViewErrors._nativeObj, flags, criteria.type, criteria.maxCount, criteria.epsilon);

        }

        public static double registerCameras(List<Mat> objectPoints1, List<Mat> objectPoints2, List<Mat> imagePoints1, List<Mat> imagePoints2, Mat cameraMatrix1, Mat distCoeffs1, int cameraModel1, Mat cameraMatrix2, Mat distCoeffs2, int cameraModel2, Mat R, Mat T, Mat E, Mat F, Mat perViewErrors, int flags)
        {
            cameraMatrix1?.ThrowIfDisposed();
            distCoeffs1?.ThrowIfDisposed();
            cameraMatrix2?.ThrowIfDisposed();
            distCoeffs2?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            T?.ThrowIfDisposed();
            E?.ThrowIfDisposed();
            F?.ThrowIfDisposed();
            perViewErrors?.ThrowIfDisposed();
            using Mat objectPoints1_mat = Converters.vector_Mat_to_Mat(objectPoints1);
            using Mat objectPoints2_mat = Converters.vector_Mat_to_Mat(objectPoints2);
            using Mat imagePoints1_mat = Converters.vector_Mat_to_Mat(imagePoints1);
            using Mat imagePoints2_mat = Converters.vector_Mat_to_Mat(imagePoints2);
            return calib_Calib_registerCameras_11(objectPoints1_mat._nativeObj, objectPoints2_mat._nativeObj, imagePoints1_mat._nativeObj, imagePoints2_mat._nativeObj, cameraMatrix1._nativeObj, distCoeffs1._nativeObj, cameraModel1, cameraMatrix2._nativeObj, distCoeffs2._nativeObj, cameraModel2, R._nativeObj, T._nativeObj, E._nativeObj, F._nativeObj, perViewErrors._nativeObj, flags);

        }

        public static double registerCameras(List<Mat> objectPoints1, List<Mat> objectPoints2, List<Mat> imagePoints1, List<Mat> imagePoints2, Mat cameraMatrix1, Mat distCoeffs1, int cameraModel1, Mat cameraMatrix2, Mat distCoeffs2, int cameraModel2, Mat R, Mat T, Mat E, Mat F, Mat perViewErrors)
        {
            cameraMatrix1?.ThrowIfDisposed();
            distCoeffs1?.ThrowIfDisposed();
            cameraMatrix2?.ThrowIfDisposed();
            distCoeffs2?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            T?.ThrowIfDisposed();
            E?.ThrowIfDisposed();
            F?.ThrowIfDisposed();
            perViewErrors?.ThrowIfDisposed();
            using Mat objectPoints1_mat = Converters.vector_Mat_to_Mat(objectPoints1);
            using Mat objectPoints2_mat = Converters.vector_Mat_to_Mat(objectPoints2);
            using Mat imagePoints1_mat = Converters.vector_Mat_to_Mat(imagePoints1);
            using Mat imagePoints2_mat = Converters.vector_Mat_to_Mat(imagePoints2);
            return calib_Calib_registerCameras_12(objectPoints1_mat._nativeObj, objectPoints2_mat._nativeObj, imagePoints1_mat._nativeObj, imagePoints2_mat._nativeObj, cameraMatrix1._nativeObj, distCoeffs1._nativeObj, cameraModel1, cameraMatrix2._nativeObj, distCoeffs2._nativeObj, cameraModel2, R._nativeObj, T._nativeObj, E._nativeObj, F._nativeObj, perViewErrors._nativeObj);

        }

        //
        // C++:  double cv::calibrateMultiview(vector_Mat objPoints, vector_vector_Mat imagePoints, vector_Size imageSize, Mat detectionMask, Mat models, vector_Mat& Ks, vector_Mat& distortions, vector_Mat& Rs, vector_Mat& Ts, Mat& initializationPairs, vector_Mat& rvecs0, vector_Mat& tvecs0, Mat& perFrameErrors, Mat flagsForIntrinsics = Mat(), int flags = 0, TermCriteria criteria = TermCriteria(TermCriteria::COUNT + TermCriteria::EPS, 100, DBL_EPSILON))
        //

        // Unknown type 'vector_Size' (I), skipping the function

        //
        // C++:  double cv::calibrateMultiview(vector_Mat objPoints, vector_vector_Mat imagePoints, vector_Size imageSize, Mat detectionMask, Mat models, vector_Mat& Ks, vector_Mat& distortions, vector_Mat& Rs, vector_Mat& Ts, Mat flagsForIntrinsics = Mat(), int flags = 0, TermCriteria criteria = TermCriteria(TermCriteria::COUNT + TermCriteria::EPS, 100, DBL_EPSILON))
        //

        // Unknown type 'vector_Size' (I), skipping the function

        //
        // C++:  void cv::calibrateHandEye(vector_Mat R_gripper2base, vector_Mat t_gripper2base, vector_Mat R_target2cam, vector_Mat t_target2cam, Mat& R_cam2gripper, Mat& t_cam2gripper, HandEyeCalibrationMethod method = CALIB_HAND_EYE_TSAI)
        //

        /// <summary>
        ///  Computes Hand-Eye calibration: \f$_{}^{g}\textrm{T}_c\f$
        /// </summary>
        /// <param name="R_gripper2base">
        /// Rotation part extracted from the homogeneous matrix that transforms a point
        ///  expressed in the gripper frame to the robot base frame (\f$_{}^{b}\textrm{T}_g\f$).
        ///  This is a vector (`vector<Mat>`) that contains the rotation, `(3x3)` rotation matrices or `(3x1)` rotation vectors,
        ///  for all the transformations from gripper frame to robot base frame.
        /// </param>
        /// <param name="t_gripper2base">
        /// Translation part extracted from the homogeneous matrix that transforms a point
        ///  expressed in the gripper frame to the robot base frame (\f$_{}^{b}\textrm{T}_g\f$).
        ///  This is a vector (`vector<Mat>`) that contains the `(3x1)` translation vectors for all the transformations
        ///  from gripper frame to robot base frame.
        /// </param>
        /// <param name="R_target2cam">
        /// Rotation part extracted from the homogeneous matrix that transforms a point
        ///  expressed in the target frame to the camera frame (\f$_{}^{c}\textrm{T}_t\f$).
        ///  This is a vector (`vector<Mat>`) that contains the rotation, `(3x3)` rotation matrices or `(3x1)` rotation vectors,
        ///  for all the transformations from calibration target frame to camera frame.
        /// </param>
        /// <param name="t_target2cam">
        /// Rotation part extracted from the homogeneous matrix that transforms a point
        ///  expressed in the target frame to the camera frame (\f$_{}^{c}\textrm{T}_t\f$).
        ///  This is a vector (`vector<Mat>`) that contains the `(3x1)` translation vectors for all the transformations
        ///  from calibration target frame to camera frame.
        /// </param>
        /// <param name="R_cam2gripper">
        /// Estimated `(3x3)` rotation part extracted from the homogeneous matrix that transforms a point
        ///  expressed in the camera frame to the gripper frame (\f$_{}^{g}\textrm{T}_c\f$).
        /// </param>
        /// <param name="t_cam2gripper">
        /// Estimated `(3x1)` translation part extracted from the homogeneous matrix that transforms a point
        ///  expressed in the camera frame to the gripper frame (\f$_{}^{g}\textrm{T}_c\f$).
        /// </param>
        /// <param name="method">
        /// One of the implemented Hand-Eye calibration method, see cv::HandEyeCalibrationMethod
        /// </param>
        /// <remarks>
        ///  The function performs the Hand-Eye calibration using various methods. One approach consists in estimating the
        ///  rotation then the translation (separable solutions) and the following methods are implemented:
        ///    - R. Tsai, R. Lenz A New Technique for Fully Autonomous and Efficient 3D Robotics Hand/EyeCalibration \cite Tsai89
        ///    - F. Park, B. Martin Robot Sensor Calibration: Solving AX = XB on the Euclidean Group \cite Park94
        ///    - R. Horaud, F. Dornaika Hand-Eye Calibration \cite Horaud95
        ///  
        ///  Another approach consists in estimating simultaneously the rotation and the translation (simultaneous solutions),
        ///  with the following implemented methods:
        ///    - N. Andreff, R. Horaud, B. Espiau On-line Hand-Eye Calibration \cite Andreff99
        ///    - K. Daniilidis Hand-Eye Calibration Using Dual Quaternions \cite Daniilidis98
        ///  
        ///  The following picture describes the Hand-Eye calibration problem where the transformation between a camera ("eye")
        ///  mounted on a robot gripper ("hand") has to be estimated. This configuration is called eye-in-hand.
        ///  
        ///  The eye-to-hand configuration consists in a static camera observing a calibration pattern mounted on the robot
        ///  end-effector. The transformation from the camera to the robot base frame can then be estimated by inputting
        ///  the suitable transformations to the function, see below.
        ///  
        ///  ![](pics/hand-eye_figure.png)
        ///  
        ///  The calibration procedure is the following:
        ///    - a static calibration pattern is used to estimate the transformation between the target frame
        ///    and the camera frame
        ///    - the robot gripper is moved in order to acquire several poses
        ///    - for each pose, the homogeneous transformation between the gripper frame and the robot base frame is recorded using for
        ///    instance the robot kinematics
        ///  \f[
        ///      \begin{bmatrix}
        ///      X_b\\
        ///      Y_b\\
        ///      Z_b\\
        ///      1
        ///      \end{bmatrix}
        ///      =
        ///      \begin{bmatrix}
        ///      _{}^{b}\textrm{R}_g & _{}^{b}\textrm{t}_g \\
        ///      0_{1 \times 3} & 1
        ///      \end{bmatrix}
        ///      \begin{bmatrix}
        ///      X_g\\
        ///      Y_g\\
        ///      Z_g\\
        ///      1
        ///      \end{bmatrix}
        ///  \f]
        ///    - for each pose, the homogeneous transformation between the calibration target frame and the camera frame is recorded using
        ///    for instance a pose estimation method (PnP) from 2D-3D point correspondences
        ///  \f[
        ///      \begin{bmatrix}
        ///      X_c\\
        ///      Y_c\\
        ///      Z_c\\
        ///      1
        ///      \end{bmatrix}
        ///      =
        ///      \begin{bmatrix}
        ///      _{}^{c}\textrm{R}_t & _{}^{c}\textrm{t}_t \\
        ///      0_{1 \times 3} & 1
        ///      \end{bmatrix}
        ///      \begin{bmatrix}
        ///      X_t\\
        ///      Y_t\\
        ///      Z_t\\
        ///      1
        ///      \end{bmatrix}
        ///  \f]
        ///  
        ///  The Hand-Eye calibration procedure returns the following homogeneous transformation
        ///  \f[
        ///      \begin{bmatrix}
        ///      X_g\\
        ///      Y_g\\
        ///      Z_g\\
        ///      1
        ///      \end{bmatrix}
        ///      =
        ///      \begin{bmatrix}
        ///      _{}^{g}\textrm{R}_c & _{}^{g}\textrm{t}_c \\
        ///      0_{1 \times 3} & 1
        ///      \end{bmatrix}
        ///      \begin{bmatrix}
        ///      X_c\\
        ///      Y_c\\
        ///      Z_c\\
        ///      1
        ///      \end{bmatrix}
        ///  \f]
        ///  
        ///  This problem is also known as solving the \f$\mathbf{A}\mathbf{X}=\mathbf{X}\mathbf{B}\f$ equation:
        ///    - for an eye-in-hand configuration
        ///  \f[
        ///      \begin{align*}
        ///      ^{b}{\textrm{T}_g}^{(1)} \hspace{0.2em} ^{g}\textrm{T}_c \hspace{0.2em} ^{c}{\textrm{T}_t}^{(1)} &=
        ///      \hspace{0.1em} ^{b}{\textrm{T}_g}^{(2)} \hspace{0.2em} ^{g}\textrm{T}_c \hspace{0.2em} ^{c}{\textrm{T}_t}^{(2)} \\
        ///  
        ///      (^{b}{\textrm{T}_g}^{(2)})^{-1} \hspace{0.2em} ^{b}{\textrm{T}_g}^{(1)} \hspace{0.2em} ^{g}\textrm{T}_c &=
        ///      \hspace{0.1em} ^{g}\textrm{T}_c \hspace{0.2em} ^{c}{\textrm{T}_t}^{(2)} (^{c}{\textrm{T}_t}^{(1)})^{-1} \\
        ///  
        ///      \textrm{A}_i \textrm{X} &= \textrm{X} \textrm{B}_i \\
        ///      \end{align*}
        ///  \f]
        ///  
        ///    - for an eye-to-hand configuration
        ///  \f[
        ///      \begin{align*}
        ///      ^{g}{\textrm{T}_b}^{(1)} \hspace{0.2em} ^{b}\textrm{T}_c \hspace{0.2em} ^{c}{\textrm{T}_t}^{(1)} &=
        ///      \hspace{0.1em} ^{g}{\textrm{T}_b}^{(2)} \hspace{0.2em} ^{b}\textrm{T}_c \hspace{0.2em} ^{c}{\textrm{T}_t}^{(2)} \\
        ///  
        ///      (^{g}{\textrm{T}_b}^{(2)})^{-1} \hspace{0.2em} ^{g}{\textrm{T}_b}^{(1)} \hspace{0.2em} ^{b}\textrm{T}_c &=
        ///      \hspace{0.1em} ^{b}\textrm{T}_c \hspace{0.2em} ^{c}{\textrm{T}_t}^{(2)} (^{c}{\textrm{T}_t}^{(1)})^{-1} \\
        ///  
        ///      \textrm{A}_i \textrm{X} &= \textrm{X} \textrm{B}_i \\
        ///      \end{align*}
        ///  \f]
        ///  
        ///  \note
        ///  Additional information can be found on this [website](http://campar.in.tum.de/Chair/HandEyeCalibration).
        ///  \note
        ///  A minimum of 2 motions with non parallel rotation axes are necessary to determine the hand-eye transformation.
        ///  So at least 3 different poses are required, but it is strongly recommended to use many more poses.
        /// </remarks>
        public static void calibrateHandEye(List<Mat> R_gripper2base, List<Mat> t_gripper2base, List<Mat> R_target2cam, List<Mat> t_target2cam, Mat R_cam2gripper, Mat t_cam2gripper, int method)
        {
            R_cam2gripper?.ThrowIfDisposed();
            t_cam2gripper?.ThrowIfDisposed();
            using Mat R_gripper2base_mat = Converters.vector_Mat_to_Mat(R_gripper2base);
            using Mat t_gripper2base_mat = Converters.vector_Mat_to_Mat(t_gripper2base);
            using Mat R_target2cam_mat = Converters.vector_Mat_to_Mat(R_target2cam);
            using Mat t_target2cam_mat = Converters.vector_Mat_to_Mat(t_target2cam);
            calib_Calib_calibrateHandEye_10(R_gripper2base_mat._nativeObj, t_gripper2base_mat._nativeObj, R_target2cam_mat._nativeObj, t_target2cam_mat._nativeObj, R_cam2gripper._nativeObj, t_cam2gripper._nativeObj, method);

        }

        /// <summary>
        ///  Computes Hand-Eye calibration: \f$_{}^{g}\textrm{T}_c\f$
        /// </summary>
        /// <param name="R_gripper2base">
        /// Rotation part extracted from the homogeneous matrix that transforms a point
        ///  expressed in the gripper frame to the robot base frame (\f$_{}^{b}\textrm{T}_g\f$).
        ///  This is a vector (`vector<Mat>`) that contains the rotation, `(3x3)` rotation matrices or `(3x1)` rotation vectors,
        ///  for all the transformations from gripper frame to robot base frame.
        /// </param>
        /// <param name="t_gripper2base">
        /// Translation part extracted from the homogeneous matrix that transforms a point
        ///  expressed in the gripper frame to the robot base frame (\f$_{}^{b}\textrm{T}_g\f$).
        ///  This is a vector (`vector<Mat>`) that contains the `(3x1)` translation vectors for all the transformations
        ///  from gripper frame to robot base frame.
        /// </param>
        /// <param name="R_target2cam">
        /// Rotation part extracted from the homogeneous matrix that transforms a point
        ///  expressed in the target frame to the camera frame (\f$_{}^{c}\textrm{T}_t\f$).
        ///  This is a vector (`vector<Mat>`) that contains the rotation, `(3x3)` rotation matrices or `(3x1)` rotation vectors,
        ///  for all the transformations from calibration target frame to camera frame.
        /// </param>
        /// <param name="t_target2cam">
        /// Rotation part extracted from the homogeneous matrix that transforms a point
        ///  expressed in the target frame to the camera frame (\f$_{}^{c}\textrm{T}_t\f$).
        ///  This is a vector (`vector<Mat>`) that contains the `(3x1)` translation vectors for all the transformations
        ///  from calibration target frame to camera frame.
        /// </param>
        /// <param name="R_cam2gripper">
        /// Estimated `(3x3)` rotation part extracted from the homogeneous matrix that transforms a point
        ///  expressed in the camera frame to the gripper frame (\f$_{}^{g}\textrm{T}_c\f$).
        /// </param>
        /// <param name="t_cam2gripper">
        /// Estimated `(3x1)` translation part extracted from the homogeneous matrix that transforms a point
        ///  expressed in the camera frame to the gripper frame (\f$_{}^{g}\textrm{T}_c\f$).
        /// </param>
        /// <param name="method">
        /// One of the implemented Hand-Eye calibration method, see cv::HandEyeCalibrationMethod
        /// </param>
        /// <remarks>
        ///  The function performs the Hand-Eye calibration using various methods. One approach consists in estimating the
        ///  rotation then the translation (separable solutions) and the following methods are implemented:
        ///    - R. Tsai, R. Lenz A New Technique for Fully Autonomous and Efficient 3D Robotics Hand/EyeCalibration \cite Tsai89
        ///    - F. Park, B. Martin Robot Sensor Calibration: Solving AX = XB on the Euclidean Group \cite Park94
        ///    - R. Horaud, F. Dornaika Hand-Eye Calibration \cite Horaud95
        ///  
        ///  Another approach consists in estimating simultaneously the rotation and the translation (simultaneous solutions),
        ///  with the following implemented methods:
        ///    - N. Andreff, R. Horaud, B. Espiau On-line Hand-Eye Calibration \cite Andreff99
        ///    - K. Daniilidis Hand-Eye Calibration Using Dual Quaternions \cite Daniilidis98
        ///  
        ///  The following picture describes the Hand-Eye calibration problem where the transformation between a camera ("eye")
        ///  mounted on a robot gripper ("hand") has to be estimated. This configuration is called eye-in-hand.
        ///  
        ///  The eye-to-hand configuration consists in a static camera observing a calibration pattern mounted on the robot
        ///  end-effector. The transformation from the camera to the robot base frame can then be estimated by inputting
        ///  the suitable transformations to the function, see below.
        ///  
        ///  ![](pics/hand-eye_figure.png)
        ///  
        ///  The calibration procedure is the following:
        ///    - a static calibration pattern is used to estimate the transformation between the target frame
        ///    and the camera frame
        ///    - the robot gripper is moved in order to acquire several poses
        ///    - for each pose, the homogeneous transformation between the gripper frame and the robot base frame is recorded using for
        ///    instance the robot kinematics
        ///  \f[
        ///      \begin{bmatrix}
        ///      X_b\\
        ///      Y_b\\
        ///      Z_b\\
        ///      1
        ///      \end{bmatrix}
        ///      =
        ///      \begin{bmatrix}
        ///      _{}^{b}\textrm{R}_g & _{}^{b}\textrm{t}_g \\
        ///      0_{1 \times 3} & 1
        ///      \end{bmatrix}
        ///      \begin{bmatrix}
        ///      X_g\\
        ///      Y_g\\
        ///      Z_g\\
        ///      1
        ///      \end{bmatrix}
        ///  \f]
        ///    - for each pose, the homogeneous transformation between the calibration target frame and the camera frame is recorded using
        ///    for instance a pose estimation method (PnP) from 2D-3D point correspondences
        ///  \f[
        ///      \begin{bmatrix}
        ///      X_c\\
        ///      Y_c\\
        ///      Z_c\\
        ///      1
        ///      \end{bmatrix}
        ///      =
        ///      \begin{bmatrix}
        ///      _{}^{c}\textrm{R}_t & _{}^{c}\textrm{t}_t \\
        ///      0_{1 \times 3} & 1
        ///      \end{bmatrix}
        ///      \begin{bmatrix}
        ///      X_t\\
        ///      Y_t\\
        ///      Z_t\\
        ///      1
        ///      \end{bmatrix}
        ///  \f]
        ///  
        ///  The Hand-Eye calibration procedure returns the following homogeneous transformation
        ///  \f[
        ///      \begin{bmatrix}
        ///      X_g\\
        ///      Y_g\\
        ///      Z_g\\
        ///      1
        ///      \end{bmatrix}
        ///      =
        ///      \begin{bmatrix}
        ///      _{}^{g}\textrm{R}_c & _{}^{g}\textrm{t}_c \\
        ///      0_{1 \times 3} & 1
        ///      \end{bmatrix}
        ///      \begin{bmatrix}
        ///      X_c\\
        ///      Y_c\\
        ///      Z_c\\
        ///      1
        ///      \end{bmatrix}
        ///  \f]
        ///  
        ///  This problem is also known as solving the \f$\mathbf{A}\mathbf{X}=\mathbf{X}\mathbf{B}\f$ equation:
        ///    - for an eye-in-hand configuration
        ///  \f[
        ///      \begin{align*}
        ///      ^{b}{\textrm{T}_g}^{(1)} \hspace{0.2em} ^{g}\textrm{T}_c \hspace{0.2em} ^{c}{\textrm{T}_t}^{(1)} &=
        ///      \hspace{0.1em} ^{b}{\textrm{T}_g}^{(2)} \hspace{0.2em} ^{g}\textrm{T}_c \hspace{0.2em} ^{c}{\textrm{T}_t}^{(2)} \\
        ///  
        ///      (^{b}{\textrm{T}_g}^{(2)})^{-1} \hspace{0.2em} ^{b}{\textrm{T}_g}^{(1)} \hspace{0.2em} ^{g}\textrm{T}_c &=
        ///      \hspace{0.1em} ^{g}\textrm{T}_c \hspace{0.2em} ^{c}{\textrm{T}_t}^{(2)} (^{c}{\textrm{T}_t}^{(1)})^{-1} \\
        ///  
        ///      \textrm{A}_i \textrm{X} &= \textrm{X} \textrm{B}_i \\
        ///      \end{align*}
        ///  \f]
        ///  
        ///    - for an eye-to-hand configuration
        ///  \f[
        ///      \begin{align*}
        ///      ^{g}{\textrm{T}_b}^{(1)} \hspace{0.2em} ^{b}\textrm{T}_c \hspace{0.2em} ^{c}{\textrm{T}_t}^{(1)} &=
        ///      \hspace{0.1em} ^{g}{\textrm{T}_b}^{(2)} \hspace{0.2em} ^{b}\textrm{T}_c \hspace{0.2em} ^{c}{\textrm{T}_t}^{(2)} \\
        ///  
        ///      (^{g}{\textrm{T}_b}^{(2)})^{-1} \hspace{0.2em} ^{g}{\textrm{T}_b}^{(1)} \hspace{0.2em} ^{b}\textrm{T}_c &=
        ///      \hspace{0.1em} ^{b}\textrm{T}_c \hspace{0.2em} ^{c}{\textrm{T}_t}^{(2)} (^{c}{\textrm{T}_t}^{(1)})^{-1} \\
        ///  
        ///      \textrm{A}_i \textrm{X} &= \textrm{X} \textrm{B}_i \\
        ///      \end{align*}
        ///  \f]
        ///  
        ///  \note
        ///  Additional information can be found on this [website](http://campar.in.tum.de/Chair/HandEyeCalibration).
        ///  \note
        ///  A minimum of 2 motions with non parallel rotation axes are necessary to determine the hand-eye transformation.
        ///  So at least 3 different poses are required, but it is strongly recommended to use many more poses.
        /// </remarks>
        public static void calibrateHandEye(List<Mat> R_gripper2base, List<Mat> t_gripper2base, List<Mat> R_target2cam, List<Mat> t_target2cam, Mat R_cam2gripper, Mat t_cam2gripper)
        {
            R_cam2gripper?.ThrowIfDisposed();
            t_cam2gripper?.ThrowIfDisposed();
            using Mat R_gripper2base_mat = Converters.vector_Mat_to_Mat(R_gripper2base);
            using Mat t_gripper2base_mat = Converters.vector_Mat_to_Mat(t_gripper2base);
            using Mat R_target2cam_mat = Converters.vector_Mat_to_Mat(R_target2cam);
            using Mat t_target2cam_mat = Converters.vector_Mat_to_Mat(t_target2cam);
            calib_Calib_calibrateHandEye_11(R_gripper2base_mat._nativeObj, t_gripper2base_mat._nativeObj, R_target2cam_mat._nativeObj, t_target2cam_mat._nativeObj, R_cam2gripper._nativeObj, t_cam2gripper._nativeObj);

        }

        //
        // C++:  void cv::calibrateRobotWorldHandEye(vector_Mat R_world2cam, vector_Mat t_world2cam, vector_Mat R_base2gripper, vector_Mat t_base2gripper, Mat& R_base2world, Mat& t_base2world, Mat& R_gripper2cam, Mat& t_gripper2cam, RobotWorldHandEyeCalibrationMethod method = CALIB_ROBOT_WORLD_HAND_EYE_SHAH)
        //

        /// <summary>
        ///  Computes Robot-World/Hand-Eye calibration: \f$_{}^{w}\textrm{T}_b\f$ and \f$_{}^{c}\textrm{T}_g\f$
        /// </summary>
        /// <param name="R_world2cam">
        /// Rotation part extracted from the homogeneous matrix that transforms a point
        ///  expressed in the world frame to the camera frame (\f$_{}^{c}\textrm{T}_w\f$).
        ///  This is a vector (`vector<Mat>`) that contains the rotation, `(3x3)` rotation matrices or `(3x1)` rotation vectors,
        ///  for all the transformations from world frame to the camera frame.
        /// </param>
        /// <param name="t_world2cam">
        /// Translation part extracted from the homogeneous matrix that transforms a point
        ///  expressed in the world frame to the camera frame (\f$_{}^{c}\textrm{T}_w\f$).
        ///  This is a vector (`vector<Mat>`) that contains the `(3x1)` translation vectors for all the transformations
        ///  from world frame to the camera frame.
        /// </param>
        /// <param name="R_base2gripper">
        /// Rotation part extracted from the homogeneous matrix that transforms a point
        ///  expressed in the robot base frame to the gripper frame (\f$_{}^{g}\textrm{T}_b\f$).
        ///  This is a vector (`vector<Mat>`) that contains the rotation, `(3x3)` rotation matrices or `(3x1)` rotation vectors,
        ///  for all the transformations from robot base frame to the gripper frame.
        /// </param>
        /// <param name="t_base2gripper">
        /// Rotation part extracted from the homogeneous matrix that transforms a point
        ///  expressed in the robot base frame to the gripper frame (\f$_{}^{g}\textrm{T}_b\f$).
        ///  This is a vector (`vector<Mat>`) that contains the `(3x1)` translation vectors for all the transformations
        ///  from robot base frame to the gripper frame.
        /// </param>
        /// <param name="R_base2world">
        /// Estimated `(3x3)` rotation part extracted from the homogeneous matrix that transforms a point
        ///  expressed in the robot base frame to the world frame (\f$_{}^{w}\textrm{T}_b\f$).
        /// </param>
        /// <param name="t_base2world">
        /// Estimated `(3x1)` translation part extracted from the homogeneous matrix that transforms a point
        ///  expressed in the robot base frame to the world frame (\f$_{}^{w}\textrm{T}_b\f$).
        /// </param>
        /// <param name="R_gripper2cam">
        /// Estimated `(3x3)` rotation part extracted from the homogeneous matrix that transforms a point
        ///  expressed in the gripper frame to the camera frame (\f$_{}^{c}\textrm{T}_g\f$).
        /// </param>
        /// <param name="t_gripper2cam">
        /// Estimated `(3x1)` translation part extracted from the homogeneous matrix that transforms a point
        ///  expressed in the gripper frame to the camera frame (\f$_{}^{c}\textrm{T}_g\f$).
        /// </param>
        /// <param name="method">
        /// One of the implemented Robot-World/Hand-Eye calibration method, see cv::RobotWorldHandEyeCalibrationMethod
        /// </param>
        /// <remarks>
        ///  The function performs the Robot-World/Hand-Eye calibration using various methods. One approach consists in estimating the
        ///  rotation then the translation (separable solutions):
        ///    - M. Shah, Solving the robot-world/hand-eye calibration problem using the kronecker product \cite Shah2013SolvingTR
        ///  
        ///  Another approach consists in estimating simultaneously the rotation and the translation (simultaneous solutions),
        ///  with the following implemented method:
        ///    - A. Li, L. Wang, and D. Wu, Simultaneous robot-world and hand-eye calibration using dual-quaternions and kronecker product \cite Li2010SimultaneousRA
        ///  
        ///  The following picture describes the Robot-World/Hand-Eye calibration problem where the transformations between a robot and a world frame
        ///  and between a robot gripper ("hand") and a camera ("eye") mounted at the robot end-effector have to be estimated.
        ///  
        ///  ![](pics/robot-world_hand-eye_figure.png)
        ///  
        ///  The calibration procedure is the following:
        ///    - a static calibration pattern is used to estimate the transformation between the target frame
        ///    and the camera frame
        ///    - the robot gripper is moved in order to acquire several poses
        ///    - for each pose, the homogeneous transformation between the gripper frame and the robot base frame is recorded using for
        ///    instance the robot kinematics
        ///  \f[
        ///      \begin{bmatrix}
        ///      X_g\\
        ///      Y_g\\
        ///      Z_g\\
        ///      1
        ///      \end{bmatrix}
        ///      =
        ///      \begin{bmatrix}
        ///      _{}^{g}\textrm{R}_b & _{}^{g}\textrm{t}_b \\
        ///      0_{1 \times 3} & 1
        ///      \end{bmatrix}
        ///      \begin{bmatrix}
        ///      X_b\\
        ///      Y_b\\
        ///      Z_b\\
        ///      1
        ///      \end{bmatrix}
        ///  \f]
        ///    - for each pose, the homogeneous transformation between the calibration target frame (the world frame) and the camera frame is recorded using
        ///    for instance a pose estimation method (PnP) from 2D-3D point correspondences
        ///  \f[
        ///      \begin{bmatrix}
        ///      X_c\\
        ///      Y_c\\
        ///      Z_c\\
        ///      1
        ///      \end{bmatrix}
        ///      =
        ///      \begin{bmatrix}
        ///      _{}^{c}\textrm{R}_w & _{}^{c}\textrm{t}_w \\
        ///      0_{1 \times 3} & 1
        ///      \end{bmatrix}
        ///      \begin{bmatrix}
        ///      X_w\\
        ///      Y_w\\
        ///      Z_w\\
        ///      1
        ///      \end{bmatrix}
        ///  \f]
        ///  
        ///  The Robot-World/Hand-Eye calibration procedure returns the following homogeneous transformations
        ///  \f[
        ///      \begin{bmatrix}
        ///      X_w\\
        ///      Y_w\\
        ///      Z_w\\
        ///      1
        ///      \end{bmatrix}
        ///      =
        ///      \begin{bmatrix}
        ///      _{}^{w}\textrm{R}_b & _{}^{w}\textrm{t}_b \\
        ///      0_{1 \times 3} & 1
        ///      \end{bmatrix}
        ///      \begin{bmatrix}
        ///      X_b\\
        ///      Y_b\\
        ///      Z_b\\
        ///      1
        ///      \end{bmatrix}
        ///  \f]
        ///  \f[
        ///      \begin{bmatrix}
        ///      X_c\\
        ///      Y_c\\
        ///      Z_c\\
        ///      1
        ///      \end{bmatrix}
        ///      =
        ///      \begin{bmatrix}
        ///      _{}^{c}\textrm{R}_g & _{}^{c}\textrm{t}_g \\
        ///      0_{1 \times 3} & 1
        ///      \end{bmatrix}
        ///      \begin{bmatrix}
        ///      X_g\\
        ///      Y_g\\
        ///      Z_g\\
        ///      1
        ///      \end{bmatrix}
        ///  \f]
        ///  
        ///  This problem is also known as solving the \f$\mathbf{A}\mathbf{X}=\mathbf{Z}\mathbf{B}\f$ equation, with:
        ///    - \f$\mathbf{A} \Leftrightarrow \hspace{0.1em} _{}^{c}\textrm{T}_w\f$
        ///    - \f$\mathbf{X} \Leftrightarrow \hspace{0.1em} _{}^{w}\textrm{T}_b\f$
        ///    - \f$\mathbf{Z} \Leftrightarrow \hspace{0.1em} _{}^{c}\textrm{T}_g\f$
        ///    - \f$\mathbf{B} \Leftrightarrow \hspace{0.1em} _{}^{g}\textrm{T}_b\f$
        ///  
        ///  \note
        ///  At least 3 measurements are required (input vectors size must be greater or equal to 3).
        /// </remarks>
        public static void calibrateRobotWorldHandEye(List<Mat> R_world2cam, List<Mat> t_world2cam, List<Mat> R_base2gripper, List<Mat> t_base2gripper, Mat R_base2world, Mat t_base2world, Mat R_gripper2cam, Mat t_gripper2cam, int method)
        {
            R_base2world?.ThrowIfDisposed();
            t_base2world?.ThrowIfDisposed();
            R_gripper2cam?.ThrowIfDisposed();
            t_gripper2cam?.ThrowIfDisposed();
            using Mat R_world2cam_mat = Converters.vector_Mat_to_Mat(R_world2cam);
            using Mat t_world2cam_mat = Converters.vector_Mat_to_Mat(t_world2cam);
            using Mat R_base2gripper_mat = Converters.vector_Mat_to_Mat(R_base2gripper);
            using Mat t_base2gripper_mat = Converters.vector_Mat_to_Mat(t_base2gripper);
            calib_Calib_calibrateRobotWorldHandEye_10(R_world2cam_mat._nativeObj, t_world2cam_mat._nativeObj, R_base2gripper_mat._nativeObj, t_base2gripper_mat._nativeObj, R_base2world._nativeObj, t_base2world._nativeObj, R_gripper2cam._nativeObj, t_gripper2cam._nativeObj, method);

        }

        /// <summary>
        ///  Computes Robot-World/Hand-Eye calibration: \f$_{}^{w}\textrm{T}_b\f$ and \f$_{}^{c}\textrm{T}_g\f$
        /// </summary>
        /// <param name="R_world2cam">
        /// Rotation part extracted from the homogeneous matrix that transforms a point
        ///  expressed in the world frame to the camera frame (\f$_{}^{c}\textrm{T}_w\f$).
        ///  This is a vector (`vector<Mat>`) that contains the rotation, `(3x3)` rotation matrices or `(3x1)` rotation vectors,
        ///  for all the transformations from world frame to the camera frame.
        /// </param>
        /// <param name="t_world2cam">
        /// Translation part extracted from the homogeneous matrix that transforms a point
        ///  expressed in the world frame to the camera frame (\f$_{}^{c}\textrm{T}_w\f$).
        ///  This is a vector (`vector<Mat>`) that contains the `(3x1)` translation vectors for all the transformations
        ///  from world frame to the camera frame.
        /// </param>
        /// <param name="R_base2gripper">
        /// Rotation part extracted from the homogeneous matrix that transforms a point
        ///  expressed in the robot base frame to the gripper frame (\f$_{}^{g}\textrm{T}_b\f$).
        ///  This is a vector (`vector<Mat>`) that contains the rotation, `(3x3)` rotation matrices or `(3x1)` rotation vectors,
        ///  for all the transformations from robot base frame to the gripper frame.
        /// </param>
        /// <param name="t_base2gripper">
        /// Rotation part extracted from the homogeneous matrix that transforms a point
        ///  expressed in the robot base frame to the gripper frame (\f$_{}^{g}\textrm{T}_b\f$).
        ///  This is a vector (`vector<Mat>`) that contains the `(3x1)` translation vectors for all the transformations
        ///  from robot base frame to the gripper frame.
        /// </param>
        /// <param name="R_base2world">
        /// Estimated `(3x3)` rotation part extracted from the homogeneous matrix that transforms a point
        ///  expressed in the robot base frame to the world frame (\f$_{}^{w}\textrm{T}_b\f$).
        /// </param>
        /// <param name="t_base2world">
        /// Estimated `(3x1)` translation part extracted from the homogeneous matrix that transforms a point
        ///  expressed in the robot base frame to the world frame (\f$_{}^{w}\textrm{T}_b\f$).
        /// </param>
        /// <param name="R_gripper2cam">
        /// Estimated `(3x3)` rotation part extracted from the homogeneous matrix that transforms a point
        ///  expressed in the gripper frame to the camera frame (\f$_{}^{c}\textrm{T}_g\f$).
        /// </param>
        /// <param name="t_gripper2cam">
        /// Estimated `(3x1)` translation part extracted from the homogeneous matrix that transforms a point
        ///  expressed in the gripper frame to the camera frame (\f$_{}^{c}\textrm{T}_g\f$).
        /// </param>
        /// <param name="method">
        /// One of the implemented Robot-World/Hand-Eye calibration method, see cv::RobotWorldHandEyeCalibrationMethod
        /// </param>
        /// <remarks>
        ///  The function performs the Robot-World/Hand-Eye calibration using various methods. One approach consists in estimating the
        ///  rotation then the translation (separable solutions):
        ///    - M. Shah, Solving the robot-world/hand-eye calibration problem using the kronecker product \cite Shah2013SolvingTR
        ///  
        ///  Another approach consists in estimating simultaneously the rotation and the translation (simultaneous solutions),
        ///  with the following implemented method:
        ///    - A. Li, L. Wang, and D. Wu, Simultaneous robot-world and hand-eye calibration using dual-quaternions and kronecker product \cite Li2010SimultaneousRA
        ///  
        ///  The following picture describes the Robot-World/Hand-Eye calibration problem where the transformations between a robot and a world frame
        ///  and between a robot gripper ("hand") and a camera ("eye") mounted at the robot end-effector have to be estimated.
        ///  
        ///  ![](pics/robot-world_hand-eye_figure.png)
        ///  
        ///  The calibration procedure is the following:
        ///    - a static calibration pattern is used to estimate the transformation between the target frame
        ///    and the camera frame
        ///    - the robot gripper is moved in order to acquire several poses
        ///    - for each pose, the homogeneous transformation between the gripper frame and the robot base frame is recorded using for
        ///    instance the robot kinematics
        ///  \f[
        ///      \begin{bmatrix}
        ///      X_g\\
        ///      Y_g\\
        ///      Z_g\\
        ///      1
        ///      \end{bmatrix}
        ///      =
        ///      \begin{bmatrix}
        ///      _{}^{g}\textrm{R}_b & _{}^{g}\textrm{t}_b \\
        ///      0_{1 \times 3} & 1
        ///      \end{bmatrix}
        ///      \begin{bmatrix}
        ///      X_b\\
        ///      Y_b\\
        ///      Z_b\\
        ///      1
        ///      \end{bmatrix}
        ///  \f]
        ///    - for each pose, the homogeneous transformation between the calibration target frame (the world frame) and the camera frame is recorded using
        ///    for instance a pose estimation method (PnP) from 2D-3D point correspondences
        ///  \f[
        ///      \begin{bmatrix}
        ///      X_c\\
        ///      Y_c\\
        ///      Z_c\\
        ///      1
        ///      \end{bmatrix}
        ///      =
        ///      \begin{bmatrix}
        ///      _{}^{c}\textrm{R}_w & _{}^{c}\textrm{t}_w \\
        ///      0_{1 \times 3} & 1
        ///      \end{bmatrix}
        ///      \begin{bmatrix}
        ///      X_w\\
        ///      Y_w\\
        ///      Z_w\\
        ///      1
        ///      \end{bmatrix}
        ///  \f]
        ///  
        ///  The Robot-World/Hand-Eye calibration procedure returns the following homogeneous transformations
        ///  \f[
        ///      \begin{bmatrix}
        ///      X_w\\
        ///      Y_w\\
        ///      Z_w\\
        ///      1
        ///      \end{bmatrix}
        ///      =
        ///      \begin{bmatrix}
        ///      _{}^{w}\textrm{R}_b & _{}^{w}\textrm{t}_b \\
        ///      0_{1 \times 3} & 1
        ///      \end{bmatrix}
        ///      \begin{bmatrix}
        ///      X_b\\
        ///      Y_b\\
        ///      Z_b\\
        ///      1
        ///      \end{bmatrix}
        ///  \f]
        ///  \f[
        ///      \begin{bmatrix}
        ///      X_c\\
        ///      Y_c\\
        ///      Z_c\\
        ///      1
        ///      \end{bmatrix}
        ///      =
        ///      \begin{bmatrix}
        ///      _{}^{c}\textrm{R}_g & _{}^{c}\textrm{t}_g \\
        ///      0_{1 \times 3} & 1
        ///      \end{bmatrix}
        ///      \begin{bmatrix}
        ///      X_g\\
        ///      Y_g\\
        ///      Z_g\\
        ///      1
        ///      \end{bmatrix}
        ///  \f]
        ///  
        ///  This problem is also known as solving the \f$\mathbf{A}\mathbf{X}=\mathbf{Z}\mathbf{B}\f$ equation, with:
        ///    - \f$\mathbf{A} \Leftrightarrow \hspace{0.1em} _{}^{c}\textrm{T}_w\f$
        ///    - \f$\mathbf{X} \Leftrightarrow \hspace{0.1em} _{}^{w}\textrm{T}_b\f$
        ///    - \f$\mathbf{Z} \Leftrightarrow \hspace{0.1em} _{}^{c}\textrm{T}_g\f$
        ///    - \f$\mathbf{B} \Leftrightarrow \hspace{0.1em} _{}^{g}\textrm{T}_b\f$
        ///  
        ///  \note
        ///  At least 3 measurements are required (input vectors size must be greater or equal to 3).
        /// </remarks>
        public static void calibrateRobotWorldHandEye(List<Mat> R_world2cam, List<Mat> t_world2cam, List<Mat> R_base2gripper, List<Mat> t_base2gripper, Mat R_base2world, Mat t_base2world, Mat R_gripper2cam, Mat t_gripper2cam)
        {
            R_base2world?.ThrowIfDisposed();
            t_base2world?.ThrowIfDisposed();
            R_gripper2cam?.ThrowIfDisposed();
            t_gripper2cam?.ThrowIfDisposed();
            using Mat R_world2cam_mat = Converters.vector_Mat_to_Mat(R_world2cam);
            using Mat t_world2cam_mat = Converters.vector_Mat_to_Mat(t_world2cam);
            using Mat R_base2gripper_mat = Converters.vector_Mat_to_Mat(R_base2gripper);
            using Mat t_base2gripper_mat = Converters.vector_Mat_to_Mat(t_base2gripper);
            calib_Calib_calibrateRobotWorldHandEye_11(R_world2cam_mat._nativeObj, t_world2cam_mat._nativeObj, R_base2gripper_mat._nativeObj, t_base2gripper_mat._nativeObj, R_base2world._nativeObj, t_base2world._nativeObj, R_gripper2cam._nativeObj, t_gripper2cam._nativeObj);

        }

        //
        // C++:  double cv::fisheye::calibrate(vector_Mat objectPoints, vector_Mat imagePoints, Size image_size, Mat& K, Mat& D, vector_Mat& rvecs, vector_Mat& tvecs, int flags = 0, TermCriteria criteria = TermCriteria(TermCriteria::COUNT + TermCriteria::EPS, 100, DBL_EPSILON))
        //

        /// <summary>
        ///  Performs camera calibration
        /// </summary>
        /// <param name="objectPoints">
        /// vector of vectors of calibration pattern points in the calibration pattern
        ///  coordinate space.
        /// </param>
        /// <param name="imagePoints">
        /// vector of vectors of the projections of calibration pattern points.
        ///  imagePoints.size() and objectPoints.size() and imagePoints[i].size() must be equal to
        ///  objectPoints[i].size() for each i.
        /// </param>
        /// <param name="image_size">
        /// Size of the image used only to initialize the camera intrinsic matrix.
        /// </param>
        /// <param name="K">
        /// Output 3x3 floating-point camera intrinsic matrix
        ///  \f$\cameramatrix{A}\f$ . If
        ///  @ref cv::CALIB_USE_INTRINSIC_GUESS is specified, fx, fy, cx, cy and the skew must be
        ///  initialized before calling the function.
        /// </param>
        /// <param name="D">
        /// Output vector of distortion coefficients \f$\distcoeffsfisheye\f$.
        /// </param>
        /// <param name="rvecs">
        /// Output vector of rotation vectors (see Rodrigues ) estimated for each pattern view.
        ///  That is, each k-th rotation vector together with the corresponding k-th translation vector (see
        ///  the next output parameter description) brings the calibration pattern from the model coordinate
        ///  space (in which object points are specified) to the world coordinate space, that is, a real
        ///  position of the calibration pattern in the k-th pattern view (k=0.. *M* -1).
        /// </param>
        /// <param name="tvecs">
        /// Output vector of translation vectors estimated for each pattern view.
        /// </param>
        /// <param name="flags">
        /// Different flags that may be zero or a combination of the following values:
        ///  -   @ref cv::CALIB_USE_INTRINSIC_GUESS  K and D contain valid initial values of
        ///  fx, fy, cx, cy, skew and k1..k4 that are optimized further. Otherwise, (cx, cy) is initially set to the image
        ///  center (imageSize is used), and \f$f_x = f_y = max(width,height)/2\f$.
        ///  -   @ref cv::CALIB_RECOMPUTE_EXTRINSIC  Extrinsic will be recomputed after each iteration
        ///  of intrinsic optimization.
        ///  -   @ref cv::CALIB_CHECK_COND  The functions will check validity of condition number.
        ///  -   @ref cv::CALIB_FIX_SKEW  Skew coefficient (alpha) is set to zero and stay zero.
        ///  -   @ref cv::CALIB_FIX_K1,..., @ref cv::CALIB_FIX_K4 Selected distortion coefficients
        ///  are set to zeros and stay zero.
        ///  -   @ref cv::CALIB_FIX_PRINCIPAL_POINT  The principal point is not changed during the global
        ///  optimization. It stays at the center or at a different location specified when @ref cv::CALIB_USE_INTRINSIC_GUESS is set too.
        ///  -   @ref cv::CALIB_FIX_FOCAL_LENGTH The focal length is not changed during the global
        ///  optimization. It is the \f$max(width,height)/2\f$ or the provided \f$f_x\f$, \f$f_y\f$ when @ref cv::CALIB_USE_INTRINSIC_GUESS is set too.
        /// </param>
        /// <param name="criteria">
        /// Termination criteria for the iterative optimization algorithm.
        /// </param>
        public static double fisheye_calibrate(List<Mat> objectPoints, List<Mat> imagePoints, Size image_size, Mat K, Mat D, List<Mat> rvecs, List<Mat> tvecs, int flags, TermCriteria criteria)
        {
            K?.ThrowIfDisposed();
            D?.ThrowIfDisposed();
            using Mat objectPoints_mat = Converters.vector_Mat_to_Mat(objectPoints);
            using Mat imagePoints_mat = Converters.vector_Mat_to_Mat(imagePoints);
            using Mat rvecs_mat = new Mat();
            using Mat tvecs_mat = new Mat();
            double retVal = calib_Calib_fisheye_1calibrate_10(objectPoints_mat._nativeObj, imagePoints_mat._nativeObj, image_size.width, image_size.height, K._nativeObj, D._nativeObj, rvecs_mat._nativeObj, tvecs_mat._nativeObj, flags, criteria.type, criteria.maxCount, criteria.epsilon);
            Converters.Mat_to_vector_Mat(rvecs_mat, rvecs);
            Converters.Mat_to_vector_Mat(tvecs_mat, tvecs);
            return retVal;
        }

        /// <summary>
        ///  Performs camera calibration
        /// </summary>
        /// <param name="objectPoints">
        /// vector of vectors of calibration pattern points in the calibration pattern
        ///  coordinate space.
        /// </param>
        /// <param name="imagePoints">
        /// vector of vectors of the projections of calibration pattern points.
        ///  imagePoints.size() and objectPoints.size() and imagePoints[i].size() must be equal to
        ///  objectPoints[i].size() for each i.
        /// </param>
        /// <param name="image_size">
        /// Size of the image used only to initialize the camera intrinsic matrix.
        /// </param>
        /// <param name="K">
        /// Output 3x3 floating-point camera intrinsic matrix
        ///  \f$\cameramatrix{A}\f$ . If
        ///  @ref cv::CALIB_USE_INTRINSIC_GUESS is specified, fx, fy, cx, cy and the skew must be
        ///  initialized before calling the function.
        /// </param>
        /// <param name="D">
        /// Output vector of distortion coefficients \f$\distcoeffsfisheye\f$.
        /// </param>
        /// <param name="rvecs">
        /// Output vector of rotation vectors (see Rodrigues ) estimated for each pattern view.
        ///  That is, each k-th rotation vector together with the corresponding k-th translation vector (see
        ///  the next output parameter description) brings the calibration pattern from the model coordinate
        ///  space (in which object points are specified) to the world coordinate space, that is, a real
        ///  position of the calibration pattern in the k-th pattern view (k=0.. *M* -1).
        /// </param>
        /// <param name="tvecs">
        /// Output vector of translation vectors estimated for each pattern view.
        /// </param>
        /// <param name="flags">
        /// Different flags that may be zero or a combination of the following values:
        ///  -   @ref cv::CALIB_USE_INTRINSIC_GUESS  K and D contain valid initial values of
        ///  fx, fy, cx, cy, skew and k1..k4 that are optimized further. Otherwise, (cx, cy) is initially set to the image
        ///  center (imageSize is used), and \f$f_x = f_y = max(width,height)/2\f$.
        ///  -   @ref cv::CALIB_RECOMPUTE_EXTRINSIC  Extrinsic will be recomputed after each iteration
        ///  of intrinsic optimization.
        ///  -   @ref cv::CALIB_CHECK_COND  The functions will check validity of condition number.
        ///  -   @ref cv::CALIB_FIX_SKEW  Skew coefficient (alpha) is set to zero and stay zero.
        ///  -   @ref cv::CALIB_FIX_K1,..., @ref cv::CALIB_FIX_K4 Selected distortion coefficients
        ///  are set to zeros and stay zero.
        ///  -   @ref cv::CALIB_FIX_PRINCIPAL_POINT  The principal point is not changed during the global
        ///  optimization. It stays at the center or at a different location specified when @ref cv::CALIB_USE_INTRINSIC_GUESS is set too.
        ///  -   @ref cv::CALIB_FIX_FOCAL_LENGTH The focal length is not changed during the global
        ///  optimization. It is the \f$max(width,height)/2\f$ or the provided \f$f_x\f$, \f$f_y\f$ when @ref cv::CALIB_USE_INTRINSIC_GUESS is set too.
        /// </param>
        /// <param name="criteria">
        /// Termination criteria for the iterative optimization algorithm.
        /// </param>
        public static double fisheye_calibrate(List<Mat> objectPoints, List<Mat> imagePoints, Size image_size, Mat K, Mat D, List<Mat> rvecs, List<Mat> tvecs, int flags)
        {
            K?.ThrowIfDisposed();
            D?.ThrowIfDisposed();
            using Mat objectPoints_mat = Converters.vector_Mat_to_Mat(objectPoints);
            using Mat imagePoints_mat = Converters.vector_Mat_to_Mat(imagePoints);
            using Mat rvecs_mat = new Mat();
            using Mat tvecs_mat = new Mat();
            double retVal = calib_Calib_fisheye_1calibrate_11(objectPoints_mat._nativeObj, imagePoints_mat._nativeObj, image_size.width, image_size.height, K._nativeObj, D._nativeObj, rvecs_mat._nativeObj, tvecs_mat._nativeObj, flags);
            Converters.Mat_to_vector_Mat(rvecs_mat, rvecs);
            Converters.Mat_to_vector_Mat(tvecs_mat, tvecs);
            return retVal;
        }

        /// <summary>
        ///  Performs camera calibration
        /// </summary>
        /// <param name="objectPoints">
        /// vector of vectors of calibration pattern points in the calibration pattern
        ///  coordinate space.
        /// </param>
        /// <param name="imagePoints">
        /// vector of vectors of the projections of calibration pattern points.
        ///  imagePoints.size() and objectPoints.size() and imagePoints[i].size() must be equal to
        ///  objectPoints[i].size() for each i.
        /// </param>
        /// <param name="image_size">
        /// Size of the image used only to initialize the camera intrinsic matrix.
        /// </param>
        /// <param name="K">
        /// Output 3x3 floating-point camera intrinsic matrix
        ///  \f$\cameramatrix{A}\f$ . If
        ///  @ref cv::CALIB_USE_INTRINSIC_GUESS is specified, fx, fy, cx, cy and the skew must be
        ///  initialized before calling the function.
        /// </param>
        /// <param name="D">
        /// Output vector of distortion coefficients \f$\distcoeffsfisheye\f$.
        /// </param>
        /// <param name="rvecs">
        /// Output vector of rotation vectors (see Rodrigues ) estimated for each pattern view.
        ///  That is, each k-th rotation vector together with the corresponding k-th translation vector (see
        ///  the next output parameter description) brings the calibration pattern from the model coordinate
        ///  space (in which object points are specified) to the world coordinate space, that is, a real
        ///  position of the calibration pattern in the k-th pattern view (k=0.. *M* -1).
        /// </param>
        /// <param name="tvecs">
        /// Output vector of translation vectors estimated for each pattern view.
        /// </param>
        /// <param name="flags">
        /// Different flags that may be zero or a combination of the following values:
        ///  -   @ref cv::CALIB_USE_INTRINSIC_GUESS  K and D contain valid initial values of
        ///  fx, fy, cx, cy, skew and k1..k4 that are optimized further. Otherwise, (cx, cy) is initially set to the image
        ///  center (imageSize is used), and \f$f_x = f_y = max(width,height)/2\f$.
        ///  -   @ref cv::CALIB_RECOMPUTE_EXTRINSIC  Extrinsic will be recomputed after each iteration
        ///  of intrinsic optimization.
        ///  -   @ref cv::CALIB_CHECK_COND  The functions will check validity of condition number.
        ///  -   @ref cv::CALIB_FIX_SKEW  Skew coefficient (alpha) is set to zero and stay zero.
        ///  -   @ref cv::CALIB_FIX_K1,..., @ref cv::CALIB_FIX_K4 Selected distortion coefficients
        ///  are set to zeros and stay zero.
        ///  -   @ref cv::CALIB_FIX_PRINCIPAL_POINT  The principal point is not changed during the global
        ///  optimization. It stays at the center or at a different location specified when @ref cv::CALIB_USE_INTRINSIC_GUESS is set too.
        ///  -   @ref cv::CALIB_FIX_FOCAL_LENGTH The focal length is not changed during the global
        ///  optimization. It is the \f$max(width,height)/2\f$ or the provided \f$f_x\f$, \f$f_y\f$ when @ref cv::CALIB_USE_INTRINSIC_GUESS is set too.
        /// </param>
        /// <param name="criteria">
        /// Termination criteria for the iterative optimization algorithm.
        /// </param>
        public static double fisheye_calibrate(List<Mat> objectPoints, List<Mat> imagePoints, Size image_size, Mat K, Mat D, List<Mat> rvecs, List<Mat> tvecs)
        {
            K?.ThrowIfDisposed();
            D?.ThrowIfDisposed();
            using Mat objectPoints_mat = Converters.vector_Mat_to_Mat(objectPoints);
            using Mat imagePoints_mat = Converters.vector_Mat_to_Mat(imagePoints);
            using Mat rvecs_mat = new Mat();
            using Mat tvecs_mat = new Mat();
            double retVal = calib_Calib_fisheye_1calibrate_12(objectPoints_mat._nativeObj, imagePoints_mat._nativeObj, image_size.width, image_size.height, K._nativeObj, D._nativeObj, rvecs_mat._nativeObj, tvecs_mat._nativeObj);
            Converters.Mat_to_vector_Mat(rvecs_mat, rvecs);
            Converters.Mat_to_vector_Mat(tvecs_mat, tvecs);
            return retVal;
        }

        //
        // C++:  double cv::fisheye::stereoCalibrate(vector_Mat objectPoints, vector_Mat imagePoints1, vector_Mat imagePoints2, Mat& K1, Mat& D1, Mat& K2, Mat& D2, Size imageSize, Mat& R, Mat& T, vector_Mat& rvecs, vector_Mat& tvecs, int flags = CALIB_FIX_INTRINSIC, TermCriteria criteria = TermCriteria(TermCriteria::COUNT + TermCriteria::EPS, 100, DBL_EPSILON))
        //

        /// <summary>
        ///  Performs stereo calibration
        /// </summary>
        /// <param name="objectPoints">
        /// Vector of vectors of the calibration pattern points.
        /// </param>
        /// <param name="imagePoints1">
        /// Vector of vectors of the projections of the calibration pattern points,
        ///  observed by the first camera.
        /// </param>
        /// <param name="imagePoints2">
        /// Vector of vectors of the projections of the calibration pattern points,
        ///  observed by the second camera.
        /// </param>
        /// <param name="K1">
        /// Input/output first camera intrinsic matrix:
        ///  \f$\vecthreethree{f_x^{(j)}}{0}{c_x^{(j)}}{0}{f_y^{(j)}}{c_y^{(j)}}{0}{0}{1}\f$ , \f$j = 0,\, 1\f$ . If
        ///  any of @ref cv::CALIB_USE_INTRINSIC_GUESS , @ref cv::CALIB_FIX_INTRINSIC are specified,
        ///  all of the matrix components must be initialized.
        /// </param>
        /// <param name="D1">
        /// Input/output vector of distortion coefficients \f$\distcoeffsfisheye\f$ of 4 elements.
        /// </param>
        /// <param name="K2">
        /// Input/output second camera intrinsic matrix. The parameter is similar to K1 .
        /// </param>
        /// <param name="D2">
        /// Input/output lens distortion coefficients for the second camera. The parameter is
        ///  similar to D1 .
        /// </param>
        /// <param name="imageSize">
        /// Size of the image used only to initialize camera intrinsic matrix.
        /// </param>
        /// <param name="R">
        /// Output rotation matrix between the 1st and the 2nd camera coordinate systems.
        /// </param>
        /// <param name="T">
        /// Output translation vector between the coordinate systems of the cameras.
        /// </param>
        /// <param name="rvecs">
        /// Output vector of rotation vectors ( @ref Rodrigues ) estimated for each pattern view in the
        ///  coordinate system of the first camera of the stereo pair (e.g. std::vector&lt;cv::Mat&gt;). More in detail, each
        ///  i-th rotation vector together with the corresponding i-th translation vector (see the next output parameter
        ///  description) brings the calibration pattern from the object coordinate space (in which object points are
        ///  specified) to the camera coordinate space of the first camera of the stereo pair. In more technical terms,
        ///  the tuple of the i-th rotation and translation vector performs a change of basis from object coordinate space
        ///  to camera coordinate space of the first camera of the stereo pair.
        /// </param>
        /// <param name="tvecs">
        /// Output vector of translation vectors estimated for each pattern view, see parameter description
        ///  of previous output parameter ( rvecs ).
        /// </param>
        /// <param name="flags">
        /// Different flags that may be zero or a combination of the following values:
        ///  -   @ref cv::CALIB_FIX_INTRINSIC  Fix K1, K2? and D1, D2? so that only R, T matrices
        ///  are estimated.
        ///  -   @ref cv::CALIB_USE_INTRINSIC_GUESS  K1, K2, D1, D2 contain valid initial values of
        ///  fx, fy, cx, cy, skew and k1..k4 that are optimized further. Otherwise, (cx, cy) is initially set to the image
        ///  center (imageSize is used), and \f$f_x = f_y = max(width,height)/2\f$.
        ///  -   @ref cv::CALIB_RECOMPUTE_EXTRINSIC  Extrinsic will be recomputed after each iteration
        ///  of intrinsic optimization.
        ///  -   @ref cv::CALIB_CHECK_COND  The functions will check validity of condition number.
        ///  -   @ref cv::CALIB_FIX_SKEW  Skew coefficient (alpha) is set to zero and stay zero.
        ///  -   @ref cv::CALIB_FIX_K1,..., @ref cv::CALIB_FIX_K4 Selected distortion coefficients are set to zeros and stay
        ///  zero. They have no effect with @ref cv::CALIB_FIX_INTRINSIC, which keeps D1 and D2 as given.
        /// </param>
        /// <param name="criteria">
        /// Termination criteria for the iterative optimization algorithm.
        /// </param>
        public static double fisheye_stereoCalibrate(List<Mat> objectPoints, List<Mat> imagePoints1, List<Mat> imagePoints2, Mat K1, Mat D1, Mat K2, Mat D2, Size imageSize, Mat R, Mat T, List<Mat> rvecs, List<Mat> tvecs, int flags, TermCriteria criteria)
        {
            K1?.ThrowIfDisposed();
            D1?.ThrowIfDisposed();
            K2?.ThrowIfDisposed();
            D2?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            T?.ThrowIfDisposed();
            using Mat objectPoints_mat = Converters.vector_Mat_to_Mat(objectPoints);
            using Mat imagePoints1_mat = Converters.vector_Mat_to_Mat(imagePoints1);
            using Mat imagePoints2_mat = Converters.vector_Mat_to_Mat(imagePoints2);
            using Mat rvecs_mat = new Mat();
            using Mat tvecs_mat = new Mat();
            double retVal = calib_Calib_fisheye_1stereoCalibrate_10(objectPoints_mat._nativeObj, imagePoints1_mat._nativeObj, imagePoints2_mat._nativeObj, K1._nativeObj, D1._nativeObj, K2._nativeObj, D2._nativeObj, imageSize.width, imageSize.height, R._nativeObj, T._nativeObj, rvecs_mat._nativeObj, tvecs_mat._nativeObj, flags, criteria.type, criteria.maxCount, criteria.epsilon);
            Converters.Mat_to_vector_Mat(rvecs_mat, rvecs);
            Converters.Mat_to_vector_Mat(tvecs_mat, tvecs);
            return retVal;
        }

        /// <summary>
        ///  Performs stereo calibration
        /// </summary>
        /// <param name="objectPoints">
        /// Vector of vectors of the calibration pattern points.
        /// </param>
        /// <param name="imagePoints1">
        /// Vector of vectors of the projections of the calibration pattern points,
        ///  observed by the first camera.
        /// </param>
        /// <param name="imagePoints2">
        /// Vector of vectors of the projections of the calibration pattern points,
        ///  observed by the second camera.
        /// </param>
        /// <param name="K1">
        /// Input/output first camera intrinsic matrix:
        ///  \f$\vecthreethree{f_x^{(j)}}{0}{c_x^{(j)}}{0}{f_y^{(j)}}{c_y^{(j)}}{0}{0}{1}\f$ , \f$j = 0,\, 1\f$ . If
        ///  any of @ref cv::CALIB_USE_INTRINSIC_GUESS , @ref cv::CALIB_FIX_INTRINSIC are specified,
        ///  all of the matrix components must be initialized.
        /// </param>
        /// <param name="D1">
        /// Input/output vector of distortion coefficients \f$\distcoeffsfisheye\f$ of 4 elements.
        /// </param>
        /// <param name="K2">
        /// Input/output second camera intrinsic matrix. The parameter is similar to K1 .
        /// </param>
        /// <param name="D2">
        /// Input/output lens distortion coefficients for the second camera. The parameter is
        ///  similar to D1 .
        /// </param>
        /// <param name="imageSize">
        /// Size of the image used only to initialize camera intrinsic matrix.
        /// </param>
        /// <param name="R">
        /// Output rotation matrix between the 1st and the 2nd camera coordinate systems.
        /// </param>
        /// <param name="T">
        /// Output translation vector between the coordinate systems of the cameras.
        /// </param>
        /// <param name="rvecs">
        /// Output vector of rotation vectors ( @ref Rodrigues ) estimated for each pattern view in the
        ///  coordinate system of the first camera of the stereo pair (e.g. std::vector&lt;cv::Mat&gt;). More in detail, each
        ///  i-th rotation vector together with the corresponding i-th translation vector (see the next output parameter
        ///  description) brings the calibration pattern from the object coordinate space (in which object points are
        ///  specified) to the camera coordinate space of the first camera of the stereo pair. In more technical terms,
        ///  the tuple of the i-th rotation and translation vector performs a change of basis from object coordinate space
        ///  to camera coordinate space of the first camera of the stereo pair.
        /// </param>
        /// <param name="tvecs">
        /// Output vector of translation vectors estimated for each pattern view, see parameter description
        ///  of previous output parameter ( rvecs ).
        /// </param>
        /// <param name="flags">
        /// Different flags that may be zero or a combination of the following values:
        ///  -   @ref cv::CALIB_FIX_INTRINSIC  Fix K1, K2? and D1, D2? so that only R, T matrices
        ///  are estimated.
        ///  -   @ref cv::CALIB_USE_INTRINSIC_GUESS  K1, K2, D1, D2 contain valid initial values of
        ///  fx, fy, cx, cy, skew and k1..k4 that are optimized further. Otherwise, (cx, cy) is initially set to the image
        ///  center (imageSize is used), and \f$f_x = f_y = max(width,height)/2\f$.
        ///  -   @ref cv::CALIB_RECOMPUTE_EXTRINSIC  Extrinsic will be recomputed after each iteration
        ///  of intrinsic optimization.
        ///  -   @ref cv::CALIB_CHECK_COND  The functions will check validity of condition number.
        ///  -   @ref cv::CALIB_FIX_SKEW  Skew coefficient (alpha) is set to zero and stay zero.
        ///  -   @ref cv::CALIB_FIX_K1,..., @ref cv::CALIB_FIX_K4 Selected distortion coefficients are set to zeros and stay
        ///  zero. They have no effect with @ref cv::CALIB_FIX_INTRINSIC, which keeps D1 and D2 as given.
        /// </param>
        /// <param name="criteria">
        /// Termination criteria for the iterative optimization algorithm.
        /// </param>
        public static double fisheye_stereoCalibrate(List<Mat> objectPoints, List<Mat> imagePoints1, List<Mat> imagePoints2, Mat K1, Mat D1, Mat K2, Mat D2, Size imageSize, Mat R, Mat T, List<Mat> rvecs, List<Mat> tvecs, int flags)
        {
            K1?.ThrowIfDisposed();
            D1?.ThrowIfDisposed();
            K2?.ThrowIfDisposed();
            D2?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            T?.ThrowIfDisposed();
            using Mat objectPoints_mat = Converters.vector_Mat_to_Mat(objectPoints);
            using Mat imagePoints1_mat = Converters.vector_Mat_to_Mat(imagePoints1);
            using Mat imagePoints2_mat = Converters.vector_Mat_to_Mat(imagePoints2);
            using Mat rvecs_mat = new Mat();
            using Mat tvecs_mat = new Mat();
            double retVal = calib_Calib_fisheye_1stereoCalibrate_11(objectPoints_mat._nativeObj, imagePoints1_mat._nativeObj, imagePoints2_mat._nativeObj, K1._nativeObj, D1._nativeObj, K2._nativeObj, D2._nativeObj, imageSize.width, imageSize.height, R._nativeObj, T._nativeObj, rvecs_mat._nativeObj, tvecs_mat._nativeObj, flags);
            Converters.Mat_to_vector_Mat(rvecs_mat, rvecs);
            Converters.Mat_to_vector_Mat(tvecs_mat, tvecs);
            return retVal;
        }

        /// <summary>
        ///  Performs stereo calibration
        /// </summary>
        /// <param name="objectPoints">
        /// Vector of vectors of the calibration pattern points.
        /// </param>
        /// <param name="imagePoints1">
        /// Vector of vectors of the projections of the calibration pattern points,
        ///  observed by the first camera.
        /// </param>
        /// <param name="imagePoints2">
        /// Vector of vectors of the projections of the calibration pattern points,
        ///  observed by the second camera.
        /// </param>
        /// <param name="K1">
        /// Input/output first camera intrinsic matrix:
        ///  \f$\vecthreethree{f_x^{(j)}}{0}{c_x^{(j)}}{0}{f_y^{(j)}}{c_y^{(j)}}{0}{0}{1}\f$ , \f$j = 0,\, 1\f$ . If
        ///  any of @ref cv::CALIB_USE_INTRINSIC_GUESS , @ref cv::CALIB_FIX_INTRINSIC are specified,
        ///  all of the matrix components must be initialized.
        /// </param>
        /// <param name="D1">
        /// Input/output vector of distortion coefficients \f$\distcoeffsfisheye\f$ of 4 elements.
        /// </param>
        /// <param name="K2">
        /// Input/output second camera intrinsic matrix. The parameter is similar to K1 .
        /// </param>
        /// <param name="D2">
        /// Input/output lens distortion coefficients for the second camera. The parameter is
        ///  similar to D1 .
        /// </param>
        /// <param name="imageSize">
        /// Size of the image used only to initialize camera intrinsic matrix.
        /// </param>
        /// <param name="R">
        /// Output rotation matrix between the 1st and the 2nd camera coordinate systems.
        /// </param>
        /// <param name="T">
        /// Output translation vector between the coordinate systems of the cameras.
        /// </param>
        /// <param name="rvecs">
        /// Output vector of rotation vectors ( @ref Rodrigues ) estimated for each pattern view in the
        ///  coordinate system of the first camera of the stereo pair (e.g. std::vector&lt;cv::Mat&gt;). More in detail, each
        ///  i-th rotation vector together with the corresponding i-th translation vector (see the next output parameter
        ///  description) brings the calibration pattern from the object coordinate space (in which object points are
        ///  specified) to the camera coordinate space of the first camera of the stereo pair. In more technical terms,
        ///  the tuple of the i-th rotation and translation vector performs a change of basis from object coordinate space
        ///  to camera coordinate space of the first camera of the stereo pair.
        /// </param>
        /// <param name="tvecs">
        /// Output vector of translation vectors estimated for each pattern view, see parameter description
        ///  of previous output parameter ( rvecs ).
        /// </param>
        /// <param name="flags">
        /// Different flags that may be zero or a combination of the following values:
        ///  -   @ref cv::CALIB_FIX_INTRINSIC  Fix K1, K2? and D1, D2? so that only R, T matrices
        ///  are estimated.
        ///  -   @ref cv::CALIB_USE_INTRINSIC_GUESS  K1, K2, D1, D2 contain valid initial values of
        ///  fx, fy, cx, cy, skew and k1..k4 that are optimized further. Otherwise, (cx, cy) is initially set to the image
        ///  center (imageSize is used), and \f$f_x = f_y = max(width,height)/2\f$.
        ///  -   @ref cv::CALIB_RECOMPUTE_EXTRINSIC  Extrinsic will be recomputed after each iteration
        ///  of intrinsic optimization.
        ///  -   @ref cv::CALIB_CHECK_COND  The functions will check validity of condition number.
        ///  -   @ref cv::CALIB_FIX_SKEW  Skew coefficient (alpha) is set to zero and stay zero.
        ///  -   @ref cv::CALIB_FIX_K1,..., @ref cv::CALIB_FIX_K4 Selected distortion coefficients are set to zeros and stay
        ///  zero. They have no effect with @ref cv::CALIB_FIX_INTRINSIC, which keeps D1 and D2 as given.
        /// </param>
        /// <param name="criteria">
        /// Termination criteria for the iterative optimization algorithm.
        /// </param>
        public static double fisheye_stereoCalibrate(List<Mat> objectPoints, List<Mat> imagePoints1, List<Mat> imagePoints2, Mat K1, Mat D1, Mat K2, Mat D2, Size imageSize, Mat R, Mat T, List<Mat> rvecs, List<Mat> tvecs)
        {
            K1?.ThrowIfDisposed();
            D1?.ThrowIfDisposed();
            K2?.ThrowIfDisposed();
            D2?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            T?.ThrowIfDisposed();
            using Mat objectPoints_mat = Converters.vector_Mat_to_Mat(objectPoints);
            using Mat imagePoints1_mat = Converters.vector_Mat_to_Mat(imagePoints1);
            using Mat imagePoints2_mat = Converters.vector_Mat_to_Mat(imagePoints2);
            using Mat rvecs_mat = new Mat();
            using Mat tvecs_mat = new Mat();
            double retVal = calib_Calib_fisheye_1stereoCalibrate_12(objectPoints_mat._nativeObj, imagePoints1_mat._nativeObj, imagePoints2_mat._nativeObj, K1._nativeObj, D1._nativeObj, K2._nativeObj, D2._nativeObj, imageSize.width, imageSize.height, R._nativeObj, T._nativeObj, rvecs_mat._nativeObj, tvecs_mat._nativeObj);
            Converters.Mat_to_vector_Mat(rvecs_mat, rvecs);
            Converters.Mat_to_vector_Mat(tvecs_mat, tvecs);
            return retVal;
        }

        //
        // C++:  double cv::fisheye::stereoCalibrate(vector_Mat objectPoints, vector_Mat imagePoints1, vector_Mat imagePoints2, Mat& K1, Mat& D1, Mat& K2, Mat& D2, Size imageSize, Mat& R, Mat& T, int flags = CALIB_FIX_INTRINSIC, TermCriteria criteria = TermCriteria(TermCriteria::COUNT + TermCriteria::EPS, 100, DBL_EPSILON))
        //

        public static double fisheye_stereoCalibrate(List<Mat> objectPoints, List<Mat> imagePoints1, List<Mat> imagePoints2, Mat K1, Mat D1, Mat K2, Mat D2, Size imageSize, Mat R, Mat T, int flags, TermCriteria criteria)
        {
            K1?.ThrowIfDisposed();
            D1?.ThrowIfDisposed();
            K2?.ThrowIfDisposed();
            D2?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            T?.ThrowIfDisposed();
            using Mat objectPoints_mat = Converters.vector_Mat_to_Mat(objectPoints);
            using Mat imagePoints1_mat = Converters.vector_Mat_to_Mat(imagePoints1);
            using Mat imagePoints2_mat = Converters.vector_Mat_to_Mat(imagePoints2);
            return calib_Calib_fisheye_1stereoCalibrate_13(objectPoints_mat._nativeObj, imagePoints1_mat._nativeObj, imagePoints2_mat._nativeObj, K1._nativeObj, D1._nativeObj, K2._nativeObj, D2._nativeObj, imageSize.width, imageSize.height, R._nativeObj, T._nativeObj, flags, criteria.type, criteria.maxCount, criteria.epsilon);

        }

        public static double fisheye_stereoCalibrate(List<Mat> objectPoints, List<Mat> imagePoints1, List<Mat> imagePoints2, Mat K1, Mat D1, Mat K2, Mat D2, Size imageSize, Mat R, Mat T, int flags)
        {
            K1?.ThrowIfDisposed();
            D1?.ThrowIfDisposed();
            K2?.ThrowIfDisposed();
            D2?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            T?.ThrowIfDisposed();
            using Mat objectPoints_mat = Converters.vector_Mat_to_Mat(objectPoints);
            using Mat imagePoints1_mat = Converters.vector_Mat_to_Mat(imagePoints1);
            using Mat imagePoints2_mat = Converters.vector_Mat_to_Mat(imagePoints2);
            return calib_Calib_fisheye_1stereoCalibrate_14(objectPoints_mat._nativeObj, imagePoints1_mat._nativeObj, imagePoints2_mat._nativeObj, K1._nativeObj, D1._nativeObj, K2._nativeObj, D2._nativeObj, imageSize.width, imageSize.height, R._nativeObj, T._nativeObj, flags);

        }

        public static double fisheye_stereoCalibrate(List<Mat> objectPoints, List<Mat> imagePoints1, List<Mat> imagePoints2, Mat K1, Mat D1, Mat K2, Mat D2, Size imageSize, Mat R, Mat T)
        {
            K1?.ThrowIfDisposed();
            D1?.ThrowIfDisposed();
            K2?.ThrowIfDisposed();
            D2?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            T?.ThrowIfDisposed();
            using Mat objectPoints_mat = Converters.vector_Mat_to_Mat(objectPoints);
            using Mat imagePoints1_mat = Converters.vector_Mat_to_Mat(imagePoints1);
            using Mat imagePoints2_mat = Converters.vector_Mat_to_Mat(imagePoints2);
            return calib_Calib_fisheye_1stereoCalibrate_15(objectPoints_mat._nativeObj, imagePoints1_mat._nativeObj, imagePoints2_mat._nativeObj, K1._nativeObj, D1._nativeObj, K2._nativeObj, D2._nativeObj, imageSize.width, imageSize.height, R._nativeObj, T._nativeObj);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:  Mat cv::initCameraMatrix2D(vector_vector_Point3f objectPoints, vector_vector_Point2f imagePoints, Size imageSize, double aspectRatio = 1.0)
        [DllImport(LIBNAME)]
        private static extern IntPtr calib_Calib_initCameraMatrix2D_10(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints_mat_nativeObj, double imageSize_width, double imageSize_height, double aspectRatio);
        [DllImport(LIBNAME)]
        private static extern IntPtr calib_Calib_initCameraMatrix2D_11(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints_mat_nativeObj, double imageSize_width, double imageSize_height);

        // C++:  double cv::calibrateCamera(vector_Mat objectPoints, vector_Mat imagePoints, Size imageSize, Mat& cameraMatrix, Mat& distCoeffs, vector_Mat& rvecs, vector_Mat& tvecs, Mat& stdDeviationsIntrinsics, Mat& stdDeviationsExtrinsics, Mat& perViewErrors, int flags = 0, TermCriteria criteria = TermCriteria( TermCriteria::COUNT + TermCriteria::EPS, 500, DBL_EPSILON))
        [DllImport(LIBNAME)]
        private static extern double calib_Calib_calibrateCameraExtended_10(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints_mat_nativeObj, double imageSize_width, double imageSize_height, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr rvecs_mat_nativeObj, IntPtr tvecs_mat_nativeObj, IntPtr stdDeviationsIntrinsics_nativeObj, IntPtr stdDeviationsExtrinsics_nativeObj, IntPtr perViewErrors_nativeObj, int flags, int criteria_type, int criteria_maxCount, double criteria_epsilon);
        [DllImport(LIBNAME)]
        private static extern double calib_Calib_calibrateCameraExtended_11(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints_mat_nativeObj, double imageSize_width, double imageSize_height, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr rvecs_mat_nativeObj, IntPtr tvecs_mat_nativeObj, IntPtr stdDeviationsIntrinsics_nativeObj, IntPtr stdDeviationsExtrinsics_nativeObj, IntPtr perViewErrors_nativeObj, int flags);
        [DllImport(LIBNAME)]
        private static extern double calib_Calib_calibrateCameraExtended_12(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints_mat_nativeObj, double imageSize_width, double imageSize_height, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr rvecs_mat_nativeObj, IntPtr tvecs_mat_nativeObj, IntPtr stdDeviationsIntrinsics_nativeObj, IntPtr stdDeviationsExtrinsics_nativeObj, IntPtr perViewErrors_nativeObj);

        // C++:  double cv::calibrateCamera(vector_Mat objectPoints, vector_Mat imagePoints, Size imageSize, Mat& cameraMatrix, Mat& distCoeffs, vector_Mat& rvecs, vector_Mat& tvecs, int flags = 0, TermCriteria criteria = TermCriteria( TermCriteria::COUNT + TermCriteria::EPS, 500, DBL_EPSILON))
        [DllImport(LIBNAME)]
        private static extern double calib_Calib_calibrateCamera_10(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints_mat_nativeObj, double imageSize_width, double imageSize_height, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr rvecs_mat_nativeObj, IntPtr tvecs_mat_nativeObj, int flags, int criteria_type, int criteria_maxCount, double criteria_epsilon);
        [DllImport(LIBNAME)]
        private static extern double calib_Calib_calibrateCamera_11(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints_mat_nativeObj, double imageSize_width, double imageSize_height, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr rvecs_mat_nativeObj, IntPtr tvecs_mat_nativeObj, int flags);
        [DllImport(LIBNAME)]
        private static extern double calib_Calib_calibrateCamera_12(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints_mat_nativeObj, double imageSize_width, double imageSize_height, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr rvecs_mat_nativeObj, IntPtr tvecs_mat_nativeObj);

        // C++:  double cv::calibrateCameraRO(vector_Mat objectPoints, vector_Mat imagePoints, Size imageSize, int iFixedPoint, Mat& cameraMatrix, Mat& distCoeffs, vector_Mat& rvecs, vector_Mat& tvecs, Mat& newObjPoints, Mat& stdDeviationsIntrinsics, Mat& stdDeviationsExtrinsics, Mat& stdDeviationsObjPoints, Mat& perViewErrors, int flags = 0, TermCriteria criteria = TermCriteria( TermCriteria::COUNT + TermCriteria::EPS, 500, DBL_EPSILON))
        [DllImport(LIBNAME)]
        private static extern double calib_Calib_calibrateCameraROExtended_10(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints_mat_nativeObj, double imageSize_width, double imageSize_height, int iFixedPoint, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr rvecs_mat_nativeObj, IntPtr tvecs_mat_nativeObj, IntPtr newObjPoints_nativeObj, IntPtr stdDeviationsIntrinsics_nativeObj, IntPtr stdDeviationsExtrinsics_nativeObj, IntPtr stdDeviationsObjPoints_nativeObj, IntPtr perViewErrors_nativeObj, int flags, int criteria_type, int criteria_maxCount, double criteria_epsilon);
        [DllImport(LIBNAME)]
        private static extern double calib_Calib_calibrateCameraROExtended_11(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints_mat_nativeObj, double imageSize_width, double imageSize_height, int iFixedPoint, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr rvecs_mat_nativeObj, IntPtr tvecs_mat_nativeObj, IntPtr newObjPoints_nativeObj, IntPtr stdDeviationsIntrinsics_nativeObj, IntPtr stdDeviationsExtrinsics_nativeObj, IntPtr stdDeviationsObjPoints_nativeObj, IntPtr perViewErrors_nativeObj, int flags);
        [DllImport(LIBNAME)]
        private static extern double calib_Calib_calibrateCameraROExtended_12(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints_mat_nativeObj, double imageSize_width, double imageSize_height, int iFixedPoint, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr rvecs_mat_nativeObj, IntPtr tvecs_mat_nativeObj, IntPtr newObjPoints_nativeObj, IntPtr stdDeviationsIntrinsics_nativeObj, IntPtr stdDeviationsExtrinsics_nativeObj, IntPtr stdDeviationsObjPoints_nativeObj, IntPtr perViewErrors_nativeObj);

        // C++:  double cv::calibrateCameraRO(vector_Mat objectPoints, vector_Mat imagePoints, Size imageSize, int iFixedPoint, Mat& cameraMatrix, Mat& distCoeffs, vector_Mat& rvecs, vector_Mat& tvecs, Mat& newObjPoints, int flags = 0, TermCriteria criteria = TermCriteria( TermCriteria::COUNT + TermCriteria::EPS, 500, DBL_EPSILON))
        [DllImport(LIBNAME)]
        private static extern double calib_Calib_calibrateCameraRO_10(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints_mat_nativeObj, double imageSize_width, double imageSize_height, int iFixedPoint, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr rvecs_mat_nativeObj, IntPtr tvecs_mat_nativeObj, IntPtr newObjPoints_nativeObj, int flags, int criteria_type, int criteria_maxCount, double criteria_epsilon);
        [DllImport(LIBNAME)]
        private static extern double calib_Calib_calibrateCameraRO_11(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints_mat_nativeObj, double imageSize_width, double imageSize_height, int iFixedPoint, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr rvecs_mat_nativeObj, IntPtr tvecs_mat_nativeObj, IntPtr newObjPoints_nativeObj, int flags);
        [DllImport(LIBNAME)]
        private static extern double calib_Calib_calibrateCameraRO_12(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints_mat_nativeObj, double imageSize_width, double imageSize_height, int iFixedPoint, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr rvecs_mat_nativeObj, IntPtr tvecs_mat_nativeObj, IntPtr newObjPoints_nativeObj);

        // C++:  double cv::stereoCalibrate(vector_Mat objectPoints, vector_Mat imagePoints1, vector_Mat imagePoints2, Mat& cameraMatrix1, Mat& distCoeffs1, Mat& cameraMatrix2, Mat& distCoeffs2, Size imageSize, Mat& R, Mat& T, Mat& E, Mat& F, vector_Mat& rvecs, vector_Mat& tvecs, Mat& perViewErrors, int flags = CALIB_FIX_INTRINSIC, TermCriteria criteria = TermCriteria(TermCriteria::COUNT+TermCriteria::EPS, 100, 1e-6))
        [DllImport(LIBNAME)]
        private static extern double calib_Calib_stereoCalibrateExtended_10(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints1_mat_nativeObj, IntPtr imagePoints2_mat_nativeObj, IntPtr cameraMatrix1_nativeObj, IntPtr distCoeffs1_nativeObj, IntPtr cameraMatrix2_nativeObj, IntPtr distCoeffs2_nativeObj, double imageSize_width, double imageSize_height, IntPtr R_nativeObj, IntPtr T_nativeObj, IntPtr E_nativeObj, IntPtr F_nativeObj, IntPtr rvecs_mat_nativeObj, IntPtr tvecs_mat_nativeObj, IntPtr perViewErrors_nativeObj, int flags, int criteria_type, int criteria_maxCount, double criteria_epsilon);
        [DllImport(LIBNAME)]
        private static extern double calib_Calib_stereoCalibrateExtended_11(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints1_mat_nativeObj, IntPtr imagePoints2_mat_nativeObj, IntPtr cameraMatrix1_nativeObj, IntPtr distCoeffs1_nativeObj, IntPtr cameraMatrix2_nativeObj, IntPtr distCoeffs2_nativeObj, double imageSize_width, double imageSize_height, IntPtr R_nativeObj, IntPtr T_nativeObj, IntPtr E_nativeObj, IntPtr F_nativeObj, IntPtr rvecs_mat_nativeObj, IntPtr tvecs_mat_nativeObj, IntPtr perViewErrors_nativeObj, int flags);
        [DllImport(LIBNAME)]
        private static extern double calib_Calib_stereoCalibrateExtended_12(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints1_mat_nativeObj, IntPtr imagePoints2_mat_nativeObj, IntPtr cameraMatrix1_nativeObj, IntPtr distCoeffs1_nativeObj, IntPtr cameraMatrix2_nativeObj, IntPtr distCoeffs2_nativeObj, double imageSize_width, double imageSize_height, IntPtr R_nativeObj, IntPtr T_nativeObj, IntPtr E_nativeObj, IntPtr F_nativeObj, IntPtr rvecs_mat_nativeObj, IntPtr tvecs_mat_nativeObj, IntPtr perViewErrors_nativeObj);

        // C++:  double cv::stereoCalibrate(vector_Mat objectPoints, vector_Mat imagePoints1, vector_Mat imagePoints2, Mat& cameraMatrix1, Mat& distCoeffs1, Mat& cameraMatrix2, Mat& distCoeffs2, Size imageSize, Mat& R, Mat& T, Mat& E, Mat& F, int flags = CALIB_FIX_INTRINSIC, TermCriteria criteria = TermCriteria(TermCriteria::COUNT+TermCriteria::EPS, 100, 1e-6))
        [DllImport(LIBNAME)]
        private static extern double calib_Calib_stereoCalibrate_10(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints1_mat_nativeObj, IntPtr imagePoints2_mat_nativeObj, IntPtr cameraMatrix1_nativeObj, IntPtr distCoeffs1_nativeObj, IntPtr cameraMatrix2_nativeObj, IntPtr distCoeffs2_nativeObj, double imageSize_width, double imageSize_height, IntPtr R_nativeObj, IntPtr T_nativeObj, IntPtr E_nativeObj, IntPtr F_nativeObj, int flags, int criteria_type, int criteria_maxCount, double criteria_epsilon);
        [DllImport(LIBNAME)]
        private static extern double calib_Calib_stereoCalibrate_11(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints1_mat_nativeObj, IntPtr imagePoints2_mat_nativeObj, IntPtr cameraMatrix1_nativeObj, IntPtr distCoeffs1_nativeObj, IntPtr cameraMatrix2_nativeObj, IntPtr distCoeffs2_nativeObj, double imageSize_width, double imageSize_height, IntPtr R_nativeObj, IntPtr T_nativeObj, IntPtr E_nativeObj, IntPtr F_nativeObj, int flags);
        [DllImport(LIBNAME)]
        private static extern double calib_Calib_stereoCalibrate_12(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints1_mat_nativeObj, IntPtr imagePoints2_mat_nativeObj, IntPtr cameraMatrix1_nativeObj, IntPtr distCoeffs1_nativeObj, IntPtr cameraMatrix2_nativeObj, IntPtr distCoeffs2_nativeObj, double imageSize_width, double imageSize_height, IntPtr R_nativeObj, IntPtr T_nativeObj, IntPtr E_nativeObj, IntPtr F_nativeObj);

        // C++:  double cv::stereoCalibrate(vector_Mat objectPoints, vector_Mat imagePoints1, vector_Mat imagePoints2, Mat& cameraMatrix1, Mat& distCoeffs1, Mat& cameraMatrix2, Mat& distCoeffs2, Size imageSize, Mat& R, Mat& T, Mat& E, Mat& F, Mat& perViewErrors, int flags = CALIB_FIX_INTRINSIC, TermCriteria criteria = TermCriteria(TermCriteria::COUNT+TermCriteria::EPS, 30, 1e-6))
        [DllImport(LIBNAME)]
        private static extern double calib_Calib_stereoCalibrate_13(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints1_mat_nativeObj, IntPtr imagePoints2_mat_nativeObj, IntPtr cameraMatrix1_nativeObj, IntPtr distCoeffs1_nativeObj, IntPtr cameraMatrix2_nativeObj, IntPtr distCoeffs2_nativeObj, double imageSize_width, double imageSize_height, IntPtr R_nativeObj, IntPtr T_nativeObj, IntPtr E_nativeObj, IntPtr F_nativeObj, IntPtr perViewErrors_nativeObj, int flags, int criteria_type, int criteria_maxCount, double criteria_epsilon);
        [DllImport(LIBNAME)]
        private static extern double calib_Calib_stereoCalibrate_14(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints1_mat_nativeObj, IntPtr imagePoints2_mat_nativeObj, IntPtr cameraMatrix1_nativeObj, IntPtr distCoeffs1_nativeObj, IntPtr cameraMatrix2_nativeObj, IntPtr distCoeffs2_nativeObj, double imageSize_width, double imageSize_height, IntPtr R_nativeObj, IntPtr T_nativeObj, IntPtr E_nativeObj, IntPtr F_nativeObj, IntPtr perViewErrors_nativeObj, int flags);
        [DllImport(LIBNAME)]
        private static extern double calib_Calib_stereoCalibrate_15(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints1_mat_nativeObj, IntPtr imagePoints2_mat_nativeObj, IntPtr cameraMatrix1_nativeObj, IntPtr distCoeffs1_nativeObj, IntPtr cameraMatrix2_nativeObj, IntPtr distCoeffs2_nativeObj, double imageSize_width, double imageSize_height, IntPtr R_nativeObj, IntPtr T_nativeObj, IntPtr E_nativeObj, IntPtr F_nativeObj, IntPtr perViewErrors_nativeObj);

        // C++:  double cv::registerCameras(vector_Mat objectPoints1, vector_Mat objectPoints2, vector_Mat imagePoints1, vector_Mat imagePoints2, Mat cameraMatrix1, Mat distCoeffs1, CameraModel cameraModel1, Mat cameraMatrix2, Mat distCoeffs2, CameraModel cameraModel2, Mat& R, Mat& T, Mat& E, Mat& F, vector_Mat& rvecs, vector_Mat& tvecs, Mat& perViewErrors, int flags = 0, TermCriteria criteria = TermCriteria(TermCriteria::COUNT+TermCriteria::EPS, 100, 1e-6))
        [DllImport(LIBNAME)]
        private static extern double calib_Calib_registerCamerasExtended_10(IntPtr objectPoints1_mat_nativeObj, IntPtr objectPoints2_mat_nativeObj, IntPtr imagePoints1_mat_nativeObj, IntPtr imagePoints2_mat_nativeObj, IntPtr cameraMatrix1_nativeObj, IntPtr distCoeffs1_nativeObj, int cameraModel1, IntPtr cameraMatrix2_nativeObj, IntPtr distCoeffs2_nativeObj, int cameraModel2, IntPtr R_nativeObj, IntPtr T_nativeObj, IntPtr E_nativeObj, IntPtr F_nativeObj, IntPtr rvecs_mat_nativeObj, IntPtr tvecs_mat_nativeObj, IntPtr perViewErrors_nativeObj, int flags, int criteria_type, int criteria_maxCount, double criteria_epsilon);
        [DllImport(LIBNAME)]
        private static extern double calib_Calib_registerCamerasExtended_11(IntPtr objectPoints1_mat_nativeObj, IntPtr objectPoints2_mat_nativeObj, IntPtr imagePoints1_mat_nativeObj, IntPtr imagePoints2_mat_nativeObj, IntPtr cameraMatrix1_nativeObj, IntPtr distCoeffs1_nativeObj, int cameraModel1, IntPtr cameraMatrix2_nativeObj, IntPtr distCoeffs2_nativeObj, int cameraModel2, IntPtr R_nativeObj, IntPtr T_nativeObj, IntPtr E_nativeObj, IntPtr F_nativeObj, IntPtr rvecs_mat_nativeObj, IntPtr tvecs_mat_nativeObj, IntPtr perViewErrors_nativeObj, int flags);
        [DllImport(LIBNAME)]
        private static extern double calib_Calib_registerCamerasExtended_12(IntPtr objectPoints1_mat_nativeObj, IntPtr objectPoints2_mat_nativeObj, IntPtr imagePoints1_mat_nativeObj, IntPtr imagePoints2_mat_nativeObj, IntPtr cameraMatrix1_nativeObj, IntPtr distCoeffs1_nativeObj, int cameraModel1, IntPtr cameraMatrix2_nativeObj, IntPtr distCoeffs2_nativeObj, int cameraModel2, IntPtr R_nativeObj, IntPtr T_nativeObj, IntPtr E_nativeObj, IntPtr F_nativeObj, IntPtr rvecs_mat_nativeObj, IntPtr tvecs_mat_nativeObj, IntPtr perViewErrors_nativeObj);

        // C++:  double cv::registerCameras(vector_Mat objectPoints1, vector_Mat objectPoints2, vector_Mat imagePoints1, vector_Mat imagePoints2, Mat cameraMatrix1, Mat distCoeffs1, CameraModel cameraModel1, Mat cameraMatrix2, Mat distCoeffs2, CameraModel cameraModel2, Mat& R, Mat& T, Mat& E, Mat& F, Mat& perViewErrors, int flags = 0, TermCriteria criteria = TermCriteria(TermCriteria::COUNT+TermCriteria::EPS, 100, 1e-6))
        [DllImport(LIBNAME)]
        private static extern double calib_Calib_registerCameras_10(IntPtr objectPoints1_mat_nativeObj, IntPtr objectPoints2_mat_nativeObj, IntPtr imagePoints1_mat_nativeObj, IntPtr imagePoints2_mat_nativeObj, IntPtr cameraMatrix1_nativeObj, IntPtr distCoeffs1_nativeObj, int cameraModel1, IntPtr cameraMatrix2_nativeObj, IntPtr distCoeffs2_nativeObj, int cameraModel2, IntPtr R_nativeObj, IntPtr T_nativeObj, IntPtr E_nativeObj, IntPtr F_nativeObj, IntPtr perViewErrors_nativeObj, int flags, int criteria_type, int criteria_maxCount, double criteria_epsilon);
        [DllImport(LIBNAME)]
        private static extern double calib_Calib_registerCameras_11(IntPtr objectPoints1_mat_nativeObj, IntPtr objectPoints2_mat_nativeObj, IntPtr imagePoints1_mat_nativeObj, IntPtr imagePoints2_mat_nativeObj, IntPtr cameraMatrix1_nativeObj, IntPtr distCoeffs1_nativeObj, int cameraModel1, IntPtr cameraMatrix2_nativeObj, IntPtr distCoeffs2_nativeObj, int cameraModel2, IntPtr R_nativeObj, IntPtr T_nativeObj, IntPtr E_nativeObj, IntPtr F_nativeObj, IntPtr perViewErrors_nativeObj, int flags);
        [DllImport(LIBNAME)]
        private static extern double calib_Calib_registerCameras_12(IntPtr objectPoints1_mat_nativeObj, IntPtr objectPoints2_mat_nativeObj, IntPtr imagePoints1_mat_nativeObj, IntPtr imagePoints2_mat_nativeObj, IntPtr cameraMatrix1_nativeObj, IntPtr distCoeffs1_nativeObj, int cameraModel1, IntPtr cameraMatrix2_nativeObj, IntPtr distCoeffs2_nativeObj, int cameraModel2, IntPtr R_nativeObj, IntPtr T_nativeObj, IntPtr E_nativeObj, IntPtr F_nativeObj, IntPtr perViewErrors_nativeObj);

        // C++:  void cv::calibrateHandEye(vector_Mat R_gripper2base, vector_Mat t_gripper2base, vector_Mat R_target2cam, vector_Mat t_target2cam, Mat& R_cam2gripper, Mat& t_cam2gripper, HandEyeCalibrationMethod method = CALIB_HAND_EYE_TSAI)
        [DllImport(LIBNAME)]
        private static extern void calib_Calib_calibrateHandEye_10(IntPtr R_gripper2base_mat_nativeObj, IntPtr t_gripper2base_mat_nativeObj, IntPtr R_target2cam_mat_nativeObj, IntPtr t_target2cam_mat_nativeObj, IntPtr R_cam2gripper_nativeObj, IntPtr t_cam2gripper_nativeObj, int method);
        [DllImport(LIBNAME)]
        private static extern void calib_Calib_calibrateHandEye_11(IntPtr R_gripper2base_mat_nativeObj, IntPtr t_gripper2base_mat_nativeObj, IntPtr R_target2cam_mat_nativeObj, IntPtr t_target2cam_mat_nativeObj, IntPtr R_cam2gripper_nativeObj, IntPtr t_cam2gripper_nativeObj);

        // C++:  void cv::calibrateRobotWorldHandEye(vector_Mat R_world2cam, vector_Mat t_world2cam, vector_Mat R_base2gripper, vector_Mat t_base2gripper, Mat& R_base2world, Mat& t_base2world, Mat& R_gripper2cam, Mat& t_gripper2cam, RobotWorldHandEyeCalibrationMethod method = CALIB_ROBOT_WORLD_HAND_EYE_SHAH)
        [DllImport(LIBNAME)]
        private static extern void calib_Calib_calibrateRobotWorldHandEye_10(IntPtr R_world2cam_mat_nativeObj, IntPtr t_world2cam_mat_nativeObj, IntPtr R_base2gripper_mat_nativeObj, IntPtr t_base2gripper_mat_nativeObj, IntPtr R_base2world_nativeObj, IntPtr t_base2world_nativeObj, IntPtr R_gripper2cam_nativeObj, IntPtr t_gripper2cam_nativeObj, int method);
        [DllImport(LIBNAME)]
        private static extern void calib_Calib_calibrateRobotWorldHandEye_11(IntPtr R_world2cam_mat_nativeObj, IntPtr t_world2cam_mat_nativeObj, IntPtr R_base2gripper_mat_nativeObj, IntPtr t_base2gripper_mat_nativeObj, IntPtr R_base2world_nativeObj, IntPtr t_base2world_nativeObj, IntPtr R_gripper2cam_nativeObj, IntPtr t_gripper2cam_nativeObj);

        // C++:  double cv::fisheye::calibrate(vector_Mat objectPoints, vector_Mat imagePoints, Size image_size, Mat& K, Mat& D, vector_Mat& rvecs, vector_Mat& tvecs, int flags = 0, TermCriteria criteria = TermCriteria(TermCriteria::COUNT + TermCriteria::EPS, 100, DBL_EPSILON))
        [DllImport(LIBNAME)]
        private static extern double calib_Calib_fisheye_1calibrate_10(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints_mat_nativeObj, double image_size_width, double image_size_height, IntPtr K_nativeObj, IntPtr D_nativeObj, IntPtr rvecs_mat_nativeObj, IntPtr tvecs_mat_nativeObj, int flags, int criteria_type, int criteria_maxCount, double criteria_epsilon);
        [DllImport(LIBNAME)]
        private static extern double calib_Calib_fisheye_1calibrate_11(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints_mat_nativeObj, double image_size_width, double image_size_height, IntPtr K_nativeObj, IntPtr D_nativeObj, IntPtr rvecs_mat_nativeObj, IntPtr tvecs_mat_nativeObj, int flags);
        [DllImport(LIBNAME)]
        private static extern double calib_Calib_fisheye_1calibrate_12(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints_mat_nativeObj, double image_size_width, double image_size_height, IntPtr K_nativeObj, IntPtr D_nativeObj, IntPtr rvecs_mat_nativeObj, IntPtr tvecs_mat_nativeObj);

        // C++:  double cv::fisheye::stereoCalibrate(vector_Mat objectPoints, vector_Mat imagePoints1, vector_Mat imagePoints2, Mat& K1, Mat& D1, Mat& K2, Mat& D2, Size imageSize, Mat& R, Mat& T, vector_Mat& rvecs, vector_Mat& tvecs, int flags = CALIB_FIX_INTRINSIC, TermCriteria criteria = TermCriteria(TermCriteria::COUNT + TermCriteria::EPS, 100, DBL_EPSILON))
        [DllImport(LIBNAME)]
        private static extern double calib_Calib_fisheye_1stereoCalibrate_10(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints1_mat_nativeObj, IntPtr imagePoints2_mat_nativeObj, IntPtr K1_nativeObj, IntPtr D1_nativeObj, IntPtr K2_nativeObj, IntPtr D2_nativeObj, double imageSize_width, double imageSize_height, IntPtr R_nativeObj, IntPtr T_nativeObj, IntPtr rvecs_mat_nativeObj, IntPtr tvecs_mat_nativeObj, int flags, int criteria_type, int criteria_maxCount, double criteria_epsilon);
        [DllImport(LIBNAME)]
        private static extern double calib_Calib_fisheye_1stereoCalibrate_11(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints1_mat_nativeObj, IntPtr imagePoints2_mat_nativeObj, IntPtr K1_nativeObj, IntPtr D1_nativeObj, IntPtr K2_nativeObj, IntPtr D2_nativeObj, double imageSize_width, double imageSize_height, IntPtr R_nativeObj, IntPtr T_nativeObj, IntPtr rvecs_mat_nativeObj, IntPtr tvecs_mat_nativeObj, int flags);
        [DllImport(LIBNAME)]
        private static extern double calib_Calib_fisheye_1stereoCalibrate_12(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints1_mat_nativeObj, IntPtr imagePoints2_mat_nativeObj, IntPtr K1_nativeObj, IntPtr D1_nativeObj, IntPtr K2_nativeObj, IntPtr D2_nativeObj, double imageSize_width, double imageSize_height, IntPtr R_nativeObj, IntPtr T_nativeObj, IntPtr rvecs_mat_nativeObj, IntPtr tvecs_mat_nativeObj);

        // C++:  double cv::fisheye::stereoCalibrate(vector_Mat objectPoints, vector_Mat imagePoints1, vector_Mat imagePoints2, Mat& K1, Mat& D1, Mat& K2, Mat& D2, Size imageSize, Mat& R, Mat& T, int flags = CALIB_FIX_INTRINSIC, TermCriteria criteria = TermCriteria(TermCriteria::COUNT + TermCriteria::EPS, 100, DBL_EPSILON))
        [DllImport(LIBNAME)]
        private static extern double calib_Calib_fisheye_1stereoCalibrate_13(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints1_mat_nativeObj, IntPtr imagePoints2_mat_nativeObj, IntPtr K1_nativeObj, IntPtr D1_nativeObj, IntPtr K2_nativeObj, IntPtr D2_nativeObj, double imageSize_width, double imageSize_height, IntPtr R_nativeObj, IntPtr T_nativeObj, int flags, int criteria_type, int criteria_maxCount, double criteria_epsilon);
        [DllImport(LIBNAME)]
        private static extern double calib_Calib_fisheye_1stereoCalibrate_14(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints1_mat_nativeObj, IntPtr imagePoints2_mat_nativeObj, IntPtr K1_nativeObj, IntPtr D1_nativeObj, IntPtr K2_nativeObj, IntPtr D2_nativeObj, double imageSize_width, double imageSize_height, IntPtr R_nativeObj, IntPtr T_nativeObj, int flags);
        [DllImport(LIBNAME)]
        private static extern double calib_Calib_fisheye_1stereoCalibrate_15(IntPtr objectPoints_mat_nativeObj, IntPtr imagePoints1_mat_nativeObj, IntPtr imagePoints2_mat_nativeObj, IntPtr K1_nativeObj, IntPtr D1_nativeObj, IntPtr K2_nativeObj, IntPtr D2_nativeObj, double imageSize_width, double imageSize_height, IntPtr R_nativeObj, IntPtr T_nativeObj);

    }
}
