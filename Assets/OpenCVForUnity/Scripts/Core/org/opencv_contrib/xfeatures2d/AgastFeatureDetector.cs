
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.FeaturesModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.Xfeatures2dModule
{

    // C++: class AgastFeatureDetector
    /// <summary>
    ///  Wrapping class for feature detection using the AGAST method. :
    /// </summary>
    public class AgastFeatureDetector : Feature2D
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
                        xfeatures2d_AgastFeatureDetector_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal AgastFeatureDetector(IntPtr addr) : base(addr)
        {

        }

        // internal usage only
        public static new AgastFeatureDetector __fromPtr__(IntPtr addr)
        {
            return new AgastFeatureDetector(addr);
        }

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int AGAST_5_8 = 0;

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int AGAST_7_12d = 1;

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int AGAST_7_12s = 2;

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int OAST_9_16 = 3;

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int THRESHOLD = 10000;

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int NONMAX_SUPPRESSION = 10001;

        //
        // C++: static Ptr_AgastFeatureDetector cv::xfeatures2d::AgastFeatureDetector::create(int threshold = 10, bool nonmaxSuppression = true, int type = AgastFeatureDetector::OAST_9_16)
        //

        public static AgastFeatureDetector create(int threshold, bool nonmaxSuppression, int type)
        {

            return AgastFeatureDetector.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(xfeatures2d_AgastFeatureDetector_create_10(threshold, nonmaxSuppression, type)));

        }

        public static AgastFeatureDetector create(int threshold, bool nonmaxSuppression)
        {

            return AgastFeatureDetector.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(xfeatures2d_AgastFeatureDetector_create_11(threshold, nonmaxSuppression)));

        }

        public static AgastFeatureDetector create(int threshold)
        {

            return AgastFeatureDetector.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(xfeatures2d_AgastFeatureDetector_create_12(threshold)));

        }

        public static AgastFeatureDetector create()
        {

            return AgastFeatureDetector.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(xfeatures2d_AgastFeatureDetector_create_13()));

        }

        //
        // C++:  void cv::xfeatures2d::AgastFeatureDetector::setThreshold(int threshold)
        //

        public void setThreshold(int threshold)
        {
            ThrowIfDisposed();

            xfeatures2d_AgastFeatureDetector_setThreshold_10(_nativeObj, threshold);

        }

        //
        // C++:  int cv::xfeatures2d::AgastFeatureDetector::getThreshold()
        //

        public int getThreshold()
        {
            ThrowIfDisposed();

            return xfeatures2d_AgastFeatureDetector_getThreshold_10(_nativeObj);

        }

        //
        // C++:  void cv::xfeatures2d::AgastFeatureDetector::setNonmaxSuppression(bool f)
        //

        public void setNonmaxSuppression(bool f)
        {
            ThrowIfDisposed();

            xfeatures2d_AgastFeatureDetector_setNonmaxSuppression_10(_nativeObj, f);

        }

        //
        // C++:  bool cv::xfeatures2d::AgastFeatureDetector::getNonmaxSuppression()
        //

        public bool getNonmaxSuppression()
        {
            ThrowIfDisposed();

            return xfeatures2d_AgastFeatureDetector_getNonmaxSuppression_10(_nativeObj);

        }

        //
        // C++:  void cv::xfeatures2d::AgastFeatureDetector::setType(int type)
        //

        public void setType(int type)
        {
            ThrowIfDisposed();

            xfeatures2d_AgastFeatureDetector_setType_10(_nativeObj, type);

        }

        //
        // C++:  int cv::xfeatures2d::AgastFeatureDetector::getType()
        //

        public int getType()
        {
            ThrowIfDisposed();

            return xfeatures2d_AgastFeatureDetector_getType_10(_nativeObj);

        }

        //
        // C++:  String cv::xfeatures2d::AgastFeatureDetector::getDefaultName()
        //

        public override string getDefaultName()
        {
            ThrowIfDisposed();

            IntPtr strPtr = DisposableObject.ThrowIfNullIntPtr(DisposableObject.ThrowIfNullIntPtr(xfeatures2d_AgastFeatureDetector_getDefaultName_10(_nativeObj)));
            string retVal = Marshal.PtrToStringAnsi(strPtr);
            InternalUtils.FreeStringCopy(strPtr);

            return retVal;
        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++: static Ptr_AgastFeatureDetector cv::xfeatures2d::AgastFeatureDetector::create(int threshold = 10, bool nonmaxSuppression = true, int type = AgastFeatureDetector::OAST_9_16)
        [DllImport(LIBNAME)]
        private static extern IntPtr xfeatures2d_AgastFeatureDetector_create_10(int threshold, [MarshalAs(UnmanagedType.U1)] bool nonmaxSuppression, int type);
        [DllImport(LIBNAME)]
        private static extern IntPtr xfeatures2d_AgastFeatureDetector_create_11(int threshold, [MarshalAs(UnmanagedType.U1)] bool nonmaxSuppression);
        [DllImport(LIBNAME)]
        private static extern IntPtr xfeatures2d_AgastFeatureDetector_create_12(int threshold);
        [DllImport(LIBNAME)]
        private static extern IntPtr xfeatures2d_AgastFeatureDetector_create_13();

        // C++:  void cv::xfeatures2d::AgastFeatureDetector::setThreshold(int threshold)
        [DllImport(LIBNAME)]
        private static extern void xfeatures2d_AgastFeatureDetector_setThreshold_10(IntPtr nativeObj, int threshold);

        // C++:  int cv::xfeatures2d::AgastFeatureDetector::getThreshold()
        [DllImport(LIBNAME)]
        private static extern int xfeatures2d_AgastFeatureDetector_getThreshold_10(IntPtr nativeObj);

        // C++:  void cv::xfeatures2d::AgastFeatureDetector::setNonmaxSuppression(bool f)
        [DllImport(LIBNAME)]
        private static extern void xfeatures2d_AgastFeatureDetector_setNonmaxSuppression_10(IntPtr nativeObj, [MarshalAs(UnmanagedType.U1)] bool f);

        // C++:  bool cv::xfeatures2d::AgastFeatureDetector::getNonmaxSuppression()
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool xfeatures2d_AgastFeatureDetector_getNonmaxSuppression_10(IntPtr nativeObj);

        // C++:  void cv::xfeatures2d::AgastFeatureDetector::setType(int type)
        [DllImport(LIBNAME)]
        private static extern void xfeatures2d_AgastFeatureDetector_setType_10(IntPtr nativeObj, int type);

        // C++:  int cv::xfeatures2d::AgastFeatureDetector::getType()
        [DllImport(LIBNAME)]
        private static extern int xfeatures2d_AgastFeatureDetector_getType_10(IntPtr nativeObj);

        // C++:  String cv::xfeatures2d::AgastFeatureDetector::getDefaultName()
        [DllImport(LIBNAME)]
        private static extern IntPtr xfeatures2d_AgastFeatureDetector_getDefaultName_10(IntPtr nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void xfeatures2d_AgastFeatureDetector_delete(IntPtr nativeObj);

    }
}
