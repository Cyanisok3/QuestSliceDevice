#if !UNITY_WSA_10_0

using System;
using System.Collections.Generic;
using OpenCVForUnity.DnnModule;

namespace OpenCVForUnity.Extensions.Worker.DnnModule.MediaPipe
{
    /// <summary>
    /// MediaPipe FaceLandmarker using OpenCV DNN via <see cref="OpenCVDnnInferenceNet"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Concrete entry point for <see cref="MediaPipeFaceLandmarkerBase{TNet}"/> that loads face detection,
    /// face landmark, and optional blendshape models through OpenCV <see cref="Net"/>.
    /// </para>
    /// <para>
    /// Referring to:
    /// https://github.com/google-ai-edge/mediapipe
    /// </para>
    /// <para>
    /// [Tested Models]
    /// face_detector.onnx https://raw.githubusercontent.com/EnoxSoftware/OpenCVForUnityExampleAssets/f4f791d5f330cdef388369f78120457f23f8998d/dnn/MediaPipeFaceLandmarkerExample/face_detector.onnx
    /// face_landmarks_detector.onnx https://raw.githubusercontent.com/EnoxSoftware/OpenCVForUnityExampleAssets/f4f791d5f330cdef388369f78120457f23f8998d/dnn/MediaPipeFaceLandmarkerExample/face_landmarks_detector.onnx
    /// face_blendshapes.onnx https://raw.githubusercontent.com/EnoxSoftware/OpenCVForUnityExampleAssets/f4f791d5f330cdef388369f78120457f23f8998d/dnn/MediaPipeFaceLandmarkerExample/face_blendshapes.onnx
    /// </para>
    /// </remarks>
    public class MediaPipeFaceLandmarker : MediaPipeFaceLandmarkerBase<OpenCVDnnInferenceNet>
    {
        // Public Methods
        /// <summary>
        /// Creates a face landmarker worker backed by a face detector model and a face landmark model.
        /// </summary>
        /// <param name="faceDetectorModelFilepath">File path to the face detection model (typically an ONNX file).</param>
        /// <param name="faceLandmarksModelFilepath">File path to the face landmark model (typically an ONNX file).</param>
        /// <param name="runningMode">Task running mode.</param>
        /// <param name="numFaces">Maximum number of faces to return.</param>
        /// <param name="minFaceDetectionConfidence">Minimum confidence for face detections.</param>
        /// <param name="minFacePresenceConfidence">Minimum presence confidence for landmark results.</param>
        /// <param name="minTrackingConfidence">Minimum tracking confidence to reuse the previous-frame rectangle.</param>
        /// <param name="outputFaceBlendshapes">When true, enables blendshape output.</param>
        /// <param name="faceBlendshapesModelFilepath">File path to the face blendshapes model when blendshapes are enabled.</param>
        /// <param name="outputFacialTransformationMatrixes">When true, enables facial transformation matrix output.</param>
        /// <param name="faceGeometryPipelineMetadataFilepath">Path to geometry pipeline metadata pbtxt when facial pose output is enabled.</param>
        /// <param name="backend">OpenCV <see cref="Dnn"/> <c>DNN_BACKEND_*</c> constant.</param>
        /// <param name="target">OpenCV <see cref="Dnn"/> <c>DNN_TARGET_*</c> constant.</param>
        /// <param name="engine">
        /// OpenCV <see cref="Dnn"/> <c>ENGINE_*</c> constant used when loading models (default: <c>ENGINE_AUTO</c>).
        /// <c>ENGINE_AUTO</c> resolves to <c>ENGINE_OPENCV</c>. <c>ENGINE_OPENCV</c> does not support non-CPU backends.
        /// Use <c>ENGINE_ORT</c> for the ONNX Runtime wrapper (ONNX models only; requires an OpenCV build with ONNX Runtime).
        /// </param>
        public MediaPipeFaceLandmarker(
            string faceDetectorModelFilepath,
            string faceLandmarksModelFilepath,
            MediaPipeFaceRunningMode runningMode = MediaPipeFaceRunningMode.IMAGE,
            int numFaces = 1,
            float minFaceDetectionConfidence = DEFAULT_MIN_FACE_DETECTION_CONFIDENCE,
            float minFacePresenceConfidence = DEFAULT_MIN_FACE_PRESENCE_CONFIDENCE,
            float minTrackingConfidence = DEFAULT_MIN_FACE_TRACKING_CONFIDENCE,
            bool outputFaceBlendshapes = false,
            string faceBlendshapesModelFilepath = null,
            bool outputFacialTransformationMatrixes = false,
            string faceGeometryPipelineMetadataFilepath = null,
            int backend = Dnn.DNN_BACKEND_OPENCV,
            int target = Dnn.DNN_TARGET_CPU,
            int engine = Dnn.ENGINE_AUTO)
            : base(backend, target, engine)
        {
            if (string.IsNullOrEmpty(faceDetectorModelFilepath))
            {
                throw new ArgumentException("The face detector model file path is not specified.", nameof(faceDetectorModelFilepath));
            }

            if (string.IsNullOrEmpty(faceLandmarksModelFilepath))
            {
                throw new ArgumentException("The face landmarks model file path is not specified.", nameof(faceLandmarksModelFilepath));
            }

            if (outputFaceBlendshapes && string.IsNullOrWhiteSpace(faceBlendshapesModelFilepath))
            {
                throw new ArgumentException(
                    "A face_blendshapes model path is required when output_face_blendshapes is true, matching the upstream Task InvalidArgument intent.",
                    nameof(faceBlendshapesModelFilepath));
            }

            if (outputFacialTransformationMatrixes &&
                string.IsNullOrWhiteSpace(faceGeometryPipelineMetadataFilepath))
            {
                throw new ArgumentException(
                    "A geometry metadata pbtxt path is required when output_facial_transformation_matrixes is true.",
                    nameof(faceGeometryPipelineMetadataFilepath));
            }

            try
            {
                OpenCVDnnInferenceNet faceDetectorNet = OpenCVDnnInferenceDnn.ReadNet(faceDetectorModelFilepath, DnnEngine);
                faceDetectorNet.SetPreferableBackend(DnnBackend);
                faceDetectorNet.SetPreferableTarget(DnnTarget);
                List<string> faceDetectorOutLayerNames = faceDetectorNet.GetUnconnectedOutLayersNames();

                OpenCVDnnInferenceNet faceLandmarksNet = OpenCVDnnInferenceDnn.ReadNet(faceLandmarksModelFilepath, DnnEngine);
                faceLandmarksNet.SetPreferableBackend(DnnBackend);
                faceLandmarksNet.SetPreferableTarget(DnnTarget);
                List<string> faceLandmarksNetOutLayerNames = faceLandmarksNet.GetUnconnectedOutLayersNames();

                OpenCVDnnInferenceNet faceBlendshapesNet = null;
                List<string> faceBlendshapesNetOutLayerNames = new List<string>();
                bool hasFaceBlendshapesInference = false;
                if (outputFaceBlendshapes)
                {
                    faceBlendshapesNet = OpenCVDnnInferenceDnn.ReadNet(faceBlendshapesModelFilepath, DnnEngine);
                    faceBlendshapesNet.SetPreferableBackend(DnnBackend);
                    faceBlendshapesNet.SetPreferableTarget(DnnTarget);
                    faceBlendshapesNetOutLayerNames = faceBlendshapesNet.GetUnconnectedOutLayersNames();
                    hasFaceBlendshapesInference = true;
                }

                InitializeFaceLandmarkerCore(
                    faceDetectorNet,
                    faceLandmarksNet,
                    faceBlendshapesNet,
                    faceDetectorOutLayerNames,
                    faceLandmarksNetOutLayerNames,
                    faceBlendshapesNetOutLayerNames,
                    hasFaceBlendshapesInference,
                    runningMode,
                    numFaces,
                    minFaceDetectionConfidence,
                    minFacePresenceConfidence,
                    minTrackingConfidence,
                    outputFaceBlendshapes,
                    outputFacialTransformationMatrixes,
                    faceBlendshapesModelFilepath,
                    faceGeometryPipelineMetadataFilepath,
                    faceDetectorModelFilepath,
                    faceLandmarksModelFilepath);
            }
            catch (Exception e)
            {
                throw new ArgumentException(
                    "Failed to initialize the DNN models for Face Landmarker. Check the model paths and file contents.", e);
            }
        }

        /// <summary>
        /// Creates a face landmarker worker using typed OpenCV inference settings (recommended).
        /// </summary>
        /// <inheritdoc cref="MediaPipeFaceLandmarker(string, string, MediaPipeFaceRunningMode, int, float, float, float, bool, string, bool, string, int, int, int)"/>
        /// <param name="backend">OpenCV DNN backend kind.</param>
        /// <param name="target">OpenCV DNN target kind.</param>
        /// <param name="engine">OpenCV DNN engine kind used when loading models.</param>
        public MediaPipeFaceLandmarker(
            string faceDetectorModelFilepath,
            string faceLandmarksModelFilepath,
            MediaPipeFaceRunningMode runningMode,
            int numFaces,
            float minFaceDetectionConfidence,
            float minFacePresenceConfidence,
            float minTrackingConfidence,
            bool outputFaceBlendshapes,
            string faceBlendshapesModelFilepath,
            bool outputFacialTransformationMatrixes,
            string faceGeometryPipelineMetadataFilepath,
            OpenCVDnnInferenceBackendKind backend,
            OpenCVDnnInferenceTargetKind target,
            OpenCVDnnInferenceEngineKind engine = OpenCVDnnInferenceEngineKind.Auto)
            : this(faceDetectorModelFilepath, faceLandmarksModelFilepath, runningMode, numFaces,
                minFaceDetectionConfidence, minFacePresenceConfidence, minTrackingConfidence,
                outputFaceBlendshapes, faceBlendshapesModelFilepath, outputFacialTransformationMatrixes,
                faceGeometryPipelineMetadataFilepath,
                OpenCVDnnInferenceUtils.ToBackendId(backend),
                OpenCVDnnInferenceUtils.ToTargetId(target),
                OpenCVDnnInferenceUtils.ToEngineId(engine))
        {
        }
    }
}

#endif
