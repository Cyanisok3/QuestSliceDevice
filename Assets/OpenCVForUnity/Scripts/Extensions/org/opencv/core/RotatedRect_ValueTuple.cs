using System;
using OpenCVForUnity.Extensions;

namespace OpenCVForUnity.CoreModule
{

    public partial class RotatedRect
    {

        /// <summary>
        /// full constructor
        /// </summary>
        /// <param name="c">
        /// The rectangle mass center.
        /// </param>
        /// <param name="s">
        /// Width and height of the rectangle.
        /// </param>
        /// <param name="a">
        /// The rotation angle in a clockwise direction. When the angle is 0, 90, 180, 270 etc.,
        /// the rectangle becomes an up-right rectangle.
        /// </param>
        public RotatedRect(in (double x, double y, double width, double height, double angle) vals)
            : this()
        {

            set(vals);
        }

        public void set(in (double x, double y, double width, double height, double angle) vals)
        {

            center.x = vals.x;
            center.y = vals.y;
            size.width = vals.width;
            size.height = vals.height;
            angle = vals.angle;

        }

        /// <remarks>
        /// returns the minimal up-right integer rectangle containing the rotated rectangle
        /// </remarks>
        public (int x, int y, int width, int height) boundingRectAsValueTuple()
        {
            (double x, double y)[] pt = new (double x, double y)[4];
            points(ref pt);
            (int x, int y, int width, int height) r = ((int)Math.Floor(Math.Min(Math.Min(Math.Min(pt[0].x, pt[1].x), pt[2].x), pt[3].x)),//TODO:@check
                         (int)Math.Floor(Math.Min(Math.Min(Math.Min(pt[0].y, pt[1].y), pt[2].y), pt[3].y)),
                         (int)Math.Ceiling(Math.Max(Math.Max(Math.Max(pt[0].x, pt[1].x), pt[2].x), pt[3].x)),
                         (int)Math.Ceiling(Math.Max(Math.Max(Math.Max(pt[0].y, pt[1].y), pt[2].y), pt[3].y)));
            r.width -= r.x - 1;
            r.height -= r.y - 1;
            return r;
        }

        public (double x, double y, double width, double height, double angle) cloneAsValueTuple()
        {
            return (center.x, center.y, size.width, size.height, angle);
        }

        // explicit conversion to ValueTuple<double, double, double, double, double>
        public static explicit operator (double x, double y, double width, double height, double angle)(RotatedRect rotatedRect)
        {
            return (rotatedRect.center.x, rotatedRect.center.y, rotatedRect.size.width, rotatedRect.size.height, rotatedRect.angle);
        }

        // explicit conversion from ValueTuple<double, double, double, double, double>
        public static explicit operator RotatedRect(in (double x, double y, double width, double height, double angle) valueTuple)
        {
            return new RotatedRect((valueTuple.x, valueTuple.y, valueTuple.width, valueTuple.height, valueTuple.angle));
        }

        public (double x, double y, double width, double height, double angle) ToValueTuple() => (center.x, center.y, size.width, size.height, angle);

    }
}
