using System;
using System.Buffers;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.CoreModule
{
    public partial class MatOfRotatedRect : Mat
    {
        public MatOfRotatedRect(ReadOnlySpan<Vec5f> a)
            : base()
        {
            fromVec5fSpan(a);
        }

        public void fromVec5fSpan(ReadOnlySpan<Vec5f> a)
        {
            if (a == null || a.Length == 0)
            {
                return;
            }

            int num = a.Length;
            alloc(num);

            Converters.CopySpanToMat<Vec5f>(a, this, num);
        }

        public MatOfRotatedRect(ReadOnlySpan<Vec5d> a)
            : base()
        {
            fromVec5dSpan(a);
        }

        public void fromVec5dSpan(ReadOnlySpan<Vec5d> a)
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
                    ref readonly Vec5d vec_a = ref a[i];
                    vec_span.Item1 = (float)vec_a.Item1;
                    vec_span.Item2 = (float)vec_a.Item2;
                    vec_span.Item3 = (float)vec_a.Item3;
                    vec_span.Item4 = (float)vec_a.Item4;
                    vec_span.Item5 = (float)vec_a.Item5;
                }

                return;
            }

            Vec5f[] buff = ArrayPool<Vec5f>.Shared.Rent(num);

            Span<Vec5f> buffSpan = buff.AsSpan(0, num);
            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref Vec5f vec_span = ref buffSpan[i];
                ref readonly Vec5d vec_a = ref a[i];
                vec_span.Item1 = (float)vec_a.Item1;
                vec_span.Item2 = (float)vec_a.Item2;
                vec_span.Item3 = (float)vec_a.Item3;
                vec_span.Item4 = (float)vec_a.Item4;
                vec_span.Item5 = (float)vec_a.Item5;
            }

            Converters.CopySpanToMat<Vec5f>(buffSpan, this, num);

            ArrayPool<Vec5f>.Shared.Return(buff);
        }

        public Span<Vec5f> AsVec5fSpan()
        {
            return AsSpan<Vec5f>();
        }
    }
}
