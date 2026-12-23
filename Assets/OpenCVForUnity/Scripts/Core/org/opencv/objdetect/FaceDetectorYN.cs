
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
#if !UNITY_WSA_10_0
using OpenCVForUnity.DnnModule;
#endif
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.ObjdetectModule
{
    // C++: class FaceDetectorYN
    /// <summary>
    ///  DNN-based face detector
    /// </summary>
    /// <remarks>
    ///  model download link: https://github.com/opencv/opencv_zoo/tree/master/models/face_detection_yunet
    /// </remarks>
    public partial class FaceDetectorYN : DisposableOpenCVObject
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
                        objdetect_FaceDetectorYN_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal FaceDetectorYN(IntPtr addr) : base(addr)
        {

        }

        public IntPtr getNativeObjAddr()
        {
            return _nativeObj;
        }

        // internal usage only
        public static FaceDetectorYN __fromPtr__(IntPtr addr)
        {
            return new FaceDetectorYN(addr);
        }

        //
        // C++:  void cv::FaceDetectorYN::setInputSize(Size input_size)
        //

        /// <summary>
        ///  Set the size for the network input, which overwrites the input size of creating model. Call this method when the size of input image does not match the input size when creating model
        /// </summary>
        /// <param name="input_size">
        /// the size of the input image
        /// </param>
        public void setInputSize(Size input_size)
        {
            ThrowIfDisposed();

            objdetect_FaceDetectorYN_setInputSize_10(_nativeObj, input_size.width, input_size.height);

        }

        //
        // C++:  Size cv::FaceDetectorYN::getInputSize()
        //

        public Size getInputSize()
        {
            ThrowIfDisposed();

            double[] tmpArray = new double[2];
            objdetect_FaceDetectorYN_getInputSize_10(_nativeObj, tmpArray);
            Size retVal = new Size(tmpArray);

            return retVal;
        }

        //
        // C++:  void cv::FaceDetectorYN::setScoreThreshold(float score_threshold)
        //

        /// <summary>
        ///  Set the score threshold to filter out bounding boxes of score less than the given value
        /// </summary>
        /// <param name="score_threshold">
        /// threshold for filtering out bounding boxes
        /// </param>
        public void setScoreThreshold(float score_threshold)
        {
            ThrowIfDisposed();

            objdetect_FaceDetectorYN_setScoreThreshold_10(_nativeObj, score_threshold);

        }

        //
        // C++:  float cv::FaceDetectorYN::getScoreThreshold()
        //

        public float getScoreThreshold()
        {
            ThrowIfDisposed();

            return objdetect_FaceDetectorYN_getScoreThreshold_10(_nativeObj);

        }

        //
        // C++:  void cv::FaceDetectorYN::setNMSThreshold(float nms_threshold)
        //

        /// <summary>
        ///  Set the Non-maximum-suppression threshold to suppress bounding boxes that have IoU greater than the given value
        /// </summary>
        /// <param name="nms_threshold">
        /// threshold for NMS operation
        /// </param>
        public void setNMSThreshold(float nms_threshold)
        {
            ThrowIfDisposed();

            objdetect_FaceDetectorYN_setNMSThreshold_10(_nativeObj, nms_threshold);

        }

        //
        // C++:  float cv::FaceDetectorYN::getNMSThreshold()
        //

        public float getNMSThreshold()
        {
            ThrowIfDisposed();

            return objdetect_FaceDetectorYN_getNMSThreshold_10(_nativeObj);

        }

        //
        // C++:  void cv::FaceDetectorYN::setTopK(int top_k)
        //

        /// <summary>
        ///  Set the number of bounding boxes preserved before NMS
        /// </summary>
        /// <param name="top_k">
        /// the number of bounding boxes to preserve from top rank based on score
        /// </param>
        public void setTopK(int top_k)
        {
            ThrowIfDisposed();

            objdetect_FaceDetectorYN_setTopK_10(_nativeObj, top_k);

        }

        //
        // C++:  int cv::FaceDetectorYN::getTopK()
        //

        public int getTopK()
        {
            ThrowIfDisposed();

            return objdetect_FaceDetectorYN_getTopK_10(_nativeObj);

        }

        //
        // C++:  int cv::FaceDetectorYN::detect(Mat image, Mat& faces)
        //

        /// <summary>
        ///  Detects faces in the input image. Following is an example output.
        /// </summary>
        /// <remarks>
        ///         ![image](pics/lena-face-detection.jpg)
        /// </remarks>
        /// <param name="image">
        /// an image to detect
        /// </param>
        /// <param name="faces">
        /// detection results stored in a 2D cv::Mat of shape [num_faces, 15]
        ///          - 0-1: x, y of bbox top left corner
        ///          - 2-3: width, height of bbox
        ///          - 4-5: x, y of right eye (blue point in the example image)
        ///          - 6-7: x, y of left eye (red point in the example image)
        ///          - 8-9: x, y of nose tip (green point in the example image)
        ///          - 10-11: x, y of right corner of mouth (pink point in the example image)
        ///          - 12-13: x, y of left corner of mouth (yellow point in the example image)
        ///          - 14: face score
        /// </param>
        public int detect(Mat image, Mat faces)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            faces?.ThrowIfDisposed();

            return objdetect_FaceDetectorYN_detect_10(_nativeObj, image._nativeObj, faces._nativeObj);

        }

        //
        // C++: static Ptr_FaceDetectorYN cv::FaceDetectorYN::create(String model, String config, Size input_size, float score_threshold = 0.9f, float nms_threshold = 0.3f, int top_k = 5000, int backend_id = 0, int target_id = 0)
        //

        /// <summary>
        ///  Creates an instance of face detector class with given parameters
        /// </summary>
        /// <param name="model">
        /// the path to the requested model
        /// </param>
        /// <param name="config">
        /// the path to the config file for compatibility, which is not requested for ONNX models
        /// </param>
        /// <param name="input_size">
        /// the size of the input image
        /// </param>
        /// <param name="score_threshold">
        /// the threshold to filter out bounding boxes of score smaller than the given value
        /// </param>
        /// <param name="nms_threshold">
        /// the threshold to suppress bounding boxes of IoU bigger than the given value
        /// </param>
        /// <param name="top_k">
        /// keep top K bboxes before NMS
        /// </param>
        /// <param name="backend_id">
        /// the id of backend
        /// </param>
        /// <param name="target_id">
        /// the id of target device
        /// </param>
        public static FaceDetectorYN create(string model, string config, Size input_size, float score_threshold, float nms_threshold, int top_k, int backend_id, int target_id)
        {

            return FaceDetectorYN.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(objdetect_FaceDetectorYN_create_10(model, config, input_size.width, input_size.height, score_threshold, nms_threshold, top_k, backend_id, target_id)));

        }

        /// <summary>
        ///  Creates an instance of face detector class with given parameters
        /// </summary>
        /// <param name="model">
        /// the path to the requested model
        /// </param>
        /// <param name="config">
        /// the path to the config file for compatibility, which is not requested for ONNX models
        /// </param>
        /// <param name="input_size">
        /// the size of the input image
        /// </param>
        /// <param name="score_threshold">
        /// the threshold to filter out bounding boxes of score smaller than the given value
        /// </param>
        /// <param name="nms_threshold">
        /// the threshold to suppress bounding boxes of IoU bigger than the given value
        /// </param>
        /// <param name="top_k">
        /// keep top K bboxes before NMS
        /// </param>
        /// <param name="backend_id">
        /// the id of backend
        /// </param>
        /// <param name="target_id">
        /// the id of target device
        /// </param>
        public static FaceDetectorYN create(string model, string config, Size input_size, float score_threshold, float nms_threshold, int top_k, int backend_id)
        {

            return FaceDetectorYN.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(objdetect_FaceDetectorYN_create_11(model, config, input_size.width, input_size.height, score_threshold, nms_threshold, top_k, backend_id)));

        }

        /// <summary>
        ///  Creates an instance of face detector class with given parameters
        /// </summary>
        /// <param name="model">
        /// the path to the requested model
        /// </param>
        /// <param name="config">
        /// the path to the config file for compatibility, which is not requested for ONNX models
        /// </param>
        /// <param name="input_size">
        /// the size of the input image
        /// </param>
        /// <param name="score_threshold">
        /// the threshold to filter out bounding boxes of score smaller than the given value
        /// </param>
        /// <param name="nms_threshold">
        /// the threshold to suppress bounding boxes of IoU bigger than the given value
        /// </param>
        /// <param name="top_k">
        /// keep top K bboxes before NMS
        /// </param>
        /// <param name="backend_id">
        /// the id of backend
        /// </param>
        /// <param name="target_id">
        /// the id of target device
        /// </param>
        public static FaceDetectorYN create(string model, string config, Size input_size, float score_threshold, float nms_threshold, int top_k)
        {

            return FaceDetectorYN.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(objdetect_FaceDetectorYN_create_12(model, config, input_size.width, input_size.height, score_threshold, nms_threshold, top_k)));

        }

        /// <summary>
        ///  Creates an instance of face detector class with given parameters
        /// </summary>
        /// <param name="model">
        /// the path to the requested model
        /// </param>
        /// <param name="config">
        /// the path to the config file for compatibility, which is not requested for ONNX models
        /// </param>
        /// <param name="input_size">
        /// the size of the input image
        /// </param>
        /// <param name="score_threshold">
        /// the threshold to filter out bounding boxes of score smaller than the given value
        /// </param>
        /// <param name="nms_threshold">
        /// the threshold to suppress bounding boxes of IoU bigger than the given value
        /// </param>
        /// <param name="top_k">
        /// keep top K bboxes before NMS
        /// </param>
        /// <param name="backend_id">
        /// the id of backend
        /// </param>
        /// <param name="target_id">
        /// the id of target device
        /// </param>
        public static FaceDetectorYN create(string model, string config, Size input_size, float score_threshold, float nms_threshold)
        {

            return FaceDetectorYN.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(objdetect_FaceDetectorYN_create_13(model, config, input_size.width, input_size.height, score_threshold, nms_threshold)));

        }

        /// <summary>
        ///  Creates an instance of face detector class with given parameters
        /// </summary>
        /// <param name="model">
        /// the path to the requested model
        /// </param>
        /// <param name="config">
        /// the path to the config file for compatibility, which is not requested for ONNX models
        /// </param>
        /// <param name="input_size">
        /// the size of the input image
        /// </param>
        /// <param name="score_threshold">
        /// the threshold to filter out bounding boxes of score smaller than the given value
        /// </param>
        /// <param name="nms_threshold">
        /// the threshold to suppress bounding boxes of IoU bigger than the given value
        /// </param>
        /// <param name="top_k">
        /// keep top K bboxes before NMS
        /// </param>
        /// <param name="backend_id">
        /// the id of backend
        /// </param>
        /// <param name="target_id">
        /// the id of target device
        /// </param>
        public static FaceDetectorYN create(string model, string config, Size input_size, float score_threshold)
        {

            return FaceDetectorYN.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(objdetect_FaceDetectorYN_create_14(model, config, input_size.width, input_size.height, score_threshold)));

        }

        /// <summary>
        ///  Creates an instance of face detector class with given parameters
        /// </summary>
        /// <param name="model">
        /// the path to the requested model
        /// </param>
        /// <param name="config">
        /// the path to the config file for compatibility, which is not requested for ONNX models
        /// </param>
        /// <param name="input_size">
        /// the size of the input image
        /// </param>
        /// <param name="score_threshold">
        /// the threshold to filter out bounding boxes of score smaller than the given value
        /// </param>
        /// <param name="nms_threshold">
        /// the threshold to suppress bounding boxes of IoU bigger than the given value
        /// </param>
        /// <param name="top_k">
        /// keep top K bboxes before NMS
        /// </param>
        /// <param name="backend_id">
        /// the id of backend
        /// </param>
        /// <param name="target_id">
        /// the id of target device
        /// </param>
        public static FaceDetectorYN create(string model, string config, Size input_size)
        {

            return FaceDetectorYN.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(objdetect_FaceDetectorYN_create_15(model, config, input_size.width, input_size.height)));

        }

        //
        // C++: static Ptr_FaceDetectorYN cv::FaceDetectorYN::create(String framework, vector_uchar bufferModel, vector_uchar bufferConfig, Size input_size, float score_threshold = 0.9f, float nms_threshold = 0.3f, int top_k = 5000, int backend_id = 0, int target_id = 0)
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="framework">
        /// Name of origin framework
        /// </param>
        /// <param name="bufferModel">
        /// A buffer with a content of binary file with weights
        /// </param>
        /// <param name="bufferConfig">
        /// A buffer with a content of text file contains network configuration
        /// </param>
        /// <param name="input_size">
        /// the size of the input image
        /// </param>
        /// <param name="score_threshold">
        /// the threshold to filter out bounding boxes of score smaller than the given value
        /// </param>
        /// <param name="nms_threshold">
        /// the threshold to suppress bounding boxes of IoU bigger than the given value
        /// </param>
        /// <param name="top_k">
        /// keep top K bboxes before NMS
        /// </param>
        /// <param name="backend_id">
        /// the id of backend
        /// </param>
        /// <param name="target_id">
        /// the id of target device
        /// </param>
        public static FaceDetectorYN create(string framework, MatOfByte bufferModel, MatOfByte bufferConfig, Size input_size, float score_threshold, float nms_threshold, int top_k, int backend_id, int target_id)
        {
            bufferModel?.ThrowIfDisposed();
            bufferConfig?.ThrowIfDisposed();
            Mat bufferModel_mat = bufferModel;
            Mat bufferConfig_mat = bufferConfig;
            return FaceDetectorYN.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(objdetect_FaceDetectorYN_create_16(framework, bufferModel_mat._nativeObj, bufferConfig_mat._nativeObj, input_size.width, input_size.height, score_threshold, nms_threshold, top_k, backend_id, target_id)));

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="framework">
        /// Name of origin framework
        /// </param>
        /// <param name="bufferModel">
        /// A buffer with a content of binary file with weights
        /// </param>
        /// <param name="bufferConfig">
        /// A buffer with a content of text file contains network configuration
        /// </param>
        /// <param name="input_size">
        /// the size of the input image
        /// </param>
        /// <param name="score_threshold">
        /// the threshold to filter out bounding boxes of score smaller than the given value
        /// </param>
        /// <param name="nms_threshold">
        /// the threshold to suppress bounding boxes of IoU bigger than the given value
        /// </param>
        /// <param name="top_k">
        /// keep top K bboxes before NMS
        /// </param>
        /// <param name="backend_id">
        /// the id of backend
        /// </param>
        /// <param name="target_id">
        /// the id of target device
        /// </param>
        public static FaceDetectorYN create(string framework, MatOfByte bufferModel, MatOfByte bufferConfig, Size input_size, float score_threshold, float nms_threshold, int top_k, int backend_id)
        {
            bufferModel?.ThrowIfDisposed();
            bufferConfig?.ThrowIfDisposed();
            Mat bufferModel_mat = bufferModel;
            Mat bufferConfig_mat = bufferConfig;
            return FaceDetectorYN.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(objdetect_FaceDetectorYN_create_17(framework, bufferModel_mat._nativeObj, bufferConfig_mat._nativeObj, input_size.width, input_size.height, score_threshold, nms_threshold, top_k, backend_id)));

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="framework">
        /// Name of origin framework
        /// </param>
        /// <param name="bufferModel">
        /// A buffer with a content of binary file with weights
        /// </param>
        /// <param name="bufferConfig">
        /// A buffer with a content of text file contains network configuration
        /// </param>
        /// <param name="input_size">
        /// the size of the input image
        /// </param>
        /// <param name="score_threshold">
        /// the threshold to filter out bounding boxes of score smaller than the given value
        /// </param>
        /// <param name="nms_threshold">
        /// the threshold to suppress bounding boxes of IoU bigger than the given value
        /// </param>
        /// <param name="top_k">
        /// keep top K bboxes before NMS
        /// </param>
        /// <param name="backend_id">
        /// the id of backend
        /// </param>
        /// <param name="target_id">
        /// the id of target device
        /// </param>
        public static FaceDetectorYN create(string framework, MatOfByte bufferModel, MatOfByte bufferConfig, Size input_size, float score_threshold, float nms_threshold, int top_k)
        {
            bufferModel?.ThrowIfDisposed();
            bufferConfig?.ThrowIfDisposed();
            Mat bufferModel_mat = bufferModel;
            Mat bufferConfig_mat = bufferConfig;
            return FaceDetectorYN.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(objdetect_FaceDetectorYN_create_18(framework, bufferModel_mat._nativeObj, bufferConfig_mat._nativeObj, input_size.width, input_size.height, score_threshold, nms_threshold, top_k)));

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="framework">
        /// Name of origin framework
        /// </param>
        /// <param name="bufferModel">
        /// A buffer with a content of binary file with weights
        /// </param>
        /// <param name="bufferConfig">
        /// A buffer with a content of text file contains network configuration
        /// </param>
        /// <param name="input_size">
        /// the size of the input image
        /// </param>
        /// <param name="score_threshold">
        /// the threshold to filter out bounding boxes of score smaller than the given value
        /// </param>
        /// <param name="nms_threshold">
        /// the threshold to suppress bounding boxes of IoU bigger than the given value
        /// </param>
        /// <param name="top_k">
        /// keep top K bboxes before NMS
        /// </param>
        /// <param name="backend_id">
        /// the id of backend
        /// </param>
        /// <param name="target_id">
        /// the id of target device
        /// </param>
        public static FaceDetectorYN create(string framework, MatOfByte bufferModel, MatOfByte bufferConfig, Size input_size, float score_threshold, float nms_threshold)
        {
            bufferModel?.ThrowIfDisposed();
            bufferConfig?.ThrowIfDisposed();
            Mat bufferModel_mat = bufferModel;
            Mat bufferConfig_mat = bufferConfig;
            return FaceDetectorYN.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(objdetect_FaceDetectorYN_create_19(framework, bufferModel_mat._nativeObj, bufferConfig_mat._nativeObj, input_size.width, input_size.height, score_threshold, nms_threshold)));

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="framework">
        /// Name of origin framework
        /// </param>
        /// <param name="bufferModel">
        /// A buffer with a content of binary file with weights
        /// </param>
        /// <param name="bufferConfig">
        /// A buffer with a content of text file contains network configuration
        /// </param>
        /// <param name="input_size">
        /// the size of the input image
        /// </param>
        /// <param name="score_threshold">
        /// the threshold to filter out bounding boxes of score smaller than the given value
        /// </param>
        /// <param name="nms_threshold">
        /// the threshold to suppress bounding boxes of IoU bigger than the given value
        /// </param>
        /// <param name="top_k">
        /// keep top K bboxes before NMS
        /// </param>
        /// <param name="backend_id">
        /// the id of backend
        /// </param>
        /// <param name="target_id">
        /// the id of target device
        /// </param>
        public static FaceDetectorYN create(string framework, MatOfByte bufferModel, MatOfByte bufferConfig, Size input_size, float score_threshold)
        {
            bufferModel?.ThrowIfDisposed();
            bufferConfig?.ThrowIfDisposed();
            Mat bufferModel_mat = bufferModel;
            Mat bufferConfig_mat = bufferConfig;
            return FaceDetectorYN.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(objdetect_FaceDetectorYN_create_110(framework, bufferModel_mat._nativeObj, bufferConfig_mat._nativeObj, input_size.width, input_size.height, score_threshold)));

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="framework">
        /// Name of origin framework
        /// </param>
        /// <param name="bufferModel">
        /// A buffer with a content of binary file with weights
        /// </param>
        /// <param name="bufferConfig">
        /// A buffer with a content of text file contains network configuration
        /// </param>
        /// <param name="input_size">
        /// the size of the input image
        /// </param>
        /// <param name="score_threshold">
        /// the threshold to filter out bounding boxes of score smaller than the given value
        /// </param>
        /// <param name="nms_threshold">
        /// the threshold to suppress bounding boxes of IoU bigger than the given value
        /// </param>
        /// <param name="top_k">
        /// keep top K bboxes before NMS
        /// </param>
        /// <param name="backend_id">
        /// the id of backend
        /// </param>
        /// <param name="target_id">
        /// the id of target device
        /// </param>
        public static FaceDetectorYN create(string framework, MatOfByte bufferModel, MatOfByte bufferConfig, Size input_size)
        {
            bufferModel?.ThrowIfDisposed();
            bufferConfig?.ThrowIfDisposed();
            Mat bufferModel_mat = bufferModel;
            Mat bufferConfig_mat = bufferConfig;
            return FaceDetectorYN.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(objdetect_FaceDetectorYN_create_111(framework, bufferModel_mat._nativeObj, bufferConfig_mat._nativeObj, input_size.width, input_size.height)));

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:  void cv::FaceDetectorYN::setInputSize(Size input_size)
        [DllImport(LIBNAME)]
        private static extern void objdetect_FaceDetectorYN_setInputSize_10(IntPtr nativeObj, double input_size_width, double input_size_height);

        // C++:  Size cv::FaceDetectorYN::getInputSize()
        [DllImport(LIBNAME)]
        private static extern void objdetect_FaceDetectorYN_getInputSize_10(IntPtr nativeObj, double[] retVal);

        // C++:  void cv::FaceDetectorYN::setScoreThreshold(float score_threshold)
        [DllImport(LIBNAME)]
        private static extern void objdetect_FaceDetectorYN_setScoreThreshold_10(IntPtr nativeObj, float score_threshold);

        // C++:  float cv::FaceDetectorYN::getScoreThreshold()
        [DllImport(LIBNAME)]
        private static extern float objdetect_FaceDetectorYN_getScoreThreshold_10(IntPtr nativeObj);

        // C++:  void cv::FaceDetectorYN::setNMSThreshold(float nms_threshold)
        [DllImport(LIBNAME)]
        private static extern void objdetect_FaceDetectorYN_setNMSThreshold_10(IntPtr nativeObj, float nms_threshold);

        // C++:  float cv::FaceDetectorYN::getNMSThreshold()
        [DllImport(LIBNAME)]
        private static extern float objdetect_FaceDetectorYN_getNMSThreshold_10(IntPtr nativeObj);

        // C++:  void cv::FaceDetectorYN::setTopK(int top_k)
        [DllImport(LIBNAME)]
        private static extern void objdetect_FaceDetectorYN_setTopK_10(IntPtr nativeObj, int top_k);

        // C++:  int cv::FaceDetectorYN::getTopK()
        [DllImport(LIBNAME)]
        private static extern int objdetect_FaceDetectorYN_getTopK_10(IntPtr nativeObj);

        // C++:  int cv::FaceDetectorYN::detect(Mat image, Mat& faces)
        [DllImport(LIBNAME)]
        private static extern int objdetect_FaceDetectorYN_detect_10(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr faces_nativeObj);

        // C++: static Ptr_FaceDetectorYN cv::FaceDetectorYN::create(String model, String config, Size input_size, float score_threshold = 0.9f, float nms_threshold = 0.3f, int top_k = 5000, int backend_id = 0, int target_id = 0)
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_FaceDetectorYN_create_10(string model, string config, double input_size_width, double input_size_height, float score_threshold, float nms_threshold, int top_k, int backend_id, int target_id);
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_FaceDetectorYN_create_11(string model, string config, double input_size_width, double input_size_height, float score_threshold, float nms_threshold, int top_k, int backend_id);
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_FaceDetectorYN_create_12(string model, string config, double input_size_width, double input_size_height, float score_threshold, float nms_threshold, int top_k);
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_FaceDetectorYN_create_13(string model, string config, double input_size_width, double input_size_height, float score_threshold, float nms_threshold);
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_FaceDetectorYN_create_14(string model, string config, double input_size_width, double input_size_height, float score_threshold);
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_FaceDetectorYN_create_15(string model, string config, double input_size_width, double input_size_height);

        // C++: static Ptr_FaceDetectorYN cv::FaceDetectorYN::create(String framework, vector_uchar bufferModel, vector_uchar bufferConfig, Size input_size, float score_threshold = 0.9f, float nms_threshold = 0.3f, int top_k = 5000, int backend_id = 0, int target_id = 0)
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_FaceDetectorYN_create_16(string framework, IntPtr bufferModel_mat_nativeObj, IntPtr bufferConfig_mat_nativeObj, double input_size_width, double input_size_height, float score_threshold, float nms_threshold, int top_k, int backend_id, int target_id);
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_FaceDetectorYN_create_17(string framework, IntPtr bufferModel_mat_nativeObj, IntPtr bufferConfig_mat_nativeObj, double input_size_width, double input_size_height, float score_threshold, float nms_threshold, int top_k, int backend_id);
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_FaceDetectorYN_create_18(string framework, IntPtr bufferModel_mat_nativeObj, IntPtr bufferConfig_mat_nativeObj, double input_size_width, double input_size_height, float score_threshold, float nms_threshold, int top_k);
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_FaceDetectorYN_create_19(string framework, IntPtr bufferModel_mat_nativeObj, IntPtr bufferConfig_mat_nativeObj, double input_size_width, double input_size_height, float score_threshold, float nms_threshold);
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_FaceDetectorYN_create_110(string framework, IntPtr bufferModel_mat_nativeObj, IntPtr bufferConfig_mat_nativeObj, double input_size_width, double input_size_height, float score_threshold);
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_FaceDetectorYN_create_111(string framework, IntPtr bufferModel_mat_nativeObj, IntPtr bufferConfig_mat_nativeObj, double input_size_width, double input_size_height);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void objdetect_FaceDetectorYN_delete(IntPtr nativeObj);

    }
}
