using System;
using OpenCVForUnity.Extensions;

namespace OpenCVForUnity.CoreModule
{

    public partial class Rect
    {

        public Rect(in (int x, int y, int width, int height) vals)
            : this()
        {
            set(vals);
        }

        public void set(in (int x, int y, int width, int height) vals)
        {
            x = vals.x;
            y = vals.y;
            width = vals.width;
            height = vals.height;
        }

        public (int x, int y, int width, int height) cloneAsValueTuple()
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

        // explicit conversion to ValueTuple<int, int, int, int>
        public static explicit operator (int x, int y, int width, int height)(Rect rect)
        {
            return (rect.x, rect.y, rect.width, rect.height);
        }

        // explicit conversion from ValueTuple<int, int, int, int>
        public static explicit operator Rect(in (int x, int y, int width, int height) valueTuple)
        {
            return new Rect(valueTuple);
        }

        public (int x, int y, int width, int height) ToValueTuple() => (x, y, width, height);

        #region Added methods

        /// <remarks>
        /// checks whether the rectangle contains the point
        /// </remarks>
        public bool contains(in (int x, int y, int width, int height) rect)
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

        public static (int x, int y, int width, int height) inflateAsValueTuple(in (int x, int y, int width, int height) rect, int x, int y)
        {
            Rect tmpRect = (Rect)rect;
            tmpRect.inflate(x, y);
            return ((int x, int y, int width, int height))tmpRect;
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
        public static (int x, int y, int width, int height) intersectAsValueTuple(in (int x, int y, int width, int height) a, in (int x, int y, int width, int height) b)
        {
            int x1 = Math.Max(a.x, b.x);
            int x2 = Math.Min(a.x + a.width, b.x + b.width);
            int y1 = Math.Max(a.y, b.y);
            int y2 = Math.Min(a.y + a.height, b.y + b.height);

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
        public (int x, int y, int width, int height) intersectAsValueTuple(in (int x, int y, int width, int height) rect)
        {
            return intersectAsValueTuple(((int x, int y, int width, int height))this, rect);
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
        public bool intersectsWith(in (int x, int y, int width, int height) rect)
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
        /// A new <see cref="Rect"/> that represents the smallest rectangle that can contain both the current rectangle and the specified rectangle.
        /// </returns>
        public (int x, int y, int width, int height) union(in (int x, int y, int width, int height) rect)
        {
            return union(((int x, int y, int width, int height))this, rect);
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

        public static (int x, int y, int width, int height) union(in (int x, int y, int width, int height) a, in (int x, int y, int width, int height) b)
        {
            int x1 = Math.Min(a.x, b.x);
            int x2 = Math.Max(a.x + a.width, b.x + b.width);
            int y1 = Math.Min(a.y, b.y);
            int y2 = Math.Max(a.y + a.height, b.y + b.height);

            return (x1, y1, x2 - x1, y2 - y1);
        }

        #endregion

    }
}
