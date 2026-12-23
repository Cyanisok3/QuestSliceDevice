#if !UNITY_WSA_10_0

using System;
using OpenCVForUnity.DnnModule;

namespace OpenCVForUnity.UnityIntegration.Worker.DnnModule.MediaPipe
{
    /// <summary>
    /// Obsolete compatibility alias for <see cref="MediaPipeFaceLandmarkerMultiBackend"/>.
    /// </summary>
    [Obsolete("Use MediaPipeFaceLandmarkerMultiBackend instead.")]
    public class MediaPipeFaceLandmarker : MediaPipeFaceLandmarkerMultiBackend
    {
        // Public Methods
        /// <summary>
        /// Creates a face landmarker worker backed by a face detector model and a face landmark model.
        /// </summary>
        /// <param name="faceDetectorModelFilepath">
        /// File path to the face detector model.
        /// When <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/>, pass the full path to a serialized model that <see cref="Unity.InferenceEngine.ModelLoader.Load(string)"/> can load (e.g. <c>.sentis</c>).
        /// </param>
        /// <param name="faceLandmarksModelFilepath">
        /// File path to the face landmarks model.
        /// When <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/>, pass the full path to the Inference Engine serialized model.
        /// </param>
        /// <param name="runningMode">Task running mode.</param>
        /// <param name="numFaces">Maximum number of faces to return.</param>
        /// <param name="minFaceDetectionConfidence">Minimum confidence for face detections.</param>
        /// <param name="minFacePresenceConfidence">Minimum presence confidence for landmark results.</param>
        /// <param name="minTrackingConfidence">Minimum tracking confidence to reuse the previous-frame rectangle.</param>
        /// <param name="outputFaceBlendshapes">When true, enables blendshape output.</param>
        /// <param name="faceBlendshapesModelFilepath">File path to the face blendshapes model when blendshapes are enabled.</param>
        /// <param name="outputFacialTransformationMatrixes">When true, enables facial transformation matrix output.</param>
        /// <param name="faceGeometryPipelineMetadataFilepath">Path to geometry pipeline metadata pbtxt when facial pose output is enabled.</param>
        /// <param name="dnnBackend">
        /// Inference backend: an OpenCV <see cref="Dnn"/> <c>DNN_BACKEND_*</c> constant, or <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/>.
        /// When <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/> is selected, Sentis availability is validated by <see cref="MultiBackendNet.SetPreferableBackend"/>.
        /// </param>
        /// <param name="dnnTarget">
        /// Preferred DNN target: an OpenCV <see cref="Dnn"/> <c>DNN_TARGET_*</c> constant, or when <paramref name="dnnBackend"/> is
        /// <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/>, a Sentis runtime backend target id (e.g. from <see cref="SentisInferenceUtils.ToTargetId"/>).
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
            int dnnBackend = Dnn.DNN_BACKEND_OPENCV,
            int dnnTarget = Dnn.DNN_TARGET_CPU)
            : base(
                faceDetectorModelFilepath,
                faceLandmarksModelFilepath,
                runningMode,
                numFaces,
                minFaceDetectionConfidence,
                minFacePresenceConfidence,
                minTrackingConfidence,
                outputFaceBlendshapes,
                faceBlendshapesModelFilepath,
                outputFacialTransformationMatrixes,
                faceGeometryPipelineMetadataFilepath,
                dnnBackend,
                dnnTarget)
        {
        }
    }
}

#endif
