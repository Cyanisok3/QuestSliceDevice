using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.ImgcodecsModule;

namespace OpenCVForUnity.Extensions.SourceToMat.Grabbers
{
    /// <summary>
    /// OpenCV <c>Imgcodecs.imread</c>-based <see cref="IFrameGrabber"/> for still-image files.
    /// </summary>
    /// <remarks>
    /// Returns the same owned image buffer on every successful <see cref="TryGrab"/> call while open.
    /// Update throttling is the responsibility of <see cref="ImageFileMatSource"/> via <see cref="FPSThrottle"/>.
    /// </remarks>
    public sealed class ImageFileFrameGrabber : IFrameGrabber, IFrameGrabberLayoutFrame, IFrameGrabberOpenState, ISourceToMatErrorSource
    {
        private Mat _frameMat;
        private bool _isOpen;

        // Public Properties
        /// <summary>
        /// Gets or sets the image file path. Must be an absolute or host-resolved path before <see cref="OpenAsync"/>.
        /// </summary>
        public string ImageFilePath { get; set; } = string.Empty;

        /// <inheritdoc/>
        public bool IsOpen => _isOpen;

        // Public Events
        /// <inheritdoc/>
        public event Action<SourceToMatErrorCode, string> ErrorOccurred;

        // Public Methods
        /// <inheritdoc/>
        public Task OpenAsync(InitTimeoutBudget budget, CancellationToken cancellationToken = default)
        {
            if (budget == null)
            {
                throw new ArgumentNullException(nameof(budget));
            }

            cancellationToken.ThrowIfCancellationRequested();
            if (budget.IsExpired)
            {
                throw new OperationCanceledException();
            }

            CloseInternal();

            if (string.IsNullOrEmpty(ImageFilePath))
            {
                RaiseError(SourceToMatErrorCode.FILE_PATH_NOT_RESOLVED, ImageFilePath ?? string.Empty);
                return Task.CompletedTask;
            }

            if (!File.Exists(ImageFilePath))
            {
                RaiseError(SourceToMatErrorCode.IMAGE_FILE_NOT_EXIST, ImageFilePath);
                return Task.CompletedTask;
            }

            Mat loadedMat = Imgcodecs.imread(ImageFilePath, Imgcodecs.IMREAD_COLOR);
            if (loadedMat == null || loadedMat.empty())
            {
                loadedMat?.Dispose();
                RaiseError(SourceToMatErrorCode.IMAGE_FILE_INVALID, ImageFilePath);
                return Task.CompletedTask;
            }

            _frameMat = loadedMat;
            _isOpen = true;
            return Task.CompletedTask;
        }

        /// <inheritdoc/>
        public Task CloseAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            CloseInternal();
            return Task.CompletedTask;
        }

        /// <inheritdoc/>
        public bool TryGrab(out Mat frame)
        {
            if (!_isOpen || _frameMat == null || _frameMat.IsDisposed || _frameMat.empty())
            {
                frame = null;
                return false;
            }

            frame = _frameMat;
            return true;
        }

        /// <inheritdoc/>
        public bool TryGetLayoutFrame(out Mat frame)
        {
            if (!_isOpen || _frameMat == null || _frameMat.IsDisposed || _frameMat.empty())
            {
                frame = null;
                return false;
            }

            frame = _frameMat;
            return true;
        }

        /// <summary>
        /// Releases the owned image buffer.
        /// </summary>
        public void Dispose()
        {
            CloseInternal();
        }

        // Private Methods
        private void CloseInternal()
        {
            _frameMat?.Dispose();
            _frameMat = null;
            _isOpen = false;
        }

        private void RaiseError(SourceToMatErrorCode errorCode, string message)
        {
            ErrorOccurred?.Invoke(errorCode, message);
        }
    }
}
