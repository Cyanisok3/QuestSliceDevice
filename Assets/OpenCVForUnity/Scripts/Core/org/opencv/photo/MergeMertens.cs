
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.PhotoModule
{

    // C++: class MergeMertens
    /// <summary>
    ///  Pixels are weighted using contrast, saturation and well-exposedness measures, than images are
    ///  combined using laplacian pyramids.
    /// </summary>
    /// <remarks>
    ///  The resulting image weight is constructed as weighted average of contrast, saturation and
    ///  well-exposedness measures.
    ///  
    ///  The resulting image doesn't require tonemapping and can be converted to 8-bit image by multiplying
    ///  by 255, but it's recommended to apply gamma correction and/or linear tonemapping.
    ///  
    ///  For more information see @cite MK07 .
    /// </remarks>
    public class MergeMertens : MergeExposures
    {

        protected override void Dispose(bool disposing)
        {

            try
            {
                if (disposing)
                {
                }
                if (IsEnabledDispose)
                {
                    if (_nativeObj != IntPtr.Zero)
                    {
                        photo_MergeMertens_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal MergeMertens(IntPtr addr) : base(addr)
        {

        }

        // internal usage only
        public static new MergeMertens __fromPtr__(IntPtr addr)
        {
            return new MergeMertens(addr);
        }

        //
        // C++:  void cv::MergeMertens::process(vector_Mat src, Mat& dst, Mat times, Mat response)
        //

        public override void process(List<Mat> src, Mat dst, Mat times, Mat response)
        {
            ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            times?.ThrowIfDisposed();
            response?.ThrowIfDisposed();
            using Mat src_mat = Converters.vector_Mat_to_Mat(src);
            photo_MergeMertens_process_10(_nativeObj, src_mat._nativeObj, dst._nativeObj, times._nativeObj, response._nativeObj);

        }

        //
        // C++:  void cv::MergeMertens::process(vector_Mat src, Mat& dst)
        //

        /// <summary>
        ///  Short version of process, that doesn't take extra arguments.
        /// </summary>
        /// <param name="src">
        /// vector of input images
        /// </param>
        /// <param name="dst">
        /// result image
        /// </param>
        public void process(List<Mat> src, Mat dst)
        {
            ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            using Mat src_mat = Converters.vector_Mat_to_Mat(src);
            photo_MergeMertens_process_11(_nativeObj, src_mat._nativeObj, dst._nativeObj);

        }

        //
        // C++:  float cv::MergeMertens::getContrastWeight()
        //

        public float getContrastWeight()
        {
            ThrowIfDisposed();

            return photo_MergeMertens_getContrastWeight_10(_nativeObj);

        }

        //
        // C++:  void cv::MergeMertens::setContrastWeight(float contrast_weiht)
        //

        public void setContrastWeight(float contrast_weiht)
        {
            ThrowIfDisposed();

            photo_MergeMertens_setContrastWeight_10(_nativeObj, contrast_weiht);

        }

        //
        // C++:  float cv::MergeMertens::getSaturationWeight()
        //

        public float getSaturationWeight()
        {
            ThrowIfDisposed();

            return photo_MergeMertens_getSaturationWeight_10(_nativeObj);

        }

        //
        // C++:  void cv::MergeMertens::setSaturationWeight(float saturation_weight)
        //

        public void setSaturationWeight(float saturation_weight)
        {
            ThrowIfDisposed();

            photo_MergeMertens_setSaturationWeight_10(_nativeObj, saturation_weight);

        }

        //
        // C++:  float cv::MergeMertens::getExposureWeight()
        //

        public float getExposureWeight()
        {
            ThrowIfDisposed();

            return photo_MergeMertens_getExposureWeight_10(_nativeObj);

        }

        //
        // C++:  void cv::MergeMertens::setExposureWeight(float exposure_weight)
        //

        public void setExposureWeight(float exposure_weight)
        {
            ThrowIfDisposed();

            photo_MergeMertens_setExposureWeight_10(_nativeObj, exposure_weight);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:  void cv::MergeMertens::process(vector_Mat src, Mat& dst, Mat times, Mat response)
        [DllImport(LIBNAME)]
        private static extern void photo_MergeMertens_process_10(IntPtr nativeObj, IntPtr src_mat_nativeObj, IntPtr dst_nativeObj, IntPtr times_nativeObj, IntPtr response_nativeObj);

        // C++:  void cv::MergeMertens::process(vector_Mat src, Mat& dst)
        [DllImport(LIBNAME)]
        private static extern void photo_MergeMertens_process_11(IntPtr nativeObj, IntPtr src_mat_nativeObj, IntPtr dst_nativeObj);

        // C++:  float cv::MergeMertens::getContrastWeight()
        [DllImport(LIBNAME)]
        private static extern float photo_MergeMertens_getContrastWeight_10(IntPtr nativeObj);

        // C++:  void cv::MergeMertens::setContrastWeight(float contrast_weiht)
        [DllImport(LIBNAME)]
        private static extern void photo_MergeMertens_setContrastWeight_10(IntPtr nativeObj, float contrast_weiht);

        // C++:  float cv::MergeMertens::getSaturationWeight()
        [DllImport(LIBNAME)]
        private static extern float photo_MergeMertens_getSaturationWeight_10(IntPtr nativeObj);

        // C++:  void cv::MergeMertens::setSaturationWeight(float saturation_weight)
        [DllImport(LIBNAME)]
        private static extern void photo_MergeMertens_setSaturationWeight_10(IntPtr nativeObj, float saturation_weight);

        // C++:  float cv::MergeMertens::getExposureWeight()
        [DllImport(LIBNAME)]
        private static extern float photo_MergeMertens_getExposureWeight_10(IntPtr nativeObj);

        // C++:  void cv::MergeMertens::setExposureWeight(float exposure_weight)
        [DllImport(LIBNAME)]
        private static extern void photo_MergeMertens_setExposureWeight_10(IntPtr nativeObj, float exposure_weight);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void photo_MergeMertens_delete(IntPtr nativeObj);

    }
}
