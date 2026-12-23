#if !UNITY_WSA_10_0

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.DnnModule
{
    // C++: class LayerInfo
    /// <summary>
    ///  Backend-independent description of a graph operation (node).
    /// </summary>
    /// <remarks>
    ///         %LayerInfo carries everything needed to reason about an operation *without* executing it:
    ///         its parameters (#blobs and type-specific fields of derived classes), graph wiring
    ///         (#inputs / #outputs as Arg indices) and shape/type/layout inference. The new DNN graph
    ///         engine stores a topologically sorted sequence of %LayerInfo nodes (see Graph::prog());
    ///         executable, backend-specific instances (Layer subclasses) are constructed from an
    ///         %LayerInfo during Net::finalizeNet().
    ///        
    ///         Each operation type registers a `static Ptr<LayerInfo> create(const LayerParams&)` factory
    ///         via @ref CV_DNN_REGISTER_OP_CLASS.
    /// </remarks>
    public class LayerInfo : DisposableOpenCVObject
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
                        dnn_LayerInfo_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal LayerInfo(IntPtr addr) : base(addr)
        {

        }

        public IntPtr getNativeObjAddr()
        {
            return _nativeObj;
        }

        // internal usage only
        public static LayerInfo __fromPtr__(IntPtr addr)
        {
            return new LayerInfo(addr);
        }

        //
        // C++:  int cv::dnn::LayerInfo::outputNameToIndex(String outputName)
        //

        public int outputNameToIndex(string outputName)
        {
            ThrowIfDisposed();

            return dnn_LayerInfo_outputNameToIndex_10(_nativeObj, outputName);

        }

        //
        // C++: vector_Mat LayerInfo::blobs
        //

        public List<Mat> get_blobs()
        {
            ThrowIfDisposed();
            List<Mat> retVal = new List<Mat>();
            Mat retValMat = new Mat(DisposableObject.ThrowIfNullIntPtr(dnn_LayerInfo_get_1blobs_10(_nativeObj)));
            Converters.Mat_to_vector_Mat(retValMat, retVal);
            return retVal;
        }

        //
        // C++: void LayerInfo::blobs
        //

        public void set_blobs(List<Mat> blobs)
        {
            ThrowIfDisposed();
            using Mat blobs_mat = Converters.vector_Mat_to_Mat(blobs);
            dnn_LayerInfo_set_1blobs_10(_nativeObj, blobs_mat._nativeObj);

        }

        //
        // C++: String LayerInfo::name
        //

        public string get_name()
        {
            ThrowIfDisposed();

            IntPtr strPtr = DisposableObject.ThrowIfNullIntPtr(DisposableObject.ThrowIfNullIntPtr(dnn_LayerInfo_get_1name_10(_nativeObj)));
            string retVal = Marshal.PtrToStringAnsi(strPtr);
            InternalUtils.FreeStringCopy(strPtr);

            return retVal;
        }

        //
        // C++: String LayerInfo::type
        //

        public string get_type()
        {
            ThrowIfDisposed();

            IntPtr strPtr = DisposableObject.ThrowIfNullIntPtr(DisposableObject.ThrowIfNullIntPtr(dnn_LayerInfo_get_1type_10(_nativeObj)));
            string retVal = Marshal.PtrToStringAnsi(strPtr);
            InternalUtils.FreeStringCopy(strPtr);

            return retVal;
        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:  int cv::dnn::LayerInfo::outputNameToIndex(String outputName)
        [DllImport(LIBNAME)]
        private static extern int dnn_LayerInfo_outputNameToIndex_10(IntPtr nativeObj, string outputName);

        // C++: vector_Mat LayerInfo::blobs
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_LayerInfo_get_1blobs_10(IntPtr nativeObj);

        // C++: void LayerInfo::blobs
        [DllImport(LIBNAME)]
        private static extern void dnn_LayerInfo_set_1blobs_10(IntPtr nativeObj, IntPtr blobs_mat_nativeObj);

        // C++: String LayerInfo::name
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_LayerInfo_get_1name_10(IntPtr nativeObj);

        // C++: String LayerInfo::type
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_LayerInfo_get_1type_10(IntPtr nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void dnn_LayerInfo_delete(IntPtr nativeObj);

    }
}

#endif
