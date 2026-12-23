using System;
using System.Runtime.InteropServices;
using System.Text;

namespace OpenCVForUnity.UnityIntegration.Worker.DataStruct
{
    [Obsolete("Use OpenCVForUnity.Extensions.Worker.DataStruct.PoseEstimationCOCO17Data instead.")]
    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public unsafe struct PoseEstimationCOCO17Data
    {
        public readonly float X1;
        public readonly float Y1;
        public readonly float X2;
        public readonly float Y2;
        public readonly float Confidence;
        private readonly float _rawClassId;

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = LANDMARK_ELEMENT_COUNT)]
        public fixed float _rawLandmarks[LANDMARK_ELEMENT_COUNT];

        public readonly int ClassId => (int)_rawClassId;
        public readonly OpenCVForUnity.Extensions.Vec3f Nose => new OpenCVForUnity.Extensions.Vec3f(_rawLandmarks[0], _rawLandmarks[1], _rawLandmarks[2]);
        public readonly OpenCVForUnity.Extensions.Vec3f LeftEye => new OpenCVForUnity.Extensions.Vec3f(_rawLandmarks[3], _rawLandmarks[4], _rawLandmarks[5]);
        public readonly OpenCVForUnity.Extensions.Vec3f RightEye => new OpenCVForUnity.Extensions.Vec3f(_rawLandmarks[6], _rawLandmarks[7], _rawLandmarks[8]);
        public readonly OpenCVForUnity.Extensions.Vec3f LeftEar => new OpenCVForUnity.Extensions.Vec3f(_rawLandmarks[9], _rawLandmarks[10], _rawLandmarks[11]);
        public readonly OpenCVForUnity.Extensions.Vec3f RightEar => new OpenCVForUnity.Extensions.Vec3f(_rawLandmarks[12], _rawLandmarks[13], _rawLandmarks[14]);
        public readonly OpenCVForUnity.Extensions.Vec3f LeftShoulder => new OpenCVForUnity.Extensions.Vec3f(_rawLandmarks[15], _rawLandmarks[16], _rawLandmarks[17]);
        public readonly OpenCVForUnity.Extensions.Vec3f RightShoulder => new OpenCVForUnity.Extensions.Vec3f(_rawLandmarks[18], _rawLandmarks[19], _rawLandmarks[20]);
        public readonly OpenCVForUnity.Extensions.Vec3f LeftElbow => new OpenCVForUnity.Extensions.Vec3f(_rawLandmarks[21], _rawLandmarks[22], _rawLandmarks[23]);
        public readonly OpenCVForUnity.Extensions.Vec3f RightElbow => new OpenCVForUnity.Extensions.Vec3f(_rawLandmarks[24], _rawLandmarks[25], _rawLandmarks[26]);
        public readonly OpenCVForUnity.Extensions.Vec3f LeftWrist => new OpenCVForUnity.Extensions.Vec3f(_rawLandmarks[27], _rawLandmarks[28], _rawLandmarks[29]);
        public readonly OpenCVForUnity.Extensions.Vec3f RightWrist => new OpenCVForUnity.Extensions.Vec3f(_rawLandmarks[30], _rawLandmarks[31], _rawLandmarks[32]);
        public readonly OpenCVForUnity.Extensions.Vec3f LeftHip => new OpenCVForUnity.Extensions.Vec3f(_rawLandmarks[33], _rawLandmarks[34], _rawLandmarks[35]);
        public readonly OpenCVForUnity.Extensions.Vec3f RightHip => new OpenCVForUnity.Extensions.Vec3f(_rawLandmarks[36], _rawLandmarks[37], _rawLandmarks[38]);
        public readonly OpenCVForUnity.Extensions.Vec3f LeftKnee => new OpenCVForUnity.Extensions.Vec3f(_rawLandmarks[39], _rawLandmarks[40], _rawLandmarks[41]);
        public readonly OpenCVForUnity.Extensions.Vec3f RightKnee => new OpenCVForUnity.Extensions.Vec3f(_rawLandmarks[42], _rawLandmarks[43], _rawLandmarks[44]);
        public readonly OpenCVForUnity.Extensions.Vec3f LeftAnkle => new OpenCVForUnity.Extensions.Vec3f(_rawLandmarks[45], _rawLandmarks[46], _rawLandmarks[47]);
        public readonly OpenCVForUnity.Extensions.Vec3f RightAnkle => new OpenCVForUnity.Extensions.Vec3f(_rawLandmarks[48], _rawLandmarks[49], _rawLandmarks[50]);

        public const int LANDMARK_VEC3F_COUNT = 17;
        public const int LANDMARK_ELEMENT_COUNT = 3 * LANDMARK_VEC3F_COUNT;
        public const int ELEMENT_COUNT = 6 + LANDMARK_ELEMENT_COUNT;
        public const int DATA_SIZE = ELEMENT_COUNT * 4;

        public PoseEstimationCOCO17Data(float x1, float y1, float x2, float y2, float confidence, int classId, OpenCVForUnity.Extensions.Vec3f[] landmarks)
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
            fixed (OpenCVForUnity.Extensions.Vec3f* src = landmarks)
            fixed (float* dest = _rawLandmarks)
            {
                Buffer.MemoryCopy(src, dest, LANDMARK_ELEMENT_COUNT * 4, LANDMARK_ELEMENT_COUNT * 4);
            }
        }

        public readonly ReadOnlySpan<OpenCVForUnity.Extensions.Vec3f> GetLandmarks()
        {
            fixed (float* ptr = _rawLandmarks)
            {
                return new ReadOnlySpan<OpenCVForUnity.Extensions.Vec3f>(ptr, LANDMARK_VEC3F_COUNT);
            }
        }

        public readonly OpenCVForUnity.Extensions.Vec3f[] GetLandmarksArray()
        {
            OpenCVForUnity.Extensions.Vec3f[] landmarks = new OpenCVForUnity.Extensions.Vec3f[LANDMARK_VEC3F_COUNT];
            fixed (float* src = _rawLandmarks)
            fixed (OpenCVForUnity.Extensions.Vec3f* dest = landmarks)
            {
                Buffer.MemoryCopy(src, dest, LANDMARK_ELEMENT_COUNT * 4, LANDMARK_ELEMENT_COUNT * 4);
            }
            return landmarks;
        }

        public override readonly string ToString()
        {
            StringBuilder sb = new StringBuilder(512);

            sb.Append("PoseEstimationCOCO17Data(");
            sb.AppendFormat("X1:{0} Y1:{1} X2:{2} Y2:{3} Confidence:{4} ClassId:{5} ", X1, Y1, X2, Y2, Confidence, ClassId);
            ReadOnlySpan<OpenCVForUnity.Extensions.Vec3f> landmarks = GetLandmarks();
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
