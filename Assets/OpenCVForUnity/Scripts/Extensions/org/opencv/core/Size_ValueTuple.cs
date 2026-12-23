using OpenCVForUnity.Extensions;

namespace OpenCVForUnity.CoreModule
{

    public partial class Size
    {

        public Size(in (double width, double height) vals)
        {
            set(vals);
        }

        public void set(in (double width, double height) vals)
        {

            width = vals.width;
            height = vals.height;

        }

        public (double width, double height) cloneAsValueTuple()
        {
            return (width, height);
        }

        // explicit conversion to ValueTuple<double, double>
        public static explicit operator (double width, double height)(Size size)
        {
            return (size.width, size.height);
        }

        // explicit conversion from ValueTuple<double, double>
        public static explicit operator Size(in (double width, double height) valueTuple)
        {
            return new Size(valueTuple);
        }

        public (double width, double height) ToValueTuple() => (width, height);

    }
}
