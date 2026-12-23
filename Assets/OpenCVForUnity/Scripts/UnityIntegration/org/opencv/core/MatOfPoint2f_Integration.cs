using System;
using System.Buffers;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;
using UnityEngine;

namespace OpenCVForUnity.CoreModule
{
    public partial class MatOfPoint2f : Mat
    {
        public MatOfPoint2f(params Vector2Int[] a)
            : base()
        {
            fromVector2IntArray(a);
        }

        public MatOfPoint2f(ReadOnlySpan<Vector2Int> a)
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

            if (isContinuous())
            {
                Span<Vec2f> span = AsSpan<Vec2f>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref Vec2f vec_span = ref span[i];
                    ref readonly var vector_a = ref a[i];
                    vec_span.Item1 = vector_a.x;
                    vec_span.Item2 = vector_a.y;
                }

                return;
            }

            Vec2f[] buff = ArrayPool<Vec2f>.Shared.Rent(num);

            Span<Vec2f> buffSpan = buff.AsSpan(0, num);
            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref Vec2f vec_span = ref buffSpan[i];
                ref readonly var vector_a = ref a[i];
                vec_span.Item1 = vector_a.x;
                vec_span.Item2 = vector_a.y;
            }

            Converters.CopySpanToMat<Vec2f>(buffSpan, this, num);

            ArrayPool<Vec2f>.Shared.Return(buff);
        }

        public Vector2Int[] toVector2IntArray()
        {
            int num = (int)total();
            Vector2Int[] ap = new Vector2Int[num];
            if (num == 0)
            {
                return ap;
            }

            if (isContinuous())
            {
                Span<Vec2f> span = AsSpan<Vec2f>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref var vector_ap = ref ap[i];
                    ref readonly Vec2f vec_span = ref span[i];
                    vector_ap.x = (int)vec_span.Item1;
                    vector_ap.y = (int)vec_span.Item2;
                }

                return ap;
            }

            Vec2f[] buff = ArrayPool<Vec2f>.Shared.Rent(num);

            Span<Vec2f> buffSpan = buff.AsSpan(0, num);
            Converters.CopyMatToSpan<Vec2f>(this, buffSpan, num);

            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref var vector_ap = ref ap[i];
                ref readonly Vec2f vec_span = ref buffSpan[i];
                vector_ap.x = (int)vec_span.Item1;
                vector_ap.y = (int)vec_span.Item2;
            }

            ArrayPool<Vec2f>.Shared.Return(buff);

            return ap;
        }

        public MatOfPoint2f(params Vector2[] a)
            : base()
        {
            fromVector2Array(a);
        }

        public MatOfPoint2f(ReadOnlySpan<Vector2> a)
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

            Converters.CopySpanToMat<Vector2>(a, this, num);
        }

        public Vector2[] toVector2Array()
        {
            int num = (int)total();
            Vector2[] ap = new Vector2[num];
            if (num == 0)
            {
                return ap;
            }

            Converters.CopyMatToSpan<Vector2>(this, ap, num);

            return ap;
        }

        public Span<Vector2> AsVector2Span()
        {
            return AsSpan<Vector2>();
        }
    }
}
