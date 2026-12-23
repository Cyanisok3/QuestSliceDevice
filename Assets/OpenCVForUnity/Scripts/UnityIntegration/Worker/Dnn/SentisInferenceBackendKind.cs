namespace OpenCVForUnity.UnityIntegration.Worker.DnnModule
{
    /// <summary>
    /// Sentis inference backend discriminator for <see cref="MultiBackendNet.SetPreferableBackend"/>.
    /// </summary>
    /// <remarks>
    /// This is <b>not</b> Sentis <c>BackendType</c> (runtime device selection). Use
    /// <see cref="SentisInferenceTargetKind"/> with <see cref="MultiBackendNet.SetPreferableTarget"/> for that.
    /// </remarks>
    public enum SentisInferenceBackendKind
    {
        /// <summary>Sentis / Unity Inference Engine path.</summary>
        UnitySentis = SentisInferenceDnn.DNN_BACKEND_UNITY_SENTIS,
    }
}
