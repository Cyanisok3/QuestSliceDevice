
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.FeaturesModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.Xfeatures2dModule
{

    // C++: class BOWKMeansTrainer
    /// <summary>
    ///  kmeans -based class to train visual vocabulary using the *bag of visual words* approach. :
    /// </summary>
    public partial class BOWKMeansTrainer : BOWTrainer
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
                        xfeatures2d_BOWKMeansTrainer_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal BOWKMeansTrainer(IntPtr addr) : base(addr)
        {

        }

        // internal usage only
        public static new BOWKMeansTrainer __fromPtr__(IntPtr addr)
        {
            return new BOWKMeansTrainer(addr);
        }

        //
        // C++:   cv::xfeatures2d::BOWKMeansTrainer::BOWKMeansTrainer(int clusterCount, TermCriteria termcrit = TermCriteria(), int attempts = 3, int flags = KMEANS_PP_CENTERS)
        //

        /// <summary>
        ///  The constructor.
        /// </summary>
        /// <remarks>
        ///      @see cv::kmeans
        /// </remarks>
        public BOWKMeansTrainer(int clusterCount, TermCriteria termcrit, int attempts, int flags) :
                    base(DisposableObject.ThrowIfNullIntPtr(xfeatures2d_BOWKMeansTrainer_BOWKMeansTrainer_10(clusterCount, termcrit.type, termcrit.maxCount, termcrit.epsilon, attempts, flags)))
        {

        }

        /// <summary>
        ///  The constructor.
        /// </summary>
        /// <remarks>
        ///      @see cv::kmeans
        /// </remarks>
        public BOWKMeansTrainer(int clusterCount, TermCriteria termcrit, int attempts) :
                    base(DisposableObject.ThrowIfNullIntPtr(xfeatures2d_BOWKMeansTrainer_BOWKMeansTrainer_11(clusterCount, termcrit.type, termcrit.maxCount, termcrit.epsilon, attempts)))
        {

        }

        /// <summary>
        ///  The constructor.
        /// </summary>
        /// <remarks>
        ///      @see cv::kmeans
        /// </remarks>
        public BOWKMeansTrainer(int clusterCount, TermCriteria termcrit) :
                    base(DisposableObject.ThrowIfNullIntPtr(xfeatures2d_BOWKMeansTrainer_BOWKMeansTrainer_12(clusterCount, termcrit.type, termcrit.maxCount, termcrit.epsilon)))
        {

        }

        /// <summary>
        ///  The constructor.
        /// </summary>
        /// <remarks>
        ///      @see cv::kmeans
        /// </remarks>
        public BOWKMeansTrainer(int clusterCount) :
                    base(DisposableObject.ThrowIfNullIntPtr(xfeatures2d_BOWKMeansTrainer_BOWKMeansTrainer_13(clusterCount)))
        {

        }

        //
        // C++:  Mat cv::xfeatures2d::BOWKMeansTrainer::cluster()
        //

        public override Mat cluster()
        {
            ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(xfeatures2d_BOWKMeansTrainer_cluster_10(_nativeObj)));

        }

        //
        // C++:  Mat cv::xfeatures2d::BOWKMeansTrainer::cluster(Mat descriptors)
        //

        public override Mat cluster(Mat descriptors)
        {
            ThrowIfDisposed();
            descriptors?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(xfeatures2d_BOWKMeansTrainer_cluster_11(_nativeObj, descriptors._nativeObj)));

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:   cv::xfeatures2d::BOWKMeansTrainer::BOWKMeansTrainer(int clusterCount, TermCriteria termcrit = TermCriteria(), int attempts = 3, int flags = KMEANS_PP_CENTERS)
        [DllImport(LIBNAME)]
        private static extern IntPtr xfeatures2d_BOWKMeansTrainer_BOWKMeansTrainer_10(int clusterCount, int termcrit_type, int termcrit_maxCount, double termcrit_epsilon, int attempts, int flags);
        [DllImport(LIBNAME)]
        private static extern IntPtr xfeatures2d_BOWKMeansTrainer_BOWKMeansTrainer_11(int clusterCount, int termcrit_type, int termcrit_maxCount, double termcrit_epsilon, int attempts);
        [DllImport(LIBNAME)]
        private static extern IntPtr xfeatures2d_BOWKMeansTrainer_BOWKMeansTrainer_12(int clusterCount, int termcrit_type, int termcrit_maxCount, double termcrit_epsilon);
        [DllImport(LIBNAME)]
        private static extern IntPtr xfeatures2d_BOWKMeansTrainer_BOWKMeansTrainer_13(int clusterCount);

        // C++:  Mat cv::xfeatures2d::BOWKMeansTrainer::cluster()
        [DllImport(LIBNAME)]
        private static extern IntPtr xfeatures2d_BOWKMeansTrainer_cluster_10(IntPtr nativeObj);

        // C++:  Mat cv::xfeatures2d::BOWKMeansTrainer::cluster(Mat descriptors)
        [DllImport(LIBNAME)]
        private static extern IntPtr xfeatures2d_BOWKMeansTrainer_cluster_11(IntPtr nativeObj, IntPtr descriptors_nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void xfeatures2d_BOWKMeansTrainer_delete(IntPtr nativeObj);

    }
}
