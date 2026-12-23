using System;
using OpenCVForUnity.Extensions;

namespace OpenCVForUnity.CoreModule
{

    public partial class DMatch
    {
        //@Override
        public override int GetHashCode()
        {
            const int prime = 31;
            int result = 1;
            long temp;
            temp = BitConverter.DoubleToInt64Bits(queryIdx);
            result = prime * result + (int)(temp ^ (InternalUtils.UnsignedRightShift(temp, 32)));
            temp = BitConverter.DoubleToInt64Bits(trainIdx);
            result = prime * result + (int)(temp ^ (InternalUtils.UnsignedRightShift(temp, 32)));
            temp = BitConverter.DoubleToInt64Bits(imgIdx);
            result = prime * result + (int)(temp ^ (InternalUtils.UnsignedRightShift(temp, 32)));
            temp = BitConverter.DoubleToInt64Bits(distance);
            result = prime * result + (int)(temp ^ (InternalUtils.UnsignedRightShift(temp, 32)));
            return result;
        }

        //@Override
        public override bool Equals(object obj)
        {
            if (!(obj is DMatch))
            {
                return false;
            }

            if ((DMatch)obj == this)
            {
                return true;
            }

            DMatch it = (DMatch)obj;
            return queryIdx == it.queryIdx && trainIdx == it.trainIdx && imgIdx == it.imgIdx && distance == it.distance;
        }

        #region Operators

        #region Comparison

        // (here D stand for a dmatch ( DMatch ).)

        public bool Equals(DMatch a)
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
            return queryIdx == a.queryIdx && trainIdx == a.trainIdx && imgIdx == a.imgIdx && distance == a.distance;
        }

        // D == D
        public static bool operator ==(DMatch a, DMatch b)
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
            return a.queryIdx == b.queryIdx && a.trainIdx == b.trainIdx && a.imgIdx == b.imgIdx && a.distance == b.distance;
        }

        // D != D
        public static bool operator !=(DMatch a, DMatch b)
        {
            return !(a == b);
        }

        // D < D
        public static bool operator <(DMatch d1, DMatch d2)
        {
            return d1.distance < d2.distance;
        }

        // D > D
        public static bool operator >(DMatch d1, DMatch d2)
        {
            return d1.distance > d2.distance;
        }

        #endregion

        #endregion

    }
}
