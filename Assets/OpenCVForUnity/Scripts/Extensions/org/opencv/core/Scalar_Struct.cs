using System;
using System.Linq;
using OpenCVForUnity.Extensions;

namespace OpenCVForUnity.CoreModule
{

    public partial class Scalar
    {

        public Scalar(in Vec4d vals)
        {
            val = new double[] { vals.Item1, vals.Item2, vals.Item3, vals.Item4 };
        }

        public void set(in Vec4d vals)
        {
            val[0] = vals.Item1;
            val[1] = vals.Item2;
            val[2] = vals.Item3;
            val[3] = vals.Item4;
        }

        /// <remarks>
        /// returns a scalar with all elements set to v0
        /// </remarks>
        public static Vec4d allAsVec4d(double v)
        {
            return new Vec4d(v, v, v, v);
        }

        public Vec4d cloneAsVec4d()
        {
            return new Vec4d(val[0], val[1], val[2], val[3]);
        }

        /// <remarks>
        /// per-element product
        /// </remarks>
        public Vec4d mulAsVec4d(in Vec4d it, double scale)
        {
            return new Vec4d(val[0] * it.Item1 * scale, val[1] * it.Item2 * scale,
                val[2] * it.Item3 * scale, val[3] * it.Item4 * scale);
        }

        /// <remarks>
        /// per-element product
        /// </remarks>
        public Vec4d mulAsVec4d(Vec4d it)
        {
            return mulAsVec4d(it, 1);
        }

        /// <remarks>
        /// returns (v0, -v1, -v2, -v3)
        /// </remarks>
        public Vec4d conjAsVec4d()
        {
            return new Vec4d(val[0], -val[1], -val[2], -val[3]);
        }

        // explicit conversion to Vec4d
        public static explicit operator Vec4d(Scalar scalar)
        {
            return new Vec4d(scalar.val[0], scalar.val[1], scalar.val[2], scalar.val[3]);
        }

        public Vec4d ToVec4d() => new Vec4d(val[0], val[1], val[2], val[3]);

    }
}
