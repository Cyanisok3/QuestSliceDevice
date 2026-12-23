#if !UNITY_WSA_10_0

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.DnnModule;

namespace OpenCVForUnity.Extensions.Worker.DnnModule.MediaPipe
{
    /// <summary>
    /// Shared MediaPipe HolisticLandmarker algorithm implementation for any <see cref="IDnnInferenceNet"/> backend. Reproduces the holistic landmarking graph logic of
    /// [MediaPipe](https://github.com/google-ai-edge/mediapipe) HolisticLandmarker
    /// on top of the OpenCV <see cref="Net"/> DNN module.
    /// </summary>
    public abstract partial class MediaPipeHolisticLandmarkerBase<TNet> : DnnInferenceWorkerBase
        where TNet : IDnnInferenceNet
    {
        /// <summary>
        /// Fixed number of <see cref="Mat"/> output slots returned by <see cref="RunCoreProcessing"/> /
        /// <see cref="Detect"/>.
        /// Disabled outputs are represented by empty <see cref="Mat"/> instances (<see cref="Mat.empty"/>),
        /// matching the empty-slot convention used by <see cref="MediaPipeFaceLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>"/>.
        /// </summary>
        /// <remarks>
        /// The public <see cref="Mat"/>[] aligns with upstream <c>holistic_landmarker_graph.cc</c> outward streams.
        /// For each stream type, normalized / world data are folded into a <b>single packed row</b>, matching
        /// <see cref="MediaPipePoseLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.PoseLandmarkerEstimationData"/> /
        /// <see cref="MediaPipeHandLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.HandLandmarkerEstimationData"/> where applicable.
        /// <list type="table">
        /// <listheader><term>Index</term><description>Contents</description></listheader>
        /// <item><term>0</term><description><c>POSE_LANDMARKS</c> (one row of <see cref="MediaPipePoseLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.PoseLandmarkerEstimationData"/>)</description></item>
        /// <item><term>1</term><description><c>LEFT_HAND_LANDMARKS</c> (one row of <see cref="MediaPipeHandLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.HandLandmarkerEstimationData"/>)</description></item>
        /// <item><term>2</term><description><c>RIGHT_HAND_LANDMARKS</c> (one row of <see cref="MediaPipeHandLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.HandLandmarkerEstimationData"/>)</description></item>
        /// <item><term>3</term><description><c>FACE_LANDMARKS</c> (one row of <see cref="MediaPipeFaceLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.FaceLandmarkerEstimationData"/>)</description></item>
        /// <item><term>4</term><description><c>POSE_SEGMENTATION_MASK</c>. When enabled, this slot is a <see cref="Mat.rowRange"/> view over the internal packing buffer (valid until the next <see cref="Execute"/>, per <see cref="OpenCVForUnity.Extensions.Worker.ProcessingWorkerBase"/> contract). See <see cref="BuildHolisticPackedOutputs"/> remarks.</description></item>
        /// <item><term>5</term><description><c>FACE_BLENDSHAPES</c> (one row with the same column count as <see cref="MediaPipeFaceLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.FaceBlendshapeEstimationData"/>)</description></item>
        /// </list>
        /// </remarks>
        // Constants
        private const int HOLISTIC_PACKED_OUTPUT_SLOT_COUNT = 6;

        // Enums
        /// <summary>
        /// Execution modes compatible with the
        /// [MediaPipe](https://github.com/google-ai-edge/mediapipe) HolisticLandmarker task.
        /// This enum corresponds to the task running mode that switches between
        /// per-image processing and stateful video processing.
        /// </summary>
        public enum MediaPipeHolisticRunningMode : byte
        {
            /// <summary>
            /// IMAGE mode.
            /// Runs holistic landmarking for each input image without
            /// reusing loopback tracking state from previous frames.
            /// </summary>
            IMAGE = 0,

            /// <summary>
            /// VIDEO mode.
            /// Assumes a frame sequence and reuses holistic tracking state from the previous
            /// frame so detector work can be skipped on frames where tracking remains valid.
            /// </summary>
            VIDEO = 1,
        }

        /// <summary>
        /// Equivalent to upstream [MediaPipe](https://github.com/google-ai-edge/mediapipe)
        /// <c>HolisticPoseTrackingRequest</c>, which <c>holistic_landmarker_graph.cc</c> passes to
        /// <c>TrackHolisticPose</c>.
        /// </summary>
        /// <remarks>
        /// <see cref="NeedLandmarks"/> becomes true whenever any of the corresponding outputs is enabled,
        /// because pose 2D landmarks are still required internally even for hand-only or face-only requests.
        /// </remarks>
        protected readonly struct HolisticPoseTrackingRequest
        {
            /// <summary>Whether pose normalized landmarks are required by the internal pipeline.</summary>
            public bool NeedLandmarks { get; }

            /// <summary>Whether the pose-world or hand-world path is required.</summary>
            public bool NeedWorldLandmarks { get; }

            /// <summary>Whether the pose segmentation mask is required.</summary>
            public bool NeedSegmentationMask { get; }

            /// <summary>
            /// Builds the request from output flags using the same conditions as upstream
            /// [MediaPipe](https://github.com/google-ai-edge/mediapipe).
            /// </summary>
            public static HolisticPoseTrackingRequest FromOutputFlags(
                bool outputPoseLandmarks,
                bool outputPoseWorldLandmarks,
                bool outputLeftHandLandmarks,
                bool outputRightHandLandmarks,
                bool outputLeftHandWorldLandmarks,
                bool outputRightHandWorldLandmarks,
                bool outputPoseSegmentationMasks,
                bool outputFaceLandmarks,
                bool outputFaceBlendshapes)
            {
                bool anyHand = outputLeftHandLandmarks || outputRightHandLandmarks
                    || outputLeftHandWorldLandmarks || outputRightHandWorldLandmarks;
                bool anyFace = outputFaceLandmarks || outputFaceBlendshapes;

                bool needLandmarks = outputPoseLandmarks || anyHand || anyFace;
                // Upstream holistic_landmarker_graph.cc sets pose_request.world_landmarks = hands_requested,
                // so POSE_WORLD is still required even for hand 2D-only output.
                bool needWorld = outputPoseWorldLandmarks
                    || outputLeftHandWorldLandmarks
                    || outputRightHandWorldLandmarks
                    || anyHand;
                bool needSeg = outputPoseSegmentationMasks;

                return new HolisticPoseTrackingRequest(needLandmarks, needWorld, needSeg);
            }

            private HolisticPoseTrackingRequest(bool needLandmarks, bool needWorldLandmarks, bool needSegmentationMask)
            {
                NeedLandmarks = needLandmarks;
                NeedWorldLandmarks = needWorldLandmarks;
                NeedSegmentationMask = needSegmentationMask;
            }
        }

        /// <summary>Per-hand result from <c>TrackHolisticHand</c> before <see cref="BuildHolisticPackedOutputs"/>.</summary>
        protected struct HolisticHandTrackFrameResult
        {
            public bool HandPresence;
            /// <summary>The 21 points corresponding to upstream [MediaPipe](https://github.com/google-ai-edge/mediapipe) <c>NormalizedLandmark</c>, with the same meaning as <see cref="MediaPipeHandLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.HandLandmarkerEstimationData.NormLandmarks"/>.</summary>
            public OpenCVForUnity.Extensions.Vec3f[] NormLandmarks;
            public OpenCVForUnity.Extensions.Vec3f[] WorldLandmarks;
            public float Handedness;
            public float PresenceConfidence;
        }

        /// <summary>Per-frame result from <c>TrackHolisticFace</c> before <see cref="BuildHolisticPackedOutputs"/>.</summary>
        protected struct HolisticFaceTrackFrameResult
        {
            public bool FacePresence;
            public float FacePresenceScore;
            public OpenCVForUnity.Extensions.Vec3f[] NormLandmarks478;
            /// <summary><c>null</c> when the single-face detection path is not reached; otherwise corresponds to the upstream [MediaPipe](https://github.com/google-ai-edge/mediapipe) <c>FACE_BLENDSHAPES</c> stream and may be produced by holistic face tracking independently of <c>FacePresence</c>.</summary>
            public float[] BlendshapeCoefficients52;
        }

        /// <summary>
        /// One-frame inference result from <see cref="HolisticLandmarkerGraph"/> before <see cref="PackResultsToMats"/>.
        /// This is analogous to <see cref="MediaPipePoseLandmarkerBase{OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet}"/>'s <c>List&lt;PoseResult&gt;</c>.
        /// </summary>
        /// <remarks>
        /// <see cref="Pose"/>'s <see cref="HolisticPoseTrackFrameResult.SegmentationMaskFull"/> remains intermediate-owned until it is passed to <see cref="BuildHolisticPackedOutputs"/>; after packing it is released or reused according to the worker's internal policy. See <see cref="HolisticPoseTrackFrameResult"/> remarks for details.
        /// </remarks>
        protected readonly struct HolisticLandmarkerFrameResult
        {
            public HolisticPoseTrackFrameResult Pose { get; }
            public HolisticHandTrackFrameResult LeftHand { get; }
            public HolisticHandTrackFrameResult RightHand { get; }
            public HolisticFaceTrackFrameResult Face { get; }

            public HolisticLandmarkerFrameResult(
                HolisticPoseTrackFrameResult pose,
                HolisticHandTrackFrameResult leftHand,
                HolisticHandTrackFrameResult rightHand,
                HolisticFaceTrackFrameResult face)
            {
                Pose = pose;
                LeftHand = leftHand;
                RightHand = rightHand;
                Face = face;
            }
        }

        private MediaPipeHolisticRunningMode _runningMode;

        private bool _outputPoseLandmarks;
        private bool _outputPoseWorldLandmarks;
        private bool _outputLeftHandLandmarks;
        private bool _outputRightHandLandmarks;
        private bool _outputLeftHandWorldLandmarks;
        private bool _outputRightHandWorldLandmarks;
        private bool _outputPoseSegmentationMasks;
        private bool _outputFaceLandmarks;
        private bool _outputFaceBlendshapes;

        private float _minFaceDetectionConfidence;
        private float _minFaceSuppressionThreshold;
        private float _minFacePresenceConfidence;
        private float _minHandLandmarksConfidence;
        private float _minPoseDetectionConfidence;
        private float _minPoseSuppressionThreshold;
        private float _minPosePresenceConfidence;

        private HolisticPoseTrackingRequest _poseTrackingRequest;

        protected TNet _poseDetectorNet;
        protected TNet _poseLandmarksNet;
        /// <summary>Hand-landmark network. <c>null</c> when all hand outputs are disabled.</summary>
        protected TNet _handLandmarksNet;
        /// <summary>Hand ROI refinement network. <c>null</c> when all hand outputs are disabled.</summary>
        protected TNet _handRoiRefinementNet;
        /// <summary>Face detector network. <c>null</c> when all face-related outputs are disabled.</summary>
        protected TNet _faceDetectorNet;
        /// <summary>Face landmark network. <c>null</c> when all face-related outputs are disabled.</summary>
        protected TNet _faceLandmarksNet;
        protected TNet _faceBlendshapesNet; // Null when outputFaceBlendshapes is false.

        /// <summary>Cached <c>Forward</c> output layer names for hand landmark inference, avoiding per-frame <c>GetUnconnectedOutLayersNames</c>. <c>null</c> when the hand model is not loaded.</summary>
        protected List<string> _handLandmarksNetOutLayerNames;

        /// <summary>Cached <c>forward</c> output layer names for the hand ROI refinement model. <c>null</c> when not loaded.</summary>
        protected List<string> _handRoiRefinementNetOutLayerNames;

        /// <summary>Cached <c>forward</c> output layer names for the Holistic face-detector path, matching <see cref="MediaPipeFaceLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>"/>. <c>null</c> when not loaded.</summary>
        protected List<string> _hfFaceDetectorOutLayerNames;

        /// <summary>Cached <c>forward</c> output layer names for the Holistic face-landmarks path. <c>null</c> when not loaded.</summary>
        protected List<string> _hfFaceLandmarksNetOutLayerNames;

        /// <summary>Cached <c>forward</c> output layer names for the Holistic face-blendshapes path. <c>null</c> when disabled.</summary>
        protected List<string> _hfFaceBlendshapesNetOutLayerNames;

        /// <summary>Public slot 0: one packed row of <c>POSE_LANDMARKS</c> (same role as <see cref="MediaPipePoseLandmarkerBase{OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet}._outputBuffer"/>).</summary>
        private Mat _holisticPackBufferPose;

        /// <summary>Public slot 1: one row of left-hand <see cref="MediaPipeHandLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.HandLandmarkerEstimationData"/>.</summary>
        private Mat _holisticPackBufferLeftHand;

        /// <summary>Public slot 2: one row of right-hand <see cref="MediaPipeHandLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.HandLandmarkerEstimationData"/>.</summary>
        private Mat _holisticPackBufferRightHand;

        /// <summary>Public slot 3: one row of face landmarks.</summary>
        private Mat _holisticPackBufferFaceLandmarks;

        /// <summary>Public slot 5: one row of blendshape coefficients.</summary>
        private Mat _holisticPackBufferFaceBlendshapes;

        /// <summary>Public slot 4: full-frame pose segmentation. Like <see cref="MediaPipePoseLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>._segmentationStackOutput"/>, the packed slot is a <see cref="Mat.rowRange"/> view over this buffer.</summary>
        private Mat _holisticPackBufferSegmentation;

        /// <summary>
        /// Reusable intermediate <see cref="Mat"/> buffers for pose-segmentation visualization.
        /// Non-null only when <c>output_pose_segmentation_masks</c> is enabled and passed to
        /// <see cref="MediaPipePoseLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.VisualizePackedPoseOutputs"/>.
        /// </summary>
        private MediaPipePoseLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.PoseSegmentationVisualizationBuffers _poseSegmentationVisualizationBuffers;

#if UNITY_6000_5_OR_NEWER
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
        private static readonly OpenCVForUnity.Extensions.Vec3f[] HOLISTIC_PACKED_OUTPUT_ZERO_VEC_3_F_33 =
            new OpenCVForUnity.Extensions.Vec3f[MediaPipePoseLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.PoseLandmarkerEstimationData.LANDMARK_VEC5F_COUNT];
#if UNITY_6000_5_OR_NEWER
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
        private static readonly OpenCVForUnity.Extensions.Vec3f[] HOLISTIC_PACKED_OUTPUT_ZERO_VEC_3_F_21 =
            new OpenCVForUnity.Extensions.Vec3f[MediaPipeHandLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.HandLandmarkerEstimationData.LANDMARK_VEC3F_COUNT];

        // Public Methods
        /// <summary>
        /// Clears inter-frame tracking state held between frames.
        /// </summary>
        /// <remarks>
        /// Resets pose ROI loopback, hand/face landmark loopback, segmentation-smoothing loopback,
        /// and landmark smoothing filters. Safe to call in any running mode when the input source,
        /// resolution, or layout changes and prior tracking must not influence the next inference.
        /// The worker also clears this state automatically when the input <see cref="Mat"/> width or
        /// height changes between successive inferences.
        /// </remarks>
        public virtual void ResetTrackingState()
        {
            ThrowIfDisposed();
            ClearHolisticTrackingLoopbackState();
            _holisticTrackingImageWidth = 0;
            _holisticTrackingImageHeight = 0;
        }

        /// <summary>
        /// High-level inference API equivalent to the synchronous detect entry points of
        /// [MediaPipe](https://github.com/google-ai-edge/mediapipe) HolisticLandmarker.
        /// Returns a packed output array whose slots correspond to the public holistic result streams.
        /// </summary>
        /// <param name="image">
        /// Input image in BGR 3-channel format.
        /// Corresponds to the input image consumed by the
        /// [MediaPipe](https://github.com/google-ai-edge/mediapipe) holistic landmarker graph.
        /// </param>
        /// <param name="useCopyOutput">
        /// If true, returns a copied output matrix.
        /// If false, returns a view backed by the worker's reusable output buffer.
        /// </param>
        /// <returns>
        /// Fixed-length array of <see cref="HOLISTIC_PACKED_OUTPUT_SLOT_COUNT"/> entries following the public holistic contract.
        /// Filled slots are either one packed <c>CV_32FC1</c> row or a 2D <see cref="Mat"/> for segmentation.
        /// Slot 0: <see cref="MediaPipePoseLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.PoseLandmarkerEstimationData"/>.
        /// Slots 1 and 2: left/right <see cref="MediaPipeHandLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.HandLandmarkerEstimationData"/>.
        /// Slot 3: <see cref="MediaPipeFaceLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.FaceLandmarkerEstimationData"/>.
        /// Slot 4: full-resolution pose segmentation mask.
        /// Slot 5: one row of 52 coefficients equivalent to <see cref="MediaPipeFaceLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.FaceBlendshapeEstimationData"/>.
        /// Disabled slots are empty <see cref="Mat"/> instances.
        /// </returns>
        public Mat[] Detect(Mat image, bool useCopyOutput = false)
        {
            image?.ThrowIfDisposed();
            if (image == null)
            {
                throw new ArgumentNullException(nameof(image));
            }

            if (image.channels() != 3)
            {
                throw new ArgumentException("The input image must be a 3-channel BGR image.");
            }

            Execute(image);
            return BuildDetectReturnArray(useCopyOutput);
        }

        /// <summary>
        /// Asynchronous inference API equivalent to the async detect entry points of
        /// [MediaPipe](https://github.com/google-ai-edge/mediapipe) HolisticLandmarker.
        /// The effective behavior still depends on the configured <c>runningMode</c>.
        /// </summary>
        /// <param name="image">
        /// Input image in BGR 3-channel format.
        /// Corresponds to the input image consumed by the
        /// [MediaPipe](https://github.com/google-ai-edge/mediapipe) holistic landmarker graph.
        /// </param>
        /// <param name="cancellationToken">
        /// Cancellation token for the C# async operation.
        /// </param>
        /// <returns>
        /// Same slot contract as <see cref="Detect(Mat, bool)"/>; returns only copied <see cref="Mat"/> instances.
        /// </returns>
        /// <remarks>
        /// For the OpenCV Dnn module, inference is scheduled on a background thread when thread-pool scheduling is available.
        /// Web builds cannot use thread pools; only then does the OpenCV Dnn path run synchronously on the caller thread.
        /// </remarks>
        public async Task<Mat[]> DetectAsync(Mat image, CancellationToken cancellationToken = default)
        {
            image?.ThrowIfDisposed();
            if (image == null)
            {
                throw new ArgumentNullException(nameof(image));
            }

            if (image.channels() != 3)
            {
                throw new ArgumentException("The input image must be a 3-channel BGR image.");
            }

            await ExecuteAsync(new[] { image }, cancellationToken);
            return BuildDetectReturnArray(useCopyOutput: true);
        }

        /// <summary>
        /// Asynchronous inference; returns copied <see cref="Mat"/> instances (same layout as <see cref="Detect(Mat, bool)"/> with copy).
        /// </summary>
        /// <remarks>
        /// <c>@deprecated</c> Use <see cref="DetectAsync(Mat, CancellationToken)"/>.
        /// </remarks>
        [Obsolete("Use DetectAsync(). DetectTaskAsync() is obsolete.")]
        public Task<Mat[]> DetectTaskAsync(Mat image, CancellationToken cancellationToken = default) =>
            DetectAsync(image, cancellationToken);

        /// <summary>
        /// Draws holistic landmarks from a <see cref="Mat"/> array whose layout matches
        /// <see cref="Detect(Mat, bool)"/>.
        /// The array is interpreted using the public holistic slot order and drawn in
        /// pose -> hands -> face order.
        /// </summary>
        /// <param name="image">Destination image.</param>
        /// <param name="results">
        /// Array of output matrices.
        /// Slot 0: pose (<see cref="MediaPipePoseLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.PoseLandmarkerEstimationData"/>);
        /// slots 1 and 2: left/right hand (<see cref="MediaPipeHandLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.HandLandmarkerEstimationData"/>);
        /// slot 3: face; slot 4: pose segmentation; slot 5: face blendshape coefficients.
        /// Empty slots are skipped.
        /// </param>
        /// <param name="printResult">If true, prints decoded results to the console.</param>
        /// <param name="isRGB">If true, treats <paramref name="image"/> as RGB instead of BGR.</param>
        public void Visualize(Mat image, Mat[] results, bool printResult = false, bool isRGB = false)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            if (results == null || results.Length == 0)
            {
                return;
            }

            int n = results.Length;

            Mat poseMain = n > 0 ? results[0] : null;
            if (poseMain != null && !poseMain.empty() && poseMain.rows() > 0)
            {
                Mat seg = (n > 4 && results[4] != null && !results[4].empty()) ? results[4] : null;
                Mat[] posePack = seg != null
                    ? new[] { poseMain, seg }
                    : new[] { poseMain };
                MediaPipePoseLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.VisualizePackedPoseOutputs(image, posePack, printResult, isRGB, _poseSegmentationVisualizationBuffers);
            }

            if (n > 1 && results[1] != null && !results[1].empty())
            {
                MediaPipeHandLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.VisualizePackedHandOutputMat(image, results[1], printResult, isRGB);
            }

            if (n > 2 && results[2] != null && !results[2].empty())
            {
                MediaPipeHandLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.VisualizePackedHandOutputMat(image, results[2], printResult, isRGB);
            }

            if (n > 3 && results[3] != null && !results[3].empty())
            {
                Mat blend = (n > 5 && results[5] != null && !results[5].empty()) ? results[5] : null;
                Mat[] facePack = blend != null
                    ? new[] { results[3], blend }
                    : new[] { results[3] };
                MediaPipeFaceLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.VisualizePackedFaceOutputs(image, facePack, printResult, isRGB);
            }
        }

        /// <summary>
        /// Visualizes the packed holistic output returned by <see cref="Detect(Mat, bool)"/>.
        /// The matrix is interpreted as slot 0 of the public holistic packed output layout.
        /// </summary>
        /// <param name="image">Destination image for visualization.</param>
        /// <param name="results">
        /// Packed result matrix corresponding to slot 0 of the holistic output array.
        /// This matrix stores the public packed representation of the
        /// [MediaPipe](https://github.com/google-ai-edge/mediapipe) pose landmark output.
        /// </param>
        /// <param name="printResult">If true, prints the decoded result to the console.</param>
        /// <param name="isRGB">If true, treats <paramref name="image"/> as RGB instead of BGR.</param>
        public override void Visualize(Mat image, Mat results, bool printResult = false, bool isRGB = false)
        {
            Visualize(image, results == null ? null : new[] { results }, printResult, isRGB);
        }

        private Mat[] BuildDetectReturnArray(bool useCopyOutput)
        {
            int n = HOLISTIC_PACKED_OUTPUT_SLOT_COUNT;
            var arr = new Mat[n];
            for (int i = 0; i < n; i++)
            {
                arr[i] = useCopyOutput ? CopyOutput(i) : PeekOutput(i);
            }

            return arr;
        }

        // Protected Methods
        /// <summary>
        /// Initializes a new instance of the <see cref="MediaPipeHolisticLandmarkerBase{TNet}"/> class.
        /// </summary>
        /// <param name="dnnBackend">OpenCV DNN backend constant.</param>
        /// <param name="dnnTarget">OpenCV DNN target constant.</param>
        /// <param name="dnnEngine">OpenCV <c>ENGINE_*</c> constant used when loading the model (default: <c>ENGINE_AUTO</c>).</param>
        protected MediaPipeHolisticLandmarkerBase(int dnnBackend, int dnnTarget, int dnnEngine = Dnn.ENGINE_AUTO)
            : base(dnnBackend, dnnTarget, dnnEngine)
        {
        }

        /// <summary>
        /// Initializes shared MediaPipe HolisticLandmarker state after inference networks have been constructed by a derived type.
        /// </summary>
        protected void InitializeHolisticLandmarkerCore(
            TNet poseDetectorNet,
            TNet poseLandmarksNet,
            TNet handLandmarksNet,
            TNet handRoiRefinementNet,
            TNet faceDetectorNet,
            TNet faceLandmarksNet,
            TNet faceBlendshapesNet,
            List<string> handLandmarksNetOutLayerNames,
            List<string> handRoiRefinementNetOutLayerNames,
            List<string> hfFaceDetectorOutLayerNames,
            List<string> hfFaceLandmarksNetOutLayerNames,
            List<string> hfFaceBlendshapesNetOutLayerNames,
            MediaPipeHolisticRunningMode runningMode,
            bool outputPoseSegmentationMasks,
            bool outputFaceBlendshapes,
            float minFaceDetectionConfidence,
            float minFaceSuppressionThreshold,
            float minFacePresenceConfidence,
            float minHandLandmarksConfidence,
            float minPoseDetectionConfidence,
            float minPoseSuppressionThreshold,
            float minPosePresenceConfidence)
        {
            if (poseDetectorNet == null)
            {
                throw new ArgumentNullException(nameof(poseDetectorNet));
            }
            if (poseLandmarksNet == null)
            {
                throw new ArgumentNullException(nameof(poseLandmarksNet));
            }

            bool handsNeeded = handLandmarksNet != null && handRoiRefinementNet != null;
            bool faceNeeded = faceDetectorNet != null && faceLandmarksNet != null;
            bool blendshapesNeeded = outputFaceBlendshapes && faceNeeded && faceBlendshapesNet != null;

            _runningMode = runningMode;

            _outputPoseLandmarks = true;
            _outputPoseWorldLandmarks = true;
            _outputLeftHandLandmarks = handsNeeded;
            _outputRightHandLandmarks = handsNeeded;
            _outputLeftHandWorldLandmarks = handsNeeded;
            _outputRightHandWorldLandmarks = handsNeeded;
            _outputPoseSegmentationMasks = outputPoseSegmentationMasks;
            _outputFaceLandmarks = faceNeeded;
            _outputFaceBlendshapes = blendshapesNeeded;

            _minFaceDetectionConfidence = Math.Clamp(minFaceDetectionConfidence, 0f, 1f);
            _minFaceSuppressionThreshold = Math.Clamp(minFaceSuppressionThreshold, 0f, 1f);
            _minFacePresenceConfidence = Math.Clamp(minFacePresenceConfidence, 0f, 1f);
            _minHandLandmarksConfidence = Math.Clamp(minHandLandmarksConfidence, 0f, 1f);
            _minPoseDetectionConfidence = Math.Clamp(minPoseDetectionConfidence, 0f, 1f);
            _minPoseSuppressionThreshold = Math.Clamp(minPoseSuppressionThreshold, 0f, 1f);
            _minPosePresenceConfidence = Math.Clamp(minPosePresenceConfidence, 0f, 1f);

            _poseTrackingRequest = HolisticPoseTrackingRequest.FromOutputFlags(
                _outputPoseLandmarks,
                _outputPoseWorldLandmarks,
                _outputLeftHandLandmarks,
                _outputRightHandLandmarks,
                _outputLeftHandWorldLandmarks,
                _outputRightHandWorldLandmarks,
                _outputPoseSegmentationMasks,
                _outputFaceLandmarks,
                _outputFaceBlendshapes);

            _poseSegmentationVisualizationBuffers = outputPoseSegmentationMasks
                ? new MediaPipePoseLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.PoseSegmentationVisualizationBuffers()
                : null;

            _poseDetectorNet = poseDetectorNet;
            _poseLandmarksNet = poseLandmarksNet;
            _handLandmarksNet = handLandmarksNet;
            _handRoiRefinementNet = handRoiRefinementNet;
            _handLandmarksNetOutLayerNames = handLandmarksNetOutLayerNames;
            _handRoiRefinementNetOutLayerNames = handRoiRefinementNetOutLayerNames;
            _faceDetectorNet = faceDetectorNet;
            _faceLandmarksNet = faceLandmarksNet;
            _hfFaceDetectorOutLayerNames = hfFaceDetectorOutLayerNames;
            _hfFaceLandmarksNetOutLayerNames = hfFaceLandmarksNetOutLayerNames;
            _faceBlendshapesNet = faceBlendshapesNet;
            _hfFaceBlendshapesNetOutLayerNames = hfFaceBlendshapesNetOutLayerNames;
        }
        /// <summary>
        /// Validates <paramref name="inputs"/> and returns the single BGR image at index 0.
        /// </summary>
        /// <param name="inputs">Input array containing a single BGR image Mat at index 0.</param>
        /// <returns>The validated BGR image Mat.</returns>
        protected static Mat GetValidatedSingleBgrInput(Mat[] inputs)
        {
            if (inputs == null || inputs.Length != 1 || inputs[0] == null)
            {
                throw new ArgumentException("HolisticLandmarker accepts only one input image at index 0.", nameof(inputs));
            }

            Mat image = inputs[0];
            image.ThrowIfDisposed();
            if (image.channels() != 3)
            {
                throw new ArgumentException("The input image must be a 3-channel BGR image.");
            }

            return image;
        }

        /// <inheritdoc cref="OpenCVForUnity.Extensions.Worker.ProcessingWorkerBase"/>
        protected override Mat[] RunCoreProcessing(Mat[] inputs)
        {
            Mat image = GetValidatedSingleBgrInput(inputs);

            HolisticLandmarkerFrameResult frame = _runningMode == MediaPipeHolisticRunningMode.IMAGE
                ? DetectPipeline(image)
                : DetectForVideoPipeline(image);

            return PackResultsToMats(frame, image);
        }

        /// <inheritdoc cref="OpenCVForUnity.Extensions.Worker.ProcessingWorkerBase"/>
        protected override async Task<Mat[]> RunCoreProcessingAsync(Mat[] inputs, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
#if UNITY_WEBGL && !UNITY_EDITOR
            return await Task.FromResult(RunCoreProcessing(inputs));
#else
            return await Task.Run(() =>
            {
                cancellationToken.ThrowIfCancellationRequested();
                return RunCoreProcessing(inputs);
            }, cancellationToken);
#endif
        }

        /// <summary>
        /// Runs the async inference graph path via <see cref="ProcessImageDataAsync"/> / <see cref="ProcessVideoDataAsync"/>.
        /// Intended for derived types that override asynchronous inference subgraph hooks.
        /// </summary>
        protected async Task<Mat[]> RunAsyncGraphCoreProcessingAsync(Mat[] inputs, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Mat image = GetValidatedSingleBgrInput(inputs);

            HolisticLandmarkerFrameResult frame = _runningMode == MediaPipeHolisticRunningMode.IMAGE
                ? await ProcessImageDataAsync(image, cancellationToken)
                : await ProcessVideoDataAsync(image, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            return PackResultsToMats(frame, image);
        }

        /// <summary>
        /// Private IMAGE-mode entry point, corresponding to <c>HolisticLandmarker::Detect</c> and called
        /// from <see cref="RunCoreProcessing"/>.
        /// </summary>
        private HolisticLandmarkerFrameResult DetectPipeline(Mat image)
        {
            return ProcessImageData(image);
        }

        /// <summary>
        /// Private VIDEO-mode entry point, corresponding to <c>HolisticLandmarker::DetectForVideo</c>.
        /// </summary>
        private HolisticLandmarkerFrameResult DetectForVideoPipeline(Mat image)
        {
            return ProcessVideoData(image);
        }

        /// <summary>
        /// IMAGE-mode pipeline entry point corresponding to the Task API <c>ProcessImageData</c> path
        /// and to <c>HolisticLandmarkerGraph</c>.
        /// As in upstream <c>BaseVisionTaskApi::ProcessImageData</c>, internal loopback state is not
        /// automatically cleared between calls.
        /// </summary>
        private HolisticLandmarkerFrameResult ProcessImageData(Mat image)
        {
            return HolisticLandmarkerGraph(image);
        }

        /// <summary>
        /// VIDEO-mode pipeline entry point corresponding to the Task API <c>ProcessVideoData</c> path.
        /// </summary>
        private HolisticLandmarkerFrameResult ProcessVideoData(Mat image)
        {
            return HolisticLandmarkerGraph(image);
        }

        /// <summary>
        /// Asynchronous variant of <see cref="ProcessImageData"/> (via <see cref="HolisticLandmarkerGraphAsync"/>).
        /// </summary>
        protected virtual async Task<HolisticLandmarkerFrameResult> ProcessImageDataAsync(Mat image, CancellationToken cancellationToken)
        {
            return await HolisticLandmarkerGraphAsync(image, cancellationToken);
        }

        /// <summary>
        /// Asynchronous variant of <see cref="ProcessVideoData"/>. The current implementation calls the same <see cref="HolisticLandmarkerGraphAsync"/> as IMAGE.
        /// </summary>
        protected virtual async Task<HolisticLandmarkerFrameResult> ProcessVideoDataAsync(Mat image, CancellationToken cancellationToken)
        {
            return await HolisticLandmarkerGraphAsync(image, cancellationToken);
        }

        /// <summary>
        /// Packs inference results into <see cref="HOLISTIC_PACKED_OUTPUT_SLOT_COUNT"/> <see cref="Mat"/> slots.
        /// Equivalent to <see cref="MediaPipePoseLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.PackResultsToMats"/>.
        /// </summary>
        /// <remarks>
        /// Shared packing buffers (<c>_holisticPackBuffer*</c>) are synchronized inside
        /// <see cref="BuildHolisticPackedOutputs"/> via <c>lock (_lockObject)</c>.
        /// </remarks>
        /// <param name="frame">Return value from <see cref="DetectPipeline"/> or <see cref="DetectForVideoPipeline"/>.</param>
        /// <param name="image">Input image, kept for API consistency. It is currently unused during packing.</param>
        private Mat[] PackResultsToMats(HolisticLandmarkerFrameResult frame, Mat image)
        {
            return BuildHolisticPackedOutputs(frame.Pose, frame.LeftHand, frame.RightHand, frame.Face);
        }

        /// <summary>
        /// Packs one frame of Holistic results into <see cref="HOLISTIC_PACKED_OUTPUT_SLOT_COUNT"/> <see cref="Mat"/> instances.
        /// </summary>
        /// <remarks>
        /// <para><c>POSE_SEGMENTATION_MASK</c> (public slot 4):</para>
        /// <list type="bullet">
        /// <item><description>If <paramref name="pose"/>.<see cref="HolisticPoseTrackFrameResult.SegmentationMaskFull"/> points to a worker-owned reuse buffer (<c>_hpSegmentationFullPlaneReuse</c> or <c>_hpSegmentationSmoothedReuse</c>), it is not disposed.</description></item>
        /// <item><description>Any other temporary <see cref="Mat"/> is disposed after <see cref="Mat.copyTo"/>, and public slot 4 is always normalized to a view backed by the internal packing buffer <c>_holisticPackBufferSegmentation</c>.</description></item>
        /// </list>
        /// <para>For every slot, the returned array is retained by <see cref="OpenCVForUnity.Extensions.Worker.ProcessingWorkerBase"/> as the result of <see cref="RunCoreProcessing"/>, so the same lifetime rule applies: the references are valid only until the next execution.</para>
        /// <para>As in <see cref="MediaPipeHandLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.PackResultsToMats"/>, reallocation and writes to <c>_holisticPackBuffer*</c> and use of the packed <see cref="Mat"/> outputs are serialized by <see cref="OpenCVForUnity.Extensions.Worker.ProcessingWorkerBase"/>'s <c>_lockObject</c>; reentrancy during <see cref="Execute"/> is allowed.</para>
        /// </remarks>
        private Mat[] BuildHolisticPackedOutputs(
            HolisticPoseTrackFrameResult pose,
            HolisticHandTrackFrameResult leftHand = default,
            HolisticHandTrackFrameResult rightHand = default,
            HolisticFaceTrackFrameResult face = default)
        {
            lock (_lockObject)
            {
                var outputs = new Mat[HOLISTIC_PACKED_OUTPUT_SLOT_COUNT];
                for (int i = 0; i < outputs.Length; i++)
                {
                    outputs[i] = new Mat();
                }

                Mat seg = pose.SegmentationMaskFull;
                // Dispose seg in finally only when this flag remains true, avoiding double-disposal
                // after buffer copy or early return.
                bool disposeSegInFinally = true;
                try
                {
                    if (!pose.PosePresence)
                    {
                        if (seg != null && seg != _hpSegmentationFullPlaneReuse && seg != _hpSegmentationSmoothedReuse)
                        {
                            seg.Dispose();
                        }

                        disposeSegInFinally = false;
                        return outputs;
                    }

                    if (_outputPoseLandmarks)
                    {
                        outputs[0].Dispose();
                        outputs[0] = HolisticPackPoseLandmarkerOutputRow(
                            pose.NormLandmarks,
                            _outputPoseWorldLandmarks ? pose.WorldLandmarks : HOLISTIC_PACKED_OUTPUT_ZERO_VEC_3_F_33,
                            pose.LandmarkVisibility,
                            pose.LandmarkVisibilityWorld,
                            pose.LandmarkPresence);
                    }

                    if (_outputLeftHandLandmarks && leftHand.HandPresence)
                    {
                        outputs[1].Dispose();
                        outputs[1] = HolisticPackLeftHandLandmarkerOutputRow(
                            leftHand.NormLandmarks,
                            _outputLeftHandWorldLandmarks ? leftHand.WorldLandmarks : HOLISTIC_PACKED_OUTPUT_ZERO_VEC_3_F_21,
                            leftHand.Handedness);
                    }

                    if (_outputRightHandLandmarks && rightHand.HandPresence)
                    {
                        outputs[2].Dispose();
                        outputs[2] = HolisticPackRightHandLandmarkerOutputRow(
                            rightHand.NormLandmarks,
                            _outputRightHandWorldLandmarks ? rightHand.WorldLandmarks : HOLISTIC_PACKED_OUTPUT_ZERO_VEC_3_F_21,
                            rightHand.Handedness);
                    }

                    if (_outputPoseSegmentationMasks && seg != null && !seg.empty())
                    {
                        outputs[4].Dispose();
                        int sh = seg.rows();
                        int sw = seg.cols();
                        int segType = seg.type();
                        if (_holisticPackBufferSegmentation == null
                            || _holisticPackBufferSegmentation.rows() != sh
                            || _holisticPackBufferSegmentation.cols() != sw
                            || _holisticPackBufferSegmentation.type() != segType)
                        {
                            _holisticPackBufferSegmentation?.Dispose();
                            _holisticPackBufferSegmentation = new Mat(sh, sw, segType);
                        }

                        seg.copyTo(_holisticPackBufferSegmentation);
                        if (seg != _hpSegmentationFullPlaneReuse && seg != _hpSegmentationSmoothedReuse)
                        {
                            seg.Dispose();
                        }

                        disposeSegInFinally = false;
                        outputs[4] = _holisticPackBufferSegmentation.rowRange(0, sh);
                    }

                    if (_outputFaceLandmarks && face.FacePresence && face.NormLandmarks478 != null)
                    {
                        outputs[3].Dispose();
                        outputs[3] = HolisticPackFaceLandmarkerOutputRow(face.NormLandmarks478);
                    }

                    // Upstream holistic_landmarker.cc emits face blendshapes when output_face_blendshapes
                    // is enabled and the packet/classifications are non-empty; FacePresence is not required.
                    if (_outputFaceBlendshapes && face.BlendshapeCoefficients52 != null)
                    {
                        outputs[5].Dispose();
                        outputs[5] = HolisticPackFaceBlendshapeCoefficientsOutputRow(face.BlendshapeCoefficients52);
                    }
                }
                finally
                {
                    if (disposeSegInFinally && seg != null && seg != _hpSegmentationFullPlaneReuse && seg != _hpSegmentationSmoothedReuse)
                    {
                        seg.Dispose();
                    }
                }

                return outputs;
            }
        }

        private void DisposeHolisticPackedOutputBuffers()
        {
            _holisticPackBufferPose?.Dispose();
            _holisticPackBufferPose = null;
            _holisticPackBufferLeftHand?.Dispose();
            _holisticPackBufferLeftHand = null;
            _holisticPackBufferRightHand?.Dispose();
            _holisticPackBufferRightHand = null;
            _holisticPackBufferFaceLandmarks?.Dispose();
            _holisticPackBufferFaceLandmarks = null;
            _holisticPackBufferFaceBlendshapes?.Dispose();
            _holisticPackBufferFaceBlendshapes = null;
            _holisticPackBufferSegmentation?.Dispose();
            _holisticPackBufferSegmentation = null;
            _poseSegmentationVisualizationBuffers?.Dispose();
            _poseSegmentationVisualizationBuffers = null;
        }

        /// <summary>Public slot 0: writes one row equivalent to <see cref="MediaPipePoseLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.PoseLandmarkerEstimationData"/> into <see cref="_holisticPackBufferPose"/> and returns a <see cref="Mat.rowRange"/> view. Callers must pass non-null <paramref name="landmarksScreen"/>, <paramref name="landmarksWorld"/>, visibility, and presence arrays of length <see cref="MediaPipePoseLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.PoseLandmarkerEstimationData.LANDMARK_VEC5F_COUNT"/> (as <see cref="BuildHolisticPackedOutputs"/> does when <c>PosePresence</c> is true).</summary>
        private Mat HolisticPackPoseLandmarkerOutputRow(OpenCVForUnity.Extensions.Vec3f[] landmarksScreen, OpenCVForUnity.Extensions.Vec3f[] landmarksWorld,
            float[] landmarkVisibilityNorm, float[] landmarkVisibilityWorld, float[] landmarkPresence)
        {
            int landmarkCount = MediaPipePoseLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.PoseLandmarkerEstimationData.LANDMARK_VEC5F_COUNT;
            int elementCount = MediaPipePoseLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.PoseLandmarkerEstimationData.ELEMENT_COUNT;
            if (_holisticPackBufferPose == null
                || _holisticPackBufferPose.rows() < 1
                || _holisticPackBufferPose.cols() != elementCount
                || _holisticPackBufferPose.type() != CvType.CV_32FC1)
            {
                _holisticPackBufferPose?.Dispose();
                _holisticPackBufferPose = new Mat(1, elementCount, CvType.CV_32FC1);
            }

            HolisticPutPoseLandmarkerRowToBuffer(_holisticPackBufferPose, landmarkCount, elementCount, landmarksScreen, landmarksWorld,
                landmarkVisibilityNorm, landmarkVisibilityWorld, landmarkPresence);
            return _holisticPackBufferPose.rowRange(0, 1);
        }

        /// <summary>
        /// Writes the first row of <paramref name="dst"/> with two blocks of 33 joints ﾃ・5 floats each, matching upstream
        /// [MediaPipe](https://github.com/google-ai-edge/mediapipe) <c>NormalizedLandmark</c> / <c>Landmark</c> layout.
        /// Fills a <c>stackalloc</c> scratch span of length <paramref name="elementCount"/> and copies it into <paramref name="dst"/> via <see cref="Mat.put"/> before returning.
        /// </summary>
        private void HolisticPutPoseLandmarkerRowToBuffer(Mat dst, int landmarkCount, int elementCount, OpenCVForUnity.Extensions.Vec3f[] landmarksScreen, OpenCVForUnity.Extensions.Vec3f[] landmarksWorld,
            float[] landmarkVisibilityNorm, float[] landmarkVisibilityWorld, float[] landmarkPresence)
        {
            int stride = MediaPipePoseLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.PoseLandmarkerEstimationData.LANDMARK_FLOAT_STRIDE;
            int offWorld = MediaPipePoseLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.PoseLandmarkerEstimationData.NORM_LANDMARKS_FLOAT_COUNT;
            Span<float> row = stackalloc float[elementCount];

            for (int j = 0; j < landmarkCount; j++)
            {
                int oN = j * stride;
                int oW = offWorld + j * stride;
                ref readonly OpenCVForUnity.Extensions.Vec3f sn = ref landmarksScreen[j];
                ref readonly OpenCVForUnity.Extensions.Vec3f wn = ref landmarksWorld[j];
                float pr = landmarkPresence[j];
                row[oN + 0] = sn.Item1;
                row[oN + 1] = sn.Item2;
                row[oN + 2] = sn.Item3;
                row[oN + 3] = landmarkVisibilityNorm[j];
                row[oN + 4] = pr;
                row[oW + 0] = wn.Item1;
                row[oW + 1] = wn.Item2;
                row[oW + 2] = wn.Item3;
                row[oW + 3] = landmarkVisibilityWorld[j];
                row[oW + 4] = pr;
            }

            dst.put(0, 0, row);
        }

        /// <summary>Public slot 1: packs one row equivalent to left-hand <see cref="MediaPipeHandLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.HandLandmarkerEstimationData"/> (normalized + world + handedness) and returns a <see cref="Mat.rowRange"/> view. <paramref name="landmarksScreen"/> and <paramref name="landmarksWorld"/> must be non-null arrays of length <see cref="MediaPipeHandLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.HandLandmarkerEstimationData.LANDMARK_VEC3F_COUNT"/>.</summary>
        private Mat HolisticPackLeftHandLandmarkerOutputRow(OpenCVForUnity.Extensions.Vec3f[] landmarksScreen, OpenCVForUnity.Extensions.Vec3f[] landmarksWorld, float handedness)
        {
            int elementCount = MediaPipeHandLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.HandLandmarkerEstimationData.ELEMENT_COUNT;
            if (_holisticPackBufferLeftHand == null
                || _holisticPackBufferLeftHand.rows() < 1
                || _holisticPackBufferLeftHand.cols() != elementCount
                || _holisticPackBufferLeftHand.type() != CvType.CV_32FC1)
            {
                _holisticPackBufferLeftHand?.Dispose();
                _holisticPackBufferLeftHand = new Mat(1, elementCount, CvType.CV_32FC1);
            }

            HolisticPutHandLandmarkerRowToBuffer(_holisticPackBufferLeftHand, landmarksScreen, landmarksWorld, handedness);
            return _holisticPackBufferLeftHand.rowRange(0, 1);
        }

        /// <summary>Public slot 2: packs one row equivalent to right-hand <see cref="MediaPipeHandLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.HandLandmarkerEstimationData"/> and returns a <see cref="Mat.rowRange"/> view. <paramref name="landmarksScreen"/> and <paramref name="landmarksWorld"/> must be non-null arrays of length <see cref="MediaPipeHandLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.HandLandmarkerEstimationData.LANDMARK_VEC3F_COUNT"/>.</summary>
        private Mat HolisticPackRightHandLandmarkerOutputRow(OpenCVForUnity.Extensions.Vec3f[] landmarksScreen, OpenCVForUnity.Extensions.Vec3f[] landmarksWorld, float handedness)
        {
            int elementCount = MediaPipeHandLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.HandLandmarkerEstimationData.ELEMENT_COUNT;
            if (_holisticPackBufferRightHand == null
                || _holisticPackBufferRightHand.rows() < 1
                || _holisticPackBufferRightHand.cols() != elementCount
                || _holisticPackBufferRightHand.type() != CvType.CV_32FC1)
            {
                _holisticPackBufferRightHand?.Dispose();
                _holisticPackBufferRightHand = new Mat(1, elementCount, CvType.CV_32FC1);
            }

            HolisticPutHandLandmarkerRowToBuffer(_holisticPackBufferRightHand, landmarksScreen, landmarksWorld, handedness);
            return _holisticPackBufferRightHand.rowRange(0, 1);
        }

        private void HolisticPutHandLandmarkerRowToBuffer(Mat dst, OpenCVForUnity.Extensions.Vec3f[] landmarksScreen, OpenCVForUnity.Extensions.Vec3f[] landmarksWorld, float handedness)
        {
            int landmarkCount = MediaPipeHandLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.HandLandmarkerEstimationData.LANDMARK_VEC3F_COUNT;
            int elementCount = MediaPipeHandLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.HandLandmarkerEstimationData.ELEMENT_COUNT;
            int offWorld = MediaPipeHandLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.HandLandmarkerEstimationData.LANDMARK_ELEMENT_COUNT;
            ReadOnlySpan<float> norm = MemoryMarshal.Cast<OpenCVForUnity.Extensions.Vec3f, float>(landmarksScreen.AsSpan(0, landmarkCount));
            ReadOnlySpan<float> world = MemoryMarshal.Cast<OpenCVForUnity.Extensions.Vec3f, float>(landmarksWorld.AsSpan(0, landmarkCount));
            dst.put(0, 0, norm);
            dst.put(0, offWorld, world);
            Span<float> handednessCell = stackalloc float[1] { handedness };
            dst.put(0, elementCount - 1, handednessCell);
        }

        /// <summary>Public slot 3: packs one row equivalent to <see cref="MediaPipeFaceLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.FaceLandmarkerEstimationData"/> (478 normalized xyz values) and returns a <see cref="Mat.rowRange"/> view. Callers must pass a non-null array of length <see cref="MediaPipeFaceLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.FaceLandmarkerEstimationData.LANDMARK_VEC3F_COUNT"/>.</summary>
        private Mat HolisticPackFaceLandmarkerOutputRow(OpenCVForUnity.Extensions.Vec3f[] normLandmarks478)
        {
            int landmarkCount = MediaPipeFaceLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.FaceLandmarkerEstimationData.LANDMARK_VEC3F_COUNT;
            int elementCount = MediaPipeFaceLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.FaceLandmarkerEstimationData.ELEMENT_COUNT;
            if (_holisticPackBufferFaceLandmarks == null
                || _holisticPackBufferFaceLandmarks.rows() < 1
                || _holisticPackBufferFaceLandmarks.cols() != elementCount
                || _holisticPackBufferFaceLandmarks.type() != CvType.CV_32FC1)
            {
                _holisticPackBufferFaceLandmarks?.Dispose();
                _holisticPackBufferFaceLandmarks = new Mat(1, elementCount, CvType.CV_32FC1);
            }

            Mat dst = _holisticPackBufferFaceLandmarks;
            ReadOnlySpan<float> row = MemoryMarshal.Cast<OpenCVForUnity.Extensions.Vec3f, float>(normLandmarks478.AsSpan(0, landmarkCount));
            dst.put(0, 0, row);
            return dst.rowRange(0, 1);
        }

        /// <summary>Public slot 5: packs one row of blendshape coefficients with the same column count as <see cref="MediaPipeFaceLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.FaceBlendshapeEstimationData"/> and returns a <see cref="Mat.rowRange"/> view. Callers must pass a non-null array of length <see cref="MediaPipeFaceLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.FACE_BLENDSHAPE_COEFFICIENT_COUNT"/>.</summary>
        private Mat HolisticPackFaceBlendshapeCoefficientsOutputRow(float[] coeffs52)
        {
            int coefficientCount = MediaPipeFaceLandmarkerBase<OpenCVForUnity.Extensions.Worker.DnnModule.IDnnInferenceNet>.FACE_BLENDSHAPE_COEFFICIENT_COUNT;
            if (_holisticPackBufferFaceBlendshapes == null
                || _holisticPackBufferFaceBlendshapes.rows() < 1
                || _holisticPackBufferFaceBlendshapes.cols() != coefficientCount
                || _holisticPackBufferFaceBlendshapes.type() != CvType.CV_32FC1)
            {
                _holisticPackBufferFaceBlendshapes?.Dispose();
                _holisticPackBufferFaceBlendshapes = new Mat(1, coefficientCount, CvType.CV_32FC1);
            }

            Mat dst = _holisticPackBufferFaceBlendshapes;
            dst.put(0, 0, coeffs52.AsSpan(0, coefficientCount));
            return dst.rowRange(0, 1);
        }

        protected override void Dispose(bool disposing)
        {
            if (_disposed)
            {
                return;
            }

            if (disposing)
            {
                _poseDetectorNet?.Dispose();
                _poseDetectorNet = default;
                _poseLandmarksNet?.Dispose();
                _poseLandmarksNet = default;
                _handLandmarksNet?.Dispose();
                _handLandmarksNet = default;
                _handRoiRefinementNet?.Dispose();
                _handRoiRefinementNet = default;
                _faceDetectorNet?.Dispose();
                _faceDetectorNet = default;
                _faceLandmarksNet?.Dispose();
                _faceLandmarksNet = default;
                _faceBlendshapesNet?.Dispose();
                _faceBlendshapesNet = default;

                DisposeHolisticPoseTrackingScratch();
                DisposeHolisticHandTrackingScratch();
                DisposeHolisticFaceTrackingScratch();
                DisposeHolisticPackedOutputBuffers();
            }

            base.Dispose(disposing);
        }
    }
}
#endif
