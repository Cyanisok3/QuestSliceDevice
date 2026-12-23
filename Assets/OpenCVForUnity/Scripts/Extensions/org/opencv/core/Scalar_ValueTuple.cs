using System;
using System.Linq;
using OpenCVForUnity.Extensions;

namespace OpenCVForUnity.CoreModule
{

    public partial class Scalar
    {

        public Scalar(in (double v0, double v1, double v2, double v3) vals)
        {
            val = new double[] { vals.v0, vals.v1, vals.v2, vals.v3 };
        }

        public void set(in (double v0, double v1, double v2, double v3) vals)
        {
            val[0] = vals.v0;
            val[1] = vals.v1;
            val[2] = vals.v2;
            val[3] = vals.v3;
        }

        /// <remarks>
        /// returns a scalar with all elements set to v0
        /// </remarks>
        public static (double v0, double v1, double v2, double v3) allAsValueTuple(double v)
        {
            return (v, v, v, v);
        }

        public (double v0, double v1, double v2, double v3) cloneAsValueTuple()
        {
            return (val[0], val[1], val[2], val[3]);
        }

        /// <remarks>
        /// per-element product
        /// </remarks>
        public (double v0, double v1, double v2, double v3) mulAsValueTuple(in (double v0, double v1, double v2, double v3) it, double scale)
        {
            return (val[0] * it.v0 * scale, val[1] * it.v1 * scale,
                val[2] * it.v2 * scale, val[3] * it.v3 * scale);
        }

        /// <remarks>
        /// per-element product
        /// </remarks>
        public (double v0, double v1, double v2, double v3) mulAsValueTuple(in (double v0, double v1, double v2, double v3) it)
        {
            return mulAsValueTuple(it, 1);
        }

        /// <remarks>
        /// returns (v0, -v1, -v2, -v3)
        /// </remarks>
        public (double v0, double v1, double v2, double v3) conjAsValueTuple()
        {
            return (val[0], -val[1], -val[2], -val[3]);
        }

        // explicit conversion to ValueTuple<double, double, double, double>
        public static explicit operator (double v0, double v1, double v2, double v3)(Scalar scalar)
        {
            return (scalar.val[0], scalar.val[1], scalar.val[2], scalar.val[3]);
        }

        // explicit conversion from ValueTuple<double, double, double, double>
        public static explicit operator Scalar(in (double v0, double v1, double v2, double v3) valueTuple)
        {
            return new Scalar(valueTuple);
        }

        public (double v0, double v1, double v2, double v3) ToValueTuple() => (val[0], val[1], val[2], val[3]);

    }
}
