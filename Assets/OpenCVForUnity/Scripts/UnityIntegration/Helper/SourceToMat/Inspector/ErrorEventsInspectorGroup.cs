using System;
using UnityEngine;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat
{
    /// <summary>
    /// Inspector foldout grouping error UnityEvents for <see cref="SourceToMatHelperBase"/>.
    /// </summary>
    [Serializable]
    public sealed class ErrorEventsInspectorGroup
    {
        [Tooltip("Invoked for expected runtime failures reported with SourceToMatErrorCode.")]
        public SourceToMatErrorUnityEvent OnErrorOccurred;
    }
}
