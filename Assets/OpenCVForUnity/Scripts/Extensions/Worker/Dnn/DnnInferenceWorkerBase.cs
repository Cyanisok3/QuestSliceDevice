#if !UNITY_WSA_10_0

using OpenCVForUnity.DnnModule;

namespace OpenCVForUnity.Extensions.Worker.DnnModule
{
    /// <summary>
    /// Base class for <see cref="ProcessingWorkerBase"/> derivatives that record DNN runtime options
    /// (<see cref="DnnBackend"/> / <see cref="DnnTarget"/> / <see cref="DnnEngine"/>).
    /// </summary>
    public abstract class DnnInferenceWorkerBase : ProcessingWorkerBase
    {
        // Private Fields
        private readonly int _dnnBackend;
        private readonly int _dnnTarget;
        private readonly int _dnnEngine;

        // Public Properties
        /// <summary>
        /// OpenCV DNN <c>DNN_BACKEND_*</c> constant supplied at construction.
        /// </summary>
        public int DnnBackend => _dnnBackend;

        /// <summary>
        /// OpenCV DNN <c>DNN_TARGET_*</c> constant supplied at construction.
        /// </summary>
        public int DnnTarget => _dnnTarget;

        /// <summary>
        /// OpenCV DNN <c>ENGINE_*</c> constant supplied at construction.
        /// </summary>
        /// <remarks>
        /// <c>ENGINE_AUTO</c> resolves to <c>ENGINE_OPENCV</c>. <c>ENGINE_OPENCV</c> does not support non-CPU backends.
        /// Use <c>ENGINE_ORT</c> for the ONNX Runtime wrapper (ONNX models only; requires an OpenCV build with ONNX Runtime).
        /// </remarks>
        public int DnnEngine => _dnnEngine;

        // Protected Methods
        /// <summary>
        /// Initializes backend, target, and engine values exposed by <see cref="DnnBackend"/>, <see cref="DnnTarget"/>, and <see cref="DnnEngine"/>.
        /// </summary>
        /// <param name="dnnBackend">Inference backend discriminator.</param>
        /// <param name="dnnTarget">Inference target discriminator.</param>
        /// <param name="dnnEngine">
        /// OpenCV <c>ENGINE_*</c> constant used when loading the model (default: <c>ENGINE_AUTO</c>).
        /// <c>ENGINE_AUTO</c> resolves to <c>ENGINE_OPENCV</c>. <c>ENGINE_OPENCV</c> does not support non-CPU backends.
        /// Use <c>ENGINE_ORT</c> for the ONNX Runtime wrapper (ONNX models only; requires an OpenCV build with ONNX Runtime).
        /// </param>
        protected DnnInferenceWorkerBase(int dnnBackend, int dnnTarget, int dnnEngine = Dnn.ENGINE_AUTO)
        {
            _dnnBackend = dnnBackend;
            _dnnTarget = dnnTarget;
            _dnnEngine = dnnEngine;
        }
    }
}

#endif
