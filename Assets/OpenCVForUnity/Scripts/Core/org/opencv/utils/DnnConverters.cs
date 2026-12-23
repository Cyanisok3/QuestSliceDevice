#if !UNITY_WSA_10_0

using System;
using System.Buffers;
using System.Collections.Generic;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.Extensions;

namespace OpenCVForUnity.UtilsModule
{
    public partial class Converters
    {

        public static Mat vector_MatShape_to_Mat(List<MatOfInt> matshapes)
        {

            Mat res;
            int count = (matshapes != null) ? matshapes.Count : 0;
            if (count > 0)
            {
                res = New1D(count, CvType.CV_32SC2);
                Converters.List_Mat_to_Mat<MatOfInt>(matshapes, res, count);
            }
            else
            {
                res = New1D(0, CvType.CV_32SC2);
            }
            return res;
        }

        public static void Mat_to_vector_MatShape(Mat m, List<MatOfInt> matOfInts)
        {
            if (matOfInts == null)
            {
                throw new CvException("matOfInts == null");
            }

            int count = ValidateVectorMatAndGetCount(m, CvType.CV_32SC2);

            matOfInts.Clear();

            if (m.isContinuous())
            {
                unsafe
                {
                    int* ptr = (int*)m.dataAddr();

                    for (int i = 0; i < count; i++)
                    {
                        long addr = (((long)ptr[i * 2]) << 32) | (((long)ptr[i * 2 + 1]) & 0xffffffffL);
                        matOfInts.Add(MatOfInt.fromNativeAddr(new IntPtr(addr)));
                    }
                }
                return;
            }

            Vec2i[] buff = ArrayPool<Vec2i>.Shared.Rent(count);
            Span<Vec2i> buffSpan = buff.AsSpan(0, count);
            CopyMatToSpan<Vec2i>(m, buffSpan, count);
            for (int i = 0; i < buffSpan.Length; i++)
            {
                ref readonly Vec2i vec = ref buffSpan[i];
                long addr = (((long)vec.Item1) << 32) | (((long)vec.Item2) & 0xffffffffL);
                matOfInts.Add(MatOfInt.fromNativeAddr(new IntPtr(addr)));
            }

            ArrayPool<Vec2i>.Shared.Return(buff);
        }

        // vector_vector_MatShape
        public static Mat vector_vector_MatShape_to_Mat(List<List<MatOfInt>> vecMatOfInts, List<Mat> mats)
        {
            Mat res;
            int lCount = (vecMatOfInts != null) ? vecMatOfInts.Count : 0;
            if (lCount > 0)
            {
                foreach (List<MatOfInt> matList in vecMatOfInts)
                {
                    Mat mat = vector_MatShape_to_Mat(matList);
                    mats.Add(mat);
                }
                res = vector_Mat_to_Mat(mats);
            }
            else
            {
                res = New1D(0, CvType.CV_32SC2);
            }
            return res;
        }

        public static void Mat_to_vector_vector_MatShape(Mat m, List<List<MatOfInt>> vecMatOfInts)
        {
            if (vecMatOfInts == null)
            {
                throw new CvException("Output List can't be null");
            }

            if (m == null)
            {
                throw new CvException("Input Mat can't be null");
            }

            int count = ValidateVectorMatAndGetCount(m, CvType.CV_32SC2);

            vecMatOfInts.Clear();
            List<Mat> mats = new List<Mat>(count);
            Mat_to_vector_Mat(m, mats);
            foreach (Mat mi in mats)
            {
                List<MatOfInt> rowList = new List<MatOfInt>((int)mi.total());
                Mat_to_vector_MatShape(mi, rowList);
                vecMatOfInts.Add(rowList);
                mi.release();
            }
            mats.Clear();
        }

        public static void Mat_to_vector_Target(Mat m, List<int> targets)
        {
            if (m != null)
            {
                m.ThrowIfDisposed();
            }

            if (targets == null)
            {
                throw new CvException("targets == null");
            }

            int count = ValidateVectorMatAndGetCount(m, CvType.CV_32SC1);

            targets.Clear();
            for (int i = 0; i < count; i++)
            {
                targets.Add(0);
            }
            Converters.Mat_to_List_int(m, targets, count, CvType.CV_32SC1);
        }
    }
}
#endif
