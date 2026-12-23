using OpenCVForUnity.Extensions;

namespace OpenCVForUnity.GeometryModule
{

    public partial class Moments
    {

        public Moments(in Vec10d vals)
        {
            set(vals);
        }

        public void set(in Vec10d vals)
        {

            m00 = vals.Item1;
            m10 = vals.Item2;
            m01 = vals.Item3;
            m20 = vals.Item4;
            m11 = vals.Item5;
            m02 = vals.Item6;
            m30 = vals.Item7;
            m21 = vals.Item8;
            m12 = vals.Item9;
            m03 = vals.Item10;
            completeState();

        }

        // explicit conversion to Vec10d
        public static explicit operator Vec10d(Moments moments)
        {
            return new Vec10d(moments.m00, moments.m10, moments.m01, moments.m20, moments.m11, moments.m02, moments.m30, moments.m21, moments.m12, moments.m03);
        }

        public Vec10d ToVec10d() => new Vec10d(m00, m10, m01, m20, m11, m02, m30, m21, m12, m03);

    }
}
