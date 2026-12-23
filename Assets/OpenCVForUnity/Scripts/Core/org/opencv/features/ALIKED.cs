
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.FeaturesModule
{

    // C++: class ALIKED
    /// <summary>
    ///  ALIKED feature detector and descriptor extractor.
    /// </summary>
    /// <remarks>
    ///  ALIKED (A Lightweight Image KEYpoint Detector) is a CNN-based feature detector and descriptor
    ///  extractor, as described in @cite Zhao23 . It produces 128-dimensional float descriptors and
    ///  keypoints with sub-pixel accuracy.
    ///  
    ///  The model expects RGB input [1,3,H,W] and internally converts BGR images to RGB.
    /// </remarks>
    public class ALIKED : Feature2D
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
                        features_ALIKED_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal ALIKED(IntPtr addr) : base(addr)
        {

        }

        // internal usage only
        public static new ALIKED __fromPtr__(IntPtr addr)
        {
            return new ALIKED(addr);
        }

        //
        // C++: static Ptr_ALIKED cv::ALIKED::create(String modelPath, ALIKED_Params _params = ALIKED::Params())
        //

        /// <summary>
        ///  Creates ALIKED from a model file path.
        /// </summary>
        /// <param name="modelPath">
        /// Path to the ONNX model file.
        /// </param>
        /// <param name="params">
        /// ALIKED parameters.
        /// </param>
        public static ALIKED create(string modelPath, ALIKED_Params _params)
        {
            _params?.ThrowIfDisposed();

            return ALIKED.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_ALIKED_create_10(modelPath, _params.getNativeObjAddr())));

        }

        /// <summary>
        ///  Creates ALIKED from a model file path.
        /// </summary>
        /// <param name="modelPath">
        /// Path to the ONNX model file.
        /// </param>
        /// <param name="params">
        /// ALIKED parameters.
        /// </param>
        public static ALIKED create(string modelPath)
        {

            return ALIKED.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_ALIKED_create_11(modelPath)));

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++: static Ptr_ALIKED cv::ALIKED::create(String modelPath, ALIKED_Params _params = ALIKED::Params())
        [DllImport(LIBNAME)]
        private static extern IntPtr features_ALIKED_create_10(string modelPath, IntPtr _params_nativeObj);
        [DllImport(LIBNAME)]
        private static extern IntPtr features_ALIKED_create_11(string modelPath);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void features_ALIKED_delete(IntPtr nativeObj);

    }
}
