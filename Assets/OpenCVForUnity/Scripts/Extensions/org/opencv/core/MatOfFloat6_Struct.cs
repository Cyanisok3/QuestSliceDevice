using System;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.CoreModule
{
    public partial class MatOfFloat6 : Mat
    {
        public MatOfFloat6(params Vec6f[] a)
            : base()
        {
            fromVec6fArray(a);
        }

        public void fromVec6fArray(params Vec6f[] a)
        {
            fromVec6fSpan(a);
        }

        public Vec6f[] toVec6fArray()
        {
            int num = (int)total();
            Vec6f[] ap = new Vec6f[num];
            if (num == 0)
            {
                return ap;
            }

            Converters.CopyMatToSpan<Vec6f>(this, ap, num);

            return ap;
        }
    }
}
