using System;
using System.Buffers;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.CoreModule
{
    public partial class MatOfDMatch : Mat
    {
        public MatOfDMatch(params (float queryIdx, float trainIdx, float imgIdx, float distance)[] a)
            : base()
        {
            fromValueTupleArray(a);
        }

        public void fromValueTupleArray(params (float queryIdx, float trainIdx, float imgIdx, float distance)[] a)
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
                    vec_span.Item1 = tuple_a.queryIdx;
                    vec_span.Item2 = tuple_a.trainIdx;
                    vec_span.Item3 = tuple_a.imgIdx;
                    vec_span.Item4 = tuple_a.distance;
                }

                return;
            }

            Vec4f[] buff = ArrayPool<Vec4f>.Shared.Rent(num);

            Span<Vec4f> buffSpan = buff.AsSpan(0, num);
            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref Vec4f vec_span = ref buffSpan[i];
                ref readonly var tuple_a = ref a[i];
                vec_span.Item1 = tuple_a.queryIdx;
                vec_span.Item2 = tuple_a.trainIdx;
                vec_span.Item3 = tuple_a.imgIdx;
                vec_span.Item4 = tuple_a.distance;
            }

            Converters.CopySpanToMat<Vec4f>(buffSpan, this, num);

            ArrayPool<Vec4f>.Shared.Return(buff);
        }

        public (float queryIdx, float trainIdx, float imgIdx, float distance)[] toValueTupleArrayAsFloat()
        {
            int num = (int)total();
            (float queryIdx, float trainIdx, float imgIdx, float distance)[] ap = new (float queryIdx, float trainIdx, float imgIdx, float distance)[num];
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
                    tuple_ap.queryIdx = vec_span.Item1;
                    tuple_ap.trainIdx = vec_span.Item2;
                    tuple_ap.imgIdx = vec_span.Item3;
                    tuple_ap.distance = vec_span.Item4;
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
                tuple_ap.queryIdx = vec_span.Item1;
                tuple_ap.trainIdx = vec_span.Item2;
                tuple_ap.imgIdx = vec_span.Item3;
                tuple_ap.distance = vec_span.Item4;
            }

            ArrayPool<Vec4f>.Shared.Return(buff);

            return ap;
        }
    }
}
