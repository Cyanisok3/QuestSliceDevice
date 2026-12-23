using System;
using OpenCVForUnity.CoreModule;

namespace OpenCVForUnity.Extensions.MOT
{
    /// <summary>
    /// Track information visualizer interface.
    /// </summary>
    public interface ITrackInfoVisualizer<T> : IDisposable where T : struct
    {
        // Public Methods
        /// <summary>
        /// Visualizes tracking information on the input image.
        /// </summary>
        /// <param name="image">The input image to draw on.</param>
        /// <param name="trackInfos">The tracking information to visualize.</param>
        /// <param name="printResult">Whether to print result to console.</param>
        /// <param name="isRGB">Whether the input image is RGB or BGR.</param>
        public void Visualize(Mat image, ReadOnlySpan<T> trackInfos, bool printResult = false, bool isRGB = false);

        /// <summary>
        /// Visualizes tracking information on the input image.
        /// </summary>
        /// <param name="image">The input image to draw on.</param>
        /// <param name="trackInfos">The tracking information to visualize.</param>
        /// <param name="printResult">Whether to print result to console.</param>
        /// <param name="isRGB">Whether the input image is RGB or BGR.</param>
        public void Visualize(Mat image, T[] trackInfos, bool printResult = false, bool isRGB = false);
    }
}
