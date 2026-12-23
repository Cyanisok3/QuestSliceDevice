using System;
using System.Runtime.InteropServices;
using System.Text;

namespace OpenCVForUnity.Extensions.Worker.DataStruct
{
    /// <summary>
    /// Packed COCO 17-keypoint pose-estimation result (bounding box, confidence, class id, and landmarks) for DNN worker output buffers.
    /// </summary>
    /// <remarks>
    /// Mat row layout (57 floats): <c>[x1, y1, x2, y2, confidence, classId, landmark1_x, landmark1_y, landmark1_conf, ...]</c>.
    /// Landmarks are stored as 17 <see cref="OpenCVForUnity.Extensions.Vec3f"/> values flattened into <see cref="RawLandmarks"/>.
    /// Sequential blittable layout; each element occupies <see cref="DATA_SIZE"/> bytes.
    /// </remarks>
    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public unsafe struct PoseEstimationCOCO17Data
    {
        // Constants
        /// <summary>
        /// Number of <see cref="Vec3f"/> landmarks in the packed layout.
        /// </summary>
        public const int LANDMARK_VEC3F_COUNT = 17;

        /// <summary>
        /// Number of 32-bit float values used to store landmarks.
        /// </summary>
        public const int LANDMARK_ELEMENT_COUNT = 3 * LANDMARK_VEC3F_COUNT;

        /// <summary>
        /// Number of 32-bit float fields in the packed layout.
        /// </summary>
        public const int ELEMENT_COUNT = 6 + LANDMARK_ELEMENT_COUNT;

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

        // _rawClassId must precede RawLandmarks in declaration order so that [StructLayout(Sequential)]
        // matches the DNN worker Mat row layout: [x1, y1, x2, y2, confidence, classId, 51 keypoint floats].
        // Do not reorder for style (e.g. grouping private fields after public fixed buffers); Marshal.PtrToStructure
        // and Mat.AsSpan<PoseEstimationCOCO17Data> depend on this byte layout (see also ObjectDetectionData).
        private readonly float _rawClassId;

        /// <summary>
        /// Packed landmark values flattened as <see cref="LANDMARK_ELEMENT_COUNT"/> floats in row-major xyz order.
        /// </summary>
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = LANDMARK_ELEMENT_COUNT)]
        public fixed float RawLandmarks[LANDMARK_ELEMENT_COUNT];

        // Public Properties
        /// <summary>
        /// Gets the detected class id.
        /// </summary>
        public readonly int ClassId => (int)_rawClassId;

        /// <summary>
        /// Gets the nose landmark.
        /// </summary>
        public readonly Vec3f Nose => new Vec3f(RawLandmarks[0], RawLandmarks[1], RawLandmarks[2]);

        /// <summary>
        /// Gets the left-eye landmark.
        /// </summary>
        public readonly Vec3f LeftEye => new Vec3f(RawLandmarks[3], RawLandmarks[4], RawLandmarks[5]);

        /// <summary>
        /// Gets the right-eye landmark.
        /// </summary>
        public readonly Vec3f RightEye => new Vec3f(RawLandmarks[6], RawLandmarks[7], RawLandmarks[8]);

        /// <summary>
        /// Gets the left-ear landmark.
        /// </summary>
        public readonly Vec3f LeftEar => new Vec3f(RawLandmarks[9], RawLandmarks[10], RawLandmarks[11]);

        /// <summary>
        /// Gets the right-ear landmark.
        /// </summary>
        public readonly Vec3f RightEar => new Vec3f(RawLandmarks[12], RawLandmarks[13], RawLandmarks[14]);

        /// <summary>
        /// Gets the left-shoulder landmark.
        /// </summary>
        public readonly Vec3f LeftShoulder => new Vec3f(RawLandmarks[15], RawLandmarks[16], RawLandmarks[17]);

        /// <summary>
        /// Gets the right-shoulder landmark.
        /// </summary>
        public readonly Vec3f RightShoulder => new Vec3f(RawLandmarks[18], RawLandmarks[19], RawLandmarks[20]);

        /// <summary>
        /// Gets the left-elbow landmark.
        /// </summary>
        public readonly Vec3f LeftElbow => new Vec3f(RawLandmarks[21], RawLandmarks[22], RawLandmarks[23]);

        /// <summary>
        /// Gets the right-elbow landmark.
        /// </summary>
        public readonly Vec3f RightElbow => new Vec3f(RawLandmarks[24], RawLandmarks[25], RawLandmarks[26]);

        /// <summary>
        /// Gets the left-wrist landmark.
        /// </summary>
        public readonly Vec3f LeftWrist => new Vec3f(RawLandmarks[27], RawLandmarks[28], RawLandmarks[29]);

        /// <summary>
        /// Gets the right-wrist landmark.
        /// </summary>
        public readonly Vec3f RightWrist => new Vec3f(RawLandmarks[30], RawLandmarks[31], RawLandmarks[32]);

        /// <summary>
        /// Gets the left-hip landmark.
        /// </summary>
        public readonly Vec3f LeftHip => new Vec3f(RawLandmarks[33], RawLandmarks[34], RawLandmarks[35]);

        /// <summary>
        /// Gets the right-hip landmark.
        /// </summary>
        public readonly Vec3f RightHip => new Vec3f(RawLandmarks[36], RawLandmarks[37], RawLandmarks[38]);

        /// <summary>
        /// Gets the left-knee landmark.
        /// </summary>
        public readonly Vec3f LeftKnee => new Vec3f(RawLandmarks[39], RawLandmarks[40], RawLandmarks[41]);

        /// <summary>
        /// Gets the right-knee landmark.
        /// </summary>
        public readonly Vec3f RightKnee => new Vec3f(RawLandmarks[42], RawLandmarks[43], RawLandmarks[44]);

        /// <summary>
        /// Gets the left-ankle landmark.
        /// </summary>
        public readonly Vec3f LeftAnkle => new Vec3f(RawLandmarks[45], RawLandmarks[46], RawLandmarks[47]);

        /// <summary>
        /// Gets the right-ankle landmark.
        /// </summary>
        public readonly Vec3f RightAnkle => new Vec3f(RawLandmarks[48], RawLandmarks[49], RawLandmarks[50]);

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
        /// <exception cref="ArgumentException">
        /// Thrown when <paramref name="landmarks"/> is null or does not contain <see cref="LANDMARK_VEC3F_COUNT"/> elements.
        /// </exception>
        public PoseEstimationCOCO17Data(float x1, float y1, float x2, float y2, float confidence, int classId, Vec3f[] landmarks)
        {
            if (landmarks == null || landmarks.Length != LANDMARK_VEC3F_COUNT)
            {
                throw new ArgumentException("landmarks must be a OpenCVForUnity.Extensions.Vec3f[" + LANDMARK_VEC3F_COUNT + "]");
            }

            X1 = x1;
            Y1 = y1;
            X2 = x2;
            Y2 = y2;
            Confidence = confidence;
            _rawClassId = classId;
            fixed (Vec3f* src = landmarks)
            fixed (float* dest = RawLandmarks)
            {
                Buffer.MemoryCopy(src, dest, LANDMARK_ELEMENT_COUNT * 4, LANDMARK_ELEMENT_COUNT * 4);
            }
        }

        /// <summary>
        /// Returns a read-only view over the packed landmarks without allocating a new array.
        /// </summary>
        /// <returns>A span of <see cref="LANDMARK_VEC3F_COUNT"/> landmarks.</returns>
        public readonly ReadOnlySpan<Vec3f> GetLandmarks()
        {
            fixed (float* ptr = RawLandmarks)
            {
                return new ReadOnlySpan<Vec3f>(ptr, LANDMARK_VEC3F_COUNT);
            }
        }

        /// <summary>
        /// Returns a copy of the packed landmarks as a new array.
        /// </summary>
        /// <returns>A new array containing <see cref="LANDMARK_VEC3F_COUNT"/> landmarks.</returns>
        public readonly Vec3f[] GetLandmarksArray()
        {
            Vec3f[] landmarks = new Vec3f[LANDMARK_VEC3F_COUNT];
            fixed (float* src = RawLandmarks)
            fixed (Vec3f* dest = landmarks)
            {
                Buffer.MemoryCopy(src, dest, LANDMARK_ELEMENT_COUNT * 4, LANDMARK_ELEMENT_COUNT * 4);
            }
            return landmarks;
        }

        /// <summary>
        /// Returns a string representation of this result.
        /// </summary>
        /// <returns>A string describing the bounding box, confidence, class id, and landmarks.</returns>
        public override readonly string ToString()
        {
            StringBuilder sb = new StringBuilder(512);

            sb.Append("PoseEstimationCOCO17Data(");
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
    }
}
