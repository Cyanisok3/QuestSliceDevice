using System;
using UnityEngine;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat
{
    /// <summary>
    /// Inspector foldout grouping derived frame settings and layout-changed event wiring.
    /// </summary>
    [Serializable]
    public sealed class DerivedFrameInspectorGroup
    {
        [Tooltip("Invoked when a registered derived frame layout changes after initialization.")]
        public DerivedFrameLayoutChangedUnityEvent OnDerivedFrameLayoutChanged;

        [Tooltip("Optional derived frame settings registered on the wrapped source. Empty = source layer only.")]
        public DerivedFrameInspectorSettings[] Settings = Array.Empty<DerivedFrameInspectorSettings>();
    }
}
