using System;
using System.Buffers;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;
using UnityEngine;

namespace OpenCVForUnity.CoreModule
{
    public partial class MatOfInt4 : Mat
    {
        public MatOfInt4(params Vector4[] a)
            : base()
        {
            fromVector4Array(a);
        }

        public MatOfInt4(ReadOnlySpan<Vector4> a)
            : base()
        {
            fromVector4Span(a);
        }

        public void fromVector4Array(params Vector4[] a)
        {
            fromVector4Span(a);
        }

        public void fromVector4Span(ReadOnlySpan<Vector4> a)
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
                    ref readonly var vector_a = ref a[i];
                    vec_span.Item1 = (int)vector_a.x;
                    vec_span.Item2 = (int)vector_a.y;
                    vec_span.Item3 = (int)vector_a.z;
                    vec_span.Item4 = (int)vector_a.w;
                }

                return;
            }

            Vec4i[] buff = ArrayPool<Vec4i>.Shared.Rent(num);

            Span<Vec4i> buffSpan = buff.AsSpan(0, num);
            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref Vec4i vec_span = ref buffSpan[i];
                ref readonly var vector_a = ref a[i];
                vec_span.Item1 = (int)vector_a.x;
                vec_span.Item2 = (int)vector_a.y;
                vec_span.Item3 = (int)vector_a.z;
                vec_span.Item4 = (int)vector_a.w;
            }

            Converters.CopySpanToMat<Vec4i>(buffSpan, this, num);

            ArrayPool<Vec4i>.Shared.Return(buff);
        }

        public Vector4[] toVector4Array()
        {
            int num = (int)total();
            Vector4[] ap = new Vector4[num];
            if (num == 0)
            {
                return ap;
            }

            if (isContinuous())
            {
                Span<Vec4i> span = AsSpan<Vec4i>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref var vector_a = ref ap[i];
                    ref readonly Vec4i vec_span = ref span[i];
                    vector_a.x = vec_span.Item1;
                    vector_a.y = vec_span.Item2;
                    vector_a.z = vec_span.Item3;
                    vector_a.w = vec_span.Item4;
                }

                return ap;
            }

            Vec4i[] buff = ArrayPool<Vec4i>.Shared.Rent(num);

            Span<Vec4i> buffSpan = buff.AsSpan(0, num);
            Converters.CopyMatToSpan<Vec4i>(this, buffSpan, num);

            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref var vector_a = ref ap[i];
                ref readonly Vec4i vec_span = ref buffSpan[i];
                vector_a.x = vec_span.Item1;
                vector_a.y = vec_span.Item2;
                vector_a.z = vec_span.Item3;
                vector_a.w = vec_span.Item4;
            }

            ArrayPool<Vec4i>.Shared.Return(buff);

            return ap;
        }
    }
}
