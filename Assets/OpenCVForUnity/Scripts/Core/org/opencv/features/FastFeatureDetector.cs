
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.FeaturesModule
{

    // C++: class FastFeatureDetector
    /// <summary>
    ///  Wrapping class for feature detection using the FAST method.
    /// </summary>
    /// <remarks>
    ///  Check @ref tutorial_py_fast "the corresponding tutorial" for more details.
    /// </remarks>
    public class FastFeatureDetector : Feature2D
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
                        features_FastFeatureDetector_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal FastFeatureDetector(IntPtr addr) : base(addr)
        {

        }

        // internal usage only
        public static new FastFeatureDetector __fromPtr__(IntPtr addr)
        {
            return new FastFeatureDetector(addr);
        }

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int THRESHOLD = 10000;

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int NONMAX_SUPPRESSION = 10001;

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int FAST_N = 10002;

        /// <summary>
        /// C++: enum DetectorType (cv.FastFeatureDetector.DetectorType)
        /// </summary>
        public const int TYPE_5_8 = 0;

        /// <summary>
        /// C++: enum DetectorType (cv.FastFeatureDetector.DetectorType)
        /// </summary>
        public const int TYPE_7_12 = 1;

        /// <summary>
        /// C++: enum DetectorType (cv.FastFeatureDetector.DetectorType)
        /// </summary>
        public const int TYPE_9_16 = 2;

        //
        // C++: static Ptr_FastFeatureDetector cv::FastFeatureDetector::create(int threshold = 10, bool nonmaxSuppression = true, FastFeatureDetector_DetectorType type = FastFeatureDetector::TYPE_9_16)
        //

        public static FastFeatureDetector create(int threshold, bool nonmaxSuppression, int type)
        {

            return FastFeatureDetector.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_FastFeatureDetector_create_10(threshold, nonmaxSuppression, type)));

        }

        public static FastFeatureDetector create(int threshold, bool nonmaxSuppression)
        {

            return FastFeatureDetector.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_FastFeatureDetector_create_11(threshold, nonmaxSuppression)));

        }

        public static FastFeatureDetector create(int threshold)
        {

            return FastFeatureDetector.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_FastFeatureDetector_create_12(threshold)));

        }

        public static FastFeatureDetector create()
        {

            return FastFeatureDetector.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_FastFeatureDetector_create_13()));

        }

        //
        // C++:  void cv::FastFeatureDetector::setThreshold(int threshold)
        //

        public void setThreshold(int threshold)
        {
            ThrowIfDisposed();

            features_FastFeatureDetector_setThreshold_10(_nativeObj, threshold);

        }

        //
        // C++:  int cv::FastFeatureDetector::getThreshold()
        //

        public int getThreshold()
        {
            ThrowIfDisposed();

            return features_FastFeatureDetector_getThreshold_10(_nativeObj);

        }

        //
        // C++:  void cv::FastFeatureDetector::setNonmaxSuppression(bool f)
        //

        public void setNonmaxSuppression(bool f)
        {
            ThrowIfDisposed();

            features_FastFeatureDetector_setNonmaxSuppression_10(_nativeObj, f);

        }

        //
        // C++:  bool cv::FastFeatureDetector::getNonmaxSuppression()
        //

        public bool getNonmaxSuppression()
        {
            ThrowIfDisposed();

            return features_FastFeatureDetector_getNonmaxSuppression_10(_nativeObj);

        }

        //
        // C++:  void cv::FastFeatureDetector::setType(FastFeatureDetector_DetectorType type)
        //

        public void setType(int type)
        {
            ThrowIfDisposed();

            features_FastFeatureDetector_setType_10(_nativeObj, type);

        }

        //
        // C++:  FastFeatureDetector_DetectorType cv::FastFeatureDetector::getType()
        //

        public int getType()
        {
            ThrowIfDisposed();

            return features_FastFeatureDetector_getType_10(_nativeObj);

        }

        //
        // C++:  String cv::FastFeatureDetector::getDefaultName()
        //

        public override string getDefaultName()
        {
            ThrowIfDisposed();

            IntPtr strPtr = DisposableObject.ThrowIfNullIntPtr(DisposableObject.ThrowIfNullIntPtr(features_FastFeatureDetector_getDefaultName_10(_nativeObj)));
            string retVal = Marshal.PtrToStringAnsi(strPtr);
            InternalUtils.FreeStringCopy(strPtr);

            return retVal;
        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++: static Ptr_FastFeatureDetector cv::FastFeatureDetector::create(int threshold = 10, bool nonmaxSuppression = true, FastFeatureDetector_DetectorType type = FastFeatureDetector::TYPE_9_16)
        [DllImport(LIBNAME)]
        private static extern IntPtr features_FastFeatureDetector_create_10(int threshold, [MarshalAs(UnmanagedType.U1)] bool nonmaxSuppression, int type);
        [DllImport(LIBNAME)]
        private static extern IntPtr features_FastFeatureDetector_create_11(int threshold, [MarshalAs(UnmanagedType.U1)] bool nonmaxSuppression);
        [DllImport(LIBNAME)]
        private static extern IntPtr features_FastFeatureDetector_create_12(int threshold);
        [DllImport(LIBNAME)]
        private static extern IntPtr features_FastFeatureDetector_create_13();

        // C++:  void cv::FastFeatureDetector::setThreshold(int threshold)
        [DllImport(LIBNAME)]
        private static extern void features_FastFeatureDetector_setThreshold_10(IntPtr nativeObj, int threshold);

        // C++:  int cv::FastFeatureDetector::getThreshold()
        [DllImport(LIBNAME)]
        private static extern int features_FastFeatureDetector_getThreshold_10(IntPtr nativeObj);

        // C++:  void cv::FastFeatureDetector::setNonmaxSuppression(bool f)
        [DllImport(LIBNAME)]
        private static extern void features_FastFeatureDetector_setNonmaxSuppression_10(IntPtr nativeObj, [MarshalAs(UnmanagedType.U1)] bool f);

        // C++:  bool cv::FastFeatureDetector::getNonmaxSuppression()
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool features_FastFeatureDetector_getNonmaxSuppression_10(IntPtr nativeObj);

        // C++:  void cv::FastFeatureDetector::setType(FastFeatureDetector_DetectorType type)
        [DllImport(LIBNAME)]
        private static extern void features_FastFeatureDetector_setType_10(IntPtr nativeObj, int type);

        // C++:  FastFeatureDetector_DetectorType cv::FastFeatureDetector::getType()
        [DllImport(LIBNAME)]
        private static extern int features_FastFeatureDetector_getType_10(IntPtr nativeObj);

        // C++:  String cv::FastFeatureDetector::getDefaultName()
        [DllImport(LIBNAME)]
        private static extern IntPtr features_FastFeatureDetector_getDefaultName_10(IntPtr nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void features_FastFeatureDetector_delete(IntPtr nativeObj);

    }
}
