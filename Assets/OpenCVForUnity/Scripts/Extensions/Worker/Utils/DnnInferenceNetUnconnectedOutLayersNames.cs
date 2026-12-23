using System;
using System.Collections.Generic;

namespace OpenCVForUnity.Extensions.Worker.Utils
{
    /// <summary>
    /// Shared ordering contract for <see cref="DnnModule.IDnnInferenceNet.GetUnconnectedOutLayersNames"/> and
    /// <see cref="DnnModule.IDnnInferenceNet.Forward(System.Collections.Generic.List{CoreModule.Mat}, System.Collections.Generic.List{string})"/>.
    /// </summary>
    /// <remarks>
    /// Underlying inference engines may return unconnected output layer names in different orders.
    /// Implementations of <see cref="DnnModule.IDnnInferenceNet"/> must normalize names with
    /// <see cref="CreateSortedCopy"/> before caching or returning them so detectors can rely on a stable
    /// index mapping across backends and OpenCV versions.
    /// </remarks>
    public static class DnnInferenceNetUnconnectedOutLayersNames
    {
        /// <summary>
        /// Comparer used to sort output layer names and to validate <c>outBlobNames</c> in <see cref="DnnModule.IDnnInferenceNet.Forward"/>.
        /// </summary>
#if UNITY_6000_5_OR_NEWER
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
        public static readonly StringComparer LAYER_NAME_COMPARER = StringComparer.Ordinal;

        /// <summary>
        /// Returns a new list containing <paramref name="raw"/> sorted with <see cref="LAYER_NAME_COMPARER"/>.
        /// </summary>
        /// <param name="raw">Raw output layer names from an inference engine.</param>
        /// <returns>A new list sorted in ordinal order.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="raw"/> is null.</exception>
        public static List<string> CreateSortedCopy(List<string> raw)
        {
            if (raw == null)
            {
                throw new ArgumentNullException(nameof(raw));
            }

            var copy = new List<string>(raw);
            copy.Sort(LAYER_NAME_COMPARER);
            return copy;
        }

        /// <summary>
        /// Validates that <paramref name="outBlobNames"/> matches <paramref name="cached"/> in count and ordinal order.
        /// </summary>
        /// <param name="cached">Cached sorted names from <see cref="DnnModule.IDnnInferenceNet.GetUnconnectedOutLayersNames"/>.</param>
        /// <param name="outBlobNames">Output names passed to <see cref="DnnModule.IDnnInferenceNet.Forward"/>.</param>
        /// <param name="outBlobNamesParamName">Parameter name for <see cref="ArgumentException"/>.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="outBlobNames"/> is null.</exception>
        /// <exception cref="ArgumentException">Thrown when lists differ in count or order.</exception>
        /// <exception cref="InvalidOperationException">Thrown when <paramref name="cached"/> is null.</exception>
        public static void AssertMatchSorted(
            IReadOnlyList<string> cached,
            List<string> outBlobNames,
            string outBlobNamesParamName = "outBlobNames")
        {
            if (cached == null)
            {
                throw new InvalidOperationException("Internal error: sorted output names not cached.");
            }

            if (outBlobNames == null)
            {
                throw new ArgumentNullException(nameof(outBlobNames));
            }

            if (outBlobNames.Count != cached.Count)
            {
                throw new ArgumentException(
                    "outBlobNames count does not match GetUnconnectedOutLayersNames().",
                    outBlobNamesParamName);
            }

            for (int i = 0; i < outBlobNames.Count; i++)
            {
                if (!LAYER_NAME_COMPARER.Equals(outBlobNames[i], cached[i]))
                {
                    throw new ArgumentException(
                        "outBlobNames must match the list returned by GetUnconnectedOutLayersNames() in order (LAYER_NAME_COMPARER).",
                        outBlobNamesParamName);
                }
            }
        }
    }
}
