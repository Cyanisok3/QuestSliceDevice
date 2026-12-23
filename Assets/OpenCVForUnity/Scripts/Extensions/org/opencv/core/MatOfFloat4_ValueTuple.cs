using System;
using System.Buffers;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.CoreModule
{
    public partial class MatOfFloat4 : Mat
    {
        public MatOfFloat4(params (float v0, float v1, float v2, float v3)[] a)
            : base()
        {
            fromValueTupleArray(a);
        }

        public void fromValueTupleArray(params (float v0, float v1, float v2, float v3)[] a)
        {
            if (a == null || a.Length == 0)
            {
                return;
            }

            int num = a.Length;
            alloc(num);

            if (isContinuous())
            {
                Span<Vec4f> span = AsSpan<Vec4f>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref Vec4f vec_span = ref span[i];
                    ref readonly var tuple_a = ref a[i];
                    vec_span.Item1 = tuple_a.v0;
                    vec_span.Item2 = tuple_a.v1;
                    vec_span.Item3 = tuple_a.v2;
                    vec_span.Item4 = tuple_a.v3;
                }

                return;
            }

            Vec4f[] buff = ArrayPool<Vec4f>.Shared.Rent(num);

            Span<Vec4f> buffSpan = buff.AsSpan(0, num);
            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref Vec4f vec_span = ref buffSpan[i];
                ref readonly var tuple_a = ref a[i];
                vec_span.Item1 = tuple_a.v0;
                vec_span.Item2 = tuple_a.v1;
                vec_span.Item3 = tuple_a.v2;
                vec_span.Item4 = tuple_a.v3;
            }

            Converters.CopySpanToMat<Vec4f>(buffSpan, this, num);

            ArrayPool<Vec4f>.Shared.Return(buff);
        }

        public (float v0, float v1, float v2, float v3)[] toValueTupleArrayAsFloat()
        {
            int num = (int)total();
            (float v0, float v1, float v2, float v3)[] ap = new (float v0, float v1, float v2, float v3)[num];
            if (num == 0)
            {
                return ap;
            }

            if (isContinuous())
            {
                Span<Vec4f> span = AsSpan<Vec4f>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref var tuple_ap = ref ap[i];
                    ref readonly Vec4f vec_span = ref span[i];
                    tuple_ap.v0 = vec_span.Item1;
                    tuple_ap.v1 = vec_span.Item2;
                    tuple_ap.v2 = vec_span.Item3;
                    tuple_ap.v3 = vec_span.Item4;
                }

                return ap;
            }

            Vec4f[] buff = ArrayPool<Vec4f>.Shared.Rent(num);

            Span<Vec4f> buffSpan = buff.AsSpan(0, num);
            Converters.CopyMatToSpan<Vec4f>(this, buffSpan, num);

            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref var tuple_ap = ref ap[i];
                ref readonly Vec4f vec_span = ref buffSpan[i];
                tuple_ap.v0 = vec_span.Item1;
                tuple_ap.v1 = vec_span.Item2;
                tuple_ap.v2 = vec_span.Item3;
                tuple_ap.v3 = vec_span.Item4;
            }

            ArrayPool<Vec4f>.Shared.Return(buff);

            return ap;
        }
    }
}
