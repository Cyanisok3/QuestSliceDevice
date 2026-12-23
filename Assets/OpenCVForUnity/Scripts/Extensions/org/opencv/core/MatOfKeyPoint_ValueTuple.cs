using System;
using System.Buffers;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.CoreModule
{
    public partial class MatOfKeyPoint : Mat
    {
        public MatOfKeyPoint(params (float x, float y, float size, float angle, float response, float octave, float class_id)[] a)
            : base()
        {
            fromValueTupleArray(a);
        }

        public void fromValueTupleArray(params (float x, float y, float size, float angle, float response, float octave, float class_id)[] a)
        {
            if (a == null || a.Length == 0)
            {
                return;
            }

            int num = a.Length;
            alloc(num);

            if (isContinuous())
            {
                Span<Vec7f> span = AsSpan<Vec7f>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref Vec7f vec_span = ref span[i];
                    ref readonly var tuple_a = ref a[i];
                    vec_span.Item1 = tuple_a.x;
                    vec_span.Item2 = tuple_a.y;
                    vec_span.Item3 = tuple_a.size;
                    vec_span.Item4 = tuple_a.angle;
                    vec_span.Item5 = tuple_a.response;
                    vec_span.Item6 = tuple_a.octave;
                    vec_span.Item7 = tuple_a.class_id;
                }

                return;
            }

            Vec7f[] buff = ArrayPool<Vec7f>.Shared.Rent(num);

            Span<Vec7f> buffSpan = buff.AsSpan(0, num);
            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref Vec7f vec_span = ref buffSpan[i];
                ref readonly var tuple_a = ref a[i];
                vec_span.Item1 = tuple_a.x;
                vec_span.Item2 = tuple_a.y;
                vec_span.Item3 = tuple_a.size;
                vec_span.Item4 = tuple_a.angle;
                vec_span.Item5 = tuple_a.response;
                vec_span.Item6 = tuple_a.octave;
                vec_span.Item7 = tuple_a.class_id;
            }

            Converters.CopySpanToMat<Vec7f>(buffSpan, this, num);

            ArrayPool<Vec7f>.Shared.Return(buff);
        }

        public (float x, float y, float size, float angle, float response, float octave, float class_id)[] toValueTupleArrayAsFloat()
        {
            int num = (int)total();
            (float x, float y, float size, float angle, float response, float octave, float class_id)[] ap = new (float x, float y, float size, float angle, float response, float octave, float class_id)[num];
            if (num == 0)
            {
                return ap;
            }

            if (isContinuous())
            {
                Span<Vec7f> span = AsSpan<Vec7f>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref var tuple_ap = ref ap[i];
                    ref readonly Vec7f vec_span = ref span[i];
                    tuple_ap.x = vec_span.Item1;
                    tuple_ap.y = vec_span.Item2;
                    tuple_ap.size = vec_span.Item3;
                    tuple_ap.angle = vec_span.Item4;
                    tuple_ap.response = vec_span.Item5;
                    tuple_ap.octave = vec_span.Item6;
                    tuple_ap.class_id = vec_span.Item7;
                }

                return ap;
            }

            Vec7f[] buff = ArrayPool<Vec7f>.Shared.Rent(num);

            Span<Vec7f> buffSpan = buff.AsSpan(0, num);
            Converters.CopyMatToSpan<Vec7f>(this, buffSpan, num);

            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref var tuple_ap = ref ap[i];
                ref readonly Vec7f vec_span = ref buffSpan[i];
                tuple_ap.x = vec_span.Item1;
                tuple_ap.y = vec_span.Item2;
                tuple_ap.size = vec_span.Item3;
                tuple_ap.angle = vec_span.Item4;
                tuple_ap.response = vec_span.Item5;
                tuple_ap.octave = vec_span.Item6;
                tuple_ap.class_id = vec_span.Item7;
            }

            ArrayPool<Vec7f>.Shared.Return(buff);

            return ap;
        }
    }
}
