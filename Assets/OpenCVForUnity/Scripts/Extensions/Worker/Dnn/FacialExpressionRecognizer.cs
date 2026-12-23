#if !UNITY_WSA_10_0

using System;
using OpenCVForUnity.DnnModule;

namespace OpenCVForUnity.Extensions.Worker.DnnModule
{
    /// <summary>
    /// Facial expression recognizer using OpenCV DNN via <see cref="OpenCVDnnInferenceNet"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Concrete entry point for <see cref="FacialExpressionRecognizerBase{TNet}"/> that loads the recognition model through OpenCV <see cref="Net"/>.
    /// </para>
    /// <para>
    /// Referring to:
    /// https://github.com/opencv/opencv_zoo/tree/main/models/facial_expression_recognition
    /// </para>
    /// <para>
    /// [Tested Models]
    /// facial_expression_recognition_mobilefacenet_2022july.onnx https://github.com/opencv/opencv_zoo/blob/main/models/facial_expression_recognition/facial_expression_recognition_mobilefacenet_2022july.onnx
    /// </para>
    /// </remarks>
    public class FacialExpressionRecognizer : FacialExpressionRecognizerBase<OpenCVDnnInferenceNet>
    {
        // Public Methods
        /// <summary>
        /// Initializes a new instance of the <see cref="FacialExpressionRecognizer"/> class.
        /// </summary>
        /// <param name="modelFilepath">Path to the facial expression recognition model file (typically an ONNX file).</param>
        /// <param name="backend">OpenCV <see cref="Dnn"/> <c>DNN_BACKEND_*</c> constant.</param>
        /// <param name="target">OpenCV <see cref="Dnn"/> <c>DNN_TARGET_*</c> constant.</param>
        /// <param name="engine">
        /// OpenCV <see cref="Dnn"/> <c>ENGINE_*</c> constant used when loading the model (default: <c>ENGINE_AUTO</c>).
        /// <c>ENGINE_AUTO</c> resolves to <c>ENGINE_OPENCV</c>. <c>ENGINE_OPENCV</c> does not support non-CPU backends.
        /// Use <c>ENGINE_ORT</c> for the ONNX Runtime wrapper (ONNX models only; requires an OpenCV build with ONNX Runtime).
        /// </param>
        public FacialExpressionRecognizer(string modelFilepath,
            int backend = Dnn.DNN_BACKEND_OPENCV, int target = Dnn.DNN_TARGET_CPU,
            int engine = Dnn.ENGINE_AUTO)
            : base(backend, target, engine)
        {
            if (string.IsNullOrEmpty(modelFilepath))
            {
                throw new ArgumentException("Model filepath cannot be empty.", nameof(modelFilepath));
            }

            OpenCVDnnInferenceNet recognitionNet;
            try
            {
                recognitionNet = OpenCVDnnInferenceDnn.ReadNet(modelFilepath, DnnEngine);
                recognitionNet.SetPreferableBackend(DnnBackend);
                recognitionNet.SetPreferableTarget(DnnTarget);
            }
            catch (Exception e)
            {
                throw new ArgumentException(
                    "Failed to initialize DNN model. Invalid model file path or corrupted model file.", e);
            }

            InitializeFacialExpressionCore(recognitionNet);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FacialExpressionRecognizer"/> class using typed OpenCV inference settings (recommended).
        /// </summary>
        /// <inheritdoc cref="FacialExpressionRecognizer(string, int, int, int)"/>
        /// <param name="backend">OpenCV DNN backend kind.</param>
        /// <param name="target">OpenCV DNN target kind.</param>
        /// <param name="engine">OpenCV DNN engine kind used when loading the model.</param>
        public FacialExpressionRecognizer(string modelFilepath,
            OpenCVDnnInferenceBackendKind backend,
            OpenCVDnnInferenceTargetKind target,
            OpenCVDnnInferenceEngineKind engine = OpenCVDnnInferenceEngineKind.Auto)
            : this(modelFilepath,
                OpenCVDnnInferenceUtils.ToBackendId(backend),
                OpenCVDnnInferenceUtils.ToTargetId(target),
                OpenCVDnnInferenceUtils.ToEngineId(engine))
        {
        }
    }
}
#endif
