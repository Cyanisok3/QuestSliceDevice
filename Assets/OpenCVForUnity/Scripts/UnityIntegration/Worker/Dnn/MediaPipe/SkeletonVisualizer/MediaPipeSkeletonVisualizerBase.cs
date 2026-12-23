#if !UNITY_WSA_10_0

using System;
using System.Collections.Generic;
using UnityEngine;

namespace OpenCVForUnity.UnityIntegration.Worker.DnnModule.MediaPipe.SkeletonVisualizer
{
    /// <summary>
    /// Base class for visualizing MediaPipe-style landmark estimation as a 3D skeleton using <see cref="LineRenderer"/> instances.
    /// </summary>
    public abstract class MediaPipeSkeletonVisualizerBase : MonoBehaviour
    {
        // Nested Types
        /// <summary>
        /// Holds one skeleton segment: a <see cref="GameObject"/> and its <see cref="LineRenderer"/>.
        /// </summary>
        public class Skeleton
        {
            public GameObject LineObject;
            public LineRenderer Line;
        }

        // Constants
        protected const string DEFAULT_SKELETON_LINE_OBJECT_NAME = "Line";

        // Protected Fields
        [SerializeField]
        [Tooltip("When enabled, world landmarks are interpreted as Unity (left-handed) coordinates and Y is not negated. When disabled, landmarks are treated as MediaPipe-style right-handed coordinates and Y is negated for Unity display.")]
        protected bool _inputLandmarksInUnityCoordinates;

        protected readonly List<Skeleton> _skeletons = new List<Skeleton>();

        // Public Properties
        [SerializeField]
        protected Material _skeletonMaterial;

        /// <summary>
        /// Gets or sets the material assigned to each skeleton <see cref="LineRenderer"/>.
        /// </summary>
        public virtual Material SkeletonMaterial
        {
            get => _skeletonMaterial;
            set
            {
                _skeletonMaterial = value;
                ApplyVisualPropertiesToLines();
            }
        }

        [SerializeField]
        protected float _skeletonX;

        /// <summary>
        /// Gets or sets the skeleton offset along the X axis in local space.
        /// </summary>
        public virtual float SkeletonX
        {
            get => _skeletonX;
            set => _skeletonX = value;
        }

        [SerializeField]
        protected float _skeletonY;

        /// <summary>
        /// Gets or sets the skeleton offset along the Y axis in local space.
        /// </summary>
        public virtual float SkeletonY
        {
            get => _skeletonY;
            set => _skeletonY = value;
        }

        [SerializeField]
        protected float _skeletonZ;

        /// <summary>
        /// Gets or sets the skeleton offset along the Z axis in local space.
        /// </summary>
        public virtual float SkeletonZ
        {
            get => _skeletonZ;
            set => _skeletonZ = value;
        }

        [SerializeField]
        protected float _skeletonScale = 1f;

        /// <summary>
        /// Gets or sets the uniform scale applied to landmark positions and line widths.
        /// </summary>
        public virtual float SkeletonScale
        {
            get => _skeletonScale;
            set
            {
                _skeletonScale = value;
                ApplyVisualPropertiesToLines();
            }
        }

        [SerializeField]
        protected float _skeletonStartWidth = 0.005f;

        /// <summary>
        /// Gets or sets the start width of each skeleton line.
        /// </summary>
        public virtual float SkeletonStartWidth
        {
            get => _skeletonStartWidth;
            set
            {
                _skeletonStartWidth = value;
                ApplyVisualPropertiesToLines();
            }
        }

        [SerializeField]
        protected float _skeletonEndWidth = 0.005f;

        /// <summary>
        /// Gets or sets the end width of each skeleton line.
        /// </summary>
        public virtual float SkeletonEndWidth
        {
            get => _skeletonEndWidth;
            set
            {
                _skeletonEndWidth = value;
                ApplyVisualPropertiesToLines();
            }
        }

        [SerializeField]
        protected bool _showSkeleton = true;

        /// <summary>
        /// Gets or sets whether skeleton lines are drawn.
        /// </summary>
        public virtual bool ShowSkeleton
        {
            get => _showSkeleton;
            set
            {
                _showSkeleton = value;
                ClearLine();
            }
        }

        /// <summary>
        /// When enabled, world landmarks are interpreted as Unity (left-handed) coordinates and Y is not negated.
        /// When disabled, landmarks are treated as MediaPipe-style right-handed coordinates and Y is negated for Unity display.
        /// </summary>
        public virtual bool InputLandmarksInUnityCoordinates
        {
            get => _inputLandmarksInUnityCoordinates;
            set => _inputLandmarksInUnityCoordinates = value;
        }

        // Unity Lifecycle Methods
        protected virtual void OnDestroy()
        {
            foreach (var skeleton in _skeletons)
            {
                if (skeleton.LineObject != null)
                {
                    UnityEngine.Object.Destroy(skeleton.LineObject);
                }
            }

            _skeletons.Clear();
        }

        // Public Methods
        /// <summary>
        /// Clears each <see cref="LineRenderer"/> so stale segments are not left visible when detection drops out.
        /// </summary>
        public virtual void ClearLine()
        {
            int n = GetSkeletonEdges().Length;
            if (_skeletons.Count != n)
            {
                return;
            }

            for (int i = 0; i < n; ++i)
            {
                var skeleton = _skeletons[i];
                skeleton.Line.positionCount = 0;
                skeleton.Line.positionCount = 2;
            }
        }

        /// <summary>
        /// Resets skeleton line renderers by destroying and recreating all segments.
        /// </summary>
        /// <remarks>
        /// Unlike <see cref="ClearLine"/>, which only clears vertex positions, this method
        /// discards existing <see cref="LineRenderer"/> objects so material, width, layer,
        /// and internal list state are rebuilt on the next update.
        /// </remarks>
        public virtual void ResetVisualization()
        {
            DestroyAndRecreateSkeletons();
        }

        // Protected Methods
        /// <summary>
        /// Syncs material and line widths on existing <see cref="LineRenderer"/> instances from current skeleton settings.
        /// </summary>
        protected virtual void ApplyVisualPropertiesToLines()
        {
            for (int i = 0; i < _skeletons.Count; i++)
            {
                var skeleton = _skeletons[i];
                if (skeleton.Line == null)
                {
                    continue;
                }

                skeleton.Line.startWidth = SkeletonStartWidth * SkeletonScale;
                skeleton.Line.endWidth = SkeletonEndWidth * SkeletonScale;
                skeleton.Line.material = SkeletonMaterial;
            }
        }

        /// <summary>
        /// Destroys all skeleton line <see cref="GameObject"/> instances and clears <see cref="_skeletons"/>.
        /// The next <see cref="UpdateAllSkeletonLines"/> call recreates them via <see cref="EnsureSkeletonsCreated"/>.
        /// </summary>
        protected virtual void DestroyAndRecreateSkeletons()
        {
            foreach (var skeleton in _skeletons)
            {
                if (skeleton.LineObject != null)
                {
                    UnityEngine.Object.Destroy(skeleton.LineObject);
                }
            }

            _skeletons.Clear();
        }

        /// <summary>
        /// Edge list as pairs of landmark vertex indices. Derived classes return a static array defining the topology.
        /// </summary>
        protected abstract (int, int)[] GetSkeletonEdges();

        /// <summary>
        /// Base name for child <see cref="GameObject"/> instances created for each skeleton line.
        /// </summary>
        protected virtual string GetSkeletonLineObjectName() => DEFAULT_SKELETON_LINE_OBJECT_NAME;

        /// <summary>
        /// Updates every <see cref="LineRenderer"/> segment from the landmark span.
        /// </summary>
        /// <param name="landmarksWorld">Landmark positions in world or normalized coordinates.</param>
        /// <param name="skipOutOfRangeIndices">
        /// When true, skips edges whose endpoint indices are outside the landmark span (e.g. optional face mesh vertices).
        /// </param>
        protected virtual void UpdateAllSkeletonLines(ReadOnlySpan<Extensions.Vec3f> landmarksWorld, bool skipOutOfRangeIndices = false)
        {
            EnsureSkeletonsCreated();
            (int, int)[] edges = GetSkeletonEdges();
            for (int i = 0; i < edges.Length; i++)
            {
                var (idx1, idx2) = edges[i];
                if (skipOutOfRangeIndices && ((uint)idx1 >= (uint)landmarksWorld.Length || (uint)idx2 >= (uint)landmarksWorld.Length))
                {
                    continue;
                }

                SetLinePosition(i, idx1, idx2, landmarksWorld);
            }
        }

        /// <summary>
        /// Updates every <see cref="LineRenderer"/> segment from the landmark array.
        /// </summary>
        /// <param name="landmarksWorld">Landmark positions in world or normalized coordinates.</param>
        /// <param name="skipOutOfRangeIndices">
        /// When true, skips edges whose endpoint indices are outside the landmark array length.
        /// </param>
        protected virtual void UpdateAllSkeletonLines(Extensions.Vec3f[] landmarksWorld, bool skipOutOfRangeIndices = false)
        {
            EnsureSkeletonsCreated();
            (int, int)[] edges = GetSkeletonEdges();
            for (int i = 0; i < edges.Length; i++)
            {
                var (idx1, idx2) = edges[i];
                if (skipOutOfRangeIndices && ((uint)idx1 >= (uint)landmarksWorld.Length || (uint)idx2 >= (uint)landmarksWorld.Length))
                {
                    continue;
                }

                SetLinePosition(i, idx1, idx2, landmarksWorld);
            }
        }

        protected virtual void SetLinePosition(int index, int idx1, int idx2, ReadOnlySpan<Extensions.Vec3f> landmarksWorld)
        {
            SetLinePositionFromLandmarks(index, landmarksWorld[idx1], landmarksWorld[idx2]);
        }

        protected virtual void SetLinePosition(int index, int idx1, int idx2, Extensions.Vec3f[] landmarksWorld)
        {
            SetLinePositionFromLandmarks(index, landmarksWorld[idx1], landmarksWorld[idx2]);
        }

        protected virtual void SetLinePositionFromLandmarks(int index, Extensions.Vec3f landmark1, Extensions.Vec3f landmark2)
        {
            float yMul = _inputLandmarksInUnityCoordinates ? 1f : -1f;

            _skeletons[index].Line.SetPosition(0, new Vector3(
                landmark1.Item1 * SkeletonScale * 1 + SkeletonX,
                landmark1.Item2 * SkeletonScale * yMul + SkeletonY,
                landmark1.Item3 * SkeletonScale * 1 + SkeletonZ
                ));

            _skeletons[index].Line.SetPosition(1, new Vector3(
                landmark2.Item1 * SkeletonScale * 1 + SkeletonX,
                landmark2.Item2 * SkeletonScale * yMul + SkeletonY,
                landmark2.Item3 * SkeletonScale * 1 + SkeletonZ
                ));
        }

        protected virtual void EnsureSkeletonsCreated()
        {
            if (_skeletons.Count == 0)
            {
                int n = GetSkeletonEdges().Length;
                for (int i = 0; i < n; i++)
                {
                    AddSkeleton();
                }
            }
        }

        protected virtual void AddSkeleton()
        {
            var index = _skeletons.Count;
            var lineObject = new GameObject($"{GetSkeletonLineObjectName()}_{index}");
            lineObject.transform.parent = gameObject.transform;

            lineObject.layer = gameObject.layer;

            var sk = new Skeleton
            {
                LineObject = lineObject
            };

            sk.Line = sk.LineObject.AddComponent<LineRenderer>();
            sk.Line.startWidth = SkeletonStartWidth * SkeletonScale;
            sk.Line.endWidth = SkeletonEndWidth * SkeletonScale;

            sk.Line.positionCount = 2;
            sk.Line.material = SkeletonMaterial;

            _skeletons.Add(sk);
        }
    }
}

#endif
