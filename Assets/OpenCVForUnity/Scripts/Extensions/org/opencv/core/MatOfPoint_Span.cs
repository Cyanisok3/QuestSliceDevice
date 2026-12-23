using System;
using System.Buffers;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.CoreModule
{
    public partial class MatOfPoint : Mat
    {
        public MatOfPoint(ReadOnlySpan<Vec2i> a)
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

            Converters.CopySpanToMat<Vec2i>(a, this, num);
        }

        public MatOfPoint(ReadOnlySpan<Vec2f> a)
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

            if (isContinuous())
            {
                Span<Vec2i> span = AsSpan<Vec2i>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref Vec2i vec_span = ref span[i];
                    ref readonly Vec2f vec_a = ref a[i];
                    vec_span.Item1 = (int)vec_a.Item1;
                    vec_span.Item2 = (int)vec_a.Item2;
                }

                return;
            }

            Vec2i[] buff = ArrayPool<Vec2i>.Shared.Rent(num);

            Span<Vec2i> buffSpan = buff.AsSpan(0, num);
            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref Vec2i vec_span = ref buffSpan[i];
                ref readonly Vec2f vec_a = ref a[i];
                vec_span.Item1 = (int)vec_a.Item1;
                vec_span.Item2 = (int)vec_a.Item2;
            }

            Converters.CopySpanToMat<Vec2i>(buffSpan, this, num);

            ArrayPool<Vec2i>.Shared.Return(buff);
        }

        public MatOfPoint(ReadOnlySpan<Vec2d> a)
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
                Span<Vec2i> span = AsSpan<Vec2i>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref Vec2i vec_span = ref span[i];
                    ref readonly Vec2d vec_a = ref a[i];
                    vec_span.Item1 = (int)vec_a.Item1;
                    vec_span.Item2 = (int)vec_a.Item2;
                }

                return;
            }

            Vec2i[] buff = ArrayPool<Vec2i>.Shared.Rent(num);

            Span<Vec2i> buffSpan = buff.AsSpan(0, num);
            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref Vec2i vec_span = ref buffSpan[i];
                ref readonly Vec2d vec_a = ref a[i];
                vec_span.Item1 = (int)vec_a.Item1;
                vec_span.Item2 = (int)vec_a.Item2;
            }

            Converters.CopySpanToMat<Vec2i>(buffSpan, this, num);

            ArrayPool<Vec2i>.Shared.Return(buff);
        }

        public Span<Vec2i> AsVec2iSpan()
        {
            return AsSpan<Vec2i>();
        }
    }
}
