#if UNITY_EDITOR

using UnityEditor;
using UnityEngine;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat.Editor
{
    /// <summary>
    /// Custom Inspector for <see cref="MultiSourceToMatHelper"/>.
    /// </summary>
    /// <remarks>
    /// Draws helper kind, common settings, shared UnityEvents / derived-frame settings, and the Custom helper reference.
    /// Per-kind cache fields stay hidden (source-specific settings live on the child helper Inspector).
    /// In Edit mode, kind changes run Pull → replace → Push → common Apply via
    /// <see cref="MultiSourceToMatHelper.ApplyHelperKindInEditMode"/>. During Play mode, kind changes
    /// use <see cref="MultiSourceToMatHelper.RequestedHelperKind"/> / <see cref="MultiSourceToMatHelper.SwitchHelperAsync"/>
    /// only (no Edit-time <c>DestroyImmediate</c>).
    /// </remarks>
    [CustomEditor(typeof(MultiSourceToMatHelper))]
    [CanEditMultipleObjects]
    public sealed class MultiSourceToMatHelperEditor : UnityEditor.Editor
    {
        // Private Fields
        private SerializedProperty _helperKindProp;
        private SerializedProperty _customHelperComponentProp;
        private SerializedProperty _commonSettingsProp;
        private SerializedProperty _lifecycleEventsProp;
        private SerializedProperty _frameEventsProp;
        private SerializedProperty _errorEventsProp;
        private SerializedProperty _derivedFramesProp;

        // Unity Lifecycle Methods
        private void OnEnable()
        {
            _helperKindProp = serializedObject.FindProperty("_helperKind");
            _customHelperComponentProp = serializedObject.FindProperty("_customHelperComponent");
            _commonSettingsProp = serializedObject.FindProperty("_commonSettings");
            _lifecycleEventsProp = serializedObject.FindProperty("_lifecycleEvents");
            _frameEventsProp = serializedObject.FindProperty("_frameEvents");
            _errorEventsProp = serializedObject.FindProperty("_errorEvents");
            _derivedFramesProp = serializedObject.FindProperty("_derivedFrames");

            EnsureEditModeHelperAttached();
        }

        // Public Methods
        /// <summary>
        /// Draws the MultiSource inspector and applies Edit-mode helper swaps / common Apply.
        /// </summary>
        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            MultiSourceToMatHelper multi = (MultiSourceToMatHelper)target;
            bool isPlaying = EditorApplication.isPlayingOrWillChangePlaymode;

            if (isPlaying)
            {
                EditorGUILayout.HelpBox(
                    "Play mode: helper kind changes use SwitchHelperAsync. Stop Play to use Edit-time component swap.",
                    MessageType.Info);
            }

            DrawHelperKind(multi, isPlaying);
            DrawCustomHelperReference(multi, isPlaying);
            DrawCommonSettings();
            DrawSharedEvents();

            if (multi.RequestedHelperKind == MultiSourceHelperKind.Custom && multi.CustomHelperComponent == null)
            {
                EditorGUILayout.HelpBox(
                    "Assign Custom Helper Component, or choose a built-in Helper Kind.",
                    MessageType.Warning);
            }

            SourceToMatHelperBase activeHelper = multi.ActiveHelper;
            if (activeHelper != null)
            {
                EditorGUILayout.Space();
                EditorGUILayout.LabelField("Active Helper", EditorStyles.boldLabel);
                using (new EditorGUI.DisabledScope(true))
                {
                    EditorGUILayout.ObjectField("Component", activeHelper, typeof(SourceToMatHelperBase), true);
                }
            }
        }

        // Private Methods
        private void EnsureEditModeHelperAttached()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                return;
            }

            for (int i = 0; i < targets.Length; i++)
            {
                MultiSourceToMatHelper multi = targets[i] as MultiSourceToMatHelper;
                if (multi == null)
                {
                    continue;
                }

                if (multi.ActiveHelper != null)
                {
                    continue;
                }

                if (multi.RequestedHelperKind == MultiSourceHelperKind.Custom && multi.CustomHelperComponent == null)
                {
                    continue;
                }

                Undo.RecordObject(multi, "Attach MultiSource Helper");
                multi.ApplyHelperKindInEditMode(multi.RequestedHelperKind);
                EditorUtility.SetDirty(multi);
            }
        }

        private void DrawHelperKind(MultiSourceToMatHelper multi, bool isPlaying)
        {
            EditorGUILayout.LabelField("Helper Kind", EditorStyles.boldLabel);

            EditorGUI.BeginChangeCheck();
            MultiSourceHelperKind newKind = (MultiSourceHelperKind)EditorGUILayout.EnumPopup(
                new GUIContent("Requested Helper Kind", _helperKindProp != null ? _helperKindProp.tooltip : string.Empty),
                multi.RequestedHelperKind);
            if (!EditorGUI.EndChangeCheck())
            {
                return;
            }

            if (isPlaying)
            {
                // Property setter starts SwitchHelperAsync; do not DestroyImmediate in Play mode.
                for (int i = 0; i < targets.Length; i++)
                {
                    MultiSourceToMatHelper targetMulti = targets[i] as MultiSourceToMatHelper;
                    if (targetMulti != null)
                    {
                        targetMulti.RequestedHelperKind = newKind;
                    }
                }

                return;
            }

            for (int i = 0; i < targets.Length; i++)
            {
                MultiSourceToMatHelper targetMulti = targets[i] as MultiSourceToMatHelper;
                if (targetMulti == null)
                {
                    continue;
                }

                Undo.RecordObject(targetMulti, "Change MultiSource Helper Kind");
                targetMulti.ApplyHelperKindInEditMode(newKind);
                EditorUtility.SetDirty(targetMulti);
            }

            serializedObject.Update();
        }

        private void DrawCustomHelperReference(MultiSourceToMatHelper multi, bool isPlaying)
        {
            if (multi.RequestedHelperKind != MultiSourceHelperKind.Custom)
            {
                return;
            }

            EditorGUI.BeginChangeCheck();
            SourceToMatHelperBase newCustom = (SourceToMatHelperBase)EditorGUILayout.ObjectField(
                new GUIContent(
                    "Custom Helper Component",
                    _customHelperComponentProp != null ? _customHelperComponentProp.tooltip : string.Empty),
                multi.CustomHelperComponent,
                typeof(SourceToMatHelperBase),
                true);
            if (!EditorGUI.EndChangeCheck())
            {
                return;
            }

            for (int i = 0; i < targets.Length; i++)
            {
                MultiSourceToMatHelper targetMulti = targets[i] as MultiSourceToMatHelper;
                if (targetMulti == null)
                {
                    continue;
                }

                Undo.RecordObject(targetMulti, "Change MultiSource Custom Helper");
                targetMulti.CustomHelperComponent = newCustom;

                if (!isPlaying)
                {
                    targetMulti.ApplyHelperKindInEditMode(MultiSourceHelperKind.Custom);
                }

                EditorUtility.SetDirty(targetMulti);
            }

            serializedObject.Update();
        }

        private void DrawCommonSettings()
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Common Settings", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Shared across helper kinds. Applied to the active child on switch and before Initialize. " +
                "Matching child helper fields are hidden while MultiSourceToMatHelper is present.",
                MessageType.None);

            EditorGUI.BeginChangeCheck();
            SourceToMatInspectorDrawing.DrawCommonSettingsChildren(_commonSettingsProp);

            if (!EditorGUI.EndChangeCheck())
            {
                return;
            }

            serializedObject.ApplyModifiedProperties();
            ApplyCommonSettingsToAllTargets();
        }

        private void DrawSharedEvents()
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Events", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Wire shared UnityEvents here. Child helper event fields are hidden while MultiSourceToMatHelper is present.",
                MessageType.None);

            EditorGUI.BeginChangeCheck();
            EditorGUILayout.PropertyField(_lifecycleEventsProp, true);
            EditorGUILayout.PropertyField(_frameEventsProp, true);
            EditorGUILayout.PropertyField(_errorEventsProp, true);

            // Match SourceToMatHelperBase: [Header("Derived Frames [Optional]")] then the group foldout.
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Derived Frames [Optional]", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Shared across helper kinds. Applied to the active child on switch and before Initialize. " +
                "Child helper derived-frame fields are hidden while MultiSourceToMatHelper is present.",
                MessageType.None);
            EditorGUILayout.PropertyField(_derivedFramesProp, true);

            if (!EditorGUI.EndChangeCheck())
            {
                return;
            }

            serializedObject.ApplyModifiedProperties();
            ApplyCommonSettingsToAllTargets();
        }

        private void ApplyCommonSettingsToAllTargets()
        {
            for (int i = 0; i < targets.Length; i++)
            {
                MultiSourceToMatHelper targetMulti = targets[i] as MultiSourceToMatHelper;
                if (targetMulti == null)
                {
                    continue;
                }

                targetMulti.ApplyCommonSettingsToActiveHelper();
                EditorUtility.SetDirty(targetMulti);
            }
        }
    }
}

#endif
