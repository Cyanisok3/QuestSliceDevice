using System;
using System.Runtime.InteropServices;
using System.Text;

namespace OpenCVForUnity.Extensions.Worker.DataStruct
{
    /// <summary>
    /// Deprecated compatibility wrapper around <see cref="PoseEstimationCOCO17Data"/>.
    /// </summary>
    /// <remarks>
    /// Use <see cref="PoseEstimationCOCO17Data"/> for new code. Implicit conversions are provided in both directions.
    /// </remarks>
    [Obsolete("Use PoseEstimationCOCO17Data instead.")]
    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public unsafe struct PoseEstimationCOCO17DataUnsafe
    {
        // Constants
        /// <summary>
        /// Number of <see cref="Vec3f"/> landmarks in the packed layout.
        /// </summary>
        public const int LANDMARK_VEC3F_COUNT = PoseEstimationCOCO17Data.LANDMARK_VEC3F_COUNT;

        /// <summary>
        /// Number of 32-bit float values used to store landmarks.
        /// </summary>
        public const int LANDMARK_ELEMENT_COUNT = PoseEstimationCOCO17Data.LANDMARK_ELEMENT_COUNT;

        /// <summary>
        /// Number of 32-bit float fields in the packed layout.
        /// </summary>
        public const int ELEMENT_COUNT = PoseEstimationCOCO17Data.ELEMENT_COUNT;

        /// <summary>
        /// Size of one packed element in bytes.
        /// </summary>
        public const int DATA_SIZE = PoseEstimationCOCO17Data.DATA_SIZE;

        // Private Fields
        private PoseEstimationCOCO17Data _data;

        // Public Properties
        /// <summary>
        /// Gets the left x coordinate of the bounding box.
        /// </summary>
        public readonly float X1 => _data.X1;

        /// <summary>
        /// Gets the top y coordinate of the bounding box.
        /// </summary>
        public readonly float Y1 => _data.Y1;

        /// <summary>
        /// Gets the right x coordinate of the bounding box.
        /// </summary>
        public readonly float X2 => _data.X2;

        /// <summary>
        /// Gets the bottom y coordinate of the bounding box.
        /// </summary>
        public readonly float Y2 => _data.Y2;

        /// <summary>
        /// Gets the detection confidence score.
        /// </summary>
        public readonly float Confidence => _data.Confidence;

        /// <summary>
        /// Gets the detected class id.
        /// </summary>
        public readonly int ClassId => _data.ClassId;

        /// <summary>
        /// Gets the nose landmark.
        /// </summary>
        public readonly Vec3f Nose => _data.Nose;

        /// <summary>
        /// Gets the left-eye landmark.
        /// </summary>
        public readonly Vec3f LeftEye => _data.LeftEye;

        /// <summary>
        /// Gets the right-eye landmark.
        /// </summary>
        public readonly Vec3f RightEye => _data.RightEye;

        /// <summary>
        /// Gets the left-ear landmark.
        /// </summary>
        public readonly Vec3f LeftEar => _data.LeftEar;

        /// <summary>
        /// Gets the right-ear landmark.
        /// </summary>
        public readonly Vec3f RightEar => _data.RightEar;

        /// <summary>
        /// Gets the left-shoulder landmark.
        /// </summary>
        public readonly Vec3f LeftShoulder => _data.LeftShoulder;

        /// <summary>
        /// Gets the right-shoulder landmark.
        /// </summary>
        public readonly Vec3f RightShoulder => _data.RightShoulder;

        /// <summary>
        /// Gets the left-elbow landmark.
        /// </summary>
        public readonly Vec3f LeftElbow => _data.LeftElbow;

        /// <summary>
        /// Gets the right-elbow landmark.
        /// </summary>
        public readonly Vec3f RightElbow => _data.RightElbow;

        /// <summary>
        /// Gets the left-wrist landmark.
        /// </summary>
        public readonly Vec3f LeftWrist => _data.LeftWrist;

        /// <summary>
        /// Gets the right-wrist landmark.
        /// </summary>
        public readonly Vec3f RightWrist => _data.RightWrist;

        /// <summary>
        /// Gets the left-hip landmark.
        /// </summary>
        public readonly Vec3f LeftHip => _data.LeftHip;

        /// <summary>
        /// Gets the right-hip landmark.
        /// </summary>
        public readonly Vec3f RightHip => _data.RightHip;

        /// <summary>
        /// Gets the left-knee landmark.
        /// </summary>
        public readonly Vec3f LeftKnee => _data.LeftKnee;

        /// <summary>
        /// Gets the right-knee landmark.
        /// </summary>
        public readonly Vec3f RightKnee => _data.RightKnee;

        /// <summary>
        /// Gets the left-ankle landmark.
        /// </summary>
        public readonly Vec3f LeftAnkle => _data.LeftAnkle;

        /// <summary>
        /// Gets the right-ankle landmark.
        /// </summary>
        public readonly Vec3f RightAnkle => _data.RightAnkle;

        // Public Methods
        /// <summary>
        /// Creates a packed COCO 17-keypoint pose-estimation result.
        /// </summary>
        /// <param name="x1">Left x coordinate of the bounding box.</param>
        /// <param name="y1">Top y coordinate of the bounding box.</param>
        /// <param name="x2">Right x coordinate of the bounding box.</param>
        /// <param name="y2">Bottom y coordinate of the bounding box.</param>
        /// <param name="confidence">Detection confidence score.</param>
        /// <param name="classId">Detected class id.</param>
        /// <param name="landmarks">COCO 17 landmarks as <see cref="OpenCVForUnity.Extensions.Vec3f"/> values.</param>
        public PoseEstimationCOCO17DataUnsafe(float x1, float y1, float x2, float y2, float confidence, int classId, Vec3f[] landmarks)
        {
            _data = new PoseEstimationCOCO17Data(x1, y1, x2, y2, confidence, classId, landmarks);
        }

        /// <summary>
        /// Returns a read-only view over the packed landmarks without allocating a new array.
        /// </summary>
        /// <returns>A span of <see cref="LANDMARK_VEC3F_COUNT"/> landmarks.</returns>
        public readonly ReadOnlySpan<Vec3f> GetLandmarks()
        {
            return _data.GetLandmarks();
        }

        /// <summary>
        /// Returns a copy of the packed landmarks as a new array.
        /// </summary>
        /// <returns>A new array containing <see cref="LANDMARK_VEC3F_COUNT"/> landmarks.</returns>
        public readonly Vec3f[] GetLandmarksArray()
        {
            return _data.GetLandmarksArray();
        }

        /// <summary>
        /// Returns a string representation of this result.
        /// </summary>
        /// <returns>A string describing the bounding box, confidence, class id, and landmarks.</returns>
        public override readonly string ToString()
        {
            StringBuilder sb = new StringBuilder(512);

            sb.Append("PoseEstimationCOCO17DataUnsafe(");
            sb.AppendFormat("X1:{0} Y1:{1} X2:{2} Y2:{3} Confidence:{4} ClassId:{5} ", X1, Y1, X2, Y2, Confidence, ClassId);
            ReadOnlySpan<Vec3f> landmarks = GetLandmarks();
            sb.Append("Landmarks:");
            for (int i = 0; i < landmarks.Length; i++)
            {
                ref readonly var p = ref landmarks[i];
                sb.Append(p.ToString());
            }
            sb.Append(")");

            return sb.ToString();
        }

        /// <summary>
        /// Converts a deprecated wrapper value to <see cref="PoseEstimationCOCO17Data"/>.
        /// </summary>
        /// <param name="value">The wrapper value to convert.</param>
        public static implicit operator PoseEstimationCOCO17Data(PoseEstimationCOCO17DataUnsafe value)
        {
            return value._data;
        }

        /// <summary>
        /// Converts a canonical value to the deprecated wrapper type.
        /// </summary>
        /// <param name="value">The canonical value to wrap.</param>
        public static implicit operator PoseEstimationCOCO17DataUnsafe(PoseEstimationCOCO17Data value)
        {
            return new PoseEstimationCOCO17DataUnsafe(value);
        }

        // Private Methods
        private PoseEstimationCOCO17DataUnsafe(PoseEstimationCOCO17Data data)
        {
            _data = data;
        }
    }
}
