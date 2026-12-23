
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.FeaturesModule
{
    // C++: class ANNIndex
    /// <remarks>
    ///   *************************************************************************************\
    ///                                Approximate Nearest Neighbors                              *
    ///  \***************************************************************************************
    /// </remarks>
    public class ANNIndex : DisposableOpenCVObject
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
                        features_ANNIndex_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal ANNIndex(IntPtr addr) : base(addr)
        {

        }

        public IntPtr getNativeObjAddr()
        {
            return _nativeObj;
        }

        // internal usage only
        public static ANNIndex __fromPtr__(IntPtr addr)
        {
            return new ANNIndex(addr);
        }

        /// <summary>
        /// C++: enum Distance (cv.ANNIndex.Distance)
        /// </summary>
        public const int DIST_EUCLIDEAN = 0;

        /// <summary>
        /// C++: enum Distance (cv.ANNIndex.Distance)
        /// </summary>
        public const int DIST_MANHATTAN = 1;

        /// <summary>
        /// C++: enum Distance (cv.ANNIndex.Distance)
        /// </summary>
        public const int DIST_ANGULAR = 2;

        /// <summary>
        /// C++: enum Distance (cv.ANNIndex.Distance)
        /// </summary>
        public const int DIST_HAMMING = 3;

        /// <summary>
        /// C++: enum Distance (cv.ANNIndex.Distance)
        /// </summary>
        public const int DIST_DOTPRODUCT = 4;

        //
        // C++:  void cv::ANNIndex::addItems(Mat features)
        //

        /// <summary>
        ///  Add feature vectors to index.
        /// </summary>
        /// <param name="features">
        /// Matrix containing the feature vectors to index. The size of the matrix is
        ///          num_features x feature_dimension.
        /// </param>
        public void addItems(Mat features)
        {
            ThrowIfDisposed();
            features?.ThrowIfDisposed();

            features_ANNIndex_addItems_10(_nativeObj, features._nativeObj);

        }

        //
        // C++:  void cv::ANNIndex::build(int trees = -1)
        //

        /// <summary>
        ///  Build the index.
        /// </summary>
        /// <param name="trees">
        /// Number of trees in the index. If not provided, the number is determined automatically
        ///          in a way that at most 2x as much memory as the features vectors take is used.
        /// </param>
        public void build(int trees)
        {
            ThrowIfDisposed();

            features_ANNIndex_build_10(_nativeObj, trees);

        }

        /// <summary>
        ///  Build the index.
        /// </summary>
        /// <param name="trees">
        /// Number of trees in the index. If not provided, the number is determined automatically
        ///          in a way that at most 2x as much memory as the features vectors take is used.
        /// </param>
        public void build()
        {
            ThrowIfDisposed();

            features_ANNIndex_build_11(_nativeObj);

        }

        //
        // C++:  void cv::ANNIndex::knnSearch(Mat query, Mat& indices, Mat& dists, int knn, int search_k = -1)
        //

        /// <summary>
        ///  Performs a K-nearest neighbor search for given query vector(s) using the index.
        /// </summary>
        /// <param name="query">
        /// The query vector(s).
        /// </param>
        /// <param name="indices">
        /// Matrix that will contain the indices of the K-nearest neighbors found, optional.
        /// </param>
        /// <param name="dists">
        /// Matrix that will contain the distances to the K-nearest neighbors found, optional.
        /// </param>
        /// <param name="knn">
        /// Number of nearest neighbors to search for.
        /// </param>
        /// <param name="search_k">
        /// The maximum number of nodes to inspect, which defaults to trees x knn if not provided.
        /// </param>
        public void knnSearch(Mat query, Mat indices, Mat dists, int knn, int search_k)
        {
            ThrowIfDisposed();
            query?.ThrowIfDisposed();
            indices?.ThrowIfDisposed();
            dists?.ThrowIfDisposed();

            features_ANNIndex_knnSearch_10(_nativeObj, query._nativeObj, indices._nativeObj, dists._nativeObj, knn, search_k);

        }

        /// <summary>
        ///  Performs a K-nearest neighbor search for given query vector(s) using the index.
        /// </summary>
        /// <param name="query">
        /// The query vector(s).
        /// </param>
        /// <param name="indices">
        /// Matrix that will contain the indices of the K-nearest neighbors found, optional.
        /// </param>
        /// <param name="dists">
        /// Matrix that will contain the distances to the K-nearest neighbors found, optional.
        /// </param>
        /// <param name="knn">
        /// Number of nearest neighbors to search for.
        /// </param>
        /// <param name="search_k">
        /// The maximum number of nodes to inspect, which defaults to trees x knn if not provided.
        /// </param>
        public void knnSearch(Mat query, Mat indices, Mat dists, int knn)
        {
            ThrowIfDisposed();
            query?.ThrowIfDisposed();
            indices?.ThrowIfDisposed();
            dists?.ThrowIfDisposed();

            features_ANNIndex_knnSearch_11(_nativeObj, query._nativeObj, indices._nativeObj, dists._nativeObj, knn);

        }

        //
        // C++:  void cv::ANNIndex::save(String filename, bool prefault = false)
        //

        /// <summary>
        ///  Save the index to disk and loads it. After saving, no more vectors can be added.
        /// </summary>
        /// <param name="filename">
        /// Filename of the index to be saved.
        /// </param>
        /// <param name="prefault">
        /// If prefault is set to true, it will pre-read the entire file into memory (using mmap
        ///          with MAP_POPULATE). Default is false.
        /// </param>
        public void save(string filename, bool prefault)
        {
            ThrowIfDisposed();

            features_ANNIndex_save_10(_nativeObj, filename, prefault);

        }

        /// <summary>
        ///  Save the index to disk and loads it. After saving, no more vectors can be added.
        /// </summary>
        /// <param name="filename">
        /// Filename of the index to be saved.
        /// </param>
        /// <param name="prefault">
        /// If prefault is set to true, it will pre-read the entire file into memory (using mmap
        ///          with MAP_POPULATE). Default is false.
        /// </param>
        public void save(string filename)
        {
            ThrowIfDisposed();

            features_ANNIndex_save_11(_nativeObj, filename);

        }

        //
        // C++:  void cv::ANNIndex::load(String filename, bool prefault = false)
        //

        /// <summary>
        ///  Loads (mmaps) an index from disk.
        /// </summary>
        /// <param name="filename">
        /// Filename of the index to be loaded.
        /// </param>
        /// <param name="prefault">
        /// If prefault is set to true, it will pre-read the entire file into memory (using mmap
        ///          with MAP_POPULATE). Default is false.
        /// </param>
        public void load(string filename, bool prefault)
        {
            ThrowIfDisposed();

            features_ANNIndex_load_10(_nativeObj, filename, prefault);

        }

        /// <summary>
        ///  Loads (mmaps) an index from disk.
        /// </summary>
        /// <param name="filename">
        /// Filename of the index to be loaded.
        /// </param>
        /// <param name="prefault">
        /// If prefault is set to true, it will pre-read the entire file into memory (using mmap
        ///          with MAP_POPULATE). Default is false.
        /// </param>
        public void load(string filename)
        {
            ThrowIfDisposed();

            features_ANNIndex_load_11(_nativeObj, filename);

        }

        //
        // C++:  int cv::ANNIndex::getTreeNumber()
        //

        /// <summary>
        ///  Return the number of trees in the index.
        /// </summary>
        public int getTreeNumber()
        {
            ThrowIfDisposed();

            return features_ANNIndex_getTreeNumber_10(_nativeObj);

        }

        //
        // C++:  int cv::ANNIndex::getItemNumber()
        //

        /// <summary>
        ///  Return the number of feature vectors in the index.
        /// </summary>
        public int getItemNumber()
        {
            ThrowIfDisposed();

            return features_ANNIndex_getItemNumber_10(_nativeObj);

        }

        //
        // C++:  bool cv::ANNIndex::setOnDiskBuild(String filename)
        //

        /// <summary>
        ///   Prepare to build the index in the specified file instead of RAM (execute before adding
        ///         items, no need to save after build)
        /// </summary>
        /// <param name="filename">
        /// Filename of the index to be built.
        /// </param>
        public bool setOnDiskBuild(string filename)
        {
            ThrowIfDisposed();

            return features_ANNIndex_setOnDiskBuild_10(_nativeObj, filename);

        }

        //
        // C++:  void cv::ANNIndex::setSeed(int seed)
        //

        /// <summary>
        ///  Initialize the random number generator with the given seed. Only necessary to pass this
        ///          before adding the items. Will have no effect after calling build() or load().
        /// </summary>
        /// <param name="seed">
        /// The given seed of the random number generator. Its value should be within the range of uint32_t.
        /// </param>
        public void setSeed(int seed)
        {
            ThrowIfDisposed();

            features_ANNIndex_setSeed_10(_nativeObj, seed);

        }

        //
        // C++: static Ptr_ANNIndex cv::ANNIndex::create(int dim, ANNIndex_Distance distType = ANNIndex::DIST_EUCLIDEAN)
        //

        /// <summary>
        ///  Creates an instance of annoy index class with given parameters
        /// </summary>
        /// <param name="dim">
        /// The dimension of the feature vector.
        /// </param>
        /// <param name="distType">
        /// Metric to calculate the distance between two feature vectors, can be DIST_EUCLIDEAN,
        ///          DIST_MANHATTAN, DIST_ANGULAR, DIST_HAMMING, or DIST_DOTPRODUCT.
        /// </param>
        public static ANNIndex create(int dim, int distType)
        {

            return ANNIndex.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_ANNIndex_create_10(dim, distType)));

        }

        /// <summary>
        ///  Creates an instance of annoy index class with given parameters
        /// </summary>
        /// <param name="dim">
        /// The dimension of the feature vector.
        /// </param>
        /// <param name="distType">
        /// Metric to calculate the distance between two feature vectors, can be DIST_EUCLIDEAN,
        ///          DIST_MANHATTAN, DIST_ANGULAR, DIST_HAMMING, or DIST_DOTPRODUCT.
        /// </param>
        public static ANNIndex create(int dim)
        {

            return ANNIndex.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(features_ANNIndex_create_11(dim)));

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:  void cv::ANNIndex::addItems(Mat features)
        [DllImport(LIBNAME)]
        private static extern void features_ANNIndex_addItems_10(IntPtr nativeObj, IntPtr features_nativeObj);

        // C++:  void cv::ANNIndex::build(int trees = -1)
        [DllImport(LIBNAME)]
        private static extern void features_ANNIndex_build_10(IntPtr nativeObj, int trees);
        [DllImport(LIBNAME)]
        private static extern void features_ANNIndex_build_11(IntPtr nativeObj);

        // C++:  void cv::ANNIndex::knnSearch(Mat query, Mat& indices, Mat& dists, int knn, int search_k = -1)
        [DllImport(LIBNAME)]
        private static extern void features_ANNIndex_knnSearch_10(IntPtr nativeObj, IntPtr query_nativeObj, IntPtr indices_nativeObj, IntPtr dists_nativeObj, int knn, int search_k);
        [DllImport(LIBNAME)]
        private static extern void features_ANNIndex_knnSearch_11(IntPtr nativeObj, IntPtr query_nativeObj, IntPtr indices_nativeObj, IntPtr dists_nativeObj, int knn);

        // C++:  void cv::ANNIndex::save(String filename, bool prefault = false)
        [DllImport(LIBNAME)]
        private static extern void features_ANNIndex_save_10(IntPtr nativeObj, string filename, [MarshalAs(UnmanagedType.U1)] bool prefault);
        [DllImport(LIBNAME)]
        private static extern void features_ANNIndex_save_11(IntPtr nativeObj, string filename);

        // C++:  void cv::ANNIndex::load(String filename, bool prefault = false)
        [DllImport(LIBNAME)]
        private static extern void features_ANNIndex_load_10(IntPtr nativeObj, string filename, [MarshalAs(UnmanagedType.U1)] bool prefault);
        [DllImport(LIBNAME)]
        private static extern void features_ANNIndex_load_11(IntPtr nativeObj, string filename);

        // C++:  int cv::ANNIndex::getTreeNumber()
        [DllImport(LIBNAME)]
        private static extern int features_ANNIndex_getTreeNumber_10(IntPtr nativeObj);

        // C++:  int cv::ANNIndex::getItemNumber()
        [DllImport(LIBNAME)]
        private static extern int features_ANNIndex_getItemNumber_10(IntPtr nativeObj);

        // C++:  bool cv::ANNIndex::setOnDiskBuild(String filename)
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool features_ANNIndex_setOnDiskBuild_10(IntPtr nativeObj, string filename);

        // C++:  void cv::ANNIndex::setSeed(int seed)
        [DllImport(LIBNAME)]
        private static extern void features_ANNIndex_setSeed_10(IntPtr nativeObj, int seed);

        // C++: static Ptr_ANNIndex cv::ANNIndex::create(int dim, ANNIndex_Distance distType = ANNIndex::DIST_EUCLIDEAN)
        [DllImport(LIBNAME)]
        private static extern IntPtr features_ANNIndex_create_10(int dim, int distType);
        [DllImport(LIBNAME)]
        private static extern IntPtr features_ANNIndex_create_11(int dim);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void features_ANNIndex_delete(IntPtr nativeObj);

    }
}
