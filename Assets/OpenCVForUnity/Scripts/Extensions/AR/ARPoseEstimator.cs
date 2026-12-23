using System;
using System.Buffers;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.GeometryModule;
using static OpenCVForUnity.Extensions.OpenCVARUtils;

namespace OpenCVForUnity.Extensions.AR
{
    /// <summary>
    /// Engine-independent AR pose estimation pipeline (solvePnP, NDC viewport, pose filtering).
    /// Engine integration layers copy runtime settings into <see cref="ARPoseEstimateSettings"/> and apply
    /// the returned <see cref="PoseData"/> via <see cref="OpenCVARUtils.ConvertPoseDataToMat4"/> (or equivalent host transforms).
    /// </summary>
    public sealed class ARPoseEstimator : IDisposable
    {
        // Enums

        /// <summary>
        /// solvePnP flags mode (maps to <see cref="Calib3d"/> constants).
        /// </summary>
        public enum Calib3dSolvePnPFlagsMode
        {
            SOLVEPNP_ITERATIVE = Geometry.SOLVEPNP_ITERATIVE,
            SOLVEPNP_EPNP = Geometry.SOLVEPNP_EPNP,
            SOLVEPNP_P3P = Geometry.SOLVEPNP_P3P,
            SOLVEPNP_AP3P = Geometry.SOLVEPNP_AP3P,
            // SOLVEPNP_DLS = Geometry.SOLVEPNP_DLS,
            // SOLVEPNP_UPNP = Geometry.SOLVEPNP_UPNP,
            SOLVEPNP_IPPE = Geometry.SOLVEPNP_IPPE,
            SOLVEPNP_IPPE_SQUARE = Geometry.SOLVEPNP_IPPE_SQUARE,
            SOLVEPNP_SQPNP = Geometry.SOLVEPNP_SQPNP,
        }

        /// <summary>
        /// solvePnP refinement method.
        /// </summary>
        public enum SolvePnPRefinementMethod
        {
            None,
            solvePnPRefineLM,
            solvePnPRefineVVS,
        }

        // Nested types

        /// <summary>
        /// Valid NDC axis interval (min/max).
        /// </summary>
        public struct NdcAxisRange
        {
            /// <summary>Minimum NDC coordinate (inclusive).</summary>
            public double Min;
            /// <summary>Maximum NDC coordinate (inclusive).</summary>
            public double Max;
        }

        /// <summary>
        /// Per-frame pose estimation settings used by <see cref="ARPoseEstimator.Estimate"/>.
        /// </summary>
        public struct ARPoseEstimateSettings
        {
            /// <summary>solvePnP flags mode.</summary>
            public Calib3dSolvePnPFlagsMode SolvePnPFlagsMode;
            /// <summary>When true, uses <see cref="Calib3d.SOLVEPNP_ITERATIVE"/> after the first in-viewport frame.</summary>
            public bool UseSOLVEPNP_ITERATIVE;
            /// <summary>When true, runs solvePnPRansac before solvePnP.</summary>
            public bool UseSolvePnPRansac;
            /// <summary>RANSAC iteration count.</summary>
            public int IterationsCount;
            /// <summary>RANSAC reprojection error threshold (pixels).</summary>
            public float ReprojectionError;
            /// <summary>RANSAC confidence.</summary>
            public float Confidence;
            /// <summary>Post-solvePnP refinement method.</summary>
            public SolvePnPRefinementMethod RefinementMethod;
            /// <summary>Refinement is applied when RMS exceeds this threshold.</summary>
            public float SolvePnPRefinementRMSThreshold;
            /// <summary>When true, high RMS frames are treated as outside the viewport.</summary>
            public bool RejectPoseByReprojectionRms;
            /// <summary>RMS rejection threshold (pixels).</summary>
            public float RejectReprojectionRMSThreshold;
            /// <summary>Valid NDC X range.</summary>
            public NdcAxisRange NdcXRange;
            /// <summary>Valid NDC Y range.</summary>
            public NdcAxisRange NdcYRange;
            /// <summary>Valid NDC Z range.</summary>
            public NdcAxisRange NdcZRange;
            /// <summary>When true, holds the previous pose when position/rotation jumps exceed thresholds.</summary>
            public bool UseOutlierRejectionFilter;
            /// <summary>Outlier rejection position delta threshold (meters).</summary>
            public float OutlierRejectionMaxPositionDeltaMeters;
            /// <summary>Outlier rejection rotation delta threshold (degrees).</summary>
            public float OutlierRejectionMaxRotationDeltaDegrees;
            /// <summary>When true, applies low-pass filtering to pose.</summary>
            public bool UseLowPassFilter;
            /// <summary>Low-pass position threshold.</summary>
            public float PositionLowPassParam;
            /// <summary>Low-pass rotation threshold (degrees).</summary>
            public float RotationLowPassParam;
            /// <summary>When true, applies exponential smoothing to pose.</summary>
            public bool UseSmoothingFilter;
            /// <summary>Position smoothing factor.</summary>
            public float PositionSmoothingFactor;
            /// <summary>Rotation smoothing factor.</summary>
            public float RotationSmoothingFactor;

            /// <summary>
            /// Default settings for typical AR pose estimation.
            /// </summary>
            public static ARPoseEstimateSettings Default
            {
                get
                {
                    ARPoseEstimateSettings settings = default;
                    settings.SolvePnPFlagsMode = Calib3dSolvePnPFlagsMode.SOLVEPNP_ITERATIVE;
                    settings.UseSOLVEPNP_ITERATIVE = false;
                    settings.UseSolvePnPRansac = false;
                    settings.IterationsCount = 100;
                    settings.ReprojectionError = 8.0f;
                    settings.Confidence = 0.99f;
                    settings.RefinementMethod = SolvePnPRefinementMethod.None;
                    settings.SolvePnPRefinementRMSThreshold = 1.0f;
                    settings.RejectPoseByReprojectionRms = false;
                    settings.RejectReprojectionRMSThreshold = 5.0f;
                    settings.NdcXRange = new NdcAxisRange { Min = -1.0, Max = 1.0 };
                    settings.NdcYRange = new NdcAxisRange { Min = -1.0, Max = 1.0 };
                    settings.NdcZRange = new NdcAxisRange { Min = 0.0, Max = 1.0 };
                    settings.UseOutlierRejectionFilter = false;
                    settings.OutlierRejectionMaxPositionDeltaMeters = 0.35f;
                    settings.OutlierRejectionMaxRotationDeltaDegrees = 55f;
                    settings.UseLowPassFilter = false;
                    settings.PositionLowPassParam = 0.01f;
                    settings.RotationLowPassParam = 4f;
                    settings.UseSmoothingFilter = false;
                    settings.PositionSmoothingFactor = 0.5f;
                    settings.RotationSmoothingFactor = 0.5f;
                    return settings;
                }
            }
        }

        /// <summary>
        /// Result of a single <see cref="Estimate"/> call.
        /// </summary>
        public struct ARPoseEstimateResult
        {
            /// <summary>True when inside NDC range and not RMS-rejected.</summary>
            public bool IsValid;
            /// <summary>True when the translation projects inside the configured NDC ranges.</summary>
            public bool InNdcRange;
            /// <summary>True when rejected by the reprojection RMS gate.</summary>
            public bool RejectedByReprojectionRms;
            /// <summary>True when the frame was held due to outlier rejection.</summary>
            public bool HeldDueToOutlier;
            /// <summary>Filtered pose (previous pose when held).</summary>
            public PoseData Pose;
            /// <summary>Final reprojection RMS (pixels). Zero when estimation did not run.</summary>
            public double ReprojectionRms;
            /// <summary>RANSAC inlier count; -1 when RANSAC was not used.</summary>
            public int InlierCount;
        }

        // Private Fields

        private const double RAD2DEG = 180.0 / Math.PI;

        private readonly Mat _rvec;
        private readonly Mat _tvec;
        private ARPoseEstimateSettings _settings;
        private bool _isPreviouslyInViewport;
        private bool _isOldPoseDataInitialized;
        private PoseData _oldPoseData;
        private MatOfPoint2f _projectedPoints;
        private bool _disposed;

        // Constructors

        /// <summary>
        /// Creates an estimator with default settings and owned rvec/tvec buffers.
        /// </summary>
        public ARPoseEstimator()
            : this(ARPoseEstimateSettings.Default)
        {
        }

        /// <summary>
        /// Creates an estimator with the given settings and owned rvec/tvec buffers.
        /// </summary>
        /// <param name="settings">Initial estimation settings.</param>
        public ARPoseEstimator(in ARPoseEstimateSettings settings)
        {
            _rvec = new Mat(3, 1, CvType.CV_64FC1);
            _tvec = new Mat(3, 1, CvType.CV_64FC1);
            _settings = settings;
        }

        // Public Properties

        /// <summary>
        /// Gets or sets per-frame estimation settings.
        /// </summary>
        public ARPoseEstimateSettings Settings
        {
            get => _settings;
            set => _settings = value;
        }

        // Public Methods

        /// <summary>
        /// Estimates pose from 3D–2D correspondences using solvePnP and an NDC viewport gate.
        /// RANSAC, refinement, RMS rejection, outlier hold, and pose filters are applied when enabled in <see cref="Settings"/>.
        /// </summary>
        /// <param name="objectPoints">N×1 <c>CV_32FC3</c> (or equivalent) object points in OpenCV right-handed space.</param>
        /// <param name="imagePoints">N×1 <c>CV_32FC2</c> (or equivalent) image points.</param>
        /// <param name="camMatrix">3×3 camera intrinsic matrix.</param>
        /// <param name="distCoeffs">Distortion coefficients.</param>
        /// <param name="opencvCameraProjection">OpenCV camera-space projection matrix (<c>Mat4d</c>, Z flip included).</param>
        /// <returns>Estimation result for the current frame.</returns>
        public ARPoseEstimateResult Estimate(
            Mat objectPoints,
            Mat imagePoints,
            Mat camMatrix,
            Mat distCoeffs,
            in Mat4d opencvCameraProjection)
        {
            ThrowIfDisposed();

            ARPoseEstimateResult result = default;
            result.InlierCount = -1;

            if (!IsValidEstimateInput(objectPoints, imagePoints, camMatrix, distCoeffs, in _settings))
            {
                _isPreviouslyInViewport = false;
                return result;
            }

            MatOfPoint3f objectPoints3f = objectPoints as MatOfPoint3f;
            MatOfPoint2f imagePoints2f = imagePoints as MatOfPoint2f;
            MatOfDouble distCoeffsDouble = distCoeffs as MatOfDouble;
            bool disposeObjectPoints3f = objectPoints3f == null;
            bool disposeImagePoints2f = imagePoints2f == null;
            bool disposeDistCoeffsDouble = distCoeffsDouble == null;

            if (disposeObjectPoints3f)
            {
                objectPoints3f = new MatOfPoint3f(objectPoints);
            }

            if (disposeImagePoints2f)
            {
                imagePoints2f = new MatOfPoint2f(imagePoints);
            }

            if (disposeDistCoeffsDouble)
            {
                distCoeffsDouble = new MatOfDouble(distCoeffs);
            }

            try
            {
                result.RejectedByReprojectionRms = SolvePnPWithRansacAndRefinement(
                    objectPoints3f,
                    imagePoints2f,
                    camMatrix,
                    distCoeffsDouble,
                    _isPreviouslyInViewport,
                    out double reprojectionRms,
                    out int inlierCount);
                result.ReprojectionRms = reprojectionRms;
                result.InlierCount = inlierCount;
            }
            finally
            {
                if (disposeObjectPoints3f)
                {
                    objectPoints3f.Dispose();
                }

                if (disposeImagePoints2f)
                {
                    imagePoints2f.Dispose();
                }

                if (disposeDistCoeffsDouble)
                {
                    distCoeffsDouble.Dispose();
                }
            }

            result.InNdcRange = IsTranslationInNdcRange(_tvec, in opencvCameraProjection, in _settings);
            result.HeldDueToOutlier = false;
            result.IsValid = result.InNdcRange && !result.RejectedByReprojectionRms;

            if (result.IsValid)
            {
                PoseData poseData = ConvertRvecTvecToPoseData(_rvec, _tvec);

                if (!_isOldPoseDataInitialized)
                {
                    _oldPoseData = poseData;
                    _isOldPoseDataInitialized = true;
                }
                else if (_settings.UseOutlierRejectionFilter
                    && ShouldRejectPoseAsOutlier(in poseData, in _oldPoseData, in _settings))
                {
                    result.HeldDueToOutlier = true;
                }
                else
                {
                    if (_settings.UseLowPassFilter)
                    {
                        LowpassPoseData(
                            ref _oldPoseData,
                            ref poseData,
                            _settings.PositionLowPassParam,
                            _settings.RotationLowPassParam);
                    }

                    if (_settings.UseSmoothingFilter)
                    {
                        SmoothingFilterPoseData(
                            ref _oldPoseData,
                            ref poseData,
                            _settings.PositionSmoothingFactor,
                            _settings.RotationSmoothingFactor);
                    }

                    _oldPoseData = poseData;
                }

                result.Pose = _oldPoseData;
            }
            else
            {
                _isOldPoseDataInitialized = false;
            }

            _isPreviouslyInViewport = result.IsValid;
            return result;
        }

        /// <summary>
        /// Gets the owned rotation vector updated by <see cref="Estimate"/>.
        /// </summary>
        /// <returns>Owned <c>rvec</c> Mat; do not dispose.</returns>
        public Mat GetRvec()
        {
            ThrowIfDisposed();
            return _rvec;
        }

        /// <summary>
        /// Gets the owned translation vector updated by <see cref="Estimate"/>.
        /// </summary>
        /// <returns>Owned <c>tvec</c> Mat; do not dispose.</returns>
        public Mat GetTvec()
        {
            ThrowIfDisposed();
            return _tvec;
        }

        /// <summary>
        /// Validates correspondence count for the given solvePnP flags mode.
        /// </summary>
        /// <param name="objectPointCount">Number of 3D points.</param>
        /// <param name="imagePointCount">Number of 2D points.</param>
        /// <param name="solvePnPFlagsMode">solvePnP flags mode.</param>
        /// <returns>True when counts are valid for the mode.</returns>
        public static bool IsValidPointCountForSolvePnPFlag(
            int objectPointCount,
            int imagePointCount,
            Calib3dSolvePnPFlagsMode solvePnPFlagsMode)
        {
            if (objectPointCount != imagePointCount)
            {
                return false;
            }

            switch (solvePnPFlagsMode)
            {
                case Calib3dSolvePnPFlagsMode.SOLVEPNP_ITERATIVE:
                    return objectPointCount >= 6;

                case Calib3dSolvePnPFlagsMode.SOLVEPNP_EPNP:
                // case Calib3dSolvePnPFlagsMode.SOLVEPNP_UPNP:
                case Calib3dSolvePnPFlagsMode.SOLVEPNP_SQPNP:
                case Calib3dSolvePnPFlagsMode.SOLVEPNP_P3P:
                case Calib3dSolvePnPFlagsMode.SOLVEPNP_AP3P:
                    // case Calib3dSolvePnPFlagsMode.SOLVEPNP_DLS:
                    return objectPointCount >= 4;

                case Calib3dSolvePnPFlagsMode.SOLVEPNP_IPPE:
                case Calib3dSolvePnPFlagsMode.SOLVEPNP_IPPE_SQUARE:
                    return objectPointCount == 4;

                default:
                    return false;
            }
        }

        /// <summary>
        /// Validates correspondence count for the given refinement method.
        /// </summary>
        /// <param name="objectPointCount">Number of 3D points.</param>
        /// <param name="imagePointCount">Number of 2D points.</param>
        /// <param name="refinementMethod">Refinement method.</param>
        /// <returns>True when counts are valid for refinement.</returns>
        public static bool IsValidPointCountForRefinementMethod(
            int objectPointCount,
            int imagePointCount,
            SolvePnPRefinementMethod refinementMethod)
        {
            if (objectPointCount != imagePointCount)
            {
                return false;
            }

            switch (refinementMethod)
            {
                case SolvePnPRefinementMethod.solvePnPRefineLM:
                case SolvePnPRefinementMethod.solvePnPRefineVVS:
                    return objectPointCount >= 4;

                default:
                    return false;
            }
        }

        /// <summary>
        /// Determines whether a camera-space translation projects inside the configured NDC ranges.
        /// </summary>
        /// <param name="tvec">Translation vector (<c>CV_64F</c>, at least 3 elements).</param>
        /// <param name="projectionMatrix">OpenCV camera projection matrix.</param>
        /// <param name="settings">NDC range settings.</param>
        /// <returns>True when inside all NDC axis ranges.</returns>
        public static bool IsTranslationInNdcRange(
            Mat tvec,
            in Mat4d projectionMatrix,
            in ARPoseEstimateSettings settings)
        {
            tvec?.ThrowIfDisposed();
            if (tvec == null || tvec.empty() || tvec.total() * tvec.channels() < 3)
            {
                return false;
            }

            if (tvec.type() != CvType.CV_64FC(tvec.channels()))
            {
                return false;
            }

            ReadOnlySpan<double> tvecValues = tvec.AsSpan<double>().Slice(0, 3);
            if (double.IsNaN(tvecValues[0]) || double.IsNaN(tvecValues[1]) || double.IsNaN(tvecValues[2]))
            {
                return false;
            }

            TransformPoint(
                in projectionMatrix,
                tvecValues[0],
                tvecValues[1],
                tvecValues[2],
                out double clipX,
                out double clipY,
                out double clipZ,
                out double clipW);

            if (Math.Abs(clipW) < 1e-12)
            {
                return false;
            }

            double ndcX = clipX / clipW;
            double ndcY = clipY / clipW;
            double ndcZ = clipZ / clipW;

            return ndcX >= settings.NdcXRange.Min && ndcX <= settings.NdcXRange.Max
                && ndcY >= settings.NdcYRange.Min && ndcY <= settings.NdcYRange.Max
                && ndcZ >= settings.NdcZRange.Min && ndcZ <= settings.NdcZRange.Max;
        }

        /// <inheritdoc/>
        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _rvec?.Dispose();
            _tvec?.Dispose();
            _projectedPoints?.Dispose();
            _disposed = true;
        }

        // Private Methods

        private bool SolvePnPWithRansacAndRefinement(
            MatOfPoint3f objectPoints3f,
            MatOfPoint2f imagePoints2f,
            Mat camMatrix,
            MatOfDouble distCoeffs,
            bool isPreviouslyInViewport,
            out double reprojectionRms,
            out int inlierCount)
        {
            bool isFirstDetection = !isPreviouslyInViewport;
            bool useExtrinsicGuess = !isFirstDetection;

            int solvePnPFlags = (int)_settings.SolvePnPFlagsMode;
            if (!isFirstDetection && _settings.UseSOLVEPNP_ITERATIVE)
            {
                solvePnPFlags = Geometry.SOLVEPNP_ITERATIVE;
            }

            bool ransacSuccess = false;
            MatOfInt inliers = null;
            if (_settings.UseSolvePnPRansac)
            {
                inliers = new MatOfInt();
                ransacSuccess = Geometry.solvePnPRansac(
                    objectPoints3f,
                    imagePoints2f,
                    camMatrix,
                    distCoeffs,
                    _rvec,
                    _tvec,
                    false,
                    _settings.IterationsCount,
                    _settings.ReprojectionError,
                    _settings.Confidence,
                    inliers);
            }

            inlierCount = inliers != null ? (int)inliers.total() : -1;
            bool useInlierSubset = ransacSuccess
                && IsValidPointCountForSolvePnPFlag(
                    inlierCount,
                    inlierCount,
                    (Calib3dSolvePnPFlagsMode)solvePnPFlags);

            MatOfPoint3f workingObjectPoints = objectPoints3f;
            MatOfPoint2f workingImagePoints = imagePoints2f;
            MatOfPoint3f filteredObjectPoints = null;
            MatOfPoint2f filteredImagePoints = null;

            if (useInlierSubset)
            {
                filteredObjectPoints = FilterPointsByInliers(objectPoints3f, inliers, inlierCount);
                filteredImagePoints = FilterPointsByInliers(imagePoints2f, inliers, inlierCount);
                workingObjectPoints = filteredObjectPoints;
                workingImagePoints = filteredImagePoints;
            }

            try
            {
                Geometry.solvePnP(
                    workingObjectPoints,
                    workingImagePoints,
                    camMatrix,
                    distCoeffs,
                    _rvec,
                    _tvec,
                    useExtrinsicGuess,
                    solvePnPFlags);

                reprojectionRms = CalculateReprojectionErrorRms(
                    workingObjectPoints,
                    workingImagePoints,
                    camMatrix,
                    distCoeffs);

                if (_settings.RefinementMethod != SolvePnPRefinementMethod.None)
                {
                    int pointCount = (int)workingObjectPoints.total();
                    bool shouldRefine = reprojectionRms > _settings.SolvePnPRefinementRMSThreshold
                        && IsValidPointCountForRefinementMethod(
                            pointCount,
                            pointCount,
                            _settings.RefinementMethod);

                    if (shouldRefine)
                    {
                        ApplySolvePnPRefinement(
                            workingObjectPoints,
                            workingImagePoints,
                            camMatrix,
                            distCoeffs);
                        reprojectionRms = CalculateReprojectionErrorRms(
                            workingObjectPoints,
                            workingImagePoints,
                            camMatrix,
                            distCoeffs);
                    }
                }

                bool rejectedByReprojectionRms = _settings.RejectPoseByReprojectionRms
                    && reprojectionRms > _settings.RejectReprojectionRMSThreshold;
                return rejectedByReprojectionRms;
            }
            finally
            {
                inliers?.Dispose();
                filteredObjectPoints?.Dispose();
                filteredImagePoints?.Dispose();
            }
        }

        private void ApplySolvePnPRefinement(
            MatOfPoint3f objectPoints,
            MatOfPoint2f imagePoints,
            Mat camMatrix,
            MatOfDouble distCoeffs)
        {
            switch (_settings.RefinementMethod)
            {
                case SolvePnPRefinementMethod.solvePnPRefineLM:
                    Geometry.solvePnPRefineLM(objectPoints, imagePoints, camMatrix, distCoeffs, _rvec, _tvec);
                    break;

                case SolvePnPRefinementMethod.solvePnPRefineVVS:
                    Geometry.solvePnPRefineVVS(objectPoints, imagePoints, camMatrix, distCoeffs, _rvec, _tvec);
                    break;
            }
        }

        private double CalculateReprojectionErrorRms(
            MatOfPoint3f objectPoints,
            MatOfPoint2f imagePoints,
            Mat camMatrix,
            MatOfDouble distCoeffs)
        {
            if (_projectedPoints == null)
            {
                _projectedPoints = new MatOfPoint2f();
            }

            Geometry.projectPoints(objectPoints, _rvec, _tvec, camMatrix, distCoeffs, _projectedPoints);

            ReadOnlySpan<Vec2f> imageSpan = imagePoints.AsVec2fSpan();
            ReadOnlySpan<Vec2f> projectedSpan = _projectedPoints.AsVec2fSpan();
            int pointCount = imageSpan.Length;

            double totalError = 0.0;
            for (int i = 0; i < pointCount; i++)
            {
                double dx = imageSpan[i].Item1 - projectedSpan[i].Item1;
                double dy = imageSpan[i].Item2 - projectedSpan[i].Item2;
                totalError += dx * dx + dy * dy;
            }

            return Math.Sqrt(totalError / pointCount);
        }

        private static MatOfPoint3f FilterPointsByInliers(MatOfPoint3f source, MatOfInt inliers, int inlierCount)
        {
            ReadOnlySpan<Vec3f> sourceSpan = source.AsVec3fSpan();
            ReadOnlySpan<int> inlierSpan = inliers.AsSpan<int>();
            Vec3f[] filtered = ArrayPool<Vec3f>.Shared.Rent(inlierCount);

            try
            {
                for (int i = 0; i < inlierCount; i++)
                {
                    filtered[i] = sourceSpan[inlierSpan[i]];
                }

                return new MatOfPoint3f(filtered.AsSpan(0, inlierCount));
            }
            finally
            {
                ArrayPool<Vec3f>.Shared.Return(filtered);
            }
        }

        private static MatOfPoint2f FilterPointsByInliers(MatOfPoint2f source, MatOfInt inliers, int inlierCount)
        {
            ReadOnlySpan<Vec2f> sourceSpan = source.AsVec2fSpan();
            ReadOnlySpan<int> inlierSpan = inliers.AsSpan<int>();
            Vec2f[] filtered = ArrayPool<Vec2f>.Shared.Rent(inlierCount);

            try
            {
                for (int i = 0; i < inlierCount; i++)
                {
                    filtered[i] = sourceSpan[inlierSpan[i]];
                }

                return new MatOfPoint2f(filtered.AsSpan(0, inlierCount));
            }
            finally
            {
                ArrayPool<Vec2f>.Shared.Return(filtered);
            }
        }

        private static bool ShouldRejectPoseAsOutlier(
            in PoseData candidate,
            in PoseData lastAccepted,
            in ARPoseEstimateSettings settings)
        {
            double maxPosSq = (double)settings.OutlierRejectionMaxPositionDeltaMeters
                * settings.OutlierRejectionMaxPositionDeltaMeters;
            if (SqrDistance(in candidate.Translation, in lastAccepted.Translation) > maxPosSq)
            {
                return true;
            }

            return QuaternionAngleDegrees(in candidate.Rotation, in lastAccepted.Rotation)
                > settings.OutlierRejectionMaxRotationDeltaDegrees;
        }

        private static double SqrDistance(in Vec3d a, in Vec3d b)
        {
            double dx = a.Item1 - b.Item1;
            double dy = a.Item2 - b.Item2;
            double dz = a.Item3 - b.Item3;
            return dx * dx + dy * dy + dz * dz;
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

        private static double DotQuat(in Vec4d a, in Vec4d b)
        {
            return a.Item1 * b.Item1 + a.Item2 * b.Item2 + a.Item3 * b.Item3 + a.Item4 * b.Item4;
        }

        private static bool IsValidEstimateInput(
            Mat objectPoints,
            Mat imagePoints,
            Mat camMatrix,
            Mat distCoeffs,
            in ARPoseEstimateSettings settings)
        {
            if (objectPoints == null || objectPoints.empty())
            {
                return false;
            }

            if (imagePoints == null || imagePoints.empty())
            {
                return false;
            }

            if (camMatrix == null || camMatrix.empty())
            {
                return false;
            }

            if (distCoeffs == null)
            {
                return false;
            }

            int pointCount = GetCorrespondenceCount(objectPoints, imagePoints);
            return IsValidPointCountForSolvePnPFlag(
                pointCount,
                pointCount,
                settings.SolvePnPFlagsMode);
        }

        private static int GetCorrespondenceCount(Mat objectPoints, Mat imagePoints)
        {
            int objectCount = (int)objectPoints.total();
            int imageCount = (int)imagePoints.total();
            return objectCount == imageCount ? objectCount : 0;
        }

        private static void TransformPoint(
            in Mat4d matrix,
            double x,
            double y,
            double z,
            out double outX,
            out double outY,
            out double outZ,
            out double outW)
        {
            outX = matrix.M00 * x + matrix.M01 * y + matrix.M02 * z + matrix.M03;
            outY = matrix.M10 * x + matrix.M11 * y + matrix.M12 * z + matrix.M13;
            outZ = matrix.M20 * x + matrix.M21 * y + matrix.M22 * z + matrix.M23;
            outW = matrix.M30 * x + matrix.M31 * y + matrix.M32 * z + matrix.M33;
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(ARPoseEstimator));
            }
        }
    }
}
