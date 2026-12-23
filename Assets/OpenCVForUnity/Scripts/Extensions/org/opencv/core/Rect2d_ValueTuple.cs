using System;
using OpenCVForUnity.Extensions;

namespace OpenCVForUnity.CoreModule
{

    public partial class Rect2d
    {

        public Rect2d(in (double x, double y, double width, double height) vals)
            : this()
        {
            set(vals);
        }

        public void set(in (double x, double y, double width, double height) vals)
        {
            x = vals.x;
            y = vals.y;
            width = vals.width;
            height = vals.height;
        }

        public (double x, double y, double width, double height) cloneAsValueTuple()
        {
            return (x, y, width, height);
        }

        /// <remarks>
        /// the top-left corner
        /// </remarks>
        public (double x, double y) tlAsValueTuple()
        {
            return (x, y);
        }

        /// <remarks>
        /// the bottom-right corner
        /// </remarks>
        public (double x, double y) brAsValueTuple()
        {
            return (x + width, y + height);
        }

        /// <remarks>
        /// size (width, height) of the rectangle
        /// </remarks>
        public (double width, double height) sizeAsValueTuple()
        {
            return (width, height);
        }

        /// <remarks>
        /// checks whether the rectangle contains the point
        /// </remarks>
        public bool contains(in (double x, double y) p)
        {
            return x <= p.x && p.x < x + width && y <= p.y && p.y < y + height;
        }

        // explicit conversion to ValueTuple<double, double, double, double>
        public static explicit operator (double x, double y, double width, double height)(Rect2d rect)
        {
            return (rect.x, rect.y, rect.width, rect.height);
        }

        // explicit conversion from ValueTuple<double, double, double, double>
        public static explicit operator Rect2d(in (double x, double y, double width, double height) valueTuple)
        {
            return new Rect2d(valueTuple);
        }

        public (double x, double y, double width, double height) ToValueTuple() => (x, y, width, height);

        #region Added methods

        /// <remarks>
        /// checks whether the rectangle contains the point
        /// </remarks>
        public bool contains(in (double x, double y, double width, double height) rect)
        {
            return x <= rect.x &&
            (rect.x + rect.width) <= (x + width) &&
            y <= rect.y &&
            (rect.y + rect.height) <= (y + height);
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
        public void inflate(in (double width, double height) size)
        {
            inflate((int)size.width, (int)size.height);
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
        public static (double x, double y, double width, double height) inflateAsValueTuple(in (double x, double y, double width, double height) rect, double x, double y)
        {
            Rect2d tmpRect = (Rect2d)rect;
            tmpRect.inflate(x, y);
            return ((double x, double y, double width, double height))tmpRect;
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
        public static (double x, double y, double width, double height) intersectAsValueTuple(in (double x, double y, double width, double height) a, in (double x, double y, double width, double height) b)
        {
            double x1 = Math.Max(a.x, b.x);
            double x2 = Math.Min(a.x + a.width, b.x + b.width);
            double y1 = Math.Max(a.y, b.y);
            double y2 = Math.Min(a.y + a.height, b.y + b.height);

            if (x2 >= x1 && y2 >= y1)
            {
                return (x1, y1, x2 - x1, y2 - y1);
            }

            return (0, 0, 0, 0);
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
        public (double x, double y, double width, double height) intersectAsValueTuple(in (double x, double y, double width, double height) rect)
        {
            return intersectAsValueTuple(((double x, double y, double width, double height))this, rect);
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
        public bool intersectsWith(in (double x, double y, double width, double height) rect)
        {
            return (
                (x < rect.x + rect.width) &&
                (x + width > rect.x) &&
                (y < rect.y + rect.height) &&
                (y + height > rect.y)
            );
        }

        /// <summary>
        /// Returns a new rectangle that represents the union of the current rectangle and the specified rectangle.
        /// </summary>
        /// <param name="rect">
        /// The rectangle to combine with the current rectangle.
        /// </param>
        /// <returns>
        /// A new <see cref="Rect2d"/> that represents the smallest rectangle that can contain both the current rectangle and the specified rectangle.
        /// </returns>
        public (double x, double y, double width, double height) union(in (double x, double y, double width, double height) rect)
        {
            return unionAsValueTuple(((double x, double y, double width, double height))this, rect);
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
        /// A new <see cref="Rect2d"/> that represents the smallest rectangle that can contain both <paramref name="a"/> and <paramref name="b"/>.
        /// </returns>
        public static (double x, double y, double width, double height) unionAsValueTuple(in (double x, double y, double width, double height) a, in (double x, double y, double width, double height) b)
        {
            double x1 = Math.Min(a.x, b.x);
            double x2 = Math.Max(a.x + a.width, b.x + b.width);
            double y1 = Math.Min(a.y, b.y);
            double y2 = Math.Max(a.y + a.height, b.y + b.height);

            return (x1, y1, x2 - x1, y2 - y1);
        }

        #endregion

    }
}
