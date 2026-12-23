using System;
using System.Runtime.InteropServices;

namespace OpenCVForUnity.Extensions.MOT
{
    /// <summary>
    /// Bounding box data for multi-object tracking.
    /// </summary>
    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public readonly partial struct BBox
    {
        // Constants
        public const int ELEMENT_COUNT = 6;
        public const int DATA_SIZE = ELEMENT_COUNT * 4;

        // Public Fields
        public readonly float X;
        public readonly float Y;
        public readonly float Width;
        public readonly float Height;
        public readonly float Score;
        public readonly int ClassId;

        // Constructors
        /// <summary>
        /// Initializes a new bounding box with explicit coordinates and metadata.
        /// </summary>
        /// <param name="x">Left coordinate.</param>
        /// <param name="y">Top coordinate.</param>
        /// <param name="width">Box width.</param>
        /// <param name="height">Box height.</param>
        /// <param name="score">Detection confidence score.</param>
        /// <param name="classId">Class identifier.</param>
        public BBox(float x, float y, float width, float height, float score, int classId = 0)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
            Score = score;
            ClassId = classId;
        }

        /// <summary>
        /// Initializes a new bounding box from an OpenCV Rect.
        /// </summary>
        /// <param name="rect">Source rectangle.</param>
        /// <param name="score">Detection confidence score.</param>
        /// <param name="classId">Class identifier.</param>
        public BBox(CoreModule.Rect rect, float score, int classId = 0)
        {
            X = rect.x;
            Y = rect.y;
            Width = rect.width;
            Height = rect.height;
            Score = score;
            ClassId = classId;
        }

        /// <summary>
        /// Initializes a new bounding box from an OpenCV Rect2d.
        /// </summary>
        /// <param name="rect">Source rectangle.</param>
        /// <param name="score">Detection confidence score.</param>
        /// <param name="classId">Class identifier.</param>
        public BBox(CoreModule.Rect2d rect, float score, int classId = 0)
        {
            X = (float)rect.x;
            Y = (float)rect.y;
            Width = (float)rect.width;
            Height = (float)rect.height;
            Score = score;
            ClassId = classId;
        }

        /// <summary>
        /// Initializes a new bounding box from object detection data.
        /// </summary>
        /// <param name="data">Object detection result.</param>
        public BBox(in Worker.DataStruct.ObjectDetectionData data)
        {
            X = data.X1;
            Y = data.Y1;
            Width = data.X2 - data.X1;
            Height = data.Y2 - data.Y1;
            Score = data.Confidence;
            ClassId = data.ClassId;
        }

        // Public Methods
        /// <summary>
        /// Returns a string representation of the bounding box.
        /// </summary>
        public override readonly string ToString()
        {
            return $"BBox(X:{X} Y:{Y} Width:{Width} Height:{Height} Score:{Score} ClassId:{ClassId})";
        }
    }
}
