
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.FeaturesModule
{

    // C++: class Feature2D
    /// <summary>
    ///  Abstract base class for 2D image feature detectors and descriptor extractors
    /// </summary>
    public class Feature2D : Algorithm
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
                        features_Feature2D_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal Feature2D(IntPtr addr) : base(addr)
        {

        }

        // internal usage only
        public static new Feature2D __fromPtr__(IntPtr addr)
        {
            return new Feature2D(addr);
        }

        //
        // C++:  void cv::Feature2D::detect(Mat image, vector_KeyPoint& keypoints, Mat mask = Mat())
        //

        /// <summary>
        ///  Detects keypoints in an image (first variant) or image set (second variant).
        /// </summary>
        /// <param name="image">
        /// Image.
        /// </param>
        /// <param name="keypoints">
        /// The detected keypoints. In the second variant of the method keypoints[i] is a set
        ///      of keypoints detected in images[i] .
        /// </param>
        /// <param name="mask">
        /// Mask specifying where to look for keypoints (optional). It must be a 8-bit integer
        ///      matrix with non-zero values in the region of interest.
        /// </param>
        public void detect(Mat image, MatOfKeyPoint keypoints, Mat mask)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            keypoints?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            Mat keypoints_mat = keypoints;
            features_Feature2D_detect_10(_nativeObj, image._nativeObj, keypoints_mat._nativeObj, mask._nativeObj);

        }

        /// <summary>
        ///  Detects keypoints in an image (first variant) or image set (second variant).
        /// </summary>
        /// <param name="image">
        /// Image.
        /// </param>
        /// <param name="keypoints">
        /// The detected keypoints. In the second variant of the method keypoints[i] is a set
        ///      of keypoints detected in images[i] .
        /// </param>
        /// <param name="mask">
        /// Mask specifying where to look for keypoints (optional). It must be a 8-bit integer
        ///      matrix with non-zero values in the region of interest.
        /// </param>
        public void detect(Mat image, MatOfKeyPoint keypoints)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            keypoints?.ThrowIfDisposed();
            Mat keypoints_mat = keypoints;
            features_Feature2D_detect_11(_nativeObj, image._nativeObj, keypoints_mat._nativeObj);

        }

        //
        // C++:  void cv::Feature2D::detect(vector_Mat images, vector_vector_KeyPoint& keypoints, vector_Mat masks = vector_Mat())
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="images">
        /// Image set.
        /// </param>
        /// <param name="keypoints">
        /// The detected keypoints. In the second variant of the method keypoints[i] is a set
        ///      of keypoints detected in images[i] .
        /// </param>
        /// <param name="masks">
        /// Masks for each input image specifying where to look for keypoints (optional).
        ///      masks[i] is a mask for images[i].
        /// </param>
        public void detect(List<Mat> images, List<MatOfKeyPoint> keypoints, List<Mat> masks)
        {
            ThrowIfDisposed();
            using Mat images_mat = Converters.vector_Mat_to_Mat(images);
            using Mat keypoints_mat = new Mat();
            using Mat masks_mat = Converters.vector_Mat_to_Mat(masks);
            features_Feature2D_detect_12(_nativeObj, images_mat._nativeObj, keypoints_mat._nativeObj, masks_mat._nativeObj);
            Converters.Mat_to_vector_vector_KeyPoint(keypoints_mat, keypoints);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="images">
        /// Image set.
        /// </param>
        /// <param name="keypoints">
        /// The detected keypoints. In the second variant of the method keypoints[i] is a set
        ///      of keypoints detected in images[i] .
        /// </param>
        /// <param name="masks">
        /// Masks for each input image specifying where to look for keypoints (optional).
        ///      masks[i] is a mask for images[i].
        /// </param>
        public void detect(List<Mat> images, List<MatOfKeyPoint> keypoints)
        {
            ThrowIfDisposed();
            using Mat images_mat = Converters.vector_Mat_to_Mat(images);
            using Mat keypoints_mat = new Mat();
            features_Feature2D_detect_13(_nativeObj, images_mat._nativeObj, keypoints_mat._nativeObj);
            Converters.Mat_to_vector_vector_KeyPoint(keypoints_mat, keypoints);

        }

        //
        // C++:  void cv::Feature2D::compute(Mat image, vector_KeyPoint& keypoints, Mat& descriptors)
        //

        /// <summary>
        ///  Computes the descriptors for a set of keypoints detected in an image (first variant) or image set
        ///      (second variant).
        /// </summary>
        /// <param name="image">
        /// Image.
        /// </param>
        /// <param name="keypoints">
        /// Input collection of keypoints. Keypoints for which a descriptor cannot be
        ///      computed are removed. Sometimes new keypoints can be added, for example: SIFT duplicates keypoint
        ///      with several dominant orientations (for each orientation).
        /// </param>
        /// <param name="descriptors">
        /// Computed descriptors. In the second variant of the method descriptors[i] are
        ///      descriptors computed for a keypoints[i]. Row j is the keypoints (or keypoints[i]) is the
        ///      descriptor for keypoint j-th keypoint.
        /// </param>
        public void compute(Mat image, MatOfKeyPoint keypoints, Mat descriptors)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            keypoints?.ThrowIfDisposed();
            descriptors?.ThrowIfDisposed();
            Mat keypoints_mat = keypoints;
            features_Feature2D_compute_10(_nativeObj, image._nativeObj, keypoints_mat._nativeObj, descriptors._nativeObj);

        }

        //
        // C++:  void cv::Feature2D::compute(vector_Mat images, vector_vector_KeyPoint& keypoints, vector_Mat& descriptors)
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="images">
        /// Image set.
        /// </param>
        /// <param name="keypoints">
        /// Input collection of keypoints. Keypoints for which a descriptor cannot be
        ///      computed are removed. Sometimes new keypoints can be added, for example: SIFT duplicates keypoint
        ///      with several dominant orientations (for each orientation).
        /// </param>
        /// <param name="descriptors">
        /// Computed descriptors. In the second variant of the method descriptors[i] are
        ///      descriptors computed for a keypoints[i]. Row j is the keypoints (or keypoints[i]) is the
        ///      descriptor for keypoint j-th keypoint.
        /// </param>
        public void compute(List<Mat> images, List<MatOfKeyPoint> keypoints, List<Mat> descriptors)
        {
            ThrowIfDisposed();
            using Mat images_mat = Converters.vector_Mat_to_Mat(images);
            using Mat keypoints_mat = Converters.vector_vector_KeyPoint_to_Mat(keypoints);
            using Mat descriptors_mat = new Mat();
            features_Feature2D_compute_11(_nativeObj, images_mat._nativeObj, keypoints_mat._nativeObj, descriptors_mat._nativeObj);
            Converters.Mat_to_vector_vector_KeyPoint(keypoints_mat, keypoints);
            Converters.Mat_to_vector_Mat(descriptors_mat, descriptors);

        }

        //
        // C++:  void cv::Feature2D::detectAndCompute(Mat image, Mat mask, vector_KeyPoint& keypoints, Mat& descriptors, bool useProvidedKeypoints = false)
        //

        /// <remarks>
        ///  Detects keypoints and computes the descriptors
        /// </remarks>
        public void detectAndCompute(Mat image, Mat mask, MatOfKeyPoint keypoints, Mat descriptors, bool useProvidedKeypoints)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            keypoints?.ThrowIfDisposed();
            descriptors?.ThrowIfDisposed();
            Mat keypoints_mat = keypoints;
            features_Feature2D_detectAndCompute_10(_nativeObj, image._nativeObj, mask._nativeObj, keypoints_mat._nativeObj, descriptors._nativeObj, useProvidedKeypoints);

        }

        /// <remarks>
        ///  Detects keypoints and computes the descriptors
        /// </remarks>
        public void detectAndCompute(Mat image, Mat mask, MatOfKeyPoint keypoints, Mat descriptors)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            keypoints?.ThrowIfDisposed();
            descriptors?.ThrowIfDisposed();
            Mat keypoints_mat = keypoints;
            features_Feature2D_detectAndCompute_11(_nativeObj, image._nativeObj, mask._nativeObj, keypoints_mat._nativeObj, descriptors._nativeObj);

        }

        //
        // C++:  int cv::Feature2D::descriptorSize()
        //

        public int descriptorSize()
        {
            ThrowIfDisposed();

            return features_Feature2D_descriptorSize_10(_nativeObj);

        }

        //
        // C++:  int cv::Feature2D::descriptorType()
        //

        public int descriptorType()
        {
            ThrowIfDisposed();

            return features_Feature2D_descriptorType_10(_nativeObj);

        }

        //
        // C++:  int cv::Feature2D::defaultNorm()
        //

        public int defaultNorm()
        {
            ThrowIfDisposed();

            return features_Feature2D_defaultNorm_10(_nativeObj);

        }

        //
        // C++:  void cv::Feature2D::write(String fileName)
        //

        public void write(string fileName)
        {
            ThrowIfDisposed();

            features_Feature2D_write_10(_nativeObj, fileName);

        }

        //
        // C++:  void cv::Feature2D::read(String fileName)
        //

        public void read(string fileName)
        {
            ThrowIfDisposed();

            features_Feature2D_read_10(_nativeObj, fileName);

        }

        //
        // C++:  void cv::Feature2D::read(FileNode arg1)
        //

        // Unknown type 'FileNode' (I), skipping the function

        //
        // C++:  bool cv::Feature2D::empty()
        //

        public override bool empty()
        {
            ThrowIfDisposed();

            return features_Feature2D_empty_10(_nativeObj);

        }

        //
        // C++:  String cv::Feature2D::getDefaultName()
        //

        public override string getDefaultName()
        {
            ThrowIfDisposed();

            IntPtr strPtr = DisposableObject.ThrowIfNullIntPtr(DisposableObject.ThrowIfNullIntPtr(features_Feature2D_getDefaultName_10(_nativeObj)));
            string retVal = Marshal.PtrToStringAnsi(strPtr);
            InternalUtils.FreeStringCopy(strPtr);

            return retVal;
        }

        //
        // C++:  void cv::Feature2D::write(FileStorage fs, String name)
        //

        // Unknown type 'FileStorage' (I), skipping the function

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:  void cv::Feature2D::detect(Mat image, vector_KeyPoint& keypoints, Mat mask = Mat())
        [DllImport(LIBNAME)]
        private static extern void features_Feature2D_detect_10(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr keypoints_mat_nativeObj, IntPtr mask_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void features_Feature2D_detect_11(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr keypoints_mat_nativeObj);

        // C++:  void cv::Feature2D::detect(vector_Mat images, vector_vector_KeyPoint& keypoints, vector_Mat masks = vector_Mat())
        [DllImport(LIBNAME)]
        private static extern void features_Feature2D_detect_12(IntPtr nativeObj, IntPtr images_mat_nativeObj, IntPtr keypoints_mat_nativeObj, IntPtr masks_mat_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void features_Feature2D_detect_13(IntPtr nativeObj, IntPtr images_mat_nativeObj, IntPtr keypoints_mat_nativeObj);

        // C++:  void cv::Feature2D::compute(Mat image, vector_KeyPoint& keypoints, Mat& descriptors)
        [DllImport(LIBNAME)]
        private static extern void features_Feature2D_compute_10(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr keypoints_mat_nativeObj, IntPtr descriptors_nativeObj);

        // C++:  void cv::Feature2D::compute(vector_Mat images, vector_vector_KeyPoint& keypoints, vector_Mat& descriptors)
        [DllImport(LIBNAME)]
        private static extern void features_Feature2D_compute_11(IntPtr nativeObj, IntPtr images_mat_nativeObj, IntPtr keypoints_mat_nativeObj, IntPtr descriptors_mat_nativeObj);

        // C++:  void cv::Feature2D::detectAndCompute(Mat image, Mat mask, vector_KeyPoint& keypoints, Mat& descriptors, bool useProvidedKeypoints = false)
        [DllImport(LIBNAME)]
        private static extern void features_Feature2D_detectAndCompute_10(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr mask_nativeObj, IntPtr keypoints_mat_nativeObj, IntPtr descriptors_nativeObj, [MarshalAs(UnmanagedType.U1)] bool useProvidedKeypoints);
        [DllImport(LIBNAME)]
        private static extern void features_Feature2D_detectAndCompute_11(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr mask_nativeObj, IntPtr keypoints_mat_nativeObj, IntPtr descriptors_nativeObj);

        // C++:  int cv::Feature2D::descriptorSize()
        [DllImport(LIBNAME)]
        private static extern int features_Feature2D_descriptorSize_10(IntPtr nativeObj);

        // C++:  int cv::Feature2D::descriptorType()
        [DllImport(LIBNAME)]
        private static extern int features_Feature2D_descriptorType_10(IntPtr nativeObj);

        // C++:  int cv::Feature2D::defaultNorm()
        [DllImport(LIBNAME)]
        private static extern int features_Feature2D_defaultNorm_10(IntPtr nativeObj);

        // C++:  void cv::Feature2D::write(String fileName)
        [DllImport(LIBNAME)]
        private static extern void features_Feature2D_write_10(IntPtr nativeObj, string fileName);

        // C++:  void cv::Feature2D::read(String fileName)
        [DllImport(LIBNAME)]
        private static extern void features_Feature2D_read_10(IntPtr nativeObj, string fileName);

        // C++:  bool cv::Feature2D::empty()
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool features_Feature2D_empty_10(IntPtr nativeObj);

        // C++:  String cv::Feature2D::getDefaultName()
        [DllImport(LIBNAME)]
        private static extern IntPtr features_Feature2D_getDefaultName_10(IntPtr nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void features_Feature2D_delete(IntPtr nativeObj);

    }
}
