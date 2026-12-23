using System;

namespace OpenCVForUnity.UnityIntegration.Worker.DnnModule
{
    /// <summary>
    /// Helpers for mapping <see cref="InferenceFrameworkSelectionKind"/> to
    /// <see cref="InferenceFrameworkKind"/> and UI labels.
    /// </summary>
    /// <remarks>
    /// <see cref="GetSelectionValuesInEnumOrder"/> is the source of truth for runtime Dropdown options.
    /// Callers should resolve a Dropdown index through that array rather than casting the index to
    /// <see cref="InferenceFrameworkSelectionKind"/>.
    /// </remarks>
    public static class InferenceFrameworkUtils
    {
        // Public Methods
        /// <summary>
        /// Returns the inference framework selections that are available at runtime, in enum declaration order.
        /// </summary>
        /// <remarks>
        /// When <see cref="OpenCVForUnityEnv.IsSentisIntegrationAvailable"/> is <see langword="true"/>,
        /// returns <see cref="InferenceFrameworkSelectionKind.OpenCvDnn"/> then
        /// <see cref="InferenceFrameworkSelectionKind.UnitySentis"/>.
        /// Otherwise returns only <see cref="InferenceFrameworkSelectionKind.OpenCvDnn"/>.
        /// </remarks>
        public static InferenceFrameworkSelectionKind[] GetSelectionValuesInEnumOrder()
        {
            if (OpenCVForUnityEnv.IsSentisIntegrationAvailable)
            {
                return new[]
                {
                    InferenceFrameworkSelectionKind.OpenCvDnn,
                    InferenceFrameworkSelectionKind.UnitySentis,
                };
            }

            return new[] { InferenceFrameworkSelectionKind.OpenCvDnn };
        }

        /// <summary>
        /// Converts a UI selection to the corresponding runtime <see cref="InferenceFrameworkKind"/>.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown when <paramref name="selection"/> is not a known <see cref="InferenceFrameworkSelectionKind"/> value.
        /// </exception>
        public static InferenceFrameworkKind ToFrameworkKind(InferenceFrameworkSelectionKind selection)
        {
            switch (selection)
            {
                case InferenceFrameworkSelectionKind.OpenCvDnn:
                    return InferenceFrameworkKind.OpenCvDnn;
                case InferenceFrameworkSelectionKind.UnitySentis:
                    return InferenceFrameworkKind.UnitySentis;
                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(selection),
                        selection,
                        "Unknown inference framework selection kind.");
            }
        }

        /// <summary>
        /// Converts a runtime <see cref="InferenceFrameworkKind"/> to a UI
        /// <see cref="InferenceFrameworkSelectionKind"/>.
        /// </summary>
        /// <returns>
        /// <see langword="true"/> when <paramref name="framework"/> maps to a UI selection;
        /// <see langword="false"/> for <see cref="InferenceFrameworkKind.Unknown"/> and unknown values.
        /// </returns>
        public static bool TryToSelectionKind(
            InferenceFrameworkKind framework,
            out InferenceFrameworkSelectionKind selection)
        {
            switch (framework)
            {
                case InferenceFrameworkKind.OpenCvDnn:
                    selection = InferenceFrameworkSelectionKind.OpenCvDnn;
                    return true;
                case InferenceFrameworkKind.UnitySentis:
                    selection = InferenceFrameworkSelectionKind.UnitySentis;
                    return true;
                default:
                    selection = default;
                    return false;
            }
        }

        /// <summary>
        /// Returns a short display label for <paramref name="selection"/>.
        /// </summary>
        public static string GetSelectionDisplayName(InferenceFrameworkSelectionKind selection)
        {
            switch (selection)
            {
                case InferenceFrameworkSelectionKind.OpenCvDnn:
                    return "OpenCV DNN";
                case InferenceFrameworkSelectionKind.UnitySentis:
                    return "Unity Sentis";
                default:
                    return selection.ToString();
            }
        }
    }
}
