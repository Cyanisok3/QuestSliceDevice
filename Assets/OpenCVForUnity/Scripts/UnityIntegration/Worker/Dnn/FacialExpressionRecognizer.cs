#if !UNITY_WSA_10_0

using System;
using OpenCVForUnity.DnnModule;

namespace OpenCVForUnity.UnityIntegration.Worker.DnnModule
{
    /// <summary>
    /// Obsolete compatibility alias for <see cref="FacialExpressionRecognizerMultiBackend"/>.
    /// </summary>
    [Obsolete("Use FacialExpressionRecognizerMultiBackend instead.")]
    public class FacialExpressionRecognizer : FacialExpressionRecognizerMultiBackend
    {
        // Public Methods
        /// <summary>
        /// Initializes a new instance of the <see cref="FacialExpressionRecognizer"/> class.
        /// </summary>
        /// <param name="modelFilepath">Path to the facial expression recognition model file.</param>
        /// <param name="backend">Preferred DNN backend.</param>
        /// <param name="target">Preferred DNN target device.</param>
        public FacialExpressionRecognizer(string modelFilepath,
            int backend = Dnn.DNN_BACKEND_OPENCV, int target = Dnn.DNN_TARGET_CPU)
            : base(modelFilepath, backend, target)
        {
        }
    }
}
#endif
