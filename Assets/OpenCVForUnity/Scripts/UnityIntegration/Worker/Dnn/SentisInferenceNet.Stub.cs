using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using OpenCVForUnity.CoreModule;

#if !OPENCV_SENTIS_AVAILABLE

namespace OpenCVForUnity.UnityIntegration.Worker.DnnModule
{
    public sealed partial class SentisInferenceNet
    {
        // Private Fields
        private bool _disposed;

        // Public Methods
        /// <inheritdoc />
        public void SetPreferableBackend(int backendId)
        {
            ThrowIfUnavailable();
            _ = backendId;
        }

        /// <inheritdoc />
        public void SetPreferableTarget(int targetId)
        {
            ThrowIfUnavailable();
            _ = targetId;
        }

        /// <inheritdoc />
        public List<string> GetUnconnectedOutLayersNames()
        {
            ThrowIfUnavailable();
            throw new InvalidOperationException("Unreachable.");
        }

        /// <inheritdoc />
        public void SetInput(Mat blob)
        {
            ThrowIfUnavailable();
            _ = blob;
        }

        /// <inheritdoc />
        public void SetInput(Mat blob, string inputName)
        {
            ThrowIfUnavailable();
            _ = blob;
            _ = inputName;
        }

        /// <inheritdoc />
        public void Forward(List<Mat> outputBlobs, List<string> outBlobNames)
        {
            ThrowIfUnavailable();
            _ = outputBlobs;
            _ = outBlobNames;
        }

        /// <inheritdoc />
        public Mat Forward(string outputName)
        {
            ThrowIfUnavailable();
            _ = outputName;
            throw new InvalidOperationException("Unreachable.");
        }

        /// <inheritdoc />
        public Task ForwardAsync(List<Mat> outputBlobs, List<string> outBlobNames, CancellationToken cancellationToken = default)
        {
            ThrowIfUnavailable();
            _ = outputBlobs;
            _ = outBlobNames;
            _ = cancellationToken;
            throw new InvalidOperationException("Unreachable.");
        }

        /// <inheritdoc />
        public Task<Mat> ForwardAsync(string outputName, CancellationToken cancellationToken = default)
        {
            ThrowIfUnavailable();
            _ = outputName;
            _ = cancellationToken;
            throw new InvalidOperationException("Unreachable.");
        }

        /// <inheritdoc />
        [Obsolete("Use ForwardAsync(). ForwardTaskAsync() is obsolete.")]
        public Task ForwardTaskAsync(List<Mat> outputBlobs, List<string> outBlobNames, CancellationToken cancellationToken = default) =>
            ForwardAsync(outputBlobs, outBlobNames, cancellationToken);

        /// <inheritdoc />
        [Obsolete("Use ForwardAsync(). ForwardTaskAsync() is obsolete.")]
        public Task<Mat> ForwardTaskAsync(string outputName, CancellationToken cancellationToken = default) =>
            ForwardAsync(outputName, cancellationToken);

        /// <inheritdoc />
        public void Dispose()
        {
            _disposed = true;
        }

        // Private Methods
        private void ThrowIfUnavailable()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(SentisInferenceNet));
            }

            SentisInferenceDnn.ThrowIfUnavailable();
        }
    }
}

#endif
