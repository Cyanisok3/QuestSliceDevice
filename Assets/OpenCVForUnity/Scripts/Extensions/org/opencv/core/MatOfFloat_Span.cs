using System;
using System.Collections.Generic;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.CoreModule
{
    public partial class MatOfFloat : Mat
    {

        public MatOfFloat(ReadOnlySpan<float> a)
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

            Converters.CopySpanToMat<float>(a, this, num);

        }

        public Span<float> AsFloatSpan()
        {
            return AsSpan<float>();
        }
    }
}
