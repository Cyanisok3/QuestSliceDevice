using System;
using System.Buffers;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.CoreModule
{
    public partial class MatOfInt4 : Mat
    {
        public MatOfInt4(params (int v0, int v1, int v2, int v3)[] a)
            : base()
        {
            fromValueTupleArray(a);
        }

        public void fromValueTupleArray(params (int v0, int v1, int v2, int v3)[] a)
        {
            if (a == null || a.Length == 0)
            {
                return;
            }

            int num = a.Length;
            alloc(num);

            if (isContinuous())
            {
                Span<Vec4i> span = AsSpan<Vec4i>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref Vec4i vec_span = ref span[i];
                    ref readonly var tuple_a = ref a[i];
                    vec_span.Item1 = tuple_a.v0;
                    vec_span.Item2 = tuple_a.v1;
                    vec_span.Item3 = tuple_a.v2;
                    vec_span.Item4 = tuple_a.v3;
                }

                return;
            }

            Vec4i[] buff = ArrayPool<Vec4i>.Shared.Rent(num);

            Span<Vec4i> buffSpan = buff.AsSpan(0, num);
            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref Vec4i vec_span = ref buffSpan[i];
                ref readonly var tuple_a = ref a[i];
                vec_span.Item1 = tuple_a.v0;
                vec_span.Item2 = tuple_a.v1;
                vec_span.Item3 = tuple_a.v2;
                vec_span.Item4 = tuple_a.v3;
            }

            Converters.CopySpanToMat<Vec4i>(buffSpan, this, num);

            ArrayPool<Vec4i>.Shared.Return(buff);
        }

        public (int v0, int v1, int v2, int v3)[] toValueTupleArrayAsInt()
        {
            int num = (int)total();
            (int v0, int v1, int v2, int v3)[] ap = new (int v0, int v1, int v2, int v3)[num];
            if (num == 0)
            {
                return ap;
            }

            if (isContinuous())
            {
                Span<Vec4i> span = AsSpan<Vec4i>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref var tuple_ap = ref ap[i];
                    ref readonly Vec4i vec_span = ref span[i];
                    tuple_ap.v0 = vec_span.Item1;
                    tuple_ap.v1 = vec_span.Item2;
                    tuple_ap.v2 = vec_span.Item3;
                    tuple_ap.v3 = vec_span.Item4;
                }

                return ap;
            }

            Vec4i[] buff = ArrayPool<Vec4i>.Shared.Rent(num);

            Span<Vec4i> buffSpan = buff.AsSpan(0, num);
            Converters.CopyMatToSpan<Vec4i>(this, buffSpan, num);

            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref var tuple_ap = ref ap[i];
                ref readonly Vec4i vec_span = ref buffSpan[i];
                tuple_ap.v0 = vec_span.Item1;
                tuple_ap.v1 = vec_span.Item2;
                tuple_ap.v2 = vec_span.Item3;
                tuple_ap.v3 = vec_span.Item4;
            }

            ArrayPool<Vec4i>.Shared.Return(buff);

            return ap;
        }
    }
}
