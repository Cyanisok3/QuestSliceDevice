
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.PtcloudModule
{
    // C++: class OdometryParams
    /// <summary>
    ///  Tunable parameters for visual odometry: initialization, tracking, keyframe selection, and local-map refinement.
    /// </summary>
    public class OdometryParams : DisposableOpenCVObject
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
                        ptcloud_OdometryParams_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal OdometryParams(IntPtr addr) : base(addr)
        {

        }

        public IntPtr getNativeObjAddr()
        {
            return _nativeObj;
        }

        // internal usage only
        public static OdometryParams __fromPtr__(IntPtr addr)
        {
            return new OdometryParams(addr);
        }

        //
        // C++:   cv::slam::OdometryParams::OdometryParams()
        //

        public OdometryParams()
        {

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(ptcloud_OdometryParams_OdometryParams_10());

        }

        //
        // C++: int OdometryParams::minInitInliers
        //

        public int get_minInitInliers()
        {
            ThrowIfDisposed();

            return ptcloud_OdometryParams_get_1minInitInliers_10(_nativeObj);

        }

        //
        // C++: void OdometryParams::minInitInliers
        //

        public void set_minInitInliers(int minInitInliers)
        {
            ThrowIfDisposed();

            ptcloud_OdometryParams_set_1minInitInliers_10(_nativeObj, minInitInliers);

        }

        //
        // C++: double OdometryParams::minInitParallaxDeg
        //

        public double get_minInitParallaxDeg()
        {
            ThrowIfDisposed();

            return ptcloud_OdometryParams_get_1minInitParallaxDeg_10(_nativeObj);

        }

        //
        // C++: void OdometryParams::minInitParallaxDeg
        //

        public void set_minInitParallaxDeg(double minInitParallaxDeg)
        {
            ThrowIfDisposed();

            ptcloud_OdometryParams_set_1minInitParallaxDeg_10(_nativeObj, minInitParallaxDeg);

        }

        //
        // C++: int OdometryParams::minInitPoints
        //

        public int get_minInitPoints()
        {
            ThrowIfDisposed();

            return ptcloud_OdometryParams_get_1minInitPoints_10(_nativeObj);

        }

        //
        // C++: void OdometryParams::minInitPoints
        //

        public void set_minInitPoints(int minInitPoints)
        {
            ThrowIfDisposed();

            ptcloud_OdometryParams_set_1minInitPoints_10(_nativeObj, minInitPoints);

        }

        //
        // C++: double OdometryParams::hfRatioThresh
        //

        public double get_hfRatioThresh()
        {
            ThrowIfDisposed();

            return ptcloud_OdometryParams_get_1hfRatioThresh_10(_nativeObj);

        }

        //
        // C++: void OdometryParams::hfRatioThresh
        //

        public void set_hfRatioThresh(double hfRatioThresh)
        {
            ThrowIfDisposed();

            ptcloud_OdometryParams_set_1hfRatioThresh_10(_nativeObj, hfRatioThresh);

        }

        //
        // C++: double OdometryParams::minGrowthParallaxDeg
        //

        public double get_minGrowthParallaxDeg()
        {
            ThrowIfDisposed();

            return ptcloud_OdometryParams_get_1minGrowthParallaxDeg_10(_nativeObj);

        }

        //
        // C++: void OdometryParams::minGrowthParallaxDeg
        //

        public void set_minGrowthParallaxDeg(double minGrowthParallaxDeg)
        {
            ThrowIfDisposed();

            ptcloud_OdometryParams_set_1minGrowthParallaxDeg_10(_nativeObj, minGrowthParallaxDeg);

        }

        //
        // C++: double OdometryParams::essentialRansacThresh
        //

        public double get_essentialRansacThresh()
        {
            ThrowIfDisposed();

            return ptcloud_OdometryParams_get_1essentialRansacThresh_10(_nativeObj);

        }

        //
        // C++: void OdometryParams::essentialRansacThresh
        //

        public void set_essentialRansacThresh(double essentialRansacThresh)
        {
            ThrowIfDisposed();

            ptcloud_OdometryParams_set_1essentialRansacThresh_10(_nativeObj, essentialRansacThresh);

        }

        //
        // C++: double OdometryParams::essentialRansacConfidence
        //

        public double get_essentialRansacConfidence()
        {
            ThrowIfDisposed();

            return ptcloud_OdometryParams_get_1essentialRansacConfidence_10(_nativeObj);

        }

        //
        // C++: void OdometryParams::essentialRansacConfidence
        //

        public void set_essentialRansacConfidence(double essentialRansacConfidence)
        {
            ThrowIfDisposed();

            ptcloud_OdometryParams_set_1essentialRansacConfidence_10(_nativeObj, essentialRansacConfidence);

        }

        //
        // C++: double OdometryParams::pnpReprojThresh
        //

        public double get_pnpReprojThresh()
        {
            ThrowIfDisposed();

            return ptcloud_OdometryParams_get_1pnpReprojThresh_10(_nativeObj);

        }

        //
        // C++: void OdometryParams::pnpReprojThresh
        //

        public void set_pnpReprojThresh(double pnpReprojThresh)
        {
            ThrowIfDisposed();

            ptcloud_OdometryParams_set_1pnpReprojThresh_10(_nativeObj, pnpReprojThresh);

        }

        //
        // C++: int OdometryParams::pnpMinInliers
        //

        public int get_pnpMinInliers()
        {
            ThrowIfDisposed();

            return ptcloud_OdometryParams_get_1pnpMinInliers_10(_nativeObj);

        }

        //
        // C++: void OdometryParams::pnpMinInliers
        //

        public void set_pnpMinInliers(int pnpMinInliers)
        {
            ThrowIfDisposed();

            ptcloud_OdometryParams_set_1pnpMinInliers_10(_nativeObj, pnpMinInliers);

        }

        //
        // C++: int OdometryParams::pnpRansacIters
        //

        public int get_pnpRansacIters()
        {
            ThrowIfDisposed();

            return ptcloud_OdometryParams_get_1pnpRansacIters_10(_nativeObj);

        }

        //
        // C++: void OdometryParams::pnpRansacIters
        //

        public void set_pnpRansacIters(int pnpRansacIters)
        {
            ThrowIfDisposed();

            ptcloud_OdometryParams_set_1pnpRansacIters_10(_nativeObj, pnpRansacIters);

        }

        //
        // C++: double OdometryParams::pnpConfidence
        //

        public double get_pnpConfidence()
        {
            ThrowIfDisposed();

            return ptcloud_OdometryParams_get_1pnpConfidence_10(_nativeObj);

        }

        //
        // C++: void OdometryParams::pnpConfidence
        //

        public void set_pnpConfidence(double pnpConfidence)
        {
            ThrowIfDisposed();

            ptcloud_OdometryParams_set_1pnpConfidence_10(_nativeObj, pnpConfidence);

        }

        //
        // C++: double OdometryParams::motionModelRadius
        //

        public double get_motionModelRadius()
        {
            ThrowIfDisposed();

            return ptcloud_OdometryParams_get_1motionModelRadius_10(_nativeObj);

        }

        //
        // C++: void OdometryParams::motionModelRadius
        //

        public void set_motionModelRadius(double motionModelRadius)
        {
            ThrowIfDisposed();

            ptcloud_OdometryParams_set_1motionModelRadius_10(_nativeObj, motionModelRadius);

        }

        //
        // C++: double OdometryParams::motionModelRadiusWide
        //

        public double get_motionModelRadiusWide()
        {
            ThrowIfDisposed();

            return ptcloud_OdometryParams_get_1motionModelRadiusWide_10(_nativeObj);

        }

        //
        // C++: void OdometryParams::motionModelRadiusWide
        //

        public void set_motionModelRadiusWide(double motionModelRadiusWide)
        {
            ThrowIfDisposed();

            ptcloud_OdometryParams_set_1motionModelRadiusWide_10(_nativeObj, motionModelRadiusWide);

        }

        //
        // C++: int OdometryParams::motionModelMinMatches
        //

        public int get_motionModelMinMatches()
        {
            ThrowIfDisposed();

            return ptcloud_OdometryParams_get_1motionModelMinMatches_10(_nativeObj);

        }

        //
        // C++: void OdometryParams::motionModelMinMatches
        //

        public void set_motionModelMinMatches(int motionModelMinMatches)
        {
            ThrowIfDisposed();

            ptcloud_OdometryParams_set_1motionModelMinMatches_10(_nativeObj, motionModelMinMatches);

        }

        //
        // C++: double OdometryParams::descProjThresh
        //

        public double get_descProjThresh()
        {
            ThrowIfDisposed();

            return ptcloud_OdometryParams_get_1descProjThresh_10(_nativeObj);

        }

        //
        // C++: void OdometryParams::descProjThresh
        //

        public void set_descProjThresh(double descProjThresh)
        {
            ThrowIfDisposed();

            ptcloud_OdometryParams_set_1descProjThresh_10(_nativeObj, descProjThresh);

        }

        //
        // C++: int OdometryParams::opticalFlowMinInliers
        //

        public int get_opticalFlowMinInliers()
        {
            ThrowIfDisposed();

            return ptcloud_OdometryParams_get_1opticalFlowMinInliers_10(_nativeObj);

        }

        //
        // C++: void OdometryParams::opticalFlowMinInliers
        //

        public void set_opticalFlowMinInliers(int opticalFlowMinInliers)
        {
            ThrowIfDisposed();

            ptcloud_OdometryParams_set_1opticalFlowMinInliers_10(_nativeObj, opticalFlowMinInliers);

        }

        //
        // C++: int OdometryParams::kfMinFrames
        //

        public int get_kfMinFrames()
        {
            ThrowIfDisposed();

            return ptcloud_OdometryParams_get_1kfMinFrames_10(_nativeObj);

        }

        //
        // C++: void OdometryParams::kfMinFrames
        //

        public void set_kfMinFrames(int kfMinFrames)
        {
            ThrowIfDisposed();

            ptcloud_OdometryParams_set_1kfMinFrames_10(_nativeObj, kfMinFrames);

        }

        //
        // C++: int OdometryParams::kfMaxFrames
        //

        public int get_kfMaxFrames()
        {
            ThrowIfDisposed();

            return ptcloud_OdometryParams_get_1kfMaxFrames_10(_nativeObj);

        }

        //
        // C++: void OdometryParams::kfMaxFrames
        //

        public void set_kfMaxFrames(int kfMaxFrames)
        {
            ThrowIfDisposed();

            ptcloud_OdometryParams_set_1kfMaxFrames_10(_nativeObj, kfMaxFrames);

        }

        //
        // C++: double OdometryParams::kfInlierRatio
        //

        public double get_kfInlierRatio()
        {
            ThrowIfDisposed();

            return ptcloud_OdometryParams_get_1kfInlierRatio_10(_nativeObj);

        }

        //
        // C++: void OdometryParams::kfInlierRatio
        //

        public void set_kfInlierRatio(double kfInlierRatio)
        {
            ThrowIfDisposed();

            ptcloud_OdometryParams_set_1kfInlierRatio_10(_nativeObj, kfInlierRatio);

        }

        //
        // C++: int OdometryParams::kfMinInliers
        //

        public int get_kfMinInliers()
        {
            ThrowIfDisposed();

            return ptcloud_OdometryParams_get_1kfMinInliers_10(_nativeObj);

        }

        //
        // C++: void OdometryParams::kfMinInliers
        //

        public void set_kfMinInliers(int kfMinInliers)
        {
            ThrowIfDisposed();

            ptcloud_OdometryParams_set_1kfMinInliers_10(_nativeObj, kfMinInliers);

        }

        //
        // C++: double OdometryParams::kfRotThreshDeg
        //

        public double get_kfRotThreshDeg()
        {
            ThrowIfDisposed();

            return ptcloud_OdometryParams_get_1kfRotThreshDeg_10(_nativeObj);

        }

        //
        // C++: void OdometryParams::kfRotThreshDeg
        //

        public void set_kfRotThreshDeg(double kfRotThreshDeg)
        {
            ThrowIfDisposed();

            ptcloud_OdometryParams_set_1kfRotThreshDeg_10(_nativeObj, kfRotThreshDeg);

        }

        //
        // C++: double OdometryParams::kfTransThresh
        //

        public double get_kfTransThresh()
        {
            ThrowIfDisposed();

            return ptcloud_OdometryParams_get_1kfTransThresh_10(_nativeObj);

        }

        //
        // C++: void OdometryParams::kfTransThresh
        //

        public void set_kfTransThresh(double kfTransThresh)
        {
            ThrowIfDisposed();

            ptcloud_OdometryParams_set_1kfTransThresh_10(_nativeObj, kfTransThresh);

        }

        //
        // C++: int OdometryParams::localMapTopK
        //

        public int get_localMapTopK()
        {
            ThrowIfDisposed();

            return ptcloud_OdometryParams_get_1localMapTopK_10(_nativeObj);

        }

        //
        // C++: void OdometryParams::localMapTopK
        //

        public void set_localMapTopK(int localMapTopK)
        {
            ThrowIfDisposed();

            ptcloud_OdometryParams_set_1localMapTopK_10(_nativeObj, localMapTopK);

        }

        //
        // C++: int OdometryParams::localMapNeighborK
        //

        public int get_localMapNeighborK()
        {
            ThrowIfDisposed();

            return ptcloud_OdometryParams_get_1localMapNeighborK_10(_nativeObj);

        }

        //
        // C++: void OdometryParams::localMapNeighborK
        //

        public void set_localMapNeighborK(int localMapNeighborK)
        {
            ThrowIfDisposed();

            ptcloud_OdometryParams_set_1localMapNeighborK_10(_nativeObj, localMapNeighborK);

        }

        //
        // C++: double OdometryParams::localMapRadius
        //

        public double get_localMapRadius()
        {
            ThrowIfDisposed();

            return ptcloud_OdometryParams_get_1localMapRadius_10(_nativeObj);

        }

        //
        // C++: void OdometryParams::localMapRadius
        //

        public void set_localMapRadius(double localMapRadius)
        {
            ThrowIfDisposed();

            ptcloud_OdometryParams_set_1localMapRadius_10(_nativeObj, localMapRadius);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:   cv::slam::OdometryParams::OdometryParams()
        [DllImport(LIBNAME)]
        private static extern IntPtr ptcloud_OdometryParams_OdometryParams_10();

        // C++: int OdometryParams::minInitInliers
        [DllImport(LIBNAME)]
        private static extern int ptcloud_OdometryParams_get_1minInitInliers_10(IntPtr nativeObj);

        // C++: void OdometryParams::minInitInliers
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometryParams_set_1minInitInliers_10(IntPtr nativeObj, int minInitInliers);

        // C++: double OdometryParams::minInitParallaxDeg
        [DllImport(LIBNAME)]
        private static extern double ptcloud_OdometryParams_get_1minInitParallaxDeg_10(IntPtr nativeObj);

        // C++: void OdometryParams::minInitParallaxDeg
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometryParams_set_1minInitParallaxDeg_10(IntPtr nativeObj, double minInitParallaxDeg);

        // C++: int OdometryParams::minInitPoints
        [DllImport(LIBNAME)]
        private static extern int ptcloud_OdometryParams_get_1minInitPoints_10(IntPtr nativeObj);

        // C++: void OdometryParams::minInitPoints
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometryParams_set_1minInitPoints_10(IntPtr nativeObj, int minInitPoints);

        // C++: double OdometryParams::hfRatioThresh
        [DllImport(LIBNAME)]
        private static extern double ptcloud_OdometryParams_get_1hfRatioThresh_10(IntPtr nativeObj);

        // C++: void OdometryParams::hfRatioThresh
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometryParams_set_1hfRatioThresh_10(IntPtr nativeObj, double hfRatioThresh);

        // C++: double OdometryParams::minGrowthParallaxDeg
        [DllImport(LIBNAME)]
        private static extern double ptcloud_OdometryParams_get_1minGrowthParallaxDeg_10(IntPtr nativeObj);

        // C++: void OdometryParams::minGrowthParallaxDeg
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometryParams_set_1minGrowthParallaxDeg_10(IntPtr nativeObj, double minGrowthParallaxDeg);

        // C++: double OdometryParams::essentialRansacThresh
        [DllImport(LIBNAME)]
        private static extern double ptcloud_OdometryParams_get_1essentialRansacThresh_10(IntPtr nativeObj);

        // C++: void OdometryParams::essentialRansacThresh
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometryParams_set_1essentialRansacThresh_10(IntPtr nativeObj, double essentialRansacThresh);

        // C++: double OdometryParams::essentialRansacConfidence
        [DllImport(LIBNAME)]
        private static extern double ptcloud_OdometryParams_get_1essentialRansacConfidence_10(IntPtr nativeObj);

        // C++: void OdometryParams::essentialRansacConfidence
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometryParams_set_1essentialRansacConfidence_10(IntPtr nativeObj, double essentialRansacConfidence);

        // C++: double OdometryParams::pnpReprojThresh
        [DllImport(LIBNAME)]
        private static extern double ptcloud_OdometryParams_get_1pnpReprojThresh_10(IntPtr nativeObj);

        // C++: void OdometryParams::pnpReprojThresh
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometryParams_set_1pnpReprojThresh_10(IntPtr nativeObj, double pnpReprojThresh);

        // C++: int OdometryParams::pnpMinInliers
        [DllImport(LIBNAME)]
        private static extern int ptcloud_OdometryParams_get_1pnpMinInliers_10(IntPtr nativeObj);

        // C++: void OdometryParams::pnpMinInliers
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometryParams_set_1pnpMinInliers_10(IntPtr nativeObj, int pnpMinInliers);

        // C++: int OdometryParams::pnpRansacIters
        [DllImport(LIBNAME)]
        private static extern int ptcloud_OdometryParams_get_1pnpRansacIters_10(IntPtr nativeObj);

        // C++: void OdometryParams::pnpRansacIters
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometryParams_set_1pnpRansacIters_10(IntPtr nativeObj, int pnpRansacIters);

        // C++: double OdometryParams::pnpConfidence
        [DllImport(LIBNAME)]
        private static extern double ptcloud_OdometryParams_get_1pnpConfidence_10(IntPtr nativeObj);

        // C++: void OdometryParams::pnpConfidence
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometryParams_set_1pnpConfidence_10(IntPtr nativeObj, double pnpConfidence);

        // C++: double OdometryParams::motionModelRadius
        [DllImport(LIBNAME)]
        private static extern double ptcloud_OdometryParams_get_1motionModelRadius_10(IntPtr nativeObj);

        // C++: void OdometryParams::motionModelRadius
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometryParams_set_1motionModelRadius_10(IntPtr nativeObj, double motionModelRadius);

        // C++: double OdometryParams::motionModelRadiusWide
        [DllImport(LIBNAME)]
        private static extern double ptcloud_OdometryParams_get_1motionModelRadiusWide_10(IntPtr nativeObj);

        // C++: void OdometryParams::motionModelRadiusWide
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometryParams_set_1motionModelRadiusWide_10(IntPtr nativeObj, double motionModelRadiusWide);

        // C++: int OdometryParams::motionModelMinMatches
        [DllImport(LIBNAME)]
        private static extern int ptcloud_OdometryParams_get_1motionModelMinMatches_10(IntPtr nativeObj);

        // C++: void OdometryParams::motionModelMinMatches
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometryParams_set_1motionModelMinMatches_10(IntPtr nativeObj, int motionModelMinMatches);

        // C++: double OdometryParams::descProjThresh
        [DllImport(LIBNAME)]
        private static extern double ptcloud_OdometryParams_get_1descProjThresh_10(IntPtr nativeObj);

        // C++: void OdometryParams::descProjThresh
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometryParams_set_1descProjThresh_10(IntPtr nativeObj, double descProjThresh);

        // C++: int OdometryParams::opticalFlowMinInliers
        [DllImport(LIBNAME)]
        private static extern int ptcloud_OdometryParams_get_1opticalFlowMinInliers_10(IntPtr nativeObj);

        // C++: void OdometryParams::opticalFlowMinInliers
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometryParams_set_1opticalFlowMinInliers_10(IntPtr nativeObj, int opticalFlowMinInliers);

        // C++: int OdometryParams::kfMinFrames
        [DllImport(LIBNAME)]
        private static extern int ptcloud_OdometryParams_get_1kfMinFrames_10(IntPtr nativeObj);

        // C++: void OdometryParams::kfMinFrames
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometryParams_set_1kfMinFrames_10(IntPtr nativeObj, int kfMinFrames);

        // C++: int OdometryParams::kfMaxFrames
        [DllImport(LIBNAME)]
        private static extern int ptcloud_OdometryParams_get_1kfMaxFrames_10(IntPtr nativeObj);

        // C++: void OdometryParams::kfMaxFrames
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometryParams_set_1kfMaxFrames_10(IntPtr nativeObj, int kfMaxFrames);

        // C++: double OdometryParams::kfInlierRatio
        [DllImport(LIBNAME)]
        private static extern double ptcloud_OdometryParams_get_1kfInlierRatio_10(IntPtr nativeObj);

        // C++: void OdometryParams::kfInlierRatio
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometryParams_set_1kfInlierRatio_10(IntPtr nativeObj, double kfInlierRatio);

        // C++: int OdometryParams::kfMinInliers
        [DllImport(LIBNAME)]
        private static extern int ptcloud_OdometryParams_get_1kfMinInliers_10(IntPtr nativeObj);

        // C++: void OdometryParams::kfMinInliers
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometryParams_set_1kfMinInliers_10(IntPtr nativeObj, int kfMinInliers);

        // C++: double OdometryParams::kfRotThreshDeg
        [DllImport(LIBNAME)]
        private static extern double ptcloud_OdometryParams_get_1kfRotThreshDeg_10(IntPtr nativeObj);

        // C++: void OdometryParams::kfRotThreshDeg
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometryParams_set_1kfRotThreshDeg_10(IntPtr nativeObj, double kfRotThreshDeg);

        // C++: double OdometryParams::kfTransThresh
        [DllImport(LIBNAME)]
        private static extern double ptcloud_OdometryParams_get_1kfTransThresh_10(IntPtr nativeObj);

        // C++: void OdometryParams::kfTransThresh
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometryParams_set_1kfTransThresh_10(IntPtr nativeObj, double kfTransThresh);

        // C++: int OdometryParams::localMapTopK
        [DllImport(LIBNAME)]
        private static extern int ptcloud_OdometryParams_get_1localMapTopK_10(IntPtr nativeObj);

        // C++: void OdometryParams::localMapTopK
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometryParams_set_1localMapTopK_10(IntPtr nativeObj, int localMapTopK);

        // C++: int OdometryParams::localMapNeighborK
        [DllImport(LIBNAME)]
        private static extern int ptcloud_OdometryParams_get_1localMapNeighborK_10(IntPtr nativeObj);

        // C++: void OdometryParams::localMapNeighborK
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometryParams_set_1localMapNeighborK_10(IntPtr nativeObj, int localMapNeighborK);

        // C++: double OdometryParams::localMapRadius
        [DllImport(LIBNAME)]
        private static extern double ptcloud_OdometryParams_get_1localMapRadius_10(IntPtr nativeObj);

        // C++: void OdometryParams::localMapRadius
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometryParams_set_1localMapRadius_10(IntPtr nativeObj, double localMapRadius);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void ptcloud_OdometryParams_delete(IntPtr nativeObj);

    }
}
