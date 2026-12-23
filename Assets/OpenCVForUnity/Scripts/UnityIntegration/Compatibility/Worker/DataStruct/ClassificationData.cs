using System;
using System.Runtime.InteropServices;

namespace OpenCVForUnity.UnityIntegration.Worker.DataStruct
{
    [Obsolete("Use OpenCVForUnity.Extensions.Worker.DataStruct.ClassificationData instead.")]
    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public readonly struct ClassificationData
    {
        public readonly float Confidence;
        private readonly float _rawClassId;

        public readonly int ClassId => (int)_rawClassId;

        public const int ELEMENT_COUNT = 2;
        public const int DATA_SIZE = ELEMENT_COUNT * 4;

        public ClassificationData(float confidence, int classId)
        {
            Confidence = confidence;
            _rawClassId = classId;
        }

        public override readonly string ToString()
        {
            return $"ClassificationData(Confidence:{Confidence}, ClassId:{ClassId})";
        }
    }
}
