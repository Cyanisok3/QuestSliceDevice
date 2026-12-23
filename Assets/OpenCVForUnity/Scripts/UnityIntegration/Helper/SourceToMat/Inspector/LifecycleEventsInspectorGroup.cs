using System;
using UnityEngine;
using UnityEngine.Events;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat
{
    /// <summary>
    /// Inspector foldout grouping lifecycle UnityEvents for <see cref="SourceToMatHelperBase"/>.
    /// </summary>
    [Serializable]
    public sealed class LifecycleEventsInspectorGroup
    {
        [Tooltip("Invoked when initialization completes and playback state (Ready / Playing / Paused) is established.")]
        public UnityEvent OnInitialized;

        [Tooltip("Invoked when ReleaseAsync completes. Not raised by Dispose or DisposeAsync.")]
        public UnityEvent OnReleased;

        [Tooltip("Invoked when Dispose or DisposeAsync completes. Not raised by ReleaseAsync.")]
        public UnityEvent OnDisposed;
    }
}
