
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.StereoModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.XimgprocModule
{

    // C++: class EdgeBoxes
    /// <summary>
    ///  Class implementing EdgeBoxes algorithm from @cite ZitnickECCV14edgeBoxes :
    /// </summary>
    public class EdgeBoxes : Algorithm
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
                        ximgproc_EdgeBoxes_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal EdgeBoxes(IntPtr addr) : base(addr)
        {

        }

        // internal usage only
        public static new EdgeBoxes __fromPtr__(IntPtr addr)
        {
            return new EdgeBoxes(addr);
        }

        //
        // C++:  void cv::ximgproc::EdgeBoxes::getBoundingBoxes(Mat edge_map, Mat orientation_map, vector_Rect& boxes, Mat& scores = Mat())
        //

        /// <summary>
        ///  Returns array containing proposal boxes.
        /// </summary>
        /// <param name="edge_map">
        /// edge image.
        /// </param>
        /// <param name="orientation_map">
        /// orientation map.
        /// </param>
        /// <param name="boxes">
        /// proposal boxes.
        /// </param>
        /// <param name="scores">
        /// of the proposal boxes, provided a vector of float types.
        /// </param>
        public void getBoundingBoxes(Mat edge_map, Mat orientation_map, MatOfRect boxes, Mat scores)
        {
            ThrowIfDisposed();
            edge_map?.ThrowIfDisposed();
            orientation_map?.ThrowIfDisposed();
            boxes?.ThrowIfDisposed();
            scores?.ThrowIfDisposed();
            Mat boxes_mat = boxes;
            ximgproc_EdgeBoxes_getBoundingBoxes_10(_nativeObj, edge_map._nativeObj, orientation_map._nativeObj, boxes_mat._nativeObj, scores._nativeObj);

        }

        /// <summary>
        ///  Returns array containing proposal boxes.
        /// </summary>
        /// <param name="edge_map">
        /// edge image.
        /// </param>
        /// <param name="orientation_map">
        /// orientation map.
        /// </param>
        /// <param name="boxes">
        /// proposal boxes.
        /// </param>
        /// <param name="scores">
        /// of the proposal boxes, provided a vector of float types.
        /// </param>
        public void getBoundingBoxes(Mat edge_map, Mat orientation_map, MatOfRect boxes)
        {
            ThrowIfDisposed();
            edge_map?.ThrowIfDisposed();
            orientation_map?.ThrowIfDisposed();
            boxes?.ThrowIfDisposed();
            Mat boxes_mat = boxes;
            ximgproc_EdgeBoxes_getBoundingBoxes_11(_nativeObj, edge_map._nativeObj, orientation_map._nativeObj, boxes_mat._nativeObj);

        }

        //
        // C++:  float cv::ximgproc::EdgeBoxes::getAlpha()
        //

        /// <summary>
        ///  Returns the step size of sliding window search.
        /// </summary>
        public float getAlpha()
        {
            ThrowIfDisposed();

            return ximgproc_EdgeBoxes_getAlpha_10(_nativeObj);

        }

        //
        // C++:  void cv::ximgproc::EdgeBoxes::setAlpha(float value)
        //

        /// <summary>
        ///  Sets the step size of sliding window search.
        /// </summary>
        public void setAlpha(float value)
        {
            ThrowIfDisposed();

            ximgproc_EdgeBoxes_setAlpha_10(_nativeObj, value);

        }

        //
        // C++:  float cv::ximgproc::EdgeBoxes::getBeta()
        //

        /// <summary>
        ///  Returns the nms threshold for object proposals.
        /// </summary>
        public float getBeta()
        {
            ThrowIfDisposed();

            return ximgproc_EdgeBoxes_getBeta_10(_nativeObj);

        }

        //
        // C++:  void cv::ximgproc::EdgeBoxes::setBeta(float value)
        //

        /// <summary>
        ///  Sets the nms threshold for object proposals.
        /// </summary>
        public void setBeta(float value)
        {
            ThrowIfDisposed();

            ximgproc_EdgeBoxes_setBeta_10(_nativeObj, value);

        }

        //
        // C++:  float cv::ximgproc::EdgeBoxes::getEta()
        //

        /// <summary>
        ///  Returns adaptation rate for nms threshold.
        /// </summary>
        public float getEta()
        {
            ThrowIfDisposed();

            return ximgproc_EdgeBoxes_getEta_10(_nativeObj);

        }

        //
        // C++:  void cv::ximgproc::EdgeBoxes::setEta(float value)
        //

        /// <summary>
        ///  Sets the adaptation rate for nms threshold.
        /// </summary>
        public void setEta(float value)
        {
            ThrowIfDisposed();

            ximgproc_EdgeBoxes_setEta_10(_nativeObj, value);

        }

        //
        // C++:  float cv::ximgproc::EdgeBoxes::getMinScore()
        //

        /// <summary>
        ///  Returns the min score of boxes to detect.
        /// </summary>
        public float getMinScore()
        {
            ThrowIfDisposed();

            return ximgproc_EdgeBoxes_getMinScore_10(_nativeObj);

        }

        //
        // C++:  void cv::ximgproc::EdgeBoxes::setMinScore(float value)
        //

        /// <summary>
        ///  Sets the min score of boxes to detect.
        /// </summary>
        public void setMinScore(float value)
        {
            ThrowIfDisposed();

            ximgproc_EdgeBoxes_setMinScore_10(_nativeObj, value);

        }

        //
        // C++:  int cv::ximgproc::EdgeBoxes::getMaxBoxes()
        //

        /// <summary>
        ///  Returns the max number of boxes to detect.
        /// </summary>
        public int getMaxBoxes()
        {
            ThrowIfDisposed();

            return ximgproc_EdgeBoxes_getMaxBoxes_10(_nativeObj);

        }

        //
        // C++:  void cv::ximgproc::EdgeBoxes::setMaxBoxes(int value)
        //

        /// <summary>
        ///  Sets max number of boxes to detect.
        /// </summary>
        public void setMaxBoxes(int value)
        {
            ThrowIfDisposed();

            ximgproc_EdgeBoxes_setMaxBoxes_10(_nativeObj, value);

        }

        //
        // C++:  float cv::ximgproc::EdgeBoxes::getEdgeMinMag()
        //

        /// <summary>
        ///  Returns the edge min magnitude.
        /// </summary>
        public float getEdgeMinMag()
        {
            ThrowIfDisposed();

            return ximgproc_EdgeBoxes_getEdgeMinMag_10(_nativeObj);

        }

        //
        // C++:  void cv::ximgproc::EdgeBoxes::setEdgeMinMag(float value)
        //

        /// <summary>
        ///  Sets the edge min magnitude.
        /// </summary>
        public void setEdgeMinMag(float value)
        {
            ThrowIfDisposed();

            ximgproc_EdgeBoxes_setEdgeMinMag_10(_nativeObj, value);

        }

        //
        // C++:  float cv::ximgproc::EdgeBoxes::getEdgeMergeThr()
        //

        /// <summary>
        ///  Returns the edge merge threshold.
        /// </summary>
        public float getEdgeMergeThr()
        {
            ThrowIfDisposed();

            return ximgproc_EdgeBoxes_getEdgeMergeThr_10(_nativeObj);

        }

        //
        // C++:  void cv::ximgproc::EdgeBoxes::setEdgeMergeThr(float value)
        //

        /// <summary>
        ///  Sets the edge merge threshold.
        /// </summary>
        public void setEdgeMergeThr(float value)
        {
            ThrowIfDisposed();

            ximgproc_EdgeBoxes_setEdgeMergeThr_10(_nativeObj, value);

        }

        //
        // C++:  float cv::ximgproc::EdgeBoxes::getClusterMinMag()
        //

        /// <summary>
        ///  Returns the cluster min magnitude.
        /// </summary>
        public float getClusterMinMag()
        {
            ThrowIfDisposed();

            return ximgproc_EdgeBoxes_getClusterMinMag_10(_nativeObj);

        }

        //
        // C++:  void cv::ximgproc::EdgeBoxes::setClusterMinMag(float value)
        //

        /// <summary>
        ///  Sets the cluster min magnitude.
        /// </summary>
        public void setClusterMinMag(float value)
        {
            ThrowIfDisposed();

            ximgproc_EdgeBoxes_setClusterMinMag_10(_nativeObj, value);

        }

        //
        // C++:  float cv::ximgproc::EdgeBoxes::getMaxAspectRatio()
        //

        /// <summary>
        ///  Returns the max aspect ratio of boxes.
        /// </summary>
        public float getMaxAspectRatio()
        {
            ThrowIfDisposed();

            return ximgproc_EdgeBoxes_getMaxAspectRatio_10(_nativeObj);

        }

        //
        // C++:  void cv::ximgproc::EdgeBoxes::setMaxAspectRatio(float value)
        //

        /// <summary>
        ///  Sets the max aspect ratio of boxes.
        /// </summary>
        public void setMaxAspectRatio(float value)
        {
            ThrowIfDisposed();

            ximgproc_EdgeBoxes_setMaxAspectRatio_10(_nativeObj, value);

        }

        //
        // C++:  float cv::ximgproc::EdgeBoxes::getMinBoxArea()
        //

        /// <summary>
        ///  Returns the minimum area of boxes.
        /// </summary>
        public float getMinBoxArea()
        {
            ThrowIfDisposed();

            return ximgproc_EdgeBoxes_getMinBoxArea_10(_nativeObj);

        }

        //
        // C++:  void cv::ximgproc::EdgeBoxes::setMinBoxArea(float value)
        //

        /// <summary>
        ///  Sets the minimum area of boxes.
        /// </summary>
        public void setMinBoxArea(float value)
        {
            ThrowIfDisposed();

            ximgproc_EdgeBoxes_setMinBoxArea_10(_nativeObj, value);

        }

        //
        // C++:  float cv::ximgproc::EdgeBoxes::getGamma()
        //

        /// <summary>
        ///  Returns the affinity sensitivity.
        /// </summary>
        public float getGamma()
        {
            ThrowIfDisposed();

            return ximgproc_EdgeBoxes_getGamma_10(_nativeObj);

        }

        //
        // C++:  void cv::ximgproc::EdgeBoxes::setGamma(float value)
        //

        /// <summary>
        ///  Sets the affinity sensitivity
        /// </summary>
        public void setGamma(float value)
        {
            ThrowIfDisposed();

            ximgproc_EdgeBoxes_setGamma_10(_nativeObj, value);

        }

        //
        // C++:  float cv::ximgproc::EdgeBoxes::getKappa()
        //

        /// <summary>
        ///  Returns the scale sensitivity.
        /// </summary>
        public float getKappa()
        {
            ThrowIfDisposed();

            return ximgproc_EdgeBoxes_getKappa_10(_nativeObj);

        }

        //
        // C++:  void cv::ximgproc::EdgeBoxes::setKappa(float value)
        //

        /// <summary>
        ///  Sets the scale sensitivity.
        /// </summary>
        public void setKappa(float value)
        {
            ThrowIfDisposed();

            ximgproc_EdgeBoxes_setKappa_10(_nativeObj, value);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:  void cv::ximgproc::EdgeBoxes::getBoundingBoxes(Mat edge_map, Mat orientation_map, vector_Rect& boxes, Mat& scores = Mat())
        [DllImport(LIBNAME)]
        private static extern void ximgproc_EdgeBoxes_getBoundingBoxes_10(IntPtr nativeObj, IntPtr edge_map_nativeObj, IntPtr orientation_map_nativeObj, IntPtr boxes_mat_nativeObj, IntPtr scores_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void ximgproc_EdgeBoxes_getBoundingBoxes_11(IntPtr nativeObj, IntPtr edge_map_nativeObj, IntPtr orientation_map_nativeObj, IntPtr boxes_mat_nativeObj);

        // C++:  float cv::ximgproc::EdgeBoxes::getAlpha()
        [DllImport(LIBNAME)]
        private static extern float ximgproc_EdgeBoxes_getAlpha_10(IntPtr nativeObj);

        // C++:  void cv::ximgproc::EdgeBoxes::setAlpha(float value)
        [DllImport(LIBNAME)]
        private static extern void ximgproc_EdgeBoxes_setAlpha_10(IntPtr nativeObj, float value);

        // C++:  float cv::ximgproc::EdgeBoxes::getBeta()
        [DllImport(LIBNAME)]
        private static extern float ximgproc_EdgeBoxes_getBeta_10(IntPtr nativeObj);

        // C++:  void cv::ximgproc::EdgeBoxes::setBeta(float value)
        [DllImport(LIBNAME)]
        private static extern void ximgproc_EdgeBoxes_setBeta_10(IntPtr nativeObj, float value);

        // C++:  float cv::ximgproc::EdgeBoxes::getEta()
        [DllImport(LIBNAME)]
        private static extern float ximgproc_EdgeBoxes_getEta_10(IntPtr nativeObj);

        // C++:  void cv::ximgproc::EdgeBoxes::setEta(float value)
        [DllImport(LIBNAME)]
        private static extern void ximgproc_EdgeBoxes_setEta_10(IntPtr nativeObj, float value);

        // C++:  float cv::ximgproc::EdgeBoxes::getMinScore()
        [DllImport(LIBNAME)]
        private static extern float ximgproc_EdgeBoxes_getMinScore_10(IntPtr nativeObj);

        // C++:  void cv::ximgproc::EdgeBoxes::setMinScore(float value)
        [DllImport(LIBNAME)]
        private static extern void ximgproc_EdgeBoxes_setMinScore_10(IntPtr nativeObj, float value);

        // C++:  int cv::ximgproc::EdgeBoxes::getMaxBoxes()
        [DllImport(LIBNAME)]
        private static extern int ximgproc_EdgeBoxes_getMaxBoxes_10(IntPtr nativeObj);

        // C++:  void cv::ximgproc::EdgeBoxes::setMaxBoxes(int value)
        [DllImport(LIBNAME)]
        private static extern void ximgproc_EdgeBoxes_setMaxBoxes_10(IntPtr nativeObj, int value);

        // C++:  float cv::ximgproc::EdgeBoxes::getEdgeMinMag()
        [DllImport(LIBNAME)]
        private static extern float ximgproc_EdgeBoxes_getEdgeMinMag_10(IntPtr nativeObj);

        // C++:  void cv::ximgproc::EdgeBoxes::setEdgeMinMag(float value)
        [DllImport(LIBNAME)]
        private static extern void ximgproc_EdgeBoxes_setEdgeMinMag_10(IntPtr nativeObj, float value);

        // C++:  float cv::ximgproc::EdgeBoxes::getEdgeMergeThr()
        [DllImport(LIBNAME)]
        private static extern float ximgproc_EdgeBoxes_getEdgeMergeThr_10(IntPtr nativeObj);

        // C++:  void cv::ximgproc::EdgeBoxes::setEdgeMergeThr(float value)
        [DllImport(LIBNAME)]
        private static extern void ximgproc_EdgeBoxes_setEdgeMergeThr_10(IntPtr nativeObj, float value);

        // C++:  float cv::ximgproc::EdgeBoxes::getClusterMinMag()
        [DllImport(LIBNAME)]
        private static extern float ximgproc_EdgeBoxes_getClusterMinMag_10(IntPtr nativeObj);

        // C++:  void cv::ximgproc::EdgeBoxes::setClusterMinMag(float value)
        [DllImport(LIBNAME)]
        private static extern void ximgproc_EdgeBoxes_setClusterMinMag_10(IntPtr nativeObj, float value);

        // C++:  float cv::ximgproc::EdgeBoxes::getMaxAspectRatio()
        [DllImport(LIBNAME)]
        private static extern float ximgproc_EdgeBoxes_getMaxAspectRatio_10(IntPtr nativeObj);

        // C++:  void cv::ximgproc::EdgeBoxes::setMaxAspectRatio(float value)
        [DllImport(LIBNAME)]
        private static extern void ximgproc_EdgeBoxes_setMaxAspectRatio_10(IntPtr nativeObj, float value);

        // C++:  float cv::ximgproc::EdgeBoxes::getMinBoxArea()
        [DllImport(LIBNAME)]
        private static extern float ximgproc_EdgeBoxes_getMinBoxArea_10(IntPtr nativeObj);

        // C++:  void cv::ximgproc::EdgeBoxes::setMinBoxArea(float value)
        [DllImport(LIBNAME)]
        private static extern void ximgproc_EdgeBoxes_setMinBoxArea_10(IntPtr nativeObj, float value);

        // C++:  float cv::ximgproc::EdgeBoxes::getGamma()
        [DllImport(LIBNAME)]
        private static extern float ximgproc_EdgeBoxes_getGamma_10(IntPtr nativeObj);

        // C++:  void cv::ximgproc::EdgeBoxes::setGamma(float value)
        [DllImport(LIBNAME)]
        private static extern void ximgproc_EdgeBoxes_setGamma_10(IntPtr nativeObj, float value);

        // C++:  float cv::ximgproc::EdgeBoxes::getKappa()
        [DllImport(LIBNAME)]
        private static extern float ximgproc_EdgeBoxes_getKappa_10(IntPtr nativeObj);

        // C++:  void cv::ximgproc::EdgeBoxes::setKappa(float value)
        [DllImport(LIBNAME)]
        private static extern void ximgproc_EdgeBoxes_setKappa_10(IntPtr nativeObj, float value);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void ximgproc_EdgeBoxes_delete(IntPtr nativeObj);

    }
}
