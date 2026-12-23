using System.Threading;
using OpenCVForUnity.Extensions.SourceToMat;
using UnityEngine;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat
{
    /// <summary>
    /// Unity-specific SourceToMat integration notes and strict main-thread affinity for
    /// <see cref="Helpers.SourceToMatHelperBase"/> components.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This type is the single reference for custom Unity <see cref="Extensions.SourceToMat.Grabbers.IFrameGrabber"/>
    /// implementations. Shared marshaling and host-loop primitives live in
    /// <see cref="SourceToMatHostMarshaling"/> and <see cref="SourceToMatHostWait"/> (Extensions); this type adds
    /// Unity player-loop guidance and product grabber references.
    /// </para>
    /// <para>
    /// <b>Two layers after <c>ConfigureAwait(false)</c>:</b> Layer 1 marshaling and Layer 2 player-loop ticks via
    /// <see cref="SourceToMatHostMarshaling"/> and <see cref="SourceToMatHostWait"/>. Unity examples: bare
    /// <see cref="Task.Yield"/> does not advance <c>VideoPlayer.isPrepared</c> or
    /// <see cref="WebCamTexture.didUpdateThisFrame"/>.
    /// </para>
    /// <para>
    /// <b>Wait loops:</b> Use <see cref="SourceToMatHostWait.WaitUntilOnHostLoopAsync"/> (contract:
    /// <see cref="SourceToMatWait"/>). Domain-specific outer retries (for example
    /// <see cref="Grabbers.AsyncGPUReadbackOpenWait"/> when
    /// <see cref="UnityEngine.Rendering.AsyncGPUReadbackRequest.hasError"/> is still true) may wrap HostWait calls;
    /// do not use <see cref="Extensions.SourceToMat.InitTimeoutBudget.Token"/> alone as the loop condition.
    /// </para>
    /// <para>
    /// <b><see cref="Helpers.SourceToMatHelperBase"/> (strict affinity):</b> capture
    /// <see cref="Thread.ManagedThreadId"/> and <see cref="SynchronizationContext.Current"/> in
    /// <see cref="MonoBehaviour.OnEnable"/> and use <see cref="IsUnityMainThreadAffinity"/> for UnityEvent
    /// bridging. That check is strict (thread id and captured context) so <c>ConfigureAwait(false)</c>
    /// continuations on the same thread still defer to the next <see cref="MonoBehaviour.Update"/>. Do not use
    /// <see cref="SourceToMatSynchronizationContextScope"/> for <see cref="Helpers.SourceToMatHelperBase"/> event
    /// bridging. Grabbers use thread-id-first marshaling via <see cref="SourceToMatHostMarshaling"/> (capture in the
    /// constructor on the Unity main thread).
    /// </para>
    /// <para>
    /// <b>Open wait strategies (inside <see cref="SourceToMatSynchronizationContextScope"/>):</b>
    /// </para>
    /// <list type="bullet">
    /// <item><description>
    /// <b>Strategy A — Unity events + <see cref="TaskCompletionSource{TResult}"/></b> when Unity signals progress
    /// (<c>prepareCompleted</c>, <c>frameReady</c>, GPU readback callbacks).
    /// </description></item>
    /// <item><description>
    /// <b>Strategy B — Polling + <see cref="SourceToMatHostWait"/></b> when only per-frame flags exist (for
    /// example <see cref="WebCamTexture.didUpdateThisFrame"/>).
    /// </description></item>
    /// <item><description>
    /// <b>Hybrid:</b> Strategy A for most waits, plus Strategy B where events are unreliable (for example
    /// post-pause settle ticks in <see cref="Grabbers.UnityVideoPlayerOpenWait.WaitForPostPauseSettleAsync"/>).
    /// </description></item>
    /// </list>
    /// <para>
    /// <b>OpenAsync skeleton (player-loop grabbers):</b>
    /// </para>
    /// <list type="number">
    /// <item><description>
    /// <c>await SourceToMatHostMarshaling.EnsureCapturedMainThreadAsync</c> (Layer 1).
    /// </description></item>
    /// <item><description>
    /// <c>hostLoopContext = SourceToMatHostMarshaling.ResolveCapturedSynchronizationContext(mainThreadId,
    /// capturedContext)</c>.
    /// </description></item>
    /// <item><description>
    /// <c>using (new SourceToMatSynchronizationContextScope(hostLoopContext))</c> around the full Open body (Layer 2).
    /// </description></item>
    /// <item><description>
    /// Inside the scope, Strategy A/B/Hybrid waits via <see cref="SourceToMatHostWait"/> or product OpenWait helpers.
    /// </description></item>
    /// <item><description>
    /// Complete <c>OpenAsync</c> only when the first <c>TryGrab</c> can succeed immediately.
    /// </description></item>
    /// </list>
    /// <para>
    /// <b>Product references:</b>
    /// <see cref="Grabbers.UnityVideoPlayerFrameGrabber.OpenAsync"/> and
    /// <see cref="Grabbers.UnityVideoPlayerOpenWait"/> (VideoPlayer);
    /// WebCam grabbers (permission via <see cref="Extensions.SourceToMat.InitTimeoutBudget.RunOutsideTimeoutAsync"/>
    /// + <see cref="Grabbers.WebCamTextureGrabberUtils.WaitForCameraPermissionAsync"/>, then
    /// <c>didUpdateThisFrame</c> polling);
    /// <see cref="Grabbers.AsyncGPUReadbackFrameGrabber.OpenAsync"/> with
    /// <see cref="Grabbers.AsyncGPUReadbackRenderTextureCreateWait"/> and
    /// <see cref="Grabbers.AsyncGPUReadbackOpenWait"/>.
    /// </para>
    /// <para>
    /// <c>CloseAsync</c>: return <see cref="SourceToMatHostMarshaling.RunOnCapturedMainThreadAsync"/> with a
    /// synchronous <c>CloseInternal</c> (see <see cref="Grabbers.UnityVideoPlayerFrameGrabber"/> and
    /// <see cref="Grabbers.AsyncGPUReadbackFrameGrabber"/>). Scope is not required for close.
    /// </para>
    /// <para>
    /// <b>Custom Unity <see cref="Extensions.SourceToMat.Grabbers.IFrameGrabber"/> checklist:</b>
    /// </para>
    /// <list type="number">
    /// <item><description>
    /// Follow the OpenAsync skeleton above. Resolve context before Scope; do not pass the raw captured context when
    /// <c>ConfigureAwait(false)</c> may have run.
    /// </description></item>
    /// <item><description>
    /// Prefer product OpenWait helpers: <see cref="Grabbers.UnityVideoPlayerOpenWait"/>,
    /// <see cref="Grabbers.AsyncGPUReadbackRenderTextureCreateWait"/>,
    /// <see cref="Grabbers.AsyncGPUReadbackOpenWait"/>.
    /// </description></item>
    /// <item><description>
    /// Keep <see cref="Extensions.SourceToMat.InitTimeoutBudget.RunOutsideTimeoutAsync"/> inside the same
    /// <see cref="SourceToMatSynchronizationContextScope"/> as the rest of Open (for example WebCam permission wait).
    /// </description></item>
    /// <item><description>
    /// Do not use <c>ConfigureAwait(false)</c> on awaits inside <c>RunOutsideTimeoutAsync</c> callbacks or grabber
    /// <c>OpenAsync</c>; WebGL continuations after long host waits may not resume on the Unity synchronization
    /// context otherwise.
    /// </description></item>
    /// <item><description>
    /// Complete <c>OpenAsync</c> only after the first <c>TryGrab</c> can succeed immediately, so callers avoid
    /// extra player-loop waits in <see cref="Extensions.SourceToMat.Core.MatSourceBase.WaitForFirstFrameAsync"/>.
    /// </description></item>
    /// </list>
    /// <para>
    /// <b>Anti-patterns:</b>
    /// </para>
    /// <list type="bullet">
    /// <item><description>
    /// Layer 1 / Scope / bare <see cref="Task.Yield"/> mistakes (see <see cref="SourceToMatHostMarshaling"/>).
    /// </description></item>
    /// <item><description>
    /// Waiting on <c>frameReady</c> alone after pause/seek when post-pause player-loop tick counts are required.
    /// </description></item>
    /// <item><description>
    /// Calling Unity APIs from diagnostic code on paths where <see cref="SynchronizationContext.Current"/> is not the
    /// Unity context.
    /// </description></item>
    /// </list>
    /// </remarks>
    public static class SourceToMatUnityMainThreadUtils
    {
        /// <summary>
        /// Returns whether the current execution has Unity main-thread affinity for the captured
        /// thread id and <see cref="SynchronizationContext"/>.
        /// </summary>
        /// <remarks>
        /// <para>
        /// <b><see cref="Helpers.SourceToMatHelperBase"/> UnityEvent bridging only.</b> Do not use this for grabber
        /// <c>OpenAsync</c> player-loop waits.
        /// </para>
        /// <para>
        /// After <c>ConfigureAwait(false)</c>, continuations may run on the same managed thread id with a
        /// different <see cref="SynchronizationContext.Current"/>. In that case this method returns
        /// <see langword="false"/> even when <see cref="Thread.ManagedThreadId"/> matches, so
        /// <see cref="Helpers.SourceToMatHelperBase"/> events defer to the next <see cref="MonoBehaviour.Update"/>.
        /// </para>
        /// <para>
        /// Grabber marshaling uses <see cref="SourceToMatHostMarshaling.IsCapturedMainThreadId"/> via
        /// <see cref="SourceToMatHostMarshaling.RunOnCapturedMainThreadAsync"/> and
        /// <see cref="SourceToMatHostMarshaling.EnsureCapturedMainThreadAsync"/> (Layer 1 only). When
        /// <paramref name="mainThreadContext"/> is <see langword="null"/>, only
        /// <see cref="Thread.ManagedThreadId"/> is compared.
        /// </para>
        /// </remarks>
        /// <param name="mainThreadId">Managed thread id captured on the Unity main thread.</param>
        /// <param name="mainThreadContext">
        /// Synchronization context captured on the Unity main thread; may be <see langword="null"/>.
        /// </param>
        /// <returns>
        /// <see langword="true"/> when the caller has main-thread affinity; otherwise <see langword="false"/>.
        /// </returns>
        public static bool IsUnityMainThreadAffinity(
            int mainThreadId,
            SynchronizationContext mainThreadContext)
        {
            if (!SourceToMatHostMarshaling.IsCapturedMainThreadId(mainThreadId))
            {
                return false;
            }

            if (mainThreadContext != null)
            {
                return ReferenceEquals(SynchronizationContext.Current, mainThreadContext);
            }

            return true;
        }
    }
}
