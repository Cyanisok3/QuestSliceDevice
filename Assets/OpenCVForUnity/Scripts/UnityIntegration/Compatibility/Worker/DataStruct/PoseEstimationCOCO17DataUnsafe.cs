using System;
using System.Runtime.InteropServices;
using System.Text;

namespace OpenCVForUnity.UnityIntegration.Worker.DataStruct
{
    [Obsolete("Use OpenCVForUnity.Extensions.Worker.DataStruct.PoseEstimationCOCO17DataUnsafe instead.")]
    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public unsafe struct PoseEstimationCOCO17DataUnsafe
    {
        private PoseEstimationCOCO17Data _data;

        public readonly float X1 => _data.X1;
        public readonly float Y1 => _data.Y1;
        public readonly float X2 => _data.X2;
        public readonly float Y2 => _data.Y2;
        public readonly float Confidence => _data.Confidence;
        public readonly int ClassId => _data.ClassId;

        public readonly OpenCVForUnity.Extensions.Vec3f Nose => _data.Nose;
        public readonly OpenCVForUnity.Extensions.Vec3f LeftEye => _data.LeftEye;
        public readonly OpenCVForUnity.Extensions.Vec3f RightEye => _data.RightEye;
        public readonly OpenCVForUnity.Extensions.Vec3f LeftEar => _data.LeftEar;
        public readonly OpenCVForUnity.Extensions.Vec3f RightEar => _data.RightEar;
        public readonly OpenCVForUnity.Extensions.Vec3f LeftShoulder => _data.LeftShoulder;
        public readonly OpenCVForUnity.Extensions.Vec3f RightShoulder => _data.RightShoulder;
        public readonly OpenCVForUnity.Extensions.Vec3f LeftElbow => _data.LeftElbow;
        public readonly OpenCVForUnity.Extensions.Vec3f RightElbow => _data.RightElbow;
        public readonly OpenCVForUnity.Extensions.Vec3f LeftWrist => _data.LeftWrist;
        public readonly OpenCVForUnity.Extensions.Vec3f RightWrist => _data.RightWrist;
        public readonly OpenCVForUnity.Extensions.Vec3f LeftHip => _data.LeftHip;
        public readonly OpenCVForUnity.Extensions.Vec3f RightHip => _data.RightHip;
        public readonly OpenCVForUnity.Extensions.Vec3f LeftKnee => _data.LeftKnee;
        public readonly OpenCVForUnity.Extensions.Vec3f RightKnee => _data.RightKnee;
        public readonly OpenCVForUnity.Extensions.Vec3f LeftAnkle => _data.LeftAnkle;
        public readonly OpenCVForUnity.Extensions.Vec3f RightAnkle => _data.RightAnkle;

        public const int LANDMARK_VEC3F_COUNT = PoseEstimationCOCO17Data.LANDMARK_VEC3F_COUNT;
        public const int LANDMARK_ELEMENT_COUNT = PoseEstimationCOCO17Data.LANDMARK_ELEMENT_COUNT;
        public const int ELEMENT_COUNT = PoseEstimationCOCO17Data.ELEMENT_COUNT;
        public const int DATA_SIZE = PoseEstimationCOCO17Data.DATA_SIZE;

        public PoseEstimationCOCO17DataUnsafe(float x1, float y1, float x2, float y2, float confidence, int classId, OpenCVForUnity.Extensions.Vec3f[] landmarks)
        {
            _data = new PoseEstimationCOCO17Data(x1, y1, x2, y2, confidence, classId, landmarks);
        }

        private PoseEstimationCOCO17DataUnsafe(PoseEstimationCOCO17Data data)
        {
            _data = data;
        }

        public readonly ReadOnlySpan<OpenCVForUnity.Extensions.Vec3f> GetLandmarks()
        {
            return _data.GetLandmarks();
        }

        public readonly OpenCVForUnity.Extensions.Vec3f[] GetLandmarksArray()
        {
            return _data.GetLandmarksArray();
        }

        public override readonly string ToString()
        {
            StringBuilder sb = new StringBuilder(512);

            sb.Append("PoseEstimationCOCO17DataUnsafe(");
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

        public static implicit operator PoseEstimationCOCO17Data(PoseEstimationCOCO17DataUnsafe value)
        {
            return value._data;
        }

        public static implicit operator PoseEstimationCOCO17DataUnsafe(PoseEstimationCOCO17Data value)
        {
            return new PoseEstimationCOCO17DataUnsafe(value);
        }
    }
}
