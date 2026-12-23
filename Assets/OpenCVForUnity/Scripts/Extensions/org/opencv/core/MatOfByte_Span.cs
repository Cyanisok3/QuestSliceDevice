using System;
using System.Collections.Generic;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.CoreModule
{
    public partial class MatOfByte : Mat
    {

        public MatOfByte(ReadOnlySpan<byte> a)
            : base()
        {

            fromSpan(a);
        }

        public void fromSpan(ReadOnlySpan<byte> a)
        {
            if (a == null || a.Length == 0)
            {
                return;
            }

            int num = a.Length / _channels;
            alloc(num);

            Converters.CopySpanToMat<byte>(a, this, num);
        }

        public Span<byte> AsByteSpan()
        {
            return AsSpan<byte>();
        }
    }
}
