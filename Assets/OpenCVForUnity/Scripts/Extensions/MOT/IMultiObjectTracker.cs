using System;

namespace OpenCVForUnity.Extensions.MOT
{
    /// <summary>
    /// Multi-object tracker interface.
    /// </summary>
    public interface IMultiObjectTracker<T> : IDisposable where T : struct
    {
        // Public Methods
        /// <summary>
        /// Updates the tracker with detections from a span.
        /// </summary>
        /// <param name="detections">Detection bounding boxes.</param>
        public void Update(ReadOnlySpan<BBox> detections);

        /// <summary>
        /// Updates the tracker with detections from an array.
        /// </summary>
        /// <param name="detections">Detection bounding boxes.</param>
        public void Update(BBox[] detections);

        /// <summary>
        /// Resets the tracker to its initial state.
        /// </summary>
        public void Reset();

        /// <summary>
        /// Gets information about currently active tracks.
        /// </summary>
        /// <returns>Array of active track information.</returns>
        public T[] GetActiveTrackInfos();

        /// <summary>
        /// Gets basic information about currently active tracks.
        /// </summary>
        /// <returns>Array of active basic track information.</returns>
        public TrackInfo[] GetActiveBasicTrackInfos();

        /// <summary>
        /// Logs a summary of the current tracking status.
        /// </summary>
        public void LogTrackingStatus();

        /// <summary>
        /// Logs detailed tracking status including individual tracks.
        /// </summary>
        public void LogTrackingStatusDetail();
    }
}
