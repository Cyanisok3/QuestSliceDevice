using System;
using System.Collections.Generic;
using OpenCVForUnity.CalibModule;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.ImgprocModule;

namespace OpenCVForUnity.Extensions
{
    /// <summary>
    /// OpenCV AR utilities (engine-independent: drawing, frustum, projection, pose, Mat4d TRS).
    /// </summary>
    public static partial class OpenCVARUtils
    {
        private const double DEG2RAD = Math.PI / 180.0;
        private const double RAD2DEG = 180.0 / Math.PI;
        private const double QUAT_EPSILON = 1e-12;
        private const double RVEC_EPSILON = 1e-12;

        /// <summary>
        /// 4×4 matrix (row-major layout: <c>mRC</c> is row <c>R</c>, column <c>C</c>).
        /// </summary>
        public struct Mat4d
        {
            public double M00, M01, M02, M03;
            public double M10, M11, M12, M13;
            public double M20, M21, M22, M23;
            public double M30, M31, M32, M33;

            /// <summary>
            /// Gets the identity matrix.
            /// </summary>
            /// <returns>4×4 identity matrix.</returns>
            public static Mat4d Identity
            {
                get
                {
                    Mat4d m = default;
                    m.M00 = 1.0;
                    m.M11 = 1.0;
                    m.M22 = 1.0;
                    m.M33 = 1.0;
                    return m;
                }
            }

            /// <summary>
            /// Gets or sets the element at the specified row and column.
            /// </summary>
            /// <param name="row">Row index (0..3).</param>
            /// <param name="col">Column index (0..3).</param>
            /// <returns>The element at [<paramref name="row"/>, <paramref name="col"/>].</returns>
            /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="row"/> or <paramref name="col"/> is outside 0..3.</exception>
            public double this[int row, int col]
            {
                readonly get
                {
                    switch (row * 4 + col)
                    {
                        case 0: return M00;
                        case 1: return M01;
                        case 2: return M02;
                        case 3: return M03;
                        case 4: return M10;
                        case 5: return M11;
                        case 6: return M12;
                        case 7: return M13;
                        case 8: return M20;
                        case 9: return M21;
                        case 10: return M22;
                        case 11: return M23;
                        case 12: return M30;
                        case 13: return M31;
                        case 14: return M32;
                        case 15: return M33;
                        default:
                            throw new ArgumentOutOfRangeException("row/col must be in 0..3");
                    }
                }
                set
                {
                    switch (row * 4 + col)
                    {
                        case 0: M00 = value; break;
                        case 1: M01 = value; break;
                        case 2: M02 = value; break;
                        case 3: M03 = value; break;
                        case 4: M10 = value; break;
                        case 5: M11 = value; break;
                        case 6: M12 = value; break;
                        case 7: M13 = value; break;
                        case 8: M20 = value; break;
                        case 9: M21 = value; break;
                        case 10: M22 = value; break;
                        case 11: M23 = value; break;
                        case 12: M30 = value; break;
                        case 13: M31 = value; break;
                        case 14: M32 = value; break;
                        case 15: M33 = value; break;
                        default:
                            throw new ArgumentOutOfRangeException("row/col must be in 0..3");
                    }
                }
            }

            /// <summary>
            /// Multiplies two matrices (row-major): result = a * b.
            /// </summary>
            /// <param name="a">Left-hand matrix.</param>
            /// <param name="b">Right-hand matrix.</param>
            /// <returns>The product <c>a * b</c>.</returns>
            public static Mat4d Multiply(in Mat4d a, in Mat4d b)
            {
                Mat4d r = default;
                r.M00 = a.M00 * b.M00 + a.M01 * b.M10 + a.M02 * b.M20 + a.M03 * b.M30;
                r.M01 = a.M00 * b.M01 + a.M01 * b.M11 + a.M02 * b.M21 + a.M03 * b.M31;
                r.M02 = a.M00 * b.M02 + a.M01 * b.M12 + a.M02 * b.M22 + a.M03 * b.M32;
                r.M03 = a.M00 * b.M03 + a.M01 * b.M13 + a.M02 * b.M23 + a.M03 * b.M33;

                r.M10 = a.M10 * b.M00 + a.M11 * b.M10 + a.M12 * b.M20 + a.M13 * b.M30;
                r.M11 = a.M10 * b.M01 + a.M11 * b.M11 + a.M12 * b.M21 + a.M13 * b.M31;
                r.M12 = a.M10 * b.M02 + a.M11 * b.M12 + a.M12 * b.M22 + a.M13 * b.M32;
                r.M13 = a.M10 * b.M03 + a.M11 * b.M13 + a.M12 * b.M23 + a.M13 * b.M33;

                r.M20 = a.M20 * b.M00 + a.M21 * b.M10 + a.M22 * b.M20 + a.M23 * b.M30;
                r.M21 = a.M20 * b.M01 + a.M21 * b.M11 + a.M22 * b.M21 + a.M23 * b.M31;
                r.M22 = a.M20 * b.M02 + a.M21 * b.M12 + a.M22 * b.M22 + a.M23 * b.M32;
                r.M23 = a.M20 * b.M03 + a.M21 * b.M13 + a.M22 * b.M23 + a.M23 * b.M33;

                r.M30 = a.M30 * b.M00 + a.M31 * b.M10 + a.M32 * b.M20 + a.M33 * b.M30;
                r.M31 = a.M30 * b.M01 + a.M31 * b.M11 + a.M32 * b.M21 + a.M33 * b.M31;
                r.M32 = a.M30 * b.M02 + a.M31 * b.M12 + a.M32 * b.M22 + a.M33 * b.M32;
                r.M33 = a.M30 * b.M03 + a.M31 * b.M13 + a.M32 * b.M23 + a.M33 * b.M33;
                return r;
            }

            /// <summary>
            /// Creates a Mat4d from a row-major span of 16 doubles.
            /// </summary>
            /// <param name="values">Row-major matrix elements (length must be 16).</param>
            /// <returns>The constructed matrix.</returns>
            /// <exception cref="ArgumentException">Thrown when <paramref name="values"/>.Length is not 16.</exception>
            public static Mat4d FromSpan(ReadOnlySpan<double> values)
            {
                if (values.Length != 16)
                {
                    throw new ArgumentException("values.Length != 16", nameof(values));
                }

                Mat4d m = default;
                m.M00 = values[0]; m.M01 = values[1]; m.M02 = values[2]; m.M03 = values[3];
                m.M10 = values[4]; m.M11 = values[5]; m.M12 = values[6]; m.M13 = values[7];
                m.M20 = values[8]; m.M21 = values[9]; m.M22 = values[10]; m.M23 = values[11];
                m.M30 = values[12]; m.M31 = values[13]; m.M32 = values[14]; m.M33 = values[15];
                return m;
            }

            /// <summary>
            /// Copies this matrix to a row-major span of 16 doubles.
            /// </summary>
            /// <param name="destination">Destination span (length must be 16).</param>
            /// <exception cref="ArgumentException">Thrown when <paramref name="destination"/>.Length is not 16.</exception>
            public readonly void CopyTo(Span<double> destination)
            {
                if (destination.Length != 16)
                {
                    throw new ArgumentException("destination.Length != 16", nameof(destination));
                }

                destination[0] = M00; destination[1] = M01; destination[2] = M02; destination[3] = M03;
                destination[4] = M10; destination[5] = M11; destination[6] = M12; destination[7] = M13;
                destination[8] = M20; destination[9] = M21; destination[10] = M22; destination[11] = M23;
                destination[12] = M30; destination[13] = M31; destination[14] = M32; destination[15] = M33;
            }
        }

        /// <summary>
        /// Position and rotation pose data for AR utilities.
        /// Rotation is a unit quaternion stored as (x, y, z, w).
        /// </summary>
        public partial struct PoseData
        {
            /// <summary>Translation vector.</summary>
            public Vec3d Translation;
            /// <summary>Unit quaternion rotation (x, y, z, w).</summary>
            public Vec4d Rotation;
        }

        // Public Methods

        #region Drawing, frustum, and projection (Mat4d)

        /// <summary>
        /// Safe version of drawFrameAxes that skips drawing when tvec has a near-zero Z component.
        /// </summary>
        /// <param name="image">Target image to draw on.</param>
        /// <param name="cameraMatrix">3×3 camera intrinsic matrix.</param>
        /// <param name="distCoeffs">Distortion coefficients (may be empty).</param>
        /// <param name="rvec">Rotation vector (Rodrigues, CV_64F, at least 3 elements).</param>
        /// <param name="tvec">Translation vector (CV_64F, at least 3 elements). Drawing is skipped when Z &lt; 1e-4.</param>
        /// <param name="length">Axis length in world units.</param>
        /// <param name="thickness">Line thickness in pixels.</param>
        public static void SafeDrawFrameAxes(Mat image, Mat cameraMatrix, Mat distCoeffs, Mat rvec, Mat tvec, float length, int thickness = 3)
        {
            tvec?.ThrowIfDisposed();
            if (!tvec.isContinuous())
            {
                throw new ArgumentException("tvec is not continuous");
            }

            if (tvec.total() * tvec.channels() < 3)
            {
                throw new ArgumentException("tvec.total() * tvec.channels() < 3");
            }

            if (tvec.type() != CvType.CV_64FC(tvec.channels()))
            {
                throw new ArgumentException("tvec.type() != CvType.CV_64FC(tvec.channels())");
            }

            ReadOnlySpan<double> tvecSpan = tvec.AsSpan<double>();
            if (tvecSpan[2] < 1e-4)
            {
                return;
            }

            Imgproc.drawFrameAxes(image, cameraMatrix, distCoeffs, rvec, tvec, length, thickness);
        }

        /// <summary>
        /// Calculates frustum size at a given distance and FOV angle (degrees).
        /// </summary>
        /// <param name="distance">Distance from the camera along the view axis.</param>
        /// <param name="fov">Field of view angle in degrees.</param>
        /// <returns>Frustum width (or height, depending on which FOV is used) at <paramref name="distance"/>.</returns>
        public static float CalculateFrustumSize(float distance, float fov)
        {
            return (float)(2.0 * distance * Math.Tan(fov * 0.5 * DEG2RAD));
        }

        /// <summary>
        /// Calculates distance from frustum size and FOV angle (degrees).
        /// </summary>
        /// <param name="frustumSize">Frustum width (or height) at the target distance.</param>
        /// <param name="fov">Field of view angle in degrees.</param>
        /// <returns>Distance from the camera along the view axis.</returns>
        public static float CalculateDistance(float frustumSize, float fov)
        {
            return (float)(frustumSize * 0.5 / Math.Tan(fov * 0.5 * DEG2RAD));
        }

        /// <summary>
        /// Calculates FOV angle (degrees) from frustum size and distance.
        /// </summary>
        /// <param name="frustumSize">Frustum width (or height) at <paramref name="distance"/>.</param>
        /// <param name="distance">Distance from the camera along the view axis.</param>
        /// <returns>Field of view angle in degrees.</returns>
        public static float CalculateFOVAngle(float frustumSize, float distance)
        {
            return (float)(2.0 * Math.Atan(frustumSize * 0.5 / distance) * RAD2DEG);
        }

        /// <summary>
        /// Builds a 4×4 projection matrix from OpenCV-style camera intrinsics.
        /// <para>
        /// Convention (fixed for this core API): OpenCV image origin is top-left (Y down);
        /// the returned matrix uses a Y-up principal-point mapping
        /// (<c>m12 = -1 + 2*cy/height</c>), matching a common AR camera projection matrix layout
        /// in row-major <see cref="Mat4d"/> elements. No engine runtime is required.
        /// </para>
        /// </summary>
        /// <param name="fx">Focal length along the X axis (pixels).</param>
        /// <param name="fy">Focal length along the Y axis (pixels).</param>
        /// <param name="cx">Principal point X coordinate (pixels).</param>
        /// <param name="cy">Principal point Y coordinate (pixels).</param>
        /// <param name="width">Image width (pixels).</param>
        /// <param name="height">Image height (pixels).</param>
        /// <param name="near">Near clipping plane distance.</param>
        /// <param name="far">Far clipping plane distance.</param>
        /// <returns>Row-major 4×4 projection matrix.</returns>
        public static Mat4d CalculateProjectionMatrixFromCameraMatrixValues(
            double fx, double fy, double cx, double cy,
            double width, double height,
            double near = 0.01, double far = 2000.0)
        {
            Mat4d projectionMatrix = default;

            projectionMatrix.M00 = 2.0 * fx / width;
            projectionMatrix.M02 = 1.0 - 2.0 * cx / width;

            projectionMatrix.M11 = 2.0 * fy / height;
            projectionMatrix.M12 = -1.0 + 2.0 * cy / height;

            projectionMatrix.M22 = -(far + near) / (far - near);
            projectionMatrix.M23 = -2.0 * far * near / (far - near);
            projectionMatrix.M32 = -1.0;
            projectionMatrix.M33 = 0.0;

            return projectionMatrix;
        }

        /// <summary>
        /// Recovers OpenCV-style intrinsic values (fx, fy, cx, cy) from a projection matrix
        /// produced by <see cref="CalculateProjectionMatrixFromCameraMatrixValues"/>.
        /// Result is stored in a Mat4d with m00=fx, m11=fy, m02=cx, m12=cy, m22=1.
        /// </summary>
        /// <param name="projectionMatrix">Row-major projection matrix from <see cref="CalculateProjectionMatrixFromCameraMatrixValues"/>.</param>
        /// <param name="width">Image width (pixels) used when the projection matrix was built.</param>
        /// <param name="height">Image height (pixels) used when the projection matrix was built.</param>
        /// <returns>Intrinsic values packed in a <see cref="Mat4d"/> (m00=fx, m11=fy, m02=cx, m12=cy, m22=1).</returns>
        public static Mat4d CalculateCameraMatrixValuesFromProjectionMatrix(
            in Mat4d projectionMatrix,
            double width,
            double height)
        {
            Mat4d cameraMatrix = default;

            cameraMatrix.M00 = (projectionMatrix.M00 * width) / 2.0;
            cameraMatrix.M11 = (projectionMatrix.M11 * height) / 2.0;
            cameraMatrix.M02 = width * (1.0 - projectionMatrix.M02) / 2.0;
            cameraMatrix.M12 = height * (1.0 + projectionMatrix.M12) / 2.0;
            cameraMatrix.M22 = 1.0;

            return cameraMatrix;
        }

        /// <summary>
        /// Span(16) overload: writes projection matrix in row-major order.
        /// </summary>
        /// <param name="fx">Focal length along the X axis (pixels).</param>
        /// <param name="fy">Focal length along the Y axis (pixels).</param>
        /// <param name="cx">Principal point X coordinate (pixels).</param>
        /// <param name="cy">Principal point Y coordinate (pixels).</param>
        /// <param name="width">Image width (pixels).</param>
        /// <param name="height">Image height (pixels).</param>
        /// <param name="destination">Destination span (length must be 16).</param>
        /// <param name="near">Near clipping plane distance.</param>
        /// <param name="far">Far clipping plane distance.</param>
        /// <exception cref="ArgumentException">Thrown when <paramref name="destination"/>.Length is not 16.</exception>
        public static void CalculateProjectionMatrixFromCameraMatrixValues(
            double fx, double fy, double cx, double cy,
            double width, double height,
            Span<double> destination,
            double near = 0.01, double far = 2000.0)
        {
            Mat4d matrix = CalculateProjectionMatrixFromCameraMatrixValues(fx, fy, cx, cy, width, height, near, far);
            matrix.CopyTo(destination);
        }

        /// <summary>
        /// Span(16) overload: recovers intrinsics from a row-major projection matrix.
        /// </summary>
        /// <param name="projectionMatrix">Row-major projection matrix (length must be 16).</param>
        /// <param name="width">Image width (pixels) used when the projection matrix was built.</param>
        /// <param name="height">Image height (pixels) used when the projection matrix was built.</param>
        /// <returns>Intrinsic values packed in a <see cref="Mat4d"/> (m00=fx, m11=fy, m02=cx, m12=cy, m22=1).</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="projectionMatrix"/>.Length is not 16.</exception>
        public static Mat4d CalculateCameraMatrixValuesFromProjectionMatrix(
            ReadOnlySpan<double> projectionMatrix,
            double width,
            double height)
        {
            return CalculateCameraMatrixValuesFromProjectionMatrix(Mat4d.FromSpan(projectionMatrix), width, height);
        }

        #endregion

        #region Pose conversion and filters (rvec/tvec, Dict)

        /// <summary>
        /// Converts an OpenCV rotation vector (Rodrigues) to a unit quaternion (x, y, z, w).
        /// </summary>
        /// <param name="rvec">Rotation vector (at least 3 elements).</param>
        /// <returns>Unit quaternion as <see cref="Vec4d"/> (x, y, z, w). Returns identity when the vector magnitude is near zero.</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="rvec"/>.Length is less than 3.</exception>
        public static Vec4d ConvertRvecToRotation(ReadOnlySpan<double> rvec)
        {
            if (rvec.Length < 3)
            {
                throw new ArgumentException("rvec.Length < 3", nameof(rvec));
            }

            double x = rvec[0];
            double y = rvec[1];
            double z = rvec[2];
            double theta = Math.Sqrt(x * x + y * y + z * z);

            if (theta < RVEC_EPSILON)
            {
                return new Vec4d(0.0, 0.0, 0.0, 1.0);
            }

            double invTheta = 1.0 / theta;
            double half = theta * 0.5;
            double s = Math.Sin(half);
            double c = Math.Cos(half);

            return new Vec4d(x * invTheta * s, y * invTheta * s, z * invTheta * s, c);
        }

        /// <summary>
        /// Converts an OpenCV rotation vector Mat to a unit quaternion (x, y, z, w).
        /// </summary>
        /// <param name="rvec">Rotation vector Mat (continuous, CV_64F, at least 3 elements).</param>
        /// <returns>Unit quaternion as <see cref="Vec4d"/> (x, y, z, w).</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="rvec"/> is not continuous or does not contain at least 3 CV_64F elements.</exception>
        public static Vec4d ConvertRvecToRotation(Mat rvec)
        {
            ValidateVec3d64Mat(rvec, nameof(rvec));
            return ConvertRvecToRotation(rvec.AsSpan<double>());
        }

        /// <summary>
        /// Converts an OpenCV translation vector to <see cref="Vec3d"/>.
        /// </summary>
        /// <param name="tvec">Translation vector (at least 3 elements).</param>
        /// <returns>Translation as <see cref="Vec3d"/>.</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="tvec"/>.Length is less than 3.</exception>
        public static Vec3d ConvertTvecToTranslation(ReadOnlySpan<double> tvec)
        {
            if (tvec.Length < 3)
            {
                throw new ArgumentException("tvec.Length < 3", nameof(tvec));
            }

            return new Vec3d(tvec[0], tvec[1], tvec[2]);
        }

        /// <summary>
        /// Converts an OpenCV translation vector Mat to <see cref="Vec3d"/>.
        /// </summary>
        /// <param name="tvec">Translation vector Mat (continuous, CV_64F, at least 3 elements).</param>
        /// <returns>Translation as <see cref="Vec3d"/>.</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="tvec"/> is not continuous or does not contain at least 3 CV_64F elements.</exception>
        public static Vec3d ConvertTvecToTranslation(Mat tvec)
        {
            ValidateVec3d64Mat(tvec, nameof(tvec));
            return ConvertTvecToTranslation(tvec.AsSpan<double>());
        }

        /// <summary>
        /// Converts rvec and tvec to <see cref="PoseData"/>.
        /// </summary>
        /// <param name="rvec">Rotation vector (at least 3 elements).</param>
        /// <param name="tvec">Translation vector (at least 3 elements).</param>
        /// <returns>Pose data with <see cref="PoseData.Translation"/> and <see cref="PoseData.Rotation"/>.</returns>
        public static PoseData ConvertRvecTvecToPoseData(ReadOnlySpan<double> rvec, ReadOnlySpan<double> tvec)
        {
            PoseData data = new PoseData();
            data.Translation = ConvertTvecToTranslation(tvec);
            data.Rotation = ConvertRvecToRotation(rvec);
            return data;
        }

        /// <summary>
        /// Converts rvec and tvec Mats to <see cref="PoseData"/>.
        /// </summary>
        /// <param name="rvec">Rotation vector Mat (continuous, CV_64F, at least 3 elements).</param>
        /// <param name="tvec">Translation vector Mat (continuous, CV_64F, at least 3 elements).</param>
        /// <returns>Pose data with <see cref="PoseData.Translation"/> and <see cref="PoseData.Rotation"/>.</returns>
        public static PoseData ConvertRvecTvecToPoseData(Mat rvec, Mat tvec)
        {
            PoseData data = new PoseData();
            data.Translation = ConvertTvecToTranslation(tvec);
            data.Rotation = ConvertRvecToRotation(rvec);
            return data;
        }

        /// <summary>
        /// Creates a pose data dictionary from marker ids and packed rvecs/tvecs (length = ids.Length * 3).
        /// </summary>
        /// <param name="ids">Marker identifiers.</param>
        /// <param name="rvecs">Packed rotation vectors (3 doubles per id).</param>
        /// <param name="tvecs">Packed translation vectors (3 doubles per id).</param>
        /// <returns>Dictionary mapping each id to its <see cref="PoseData"/>.</returns>
        /// <exception cref="ArgumentException">Thrown when <c>ids.Length * 3</c> does not equal <paramref name="rvecs"/>.Length and <paramref name="tvecs"/>.Length.</exception>
        public static Dictionary<int, PoseData> CreatePoseDataDict(
            ReadOnlySpan<int> ids, ReadOnlySpan<double> rvecs, ReadOnlySpan<double> tvecs)
        {
            Dictionary<int, PoseData> dict = new Dictionary<int, PoseData>();
            if (ids.Length == 0)
            {
                return dict;
            }

            if (ids.Length * 3 != rvecs.Length || ids.Length * 3 != tvecs.Length)
            {
                throw new ArgumentException("ids.Length * 3 must equal rvecs.Length and tvecs.Length");
            }

            for (int i = 0; i < ids.Length; i++)
            {
                int baseIndex = i * 3;
                PoseData data = new PoseData();
                data.Translation = new Vec3d(tvecs[baseIndex], tvecs[baseIndex + 1], tvecs[baseIndex + 2]);
                data.Rotation = ConvertRvecToRotation(rvecs.Slice(baseIndex, 3));
                dict[ids[i]] = data;
            }

            return dict;
        }

        /// <summary>
        /// Suppresses position and rotation changes in newPose that are below the given thresholds.
        /// </summary>
        /// <param name="oldPose">Previous pose (read-only reference).</param>
        /// <param name="newPose">New pose to filter; small changes are replaced with values from <paramref name="oldPose"/>.</param>
        /// <param name="posThreshold">Position threshold (same units as translation).</param>
        /// <param name="rotThreshold">Rotation threshold in degrees.</param>
        public static void LowpassPoseData(ref PoseData oldPose, ref PoseData newPose, float posThreshold, float rotThreshold)
        {
            double posThresholdSq = (double)posThreshold * posThreshold;
            double posDiff = SqrDistance(in oldPose.Translation, in newPose.Translation);
            double rotDiff = QuaternionAngleDegrees(in oldPose.Rotation, in newPose.Rotation);

            if (posDiff < posThresholdSq)
            {
                newPose.Translation = oldPose.Translation;
            }

            if (rotDiff < rotThreshold)
            {
                newPose.Rotation = oldPose.Rotation;
            }
        }

        /// <summary>
        /// Applies exponential moving average smoothing (translation lerp + rotation nlerp).
        /// </summary>
        /// <param name="oldPose">Previous pose used as the smoothing reference.</param>
        /// <param name="newPose">New pose to smooth; updated in place.</param>
        /// <param name="positionSmoothingFactor">0 = no filtering, 1 = maximum filtering.</param>
        /// <param name="rotationSmoothingFactor">0 = no filtering, 1 = maximum filtering.</param>
        public static void SmoothingFilterPoseData(
            ref PoseData oldPose, ref PoseData newPose, float positionSmoothingFactor, float rotationSmoothingFactor)
        {
            newPose.Translation = LerpVec3(in newPose.Translation, in oldPose.Translation, positionSmoothingFactor);
            newPose.Rotation = Nlerp(in newPose.Rotation, in oldPose.Rotation, rotationSmoothingFactor);
        }

        /// <summary>
        /// Applies <see cref="LowpassPoseData"/> for each key present in both dictionaries.
        /// </summary>
        /// <param name="oldDict">Previous pose dictionary.</param>
        /// <param name="newDict">New pose dictionary; matching entries are filtered in place.</param>
        /// <param name="posThreshold">Position threshold (same units as translation).</param>
        /// <param name="rotThreshold">Rotation threshold in degrees.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="oldDict"/> or <paramref name="newDict"/> is null.</exception>
        public static void LowpassPoseDataDict(
            Dictionary<int, PoseData> oldDict, Dictionary<int, PoseData> newDict, float posThreshold, float rotThreshold)
        {
            if (oldDict == null)
            {
                throw new ArgumentNullException(nameof(oldDict));
            }

            if (newDict == null)
            {
                throw new ArgumentNullException(nameof(newDict));
            }

            List<int> keys = new List<int>(newDict.Keys);
            foreach (int key in keys)
            {
                if (!oldDict.ContainsKey(key))
                {
                    continue;
                }

                PoseData oldPose = oldDict[key];
                PoseData newPose = newDict[key];
                LowpassPoseData(ref oldPose, ref newPose, posThreshold, rotThreshold);
                newDict[key] = newPose;
            }
        }

        /// <summary>
        /// Applies <see cref="SmoothingFilterPoseData"/> for each key present in both dictionaries.
        /// </summary>
        /// <param name="oldDict">Previous pose dictionary.</param>
        /// <param name="newDict">New pose dictionary; matching entries are smoothed in place.</param>
        /// <param name="positionSmoothingFactor">0 = no filtering, 1 = maximum filtering.</param>
        /// <param name="rotationSmoothingFactor">0 = no filtering, 1 = maximum filtering.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="oldDict"/> or <paramref name="newDict"/> is null.</exception>
        public static void SmoothingFilterPoseDataDict(
            Dictionary<int, PoseData> oldDict, Dictionary<int, PoseData> newDict,
            float positionSmoothingFactor, float rotationSmoothingFactor)
        {
            if (oldDict == null)
            {
                throw new ArgumentNullException(nameof(oldDict));
            }

            if (newDict == null)
            {
                throw new ArgumentNullException(nameof(newDict));
            }

            List<int> keys = new List<int>(newDict.Keys);
            foreach (int key in keys)
            {
                if (!oldDict.ContainsKey(key))
                {
                    continue;
                }

                PoseData oldPose = oldDict[key];
                PoseData newPose = newDict[key];
                SmoothingFilterPoseData(ref oldPose, ref newPose, positionSmoothingFactor, rotationSmoothingFactor);
                newDict[key] = newPose;
            }
        }

        #endregion

        #region Mat4d TRS

        /// <summary>
        /// Converts <see cref="PoseData"/> to a TRS matrix with unit scale. No coordinate-system conversion.
        /// </summary>
        /// <param name="poseData">Pose data (translation + rotation).</param>
        /// <returns>Row-major 4×4 TRS matrix with unit scale.</returns>
        public static Mat4d ConvertPoseDataToMat4(in PoseData poseData)
        {
            return ComposeTrsMatrix(in poseData.Translation, in poseData.Rotation, new Vec3d(1.0, 1.0, 1.0));
        }

        /// <summary>
        /// Span(16) overload: writes <see cref="ConvertPoseDataToMat4"/> result in row-major order.
        /// </summary>
        /// <param name="poseData">Pose data (translation + rotation).</param>
        /// <param name="destination">Destination span (length must be 16).</param>
        /// <exception cref="ArgumentException">Thrown when <paramref name="destination"/>.Length is not 16.</exception>
        public static void ConvertPoseDataToMat4(in PoseData poseData, Span<double> destination)
        {
            ConvertPoseDataToMat4(in poseData).CopyTo(destination);
        }

        /// <summary>
        /// Converts a TRS matrix to <see cref="PoseData"/> (translation + rotation; scale discarded).
        /// </summary>
        /// <param name="matrix">Row-major 4×4 TRS matrix.</param>
        /// <returns>Pose data with translation and rotation; scale is not retained.</returns>
        public static PoseData ConvertMatrixToPoseData(in Mat4d matrix)
        {
            DecomposeTrsMatrix(in matrix, out Vec3d translation, out Vec4d rotation, out _);
            PoseData data = new PoseData();
            data.Translation = translation;
            data.Rotation = rotation;
            return data;
        }

        /// <summary>
        /// Span(16) overload for <see cref="ConvertMatrixToPoseData(in Mat4d)"/>.
        /// </summary>
        /// <param name="matrix">Row-major matrix elements (length must be 16).</param>
        /// <returns>Pose data with translation and rotation; scale is not retained.</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="matrix"/>.Length is not 16.</exception>
        public static PoseData ConvertMatrixToPoseData(ReadOnlySpan<double> matrix)
        {
            return ConvertMatrixToPoseData(Mat4d.FromSpan(matrix));
        }

        /// <summary>
        /// Composes a TRS matrix from translation, unit quaternion (x,y,z,w), and scale.
        /// </summary>
        /// <param name="translation">Translation vector.</param>
        /// <param name="rotation">Unit quaternion (x, y, z, w).</param>
        /// <param name="scale">Per-axis scale.</param>
        /// <returns>Row-major 4×4 TRS matrix.</returns>
        public static Mat4d ComposeTrsMatrix(in Vec3d translation, in Vec4d rotation, in Vec3d scale)
        {
            Vec4d q = NormalizeQuat(in rotation);
            double x = q.Item1;
            double y = q.Item2;
            double z = q.Item3;
            double w = q.Item4;

            double x2 = x + x;
            double y2 = y + y;
            double z2 = z + z;
            double xx = x * x2;
            double xy = x * y2;
            double xz = x * z2;
            double yy = y * y2;
            double yz = y * z2;
            double zz = z * z2;
            double wx = w * x2;
            double wy = w * y2;
            double wz = w * z2;

            double sx = scale.Item1;
            double sy = scale.Item2;
            double sz = scale.Item3;

            Mat4d m = default;
            m.M00 = (1.0 - (yy + zz)) * sx;
            m.M01 = (xy - wz) * sy;
            m.M02 = (xz + wy) * sz;
            m.M03 = translation.Item1;

            m.M10 = (xy + wz) * sx;
            m.M11 = (1.0 - (xx + zz)) * sy;
            m.M12 = (yz - wx) * sz;
            m.M13 = translation.Item2;

            m.M20 = (xz - wy) * sx;
            m.M21 = (yz + wx) * sy;
            m.M22 = (1.0 - (xx + yy)) * sz;
            m.M23 = translation.Item3;

            m.M30 = 0.0;
            m.M31 = 0.0;
            m.M32 = 0.0;
            m.M33 = 1.0;
            return m;
        }

        /// <summary>
        /// Span(16) overload: writes <see cref="ComposeTrsMatrix"/> result in row-major order.
        /// </summary>
        /// <param name="translation">Translation vector.</param>
        /// <param name="rotation">Unit quaternion (x, y, z, w).</param>
        /// <param name="scale">Per-axis scale.</param>
        /// <param name="destination">Destination span (length must be 16).</param>
        /// <exception cref="ArgumentException">Thrown when <paramref name="destination"/>.Length is not 16.</exception>
        public static void ComposeTrsMatrix(in Vec3d translation, in Vec4d rotation, in Vec3d scale, Span<double> destination)
        {
            ComposeTrsMatrix(in translation, in rotation, in scale).CopyTo(destination);
        }

        /// <summary>
        /// Decomposes a TRS matrix into translation, rotation quaternion (x,y,z,w), and scale.
        /// Rotation is recovered from the orthonormalized basis (robust matrix-to-quaternion),
        /// independent of any engine LookRotation implementation.
        /// </summary>
        /// <param name="matrix">Row-major 4×4 TRS matrix.</param>
        /// <param name="translation">Extracted translation.</param>
        /// <param name="rotation">Extracted unit quaternion (x, y, z, w).</param>
        /// <param name="scale">Extracted per-axis scale.</param>
        public static void DecomposeTrsMatrix(in Mat4d matrix, out Vec3d translation, out Vec4d rotation, out Vec3d scale)
        {
            translation = new Vec3d(matrix.M03, matrix.M13, matrix.M23);

            double sx = Math.Sqrt(matrix.M00 * matrix.M00 + matrix.M10 * matrix.M10 + matrix.M20 * matrix.M20);
            double sy = Math.Sqrt(matrix.M01 * matrix.M01 + matrix.M11 * matrix.M11 + matrix.M21 * matrix.M21);
            double sz = Math.Sqrt(matrix.M02 * matrix.M02 + matrix.M12 * matrix.M12 + matrix.M22 * matrix.M22);

            // Detect negative determinant (reflection) via scalar triple product of basis columns.
            double det =
                matrix.M00 * (matrix.M11 * matrix.M22 - matrix.M12 * matrix.M21)
                - matrix.M01 * (matrix.M10 * matrix.M22 - matrix.M12 * matrix.M20)
                + matrix.M02 * (matrix.M10 * matrix.M21 - matrix.M11 * matrix.M20);
            if (det < 0.0)
            {
                sx = -sx;
            }

            scale = new Vec3d(sx, sy, sz);

            double invSx = Math.Abs(sx) > QUAT_EPSILON ? 1.0 / sx : 0.0;
            double invSy = Math.Abs(sy) > QUAT_EPSILON ? 1.0 / sy : 0.0;
            double invSz = Math.Abs(sz) > QUAT_EPSILON ? 1.0 / sz : 0.0;

            // Rotation matrix (columns = scaled basis / scale).
            double r00 = matrix.M00 * invSx;
            double r10 = matrix.M10 * invSx;
            double r20 = matrix.M20 * invSx;
            double r01 = matrix.M01 * invSy;
            double r11 = matrix.M11 * invSy;
            double r21 = matrix.M21 * invSy;
            double r02 = matrix.M02 * invSz;
            double r12 = matrix.M12 * invSz;
            double r22 = matrix.M22 * invSz;

            // Re-orthonormalize with Gram-Schmidt to reduce numerical drift before quat extraction.
            Normalize3(ref r00, ref r10, ref r20);
            double dotXY = r00 * r01 + r10 * r11 + r20 * r21;
            r01 -= r00 * dotXY;
            r11 -= r10 * dotXY;
            r21 -= r20 * dotXY;
            Normalize3(ref r01, ref r11, ref r21);
            // Z = X × Y (right-handed basis consistent with column vectors).
            r02 = r10 * r21 - r20 * r11;
            r12 = r20 * r01 - r00 * r21;
            r22 = r00 * r11 - r10 * r01;
            Normalize3(ref r02, ref r12, ref r22);

            rotation = RotationMatrixToQuaternion(r00, r01, r02, r10, r11, r12, r20, r21, r22);
        }

        /// <summary>
        /// Span(16) overload for <see cref="DecomposeTrsMatrix(in Mat4d, out Vec3d, out Vec4d, out Vec3d)"/>.
        /// </summary>
        /// <param name="matrix">Row-major matrix elements (length must be 16).</param>
        /// <param name="translation">Extracted translation.</param>
        /// <param name="rotation">Extracted unit quaternion (x, y, z, w).</param>
        /// <param name="scale">Extracted per-axis scale.</param>
        /// <exception cref="ArgumentException">Thrown when <paramref name="matrix"/>.Length is not 16.</exception>
        public static void DecomposeTrsMatrix(
            ReadOnlySpan<double> matrix, out Vec3d translation, out Vec4d rotation, out Vec3d scale)
        {
            DecomposeTrsMatrix(Mat4d.FromSpan(matrix), out translation, out rotation, out scale);
        }

        #endregion

        // Private Methods

        private static void ValidateVec3d64Mat(Mat mat, string paramName)
        {
            mat?.ThrowIfDisposed();
            if (!mat.isContinuous())
            {
                throw new ArgumentException(paramName + " is not continuous");
            }

            if (mat.total() * mat.channels() < 3)
            {
                throw new ArgumentException(paramName + ".total() * " + paramName + ".channels() < 3");
            }

            if (mat.type() != CvType.CV_64FC(mat.channels()))
            {
                throw new ArgumentException(paramName + ".type() != CvType.CV_64FC(" + paramName + ".channels())");
            }
        }

        private static double SqrDistance(in Vec3d a, in Vec3d b)
        {
            double dx = a.Item1 - b.Item1;
            double dy = a.Item2 - b.Item2;
            double dz = a.Item3 - b.Item3;
            return dx * dx + dy * dy + dz * dz;
        }

        private static Vec3d LerpVec3(in Vec3d a, in Vec3d b, float t)
        {
            double td = t;
            return new Vec3d(
                a.Item1 + (b.Item1 - a.Item1) * td,
                a.Item2 + (b.Item2 - a.Item2) * td,
                a.Item3 + (b.Item3 - a.Item3) * td);
        }

        private static double DotQuat(in Vec4d a, in Vec4d b)
        {
            return a.Item1 * b.Item1 + a.Item2 * b.Item2 + a.Item3 * b.Item3 + a.Item4 * b.Item4;
        }

        private static double QuaternionAngleDegrees(in Vec4d a, in Vec4d b)
        {
            double dot = Math.Abs(DotQuat(in a, in b));
            if (dot > 1.0)
            {
                dot = 1.0;
            }

            return 2.0 * Math.Acos(dot) * RAD2DEG;
        }

        private static Vec4d Nlerp(in Vec4d a, in Vec4d b, float t)
        {
            Vec4d bb = b;
            if (DotQuat(in a, in bb) < 0.0)
            {
                bb = new Vec4d(-bb.Item1, -bb.Item2, -bb.Item3, -bb.Item4);
            }

            double td = t;
            Vec4d r = new Vec4d(
                a.Item1 + (bb.Item1 - a.Item1) * td,
                a.Item2 + (bb.Item2 - a.Item2) * td,
                a.Item3 + (bb.Item3 - a.Item3) * td,
                a.Item4 + (bb.Item4 - a.Item4) * td);
            return NormalizeQuat(in r);
        }

        private static Vec4d NormalizeQuat(in Vec4d q)
        {
            double mag = Math.Sqrt(q.Item1 * q.Item1 + q.Item2 * q.Item2 + q.Item3 * q.Item3 + q.Item4 * q.Item4);
            if (mag < QUAT_EPSILON)
            {
                return new Vec4d(0.0, 0.0, 0.0, 1.0);
            }

            double inv = 1.0 / mag;
            return new Vec4d(q.Item1 * inv, q.Item2 * inv, q.Item3 * inv, q.Item4 * inv);
        }

        private static void Normalize3(ref double x, ref double y, ref double z)
        {
            double mag = Math.Sqrt(x * x + y * y + z * z);
            if (mag < QUAT_EPSILON)
            {
                x = 0.0;
                y = 0.0;
                z = 0.0;
                return;
            }

            double inv = 1.0 / mag;
            x *= inv;
            y *= inv;
            z *= inv;
        }

        /// <summary>
        /// Converts a 3×3 rotation matrix (row-major rRC) to a unit quaternion (x,y,z,w).
        /// Uses the largest-diagonal branch of the matrix-to-quaternion extraction for numerical stability.
        /// </summary>
        private static Vec4d RotationMatrixToQuaternion(
            double r00, double r01, double r02,
            double r10, double r11, double r12,
            double r20, double r21, double r22)
        {
            double trace = r00 + r11 + r22;
            if (trace > 0.0)
            {
                double s = Math.Sqrt(trace + 1.0) * 2.0;
                double invS = 1.0 / s;
                return new Vec4d(
                    (r21 - r12) * invS,
                    (r02 - r20) * invS,
                    (r10 - r01) * invS,
                    0.25 * s);
            }

            if (r00 > r11 && r00 > r22)
            {
                double s = Math.Sqrt(1.0 + r00 - r11 - r22) * 2.0;
                double invS = 1.0 / s;
                return new Vec4d(
                    0.25 * s,
                    (r01 + r10) * invS,
                    (r02 + r20) * invS,
                    (r21 - r12) * invS);
            }

            if (r11 > r22)
            {
                double s = Math.Sqrt(1.0 + r11 - r00 - r22) * 2.0;
                double invS = 1.0 / s;
                return new Vec4d(
                    (r01 + r10) * invS,
                    0.25 * s,
                    (r12 + r21) * invS,
                    (r02 - r20) * invS);
            }

            {
                double s = Math.Sqrt(1.0 + r22 - r00 - r11) * 2.0;
                double invS = 1.0 / s;
                return new Vec4d(
                    (r02 + r20) * invS,
                    (r12 + r21) * invS,
                    0.25 * s,
                    (r10 - r01) * invS);
            }
        }
    }
}
