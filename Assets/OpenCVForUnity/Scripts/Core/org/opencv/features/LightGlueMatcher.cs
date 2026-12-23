
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.FeaturesModule
{

    // C++: class LightGlueMatcher
    /// <summary>
    ///  LightGlue feature matcher.
    /// </summary>
    /// <remarks>
    ///  LightGlue is an attention-based feature matcher, as described in @cite Lindenberger23 . It takes
    ///  keypoint locations and descriptors from two images and directly predicts match pairs. Unlike
    ///  traditional matchers that compute descriptor distances, LightGlue produces confidence scores
    ///  for each potential match pair.
    ///  
    ///  The matcher extends DescriptorMatcher and supports match() and knnMatch() with k=1.
    ///  Context (keypoints and image sizes) must be provided via setPairInfo() or setImagePairInfo()
    ///  before matching. radiusMatch() is not supported.
    /// </remarks>
    public partial class LightGlueMatcher : DescriptorMatcher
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
                        features_LightGlueMatcher_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal LightGlueMatcher(IntPtr addr) : base(addr)
        {

        }

        // internal usage only
        public static new LightGlueMatcher __fromPtr__(IntPtr addr)
        {
            return new LightGlueMatcher(addr);
        }

        //
        // C++: static Ptr_LightGlueMatcher cv::LightGlueMatcher::create(String modelPath, float scoreThreshold = 0.0f, int backend = 0, int target = 0, int type = LG_ALIKED)
        //

        /// <summary>
        ///  Creates LightGlueMatcher from a model file path.
        /// </summary>
        /// <param name="modelPath">
        /// Path to the ONNX model file.
        /// </param>
        /// <param name="scoreThreshold">
        /// Match confidence threshold.
        /// </param>
        /// <param name="backend">
        /// DNN backend
        /// </param>
        /// <param name="target">
        /// DNN target
        /// </param>
        /// <param name="type">
        /// Model variant: LG_ALIKED (default) or LG_DISK.
        /// </param>
        public static LightGlueMatcher create(string modelPath, float scoreThreshold, int backend, int target, int type)
        {

            return LightGlueMatcher.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_LightGlueMatcher_create_10(modelPath, scoreThreshold, backend, target, type)));

        }

        /// <summary>
        ///  Creates LightGlueMatcher from a model file path.
        /// </summary>
        /// <param name="modelPath">
        /// Path to the ONNX model file.
        /// </param>
        /// <param name="scoreThreshold">
        /// Match confidence threshold.
        /// </param>
        /// <param name="backend">
        /// DNN backend
        /// </param>
        /// <param name="target">
        /// DNN target
        /// </param>
        /// <param name="type">
        /// Model variant: LG_ALIKED (default) or LG_DISK.
        /// </param>
        public static LightGlueMatcher create(string modelPath, float scoreThreshold, int backend, int target)
        {

            return LightGlueMatcher.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_LightGlueMatcher_create_11(modelPath, scoreThreshold, backend, target)));

        }

        /// <summary>
        ///  Creates LightGlueMatcher from a model file path.
        /// </summary>
        /// <param name="modelPath">
        /// Path to the ONNX model file.
        /// </param>
        /// <param name="scoreThreshold">
        /// Match confidence threshold.
        /// </param>
        /// <param name="backend">
        /// DNN backend
        /// </param>
        /// <param name="target">
        /// DNN target
        /// </param>
        /// <param name="type">
        /// Model variant: LG_ALIKED (default) or LG_DISK.
        /// </param>
        public static LightGlueMatcher create(string modelPath, float scoreThreshold, int backend)
        {

            return LightGlueMatcher.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_LightGlueMatcher_create_12(modelPath, scoreThreshold, backend)));

        }

        /// <summary>
        ///  Creates LightGlueMatcher from a model file path.
        /// </summary>
        /// <param name="modelPath">
        /// Path to the ONNX model file.
        /// </param>
        /// <param name="scoreThreshold">
        /// Match confidence threshold.
        /// </param>
        /// <param name="backend">
        /// DNN backend
        /// </param>
        /// <param name="target">
        /// DNN target
        /// </param>
        /// <param name="type">
        /// Model variant: LG_ALIKED (default) or LG_DISK.
        /// </param>
        public static LightGlueMatcher create(string modelPath, float scoreThreshold)
        {

            return LightGlueMatcher.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_LightGlueMatcher_create_13(modelPath, scoreThreshold)));

        }

        /// <summary>
        ///  Creates LightGlueMatcher from a model file path.
        /// </summary>
        /// <param name="modelPath">
        /// Path to the ONNX model file.
        /// </param>
        /// <param name="scoreThreshold">
        /// Match confidence threshold.
        /// </param>
        /// <param name="backend">
        /// DNN backend
        /// </param>
        /// <param name="target">
        /// DNN target
        /// </param>
        /// <param name="type">
        /// Model variant: LG_ALIKED (default) or LG_DISK.
        /// </param>
        public static new LightGlueMatcher create(string modelPath)
        {

            return LightGlueMatcher.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_LightGlueMatcher_create_14(modelPath)));

        }

        //
        // C++: static Ptr_LightGlueMatcher cv::LightGlueMatcher::create(vector_uchar modelData, float scoreThreshold = 0.0f, int backend = 0, int target = 0, int type = LG_ALIKED)
        //

        /// <summary>
        ///  Creates LightGlueMatcher from in-memory model data.
        /// </summary>
        /// <param name="modelData">
        /// Buffer containing the model data.
        /// </param>
        /// <param name="scoreThreshold">
        /// Match confidence threshold.
        /// </param>
        /// <param name="backend">
        /// DNN backend
        /// </param>
        /// <param name="target">
        /// DNN target
        /// </param>
        /// <param name="type">
        /// Model variant: LG_ALIKED (default) or LG_DISK.
        /// </param>
        public static LightGlueMatcher createFromMemory(MatOfByte modelData, float scoreThreshold, int backend, int target, int type)
        {
            modelData?.ThrowIfDisposed();
            Mat modelData_mat = modelData;
            return LightGlueMatcher.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_LightGlueMatcher_createFromMemory_10(modelData_mat._nativeObj, scoreThreshold, backend, target, type)));

        }

        /// <summary>
        ///  Creates LightGlueMatcher from in-memory model data.
        /// </summary>
        /// <param name="modelData">
        /// Buffer containing the model data.
        /// </param>
        /// <param name="scoreThreshold">
        /// Match confidence threshold.
        /// </param>
        /// <param name="backend">
        /// DNN backend
        /// </param>
        /// <param name="target">
        /// DNN target
        /// </param>
        /// <param name="type">
        /// Model variant: LG_ALIKED (default) or LG_DISK.
        /// </param>
        public static LightGlueMatcher createFromMemory(MatOfByte modelData, float scoreThreshold, int backend, int target)
        {
            modelData?.ThrowIfDisposed();
            Mat modelData_mat = modelData;
            return LightGlueMatcher.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_LightGlueMatcher_createFromMemory_11(modelData_mat._nativeObj, scoreThreshold, backend, target)));

        }

        /// <summary>
        ///  Creates LightGlueMatcher from in-memory model data.
        /// </summary>
        /// <param name="modelData">
        /// Buffer containing the model data.
        /// </param>
        /// <param name="scoreThreshold">
        /// Match confidence threshold.
        /// </param>
        /// <param name="backend">
        /// DNN backend
        /// </param>
        /// <param name="target">
        /// DNN target
        /// </param>
        /// <param name="type">
        /// Model variant: LG_ALIKED (default) or LG_DISK.
        /// </param>
        public static LightGlueMatcher createFromMemory(MatOfByte modelData, float scoreThreshold, int backend)
        {
            modelData?.ThrowIfDisposed();
            Mat modelData_mat = modelData;
            return LightGlueMatcher.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_LightGlueMatcher_createFromMemory_12(modelData_mat._nativeObj, scoreThreshold, backend)));

        }

        /// <summary>
        ///  Creates LightGlueMatcher from in-memory model data.
        /// </summary>
        /// <param name="modelData">
        /// Buffer containing the model data.
        /// </param>
        /// <param name="scoreThreshold">
        /// Match confidence threshold.
        /// </param>
        /// <param name="backend">
        /// DNN backend
        /// </param>
        /// <param name="target">
        /// DNN target
        /// </param>
        /// <param name="type">
        /// Model variant: LG_ALIKED (default) or LG_DISK.
        /// </param>
        public static LightGlueMatcher createFromMemory(MatOfByte modelData, float scoreThreshold)
        {
            modelData?.ThrowIfDisposed();
            Mat modelData_mat = modelData;
            return LightGlueMatcher.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_LightGlueMatcher_createFromMemory_13(modelData_mat._nativeObj, scoreThreshold)));

        }

        /// <summary>
        ///  Creates LightGlueMatcher from in-memory model data.
        /// </summary>
        /// <param name="modelData">
        /// Buffer containing the model data.
        /// </param>
        /// <param name="scoreThreshold">
        /// Match confidence threshold.
        /// </param>
        /// <param name="backend">
        /// DNN backend
        /// </param>
        /// <param name="target">
        /// DNN target
        /// </param>
        /// <param name="type">
        /// Model variant: LG_ALIKED (default) or LG_DISK.
        /// </param>
        public static LightGlueMatcher createFromMemory(MatOfByte modelData)
        {
            modelData?.ThrowIfDisposed();
            Mat modelData_mat = modelData;
            return LightGlueMatcher.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_LightGlueMatcher_createFromMemory_14(modelData_mat._nativeObj)));

        }

        //
        // C++:  void cv::LightGlueMatcher::setPairInfo(Mat queryKpts, Mat trainKpts, Size queryImageSize = Size(), Size trainImageSize = Size())
        //

        /// <summary>
        ///  Sets the keypoint and image size context for the next match() call.
        /// </summary>
        /// <remarks>
        ///      This provides the spatial context that LightGlue needs in addition to descriptors.
        ///      Must be called before match()/knnMatch(), or use setImagePairInfo().
        ///      Pixel coordinates are normalized according to the LightGlueType selected at creation, or as
        ///      selected by setKeypointNormalization().
        ///      For keypoints already normalized for that model, leave the corresponding image size empty.
        /// </remarks>
        /// <param name="queryKpts">
        /// Query image keypoints (Nx2 float matrix with x,y coordinates).
        /// </param>
        /// <param name="trainKpts">
        /// Train image keypoints (Nx2 float matrix with x,y coordinates).
        /// </param>
        /// <param name="queryImageSize">
        /// Size of the query image, or Size() for normalized query keypoints.
        /// </param>
        /// <param name="trainImageSize">
        /// Size of the train image, or Size() for normalized train keypoints.
        /// </param>
        public void setPairInfo(Mat queryKpts, Mat trainKpts, Size queryImageSize, Size trainImageSize)
        {
            ThrowIfDisposed();
            queryKpts?.ThrowIfDisposed();
            trainKpts?.ThrowIfDisposed();

            features_LightGlueMatcher_setPairInfo_10(_nativeObj, queryKpts._nativeObj, trainKpts._nativeObj, queryImageSize.width, queryImageSize.height, trainImageSize.width, trainImageSize.height);

        }

        /// <summary>
        ///  Sets the keypoint and image size context for the next match() call.
        /// </summary>
        /// <remarks>
        ///      This provides the spatial context that LightGlue needs in addition to descriptors.
        ///      Must be called before match()/knnMatch(), or use setImagePairInfo().
        ///      Pixel coordinates are normalized according to the LightGlueType selected at creation, or as
        ///      selected by setKeypointNormalization().
        ///      For keypoints already normalized for that model, leave the corresponding image size empty.
        /// </remarks>
        /// <param name="queryKpts">
        /// Query image keypoints (Nx2 float matrix with x,y coordinates).
        /// </param>
        /// <param name="trainKpts">
        /// Train image keypoints (Nx2 float matrix with x,y coordinates).
        /// </param>
        /// <param name="queryImageSize">
        /// Size of the query image, or Size() for normalized query keypoints.
        /// </param>
        /// <param name="trainImageSize">
        /// Size of the train image, or Size() for normalized train keypoints.
        /// </param>
        public void setPairInfo(Mat queryKpts, Mat trainKpts, Size queryImageSize)
        {
            ThrowIfDisposed();
            queryKpts?.ThrowIfDisposed();
            trainKpts?.ThrowIfDisposed();

            features_LightGlueMatcher_setPairInfo_11(_nativeObj, queryKpts._nativeObj, trainKpts._nativeObj, queryImageSize.width, queryImageSize.height);

        }

        /// <summary>
        ///  Sets the keypoint and image size context for the next match() call.
        /// </summary>
        /// <remarks>
        ///      This provides the spatial context that LightGlue needs in addition to descriptors.
        ///      Must be called before match()/knnMatch(), or use setImagePairInfo().
        ///      Pixel coordinates are normalized according to the LightGlueType selected at creation, or as
        ///      selected by setKeypointNormalization().
        ///      For keypoints already normalized for that model, leave the corresponding image size empty.
        /// </remarks>
        /// <param name="queryKpts">
        /// Query image keypoints (Nx2 float matrix with x,y coordinates).
        /// </param>
        /// <param name="trainKpts">
        /// Train image keypoints (Nx2 float matrix with x,y coordinates).
        /// </param>
        /// <param name="queryImageSize">
        /// Size of the query image, or Size() for normalized query keypoints.
        /// </param>
        /// <param name="trainImageSize">
        /// Size of the train image, or Size() for normalized train keypoints.
        /// </param>
        public void setPairInfo(Mat queryKpts, Mat trainKpts)
        {
            ThrowIfDisposed();
            queryKpts?.ThrowIfDisposed();
            trainKpts?.ThrowIfDisposed();

            features_LightGlueMatcher_setPairInfo_12(_nativeObj, queryKpts._nativeObj, trainKpts._nativeObj);

        }

        //
        // C++:  void cv::LightGlueMatcher::clearPairInfo()
        //

        /// <summary>
        ///  Clears stored pair context information.
        /// </summary>
        public void clearPairInfo()
        {
            ThrowIfDisposed();

            features_LightGlueMatcher_clearPairInfo_10(_nativeObj);

        }

        //
        // C++:  void cv::LightGlueMatcher::setKeypointNormalization(int normalization)
        //

        /// <summary>
        ///  Selects how pixel keypoints passed with an image size are normalized.
        /// </summary>
        /// <remarks>
        ///      The default, LG_NORM_MODEL, keeps the per-axis mapping implied by the LightGlueType given at
        ///      creation. LG_NORM_MAX_SIDE applies the mapping of the LightGlue reference implementation, which
        ///      shifts by half the image size and divides both axes by half the longer side. Use it for models
        ///      exported from the reference forward without their own normalization, e.g. XFeat's LighterGlue.
        ///      For square images the two mappings coincide for LG_ALIKED.
        ///  
        ///      The setting does not affect keypoints passed with an empty image size, and it is kept by clone().
        /// </remarks>
        /// <param name="normalization">
        /// One of LightGlueNormalization.
        /// </param>
        public void setKeypointNormalization(int normalization)
        {
            ThrowIfDisposed();

            features_LightGlueMatcher_setKeypointNormalization_10(_nativeObj, normalization);

        }

        //
        // C++:  int cv::LightGlueMatcher::getKeypointNormalization()
        //

        /// <summary>
        ///  Returns the keypoint normalization, one of LightGlueNormalization.
        /// </summary>
        public int getKeypointNormalization()
        {
            ThrowIfDisposed();

            return features_LightGlueMatcher_getKeypointNormalization_10(_nativeObj);

        }

        //
        // C++:  void cv::LightGlueMatcher::setImagePairInfo(vector_KeyPoint queryKpts, vector_KeyPoint trainKpts, Size queryImageSize = Size(), Size trainImageSize = Size())
        //

        /// <summary>
        ///  Convenience overload of setPairInfo() taking keypoints directly.
        ///      Uses the same model-specific normalization and image size convention as setPairInfo().
        /// </summary>
        public override void setImagePairInfo(MatOfKeyPoint queryKpts, MatOfKeyPoint trainKpts, Size queryImageSize, Size trainImageSize)
        {
            ThrowIfDisposed();
            queryKpts?.ThrowIfDisposed();
            trainKpts?.ThrowIfDisposed();
            Mat queryKpts_mat = queryKpts;
            Mat trainKpts_mat = trainKpts;
            features_LightGlueMatcher_setImagePairInfo_10(_nativeObj, queryKpts_mat._nativeObj, trainKpts_mat._nativeObj, queryImageSize.width, queryImageSize.height, trainImageSize.width, trainImageSize.height);

        }

        /// <summary>
        ///  Convenience overload of setPairInfo() taking keypoints directly.
        ///      Uses the same model-specific normalization and image size convention as setPairInfo().
        /// </summary>
        public override void setImagePairInfo(MatOfKeyPoint queryKpts, MatOfKeyPoint trainKpts, Size queryImageSize)
        {
            ThrowIfDisposed();
            queryKpts?.ThrowIfDisposed();
            trainKpts?.ThrowIfDisposed();
            Mat queryKpts_mat = queryKpts;
            Mat trainKpts_mat = trainKpts;
            features_LightGlueMatcher_setImagePairInfo_11(_nativeObj, queryKpts_mat._nativeObj, trainKpts_mat._nativeObj, queryImageSize.width, queryImageSize.height);

        }

        /// <summary>
        ///  Convenience overload of setPairInfo() taking keypoints directly.
        ///      Uses the same model-specific normalization and image size convention as setPairInfo().
        /// </summary>
        public override void setImagePairInfo(MatOfKeyPoint queryKpts, MatOfKeyPoint trainKpts)
        {
            ThrowIfDisposed();
            queryKpts?.ThrowIfDisposed();
            trainKpts?.ThrowIfDisposed();
            Mat queryKpts_mat = queryKpts;
            Mat trainKpts_mat = trainKpts;
            features_LightGlueMatcher_setImagePairInfo_12(_nativeObj, queryKpts_mat._nativeObj, trainKpts_mat._nativeObj);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++: static Ptr_LightGlueMatcher cv::LightGlueMatcher::create(String modelPath, float scoreThreshold = 0.0f, int backend = 0, int target = 0, int type = LG_ALIKED)
        [DllImport(LIBNAME)]
        private static extern IntPtr features_LightGlueMatcher_create_10(string modelPath, float scoreThreshold, int backend, int target, int type);
        [DllImport(LIBNAME)]
        private static extern IntPtr features_LightGlueMatcher_create_11(string modelPath, float scoreThreshold, int backend, int target);
        [DllImport(LIBNAME)]
        private static extern IntPtr features_LightGlueMatcher_create_12(string modelPath, float scoreThreshold, int backend);
        [DllImport(LIBNAME)]
        private static extern IntPtr features_LightGlueMatcher_create_13(string modelPath, float scoreThreshold);
        [DllImport(LIBNAME)]
        private static extern IntPtr features_LightGlueMatcher_create_14(string modelPath);

        // C++: static Ptr_LightGlueMatcher cv::LightGlueMatcher::create(vector_uchar modelData, float scoreThreshold = 0.0f, int backend = 0, int target = 0, int type = LG_ALIKED)
        [DllImport(LIBNAME)]
        private static extern IntPtr features_LightGlueMatcher_createFromMemory_10(IntPtr modelData_mat_nativeObj, float scoreThreshold, int backend, int target, int type);
        [DllImport(LIBNAME)]
        private static extern IntPtr features_LightGlueMatcher_createFromMemory_11(IntPtr modelData_mat_nativeObj, float scoreThreshold, int backend, int target);
        [DllImport(LIBNAME)]
        private static extern IntPtr features_LightGlueMatcher_createFromMemory_12(IntPtr modelData_mat_nativeObj, float scoreThreshold, int backend);
        [DllImport(LIBNAME)]
        private static extern IntPtr features_LightGlueMatcher_createFromMemory_13(IntPtr modelData_mat_nativeObj, float scoreThreshold);
        [DllImport(LIBNAME)]
        private static extern IntPtr features_LightGlueMatcher_createFromMemory_14(IntPtr modelData_mat_nativeObj);

        // C++:  void cv::LightGlueMatcher::setPairInfo(Mat queryKpts, Mat trainKpts, Size queryImageSize = Size(), Size trainImageSize = Size())
        [DllImport(LIBNAME)]
        private static extern void features_LightGlueMatcher_setPairInfo_10(IntPtr nativeObj, IntPtr queryKpts_nativeObj, IntPtr trainKpts_nativeObj, double queryImageSize_width, double queryImageSize_height, double trainImageSize_width, double trainImageSize_height);
        [DllImport(LIBNAME)]
        private static extern void features_LightGlueMatcher_setPairInfo_11(IntPtr nativeObj, IntPtr queryKpts_nativeObj, IntPtr trainKpts_nativeObj, double queryImageSize_width, double queryImageSize_height);
        [DllImport(LIBNAME)]
        private static extern void features_LightGlueMatcher_setPairInfo_12(IntPtr nativeObj, IntPtr queryKpts_nativeObj, IntPtr trainKpts_nativeObj);

        // C++:  void cv::LightGlueMatcher::clearPairInfo()
        [DllImport(LIBNAME)]
        private static extern void features_LightGlueMatcher_clearPairInfo_10(IntPtr nativeObj);

        // C++:  void cv::LightGlueMatcher::setKeypointNormalization(int normalization)
        [DllImport(LIBNAME)]
        private static extern void features_LightGlueMatcher_setKeypointNormalization_10(IntPtr nativeObj, int normalization);

        // C++:  int cv::LightGlueMatcher::getKeypointNormalization()
        [DllImport(LIBNAME)]
        private static extern int features_LightGlueMatcher_getKeypointNormalization_10(IntPtr nativeObj);

        // C++:  void cv::LightGlueMatcher::setImagePairInfo(vector_KeyPoint queryKpts, vector_KeyPoint trainKpts, Size queryImageSize = Size(), Size trainImageSize = Size())
        [DllImport(LIBNAME)]
        private static extern void features_LightGlueMatcher_setImagePairInfo_10(IntPtr nativeObj, IntPtr queryKpts_mat_nativeObj, IntPtr trainKpts_mat_nativeObj, double queryImageSize_width, double queryImageSize_height, double trainImageSize_width, double trainImageSize_height);
        [DllImport(LIBNAME)]
        private static extern void features_LightGlueMatcher_setImagePairInfo_11(IntPtr nativeObj, IntPtr queryKpts_mat_nativeObj, IntPtr trainKpts_mat_nativeObj, double queryImageSize_width, double queryImageSize_height);
        [DllImport(LIBNAME)]
        private static extern void features_LightGlueMatcher_setImagePairInfo_12(IntPtr nativeObj, IntPtr queryKpts_mat_nativeObj, IntPtr trainKpts_mat_nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void features_LightGlueMatcher_delete(IntPtr nativeObj);

    }
}
