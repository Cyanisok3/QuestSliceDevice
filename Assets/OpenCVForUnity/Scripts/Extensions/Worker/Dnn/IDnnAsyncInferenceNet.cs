using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using OpenCVForUnity.CoreModule;

namespace OpenCVForUnity.Extensions.Worker.DnnModule
{
    /// <summary>
    /// Optional capability: asynchronous forward with a list of named outputs.
    /// </summary>
    /// <remarks>
    /// Standalone capability; does not inherit <see cref="IDnnInferenceNet"/> or
    /// <see cref="IDnnAsyncNamedOutputInferenceNet"/>. Implementations that also support
    /// synchronous inference implement <see cref="IDnnInferenceNet"/> separately.
    /// Callers detect support with a type check (<c>is</c>).
    /// </remarks>
    public interface IDnnAsyncInferenceNet
    {
        // Public Methods
        /// <summary>
        /// Runs an asynchronous forward pass and fills <paramref name="outputBlobs"/> using the given output layer names.
        /// </summary>
        /// <param name="outputBlobs">List cleared and populated with output Mats.</param>
        /// <param name="outBlobNames">
        /// Output layer names in the same count and order as
        /// <see cref="IDnnInferenceNet.GetUnconnectedOutLayersNames"/> when the implementation also implements that interface.
        /// </param>
        /// <param name="cancellationToken">Cooperative cancellation. Does not represent a timeout.</param>
        public Task ForwardAsync(
            List<Mat> outputBlobs,
            List<string> outBlobNames,
            CancellationToken cancellationToken = default);
    }
}
