using System;
using OpenCVForUnity.CoreModule;
using UnityEngine.Events;

namespace OpenCVForUnity.UnityIntegration.Helper.Source2Mat
{
    /// <summary>
    /// Base interface for converting various sources to Mat.
    /// </summary>
    [Obsolete("Use IMatSource instead. Prefer MatSource via SourceToMat helpers.", false)]
    public interface ISource2MatHelper
    {
        // Public Properties
        /// <summary>
        /// Gets or sets the output color format.
        /// </summary>
        public Source2MatHelperColorFormat OutputColorFormat { get; set; }

        /// <summary>
        /// Gets or sets the timeout frame count.
        /// </summary>
        public int TimeoutFrameCount { get; set; }

        /// <summary>
        /// Gets or sets the event that is invoked when initialization is complete.
        /// </summary>
        public UnityEvent OnInitialized { get; set; }

        /// <summary>
        /// Gets or sets the event that is invoked when resources are disposed.
        /// </summary>
        public UnityEvent OnDisposed { get; set; }

        /// <summary>
        /// Gets or sets the event that is invoked when an error occurs.
        /// </summary>
        public Source2MatHelperErrorUnityEvent OnErrorOccurred { get; set; }

        // Public Methods
        /// <summary>
        /// Initializes the helper with the specified auto-play setting.
        /// </summary>
        /// <param name="autoPlay">Whether to automatically start playing</param>
        public void Initialize(bool autoPlay);

        /// <summary>
        /// Gets whether the helper is initialized.
        /// </summary>
        /// <returns>True if initialized</returns>
        public bool IsInitialized();

        /// <summary>
        /// Starts playing.
        /// </summary>
        public void Play();

        /// <summary>
        /// Pauses playback.
        /// </summary>
        public void Pause();

        /// <summary>
        /// Stops playback.
        /// </summary>
        public void Stop();

        /// <summary>
        /// Gets whether playback is active.
        /// </summary>
        /// <returns>True if playing</returns>
        public bool IsPlaying();

        /// <summary>
        /// Gets whether playback is paused.
        /// </summary>
        /// <returns>True if paused</returns>
        public bool IsPaused();

        /// <summary>
        /// Gets the device name.
        /// </summary>
        /// <returns>The device name</returns>
        public string GetDeviceName();

        /// <summary>
        /// Gets the width of the frame.
        /// </summary>
        /// <returns>The width</returns>
        public int GetWidth();

        /// <summary>
        /// Gets the height of the frame.
        /// </summary>
        /// <returns>The height</returns>
        public int GetHeight();

        /// <summary>
        /// Gets the base color format.
        /// </summary>
        /// <returns>The base color format</returns>
        public Source2MatHelperColorFormat GetBaseColorFormat();

        /// <summary>
        /// Gets whether the frame was updated in the current frame.
        /// </summary>
        /// <returns>True if updated</returns>
        public bool DidUpdateThisFrame();

        /// <summary>
        /// Gets the current Mat.
        /// </summary>
        /// <returns>The current Mat</returns>
        public Mat GetMat();

        /// <summary>
        /// Disposes of resources.
        /// </summary>
        public void Dispose();
    }
}
