
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
#if !UNITY_WSA_10_0
using OpenCVForUnity.DnnModule;
#endif
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.ObjdetectModule
{
    // C++: class Params
    /// <summary>
    ///  QR code encoder parameters.
    /// </summary>
    public class QRCodeEncoder_Params : DisposableOpenCVObject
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
                        objdetect_QRCodeEncoder_1Params_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal QRCodeEncoder_Params(IntPtr addr) : base(addr)
        {

        }

        public IntPtr getNativeObjAddr()
        {
            return _nativeObj;
        }

        // internal usage only
        public static QRCodeEncoder_Params __fromPtr__(IntPtr addr)
        {
            return new QRCodeEncoder_Params(addr);
        }

        //
        // C++:   cv::QRCodeEncoder::Params::Params()
        //

        public QRCodeEncoder_Params()
        {

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(objdetect_QRCodeEncoder_1Params_QRCodeEncoder_1Params_10());

        }

        //
        // C++: int QRCodeEncoder_Params::version
        //

        public int get_version()
        {
            ThrowIfDisposed();

            return objdetect_QRCodeEncoder_1Params_get_1version_10(_nativeObj);

        }

        //
        // C++: void QRCodeEncoder_Params::version
        //

        public void set_version(int version)
        {
            ThrowIfDisposed();

            objdetect_QRCodeEncoder_1Params_set_1version_10(_nativeObj, version);

        }

        //
        // C++: QRCodeEncoder_CorrectionLevel QRCodeEncoder_Params::correction_level
        //

        public int get_correction_level()
        {
            ThrowIfDisposed();

            return objdetect_QRCodeEncoder_1Params_get_1correction_1level_10(_nativeObj);

        }

        //
        // C++: void QRCodeEncoder_Params::correction_level
        //

        public void set_correction_level(int correction_level)
        {
            ThrowIfDisposed();

            objdetect_QRCodeEncoder_1Params_set_1correction_1level_10(_nativeObj, correction_level);

        }

        //
        // C++: QRCodeEncoder_EncodeMode QRCodeEncoder_Params::mode
        //

        public int get_mode()
        {
            ThrowIfDisposed();

            return objdetect_QRCodeEncoder_1Params_get_1mode_10(_nativeObj);

        }

        //
        // C++: void QRCodeEncoder_Params::mode
        //

        public void set_mode(int mode)
        {
            ThrowIfDisposed();

            objdetect_QRCodeEncoder_1Params_set_1mode_10(_nativeObj, mode);

        }

        //
        // C++: int QRCodeEncoder_Params::structure_number
        //

        public int get_structure_number()
        {
            ThrowIfDisposed();

            return objdetect_QRCodeEncoder_1Params_get_1structure_1number_10(_nativeObj);

        }

        //
        // C++: void QRCodeEncoder_Params::structure_number
        //

        public void set_structure_number(int structure_number)
        {
            ThrowIfDisposed();

            objdetect_QRCodeEncoder_1Params_set_1structure_1number_10(_nativeObj, structure_number);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:   cv::QRCodeEncoder::Params::Params()
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_QRCodeEncoder_1Params_QRCodeEncoder_1Params_10();

        // C++: int QRCodeEncoder_Params::version
        [DllImport(LIBNAME)]
        private static extern int objdetect_QRCodeEncoder_1Params_get_1version_10(IntPtr nativeObj);

        // C++: void QRCodeEncoder_Params::version
        [DllImport(LIBNAME)]
        private static extern void objdetect_QRCodeEncoder_1Params_set_1version_10(IntPtr nativeObj, int version);

        // C++: QRCodeEncoder_CorrectionLevel QRCodeEncoder_Params::correction_level
        [DllImport(LIBNAME)]
        private static extern int objdetect_QRCodeEncoder_1Params_get_1correction_1level_10(IntPtr nativeObj);

        // C++: void QRCodeEncoder_Params::correction_level
        [DllImport(LIBNAME)]
        private static extern void objdetect_QRCodeEncoder_1Params_set_1correction_1level_10(IntPtr nativeObj, int correction_level);

        // C++: QRCodeEncoder_EncodeMode QRCodeEncoder_Params::mode
        [DllImport(LIBNAME)]
        private static extern int objdetect_QRCodeEncoder_1Params_get_1mode_10(IntPtr nativeObj);

        // C++: void QRCodeEncoder_Params::mode
        [DllImport(LIBNAME)]
        private static extern void objdetect_QRCodeEncoder_1Params_set_1mode_10(IntPtr nativeObj, int mode);

        // C++: int QRCodeEncoder_Params::structure_number
        [DllImport(LIBNAME)]
        private static extern int objdetect_QRCodeEncoder_1Params_get_1structure_1number_10(IntPtr nativeObj);

        // C++: void QRCodeEncoder_Params::structure_number
        [DllImport(LIBNAME)]
        private static extern void objdetect_QRCodeEncoder_1Params_set_1structure_1number_10(IntPtr nativeObj, int structure_number);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void objdetect_QRCodeEncoder_1Params_delete(IntPtr nativeObj);

    }
}
