using System;
using OpenCVForUnity.Extensions;

namespace OpenCVForUnity.CoreModule
{

    public partial class Rect
    {

        public Rect(in Vec4i vals)
            : this()
        {
            set(vals);
        }

        public void set(in Vec4i vals)
        {
            x = vals.Item1;
            y = vals.Item2;
            width = vals.Item3;
            height = vals.Item4;
        }

        public Vec4i cloneAsVec4i()
        {
            return new Vec4i(x, y, width, height);
        }

        /// <remarks>
        /// the top-left corner
        /// </remarks>
        public Vec2d tlAsVec2d()
        {
            return new Vec2d(x, y);
        }

        /// <remarks>
        /// the bottom-right corner
        /// </remarks>
        public Vec2d brAsVec2d()
        {
            return new Vec2d(x + width, y + height);
        }

        /// <remarks>
        /// size (width, height) of the rectangle
        /// </remarks>
        public Vec2d sizeAsVec2d()
        {
            return new Vec2d(width, height);
        }

        /// <remarks>
        /// checks whether the rectangle contains the point
        /// </remarks>
        public bool contains(in Vec2d p)
        {
            return x <= p.Item1 && p.Item1 < x + width && y <= p.Item2 && p.Item2 < y + height;
        }

        // explicit conversion to Vec4i
        public static explicit operator Vec4i(Rect rect)
        {
            return new Vec4i(rect.x, rect.y, rect.width, rect.height);
        }

        public Vec4i ToVec4i() => new Vec4i(x, y, width, height);

        #region Added methods

        /// <remarks>
        /// checks whether the rectangle contains the point
        /// </remarks>
        public bool contains(in Vec4i rect)
        {
            return x <= rect.Item1 &&
            (rect.Item1 + rect.Item3) <= (x + width) &&
            y <= rect.Item2 &&
            (rect.Item2 + rect.Item4) <= (y + height);
        }

        /// <summary>
        /// Expands the rectangle by decreasing its position and increasing its size by the specified width and height.
        /// </summary>
        /// <param name="width">
        /// The amount to decrease the x-coordinate and increase the width.
        /// </param>
        /// <param name="height">
        /// The amount to decrease the y-coordinate and increase the height.
        /// </param>
        public void inflate(in Vec2d size)
        {
            inflate((int)size.Item1, (int)size.Item2);
        }

        /// <summary>
        /// Expands the specified rectangle by decreasing its position and increasing its size by the specified amounts.
        /// </summary>
        /// <param name="rect">
        /// The rectangle to be expanded.
        /// </param>
        /// <param name="x">
        /// The amount to decrease the x-coordinate and increase the width.
        /// </param>
        /// <param name="y">
        /// The amount to decrease the y-coordinate and increase the height.
        /// </param>
        /// <returns>
        /// The expanded rectangle.
        /// </returns>

        public static Vec4i inflateAsVec4i(in Vec4i rect, int x, int y)
        {
            Rect tmpRect = (Rect)rect;
            tmpRect.inflate(x, y);
            return (Vec4i)tmpRect;
        }

        /// <summary>
        /// Computes the intersection of two rectangles.
        /// </summary>
        /// <param name="a">
        /// The first rectangle.
        /// </param>
        /// <param name="b">
        /// The second rectangle.
        /// </param>
        /// <returns>
        /// A rectangle representing the overlapping area of the two rectangles. 
        /// If the rectangles do not overlap, an empty rectangle is returned.
        /// </returns>
        public static Vec4i intersectAsVec4i(in Vec4i a, in Vec4i b)
        {
            int x1 = Math.Max(a.Item1, b.Item1);
            int x2 = Math.Min(a.Item1 + a.Item3, b.Item1 + b.Item3);
            int y1 = Math.Max(a.Item1, b.Item2);
            int y2 = Math.Min(a.Item2 + a.Item4, b.Item2 + b.Item4);

            if (x2 >= x1 && y2 >= y1)
            {
                return new Vec4i(x1, y1, x2 - x1, y2 - y1);
            }

            return new Vec4i();
        }

        /// <summary>
        /// Computes the intersection of the current rectangle with the specified rectangle.
        /// </summary>
        /// <param name="rect">
        /// The rectangle to intersect with the current rectangle.
        /// </param>
        /// <returns>
        /// A rectangle representing the overlapping area of the two rectangles. 
        /// If the rectangles do not overlap, an empty rectangle is returned.
        /// </returns>
        public Vec4i intersectAsVec4i(in Vec4i rect)
        {
            return intersectAsVec4i((Vec4i)this, rect);
        }

        /// <summary>
        /// Determines whether the current rectangle intersects with the specified rectangle.
        /// </summary>
        /// <param name="rect">
        /// The rectangle to check for intersection with the current rectangle.
        /// </param>
        /// <returns>
        /// <c>true</c> if the rectangles intersect; otherwise, <c>false</c>.
        /// </returns>
        public bool intersectsWith(in Vec4i rect)
        {
            return (
                (x < rect.Item1 + rect.Item3) &&
                (x + width > rect.Item1) &&
                (y < rect.Item2 + rect.Item4) &&
                (y + height > rect.Item2)
            );
        }

        /// <summary>
        /// Returns a new rectangle that represents the union of the current rectangle and the specified rectangle.
        /// </summary>
        /// <param name="rect">
        /// The rectangle to combine with the current rectangle.
        /// </param>
        /// <returns>
        /// A new <see cref="Rect"/> that represents the smallest rectangle that can contain both the current rectangle and the specified rectangle.
        /// </returns>
        public Vec4i unionAsVec4i(in Vec4i rect)
        {
            return unionAsVec4i((Vec4i)this, rect);
        }

        /// <summary>
        /// Returns a new rectangle that represents the union of two specified rectangles.
        /// </summary>
        /// <param name="a">
        /// The first rectangle to union.
        /// </param>
        /// <param name="b">
        /// The second rectangle to union.
        /// </param>
        /// <returns>
        /// A new <see cref="Rect"/> that represents the smallest rectangle that can contain both <paramref name="a"/> and <paramref name="b"/>.
        /// </returns>

        public static Vec4i unionAsVec4i(in Vec4i a, in Vec4i b)
        {
            int x1 = Math.Min(a.Item1, b.Item1);
            int x2 = Math.Max(a.Item1 + a.Item3, b.Item1 + b.Item3);
            int y1 = Math.Min(a.Item2, b.Item2);
            int y2 = Math.Max(a.Item2 + a.Item4, b.Item2 + b.Item4);

            return new Vec4i(x1, y1, x2 - x1, y2 - y1);
        }

        #endregion

    }
}
