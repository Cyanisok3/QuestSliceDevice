using System;

namespace OpenCVForUnity.GeometryModule
{

    public partial class Moments
    {

        public Moments(in (double m00, double m10, double m01, double m20, double m11, double m02, double m30, double m21, double m12, double m03) vals)
        {
            set(vals);
        }

        public void set(in (double m00, double m10, double m01, double m20, double m11, double m02, double m30, double m21, double m12, double m03) vals)
        {

            m00 = vals.m00;
            m10 = vals.m10;
            m01 = vals.m01;
            m20 = vals.m20;
            m11 = vals.m11;
            m02 = vals.m02;
            m30 = vals.m30;
            m21 = vals.m21;
            m12 = vals.m12;
            m03 = vals.m03;
            completeState();

        }

        // explicit conversion to ValueTuple<double, double, double, double, double, double, double, double, double, double>
        public static explicit operator (double m00, double m10, double m01, double m20, double m11, double m02, double m30, double m21, double m12, double m03)(Moments moments)
        {
            return (moments.m00, moments.m10, moments.m01, moments.m20, moments.m11, moments.m02, moments.m30, moments.m21, moments.m12, moments.m03);
        }

        // explicit conversion from ValueTuple<double, double, double, double, double, double, double, double, double, double>
        public static explicit operator Moments(in (double m00, double m10, double m01, double m20, double m11, double m02, double m30, double m21, double m12, double m03) valueTuple)
        {
            return new Moments(valueTuple);
        }

        public (double m00, double m10, double m01, double m20, double m11, double m02, double m30, double m21, double m12, double m03) ToValueTuple() => (m00, m10, m01, m20, m11, m02, m30, m21, m12, m03);

    }
}
