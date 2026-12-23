#if UNITY_EDITOR

using UnityEditor;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat.Editor
{
    /// <summary>
    /// Shared Inspector drawing helpers for <see cref="SourceToMatHelperBase"/> and
    /// <see cref="MultiSourceToMatHelper"/> custom editors.
    /// </summary>
    internal static class SourceToMatInspectorDrawing
    {
        /// <summary>
        /// Draws <see cref="SourceToMatCommonInspectorSettings"/> children with Transform / Output / Tick section labels.
        /// </summary>
        /// <param name="commonSettingsProp">Serialized <c>_commonSettings</c> property.</param>
        public static void DrawCommonSettingsChildren(SerializedProperty commonSettingsProp)
        {
            if (commonSettingsProp == null)
            {
                return;
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Transform", EditorStyles.boldLabel);
            DrawChildProperty(commonSettingsProp, "Rotate90Degree");
            DrawChildProperty(commonSettingsProp, "FlipVertical");
            DrawChildProperty(commonSettingsProp, "FlipHorizontal");

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Output", EditorStyles.boldLabel);
            DrawChildProperty(commonSettingsProp, "OutputColorFormat");
            DrawChildProperty(commonSettingsProp, "InitTimeoutMs");

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Tick", EditorStyles.boldLabel);
            DrawChildProperty(commonSettingsProp, "AutoTick");
        }

        /// <summary>
        /// Draws visible children of a serialized parent without the parent foldout label.
        /// </summary>
        /// <param name="parentProp">Parent serialized property.</param>
        public static void DrawPropertyChildrenFlat(SerializedProperty parentProp)
        {
            if (parentProp == null)
            {
                return;
            }

            SerializedProperty iterator = parentProp.Copy();
            SerializedProperty end = parentProp.GetEndProperty();
            bool enterChildren = true;
            while (iterator.NextVisible(enterChildren) && !SerializedProperty.EqualContents(iterator, end))
            {
                enterChildren = false;
                EditorGUILayout.PropertyField(iterator, true);
            }
        }

        private static void DrawChildProperty(SerializedProperty parent, string childName)
        {
            SerializedProperty child = parent.FindPropertyRelative(childName);
            if (child == null)
            {
                return;
            }

            EditorGUILayout.PropertyField(child, true);
        }
    }
}

#endif
