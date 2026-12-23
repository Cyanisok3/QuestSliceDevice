using System;
using System.Buffers;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;
using UnityEngine;

namespace OpenCVForUnity.CoreModule
{
    public partial class MatOfRect : Mat
    {
        public MatOfRect(params UnityEngine.RectInt[] a)
            : base()
        {
            fromRectIntArray(a);
        }

        public MatOfRect(ReadOnlySpan<UnityEngine.RectInt> a)
            : base()
        {
            fromRectIntSpan(a);
        }

        public void fromRectIntArray(params UnityEngine.RectInt[] a)
        {
            fromRectIntSpan(a);
        }

        public void fromRectIntSpan(ReadOnlySpan<UnityEngine.RectInt> a)
        {
            if (a == null || a.Length == 0)
            {
                return;
            }

            int num = a.Length;
            alloc(num);

            Converters.CopySpanToMat<UnityEngine.RectInt>(a, this, num);
        }

        public UnityEngine.RectInt[] toRectIntArray()
        {
            int num = (int)total();
            UnityEngine.RectInt[] ap = new UnityEngine.RectInt[num];
            if (num == 0)
            {
                return ap;
            }

            Converters.CopyMatToSpan<UnityEngine.RectInt>(this, ap, num);

            return ap;
        }

        public MatOfRect(params UnityEngine.Rect[] a)
            : base()
        {
            fromRectArray(a);
        }

        public MatOfRect(ReadOnlySpan<UnityEngine.Rect> a)
            : base()
        {
            fromRectSpan(a);
        }

        public void fromRectArray(params UnityEngine.Rect[] a)
        {
            fromRectSpan(a);
        }

        public void fromRectSpan(ReadOnlySpan<UnityEngine.Rect> a)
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
                    ref readonly var rect_a = ref a[i];
                    vec_span.Item1 = (int)rect_a.x;
                    vec_span.Item2 = (int)rect_a.y;
                    vec_span.Item3 = (int)rect_a.width;
                    vec_span.Item4 = (int)rect_a.height;
                }

                return;
            }

            Vec4i[] buff = ArrayPool<Vec4i>.Shared.Rent(num);

            Span<Vec4i> buffSpan = buff.AsSpan(0, num);
            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref Vec4i vec_span = ref buffSpan[i];
                ref readonly var rect_a = ref a[i];
                vec_span.Item1 = (int)rect_a.x;
                vec_span.Item2 = (int)rect_a.y;
                vec_span.Item3 = (int)rect_a.width;
                vec_span.Item4 = (int)rect_a.height;
            }

            Converters.CopySpanToMat<Vec4i>(buffSpan, this, num);

            ArrayPool<Vec4i>.Shared.Return(buff);
        }

        public UnityEngine.Rect[] toRectArray()
        {
            int num = (int)total();
            UnityEngine.Rect[] ap = new UnityEngine.Rect[num];
            if (num == 0)
            {
                return ap;
            }

            if (isContinuous())
            {
                Span<Vec4i> span = AsSpan<Vec4i>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref var rect_ap = ref ap[i];
                    ref readonly Vec4i vec_span = ref span[i];
                    rect_ap.x = vec_span.Item1;
                    rect_ap.y = vec_span.Item2;
                    rect_ap.width = vec_span.Item3;
                    rect_ap.height = vec_span.Item4;
                }

                return ap;
            }

            Vec4i[] buff = ArrayPool<Vec4i>.Shared.Rent(num);

            Span<Vec4i> buffSpan = buff.AsSpan(0, num);
            Converters.CopyMatToSpan<Vec4i>(this, buffSpan, num);

            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref var rect_ap = ref ap[i];
                ref readonly Vec4i vec_span = ref buffSpan[i];
                rect_ap.x = vec_span.Item1;
                rect_ap.y = vec_span.Item2;
                rect_ap.width = vec_span.Item3;
                rect_ap.height = vec_span.Item4;
            }

            ArrayPool<Vec4i>.Shared.Return(buff);

            return ap;
        }

        public Span<UnityEngine.RectInt> AsRectIntSpan()
        {
            return AsSpan<UnityEngine.RectInt>();
        }
    }
}
