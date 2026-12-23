#if !UNITY_WSA_10_0

using System;
using OpenCVForUnity.CoreModule;
using UnityEngine;
using KeyPoint = OpenCVForUnity.Extensions.Worker.DnnModule.MediaPipe.MediaPipeHandLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.KeyPoint;

namespace OpenCVForUnity.UnityIntegration.Worker.DnnModule.MediaPipe.SkeletonVisualizer
{
    /// <summary>
    /// Visualizes a 3D hand skeleton with <see cref="LineRenderer"/> from MediaPipe hand pose estimation (world landmarks).
    /// Topology matches <see cref="MediaPipeHandLandmarkerMultiBackend"/> hand landmark connections (21-landmark hand mesh).
    /// </summary>
    public class MediaPipeHandPoseSkeletonVisualizer : MediaPipeSkeletonVisualizerBase
    {
        // Constants
        /// <summary>
        /// Same edge set as <see cref="MediaPipeHandLandmarkerMultiBackend"/> hand landmark connections (21-landmark hand mesh).
        /// </summary>
        protected static readonly (int, int)[] HAND_EDGES =
        {
            ((int)KeyPoint.Wrist, (int)KeyPoint.Thumb1),
            ((int)KeyPoint.Thumb1, (int)KeyPoint.Thumb2),
            ((int)KeyPoint.Thumb2, (int)KeyPoint.Thumb3),
            ((int)KeyPoint.Thumb3, (int)KeyPoint.Thumb4),

            ((int)KeyPoint.Wrist, (int)KeyPoint.Index1),
            ((int)KeyPoint.Index1, (int)KeyPoint.Index2),
            ((int)KeyPoint.Index2, (int)KeyPoint.Index3),
            ((int)KeyPoint.Index3, (int)KeyPoint.Index4),

            ((int)KeyPoint.Wrist, (int)KeyPoint.Middle1),
            ((int)KeyPoint.Middle1, (int)KeyPoint.Middle2),
            ((int)KeyPoint.Middle2, (int)KeyPoint.Middle3),
            ((int)KeyPoint.Middle3, (int)KeyPoint.Middle4),

            ((int)KeyPoint.Wrist, (int)KeyPoint.Ring1),
            ((int)KeyPoint.Ring1, (int)KeyPoint.Ring2),
            ((int)KeyPoint.Ring2, (int)KeyPoint.Ring3),
            ((int)KeyPoint.Ring3, (int)KeyPoint.Ring4),

            ((int)KeyPoint.Wrist, (int)KeyPoint.Pinky1),
            ((int)KeyPoint.Pinky1, (int)KeyPoint.Pinky2),
            ((int)KeyPoint.Pinky2, (int)KeyPoint.Pinky3),
            ((int)KeyPoint.Pinky3, (int)KeyPoint.Pinky4),

            ((int)KeyPoint.Index1, (int)KeyPoint.Middle1),
            ((int)KeyPoint.Middle1, (int)KeyPoint.Ring1),
            ((int)KeyPoint.Ring1, (int)KeyPoint.Pinky1),
        };

        protected const string SKELETON_LINE_OBJECT_NAME = "HandLine";

        // Unity Lifecycle Methods
        protected void Reset()
        {
            _skeletonStartWidth = 0.004f;
            _skeletonEndWidth = 0.001f;
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
        }

        // Public Methods
        /// <summary>
        /// Updates the hand pose skeleton visualization with the provided world landmarks.
        /// </summary>
        /// <param name="landmarksWorld">ReadOnlySpan of 21 world landmarks representing hand keypoints.</param>
        public virtual void UpdatePose(ReadOnlySpan<Extensions.Vec3f> landmarksWorld)
        {
            UpdatePoseCore(landmarksWorld);
        }

        /// <summary>
        /// Updates the hand pose skeleton visualization with the provided world landmarks.
        /// </summary>
        /// <param name="landmarksWorld">Array of 21 world landmarks representing hand keypoints.</param>
        public virtual void UpdatePose(Extensions.Vec3f[] landmarksWorld)
        {
            if (landmarksWorld == null)
            {
                throw new ArgumentNullException(nameof(landmarksWorld));
            }

            UpdatePoseCore(landmarksWorld);
        }

        /// <summary>
        /// Updates the hand pose skeleton visualization with the provided result matrix.
        /// </summary>
        /// <param name="result">Packed hand result matrix from <see cref="MediaPipeHandLandmarkerMultiBackend.Detect"/> (first hand row).</param>
        public virtual void UpdatePose(Mat result)
        {
            result?.ThrowIfDisposed();
            if (result.empty())
            {
                return;
            }

            if (result.rows() < 132)
            {
                throw new ArgumentException("Invalid results matrix. It must have at least 132 rows.");
            }

            Span<Extensions.Vec3f> landmarksWorld = result.AsSpanRowRange<Extensions.Vec3f>(67, 67 + 63);
            UpdatePose(landmarksWorld);
        }

        // Protected Methods
        protected override (int, int)[] GetSkeletonEdges() => HAND_EDGES;

        protected override string GetSkeletonLineObjectName() => SKELETON_LINE_OBJECT_NAME;

        protected virtual void UpdatePoseCore(ReadOnlySpan<Extensions.Vec3f> landmarksWorld)
        {
            if (landmarksWorld.Length < 21)
            {
                throw new ArgumentException("Invalid landmarksWorld array. It must have at least 21 elements.");
            }

            UpdateAllSkeletonLines(landmarksWorld);
        }

        protected virtual void UpdatePoseCore(Extensions.Vec3f[] landmarksWorld)
        {
            if (landmarksWorld.Length < 21)
            {
                throw new ArgumentException("Invalid landmarksWorld array. It must have at least 21 elements.");
            }

            UpdateAllSkeletonLines(landmarksWorld);
        }
    }
}
#endif
