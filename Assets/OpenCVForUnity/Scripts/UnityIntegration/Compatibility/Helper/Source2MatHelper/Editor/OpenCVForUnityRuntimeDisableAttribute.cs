#if UNITY_EDITOR

using UnityEditor;
using UnityEngine;

namespace OpenCVForUnity.UnityIntegration.Helper.Source2Mat.Editor
{
    /// <summary>
    /// Marks a field to be read-only in the Inspector while Play mode is active or about to start.
    /// </summary>
    public class OpenCVForUnityRuntimeDisableAttribute : PropertyAttribute
    {
    }

    /// <summary>
    /// Draws <see cref="OpenCVForUnityRuntimeDisableAttribute"/> fields as disabled during Play mode.
    /// </summary>
    [CustomPropertyDrawer(typeof(OpenCVForUnityRuntimeDisableAttribute))]
    public class OpenCVForUnityRuntimeDisableDrawer : PropertyDrawer
    {
        // Public Methods
        /// <summary>
        /// Draws the property disabled when Play mode is active or about to change.
        /// </summary>
        public override void OnGUI(Rect aPosition, SerializedProperty aProperty, GUIContent aLabel)
        {
            EditorGUI.BeginDisabledGroup(EditorApplication.isPlayingOrWillChangePlaymode);
            EditorGUI.PropertyField(aPosition, aProperty, aLabel, true);
            EditorGUI.EndDisabledGroup();
        }

        /// <summary>
        /// Returns the default property height.
        /// </summary>
        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return EditorGUI.GetPropertyHeight(property, true);
        }
    }
}

#endif
