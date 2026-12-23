using System;
using OpenCVForUnity.Extensions;

namespace OpenCVForUnity.CoreModule
{

    public partial class Point
    {

        public Point(in Vec2d vals)
            : this()
        {
            set(vals);
        }

        public void set(in Vec2d vals)
        {
            x = vals.Item1;
            y = vals.Item2;
        }

        public Vec2d cloneAsVec2d()
        {
            return new Vec2d(x, y);
        }

        /// <remarks>
        /// dot product
        /// </remarks>
        public double dot(in Vec2d p)
        {
            return x * p.Item1 + y * p.Item2;
        }

        /// <remarks>
        /// checks whether the point is inside the specified rectangle
        /// </remarks>
        public bool inside(in Vec4i r)
        {
            return ((Rect)r).contains(this);
        }

        // explicit conversion to Vec2d
        public static explicit operator Vec2d(Point point)
        {
            return new Vec2d(point.x, point.y);
        }

        public Vec2d ToVec2d() => new Vec2d(x, y);

    }
}
