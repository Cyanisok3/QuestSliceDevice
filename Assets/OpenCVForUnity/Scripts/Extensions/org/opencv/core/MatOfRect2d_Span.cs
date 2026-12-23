using System;
using System.Buffers;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.CoreModule
{
    public partial class MatOfRect2d : Mat
    {
        public MatOfRect2d(ReadOnlySpan<Vec4d> a)
            : base()
        {
            fromVec4dSpan(a);
        }

        public void fromVec4dSpan(ReadOnlySpan<Vec4d> a)
        {
            if (a == null || a.Length == 0)
            {
                return;
            }

            int num = a.Length;
            alloc(num);

            Converters.CopySpanToMat<Vec4d>(a, this, num);
        }

        public MatOfRect2d(ReadOnlySpan<Vec4f> a)
            : base()
        {
            fromVec4fSpan(a);
        }

        public void fromVec4fSpan(ReadOnlySpan<Vec4f> a)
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
                    ref readonly Vec4f vec_a = ref a[i];
                    vec_span.Item1 = vec_a.Item1;
                    vec_span.Item2 = vec_a.Item2;
                    vec_span.Item3 = vec_a.Item3;
                    vec_span.Item4 = vec_a.Item4;
                }

                return;
            }

            Vec4d[] buff = ArrayPool<Vec4d>.Shared.Rent(num);

            Span<Vec4d> buffSpan = buff.AsSpan(0, num);
            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref Vec4d vec_span = ref buffSpan[i];
                ref readonly Vec4f vec_a = ref a[i];
                vec_span.Item1 = vec_a.Item1;
                vec_span.Item2 = vec_a.Item2;
                vec_span.Item3 = vec_a.Item3;
                vec_span.Item4 = vec_a.Item4;
            }

            Converters.CopySpanToMat<Vec4d>(buffSpan, this, num);

            ArrayPool<Vec4d>.Shared.Return(buff);
        }

        public MatOfRect2d(ReadOnlySpan<Vec4i> a)
            : base()
        {
            fromVec4iSpan(a);
        }

        public void fromVec4iSpan(ReadOnlySpan<Vec4i> a)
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
                    ref readonly Vec4i vec_a = ref a[i];
                    vec_span.Item1 = vec_a.Item1;
                    vec_span.Item2 = vec_a.Item2;
                    vec_span.Item3 = vec_a.Item3;
                    vec_span.Item4 = vec_a.Item4;
                }

                return;
            }

            Vec4d[] buff = ArrayPool<Vec4d>.Shared.Rent(num);

            Span<Vec4d> buffSpan = buff.AsSpan(0, num);
            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref Vec4d vec_span = ref buffSpan[i];
                ref readonly Vec4i vec_a = ref a[i];
                vec_span.Item1 = vec_a.Item1;
                vec_span.Item2 = vec_a.Item2;
                vec_span.Item3 = vec_a.Item3;
                vec_span.Item4 = vec_a.Item4;
            }

            Converters.CopySpanToMat<Vec4d>(buffSpan, this, num);

            ArrayPool<Vec4d>.Shared.Return(buff);
        }

        public Span<Vec4d> AsVec4dSpan()
        {
            return AsSpan<Vec4d>();
        }
    }
}
