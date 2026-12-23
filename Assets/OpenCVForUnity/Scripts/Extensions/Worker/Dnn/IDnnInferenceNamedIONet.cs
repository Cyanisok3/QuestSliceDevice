using OpenCVForUnity.CoreModule;

namespace OpenCVForUnity.Extensions.Worker.DnnModule
{
    /// <summary>
    /// Optional capability: named input/output for classification and multi-input models.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <see cref="SetInput(Mat, string)"/> may be called multiple times with the same or different
    /// <paramref name="inputName"/> values before <see cref="Forward(string)"/> or
    /// <see cref="IDnnInferenceNet.Forward(System.Collections.Generic.List{Mat}, System.Collections.Generic.List{string})"/>.
    /// </para>
    /// <para>
    /// Single named output: <see cref="Forward(string)"/>.
    /// Multiple inputs with all outputs: combine <see cref="SetInput(Mat)"/> / <see cref="SetInput(Mat, string)"/>
    /// with inherited <see cref="IDnnInferenceNet.Forward(System.Collections.Generic.List{Mat}, System.Collections.Generic.List{string})"/>.
    /// </para>
    /// </remarks>
    public interface IDnnInferenceNamedIONet : IDnnInferenceNet
    {
        // Public Methods
        /// <summary>
        /// Sets input blob for the layer/tensor <paramref name="inputName"/>.
        /// </summary>
        /// <param name="blob">Input tensor as an OpenCV <see cref="Mat"/>.</param>
        /// <param name="inputName">Input layer or tensor name.</param>
        public void SetInput(Mat blob, string inputName);

        /// <summary>
        /// Runs forward and returns the output Mat for <paramref name="outputName"/>.
        /// </summary>
        /// <param name="outputName">Output layer or tensor name.</param>
        /// <returns>The output <see cref="Mat"/> for <paramref name="outputName"/>.</returns>
        public Mat Forward(string outputName);
    }
}
