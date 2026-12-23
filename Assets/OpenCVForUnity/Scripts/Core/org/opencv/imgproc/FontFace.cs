
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;
using Range = OpenCVForUnity.CoreModule.Range;

namespace OpenCVForUnity.ImgprocModule
{
    // C++: class FontFace
    /// <summary>
    ///  Wrapper on top of a truetype/opentype/etc font, i.e. Freetype's FT_Face.
    /// </summary>
    /// <remarks>
    ///  The class is used to store the loaded fonts;
    ///  the font can then be passed to the functions
    ///  putText and getTextSize.
    /// </remarks>
    public class FontFace : DisposableOpenCVObject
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
                        imgproc_FontFace_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal FontFace(IntPtr addr) : base(addr)
        {

        }

        public IntPtr getNativeObjAddr()
        {
            return _nativeObj;
        }

        // internal usage only
        public static FontFace __fromPtr__(IntPtr addr)
        {
            return new FontFace(addr);
        }

        //
        // C++:   cv::FontFace::FontFace()
        //

        /// <summary>
        ///  loads default font
        /// </summary>
        public FontFace()
        {

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(imgproc_FontFace_FontFace_10());

        }

        //
        // C++:   cv::FontFace::FontFace(String fontPathOrName)
        //

        /// <summary>
        ///  loads font at the specified path or with specified name.
        /// </summary>
        /// <param name="fontPathOrName">
        /// either path to a custom font file (.ttf/.otf, optionally gzip-compressed)
        ///            or the name of one of the built-in font slots:
        ///            - "sans": the default font (Rubik, always compiled in);
        ///            - "italic": Rubik Italic, compiled in only if OpenCV was built with WITH_ITALICFONT=ON;
        ///              otherwise it can be provided with setBuiltinFont(), and if it is not available,
        ///              "italic" silently resolves to "sans";
        ///            - "uni": WenQuanYi Micro Hei (CJK), compiled in only with WITH_UNIFONT=ON; otherwise
        ///              provide it with setBuiltinFont(), or loading fails.
        ///            The built-in slots also serve as the fallback chain: characters missing from the
        ///            user's font are taken from "sans", then "italic", then "uni".
        ///            Empty fontPathOrName means the default embedded font ("sans").
        /// </param>
        public FontFace(string fontPathOrName)
        {

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(imgproc_FontFace_FontFace_11(fontPathOrName));

        }

        //
        // C++:  bool cv::FontFace::set(String fontPathOrName)
        //

        /// <summary>
        ///  loads new font face
        /// </summary>
        public bool set(string fontPathOrName)
        {
            ThrowIfDisposed();

            return imgproc_FontFace_set_10(_nativeObj, fontPathOrName);

        }

        //
        // C++:  String cv::FontFace::getName()
        //

        public string getName()
        {
            ThrowIfDisposed();

            IntPtr strPtr = DisposableObject.ThrowIfNullIntPtr(DisposableObject.ThrowIfNullIntPtr(imgproc_FontFace_getName_10(_nativeObj)));
            string retVal = Marshal.PtrToStringAnsi(strPtr);
            InternalUtils.FreeStringCopy(strPtr);

            return retVal;
        }

        //
        // C++:  bool cv::FontFace::setInstance(vector_int _params)
        //

        /// <summary>
        ///  sets the current variable font instance.
        /// </summary>
        /// <param name="params">
        /// The list of pairs key1, value1, key2, value2, ..., e.g.
        ///               `myfont.setInstance({CV_FOURCC('w','g','h','t'), 400<<16, CV_FOURCC('s','l','n','t'), -(15<<16)});`
        ///          Note that the parameter values are specified in 16.16 fixed-point format, that is, integer values
        ///          need to be shifted by 16 (or multiplied by 65536).
        /// </param>
        public bool setInstance(MatOfInt _params)
        {
            ThrowIfDisposed();
            _params?.ThrowIfDisposed();
            Mat _params_mat = _params;
            return imgproc_FontFace_setInstance_10(_nativeObj, _params_mat._nativeObj);

        }

        //
        // C++:  bool cv::FontFace::getInstance(vector_int& _params)
        //

        public bool getInstance(MatOfInt _params)
        {
            ThrowIfDisposed();
            _params?.ThrowIfDisposed();
            Mat _params_mat = _params;
            return imgproc_FontFace_getInstance_10(_nativeObj, _params_mat._nativeObj);

        }

        //
        // C++: static bool cv::FontFace::setBuiltinFont(String fontName, String fontPath)
        //

        /// <summary>
        ///  Provides or replaces one of the built-in font slots with an external font file.
        /// </summary>
        /// <param name="fontName">
        /// the slot: "sans", "italic" or "uni".
        /// </param>
        /// <param name="fontPath">
        /// path to a .ttf/.otf font (optionally gzip-compressed, e.g. `.ttf.gz`).
        ///            An empty path restores the compiled-in font of that slot (if any), otherwise the slot
        ///            becomes empty.
        /// </param>
        /// <returns>
        ///  false if the slot name is unknown or the font file cannot be loaded (the
        ///            registry is left unchanged).
        /// </returns>
        /// <remarks>
        ///          This is the way to get CJK text or a true italic when OpenCV is built without
        ///          WITH_UNIFONT / WITH_ITALICFONT (the defaults), e.g.
        ///          `cv::FontFace::setBuiltinFont("uni", "/usr/share/fonts/NotoSansCJK-Regular.ttc")`.
        ///          The registered font participates in the automatic fallback chain like the compiled-in
        ///          one would. The change is global (all threads) and applies to FontFace objects created
        ///          afterwards; existing FontFace objects keep the font they were created with.
        /// </remarks>
        public static bool setBuiltinFont(string fontName, string fontPath)
        {

            return imgproc_FontFace_setBuiltinFont_10(fontName, fontPath);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:   cv::FontFace::FontFace()
        [DllImport(LIBNAME)]
        private static extern IntPtr imgproc_FontFace_FontFace_10();

        // C++:   cv::FontFace::FontFace(String fontPathOrName)
        [DllImport(LIBNAME)]
        private static extern IntPtr imgproc_FontFace_FontFace_11(string fontPathOrName);

        // C++:  bool cv::FontFace::set(String fontPathOrName)
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool imgproc_FontFace_set_10(IntPtr nativeObj, string fontPathOrName);

        // C++:  String cv::FontFace::getName()
        [DllImport(LIBNAME)]
        private static extern IntPtr imgproc_FontFace_getName_10(IntPtr nativeObj);

        // C++:  bool cv::FontFace::setInstance(vector_int _params)
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool imgproc_FontFace_setInstance_10(IntPtr nativeObj, IntPtr _params_mat_nativeObj);

        // C++:  bool cv::FontFace::getInstance(vector_int& _params)
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool imgproc_FontFace_getInstance_10(IntPtr nativeObj, IntPtr _params_mat_nativeObj);

        // C++: static bool cv::FontFace::setBuiltinFont(String fontName, String fontPath)
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool imgproc_FontFace_setBuiltinFont_10(string fontName, string fontPath);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void imgproc_FontFace_delete(IntPtr nativeObj);

    }
}
