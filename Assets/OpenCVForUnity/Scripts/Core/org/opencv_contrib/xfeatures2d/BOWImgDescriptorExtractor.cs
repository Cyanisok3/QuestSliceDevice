
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.FeaturesModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.Xfeatures2dModule
{
    // C++: class BOWImgDescriptorExtractor
    /// <summary>
    ///  Class to compute an image descriptor using the *bag of visual words*.
    /// </summary>
    /// <remarks>
    ///  Such a computation consists of the following steps:
    ///  
    ///  1.  Compute descriptors for a given image and its keypoints set.
    ///  2.  Find the nearest visual words from the vocabulary for each keypoint descriptor.
    ///  3.  Compute the bag-of-words image descriptor as is a normalized histogram of vocabulary words
    ///  encountered in the image. The i-th bin of the histogram is a frequency of i-th word of the
    ///  vocabulary in the given image.
    /// </remarks>
    public class BOWImgDescriptorExtractor : DisposableOpenCVObject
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
                        xfeatures2d_BOWImgDescriptorExtractor_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal BOWImgDescriptorExtractor(IntPtr addr) : base(addr)
        {

        }

        public IntPtr getNativeObjAddr()
        {
            return _nativeObj;
        }

        // internal usage only
        public static BOWImgDescriptorExtractor __fromPtr__(IntPtr addr)
        {
            return new BOWImgDescriptorExtractor(addr);
        }

        //
        // C++:   cv::xfeatures2d::BOWImgDescriptorExtractor::BOWImgDescriptorExtractor(Ptr_Feature2D dextractor, Ptr_DescriptorMatcher dmatcher)
        //

        /// <summary>
        ///  The constructor.
        /// </summary>
        /// <param name="dextractor">
        /// Descriptor extractor that is used to compute descriptors for an input image and
        ///      its keypoints.
        /// </param>
        /// <param name="dmatcher">
        /// Descriptor matcher that is used to find the nearest word of the trained vocabulary
        ///      for each keypoint descriptor of the image.
        /// </param>
        public BOWImgDescriptorExtractor(Feature2D dextractor, DescriptorMatcher dmatcher)
        {
            dextractor?.ThrowIfDisposed();
            dmatcher?.ThrowIfDisposed();

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(xfeatures2d_BOWImgDescriptorExtractor_BOWImgDescriptorExtractor_10(dextractor.getNativeObjAddr(), dmatcher.getNativeObjAddr()));

        }

        //
        // C++:  void cv::xfeatures2d::BOWImgDescriptorExtractor::setVocabulary(Mat vocabulary)
        //

        /// <summary>
        ///  Sets a visual vocabulary.
        /// </summary>
        /// <param name="vocabulary">
        /// Vocabulary (can be trained using the inheritor of BOWTrainer ). Each row of the
        ///      vocabulary is a visual word (cluster center).
        /// </param>
        public void setVocabulary(Mat vocabulary)
        {
            ThrowIfDisposed();
            vocabulary?.ThrowIfDisposed();

            xfeatures2d_BOWImgDescriptorExtractor_setVocabulary_10(_nativeObj, vocabulary._nativeObj);

        }

        //
        // C++:  Mat cv::xfeatures2d::BOWImgDescriptorExtractor::getVocabulary()
        //

        /// <summary>
        ///  Returns the set vocabulary.
        /// </summary>
        public Mat getVocabulary()
        {
            ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(xfeatures2d_BOWImgDescriptorExtractor_getVocabulary_10(_nativeObj)));

        }

        //
        // C++:  void cv::xfeatures2d::BOWImgDescriptorExtractor::compute2(Mat image, vector_KeyPoint keypoints, Mat& imgDescriptor)
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="keypointDescriptors">
        /// Computed descriptors to match with vocabulary.
        /// </param>
        /// <param name="imgDescriptor">
        /// Computed output image descriptor.
        /// </param>
        /// <param name="pointIdxsOfClusters">
        /// Indices of keypoints that belong to the cluster. This means that
        ///      pointIdxsOfClusters[i] are keypoint indices that belong to the i -th cluster (word of vocabulary)
        ///      returned if it is non-zero.
        /// </param>
        public void compute(Mat image, MatOfKeyPoint keypoints, Mat imgDescriptor)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            keypoints?.ThrowIfDisposed();
            imgDescriptor?.ThrowIfDisposed();
            Mat keypoints_mat = keypoints;
            xfeatures2d_BOWImgDescriptorExtractor_compute_10(_nativeObj, image._nativeObj, keypoints_mat._nativeObj, imgDescriptor._nativeObj);

        }

        //
        // C++:  int cv::xfeatures2d::BOWImgDescriptorExtractor::descriptorSize()
        //

        /// <summary>
        ///  Returns an image descriptor size if the vocabulary is set. Otherwise, it returns 0.
        /// </summary>
        public int descriptorSize()
        {
            ThrowIfDisposed();

            return xfeatures2d_BOWImgDescriptorExtractor_descriptorSize_10(_nativeObj);

        }

        //
        // C++:  int cv::xfeatures2d::BOWImgDescriptorExtractor::descriptorType()
        //

        /// <summary>
        ///  Returns an image descriptor type.
        /// </summary>
        public int descriptorType()
        {
            ThrowIfDisposed();

            return xfeatures2d_BOWImgDescriptorExtractor_descriptorType_10(_nativeObj);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:   cv::xfeatures2d::BOWImgDescriptorExtractor::BOWImgDescriptorExtractor(Ptr_Feature2D dextractor, Ptr_DescriptorMatcher dmatcher)
        [DllImport(LIBNAME)]
        private static extern IntPtr xfeatures2d_BOWImgDescriptorExtractor_BOWImgDescriptorExtractor_10(IntPtr dextractor_nativeObj, IntPtr dmatcher_nativeObj);

        // C++:  void cv::xfeatures2d::BOWImgDescriptorExtractor::setVocabulary(Mat vocabulary)
        [DllImport(LIBNAME)]
        private static extern void xfeatures2d_BOWImgDescriptorExtractor_setVocabulary_10(IntPtr nativeObj, IntPtr vocabulary_nativeObj);

        // C++:  Mat cv::xfeatures2d::BOWImgDescriptorExtractor::getVocabulary()
        [DllImport(LIBNAME)]
        private static extern IntPtr xfeatures2d_BOWImgDescriptorExtractor_getVocabulary_10(IntPtr nativeObj);

        // C++:  void cv::xfeatures2d::BOWImgDescriptorExtractor::compute2(Mat image, vector_KeyPoint keypoints, Mat& imgDescriptor)
        [DllImport(LIBNAME)]
        private static extern void xfeatures2d_BOWImgDescriptorExtractor_compute_10(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr keypoints_mat_nativeObj, IntPtr imgDescriptor_nativeObj);

        // C++:  int cv::xfeatures2d::BOWImgDescriptorExtractor::descriptorSize()
        [DllImport(LIBNAME)]
        private static extern int xfeatures2d_BOWImgDescriptorExtractor_descriptorSize_10(IntPtr nativeObj);

        // C++:  int cv::xfeatures2d::BOWImgDescriptorExtractor::descriptorType()
        [DllImport(LIBNAME)]
        private static extern int xfeatures2d_BOWImgDescriptorExtractor_descriptorType_10(IntPtr nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void xfeatures2d_BOWImgDescriptorExtractor_delete(IntPtr nativeObj);

    }
}
