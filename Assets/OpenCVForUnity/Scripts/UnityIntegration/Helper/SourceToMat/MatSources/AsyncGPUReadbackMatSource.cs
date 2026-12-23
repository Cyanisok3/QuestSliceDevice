using System;
using System.Threading;
using System.Threading.Tasks;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.Extensions.SourceToMat;
using OpenCVForUnity.UnityIntegration.Helper.SourceToMat.Grabbers;
using OpenCVForUnity.UnityIntegration.Helper.SourceToMat.Options;
using UnityEngine;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat
{
    /// <summary>
    /// <c>AsyncGPUReadback</c>-backed <see cref="MatSourceBase"/> that implements
    /// <see cref="IUnityTextureMatSource"/>.
    /// </summary>
    public sealed class AsyncGPUReadbackMatSource : MatSourceBase, IUnityTextureMatSource
    {
        private readonly AsyncGPUReadbackFrameGrabber _textureGrabber;
        private FPSThrottle _fpsThrottle;
        private float _requestedMatUpdateFPS = 30f;

        /// <summary>
        /// Initializes a new instance of the <see cref="AsyncGPUReadbackMatSource"/> class.
        /// </summary>
        /// <param name="grabber">The async GPU readback grabber.</param>
        public AsyncGPUReadbackMatSource(AsyncGPUReadbackFrameGrabber grabber)
            : base(grabber, orientationCorrector: null)
        {
            _textureGrabber = grabber ?? throw new ArgumentNullException(nameof(grabber));
            _textureGrabber.ErrorOccurred += OnGrabberError;
            _fpsThrottle = new FPSThrottle(_requestedMatUpdateFPS);
        }

        // Public Properties
        /// <inheritdoc/>
        public Texture SourceTexture
        {
            get => _textureGrabber.SourceTexture;
            set => _textureGrabber.SourceTexture = value;
        }

        /// <inheritdoc/>
        public float RequestedMatUpdateFPS
        {
            get => _requestedMatUpdateFPS;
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
        /// Initializes the source using one-shot open options projected onto
        /// <see cref="SourceTexture"/> and <see cref="RequestedMatUpdateFPS"/>.
        /// </summary>
        /// <param name="options">Async GPU readback open options to project before initialization.</param>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>A task that completes when initialization finishes.</returns>
        public Task InitializeAsync(AsyncGPUReadbackOpenOptions options, CancellationToken cancellationToken = default)
        {
            if (options != null)
            {
                SourceTexture = options.SourceTexture;
                RequestedMatUpdateFPS = options.MatUpdateFPS;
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

            await base.PlayAsync(cancellationToken).ConfigureAwait(false);
            _textureGrabber.BeginCapture();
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
            _textureGrabber.PauseCapture();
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
            _textureGrabber.StopCapture();
            _fpsThrottle.IsPaused = true;
        }

        /// <inheritdoc/>
        public override void Tick(float deltaTime)
        {
            _fpsThrottle.Update(deltaTime, () => _textureGrabber.RequestCapture());
            base.Tick(deltaTime);
        }

        /// <inheritdoc/>
        protected override void SyncGrabberBeforeOpen()
        {
        }

        /// <inheritdoc/>
        protected override SourceToMatColorFormat InferGrabberColorFormat(Mat workingMat)
        {
            return SourceToMatColorFormat.RGBA;
        }

        // Private Methods
        private void OnGrabberError(SourceToMatErrorCode errorCode, string message)
        {
            RaiseError(errorCode, message);
        }
    }
}
