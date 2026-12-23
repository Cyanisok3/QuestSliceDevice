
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
    // C++: class CirclesGridFinderParameters

    public partial class CirclesGridFinderParameters : DisposableOpenCVObject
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
                        objdetect_CirclesGridFinderParameters_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal CirclesGridFinderParameters(IntPtr addr) : base(addr)
        {

        }

        public IntPtr getNativeObjAddr()
        {
            return _nativeObj;
        }

        // internal usage only
        public static CirclesGridFinderParameters __fromPtr__(IntPtr addr)
        {
            return new CirclesGridFinderParameters(addr);
        }

        /// <summary>
        /// C++: enum GridType (cv.CirclesGridFinderParameters.GridType)
        /// </summary>
        public const int SYMMETRIC_GRID = 0;

        /// <summary>
        /// C++: enum GridType (cv.CirclesGridFinderParameters.GridType)
        /// </summary>
        public const int ASYMMETRIC_GRID = 1;

        //
        // C++:   cv::CirclesGridFinderParameters::CirclesGridFinderParameters()
        //

        public CirclesGridFinderParameters()
        {

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(objdetect_CirclesGridFinderParameters_CirclesGridFinderParameters_10());

        }

        //
        // C++: Size2f CirclesGridFinderParameters::densityNeighborhoodSize
        //

        public Size get_densityNeighborhoodSize()
        {
            ThrowIfDisposed();

            double[] tmpArray = new double[2];
            objdetect_CirclesGridFinderParameters_get_1densityNeighborhoodSize_10(_nativeObj, tmpArray);
            Size retVal = new Size(tmpArray);

            return retVal;
        }

        //
        // C++: void CirclesGridFinderParameters::densityNeighborhoodSize
        //

        public void set_densityNeighborhoodSize(Size densityNeighborhoodSize)
        {
            ThrowIfDisposed();

            objdetect_CirclesGridFinderParameters_set_1densityNeighborhoodSize_10(_nativeObj, densityNeighborhoodSize.width, densityNeighborhoodSize.height);

        }

        //
        // C++: float CirclesGridFinderParameters::minDensity
        //

        public float get_minDensity()
        {
            ThrowIfDisposed();

            return objdetect_CirclesGridFinderParameters_get_1minDensity_10(_nativeObj);

        }

        //
        // C++: void CirclesGridFinderParameters::minDensity
        //

        public void set_minDensity(float minDensity)
        {
            ThrowIfDisposed();

            objdetect_CirclesGridFinderParameters_set_1minDensity_10(_nativeObj, minDensity);

        }

        //
        // C++: int CirclesGridFinderParameters::kmeansAttempts
        //

        public int get_kmeansAttempts()
        {
            ThrowIfDisposed();

            return objdetect_CirclesGridFinderParameters_get_1kmeansAttempts_10(_nativeObj);

        }

        //
        // C++: void CirclesGridFinderParameters::kmeansAttempts
        //

        public void set_kmeansAttempts(int kmeansAttempts)
        {
            ThrowIfDisposed();

            objdetect_CirclesGridFinderParameters_set_1kmeansAttempts_10(_nativeObj, kmeansAttempts);

        }

        //
        // C++: int CirclesGridFinderParameters::minDistanceToAddKeypoint
        //

        public int get_minDistanceToAddKeypoint()
        {
            ThrowIfDisposed();

            return objdetect_CirclesGridFinderParameters_get_1minDistanceToAddKeypoint_10(_nativeObj);

        }

        //
        // C++: void CirclesGridFinderParameters::minDistanceToAddKeypoint
        //

        public void set_minDistanceToAddKeypoint(int minDistanceToAddKeypoint)
        {
            ThrowIfDisposed();

            objdetect_CirclesGridFinderParameters_set_1minDistanceToAddKeypoint_10(_nativeObj, minDistanceToAddKeypoint);

        }

        //
        // C++: int CirclesGridFinderParameters::keypointScale
        //

        public int get_keypointScale()
        {
            ThrowIfDisposed();

            return objdetect_CirclesGridFinderParameters_get_1keypointScale_10(_nativeObj);

        }

        //
        // C++: void CirclesGridFinderParameters::keypointScale
        //

        public void set_keypointScale(int keypointScale)
        {
            ThrowIfDisposed();

            objdetect_CirclesGridFinderParameters_set_1keypointScale_10(_nativeObj, keypointScale);

        }

        //
        // C++: float CirclesGridFinderParameters::minGraphConfidence
        //

        public float get_minGraphConfidence()
        {
            ThrowIfDisposed();

            return objdetect_CirclesGridFinderParameters_get_1minGraphConfidence_10(_nativeObj);

        }

        //
        // C++: void CirclesGridFinderParameters::minGraphConfidence
        //

        public void set_minGraphConfidence(float minGraphConfidence)
        {
            ThrowIfDisposed();

            objdetect_CirclesGridFinderParameters_set_1minGraphConfidence_10(_nativeObj, minGraphConfidence);

        }

        //
        // C++: float CirclesGridFinderParameters::vertexGain
        //

        public float get_vertexGain()
        {
            ThrowIfDisposed();

            return objdetect_CirclesGridFinderParameters_get_1vertexGain_10(_nativeObj);

        }

        //
        // C++: void CirclesGridFinderParameters::vertexGain
        //

        public void set_vertexGain(float vertexGain)
        {
            ThrowIfDisposed();

            objdetect_CirclesGridFinderParameters_set_1vertexGain_10(_nativeObj, vertexGain);

        }

        //
        // C++: float CirclesGridFinderParameters::vertexPenalty
        //

        public float get_vertexPenalty()
        {
            ThrowIfDisposed();

            return objdetect_CirclesGridFinderParameters_get_1vertexPenalty_10(_nativeObj);

        }

        //
        // C++: void CirclesGridFinderParameters::vertexPenalty
        //

        public void set_vertexPenalty(float vertexPenalty)
        {
            ThrowIfDisposed();

            objdetect_CirclesGridFinderParameters_set_1vertexPenalty_10(_nativeObj, vertexPenalty);

        }

        //
        // C++: float CirclesGridFinderParameters::existingVertexGain
        //

        public float get_existingVertexGain()
        {
            ThrowIfDisposed();

            return objdetect_CirclesGridFinderParameters_get_1existingVertexGain_10(_nativeObj);

        }

        //
        // C++: void CirclesGridFinderParameters::existingVertexGain
        //

        public void set_existingVertexGain(float existingVertexGain)
        {
            ThrowIfDisposed();

            objdetect_CirclesGridFinderParameters_set_1existingVertexGain_10(_nativeObj, existingVertexGain);

        }

        //
        // C++: float CirclesGridFinderParameters::edgeGain
        //

        public float get_edgeGain()
        {
            ThrowIfDisposed();

            return objdetect_CirclesGridFinderParameters_get_1edgeGain_10(_nativeObj);

        }

        //
        // C++: void CirclesGridFinderParameters::edgeGain
        //

        public void set_edgeGain(float edgeGain)
        {
            ThrowIfDisposed();

            objdetect_CirclesGridFinderParameters_set_1edgeGain_10(_nativeObj, edgeGain);

        }

        //
        // C++: float CirclesGridFinderParameters::edgePenalty
        //

        public float get_edgePenalty()
        {
            ThrowIfDisposed();

            return objdetect_CirclesGridFinderParameters_get_1edgePenalty_10(_nativeObj);

        }

        //
        // C++: void CirclesGridFinderParameters::edgePenalty
        //

        public void set_edgePenalty(float edgePenalty)
        {
            ThrowIfDisposed();

            objdetect_CirclesGridFinderParameters_set_1edgePenalty_10(_nativeObj, edgePenalty);

        }

        //
        // C++: float CirclesGridFinderParameters::convexHullFactor
        //

        public float get_convexHullFactor()
        {
            ThrowIfDisposed();

            return objdetect_CirclesGridFinderParameters_get_1convexHullFactor_10(_nativeObj);

        }

        //
        // C++: void CirclesGridFinderParameters::convexHullFactor
        //

        public void set_convexHullFactor(float convexHullFactor)
        {
            ThrowIfDisposed();

            objdetect_CirclesGridFinderParameters_set_1convexHullFactor_10(_nativeObj, convexHullFactor);

        }

        //
        // C++: float CirclesGridFinderParameters::minRNGEdgeSwitchDist
        //

        public float get_minRNGEdgeSwitchDist()
        {
            ThrowIfDisposed();

            return objdetect_CirclesGridFinderParameters_get_1minRNGEdgeSwitchDist_10(_nativeObj);

        }

        //
        // C++: void CirclesGridFinderParameters::minRNGEdgeSwitchDist
        //

        public void set_minRNGEdgeSwitchDist(float minRNGEdgeSwitchDist)
        {
            ThrowIfDisposed();

            objdetect_CirclesGridFinderParameters_set_1minRNGEdgeSwitchDist_10(_nativeObj, minRNGEdgeSwitchDist);

        }

        //
        // C++: GridType CirclesGridFinderParameters::gridType
        //

        // Return type 'GridType' is not supported, skipping the function

        //
        // C++: void CirclesGridFinderParameters::gridType
        //

        // Unknown type 'GridType' (I), skipping the function

        //
        // C++: float CirclesGridFinderParameters::squareSize
        //

        public float get_squareSize()
        {
            ThrowIfDisposed();

            return objdetect_CirclesGridFinderParameters_get_1squareSize_10(_nativeObj);

        }

        //
        // C++: void CirclesGridFinderParameters::squareSize
        //

        public void set_squareSize(float squareSize)
        {
            ThrowIfDisposed();

            objdetect_CirclesGridFinderParameters_set_1squareSize_10(_nativeObj, squareSize);

        }

        //
        // C++: float CirclesGridFinderParameters::maxRectifiedDistance
        //

        public float get_maxRectifiedDistance()
        {
            ThrowIfDisposed();

            return objdetect_CirclesGridFinderParameters_get_1maxRectifiedDistance_10(_nativeObj);

        }

        //
        // C++: void CirclesGridFinderParameters::maxRectifiedDistance
        //

        public void set_maxRectifiedDistance(float maxRectifiedDistance)
        {
            ThrowIfDisposed();

            objdetect_CirclesGridFinderParameters_set_1maxRectifiedDistance_10(_nativeObj, maxRectifiedDistance);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:   cv::CirclesGridFinderParameters::CirclesGridFinderParameters()
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_CirclesGridFinderParameters_CirclesGridFinderParameters_10();

        // C++: Size2f CirclesGridFinderParameters::densityNeighborhoodSize
        [DllImport(LIBNAME)]
        private static extern void objdetect_CirclesGridFinderParameters_get_1densityNeighborhoodSize_10(IntPtr nativeObj, double[] retVal);

        // C++: void CirclesGridFinderParameters::densityNeighborhoodSize
        [DllImport(LIBNAME)]
        private static extern void objdetect_CirclesGridFinderParameters_set_1densityNeighborhoodSize_10(IntPtr nativeObj, double densityNeighborhoodSize_width, double densityNeighborhoodSize_height);

        // C++: float CirclesGridFinderParameters::minDensity
        [DllImport(LIBNAME)]
        private static extern float objdetect_CirclesGridFinderParameters_get_1minDensity_10(IntPtr nativeObj);

        // C++: void CirclesGridFinderParameters::minDensity
        [DllImport(LIBNAME)]
        private static extern void objdetect_CirclesGridFinderParameters_set_1minDensity_10(IntPtr nativeObj, float minDensity);

        // C++: int CirclesGridFinderParameters::kmeansAttempts
        [DllImport(LIBNAME)]
        private static extern int objdetect_CirclesGridFinderParameters_get_1kmeansAttempts_10(IntPtr nativeObj);

        // C++: void CirclesGridFinderParameters::kmeansAttempts
        [DllImport(LIBNAME)]
        private static extern void objdetect_CirclesGridFinderParameters_set_1kmeansAttempts_10(IntPtr nativeObj, int kmeansAttempts);

        // C++: int CirclesGridFinderParameters::minDistanceToAddKeypoint
        [DllImport(LIBNAME)]
        private static extern int objdetect_CirclesGridFinderParameters_get_1minDistanceToAddKeypoint_10(IntPtr nativeObj);

        // C++: void CirclesGridFinderParameters::minDistanceToAddKeypoint
        [DllImport(LIBNAME)]
        private static extern void objdetect_CirclesGridFinderParameters_set_1minDistanceToAddKeypoint_10(IntPtr nativeObj, int minDistanceToAddKeypoint);

        // C++: int CirclesGridFinderParameters::keypointScale
        [DllImport(LIBNAME)]
        private static extern int objdetect_CirclesGridFinderParameters_get_1keypointScale_10(IntPtr nativeObj);

        // C++: void CirclesGridFinderParameters::keypointScale
        [DllImport(LIBNAME)]
        private static extern void objdetect_CirclesGridFinderParameters_set_1keypointScale_10(IntPtr nativeObj, int keypointScale);

        // C++: float CirclesGridFinderParameters::minGraphConfidence
        [DllImport(LIBNAME)]
        private static extern float objdetect_CirclesGridFinderParameters_get_1minGraphConfidence_10(IntPtr nativeObj);

        // C++: void CirclesGridFinderParameters::minGraphConfidence
        [DllImport(LIBNAME)]
        private static extern void objdetect_CirclesGridFinderParameters_set_1minGraphConfidence_10(IntPtr nativeObj, float minGraphConfidence);

        // C++: float CirclesGridFinderParameters::vertexGain
        [DllImport(LIBNAME)]
        private static extern float objdetect_CirclesGridFinderParameters_get_1vertexGain_10(IntPtr nativeObj);

        // C++: void CirclesGridFinderParameters::vertexGain
        [DllImport(LIBNAME)]
        private static extern void objdetect_CirclesGridFinderParameters_set_1vertexGain_10(IntPtr nativeObj, float vertexGain);

        // C++: float CirclesGridFinderParameters::vertexPenalty
        [DllImport(LIBNAME)]
        private static extern float objdetect_CirclesGridFinderParameters_get_1vertexPenalty_10(IntPtr nativeObj);

        // C++: void CirclesGridFinderParameters::vertexPenalty
        [DllImport(LIBNAME)]
        private static extern void objdetect_CirclesGridFinderParameters_set_1vertexPenalty_10(IntPtr nativeObj, float vertexPenalty);

        // C++: float CirclesGridFinderParameters::existingVertexGain
        [DllImport(LIBNAME)]
        private static extern float objdetect_CirclesGridFinderParameters_get_1existingVertexGain_10(IntPtr nativeObj);

        // C++: void CirclesGridFinderParameters::existingVertexGain
        [DllImport(LIBNAME)]
        private static extern void objdetect_CirclesGridFinderParameters_set_1existingVertexGain_10(IntPtr nativeObj, float existingVertexGain);

        // C++: float CirclesGridFinderParameters::edgeGain
        [DllImport(LIBNAME)]
        private static extern float objdetect_CirclesGridFinderParameters_get_1edgeGain_10(IntPtr nativeObj);

        // C++: void CirclesGridFinderParameters::edgeGain
        [DllImport(LIBNAME)]
        private static extern void objdetect_CirclesGridFinderParameters_set_1edgeGain_10(IntPtr nativeObj, float edgeGain);

        // C++: float CirclesGridFinderParameters::edgePenalty
        [DllImport(LIBNAME)]
        private static extern float objdetect_CirclesGridFinderParameters_get_1edgePenalty_10(IntPtr nativeObj);

        // C++: void CirclesGridFinderParameters::edgePenalty
        [DllImport(LIBNAME)]
        private static extern void objdetect_CirclesGridFinderParameters_set_1edgePenalty_10(IntPtr nativeObj, float edgePenalty);

        // C++: float CirclesGridFinderParameters::convexHullFactor
        [DllImport(LIBNAME)]
        private static extern float objdetect_CirclesGridFinderParameters_get_1convexHullFactor_10(IntPtr nativeObj);

        // C++: void CirclesGridFinderParameters::convexHullFactor
        [DllImport(LIBNAME)]
        private static extern void objdetect_CirclesGridFinderParameters_set_1convexHullFactor_10(IntPtr nativeObj, float convexHullFactor);

        // C++: float CirclesGridFinderParameters::minRNGEdgeSwitchDist
        [DllImport(LIBNAME)]
        private static extern float objdetect_CirclesGridFinderParameters_get_1minRNGEdgeSwitchDist_10(IntPtr nativeObj);

        // C++: void CirclesGridFinderParameters::minRNGEdgeSwitchDist
        [DllImport(LIBNAME)]
        private static extern void objdetect_CirclesGridFinderParameters_set_1minRNGEdgeSwitchDist_10(IntPtr nativeObj, float minRNGEdgeSwitchDist);

        // C++: float CirclesGridFinderParameters::squareSize
        [DllImport(LIBNAME)]
        private static extern float objdetect_CirclesGridFinderParameters_get_1squareSize_10(IntPtr nativeObj);

        // C++: void CirclesGridFinderParameters::squareSize
        [DllImport(LIBNAME)]
        private static extern void objdetect_CirclesGridFinderParameters_set_1squareSize_10(IntPtr nativeObj, float squareSize);

        // C++: float CirclesGridFinderParameters::maxRectifiedDistance
        [DllImport(LIBNAME)]
        private static extern float objdetect_CirclesGridFinderParameters_get_1maxRectifiedDistance_10(IntPtr nativeObj);

        // C++: void CirclesGridFinderParameters::maxRectifiedDistance
        [DllImport(LIBNAME)]
        private static extern void objdetect_CirclesGridFinderParameters_set_1maxRectifiedDistance_10(IntPtr nativeObj, float maxRectifiedDistance);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void objdetect_CirclesGridFinderParameters_delete(IntPtr nativeObj);

    }
}
