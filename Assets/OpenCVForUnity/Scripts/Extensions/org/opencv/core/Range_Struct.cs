using System;
using OpenCVForUnity.Extensions;

namespace OpenCVForUnity.CoreModule
{

    public partial class Range
    {

        public Range(in Vec2i vals)
        {
            set(vals);
        }

        public void set(in Vec2i vals)
        {
            start = vals.Item1;
            end = vals.Item2;
        }

        public static Vec2i allAsVec2i()
        {
            return new Vec2i(int.MinValue, int.MaxValue);

        }

        public Vec2i intersectionAsVec2i(in Vec2i r1)
        {
            Vec2i r = new Vec2i(Math.Max(r1.Item1, start), Math.Min(r1.Item2, end));
            r.Item2 = Math.Max(r.Item2, r.Item1);
            return r;
        }

        public Vec2i shiftAsVec2i(int delta)
        {
            return new Vec2i(start + delta, end + delta);
        }

        public Vec2i cloneAsVec2i()
        {
            return new Vec2i(start, end);
        }

        // explicit conversion to Vec2i
        public static explicit operator Vec2i(Range range)
        {
            return new Vec2i(range.start, range.end);
        }

        public Vec2i ToVec2i() => new Vec2i(start, end);

    }
}
