
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.ImgprocModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.GeometryModule
{
    // C++: class MSTEdge
    /// <summary>
    ///  Represents an edge in a graph for Minimum Spanning Tree (MST) computation.
    /// </summary>
    /// <remarks>
    ///     Each edge connects two nodes (source and target) and has an associated weight.
    /// </remarks>
    public class MSTEdge : DisposableOpenCVObject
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
                        geometry_MSTEdge_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal MSTEdge(IntPtr addr) : base(addr)
        {

        }

        public IntPtr getNativeObjAddr()
        {
            return _nativeObj;
        }

        // internal usage only
        public static MSTEdge __fromPtr__(IntPtr addr)
        {
            return new MSTEdge(addr);
        }

        //
        // C++: int MSTEdge::source
        //

        public int get_source()
        {
            ThrowIfDisposed();

            return geometry_MSTEdge_get_1source_10(_nativeObj);

        }

        //
        // C++: void MSTEdge::source
        //

        public void set_source(int source)
        {
            ThrowIfDisposed();

            geometry_MSTEdge_set_1source_10(_nativeObj, source);

        }

        //
        // C++: int MSTEdge::target
        //

        public int get_target()
        {
            ThrowIfDisposed();

            return geometry_MSTEdge_get_1target_10(_nativeObj);

        }

        //
        // C++: void MSTEdge::target
        //

        public void set_target(int target)
        {
            ThrowIfDisposed();

            geometry_MSTEdge_set_1target_10(_nativeObj, target);

        }

        //
        // C++: double MSTEdge::weight
        //

        public double get_weight()
        {
            ThrowIfDisposed();

            return geometry_MSTEdge_get_1weight_10(_nativeObj);

        }

        //
        // C++: void MSTEdge::weight
        //

        public void set_weight(double weight)
        {
            ThrowIfDisposed();

            geometry_MSTEdge_set_1weight_10(_nativeObj, weight);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++: int MSTEdge::source
        [DllImport(LIBNAME)]
        private static extern int geometry_MSTEdge_get_1source_10(IntPtr nativeObj);

        // C++: void MSTEdge::source
        [DllImport(LIBNAME)]
        private static extern void geometry_MSTEdge_set_1source_10(IntPtr nativeObj, int source);

        // C++: int MSTEdge::target
        [DllImport(LIBNAME)]
        private static extern int geometry_MSTEdge_get_1target_10(IntPtr nativeObj);

        // C++: void MSTEdge::target
        [DllImport(LIBNAME)]
        private static extern void geometry_MSTEdge_set_1target_10(IntPtr nativeObj, int target);

        // C++: double MSTEdge::weight
        [DllImport(LIBNAME)]
        private static extern double geometry_MSTEdge_get_1weight_10(IntPtr nativeObj);

        // C++: void MSTEdge::weight
        [DllImport(LIBNAME)]
        private static extern void geometry_MSTEdge_set_1weight_10(IntPtr nativeObj, double weight);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void geometry_MSTEdge_delete(IntPtr nativeObj);

    }
}
