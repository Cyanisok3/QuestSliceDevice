using System;
using OpenCVForUnity.Extensions;

namespace OpenCVForUnity.CoreModule
{

    public partial class TermCriteria
    {
        #region Operators

        #region Comparison

        // (here T stand for a termcriteria ( TermCriteria ).)

        public bool Equals(TermCriteria a)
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
            return type == a.type && maxCount == a.maxCount && epsilon == a.epsilon;
        }

        // T == T
        public static bool operator ==(TermCriteria a, TermCriteria b)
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
            return a.type == b.type && a.maxCount == b.maxCount && a.epsilon == b.epsilon;
        }

        // T != T
        public static bool operator !=(TermCriteria a, TermCriteria b)
        {
            return !(a == b);
        }

        #endregion

        #endregion

    }
}
