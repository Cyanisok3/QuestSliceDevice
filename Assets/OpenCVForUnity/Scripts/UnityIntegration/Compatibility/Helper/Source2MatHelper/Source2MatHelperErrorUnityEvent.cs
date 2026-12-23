using System;
using UnityEngine.Events;

namespace OpenCVForUnity.UnityIntegration.Helper.Source2Mat
{
    /// <summary>
    /// UnityEvent carrying a <see cref="Source2MatHelperErrorCode"/> and an optional message from <see cref="ISource2MatHelper"/> helpers.
    /// </summary>
    [Serializable]
    [Obsolete("Use SourceToMatErrorUnityEvent instead.", false)]
    public class Source2MatHelperErrorUnityEvent : UnityEvent<Source2MatHelperErrorCode, string> { }
}
