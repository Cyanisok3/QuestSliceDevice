using System.Threading;
using System.Threading.Tasks;
using OpenCVForUnity.Extensions.SourceToMat;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat.Grabbers
{
    /// <summary>
    /// Optional playback control for Unity SourceToMat grabbers that drive a playing capture device or player.
    /// </summary>
    /// <remarks>
    /// Implement on grabbers such as <see cref="UnityVideoPlayerFrameGrabber"/> and WebCam texture grabbers.
    /// Still-image or static-texture grabbers omit this interface.
    /// Prefer <see cref="SourceToMatHostMarshaling.RunOnCapturedMainThreadAsync"/> for these methods.
    /// </remarks>
    public interface IUnityFrameGrabberPlayback
    {
        /// <summary>
        /// Starts or resumes playback on the underlying Unity capture device or player.
        /// </summary>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>A task that completes when playback has been requested on the Unity main thread.</returns>
        public Task BeginPlaybackAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Pauses playback on the underlying Unity capture device or player.
        /// </summary>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>A task that completes when pause has been applied on the Unity main thread.</returns>
        public Task PausePlaybackAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Stops playback on the underlying Unity capture device or player.
        /// </summary>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>A task that completes when stop has been applied on the Unity main thread.</returns>
        public Task StopPlaybackAsync(CancellationToken cancellationToken = default);
    }
}
