using System;
using System.Collections.Generic;
using OpenCVForUnity.Extensions;

namespace OpenCVForUnity.CoreModule
{

    public partial class KeyPoint
    {
        //@Override
        public override int GetHashCode()
        {
            const int prime = 31;
            int result = 1;
            long temp;
            temp = BitConverter.DoubleToInt64Bits(pt.x);
            result = prime * result + (int)(temp ^ (InternalUtils.UnsignedRightShift(temp, 32)));
            temp = BitConverter.DoubleToInt64Bits(pt.y);
            result = prime * result + (int)(temp ^ (InternalUtils.UnsignedRightShift(temp, 32)));
            temp = BitConverter.DoubleToInt64Bits(size);
            result = prime * result + (int)(temp ^ (InternalUtils.UnsignedRightShift(temp, 32)));
            temp = BitConverter.DoubleToInt64Bits(angle);
            result = prime * result + (int)(temp ^ (InternalUtils.UnsignedRightShift(temp, 32)));
            temp = BitConverter.DoubleToInt64Bits(response);
            result = prime * result + (int)(temp ^ (InternalUtils.UnsignedRightShift(temp, 32)));
            temp = BitConverter.DoubleToInt64Bits(octave);
            result = prime * result + (int)(temp ^ (InternalUtils.UnsignedRightShift(temp, 32)));
            temp = BitConverter.DoubleToInt64Bits(class_id);
            result = prime * result + (int)(temp ^ (InternalUtils.UnsignedRightShift(temp, 32)));
            return result;
        }

        //@Override
        public override bool Equals(object obj)
        {
            if (!(obj is KeyPoint))
            {
                return false;
            }

            if ((KeyPoint)obj == this)
            {
                return true;
            }

            KeyPoint it = (KeyPoint)obj;
            return pt.x == it.pt.x && pt.y == it.pt.y && size == it.size && angle == it.angle && response == it.response && octave == it.octave && class_id == it.class_id;
        }

        #region Operators

        #region Comparison

        // (here K stand for a keypoint ( KeyPoint ).)

        public bool Equals(KeyPoint a)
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
            return pt.x == a.pt.x && pt.y == a.pt.y && size == a.size && angle == a.angle && response == a.response && octave == a.octave && class_id == a.class_id;
        }

        // K == K
        public static bool operator ==(KeyPoint a, KeyPoint b)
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
            return a.pt.x == b.pt.x && a.pt.y == b.pt.y && a.size == b.size && a.angle == b.angle && a.response == b.response && a.octave == b.octave && a.class_id == b.class_id;
        }

        // T != T
        public static bool operator !=(KeyPoint a, KeyPoint b)
        {
            return !(a == b);
        }

        #endregion

        #endregion

    }
}
