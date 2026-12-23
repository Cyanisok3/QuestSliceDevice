using System;
using System.Runtime.InteropServices;

namespace OpenCVForUnity.Extensions.Worker.DataStruct
{
    /// <summary>
    /// Packed object-detection result (axis-aligned bounding box, confidence, and class id) for DNN worker output buffers.
    /// </summary>
    /// <remarks>
    /// Bounding box corners use image-space <c>(x1, y1, x2, y2)</c> format.
    /// Sequential blittable layout; each element occupies <see cref="DATA_SIZE"/> bytes.
    /// </remarks>
    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public readonly struct ObjectDetectionData
    {
        // Constants
        /// <summary>
        /// Number of 32-bit float fields in the packed layout.
        /// </summary>
        public const int ELEMENT_COUNT = 6;

        /// <summary>
        /// Size of one packed element in bytes.
        /// </summary>
        public const int DATA_SIZE = ELEMENT_COUNT * 4;

        // Public Fields
        /// <summary>
        /// Gets the left x coordinate of the bounding box.
        /// </summary>
        public readonly float X1;

        /// <summary>
        /// Gets the top y coordinate of the bounding box.
        /// </summary>
        public readonly float Y1;

        /// <summary>
        /// Gets the right x coordinate of the bounding box.
        /// </summary>
        public readonly float X2;

        /// <summary>
        /// Gets the bottom y coordinate of the bounding box.
        /// </summary>
        public readonly float Y2;

        /// <summary>
        /// Gets the detection confidence score.
        /// </summary>
        public readonly float Confidence;

        // Private Fields
        private readonly float _rawClassId;

        // Public Properties
        /// <summary>
        /// Gets the detected class id.
        /// </summary>
        public readonly int ClassId => (int)_rawClassId;

        // Public Methods
        /// <summary>
        /// Creates a packed object-detection result.
        /// </summary>
        /// <param name="x1">Left x coordinate of the bounding box.</param>
        /// <param name="y1">Top y coordinate of the bounding box.</param>
        /// <param name="x2">Right x coordinate of the bounding box.</param>
        /// <param name="y2">Bottom y coordinate of the bounding box.</param>
        /// <param name="confidence">Detection confidence score.</param>
        /// <param name="classId">Detected class id.</param>
        public ObjectDetectionData(float x1, float y1, float x2, float y2, float confidence, int classId)
        {
            X1 = x1;
            Y1 = y1;
            X2 = x2;
            Y2 = y2;
            Confidence = confidence;
            _rawClassId = classId;
        }

        /// <summary>
        /// Returns a string representation of this result.
        /// </summary>
        /// <returns>A string describing the bounding box, confidence, and class id.</returns>
        public override readonly string ToString()
        {
            return $"ObjectDetectionData(X1:{X1} Y1:{Y1} X2:{X2} Y2:{Y2} Confidence:{Confidence} ClassId:{ClassId})";
        }
    }
}
