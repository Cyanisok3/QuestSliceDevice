using System;
using System.Buffers;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.CoreModule
{
    public partial class MatOfRotatedRect : Mat
    {
        public MatOfRotatedRect(params (float x, float y, float width, float height, float angle)[] a)
            : base()
        {
            fromValueTupleArray(a);
        }

        public void fromValueTupleArray(params (float x, float y, float width, float height, float angle)[] a)
        {
            if (a == null || a.Length == 0)
            {
                return;
            }

            int num = a.Length;
            alloc(num);

            if (isContinuous())
            {
                Span<Vec5f> span = AsSpan<Vec5f>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref Vec5f vec_span = ref span[i];
                    ref readonly var tuple_a = ref a[i];
                    vec_span.Item1 = tuple_a.x;
                    vec_span.Item2 = tuple_a.y;
                    vec_span.Item3 = tuple_a.width;
                    vec_span.Item4 = tuple_a.height;
                    vec_span.Item5 = tuple_a.angle;
                }

                return;
            }

            Vec5f[] buff = ArrayPool<Vec5f>.Shared.Rent(num);

            Span<Vec5f> buffSpan = buff.AsSpan(0, num);
            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref Vec5f vec_span = ref buffSpan[i];
                ref readonly var tuple_a = ref a[i];
                vec_span.Item1 = tuple_a.x;
                vec_span.Item2 = tuple_a.y;
                vec_span.Item3 = tuple_a.width;
                vec_span.Item4 = tuple_a.height;
                vec_span.Item5 = tuple_a.angle;
            }

            Converters.CopySpanToMat<Vec5f>(buffSpan, this, num);

            ArrayPool<Vec5f>.Shared.Return(buff);
        }

        public (float x, float y, float width, float height, float angle)[] toValueTupleArrayAsFloat()
        {
            int num = (int)total();
            (float x, float y, float width, float height, float angle)[] ap = new (float x, float y, float width, float height, float angle)[num];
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
                    tuple_ap.x = vec_span.Item1;
                    tuple_ap.y = vec_span.Item2;
                    tuple_ap.width = vec_span.Item3;
                    tuple_ap.height = vec_span.Item4;
                    tuple_ap.angle = vec_span.Item5;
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
                tuple_ap.x = vec_span.Item1;
                tuple_ap.y = vec_span.Item2;
                tuple_ap.width = vec_span.Item3;
                tuple_ap.height = vec_span.Item4;
                tuple_ap.angle = vec_span.Item5;
            }

            ArrayPool<Vec5f>.Shared.Return(buff);

            return ap;
        }

        public MatOfRotatedRect(params (double x, double y, double width, double height, double angle)[] a)
            : base()
        {
            fromValueTupleArray(a);
        }

        public void fromValueTupleArray(params (double x, double y, double width, double height, double angle)[] a)
        {
            if (a == null || a.Length == 0)
            {
                return;
            }

            int num = a.Length;
            alloc(num);

            if (isContinuous())
            {
                Span<Vec5f> span = AsSpan<Vec5f>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref Vec5f vec_span = ref span[i];
                    ref readonly var tuple_a = ref a[i];
                    vec_span.Item1 = (float)tuple_a.x;
                    vec_span.Item2 = (float)tuple_a.y;
                    vec_span.Item3 = (float)tuple_a.width;
                    vec_span.Item4 = (float)tuple_a.height;
                    vec_span.Item5 = (float)tuple_a.angle;
                }

                return;
            }

            Vec5f[] buff = ArrayPool<Vec5f>.Shared.Rent(num);

            Span<Vec5f> buffSpan = buff.AsSpan(0, num);
            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref Vec5f vec_span = ref buffSpan[i];
                ref readonly var tuple_a = ref a[i];
                vec_span.Item1 = (float)tuple_a.x;
                vec_span.Item2 = (float)tuple_a.y;
                vec_span.Item3 = (float)tuple_a.width;
                vec_span.Item4 = (float)tuple_a.height;
                vec_span.Item5 = (float)tuple_a.angle;
            }

            Converters.CopySpanToMat<Vec5f>(buffSpan, this, num);

            ArrayPool<Vec5f>.Shared.Return(buff);
        }

        public (double x, double y, double width, double height, double angle)[] toValueTupleArrayAsDouble()
        {
            int num = (int)total();
            (double x, double y, double width, double height, double angle)[] ap = new (double x, double y, double width, double height, double angle)[num];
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
                    tuple_ap.x = vec_span.Item1;
                    tuple_ap.y = vec_span.Item2;
                    tuple_ap.width = vec_span.Item3;
                    tuple_ap.height = vec_span.Item4;
                    tuple_ap.angle = vec_span.Item5;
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
                tuple_ap.x = vec_span.Item1;
                tuple_ap.y = vec_span.Item2;
                tuple_ap.width = vec_span.Item3;
                tuple_ap.height = vec_span.Item4;
                tuple_ap.angle = vec_span.Item5;
            }

            ArrayPool<Vec5f>.Shared.Return(buff);

            return ap;
        }
    }
}
