using System;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.CoreModule
{
    public partial class MatOfFloat4 : Mat
    {
        public MatOfFloat4(params Vec4f[] a)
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

            Converters.CopyMatToSpan<Vec4f>(this, ap, num);

            return ap;
        }
    }
}
