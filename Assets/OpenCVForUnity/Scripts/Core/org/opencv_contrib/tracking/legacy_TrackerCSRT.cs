
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;
using OpenCVForUnity.VideoModule;

namespace OpenCVForUnity.TrackingModule
{

    // C++: class TrackerCSRT
    /// <summary>
    ///  the CSRT tracker
    /// </summary>
    /// <remarks>
    ///  The implementation is based on @cite Lukezic_IJCV2018 Discriminative Correlation Filter with Channel and Spatial Reliability
    /// </remarks>
    public class legacy_TrackerCSRT : legacy_Tracker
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
                        tracking_legacy_1TrackerCSRT_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal legacy_TrackerCSRT(IntPtr addr) : base(addr)
        {

        }

        // internal usage only
        public static new legacy_TrackerCSRT __fromPtr__(IntPtr addr)
        {
            return new legacy_TrackerCSRT(addr);
        }

        //
        // C++: static Ptr_legacy_TrackerCSRT cv::legacy::TrackerCSRT::create()
        //

        /// <summary>
        ///  Constructor
        /// </summary>
        /// <param name="parameters">
        /// CSRT parameters TrackerCSRT::Params
        /// </param>
        public static legacy_TrackerCSRT create()
        {

            return legacy_TrackerCSRT.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(tracking_legacy_1TrackerCSRT_create_10()));

        }

        //
        // C++:  void cv::legacy::TrackerCSRT::setInitialMask(Mat mask)
        //

        public void setInitialMask(Mat mask)
        {
            ThrowIfDisposed();
            mask?.ThrowIfDisposed();

            tracking_legacy_1TrackerCSRT_setInitialMask_10(_nativeObj, mask._nativeObj);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++: static Ptr_legacy_TrackerCSRT cv::legacy::TrackerCSRT::create()
        [DllImport(LIBNAME)]
        private static extern IntPtr tracking_legacy_1TrackerCSRT_create_10();

        // C++:  void cv::legacy::TrackerCSRT::setInitialMask(Mat mask)
        [DllImport(LIBNAME)]
        private static extern void tracking_legacy_1TrackerCSRT_setInitialMask_10(IntPtr nativeObj, IntPtr mask_nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void tracking_legacy_1TrackerCSRT_delete(IntPtr nativeObj);

    }
}
