using System;
using System.Buffers;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.CoreModule
{
    public partial class MatOfPoint3 : Mat
    {
        public MatOfPoint3(params (int x, int y, int z)[] a)
            : base()
        {
            fromValueTupleArray(a);
        }

        public void fromValueTupleArray(params (int x, int y, int z)[] a)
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
                    ref readonly var tuple_a = ref a[i];
                    vec_span.Item1 = tuple_a.x;
                    vec_span.Item2 = tuple_a.y;
                    vec_span.Item3 = tuple_a.z;
                }

                return;
            }

            Vec3i[] buff = ArrayPool<Vec3i>.Shared.Rent(num);

            Span<Vec3i> buffSpan = buff.AsSpan(0, num);
            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref Vec3i vec_span = ref buffSpan[i];
                ref readonly var tuple_a = ref a[i];
                vec_span.Item1 = tuple_a.x;
                vec_span.Item2 = tuple_a.y;
                vec_span.Item3 = tuple_a.z;
            }

            Converters.CopySpanToMat<Vec3i>(buffSpan, this, num);

            ArrayPool<Vec3i>.Shared.Return(buff);

        }

        public (int x, int y, int z)[] toValueTupleArrayAsInt()
        {
            int num = (int)total();
            (int x, int y, int z)[] ap = new (int x, int y, int z)[num];
            if (num == 0)
            {
                return ap;
            }

            if (isContinuous())
            {
                Span<Vec3i> span = AsSpan<Vec3i>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref var tuple_ap = ref ap[i];
                    ref readonly Vec3i vec_span = ref span[i];
                    tuple_ap.x = vec_span.Item1;
                    tuple_ap.y = vec_span.Item2;
                    tuple_ap.z = vec_span.Item3;
                }

                return ap;
            }

            Vec3i[] buff = ArrayPool<Vec3i>.Shared.Rent(num);

            Span<Vec3i> buffSpan = buff.AsSpan(0, num);
            Converters.CopyMatToSpan<Vec3i>(this, buffSpan, num);

            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref var tuple_ap = ref ap[i];
                ref readonly Vec3i vec_span = ref buffSpan[i];
                tuple_ap.x = vec_span.Item1;
                tuple_ap.y = vec_span.Item2;
                tuple_ap.z = vec_span.Item3;
            }

            ArrayPool<Vec3i>.Shared.Return(buff);

            return ap;
        }

        public MatOfPoint3(params (float x, float y, float z)[] a)
            : base()
        {
            fromValueTupleArray(a);
        }

        public void fromValueTupleArray(params (float x, float y, float z)[] a)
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
                    ref readonly var tuple_a = ref a[i];
                    vec_span.Item1 = (int)tuple_a.x;
                    vec_span.Item2 = (int)tuple_a.y;
                    vec_span.Item3 = (int)tuple_a.z;
                }

                return;
            }

            Vec3i[] buff = ArrayPool<Vec3i>.Shared.Rent(num);

            Span<Vec3i> buffSpan = buff.AsSpan(0, num);
            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref Vec3i vec_span = ref buffSpan[i];
                ref readonly var tuple_a = ref a[i];
                vec_span.Item1 = (int)tuple_a.x;
                vec_span.Item2 = (int)tuple_a.y;
                vec_span.Item3 = (int)tuple_a.z;
            }

            Converters.CopySpanToMat<Vec3i>(buffSpan, this, num);

            ArrayPool<Vec3i>.Shared.Return(buff);

        }

        public (float x, float y, float z)[] toValueTupleArrayAsFloat()
        {
            int num = (int)total();
            (float x, float y, float z)[] ap = new (float x, float y, float z)[num];
            if (num == 0)
            {
                return ap;
            }

            if (isContinuous())
            {
                Span<Vec3i> span = AsSpan<Vec3i>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref var tuple_ap = ref ap[i];
                    ref readonly Vec3i vec_span = ref span[i];
                    tuple_ap.x = (float)vec_span.Item1;
                    tuple_ap.y = (float)vec_span.Item2;
                    tuple_ap.z = (float)vec_span.Item3;
                }

                return ap;
            }

            Vec3i[] buff = ArrayPool<Vec3i>.Shared.Rent(num);

            Span<Vec3i> buffSpan = buff.AsSpan(0, num);
            Converters.CopyMatToSpan<Vec3i>(this, buffSpan, num);

            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref var tuple_ap = ref ap[i];
                ref readonly Vec3i vec_span = ref buffSpan[i];
                tuple_ap.x = (float)vec_span.Item1;
                tuple_ap.y = (float)vec_span.Item2;
                tuple_ap.z = (float)vec_span.Item3;
            }

            ArrayPool<Vec3i>.Shared.Return(buff);

            return ap;
        }

        public MatOfPoint3(params (double x, double y, double z)[] a)
            : base()
        {
            fromValueTupleArray(a);
        }

        public void fromValueTupleArray(params (double x, double y, double z)[] a)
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
                    ref readonly var tuple_a = ref a[i];
                    vec_span.Item1 = (int)tuple_a.x;
                    vec_span.Item2 = (int)tuple_a.y;
                    vec_span.Item3 = (int)tuple_a.z;
                }

                return;
            }

            Vec3i[] buff = ArrayPool<Vec3i>.Shared.Rent(num);

            Span<Vec3i> buffSpan = buff.AsSpan(0, num);
            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref Vec3i vec_span = ref buffSpan[i];
                ref readonly var tuple_a = ref a[i];
                vec_span.Item1 = (int)tuple_a.x;
                vec_span.Item2 = (int)tuple_a.y;
                vec_span.Item3 = (int)tuple_a.z;
            }

            Converters.CopySpanToMat<Vec3i>(buffSpan, this, num);

            ArrayPool<Vec3i>.Shared.Return(buff);
        }

        public (double x, double y, double z)[] toValueTupleArrayAsDouble()
        {
            int num = (int)total();
            (double x, double y, double z)[] ap = new (double x, double y, double z)[num];
            if (num == 0)
            {
                return ap;
            }

            if (isContinuous())
            {
                Span<Vec3i> span = AsSpan<Vec3i>();
                for (int i = 0; i < span.Length; i++)
                {
                    ref var tuple_ap = ref ap[i];
                    ref readonly Vec3i vec_span = ref span[i];
                    tuple_ap.x = (double)vec_span.Item1;
                    tuple_ap.y = (double)vec_span.Item2;
                    tuple_ap.z = (double)vec_span.Item3;
                }

                return ap;
            }

            Vec3i[] buff = ArrayPool<Vec3i>.Shared.Rent(num);

            Span<Vec3i> buffSpan = buff.AsSpan(0, num);
            Converters.CopyMatToSpan<Vec3i>(this, buffSpan, num);

            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref var tuple_ap = ref ap[i];
                ref readonly Vec3i vec_span = ref buffSpan[i];
                tuple_ap.x = (double)vec_span.Item1;
                tuple_ap.y = (double)vec_span.Item2;
                tuple_ap.z = (double)vec_span.Item3;
            }

            ArrayPool<Vec3i>.Shared.Return(buff);

            return ap;
        }
    }
}
