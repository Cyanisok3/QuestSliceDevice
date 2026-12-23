using System;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.CoreModule
{
    public partial class MatOfKeyPoint : Mat
    {
        public MatOfKeyPoint(params Vec7f[] a)
           : base()
        {
            fromVec7fArray(a);
        }

        public void fromVec7fArray(params Vec7f[] a)
        {
            fromVec7fSpan(a);
        }

        public Vec7f[] toVec7fArray()
        {
            int num = (int)total();
            Vec7f[] ap = new Vec7f[num];
            if (num == 0)
            {
                return ap;
            }

            Converters.CopyMatToSpan<Vec7f>(this, ap, num);

            return ap;
        }
    }
}
