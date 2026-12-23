using System;
using System.Threading;
using System.Threading.Tasks;
using OpenCVForUnity.Extensions.SourceToMat.Grabbers;
using OpenCVForUnity.Extensions.SourceToMat.Options;

namespace OpenCVForUnity.Extensions.SourceToMat
{
    /// <summary>
    /// Still-image <see cref="MatSourceBase"/> that implements <see cref="IImageFileMatSource"/> and
    /// <see cref="IMatUpdateFPSControllable"/>.
    /// </summary>
    /// <remarks>
    /// <c>ConfigureAwait(false)</c> is used only after <see cref="MatSourceBase.PlayAsync"/>,
    /// <see cref="MatSourceBase.PauseAsync"/>, and <see cref="MatSourceBase.StopAsync"/> complete
    /// (post-restore playback-state chain). It is not used before grabber open/close on initialization paths.
    /// </remarks>
    public sealed class ImageFileMatSource : MatSourceBase, IImageFileMatSource, IMatUpdateFPSControllable
    {
        private readonly ImageFileFrameGrabber _imageGrabber;
        private FPSThrottle _fpsThrottle;
        private int _deliveredCount;
        private float _requestedMatUpdateFPS = 30f;
        private bool _repeat = true;

        /// <summary>
        /// Initializes a new instance of the <see cref="ImageFileMatSource"/> class.
        /// </summary>
        /// <param name="grabber">The OpenCV image file grabber.</param>
        /// <param name="orientationCorrector">Optional orientation corrector.</param>
        public ImageFileMatSource(ImageFileFrameGrabber grabber, IFrameOrientationCorrector orientationCorrector = null)
            : base(grabber, orientationCorrector)
        {
            _imageGrabber = grabber ?? throw new ArgumentNullException(nameof(grabber));
            _imageGrabber.ErrorOccurred += OnGrabberError;
            _fpsThrottle = new FPSThrottle(_requestedMatUpdateFPS);
        }

        // Public Properties
        /// <inheritdoc/>
        public string RequestedImageFilePath { get; set; } = string.Empty;

        /// <inheritdoc/>
        public bool Repeat
        {
            get { return _repeat; }
            set
            {
                if (_repeat != value)
                {
                    _repeat = value;
                    _deliveredCount = 0;
                }
            }
        }

        /// <inheritdoc/>
        public float RequestedMatUpdateFPS
        {
            get { return _requestedMatUpdateFPS; }
            set
            {
                if (_requestedMatUpdateFPS != value)
                {
                    _requestedMatUpdateFPS = value;
                    _fpsThrottle = new FPSThrottle(_requestedMatUpdateFPS);
                }
            }
        }

        /// <inheritdoc/>
        public float MatUpdateFPS => _requestedMatUpdateFPS;

        // Public Methods
        /// <summary>
        /// Initializes the source using one-shot open options projected onto <see cref="RequestedImageFilePath"/> and <see cref="Repeat"/>.
        /// </summary>
        /// <param name="options">Image open options to project before initialization.</param>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>A task that completes when initialization finishes.</returns>
        public Task InitializeAsync(ImageFileOpenOptions options, CancellationToken cancellationToken = default)
        {
            if (options != null)
            {
                SourceToMatOpenOptionsProjection.Apply(options, this);
            }

            return InitializeAsync(cancellationToken);
        }

        /// <inheritdoc/>
        public override async Task PlayAsync(CancellationToken cancellationToken = default)
        {
            if (IsInitializing)
            {
                await base.PlayAsync(cancellationToken).ConfigureAwait(false);
                return;
            }

            if (State == MatSourceState.Ready)
            {
                _deliveredCount = 0;
            }

            await base.PlayAsync(cancellationToken).ConfigureAwait(false);
            _fpsThrottle.IsPaused = false;
        }

        /// <inheritdoc/>
        public override async Task PauseAsync(CancellationToken cancellationToken = default)
        {
            if (IsInitializing)
            {
                await base.PauseAsync(cancellationToken).ConfigureAwait(false);
                return;
            }

            await base.PauseAsync(cancellationToken).ConfigureAwait(false);
            _fpsThrottle.IsPaused = true;
        }

        /// <inheritdoc/>
        public override async Task StopAsync(CancellationToken cancellationToken = default)
        {
            if (IsInitializing)
            {
                await base.StopAsync(cancellationToken).ConfigureAwait(false);
                return;
            }

            await base.StopAsync(cancellationToken).ConfigureAwait(false);
            _fpsThrottle.IsPaused = true;
        }

        /// <inheritdoc/>
        public override void Tick(float deltaTime)
        {
            if (!Repeat && _deliveredCount > 0)
            {
                ClearDidUpdateThisFrame();
                return;
            }

            if (!_fpsThrottle.Update(deltaTime, () => base.Tick(deltaTime)))
            {
                ClearDidUpdateThisFrame();
            }
            else if (DidUpdateThisFrame)
            {
                _deliveredCount++;
            }
        }

        /// <inheritdoc/>
        protected override void SyncGrabberBeforeOpen()
        {
            _imageGrabber.ImageFilePath = RequestedImageFilePath;
        }

        // Private Methods
        private void OnGrabberError(SourceToMatErrorCode errorCode, string message)
        {
            RaiseError(errorCode, message);
        }
    }
}
