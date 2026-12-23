
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.StereoModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.XimgprocModule
{

    // C++: class SelectiveSearchSegmentationStrategyColor
    /// <summary>
    ///  Color-based strategy for the selective search segmentation algorithm
    ///                          The class is implemented from the algorithm described in @cite uijlings2013selective.
    /// </summary>
    public class SelectiveSearchSegmentationStrategyColor : SelectiveSearchSegmentationStrategy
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
                        ximgproc_SelectiveSearchSegmentationStrategyColor_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal SelectiveSearchSegmentationStrategyColor(IntPtr addr) : base(addr)
        {

        }

        // internal usage only
        public static new SelectiveSearchSegmentationStrategyColor __fromPtr__(IntPtr addr)
        {
            return new SelectiveSearchSegmentationStrategyColor(addr);
        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void ximgproc_SelectiveSearchSegmentationStrategyColor_delete(IntPtr nativeObj);

    }
}
