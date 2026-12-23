
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;
using OpenCVForUnity.VideoModule;

namespace OpenCVForUnity.TrackingModule
{
    public partial class legacy_MultiTracker : Algorithm
    {

        //
        // C++:  bool cv::legacy::MultiTracker::add(Ptr_legacy_Tracker newTracker, Mat image, Rect2d boundingBox)
        //

        /// <remarks>
        ///    \brief Add a new object to be tracked.
        /// </remarks>
        /// <param name="newTracker">
        /// tracking algorithm to be used
        /// </param>
        /// <param name="image">
        /// input image
        /// </param>
        /// <param name="boundingBox">
        /// a rectangle represents ROI of the tracked object
        /// </param>
        public bool add(legacy_Tracker newTracker, Mat image, in (double x, double y, double width, double height) boundingBox)
        {
            ThrowIfDisposed();
            newTracker?.ThrowIfDisposed();
            image?.ThrowIfDisposed();

            return tracking_legacy_1MultiTracker_add_10(_nativeObj, newTracker.getNativeObjAddr(), image._nativeObj, boundingBox.x, boundingBox.y, boundingBox.width, boundingBox.height);

        }
    }
}
