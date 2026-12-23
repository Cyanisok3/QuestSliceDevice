
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;
using Range = OpenCVForUnity.CoreModule.Range;

namespace OpenCVForUnity.ImgprocModule
{
    // C++: class Filter2DParams

    public class Filter2DParams : DisposableOpenCVObject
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
                        imgproc_Filter2DParams_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal Filter2DParams(IntPtr addr) : base(addr)
        {

        }

        public IntPtr getNativeObjAddr()
        {
            return _nativeObj;
        }

        // internal usage only
        public static Filter2DParams __fromPtr__(IntPtr addr)
        {
            return new Filter2DParams(addr);
        }

        //
        // C++: int Filter2DParams::anchorX
        //

        public int get_anchorX()
        {
            ThrowIfDisposed();

            return imgproc_Filter2DParams_get_1anchorX_10(_nativeObj);

        }

        //
        // C++: void Filter2DParams::anchorX
        //

        public void set_anchorX(int anchorX)
        {
            ThrowIfDisposed();

            imgproc_Filter2DParams_set_1anchorX_10(_nativeObj, anchorX);

        }

        //
        // C++: int Filter2DParams::anchorY
        //

        public int get_anchorY()
        {
            ThrowIfDisposed();

            return imgproc_Filter2DParams_get_1anchorY_10(_nativeObj);

        }

        //
        // C++: void Filter2DParams::anchorY
        //

        public void set_anchorY(int anchorY)
        {
            ThrowIfDisposed();

            imgproc_Filter2DParams_set_1anchorY_10(_nativeObj, anchorY);

        }

        //
        // C++: int Filter2DParams::borderType
        //

        public int get_borderType()
        {
            ThrowIfDisposed();

            return imgproc_Filter2DParams_get_1borderType_10(_nativeObj);

        }

        //
        // C++: void Filter2DParams::borderType
        //

        public void set_borderType(int borderType)
        {
            ThrowIfDisposed();

            imgproc_Filter2DParams_set_1borderType_10(_nativeObj, borderType);

        }

        //
        // C++: int Filter2DParams::ddepth
        //

        public int get_ddepth()
        {
            ThrowIfDisposed();

            return imgproc_Filter2DParams_get_1ddepth_10(_nativeObj);

        }

        //
        // C++: void Filter2DParams::ddepth
        //

        public void set_ddepth(int ddepth)
        {
            ThrowIfDisposed();

            imgproc_Filter2DParams_set_1ddepth_10(_nativeObj, ddepth);

        }

        //
        // C++: double Filter2DParams::scale
        //

        public double get_scale()
        {
            ThrowIfDisposed();

            return imgproc_Filter2DParams_get_1scale_10(_nativeObj);

        }

        //
        // C++: void Filter2DParams::scale
        //

        public void set_scale(double scale)
        {
            ThrowIfDisposed();

            imgproc_Filter2DParams_set_1scale_10(_nativeObj, scale);

        }

        //
        // C++: double Filter2DParams::shift
        //

        public double get_shift()
        {
            ThrowIfDisposed();

            return imgproc_Filter2DParams_get_1shift_10(_nativeObj);

        }

        //
        // C++: void Filter2DParams::shift
        //

        public void set_shift(double shift)
        {
            ThrowIfDisposed();

            imgproc_Filter2DParams_set_1shift_10(_nativeObj, shift);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++: int Filter2DParams::anchorX
        [DllImport(LIBNAME)]
        private static extern int imgproc_Filter2DParams_get_1anchorX_10(IntPtr nativeObj);

        // C++: void Filter2DParams::anchorX
        [DllImport(LIBNAME)]
        private static extern void imgproc_Filter2DParams_set_1anchorX_10(IntPtr nativeObj, int anchorX);

        // C++: int Filter2DParams::anchorY
        [DllImport(LIBNAME)]
        private static extern int imgproc_Filter2DParams_get_1anchorY_10(IntPtr nativeObj);

        // C++: void Filter2DParams::anchorY
        [DllImport(LIBNAME)]
        private static extern void imgproc_Filter2DParams_set_1anchorY_10(IntPtr nativeObj, int anchorY);

        // C++: int Filter2DParams::borderType
        [DllImport(LIBNAME)]
        private static extern int imgproc_Filter2DParams_get_1borderType_10(IntPtr nativeObj);

        // C++: void Filter2DParams::borderType
        [DllImport(LIBNAME)]
        private static extern void imgproc_Filter2DParams_set_1borderType_10(IntPtr nativeObj, int borderType);

        // C++: int Filter2DParams::ddepth
        [DllImport(LIBNAME)]
        private static extern int imgproc_Filter2DParams_get_1ddepth_10(IntPtr nativeObj);

        // C++: void Filter2DParams::ddepth
        [DllImport(LIBNAME)]
        private static extern void imgproc_Filter2DParams_set_1ddepth_10(IntPtr nativeObj, int ddepth);

        // C++: double Filter2DParams::scale
        [DllImport(LIBNAME)]
        private static extern double imgproc_Filter2DParams_get_1scale_10(IntPtr nativeObj);

        // C++: void Filter2DParams::scale
        [DllImport(LIBNAME)]
        private static extern void imgproc_Filter2DParams_set_1scale_10(IntPtr nativeObj, double scale);

        // C++: double Filter2DParams::shift
        [DllImport(LIBNAME)]
        private static extern double imgproc_Filter2DParams_get_1shift_10(IntPtr nativeObj);

        // C++: void Filter2DParams::shift
        [DllImport(LIBNAME)]
        private static extern void imgproc_Filter2DParams_set_1shift_10(IntPtr nativeObj, double shift);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void imgproc_Filter2DParams_delete(IntPtr nativeObj);

    }
}
