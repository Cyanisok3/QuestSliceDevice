#if UNITY_EDITOR

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace OpenCVForUnity.UnityIntegration.Helper.Source2Mat.Editor
{
    /// <summary>
    /// Property drawer for <see cref="OpenCVForUnityConditionalDisableInInspectorAttribute"/> that disables or hides fields in the Inspector.
    /// </summary>
    [CustomPropertyDrawer(typeof(OpenCVForUnityConditionalDisableInInspectorAttribute))]
    internal sealed class OpenCVForUnityConditionalDisableDrawer : PropertyDrawer
    {
        // Private Types
        private delegate bool DisableCondFunc(SerializedProperty prop, OpenCVForUnityConditionalDisableInInspectorAttribute attr);

        // Public Methods
        /// <summary>
        /// Draws the property as disabled or hidden according to the conditional attribute.
        /// </summary>
        /// <param name="position">Rectangle on screen to use for the property GUI.</param>
        /// <param name="property">The SerializedProperty to display.</param>
        /// <param name="label">Label of the property.</param>
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var attr = base.attribute as OpenCVForUnityConditionalDisableInInspectorAttribute;
            var condProp = property.serializedObject.FindProperty(attr.VariableName);
            if (condProp == null)
            {
                EngineLog.LogError($"Not found '{attr.VariableName}' property");
                EditorGUI.PropertyField(position, property, label, true);
            }

            var isDisable = IsDisable(attr, condProp);
            if (attr.ConditionalInvisible && isDisable)
            {
                return;
            }

            isDisable = (isDisable) ? isDisable : (attr.RuntimeDisable && EditorApplication.isPlayingOrWillChangePlaymode);

            EditorGUI.BeginDisabledGroup(isDisable);
            EditorGUI.PropertyField(position, property, label, true);
            EditorGUI.EndDisabledGroup();
        }

        /// <summary>
        /// Returns zero height when the field is conditionally invisible; otherwise the default property height.
        /// </summary>
        /// <param name="property">The SerializedProperty whose height is requested.</param>
        /// <param name="label">Label of the property.</param>
        /// <returns>The property height, or a negative spacing value when invisible.</returns>
        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            var attr = base.attribute as OpenCVForUnityConditionalDisableInInspectorAttribute;
            var prop = property.serializedObject.FindProperty(attr.VariableName);
            if (attr.ConditionalInvisible && IsDisable(attr, prop))
            {
                return -EditorGUIUtility.standardVerticalSpacing;
            }
            return EditorGUI.GetPropertyHeight(property, true);
        }

        // Private Methods
        /// <summary>
        /// Evaluates whether the property should be disabled from the referenced member and attribute settings.
        /// </summary>
        /// <param name="attr">The conditional-disable attribute.</param>
        /// <param name="prop">The referenced SerializedProperty, or <see langword="null"/> if not found.</param>
        /// <returns><see langword="true"/> when the field should be treated as disabled.</returns>
        private bool IsDisable(OpenCVForUnityConditionalDisableInInspectorAttribute attr, SerializedProperty prop)
        {
            if (!_disableCondFuncMap.TryGetValue(attr.VariableType, out DisableCondFunc disableCondFunc))
            {
                EngineLog.LogError($"{attr.VariableType} type is not supported");
                return false;
            }
            return disableCondFunc(prop, attr);
        }

        // Private Fields
        private Dictionary<Type, DisableCondFunc> _disableCondFuncMap = new Dictionary<Type, DisableCondFunc>() {
            { typeof(bool), (prop, attr) => {return attr.TrueThenDisable ? !prop.boolValue : prop.boolValue;} },
            { typeof(string), (prop, attr) => {return attr.TrueThenDisable ? prop.stringValue == attr.ComparedStr : prop.stringValue != attr.ComparedStr;} },
            { typeof(int), (prop, attr) => {

                if (attr.ComparisonType == OpenCVForUnityConditionalDisableInInspectorComparisonType.FlagMatch)
                {
                    int propValue = prop.intValue;
                    return attr.TrueThenDisable ? (propValue & attr.ComparedInt) != 0 : (propValue & attr.ComparedInt) == 0;
                }

                return attr.TrueThenDisable ? prop.intValue == attr.ComparedInt : prop.intValue != attr.ComparedInt;

            } },
            { typeof(float), (prop, attr) => {return attr.TrueThenDisable ? prop.floatValue <= attr.ComparedFloat : prop.floatValue > attr.ComparedFloat;} }
        };
    }
}

#endif
