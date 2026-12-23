using System;
using OpenCVForUnity.Extensions.Worker.DnnModule;

#if OPENCV_SENTIS_AVAILABLE
using Unity.InferenceEngine;
#endif

namespace OpenCVForUnity.UnityIntegration.Worker.DnnModule
{
    /// <summary>
    /// Sentis (Unity Inference Engine) implementation of <see cref="IDnnInferenceNamedIONet"/> with optional
    /// asynchronous forward via <see cref="IDnnAsyncInferenceNet"/> and <see cref="IDnnAsyncNamedOutputInferenceNet"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Initialization order:</b>
    /// <see cref="SentisInferenceDnn.ReadNet"/> → <see cref="SetPreferableBackend"/> (ignored) →
    /// <see cref="SetPreferableTarget"/> (creates the Sentis <c>Worker</c>) →
    /// <see cref="SetInput"/> / <see cref="Forward"/>.
    /// <see cref="GetUnconnectedOutLayersNames"/> may be called after <see cref="SentisInferenceDnn.ReadNet"/>,
    /// before <see cref="SetPreferableTarget"/>, because names come from model metadata.
    /// Do not call <see cref="SetInput"/>, <see cref="Forward"/>, or <see cref="ForwardAsync"/> before
    /// <see cref="SetPreferableTarget"/>; doing so throws.
    /// </para>
    /// <para>
    /// <b>Deferred Worker:</b> <see cref="SentisInferenceDnn.ReadNet"/> loads the Sentis <c>Model</c> immediately when
    /// Sentis integration is available. The Sentis <c>Worker</c> is created on the first successful
    /// <see cref="SetPreferableTarget"/>. Input <c>Tensor&lt;float&gt;</c> buffers and output <see cref="Mat"/> buffers
    /// are allocated on the first <see cref="SetInput"/> and <see cref="Forward"/> respectively (not during
    /// <see cref="SetPreferableTarget"/>). Dynamic input dimensions from metadata are supported; dynamic rank
    /// (<c>isRankDynamic</c>) is not.
    /// </para>
    /// <para>
    /// <b>Output layer names:</b> <see cref="GetUnconnectedOutLayersNames"/> returns names sorted with
    /// <see cref="DnnInferenceNetUnconnectedOutLayersNames.LAYER_NAME_COMPARER"/>. Pass the same list to
    /// <see cref="Forward"/> and <see cref="ForwardAsync"/> as <c>outBlobNames</c>.
    /// </para>
    /// <para>
    /// <b><c>SetPreferable*</c>:</b> <see cref="SetPreferableBackend"/> is a no-op (Sentis has no OpenCV-style backend id).
    /// Prefer <see cref="SetPreferableBackend(SentisInferenceBackendKind)"/> and
    /// <see cref="SetPreferableTarget(SentisInferenceTargetKind)"/> over raw <see cref="int"/> ids.
    /// After the Sentis <c>Worker</c> is created, a later <see cref="SetPreferableTarget"/> updates the preferred
    /// target value but does <b>not</b> recreate the <c>Worker</c>; inference keeps using the <c>BackendType</c>
    /// from the first successful initialization. To change the runtime target, <see cref="Dispose"/> and create a
    /// new instance via <see cref="SentisInferenceDnn.ReadNet"/>.
    /// </para>
    /// <para>
    /// <b>Output buffers:</b> internal output <see cref="Mat"/> buffers are reused when output shapes are unchanged;
    /// when an input shape changes or the scheduled output shape differs, buffers are reallocated. The same
    /// instances are appended each time to the provided list (after <see cref="List{T}.Clear"/> inside
    /// <see cref="Forward"/> / <see cref="ForwardAsync"/>). <see cref="Forward(string)"/> and
    /// <see cref="ForwardAsync(string, CancellationToken)"/> reuse the same internal buffers when the output
    /// name matches <see cref="GetUnconnectedOutLayersNames"/>.
    /// </para>
    /// <para>
    /// When Sentis integration is unavailable, all instance methods throw <see cref="NotSupportedException"/>.
    /// </para>
    /// </remarks>
    public sealed partial class SentisInferenceNet : IDnnInferenceNamedIONet, IDnnAsyncInferenceNet, IDnnAsyncNamedOutputInferenceNet
    {
        // Public Methods
        /// <summary>
        /// Returns whether <paramref name="dnnBackend"/> is the Sentis backend discriminator
        /// (<see cref="SentisInferenceDnn.DNN_BACKEND_UNITY_SENTIS"/>).
        /// </summary>
        /// <param name="dnnBackend">Backend id passed to <see cref="MultiBackendNet.SetPreferableBackend"/>.</param>
        public static bool IsKnownBackendId(int dnnBackend)
        {
            return dnnBackend == SentisInferenceDnn.DNN_BACKEND_UNITY_SENTIS;
        }

        /// <summary>
        /// Returns a short human-readable label for a Sentis-oriented DNN backend id, e.g. for UI overlays or logs.
        /// </summary>
        /// <param name="dnnBackend">
        /// Typically <see cref="SentisInferenceDnn.DNN_BACKEND_UNITY_SENTIS"/> (alias:
        /// <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_INFERENCE_ENGINE"/>).
        /// </param>
        public static string GetBackendDisplayString(int dnnBackend)
        {
            if (IsKnownBackendId(dnnBackend))
            {
                return SentisInferenceUtils.GetBackendDisplayName(SentisInferenceUtils.FromBackendId(dnnBackend));
            }

            return dnnBackend.ToString();
        }

        /// <summary>
        /// Returns whether <paramref name="dnnTarget"/> is a defined Sentis <c>BackendType</c> runtime target id.
        /// </summary>
        /// <param name="dnnTarget">Sentis <c>BackendType</c> value as <see cref="int"/>.</param>
        public static bool IsKnownTargetId(int dnnTarget)
        {
#if OPENCV_SENTIS_AVAILABLE
            return OpenCVForUnityEnv.IsSentisIntegrationAvailable
                && Enum.IsDefined(typeof(BackendType), dnnTarget);
#else
            return false;
#endif
        }

        /// <summary>
        /// Returns a short human-readable label for a Sentis runtime target id (<c>BackendType</c> as <see cref="int"/>).
        /// </summary>
        /// <param name="dnnTarget">Value cast from Sentis <c>BackendType</c> (API namespace <c>Unity.InferenceEngine</c>).</param>
        public static string GetTargetDisplayString(int dnnTarget)
        {
            if (OpenCVForUnityEnv.IsSentisIntegrationAvailable)
            {
                return SentisInferenceUtils.GetTargetDisplayName(SentisInferenceUtils.FromTargetId(dnnTarget));
            }

            return dnnTarget.ToString();
        }

        /// <summary>
        /// Ignored for Sentis. Present so call sites can mirror OpenCV <c>Net.setPreferableBackend</c> ordering.
        /// </summary>
        /// <param name="backend">Sentis backend discriminator.</param>
        public void SetPreferableBackend(SentisInferenceBackendKind backend)
        {
            SetPreferableBackend(SentisInferenceUtils.ToBackendId(backend));
        }

        /// <summary>
        /// Commits the Sentis runtime target and creates the Sentis <c>Worker</c> on the first call.
        /// </summary>
        /// <param name="target">Sentis runtime target kind.</param>
        public void SetPreferableTarget(SentisInferenceTargetKind target)
        {
            SetPreferableTarget(SentisInferenceUtils.ToTargetId(target));
        }
    }
}
