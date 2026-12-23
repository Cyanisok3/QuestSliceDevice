using System;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.CoreModule
{
    public partial class MatOfDMatch : Mat
    {
        public MatOfDMatch(ReadOnlySpan<Vec4f> a)
            : base()
        {
            fromVec4fSpan(a);
        }

        public void fromVec4fSpan(ReadOnlySpan<Vec4f> a)
        {
            if (a == null || a.Length == 0)
            {
                return;
            }

            int num = a.Length;
            alloc(num);

            Converters.CopySpanToMat<Vec4f>(a, this, num);
        }

        public Span<Vec4f> AsVec4fSpan()
        {
            return AsSpan<Vec4f>();
        }
    }
}
