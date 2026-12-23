using UnityEngine;

namespace OpenCVForUnity.Extensions.MOT
{
    public readonly partial struct BBox
    {
        // Constructors
        /// <summary>
        /// Initializes a new bounding box from a Unity Rect.
        /// </summary>
        /// <param name="rect">Source rectangle.</param>
        /// <param name="score">Detection confidence score.</param>
        /// <param name="classId">Class identifier.</param>
        public BBox(Rect rect, float score, int classId = 0)
        {
            X = rect.x;
            Y = rect.y;
            Width = rect.width;
            Height = rect.height;
            Score = score;
            ClassId = classId;
        }
    }
}
