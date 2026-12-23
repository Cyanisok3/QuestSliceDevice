using System;
using System.Runtime.InteropServices;

namespace OpenCVForUnity.Extensions.MOT
{
    /// <summary>
    /// Basic track information containing a bounding box and track identifier.
    /// </summary>
    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public readonly struct TrackInfo
    {
        // Constants
        public const int ELEMENT_COUNT = 7;
        public const int DATA_SIZE = ELEMENT_COUNT * 4;

        // Public Fields
        public readonly BBox BBox;
        public readonly int TrackId;

        // Constructors
        /// <summary>
        /// Initializes a new track information instance.
        /// </summary>
        /// <param name="trackId">Track identifier.</param>
        /// <param name="bbox">Bounding box.</param>
        public TrackInfo(int trackId, BBox bbox)
        {
            TrackId = trackId;
            BBox = bbox;
        }

        // Public Methods
        /// <summary>
        /// Returns a string representation of the track information.
        /// </summary>
        public override readonly string ToString()
        {
            return $"TrackInfo(TrackId:{TrackId} {BBox.ToString()})";
        }
    }
}
