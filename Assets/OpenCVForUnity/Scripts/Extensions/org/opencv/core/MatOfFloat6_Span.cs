using System;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.CoreModule
{
    public partial class MatOfFloat6 : Mat
    {
        public MatOfFloat6(ReadOnlySpan<float> a)
            : base()
        {

            fromSpan(a);
        }

        public void fromSpan(ReadOnlySpan<float> a)
        {
            if (a == null || a.Length == 0)
            {
                return;
            }

            int num = a.Length / _channels;
            alloc(num);

            Converters.CopySpanToMat<float>(a, this, a.Length);

        }

        public MatOfFloat6(ReadOnlySpan<Vec6f> a)
            : base()
        {
            fromVec6fSpan(a);
        }

        public void fromVec6fSpan(ReadOnlySpan<Vec6f> a)
        {
            if (a == null || a.Length == 0)
            {
                return;
            }

            int num = a.Length;
            alloc(num);

            Converters.CopySpanToMat<Vec6f>(a, this, num);
        }

        public Span<Vec6f> AsVec6fSpan()
        {
            return AsSpan<Vec6f>();
        }
    }
}
