using System;
using OpenCVForUnity.CoreModule;
using UnityEngine;

namespace OpenCVForUnity.Extensions
{
    /// <summary>
    /// OpenCV AR utilities — Unity Integration partial
    /// (Quaternion/Vector3 sugar, Unity projection, TRS / Transform / handedness).
    /// </summary>
    public static partial class OpenCVARUtils
    {
        private static readonly Vector3 VECTOR_ONE = Vector3.one;
        private static readonly Matrix4x4 INVERT_Y_MATRIX = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(1, -1, 1));

        /// <summary>
        /// Position and rotation pose data for AR utilities (Unity-typed helpers).
        /// </summary>
        public partial struct PoseData
        {
            /// <summary>
            /// Converts <see cref="Translation"/> to Unity <see cref="Vector3"/>.
            /// </summary>
            /// <returns>Unity position vector.</returns>
            public readonly Vector3 ToVector3()
            {
                return new Vector3((float)Translation.Item1, (float)Translation.Item2, (float)Translation.Item3);
            }

            /// <summary>
            /// Converts <see cref="Rotation"/> (x, y, z, w) to Unity <see cref="Quaternion"/>.
            /// </summary>
            /// <returns>Unity rotation quaternion.</returns>
            public readonly Quaternion ToQuaternion()
            {
                return new Quaternion((float)Rotation.Item1, (float)Rotation.Item2, (float)Rotation.Item3, (float)Rotation.Item4);
            }
        }

        #region Pose sugar — Unity types (same name; out params because C# cannot overload by return type alone)

        /// <summary>
        /// Converts an OpenCV rotation vector (Rodrigues) to a Unity <see cref="Quaternion"/>.
        /// <para>
        /// Same name as the core <see cref="ConvertRvecToRotation(ReadOnlySpan{double})"/> API;
        /// the <c>out Quaternion</c> parameter selects this Unity overload
        /// (C# does not allow overloading by return type alone).
        /// </para>
        /// </summary>
        /// <param name="rvec">Rotation vector (at least 3 elements).</param>
        /// <param name="rotation">Converted Unity rotation quaternion.</param>
        public static void ConvertRvecToRotation(ReadOnlySpan<double> rvec, out Quaternion rotation)
        {
            Vec4d q = ConvertRvecToRotation(rvec);
            rotation = new Quaternion((float)q.Item1, (float)q.Item2, (float)q.Item3, (float)q.Item4);
        }

        /// <summary>
        /// Converts an OpenCV rotation vector Mat to a Unity <see cref="Quaternion"/>.
        /// </summary>
        /// <param name="rvec">Rotation vector Mat (continuous, CV_64F, at least 3 elements).</param>
        /// <param name="rotation">Converted Unity rotation quaternion.</param>
        public static void ConvertRvecToRotation(Mat rvec, out Quaternion rotation)
        {
            Vec4d q = ConvertRvecToRotation(rvec);
            rotation = new Quaternion((float)q.Item1, (float)q.Item2, (float)q.Item3, (float)q.Item4);
        }

        /// <summary>
        /// Converts an OpenCV translation vector to a Unity <see cref="Vector3"/>.
        /// <para>
        /// Same name as the core <see cref="ConvertTvecToTranslation(ReadOnlySpan{double})"/> API;
        /// the <c>out Vector3</c> parameter selects this Unity overload.
        /// </para>
        /// </summary>
        /// <param name="tvec">Translation vector (at least 3 elements).</param>
        /// <param name="translation">Converted Unity position vector.</param>
        public static void ConvertTvecToTranslation(ReadOnlySpan<double> tvec, out Vector3 translation)
        {
            Vec3d t = ConvertTvecToTranslation(tvec);
            translation = new Vector3((float)t.Item1, (float)t.Item2, (float)t.Item3);
        }

        /// <summary>
        /// Converts an OpenCV translation vector Mat to a Unity <see cref="Vector3"/>.
        /// </summary>
        /// <param name="tvec">Translation vector Mat (continuous, CV_64F, at least 3 elements).</param>
        /// <param name="translation">Converted Unity position vector.</param>
        public static void ConvertTvecToTranslation(Mat tvec, out Vector3 translation)
        {
            Vec3d t = ConvertTvecToTranslation(tvec);
            translation = new Vector3((float)t.Item1, (float)t.Item2, (float)t.Item3);
        }

        #endregion

        #region Projection (Unity Matrix4x4; always Camera.projectionMatrix convention; no flag)

        /// <summary>
        /// Calculates a projection matrix from OpenCV-style camera intrinsic parameters,
        /// suitable for use as <see cref="Camera.projectionMatrix"/> in Unity.
        /// <para>
        /// Always converts from OpenCV's right-handed camera coordinates (Z-forward, Y-down)
        /// to Unity's left-handed camera coordinates (Z-forward, Y-up). No optional flag.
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
        /// <returns>Unity-compatible projection matrix.</returns>
        public static Matrix4x4 CalculateProjectionMatrixFromCameraMatrixValues(
            float fx, float fy, float cx, float cy,
            float width, float height,
            float near = 0.01f, float far = 2000f)
        {
            Matrix4x4 projectionMatrix = new Matrix4x4();

            projectionMatrix.m00 = 2.0f * fx / width;
            projectionMatrix.m02 = 1.0f - 2.0f * cx / width;

            projectionMatrix.m11 = 2.0f * fy / height;
            projectionMatrix.m12 = -1.0f + 2.0f * cy / height;

            projectionMatrix.m22 = -(far + near) / (far - near);
            projectionMatrix.m23 = -2.0f * far * near / (far - near);
            projectionMatrix.m32 = -1.0f;
            projectionMatrix.m33 = 0.0f;

            return projectionMatrix;
        }

        /// <summary>
        /// Calculates OpenCV-style intrinsic camera parameters from a Unity-compatible projection matrix.
        /// Always assumes Unity <see cref="Camera.projectionMatrix"/> convention. No optional flag.
        /// </summary>
        /// <param name="projectionMatrix">Unity-compatible projection matrix.</param>
        /// <param name="width">Image width (pixels) used when the projection matrix was built.</param>
        /// <param name="height">Image height (pixels) used when the projection matrix was built.</param>
        /// <returns>Intrinsic values packed in a <see cref="Matrix4x4"/> (m00=fx, m11=fy, m02=cx, m12=cy, m22=1).</returns>
        public static Matrix4x4 CalculateCameraMatrixValuesFromProjectionMatrix(
            Matrix4x4 projectionMatrix,
            float width,
            float height)
        {
            Matrix4x4 cameraMatrix = new Matrix4x4();

            cameraMatrix.m00 = (projectionMatrix.m00 * width) / 2.0f;
            cameraMatrix.m11 = (projectionMatrix.m11 * height) / 2.0f;
            cameraMatrix.m02 = width * (1.0f - projectionMatrix.m02) / 2.0f;
            cameraMatrix.m12 = height * (1.0f + projectionMatrix.m12) / 2.0f;
            cameraMatrix.m22 = 1.0f;

            return cameraMatrix;
        }

        /// <summary>
        /// Copies a Unity <see cref="Matrix4x4"/> to engine-independent <see cref="Mat4d"/> (row-major, 16 elements).
        /// </summary>
        /// <param name="matrix">Source Unity projection or transform matrix.</param>
        /// <returns>Equivalent <see cref="Mat4d"/>.</returns>
        public static Mat4d CopyMatrix4x4ToMat4d(in Matrix4x4 matrix)
        {
            Mat4d m = default;
            m.M00 = matrix.m00;
            m.M01 = matrix.m01;
            m.M02 = matrix.m02;
            m.M03 = matrix.m03;
            m.M10 = matrix.m10;
            m.M11 = matrix.m11;
            m.M12 = matrix.m12;
            m.M13 = matrix.m13;
            m.M20 = matrix.m20;
            m.M21 = matrix.m21;
            m.M22 = matrix.m22;
            m.M23 = matrix.m23;
            m.M30 = matrix.m30;
            m.M31 = matrix.m31;
            m.M32 = matrix.m32;
            m.M33 = matrix.m33;
            return m;
        }

        #endregion

        #region Unity TRS, handedness, and Transform

        /// <summary>
        /// Converts <see cref="PoseData"/> to a Unity transform matrix.
        /// </summary>
        /// <param name="poseData">Pose data.</param>
        /// <param name="convertToUnityCoordinates">
        /// When true (default), converts from OpenCV's right-handed coordinate system
        /// to Unity's left-handed coordinate system by inverting the Y-axis.
        /// Enable this when applying an OpenCV-estimated pose to a Unity object.
        /// When false, returns the matrix without coordinate-system conversion.
        /// </param>
        /// <returns>Transform matrix.</returns>
        public static Matrix4x4 ConvertPoseDataToMatrix(ref PoseData poseData, bool convertToUnityCoordinates = true)
        {
            Matrix4x4 matrix = Matrix4x4.TRS(poseData.ToVector3(), poseData.ToQuaternion(), VECTOR_ONE);

            // right-handed coordinates system (OpenCV) to left-handed one (Unity)
            // https://stackoverflow.com/questions/30234945/change-handedness-of-a-row-major-4x4-transformation-matrix
            if (convertToUnityCoordinates)
            {
                matrix = INVERT_Y_MATRIX * matrix * INVERT_Y_MATRIX;
            }

            return matrix;
        }

        /// <summary>
        /// Converts a Unity transform matrix to <see cref="PoseData"/>
        /// using Unity <see cref="Quaternion.LookRotation"/>.
        /// </summary>
        /// <param name="matrix">Unity transform matrix.</param>
        /// <returns>Pose data with <see cref="PoseData.Translation"/> and <see cref="PoseData.Rotation"/>.</returns>
        public static PoseData ConvertMatrixToPoseData(ref Matrix4x4 matrix)
        {
            PoseData data = new PoseData();
            Vector3 pos = ExtractTranslationFromMatrix(ref matrix);
            Quaternion rot = ExtractRotationFromMatrix(ref matrix);
            data.Translation = new Vec3d(pos.x, pos.y, pos.z);
            data.Rotation = new Vec4d(rot.x, rot.y, rot.z, rot.w);
            return data;
        }

        /// <summary>
        /// Extract translation from transform matrix.
        /// </summary>
        /// <param name="matrix">Transform matrix.</param>
        /// <returns>Translation vector (fourth column).</returns>
        public static Vector3 ExtractTranslationFromMatrix(ref Matrix4x4 matrix)
        {
            Vector3 translate;
            translate.x = matrix.m03;
            translate.y = matrix.m13;
            translate.z = matrix.m23;
            return translate;
        }

        /// <summary>
        /// Extract rotation quaternion from transform matrix via <see cref="Quaternion.LookRotation"/>.
        /// </summary>
        /// <param name="matrix">Transform matrix.</param>
        /// <returns>Rotation quaternion derived from the matrix basis vectors.</returns>
        public static Quaternion ExtractRotationFromMatrix(ref Matrix4x4 matrix)
        {
            Vector3 forward;
            forward.x = matrix.m02;
            forward.y = matrix.m12;
            forward.z = matrix.m22;

            Vector3 upwards;
            upwards.x = matrix.m01;
            upwards.y = matrix.m11;
            upwards.z = matrix.m21;

            return Quaternion.LookRotation(forward, upwards);
        }

        /// <summary>
        /// Extract scale from transform matrix.
        /// </summary>
        /// <param name="matrix">Transform matrix.</param>
        /// <returns>Per-axis scale derived from column magnitudes.</returns>
        public static Vector3 ExtractScaleFromMatrix(ref Matrix4x4 matrix)
        {
            Vector3 scale;
            scale.x = new Vector4(matrix.m00, matrix.m10, matrix.m20, matrix.m30).magnitude;
            scale.y = new Vector4(matrix.m01, matrix.m11, matrix.m21, matrix.m31).magnitude;
            scale.z = new Vector4(matrix.m02, matrix.m12, matrix.m22, matrix.m32).magnitude;

            if (Vector3.Cross(matrix.GetColumn(0), matrix.GetColumn(1)).normalized != (Vector3)matrix.GetColumn(2).normalized)
            {
                scale.x *= -1;
            }

            return scale;
        }

        /// <summary>
        /// Composes a TRS matrix from position, rotation and scale.
        /// </summary>
        /// <param name="localPosition">Local position.</param>
        /// <param name="localRotation">Local rotation.</param>
        /// <param name="localScale">Local scale.</param>
        /// <returns>The composed Unity transform matrix.</returns>
        public static Matrix4x4 ComposeMatrix(Vector3 localPosition, Quaternion localRotation, Vector3 localScale)
        {
            return Matrix4x4.TRS(localPosition, localRotation, localScale);
        }

        /// <summary>
        /// Extract position, rotation and scale from TRS matrix.
        /// </summary>
        /// <param name="matrix">Transform matrix.</param>
        /// <param name="localPosition">Extracted local position.</param>
        /// <param name="localRotation">Extracted local rotation.</param>
        /// <param name="localScale">Extracted local scale.</param>
        public static void DecomposeMatrix(ref Matrix4x4 matrix, out Vector3 localPosition, out Quaternion localRotation, out Vector3 localScale)
        {
            localPosition = ExtractTranslationFromMatrix(ref matrix);
            localRotation = ExtractRotationFromMatrix(ref matrix);
            localScale = ExtractScaleFromMatrix(ref matrix);
        }

        /// <summary>
        /// Set transform component from TRS matrix.
        /// </summary>
        /// <param name="transform">Target <see cref="Transform"/>.</param>
        /// <param name="matrix">TRS matrix to apply to <paramref name="transform"/>.</param>
        public static void SetTransformFromMatrix(Transform transform, ref Matrix4x4 matrix)
        {
            transform.localPosition = ExtractTranslationFromMatrix(ref matrix);
            transform.localRotation = ExtractRotationFromMatrix(ref matrix);
            transform.localScale = ExtractScaleFromMatrix(ref matrix);
        }

        #endregion
    }
}
