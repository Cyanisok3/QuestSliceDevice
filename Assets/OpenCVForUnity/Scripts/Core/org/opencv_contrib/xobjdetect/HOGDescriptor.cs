
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.XobjdetectModule
{
    // C++: class HOGDescriptor
    /// <summary>
    ///  Implementation of HOG (Histogram of Oriented Gradients) descriptor and object detector.
    /// </summary>
    /// <remarks>
    ///  the HOG descriptor algorithm introduced by Navneet Dalal and Bill Triggs @cite Dalal2005 .
    ///  
    ///  useful links:
    ///  
    ///  https://hal.inria.fr/inria-00548512/document/
    ///  
    ///  https://en.wikipedia.org/wiki/Histogram_of_oriented_gradients
    ///  
    ///  https://software.intel.com/en-us/ipp-dev-reference-histogram-of-oriented-gradients-hog-descriptor
    ///  
    ///  http://www.learnopencv.com/histogram-of-oriented-gradients
    ///  
    ///  http://www.learnopencv.com/handwritten-digits-classification-an-opencv-c-python-tutorial
    /// </remarks>
    public partial class HOGDescriptor : DisposableOpenCVObject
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
                        xobjdetect_HOGDescriptor_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal HOGDescriptor(IntPtr addr) : base(addr)
        {

        }

        public IntPtr getNativeObjAddr()
        {
            return _nativeObj;
        }

        // internal usage only
        public static HOGDescriptor __fromPtr__(IntPtr addr)
        {
            return new HOGDescriptor(addr);
        }

        /// <summary>
        /// C++: enum <unnamed>
        /// </summary>
        public const int DEFAULT_NLEVELS = 64;

        /// <summary>
        /// C++: enum DescriptorStorageFormat (cv.HOGDescriptor.DescriptorStorageFormat)
        /// </summary>
        public const int DESCR_FORMAT_COL_BY_COL = 0;

        /// <summary>
        /// C++: enum DescriptorStorageFormat (cv.HOGDescriptor.DescriptorStorageFormat)
        /// </summary>
        public const int DESCR_FORMAT_ROW_BY_ROW = 1;

        /// <summary>
        /// C++: enum HistogramNormType (cv.HOGDescriptor.HistogramNormType)
        /// </summary>
        public const int L2Hys = 0;

        //
        // C++:   cv::HOGDescriptor::HOGDescriptor(Size _winSize = Size(64, 128), Size _blockSize = Size(16, 16), Size _blockStride = Size(8, 8), Size _cellSize = Size(8, 8), int _nbins = 9, int _derivAperture = 1, double _winSigma = -1, HOGDescriptor_HistogramNormType _histogramNormType = HOGDescriptor::L2Hys, double _L2HysThreshold = 0.2, bool _gammaCorrection = true, int _nlevels = HOGDescriptor::DEFAULT_NLEVELS, bool _signedGradient = false)
        //

        /// <summary>
        ///  Creates the HOG descriptor and detector with default parameters.
        /// </summary>
        /// <param name="_winSize">
        /// sets winSize with given value.
        /// </param>
        /// <param name="_blockSize">
        /// sets blockSize with given value.
        /// </param>
        /// <param name="_blockStride">
        /// sets blockStride with given value.
        /// </param>
        /// <param name="_cellSize">
        /// sets cellSize with given value.
        /// </param>
        /// <param name="_nbins">
        /// sets nbins with given value.
        /// </param>
        /// <param name="_derivAperture">
        /// sets derivAperture with given value.
        /// </param>
        /// <param name="_winSigma">
        /// sets winSigma with given value.
        /// </param>
        /// <param name="_histogramNormType">
        /// sets histogramNormType with given value.
        /// </param>
        /// <param name="_L2HysThreshold">
        /// sets L2HysThreshold with given value.
        /// </param>
        /// <param name="_gammaCorrection">
        /// sets gammaCorrection with given value.
        /// </param>
        /// <param name="_nlevels">
        /// sets nlevels with given value.
        /// </param>
        /// <param name="_signedGradient">
        /// sets signedGradient with given value.
        /// </param>
        public HOGDescriptor(Size _winSize, Size _blockSize, Size _blockStride, Size _cellSize, int _nbins, int _derivAperture, double _winSigma, int _histogramNormType, double _L2HysThreshold, bool _gammaCorrection, int _nlevels, bool _signedGradient)
        {

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(xobjdetect_HOGDescriptor_HOGDescriptor_10(_winSize.width, _winSize.height, _blockSize.width, _blockSize.height, _blockStride.width, _blockStride.height, _cellSize.width, _cellSize.height, _nbins, _derivAperture, _winSigma, _histogramNormType, _L2HysThreshold, _gammaCorrection, _nlevels, _signedGradient));

        }

        /// <summary>
        ///  Creates the HOG descriptor and detector with default parameters.
        /// </summary>
        /// <param name="_winSize">
        /// sets winSize with given value.
        /// </param>
        /// <param name="_blockSize">
        /// sets blockSize with given value.
        /// </param>
        /// <param name="_blockStride">
        /// sets blockStride with given value.
        /// </param>
        /// <param name="_cellSize">
        /// sets cellSize with given value.
        /// </param>
        /// <param name="_nbins">
        /// sets nbins with given value.
        /// </param>
        /// <param name="_derivAperture">
        /// sets derivAperture with given value.
        /// </param>
        /// <param name="_winSigma">
        /// sets winSigma with given value.
        /// </param>
        /// <param name="_histogramNormType">
        /// sets histogramNormType with given value.
        /// </param>
        /// <param name="_L2HysThreshold">
        /// sets L2HysThreshold with given value.
        /// </param>
        /// <param name="_gammaCorrection">
        /// sets gammaCorrection with given value.
        /// </param>
        /// <param name="_nlevels">
        /// sets nlevels with given value.
        /// </param>
        /// <param name="_signedGradient">
        /// sets signedGradient with given value.
        /// </param>
        public HOGDescriptor(Size _winSize, Size _blockSize, Size _blockStride, Size _cellSize, int _nbins, int _derivAperture, double _winSigma, int _histogramNormType, double _L2HysThreshold, bool _gammaCorrection, int _nlevels)
        {

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(xobjdetect_HOGDescriptor_HOGDescriptor_11(_winSize.width, _winSize.height, _blockSize.width, _blockSize.height, _blockStride.width, _blockStride.height, _cellSize.width, _cellSize.height, _nbins, _derivAperture, _winSigma, _histogramNormType, _L2HysThreshold, _gammaCorrection, _nlevels));

        }

        /// <summary>
        ///  Creates the HOG descriptor and detector with default parameters.
        /// </summary>
        /// <param name="_winSize">
        /// sets winSize with given value.
        /// </param>
        /// <param name="_blockSize">
        /// sets blockSize with given value.
        /// </param>
        /// <param name="_blockStride">
        /// sets blockStride with given value.
        /// </param>
        /// <param name="_cellSize">
        /// sets cellSize with given value.
        /// </param>
        /// <param name="_nbins">
        /// sets nbins with given value.
        /// </param>
        /// <param name="_derivAperture">
        /// sets derivAperture with given value.
        /// </param>
        /// <param name="_winSigma">
        /// sets winSigma with given value.
        /// </param>
        /// <param name="_histogramNormType">
        /// sets histogramNormType with given value.
        /// </param>
        /// <param name="_L2HysThreshold">
        /// sets L2HysThreshold with given value.
        /// </param>
        /// <param name="_gammaCorrection">
        /// sets gammaCorrection with given value.
        /// </param>
        /// <param name="_nlevels">
        /// sets nlevels with given value.
        /// </param>
        /// <param name="_signedGradient">
        /// sets signedGradient with given value.
        /// </param>
        public HOGDescriptor(Size _winSize, Size _blockSize, Size _blockStride, Size _cellSize, int _nbins, int _derivAperture, double _winSigma, int _histogramNormType, double _L2HysThreshold, bool _gammaCorrection)
        {

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(xobjdetect_HOGDescriptor_HOGDescriptor_12(_winSize.width, _winSize.height, _blockSize.width, _blockSize.height, _blockStride.width, _blockStride.height, _cellSize.width, _cellSize.height, _nbins, _derivAperture, _winSigma, _histogramNormType, _L2HysThreshold, _gammaCorrection));

        }

        /// <summary>
        ///  Creates the HOG descriptor and detector with default parameters.
        /// </summary>
        /// <param name="_winSize">
        /// sets winSize with given value.
        /// </param>
        /// <param name="_blockSize">
        /// sets blockSize with given value.
        /// </param>
        /// <param name="_blockStride">
        /// sets blockStride with given value.
        /// </param>
        /// <param name="_cellSize">
        /// sets cellSize with given value.
        /// </param>
        /// <param name="_nbins">
        /// sets nbins with given value.
        /// </param>
        /// <param name="_derivAperture">
        /// sets derivAperture with given value.
        /// </param>
        /// <param name="_winSigma">
        /// sets winSigma with given value.
        /// </param>
        /// <param name="_histogramNormType">
        /// sets histogramNormType with given value.
        /// </param>
        /// <param name="_L2HysThreshold">
        /// sets L2HysThreshold with given value.
        /// </param>
        /// <param name="_gammaCorrection">
        /// sets gammaCorrection with given value.
        /// </param>
        /// <param name="_nlevels">
        /// sets nlevels with given value.
        /// </param>
        /// <param name="_signedGradient">
        /// sets signedGradient with given value.
        /// </param>
        public HOGDescriptor(Size _winSize, Size _blockSize, Size _blockStride, Size _cellSize, int _nbins, int _derivAperture, double _winSigma, int _histogramNormType, double _L2HysThreshold)
        {

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(xobjdetect_HOGDescriptor_HOGDescriptor_13(_winSize.width, _winSize.height, _blockSize.width, _blockSize.height, _blockStride.width, _blockStride.height, _cellSize.width, _cellSize.height, _nbins, _derivAperture, _winSigma, _histogramNormType, _L2HysThreshold));

        }

        /// <summary>
        ///  Creates the HOG descriptor and detector with default parameters.
        /// </summary>
        /// <param name="_winSize">
        /// sets winSize with given value.
        /// </param>
        /// <param name="_blockSize">
        /// sets blockSize with given value.
        /// </param>
        /// <param name="_blockStride">
        /// sets blockStride with given value.
        /// </param>
        /// <param name="_cellSize">
        /// sets cellSize with given value.
        /// </param>
        /// <param name="_nbins">
        /// sets nbins with given value.
        /// </param>
        /// <param name="_derivAperture">
        /// sets derivAperture with given value.
        /// </param>
        /// <param name="_winSigma">
        /// sets winSigma with given value.
        /// </param>
        /// <param name="_histogramNormType">
        /// sets histogramNormType with given value.
        /// </param>
        /// <param name="_L2HysThreshold">
        /// sets L2HysThreshold with given value.
        /// </param>
        /// <param name="_gammaCorrection">
        /// sets gammaCorrection with given value.
        /// </param>
        /// <param name="_nlevels">
        /// sets nlevels with given value.
        /// </param>
        /// <param name="_signedGradient">
        /// sets signedGradient with given value.
        /// </param>
        public HOGDescriptor(Size _winSize, Size _blockSize, Size _blockStride, Size _cellSize, int _nbins, int _derivAperture, double _winSigma, int _histogramNormType)
        {

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(xobjdetect_HOGDescriptor_HOGDescriptor_14(_winSize.width, _winSize.height, _blockSize.width, _blockSize.height, _blockStride.width, _blockStride.height, _cellSize.width, _cellSize.height, _nbins, _derivAperture, _winSigma, _histogramNormType));

        }

        /// <summary>
        ///  Creates the HOG descriptor and detector with default parameters.
        /// </summary>
        /// <param name="_winSize">
        /// sets winSize with given value.
        /// </param>
        /// <param name="_blockSize">
        /// sets blockSize with given value.
        /// </param>
        /// <param name="_blockStride">
        /// sets blockStride with given value.
        /// </param>
        /// <param name="_cellSize">
        /// sets cellSize with given value.
        /// </param>
        /// <param name="_nbins">
        /// sets nbins with given value.
        /// </param>
        /// <param name="_derivAperture">
        /// sets derivAperture with given value.
        /// </param>
        /// <param name="_winSigma">
        /// sets winSigma with given value.
        /// </param>
        /// <param name="_histogramNormType">
        /// sets histogramNormType with given value.
        /// </param>
        /// <param name="_L2HysThreshold">
        /// sets L2HysThreshold with given value.
        /// </param>
        /// <param name="_gammaCorrection">
        /// sets gammaCorrection with given value.
        /// </param>
        /// <param name="_nlevels">
        /// sets nlevels with given value.
        /// </param>
        /// <param name="_signedGradient">
        /// sets signedGradient with given value.
        /// </param>
        public HOGDescriptor(Size _winSize, Size _blockSize, Size _blockStride, Size _cellSize, int _nbins, int _derivAperture, double _winSigma)
        {

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(xobjdetect_HOGDescriptor_HOGDescriptor_15(_winSize.width, _winSize.height, _blockSize.width, _blockSize.height, _blockStride.width, _blockStride.height, _cellSize.width, _cellSize.height, _nbins, _derivAperture, _winSigma));

        }

        /// <summary>
        ///  Creates the HOG descriptor and detector with default parameters.
        /// </summary>
        /// <param name="_winSize">
        /// sets winSize with given value.
        /// </param>
        /// <param name="_blockSize">
        /// sets blockSize with given value.
        /// </param>
        /// <param name="_blockStride">
        /// sets blockStride with given value.
        /// </param>
        /// <param name="_cellSize">
        /// sets cellSize with given value.
        /// </param>
        /// <param name="_nbins">
        /// sets nbins with given value.
        /// </param>
        /// <param name="_derivAperture">
        /// sets derivAperture with given value.
        /// </param>
        /// <param name="_winSigma">
        /// sets winSigma with given value.
        /// </param>
        /// <param name="_histogramNormType">
        /// sets histogramNormType with given value.
        /// </param>
        /// <param name="_L2HysThreshold">
        /// sets L2HysThreshold with given value.
        /// </param>
        /// <param name="_gammaCorrection">
        /// sets gammaCorrection with given value.
        /// </param>
        /// <param name="_nlevels">
        /// sets nlevels with given value.
        /// </param>
        /// <param name="_signedGradient">
        /// sets signedGradient with given value.
        /// </param>
        public HOGDescriptor(Size _winSize, Size _blockSize, Size _blockStride, Size _cellSize, int _nbins, int _derivAperture)
        {

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(xobjdetect_HOGDescriptor_HOGDescriptor_16(_winSize.width, _winSize.height, _blockSize.width, _blockSize.height, _blockStride.width, _blockStride.height, _cellSize.width, _cellSize.height, _nbins, _derivAperture));

        }

        /// <summary>
        ///  Creates the HOG descriptor and detector with default parameters.
        /// </summary>
        /// <param name="_winSize">
        /// sets winSize with given value.
        /// </param>
        /// <param name="_blockSize">
        /// sets blockSize with given value.
        /// </param>
        /// <param name="_blockStride">
        /// sets blockStride with given value.
        /// </param>
        /// <param name="_cellSize">
        /// sets cellSize with given value.
        /// </param>
        /// <param name="_nbins">
        /// sets nbins with given value.
        /// </param>
        /// <param name="_derivAperture">
        /// sets derivAperture with given value.
        /// </param>
        /// <param name="_winSigma">
        /// sets winSigma with given value.
        /// </param>
        /// <param name="_histogramNormType">
        /// sets histogramNormType with given value.
        /// </param>
        /// <param name="_L2HysThreshold">
        /// sets L2HysThreshold with given value.
        /// </param>
        /// <param name="_gammaCorrection">
        /// sets gammaCorrection with given value.
        /// </param>
        /// <param name="_nlevels">
        /// sets nlevels with given value.
        /// </param>
        /// <param name="_signedGradient">
        /// sets signedGradient with given value.
        /// </param>
        public HOGDescriptor(Size _winSize, Size _blockSize, Size _blockStride, Size _cellSize, int _nbins)
        {

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(xobjdetect_HOGDescriptor_HOGDescriptor_17(_winSize.width, _winSize.height, _blockSize.width, _blockSize.height, _blockStride.width, _blockStride.height, _cellSize.width, _cellSize.height, _nbins));

        }

        /// <summary>
        ///  Creates the HOG descriptor and detector with default parameters.
        /// </summary>
        /// <param name="_winSize">
        /// sets winSize with given value.
        /// </param>
        /// <param name="_blockSize">
        /// sets blockSize with given value.
        /// </param>
        /// <param name="_blockStride">
        /// sets blockStride with given value.
        /// </param>
        /// <param name="_cellSize">
        /// sets cellSize with given value.
        /// </param>
        /// <param name="_nbins">
        /// sets nbins with given value.
        /// </param>
        /// <param name="_derivAperture">
        /// sets derivAperture with given value.
        /// </param>
        /// <param name="_winSigma">
        /// sets winSigma with given value.
        /// </param>
        /// <param name="_histogramNormType">
        /// sets histogramNormType with given value.
        /// </param>
        /// <param name="_L2HysThreshold">
        /// sets L2HysThreshold with given value.
        /// </param>
        /// <param name="_gammaCorrection">
        /// sets gammaCorrection with given value.
        /// </param>
        /// <param name="_nlevels">
        /// sets nlevels with given value.
        /// </param>
        /// <param name="_signedGradient">
        /// sets signedGradient with given value.
        /// </param>
        public HOGDescriptor(Size _winSize, Size _blockSize, Size _blockStride, Size _cellSize)
        {

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(xobjdetect_HOGDescriptor_HOGDescriptor_18(_winSize.width, _winSize.height, _blockSize.width, _blockSize.height, _blockStride.width, _blockStride.height, _cellSize.width, _cellSize.height));

        }

        /// <summary>
        ///  Creates the HOG descriptor and detector with default parameters.
        /// </summary>
        /// <param name="_winSize">
        /// sets winSize with given value.
        /// </param>
        /// <param name="_blockSize">
        /// sets blockSize with given value.
        /// </param>
        /// <param name="_blockStride">
        /// sets blockStride with given value.
        /// </param>
        /// <param name="_cellSize">
        /// sets cellSize with given value.
        /// </param>
        /// <param name="_nbins">
        /// sets nbins with given value.
        /// </param>
        /// <param name="_derivAperture">
        /// sets derivAperture with given value.
        /// </param>
        /// <param name="_winSigma">
        /// sets winSigma with given value.
        /// </param>
        /// <param name="_histogramNormType">
        /// sets histogramNormType with given value.
        /// </param>
        /// <param name="_L2HysThreshold">
        /// sets L2HysThreshold with given value.
        /// </param>
        /// <param name="_gammaCorrection">
        /// sets gammaCorrection with given value.
        /// </param>
        /// <param name="_nlevels">
        /// sets nlevels with given value.
        /// </param>
        /// <param name="_signedGradient">
        /// sets signedGradient with given value.
        /// </param>
        public HOGDescriptor(Size _winSize, Size _blockSize, Size _blockStride)
        {

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(xobjdetect_HOGDescriptor_HOGDescriptor_19(_winSize.width, _winSize.height, _blockSize.width, _blockSize.height, _blockStride.width, _blockStride.height));

        }

        /// <summary>
        ///  Creates the HOG descriptor and detector with default parameters.
        /// </summary>
        /// <param name="_winSize">
        /// sets winSize with given value.
        /// </param>
        /// <param name="_blockSize">
        /// sets blockSize with given value.
        /// </param>
        /// <param name="_blockStride">
        /// sets blockStride with given value.
        /// </param>
        /// <param name="_cellSize">
        /// sets cellSize with given value.
        /// </param>
        /// <param name="_nbins">
        /// sets nbins with given value.
        /// </param>
        /// <param name="_derivAperture">
        /// sets derivAperture with given value.
        /// </param>
        /// <param name="_winSigma">
        /// sets winSigma with given value.
        /// </param>
        /// <param name="_histogramNormType">
        /// sets histogramNormType with given value.
        /// </param>
        /// <param name="_L2HysThreshold">
        /// sets L2HysThreshold with given value.
        /// </param>
        /// <param name="_gammaCorrection">
        /// sets gammaCorrection with given value.
        /// </param>
        /// <param name="_nlevels">
        /// sets nlevels with given value.
        /// </param>
        /// <param name="_signedGradient">
        /// sets signedGradient with given value.
        /// </param>
        public HOGDescriptor(Size _winSize, Size _blockSize)
        {

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(xobjdetect_HOGDescriptor_HOGDescriptor_110(_winSize.width, _winSize.height, _blockSize.width, _blockSize.height));

        }

        /// <summary>
        ///  Creates the HOG descriptor and detector with default parameters.
        /// </summary>
        /// <param name="_winSize">
        /// sets winSize with given value.
        /// </param>
        /// <param name="_blockSize">
        /// sets blockSize with given value.
        /// </param>
        /// <param name="_blockStride">
        /// sets blockStride with given value.
        /// </param>
        /// <param name="_cellSize">
        /// sets cellSize with given value.
        /// </param>
        /// <param name="_nbins">
        /// sets nbins with given value.
        /// </param>
        /// <param name="_derivAperture">
        /// sets derivAperture with given value.
        /// </param>
        /// <param name="_winSigma">
        /// sets winSigma with given value.
        /// </param>
        /// <param name="_histogramNormType">
        /// sets histogramNormType with given value.
        /// </param>
        /// <param name="_L2HysThreshold">
        /// sets L2HysThreshold with given value.
        /// </param>
        /// <param name="_gammaCorrection">
        /// sets gammaCorrection with given value.
        /// </param>
        /// <param name="_nlevels">
        /// sets nlevels with given value.
        /// </param>
        /// <param name="_signedGradient">
        /// sets signedGradient with given value.
        /// </param>
        public HOGDescriptor(Size _winSize)
        {

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(xobjdetect_HOGDescriptor_HOGDescriptor_111(_winSize.width, _winSize.height));

        }

        /// <summary>
        ///  Creates the HOG descriptor and detector with default parameters.
        /// </summary>
        /// <param name="_winSize">
        /// sets winSize with given value.
        /// </param>
        /// <param name="_blockSize">
        /// sets blockSize with given value.
        /// </param>
        /// <param name="_blockStride">
        /// sets blockStride with given value.
        /// </param>
        /// <param name="_cellSize">
        /// sets cellSize with given value.
        /// </param>
        /// <param name="_nbins">
        /// sets nbins with given value.
        /// </param>
        /// <param name="_derivAperture">
        /// sets derivAperture with given value.
        /// </param>
        /// <param name="_winSigma">
        /// sets winSigma with given value.
        /// </param>
        /// <param name="_histogramNormType">
        /// sets histogramNormType with given value.
        /// </param>
        /// <param name="_L2HysThreshold">
        /// sets L2HysThreshold with given value.
        /// </param>
        /// <param name="_gammaCorrection">
        /// sets gammaCorrection with given value.
        /// </param>
        /// <param name="_nlevels">
        /// sets nlevels with given value.
        /// </param>
        /// <param name="_signedGradient">
        /// sets signedGradient with given value.
        /// </param>
        public HOGDescriptor()
        {

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(xobjdetect_HOGDescriptor_HOGDescriptor_112());

        }

        //
        // C++:   cv::HOGDescriptor::HOGDescriptor(String filename)
        //

        /// <remarks>
        ///  @overload
        ///  
        ///      Creates the HOG descriptor and detector and loads HOGDescriptor parameters and coefficients for the linear SVM classifier from a file.
        /// </remarks>
        /// <param name="filename">
        /// The file name containing HOGDescriptor properties and coefficients for the linear SVM classifier.
        /// </param>
        public HOGDescriptor(string filename)
        {

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(xobjdetect_HOGDescriptor_HOGDescriptor_113(filename));

        }

        //
        // C++:  size_t cv::HOGDescriptor::getDescriptorSize()
        //

        /// <summary>
        ///  Returns the number of coefficients required for the classification.
        /// </summary>
        public long getDescriptorSize()
        {
            ThrowIfDisposed();

            return xobjdetect_HOGDescriptor_getDescriptorSize_10(_nativeObj);

        }

        //
        // C++:  bool cv::HOGDescriptor::checkDetectorSize()
        //

        /// <summary>
        ///  Checks if detector size equal to descriptor size.
        /// </summary>
        public bool checkDetectorSize()
        {
            ThrowIfDisposed();

            return xobjdetect_HOGDescriptor_checkDetectorSize_10(_nativeObj);

        }

        //
        // C++:  double cv::HOGDescriptor::getWinSigma()
        //

        /// <summary>
        ///  Returns winSigma value
        /// </summary>
        public double getWinSigma()
        {
            ThrowIfDisposed();

            return xobjdetect_HOGDescriptor_getWinSigma_10(_nativeObj);

        }

        //
        // C++:  void cv::HOGDescriptor::setSVMDetector(Mat svmdetector)
        //

        /// <summary>
        ///  Sets coefficients for the linear SVM classifier.
        /// </summary>
        /// <param name="svmdetector">
        /// coefficients for the linear SVM classifier.
        /// </param>
        public void setSVMDetector(Mat svmdetector)
        {
            ThrowIfDisposed();
            svmdetector?.ThrowIfDisposed();

            xobjdetect_HOGDescriptor_setSVMDetector_10(_nativeObj, svmdetector._nativeObj);

        }

        //
        // C++:  bool cv::HOGDescriptor::load(String filename, String objname = String())
        //

        /// <summary>
        ///  loads HOGDescriptor parameters and coefficients for the linear SVM classifier from a file
        /// </summary>
        /// <param name="filename">
        /// Name of the file to read.
        /// </param>
        /// <param name="objname">
        /// The optional name of the node to read (if empty, the first top-level node will be used).
        /// </param>
        public bool load(string filename, string objname)
        {
            ThrowIfDisposed();

            return xobjdetect_HOGDescriptor_load_10(_nativeObj, filename, objname);

        }

        /// <summary>
        ///  loads HOGDescriptor parameters and coefficients for the linear SVM classifier from a file
        /// </summary>
        /// <param name="filename">
        /// Name of the file to read.
        /// </param>
        /// <param name="objname">
        /// The optional name of the node to read (if empty, the first top-level node will be used).
        /// </param>
        public bool load(string filename)
        {
            ThrowIfDisposed();

            return xobjdetect_HOGDescriptor_load_11(_nativeObj, filename);

        }

        //
        // C++:  void cv::HOGDescriptor::save(String filename, String objname = String())
        //

        /// <summary>
        ///  saves HOGDescriptor parameters and coefficients for the linear SVM classifier to a file
        /// </summary>
        /// <param name="filename">
        /// File name
        /// </param>
        /// <param name="objname">
        /// Object name
        /// </param>
        public void save(string filename, string objname)
        {
            ThrowIfDisposed();

            xobjdetect_HOGDescriptor_save_10(_nativeObj, filename, objname);

        }

        /// <summary>
        ///  saves HOGDescriptor parameters and coefficients for the linear SVM classifier to a file
        /// </summary>
        /// <param name="filename">
        /// File name
        /// </param>
        /// <param name="objname">
        /// Object name
        /// </param>
        public void save(string filename)
        {
            ThrowIfDisposed();

            xobjdetect_HOGDescriptor_save_11(_nativeObj, filename);

        }

        //
        // C++:  void cv::HOGDescriptor::compute(Mat img, vector_float& descriptors, Size winStride = Size(), Size padding = Size(), vector_Point locations = std::vector<Point>())
        //

        /// <summary>
        ///  Computes HOG descriptors of given image.
        /// </summary>
        /// <param name="img">
        /// Matrix of the type CV_8U containing an image where HOG features will be calculated.
        /// </param>
        /// <param name="descriptors">
        /// Matrix of the type CV_32F
        /// </param>
        /// <param name="winStride">
        /// Window stride. It must be a multiple of block stride.
        /// </param>
        /// <param name="padding">
        /// Padding
        /// </param>
        /// <param name="locations">
        /// Vector of Point
        /// </param>
        public void compute(Mat img, MatOfFloat descriptors, Size winStride, Size padding, MatOfPoint locations)
        {
            ThrowIfDisposed();
            img?.ThrowIfDisposed();
            descriptors?.ThrowIfDisposed();
            locations?.ThrowIfDisposed();
            Mat descriptors_mat = descriptors;
            Mat locations_mat = locations;
            xobjdetect_HOGDescriptor_compute_10(_nativeObj, img._nativeObj, descriptors_mat._nativeObj, winStride.width, winStride.height, padding.width, padding.height, locations_mat._nativeObj);

        }

        /// <summary>
        ///  Computes HOG descriptors of given image.
        /// </summary>
        /// <param name="img">
        /// Matrix of the type CV_8U containing an image where HOG features will be calculated.
        /// </param>
        /// <param name="descriptors">
        /// Matrix of the type CV_32F
        /// </param>
        /// <param name="winStride">
        /// Window stride. It must be a multiple of block stride.
        /// </param>
        /// <param name="padding">
        /// Padding
        /// </param>
        /// <param name="locations">
        /// Vector of Point
        /// </param>
        public void compute(Mat img, MatOfFloat descriptors, Size winStride, Size padding)
        {
            ThrowIfDisposed();
            img?.ThrowIfDisposed();
            descriptors?.ThrowIfDisposed();
            Mat descriptors_mat = descriptors;
            xobjdetect_HOGDescriptor_compute_11(_nativeObj, img._nativeObj, descriptors_mat._nativeObj, winStride.width, winStride.height, padding.width, padding.height);

        }

        /// <summary>
        ///  Computes HOG descriptors of given image.
        /// </summary>
        /// <param name="img">
        /// Matrix of the type CV_8U containing an image where HOG features will be calculated.
        /// </param>
        /// <param name="descriptors">
        /// Matrix of the type CV_32F
        /// </param>
        /// <param name="winStride">
        /// Window stride. It must be a multiple of block stride.
        /// </param>
        /// <param name="padding">
        /// Padding
        /// </param>
        /// <param name="locations">
        /// Vector of Point
        /// </param>
        public void compute(Mat img, MatOfFloat descriptors, Size winStride)
        {
            ThrowIfDisposed();
            img?.ThrowIfDisposed();
            descriptors?.ThrowIfDisposed();
            Mat descriptors_mat = descriptors;
            xobjdetect_HOGDescriptor_compute_12(_nativeObj, img._nativeObj, descriptors_mat._nativeObj, winStride.width, winStride.height);

        }

        /// <summary>
        ///  Computes HOG descriptors of given image.
        /// </summary>
        /// <param name="img">
        /// Matrix of the type CV_8U containing an image where HOG features will be calculated.
        /// </param>
        /// <param name="descriptors">
        /// Matrix of the type CV_32F
        /// </param>
        /// <param name="winStride">
        /// Window stride. It must be a multiple of block stride.
        /// </param>
        /// <param name="padding">
        /// Padding
        /// </param>
        /// <param name="locations">
        /// Vector of Point
        /// </param>
        public void compute(Mat img, MatOfFloat descriptors)
        {
            ThrowIfDisposed();
            img?.ThrowIfDisposed();
            descriptors?.ThrowIfDisposed();
            Mat descriptors_mat = descriptors;
            xobjdetect_HOGDescriptor_compute_13(_nativeObj, img._nativeObj, descriptors_mat._nativeObj);

        }

        //
        // C++:  void cv::HOGDescriptor::detect(Mat img, vector_Point& foundLocations, vector_double& weights, double hitThreshold = 0, Size winStride = Size(), Size padding = Size(), vector_Point searchLocations = std::vector<Point>())
        //

        /// <summary>
        ///  Performs object detection without a multi-scale window.
        /// </summary>
        /// <param name="img">
        /// Matrix of the type CV_8U or CV_8UC3 containing an image where objects are detected.
        /// </param>
        /// <param name="foundLocations">
        /// Vector of point where each point contains left-top corner point of detected object boundaries.
        /// </param>
        /// <param name="weights">
        /// Vector that will contain confidence values for each detected object.
        /// </param>
        /// <param name="hitThreshold">
        /// Threshold for the distance between features and SVM classifying plane.
        ///      Usually it is 0 and should be specified in the detector coefficients (as the last free coefficient).
        ///      But if the free coefficient is omitted (which is allowed), you can specify it manually here.
        /// </param>
        /// <param name="winStride">
        /// Window stride. It must be a multiple of block stride.
        /// </param>
        /// <param name="padding">
        /// Padding
        /// </param>
        /// <param name="searchLocations">
        /// Vector of Point includes set of requested locations to be evaluated.
        /// </param>
        public void detect(Mat img, MatOfPoint foundLocations, MatOfDouble weights, double hitThreshold, Size winStride, Size padding, MatOfPoint searchLocations)
        {
            ThrowIfDisposed();
            img?.ThrowIfDisposed();
            foundLocations?.ThrowIfDisposed();
            weights?.ThrowIfDisposed();
            searchLocations?.ThrowIfDisposed();
            Mat foundLocations_mat = foundLocations;
            Mat weights_mat = weights;
            Mat searchLocations_mat = searchLocations;
            xobjdetect_HOGDescriptor_detect_10(_nativeObj, img._nativeObj, foundLocations_mat._nativeObj, weights_mat._nativeObj, hitThreshold, winStride.width, winStride.height, padding.width, padding.height, searchLocations_mat._nativeObj);

        }

        /// <summary>
        ///  Performs object detection without a multi-scale window.
        /// </summary>
        /// <param name="img">
        /// Matrix of the type CV_8U or CV_8UC3 containing an image where objects are detected.
        /// </param>
        /// <param name="foundLocations">
        /// Vector of point where each point contains left-top corner point of detected object boundaries.
        /// </param>
        /// <param name="weights">
        /// Vector that will contain confidence values for each detected object.
        /// </param>
        /// <param name="hitThreshold">
        /// Threshold for the distance between features and SVM classifying plane.
        ///      Usually it is 0 and should be specified in the detector coefficients (as the last free coefficient).
        ///      But if the free coefficient is omitted (which is allowed), you can specify it manually here.
        /// </param>
        /// <param name="winStride">
        /// Window stride. It must be a multiple of block stride.
        /// </param>
        /// <param name="padding">
        /// Padding
        /// </param>
        /// <param name="searchLocations">
        /// Vector of Point includes set of requested locations to be evaluated.
        /// </param>
        public void detect(Mat img, MatOfPoint foundLocations, MatOfDouble weights, double hitThreshold, Size winStride, Size padding)
        {
            ThrowIfDisposed();
            img?.ThrowIfDisposed();
            foundLocations?.ThrowIfDisposed();
            weights?.ThrowIfDisposed();
            Mat foundLocations_mat = foundLocations;
            Mat weights_mat = weights;
            xobjdetect_HOGDescriptor_detect_11(_nativeObj, img._nativeObj, foundLocations_mat._nativeObj, weights_mat._nativeObj, hitThreshold, winStride.width, winStride.height, padding.width, padding.height);

        }

        /// <summary>
        ///  Performs object detection without a multi-scale window.
        /// </summary>
        /// <param name="img">
        /// Matrix of the type CV_8U or CV_8UC3 containing an image where objects are detected.
        /// </param>
        /// <param name="foundLocations">
        /// Vector of point where each point contains left-top corner point of detected object boundaries.
        /// </param>
        /// <param name="weights">
        /// Vector that will contain confidence values for each detected object.
        /// </param>
        /// <param name="hitThreshold">
        /// Threshold for the distance between features and SVM classifying plane.
        ///      Usually it is 0 and should be specified in the detector coefficients (as the last free coefficient).
        ///      But if the free coefficient is omitted (which is allowed), you can specify it manually here.
        /// </param>
        /// <param name="winStride">
        /// Window stride. It must be a multiple of block stride.
        /// </param>
        /// <param name="padding">
        /// Padding
        /// </param>
        /// <param name="searchLocations">
        /// Vector of Point includes set of requested locations to be evaluated.
        /// </param>
        public void detect(Mat img, MatOfPoint foundLocations, MatOfDouble weights, double hitThreshold, Size winStride)
        {
            ThrowIfDisposed();
            img?.ThrowIfDisposed();
            foundLocations?.ThrowIfDisposed();
            weights?.ThrowIfDisposed();
            Mat foundLocations_mat = foundLocations;
            Mat weights_mat = weights;
            xobjdetect_HOGDescriptor_detect_12(_nativeObj, img._nativeObj, foundLocations_mat._nativeObj, weights_mat._nativeObj, hitThreshold, winStride.width, winStride.height);

        }

        /// <summary>
        ///  Performs object detection without a multi-scale window.
        /// </summary>
        /// <param name="img">
        /// Matrix of the type CV_8U or CV_8UC3 containing an image where objects are detected.
        /// </param>
        /// <param name="foundLocations">
        /// Vector of point where each point contains left-top corner point of detected object boundaries.
        /// </param>
        /// <param name="weights">
        /// Vector that will contain confidence values for each detected object.
        /// </param>
        /// <param name="hitThreshold">
        /// Threshold for the distance between features and SVM classifying plane.
        ///      Usually it is 0 and should be specified in the detector coefficients (as the last free coefficient).
        ///      But if the free coefficient is omitted (which is allowed), you can specify it manually here.
        /// </param>
        /// <param name="winStride">
        /// Window stride. It must be a multiple of block stride.
        /// </param>
        /// <param name="padding">
        /// Padding
        /// </param>
        /// <param name="searchLocations">
        /// Vector of Point includes set of requested locations to be evaluated.
        /// </param>
        public void detect(Mat img, MatOfPoint foundLocations, MatOfDouble weights, double hitThreshold)
        {
            ThrowIfDisposed();
            img?.ThrowIfDisposed();
            foundLocations?.ThrowIfDisposed();
            weights?.ThrowIfDisposed();
            Mat foundLocations_mat = foundLocations;
            Mat weights_mat = weights;
            xobjdetect_HOGDescriptor_detect_13(_nativeObj, img._nativeObj, foundLocations_mat._nativeObj, weights_mat._nativeObj, hitThreshold);

        }

        /// <summary>
        ///  Performs object detection without a multi-scale window.
        /// </summary>
        /// <param name="img">
        /// Matrix of the type CV_8U or CV_8UC3 containing an image where objects are detected.
        /// </param>
        /// <param name="foundLocations">
        /// Vector of point where each point contains left-top corner point of detected object boundaries.
        /// </param>
        /// <param name="weights">
        /// Vector that will contain confidence values for each detected object.
        /// </param>
        /// <param name="hitThreshold">
        /// Threshold for the distance between features and SVM classifying plane.
        ///      Usually it is 0 and should be specified in the detector coefficients (as the last free coefficient).
        ///      But if the free coefficient is omitted (which is allowed), you can specify it manually here.
        /// </param>
        /// <param name="winStride">
        /// Window stride. It must be a multiple of block stride.
        /// </param>
        /// <param name="padding">
        /// Padding
        /// </param>
        /// <param name="searchLocations">
        /// Vector of Point includes set of requested locations to be evaluated.
        /// </param>
        public void detect(Mat img, MatOfPoint foundLocations, MatOfDouble weights)
        {
            ThrowIfDisposed();
            img?.ThrowIfDisposed();
            foundLocations?.ThrowIfDisposed();
            weights?.ThrowIfDisposed();
            Mat foundLocations_mat = foundLocations;
            Mat weights_mat = weights;
            xobjdetect_HOGDescriptor_detect_14(_nativeObj, img._nativeObj, foundLocations_mat._nativeObj, weights_mat._nativeObj);

        }

        //
        // C++:  void cv::HOGDescriptor::detectMultiScale(Mat img, vector_Rect& foundLocations, vector_double& foundWeights, double hitThreshold = 0, Size winStride = Size(), Size padding = Size(), double scale = 1.05, double groupThreshold = 2.0, bool useMeanshiftGrouping = false)
        //

        /// <summary>
        ///  Detects objects of different sizes in the input image. The detected objects are returned as a list
        ///      of rectangles.
        /// </summary>
        /// <param name="img">
        /// Matrix of the type CV_8U or CV_8UC3 containing an image where objects are detected.
        /// </param>
        /// <param name="foundLocations">
        /// Vector of rectangles where each rectangle contains the detected object.
        /// </param>
        /// <param name="foundWeights">
        /// Vector that will contain confidence values for each detected object.
        /// </param>
        /// <param name="hitThreshold">
        /// Threshold for the distance between features and SVM classifying plane.
        ///      Usually it is 0 and should be specified in the detector coefficients (as the last free coefficient).
        ///      But if the free coefficient is omitted (which is allowed), you can specify it manually here.
        /// </param>
        /// <param name="winStride">
        /// Window stride. It must be a multiple of block stride.
        /// </param>
        /// <param name="padding">
        /// Padding
        /// </param>
        /// <param name="scale">
        /// Coefficient of the detection window increase.
        /// </param>
        /// <param name="groupThreshold">
        /// Coefficient to regulate the similarity threshold. When detected, some objects can be covered
        ///      by many rectangles. 0 means not to perform grouping.
        /// </param>
        /// <param name="useMeanshiftGrouping">
        /// indicates grouping algorithm
        /// </param>
        public void detectMultiScale(Mat img, MatOfRect foundLocations, MatOfDouble foundWeights, double hitThreshold, Size winStride, Size padding, double scale, double groupThreshold, bool useMeanshiftGrouping)
        {
            ThrowIfDisposed();
            img?.ThrowIfDisposed();
            foundLocations?.ThrowIfDisposed();
            foundWeights?.ThrowIfDisposed();
            Mat foundLocations_mat = foundLocations;
            Mat foundWeights_mat = foundWeights;
            xobjdetect_HOGDescriptor_detectMultiScale_10(_nativeObj, img._nativeObj, foundLocations_mat._nativeObj, foundWeights_mat._nativeObj, hitThreshold, winStride.width, winStride.height, padding.width, padding.height, scale, groupThreshold, useMeanshiftGrouping);

        }

        /// <summary>
        ///  Detects objects of different sizes in the input image. The detected objects are returned as a list
        ///      of rectangles.
        /// </summary>
        /// <param name="img">
        /// Matrix of the type CV_8U or CV_8UC3 containing an image where objects are detected.
        /// </param>
        /// <param name="foundLocations">
        /// Vector of rectangles where each rectangle contains the detected object.
        /// </param>
        /// <param name="foundWeights">
        /// Vector that will contain confidence values for each detected object.
        /// </param>
        /// <param name="hitThreshold">
        /// Threshold for the distance between features and SVM classifying plane.
        ///      Usually it is 0 and should be specified in the detector coefficients (as the last free coefficient).
        ///      But if the free coefficient is omitted (which is allowed), you can specify it manually here.
        /// </param>
        /// <param name="winStride">
        /// Window stride. It must be a multiple of block stride.
        /// </param>
        /// <param name="padding">
        /// Padding
        /// </param>
        /// <param name="scale">
        /// Coefficient of the detection window increase.
        /// </param>
        /// <param name="groupThreshold">
        /// Coefficient to regulate the similarity threshold. When detected, some objects can be covered
        ///      by many rectangles. 0 means not to perform grouping.
        /// </param>
        /// <param name="useMeanshiftGrouping">
        /// indicates grouping algorithm
        /// </param>
        public void detectMultiScale(Mat img, MatOfRect foundLocations, MatOfDouble foundWeights, double hitThreshold, Size winStride, Size padding, double scale, double groupThreshold)
        {
            ThrowIfDisposed();
            img?.ThrowIfDisposed();
            foundLocations?.ThrowIfDisposed();
            foundWeights?.ThrowIfDisposed();
            Mat foundLocations_mat = foundLocations;
            Mat foundWeights_mat = foundWeights;
            xobjdetect_HOGDescriptor_detectMultiScale_11(_nativeObj, img._nativeObj, foundLocations_mat._nativeObj, foundWeights_mat._nativeObj, hitThreshold, winStride.width, winStride.height, padding.width, padding.height, scale, groupThreshold);

        }

        /// <summary>
        ///  Detects objects of different sizes in the input image. The detected objects are returned as a list
        ///      of rectangles.
        /// </summary>
        /// <param name="img">
        /// Matrix of the type CV_8U or CV_8UC3 containing an image where objects are detected.
        /// </param>
        /// <param name="foundLocations">
        /// Vector of rectangles where each rectangle contains the detected object.
        /// </param>
        /// <param name="foundWeights">
        /// Vector that will contain confidence values for each detected object.
        /// </param>
        /// <param name="hitThreshold">
        /// Threshold for the distance between features and SVM classifying plane.
        ///      Usually it is 0 and should be specified in the detector coefficients (as the last free coefficient).
        ///      But if the free coefficient is omitted (which is allowed), you can specify it manually here.
        /// </param>
        /// <param name="winStride">
        /// Window stride. It must be a multiple of block stride.
        /// </param>
        /// <param name="padding">
        /// Padding
        /// </param>
        /// <param name="scale">
        /// Coefficient of the detection window increase.
        /// </param>
        /// <param name="groupThreshold">
        /// Coefficient to regulate the similarity threshold. When detected, some objects can be covered
        ///      by many rectangles. 0 means not to perform grouping.
        /// </param>
        /// <param name="useMeanshiftGrouping">
        /// indicates grouping algorithm
        /// </param>
        public void detectMultiScale(Mat img, MatOfRect foundLocations, MatOfDouble foundWeights, double hitThreshold, Size winStride, Size padding, double scale)
        {
            ThrowIfDisposed();
            img?.ThrowIfDisposed();
            foundLocations?.ThrowIfDisposed();
            foundWeights?.ThrowIfDisposed();
            Mat foundLocations_mat = foundLocations;
            Mat foundWeights_mat = foundWeights;
            xobjdetect_HOGDescriptor_detectMultiScale_12(_nativeObj, img._nativeObj, foundLocations_mat._nativeObj, foundWeights_mat._nativeObj, hitThreshold, winStride.width, winStride.height, padding.width, padding.height, scale);

        }

        /// <summary>
        ///  Detects objects of different sizes in the input image. The detected objects are returned as a list
        ///      of rectangles.
        /// </summary>
        /// <param name="img">
        /// Matrix of the type CV_8U or CV_8UC3 containing an image where objects are detected.
        /// </param>
        /// <param name="foundLocations">
        /// Vector of rectangles where each rectangle contains the detected object.
        /// </param>
        /// <param name="foundWeights">
        /// Vector that will contain confidence values for each detected object.
        /// </param>
        /// <param name="hitThreshold">
        /// Threshold for the distance between features and SVM classifying plane.
        ///      Usually it is 0 and should be specified in the detector coefficients (as the last free coefficient).
        ///      But if the free coefficient is omitted (which is allowed), you can specify it manually here.
        /// </param>
        /// <param name="winStride">
        /// Window stride. It must be a multiple of block stride.
        /// </param>
        /// <param name="padding">
        /// Padding
        /// </param>
        /// <param name="scale">
        /// Coefficient of the detection window increase.
        /// </param>
        /// <param name="groupThreshold">
        /// Coefficient to regulate the similarity threshold. When detected, some objects can be covered
        ///      by many rectangles. 0 means not to perform grouping.
        /// </param>
        /// <param name="useMeanshiftGrouping">
        /// indicates grouping algorithm
        /// </param>
        public void detectMultiScale(Mat img, MatOfRect foundLocations, MatOfDouble foundWeights, double hitThreshold, Size winStride, Size padding)
        {
            ThrowIfDisposed();
            img?.ThrowIfDisposed();
            foundLocations?.ThrowIfDisposed();
            foundWeights?.ThrowIfDisposed();
            Mat foundLocations_mat = foundLocations;
            Mat foundWeights_mat = foundWeights;
            xobjdetect_HOGDescriptor_detectMultiScale_13(_nativeObj, img._nativeObj, foundLocations_mat._nativeObj, foundWeights_mat._nativeObj, hitThreshold, winStride.width, winStride.height, padding.width, padding.height);

        }

        /// <summary>
        ///  Detects objects of different sizes in the input image. The detected objects are returned as a list
        ///      of rectangles.
        /// </summary>
        /// <param name="img">
        /// Matrix of the type CV_8U or CV_8UC3 containing an image where objects are detected.
        /// </param>
        /// <param name="foundLocations">
        /// Vector of rectangles where each rectangle contains the detected object.
        /// </param>
        /// <param name="foundWeights">
        /// Vector that will contain confidence values for each detected object.
        /// </param>
        /// <param name="hitThreshold">
        /// Threshold for the distance between features and SVM classifying plane.
        ///      Usually it is 0 and should be specified in the detector coefficients (as the last free coefficient).
        ///      But if the free coefficient is omitted (which is allowed), you can specify it manually here.
        /// </param>
        /// <param name="winStride">
        /// Window stride. It must be a multiple of block stride.
        /// </param>
        /// <param name="padding">
        /// Padding
        /// </param>
        /// <param name="scale">
        /// Coefficient of the detection window increase.
        /// </param>
        /// <param name="groupThreshold">
        /// Coefficient to regulate the similarity threshold. When detected, some objects can be covered
        ///      by many rectangles. 0 means not to perform grouping.
        /// </param>
        /// <param name="useMeanshiftGrouping">
        /// indicates grouping algorithm
        /// </param>
        public void detectMultiScale(Mat img, MatOfRect foundLocations, MatOfDouble foundWeights, double hitThreshold, Size winStride)
        {
            ThrowIfDisposed();
            img?.ThrowIfDisposed();
            foundLocations?.ThrowIfDisposed();
            foundWeights?.ThrowIfDisposed();
            Mat foundLocations_mat = foundLocations;
            Mat foundWeights_mat = foundWeights;
            xobjdetect_HOGDescriptor_detectMultiScale_14(_nativeObj, img._nativeObj, foundLocations_mat._nativeObj, foundWeights_mat._nativeObj, hitThreshold, winStride.width, winStride.height);

        }

        /// <summary>
        ///  Detects objects of different sizes in the input image. The detected objects are returned as a list
        ///      of rectangles.
        /// </summary>
        /// <param name="img">
        /// Matrix of the type CV_8U or CV_8UC3 containing an image where objects are detected.
        /// </param>
        /// <param name="foundLocations">
        /// Vector of rectangles where each rectangle contains the detected object.
        /// </param>
        /// <param name="foundWeights">
        /// Vector that will contain confidence values for each detected object.
        /// </param>
        /// <param name="hitThreshold">
        /// Threshold for the distance between features and SVM classifying plane.
        ///      Usually it is 0 and should be specified in the detector coefficients (as the last free coefficient).
        ///      But if the free coefficient is omitted (which is allowed), you can specify it manually here.
        /// </param>
        /// <param name="winStride">
        /// Window stride. It must be a multiple of block stride.
        /// </param>
        /// <param name="padding">
        /// Padding
        /// </param>
        /// <param name="scale">
        /// Coefficient of the detection window increase.
        /// </param>
        /// <param name="groupThreshold">
        /// Coefficient to regulate the similarity threshold. When detected, some objects can be covered
        ///      by many rectangles. 0 means not to perform grouping.
        /// </param>
        /// <param name="useMeanshiftGrouping">
        /// indicates grouping algorithm
        /// </param>
        public void detectMultiScale(Mat img, MatOfRect foundLocations, MatOfDouble foundWeights, double hitThreshold)
        {
            ThrowIfDisposed();
            img?.ThrowIfDisposed();
            foundLocations?.ThrowIfDisposed();
            foundWeights?.ThrowIfDisposed();
            Mat foundLocations_mat = foundLocations;
            Mat foundWeights_mat = foundWeights;
            xobjdetect_HOGDescriptor_detectMultiScale_15(_nativeObj, img._nativeObj, foundLocations_mat._nativeObj, foundWeights_mat._nativeObj, hitThreshold);

        }

        /// <summary>
        ///  Detects objects of different sizes in the input image. The detected objects are returned as a list
        ///      of rectangles.
        /// </summary>
        /// <param name="img">
        /// Matrix of the type CV_8U or CV_8UC3 containing an image where objects are detected.
        /// </param>
        /// <param name="foundLocations">
        /// Vector of rectangles where each rectangle contains the detected object.
        /// </param>
        /// <param name="foundWeights">
        /// Vector that will contain confidence values for each detected object.
        /// </param>
        /// <param name="hitThreshold">
        /// Threshold for the distance between features and SVM classifying plane.
        ///      Usually it is 0 and should be specified in the detector coefficients (as the last free coefficient).
        ///      But if the free coefficient is omitted (which is allowed), you can specify it manually here.
        /// </param>
        /// <param name="winStride">
        /// Window stride. It must be a multiple of block stride.
        /// </param>
        /// <param name="padding">
        /// Padding
        /// </param>
        /// <param name="scale">
        /// Coefficient of the detection window increase.
        /// </param>
        /// <param name="groupThreshold">
        /// Coefficient to regulate the similarity threshold. When detected, some objects can be covered
        ///      by many rectangles. 0 means not to perform grouping.
        /// </param>
        /// <param name="useMeanshiftGrouping">
        /// indicates grouping algorithm
        /// </param>
        public void detectMultiScale(Mat img, MatOfRect foundLocations, MatOfDouble foundWeights)
        {
            ThrowIfDisposed();
            img?.ThrowIfDisposed();
            foundLocations?.ThrowIfDisposed();
            foundWeights?.ThrowIfDisposed();
            Mat foundLocations_mat = foundLocations;
            Mat foundWeights_mat = foundWeights;
            xobjdetect_HOGDescriptor_detectMultiScale_16(_nativeObj, img._nativeObj, foundLocations_mat._nativeObj, foundWeights_mat._nativeObj);

        }

        //
        // C++:  void cv::HOGDescriptor::computeGradient(Mat img, Mat& grad, Mat& angleOfs, Size paddingTL = Size(), Size paddingBR = Size())
        //

        /// <summary>
        ///   Computes gradients and quantized gradient orientations.
        /// </summary>
        /// <param name="img">
        /// Matrix contains the image to be computed
        /// </param>
        /// <param name="grad">
        /// Matrix of type CV_32FC2 contains computed gradients
        /// </param>
        /// <param name="angleOfs">
        /// Matrix of type CV_8UC2 contains quantized gradient orientations
        /// </param>
        /// <param name="paddingTL">
        /// Padding from top-left
        /// </param>
        /// <param name="paddingBR">
        /// Padding from bottom-right
        /// </param>
        public void computeGradient(Mat img, Mat grad, Mat angleOfs, Size paddingTL, Size paddingBR)
        {
            ThrowIfDisposed();
            img?.ThrowIfDisposed();
            grad?.ThrowIfDisposed();
            angleOfs?.ThrowIfDisposed();

            xobjdetect_HOGDescriptor_computeGradient_10(_nativeObj, img._nativeObj, grad._nativeObj, angleOfs._nativeObj, paddingTL.width, paddingTL.height, paddingBR.width, paddingBR.height);

        }

        /// <summary>
        ///   Computes gradients and quantized gradient orientations.
        /// </summary>
        /// <param name="img">
        /// Matrix contains the image to be computed
        /// </param>
        /// <param name="grad">
        /// Matrix of type CV_32FC2 contains computed gradients
        /// </param>
        /// <param name="angleOfs">
        /// Matrix of type CV_8UC2 contains quantized gradient orientations
        /// </param>
        /// <param name="paddingTL">
        /// Padding from top-left
        /// </param>
        /// <param name="paddingBR">
        /// Padding from bottom-right
        /// </param>
        public void computeGradient(Mat img, Mat grad, Mat angleOfs, Size paddingTL)
        {
            ThrowIfDisposed();
            img?.ThrowIfDisposed();
            grad?.ThrowIfDisposed();
            angleOfs?.ThrowIfDisposed();

            xobjdetect_HOGDescriptor_computeGradient_11(_nativeObj, img._nativeObj, grad._nativeObj, angleOfs._nativeObj, paddingTL.width, paddingTL.height);

        }

        /// <summary>
        ///   Computes gradients and quantized gradient orientations.
        /// </summary>
        /// <param name="img">
        /// Matrix contains the image to be computed
        /// </param>
        /// <param name="grad">
        /// Matrix of type CV_32FC2 contains computed gradients
        /// </param>
        /// <param name="angleOfs">
        /// Matrix of type CV_8UC2 contains quantized gradient orientations
        /// </param>
        /// <param name="paddingTL">
        /// Padding from top-left
        /// </param>
        /// <param name="paddingBR">
        /// Padding from bottom-right
        /// </param>
        public void computeGradient(Mat img, Mat grad, Mat angleOfs)
        {
            ThrowIfDisposed();
            img?.ThrowIfDisposed();
            grad?.ThrowIfDisposed();
            angleOfs?.ThrowIfDisposed();

            xobjdetect_HOGDescriptor_computeGradient_12(_nativeObj, img._nativeObj, grad._nativeObj, angleOfs._nativeObj);

        }

        //
        // C++: static vector_float cv::HOGDescriptor::getDefaultPeopleDetector()
        //

        /// <summary>
        ///  Returns coefficients of the classifier trained for people detection (for 64x128 windows).
        /// </summary>
        public static MatOfFloat getDefaultPeopleDetector()
        {

            return MatOfFloat.fromNativeAddr(DisposableObject.ThrowIfNullIntPtr(xobjdetect_HOGDescriptor_getDefaultPeopleDetector_10()));

        }

        //
        // C++: static vector_float cv::HOGDescriptor::getDaimlerPeopleDetector()
        //

        /// <summary>
        ///  Returns coefficients of the classifier trained for people detection (for 48x96 windows).
        /// </summary>
        public static MatOfFloat getDaimlerPeopleDetector()
        {

            return MatOfFloat.fromNativeAddr(DisposableObject.ThrowIfNullIntPtr(xobjdetect_HOGDescriptor_getDaimlerPeopleDetector_10()));

        }

        //
        // C++: Size HOGDescriptor::winSize
        //

        public Size get_winSize()
        {
            ThrowIfDisposed();

            double[] tmpArray = new double[2];
            xobjdetect_HOGDescriptor_get_1winSize_10(_nativeObj, tmpArray);
            Size retVal = new Size(tmpArray);

            return retVal;
        }

        //
        // C++: Size HOGDescriptor::blockSize
        //

        public Size get_blockSize()
        {
            ThrowIfDisposed();

            double[] tmpArray = new double[2];
            xobjdetect_HOGDescriptor_get_1blockSize_10(_nativeObj, tmpArray);
            Size retVal = new Size(tmpArray);

            return retVal;
        }

        //
        // C++: Size HOGDescriptor::blockStride
        //

        public Size get_blockStride()
        {
            ThrowIfDisposed();

            double[] tmpArray = new double[2];
            xobjdetect_HOGDescriptor_get_1blockStride_10(_nativeObj, tmpArray);
            Size retVal = new Size(tmpArray);

            return retVal;
        }

        //
        // C++: Size HOGDescriptor::cellSize
        //

        public Size get_cellSize()
        {
            ThrowIfDisposed();

            double[] tmpArray = new double[2];
            xobjdetect_HOGDescriptor_get_1cellSize_10(_nativeObj, tmpArray);
            Size retVal = new Size(tmpArray);

            return retVal;
        }

        //
        // C++: int HOGDescriptor::nbins
        //

        public int get_nbins()
        {
            ThrowIfDisposed();

            return xobjdetect_HOGDescriptor_get_1nbins_10(_nativeObj);

        }

        //
        // C++: int HOGDescriptor::derivAperture
        //

        public int get_derivAperture()
        {
            ThrowIfDisposed();

            return xobjdetect_HOGDescriptor_get_1derivAperture_10(_nativeObj);

        }

        //
        // C++: double HOGDescriptor::winSigma
        //

        public double get_winSigma()
        {
            ThrowIfDisposed();

            return xobjdetect_HOGDescriptor_get_1winSigma_10(_nativeObj);

        }

        //
        // C++: HOGDescriptor_HistogramNormType HOGDescriptor::histogramNormType
        //

        public int get_histogramNormType()
        {
            ThrowIfDisposed();

            return xobjdetect_HOGDescriptor_get_1histogramNormType_10(_nativeObj);

        }

        //
        // C++: double HOGDescriptor::L2HysThreshold
        //

        public double get_L2HysThreshold()
        {
            ThrowIfDisposed();

            return xobjdetect_HOGDescriptor_get_1L2HysThreshold_10(_nativeObj);

        }

        //
        // C++: bool HOGDescriptor::gammaCorrection
        //

        public bool get_gammaCorrection()
        {
            ThrowIfDisposed();

            return xobjdetect_HOGDescriptor_get_1gammaCorrection_10(_nativeObj);

        }

        //
        // C++: vector_float HOGDescriptor::svmDetector
        //

        public MatOfFloat get_svmDetector()
        {
            ThrowIfDisposed();

            return MatOfFloat.fromNativeAddr(DisposableObject.ThrowIfNullIntPtr(xobjdetect_HOGDescriptor_get_1svmDetector_10(_nativeObj)));

        }

        //
        // C++: int HOGDescriptor::nlevels
        //

        public int get_nlevels()
        {
            ThrowIfDisposed();

            return xobjdetect_HOGDescriptor_get_1nlevels_10(_nativeObj);

        }

        //
        // C++: bool HOGDescriptor::signedGradient
        //

        public bool get_signedGradient()
        {
            ThrowIfDisposed();

            return xobjdetect_HOGDescriptor_get_1signedGradient_10(_nativeObj);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:   cv::HOGDescriptor::HOGDescriptor(Size _winSize = Size(64, 128), Size _blockSize = Size(16, 16), Size _blockStride = Size(8, 8), Size _cellSize = Size(8, 8), int _nbins = 9, int _derivAperture = 1, double _winSigma = -1, HOGDescriptor_HistogramNormType _histogramNormType = HOGDescriptor::L2Hys, double _L2HysThreshold = 0.2, bool _gammaCorrection = true, int _nlevels = HOGDescriptor::DEFAULT_NLEVELS, bool _signedGradient = false)
        [DllImport(LIBNAME)]
        private static extern IntPtr xobjdetect_HOGDescriptor_HOGDescriptor_10(double _winSize_width, double _winSize_height, double _blockSize_width, double _blockSize_height, double _blockStride_width, double _blockStride_height, double _cellSize_width, double _cellSize_height, int _nbins, int _derivAperture, double _winSigma, int _histogramNormType, double _L2HysThreshold, [MarshalAs(UnmanagedType.U1)] bool _gammaCorrection, int _nlevels, [MarshalAs(UnmanagedType.U1)] bool _signedGradient);
        [DllImport(LIBNAME)]
        private static extern IntPtr xobjdetect_HOGDescriptor_HOGDescriptor_11(double _winSize_width, double _winSize_height, double _blockSize_width, double _blockSize_height, double _blockStride_width, double _blockStride_height, double _cellSize_width, double _cellSize_height, int _nbins, int _derivAperture, double _winSigma, int _histogramNormType, double _L2HysThreshold, [MarshalAs(UnmanagedType.U1)] bool _gammaCorrection, int _nlevels);
        [DllImport(LIBNAME)]
        private static extern IntPtr xobjdetect_HOGDescriptor_HOGDescriptor_12(double _winSize_width, double _winSize_height, double _blockSize_width, double _blockSize_height, double _blockStride_width, double _blockStride_height, double _cellSize_width, double _cellSize_height, int _nbins, int _derivAperture, double _winSigma, int _histogramNormType, double _L2HysThreshold, [MarshalAs(UnmanagedType.U1)] bool _gammaCorrection);
        [DllImport(LIBNAME)]
        private static extern IntPtr xobjdetect_HOGDescriptor_HOGDescriptor_13(double _winSize_width, double _winSize_height, double _blockSize_width, double _blockSize_height, double _blockStride_width, double _blockStride_height, double _cellSize_width, double _cellSize_height, int _nbins, int _derivAperture, double _winSigma, int _histogramNormType, double _L2HysThreshold);
        [DllImport(LIBNAME)]
        private static extern IntPtr xobjdetect_HOGDescriptor_HOGDescriptor_14(double _winSize_width, double _winSize_height, double _blockSize_width, double _blockSize_height, double _blockStride_width, double _blockStride_height, double _cellSize_width, double _cellSize_height, int _nbins, int _derivAperture, double _winSigma, int _histogramNormType);
        [DllImport(LIBNAME)]
        private static extern IntPtr xobjdetect_HOGDescriptor_HOGDescriptor_15(double _winSize_width, double _winSize_height, double _blockSize_width, double _blockSize_height, double _blockStride_width, double _blockStride_height, double _cellSize_width, double _cellSize_height, int _nbins, int _derivAperture, double _winSigma);
        [DllImport(LIBNAME)]
        private static extern IntPtr xobjdetect_HOGDescriptor_HOGDescriptor_16(double _winSize_width, double _winSize_height, double _blockSize_width, double _blockSize_height, double _blockStride_width, double _blockStride_height, double _cellSize_width, double _cellSize_height, int _nbins, int _derivAperture);
        [DllImport(LIBNAME)]
        private static extern IntPtr xobjdetect_HOGDescriptor_HOGDescriptor_17(double _winSize_width, double _winSize_height, double _blockSize_width, double _blockSize_height, double _blockStride_width, double _blockStride_height, double _cellSize_width, double _cellSize_height, int _nbins);
        [DllImport(LIBNAME)]
        private static extern IntPtr xobjdetect_HOGDescriptor_HOGDescriptor_18(double _winSize_width, double _winSize_height, double _blockSize_width, double _blockSize_height, double _blockStride_width, double _blockStride_height, double _cellSize_width, double _cellSize_height);
        [DllImport(LIBNAME)]
        private static extern IntPtr xobjdetect_HOGDescriptor_HOGDescriptor_19(double _winSize_width, double _winSize_height, double _blockSize_width, double _blockSize_height, double _blockStride_width, double _blockStride_height);
        [DllImport(LIBNAME)]
        private static extern IntPtr xobjdetect_HOGDescriptor_HOGDescriptor_110(double _winSize_width, double _winSize_height, double _blockSize_width, double _blockSize_height);
        [DllImport(LIBNAME)]
        private static extern IntPtr xobjdetect_HOGDescriptor_HOGDescriptor_111(double _winSize_width, double _winSize_height);
        [DllImport(LIBNAME)]
        private static extern IntPtr xobjdetect_HOGDescriptor_HOGDescriptor_112();

        // C++:   cv::HOGDescriptor::HOGDescriptor(String filename)
        [DllImport(LIBNAME)]
        private static extern IntPtr xobjdetect_HOGDescriptor_HOGDescriptor_113(string filename);

        // C++:  size_t cv::HOGDescriptor::getDescriptorSize()
        [DllImport(LIBNAME)]
        private static extern long xobjdetect_HOGDescriptor_getDescriptorSize_10(IntPtr nativeObj);

        // C++:  bool cv::HOGDescriptor::checkDetectorSize()
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool xobjdetect_HOGDescriptor_checkDetectorSize_10(IntPtr nativeObj);

        // C++:  double cv::HOGDescriptor::getWinSigma()
        [DllImport(LIBNAME)]
        private static extern double xobjdetect_HOGDescriptor_getWinSigma_10(IntPtr nativeObj);

        // C++:  void cv::HOGDescriptor::setSVMDetector(Mat svmdetector)
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_HOGDescriptor_setSVMDetector_10(IntPtr nativeObj, IntPtr svmdetector_nativeObj);

        // C++:  bool cv::HOGDescriptor::load(String filename, String objname = String())
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool xobjdetect_HOGDescriptor_load_10(IntPtr nativeObj, string filename, string objname);
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool xobjdetect_HOGDescriptor_load_11(IntPtr nativeObj, string filename);

        // C++:  void cv::HOGDescriptor::save(String filename, String objname = String())
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_HOGDescriptor_save_10(IntPtr nativeObj, string filename, string objname);
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_HOGDescriptor_save_11(IntPtr nativeObj, string filename);

        // C++:  void cv::HOGDescriptor::compute(Mat img, vector_float& descriptors, Size winStride = Size(), Size padding = Size(), vector_Point locations = std::vector<Point>())
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_HOGDescriptor_compute_10(IntPtr nativeObj, IntPtr img_nativeObj, IntPtr descriptors_mat_nativeObj, double winStride_width, double winStride_height, double padding_width, double padding_height, IntPtr locations_mat_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_HOGDescriptor_compute_11(IntPtr nativeObj, IntPtr img_nativeObj, IntPtr descriptors_mat_nativeObj, double winStride_width, double winStride_height, double padding_width, double padding_height);
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_HOGDescriptor_compute_12(IntPtr nativeObj, IntPtr img_nativeObj, IntPtr descriptors_mat_nativeObj, double winStride_width, double winStride_height);
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_HOGDescriptor_compute_13(IntPtr nativeObj, IntPtr img_nativeObj, IntPtr descriptors_mat_nativeObj);

        // C++:  void cv::HOGDescriptor::detect(Mat img, vector_Point& foundLocations, vector_double& weights, double hitThreshold = 0, Size winStride = Size(), Size padding = Size(), vector_Point searchLocations = std::vector<Point>())
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_HOGDescriptor_detect_10(IntPtr nativeObj, IntPtr img_nativeObj, IntPtr foundLocations_mat_nativeObj, IntPtr weights_mat_nativeObj, double hitThreshold, double winStride_width, double winStride_height, double padding_width, double padding_height, IntPtr searchLocations_mat_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_HOGDescriptor_detect_11(IntPtr nativeObj, IntPtr img_nativeObj, IntPtr foundLocations_mat_nativeObj, IntPtr weights_mat_nativeObj, double hitThreshold, double winStride_width, double winStride_height, double padding_width, double padding_height);
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_HOGDescriptor_detect_12(IntPtr nativeObj, IntPtr img_nativeObj, IntPtr foundLocations_mat_nativeObj, IntPtr weights_mat_nativeObj, double hitThreshold, double winStride_width, double winStride_height);
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_HOGDescriptor_detect_13(IntPtr nativeObj, IntPtr img_nativeObj, IntPtr foundLocations_mat_nativeObj, IntPtr weights_mat_nativeObj, double hitThreshold);
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_HOGDescriptor_detect_14(IntPtr nativeObj, IntPtr img_nativeObj, IntPtr foundLocations_mat_nativeObj, IntPtr weights_mat_nativeObj);

        // C++:  void cv::HOGDescriptor::detectMultiScale(Mat img, vector_Rect& foundLocations, vector_double& foundWeights, double hitThreshold = 0, Size winStride = Size(), Size padding = Size(), double scale = 1.05, double groupThreshold = 2.0, bool useMeanshiftGrouping = false)
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_HOGDescriptor_detectMultiScale_10(IntPtr nativeObj, IntPtr img_nativeObj, IntPtr foundLocations_mat_nativeObj, IntPtr foundWeights_mat_nativeObj, double hitThreshold, double winStride_width, double winStride_height, double padding_width, double padding_height, double scale, double groupThreshold, [MarshalAs(UnmanagedType.U1)] bool useMeanshiftGrouping);
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_HOGDescriptor_detectMultiScale_11(IntPtr nativeObj, IntPtr img_nativeObj, IntPtr foundLocations_mat_nativeObj, IntPtr foundWeights_mat_nativeObj, double hitThreshold, double winStride_width, double winStride_height, double padding_width, double padding_height, double scale, double groupThreshold);
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_HOGDescriptor_detectMultiScale_12(IntPtr nativeObj, IntPtr img_nativeObj, IntPtr foundLocations_mat_nativeObj, IntPtr foundWeights_mat_nativeObj, double hitThreshold, double winStride_width, double winStride_height, double padding_width, double padding_height, double scale);
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_HOGDescriptor_detectMultiScale_13(IntPtr nativeObj, IntPtr img_nativeObj, IntPtr foundLocations_mat_nativeObj, IntPtr foundWeights_mat_nativeObj, double hitThreshold, double winStride_width, double winStride_height, double padding_width, double padding_height);
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_HOGDescriptor_detectMultiScale_14(IntPtr nativeObj, IntPtr img_nativeObj, IntPtr foundLocations_mat_nativeObj, IntPtr foundWeights_mat_nativeObj, double hitThreshold, double winStride_width, double winStride_height);
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_HOGDescriptor_detectMultiScale_15(IntPtr nativeObj, IntPtr img_nativeObj, IntPtr foundLocations_mat_nativeObj, IntPtr foundWeights_mat_nativeObj, double hitThreshold);
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_HOGDescriptor_detectMultiScale_16(IntPtr nativeObj, IntPtr img_nativeObj, IntPtr foundLocations_mat_nativeObj, IntPtr foundWeights_mat_nativeObj);

        // C++:  void cv::HOGDescriptor::computeGradient(Mat img, Mat& grad, Mat& angleOfs, Size paddingTL = Size(), Size paddingBR = Size())
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_HOGDescriptor_computeGradient_10(IntPtr nativeObj, IntPtr img_nativeObj, IntPtr grad_nativeObj, IntPtr angleOfs_nativeObj, double paddingTL_width, double paddingTL_height, double paddingBR_width, double paddingBR_height);
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_HOGDescriptor_computeGradient_11(IntPtr nativeObj, IntPtr img_nativeObj, IntPtr grad_nativeObj, IntPtr angleOfs_nativeObj, double paddingTL_width, double paddingTL_height);
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_HOGDescriptor_computeGradient_12(IntPtr nativeObj, IntPtr img_nativeObj, IntPtr grad_nativeObj, IntPtr angleOfs_nativeObj);

        // C++: static vector_float cv::HOGDescriptor::getDefaultPeopleDetector()
        [DllImport(LIBNAME)]
        private static extern IntPtr xobjdetect_HOGDescriptor_getDefaultPeopleDetector_10();

        // C++: static vector_float cv::HOGDescriptor::getDaimlerPeopleDetector()
        [DllImport(LIBNAME)]
        private static extern IntPtr xobjdetect_HOGDescriptor_getDaimlerPeopleDetector_10();

        // C++: Size HOGDescriptor::winSize
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_HOGDescriptor_get_1winSize_10(IntPtr nativeObj, double[] retVal);

        // C++: Size HOGDescriptor::blockSize
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_HOGDescriptor_get_1blockSize_10(IntPtr nativeObj, double[] retVal);

        // C++: Size HOGDescriptor::blockStride
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_HOGDescriptor_get_1blockStride_10(IntPtr nativeObj, double[] retVal);

        // C++: Size HOGDescriptor::cellSize
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_HOGDescriptor_get_1cellSize_10(IntPtr nativeObj, double[] retVal);

        // C++: int HOGDescriptor::nbins
        [DllImport(LIBNAME)]
        private static extern int xobjdetect_HOGDescriptor_get_1nbins_10(IntPtr nativeObj);

        // C++: int HOGDescriptor::derivAperture
        [DllImport(LIBNAME)]
        private static extern int xobjdetect_HOGDescriptor_get_1derivAperture_10(IntPtr nativeObj);

        // C++: double HOGDescriptor::winSigma
        [DllImport(LIBNAME)]
        private static extern double xobjdetect_HOGDescriptor_get_1winSigma_10(IntPtr nativeObj);

        // C++: HOGDescriptor_HistogramNormType HOGDescriptor::histogramNormType
        [DllImport(LIBNAME)]
        private static extern int xobjdetect_HOGDescriptor_get_1histogramNormType_10(IntPtr nativeObj);

        // C++: double HOGDescriptor::L2HysThreshold
        [DllImport(LIBNAME)]
        private static extern double xobjdetect_HOGDescriptor_get_1L2HysThreshold_10(IntPtr nativeObj);

        // C++: bool HOGDescriptor::gammaCorrection
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool xobjdetect_HOGDescriptor_get_1gammaCorrection_10(IntPtr nativeObj);

        // C++: vector_float HOGDescriptor::svmDetector
        [DllImport(LIBNAME)]
        private static extern IntPtr xobjdetect_HOGDescriptor_get_1svmDetector_10(IntPtr nativeObj);

        // C++: int HOGDescriptor::nlevels
        [DllImport(LIBNAME)]
        private static extern int xobjdetect_HOGDescriptor_get_1nlevels_10(IntPtr nativeObj);

        // C++: bool HOGDescriptor::signedGradient
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool xobjdetect_HOGDescriptor_get_1signedGradient_10(IntPtr nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void xobjdetect_HOGDescriptor_delete(IntPtr nativeObj);

    }
}
