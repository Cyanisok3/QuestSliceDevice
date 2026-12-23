
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.PhotoModule
{
    public partial class Photo
    {

        //
        // C++:  void cv::seamlessClone(Mat src, Mat dst, Mat mask, Point p, Mat& blend, int flags)
        //

        /// <summary>
        ///  Performs seamless cloning to blend a region from a source image into a destination image.
        ///  This function is designed for local image editing, allowing changes restricted to a region
        ///  (manually selected as the ROI) to be applied effortlessly and seamlessly. These changes can
        ///  range from slight distortions to complete replacement by novel content @cite PM03.
        /// </summary>
        /// <param name="src">
        /// The source image (8-bit 3-channel), from which a region will be blended into the destination.
        /// </param>
        /// <param name="dst">
        /// The destination image (8-bit 3-channel), where the src image will be blended.
        /// </param>
        /// <param name="mask">
        /// A binary mask (8-bit, 1, 3, or 4-channel) specifying the region in the source image to blend.
        ///  Non-zero pixels indicate the region to be blended. If an empty Mat is provided, a mask with
        ///  all non-zero pixels is created internally.
        /// </param>
        /// <param name="p">
        /// The point where the center of the src image is placed in the dst image.
        /// </param>
        /// <param name="blend">
        /// The output image that stores the result of the seamless cloning. It has the same size and type as `dst`.
        /// </param>
        /// <param name="flags">
        /// Flags that control the type of cloning method, can take values of `cv::SeamlessCloneFlags`.
        /// </param>
        public static void seamlessClone(Mat src, Mat dst, Mat mask, in (double x, double y) p, Mat blend, int flags)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            blend?.ThrowIfDisposed();

            photo_Photo_seamlessClone_10(src._nativeObj, dst._nativeObj, mask._nativeObj, p.x, p.y, blend._nativeObj, flags);

        }

        //
        // C++:  void cv::correctChromaticAberration(Mat input_image, Mat coefficients, Mat& output_image, Size image_size, int calib_degree, int bayer_pattern = -1)
        //

        /// <summary>
        ///  Corrects lateral chromatic aberration in an image using polynomial distortion model.
        /// </summary>
        /// <remarks>
        ///  This function loads polynomial calibration data from the specified file and applies
        ///  a channel‐specific warp to remove chromatic aberration.
        ///  If @p input_image has one channel, it is assumed to be a raw Bayer image and is
        ///  first demosaiced using @p bayer_pattern. If it has three channels, it is treated
        ///  as a BGR image and @p bayer_pattern is ignored.
        ///  
        ///  Firstly, calibration needs to be done using apps/chromatic-aberration-calibration/ca_calibration.py on a photo of
        ///  a pattern of black discs on white background, included in opencv_extra/testdata/cv/cameracalibration/chromatic_aberration/chromatic_aberration_pattern_a3.png
        ///  
        ///  Calibration and correction are based on the algorithm described in @cite rudakova2013precise.
        ///  The chromatic aberration is modeled as a polynomial of some degree in red and blue channels compared to green.
        ///  In calibration, a photo of many black discs on white background is used, and the displacements
        ///  between the centres of discs in red and blue channels compared to green are minimized. The coefficients
        ///  are then saved in a yaml file which can be used with this function to correct lateral chromatic aberration.
        /// </remarks>
        /// <param name="input_image">
        /// Input BGR image to correct
        /// </param>
        /// <param name="coefficients">
        /// Coefficient model
        /// </param>
        /// <param name="output_image">
        /// Corrected BGR image
        /// </param>
        /// <param name="image_size">
        /// Size of images for the calibration coefficient model
        /// </param>
        /// <param name="calib_degree">
        /// Degree of the calibration coefficient model
        /// </param>
        /// <param name="bayer_pattern">
        /// Bayer pattern code (e.g. cv::COLOR_BayerBG2BGR) used for
        ///  demosaicing when @p input_image has one channel; ignored otherwise.
        /// </param>
        /// <remarks>
        ///  @sa loadChromaticAberrationParams, demosaicing
        /// </remarks>
        public static void correctChromaticAberration(Mat input_image, Mat coefficients, Mat output_image, in (double width, double height) image_size, int calib_degree, int bayer_pattern)
        {
            input_image?.ThrowIfDisposed();
            coefficients?.ThrowIfDisposed();
            output_image?.ThrowIfDisposed();

            photo_Photo_correctChromaticAberration_10(input_image._nativeObj, coefficients._nativeObj, output_image._nativeObj, image_size.width, image_size.height, calib_degree, bayer_pattern);

        }

        /// <summary>
        ///  Corrects lateral chromatic aberration in an image using polynomial distortion model.
        /// </summary>
        /// <remarks>
        ///  This function loads polynomial calibration data from the specified file and applies
        ///  a channel‐specific warp to remove chromatic aberration.
        ///  If @p input_image has one channel, it is assumed to be a raw Bayer image and is
        ///  first demosaiced using @p bayer_pattern. If it has three channels, it is treated
        ///  as a BGR image and @p bayer_pattern is ignored.
        ///  
        ///  Firstly, calibration needs to be done using apps/chromatic-aberration-calibration/ca_calibration.py on a photo of
        ///  a pattern of black discs on white background, included in opencv_extra/testdata/cv/cameracalibration/chromatic_aberration/chromatic_aberration_pattern_a3.png
        ///  
        ///  Calibration and correction are based on the algorithm described in @cite rudakova2013precise.
        ///  The chromatic aberration is modeled as a polynomial of some degree in red and blue channels compared to green.
        ///  In calibration, a photo of many black discs on white background is used, and the displacements
        ///  between the centres of discs in red and blue channels compared to green are minimized. The coefficients
        ///  are then saved in a yaml file which can be used with this function to correct lateral chromatic aberration.
        /// </remarks>
        /// <param name="input_image">
        /// Input BGR image to correct
        /// </param>
        /// <param name="coefficients">
        /// Coefficient model
        /// </param>
        /// <param name="output_image">
        /// Corrected BGR image
        /// </param>
        /// <param name="image_size">
        /// Size of images for the calibration coefficient model
        /// </param>
        /// <param name="calib_degree">
        /// Degree of the calibration coefficient model
        /// </param>
        /// <param name="bayer_pattern">
        /// Bayer pattern code (e.g. cv::COLOR_BayerBG2BGR) used for
        ///  demosaicing when @p input_image has one channel; ignored otherwise.
        /// </param>
        /// <remarks>
        ///  @sa loadChromaticAberrationParams, demosaicing
        /// </remarks>
        public static void correctChromaticAberration(Mat input_image, Mat coefficients, Mat output_image, in (double width, double height) image_size, int calib_degree)
        {
            input_image?.ThrowIfDisposed();
            coefficients?.ThrowIfDisposed();
            output_image?.ThrowIfDisposed();

            photo_Photo_correctChromaticAberration_11(input_image._nativeObj, coefficients._nativeObj, output_image._nativeObj, image_size.width, image_size.height, calib_degree);

        }
    }
}
