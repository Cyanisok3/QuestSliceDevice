using System;
using System.Buffers;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace OpenCVForUnity.CoreModule
{

    public partial class Mat : CleanableMat
    {

        #region put_Span

        #region byte

        /// <summary>
        /// Writes a span of byte data to the matrix at the specified row and column.
        /// </summary>
        /// <param name="row">The row index in the matrix where the data will be written.</param>
        /// <param name="col">The column index in the matrix where the data will be written.</param>
        /// <param name="data">The span of byte data to write to the matrix.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of byte data to the matrix at the given row and column.
        /// The length of the span written must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int put(int row, int col, ReadOnlySpan<byte> data)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || data.Length % CvType.channels(t) != 0)
            {
                throw new CvException(
                    "Provided data element number (" +
                    (data == null ? 0 : data.Length) +
                    ") should be multiple of the Mat channels count (" +
                    CvType.channels(t) + ")");
            }

            if (CvType.depth(t) == CvType.CV_8U || CvType.depth(t) == CvType.CV_8S)
            {
                unsafe
                {
                    fixed (byte* ptr = data)
                    {
                        return core_Mat_nPutB(_nativeObj, row, col, data.Length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Writes a span of byte data to the matrix at the specified row and column.
        /// </summary>
        /// <param name="row">The row index in the matrix where the data will be written.</param>
        /// <param name="col">The column index in the matrix where the data will be written.</param>
        /// <param name="data">The span of byte data to write to the matrix.</param>
        /// <param name="length">The number of elements to write from the span.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of byte data to the matrix at the given row and column.
        /// The length of the span written must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int put(int row, int col, ReadOnlySpan<byte> data, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                    "Provided data element number (" +
                    (data == null ? 0 : length) +
                    ") should be multiple of the Mat channels count (" +
                    CvType.channels(t) + ")");
            }

            length = (length < 0) ? 0 : (length > data.Length) ? data.Length : length;

            if (CvType.depth(t) == CvType.CV_8U || CvType.depth(t) == CvType.CV_8S)
            {
                unsafe
                {
                    fixed (byte* ptr = data)
                    {
                        return core_Mat_nPutB(_nativeObj, row, col, length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Writes a span of byte data to the matrix at the specified row and column, starting from the specified offset within the data span.
        /// </summary>
        /// <param name="row">The row index in the matrix where the data will be written.</param>
        /// <param name="col">The column index in the matrix where the data will be written.</param>
        /// <param name="data">The span of byte data to write to the matrix.</param>
        /// <param name="offset">The offset into the span from which to start writing data.</param>
        /// <param name="length">The number of elements to write from the span.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of byte data to the matrix at the given row and column, starting from the specified offset within the data span.
        /// The length of the span written must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int put(int row, int col, ReadOnlySpan<byte> data, int offset, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            offset = (offset < 0) ? 0 : (offset > data.Length) ? data.Length : offset;
            length = (length < 0) ? 0 : (offset + length > data.Length) ? data.Length - offset : length;

            if (CvType.depth(t) == CvType.CV_8U || CvType.depth(t) == CvType.CV_8S)
            {
                unsafe
                {
                    fixed (byte* ptr = data)
                    {
                        return core_Mat_nPutBwOffset(_nativeObj, row, col, length, offset, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Writes a span of byte data to the matrix at the specified indices.
        /// </summary>
        /// <param name="idx">The indices in the matrix where the data will be written.</param>
        /// <param name="data">The span of byte data to write to the matrix.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of byte data to the matrix at the given indices.
        /// The length of the span written must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>

        public int put(int[] idx, ReadOnlySpan<byte> data)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || data.Length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : data.Length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            if (CvType.depth(t) == CvType.CV_8U || CvType.depth(t) == CvType.CV_8S)
            {
                unsafe
                {
                    fixed (byte* ptr = data)
                    {
                        return core_Mat_nPutBIdx(_nativeObj, idx, idx.Length, data.Length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Writes a span of byte data to the matrix at the specified indices with a specified length.
        /// </summary>
        /// <param name="idx">The indices in the matrix where the data will be written.</param>
        /// <param name="data">The span of byte data to write to the matrix.</param>
        /// <param name="length">The number of elements to write from the span.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of byte data to the matrix at the given indices.
        /// The length of the span written must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>

        public int put(int[] idx, ReadOnlySpan<byte> data, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            length = (length < 0) ? 0 : (length > data.Length) ? data.Length : length;

            if (CvType.depth(t) == CvType.CV_8U || CvType.depth(t) == CvType.CV_8S)
            {
                unsafe
                {
                    fixed (byte* ptr = data)
                    {
                        return core_Mat_nPutBIdx(_nativeObj, idx, idx.Length, length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Writes a span of byte data to the matrix at the specified indices, starting from the specified offset within the data span.
        /// </summary>
        /// <param name="idx">The indices in the matrix where the data will be written.</param>
        /// <param name="data">The span of byte data to write to the matrix.</param>
        /// <param name="offset">The offset into the span from which to start writing data.</param>
        /// <param name="length">The number of elements to write from the span.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of byte data to the matrix at the given indices, starting from the specified offset within the data span.
        /// The length of the span written must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int put(int[] idx, ReadOnlySpan<byte> data, int offset, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            offset = (offset < 0) ? 0 : (offset > data.Length) ? data.Length : offset;
            length = (length < 0) ? 0 : (offset + length > data.Length) ? data.Length - offset : length;

            if (CvType.depth(t) == CvType.CV_8U || CvType.depth(t) == CvType.CV_8S)
            {
                unsafe
                {
                    fixed (byte* ptr = data)
                    {
                        return core_Mat_nPutBwIdxOffset(_nativeObj, idx, idx.Length, length, offset, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        #endregion

        #region sbyte

        /// <summary>
        /// Writes a span of sbyte data to the matrix at the specified row and column.
        /// </summary>
        /// <param name="row">The row index in the matrix where the data will be written.</param>
        /// <param name="col">The column index in the matrix where the data will be written.</param>
        /// <param name="data">The span of sbyte data to write to the matrix.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of sbyte data to the matrix at the given row and column.
        /// The length of the span written must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int put(int row, int col, ReadOnlySpan<sbyte> data)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || data.Length % CvType.channels(t) != 0)
            {
                throw new CvException(
                    "Provided data element number (" +
                    (data == null ? 0 : data.Length) +
                    ") should be multiple of the Mat channels count (" +
                    CvType.channels(t) + ")");
            }

            if (CvType.depth(t) == CvType.CV_8U || CvType.depth(t) == CvType.CV_8S)
            {
                unsafe
                {
                    fixed (sbyte* ptr = data)
                    {
                        return core_Mat_nPutB(_nativeObj, row, col, data.Length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Writes a span of sbyte data to the matrix at the specified row and column.
        /// </summary>
        /// <param name="row">The row index in the matrix where the data will be written.</param>
        /// <param name="col">The column index in the matrix where the data will be written.</param>
        /// <param name="data">The span of sbyte data to write to the matrix.</param>
        /// <param name="length">The number of elements to write from the span.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of sbyte data to the matrix at the given row and column.
        /// The length of the span written must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int put(int row, int col, ReadOnlySpan<sbyte> data, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                    "Provided data element number (" +
                    (data == null ? 0 : length) +
                    ") should be multiple of the Mat channels count (" +
                    CvType.channels(t) + ")");
            }

            length = (length < 0) ? 0 : (length > data.Length) ? data.Length : length;

            if (CvType.depth(t) == CvType.CV_8U || CvType.depth(t) == CvType.CV_8S)
            {
                unsafe
                {
                    fixed (sbyte* ptr = data)
                    {
                        return core_Mat_nPutB(_nativeObj, row, col, length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Writes a span of sbyte data to the matrix at the specified row and column, starting from the specified offset within the data span.
        /// </summary>
        /// <param name="row">The row index in the matrix where the data will be written.</param>
        /// <param name="col">The column index in the matrix where the data will be written.</param>
        /// <param name="data">The span of sbyte data to write to the matrix.</param>
        /// <param name="offset">The offset into the span from which to start writing data.</param>
        /// <param name="length">The number of elements to write from the span.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of sbyte data to the matrix at the given row and column, starting from the specified offset within the data span.
        /// The length of the span written must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int put(int row, int col, ReadOnlySpan<sbyte> data, int offset, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            offset = (offset < 0) ? 0 : (offset > data.Length) ? data.Length : offset;
            length = (length < 0) ? 0 : (offset + length > data.Length) ? data.Length - offset : length;

            if (CvType.depth(t) == CvType.CV_8U || CvType.depth(t) == CvType.CV_8S)
            {
                unsafe
                {
                    fixed (sbyte* ptr = data)
                    {
                        return core_Mat_nPutBwOffset(_nativeObj, row, col, length, offset, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Writes a span of sbyte data to the matrix at the specified indices.
        /// </summary>
        /// <param name="idx">The indices in the matrix where the data will be written.</param>
        /// <param name="data">The span of sbyte data to write to the matrix.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of sbyte data to the matrix at the given indices.
        /// The length of the span written must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int put(int[] idx, ReadOnlySpan<sbyte> data)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || data.Length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : data.Length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            if (CvType.depth(t) == CvType.CV_8U || CvType.depth(t) == CvType.CV_8S)
            {
                unsafe
                {
                    fixed (sbyte* ptr = data)
                    {
                        return core_Mat_nPutBIdx(_nativeObj, idx, idx.Length, data.Length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Writes a span of sbyte data to the matrix at the specified indices with a specified length.
        /// </summary>
        /// <param name="idx">The indices in the matrix where the data will be written.</param>
        /// <param name="data">The span of sbyte data to write to the matrix.</param>
        /// <param name="length">The number of elements to write from the span.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of sbyte data to the matrix at the given indices.
        /// The length of the span written must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int put(int[] idx, ReadOnlySpan<sbyte> data, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            length = (length < 0) ? 0 : (length > data.Length) ? data.Length : length;

            if (CvType.depth(t) == CvType.CV_8U || CvType.depth(t) == CvType.CV_8S)
            {
                unsafe
                {
                    fixed (sbyte* ptr = data)
                    {
                        return core_Mat_nPutBIdx(_nativeObj, idx, idx.Length, length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Writes a span of sbyte data to the matrix at the specified indices, starting from the specified offset within the data span.
        /// </summary>
        /// <param name="idx">The indices in the matrix where the data will be written.</param>
        /// <param name="data">The span of sbyte data to write to the matrix.</param>
        /// <param name="offset">The offset into the span from which to start writing data.</param>
        /// <param name="length">The number of elements to write from the span.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of sbyte data to the matrix at the given indices, starting from the specified offset within the data span.
        /// The length of the span written must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int put(int[] idx, ReadOnlySpan<sbyte> data, int offset, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            offset = (offset < 0) ? 0 : (offset > data.Length) ? data.Length : offset;
            length = (length < 0) ? 0 : (offset + length > data.Length) ? data.Length - offset : length;

            if (CvType.depth(t) == CvType.CV_8U || CvType.depth(t) == CvType.CV_8S)
            {
                unsafe
                {
                    fixed (sbyte* ptr = data)
                    {
                        return core_Mat_nPutBwIdxOffset(_nativeObj, idx, idx.Length, length, offset, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        #endregion

        #region ushort

        /// <summary>
        /// Writes a span of ushort data to the matrix at the specified row and column.
        /// </summary>
        /// <param name="row">The row index in the matrix where the data will be written.</param>
        /// <param name="col">The column index in the matrix where the data will be written.</param>
        /// <param name="data">The span of ushort data to write to the matrix.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of ushort data to the matrix at the given row and column.
        /// The length of the span written must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int put(int row, int col, ReadOnlySpan<ushort> data)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || data.Length % CvType.channels(t) != 0)
            {
                throw new CvException(
                    "Provided data element number (" +
                    (data == null ? 0 : data.Length) +
                    ") should be multiple of the Mat channels count (" +
                    CvType.channels(t) + ")");
            }

            if (CvType.depth(t) == CvType.CV_16U || CvType.depth(t) == CvType.CV_16S)
            {
                unsafe
                {
                    fixed (ushort* ptr = data)
                    {
                        return core_Mat_nPutS(_nativeObj, row, col, data.Length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Writes a span of ushort data to the matrix at the specified row and column.
        /// </summary>
        /// <param name="row">The row index in the matrix where the data will be written.</param>
        /// <param name="col">The column index in the matrix where the data will be written.</param>
        /// <param name="data">The span of ushort data to write to the matrix.</param>
        /// <param name="length">The number of elements to write from the span.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of ushort data to the matrix at the given row and column.
        /// The length of the span written must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int put(int row, int col, ReadOnlySpan<ushort> data, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                    "Provided data element number (" +
                    (data == null ? 0 : length) +
                    ") should be multiple of the Mat channels count (" +
                    CvType.channels(t) + ")");
            }

            length = (length < 0) ? 0 : (length > data.Length) ? data.Length : length;

            if (CvType.depth(t) == CvType.CV_16U || CvType.depth(t) == CvType.CV_16S)
            {
                unsafe
                {
                    fixed (ushort* ptr = data)
                    {
                        return core_Mat_nPutS(_nativeObj, row, col, length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Writes a span of ushort data to the matrix at the specified row and column, starting from the specified offset within the data span.
        /// </summary>
        /// <param name="row">The row index in the matrix where the data will be written.</param>
        /// <param name="col">The column index in the matrix where the data will be written.</param>
        /// <param name="data">The span of ushort data to write to the matrix.</param>
        /// <param name="offset">The offset into the span from which to start writing data.</param>
        /// <param name="length">The number of elements to write from the span.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of ushort data to the matrix at the given row and column, starting from the specified offset within the data span.
        /// The length of the span written must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int put(int row, int col, ReadOnlySpan<ushort> data, int offset, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                    "Provided data element number (" +
                    (data == null ? 0 : length) +
                    ") should be multiple of the Mat channels count (" +
                    CvType.channels(t) + ")");
            }

            offset = (offset < 0) ? 0 : (offset > data.Length) ? data.Length : offset;
            length = (length < 0) ? 0 : (offset + length > data.Length) ? data.Length - offset : length;

            if (CvType.depth(t) == CvType.CV_16U || CvType.depth(t) == CvType.CV_16S)
            {
                unsafe
                {
                    fixed (ushort* ptr = data)
                    {
                        return core_Mat_nPutSwOffset(_nativeObj, row, col, length, offset, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Writes a span of ushort data to the matrix at the specified indices.
        /// </summary>
        /// <param name="idx">The indices in the matrix where the data will be written.</param>
        /// <param name="data">The span of ushort data to write to the matrix.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of ushort data to the matrix at the given indices.
        /// The length of the span written must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int put(int[] idx, ReadOnlySpan<ushort> data)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || data.Length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : data.Length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            if (CvType.depth(t) == CvType.CV_16U || CvType.depth(t) == CvType.CV_16S)
            {
                unsafe
                {
                    fixed (ushort* ptr = data)
                    {
                        return core_Mat_nPutSIdx(_nativeObj, idx, idx.Length, data.Length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Writes a span of ushort data to the matrix at the specified indices with a specified length.
        /// </summary>
        /// <param name="idx">The indices in the matrix where the data will be written.</param>
        /// <param name="data">The span of ushort data to write to the matrix.</param>
        /// <param name="length">The number of elements to write from the span.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of ushort data to the matrix at the given indices.
        /// The length of the span written must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int put(int[] idx, ReadOnlySpan<ushort> data, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            length = (length < 0) ? 0 : (length > data.Length) ? data.Length : length;

            if (CvType.depth(t) == CvType.CV_16U || CvType.depth(t) == CvType.CV_16S)
            {
                unsafe
                {
                    fixed (ushort* ptr = data)
                    {
                        return core_Mat_nPutSIdx(_nativeObj, idx, idx.Length, length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Writes a span of ushort data to the matrix at the specified indices, starting from the specified offset within the data span.
        /// </summary>
        /// <param name="idx">The indices in the matrix where the data will be written.</param>
        /// <param name="data">The span of ushort data to write to the matrix.</param>
        /// <param name="offset">The offset into the span from which to start writing data.</param>
        /// <param name="length">The number of elements to write from the span.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of ushort data to the matrix at the given indices, starting from the specified offset within the data span.
        /// The length of the span written must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int put(int[] idx, ReadOnlySpan<ushort> data, int offset, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            offset = (offset < 0) ? 0 : (offset > data.Length) ? data.Length : offset;
            length = (length < 0) ? 0 : (offset + length > data.Length) ? data.Length - offset : length;

            if (CvType.depth(t) == CvType.CV_16U || CvType.depth(t) == CvType.CV_16S)
            {
                unsafe
                {
                    fixed (ushort* ptr = data)
                    {
                        return core_Mat_nPutSwIdxOffset(_nativeObj, idx, idx.Length, length, offset, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        #endregion

        #region short

        /// <summary>
        /// Writes a span of short data to the matrix at the specified row and column.
        /// </summary>
        /// <param name="row">The row index in the matrix where the data will be written.</param>
        /// <param name="col">The column index in the matrix where the data will be written.</param>
        /// <param name="data">The span of short data to write to the matrix.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of short data to the matrix at the given row and column.
        /// The length of the span written must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int put(int row, int col, ReadOnlySpan<short> data)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || data.Length % CvType.channels(t) != 0)
            {
                throw new CvException(
                    "Provided data element number (" +
                    (data == null ? 0 : data.Length) +
                    ") should be multiple of the Mat channels count (" +
                    CvType.channels(t) + ")");
            }

            if (CvType.depth(t) == CvType.CV_16U || CvType.depth(t) == CvType.CV_16S)
            {
                unsafe
                {
                    fixed (short* ptr = data)
                    {
                        return core_Mat_nPutS(_nativeObj, row, col, data.Length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Writes a span of short data to the matrix at the specified row and column.
        /// </summary>
        /// <param name="row">The row index in the matrix where the data will be written.</param>
        /// <param name="col">The column index in the matrix where the data will be written.</param>
        /// <param name="data">The span of short data to write to the matrix.</param>
        /// <param name="length">The number of elements to write from the span.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of short data to the matrix at the given row and column.
        /// The length of the span written must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int put(int row, int col, ReadOnlySpan<short> data, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                    "Provided data element number (" +
                    (data == null ? 0 : length) +
                    ") should be multiple of the Mat channels count (" +
                    CvType.channels(t) + ")");
            }

            length = (length < 0) ? 0 : (length > data.Length) ? data.Length : length;

            if (CvType.depth(t) == CvType.CV_16U || CvType.depth(t) == CvType.CV_16S)
            {
                unsafe
                {
                    fixed (short* ptr = data)
                    {
                        return core_Mat_nPutS(_nativeObj, row, col, length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Writes a span of short data to the matrix at the specified row and column, starting from the specified offset within the data span.
        /// </summary>
        /// <param name="row">The row index in the matrix where the data will be written.</param>
        /// <param name="col">The column index in the matrix where the data will be written.</param>
        /// <param name="data">The span of short data to write to the matrix.</param>
        /// <param name="offset">The offset into the span from which to start writing data.</param>
        /// <param name="length">The number of elements to write from the span.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of short data to the matrix at the given row and column, starting from the specified offset within the data span.
        /// The length of the span written must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int put(int row, int col, ReadOnlySpan<short> data, int offset, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                    "Provided data element number (" +
                    (data == null ? 0 : length) +
                    ") should be multiple of the Mat channels count (" +
                    CvType.channels(t) + ")");
            }

            offset = (offset < 0) ? 0 : (offset > data.Length) ? data.Length : offset;
            length = (length < 0) ? 0 : (offset + length > data.Length) ? data.Length - offset : length;

            if (CvType.depth(t) == CvType.CV_16U || CvType.depth(t) == CvType.CV_16S)
            {
                unsafe
                {
                    fixed (short* ptr = data)
                    {
                        return core_Mat_nPutSwOffset(_nativeObj, row, col, length, offset, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Writes a span of short data to the matrix at the specified indices.
        /// </summary>
        /// <param name="idx">The indices in the matrix where the data will be written.</param>
        /// <param name="data">The span of short data to write to the matrix.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of short data to the matrix at the given indices.
        /// The length of the span written must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int put(int[] idx, ReadOnlySpan<short> data)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || data.Length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : data.Length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            if (CvType.depth(t) == CvType.CV_16U || CvType.depth(t) == CvType.CV_16S)
            {
                unsafe
                {
                    fixed (short* ptr = data)
                    {
                        return core_Mat_nPutSIdx(_nativeObj, idx, idx.Length, data.Length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Writes a span of short data to the matrix at the specified indices with a specified length.
        /// </summary>
        /// <param name="idx">The indices in the matrix where the data will be written.</param>
        /// <param name="data">The span of short data to write to the matrix.</param>
        /// <param name="length">The number of elements to write from the span.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of short data to the matrix at the given indices.
        /// The length of the span written must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int put(int[] idx, ReadOnlySpan<short> data, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            length = (length < 0) ? 0 : (length > data.Length) ? data.Length : length;

            if (CvType.depth(t) == CvType.CV_16U || CvType.depth(t) == CvType.CV_16S)
            {
                unsafe
                {
                    fixed (short* ptr = data)
                    {
                        return core_Mat_nPutSIdx(_nativeObj, idx, idx.Length, length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Writes a span of short data to the matrix at the specified indices, starting from the specified offset within the data span.
        /// </summary>
        /// <param name="idx">The indices in the matrix where the data will be written.</param>
        /// <param name="data">The span of short data to write to the matrix.</param>
        /// <param name="offset">The offset into the span from which to start writing data.</param>
        /// <param name="length">The number of elements to write from the span.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of short data to the matrix at the given indices, starting from the specified offset within the data span.
        /// The length of the span written must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int put(int[] idx, ReadOnlySpan<short> data, int offset, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            offset = (offset < 0) ? 0 : (offset > data.Length) ? data.Length : offset;
            length = (length < 0) ? 0 : (offset + length > data.Length) ? data.Length - offset : length;

            if (CvType.depth(t) == CvType.CV_16U || CvType.depth(t) == CvType.CV_16S)
            {
                unsafe
                {
                    fixed (short* ptr = data)
                    {
                        return core_Mat_nPutSwIdxOffset(_nativeObj, idx, idx.Length, length, offset, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        #endregion

        #region int

        /// <summary>
        /// Writes a span of int data to the matrix at the specified row and column.
        /// </summary>
        /// <param name="row">The row index in the matrix where the data will be written.</param>
        /// <param name="col">The column index in the matrix where the data will be written.</param>
        /// <param name="data">The span of int data to write to the matrix.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of int data to the matrix at the given row and column.
        /// The length of the span written must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int put(int row, int col, ReadOnlySpan<int> data)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || data.Length % CvType.channels(t) != 0)
            {
                throw new CvException(
                    "Provided data element number (" +
                    (data == null ? 0 : data.Length) +
                    ") should be multiple of the Mat channels count (" +
                    CvType.channels(t) + ")");
            }

            if (CvType.depth(t) == CvType.CV_32S)
            {
                unsafe
                {
                    fixed (int* ptr = data)
                    {
                        return core_Mat_nPutI(_nativeObj, row, col, data.Length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Writes a span of int data to the matrix at the specified row and column.
        /// </summary>
        /// <param name="row">The row index in the matrix where the data will be written.</param>
        /// <param name="col">The column index in the matrix where the data will be written.</param>
        /// <param name="data">The span of int data to write to the matrix.</param>
        /// <param name="length">The number of elements to write from the span.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of int data to the matrix at the given row and column.
        /// The length of the span written must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int put(int row, int col, ReadOnlySpan<int> data, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                    "Provided data element number (" +
                    (data == null ? 0 : length) +
                    ") should be multiple of the Mat channels count (" +
                    CvType.channels(t) + ")");
            }

            length = (length < 0) ? 0 : (length > data.Length) ? data.Length : length;

            if (CvType.depth(t) == CvType.CV_32S)
            {
                unsafe
                {
                    fixed (int* ptr = data)
                    {
                        return core_Mat_nPutI(_nativeObj, row, col, length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Writes a span of int data to the matrix at the specified row and column, starting from the specified offset within the data span.
        /// </summary>
        /// <param name="row">The row index in the matrix where the data will be written.</param>
        /// <param name="col">The column index in the matrix where the data will be written.</param>
        /// <param name="data">The span of int data to write to the matrix.</param>
        /// <param name="offset">The offset into the span from which to start writing data.</param>
        /// <param name="length">The number of elements to write from the span.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of int data to the matrix at the given row and column, starting from the specified offset within the data span.
        /// The length of the span written must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int put(int row, int col, ReadOnlySpan<int> data, int offset, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                    "Provided data element number (" +
                    (data == null ? 0 : length) +
                    ") should be multiple of the Mat channels count (" +
                    CvType.channels(t) + ")");
            }

            offset = (offset < 0) ? 0 : (offset > data.Length) ? data.Length : offset;
            length = (length < 0) ? 0 : (offset + length > data.Length) ? data.Length - offset : length;

            if (CvType.depth(t) == CvType.CV_32S)
            {
                unsafe
                {
                    fixed (int* ptr = data)
                    {
                        return core_Mat_nPutIwOffset(_nativeObj, row, col, length, offset, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Writes a span of int data to the matrix at the specified indices.
        /// </summary>
        /// <param name="idx">The indices in the matrix where the data will be written.</param>
        /// <param name="data">The span of int data to write to the matrix.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of int data to the matrix at the given indices.
        /// The length of the span written must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int put(int[] idx, ReadOnlySpan<int> data)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || data.Length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : data.Length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            if (CvType.depth(t) == CvType.CV_32S)
            {
                unsafe
                {
                    fixed (int* ptr = data)
                    {
                        return core_Mat_nPutIIdx(_nativeObj, idx, idx.Length, data.Length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Writes a span of int data to the matrix at the specified indices with a specified length.
        /// </summary>
        /// <param name="idx">The indices in the matrix where the data will be written.</param>
        /// <param name="data">The span of int data to write to the matrix.</param>
        /// <param name="length">The number of elements to write from the span.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of int data to the matrix at the given indices.
        /// The length of the span written must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int put(int[] idx, ReadOnlySpan<int> data, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            length = (length < 0) ? 0 : (length > data.Length) ? data.Length : length;

            if (CvType.depth(t) == CvType.CV_32S)
            {
                unsafe
                {
                    fixed (int* ptr = data)
                    {
                        return core_Mat_nPutIIdx(_nativeObj, idx, idx.Length, length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Writes a span of int data to the matrix at the specified indices, starting from the specified offset within the data span.
        /// </summary>
        /// <param name="idx">The indices in the matrix where the data will be written.</param>
        /// <param name="data">The span of int data to write to the matrix.</param>
        /// <param name="offset">The offset into the span from which to start writing data.</param>
        /// <param name="length">The number of elements to write from the span.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of int data to the matrix at the given indices, starting from the specified offset within the data span.
        /// The length of the span written must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int put(int[] idx, ReadOnlySpan<int> data, int offset, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            offset = (offset < 0) ? 0 : (offset > data.Length) ? data.Length : offset;
            length = (length < 0) ? 0 : (offset + length > data.Length) ? data.Length - offset : length;

            if (CvType.depth(t) == CvType.CV_32S)
            {
                unsafe
                {
                    fixed (int* ptr = data)
                    {
                        return core_Mat_nPutIwIdxOffset(_nativeObj, idx, idx.Length, length, offset, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        #endregion

        #region float

        /// <summary>
        /// Writes a span of float data to the matrix at the specified row and column.
        /// </summary>
        /// <param name="row">The row index in the matrix where the data will be written.</param>
        /// <param name="col">The column index in the matrix where the data will be written.</param>
        /// <param name="data">The span of float data to write to the matrix.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of float data to the matrix at the given row and column.
        /// The length of the span written must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int put(int row, int col, ReadOnlySpan<float> data)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || data.Length % CvType.channels(t) != 0)
            {
                throw new CvException(
                    "Provided data element number (" +
                    (data == null ? 0 : data.Length) +
                    ") should be multiple of the Mat channels count (" +
                    CvType.channels(t) + ")");
            }

            if (CvType.depth(t) == CvType.CV_32F)
            {
                unsafe
                {
                    fixed (float* ptr = data)
                    {
                        return core_Mat_nPutF(_nativeObj, row, col, data.Length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Writes a span of float data to the matrix at the specified row and column.
        /// </summary>
        /// <param name="row">The row index in the matrix where the data will be written.</param>
        /// <param name="col">The column index in the matrix where the data will be written.</param>
        /// <param name="data">The span of float data to write to the matrix.</param>
        /// <param name="length">The number of elements to write from the span.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of float data to the matrix at the given row and column.
        /// The length of the span written must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int put(int row, int col, ReadOnlySpan<float> data, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                    "Provided data element number (" +
                    (data == null ? 0 : length) +
                    ") should be multiple of the Mat channels count (" +
                    CvType.channels(t) + ")");
            }

            length = (length < 0) ? 0 : (length > data.Length) ? data.Length : length;

            if (CvType.depth(t) == CvType.CV_32F)
            {
                unsafe
                {
                    fixed (float* ptr = data)
                    {
                        return core_Mat_nPutF(_nativeObj, row, col, length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Writes a span of float data to the matrix at the specified row and column, starting from the specified offset within the data span.
        /// </summary>
        /// <param name="row">The row index in the matrix where the data will be written.</param>
        /// <param name="col">The column index in the matrix where the data will be written.</param>
        /// <param name="data">The span of float data to write to the matrix.</param>
        /// <param name="offset">The offset into the span from which to start writing data.</param>
        /// <param name="length">The number of elements to write from the span.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of float data to the matrix at the given row and column, starting from the specified offset within the data span.
        /// The length of the span written must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int put(int row, int col, ReadOnlySpan<float> data, int offset, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                    "Provided data element number (" +
                    (data == null ? 0 : length) +
                    ") should be multiple of the Mat channels count (" +
                    CvType.channels(t) + ")");
            }

            offset = (offset < 0) ? 0 : (offset > data.Length) ? data.Length : offset;
            length = (length < 0) ? 0 : (offset + length > data.Length) ? data.Length - offset : length;

            if (CvType.depth(t) == CvType.CV_32F)
            {
                unsafe
                {
                    fixed (float* ptr = data)
                    {
                        return core_Mat_nPutFwOffset(_nativeObj, row, col, length, offset, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Writes a span of float data to the matrix at the specified indices.
        /// </summary>
        /// <param name="idx">The indices in the matrix where the data will be written.</param>
        /// <param name="data">The span of float data to write to the matrix.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of float data to the matrix at the given indices.
        /// The length of the span written must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int put(int[] idx, ReadOnlySpan<float> data)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || data.Length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : data.Length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            if (CvType.depth(t) == CvType.CV_32F)
            {
                unsafe
                {
                    fixed (float* ptr = data)
                    {
                        return core_Mat_nPutFIdx(_nativeObj, idx, idx.Length, data.Length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Writes a span of float data to the matrix at the specified indices with a specified length.
        /// </summary>
        /// <param name="idx">The indices in the matrix where the data will be written.</param>
        /// <param name="data">The span of float data to write to the matrix.</param>
        /// <param name="length">The number of elements to write from the span.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of float data to the matrix at the given indices.
        /// The length of the span written must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int put(int[] idx, ReadOnlySpan<float> data, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            length = (length < 0) ? 0 : (length > data.Length) ? data.Length : length;

            if (CvType.depth(t) == CvType.CV_32F)
            {
                unsafe
                {
                    fixed (float* ptr = data)
                    {
                        return core_Mat_nPutFIdx(_nativeObj, idx, idx.Length, length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Writes a span of float data to the matrix at the specified indices, starting from the specified offset within the data span.
        /// </summary>
        /// <param name="idx">The indices in the matrix where the data will be written.</param>
        /// <param name="data">The span of float data to write to the matrix.</param>
        /// <param name="offset">The offset into the span from which to start writing data.</param>
        /// <param name="length">The number of elements to write from the span.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of float data to the matrix at the given indices, starting from the specified offset within the data span.
        /// The length of the span written must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int put(int[] idx, ReadOnlySpan<float> data, int offset, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            offset = (offset < 0) ? 0 : (offset > data.Length) ? data.Length : offset;
            length = (length < 0) ? 0 : (offset + length > data.Length) ? data.Length - offset : length;

            if (CvType.depth(t) == CvType.CV_32F)
            {
                unsafe
                {
                    fixed (float* ptr = data)
                    {
                        return core_Mat_nPutFwIdxOffset(_nativeObj, idx, idx.Length, length, offset, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        #endregion

        #region double

        /// <summary>
        /// Writes a span of double data to the matrix at the specified row and column, casting them to match the matrix's data type.
        /// </summary>
        /// <param name="row">The row index in the matrix where the data will be written.</param>
        /// <param name="col">The column index in the matrix where the data will be written.</param>
        /// <param name="data">The span of double data to write to the matrix.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of double data to the matrix at the given row and column.
        /// The values are automatically cast to match the matrix's data type.
        /// The number of elements written must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the data array is null, or if the number of elements is not a multiple of the matrix's channel count.
        /// </exception>
        public int put(int row, int col, ReadOnlySpan<double> data)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || data.Length % CvType.channels(t) != 0)
            {
                throw new CvException(
                    "Provided data element number (" +
                    (data == null ? 0 : data.Length) +
                    ") should be multiple of the Mat channels count (" +
                    CvType.channels(t) + ")");
            }

            unsafe
            {
                fixed (double* ptr = data)
                {
                    return core_Mat_nPutD(_nativeObj, row, col, data.Length, (IntPtr)ptr);
                }
            }
        }

        /// <summary>
        /// Writes a span of double data to the matrix at the specified row and column, casting them to match the matrix's data type.
        /// </summary>
        /// <param name="row">The row index in the matrix where the data will be written.</param>
        /// <param name="col">The column index in the matrix where the data will be written.</param>
        /// <param name="data">The span of double data to write to the matrix.</param>
        /// <param name="length">The number of elements to write from the span.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of double data to the matrix at the given row and column
        /// The values are automatically cast to match the matrix's data type.
        /// The number of elements written must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the data array is null, or if the number of elements is not a multiple of the matrix's channel count.
        /// </exception>
        public int put(int row, int col, ReadOnlySpan<double> data, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                    "Provided data element number (" +
                    (data == null ? 0 : length) +
                    ") should be multiple of the Mat channels count (" +
                    CvType.channels(t) + ")");
            }

            length = (length < 0) ? 0 : (length > data.Length) ? data.Length : length;

            unsafe
            {
                fixed (double* ptr = data)
                {
                    return core_Mat_nPutD(_nativeObj, row, col, length, (IntPtr)ptr);
                }
            }
        }

        /// <summary>
        /// Writes a span of double data to the matrix at the specified row and column, starting from the specified offset within the data array, casting them to match the matrix's data type.
        /// </summary>
        /// <param name="row">The row index in the matrix where the data will be written.</param>
        /// <param name="col">The column index in the matrix where the data will be written.</param>
        /// <param name="data">The span of double data to write to the matrix.</param>
        /// <param name="offset">The offset into the span from which to start writing data.</param>
        /// <param name="length">The number of elements to write from the span.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of double data to the matrix at the given row and column, starting from the specified offset within the data span.
        /// The values are automatically cast to match the matrix's data type.
        /// The number of elements written must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the data array is null, or if the number of elements is not a multiple of the matrix's channel count.
        /// </exception>
        public int put(int row, int col, ReadOnlySpan<double> data, int offset, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                    "Provided data element number (" +
                    (data == null ? 0 : length) +
                    ") should be multiple of the Mat channels count (" +
                    CvType.channels(t) + ")");
            }

            offset = (offset < 0) ? 0 : (offset > data.Length) ? data.Length : offset;
            length = (length < 0) ? 0 : (offset + length > data.Length) ? data.Length - offset : length;

            unsafe
            {
                fixed (double* ptr = data)
                {
                    return core_Mat_nPutDwOffset(_nativeObj, row, col, length, offset, (IntPtr)ptr);
                }
            }
        }

        /// <summary>
        /// Writes a span of double data to the matrix at the specified indices, casting them to match the matrix's data type.
        /// </summary>
        /// <param name="idx">The indices in the matrix where the data will be written.</param>
        /// <param name="data">The span of double data to write to the matrix.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of double data to the matrix at the given indices.
        /// The values are automatically cast to match the matrix's data type.
        /// The number of elements written must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the data array is null, or if the number of elements is not a multiple of the matrix's channel count.
        /// </exception>
        public int put(int[] idx, ReadOnlySpan<double> data)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || data.Length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : data.Length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            unsafe
            {
                fixed (double* ptr = data)
                {
                    return core_Mat_nPutDIdx(_nativeObj, idx, idx.Length, data.Length, (IntPtr)ptr);
                }
            }
        }

        /// <summary>
        /// Writes a span of double data to the matrix at the specified indices with a specified length, casting them to match the matrix's data type.
        /// </summary>
        /// <param name="idx">The indices in the matrix where the data will be written.</param>
        /// <param name="data">The span of double data to write to the matrix.</param>
        /// <param name="length">The number of elements to write from the span.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of double data to the matrix at the given indices.
        /// The values are automatically cast to match the matrix's data type.
        /// The number of elements written must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the data array is null, or if the number of elements is not a multiple of the matrix's channel count.
        /// </exception>
        public int put(int[] idx, ReadOnlySpan<double> data, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            length = (length < 0) ? 0 : (length > data.Length) ? data.Length : length;

            unsafe
            {
                fixed (double* ptr = data)
                {
                    return core_Mat_nPutDIdx(_nativeObj, idx, idx.Length, length, (IntPtr)ptr);
                }
            }
        }

        /// <summary>
        /// Writes a span of double data to the matrix at the specified indices, starting from the specified offset within the data span, casting them to match the matrix's data type.
        /// </summary>
        /// <param name="idx">The indices in the matrix where the data will be written.</param>
        /// <param name="data">The span of double data to write to the matrix.</param>
        /// <param name="offset">The offset into the span from which to start writing data.</param>
        /// <param name="length">The number of elements to write from the span.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of double data to the matrix at the given indices, starting from the specified offset within the data span.
        /// The values are automatically cast to match the matrix's data type.
        /// The number of elements written must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the data array is null, or if the number of elements is not a multiple of the matrix's channel count.
        /// </exception>
        public int put(int[] idx, ReadOnlySpan<double> data, int offset, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            offset = (offset < 0) ? 0 : (offset > data.Length) ? data.Length : offset;
            length = (length < 0) ? 0 : (offset + length > data.Length) ? data.Length - offset : length;

            unsafe
            {
                fixed (double* ptr = data)
                {
                    return core_Mat_nPutDwIdxOffset(_nativeObj, idx, idx.Length, length, offset, (IntPtr)ptr);
                }
            }
        }

        #endregion

        #endregion

        #region get_Span

        #region byte

        /// <summary>
        /// Reads a span of byte data from the matrix at the specified row and column.
        /// </summary>
        /// <param name="row">The row index in the matrix from which to read data.</param>
        /// <param name="col">The column index in the matrix from which to read data.</param>
        /// <param name="data">The span of byte data to store the read values.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of byte data from the matrix at the given row and column.
        /// The length of the span read must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int get(int row, int col, Span<byte> data)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || data.Length % CvType.channels(t) != 0)
            {
                throw new CvException(
                    "Provided data element number (" +
                    (data == null ? 0 : data.Length) +
                    ") should be multiple of the Mat channels count (" +
                    CvType.channels(t) + ")");
            }

            if (CvType.depth(t) == CvType.CV_8U || CvType.depth(t) == CvType.CV_8S)
            {
                unsafe
                {
                    fixed (byte* ptr = data)
                    {
                        return core_Mat_nGetB(_nativeObj, row, col, data.Length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Reads a span of byte data from the matrix at the specified row and column.
        /// </summary>
        /// <param name="row">The row index in the matrix from which to read data.</param>
        /// <param name="col">The column index in the matrix from which to read data.</param>
        /// <param name="data">The span of byte data to store the read values.</param>
        /// <param name="length">The number of elements to read.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of byte data from the matrix at the given row and column.
        /// The length of the span read must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int get(int row, int col, Span<byte> data, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                    "Provided data element number (" +
                    (data == null ? 0 : length) +
                    ") should be multiple of the Mat channels count (" +
                    CvType.channels(t) + ")");
            }

            length = (length < 0) ? 0 : (length > data.Length) ? data.Length : length;

            if (CvType.depth(t) == CvType.CV_8U || CvType.depth(t) == CvType.CV_8S)
            {
                unsafe
                {
                    fixed (byte* ptr = data)
                    {
                        return core_Mat_nGetB(_nativeObj, row, col, length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Reads a span of byte data from the matrix at the specified row and column, storing them in the data span starting at the specified offset.
        /// </summary>
        /// <param name="row">The row index in the matrix from which to read data.</param>
        /// <param name="col">The column index in the matrix from which to read data.</param>
        /// <param name="data">The span of byte data to store the read values.</param>
        /// <param name="offset">The offset within the span at which to start storing the read data.</param>
        /// <param name="length">The number of elements to read.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of byte data from the matrix at the given row and column, storing them in the data span starting at the specified offset.
        /// The length of the span read must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int get(int row, int col, Span<byte> data, int offset, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                    "Provided data element number (" +
                    (data == null ? 0 : length) +
                    ") should be multiple of the Mat channels count (" +
                    CvType.channels(t) + ")");
            }

            offset = (offset < 0) ? 0 : (offset > data.Length) ? data.Length : offset;
            length = (length < 0) ? 0 : (offset + length > data.Length) ? data.Length - offset : length;

            if (CvType.depth(t) == CvType.CV_8U || CvType.depth(t) == CvType.CV_8S)
            {
                unsafe
                {
                    fixed (byte* ptr = data)
                    {
                        return core_Mat_nGetBwOffset(_nativeObj, row, col, length, offset, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Reads a span of byte data from the matrix at the specified indices.
        /// </summary>
        /// <param name="idx">The indices in the matrix from which to read data.</param>
        /// <param name="data">The span of byte data to store the read values.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of byte data from the matrix at the given indices.
        /// The length of the span read must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int get(int[] idx, Span<byte> data)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || data.Length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : data.Length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            if (CvType.depth(t) == CvType.CV_8U || CvType.depth(t) == CvType.CV_8S)
            {
                unsafe
                {
                    fixed (byte* ptr = data)
                    {
                        return core_Mat_nGetBIdx(_nativeObj, idx, idx.Length, data.Length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Reads a span of byte data from the matrix at the specified indices.
        /// </summary>
        /// <param name="idx">The indices in the matrix from which to read data.</param>
        /// <param name="data">The span of byte data to store the read values.</param>
        /// <param name="length">The number of elements to read.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of byte data from the matrix at the given indices.
        /// The length of the span read must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int get(int[] idx, Span<byte> data, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            length = (length < 0) ? 0 : (length > data.Length) ? data.Length : length;

            if (CvType.depth(t) == CvType.CV_8U || CvType.depth(t) == CvType.CV_8S)
            {
                unsafe
                {
                    fixed (byte* ptr = data)
                    {
                        return core_Mat_nGetBIdx(_nativeObj, idx, idx.Length, length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Reads a span of byte data from the matrix at the specified indices, storing them in the data span starting at the specified offset.
        /// </summary>
        /// <param name="idx">The indices in the matrix from which to read data.</param>
        /// <param name="data">The span of byte data to store the read values.</param>
        /// <param name="offset">The offset within the span at which to start storing the read data.</param>
        /// <param name="length">The number of elements to read.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of byte data from the matrix at the given indices, storing them in the data span starting at the specified offset.
        /// The length of the span read must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int get(int[] idx, Span<byte> data, int offset, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            offset = (offset < 0) ? 0 : (offset > data.Length) ? data.Length : offset;
            length = (length < 0) ? 0 : (offset + length > data.Length) ? data.Length - offset : length;

            if (CvType.depth(t) == CvType.CV_8U || CvType.depth(t) == CvType.CV_8S)
            {
                unsafe
                {
                    fixed (byte* ptr = data)
                    {
                        return core_Mat_nGetBwIdxOffset(_nativeObj, idx, idx.Length, length, offset, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        #endregion

        #region sbyte

        /// <summary>
        /// Reads a span of sbyte data from the matrix at the specified row and column.
        /// </summary>
        /// <param name="row">The row index in the matrix from which to read data.</param>
        /// <param name="col">The column index in the matrix from which to read data.</param>
        /// <param name="data">The span of sbyte data to store the read values.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of sbyte data from the matrix at the given row and column.
        /// The length of the span read must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int get(int row, int col, Span<sbyte> data)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || data.Length % CvType.channels(t) != 0)
            {
                throw new CvException(
                    "Provided data element number (" +
                    (data == null ? 0 : data.Length) +
                    ") should be multiple of the Mat channels count (" +
                    CvType.channels(t) + ")");
            }

            if (CvType.depth(t) == CvType.CV_8U || CvType.depth(t) == CvType.CV_8S)
            {
                unsafe
                {
                    fixed (sbyte* ptr = data)
                    {
                        return core_Mat_nGetB(_nativeObj, row, col, data.Length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Reads a span of sbyte data from the matrix at the specified row and column.
        /// </summary>
        /// <param name="row">The row index in the matrix from which to read data.</param>
        /// <param name="col">The column index in the matrix from which to read data.</param>
        /// <param name="data">The span of sbyte data to store the read values.</param>
        /// <param name="length">The number of elements to read.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of sbyte data from the matrix at the given row and column.
        /// The length of the span read must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int get(int row, int col, Span<sbyte> data, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                    "Provided data element number (" +
                    (data == null ? 0 : length) +
                    ") should be multiple of the Mat channels count (" +
                    CvType.channels(t) + ")");
            }

            length = (length < 0) ? 0 : (length > data.Length) ? data.Length : length;

            if (CvType.depth(t) == CvType.CV_8U || CvType.depth(t) == CvType.CV_8S)
            {
                unsafe
                {
                    fixed (sbyte* ptr = data)
                    {
                        return core_Mat_nGetB(_nativeObj, row, col, length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Reads a span of sbyte data from the matrix at the specified row and column, storing them in the data span starting at the specified offset.
        /// </summary>
        /// <param name="row">The row index in the matrix from which to read data.</param>
        /// <param name="col">The column index in the matrix from which to read data.</param>
        /// <param name="data">The span of sbyte data to store the read values.</param>
        /// <param name="offset">The offset within the span at which to start storing the read data.</param>
        /// <param name="length">The number of elements to read.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of sbyte data from the matrix at the given row and column, storing them in the data span starting at the specified offset.
        /// The length of the span read must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int get(int row, int col, Span<sbyte> data, int offset, int length)
        {
            ThrowIfDisposed();

            if (length < 0)
            {
                length = data.Length;
            }

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                    "Provided data element number (" +
                    (data == null ? 0 : length) +
                    ") should be multiple of the Mat channels count (" +
                    CvType.channels(t) + ")");
            }

            offset = (offset < 0) ? 0 : (offset > data.Length) ? data.Length : offset;
            length = (length < 0) ? 0 : (offset + length > data.Length) ? data.Length - offset : length;

            if (CvType.depth(t) == CvType.CV_8U || CvType.depth(t) == CvType.CV_8S)
            {
                unsafe
                {
                    fixed (sbyte* ptr = data)
                    {
                        return core_Mat_nGetBwOffset(_nativeObj, row, col, length, offset, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Reads a span of sbyte data from the matrix at the specified indices.
        /// </summary>
        /// <param name="idx">The indices in the matrix from which to read data.</param>
        /// <param name="data">The span of sbyte data to store the read values.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of sbyte data from the matrix at the given indices.
        /// The length of the span read must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int get(int[] idx, Span<sbyte> data)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || data.Length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : data.Length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            if (CvType.depth(t) == CvType.CV_8U || CvType.depth(t) == CvType.CV_8S)
            {
                unsafe
                {
                    fixed (sbyte* ptr = data)
                    {
                        return core_Mat_nGetBIdx(_nativeObj, idx, idx.Length, data.Length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Reads a span of sbyte data from the matrix at the specified indices.
        /// </summary>
        /// <param name="idx">The indices in the matrix from which to read data.</param>
        /// <param name="data">The span of sbyte data to store the read values.</param>
        /// <param name="length">The number of elements to read.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of sbyte data from the matrix at the given indices.
        /// The length of the span read must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int get(int[] idx, Span<sbyte> data, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            length = (length < 0) ? 0 : (length > data.Length) ? data.Length : length;

            if (CvType.depth(t) == CvType.CV_8U || CvType.depth(t) == CvType.CV_8S)
            {
                unsafe
                {
                    fixed (sbyte* ptr = data)
                    {
                        return core_Mat_nGetBIdx(_nativeObj, idx, idx.Length, length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Reads a span of sbyte data from the matrix at the specified indices, storing them in the data span starting at the specified offset.
        /// </summary>
        /// <param name="idx">The indices in the matrix from which to read data.</param>
        /// <param name="data">The span of sbyte data to store the read values.</param>
        /// <param name="offset">The offset within the span at which to start storing the read data.</param>
        /// <param name="length">The number of elements to read.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of sbyte data from the matrix at the given indices, storing them in the data span starting at the specified offset.
        /// The length of the span read must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int get(int[] idx, Span<sbyte> data, int offset, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            offset = (offset < 0) ? 0 : (offset > data.Length) ? data.Length : offset;
            length = (length < 0) ? 0 : (offset + length > data.Length) ? data.Length - offset : length;

            if (CvType.depth(t) == CvType.CV_8U || CvType.depth(t) == CvType.CV_8S)
            {
                unsafe
                {
                    fixed (sbyte* ptr = data)
                    {
                        return core_Mat_nGetBwIdxOffset(_nativeObj, idx, idx.Length, length, offset, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        #endregion

        #region ushort

        /// <summary>
        /// Reads a span of ushort data from the matrix at the specified row and column.
        /// </summary>
        /// <param name="row">The row index in the matrix from which to read data.</param>
        /// <param name="col">The column index in the matrix from which to read data.</param>
        /// <param name="data">The span of ushort data to store the read values.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of ushort data from the matrix at the given row and column.
        /// The length of the span read must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int get(int row, int col, Span<ushort> data)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || data.Length % CvType.channels(t) != 0)
            {
                throw new CvException(
                    "Provided data element number (" +
                    (data == null ? 0 : data.Length) +
                    ") should be multiple of the Mat channels count (" +
                    CvType.channels(t) + ")");
            }

            if (CvType.depth(t) == CvType.CV_16U || CvType.depth(t) == CvType.CV_16S)
            {
                unsafe
                {
                    fixed (ushort* ptr = data)
                    {
                        return core_Mat_nGetS(_nativeObj, row, col, data.Length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Reads a span of ushort data from the matrix at the specified row and column.
        /// </summary>
        /// <param name="row">The row index in the matrix from which to read data.</param>
        /// <param name="col">The column index in the matrix from which to read data.</param>
        /// <param name="data">The span of ushort data to store the read values.</param>
        /// <param name="length">The number of elements to read.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of ushort data from the matrix at the given row and column.
        /// The length of the span read must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int get(int row, int col, Span<ushort> data, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                    "Provided data element number (" +
                    (data == null ? 0 : length) +
                    ") should be multiple of the Mat channels count (" +
                    CvType.channels(t) + ")");
            }

            length = (length < 0) ? 0 : (length > data.Length) ? data.Length : length;

            if (CvType.depth(t) == CvType.CV_16U || CvType.depth(t) == CvType.CV_16S)
            {
                unsafe
                {
                    fixed (ushort* ptr = data)
                    {
                        return core_Mat_nGetS(_nativeObj, row, col, length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Reads a span of ushort data from the matrix at the specified row and column, storing them in the data span starting at the specified offset.
        /// </summary>
        /// <param name="row">The row index in the matrix from which to read data.</param>
        /// <param name="col">The column index in the matrix from which to read data.</param>
        /// <param name="data">The span of ushort data to store the read values.</param>
        /// <param name="offset">The offset within the span at which to start storing the read data.</param>
        /// <param name="length">The number of elements to read.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of ushort data from the matrix at the given row and column, storing them in the data span starting at the specified offset.
        /// The length of the span read must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int get(int row, int col, Span<ushort> data, int offset, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                    "Provided data element number (" +
                    (data == null ? 0 : length) +
                    ") should be multiple of the Mat channels count (" +
                    CvType.channels(t) + ")");
            }

            offset = (offset < 0) ? 0 : (offset > data.Length) ? data.Length : offset;
            length = (length < 0) ? 0 : (offset + length > data.Length) ? data.Length - offset : length;

            if (CvType.depth(t) == CvType.CV_16U || CvType.depth(t) == CvType.CV_16S)
            {
                unsafe
                {
                    fixed (ushort* ptr = data)
                    {
                        return core_Mat_nGetSwOffset(_nativeObj, row, col, length, offset, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Reads a ushort of byte data from the matrix at the specified indices.
        /// </summary>
        /// <param name="idx">The indices in the matrix from which to read data.</param>
        /// <param name="data">The span of ushort data to store the read values.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of ushort data from the matrix at the given indices.
        /// The length of the span read must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int get(int[] idx, Span<ushort> data)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || data.Length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : data.Length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            if (CvType.depth(t) == CvType.CV_16U || CvType.depth(t) == CvType.CV_16S)
            {
                unsafe
                {
                    fixed (ushort* ptr = data)
                    {
                        return core_Mat_nGetSIdx(_nativeObj, idx, idx.Length, data.Length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Reads a span of ushort data from the matrix at the specified indices.
        /// </summary>
        /// <param name="idx">The indices in the matrix from which to read data.</param>
        /// <param name="data">The span of ushort data to store the read values.</param>
        /// <param name="length">The number of elements to read.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of ushort data from the matrix at the given indices.
        /// The length of the span read must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int get(int[] idx, Span<ushort> data, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            length = (length < 0) ? 0 : (length > data.Length) ? data.Length : length;

            if (CvType.depth(t) == CvType.CV_16U || CvType.depth(t) == CvType.CV_16S)
            {
                unsafe
                {
                    fixed (ushort* ptr = data)
                    {
                        return core_Mat_nGetSIdx(_nativeObj, idx, idx.Length, length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Reads a span of ushort data from the matrix at the specified indices, storing them in the data span starting at the specified offset.
        /// </summary>
        /// <param name="idx">The indices in the matrix from which to read data.</param>
        /// <param name="data">The span of ushort data to store the read values.</param>
        /// <param name="offset">The offset within the span at which to start storing the read data.</param>
        /// <param name="length">The number of elements to read.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of ushort data from the matrix at the given indices, storing them in the data span starting at the specified offset.
        /// The length of the span read must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int get(int[] idx, Span<ushort> data, int offset, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            offset = (offset < 0) ? 0 : (offset > data.Length) ? data.Length : offset;
            length = (length < 0) ? 0 : (offset + length > data.Length) ? data.Length - offset : length;

            if (CvType.depth(t) == CvType.CV_16U || CvType.depth(t) == CvType.CV_16S)
            {
                unsafe
                {
                    fixed (ushort* ptr = data)
                    {
                        return core_Mat_nGetSwIdxOffset(_nativeObj, idx, idx.Length, length, offset, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        #endregion

        #region short

        /// <summary>
        /// Reads a span of short data from the matrix at the specified row and column.
        /// </summary>
        /// <param name="row">The row index in the matrix from which to read data.</param>
        /// <param name="col">The column index in the matrix from which to read data.</param>
        /// <param name="data">The span of short data to store the read values.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of short data from the matrix at the given row and column.
        /// The length of the span read must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int get(int row, int col, Span<short> data)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || data.Length % CvType.channels(t) != 0)
            {
                throw new CvException(
                    "Provided data element number (" +
                    (data == null ? 0 : data.Length) +
                    ") should be multiple of the Mat channels count (" +
                    CvType.channels(t) + ")");
            }

            if (CvType.depth(t) == CvType.CV_16U || CvType.depth(t) == CvType.CV_16S)
            {
                unsafe
                {
                    fixed (short* ptr = data)
                    {
                        return core_Mat_nGetS(_nativeObj, row, col, data.Length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Reads a span of short data from the matrix at the specified row and column.
        /// </summary>
        /// <param name="row">The row index in the matrix from which to read data.</param>
        /// <param name="col">The column index in the matrix from which to read data.</param>
        /// <param name="data">The span of short data to store the read values.</param>
        /// <param name="length">The number of elements to read.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of short data from the matrix at the given row and column.
        /// The length of the span read must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int get(int row, int col, Span<short> data, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                    "Provided data element number (" +
                    (data == null ? 0 : length) +
                    ") should be multiple of the Mat channels count (" +
                    CvType.channels(t) + ")");
            }

            length = (length < 0) ? 0 : (length > data.Length) ? data.Length : length;

            if (CvType.depth(t) == CvType.CV_16U || CvType.depth(t) == CvType.CV_16S)
            {
                unsafe
                {
                    fixed (short* ptr = data)
                    {
                        return core_Mat_nGetS(_nativeObj, row, col, length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Reads a span of short data from the matrix at the specified row and column, storing them in the data span starting at the specified offset.
        /// </summary>
        /// <param name="row">The row index in the matrix from which to read data.</param>
        /// <param name="col">The column index in the matrix from which to read data.</param>
        /// <param name="data">The span of short data to store the read values.</param>
        /// <param name="offset">The offset within the span at which to start storing the read data.</param>
        /// <param name="length">The number of elements to read.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of short data from the matrix at the given row and column, storing them in the data span starting at the specified offset.
        /// The length of the span read must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int get(int row, int col, Span<short> data, int offset, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                    "Provided data element number (" +
                    (data == null ? 0 : length) +
                    ") should be multiple of the Mat channels count (" +
                    CvType.channels(t) + ")");
            }

            offset = (offset < 0) ? 0 : (offset > data.Length) ? data.Length : offset;
            length = (length < 0) ? 0 : (offset + length > data.Length) ? data.Length - offset : length;

            if (CvType.depth(t) == CvType.CV_16U || CvType.depth(t) == CvType.CV_16S)
            {
                unsafe
                {
                    fixed (short* ptr = data)
                    {
                        return core_Mat_nGetSwOffset(_nativeObj, row, col, length, offset, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Reads a span of short data from the matrix at the specified indices.
        /// </summary>
        /// <param name="idx">The indices in the matrix from which to read data.</param>
        /// <param name="data">The span of short data to store the read values.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of short data from the matrix at the given indices.
        /// The length of the span read must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int get(int[] idx, Span<short> data)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || data.Length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : data.Length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            if (CvType.depth(t) == CvType.CV_16U || CvType.depth(t) == CvType.CV_16S)
            {
                unsafe
                {
                    fixed (short* ptr = data)
                    {
                        return core_Mat_nGetSIdx(_nativeObj, idx, idx.Length, data.Length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Reads a span of short data from the matrix at the specified indices.
        /// </summary>
        /// <param name="idx">The indices in the matrix from which to read data.</param>
        /// <param name="data">The span of short data to store the read values.</param>
        /// <param name="length">The number of elements to read.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of short data from the matrix at the given indices.
        /// The length of the span read must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int get(int[] idx, Span<short> data, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            length = (length < 0) ? 0 : (length > data.Length) ? data.Length : length;

            if (CvType.depth(t) == CvType.CV_16U || CvType.depth(t) == CvType.CV_16S)
            {
                unsafe
                {
                    fixed (short* ptr = data)
                    {
                        return core_Mat_nGetSIdx(_nativeObj, idx, idx.Length, length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Reads a span of short data from the matrix at the specified indices, storing them in the data span starting at the specified offset.
        /// </summary>
        /// <param name="idx">The indices in the matrix from which to read data.</param>
        /// <param name="data">The span of short data to store the read values.</param>
        /// <param name="offset">The offset within the span at which to start storing the read data.</param>
        /// <param name="length">The number of elements to read.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of short data from the matrix at the given indices, storing them in the data span starting at the specified offset.
        /// The length of the span read must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int get(int[] idx, Span<short> data, int offset, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            offset = (offset < 0) ? 0 : (offset > data.Length) ? data.Length : offset;
            length = (length < 0) ? 0 : (offset + length > data.Length) ? data.Length - offset : length;

            if (CvType.depth(t) == CvType.CV_16U || CvType.depth(t) == CvType.CV_16S)
            {
                unsafe
                {
                    fixed (short* ptr = data)
                    {
                        return core_Mat_nGetSwIdxOffset(_nativeObj, idx, idx.Length, length, offset, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        #endregion

        #region int

        /// <summary>
        /// Reads a span of int data from the matrix at the specified row and column.
        /// </summary>
        /// <param name="row">The row index in the matrix from which to read data.</param>
        /// <param name="col">The column index in the matrix from which to read data.</param>
        /// <param name="data">The span of int data to store the read values.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of int data from the matrix at the given row and column.
        /// The length of the span read must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int get(int row, int col, Span<int> data)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || data.Length % CvType.channels(t) != 0)
            {
                throw new CvException(
                    "Provided data element number (" +
                    (data == null ? 0 : data.Length) +
                    ") should be multiple of the Mat channels count (" +
                    CvType.channels(t) + ")");
            }

            if (CvType.depth(t) == CvType.CV_32S)
            {
                unsafe
                {
                    fixed (int* ptr = data)
                    {
                        return core_Mat_nGetI(_nativeObj, row, col, data.Length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Reads a span of int data from the matrix at the specified row and column.
        /// </summary>
        /// <param name="row">The row index in the matrix from which to read data.</param>
        /// <param name="col">The column index in the matrix from which to read data.</param>
        /// <param name="data">The span of int data to store the read values.</param>
        /// <param name="length">The number of elements to read.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of int data from the matrix at the given row and column.
        /// The length of the span read must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int get(int row, int col, Span<int> data, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                    "Provided data element number (" +
                    (data == null ? 0 : length) +
                    ") should be multiple of the Mat channels count (" +
                    CvType.channels(t) + ")");
            }

            length = (length < 0) ? 0 : (length > data.Length) ? data.Length : length;

            if (CvType.depth(t) == CvType.CV_32S)
            {
                unsafe
                {
                    fixed (int* ptr = data)
                    {
                        return core_Mat_nGetI(_nativeObj, row, col, length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Reads a span of int data from the matrix at the specified row and column, storing them in the data span starting at the specified offset.
        /// </summary>
        /// <param name="row">The row index in the matrix from which to read data.</param>
        /// <param name="col">The column index in the matrix from which to read data.</param>
        /// <param name="data">The span of int data to store the read values.</param>
        /// <param name="offset">The offset within the span at which to start storing the read data.</param>
        /// <param name="length">The number of elements to read.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of int data from the matrix at the given row and column, storing them in the data span starting at the specified offset.
        /// The length of the span read must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int get(int row, int col, Span<int> data, int offset, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                    "Provided data element number (" +
                    (data == null ? 0 : length) +
                    ") should be multiple of the Mat channels count (" +
                    CvType.channels(t) + ")");
            }

            offset = (offset < 0) ? 0 : (offset > data.Length) ? data.Length : offset;
            length = (length < 0) ? 0 : (offset + length > data.Length) ? data.Length - offset : length;

            if (CvType.depth(t) == CvType.CV_32S)
            {
                unsafe
                {
                    fixed (int* ptr = data)
                    {
                        return core_Mat_nGetIwOffset(_nativeObj, row, col, length, offset, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Reads a span of int data from the matrix at the specified indices.
        /// </summary>
        /// <param name="idx">The indices in the matrix from which to read data.</param>
        /// <param name="data">The span of int data to store the read values.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of int data from the matrix at the given indices.
        /// The length of the span read must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int get(int[] idx, Span<int> data)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || data.Length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : data.Length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            if (CvType.depth(t) == CvType.CV_32S)
            {
                unsafe
                {
                    fixed (int* ptr = data)
                    {
                        return core_Mat_nGetIIdx(_nativeObj, idx, idx.Length, data.Length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Reads a span of int data from the matrix at the specified indices.
        /// </summary>
        /// <param name="idx">The indices in the matrix from which to read data.</param>
        /// <param name="data">The span of int data to store the read values.</param>
        /// <param name="length">The number of elements to read.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of int data from the matrix at the given indices.
        /// The length of the span read must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int get(int[] idx, Span<int> data, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            length = (length < 0) ? 0 : (length > data.Length) ? data.Length : length;

            if (CvType.depth(t) == CvType.CV_32S)
            {
                unsafe
                {
                    fixed (int* ptr = data)
                    {
                        return core_Mat_nGetIIdx(_nativeObj, idx, idx.Length, length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Reads a span of int data from the matrix at the specified indices, storing them in the data span starting at the specified offset.
        /// </summary>
        /// <param name="idx">The indices in the matrix from which to read data.</param>
        /// <param name="data">The span of int data to store the read values.</param>
        /// <param name="offset">The offset within the span at which to start storing the read data.</param>
        /// <param name="length">The number of elements to read.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of int data from the matrix at the given indices, storing them in the data span starting at the specified offset.
        /// The length of the span read must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int get(int[] idx, Span<int> data, int offset, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            offset = (offset < 0) ? 0 : (offset > data.Length) ? data.Length : offset;
            length = (length < 0) ? 0 : (offset + length > data.Length) ? data.Length - offset : length;

            if (CvType.depth(t) == CvType.CV_32S)
            {
                unsafe
                {
                    fixed (int* ptr = data)
                    {
                        return core_Mat_nGetIwIdxOffset(_nativeObj, idx, idx.Length, length, offset, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        #endregion

        #region float

        /// <summary>
        /// Reads a span of float data from the matrix at the specified row and column.
        /// </summary>
        /// <param name="row">The row index in the matrix from which to read data.</param>
        /// <param name="col">The column index in the matrix from which to read data.</param>
        /// <param name="data">The span of float data to store the read values.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of float data from the matrix at the given row and column.
        /// The length of the span read must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int get(int row, int col, Span<float> data)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || data.Length % CvType.channels(t) != 0)
            {
                throw new CvException(
                    "Provided data element number (" +
                    (data == null ? 0 : data.Length) +
                    ") should be multiple of the Mat channels count (" +
                    CvType.channels(t) + ")");
            }

            if (CvType.depth(t) == CvType.CV_32F)
            {
                unsafe
                {
                    fixed (float* ptr = data)
                    {
                        return core_Mat_nGetF(_nativeObj, row, col, data.Length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Reads a span of float data from the matrix at the specified row and column.
        /// </summary>
        /// <param name="row">The row index in the matrix from which to read data.</param>
        /// <param name="col">The column index in the matrix from which to read data.</param>
        /// <param name="data">The span of float data to store the read values.</param>
        /// <param name="length">The number of elements to read.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of float data from the matrix at the given row and column.
        /// The length of the span read must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int get(int row, int col, Span<float> data, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                    "Provided data element number (" +
                    (data == null ? 0 : length) +
                    ") should be multiple of the Mat channels count (" +
                    CvType.channels(t) + ")");
            }

            length = (length < 0) ? 0 : (length > data.Length) ? data.Length : length;

            if (CvType.depth(t) == CvType.CV_32F)
            {
                unsafe
                {
                    fixed (float* ptr = data)
                    {
                        return core_Mat_nGetF(_nativeObj, row, col, length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Reads a span of float data from the matrix at the specified row and column, storing them in the data span starting at the specified offset.
        /// </summary>
        /// <param name="row">The row index in the matrix from which to read data.</param>
        /// <param name="col">The column index in the matrix from which to read data.</param>
        /// <param name="data">The span of float data to store the read values.</param>
        /// <param name="offset">The offset within the span at which to start storing the read data.</param>
        /// <param name="length">The number of elements to read.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of float data from the matrix at the given row and column, storing them in the data span starting at the specified offset.
        /// The length of the span read must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int get(int row, int col, Span<float> data, int offset, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                    "Provided data element number (" +
                    (data == null ? 0 : length) +
                    ") should be multiple of the Mat channels count (" +
                    CvType.channels(t) + ")");
            }

            offset = (offset < 0) ? 0 : (offset > data.Length) ? data.Length : offset;
            length = (length < 0) ? 0 : (offset + length > data.Length) ? data.Length - offset : length;

            if (CvType.depth(t) == CvType.CV_32F)
            {
                unsafe
                {
                    fixed (float* ptr = data)
                    {
                        return core_Mat_nGetFwOffset(_nativeObj, row, col, length, offset, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Reads a span of float data from the matrix at the specified indices.
        /// </summary>
        /// <param name="idx">The indices in the matrix from which to read data.</param>
        /// <param name="data">The span of float data to store the read values.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of float data from the matrix at the given indices.
        /// The length of the span read must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int get(int[] idx, Span<float> data)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || data.Length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : data.Length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            if (CvType.depth(t) == CvType.CV_32F)
            {
                unsafe
                {
                    fixed (float* ptr = data)
                    {
                        return core_Mat_nGetFIdx(_nativeObj, idx, idx.Length, data.Length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Reads a span of float data from the matrix at the specified indices.
        /// </summary>
        /// <param name="idx">The indices in the matrix from which to read data.</param>
        /// <param name="data">The span of float data to store the read values.</param>
        /// <param name="length">The number of elements to read.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of float data from the matrix at the given indices.
        /// The length of the span read must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int get(int[] idx, Span<float> data, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            length = (length < 0) ? 0 : (length > data.Length) ? data.Length : length;

            if (CvType.depth(t) == CvType.CV_32F)
            {
                unsafe
                {
                    fixed (float* ptr = data)
                    {
                        return core_Mat_nGetFIdx(_nativeObj, idx, idx.Length, length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Reads a span of float data from the matrix at the specified indices, storing them in the data span starting at the specified offset.
        /// </summary>
        /// <param name="idx">The indices in the matrix from which to read data.</param>
        /// <param name="data">The span of float data to store the read values.</param>
        /// <param name="offset">The offset within the span at which to start storing the read data.</param>
        /// <param name="length">The number of elements to read.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of float data from the matrix at the given indices, storing them in the data span starting at the specified offset.
        /// The length of the span read must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int get(int[] idx, Span<float> data, int offset, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            offset = (offset < 0) ? 0 : (offset > data.Length) ? data.Length : offset;
            length = (length < 0) ? 0 : (offset + length > data.Length) ? data.Length - offset : length;

            if (CvType.depth(t) == CvType.CV_32F)
            {
                unsafe
                {
                    fixed (float* ptr = data)
                    {
                        return core_Mat_nGetFwIdxOffset(_nativeObj, idx, idx.Length, length, offset, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        #endregion

        #region double

        /// <summary>
        /// Reads a span of double data from the matrix at the specified row and column.
        /// </summary>
        /// <param name="row">The row index in the matrix from which to read data.</param>
        /// <param name="col">The column index in the matrix from which to read data.</param>
        /// <param name="data">The span of double data to store the read values.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of double data from the matrix at the given row and column.
        /// The length of the span read must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int get(int row, int col, Span<double> data)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || data.Length % CvType.channels(t) != 0)
            {
                throw new CvException(
                    "Provided data element number (" +
                    (data == null ? 0 : data.Length) +
                    ") should be multiple of the Mat channels count (" +
                    CvType.channels(t) + ")");
            }

            if (CvType.depth(t) == CvType.CV_64F)
            {
                unsafe
                {
                    fixed (double* ptr = data)
                    {
                        return core_Mat_nGetD(_nativeObj, row, col, data.Length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Reads a span of double data from the matrix at the specified row and column.
        /// </summary>
        /// <param name="row">The row index in the matrix from which to read data.</param>
        /// <param name="col">The column index in the matrix from which to read data.</param>
        /// <param name="data">The span of double data to store the read values.</param>
        /// <param name="length">The number of elements to read.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of double data from the matrix at the given row and column.
        /// The length of the span read must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int get(int row, int col, Span<double> data, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                    "Provided data element number (" +
                    (data == null ? 0 : length) +
                    ") should be multiple of the Mat channels count (" +
                    CvType.channels(t) + ")");
            }

            length = (length < 0) ? 0 : (length > data.Length) ? data.Length : length;

            if (CvType.depth(t) == CvType.CV_64F)
            {
                unsafe
                {
                    fixed (double* ptr = data)
                    {
                        return core_Mat_nGetD(_nativeObj, row, col, length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Reads a span of double data from the matrix at the specified row and column, storing them in the data span starting at the specified offset.
        /// </summary>
        /// <param name="row">The row index in the matrix from which to read data.</param>
        /// <param name="col">The column index in the matrix from which to read data.</param>
        /// <param name="data">The span of double data to store the read values.</param>
        /// <param name="offset">The offset within the span at which to start storing the read data.</param>
        /// <param name="length">The number of elements to read.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of double data from the matrix at the given row and column, storing them in the data span starting at the specified offset.
        /// The length of the span read must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int get(int row, int col, Span<double> data, int offset, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                    "Provided data element number (" +
                    (data == null ? 0 : length) +
                    ") should be multiple of the Mat channels count (" +
                    CvType.channels(t) + ")");
            }

            offset = (offset < 0) ? 0 : (offset > data.Length) ? data.Length : offset;
            length = (length < 0) ? 0 : (offset + length > data.Length) ? data.Length - offset : length;

            if (CvType.depth(t) == CvType.CV_64F)
            {
                unsafe
                {
                    fixed (double* ptr = data)
                    {
                        return core_Mat_nGetDwOffset(_nativeObj, row, col, length, offset, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Reads a span of double data from the matrix at the specified indices.
        /// </summary>
        /// <param name="idx">The indices in the matrix from which to read data.</param>
        /// <param name="data">The span of double data to store the read values.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of double data from the matrix at the given indices.
        /// The length of the span read must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int get(int[] idx, Span<double> data)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || data.Length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : data.Length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            if (CvType.depth(t) == CvType.CV_64F)
            {
                unsafe
                {
                    fixed (double* ptr = data)
                    {
                        return core_Mat_nGetDIdx(_nativeObj, idx, idx.Length, data.Length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Reads a span of double data from the matrix at the specified indices.
        /// </summary>
        /// <param name="idx">The indices in the matrix from which to read data.</param>
        /// <param name="data">The span of double data to store the read values.</param>
        /// <param name="length">The number of elements to read.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of double data from the matrix at the given indices.
        /// The length of the span read must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int get(int[] idx, Span<double> data, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            length = (length < 0) ? 0 : (length > data.Length) ? data.Length : length;

            if (CvType.depth(t) == CvType.CV_64F)
            {
                unsafe
                {
                    fixed (double* ptr = data)
                    {
                        return core_Mat_nGetDIdx(_nativeObj, idx, idx.Length, length, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        /// <summary>
        /// Reads a span of double data from the matrix at the specified indices, storing them in the data span starting at the specified offset.
        /// </summary>
        /// <param name="idx">The indices in the matrix from which to read data.</param>
        /// <param name="data">The span of double data to store the read values.</param>
        /// <param name="offset">The offset within the span at which to start storing the read data.</param>
        /// <param name="length">The number of elements to read.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of double data from the matrix at the given indices, storing them in the data span starting at the specified offset.
        /// The length of the span read must be a multiple of the matrix's channel count.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the length of the provided span is not a multiple of the matrix's channel count,
        /// or if the matrix's data type is not compatible.
        /// </exception>
        public int get(int[] idx, Span<double> data, int offset, int length)
        {
            ThrowIfDisposed();

            int t = type();
            if (data == null || length % CvType.channels(t) != 0)
            {
                throw new CvException(
                        "Provided data element number (" +
                                (data == null ? 0 : length) +
                                ") should be multiple of the Mat channels count (" +
                                CvType.channels(t) + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            offset = (offset < 0) ? 0 : (offset > data.Length) ? data.Length : offset;
            length = (length < 0) ? 0 : (offset + length > data.Length) ? data.Length - offset : length;

            if (CvType.depth(t) == CvType.CV_64F)
            {
                unsafe
                {
                    fixed (double* ptr = data)
                    {
                        return core_Mat_nGetDwIdxOffset(_nativeObj, idx, idx.Length, length, offset, (IntPtr)ptr);
                    }
                }
            }
            throw new CvException("Mat data type is not compatible: " + t);

        }

        #endregion

        #endregion

        #region put_Span_T

        /// <summary>
        /// Writes a span of type <typeparamref name="T"/> to the matrix at the specified row and column.
        /// </summary>
        /// <typeparam name="T">The unmanaged type of the data to be written.</typeparam>
        /// <param name="row">The row index in the matrix where the data will be written.</param>
        /// <param name="col">The column index in the matrix where the data will be written.</param>
        /// <param name="data">The span of type <typeparamref name="T"/> to write to the matrix.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of type <typeparamref name="T"/> to the matrix at the given row and column.
        /// The size of the type <typeparamref name="T"/> must be compatible with the matrix element size.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the size of the provided type <typeparamref name="T"/> is not compatible
        /// with the matrix element size.
        /// </exception>
        public int put<T>(int row, int col, ReadOnlySpan<T> data) where T : unmanaged
        {
            ThrowIfDisposed();

            int sizeof_T = SizeofT<T>();
            if (data == null || (int)elemSize() % sizeof_T != 0)
            {
                throw new CvException(
                    "Provided data element size (" +
                    (data == null ? 0 : sizeof_T) +
                    ") should be multiple of the Mat element size (" +
                    elemSize() + ")");
            }

            int sizeof_MatDepth = (int)elemSize1();
            var core_Mat_nPutNFunc = core_Mat_nPutNFuncOfMatDepth(CvType.depth(type()));

            unsafe
            {
                fixed (T* ptr = data)
                {
                    return core_Mat_nPutNFunc(_nativeObj, row, col, data.Length * sizeof_T / sizeof_MatDepth, (IntPtr)ptr);
                }
            }
        }

        /// <summary>
        /// Writes a span of type <typeparamref name="T"/> to the matrix at the specified row and column.
        /// </summary>
        /// <typeparam name="T">The unmanaged type of the data to be written.</typeparam>
        /// <param name="row">The row index in the matrix where the data will be written.</param>
        /// <param name="col">The column index in the matrix where the data will be written.</param>
        /// <param name="data">The span of type <typeparamref name="T"/> to write to the matrix.</param>
        /// <param name="length">The number of elements to write from the span.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes a specified span of type <typeparamref name="T"/> to the matrix at the given row and column.
        /// The size of the type <typeparamref name="T"/> must be compatible with the matrix element size.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the size of the provided type <typeparamref name="T"/> is not compatible with the matrix element size.
        /// </exception>
        public int put<T>(int row, int col, ReadOnlySpan<T> data, int length) where T : unmanaged
        {
            ThrowIfDisposed();

            int sizeof_T = SizeofT<T>();
            if (data == null || (int)elemSize() % sizeof_T != 0)
            {
                throw new CvException(
                    "Provided data element size (" +
                    (data == null ? 0 : sizeof_T) +
                    ") should be multiple of the Mat element size (" +
                    elemSize() + ")");
            }

            length = (length < 0) ? 0 : (length > data.Length) ? data.Length : length;

            int sizeof_MatDepth = (int)elemSize1();
            var core_Mat_nPutNFunc = core_Mat_nPutNFuncOfMatDepth(CvType.depth(type()));

            unsafe
            {
                fixed (T* ptr = data)
                {
                    return core_Mat_nPutNFunc(_nativeObj, row, col, length * sizeof_T / sizeof_MatDepth, (IntPtr)ptr);
                }
            }
        }

        /// <summary>
        /// Writes a span of type <typeparamref name="T"/> to the matrix at the specified row and column, starting from the specified offset within the data span.
        /// </summary>
        /// <typeparam name="T">The unmanaged type of the data to be written.</typeparam>
        /// <param name="row">The row index in the matrix where the data will be written.</param>
        /// <param name="col">The column index in the matrix where the data will be written.</param>
        /// <param name="data">The span of type <typeparamref name="T"/> to write to the matrix.</param>
        /// <param name="offset">The offset in the data span from which to start writing elements.</param>
        /// <param name="length">The number of elements to write from the span.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes a specified span of type <typeparamref name="T"/> to the matrix at the given row and column, starting from the specified offset within the data span.
        /// The size of the type <typeparamref name="T"/> must be compatible with the matrix element size.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the size of the provided type <typeparamref name="T"/> is not compatible with the matrix element size.
        /// </exception>
        public int put<T>(int row, int col, ReadOnlySpan<T> data, int offset, int length) where T : unmanaged
        {
            ThrowIfDisposed();

            int sizeof_T = SizeofT<T>();
            if (data == null || (int)elemSize() % sizeof_T != 0)
            {
                throw new CvException(
                    "Provided data element size (" +
                    (data == null ? 0 : sizeof_T) +
                    ") should be multiple of the Mat element size (" +
                    elemSize() + ")");
            }

            offset = (offset < 0) ? 0 : (offset > data.Length) ? data.Length : offset;
            length = (length < 0) ? 0 : (offset + length > data.Length) ? data.Length - offset : length;

            int sizeof_MatDepth = (int)elemSize1();
            var core_Mat_nPutNwOffsetFunc = core_Mat_nPutNwOffsetFuncOfMatDepth(CvType.depth(type()));

            unsafe
            {
                fixed (T* ptr = data)
                {
                    return core_Mat_nPutNwOffsetFunc(_nativeObj, row, col, length * sizeof_T / sizeof_MatDepth, offset * sizeof_T / sizeof_MatDepth, (IntPtr)ptr);
                }
            }
        }

        /// <summary>
        /// Writes a span of type <typeparamref name="T"/> to the matrix at the specified indices.
        /// </summary>
        /// <typeparam name="T">The unmanaged type of the data to be written.</typeparam>
        /// <param name="idx">The indices in the matrix where the data will be written.</param>
        /// <param name="data">The span of type <typeparamref name="T"/> to write to the matrix.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes the specified span of type <typeparamref name="T"/> to the matrix at the given indices.
        /// The size of the type <typeparamref name="T"/> must be compatible with the matrix element size.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the size of the provided type <typeparamref name="T"/> is not compatible
        /// with the matrix element size.
        /// </exception>
        public int put<T>(int[] idx, ReadOnlySpan<T> data) where T : unmanaged
        {
            ThrowIfDisposed();

            int sizeof_T = SizeofT<T>();
            if (data == null || (int)elemSize() % sizeof_T != 0)
            {
                throw new CvException(
                    "Provided data element size (" +
                    (data == null ? 0 : sizeof_T) +
                    ") should be multiple of the Mat element size (" +
                    elemSize() + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            int sizeof_MatDepth = (int)elemSize1();
            var core_Mat_nPutNIdxFunc = core_Mat_nPutNIdxFuncOfMatDepth(CvType.depth(type()));

            unsafe
            {
                fixed (T* ptr = data)
                {
                    return core_Mat_nPutNIdxFunc(_nativeObj, idx, idx.Length, data.Length * sizeof_T / sizeof_MatDepth, (IntPtr)ptr);
                }
            }
        }

        /// <summary>
        /// Writes a span of type <typeparamref name="T"/> to the matrix at the specified indices.
        /// </summary>
        /// <typeparam name="T">The unmanaged type of the data to be written.</typeparam>
        /// <param name="idx">The indices in the matrix where the data will be written.</param>
        /// <param name="data">The span of type <typeparamref name="T"/> to write to the matrix.</param>
        /// <param name="length">The number of elements to write from the span.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes a specified span of type <typeparamref name="T"/> to the matrix at the given indices.
        /// The size of the type <typeparamref name="T"/> must be compatible with the matrix element size.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the size of the provided type <typeparamref name="T"/> is not compatible with the matrix element size.
        /// </exception>
        public int put<T>(int[] idx, ReadOnlySpan<T> data, int length) where T : unmanaged
        {
            ThrowIfDisposed();

            int sizeof_T = SizeofT<T>();
            if (data == null || (int)elemSize() % sizeof_T != 0)
            {
                throw new CvException(
                    "Provided data element size (" +
                    (data == null ? 0 : sizeof_T) +
                    ") should be multiple of the Mat element size (" +
                    elemSize() + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            length = (length < 0) ? 0 : (length > data.Length) ? data.Length : length;

            int sizeof_MatDepth = (int)elemSize1();
            var core_Mat_nPutNIdxFunc = core_Mat_nPutNIdxFuncOfMatDepth(CvType.depth(type()));

            unsafe
            {
                fixed (T* ptr = data)
                {
                    return core_Mat_nPutNIdxFunc(_nativeObj, idx, idx.Length, length * sizeof_T / sizeof_MatDepth, (IntPtr)ptr);
                }
            }
        }

        /// <summary>
        /// Writes a span of type <typeparamref name="T"/> to the matrix at the specified indices, starting from the specified offset within the data span.
        /// </summary>
        /// <typeparam name="T">The unmanaged type of the data to be written.</typeparam>
        /// <param name="idx">The indices in the matrix where the data will be written.</param>
        /// <param name="data">The span of type <typeparamref name="T"/> to write to the matrix.</param>
        /// <param name="offset">The offset in the data span from which to start writing elements.</param>
        /// <param name="length">The number of elements to write from the span.</param>
        /// <returns>The number of elements successfully written to the matrix.</returns>
        /// <remarks>
        /// This method writes a specified span of type <typeparamref name="T"/> to the matrix at the given indices, starting from the specified offset within the data span.
        /// The size of the type <typeparamref name="T"/> must be compatible with the matrix element size.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the size of the provided type <typeparamref name="T"/> is not compatible with the matrix element size.
        /// </exception>
        public int put<T>(int[] idx, ReadOnlySpan<T> data, int offset, int length) where T : unmanaged
        {
            ThrowIfDisposed();

            int sizeof_T = SizeofT<T>();
            if (data == null || (int)elemSize() % sizeof_T != 0)
            {
                throw new CvException(
                    "Provided data element size (" +
                    (data == null ? 0 : sizeof_T) +
                    ") should be multiple of the Mat element size (" +
                    elemSize() + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            offset = (offset < 0) ? 0 : (offset > data.Length) ? data.Length : offset;
            length = (length < 0) ? 0 : (offset + length > data.Length) ? data.Length - offset : length;

            int sizeof_MatDepth = (int)elemSize1();
            var core_Mat_nPutNwIdxOffsetFunc = core_Mat_nPutNwIdxOffsetFuncOfMatDepth(CvType.depth(type()));

            unsafe
            {
                fixed (T* ptr = data)
                {
                    return core_Mat_nPutNwIdxOffsetFunc(_nativeObj, idx, idx.Length, length * sizeof_T / sizeof_MatDepth, offset * sizeof_T / sizeof_MatDepth, (IntPtr)ptr);
                }
            }
        }

        #endregion

        #region get_Span_T

        /// <summary>
        /// Reads a span of type <typeparamref name="T"/> from the matrix at the specified row and column.
        /// </summary>
        /// <typeparam name="T">The unmanaged type of the data to be read.</typeparam>
        /// <param name="row">The row index in the matrix from which to read data.</param>
        /// <param name="col">The column index in the matrix from which to read data.</param>
        /// <param name="data">The span of type <typeparamref name="T"/> to store the read values.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of type <typeparamref name="T"/> from the matrix at the given row and column.
        /// The size of the type <typeparamref name="T"/> must be compatible with the matrix element size.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the size of the provided type <typeparamref name="T"/> is not compatible with the matrix element size.
        /// </exception>
        public int get<T>(int row, int col, Span<T> data) where T : unmanaged
        {
            ThrowIfDisposed();

            int sizeof_T = SizeofT<T>();
            if (data == null || (int)elemSize() % sizeof_T != 0)
            {
                throw new CvException(
                    "Provided data element size (" +
                    (data == null ? 0 : sizeof_T) +
                    ") should be multiple of the Mat element size (" +
                    elemSize() + ")");
            }

            int sizeof_MatDepth = (int)elemSize1();
            var core_Mat_nGetNFunc = core_Mat_nGetNFuncOfMatDepth(CvType.depth(type()));

            unsafe
            {
                fixed (T* ptr = data)
                {
                    return core_Mat_nGetNFunc(_nativeObj, row, col, data.Length * sizeof_T / sizeof_MatDepth, (IntPtr)ptr);
                }
            }
        }

        /// <summary>
        /// Reads a span of type <typeparamref name="T"/> from the matrix at the specified row and column.
        /// </summary>
        /// <typeparam name="T">The unmanaged type of the data to be read.</typeparam>
        /// <param name="row">The row index in the matrix from which to read data.</param>
        /// <param name="col">The column index in the matrix from which to read data.</param>
        /// <param name="data">The span of type <typeparamref name="T"/> to store the read values.</param>
        /// <param name="length">The number of elements to read.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of type <typeparamref name="T"/> from the matrix at the given row and column.
        /// The size of the type <typeparamref name="T"/> must be compatible with the matrix element size.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the size of the provided type <typeparamref name="T"/> is not compatible with the matrix element size.
        /// </exception>
        public int get<T>(int row, int col, Span<T> data, int length) where T : unmanaged
        {
            ThrowIfDisposed();

            int sizeof_T = SizeofT<T>();
            if (data == null || (int)elemSize() % sizeof_T != 0)
            {
                throw new CvException(
                    "Provided data element size (" +
                    (data == null ? 0 : sizeof_T) +
                    ") should be multiple of the Mat element size (" +
                    elemSize() + ")");
            }

            length = (length < 0) ? 0 : (length > data.Length) ? data.Length : length;

            int sizeof_MatDepth = (int)elemSize1();
            var core_Mat_nGetNFunc = core_Mat_nGetNFuncOfMatDepth(CvType.depth(type()));

            unsafe
            {
                fixed (T* ptr = data)
                {
                    return core_Mat_nGetNFunc(_nativeObj, row, col, length * sizeof_T / sizeof_MatDepth, (IntPtr)ptr);
                }
            }
        }

        /// <summary>
        /// Reads a span of type <typeparamref name="T"/> from the matrix at the specified row and column, storing them in the data span starting at the specified offset.
        /// </summary>
        /// <typeparam name="T">The unmanaged type of the data to be read.</typeparam>
        /// <param name="row">The row index in the matrix from which to read data.</param>
        /// <param name="col">The column index in the matrix from which to read data.</param>
        /// <param name="data">The span of type <typeparamref name="T"/> to store the read values.</param>
        /// <param name="offset">The offset within the span at which to start storing the read data.</param>
        /// <param name="length">The number of elements to read.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of type <typeparamref name="T"/> from the matrix at the given row and column, storing them in the data span starting at the specified offset.
        /// The size of the type <typeparamref name="T"/> must be compatible with the matrix element size.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the size of the provided type <typeparamref name="T"/> is not compatible with the matrix element size.
        /// </exception>
        public int get<T>(int row, int col, Span<T> data, int offset, int length) where T : unmanaged
        {
            ThrowIfDisposed();

            int sizeof_T = SizeofT<T>();
            if (data == null || (int)elemSize() % sizeof_T != 0)
            {
                throw new CvException(
                    "Provided data element size (" +
                    (data == null ? 0 : sizeof_T) +
                    ") should be multiple of the Mat element size (" +
                    elemSize() + ")");
            }

            offset = (offset < 0) ? 0 : (offset > data.Length) ? data.Length : offset;
            length = (length < 0) ? 0 : (offset + length > data.Length) ? data.Length - offset : length;

            int sizeof_MatDepth = (int)elemSize1();
            var core_Mat_nGetNwOffsetFunc = core_Mat_nGetNwOffsetFuncOfMatDepth(CvType.depth(type()));

            unsafe
            {
                fixed (T* ptr = data)
                {
                    return core_Mat_nGetNwOffsetFunc(_nativeObj, row, col, length * sizeof_T / sizeof_MatDepth, offset * sizeof_T / sizeof_MatDepth, (IntPtr)ptr);
                }
            }
        }

        /// <summary>
        /// Reads a span of type <typeparamref name="T"/> from the matrix at the specified indices.
        /// </summary>
        /// <typeparam name="T">The unmanaged type of the data to be read.</typeparam>
        /// <param name="idx">The indices in the matrix from which to read data.</param>
        /// <param name="data">The span of type <typeparamref name="T"/> to store the read values.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of type <typeparamref name="T"/> from the matrix at the given indices.
        /// The size of the type <typeparamref name="T"/> must be compatible with the matrix element size.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the size of the provided type <typeparamref name="T"/> is not compatible with the matrix element size.
        /// </exception>
        public int get<T>(int[] idx, Span<T> data) where T : unmanaged
        {
            ThrowIfDisposed();

            int sizeof_T = SizeofT<T>();
            if (data == null || (int)elemSize() % sizeof_T != 0)
            {
                throw new CvException(
                    "Provided data element size (" +
                    (data == null ? 0 : sizeof_T) +
                    ") should be multiple of the Mat element size (" +
                    elemSize() + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            int sizeof_MatDepth = (int)elemSize1();
            var core_Mat_nGetNIdxFunc = core_Mat_nGetNIdxFuncOfMatDepth(CvType.depth(type()));

            unsafe
            {
                fixed (T* ptr = data)
                {
                    return core_Mat_nGetNIdxFunc(_nativeObj, idx, idx.Length, data.Length * sizeof_T / sizeof_MatDepth, (IntPtr)ptr);
                }
            }
        }

        /// <summary>
        /// Reads a span of type <typeparamref name="T"/> from the matrix at the specified indices.
        /// </summary>
        /// <typeparam name="T">The unmanaged type of the data to be read.</typeparam>
        /// <param name="idx">The indices in the matrix from which to read data.</param>
        /// <param name="data">The span of type <typeparamref name="T"/> to store the read values.</param>
        /// <param name="length">The number of elements to read.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of type <typeparamref name="T"/> from the matrix at the given indices.
        /// The size of the type <typeparamref name="T"/> must be compatible with the matrix element size.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the size of the provided type <typeparamref name="T"/> is not compatible with the matrix element size.
        /// </exception>
        public int get<T>(int[] idx, Span<T> data, int length) where T : unmanaged
        {
            ThrowIfDisposed();

            int sizeof_T = SizeofT<T>();
            if (data == null || (int)elemSize() % sizeof_T != 0)
            {
                throw new CvException(
                    "Provided data element size (" +
                    (data == null ? 0 : sizeof_T) +
                    ") should be multiple of the Mat element size (" +
                    elemSize() + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            int sizeof_MatDepth = (int)elemSize1();
            var core_Mat_nGetNIdxFunc = core_Mat_nGetNIdxFuncOfMatDepth(CvType.depth(type()));

            unsafe
            {
                fixed (T* ptr = data)
                {
                    return core_Mat_nGetNIdxFunc(_nativeObj, idx, idx.Length, length * sizeof_T / sizeof_MatDepth, (IntPtr)ptr);
                }
            }
        }

        /// <summary>
        /// Reads a span of type <typeparamref name="T"/> from the matrix at the specified indices, storing them in the data span starting at the specified offset.
        /// </summary>
        /// <typeparam name="T">The unmanaged type of the data to be read.</typeparam>
        /// <param name="idx">The indices in the matrix from which to read data.</param>
        /// <param name="data">The span of type <typeparamref name="T"/> to store the read values.</param>
        /// <param name="offset">The offset within the span at which to start storing the read data.</param>
        /// <param name="length">The number of elements to read.</param>
        /// <returns>The number of elements successfully read from the matrix.</returns>
        /// <remarks>
        /// This method reads the specified span of type <typeparamref name="T"/> from the matrix at the given indices, storing them in the data span starting at the specified offset.
        /// The size of the type <typeparamref name="T"/> must be compatible with the matrix element size.
        /// </remarks>
        /// <exception cref="CvException">
        /// Thrown if the matrix is disposed or if the size of the provided type <typeparamref name="T"/> is not compatible with the matrix element size.
        /// </exception>
        public int get<T>(int[] idx, Span<T> data, int offset, int length) where T : unmanaged
        {
            ThrowIfDisposed();

            int sizeof_T = SizeofT<T>();
            if (data == null || (int)elemSize() % sizeof_T != 0)
            {
                throw new CvException(
                    "Provided data element size (" +
                    (data == null ? 0 : sizeof_T) +
                    ") should be multiple of the Mat element size (" +
                    elemSize() + ")");
            }

            if (idx.Length != dims())
            {
                throw new CvException("Incorrect number of indices");
            }

            offset = (offset < 0) ? 0 : (offset > data.Length) ? data.Length : offset;
            length = (length < 0) ? 0 : (offset + length > data.Length) ? data.Length - offset : length;

            int sizeof_MatDepth = (int)elemSize1();
            var core_Mat_nGetNwIdxOffsetFunc = core_Mat_nGetNwIdxOffsetFuncOfMatDepth(CvType.depth(type()));

            unsafe
            {
                fixed (T* ptr = data)
                {
                    return core_Mat_nGetNwIdxOffsetFunc(_nativeObj, idx, idx.Length, length * sizeof_T / sizeof_MatDepth, offset * sizeof_T / sizeof_MatDepth, (IntPtr)ptr);
                }
            }
        }

        #endregion

        #region ptr

        /// <summary>
        /// Returns a pointer to the first element of the Mat object.
        /// </summary>
        /// <remarks>
        /// Equivalent to <see cref="ptr(int)"/> with index 0, matching native <c>ptr()</c> (default argument <c>i0 = 0</c>).
        /// On a 0D scalar Mat, this is the address of the single element.
        /// On a 1D Mat, this is the address of element 0.
        /// On a 2D Mat, this is the address of the first element of row 0.
        /// See <see cref="ptr(int)"/> for <c>OPENCV_DBGASSERT</c> validation behavior.
        /// </remarks>
        /// <returns>
        /// A pointer (IntPtr) to the first element of the Mat.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IntPtr ptr()
        {
            return ptr(0);
        }

        /// <summary>
        /// Returns a pointer to the specified index along the first dimension of the Mat object.
        /// </summary>
        /// <remarks>
        /// This method returns a pointer to the data at index <paramref name="i0"/> of the first dimension.
        /// On a 0D scalar Mat, <paramref name="i0"/> must be 0 and this is the address of the single element.
        /// On a 1D Mat, this is the address of element <paramref name="i0"/>.
        /// On a 2D Mat, this is the address of the first element of row <paramref name="i0"/>.
        /// On an ND Mat, this is the address of the first element of the slice at first-dimension index <paramref name="i0"/>.
        /// It performs basic checks to ensure the Mat has not been disposed.
        ///
        /// When the <c>OPENCV_DBGASSERT</c> scripting define symbol is enabled, an empty Mat, a non-zero index on a 0D Mat,
        /// or an out-of-range index throw <see cref="CvException"/>. Index 0 is valid on a non-empty 0D scalar (native <c>ptr(0)</c>).
        /// When disabled (typical in release builds for performance), indices are not validated and out-of-range access may cause undefined behavior.
        /// Callers are responsible for correct indices and Mat shape. Distinguish an empty Mat from a 0D scalar with <see cref="empty()"/>.
        /// </remarks>
        /// <param name="i0">
        /// The first-dimension index of the Mat from which the pointer should be returned.
        /// Must be 0 on a 0D scalar. Must be within the valid range of <see cref="size(int)"/> for dimension 0 when <see cref="dims()"/> is at least 1.
        /// </param>
        /// <returns>
        /// A pointer (IntPtr) to the data at the specified first-dimension index of the Mat.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IntPtr ptr(int i0)
        {
            ThrowIfDisposed();

#if OPENCV_DBGASSERT
            // Native: y == 0 || (data && dims >= 1 && y < size[0]). C# also rejects empty Mats (Span-safe).
            if (empty())
            {
                throw new CvException("empty()");
            }

            if (i0 != 0)
            {
                int dims = this.dims();
                if (dims < 1)
                {
                    throw new CvException("i0 != 0");
                }

                if (i0 < 0 || i0 >= size(0))
                {
                    throw new CvException("i0 < 0 || i0 >= size(0)");
                }
            }
#endif

            return new IntPtr(core_Mat_n_1ptr__JI(_nativeObj, i0));
        }

        /// <summary>
        /// Returns a pointer to the specified first- and second-dimension indices of the Mat object.
        /// </summary>
        /// <remarks>
        /// This method returns a pointer to the data at indices <paramref name="i0"/> and <paramref name="i1"/>.
        /// On a 2D Mat, this is the address of the element at row <paramref name="i0"/> and column <paramref name="i1"/>.
        /// When <see cref="dims()"/> is at most 1 (0D scalar or 1D Mat), native <c>ptr(int, int)</c> remaps to <see cref="ptr(int)"/> of <paramref name="i1"/>
        /// provided <paramref name="i0"/> is 0.
        /// See <see cref="ptr(int)"/> for <c>OPENCV_DBGASSERT</c> validation behavior.
        /// Unless <c>OPENCV_DBGASSERT</c> is defined, indices are not validated and out-of-range access may cause undefined behavior.
        /// </remarks>
        /// <param name="i0">
        /// The first-dimension index (row on a 2D Mat). Must be 0 when <see cref="dims()"/> is at most 1.
        /// Must be within the valid range of <see cref="size(int)"/> for dimension 0 when <see cref="dims()"/> is at least 2.
        /// </param>
        /// <param name="i1">
        /// The second-dimension index (column on a 2D Mat). On a 1D Mat this is the element index (native remap to <see cref="ptr(int)"/>).
        /// Must be within the valid range of <see cref="size(int)"/> for dimension 1 when <see cref="dims()"/> is at least 2.
        /// </param>
        /// <returns>
        /// A pointer (IntPtr) to the data at the specified indices of the Mat.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IntPtr ptr(int i0, int i1)
        {
            ThrowIfDisposed();

#if OPENCV_DBGASSERT
            int dims = this.dims();
            if (dims <= 1)
            {
                if (empty())
                {
                    throw new CvException("empty()");
                }

                if (i0 != 0)
                {
                    throw new CvException("i0 != 0");
                }

                // Native remaps to ptr(i1). Mirror ptr(int) range checks for i1.
                if (i1 != 0)
                {
                    if (dims < 1)
                    {
                        throw new CvException("i1 != 0");
                    }

                    if (i1 < 0 || i1 >= size(0))
                    {
                        throw new CvException("i1 < 0 || i1 >= size(0)");
                    }
                }
            }
            else
            {
                if (i0 < 0 || i0 >= size(0))
                {
                    throw new CvException("i0 < 0 || i0 >= size(0)");
                }

                if (i1 < 0 || i1 >= size(1))
                {
                    throw new CvException("i1 < 0 || i1 >= size(1)");
                }
            }
#endif

            return new IntPtr(core_Mat_n_1ptr__JII(_nativeObj, i0, i1));
        }

        /// <summary>
        /// Returns a pointer to the specified element of the Mat object based on the given first-, second-, and third-dimension indices.
        /// </summary>
        /// <remarks>
        /// This method returns a pointer to the data at indices <paramref name="i0"/>, <paramref name="i1"/>, and <paramref name="i2"/>.
        /// The Mat must have at least 3 dimensions.
        /// Do not call this on Mats with fewer than 3 dimensions; unlike <see cref="AsSpan{T}(int, int, int)"/>, a dimension mismatch throws only when <c>OPENCV_DBGASSERT</c> is defined.
        /// See <see cref="ptr(int)"/> for <c>OPENCV_DBGASSERT</c> validation behavior.
        /// Unless <c>OPENCV_DBGASSERT</c> is defined, indices are not validated and out-of-range access may cause undefined behavior.
        /// </remarks>
        /// <param name="i0">
        /// The first-dimension index. Must be within the valid range of <see cref="size(int)"/> for dimension 0.
        /// </param>
        /// <param name="i1">
        /// The second-dimension index. Must be within the valid range of <see cref="size(int)"/> for dimension 1.
        /// </param>
        /// <param name="i2">
        /// The third-dimension index. Must be within the valid range of <see cref="size(int)"/> for dimension 2.
        /// </param>
        /// <returns>
        /// A pointer (IntPtr) to the data at the specified coordinates of the Mat.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IntPtr ptr(int i0, int i1, int i2)
        {
            ThrowIfDisposed();

#if OPENCV_DBGASSERT
            int dims = this.dims();
            if (dims < 3)
            {
                throw new CvException("dims() < 3");
            }

            if (i0 < 0 || i0 >= size(0))
            {
                throw new CvException("i0 < 0 || i0 >= size(0)");
            }

            if (i1 < 0 || i1 >= size(1))
            {
                throw new CvException("i1 < 0 || i1 >= size(1)");
            }

            if (i2 < 0 || i2 >= size(2))
            {
                throw new CvException("i2 < 0 || i2 >= size(2)");
            }
#endif

            return new IntPtr(core_Mat_n_1ptr__JIII(_nativeObj, i0, i1, i2));
        }

        /// <summary>
        /// Returns a pointer to the specified element of the Mat object based on the provided indices for each dimension.
        /// </summary>
        /// <remarks>
        /// This method returns a pointer to the data at the specified multi-dimensional indices in an OpenCV Mat object.
        /// <paramref name="idx"/> must not be null; that requirement is always enforced.
        /// An empty array is treated as <see cref="ptr()"/> (native <c>ptr()</c> / <see cref="ptr(int)"/> with index 0).
        /// On a 0D scalar the only valid index array is empty; a one-element array such as <c>{0}</c> has more indices than <see cref="dims()"/> and is not equivalent to <see cref="ptr(int)"/> with index 0
        /// (unlike <see cref="AsSpan{T}(int[])"/>, which delegates a single 0 to <see cref="AsSpan{T}(int)"/>).
        /// On a 1D Mat with a single index, this delegates to <see cref="ptr(int)"/>.
        /// Native <c>ptr(const int*)</c> requires <see cref="dims()"/> to be at least 1; passing more indices than <see cref="dims()"/> throws only when <c>OPENCV_DBGASSERT</c> is defined.
        /// See <see cref="ptr(int)"/> for <c>OPENCV_DBGASSERT</c> validation behavior.
        /// Unless <c>OPENCV_DBGASSERT</c> is defined, indices are not validated and out-of-range access may cause undefined behavior.
        /// </remarks>
        /// <param name="idx">
        /// An array of indices specifying the coordinates in the Mat across all dimensions. Each index must be within the valid range of its respective dimension.
        /// </param>
        /// <returns>
        /// A pointer (IntPtr) to the data at the specified coordinates in the Mat.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IntPtr ptr(params int[] idx)
        {
            ThrowIfDisposed();

            if (idx == null)
            {
                throw new CvException("idx == null");
            }

            if (idx.Length == 0)
            {
                return this.ptr(0);
            }

            int dims = this.dims();
            int idx_length = idx.Length;

            if (dims == 1 && idx_length == 1)
            {
                return this.ptr(idx[0]);
            }

#if OPENCV_DBGASSERT
            if (dims < idx_length)
            {
                throw new CvException("dims < idx.Length");
            }

            for (int i = 0; i < idx_length; ++i)
            {
                if (idx[i] < 0 || idx[i] >= size(i))
                {
                    throw new CvException("idx[" + i + "] < 0 || idx[" + i + "] >= size(" + i + ")");
                }
            }
#endif

            int[] _idx = ArrayPool<int>.Shared.Rent(dims);
            Array.Clear(_idx, 0, dims);
            for (int i = 0; i < idx_length; ++i)
            {
                _idx[i] = idx[i];
            }

            IntPtr ptr = new IntPtr(core_Mat_n_1ptr__J_3II(_nativeObj, _idx, dims));

            ArrayPool<int>.Shared.Return(_idx);

            return ptr;
        }

        #endregion

        #region at

        /// <summary>
        /// Creates and returns a Span&lt;T&gt; representing the element at index 0 of the Mat object.
        /// </summary>
        /// <remarks>
        /// Equivalent to <see cref="at{T}(int)"/> with index 0, matching native <c>at&lt;T&gt;()</c> (default argument <c>i0 = 0</c>).
        /// On a 0D scalar Mat, this is the single element. On a 1D Mat, this is element 0. On a 2D Mat, this is the first element of row 0.
        /// See <see cref="at{T}(int)"/> for <c>OPENCV_DBGASSERT</c> validation behavior (including element-type alignment).
        /// </remarks>
        /// <typeparam name="T">
        /// The type of the elements in the Span&lt;T&gt;. Must be unmanaged.
        /// </typeparam>
        /// <returns>
        /// A Span&lt;T&gt; representing the element at index 0.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Span<T> at<T>() where T : unmanaged
        {
            return at<T>(0);
        }

        /// <summary>
        /// Creates and returns a Span&lt;T&gt; representing the element at the specified first-dimension index of the Mat object.
        /// </summary>
        /// <remarks>
        /// This method returns a pointer to the element at first-dimension index <paramref name="i0"/>, and uses that pointer to create a Span&lt;T&gt;.
        /// On a 0D scalar Mat, <paramref name="i0"/> must be 0 and this is the single element.
        /// On a 1D Mat, this is element <paramref name="i0"/>. On a 2D Mat, this is the first element of row <paramref name="i0"/>.
        /// The length of the Span&lt;T&gt; is determined by dividing the size of one element of the Mat by the size of type <typeparamref name="T"/>.
        ///
        /// When the <c>OPENCV_DBGASSERT</c> scripting define symbol is enabled, validation in <see cref="ptr(int)"/> and element-type alignment
        /// (<c>elemSize() % sizeof(T)</c>) throw <see cref="CvException"/>.
        /// When disabled, invalid indices or mismatched <typeparamref name="T"/> are not validated and may cause undefined behavior.
        /// Callers are responsible for correct indices, Mat shape, and <typeparamref name="T"/>.
        /// </remarks>
        /// <typeparam name="T">
        /// The type of the elements in the Span&lt;T&gt;. Must be unmanaged.
        /// </typeparam>
        /// <param name="i0">
        /// The first-dimension index of the Mat from which the pointer should be returned. Must be within the valid range of <see cref="size(int)"/> for dimension 0.
        /// </param>
        /// <returns>
        /// A Span&lt;T&gt; representing the element at the specified first-dimension index.
        /// </returns>
        public Span<T> at<T>(int i0) where T : unmanaged
        {
            ThrowIfDisposed();

            var p = ptr(i0);

            unsafe
            {
#if OPENCV_DBGASSERT
                if ((int)elemSize() % sizeof(T) != 0)
                {
                    throw new CvException("(int)elemSize() % sizeof(T) != 0");
                }
#endif

                return new Span<T>(p.ToPointer(), (int)elemSize() / sizeof(T));
            }
        }

        /// <summary>
        /// Creates and returns a Span&lt;T&gt; representing the first element in the specified row and column of the Mat object.
        /// </summary>
        /// <remarks>
        /// This method returns a pointer to the first element at indices <paramref name="i0"/> and <paramref name="i1"/>, and uses that pointer to create a Span&lt;T&gt;.
        /// The length of the Span&lt;T&gt; is determined by dividing the size of one element of the Mat by the size of type <typeparamref name="T"/>.
        /// When <see cref="dims()"/> is at most 1, this follows native <c>ptr(int, int)</c> remap via <see cref="ptr(int, int)"/> (<paramref name="i0"/> must be 0).
        /// See <see cref="at{T}(int)"/> for <c>OPENCV_DBGASSERT</c> validation behavior (including element-type alignment).
        /// Unless <c>OPENCV_DBGASSERT</c> is defined, indices and <typeparamref name="T"/> alignment are not validated.
        /// </remarks>
        /// <typeparam name="T">
        /// The type of the elements in the Span&lt;T&gt;. Must be unmanaged.
        /// </typeparam>
        /// <param name="i0">
        /// The first-dimension index (row on a 2D Mat). Must be within the valid range of <see cref="size(int)"/> for dimension 0.
        /// </param>
        /// <param name="i1">
        /// The second-dimension index (column on a 2D Mat). Must be within the valid range of <see cref="size(int)"/> for dimension 1.
        /// </param>
        /// <returns>
        /// A Span&lt;T&gt; representing the first element at the specified indices.
        /// </returns>
        public Span<T> at<T>(int i0, int i1) where T : unmanaged
        {
            ThrowIfDisposed();

            var p = ptr(i0, i1);

            unsafe
            {
#if OPENCV_DBGASSERT
                if ((int)elemSize() % sizeof(T) != 0)
                {
                    throw new CvException("(int)elemSize() % sizeof(T) != 0");
                }
#endif

                return new Span<T>(p.ToPointer(), (int)elemSize() / sizeof(T));
            }
        }

        /// <summary>
        /// Creates and returns a Span&lt;T&gt; representing the first element in the specified row, column, and third dimension of the Mat object
        /// </summary>
        /// <remarks>
        /// This method returns a pointer to the first element at indices <paramref name="i0"/>, <paramref name="i1"/>, and <paramref name="i2"/>,
        /// and uses that pointer to create a Span&lt;T&gt;.
        /// The length of the Span&lt;T&gt; is determined by dividing the size of one element of the Mat by the size of type <typeparamref name="T"/>.
        /// Do not call this on Mats with fewer than 3 dimensions; unlike <see cref="AsSpan{T}(int, int, int)"/>, a dimension mismatch throws only when <c>OPENCV_DBGASSERT</c> is defined (via <see cref="ptr(int, int, int)"/>).
        /// See <see cref="at{T}(int)"/> for <c>OPENCV_DBGASSERT</c> validation behavior (including element-type alignment).
        /// Unless <c>OPENCV_DBGASSERT</c> is defined, indices and <typeparamref name="T"/> alignment are not validated.
        /// </remarks>
        /// <typeparam name="T">
        /// The type of the elements in the Span&lt;T&gt;. Must be unmanaged.
        /// </typeparam>
        /// <param name="i0">
        /// The first-dimension index. Must be within the valid range of <see cref="size(int)"/> for dimension 0.
        /// </param>
        /// <param name="i1">
        /// The second-dimension index. Must be within the valid range of <see cref="size(int)"/> for dimension 1.
        /// </param>
        /// <param name="i2">
        /// The third-dimension index. Must be within the valid range of <see cref="size(int)"/> for dimension 2.
        /// </param>
        /// <returns>
        /// A Span&lt;T&gt; representing the first element at the specified indices.
        /// </returns>
        public Span<T> at<T>(int i0, int i1, int i2) where T : unmanaged
        {
            ThrowIfDisposed();

            var p = ptr(i0, i1, i2);

            unsafe
            {
#if OPENCV_DBGASSERT
                if ((int)elemSize() % sizeof(T) != 0)
                {
                    throw new CvException("(int)elemSize() % sizeof(T) != 0");
                }
#endif

                return new Span<T>(p.ToPointer(), (int)elemSize() / sizeof(T));
            }
        }

        /// <summary>
        /// Creates and returns a Span&lt;T&gt; representing the first element in the specified coordinates of the Mat object.
        /// </summary>
        /// <remarks>
        /// This method returns a pointer to the first element at the specified coordinates <paramref name="idx"/>, and uses that pointer to create a Span&lt;T&gt;.
        /// The length of the Span&lt;T&gt; is determined by dividing the size of one element of the Mat by the size of type <typeparamref name="T"/>.
        /// An empty index array is treated as <see cref="at{T}()"/> (via <see cref="ptr()"/>).
        /// Index-array length follows <see cref="ptr(int[])"/>, including 0D scalars (an empty array is valid; <c>{0}</c> is not equivalent to <see cref="at{T}(int)"/> with index 0).
        /// See <see cref="at{T}(int)"/> for <c>OPENCV_DBGASSERT</c> validation behavior (including element-type alignment).
        /// Unless <c>OPENCV_DBGASSERT</c> is defined, indices and <typeparamref name="T"/> alignment are not validated.
        /// </remarks>
        /// <typeparam name="T">
        /// The type of the elements in the Span&lt;T&gt;. Must be unmanaged.
        /// </typeparam>
        /// <param name="idx">
        /// The indices of the Mat from which the pointer should be returned. Must be within the valid range for each dimension of the Mat.
        /// </param>
        /// <returns>
        /// A Span&lt;T&gt; representing the first element at the specified coordinates in the Mat.
        /// </returns>
        public Span<T> at<T>(params int[] idx) where T : unmanaged
        {
            ThrowIfDisposed();

            var p = ptr(idx);

            unsafe
            {
#if OPENCV_DBGASSERT
                if ((int)elemSize() % sizeof(T) != 0)
                {
                    throw new CvException("(int)elemSize() % sizeof(T) != 0");
                }
#endif

                return new Span<T>(p.ToPointer(), (int)elemSize() / sizeof(T));
            }
        }

        #endregion

        #region AsSpan

        /// <summary>
        /// Creates and returns a Span&lt;T&gt; representing the entire data of the Mat object.
        /// </summary>
        /// <remarks>
        /// This method returns a pointer to the first element of the Mat object and uses it to create a Span&lt;T&gt; that spans the entire data stored in the Mat.
        /// The length of the Span&lt;T&gt; is calculated by dividing the total size of the Mat's data (in bytes) by the size of type <typeparamref name="T"/>.
        ///
        /// <para>
        /// <strong>Type Mapping:</strong>
        /// <list type="table">
        ///     <listheader>
        ///         <term>Mat CVType</term>
        ///         <term>Description</term>
        ///         <term>Data Type</term>
        ///         <term>C# Type</term>
        ///         <term>VecStruct</term>
        ///     </listheader>
        ///     <item>
        ///         <description>CV_8U</description>
        ///         <description>Unsigned 8-bit integer</description>
        ///         <description>unsigned char</description>
        ///         <description>byte (System.Byte)</description>
        ///         <description>VecNb</description>
        ///     </item>
        ///     <item>
        ///         <description>CV_8S</description>
        ///         <description>Signed 8-bit integer</description>
        ///         <description>signed char</description>
        ///         <description>sbyte (System.SByte)</description>
        ///         <description>VecNc</description>
        ///     </item>
        ///     <item>
        ///         <description>CV_16U</description>
        ///         <description>Unsigned 16-bit integer</description>
        ///         <description>unsigned short</description>
        ///         <description>ushort (System.UInt16)</description>
        ///         <description>VecNw</description>
        ///     </item>
        ///     <item>
        ///         <description>CV_16S</description>
        ///         <description>Signed 16-bit integer</description>
        ///         <description>short</description>
        ///         <description>short (System.Int16)</description>
        ///         <description>VecNs</description>
        ///     </item>
        ///     <item>
        ///         <description>CV_32S</description>
        ///         <description>Signed 32-bit integer</description>
        ///         <description>int</description>
        ///         <description>int (System.Int32)</description>
        ///         <description>VecNi</description>
        ///     </item>
        ///     <item>
        ///         <description>CV_32F</description>
        ///         <description>32-bit floating-point number</description>
        ///         <description>float</description>
        ///         <description>float (System.Single)</description>
        ///         <description>VecNf</description>
        ///     </item>
        ///     <item>
        ///         <description>CV_64F</description>
        ///         <description>64-bit floating-point number</description>
        ///         <description>double</description>
        ///         <description>double (System.Double)</description>
        ///         <description>VecNd</description>
        ///     </item>
        /// </list>
        /// </para>
        ///
        /// <strong>Note:</strong> This method only works with continuous Mat objects. If <see cref="Mat.isContinuous()"/> is <c>false</c>, an exception will be thrown.
        /// An empty Mat throws <see cref="CvException"/>. A 0D scalar Mat returns a Span of one element (<see cref="total()"/> is 1).
        /// When <c>OPENCV_DBGASSERT</c> is defined, <see cref="ptr(int)"/> index validation and Span length alignment with <typeparamref name="T"/> are also checked.
        /// </remarks>
        /// <typeparam name="T">
        /// The type of the elements in the Span&lt;T&gt;. Must be unmanaged to allow for direct memory access.
        /// </typeparam>
        /// <returns>
        /// A Span&lt;T&gt; that represents the entire data of the Mat object.
        /// </returns>
        /// <exception cref="CvException">
        /// Thrown when the Mat is empty.
        /// Thrown when <see cref="Mat.isContinuous()"/> is <c>false</c>, as this method requires a continuous Mat.
        /// </exception>
        public Span<T> AsSpan<T>() where T : unmanaged
        {
            ThrowIfDisposed();

            if (empty())
            {
                throw new CvException("empty()");
            }

            if (!isContinuous())
            {
                throw new CvException("Mat.isContinuous() must be true.");
            }

            var p = ptr(0);

            unsafe
            {
#if OPENCV_DBGASSERT
                if ((int)(elemSize() * total()) % sizeof(T) != 0)
                {
                    throw new CvException("(int)(elemSize() * total()) % sizeof(T) != 0");
                }
#endif

                return new Span<T>(p.ToPointer(), (int)(elemSize() * total()) / sizeof(T));
            }
        }

        /// <summary>
        /// Creates and returns a Span&lt;T&gt; representing the data in the specified first-dimension index of the Mat object.
        /// </summary>
        /// <remarks>
        /// This method returns a pointer to the first element at first-dimension index <paramref name="i0"/>
        /// and uses that pointer to create a Span&lt;T&gt;.
        /// - For a 0D scalar Mat, <paramref name="i0"/> must be 0 and this returns a Span&lt;T&gt; of the single element (same as <see cref="AsSpan{T}()"/>).
        /// - For 1D Mats, it returns a Span&lt;T&gt; representing the single element at index <paramref name="i0"/>.
        /// - For 2D Mats, it returns a pointer to the first element in row <paramref name="i0"/> and spans the entire row.
        /// - For Mats with more than 2 dimensions, it returns a pointer to the first element in dimension <paramref name="i0"/>, assuming the Mat is continuous. If <see cref="Mat.isContinuous()"/> is <c>false</c>, an exception is thrown.
        ///
        /// The length of the Span&lt;T&gt; is determined by dividing the size of the data in the specified row or remaining dimensions by the size of type <typeparamref name="T"/>.
        /// Index range and continuity are enforced as described in the exceptions below.
        /// When <c>OPENCV_DBGASSERT</c> is defined, additional checks apply via <see cref="ptr(int)"/> (2D Mats) and Span length alignment with <typeparamref name="T"/>.
        /// </remarks>
        /// <typeparam name="T">
        /// The type of the elements in the Span&lt;T&gt;. Must be unmanaged to allow for direct memory access.
        /// </typeparam>
        /// <param name="i0">
        /// The first-dimension index from which the pointer should be returned. Must be within the valid range of <see cref="size(int)"/> for dimension 0.
        /// </param>
        /// <returns>
        /// A Span&lt;T&gt; representing the data at the specified first-dimension index.
        /// </returns>
        /// <exception cref="CvException">
        /// Thrown when <paramref name="i0"/> is out of the valid range of rows or dimensions.
        /// Thrown when <see cref="Mat.isContinuous()"/> is <c>false</c> for Mats that are not 2-dimensional.
        /// </exception>
        public Span<T> AsSpan<T>(int i0) where T : unmanaged
        {
            ThrowIfDisposed();

            int dims = this.dims();
            if (dims == 0)
            {
                if (i0 != 0)
                {
                    throw new CvException("i0 != 0");
                }

                return AsSpan<T>();
            }

            if (dims == 2)
            {
                if (i0 < 0 || i0 >= rows())
                {
                    throw new CvException("i0 < 0 || i0 >= rows()");
                }

                var p = ptr(i0);

                unsafe
                {
#if OPENCV_DBGASSERT
                    if ((int)elemSize() * cols() % sizeof(T) != 0)
                    {
                        throw new CvException("(int)elemSize() * cols() % sizeof(T) != 0");
                    }
#endif

                    return new Span<T>(p.ToPointer(), (int)elemSize() * cols() / sizeof(T));
                }
            }
            else
            {
                if (!isContinuous())
                {
                    throw new CvException("Mat.isContinuous() must be true.");
                }

                if (i0 < 0 || i0 >= size(0))
                {
                    throw new CvException("i0 < 0 || i0 >= size(0)");
                }

                int size1 = 1;
                for (int i = 1; i < dims; ++i)
                {
                    size1 *= size(i);
                }

                var p = ptr(i0);

                unsafe
                {
#if OPENCV_DBGASSERT
                    if ((int)elemSize() * size1 % sizeof(T) != 0)
                    {
                        throw new CvException("(int)elemSize() * size1 % sizeof(T) != 0");
                    }
#endif

                    return new Span<T>(p.ToPointer(), (int)elemSize() * size1 / sizeof(T));
                }
            }
        }

        /// <summary>
        /// Creates and returns a Span&lt;T&gt; representing the data at the specified first- and second-dimension indices of the Mat object.
        /// </summary>
        /// <remarks>
        /// This method returns a pointer to the element at indices <paramref name="i0"/> and <paramref name="i1"/>, and uses that pointer to create a Span&lt;T&gt;.
        /// When <see cref="dims()"/> is at most 1 (0D scalar or 1D Mat), this remaps like native <c>ptr(int, int)</c>: <paramref name="i0"/> must be 0 and the call delegates to <see cref="AsSpan{T}(int)"/> of <paramref name="i1"/>.
        /// - For 2D Mats, it returns a Span&lt;T&gt; representing the single element at row <paramref name="i0"/> and column <paramref name="i1"/>.
        /// - For Mats with more than 2 dimensions, it returns a pointer to the element at indices <paramref name="i0"/> and <paramref name="i1"/>, and spans the rest of the data in the remaining dimensions. If <see cref="Mat.isContinuous()"/> is <c>false</c>, an exception is thrown.
        ///
        /// The length of the Span&lt;T&gt; is determined by dividing the size of the data in the Mat by the size of type <typeparamref name="T"/>. For 2D Mats, it spans just one element.
        /// Dimension, index range, and continuity are enforced as described in the exceptions below.
        /// When <c>OPENCV_DBGASSERT</c> is defined, Span length alignment with <typeparamref name="T"/> is also checked.
        /// </remarks>
        /// <typeparam name="T">
        /// The type of the elements in the Span&lt;T&gt;. Must be unmanaged to allow for direct memory access.
        /// </typeparam>
        /// <param name="i0">
        /// The first-dimension index from which the pointer should be returned. Must be within the valid range for the Mat object.
        /// </param>
        /// <param name="i1">
        /// The second-dimension index from which the pointer should be returned. Must be within the valid range for the Mat object.
        /// </param>
        /// <returns>
        /// A Span&lt;T&gt; representing the data at the specified indices.
        /// </returns>
        /// <exception cref="CvException">
        /// Thrown when <see cref="dims()"/> is at most 1 and <paramref name="i0"/> is not 0.
        /// Thrown when <paramref name="i0"/> or <paramref name="i1"/> is out of the valid range of rows, columns, or dimensions.
        /// Thrown when <see cref="Mat.isContinuous()"/> is <c>false</c> for Mats with more than 2 dimensions.
        /// </exception>
        public Span<T> AsSpan<T>(int i0, int i1) where T : unmanaged
        {
            ThrowIfDisposed();

            int dims = this.dims();
            if (dims <= 1)
            {
                if (i0 != 0)
                {
                    throw new CvException("i0 != 0");
                }

                return AsSpan<T>(i1);
            }

            if (dims == 2)
            {
                if (i0 < 0 || i0 >= rows())
                {
                    throw new CvException("i0 < 0 || i0 >= rows()");
                }

                if (i1 < 0 || i1 >= cols())
                {
                    throw new CvException("i1 < 0 || i1 >= cols()");
                }

                var p = ptr(i0, i1);

                unsafe
                {
#if OPENCV_DBGASSERT
                    if ((int)elemSize() % sizeof(T) != 0)
                    {
                        throw new CvException("(int)elemSize() % sizeof(T) != 0");
                    }
#endif

                    return new Span<T>(p.ToPointer(), (int)elemSize() / sizeof(T));
                }
            }
            else
            {
                if (!isContinuous())
                {
                    throw new CvException("Mat.isContinuous() must be true.");
                }

                if (i0 < 0 || i0 >= size(0))
                {
                    throw new CvException("i0 < 0 || i0 >= size(0)");
                }

                if (i1 < 0 || i1 >= size(1))
                {
                    throw new CvException("i1 < 0 || i1 >= size(1)");
                }

                int size1 = 1;
                for (int i = 2; i < dims; ++i)
                {
                    size1 *= size(i);
                }

                var p = ptr(i0, i1);

                unsafe
                {
#if OPENCV_DBGASSERT
                    if ((int)elemSize() * size1 % sizeof(T) != 0)
                    {
                        throw new CvException("(int)elemSize() * size1 % sizeof(T) != 0");
                    }
#endif

                    return new Span<T>(p.ToPointer(), (int)elemSize() * size1 / sizeof(T));
                }
            }
        }

        /// <summary>
        /// Creates and returns a Span&lt;T&gt; representing the data at the specified element in the Mat object, starting from the given three-dimensional indices.
        /// </summary>
        /// <remarks>
        /// This method returns a pointer to the element in the specified position (i0, i1, i2) of the Mat object and uses that pointer to create a Span&lt;T&gt;.
        /// The method works for Mats with 3 or more dimensions, spanning the data in the remaining dimensions if applicable.
        ///
        /// - For Mats with exactly 3 dimensions, it returns the pointer to the element at the indices (i0, i1, i2) and returns a Span&lt;T&gt; representing the element at that position.
        /// - For Mats with more than 3 dimensions, it returns the pointer at (i0, i1, i2) and spans the data across the remaining dimensions.
        /// If <see cref="Mat.isContinuous()"/> is <c>false</c>, an exception is thrown since continuous memory is required.
        ///
        /// The length of the Span&lt;T&gt; is determined by dividing the size of the data by the size of type <typeparamref name="T"/>. For 3D Mats, it spans one element, and for higher-dimensional Mats, it spans the remaining elements in the additional dimensions.
        /// Dimension, index range, and continuity are enforced as described in the exceptions below.
        /// When <c>OPENCV_DBGASSERT</c> is defined, Span length alignment with <typeparamref name="T"/> is also checked.
        /// </remarks>
        /// <typeparam name="T">
        /// The type of the elements in the Span&lt;T&gt;. Must be unmanaged to allow for direct memory access.
        /// </typeparam>
        /// <param name="i0">
        /// The index for the first dimension (typically representing rows). Must be within the valid range of the Mat's first dimension.
        /// </param>
        /// <param name="i1">
        /// The index for the second dimension (typically representing columns). Must be within the valid range of the Mat's second dimension.
        /// </param>
        /// <param name="i2">
        /// The index for the third dimension. Must be within the valid range of the Mat's third dimension.
        /// </param>
        /// <returns>
        /// A Span&lt;T&gt; representing the data starting at the specified element in the Mat object.
        /// </returns>
        /// <exception cref="CvException">
        /// Thrown when <paramref name="i0"/>, <paramref name="i1"/>, or <paramref name="i2"/> are out of the valid range of the Mat's respective dimensions.
        /// Thrown when <see cref="Mat.isContinuous()"/> is <c>false</c> for Mats with more than 2 dimensions.
        /// Thrown when the Mat has fewer than 3 dimensions.
        /// </exception>
        public Span<T> AsSpan<T>(int i0, int i1, int i2) where T : unmanaged
        {
            ThrowIfDisposed();

            if (!isContinuous())
            {
                throw new CvException("Mat.isContinuous() must be true.");
            }

            int dims = this.dims();
            if (dims < 3)
            {
                throw new CvException("dims() < 3");
            }

            if (i0 < 0 || i0 >= size(0))
            {
                throw new CvException("i0 < 0 || i0 >= size(0)");
            }

            if (i1 < 0 || i1 >= size(1))
            {
                throw new CvException("i1 < 0 || i1 >= size(1)");
            }

            if (i2 < 0 || i2 >= size(2))
            {
                throw new CvException("i2 < 0 || i2 >= size(2)");
            }

            int size1 = 1;
            for (int i = 3; i < dims; ++i)
            {
                size1 *= size(i);
            }

            var p = ptr(i0, i1, i2);

            unsafe
            {
#if OPENCV_DBGASSERT
                if ((int)elemSize() * size1 % sizeof(T) != 0)
                {
                    throw new CvException("(int)elemSize() * size1 % sizeof(T) != 0");
                }
#endif

                return new Span<T>(p.ToPointer(), (int)elemSize() * size1 / sizeof(T));
            }
        }

        /// <summary>
        /// Creates and returns a Span&lt;T&gt; representing the data at the specified element in the Mat object based on a variable number of indices.
        /// </summary>
        /// <remarks>
        /// This method returns a pointer to the element in the specified position, determined by the indices provided in the <paramref name="idx"/> array, and uses that pointer to create a Span&lt;T&gt;.
        ///
        /// - For a 0D scalar Mat, an empty index array or a single 0 index returns a Span&lt;T&gt; of the single element.
        /// - For a 1D Mat, if one index is provided, it returns a Span&lt;T&gt; for the specified element. If two indices are provided, this remaps like <see cref="AsSpan{T}(int, int)"/> (<c>idx[0]</c> must be 0).
        /// - For a 2D Mat, if one index is provided, it returns a Span&lt;T&gt; for the specified row. If two indices are provided, it returns a Span&lt;T&gt; for the specified element.
        /// - For higher-dimensional Mats, it returns the pointer at the specified indices and spans the remaining dimensions.
        /// If <see cref="Mat.isContinuous()"/> is <c>false</c>, an exception is thrown since continuous memory is required.
        ///
        /// The length of the Span&lt;T&gt; is determined by dividing the size of the data by the size of type <typeparamref name="T"/>. For multi-dimensional Mats, it spans one element or the remaining elements in the additional dimensions.
        /// Index range and continuity are enforced as described in the exceptions below (2D Mats delegate to <see cref="AsSpan{T}(int)"/> or <see cref="AsSpan{T}(int, int)"/>).
        /// When <c>OPENCV_DBGASSERT</c> is defined, Span length alignment with <typeparamref name="T"/> is also checked.
        /// </remarks>
        /// <typeparam name="T">
        /// The type of the elements in the Span&lt;T&gt;. Must be unmanaged to allow for direct memory access.
        /// </typeparam>
        /// <param name="idx">
        /// An array of indices specifying the position of the element in the Mat object. The number of indices must match the number of dimensions in the Mat.
        /// </param>
        /// <returns>
        /// A Span&lt;T&gt; representing the data starting at the specified element in the Mat object.
        /// </returns>
        /// <exception cref="CvException">
        /// Thrown when the number of dimensions in the Mat is less than the number of indices provided in <paramref name="idx"/>.
        /// Thrown when any index in <paramref name="idx"/> is out of bounds for the respective dimension.
        /// Thrown when <see cref="Mat.isContinuous()"/> is <c>false</c> for Mats with more than 2 dimensions.
        /// </exception>
        public Span<T> AsSpan<T>(params int[] idx) where T : unmanaged
        {
            ThrowIfDisposed();

            if (idx == null)
            {
                throw new CvException("idx == null");
            }

            if (idx.Length == 0)
            {
                return AsSpan<T>(0);
            }

            int dims = this.dims();
            int idx_length = idx.Length;
            if (dims <= 1)
            {
                if (idx_length == 1)
                {
                    return AsSpan<T>(idx[0]);
                }
                else if (idx_length == 2)
                {
                    return AsSpan<T>(idx[0], idx[1]);
                }
            }
            else if (dims == 2)
            {
                if (idx_length == 1)
                {
                    return AsSpan<T>(idx[0]);
                }
                else if (idx_length == 2)
                {
                    return AsSpan<T>(idx[0], idx[1]);
                }
            }

            if (!isContinuous())
            {
                throw new CvException("Mat.isContinuous() must be true.");
            }

            if (dims < idx_length)
            {
                throw new CvException("dims < idx.Length");
            }

            for (int i = 0; i < idx_length; ++i)
            {
                if (idx[i] < 0 || idx[i] >= size(i))
                {
                    throw new CvException("idx[" + i + "] < 0 || idx[" + i + "] >= size(" + i + ")");
                }
            }

            int size1 = 1;
            for (int i = idx_length; i < dims; ++i)
            {
                size1 *= size(i);
            }

            var p = ptr(idx);

            unsafe
            {
#if OPENCV_DBGASSERT
                if ((int)elemSize() * size1 % sizeof(T) != 0)
                {
                    throw new CvException("(int)elemSize() * size1 % sizeof(T) != 0");
                }
#endif

                return new Span<T>(p.ToPointer(), (int)elemSize() * size1 / sizeof(T));
            }
        }

        #endregion

        #region AsSpanRowRange

        /// <summary>
        /// Creates and returns a Span&lt;T&gt; representing the data in the specified half-open range along the first dimension of the Mat object.
        /// </summary>
        /// <remarks>
        /// This method returns a pointer to the first element of the specified range and uses that pointer to create a Span&lt;T&gt;.
        /// The range is half-open <c>[startrow, endrow)</c>, matching <see cref="Mat.rowRange(int, int)"/>: <paramref name="endrow"/> is exclusive and may equal
        /// <see cref="Mat.rows()"/> on a 2D Mat, or <see cref="size(int)"/> of dimension 0 on a 1D or ND Mat, to include the last row or element.
        ///
        /// - On a 1D Mat, the range is along dimension 0 (<see cref="size(int)"/>), not <see cref="Mat.rows()"/> (which is 1).
        /// - If the difference between <paramref name="startrow"/> and <paramref name="endrow"/> is 1, it returns a Span&lt;T&gt; for that single row or element.
        /// - For ranges that span more than one row or element, the method requires the Mat object to be continuous in memory, as checked by <see cref="Mat.isContinuous()"/>.
        ///
        /// The length of the Span&lt;T&gt; is determined by the number of rows or elements in the range and the size of the elements in the Mat object, divided by the size of type <typeparamref name="T"/>.
        /// Range bounds and continuity (for multi-element ranges) are enforced as described in the exceptions below.
        /// When <c>OPENCV_DBGASSERT</c> is defined, <see cref="ptr(int)"/> index validation and Span length alignment with <typeparamref name="T"/> are also checked.
        /// </remarks>
        /// <typeparam name="T">
        /// The type of the elements in the Span&lt;T&gt;. Must be unmanaged.
        /// </typeparam>
        /// <param name="startrow">
        /// Inclusive 0-based start index of the range along the first dimension. Must be within the valid range of rows (2D) or <see cref="size(int)"/> of dimension 0 (1D / ND).
        /// </param>
        /// <param name="endrow">
        /// Exclusive 0-based ending index of the range along the first dimension. Must be greater than <paramref name="startrow"/>.
        /// May equal <see cref="Mat.rows()"/> (2D) or <see cref="size(int)"/> of dimension 0 (1D / ND) to include the last row or element.
        /// </param>
        /// <returns>
        /// A Span&lt;T&gt; representing the data in the specified range of the Mat object.
        /// </returns>
        /// <exception cref="CvException">
        /// Thrown when <paramref name="endrow"/> is less than or equal to <paramref name="startrow"/>, when either index is out of bounds, or when <see cref="Mat.isContinuous()"/> is <c>false</c> for multi-row ranges.
        /// </exception>
        public Span<T> AsSpanRowRange<T>(int startrow, int endrow) where T : unmanaged
        {
            ThrowIfDisposed();

            if (endrow - startrow == 1)
            {
                return AsSpan<T>(startrow);
            }

            if (!isContinuous())
            {
                throw new CvException("Mat.isContinuous() must be true.");
            }

            if (endrow < startrow)
            {
                throw new CvException("endrow < startrow");
            }

            if (endrow == startrow)
            {
                throw new CvException("endrow == startrow");
            }

            int dims = this.dims();
            if (dims == 2)
            {
                int rows = this.rows();
                if (startrow < 0 || startrow >= rows)
                {
                    throw new CvException("startrow < 0 || startrow >= rows()");
                }

                if (endrow < 0 || endrow > rows)
                {
                    throw new CvException("endrow < 0 || endrow > rows()");
                }

                var p = ptr(startrow);

                unsafe
                {
#if OPENCV_DBGASSERT
                    if ((int)elemSize() * cols() * (endrow - startrow) % sizeof(T) != 0)
                    {
                        throw new CvException("(int)elemSize() * cols() * (endrow - startrow) % sizeof(T) != 0");
                    }
#endif

                    return new Span<T>(p.ToPointer(), (int)elemSize() * cols() * (endrow - startrow) / sizeof(T));
                }
            }
            else
            {
                int size0 = size(0);
                if (startrow < 0 || startrow >= size0)
                {
                    throw new CvException("startrow < 0 || startrow >= size(0)");
                }

                if (endrow < 0 || endrow > size0)
                {
                    throw new CvException("endrow < 0 || endrow > size(0)");
                }

                int size1 = 1;
                for (int i = 1; i < dims; ++i)
                {
                    size1 *= size(i);
                }

                var p = ptr(startrow);

                unsafe
                {
#if OPENCV_DBGASSERT
                    if ((int)elemSize() * size1 * (endrow - startrow) % sizeof(T) != 0)
                    {
                        throw new CvException("(int)elemSize() * size1 * (endrow - startrow) % sizeof(T) != 0");
                    }
#endif

                    return new Span<T>(p.ToPointer(), (int)elemSize() * size1 * (endrow - startrow) / sizeof(T));
                }
            }
        }

        /// <summary>
        /// Creates and returns a Span&lt;T&gt; representing a range of rows from the Mat object, defined by the specified Range.
        /// </summary>
        /// <remarks>
        /// This method calls <see cref="AsSpanRowRange{T}(int, int)"/> internally, using the start and end indices from the provided Range.
        /// The resulting Span&lt;T&gt; includes the elements from the index specified by <c>r.start</c> up to, but not including, <c>r.end</c>
        /// (half-open interval, matching <see cref="Mat.rowRange(Range)"/>).
        /// </remarks>
        /// <typeparam name="T">
        /// The type of the elements in the Span&lt;T&gt;. Must be unmanaged.
        /// </typeparam>
        /// <param name="r">
        /// The Range representing the start and end row indices.
        /// </param>
        /// <returns>
        /// A Span&lt;T&gt; representing the specified row range in the Mat object.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Span<T> AsSpanRowRange<T>(Range r) where T : unmanaged
        {
            return AsSpanRowRange<T>(r.start, r.end);
        }

        #endregion

    }
}
