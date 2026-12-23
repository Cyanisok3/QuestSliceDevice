using System;
using System.Buffers;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.CoreModule
{
    public partial class MatOfPoint3f : Mat
    {
        public MatOfPoint3f(ReadOnlySpan<Vec3f> a)
            : base()
        {
            fromVec3fSpan(a);
        }

        public void fromVec3fSpan(ReadOnlySpan<Vec3f> a)
        {
            if (a == null || a.Length == 0)
            {
                return;
            }

            int num = a.Length;
            alloc(num);

            Converters.CopySpanToMat<Vec3f>(a, this, num);
        }

        public MatOfPoint3f(ReadOnlySpan<Vec3i> a)
            : base()
        {
            fromVec3iSpan(a);
        }

        public void fromVec3iSpan(ReadOnlySpan<Vec3i> a)
        {
            if (a == null || a.Length == 0)
            {
                return;
            }

            int num = a.Length;
            alloc(num);

            if (isContinuous())
            {
                Span<Vec3f> span = AsSpan<Vec3f>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref Vec3f vec_span = ref span[i];
                    ref readonly Vec3i vec_a = ref a[i];
                    vec_span.Item1 = vec_a.Item1;
                    vec_span.Item2 = vec_a.Item2;
                    vec_span.Item3 = vec_a.Item3;
                }

                return;
            }

            Vec3f[] buff = ArrayPool<Vec3f>.Shared.Rent(num);

            Span<Vec3f> buffSpan = buff.AsSpan(0, num);
            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref Vec3f vec_span = ref buffSpan[i];
                ref readonly Vec3i vec_a = ref a[i];
                vec_span.Item1 = vec_a.Item1;
                vec_span.Item2 = vec_a.Item2;
                vec_span.Item3 = vec_a.Item3;
            }

            Converters.CopySpanToMat<Vec3f>(buffSpan, this, num);

            ArrayPool<Vec3f>.Shared.Return(buff);
        }

        public MatOfPoint3f(ReadOnlySpan<Vec3d> a)
            : base()
        {
            fromVec3dSpan(a);
        }

        public void fromVec3dSpan(ReadOnlySpan<Vec3d> a)
        {
            if (a == null || a.Length == 0)
            {
                return;
            }

            int num = a.Length;
            alloc(num);

            if (isContinuous())
            {
                Span<Vec3f> span = AsSpan<Vec3f>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref Vec3f vec_span = ref span[i];
                    ref readonly Vec3d vec_a = ref a[i];
                    vec_span.Item1 = (float)vec_a.Item1;
                    vec_span.Item2 = (float)vec_a.Item2;
                    vec_span.Item3 = (float)vec_a.Item3;
                }

                return;
            }

            Vec3f[] buff = ArrayPool<Vec3f>.Shared.Rent(num);

            Span<Vec3f> buffSpan = buff.AsSpan(0, num);
            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref Vec3f vec_span = ref buffSpan[i];
                ref readonly Vec3d vec_a = ref a[i];
                vec_span.Item1 = (float)vec_a.Item1;
                vec_span.Item2 = (float)vec_a.Item2;
                vec_span.Item3 = (float)vec_a.Item3;
            }

            Converters.CopySpanToMat<Vec3f>(buffSpan, this, num);

            ArrayPool<Vec3f>.Shared.Return(buff);
        }

        public Span<Vec3f> AsVec3fSpan()
        {
            return AsSpan<Vec3f>();
        }
    }
}
