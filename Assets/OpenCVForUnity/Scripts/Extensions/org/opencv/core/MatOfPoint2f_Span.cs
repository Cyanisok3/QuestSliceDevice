using System;
using System.Buffers;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.CoreModule
{
    public partial class MatOfPoint2f : Mat
    {
        public MatOfPoint2f(ReadOnlySpan<Vec2f> a)
            : base()
        {
            fromVec2fSpan(a);
        }

        public void fromVec2fSpan(ReadOnlySpan<Vec2f> a)
        {
            if (a == null || a.Length == 0)
            {
                return;
            }

            int num = a.Length;
            alloc(num);

            Converters.CopySpanToMat<Vec2f>(a, this, num);
        }

        public MatOfPoint2f(ReadOnlySpan<Vec2i> a)
            : base()
        {
            fromVec2iSpan(a);
        }

        public void fromVec2iSpan(ReadOnlySpan<Vec2i> a)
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
                    ref readonly Vec2i vec_a = ref a[i];
                    vec_span.Item1 = vec_a.Item1;
                    vec_span.Item2 = vec_a.Item2;
                }

                return;
            }

            Vec2f[] buff = ArrayPool<Vec2f>.Shared.Rent(num);

            Span<Vec2f> buffSpan = buff.AsSpan(0, num);
            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref Vec2f vec_span = ref buffSpan[i];
                ref readonly Vec2i vec_a = ref a[i];
                vec_span.Item1 = vec_a.Item1;
                vec_span.Item2 = vec_a.Item2;
            }

            Converters.CopySpanToMat<Vec2f>(buffSpan, this, num);

            ArrayPool<Vec2f>.Shared.Return(buff);
        }

        public MatOfPoint2f(ReadOnlySpan<Vec2d> a)
            : base()
        {
            fromVec2dSpan(a);
        }

        public void fromVec2dSpan(ReadOnlySpan<Vec2d> a)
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
                    ref readonly Vec2d vec_a = ref a[i];
                    vec_span.Item1 = (float)vec_a.Item1;
                    vec_span.Item2 = (float)vec_a.Item2;
                }

                return;
            }

            Vec2f[] buff = ArrayPool<Vec2f>.Shared.Rent(num);

            Span<Vec2f> buffSpan = buff.AsSpan(0, num);
            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref Vec2f vec_span = ref buffSpan[i];
                ref readonly Vec2d vec_a = ref a[i];
                vec_span.Item1 = (float)vec_a.Item1;
                vec_span.Item2 = (float)vec_a.Item2;
            }

            Converters.CopySpanToMat<Vec2f>(buffSpan, this, num);

            ArrayPool<Vec2f>.Shared.Return(buff);
        }

        public Span<Vec2f> AsVec2fSpan()
        {
            return AsSpan<Vec2f>();
        }
    }
}
