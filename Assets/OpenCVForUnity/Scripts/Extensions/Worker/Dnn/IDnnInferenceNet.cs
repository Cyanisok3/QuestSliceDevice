using System;
using System.Collections.Generic;
using OpenCVForUnity.CoreModule;

namespace OpenCVForUnity.Extensions.Worker.DnnModule
{
    /// <summary>
    /// Contract for a synchronous DNN inference net (OpenCV <c>Net</c> equivalent) used by DNN-based workers.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Implementations include <see cref="OpenCVDnnInferenceNet"/> (OpenCV <c>Net</c>).
    /// Typical construction: <see cref="OpenCVDnnInferenceDnn.ReadNet(string)"/>, then
    /// <see cref="SetPreferableBackend"/> and <see cref="SetPreferableTarget"/> before
    /// <see cref="SetInput"/> / <see cref="Forward"/>.
    /// </para>
    /// <para>
    /// Backend and target ids passed to <see cref="SetPreferableBackend"/> /
    /// <see cref="SetPreferableTarget"/> are defined by the implementation
    /// (OpenCV uses <c>DNN_BACKEND_*</c> / <c>DNN_TARGET_*</c>).
    /// Asynchronous inference APIs belong on separate capability interfaces
    /// (<see cref="IDnnAsyncInferenceNet"/> / <see cref="IDnnAsyncNamedOutputInferenceNet"/>), not this contract.
    /// </para>
    /// </remarks>
    public interface IDnnInferenceNet : IDisposable
    {
        // Public Methods
        /// <summary>
        /// Sets the preferred inference backend.
        /// </summary>
        /// <param name="backendId">Implementation-defined backend id (OpenCV: <c>DNN_BACKEND_*</c>).</param>
        public void SetPreferableBackend(int backendId);

        /// <summary>
        /// Sets the preferred inference target.
        /// </summary>
        /// <param name="targetId">Implementation-defined target id (OpenCV: <c>DNN_TARGET_*</c>).</param>
        public void SetPreferableTarget(int targetId);

        /// <summary>
        /// Sets the network input blob.
        /// </summary>
        /// <param name="blob">Input tensor as an OpenCV <see cref="Mat"/>.</param>
        public void SetInput(Mat blob);

        /// <summary>
        /// Runs a forward pass and fills <paramref name="outputBlobs"/> using the given output layer names.
        /// </summary>
        /// <remarks>
        /// OpenCV-based implementations (e.g. <see cref="OpenCVDnnInferenceNet"/>) own the <see cref="Mat"/> instances
        /// produced by the internal forward call: they dispose outputs from the previous call on the next
        /// <see cref="Forward"/> and in <see cref="IDisposable.Dispose"/>. Callers must not dispose those Mats.
        /// </remarks>
        /// <param name="outputBlobs">List cleared and populated with output Mats.</param>
        /// <param name="outBlobNames">
        /// Output layer names in the same count and <see cref="OpenCVForUnity.Extensions.Worker.Utils.DnnInferenceNetUnconnectedOutLayersNames.LAYER_NAME_COMPARER"/> order as
        /// <see cref="GetUnconnectedOutLayersNames"/>.
        /// </param>
        public void Forward(List<Mat> outputBlobs, List<string> outBlobNames);

        /// <summary>
        /// Returns the model's unconnected output layer (tensor) names sorted with
        /// <see cref="OpenCVForUnity.Extensions.Worker.Utils.DnnInferenceNetUnconnectedOutLayersNames.LAYER_NAME_COMPARER"/>.
        /// </summary>
        /// <remarks>
        /// Implementations must not return engine-specific ordering. Use
        /// <see cref="OpenCVForUnity.Extensions.Worker.Utils.DnnInferenceNetUnconnectedOutLayersNames.CreateSortedCopy"/>
        /// when caching raw names from the underlying inference engine.
        /// </remarks>
        /// <returns>A new list of output layer names in <see cref="OpenCVForUnity.Extensions.Worker.Utils.DnnInferenceNetUnconnectedOutLayersNames.LAYER_NAME_COMPARER"/> order.</returns>
        public List<string> GetUnconnectedOutLayersNames();
    }
}
