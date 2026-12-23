#if UNITY_EDITOR

using System;
using UnityEngine;

namespace OpenCVForUnity.UnityIntegration.Helper.Source2Mat.Editor
{
    // Enums
    /// <summary>
    /// Comparison mode for <see cref="OpenCVForUnityConditionalDisableInInspectorAttribute"/> int conditions.
    /// </summary>
    public enum OpenCVForUnityConditionalDisableInInspectorComparisonType
    {
        ExactMatch,
        FlagMatch
    }

    /// <summary>
    /// Disables or hides an Inspector field based on another serialized member's value.
    /// </summary>
    public partial class OpenCVForUnityConditionalDisableInInspectorAttribute : PropertyAttribute
    {
        // Public Fields
        public readonly string VariableName;
        public readonly Type VariableType;
        public readonly bool TrueThenDisable;
        public readonly bool ConditionalInvisible;
        public readonly bool RuntimeDisable;
        public OpenCVForUnityConditionalDisableInInspectorComparisonType ComparisonType;

        public readonly string ComparedStr;
        public readonly int ComparedInt;
        public readonly float ComparedFloat;

        // Constructors
        private OpenCVForUnityConditionalDisableInInspectorAttribute(string variableName, Type variableType, bool trueThenDisable = false, bool conditionalInvisible = false, bool runtimeDisable = false, OpenCVForUnityConditionalDisableInInspectorComparisonType comparisonType = OpenCVForUnityConditionalDisableInInspectorComparisonType.ExactMatch)
        {
            VariableName = variableName;
            VariableType = variableType;
            TrueThenDisable = trueThenDisable;
            ConditionalInvisible = conditionalInvisible;
            RuntimeDisable = runtimeDisable;
            ComparisonType = comparisonType;
        }

        /// <summary>
        /// Disables the field when the named <see cref="bool"/> member matches <paramref name="trueThenDisable"/>.
        /// </summary>
        public OpenCVForUnityConditionalDisableInInspectorAttribute(string boolVariableName, bool trueThenDisable = false, bool conditionalInvisible = false, bool runtimeDisable = false)
        : this(boolVariableName, typeof(bool), trueThenDisable, conditionalInvisible, runtimeDisable) { }

        /// <summary>
        /// Disables the field based on a <see cref="string"/> equality comparison.
        /// </summary>
        public OpenCVForUnityConditionalDisableInInspectorAttribute(string strVariableName, string comparedStr, bool notEqualThenEnable = false, bool conditionalInvisible = false, bool runtimeDisable = false)
        : this(strVariableName, comparedStr.GetType(), notEqualThenEnable, conditionalInvisible, runtimeDisable)
        {
            ComparedStr = comparedStr;
        }

        /// <summary>
        /// Disables the field based on an <see cref="int"/> comparison.
        /// </summary>
        public OpenCVForUnityConditionalDisableInInspectorAttribute(string intVariableName, int comparedInt, bool notEqualThenEnable = false, bool conditionalInvisible = false, bool runtimeDisable = false, OpenCVForUnityConditionalDisableInInspectorComparisonType comparisonType = OpenCVForUnityConditionalDisableInInspectorComparisonType.ExactMatch)
        : this(intVariableName, comparedInt.GetType(), notEqualThenEnable, conditionalInvisible, runtimeDisable, comparisonType)
        {
            ComparedInt = comparedInt;
        }

        /// <summary>
        /// Disables the field based on a <see cref="float"/> threshold comparison.
        /// </summary>
        public OpenCVForUnityConditionalDisableInInspectorAttribute(string floatVariableName, float comparedFloat, bool greaterThanComparedThenEnable = true, bool conditionalInvisible = false, bool runtimeDisable = false)
        : this(floatVariableName, comparedFloat.GetType(), greaterThanComparedThenEnable, conditionalInvisible, runtimeDisable)
        {
            ComparedFloat = comparedFloat;
        }
    }
}

#endif
