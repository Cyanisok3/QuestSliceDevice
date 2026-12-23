using System;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;

namespace OpenCVForUnity
{
    /// <summary>
    /// Fast Mat buffer copy helpers used by Core/Extensions (engine-independent).
    /// </summary>
    internal static class InternalMatBufferUtils
    {
        // Internal Methods
        internal static int CopyFromMat<T>(Mat mat, T[] array, int length) where T : unmanaged
        {
            if (mat == null)
            {
                throw new ArgumentNullException(nameof(mat));
            }

            mat.ThrowIfDisposed();

            if (array == null)
            {
                throw new ArgumentNullException(nameof(array));
            }

            if (!mat.isContinuous() && mat.dims() > 2)
            {
                throw new ArgumentException("!mat.isContinuous() && mat.dims() > 2");
            }

            unsafe
            {
                fixed (T* ptr = array)
                {
                    return OpenCVForUnity_MatDataToByteArray(mat._nativeObj, length * sizeof(T), (IntPtr)ptr);
                }
            }
        }

        internal static int CopyFromMat<T>(Mat mat, Span<T> array, int length) where T : unmanaged
        {
            if (mat == null)
            {
                throw new ArgumentNullException(nameof(mat));
            }

            mat.ThrowIfDisposed();

            if (!mat.isContinuous() && mat.dims() > 2)
            {
                throw new ArgumentException("!mat.isContinuous() && mat.dims() > 2");
            }

            length = (length < 0) ? 0 : (length > array.Length) ? array.Length : length;

            unsafe
            {
                fixed (T* ptr = array)
                {
                    return OpenCVForUnity_MatDataToByteArray(mat._nativeObj, length * sizeof(T), (IntPtr)ptr);
                }
            }
        }

        internal static int CopyToMat<T>(T[] array, Mat mat, int length) where T : unmanaged
        {
            if (array == null)
            {
                throw new ArgumentNullException(nameof(array));
            }

            if (mat == null)
            {
                throw new ArgumentNullException(nameof(mat));
            }

            mat.ThrowIfDisposed();

            if (!mat.isContinuous() && mat.dims() > 2)
            {
                throw new ArgumentException("!mat.isContinuous() && mat.dims() > 2");
            }

            length = (length < 0) ? 0 : (length > array.Length) ? array.Length : length;

            unsafe
            {
                fixed (T* ptr = array)
                {
                    return OpenCVForUnity_ByteArrayToMatData((IntPtr)ptr, length * sizeof(T), mat._nativeObj);
                }
            }
        }

        internal static int CopyToMat<T>(ReadOnlySpan<T> array, Mat mat, int length) where T : unmanaged
        {
            if (mat == null)
            {
                throw new ArgumentNullException(nameof(mat));
            }

            mat.ThrowIfDisposed();

            if (!mat.isContinuous() && mat.dims() > 2)
            {
                throw new ArgumentException("!mat.isContinuous() && mat.dims() > 2");
            }

            length = (length < 0) ? 0 : (length > array.Length) ? array.Length : length;

            unsafe
            {
                fixed (T* ptr = array)
                {
                    return OpenCVForUnity_ByteArrayToMatData((IntPtr)ptr, length * sizeof(T), mat._nativeObj);
                }
            }
        }

        // Constants
        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // Private Methods
        [DllImport(LIBNAME)]
        private static extern int OpenCVForUnity_MatDataToByteArray(IntPtr mat, int length, IntPtr byteArray);

        [DllImport(LIBNAME)]
        private static extern int OpenCVForUnity_ByteArrayToMatData(IntPtr byteArray, int length, IntPtr mat);
    }
}
