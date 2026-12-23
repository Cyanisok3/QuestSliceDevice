using System;
using System.Buffers;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.CoreModule
{
    public partial class MatOfPoint2f : Mat
    {
        public MatOfPoint2f(params (float x, float y)[] a)
            : base()
        {
            fromValueTupleArray(a);
        }

        public void fromValueTupleArray(params (float x, float y)[] a)
        {
            if (a == null || a.Length == 0)
            {
                return;
            }

            int num = a.Length;
            alloc(num);

            if (isContinuous())
            {
                Span<Vec2f> span = AsSpan<Vec2f>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref Vec2f vec_span = ref span[i];
                    ref readonly var tuple_a = ref a[i];
                    vec_span.Item1 = tuple_a.x;
                    vec_span.Item2 = tuple_a.y;
                }

                return;
            }

            Vec2f[] buff = ArrayPool<Vec2f>.Shared.Rent(num);

            Span<Vec2f> buffSpan = buff.AsSpan(0, num);
            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref Vec2f vec_span = ref buffSpan[i];
                ref readonly var tuple_a = ref a[i];
                vec_span.Item1 = tuple_a.x;
                vec_span.Item2 = tuple_a.y;
            }

            Converters.CopySpanToMat<Vec2f>(buffSpan, this, num);

            ArrayPool<Vec2f>.Shared.Return(buff);
        }

        public (float x, float y)[] toValueTupleArrayAsFloat()
        {
            int num = (int)total();
            (float x, float y)[] ap = new (float x, float y)[num];
            if (num == 0)
            {
                return ap;
            }

            if (isContinuous())
            {
                Span<Vec2f> span = AsSpan<Vec2f>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref var tuple_ap = ref ap[i];
                    ref readonly Vec2f vec_span = ref span[i];
                    tuple_ap.x = vec_span.Item1;
                    tuple_ap.y = vec_span.Item2;
                }

                return ap;
            }

            Vec2f[] buff = ArrayPool<Vec2f>.Shared.Rent(num);

            Span<Vec2f> buffSpan = buff.AsSpan(0, num);
            Converters.CopyMatToSpan<Vec2f>(this, buffSpan, num);

            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref var tuple_ap = ref ap[i];
                ref readonly Vec2f vec_span = ref buffSpan[i];
                tuple_ap.x = vec_span.Item1;
                tuple_ap.y = vec_span.Item2;
            }

            ArrayPool<Vec2f>.Shared.Return(buff);

            return ap;
        }

        public MatOfPoint2f(params (int x, int y)[] a)
            : base()
        {
            fromValueTupleArray(a);
        }

        public void fromValueTupleArray(params (int x, int y)[] a)
        {
            if (a == null || a.Length == 0)
            {
                return;
            }

            int num = a.Length;
            alloc(num);

            if (isContinuous())
            {
                Span<Vec2f> span = AsSpan<Vec2f>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref Vec2f vec_span = ref span[i];
                    ref readonly var tuple_a = ref a[i];
                    vec_span.Item1 = tuple_a.x;
                    vec_span.Item2 = tuple_a.y;
                }

                return;
            }

            Vec2f[] buff = ArrayPool<Vec2f>.Shared.Rent(num);

            Span<Vec2f> buffSpan = buff.AsSpan(0, num);
            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref Vec2f vec_span = ref buffSpan[i];
                ref readonly var tuple_a = ref a[i];
                vec_span.Item1 = tuple_a.x;
                vec_span.Item2 = tuple_a.y;
            }

            Converters.CopySpanToMat<Vec2f>(buffSpan, this, num);

            ArrayPool<Vec2f>.Shared.Return(buff);
        }

        public (int x, int y)[] toValueTupleArrayAsInt()
        {
            int num = (int)total();
            (int x, int y)[] ap = new (int x, int y)[num];
            if (num == 0)
            {
                return ap;
            }

            if (isContinuous())
            {
                Span<Vec2f> span = AsSpan<Vec2f>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref var tuple_ap = ref ap[i];
                    ref readonly Vec2f vec_span = ref span[i];
                    tuple_ap.x = (int)vec_span.Item1;
                    tuple_ap.y = (int)vec_span.Item2;
                }

                return ap;
            }

            Vec2f[] buff = ArrayPool<Vec2f>.Shared.Rent(num);

            Span<Vec2f> buffSpan = buff.AsSpan(0, num);
            Converters.CopyMatToSpan<Vec2f>(this, buffSpan, num);

            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref var tuple_ap = ref ap[i];
                ref readonly Vec2f vec_span = ref buffSpan[i];
                tuple_ap.x = (int)vec_span.Item1;
                tuple_ap.y = (int)vec_span.Item2;
            }

            ArrayPool<Vec2f>.Shared.Return(buff);

            return ap;
        }

        public MatOfPoint2f(params (double x, double y)[] a)
            : base()
        {
            fromValueTupleArray(a);
        }

        public void fromValueTupleArray(params (double x, double y)[] a)
        {
            if (a == null || a.Length == 0)
            {
                return;
            }

            int num = a.Length;
            alloc(num);

            if (isContinuous())
            {
                Span<Vec2f> span = AsSpan<Vec2f>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref Vec2f vec_span = ref span[i];
                    ref readonly var tuple_a = ref a[i];
                    vec_span.Item1 = (float)tuple_a.x;
                    vec_span.Item2 = (float)tuple_a.y;
                }

                return;
            }

            Vec2f[] buff = ArrayPool<Vec2f>.Shared.Rent(num);

            Span<Vec2f> buffSpan = buff.AsSpan(0, num);
            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref Vec2f vec_span = ref buffSpan[i];
                ref readonly var tuple_a = ref a[i];
                vec_span.Item1 = (float)tuple_a.x;
                vec_span.Item2 = (float)tuple_a.y;
            }

            Converters.CopySpanToMat<Vec2f>(buffSpan, this, num);

            ArrayPool<Vec2f>.Shared.Return(buff);
        }

        public (double x, double y)[] toValueTupleArrayAsDouble()
        {
            int num = (int)total();
            (double x, double y)[] ap = new (double x, double y)[num];
            if (num == 0)
            {
                return ap;
            }

            if (isContinuous())
            {
                Span<Vec2f> span = AsSpan<Vec2f>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref var tuple_ap = ref ap[i];
                    ref readonly Vec2f vec_span = ref span[i];
                    tuple_ap.x = vec_span.Item1;
                    tuple_ap.y = vec_span.Item2;
                }

                return ap;
            }

            Vec2f[] buff = ArrayPool<Vec2f>.Shared.Rent(num);

            Span<Vec2f> buffSpan = buff.AsSpan(0, num);
            Converters.CopyMatToSpan<Vec2f>(this, buffSpan, num);

            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref var tuple_ap = ref ap[i];
                ref readonly Vec2f vec_span = ref buffSpan[i];
                tuple_ap.x = vec_span.Item1;
                tuple_ap.y = vec_span.Item2;
            }

            ArrayPool<Vec2f>.Shared.Return(buff);

            return ap;
        }
    }
}
