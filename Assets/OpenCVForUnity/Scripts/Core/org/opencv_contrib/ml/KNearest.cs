
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.MlModule
{

    // C++: class KNearest
    /// <summary>
    ///  The class implements K-Nearest Neighbors model
    /// </summary>
    /// <remarks>
    ///  @sa @ref ml_intro_knn
    /// </remarks>
    public class KNearest : StatModel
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
                        ml_KNearest_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal KNearest(IntPtr addr) : base(addr)
        {

        }

        // internal usage only
        public static new KNearest __fromPtr__(IntPtr addr)
        {
            return new KNearest(addr);
        }

        /// <summary>
        /// C++: enum Types (cv.ml.KNearest.Types)
        /// </summary>
        public const int BRUTE_FORCE = 1;

        /// <summary>
        /// C++: enum Types (cv.ml.KNearest.Types)
        /// </summary>
        public const int KDTREE = 2;

        //
        // C++:  int cv::ml::KNearest::getDefaultK()
        //

        /// <remarks>
        ///  @see setDefaultK
        /// </remarks>
        public int getDefaultK()
        {
            ThrowIfDisposed();

            return ml_KNearest_getDefaultK_10(_nativeObj);

        }

        //
        // C++:  void cv::ml::KNearest::setDefaultK(int val)
        //

        /// <remarks>
        ///  @copybrief getDefaultK @see getDefaultK
        /// </remarks>
        public void setDefaultK(int val)
        {
            ThrowIfDisposed();

            ml_KNearest_setDefaultK_10(_nativeObj, val);

        }

        //
        // C++:  bool cv::ml::KNearest::getIsClassifier()
        //

        /// <remarks>
        ///  @see setIsClassifier
        /// </remarks>
        public bool getIsClassifier()
        {
            ThrowIfDisposed();

            return ml_KNearest_getIsClassifier_10(_nativeObj);

        }

        //
        // C++:  void cv::ml::KNearest::setIsClassifier(bool val)
        //

        /// <remarks>
        ///  @copybrief getIsClassifier @see getIsClassifier
        /// </remarks>
        public void setIsClassifier(bool val)
        {
            ThrowIfDisposed();

            ml_KNearest_setIsClassifier_10(_nativeObj, val);

        }

        //
        // C++:  int cv::ml::KNearest::getEmax()
        //

        /// <remarks>
        ///  @see setEmax
        /// </remarks>
        public int getEmax()
        {
            ThrowIfDisposed();

            return ml_KNearest_getEmax_10(_nativeObj);

        }

        //
        // C++:  void cv::ml::KNearest::setEmax(int val)
        //

        /// <remarks>
        ///  @copybrief getEmax @see getEmax
        /// </remarks>
        public void setEmax(int val)
        {
            ThrowIfDisposed();

            ml_KNearest_setEmax_10(_nativeObj, val);

        }

        //
        // C++:  int cv::ml::KNearest::getAlgorithmType()
        //

        /// <remarks>
        ///  @see setAlgorithmType
        /// </remarks>
        public int getAlgorithmType()
        {
            ThrowIfDisposed();

            return ml_KNearest_getAlgorithmType_10(_nativeObj);

        }

        //
        // C++:  void cv::ml::KNearest::setAlgorithmType(int val)
        //

        /// <remarks>
        ///  @copybrief getAlgorithmType @see getAlgorithmType
        /// </remarks>
        public void setAlgorithmType(int val)
        {
            ThrowIfDisposed();

            ml_KNearest_setAlgorithmType_10(_nativeObj, val);

        }

        //
        // C++:  float cv::ml::KNearest::findNearest(Mat samples, int k, Mat& results, Mat& neighborResponses = Mat(), Mat& dist = Mat())
        //

        /// <summary>
        ///  Finds the neighbors and predicts responses for input vectors.
        /// </summary>
        /// <param name="samples">
        /// Input samples stored by rows. It is a single-precision floating-point matrix of
        ///          `<number_of_samples> * k` size.
        /// </param>
        /// <param name="k">
        /// Number of used nearest neighbors. Should be greater than 1.
        /// </param>
        /// <param name="results">
        /// Vector with results of prediction (regression or classification) for each input
        ///          sample. It is a single-precision floating-point vector with `<number_of_samples>` elements.
        /// </param>
        /// <param name="neighborResponses">
        /// Optional output values for corresponding neighbors. It is a single-
        ///          precision floating-point matrix of `<number_of_samples> * k` size.
        /// </param>
        /// <param name="dist">
        /// Optional output distances from the input vectors to the corresponding neighbors. It
        ///          is a single-precision floating-point matrix of `<number_of_samples> * k` size.
        /// </param>
        /// <remarks>
        ///      For each input vector (a row of the matrix samples), the method finds the k nearest neighbors.
        ///      In case of regression, the predicted result is a mean value of the particular vector's neighbor
        ///      responses. In case of classification, the class is determined by voting.
        ///  
        ///      For each input vector, the neighbors are sorted by their distances to the vector.
        ///  
        ///      In case of C++ interface you can use output pointers to empty matrices and the function will
        ///      allocate memory itself.
        ///  
        ///      If only a single input vector is passed, all output matrices are optional and the predicted
        ///      value is returned by the method.
        ///  
        ///      The function is parallelized with the TBB library.
        /// </remarks>
        public float findNearest(Mat samples, int k, Mat results, Mat neighborResponses, Mat dist)
        {
            ThrowIfDisposed();
            samples?.ThrowIfDisposed();
            results?.ThrowIfDisposed();
            neighborResponses?.ThrowIfDisposed();
            dist?.ThrowIfDisposed();

            return ml_KNearest_findNearest_10(_nativeObj, samples._nativeObj, k, results._nativeObj, neighborResponses._nativeObj, dist._nativeObj);

        }

        /// <summary>
        ///  Finds the neighbors and predicts responses for input vectors.
        /// </summary>
        /// <param name="samples">
        /// Input samples stored by rows. It is a single-precision floating-point matrix of
        ///          `<number_of_samples> * k` size.
        /// </param>
        /// <param name="k">
        /// Number of used nearest neighbors. Should be greater than 1.
        /// </param>
        /// <param name="results">
        /// Vector with results of prediction (regression or classification) for each input
        ///          sample. It is a single-precision floating-point vector with `<number_of_samples>` elements.
        /// </param>
        /// <param name="neighborResponses">
        /// Optional output values for corresponding neighbors. It is a single-
        ///          precision floating-point matrix of `<number_of_samples> * k` size.
        /// </param>
        /// <param name="dist">
        /// Optional output distances from the input vectors to the corresponding neighbors. It
        ///          is a single-precision floating-point matrix of `<number_of_samples> * k` size.
        /// </param>
        /// <remarks>
        ///      For each input vector (a row of the matrix samples), the method finds the k nearest neighbors.
        ///      In case of regression, the predicted result is a mean value of the particular vector's neighbor
        ///      responses. In case of classification, the class is determined by voting.
        ///  
        ///      For each input vector, the neighbors are sorted by their distances to the vector.
        ///  
        ///      In case of C++ interface you can use output pointers to empty matrices and the function will
        ///      allocate memory itself.
        ///  
        ///      If only a single input vector is passed, all output matrices are optional and the predicted
        ///      value is returned by the method.
        ///  
        ///      The function is parallelized with the TBB library.
        /// </remarks>
        public float findNearest(Mat samples, int k, Mat results, Mat neighborResponses)
        {
            ThrowIfDisposed();
            samples?.ThrowIfDisposed();
            results?.ThrowIfDisposed();
            neighborResponses?.ThrowIfDisposed();

            return ml_KNearest_findNearest_11(_nativeObj, samples._nativeObj, k, results._nativeObj, neighborResponses._nativeObj);

        }

        /// <summary>
        ///  Finds the neighbors and predicts responses for input vectors.
        /// </summary>
        /// <param name="samples">
        /// Input samples stored by rows. It is a single-precision floating-point matrix of
        ///          `<number_of_samples> * k` size.
        /// </param>
        /// <param name="k">
        /// Number of used nearest neighbors. Should be greater than 1.
        /// </param>
        /// <param name="results">
        /// Vector with results of prediction (regression or classification) for each input
        ///          sample. It is a single-precision floating-point vector with `<number_of_samples>` elements.
        /// </param>
        /// <param name="neighborResponses">
        /// Optional output values for corresponding neighbors. It is a single-
        ///          precision floating-point matrix of `<number_of_samples> * k` size.
        /// </param>
        /// <param name="dist">
        /// Optional output distances from the input vectors to the corresponding neighbors. It
        ///          is a single-precision floating-point matrix of `<number_of_samples> * k` size.
        /// </param>
        /// <remarks>
        ///      For each input vector (a row of the matrix samples), the method finds the k nearest neighbors.
        ///      In case of regression, the predicted result is a mean value of the particular vector's neighbor
        ///      responses. In case of classification, the class is determined by voting.
        ///  
        ///      For each input vector, the neighbors are sorted by their distances to the vector.
        ///  
        ///      In case of C++ interface you can use output pointers to empty matrices and the function will
        ///      allocate memory itself.
        ///  
        ///      If only a single input vector is passed, all output matrices are optional and the predicted
        ///      value is returned by the method.
        ///  
        ///      The function is parallelized with the TBB library.
        /// </remarks>
        public float findNearest(Mat samples, int k, Mat results)
        {
            ThrowIfDisposed();
            samples?.ThrowIfDisposed();
            results?.ThrowIfDisposed();

            return ml_KNearest_findNearest_12(_nativeObj, samples._nativeObj, k, results._nativeObj);

        }

        //
        // C++: static Ptr_KNearest cv::ml::KNearest::create()
        //

        /// <summary>
        ///  Creates the empty model
        /// </summary>
        /// <remarks>
        ///      The static method creates empty %KNearest classifier. It should be then trained using StatModel::train method.
        /// </remarks>
        public static KNearest create()
        {

            return KNearest.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(ml_KNearest_create_10()));

        }

        //
        // C++: static Ptr_KNearest cv::ml::KNearest::load(String filepath)
        //

        /// <summary>
        ///  Loads and creates a serialized knearest from a file
        /// </summary>
        /// <remarks>
        ///         Use KNearest::save to serialize and store an KNearest to disk.
        ///         Load the KNearest from this file again, by calling this function with the path to the file.
        /// </remarks>
        /// <param name="filepath">
        /// path to serialized KNearest
        /// </param>
        public static KNearest load(string filepath)
        {

            return KNearest.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(ml_KNearest_load_10(filepath)));

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:  int cv::ml::KNearest::getDefaultK()
        [DllImport(LIBNAME)]
        private static extern int ml_KNearest_getDefaultK_10(IntPtr nativeObj);

        // C++:  void cv::ml::KNearest::setDefaultK(int val)
        [DllImport(LIBNAME)]
        private static extern void ml_KNearest_setDefaultK_10(IntPtr nativeObj, int val);

        // C++:  bool cv::ml::KNearest::getIsClassifier()
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool ml_KNearest_getIsClassifier_10(IntPtr nativeObj);

        // C++:  void cv::ml::KNearest::setIsClassifier(bool val)
        [DllImport(LIBNAME)]
        private static extern void ml_KNearest_setIsClassifier_10(IntPtr nativeObj, [MarshalAs(UnmanagedType.U1)] bool val);

        // C++:  int cv::ml::KNearest::getEmax()
        [DllImport(LIBNAME)]
        private static extern int ml_KNearest_getEmax_10(IntPtr nativeObj);

        // C++:  void cv::ml::KNearest::setEmax(int val)
        [DllImport(LIBNAME)]
        private static extern void ml_KNearest_setEmax_10(IntPtr nativeObj, int val);

        // C++:  int cv::ml::KNearest::getAlgorithmType()
        [DllImport(LIBNAME)]
        private static extern int ml_KNearest_getAlgorithmType_10(IntPtr nativeObj);

        // C++:  void cv::ml::KNearest::setAlgorithmType(int val)
        [DllImport(LIBNAME)]
        private static extern void ml_KNearest_setAlgorithmType_10(IntPtr nativeObj, int val);

        // C++:  float cv::ml::KNearest::findNearest(Mat samples, int k, Mat& results, Mat& neighborResponses = Mat(), Mat& dist = Mat())
        [DllImport(LIBNAME)]
        private static extern float ml_KNearest_findNearest_10(IntPtr nativeObj, IntPtr samples_nativeObj, int k, IntPtr results_nativeObj, IntPtr neighborResponses_nativeObj, IntPtr dist_nativeObj);
        [DllImport(LIBNAME)]
        private static extern float ml_KNearest_findNearest_11(IntPtr nativeObj, IntPtr samples_nativeObj, int k, IntPtr results_nativeObj, IntPtr neighborResponses_nativeObj);
        [DllImport(LIBNAME)]
        private static extern float ml_KNearest_findNearest_12(IntPtr nativeObj, IntPtr samples_nativeObj, int k, IntPtr results_nativeObj);

        // C++: static Ptr_KNearest cv::ml::KNearest::create()
        [DllImport(LIBNAME)]
        private static extern IntPtr ml_KNearest_create_10();

        // C++: static Ptr_KNearest cv::ml::KNearest::load(String filepath)
        [DllImport(LIBNAME)]
        private static extern IntPtr ml_KNearest_load_10(string filepath);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void ml_KNearest_delete(IntPtr nativeObj);

    }
}
