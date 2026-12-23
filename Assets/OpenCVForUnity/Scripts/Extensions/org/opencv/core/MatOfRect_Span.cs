using System;
using System.Buffers;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.CoreModule
{
    public partial class MatOfRect : Mat
    {
        public MatOfRect(ReadOnlySpan<Vec4i> a)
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

            Converters.CopySpanToMat<Vec4i>(a, this, num);
        }

        public MatOfRect(ReadOnlySpan<Vec4f> a)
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
                Span<Vec4i> span = AsSpan<Vec4i>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref Vec4i vec_span = ref span[i];
                    ref readonly Vec4f vec_a = ref a[i];
                    vec_span.Item1 = (int)vec_a.Item1;
                    vec_span.Item2 = (int)vec_a.Item2;
                    vec_span.Item3 = (int)vec_a.Item3;
                    vec_span.Item4 = (int)vec_a.Item4;
                }

                return;
            }

            Vec4i[] buff = ArrayPool<Vec4i>.Shared.Rent(num);

            Span<Vec4i> buffSpan = buff.AsSpan(0, num);
            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref Vec4i vec_span = ref buffSpan[i];
                ref readonly Vec4f vec_a = ref a[i];
                vec_span.Item1 = (int)vec_a.Item1;
                vec_span.Item2 = (int)vec_a.Item2;
                vec_span.Item3 = (int)vec_a.Item3;
                vec_span.Item4 = (int)vec_a.Item4;
            }

            Converters.CopySpanToMat<Vec4i>(buffSpan, this, num);

            ArrayPool<Vec4i>.Shared.Return(buff);
        }

        public MatOfRect(ReadOnlySpan<Vec4d> a)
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

            if (isContinuous())
            {
                Span<Vec4i> span = AsSpan<Vec4i>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref Vec4i vec_span = ref span[i];
                    ref readonly Vec4d vec_a = ref a[i];
                    vec_span.Item1 = (int)vec_a.Item1;
                    vec_span.Item2 = (int)vec_a.Item2;
                    vec_span.Item3 = (int)vec_a.Item3;
                    vec_span.Item4 = (int)vec_a.Item4;
                }

                return;
            }

            Vec4i[] buff = ArrayPool<Vec4i>.Shared.Rent(num);

            Span<Vec4i> buffSpan = buff.AsSpan(0, num);
            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref Vec4i vec_span = ref buffSpan[i];
                ref readonly Vec4d vec_a = ref a[i];
                vec_span.Item1 = (int)vec_a.Item1;
                vec_span.Item2 = (int)vec_a.Item2;
                vec_span.Item3 = (int)vec_a.Item3;
                vec_span.Item4 = (int)vec_a.Item4;
            }

            Converters.CopySpanToMat<Vec4i>(buffSpan, this, num);

            ArrayPool<Vec4i>.Shared.Return(buff);
        }

        public Span<Vec4i> AsVec4iSpan()
        {
            return AsSpan<Vec4i>();
        }
    }
}
