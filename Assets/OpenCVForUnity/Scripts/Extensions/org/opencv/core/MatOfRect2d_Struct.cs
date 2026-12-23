using System;
using System.Buffers;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.CoreModule
{
    public partial class MatOfRect2d : Mat
    {
        public MatOfRect2d(params Vec4d[] a)
         : base()
        {
            fromVec4dArray(a);
        }

        public void fromVec4dArray(params Vec4d[] a)
        {
            fromVec4dSpan(a);
        }

        public Vec4d[] toVec4dArray()
        {
            int num = (int)total();
            Vec4d[] ap = new Vec4d[num];
            if (num == 0)
            {
                return ap;
            }

            Converters.CopyMatToSpan<Vec4d>(this, ap, num);

            return ap;
        }

        public MatOfRect2d(params Vec4f[] a)
            : base()
        {
            fromVec4fArray(a);
        }

        public void fromVec4fArray(params Vec4f[] a)
        {
            fromVec4fSpan(a);
        }

        public Vec4f[] toVec4fArray()
        {
            int num = (int)total();
            Vec4f[] ap = new Vec4f[num];
            if (num == 0)
            {
                return ap;
            }

            if (isContinuous())
            {
                Span<Vec4d> span = AsSpan<Vec4d>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref Vec4f vec_ap = ref ap[i];
                    ref readonly Vec4d vec_span = ref span[i];
                    vec_ap.Item1 = (float)vec_span.Item1;
                    vec_ap.Item2 = (float)vec_span.Item2;
                    vec_ap.Item3 = (float)vec_span.Item3;
                    vec_ap.Item4 = (float)vec_span.Item4;
                }

                return ap;
            }

            Vec4d[] buff = ArrayPool<Vec4d>.Shared.Rent(num);

            Span<Vec4d> buffSpan = buff.AsSpan(0, num);
            Converters.CopyMatToSpan<Vec4d>(this, buffSpan, num);

            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref Vec4f vec_ap = ref ap[i];
                ref readonly Vec4d vec_span = ref buffSpan[i];
                vec_ap.Item1 = (float)vec_span.Item1;
                vec_ap.Item2 = (float)vec_span.Item2;
                vec_ap.Item3 = (float)vec_span.Item3;
                vec_ap.Item4 = (float)vec_span.Item4;
            }

            ArrayPool<Vec4d>.Shared.Return(buff);

            return ap;
        }

        public MatOfRect2d(params Vec4i[] a)
            : base()
        {
            fromVec4iArray(a);
        }

        public void fromVec4iArray(params Vec4i[] a)
        {
            fromVec4iSpan(a);
        }

        public Vec4i[] toVec4iArray()
        {
            int num = (int)total();
            Vec4i[] ap = new Vec4i[num];
            if (num == 0)
            {
                return ap;
            }

            if (isContinuous())
            {
                Span<Vec4d> span = AsSpan<Vec4d>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref Vec4i vec_ap = ref ap[i];
                    ref readonly Vec4d vec_span = ref span[i];
                    vec_ap.Item1 = (int)vec_span.Item1;
                    vec_ap.Item2 = (int)vec_span.Item2;
                    vec_ap.Item3 = (int)vec_span.Item3;
                    vec_ap.Item4 = (int)vec_span.Item4;
                }

                return ap;
            }

            Vec4d[] buff = ArrayPool<Vec4d>.Shared.Rent(num);

            Span<Vec4d> buffSpan = buff.AsSpan(0, num);
            Converters.CopyMatToSpan<Vec4d>(this, buffSpan, num);

            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref Vec4i vec_ap = ref ap[i];
                ref readonly Vec4d vec_span = ref buffSpan[i];
                vec_ap.Item1 = (int)vec_span.Item1;
                vec_ap.Item2 = (int)vec_span.Item2;
                vec_ap.Item3 = (int)vec_span.Item3;
                vec_ap.Item4 = (int)vec_span.Item4;
            }

            ArrayPool<Vec4d>.Shared.Return(buff);

            return ap;
        }
    }
}
