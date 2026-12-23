using System;
using System.Buffers;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.CoreModule
{
    public partial class MatOfPoint3 : Mat
    {
        public MatOfPoint3(params Vec3i[] a)
            : base()
        {
            fromVec3iArray(a);
        }

        public void fromVec3iArray(params Vec3i[] a)
        {
            fromVec3iSpan(a);
        }

        public Vec3i[] toVec3iArray()
        {
            int num = (int)total();
            Vec3i[] ap = new Vec3i[num];
            if (num == 0)
            {
                return ap;
            }

            Converters.CopyMatToSpan<Vec3i>(this, ap, num);

            return ap;
        }

        public MatOfPoint3(params Vec3f[] a)
            : base()
        {
            fromVec3fArray(a);
        }

        public void fromVec3fArray(params Vec3f[] a)
        {
            fromVec3fSpan(a);
        }

        public Vec3f[] toVec3fArray()
        {
            int num = (int)total();
            Vec3f[] ap = new Vec3f[num];
            if (num == 0)
            {
                return ap;
            }

            if (isContinuous())
            {
                Span<Vec3i> span = AsSpan<Vec3i>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref Vec3f vec_ap = ref ap[i];
                    ref readonly Vec3i vec_span = ref span[i];
                    vec_ap.Item1 = vec_span.Item1;
                    vec_ap.Item2 = vec_span.Item2;
                    vec_ap.Item3 = vec_span.Item3;
                }

                return ap;
            }

            Vec3i[] buff = ArrayPool<Vec3i>.Shared.Rent(num);

            Span<Vec3i> buffSpan = buff.AsSpan(0, num);
            Converters.CopyMatToSpan<Vec3i>(this, buffSpan, num);

            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref Vec3f vec_ap = ref ap[i];
                ref readonly Vec3i vec_span = ref buffSpan[i];
                vec_ap.Item1 = vec_span.Item1;
                vec_ap.Item2 = vec_span.Item2;
                vec_ap.Item3 = vec_span.Item3;
            }

            ArrayPool<Vec3i>.Shared.Return(buff);

            return ap;
        }

        public MatOfPoint3(params Vec3d[] a)
            : base()
        {
            fromVec3dArray(a);
        }

        public void fromVec3dArray(params Vec3d[] a)
        {
            fromVec3dSpan(a);
        }

        public Vec3d[] toVec3dArray()
        {
            int num = (int)total();
            Vec3d[] ap = new Vec3d[num];
            if (num == 0)
            {
                return ap;
            }

            if (isContinuous())
            {
                Span<Vec3i> span = AsSpan<Vec3i>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref Vec3d vec_ap = ref ap[i];
                    ref readonly Vec3i vec_span = ref span[i];
                    vec_ap.Item1 = vec_span.Item1;
                    vec_ap.Item2 = vec_span.Item2;
                    vec_ap.Item3 = vec_span.Item3;
                }

                return ap;
            }

            Vec3i[] buff = ArrayPool<Vec3i>.Shared.Rent(num);

            Span<Vec3i> buffSpan = buff.AsSpan(0, num);
            Converters.CopyMatToSpan<Vec3i>(this, buffSpan, num);

            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref Vec3d vec_ap = ref ap[i];
                ref readonly Vec3i vec_span = ref buffSpan[i];
                vec_ap.Item1 = vec_span.Item1;
                vec_ap.Item2 = vec_span.Item2;
                vec_ap.Item3 = vec_span.Item3;
            }

            ArrayPool<Vec3i>.Shared.Return(buff);

            return ap;
        }
    }
}
