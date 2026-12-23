
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.StereoModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.XimgprocModule
{

    // C++: class SelectiveSearchSegmentationStrategySize
    /// <summary>
    ///  Size-based strategy for the selective search segmentation algorithm
    ///                          The class is implemented from the algorithm described in @cite uijlings2013selective.
    /// </summary>
    public class SelectiveSearchSegmentationStrategySize : SelectiveSearchSegmentationStrategy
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
                        ximgproc_SelectiveSearchSegmentationStrategySize_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal SelectiveSearchSegmentationStrategySize(IntPtr addr) : base(addr)
        {

        }

        // internal usage only
        public static new SelectiveSearchSegmentationStrategySize __fromPtr__(IntPtr addr)
        {
            return new SelectiveSearchSegmentationStrategySize(addr);
        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void ximgproc_SelectiveSearchSegmentationStrategySize_delete(IntPtr nativeObj);

    }
}
