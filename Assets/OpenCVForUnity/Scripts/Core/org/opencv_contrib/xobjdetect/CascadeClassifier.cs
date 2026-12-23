
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.XobjdetectModule
{
    // C++: class CascadeClassifier
    /// <summary>
    ///  Cascade classifier class for object detection.
    /// </summary>
    public partial class CascadeClassifier : DisposableOpenCVObject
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
                        xobjdetect_CascadeClassifier_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal CascadeClassifier(IntPtr addr) : base(addr)
        {

        }

        public IntPtr getNativeObjAddr()
        {
            return _nativeObj;
        }

        // internal usage only
        public static CascadeClassifier __fromPtr__(IntPtr addr)
        {
            return new CascadeClassifier(addr);
        }

        //
        // C++:   cv::CascadeClassifier::CascadeClassifier()
        //

        public CascadeClassifier()
        {

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(xobjdetect_CascadeClassifier_CascadeClassifier_10());

        }

        //
        // C++:   cv::CascadeClassifier::CascadeClassifier(String filename)
        //

        /// <summary>
        ///  Loads a classifier from a file.
        /// </summary>
        /// <param name="filename">
        /// Name of the file from which the classifier is loaded.
        /// </param>
        public CascadeClassifier(string filename)
        {

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(xobjdetect_CascadeClassifier_CascadeClassifier_11(filename));

        }

        //
        // C++:  bool cv::CascadeClassifier::empty()
        //

        /// <summary>
        ///  Checks whether the classifier has been loaded.
        /// </summary>
        public bool empty()
        {
            ThrowIfDisposed();

            return xobjdetect_CascadeClassifier_empty_10(_nativeObj);

        }

        //
        // C++:  bool cv::CascadeClassifier::load(String filename)
        //

        /// <summary>
        ///  Loads a classifier from a file.
        /// </summary>
        /// <param name="filename">
        /// Name of the file from which the classifier is loaded. The file may contain an old
        ///      HAAR classifier trained by the haartraining application or a new cascade classifier trained by the
        ///      traincascade application.
        /// </param>
        public bool load(string filename)
        {
            ThrowIfDisposed();

            return xobjdetect_CascadeClassifier_load_10(_nativeObj, filename);

        }

        //
        // C++:  bool cv::CascadeClassifier::read(FileNode node)
        //

        // Unknown type 'FileNode' (I), skipping the function

        //
        // C++:  void cv::CascadeClassifier::detectMultiScale(Mat image, vector_Rect& objects, double scaleFactor = 1.1, int minNeighbors = 3, int flags = 0, Size minSize = Size(), Size maxSize = Size())
        //

        /// <summary>
        ///  Detects objects of different sizes in the input image. The detected objects are returned as a list
        ///      of rectangles.
        /// </summary>
        /// <param name="image">
        /// Matrix of the type CV_8U containing an image where objects are detected.
        /// </param>
        /// <param name="objects">
        /// Vector of rectangles where each rectangle contains the detected object, the
        ///      rectangles may be partially outside the original image.
        /// </param>
        /// <param name="scaleFactor">
        /// Parameter specifying how much the image size is reduced at each image scale.
        /// </param>
        /// <param name="minNeighbors">
        /// Parameter specifying how many neighbors each candidate rectangle should have
        ///      to retain it.
        /// </param>
        /// <param name="flags">
        /// Parameter with the same meaning for an old cascade as in the function
        ///      cvHaarDetectObjects. It is not used for a new cascade.
        /// </param>
        /// <param name="minSize">
        /// Minimum possible object size. Objects smaller than that are ignored.
        /// </param>
        /// <param name="maxSize">
        /// Maximum possible object size. Objects larger than that are ignored. If `maxSize == minSize` model is evaluated on single scale.
        /// </param>
        public void detectMultiScale(Mat image, MatOfRect objects, double scaleFactor, int minNeighbors, int flags, Size minSize, Size maxSize)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            objects?.ThrowIfDisposed();
            Mat objects_mat = objects;
            xobjdetect_CascadeClassifier_detectMultiScale_10(_nativeObj, image._nativeObj, objects_mat._nativeObj, scaleFactor, minNeighbors, flags, minSize.width, minSize.height, maxSize.width, maxSize.height);

        }

        /// <summary>
        ///  Detects objects of different sizes in the input image. The detected objects are returned as a list
        ///      of rectangles.
        /// </summary>
        /// <param name="image">
        /// Matrix of the type CV_8U containing an image where objects are detected.
        /// </param>
        /// <param name="objects">
        /// Vector of rectangles where each rectangle contains the detected object, the
        ///      rectangles may be partially outside the original image.
        /// </param>
        /// <param name="scaleFactor">
        /// Parameter specifying how much the image size is reduced at each image scale.
        /// </param>
        /// <param name="minNeighbors">
        /// Parameter specifying how many neighbors each candidate rectangle should have
        ///      to retain it.
        /// </param>
        /// <param name="flags">
        /// Parameter with the same meaning for an old cascade as in the function
        ///      cvHaarDetectObjects. It is not used for a new cascade.
        /// </param>
        /// <param name="minSize">
        /// Minimum possible object size. Objects smaller than that are ignored.
        /// </param>
        /// <param name="maxSize">
        /// Maximum possible object size. Objects larger than that are ignored. If `maxSize == minSize` model is evaluated on single scale.
        /// </param>
        public void detectMultiScale(Mat image, MatOfRect objects, double scaleFactor, int minNeighbors, int flags, Size minSize)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            objects?.ThrowIfDisposed();
            Mat objects_mat = objects;
            xobjdetect_CascadeClassifier_detectMultiScale_11(_nativeObj, image._nativeObj, objects_mat._nativeObj, scaleFactor, minNeighbors, flags, minSize.width, minSize.height);

        }

        /// <summary>
        ///  Detects objects of different sizes in the input image. The detected objects are returned as a list
        ///      of rectangles.
        /// </summary>
        /// <param name="image">
        /// Matrix of the type CV_8U containing an image where objects are detected.
        /// </param>
        /// <param name="objects">
        /// Vector of rectangles where each rectangle contains the detected object, the
        ///      rectangles may be partially outside the original image.
        /// </param>
        /// <param name="scaleFactor">
        /// Parameter specifying how much the image size is reduced at each image scale.
        /// </param>
        /// <param name="minNeighbors">
        /// Parameter specifying how many neighbors each candidate rectangle should have
        ///      to retain it.
        /// </param>
        /// <param name="flags">
        /// Parameter with the same meaning for an old cascade as in the function
        ///      cvHaarDetectObjects. It is not used for a new cascade.
        /// </param>
        /// <param name="minSize">
        /// Minimum possible object size. Objects smaller than that are ignored.
        /// </param>
        /// <param name="maxSize">
        /// Maximum possible object size. Objects larger than that are ignored. If `maxSize == minSize` model is evaluated on single scale.
        /// </param>
        public void detectMultiScale(Mat image, MatOfRect objects, double scaleFactor, int minNeighbors, int flags)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            objects?.ThrowIfDisposed();
            Mat objects_mat = objects;
            xobjdetect_CascadeClassifier_detectMultiScale_12(_nativeObj, image._nativeObj, objects_mat._nativeObj, scaleFactor, minNeighbors, flags);

        }

        /// <summary>
        ///  Detects objects of different sizes in the input image. The detected objects are returned as a list
        ///      of rectangles.
        /// </summary>
        /// <param name="image">
        /// Matrix of the type CV_8U containing an image where objects are detected.
        /// </param>
        /// <param name="objects">
        /// Vector of rectangles where each rectangle contains the detected object, the
        ///      rectangles may be partially outside the original image.
        /// </param>
        /// <param name="scaleFactor">
        /// Parameter specifying how much the image size is reduced at each image scale.
        /// </param>
        /// <param name="minNeighbors">
        /// Parameter specifying how many neighbors each candidate rectangle should have
        ///      to retain it.
        /// </param>
        /// <param name="flags">
        /// Parameter with the same meaning for an old cascade as in the function
        ///      cvHaarDetectObjects. It is not used for a new cascade.
        /// </param>
        /// <param name="minSize">
        /// Minimum possible object size. Objects smaller than that are ignored.
        /// </param>
        /// <param name="maxSize">
        /// Maximum possible object size. Objects larger than that are ignored. If `maxSize == minSize` model is evaluated on single scale.
        /// </param>
        public void detectMultiScale(Mat image, MatOfRect objects, double scaleFactor, int minNeighbors)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            objects?.ThrowIfDisposed();
            Mat objects_mat = objects;
            xobjdetect_CascadeClassifier_detectMultiScale_13(_nativeObj, image._nativeObj, objects_mat._nativeObj, scaleFactor, minNeighbors);

        }

        /// <summary>
        ///  Detects objects of different sizes in the input image. The detected objects are returned as a list
        ///      of rectangles.
        /// </summary>
        /// <param name="image">
        /// Matrix of the type CV_8U containing an image where objects are detected.
        /// </param>
        /// <param name="objects">
        /// Vector of rectangles where each rectangle contains the detected object, the
        ///      rectangles may be partially outside the original image.
        /// </param>
        /// <param name="scaleFactor">
        /// Parameter specifying how much the image size is reduced at each image scale.
        /// </param>
        /// <param name="minNeighbors">
        /// Parameter specifying how many neighbors each candidate rectangle should have
        ///      to retain it.
        /// </param>
        /// <param name="flags">
        /// Parameter with the same meaning for an old cascade as in the function
        ///      cvHaarDetectObjects. It is not used for a new cascade.
        /// </param>
        /// <param name="minSize">
        /// Minimum possible object size. Objects smaller than that are ignored.
        /// </param>
        /// <param name="maxSize">
        /// Maximum possible object size. Objects larger than that are ignored. If `maxSize == minSize` model is evaluated on single scale.
        /// </param>
        public void detectMultiScale(Mat image, MatOfRect objects, double scaleFactor)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            objects?.ThrowIfDisposed();
            Mat objects_mat = objects;
            xobjdetect_CascadeClassifier_detectMultiScale_14(_nativeObj, image._nativeObj, objects_mat._nativeObj, scaleFactor);

        }

        /// <summary>
        ///  Detects objects of different sizes in the input image. The detected objects are returned as a list
        ///      of rectangles.
        /// </summary>
        /// <param name="image">
        /// Matrix of the type CV_8U containing an image where objects are detected.
        /// </param>
        /// <param name="objects">
        /// Vector of rectangles where each rectangle contains the detected object, the
        ///      rectangles may be partially outside the original image.
        /// </param>
        /// <param name="scaleFactor">
        /// Parameter specifying how much the image size is reduced at each image scale.
        /// </param>
        /// <param name="minNeighbors">
        /// Parameter specifying how many neighbors each candidate rectangle should have
        ///      to retain it.
        /// </param>
        /// <param name="flags">
        /// Parameter with the same meaning for an old cascade as in the function
        ///      cvHaarDetectObjects. It is not used for a new cascade.
        /// </param>
        /// <param name="minSize">
        /// Minimum possible object size. Objects smaller than that are ignored.
        /// </param>
        /// <param name="maxSize">
        /// Maximum possible object size. Objects larger than that are ignored. If `maxSize == minSize` model is evaluated on single scale.
        /// </param>
        public void detectMultiScale(Mat image, MatOfRect objects)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            objects?.ThrowIfDisposed();
            Mat objects_mat = objects;
            xobjdetect_CascadeClassifier_detectMultiScale_15(_nativeObj, image._nativeObj, objects_mat._nativeObj);

        }

        //
        // C++:  void cv::CascadeClassifier::detectMultiScale(Mat image, vector_Rect& objects, vector_int& numDetections, double scaleFactor = 1.1, int minNeighbors = 3, int flags = 0, Size minSize = Size(), Size maxSize = Size())
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="image">
        /// Matrix of the type CV_8U containing an image where objects are detected.
        /// </param>
        /// <param name="objects">
        /// Vector of rectangles where each rectangle contains the detected object, the
        ///      rectangles may be partially outside the original image.
        /// </param>
        /// <param name="numDetections">
        /// Vector of detection numbers for the corresponding objects. An object's number
        ///      of detections is the number of neighboring positively classified rectangles that were joined
        ///      together to form the object.
        /// </param>
        /// <param name="scaleFactor">
        /// Parameter specifying how much the image size is reduced at each image scale.
        /// </param>
        /// <param name="minNeighbors">
        /// Parameter specifying how many neighbors each candidate rectangle should have
        ///      to retain it.
        /// </param>
        /// <param name="flags">
        /// Parameter with the same meaning for an old cascade as in the function
        ///      cvHaarDetectObjects. It is not used for a new cascade.
        /// </param>
        /// <param name="minSize">
        /// Minimum possible object size. Objects smaller than that are ignored.
        /// </param>
        /// <param name="maxSize">
        /// Maximum possible object size. Objects larger than that are ignored. If `maxSize == minSize` model is evaluated on single scale.
        /// </param>
        public void detectMultiScale2(Mat image, MatOfRect objects, MatOfInt numDetections, double scaleFactor, int minNeighbors, int flags, Size minSize, Size maxSize)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            objects?.ThrowIfDisposed();
            numDetections?.ThrowIfDisposed();
            Mat objects_mat = objects;
            Mat numDetections_mat = numDetections;
            xobjdetect_CascadeClassifier_detectMultiScale2_10(_nativeObj, image._nativeObj, objects_mat._nativeObj, numDetections_mat._nativeObj, scaleFactor, minNeighbors, flags, minSize.width, minSize.height, maxSize.width, maxSize.height);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="image">
        /// Matrix of the type CV_8U containing an image where objects are detected.
        /// </param>
        /// <param name="objects">
        /// Vector of rectangles where each rectangle contains the detected object, the
        ///      rectangles may be partially outside the original image.
        /// </param>
        /// <param name="numDetections">
        /// Vector of detection numbers for the corresponding objects. An object's number
        ///      of detections is the number of neighboring positively classified rectangles that were joined
        ///      together to form the object.
        /// </param>
        /// <param name="scaleFactor">
        /// Parameter specifying how much the image size is reduced at each image scale.
        /// </param>
        /// <param name="minNeighbors">
        /// Parameter specifying how many neighbors each candidate rectangle should have
        ///      to retain it.
        /// </param>
        /// <param name="flags">
        /// Parameter with the same meaning for an old cascade as in the function
        ///      cvHaarDetectObjects. It is not used for a new cascade.
        /// </param>
        /// <param name="minSize">
        /// Minimum possible object size. Objects smaller than that are ignored.
        /// </param>
        /// <param name="maxSize">
        /// Maximum possible object size. Objects larger than that are ignored. If `maxSize == minSize` model is evaluated on single scale.
        /// </param>
        public void detectMultiScale2(Mat image, MatOfRect objects, MatOfInt numDetections, double scaleFactor, int minNeighbors, int flags, Size minSize)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            objects?.ThrowIfDisposed();
            numDetections?.ThrowIfDisposed();
            Mat objects_mat = objects;
            Mat numDetections_mat = numDetections;
            xobjdetect_CascadeClassifier_detectMultiScale2_11(_nativeObj, image._nativeObj, objects_mat._nativeObj, numDetections_mat._nativeObj, scaleFactor, minNeighbors, flags, minSize.width, minSize.height);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="image">
        /// Matrix of the type CV_8U containing an image where objects are detected.
        /// </param>
        /// <param name="objects">
        /// Vector of rectangles where each rectangle contains the detected object, the
        ///      rectangles may be partially outside the original image.
        /// </param>
        /// <param name="numDetections">
        /// Vector of detection numbers for the corresponding objects. An object's number
        ///      of detections is the number of neighboring positively classified rectangles that were joined
        ///      together to form the object.
        /// </param>
        /// <param name="scaleFactor">
        /// Parameter specifying how much the image size is reduced at each image scale.
        /// </param>
        /// <param name="minNeighbors">
        /// Parameter specifying how many neighbors each candidate rectangle should have
        ///      to retain it.
        /// </param>
        /// <param name="flags">
        /// Parameter with the same meaning for an old cascade as in the function
        ///      cvHaarDetectObjects. It is not used for a new cascade.
        /// </param>
        /// <param name="minSize">
        /// Minimum possible object size. Objects smaller than that are ignored.
        /// </param>
        /// <param name="maxSize">
        /// Maximum possible object size. Objects larger than that are ignored. If `maxSize == minSize` model is evaluated on single scale.
        /// </param>
        public void detectMultiScale2(Mat image, MatOfRect objects, MatOfInt numDetections, double scaleFactor, int minNeighbors, int flags)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            objects?.ThrowIfDisposed();
            numDetections?.ThrowIfDisposed();
            Mat objects_mat = objects;
            Mat numDetections_mat = numDetections;
            xobjdetect_CascadeClassifier_detectMultiScale2_12(_nativeObj, image._nativeObj, objects_mat._nativeObj, numDetections_mat._nativeObj, scaleFactor, minNeighbors, flags);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="image">
        /// Matrix of the type CV_8U containing an image where objects are detected.
        /// </param>
        /// <param name="objects">
        /// Vector of rectangles where each rectangle contains the detected object, the
        ///      rectangles may be partially outside the original image.
        /// </param>
        /// <param name="numDetections">
        /// Vector of detection numbers for the corresponding objects. An object's number
        ///      of detections is the number of neighboring positively classified rectangles that were joined
        ///      together to form the object.
        /// </param>
        /// <param name="scaleFactor">
        /// Parameter specifying how much the image size is reduced at each image scale.
        /// </param>
        /// <param name="minNeighbors">
        /// Parameter specifying how many neighbors each candidate rectangle should have
        ///      to retain it.
        /// </param>
        /// <param name="flags">
        /// Parameter with the same meaning for an old cascade as in the function
        ///      cvHaarDetectObjects. It is not used for a new cascade.
        /// </param>
        /// <param name="minSize">
        /// Minimum possible object size. Objects smaller than that are ignored.
        /// </param>
        /// <param name="maxSize">
        /// Maximum possible object size. Objects larger than that are ignored. If `maxSize == minSize` model is evaluated on single scale.
        /// </param>
        public void detectMultiScale2(Mat image, MatOfRect objects, MatOfInt numDetections, double scaleFactor, int minNeighbors)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            objects?.ThrowIfDisposed();
            numDetections?.ThrowIfDisposed();
            Mat objects_mat = objects;
            Mat numDetections_mat = numDetections;
            xobjdetect_CascadeClassifier_detectMultiScale2_13(_nativeObj, image._nativeObj, objects_mat._nativeObj, numDetections_mat._nativeObj, scaleFactor, minNeighbors);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="image">
        /// Matrix of the type CV_8U containing an image where objects are detected.
        /// </param>
        /// <param name="objects">
        /// Vector of rectangles where each rectangle contains the detected object, the
        ///      rectangles may be partially outside the original image.
        /// </param>
        /// <param name="numDetections">
        /// Vector of detection numbers for the corresponding objects. An object's number
        ///      of detections is the number of neighboring positively classified rectangles that were joined
        ///      together to form the object.
        /// </param>
        /// <param name="scaleFactor">
        /// Parameter specifying how much the image size is reduced at each image scale.
        /// </param>
        /// <param name="minNeighbors">
        /// Parameter specifying how many neighbors each candidate rectangle should have
        ///      to retain it.
        /// </param>
        /// <param name="flags">
        /// Parameter with the same meaning for an old cascade as in the function
        ///      cvHaarDetectObjects. It is not used for a new cascade.
        /// </param>
        /// <param name="minSize">
        /// Minimum possible object size. Objects smaller than that are ignored.
        /// </param>
        /// <param name="maxSize">
        /// Maximum possible object size. Objects larger than that are ignored. If `maxSize == minSize` model is evaluated on single scale.
        /// </param>
        public void detectMultiScale2(Mat image, MatOfRect objects, MatOfInt numDetections, double scaleFactor)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            objects?.ThrowIfDisposed();
            numDetections?.ThrowIfDisposed();
            Mat objects_mat = objects;
            Mat numDetections_mat = numDetections;
            xobjdetect_CascadeClassifier_detectMultiScale2_14(_nativeObj, image._nativeObj, objects_mat._nativeObj, numDetections_mat._nativeObj, scaleFactor);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="image">
        /// Matrix of the type CV_8U containing an image where objects are detected.
        /// </param>
        /// <param name="objects">
        /// Vector of rectangles where each rectangle contains the detected object, the
        ///      rectangles may be partially outside the original image.
        /// </param>
        /// <param name="numDetections">
        /// Vector of detection numbers for the corresponding objects. An object's number
        ///      of detections is the number of neighboring positively classified rectangles that were joined
        ///      together to form the object.
        /// </param>
        /// <param name="scaleFactor">
        /// Parameter specifying how much the image size is reduced at each image scale.
        /// </param>
        /// <param name="minNeighbors">
        /// Parameter specifying how many neighbors each candidate rectangle should have
        ///      to retain it.
        /// </param>
        /// <param name="flags">
        /// Parameter with the same meaning for an old cascade as in the function
        ///      cvHaarDetectObjects. It is not used for a new cascade.
        /// </param>
        /// <param name="minSize">
        /// Minimum possible object size. Objects smaller than that are ignored.
        /// </param>
        /// <param name="maxSize">
        /// Maximum possible object size. Objects larger than that are ignored. If `maxSize == minSize` model is evaluated on single scale.
        /// </param>
        public void detectMultiScale2(Mat image, MatOfRect objects, MatOfInt numDetections)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            objects?.ThrowIfDisposed();
            numDetections?.ThrowIfDisposed();
            Mat objects_mat = objects;
            Mat numDetections_mat = numDetections;
            xobjdetect_CascadeClassifier_detectMultiScale2_15(_nativeObj, image._nativeObj, objects_mat._nativeObj, numDetections_mat._nativeObj);

        }

        //
        // C++:  void cv::CascadeClassifier::detectMultiScale(Mat image, vector_Rect& objects, vector_int& rejectLevels, vector_double& levelWeights, double scaleFactor = 1.1, int minNeighbors = 3, int flags = 0, Size minSize = Size(), Size maxSize = Size(), bool outputRejectLevels = false)
        //

        /// <remarks>
        ///  @overload
        ///      This function allows you to retrieve the final stage decision certainty of classification.
        ///      For this, one needs to set `outputRejectLevels` on true and provide the `rejectLevels` and `levelWeights` parameter.
        ///      For each resulting detection, `levelWeights` will then contain the certainty of classification at the final stage.
        ///      This value can then be used to separate strong from weaker classifications.
        ///  
        ///      A code sample on how to use it efficiently can be found below:
        /// </remarks>
        /// <code language="c++">
        ///      Mat img;
        ///      vector<double> weights;
        ///      vector<int> levels;
        ///      vector<Rect> detections;
        ///      CascadeClassifier model("/path/to/your/model.xml");
        ///      model.detectMultiScale(img, detections, levels, weights, 1.1, 3, 0, Size(), Size(), true);
        ///      cerr << "Detection " << detections[0] << " with weight " << weights[0] << endl;
        /// </code>
        public void detectMultiScale3(Mat image, MatOfRect objects, MatOfInt rejectLevels, MatOfDouble levelWeights, double scaleFactor, int minNeighbors, int flags, Size minSize, Size maxSize, bool outputRejectLevels)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            objects?.ThrowIfDisposed();
            rejectLevels?.ThrowIfDisposed();
            levelWeights?.ThrowIfDisposed();
            Mat objects_mat = objects;
            Mat rejectLevels_mat = rejectLevels;
            Mat levelWeights_mat = levelWeights;
            xobjdetect_CascadeClassifier_detectMultiScale3_10(_nativeObj, image._nativeObj, objects_mat._nativeObj, rejectLevels_mat._nativeObj, levelWeights_mat._nativeObj, scaleFactor, minNeighbors, flags, minSize.width, minSize.height, maxSize.width, maxSize.height, outputRejectLevels);

        }

        /// <remarks>
        ///  @overload
        ///      This function allows you to retrieve the final stage decision certainty of classification.
        ///      For this, one needs to set `outputRejectLevels` on true and provide the `rejectLevels` and `levelWeights` parameter.
        ///      For each resulting detection, `levelWeights` will then contain the certainty of classification at the final stage.
        ///      This value can then be used to separate strong from weaker classifications.
        ///  
        ///      A code sample on how to use it efficiently can be found below:
        /// </remarks>
        /// <code language="c++">
        ///      Mat img;
        ///      vector<double> weights;
        ///      vector<int> levels;
        ///      vector<Rect> detections;
        ///      CascadeClassifier model("/path/to/your/model.xml");
        ///      model.detectMultiScale(img, detections, levels, weights, 1.1, 3, 0, Size(), Size(), true);
        ///      cerr << "Detection " << detections[0] << " with weight " << weights[0] << endl;
        /// </code>
        public void detectMultiScale3(Mat image, MatOfRect objects, MatOfInt rejectLevels, MatOfDouble levelWeights, double scaleFactor, int minNeighbors, int flags, Size minSize, Size maxSize)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            objects?.ThrowIfDisposed();
            rejectLevels?.ThrowIfDisposed();
            levelWeights?.ThrowIfDisposed();
            Mat objects_mat = objects;
            Mat rejectLevels_mat = rejectLevels;
            Mat levelWeights_mat = levelWeights;
            xobjdetect_CascadeClassifier_detectMultiScale3_11(_nativeObj, image._nativeObj, objects_mat._nativeObj, rejectLevels_mat._nativeObj, levelWeights_mat._nativeObj, scaleFactor, minNeighbors, flags, minSize.width, minSize.height, maxSize.width, maxSize.height);

        }

        /// <remarks>
        ///  @overload
        ///      This function allows you to retrieve the final stage decision certainty of classification.
        ///      For this, one needs to set `outputRejectLevels` on true and provide the `rejectLevels` and `levelWeights` parameter.
        ///      For each resulting detection, `levelWeights` will then contain the certainty of classification at the final stage.
        ///      This value can then be used to separate strong from weaker classifications.
        ///  
        ///      A code sample on how to use it efficiently can be found below:
        /// </remarks>
        /// <code language="c++">
        ///      Mat img;
        ///      vector<double> weights;
        ///      vector<int> levels;
        ///      vector<Rect> detections;
        ///      CascadeClassifier model("/path/to/your/model.xml");
        ///      model.detectMultiScale(img, detections, levels, weights, 1.1, 3, 0, Size(), Size(), true);
        ///      cerr << "Detection " << detections[0] << " with weight " << weights[0] << endl;
        /// </code>
        public void detectMultiScale3(Mat image, MatOfRect objects, MatOfInt rejectLevels, MatOfDouble levelWeights, double scaleFactor, int minNeighbors, int flags, Size minSize)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            objects?.ThrowIfDisposed();
            rejectLevels?.ThrowIfDisposed();
            levelWeights?.ThrowIfDisposed();
            Mat objects_mat = objects;
            Mat rejectLevels_mat = rejectLevels;
            Mat levelWeights_mat = levelWeights;
            xobjdetect_CascadeClassifier_detectMultiScale3_12(_nativeObj, image._nativeObj, objects_mat._nativeObj, rejectLevels_mat._nativeObj, levelWeights_mat._nativeObj, scaleFactor, minNeighbors, flags, minSize.width, minSize.height);

        }

        /// <remarks>
        ///  @overload
        ///      This function allows you to retrieve the final stage decision certainty of classification.
        ///      For this, one needs to set `outputRejectLevels` on true and provide the `rejectLevels` and `levelWeights` parameter.
        ///      For each resulting detection, `levelWeights` will then contain the certainty of classification at the final stage.
        ///      This value can then be used to separate strong from weaker classifications.
        ///  
        ///      A code sample on how to use it efficiently can be found below:
        /// </remarks>
        /// <code language="c++">
        ///      Mat img;
        ///      vector<double> weights;
        ///      vector<int> levels;
        ///      vector<Rect> detections;
        ///      CascadeClassifier model("/path/to/your/model.xml");
        ///      model.detectMultiScale(img, detections, levels, weights, 1.1, 3, 0, Size(), Size(), true);
        ///      cerr << "Detection " << detections[0] << " with weight " << weights[0] << endl;
        /// </code>
        public void detectMultiScale3(Mat image, MatOfRect objects, MatOfInt rejectLevels, MatOfDouble levelWeights, double scaleFactor, int minNeighbors, int flags)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            objects?.ThrowIfDisposed();
            rejectLevels?.ThrowIfDisposed();
            levelWeights?.ThrowIfDisposed();
            Mat objects_mat = objects;
            Mat rejectLevels_mat = rejectLevels;
            Mat levelWeights_mat = levelWeights;
            xobjdetect_CascadeClassifier_detectMultiScale3_13(_nativeObj, image._nativeObj, objects_mat._nativeObj, rejectLevels_mat._nativeObj, levelWeights_mat._nativeObj, scaleFactor, minNeighbors, flags);

        }

        /// <remarks>
        ///  @overload
        ///      This function allows you to retrieve the final stage decision certainty of classification.
        ///      For this, one needs to set `outputRejectLevels` on true and provide the `rejectLevels` and `levelWeights` parameter.
        ///      For each resulting detection, `levelWeights` will then contain the certainty of classification at the final stage.
        ///      This value can then be used to separate strong from weaker classifications.
        ///  
        ///      A code sample on how to use it efficiently can be found below:
        /// </remarks>
        /// <code language="c++">
        ///      Mat img;
        ///      vector<double> weights;
        ///      vector<int> levels;
        ///      vector<Rect> detections;
        ///      CascadeClassifier model("/path/to/your/model.xml");
        ///      model.detectMultiScale(img, detections, levels, weights, 1.1, 3, 0, Size(), Size(), true);
        ///      cerr << "Detection " << detections[0] << " with weight " << weights[0] << endl;
        /// </code>
        public void detectMultiScale3(Mat image, MatOfRect objects, MatOfInt rejectLevels, MatOfDouble levelWeights, double scaleFactor, int minNeighbors)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            objects?.ThrowIfDisposed();
            rejectLevels?.ThrowIfDisposed();
            levelWeights?.ThrowIfDisposed();
            Mat objects_mat = objects;
            Mat rejectLevels_mat = rejectLevels;
            Mat levelWeights_mat = levelWeights;
            xobjdetect_CascadeClassifier_detectMultiScale3_14(_nativeObj, image._nativeObj, objects_mat._nativeObj, rejectLevels_mat._nativeObj, levelWeights_mat._nativeObj, scaleFactor, minNeighbors);

        }

        /// <remarks>
        ///  @overload
        ///      This function allows you to retrieve the final stage decision certainty of classification.
        ///      For this, one needs to set `outputRejectLevels` on true and provide the `rejectLevels` and `levelWeights` parameter.
        ///      For each resulting detection, `levelWeights` will then contain the certainty of classification at the final stage.
        ///      This value can then be used to separate strong from weaker classifications.
        ///  
        ///      A code sample on how to use it efficiently can be found below:
        /// </remarks>
        /// <code language="c++">
        ///      Mat img;
        ///      vector<double> weights;
        ///      vector<int> levels;
        ///      vector<Rect> detections;
        ///      CascadeClassifier model("/path/to/your/model.xml");
        ///      model.detectMultiScale(img, detections, levels, weights, 1.1, 3, 0, Size(), Size(), true);
        ///      cerr << "Detection " << detections[0] << " with weight " << weights[0] << endl;
        /// </code>
        public void detectMultiScale3(Mat image, MatOfRect objects, MatOfInt rejectLevels, MatOfDouble levelWeights, double scaleFactor)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            objects?.ThrowIfDisposed();
            rejectLevels?.ThrowIfDisposed();
            levelWeights?.ThrowIfDisposed();
            Mat objects_mat = objects;
            Mat rejectLevels_mat = rejectLevels;
            Mat levelWeights_mat = levelWeights;
            xobjdetect_CascadeClassifier_detectMultiScale3_15(_nativeObj, image._nativeObj, objects_mat._nativeObj, rejectLevels_mat._nativeObj, levelWeights_mat._nativeObj, scaleFactor);

        }

        /// <remarks>
        ///  @overload
        ///      This function allows you to retrieve the final stage decision certainty of classification.
        ///      For this, one needs to set `outputRejectLevels` on true and provide the `rejectLevels` and `levelWeights` parameter.
        ///      For each resulting detection, `levelWeights` will then contain the certainty of classification at the final stage.
        ///      This value can then be used to separate strong from weaker classifications.
        ///  
        ///      A code sample on how to use it efficiently can be found below:
        /// </remarks>
        /// <code language="c++">
        ///      Mat img;
        ///      vector<double> weights;
        ///      vector<int> levels;
        ///      vector<Rect> detections;
        ///      CascadeClassifier model("/path/to/your/model.xml");
        ///      model.detectMultiScale(img, detections, levels, weights, 1.1, 3, 0, Size(), Size(), true);
        ///      cerr << "Detection " << detections[0] << " with weight " << weights[0] << endl;
        /// </code>
        public void detectMultiScale3(Mat image, MatOfRect objects, MatOfInt rejectLevels, MatOfDouble levelWeights)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            objects?.ThrowIfDisposed();
            rejectLevels?.ThrowIfDisposed();
            levelWeights?.ThrowIfDisposed();
            Mat objects_mat = objects;
            Mat rejectLevels_mat = rejectLevels;
            Mat levelWeights_mat = levelWeights;
            xobjdetect_CascadeClassifier_detectMultiScale3_16(_nativeObj, image._nativeObj, objects_mat._nativeObj, rejectLevels_mat._nativeObj, levelWeights_mat._nativeObj);

        }

        //
        // C++:  bool cv::CascadeClassifier::isOldFormatCascade()
        //

        public bool isOldFormatCascade()
        {
            ThrowIfDisposed();

            return xobjdetect_CascadeClassifier_isOldFormatCascade_10(_nativeObj);

        }

        //
        // C++:  Size cv::CascadeClassifier::getOriginalWindowSize()
        //

        public Size getOriginalWindowSize()
        {
            ThrowIfDisposed();

            double[] tmpArray = new double[2];
            xobjdetect_CascadeClassifier_getOriginalWindowSize_10(_nativeObj, tmpArray);
            Size retVal = new Size(tmpArray);

            return retVal;
        }

        //
        // C++:  int cv::CascadeClassifier::getFeatureType()
        //

        public int getFeatureType()
        {
            ThrowIfDisposed();

            return xobjdetect_CascadeClassifier_getFeatureType_10(_nativeObj);

        }

        //
        // C++: static bool cv::CascadeClassifier::convert(String oldcascade, String newcascade)
        //

        public static bool convert(string oldcascade, string newcascade)
        {

            return xobjdetect_CascadeClassifier_convert_10(oldcascade, newcascade);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:   cv::CascadeClassifier::CascadeClassifier()
        [DllImport(LIBNAME)]
        private static extern IntPtr xobjdetect_CascadeClassifier_CascadeClassifier_10();

        // C++:   cv::CascadeClassifier::CascadeClassifier(String filename)
        [DllImport(LIBNAME)]
        private static extern IntPtr xobjdetect_CascadeClassifier_CascadeClassifier_11(string filename);

        // C++:  bool cv::CascadeClassifier::empty()
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool xobjdetect_CascadeClassifier_empty_10(IntPtr nativeObj);

        // C++:  bool cv::CascadeClassifier::load(String filename)
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool xobjdetect_CascadeClassifier_load_10(IntPtr nativeObj, string filename);

        // C++:  void cv::CascadeClassifier::detectMultiScale(Mat image, vector_Rect& objects, double scaleFactor = 1.1, int minNeighbors = 3, int flags = 0, Size minSize = Size(), Size maxSize = Size())
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_CascadeClassifier_detectMultiScale_10(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr objects_mat_nativeObj, double scaleFactor, int minNeighbors, int flags, double minSize_width, double minSize_height, double maxSize_width, double maxSize_height);
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_CascadeClassifier_detectMultiScale_11(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr objects_mat_nativeObj, double scaleFactor, int minNeighbors, int flags, double minSize_width, double minSize_height);
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_CascadeClassifier_detectMultiScale_12(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr objects_mat_nativeObj, double scaleFactor, int minNeighbors, int flags);
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_CascadeClassifier_detectMultiScale_13(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr objects_mat_nativeObj, double scaleFactor, int minNeighbors);
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_CascadeClassifier_detectMultiScale_14(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr objects_mat_nativeObj, double scaleFactor);
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_CascadeClassifier_detectMultiScale_15(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr objects_mat_nativeObj);

        // C++:  void cv::CascadeClassifier::detectMultiScale(Mat image, vector_Rect& objects, vector_int& numDetections, double scaleFactor = 1.1, int minNeighbors = 3, int flags = 0, Size minSize = Size(), Size maxSize = Size())
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_CascadeClassifier_detectMultiScale2_10(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr objects_mat_nativeObj, IntPtr numDetections_mat_nativeObj, double scaleFactor, int minNeighbors, int flags, double minSize_width, double minSize_height, double maxSize_width, double maxSize_height);
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_CascadeClassifier_detectMultiScale2_11(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr objects_mat_nativeObj, IntPtr numDetections_mat_nativeObj, double scaleFactor, int minNeighbors, int flags, double minSize_width, double minSize_height);
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_CascadeClassifier_detectMultiScale2_12(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr objects_mat_nativeObj, IntPtr numDetections_mat_nativeObj, double scaleFactor, int minNeighbors, int flags);
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_CascadeClassifier_detectMultiScale2_13(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr objects_mat_nativeObj, IntPtr numDetections_mat_nativeObj, double scaleFactor, int minNeighbors);
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_CascadeClassifier_detectMultiScale2_14(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr objects_mat_nativeObj, IntPtr numDetections_mat_nativeObj, double scaleFactor);
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_CascadeClassifier_detectMultiScale2_15(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr objects_mat_nativeObj, IntPtr numDetections_mat_nativeObj);

        // C++:  void cv::CascadeClassifier::detectMultiScale(Mat image, vector_Rect& objects, vector_int& rejectLevels, vector_double& levelWeights, double scaleFactor = 1.1, int minNeighbors = 3, int flags = 0, Size minSize = Size(), Size maxSize = Size(), bool outputRejectLevels = false)
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_CascadeClassifier_detectMultiScale3_10(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr objects_mat_nativeObj, IntPtr rejectLevels_mat_nativeObj, IntPtr levelWeights_mat_nativeObj, double scaleFactor, int minNeighbors, int flags, double minSize_width, double minSize_height, double maxSize_width, double maxSize_height, [MarshalAs(UnmanagedType.U1)] bool outputRejectLevels);
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_CascadeClassifier_detectMultiScale3_11(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr objects_mat_nativeObj, IntPtr rejectLevels_mat_nativeObj, IntPtr levelWeights_mat_nativeObj, double scaleFactor, int minNeighbors, int flags, double minSize_width, double minSize_height, double maxSize_width, double maxSize_height);
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_CascadeClassifier_detectMultiScale3_12(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr objects_mat_nativeObj, IntPtr rejectLevels_mat_nativeObj, IntPtr levelWeights_mat_nativeObj, double scaleFactor, int minNeighbors, int flags, double minSize_width, double minSize_height);
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_CascadeClassifier_detectMultiScale3_13(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr objects_mat_nativeObj, IntPtr rejectLevels_mat_nativeObj, IntPtr levelWeights_mat_nativeObj, double scaleFactor, int minNeighbors, int flags);
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_CascadeClassifier_detectMultiScale3_14(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr objects_mat_nativeObj, IntPtr rejectLevels_mat_nativeObj, IntPtr levelWeights_mat_nativeObj, double scaleFactor, int minNeighbors);
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_CascadeClassifier_detectMultiScale3_15(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr objects_mat_nativeObj, IntPtr rejectLevels_mat_nativeObj, IntPtr levelWeights_mat_nativeObj, double scaleFactor);
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_CascadeClassifier_detectMultiScale3_16(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr objects_mat_nativeObj, IntPtr rejectLevels_mat_nativeObj, IntPtr levelWeights_mat_nativeObj);

        // C++:  bool cv::CascadeClassifier::isOldFormatCascade()
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool xobjdetect_CascadeClassifier_isOldFormatCascade_10(IntPtr nativeObj);

        // C++:  Size cv::CascadeClassifier::getOriginalWindowSize()
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_CascadeClassifier_getOriginalWindowSize_10(IntPtr nativeObj, double[] retVal);

        // C++:  int cv::CascadeClassifier::getFeatureType()
        [DllImport(LIBNAME)]
        private static extern int xobjdetect_CascadeClassifier_getFeatureType_10(IntPtr nativeObj);

        // C++: static bool cv::CascadeClassifier::convert(String oldcascade, String newcascade)
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool xobjdetect_CascadeClassifier_convert_10(string oldcascade, string newcascade);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_CascadeClassifier_delete(IntPtr nativeObj);

    }
}
