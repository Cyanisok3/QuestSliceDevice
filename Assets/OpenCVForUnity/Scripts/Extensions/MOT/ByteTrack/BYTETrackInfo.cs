using System;
using System.Runtime.InteropServices;

namespace OpenCVForUnity.Extensions.MOT.ByteTrack
{
    // Enums
    /// <summary>
    /// Track state for BYTETrack.
    /// </summary>
    public enum TrackState : int
    {
        New = 0,
        Tracked = 1,
        Lost = 2,
        Removed = 3
    }

    /// <summary>
    /// Track information returned by BYTETracker.
    /// </summary>
    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public readonly struct BYTETrackInfo
    {
        // Constants
        public const int ELEMENT_COUNT = 9;
        public const int DATA_SIZE = ELEMENT_COUNT * 4;

        // Public Fields
        public readonly BBox BBox;
        public readonly int TrackId;
        public readonly TrackState State;
        public readonly int TrackletLength;

        // Constructors
        /// <summary>
        /// Initializes a new BYTE track information instance from an internal track.
        /// </summary>
        /// <param name="track">Source track.</param>
        internal BYTETrackInfo(Track track)
        {
            State = track.State;
            TrackId = track.TrackId;
            TrackletLength = track.TrackletLength;

            ref readonly var rect = ref track.Rect;
            BBox = new BBox(
                rect.X,
                rect.Y,
                rect.Width,
                rect.Height,
                track.Score,
                track.ClassId
            );
        }

        /// <summary>
        /// Initializes a new BYTE track information instance.
        /// </summary>
        /// <param name="state">Track state.</param>
        /// <param name="trackId">Track identifier.</param>
        /// <param name="trackletLength">Tracklet length.</param>
        /// <param name="bbox">Bounding box.</param>
        public BYTETrackInfo(TrackState state, int trackId, int trackletLength, BBox bbox)
        {
            State = state;
            TrackId = trackId;
            TrackletLength = trackletLength;
            BBox = bbox;
        }

        // Public Methods
        /// <summary>
        /// Returns a string representation of the BYTE track information.
        /// </summary>
        public override readonly string ToString()
        {
            return $"BYTETrackInfo(State:{State} TrackId:{TrackId} TrackletLength:{TrackletLength} {BBox.ToString()})";
        }
    }
}
