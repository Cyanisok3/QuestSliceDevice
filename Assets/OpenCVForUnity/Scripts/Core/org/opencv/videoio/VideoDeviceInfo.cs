
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.VideoioModule
{
    // C++: class VideoDeviceInfo
    /// <summary>
    ///  Camera device reported by a videoio backend
    /// </summary>
    public class VideoDeviceInfo : DisposableOpenCVObject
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
                        videoio_VideoDeviceInfo_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal VideoDeviceInfo(IntPtr addr) : base(addr)
        {

        }

        public IntPtr getNativeObjAddr()
        {
            return _nativeObj;
        }

        // internal usage only
        public static VideoDeviceInfo __fromPtr__(IntPtr addr)
        {
            return new VideoDeviceInfo(addr);
        }

        //
        // C++:   cv::VideoDeviceInfo::VideoDeviceInfo()
        //

        public VideoDeviceInfo()
        {

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(videoio_VideoDeviceInfo_VideoDeviceInfo_10());

        }

        //
        // C++: int VideoDeviceInfo::cam_idx
        //

        public int get_cam_idx()
        {
            ThrowIfDisposed();

            return videoio_VideoDeviceInfo_get_1cam_1idx_10(_nativeObj);

        }

        //
        // C++: void VideoDeviceInfo::cam_idx
        //

        public void set_cam_idx(int cam_idx)
        {
            ThrowIfDisposed();

            videoio_VideoDeviceInfo_set_1cam_1idx_10(_nativeObj, cam_idx);

        }

        //
        // C++: string VideoDeviceInfo::cam_name
        //

        public string get_cam_name()
        {
            ThrowIfDisposed();

            IntPtr strPtr = DisposableObject.ThrowIfNullIntPtr(DisposableObject.ThrowIfNullIntPtr(videoio_VideoDeviceInfo_get_1cam_1name_10(_nativeObj)));
            string retVal = Marshal.PtrToStringAnsi(strPtr);
            InternalUtils.FreeStringCopy(strPtr);

            return retVal;
        }

        //
        // C++: void VideoDeviceInfo::cam_name
        //

        public void set_cam_name(string cam_name)
        {
            ThrowIfDisposed();

            videoio_VideoDeviceInfo_set_1cam_1name_10(_nativeObj, cam_name);

        }

        //
        // C++: VideoCaptureAPIs VideoDeviceInfo::backend
        //

        public int get_backend()
        {
            ThrowIfDisposed();

            return videoio_VideoDeviceInfo_get_1backend_10(_nativeObj);

        }

        //
        // C++: void VideoDeviceInfo::backend
        //

        public void set_backend(int backend)
        {
            ThrowIfDisposed();

            videoio_VideoDeviceInfo_set_1backend_10(_nativeObj, backend);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:   cv::VideoDeviceInfo::VideoDeviceInfo()
        [DllImport(LIBNAME)]
        private static extern IntPtr videoio_VideoDeviceInfo_VideoDeviceInfo_10();

        // C++: int VideoDeviceInfo::cam_idx
        [DllImport(LIBNAME)]
        private static extern int videoio_VideoDeviceInfo_get_1cam_1idx_10(IntPtr nativeObj);

        // C++: void VideoDeviceInfo::cam_idx
        [DllImport(LIBNAME)]
        private static extern void videoio_VideoDeviceInfo_set_1cam_1idx_10(IntPtr nativeObj, int cam_idx);

        // C++: string VideoDeviceInfo::cam_name
        [DllImport(LIBNAME)]
        private static extern IntPtr videoio_VideoDeviceInfo_get_1cam_1name_10(IntPtr nativeObj);

        // C++: void VideoDeviceInfo::cam_name
        [DllImport(LIBNAME)]
        private static extern void videoio_VideoDeviceInfo_set_1cam_1name_10(IntPtr nativeObj, string cam_name);

        // C++: VideoCaptureAPIs VideoDeviceInfo::backend
        [DllImport(LIBNAME)]
        private static extern int videoio_VideoDeviceInfo_get_1backend_10(IntPtr nativeObj);

        // C++: void VideoDeviceInfo::backend
        [DllImport(LIBNAME)]
        private static extern void videoio_VideoDeviceInfo_set_1backend_10(IntPtr nativeObj, int backend);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void videoio_VideoDeviceInfo_delete(IntPtr nativeObj);

    }
}
