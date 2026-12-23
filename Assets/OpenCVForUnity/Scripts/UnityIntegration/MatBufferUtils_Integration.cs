using System;
using OpenCVForUnity.CoreModule;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;

namespace OpenCVForUnity.Extensions
{
    /// <summary>
    /// OpenCV Mat buffer copy utilities.
    /// </summary>
    public static partial class MatBufferUtils
    {
        // Public Methods

        #region CopyFromMat_NativeArray

        /// <summary>
        /// Copies the data from an OpenCV Mat to a NativeArray.
        /// </summary>
        /// <remarks>
        /// This method transfers the data stored in an OpenCV Mat object into a NativeArray. It supports both continuous and non-continuous Mat objects:
        /// - If <c>mat.isContinuous()</c> is <c>false</c> and <c>mat.dims()</c> exceeds 2, the method will throw an exception, as non-continuous Mats with more than 2 dimensions are unsupported.
        /// - If <c>mat.isContinuous()</c> is <c>true</c>, the method can copy data from Mats with any number of dimensions.
        ///
        /// If the data size managed by the array is smaller than the data size managed by the Mat, data will be copied up to the size of the array.
        /// If the data size managed by the array is larger, data will be copied up to the size managed by the Mat.
        ///
        /// <strong>Note:</strong> This method is specialized for copying a continuous range of data regardless of differences in types between the Mat and the array.
        /// Although its functionality is more limited compared to the <c>Mat.get</c> method, it offers improved performance for such operations.
        /// </remarks>
        /// <typeparam name="T">
        /// The type of the elements in the NativeArray. This must be an unmanaged type (i.e., a type without references to managed objects) to allow for direct memory access.
        /// </typeparam>
        /// <param name="mat">
        /// The source Mat from which data will be copied. The Mat must not be disposed of or null.
        /// </param>
        /// <param name="array">
        /// The destination NativeArray where the data will be copied.
        /// </param>
        /// <returns>
        /// The number of bytes copied from the Mat to the NativeArray.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="mat"/> or <paramref name="array"/> is null.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when <c>!mat.isContinuous() &amp;&amp; mat.dims() > 2</c>.
        /// </exception>
        public static int CopyFromMat<T>(Mat mat, NativeArray<T> array) where T : unmanaged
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

            unsafe
            {
                return OpenCVForUnity_MatDataToByteArray(mat._nativeObj, array.Length * sizeof(T), (IntPtr)NativeArrayUnsafeUtility.GetUnsafePtr(array));
            }
        }

        /// <summary>
        /// Copies the data from an OpenCV Mat to a NativeArray.
        /// </summary>
        /// <remarks>
        /// This method transfers the data stored in an OpenCV Mat object into a NativeArray. It supports both continuous and non-continuous Mat objects:
        /// - If <c>mat.isContinuous()</c> is <c>false</c> and <c>mat.dims()</c> exceeds 2, the method will throw an exception, as non-continuous Mats with more than 2 dimensions are unsupported.
        /// - If <c>mat.isContinuous()</c> is <c>true</c>, the method can copy data from Mats with any number of dimensions.
        ///
        /// If the data size managed by the array is smaller than the data size managed by the Mat, data will be copied up to the size of the array.
        /// If the data size managed by the array is larger, data will be copied up to the size managed by the Mat.
        ///
        /// <strong>Note:</strong> This method is specialized for copying a continuous range of data regardless of differences in types between the Mat and the array.
        /// Although its functionality is more limited compared to the <c>Mat.get</c> method, it offers improved performance for such operations.
        /// </remarks>
        /// <typeparam name="T">
        /// The type of the elements in the NativeArray. This must be an unmanaged type (i.e., a type without references to managed objects) to allow for direct memory access.
        /// </typeparam>
        /// <param name="mat">
        /// The source Mat from which data will be copied. The Mat must not be disposed of or null.
        /// </param>
        /// <param name="array">
        /// The destination NativeArray where the data will be copied.
        /// </param>
        /// <param name="length">
        /// The number of elements of type <typeparamref name="T"/> to copy from the source Mat to the destination NativeArray.
        /// </param>
        /// <returns>
        /// The number of bytes copied from the Mat to the NativeArray.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="mat"/> or <paramref name="array"/> is null.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when <c>!mat.isContinuous() &amp;&amp; mat.dims() > 2</c>.
        /// </exception>
        public static int CopyFromMat<T>(Mat mat, NativeArray<T> array, int length) where T : unmanaged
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
                return OpenCVForUnity_MatDataToByteArray(mat._nativeObj, length * sizeof(T), (IntPtr)NativeArrayUnsafeUtility.GetUnsafePtr(array));
            }
        }

        #endregion

        #region CopyToMat_NativeArray

        /// <summary>
        /// Copies the data from a NativeArray to an OpenCV Mat.
        /// </summary>
        /// <remarks>
        /// This method transfers the data stored in a NativeArray into an OpenCV Mat object. It supports both continuous and non-continuous Mat objects:
        /// - If <c>mat.isContinuous()</c> is <c>false</c> and <c>mat.dims()</c> exceeds 2, the method will throw an exception, as non-continuous Mats with more than 2 dimensions are unsupported.
        /// - If <c>mat.isContinuous()</c> is <c>true</c>, the method can copy data to Mats with any number of dimensions.
        ///
        /// If the data size managed by the Mat is smaller than the data size managed by the array, data will be copied up to the size of the mat.
        /// If the data size managed by the Mat is larger, data will be copied up to the size managed by the array.
        ///
        /// <strong>Note:</strong> This method is specialized for copying a continuous range of data regardless of differences in types between the array and the Mat.
        /// Although its functionality is more limited compared to the <c>Mat.put</c> method, it offers improved performance for such operations.
        /// </remarks>
        /// <typeparam name="T">
        /// The type of the elements in the NativeArray. This must be an unmanaged type (i.e., a type without references to managed objects) to allow for direct memory access.
        /// </typeparam>
        /// <param name="array">
        /// The source NativeArray from which data will be copied.
        /// </param>
        /// <param name="mat">
        /// The destination Mat where the data will be copied. The Mat must not be disposed of or null.
        /// </param>
        /// <returns>
        /// The number of bytes copied from the NativeArray to the Mat.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="array"/> or <paramref name="mat"/> is null.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when <c>!mat.isContinuous() &amp;&amp; mat.dims() > 2</c>.
        /// </exception>
        public static int CopyToMat<T>(NativeArray<T> array, Mat mat) where T : unmanaged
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

            unsafe
            {
                return OpenCVForUnity_ByteArrayToMatData((IntPtr)NativeArrayUnsafeUtility.GetUnsafeReadOnlyPtr(array), array.Length * sizeof(T), mat._nativeObj);
            }
        }

        /// <summary>
        /// Copies the data from a NativeArray to an OpenCV Mat.
        /// </summary>
        /// <remarks>
        /// This method transfers the data stored in a NativeArray into an OpenCV Mat object. It supports both continuous and non-continuous Mat objects:
        /// - If <c>mat.isContinuous()</c> is <c>false</c> and <c>mat.dims()</c> exceeds 2, the method will throw an exception, as non-continuous Mats with more than 2 dimensions are unsupported.
        /// - If <c>mat.isContinuous()</c> is <c>true</c>, the method can copy data to Mats with any number of dimensions.
        ///
        /// If the data size managed by the Mat is smaller than the data size managed by the array, data will be copied up to the size of the mat.
        /// If the data size managed by the Mat is larger, data will be copied up to the size managed by the array.
        ///
        /// <strong>Note:</strong> This method is specialized for copying a continuous range of data regardless of differences in types between the array and the Mat.
        /// Although its functionality is more limited compared to the <c>Mat.put</c> method, it offers improved performance for such operations.
        /// </remarks>
        /// <typeparam name="T">
        /// The type of the elements in the NativeArray. This must be an unmanaged type (i.e., a type without references to managed objects) to allow for direct memory access.
        /// </typeparam>
        /// <param name="array">
        /// The source NativeArray from which data will be copied.
        /// </param>
        /// <param name="mat">
        /// The destination Mat where the data will be copied. The Mat must not be disposed of or null.
        /// </param>
        /// <param name="length">
        /// The number of elements of type <typeparamref name="T"/> to copy from the source NativeArray to the destination Mat.
        /// </param>
        /// <returns>
        /// The number of bytes copied from the NativeArray to the Mat.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="array"/> or <paramref name="mat"/> is null.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when <c>!mat.isContinuous() &amp;&amp; mat.dims() > 2</c>.
        /// </exception>
        public static int CopyToMat<T>(NativeArray<T> array, Mat mat, int length) where T : unmanaged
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
                return OpenCVForUnity_ByteArrayToMatData((IntPtr)NativeArrayUnsafeUtility.GetUnsafeReadOnlyPtr(array), length * sizeof(T), mat._nativeObj);
            }
        }

        #endregion
    }
}
