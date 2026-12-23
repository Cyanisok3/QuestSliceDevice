
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.FeaturesModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.Xfeatures2dModule
{
    // C++: class BOWTrainer
    /// <summary>
    ///  Abstract base class for training the *bag of visual words* vocabulary from a set of descriptors.
    /// </summary>
    /// <remarks>
    ///  For details, see, for example, *Visual Categorization with Bags of Keypoints* by Gabriella Csurka,
    ///  Christopher R. Dance, Lixin Fan, Jutta Willamowski, Cedric Bray, 2004. :
    /// </remarks>
    public class BOWTrainer : DisposableOpenCVObject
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
                        xfeatures2d_BOWTrainer_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal BOWTrainer(IntPtr addr) : base(addr)
        {

        }

        public IntPtr getNativeObjAddr()
        {
            return _nativeObj;
        }

        // internal usage only
        public static BOWTrainer __fromPtr__(IntPtr addr)
        {
            return new BOWTrainer(addr);
        }

        //
        // C++:  void cv::xfeatures2d::BOWTrainer::add(Mat descriptors)
        //

        /// <summary>
        ///  Adds descriptors to a training set.
        /// </summary>
        /// <param name="descriptors">
        /// Descriptors to add to a training set. Each row of the descriptors matrix is a
        ///      descriptor.
        /// </param>
        /// <remarks>
        ///      The training set is clustered using clustermethod to construct the vocabulary.
        /// </remarks>
        public void add(Mat descriptors)
        {
            ThrowIfDisposed();
            descriptors?.ThrowIfDisposed();

            xfeatures2d_BOWTrainer_add_10(_nativeObj, descriptors._nativeObj);

        }

        //
        // C++:  vector_Mat cv::xfeatures2d::BOWTrainer::getDescriptors()
        //

        /// <summary>
        ///  Returns a training set of descriptors.
        /// </summary>
        public List<Mat> getDescriptors()
        {
            ThrowIfDisposed();
            List<Mat> retVal = new List<Mat>();
            Mat retValMat = new Mat(DisposableObject.ThrowIfNullIntPtr(xfeatures2d_BOWTrainer_getDescriptors_10(_nativeObj)));
            Converters.Mat_to_vector_Mat(retValMat, retVal);
            return retVal;
        }

        //
        // C++:  int cv::xfeatures2d::BOWTrainer::descriptorsCount()
        //

        /// <summary>
        ///  Returns the count of all descriptors stored in the training set.
        /// </summary>
        public int descriptorsCount()
        {
            ThrowIfDisposed();

            return xfeatures2d_BOWTrainer_descriptorsCount_10(_nativeObj);

        }

        //
        // C++:  void cv::xfeatures2d::BOWTrainer::clear()
        //

        public void clear()
        {
            ThrowIfDisposed();

            xfeatures2d_BOWTrainer_clear_10(_nativeObj);

        }

        //
        // C++:  Mat cv::xfeatures2d::BOWTrainer::cluster()
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        public virtual Mat cluster()
        {
            ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(xfeatures2d_BOWTrainer_cluster_10(_nativeObj)));

        }

        //
        // C++:  Mat cv::xfeatures2d::BOWTrainer::cluster(Mat descriptors)
        //

        /// <summary>
        ///  Clusters train descriptors.
        /// </summary>
        /// <param name="descriptors">
        /// Descriptors to cluster. Each row of the descriptors matrix is a descriptor.
        ///      Descriptors are not added to the inner train descriptor set.
        /// </param>
        /// <remarks>
        ///      The vocabulary consists of cluster centers. So, this method returns the vocabulary. In the first
        ///      variant of the method, train descriptors stored in the object are clustered. In the second variant,
        ///      input descriptors are clustered.
        /// </remarks>
        public virtual Mat cluster(Mat descriptors)
        {
            ThrowIfDisposed();
            descriptors?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(xfeatures2d_BOWTrainer_cluster_11(_nativeObj, descriptors._nativeObj)));

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:  void cv::xfeatures2d::BOWTrainer::add(Mat descriptors)
        [DllImport(LIBNAME)]
        private static extern void xfeatures2d_BOWTrainer_add_10(IntPtr nativeObj, IntPtr descriptors_nativeObj);

        // C++:  vector_Mat cv::xfeatures2d::BOWTrainer::getDescriptors()
        [DllImport(LIBNAME)]
        private static extern IntPtr xfeatures2d_BOWTrainer_getDescriptors_10(IntPtr nativeObj);

        // C++:  int cv::xfeatures2d::BOWTrainer::descriptorsCount()
        [DllImport(LIBNAME)]
        private static extern int xfeatures2d_BOWTrainer_descriptorsCount_10(IntPtr nativeObj);

        // C++:  void cv::xfeatures2d::BOWTrainer::clear()
        [DllImport(LIBNAME)]
        private static extern void xfeatures2d_BOWTrainer_clear_10(IntPtr nativeObj);

        // C++:  Mat cv::xfeatures2d::BOWTrainer::cluster()
        [DllImport(LIBNAME)]
        private static extern IntPtr xfeatures2d_BOWTrainer_cluster_10(IntPtr nativeObj);

        // C++:  Mat cv::xfeatures2d::BOWTrainer::cluster(Mat descriptors)
        [DllImport(LIBNAME)]
        private static extern IntPtr xfeatures2d_BOWTrainer_cluster_11(IntPtr nativeObj, IntPtr descriptors_nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void xfeatures2d_BOWTrainer_delete(IntPtr nativeObj);

    }
}
