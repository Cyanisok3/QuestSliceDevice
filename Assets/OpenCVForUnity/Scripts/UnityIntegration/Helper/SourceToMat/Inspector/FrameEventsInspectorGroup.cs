using System;
using UnityEngine;
using UnityEngine.Events;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat
{
    /// <summary>
    /// Inspector foldout grouping frame delivery UnityEvents for <see cref="SourceToMatHelperBase"/>.
    /// </summary>
    [Serializable]
    public sealed class FrameEventsInspectorGroup
    {
        [Tooltip("Invoked at the end of each tick when DidUpdateThisFrame is true.")]
        public UnityEvent OnFrameMatUpdated;

        [Tooltip("Invoked when FrameMat layout (cols, rows, type) changes after initialization without a full release.")]
        public UnityEvent OnFrameMatLayoutChanged;
    }
}
