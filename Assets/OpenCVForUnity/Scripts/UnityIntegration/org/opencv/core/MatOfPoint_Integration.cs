using System;
using System.Buffers;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;
using UnityEngine;

namespace OpenCVForUnity.CoreModule
{
    public partial class MatOfPoint : Mat
    {
        public MatOfPoint(params Vector2Int[] a)
            : base()
        {
            fromVector2IntArray(a);
        }

        public MatOfPoint(ReadOnlySpan<Vector2Int> a)
            : base()
        {
            fromVector2IntSpan(a);
        }

        public void fromVector2IntArray(params Vector2Int[] a)
        {
            fromVector2IntSpan(a);
        }

        public void fromVector2IntSpan(ReadOnlySpan<Vector2Int> a)
        {
            if (a == null || a.Length == 0)
            {
                return;
            }

            int num = a.Length;
            alloc(num);

            Converters.CopySpanToMat<Vector2Int>(a, this, num);
        }

        public Vector2Int[] toVector2IntArray()
        {
            int num = (int)total();
            Vector2Int[] ap = new Vector2Int[num];
            if (num == 0)
            {
                return ap;
            }

            Converters.CopyMatToSpan<Vector2Int>(this, ap, num);

            return ap;
        }

        public MatOfPoint(params Vector2[] a)
            : base()
        {
            fromVector2Array(a);
        }

        public MatOfPoint(ReadOnlySpan<Vector2> a)
            : base()
        {
            fromVector2Span(a);
        }

        public void fromVector2Array(params Vector2[] a)
        {
            fromVector2Span(a);
        }

        public void fromVector2Span(ReadOnlySpan<Vector2> a)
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
                    ref readonly var vector_a = ref a[i];
                    vec_span.Item1 = (int)vector_a.x;
                    vec_span.Item2 = (int)vector_a.y;
                }

                return;
            }

            Vec2i[] buff = ArrayPool<Vec2i>.Shared.Rent(num);

            Span<Vec2i> buffSpan = buff.AsSpan(0, num);
            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref Vec2i vec_span = ref buffSpan[i];
                ref readonly var vector_a = ref a[i];
                vec_span.Item1 = (int)vector_a.x;
                vec_span.Item2 = (int)vector_a.y;
            }

            Converters.CopySpanToMat<Vec2i>(buffSpan, this, num);

            ArrayPool<Vec2i>.Shared.Return(buff);
        }

        public Vector2[] toVector2Array()
        {
            int num = (int)total();
            Vector2[] ap = new Vector2[num];
            if (num == 0)
            {
                return ap;
            }

            if (isContinuous())
            {
                Span<Vec2i> span = AsSpan<Vec2i>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref var vector_ap = ref ap[i];
                    ref readonly Vec2i vec_span = ref span[i];
                    vector_ap.x = vec_span.Item1;
                    vector_ap.y = vec_span.Item2;
                }

                return ap;
            }

            Vec2i[] buff = ArrayPool<Vec2i>.Shared.Rent(num);

            Span<Vec2i> buffSpan = buff.AsSpan(0, num);
            Converters.CopyMatToSpan<Vec2i>(this, buffSpan, num);

            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref var vector_ap = ref ap[i];
                ref readonly Vec2i vec_span = ref buffSpan[i];
                vector_ap.x = vec_span.Item1;
                vector_ap.y = vec_span.Item2;
            }

            ArrayPool<Vec2i>.Shared.Return(buff);

            return ap;
        }

        public Span<Vector2Int> AsVector2IntSpan()
        {
            return AsSpan<Vector2Int>();
        }
    }
}
