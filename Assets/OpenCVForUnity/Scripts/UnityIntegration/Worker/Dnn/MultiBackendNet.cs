using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.Extensions.Worker.DnnModule;

#if !UNITY_WSA_10_0

using OpenCVForUnity.DnnModule;

#endif

namespace OpenCVForUnity.UnityIntegration.Worker.DnnModule
{
    /// <summary>
    /// Closed facade over OpenCV DNN or Sentis inference nets, with deferred initialization after
    /// <see cref="MultiBackendDnn.ReadNet"/>. Implements <see cref="IDnnInferenceNamedIONet"/> and, as a type,
    /// <see cref="IDnnAsyncInferenceNet"/> / <see cref="IDnnAsyncNamedOutputInferenceNet"/> (async methods throw on
    /// the OpenCV path).
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Initialization order (required):</b>
    /// <see cref="MultiBackendDnn.ReadNet"/> → <see cref="SetPreferableBackend"/> → <see cref="SetPreferableTarget"/> →
    /// <see cref="GetUnconnectedOutLayersNames"/> (optional cache) → <see cref="SetInput"/> / <see cref="Forward"/>.
    /// Do not call <see cref="GetUnconnectedOutLayersNames"/>, <see cref="SetInput"/>, or <see cref="Forward"/> before
    /// both <see cref="SetPreferableBackend"/> and <see cref="SetPreferableTarget"/>; doing so throws.
    /// </para>
    /// <para>
    /// <b>Deferred loading:</b> the factory does not create the inner net until
    /// <see cref="SetPreferableBackend"/>. OpenCV uses
    /// <see cref="OpenCVDnnInferenceDnn.ReadNet(string, int)"/> with the engine stored from
    /// <see cref="MultiBackendDnn.ReadNet(string, int)"/>. Sentis uses
    /// <see cref="SentisInferenceDnn.ReadNet(string)"/> when Sentis integration is available. The engine is ignored on
    /// the Sentis path. Inner <see cref="IDnnInferenceNet.SetPreferableTarget"/> finishes Sentis <c>Worker</c>
    /// allocation; see <see cref="SentisInferenceNet"/> remarks for buffer timing and dynamic shapes.
    /// </para>
    /// <para>
    /// <b>Output layer names:</b> <see cref="GetUnconnectedOutLayersNames"/> returns names sorted with
    /// <see cref="DnnInferenceNetUnconnectedOutLayersNames.LAYER_NAME_COMPARER"/> so OpenCV DNN and Sentis call sites share one ordering. Pass the same list to
    /// <see cref="Forward"/> and <see cref="ForwardAsync"/> as <c>outBlobNames</c>.
    /// </para>
    /// <para>
    /// <b>Backend id:</b> <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/> and the equivalent alias
    /// <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_INFERENCE_ENGINE"/> (same integer discriminator) select the Sentis path only.
    /// Neither is OpenCV’s Intel backend id (<see cref="Dnn.DNN_BACKEND_INFERENCE_ENGINE"/>); those constants differ in value and meaning.
    /// </para>
    /// <para>
    /// <b><c>SetPreferable*</c> (re-invocation):</b> <see cref="SetPreferableBackend"/> and <see cref="SetPreferableTarget"/> are intended for
    /// one-time setup immediately after <see cref="MultiBackendDnn.ReadNet"/> (as used by <c>*MultiBackend</c> workers and sample scenes).
    /// <list type="bullet">
    /// <item><description><b>OpenCV path:</b> either method may be called again; each call forwards to the underlying OpenCV <see cref="Net"/>.</description></item>
    /// <item><description><b>Sentis path:</b> switching between OpenCV DNN and Sentis on the same instance after the first <see cref="SetPreferableBackend"/> throws.</description></item>
    /// <item><description><b>Sentis path (target):</b> after the Sentis <c>Worker</c> is created, a later <see cref="SetPreferableTarget"/> updates
    /// <see cref="PreferredTarget"/> but does <b>not</b> recreate the <c>Worker</c>; inference keeps using the <c>BackendType</c> from the first successful initialization.</description></item>
    /// <item><description>To change backend or Sentis runtime target, <see cref="Dispose"/> this instance and create a new one via <see cref="MultiBackendDnn.ReadNet"/>.</description></item>
    /// </list>
    /// <see cref="PreferredBackend"/> and <see cref="PreferredTarget"/> return the last values passed to <c>SetPreferable*</c>; on Sentis they do not
    /// reflect a live runtime change after the <c>Worker</c> has been allocated.
    /// <see cref="ActiveInferenceFramework"/> reports which wrapper family was selected at
    /// <see cref="SetPreferableBackend"/> (<see cref="InferenceFrameworkKind.Unknown"/> before that call).
    /// </para>
    /// <para>
    /// <b>Provider / target consistency:</b> after <see cref="SetPreferableBackend"/>, <see cref="SetPreferableTarget"/> validates that
    /// the target id belongs to the active provider (OpenCV <c>DNN_TARGET_*</c> vs Sentis <c>BackendType</c> runtime ids).
    /// Cross-stack ids throw <see cref="ArgumentOutOfRangeException"/> on the <see cref="int"/> overload; provider-specific enum overloads also throw
    /// <see cref="InvalidOperationException"/> when the enum stack does not match <see cref="ActiveInferenceFramework"/>.
    /// </para>
    /// <para>
    /// <b>OpenCV mode</b> (<see cref="Forward"/>): output <see cref="Mat"/> ownership matches
    /// <see cref="OpenCVDnnInferenceNet"/>. The wrapper disposes instances it appended on the previous
    /// <see cref="Forward"/> when the next <see cref="Forward"/> runs, and in <see cref="Dispose"/>. Do not
    /// dispose those outputs in application code. Do not pre-fill <c>outputBlobs</c> with foreign <see cref="Mat"/> and
    /// expect the wrapper to own them; only outputs produced by the internal OpenCV <see cref="Net.forward"/> call are managed.
    /// </para>
    /// <para>
    /// <b>Sentis mode</b>: ownership and buffer reuse match <see cref="SentisInferenceNet"/> (inner implementation).
    /// </para>
    /// </remarks>
    public sealed class MultiBackendNet : IDnnInferenceNamedIONet, IDnnAsyncInferenceNet, IDnnAsyncNamedOutputInferenceNet
    {
        // Private Fields
        private readonly string _modelPath;
#if !UNITY_WSA_10_0
        private readonly int _engine;
#endif

        private bool _disposed;
        private bool _backendSet;
        private bool _targetSet;
        private int _preferredBackend;
        private int _preferredTarget;
        private InferenceFrameworkKind _activeInferenceFramework = InferenceFrameworkKind.Unknown;
        private IDnnInferenceNamedIONet _inner;

        // Public Properties
        /// <summary>
        /// Wrapper family of the active inner net: <see cref="InferenceFrameworkKind.OpenCvDnn"/>,
        /// <see cref="InferenceFrameworkKind.UnitySentis"/>, or <see cref="InferenceFrameworkKind.Unknown"/>
        /// before <see cref="SetPreferableBackend"/>.
        /// </summary>
        /// <remarks>
        /// Not an OpenCV internal DNN backend id. Prefer this together with an <c>is</c> check for
        /// <see cref="IDnnAsyncInferenceNet"/> / <see cref="IDnnAsyncNamedOutputInferenceNet"/> when choosing an async path
        /// (this type always implements those interfaces, so <c>is</c> alone is insufficient).
        /// </remarks>
        public InferenceFrameworkKind ActiveInferenceFramework
        {
            get
            {
                ThrowIfDisposed();
                return _activeInferenceFramework;
            }
        }

        /// <summary>Last <see cref="SetPreferableBackend"/> argument: an OpenCV <c>DNN_BACKEND_*</c> value, <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/>, or the equivalent alias <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_INFERENCE_ENGINE"/>.</summary>
        /// <exception cref="InvalidOperationException">If <see cref="SetPreferableBackend"/> has not been called yet.</exception>
        public int PreferredBackend
        {
            get
            {
                ThrowIfDisposed();
                if (!_backendSet)
                {
                    throw new InvalidOperationException("Call SetPreferableBackend first.");
                }

                return _preferredBackend;
            }
        }

        /// <summary>Last <see cref="SetPreferableTarget"/> argument: OpenCV <c>DNN_TARGET_*</c> or, for Sentis, an <see cref="int"/> cast from the Sentis runtime <c>BackendType</c> enum (API namespace <c>Unity.InferenceEngine</c>). Returns the last value passed to <see cref="SetPreferableTarget"/>; on Sentis, after the <c>Worker</c> is allocated, this may not match the runtime actually used for inference (see class remarks).</summary>
        /// <exception cref="InvalidOperationException">If <see cref="SetPreferableTarget"/> has not been called yet.</exception>
        public int PreferredTarget
        {
            get
            {
                ThrowIfDisposed();
                if (!_targetSet)
                {
                    throw new InvalidOperationException("Call SetPreferableTarget first.");
                }

                return _preferredTarget;
            }
        }

        // Public Methods
        /// <summary>
        /// Returns a short human-readable label for a DNN backend id. When <paramref name="dnnBackend"/> is the Sentis
        /// discriminator, delegates to <see cref="SentisInferenceNet.GetBackendDisplayString"/>; when it is a known OpenCV
        /// <c>DNN_BACKEND_*</c> id, delegates to <see cref="OpenCVDnnInferenceNet.GetBackendDisplayString"/>; otherwise
        /// returns the integer as a string.
        /// </summary>
        /// <param name="dnnBackend">Value from <see cref="PreferredBackend"/>, <see cref="DnnInferenceWorkerBase.DnnBackend"/>, or equivalent.</param>
        public static string GetBackendDisplayString(int dnnBackend)
        {
            if (SentisInferenceNet.IsKnownBackendId(dnnBackend))
            {
                return SentisInferenceNet.GetBackendDisplayString(dnnBackend);
            }

#if !UNITY_WSA_10_0
            if (OpenCVDnnInferenceNet.IsKnownBackendId(dnnBackend))
            {
                return OpenCVDnnInferenceNet.GetBackendDisplayString(dnnBackend);
            }
#endif

            return dnnBackend.ToString();
        }

        /// <summary>
        /// Returns a short human-readable label for a target id. When <paramref name="dnnTarget"/> is a defined Sentis
        /// <c>BackendType</c> id, delegates to <see cref="SentisInferenceNet.GetTargetDisplayString"/>; when it is a
        /// known OpenCV <c>DNN_TARGET_*</c> id, delegates to <see cref="OpenCVDnnInferenceNet.GetTargetDisplayString"/>;
        /// otherwise returns the integer as a string.
        /// </summary>
        /// <param name="dnnTarget">Value from <see cref="PreferredTarget"/>, <see cref="DnnInferenceWorkerBase.DnnTarget"/>, or equivalent.</param>
        public static string GetTargetDisplayString(int dnnTarget)
        {
            if (SentisInferenceNet.IsKnownTargetId(dnnTarget))
            {
                return SentisInferenceNet.GetTargetDisplayString(dnnTarget);
            }

#if !UNITY_WSA_10_0
            if (OpenCVDnnInferenceNet.IsKnownTargetId(dnnTarget))
            {
                return OpenCVDnnInferenceNet.GetTargetDisplayString(dnnTarget);
            }
#endif

            if (OpenCVForUnityEnv.IsSentisIntegrationAvailable)
            {
                return SentisInferenceNet.GetTargetDisplayString(dnnTarget);
            }

            return dnnTarget.ToString();
        }

        /// <summary>Commits the DNN backend; creates the OpenCV or Sentis inner net.</summary>
        /// <remarks>
        /// Must be called before <see cref="SetPreferableTarget"/>, <see cref="GetUnconnectedOutLayersNames"/>, and inference.
        /// You cannot switch between OpenCV DNN and Sentis on the same instance after the first call.
        /// On the OpenCV path, re-invocation with another OpenCV <c>DNN_BACKEND_*</c> id updates the underlying <see cref="Net"/> (see class remarks).
        /// </remarks>
        /// <param name="backendId">OpenCV <c>DNN_BACKEND_*</c>, <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/>, or the equivalent alias <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_INFERENCE_ENGINE"/> (same value as <see cref="MultiBackendDnn.DNN_BACKEND_UNITY_SENTIS"/>). Sentis is <b>not</b> OpenCV/Intel <see cref="Dnn.DNN_BACKEND_INFERENCE_ENGINE"/> (different id).</param>
        public void SetPreferableBackend(int backendId)
        {
            ThrowIfDisposed();
            if (SentisInferenceNet.IsKnownBackendId(backendId))
            {
                if (_backendSet && _activeInferenceFramework == InferenceFrameworkKind.OpenCvDnn)
                {
                    throw new InvalidOperationException("Cannot switch this MultiBackendNet from OpenCV to Sentis after initialization.");
                }

                if (_inner == null)
                {
                    _inner = SentisInferenceDnn.ReadNet(_modelPath);
                }

                _preferredBackend = backendId;
                _backendSet = true;
                _activeInferenceFramework = InferenceFrameworkKind.UnitySentis;
                _inner.SetPreferableBackend(backendId);
                if (_targetSet)
                {
                    _inner.SetPreferableTarget(_preferredTarget);
                }
            }
            else
            {
                if (_backendSet && _activeInferenceFramework == InferenceFrameworkKind.UnitySentis)
                {
                    throw new InvalidOperationException("Cannot switch this MultiBackendNet from Sentis to OpenCV after initialization.");
                }
#if !UNITY_WSA_10_0
                if (_inner == null)
                {
                    _inner = OpenCVDnnInferenceDnn.ReadNet(_modelPath, _engine);
                }

                _preferredBackend = backendId;
                _backendSet = true;
                _activeInferenceFramework = InferenceFrameworkKind.OpenCvDnn;
                _inner.SetPreferableBackend(backendId);
                if (_targetSet)
                {
                    _inner.SetPreferableTarget(_preferredTarget);
                }
#else
                throw new NotSupportedException(
                    "OpenCV DnnModule is not included for Universal Windows Platform (UNITY_WSA_10_0). Use DNN_BACKEND_UNITY_SENTIS with Unity Sentis integration enabled.");
#endif
            }
        }

        /// <summary>Commits the DNN target (CPU, GPU, etc.); for Sentis, together with <see cref="SetPreferableBackend"/>, finishes lazy allocation of the Sentis <c>Worker</c> and I/O buffers.</summary>
        /// <remarks>
        /// Requires <see cref="SetPreferableBackend"/> to have been called first.
        /// On the OpenCV path, re-invocation updates the underlying <see cref="Net"/>.
        /// On the Sentis path, after the <c>Worker</c> exists, re-invocation updates <see cref="PreferredTarget"/> only and does not change the allocated <c>Worker</c> (see class remarks).
        /// <paramref name="targetId"/> must belong to the active provider: OpenCV <c>DNN_TARGET_*</c> after an OpenCV backend, or a Sentis <c>BackendType</c> runtime id after a Sentis backend.
        /// Cross-stack ids throw <see cref="ArgumentOutOfRangeException"/>; prefer provider-specific enum overloads to catch stack mismatches at compile time where possible.
        /// </remarks>
        /// <param name="targetId">OpenCV <c>DNN_TARGET_*</c> or a Sentis <c>BackendType</c> value as <see cref="int"/>.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown when <paramref name="targetId"/> is not a known target for <see cref="ActiveInferenceFramework"/>.
        /// </exception>
        public void SetPreferableTarget(int targetId)
        {
            ThrowIfDisposed();
            if (!_backendSet)
            {
                throw new InvalidOperationException("Call SetPreferableBackend before SetPreferableTarget.");
            }

            ValidateTargetIdForActiveProvider(targetId);

            _preferredTarget = targetId;
            _targetSet = true;
            _inner.SetPreferableTarget(targetId);
        }

#if !UNITY_WSA_10_0
        /// <summary>Commits the OpenCV DNN backend on the OpenCV provider path.</summary>
        /// <param name="backend">OpenCV DNN backend kind.</param>
        public void SetPreferableBackend(OpenCVDnnInferenceBackendKind backend)
        {
            SetPreferableBackend(OpenCVDnnInferenceUtils.ToBackendId(backend));
        }

        /// <summary>Commits the OpenCV DNN target on the OpenCV provider path.</summary>
        /// <remarks>
        /// Requires an OpenCV backend to have been selected first. Throws <see cref="InvalidOperationException"/> when
        /// <see cref="ActiveInferenceFramework"/> is not <see cref="InferenceFrameworkKind.OpenCvDnn"/>.
        /// </remarks>
        /// <param name="target">OpenCV DNN target kind.</param>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the active provider is not OpenCV DNN.
        /// </exception>
        public void SetPreferableTarget(OpenCVDnnInferenceTargetKind target)
        {
            if (_activeInferenceFramework != InferenceFrameworkKind.OpenCvDnn)
            {
                throw new InvalidOperationException(
                    "OpenCVDnnInferenceTargetKind requires SetPreferableBackend with OpenCVDnnInferenceBackendKind first.");
            }

            SetPreferableTarget(OpenCVDnnInferenceUtils.ToTargetId(target));
        }
#endif

        /// <summary>Commits the Sentis backend discriminator on the Sentis provider path.</summary>
        /// <param name="backend">Sentis backend discriminator.</param>
        public void SetPreferableBackend(SentisInferenceBackendKind backend)
        {
            SetPreferableBackend(SentisInferenceUtils.ToBackendId(backend));
        }

        /// <summary>Commits the Sentis runtime target on the Sentis provider path.</summary>
        /// <remarks>
        /// Requires a Sentis backend to have been selected first. Throws <see cref="InvalidOperationException"/> when
        /// <see cref="ActiveInferenceFramework"/> is not <see cref="InferenceFrameworkKind.UnitySentis"/>.
        /// </remarks>
        /// <param name="target">Sentis runtime target kind.</param>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the active provider is not Unity Sentis.
        /// </exception>
        public void SetPreferableTarget(SentisInferenceTargetKind target)
        {
            if (_activeInferenceFramework != InferenceFrameworkKind.UnitySentis)
            {
                throw new InvalidOperationException(
                    "SentisInferenceTargetKind requires SetPreferableBackend with SentisInferenceBackendKind first.");
            }

            SetPreferableTarget(SentisInferenceUtils.ToTargetId(target));
        }

        /// <summary>
        /// Returns the model’s unconnected output layer (tensor) names, sorted with <see cref="DnnInferenceNetUnconnectedOutLayersNames.LAYER_NAME_COMPARER"/>
        /// so OpenCV DNN and Sentis agree on a single order for <see cref="Forward"/>.
        /// </summary>
        public List<string> GetUnconnectedOutLayersNames()
        {
            ThrowIfDisposed();
            EnsureBackendAndTargetConfigured();
            return _inner.GetUnconnectedOutLayersNames();
        }

        /// <summary>Sets the network input. Delegates to the active inner net.</summary>
        public void SetInput(Mat blob)
        {
            ThrowIfDisposed();
            EnsureBackendAndTargetConfigured();
            _inner.SetInput(blob);
        }

        /// <summary>Sets the network input for the layer or tensor <paramref name="inputName"/>. Delegates to the active inner net.</summary>
        /// <remarks>May be called multiple times with the same or different <paramref name="inputName"/> values before <see cref="Forward(string)"/> or <see cref="Forward(System.Collections.Generic.List{Mat}, System.Collections.Generic.List{string})"/>.</remarks>
        public void SetInput(Mat blob, string inputName)
        {
            ThrowIfDisposed();
            EnsureBackendAndTargetConfigured();
            _inner.SetInput(blob, inputName);
        }

        /// <summary>Runs a forward pass. <paramref name="outBlobNames"/> must equal the list from <see cref="GetUnconnectedOutLayersNames"/> in order and count.</summary>
        /// <param name="outputBlobs">Cleared and filled with outputs; see class remarks for OpenCV vs Sentis ownership of <see cref="Mat"/> instances.</param>
        /// <param name="outBlobNames">Output names in <see cref="DnnInferenceNetUnconnectedOutLayersNames.LAYER_NAME_COMPARER"/> order, matching <see cref="GetUnconnectedOutLayersNames"/>.</param>
        public void Forward(List<Mat> outputBlobs, List<string> outBlobNames)
        {
            ThrowIfDisposed();
            EnsureBackendAndTargetConfigured();
            _inner.Forward(outputBlobs, outBlobNames);
        }

        /// <summary>Runs a forward pass and returns the output <see cref="Mat"/> for <paramref name="outputName"/>.</summary>
        /// <param name="outputName">Output layer or tensor name.</param>
        /// <returns>The output <see cref="Mat"/> for <paramref name="outputName"/>; see class remarks for ownership.</returns>
        public Mat Forward(string outputName)
        {
            ThrowIfDisposed();
            EnsureBackendAndTargetConfigured();
            return _inner.Forward(outputName);
        }

        /// <summary>Asynchronous forward pass when the inner net implements <see cref="IDnnAsyncInferenceNet"/> (Sentis path).</summary>
        /// <remarks>
        /// Throws <see cref="InvalidOperationException"/> on the OpenCV path.
        /// <paramref name="outBlobNames"/> must match <see cref="GetUnconnectedOutLayersNames"/> (same as <see cref="Forward"/>).
        /// </remarks>
        public Task ForwardAsync(List<Mat> outputBlobs, List<string> outBlobNames, CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed();
            EnsureBackendAndTargetConfigured();
            if (_inner is IDnnAsyncInferenceNet asyncInner)
            {
                return asyncInner.ForwardAsync(outputBlobs, outBlobNames, cancellationToken);
            }

            throw new InvalidOperationException(
                "ForwardAsync is only supported when ActiveInferenceFramework is UnitySentis (inner implements IDnnAsyncInferenceNet).");
        }

        /// <summary>Asynchronous forward pass for a single named output when the inner net implements <see cref="IDnnAsyncNamedOutputInferenceNet"/> (Sentis path).</summary>
        /// <remarks>Throws <see cref="InvalidOperationException"/> on the OpenCV path. Ownership matches synchronous <see cref="Forward(string)"/>.</remarks>
        public Task<Mat> ForwardAsync(string outputName, CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed();
            EnsureBackendAndTargetConfigured();
            if (_inner is IDnnAsyncNamedOutputInferenceNet asyncNamedInner)
            {
                return asyncNamedInner.ForwardAsync(outputName, cancellationToken);
            }

            throw new InvalidOperationException(
                "ForwardAsync is only supported when ActiveInferenceFramework is UnitySentis (inner implements IDnnAsyncNamedOutputInferenceNet).");
        }

        /// <summary>Asynchronous forward pass when the inner net implements <see cref="IDnnAsyncInferenceNet"/> (Sentis path).</summary>
        /// <remarks>
        /// <para><c>@deprecated</c> Use <see cref="ForwardAsync(List{Mat}, List{string}, CancellationToken)"/> instead.</para>
        /// <para>Throws <see cref="InvalidOperationException"/> on the OpenCV path. <paramref name="outBlobNames"/> must match <see cref="GetUnconnectedOutLayersNames"/> (same as <see cref="Forward"/>).</para>
        /// </remarks>
        [Obsolete("Use ForwardAsync(). ForwardTaskAsync() is obsolete.")]
        public Task ForwardTaskAsync(List<Mat> outputBlobs, List<string> outBlobNames, CancellationToken cancellationToken = default) =>
            ForwardAsync(outputBlobs, outBlobNames, cancellationToken);

        /// <summary>Asynchronous forward pass for a single named output when the inner net implements <see cref="IDnnAsyncNamedOutputInferenceNet"/> (Sentis path).</summary>
        /// <remarks>
        /// <para><c>@deprecated</c> Use <see cref="ForwardAsync(string, CancellationToken)"/> instead.</para>
        /// <para>Throws <see cref="InvalidOperationException"/> on the OpenCV path. Ownership matches synchronous <see cref="Forward(string)"/>.</para>
        /// </remarks>
        [Obsolete("Use ForwardAsync(). ForwardTaskAsync() is obsolete.")]
        public Task<Mat> ForwardTaskAsync(string outputName, CancellationToken cancellationToken = default) =>
            ForwardAsync(outputName, cancellationToken);

        /// <summary>Releases the inner net and any resources it owns.</summary>
        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _inner?.Dispose();
            _inner = null;
        }

        // Private Methods
        internal MultiBackendNet(string modelPath, int engine)
        {
            if (string.IsNullOrEmpty(modelPath))
            {
                throw new ArgumentException("Model path is null or empty.", nameof(modelPath));
            }

            _modelPath = modelPath;
#if !UNITY_WSA_10_0
            _engine = engine;
#else
            _ = engine;
#endif
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(MultiBackendNet));
            }
        }

        private void EnsureBackendAndTargetConfigured()
        {
            if (!_backendSet || !_targetSet)
            {
                throw new InvalidOperationException("Call SetPreferableBackend and SetPreferableTarget before this operation.");
            }
        }

        private void ValidateTargetIdForActiveProvider(int targetId)
        {
            switch (_activeInferenceFramework)
            {
                case InferenceFrameworkKind.UnitySentis:
                    if (!SentisInferenceNet.IsKnownTargetId(targetId))
                    {
                        throw new ArgumentOutOfRangeException(
                            nameof(targetId),
                            targetId,
                            "Target id is not a defined Sentis BackendType for the active Unity Sentis provider.");
                    }

                    break;
                case InferenceFrameworkKind.OpenCvDnn:
#if !UNITY_WSA_10_0
                    if (!OpenCVDnnInferenceNet.IsKnownTargetId(targetId))
                    {
                        throw new ArgumentOutOfRangeException(
                            nameof(targetId),
                            targetId,
                            "Target id is not a known OpenCV DNN_TARGET_* constant for the active OpenCV DNN provider.");
                    }
#endif
                    break;
                default:
                    throw new InvalidOperationException("Call SetPreferableBackend before SetPreferableTarget.");
            }
        }
    }
}
