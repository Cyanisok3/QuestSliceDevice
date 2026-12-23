namespace OpenCVForUnity.UnityIntegration.Worker.DnnModule
{
    /// <summary>
    /// UI selection kind for the inference framework (OpenCV DNN versus Unity Sentis).
    /// </summary>
    /// <remarks>
    /// Intended for Inspector fields and runtime Dropdowns. Does not include
    /// <see cref="InferenceFrameworkKind.Unknown"/>; an unselected state is not meaningful in UI.
    /// Dropdown option order and availability follow
    /// <see cref="InferenceFrameworkUtils.GetSelectionValuesInEnumOrder"/>.
    /// Convert to <see cref="InferenceFrameworkKind"/> with
    /// <see cref="InferenceFrameworkUtils.ToFrameworkKind"/> rather than casting:
    /// <see cref="InferenceFrameworkKind"/> reserves 0 for <see cref="InferenceFrameworkKind.Unknown"/>.
    /// </remarks>
    public enum InferenceFrameworkSelectionKind
    {
        /// <summary>OpenCV DNN path.</summary>
        OpenCvDnn = 0,

        /// <summary>Unity Sentis path.</summary>
        UnitySentis = 1,
    }
}
