using System;

namespace OpenCVForUnity.UnityIntegration.MOT
{
    [Obsolete("Use OpenCVForUnity.Extensions.MOT.IMultiObjectTracker<T> instead.")]
    public interface IMultiObjectTracker<T> : IDisposable where T : struct
    {
        public void Update(ReadOnlySpan<BBox> detections);
        public void Update(BBox[] detections);
        public void Reset();
        public T[] GetActiveTrackInfos();
        public TrackInfo[] GetActiveBasicTrackInfos();
        public void LogTrackingStatus();
        public void LogTrackingStatusDetail();
    }
}
