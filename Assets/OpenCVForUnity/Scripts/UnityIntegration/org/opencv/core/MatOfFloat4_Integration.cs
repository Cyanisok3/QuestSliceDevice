using System;
using OpenCVForUnity.UtilsModule;
using UnityEngine;

namespace OpenCVForUnity.CoreModule
{
    public partial class MatOfFloat4 : Mat
    {
        public MatOfFloat4(params Vector4[] a)
            : base()
        {
            fromVector4Array(a);
        }

        public MatOfFloat4(ReadOnlySpan<Vector4> a)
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

            Converters.CopySpanToMat<Vector4>(a, this, num);
        }

        public Vector4[] toVector4Array()
        {
            int num = (int)total();
            Vector4[] ap = new Vector4[num];
            if (num == 0)
            {
                return ap;
            }

            Converters.CopyMatToSpan<Vector4>(this, ap, num);

            return ap;
        }

        public Span<Vector4> AsVector4Span()
        {
            return AsSpan<Vector4>();
        }
    }
}
