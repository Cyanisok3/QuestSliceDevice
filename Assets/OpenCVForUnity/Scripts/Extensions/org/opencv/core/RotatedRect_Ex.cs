using System;
using OpenCVForUnity.Extensions;

namespace OpenCVForUnity.CoreModule
{

    public partial class RotatedRect
    {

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
        public void points(ref (double x, double y)[] pt)
        {
            double _angle = angle * Math.PI / 180.0;
            double b = (double)Math.Cos(_angle) * 0.5f;
            double a = (double)Math.Sin(_angle) * 0.5f;

            pt[0] = (
                center.x - a * size.height - b * size.width,
                center.y + b * size.height - a * size.width);

            pt[1] = (
                center.x + a * size.height - b * size.width,
                center.y - b * size.height - a * size.width);

            pt[2] = (
                2 * center.x - pt[0].x,
                2 * center.y - pt[0].y);

            pt[3] = (
                2 * center.x - pt[1].x,
                2 * center.y - pt[1].y);
        }

        #region Operators

        #region Comparison

        // (here R stand for a rotatedrect ( RotatedRect ).)

        public bool Equals(RotatedRect a)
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
            return center.Equals(a.center) && size.Equals(a.size) && angle == a.angle;
        }

        // T == T
        public static bool operator ==(RotatedRect a, RotatedRect b)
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
            return a.center.Equals(b.center) && a.size.Equals(b.size) && a.angle == b.angle;
        }

        // T != T
        public static bool operator !=(RotatedRect a, RotatedRect b)
        {
            return !(a == b);
        }

        #endregion

        #endregion

    }
}
