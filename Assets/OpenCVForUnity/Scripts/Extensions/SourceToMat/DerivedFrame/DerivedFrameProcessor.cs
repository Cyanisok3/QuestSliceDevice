using System;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.ImgprocModule;

namespace OpenCVForUnity.Extensions.SourceToMat.DerivedFrame
{
    /// <summary>
    /// Default implementation of <see cref="IDerivedFrameProcessor"/> for a single named derived frame.
    /// </summary>
    public sealed class DerivedFrameProcessor : IDerivedFrameProcessor, IDerivedFrame, IDisposable
    {
        private const string OUTPUT_MAT_DISPOSED_WARNING =
            "DerivedFrameProcessor:: Please do not dispose of the Mat returned by FrameMat as it will be reused.";

        // Private Fields
        private readonly DerivedFrameSettings _settings;
        private Mat _outputBuffer;
        private Mat _scaledBuffer;
        private SourceToMatColorFormat _sourceOutputColorFormat;
        private int _sourceFrameCounter;
        private bool _didUpdateThisFrame;
        private int _frameWidth;
        private int _frameHeight;
        private bool _disposed;

        // Constructors
        /// <summary>
        /// Initializes a new instance of the <see cref="DerivedFrameProcessor"/> class.
        /// </summary>
        /// <param name="settings">Derived frame configuration. <see cref="DerivedFrameSettings.Name"/> must be non-empty.</param>
        /// <exception cref="ArgumentNullException"><paramref name="settings"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException"><see cref="DerivedFrameSettings.Name"/> is null or empty.</exception>
        public DerivedFrameProcessor(DerivedFrameSettings settings)
        {
            if (settings == null)
            {
                throw new ArgumentNullException(nameof(settings), "Settings cannot be null.");
            }

            if (string.IsNullOrEmpty(settings.Name))
            {
                throw new ArgumentException("Derived frame name is required.", nameof(settings));
            }

            _settings = settings;
        }

        // Public Properties
        /// <inheritdoc/>
        public string Name => _settings.Name;

        /// <inheritdoc/>
        public DerivedFrameSettings Settings => _settings;

        /// <inheritdoc/>
        public Mat FrameMat => _outputBuffer;

        /// <inheritdoc/>
        public bool DidUpdateThisFrame => _didUpdateThisFrame;

        /// <inheritdoc/>
        public int Width => _frameWidth;

        /// <inheritdoc/>
        public int Height => _frameHeight;

        /// <inheritdoc/>
        public SourceToMatColorFormat OutputColorFormat => GetEffectiveOutputColorFormat();

        // Public Methods
        /// <inheritdoc/>
        public bool TryGetOutputLayout(Mat sourceFrameMat, out FrameMatLayoutSignature layoutSignature)
        {
            if (sourceFrameMat == null || sourceFrameMat.IsDisposed)
            {
                layoutSignature = default;
                return false;
            }

            int outputCols = ComputeScaledDimension(sourceFrameMat.cols());
            int outputRows = ComputeScaledDimension(sourceFrameMat.rows());
            int outputMatType = GetOutputMatType(GetEffectiveOutputColorFormat());
            layoutSignature = new FrameMatLayoutSignature(outputCols, outputRows, outputMatType);
            return true;
        }

        /// <inheritdoc/>
        public DerivedFrameDecision Evaluate(DerivedFrameContext context)
        {
            _sourceOutputColorFormat = context.SourceOutputColorFormat;

            if (!context.SourceDidUpdateThisFrame)
            {
                return DerivedFrameDecision.Skip;
            }

            _sourceFrameCounter++;
            int processEveryNFrames = GetProcessEveryNFrames();
            if ((_sourceFrameCounter - 1) % processEveryNFrames != 0)
            {
                return DerivedFrameDecision.Skip;
            }

            return DerivedFrameDecision.Recompute;
        }

        /// <inheritdoc/>
        public Mat Apply(Mat sourceFrameMat, Mat outputBuffer, DerivedFrameContext context)
        {
            ThrowIfDisposed();

            if (sourceFrameMat == null)
            {
                throw new ArgumentNullException(nameof(sourceFrameMat), "Source frame mat cannot be null.");
            }

            sourceFrameMat.ThrowIfDisposed();

            _sourceOutputColorFormat = context.SourceOutputColorFormat;
            SourceToMatColorFormat effectiveOutputColorFormat = GetEffectiveOutputColorFormat();
            int outputMatType = GetOutputMatType(effectiveOutputColorFormat);
            int outputCols = ComputeScaledDimension(sourceFrameMat.cols());
            int outputRows = ComputeScaledDimension(sourceFrameMat.rows());
            bool needsScale = !IsScaleRatioUnity();
            bool needsColorConvert = effectiveOutputColorFormat != _sourceOutputColorFormat;

            Mat destinationMat = outputBuffer;
            if (destinationMat == null ||
                destinationMat.IsDisposed ||
                destinationMat.cols() != outputCols ||
                destinationMat.rows() != outputRows ||
                destinationMat.type() != outputMatType)
            {
                destinationMat = EnsureOutputBuffer(outputCols, outputRows, outputMatType);
            }

            // Scale-only (same color): resize straight into the owned output buffer — no intermediate Mat.
            // Scale + color convert: resize into a source-typed scratch, then convert into the output.
            if (needsScale && !needsColorConvert)
            {
                ReleaseScaledBuffer();
                Imgproc.resize(sourceFrameMat, destinationMat, (width: outputCols, height: outputRows));
            }
            else if (needsScale)
            {
                EnsureScaledBuffer(outputCols, outputRows, sourceFrameMat.type());
                Imgproc.resize(sourceFrameMat, _scaledBuffer, (width: outputCols, height: outputRows));
                if (!SourceToMatUtils.TryCopyOrConvertColor(
                        _scaledBuffer,
                        destinationMat,
                        _sourceOutputColorFormat,
                        effectiveOutputColorFormat))
                {
                    _scaledBuffer.copyTo(destinationMat);
                }
            }
            else
            {
                ReleaseScaledBuffer();
                if (!SourceToMatUtils.TryCopyOrConvertColor(
                        sourceFrameMat,
                        destinationMat,
                        _sourceOutputColorFormat,
                        effectiveOutputColorFormat))
                {
                    sourceFrameMat.copyTo(destinationMat);
                }
            }

            _frameWidth = destinationMat.cols();
            _frameHeight = destinationMat.rows();
            return destinationMat;
        }

        /// <summary>
        /// Sets whether this derived frame published an update for the current tick.
        /// </summary>
        /// <param name="didUpdateThisFrame">Update flag for the current tick.</param>
        internal void SetDidUpdateThisFrame(bool didUpdateThisFrame)
        {
            _didUpdateThisFrame = didUpdateThisFrame;
        }

        /// <summary>
        /// Resets the source-frame counter used by <see cref="Evaluate"/>.
        /// </summary>
        internal void ResetTickState()
        {
            _sourceFrameCounter = 0;
            _didUpdateThisFrame = false;
        }

        /// <summary>
        /// Releases reusable output buffers.
        /// </summary>
        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _outputBuffer?.Dispose();
            _outputBuffer = null;
            ReleaseScaledBuffer();
            _frameWidth = 0;
            _frameHeight = 0;
            _disposed = true;
        }

        // Private Methods
        private void ThrowIfDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(DerivedFrameProcessor));
            }
        }

        private SourceToMatColorFormat GetEffectiveOutputColorFormat() =>
            _settings.OutputColorFormat ?? _sourceOutputColorFormat;

        private int GetProcessEveryNFrames()
        {
            return _settings.ProcessEveryNFrames <= 0 ? 1 : _settings.ProcessEveryNFrames;
        }

        private bool IsScaleRatioUnity()
        {
            return Math.Abs(_settings.ScaleRatio - 1f) < 1e-5f;
        }

        private int ComputeScaledDimension(int sourceDimension)
        {
            return Math.Max(1, (int)Math.Round(sourceDimension * _settings.ScaleRatio));
        }

        private static int GetOutputMatType(SourceToMatColorFormat colorFormat)
        {
            return CvType.CV_8UC(SourceToMatUtils.Channels(colorFormat));
        }

        private Mat EnsureOutputBuffer(int cols, int rows, int matType)
        {
            if (_outputBuffer != null && _outputBuffer.IsDisposed)
            {
                EngineLog.LogWarning(OUTPUT_MAT_DISPOSED_WARNING);
                _outputBuffer = null;
            }

            if (_outputBuffer == null ||
                _outputBuffer.cols() != cols ||
                _outputBuffer.rows() != rows ||
                _outputBuffer.type() != matType)
            {
                _outputBuffer?.Dispose();
                _outputBuffer = new Mat(rows, cols, matType);
            }

            return _outputBuffer;
        }

        private void EnsureScaledBuffer(int cols, int rows, int matType)
        {
            if (_scaledBuffer != null && _scaledBuffer.IsDisposed)
            {
                EngineLog.LogWarning(OUTPUT_MAT_DISPOSED_WARNING);
                _scaledBuffer = null;
            }

            if (_scaledBuffer == null ||
                _scaledBuffer.cols() != cols ||
                _scaledBuffer.rows() != rows ||
                _scaledBuffer.type() != matType)
            {
                _scaledBuffer?.Dispose();
                _scaledBuffer = new Mat(rows, cols, matType);
            }
        }

        private void ReleaseScaledBuffer()
        {
            _scaledBuffer?.Dispose();
            _scaledBuffer = null;
        }
    }
}
