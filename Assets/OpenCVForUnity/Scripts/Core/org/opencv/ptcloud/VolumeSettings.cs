
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.PtcloudModule
{
    // C++: class VolumeSettings

    public class VolumeSettings : DisposableOpenCVObject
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
                        ptcloud_VolumeSettings_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal VolumeSettings(IntPtr addr) : base(addr)
        {

        }

        public IntPtr getNativeObjAddr()
        {
            return _nativeObj;
        }

        // internal usage only
        public static VolumeSettings __fromPtr__(IntPtr addr)
        {
            return new VolumeSettings(addr);
        }

        //
        // C++:   cv::VolumeSettings::VolumeSettings(VolumeType volumeType = VolumeType::TSDF)
        //

        /// <summary>
        ///  Constructor of settings for custom Volume type.
        /// </summary>
        /// <param name="volumeType">
        /// volume type.
        /// </param>
        public VolumeSettings(int volumeType)
        {

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(ptcloud_VolumeSettings_VolumeSettings_10(volumeType));

        }

        /// <summary>
        ///  Constructor of settings for custom Volume type.
        /// </summary>
        /// <param name="volumeType">
        /// volume type.
        /// </param>
        public VolumeSettings()
        {

            _nativeObj = DisposableObject.ThrowIfNullIntPtr(ptcloud_VolumeSettings_VolumeSettings_11());

        }

        //
        // C++:  void cv::VolumeSettings::setIntegrateWidth(int val)
        //

        /// <summary>
        ///  Sets the width of the image for integration.
        /// </summary>
        /// <param name="val">
        /// input value.
        /// </param>
        public void setIntegrateWidth(int val)
        {
            ThrowIfDisposed();

            ptcloud_VolumeSettings_setIntegrateWidth_10(_nativeObj, val);

        }

        //
        // C++:  int cv::VolumeSettings::getIntegrateWidth()
        //

        /// <summary>
        ///  Returns the width of the image for integration.
        /// </summary>
        public int getIntegrateWidth()
        {
            ThrowIfDisposed();

            return ptcloud_VolumeSettings_getIntegrateWidth_10(_nativeObj);

        }

        //
        // C++:  void cv::VolumeSettings::setIntegrateHeight(int val)
        //

        /// <summary>
        ///  Sets the height of the image for integration.
        /// </summary>
        /// <param name="val">
        /// input value.
        /// </param>
        public void setIntegrateHeight(int val)
        {
            ThrowIfDisposed();

            ptcloud_VolumeSettings_setIntegrateHeight_10(_nativeObj, val);

        }

        //
        // C++:  int cv::VolumeSettings::getIntegrateHeight()
        //

        /// <summary>
        ///  Returns the height of the image for integration.
        /// </summary>
        public int getIntegrateHeight()
        {
            ThrowIfDisposed();

            return ptcloud_VolumeSettings_getIntegrateHeight_10(_nativeObj);

        }

        //
        // C++:  void cv::VolumeSettings::setRaycastWidth(int val)
        //

        /// <summary>
        ///  Sets the width of the raycasted image, used when user does not provide it at raycast() call.
        /// </summary>
        /// <param name="val">
        /// input value.
        /// </param>
        public void setRaycastWidth(int val)
        {
            ThrowIfDisposed();

            ptcloud_VolumeSettings_setRaycastWidth_10(_nativeObj, val);

        }

        //
        // C++:  int cv::VolumeSettings::getRaycastWidth()
        //

        /// <summary>
        ///  Returns the width of the raycasted image, used when user does not provide it at raycast() call.
        /// </summary>
        public int getRaycastWidth()
        {
            ThrowIfDisposed();

            return ptcloud_VolumeSettings_getRaycastWidth_10(_nativeObj);

        }

        //
        // C++:  void cv::VolumeSettings::setRaycastHeight(int val)
        //

        /// <summary>
        ///  Sets the height of the raycasted image, used when user does not provide it at raycast() call.
        /// </summary>
        /// <param name="val">
        /// input value.
        /// </param>
        public void setRaycastHeight(int val)
        {
            ThrowIfDisposed();

            ptcloud_VolumeSettings_setRaycastHeight_10(_nativeObj, val);

        }

        //
        // C++:  int cv::VolumeSettings::getRaycastHeight()
        //

        /// <summary>
        ///  Returns the height of the raycasted image, used when user does not provide it at raycast() call.
        /// </summary>
        public int getRaycastHeight()
        {
            ThrowIfDisposed();

            return ptcloud_VolumeSettings_getRaycastHeight_10(_nativeObj);

        }

        //
        // C++:  void cv::VolumeSettings::setDepthFactor(float val)
        //

        /// <summary>
        ///  Sets depth factor, witch is the number for depth scaling.
        /// </summary>
        /// <param name="val">
        /// input value.
        /// </param>
        public void setDepthFactor(float val)
        {
            ThrowIfDisposed();

            ptcloud_VolumeSettings_setDepthFactor_10(_nativeObj, val);

        }

        //
        // C++:  float cv::VolumeSettings::getDepthFactor()
        //

        /// <summary>
        ///  Returns depth factor, witch is the number for depth scaling.
        /// </summary>
        public float getDepthFactor()
        {
            ThrowIfDisposed();

            return ptcloud_VolumeSettings_getDepthFactor_10(_nativeObj);

        }

        //
        // C++:  void cv::VolumeSettings::setVoxelSize(float val)
        //

        /// <summary>
        ///  Sets the size of voxel.
        /// </summary>
        /// <param name="val">
        /// input value.
        /// </param>
        public void setVoxelSize(float val)
        {
            ThrowIfDisposed();

            ptcloud_VolumeSettings_setVoxelSize_10(_nativeObj, val);

        }

        //
        // C++:  float cv::VolumeSettings::getVoxelSize()
        //

        /// <summary>
        ///  Returns the size of voxel.
        /// </summary>
        public float getVoxelSize()
        {
            ThrowIfDisposed();

            return ptcloud_VolumeSettings_getVoxelSize_10(_nativeObj);

        }

        //
        // C++:  void cv::VolumeSettings::setTsdfTruncateDistance(float val)
        //

        /// <summary>
        ///  Sets TSDF truncation distance. Distances greater than value from surface will be truncated to 1.0.
        /// </summary>
        /// <param name="val">
        /// input value.
        /// </param>
        public void setTsdfTruncateDistance(float val)
        {
            ThrowIfDisposed();

            ptcloud_VolumeSettings_setTsdfTruncateDistance_10(_nativeObj, val);

        }

        //
        // C++:  float cv::VolumeSettings::getTsdfTruncateDistance()
        //

        /// <summary>
        ///  Returns TSDF truncation distance. Distances greater than value from surface will be truncated to 1.0.
        /// </summary>
        public float getTsdfTruncateDistance()
        {
            ThrowIfDisposed();

            return ptcloud_VolumeSettings_getTsdfTruncateDistance_10(_nativeObj);

        }

        //
        // C++:  void cv::VolumeSettings::setGradientDeltaFactor(float val)
        //

        /// <summary>
        ///  Sets gradient delta factor used for normal estimation in TSDF volumes.
        /// </summary>
        /// <param name="val">
        /// input value.
        /// </param>
        public void setGradientDeltaFactor(float val)
        {
            ThrowIfDisposed();

            ptcloud_VolumeSettings_setGradientDeltaFactor_10(_nativeObj, val);

        }

        //
        // C++:  float cv::VolumeSettings::getGradientDeltaFactor()
        //

        /// <summary>
        ///  Returns gradient delta factor used for normal estimation in TSDF volumes.
        /// </summary>
        public float getGradientDeltaFactor()
        {
            ThrowIfDisposed();

            return ptcloud_VolumeSettings_getGradientDeltaFactor_10(_nativeObj);

        }

        //
        // C++:  void cv::VolumeSettings::setVolumeUnitHideThreshold(int val)
        //

        /// <summary>
        ///  Sets threshold for number of frames after which invisible volume units are hidden/removed.
        ///        For HashTSDF and ColorHashTSDF volumes, units that haven't been visible for this many frames will be removed.
        /// </summary>
        /// <param name="val">
        /// input value.
        /// </param>
        public void setVolumeUnitHideThreshold(int val)
        {
            ThrowIfDisposed();

            ptcloud_VolumeSettings_setVolumeUnitHideThreshold_10(_nativeObj, val);

        }

        //
        // C++:  int cv::VolumeSettings::getVolumeUnitHideThreshold()
        //

        /// <summary>
        ///  Returns threshold for number of frames after which invisible volume units are hidden/removed.
        ///        For HashTSDF and ColorHashTSDF volumes, units that haven't been visible for this many frames will be removed.
        /// </summary>
        public int getVolumeUnitHideThreshold()
        {
            ThrowIfDisposed();

            return ptcloud_VolumeSettings_getVolumeUnitHideThreshold_10(_nativeObj);

        }

        //
        // C++:  void cv::VolumeSettings::setMaxDepth(float val)
        //

        /// <summary>
        ///  Sets threshold for depth truncation in meters. Truncates the depth greater than threshold to 0.
        /// </summary>
        /// <param name="val">
        /// input value.
        /// </param>
        public void setMaxDepth(float val)
        {
            ThrowIfDisposed();

            ptcloud_VolumeSettings_setMaxDepth_10(_nativeObj, val);

        }

        //
        // C++:  float cv::VolumeSettings::getMaxDepth()
        //

        /// <summary>
        ///  Returns threshold for depth truncation in meters. Truncates the depth greater than threshold to 0.
        /// </summary>
        public float getMaxDepth()
        {
            ThrowIfDisposed();

            return ptcloud_VolumeSettings_getMaxDepth_10(_nativeObj);

        }

        //
        // C++:  void cv::VolumeSettings::setMaxWeight(int val)
        //

        /// <summary>
        ///  Sets max number of frames to integrate per voxel.
        ///          Represents the max number of frames over which a running average of the TSDF is calculated for a voxel.
        /// </summary>
        /// <param name="val">
        /// input value.
        /// </param>
        public void setMaxWeight(int val)
        {
            ThrowIfDisposed();

            ptcloud_VolumeSettings_setMaxWeight_10(_nativeObj, val);

        }

        //
        // C++:  int cv::VolumeSettings::getMaxWeight()
        //

        /// <summary>
        ///  Returns max number of frames to integrate per voxel.
        ///          Represents the max number of frames over which a running average of the TSDF is calculated for a voxel.
        /// </summary>
        public int getMaxWeight()
        {
            ThrowIfDisposed();

            return ptcloud_VolumeSettings_getMaxWeight_10(_nativeObj);

        }

        //
        // C++:  void cv::VolumeSettings::setRaycastStepFactor(float val)
        //

        /// <summary>
        ///  Sets length of single raycast step.
        ///          Describes the percentage of voxel length that is skipped per march.
        /// </summary>
        /// <param name="val">
        /// input value.
        /// </param>
        public void setRaycastStepFactor(float val)
        {
            ThrowIfDisposed();

            ptcloud_VolumeSettings_setRaycastStepFactor_10(_nativeObj, val);

        }

        //
        // C++:  float cv::VolumeSettings::getRaycastStepFactor()
        //

        /// <summary>
        ///  Returns length of single raycast step.
        ///          Describes the percentage of voxel length that is skipped per march.
        /// </summary>
        public float getRaycastStepFactor()
        {
            ThrowIfDisposed();

            return ptcloud_VolumeSettings_getRaycastStepFactor_10(_nativeObj);

        }

        //
        // C++:  void cv::VolumeSettings::setVolumePose(Mat val)
        //

        /// <summary>
        ///  Sets volume pose.
        /// </summary>
        /// <param name="val">
        /// input value.
        /// </param>
        public void setVolumePose(Mat val)
        {
            ThrowIfDisposed();
            val?.ThrowIfDisposed();

            ptcloud_VolumeSettings_setVolumePose_10(_nativeObj, val._nativeObj);

        }

        //
        // C++:  void cv::VolumeSettings::getVolumePose(Mat& val)
        //

        /// <summary>
        ///  Sets volume pose.
        /// </summary>
        /// <param name="val">
        /// output value.
        /// </param>
        public void getVolumePose(Mat val)
        {
            ThrowIfDisposed();
            val?.ThrowIfDisposed();

            ptcloud_VolumeSettings_getVolumePose_10(_nativeObj, val._nativeObj);

        }

        //
        // C++:  void cv::VolumeSettings::setVolumeResolution(Mat val)
        //

        /// <summary>
        ///  Resolution of voxel space.
        ///          Number of voxels in each dimension.
        ///          Applicable only for TSDF and ColorTSDF volumes.
        ///          HashTSDF and ColorHashTSDF volumes only support equal resolution in all three dimensions.
        /// </summary>
        /// <param name="val">
        /// input value.
        /// </param>
        public void setVolumeResolution(Mat val)
        {
            ThrowIfDisposed();
            val?.ThrowIfDisposed();

            ptcloud_VolumeSettings_setVolumeResolution_10(_nativeObj, val._nativeObj);

        }

        //
        // C++:  void cv::VolumeSettings::getVolumeResolution(Mat& val)
        //

        /// <summary>
        ///  Resolution of voxel space.
        ///          Number of voxels in each dimension.
        ///          Applicable only for TSDF and ColorTSDF volumes.
        ///          HashTSDF and ColorHashTSDF volumes only support equal resolution in all three dimensions.
        /// </summary>
        /// <param name="val">
        /// output value.
        /// </param>
        public void getVolumeResolution(Mat val)
        {
            ThrowIfDisposed();
            val?.ThrowIfDisposed();

            ptcloud_VolumeSettings_getVolumeResolution_10(_nativeObj, val._nativeObj);

        }

        //
        // C++:  void cv::VolumeSettings::getVolumeStrides(Mat& val)
        //

        /// <summary>
        ///  Returns 3 integers representing strides by x, y and z dimension.
        ///          Can be used to iterate over raw volume unit data.
        /// </summary>
        /// <param name="val">
        /// output value.
        /// </param>
        public void getVolumeStrides(Mat val)
        {
            ThrowIfDisposed();
            val?.ThrowIfDisposed();

            ptcloud_VolumeSettings_getVolumeStrides_10(_nativeObj, val._nativeObj);

        }

        //
        // C++:  void cv::VolumeSettings::setCameraIntegrateIntrinsics(Mat val)
        //

        /// <summary>
        ///  Sets intrinsics of camera for integrations.
        ///        Format of input:
        ///        [ fx  0 cx ]
        ///        [  0 fy cy ]
        ///        [  0  0  1 ]
        ///        where fx and fy are focus points of Ox and Oy axises, and cx and cy are central points of Ox and Oy axises.
        /// </summary>
        /// <param name="val">
        /// input value.
        /// </param>
        public void setCameraIntegrateIntrinsics(Mat val)
        {
            ThrowIfDisposed();
            val?.ThrowIfDisposed();

            ptcloud_VolumeSettings_setCameraIntegrateIntrinsics_10(_nativeObj, val._nativeObj);

        }

        //
        // C++:  void cv::VolumeSettings::getCameraIntegrateIntrinsics(Mat& val)
        //

        /// <summary>
        ///  Returns intrinsics of camera for integrations.
        ///        Format of output:
        ///        [ fx  0 cx ]
        ///        [  0 fy cy ]
        ///        [  0  0  1 ]
        ///        where fx and fy are focus points of Ox and Oy axises, and cx and cy are central points of Ox and Oy axises.
        /// </summary>
        /// <param name="val">
        /// output value.
        /// </param>
        public void getCameraIntegrateIntrinsics(Mat val)
        {
            ThrowIfDisposed();
            val?.ThrowIfDisposed();

            ptcloud_VolumeSettings_getCameraIntegrateIntrinsics_10(_nativeObj, val._nativeObj);

        }

        //
        // C++:  void cv::VolumeSettings::setCameraRaycastIntrinsics(Mat val)
        //

        /// <summary>
        ///  Sets camera intrinsics for raycast image which, used when user does not provide them at raycast() call.
        ///        Format of input:
        ///        [ fx  0 cx ]
        ///        [  0 fy cy ]
        ///        [  0  0  1 ]
        ///        where fx and fy are focus points of Ox and Oy axises, and cx and cy are central points of Ox and Oy axises.
        /// </summary>
        /// <param name="val">
        /// input value.
        /// </param>
        public void setCameraRaycastIntrinsics(Mat val)
        {
            ThrowIfDisposed();
            val?.ThrowIfDisposed();

            ptcloud_VolumeSettings_setCameraRaycastIntrinsics_10(_nativeObj, val._nativeObj);

        }

        //
        // C++:  void cv::VolumeSettings::getCameraRaycastIntrinsics(Mat& val)
        //

        /// <summary>
        ///  Returns camera intrinsics for raycast image, used when user does not provide them at raycast() call.
        ///        Format of output:
        ///        [ fx  0 cx ]
        ///        [  0 fy cy ]
        ///        [  0  0  1 ]
        ///        where fx and fy are focus points of Ox and Oy axises, and cx and cy are central points of Ox and Oy axises.
        /// </summary>
        /// <param name="val">
        /// output value.
        /// </param>
        public void getCameraRaycastIntrinsics(Mat val)
        {
            ThrowIfDisposed();
            val?.ThrowIfDisposed();

            ptcloud_VolumeSettings_getCameraRaycastIntrinsics_10(_nativeObj, val._nativeObj);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:   cv::VolumeSettings::VolumeSettings(VolumeType volumeType = VolumeType::TSDF)
        [DllImport(LIBNAME)]
        private static extern IntPtr ptcloud_VolumeSettings_VolumeSettings_10(int volumeType);
        [DllImport(LIBNAME)]
        private static extern IntPtr ptcloud_VolumeSettings_VolumeSettings_11();

        // C++:  void cv::VolumeSettings::setIntegrateWidth(int val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_VolumeSettings_setIntegrateWidth_10(IntPtr nativeObj, int val);

        // C++:  int cv::VolumeSettings::getIntegrateWidth()
        [DllImport(LIBNAME)]
        private static extern int ptcloud_VolumeSettings_getIntegrateWidth_10(IntPtr nativeObj);

        // C++:  void cv::VolumeSettings::setIntegrateHeight(int val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_VolumeSettings_setIntegrateHeight_10(IntPtr nativeObj, int val);

        // C++:  int cv::VolumeSettings::getIntegrateHeight()
        [DllImport(LIBNAME)]
        private static extern int ptcloud_VolumeSettings_getIntegrateHeight_10(IntPtr nativeObj);

        // C++:  void cv::VolumeSettings::setRaycastWidth(int val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_VolumeSettings_setRaycastWidth_10(IntPtr nativeObj, int val);

        // C++:  int cv::VolumeSettings::getRaycastWidth()
        [DllImport(LIBNAME)]
        private static extern int ptcloud_VolumeSettings_getRaycastWidth_10(IntPtr nativeObj);

        // C++:  void cv::VolumeSettings::setRaycastHeight(int val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_VolumeSettings_setRaycastHeight_10(IntPtr nativeObj, int val);

        // C++:  int cv::VolumeSettings::getRaycastHeight()
        [DllImport(LIBNAME)]
        private static extern int ptcloud_VolumeSettings_getRaycastHeight_10(IntPtr nativeObj);

        // C++:  void cv::VolumeSettings::setDepthFactor(float val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_VolumeSettings_setDepthFactor_10(IntPtr nativeObj, float val);

        // C++:  float cv::VolumeSettings::getDepthFactor()
        [DllImport(LIBNAME)]
        private static extern float ptcloud_VolumeSettings_getDepthFactor_10(IntPtr nativeObj);

        // C++:  void cv::VolumeSettings::setVoxelSize(float val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_VolumeSettings_setVoxelSize_10(IntPtr nativeObj, float val);

        // C++:  float cv::VolumeSettings::getVoxelSize()
        [DllImport(LIBNAME)]
        private static extern float ptcloud_VolumeSettings_getVoxelSize_10(IntPtr nativeObj);

        // C++:  void cv::VolumeSettings::setTsdfTruncateDistance(float val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_VolumeSettings_setTsdfTruncateDistance_10(IntPtr nativeObj, float val);

        // C++:  float cv::VolumeSettings::getTsdfTruncateDistance()
        [DllImport(LIBNAME)]
        private static extern float ptcloud_VolumeSettings_getTsdfTruncateDistance_10(IntPtr nativeObj);

        // C++:  void cv::VolumeSettings::setGradientDeltaFactor(float val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_VolumeSettings_setGradientDeltaFactor_10(IntPtr nativeObj, float val);

        // C++:  float cv::VolumeSettings::getGradientDeltaFactor()
        [DllImport(LIBNAME)]
        private static extern float ptcloud_VolumeSettings_getGradientDeltaFactor_10(IntPtr nativeObj);

        // C++:  void cv::VolumeSettings::setVolumeUnitHideThreshold(int val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_VolumeSettings_setVolumeUnitHideThreshold_10(IntPtr nativeObj, int val);

        // C++:  int cv::VolumeSettings::getVolumeUnitHideThreshold()
        [DllImport(LIBNAME)]
        private static extern int ptcloud_VolumeSettings_getVolumeUnitHideThreshold_10(IntPtr nativeObj);

        // C++:  void cv::VolumeSettings::setMaxDepth(float val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_VolumeSettings_setMaxDepth_10(IntPtr nativeObj, float val);

        // C++:  float cv::VolumeSettings::getMaxDepth()
        [DllImport(LIBNAME)]
        private static extern float ptcloud_VolumeSettings_getMaxDepth_10(IntPtr nativeObj);

        // C++:  void cv::VolumeSettings::setMaxWeight(int val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_VolumeSettings_setMaxWeight_10(IntPtr nativeObj, int val);

        // C++:  int cv::VolumeSettings::getMaxWeight()
        [DllImport(LIBNAME)]
        private static extern int ptcloud_VolumeSettings_getMaxWeight_10(IntPtr nativeObj);

        // C++:  void cv::VolumeSettings::setRaycastStepFactor(float val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_VolumeSettings_setRaycastStepFactor_10(IntPtr nativeObj, float val);

        // C++:  float cv::VolumeSettings::getRaycastStepFactor()
        [DllImport(LIBNAME)]
        private static extern float ptcloud_VolumeSettings_getRaycastStepFactor_10(IntPtr nativeObj);

        // C++:  void cv::VolumeSettings::setVolumePose(Mat val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_VolumeSettings_setVolumePose_10(IntPtr nativeObj, IntPtr val_nativeObj);

        // C++:  void cv::VolumeSettings::getVolumePose(Mat& val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_VolumeSettings_getVolumePose_10(IntPtr nativeObj, IntPtr val_nativeObj);

        // C++:  void cv::VolumeSettings::setVolumeResolution(Mat val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_VolumeSettings_setVolumeResolution_10(IntPtr nativeObj, IntPtr val_nativeObj);

        // C++:  void cv::VolumeSettings::getVolumeResolution(Mat& val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_VolumeSettings_getVolumeResolution_10(IntPtr nativeObj, IntPtr val_nativeObj);

        // C++:  void cv::VolumeSettings::getVolumeStrides(Mat& val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_VolumeSettings_getVolumeStrides_10(IntPtr nativeObj, IntPtr val_nativeObj);

        // C++:  void cv::VolumeSettings::setCameraIntegrateIntrinsics(Mat val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_VolumeSettings_setCameraIntegrateIntrinsics_10(IntPtr nativeObj, IntPtr val_nativeObj);

        // C++:  void cv::VolumeSettings::getCameraIntegrateIntrinsics(Mat& val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_VolumeSettings_getCameraIntegrateIntrinsics_10(IntPtr nativeObj, IntPtr val_nativeObj);

        // C++:  void cv::VolumeSettings::setCameraRaycastIntrinsics(Mat val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_VolumeSettings_setCameraRaycastIntrinsics_10(IntPtr nativeObj, IntPtr val_nativeObj);

        // C++:  void cv::VolumeSettings::getCameraRaycastIntrinsics(Mat& val)
        [DllImport(LIBNAME)]
        private static extern void ptcloud_VolumeSettings_getCameraRaycastIntrinsics_10(IntPtr nativeObj, IntPtr val_nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void ptcloud_VolumeSettings_delete(IntPtr nativeObj);

    }
}
