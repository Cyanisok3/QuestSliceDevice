using System;
using System.Buffers;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.CoreModule
{
    public partial class MatOfRect2d : Mat
    {
        public MatOfRect2d(params (double x, double y, double width, double height)[] a)
            : base()
        {
            fromValueTupleArray(a);
        }

        public void fromValueTupleArray(params (double x, double y, double width, double height)[] a)
        {
            if (a == null || a.Length == 0)
            {
                return;
            }

            int num = a.Length;
            alloc(num);

            if (isContinuous())
            {
                Span<Vec4d> span = AsSpan<Vec4d>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref Vec4d vec_span = ref span[i];
                    ref readonly var tuple_a = ref a[i];
                    vec_span.Item1 = tuple_a.x;
                    vec_span.Item2 = tuple_a.y;
                    vec_span.Item3 = tuple_a.width;
                    vec_span.Item4 = tuple_a.height;
                }

                return;
            }

            Vec4d[] buff = ArrayPool<Vec4d>.Shared.Rent(num);

            Span<Vec4d> buffSpan = buff.AsSpan(0, num);
            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref Vec4d vec_span = ref buffSpan[i];
                ref readonly var tuple_a = ref a[i];
                vec_span.Item1 = tuple_a.x;
                vec_span.Item2 = tuple_a.y;
                vec_span.Item3 = tuple_a.width;
                vec_span.Item4 = tuple_a.height;
            }

            Converters.CopySpanToMat<Vec4d>(buffSpan, this, num);

            ArrayPool<Vec4d>.Shared.Return(buff);
        }

        public (double x, double y, double width, double height)[] toValueTupleArrayAsDouble()
        {
            int num = (int)total();
            (double x, double y, double width, double height)[] ap = new (double x, double y, double width, double height)[num];
            if (num == 0)
            {
                return ap;
            }

            if (isContinuous())
            {
                Span<Vec4d> span = AsSpan<Vec4d>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref var tuple_ap = ref ap[i];
                    ref readonly Vec4d vec_span = ref span[i];
                    tuple_ap.x = vec_span.Item1;
                    tuple_ap.y = vec_span.Item2;
                    tuple_ap.width = vec_span.Item3;
                    tuple_ap.height = vec_span.Item4;
                }

                return ap;
            }

            Vec4d[] buff = ArrayPool<Vec4d>.Shared.Rent(num);

            Span<Vec4d> buffSpan = buff.AsSpan(0, num);
            Converters.CopyMatToSpan<Vec4d>(this, buffSpan, num);

            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref var tuple_ap = ref ap[i];
                ref readonly Vec4d vec_span = ref buffSpan[i];
                tuple_ap.x = vec_span.Item1;
                tuple_ap.y = vec_span.Item2;
                tuple_ap.width = vec_span.Item3;
                tuple_ap.height = vec_span.Item4;
            }

            ArrayPool<Vec4d>.Shared.Return(buff);

            return ap;
        }

        public MatOfRect2d(params (float x, float y, float width, float height)[] a)
            : base()
        {
            fromValueTupleArray(a);
        }

        public void fromValueTupleArray(params (float x, float y, float width, float height)[] a)
        {
            if (a == null || a.Length == 0)
            {
                return;
            }

            int num = a.Length;
            alloc(num);

            if (isContinuous())
            {
                Span<Vec4d> span = AsSpan<Vec4d>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref Vec4d vec_span = ref span[i];
                    ref readonly var tuple_a = ref a[i];
                    vec_span.Item1 = tuple_a.x;
                    vec_span.Item2 = tuple_a.y;
                    vec_span.Item3 = tuple_a.width;
                    vec_span.Item4 = tuple_a.height;
                }

                return;
            }

            Vec4d[] buff = ArrayPool<Vec4d>.Shared.Rent(num);

            Span<Vec4d> buffSpan = buff.AsSpan(0, num);
            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref Vec4d vec_span = ref buffSpan[i];
                ref readonly var tuple_a = ref a[i];
                vec_span.Item1 = tuple_a.x;
                vec_span.Item2 = tuple_a.y;
                vec_span.Item3 = tuple_a.width;
                vec_span.Item4 = tuple_a.height;
            }

            Converters.CopySpanToMat<Vec4d>(buffSpan, this, num);

            ArrayPool<Vec4d>.Shared.Return(buff);
        }

        public (float x, float y, float width, float height)[] toValueTupleArrayAsFloat()
        {
            int num = (int)total();
            (float x, float y, float width, float height)[] ap = new (float x, float y, float width, float height)[num];
            if (num == 0)
            {
                return ap;
            }

            if (isContinuous())
            {
                Span<Vec4d> span = AsSpan<Vec4d>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref var tuple_ap = ref ap[i];
                    ref readonly Vec4d vec_span = ref span[i];
                    tuple_ap.x = (float)vec_span.Item1;
                    tuple_ap.y = (float)vec_span.Item2;
                    tuple_ap.width = (float)vec_span.Item3;
                    tuple_ap.height = (float)vec_span.Item4;
                }

                return ap;
            }

            Vec4d[] buff = ArrayPool<Vec4d>.Shared.Rent(num);

            Span<Vec4d> buffSpan = buff.AsSpan(0, num);
            Converters.CopyMatToSpan<Vec4d>(this, buffSpan, num);

            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref var tuple_ap = ref ap[i];
                ref readonly Vec4d vec_span = ref buffSpan[i];
                tuple_ap.x = (float)vec_span.Item1;
                tuple_ap.y = (float)vec_span.Item2;
                tuple_ap.width = (float)vec_span.Item3;
                tuple_ap.height = (float)vec_span.Item4;
            }

            ArrayPool<Vec4d>.Shared.Return(buff);

            return ap;
        }

        public MatOfRect2d(params (int x, int y, int width, int height)[] a)
            : base()
        {
            fromValueTupleArray(a);
        }

        public void fromValueTupleArray(params (int x, int y, int width, int height)[] a)
        {
            if (a == null || a.Length == 0)
            {
                return;
            }

            int num = a.Length;
            alloc(num);

            if (isContinuous())
            {
                Span<Vec4d> span = AsSpan<Vec4d>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref Vec4d vec_span = ref span[i];
                    ref readonly var tuple_a = ref a[i];
                    vec_span.Item1 = tuple_a.x;
                    vec_span.Item2 = tuple_a.y;
                    vec_span.Item3 = tuple_a.width;
                    vec_span.Item4 = tuple_a.height;
                }

                return;
            }

            Vec4d[] buff = ArrayPool<Vec4d>.Shared.Rent(num);

            Span<Vec4d> buffSpan = buff.AsSpan(0, num);
            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref Vec4d vec_span = ref buffSpan[i];
                ref readonly var tuple_a = ref a[i];
                vec_span.Item1 = tuple_a.x;
                vec_span.Item2 = tuple_a.y;
                vec_span.Item3 = tuple_a.width;
                vec_span.Item4 = tuple_a.height;
            }

            Converters.CopySpanToMat<Vec4d>(buffSpan, this, num);

            ArrayPool<Vec4d>.Shared.Return(buff);
        }

        public (int x, int y, int width, int height)[] toValueTupleArrayAsInt()
        {
            int num = (int)total();
            (int x, int y, int width, int height)[] ap = new (int x, int y, int width, int height)[num];
            if (num == 0)
            {
                return ap;
            }

            if (isContinuous())
            {
                Span<Vec4d> span = AsSpan<Vec4d>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref var tuple_ap = ref ap[i];
                    ref readonly Vec4d vec_span = ref span[i];
                    tuple_ap.x = (int)vec_span.Item1;
                    tuple_ap.y = (int)vec_span.Item2;
                    tuple_ap.width = (int)vec_span.Item3;
                    tuple_ap.height = (int)vec_span.Item4;
                }

                return ap;
            }

            Vec4d[] buff = ArrayPool<Vec4d>.Shared.Rent(num);

            Span<Vec4d> buffSpan = buff.AsSpan(0, num);
            Converters.CopyMatToSpan<Vec4d>(this, buffSpan, num);

            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref var tuple_ap = ref ap[i];
                ref readonly Vec4d vec_span = ref buffSpan[i];
                tuple_ap.x = (int)vec_span.Item1;
                tuple_ap.y = (int)vec_span.Item2;
                tuple_ap.width = (int)vec_span.Item3;
                tuple_ap.height = (int)vec_span.Item4;
            }

            ArrayPool<Vec4d>.Shared.Return(buff);

            return ap;
        }
    }
}
