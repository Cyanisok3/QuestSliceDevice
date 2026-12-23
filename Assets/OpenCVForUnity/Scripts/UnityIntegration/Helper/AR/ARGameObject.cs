using OpenCVForUnity.CoreModule;
using UnityEngine;
using UnityEngine.Events;
using static OpenCVForUnity.Extensions.OpenCVARUtils;
using OpenCVForUnity.Extensions.AR;

#if UNITY_EDITOR

using UnityEditor;
using OpenCVForUnity.UnityIntegration.Helper.AR.Editor;

#endif

namespace OpenCVForUnity.UnityIntegration.Helper.AR
{
    /// <summary>
    /// Unity integration layer for an AR object that works with <see cref="ARCamera"/>.
    /// Bridges Inspector settings and <c>Vector2[]</c>/<c>Vector3[]</c> point data to
    /// <see cref="ARPoseEstimator"/>, then applies the returned pose via
    /// <see cref="ConvertPoseDataToMatrix"/> and <see cref="UpdateTransform"/>.
    /// </summary>
    /// <remarks>
    /// - Pose estimation (solvePnP, RANSAC, refinement, RMS rejection, NDC viewport, outlier hold, low-pass, smoothing)
    ///   runs in <see cref="ARPoseEstimator"/>; this class mirrors Inspector values into
    ///   <see cref="ARPoseEstimator.ARPoseEstimateSettings"/> before each estimate.
    /// - Converts <see cref="ImagePoints"/> / <see cref="ObjectPoints"/> to <c>Mat</c> and optionally inverts object-point Y when <see cref="ObjectPointsInUnityCoordinates"/> is enabled.
    /// - Configurable NDC ranges are passed to the estimator; the latest inside/outside state is exposed by <see cref="IsARGameObjectInARCameraViewport"/>.
    /// - Supports axis inversion transformations for AR matrix adjustments.
    /// - Triggers events when the object enters or exits the AR camera viewport with configurable delay frames.
    /// - <see cref="OnEnterARCameraViewport"/> and <see cref="OnExitARCameraViewport"/> fire from within
    ///   <see cref="CalculateARMatrix"/> after the delay frame counts
    ///   <see cref="DelayFrameOnEnterARCameraViewportEvent"/> and <see cref="DelayFrameOnExitARCameraViewportEvent"/>.
    /// - For those events to fire reliably, update <see cref="ImagePoints"/> and <see cref="ObjectPoints"/> on every frame
    ///   where new points are obtained (or call <see cref="ResetImagePointsAndObjectPoints"/> when clearing), and invoke
    ///   <see cref="CalculateARMatrix"/> via <see cref="ARHelper"/> each frame.
    /// </remarks>
    public class ARGameObject : MonoBehaviour
    {
        // Public Properties
        [Header("SolvePnP Settings")]

        [Header("2D Points")]

        [SerializeField, Tooltip("Specify the imagePoints argument to the Calib3d.solvePnP() method.")]
        protected Vector2[] _imagePoints = null;

        /// <summary>
        /// Specify the imagePoints argument to the Calib3d.solvePnP() method.
        /// </summary>
        public virtual Vector2[] ImagePoints
        {
            get { return _imagePoints; }
            set
            {
                _imagePoints = value;

                _changedSolvePnPParameters = true;
                //Debug.Log("changedSolvePnPParameters " + changedSolvePnPParameters, this);
            }
        }

        [Header("3D Points")]

        [SerializeField, Tooltip("When enabled, ObjectPoints are interpreted as Unity (left-handed) coordinates. Y is inverted before solvePnP so points are passed to OpenCV in a right-handed coordinate system. When disabled, ObjectPoints are already in OpenCV right-handed coordinates.")]
        protected bool _objectPointsInUnityCoordinates = false;

        /// <summary>
        /// When enabled, <see cref="ObjectPoints"/> are interpreted as Unity (left-handed) coordinates.
        /// Y is inverted before solvePnP so points are passed to OpenCV in a right-handed coordinate system.
        /// When disabled, <see cref="ObjectPoints"/> are already in OpenCV right-handed coordinates.
        /// </summary>
        public virtual bool ObjectPointsInUnityCoordinates
        {
            get => _objectPointsInUnityCoordinates;
            set
            {
                if (_objectPointsInUnityCoordinates == value)
                {
                    return;
                }

                _objectPointsInUnityCoordinates = value;
                _changedSolvePnPParameters = true;
            }
        }

        [SerializeField, Tooltip("Specify the objectPoints argument to the Calib3d.solvePnP() method.")]
        protected Vector3[] _objectPoints = null;

        /// <summary>
        /// Specify the objectPoints argument to the Calib3d.solvePnP() method.
        /// </summary>
        public virtual Vector3[] ObjectPoints
        {
            get { return _objectPoints; }
            set
            {
                _objectPoints = value;

                _changedSolvePnPParameters = true;
                //Debug.Log("changedSolvePnPParameters " + changedSolvePnPParameters, this);
            }
        }

        [Space(10)]

        [SerializeField, Tooltip("solvePnP flags mirrored into ARPoseEstimator.ARPoseEstimateSettings before Estimate.")]
        protected ARPoseEstimator.Calib3dSolvePnPFlagsMode _solvePnPFlagsMode =
            ARPoseEstimator.Calib3dSolvePnPFlagsMode.SOLVEPNP_ITERATIVE;

        /// <summary>
        /// solvePnP flags mirrored into <see cref="ARPoseEstimator.ARPoseEstimateSettings"/>
        /// before <see cref="ARPoseEstimator.Estimate"/>.
        /// </summary>
        public virtual ARPoseEstimator.Calib3dSolvePnPFlagsMode SolvePnPFlagsMode
        {
            get => _solvePnPFlagsMode;
            set
            {
                if (_solvePnPFlagsMode == value)
                {
                    return;
                }

                _solvePnPFlagsMode = value;
                _changedSolvePnPParameters = true;
            }
        }

        [Space(10)]

        [SerializeField, Tooltip("If this flag is set to true, Calib3d.SOLVEPNP_ITERATIVE is used for Calib3d.solvePnP() after the initial Calib3d.solvePnP() call.")]
        protected bool _useSOLVEPNP_ITERATIVE = false;

        /// <summary>
        /// If this flag is set to true, Calib3d.SOLVEPNP_ITERATIVE is used for solvePnP when the AR object is already detected (not first detection).
        /// </summary>
        public virtual bool UseSOLVEPNP_ITERATIVE
        {
            get => _useSOLVEPNP_ITERATIVE;
            set
            {
                if (_useSOLVEPNP_ITERATIVE == value)
                {
                    return;
                }

                _useSOLVEPNP_ITERATIVE = value;
                _changedSolvePnPParameters = true;
            }
        }

        [Space(10)]

        [SerializeField, Tooltip("If this flag is set to true, Calib3d.solvePnPRansac() is called before Calib3d.solvePnP() to filter out outliers.")]
        protected bool _useSolvePnPRansac = false;

        /// <summary>
        /// If this flag is set to true, Calib3d.solvePnPRansac() is called before Calib3d.solvePnP() to filter out outliers.
        /// </summary>
        public virtual bool UseSolvePnPRansac
        {
            get => _useSolvePnPRansac;
            set
            {
                if (_useSolvePnPRansac == value)
                {
                    return;
                }

                _useSolvePnPRansac = value;
                _changedSolvePnPParameters = true;
            }
        }

        [SerializeField, Tooltip("Maximum number of iterations for RANSAC.")]
        [Range(1, 10000)]
        protected int _iterationsCount = 100;

        /// <summary>
        /// Maximum number of iterations for RANSAC.
        /// </summary>
        public virtual int IterationsCount
        {
            get => _iterationsCount;
            set
            {
                if (_iterationsCount == value)
                {
                    return;
                }

                _iterationsCount = value;
                _changedSolvePnPParameters = true;
            }
        }

        [SerializeField, Tooltip("Maximum reprojection error (pixels) used for inlier classification in solvePnPRansac. This is the distance between observed 2D points and 2D points projected from 3D points using the estimated pose.")]
        [Range(0.1f, 128.0f)]
        protected float _reprojectionError = 8.0f;

        /// <summary>
        /// Reprojection error threshold (pixels) passed to solvePnPRansac. This is not an epipolar distance.
        /// </summary>
        public virtual float ReprojectionError
        {
            get => _reprojectionError;
            set
            {
                if (_reprojectionError.Equals(value))
                {
                    return;
                }

                _reprojectionError = value;
                _changedSolvePnPParameters = true;
            }
        }

        [SerializeField, Tooltip("Confidence level for RANSAC.")]
        [Range(0.0f, 1.0f)]
        protected float _confidence = 0.99f;

        /// <summary>
        /// Confidence level for RANSAC.
        /// </summary>
        public virtual float Confidence
        {
            get => _confidence;
            set
            {
                if (_confidence.Equals(value))
                {
                    return;
                }

                _confidence = value;
                _changedSolvePnPParameters = true;
            }
        }

        [Space(10)]

        [SerializeField, Tooltip("Post-solvePnP refinement method mirrored into ARPoseEstimator.ARPoseEstimateSettings before Estimate.")]
        protected ARPoseEstimator.SolvePnPRefinementMethod _solvePnPRefinementMethod =
            ARPoseEstimator.SolvePnPRefinementMethod.None;

        /// <summary>
        /// Post-solvePnP refinement method mirrored into
        /// <see cref="ARPoseEstimator.ARPoseEstimateSettings"/> before
        /// <see cref="ARPoseEstimator.Estimate"/>.
        /// </summary>
        public virtual ARPoseEstimator.SolvePnPRefinementMethod RefinementMethod
        {
            get => _solvePnPRefinementMethod;
            set
            {
                if (_solvePnPRefinementMethod == value)
                {
                    return;
                }

                _solvePnPRefinementMethod = value;
                _changedSolvePnPParameters = true;
            }
        }

        [SerializeField, Tooltip("If refinement is enabled, the refinement method is called if the reprojection error RMS is greater than the specified threshold.")]
        [Range(0.0f, 5000.0f)]
        protected float _solvePnPRefinementRMSThreshold = 1.0f;

        /// <summary>
        /// If refinement is enabled, the refinement method is called if the reprojection error RMS is greater than the specified threshold.
        /// </summary>
        public virtual float SolvePnPRefinementRMSThreshold
        {
            get => _solvePnPRefinementRMSThreshold;
            set
            {
                if (_solvePnPRefinementRMSThreshold.Equals(value))
                {
                    return;
                }

                _solvePnPRefinementRMSThreshold = value;
                _changedSolvePnPParameters = true;
            }
        }

        [SerializeField, Tooltip("When enabled, frames whose reprojection error RMS exceeds the rejection threshold are treated the same as being outside the viewport.")]
        protected bool _rejectPoseByReprojectionRms = false;

        /// <summary>
        /// Applies the RMS-based rejection gate when enabled.
        /// </summary>
        public virtual bool RejectPoseByReprojectionRms
        {
            get => _rejectPoseByReprojectionRms;
            set
            {
                if (_rejectPoseByReprojectionRms == value)
                {
                    return;
                }

                _rejectPoseByReprojectionRms = value;
                _changedSolvePnPParameters = true;
            }
        }

        [SerializeField, Tooltip("If reprojection error RMS (post-refinement when refinement runs) exceeds this value, the pose is rejected and treated as outside the viewport. This is independent from the refinement start threshold.")]
        [Range(0.0f, 5000.0f)]
        protected float _rejectReprojectionRMSThreshold = 5.0f;

        /// <summary>
        /// RMS rejection threshold (pixels). Independent from the refinement threshold.
        /// </summary>
        public virtual float RejectReprojectionRMSThreshold
        {
            get => _rejectReprojectionRMSThreshold;
            set
            {
                if (_rejectReprojectionRMSThreshold.Equals(value))
                {
                    return;
                }

                _rejectReprojectionRMSThreshold = value;
                _changedSolvePnPParameters = true;
            }
        }

        [Header("NDC Range Settings")]

        [SerializeField, Tooltip("Valid NDC X range passed to ARPoseEstimator during CalculateARMatrix. Latest inside/outside state is exposed by IsARGameObjectInARCameraViewport.")]
#if UNITY_EDITOR
        [LabeledVector2("Min", "Max")]
#endif
        protected Vector2 _ndcXRange = new Vector2(-1.0f, 1.0f);

        /// <summary>
        /// Valid NDC X range passed to <see cref="ARPoseEstimator"/> during
        /// <see cref="CalculateARMatrix"/>. The latest inside/outside state is exposed by
        /// <see cref="IsARGameObjectInARCameraViewport"/>.
        /// </summary>
        public virtual Vector2 NdcXRange
        {
            get => _ndcXRange;
            set => _ndcXRange = value;
        }

        [SerializeField, Tooltip("Valid NDC Y range passed to ARPoseEstimator during CalculateARMatrix. Latest inside/outside state is exposed by IsARGameObjectInARCameraViewport.")]
#if UNITY_EDITOR
        [LabeledVector2("Min", "Max")]
#endif
        protected Vector2 _ndcYRange = new Vector2(-1.0f, 1.0f);

        /// <summary>
        /// Valid NDC Y range passed to <see cref="ARPoseEstimator"/> during
        /// <see cref="CalculateARMatrix"/>. The latest inside/outside state is exposed by
        /// <see cref="IsARGameObjectInARCameraViewport"/>.
        /// </summary>
        public virtual Vector2 NdcYRange
        {
            get => _ndcYRange;
            set => _ndcYRange = value;
        }

        [SerializeField, Tooltip("Valid NDC Z range passed to ARPoseEstimator during CalculateARMatrix. Latest inside/outside state is exposed by IsARGameObjectInARCameraViewport.")]
#if UNITY_EDITOR
        [LabeledVector2("Min", "Max")]
#endif
        protected Vector2 _ndcZRange = new Vector2(0.0f, 1.0f);

        /// <summary>
        /// Valid NDC Z range passed to <see cref="ARPoseEstimator"/> during
        /// <see cref="CalculateARMatrix"/>. The latest inside/outside state is exposed by
        /// <see cref="IsARGameObjectInARCameraViewport"/>.
        /// </summary>
        public virtual Vector2 NdcZRange
        {
            get => _ndcZRange;
            set => _ndcZRange = value;
        }

#if UNITY_EDITOR
        [SerializeField, Tooltip("When enabled, draws a wireframe of the NDC range volume in the Scene view (uses parent ARHelper → ARCamera projection matrix).")]
        private bool _ndcRangeDebugDrawInScene = true;

        // Constants
        private static readonly int[,] NDC_DEBUG_BOX_EDGES =
        {
            { 0, 1 }, { 0, 2 }, { 0, 4 }, { 1, 3 }, { 1, 5 }, { 2, 3 },
            { 2, 6 }, { 3, 7 }, { 4, 5 }, { 4, 6 }, { 5, 7 }, { 6, 7 },
        };

        // Unity Editor Methods
        /// <summary>
        /// Draws the NDC range volume wireframe in the Scene view when debug drawing is enabled.
        /// </summary>
        private void OnDrawGizmos()
        {
            if (!_ndcRangeDebugDrawInScene)
            {
                return;
            }

            DrawNdcRangeVolumeGizmo();
        }

        /// <summary>
        /// Inverse-projects the eight corners of the NDC axis-aligned box to camera space and draws edges in the Scene view.
        /// </summary>
        private void DrawNdcRangeVolumeGizmo()
        {
            ARHelper helper = GetComponentInParent<ARHelper>(true);
            if (helper == null || helper.ARCamera == null)
            {
                return;
            }

            ARCamera arCam = helper.ARCamera;
            Camera cam = arCam.GetComponent<Camera>();
            if (cam == null)
            {
                return;
            }

            Matrix4x4 projectionMatrix = arCam.OpenCvCameraProjectionMatrix;
            if (projectionMatrix.m00 == 0f && projectionMatrix.m11 == 0f && projectionMatrix.m22 == 0f && projectionMatrix.m33 == 0f)
            {
                return;
            }

            Vector3[] worldCorners = new Vector3[8];
            bool allOk = true;
            for (int i = 0; i < 8; i++)
            {
                float nx = (i & 1) != 0 ? _ndcXRange.y : _ndcXRange.x;
                float ny = (i & 2) != 0 ? _ndcYRange.y : _ndcYRange.x;
                float nz = (i & 4) != 0 ? _ndcZRange.y : _ndcZRange.x;
                if (!TryCameraSpaceFromNdcClipHomogeneous(projectionMatrix, nx, ny, nz, out Vector3 camSpace))
                {
                    allOk = false;
                    break;
                }

                worldCorners[i] = cam.transform.TransformPoint(camSpace);
            }

            if (!allOk)
            {
                return;
            }

            Color prev = Handles.color;
            Handles.color = new Color(0.2f, 0.85f, 0.35f, 0.95f);

            for (int e = 0; e < NDC_DEBUG_BOX_EDGES.GetLength(0); e++)
            {
                int a = NDC_DEBUG_BOX_EDGES[e, 0];
                int b = NDC_DEBUG_BOX_EDGES[e, 1];
                Handles.DrawLine(worldCorners[a], worldCorners[b]);
            }

            // Vertices 0-3 are on the NDC Z = _ndcZRange.x plane; place the label at the center of that plane.
            Vector3 labelPos = (worldCorners[0] + worldCorners[1] + worldCorners[2] + worldCorners[3]) * 0.25f;

            Handles.Label(labelPos, "NDC Range (viewport check)");

            Handles.color = prev;
        }

        /// <summary>
        /// Maps NDC (nx, ny, nz) to camera space using the inverse projection matrix (clip homogeneous (nx,ny,nz,1)).
        /// </summary>
        private static bool TryCameraSpaceFromNdcClipHomogeneous(Matrix4x4 projectionMatrix, float nx, float ny, float nz, out Vector3 cameraSpace)
        {
            cameraSpace = default;
            Matrix4x4 invProjectionMatrix = Matrix4x4.Inverse(projectionMatrix);
            Vector4 h = invProjectionMatrix * new Vector4(nx, ny, nz, 1f);
            if (Mathf.Abs(h.w) < 1e-7f || float.IsNaN(h.w) || float.IsInfinity(h.w))
            {
                return false;
            }

            cameraSpace = new Vector3(h.x / h.w, h.y / h.w, h.z / h.w);
            if (float.IsNaN(cameraSpace.x) || float.IsNaN(cameraSpace.y) || float.IsNaN(cameraSpace.z))
            {
                return false;
            }

            if (float.IsInfinity(cameraSpace.x) || float.IsInfinity(cameraSpace.y) || float.IsInfinity(cameraSpace.z))
            {
                return false;
            }

            return true;
        }
#endif

        [Header("OutlierRejectionFilter")]

        [SerializeField, Tooltip("When enabled, estimates whose position/rotation delta from the previously accepted pose exceed thresholds are rejected, and display holds the previous pose.")]
        protected bool _useOutlierRejectionFilter = false;

        /// <summary>
        /// Whether outlier rejection (pose hold) is enabled.
        /// </summary>
        public virtual bool UseOutlierRejectionFilter
        {
            get => _useOutlierRejectionFilter;
            set => _useOutlierRejectionFilter = value;
        }

        [SerializeField, Tooltip("Outlier check setting. Rejects the current frame estimate if its position delta from the last accepted pose exceeds this value (meters).")]
        [Min(0.0001f)]
        protected float _outlierRejectionMaxPositionDeltaMeters = 0.35f;

        /// <summary>
        /// Position threshold for outlier rejection (meters).
        /// </summary>
        public virtual float OutlierRejectionMaxPositionDeltaMeters
        {
            get => _outlierRejectionMaxPositionDeltaMeters;
            set => _outlierRejectionMaxPositionDeltaMeters = Mathf.Max(0.0001f, value);
        }

        [SerializeField, Tooltip("Outlier check setting. Rejects the current frame estimate if its rotation delta from the last accepted pose exceeds this value (degrees).")]
        [Min(0.1f)]
        protected float _outlierRejectionMaxRotationDeltaDegrees = 55f;

        /// <summary>
        /// Rotation threshold for outlier rejection (degrees).
        /// </summary>
        public virtual float OutlierRejectionMaxRotationDeltaDegrees
        {
            get => _outlierRejectionMaxRotationDeltaDegrees;
            set => _outlierRejectionMaxRotationDeltaDegrees = Mathf.Max(0.1f, value);
        }

        [Header("LowPassFilter")]

        [SerializeField, Tooltip("When enabled, LowPassFilter suppresses noise.")]
        protected bool _useLowPassFilter = false;

        /// <summary>
        /// When enabled, LowPassFilter suppresses noise.
        /// </summary>
        public virtual bool UseLowPassFilter
        {
            get => _useLowPassFilter;
            set => _useLowPassFilter = value;
        }

        [SerializeField, Tooltip("Position parameter of LowPassFilter (Value in meters)")]
        [Range(0.0f, 1.0f)]
        protected float _positionLowPassParam = 0.01f;

        /// <summary>
        /// Position parameter of LowPassFilter (Value in meters)
        /// </summary>
        public virtual float PositionLowPassParam
        {
            get => _positionLowPassParam;
            set => _positionLowPassParam = value;
        }

        [SerializeField, Tooltip("Rotation parameter of LowPassFilter (Value in degrees)")]
        [Range(0.0f, 45.0f)]
        protected float _rotationLowPassParam = 4f;

        /// <summary>
        /// Rotation parameter of LowPassFilter (Value in degrees)
        /// </summary>
        public virtual float RotationLowPassParam
        {
            get => _rotationLowPassParam;
            set => _rotationLowPassParam = value;
        }

        [Header("SmoothingFilter")]

        [SerializeField, Tooltip("When enabled, smoothing filter suppresses noise.")]
        protected bool _useSmoothingFilter = false;

        /// <summary>
        /// When enabled, smoothing filter suppresses noise.
        /// </summary>
        public virtual bool UseSmoothingFilter
        {
            get => _useSmoothingFilter;
            set => _useSmoothingFilter = value;
        }

        [SerializeField, Tooltip("Smoothing factor for position (0.0 = no filtering, 1.0 = maximum filtering). Higher values result in more smoothing and slower response to changes.")]
        [Range(0.0f, 1.0f)]
        protected float _positionSmoothingFactor = 0.2f;

        /// <summary>
        /// Smoothing factor for position (0.0 = no filtering, 1.0 = maximum filtering). Higher values result in more smoothing and slower response to changes.
        /// </summary>
        public virtual float PositionSmoothingFactor
        {
            get => _positionSmoothingFactor;
            set => _positionSmoothingFactor = Mathf.Clamp01(value);
        }

        [SerializeField, Tooltip("Smoothing factor for rotation (0.0 = no filtering, 1.0 = maximum filtering). Higher values result in more smoothing and slower response to changes.")]
        [Range(0.0f, 1.0f)]
        protected float _rotationSmoothingFactor = 0.3f;

        /// <summary>
        /// Smoothing factor for rotation (0.0 = no filtering, 1.0 = maximum filtering). Higher values result in more smoothing and slower response to changes.
        /// </summary>
        public virtual float RotationSmoothingFactor
        {
            get => _rotationSmoothingFactor;
            set => _rotationSmoothingFactor = Mathf.Clamp01(value);
        }

        [Header("ARMatrix")]

        [SerializeField, Tooltip("When ON, ARMatrix includes conversion from OpenCV right-handed coordinates to Unity left-handed coordinates (ConvertPoseDataToMatrix convertToUnityCoordinates) during calculation. When OFF, no conversion is applied. This is independent from ObjectPointsInUnityCoordinates.")]
        protected bool _convertToUnityCoordinates = true;

        /// <summary>
        /// Whether the matrix returned by <see cref="GetARMatrix"/> includes conversion from OpenCV right-handed to Unity left-handed coordinates
        /// (passed to <see cref="ConvertPoseDataToMatrix"/> as <c>convertToUnityCoordinates</c>).
        /// </summary>
        public virtual bool ConvertToUnityCoordinates
        {
            get => _convertToUnityCoordinates;
            set
            {
                if (_convertToUnityCoordinates == value)
                {
                    return;
                }

                _convertToUnityCoordinates = value;
                RefreshTransformMatrixFromCachedPoseIfPossible();
            }
        }

        [Header("Apply axis inversion to ARMatrix")]

        [SerializeField, Tooltip("Apply X-axis inversion to ARMatrix.")]
        protected bool _applyXaxisInversionToARMatrix = false;

        /// <summary>
        /// Apply X-axis inversion to ARMatrix.
        /// </summary>
        public virtual bool ApplyXaxisInversionToARMatrix
        {
            get => _applyXaxisInversionToARMatrix;
            set => _applyXaxisInversionToARMatrix = value;
        }

        [SerializeField, Tooltip("Apply Y-axis inversion to ARMatrix.")]
        protected bool _applyYaxisInversionToARMatrix = false;

        /// <summary>
        /// Apply Y-axis inversion to ARMatrix.
        /// </summary>
        public virtual bool ApplyYaxisInversionToARMatrix
        {
            get => _applyYaxisInversionToARMatrix;
            set => _applyYaxisInversionToARMatrix = value;
        }

        [SerializeField, Tooltip("Apply Z-axis inversion to ARMatrix.")]
        protected bool _applyZaxisInversionToARMatrix = false;

        /// <summary>
        /// Apply Z-axis inversion to ARMatrix.
        /// </summary>
        public virtual bool ApplyZaxisInversionToARMatrix
        {
            get => _applyZaxisInversionToARMatrix;
            set => _applyZaxisInversionToARMatrix = value;
        }

        [Header("Event")]

        [SerializeField, Tooltip("Invoke UnityEvent onEnterARCameraViewport only when the ARGameObject is in the ARCamera viewport for the specified number of consecutive frames. Prevents frequent notifications due to noise.")]
        [Range(0.0f, 100.0f)]
        protected int _delayFrameOnEnterARCameraViewportEvent = 0;

        /// <summary>
        /// Invoke UnityEvent onEnterARCameraViewport only when the ARGameObject is in the ARCamera viewport for the specified number of consecutive frames. Prevents frequent notifications due to noise.
        /// </summary>
        public virtual int DelayFrameOnEnterARCameraViewportEvent
        {
            get => _delayFrameOnEnterARCameraViewportEvent;
            set => _delayFrameOnEnterARCameraViewportEvent = value;
        }

        [SerializeField, Tooltip("UnityEvent notified when an ARGameObject enters the viewport of the ARCamera")]
        protected UnityEvent<ARHelper, ARCamera, ARGameObject> _onEnterARCameraViewport;

        /// <summary>
        /// UnityEvent notified when the ARGameObject enters the viewport of the ARCamera
        /// </summary>
        public virtual UnityEvent<ARHelper, ARCamera, ARGameObject> OnEnterARCameraViewport
        {
            get => _onEnterARCameraViewport;
            set => _onEnterARCameraViewport = value;
        }

        [SerializeField, Tooltip("Invoke UnityEvent OnExitARCameraViewport only when the ARGameObject is outside the ARCamera viewport for the specified number of consecutive frames. Prevents frequent notifications due to noise.")]
        [Range(0.0f, 100.0f)]
        protected int _delayFrameOnExitARCameraViewportEvent = 0;

        /// <summary>
        /// Invoke UnityEvent onExitARCameraViewport only when the ARGameObject is outside the ARCamera viewport for the specified number of consecutive frames. Prevents frequent notifications due to noise.
        /// </summary>
        public virtual int DelayFrameOnExitARCameraViewportEvent
        {
            get => _delayFrameOnExitARCameraViewportEvent;
            set => _delayFrameOnExitARCameraViewportEvent = value;
        }

        [SerializeField, Tooltip("UnityEvent notified when an ARGameObject exits the viewport of the ARCamera")]
        protected UnityEvent<ARHelper, ARCamera, ARGameObject> _onExitARCameraViewport;

        /// <summary>
        /// UnityEvent notified when the ARGameObject exits the viewport of the ARCamera
        /// </summary>
        public virtual UnityEvent<ARHelper, ARCamera, ARGameObject> OnExitARCameraViewport
        {
            get => _onExitARCameraViewport;
            set => _onExitARCameraViewport = value;
        }

        [Header("Debug Settings")]

        [SerializeField, Tooltip("Enable debug output to console.")]
        protected bool _enableDebugOutput = false;

        /// <summary>
        /// Enable debug output to console.
        /// </summary>
        public virtual bool EnableDebugOutput
        {
            get => _enableDebugOutput;
            set => _enableDebugOutput = value;
        }

        // Private Fields
        /// <summary>
        /// The number of frames to wait for the ARCamera event to fire.
        /// </summary>
        protected int _arCameraEventCount = -1;

        /// <summary>
        /// The old pose data from the latest valid estimate (for inspector refresh without re-running solvePnP).
        /// </summary>
        protected PoseData _lastFilteredPose;

        /// <summary>
        /// Whether <see cref="_lastFilteredPose"/> holds a valid filtered pose.
        /// </summary>
        protected bool _hasLastFilteredPose = false;

        /// <summary>
        /// Shared AR pose estimation pipeline.
        /// </summary>
        protected ARPoseEstimator _poseEstimator;

        /// <summary>
        /// The matrix that inverts the X axis.
        /// </summary>
        protected Matrix4x4 _invertXMatrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(-1, 1, 1));

        /// <summary>
        /// The matrix that inverts the Y axis.
        /// </summary>
        protected Matrix4x4 _invertYMatrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(1, -1, 1));

        /// <summary>
        /// The matrix that inverts the Z axis.
        /// </summary>
        protected Matrix4x4 _invertZMatrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(1, 1, -1));

        /// <summary>
        /// The transformation matrix from poseData.
        /// </summary>
        protected Matrix4x4 _transformMatrix;

        /// <summary>
        /// The transformation matrix for AR.
        /// </summary>
        protected Matrix4x4 _arMatrix;

        /// <summary>
        /// Is the ARGameObject in the ARCameraViewport? This flag is updated when CalculateARMatrix() is called.
        /// </summary>
        protected bool _isARGameObjectInARCameraViewport = false;

        /// <summary>
        /// The flag that indicates whether SolvePnP parameters have changed.
        /// </summary>
        protected bool _changedSolvePnPParameters = false;

        /// <summary>
        /// The flag that indicates whether the ARMatrix has changed.
        /// </summary>
        protected bool _changedARMatrix = false;

        // Unity Lifecycle Methods
        protected virtual void Awake()
        {
            //Debug.Log("ARGameObject Awake()", this);

            if (_poseEstimator == null)
            {
                Initialize();
            }
        }

        protected virtual void OnDestroy()
        {
            //Debug.Log("ARGameObject OnDestroy()", this);

            Dispose();
        }

        // Public Methods
        /// <summary>
        /// Initializes resources, creates <see cref="ARPoseEstimator"/>, and resets AR state.
        /// Called from <see cref="Awake"/> when needed.
        /// </summary>
        public virtual void Initialize()
        {
            //Debug.Log("ARGameObject Initialize", this);

            _poseEstimator?.Dispose();
            _poseEstimator = new ARPoseEstimator();

            _hasLastFilteredPose = false;
            _lastFilteredPose = default;
            _transformMatrix = Matrix4x4.identity;
            _arMatrix = Matrix4x4.identity;

            _isARGameObjectInARCameraViewport = false;
            _arCameraEventCount = -1;

            _changedSolvePnPParameters = false;
            _changedARMatrix = false;
        }

        /// <summary>
        /// Disposes <see cref="ARPoseEstimator"/> and clears the reference.
        /// Called from <see cref="OnDestroy"/>.
        /// </summary>
        public virtual void Dispose()
        {
            //Debug.Log("ARGameObject Dispose", this);

            _poseEstimator?.Dispose();
            _poseEstimator = null;
        }

        // Private Methods
        /// <summary>
        /// Applies axis inversions to <see cref="_transformMatrix"/>, updates <see cref="_arMatrix"/>, and sets the update flag for <see cref="UpdateTransform"/>.
        /// </summary>
        private void PublishARMatrixFromCurrentTransformMatrix()
        {
            _arMatrix = _transformMatrix;
            if (_applyXaxisInversionToARMatrix)
            {
                _arMatrix = _arMatrix * _invertXMatrix;
            }

            if (_applyYaxisInversionToARMatrix)
            {
                _arMatrix = _arMatrix * _invertYMatrix;
            }

            if (_applyZaxisInversionToARMatrix)
            {
                _arMatrix = _arMatrix * _invertZMatrix;
            }

            _changedARMatrix = true;
        }

        /// <summary>
        /// Rebuilds <see cref="_transformMatrix"/> and <see cref="_arMatrix"/> from filtered <see cref="_lastFilteredPose"/> without running solvePnP (for example, when changing handedness flags in the inspector).
        /// </summary>
        private void RefreshTransformMatrixFromCachedPoseIfPossible()
        {
            if (!_hasLastFilteredPose)
            {
                return;
            }

            _transformMatrix = ConvertPoseDataToMatrix(ref _lastFilteredPose, convertToUnityCoordinates: _convertToUnityCoordinates);
            PublishARMatrixFromCurrentTransformMatrix();
        }

        /// <summary>
        /// Runs pose estimation when solvePnP inputs or settings have changed, then updates the AR matrix used by
        /// <see cref="UpdateTransform"/>.
        /// <para>
        /// Returns immediately when <c>_changedSolvePnPParameters</c> is false (no new image/object points or
        /// solvePnP-related setting change since the last call). Otherwise mirrors Inspector settings into
        /// <see cref="ARPoseEstimator"/>, calls
        /// <see cref="ARPoseEstimator.Estimate"/>, and applies
        /// <see cref="ConvertPoseDataToMatrix"/> when the result is valid.
        /// </para>
        /// Call via <see cref="ARHelper.CalculateARMatrix"/> before <see cref="UpdateTransform"/>.
        /// </summary>
        /// <param name="arHelper">Parent AR helper that supplies <see cref="ARCamera"/> intrinsics and projection.</param>
        public virtual void CalculateARMatrix(ARHelper arHelper)
        {
            //Debug.Log("CalculateARMatrix", this);

            if (!_changedSolvePnPParameters)
            {
                return;
            }

            _changedSolvePnPParameters = false;

            if (!IsValidArgsForCalculateARMatrix())
            {
                if (_enableDebugOutput)
                {
                    int ip = _imagePoints != null ? _imagePoints.Length : -1;
                    int op = _objectPoints != null ? _objectPoints.Length : -1;
                    Debug.LogWarning($"[ARGameObject] CalculateARMatrix skipped: invalid arguments (imagePoints={ip}, objectPoints={op}, solvePnPFlagsMode={_solvePnPFlagsMode})", this);
                }

                CheckARCameraEvent(false, arHelper);
                _isARGameObjectInARCameraViewport = false;

                return;
            }
            //Debug.Log("CalculateARMatrix 2", this);

            if (_poseEstimator == null)
            {
                Initialize();
            }

            Vector2[] imagePoints = _imagePoints;
            Vector3[] objectPoints;
            // When ObjectPoints are in Unity coordinates, convert to OpenCV right-handed by inverting Y.
            if (_objectPointsInUnityCoordinates)
            {
                objectPoints = new Vector3[_objectPoints.Length];
                for (int i = 0; i < _objectPoints.Length; i++)
                {
                    objectPoints[i] = new Vector3(_objectPoints[i].x, -_objectPoints[i].y, _objectPoints[i].z);
                }
            }
            else
            {
                objectPoints = _objectPoints;
            }

            Mat camMatrix = arHelper.ARCamera.GetCamMatrix();
            MatOfDouble distCoeffs = arHelper.ARCamera.GetDistCoeffs();

            SyncPoseEstimatorSettings();
            Mat4d opencvProjection = CopyMatrix4x4ToMat4d(arHelper.ARCamera.OpenCvCameraProjectionMatrix);

            ARPoseEstimator.ARPoseEstimateResult result;
            using (MatOfPoint2f imagePointsMat = new MatOfPoint2f(imagePoints))
            using (MatOfPoint3f objectPointsMat = new MatOfPoint3f(objectPoints))
            {
                result = _poseEstimator.Estimate(
                    objectPointsMat,
                    imagePointsMat,
                    camMatrix,
                    distCoeffs,
                    in opencvProjection);
            }

            bool isInARCameraViewport = result.IsValid;
            //Debug.Log("isInARCameraViewport " + isInARCameraViewport, this);

            if (isInARCameraViewport)
            {
                _lastFilteredPose = result.Pose;
                _hasLastFilteredPose = true;

                _transformMatrix = ConvertPoseDataToMatrix(ref _lastFilteredPose, convertToUnityCoordinates: _convertToUnityCoordinates);

                if (_enableDebugOutput)
                {
                    Debug.Log($"[ARGameObject] Pose (after filtering) pos={_lastFilteredPose.ToVector3()}, rot(euler)={_lastFilteredPose.ToQuaternion().eulerAngles}, LowPass={_useLowPassFilter}, Smoothing={_useSmoothingFilter}, OutlierHold={result.HeldDueToOutlier}", this);
                }
            }
            else
            {
                // Outside the viewport, reset cached pose flag; on re-entry, initialize from the current pose.
                _hasLastFilteredPose = false;
            }

            PublishARMatrixFromCurrentTransformMatrix();
            //Debug.Log("changedARMatrix " + changedARMatrix, this);

            CheckARCameraEvent(isInARCameraViewport, arHelper);
            _isARGameObjectInARCameraViewport = isInARCameraViewport;

            string viewportDetail = $"InsideNDCRange={result.InNdcRange}, RMSRejected={result.RejectedByReprojectionRms} (RMSRejectionGate={_rejectPoseByReprojectionRms}, RMSRejectionThreshold={_rejectReprojectionRMSThreshold})";
            if (isInARCameraViewport)
            {
                if (_enableDebugOutput)
                {
                    Debug.Log($"[ARGameObject] Viewport: valid=true, {viewportDetail}", this);
                }
            }
            else
            {
                if (_enableDebugOutput)
                {
                    Debug.LogWarning($"[ARGameObject] Viewport: valid=false (invalid), {viewportDetail}", this);
                }
            }
        }

        /// <summary>
        /// Mirrors Inspector settings into <see cref="ARPoseEstimator.Settings"/>
        /// before each <see cref="ARPoseEstimator.Estimate"/> call.
        /// </summary>
        private void SyncPoseEstimatorSettings()
        {
            ARPoseEstimator.ARPoseEstimateSettings settings = ARPoseEstimator.ARPoseEstimateSettings.Default;
            settings.SolvePnPFlagsMode = _solvePnPFlagsMode;
            settings.UseSOLVEPNP_ITERATIVE = _useSOLVEPNP_ITERATIVE;
            settings.UseSolvePnPRansac = _useSolvePnPRansac;
            settings.IterationsCount = _iterationsCount;
            settings.ReprojectionError = _reprojectionError;
            settings.Confidence = _confidence;
            settings.RefinementMethod = _solvePnPRefinementMethod;
            settings.SolvePnPRefinementRMSThreshold = _solvePnPRefinementRMSThreshold;
            settings.RejectPoseByReprojectionRms = _rejectPoseByReprojectionRms;
            settings.RejectReprojectionRMSThreshold = _rejectReprojectionRMSThreshold;
            settings.NdcXRange = new ARPoseEstimator.NdcAxisRange { Min = _ndcXRange.x, Max = _ndcXRange.y };
            settings.NdcYRange = new ARPoseEstimator.NdcAxisRange { Min = _ndcYRange.x, Max = _ndcYRange.y };
            settings.NdcZRange = new ARPoseEstimator.NdcAxisRange { Min = _ndcZRange.x, Max = _ndcZRange.y };
            settings.UseOutlierRejectionFilter = _useOutlierRejectionFilter;
            settings.OutlierRejectionMaxPositionDeltaMeters = _outlierRejectionMaxPositionDeltaMeters;
            settings.OutlierRejectionMaxRotationDeltaDegrees = _outlierRejectionMaxRotationDeltaDegrees;
            settings.UseLowPassFilter = _useLowPassFilter;
            settings.PositionLowPassParam = _positionLowPassParam;
            settings.RotationLowPassParam = _rotationLowPassParam;
            settings.UseSmoothingFilter = _useSmoothingFilter;
            settings.PositionSmoothingFactor = _positionSmoothingFactor;
            settings.RotationSmoothingFactor = _rotationSmoothingFactor;
            _poseEstimator.Settings = settings;
        }

        // Protected Methods
        /// <summary>
        /// Validates if the input arguments are valid for AR matrix calculation.
        /// </summary>
        protected virtual bool IsValidArgsForCalculateARMatrix()
        {
            // validate input arguments
            if (_imagePoints == null || _imagePoints.Length == 0)
            {
                return false;
            }

            if (_objectPoints == null || _objectPoints.Length == 0)
            {
                return false;
            }

            return ARPoseEstimator.IsValidPointCountForSolvePnPFlag(
                _objectPoints.Length,
                _imagePoints.Length,
                _solvePnPFlagsMode);
        }

        /// <summary>
        /// Manages events when the AR object enters or exits the AR camera viewport. The event trigger is delayed to prevent unnecessary consecutive event invocations.
        /// </summary>
        protected virtual void CheckARCameraEvent(bool isInViewport, ARHelper arHelper)
        {
            // If an event is already waiting to be triggered and the state changes, cancel the pending event.
            if (_arCameraEventCount >= 0 && _isARGameObjectInARCameraViewport != isInViewport)
            {
                _arCameraEventCount = -1; // Cancel the pending event.
                return;
            }

            // If no event is currently waiting and the state has changed, set up a new waiting period.
            if (_arCameraEventCount < 0 && _isARGameObjectInARCameraViewport != isInViewport)
            {
                // If entering the viewport, wait for `delayFrameOnEnterARCameraViewportEvent` frames before triggering the event.
                // If exiting the viewport, wait for `delayFrameOnExitARCameraViewportEvent` frames before triggering the event.
                _arCameraEventCount = isInViewport
                    ? _delayFrameOnEnterARCameraViewportEvent
                    : _delayFrameOnExitARCameraViewportEvent;
            }

            // If an event is waiting to be triggered, count down the frames.
            if (_arCameraEventCount >= 0)
            {
                if (_arCameraEventCount == 0) // When the countdown reaches zero, trigger the event.
                {
                    if (isInViewport)
                    {
                        // Event triggered when the AR object enters the AR camera viewport.
                        _onEnterARCameraViewport.Invoke(arHelper, arHelper.ARCamera, this);
                    }
                    else
                    {
                        // Event triggered when the AR object exits the AR camera viewport.
                        _onExitARCameraViewport.Invoke(arHelper, arHelper.ARCamera, this);
                    }
                    _arCameraEventCount = -1; // Disable the counter after triggering the event.
                }
                else
                {
                    _arCameraEventCount--; // Decrease the countdown counter.
                }
            }
        }

        /// <summary>
        /// Update the Transform of UpdateTarget using ARMatrix.
        /// This method uses the ARMatrix calculated by the CalculateARMatrix() method.
        /// This method assumes that the CalculateARMatrix() method has been called before this method.
        /// </summary>
        public virtual void UpdateTransform(ARHelper arHelper)
        {
            if (!_changedARMatrix)
            {
                return;
            }

            _changedARMatrix = false;

            //Debug.Log("UpdateTransform", this);

            if (_arMatrix.isIdentity)
            {
                return;
            }

            if (arHelper.UpdateTarget == ARHelper.ARUpdateTarget.ARCamera)
            {
                Matrix4x4 matrix = transform.localToWorldMatrix * _arMatrix.inverse;
                SetTransformFromMatrix(arHelper.ARCamera.transform, ref matrix);

            }
            else
            {
                Matrix4x4 matrix = arHelper.ARCamera.transform.localToWorldMatrix * _arMatrix;
                SetTransformFromMatrix(transform, ref matrix);
            }
        }

        /// <summary>
        /// Gets the rotation vector (<c>rvec</c>) updated by <see cref="CalculateARMatrix"/>.
        /// </summary>
        /// <returns>The rotation vector Mat, or <see langword="null"/> before initialization.</returns>
        public virtual Mat GetRvec()
        {
            return _poseEstimator?.GetRvec();
        }

        /// <summary>
        /// Gets the translation vector (<c>tvec</c>) updated by <see cref="CalculateARMatrix"/>.
        /// </summary>
        /// <returns>The translation vector Mat, or <see langword="null"/> before initialization.</returns>
        public virtual Mat GetTvec()
        {
            return _poseEstimator?.GetTvec();
        }

        /// <summary>
        /// Gets the AR transformation matrix updated by <see cref="CalculateARMatrix"/>.
        /// </summary>
        /// <returns>The AR matrix applied in <see cref="UpdateTransform"/>.</returns>
        public virtual Matrix4x4 GetARMatrix()
        {
            return _arMatrix;
        }

        /// <summary>
        /// Cached viewport flag from the latest <see cref="CalculateARMatrix"/> /
        /// <see cref="ARPoseEstimator.Estimate"/> result
        /// (<c>ARPoseEstimateResult.IsValid</c>). Does not run NDC checks itself.
        /// </summary>
        /// <returns><see langword="true"/> when inside the viewport; otherwise <see langword="false"/>.</returns>
        public virtual bool IsARGameObjectInARCameraViewport()
        {
            return _isARGameObjectInARCameraViewport;
        }

        /// <summary>
        /// Reset the imagePoints and objectPoints.
        /// </summary>
        public virtual void ResetImagePointsAndObjectPoints()
        {
            //Debug.Log("ResetImagePointsAndObjectPoints", this);

            _imagePoints = null;
            _objectPoints = null;

            _changedSolvePnPParameters = true;
        }
    }
}
