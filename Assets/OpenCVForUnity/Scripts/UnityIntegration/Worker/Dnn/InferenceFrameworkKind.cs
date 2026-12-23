namespace OpenCVForUnity.UnityIntegration.Worker.DnnModule
{
    /// <summary>
    /// Discriminator for which inference framework (wrapper family) is active on
    /// <see cref="MultiBackendNet"/> (OpenCV DNN versus Sentis).
    /// </summary>
    /// <remarks>
    /// <para>
    /// Exposed as <see cref="MultiBackendNet.ActiveInferenceFramework"/>.
    /// This is not an OpenCV internal DNN backend id such as <c>DNN_BACKEND_CUDA</c>.
    /// <see cref="MultiBackendNet.PreferredBackend"/> / <see cref="MultiBackendNet.PreferredTarget"/>
    /// remain a separate request axis.
    /// </para>
    /// <para>
    /// Single-backend nets (<see cref="OpenCVForUnity.Extensions.Worker.DnnModule.OpenCVDnnInferenceNet"/>,
    /// <see cref="SentisInferenceNet"/>) do not expose this discriminator; their wrapper family is implied by type.
    /// </para>
    /// </remarks>
    public enum InferenceFrameworkKind
    {
        /// <summary>
        /// Framework has not been selected yet (before
        /// <see cref="MultiBackendNet.SetPreferableBackend"/>).
        /// </summary>
        Unknown = 0,

        /// <summary>
        /// OpenCV DNN path after <see cref="MultiBackendNet.SetPreferableBackend"/> with an OpenCV
        /// <c>DNN_BACKEND_*</c> id (inner <see cref="OpenCVForUnity.Extensions.Worker.DnnModule.OpenCVDnnInferenceNet"/>).
        /// </summary>
        OpenCvDnn = 1,

        /// <summary>
        /// Sentis path after <see cref="MultiBackendNet.SetPreferableBackend"/> with
        /// <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/> (or
        /// <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_INFERENCE_ENGINE"/>; same value)
        /// (inner <see cref="SentisInferenceNet"/>).
        /// </summary>
        UnitySentis = 2,
    }
}
