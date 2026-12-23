
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.FeaturesModule
{
    // C++: class Params

    public partial class ALIKED_Params : DisposableOpenCVObject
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
                        features_ALIKED_1Params_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal ALIKED_Params(IntPtr addr) : base(addr)
        {

        }

        public IntPtr getNativeObjAddr()
        {
            return _nativeObj;
        }

        // internal usage only
        public static ALIKED_Params __fromPtr__(IntPtr addr)
        {
            return new ALIKED_Params(addr);
        }

        //
        // C++:   cv::ALIKED::Params::Params()
        //

        public ALIKED_Params()
        {

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(features_ALIKED_1Params_ALIKED_1Params_10());

        }

        //
        // C++: Size ALIKED_Params::inputSize
        //

        public Size get_inputSize()
        {
            ThrowIfDisposed();

            double[] tmpArray = new double[2];
            features_ALIKED_1Params_get_1inputSize_10(_nativeObj, tmpArray);
            Size retVal = new Size(tmpArray);

            return retVal;
        }

        //
        // C++: void ALIKED_Params::inputSize
        //

        public void set_inputSize(Size inputSize)
        {
            ThrowIfDisposed();

            features_ALIKED_1Params_set_1inputSize_10(_nativeObj, inputSize.width, inputSize.height);

        }

        //
        // C++: bool ALIKED_Params::normalizeDescriptors
        //

        public bool get_normalizeDescriptors()
        {
            ThrowIfDisposed();

            return features_ALIKED_1Params_get_1normalizeDescriptors_10(_nativeObj);

        }

        //
        // C++: void ALIKED_Params::normalizeDescriptors
        //

        public void set_normalizeDescriptors(bool normalizeDescriptors)
        {
            ThrowIfDisposed();

            features_ALIKED_1Params_set_1normalizeDescriptors_10(_nativeObj, normalizeDescriptors);

        }

        //
        // C++: int ALIKED_Params::engine
        //

        public int get_engine()
        {
            ThrowIfDisposed();

            return features_ALIKED_1Params_get_1engine_10(_nativeObj);

        }

        //
        // C++: void ALIKED_Params::engine
        //

        public void set_engine(int engine)
        {
            ThrowIfDisposed();

            features_ALIKED_1Params_set_1engine_10(_nativeObj, engine);

        }

        //
        // C++: int ALIKED_Params::backend
        //

        public int get_backend()
        {
            ThrowIfDisposed();

            return features_ALIKED_1Params_get_1backend_10(_nativeObj);

        }

        //
        // C++: void ALIKED_Params::backend
        //

        public void set_backend(int backend)
        {
            ThrowIfDisposed();

            features_ALIKED_1Params_set_1backend_10(_nativeObj, backend);

        }

        //
        // C++: int ALIKED_Params::target
        //

        public int get_target()
        {
            ThrowIfDisposed();

            return features_ALIKED_1Params_get_1target_10(_nativeObj);

        }

        //
        // C++: void ALIKED_Params::target
        //

        public void set_target(int target)
        {
            ThrowIfDisposed();

            features_ALIKED_1Params_set_1target_10(_nativeObj, target);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:   cv::ALIKED::Params::Params()
        [DllImport(LIBNAME)]
        private static extern IntPtr features_ALIKED_1Params_ALIKED_1Params_10();

        // C++: Size ALIKED_Params::inputSize
        [DllImport(LIBNAME)]
        private static extern void features_ALIKED_1Params_get_1inputSize_10(IntPtr nativeObj, double[] retVal);

        // C++: void ALIKED_Params::inputSize
        [DllImport(LIBNAME)]
        private static extern void features_ALIKED_1Params_set_1inputSize_10(IntPtr nativeObj, double inputSize_width, double inputSize_height);

        // C++: bool ALIKED_Params::normalizeDescriptors
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool features_ALIKED_1Params_get_1normalizeDescriptors_10(IntPtr nativeObj);

        // C++: void ALIKED_Params::normalizeDescriptors
        [DllImport(LIBNAME)]
        private static extern void features_ALIKED_1Params_set_1normalizeDescriptors_10(IntPtr nativeObj, [MarshalAs(UnmanagedType.U1)] bool normalizeDescriptors);

        // C++: int ALIKED_Params::engine
        [DllImport(LIBNAME)]
        private static extern int features_ALIKED_1Params_get_1engine_10(IntPtr nativeObj);

        // C++: void ALIKED_Params::engine
        [DllImport(LIBNAME)]
        private static extern void features_ALIKED_1Params_set_1engine_10(IntPtr nativeObj, int engine);

        // C++: int ALIKED_Params::backend
        [DllImport(LIBNAME)]
        private static extern int features_ALIKED_1Params_get_1backend_10(IntPtr nativeObj);

        // C++: void ALIKED_Params::backend
        [DllImport(LIBNAME)]
        private static extern void features_ALIKED_1Params_set_1backend_10(IntPtr nativeObj, int backend);

        // C++: int ALIKED_Params::target
        [DllImport(LIBNAME)]
        private static extern int features_ALIKED_1Params_get_1target_10(IntPtr nativeObj);

        // C++: void ALIKED_Params::target
        [DllImport(LIBNAME)]
        private static extern void features_ALIKED_1Params_set_1target_10(IntPtr nativeObj, int target);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void features_ALIKED_1Params_delete(IntPtr nativeObj);

    }
}
