
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.CoreModule
{
    // C++: class ReduceParams
    /// <summary>
    ///  The reduction that the n-dimensional #reduce performs.
    /// </summary>
    /// <remarks>
    ///  Everything the call needs besides the input and the output arrays, in one struct, so that further
    ///  options can be added without changing the signature.
    ///  
    ///  @sa reduce
    /// </remarks>
    public class ReduceParams : DisposableOpenCVObject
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
                        core_ReduceParams_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal ReduceParams(IntPtr addr) : base(addr)
        {

        }

        public IntPtr getNativeObjAddr()
        {
            return _nativeObj;
        }

        // internal usage only
        public static ReduceParams __fromPtr__(IntPtr addr)
        {
            return new ReduceParams(addr);
        }

        //
        // C++:   cv::ReduceParams::ReduceParams(int rtype = REDUCE_SUM, vector_int axes = std::vector<int>(), bool keepdims = true, int dtype = -1)
        //

        public ReduceParams(int rtype, MatOfInt axes, bool keepdims, int dtype)
        {
            axes?.ThrowIfDisposed();
            Mat axes_mat = axes;
            _nativeObj = DisposableObject.ThrowIfNullIntPtr(core_ReduceParams_ReduceParams_10(rtype, axes_mat._nativeObj, keepdims, dtype));

        }

        public ReduceParams(int rtype, MatOfInt axes, bool keepdims)
        {
            axes?.ThrowIfDisposed();
            Mat axes_mat = axes;
            _nativeObj = DisposableObject.ThrowIfNullIntPtr(core_ReduceParams_ReduceParams_11(rtype, axes_mat._nativeObj, keepdims));

        }

        public ReduceParams(int rtype, MatOfInt axes)
        {
            axes?.ThrowIfDisposed();
            Mat axes_mat = axes;
            _nativeObj = DisposableObject.ThrowIfNullIntPtr(core_ReduceParams_ReduceParams_12(rtype, axes_mat._nativeObj));

        }

        public ReduceParams(int rtype)
        {

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(core_ReduceParams_ReduceParams_13(rtype));

        }

        public ReduceParams()
        {

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(core_ReduceParams_ReduceParams_14());

        }

        //
        // C++: int ReduceParams::rtype
        //

        public int get_rtype()
        {
            ThrowIfDisposed();

            return core_ReduceParams_get_1rtype_10(_nativeObj);

        }

        //
        // C++: void ReduceParams::rtype
        //

        public void set_rtype(int rtype)
        {
            ThrowIfDisposed();

            core_ReduceParams_set_1rtype_10(_nativeObj, rtype);

        }

        //
        // C++: vector_int ReduceParams::axes
        //

        public MatOfInt get_axes()
        {
            ThrowIfDisposed();

            return MatOfInt.fromNativeAddr(DisposableObject.ThrowIfNullIntPtr(core_ReduceParams_get_1axes_10(_nativeObj)));

        }

        //
        // C++: void ReduceParams::axes
        //

        public void set_axes(MatOfInt axes)
        {
            ThrowIfDisposed();
            axes?.ThrowIfDisposed();
            Mat axes_mat = axes;
            core_ReduceParams_set_1axes_10(_nativeObj, axes_mat._nativeObj);

        }

        //
        // C++: bool ReduceParams::keepdims
        //

        public bool get_keepdims()
        {
            ThrowIfDisposed();

            return core_ReduceParams_get_1keepdims_10(_nativeObj);

        }

        //
        // C++: void ReduceParams::keepdims
        //

        public void set_keepdims(bool keepdims)
        {
            ThrowIfDisposed();

            core_ReduceParams_set_1keepdims_10(_nativeObj, keepdims);

        }

        //
        // C++: int ReduceParams::dtype
        //

        public int get_dtype()
        {
            ThrowIfDisposed();

            return core_ReduceParams_get_1dtype_10(_nativeObj);

        }

        //
        // C++: void ReduceParams::dtype
        //

        public void set_dtype(int dtype)
        {
            ThrowIfDisposed();

            core_ReduceParams_set_1dtype_10(_nativeObj, dtype);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:   cv::ReduceParams::ReduceParams(int rtype = REDUCE_SUM, vector_int axes = std::vector<int>(), bool keepdims = true, int dtype = -1)
        [DllImport(LIBNAME)]
        private static extern IntPtr core_ReduceParams_ReduceParams_10(int rtype, IntPtr axes_mat_nativeObj, [MarshalAs(UnmanagedType.U1)] bool keepdims, int dtype);
        [DllImport(LIBNAME)]
        private static extern IntPtr core_ReduceParams_ReduceParams_11(int rtype, IntPtr axes_mat_nativeObj, [MarshalAs(UnmanagedType.U1)] bool keepdims);
        [DllImport(LIBNAME)]
        private static extern IntPtr core_ReduceParams_ReduceParams_12(int rtype, IntPtr axes_mat_nativeObj);
        [DllImport(LIBNAME)]
        private static extern IntPtr core_ReduceParams_ReduceParams_13(int rtype);
        [DllImport(LIBNAME)]
        private static extern IntPtr core_ReduceParams_ReduceParams_14();

        // C++: int ReduceParams::rtype
        [DllImport(LIBNAME)]
        private static extern int core_ReduceParams_get_1rtype_10(IntPtr nativeObj);

        // C++: void ReduceParams::rtype
        [DllImport(LIBNAME)]
        private static extern void core_ReduceParams_set_1rtype_10(IntPtr nativeObj, int rtype);

        // C++: vector_int ReduceParams::axes
        [DllImport(LIBNAME)]
        private static extern IntPtr core_ReduceParams_get_1axes_10(IntPtr nativeObj);

        // C++: void ReduceParams::axes
        [DllImport(LIBNAME)]
        private static extern void core_ReduceParams_set_1axes_10(IntPtr nativeObj, IntPtr axes_mat_nativeObj);

        // C++: bool ReduceParams::keepdims
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool core_ReduceParams_get_1keepdims_10(IntPtr nativeObj);

        // C++: void ReduceParams::keepdims
        [DllImport(LIBNAME)]
        private static extern void core_ReduceParams_set_1keepdims_10(IntPtr nativeObj, [MarshalAs(UnmanagedType.U1)] bool keepdims);

        // C++: int ReduceParams::dtype
        [DllImport(LIBNAME)]
        private static extern int core_ReduceParams_get_1dtype_10(IntPtr nativeObj);

        // C++: void ReduceParams::dtype
        [DllImport(LIBNAME)]
        private static extern void core_ReduceParams_set_1dtype_10(IntPtr nativeObj, int dtype);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void core_ReduceParams_delete(IntPtr nativeObj);

    }
}
