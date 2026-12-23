using System.Threading;
using System.Threading.Tasks;
using OpenCVForUnity.CoreModule;

namespace OpenCVForUnity.Extensions.Worker.DnnModule
{
    /// <summary>
    /// Optional capability: asynchronous forward for a single named output.
    /// </summary>
    /// <remarks>
    /// Standalone capability; does not inherit <see cref="IDnnInferenceNet"/>,
    /// <see cref="IDnnInferenceNamedIONet"/>, or <see cref="IDnnAsyncInferenceNet"/>.
    /// Implementations that also support synchronous named output implement
    /// <see cref="IDnnInferenceNamedIONet"/> separately.
    /// Callers detect support with a type check (<c>is</c>).
    /// </remarks>
    public interface IDnnAsyncNamedOutputInferenceNet
    {
        // Public Methods
        /// <summary>
        /// Runs an asynchronous forward pass and returns the output Mat for <paramref name="outputName"/>.
        /// </summary>
        /// <param name="outputName">Output layer or tensor name.</param>
        /// <param name="cancellationToken">Cooperative cancellation. Does not represent a timeout.</param>
        /// <returns>The output <see cref="Mat"/> for <paramref name="outputName"/>.</returns>
        public Task<Mat> ForwardAsync(
            string outputName,
            CancellationToken cancellationToken = default);
    }
}
