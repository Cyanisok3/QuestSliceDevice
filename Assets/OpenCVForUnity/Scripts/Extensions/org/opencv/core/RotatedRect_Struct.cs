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
        public RotatedRect(in Vec5d vals)
            : this()
        {

            set(vals);
        }

        public void set(in Vec5d vals)
        {

            center.x = vals.Item1;
            center.y = vals.Item2;
            size.width = vals.Item3;
            size.height = vals.Item4;
            angle = vals.Item5;

        }

        /// <summary>
        /// returns 4 vertices of the rotated rectangle
        /// </summary>
        /// <param name="pt">
        /// The points array for storing rectangle vertices. The order is _bottomLeft_, _topLeft_, topRight, bottomRight.
        /// </param>
        /// <remarks>
        /// _Bottom_, _Top_, _Left_ and _Right_ sides refer to the original rectangle (angle is 0),
        /// so after 180 degree rotation _bottomLeft_ point will be located at the top right corner of the
        /// rectangle.
        /// </remarks>
        public void points(ref Vec2d[] pt)
        {
            double _angle = angle * Math.PI / 180.0;
            double b = (double)Math.Cos(_angle) * 0.5f;
            double a = (double)Math.Sin(_angle) * 0.5f;

            pt[0] = new Vec2d(
                center.x - a * size.height - b * size.width,
                center.y + b * size.height - a * size.width);

            pt[1] = new Vec2d(
                center.x + a * size.height - b * size.width,
                center.y - b * size.height - a * size.width);

            pt[2] = new Vec2d(
                2 * center.x - pt[0].Item1,
                2 * center.y - pt[0].Item2);

            pt[3] = new Vec2d(
                2 * center.x - pt[1].Item1,
                2 * center.y - pt[1].Item2);
        }

        /// <remarks>
        /// returns the minimal up-right integer rectangle containing the rotated rectangle
        /// </remarks>
        public Vec4i boundingRectAsVec4i()
        {
            Vec2d[] pt = new Vec2d[4];
            points(ref pt);
            Vec4i r = new Vec4i((int)Math.Floor(Math.Min(Math.Min(Math.Min(pt[0].Item1, pt[1].Item1), pt[2].Item1), pt[3].Item1)),//TODO:@check
                         (int)Math.Floor(Math.Min(Math.Min(Math.Min(pt[0].Item2, pt[1].Item2), pt[2].Item2), pt[3].Item2)),
                         (int)Math.Ceiling(Math.Max(Math.Max(Math.Max(pt[0].Item1, pt[1].Item1), pt[2].Item1), pt[3].Item1)),
                         (int)Math.Ceiling(Math.Max(Math.Max(Math.Max(pt[0].Item2, pt[1].Item2), pt[2].Item2), pt[3].Item2)));
            r.Item3 -= r.Item1 - 1;
            r.Item4 -= r.Item2 - 1;
            return r;
        }

        public Vec5d cloneAsVec5d()
        {
            return new Vec5d(center.x, center.y, size.width, size.height, angle);
        }

        // explicit conversion to Vec5d
        public static explicit operator Vec5d(RotatedRect rotatedRect)
        {
            return new Vec5d(rotatedRect.center.x, rotatedRect.center.y, rotatedRect.size.width, rotatedRect.size.height, rotatedRect.angle);
        }

        public Vec5d ToVec5d() => new Vec5d(center.x, center.y, size.width, size.height, angle);

    }
}
