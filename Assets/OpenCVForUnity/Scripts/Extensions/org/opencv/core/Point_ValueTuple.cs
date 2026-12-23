using System;
using OpenCVForUnity.Extensions;

namespace OpenCVForUnity.CoreModule
{

    public partial class Point
    {

        public Point(in (double x, double y) vals)
            : this()
        {
            set(vals);
        }

        public void set(in (double x, double y) vals)
        {
            x = vals.x;
            y = vals.y;
        }

        public (double x, double y) cloneAsValueTuple()
        {
            return (x, y);
        }

        /// <remarks>
        /// dot product
        /// </remarks>
        public double dot(in (double x, double y) p)
        {
            return x * p.x + y * p.y;
        }

        /// <remarks>
        /// checks whether the point is inside the specified rectangle
        /// </remarks>
        public bool inside(in (int x, int y, int width, int height) r)
        {
            return ((Rect)r).contains(this);
        }

        // explicit conversion to ValueTuple<double, double>
        public static explicit operator (double x, double y)(Point point)
        {
            return (point.x, point.y);
        }

        // explicit conversion from ValueTuple<double, double>
        public static explicit operator Point(in (double x, double y) valueTuple)
        {
            return new Point(valueTuple);
        }

        public (double x, double y) ToValueTuple() => (x, y);

    }
}
