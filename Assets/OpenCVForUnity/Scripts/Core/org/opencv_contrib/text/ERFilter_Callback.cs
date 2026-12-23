#if !UNITY_WSA_10_0

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.TextModule
{
    // C++: class Callback
    /// <summary>
    ///  Callback with the classifier is made a class.
    /// </summary>
    /// <remarks>
    ///      By doing it we hide SVM, Boost etc. Developers can provide their own classifiers to the
    ///      ERFilter algorithm.
    /// </remarks>
    public class ERFilter_Callback : DisposableOpenCVObject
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
                        text_ERFilter_1Callback_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal ERFilter_Callback(IntPtr addr) : base(addr)
        {

        }

        public IntPtr getNativeObjAddr()
        {
            return _nativeObj;
        }

        // internal usage only
        public static ERFilter_Callback __fromPtr__(IntPtr addr)
        {
            return new ERFilter_Callback(addr);
        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void text_ERFilter_1Callback_delete(IntPtr nativeObj);

    }
}

#endif
