using System;
using OpenCVForUnity.Extensions;

namespace OpenCVForUnity.CoreModule
{

    public partial class Rect
    {

        /// <remarks>
        /// checks whether the rectangle contains the point
        /// </remarks>
        public bool contains(int x, int y)
        {
            return this.x <= x && x < this.x + width && this.y <= y && y < this.y + height;
        }

        #region Added methods

        /// <remarks>
        /// checks whether the rectangle contains the point
        /// </remarks>
        public bool contains(Rect rect)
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
        public void inflate(int width, int height)
        {
            x -= width;
            y -= height;
            this.width += (2 * width);
            this.height += (2 * height);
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
        public void inflate(Size size)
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

        public static Rect inflate(Rect rect, int x, int y)
        {
            rect.inflate(x, y);
            return rect;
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
        public static Rect intersect(Rect a, Rect b)
        {
            int x1 = Math.Max(a.x, b.x);
            int x2 = Math.Min(a.x + a.width, b.x + b.width);
            int y1 = Math.Max(a.y, b.y);
            int y2 = Math.Min(a.y + a.height, b.y + b.height);

            if (x2 >= x1 && y2 >= y1)
            {
                return new Rect(x1, y1, x2 - x1, y2 - y1);
            }

            return new Rect();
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
        public Rect intersect(Rect rect)
        {
            return intersect(this, rect);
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
        public bool intersectsWith(Rect rect)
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
        public Rect union(Rect rect)
        {
            return union(this, rect);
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

        public static Rect union(Rect a, Rect b)
        {
            int x1 = Math.Min(a.x, b.x);
            int x2 = Math.Max(a.x + a.width, b.x + b.width);
            int y1 = Math.Min(a.y, b.y);
            int y2 = Math.Max(a.y + a.height, b.y + b.height);

            return new Rect(x1, y1, x2 - x1, y2 - y1);
        }

        #endregion

        #region Operators

        #region Binary

        // (here R stand for a rect ( Rect ), p for a point ( Point ), S for a size ( Size ).)

        // R + p, R + S
        public static Rect operator +(Rect a, Point b)
        {
            return new Rect(a.x + (int)b.x, a.y + (int)b.y, a.width, a.height);
        }

        public static Rect operator +(Rect a, Size b)
        {
            return new Rect(a.x, a.y, a.width + (int)b.width, a.height + (int)b.height);
        }

        // R - p, R - S
        public static Rect operator -(Rect a, Point b)
        {
            return new Rect(a.x - (int)b.x, a.y - (int)b.y, a.width, a.height);
        }

        public static Rect operator -(Rect a, Size b)
        {
            return new Rect(a.x, a.y, a.width - (int)b.width, a.height - (int)b.height);
        }

        // R & R
        public static Rect operator &(Rect a, Rect b)
        {
            return intersect(a, b);
        }

        // R | R
        public static Rect operator |(Rect a, Rect b)
        {
            return union(a, b);
        }

        #endregion

        #region Comparison

        public bool Equals(Rect a)
        {
            // If both are same instance, return true.
            if (System.Object.ReferenceEquals(this, a))
            {
                return true;
            }

            // If object is null, return false.
            if ((object)a == null)
            {
                return false;
            }

            // Return true if the fields match:
            return x == a.x && y == a.y && width == a.width && height == a.height;
        }

        // R == R
        public static bool operator ==(Rect a, Rect b)
        {
            // If both are null, or both are same instance, return true.
            if (System.Object.ReferenceEquals(a, b))
            {
                return true;
            }

            // If one is null, but not both, return false.
            if (((object)a == null) || ((object)b == null))
            {
                return false;
            }

            // Return true if the fields match:
            return a.x == b.x && a.y == b.y && a.width == b.width && a.height == b.height;
        }

        // R != R
        public static bool operator !=(Rect a, Rect b)
        {
            return !(a == b);
        }

        #endregion

        #endregion

    }
}
