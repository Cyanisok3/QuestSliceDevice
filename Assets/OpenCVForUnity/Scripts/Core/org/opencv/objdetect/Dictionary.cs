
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
    // C++: class Dictionary
    /// <summary>
    ///  Dictionary is a set of unique ArUco markers of the same size
    /// </summary>
    /// <remarks>
    ///     `bytesList` storing as 2-dimensions Mat with 4-th channels (CV_8UC4 type was used) and contains the marker codewords where:
    ///     - bytesList.rows is the dictionary size
    ///     - each marker is encoded using `nbytes = ceil(markerSize*markerSize/8.)` bytes
    ///     - each row contains all 4 rotations of the marker, so its length is `4*nbytes`
    ///     - the byte order in the bytesList[i] row:
    ///     `//bytes without rotation/bytes with rotation 1/bytes with rotation 2/bytes with rotation 3//`
    ///     So `bytesList.ptr(i)[k*nbytes + j]` is the j-th byte of i-th marker, in its k-th rotation.
    ///     @note Python bindings generate matrix with shape of bytesList `dictionary_size x nbytes x 4`,
    ///     but it should be indexed like C++ version. Python example for j-th byte of i-th marker, in its k-th rotation:
    ///     `aruco_dict.bytesList[id].ravel()[k*nbytes + j]`
    /// </remarks>
    public class Dictionary : DisposableOpenCVObject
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
                        objdetect_Dictionary_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal Dictionary(IntPtr addr) : base(addr)
        {

        }

        public IntPtr getNativeObjAddr()
        {
            return _nativeObj;
        }

        // internal usage only
        public static Dictionary __fromPtr__(IntPtr addr)
        {
            return new Dictionary(addr);
        }

        //
        // C++:   cv::aruco::Dictionary::Dictionary()
        //

        public Dictionary()
        {

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(objdetect_Dictionary_Dictionary_10());

        }

        //
        // C++:   cv::aruco::Dictionary::Dictionary(Mat bytesList, int _markerSize, int maxcorr = 0)
        //

        /// <summary>
        ///  Basic ArUco dictionary constructor
        /// </summary>
        /// <param name="bytesList">
        /// bits for all ArUco markers in dictionary see memory layout in the class description
        /// </param>
        /// <param name="_markerSize">
        /// ArUco marker size in units
        /// </param>
        /// <param name="maxcorr">
        /// maximum number of bits that can be corrected
        /// </param>
        public Dictionary(Mat bytesList, int _markerSize, int maxcorr)
        {
            bytesList?.ThrowIfDisposed();

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(objdetect_Dictionary_Dictionary_11(bytesList._nativeObj, _markerSize, maxcorr));

        }

        /// <summary>
        ///  Basic ArUco dictionary constructor
        /// </summary>
        /// <param name="bytesList">
        /// bits for all ArUco markers in dictionary see memory layout in the class description
        /// </param>
        /// <param name="_markerSize">
        /// ArUco marker size in units
        /// </param>
        /// <param name="maxcorr">
        /// maximum number of bits that can be corrected
        /// </param>
        public Dictionary(Mat bytesList, int _markerSize)
        {
            bytesList?.ThrowIfDisposed();

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(objdetect_Dictionary_Dictionary_12(bytesList._nativeObj, _markerSize));

        }

        //
        // C++:  bool cv::aruco::Dictionary::readDictionary(FileNode fn)
        //

        // Unknown type 'FileNode' (I), skipping the function

        //
        // C++:  void cv::aruco::Dictionary::writeDictionary(FileStorage fs, String name = String())
        //

        // Unknown type 'FileStorage' (I), skipping the function

        //
        // C++:  bool cv::aruco::Dictionary::identify(Mat onlyBits, int& idx, int& rotation, double maxCorrectionRate)
        //

        /// <summary>
        ///  Given a matrix of bits. Returns whether if marker is identified or not.
        /// </summary>
        /// <remarks>
        ///         Returns reference to the marker id in the dictionary (if any) and its rotation.
        /// </remarks>
        public bool identify(Mat onlyBits, int[] idx, int[] rotation, double maxCorrectionRate)
        {
            ThrowIfDisposed();
            onlyBits?.ThrowIfDisposed();
            double[] idx_out = new double[1];
            double[] rotation_out = new double[1];
            bool retVal = objdetect_Dictionary_identify_10(_nativeObj, onlyBits._nativeObj, idx_out, rotation_out, maxCorrectionRate);
            if (idx != null)
            {
                idx[0] = (int)idx_out[0];
            }

            if (rotation != null)
            {
                rotation[0] = (int)rotation_out[0];
            }

            return retVal;
        }

        //
        // C++:  bool cv::aruco::Dictionary::identify(Mat onlyCellPixelRatio, int& idx, int& rotation, double maxCorrectionRate, float validBitIdThreshold)
        //

        /// <summary>
        ///  Given a matrix of pixel ratio ranging from 0 to 1. Returns whether the marker is identified or not.
        /// </summary>
        /// <remarks>
        ///         Returns reference to the marker id in the dictionary (if any) and its rotation.
        /// </remarks>
        public bool identify(Mat onlyCellPixelRatio, int[] idx, int[] rotation, double maxCorrectionRate, float validBitIdThreshold)
        {
            ThrowIfDisposed();
            onlyCellPixelRatio?.ThrowIfDisposed();
            double[] idx_out = new double[1];
            double[] rotation_out = new double[1];
            bool retVal = objdetect_Dictionary_identify_11(_nativeObj, onlyCellPixelRatio._nativeObj, idx_out, rotation_out, maxCorrectionRate, validBitIdThreshold);
            if (idx != null)
            {
                idx[0] = (int)idx_out[0];
            }

            if (rotation != null)
            {
                rotation[0] = (int)rotation_out[0];
            }

            return retVal;
        }

        //
        // C++:  int cv::aruco::Dictionary::getDistanceToId(Mat bits, int id, bool allRotations = true)
        //

        /// <summary>
        ///  Returns Hamming distance of the input bits to the specific id.
        /// </summary>
        /// <remarks>
        ///         If `allRotations` flag is set, the four possible marker rotations are considered
        /// </remarks>
        public int getDistanceToId(Mat bits, int id, bool allRotations)
        {
            ThrowIfDisposed();
            bits?.ThrowIfDisposed();

            return objdetect_Dictionary_getDistanceToId_10(_nativeObj, bits._nativeObj, id, allRotations);

        }

        /// <summary>
        ///  Returns Hamming distance of the input bits to the specific id.
        /// </summary>
        /// <remarks>
        ///         If `allRotations` flag is set, the four possible marker rotations are considered
        /// </remarks>
        public int getDistanceToId(Mat bits, int id)
        {
            ThrowIfDisposed();
            bits?.ThrowIfDisposed();

            return objdetect_Dictionary_getDistanceToId_11(_nativeObj, bits._nativeObj, id);

        }

        //
        // C++:  int cv::aruco::Dictionary::getDistanceToId(Mat onlyCellPixelRatio, int id, bool allRotations, float validBitIdThreshold)
        //

        /// <summary>
        ///  Returns number of cells that differ from the specific id.
        /// </summary>
        /// <remarks>
        ///         For each cell, the distance is increased when the difference between the detected
        ///         cell pixel ratio and the dictionary bit value is greater than `validBitIdThreshold`.
        ///         If `allRotations` is set, the four possible marker rotations are considered.
        /// </remarks>
        /// <param name="onlyCellPixelRatio">
        /// markerSize x markerSize matrix (CV_32FC1) holding, for each cell,
        ///         the ratio of white pixels ranging from 0 to 1
        /// </param>
        /// <param name="id">
        /// marker id in the dictionary to compute the distance to
        /// </param>
        /// <param name="allRotations">
        /// if set, the four possible marker rotations are considered and the
        ///         smallest distance is returned
        /// </param>
        /// <param name="validBitIdThreshold">
        /// maximum allowed difference between a cell pixel ratio and the
        ///         dictionary bit value; cells exceeding it are counted as differing
        /// </param>
        public int getDistanceToId(Mat onlyCellPixelRatio, int id, bool allRotations, float validBitIdThreshold)
        {
            ThrowIfDisposed();
            onlyCellPixelRatio?.ThrowIfDisposed();

            return objdetect_Dictionary_getDistanceToId_12(_nativeObj, onlyCellPixelRatio._nativeObj, id, allRotations, validBitIdThreshold);

        }

        //
        // C++:  void cv::aruco::Dictionary::generateImageMarker(int id, int sidePixels, Mat& _img, int borderBits = 1)
        //

        /// <summary>
        ///  Generate a canonical marker image
        /// </summary>
        public void generateImageMarker(int id, int sidePixels, Mat _img, int borderBits)
        {
            ThrowIfDisposed();
            _img?.ThrowIfDisposed();

            objdetect_Dictionary_generateImageMarker_10(_nativeObj, id, sidePixels, _img._nativeObj, borderBits);

        }

        /// <summary>
        ///  Generate a canonical marker image
        /// </summary>
        public void generateImageMarker(int id, int sidePixels, Mat _img)
        {
            ThrowIfDisposed();
            _img?.ThrowIfDisposed();

            objdetect_Dictionary_generateImageMarker_11(_nativeObj, id, sidePixels, _img._nativeObj);

        }

        //
        // C++: static Mat cv::aruco::Dictionary::getByteListFromBits(Mat bits)
        //

        /// <summary>
        ///  Transform matrix of bits to list of bytes with 4 marker rotations
        /// </summary>
        public static Mat getByteListFromBits(Mat bits)
        {
            bits?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(objdetect_Dictionary_getByteListFromBits_10(bits._nativeObj)));

        }

        //
        // C++: static Mat cv::aruco::Dictionary::getBitsFromByteList(Mat byteList, int markerSize, int rotationId = 0)
        //

        /// <summary>
        ///  Transform list of bytes to matrix of bits
        /// </summary>
        public static Mat getBitsFromByteList(Mat byteList, int markerSize, int rotationId)
        {
            byteList?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(objdetect_Dictionary_getBitsFromByteList_10(byteList._nativeObj, markerSize, rotationId)));

        }

        /// <summary>
        ///  Transform list of bytes to matrix of bits
        /// </summary>
        public static Mat getBitsFromByteList(Mat byteList, int markerSize)
        {
            byteList?.ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(objdetect_Dictionary_getBitsFromByteList_11(byteList._nativeObj, markerSize)));

        }

        //
        // C++:  Mat cv::aruco::Dictionary::getMarkerBits(int markerId, int rotationId = 0)
        //

        /// <summary>
        ///  Get ground truth bits float
        /// </summary>
        public Mat getMarkerBits(int markerId, int rotationId)
        {
            ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(objdetect_Dictionary_getMarkerBits_10(_nativeObj, markerId, rotationId)));

        }

        /// <summary>
        ///  Get ground truth bits float
        /// </summary>
        public Mat getMarkerBits(int markerId)
        {
            ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(objdetect_Dictionary_getMarkerBits_11(_nativeObj, markerId)));

        }

        //
        // C++: Mat Dictionary::bytesList
        //

        public Mat get_bytesList()
        {
            ThrowIfDisposed();

            return new Mat(DisposableObject.ThrowIfNullIntPtr(objdetect_Dictionary_get_1bytesList_10(_nativeObj)));

        }

        //
        // C++: void Dictionary::bytesList
        //

        public void set_bytesList(Mat bytesList)
        {
            ThrowIfDisposed();
            bytesList?.ThrowIfDisposed();

            objdetect_Dictionary_set_1bytesList_10(_nativeObj, bytesList._nativeObj);

        }

        //
        // C++: int Dictionary::markerSize
        //

        public int get_markerSize()
        {
            ThrowIfDisposed();

            return objdetect_Dictionary_get_1markerSize_10(_nativeObj);

        }

        //
        // C++: void Dictionary::markerSize
        //

        public void set_markerSize(int markerSize)
        {
            ThrowIfDisposed();

            objdetect_Dictionary_set_1markerSize_10(_nativeObj, markerSize);

        }

        //
        // C++: int Dictionary::maxCorrectionBits
        //

        public int get_maxCorrectionBits()
        {
            ThrowIfDisposed();

            return objdetect_Dictionary_get_1maxCorrectionBits_10(_nativeObj);

        }

        //
        // C++: void Dictionary::maxCorrectionBits
        //

        public void set_maxCorrectionBits(int maxCorrectionBits)
        {
            ThrowIfDisposed();

            objdetect_Dictionary_set_1maxCorrectionBits_10(_nativeObj, maxCorrectionBits);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:   cv::aruco::Dictionary::Dictionary()
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_Dictionary_Dictionary_10();

        // C++:   cv::aruco::Dictionary::Dictionary(Mat bytesList, int _markerSize, int maxcorr = 0)
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_Dictionary_Dictionary_11(IntPtr bytesList_nativeObj, int _markerSize, int maxcorr);
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_Dictionary_Dictionary_12(IntPtr bytesList_nativeObj, int _markerSize);

        // C++:  bool cv::aruco::Dictionary::identify(Mat onlyBits, int& idx, int& rotation, double maxCorrectionRate)
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool objdetect_Dictionary_identify_10(IntPtr nativeObj, IntPtr onlyBits_nativeObj, double[] idx_out, double[] rotation_out, double maxCorrectionRate);

        // C++:  bool cv::aruco::Dictionary::identify(Mat onlyCellPixelRatio, int& idx, int& rotation, double maxCorrectionRate, float validBitIdThreshold)
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool objdetect_Dictionary_identify_11(IntPtr nativeObj, IntPtr onlyCellPixelRatio_nativeObj, double[] idx_out, double[] rotation_out, double maxCorrectionRate, float validBitIdThreshold);

        // C++:  int cv::aruco::Dictionary::getDistanceToId(Mat bits, int id, bool allRotations = true)
        [DllImport(LIBNAME)]
        private static extern int objdetect_Dictionary_getDistanceToId_10(IntPtr nativeObj, IntPtr bits_nativeObj, int id, [MarshalAs(UnmanagedType.U1)] bool allRotations);
        [DllImport(LIBNAME)]
        private static extern int objdetect_Dictionary_getDistanceToId_11(IntPtr nativeObj, IntPtr bits_nativeObj, int id);

        // C++:  int cv::aruco::Dictionary::getDistanceToId(Mat onlyCellPixelRatio, int id, bool allRotations, float validBitIdThreshold)
        [DllImport(LIBNAME)]
        private static extern int objdetect_Dictionary_getDistanceToId_12(IntPtr nativeObj, IntPtr onlyCellPixelRatio_nativeObj, int id, [MarshalAs(UnmanagedType.U1)] bool allRotations, float validBitIdThreshold);

        // C++:  void cv::aruco::Dictionary::generateImageMarker(int id, int sidePixels, Mat& _img, int borderBits = 1)
        [DllImport(LIBNAME)]
        private static extern void objdetect_Dictionary_generateImageMarker_10(IntPtr nativeObj, int id, int sidePixels, IntPtr _img_nativeObj, int borderBits);
        [DllImport(LIBNAME)]
        private static extern void objdetect_Dictionary_generateImageMarker_11(IntPtr nativeObj, int id, int sidePixels, IntPtr _img_nativeObj);

        // C++: static Mat cv::aruco::Dictionary::getByteListFromBits(Mat bits)
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_Dictionary_getByteListFromBits_10(IntPtr bits_nativeObj);

        // C++: static Mat cv::aruco::Dictionary::getBitsFromByteList(Mat byteList, int markerSize, int rotationId = 0)
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_Dictionary_getBitsFromByteList_10(IntPtr byteList_nativeObj, int markerSize, int rotationId);
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_Dictionary_getBitsFromByteList_11(IntPtr byteList_nativeObj, int markerSize);

        // C++:  Mat cv::aruco::Dictionary::getMarkerBits(int markerId, int rotationId = 0)
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_Dictionary_getMarkerBits_10(IntPtr nativeObj, int markerId, int rotationId);
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_Dictionary_getMarkerBits_11(IntPtr nativeObj, int markerId);

        // C++: Mat Dictionary::bytesList
        [DllImport(LIBNAME)]
        private static extern IntPtr objdetect_Dictionary_get_1bytesList_10(IntPtr nativeObj);

        // C++: void Dictionary::bytesList
        [DllImport(LIBNAME)]
        private static extern void objdetect_Dictionary_set_1bytesList_10(IntPtr nativeObj, IntPtr bytesList_nativeObj);

        // C++: int Dictionary::markerSize
        [DllImport(LIBNAME)]
        private static extern int objdetect_Dictionary_get_1markerSize_10(IntPtr nativeObj);

        // C++: void Dictionary::markerSize
        [DllImport(LIBNAME)]
        private static extern void objdetect_Dictionary_set_1markerSize_10(IntPtr nativeObj, int markerSize);

        // C++: int Dictionary::maxCorrectionBits
        [DllImport(LIBNAME)]
        private static extern int objdetect_Dictionary_get_1maxCorrectionBits_10(IntPtr nativeObj);

        // C++: void Dictionary::maxCorrectionBits
        [DllImport(LIBNAME)]
        private static extern void objdetect_Dictionary_set_1maxCorrectionBits_10(IntPtr nativeObj, int maxCorrectionBits);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void objdetect_Dictionary_delete(IntPtr nativeObj);

    }
}
