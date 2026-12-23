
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
    // C++: class Tracker
    /// <summary>
    ///  Base abstract class for the long-term tracker
    /// </summary>
    public partial class Tracker : DisposableOpenCVObject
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
                        video_Tracker_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal Tracker(IntPtr addr) : base(addr)
        {

        }

        public IntPtr getNativeObjAddr()
        {
            return _nativeObj;
        }

        // internal usage only
        public static Tracker __fromPtr__(IntPtr addr)
        {
            return new Tracker(addr);
        }

        //
        // C++:  void cv::Tracker::init(Mat image, Rect boundingBox)
        //

        /// <summary>
        ///  Initialize the tracker with a known bounding box that surrounded the target
        /// </summary>
        /// <param name="image">
        /// The initial frame
        /// </param>
        /// <param name="boundingBox">
        /// The initial bounding box
        /// </param>
        public void init(Mat image, Rect boundingBox)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();

            video_Tracker_init_10(_nativeObj, image._nativeObj, boundingBox.x, boundingBox.y, boundingBox.width, boundingBox.height);

        }

        //
        // C++:  bool cv::Tracker::update(Mat image, Rect& boundingBox)
        //

        /// <summary>
        ///  Update the tracker, find the new most likely bounding box for the target
        /// </summary>
        /// <param name="image">
        /// The current frame
        /// </param>
        /// <param name="boundingBox">
        /// The bounding box that represent the new target location, if true was returned, not
        ///      modified otherwise
        /// </param>
        /// <returns>
        ///  True means that target was located and false means that tracker cannot locate target in
        ///      current frame. Note, that latter *does not* imply that tracker has failed, maybe target is indeed
        ///      missing from the frame (say, out of sight)
        /// </returns>
        public bool update(Mat image, Rect boundingBox)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            double[] boundingBox_out = new double[4];
            bool retVal = video_Tracker_update_10(_nativeObj, image._nativeObj, boundingBox_out);
            if (boundingBox != null) { boundingBox.x = (int)boundingBox_out[0]; boundingBox.y = (int)boundingBox_out[1]; boundingBox.width = (int)boundingBox_out[2]; boundingBox.height = (int)boundingBox_out[3]; }
            return retVal;
        }

        //
        // C++:  float cv::Tracker::getTrackingScore()
        //

        /// <summary>
        ///  Return tracking score
        /// </summary>
        public float getTrackingScore()
        {
            ThrowIfDisposed();

            return video_Tracker_getTrackingScore_10(_nativeObj);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:  void cv::Tracker::init(Mat image, Rect boundingBox)
        [DllImport(LIBNAME)]
        private static extern void video_Tracker_init_10(IntPtr nativeObj, IntPtr image_nativeObj, int boundingBox_x, int boundingBox_y, int boundingBox_width, int boundingBox_height);

        // C++:  bool cv::Tracker::update(Mat image, Rect& boundingBox)
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool video_Tracker_update_10(IntPtr nativeObj, IntPtr image_nativeObj, double[] boundingBox_out);

        // C++:  float cv::Tracker::getTrackingScore()
        [DllImport(LIBNAME)]
        private static extern float video_Tracker_getTrackingScore_10(IntPtr nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void video_Tracker_delete(IntPtr nativeObj);

    }
}
