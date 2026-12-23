using System;
using System.Runtime.InteropServices;

namespace OpenCVForUnity.Extensions.Worker.DataStruct
{
    /// <summary>
    /// Packed top-1 classification result (confidence and class id) for DNN worker output buffers.
    /// </summary>
    /// <remarks>
    /// Sequential blittable layout; each element occupies <see cref="DATA_SIZE"/> bytes.
    /// </remarks>
    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public readonly struct ClassificationData
    {
        // Constants
        /// <summary>
        /// Number of 32-bit float fields in the packed layout.
        /// </summary>
        public const int ELEMENT_COUNT = 2;

        /// <summary>
        /// Size of one packed element in bytes.
        /// </summary>
        public const int DATA_SIZE = ELEMENT_COUNT * 4;

        // Public Fields
        /// <summary>
        /// Gets the classification confidence score.
        /// </summary>
        public readonly float Confidence;

        // Private Fields
        private readonly float _rawClassId;

        // Public Properties
        /// <summary>
        /// Gets the predicted class id.
        /// </summary>
        public readonly int ClassId => (int)_rawClassId;

        // Public Methods
        /// <summary>
        /// Creates a packed classification result.
        /// </summary>
        /// <param name="confidence">Classification confidence score.</param>
        /// <param name="classId">Predicted class id.</param>
        public ClassificationData(float confidence, int classId)
        {
            Confidence = confidence;
            _rawClassId = classId;
        }

        /// <summary>
        /// Returns a string representation of this result.
        /// </summary>
        /// <returns>A string describing confidence and class id.</returns>
        public override readonly string ToString()
        {
            return $"ClassificationData(Confidence:{Confidence}, ClassId:{ClassId})";
        }
    }
}
