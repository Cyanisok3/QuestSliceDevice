using System;
using UnityEngine.Events;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat
{
    /// <summary>
    /// UnityEvent invoked when a derived frame layout changes after initialization.
    /// </summary>
    [Serializable]
    public class DerivedFrameLayoutChangedUnityEvent : UnityEvent<string> { }
}
