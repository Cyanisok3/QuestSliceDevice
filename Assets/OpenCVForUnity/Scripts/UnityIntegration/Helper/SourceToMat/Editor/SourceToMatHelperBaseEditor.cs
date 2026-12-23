#if UNITY_EDITOR

using UnityEditor;
using UnityEngine;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat.Editor
{
    /// <summary>
    /// Custom Inspector for <see cref="SourceToMatHelperBase"/> and concrete helpers.
    /// </summary>
    /// <remarks>
    /// When <see cref="MultiSourceToMatHelper"/> is on the same GameObject, common settings
    /// (transform / output / tick), shared UnityEvent groups, and derived-frame settings are hidden
    /// so those values are owned on Multi only (Apply via ApplyCommonSettingsToActiveHelper /
    /// WireSharedUnityEvents).
    /// </remarks>
    [CustomEditor(typeof(SourceToMatHelperBase), true)]
    [CanEditMultipleObjects]
    public sealed class SourceToMatHelperBaseEditor : UnityEditor.Editor
    {
        // Constants
#if UNITY_6000_5_OR_NEWER
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
        private static readonly string[] HIDDEN_WHEN_MULTI_PROPERTY_NAMES =
        {
            "_commonSettings",
            "_lifecycleEvents",
            "_frameEvents",
            "_errorEvents",
            "_derivedFrames",
        };

        // Public Methods
        /// <summary>
        /// Draws the helper inspector, hiding Multi-owned common / event / derived fields when managed by Multi.
        /// </summary>
        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            bool hideMultiOwnedFields = ShouldHideMultiOwnedFields();

            SerializedProperty iterator = serializedObject.GetIterator();
            bool enterChildren = true;
            while (iterator.NextVisible(enterChildren))
            {
                enterChildren = false;

                if (iterator.propertyPath == "m_Script")
                {
                    using (new EditorGUI.DisabledScope(true))
                    {
                        EditorGUILayout.PropertyField(iterator, true);
                    }

                    continue;
                }

                if (hideMultiOwnedFields && IsHiddenWhenMultiProperty(iterator.name))
                {
                    continue;
                }

                if (iterator.name == "_commonSettings")
                {
                    SourceToMatInspectorDrawing.DrawCommonSettingsChildren(iterator);
                    continue;
                }

                if (iterator.name == "_sourceSettings")
                {
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("Source", EditorStyles.boldLabel);
                    SourceToMatInspectorDrawing.DrawPropertyChildrenFlat(iterator);
                    continue;
                }

                EditorGUILayout.PropertyField(iterator, true);
            }

            if (hideMultiOwnedFields)
            {
                EditorGUILayout.HelpBox(
                    "Common settings (transform / output / tick), UnityEvents, and derived-frame settings " +
                    "are owned by MultiSourceToMatHelper on this GameObject. Edit them there.",
                    MessageType.Info);
            }

            serializedObject.ApplyModifiedProperties();
        }

        private bool ShouldHideMultiOwnedFields()
        {
            for (int i = 0; i < targets.Length; i++)
            {
                Component component = targets[i] as Component;
                if (component == null)
                {
                    continue;
                }

                if (component.GetComponent<MultiSourceToMatHelper>() != null)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsHiddenWhenMultiProperty(string propertyName)
        {
            for (int i = 0; i < HIDDEN_WHEN_MULTI_PROPERTY_NAMES.Length; i++)
            {
                if (HIDDEN_WHEN_MULTI_PROPERTY_NAMES[i] == propertyName)
                {
                    return true;
                }
            }

            return false;
        }
    }
}

#endif
