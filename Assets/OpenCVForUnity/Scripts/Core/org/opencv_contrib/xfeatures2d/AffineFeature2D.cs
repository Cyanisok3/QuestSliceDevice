
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.FeaturesModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.Xfeatures2dModule
{

    // C++: class AffineFeature2D
    /// <summary>
    ///  Class implementing affine adaptation for key points.
    /// </summary>
    /// <remarks>
    ///     A @ref FeatureDetector and a @ref DescriptorExtractor are wrapped to augment the
    ///     detected points with their affine invariant elliptic region and to compute
    ///     the feature descriptors on the regions after warping them into circles.
    ///    
    ///     The interface is equivalent to @ref Feature2D, adding operations for
    ///     @ref Elliptic_KeyPoint "Elliptic_KeyPoints" instead of @ref KeyPoint "KeyPoints".
    /// </remarks>
    public class AffineFeature2D : Feature2D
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
                        xfeatures2d_AffineFeature2D_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal AffineFeature2D(IntPtr addr) : base(addr)
        {

        }

        // internal usage only
        public static new AffineFeature2D __fromPtr__(IntPtr addr)
        {
            return new AffineFeature2D(addr);
        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void xfeatures2d_AffineFeature2D_delete(IntPtr nativeObj);

    }
}
