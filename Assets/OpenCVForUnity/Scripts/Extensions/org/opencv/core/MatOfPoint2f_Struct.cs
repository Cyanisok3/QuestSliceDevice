using System;
using System.Buffers;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.CoreModule
{
    public partial class MatOfPoint2f : Mat
    {
        public MatOfPoint2f(params Vec2f[] a)
           : base()
        {
            fromVec2fArray(a);
        }

        public void fromVec2fArray(params Vec2f[] a)
        {
            fromVec2fSpan(a);
        }

        public Vec2f[] toVec2fArray()
        {
            int num = (int)total();
            Vec2f[] ap = new Vec2f[num];
            if (num == 0)
            {
                return ap;
            }

            Converters.CopyMatToSpan<Vec2f>(this, ap, num);

            return ap;
        }

        public MatOfPoint2f(params Vec2i[] a)
            : base()
        {
            fromVec2iArray(a);
        }

        public void fromVec2iArray(params Vec2i[] a)
        {
            fromVec2iSpan(a);
        }

        public Vec2i[] toVec2iArray()
        {
            int num = (int)total();
            Vec2i[] ap = new Vec2i[num];
            if (num == 0)
            {
                return ap;
            }

            if (isContinuous())
            {
                Span<Vec2f> span = AsSpan<Vec2f>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref Vec2i vec_ap = ref ap[i];
                    ref readonly Vec2f vec_span = ref span[i];
                    vec_ap.Item1 = (int)vec_span.Item1;
                    vec_ap.Item2 = (int)vec_span.Item2;
                }

                return ap;
            }

            Vec2f[] buff = ArrayPool<Vec2f>.Shared.Rent(num);

            Span<Vec2f> buffSpan = buff.AsSpan(0, num);
            Converters.CopyMatToSpan<Vec2f>(this, buffSpan, num);

            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref Vec2i vec_ap = ref ap[i];
                ref readonly Vec2f vec_span = ref buffSpan[i];
                vec_ap.Item1 = (int)vec_span.Item1;
                vec_ap.Item2 = (int)vec_span.Item2;
            }

            ArrayPool<Vec2f>.Shared.Return(buff);

            return ap;
        }

        public MatOfPoint2f(params Vec2d[] a)
            : base()
        {
            fromVec2dArray(a);
        }

        public void fromVec2dArray(params Vec2d[] a)
        {
            fromVec2dSpan(a);
        }

        public Vec2d[] toVec2dArray()
        {
            int num = (int)total();
            Vec2d[] ap = new Vec2d[num];
            if (num == 0)
            {
                return ap;
            }

            if (isContinuous())
            {
                Span<Vec2f> span = AsSpan<Vec2f>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref Vec2d vec_ap = ref ap[i];
                    ref readonly Vec2f vec_span = ref span[i];
                    vec_ap.Item1 = vec_span.Item1;
                    vec_ap.Item2 = vec_span.Item2;
                }

                return ap;
            }

            Vec2f[] buff = ArrayPool<Vec2f>.Shared.Rent(num);

            Span<Vec2f> buffSpan = buff.AsSpan(0, num);
            Converters.CopyMatToSpan<Vec2f>(this, buffSpan, num);

            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref Vec2d vec_ap = ref ap[i];
                ref readonly Vec2f vec_span = ref buffSpan[i];
                vec_ap.Item1 = vec_span.Item1;
                vec_ap.Item2 = vec_span.Item2;
            }

            ArrayPool<Vec2f>.Shared.Return(buff);

            return ap;
        }
    }
}
