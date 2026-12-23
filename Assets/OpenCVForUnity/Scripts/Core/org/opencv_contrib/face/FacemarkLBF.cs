
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.FaceModule
{

    // C++: class FacemarkLBF

    public class FacemarkLBF : FacemarkTrain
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
                        face_FacemarkLBF_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal FacemarkLBF(IntPtr addr) : base(addr)
        {

        }

        // internal usage only
        public static new FacemarkLBF __fromPtr__(IntPtr addr)
        {
            return new FacemarkLBF(addr);
        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void face_FacemarkLBF_delete(IntPtr nativeObj);

    }
}
