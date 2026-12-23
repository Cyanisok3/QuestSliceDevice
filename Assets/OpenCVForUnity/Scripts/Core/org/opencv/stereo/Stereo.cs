
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.StereoModule
{
    // C++: class Stereo

    public partial class Stereo
    {

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int STEREO_ZERO_DISPARITY = 0x00400;

        //
        // C++:  void cv::stereoRectify(Mat cameraMatrix1, Mat distCoeffs1, Mat cameraMatrix2, Mat distCoeffs2, Size imageSize, Mat R, Mat T, Mat& R1, Mat& R2, Mat& P1, Mat& P2, Mat& Q, int flags = STEREO_ZERO_DISPARITY, double alpha = -1, Size newImageSize = Size(), Rect* validPixROI1 = 0, Rect* validPixROI2 = 0)
        //

        /// <summary>
        ///  Computes rectification transforms for each head of a calibrated stereo camera.
        /// </summary>
        /// <param name="cameraMatrix1">
        /// First camera intrinsic matrix.
        /// </param>
        /// <param name="distCoeffs1">
        /// First camera distortion parameters.
        /// </param>
        /// <param name="cameraMatrix2">
        /// Second camera intrinsic matrix.
        /// </param>
        /// <param name="distCoeffs2">
        /// Second camera distortion parameters.
        /// </param>
        /// <param name="imageSize">
        /// Size of the image used for stereo calibration.
        /// </param>
        /// <param name="R">
        /// Rotation matrix from the coordinate system of the first camera to the second camera,
        ///  see @ref stereoCalibrate.
        /// </param>
        /// <param name="T">
        /// Translation vector from the coordinate system of the first camera to the second camera,
        ///  see @ref stereoCalibrate.
        /// </param>
        /// <param name="R1">
        /// Output 3x3 rectification transform (rotation matrix) for the first camera. This matrix
        ///  brings points given in the unrectified first camera's coordinate system to points in the rectified
        ///  first camera's coordinate system. In more technical terms, it performs a change of basis from the
        ///  unrectified first camera's coordinate system to the rectified first camera's coordinate system.
        /// </param>
        /// <param name="R2">
        /// Output 3x3 rectification transform (rotation matrix) for the second camera. This matrix
        ///  brings points given in the unrectified second camera's coordinate system to points in the rectified
        ///  second camera's coordinate system. In more technical terms, it performs a change of basis from the
        ///  unrectified second camera's coordinate system to the rectified second camera's coordinate system.
        /// </param>
        /// <param name="P1">
        /// Output 3x4 projection matrix in the new (rectified) coordinate systems for the first
        ///  camera, i.e. it projects points given in the rectified first camera coordinate system into the
        ///  rectified first camera's image.
        /// </param>
        /// <param name="P2">
        /// Output 3x4 projection matrix in the new (rectified) coordinate systems for the second
        ///  camera, i.e. it projects points given in the rectified first camera coordinate system into the
        ///  rectified second camera's image.
        /// </param>
        /// <param name="Q">
        /// Output \f$4 \times 4\f$ disparity-to-depth mapping matrix (see @ref reprojectImageTo3D).
        /// </param>
        /// <param name="flags">
        /// Operation flags that may be zero or @ref STEREO_ZERO_DISPARITY . If the flag is set,
        ///  the function makes the principal points of each camera have the same pixel coordinates in the
        ///  rectified views. And if the flag is not set, the function may still shift the images in the
        ///  horizontal or vertical direction (depending on the orientation of epipolar lines) to maximize the
        ///  useful image area.
        /// </param>
        /// <param name="alpha">
        /// Free scaling parameter. If it is -1 or absent, the function performs the default
        ///  scaling. Otherwise, the parameter should be between 0 and 1. alpha=0 means that the rectified
        ///  images are zoomed and shifted so that only valid pixels are visible (no black areas after
        ///  rectification). alpha=1 means that the rectified image is decimated and shifted so that all the
        ///  pixels from the original images from the cameras are retained in the rectified images (no source
        ///  image pixels are lost). Any intermediate value yields an intermediate result between
        ///  those two extreme cases.
        /// </param>
        /// <param name="newImageSize">
        /// New image resolution after rectification. The same size should be passed to
        ///  #initUndistortRectifyMap (see the stereo_calib.cpp sample in OpenCV samples directory). When (0,0)
        ///  is passed (default), it is set to the original imageSize . Setting it to a larger value can help you
        ///  preserve details in the original image, especially when there is a big radial distortion.
        /// </param>
        /// <param name="validPixROI1">
        /// Optional output rectangles inside the rectified images where all the pixels
        ///  are valid. If alpha=0 , the ROIs cover the whole images. Otherwise, they are likely to be smaller
        ///  (see the picture below).
        /// </param>
        /// <param name="validPixROI2">
        /// Optional output rectangles inside the rectified images where all the pixels
        ///  are valid. If alpha=0 , the ROIs cover the whole images. Otherwise, they are likely to be smaller
        ///  (see the picture below).
        /// </param>
        /// <remarks>
        ///  The function computes the rotation matrices for each camera that (virtually) make both camera image
        ///  planes the same plane. Consequently, this makes all the epipolar lines parallel and thus simplifies
        ///  the dense stereo correspondence problem. The function takes the matrices computed by #stereoCalibrate
        ///  as input. As output, it provides two rotation matrices and also two projection matrices in the new
        ///  coordinates. The function distinguishes the following two cases:
        ///  
        ///  -   **Horizontal stereo**: the first and the second camera views are shifted relative to each other
        ///      mainly along the x-axis (with possible small vertical shift). In the rectified images, the
        ///      corresponding epipolar lines in the left and right cameras are horizontal and have the same
        ///      y-coordinate. P1 and P2 look like:
        ///  
        ///      \f[\texttt{P1} = \begin{bmatrix}
        ///                          f & 0 & cx_1 & 0 \\
        ///                          0 & f & cy & 0 \\
        ///                          0 & 0 & 1 & 0
        ///                       \end{bmatrix}\f]
        ///  
        ///      \f[\texttt{P2} = \begin{bmatrix}
        ///                          f & 0 & cx_2 & T_x \cdot f \\
        ///                          0 & f & cy & 0 \\
        ///                          0 & 0 & 1 & 0
        ///                       \end{bmatrix} ,\f]
        ///  
        ///      \f[\texttt{Q} = \begin{bmatrix}
        ///                          1 & 0 & 0 & -cx_1 \\
        ///                          0 & 1 & 0 & -cy \\
        ///                          0 & 0 & 0 & f \\
        ///                          0 & 0 & -\frac{1}{T_x} & \frac{cx_1 - cx_2}{T_x}
        ///                      \end{bmatrix} \f]
        ///  
        ///      where \f$T_x\f$ is a horizontal shift between the cameras and \f$cx_1=cx_2\f$ if
        ///      @ref STEREO_ZERO_DISPARITY is set.
        ///  
        ///  -   **Vertical stereo**: the first and the second camera views are shifted relative to each other
        ///      mainly in the vertical direction (and probably a bit in the horizontal direction too). The epipolar
        ///      lines in the rectified images are vertical and have the same x-coordinate. P1 and P2 look like:
        ///  
        ///      \f[\texttt{P1} = \begin{bmatrix}
        ///                          f & 0 & cx & 0 \\
        ///                          0 & f & cy_1 & 0 \\
        ///                          0 & 0 & 1 & 0
        ///                       \end{bmatrix}\f]
        ///  
        ///      \f[\texttt{P2} = \begin{bmatrix}
        ///                          f & 0 & cx & 0 \\
        ///                          0 & f & cy_2 & T_y \cdot f \\
        ///                          0 & 0 & 1 & 0
        ///                       \end{bmatrix},\f]
        ///  
        ///      \f[\texttt{Q} = \begin{bmatrix}
        ///                          1 & 0 & 0 & -cx \\
        ///                          0 & 1 & 0 & -cy_1 \\
        ///                          0 & 0 & 0 & f \\
        ///                          0 & 0 & -\frac{1}{T_y} & \frac{cy_1 - cy_2}{T_y}
        ///                      \end{bmatrix} \f]
        ///  
        ///      where \f$T_y\f$ is a vertical shift between the cameras and \f$cy_1=cy_2\f$ if
        ///      @ref STEREO_ZERO_DISPARITY is set.
        ///  
        ///  As you can see, the first three columns of P1 and P2 will effectively be the new "rectified" camera
        ///  matrices. The matrices, together with R1 and R2 , can then be passed to #initUndistortRectifyMap to
        ///  initialize the rectification map for each camera.
        ///  
        ///  See below the screenshot from the stereo_calib.cpp sample. Some red horizontal lines pass through
        ///  the corresponding image regions. This means that the images are well rectified, which is what most
        ///  stereo correspondence algorithms rely on. The green rectangles are roi1 and roi2 . You see that
        ///  their interiors are all valid pixels.
        ///  
        ///  ![image](pics/stereo_undistort.jpg)
        /// </remarks>
        public static void stereoRectify(Mat cameraMatrix1, Mat distCoeffs1, Mat cameraMatrix2, Mat distCoeffs2, Size imageSize, Mat R, Mat T, Mat R1, Mat R2, Mat P1, Mat P2, Mat Q, int flags, double alpha, Size newImageSize, Rect validPixROI1, Rect validPixROI2)
        {
            cameraMatrix1?.ThrowIfDisposed();
            distCoeffs1?.ThrowIfDisposed();
            cameraMatrix2?.ThrowIfDisposed();
            distCoeffs2?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            T?.ThrowIfDisposed();
            R1?.ThrowIfDisposed();
            R2?.ThrowIfDisposed();
            P1?.ThrowIfDisposed();
            P2?.ThrowIfDisposed();
            Q?.ThrowIfDisposed();
            double[] validPixROI1_out = new double[4];
            double[] validPixROI2_out = new double[4];
            stereo_Stereo_stereoRectify_10(cameraMatrix1._nativeObj, distCoeffs1._nativeObj, cameraMatrix2._nativeObj, distCoeffs2._nativeObj, imageSize.width, imageSize.height, R._nativeObj, T._nativeObj, R1._nativeObj, R2._nativeObj, P1._nativeObj, P2._nativeObj, Q._nativeObj, flags, alpha, newImageSize.width, newImageSize.height, validPixROI1_out, validPixROI2_out);
            if (validPixROI1 != null) { validPixROI1.x = (int)validPixROI1_out[0]; validPixROI1.y = (int)validPixROI1_out[1]; validPixROI1.width = (int)validPixROI1_out[2]; validPixROI1.height = (int)validPixROI1_out[3]; }
            if (validPixROI2 != null) { validPixROI2.x = (int)validPixROI2_out[0]; validPixROI2.y = (int)validPixROI2_out[1]; validPixROI2.width = (int)validPixROI2_out[2]; validPixROI2.height = (int)validPixROI2_out[3]; }
        }

        /// <summary>
        ///  Computes rectification transforms for each head of a calibrated stereo camera.
        /// </summary>
        /// <param name="cameraMatrix1">
        /// First camera intrinsic matrix.
        /// </param>
        /// <param name="distCoeffs1">
        /// First camera distortion parameters.
        /// </param>
        /// <param name="cameraMatrix2">
        /// Second camera intrinsic matrix.
        /// </param>
        /// <param name="distCoeffs2">
        /// Second camera distortion parameters.
        /// </param>
        /// <param name="imageSize">
        /// Size of the image used for stereo calibration.
        /// </param>
        /// <param name="R">
        /// Rotation matrix from the coordinate system of the first camera to the second camera,
        ///  see @ref stereoCalibrate.
        /// </param>
        /// <param name="T">
        /// Translation vector from the coordinate system of the first camera to the second camera,
        ///  see @ref stereoCalibrate.
        /// </param>
        /// <param name="R1">
        /// Output 3x3 rectification transform (rotation matrix) for the first camera. This matrix
        ///  brings points given in the unrectified first camera's coordinate system to points in the rectified
        ///  first camera's coordinate system. In more technical terms, it performs a change of basis from the
        ///  unrectified first camera's coordinate system to the rectified first camera's coordinate system.
        /// </param>
        /// <param name="R2">
        /// Output 3x3 rectification transform (rotation matrix) for the second camera. This matrix
        ///  brings points given in the unrectified second camera's coordinate system to points in the rectified
        ///  second camera's coordinate system. In more technical terms, it performs a change of basis from the
        ///  unrectified second camera's coordinate system to the rectified second camera's coordinate system.
        /// </param>
        /// <param name="P1">
        /// Output 3x4 projection matrix in the new (rectified) coordinate systems for the first
        ///  camera, i.e. it projects points given in the rectified first camera coordinate system into the
        ///  rectified first camera's image.
        /// </param>
        /// <param name="P2">
        /// Output 3x4 projection matrix in the new (rectified) coordinate systems for the second
        ///  camera, i.e. it projects points given in the rectified first camera coordinate system into the
        ///  rectified second camera's image.
        /// </param>
        /// <param name="Q">
        /// Output \f$4 \times 4\f$ disparity-to-depth mapping matrix (see @ref reprojectImageTo3D).
        /// </param>
        /// <param name="flags">
        /// Operation flags that may be zero or @ref STEREO_ZERO_DISPARITY . If the flag is set,
        ///  the function makes the principal points of each camera have the same pixel coordinates in the
        ///  rectified views. And if the flag is not set, the function may still shift the images in the
        ///  horizontal or vertical direction (depending on the orientation of epipolar lines) to maximize the
        ///  useful image area.
        /// </param>
        /// <param name="alpha">
        /// Free scaling parameter. If it is -1 or absent, the function performs the default
        ///  scaling. Otherwise, the parameter should be between 0 and 1. alpha=0 means that the rectified
        ///  images are zoomed and shifted so that only valid pixels are visible (no black areas after
        ///  rectification). alpha=1 means that the rectified image is decimated and shifted so that all the
        ///  pixels from the original images from the cameras are retained in the rectified images (no source
        ///  image pixels are lost). Any intermediate value yields an intermediate result between
        ///  those two extreme cases.
        /// </param>
        /// <param name="newImageSize">
        /// New image resolution after rectification. The same size should be passed to
        ///  #initUndistortRectifyMap (see the stereo_calib.cpp sample in OpenCV samples directory). When (0,0)
        ///  is passed (default), it is set to the original imageSize . Setting it to a larger value can help you
        ///  preserve details in the original image, especially when there is a big radial distortion.
        /// </param>
        /// <param name="validPixROI1">
        /// Optional output rectangles inside the rectified images where all the pixels
        ///  are valid. If alpha=0 , the ROIs cover the whole images. Otherwise, they are likely to be smaller
        ///  (see the picture below).
        /// </param>
        /// <param name="validPixROI2">
        /// Optional output rectangles inside the rectified images where all the pixels
        ///  are valid. If alpha=0 , the ROIs cover the whole images. Otherwise, they are likely to be smaller
        ///  (see the picture below).
        /// </param>
        /// <remarks>
        ///  The function computes the rotation matrices for each camera that (virtually) make both camera image
        ///  planes the same plane. Consequently, this makes all the epipolar lines parallel and thus simplifies
        ///  the dense stereo correspondence problem. The function takes the matrices computed by #stereoCalibrate
        ///  as input. As output, it provides two rotation matrices and also two projection matrices in the new
        ///  coordinates. The function distinguishes the following two cases:
        ///  
        ///  -   **Horizontal stereo**: the first and the second camera views are shifted relative to each other
        ///      mainly along the x-axis (with possible small vertical shift). In the rectified images, the
        ///      corresponding epipolar lines in the left and right cameras are horizontal and have the same
        ///      y-coordinate. P1 and P2 look like:
        ///  
        ///      \f[\texttt{P1} = \begin{bmatrix}
        ///                          f & 0 & cx_1 & 0 \\
        ///                          0 & f & cy & 0 \\
        ///                          0 & 0 & 1 & 0
        ///                       \end{bmatrix}\f]
        ///  
        ///      \f[\texttt{P2} = \begin{bmatrix}
        ///                          f & 0 & cx_2 & T_x \cdot f \\
        ///                          0 & f & cy & 0 \\
        ///                          0 & 0 & 1 & 0
        ///                       \end{bmatrix} ,\f]
        ///  
        ///      \f[\texttt{Q} = \begin{bmatrix}
        ///                          1 & 0 & 0 & -cx_1 \\
        ///                          0 & 1 & 0 & -cy \\
        ///                          0 & 0 & 0 & f \\
        ///                          0 & 0 & -\frac{1}{T_x} & \frac{cx_1 - cx_2}{T_x}
        ///                      \end{bmatrix} \f]
        ///  
        ///      where \f$T_x\f$ is a horizontal shift between the cameras and \f$cx_1=cx_2\f$ if
        ///      @ref STEREO_ZERO_DISPARITY is set.
        ///  
        ///  -   **Vertical stereo**: the first and the second camera views are shifted relative to each other
        ///      mainly in the vertical direction (and probably a bit in the horizontal direction too). The epipolar
        ///      lines in the rectified images are vertical and have the same x-coordinate. P1 and P2 look like:
        ///  
        ///      \f[\texttt{P1} = \begin{bmatrix}
        ///                          f & 0 & cx & 0 \\
        ///                          0 & f & cy_1 & 0 \\
        ///                          0 & 0 & 1 & 0
        ///                       \end{bmatrix}\f]
        ///  
        ///      \f[\texttt{P2} = \begin{bmatrix}
        ///                          f & 0 & cx & 0 \\
        ///                          0 & f & cy_2 & T_y \cdot f \\
        ///                          0 & 0 & 1 & 0
        ///                       \end{bmatrix},\f]
        ///  
        ///      \f[\texttt{Q} = \begin{bmatrix}
        ///                          1 & 0 & 0 & -cx \\
        ///                          0 & 1 & 0 & -cy_1 \\
        ///                          0 & 0 & 0 & f \\
        ///                          0 & 0 & -\frac{1}{T_y} & \frac{cy_1 - cy_2}{T_y}
        ///                      \end{bmatrix} \f]
        ///  
        ///      where \f$T_y\f$ is a vertical shift between the cameras and \f$cy_1=cy_2\f$ if
        ///      @ref STEREO_ZERO_DISPARITY is set.
        ///  
        ///  As you can see, the first three columns of P1 and P2 will effectively be the new "rectified" camera
        ///  matrices. The matrices, together with R1 and R2 , can then be passed to #initUndistortRectifyMap to
        ///  initialize the rectification map for each camera.
        ///  
        ///  See below the screenshot from the stereo_calib.cpp sample. Some red horizontal lines pass through
        ///  the corresponding image regions. This means that the images are well rectified, which is what most
        ///  stereo correspondence algorithms rely on. The green rectangles are roi1 and roi2 . You see that
        ///  their interiors are all valid pixels.
        ///  
        ///  ![image](pics/stereo_undistort.jpg)
        /// </remarks>
        public static void stereoRectify(Mat cameraMatrix1, Mat distCoeffs1, Mat cameraMatrix2, Mat distCoeffs2, Size imageSize, Mat R, Mat T, Mat R1, Mat R2, Mat P1, Mat P2, Mat Q, int flags, double alpha, Size newImageSize, Rect validPixROI1)
        {
            cameraMatrix1?.ThrowIfDisposed();
            distCoeffs1?.ThrowIfDisposed();
            cameraMatrix2?.ThrowIfDisposed();
            distCoeffs2?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            T?.ThrowIfDisposed();
            R1?.ThrowIfDisposed();
            R2?.ThrowIfDisposed();
            P1?.ThrowIfDisposed();
            P2?.ThrowIfDisposed();
            Q?.ThrowIfDisposed();
            double[] validPixROI1_out = new double[4];
            stereo_Stereo_stereoRectify_11(cameraMatrix1._nativeObj, distCoeffs1._nativeObj, cameraMatrix2._nativeObj, distCoeffs2._nativeObj, imageSize.width, imageSize.height, R._nativeObj, T._nativeObj, R1._nativeObj, R2._nativeObj, P1._nativeObj, P2._nativeObj, Q._nativeObj, flags, alpha, newImageSize.width, newImageSize.height, validPixROI1_out);
            if (validPixROI1 != null) { validPixROI1.x = (int)validPixROI1_out[0]; validPixROI1.y = (int)validPixROI1_out[1]; validPixROI1.width = (int)validPixROI1_out[2]; validPixROI1.height = (int)validPixROI1_out[3]; }
        }

        /// <summary>
        ///  Computes rectification transforms for each head of a calibrated stereo camera.
        /// </summary>
        /// <param name="cameraMatrix1">
        /// First camera intrinsic matrix.
        /// </param>
        /// <param name="distCoeffs1">
        /// First camera distortion parameters.
        /// </param>
        /// <param name="cameraMatrix2">
        /// Second camera intrinsic matrix.
        /// </param>
        /// <param name="distCoeffs2">
        /// Second camera distortion parameters.
        /// </param>
        /// <param name="imageSize">
        /// Size of the image used for stereo calibration.
        /// </param>
        /// <param name="R">
        /// Rotation matrix from the coordinate system of the first camera to the second camera,
        ///  see @ref stereoCalibrate.
        /// </param>
        /// <param name="T">
        /// Translation vector from the coordinate system of the first camera to the second camera,
        ///  see @ref stereoCalibrate.
        /// </param>
        /// <param name="R1">
        /// Output 3x3 rectification transform (rotation matrix) for the first camera. This matrix
        ///  brings points given in the unrectified first camera's coordinate system to points in the rectified
        ///  first camera's coordinate system. In more technical terms, it performs a change of basis from the
        ///  unrectified first camera's coordinate system to the rectified first camera's coordinate system.
        /// </param>
        /// <param name="R2">
        /// Output 3x3 rectification transform (rotation matrix) for the second camera. This matrix
        ///  brings points given in the unrectified second camera's coordinate system to points in the rectified
        ///  second camera's coordinate system. In more technical terms, it performs a change of basis from the
        ///  unrectified second camera's coordinate system to the rectified second camera's coordinate system.
        /// </param>
        /// <param name="P1">
        /// Output 3x4 projection matrix in the new (rectified) coordinate systems for the first
        ///  camera, i.e. it projects points given in the rectified first camera coordinate system into the
        ///  rectified first camera's image.
        /// </param>
        /// <param name="P2">
        /// Output 3x4 projection matrix in the new (rectified) coordinate systems for the second
        ///  camera, i.e. it projects points given in the rectified first camera coordinate system into the
        ///  rectified second camera's image.
        /// </param>
        /// <param name="Q">
        /// Output \f$4 \times 4\f$ disparity-to-depth mapping matrix (see @ref reprojectImageTo3D).
        /// </param>
        /// <param name="flags">
        /// Operation flags that may be zero or @ref STEREO_ZERO_DISPARITY . If the flag is set,
        ///  the function makes the principal points of each camera have the same pixel coordinates in the
        ///  rectified views. And if the flag is not set, the function may still shift the images in the
        ///  horizontal or vertical direction (depending on the orientation of epipolar lines) to maximize the
        ///  useful image area.
        /// </param>
        /// <param name="alpha">
        /// Free scaling parameter. If it is -1 or absent, the function performs the default
        ///  scaling. Otherwise, the parameter should be between 0 and 1. alpha=0 means that the rectified
        ///  images are zoomed and shifted so that only valid pixels are visible (no black areas after
        ///  rectification). alpha=1 means that the rectified image is decimated and shifted so that all the
        ///  pixels from the original images from the cameras are retained in the rectified images (no source
        ///  image pixels are lost). Any intermediate value yields an intermediate result between
        ///  those two extreme cases.
        /// </param>
        /// <param name="newImageSize">
        /// New image resolution after rectification. The same size should be passed to
        ///  #initUndistortRectifyMap (see the stereo_calib.cpp sample in OpenCV samples directory). When (0,0)
        ///  is passed (default), it is set to the original imageSize . Setting it to a larger value can help you
        ///  preserve details in the original image, especially when there is a big radial distortion.
        /// </param>
        /// <param name="validPixROI1">
        /// Optional output rectangles inside the rectified images where all the pixels
        ///  are valid. If alpha=0 , the ROIs cover the whole images. Otherwise, they are likely to be smaller
        ///  (see the picture below).
        /// </param>
        /// <param name="validPixROI2">
        /// Optional output rectangles inside the rectified images where all the pixels
        ///  are valid. If alpha=0 , the ROIs cover the whole images. Otherwise, they are likely to be smaller
        ///  (see the picture below).
        /// </param>
        /// <remarks>
        ///  The function computes the rotation matrices for each camera that (virtually) make both camera image
        ///  planes the same plane. Consequently, this makes all the epipolar lines parallel and thus simplifies
        ///  the dense stereo correspondence problem. The function takes the matrices computed by #stereoCalibrate
        ///  as input. As output, it provides two rotation matrices and also two projection matrices in the new
        ///  coordinates. The function distinguishes the following two cases:
        ///  
        ///  -   **Horizontal stereo**: the first and the second camera views are shifted relative to each other
        ///      mainly along the x-axis (with possible small vertical shift). In the rectified images, the
        ///      corresponding epipolar lines in the left and right cameras are horizontal and have the same
        ///      y-coordinate. P1 and P2 look like:
        ///  
        ///      \f[\texttt{P1} = \begin{bmatrix}
        ///                          f & 0 & cx_1 & 0 \\
        ///                          0 & f & cy & 0 \\
        ///                          0 & 0 & 1 & 0
        ///                       \end{bmatrix}\f]
        ///  
        ///      \f[\texttt{P2} = \begin{bmatrix}
        ///                          f & 0 & cx_2 & T_x \cdot f \\
        ///                          0 & f & cy & 0 \\
        ///                          0 & 0 & 1 & 0
        ///                       \end{bmatrix} ,\f]
        ///  
        ///      \f[\texttt{Q} = \begin{bmatrix}
        ///                          1 & 0 & 0 & -cx_1 \\
        ///                          0 & 1 & 0 & -cy \\
        ///                          0 & 0 & 0 & f \\
        ///                          0 & 0 & -\frac{1}{T_x} & \frac{cx_1 - cx_2}{T_x}
        ///                      \end{bmatrix} \f]
        ///  
        ///      where \f$T_x\f$ is a horizontal shift between the cameras and \f$cx_1=cx_2\f$ if
        ///      @ref STEREO_ZERO_DISPARITY is set.
        ///  
        ///  -   **Vertical stereo**: the first and the second camera views are shifted relative to each other
        ///      mainly in the vertical direction (and probably a bit in the horizontal direction too). The epipolar
        ///      lines in the rectified images are vertical and have the same x-coordinate. P1 and P2 look like:
        ///  
        ///      \f[\texttt{P1} = \begin{bmatrix}
        ///                          f & 0 & cx & 0 \\
        ///                          0 & f & cy_1 & 0 \\
        ///                          0 & 0 & 1 & 0
        ///                       \end{bmatrix}\f]
        ///  
        ///      \f[\texttt{P2} = \begin{bmatrix}
        ///                          f & 0 & cx & 0 \\
        ///                          0 & f & cy_2 & T_y \cdot f \\
        ///                          0 & 0 & 1 & 0
        ///                       \end{bmatrix},\f]
        ///  
        ///      \f[\texttt{Q} = \begin{bmatrix}
        ///                          1 & 0 & 0 & -cx \\
        ///                          0 & 1 & 0 & -cy_1 \\
        ///                          0 & 0 & 0 & f \\
        ///                          0 & 0 & -\frac{1}{T_y} & \frac{cy_1 - cy_2}{T_y}
        ///                      \end{bmatrix} \f]
        ///  
        ///      where \f$T_y\f$ is a vertical shift between the cameras and \f$cy_1=cy_2\f$ if
        ///      @ref STEREO_ZERO_DISPARITY is set.
        ///  
        ///  As you can see, the first three columns of P1 and P2 will effectively be the new "rectified" camera
        ///  matrices. The matrices, together with R1 and R2 , can then be passed to #initUndistortRectifyMap to
        ///  initialize the rectification map for each camera.
        ///  
        ///  See below the screenshot from the stereo_calib.cpp sample. Some red horizontal lines pass through
        ///  the corresponding image regions. This means that the images are well rectified, which is what most
        ///  stereo correspondence algorithms rely on. The green rectangles are roi1 and roi2 . You see that
        ///  their interiors are all valid pixels.
        ///  
        ///  ![image](pics/stereo_undistort.jpg)
        /// </remarks>
        public static void stereoRectify(Mat cameraMatrix1, Mat distCoeffs1, Mat cameraMatrix2, Mat distCoeffs2, Size imageSize, Mat R, Mat T, Mat R1, Mat R2, Mat P1, Mat P2, Mat Q, int flags, double alpha, Size newImageSize)
        {
            cameraMatrix1?.ThrowIfDisposed();
            distCoeffs1?.ThrowIfDisposed();
            cameraMatrix2?.ThrowIfDisposed();
            distCoeffs2?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            T?.ThrowIfDisposed();
            R1?.ThrowIfDisposed();
            R2?.ThrowIfDisposed();
            P1?.ThrowIfDisposed();
            P2?.ThrowIfDisposed();
            Q?.ThrowIfDisposed();

            stereo_Stereo_stereoRectify_12(cameraMatrix1._nativeObj, distCoeffs1._nativeObj, cameraMatrix2._nativeObj, distCoeffs2._nativeObj, imageSize.width, imageSize.height, R._nativeObj, T._nativeObj, R1._nativeObj, R2._nativeObj, P1._nativeObj, P2._nativeObj, Q._nativeObj, flags, alpha, newImageSize.width, newImageSize.height);

        }

        /// <summary>
        ///  Computes rectification transforms for each head of a calibrated stereo camera.
        /// </summary>
        /// <param name="cameraMatrix1">
        /// First camera intrinsic matrix.
        /// </param>
        /// <param name="distCoeffs1">
        /// First camera distortion parameters.
        /// </param>
        /// <param name="cameraMatrix2">
        /// Second camera intrinsic matrix.
        /// </param>
        /// <param name="distCoeffs2">
        /// Second camera distortion parameters.
        /// </param>
        /// <param name="imageSize">
        /// Size of the image used for stereo calibration.
        /// </param>
        /// <param name="R">
        /// Rotation matrix from the coordinate system of the first camera to the second camera,
        ///  see @ref stereoCalibrate.
        /// </param>
        /// <param name="T">
        /// Translation vector from the coordinate system of the first camera to the second camera,
        ///  see @ref stereoCalibrate.
        /// </param>
        /// <param name="R1">
        /// Output 3x3 rectification transform (rotation matrix) for the first camera. This matrix
        ///  brings points given in the unrectified first camera's coordinate system to points in the rectified
        ///  first camera's coordinate system. In more technical terms, it performs a change of basis from the
        ///  unrectified first camera's coordinate system to the rectified first camera's coordinate system.
        /// </param>
        /// <param name="R2">
        /// Output 3x3 rectification transform (rotation matrix) for the second camera. This matrix
        ///  brings points given in the unrectified second camera's coordinate system to points in the rectified
        ///  second camera's coordinate system. In more technical terms, it performs a change of basis from the
        ///  unrectified second camera's coordinate system to the rectified second camera's coordinate system.
        /// </param>
        /// <param name="P1">
        /// Output 3x4 projection matrix in the new (rectified) coordinate systems for the first
        ///  camera, i.e. it projects points given in the rectified first camera coordinate system into the
        ///  rectified first camera's image.
        /// </param>
        /// <param name="P2">
        /// Output 3x4 projection matrix in the new (rectified) coordinate systems for the second
        ///  camera, i.e. it projects points given in the rectified first camera coordinate system into the
        ///  rectified second camera's image.
        /// </param>
        /// <param name="Q">
        /// Output \f$4 \times 4\f$ disparity-to-depth mapping matrix (see @ref reprojectImageTo3D).
        /// </param>
        /// <param name="flags">
        /// Operation flags that may be zero or @ref STEREO_ZERO_DISPARITY . If the flag is set,
        ///  the function makes the principal points of each camera have the same pixel coordinates in the
        ///  rectified views. And if the flag is not set, the function may still shift the images in the
        ///  horizontal or vertical direction (depending on the orientation of epipolar lines) to maximize the
        ///  useful image area.
        /// </param>
        /// <param name="alpha">
        /// Free scaling parameter. If it is -1 or absent, the function performs the default
        ///  scaling. Otherwise, the parameter should be between 0 and 1. alpha=0 means that the rectified
        ///  images are zoomed and shifted so that only valid pixels are visible (no black areas after
        ///  rectification). alpha=1 means that the rectified image is decimated and shifted so that all the
        ///  pixels from the original images from the cameras are retained in the rectified images (no source
        ///  image pixels are lost). Any intermediate value yields an intermediate result between
        ///  those two extreme cases.
        /// </param>
        /// <param name="newImageSize">
        /// New image resolution after rectification. The same size should be passed to
        ///  #initUndistortRectifyMap (see the stereo_calib.cpp sample in OpenCV samples directory). When (0,0)
        ///  is passed (default), it is set to the original imageSize . Setting it to a larger value can help you
        ///  preserve details in the original image, especially when there is a big radial distortion.
        /// </param>
        /// <param name="validPixROI1">
        /// Optional output rectangles inside the rectified images where all the pixels
        ///  are valid. If alpha=0 , the ROIs cover the whole images. Otherwise, they are likely to be smaller
        ///  (see the picture below).
        /// </param>
        /// <param name="validPixROI2">
        /// Optional output rectangles inside the rectified images where all the pixels
        ///  are valid. If alpha=0 , the ROIs cover the whole images. Otherwise, they are likely to be smaller
        ///  (see the picture below).
        /// </param>
        /// <remarks>
        ///  The function computes the rotation matrices for each camera that (virtually) make both camera image
        ///  planes the same plane. Consequently, this makes all the epipolar lines parallel and thus simplifies
        ///  the dense stereo correspondence problem. The function takes the matrices computed by #stereoCalibrate
        ///  as input. As output, it provides two rotation matrices and also two projection matrices in the new
        ///  coordinates. The function distinguishes the following two cases:
        ///  
        ///  -   **Horizontal stereo**: the first and the second camera views are shifted relative to each other
        ///      mainly along the x-axis (with possible small vertical shift). In the rectified images, the
        ///      corresponding epipolar lines in the left and right cameras are horizontal and have the same
        ///      y-coordinate. P1 and P2 look like:
        ///  
        ///      \f[\texttt{P1} = \begin{bmatrix}
        ///                          f & 0 & cx_1 & 0 \\
        ///                          0 & f & cy & 0 \\
        ///                          0 & 0 & 1 & 0
        ///                       \end{bmatrix}\f]
        ///  
        ///      \f[\texttt{P2} = \begin{bmatrix}
        ///                          f & 0 & cx_2 & T_x \cdot f \\
        ///                          0 & f & cy & 0 \\
        ///                          0 & 0 & 1 & 0
        ///                       \end{bmatrix} ,\f]
        ///  
        ///      \f[\texttt{Q} = \begin{bmatrix}
        ///                          1 & 0 & 0 & -cx_1 \\
        ///                          0 & 1 & 0 & -cy \\
        ///                          0 & 0 & 0 & f \\
        ///                          0 & 0 & -\frac{1}{T_x} & \frac{cx_1 - cx_2}{T_x}
        ///                      \end{bmatrix} \f]
        ///  
        ///      where \f$T_x\f$ is a horizontal shift between the cameras and \f$cx_1=cx_2\f$ if
        ///      @ref STEREO_ZERO_DISPARITY is set.
        ///  
        ///  -   **Vertical stereo**: the first and the second camera views are shifted relative to each other
        ///      mainly in the vertical direction (and probably a bit in the horizontal direction too). The epipolar
        ///      lines in the rectified images are vertical and have the same x-coordinate. P1 and P2 look like:
        ///  
        ///      \f[\texttt{P1} = \begin{bmatrix}
        ///                          f & 0 & cx & 0 \\
        ///                          0 & f & cy_1 & 0 \\
        ///                          0 & 0 & 1 & 0
        ///                       \end{bmatrix}\f]
        ///  
        ///      \f[\texttt{P2} = \begin{bmatrix}
        ///                          f & 0 & cx & 0 \\
        ///                          0 & f & cy_2 & T_y \cdot f \\
        ///                          0 & 0 & 1 & 0
        ///                       \end{bmatrix},\f]
        ///  
        ///      \f[\texttt{Q} = \begin{bmatrix}
        ///                          1 & 0 & 0 & -cx \\
        ///                          0 & 1 & 0 & -cy_1 \\
        ///                          0 & 0 & 0 & f \\
        ///                          0 & 0 & -\frac{1}{T_y} & \frac{cy_1 - cy_2}{T_y}
        ///                      \end{bmatrix} \f]
        ///  
        ///      where \f$T_y\f$ is a vertical shift between the cameras and \f$cy_1=cy_2\f$ if
        ///      @ref STEREO_ZERO_DISPARITY is set.
        ///  
        ///  As you can see, the first three columns of P1 and P2 will effectively be the new "rectified" camera
        ///  matrices. The matrices, together with R1 and R2 , can then be passed to #initUndistortRectifyMap to
        ///  initialize the rectification map for each camera.
        ///  
        ///  See below the screenshot from the stereo_calib.cpp sample. Some red horizontal lines pass through
        ///  the corresponding image regions. This means that the images are well rectified, which is what most
        ///  stereo correspondence algorithms rely on. The green rectangles are roi1 and roi2 . You see that
        ///  their interiors are all valid pixels.
        ///  
        ///  ![image](pics/stereo_undistort.jpg)
        /// </remarks>
        public static void stereoRectify(Mat cameraMatrix1, Mat distCoeffs1, Mat cameraMatrix2, Mat distCoeffs2, Size imageSize, Mat R, Mat T, Mat R1, Mat R2, Mat P1, Mat P2, Mat Q, int flags, double alpha)
        {
            cameraMatrix1?.ThrowIfDisposed();
            distCoeffs1?.ThrowIfDisposed();
            cameraMatrix2?.ThrowIfDisposed();
            distCoeffs2?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            T?.ThrowIfDisposed();
            R1?.ThrowIfDisposed();
            R2?.ThrowIfDisposed();
            P1?.ThrowIfDisposed();
            P2?.ThrowIfDisposed();
            Q?.ThrowIfDisposed();

            stereo_Stereo_stereoRectify_13(cameraMatrix1._nativeObj, distCoeffs1._nativeObj, cameraMatrix2._nativeObj, distCoeffs2._nativeObj, imageSize.width, imageSize.height, R._nativeObj, T._nativeObj, R1._nativeObj, R2._nativeObj, P1._nativeObj, P2._nativeObj, Q._nativeObj, flags, alpha);

        }

        /// <summary>
        ///  Computes rectification transforms for each head of a calibrated stereo camera.
        /// </summary>
        /// <param name="cameraMatrix1">
        /// First camera intrinsic matrix.
        /// </param>
        /// <param name="distCoeffs1">
        /// First camera distortion parameters.
        /// </param>
        /// <param name="cameraMatrix2">
        /// Second camera intrinsic matrix.
        /// </param>
        /// <param name="distCoeffs2">
        /// Second camera distortion parameters.
        /// </param>
        /// <param name="imageSize">
        /// Size of the image used for stereo calibration.
        /// </param>
        /// <param name="R">
        /// Rotation matrix from the coordinate system of the first camera to the second camera,
        ///  see @ref stereoCalibrate.
        /// </param>
        /// <param name="T">
        /// Translation vector from the coordinate system of the first camera to the second camera,
        ///  see @ref stereoCalibrate.
        /// </param>
        /// <param name="R1">
        /// Output 3x3 rectification transform (rotation matrix) for the first camera. This matrix
        ///  brings points given in the unrectified first camera's coordinate system to points in the rectified
        ///  first camera's coordinate system. In more technical terms, it performs a change of basis from the
        ///  unrectified first camera's coordinate system to the rectified first camera's coordinate system.
        /// </param>
        /// <param name="R2">
        /// Output 3x3 rectification transform (rotation matrix) for the second camera. This matrix
        ///  brings points given in the unrectified second camera's coordinate system to points in the rectified
        ///  second camera's coordinate system. In more technical terms, it performs a change of basis from the
        ///  unrectified second camera's coordinate system to the rectified second camera's coordinate system.
        /// </param>
        /// <param name="P1">
        /// Output 3x4 projection matrix in the new (rectified) coordinate systems for the first
        ///  camera, i.e. it projects points given in the rectified first camera coordinate system into the
        ///  rectified first camera's image.
        /// </param>
        /// <param name="P2">
        /// Output 3x4 projection matrix in the new (rectified) coordinate systems for the second
        ///  camera, i.e. it projects points given in the rectified first camera coordinate system into the
        ///  rectified second camera's image.
        /// </param>
        /// <param name="Q">
        /// Output \f$4 \times 4\f$ disparity-to-depth mapping matrix (see @ref reprojectImageTo3D).
        /// </param>
        /// <param name="flags">
        /// Operation flags that may be zero or @ref STEREO_ZERO_DISPARITY . If the flag is set,
        ///  the function makes the principal points of each camera have the same pixel coordinates in the
        ///  rectified views. And if the flag is not set, the function may still shift the images in the
        ///  horizontal or vertical direction (depending on the orientation of epipolar lines) to maximize the
        ///  useful image area.
        /// </param>
        /// <param name="alpha">
        /// Free scaling parameter. If it is -1 or absent, the function performs the default
        ///  scaling. Otherwise, the parameter should be between 0 and 1. alpha=0 means that the rectified
        ///  images are zoomed and shifted so that only valid pixels are visible (no black areas after
        ///  rectification). alpha=1 means that the rectified image is decimated and shifted so that all the
        ///  pixels from the original images from the cameras are retained in the rectified images (no source
        ///  image pixels are lost). Any intermediate value yields an intermediate result between
        ///  those two extreme cases.
        /// </param>
        /// <param name="newImageSize">
        /// New image resolution after rectification. The same size should be passed to
        ///  #initUndistortRectifyMap (see the stereo_calib.cpp sample in OpenCV samples directory). When (0,0)
        ///  is passed (default), it is set to the original imageSize . Setting it to a larger value can help you
        ///  preserve details in the original image, especially when there is a big radial distortion.
        /// </param>
        /// <param name="validPixROI1">
        /// Optional output rectangles inside the rectified images where all the pixels
        ///  are valid. If alpha=0 , the ROIs cover the whole images. Otherwise, they are likely to be smaller
        ///  (see the picture below).
        /// </param>
        /// <param name="validPixROI2">
        /// Optional output rectangles inside the rectified images where all the pixels
        ///  are valid. If alpha=0 , the ROIs cover the whole images. Otherwise, they are likely to be smaller
        ///  (see the picture below).
        /// </param>
        /// <remarks>
        ///  The function computes the rotation matrices for each camera that (virtually) make both camera image
        ///  planes the same plane. Consequently, this makes all the epipolar lines parallel and thus simplifies
        ///  the dense stereo correspondence problem. The function takes the matrices computed by #stereoCalibrate
        ///  as input. As output, it provides two rotation matrices and also two projection matrices in the new
        ///  coordinates. The function distinguishes the following two cases:
        ///  
        ///  -   **Horizontal stereo**: the first and the second camera views are shifted relative to each other
        ///      mainly along the x-axis (with possible small vertical shift). In the rectified images, the
        ///      corresponding epipolar lines in the left and right cameras are horizontal and have the same
        ///      y-coordinate. P1 and P2 look like:
        ///  
        ///      \f[\texttt{P1} = \begin{bmatrix}
        ///                          f & 0 & cx_1 & 0 \\
        ///                          0 & f & cy & 0 \\
        ///                          0 & 0 & 1 & 0
        ///                       \end{bmatrix}\f]
        ///  
        ///      \f[\texttt{P2} = \begin{bmatrix}
        ///                          f & 0 & cx_2 & T_x \cdot f \\
        ///                          0 & f & cy & 0 \\
        ///                          0 & 0 & 1 & 0
        ///                       \end{bmatrix} ,\f]
        ///  
        ///      \f[\texttt{Q} = \begin{bmatrix}
        ///                          1 & 0 & 0 & -cx_1 \\
        ///                          0 & 1 & 0 & -cy \\
        ///                          0 & 0 & 0 & f \\
        ///                          0 & 0 & -\frac{1}{T_x} & \frac{cx_1 - cx_2}{T_x}
        ///                      \end{bmatrix} \f]
        ///  
        ///      where \f$T_x\f$ is a horizontal shift between the cameras and \f$cx_1=cx_2\f$ if
        ///      @ref STEREO_ZERO_DISPARITY is set.
        ///  
        ///  -   **Vertical stereo**: the first and the second camera views are shifted relative to each other
        ///      mainly in the vertical direction (and probably a bit in the horizontal direction too). The epipolar
        ///      lines in the rectified images are vertical and have the same x-coordinate. P1 and P2 look like:
        ///  
        ///      \f[\texttt{P1} = \begin{bmatrix}
        ///                          f & 0 & cx & 0 \\
        ///                          0 & f & cy_1 & 0 \\
        ///                          0 & 0 & 1 & 0
        ///                       \end{bmatrix}\f]
        ///  
        ///      \f[\texttt{P2} = \begin{bmatrix}
        ///                          f & 0 & cx & 0 \\
        ///                          0 & f & cy_2 & T_y \cdot f \\
        ///                          0 & 0 & 1 & 0
        ///                       \end{bmatrix},\f]
        ///  
        ///      \f[\texttt{Q} = \begin{bmatrix}
        ///                          1 & 0 & 0 & -cx \\
        ///                          0 & 1 & 0 & -cy_1 \\
        ///                          0 & 0 & 0 & f \\
        ///                          0 & 0 & -\frac{1}{T_y} & \frac{cy_1 - cy_2}{T_y}
        ///                      \end{bmatrix} \f]
        ///  
        ///      where \f$T_y\f$ is a vertical shift between the cameras and \f$cy_1=cy_2\f$ if
        ///      @ref STEREO_ZERO_DISPARITY is set.
        ///  
        ///  As you can see, the first three columns of P1 and P2 will effectively be the new "rectified" camera
        ///  matrices. The matrices, together with R1 and R2 , can then be passed to #initUndistortRectifyMap to
        ///  initialize the rectification map for each camera.
        ///  
        ///  See below the screenshot from the stereo_calib.cpp sample. Some red horizontal lines pass through
        ///  the corresponding image regions. This means that the images are well rectified, which is what most
        ///  stereo correspondence algorithms rely on. The green rectangles are roi1 and roi2 . You see that
        ///  their interiors are all valid pixels.
        ///  
        ///  ![image](pics/stereo_undistort.jpg)
        /// </remarks>
        public static void stereoRectify(Mat cameraMatrix1, Mat distCoeffs1, Mat cameraMatrix2, Mat distCoeffs2, Size imageSize, Mat R, Mat T, Mat R1, Mat R2, Mat P1, Mat P2, Mat Q, int flags)
        {
            cameraMatrix1?.ThrowIfDisposed();
            distCoeffs1?.ThrowIfDisposed();
            cameraMatrix2?.ThrowIfDisposed();
            distCoeffs2?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            T?.ThrowIfDisposed();
            R1?.ThrowIfDisposed();
            R2?.ThrowIfDisposed();
            P1?.ThrowIfDisposed();
            P2?.ThrowIfDisposed();
            Q?.ThrowIfDisposed();

            stereo_Stereo_stereoRectify_14(cameraMatrix1._nativeObj, distCoeffs1._nativeObj, cameraMatrix2._nativeObj, distCoeffs2._nativeObj, imageSize.width, imageSize.height, R._nativeObj, T._nativeObj, R1._nativeObj, R2._nativeObj, P1._nativeObj, P2._nativeObj, Q._nativeObj, flags);

        }

        /// <summary>
        ///  Computes rectification transforms for each head of a calibrated stereo camera.
        /// </summary>
        /// <param name="cameraMatrix1">
        /// First camera intrinsic matrix.
        /// </param>
        /// <param name="distCoeffs1">
        /// First camera distortion parameters.
        /// </param>
        /// <param name="cameraMatrix2">
        /// Second camera intrinsic matrix.
        /// </param>
        /// <param name="distCoeffs2">
        /// Second camera distortion parameters.
        /// </param>
        /// <param name="imageSize">
        /// Size of the image used for stereo calibration.
        /// </param>
        /// <param name="R">
        /// Rotation matrix from the coordinate system of the first camera to the second camera,
        ///  see @ref stereoCalibrate.
        /// </param>
        /// <param name="T">
        /// Translation vector from the coordinate system of the first camera to the second camera,
        ///  see @ref stereoCalibrate.
        /// </param>
        /// <param name="R1">
        /// Output 3x3 rectification transform (rotation matrix) for the first camera. This matrix
        ///  brings points given in the unrectified first camera's coordinate system to points in the rectified
        ///  first camera's coordinate system. In more technical terms, it performs a change of basis from the
        ///  unrectified first camera's coordinate system to the rectified first camera's coordinate system.
        /// </param>
        /// <param name="R2">
        /// Output 3x3 rectification transform (rotation matrix) for the second camera. This matrix
        ///  brings points given in the unrectified second camera's coordinate system to points in the rectified
        ///  second camera's coordinate system. In more technical terms, it performs a change of basis from the
        ///  unrectified second camera's coordinate system to the rectified second camera's coordinate system.
        /// </param>
        /// <param name="P1">
        /// Output 3x4 projection matrix in the new (rectified) coordinate systems for the first
        ///  camera, i.e. it projects points given in the rectified first camera coordinate system into the
        ///  rectified first camera's image.
        /// </param>
        /// <param name="P2">
        /// Output 3x4 projection matrix in the new (rectified) coordinate systems for the second
        ///  camera, i.e. it projects points given in the rectified first camera coordinate system into the
        ///  rectified second camera's image.
        /// </param>
        /// <param name="Q">
        /// Output \f$4 \times 4\f$ disparity-to-depth mapping matrix (see @ref reprojectImageTo3D).
        /// </param>
        /// <param name="flags">
        /// Operation flags that may be zero or @ref STEREO_ZERO_DISPARITY . If the flag is set,
        ///  the function makes the principal points of each camera have the same pixel coordinates in the
        ///  rectified views. And if the flag is not set, the function may still shift the images in the
        ///  horizontal or vertical direction (depending on the orientation of epipolar lines) to maximize the
        ///  useful image area.
        /// </param>
        /// <param name="alpha">
        /// Free scaling parameter. If it is -1 or absent, the function performs the default
        ///  scaling. Otherwise, the parameter should be between 0 and 1. alpha=0 means that the rectified
        ///  images are zoomed and shifted so that only valid pixels are visible (no black areas after
        ///  rectification). alpha=1 means that the rectified image is decimated and shifted so that all the
        ///  pixels from the original images from the cameras are retained in the rectified images (no source
        ///  image pixels are lost). Any intermediate value yields an intermediate result between
        ///  those two extreme cases.
        /// </param>
        /// <param name="newImageSize">
        /// New image resolution after rectification. The same size should be passed to
        ///  #initUndistortRectifyMap (see the stereo_calib.cpp sample in OpenCV samples directory). When (0,0)
        ///  is passed (default), it is set to the original imageSize . Setting it to a larger value can help you
        ///  preserve details in the original image, especially when there is a big radial distortion.
        /// </param>
        /// <param name="validPixROI1">
        /// Optional output rectangles inside the rectified images where all the pixels
        ///  are valid. If alpha=0 , the ROIs cover the whole images. Otherwise, they are likely to be smaller
        ///  (see the picture below).
        /// </param>
        /// <param name="validPixROI2">
        /// Optional output rectangles inside the rectified images where all the pixels
        ///  are valid. If alpha=0 , the ROIs cover the whole images. Otherwise, they are likely to be smaller
        ///  (see the picture below).
        /// </param>
        /// <remarks>
        ///  The function computes the rotation matrices for each camera that (virtually) make both camera image
        ///  planes the same plane. Consequently, this makes all the epipolar lines parallel and thus simplifies
        ///  the dense stereo correspondence problem. The function takes the matrices computed by #stereoCalibrate
        ///  as input. As output, it provides two rotation matrices and also two projection matrices in the new
        ///  coordinates. The function distinguishes the following two cases:
        ///  
        ///  -   **Horizontal stereo**: the first and the second camera views are shifted relative to each other
        ///      mainly along the x-axis (with possible small vertical shift). In the rectified images, the
        ///      corresponding epipolar lines in the left and right cameras are horizontal and have the same
        ///      y-coordinate. P1 and P2 look like:
        ///  
        ///      \f[\texttt{P1} = \begin{bmatrix}
        ///                          f & 0 & cx_1 & 0 \\
        ///                          0 & f & cy & 0 \\
        ///                          0 & 0 & 1 & 0
        ///                       \end{bmatrix}\f]
        ///  
        ///      \f[\texttt{P2} = \begin{bmatrix}
        ///                          f & 0 & cx_2 & T_x \cdot f \\
        ///                          0 & f & cy & 0 \\
        ///                          0 & 0 & 1 & 0
        ///                       \end{bmatrix} ,\f]
        ///  
        ///      \f[\texttt{Q} = \begin{bmatrix}
        ///                          1 & 0 & 0 & -cx_1 \\
        ///                          0 & 1 & 0 & -cy \\
        ///                          0 & 0 & 0 & f \\
        ///                          0 & 0 & -\frac{1}{T_x} & \frac{cx_1 - cx_2}{T_x}
        ///                      \end{bmatrix} \f]
        ///  
        ///      where \f$T_x\f$ is a horizontal shift between the cameras and \f$cx_1=cx_2\f$ if
        ///      @ref STEREO_ZERO_DISPARITY is set.
        ///  
        ///  -   **Vertical stereo**: the first and the second camera views are shifted relative to each other
        ///      mainly in the vertical direction (and probably a bit in the horizontal direction too). The epipolar
        ///      lines in the rectified images are vertical and have the same x-coordinate. P1 and P2 look like:
        ///  
        ///      \f[\texttt{P1} = \begin{bmatrix}
        ///                          f & 0 & cx & 0 \\
        ///                          0 & f & cy_1 & 0 \\
        ///                          0 & 0 & 1 & 0
        ///                       \end{bmatrix}\f]
        ///  
        ///      \f[\texttt{P2} = \begin{bmatrix}
        ///                          f & 0 & cx & 0 \\
        ///                          0 & f & cy_2 & T_y \cdot f \\
        ///                          0 & 0 & 1 & 0
        ///                       \end{bmatrix},\f]
        ///  
        ///      \f[\texttt{Q} = \begin{bmatrix}
        ///                          1 & 0 & 0 & -cx \\
        ///                          0 & 1 & 0 & -cy_1 \\
        ///                          0 & 0 & 0 & f \\
        ///                          0 & 0 & -\frac{1}{T_y} & \frac{cy_1 - cy_2}{T_y}
        ///                      \end{bmatrix} \f]
        ///  
        ///      where \f$T_y\f$ is a vertical shift between the cameras and \f$cy_1=cy_2\f$ if
        ///      @ref STEREO_ZERO_DISPARITY is set.
        ///  
        ///  As you can see, the first three columns of P1 and P2 will effectively be the new "rectified" camera
        ///  matrices. The matrices, together with R1 and R2 , can then be passed to #initUndistortRectifyMap to
        ///  initialize the rectification map for each camera.
        ///  
        ///  See below the screenshot from the stereo_calib.cpp sample. Some red horizontal lines pass through
        ///  the corresponding image regions. This means that the images are well rectified, which is what most
        ///  stereo correspondence algorithms rely on. The green rectangles are roi1 and roi2 . You see that
        ///  their interiors are all valid pixels.
        ///  
        ///  ![image](pics/stereo_undistort.jpg)
        /// </remarks>
        public static void stereoRectify(Mat cameraMatrix1, Mat distCoeffs1, Mat cameraMatrix2, Mat distCoeffs2, Size imageSize, Mat R, Mat T, Mat R1, Mat R2, Mat P1, Mat P2, Mat Q)
        {
            cameraMatrix1?.ThrowIfDisposed();
            distCoeffs1?.ThrowIfDisposed();
            cameraMatrix2?.ThrowIfDisposed();
            distCoeffs2?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            T?.ThrowIfDisposed();
            R1?.ThrowIfDisposed();
            R2?.ThrowIfDisposed();
            P1?.ThrowIfDisposed();
            P2?.ThrowIfDisposed();
            Q?.ThrowIfDisposed();

            stereo_Stereo_stereoRectify_15(cameraMatrix1._nativeObj, distCoeffs1._nativeObj, cameraMatrix2._nativeObj, distCoeffs2._nativeObj, imageSize.width, imageSize.height, R._nativeObj, T._nativeObj, R1._nativeObj, R2._nativeObj, P1._nativeObj, P2._nativeObj, Q._nativeObj);

        }

        //
        // C++:  bool cv::stereoRectifyUncalibrated(Mat points1, Mat points2, Mat F, Size imgSize, Mat& H1, Mat& H2, double threshold = 5)
        //

        /// <summary>
        ///  Computes a rectification transform for an uncalibrated stereo camera.
        /// </summary>
        /// <param name="points1">
        /// Array of feature points in the first image.
        /// </param>
        /// <param name="points2">
        /// The corresponding points in the second image. The same formats as in
        ///  #findFundamentalMat are supported.
        /// </param>
        /// <param name="F">
        /// Input fundamental matrix. It can be computed from the same set of point pairs using
        ///  #findFundamentalMat .
        /// </param>
        /// <param name="imgSize">
        /// Size of the image.
        /// </param>
        /// <param name="H1">
        /// Output rectification homography matrix for the first image.
        /// </param>
        /// <param name="H2">
        /// Output rectification homography matrix for the second image.
        /// </param>
        /// <param name="threshold">
        /// Optional threshold used to filter out the outliers. If the parameter is greater
        ///  than zero, all the point pairs that do not comply with the epipolar geometry (that is, the points
        ///  for which \f$|\texttt{points2[i]}^T \cdot \texttt{F} \cdot \texttt{points1[i]}|>\texttt{threshold}\f$ )
        ///  are rejected prior to computing the homographies. Otherwise, all the points are considered inliers.
        /// </param>
        /// <remarks>
        ///  The function computes the rectification transformations without knowing intrinsic parameters of the
        ///  cameras and their relative position in the space, which explains the suffix "uncalibrated". Another
        ///  related difference from #stereoRectify is that the function outputs not the rectification
        ///  transformations in the object (3D) space, but the planar perspective transformations encoded by the
        ///  homography matrices H1 and H2 . The function implements the algorithm @cite Hartley99 .
        ///  
        ///  @note
        ///     While the algorithm does not need to know the intrinsic parameters of the cameras, it heavily
        ///      depends on the epipolar geometry. Therefore, if the camera lenses have a significant distortion,
        ///      it would be better to correct it before computing the fundamental matrix and calling this
        ///      function. For example, distortion coefficients can be estimated for each head of stereo camera
        ///      separately by using #calibrateCamera . Then, the images can be corrected using #undistort , or
        ///      just the point coordinates can be corrected with #undistortPoints .
        /// </remarks>
        public static bool stereoRectifyUncalibrated(Mat points1, Mat points2, Mat F, Size imgSize, Mat H1, Mat H2, double threshold)
        {
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();
            F?.ThrowIfDisposed();
            H1?.ThrowIfDisposed();
            H2?.ThrowIfDisposed();

            return stereo_Stereo_stereoRectifyUncalibrated_10(points1._nativeObj, points2._nativeObj, F._nativeObj, imgSize.width, imgSize.height, H1._nativeObj, H2._nativeObj, threshold);

        }

        /// <summary>
        ///  Computes a rectification transform for an uncalibrated stereo camera.
        /// </summary>
        /// <param name="points1">
        /// Array of feature points in the first image.
        /// </param>
        /// <param name="points2">
        /// The corresponding points in the second image. The same formats as in
        ///  #findFundamentalMat are supported.
        /// </param>
        /// <param name="F">
        /// Input fundamental matrix. It can be computed from the same set of point pairs using
        ///  #findFundamentalMat .
        /// </param>
        /// <param name="imgSize">
        /// Size of the image.
        /// </param>
        /// <param name="H1">
        /// Output rectification homography matrix for the first image.
        /// </param>
        /// <param name="H2">
        /// Output rectification homography matrix for the second image.
        /// </param>
        /// <param name="threshold">
        /// Optional threshold used to filter out the outliers. If the parameter is greater
        ///  than zero, all the point pairs that do not comply with the epipolar geometry (that is, the points
        ///  for which \f$|\texttt{points2[i]}^T \cdot \texttt{F} \cdot \texttt{points1[i]}|>\texttt{threshold}\f$ )
        ///  are rejected prior to computing the homographies. Otherwise, all the points are considered inliers.
        /// </param>
        /// <remarks>
        ///  The function computes the rectification transformations without knowing intrinsic parameters of the
        ///  cameras and their relative position in the space, which explains the suffix "uncalibrated". Another
        ///  related difference from #stereoRectify is that the function outputs not the rectification
        ///  transformations in the object (3D) space, but the planar perspective transformations encoded by the
        ///  homography matrices H1 and H2 . The function implements the algorithm @cite Hartley99 .
        ///  
        ///  @note
        ///     While the algorithm does not need to know the intrinsic parameters of the cameras, it heavily
        ///      depends on the epipolar geometry. Therefore, if the camera lenses have a significant distortion,
        ///      it would be better to correct it before computing the fundamental matrix and calling this
        ///      function. For example, distortion coefficients can be estimated for each head of stereo camera
        ///      separately by using #calibrateCamera . Then, the images can be corrected using #undistort , or
        ///      just the point coordinates can be corrected with #undistortPoints .
        /// </remarks>
        public static bool stereoRectifyUncalibrated(Mat points1, Mat points2, Mat F, Size imgSize, Mat H1, Mat H2)
        {
            points1?.ThrowIfDisposed();
            points2?.ThrowIfDisposed();
            F?.ThrowIfDisposed();
            H1?.ThrowIfDisposed();
            H2?.ThrowIfDisposed();

            return stereo_Stereo_stereoRectifyUncalibrated_11(points1._nativeObj, points2._nativeObj, F._nativeObj, imgSize.width, imgSize.height, H1._nativeObj, H2._nativeObj);

        }

        //
        // C++:  void cv::fisheye::stereoRectify(Mat K1, Mat D1, Mat K2, Mat D2, Size imageSize, Mat R, Mat tvec, Mat& R1, Mat& R2, Mat& P1, Mat& P2, Mat& Q, int flags, Size newImageSize = Size(), double balance = 0.0, double fov_scale = 1.0)
        //

        /// <summary>
        ///  Stereo rectification for fisheye camera model
        /// </summary>
        /// <param name="K1">
        /// First camera intrinsic matrix.
        /// </param>
        /// <param name="D1">
        /// First camera distortion parameters.
        /// </param>
        /// <param name="K2">
        /// Second camera intrinsic matrix.
        /// </param>
        /// <param name="D2">
        /// Second camera distortion parameters.
        /// </param>
        /// <param name="imageSize">
        /// Size of the image used for stereo calibration.
        /// </param>
        /// <param name="R">
        /// Rotation matrix between the coordinate systems of the first and the second
        ///  cameras.
        /// </param>
        /// <param name="tvec">
        /// Translation vector between coordinate systems of the cameras.
        /// </param>
        /// <param name="R1">
        /// Output 3x3 rectification transform (rotation matrix) for the first camera.
        /// </param>
        /// <param name="R2">
        /// Output 3x3 rectification transform (rotation matrix) for the second camera.
        /// </param>
        /// <param name="P1">
        /// Output 3x4 projection matrix in the new (rectified) coordinate systems for the first
        ///  camera.
        /// </param>
        /// <param name="P2">
        /// Output 3x4 projection matrix in the new (rectified) coordinate systems for the second
        ///  camera.
        /// </param>
        /// <param name="Q">
        /// Output \f$4 \times 4\f$ disparity-to-depth mapping matrix (see reprojectImageTo3D ).
        /// </param>
        /// <param name="flags">
        /// Operation flags that may be zero or @ref cv::CALIB_ZERO_DISPARITY . If the flag is set,
        ///  the function makes the principal points of each camera have the same pixel coordinates in the
        ///  rectified views. And if the flag is not set, the function may still shift the images in the
        ///  horizontal or vertical direction (depending on the orientation of epipolar lines) to maximize the
        ///  useful image area.
        /// </param>
        /// <param name="newImageSize">
        /// New image resolution after rectification. The same size should be passed to
        ///  #initUndistortRectifyMap (see the stereo_calib.cpp sample in OpenCV samples directory). When (0,0)
        ///  is passed (default), it is set to the original imageSize . Setting it to larger value can help you
        ///  preserve details in the original image, especially when there is a big radial distortion.
        /// </param>
        /// <param name="balance">
        /// Sets the new focal length in range between the min focal length and the max focal
        ///  length. Balance is in range of [0, 1].
        /// </param>
        /// <param name="fov_scale">
        /// Divisor for new focal length.
        /// </param>
        public static void fisheye_stereoRectify(Mat K1, Mat D1, Mat K2, Mat D2, Size imageSize, Mat R, Mat tvec, Mat R1, Mat R2, Mat P1, Mat P2, Mat Q, int flags, Size newImageSize, double balance, double fov_scale)
        {
            K1?.ThrowIfDisposed();
            D1?.ThrowIfDisposed();
            K2?.ThrowIfDisposed();
            D2?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();
            R1?.ThrowIfDisposed();
            R2?.ThrowIfDisposed();
            P1?.ThrowIfDisposed();
            P2?.ThrowIfDisposed();
            Q?.ThrowIfDisposed();

            stereo_Stereo_fisheye_1stereoRectify_10(K1._nativeObj, D1._nativeObj, K2._nativeObj, D2._nativeObj, imageSize.width, imageSize.height, R._nativeObj, tvec._nativeObj, R1._nativeObj, R2._nativeObj, P1._nativeObj, P2._nativeObj, Q._nativeObj, flags, newImageSize.width, newImageSize.height, balance, fov_scale);

        }

        /// <summary>
        ///  Stereo rectification for fisheye camera model
        /// </summary>
        /// <param name="K1">
        /// First camera intrinsic matrix.
        /// </param>
        /// <param name="D1">
        /// First camera distortion parameters.
        /// </param>
        /// <param name="K2">
        /// Second camera intrinsic matrix.
        /// </param>
        /// <param name="D2">
        /// Second camera distortion parameters.
        /// </param>
        /// <param name="imageSize">
        /// Size of the image used for stereo calibration.
        /// </param>
        /// <param name="R">
        /// Rotation matrix between the coordinate systems of the first and the second
        ///  cameras.
        /// </param>
        /// <param name="tvec">
        /// Translation vector between coordinate systems of the cameras.
        /// </param>
        /// <param name="R1">
        /// Output 3x3 rectification transform (rotation matrix) for the first camera.
        /// </param>
        /// <param name="R2">
        /// Output 3x3 rectification transform (rotation matrix) for the second camera.
        /// </param>
        /// <param name="P1">
        /// Output 3x4 projection matrix in the new (rectified) coordinate systems for the first
        ///  camera.
        /// </param>
        /// <param name="P2">
        /// Output 3x4 projection matrix in the new (rectified) coordinate systems for the second
        ///  camera.
        /// </param>
        /// <param name="Q">
        /// Output \f$4 \times 4\f$ disparity-to-depth mapping matrix (see reprojectImageTo3D ).
        /// </param>
        /// <param name="flags">
        /// Operation flags that may be zero or @ref cv::CALIB_ZERO_DISPARITY . If the flag is set,
        ///  the function makes the principal points of each camera have the same pixel coordinates in the
        ///  rectified views. And if the flag is not set, the function may still shift the images in the
        ///  horizontal or vertical direction (depending on the orientation of epipolar lines) to maximize the
        ///  useful image area.
        /// </param>
        /// <param name="newImageSize">
        /// New image resolution after rectification. The same size should be passed to
        ///  #initUndistortRectifyMap (see the stereo_calib.cpp sample in OpenCV samples directory). When (0,0)
        ///  is passed (default), it is set to the original imageSize . Setting it to larger value can help you
        ///  preserve details in the original image, especially when there is a big radial distortion.
        /// </param>
        /// <param name="balance">
        /// Sets the new focal length in range between the min focal length and the max focal
        ///  length. Balance is in range of [0, 1].
        /// </param>
        /// <param name="fov_scale">
        /// Divisor for new focal length.
        /// </param>
        public static void fisheye_stereoRectify(Mat K1, Mat D1, Mat K2, Mat D2, Size imageSize, Mat R, Mat tvec, Mat R1, Mat R2, Mat P1, Mat P2, Mat Q, int flags, Size newImageSize, double balance)
        {
            K1?.ThrowIfDisposed();
            D1?.ThrowIfDisposed();
            K2?.ThrowIfDisposed();
            D2?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();
            R1?.ThrowIfDisposed();
            R2?.ThrowIfDisposed();
            P1?.ThrowIfDisposed();
            P2?.ThrowIfDisposed();
            Q?.ThrowIfDisposed();

            stereo_Stereo_fisheye_1stereoRectify_11(K1._nativeObj, D1._nativeObj, K2._nativeObj, D2._nativeObj, imageSize.width, imageSize.height, R._nativeObj, tvec._nativeObj, R1._nativeObj, R2._nativeObj, P1._nativeObj, P2._nativeObj, Q._nativeObj, flags, newImageSize.width, newImageSize.height, balance);

        }

        /// <summary>
        ///  Stereo rectification for fisheye camera model
        /// </summary>
        /// <param name="K1">
        /// First camera intrinsic matrix.
        /// </param>
        /// <param name="D1">
        /// First camera distortion parameters.
        /// </param>
        /// <param name="K2">
        /// Second camera intrinsic matrix.
        /// </param>
        /// <param name="D2">
        /// Second camera distortion parameters.
        /// </param>
        /// <param name="imageSize">
        /// Size of the image used for stereo calibration.
        /// </param>
        /// <param name="R">
        /// Rotation matrix between the coordinate systems of the first and the second
        ///  cameras.
        /// </param>
        /// <param name="tvec">
        /// Translation vector between coordinate systems of the cameras.
        /// </param>
        /// <param name="R1">
        /// Output 3x3 rectification transform (rotation matrix) for the first camera.
        /// </param>
        /// <param name="R2">
        /// Output 3x3 rectification transform (rotation matrix) for the second camera.
        /// </param>
        /// <param name="P1">
        /// Output 3x4 projection matrix in the new (rectified) coordinate systems for the first
        ///  camera.
        /// </param>
        /// <param name="P2">
        /// Output 3x4 projection matrix in the new (rectified) coordinate systems for the second
        ///  camera.
        /// </param>
        /// <param name="Q">
        /// Output \f$4 \times 4\f$ disparity-to-depth mapping matrix (see reprojectImageTo3D ).
        /// </param>
        /// <param name="flags">
        /// Operation flags that may be zero or @ref cv::CALIB_ZERO_DISPARITY . If the flag is set,
        ///  the function makes the principal points of each camera have the same pixel coordinates in the
        ///  rectified views. And if the flag is not set, the function may still shift the images in the
        ///  horizontal or vertical direction (depending on the orientation of epipolar lines) to maximize the
        ///  useful image area.
        /// </param>
        /// <param name="newImageSize">
        /// New image resolution after rectification. The same size should be passed to
        ///  #initUndistortRectifyMap (see the stereo_calib.cpp sample in OpenCV samples directory). When (0,0)
        ///  is passed (default), it is set to the original imageSize . Setting it to larger value can help you
        ///  preserve details in the original image, especially when there is a big radial distortion.
        /// </param>
        /// <param name="balance">
        /// Sets the new focal length in range between the min focal length and the max focal
        ///  length. Balance is in range of [0, 1].
        /// </param>
        /// <param name="fov_scale">
        /// Divisor for new focal length.
        /// </param>
        public static void fisheye_stereoRectify(Mat K1, Mat D1, Mat K2, Mat D2, Size imageSize, Mat R, Mat tvec, Mat R1, Mat R2, Mat P1, Mat P2, Mat Q, int flags, Size newImageSize)
        {
            K1?.ThrowIfDisposed();
            D1?.ThrowIfDisposed();
            K2?.ThrowIfDisposed();
            D2?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();
            R1?.ThrowIfDisposed();
            R2?.ThrowIfDisposed();
            P1?.ThrowIfDisposed();
            P2?.ThrowIfDisposed();
            Q?.ThrowIfDisposed();

            stereo_Stereo_fisheye_1stereoRectify_12(K1._nativeObj, D1._nativeObj, K2._nativeObj, D2._nativeObj, imageSize.width, imageSize.height, R._nativeObj, tvec._nativeObj, R1._nativeObj, R2._nativeObj, P1._nativeObj, P2._nativeObj, Q._nativeObj, flags, newImageSize.width, newImageSize.height);

        }

        /// <summary>
        ///  Stereo rectification for fisheye camera model
        /// </summary>
        /// <param name="K1">
        /// First camera intrinsic matrix.
        /// </param>
        /// <param name="D1">
        /// First camera distortion parameters.
        /// </param>
        /// <param name="K2">
        /// Second camera intrinsic matrix.
        /// </param>
        /// <param name="D2">
        /// Second camera distortion parameters.
        /// </param>
        /// <param name="imageSize">
        /// Size of the image used for stereo calibration.
        /// </param>
        /// <param name="R">
        /// Rotation matrix between the coordinate systems of the first and the second
        ///  cameras.
        /// </param>
        /// <param name="tvec">
        /// Translation vector between coordinate systems of the cameras.
        /// </param>
        /// <param name="R1">
        /// Output 3x3 rectification transform (rotation matrix) for the first camera.
        /// </param>
        /// <param name="R2">
        /// Output 3x3 rectification transform (rotation matrix) for the second camera.
        /// </param>
        /// <param name="P1">
        /// Output 3x4 projection matrix in the new (rectified) coordinate systems for the first
        ///  camera.
        /// </param>
        /// <param name="P2">
        /// Output 3x4 projection matrix in the new (rectified) coordinate systems for the second
        ///  camera.
        /// </param>
        /// <param name="Q">
        /// Output \f$4 \times 4\f$ disparity-to-depth mapping matrix (see reprojectImageTo3D ).
        /// </param>
        /// <param name="flags">
        /// Operation flags that may be zero or @ref cv::CALIB_ZERO_DISPARITY . If the flag is set,
        ///  the function makes the principal points of each camera have the same pixel coordinates in the
        ///  rectified views. And if the flag is not set, the function may still shift the images in the
        ///  horizontal or vertical direction (depending on the orientation of epipolar lines) to maximize the
        ///  useful image area.
        /// </param>
        /// <param name="newImageSize">
        /// New image resolution after rectification. The same size should be passed to
        ///  #initUndistortRectifyMap (see the stereo_calib.cpp sample in OpenCV samples directory). When (0,0)
        ///  is passed (default), it is set to the original imageSize . Setting it to larger value can help you
        ///  preserve details in the original image, especially when there is a big radial distortion.
        /// </param>
        /// <param name="balance">
        /// Sets the new focal length in range between the min focal length and the max focal
        ///  length. Balance is in range of [0, 1].
        /// </param>
        /// <param name="fov_scale">
        /// Divisor for new focal length.
        /// </param>
        public static void fisheye_stereoRectify(Mat K1, Mat D1, Mat K2, Mat D2, Size imageSize, Mat R, Mat tvec, Mat R1, Mat R2, Mat P1, Mat P2, Mat Q, int flags)
        {
            K1?.ThrowIfDisposed();
            D1?.ThrowIfDisposed();
            K2?.ThrowIfDisposed();
            D2?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();
            R1?.ThrowIfDisposed();
            R2?.ThrowIfDisposed();
            P1?.ThrowIfDisposed();
            P2?.ThrowIfDisposed();
            Q?.ThrowIfDisposed();

            stereo_Stereo_fisheye_1stereoRectify_13(K1._nativeObj, D1._nativeObj, K2._nativeObj, D2._nativeObj, imageSize.width, imageSize.height, R._nativeObj, tvec._nativeObj, R1._nativeObj, R2._nativeObj, P1._nativeObj, P2._nativeObj, Q._nativeObj, flags);

        }

        //
        // C++:  void cv::filterSpeckles(Mat& img, double newVal, int maxSpeckleSize, double maxDiff, Mat& buf = Mat())
        //

        /// <summary>
        ///  Filters off small noise blobs (speckles) in the disparity map
        /// </summary>
        /// <param name="img">
        /// The input 16-bit signed disparity image
        /// </param>
        /// <param name="newVal">
        /// The disparity value used to paint-off the speckles
        /// </param>
        /// <param name="maxSpeckleSize">
        /// The maximum speckle size to consider it a speckle. Larger blobs are not
        ///  affected by the algorithm
        /// </param>
        /// <param name="maxDiff">
        /// Maximum difference between neighbor disparity pixels to put them into the same
        ///  blob. Note that since StereoBM, StereoSGBM and may be other algorithms return a fixed-point
        ///  disparity map, where disparity values are multiplied by 16, this scale factor should be taken into
        ///  account when specifying this parameter value.
        /// </param>
        /// <param name="buf">
        /// The optional temporary buffer to avoid memory allocation within the function.
        /// </param>
        public static void filterSpeckles(Mat img, double newVal, int maxSpeckleSize, double maxDiff, Mat buf)
        {
            img?.ThrowIfDisposed();
            buf?.ThrowIfDisposed();

            stereo_Stereo_filterSpeckles_10(img._nativeObj, newVal, maxSpeckleSize, maxDiff, buf._nativeObj);

        }

        /// <summary>
        ///  Filters off small noise blobs (speckles) in the disparity map
        /// </summary>
        /// <param name="img">
        /// The input 16-bit signed disparity image
        /// </param>
        /// <param name="newVal">
        /// The disparity value used to paint-off the speckles
        /// </param>
        /// <param name="maxSpeckleSize">
        /// The maximum speckle size to consider it a speckle. Larger blobs are not
        ///  affected by the algorithm
        /// </param>
        /// <param name="maxDiff">
        /// Maximum difference between neighbor disparity pixels to put them into the same
        ///  blob. Note that since StereoBM, StereoSGBM and may be other algorithms return a fixed-point
        ///  disparity map, where disparity values are multiplied by 16, this scale factor should be taken into
        ///  account when specifying this parameter value.
        /// </param>
        /// <param name="buf">
        /// The optional temporary buffer to avoid memory allocation within the function.
        /// </param>
        public static void filterSpeckles(Mat img, double newVal, int maxSpeckleSize, double maxDiff)
        {
            img?.ThrowIfDisposed();

            stereo_Stereo_filterSpeckles_11(img._nativeObj, newVal, maxSpeckleSize, maxDiff);

        }

        //
        // C++:  Rect cv::getValidDisparityROI(Rect roi1, Rect roi2, int minDisparity, int numberOfDisparities, int blockSize)
        //

        public static Rect getValidDisparityROI(Rect roi1, Rect roi2, int minDisparity, int numberOfDisparities, int blockSize)
        {

            double[] tmpArray = new double[4];
            stereo_Stereo_getValidDisparityROI_10(roi1.x, roi1.y, roi1.width, roi1.height, roi2.x, roi2.y, roi2.width, roi2.height, minDisparity, numberOfDisparities, blockSize, tmpArray);
            Rect retVal = new Rect(tmpArray);

            return retVal;
        }

        //
        // C++:  void cv::validateDisparity(Mat& disparity, Mat cost, int minDisparity, int numberOfDisparities, int disp12MaxDisp = 1)
        //

        public static void validateDisparity(Mat disparity, Mat cost, int minDisparity, int numberOfDisparities, int disp12MaxDisp)
        {
            disparity?.ThrowIfDisposed();
            cost?.ThrowIfDisposed();

            stereo_Stereo_validateDisparity_10(disparity._nativeObj, cost._nativeObj, minDisparity, numberOfDisparities, disp12MaxDisp);

        }

        public static void validateDisparity(Mat disparity, Mat cost, int minDisparity, int numberOfDisparities)
        {
            disparity?.ThrowIfDisposed();
            cost?.ThrowIfDisposed();

            stereo_Stereo_validateDisparity_11(disparity._nativeObj, cost._nativeObj, minDisparity, numberOfDisparities);

        }

        //
        // C++:  void cv::reprojectImageTo3D(Mat disparity, Mat& _3dImage, Mat Q, bool handleMissingValues = false, int ddepth = -1)
        //

        /// <summary>
        ///  Reprojects a disparity image to 3D space.
        /// </summary>
        /// <param name="disparity">
        /// Input single-channel 8-bit unsigned, 16-bit signed, 32-bit signed or 32-bit
        ///  floating-point disparity image. The values of 8-bit / 16-bit signed formats are assumed to have no
        ///  fractional bits. If the disparity is 16-bit signed format, as computed by @ref StereoBM or
        ///  @ref StereoSGBM and maybe other algorithms, it should be divided by 16 (and scaled to float) before
        ///  being used here.
        /// </param>
        /// <param name="_3dImage">
        /// Output 3-channel floating-point image of the same size as disparity. Each element of
        ///  _3dImage(x,y) contains 3D coordinates of the point (x,y) computed from the disparity map. If one
        ///  uses Q obtained by @ref stereoRectify, then the returned points are represented in the first
        ///  camera's rectified coordinate system.
        /// </param>
        /// <param name="Q">
        /// \f$4 \times 4\f$ perspective transformation matrix that can be obtained with
        ///  @ref stereoRectify.
        /// </param>
        /// <param name="handleMissingValues">
        /// Indicates, whether the function should handle missing values (i.e.
        ///  points where the disparity was not computed). If handleMissingValues=true, then pixels with the
        ///  minimal disparity that corresponds to the outliers (see StereoMatcher::compute ) are transformed
        ///  to 3D points with a very large Z value (currently set to 10000).
        /// </param>
        /// <param name="ddepth">
        /// The optional output array depth. If it is -1, the output image will have CV_32F
        ///  depth. ddepth can also be set to CV_16S, CV_32S or CV_32F.
        /// </param>
        /// <remarks>
        ///  The function transforms a single-channel disparity map to a 3-channel image representing a 3D
        ///  surface. That is, for each pixel (x,y) and the corresponding disparity d=disparity(x,y) , it
        ///  computes:
        ///  
        ///  \f[\begin{bmatrix}
        ///  X \\
        ///  Y \\
        ///  Z \\
        ///  W
        ///  \end{bmatrix} = Q \begin{bmatrix}
        ///  x \\
        ///  y \\
        ///  \texttt{disparity} (x,y) \\
        ///  1
        ///  \end{bmatrix}.\f]
        ///  
        ///  @sa
        ///     To reproject a sparse set of points {(x,y,d),...} to 3D space, use perspectiveTransform.
        /// </remarks>
        public static void reprojectImageTo3D(Mat disparity, Mat _3dImage, Mat Q, bool handleMissingValues, int ddepth)
        {
            disparity?.ThrowIfDisposed();
            _3dImage?.ThrowIfDisposed();
            Q?.ThrowIfDisposed();

            stereo_Stereo_reprojectImageTo3D_10(disparity._nativeObj, _3dImage._nativeObj, Q._nativeObj, handleMissingValues, ddepth);

        }

        /// <summary>
        ///  Reprojects a disparity image to 3D space.
        /// </summary>
        /// <param name="disparity">
        /// Input single-channel 8-bit unsigned, 16-bit signed, 32-bit signed or 32-bit
        ///  floating-point disparity image. The values of 8-bit / 16-bit signed formats are assumed to have no
        ///  fractional bits. If the disparity is 16-bit signed format, as computed by @ref StereoBM or
        ///  @ref StereoSGBM and maybe other algorithms, it should be divided by 16 (and scaled to float) before
        ///  being used here.
        /// </param>
        /// <param name="_3dImage">
        /// Output 3-channel floating-point image of the same size as disparity. Each element of
        ///  _3dImage(x,y) contains 3D coordinates of the point (x,y) computed from the disparity map. If one
        ///  uses Q obtained by @ref stereoRectify, then the returned points are represented in the first
        ///  camera's rectified coordinate system.
        /// </param>
        /// <param name="Q">
        /// \f$4 \times 4\f$ perspective transformation matrix that can be obtained with
        ///  @ref stereoRectify.
        /// </param>
        /// <param name="handleMissingValues">
        /// Indicates, whether the function should handle missing values (i.e.
        ///  points where the disparity was not computed). If handleMissingValues=true, then pixels with the
        ///  minimal disparity that corresponds to the outliers (see StereoMatcher::compute ) are transformed
        ///  to 3D points with a very large Z value (currently set to 10000).
        /// </param>
        /// <param name="ddepth">
        /// The optional output array depth. If it is -1, the output image will have CV_32F
        ///  depth. ddepth can also be set to CV_16S, CV_32S or CV_32F.
        /// </param>
        /// <remarks>
        ///  The function transforms a single-channel disparity map to a 3-channel image representing a 3D
        ///  surface. That is, for each pixel (x,y) and the corresponding disparity d=disparity(x,y) , it
        ///  computes:
        ///  
        ///  \f[\begin{bmatrix}
        ///  X \\
        ///  Y \\
        ///  Z \\
        ///  W
        ///  \end{bmatrix} = Q \begin{bmatrix}
        ///  x \\
        ///  y \\
        ///  \texttt{disparity} (x,y) \\
        ///  1
        ///  \end{bmatrix}.\f]
        ///  
        ///  @sa
        ///     To reproject a sparse set of points {(x,y,d),...} to 3D space, use perspectiveTransform.
        /// </remarks>
        public static void reprojectImageTo3D(Mat disparity, Mat _3dImage, Mat Q, bool handleMissingValues)
        {
            disparity?.ThrowIfDisposed();
            _3dImage?.ThrowIfDisposed();
            Q?.ThrowIfDisposed();

            stereo_Stereo_reprojectImageTo3D_11(disparity._nativeObj, _3dImage._nativeObj, Q._nativeObj, handleMissingValues);

        }

        /// <summary>
        ///  Reprojects a disparity image to 3D space.
        /// </summary>
        /// <param name="disparity">
        /// Input single-channel 8-bit unsigned, 16-bit signed, 32-bit signed or 32-bit
        ///  floating-point disparity image. The values of 8-bit / 16-bit signed formats are assumed to have no
        ///  fractional bits. If the disparity is 16-bit signed format, as computed by @ref StereoBM or
        ///  @ref StereoSGBM and maybe other algorithms, it should be divided by 16 (and scaled to float) before
        ///  being used here.
        /// </param>
        /// <param name="_3dImage">
        /// Output 3-channel floating-point image of the same size as disparity. Each element of
        ///  _3dImage(x,y) contains 3D coordinates of the point (x,y) computed from the disparity map. If one
        ///  uses Q obtained by @ref stereoRectify, then the returned points are represented in the first
        ///  camera's rectified coordinate system.
        /// </param>
        /// <param name="Q">
        /// \f$4 \times 4\f$ perspective transformation matrix that can be obtained with
        ///  @ref stereoRectify.
        /// </param>
        /// <param name="handleMissingValues">
        /// Indicates, whether the function should handle missing values (i.e.
        ///  points where the disparity was not computed). If handleMissingValues=true, then pixels with the
        ///  minimal disparity that corresponds to the outliers (see StereoMatcher::compute ) are transformed
        ///  to 3D points with a very large Z value (currently set to 10000).
        /// </param>
        /// <param name="ddepth">
        /// The optional output array depth. If it is -1, the output image will have CV_32F
        ///  depth. ddepth can also be set to CV_16S, CV_32S or CV_32F.
        /// </param>
        /// <remarks>
        ///  The function transforms a single-channel disparity map to a 3-channel image representing a 3D
        ///  surface. That is, for each pixel (x,y) and the corresponding disparity d=disparity(x,y) , it
        ///  computes:
        ///  
        ///  \f[\begin{bmatrix}
        ///  X \\
        ///  Y \\
        ///  Z \\
        ///  W
        ///  \end{bmatrix} = Q \begin{bmatrix}
        ///  x \\
        ///  y \\
        ///  \texttt{disparity} (x,y) \\
        ///  1
        ///  \end{bmatrix}.\f]
        ///  
        ///  @sa
        ///     To reproject a sparse set of points {(x,y,d),...} to 3D space, use perspectiveTransform.
        /// </remarks>
        public static void reprojectImageTo3D(Mat disparity, Mat _3dImage, Mat Q)
        {
            disparity?.ThrowIfDisposed();
            _3dImage?.ThrowIfDisposed();
            Q?.ThrowIfDisposed();

            stereo_Stereo_reprojectImageTo3D_12(disparity._nativeObj, _3dImage._nativeObj, Q._nativeObj);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:  void cv::stereoRectify(Mat cameraMatrix1, Mat distCoeffs1, Mat cameraMatrix2, Mat distCoeffs2, Size imageSize, Mat R, Mat T, Mat& R1, Mat& R2, Mat& P1, Mat& P2, Mat& Q, int flags = STEREO_ZERO_DISPARITY, double alpha = -1, Size newImageSize = Size(), Rect* validPixROI1 = 0, Rect* validPixROI2 = 0)
        [DllImport(LIBNAME)]
        private static extern void stereo_Stereo_stereoRectify_10(IntPtr cameraMatrix1_nativeObj, IntPtr distCoeffs1_nativeObj, IntPtr cameraMatrix2_nativeObj, IntPtr distCoeffs2_nativeObj, double imageSize_width, double imageSize_height, IntPtr R_nativeObj, IntPtr T_nativeObj, IntPtr R1_nativeObj, IntPtr R2_nativeObj, IntPtr P1_nativeObj, IntPtr P2_nativeObj, IntPtr Q_nativeObj, int flags, double alpha, double newImageSize_width, double newImageSize_height, double[] validPixROI1_out, double[] validPixROI2_out);
        [DllImport(LIBNAME)]
        private static extern void stereo_Stereo_stereoRectify_11(IntPtr cameraMatrix1_nativeObj, IntPtr distCoeffs1_nativeObj, IntPtr cameraMatrix2_nativeObj, IntPtr distCoeffs2_nativeObj, double imageSize_width, double imageSize_height, IntPtr R_nativeObj, IntPtr T_nativeObj, IntPtr R1_nativeObj, IntPtr R2_nativeObj, IntPtr P1_nativeObj, IntPtr P2_nativeObj, IntPtr Q_nativeObj, int flags, double alpha, double newImageSize_width, double newImageSize_height, double[] validPixROI1_out);
        [DllImport(LIBNAME)]
        private static extern void stereo_Stereo_stereoRectify_12(IntPtr cameraMatrix1_nativeObj, IntPtr distCoeffs1_nativeObj, IntPtr cameraMatrix2_nativeObj, IntPtr distCoeffs2_nativeObj, double imageSize_width, double imageSize_height, IntPtr R_nativeObj, IntPtr T_nativeObj, IntPtr R1_nativeObj, IntPtr R2_nativeObj, IntPtr P1_nativeObj, IntPtr P2_nativeObj, IntPtr Q_nativeObj, int flags, double alpha, double newImageSize_width, double newImageSize_height);
        [DllImport(LIBNAME)]
        private static extern void stereo_Stereo_stereoRectify_13(IntPtr cameraMatrix1_nativeObj, IntPtr distCoeffs1_nativeObj, IntPtr cameraMatrix2_nativeObj, IntPtr distCoeffs2_nativeObj, double imageSize_width, double imageSize_height, IntPtr R_nativeObj, IntPtr T_nativeObj, IntPtr R1_nativeObj, IntPtr R2_nativeObj, IntPtr P1_nativeObj, IntPtr P2_nativeObj, IntPtr Q_nativeObj, int flags, double alpha);
        [DllImport(LIBNAME)]
        private static extern void stereo_Stereo_stereoRectify_14(IntPtr cameraMatrix1_nativeObj, IntPtr distCoeffs1_nativeObj, IntPtr cameraMatrix2_nativeObj, IntPtr distCoeffs2_nativeObj, double imageSize_width, double imageSize_height, IntPtr R_nativeObj, IntPtr T_nativeObj, IntPtr R1_nativeObj, IntPtr R2_nativeObj, IntPtr P1_nativeObj, IntPtr P2_nativeObj, IntPtr Q_nativeObj, int flags);
        [DllImport(LIBNAME)]
        private static extern void stereo_Stereo_stereoRectify_15(IntPtr cameraMatrix1_nativeObj, IntPtr distCoeffs1_nativeObj, IntPtr cameraMatrix2_nativeObj, IntPtr distCoeffs2_nativeObj, double imageSize_width, double imageSize_height, IntPtr R_nativeObj, IntPtr T_nativeObj, IntPtr R1_nativeObj, IntPtr R2_nativeObj, IntPtr P1_nativeObj, IntPtr P2_nativeObj, IntPtr Q_nativeObj);

        // C++:  bool cv::stereoRectifyUncalibrated(Mat points1, Mat points2, Mat F, Size imgSize, Mat& H1, Mat& H2, double threshold = 5)
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool stereo_Stereo_stereoRectifyUncalibrated_10(IntPtr points1_nativeObj, IntPtr points2_nativeObj, IntPtr F_nativeObj, double imgSize_width, double imgSize_height, IntPtr H1_nativeObj, IntPtr H2_nativeObj, double threshold);
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool stereo_Stereo_stereoRectifyUncalibrated_11(IntPtr points1_nativeObj, IntPtr points2_nativeObj, IntPtr F_nativeObj, double imgSize_width, double imgSize_height, IntPtr H1_nativeObj, IntPtr H2_nativeObj);

        // C++:  void cv::fisheye::stereoRectify(Mat K1, Mat D1, Mat K2, Mat D2, Size imageSize, Mat R, Mat tvec, Mat& R1, Mat& R2, Mat& P1, Mat& P2, Mat& Q, int flags, Size newImageSize = Size(), double balance = 0.0, double fov_scale = 1.0)
        [DllImport(LIBNAME)]
        private static extern void stereo_Stereo_fisheye_1stereoRectify_10(IntPtr K1_nativeObj, IntPtr D1_nativeObj, IntPtr K2_nativeObj, IntPtr D2_nativeObj, double imageSize_width, double imageSize_height, IntPtr R_nativeObj, IntPtr tvec_nativeObj, IntPtr R1_nativeObj, IntPtr R2_nativeObj, IntPtr P1_nativeObj, IntPtr P2_nativeObj, IntPtr Q_nativeObj, int flags, double newImageSize_width, double newImageSize_height, double balance, double fov_scale);
        [DllImport(LIBNAME)]
        private static extern void stereo_Stereo_fisheye_1stereoRectify_11(IntPtr K1_nativeObj, IntPtr D1_nativeObj, IntPtr K2_nativeObj, IntPtr D2_nativeObj, double imageSize_width, double imageSize_height, IntPtr R_nativeObj, IntPtr tvec_nativeObj, IntPtr R1_nativeObj, IntPtr R2_nativeObj, IntPtr P1_nativeObj, IntPtr P2_nativeObj, IntPtr Q_nativeObj, int flags, double newImageSize_width, double newImageSize_height, double balance);
        [DllImport(LIBNAME)]
        private static extern void stereo_Stereo_fisheye_1stereoRectify_12(IntPtr K1_nativeObj, IntPtr D1_nativeObj, IntPtr K2_nativeObj, IntPtr D2_nativeObj, double imageSize_width, double imageSize_height, IntPtr R_nativeObj, IntPtr tvec_nativeObj, IntPtr R1_nativeObj, IntPtr R2_nativeObj, IntPtr P1_nativeObj, IntPtr P2_nativeObj, IntPtr Q_nativeObj, int flags, double newImageSize_width, double newImageSize_height);
        [DllImport(LIBNAME)]
        private static extern void stereo_Stereo_fisheye_1stereoRectify_13(IntPtr K1_nativeObj, IntPtr D1_nativeObj, IntPtr K2_nativeObj, IntPtr D2_nativeObj, double imageSize_width, double imageSize_height, IntPtr R_nativeObj, IntPtr tvec_nativeObj, IntPtr R1_nativeObj, IntPtr R2_nativeObj, IntPtr P1_nativeObj, IntPtr P2_nativeObj, IntPtr Q_nativeObj, int flags);

        // C++:  void cv::filterSpeckles(Mat& img, double newVal, int maxSpeckleSize, double maxDiff, Mat& buf = Mat())
        [DllImport(LIBNAME)]
        private static extern void stereo_Stereo_filterSpeckles_10(IntPtr img_nativeObj, double newVal, int maxSpeckleSize, double maxDiff, IntPtr buf_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void stereo_Stereo_filterSpeckles_11(IntPtr img_nativeObj, double newVal, int maxSpeckleSize, double maxDiff);

        // C++:  Rect cv::getValidDisparityROI(Rect roi1, Rect roi2, int minDisparity, int numberOfDisparities, int blockSize)
        [DllImport(LIBNAME)]
        private static extern void stereo_Stereo_getValidDisparityROI_10(int roi1_x, int roi1_y, int roi1_width, int roi1_height, int roi2_x, int roi2_y, int roi2_width, int roi2_height, int minDisparity, int numberOfDisparities, int blockSize, double[] retVal);

        // C++:  void cv::validateDisparity(Mat& disparity, Mat cost, int minDisparity, int numberOfDisparities, int disp12MaxDisp = 1)
        [DllImport(LIBNAME)]
        private static extern void stereo_Stereo_validateDisparity_10(IntPtr disparity_nativeObj, IntPtr cost_nativeObj, int minDisparity, int numberOfDisparities, int disp12MaxDisp);
        [DllImport(LIBNAME)]
        private static extern void stereo_Stereo_validateDisparity_11(IntPtr disparity_nativeObj, IntPtr cost_nativeObj, int minDisparity, int numberOfDisparities);

        // C++:  void cv::reprojectImageTo3D(Mat disparity, Mat& _3dImage, Mat Q, bool handleMissingValues = false, int ddepth = -1)
        [DllImport(LIBNAME)]
        private static extern void stereo_Stereo_reprojectImageTo3D_10(IntPtr disparity_nativeObj, IntPtr _3dImage_nativeObj, IntPtr Q_nativeObj, [MarshalAs(UnmanagedType.U1)] bool handleMissingValues, int ddepth);
        [DllImport(LIBNAME)]
        private static extern void stereo_Stereo_reprojectImageTo3D_11(IntPtr disparity_nativeObj, IntPtr _3dImage_nativeObj, IntPtr Q_nativeObj, [MarshalAs(UnmanagedType.U1)] bool handleMissingValues);
        [DllImport(LIBNAME)]
        private static extern void stereo_Stereo_reprojectImageTo3D_12(IntPtr disparity_nativeObj, IntPtr _3dImage_nativeObj, IntPtr Q_nativeObj);

    }
}
