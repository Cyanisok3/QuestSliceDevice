using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace OpenCVForUnity
{
    /// <summary>
    /// Shared internal helpers for Core and Extensions.
    /// </summary>
    internal static class InternalUtils
    {
        // Internal Methods
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static long UnsignedRightShift(long value, int bits)
        {
            return (long)((ulong)value >> bits);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static int ArraysHashCode(double[] a)
        {
            if (a == null)
            {
                return 0;
            }

            int result = 1;
            foreach (double e in a)
            {
                long bits = BitConverter.DoubleToInt64Bits(e);
                int elementHash = unchecked((int)(bits ^ (bits >> 32)));
                result = unchecked(31 * result + elementHash);
            }
            return result;
        }

        internal static void FreeStringCopy(IntPtr ptr)
        {
            if (ptr == IntPtr.Zero)
            {
                return;
            }

            OpenCVForUnity_FreeStringCopy(ptr);
        }

        // Constants
        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // Private Methods
        [DllImport(LIBNAME)]
        private static extern void OpenCVForUnity_FreeStringCopy(IntPtr ptr);
    }
}
