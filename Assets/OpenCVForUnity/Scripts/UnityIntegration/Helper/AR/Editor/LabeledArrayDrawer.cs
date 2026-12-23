#if UNITY_EDITOR

using UnityEditor;
using UnityEngine;

namespace OpenCVForUnity.UnityIntegration.Helper.AR.Editor
{
    /// <summary>
    /// Draws array elements using labels from <see cref="LabeledArrayAttribute"/> instead of default index names.
    /// </summary>
    [CustomPropertyDrawer(typeof(LabeledArrayAttribute))]
    public class LabeledArrayDrawer : PropertyDrawer
    {
        // Public Methods
        /// <summary>
        /// Draws the property with a custom element label when the array index has a matching entry in <see cref="LabeledArrayAttribute.Labels"/>.
        /// </summary>
        /// <param name="position">Rectangle on screen to use for the property GUI.</param>
        /// <param name="property">The SerializedProperty to display.</param>
        /// <param name="label">Label of the property.</param>
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            string[] pathParts = property.propertyPath.Split('[', ']');
            if (pathParts.Length > 1 && int.TryParse(pathParts[1], out int pos) && pos < ((LabeledArrayAttribute)attribute).Labels.Length && ((LabeledArrayAttribute)attribute).Labels[pos] != null)
            {
                EditorGUI.PropertyField(position, property, new GUIContent(((LabeledArrayAttribute)attribute).Labels[pos]));
            }
            else
            {
                EditorGUI.PropertyField(position, property, label);
            }
        }
    }
}

#endif
