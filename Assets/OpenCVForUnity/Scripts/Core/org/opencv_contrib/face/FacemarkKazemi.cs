
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.FaceModule
{

    // C++: class FacemarkKazemi

    public class FacemarkKazemi : Facemark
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
                        face_FacemarkKazemi_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal FacemarkKazemi(IntPtr addr) : base(addr)
        {

        }

        // internal usage only
        public static new FacemarkKazemi __fromPtr__(IntPtr addr)
        {
            return new FacemarkKazemi(addr);
        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void face_FacemarkKazemi_delete(IntPtr nativeObj);

    }
}
