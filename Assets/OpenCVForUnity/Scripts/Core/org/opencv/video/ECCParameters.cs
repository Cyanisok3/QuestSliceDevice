
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
#if !UNITY_WSA_10_0
using OpenCVForUnity.DnnModule;
#endif
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.VideoModule
{
    // C++: class ECCParameters
    /// <summary>
    ///  struct ECCParameters is used by findTransformECCMultiScale
    /// </summary>
    /// <param name="motionType">
    /// parameter, specifying the type of motion:
    ///   -   **MOTION_TRANSLATION** sets a translational motion model; warpMatrix is \f$$2\times 3\f$$ with
    ///       the first \f$$2\times 2\f$$ part being the unity matrix and the rest two parameters being
    ///       estimated.
    ///   -   **MOTION_EUCLIDEAN** sets a Euclidean (rigid) transformation as motion model; three
    ///       parameters are estimated; warpMatrix is \f$$2\times 3\f$$.
    ///   -   **MOTION_AFFINE** sets an affine motion model (DEFAULT); six parameters are estimated;
    ///       warpMatrix is \f$$2\times 3\f$$.
    ///   -   **MOTION_HOMOGRAPHY** sets a homography as a motion model; eight parameters are
    ///       estimated;\`warpMatrix\` is \f$$3\times 3\f$$.
    /// </param>
    /// <param name="criteria">
    /// parameter, specifying the termination criteria of the ECC algorithm;
    ///  criteria.epsilon defines the threshold of the increment in the correlation coefficient between two
    ///  iterations (a negative criteria.epsilon makes criteria.maxcount the only termination criterion).
    ///  Default values are shown in the declaration above.
    /// </param>
    /// <param name="itersPerLevel">
    /// Criterion extension: distribution of iterations limit over pyramid levels.
    ///  Can be empty, in this case, this algorithm will use criteria.maxCount on each level.
    /// </param>
    /// <param name="gaussFiltSize">
    /// An optional value indicating size of gaussian blur filter; (DEFAULT: 5)
    /// </param>
    /// <param name="nlevels">
    /// An optional value indicating amount of levels in the pyramid; (DEFAULT: 4)
    /// </param>
    /// <param name="interpolation">
    /// Type of warp interpolation. Possible values are INTER_NEAREST and INTER_LINEAR.
    ///  Affects accuracy, especially when motionType == MOTION_TRANSLATION. (DEFAULT: INTER_LINEAR)
    /// </param>
    public partial class ECCParameters : DisposableOpenCVObject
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
                        video_ECCParameters_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal ECCParameters(IntPtr addr) : base(addr)
        {

        }

        public IntPtr getNativeObjAddr()
        {
            return _nativeObj;
        }

        // internal usage only
        public static ECCParameters __fromPtr__(IntPtr addr)
        {
            return new ECCParameters(addr);
        }

        //
        // C++:   cv::ECCParameters::ECCParameters()
        //

        public ECCParameters()
        {

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(video_ECCParameters_ECCParameters_10());

        }

        //
        // C++: int ECCParameters::motionType
        //

        public int get_motionType()
        {
            ThrowIfDisposed();

            return video_ECCParameters_get_1motionType_10(_nativeObj);

        }

        //
        // C++: void ECCParameters::motionType
        //

        public void set_motionType(int motionType)
        {
            ThrowIfDisposed();

            video_ECCParameters_set_1motionType_10(_nativeObj, motionType);

        }

        //
        // C++: TermCriteria ECCParameters::criteria
        //

        public TermCriteria get_criteria()
        {
            ThrowIfDisposed();

            double[] tmpArray = new double[3];
            video_ECCParameters_get_1criteria_10(_nativeObj, tmpArray);
            TermCriteria retVal = new TermCriteria(tmpArray);

            return retVal;
        }

        //
        // C++: void ECCParameters::criteria
        //

        public void set_criteria(TermCriteria criteria)
        {
            ThrowIfDisposed();

            video_ECCParameters_set_1criteria_10(_nativeObj, criteria.type, criteria.maxCount, criteria.epsilon);

        }

        //
        // C++: vector_int ECCParameters::itersPerLevel
        //

        public MatOfInt get_itersPerLevel()
        {
            ThrowIfDisposed();

            return MatOfInt.fromNativeAddr(DisposableObject.ThrowIfNullIntPtr(video_ECCParameters_get_1itersPerLevel_10(_nativeObj)));

        }

        //
        // C++: void ECCParameters::itersPerLevel
        //

        public void set_itersPerLevel(MatOfInt itersPerLevel)
        {
            ThrowIfDisposed();
            itersPerLevel?.ThrowIfDisposed();
            Mat itersPerLevel_mat = itersPerLevel;
            video_ECCParameters_set_1itersPerLevel_10(_nativeObj, itersPerLevel_mat._nativeObj);

        }

        //
        // C++: int ECCParameters::gaussFiltSize
        //

        public int get_gaussFiltSize()
        {
            ThrowIfDisposed();

            return video_ECCParameters_get_1gaussFiltSize_10(_nativeObj);

        }

        //
        // C++: void ECCParameters::gaussFiltSize
        //

        public void set_gaussFiltSize(int gaussFiltSize)
        {
            ThrowIfDisposed();

            video_ECCParameters_set_1gaussFiltSize_10(_nativeObj, gaussFiltSize);

        }

        //
        // C++: int ECCParameters::nlevels
        //

        public int get_nlevels()
        {
            ThrowIfDisposed();

            return video_ECCParameters_get_1nlevels_10(_nativeObj);

        }

        //
        // C++: void ECCParameters::nlevels
        //

        public void set_nlevels(int nlevels)
        {
            ThrowIfDisposed();

            video_ECCParameters_set_1nlevels_10(_nativeObj, nlevels);

        }

        //
        // C++: int ECCParameters::interpolation
        //

        public int get_interpolation()
        {
            ThrowIfDisposed();

            return video_ECCParameters_get_1interpolation_10(_nativeObj);

        }

        //
        // C++: void ECCParameters::interpolation
        //

        public void set_interpolation(int interpolation)
        {
            ThrowIfDisposed();

            video_ECCParameters_set_1interpolation_10(_nativeObj, interpolation);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:   cv::ECCParameters::ECCParameters()
        [DllImport(LIBNAME)]
        private static extern IntPtr video_ECCParameters_ECCParameters_10();

        // C++: int ECCParameters::motionType
        [DllImport(LIBNAME)]
        private static extern int video_ECCParameters_get_1motionType_10(IntPtr nativeObj);

        // C++: void ECCParameters::motionType
        [DllImport(LIBNAME)]
        private static extern void video_ECCParameters_set_1motionType_10(IntPtr nativeObj, int motionType);

        // C++: TermCriteria ECCParameters::criteria
        [DllImport(LIBNAME)]
        private static extern void video_ECCParameters_get_1criteria_10(IntPtr nativeObj, double[] retVal);

        // C++: void ECCParameters::criteria
        [DllImport(LIBNAME)]
        private static extern void video_ECCParameters_set_1criteria_10(IntPtr nativeObj, int criteria_type, int criteria_maxCount, double criteria_epsilon);

        // C++: vector_int ECCParameters::itersPerLevel
        [DllImport(LIBNAME)]
        private static extern IntPtr video_ECCParameters_get_1itersPerLevel_10(IntPtr nativeObj);

        // C++: void ECCParameters::itersPerLevel
        [DllImport(LIBNAME)]
        private static extern void video_ECCParameters_set_1itersPerLevel_10(IntPtr nativeObj, IntPtr itersPerLevel_mat_nativeObj);

        // C++: int ECCParameters::gaussFiltSize
        [DllImport(LIBNAME)]
        private static extern int video_ECCParameters_get_1gaussFiltSize_10(IntPtr nativeObj);

        // C++: void ECCParameters::gaussFiltSize
        [DllImport(LIBNAME)]
        private static extern void video_ECCParameters_set_1gaussFiltSize_10(IntPtr nativeObj, int gaussFiltSize);

        // C++: int ECCParameters::nlevels
        [DllImport(LIBNAME)]
        private static extern int video_ECCParameters_get_1nlevels_10(IntPtr nativeObj);

        // C++: void ECCParameters::nlevels
        [DllImport(LIBNAME)]
        private static extern void video_ECCParameters_set_1nlevels_10(IntPtr nativeObj, int nlevels);

        // C++: int ECCParameters::interpolation
        [DllImport(LIBNAME)]
        private static extern int video_ECCParameters_get_1interpolation_10(IntPtr nativeObj);

        // C++: void ECCParameters::interpolation
        [DllImport(LIBNAME)]
        private static extern void video_ECCParameters_set_1interpolation_10(IntPtr nativeObj, int interpolation);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void video_ECCParameters_delete(IntPtr nativeObj);

    }
}
