#if UNITY_EDITOR

using UnityEngine;

namespace OpenCVForUnity.UnityIntegration.Helper.AR.Editor
{
    /// <summary>
    /// Assigns per-element labels to array fields in the Unity Inspector (used with <see cref="LabeledArrayDrawer"/>).
    /// </summary>
    public class LabeledArrayAttribute : PropertyAttribute
    {
        // Public Properties
        /// <summary>
        /// Gets the label for each array element index.
        /// </summary>
        public string[] Labels { get; }

        // Constructors
        /// <summary>
        /// Creates an attribute with one label per array element.
        /// </summary>
        /// <param name="labels">Labels indexed by array position.</param>
        public LabeledArrayAttribute(params string[] labels)
        {
            Labels = labels;
        }
    }
}

#endif
