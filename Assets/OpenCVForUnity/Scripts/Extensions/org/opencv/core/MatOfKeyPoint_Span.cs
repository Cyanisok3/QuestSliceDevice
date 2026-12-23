using System;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.CoreModule
{
    public partial class MatOfKeyPoint : Mat
    {
        public MatOfKeyPoint(ReadOnlySpan<Vec7f> a)
            : base()
        {
            fromVec7fSpan(a);
        }

        public void fromVec7fSpan(ReadOnlySpan<Vec7f> a)
        {
            if (a == null || a.Length == 0)
            {
                return;
            }

            int num = a.Length;
            alloc(num);

            Converters.CopySpanToMat<Vec7f>(a, this, num);
        }

        public Span<Vec7f> AsVec7fSpan()
        {
            return AsSpan<Vec7f>();
        }
    }
}
