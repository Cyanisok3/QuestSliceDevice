using System;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.CoreModule
{
    public partial class MatOfInt4 : Mat
    {
        public MatOfInt4(params Vec4i[] a)
            : base()
        {
            fromVec4iArray(a);
        }

        public void fromVec4iArray(params Vec4i[] a)
        {
            fromVec4iSpan(a);
        }

        public Vec4i[] toVec4iArray()
        {
            int num = (int)total();
            Vec4i[] ap = new Vec4i[num];
            if (num == 0)
            {
                return ap;
            }

            Converters.CopyMatToSpan<Vec4i>(this, ap, num);

            return ap;
        }
    }
}
