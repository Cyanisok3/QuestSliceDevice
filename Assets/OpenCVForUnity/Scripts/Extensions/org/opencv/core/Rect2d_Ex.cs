using System;
using OpenCVForUnity.Extensions;

namespace OpenCVForUnity.CoreModule
{

    public partial class Rect2d
    {

        /// <remarks>
        /// checks whether the rectangle contains the point
        /// </remarks>
        public bool contains(double x, double y)
        {
            return this.x <= x && x < this.x + width && this.y <= y && y < this.y + height;
        }

        #region Added methods

        /// <remarks>
        /// checks whether the rectangle contains the point
        /// </remarks>
        public bool contains(Rect2d rect)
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
        public void inflate(double width, double height)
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
            inflate(size.width, size.height);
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
        public static Rect2d inflate(Rect2d rect, double x, double y)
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
        public static Rect2d intersect(Rect2d a, Rect2d b)
        {
            double x1 = Math.Max(a.x, b.x);
            double x2 = Math.Min(a.x + a.width, b.x + b.width);
            double y1 = Math.Max(a.y, b.y);
            double y2 = Math.Min(a.y + a.height, b.y + b.height);

            if (x2 >= x1 && y2 >= y1)
            {
                return new Rect2d(x1, y1, x2 - x1, y2 - y1);
            }

            return new Rect2d();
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
        public Rect2d intersect(Rect2d rect)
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
        public bool intersectsWith(Rect2d rect)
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
        public Rect2d union(Rect2d rect)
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
        /// A new <see cref="Rect2d"/> that represents the smallest rectangle that can contain both <paramref name="a"/> and <paramref name="b"/>.
        /// </returns>
        public static Rect2d union(Rect2d a, Rect2d b)
        {
            double x1 = Math.Min(a.x, b.x);
            double x2 = Math.Max(a.x + a.width, b.x + b.width);
            double y1 = Math.Min(a.y, b.y);
            double y2 = Math.Max(a.y + a.height, b.y + b.height);

            return new Rect2d(x1, y1, x2 - x1, y2 - y1);
        }

        #endregion

        #region Operators

        #region Binary

        // (here R stand for a rect ( Rect2d ), p for a point ( Point ), S for a size ( Size ).)

        // R + p, R + S
        public static Rect2d operator +(Rect2d a, Point b)
        {
            return new Rect2d(a.x + b.x, a.y + b.y, a.width, a.height);
        }

        public static Rect2d operator +(Rect2d a, Size b)
        {
            return new Rect2d(a.x, a.y, a.width + b.width, a.height + b.height);
        }

        // R - p, R - S
        public static Rect2d operator -(Rect2d a, Point b)
        {
            return new Rect2d(a.x - b.x, a.y - b.y, a.width, a.height);
        }

        public static Rect2d operator -(Rect2d a, Size b)
        {
            return new Rect2d(a.x, a.y, a.width - b.width, a.height - b.height);
        }

        // R & R
        public static Rect2d operator &(Rect2d a, Rect2d b)
        {
            return intersect(a, b);
        }

        // R | R
        public static Rect2d operator |(Rect2d a, Rect2d b)
        {
            return union(a, b);
        }

        #endregion

        #region Comparison

        public bool Equals(Rect2d a)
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
        public static bool operator ==(Rect2d a, Rect2d b)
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
        public static bool operator !=(Rect2d a, Rect2d b)
        {
            return !(a == b);
        }

        #endregion

        #endregion

    }
}
