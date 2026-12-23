
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.PhotoModule
{
    // C++: class ColorCorrectionModel
    /// <summary>
    ///  Core class of ccm model
    /// </summary>
    /// <remarks>
    ///  Produce a ColorCorrectionModel instance for inference
    /// </remarks>
    public class ColorCorrectionModel : DisposableOpenCVObject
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
                        photo_ColorCorrectionModel_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal ColorCorrectionModel(IntPtr addr) : base(addr)
        {

        }

        public IntPtr getNativeObjAddr()
        {
            return _nativeObj;
        }

        // internal usage only
        public static ColorCorrectionModel __fromPtr__(IntPtr addr)
        {
            return new ColorCorrectionModel(addr);
        }

        //
        // C++:   cv::ccm::ColorCorrectionModel::ColorCorrectionModel()
        //

        public ColorCorrectionModel()
        {

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(photo_ColorCorrectionModel_ColorCorrectionModel_10());

        }

        //
        // C++:   cv::ccm::ColorCorrectionModel::ColorCorrectionModel(Mat src, int constColor)
        //

        /// <summary>
        ///  Color Correction Model
        /// </summary>
        /// <remarks>
        ///          Supported list of color cards:
        ///          - @ref COLORCHECKER_MACBETH, the Macbeth ColorChecker
        ///          - @ref COLORCHECKER_VINYL, the DKK ColorChecker
        ///          - @ref COLORCHECKER_DIGITAL_SG, the DigitalSG ColorChecker with 140 squares
        /// </remarks>
        /// <param name="src">
        /// detected colors of ColorChecker patches;
        ///                      the color type is RGB not BGR, and the color values are in [0, 1];
        /// </param>
        /// <param name="constColor">
        /// the Built-in color card
        /// </param>
        public ColorCorrectionModel(Mat src, int constColor)
        {
            src?.ThrowIfDisposed();

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(photo_ColorCorrectionModel_ColorCorrectionModel_11(src._nativeObj, constColor));

        }

        //
        // C++:   cv::ccm::ColorCorrectionModel::ColorCorrectionModel(Mat src, Mat colors, ColorSpace refColorSpace)
        //

        // Unknown type 'ColorSpace' (I), skipping the function

        //
        // C++:   cv::ccm::ColorCorrectionModel::ColorCorrectionModel(Mat src, Mat colors, ColorSpace refColorSpace, Mat coloredPatchesMask)
        //

        // Unknown type 'ColorSpace' (I), skipping the function

        //
        // C++:  void cv::ccm::ColorCorrectionModel::setColorSpace(ColorSpace cs)
        //

        // Unknown type 'ColorSpace' (I), skipping the function

        //
        // C++:  void cv::ccm::ColorCorrectionModel::setCcmType(CcmType ccmType)
        //

        // Unknown type 'CcmType' (I), skipping the function

        //
        // C++:  void cv::ccm::ColorCorrectionModel::setDistance(DistanceType distance)
        //

        // Unknown type 'DistanceType' (I), skipping the function

        //
        // C++:  void cv::ccm::ColorCorrectionModel::setLinearization(LinearizationType linearizationType)
        //

        // Unknown type 'LinearizationType' (I), skipping the function

        //
        // C++:  void cv::ccm::ColorCorrectionModel::setLinearizationGamma(double gamma)
        //

        /// <summary>
        ///  set Gamma
        /// </summary>
        /// <remarks>
        ///      @note only valid when linear is set to "gamma";
        /// </remarks>
        /// <param name="gamma">
        /// the gamma value of gamma correction;
        ///                   default: 2.2;
        /// </param>
        public void setLinearizationGamma(double gamma)
        {
            ThrowIfDisposed();

            photo_ColorCorrectionModel_setLinearizationGamma_10(_nativeObj, gamma);

        }

        //
        // C++:  void cv::ccm::ColorCorrectionModel::setLinearizationDegree(int deg)
        //

        /// <summary>
        ///  set degree
        ///          @note only valid when linear is set to
        ///          - @ref LINEARIZATION_COLORPOLYFIT
        ///          - @ref LINEARIZATION_GRAYPOLYFIT
        ///          - @ref LINEARIZATION_COLORLOGPOLYFIT
        ///          - @ref LINEARIZATION_GRAYLOGPOLYFIT
        /// </summary>
        /// <param name="deg">
        /// the degree of linearization polynomial
        ///              default: 3
        /// </param>
        public void setLinearizationDegree(int deg)
        {
            ThrowIfDisposed();

            photo_ColorCorrectionModel_setLinearizationDegree_10(_nativeObj, deg);

        }

        //
        // C++:  void cv::ccm::ColorCorrectionModel::setSaturatedThreshold(double lower, double upper)
        //

        /// <summary>
        ///  set SaturatedThreshold.
        ///                  The colors in the closed interval [lower, upper] are reserved to participate
        ///                  in the calculation of the loss function and initialization parameters
        /// </summary>
        /// <param name="lower">
        /// the lower threshold to determine saturation;
        ///                  default: 0;
        /// </param>
        /// <param name="upper">
        /// the upper threshold to determine saturation;
        ///                  default: 0
        /// </param>
        public void setSaturatedThreshold(double lower, double upper)
        {
            ThrowIfDisposed();

            photo_ColorCorrectionModel_setSaturatedThreshold_10(_nativeObj, lower, upper);

        }

        //
        // C++:  void cv::ccm::ColorCorrectionModel::setWeightsList(Mat weightsList)
        //

        /// <summary>
        ///  set WeightsList
        /// </summary>
        /// <param name="weightsList">
        /// the list of weight of each color;
        ///                          default: empty array
        /// </param>
        public void setWeightsList(Mat weightsList)
        {
            ThrowIfDisposed();
            weightsList?.ThrowIfDisposed();

            photo_ColorCorrectionModel_setWeightsList_10(_nativeObj, weightsList._nativeObj);

        }

        //
        // C++:  void cv::ccm::ColorCorrectionModel::setWeightCoeff(double weightsCoeff)
        //

        /// <summary>
        ///  set WeightCoeff
        /// </summary>
        /// <param name="weightsCoeff">
        /// the exponent number of L* component of the reference color in CIE Lab color space;
        ///                           default: 0
        /// </param>
        public void setWeightCoeff(double weightsCoeff)
        {
            ThrowIfDisposed();

            photo_ColorCorrectionModel_setWeightCoeff_10(_nativeObj, weightsCoeff);

        }

        //
        // C++:  void cv::ccm::ColorCorrectionModel::setInitialMethod(InitialMethodType initialMethodType)
        //

        // Unknown type 'InitialMethodType' (I), skipping the function

        //
        // C++:  void cv::ccm::ColorCorrectionModel::setMaxCount(int maxCount)
        //

        /// <summary>
        ///  set MaxCount
        /// </summary>
        /// <param name="maxCount">
        /// used in MinProblemSolver-DownhillSolver;
        ///          Terminal criteria to the algorithm;
        ///                       default: 5000;
        /// </param>
        public void setMaxCount(int maxCount)
        {
            ThrowIfDisposed();

            photo_ColorCorrectionModel_setMaxCount_10(_nativeObj, maxCount);

        }

        //
        // C++:  void cv::ccm::ColorCorrectionModel::setEpsilon(double epsilon)
        //

        /// <summary>
        ///  set Epsilon
        /// </summary>
        /// <param name="epsilon">
        /// used in MinProblemSolver-DownhillSolver;
        ///          Terminal criteria to the algorithm;
        ///                     default: 1e-4;
        /// </param>
        public void setEpsilon(double epsilon)
        {
            ThrowIfDisposed();

            photo_ColorCorrectionModel_setEpsilon_10(_nativeObj, epsilon);

        }

        //
        // C++:  void cv::ccm::ColorCorrectionModel::setRGB(bool rgb)
        //

        /// <summary>
        ///  Set whether the input image is in RGB color space
        /// </summary>
        /// <param name="rgb">
        /// If true, the model expects input images in RGB format.
        ///                   If false, input is assumed to be in BGR (default).
        /// </param>
        public void setRGB(bool rgb)
        {
            ThrowIfDisposed();

            photo_ColorCorrectionModel_setRGB_10(_nativeObj, rgb);

        }

        //
        // C++:  Mat cv::ccm::ColorCorrectionModel::compute()
        //

        /// <summary>
        ///  make color correction
        /// </summary>
        public Mat compute()
        {
            ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(photo_ColorCorrectionModel_compute_10(_nativeObj)));

        }

        //
        // C++:  Mat cv::ccm::ColorCorrectionModel::getColorCorrectionMatrix()
        //

        public Mat getColorCorrectionMatrix()
        {
            ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(photo_ColorCorrectionModel_getColorCorrectionMatrix_10(_nativeObj)));

        }

        //
        // C++:  double cv::ccm::ColorCorrectionModel::getLoss()
        //

        public double getLoss()
        {
            ThrowIfDisposed();

            return photo_ColorCorrectionModel_getLoss_10(_nativeObj);

        }

        //
        // C++:  Mat cv::ccm::ColorCorrectionModel::getSrcLinearRGB()
        //

        public Mat getSrcLinearRGB()
        {
            ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(photo_ColorCorrectionModel_getSrcLinearRGB_10(_nativeObj)));

        }

        //
        // C++:  Mat cv::ccm::ColorCorrectionModel::getRefLinearRGB()
        //

        public Mat getRefLinearRGB()
        {
            ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(photo_ColorCorrectionModel_getRefLinearRGB_10(_nativeObj)));

        }

        //
        // C++:  Mat cv::ccm::ColorCorrectionModel::getMask()
        //

        public Mat getMask()
        {
            ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(photo_ColorCorrectionModel_getMask_10(_nativeObj)));

        }

        //
        // C++:  Mat cv::ccm::ColorCorrectionModel::getWeights()
        //

        public Mat getWeights()
        {
            ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(photo_ColorCorrectionModel_getWeights_10(_nativeObj)));

        }

        //
        // C++:  void cv::ccm::ColorCorrectionModel::correctImage(Mat src, Mat& dst, bool islinear = false)
        //

        /// <summary>
        ///  Applies color correction to the input image using a fitted color correction matrix.
        /// </summary>
        /// <remarks>
        ///         The conventional ranges for R, G, and B channel values are:
        ///       -   0 to 255 for CV_8U images
        ///       -   0 to 65535 for CV_16U images
        ///       -   0 to 1 for CV_32F images
        /// </remarks>
        /// <param name="src">
        /// Input 8-bit, 16-bit unsigned or 32-bit float 3-channel image..
        /// </param>
        /// <param name="dst">
        /// Output image of the same size and datatype as src.
        /// </param>
        /// <param name="islinear">
        /// default false.
        /// </param>
        public void correctImage(Mat src, Mat dst, bool islinear)
        {
            ThrowIfDisposed();
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            photo_ColorCorrectionModel_correctImage_10(_nativeObj, src._nativeObj, dst._nativeObj, islinear);

        }

        /// <summary>
        ///  Applies color correction to the input image using a fitted color correction matrix.
        /// </summary>
        /// <remarks>
        ///         The conventional ranges for R, G, and B channel values are:
        ///       -   0 to 255 for CV_8U images
        ///       -   0 to 65535 for CV_16U images
        ///       -   0 to 1 for CV_32F images
        /// </remarks>
        /// <param name="src">
        /// Input 8-bit, 16-bit unsigned or 32-bit float 3-channel image..
        /// </param>
        /// <param name="dst">
        /// Output image of the same size and datatype as src.
        /// </param>
        /// <param name="islinear">
        /// default false.
        /// </param>
        public void correctImage(Mat src, Mat dst)
        {
            ThrowIfDisposed();
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            photo_ColorCorrectionModel_correctImage_11(_nativeObj, src._nativeObj, dst._nativeObj);

        }

        //
        // C++:  void cv::ccm::ColorCorrectionModel::write(FileStorage fs)
        //

        // Unknown type 'FileStorage' (I), skipping the function

        //
        // C++:  void cv::ccm::ColorCorrectionModel::read(FileNode node)
        //

        // Unknown type 'FileNode' (I), skipping the function

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:   cv::ccm::ColorCorrectionModel::ColorCorrectionModel()
        [DllImport(LIBNAME)]
        private static extern IntPtr photo_ColorCorrectionModel_ColorCorrectionModel_10();

        // C++:   cv::ccm::ColorCorrectionModel::ColorCorrectionModel(Mat src, int constColor)
        [DllImport(LIBNAME)]
        private static extern IntPtr photo_ColorCorrectionModel_ColorCorrectionModel_11(IntPtr src_nativeObj, int constColor);

        // C++:  void cv::ccm::ColorCorrectionModel::setLinearizationGamma(double gamma)
        [DllImport(LIBNAME)]
        private static extern void photo_ColorCorrectionModel_setLinearizationGamma_10(IntPtr nativeObj, double gamma);

        // C++:  void cv::ccm::ColorCorrectionModel::setLinearizationDegree(int deg)
        [DllImport(LIBNAME)]
        private static extern void photo_ColorCorrectionModel_setLinearizationDegree_10(IntPtr nativeObj, int deg);

        // C++:  void cv::ccm::ColorCorrectionModel::setSaturatedThreshold(double lower, double upper)
        [DllImport(LIBNAME)]
        private static extern void photo_ColorCorrectionModel_setSaturatedThreshold_10(IntPtr nativeObj, double lower, double upper);

        // C++:  void cv::ccm::ColorCorrectionModel::setWeightsList(Mat weightsList)
        [DllImport(LIBNAME)]
        private static extern void photo_ColorCorrectionModel_setWeightsList_10(IntPtr nativeObj, IntPtr weightsList_nativeObj);

        // C++:  void cv::ccm::ColorCorrectionModel::setWeightCoeff(double weightsCoeff)
        [DllImport(LIBNAME)]
        private static extern void photo_ColorCorrectionModel_setWeightCoeff_10(IntPtr nativeObj, double weightsCoeff);

        // C++:  void cv::ccm::ColorCorrectionModel::setMaxCount(int maxCount)
        [DllImport(LIBNAME)]
        private static extern void photo_ColorCorrectionModel_setMaxCount_10(IntPtr nativeObj, int maxCount);

        // C++:  void cv::ccm::ColorCorrectionModel::setEpsilon(double epsilon)
        [DllImport(LIBNAME)]
        private static extern void photo_ColorCorrectionModel_setEpsilon_10(IntPtr nativeObj, double epsilon);

        // C++:  void cv::ccm::ColorCorrectionModel::setRGB(bool rgb)
        [DllImport(LIBNAME)]
        private static extern void photo_ColorCorrectionModel_setRGB_10(IntPtr nativeObj, [MarshalAs(UnmanagedType.U1)] bool rgb);

        // C++:  Mat cv::ccm::ColorCorrectionModel::compute()
        [DllImport(LIBNAME)]
        private static extern IntPtr photo_ColorCorrectionModel_compute_10(IntPtr nativeObj);

        // C++:  Mat cv::ccm::ColorCorrectionModel::getColorCorrectionMatrix()
        [DllImport(LIBNAME)]
        private static extern IntPtr photo_ColorCorrectionModel_getColorCorrectionMatrix_10(IntPtr nativeObj);

        // C++:  double cv::ccm::ColorCorrectionModel::getLoss()
        [DllImport(LIBNAME)]
        private static extern double photo_ColorCorrectionModel_getLoss_10(IntPtr nativeObj);

        // C++:  Mat cv::ccm::ColorCorrectionModel::getSrcLinearRGB()
        [DllImport(LIBNAME)]
        private static extern IntPtr photo_ColorCorrectionModel_getSrcLinearRGB_10(IntPtr nativeObj);

        // C++:  Mat cv::ccm::ColorCorrectionModel::getRefLinearRGB()
        [DllImport(LIBNAME)]
        private static extern IntPtr photo_ColorCorrectionModel_getRefLinearRGB_10(IntPtr nativeObj);

        // C++:  Mat cv::ccm::ColorCorrectionModel::getMask()
        [DllImport(LIBNAME)]
        private static extern IntPtr photo_ColorCorrectionModel_getMask_10(IntPtr nativeObj);

        // C++:  Mat cv::ccm::ColorCorrectionModel::getWeights()
        [DllImport(LIBNAME)]
        private static extern IntPtr photo_ColorCorrectionModel_getWeights_10(IntPtr nativeObj);

        // C++:  void cv::ccm::ColorCorrectionModel::correctImage(Mat src, Mat& dst, bool islinear = false)
        [DllImport(LIBNAME)]
        private static extern void photo_ColorCorrectionModel_correctImage_10(IntPtr nativeObj, IntPtr src_nativeObj, IntPtr dst_nativeObj, [MarshalAs(UnmanagedType.U1)] bool islinear);
        [DllImport(LIBNAME)]
        private static extern void photo_ColorCorrectionModel_correctImage_11(IntPtr nativeObj, IntPtr src_nativeObj, IntPtr dst_nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void photo_ColorCorrectionModel_delete(IntPtr nativeObj);

    }
}
