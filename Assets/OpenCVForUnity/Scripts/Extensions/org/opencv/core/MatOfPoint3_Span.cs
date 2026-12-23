using System;
using System.Buffers;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.CoreModule
{
    public partial class MatOfPoint3 : Mat
    {
        public MatOfPoint3(ReadOnlySpan<Vec3i> a)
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

            Converters.CopySpanToMat<Vec3i>(a, this, num);
        }

        public MatOfPoint3(ReadOnlySpan<Vec3f> a)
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

            if (isContinuous())
            {
                Span<Vec3i> span = AsSpan<Vec3i>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref Vec3i vec_span = ref span[i];
                    ref readonly Vec3f vec_a = ref a[i];
                    vec_span.Item1 = (int)vec_a.Item1;
                    vec_span.Item2 = (int)vec_a.Item2;
                    vec_span.Item3 = (int)vec_a.Item3;
                }

                return;
            }

            Vec3i[] buff = ArrayPool<Vec3i>.Shared.Rent(num);

            Span<Vec3i> buffSpan = buff.AsSpan(0, num);
            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref Vec3i vec_span = ref buffSpan[i];
                ref readonly Vec3f vec_a = ref a[i];
                vec_span.Item1 = (int)vec_a.Item1;
                vec_span.Item2 = (int)vec_a.Item2;
                vec_span.Item3 = (int)vec_a.Item3;
            }

            Converters.CopySpanToMat<Vec3i>(buffSpan, this, num);

            ArrayPool<Vec3i>.Shared.Return(buff);
        }

        public MatOfPoint3(ReadOnlySpan<Vec3d> a)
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
                Span<Vec3i> span = AsSpan<Vec3i>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref Vec3i vec_span = ref span[i];
                    ref readonly Vec3d vec_a = ref a[i];
                    vec_span.Item1 = (int)vec_a.Item1;
                    vec_span.Item2 = (int)vec_a.Item2;
                    vec_span.Item3 = (int)vec_a.Item3;
                }

                return;
            }

            Vec3i[] buff = ArrayPool<Vec3i>.Shared.Rent(num);

            Span<Vec3i> buffSpan = buff.AsSpan(0, num);
            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref Vec3i vec_span = ref buffSpan[i];
                ref readonly Vec3d vec_a = ref a[i];
                vec_span.Item1 = (int)vec_a.Item1;
                vec_span.Item2 = (int)vec_a.Item2;
                vec_span.Item3 = (int)vec_a.Item3;
            }

            Converters.CopySpanToMat<Vec3i>(buffSpan, this, num);

            ArrayPool<Vec3i>.Shared.Return(buff);
        }

        public Span<Vec3i> AsVec3iSpan()
        {
            return AsSpan<Vec3i>();
        }
    }
}
