#if !UNITY_WSA_10_0

using System;
using OpenCVForUnity.CoreModule;
using UnityEngine;
using KeyPoint = OpenCVForUnity.Extensions.Worker.DnnModule.MediaPipe.MediaPipePoseLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.KeyPoint;

namespace OpenCVForUnity.UnityIntegration.Worker.DnnModule.MediaPipe.SkeletonVisualizer
{
    /// <summary>
    /// Visualizes a 3D body pose skeleton with <see cref="LineRenderer"/> from MediaPipe pose estimation results.
    /// Topology follows the 33-keypoint BlazePose-style layout used by <see cref="MediaPipePoseLandmarkerMultiBackend"/>.
    /// </summary>
    public class MediaPipePoseSkeletonVisualizer : MediaPipeSkeletonVisualizerBase
    {
        // Constants
        /// <summary>
        /// Body pose edge list (vertex index pairs) aligned with MediaPipe pose <see cref="KeyPoint"/>.
        /// </summary>
        protected static readonly (int, int)[] POSE_EDGES =
        {
            ((int)KeyPoint.Nose, (int)KeyPoint.LeftEyeInner),
            ((int)KeyPoint.LeftEyeInner, (int)KeyPoint.LeftEye),
            ((int)KeyPoint.LeftEye, (int)KeyPoint.LeftEyeOuter),
            ((int)KeyPoint.LeftEyeOuter, (int)KeyPoint.LeftEar),
            ((int)KeyPoint.Nose, (int)KeyPoint.RightEyeInner),
            ((int)KeyPoint.RightEyeInner, (int)KeyPoint.RightEye),
            ((int)KeyPoint.RightEye, (int)KeyPoint.RightEyeOuter),
            ((int)KeyPoint.RightEyeOuter, (int)KeyPoint.RightEar),
            ((int)KeyPoint.MouthLeft, (int)KeyPoint.MouthRight),
            ((int)KeyPoint.RightShoulder, (int)KeyPoint.RightElbow),
            ((int)KeyPoint.RightElbow, (int)KeyPoint.RightWrist),
            ((int)KeyPoint.RightWrist, (int)KeyPoint.RightThumb),
            ((int)KeyPoint.RightWrist, (int)KeyPoint.RightPinky),
            ((int)KeyPoint.RightWrist, (int)KeyPoint.RightIndex),
            ((int)KeyPoint.RightPinky, (int)KeyPoint.RightIndex),
            ((int)KeyPoint.LeftShoulder, (int)KeyPoint.LeftElbow),
            ((int)KeyPoint.LeftElbow, (int)KeyPoint.LeftWrist),
            ((int)KeyPoint.LeftWrist, (int)KeyPoint.LeftThumb),
            ((int)KeyPoint.LeftWrist, (int)KeyPoint.LeftIndex),
            ((int)KeyPoint.LeftWrist, (int)KeyPoint.LeftPinky),
            ((int)KeyPoint.LeftPinky, (int)KeyPoint.LeftIndex),
            ((int)KeyPoint.LeftShoulder, (int)KeyPoint.RightShoulder),
            ((int)KeyPoint.LeftShoulder, (int)KeyPoint.LeftHip),
            ((int)KeyPoint.LeftHip, (int)KeyPoint.RightHip),
            ((int)KeyPoint.RightHip, (int)KeyPoint.RightShoulder),
            ((int)KeyPoint.RightHip, (int)KeyPoint.RightKnee),
            ((int)KeyPoint.RightKnee, (int)KeyPoint.RightAnkle),
            ((int)KeyPoint.RightAnkle, (int)KeyPoint.RightHeel),
            ((int)KeyPoint.RightAnkle, (int)KeyPoint.RightFootIndex),
            ((int)KeyPoint.RightHeel, (int)KeyPoint.RightFootIndex),
            ((int)KeyPoint.LeftHip, (int)KeyPoint.LeftKnee),
            ((int)KeyPoint.LeftKnee, (int)KeyPoint.LeftAnkle),
            ((int)KeyPoint.LeftAnkle, (int)KeyPoint.LeftFootIndex),
            ((int)KeyPoint.LeftAnkle, (int)KeyPoint.LeftHeel),
            ((int)KeyPoint.LeftHeel, (int)KeyPoint.LeftFootIndex),
        };

        protected const string SKELETON_LINE_OBJECT_NAME = "PoseLine";

        // Unity Lifecycle Methods
        protected override void OnDestroy()
        {
            base.OnDestroy();
        }

        // Public Methods
        /// <summary>
        /// Updates the pose skeleton visualization with the provided world landmarks.
        /// </summary>
        /// <param name="landmarksWorld">ReadOnlySpan of 33 world landmarks representing pose keypoints.</param>
        public virtual void UpdatePose(ReadOnlySpan<Extensions.Vec3f> landmarksWorld)
        {
            UpdatePoseCore(landmarksWorld);
        }

        /// <summary>
        /// Updates the pose skeleton visualization with the provided world landmarks.
        /// </summary>
        /// <param name="landmarksWorld">Array of 33 world landmarks representing pose keypoints.</param>
        public virtual void UpdatePose(Extensions.Vec3f[] landmarksWorld)
        {
            if (landmarksWorld == null)
            {
                throw new ArgumentNullException(nameof(landmarksWorld));
            }

            UpdatePoseCore(landmarksWorld);
        }

        /// <summary>
        /// Updates the pose skeleton visualization with the provided pose estimation results.
        /// </summary>
        /// <param name="result">Packed pose result matrix from <see cref="MediaPipePoseLandmarkerMultiBackend.Detect"/> (first pose row).</param>
        public virtual void UpdatePose(Mat result)
        {
            result?.ThrowIfDisposed();
            if (result.empty())
            {
                return;
            }

            if (result.rows() < 317)
            {
                throw new ArgumentException("Invalid results matrix. It must have at least 317 rows.");
            }

            Span<Extensions.Vec3f> landmarksWorld = result.AsSpanRowRange<Extensions.Vec3f>(199, 199 + 99);
            UpdatePose(landmarksWorld);
        }

        // Protected Methods
        protected override (int, int)[] GetSkeletonEdges() => POSE_EDGES;

        protected override string GetSkeletonLineObjectName() => SKELETON_LINE_OBJECT_NAME;

        protected virtual void UpdatePoseCore(ReadOnlySpan<Extensions.Vec3f> landmarksWorld)
        {
            if (landmarksWorld.Length < 33)
            {
                throw new ArgumentException("Invalid landmarks_world array. It must have at least 33 elements.");
            }

            UpdateAllSkeletonLines(landmarksWorld);
        }

        protected virtual void UpdatePoseCore(Extensions.Vec3f[] landmarksWorld)
        {
            if (landmarksWorld.Length < 33)
            {
                throw new ArgumentException("Invalid landmarks_world array. It must have at least 33 elements.");
            }

            UpdateAllSkeletonLines(landmarksWorld);
        }
        protected void Reset()
        {
            _skeletonStartWidth = 0.032f;
            _skeletonEndWidth = 0.008f;
        }
    }
}
#endif
