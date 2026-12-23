using System;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.CoreModule
{
    public partial class MatOfInt4 : Mat
    {
        public MatOfInt4(ReadOnlySpan<int> a)
            : base()
        {

            fromSpan(a);
        }

        public void fromSpan(ReadOnlySpan<int> a)
        {
            if (a == null || a.Length == 0)
            {
                return;
            }

            int num = a.Length / _channels;
            alloc(num);

            Converters.CopySpanToMat<int>(a, this, a.Length);

        }

        public MatOfInt4(ReadOnlySpan<Vec4i> a)
            : base()
        {
            fromVec4iSpan(a);
        }

        public void fromVec4iSpan(ReadOnlySpan<Vec4i> a)
        {
            if (a == null || a.Length == 0)
            {
                return;
            }

            int num = a.Length;
            alloc(num);

            Converters.CopySpanToMat<Vec4i>(a, this, num);
        }

        public Span<Vec4i> AsVec4iSpan()
        {
            return AsSpan<Vec4i>();
        }
    }
}
