using System;
using System.Buffers;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;
using UnityEngine;

namespace OpenCVForUnity.CoreModule
{
    public partial class MatOfRect2d : Mat
    {
        public MatOfRect2d(params UnityEngine.RectInt[] a)
            : base()
        {
            fromRectIntArray(a);
        }

        public MatOfRect2d(ReadOnlySpan<UnityEngine.RectInt> a)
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

            if (isContinuous())
            {
                Span<Vec4d> span = AsSpan<Vec4d>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref Vec4d vec_span = ref span[i];
                    ref readonly var rect_a = ref a[i];
                    vec_span.Item1 = rect_a.x;
                    vec_span.Item2 = rect_a.y;
                    vec_span.Item3 = rect_a.width;
                    vec_span.Item4 = rect_a.height;
                }

                return;
            }

            Vec4d[] buff = ArrayPool<Vec4d>.Shared.Rent(num);

            Span<Vec4d> buffSpan = buff.AsSpan(0, num);
            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref Vec4d vec_span = ref buffSpan[i];
                ref readonly var tuple_a = ref a[i];
                vec_span.Item1 = tuple_a.x;
                vec_span.Item2 = tuple_a.y;
                vec_span.Item3 = tuple_a.width;
                vec_span.Item4 = tuple_a.height;
            }

            Converters.CopySpanToMat<Vec4d>(buffSpan, this, num);

            ArrayPool<Vec4d>.Shared.Return(buff);
        }

        public UnityEngine.RectInt[] toRectIntArray()
        {
            int num = (int)total();
            UnityEngine.RectInt[] ap = new UnityEngine.RectInt[num];
            if (num == 0)
            {
                return ap;
            }

            if (isContinuous())
            {
                Span<Vec4d> span = AsSpan<Vec4d>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref var rect_ap = ref ap[i];
                    ref readonly Vec4d vec_span = ref span[i];
                    rect_ap.x = (int)vec_span.Item1;
                    rect_ap.y = (int)vec_span.Item2;
                    rect_ap.width = (int)vec_span.Item3;
                    rect_ap.height = (int)vec_span.Item4;
                }

                return ap;
            }

            Vec4d[] buff = ArrayPool<Vec4d>.Shared.Rent(num);

            Span<Vec4d> buffSpan = buff.AsSpan(0, num);
            Converters.CopyMatToSpan<Vec4d>(this, buffSpan, num);

            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref var rect_ap = ref ap[i];
                ref readonly Vec4d vec_span = ref buffSpan[i];
                rect_ap.x = (int)vec_span.Item1;
                rect_ap.y = (int)vec_span.Item2;
                rect_ap.width = (int)vec_span.Item3;
                rect_ap.height = (int)vec_span.Item4;
            }

            ArrayPool<Vec4d>.Shared.Return(buff);

            return ap;
        }

        public MatOfRect2d(params UnityEngine.Rect[] a)
            : base()
        {
            fromRectArray(a);
        }

        public MatOfRect2d(ReadOnlySpan<UnityEngine.Rect> a)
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
                Span<Vec4d> span = AsSpan<Vec4d>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref Vec4d vec_span = ref span[i];
                    ref readonly var rect_a = ref a[i];
                    vec_span.Item1 = rect_a.x;
                    vec_span.Item2 = rect_a.y;
                    vec_span.Item3 = rect_a.width;
                    vec_span.Item4 = rect_a.height;
                }

                return;
            }

            Vec4d[] buff = ArrayPool<Vec4d>.Shared.Rent(num);

            Span<Vec4d> buffSpan = buff.AsSpan(0, num);
            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref Vec4d vec_span = ref buffSpan[i];
                ref readonly var rect_a = ref a[i];
                vec_span.Item1 = rect_a.x;
                vec_span.Item2 = rect_a.y;
                vec_span.Item3 = rect_a.width;
                vec_span.Item4 = rect_a.height;
            }

            Converters.CopySpanToMat<Vec4d>(buffSpan, this, num);

            ArrayPool<Vec4d>.Shared.Return(buff);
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
                Span<Vec4d> span = AsSpan<Vec4d>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref var rect_ap = ref ap[i];
                    ref readonly Vec4d vec_span = ref span[i];
                    rect_ap.x = (float)vec_span.Item1;
                    rect_ap.y = (float)vec_span.Item2;
                    rect_ap.width = (float)vec_span.Item3;
                    rect_ap.height = (float)vec_span.Item4;
                }

                return ap;
            }

            Vec4d[] buff = ArrayPool<Vec4d>.Shared.Rent(num);

            Span<Vec4d> buffSpan = buff.AsSpan(0, num);
            Converters.CopyMatToSpan<Vec4d>(this, buffSpan, num);

            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref var rect_ap = ref ap[i];
                ref readonly Vec4d vec_span = ref buffSpan[i];
                rect_ap.x = (float)vec_span.Item1;
                rect_ap.y = (float)vec_span.Item2;
                rect_ap.width = (float)vec_span.Item3;
                rect_ap.height = (float)vec_span.Item4;
            }

            ArrayPool<Vec4d>.Shared.Return(buff);

            return ap;
        }
    }
}
