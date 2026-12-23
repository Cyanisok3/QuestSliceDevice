
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.FeaturesModule
{

    // C++: class AffineFeature
    /// <summary>
    ///  Class for implementing the wrapper which makes detectors and extractors to be affine invariant,
    ///  described as ASIFT in @cite YM11 .
    /// </summary>
    public class AffineFeature : Feature2D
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
                        features_AffineFeature_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal AffineFeature(IntPtr addr) : base(addr)
        {

        }

        // internal usage only
        public static new AffineFeature __fromPtr__(IntPtr addr)
        {
            return new AffineFeature(addr);
        }

        //
        // C++: static Ptr_AffineFeature cv::AffineFeature::create(Ptr_Feature2D backend, int maxTilt = 5, int minTilt = 0, float tiltStep = 1.4142135623730951f, float rotateStepBase = 72)
        //

        /// <param name="backend">
        /// The detector/extractor you want to use as backend.
        /// </param>
        /// <param name="maxTilt">
        /// The highest power index of tilt factor. 5 is used in the paper as tilt sampling range n.
        /// </param>
        /// <param name="minTilt">
        /// The lowest power index of tilt factor. 0 is used in the paper.
        /// </param>
        /// <param name="tiltStep">
        /// Tilt sampling step \f$\delta_t\f$ in Algorithm 1 in the paper.
        /// </param>
        /// <param name="rotateStepBase">
        /// Rotation sampling step factor b in Algorithm 1 in the paper.
        /// </param>
        public static AffineFeature create(Feature2D backend, int maxTilt, int minTilt, float tiltStep, float rotateStepBase)
        {
            backend?.ThrowIfDisposed();

            return AffineFeature.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_AffineFeature_create_10(backend.getNativeObjAddr(), maxTilt, minTilt, tiltStep, rotateStepBase)));

        }

        /// <param name="backend">
        /// The detector/extractor you want to use as backend.
        /// </param>
        /// <param name="maxTilt">
        /// The highest power index of tilt factor. 5 is used in the paper as tilt sampling range n.
        /// </param>
        /// <param name="minTilt">
        /// The lowest power index of tilt factor. 0 is used in the paper.
        /// </param>
        /// <param name="tiltStep">
        /// Tilt sampling step \f$\delta_t\f$ in Algorithm 1 in the paper.
        /// </param>
        /// <param name="rotateStepBase">
        /// Rotation sampling step factor b in Algorithm 1 in the paper.
        /// </param>
        public static AffineFeature create(Feature2D backend, int maxTilt, int minTilt, float tiltStep)
        {
            backend?.ThrowIfDisposed();

            return AffineFeature.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_AffineFeature_create_11(backend.getNativeObjAddr(), maxTilt, minTilt, tiltStep)));

        }

        /// <param name="backend">
        /// The detector/extractor you want to use as backend.
        /// </param>
        /// <param name="maxTilt">
        /// The highest power index of tilt factor. 5 is used in the paper as tilt sampling range n.
        /// </param>
        /// <param name="minTilt">
        /// The lowest power index of tilt factor. 0 is used in the paper.
        /// </param>
        /// <param name="tiltStep">
        /// Tilt sampling step \f$\delta_t\f$ in Algorithm 1 in the paper.
        /// </param>
        /// <param name="rotateStepBase">
        /// Rotation sampling step factor b in Algorithm 1 in the paper.
        /// </param>
        public static AffineFeature create(Feature2D backend, int maxTilt, int minTilt)
        {
            backend?.ThrowIfDisposed();

            return AffineFeature.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_AffineFeature_create_12(backend.getNativeObjAddr(), maxTilt, minTilt)));

        }

        /// <param name="backend">
        /// The detector/extractor you want to use as backend.
        /// </param>
        /// <param name="maxTilt">
        /// The highest power index of tilt factor. 5 is used in the paper as tilt sampling range n.
        /// </param>
        /// <param name="minTilt">
        /// The lowest power index of tilt factor. 0 is used in the paper.
        /// </param>
        /// <param name="tiltStep">
        /// Tilt sampling step \f$\delta_t\f$ in Algorithm 1 in the paper.
        /// </param>
        /// <param name="rotateStepBase">
        /// Rotation sampling step factor b in Algorithm 1 in the paper.
        /// </param>
        public static AffineFeature create(Feature2D backend, int maxTilt)
        {
            backend?.ThrowIfDisposed();

            return AffineFeature.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_AffineFeature_create_13(backend.getNativeObjAddr(), maxTilt)));

        }

        /// <param name="backend">
        /// The detector/extractor you want to use as backend.
        /// </param>
        /// <param name="maxTilt">
        /// The highest power index of tilt factor. 5 is used in the paper as tilt sampling range n.
        /// </param>
        /// <param name="minTilt">
        /// The lowest power index of tilt factor. 0 is used in the paper.
        /// </param>
        /// <param name="tiltStep">
        /// Tilt sampling step \f$\delta_t\f$ in Algorithm 1 in the paper.
        /// </param>
        /// <param name="rotateStepBase">
        /// Rotation sampling step factor b in Algorithm 1 in the paper.
        /// </param>
        public static AffineFeature create(Feature2D backend)
        {
            backend?.ThrowIfDisposed();

            return AffineFeature.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_AffineFeature_create_14(backend.getNativeObjAddr())));

        }

        //
        // C++:  void cv::AffineFeature::setViewParams(vector_float tilts, vector_float rolls)
        //

        public void setViewParams(MatOfFloat tilts, MatOfFloat rolls)
        {
            ThrowIfDisposed();
            tilts?.ThrowIfDisposed();
            rolls?.ThrowIfDisposed();
            Mat tilts_mat = tilts;
            Mat rolls_mat = rolls;
            features_AffineFeature_setViewParams_10(_nativeObj, tilts_mat._nativeObj, rolls_mat._nativeObj);

        }

        //
        // C++:  void cv::AffineFeature::getViewParams(vector_float tilts, vector_float rolls)
        //

        public void getViewParams(MatOfFloat tilts, MatOfFloat rolls)
        {
            ThrowIfDisposed();
            tilts?.ThrowIfDisposed();
            rolls?.ThrowIfDisposed();
            Mat tilts_mat = tilts;
            Mat rolls_mat = rolls;
            features_AffineFeature_getViewParams_10(_nativeObj, tilts_mat._nativeObj, rolls_mat._nativeObj);

        }

        //
        // C++:  String cv::AffineFeature::getDefaultName()
        //

        public override string getDefaultName()
        {
            ThrowIfDisposed();

            IntPtr strPtr = DisposableObject.ThrowIfNullIntPtr(DisposableObject.ThrowIfNullIntPtr(features_AffineFeature_getDefaultName_10(_nativeObj)));
            string retVal = Marshal.PtrToStringAnsi(strPtr);
            InternalUtils.FreeStringCopy(strPtr);

            return retVal;
        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++: static Ptr_AffineFeature cv::AffineFeature::create(Ptr_Feature2D backend, int maxTilt = 5, int minTilt = 0, float tiltStep = 1.4142135623730951f, float rotateStepBase = 72)
        [DllImport(LIBNAME)]
        private static extern IntPtr features_AffineFeature_create_10(IntPtr backend_nativeObj, int maxTilt, int minTilt, float tiltStep, float rotateStepBase);
        [DllImport(LIBNAME)]
        private static extern IntPtr features_AffineFeature_create_11(IntPtr backend_nativeObj, int maxTilt, int minTilt, float tiltStep);
        [DllImport(LIBNAME)]
        private static extern IntPtr features_AffineFeature_create_12(IntPtr backend_nativeObj, int maxTilt, int minTilt);
        [DllImport(LIBNAME)]
        private static extern IntPtr features_AffineFeature_create_13(IntPtr backend_nativeObj, int maxTilt);
        [DllImport(LIBNAME)]
        private static extern IntPtr features_AffineFeature_create_14(IntPtr backend_nativeObj);

        // C++:  void cv::AffineFeature::setViewParams(vector_float tilts, vector_float rolls)
        [DllImport(LIBNAME)]
        private static extern void features_AffineFeature_setViewParams_10(IntPtr nativeObj, IntPtr tilts_mat_nativeObj, IntPtr rolls_mat_nativeObj);

        // C++:  void cv::AffineFeature::getViewParams(vector_float tilts, vector_float rolls)
        [DllImport(LIBNAME)]
        private static extern void features_AffineFeature_getViewParams_10(IntPtr nativeObj, IntPtr tilts_mat_nativeObj, IntPtr rolls_mat_nativeObj);

        // C++:  String cv::AffineFeature::getDefaultName()
        [DllImport(LIBNAME)]
        private static extern IntPtr features_AffineFeature_getDefaultName_10(IntPtr nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void features_AffineFeature_delete(IntPtr nativeObj);

    }
}
