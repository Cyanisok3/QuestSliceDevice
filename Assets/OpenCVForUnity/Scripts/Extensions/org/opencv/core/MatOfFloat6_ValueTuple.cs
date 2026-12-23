using System;
using System.Buffers;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.CoreModule
{
    public partial class MatOfFloat6 : Mat
    {
        public MatOfFloat6(params (float v0, float v1, float v2, float v3, float v4, float v5)[] a)
            : base()
        {
            fromValueTupleArray(a);
        }

        public void fromValueTupleArray(params (float v0, float v1, float v2, float v3, float v4, float v5)[] a)
        {
            if (a == null || a.Length == 0)
            {
                return;
            }

            int num = a.Length;
            alloc(num);

            if (isContinuous())
            {
                Span<Vec6f> span = AsSpan<Vec6f>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref Vec6f vec_span = ref span[i];
                    ref readonly var tuple_a = ref a[i];
                    vec_span.Item1 = tuple_a.v0;
                    vec_span.Item2 = tuple_a.v1;
                    vec_span.Item3 = tuple_a.v2;
                    vec_span.Item4 = tuple_a.v3;
                    vec_span.Item5 = tuple_a.v4;
                    vec_span.Item6 = tuple_a.v5;
                }

                return;
            }

            Vec6f[] buff = ArrayPool<Vec6f>.Shared.Rent(num);

            Span<Vec6f> buffSpan = buff.AsSpan(0, num);
            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref Vec6f vec_span = ref buffSpan[i];
                ref readonly var tuple_a = ref a[i];
                vec_span.Item1 = tuple_a.v0;
                vec_span.Item2 = tuple_a.v1;
                vec_span.Item3 = tuple_a.v2;
                vec_span.Item4 = tuple_a.v3;
                vec_span.Item5 = tuple_a.v4;
                vec_span.Item6 = tuple_a.v5;
            }

            Converters.CopySpanToMat<Vec6f>(buffSpan, this, num);

            ArrayPool<Vec6f>.Shared.Return(buff);
        }

        public (float v0, float v1, float v2, float v3, float v4, float v5)[] toValueTupleArrayAsFloat()
        {
            int num = (int)total();
            (float v0, float v1, float v2, float v3, float v4, float v5)[] ap = new (float v0, float v1, float v2, float v3, float v4, float v5)[num];
            if (num == 0)
            {
                return ap;
            }

            if (isContinuous())
            {
                Span<Vec6f> span = AsSpan<Vec6f>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref var tuple_ap = ref ap[i];
                    ref readonly Vec6f vec_span = ref span[i];
                    tuple_ap.v0 = vec_span.Item1;
                    tuple_ap.v1 = vec_span.Item2;
                    tuple_ap.v2 = vec_span.Item3;
                    tuple_ap.v3 = vec_span.Item4;
                    tuple_ap.v4 = vec_span.Item5;
                    tuple_ap.v5 = vec_span.Item6;
                }

                return ap;
            }

            Vec6f[] buff = ArrayPool<Vec6f>.Shared.Rent(num);

            Span<Vec6f> buffSpan = buff.AsSpan(0, num);
            Converters.CopyMatToSpan<Vec6f>(this, buffSpan, num);

            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref var tuple_ap = ref ap[i];
                ref readonly Vec6f vec_span = ref buffSpan[i];
                tuple_ap.v0 = vec_span.Item1;
                tuple_ap.v1 = vec_span.Item2;
                tuple_ap.v2 = vec_span.Item3;
                tuple_ap.v3 = vec_span.Item4;
                tuple_ap.v4 = vec_span.Item5;
                tuple_ap.v5 = vec_span.Item6;
            }

            ArrayPool<Vec6f>.Shared.Return(buff);

            return ap;
        }
    }
}
