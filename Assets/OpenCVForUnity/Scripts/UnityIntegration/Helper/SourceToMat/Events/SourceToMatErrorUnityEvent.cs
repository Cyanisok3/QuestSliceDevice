using System;
using OpenCVForUnity.Extensions.SourceToMat;
using UnityEngine.Events;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat
{
    /// <summary>
    /// UnityEvent carrying a <see cref="SourceToMatErrorCode"/> and an optional message from SourceToMat helpers.
    /// </summary>
    [Serializable]
    public class SourceToMatErrorUnityEvent : UnityEvent<SourceToMatErrorCode, string> { }
}
