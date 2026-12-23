
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.FeaturesModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.Xfeatures2dModule
{

    // C++: class KAZE
    /// <summary>
    ///  Class implementing the KAZE keypoint detector and descriptor extractor, described in @cite ABD12 .
    /// </summary>
    /// <remarks>
    ///  @note AKAZE descriptor can only be used with KAZE or AKAZE keypoints .. [ABD12] KAZE Features. Pablo
    ///  F. Alcantarilla, Adrien Bartoli and Andrew J. Davison. In European Conference on Computer Vision
    ///  (ECCV), Fiorenze, Italy, October 2012.
    /// </remarks>
    public class KAZE : Feature2D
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
                        xfeatures2d_KAZE_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal KAZE(IntPtr addr) : base(addr)
        {

        }

        // internal usage only
        public static new KAZE __fromPtr__(IntPtr addr)
        {
            return new KAZE(addr);
        }

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int DIFF_PM_G1 = 0;

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int DIFF_PM_G2 = 1;

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int DIFF_WEICKERT = 2;

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int DIFF_CHARBONNIER = 3;

        //
        // C++: static Ptr_KAZE cv::xfeatures2d::KAZE::create(bool extended = false, bool upright = false, float threshold = 0.001f, int nOctaves = 4, int nOctaveLayers = 4, int diffusivity = KAZE::DIFF_PM_G2)
        //

        /// <summary>
        ///  The KAZE constructor
        /// </summary>
        /// <param name="extended">
        /// Set to enable extraction of extended (128-byte) descriptor.
        /// </param>
        /// <param name="upright">
        /// Set to enable use of upright descriptors (non rotation-invariant).
        /// </param>
        /// <param name="threshold">
        /// Detector response threshold to accept point
        /// </param>
        /// <param name="nOctaves">
        /// Maximum octave evolution of the image
        /// </param>
        /// <param name="nOctaveLayers">
        /// Default number of sublevels per scale level
        /// </param>
        /// <param name="diffusivity">
        /// Diffusivity type. DIFF_PM_G1, DIFF_PM_G2, DIFF_WEICKERT or
        ///      DIFF_CHARBONNIER
        /// </param>
        public static KAZE create(bool extended, bool upright, float threshold, int nOctaves, int nOctaveLayers, int diffusivity)
        {

            return KAZE.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(xfeatures2d_KAZE_create_10(extended, upright, threshold, nOctaves, nOctaveLayers, diffusivity)));

        }

        /// <summary>
        ///  The KAZE constructor
        /// </summary>
        /// <param name="extended">
        /// Set to enable extraction of extended (128-byte) descriptor.
        /// </param>
        /// <param name="upright">
        /// Set to enable use of upright descriptors (non rotation-invariant).
        /// </param>
        /// <param name="threshold">
        /// Detector response threshold to accept point
        /// </param>
        /// <param name="nOctaves">
        /// Maximum octave evolution of the image
        /// </param>
        /// <param name="nOctaveLayers">
        /// Default number of sublevels per scale level
        /// </param>
        /// <param name="diffusivity">
        /// Diffusivity type. DIFF_PM_G1, DIFF_PM_G2, DIFF_WEICKERT or
        ///      DIFF_CHARBONNIER
        /// </param>
        public static KAZE create(bool extended, bool upright, float threshold, int nOctaves, int nOctaveLayers)
        {

            return KAZE.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(xfeatures2d_KAZE_create_11(extended, upright, threshold, nOctaves, nOctaveLayers)));

        }

        /// <summary>
        ///  The KAZE constructor
        /// </summary>
        /// <param name="extended">
        /// Set to enable extraction of extended (128-byte) descriptor.
        /// </param>
        /// <param name="upright">
        /// Set to enable use of upright descriptors (non rotation-invariant).
        /// </param>
        /// <param name="threshold">
        /// Detector response threshold to accept point
        /// </param>
        /// <param name="nOctaves">
        /// Maximum octave evolution of the image
        /// </param>
        /// <param name="nOctaveLayers">
        /// Default number of sublevels per scale level
        /// </param>
        /// <param name="diffusivity">
        /// Diffusivity type. DIFF_PM_G1, DIFF_PM_G2, DIFF_WEICKERT or
        ///      DIFF_CHARBONNIER
        /// </param>
        public static KAZE create(bool extended, bool upright, float threshold, int nOctaves)
        {

            return KAZE.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(xfeatures2d_KAZE_create_12(extended, upright, threshold, nOctaves)));

        }

        /// <summary>
        ///  The KAZE constructor
        /// </summary>
        /// <param name="extended">
        /// Set to enable extraction of extended (128-byte) descriptor.
        /// </param>
        /// <param name="upright">
        /// Set to enable use of upright descriptors (non rotation-invariant).
        /// </param>
        /// <param name="threshold">
        /// Detector response threshold to accept point
        /// </param>
        /// <param name="nOctaves">
        /// Maximum octave evolution of the image
        /// </param>
        /// <param name="nOctaveLayers">
        /// Default number of sublevels per scale level
        /// </param>
        /// <param name="diffusivity">
        /// Diffusivity type. DIFF_PM_G1, DIFF_PM_G2, DIFF_WEICKERT or
        ///      DIFF_CHARBONNIER
        /// </param>
        public static KAZE create(bool extended, bool upright, float threshold)
        {

            return KAZE.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(xfeatures2d_KAZE_create_13(extended, upright, threshold)));

        }

        /// <summary>
        ///  The KAZE constructor
        /// </summary>
        /// <param name="extended">
        /// Set to enable extraction of extended (128-byte) descriptor.
        /// </param>
        /// <param name="upright">
        /// Set to enable use of upright descriptors (non rotation-invariant).
        /// </param>
        /// <param name="threshold">
        /// Detector response threshold to accept point
        /// </param>
        /// <param name="nOctaves">
        /// Maximum octave evolution of the image
        /// </param>
        /// <param name="nOctaveLayers">
        /// Default number of sublevels per scale level
        /// </param>
        /// <param name="diffusivity">
        /// Diffusivity type. DIFF_PM_G1, DIFF_PM_G2, DIFF_WEICKERT or
        ///      DIFF_CHARBONNIER
        /// </param>
        public static KAZE create(bool extended, bool upright)
        {

            return KAZE.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(xfeatures2d_KAZE_create_14(extended, upright)));

        }

        /// <summary>
        ///  The KAZE constructor
        /// </summary>
        /// <param name="extended">
        /// Set to enable extraction of extended (128-byte) descriptor.
        /// </param>
        /// <param name="upright">
        /// Set to enable use of upright descriptors (non rotation-invariant).
        /// </param>
        /// <param name="threshold">
        /// Detector response threshold to accept point
        /// </param>
        /// <param name="nOctaves">
        /// Maximum octave evolution of the image
        /// </param>
        /// <param name="nOctaveLayers">
        /// Default number of sublevels per scale level
        /// </param>
        /// <param name="diffusivity">
        /// Diffusivity type. DIFF_PM_G1, DIFF_PM_G2, DIFF_WEICKERT or
        ///      DIFF_CHARBONNIER
        /// </param>
        public static KAZE create(bool extended)
        {

            return KAZE.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(xfeatures2d_KAZE_create_15(extended)));

        }

        /// <summary>
        ///  The KAZE constructor
        /// </summary>
        /// <param name="extended">
        /// Set to enable extraction of extended (128-byte) descriptor.
        /// </param>
        /// <param name="upright">
        /// Set to enable use of upright descriptors (non rotation-invariant).
        /// </param>
        /// <param name="threshold">
        /// Detector response threshold to accept point
        /// </param>
        /// <param name="nOctaves">
        /// Maximum octave evolution of the image
        /// </param>
        /// <param name="nOctaveLayers">
        /// Default number of sublevels per scale level
        /// </param>
        /// <param name="diffusivity">
        /// Diffusivity type. DIFF_PM_G1, DIFF_PM_G2, DIFF_WEICKERT or
        ///      DIFF_CHARBONNIER
        /// </param>
        public static KAZE create()
        {

            return KAZE.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(xfeatures2d_KAZE_create_16()));

        }

        //
        // C++:  void cv::xfeatures2d::KAZE::setExtended(bool extended)
        //

        public void setExtended(bool extended)
        {
            ThrowIfDisposed();

            xfeatures2d_KAZE_setExtended_10(_nativeObj, extended);

        }

        //
        // C++:  bool cv::xfeatures2d::KAZE::getExtended()
        //

        public bool getExtended()
        {
            ThrowIfDisposed();

            return xfeatures2d_KAZE_getExtended_10(_nativeObj);

        }

        //
        // C++:  void cv::xfeatures2d::KAZE::setUpright(bool upright)
        //

        public void setUpright(bool upright)
        {
            ThrowIfDisposed();

            xfeatures2d_KAZE_setUpright_10(_nativeObj, upright);

        }

        //
        // C++:  bool cv::xfeatures2d::KAZE::getUpright()
        //

        public bool getUpright()
        {
            ThrowIfDisposed();

            return xfeatures2d_KAZE_getUpright_10(_nativeObj);

        }

        //
        // C++:  void cv::xfeatures2d::KAZE::setThreshold(double threshold)
        //

        public void setThreshold(double threshold)
        {
            ThrowIfDisposed();

            xfeatures2d_KAZE_setThreshold_10(_nativeObj, threshold);

        }

        //
        // C++:  double cv::xfeatures2d::KAZE::getThreshold()
        //

        public double getThreshold()
        {
            ThrowIfDisposed();

            return xfeatures2d_KAZE_getThreshold_10(_nativeObj);

        }

        //
        // C++:  void cv::xfeatures2d::KAZE::setNOctaves(int octaves)
        //

        public void setNOctaves(int octaves)
        {
            ThrowIfDisposed();

            xfeatures2d_KAZE_setNOctaves_10(_nativeObj, octaves);

        }

        //
        // C++:  int cv::xfeatures2d::KAZE::getNOctaves()
        //

        public int getNOctaves()
        {
            ThrowIfDisposed();

            return xfeatures2d_KAZE_getNOctaves_10(_nativeObj);

        }

        //
        // C++:  void cv::xfeatures2d::KAZE::setNOctaveLayers(int octaveLayers)
        //

        public void setNOctaveLayers(int octaveLayers)
        {
            ThrowIfDisposed();

            xfeatures2d_KAZE_setNOctaveLayers_10(_nativeObj, octaveLayers);

        }

        //
        // C++:  int cv::xfeatures2d::KAZE::getNOctaveLayers()
        //

        public int getNOctaveLayers()
        {
            ThrowIfDisposed();

            return xfeatures2d_KAZE_getNOctaveLayers_10(_nativeObj);

        }

        //
        // C++:  void cv::xfeatures2d::KAZE::setDiffusivity(int diff)
        //

        public void setDiffusivity(int diff)
        {
            ThrowIfDisposed();

            xfeatures2d_KAZE_setDiffusivity_10(_nativeObj, diff);

        }

        //
        // C++:  int cv::xfeatures2d::KAZE::getDiffusivity()
        //

        public int getDiffusivity()
        {
            ThrowIfDisposed();

            return xfeatures2d_KAZE_getDiffusivity_10(_nativeObj);

        }

        //
        // C++:  String cv::xfeatures2d::KAZE::getDefaultName()
        //

        public override string getDefaultName()
        {
            ThrowIfDisposed();

            IntPtr strPtr = DisposableObject.ThrowIfNullIntPtr(DisposableObject.ThrowIfNullIntPtr(xfeatures2d_KAZE_getDefaultName_10(_nativeObj)));
            string retVal = Marshal.PtrToStringAnsi(strPtr);
            InternalUtils.FreeStringCopy(strPtr);

            return retVal;
        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++: static Ptr_KAZE cv::xfeatures2d::KAZE::create(bool extended = false, bool upright = false, float threshold = 0.001f, int nOctaves = 4, int nOctaveLayers = 4, int diffusivity = KAZE::DIFF_PM_G2)
        [DllImport(LIBNAME)]
        private static extern IntPtr xfeatures2d_KAZE_create_10([MarshalAs(UnmanagedType.U1)] bool extended, [MarshalAs(UnmanagedType.U1)] bool upright, float threshold, int nOctaves, int nOctaveLayers, int diffusivity);
        [DllImport(LIBNAME)]
        private static extern IntPtr xfeatures2d_KAZE_create_11([MarshalAs(UnmanagedType.U1)] bool extended, [MarshalAs(UnmanagedType.U1)] bool upright, float threshold, int nOctaves, int nOctaveLayers);
        [DllImport(LIBNAME)]
        private static extern IntPtr xfeatures2d_KAZE_create_12([MarshalAs(UnmanagedType.U1)] bool extended, [MarshalAs(UnmanagedType.U1)] bool upright, float threshold, int nOctaves);
        [DllImport(LIBNAME)]
        private static extern IntPtr xfeatures2d_KAZE_create_13([MarshalAs(UnmanagedType.U1)] bool extended, [MarshalAs(UnmanagedType.U1)] bool upright, float threshold);
        [DllImport(LIBNAME)]
        private static extern IntPtr xfeatures2d_KAZE_create_14([MarshalAs(UnmanagedType.U1)] bool extended, [MarshalAs(UnmanagedType.U1)] bool upright);
        [DllImport(LIBNAME)]
        private static extern IntPtr xfeatures2d_KAZE_create_15([MarshalAs(UnmanagedType.U1)] bool extended);
        [DllImport(LIBNAME)]
        private static extern IntPtr xfeatures2d_KAZE_create_16();

        // C++:  void cv::xfeatures2d::KAZE::setExtended(bool extended)
        [DllImport(LIBNAME)]
        private static extern void xfeatures2d_KAZE_setExtended_10(IntPtr nativeObj, [MarshalAs(UnmanagedType.U1)] bool extended);

        // C++:  bool cv::xfeatures2d::KAZE::getExtended()
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool xfeatures2d_KAZE_getExtended_10(IntPtr nativeObj);

        // C++:  void cv::xfeatures2d::KAZE::setUpright(bool upright)
        [DllImport(LIBNAME)]
        private static extern void xfeatures2d_KAZE_setUpright_10(IntPtr nativeObj, [MarshalAs(UnmanagedType.U1)] bool upright);

        // C++:  bool cv::xfeatures2d::KAZE::getUpright()
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool xfeatures2d_KAZE_getUpright_10(IntPtr nativeObj);

        // C++:  void cv::xfeatures2d::KAZE::setThreshold(double threshold)
        [DllImport(LIBNAME)]
        private static extern void xfeatures2d_KAZE_setThreshold_10(IntPtr nativeObj, double threshold);

        // C++:  double cv::xfeatures2d::KAZE::getThreshold()
        [DllImport(LIBNAME)]
        private static extern double xfeatures2d_KAZE_getThreshold_10(IntPtr nativeObj);

        // C++:  void cv::xfeatures2d::KAZE::setNOctaves(int octaves)
        [DllImport(LIBNAME)]
        private static extern void xfeatures2d_KAZE_setNOctaves_10(IntPtr nativeObj, int octaves);

        // C++:  int cv::xfeatures2d::KAZE::getNOctaves()
        [DllImport(LIBNAME)]
        private static extern int xfeatures2d_KAZE_getNOctaves_10(IntPtr nativeObj);

        // C++:  void cv::xfeatures2d::KAZE::setNOctaveLayers(int octaveLayers)
        [DllImport(LIBNAME)]
        private static extern void xfeatures2d_KAZE_setNOctaveLayers_10(IntPtr nativeObj, int octaveLayers);

        // C++:  int cv::xfeatures2d::KAZE::getNOctaveLayers()
        [DllImport(LIBNAME)]
        private static extern int xfeatures2d_KAZE_getNOctaveLayers_10(IntPtr nativeObj);

        // C++:  void cv::xfeatures2d::KAZE::setDiffusivity(int diff)
        [DllImport(LIBNAME)]
        private static extern void xfeatures2d_KAZE_setDiffusivity_10(IntPtr nativeObj, int diff);

        // C++:  int cv::xfeatures2d::KAZE::getDiffusivity()
        [DllImport(LIBNAME)]
        private static extern int xfeatures2d_KAZE_getDiffusivity_10(IntPtr nativeObj);

        // C++:  String cv::xfeatures2d::KAZE::getDefaultName()
        [DllImport(LIBNAME)]
        private static extern IntPtr xfeatures2d_KAZE_getDefaultName_10(IntPtr nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void xfeatures2d_KAZE_delete(IntPtr nativeObj);

    }
}
