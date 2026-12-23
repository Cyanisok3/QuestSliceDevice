using OpenCVForUnity.Extensions;

namespace OpenCVForUnity.CoreModule
{

    public partial class Size
    {

        public Size(in Vec2d vals)
        {
            set(vals);
        }

        public void set(in Vec2d vals)
        {

            width = vals.Item1;
            height = vals.Item2;

        }

        public Vec2d cloneAsVec2d()
        {
            return new Vec2d(width, height);
        }

        // explicit conversion to Vec2d
        public static explicit operator Vec2d(Size size)
        {
            return new Vec2d(size.width, size.height);
        }

        public Vec2d ToVec2d() => new Vec2d(width, height);

    }
}
