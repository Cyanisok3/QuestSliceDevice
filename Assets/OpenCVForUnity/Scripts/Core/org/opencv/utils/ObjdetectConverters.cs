using System;
using System.Buffers;
using System.Collections.Generic;
using OpenCVForUnity.CoreModule;

namespace OpenCVForUnity.UtilsModule
{
    public partial class Converters
    {
        /// <summary>
        /// Separator byte for byte array (Unit Separator)
        /// </summary>
        private const byte BYTE_VECTOR_SEPARATOR = 0x1F;

        public static Mat NativeByteArray_to_Mat(byte[] bytes)
        {
            Mat res;

            if (bytes != null && bytes.Length > 0)
            {
                res = New1D(bytes.Length, CvType.CV_8UC1);
                CopyArrayToMat<byte>(bytes, res, bytes.Length);
            }
            else
            {
                res = New1D(0, CvType.CV_8UC1);
            }

            return res;
        }

        public static void Mat_to_NativeByteArray(Mat m, ref byte[] bytes)
        {
            if (m != null)
            {
                m.ThrowIfDisposed();
            }

            int count = ValidateVectorMatAndGetCount(m, CvType.CV_8UC1);

            if (count > 0)
            {
                // Initialize bytes if null or insufficient size
                if (bytes == null || bytes.Length < count)
                {
                    bytes = new byte[count];
                }

                if (m.isContinuous())
                {
                    unsafe
                    {
                        Span<byte> buff = new Span<byte>((void*)m.dataAddr(), count);
                        buff.CopyTo(bytes);
                    }
                }
                else
                {
                    CopyMatToArray<byte>(m, bytes, count);
                }
            }
            else
            {
                bytes = null;
            }
        }

        public static Mat vector_NativeByteArray_to_Mat(List<byte[]> bytes)
        {
            Mat res;

            int count = (bytes != null) ? bytes.Count : 0;
            if (count > 0)
            {
                int totalLength = 0;
                for (int i = 0; i < count; i++)
                {
                    // Add only separator byte for null or empty array, otherwise element + separator byte
                    totalLength += (bytes[i] == null || bytes[i].Length == 0) ? 1 : bytes[i].Length + 1;
                }

                byte[] concatBytes = ArrayPool<byte>.Shared.Rent(totalLength);
                Span<byte> concatSpan = concatBytes;

                int index = 0;
                for (int i = 0; i < count; i++)
                {
                    if (bytes[i] != null && bytes[i].Length > 0)
                    {
                        bytes[i].AsSpan().CopyTo(concatSpan.Slice(index));
                        index += bytes[i].Length;
                    }
                    concatSpan[index] = BYTE_VECTOR_SEPARATOR; // Separate with Unit Separator
                    index++;
                }

                res = New1D(index, CvType.CV_8UC1);
                CopyArrayToMat<byte>(concatBytes, res, index);

                ArrayPool<byte>.Shared.Return(concatBytes);
            }
            else
            {
                res = New1D(0, CvType.CV_8UC1);
            }

            return res;
        }

        public static void Mat_to_vector_NativeByteArray(Mat m, List<byte[]> bytes)
        {
            if (m != null)
            {
                m.ThrowIfDisposed();
            }

            if (bytes == null)
            {
                throw new CvException("bytes == null");
            }

            int count = ValidateVectorMatAndGetCount(m, CvType.CV_8UC1);

            bytes.Clear();

            if (count > 0)
            {
                byte[] matData = ArrayPool<byte>.Shared.Rent(count);

                if (m.isContinuous())
                {
                    unsafe
                    {
                        Span<byte> buff = new Span<byte>((void*)m.dataAddr(), count);
                        buff.CopyTo(matData);
                    }
                }
                else
                {
                    CopyMatToArray<byte>(m, matData, count);
                }

                Span<byte> dataSpan = new Span<byte>(matData, 0, count);

                while (true)
                {
                    int index = MemoryExtensions.IndexOf<byte>(dataSpan, BYTE_VECTOR_SEPARATOR);
                    if (index < 0)
                    {
                        break;
                    }

                    byte[] currentArray = new byte[index];
                    dataSpan.Slice(0, index).CopyTo(currentArray);
                    bytes.Add(currentArray);

                    dataSpan = dataSpan.Slice(index + 1);
                }

                ArrayPool<byte>.Shared.Return(matData);
            }
        }
    }
}
