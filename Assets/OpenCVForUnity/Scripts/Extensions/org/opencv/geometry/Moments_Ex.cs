using System;

namespace OpenCVForUnity.GeometryModule
{

    public partial class Moments
    {
        //@Override
        public override int GetHashCode()
        {
            const int prime = 31;
            int result = 1;
            long temp;
            temp = BitConverter.DoubleToInt64Bits(m00);
            result = prime * result + (int)(temp ^ (InternalUtils.UnsignedRightShift(temp, 32)));
            temp = BitConverter.DoubleToInt64Bits(m10);
            result = prime * result + (int)(temp ^ (InternalUtils.UnsignedRightShift(temp, 32)));
            temp = BitConverter.DoubleToInt64Bits(m01);
            result = prime * result + (int)(temp ^ (InternalUtils.UnsignedRightShift(temp, 32)));
            temp = BitConverter.DoubleToInt64Bits(m20);
            result = prime * result + (int)(temp ^ (InternalUtils.UnsignedRightShift(temp, 32)));
            temp = BitConverter.DoubleToInt64Bits(m11);
            result = prime * result + (int)(temp ^ (InternalUtils.UnsignedRightShift(temp, 32)));
            temp = BitConverter.DoubleToInt64Bits(m02);
            result = prime * result + (int)(temp ^ (InternalUtils.UnsignedRightShift(temp, 32)));
            temp = BitConverter.DoubleToInt64Bits(m30);
            result = prime * result + (int)(temp ^ (InternalUtils.UnsignedRightShift(temp, 32)));
            temp = BitConverter.DoubleToInt64Bits(m21);
            result = prime * result + (int)(temp ^ (InternalUtils.UnsignedRightShift(temp, 32)));
            temp = BitConverter.DoubleToInt64Bits(m12);
            result = prime * result + (int)(temp ^ (InternalUtils.UnsignedRightShift(temp, 32)));
            temp = BitConverter.DoubleToInt64Bits(m03);
            result = prime * result + (int)(temp ^ (InternalUtils.UnsignedRightShift(temp, 32)));
            return result;
        }

        //@Override
        public override bool Equals(object obj)
        {
            if (!(obj is Moments))
            {
                return false;
            }

            if ((Moments)obj == this)
            {
                return true;
            }

            Moments it = (Moments)obj;
            return m00 == it.m00 && m10 == it.m10 && m01 == it.m01 && m20 == it.m20 && m11 == it.m11 && m02 == it.m02 && m30 == it.m30 && m21 == it.m21 && m12 == it.m12 && m03 == it.m03;
        }

        #region Operators

        // (here M stand for a moments ( Moments ).)

        #region Comparison

        public bool Equals(Moments a)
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
            return m00 == a.m00 && m10 == a.m10 && m01 == a.m01 && m20 == a.m20 && m11 == a.m11 && m02 == a.m02 && m30 == a.m30 && m21 == a.m21 && m12 == a.m12 && m03 == a.m03;
        }

        // M == M
        public static bool operator ==(Moments a, Moments b)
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
            return a.m00 == b.m00 && a.m10 == b.m10 && a.m01 == b.m01 && a.m20 == b.m20 && a.m11 == b.m11 && a.m02 == b.m02 && a.m30 == b.m30 && a.m21 == b.m21 && a.m12 == b.m12 && a.m03 == b.m03;
        }

        // M != M
        public static bool operator !=(Moments a, Moments b)
        {
            return !(a == b);
        }

        #endregion

        #endregion

    }
}
