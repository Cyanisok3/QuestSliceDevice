using System;
using System.Buffers;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.CoreModule
{
    public partial class MatOfRotatedRect : Mat
    {
        public MatOfRotatedRect(params Vec5f[] a)
           : base()
        {
            fromVec5fArray(a);
        }

        public void fromVec5fArray(params Vec5f[] a)
        {
            fromVec5fSpan(a);
        }

        public Vec5f[] toVec5fArray()
        {
            int num = (int)total();
            Vec5f[] ap = new Vec5f[num];
            if (num == 0)
            {
                return ap;
            }

            Converters.CopyMatToSpan<Vec5f>(this, ap, num);

            return ap;
        }

        public MatOfRotatedRect(params Vec5d[] a)
            : base()
        {
            fromVec5dArray(a);
        }

        public void fromVec5dArray(params Vec5d[] a)
        {
            fromVec5dSpan(a);
        }

        public Vec5d[] toVec5dArray()
        {
            int num = (int)total();
            Vec5d[] ap = new Vec5d[num];
            if (num == 0)
            {
                return ap;
            }

            if (isContinuous())
            {
                Span<Vec5f> span = AsSpan<Vec5f>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref var tuple_ap = ref ap[i];
                    ref readonly Vec5f vec_span = ref span[i];
                    tuple_ap.Item1 = vec_span.Item1;
                    tuple_ap.Item2 = vec_span.Item2;
                    tuple_ap.Item3 = vec_span.Item3;
                    tuple_ap.Item4 = vec_span.Item4;
                    tuple_ap.Item5 = vec_span.Item5;
                }

                return ap;
            }

            Vec5f[] buff = ArrayPool<Vec5f>.Shared.Rent(num);

            Span<Vec5f> buffSpan = buff.AsSpan(0, num);
            Converters.CopyMatToSpan<Vec5f>(this, buffSpan, num);

            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref var tuple_ap = ref ap[i];
                ref readonly Vec5f vec_span = ref buffSpan[i];
                tuple_ap.Item1 = vec_span.Item1;
                tuple_ap.Item2 = vec_span.Item2;
                tuple_ap.Item3 = vec_span.Item3;
                tuple_ap.Item4 = vec_span.Item4;
                tuple_ap.Item5 = vec_span.Item5;
            }

            ArrayPool<Vec5f>.Shared.Return(buff);

            return ap;
        }
    }
}
