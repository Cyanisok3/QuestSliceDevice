using System;
using OpenCVForUnity.CoreModule;

namespace OpenCVForUnity.UnityIntegration.MOT
{
    [Obsolete("Use OpenCVForUnity.Extensions.MOT.ITrackInfoVisualizer<T> instead.")]
    public interface ITrackInfoVisualizer<T> : IDisposable where T : struct
    {
        public void Visualize(Mat image, ReadOnlySpan<T> trackInfos, bool printResult = false, bool isRGB = false);
        public void Visualize(Mat image, T[] trackInfos, bool printResult = false, bool isRGB = false);
    }
}
