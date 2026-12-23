#if !UNITY_WSA_10_0

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.TextModule
{
    // C++: class TextDetector
    /// <summary>
    ///  An abstract class providing interface for text detection algorithms
    /// </summary>
    public class TextDetector : DisposableOpenCVObject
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
                        text_TextDetector_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal TextDetector(IntPtr addr) : base(addr)
        {

        }

        public IntPtr getNativeObjAddr()
        {
            return _nativeObj;
        }

        // internal usage only
        public static TextDetector __fromPtr__(IntPtr addr)
        {
            return new TextDetector(addr);
        }

        //
        // C++:  void cv::text::TextDetector::detect(Mat inputImage, vector_Rect& Bbox, vector_float& confidence)
        //

        /// <summary>
        ///  Method that provides a quick and simple interface to detect text inside an image
        /// </summary>
        /// <param name="inputImage">
        /// an image to process
        /// </param>
        /// <param name="Bbox">
        /// a vector of Rect that will store the detected word bounding box
        /// </param>
        /// <param name="confidence">
        /// a vector of float that will be updated with the confidence the classifier has for the selected bounding box
        /// </param>
        public virtual void detect(Mat inputImage, MatOfRect Bbox, MatOfFloat confidence)
        {
            ThrowIfDisposed();
            inputImage?.ThrowIfDisposed();
            Bbox?.ThrowIfDisposed();
            confidence?.ThrowIfDisposed();
            Mat Bbox_mat = Bbox;
            Mat confidence_mat = confidence;
            text_TextDetector_detect_10(_nativeObj, inputImage._nativeObj, Bbox_mat._nativeObj, confidence_mat._nativeObj);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:  void cv::text::TextDetector::detect(Mat inputImage, vector_Rect& Bbox, vector_float& confidence)
        [DllImport(LIBNAME)]
        private static extern void text_TextDetector_detect_10(IntPtr nativeObj, IntPtr inputImage_nativeObj, IntPtr Bbox_mat_nativeObj, IntPtr confidence_mat_nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void text_TextDetector_delete(IntPtr nativeObj);

    }
}

#endif
