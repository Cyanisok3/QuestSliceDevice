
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
    // C++: class CharucoParameters

    public class CharucoParameters : DisposableOpenCVObject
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
                        objdetect_CharucoParameters_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal CharucoParameters(IntPtr addr) : base(addr)
        {

        }

        public IntPtr getNativeObjAddr()
        {
            return _nativeObj;
        }

        // internal usage only
        public static CharucoParameters __fromPtr__(IntPtr addr)
        {
            return new CharucoParameters(addr);
        }

        //
        // C++:   cv::aruco::CharucoParameters::CharucoParameters()
        //

        public CharucoParameters()
        {

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(objdetect_CharucoParameters_CharucoParameters_10());

        }

        //
        // C++: Mat CharucoParameters::cameraMatrix
        //

        public Mat get_cameraMatrix()
        {
            ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(objdetect_CharucoParameters_get_1cameraMatrix_10(_nativeObj)));

        }

        //
        // C++: void CharucoParameters::cameraMatrix
        //

        public void set_cameraMatrix(Mat cameraMatrix)
        {
            ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();

            objdetect_CharucoParameters_set_1cameraMatrix_10(_nativeObj, cameraMatrix._nativeObj);

        }

        //
        // C++: Mat CharucoParameters::distCoeffs
        //

        public Mat get_distCoeffs()
        {
            ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(objdetect_CharucoParameters_get_1distCoeffs_10(_nativeObj)));

        }

        //
        // C++: void CharucoParameters::distCoeffs
        //

        public void set_distCoeffs(Mat distCoeffs)
        {
            ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();

            objdetect_CharucoParameters_set_1distCoeffs_10(_nativeObj, distCoeffs._nativeObj);

        }

        //
        // C++: int CharucoParameters::minMarkers
        //

        public int get_minMarkers()
        {
            ThrowIfDisposed();

            return objdetect_CharucoParameters_get_1minMarkers_10(_nativeObj);

        }

        //
        // C++: void CharucoParameters::minMarkers
        //

        public void set_minMarkers(int minMarkers)
        {
            ThrowIfDisposed();

            objdetect_CharucoParameters_set_1minMarkers_10(_nativeObj, minMarkers);

        }

        //
        // C++: bool CharucoParameters::tryRefineMarkers
        //

        public bool get_tryRefineMarkers()
        {
            ThrowIfDisposed();

            return objdetect_CharucoParameters_get_1tryRefineMarkers_10(_nativeObj);

        }

        //
        // C++: void CharucoParameters::tryRefineMarkers
        //

        public void set_tryRefineMarkers(bool tryRefineMarkers)
        {
            ThrowIfDisposed();

            objdetect_CharucoParameters_set_1tryRefineMarkers_10(_nativeObj, tryRefineMarkers);

        }

        //
        // C++: bool CharucoParameters::checkMarkers
        //

        public bool get_checkMarkers()
        {
            ThrowIfDisposed();

            return objdetect_CharucoParameters_get_1checkMarkers_10(_nativeObj);

        }

        //
        // C++: void CharucoParameters::checkMarkers
        //

        public void set_checkMarkers(bool checkMarkers)
        {
            ThrowIfDisposed();

            objdetect_CharucoParameters_set_1checkMarkers_10(_nativeObj, checkMarkers);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:   cv::aruco::CharucoParameters::CharucoParameters()
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_CharucoParameters_CharucoParameters_10();

        // C++: Mat CharucoParameters::cameraMatrix
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_CharucoParameters_get_1cameraMatrix_10(IntPtr nativeObj);

        // C++: void CharucoParameters::cameraMatrix
        [DllImport(LIBNAME)]
        private static extern void objdetect_CharucoParameters_set_1cameraMatrix_10(IntPtr nativeObj, IntPtr cameraMatrix_nativeObj);

        // C++: Mat CharucoParameters::distCoeffs
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_CharucoParameters_get_1distCoeffs_10(IntPtr nativeObj);

        // C++: void CharucoParameters::distCoeffs
        [DllImport(LIBNAME)]
        private static extern void objdetect_CharucoParameters_set_1distCoeffs_10(IntPtr nativeObj, IntPtr distCoeffs_nativeObj);

        // C++: int CharucoParameters::minMarkers
        [DllImport(LIBNAME)]
        private static extern int objdetect_CharucoParameters_get_1minMarkers_10(IntPtr nativeObj);

        // C++: void CharucoParameters::minMarkers
        [DllImport(LIBNAME)]
        private static extern void objdetect_CharucoParameters_set_1minMarkers_10(IntPtr nativeObj, int minMarkers);

        // C++: bool CharucoParameters::tryRefineMarkers
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool objdetect_CharucoParameters_get_1tryRefineMarkers_10(IntPtr nativeObj);

        // C++: void CharucoParameters::tryRefineMarkers
        [DllImport(LIBNAME)]
        private static extern void objdetect_CharucoParameters_set_1tryRefineMarkers_10(IntPtr nativeObj, [MarshalAs(UnmanagedType.U1)] bool tryRefineMarkers);

        // C++: bool CharucoParameters::checkMarkers
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool objdetect_CharucoParameters_get_1checkMarkers_10(IntPtr nativeObj);

        // C++: void CharucoParameters::checkMarkers
        [DllImport(LIBNAME)]
        private static extern void objdetect_CharucoParameters_set_1checkMarkers_10(IntPtr nativeObj, [MarshalAs(UnmanagedType.U1)] bool checkMarkers);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void objdetect_CharucoParameters_delete(IntPtr nativeObj);

    }
}
