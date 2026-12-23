
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;
using OpenCVForUnity.VideoModule;

namespace OpenCVForUnity.BgsegmModule
{
    // C++: class BackgroundSubtractorLSBPDesc
    /// <summary>
    ///  This is for calculation of the LSBP descriptors.
    /// </summary>
    public class BackgroundSubtractorLSBPDesc : DisposableOpenCVObject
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
                        bgsegm_BackgroundSubtractorLSBPDesc_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal BackgroundSubtractorLSBPDesc(IntPtr addr) : base(addr)
        {

        }

        public IntPtr getNativeObjAddr()
        {
            return _nativeObj;
        }

        // internal usage only
        public static BackgroundSubtractorLSBPDesc __fromPtr__(IntPtr addr)
        {
            return new BackgroundSubtractorLSBPDesc(addr);
        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void bgsegm_BackgroundSubtractorLSBPDesc_delete(IntPtr nativeObj);

    }
}
