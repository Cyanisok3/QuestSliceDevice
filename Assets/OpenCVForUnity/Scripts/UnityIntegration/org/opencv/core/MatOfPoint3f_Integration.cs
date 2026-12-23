using System;
using System.Buffers;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;
using UnityEngine;

namespace OpenCVForUnity.CoreModule
{
    public partial class MatOfPoint3f : Mat
    {
        public MatOfPoint3f(params Vector3Int[] a)
            : base()
        {
            fromVector3IntArray(a);
        }

        public MatOfPoint3f(ReadOnlySpan<Vector3Int> a)
            : base()
        {
            fromVector3IntSpan(a);
        }

        public void fromVector3IntArray(params Vector3Int[] a)
        {
            fromVector3IntSpan(a);
        }

        public void fromVector3IntSpan(ReadOnlySpan<Vector3Int> a)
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
                    ref readonly var vector_a = ref a[i];
                    vec_span.Item1 = vector_a.x;
                    vec_span.Item2 = vector_a.y;
                    vec_span.Item3 = vector_a.z;
                }

                return;
            }

            Vec3f[] buff = ArrayPool<Vec3f>.Shared.Rent(num);

            Span<Vec3f> buffSpan = buff.AsSpan(0, num);
            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref Vec3f vec_span = ref buffSpan[i];
                ref readonly var vector_a = ref a[i];
                vec_span.Item1 = vector_a.x;
                vec_span.Item2 = vector_a.y;
                vec_span.Item3 = vector_a.z;
            }

            Converters.CopySpanToMat<Vec3f>(buffSpan, this, num);

            ArrayPool<Vec3f>.Shared.Return(buff);
        }

        public Vector3Int[] toVector3IntArray()
        {
            int num = (int)total();
            Vector3Int[] ap = new Vector3Int[num];
            if (num == 0)
            {
                return ap;
            }

            if (isContinuous())
            {
                Span<Vec3f> span = AsSpan<Vec3f>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref var vector_ap = ref ap[i];
                    ref readonly Vec3f vec_span = ref span[i];
                    vector_ap.x = (int)vec_span.Item1;
                    vector_ap.y = (int)vec_span.Item2;
                    vector_ap.z = (int)vec_span.Item3;
                }

                return ap;
            }

            Vec3f[] buff = ArrayPool<Vec3f>.Shared.Rent(num);

            Span<Vec3f> buffSpan = buff.AsSpan(0, num);
            Converters.CopyMatToSpan<Vec3f>(this, buffSpan, num);

            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref var vector_ap = ref ap[i];
                ref readonly Vec3f vec_span = ref buffSpan[i];
                vector_ap.x = (int)vec_span.Item1;
                vector_ap.y = (int)vec_span.Item2;
                vector_ap.z = (int)vec_span.Item3;
            }

            ArrayPool<Vec3f>.Shared.Return(buff);

            return ap;
        }

        public MatOfPoint3f(params Vector3[] a)
            : base()
        {
            fromVector3Array(a);
        }

        public MatOfPoint3f(ReadOnlySpan<Vector3> a)
            : base()
        {
            fromVector3Span(a);
        }

        public void fromVector3Array(params Vector3[] a)
        {
            fromVector3Span(a);
        }

        public void fromVector3Span(ReadOnlySpan<Vector3> a)
        {
            if (a == null || a.Length == 0)
            {
                return;
            }

            int num = a.Length;
            alloc(num);

            Converters.CopySpanToMat<Vector3>(a, this, num);
        }

        public Vector3[] toVector3Array()
        {
            int num = (int)total();
            Vector3[] ap = new Vector3[num];
            if (num == 0)
            {
                return ap;
            }

            Converters.CopyMatToSpan<Vector3>(this, ap, num);

            return ap;
        }

        public Span<Vector3> AsVector3Span()
        {
            return AsSpan<Vector3>();
        }
    }
}
