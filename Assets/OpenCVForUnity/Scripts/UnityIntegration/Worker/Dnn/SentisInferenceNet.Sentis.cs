#if OPENCV_SENTIS_AVAILABLE

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.Extensions.Worker.DnnModule;
using OpenCVForUnity.Extensions.Worker.Utils;
using Unity.InferenceEngine;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;
using SentisModel = Unity.InferenceEngine.Model;
using SentisWorker = Unity.InferenceEngine.Worker;

#endif

#if UNITY_WEBGL && !UNITY_EDITOR && OPENCV_SENTIS_AVAILABLE

using UnityEngine.Rendering;

#endif

namespace OpenCVForUnity.UnityIntegration.Worker.DnnModule
{
#if OPENCV_SENTIS_AVAILABLE
    public sealed partial class SentisInferenceNet
    {
        // Private Fields
        private SentisModel _model;
        private SentisWorker _worker;
        private Dictionary<string, Tensor<float>> _inputTensors;
        private Tensor<float> _inputTensor;
        private Mat[] _outputMats;
        private Dictionary<string, DynamicTensorShape> _inputDynamicShapes;
        private Dictionary<string, TensorShape> _cachedInputShapes;
        private TensorShape[] _cachedOutputShapes;
        private bool _outputsNeedRebuild;
        private string _defaultInputName;
        private List<string> _cachedUnconnectedOutLayersNames;
        private int _preferredTarget;
        private bool _disposed;

        /// <summary>
        /// Ignored for Sentis. Present so call sites can mirror OpenCV <c>Net.setPreferableBackend</c> ordering.
        /// </summary>
        /// <param name="backendId">Ignored. Callers may pass <see cref="SentisInferenceDnn.DNN_BACKEND_UNITY_SENTIS"/>.</param>
        public void SetPreferableBackend(int backendId)
        {
            ThrowIfDisposed();
            _ = backendId;
        }

        /// <summary>
        /// Commits the Sentis runtime target (<c>BackendType</c> as <see cref="int"/>) and creates the Sentis
        /// <c>Worker</c> on the first call.
        /// </summary>
        /// <remarks>
        /// After the <c>Worker</c> exists, re-invocation updates the preferred target value only and does not
        /// recreate the <c>Worker</c> (see class remarks).
        /// </remarks>
        /// <param name="targetId">Sentis <c>BackendType</c> value as <see cref="int"/>.</param>
        public void SetPreferableTarget(int targetId)
        {
            ThrowIfDisposed();
            _preferredTarget = targetId;

            if (_worker != null)
            {
                return;
            }

            var backendType = (BackendType)_preferredTarget;
            _worker = new SentisWorker(_model, backendType);
            _inputTensors = new Dictionary<string, Tensor<float>>(_model.inputs.Count, DnnInferenceNetUnconnectedOutLayersNames.LAYER_NAME_COMPARER);
            _cachedInputShapes = new Dictionary<string, TensorShape>(_model.inputs.Count, DnnInferenceNetUnconnectedOutLayersNames.LAYER_NAME_COMPARER);
            _inputTensor = null;
            _outputMats = null;
            _cachedOutputShapes = null;
            _outputsNeedRebuild = false;

            if (_cachedUnconnectedOutLayersNames == null)
            {
                var rawNames = GetUnconnectedOutLayersNamesFromModel(_model);
                _cachedUnconnectedOutLayersNames = DnnInferenceNetUnconnectedOutLayersNames.CreateSortedCopy(rawNames);
            }
        }

        /// <summary>
        /// Returns the model’s unconnected output layer (tensor) names, sorted with
        /// <see cref="DnnInferenceNetUnconnectedOutLayersNames.LAYER_NAME_COMPARER"/>.
        /// </summary>
        /// <remarks>
        /// Available after <see cref="SentisInferenceDnn.ReadNet"/>; does not require <see cref="SetPreferableTarget"/>.
        /// </remarks>
        public List<string> GetUnconnectedOutLayersNames()
        {
            ThrowIfDisposed();
            if (_cachedUnconnectedOutLayersNames != null)
            {
                return new List<string>(_cachedUnconnectedOutLayersNames);
            }

            List<string> raw = GetUnconnectedOutLayersNamesFromModel(_model);
            _cachedUnconnectedOutLayersNames = DnnInferenceNetUnconnectedOutLayersNames.CreateSortedCopy(raw);
            return new List<string>(_cachedUnconnectedOutLayersNames);
        }

        /// <summary>
        /// Sets the network input. Derives <c>TensorShape</c> from <paramref name="blob"/>, validates against model
        /// metadata, allocates or reallocates the default (first) input <c>Tensor&lt;float&gt;</c> when the shape
        /// changes, then uploads <paramref name="blob"/>.
        /// </summary>
        public void SetInput(Mat blob)
        {
            ThrowIfDisposed();
            EnsureWorkerInitialized();
            ValidateSetInputBlob(blob);
            EnsureInputForBlob(_defaultInputName, blob);
            UploadMatToTensorFloat(blob, _inputTensor);
        }

        /// <summary>
        /// Sets the network input for the tensor <paramref name="inputName"/>. Derives <c>TensorShape</c> from
        /// <paramref name="blob"/>, validates against model metadata, allocates or reallocates the input
        /// <c>Tensor&lt;float&gt;</c> when the shape changes, then uploads <paramref name="blob"/>.
        /// </summary>
        /// <remarks>
        /// May be called multiple times with the same or different <paramref name="inputName"/> values before
        /// <see cref="Forward(string)"/> or
        /// <see cref="Forward(System.Collections.Generic.List{Mat}, System.Collections.Generic.List{string})"/>.
        /// </remarks>
        public void SetInput(Mat blob, string inputName)
        {
            ThrowIfDisposed();
            EnsureWorkerInitialized();
            ValidateSetInputBlob(blob);

            if (inputName == null)
            {
                throw new ArgumentNullException(nameof(inputName));
            }

            EnsureInputForBlob(inputName, blob);
            UploadMatToTensorFloat(blob, _inputTensors[inputName]);
        }

        /// <summary>
        /// Runs a forward pass. <paramref name="outBlobNames"/> must equal the list from
        /// <see cref="GetUnconnectedOutLayersNames"/> in order and count.
        /// </summary>
        /// <param name="outputBlobs">Cleared and filled with outputs; see class remarks for ownership.</param>
        /// <param name="outBlobNames">
        /// Output names in <see cref="DnnInferenceNetUnconnectedOutLayersNames.LAYER_NAME_COMPARER"/> order,
        /// matching <see cref="GetUnconnectedOutLayersNames"/>.
        /// </param>
        public void Forward(List<Mat> outputBlobs, List<string> outBlobNames)
        {
            ThrowIfDisposed();
            EnsureWorkerInitialized();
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
            outputBlobs.Clear();
            ExecuteForwardIntoListMat(outputBlobs);
        }

        /// <summary>
        /// Runs a forward pass and returns the output <see cref="Mat"/> for <paramref name="outputName"/>.
        /// </summary>
        /// <param name="outputName">Output layer or tensor name.</param>
        /// <returns>The output <see cref="Mat"/> for <paramref name="outputName"/>; see class remarks for ownership.</returns>
        public Mat Forward(string outputName)
        {
            ThrowIfDisposed();
            EnsureWorkerInitialized();
            if (outputName == null)
            {
                throw new ArgumentNullException(nameof(outputName));
            }

            ExecuteForwardIntoSingleMat(outputName);
            return GetOutputMatForName(outputName);
        }

        /// <summary>
        /// Asynchronous forward pass using <c>ReadbackAndCloneAsync</c> for outputs.
        /// </summary>
        /// <remarks>
        /// Requires <see cref="SetPreferableTarget"/> first.
        /// <paramref name="outBlobNames"/> must match <see cref="GetUnconnectedOutLayersNames"/> (same as <see cref="Forward"/>).
        /// </remarks>
        public async Task ForwardAsync(List<Mat> outputBlobs, List<string> outBlobNames, CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed();
            EnsureWorkerInitialized();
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

            outputBlobs.Clear();
            await ExecuteForwardIntoListMatAsync(outputBlobs, cancellationToken);
        }

        /// <summary>
        /// Asynchronous forward pass for a single named output using <c>ReadbackAndCloneAsync</c>.
        /// </summary>
        /// <remarks>
        /// Requires <see cref="SetPreferableTarget"/> first. Ownership matches synchronous <see cref="Forward(string)"/>.
        /// </remarks>
        public async Task<Mat> ForwardAsync(string outputName, CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed();
            EnsureWorkerInitialized();
            if (outputName == null)
            {
                throw new ArgumentNullException(nameof(outputName));
            }

            await ExecuteForwardIntoSingleMatAsync(outputName, cancellationToken);
            return GetOutputMatForName(outputName);
        }

        /// <summary>
        /// Asynchronous forward pass using <c>ReadbackAndCloneAsync</c> for outputs.
        /// </summary>
        /// <remarks>
        /// <para><c>@deprecated</c> Use <see cref="ForwardAsync(List{Mat}, List{string}, CancellationToken)"/> instead.</para>
        /// <para>
        /// Requires <see cref="SetPreferableTarget"/> first.
        /// <paramref name="outBlobNames"/> must match <see cref="GetUnconnectedOutLayersNames"/> (same as <see cref="Forward"/>).
        /// </para>
        /// </remarks>
        [Obsolete("Use ForwardAsync(). ForwardTaskAsync() is obsolete.")]
        public Task ForwardTaskAsync(List<Mat> outputBlobs, List<string> outBlobNames, CancellationToken cancellationToken = default) =>
            ForwardAsync(outputBlobs, outBlobNames, cancellationToken);

        /// <summary>
        /// Asynchronous forward pass for a single named output using <c>ReadbackAndCloneAsync</c>.
        /// </summary>
        /// <remarks>
        /// <para><c>@deprecated</c> Use <see cref="ForwardAsync(string, CancellationToken)"/> instead.</para>
        /// <para>
        /// Requires <see cref="SetPreferableTarget"/> first. Ownership matches synchronous <see cref="Forward(string)"/>.
        /// </para>
        /// </remarks>
        [Obsolete("Use ForwardAsync(). ForwardTaskAsync() is obsolete.")]
        public Task<Mat> ForwardTaskAsync(string outputName, CancellationToken cancellationToken = default) =>
            ForwardAsync(outputName, cancellationToken);

        /// <summary>
        /// Releases the Sentis <c>Worker</c>, input tensors, and owned output <see cref="Mat"/> buffers.
        /// </summary>
        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            ReleaseResources();
        }

        // Private Methods
        /// <summary>
        /// Takes ownership of a loaded Sentis <c>Model</c>. Does not create a Sentis <c>Worker</c>; call
        /// <see cref="SetPreferableTarget"/> before inference.
        /// </summary>
        /// <param name="model">Sentis <c>Model</c> loaded by <see cref="SentisInferenceDnn.ReadNet"/>.</param>
        internal SentisInferenceNet(SentisModel model)
        {
            if (model.inputs == null || model.inputs.Count == 0)
            {
                throw new InvalidOperationException("Model has no inputs; cannot create input tensor.");
            }

            _model = model;
            _inputDynamicShapes = new Dictionary<string, DynamicTensorShape>(_model.inputs.Count, DnnInferenceNetUnconnectedOutLayersNames.LAYER_NAME_COMPARER);
            for (int i = 0; i < _model.inputs.Count; i++)
            {
                var inputDesc = _model.inputs[i];
                _inputDynamicShapes[inputDesc.name] = inputDesc.shape;
            }

            _defaultInputName = _model.inputs[0].name;
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(SentisInferenceNet));
            }
        }

        private void EnsureWorkerInitialized()
        {
            if (_worker == null)
            {
                throw new InvalidOperationException(
                    "Sentis worker is not initialized; call SetPreferableTarget before this operation.");
            }
        }

        private void EnsureUnconnectedOutLayersNamesCached()
        {
            if (_cachedUnconnectedOutLayersNames != null)
            {
                return;
            }

            _ = GetUnconnectedOutLayersNames();
        }

        private static void ValidateSetInputBlob(Mat blob)
        {
            if (blob == null)
            {
                throw new ArgumentNullException(nameof(blob));
            }

            blob.ThrowIfDisposed();
        }

        private void EnsureInputsConfigured()
        {
            if (_cachedInputShapes == null || _cachedInputShapes.Count == 0)
            {
                throw new InvalidOperationException("Call SetInput before Forward.");
            }

            for (int i = 0; i < _model.inputs.Count; i++)
            {
                string name = _model.inputs[i].name;
                if (!_cachedInputShapes.ContainsKey(name))
                {
                    throw new InvalidOperationException($"Input '{name}' was not set. Call SetInput before Forward.");
                }
            }
        }

        private void EnsureInputForBlob(string inputName, Mat blob)
        {
            if (!_inputDynamicShapes.TryGetValue(inputName, out DynamicTensorShape modelShape))
            {
                throw new ArgumentException($"Model has no input named '{inputName}'.", nameof(inputName));
            }

            if (_cachedInputShapes.TryGetValue(inputName, out TensorShape cachedShape) &&
                BlobMatchesTensorShape(blob, cachedShape))
            {
                return;
            }

            TensorShape blobShape = MatToTensorShape(blob);
            ValidateBlobShapeAgainstDynamicShape(modelShape, blobShape);

            if (_inputTensors.TryGetValue(inputName, out Tensor<float> existingTensor))
            {
                existingTensor.Dispose();
            }

            var inputTensor = new Tensor<float>(blobShape);
            _inputTensors[inputName] = inputTensor;
            _worker.SetInput(inputName, inputTensor);
            _cachedInputShapes[inputName] = blobShape;

            if (DnnInferenceNetUnconnectedOutLayersNames.LAYER_NAME_COMPARER.Equals(inputName, _defaultInputName))
            {
                _inputTensor = inputTensor;
            }

            _outputsNeedRebuild = true;
        }

        private void EnsureOutputMats()
        {
            EnsureUnconnectedOutLayersNamesCached();
            int n = _cachedUnconnectedOutLayersNames.Count;
            bool needRebuild = _outputsNeedRebuild || _outputMats == null || _cachedOutputShapes == null;

            if (!needRebuild)
            {
                for (int i = 0; i < n; i++)
                {
                    var outputTensor = (Tensor<float>)_worker.PeekOutput(_cachedUnconnectedOutLayersNames[i]);
                    if (!TensorShapesEqual(outputTensor.shape, _cachedOutputShapes[i]))
                    {
                        needRebuild = true;
                        break;
                    }
                }
            }

            if (!needRebuild)
            {
                return;
            }

            DisposeOutputMatsOnly();
            _outputMats = CreateMatBuffersForOutputs(_worker, _cachedUnconnectedOutLayersNames);
            _cachedOutputShapes = new TensorShape[n];
            for (int i = 0; i < n; i++)
            {
                var outputTensor = (Tensor<float>)_worker.PeekOutput(_cachedUnconnectedOutLayersNames[i]);
                _cachedOutputShapes[i] = outputTensor.shape;
            }

            _outputsNeedRebuild = false;
        }

        private void DisposeOutputMatsOnly()
        {
            if (_outputMats == null)
            {
                return;
            }

            for (int i = 0; i < _outputMats.Length; i++)
            {
                _outputMats[i]?.Dispose();
            }

            _outputMats = null;
            _cachedOutputShapes = null;
        }

        private void ExecuteForwardIntoListMat(List<Mat> destinationList)
        {
            EnsureInputsConfigured();
            _worker.Schedule();
            EnsureOutputMats();
            ReadOutputsIntoListMat(_worker, _cachedUnconnectedOutLayersNames, _outputMats, destinationList);
        }

        private void ExecuteForwardIntoSingleMat(string outputName)
        {
            EnsureInputsConfigured();
            _worker.Schedule();
            EnsureOutputMats();
            Mat outputMat = GetOutputMatForName(outputName);
            ReadOutputIntoSingleMat(_worker, outputName, outputMat);
        }

        private async Task ExecuteForwardIntoListMatAsync(List<Mat> destinationList, CancellationToken cancellationToken)
        {
            EnsureInputsConfigured();
            cancellationToken.ThrowIfCancellationRequested();
            _worker.Schedule();
            cancellationToken.ThrowIfCancellationRequested();
            EnsureOutputMats();
            await ReadOutputsIntoListMatAsync(
                _worker,
                _cachedUnconnectedOutLayersNames,
                _outputMats,
                destinationList,
                cancellationToken);
        }

        private async Task ExecuteForwardIntoSingleMatAsync(string outputName, CancellationToken cancellationToken)
        {
            EnsureInputsConfigured();
            cancellationToken.ThrowIfCancellationRequested();
            _worker.Schedule();
            cancellationToken.ThrowIfCancellationRequested();
            EnsureOutputMats();
            Mat outputMat = GetOutputMatForName(outputName);
            await ReadOutputIntoSingleMatAsync(_worker, outputName, outputMat, cancellationToken);
        }

        private void ReleaseResources()
        {
            DisposeOutputMatsOnly();

            if (_inputTensors != null)
            {
                foreach (var entry in _inputTensors)
                {
                    entry.Value?.Dispose();
                }

                _inputTensors = null;
            }

            _inputTensor = null;
            _inputDynamicShapes = null;
            _cachedInputShapes = null;
            _outputsNeedRebuild = false;
            _defaultInputName = null;
            _cachedUnconnectedOutLayersNames = null;
            _worker?.Dispose();
            _worker = null;
            _model = null;
        }

        private Mat GetOutputMatForName(string outputName)
        {
            EnsureUnconnectedOutLayersNamesCached();
            if (_outputMats == null)
            {
                throw new InvalidOperationException("Sentis output buffers are not allocated; call Forward after SetInput.");
            }

            for (int i = 0; i < _cachedUnconnectedOutLayersNames.Count; i++)
            {
                if (DnnInferenceNetUnconnectedOutLayersNames.LAYER_NAME_COMPARER.Equals(_cachedUnconnectedOutLayersNames[i], outputName))
                {
                    return _outputMats[i];
                }
            }

            throw new ArgumentException(
                $"Output name '{outputName}' is not among model outputs returned by GetUnconnectedOutLayersNames().",
                nameof(outputName));
        }

        private static TensorShape MatToTensorShape(Mat blob)
        {
            if (blob.type() != CvType.CV_32F)
            {
                throw new ArgumentException("Input Mat must be CV_32FC1.", nameof(blob));
            }

            if (!blob.isContinuous())
            {
                throw new ArgumentException("Input Mat must be continuous.", nameof(blob));
            }

            int rank = blob.dims();
            if (rank <= 0 || rank > 8)
            {
                throw new ArgumentException($"Input Mat rank must be between 1 and 8, got {rank}.", nameof(blob));
            }

            var dims = new int[rank];
            for (int i = 0; i < rank; i++)
            {
                dims[i] = blob.size(i);
                if (dims[i] <= 0)
                {
                    throw new ArgumentException($"Input Mat dimension {i} must be positive, got {dims[i]}.", nameof(blob));
                }
            }

            return new TensorShape(dims);
        }

        /// <summary>
        /// Compares a blob against a cached input <see cref="TensorShape"/> without allocating a new shape.
        /// </summary>
        /// <remarks>
        /// Used on the SetInput hot path when the input tensor is already allocated. Returns <c>false</c> when the
        /// layout differs or when full validation via <see cref="MatToTensorShape"/> is required.
        /// </remarks>
        private static bool BlobMatchesTensorShape(Mat blob, TensorShape shape)
        {
            if (blob.type() != CvType.CV_32F || !blob.isContinuous())
            {
                return false;
            }

            int rank = blob.dims();
            if (rank != shape.rank)
            {
                return false;
            }

            for (int i = 0; i < rank; i++)
            {
                if (blob.size(i) != shape[i])
                {
                    return false;
                }
            }

            return true;
        }

        private static void ValidateBlobShapeAgainstDynamicShape(DynamicTensorShape modelShape, TensorShape blobShape)
        {
            if (modelShape.isRankDynamic)
            {
                throw new NotSupportedException("Models with dynamic rank are not supported by SentisInferenceNet.");
            }

            int modelRank = modelShape.rank;
            if (blobShape.rank != modelRank)
            {
                throw new ArgumentException(
                    $"Input Mat rank ({blobShape.rank}) does not match model input rank ({modelRank}).");
            }

            for (int i = 0; i < modelRank; i++)
            {
                int modelDim = modelShape.Get(i);
                int blobDim = blobShape[i];
                if (modelDim >= 0 && modelDim != blobDim)
                {
                    throw new ArgumentException(
                        $"Input Mat dimension {i} ({blobDim}) does not match model constraint ({modelDim}).");
                }
            }
        }

        private static bool TensorShapesEqual(TensorShape a, TensorShape b)
        {
            if (a.rank != b.rank)
            {
                return false;
            }

            for (int i = 0; i < a.rank; i++)
            {
                if (a[i] != b[i])
                {
                    return false;
                }
            }

            return true;
        }

        private static int[] TensorShapeToMatDims(TensorShape shape)
        {
            int rank = shape.rank;
            var dims = new int[rank];
            for (int j = 0; j < rank; j++)
            {
                dims[j] = shape[j];
            }

            return dims;
        }

        /// <summary>
        /// Uploads a validated Sentis input blob via a <see cref="NativeArray{T}"/> view over OpenCV native memory.
        /// </summary>
        /// <remarks>
        /// Called from <see cref="SetInput(Mat)"/> / <see cref="SetInput(Mat, string)"/> after
        /// <see cref="MatToTensorShape"/> validation. The caller must keep <paramref name="blob"/> alive until Upload returns.
        /// </remarks>
        private static void UploadMatToTensorFloat(Mat blob, Tensor<float> tensor)
        {
            long byteLength = blob.elemSize() * blob.total();
            if (byteLength > int.MaxValue)
            {
                throw new ArgumentException("Input Mat byte size exceeds NativeArray length limit.", nameof(blob));
            }

            int floatCount = (int)byteLength / sizeof(float);

            unsafe
            {
                NativeArray<float> view = NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<float>(
                    (void*)blob.ptr(0), floatCount, Allocator.None);

#if ENABLE_UNITY_COLLECTIONS_CHECKS
                AtomicSafetyHandle safety = AtomicSafetyHandle.Create();
                NativeArrayUnsafeUtility.SetAtomicSafetyHandle(ref view, safety);
#endif

                try
                {
                    tensor.Upload(view);
                }
                finally
                {
#if ENABLE_UNITY_COLLECTIONS_CHECKS
                    AtomicSafetyHandle.Release(safety);
#endif
                }
            }
        }

        private static void TensorFloatToMatFromReadback(Tensor<float> cpuTensor, Mat destination)
        {
            ReadOnlySpan<float> src = cpuTensor.AsReadOnlySpan();
            src.CopyTo(destination.AsSpan<float>());
        }

        private static bool TryCopyCpuOutputIntoMat(Tensor<float> outputTensor, Mat destination)
        {
            if (outputTensor.backendType != BackendType.CPU)
            {
                return false;
            }

            outputTensor.CompleteAllPendingOperations();

            if (!outputTensor.IsReadbackRequestDone())
            {
                return false;
            }

            outputTensor.AsReadOnlySpan().CopyTo(destination.AsSpan<float>());
            return true;
        }

        private static void CopyOutputTensorIntoMat(Tensor<float> outputTensor, Mat destination)
        {
            if (TryCopyCpuOutputIntoMat(outputTensor, destination))
            {
                return;
            }

            LogWebGpuReadbackAndCloneWarningIfNeeded();
            using (Tensor<float> cpuTensor = (Tensor<float>)outputTensor.ReadbackAndClone())
            {
                TensorFloatToMatFromReadback(cpuTensor, destination);
            }
        }

        private static async Task CopyOutputTensorIntoMatAsync(
            Tensor<float> outputTensor,
            Mat destination,
            CancellationToken cancellationToken)
        {
            if (TryCopyCpuOutputIntoMat(outputTensor, destination))
            {
                cancellationToken.ThrowIfCancellationRequested();
                return;
            }

            using (Tensor<float> cpuTensor = await outputTensor.ReadbackAndCloneAsync())
            {
                TensorFloatToMatFromReadback(cpuTensor, destination);
            }

            cancellationToken.ThrowIfCancellationRequested();
        }

        private static List<string> GetUnconnectedOutLayersNamesFromModel(SentisModel model)
        {
            if (model.outputs == null || model.outputs.Count == 0)
            {
                return new List<string>();
            }

            var list = new List<string>(model.outputs.Count);
            foreach (var output in model.outputs)
            {
                list.Add(output.name);
            }

            return list;
        }

        private static Mat[] CreateMatBuffersForOutputs(SentisWorker worker, List<string> outLayersNames)
        {
            if (outLayersNames.Count == 0)
            {
                throw new ArgumentException("outLayersNames must contain at least one output name.", nameof(outLayersNames));
            }

            int n = outLayersNames.Count;
            var mats = new Mat[n];
            for (int i = 0; i < n; i++)
            {
                var t = (Tensor<float>)worker.PeekOutput(outLayersNames[i]);
                mats[i] = new Mat(TensorShapeToMatDims(t.shape), CvType.CV_32FC1);
            }

            return mats;
        }

        private static void LogWebGpuReadbackAndCloneWarningIfNeeded()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.WebGPU)
            {
                EngineLog.LogWarning(nameof(SentisInferenceNet) + ": On WebGL with WebGPU, Sentis may be unavailable due to ReadbackAndClone limitations.");
            }
#endif
        }

        private static void ReadOutputsIntoListMat(
            SentisWorker worker,
            List<string> outLayersNames,
            Mat[] outputMats,
            List<Mat> destinationList)
        {
            for (int i = 0; i < outLayersNames.Count; i++)
            {
                var outputTensor = (Tensor<float>)worker.PeekOutput(outLayersNames[i]);
                CopyOutputTensorIntoMat(outputTensor, outputMats[i]);
                destinationList.Add(outputMats[i]);
            }
        }

        private static void ReadOutputIntoSingleMat(SentisWorker worker, string outputName, Mat outputMat)
        {
            var outputTensor = (Tensor<float>)worker.PeekOutput(outputName);
            CopyOutputTensorIntoMat(outputTensor, outputMat);
        }

        private static async Task ReadOutputsIntoListMatAsync(
            SentisWorker worker,
            List<string> outLayersNames,
            Mat[] outputMats,
            List<Mat> destinationList,
            CancellationToken cancellationToken)
        {
            int n = outLayersNames.Count;
            var firstTensor = (Tensor<float>)worker.PeekOutput(outLayersNames[0]);

            if (firstTensor.backendType == BackendType.CPU)
            {
                for (int i = 0; i < n; i++)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    var outputTensor = (Tensor<float>)worker.PeekOutput(outLayersNames[i]);
                    CopyOutputTensorIntoMat(outputTensor, outputMats[i]);
                    destinationList.Add(outputMats[i]);
                }

                return;
            }

            var readbackAwaitables = new Awaitable<Tensor<float>>[n];
            for (int i = 0; i < n; i++)
            {
                var outputTensor = (Tensor<float>)worker.PeekOutput(outLayersNames[i]);
                readbackAwaitables[i] = outputTensor.ReadbackAndCloneAsync();
            }

            for (int i = 0; i < n; i++)
            {
                using (Tensor<float> cpuTensor = await readbackAwaitables[i])
                {
                    TensorFloatToMatFromReadback(cpuTensor, outputMats[i]);
                    destinationList.Add(outputMats[i]);
                }
            }

            cancellationToken.ThrowIfCancellationRequested();
        }

        private static async Task ReadOutputIntoSingleMatAsync(
            SentisWorker worker,
            string outputName,
            Mat outputMat,
            CancellationToken cancellationToken)
        {
            var outputTensor = (Tensor<float>)worker.PeekOutput(outputName);
            await CopyOutputTensorIntoMatAsync(outputTensor, outputMat, cancellationToken);
        }
    }
#endif
}
