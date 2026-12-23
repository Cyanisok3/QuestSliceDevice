
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.PtcloudModule
{
    // C++: class TriangleRasterizeSettings
    /// <summary>
    ///  Structure to keep settings for rasterization
    /// </summary>
    public class TriangleRasterizeSettings : DisposableOpenCVObject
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
                        ptcloud_TriangleRasterizeSettings_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal TriangleRasterizeSettings(IntPtr addr) : base(addr)
        {

        }

        public IntPtr getNativeObjAddr()
        {
            return _nativeObj;
        }

        // internal usage only
        public static TriangleRasterizeSettings __fromPtr__(IntPtr addr)
        {
            return new TriangleRasterizeSettings(addr);
        }

        //
        // C++:  TriangleRasterizeSettings cv::TriangleRasterizeSettings::setShadingType(TriangleShadingType st)
        //

        public TriangleRasterizeSettings setShadingType(int st)
        {
            ThrowIfDisposed();

            return new TriangleRasterizeSettings(DisposableObject.ThrowIfNullIntPtr(ptcloud_TriangleRasterizeSettings_setShadingType_10(_nativeObj, st)));

        }

        //
        // C++:  TriangleRasterizeSettings cv::TriangleRasterizeSettings::setCullingMode(TriangleCullingMode cm)
        //

        public TriangleRasterizeSettings setCullingMode(int cm)
        {
            ThrowIfDisposed();

            return new TriangleRasterizeSettings(DisposableObject.ThrowIfNullIntPtr(ptcloud_TriangleRasterizeSettings_setCullingMode_10(_nativeObj, cm)));

        }

        //
        // C++:  TriangleRasterizeSettings cv::TriangleRasterizeSettings::setGlCompatibleMode(TriangleGlCompatibleMode gm)
        //

        public TriangleRasterizeSettings setGlCompatibleMode(int gm)
        {
            ThrowIfDisposed();

            return new TriangleRasterizeSettings(DisposableObject.ThrowIfNullIntPtr(ptcloud_TriangleRasterizeSettings_setGlCompatibleMode_10(_nativeObj, gm)));

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:  TriangleRasterizeSettings cv::TriangleRasterizeSettings::setShadingType(TriangleShadingType st)
        [DllImport(LIBNAME)]
        private static extern IntPtr ptcloud_TriangleRasterizeSettings_setShadingType_10(IntPtr nativeObj, int st);

        // C++:  TriangleRasterizeSettings cv::TriangleRasterizeSettings::setCullingMode(TriangleCullingMode cm)
        [DllImport(LIBNAME)]
        private static extern IntPtr ptcloud_TriangleRasterizeSettings_setCullingMode_10(IntPtr nativeObj, int cm);

        // C++:  TriangleRasterizeSettings cv::TriangleRasterizeSettings::setGlCompatibleMode(TriangleGlCompatibleMode gm)
        [DllImport(LIBNAME)]
        private static extern IntPtr ptcloud_TriangleRasterizeSettings_setGlCompatibleMode_10(IntPtr nativeObj, int gm);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void ptcloud_TriangleRasterizeSettings_delete(IntPtr nativeObj);

    }
}
