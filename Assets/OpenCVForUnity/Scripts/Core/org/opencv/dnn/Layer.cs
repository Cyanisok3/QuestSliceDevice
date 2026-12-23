#if !UNITY_WSA_10_0

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.DnnModule
{

    // C++: class Layer
    /// <summary>
    ///  This interface class allows to build new Layers - are building blocks of networks.
    /// </summary>
    /// <remarks>
    ///         A %Layer is the *executable*, backend-specific counterpart of a LayerInfo node: it
    ///         implements forward() (and finalize()) for a particular backend/target. In the new graph
    ///         engine a %Layer is created from a LayerInfo by the executor factory; shape/type inference
    ///         stays on the LayerInfo node.
    ///        
    ///         Each class, derived from Layer, must implement forward() method to compute outputs.
    ///         Also before using the new layer into networks you must register your layer by using one of @ref dnnLayerFactory "LayerFactory" macros.
    /// </remarks>
    public class Layer : LayerInfo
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
                        dnn_Layer_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal Layer(IntPtr addr) : base(addr)
        {

        }

        // internal usage only
        public static new Layer __fromPtr__(IntPtr addr)
        {
            return new Layer(addr);
        }

        //
        // C++:  void cv::dnn::Layer::finalize(vector_Mat inputs, vector_Mat& outputs)
        //

        /// <summary>
        ///  Computes and sets internal parameters according to inputs, outputs and blobs.
        /// </summary>
        /// <param name="inputs">
        /// vector of already allocated input blobs
        /// </param>
        /// <param name="outputs">
        /// vector of already allocated output blobs
        /// </param>
        /// <remarks>
        ///             This method is called after network has allocated all memory for input and output blobs
        ///             and before inferencing.
        /// </remarks>
        public void finalize(List<Mat> inputs, List<Mat> outputs)
        {
            ThrowIfDisposed();
            using Mat inputs_mat = Converters.vector_Mat_to_Mat(inputs);
            using Mat outputs_mat = new Mat();
            dnn_Layer_finalize_10(_nativeObj, inputs_mat._nativeObj, outputs_mat._nativeObj);
            Converters.Mat_to_vector_Mat(outputs_mat, outputs);

        }

        //
        // C++:  void cv::dnn::Layer::run(vector_Mat inputs, vector_Mat& outputs, vector_Mat& internals)
        //

        /// <summary>
        ///  Allocates layer and computes output.
        ///              @deprecated This method will be removed in the future release.
        /// </summary>
        [Obsolete("This method is deprecated.")]
        public void run(List<Mat> inputs, List<Mat> outputs, List<Mat> internals)
        {
            ThrowIfDisposed();
            using Mat inputs_mat = Converters.vector_Mat_to_Mat(inputs);
            using Mat outputs_mat = new Mat();
            using Mat internals_mat = Converters.vector_Mat_to_Mat(internals);
            dnn_Layer_run_10(_nativeObj, inputs_mat._nativeObj, outputs_mat._nativeObj, internals_mat._nativeObj);
            Converters.Mat_to_vector_Mat(outputs_mat, outputs);
            Converters.Mat_to_vector_Mat(internals_mat, internals);

        }

        //
        // C++: int Layer::preferableTarget
        //

        public int get_preferableTarget()
        {
            ThrowIfDisposed();

            return dnn_Layer_get_1preferableTarget_10(_nativeObj);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:  void cv::dnn::Layer::finalize(vector_Mat inputs, vector_Mat& outputs)
        [DllImport(LIBNAME)]
        private static extern void dnn_Layer_finalize_10(IntPtr nativeObj, IntPtr inputs_mat_nativeObj, IntPtr outputs_mat_nativeObj);

        // C++:  void cv::dnn::Layer::run(vector_Mat inputs, vector_Mat& outputs, vector_Mat& internals)
        [DllImport(LIBNAME)]
        private static extern void dnn_Layer_run_10(IntPtr nativeObj, IntPtr inputs_mat_nativeObj, IntPtr outputs_mat_nativeObj, IntPtr internals_mat_nativeObj);

        // C++: int Layer::preferableTarget
        [DllImport(LIBNAME)]
        private static extern int dnn_Layer_get_1preferableTarget_10(IntPtr nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void dnn_Layer_delete(IntPtr nativeObj);

    }
}

#endif
