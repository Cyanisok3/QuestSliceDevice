
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.StereoModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.XimgprocModule
{

    // C++: class RFFeatureGetter
    /// <remarks>
    ///  @file
    ///  @date Jun 17, 2014
    ///  @author Yury Gitman
    /// </remarks>
    public class RFFeatureGetter : Algorithm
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
                        ximgproc_RFFeatureGetter_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal RFFeatureGetter(IntPtr addr) : base(addr)
        {

        }

        // internal usage only
        public static new RFFeatureGetter __fromPtr__(IntPtr addr)
        {
            return new RFFeatureGetter(addr);
        }

        //
        // C++:  void cv::ximgproc::RFFeatureGetter::getFeatures(Mat src, Mat features, int gnrmRad, int gsmthRad, int shrink, int outNum, int gradNum)
        //

        public void getFeatures(Mat src, Mat features, int gnrmRad, int gsmthRad, int shrink, int outNum, int gradNum)
        {
            ThrowIfDisposed();
            src?.ThrowIfDisposed();
            features?.ThrowIfDisposed();

            ximgproc_RFFeatureGetter_getFeatures_10(_nativeObj, src._nativeObj, features._nativeObj, gnrmRad, gsmthRad, shrink, outNum, gradNum);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:  void cv::ximgproc::RFFeatureGetter::getFeatures(Mat src, Mat features, int gnrmRad, int gsmthRad, int shrink, int outNum, int gradNum)
        [DllImport(LIBNAME)]
        private static extern void ximgproc_RFFeatureGetter_getFeatures_10(IntPtr nativeObj, IntPtr src_nativeObj, IntPtr features_nativeObj, int gnrmRad, int gsmthRad, int shrink, int outNum, int gradNum);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void ximgproc_RFFeatureGetter_delete(IntPtr nativeObj);

    }
}
