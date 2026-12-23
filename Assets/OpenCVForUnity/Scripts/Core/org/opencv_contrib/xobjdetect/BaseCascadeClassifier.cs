
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.XobjdetectModule
{

    // C++: class BaseCascadeClassifier

    public class BaseCascadeClassifier : Algorithm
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
                        xobjdetect_BaseCascadeClassifier_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal BaseCascadeClassifier(IntPtr addr) : base(addr)
        {

        }

        // internal usage only
        public static new BaseCascadeClassifier __fromPtr__(IntPtr addr)
        {
            return new BaseCascadeClassifier(addr);
        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_BaseCascadeClassifier_delete(IntPtr nativeObj);

    }
}
