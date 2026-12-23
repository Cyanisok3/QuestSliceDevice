#if !UNITY_WSA_10_0

using System;
using System.Collections.Generic;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.DnnModule;
using OpenCVForUnity.Extensions.Worker.Utils;

namespace OpenCVForUnity.Extensions.Worker.DnnModule
{
    /// <summary>
    /// Thin wrapper around OpenCV <see cref="Net"/> that implements <see cref="IDnnInferenceNet"/> and
    /// <see cref="IDnnInferenceNamedIONet"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Used by Extensions concrete workers such as <see cref="YOLOXObjectDetector"/> that rely on OpenCV DNN through <see cref="IDnnInferenceNet"/>.
    /// Engines that need alternate inference backends should supply their own <see cref="IDnnInferenceNet"/> implementation.
    /// For models that require named inputs or outputs (e.g. classification or multi-input detection), see optional capability
    /// <see cref="IDnnInferenceNamedIONet"/>.
    /// </para>
    /// <para>
    /// <b>Typical initialization:</b>
    /// <see cref="OpenCVDnnInferenceDnn.ReadNet(string)"/> or
    /// <see cref="OpenCVDnnInferenceDnn.ReadNet(string, int)"/> /
    /// <see cref="OpenCVDnnInferenceDnn.ReadNet(string, OpenCVDnnInferenceEngineKind)"/> followed by
    /// <see cref="SetPreferableBackend"/> and <see cref="SetPreferableTarget"/>.
    /// Alternatively wrap an existing OpenCV <see cref="Net"/> with <see cref="OpenCVDnnInferenceNet(Net)"/>.
    /// </para>
    /// <para>
    /// <b>Output ownership</b> (<see cref="Forward(System.Collections.Generic.List{Mat}, System.Collections.Generic.List{string})"/>,
    /// <see cref="Forward(string)"/>): the wrapper disposes <see cref="Mat"/> instances it retained from the previous forward
    /// when the next forward runs, and in <see cref="Dispose"/>. Do not dispose those outputs in application code. Do not
    /// pre-fill <c>outputBlobs</c> with foreign <see cref="Mat"/> and expect the wrapper to own them; only outputs produced
    /// by the internal OpenCV <see cref="Net.forward"/> call are managed.
    /// </para>
    /// <para>
    /// <b>Output layer names:</b> <see cref="GetUnconnectedOutLayersNames"/> returns names sorted with
    /// <see cref="DnnInferenceNetUnconnectedOutLayersNames.LAYER_NAME_COMPARER"/> so call sites share one ordering.
    /// Pass the same list to <see cref="Forward(System.Collections.Generic.List{Mat}, System.Collections.Generic.List{string})"/>.
    /// </para>
    /// </remarks>
    public sealed class OpenCVDnnInferenceNet : IDnnInferenceNamedIONet
    {
        // Private Fields
        private readonly Net _net;
        private List<Mat> _ownedOpenCvForwardMats;
        private List<string> _cachedUnconnectedOutLayersNames;
        private bool _disposed;

        // Public Methods
        /// <summary>
        /// Returns whether <paramref name="dnnBackend"/> is a known OpenCV <c>DNN_BACKEND_*</c> constant.
        /// </summary>
        /// <param name="dnnBackend">OpenCV <c>DNN_BACKEND_*</c> constant.</param>
        public static bool IsKnownBackendId(int dnnBackend)
        {
            return dnnBackend == Dnn.DNN_BACKEND_DEFAULT
                || dnnBackend == Dnn.DNN_BACKEND_INFERENCE_ENGINE
                || dnnBackend == Dnn.DNN_BACKEND_OPENCV
                || dnnBackend == Dnn.DNN_BACKEND_VKCOM
                || dnnBackend == Dnn.DNN_BACKEND_CUDA
                || dnnBackend == Dnn.DNN_BACKEND_WEBNN
                || dnnBackend == Dnn.DNN_BACKEND_TIMVX
                || dnnBackend == Dnn.DNN_BACKEND_CANN;
        }

        /// <summary>
        /// Returns a short human-readable label for an OpenCV <c>DNN_BACKEND_*</c> id, e.g. for UI overlays or logs.
        /// </summary>
        /// <param name="dnnBackend">OpenCV <c>DNN_BACKEND_*</c> constant.</param>
        public static string GetBackendDisplayString(int dnnBackend)
        {
            if (dnnBackend == Dnn.DNN_BACKEND_OPENCV)
            {
                return "OPENCV";
            }

            if (dnnBackend == Dnn.DNN_BACKEND_DEFAULT)
            {
                return "DEFAULT";
            }

            if (dnnBackend == Dnn.DNN_BACKEND_CUDA)
            {
                return "CUDA";
            }

            return dnnBackend.ToString();
        }

        /// <summary>
        /// Returns whether <paramref name="dnnTarget"/> is a known OpenCV <c>DNN_TARGET_*</c> constant.
        /// </summary>
        /// <param name="dnnTarget">OpenCV <c>DNN_TARGET_*</c> constant.</param>
        public static bool IsKnownTargetId(int dnnTarget)
        {
            return dnnTarget == Dnn.DNN_TARGET_CPU
                || dnnTarget == Dnn.DNN_TARGET_CPU_FP16
                || dnnTarget == Dnn.DNN_TARGET_OPENCL
                || dnnTarget == Dnn.DNN_TARGET_OPENCL_FP16
                || dnnTarget == Dnn.DNN_TARGET_CUDA
                || dnnTarget == Dnn.DNN_TARGET_CUDA_FP16
                || dnnTarget == Dnn.DNN_TARGET_VULKAN;
        }

        /// <summary>
        /// Returns a short human-readable label for an OpenCV <c>DNN_TARGET_*</c> id, e.g. for UI overlays or logs.
        /// </summary>
        /// <param name="dnnTarget">OpenCV <c>DNN_TARGET_*</c> constant.</param>
        public static string GetTargetDisplayString(int dnnTarget)
        {
            if (dnnTarget == Dnn.DNN_TARGET_CPU)
            {
                return "CPU";
            }

            if (dnnTarget == Dnn.DNN_TARGET_CPU_FP16)
            {
                return "CPU_FP16";
            }

            if (dnnTarget == Dnn.DNN_TARGET_OPENCL)
            {
                return "OPENCL";
            }

            if (dnnTarget == Dnn.DNN_TARGET_OPENCL_FP16)
            {
                return "OPENCL_FP16";
            }

            if (dnnTarget == Dnn.DNN_TARGET_CUDA)
            {
                return "CUDA";
            }

            if (dnnTarget == Dnn.DNN_TARGET_CUDA_FP16)
            {
                return "CUDA_FP16";
            }

            if (dnnTarget == Dnn.DNN_TARGET_VULKAN)
            {
                return "VULKAN";
            }

            return dnnTarget.ToString();
        }

        /// <summary>
        /// Takes ownership of <paramref name="net"/>. The wrapper disposes <paramref name="net"/> in <see cref="Dispose"/>.
        /// </summary>
        /// <param name="net">An OpenCV <see cref="Net"/> loaded by the caller (for example via <see cref="Dnn.readNet(string)"/>).</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="net"/> is null.</exception>
        public OpenCVDnnInferenceNet(Net net)
        {
            if (net == null)
            {
                throw new ArgumentNullException(nameof(net), "Parameter cannot be null.");
            }

            _net = net;
        }

        /// <summary>
        /// Sets the preferred OpenCV DNN backend on the underlying <see cref="Net"/>.
        /// </summary>
        /// <param name="backendId">OpenCV <c>DNN_BACKEND_*</c> constant.</param>
        public void SetPreferableBackend(int backendId)
        {
            ThrowIfDisposed();
            _net.setPreferableBackend(backendId);
            InvalidateUnconnectedOutLayersCache();
        }

        /// <summary>
        /// Sets the preferred OpenCV DNN backend on the underlying <see cref="Net"/>.
        /// </summary>
        /// <param name="backend">OpenCV DNN backend kind.</param>
        public void SetPreferableBackend(OpenCVDnnInferenceBackendKind backend)
        {
            SetPreferableBackend(OpenCVDnnInferenceUtils.ToBackendId(backend));
        }

        /// <summary>
        /// Sets the preferred OpenCV DNN target on the underlying <see cref="Net"/>.
        /// </summary>
        /// <param name="targetId">OpenCV <c>DNN_TARGET_*</c> constant.</param>
        public void SetPreferableTarget(int targetId)
        {
            ThrowIfDisposed();
            _net.setPreferableTarget(targetId);
            InvalidateUnconnectedOutLayersCache();
        }

        /// <summary>
        /// Sets the preferred OpenCV DNN target on the underlying <see cref="Net"/>.
        /// </summary>
        /// <param name="target">OpenCV DNN target kind.</param>
        public void SetPreferableTarget(OpenCVDnnInferenceTargetKind target)
        {
            SetPreferableTarget(OpenCVDnnInferenceUtils.ToTargetId(target));
        }

        /// <summary>
        /// Sets the network input blob.
        /// </summary>
        /// <param name="blob">Input tensor as an OpenCV <see cref="Mat"/>.</param>
        public void SetInput(Mat blob)
        {
            ThrowIfDisposed();
            blob?.ThrowIfDisposed();
            if (blob == null)
            {
                throw new ArgumentNullException(nameof(blob));
            }

            _net.setInput(blob);
        }

        /// <summary>
        /// Sets the network input blob for the layer or tensor <paramref name="inputName"/>.
        /// </summary>
        /// <param name="blob">Input tensor as an OpenCV <see cref="Mat"/>.</param>
        /// <param name="inputName">Input layer or tensor name.</param>
        public void SetInput(Mat blob, string inputName)
        {
            ThrowIfDisposed();
            blob?.ThrowIfDisposed();
            if (blob == null)
            {
                throw new ArgumentNullException(nameof(blob));
            }

            if (inputName == null)
            {
                throw new ArgumentNullException(nameof(inputName));
            }

            _net.setInput(blob, inputName);
        }

        /// <summary>
        /// Runs a forward pass and fills <paramref name="outputBlobs"/> using the given output layer names.
        /// </summary>
        /// <param name="outputBlobs">List cleared and populated with output Mats; see class remarks for ownership.</param>
        /// <param name="outBlobNames">Output names in <see cref="DnnInferenceNetUnconnectedOutLayersNames.LAYER_NAME_COMPARER"/> order, matching <see cref="GetUnconnectedOutLayersNames"/>.</param>
        public void Forward(List<Mat> outputBlobs, List<string> outBlobNames)
        {
            ThrowIfDisposed();
            if (outputBlobs == null)
            {
                throw new ArgumentNullException(nameof(outputBlobs));
            }

            if (outBlobNames == null)
            {
                throw new ArgumentNullException(nameof(outBlobNames));
            }

            EnsureUnconnectedOutLayersNamesCached();
            DnnInferenceNetUnconnectedOutLayersNames.AssertMatchSorted(_cachedUnconnectedOutLayersNames, outBlobNames);

            DisposeOwnedOpenCvForwardMats();
            _net.forward(outputBlobs, outBlobNames);
            RegisterOwnedOpenCvOutputs(outputBlobs);
        }

        /// <summary>
        /// Runs a forward pass and returns the output <see cref="Mat"/> for <paramref name="outputName"/>.
        /// </summary>
        /// <param name="outputName">Output layer or tensor name.</param>
        /// <returns>The output <see cref="Mat"/> for <paramref name="outputName"/>; see class remarks for ownership.</returns>
        public Mat Forward(string outputName)
        {
            ThrowIfDisposed();
            if (outputName == null)
            {
                throw new ArgumentNullException(nameof(outputName));
            }

            DisposeOwnedOpenCvForwardMats();
            Mat output = _net.forward(outputName);
            RegisterOwnedOpenCvOutput(output);
            return output;
        }

        /// <summary>
        /// Returns the model's unconnected output layer (tensor) names, sorted with <see cref="DnnInferenceNetUnconnectedOutLayersNames.LAYER_NAME_COMPARER"/>.
        /// </summary>
        /// <returns>A new list of output layer names in ordinal sort order.</returns>
        public List<string> GetUnconnectedOutLayersNames()
        {
            ThrowIfDisposed();
            EnsureUnconnectedOutLayersNamesCached();
            return new List<string>(_cachedUnconnectedOutLayersNames);
        }

        /// <summary>
        /// Releases the underlying OpenCV <see cref="Net"/> and any <see cref="Mat"/> instances owned from the last <see cref="Forward"/> call.
        /// </summary>
        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            DisposeOwnedOpenCvForwardMats();
            _net.Dispose();
            _cachedUnconnectedOutLayersNames = null;
        }

        // Private Methods
        private void ThrowIfDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(OpenCVDnnInferenceNet));
            }
        }

        private void InvalidateUnconnectedOutLayersCache()
        {
            _cachedUnconnectedOutLayersNames = null;
        }

        private void EnsureUnconnectedOutLayersNamesCached()
        {
            if (_cachedUnconnectedOutLayersNames != null)
            {
                return;
            }

            _cachedUnconnectedOutLayersNames =
                DnnInferenceNetUnconnectedOutLayersNames.CreateSortedCopy(_net.getUnconnectedOutLayersNames());
        }

        private void DisposeOwnedOpenCvForwardMats()
        {
            if (_ownedOpenCvForwardMats == null)
            {
                return;
            }

            for (int i = 0; i < _ownedOpenCvForwardMats.Count; i++)
            {
                _ownedOpenCvForwardMats[i]?.Dispose();
            }

            _ownedOpenCvForwardMats.Clear();
        }

        private void RegisterOwnedOpenCvOutput(Mat output)
        {
            _ownedOpenCvForwardMats ??= new List<Mat>();
            _ownedOpenCvForwardMats.Clear();
            _ownedOpenCvForwardMats.Add(output);
        }

        private void RegisterOwnedOpenCvOutputs(List<Mat> outputBlobs)
        {
            _ownedOpenCvForwardMats ??= new List<Mat>();
            _ownedOpenCvForwardMats.Clear();
            _ownedOpenCvForwardMats.AddRange(outputBlobs);
        }
    }
}

#endif
