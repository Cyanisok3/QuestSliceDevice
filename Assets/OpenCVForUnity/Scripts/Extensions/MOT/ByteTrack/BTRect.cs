using System;
using System.Runtime.InteropServices;

namespace OpenCVForUnity.Extensions.MOT.ByteTrack
{
    /// <summary>
    /// Bounding rectangle for BYTETrack internal tracking.
    /// </summary>
    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    internal readonly struct BTRect
    {
        // Constants
        public const int ELEMENT_COUNT = 4;
        public const int DATA_SIZE = ELEMENT_COUNT * 4;

        // Public Fields
        public readonly float X;
        public readonly float Y;
        public readonly float Width;
        public readonly float Height;

        // Constructors
        /// <summary>
        /// Initializes a new bounding rectangle.
        /// </summary>
        /// <param name="x">Left coordinate.</param>
        /// <param name="y">Top coordinate.</param>
        /// <param name="width">Rectangle width.</param>
        /// <param name="height">Rectangle height.</param>
        public BTRect(float x, float y, float width, float height)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }

        // Public Methods
        /// <summary>
        /// Returns a string representation of the bounding rectangle.
        /// </summary>
        public override readonly string ToString()
        {
            return $"BTRect(X:{X} Y:{Y} Width:{Width} Height:{Height})";
        }
    }
}
