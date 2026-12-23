#if UNITY_EDITOR

using UnityEngine;

namespace OpenCVForUnity.UnityIntegration.Helper.AR.Editor
{
    /// <summary>
    /// Supplies custom X/Y labels for <see cref="Vector2"/> fields in the Unity Inspector (used with <see cref="LabeledVector2Drawer"/>).
    /// </summary>
    public class LabeledVector2Attribute : PropertyAttribute
    {
        // Public Properties
        /// <summary>
        /// Gets the labels for the X and Y components.
        /// </summary>
        public string[] Labels { get; }

        // Constructors
        /// <summary>
        /// Creates an attribute with labels for the X and Y components.
        /// </summary>
        /// <param name="xLabel">Label for the X component.</param>
        /// <param name="yLabel">Label for the Y component.</param>
        public LabeledVector2Attribute(string xLabel, string yLabel)
        {
            Labels = new string[] { xLabel, yLabel };
        }
    }
}

#endif
