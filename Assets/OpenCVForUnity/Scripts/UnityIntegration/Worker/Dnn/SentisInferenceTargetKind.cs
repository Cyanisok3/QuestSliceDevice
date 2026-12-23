namespace OpenCVForUnity.UnityIntegration.Worker.DnnModule
{
    /// <summary>
    /// Unity Sentis runtime target kind for <see cref="MultiBackendNet.SetPreferableTarget"/>.
    /// </summary>
    /// <remarks>
    /// Underlying values are aligned with Sentis <c>BackendType</c> on supported runtimes
    /// (GPU Compute = 0, GPU Pixel = 1, CPU = 2) so Inspector enum indices match Example Dropdowns.
    /// Runtime Dropdown option order follows <see cref="SentisInferenceUtils.GetTargetValuesInEnumOrder"/>
    /// (<c>BackendType</c> numeric order). Runtime target ids for
    /// <see cref="MultiBackendNet.SetPreferableTarget"/> are obtained via
    /// <see cref="SentisInferenceUtils.ToTargetId"/>. Callers outside the main OpenCV for Unity assembly can use
    /// this enum without referencing Sentis types.
    /// </remarks>
    public enum SentisInferenceTargetKind
    {
        /// <summary>GPU compute backend.</summary>
        GPUCompute = 0,

        /// <summary>GPU pixel backend.</summary>
        GPUPixel = 1,

        /// <summary>CPU backend.</summary>
        CPU = 2,
    }
}
