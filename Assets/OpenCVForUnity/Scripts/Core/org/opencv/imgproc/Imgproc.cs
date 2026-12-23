
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;
using Range = OpenCVForUnity.CoreModule.Range;

namespace OpenCVForUnity.ImgprocModule
{
    // C++: class Imgproc

    public partial class Imgproc
    {

        private const int IPL_BORDER_CONSTANT = 0;

        private const int IPL_BORDER_REPLICATE = 1;

        private const int IPL_BORDER_REFLECT = 2;

        private const int IPL_BORDER_WRAP = 3;

        private const int IPL_BORDER_REFLECT_101 = 4;

        private const int IPL_BORDER_TRANSPARENT = 5;

        /// <summary>
        /// C++: enum AdaptiveThresholdTypes (cv.AdaptiveThresholdTypes)
        /// </summary>
        public const int ADAPTIVE_THRESH_MEAN_C = 0;

        /// <summary>
        /// C++: enum AdaptiveThresholdTypes (cv.AdaptiveThresholdTypes)
        /// </summary>
        public const int ADAPTIVE_THRESH_GAUSSIAN_C = 1;

        /// <summary>
        /// C++: enum AlphaCompositeOperations (cv.AlphaCompositeOperations)
        /// </summary>
        public const int ALPHA_COMPOSITE_CLEAR = 0;

        /// <summary>
        /// C++: enum AlphaCompositeOperations (cv.AlphaCompositeOperations)
        /// </summary>
        public const int ALPHA_COMPOSITE_SOURCE = 1;

        /// <summary>
        /// C++: enum AlphaCompositeOperations (cv.AlphaCompositeOperations)
        /// </summary>
        public const int ALPHA_COMPOSITE_DEST = 2;

        /// <summary>
        /// C++: enum AlphaCompositeOperations (cv.AlphaCompositeOperations)
        /// </summary>
        public const int ALPHA_COMPOSITE_OVER = 3;

        /// <summary>
        /// C++: enum AlphaCompositeOperations (cv.AlphaCompositeOperations)
        /// </summary>
        public const int ALPHA_COMPOSITE_DEST_OVER = 4;

        /// <summary>
        /// C++: enum AlphaCompositeOperations (cv.AlphaCompositeOperations)
        /// </summary>
        public const int ALPHA_COMPOSITE_IN = 5;

        /// <summary>
        /// C++: enum AlphaCompositeOperations (cv.AlphaCompositeOperations)
        /// </summary>
        public const int ALPHA_COMPOSITE_DEST_IN = 6;

        /// <summary>
        /// C++: enum AlphaCompositeOperations (cv.AlphaCompositeOperations)
        /// </summary>
        public const int ALPHA_COMPOSITE_OUT = 7;

        /// <summary>
        /// C++: enum AlphaCompositeOperations (cv.AlphaCompositeOperations)
        /// </summary>
        public const int ALPHA_COMPOSITE_DEST_OUT = 8;

        /// <summary>
        /// C++: enum AlphaCompositeOperations (cv.AlphaCompositeOperations)
        /// </summary>
        public const int ALPHA_COMPOSITE_ATOP = 9;

        /// <summary>
        /// C++: enum AlphaCompositeOperations (cv.AlphaCompositeOperations)
        /// </summary>
        public const int ALPHA_COMPOSITE_DEST_ATOP = 10;

        /// <summary>
        /// C++: enum AlphaCompositeOperations (cv.AlphaCompositeOperations)
        /// </summary>
        public const int ALPHA_COMPOSITE_XOR = 11;

        /// <summary>
        /// C++: enum AlphaCompositeOperations (cv.AlphaCompositeOperations)
        /// </summary>
        public const int ALPHA_COMPOSITE_PLUS = 12;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGR2BGRA = 0;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGB2RGBA = COLOR_BGR2BGRA;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGRA2BGR = 1;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGBA2RGB = COLOR_BGRA2BGR;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGR2RGBA = 2;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGB2BGRA = COLOR_BGR2RGBA;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGBA2BGR = 3;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGRA2RGB = COLOR_RGBA2BGR;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGR2RGB = 4;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGB2BGR = COLOR_BGR2RGB;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGRA2RGBA = 5;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGBA2BGRA = COLOR_BGRA2RGBA;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGR2GRAY = 6;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGB2GRAY = 7;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_GRAY2BGR = 8;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_GRAY2RGB = COLOR_GRAY2BGR;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_GRAY2BGRA = 9;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_GRAY2RGBA = COLOR_GRAY2BGRA;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGRA2GRAY = 10;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGBA2GRAY = 11;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGR2BGR565 = 12;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGB2BGR565 = 13;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGR5652BGR = 14;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGR5652RGB = 15;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGRA2BGR565 = 16;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGBA2BGR565 = 17;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGR5652BGRA = 18;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGR5652RGBA = 19;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_GRAY2BGR565 = 20;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGR5652GRAY = 21;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGR2BGR555 = 22;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGB2BGR555 = 23;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGR5552BGR = 24;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGR5552RGB = 25;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGRA2BGR555 = 26;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGBA2BGR555 = 27;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGR5552BGRA = 28;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGR5552RGBA = 29;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_GRAY2BGR555 = 30;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGR5552GRAY = 31;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGR2XYZ = 32;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGB2XYZ = 33;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_XYZ2BGR = 34;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_XYZ2RGB = 35;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGR2YCrCb = 36;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGB2YCrCb = 37;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YCrCb2BGR = 38;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YCrCb2RGB = 39;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGR2HSV = 40;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGB2HSV = 41;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGR2Lab = 44;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGB2Lab = 45;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGR2Luv = 50;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGB2Luv = 51;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGR2HLS = 52;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGB2HLS = 53;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_HSV2BGR = 54;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_HSV2RGB = 55;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_Lab2BGR = 56;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_Lab2RGB = 57;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_Luv2BGR = 58;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_Luv2RGB = 59;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_HLS2BGR = 60;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_HLS2RGB = 61;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGR2HSV_FULL = 66;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGB2HSV_FULL = 67;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGR2HLS_FULL = 68;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGB2HLS_FULL = 69;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_HSV2BGR_FULL = 70;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_HSV2RGB_FULL = 71;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_HLS2BGR_FULL = 72;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_HLS2RGB_FULL = 73;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_LBGR2Lab = 74;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_LRGB2Lab = 75;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_LBGR2Luv = 76;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_LRGB2Luv = 77;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_Lab2LBGR = 78;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_Lab2LRGB = 79;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_Luv2LBGR = 80;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_Luv2LRGB = 81;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGR2YUV = 82;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGB2YUV = 83;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2BGR = 84;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2RGB = 85;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2RGB_NV12 = 90;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2BGR_NV12 = 91;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2RGB_NV21 = 92;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2BGR_NV21 = 93;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV420sp2RGB = COLOR_YUV2RGB_NV21;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV420sp2BGR = COLOR_YUV2BGR_NV21;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2RGBA_NV12 = 94;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2BGRA_NV12 = 95;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2RGBA_NV21 = 96;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2BGRA_NV21 = 97;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV420sp2RGBA = COLOR_YUV2RGBA_NV21;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV420sp2BGRA = COLOR_YUV2BGRA_NV21;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2RGB_YV12 = 98;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2BGR_YV12 = 99;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2RGB_IYUV = 100;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2BGR_IYUV = 101;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2RGB_I420 = COLOR_YUV2RGB_IYUV;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2BGR_I420 = COLOR_YUV2BGR_IYUV;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV420p2RGB = COLOR_YUV2RGB_YV12;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV420p2BGR = COLOR_YUV2BGR_YV12;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2RGBA_YV12 = 102;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2BGRA_YV12 = 103;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2RGBA_IYUV = 104;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2BGRA_IYUV = 105;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2RGBA_I420 = COLOR_YUV2RGBA_IYUV;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2BGRA_I420 = COLOR_YUV2BGRA_IYUV;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV420p2RGBA = COLOR_YUV2RGBA_YV12;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV420p2BGRA = COLOR_YUV2BGRA_YV12;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2GRAY_420 = 106;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2GRAY_NV21 = COLOR_YUV2GRAY_420;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2GRAY_NV12 = COLOR_YUV2GRAY_420;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2GRAY_YV12 = COLOR_YUV2GRAY_420;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2GRAY_IYUV = COLOR_YUV2GRAY_420;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2GRAY_I420 = COLOR_YUV2GRAY_420;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV420sp2GRAY = COLOR_YUV2GRAY_420;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV420p2GRAY = COLOR_YUV2GRAY_420;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2RGB_UYVY = 107;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2BGR_UYVY = 108;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2RGB_Y422 = COLOR_YUV2RGB_UYVY;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2BGR_Y422 = COLOR_YUV2BGR_UYVY;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2RGB_UYNV = COLOR_YUV2RGB_UYVY;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2BGR_UYNV = COLOR_YUV2BGR_UYVY;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2RGBA_UYVY = 111;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2BGRA_UYVY = 112;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2RGBA_Y422 = COLOR_YUV2RGBA_UYVY;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2BGRA_Y422 = COLOR_YUV2BGRA_UYVY;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2RGBA_UYNV = COLOR_YUV2RGBA_UYVY;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2BGRA_UYNV = COLOR_YUV2BGRA_UYVY;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2RGB_YUY2 = 115;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2BGR_YUY2 = 116;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2RGB_YVYU = 117;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2BGR_YVYU = 118;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2RGB_YUYV = COLOR_YUV2RGB_YUY2;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2BGR_YUYV = COLOR_YUV2BGR_YUY2;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2RGB_YUNV = COLOR_YUV2RGB_YUY2;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2BGR_YUNV = COLOR_YUV2BGR_YUY2;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2RGBA_YUY2 = 119;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2BGRA_YUY2 = 120;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2RGBA_YVYU = 121;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2BGRA_YVYU = 122;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2RGBA_YUYV = COLOR_YUV2RGBA_YUY2;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2BGRA_YUYV = COLOR_YUV2BGRA_YUY2;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2RGBA_YUNV = COLOR_YUV2RGBA_YUY2;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2BGRA_YUNV = COLOR_YUV2BGRA_YUY2;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2GRAY_UYVY = 123;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2GRAY_YUY2 = 124;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2GRAY_Y422 = COLOR_YUV2GRAY_UYVY;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2GRAY_UYNV = COLOR_YUV2GRAY_UYVY;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2GRAY_YVYU = COLOR_YUV2GRAY_YUY2;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2GRAY_YUYV = COLOR_YUV2GRAY_YUY2;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_YUV2GRAY_YUNV = COLOR_YUV2GRAY_YUY2;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGBA2mRGBA = 125;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_mRGBA2RGBA = 126;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGB2YUV_I420 = 127;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGR2YUV_I420 = 128;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGB2YUV_IYUV = COLOR_RGB2YUV_I420;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGR2YUV_IYUV = COLOR_BGR2YUV_I420;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGBA2YUV_I420 = 129;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGRA2YUV_I420 = 130;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGBA2YUV_IYUV = COLOR_RGBA2YUV_I420;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGRA2YUV_IYUV = COLOR_BGRA2YUV_I420;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGB2YUV_YV12 = 131;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGR2YUV_YV12 = 132;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGBA2YUV_YV12 = 133;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGRA2YUV_YV12 = 134;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerBG2BGR = 46;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerGB2BGR = 47;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerRG2BGR = 48;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerGR2BGR = 49;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerRGGB2BGR = COLOR_BayerBG2BGR;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerGRBG2BGR = COLOR_BayerGB2BGR;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerBGGR2BGR = COLOR_BayerRG2BGR;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerGBRG2BGR = COLOR_BayerGR2BGR;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerRGGB2RGB = COLOR_BayerBGGR2BGR;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerGRBG2RGB = COLOR_BayerGBRG2BGR;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerBGGR2RGB = COLOR_BayerRGGB2BGR;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerGBRG2RGB = COLOR_BayerGRBG2BGR;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerBG2RGB = COLOR_BayerRG2BGR;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerGB2RGB = COLOR_BayerGR2BGR;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerRG2RGB = COLOR_BayerBG2BGR;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerGR2RGB = COLOR_BayerGB2BGR;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerBG2GRAY = 86;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerGB2GRAY = 87;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerRG2GRAY = 88;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerGR2GRAY = 89;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerRGGB2GRAY = COLOR_BayerBG2GRAY;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerGRBG2GRAY = COLOR_BayerGB2GRAY;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerBGGR2GRAY = COLOR_BayerRG2GRAY;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerGBRG2GRAY = COLOR_BayerGR2GRAY;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerBG2BGR_VNG = 62;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerGB2BGR_VNG = 63;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerRG2BGR_VNG = 64;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerGR2BGR_VNG = 65;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerRGGB2BGR_VNG = COLOR_BayerBG2BGR_VNG;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerGRBG2BGR_VNG = COLOR_BayerGB2BGR_VNG;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerBGGR2BGR_VNG = COLOR_BayerRG2BGR_VNG;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerGBRG2BGR_VNG = COLOR_BayerGR2BGR_VNG;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerRGGB2RGB_VNG = COLOR_BayerBGGR2BGR_VNG;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerGRBG2RGB_VNG = COLOR_BayerGBRG2BGR_VNG;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerBGGR2RGB_VNG = COLOR_BayerRGGB2BGR_VNG;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerGBRG2RGB_VNG = COLOR_BayerGRBG2BGR_VNG;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerBG2RGB_VNG = COLOR_BayerRG2BGR_VNG;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerGB2RGB_VNG = COLOR_BayerGR2BGR_VNG;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerRG2RGB_VNG = COLOR_BayerBG2BGR_VNG;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerGR2RGB_VNG = COLOR_BayerGB2BGR_VNG;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerBG2BGR_EA = 135;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerGB2BGR_EA = 136;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerRG2BGR_EA = 137;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerGR2BGR_EA = 138;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerRGGB2BGR_EA = COLOR_BayerBG2BGR_EA;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerGRBG2BGR_EA = COLOR_BayerGB2BGR_EA;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerBGGR2BGR_EA = COLOR_BayerRG2BGR_EA;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerGBRG2BGR_EA = COLOR_BayerGR2BGR_EA;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerRGGB2RGB_EA = COLOR_BayerBGGR2BGR_EA;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerGRBG2RGB_EA = COLOR_BayerGBRG2BGR_EA;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerBGGR2RGB_EA = COLOR_BayerRGGB2BGR_EA;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerGBRG2RGB_EA = COLOR_BayerGRBG2BGR_EA;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerBG2RGB_EA = COLOR_BayerRG2BGR_EA;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerGB2RGB_EA = COLOR_BayerGR2BGR_EA;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerRG2RGB_EA = COLOR_BayerBG2BGR_EA;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerGR2RGB_EA = COLOR_BayerGB2BGR_EA;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerBG2BGRA = 139;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerGB2BGRA = 140;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerRG2BGRA = 141;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerGR2BGRA = 142;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerRGGB2BGRA = COLOR_BayerBG2BGRA;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerGRBG2BGRA = COLOR_BayerGB2BGRA;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerBGGR2BGRA = COLOR_BayerRG2BGRA;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerGBRG2BGRA = COLOR_BayerGR2BGRA;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerRGGB2RGBA = COLOR_BayerBGGR2BGRA;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerGRBG2RGBA = COLOR_BayerGBRG2BGRA;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerBGGR2RGBA = COLOR_BayerRGGB2BGRA;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerGBRG2RGBA = COLOR_BayerGRBG2BGRA;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerBG2RGBA = COLOR_BayerRG2BGRA;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerGB2RGBA = COLOR_BayerGR2BGRA;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerRG2RGBA = COLOR_BayerBG2BGRA;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BayerGR2RGBA = COLOR_BayerGB2BGRA;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGB2YUV_UYVY = 143;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGR2YUV_UYVY = 144;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGB2YUV_Y422 = COLOR_RGB2YUV_UYVY;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGR2YUV_Y422 = COLOR_BGR2YUV_UYVY;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGB2YUV_UYNV = COLOR_RGB2YUV_UYVY;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGR2YUV_UYNV = COLOR_BGR2YUV_UYVY;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGBA2YUV_UYVY = 145;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGRA2YUV_UYVY = 146;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGBA2YUV_Y422 = COLOR_RGBA2YUV_UYVY;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGRA2YUV_Y422 = COLOR_BGRA2YUV_UYVY;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGBA2YUV_UYNV = COLOR_RGBA2YUV_UYVY;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGRA2YUV_UYNV = COLOR_BGRA2YUV_UYVY;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGB2YUV_YUY2 = 147;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGR2YUV_YUY2 = 148;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGB2YUV_YVYU = 149;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGR2YUV_YVYU = 150;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGB2YUV_YUYV = COLOR_RGB2YUV_YUY2;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGR2YUV_YUYV = COLOR_BGR2YUV_YUY2;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGB2YUV_YUNV = COLOR_RGB2YUV_YUY2;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGR2YUV_YUNV = COLOR_BGR2YUV_YUY2;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGBA2YUV_YUY2 = 151;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGRA2YUV_YUY2 = 152;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGBA2YUV_YVYU = 153;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGRA2YUV_YVYU = 154;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGBA2YUV_YUYV = COLOR_RGBA2YUV_YUY2;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGRA2YUV_YUYV = COLOR_BGRA2YUV_YUY2;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGBA2YUV_YUNV = COLOR_RGBA2YUV_YUY2;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGRA2YUV_YUNV = COLOR_BGRA2YUV_YUY2;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_BGR2Oklab = 155;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_RGB2Oklab = 156;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_Oklab2BGR = 157;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_Oklab2RGB = 158;

        /// <summary>
        /// C++: enum ColorConversionCodes (cv.ColorConversionCodes)
        /// </summary>
        public const int COLOR_COLORCVT_MAX = 159;

        /// <summary>
        /// C++: enum ColormapTypes (cv.ColormapTypes)
        /// </summary>
        public const int COLORMAP_AUTUMN = 0;

        /// <summary>
        /// C++: enum ColormapTypes (cv.ColormapTypes)
        /// </summary>
        public const int COLORMAP_BONE = 1;

        /// <summary>
        /// C++: enum ColormapTypes (cv.ColormapTypes)
        /// </summary>
        public const int COLORMAP_JET = 2;

        /// <summary>
        /// C++: enum ColormapTypes (cv.ColormapTypes)
        /// </summary>
        public const int COLORMAP_WINTER = 3;

        /// <summary>
        /// C++: enum ColormapTypes (cv.ColormapTypes)
        /// </summary>
        public const int COLORMAP_RAINBOW = 4;

        /// <summary>
        /// C++: enum ColormapTypes (cv.ColormapTypes)
        /// </summary>
        public const int COLORMAP_OCEAN = 5;

        /// <summary>
        /// C++: enum ColormapTypes (cv.ColormapTypes)
        /// </summary>
        public const int COLORMAP_SUMMER = 6;

        /// <summary>
        /// C++: enum ColormapTypes (cv.ColormapTypes)
        /// </summary>
        public const int COLORMAP_SPRING = 7;

        /// <summary>
        /// C++: enum ColormapTypes (cv.ColormapTypes)
        /// </summary>
        public const int COLORMAP_COOL = 8;

        /// <summary>
        /// C++: enum ColormapTypes (cv.ColormapTypes)
        /// </summary>
        public const int COLORMAP_HSV = 9;

        /// <summary>
        /// C++: enum ColormapTypes (cv.ColormapTypes)
        /// </summary>
        public const int COLORMAP_PINK = 10;

        /// <summary>
        /// C++: enum ColormapTypes (cv.ColormapTypes)
        /// </summary>
        public const int COLORMAP_HOT = 11;

        /// <summary>
        /// C++: enum ColormapTypes (cv.ColormapTypes)
        /// </summary>
        public const int COLORMAP_PARULA = 12;

        /// <summary>
        /// C++: enum ColormapTypes (cv.ColormapTypes)
        /// </summary>
        public const int COLORMAP_MAGMA = 13;

        /// <summary>
        /// C++: enum ColormapTypes (cv.ColormapTypes)
        /// </summary>
        public const int COLORMAP_INFERNO = 14;

        /// <summary>
        /// C++: enum ColormapTypes (cv.ColormapTypes)
        /// </summary>
        public const int COLORMAP_PLASMA = 15;

        /// <summary>
        /// C++: enum ColormapTypes (cv.ColormapTypes)
        /// </summary>
        public const int COLORMAP_VIRIDIS = 16;

        /// <summary>
        /// C++: enum ColormapTypes (cv.ColormapTypes)
        /// </summary>
        public const int COLORMAP_CIVIDIS = 17;

        /// <summary>
        /// C++: enum ColormapTypes (cv.ColormapTypes)
        /// </summary>
        public const int COLORMAP_TWILIGHT = 18;

        /// <summary>
        /// C++: enum ColormapTypes (cv.ColormapTypes)
        /// </summary>
        public const int COLORMAP_TWILIGHT_SHIFTED = 19;

        /// <summary>
        /// C++: enum ColormapTypes (cv.ColormapTypes)
        /// </summary>
        public const int COLORMAP_TURBO = 20;

        /// <summary>
        /// C++: enum ColormapTypes (cv.ColormapTypes)
        /// </summary>
        public const int COLORMAP_DEEPGREEN = 21;

        /// <summary>
        /// C++: enum ConnectedComponentsAlgorithmsTypes (cv.ConnectedComponentsAlgorithmsTypes)
        /// </summary>
        public const int CCL_DEFAULT = -1;

        /// <summary>
        /// C++: enum ConnectedComponentsAlgorithmsTypes (cv.ConnectedComponentsAlgorithmsTypes)
        /// </summary>
        public const int CCL_WU = 0;

        /// <summary>
        /// C++: enum ConnectedComponentsAlgorithmsTypes (cv.ConnectedComponentsAlgorithmsTypes)
        /// </summary>
        public const int CCL_GRANA = 1;

        /// <summary>
        /// C++: enum ConnectedComponentsAlgorithmsTypes (cv.ConnectedComponentsAlgorithmsTypes)
        /// </summary>
        public const int CCL_BOLELLI = 2;

        /// <summary>
        /// C++: enum ConnectedComponentsAlgorithmsTypes (cv.ConnectedComponentsAlgorithmsTypes)
        /// </summary>
        public const int CCL_SAUF = 3;

        /// <summary>
        /// C++: enum ConnectedComponentsAlgorithmsTypes (cv.ConnectedComponentsAlgorithmsTypes)
        /// </summary>
        public const int CCL_BBDT = 4;

        /// <summary>
        /// C++: enum ConnectedComponentsAlgorithmsTypes (cv.ConnectedComponentsAlgorithmsTypes)
        /// </summary>
        public const int CCL_SPAGHETTI = 5;

        /// <summary>
        /// C++: enum ConnectedComponentsTypes (cv.ConnectedComponentsTypes)
        /// </summary>
        public const int CC_STAT_LEFT = 0;

        /// <summary>
        /// C++: enum ConnectedComponentsTypes (cv.ConnectedComponentsTypes)
        /// </summary>
        public const int CC_STAT_TOP = 1;

        /// <summary>
        /// C++: enum ConnectedComponentsTypes (cv.ConnectedComponentsTypes)
        /// </summary>
        public const int CC_STAT_WIDTH = 2;

        /// <summary>
        /// C++: enum ConnectedComponentsTypes (cv.ConnectedComponentsTypes)
        /// </summary>
        public const int CC_STAT_HEIGHT = 3;

        /// <summary>
        /// C++: enum ConnectedComponentsTypes (cv.ConnectedComponentsTypes)
        /// </summary>
        public const int CC_STAT_AREA = 4;

        /// <summary>
        /// C++: enum ConnectedComponentsTypes (cv.ConnectedComponentsTypes)
        /// </summary>
        public const int CC_STAT_MAX = 5;

        /// <summary>
        /// C++: enum ContourApproximationModes (cv.ContourApproximationModes)
        /// </summary>
        public const int CHAIN_CODE = 0;

        /// <summary>
        /// C++: enum ContourApproximationModes (cv.ContourApproximationModes)
        /// </summary>
        public const int CHAIN_APPROX_NONE = 1;

        /// <summary>
        /// C++: enum ContourApproximationModes (cv.ContourApproximationModes)
        /// </summary>
        public const int CHAIN_APPROX_SIMPLE = 2;

        /// <summary>
        /// C++: enum ContourApproximationModes (cv.ContourApproximationModes)
        /// </summary>
        public const int CHAIN_APPROX_TC89_L1 = 3;

        /// <summary>
        /// C++: enum ContourApproximationModes (cv.ContourApproximationModes)
        /// </summary>
        public const int CHAIN_APPROX_TC89_KCOS = 4;

        /// <summary>
        /// C++: enum ContourApproximationModes (cv.ContourApproximationModes)
        /// </summary>
        public const int LINK_RUNS = 5;

        /// <summary>
        /// C++: enum DistanceTransformLabelTypes (cv.DistanceTransformLabelTypes)
        /// </summary>
        public const int DIST_LABEL_CCOMP = 0;

        /// <summary>
        /// C++: enum DistanceTransformLabelTypes (cv.DistanceTransformLabelTypes)
        /// </summary>
        public const int DIST_LABEL_PIXEL = 1;

        /// <summary>
        /// C++: enum DistanceTransformMasks (cv.DistanceTransformMasks)
        /// </summary>
        public const int DIST_MASK_3 = 3;

        /// <summary>
        /// C++: enum DistanceTransformMasks (cv.DistanceTransformMasks)
        /// </summary>
        public const int DIST_MASK_5 = 5;

        /// <summary>
        /// C++: enum DistanceTransformMasks (cv.DistanceTransformMasks)
        /// </summary>
        public const int DIST_MASK_PRECISE = 0;

        /// <summary>
        /// C++: enum FloodFillFlags (cv.FloodFillFlags)
        /// </summary>
        public const int FLOODFILL_FIXED_RANGE = 1 << 16;

        /// <summary>
        /// C++: enum FloodFillFlags (cv.FloodFillFlags)
        /// </summary>
        public const int FLOODFILL_MASK_ONLY = 1 << 17;

        /// <summary>
        /// C++: enum GrabCutClasses (cv.GrabCutClasses)
        /// </summary>
        public const int GC_BGD = 0;

        /// <summary>
        /// C++: enum GrabCutClasses (cv.GrabCutClasses)
        /// </summary>
        public const int GC_FGD = 1;

        /// <summary>
        /// C++: enum GrabCutClasses (cv.GrabCutClasses)
        /// </summary>
        public const int GC_PR_BGD = 2;

        /// <summary>
        /// C++: enum GrabCutClasses (cv.GrabCutClasses)
        /// </summary>
        public const int GC_PR_FGD = 3;

        /// <summary>
        /// C++: enum GrabCutModes (cv.GrabCutModes)
        /// </summary>
        public const int GC_INIT_WITH_RECT = 0;

        /// <summary>
        /// C++: enum GrabCutModes (cv.GrabCutModes)
        /// </summary>
        public const int GC_INIT_WITH_MASK = 1;

        /// <summary>
        /// C++: enum GrabCutModes (cv.GrabCutModes)
        /// </summary>
        public const int GC_EVAL = 2;

        /// <summary>
        /// C++: enum GrabCutModes (cv.GrabCutModes)
        /// </summary>
        public const int GC_EVAL_FREEZE_MODEL = 3;

        /// <summary>
        /// C++: enum HersheyFonts (cv.HersheyFonts)
        /// </summary>
        public const int FONT_HERSHEY_SIMPLEX = 0;

        /// <summary>
        /// C++: enum HersheyFonts (cv.HersheyFonts)
        /// </summary>
        public const int FONT_HERSHEY_PLAIN = 1;

        /// <summary>
        /// C++: enum HersheyFonts (cv.HersheyFonts)
        /// </summary>
        public const int FONT_HERSHEY_DUPLEX = 2;

        /// <summary>
        /// C++: enum HersheyFonts (cv.HersheyFonts)
        /// </summary>
        public const int FONT_HERSHEY_COMPLEX = 3;

        /// <summary>
        /// C++: enum HersheyFonts (cv.HersheyFonts)
        /// </summary>
        public const int FONT_HERSHEY_TRIPLEX = 4;

        /// <summary>
        /// C++: enum HersheyFonts (cv.HersheyFonts)
        /// </summary>
        public const int FONT_HERSHEY_COMPLEX_SMALL = 5;

        /// <summary>
        /// C++: enum HersheyFonts (cv.HersheyFonts)
        /// </summary>
        public const int FONT_HERSHEY_SCRIPT_SIMPLEX = 6;

        /// <summary>
        /// C++: enum HersheyFonts (cv.HersheyFonts)
        /// </summary>
        public const int FONT_HERSHEY_SCRIPT_COMPLEX = 7;

        /// <summary>
        /// C++: enum HersheyFonts (cv.HersheyFonts)
        /// </summary>
        public const int FONT_ITALIC = 16;

        /// <summary>
        /// C++: enum HistCompMethods (cv.HistCompMethods)
        /// </summary>
        public const int HISTCMP_CORREL = 0;

        /// <summary>
        /// C++: enum HistCompMethods (cv.HistCompMethods)
        /// </summary>
        public const int HISTCMP_CHISQR = 1;

        /// <summary>
        /// C++: enum HistCompMethods (cv.HistCompMethods)
        /// </summary>
        public const int HISTCMP_INTERSECT = 2;

        /// <summary>
        /// C++: enum HistCompMethods (cv.HistCompMethods)
        /// </summary>
        public const int HISTCMP_BHATTACHARYYA = 3;

        /// <summary>
        /// C++: enum HistCompMethods (cv.HistCompMethods)
        /// </summary>
        public const int HISTCMP_HELLINGER = HISTCMP_BHATTACHARYYA;

        /// <summary>
        /// C++: enum HistCompMethods (cv.HistCompMethods)
        /// </summary>
        public const int HISTCMP_CHISQR_ALT = 4;

        /// <summary>
        /// C++: enum HistCompMethods (cv.HistCompMethods)
        /// </summary>
        public const int HISTCMP_KL_DIV = 5;

        /// <summary>
        /// C++: enum HoughModes (cv.HoughModes)
        /// </summary>
        public const int HOUGH_STANDARD = 0;

        /// <summary>
        /// C++: enum HoughModes (cv.HoughModes)
        /// </summary>
        public const int HOUGH_PROBABILISTIC = 1;

        /// <summary>
        /// C++: enum HoughModes (cv.HoughModes)
        /// </summary>
        public const int HOUGH_MULTI_SCALE = 2;

        /// <summary>
        /// C++: enum HoughModes (cv.HoughModes)
        /// </summary>
        public const int HOUGH_GRADIENT = 3;

        /// <summary>
        /// C++: enum HoughModes (cv.HoughModes)
        /// </summary>
        public const int HOUGH_GRADIENT_ALT = 4;

        /// <summary>
        /// C++: enum InterpolationFlags (cv.InterpolationFlags)
        /// </summary>
        public const int INTER_NEAREST = 0;

        /// <summary>
        /// C++: enum InterpolationFlags (cv.InterpolationFlags)
        /// </summary>
        public const int INTER_LINEAR = 1;

        /// <summary>
        /// C++: enum InterpolationFlags (cv.InterpolationFlags)
        /// </summary>
        public const int INTER_CUBIC = 2;

        /// <summary>
        /// C++: enum InterpolationFlags (cv.InterpolationFlags)
        /// </summary>
        public const int INTER_AREA = 3;

        /// <summary>
        /// C++: enum InterpolationFlags (cv.InterpolationFlags)
        /// </summary>
        public const int INTER_LANCZOS4 = 4;

        /// <summary>
        /// C++: enum InterpolationFlags (cv.InterpolationFlags)
        /// </summary>
        public const int INTER_LINEAR_EXACT = 5;

        /// <summary>
        /// C++: enum InterpolationFlags (cv.InterpolationFlags)
        /// </summary>
        public const int INTER_NEAREST_EXACT = 6;

        /// <summary>
        /// C++: enum InterpolationFlags (cv.InterpolationFlags)
        /// </summary>
        public const int INTER_MAX = 7;

        /// <summary>
        /// C++: enum InterpolationFlags (cv.InterpolationFlags)
        /// </summary>
        public const int WARP_FILL_OUTLIERS = 8;

        /// <summary>
        /// C++: enum InterpolationFlags (cv.InterpolationFlags)
        /// </summary>
        public const int WARP_INVERSE_MAP = 16;

        /// <summary>
        /// C++: enum InterpolationFlags (cv.InterpolationFlags)
        /// </summary>
        public const int WARP_RELATIVE_MAP = 32;

        /// <summary>
        /// C++: enum InterpolationMasks (cv.InterpolationMasks)
        /// </summary>
        public const int INTER_BITS = 5;

        /// <summary>
        /// C++: enum InterpolationMasks (cv.InterpolationMasks)
        /// </summary>
        public const int INTER_BITS2 = INTER_BITS * 2;

        /// <summary>
        /// C++: enum InterpolationMasks (cv.InterpolationMasks)
        /// </summary>
        public const int INTER_TAB_SIZE = 1 << INTER_BITS;

        /// <summary>
        /// C++: enum InterpolationMasks (cv.InterpolationMasks)
        /// </summary>
        public const int INTER_TAB_SIZE2 = INTER_TAB_SIZE * INTER_TAB_SIZE;

        /// <summary>
        /// C++: enum LineSegmentDetectorModes (cv.LineSegmentDetectorModes)
        /// </summary>
        public const int LSD_REFINE_NONE = 0;

        /// <summary>
        /// C++: enum LineSegmentDetectorModes (cv.LineSegmentDetectorModes)
        /// </summary>
        public const int LSD_REFINE_STD = 1;

        /// <summary>
        /// C++: enum LineSegmentDetectorModes (cv.LineSegmentDetectorModes)
        /// </summary>
        public const int LSD_REFINE_ADV = 2;

        /// <summary>
        /// C++: enum LineTypes (cv.LineTypes)
        /// </summary>
        public const int FILLED = -1;

        /// <summary>
        /// C++: enum LineTypes (cv.LineTypes)
        /// </summary>
        public const int LINE_4 = 4;

        /// <summary>
        /// C++: enum LineTypes (cv.LineTypes)
        /// </summary>
        public const int LINE_8 = 8;

        /// <summary>
        /// C++: enum LineTypes (cv.LineTypes)
        /// </summary>
        public const int LINE_AA = 16;

        /// <summary>
        /// C++: enum MarkerTypes (cv.MarkerTypes)
        /// </summary>
        public const int MARKER_CROSS = 0;

        /// <summary>
        /// C++: enum MarkerTypes (cv.MarkerTypes)
        /// </summary>
        public const int MARKER_TILTED_CROSS = 1;

        /// <summary>
        /// C++: enum MarkerTypes (cv.MarkerTypes)
        /// </summary>
        public const int MARKER_STAR = 2;

        /// <summary>
        /// C++: enum MarkerTypes (cv.MarkerTypes)
        /// </summary>
        public const int MARKER_DIAMOND = 3;

        /// <summary>
        /// C++: enum MarkerTypes (cv.MarkerTypes)
        /// </summary>
        public const int MARKER_SQUARE = 4;

        /// <summary>
        /// C++: enum MarkerTypes (cv.MarkerTypes)
        /// </summary>
        public const int MARKER_TRIANGLE_UP = 5;

        /// <summary>
        /// C++: enum MarkerTypes (cv.MarkerTypes)
        /// </summary>
        public const int MARKER_TRIANGLE_DOWN = 6;

        /// <summary>
        /// C++: enum MorphShapes (cv.MorphShapes)
        /// </summary>
        public const int MORPH_RECT = 0;

        /// <summary>
        /// C++: enum MorphShapes (cv.MorphShapes)
        /// </summary>
        public const int MORPH_CROSS = 1;

        /// <summary>
        /// C++: enum MorphShapes (cv.MorphShapes)
        /// </summary>
        public const int MORPH_ELLIPSE = 2;

        /// <summary>
        /// C++: enum MorphShapes (cv.MorphShapes)
        /// </summary>
        public const int MORPH_DIAMOND = 3;

        /// <summary>
        /// C++: enum MorphTypes (cv.MorphTypes)
        /// </summary>
        public const int MORPH_ERODE = 0;

        /// <summary>
        /// C++: enum MorphTypes (cv.MorphTypes)
        /// </summary>
        public const int MORPH_DILATE = 1;

        /// <summary>
        /// C++: enum MorphTypes (cv.MorphTypes)
        /// </summary>
        public const int MORPH_OPEN = 2;

        /// <summary>
        /// C++: enum MorphTypes (cv.MorphTypes)
        /// </summary>
        public const int MORPH_CLOSE = 3;

        /// <summary>
        /// C++: enum MorphTypes (cv.MorphTypes)
        /// </summary>
        public const int MORPH_GRADIENT = 4;

        /// <summary>
        /// C++: enum MorphTypes (cv.MorphTypes)
        /// </summary>
        public const int MORPH_TOPHAT = 5;

        /// <summary>
        /// C++: enum MorphTypes (cv.MorphTypes)
        /// </summary>
        public const int MORPH_BLACKHAT = 6;

        /// <summary>
        /// C++: enum MorphTypes (cv.MorphTypes)
        /// </summary>
        public const int MORPH_HITMISS = 7;

        /// <summary>
        /// C++: enum PutTextFlags (cv.PutTextFlags)
        /// </summary>
        public const int PUT_TEXT_ALIGN_LEFT = 0;

        /// <summary>
        /// C++: enum PutTextFlags (cv.PutTextFlags)
        /// </summary>
        public const int PUT_TEXT_ALIGN_CENTER = 1;

        /// <summary>
        /// C++: enum PutTextFlags (cv.PutTextFlags)
        /// </summary>
        public const int PUT_TEXT_ALIGN_RIGHT = 2;

        /// <summary>
        /// C++: enum PutTextFlags (cv.PutTextFlags)
        /// </summary>
        public const int PUT_TEXT_ALIGN_MASK = 3;

        /// <summary>
        /// C++: enum PutTextFlags (cv.PutTextFlags)
        /// </summary>
        public const int PUT_TEXT_ORIGIN_TL = 0;

        /// <summary>
        /// C++: enum PutTextFlags (cv.PutTextFlags)
        /// </summary>
        public const int PUT_TEXT_ORIGIN_BL = 32;

        /// <summary>
        /// C++: enum PutTextFlags (cv.PutTextFlags)
        /// </summary>
        public const int PUT_TEXT_WRAP = 128;

        /// <summary>
        /// C++: enum RetrievalModes (cv.RetrievalModes)
        /// </summary>
        public const int RETR_EXTERNAL = 0;

        /// <summary>
        /// C++: enum RetrievalModes (cv.RetrievalModes)
        /// </summary>
        public const int RETR_LIST = 1;

        /// <summary>
        /// C++: enum RetrievalModes (cv.RetrievalModes)
        /// </summary>
        public const int RETR_CCOMP = 2;

        /// <summary>
        /// C++: enum RetrievalModes (cv.RetrievalModes)
        /// </summary>
        public const int RETR_TREE = 3;

        /// <summary>
        /// C++: enum RetrievalModes (cv.RetrievalModes)
        /// </summary>
        public const int RETR_FLOODFILL = 4;

        /// <summary>
        /// C++: enum ShapeMatchModes (cv.ShapeMatchModes)
        /// </summary>
        public const int CONTOURS_MATCH_I1 = 1;

        /// <summary>
        /// C++: enum ShapeMatchModes (cv.ShapeMatchModes)
        /// </summary>
        public const int CONTOURS_MATCH_I2 = 2;

        /// <summary>
        /// C++: enum ShapeMatchModes (cv.ShapeMatchModes)
        /// </summary>
        public const int CONTOURS_MATCH_I3 = 3;

        /// <summary>
        /// C++: enum SpecialFilter (cv.SpecialFilter)
        /// </summary>
        public const int FILTER_SCHARR = -1;

        /// <summary>
        /// C++: enum TemplateMatchModes (cv.TemplateMatchModes)
        /// </summary>
        public const int TM_SQDIFF = 0;

        /// <summary>
        /// C++: enum TemplateMatchModes (cv.TemplateMatchModes)
        /// </summary>
        public const int TM_SQDIFF_NORMED = 1;

        /// <summary>
        /// C++: enum TemplateMatchModes (cv.TemplateMatchModes)
        /// </summary>
        public const int TM_CCORR = 2;

        /// <summary>
        /// C++: enum TemplateMatchModes (cv.TemplateMatchModes)
        /// </summary>
        public const int TM_CCORR_NORMED = 3;

        /// <summary>
        /// C++: enum TemplateMatchModes (cv.TemplateMatchModes)
        /// </summary>
        public const int TM_CCOEFF = 4;

        /// <summary>
        /// C++: enum TemplateMatchModes (cv.TemplateMatchModes)
        /// </summary>
        public const int TM_CCOEFF_NORMED = 5;

        /// <summary>
        /// C++: enum ThresholdTypes (cv.ThresholdTypes)
        /// </summary>
        public const int THRESH_BINARY = 0;

        /// <summary>
        /// C++: enum ThresholdTypes (cv.ThresholdTypes)
        /// </summary>
        public const int THRESH_BINARY_INV = 1;

        /// <summary>
        /// C++: enum ThresholdTypes (cv.ThresholdTypes)
        /// </summary>
        public const int THRESH_TRUNC = 2;

        /// <summary>
        /// C++: enum ThresholdTypes (cv.ThresholdTypes)
        /// </summary>
        public const int THRESH_TOZERO = 3;

        /// <summary>
        /// C++: enum ThresholdTypes (cv.ThresholdTypes)
        /// </summary>
        public const int THRESH_TOZERO_INV = 4;

        /// <summary>
        /// C++: enum ThresholdTypes (cv.ThresholdTypes)
        /// </summary>
        public const int THRESH_MASK = 7;

        /// <summary>
        /// C++: enum ThresholdTypes (cv.ThresholdTypes)
        /// </summary>
        public const int THRESH_OTSU = 8;

        /// <summary>
        /// C++: enum ThresholdTypes (cv.ThresholdTypes)
        /// </summary>
        public const int THRESH_TRIANGLE = 16;

        /// <summary>
        /// C++: enum ThresholdTypes (cv.ThresholdTypes)
        /// </summary>
        public const int THRESH_DRYRUN = 128;

        /// <summary>
        /// C++: enum UndistortTypes (cv.UndistortTypes)
        /// </summary>
        public const int PROJ_SPHERICAL_ORTHO = 0;

        /// <summary>
        /// C++: enum UndistortTypes (cv.UndistortTypes)
        /// </summary>
        public const int PROJ_SPHERICAL_EQRECT = 1;

        /// <summary>
        /// C++: enum WarpPolarMode (cv.WarpPolarMode)
        /// </summary>
        public const int WARP_POLAR_LINEAR = 0;

        /// <summary>
        /// C++: enum WarpPolarMode (cv.WarpPolarMode)
        /// </summary>
        public const int WARP_POLAR_LOG = 256;

        //
        // C++:  Ptr_LineSegmentDetector cv::createLineSegmentDetector(LineSegmentDetectorModes refine = LSD_REFINE_STD, double scale = 0.8, double sigma_scale = 0.6, double quant = 2.0, double ang_th = 22.5, double log_eps = 0, double density_th = 0.7, int n_bins = 1024)
        //

        /// <summary>
        ///  Creates a smart pointer to a LineSegmentDetector object and initializes it.
        /// </summary>
        /// <remarks>
        ///  The LineSegmentDetector algorithm is defined using the standard values. Only advanced users may want
        ///  to edit those, as to tailor it for their own application.
        /// </remarks>
        /// <param name="refine">
        /// The way found lines will be refined, see #LineSegmentDetectorModes
        /// </param>
        /// <param name="scale">
        /// The scale of the image that will be used to find the lines. Range (0..1].
        /// </param>
        /// <param name="sigma_scale">
        /// Sigma for Gaussian filter. It is computed as sigma = sigma_scale/scale.
        /// </param>
        /// <param name="quant">
        /// Bound to the quantization error on the gradient norm.
        /// </param>
        /// <param name="ang_th">
        /// Gradient angle tolerance in degrees.
        /// </param>
        /// <param name="log_eps">
        /// Detection threshold: -log10(NFA) &gt; log_eps. Used only when advance refinement is chosen.
        /// </param>
        /// <param name="density_th">
        /// Minimal density of aligned region points in the enclosing rectangle.
        /// </param>
        /// <param name="n_bins">
        /// Number of bins in pseudo-ordering of gradient modulus.
        /// </param>
        public static LineSegmentDetector createLineSegmentDetector(int refine, double scale, double sigma_scale, double quant, double ang_th, double log_eps, double density_th, int n_bins)
        {

            return LineSegmentDetector.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(imgproc_Imgproc_createLineSegmentDetector_10(refine, scale, sigma_scale, quant, ang_th, log_eps, density_th, n_bins)));

        }

        /// <summary>
        ///  Creates a smart pointer to a LineSegmentDetector object and initializes it.
        /// </summary>
        /// <remarks>
        ///  The LineSegmentDetector algorithm is defined using the standard values. Only advanced users may want
        ///  to edit those, as to tailor it for their own application.
        /// </remarks>
        /// <param name="refine">
        /// The way found lines will be refined, see #LineSegmentDetectorModes
        /// </param>
        /// <param name="scale">
        /// The scale of the image that will be used to find the lines. Range (0..1].
        /// </param>
        /// <param name="sigma_scale">
        /// Sigma for Gaussian filter. It is computed as sigma = sigma_scale/scale.
        /// </param>
        /// <param name="quant">
        /// Bound to the quantization error on the gradient norm.
        /// </param>
        /// <param name="ang_th">
        /// Gradient angle tolerance in degrees.
        /// </param>
        /// <param name="log_eps">
        /// Detection threshold: -log10(NFA) &gt; log_eps. Used only when advance refinement is chosen.
        /// </param>
        /// <param name="density_th">
        /// Minimal density of aligned region points in the enclosing rectangle.
        /// </param>
        /// <param name="n_bins">
        /// Number of bins in pseudo-ordering of gradient modulus.
        /// </param>
        public static LineSegmentDetector createLineSegmentDetector(int refine, double scale, double sigma_scale, double quant, double ang_th, double log_eps, double density_th)
        {

            return LineSegmentDetector.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(imgproc_Imgproc_createLineSegmentDetector_11(refine, scale, sigma_scale, quant, ang_th, log_eps, density_th)));

        }

        /// <summary>
        ///  Creates a smart pointer to a LineSegmentDetector object and initializes it.
        /// </summary>
        /// <remarks>
        ///  The LineSegmentDetector algorithm is defined using the standard values. Only advanced users may want
        ///  to edit those, as to tailor it for their own application.
        /// </remarks>
        /// <param name="refine">
        /// The way found lines will be refined, see #LineSegmentDetectorModes
        /// </param>
        /// <param name="scale">
        /// The scale of the image that will be used to find the lines. Range (0..1].
        /// </param>
        /// <param name="sigma_scale">
        /// Sigma for Gaussian filter. It is computed as sigma = sigma_scale/scale.
        /// </param>
        /// <param name="quant">
        /// Bound to the quantization error on the gradient norm.
        /// </param>
        /// <param name="ang_th">
        /// Gradient angle tolerance in degrees.
        /// </param>
        /// <param name="log_eps">
        /// Detection threshold: -log10(NFA) &gt; log_eps. Used only when advance refinement is chosen.
        /// </param>
        /// <param name="density_th">
        /// Minimal density of aligned region points in the enclosing rectangle.
        /// </param>
        /// <param name="n_bins">
        /// Number of bins in pseudo-ordering of gradient modulus.
        /// </param>
        public static LineSegmentDetector createLineSegmentDetector(int refine, double scale, double sigma_scale, double quant, double ang_th, double log_eps)
        {

            return LineSegmentDetector.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(imgproc_Imgproc_createLineSegmentDetector_12(refine, scale, sigma_scale, quant, ang_th, log_eps)));

        }

        /// <summary>
        ///  Creates a smart pointer to a LineSegmentDetector object and initializes it.
        /// </summary>
        /// <remarks>
        ///  The LineSegmentDetector algorithm is defined using the standard values. Only advanced users may want
        ///  to edit those, as to tailor it for their own application.
        /// </remarks>
        /// <param name="refine">
        /// The way found lines will be refined, see #LineSegmentDetectorModes
        /// </param>
        /// <param name="scale">
        /// The scale of the image that will be used to find the lines. Range (0..1].
        /// </param>
        /// <param name="sigma_scale">
        /// Sigma for Gaussian filter. It is computed as sigma = sigma_scale/scale.
        /// </param>
        /// <param name="quant">
        /// Bound to the quantization error on the gradient norm.
        /// </param>
        /// <param name="ang_th">
        /// Gradient angle tolerance in degrees.
        /// </param>
        /// <param name="log_eps">
        /// Detection threshold: -log10(NFA) &gt; log_eps. Used only when advance refinement is chosen.
        /// </param>
        /// <param name="density_th">
        /// Minimal density of aligned region points in the enclosing rectangle.
        /// </param>
        /// <param name="n_bins">
        /// Number of bins in pseudo-ordering of gradient modulus.
        /// </param>
        public static LineSegmentDetector createLineSegmentDetector(int refine, double scale, double sigma_scale, double quant, double ang_th)
        {

            return LineSegmentDetector.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(imgproc_Imgproc_createLineSegmentDetector_13(refine, scale, sigma_scale, quant, ang_th)));

        }

        /// <summary>
        ///  Creates a smart pointer to a LineSegmentDetector object and initializes it.
        /// </summary>
        /// <remarks>
        ///  The LineSegmentDetector algorithm is defined using the standard values. Only advanced users may want
        ///  to edit those, as to tailor it for their own application.
        /// </remarks>
        /// <param name="refine">
        /// The way found lines will be refined, see #LineSegmentDetectorModes
        /// </param>
        /// <param name="scale">
        /// The scale of the image that will be used to find the lines. Range (0..1].
        /// </param>
        /// <param name="sigma_scale">
        /// Sigma for Gaussian filter. It is computed as sigma = sigma_scale/scale.
        /// </param>
        /// <param name="quant">
        /// Bound to the quantization error on the gradient norm.
        /// </param>
        /// <param name="ang_th">
        /// Gradient angle tolerance in degrees.
        /// </param>
        /// <param name="log_eps">
        /// Detection threshold: -log10(NFA) &gt; log_eps. Used only when advance refinement is chosen.
        /// </param>
        /// <param name="density_th">
        /// Minimal density of aligned region points in the enclosing rectangle.
        /// </param>
        /// <param name="n_bins">
        /// Number of bins in pseudo-ordering of gradient modulus.
        /// </param>
        public static LineSegmentDetector createLineSegmentDetector(int refine, double scale, double sigma_scale, double quant)
        {

            return LineSegmentDetector.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(imgproc_Imgproc_createLineSegmentDetector_14(refine, scale, sigma_scale, quant)));

        }

        /// <summary>
        ///  Creates a smart pointer to a LineSegmentDetector object and initializes it.
        /// </summary>
        /// <remarks>
        ///  The LineSegmentDetector algorithm is defined using the standard values. Only advanced users may want
        ///  to edit those, as to tailor it for their own application.
        /// </remarks>
        /// <param name="refine">
        /// The way found lines will be refined, see #LineSegmentDetectorModes
        /// </param>
        /// <param name="scale">
        /// The scale of the image that will be used to find the lines. Range (0..1].
        /// </param>
        /// <param name="sigma_scale">
        /// Sigma for Gaussian filter. It is computed as sigma = sigma_scale/scale.
        /// </param>
        /// <param name="quant">
        /// Bound to the quantization error on the gradient norm.
        /// </param>
        /// <param name="ang_th">
        /// Gradient angle tolerance in degrees.
        /// </param>
        /// <param name="log_eps">
        /// Detection threshold: -log10(NFA) &gt; log_eps. Used only when advance refinement is chosen.
        /// </param>
        /// <param name="density_th">
        /// Minimal density of aligned region points in the enclosing rectangle.
        /// </param>
        /// <param name="n_bins">
        /// Number of bins in pseudo-ordering of gradient modulus.
        /// </param>
        public static LineSegmentDetector createLineSegmentDetector(int refine, double scale, double sigma_scale)
        {

            return LineSegmentDetector.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(imgproc_Imgproc_createLineSegmentDetector_15(refine, scale, sigma_scale)));

        }

        /// <summary>
        ///  Creates a smart pointer to a LineSegmentDetector object and initializes it.
        /// </summary>
        /// <remarks>
        ///  The LineSegmentDetector algorithm is defined using the standard values. Only advanced users may want
        ///  to edit those, as to tailor it for their own application.
        /// </remarks>
        /// <param name="refine">
        /// The way found lines will be refined, see #LineSegmentDetectorModes
        /// </param>
        /// <param name="scale">
        /// The scale of the image that will be used to find the lines. Range (0..1].
        /// </param>
        /// <param name="sigma_scale">
        /// Sigma for Gaussian filter. It is computed as sigma = sigma_scale/scale.
        /// </param>
        /// <param name="quant">
        /// Bound to the quantization error on the gradient norm.
        /// </param>
        /// <param name="ang_th">
        /// Gradient angle tolerance in degrees.
        /// </param>
        /// <param name="log_eps">
        /// Detection threshold: -log10(NFA) &gt; log_eps. Used only when advance refinement is chosen.
        /// </param>
        /// <param name="density_th">
        /// Minimal density of aligned region points in the enclosing rectangle.
        /// </param>
        /// <param name="n_bins">
        /// Number of bins in pseudo-ordering of gradient modulus.
        /// </param>
        public static LineSegmentDetector createLineSegmentDetector(int refine, double scale)
        {

            return LineSegmentDetector.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(imgproc_Imgproc_createLineSegmentDetector_16(refine, scale)));

        }

        /// <summary>
        ///  Creates a smart pointer to a LineSegmentDetector object and initializes it.
        /// </summary>
        /// <remarks>
        ///  The LineSegmentDetector algorithm is defined using the standard values. Only advanced users may want
        ///  to edit those, as to tailor it for their own application.
        /// </remarks>
        /// <param name="refine">
        /// The way found lines will be refined, see #LineSegmentDetectorModes
        /// </param>
        /// <param name="scale">
        /// The scale of the image that will be used to find the lines. Range (0..1].
        /// </param>
        /// <param name="sigma_scale">
        /// Sigma for Gaussian filter. It is computed as sigma = sigma_scale/scale.
        /// </param>
        /// <param name="quant">
        /// Bound to the quantization error on the gradient norm.
        /// </param>
        /// <param name="ang_th">
        /// Gradient angle tolerance in degrees.
        /// </param>
        /// <param name="log_eps">
        /// Detection threshold: -log10(NFA) &gt; log_eps. Used only when advance refinement is chosen.
        /// </param>
        /// <param name="density_th">
        /// Minimal density of aligned region points in the enclosing rectangle.
        /// </param>
        /// <param name="n_bins">
        /// Number of bins in pseudo-ordering of gradient modulus.
        /// </param>
        public static LineSegmentDetector createLineSegmentDetector(int refine)
        {

            return LineSegmentDetector.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(imgproc_Imgproc_createLineSegmentDetector_17(refine)));

        }

        /// <summary>
        ///  Creates a smart pointer to a LineSegmentDetector object and initializes it.
        /// </summary>
        /// <remarks>
        ///  The LineSegmentDetector algorithm is defined using the standard values. Only advanced users may want
        ///  to edit those, as to tailor it for their own application.
        /// </remarks>
        /// <param name="refine">
        /// The way found lines will be refined, see #LineSegmentDetectorModes
        /// </param>
        /// <param name="scale">
        /// The scale of the image that will be used to find the lines. Range (0..1].
        /// </param>
        /// <param name="sigma_scale">
        /// Sigma for Gaussian filter. It is computed as sigma = sigma_scale/scale.
        /// </param>
        /// <param name="quant">
        /// Bound to the quantization error on the gradient norm.
        /// </param>
        /// <param name="ang_th">
        /// Gradient angle tolerance in degrees.
        /// </param>
        /// <param name="log_eps">
        /// Detection threshold: -log10(NFA) &gt; log_eps. Used only when advance refinement is chosen.
        /// </param>
        /// <param name="density_th">
        /// Minimal density of aligned region points in the enclosing rectangle.
        /// </param>
        /// <param name="n_bins">
        /// Number of bins in pseudo-ordering of gradient modulus.
        /// </param>
        public static LineSegmentDetector createLineSegmentDetector()
        {

            return LineSegmentDetector.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(imgproc_Imgproc_createLineSegmentDetector_18()));

        }

        //
        // C++:  Mat cv::getGaussianKernel(int ksize, double sigma, int ktype = CV_64F)
        //

        /// <summary>
        ///  Returns Gaussian filter coefficients.
        /// </summary>
        /// <remarks>
        ///  The function computes and returns the \f$\texttt{ksize} \times 1\f$ matrix of Gaussian filter
        ///  coefficients:
        ///  
        ///  \f[G_i= \alpha *e^{-(i-( \texttt{ksize} -1)/2)^2/(2* \texttt{sigma}^2)},\f]
        ///  
        ///  where \f$i=0..\texttt{ksize}-1\f$ and \f$\alpha\f$ is the scale factor chosen so that \f$\sum_i G_i=1\f$.
        ///  
        ///  Two of such generated kernels can be passed to sepFilter2D. Those functions automatically recognize
        ///  smoothing kernels (a symmetrical kernel with sum of weights equal to 1) and handle them accordingly.
        ///  You may also use the higher-level GaussianBlur.
        /// </remarks>
        /// <param name="ksize">
        /// Aperture size. It should be odd ( \f$\texttt{ksize} \mod 2 = 1\f$ ) and positive.
        /// </param>
        /// <param name="sigma">
        /// Gaussian standard deviation. If it is non-positive, it is computed from ksize as
        ///  `sigma = 0.3*((ksize-1)*0.5 - 1) + 0.8`.
        /// </param>
        /// <param name="ktype">
        /// Type of filter coefficients. It can be CV_32F or CV_64F .
        ///  @sa  sepFilter2D, getDerivKernels, getStructuringElement, GaussianBlur
        /// </param>
        public static Mat getGaussianKernel(int ksize, double sigma, int ktype)
        {

            return new Mat(DisposableObject.ThrowIfNullIntPtr(imgproc_Imgproc_getGaussianKernel_10(ksize, sigma, ktype)));

        }

        /// <summary>
        ///  Returns Gaussian filter coefficients.
        /// </summary>
        /// <remarks>
        ///  The function computes and returns the \f$\texttt{ksize} \times 1\f$ matrix of Gaussian filter
        ///  coefficients:
        ///  
        ///  \f[G_i= \alpha *e^{-(i-( \texttt{ksize} -1)/2)^2/(2* \texttt{sigma}^2)},\f]
        ///  
        ///  where \f$i=0..\texttt{ksize}-1\f$ and \f$\alpha\f$ is the scale factor chosen so that \f$\sum_i G_i=1\f$.
        ///  
        ///  Two of such generated kernels can be passed to sepFilter2D. Those functions automatically recognize
        ///  smoothing kernels (a symmetrical kernel with sum of weights equal to 1) and handle them accordingly.
        ///  You may also use the higher-level GaussianBlur.
        /// </remarks>
        /// <param name="ksize">
        /// Aperture size. It should be odd ( \f$\texttt{ksize} \mod 2 = 1\f$ ) and positive.
        /// </param>
        /// <param name="sigma">
        /// Gaussian standard deviation. If it is non-positive, it is computed from ksize as
        ///  `sigma = 0.3*((ksize-1)*0.5 - 1) + 0.8`.
        /// </param>
        /// <param name="ktype">
        /// Type of filter coefficients. It can be CV_32F or CV_64F .
        ///  @sa  sepFilter2D, getDerivKernels, getStructuringElement, GaussianBlur
        /// </param>
        public static Mat getGaussianKernel(int ksize, double sigma)
        {

            return new Mat(DisposableObject.ThrowIfNullIntPtr(imgproc_Imgproc_getGaussianKernel_11(ksize, sigma)));

        }

        //
        // C++:  void cv::getDerivKernels(Mat& kx, Mat& ky, int dx, int dy, int ksize, bool normalize = false, int ktype = CV_32F)
        //

        /// <summary>
        ///  Returns filter coefficients for computing spatial image derivatives.
        /// </summary>
        /// <remarks>
        ///  The function computes and returns the filter coefficients for spatial image derivatives. When
        ///  `ksize=FILTER_SCHARR`, the Scharr \f$3 \times 3\f$ kernels are generated (see #Scharr). Otherwise, Sobel
        ///  kernels are generated (see #Sobel). The filters are normally passed to #sepFilter2D or to
        /// </remarks>
        /// <param name="kx">
        /// Output matrix of row filter coefficients. It has the type ktype .
        /// </param>
        /// <param name="ky">
        /// Output matrix of column filter coefficients. It has the type ktype .
        /// </param>
        /// <param name="dx">
        /// Derivative order in respect of x.
        /// </param>
        /// <param name="dy">
        /// Derivative order in respect of y.
        /// </param>
        /// <param name="ksize">
        /// Aperture size. It can be FILTER_SCHARR, 1, 3, 5, or 7.
        /// </param>
        /// <param name="normalize">
        /// Flag indicating whether to normalize (scale down) the filter coefficients or not.
        ///  Theoretically, the coefficients should have the denominator \f$=2^{ksize*2-dx-dy-2}\f$. If you are
        ///  going to filter floating-point images, you are likely to use the normalized kernels. But if you
        ///  compute derivatives of an 8-bit image, store the results in a 16-bit image, and wish to preserve
        ///  all the fractional bits, you may want to set normalize=false .
        /// </param>
        /// <param name="ktype">
        /// Type of filter coefficients. It can be CV_32f or CV_64F .
        /// </param>
        public static void getDerivKernels(Mat kx, Mat ky, int dx, int dy, int ksize, bool normalize, int ktype)
        {
            kx?.ThrowIfDisposed();
            ky?.ThrowIfDisposed();

            imgproc_Imgproc_getDerivKernels_10(kx._nativeObj, ky._nativeObj, dx, dy, ksize, normalize, ktype);

        }

        /// <summary>
        ///  Returns filter coefficients for computing spatial image derivatives.
        /// </summary>
        /// <remarks>
        ///  The function computes and returns the filter coefficients for spatial image derivatives. When
        ///  `ksize=FILTER_SCHARR`, the Scharr \f$3 \times 3\f$ kernels are generated (see #Scharr). Otherwise, Sobel
        ///  kernels are generated (see #Sobel). The filters are normally passed to #sepFilter2D or to
        /// </remarks>
        /// <param name="kx">
        /// Output matrix of row filter coefficients. It has the type ktype .
        /// </param>
        /// <param name="ky">
        /// Output matrix of column filter coefficients. It has the type ktype .
        /// </param>
        /// <param name="dx">
        /// Derivative order in respect of x.
        /// </param>
        /// <param name="dy">
        /// Derivative order in respect of y.
        /// </param>
        /// <param name="ksize">
        /// Aperture size. It can be FILTER_SCHARR, 1, 3, 5, or 7.
        /// </param>
        /// <param name="normalize">
        /// Flag indicating whether to normalize (scale down) the filter coefficients or not.
        ///  Theoretically, the coefficients should have the denominator \f$=2^{ksize*2-dx-dy-2}\f$. If you are
        ///  going to filter floating-point images, you are likely to use the normalized kernels. But if you
        ///  compute derivatives of an 8-bit image, store the results in a 16-bit image, and wish to preserve
        ///  all the fractional bits, you may want to set normalize=false .
        /// </param>
        /// <param name="ktype">
        /// Type of filter coefficients. It can be CV_32f or CV_64F .
        /// </param>
        public static void getDerivKernels(Mat kx, Mat ky, int dx, int dy, int ksize, bool normalize)
        {
            kx?.ThrowIfDisposed();
            ky?.ThrowIfDisposed();

            imgproc_Imgproc_getDerivKernels_11(kx._nativeObj, ky._nativeObj, dx, dy, ksize, normalize);

        }

        /// <summary>
        ///  Returns filter coefficients for computing spatial image derivatives.
        /// </summary>
        /// <remarks>
        ///  The function computes and returns the filter coefficients for spatial image derivatives. When
        ///  `ksize=FILTER_SCHARR`, the Scharr \f$3 \times 3\f$ kernels are generated (see #Scharr). Otherwise, Sobel
        ///  kernels are generated (see #Sobel). The filters are normally passed to #sepFilter2D or to
        /// </remarks>
        /// <param name="kx">
        /// Output matrix of row filter coefficients. It has the type ktype .
        /// </param>
        /// <param name="ky">
        /// Output matrix of column filter coefficients. It has the type ktype .
        /// </param>
        /// <param name="dx">
        /// Derivative order in respect of x.
        /// </param>
        /// <param name="dy">
        /// Derivative order in respect of y.
        /// </param>
        /// <param name="ksize">
        /// Aperture size. It can be FILTER_SCHARR, 1, 3, 5, or 7.
        /// </param>
        /// <param name="normalize">
        /// Flag indicating whether to normalize (scale down) the filter coefficients or not.
        ///  Theoretically, the coefficients should have the denominator \f$=2^{ksize*2-dx-dy-2}\f$. If you are
        ///  going to filter floating-point images, you are likely to use the normalized kernels. But if you
        ///  compute derivatives of an 8-bit image, store the results in a 16-bit image, and wish to preserve
        ///  all the fractional bits, you may want to set normalize=false .
        /// </param>
        /// <param name="ktype">
        /// Type of filter coefficients. It can be CV_32f or CV_64F .
        /// </param>
        public static void getDerivKernels(Mat kx, Mat ky, int dx, int dy, int ksize)
        {
            kx?.ThrowIfDisposed();
            ky?.ThrowIfDisposed();

            imgproc_Imgproc_getDerivKernels_12(kx._nativeObj, ky._nativeObj, dx, dy, ksize);

        }

        //
        // C++:  Mat cv::getGaborKernel(Size ksize, double sigma, double theta, double lambd, double gamma, double psi = CV_PI*0.5, int ktype = CV_64F)
        //

        /// <summary>
        ///  Returns Gabor filter coefficients.
        /// </summary>
        /// <remarks>
        ///  For more details about gabor filter equations and parameters, see: [Gabor
        ///  Filter](https://en.wikipedia.org/wiki/Gabor_filter).
        /// </remarks>
        /// <param name="ksize">
        /// Size of the filter returned.
        /// </param>
        /// <param name="sigma">
        /// Standard deviation of the gaussian envelope.
        /// </param>
        /// <param name="theta">
        /// Orientation of the normal to the parallel stripes of a Gabor function.
        /// </param>
        /// <param name="lambd">
        /// Wavelength of the sinusoidal factor.
        /// </param>
        /// <param name="gamma">
        /// Spatial aspect ratio.
        /// </param>
        /// <param name="psi">
        /// Phase offset.
        /// </param>
        /// <param name="ktype">
        /// Type of filter coefficients. It can be CV_32F or CV_64F .
        /// </param>
        public static Mat getGaborKernel(Size ksize, double sigma, double theta, double lambd, double gamma, double psi, int ktype)
        {

            return new Mat(DisposableObject.ThrowIfNullIntPtr(imgproc_Imgproc_getGaborKernel_10(ksize.width, ksize.height, sigma, theta, lambd, gamma, psi, ktype)));

        }

        /// <summary>
        ///  Returns Gabor filter coefficients.
        /// </summary>
        /// <remarks>
        ///  For more details about gabor filter equations and parameters, see: [Gabor
        ///  Filter](https://en.wikipedia.org/wiki/Gabor_filter).
        /// </remarks>
        /// <param name="ksize">
        /// Size of the filter returned.
        /// </param>
        /// <param name="sigma">
        /// Standard deviation of the gaussian envelope.
        /// </param>
        /// <param name="theta">
        /// Orientation of the normal to the parallel stripes of a Gabor function.
        /// </param>
        /// <param name="lambd">
        /// Wavelength of the sinusoidal factor.
        /// </param>
        /// <param name="gamma">
        /// Spatial aspect ratio.
        /// </param>
        /// <param name="psi">
        /// Phase offset.
        /// </param>
        /// <param name="ktype">
        /// Type of filter coefficients. It can be CV_32F or CV_64F .
        /// </param>
        public static Mat getGaborKernel(Size ksize, double sigma, double theta, double lambd, double gamma, double psi)
        {

            return new Mat(DisposableObject.ThrowIfNullIntPtr(imgproc_Imgproc_getGaborKernel_11(ksize.width, ksize.height, sigma, theta, lambd, gamma, psi)));

        }

        /// <summary>
        ///  Returns Gabor filter coefficients.
        /// </summary>
        /// <remarks>
        ///  For more details about gabor filter equations and parameters, see: [Gabor
        ///  Filter](https://en.wikipedia.org/wiki/Gabor_filter).
        /// </remarks>
        /// <param name="ksize">
        /// Size of the filter returned.
        /// </param>
        /// <param name="sigma">
        /// Standard deviation of the gaussian envelope.
        /// </param>
        /// <param name="theta">
        /// Orientation of the normal to the parallel stripes of a Gabor function.
        /// </param>
        /// <param name="lambd">
        /// Wavelength of the sinusoidal factor.
        /// </param>
        /// <param name="gamma">
        /// Spatial aspect ratio.
        /// </param>
        /// <param name="psi">
        /// Phase offset.
        /// </param>
        /// <param name="ktype">
        /// Type of filter coefficients. It can be CV_32F or CV_64F .
        /// </param>
        public static Mat getGaborKernel(Size ksize, double sigma, double theta, double lambd, double gamma)
        {

            return new Mat(DisposableObject.ThrowIfNullIntPtr(imgproc_Imgproc_getGaborKernel_12(ksize.width, ksize.height, sigma, theta, lambd, gamma)));

        }

        //
        // C++:  Mat cv::getStructuringElement(int shape, Size ksize, Point anchor = Point(-1,-1))
        //

        /// <summary>
        ///  Returns a structuring element of the specified size and shape for morphological operations.
        /// </summary>
        /// <remarks>
        ///  The function constructs and returns the structuring element that can be further passed to #erode,
        ///  #dilate or #morphologyEx. But you can also construct an arbitrary binary mask yourself and use it as
        ///  the structuring element.
        /// </remarks>
        /// <param name="shape">
        /// Element shape that could be one of #MorphShapes
        /// </param>
        /// <param name="ksize">
        /// Size of the structuring element.
        /// </param>
        /// <param name="anchor">
        /// Anchor position within the element. The default value \f$(-1, -1)\f$ means that the
        ///  anchor is at the center. Note that only the shape of a cross-shaped element depends on the anchor
        ///  position. In other cases the anchor just regulates how much the result of the morphological
        ///  operation is shifted.
        /// </param>
        public static Mat getStructuringElement(int shape, Size ksize, Point anchor)
        {

            return new Mat(DisposableObject.ThrowIfNullIntPtr(imgproc_Imgproc_getStructuringElement_10(shape, ksize.width, ksize.height, anchor.x, anchor.y)));

        }

        /// <summary>
        ///  Returns a structuring element of the specified size and shape for morphological operations.
        /// </summary>
        /// <remarks>
        ///  The function constructs and returns the structuring element that can be further passed to #erode,
        ///  #dilate or #morphologyEx. But you can also construct an arbitrary binary mask yourself and use it as
        ///  the structuring element.
        /// </remarks>
        /// <param name="shape">
        /// Element shape that could be one of #MorphShapes
        /// </param>
        /// <param name="ksize">
        /// Size of the structuring element.
        /// </param>
        /// <param name="anchor">
        /// Anchor position within the element. The default value \f$(-1, -1)\f$ means that the
        ///  anchor is at the center. Note that only the shape of a cross-shaped element depends on the anchor
        ///  position. In other cases the anchor just regulates how much the result of the morphological
        ///  operation is shifted.
        /// </param>
        public static Mat getStructuringElement(int shape, Size ksize)
        {

            return new Mat(DisposableObject.ThrowIfNullIntPtr(imgproc_Imgproc_getStructuringElement_11(shape, ksize.width, ksize.height)));

        }

        //
        // C++:  void cv::medianBlur(Mat src, Mat& dst, int ksize)
        //

        /// <summary>
        ///  Blurs an image using the median filter.
        /// </summary>
        /// <remarks>
        ///  The function smoothes an image using the median filter with the \f$\texttt{ksize} \times
        ///  \texttt{ksize}\f$ aperture. Each channel of a multi-channel image is processed independently.
        ///  In-place operation is supported.
        ///  
        ///  @note The median filter uses #BORDER_REPLICATE internally to cope with border pixels, see #BorderTypes
        /// </remarks>
        /// <param name="src">
        /// input 1-, 3-, or 4-channel image; when ksize is 3 or 5, the image depth should be
        ///  CV_8U, CV_16U, or CV_32F, for larger aperture sizes, it can only be CV_8U.
        /// </param>
        /// <param name="dst">
        /// destination array of the same size and type as src.
        /// </param>
        /// <param name="ksize">
        /// aperture linear size; it must be odd and greater than 1, for example: 3, 5, 7 ...
        ///  @sa  bilateralFilter, blur, boxFilter, GaussianBlur
        /// </param>
        public static void medianBlur(Mat src, Mat dst, int ksize)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_medianBlur_10(src._nativeObj, dst._nativeObj, ksize);

        }

        //
        // C++:  void cv::GaussianBlur(Mat src, Mat& dst, Size ksize, double sigmaX, double sigmaY = 0, int borderType = BORDER_DEFAULT, AlgorithmHint hint = cv::ALGO_HINT_DEFAULT)
        //

        /// <summary>
        ///  Blurs an image using a Gaussian filter.
        /// </summary>
        /// <remarks>
        ///  The function convolves the source image with the specified Gaussian kernel. In-place filtering is
        ///  supported.
        /// </remarks>
        /// <param name="src">
        /// input image; the image can have any number of channels, which are processed
        ///  independently, but the depth should be CV_8U, CV_16U, CV_16S, CV_32F or CV_64F.
        /// </param>
        /// <param name="dst">
        /// output image of the same size and type as src.
        /// </param>
        /// <param name="ksize">
        /// Gaussian kernel size. ksize.width and ksize.height can differ but they both must be
        ///  positive and odd. Or, they can be zero's and then they are computed from sigma.
        /// </param>
        /// <param name="sigmaX">
        /// Gaussian kernel standard deviation in X direction.
        /// </param>
        /// <param name="sigmaY">
        /// Gaussian kernel standard deviation in Y direction; if sigmaY is zero, it is set to be
        ///  equal to sigmaX, if both sigmas are zeros, they are computed from ksize.width and ksize.height,
        ///  respectively (see #getGaussianKernel for details); to fully control the result regardless of
        ///  possible future modifications of all this semantics, it is recommended to specify all of ksize,
        ///  sigmaX, and sigmaY.
        /// </param>
        /// <param name="borderType">
        /// pixel extrapolation method, see #BorderTypes. #BORDER_WRAP is not supported.
        /// </param>
        /// <param name="hint">
        /// Implementation modification flags. See #AlgorithmHint
        /// </param>
        /// <remarks>
        ///  @sa  sepFilter2D, filter2D, blur, boxFilter, bilateralFilter, medianBlur
        /// </remarks>
        public static void GaussianBlur(Mat src, Mat dst, Size ksize, double sigmaX, double sigmaY, int borderType, int hint)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_GaussianBlur_10(src._nativeObj, dst._nativeObj, ksize.width, ksize.height, sigmaX, sigmaY, borderType, hint);

        }

        /// <summary>
        ///  Blurs an image using a Gaussian filter.
        /// </summary>
        /// <remarks>
        ///  The function convolves the source image with the specified Gaussian kernel. In-place filtering is
        ///  supported.
        /// </remarks>
        /// <param name="src">
        /// input image; the image can have any number of channels, which are processed
        ///  independently, but the depth should be CV_8U, CV_16U, CV_16S, CV_32F or CV_64F.
        /// </param>
        /// <param name="dst">
        /// output image of the same size and type as src.
        /// </param>
        /// <param name="ksize">
        /// Gaussian kernel size. ksize.width and ksize.height can differ but they both must be
        ///  positive and odd. Or, they can be zero's and then they are computed from sigma.
        /// </param>
        /// <param name="sigmaX">
        /// Gaussian kernel standard deviation in X direction.
        /// </param>
        /// <param name="sigmaY">
        /// Gaussian kernel standard deviation in Y direction; if sigmaY is zero, it is set to be
        ///  equal to sigmaX, if both sigmas are zeros, they are computed from ksize.width and ksize.height,
        ///  respectively (see #getGaussianKernel for details); to fully control the result regardless of
        ///  possible future modifications of all this semantics, it is recommended to specify all of ksize,
        ///  sigmaX, and sigmaY.
        /// </param>
        /// <param name="borderType">
        /// pixel extrapolation method, see #BorderTypes. #BORDER_WRAP is not supported.
        /// </param>
        /// <param name="hint">
        /// Implementation modification flags. See #AlgorithmHint
        /// </param>
        /// <remarks>
        ///  @sa  sepFilter2D, filter2D, blur, boxFilter, bilateralFilter, medianBlur
        /// </remarks>
        public static void GaussianBlur(Mat src, Mat dst, Size ksize, double sigmaX, double sigmaY, int borderType)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_GaussianBlur_11(src._nativeObj, dst._nativeObj, ksize.width, ksize.height, sigmaX, sigmaY, borderType);

        }

        /// <summary>
        ///  Blurs an image using a Gaussian filter.
        /// </summary>
        /// <remarks>
        ///  The function convolves the source image with the specified Gaussian kernel. In-place filtering is
        ///  supported.
        /// </remarks>
        /// <param name="src">
        /// input image; the image can have any number of channels, which are processed
        ///  independently, but the depth should be CV_8U, CV_16U, CV_16S, CV_32F or CV_64F.
        /// </param>
        /// <param name="dst">
        /// output image of the same size and type as src.
        /// </param>
        /// <param name="ksize">
        /// Gaussian kernel size. ksize.width and ksize.height can differ but they both must be
        ///  positive and odd. Or, they can be zero's and then they are computed from sigma.
        /// </param>
        /// <param name="sigmaX">
        /// Gaussian kernel standard deviation in X direction.
        /// </param>
        /// <param name="sigmaY">
        /// Gaussian kernel standard deviation in Y direction; if sigmaY is zero, it is set to be
        ///  equal to sigmaX, if both sigmas are zeros, they are computed from ksize.width and ksize.height,
        ///  respectively (see #getGaussianKernel for details); to fully control the result regardless of
        ///  possible future modifications of all this semantics, it is recommended to specify all of ksize,
        ///  sigmaX, and sigmaY.
        /// </param>
        /// <param name="borderType">
        /// pixel extrapolation method, see #BorderTypes. #BORDER_WRAP is not supported.
        /// </param>
        /// <param name="hint">
        /// Implementation modification flags. See #AlgorithmHint
        /// </param>
        /// <remarks>
        ///  @sa  sepFilter2D, filter2D, blur, boxFilter, bilateralFilter, medianBlur
        /// </remarks>
        public static void GaussianBlur(Mat src, Mat dst, Size ksize, double sigmaX, double sigmaY)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_GaussianBlur_12(src._nativeObj, dst._nativeObj, ksize.width, ksize.height, sigmaX, sigmaY);

        }

        /// <summary>
        ///  Blurs an image using a Gaussian filter.
        /// </summary>
        /// <remarks>
        ///  The function convolves the source image with the specified Gaussian kernel. In-place filtering is
        ///  supported.
        /// </remarks>
        /// <param name="src">
        /// input image; the image can have any number of channels, which are processed
        ///  independently, but the depth should be CV_8U, CV_16U, CV_16S, CV_32F or CV_64F.
        /// </param>
        /// <param name="dst">
        /// output image of the same size and type as src.
        /// </param>
        /// <param name="ksize">
        /// Gaussian kernel size. ksize.width and ksize.height can differ but they both must be
        ///  positive and odd. Or, they can be zero's and then they are computed from sigma.
        /// </param>
        /// <param name="sigmaX">
        /// Gaussian kernel standard deviation in X direction.
        /// </param>
        /// <param name="sigmaY">
        /// Gaussian kernel standard deviation in Y direction; if sigmaY is zero, it is set to be
        ///  equal to sigmaX, if both sigmas are zeros, they are computed from ksize.width and ksize.height,
        ///  respectively (see #getGaussianKernel for details); to fully control the result regardless of
        ///  possible future modifications of all this semantics, it is recommended to specify all of ksize,
        ///  sigmaX, and sigmaY.
        /// </param>
        /// <param name="borderType">
        /// pixel extrapolation method, see #BorderTypes. #BORDER_WRAP is not supported.
        /// </param>
        /// <param name="hint">
        /// Implementation modification flags. See #AlgorithmHint
        /// </param>
        /// <remarks>
        ///  @sa  sepFilter2D, filter2D, blur, boxFilter, bilateralFilter, medianBlur
        /// </remarks>
        public static void GaussianBlur(Mat src, Mat dst, Size ksize, double sigmaX)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_GaussianBlur_13(src._nativeObj, dst._nativeObj, ksize.width, ksize.height, sigmaX);

        }

        //
        // C++:  void cv::bilateralFilter(Mat src, Mat& dst, int d, double sigmaColor, double sigmaSpace, int borderType = BORDER_DEFAULT)
        //

        /// <summary>
        ///  Applies the bilateral filter to an image.
        /// </summary>
        /// <remarks>
        ///  The function applies bilateral filtering to the input image, as described in
        ///  https://homepages.inf.ed.ac.uk/rbf/CVonline/LOCAL_COPIES/MANDUCHI1/Bilateral_Filtering.html
        ///  bilateralFilter can reduce unwanted noise very well while keeping edges fairly sharp. However, it is
        ///  very slow compared to most filters.
        ///  
        ///  _Sigma values_: For simplicity, you can set the 2 sigma values to be the same. If they are small (&lt;
        ///  10), the filter will not have much effect, whereas if they are large (&gt; 150), they will have a very
        ///  strong effect, making the image look "cartoonish".
        ///  
        ///  _Filter size_: Large filters (d &gt; 5) are very slow, so it is recommended to use d=5 for real-time
        ///  applications, and perhaps d=9 for offline applications that need heavy noise filtering.
        ///  
        ///  This filter does not work inplace.
        /// </remarks>
        /// <param name="src">
        /// Source 8-bit or floating-point, 1-channel or 3-channel image.
        /// </param>
        /// <param name="dst">
        /// Destination image of the same size and type as src .
        /// </param>
        /// <param name="d">
        /// Diameter of each pixel neighborhood that is used during filtering. If it is non-positive,
        ///  it is computed from sigmaSpace.
        /// </param>
        /// <param name="sigmaColor">
        /// Filter sigma in the color space. A larger value of the parameter means that
        ///  farther colors within the pixel neighborhood (see sigmaSpace) will be mixed together, resulting
        ///  in larger areas of semi-equal color.
        /// </param>
        /// <param name="sigmaSpace">
        /// Filter sigma in the coordinate space. A larger value of the parameter means that
        ///  farther pixels will influence each other as long as their colors are close enough (see sigmaColor
        ///  ). When d&gt;0, it specifies the neighborhood size regardless of sigmaSpace. Otherwise, d is
        ///  proportional to sigmaSpace.
        /// </param>
        /// <param name="borderType">
        /// border mode used to extrapolate pixels outside of the image, see #BorderTypes
        /// </param>
        public static void bilateralFilter(Mat src, Mat dst, int d, double sigmaColor, double sigmaSpace, int borderType)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_bilateralFilter_10(src._nativeObj, dst._nativeObj, d, sigmaColor, sigmaSpace, borderType);

        }

        /// <summary>
        ///  Applies the bilateral filter to an image.
        /// </summary>
        /// <remarks>
        ///  The function applies bilateral filtering to the input image, as described in
        ///  https://homepages.inf.ed.ac.uk/rbf/CVonline/LOCAL_COPIES/MANDUCHI1/Bilateral_Filtering.html
        ///  bilateralFilter can reduce unwanted noise very well while keeping edges fairly sharp. However, it is
        ///  very slow compared to most filters.
        ///  
        ///  _Sigma values_: For simplicity, you can set the 2 sigma values to be the same. If they are small (&lt;
        ///  10), the filter will not have much effect, whereas if they are large (&gt; 150), they will have a very
        ///  strong effect, making the image look "cartoonish".
        ///  
        ///  _Filter size_: Large filters (d &gt; 5) are very slow, so it is recommended to use d=5 for real-time
        ///  applications, and perhaps d=9 for offline applications that need heavy noise filtering.
        ///  
        ///  This filter does not work inplace.
        /// </remarks>
        /// <param name="src">
        /// Source 8-bit or floating-point, 1-channel or 3-channel image.
        /// </param>
        /// <param name="dst">
        /// Destination image of the same size and type as src .
        /// </param>
        /// <param name="d">
        /// Diameter of each pixel neighborhood that is used during filtering. If it is non-positive,
        ///  it is computed from sigmaSpace.
        /// </param>
        /// <param name="sigmaColor">
        /// Filter sigma in the color space. A larger value of the parameter means that
        ///  farther colors within the pixel neighborhood (see sigmaSpace) will be mixed together, resulting
        ///  in larger areas of semi-equal color.
        /// </param>
        /// <param name="sigmaSpace">
        /// Filter sigma in the coordinate space. A larger value of the parameter means that
        ///  farther pixels will influence each other as long as their colors are close enough (see sigmaColor
        ///  ). When d&gt;0, it specifies the neighborhood size regardless of sigmaSpace. Otherwise, d is
        ///  proportional to sigmaSpace.
        /// </param>
        /// <param name="borderType">
        /// border mode used to extrapolate pixels outside of the image, see #BorderTypes
        /// </param>
        public static void bilateralFilter(Mat src, Mat dst, int d, double sigmaColor, double sigmaSpace)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_bilateralFilter_11(src._nativeObj, dst._nativeObj, d, sigmaColor, sigmaSpace);

        }

        //
        // C++:  void cv::boxFilter(Mat src, Mat& dst, int ddepth, Size ksize, Point anchor = Point(-1,-1), bool normalize = true, int borderType = BORDER_DEFAULT)
        //

        /// <summary>
        ///  Blurs an image using the box filter.
        /// </summary>
        /// <remarks>
        ///  The function smooths an image using the kernel:
        ///  
        ///  \f[\texttt{K} =  \alpha \begin{bmatrix} 1 & 1 & 1 &  \cdots & 1 & 1  \\ 1 & 1 & 1 &  \cdots & 1 & 1  \\ \hdotsfor{6} \\ 1 & 1 & 1 &  \cdots & 1 & 1 \end{bmatrix}\f]
        ///  
        ///  where
        ///  
        ///  \f[\alpha = \begin{cases} \frac{1}{\texttt{ksize.width*ksize.height}} & \texttt{when } \texttt{normalize=true}  \\1 & \texttt{otherwise}\end{cases}\f]
        ///  
        ///  Unnormalized box filter is useful for computing various integral characteristics over each pixel
        ///  neighborhood, such as covariance matrices of image derivatives (used in dense optical flow
        ///  algorithms, and so on). If you need to compute pixel sums over variable-size windows, use #integral.
        /// </remarks>
        /// <param name="src">
        /// input image.
        /// </param>
        /// <param name="dst">
        /// output image of the same size and type as src.
        /// </param>
        /// <param name="ddepth">
        /// the output image depth (-1 to use src.depth()).
        /// </param>
        /// <param name="ksize">
        /// blurring kernel size.
        /// </param>
        /// <param name="anchor">
        /// anchor point; default value Point(-1,-1) means that the anchor is at the kernel
        ///  center.
        /// </param>
        /// <param name="normalize">
        /// flag, specifying whether the kernel is normalized by its area or not.
        /// </param>
        /// <param name="borderType">
        /// border mode used to extrapolate pixels outside of the image, see #BorderTypes. #BORDER_WRAP is not supported.
        ///  @sa  blur, bilateralFilter, GaussianBlur, medianBlur, integral
        /// </param>
        public static void boxFilter(Mat src, Mat dst, int ddepth, Size ksize, Point anchor, bool normalize, int borderType)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_boxFilter_10(src._nativeObj, dst._nativeObj, ddepth, ksize.width, ksize.height, anchor.x, anchor.y, normalize, borderType);

        }

        /// <summary>
        ///  Blurs an image using the box filter.
        /// </summary>
        /// <remarks>
        ///  The function smooths an image using the kernel:
        ///  
        ///  \f[\texttt{K} =  \alpha \begin{bmatrix} 1 & 1 & 1 &  \cdots & 1 & 1  \\ 1 & 1 & 1 &  \cdots & 1 & 1  \\ \hdotsfor{6} \\ 1 & 1 & 1 &  \cdots & 1 & 1 \end{bmatrix}\f]
        ///  
        ///  where
        ///  
        ///  \f[\alpha = \begin{cases} \frac{1}{\texttt{ksize.width*ksize.height}} & \texttt{when } \texttt{normalize=true}  \\1 & \texttt{otherwise}\end{cases}\f]
        ///  
        ///  Unnormalized box filter is useful for computing various integral characteristics over each pixel
        ///  neighborhood, such as covariance matrices of image derivatives (used in dense optical flow
        ///  algorithms, and so on). If you need to compute pixel sums over variable-size windows, use #integral.
        /// </remarks>
        /// <param name="src">
        /// input image.
        /// </param>
        /// <param name="dst">
        /// output image of the same size and type as src.
        /// </param>
        /// <param name="ddepth">
        /// the output image depth (-1 to use src.depth()).
        /// </param>
        /// <param name="ksize">
        /// blurring kernel size.
        /// </param>
        /// <param name="anchor">
        /// anchor point; default value Point(-1,-1) means that the anchor is at the kernel
        ///  center.
        /// </param>
        /// <param name="normalize">
        /// flag, specifying whether the kernel is normalized by its area or not.
        /// </param>
        /// <param name="borderType">
        /// border mode used to extrapolate pixels outside of the image, see #BorderTypes. #BORDER_WRAP is not supported.
        ///  @sa  blur, bilateralFilter, GaussianBlur, medianBlur, integral
        /// </param>
        public static void boxFilter(Mat src, Mat dst, int ddepth, Size ksize, Point anchor, bool normalize)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_boxFilter_11(src._nativeObj, dst._nativeObj, ddepth, ksize.width, ksize.height, anchor.x, anchor.y, normalize);

        }

        /// <summary>
        ///  Blurs an image using the box filter.
        /// </summary>
        /// <remarks>
        ///  The function smooths an image using the kernel:
        ///  
        ///  \f[\texttt{K} =  \alpha \begin{bmatrix} 1 & 1 & 1 &  \cdots & 1 & 1  \\ 1 & 1 & 1 &  \cdots & 1 & 1  \\ \hdotsfor{6} \\ 1 & 1 & 1 &  \cdots & 1 & 1 \end{bmatrix}\f]
        ///  
        ///  where
        ///  
        ///  \f[\alpha = \begin{cases} \frac{1}{\texttt{ksize.width*ksize.height}} & \texttt{when } \texttt{normalize=true}  \\1 & \texttt{otherwise}\end{cases}\f]
        ///  
        ///  Unnormalized box filter is useful for computing various integral characteristics over each pixel
        ///  neighborhood, such as covariance matrices of image derivatives (used in dense optical flow
        ///  algorithms, and so on). If you need to compute pixel sums over variable-size windows, use #integral.
        /// </remarks>
        /// <param name="src">
        /// input image.
        /// </param>
        /// <param name="dst">
        /// output image of the same size and type as src.
        /// </param>
        /// <param name="ddepth">
        /// the output image depth (-1 to use src.depth()).
        /// </param>
        /// <param name="ksize">
        /// blurring kernel size.
        /// </param>
        /// <param name="anchor">
        /// anchor point; default value Point(-1,-1) means that the anchor is at the kernel
        ///  center.
        /// </param>
        /// <param name="normalize">
        /// flag, specifying whether the kernel is normalized by its area or not.
        /// </param>
        /// <param name="borderType">
        /// border mode used to extrapolate pixels outside of the image, see #BorderTypes. #BORDER_WRAP is not supported.
        ///  @sa  blur, bilateralFilter, GaussianBlur, medianBlur, integral
        /// </param>
        public static void boxFilter(Mat src, Mat dst, int ddepth, Size ksize, Point anchor)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_boxFilter_12(src._nativeObj, dst._nativeObj, ddepth, ksize.width, ksize.height, anchor.x, anchor.y);

        }

        /// <summary>
        ///  Blurs an image using the box filter.
        /// </summary>
        /// <remarks>
        ///  The function smooths an image using the kernel:
        ///  
        ///  \f[\texttt{K} =  \alpha \begin{bmatrix} 1 & 1 & 1 &  \cdots & 1 & 1  \\ 1 & 1 & 1 &  \cdots & 1 & 1  \\ \hdotsfor{6} \\ 1 & 1 & 1 &  \cdots & 1 & 1 \end{bmatrix}\f]
        ///  
        ///  where
        ///  
        ///  \f[\alpha = \begin{cases} \frac{1}{\texttt{ksize.width*ksize.height}} & \texttt{when } \texttt{normalize=true}  \\1 & \texttt{otherwise}\end{cases}\f]
        ///  
        ///  Unnormalized box filter is useful for computing various integral characteristics over each pixel
        ///  neighborhood, such as covariance matrices of image derivatives (used in dense optical flow
        ///  algorithms, and so on). If you need to compute pixel sums over variable-size windows, use #integral.
        /// </remarks>
        /// <param name="src">
        /// input image.
        /// </param>
        /// <param name="dst">
        /// output image of the same size and type as src.
        /// </param>
        /// <param name="ddepth">
        /// the output image depth (-1 to use src.depth()).
        /// </param>
        /// <param name="ksize">
        /// blurring kernel size.
        /// </param>
        /// <param name="anchor">
        /// anchor point; default value Point(-1,-1) means that the anchor is at the kernel
        ///  center.
        /// </param>
        /// <param name="normalize">
        /// flag, specifying whether the kernel is normalized by its area or not.
        /// </param>
        /// <param name="borderType">
        /// border mode used to extrapolate pixels outside of the image, see #BorderTypes. #BORDER_WRAP is not supported.
        ///  @sa  blur, bilateralFilter, GaussianBlur, medianBlur, integral
        /// </param>
        public static void boxFilter(Mat src, Mat dst, int ddepth, Size ksize)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_boxFilter_13(src._nativeObj, dst._nativeObj, ddepth, ksize.width, ksize.height);

        }

        //
        // C++:  void cv::sqrBoxFilter(Mat src, Mat& dst, int ddepth, Size ksize, Point anchor = Point(-1, -1), bool normalize = true, int borderType = BORDER_DEFAULT)
        //

        /// <summary>
        ///  Calculates the normalized sum of squares of the pixel values overlapping the filter.
        /// </summary>
        /// <remarks>
        ///  For every pixel \f$ (x, y) \f$ in the source image, the function calculates the sum of squares of those neighboring
        ///  pixel values which overlap the filter placed over the pixel \f$ (x, y) \f$.
        ///  
        ///  The unnormalized square box filter can be useful in computing local image statistics such as the local
        ///  variance and standard deviation around the neighborhood of a pixel.
        /// </remarks>
        /// <param name="src">
        /// input image
        /// </param>
        /// <param name="dst">
        /// output image of the same size and type as src
        /// </param>
        /// <param name="ddepth">
        /// the output image depth (-1 to use src.depth())
        /// </param>
        /// <param name="ksize">
        /// kernel size
        /// </param>
        /// <param name="anchor">
        /// kernel anchor point. The default value of Point(-1, -1) denotes that the anchor is at the kernel
        ///  center.
        /// </param>
        /// <param name="normalize">
        /// flag, specifying whether the kernel is to be normalized by it's area or not.
        /// </param>
        /// <param name="borderType">
        /// border mode used to extrapolate pixels outside of the image, see #BorderTypes. #BORDER_WRAP is not supported.
        ///  @sa boxFilter
        /// </param>
        public static void sqrBoxFilter(Mat src, Mat dst, int ddepth, Size ksize, Point anchor, bool normalize, int borderType)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_sqrBoxFilter_10(src._nativeObj, dst._nativeObj, ddepth, ksize.width, ksize.height, anchor.x, anchor.y, normalize, borderType);

        }

        /// <summary>
        ///  Calculates the normalized sum of squares of the pixel values overlapping the filter.
        /// </summary>
        /// <remarks>
        ///  For every pixel \f$ (x, y) \f$ in the source image, the function calculates the sum of squares of those neighboring
        ///  pixel values which overlap the filter placed over the pixel \f$ (x, y) \f$.
        ///  
        ///  The unnormalized square box filter can be useful in computing local image statistics such as the local
        ///  variance and standard deviation around the neighborhood of a pixel.
        /// </remarks>
        /// <param name="src">
        /// input image
        /// </param>
        /// <param name="dst">
        /// output image of the same size and type as src
        /// </param>
        /// <param name="ddepth">
        /// the output image depth (-1 to use src.depth())
        /// </param>
        /// <param name="ksize">
        /// kernel size
        /// </param>
        /// <param name="anchor">
        /// kernel anchor point. The default value of Point(-1, -1) denotes that the anchor is at the kernel
        ///  center.
        /// </param>
        /// <param name="normalize">
        /// flag, specifying whether the kernel is to be normalized by it's area or not.
        /// </param>
        /// <param name="borderType">
        /// border mode used to extrapolate pixels outside of the image, see #BorderTypes. #BORDER_WRAP is not supported.
        ///  @sa boxFilter
        /// </param>
        public static void sqrBoxFilter(Mat src, Mat dst, int ddepth, Size ksize, Point anchor, bool normalize)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_sqrBoxFilter_11(src._nativeObj, dst._nativeObj, ddepth, ksize.width, ksize.height, anchor.x, anchor.y, normalize);

        }

        /// <summary>
        ///  Calculates the normalized sum of squares of the pixel values overlapping the filter.
        /// </summary>
        /// <remarks>
        ///  For every pixel \f$ (x, y) \f$ in the source image, the function calculates the sum of squares of those neighboring
        ///  pixel values which overlap the filter placed over the pixel \f$ (x, y) \f$.
        ///  
        ///  The unnormalized square box filter can be useful in computing local image statistics such as the local
        ///  variance and standard deviation around the neighborhood of a pixel.
        /// </remarks>
        /// <param name="src">
        /// input image
        /// </param>
        /// <param name="dst">
        /// output image of the same size and type as src
        /// </param>
        /// <param name="ddepth">
        /// the output image depth (-1 to use src.depth())
        /// </param>
        /// <param name="ksize">
        /// kernel size
        /// </param>
        /// <param name="anchor">
        /// kernel anchor point. The default value of Point(-1, -1) denotes that the anchor is at the kernel
        ///  center.
        /// </param>
        /// <param name="normalize">
        /// flag, specifying whether the kernel is to be normalized by it's area or not.
        /// </param>
        /// <param name="borderType">
        /// border mode used to extrapolate pixels outside of the image, see #BorderTypes. #BORDER_WRAP is not supported.
        ///  @sa boxFilter
        /// </param>
        public static void sqrBoxFilter(Mat src, Mat dst, int ddepth, Size ksize, Point anchor)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_sqrBoxFilter_12(src._nativeObj, dst._nativeObj, ddepth, ksize.width, ksize.height, anchor.x, anchor.y);

        }

        /// <summary>
        ///  Calculates the normalized sum of squares of the pixel values overlapping the filter.
        /// </summary>
        /// <remarks>
        ///  For every pixel \f$ (x, y) \f$ in the source image, the function calculates the sum of squares of those neighboring
        ///  pixel values which overlap the filter placed over the pixel \f$ (x, y) \f$.
        ///  
        ///  The unnormalized square box filter can be useful in computing local image statistics such as the local
        ///  variance and standard deviation around the neighborhood of a pixel.
        /// </remarks>
        /// <param name="src">
        /// input image
        /// </param>
        /// <param name="dst">
        /// output image of the same size and type as src
        /// </param>
        /// <param name="ddepth">
        /// the output image depth (-1 to use src.depth())
        /// </param>
        /// <param name="ksize">
        /// kernel size
        /// </param>
        /// <param name="anchor">
        /// kernel anchor point. The default value of Point(-1, -1) denotes that the anchor is at the kernel
        ///  center.
        /// </param>
        /// <param name="normalize">
        /// flag, specifying whether the kernel is to be normalized by it's area or not.
        /// </param>
        /// <param name="borderType">
        /// border mode used to extrapolate pixels outside of the image, see #BorderTypes. #BORDER_WRAP is not supported.
        ///  @sa boxFilter
        /// </param>
        public static void sqrBoxFilter(Mat src, Mat dst, int ddepth, Size ksize)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_sqrBoxFilter_13(src._nativeObj, dst._nativeObj, ddepth, ksize.width, ksize.height);

        }

        //
        // C++:  void cv::blur(Mat src, Mat& dst, Size ksize, Point anchor = Point(-1,-1), int borderType = BORDER_DEFAULT)
        //

        /// <summary>
        ///  Blurs an image using the normalized box filter.
        /// </summary>
        /// <remarks>
        ///  The function smooths an image using the kernel:
        ///  
        ///  \f[\texttt{K} =  \frac{1}{\texttt{ksize.width*ksize.height}} \begin{bmatrix} 1 & 1 & 1 &  \cdots & 1 & 1  \\ 1 & 1 & 1 &  \cdots & 1 & 1  \\ \hdotsfor{6} \\ 1 & 1 & 1 &  \cdots & 1 & 1  \\ \end{bmatrix}\f]
        ///  
        ///  The call `blur(src, dst, ksize, anchor, borderType)` is equivalent to `boxFilter(src, dst, src.type(), ksize,
        ///  anchor, true, borderType)`.
        /// </remarks>
        /// <param name="src">
        /// input image; it can have any number of channels, which are processed independently, but
        ///  the depth should be CV_8U, CV_16U, CV_16S, CV_32F or CV_64F.
        /// </param>
        /// <param name="dst">
        /// output image of the same size and type as src.
        /// </param>
        /// <param name="ksize">
        /// blurring kernel size.
        /// </param>
        /// <param name="anchor">
        /// anchor point; default value Point(-1,-1) means that the anchor is at the kernel
        ///  center.
        /// </param>
        /// <param name="borderType">
        /// border mode used to extrapolate pixels outside of the image, see #BorderTypes. #BORDER_WRAP is not supported.
        ///  @sa  boxFilter, bilateralFilter, GaussianBlur, medianBlur
        /// </param>
        public static void blur(Mat src, Mat dst, Size ksize, Point anchor, int borderType)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_blur_10(src._nativeObj, dst._nativeObj, ksize.width, ksize.height, anchor.x, anchor.y, borderType);

        }

        /// <summary>
        ///  Blurs an image using the normalized box filter.
        /// </summary>
        /// <remarks>
        ///  The function smooths an image using the kernel:
        ///  
        ///  \f[\texttt{K} =  \frac{1}{\texttt{ksize.width*ksize.height}} \begin{bmatrix} 1 & 1 & 1 &  \cdots & 1 & 1  \\ 1 & 1 & 1 &  \cdots & 1 & 1  \\ \hdotsfor{6} \\ 1 & 1 & 1 &  \cdots & 1 & 1  \\ \end{bmatrix}\f]
        ///  
        ///  The call `blur(src, dst, ksize, anchor, borderType)` is equivalent to `boxFilter(src, dst, src.type(), ksize,
        ///  anchor, true, borderType)`.
        /// </remarks>
        /// <param name="src">
        /// input image; it can have any number of channels, which are processed independently, but
        ///  the depth should be CV_8U, CV_16U, CV_16S, CV_32F or CV_64F.
        /// </param>
        /// <param name="dst">
        /// output image of the same size and type as src.
        /// </param>
        /// <param name="ksize">
        /// blurring kernel size.
        /// </param>
        /// <param name="anchor">
        /// anchor point; default value Point(-1,-1) means that the anchor is at the kernel
        ///  center.
        /// </param>
        /// <param name="borderType">
        /// border mode used to extrapolate pixels outside of the image, see #BorderTypes. #BORDER_WRAP is not supported.
        ///  @sa  boxFilter, bilateralFilter, GaussianBlur, medianBlur
        /// </param>
        public static void blur(Mat src, Mat dst, Size ksize, Point anchor)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_blur_11(src._nativeObj, dst._nativeObj, ksize.width, ksize.height, anchor.x, anchor.y);

        }

        /// <summary>
        ///  Blurs an image using the normalized box filter.
        /// </summary>
        /// <remarks>
        ///  The function smooths an image using the kernel:
        ///  
        ///  \f[\texttt{K} =  \frac{1}{\texttt{ksize.width*ksize.height}} \begin{bmatrix} 1 & 1 & 1 &  \cdots & 1 & 1  \\ 1 & 1 & 1 &  \cdots & 1 & 1  \\ \hdotsfor{6} \\ 1 & 1 & 1 &  \cdots & 1 & 1  \\ \end{bmatrix}\f]
        ///  
        ///  The call `blur(src, dst, ksize, anchor, borderType)` is equivalent to `boxFilter(src, dst, src.type(), ksize,
        ///  anchor, true, borderType)`.
        /// </remarks>
        /// <param name="src">
        /// input image; it can have any number of channels, which are processed independently, but
        ///  the depth should be CV_8U, CV_16U, CV_16S, CV_32F or CV_64F.
        /// </param>
        /// <param name="dst">
        /// output image of the same size and type as src.
        /// </param>
        /// <param name="ksize">
        /// blurring kernel size.
        /// </param>
        /// <param name="anchor">
        /// anchor point; default value Point(-1,-1) means that the anchor is at the kernel
        ///  center.
        /// </param>
        /// <param name="borderType">
        /// border mode used to extrapolate pixels outside of the image, see #BorderTypes. #BORDER_WRAP is not supported.
        ///  @sa  boxFilter, bilateralFilter, GaussianBlur, medianBlur
        /// </param>
        public static void blur(Mat src, Mat dst, Size ksize)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_blur_12(src._nativeObj, dst._nativeObj, ksize.width, ksize.height);

        }

        //
        // C++:  void cv::stackBlur(Mat src, Mat& dst, Size ksize)
        //

        /// <summary>
        ///  Blurs an image using the stackBlur.
        /// </summary>
        /// <remarks>
        ///  The function applies and stackBlur to an image.
        ///  stackBlur can generate similar results as Gaussian blur, and the time consumption does not increase with the increase of kernel size.
        ///  It creates a kind of moving stack of colors whilst scanning through the image. Thereby it just has to add one new block of color to the right side
        ///  of the stack and remove the leftmost color. The remaining colors on the topmost layer of the stack are either added on or reduced by one,
        ///  depending on if they are on the right or on the left side of the stack. The only supported borderType is BORDER_REPLICATE.
        ///  Original paper was proposed by Mario Klingemann, which can be found https://underdestruction.com/2004/02/25/stackblur-2004.
        /// </remarks>
        /// <param name="src">
        /// input image. The number of channels can be arbitrary, but the depth should be one of
        ///  CV_8U, CV_16U, CV_16S or CV_32F.
        /// </param>
        /// <param name="dst">
        /// output image of the same size and type as src.
        /// </param>
        /// <param name="ksize">
        /// stack-blurring kernel size. The ksize.width and ksize.height can differ but they both must be
        ///  positive and odd.
        /// </param>
        public static void stackBlur(Mat src, Mat dst, Size ksize)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_stackBlur_10(src._nativeObj, dst._nativeObj, ksize.width, ksize.height);

        }

        //
        // C++:  void cv::filter2D(Mat src, Mat& dst, int ddepth, Mat kernel, Point anchor = Point(-1,-1), double delta = 0, int borderType = BORDER_DEFAULT)
        //

        /// <summary>
        ///  Convolves an image with the kernel.
        /// </summary>
        /// <remarks>
        ///  The function applies an arbitrary linear filter to an image. In-place operation is supported. When
        ///  the aperture is partially outside the image, the function interpolates outlier pixel values
        ///  according to the specified border mode.
        ///  
        ///  The function does actually compute correlation, not the convolution:
        ///  
        ///  \f[\texttt{dst} (x,y) =  \sum _{ \substack{0\leq x' < \texttt{kernel.cols}\\{0\leq y' < \texttt{kernel.rows}}}}  \texttt{kernel} (x',y')* \texttt{src} (x+x'- \texttt{anchor.x} ,y+y'- \texttt{anchor.y} )\f]
        ///  
        ///  That is, the kernel is not mirrored around the anchor point. If you need a real convolution, flip
        ///  the kernel using #flip and set the new anchor to `(kernel.cols - anchor.x - 1, kernel.rows -
        ///  anchor.y - 1)`.
        ///  
        ///  The function uses the DFT-based algorithm in case of sufficiently large kernels (~`11 x 11` or
        ///  larger) and the direct algorithm for small kernels.
        /// </remarks>
        /// <param name="src">
        /// input image.
        /// </param>
        /// <param name="dst">
        /// output image of the same size and the same number of channels as src.
        /// </param>
        /// <param name="ddepth">
        /// desired depth of the destination image, see @ref filter_depths "combinations"
        /// </param>
        /// <param name="kernel">
        /// convolution kernel (or rather a correlation kernel), a single-channel floating point
        ///  matrix; if you want to apply different kernels to different channels, split the image into
        ///  separate color planes using split and process them individually.
        /// </param>
        /// <param name="anchor">
        /// anchor of the kernel that indicates the relative position of a filtered point within
        ///  the kernel; the anchor should lie within the kernel; default value (-1,-1) means that the anchor
        ///  is at the kernel center.
        /// </param>
        /// <param name="delta">
        /// optional value added to the filtered pixels before storing them in dst.
        /// </param>
        /// <param name="borderType">
        /// pixel extrapolation method, see #BorderTypes. #BORDER_WRAP is not supported.
        ///  @sa  sepFilter2D, dft, matchTemplate
        /// </param>
        public static void filter2D(Mat src, Mat dst, int ddepth, Mat kernel, Point anchor, double delta, int borderType)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            kernel?.ThrowIfDisposed();

            imgproc_Imgproc_filter2D_10(src._nativeObj, dst._nativeObj, ddepth, kernel._nativeObj, anchor.x, anchor.y, delta, borderType);

        }

        /// <summary>
        ///  Convolves an image with the kernel.
        /// </summary>
        /// <remarks>
        ///  The function applies an arbitrary linear filter to an image. In-place operation is supported. When
        ///  the aperture is partially outside the image, the function interpolates outlier pixel values
        ///  according to the specified border mode.
        ///  
        ///  The function does actually compute correlation, not the convolution:
        ///  
        ///  \f[\texttt{dst} (x,y) =  \sum _{ \substack{0\leq x' < \texttt{kernel.cols}\\{0\leq y' < \texttt{kernel.rows}}}}  \texttt{kernel} (x',y')* \texttt{src} (x+x'- \texttt{anchor.x} ,y+y'- \texttt{anchor.y} )\f]
        ///  
        ///  That is, the kernel is not mirrored around the anchor point. If you need a real convolution, flip
        ///  the kernel using #flip and set the new anchor to `(kernel.cols - anchor.x - 1, kernel.rows -
        ///  anchor.y - 1)`.
        ///  
        ///  The function uses the DFT-based algorithm in case of sufficiently large kernels (~`11 x 11` or
        ///  larger) and the direct algorithm for small kernels.
        /// </remarks>
        /// <param name="src">
        /// input image.
        /// </param>
        /// <param name="dst">
        /// output image of the same size and the same number of channels as src.
        /// </param>
        /// <param name="ddepth">
        /// desired depth of the destination image, see @ref filter_depths "combinations"
        /// </param>
        /// <param name="kernel">
        /// convolution kernel (or rather a correlation kernel), a single-channel floating point
        ///  matrix; if you want to apply different kernels to different channels, split the image into
        ///  separate color planes using split and process them individually.
        /// </param>
        /// <param name="anchor">
        /// anchor of the kernel that indicates the relative position of a filtered point within
        ///  the kernel; the anchor should lie within the kernel; default value (-1,-1) means that the anchor
        ///  is at the kernel center.
        /// </param>
        /// <param name="delta">
        /// optional value added to the filtered pixels before storing them in dst.
        /// </param>
        /// <param name="borderType">
        /// pixel extrapolation method, see #BorderTypes. #BORDER_WRAP is not supported.
        ///  @sa  sepFilter2D, dft, matchTemplate
        /// </param>
        public static void filter2D(Mat src, Mat dst, int ddepth, Mat kernel, Point anchor, double delta)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            kernel?.ThrowIfDisposed();

            imgproc_Imgproc_filter2D_11(src._nativeObj, dst._nativeObj, ddepth, kernel._nativeObj, anchor.x, anchor.y, delta);

        }

        /// <summary>
        ///  Convolves an image with the kernel.
        /// </summary>
        /// <remarks>
        ///  The function applies an arbitrary linear filter to an image. In-place operation is supported. When
        ///  the aperture is partially outside the image, the function interpolates outlier pixel values
        ///  according to the specified border mode.
        ///  
        ///  The function does actually compute correlation, not the convolution:
        ///  
        ///  \f[\texttt{dst} (x,y) =  \sum _{ \substack{0\leq x' < \texttt{kernel.cols}\\{0\leq y' < \texttt{kernel.rows}}}}  \texttt{kernel} (x',y')* \texttt{src} (x+x'- \texttt{anchor.x} ,y+y'- \texttt{anchor.y} )\f]
        ///  
        ///  That is, the kernel is not mirrored around the anchor point. If you need a real convolution, flip
        ///  the kernel using #flip and set the new anchor to `(kernel.cols - anchor.x - 1, kernel.rows -
        ///  anchor.y - 1)`.
        ///  
        ///  The function uses the DFT-based algorithm in case of sufficiently large kernels (~`11 x 11` or
        ///  larger) and the direct algorithm for small kernels.
        /// </remarks>
        /// <param name="src">
        /// input image.
        /// </param>
        /// <param name="dst">
        /// output image of the same size and the same number of channels as src.
        /// </param>
        /// <param name="ddepth">
        /// desired depth of the destination image, see @ref filter_depths "combinations"
        /// </param>
        /// <param name="kernel">
        /// convolution kernel (or rather a correlation kernel), a single-channel floating point
        ///  matrix; if you want to apply different kernels to different channels, split the image into
        ///  separate color planes using split and process them individually.
        /// </param>
        /// <param name="anchor">
        /// anchor of the kernel that indicates the relative position of a filtered point within
        ///  the kernel; the anchor should lie within the kernel; default value (-1,-1) means that the anchor
        ///  is at the kernel center.
        /// </param>
        /// <param name="delta">
        /// optional value added to the filtered pixels before storing them in dst.
        /// </param>
        /// <param name="borderType">
        /// pixel extrapolation method, see #BorderTypes. #BORDER_WRAP is not supported.
        ///  @sa  sepFilter2D, dft, matchTemplate
        /// </param>
        public static void filter2D(Mat src, Mat dst, int ddepth, Mat kernel, Point anchor)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            kernel?.ThrowIfDisposed();

            imgproc_Imgproc_filter2D_12(src._nativeObj, dst._nativeObj, ddepth, kernel._nativeObj, anchor.x, anchor.y);

        }

        /// <summary>
        ///  Convolves an image with the kernel.
        /// </summary>
        /// <remarks>
        ///  The function applies an arbitrary linear filter to an image. In-place operation is supported. When
        ///  the aperture is partially outside the image, the function interpolates outlier pixel values
        ///  according to the specified border mode.
        ///  
        ///  The function does actually compute correlation, not the convolution:
        ///  
        ///  \f[\texttt{dst} (x,y) =  \sum _{ \substack{0\leq x' < \texttt{kernel.cols}\\{0\leq y' < \texttt{kernel.rows}}}}  \texttt{kernel} (x',y')* \texttt{src} (x+x'- \texttt{anchor.x} ,y+y'- \texttt{anchor.y} )\f]
        ///  
        ///  That is, the kernel is not mirrored around the anchor point. If you need a real convolution, flip
        ///  the kernel using #flip and set the new anchor to `(kernel.cols - anchor.x - 1, kernel.rows -
        ///  anchor.y - 1)`.
        ///  
        ///  The function uses the DFT-based algorithm in case of sufficiently large kernels (~`11 x 11` or
        ///  larger) and the direct algorithm for small kernels.
        /// </remarks>
        /// <param name="src">
        /// input image.
        /// </param>
        /// <param name="dst">
        /// output image of the same size and the same number of channels as src.
        /// </param>
        /// <param name="ddepth">
        /// desired depth of the destination image, see @ref filter_depths "combinations"
        /// </param>
        /// <param name="kernel">
        /// convolution kernel (or rather a correlation kernel), a single-channel floating point
        ///  matrix; if you want to apply different kernels to different channels, split the image into
        ///  separate color planes using split and process them individually.
        /// </param>
        /// <param name="anchor">
        /// anchor of the kernel that indicates the relative position of a filtered point within
        ///  the kernel; the anchor should lie within the kernel; default value (-1,-1) means that the anchor
        ///  is at the kernel center.
        /// </param>
        /// <param name="delta">
        /// optional value added to the filtered pixels before storing them in dst.
        /// </param>
        /// <param name="borderType">
        /// pixel extrapolation method, see #BorderTypes. #BORDER_WRAP is not supported.
        ///  @sa  sepFilter2D, dft, matchTemplate
        /// </param>
        public static void filter2D(Mat src, Mat dst, int ddepth, Mat kernel)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            kernel?.ThrowIfDisposed();

            imgproc_Imgproc_filter2D_13(src._nativeObj, dst._nativeObj, ddepth, kernel._nativeObj);

        }

        //
        // C++:  void cv::filter2D(Mat src, Mat& dst, Mat kernel, Filter2DParams _params = Filter2DParams())
        //

        public static void filter2Dp(Mat src, Mat dst, Mat kernel, Filter2DParams _params)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            kernel?.ThrowIfDisposed();
            _params?.ThrowIfDisposed();

            imgproc_Imgproc_filter2Dp_10(src._nativeObj, dst._nativeObj, kernel._nativeObj, _params.getNativeObjAddr());

        }

        public static void filter2Dp(Mat src, Mat dst, Mat kernel)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            kernel?.ThrowIfDisposed();

            imgproc_Imgproc_filter2Dp_11(src._nativeObj, dst._nativeObj, kernel._nativeObj);

        }

        //
        // C++:  void cv::sepFilter2D(Mat src, Mat& dst, int ddepth, Mat kernelX, Mat kernelY, Point anchor = Point(-1,-1), double delta = 0, int borderType = BORDER_DEFAULT)
        //

        /// <summary>
        ///  Applies a separable linear filter to an image.
        /// </summary>
        /// <remarks>
        ///  The function applies a separable linear filter to the image. That is, first, every row of src is
        ///  filtered with the 1D kernel kernelX. Then, every column of the result is filtered with the 1D
        ///  kernel kernelY. The final result shifted by delta is stored in dst .
        /// </remarks>
        /// <param name="src">
        /// Source image.
        /// </param>
        /// <param name="dst">
        /// Destination image of the same size and the same number of channels as src .
        /// </param>
        /// <param name="ddepth">
        /// Destination image depth, see @ref filter_depths "combinations"
        /// </param>
        /// <param name="kernelX">
        /// Coefficients for filtering each row.
        /// </param>
        /// <param name="kernelY">
        /// Coefficients for filtering each column.
        /// </param>
        /// <param name="anchor">
        /// Anchor position within the kernel. The default value \f$(-1,-1)\f$ means that the anchor
        ///  is at the kernel center.
        /// </param>
        /// <param name="delta">
        /// Value added to the filtered results before storing them.
        /// </param>
        /// <param name="borderType">
        /// Pixel extrapolation method, see #BorderTypes. #BORDER_WRAP is not supported.
        ///  @sa  filter2D, Sobel, GaussianBlur, boxFilter, blur
        /// </param>
        public static void sepFilter2D(Mat src, Mat dst, int ddepth, Mat kernelX, Mat kernelY, Point anchor, double delta, int borderType)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            kernelX?.ThrowIfDisposed();
            kernelY?.ThrowIfDisposed();

            imgproc_Imgproc_sepFilter2D_10(src._nativeObj, dst._nativeObj, ddepth, kernelX._nativeObj, kernelY._nativeObj, anchor.x, anchor.y, delta, borderType);

        }

        /// <summary>
        ///  Applies a separable linear filter to an image.
        /// </summary>
        /// <remarks>
        ///  The function applies a separable linear filter to the image. That is, first, every row of src is
        ///  filtered with the 1D kernel kernelX. Then, every column of the result is filtered with the 1D
        ///  kernel kernelY. The final result shifted by delta is stored in dst .
        /// </remarks>
        /// <param name="src">
        /// Source image.
        /// </param>
        /// <param name="dst">
        /// Destination image of the same size and the same number of channels as src .
        /// </param>
        /// <param name="ddepth">
        /// Destination image depth, see @ref filter_depths "combinations"
        /// </param>
        /// <param name="kernelX">
        /// Coefficients for filtering each row.
        /// </param>
        /// <param name="kernelY">
        /// Coefficients for filtering each column.
        /// </param>
        /// <param name="anchor">
        /// Anchor position within the kernel. The default value \f$(-1,-1)\f$ means that the anchor
        ///  is at the kernel center.
        /// </param>
        /// <param name="delta">
        /// Value added to the filtered results before storing them.
        /// </param>
        /// <param name="borderType">
        /// Pixel extrapolation method, see #BorderTypes. #BORDER_WRAP is not supported.
        ///  @sa  filter2D, Sobel, GaussianBlur, boxFilter, blur
        /// </param>
        public static void sepFilter2D(Mat src, Mat dst, int ddepth, Mat kernelX, Mat kernelY, Point anchor, double delta)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            kernelX?.ThrowIfDisposed();
            kernelY?.ThrowIfDisposed();

            imgproc_Imgproc_sepFilter2D_11(src._nativeObj, dst._nativeObj, ddepth, kernelX._nativeObj, kernelY._nativeObj, anchor.x, anchor.y, delta);

        }

        /// <summary>
        ///  Applies a separable linear filter to an image.
        /// </summary>
        /// <remarks>
        ///  The function applies a separable linear filter to the image. That is, first, every row of src is
        ///  filtered with the 1D kernel kernelX. Then, every column of the result is filtered with the 1D
        ///  kernel kernelY. The final result shifted by delta is stored in dst .
        /// </remarks>
        /// <param name="src">
        /// Source image.
        /// </param>
        /// <param name="dst">
        /// Destination image of the same size and the same number of channels as src .
        /// </param>
        /// <param name="ddepth">
        /// Destination image depth, see @ref filter_depths "combinations"
        /// </param>
        /// <param name="kernelX">
        /// Coefficients for filtering each row.
        /// </param>
        /// <param name="kernelY">
        /// Coefficients for filtering each column.
        /// </param>
        /// <param name="anchor">
        /// Anchor position within the kernel. The default value \f$(-1,-1)\f$ means that the anchor
        ///  is at the kernel center.
        /// </param>
        /// <param name="delta">
        /// Value added to the filtered results before storing them.
        /// </param>
        /// <param name="borderType">
        /// Pixel extrapolation method, see #BorderTypes. #BORDER_WRAP is not supported.
        ///  @sa  filter2D, Sobel, GaussianBlur, boxFilter, blur
        /// </param>
        public static void sepFilter2D(Mat src, Mat dst, int ddepth, Mat kernelX, Mat kernelY, Point anchor)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            kernelX?.ThrowIfDisposed();
            kernelY?.ThrowIfDisposed();

            imgproc_Imgproc_sepFilter2D_12(src._nativeObj, dst._nativeObj, ddepth, kernelX._nativeObj, kernelY._nativeObj, anchor.x, anchor.y);

        }

        /// <summary>
        ///  Applies a separable linear filter to an image.
        /// </summary>
        /// <remarks>
        ///  The function applies a separable linear filter to the image. That is, first, every row of src is
        ///  filtered with the 1D kernel kernelX. Then, every column of the result is filtered with the 1D
        ///  kernel kernelY. The final result shifted by delta is stored in dst .
        /// </remarks>
        /// <param name="src">
        /// Source image.
        /// </param>
        /// <param name="dst">
        /// Destination image of the same size and the same number of channels as src .
        /// </param>
        /// <param name="ddepth">
        /// Destination image depth, see @ref filter_depths "combinations"
        /// </param>
        /// <param name="kernelX">
        /// Coefficients for filtering each row.
        /// </param>
        /// <param name="kernelY">
        /// Coefficients for filtering each column.
        /// </param>
        /// <param name="anchor">
        /// Anchor position within the kernel. The default value \f$(-1,-1)\f$ means that the anchor
        ///  is at the kernel center.
        /// </param>
        /// <param name="delta">
        /// Value added to the filtered results before storing them.
        /// </param>
        /// <param name="borderType">
        /// Pixel extrapolation method, see #BorderTypes. #BORDER_WRAP is not supported.
        ///  @sa  filter2D, Sobel, GaussianBlur, boxFilter, blur
        /// </param>
        public static void sepFilter2D(Mat src, Mat dst, int ddepth, Mat kernelX, Mat kernelY)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            kernelX?.ThrowIfDisposed();
            kernelY?.ThrowIfDisposed();

            imgproc_Imgproc_sepFilter2D_13(src._nativeObj, dst._nativeObj, ddepth, kernelX._nativeObj, kernelY._nativeObj);

        }

        //
        // C++:  void cv::Sobel(Mat src, Mat& dst, int ddepth, int dx, int dy, int ksize = 3, double scale = 1, double delta = 0, int borderType = BORDER_DEFAULT)
        //

        /// <summary>
        ///  Calculates the first, second, third, or mixed image derivatives using an extended Sobel operator.
        /// </summary>
        /// <remarks>
        ///  In all cases except one, the \f$\texttt{ksize} \times \texttt{ksize}\f$ separable kernel is used to
        ///  calculate the derivative. When \f$\texttt{ksize = 1}\f$, the \f$3 \times 1\f$ or \f$1 \times 3\f$
        ///  kernel is used (that is, no Gaussian smoothing is done). `ksize = 1` can only be used for the first
        ///  or the second x- or y- derivatives.
        ///  
        ///  There is also the special value `ksize = #FILTER_SCHARR (-1)` that corresponds to the \f$3\times3\f$ Scharr
        ///  filter that may give more accurate results than the \f$3\times3\f$ Sobel. The Scharr aperture is
        ///  
        ///  \f[\vecthreethree{-3}{0}{3}{-10}{0}{10}{-3}{0}{3}\f]
        ///  
        ///  for the x-derivative, or transposed for the y-derivative.
        ///  
        ///  The function calculates an image derivative by convolving the image with the appropriate kernel:
        ///  
        ///  \f[\texttt{dst} =  \frac{\partial^{xorder+yorder} \texttt{src}}{\partial x^{xorder} \partial y^{yorder}}\f]
        ///  
        ///  The Sobel operators combine Gaussian smoothing and differentiation, so the result is more or less
        ///  resistant to the noise. Most often, the function is called with ( xorder = 1, yorder = 0, ksize = 3)
        ///  or ( xorder = 0, yorder = 1, ksize = 3) to calculate the first x- or y- image derivative. The first
        ///  case corresponds to a kernel of:
        ///  
        ///  \f[\vecthreethree{-1}{0}{1}{-2}{0}{2}{-1}{0}{1}\f]
        ///  
        ///  The second case corresponds to a kernel of:
        ///  
        ///  \f[\vecthreethree{-1}{-2}{-1}{0}{0}{0}{1}{2}{1}\f]
        /// </remarks>
        /// <param name="src">
        /// input image.
        /// </param>
        /// <param name="dst">
        /// output image of the same size and the same number of channels as src .
        /// </param>
        /// <param name="ddepth">
        /// output image depth, see @ref filter_depths "combinations"; in the case of
        ///      8-bit input images it will result in truncated derivatives.
        /// </param>
        /// <param name="dx">
        /// order of the derivative x.
        /// </param>
        /// <param name="dy">
        /// order of the derivative y.
        /// </param>
        /// <param name="ksize">
        /// size of the extended Sobel kernel; it must be 1, 3, 5, or 7.
        /// </param>
        /// <param name="scale">
        /// optional scale factor for the computed derivative values; by default, no scaling is
        ///  applied (see #getDerivKernels for details).
        /// </param>
        /// <param name="delta">
        /// optional delta value that is added to the results prior to storing them in dst.
        /// </param>
        /// <param name="borderType">
        /// pixel extrapolation method, see #BorderTypes. #BORDER_WRAP is not supported.
        ///  @sa  Scharr, Laplacian, sepFilter2D, filter2D, GaussianBlur, cartToPolar
        /// </param>
        public static void Sobel(Mat src, Mat dst, int ddepth, int dx, int dy, int ksize, double scale, double delta, int borderType)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_Sobel_10(src._nativeObj, dst._nativeObj, ddepth, dx, dy, ksize, scale, delta, borderType);

        }

        /// <summary>
        ///  Calculates the first, second, third, or mixed image derivatives using an extended Sobel operator.
        /// </summary>
        /// <remarks>
        ///  In all cases except one, the \f$\texttt{ksize} \times \texttt{ksize}\f$ separable kernel is used to
        ///  calculate the derivative. When \f$\texttt{ksize = 1}\f$, the \f$3 \times 1\f$ or \f$1 \times 3\f$
        ///  kernel is used (that is, no Gaussian smoothing is done). `ksize = 1` can only be used for the first
        ///  or the second x- or y- derivatives.
        ///  
        ///  There is also the special value `ksize = #FILTER_SCHARR (-1)` that corresponds to the \f$3\times3\f$ Scharr
        ///  filter that may give more accurate results than the \f$3\times3\f$ Sobel. The Scharr aperture is
        ///  
        ///  \f[\vecthreethree{-3}{0}{3}{-10}{0}{10}{-3}{0}{3}\f]
        ///  
        ///  for the x-derivative, or transposed for the y-derivative.
        ///  
        ///  The function calculates an image derivative by convolving the image with the appropriate kernel:
        ///  
        ///  \f[\texttt{dst} =  \frac{\partial^{xorder+yorder} \texttt{src}}{\partial x^{xorder} \partial y^{yorder}}\f]
        ///  
        ///  The Sobel operators combine Gaussian smoothing and differentiation, so the result is more or less
        ///  resistant to the noise. Most often, the function is called with ( xorder = 1, yorder = 0, ksize = 3)
        ///  or ( xorder = 0, yorder = 1, ksize = 3) to calculate the first x- or y- image derivative. The first
        ///  case corresponds to a kernel of:
        ///  
        ///  \f[\vecthreethree{-1}{0}{1}{-2}{0}{2}{-1}{0}{1}\f]
        ///  
        ///  The second case corresponds to a kernel of:
        ///  
        ///  \f[\vecthreethree{-1}{-2}{-1}{0}{0}{0}{1}{2}{1}\f]
        /// </remarks>
        /// <param name="src">
        /// input image.
        /// </param>
        /// <param name="dst">
        /// output image of the same size and the same number of channels as src .
        /// </param>
        /// <param name="ddepth">
        /// output image depth, see @ref filter_depths "combinations"; in the case of
        ///      8-bit input images it will result in truncated derivatives.
        /// </param>
        /// <param name="dx">
        /// order of the derivative x.
        /// </param>
        /// <param name="dy">
        /// order of the derivative y.
        /// </param>
        /// <param name="ksize">
        /// size of the extended Sobel kernel; it must be 1, 3, 5, or 7.
        /// </param>
        /// <param name="scale">
        /// optional scale factor for the computed derivative values; by default, no scaling is
        ///  applied (see #getDerivKernels for details).
        /// </param>
        /// <param name="delta">
        /// optional delta value that is added to the results prior to storing them in dst.
        /// </param>
        /// <param name="borderType">
        /// pixel extrapolation method, see #BorderTypes. #BORDER_WRAP is not supported.
        ///  @sa  Scharr, Laplacian, sepFilter2D, filter2D, GaussianBlur, cartToPolar
        /// </param>
        public static void Sobel(Mat src, Mat dst, int ddepth, int dx, int dy, int ksize, double scale, double delta)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_Sobel_11(src._nativeObj, dst._nativeObj, ddepth, dx, dy, ksize, scale, delta);

        }

        /// <summary>
        ///  Calculates the first, second, third, or mixed image derivatives using an extended Sobel operator.
        /// </summary>
        /// <remarks>
        ///  In all cases except one, the \f$\texttt{ksize} \times \texttt{ksize}\f$ separable kernel is used to
        ///  calculate the derivative. When \f$\texttt{ksize = 1}\f$, the \f$3 \times 1\f$ or \f$1 \times 3\f$
        ///  kernel is used (that is, no Gaussian smoothing is done). `ksize = 1` can only be used for the first
        ///  or the second x- or y- derivatives.
        ///  
        ///  There is also the special value `ksize = #FILTER_SCHARR (-1)` that corresponds to the \f$3\times3\f$ Scharr
        ///  filter that may give more accurate results than the \f$3\times3\f$ Sobel. The Scharr aperture is
        ///  
        ///  \f[\vecthreethree{-3}{0}{3}{-10}{0}{10}{-3}{0}{3}\f]
        ///  
        ///  for the x-derivative, or transposed for the y-derivative.
        ///  
        ///  The function calculates an image derivative by convolving the image with the appropriate kernel:
        ///  
        ///  \f[\texttt{dst} =  \frac{\partial^{xorder+yorder} \texttt{src}}{\partial x^{xorder} \partial y^{yorder}}\f]
        ///  
        ///  The Sobel operators combine Gaussian smoothing and differentiation, so the result is more or less
        ///  resistant to the noise. Most often, the function is called with ( xorder = 1, yorder = 0, ksize = 3)
        ///  or ( xorder = 0, yorder = 1, ksize = 3) to calculate the first x- or y- image derivative. The first
        ///  case corresponds to a kernel of:
        ///  
        ///  \f[\vecthreethree{-1}{0}{1}{-2}{0}{2}{-1}{0}{1}\f]
        ///  
        ///  The second case corresponds to a kernel of:
        ///  
        ///  \f[\vecthreethree{-1}{-2}{-1}{0}{0}{0}{1}{2}{1}\f]
        /// </remarks>
        /// <param name="src">
        /// input image.
        /// </param>
        /// <param name="dst">
        /// output image of the same size and the same number of channels as src .
        /// </param>
        /// <param name="ddepth">
        /// output image depth, see @ref filter_depths "combinations"; in the case of
        ///      8-bit input images it will result in truncated derivatives.
        /// </param>
        /// <param name="dx">
        /// order of the derivative x.
        /// </param>
        /// <param name="dy">
        /// order of the derivative y.
        /// </param>
        /// <param name="ksize">
        /// size of the extended Sobel kernel; it must be 1, 3, 5, or 7.
        /// </param>
        /// <param name="scale">
        /// optional scale factor for the computed derivative values; by default, no scaling is
        ///  applied (see #getDerivKernels for details).
        /// </param>
        /// <param name="delta">
        /// optional delta value that is added to the results prior to storing them in dst.
        /// </param>
        /// <param name="borderType">
        /// pixel extrapolation method, see #BorderTypes. #BORDER_WRAP is not supported.
        ///  @sa  Scharr, Laplacian, sepFilter2D, filter2D, GaussianBlur, cartToPolar
        /// </param>
        public static void Sobel(Mat src, Mat dst, int ddepth, int dx, int dy, int ksize, double scale)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_Sobel_12(src._nativeObj, dst._nativeObj, ddepth, dx, dy, ksize, scale);

        }

        /// <summary>
        ///  Calculates the first, second, third, or mixed image derivatives using an extended Sobel operator.
        /// </summary>
        /// <remarks>
        ///  In all cases except one, the \f$\texttt{ksize} \times \texttt{ksize}\f$ separable kernel is used to
        ///  calculate the derivative. When \f$\texttt{ksize = 1}\f$, the \f$3 \times 1\f$ or \f$1 \times 3\f$
        ///  kernel is used (that is, no Gaussian smoothing is done). `ksize = 1` can only be used for the first
        ///  or the second x- or y- derivatives.
        ///  
        ///  There is also the special value `ksize = #FILTER_SCHARR (-1)` that corresponds to the \f$3\times3\f$ Scharr
        ///  filter that may give more accurate results than the \f$3\times3\f$ Sobel. The Scharr aperture is
        ///  
        ///  \f[\vecthreethree{-3}{0}{3}{-10}{0}{10}{-3}{0}{3}\f]
        ///  
        ///  for the x-derivative, or transposed for the y-derivative.
        ///  
        ///  The function calculates an image derivative by convolving the image with the appropriate kernel:
        ///  
        ///  \f[\texttt{dst} =  \frac{\partial^{xorder+yorder} \texttt{src}}{\partial x^{xorder} \partial y^{yorder}}\f]
        ///  
        ///  The Sobel operators combine Gaussian smoothing and differentiation, so the result is more or less
        ///  resistant to the noise. Most often, the function is called with ( xorder = 1, yorder = 0, ksize = 3)
        ///  or ( xorder = 0, yorder = 1, ksize = 3) to calculate the first x- or y- image derivative. The first
        ///  case corresponds to a kernel of:
        ///  
        ///  \f[\vecthreethree{-1}{0}{1}{-2}{0}{2}{-1}{0}{1}\f]
        ///  
        ///  The second case corresponds to a kernel of:
        ///  
        ///  \f[\vecthreethree{-1}{-2}{-1}{0}{0}{0}{1}{2}{1}\f]
        /// </remarks>
        /// <param name="src">
        /// input image.
        /// </param>
        /// <param name="dst">
        /// output image of the same size and the same number of channels as src .
        /// </param>
        /// <param name="ddepth">
        /// output image depth, see @ref filter_depths "combinations"; in the case of
        ///      8-bit input images it will result in truncated derivatives.
        /// </param>
        /// <param name="dx">
        /// order of the derivative x.
        /// </param>
        /// <param name="dy">
        /// order of the derivative y.
        /// </param>
        /// <param name="ksize">
        /// size of the extended Sobel kernel; it must be 1, 3, 5, or 7.
        /// </param>
        /// <param name="scale">
        /// optional scale factor for the computed derivative values; by default, no scaling is
        ///  applied (see #getDerivKernels for details).
        /// </param>
        /// <param name="delta">
        /// optional delta value that is added to the results prior to storing them in dst.
        /// </param>
        /// <param name="borderType">
        /// pixel extrapolation method, see #BorderTypes. #BORDER_WRAP is not supported.
        ///  @sa  Scharr, Laplacian, sepFilter2D, filter2D, GaussianBlur, cartToPolar
        /// </param>
        public static void Sobel(Mat src, Mat dst, int ddepth, int dx, int dy, int ksize)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_Sobel_13(src._nativeObj, dst._nativeObj, ddepth, dx, dy, ksize);

        }

        /// <summary>
        ///  Calculates the first, second, third, or mixed image derivatives using an extended Sobel operator.
        /// </summary>
        /// <remarks>
        ///  In all cases except one, the \f$\texttt{ksize} \times \texttt{ksize}\f$ separable kernel is used to
        ///  calculate the derivative. When \f$\texttt{ksize = 1}\f$, the \f$3 \times 1\f$ or \f$1 \times 3\f$
        ///  kernel is used (that is, no Gaussian smoothing is done). `ksize = 1` can only be used for the first
        ///  or the second x- or y- derivatives.
        ///  
        ///  There is also the special value `ksize = #FILTER_SCHARR (-1)` that corresponds to the \f$3\times3\f$ Scharr
        ///  filter that may give more accurate results than the \f$3\times3\f$ Sobel. The Scharr aperture is
        ///  
        ///  \f[\vecthreethree{-3}{0}{3}{-10}{0}{10}{-3}{0}{3}\f]
        ///  
        ///  for the x-derivative, or transposed for the y-derivative.
        ///  
        ///  The function calculates an image derivative by convolving the image with the appropriate kernel:
        ///  
        ///  \f[\texttt{dst} =  \frac{\partial^{xorder+yorder} \texttt{src}}{\partial x^{xorder} \partial y^{yorder}}\f]
        ///  
        ///  The Sobel operators combine Gaussian smoothing and differentiation, so the result is more or less
        ///  resistant to the noise. Most often, the function is called with ( xorder = 1, yorder = 0, ksize = 3)
        ///  or ( xorder = 0, yorder = 1, ksize = 3) to calculate the first x- or y- image derivative. The first
        ///  case corresponds to a kernel of:
        ///  
        ///  \f[\vecthreethree{-1}{0}{1}{-2}{0}{2}{-1}{0}{1}\f]
        ///  
        ///  The second case corresponds to a kernel of:
        ///  
        ///  \f[\vecthreethree{-1}{-2}{-1}{0}{0}{0}{1}{2}{1}\f]
        /// </remarks>
        /// <param name="src">
        /// input image.
        /// </param>
        /// <param name="dst">
        /// output image of the same size and the same number of channels as src .
        /// </param>
        /// <param name="ddepth">
        /// output image depth, see @ref filter_depths "combinations"; in the case of
        ///      8-bit input images it will result in truncated derivatives.
        /// </param>
        /// <param name="dx">
        /// order of the derivative x.
        /// </param>
        /// <param name="dy">
        /// order of the derivative y.
        /// </param>
        /// <param name="ksize">
        /// size of the extended Sobel kernel; it must be 1, 3, 5, or 7.
        /// </param>
        /// <param name="scale">
        /// optional scale factor for the computed derivative values; by default, no scaling is
        ///  applied (see #getDerivKernels for details).
        /// </param>
        /// <param name="delta">
        /// optional delta value that is added to the results prior to storing them in dst.
        /// </param>
        /// <param name="borderType">
        /// pixel extrapolation method, see #BorderTypes. #BORDER_WRAP is not supported.
        ///  @sa  Scharr, Laplacian, sepFilter2D, filter2D, GaussianBlur, cartToPolar
        /// </param>
        public static void Sobel(Mat src, Mat dst, int ddepth, int dx, int dy)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_Sobel_14(src._nativeObj, dst._nativeObj, ddepth, dx, dy);

        }

        //
        // C++:  void cv::spatialGradient(Mat src, Mat& dx, Mat& dy, int ksize = 3, int borderType = BORDER_DEFAULT)
        //

        /// <summary>
        ///  Calculates the first order image derivative in both x and y using a Sobel operator
        /// </summary>
        /// <remarks>
        ///  Equivalent to calling:
        /// </remarks>
        /// <code language="c++">
        ///  Sobel( src, dx, CV_16SC1, 1, 0, 3 );
        ///  Sobel( src, dy, CV_16SC1, 0, 1, 3 );
        /// </code>
        /// <param name="src">
        /// input image.
        /// </param>
        /// <param name="dx">
        /// output image with first-order derivative in x.
        /// </param>
        /// <param name="dy">
        /// output image with first-order derivative in y.
        /// </param>
        /// <param name="ksize">
        /// size of Sobel kernel. It must be 3.
        /// </param>
        /// <param name="borderType">
        /// pixel extrapolation method, see #BorderTypes.
        ///                    Only #BORDER_DEFAULT=#BORDER_REFLECT_101 and #BORDER_REPLICATE are supported.
        /// </param>
        /// <remarks>
        ///  @sa Sobel
        /// </remarks>
        public static void spatialGradient(Mat src, Mat dx, Mat dy, int ksize, int borderType)
        {
            src?.ThrowIfDisposed();
            dx?.ThrowIfDisposed();
            dy?.ThrowIfDisposed();

            imgproc_Imgproc_spatialGradient_10(src._nativeObj, dx._nativeObj, dy._nativeObj, ksize, borderType);

        }

        /// <summary>
        ///  Calculates the first order image derivative in both x and y using a Sobel operator
        /// </summary>
        /// <remarks>
        ///  Equivalent to calling:
        /// </remarks>
        /// <code language="c++">
        ///  Sobel( src, dx, CV_16SC1, 1, 0, 3 );
        ///  Sobel( src, dy, CV_16SC1, 0, 1, 3 );
        /// </code>
        /// <param name="src">
        /// input image.
        /// </param>
        /// <param name="dx">
        /// output image with first-order derivative in x.
        /// </param>
        /// <param name="dy">
        /// output image with first-order derivative in y.
        /// </param>
        /// <param name="ksize">
        /// size of Sobel kernel. It must be 3.
        /// </param>
        /// <param name="borderType">
        /// pixel extrapolation method, see #BorderTypes.
        ///                    Only #BORDER_DEFAULT=#BORDER_REFLECT_101 and #BORDER_REPLICATE are supported.
        /// </param>
        /// <remarks>
        ///  @sa Sobel
        /// </remarks>
        public static void spatialGradient(Mat src, Mat dx, Mat dy, int ksize)
        {
            src?.ThrowIfDisposed();
            dx?.ThrowIfDisposed();
            dy?.ThrowIfDisposed();

            imgproc_Imgproc_spatialGradient_11(src._nativeObj, dx._nativeObj, dy._nativeObj, ksize);

        }

        /// <summary>
        ///  Calculates the first order image derivative in both x and y using a Sobel operator
        /// </summary>
        /// <remarks>
        ///  Equivalent to calling:
        /// </remarks>
        /// <code language="c++">
        ///  Sobel( src, dx, CV_16SC1, 1, 0, 3 );
        ///  Sobel( src, dy, CV_16SC1, 0, 1, 3 );
        /// </code>
        /// <param name="src">
        /// input image.
        /// </param>
        /// <param name="dx">
        /// output image with first-order derivative in x.
        /// </param>
        /// <param name="dy">
        /// output image with first-order derivative in y.
        /// </param>
        /// <param name="ksize">
        /// size of Sobel kernel. It must be 3.
        /// </param>
        /// <param name="borderType">
        /// pixel extrapolation method, see #BorderTypes.
        ///                    Only #BORDER_DEFAULT=#BORDER_REFLECT_101 and #BORDER_REPLICATE are supported.
        /// </param>
        /// <remarks>
        ///  @sa Sobel
        /// </remarks>
        public static void spatialGradient(Mat src, Mat dx, Mat dy)
        {
            src?.ThrowIfDisposed();
            dx?.ThrowIfDisposed();
            dy?.ThrowIfDisposed();

            imgproc_Imgproc_spatialGradient_12(src._nativeObj, dx._nativeObj, dy._nativeObj);

        }

        //
        // C++:  void cv::Scharr(Mat src, Mat& dst, int ddepth, int dx, int dy, double scale = 1, double delta = 0, int borderType = BORDER_DEFAULT)
        //

        /// <summary>
        ///  Calculates the first x- or y- image derivative using Scharr operator.
        /// </summary>
        /// <remarks>
        ///  The function computes the first x- or y- spatial image derivative using the Scharr operator. The
        ///  call
        ///  
        ///  \f[\texttt{Scharr(src, dst, ddepth, dx, dy, scale, delta, borderType)}\f]
        ///  
        ///  is equivalent to
        ///  
        ///  \f[\texttt{Sobel(src, dst, ddepth, dx, dy, FILTER_SCHARR, scale, delta, borderType)} .\f]
        /// </remarks>
        /// <param name="src">
        /// input image.
        /// </param>
        /// <param name="dst">
        /// output image of the same size and the same number of channels as src.
        /// </param>
        /// <param name="ddepth">
        /// output image depth, see @ref filter_depths "combinations"
        /// </param>
        /// <param name="dx">
        /// order of the derivative x.
        /// </param>
        /// <param name="dy">
        /// order of the derivative y.
        /// </param>
        /// <param name="scale">
        /// optional scale factor for the computed derivative values; by default, no scaling is
        ///  applied (see #getDerivKernels for details).
        /// </param>
        /// <param name="delta">
        /// optional delta value that is added to the results prior to storing them in dst.
        /// </param>
        /// <param name="borderType">
        /// pixel extrapolation method, see #BorderTypes. #BORDER_WRAP is not supported.
        ///  @sa  cartToPolar
        /// </param>
        public static void Scharr(Mat src, Mat dst, int ddepth, int dx, int dy, double scale, double delta, int borderType)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_Scharr_10(src._nativeObj, dst._nativeObj, ddepth, dx, dy, scale, delta, borderType);

        }

        /// <summary>
        ///  Calculates the first x- or y- image derivative using Scharr operator.
        /// </summary>
        /// <remarks>
        ///  The function computes the first x- or y- spatial image derivative using the Scharr operator. The
        ///  call
        ///  
        ///  \f[\texttt{Scharr(src, dst, ddepth, dx, dy, scale, delta, borderType)}\f]
        ///  
        ///  is equivalent to
        ///  
        ///  \f[\texttt{Sobel(src, dst, ddepth, dx, dy, FILTER_SCHARR, scale, delta, borderType)} .\f]
        /// </remarks>
        /// <param name="src">
        /// input image.
        /// </param>
        /// <param name="dst">
        /// output image of the same size and the same number of channels as src.
        /// </param>
        /// <param name="ddepth">
        /// output image depth, see @ref filter_depths "combinations"
        /// </param>
        /// <param name="dx">
        /// order of the derivative x.
        /// </param>
        /// <param name="dy">
        /// order of the derivative y.
        /// </param>
        /// <param name="scale">
        /// optional scale factor for the computed derivative values; by default, no scaling is
        ///  applied (see #getDerivKernels for details).
        /// </param>
        /// <param name="delta">
        /// optional delta value that is added to the results prior to storing them in dst.
        /// </param>
        /// <param name="borderType">
        /// pixel extrapolation method, see #BorderTypes. #BORDER_WRAP is not supported.
        ///  @sa  cartToPolar
        /// </param>
        public static void Scharr(Mat src, Mat dst, int ddepth, int dx, int dy, double scale, double delta)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_Scharr_11(src._nativeObj, dst._nativeObj, ddepth, dx, dy, scale, delta);

        }

        /// <summary>
        ///  Calculates the first x- or y- image derivative using Scharr operator.
        /// </summary>
        /// <remarks>
        ///  The function computes the first x- or y- spatial image derivative using the Scharr operator. The
        ///  call
        ///  
        ///  \f[\texttt{Scharr(src, dst, ddepth, dx, dy, scale, delta, borderType)}\f]
        ///  
        ///  is equivalent to
        ///  
        ///  \f[\texttt{Sobel(src, dst, ddepth, dx, dy, FILTER_SCHARR, scale, delta, borderType)} .\f]
        /// </remarks>
        /// <param name="src">
        /// input image.
        /// </param>
        /// <param name="dst">
        /// output image of the same size and the same number of channels as src.
        /// </param>
        /// <param name="ddepth">
        /// output image depth, see @ref filter_depths "combinations"
        /// </param>
        /// <param name="dx">
        /// order of the derivative x.
        /// </param>
        /// <param name="dy">
        /// order of the derivative y.
        /// </param>
        /// <param name="scale">
        /// optional scale factor for the computed derivative values; by default, no scaling is
        ///  applied (see #getDerivKernels for details).
        /// </param>
        /// <param name="delta">
        /// optional delta value that is added to the results prior to storing them in dst.
        /// </param>
        /// <param name="borderType">
        /// pixel extrapolation method, see #BorderTypes. #BORDER_WRAP is not supported.
        ///  @sa  cartToPolar
        /// </param>
        public static void Scharr(Mat src, Mat dst, int ddepth, int dx, int dy, double scale)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_Scharr_12(src._nativeObj, dst._nativeObj, ddepth, dx, dy, scale);

        }

        /// <summary>
        ///  Calculates the first x- or y- image derivative using Scharr operator.
        /// </summary>
        /// <remarks>
        ///  The function computes the first x- or y- spatial image derivative using the Scharr operator. The
        ///  call
        ///  
        ///  \f[\texttt{Scharr(src, dst, ddepth, dx, dy, scale, delta, borderType)}\f]
        ///  
        ///  is equivalent to
        ///  
        ///  \f[\texttt{Sobel(src, dst, ddepth, dx, dy, FILTER_SCHARR, scale, delta, borderType)} .\f]
        /// </remarks>
        /// <param name="src">
        /// input image.
        /// </param>
        /// <param name="dst">
        /// output image of the same size and the same number of channels as src.
        /// </param>
        /// <param name="ddepth">
        /// output image depth, see @ref filter_depths "combinations"
        /// </param>
        /// <param name="dx">
        /// order of the derivative x.
        /// </param>
        /// <param name="dy">
        /// order of the derivative y.
        /// </param>
        /// <param name="scale">
        /// optional scale factor for the computed derivative values; by default, no scaling is
        ///  applied (see #getDerivKernels for details).
        /// </param>
        /// <param name="delta">
        /// optional delta value that is added to the results prior to storing them in dst.
        /// </param>
        /// <param name="borderType">
        /// pixel extrapolation method, see #BorderTypes. #BORDER_WRAP is not supported.
        ///  @sa  cartToPolar
        /// </param>
        public static void Scharr(Mat src, Mat dst, int ddepth, int dx, int dy)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_Scharr_13(src._nativeObj, dst._nativeObj, ddepth, dx, dy);

        }

        //
        // C++:  void cv::Laplacian(Mat src, Mat& dst, int ddepth, int ksize = 1, double scale = 1, double delta = 0, int borderType = BORDER_DEFAULT)
        //

        /// <summary>
        ///  Calculates the Laplacian of an image.
        /// </summary>
        /// <remarks>
        ///  The function calculates the Laplacian of the source image by adding up the second x and y
        ///  derivatives calculated using the Sobel operator:
        ///  
        ///  \f[\texttt{dst} =  \Delta \texttt{src} =  \frac{\partial^2 \texttt{src}}{\partial x^2} +  \frac{\partial^2 \texttt{src}}{\partial y^2}\f]
        ///  
        ///  This is done when `ksize > 1`. When `ksize == 1`, the Laplacian is computed by filtering the image
        ///  with the following \f$3 \times 3\f$ aperture:
        ///  
        ///  \f[\vecthreethree {0}{1}{0}{1}{-4}{1}{0}{1}{0}\f]
        /// </remarks>
        /// <param name="src">
        /// Source image.
        /// </param>
        /// <param name="dst">
        /// Destination image of the same size and the same number of channels as src .
        /// </param>
        /// <param name="ddepth">
        /// Desired depth of the destination image, see @ref filter_depths "combinations".
        /// </param>
        /// <param name="ksize">
        /// Aperture size used to compute the second-derivative filters. See #getDerivKernels for
        ///  details. The size must be positive and odd.
        /// </param>
        /// <param name="scale">
        /// Optional scale factor for the computed Laplacian values. By default, no scaling is
        ///  applied. See #getDerivKernels for details.
        /// </param>
        /// <param name="delta">
        /// Optional delta value that is added to the results prior to storing them in dst .
        /// </param>
        /// <param name="borderType">
        /// Pixel extrapolation method, see #BorderTypes. #BORDER_WRAP is not supported.
        ///  @sa  Sobel, Scharr
        /// </param>
        public static void Laplacian(Mat src, Mat dst, int ddepth, int ksize, double scale, double delta, int borderType)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_Laplacian_10(src._nativeObj, dst._nativeObj, ddepth, ksize, scale, delta, borderType);

        }

        /// <summary>
        ///  Calculates the Laplacian of an image.
        /// </summary>
        /// <remarks>
        ///  The function calculates the Laplacian of the source image by adding up the second x and y
        ///  derivatives calculated using the Sobel operator:
        ///  
        ///  \f[\texttt{dst} =  \Delta \texttt{src} =  \frac{\partial^2 \texttt{src}}{\partial x^2} +  \frac{\partial^2 \texttt{src}}{\partial y^2}\f]
        ///  
        ///  This is done when `ksize > 1`. When `ksize == 1`, the Laplacian is computed by filtering the image
        ///  with the following \f$3 \times 3\f$ aperture:
        ///  
        ///  \f[\vecthreethree {0}{1}{0}{1}{-4}{1}{0}{1}{0}\f]
        /// </remarks>
        /// <param name="src">
        /// Source image.
        /// </param>
        /// <param name="dst">
        /// Destination image of the same size and the same number of channels as src .
        /// </param>
        /// <param name="ddepth">
        /// Desired depth of the destination image, see @ref filter_depths "combinations".
        /// </param>
        /// <param name="ksize">
        /// Aperture size used to compute the second-derivative filters. See #getDerivKernels for
        ///  details. The size must be positive and odd.
        /// </param>
        /// <param name="scale">
        /// Optional scale factor for the computed Laplacian values. By default, no scaling is
        ///  applied. See #getDerivKernels for details.
        /// </param>
        /// <param name="delta">
        /// Optional delta value that is added to the results prior to storing them in dst .
        /// </param>
        /// <param name="borderType">
        /// Pixel extrapolation method, see #BorderTypes. #BORDER_WRAP is not supported.
        ///  @sa  Sobel, Scharr
        /// </param>
        public static void Laplacian(Mat src, Mat dst, int ddepth, int ksize, double scale, double delta)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_Laplacian_11(src._nativeObj, dst._nativeObj, ddepth, ksize, scale, delta);

        }

        /// <summary>
        ///  Calculates the Laplacian of an image.
        /// </summary>
        /// <remarks>
        ///  The function calculates the Laplacian of the source image by adding up the second x and y
        ///  derivatives calculated using the Sobel operator:
        ///  
        ///  \f[\texttt{dst} =  \Delta \texttt{src} =  \frac{\partial^2 \texttt{src}}{\partial x^2} +  \frac{\partial^2 \texttt{src}}{\partial y^2}\f]
        ///  
        ///  This is done when `ksize > 1`. When `ksize == 1`, the Laplacian is computed by filtering the image
        ///  with the following \f$3 \times 3\f$ aperture:
        ///  
        ///  \f[\vecthreethree {0}{1}{0}{1}{-4}{1}{0}{1}{0}\f]
        /// </remarks>
        /// <param name="src">
        /// Source image.
        /// </param>
        /// <param name="dst">
        /// Destination image of the same size and the same number of channels as src .
        /// </param>
        /// <param name="ddepth">
        /// Desired depth of the destination image, see @ref filter_depths "combinations".
        /// </param>
        /// <param name="ksize">
        /// Aperture size used to compute the second-derivative filters. See #getDerivKernels for
        ///  details. The size must be positive and odd.
        /// </param>
        /// <param name="scale">
        /// Optional scale factor for the computed Laplacian values. By default, no scaling is
        ///  applied. See #getDerivKernels for details.
        /// </param>
        /// <param name="delta">
        /// Optional delta value that is added to the results prior to storing them in dst .
        /// </param>
        /// <param name="borderType">
        /// Pixel extrapolation method, see #BorderTypes. #BORDER_WRAP is not supported.
        ///  @sa  Sobel, Scharr
        /// </param>
        public static void Laplacian(Mat src, Mat dst, int ddepth, int ksize, double scale)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_Laplacian_12(src._nativeObj, dst._nativeObj, ddepth, ksize, scale);

        }

        /// <summary>
        ///  Calculates the Laplacian of an image.
        /// </summary>
        /// <remarks>
        ///  The function calculates the Laplacian of the source image by adding up the second x and y
        ///  derivatives calculated using the Sobel operator:
        ///  
        ///  \f[\texttt{dst} =  \Delta \texttt{src} =  \frac{\partial^2 \texttt{src}}{\partial x^2} +  \frac{\partial^2 \texttt{src}}{\partial y^2}\f]
        ///  
        ///  This is done when `ksize > 1`. When `ksize == 1`, the Laplacian is computed by filtering the image
        ///  with the following \f$3 \times 3\f$ aperture:
        ///  
        ///  \f[\vecthreethree {0}{1}{0}{1}{-4}{1}{0}{1}{0}\f]
        /// </remarks>
        /// <param name="src">
        /// Source image.
        /// </param>
        /// <param name="dst">
        /// Destination image of the same size and the same number of channels as src .
        /// </param>
        /// <param name="ddepth">
        /// Desired depth of the destination image, see @ref filter_depths "combinations".
        /// </param>
        /// <param name="ksize">
        /// Aperture size used to compute the second-derivative filters. See #getDerivKernels for
        ///  details. The size must be positive and odd.
        /// </param>
        /// <param name="scale">
        /// Optional scale factor for the computed Laplacian values. By default, no scaling is
        ///  applied. See #getDerivKernels for details.
        /// </param>
        /// <param name="delta">
        /// Optional delta value that is added to the results prior to storing them in dst .
        /// </param>
        /// <param name="borderType">
        /// Pixel extrapolation method, see #BorderTypes. #BORDER_WRAP is not supported.
        ///  @sa  Sobel, Scharr
        /// </param>
        public static void Laplacian(Mat src, Mat dst, int ddepth, int ksize)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_Laplacian_13(src._nativeObj, dst._nativeObj, ddepth, ksize);

        }

        /// <summary>
        ///  Calculates the Laplacian of an image.
        /// </summary>
        /// <remarks>
        ///  The function calculates the Laplacian of the source image by adding up the second x and y
        ///  derivatives calculated using the Sobel operator:
        ///  
        ///  \f[\texttt{dst} =  \Delta \texttt{src} =  \frac{\partial^2 \texttt{src}}{\partial x^2} +  \frac{\partial^2 \texttt{src}}{\partial y^2}\f]
        ///  
        ///  This is done when `ksize > 1`. When `ksize == 1`, the Laplacian is computed by filtering the image
        ///  with the following \f$3 \times 3\f$ aperture:
        ///  
        ///  \f[\vecthreethree {0}{1}{0}{1}{-4}{1}{0}{1}{0}\f]
        /// </remarks>
        /// <param name="src">
        /// Source image.
        /// </param>
        /// <param name="dst">
        /// Destination image of the same size and the same number of channels as src .
        /// </param>
        /// <param name="ddepth">
        /// Desired depth of the destination image, see @ref filter_depths "combinations".
        /// </param>
        /// <param name="ksize">
        /// Aperture size used to compute the second-derivative filters. See #getDerivKernels for
        ///  details. The size must be positive and odd.
        /// </param>
        /// <param name="scale">
        /// Optional scale factor for the computed Laplacian values. By default, no scaling is
        ///  applied. See #getDerivKernels for details.
        /// </param>
        /// <param name="delta">
        /// Optional delta value that is added to the results prior to storing them in dst .
        /// </param>
        /// <param name="borderType">
        /// Pixel extrapolation method, see #BorderTypes. #BORDER_WRAP is not supported.
        ///  @sa  Sobel, Scharr
        /// </param>
        public static void Laplacian(Mat src, Mat dst, int ddepth)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_Laplacian_14(src._nativeObj, dst._nativeObj, ddepth);

        }

        //
        // C++:  void cv::Canny(Mat image, Mat& edges, double threshold1, double threshold2, int apertureSize = 3, bool L2gradient = false)
        //

        /// <summary>
        ///  Finds edges in an image using the Canny algorithm @cite Canny86 .
        /// </summary>
        /// <remarks>
        ///  The function finds edges in the input image and marks them in the output map edges using the
        ///  Canny algorithm. The smallest value between threshold1 and threshold2 is used for edge linking. The
        ///  largest value is used to find initial segments of strong edges. See
        ///  &lt;https://en.wikipedia.org/wiki/Canny_edge_detector&gt;
        /// </remarks>
        /// <param name="image">
        /// 8-bit input image.
        /// </param>
        /// <param name="edges">
        /// output edge map; single channels 8-bit image, which has the same size as image .
        /// </param>
        /// <param name="threshold1">
        /// first threshold for the hysteresis procedure.
        /// </param>
        /// <param name="threshold2">
        /// second threshold for the hysteresis procedure.
        /// </param>
        /// <param name="apertureSize">
        /// aperture size for the Sobel operator.
        /// </param>
        /// <param name="L2gradient">
        /// a flag, indicating whether a more accurate \f$L_2\f$ norm
        ///  \f$=\sqrt{(dI/dx)^2 + (dI/dy)^2}\f$ should be used to calculate the image gradient magnitude (
        ///  L2gradient=true ), or whether the default \f$L_1\f$ norm \f$=|dI/dx|+|dI/dy|\f$ is enough (
        ///  L2gradient=false ).
        ///  For efficiency, when L2gradient=true the implementation compares the squared
        ///  gradient magnitude \f$(dI/dx)^2 + (dI/dy)^2\f$ against the squared thresholds
        ///  instead of computing the square root; the resulting edge map is the same as if
        ///  the \f$L_2\f$ norm were computed directly.
        /// </param>
        public static void Canny(Mat image, Mat edges, double threshold1, double threshold2, int apertureSize, bool L2gradient)
        {
            image?.ThrowIfDisposed();
            edges?.ThrowIfDisposed();

            imgproc_Imgproc_Canny_10(image._nativeObj, edges._nativeObj, threshold1, threshold2, apertureSize, L2gradient);

        }

        /// <summary>
        ///  Finds edges in an image using the Canny algorithm @cite Canny86 .
        /// </summary>
        /// <remarks>
        ///  The function finds edges in the input image and marks them in the output map edges using the
        ///  Canny algorithm. The smallest value between threshold1 and threshold2 is used for edge linking. The
        ///  largest value is used to find initial segments of strong edges. See
        ///  &lt;https://en.wikipedia.org/wiki/Canny_edge_detector&gt;
        /// </remarks>
        /// <param name="image">
        /// 8-bit input image.
        /// </param>
        /// <param name="edges">
        /// output edge map; single channels 8-bit image, which has the same size as image .
        /// </param>
        /// <param name="threshold1">
        /// first threshold for the hysteresis procedure.
        /// </param>
        /// <param name="threshold2">
        /// second threshold for the hysteresis procedure.
        /// </param>
        /// <param name="apertureSize">
        /// aperture size for the Sobel operator.
        /// </param>
        /// <param name="L2gradient">
        /// a flag, indicating whether a more accurate \f$L_2\f$ norm
        ///  \f$=\sqrt{(dI/dx)^2 + (dI/dy)^2}\f$ should be used to calculate the image gradient magnitude (
        ///  L2gradient=true ), or whether the default \f$L_1\f$ norm \f$=|dI/dx|+|dI/dy|\f$ is enough (
        ///  L2gradient=false ).
        ///  For efficiency, when L2gradient=true the implementation compares the squared
        ///  gradient magnitude \f$(dI/dx)^2 + (dI/dy)^2\f$ against the squared thresholds
        ///  instead of computing the square root; the resulting edge map is the same as if
        ///  the \f$L_2\f$ norm were computed directly.
        /// </param>
        public static void Canny(Mat image, Mat edges, double threshold1, double threshold2, int apertureSize)
        {
            image?.ThrowIfDisposed();
            edges?.ThrowIfDisposed();

            imgproc_Imgproc_Canny_11(image._nativeObj, edges._nativeObj, threshold1, threshold2, apertureSize);

        }

        /// <summary>
        ///  Finds edges in an image using the Canny algorithm @cite Canny86 .
        /// </summary>
        /// <remarks>
        ///  The function finds edges in the input image and marks them in the output map edges using the
        ///  Canny algorithm. The smallest value between threshold1 and threshold2 is used for edge linking. The
        ///  largest value is used to find initial segments of strong edges. See
        ///  &lt;https://en.wikipedia.org/wiki/Canny_edge_detector&gt;
        /// </remarks>
        /// <param name="image">
        /// 8-bit input image.
        /// </param>
        /// <param name="edges">
        /// output edge map; single channels 8-bit image, which has the same size as image .
        /// </param>
        /// <param name="threshold1">
        /// first threshold for the hysteresis procedure.
        /// </param>
        /// <param name="threshold2">
        /// second threshold for the hysteresis procedure.
        /// </param>
        /// <param name="apertureSize">
        /// aperture size for the Sobel operator.
        /// </param>
        /// <param name="L2gradient">
        /// a flag, indicating whether a more accurate \f$L_2\f$ norm
        ///  \f$=\sqrt{(dI/dx)^2 + (dI/dy)^2}\f$ should be used to calculate the image gradient magnitude (
        ///  L2gradient=true ), or whether the default \f$L_1\f$ norm \f$=|dI/dx|+|dI/dy|\f$ is enough (
        ///  L2gradient=false ).
        ///  For efficiency, when L2gradient=true the implementation compares the squared
        ///  gradient magnitude \f$(dI/dx)^2 + (dI/dy)^2\f$ against the squared thresholds
        ///  instead of computing the square root; the resulting edge map is the same as if
        ///  the \f$L_2\f$ norm were computed directly.
        /// </param>
        public static void Canny(Mat image, Mat edges, double threshold1, double threshold2)
        {
            image?.ThrowIfDisposed();
            edges?.ThrowIfDisposed();

            imgproc_Imgproc_Canny_12(image._nativeObj, edges._nativeObj, threshold1, threshold2);

        }

        //
        // C++:  void cv::Canny(Mat dx, Mat dy, Mat& edges, double threshold1, double threshold2, bool L2gradient = false)
        //

        /// <remarks>
        ///  \overload
        ///  
        ///  Finds edges in an image using the Canny algorithm with custom image gradient.
        /// </remarks>
        /// <param name="dx">
        /// 16-bit x derivative of input image (CV_16SC1 or CV_16SC3).
        /// </param>
        /// <param name="dy">
        /// 16-bit y derivative of input image (same type as dx).
        /// </param>
        /// <param name="edges">
        /// output edge map; single channels 8-bit image, which has the same size as image .
        /// </param>
        /// <param name="threshold1">
        /// first threshold for the hysteresis procedure.
        /// </param>
        /// <param name="threshold2">
        /// second threshold for the hysteresis procedure.
        /// </param>
        /// <param name="L2gradient">
        /// a flag, indicating whether a more accurate \f$L_2\f$ norm
        ///  \f$=\sqrt{(dI/dx)^2 + (dI/dy)^2}\f$ should be used to calculate the image gradient magnitude (
        ///  L2gradient=true ), or whether the default \f$L_1\f$ norm \f$=|dI/dx|+|dI/dy|\f$ is enough (
        ///  L2gradient=false ).
        ///  For efficiency, when L2gradient=true the implementation compares the squared
        ///  gradient magnitude \f$(dI/dx)^2 + (dI/dy)^2\f$ against the squared thresholds
        ///  instead of computing the square root; the resulting edge map is the same as if
        ///  the \f$L_2\f$ norm were computed directly.
        /// </param>
        public static void Canny(Mat dx, Mat dy, Mat edges, double threshold1, double threshold2, bool L2gradient)
        {
            dx?.ThrowIfDisposed();
            dy?.ThrowIfDisposed();
            edges?.ThrowIfDisposed();

            imgproc_Imgproc_Canny_13(dx._nativeObj, dy._nativeObj, edges._nativeObj, threshold1, threshold2, L2gradient);

        }

        /// <remarks>
        ///  \overload
        ///  
        ///  Finds edges in an image using the Canny algorithm with custom image gradient.
        /// </remarks>
        /// <param name="dx">
        /// 16-bit x derivative of input image (CV_16SC1 or CV_16SC3).
        /// </param>
        /// <param name="dy">
        /// 16-bit y derivative of input image (same type as dx).
        /// </param>
        /// <param name="edges">
        /// output edge map; single channels 8-bit image, which has the same size as image .
        /// </param>
        /// <param name="threshold1">
        /// first threshold for the hysteresis procedure.
        /// </param>
        /// <param name="threshold2">
        /// second threshold for the hysteresis procedure.
        /// </param>
        /// <param name="L2gradient">
        /// a flag, indicating whether a more accurate \f$L_2\f$ norm
        ///  \f$=\sqrt{(dI/dx)^2 + (dI/dy)^2}\f$ should be used to calculate the image gradient magnitude (
        ///  L2gradient=true ), or whether the default \f$L_1\f$ norm \f$=|dI/dx|+|dI/dy|\f$ is enough (
        ///  L2gradient=false ).
        ///  For efficiency, when L2gradient=true the implementation compares the squared
        ///  gradient magnitude \f$(dI/dx)^2 + (dI/dy)^2\f$ against the squared thresholds
        ///  instead of computing the square root; the resulting edge map is the same as if
        ///  the \f$L_2\f$ norm were computed directly.
        /// </param>
        public static void Canny(Mat dx, Mat dy, Mat edges, double threshold1, double threshold2)
        {
            dx?.ThrowIfDisposed();
            dy?.ThrowIfDisposed();
            edges?.ThrowIfDisposed();

            imgproc_Imgproc_Canny_14(dx._nativeObj, dy._nativeObj, edges._nativeObj, threshold1, threshold2);

        }

        //
        // C++:  void cv::cornerMinEigenVal(Mat src, Mat& dst, int blockSize, int ksize = 3, int borderType = BORDER_DEFAULT)
        //

        /// <summary>
        ///  Calculates the minimal eigenvalue of gradient matrices for corner detection.
        /// </summary>
        /// <remarks>
        ///  The function is similar to cornerEigenValsAndVecs but it calculates and stores only the minimal
        ///  eigenvalue of the covariance matrix of derivatives, that is, \f$\min(\lambda_1, \lambda_2)\f$ in terms
        ///  of the formulae in the cornerEigenValsAndVecs description.
        /// </remarks>
        /// <param name="src">
        /// Input single-channel 8-bit or floating-point image.
        /// </param>
        /// <param name="dst">
        /// Image to store the minimal eigenvalues. It has the type CV_32FC1 and the same size as
        ///  src .
        /// </param>
        /// <param name="blockSize">
        /// Neighborhood size (see the details on #cornerEigenValsAndVecs ).
        /// </param>
        /// <param name="ksize">
        /// Aperture parameter for the Sobel operator.
        /// </param>
        /// <param name="borderType">
        /// Pixel extrapolation method. See #BorderTypes. #BORDER_WRAP is not supported.
        /// </param>
        public static void cornerMinEigenVal(Mat src, Mat dst, int blockSize, int ksize, int borderType)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_cornerMinEigenVal_10(src._nativeObj, dst._nativeObj, blockSize, ksize, borderType);

        }

        /// <summary>
        ///  Calculates the minimal eigenvalue of gradient matrices for corner detection.
        /// </summary>
        /// <remarks>
        ///  The function is similar to cornerEigenValsAndVecs but it calculates and stores only the minimal
        ///  eigenvalue of the covariance matrix of derivatives, that is, \f$\min(\lambda_1, \lambda_2)\f$ in terms
        ///  of the formulae in the cornerEigenValsAndVecs description.
        /// </remarks>
        /// <param name="src">
        /// Input single-channel 8-bit or floating-point image.
        /// </param>
        /// <param name="dst">
        /// Image to store the minimal eigenvalues. It has the type CV_32FC1 and the same size as
        ///  src .
        /// </param>
        /// <param name="blockSize">
        /// Neighborhood size (see the details on #cornerEigenValsAndVecs ).
        /// </param>
        /// <param name="ksize">
        /// Aperture parameter for the Sobel operator.
        /// </param>
        /// <param name="borderType">
        /// Pixel extrapolation method. See #BorderTypes. #BORDER_WRAP is not supported.
        /// </param>
        public static void cornerMinEigenVal(Mat src, Mat dst, int blockSize, int ksize)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_cornerMinEigenVal_11(src._nativeObj, dst._nativeObj, blockSize, ksize);

        }

        /// <summary>
        ///  Calculates the minimal eigenvalue of gradient matrices for corner detection.
        /// </summary>
        /// <remarks>
        ///  The function is similar to cornerEigenValsAndVecs but it calculates and stores only the minimal
        ///  eigenvalue of the covariance matrix of derivatives, that is, \f$\min(\lambda_1, \lambda_2)\f$ in terms
        ///  of the formulae in the cornerEigenValsAndVecs description.
        /// </remarks>
        /// <param name="src">
        /// Input single-channel 8-bit or floating-point image.
        /// </param>
        /// <param name="dst">
        /// Image to store the minimal eigenvalues. It has the type CV_32FC1 and the same size as
        ///  src .
        /// </param>
        /// <param name="blockSize">
        /// Neighborhood size (see the details on #cornerEigenValsAndVecs ).
        /// </param>
        /// <param name="ksize">
        /// Aperture parameter for the Sobel operator.
        /// </param>
        /// <param name="borderType">
        /// Pixel extrapolation method. See #BorderTypes. #BORDER_WRAP is not supported.
        /// </param>
        public static void cornerMinEigenVal(Mat src, Mat dst, int blockSize)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_cornerMinEigenVal_12(src._nativeObj, dst._nativeObj, blockSize);

        }

        //
        // C++:  void cv::cornerHarris(Mat src, Mat& dst, int blockSize, int ksize, double k, int borderType = BORDER_DEFAULT)
        //

        /// <summary>
        ///  Harris corner detector.
        /// </summary>
        /// <remarks>
        ///  The function runs the Harris corner detector on the image. Similarly to cornerMinEigenVal and
        ///  cornerEigenValsAndVecs , for each pixel \f$(x, y)\f$ it calculates a \f$2\times2\f$ gradient covariance
        ///  matrix \f$M^{(x,y)}\f$ over a \f$\texttt{blockSize} \times \texttt{blockSize}\f$ neighborhood. Then, it
        ///  computes the following characteristic:
        ///  
        ///  \f[\texttt{dst} (x,y) =  \mathrm{det} M^{(x,y)} - k  \cdot \left ( \mathrm{tr} M^{(x,y)} \right )^2\f]
        ///  
        ///  Corners in the image can be found as the local maxima of this response map.
        /// </remarks>
        /// <param name="src">
        /// Input single-channel 8-bit or floating-point image.
        /// </param>
        /// <param name="dst">
        /// Image to store the Harris detector responses. It has the type CV_32FC1 and the same
        ///  size as src .
        /// </param>
        /// <param name="blockSize">
        /// Neighborhood size (see the details on #cornerEigenValsAndVecs ).
        /// </param>
        /// <param name="ksize">
        /// Aperture parameter for the Sobel operator.
        /// </param>
        /// <param name="k">
        /// Harris detector free parameter. See the formula above.
        /// </param>
        /// <param name="borderType">
        /// Pixel extrapolation method. See #BorderTypes. #BORDER_WRAP is not supported.
        /// </param>
        public static void cornerHarris(Mat src, Mat dst, int blockSize, int ksize, double k, int borderType)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_cornerHarris_10(src._nativeObj, dst._nativeObj, blockSize, ksize, k, borderType);

        }

        /// <summary>
        ///  Harris corner detector.
        /// </summary>
        /// <remarks>
        ///  The function runs the Harris corner detector on the image. Similarly to cornerMinEigenVal and
        ///  cornerEigenValsAndVecs , for each pixel \f$(x, y)\f$ it calculates a \f$2\times2\f$ gradient covariance
        ///  matrix \f$M^{(x,y)}\f$ over a \f$\texttt{blockSize} \times \texttt{blockSize}\f$ neighborhood. Then, it
        ///  computes the following characteristic:
        ///  
        ///  \f[\texttt{dst} (x,y) =  \mathrm{det} M^{(x,y)} - k  \cdot \left ( \mathrm{tr} M^{(x,y)} \right )^2\f]
        ///  
        ///  Corners in the image can be found as the local maxima of this response map.
        /// </remarks>
        /// <param name="src">
        /// Input single-channel 8-bit or floating-point image.
        /// </param>
        /// <param name="dst">
        /// Image to store the Harris detector responses. It has the type CV_32FC1 and the same
        ///  size as src .
        /// </param>
        /// <param name="blockSize">
        /// Neighborhood size (see the details on #cornerEigenValsAndVecs ).
        /// </param>
        /// <param name="ksize">
        /// Aperture parameter for the Sobel operator.
        /// </param>
        /// <param name="k">
        /// Harris detector free parameter. See the formula above.
        /// </param>
        /// <param name="borderType">
        /// Pixel extrapolation method. See #BorderTypes. #BORDER_WRAP is not supported.
        /// </param>
        public static void cornerHarris(Mat src, Mat dst, int blockSize, int ksize, double k)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_cornerHarris_11(src._nativeObj, dst._nativeObj, blockSize, ksize, k);

        }

        //
        // C++:  void cv::cornerEigenValsAndVecs(Mat src, Mat& dst, int blockSize, int ksize, int borderType = BORDER_DEFAULT)
        //

        /// <summary>
        ///  Calculates eigenvalues and eigenvectors of image blocks for corner detection.
        /// </summary>
        /// <remarks>
        ///  For every pixel \f$p\f$ , the function cornerEigenValsAndVecs considers a blockSize \f$\times\f$ blockSize
        ///  neighborhood \f$S(p)\f$ . It calculates the covariation matrix of derivatives over the neighborhood as:
        ///  
        ///  \f[M =  \begin{bmatrix} \sum _{S(p)}(dI/dx)^2 &  \sum _{S(p)}dI/dx dI/dy  \\ \sum _{S(p)}dI/dx dI/dy &  \sum _{S(p)}(dI/dy)^2 \end{bmatrix}\f]
        ///  
        ///  where the derivatives are computed using the Sobel operator.
        ///  
        ///  After that, it finds eigenvectors and eigenvalues of \f$M\f$ and stores them in the destination image as
        ///  \f$(\lambda_1, \lambda_2, x_1, y_1, x_2, y_2)\f$ where
        ///  
        ///  -   \f$\lambda_1, \lambda_2\f$ are the non-sorted eigenvalues of \f$M\f$
        ///  -   \f$x_1, y_1\f$ are the eigenvectors corresponding to \f$\lambda_1\f$
        ///  -   \f$x_2, y_2\f$ are the eigenvectors corresponding to \f$\lambda_2\f$
        ///  
        ///  The output of the function can be used for robust edge or corner detection.
        /// </remarks>
        /// <param name="src">
        /// Input single-channel 8-bit or floating-point image.
        /// </param>
        /// <param name="dst">
        /// Image to store the results. It has the same size as src and the type CV_32FC(6) .
        /// </param>
        /// <param name="blockSize">
        /// Neighborhood size (see details below).
        /// </param>
        /// <param name="ksize">
        /// Aperture parameter for the Sobel operator.
        /// </param>
        /// <param name="borderType">
        /// Pixel extrapolation method. See #BorderTypes. #BORDER_WRAP is not supported.
        /// </param>
        /// <remarks>
        ///  @sa  cornerMinEigenVal, cornerHarris, preCornerDetect
        /// </remarks>
        public static void cornerEigenValsAndVecs(Mat src, Mat dst, int blockSize, int ksize, int borderType)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_cornerEigenValsAndVecs_10(src._nativeObj, dst._nativeObj, blockSize, ksize, borderType);

        }

        /// <summary>
        ///  Calculates eigenvalues and eigenvectors of image blocks for corner detection.
        /// </summary>
        /// <remarks>
        ///  For every pixel \f$p\f$ , the function cornerEigenValsAndVecs considers a blockSize \f$\times\f$ blockSize
        ///  neighborhood \f$S(p)\f$ . It calculates the covariation matrix of derivatives over the neighborhood as:
        ///  
        ///  \f[M =  \begin{bmatrix} \sum _{S(p)}(dI/dx)^2 &  \sum _{S(p)}dI/dx dI/dy  \\ \sum _{S(p)}dI/dx dI/dy &  \sum _{S(p)}(dI/dy)^2 \end{bmatrix}\f]
        ///  
        ///  where the derivatives are computed using the Sobel operator.
        ///  
        ///  After that, it finds eigenvectors and eigenvalues of \f$M\f$ and stores them in the destination image as
        ///  \f$(\lambda_1, \lambda_2, x_1, y_1, x_2, y_2)\f$ where
        ///  
        ///  -   \f$\lambda_1, \lambda_2\f$ are the non-sorted eigenvalues of \f$M\f$
        ///  -   \f$x_1, y_1\f$ are the eigenvectors corresponding to \f$\lambda_1\f$
        ///  -   \f$x_2, y_2\f$ are the eigenvectors corresponding to \f$\lambda_2\f$
        ///  
        ///  The output of the function can be used for robust edge or corner detection.
        /// </remarks>
        /// <param name="src">
        /// Input single-channel 8-bit or floating-point image.
        /// </param>
        /// <param name="dst">
        /// Image to store the results. It has the same size as src and the type CV_32FC(6) .
        /// </param>
        /// <param name="blockSize">
        /// Neighborhood size (see details below).
        /// </param>
        /// <param name="ksize">
        /// Aperture parameter for the Sobel operator.
        /// </param>
        /// <param name="borderType">
        /// Pixel extrapolation method. See #BorderTypes. #BORDER_WRAP is not supported.
        /// </param>
        /// <remarks>
        ///  @sa  cornerMinEigenVal, cornerHarris, preCornerDetect
        /// </remarks>
        public static void cornerEigenValsAndVecs(Mat src, Mat dst, int blockSize, int ksize)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_cornerEigenValsAndVecs_11(src._nativeObj, dst._nativeObj, blockSize, ksize);

        }

        //
        // C++:  void cv::preCornerDetect(Mat src, Mat& dst, int ksize, int borderType = BORDER_DEFAULT)
        //

        /// <summary>
        ///  Calculates a feature map for corner detection.
        /// </summary>
        /// <remarks>
        ///  The function calculates the complex spatial derivative-based function of the source image
        ///  
        ///  \f[\texttt{dst} = (D_x  \texttt{src} )^2  \cdot D_{yy}  \texttt{src} + (D_y  \texttt{src} )^2  \cdot D_{xx}  \texttt{src} - 2 D_x  \texttt{src} \cdot D_y  \texttt{src} \cdot D_{xy}  \texttt{src}\f]
        ///  
        ///  where \f$D_x\f$,\f$D_y\f$ are the first image derivatives, \f$D_{xx}\f$,\f$D_{yy}\f$ are the second image
        ///  derivatives, and \f$D_{xy}\f$ is the mixed derivative.
        ///  
        ///  The corners can be found as local maximums of the functions, as shown below:
        /// </remarks>
        /// <code language="c++">
        ///      Mat corners, dilated_corners;
        ///      preCornerDetect(image, corners, 3);
        ///      // dilation with 3x3 rectangular structuring element
        ///      dilate(corners, dilated_corners, Mat(), 1);
        ///      Mat corner_mask = corners == dilated_corners;
        /// </code>
        /// <param name="src">
        /// Source single-channel 8-bit of floating-point image.
        /// </param>
        /// <param name="dst">
        /// Output image that has the type CV_32F and the same size as src .
        /// </param>
        /// <param name="ksize">
        /// %Aperture size of the Sobel .
        /// </param>
        /// <param name="borderType">
        /// Pixel extrapolation method. See #BorderTypes. #BORDER_WRAP is not supported.
        /// </param>
        public static void preCornerDetect(Mat src, Mat dst, int ksize, int borderType)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_preCornerDetect_10(src._nativeObj, dst._nativeObj, ksize, borderType);

        }

        /// <summary>
        ///  Calculates a feature map for corner detection.
        /// </summary>
        /// <remarks>
        ///  The function calculates the complex spatial derivative-based function of the source image
        ///  
        ///  \f[\texttt{dst} = (D_x  \texttt{src} )^2  \cdot D_{yy}  \texttt{src} + (D_y  \texttt{src} )^2  \cdot D_{xx}  \texttt{src} - 2 D_x  \texttt{src} \cdot D_y  \texttt{src} \cdot D_{xy}  \texttt{src}\f]
        ///  
        ///  where \f$D_x\f$,\f$D_y\f$ are the first image derivatives, \f$D_{xx}\f$,\f$D_{yy}\f$ are the second image
        ///  derivatives, and \f$D_{xy}\f$ is the mixed derivative.
        ///  
        ///  The corners can be found as local maximums of the functions, as shown below:
        /// </remarks>
        /// <code language="c++">
        ///      Mat corners, dilated_corners;
        ///      preCornerDetect(image, corners, 3);
        ///      // dilation with 3x3 rectangular structuring element
        ///      dilate(corners, dilated_corners, Mat(), 1);
        ///      Mat corner_mask = corners == dilated_corners;
        /// </code>
        /// <param name="src">
        /// Source single-channel 8-bit of floating-point image.
        /// </param>
        /// <param name="dst">
        /// Output image that has the type CV_32F and the same size as src .
        /// </param>
        /// <param name="ksize">
        /// %Aperture size of the Sobel .
        /// </param>
        /// <param name="borderType">
        /// Pixel extrapolation method. See #BorderTypes. #BORDER_WRAP is not supported.
        /// </param>
        public static void preCornerDetect(Mat src, Mat dst, int ksize)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_preCornerDetect_11(src._nativeObj, dst._nativeObj, ksize);

        }

        //
        // C++:  void cv::cornerSubPix(Mat image, Mat& corners, Size winSize, Size zeroZone, TermCriteria criteria)
        //

        /// <summary>
        ///  Refines the corner locations.
        /// </summary>
        /// <remarks>
        ///  The function iterates to find the sub-pixel accurate location of corners or radial saddle
        ///  points as described in @cite forstner1987fast, and as shown on the figure below.
        ///  
        ///  ![image](pics/cornersubpix.png)
        ///  
        ///  Sub-pixel accurate corner locator is based on the observation that every vector from the center \f$q\f$
        ///  to a point \f$p\f$ located within a neighborhood of \f$q\f$ is orthogonal to the image gradient at \f$p\f$
        ///  subject to image and measurement noise. Consider the expression:
        ///  
        ///  \f[\epsilon _i = {DI_{p_i}}^T  \cdot (q - p_i)\f]
        ///  
        ///  where \f${DI_{p_i}}\f$ is an image gradient at one of the points \f$p_i\f$ in a neighborhood of \f$q\f$ . The
        ///  value of \f$q\f$ is to be found so that \f$\epsilon_i\f$ is minimized. A system of equations may be set up
        ///  with \f$\epsilon_i\f$ set to zero:
        ///  
        ///  \f[\sum _i(DI_{p_i}  \cdot {DI_{p_i}}^T) \cdot q -  \sum _i(DI_{p_i}  \cdot {DI_{p_i}}^T  \cdot p_i)\f]
        ///  
        ///  where the gradients are summed within a neighborhood ("search window") of \f$q\f$ . Calling the first
        ///  gradient term \f$G\f$ and the second gradient term \f$b\f$ gives:
        ///  
        ///  \f[q = G^{-1}  \cdot b\f]
        ///  
        ///  The algorithm sets the center of the neighborhood window at this new center \f$q\f$ and then iterates
        ///  until the center stays within a set threshold.
        /// </remarks>
        /// <param name="image">
        /// Input single-channel, 8-bit or float image.
        /// </param>
        /// <param name="corners">
        /// Initial coordinates of the input corners and refined coordinates provided for
        ///  output.
        /// </param>
        /// <param name="winSize">
        /// Half of the side length of the search window. For example, if winSize=Size(5,5) ,
        ///  then a \f$(5*2+1) \times (5*2+1) = 11 \times 11\f$ search window is used.
        /// </param>
        /// <param name="zeroZone">
        /// Half of the size of the dead region in the middle of the search zone over which
        ///  the summation in the formula below is not done. It is used sometimes to avoid possible
        ///  singularities of the autocorrelation matrix. The value of (-1,-1) indicates that there is no such
        ///  a size.
        /// </param>
        /// <param name="criteria">
        /// Criteria for termination of the iterative process of corner refinement. That is,
        ///  the process of corner position refinement stops either after criteria.maxCount iterations or when
        ///  the corner position moves by less than criteria.epsilon on some iteration.
        /// </param>
        public static void cornerSubPix(Mat image, Mat corners, Size winSize, Size zeroZone, TermCriteria criteria)
        {
            image?.ThrowIfDisposed();
            corners?.ThrowIfDisposed();

            imgproc_Imgproc_cornerSubPix_10(image._nativeObj, corners._nativeObj, winSize.width, winSize.height, zeroZone.width, zeroZone.height, criteria.type, criteria.maxCount, criteria.epsilon);

        }

        //
        // C++:  void cv::HoughLines(Mat image, Mat& lines, double rho, double theta, int threshold, double srn = 0, double stn = 0, double min_theta = 0, double max_theta = CV_PI, bool use_edgeval = false)
        //

        /// <summary>
        ///  Finds lines in a binary image using the standard Hough transform.
        /// </summary>
        /// <remarks>
        ///  The function implements the standard or standard multi-scale Hough transform algorithm for line
        ///  detection. See &lt;https://homepages.inf.ed.ac.uk/rbf/HIPR2/hough.htm&gt; for a good explanation of Hough
        ///  transform.
        /// </remarks>
        /// <param name="image">
        /// 8-bit, single-channel binary source image. The image may be modified by the function.
        /// </param>
        /// <param name="lines">
        /// Output vector of lines. Each line is represented by a 2 or 3 element vector
        ///  \f$(\rho, \theta)\f$ or \f$(\rho, \theta, \textrm{votes})\f$, where \f$\rho\f$ is the distance from
        ///  the coordinate origin \f$(0,0)\f$ (top-left corner of the image), \f$\theta\f$ is the line rotation
        ///  angle in radians ( \f$0 \sim \textrm{vertical line}, \pi/2 \sim \textrm{horizontal line}\f$ ), and
        ///  \f$\textrm{votes}\f$ is the value of accumulator.
        /// </param>
        /// <param name="rho">
        /// Distance resolution of the accumulator in pixels.
        /// </param>
        /// <param name="theta">
        /// Angle resolution of the accumulator in radians.
        /// </param>
        /// <param name="threshold">
        /// %Accumulator threshold parameter. Only those lines are returned that get enough
        ///  votes ( \f$>\texttt{threshold}\f$ ).
        /// </param>
        /// <param name="srn">
        /// For the multi-scale Hough transform, it is a divisor for the distance resolution rho.
        ///  The coarse accumulator distance resolution is rho and the accurate accumulator resolution is
        ///  rho/srn. If both srn=0 and stn=0, the classical Hough transform is used. Otherwise, both these
        ///  parameters should be positive.
        /// </param>
        /// <param name="stn">
        /// For the multi-scale Hough transform, it is a divisor for the distance resolution theta.
        /// </param>
        /// <param name="min_theta">
        /// For standard and multi-scale Hough transform, minimum angle to check for lines.
        ///  Must fall between 0 and max_theta.
        /// </param>
        /// <param name="max_theta">
        /// For standard and multi-scale Hough transform, an upper bound for the angle.
        ///  Must fall between min_theta and CV_PI. The actual maximum angle in the accumulator may be slightly
        ///  less than max_theta, depending on the parameters min_theta and theta.
        /// </param>
        /// <param name="use_edgeval">
        /// True if you want to use weighted Hough transform.
        /// </param>
        public static void HoughLines(Mat image, Mat lines, double rho, double theta, int threshold, double srn, double stn, double min_theta, double max_theta, bool use_edgeval)
        {
            image?.ThrowIfDisposed();
            lines?.ThrowIfDisposed();

            imgproc_Imgproc_HoughLines_10(image._nativeObj, lines._nativeObj, rho, theta, threshold, srn, stn, min_theta, max_theta, use_edgeval);

        }

        /// <summary>
        ///  Finds lines in a binary image using the standard Hough transform.
        /// </summary>
        /// <remarks>
        ///  The function implements the standard or standard multi-scale Hough transform algorithm for line
        ///  detection. See &lt;https://homepages.inf.ed.ac.uk/rbf/HIPR2/hough.htm&gt; for a good explanation of Hough
        ///  transform.
        /// </remarks>
        /// <param name="image">
        /// 8-bit, single-channel binary source image. The image may be modified by the function.
        /// </param>
        /// <param name="lines">
        /// Output vector of lines. Each line is represented by a 2 or 3 element vector
        ///  \f$(\rho, \theta)\f$ or \f$(\rho, \theta, \textrm{votes})\f$, where \f$\rho\f$ is the distance from
        ///  the coordinate origin \f$(0,0)\f$ (top-left corner of the image), \f$\theta\f$ is the line rotation
        ///  angle in radians ( \f$0 \sim \textrm{vertical line}, \pi/2 \sim \textrm{horizontal line}\f$ ), and
        ///  \f$\textrm{votes}\f$ is the value of accumulator.
        /// </param>
        /// <param name="rho">
        /// Distance resolution of the accumulator in pixels.
        /// </param>
        /// <param name="theta">
        /// Angle resolution of the accumulator in radians.
        /// </param>
        /// <param name="threshold">
        /// %Accumulator threshold parameter. Only those lines are returned that get enough
        ///  votes ( \f$>\texttt{threshold}\f$ ).
        /// </param>
        /// <param name="srn">
        /// For the multi-scale Hough transform, it is a divisor for the distance resolution rho.
        ///  The coarse accumulator distance resolution is rho and the accurate accumulator resolution is
        ///  rho/srn. If both srn=0 and stn=0, the classical Hough transform is used. Otherwise, both these
        ///  parameters should be positive.
        /// </param>
        /// <param name="stn">
        /// For the multi-scale Hough transform, it is a divisor for the distance resolution theta.
        /// </param>
        /// <param name="min_theta">
        /// For standard and multi-scale Hough transform, minimum angle to check for lines.
        ///  Must fall between 0 and max_theta.
        /// </param>
        /// <param name="max_theta">
        /// For standard and multi-scale Hough transform, an upper bound for the angle.
        ///  Must fall between min_theta and CV_PI. The actual maximum angle in the accumulator may be slightly
        ///  less than max_theta, depending on the parameters min_theta and theta.
        /// </param>
        /// <param name="use_edgeval">
        /// True if you want to use weighted Hough transform.
        /// </param>
        public static void HoughLines(Mat image, Mat lines, double rho, double theta, int threshold, double srn, double stn, double min_theta, double max_theta)
        {
            image?.ThrowIfDisposed();
            lines?.ThrowIfDisposed();

            imgproc_Imgproc_HoughLines_11(image._nativeObj, lines._nativeObj, rho, theta, threshold, srn, stn, min_theta, max_theta);

        }

        /// <summary>
        ///  Finds lines in a binary image using the standard Hough transform.
        /// </summary>
        /// <remarks>
        ///  The function implements the standard or standard multi-scale Hough transform algorithm for line
        ///  detection. See &lt;https://homepages.inf.ed.ac.uk/rbf/HIPR2/hough.htm&gt; for a good explanation of Hough
        ///  transform.
        /// </remarks>
        /// <param name="image">
        /// 8-bit, single-channel binary source image. The image may be modified by the function.
        /// </param>
        /// <param name="lines">
        /// Output vector of lines. Each line is represented by a 2 or 3 element vector
        ///  \f$(\rho, \theta)\f$ or \f$(\rho, \theta, \textrm{votes})\f$, where \f$\rho\f$ is the distance from
        ///  the coordinate origin \f$(0,0)\f$ (top-left corner of the image), \f$\theta\f$ is the line rotation
        ///  angle in radians ( \f$0 \sim \textrm{vertical line}, \pi/2 \sim \textrm{horizontal line}\f$ ), and
        ///  \f$\textrm{votes}\f$ is the value of accumulator.
        /// </param>
        /// <param name="rho">
        /// Distance resolution of the accumulator in pixels.
        /// </param>
        /// <param name="theta">
        /// Angle resolution of the accumulator in radians.
        /// </param>
        /// <param name="threshold">
        /// %Accumulator threshold parameter. Only those lines are returned that get enough
        ///  votes ( \f$>\texttt{threshold}\f$ ).
        /// </param>
        /// <param name="srn">
        /// For the multi-scale Hough transform, it is a divisor for the distance resolution rho.
        ///  The coarse accumulator distance resolution is rho and the accurate accumulator resolution is
        ///  rho/srn. If both srn=0 and stn=0, the classical Hough transform is used. Otherwise, both these
        ///  parameters should be positive.
        /// </param>
        /// <param name="stn">
        /// For the multi-scale Hough transform, it is a divisor for the distance resolution theta.
        /// </param>
        /// <param name="min_theta">
        /// For standard and multi-scale Hough transform, minimum angle to check for lines.
        ///  Must fall between 0 and max_theta.
        /// </param>
        /// <param name="max_theta">
        /// For standard and multi-scale Hough transform, an upper bound for the angle.
        ///  Must fall between min_theta and CV_PI. The actual maximum angle in the accumulator may be slightly
        ///  less than max_theta, depending on the parameters min_theta and theta.
        /// </param>
        /// <param name="use_edgeval">
        /// True if you want to use weighted Hough transform.
        /// </param>
        public static void HoughLines(Mat image, Mat lines, double rho, double theta, int threshold, double srn, double stn, double min_theta)
        {
            image?.ThrowIfDisposed();
            lines?.ThrowIfDisposed();

            imgproc_Imgproc_HoughLines_12(image._nativeObj, lines._nativeObj, rho, theta, threshold, srn, stn, min_theta);

        }

        /// <summary>
        ///  Finds lines in a binary image using the standard Hough transform.
        /// </summary>
        /// <remarks>
        ///  The function implements the standard or standard multi-scale Hough transform algorithm for line
        ///  detection. See &lt;https://homepages.inf.ed.ac.uk/rbf/HIPR2/hough.htm&gt; for a good explanation of Hough
        ///  transform.
        /// </remarks>
        /// <param name="image">
        /// 8-bit, single-channel binary source image. The image may be modified by the function.
        /// </param>
        /// <param name="lines">
        /// Output vector of lines. Each line is represented by a 2 or 3 element vector
        ///  \f$(\rho, \theta)\f$ or \f$(\rho, \theta, \textrm{votes})\f$, where \f$\rho\f$ is the distance from
        ///  the coordinate origin \f$(0,0)\f$ (top-left corner of the image), \f$\theta\f$ is the line rotation
        ///  angle in radians ( \f$0 \sim \textrm{vertical line}, \pi/2 \sim \textrm{horizontal line}\f$ ), and
        ///  \f$\textrm{votes}\f$ is the value of accumulator.
        /// </param>
        /// <param name="rho">
        /// Distance resolution of the accumulator in pixels.
        /// </param>
        /// <param name="theta">
        /// Angle resolution of the accumulator in radians.
        /// </param>
        /// <param name="threshold">
        /// %Accumulator threshold parameter. Only those lines are returned that get enough
        ///  votes ( \f$>\texttt{threshold}\f$ ).
        /// </param>
        /// <param name="srn">
        /// For the multi-scale Hough transform, it is a divisor for the distance resolution rho.
        ///  The coarse accumulator distance resolution is rho and the accurate accumulator resolution is
        ///  rho/srn. If both srn=0 and stn=0, the classical Hough transform is used. Otherwise, both these
        ///  parameters should be positive.
        /// </param>
        /// <param name="stn">
        /// For the multi-scale Hough transform, it is a divisor for the distance resolution theta.
        /// </param>
        /// <param name="min_theta">
        /// For standard and multi-scale Hough transform, minimum angle to check for lines.
        ///  Must fall between 0 and max_theta.
        /// </param>
        /// <param name="max_theta">
        /// For standard and multi-scale Hough transform, an upper bound for the angle.
        ///  Must fall between min_theta and CV_PI. The actual maximum angle in the accumulator may be slightly
        ///  less than max_theta, depending on the parameters min_theta and theta.
        /// </param>
        /// <param name="use_edgeval">
        /// True if you want to use weighted Hough transform.
        /// </param>
        public static void HoughLines(Mat image, Mat lines, double rho, double theta, int threshold, double srn, double stn)
        {
            image?.ThrowIfDisposed();
            lines?.ThrowIfDisposed();

            imgproc_Imgproc_HoughLines_13(image._nativeObj, lines._nativeObj, rho, theta, threshold, srn, stn);

        }

        /// <summary>
        ///  Finds lines in a binary image using the standard Hough transform.
        /// </summary>
        /// <remarks>
        ///  The function implements the standard or standard multi-scale Hough transform algorithm for line
        ///  detection. See &lt;https://homepages.inf.ed.ac.uk/rbf/HIPR2/hough.htm&gt; for a good explanation of Hough
        ///  transform.
        /// </remarks>
        /// <param name="image">
        /// 8-bit, single-channel binary source image. The image may be modified by the function.
        /// </param>
        /// <param name="lines">
        /// Output vector of lines. Each line is represented by a 2 or 3 element vector
        ///  \f$(\rho, \theta)\f$ or \f$(\rho, \theta, \textrm{votes})\f$, where \f$\rho\f$ is the distance from
        ///  the coordinate origin \f$(0,0)\f$ (top-left corner of the image), \f$\theta\f$ is the line rotation
        ///  angle in radians ( \f$0 \sim \textrm{vertical line}, \pi/2 \sim \textrm{horizontal line}\f$ ), and
        ///  \f$\textrm{votes}\f$ is the value of accumulator.
        /// </param>
        /// <param name="rho">
        /// Distance resolution of the accumulator in pixels.
        /// </param>
        /// <param name="theta">
        /// Angle resolution of the accumulator in radians.
        /// </param>
        /// <param name="threshold">
        /// %Accumulator threshold parameter. Only those lines are returned that get enough
        ///  votes ( \f$>\texttt{threshold}\f$ ).
        /// </param>
        /// <param name="srn">
        /// For the multi-scale Hough transform, it is a divisor for the distance resolution rho.
        ///  The coarse accumulator distance resolution is rho and the accurate accumulator resolution is
        ///  rho/srn. If both srn=0 and stn=0, the classical Hough transform is used. Otherwise, both these
        ///  parameters should be positive.
        /// </param>
        /// <param name="stn">
        /// For the multi-scale Hough transform, it is a divisor for the distance resolution theta.
        /// </param>
        /// <param name="min_theta">
        /// For standard and multi-scale Hough transform, minimum angle to check for lines.
        ///  Must fall between 0 and max_theta.
        /// </param>
        /// <param name="max_theta">
        /// For standard and multi-scale Hough transform, an upper bound for the angle.
        ///  Must fall between min_theta and CV_PI. The actual maximum angle in the accumulator may be slightly
        ///  less than max_theta, depending on the parameters min_theta and theta.
        /// </param>
        /// <param name="use_edgeval">
        /// True if you want to use weighted Hough transform.
        /// </param>
        public static void HoughLines(Mat image, Mat lines, double rho, double theta, int threshold, double srn)
        {
            image?.ThrowIfDisposed();
            lines?.ThrowIfDisposed();

            imgproc_Imgproc_HoughLines_14(image._nativeObj, lines._nativeObj, rho, theta, threshold, srn);

        }

        /// <summary>
        ///  Finds lines in a binary image using the standard Hough transform.
        /// </summary>
        /// <remarks>
        ///  The function implements the standard or standard multi-scale Hough transform algorithm for line
        ///  detection. See &lt;https://homepages.inf.ed.ac.uk/rbf/HIPR2/hough.htm&gt; for a good explanation of Hough
        ///  transform.
        /// </remarks>
        /// <param name="image">
        /// 8-bit, single-channel binary source image. The image may be modified by the function.
        /// </param>
        /// <param name="lines">
        /// Output vector of lines. Each line is represented by a 2 or 3 element vector
        ///  \f$(\rho, \theta)\f$ or \f$(\rho, \theta, \textrm{votes})\f$, where \f$\rho\f$ is the distance from
        ///  the coordinate origin \f$(0,0)\f$ (top-left corner of the image), \f$\theta\f$ is the line rotation
        ///  angle in radians ( \f$0 \sim \textrm{vertical line}, \pi/2 \sim \textrm{horizontal line}\f$ ), and
        ///  \f$\textrm{votes}\f$ is the value of accumulator.
        /// </param>
        /// <param name="rho">
        /// Distance resolution of the accumulator in pixels.
        /// </param>
        /// <param name="theta">
        /// Angle resolution of the accumulator in radians.
        /// </param>
        /// <param name="threshold">
        /// %Accumulator threshold parameter. Only those lines are returned that get enough
        ///  votes ( \f$>\texttt{threshold}\f$ ).
        /// </param>
        /// <param name="srn">
        /// For the multi-scale Hough transform, it is a divisor for the distance resolution rho.
        ///  The coarse accumulator distance resolution is rho and the accurate accumulator resolution is
        ///  rho/srn. If both srn=0 and stn=0, the classical Hough transform is used. Otherwise, both these
        ///  parameters should be positive.
        /// </param>
        /// <param name="stn">
        /// For the multi-scale Hough transform, it is a divisor for the distance resolution theta.
        /// </param>
        /// <param name="min_theta">
        /// For standard and multi-scale Hough transform, minimum angle to check for lines.
        ///  Must fall between 0 and max_theta.
        /// </param>
        /// <param name="max_theta">
        /// For standard and multi-scale Hough transform, an upper bound for the angle.
        ///  Must fall between min_theta and CV_PI. The actual maximum angle in the accumulator may be slightly
        ///  less than max_theta, depending on the parameters min_theta and theta.
        /// </param>
        /// <param name="use_edgeval">
        /// True if you want to use weighted Hough transform.
        /// </param>
        public static void HoughLines(Mat image, Mat lines, double rho, double theta, int threshold)
        {
            image?.ThrowIfDisposed();
            lines?.ThrowIfDisposed();

            imgproc_Imgproc_HoughLines_15(image._nativeObj, lines._nativeObj, rho, theta, threshold);

        }

        //
        // C++:  void cv::HoughLinesP(Mat image, Mat& lines, double rho, double theta, int threshold, double minLineLength = 0, double maxLineGap = 0)
        //

        /// <summary>
        ///  Finds line segments in a binary image using the probabilistic Hough transform.
        /// </summary>
        /// <remarks>
        ///  The function implements the probabilistic Hough transform algorithm for line detection, described
        ///  in @cite Matas00
        ///  
        ///  See the line detection example below:
        ///  @include snippets/imgproc_HoughLinesP.cpp
        ///  This is a sample picture the function parameters have been tuned for:
        ///  
        ///  ![image](pics/building.jpg)
        ///  
        ///  And this is the output of the above program in case of the probabilistic Hough transform:
        ///  
        ///  ![image](pics/houghp.png)
        /// </remarks>
        /// <param name="image">
        /// 8-bit, single-channel binary source image. The image may be modified by the function.
        /// </param>
        /// <param name="lines">
        /// Output vector of lines. Each line is represented by a 4-element vector
        ///  \f$(x_1, y_1, x_2, y_2)\f$ , where \f$(x_1,y_1)\f$ and \f$(x_2, y_2)\f$ are the ending points of each detected
        ///  line segment.
        /// </param>
        /// <param name="rho">
        /// Distance resolution of the accumulator in pixels.
        /// </param>
        /// <param name="theta">
        /// Angle resolution of the accumulator in radians.
        /// </param>
        /// <param name="threshold">
        /// %Accumulator threshold parameter. Only those lines are returned that get enough
        ///  votes ( \f$>\texttt{threshold}\f$ ).
        /// </param>
        /// <param name="minLineLength">
        /// Minimum line length. Line segments shorter than that are rejected.
        /// </param>
        /// <param name="maxLineGap">
        /// Maximum allowed gap between points on the same line to link them.
        /// </param>
        /// <remarks>
        ///  @sa LineSegmentDetector
        /// </remarks>
        public static void HoughLinesP(Mat image, Mat lines, double rho, double theta, int threshold, double minLineLength, double maxLineGap)
        {
            image?.ThrowIfDisposed();
            lines?.ThrowIfDisposed();

            imgproc_Imgproc_HoughLinesP_10(image._nativeObj, lines._nativeObj, rho, theta, threshold, minLineLength, maxLineGap);

        }

        /// <summary>
        ///  Finds line segments in a binary image using the probabilistic Hough transform.
        /// </summary>
        /// <remarks>
        ///  The function implements the probabilistic Hough transform algorithm for line detection, described
        ///  in @cite Matas00
        ///  
        ///  See the line detection example below:
        ///  @include snippets/imgproc_HoughLinesP.cpp
        ///  This is a sample picture the function parameters have been tuned for:
        ///  
        ///  ![image](pics/building.jpg)
        ///  
        ///  And this is the output of the above program in case of the probabilistic Hough transform:
        ///  
        ///  ![image](pics/houghp.png)
        /// </remarks>
        /// <param name="image">
        /// 8-bit, single-channel binary source image. The image may be modified by the function.
        /// </param>
        /// <param name="lines">
        /// Output vector of lines. Each line is represented by a 4-element vector
        ///  \f$(x_1, y_1, x_2, y_2)\f$ , where \f$(x_1,y_1)\f$ and \f$(x_2, y_2)\f$ are the ending points of each detected
        ///  line segment.
        /// </param>
        /// <param name="rho">
        /// Distance resolution of the accumulator in pixels.
        /// </param>
        /// <param name="theta">
        /// Angle resolution of the accumulator in radians.
        /// </param>
        /// <param name="threshold">
        /// %Accumulator threshold parameter. Only those lines are returned that get enough
        ///  votes ( \f$>\texttt{threshold}\f$ ).
        /// </param>
        /// <param name="minLineLength">
        /// Minimum line length. Line segments shorter than that are rejected.
        /// </param>
        /// <param name="maxLineGap">
        /// Maximum allowed gap between points on the same line to link them.
        /// </param>
        /// <remarks>
        ///  @sa LineSegmentDetector
        /// </remarks>
        public static void HoughLinesP(Mat image, Mat lines, double rho, double theta, int threshold, double minLineLength)
        {
            image?.ThrowIfDisposed();
            lines?.ThrowIfDisposed();

            imgproc_Imgproc_HoughLinesP_11(image._nativeObj, lines._nativeObj, rho, theta, threshold, minLineLength);

        }

        /// <summary>
        ///  Finds line segments in a binary image using the probabilistic Hough transform.
        /// </summary>
        /// <remarks>
        ///  The function implements the probabilistic Hough transform algorithm for line detection, described
        ///  in @cite Matas00
        ///  
        ///  See the line detection example below:
        ///  @include snippets/imgproc_HoughLinesP.cpp
        ///  This is a sample picture the function parameters have been tuned for:
        ///  
        ///  ![image](pics/building.jpg)
        ///  
        ///  And this is the output of the above program in case of the probabilistic Hough transform:
        ///  
        ///  ![image](pics/houghp.png)
        /// </remarks>
        /// <param name="image">
        /// 8-bit, single-channel binary source image. The image may be modified by the function.
        /// </param>
        /// <param name="lines">
        /// Output vector of lines. Each line is represented by a 4-element vector
        ///  \f$(x_1, y_1, x_2, y_2)\f$ , where \f$(x_1,y_1)\f$ and \f$(x_2, y_2)\f$ are the ending points of each detected
        ///  line segment.
        /// </param>
        /// <param name="rho">
        /// Distance resolution of the accumulator in pixels.
        /// </param>
        /// <param name="theta">
        /// Angle resolution of the accumulator in radians.
        /// </param>
        /// <param name="threshold">
        /// %Accumulator threshold parameter. Only those lines are returned that get enough
        ///  votes ( \f$>\texttt{threshold}\f$ ).
        /// </param>
        /// <param name="minLineLength">
        /// Minimum line length. Line segments shorter than that are rejected.
        /// </param>
        /// <param name="maxLineGap">
        /// Maximum allowed gap between points on the same line to link them.
        /// </param>
        /// <remarks>
        ///  @sa LineSegmentDetector
        /// </remarks>
        public static void HoughLinesP(Mat image, Mat lines, double rho, double theta, int threshold)
        {
            image?.ThrowIfDisposed();
            lines?.ThrowIfDisposed();

            imgproc_Imgproc_HoughLinesP_12(image._nativeObj, lines._nativeObj, rho, theta, threshold);

        }

        //
        // C++:  void cv::HoughLinesPointSet(Mat point, Mat& lines, int lines_max, int threshold, double min_rho, double max_rho, double rho_step, double min_theta, double max_theta, double theta_step)
        //

        /// <summary>
        ///  Finds lines in a set of points using the standard Hough transform.
        /// </summary>
        /// <remarks>
        ///  The function finds lines in a set of points using a modification of the Hough transform.
        ///  @include snippets/imgproc_HoughLinesPointSet.cpp
        /// </remarks>
        /// <param name="point">
        /// Input vector of points. Each vector must be encoded as a Point vector \f$(x,y)\f$. Type must be CV_32FC2 or CV_32SC2.
        /// </param>
        /// <param name="lines">
        /// Output vector of found lines. Each vector is encoded as a vector<Vec3d> \f$(votes, rho, theta)\f$.
        ///  The larger the value of 'votes', the higher the reliability of the Hough line.
        /// </param>
        /// <param name="lines_max">
        /// Max count of Hough lines.
        /// </param>
        /// <param name="threshold">
        /// %Accumulator threshold parameter. Only those lines are returned that get enough
        ///  votes ( \f$>\texttt{threshold}\f$ ).
        /// </param>
        /// <param name="min_rho">
        /// Minimum value for \f$\rho\f$ for the accumulator (Note: \f$\rho\f$ can be negative. The absolute value \f$|\rho|\f$ is the distance of a line to the origin.).
        /// </param>
        /// <param name="max_rho">
        /// Maximum value for \f$\rho\f$ for the accumulator.
        /// </param>
        /// <param name="rho_step">
        /// Distance resolution of the accumulator.
        /// </param>
        /// <param name="min_theta">
        /// Minimum angle value of the accumulator in radians.
        /// </param>
        /// <param name="max_theta">
        /// Upper bound for the angle value of the accumulator in radians. The actual maximum
        ///  angle may be slightly less than max_theta, depending on the parameters min_theta and theta_step.
        /// </param>
        /// <param name="theta_step">
        /// Angle resolution of the accumulator in radians.
        /// </param>
        public static void HoughLinesPointSet(Mat point, Mat lines, int lines_max, int threshold, double min_rho, double max_rho, double rho_step, double min_theta, double max_theta, double theta_step)
        {
            point?.ThrowIfDisposed();
            lines?.ThrowIfDisposed();

            imgproc_Imgproc_HoughLinesPointSet_10(point._nativeObj, lines._nativeObj, lines_max, threshold, min_rho, max_rho, rho_step, min_theta, max_theta, theta_step);

        }

        //
        // C++:  void cv::HoughCircles(Mat image, Mat& circles, int method, double dp, double minDist, double param1 = 100, double param2 = 100, int minRadius = 0, int maxRadius = 0)
        //

        /// <summary>
        ///  Finds circles in a grayscale image using the Hough transform.
        /// </summary>
        /// <remarks>
        ///  The function finds circles in a grayscale image using a modification of the Hough transform.
        ///  
        ///  Example: :
        ///  @include snippets/imgproc_HoughLinesCircles.cpp
        ///  
        ///  @note Usually the function detects the centers of circles well. However, it may fail to find correct
        ///  radii. You can assist to the function by specifying the radius range ( minRadius and maxRadius ) if
        ///  you know it. Or, in the case of #HOUGH_GRADIENT method you may set maxRadius to a negative number
        ///  to return centers only without radius search, and find the correct radius using an additional procedure.
        ///  
        ///  It also helps to smooth image a bit unless it's already soft. For example,
        ///  GaussianBlur() with 7x7 kernel and 1.5x1.5 sigma or similar blurring may help.
        /// </remarks>
        /// <param name="image">
        /// 8-bit, single-channel, grayscale input image.
        /// </param>
        /// <param name="circles">
        /// Output vector of found circles. Each vector is encoded as  3 or 4 element
        ///  floating-point vector \f$(x, y, radius)\f$ or \f$(x, y, radius, votes)\f$ .
        /// </param>
        /// <param name="method">
        /// Detection method, see #HoughModes. The available methods are #HOUGH_GRADIENT and #HOUGH_GRADIENT_ALT.
        /// </param>
        /// <param name="dp">
        /// Inverse ratio of the accumulator resolution to the image resolution. For example, if
        ///  dp=1 , the accumulator has the same resolution as the input image. If dp=2 , the accumulator has
        ///  half as big width and height. For #HOUGH_GRADIENT_ALT the recommended value is dp=1.5,
        ///  unless some small very circles need to be detected.
        /// </param>
        /// <param name="minDist">
        /// Minimum distance between the centers of the detected circles. If the parameter is
        ///  too small, multiple neighbor circles may be falsely detected in addition to a true one. If it is
        ///  too large, some circles may be missed.
        /// </param>
        /// <param name="param1">
        /// First method-specific parameter. In case of #HOUGH_GRADIENT and #HOUGH_GRADIENT_ALT,
        ///  it is the higher threshold of the two passed to the Canny edge detector (the lower one is twice smaller).
        ///  Note that #HOUGH_GRADIENT_ALT uses #Scharr algorithm to compute image derivatives, so the threshold value
        ///  should normally be higher, such as 300 or normally exposed and contrasty images.
        /// </param>
        /// <param name="param2">
        /// Second method-specific parameter. In case of #HOUGH_GRADIENT, it is the
        ///  accumulator threshold for the circle centers at the detection stage. The smaller it is, the more
        ///  false circles may be detected. Circles, corresponding to the larger accumulator values, will be
        ///  returned first. In the case of #HOUGH_GRADIENT_ALT algorithm, this is the circle "perfectness" measure.
        ///  The closer it to 1, the better shaped circles algorithm selects. In most cases 0.9 should be fine.
        ///  If you want get better detection of small circles, you may decrease it to 0.85, 0.8 or even less.
        ///  But then also try to limit the search range [minRadius, maxRadius] to avoid many false circles.
        /// </param>
        /// <param name="minRadius">
        /// Minimum circle radius.
        /// </param>
        /// <param name="maxRadius">
        /// Maximum circle radius. If &lt;= 0, uses the maximum image dimension. If &lt; 0, #HOUGH_GRADIENT returns
        ///  centers without finding the radius. #HOUGH_GRADIENT_ALT always computes circle radiuses.
        /// </param>
        /// <remarks>
        ///  @sa fitEllipse, minEnclosingCircle
        /// </remarks>
        public static void HoughCircles(Mat image, Mat circles, int method, double dp, double minDist, double param1, double param2, int minRadius, int maxRadius)
        {
            image?.ThrowIfDisposed();
            circles?.ThrowIfDisposed();

            imgproc_Imgproc_HoughCircles_10(image._nativeObj, circles._nativeObj, method, dp, minDist, param1, param2, minRadius, maxRadius);

        }

        /// <summary>
        ///  Finds circles in a grayscale image using the Hough transform.
        /// </summary>
        /// <remarks>
        ///  The function finds circles in a grayscale image using a modification of the Hough transform.
        ///  
        ///  Example: :
        ///  @include snippets/imgproc_HoughLinesCircles.cpp
        ///  
        ///  @note Usually the function detects the centers of circles well. However, it may fail to find correct
        ///  radii. You can assist to the function by specifying the radius range ( minRadius and maxRadius ) if
        ///  you know it. Or, in the case of #HOUGH_GRADIENT method you may set maxRadius to a negative number
        ///  to return centers only without radius search, and find the correct radius using an additional procedure.
        ///  
        ///  It also helps to smooth image a bit unless it's already soft. For example,
        ///  GaussianBlur() with 7x7 kernel and 1.5x1.5 sigma or similar blurring may help.
        /// </remarks>
        /// <param name="image">
        /// 8-bit, single-channel, grayscale input image.
        /// </param>
        /// <param name="circles">
        /// Output vector of found circles. Each vector is encoded as  3 or 4 element
        ///  floating-point vector \f$(x, y, radius)\f$ or \f$(x, y, radius, votes)\f$ .
        /// </param>
        /// <param name="method">
        /// Detection method, see #HoughModes. The available methods are #HOUGH_GRADIENT and #HOUGH_GRADIENT_ALT.
        /// </param>
        /// <param name="dp">
        /// Inverse ratio of the accumulator resolution to the image resolution. For example, if
        ///  dp=1 , the accumulator has the same resolution as the input image. If dp=2 , the accumulator has
        ///  half as big width and height. For #HOUGH_GRADIENT_ALT the recommended value is dp=1.5,
        ///  unless some small very circles need to be detected.
        /// </param>
        /// <param name="minDist">
        /// Minimum distance between the centers of the detected circles. If the parameter is
        ///  too small, multiple neighbor circles may be falsely detected in addition to a true one. If it is
        ///  too large, some circles may be missed.
        /// </param>
        /// <param name="param1">
        /// First method-specific parameter. In case of #HOUGH_GRADIENT and #HOUGH_GRADIENT_ALT,
        ///  it is the higher threshold of the two passed to the Canny edge detector (the lower one is twice smaller).
        ///  Note that #HOUGH_GRADIENT_ALT uses #Scharr algorithm to compute image derivatives, so the threshold value
        ///  should normally be higher, such as 300 or normally exposed and contrasty images.
        /// </param>
        /// <param name="param2">
        /// Second method-specific parameter. In case of #HOUGH_GRADIENT, it is the
        ///  accumulator threshold for the circle centers at the detection stage. The smaller it is, the more
        ///  false circles may be detected. Circles, corresponding to the larger accumulator values, will be
        ///  returned first. In the case of #HOUGH_GRADIENT_ALT algorithm, this is the circle "perfectness" measure.
        ///  The closer it to 1, the better shaped circles algorithm selects. In most cases 0.9 should be fine.
        ///  If you want get better detection of small circles, you may decrease it to 0.85, 0.8 or even less.
        ///  But then also try to limit the search range [minRadius, maxRadius] to avoid many false circles.
        /// </param>
        /// <param name="minRadius">
        /// Minimum circle radius.
        /// </param>
        /// <param name="maxRadius">
        /// Maximum circle radius. If &lt;= 0, uses the maximum image dimension. If &lt; 0, #HOUGH_GRADIENT returns
        ///  centers without finding the radius. #HOUGH_GRADIENT_ALT always computes circle radiuses.
        /// </param>
        /// <remarks>
        ///  @sa fitEllipse, minEnclosingCircle
        /// </remarks>
        public static void HoughCircles(Mat image, Mat circles, int method, double dp, double minDist, double param1, double param2, int minRadius)
        {
            image?.ThrowIfDisposed();
            circles?.ThrowIfDisposed();

            imgproc_Imgproc_HoughCircles_11(image._nativeObj, circles._nativeObj, method, dp, minDist, param1, param2, minRadius);

        }

        /// <summary>
        ///  Finds circles in a grayscale image using the Hough transform.
        /// </summary>
        /// <remarks>
        ///  The function finds circles in a grayscale image using a modification of the Hough transform.
        ///  
        ///  Example: :
        ///  @include snippets/imgproc_HoughLinesCircles.cpp
        ///  
        ///  @note Usually the function detects the centers of circles well. However, it may fail to find correct
        ///  radii. You can assist to the function by specifying the radius range ( minRadius and maxRadius ) if
        ///  you know it. Or, in the case of #HOUGH_GRADIENT method you may set maxRadius to a negative number
        ///  to return centers only without radius search, and find the correct radius using an additional procedure.
        ///  
        ///  It also helps to smooth image a bit unless it's already soft. For example,
        ///  GaussianBlur() with 7x7 kernel and 1.5x1.5 sigma or similar blurring may help.
        /// </remarks>
        /// <param name="image">
        /// 8-bit, single-channel, grayscale input image.
        /// </param>
        /// <param name="circles">
        /// Output vector of found circles. Each vector is encoded as  3 or 4 element
        ///  floating-point vector \f$(x, y, radius)\f$ or \f$(x, y, radius, votes)\f$ .
        /// </param>
        /// <param name="method">
        /// Detection method, see #HoughModes. The available methods are #HOUGH_GRADIENT and #HOUGH_GRADIENT_ALT.
        /// </param>
        /// <param name="dp">
        /// Inverse ratio of the accumulator resolution to the image resolution. For example, if
        ///  dp=1 , the accumulator has the same resolution as the input image. If dp=2 , the accumulator has
        ///  half as big width and height. For #HOUGH_GRADIENT_ALT the recommended value is dp=1.5,
        ///  unless some small very circles need to be detected.
        /// </param>
        /// <param name="minDist">
        /// Minimum distance between the centers of the detected circles. If the parameter is
        ///  too small, multiple neighbor circles may be falsely detected in addition to a true one. If it is
        ///  too large, some circles may be missed.
        /// </param>
        /// <param name="param1">
        /// First method-specific parameter. In case of #HOUGH_GRADIENT and #HOUGH_GRADIENT_ALT,
        ///  it is the higher threshold of the two passed to the Canny edge detector (the lower one is twice smaller).
        ///  Note that #HOUGH_GRADIENT_ALT uses #Scharr algorithm to compute image derivatives, so the threshold value
        ///  should normally be higher, such as 300 or normally exposed and contrasty images.
        /// </param>
        /// <param name="param2">
        /// Second method-specific parameter. In case of #HOUGH_GRADIENT, it is the
        ///  accumulator threshold for the circle centers at the detection stage. The smaller it is, the more
        ///  false circles may be detected. Circles, corresponding to the larger accumulator values, will be
        ///  returned first. In the case of #HOUGH_GRADIENT_ALT algorithm, this is the circle "perfectness" measure.
        ///  The closer it to 1, the better shaped circles algorithm selects. In most cases 0.9 should be fine.
        ///  If you want get better detection of small circles, you may decrease it to 0.85, 0.8 or even less.
        ///  But then also try to limit the search range [minRadius, maxRadius] to avoid many false circles.
        /// </param>
        /// <param name="minRadius">
        /// Minimum circle radius.
        /// </param>
        /// <param name="maxRadius">
        /// Maximum circle radius. If &lt;= 0, uses the maximum image dimension. If &lt; 0, #HOUGH_GRADIENT returns
        ///  centers without finding the radius. #HOUGH_GRADIENT_ALT always computes circle radiuses.
        /// </param>
        /// <remarks>
        ///  @sa fitEllipse, minEnclosingCircle
        /// </remarks>
        public static void HoughCircles(Mat image, Mat circles, int method, double dp, double minDist, double param1, double param2)
        {
            image?.ThrowIfDisposed();
            circles?.ThrowIfDisposed();

            imgproc_Imgproc_HoughCircles_12(image._nativeObj, circles._nativeObj, method, dp, minDist, param1, param2);

        }

        /// <summary>
        ///  Finds circles in a grayscale image using the Hough transform.
        /// </summary>
        /// <remarks>
        ///  The function finds circles in a grayscale image using a modification of the Hough transform.
        ///  
        ///  Example: :
        ///  @include snippets/imgproc_HoughLinesCircles.cpp
        ///  
        ///  @note Usually the function detects the centers of circles well. However, it may fail to find correct
        ///  radii. You can assist to the function by specifying the radius range ( minRadius and maxRadius ) if
        ///  you know it. Or, in the case of #HOUGH_GRADIENT method you may set maxRadius to a negative number
        ///  to return centers only without radius search, and find the correct radius using an additional procedure.
        ///  
        ///  It also helps to smooth image a bit unless it's already soft. For example,
        ///  GaussianBlur() with 7x7 kernel and 1.5x1.5 sigma or similar blurring may help.
        /// </remarks>
        /// <param name="image">
        /// 8-bit, single-channel, grayscale input image.
        /// </param>
        /// <param name="circles">
        /// Output vector of found circles. Each vector is encoded as  3 or 4 element
        ///  floating-point vector \f$(x, y, radius)\f$ or \f$(x, y, radius, votes)\f$ .
        /// </param>
        /// <param name="method">
        /// Detection method, see #HoughModes. The available methods are #HOUGH_GRADIENT and #HOUGH_GRADIENT_ALT.
        /// </param>
        /// <param name="dp">
        /// Inverse ratio of the accumulator resolution to the image resolution. For example, if
        ///  dp=1 , the accumulator has the same resolution as the input image. If dp=2 , the accumulator has
        ///  half as big width and height. For #HOUGH_GRADIENT_ALT the recommended value is dp=1.5,
        ///  unless some small very circles need to be detected.
        /// </param>
        /// <param name="minDist">
        /// Minimum distance between the centers of the detected circles. If the parameter is
        ///  too small, multiple neighbor circles may be falsely detected in addition to a true one. If it is
        ///  too large, some circles may be missed.
        /// </param>
        /// <param name="param1">
        /// First method-specific parameter. In case of #HOUGH_GRADIENT and #HOUGH_GRADIENT_ALT,
        ///  it is the higher threshold of the two passed to the Canny edge detector (the lower one is twice smaller).
        ///  Note that #HOUGH_GRADIENT_ALT uses #Scharr algorithm to compute image derivatives, so the threshold value
        ///  should normally be higher, such as 300 or normally exposed and contrasty images.
        /// </param>
        /// <param name="param2">
        /// Second method-specific parameter. In case of #HOUGH_GRADIENT, it is the
        ///  accumulator threshold for the circle centers at the detection stage. The smaller it is, the more
        ///  false circles may be detected. Circles, corresponding to the larger accumulator values, will be
        ///  returned first. In the case of #HOUGH_GRADIENT_ALT algorithm, this is the circle "perfectness" measure.
        ///  The closer it to 1, the better shaped circles algorithm selects. In most cases 0.9 should be fine.
        ///  If you want get better detection of small circles, you may decrease it to 0.85, 0.8 or even less.
        ///  But then also try to limit the search range [minRadius, maxRadius] to avoid many false circles.
        /// </param>
        /// <param name="minRadius">
        /// Minimum circle radius.
        /// </param>
        /// <param name="maxRadius">
        /// Maximum circle radius. If &lt;= 0, uses the maximum image dimension. If &lt; 0, #HOUGH_GRADIENT returns
        ///  centers without finding the radius. #HOUGH_GRADIENT_ALT always computes circle radiuses.
        /// </param>
        /// <remarks>
        ///  @sa fitEllipse, minEnclosingCircle
        /// </remarks>
        public static void HoughCircles(Mat image, Mat circles, int method, double dp, double minDist, double param1)
        {
            image?.ThrowIfDisposed();
            circles?.ThrowIfDisposed();

            imgproc_Imgproc_HoughCircles_13(image._nativeObj, circles._nativeObj, method, dp, minDist, param1);

        }

        /// <summary>
        ///  Finds circles in a grayscale image using the Hough transform.
        /// </summary>
        /// <remarks>
        ///  The function finds circles in a grayscale image using a modification of the Hough transform.
        ///  
        ///  Example: :
        ///  @include snippets/imgproc_HoughLinesCircles.cpp
        ///  
        ///  @note Usually the function detects the centers of circles well. However, it may fail to find correct
        ///  radii. You can assist to the function by specifying the radius range ( minRadius and maxRadius ) if
        ///  you know it. Or, in the case of #HOUGH_GRADIENT method you may set maxRadius to a negative number
        ///  to return centers only without radius search, and find the correct radius using an additional procedure.
        ///  
        ///  It also helps to smooth image a bit unless it's already soft. For example,
        ///  GaussianBlur() with 7x7 kernel and 1.5x1.5 sigma or similar blurring may help.
        /// </remarks>
        /// <param name="image">
        /// 8-bit, single-channel, grayscale input image.
        /// </param>
        /// <param name="circles">
        /// Output vector of found circles. Each vector is encoded as  3 or 4 element
        ///  floating-point vector \f$(x, y, radius)\f$ or \f$(x, y, radius, votes)\f$ .
        /// </param>
        /// <param name="method">
        /// Detection method, see #HoughModes. The available methods are #HOUGH_GRADIENT and #HOUGH_GRADIENT_ALT.
        /// </param>
        /// <param name="dp">
        /// Inverse ratio of the accumulator resolution to the image resolution. For example, if
        ///  dp=1 , the accumulator has the same resolution as the input image. If dp=2 , the accumulator has
        ///  half as big width and height. For #HOUGH_GRADIENT_ALT the recommended value is dp=1.5,
        ///  unless some small very circles need to be detected.
        /// </param>
        /// <param name="minDist">
        /// Minimum distance between the centers of the detected circles. If the parameter is
        ///  too small, multiple neighbor circles may be falsely detected in addition to a true one. If it is
        ///  too large, some circles may be missed.
        /// </param>
        /// <param name="param1">
        /// First method-specific parameter. In case of #HOUGH_GRADIENT and #HOUGH_GRADIENT_ALT,
        ///  it is the higher threshold of the two passed to the Canny edge detector (the lower one is twice smaller).
        ///  Note that #HOUGH_GRADIENT_ALT uses #Scharr algorithm to compute image derivatives, so the threshold value
        ///  should normally be higher, such as 300 or normally exposed and contrasty images.
        /// </param>
        /// <param name="param2">
        /// Second method-specific parameter. In case of #HOUGH_GRADIENT, it is the
        ///  accumulator threshold for the circle centers at the detection stage. The smaller it is, the more
        ///  false circles may be detected. Circles, corresponding to the larger accumulator values, will be
        ///  returned first. In the case of #HOUGH_GRADIENT_ALT algorithm, this is the circle "perfectness" measure.
        ///  The closer it to 1, the better shaped circles algorithm selects. In most cases 0.9 should be fine.
        ///  If you want get better detection of small circles, you may decrease it to 0.85, 0.8 or even less.
        ///  But then also try to limit the search range [minRadius, maxRadius] to avoid many false circles.
        /// </param>
        /// <param name="minRadius">
        /// Minimum circle radius.
        /// </param>
        /// <param name="maxRadius">
        /// Maximum circle radius. If &lt;= 0, uses the maximum image dimension. If &lt; 0, #HOUGH_GRADIENT returns
        ///  centers without finding the radius. #HOUGH_GRADIENT_ALT always computes circle radiuses.
        /// </param>
        /// <remarks>
        ///  @sa fitEllipse, minEnclosingCircle
        /// </remarks>
        public static void HoughCircles(Mat image, Mat circles, int method, double dp, double minDist)
        {
            image?.ThrowIfDisposed();
            circles?.ThrowIfDisposed();

            imgproc_Imgproc_HoughCircles_14(image._nativeObj, circles._nativeObj, method, dp, minDist);

        }

        //
        // C++:  void cv::erode(Mat src, Mat& dst, Mat kernel, Point anchor = Point(-1,-1), int iterations = 1, int borderType = BORDER_CONSTANT, Scalar borderValue = morphologyDefaultBorderValue())
        //

        /// <summary>
        ///  Erodes an image by using a specific structuring element.
        /// </summary>
        /// <remarks>
        ///  The function erodes the source image using the specified structuring element that determines the
        ///  shape of a pixel neighborhood over which the minimum is taken:
        ///  
        ///  \f[\texttt{dst} (x,y) =  \min _{(x',y'):  \, \texttt{kernel} (x',y') \ne0 } \texttt{src} (x+x',y+y')\f]
        ///  
        ///  The function supports the in-place mode. Erosion can be applied several ( iterations ) times. In
        ///  case of multi-channel images, each channel is processed independently.
        /// </remarks>
        /// <param name="src">
        /// input image; the number of channels can be arbitrary, but the depth should be one of
        ///  CV_8U, CV_16U, CV_16S, CV_32F or CV_64F.
        /// </param>
        /// <param name="dst">
        /// output image of the same size and type as src.
        /// </param>
        /// <param name="kernel">
        /// structuring element used for erosion; if `kernel=Mat()`, a `3 x 3` rectangular
        ///  structuring element is used. Kernel can be created using #getStructuringElement.
        /// </param>
        /// <param name="anchor">
        /// position of the anchor within the element; default value (-1, -1) means that the
        ///  anchor is at the element center.
        /// </param>
        /// <param name="iterations">
        /// number of times erosion is applied.
        /// </param>
        /// <param name="borderType">
        /// pixel extrapolation method, see #BorderTypes. #BORDER_WRAP is not supported.
        /// </param>
        /// <param name="borderValue">
        /// border value in case of a constant border
        ///  @sa  dilate, morphologyEx, getStructuringElement
        /// </param>
        public static void erode(Mat src, Mat dst, Mat kernel, Point anchor, int iterations, int borderType, Scalar borderValue)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            kernel?.ThrowIfDisposed();

            imgproc_Imgproc_erode_10(src._nativeObj, dst._nativeObj, kernel._nativeObj, anchor.x, anchor.y, iterations, borderType, borderValue.val[0], borderValue.val[1], borderValue.val[2], borderValue.val[3]);

        }

        /// <summary>
        ///  Erodes an image by using a specific structuring element.
        /// </summary>
        /// <remarks>
        ///  The function erodes the source image using the specified structuring element that determines the
        ///  shape of a pixel neighborhood over which the minimum is taken:
        ///  
        ///  \f[\texttt{dst} (x,y) =  \min _{(x',y'):  \, \texttt{kernel} (x',y') \ne0 } \texttt{src} (x+x',y+y')\f]
        ///  
        ///  The function supports the in-place mode. Erosion can be applied several ( iterations ) times. In
        ///  case of multi-channel images, each channel is processed independently.
        /// </remarks>
        /// <param name="src">
        /// input image; the number of channels can be arbitrary, but the depth should be one of
        ///  CV_8U, CV_16U, CV_16S, CV_32F or CV_64F.
        /// </param>
        /// <param name="dst">
        /// output image of the same size and type as src.
        /// </param>
        /// <param name="kernel">
        /// structuring element used for erosion; if `kernel=Mat()`, a `3 x 3` rectangular
        ///  structuring element is used. Kernel can be created using #getStructuringElement.
        /// </param>
        /// <param name="anchor">
        /// position of the anchor within the element; default value (-1, -1) means that the
        ///  anchor is at the element center.
        /// </param>
        /// <param name="iterations">
        /// number of times erosion is applied.
        /// </param>
        /// <param name="borderType">
        /// pixel extrapolation method, see #BorderTypes. #BORDER_WRAP is not supported.
        /// </param>
        /// <param name="borderValue">
        /// border value in case of a constant border
        ///  @sa  dilate, morphologyEx, getStructuringElement
        /// </param>
        public static void erode(Mat src, Mat dst, Mat kernel, Point anchor, int iterations, int borderType)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            kernel?.ThrowIfDisposed();

            imgproc_Imgproc_erode_11(src._nativeObj, dst._nativeObj, kernel._nativeObj, anchor.x, anchor.y, iterations, borderType);

        }

        /// <summary>
        ///  Erodes an image by using a specific structuring element.
        /// </summary>
        /// <remarks>
        ///  The function erodes the source image using the specified structuring element that determines the
        ///  shape of a pixel neighborhood over which the minimum is taken:
        ///  
        ///  \f[\texttt{dst} (x,y) =  \min _{(x',y'):  \, \texttt{kernel} (x',y') \ne0 } \texttt{src} (x+x',y+y')\f]
        ///  
        ///  The function supports the in-place mode. Erosion can be applied several ( iterations ) times. In
        ///  case of multi-channel images, each channel is processed independently.
        /// </remarks>
        /// <param name="src">
        /// input image; the number of channels can be arbitrary, but the depth should be one of
        ///  CV_8U, CV_16U, CV_16S, CV_32F or CV_64F.
        /// </param>
        /// <param name="dst">
        /// output image of the same size and type as src.
        /// </param>
        /// <param name="kernel">
        /// structuring element used for erosion; if `kernel=Mat()`, a `3 x 3` rectangular
        ///  structuring element is used. Kernel can be created using #getStructuringElement.
        /// </param>
        /// <param name="anchor">
        /// position of the anchor within the element; default value (-1, -1) means that the
        ///  anchor is at the element center.
        /// </param>
        /// <param name="iterations">
        /// number of times erosion is applied.
        /// </param>
        /// <param name="borderType">
        /// pixel extrapolation method, see #BorderTypes. #BORDER_WRAP is not supported.
        /// </param>
        /// <param name="borderValue">
        /// border value in case of a constant border
        ///  @sa  dilate, morphologyEx, getStructuringElement
        /// </param>
        public static void erode(Mat src, Mat dst, Mat kernel, Point anchor, int iterations)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            kernel?.ThrowIfDisposed();

            imgproc_Imgproc_erode_12(src._nativeObj, dst._nativeObj, kernel._nativeObj, anchor.x, anchor.y, iterations);

        }

        /// <summary>
        ///  Erodes an image by using a specific structuring element.
        /// </summary>
        /// <remarks>
        ///  The function erodes the source image using the specified structuring element that determines the
        ///  shape of a pixel neighborhood over which the minimum is taken:
        ///  
        ///  \f[\texttt{dst} (x,y) =  \min _{(x',y'):  \, \texttt{kernel} (x',y') \ne0 } \texttt{src} (x+x',y+y')\f]
        ///  
        ///  The function supports the in-place mode. Erosion can be applied several ( iterations ) times. In
        ///  case of multi-channel images, each channel is processed independently.
        /// </remarks>
        /// <param name="src">
        /// input image; the number of channels can be arbitrary, but the depth should be one of
        ///  CV_8U, CV_16U, CV_16S, CV_32F or CV_64F.
        /// </param>
        /// <param name="dst">
        /// output image of the same size and type as src.
        /// </param>
        /// <param name="kernel">
        /// structuring element used for erosion; if `kernel=Mat()`, a `3 x 3` rectangular
        ///  structuring element is used. Kernel can be created using #getStructuringElement.
        /// </param>
        /// <param name="anchor">
        /// position of the anchor within the element; default value (-1, -1) means that the
        ///  anchor is at the element center.
        /// </param>
        /// <param name="iterations">
        /// number of times erosion is applied.
        /// </param>
        /// <param name="borderType">
        /// pixel extrapolation method, see #BorderTypes. #BORDER_WRAP is not supported.
        /// </param>
        /// <param name="borderValue">
        /// border value in case of a constant border
        ///  @sa  dilate, morphologyEx, getStructuringElement
        /// </param>
        public static void erode(Mat src, Mat dst, Mat kernel, Point anchor)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            kernel?.ThrowIfDisposed();

            imgproc_Imgproc_erode_13(src._nativeObj, dst._nativeObj, kernel._nativeObj, anchor.x, anchor.y);

        }

        /// <summary>
        ///  Erodes an image by using a specific structuring element.
        /// </summary>
        /// <remarks>
        ///  The function erodes the source image using the specified structuring element that determines the
        ///  shape of a pixel neighborhood over which the minimum is taken:
        ///  
        ///  \f[\texttt{dst} (x,y) =  \min _{(x',y'):  \, \texttt{kernel} (x',y') \ne0 } \texttt{src} (x+x',y+y')\f]
        ///  
        ///  The function supports the in-place mode. Erosion can be applied several ( iterations ) times. In
        ///  case of multi-channel images, each channel is processed independently.
        /// </remarks>
        /// <param name="src">
        /// input image; the number of channels can be arbitrary, but the depth should be one of
        ///  CV_8U, CV_16U, CV_16S, CV_32F or CV_64F.
        /// </param>
        /// <param name="dst">
        /// output image of the same size and type as src.
        /// </param>
        /// <param name="kernel">
        /// structuring element used for erosion; if `kernel=Mat()`, a `3 x 3` rectangular
        ///  structuring element is used. Kernel can be created using #getStructuringElement.
        /// </param>
        /// <param name="anchor">
        /// position of the anchor within the element; default value (-1, -1) means that the
        ///  anchor is at the element center.
        /// </param>
        /// <param name="iterations">
        /// number of times erosion is applied.
        /// </param>
        /// <param name="borderType">
        /// pixel extrapolation method, see #BorderTypes. #BORDER_WRAP is not supported.
        /// </param>
        /// <param name="borderValue">
        /// border value in case of a constant border
        ///  @sa  dilate, morphologyEx, getStructuringElement
        /// </param>
        public static void erode(Mat src, Mat dst, Mat kernel)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            kernel?.ThrowIfDisposed();

            imgproc_Imgproc_erode_14(src._nativeObj, dst._nativeObj, kernel._nativeObj);

        }

        //
        // C++:  void cv::dilate(Mat src, Mat& dst, Mat kernel, Point anchor = Point(-1,-1), int iterations = 1, int borderType = BORDER_CONSTANT, Scalar borderValue = morphologyDefaultBorderValue())
        //

        /// <summary>
        ///  Dilates an image by using a specific structuring element.
        /// </summary>
        /// <remarks>
        ///  The function dilates the source image using the specified structuring element that determines the
        ///  shape of a pixel neighborhood over which the maximum is taken:
        ///  \f[\texttt{dst} (x,y) =  \max _{(x',y'):  \, \texttt{kernel} (x',y') \ne0 } \texttt{src} (x+x',y+y')\f]
        ///  
        ///  The function supports the in-place mode. Dilation can be applied several ( iterations ) times. In
        ///  case of multi-channel images, each channel is processed independently.
        /// </remarks>
        /// <param name="src">
        /// input image; the number of channels can be arbitrary, but the depth should be one of
        ///  CV_8U, CV_16U, CV_16S, CV_32F or CV_64F.
        /// </param>
        /// <param name="dst">
        /// output image of the same size and type as src.
        /// </param>
        /// <param name="kernel">
        /// structuring element used for dilation; if `kernel=Mat()`, a `3 x 3` rectangular
        ///  structuring element is used. Kernel can be created using #getStructuringElement
        /// </param>
        /// <param name="anchor">
        /// position of the anchor within the element; default value (-1, -1) means that the
        ///  anchor is at the element center.
        /// </param>
        /// <param name="iterations">
        /// number of times dilation is applied.
        /// </param>
        /// <param name="borderType">
        /// pixel extrapolation method, see #BorderTypes. #BORDER_WRAP is not supported.
        /// </param>
        /// <param name="borderValue">
        /// border value in case of a constant border
        ///  @sa  erode, morphologyEx, getStructuringElement
        /// </param>
        public static void dilate(Mat src, Mat dst, Mat kernel, Point anchor, int iterations, int borderType, Scalar borderValue)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            kernel?.ThrowIfDisposed();

            imgproc_Imgproc_dilate_10(src._nativeObj, dst._nativeObj, kernel._nativeObj, anchor.x, anchor.y, iterations, borderType, borderValue.val[0], borderValue.val[1], borderValue.val[2], borderValue.val[3]);

        }

        /// <summary>
        ///  Dilates an image by using a specific structuring element.
        /// </summary>
        /// <remarks>
        ///  The function dilates the source image using the specified structuring element that determines the
        ///  shape of a pixel neighborhood over which the maximum is taken:
        ///  \f[\texttt{dst} (x,y) =  \max _{(x',y'):  \, \texttt{kernel} (x',y') \ne0 } \texttt{src} (x+x',y+y')\f]
        ///  
        ///  The function supports the in-place mode. Dilation can be applied several ( iterations ) times. In
        ///  case of multi-channel images, each channel is processed independently.
        /// </remarks>
        /// <param name="src">
        /// input image; the number of channels can be arbitrary, but the depth should be one of
        ///  CV_8U, CV_16U, CV_16S, CV_32F or CV_64F.
        /// </param>
        /// <param name="dst">
        /// output image of the same size and type as src.
        /// </param>
        /// <param name="kernel">
        /// structuring element used for dilation; if `kernel=Mat()`, a `3 x 3` rectangular
        ///  structuring element is used. Kernel can be created using #getStructuringElement
        /// </param>
        /// <param name="anchor">
        /// position of the anchor within the element; default value (-1, -1) means that the
        ///  anchor is at the element center.
        /// </param>
        /// <param name="iterations">
        /// number of times dilation is applied.
        /// </param>
        /// <param name="borderType">
        /// pixel extrapolation method, see #BorderTypes. #BORDER_WRAP is not supported.
        /// </param>
        /// <param name="borderValue">
        /// border value in case of a constant border
        ///  @sa  erode, morphologyEx, getStructuringElement
        /// </param>
        public static void dilate(Mat src, Mat dst, Mat kernel, Point anchor, int iterations, int borderType)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            kernel?.ThrowIfDisposed();

            imgproc_Imgproc_dilate_11(src._nativeObj, dst._nativeObj, kernel._nativeObj, anchor.x, anchor.y, iterations, borderType);

        }

        /// <summary>
        ///  Dilates an image by using a specific structuring element.
        /// </summary>
        /// <remarks>
        ///  The function dilates the source image using the specified structuring element that determines the
        ///  shape of a pixel neighborhood over which the maximum is taken:
        ///  \f[\texttt{dst} (x,y) =  \max _{(x',y'):  \, \texttt{kernel} (x',y') \ne0 } \texttt{src} (x+x',y+y')\f]
        ///  
        ///  The function supports the in-place mode. Dilation can be applied several ( iterations ) times. In
        ///  case of multi-channel images, each channel is processed independently.
        /// </remarks>
        /// <param name="src">
        /// input image; the number of channels can be arbitrary, but the depth should be one of
        ///  CV_8U, CV_16U, CV_16S, CV_32F or CV_64F.
        /// </param>
        /// <param name="dst">
        /// output image of the same size and type as src.
        /// </param>
        /// <param name="kernel">
        /// structuring element used for dilation; if `kernel=Mat()`, a `3 x 3` rectangular
        ///  structuring element is used. Kernel can be created using #getStructuringElement
        /// </param>
        /// <param name="anchor">
        /// position of the anchor within the element; default value (-1, -1) means that the
        ///  anchor is at the element center.
        /// </param>
        /// <param name="iterations">
        /// number of times dilation is applied.
        /// </param>
        /// <param name="borderType">
        /// pixel extrapolation method, see #BorderTypes. #BORDER_WRAP is not supported.
        /// </param>
        /// <param name="borderValue">
        /// border value in case of a constant border
        ///  @sa  erode, morphologyEx, getStructuringElement
        /// </param>
        public static void dilate(Mat src, Mat dst, Mat kernel, Point anchor, int iterations)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            kernel?.ThrowIfDisposed();

            imgproc_Imgproc_dilate_12(src._nativeObj, dst._nativeObj, kernel._nativeObj, anchor.x, anchor.y, iterations);

        }

        /// <summary>
        ///  Dilates an image by using a specific structuring element.
        /// </summary>
        /// <remarks>
        ///  The function dilates the source image using the specified structuring element that determines the
        ///  shape of a pixel neighborhood over which the maximum is taken:
        ///  \f[\texttt{dst} (x,y) =  \max _{(x',y'):  \, \texttt{kernel} (x',y') \ne0 } \texttt{src} (x+x',y+y')\f]
        ///  
        ///  The function supports the in-place mode. Dilation can be applied several ( iterations ) times. In
        ///  case of multi-channel images, each channel is processed independently.
        /// </remarks>
        /// <param name="src">
        /// input image; the number of channels can be arbitrary, but the depth should be one of
        ///  CV_8U, CV_16U, CV_16S, CV_32F or CV_64F.
        /// </param>
        /// <param name="dst">
        /// output image of the same size and type as src.
        /// </param>
        /// <param name="kernel">
        /// structuring element used for dilation; if `kernel=Mat()`, a `3 x 3` rectangular
        ///  structuring element is used. Kernel can be created using #getStructuringElement
        /// </param>
        /// <param name="anchor">
        /// position of the anchor within the element; default value (-1, -1) means that the
        ///  anchor is at the element center.
        /// </param>
        /// <param name="iterations">
        /// number of times dilation is applied.
        /// </param>
        /// <param name="borderType">
        /// pixel extrapolation method, see #BorderTypes. #BORDER_WRAP is not supported.
        /// </param>
        /// <param name="borderValue">
        /// border value in case of a constant border
        ///  @sa  erode, morphologyEx, getStructuringElement
        /// </param>
        public static void dilate(Mat src, Mat dst, Mat kernel, Point anchor)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            kernel?.ThrowIfDisposed();

            imgproc_Imgproc_dilate_13(src._nativeObj, dst._nativeObj, kernel._nativeObj, anchor.x, anchor.y);

        }

        /// <summary>
        ///  Dilates an image by using a specific structuring element.
        /// </summary>
        /// <remarks>
        ///  The function dilates the source image using the specified structuring element that determines the
        ///  shape of a pixel neighborhood over which the maximum is taken:
        ///  \f[\texttt{dst} (x,y) =  \max _{(x',y'):  \, \texttt{kernel} (x',y') \ne0 } \texttt{src} (x+x',y+y')\f]
        ///  
        ///  The function supports the in-place mode. Dilation can be applied several ( iterations ) times. In
        ///  case of multi-channel images, each channel is processed independently.
        /// </remarks>
        /// <param name="src">
        /// input image; the number of channels can be arbitrary, but the depth should be one of
        ///  CV_8U, CV_16U, CV_16S, CV_32F or CV_64F.
        /// </param>
        /// <param name="dst">
        /// output image of the same size and type as src.
        /// </param>
        /// <param name="kernel">
        /// structuring element used for dilation; if `kernel=Mat()`, a `3 x 3` rectangular
        ///  structuring element is used. Kernel can be created using #getStructuringElement
        /// </param>
        /// <param name="anchor">
        /// position of the anchor within the element; default value (-1, -1) means that the
        ///  anchor is at the element center.
        /// </param>
        /// <param name="iterations">
        /// number of times dilation is applied.
        /// </param>
        /// <param name="borderType">
        /// pixel extrapolation method, see #BorderTypes. #BORDER_WRAP is not supported.
        /// </param>
        /// <param name="borderValue">
        /// border value in case of a constant border
        ///  @sa  erode, morphologyEx, getStructuringElement
        /// </param>
        public static void dilate(Mat src, Mat dst, Mat kernel)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            kernel?.ThrowIfDisposed();

            imgproc_Imgproc_dilate_14(src._nativeObj, dst._nativeObj, kernel._nativeObj);

        }

        //
        // C++:  void cv::morphologyEx(Mat src, Mat& dst, int op, Mat kernel, Point anchor = Point(-1,-1), int iterations = 1, int borderType = BORDER_CONSTANT, Scalar borderValue = morphologyDefaultBorderValue())
        //

        /// <summary>
        ///  Performs advanced morphological transformations.
        /// </summary>
        /// <remarks>
        ///  The function cv::morphologyEx can perform advanced morphological transformations using an erosion and dilation as
        ///  basic operations.
        ///  
        ///  Any of the operations can be done in-place. In case of multi-channel images, each channel is
        ///  processed independently.
        /// </remarks>
        /// <param name="src">
        /// Source image. The number of channels can be arbitrary. The depth should be one of
        ///  CV_8U, CV_16U, CV_16S, CV_32F or CV_64F.
        /// </param>
        /// <param name="dst">
        /// Destination image of the same size and type as source image.
        /// </param>
        /// <param name="op">
        /// Type of a morphological operation, see #MorphTypes
        /// </param>
        /// <param name="kernel">
        /// Structuring element. It can be created using #getStructuringElement.
        /// </param>
        /// <param name="anchor">
        /// Anchor position with the kernel. Negative values mean that the anchor is at the
        ///  kernel center.
        /// </param>
        /// <param name="iterations">
        /// Number of times erosion and dilation are applied.
        /// </param>
        /// <param name="borderType">
        /// Pixel extrapolation method, see #BorderTypes. #BORDER_WRAP is not supported.
        /// </param>
        /// <param name="borderValue">
        /// Border value in case of a constant border. The default value has a special
        ///  meaning.
        ///  @sa  dilate, erode, getStructuringElement
        ///  @note The number of iterations is the number of times erosion or dilatation operation will be applied.
        ///  For instance, an opening operation (#MORPH_OPEN) with two iterations is equivalent to apply
        ///  successively: erode -&gt; erode -&gt; dilate -&gt; dilate (and not erode -&gt; dilate -&gt; erode -&gt; dilate).
        /// </param>
        public static void morphologyEx(Mat src, Mat dst, int op, Mat kernel, Point anchor, int iterations, int borderType, Scalar borderValue)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            kernel?.ThrowIfDisposed();

            imgproc_Imgproc_morphologyEx_10(src._nativeObj, dst._nativeObj, op, kernel._nativeObj, anchor.x, anchor.y, iterations, borderType, borderValue.val[0], borderValue.val[1], borderValue.val[2], borderValue.val[3]);

        }

        /// <summary>
        ///  Performs advanced morphological transformations.
        /// </summary>
        /// <remarks>
        ///  The function cv::morphologyEx can perform advanced morphological transformations using an erosion and dilation as
        ///  basic operations.
        ///  
        ///  Any of the operations can be done in-place. In case of multi-channel images, each channel is
        ///  processed independently.
        /// </remarks>
        /// <param name="src">
        /// Source image. The number of channels can be arbitrary. The depth should be one of
        ///  CV_8U, CV_16U, CV_16S, CV_32F or CV_64F.
        /// </param>
        /// <param name="dst">
        /// Destination image of the same size and type as source image.
        /// </param>
        /// <param name="op">
        /// Type of a morphological operation, see #MorphTypes
        /// </param>
        /// <param name="kernel">
        /// Structuring element. It can be created using #getStructuringElement.
        /// </param>
        /// <param name="anchor">
        /// Anchor position with the kernel. Negative values mean that the anchor is at the
        ///  kernel center.
        /// </param>
        /// <param name="iterations">
        /// Number of times erosion and dilation are applied.
        /// </param>
        /// <param name="borderType">
        /// Pixel extrapolation method, see #BorderTypes. #BORDER_WRAP is not supported.
        /// </param>
        /// <param name="borderValue">
        /// Border value in case of a constant border. The default value has a special
        ///  meaning.
        ///  @sa  dilate, erode, getStructuringElement
        ///  @note The number of iterations is the number of times erosion or dilatation operation will be applied.
        ///  For instance, an opening operation (#MORPH_OPEN) with two iterations is equivalent to apply
        ///  successively: erode -&gt; erode -&gt; dilate -&gt; dilate (and not erode -&gt; dilate -&gt; erode -&gt; dilate).
        /// </param>
        public static void morphologyEx(Mat src, Mat dst, int op, Mat kernel, Point anchor, int iterations, int borderType)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            kernel?.ThrowIfDisposed();

            imgproc_Imgproc_morphologyEx_11(src._nativeObj, dst._nativeObj, op, kernel._nativeObj, anchor.x, anchor.y, iterations, borderType);

        }

        /// <summary>
        ///  Performs advanced morphological transformations.
        /// </summary>
        /// <remarks>
        ///  The function cv::morphologyEx can perform advanced morphological transformations using an erosion and dilation as
        ///  basic operations.
        ///  
        ///  Any of the operations can be done in-place. In case of multi-channel images, each channel is
        ///  processed independently.
        /// </remarks>
        /// <param name="src">
        /// Source image. The number of channels can be arbitrary. The depth should be one of
        ///  CV_8U, CV_16U, CV_16S, CV_32F or CV_64F.
        /// </param>
        /// <param name="dst">
        /// Destination image of the same size and type as source image.
        /// </param>
        /// <param name="op">
        /// Type of a morphological operation, see #MorphTypes
        /// </param>
        /// <param name="kernel">
        /// Structuring element. It can be created using #getStructuringElement.
        /// </param>
        /// <param name="anchor">
        /// Anchor position with the kernel. Negative values mean that the anchor is at the
        ///  kernel center.
        /// </param>
        /// <param name="iterations">
        /// Number of times erosion and dilation are applied.
        /// </param>
        /// <param name="borderType">
        /// Pixel extrapolation method, see #BorderTypes. #BORDER_WRAP is not supported.
        /// </param>
        /// <param name="borderValue">
        /// Border value in case of a constant border. The default value has a special
        ///  meaning.
        ///  @sa  dilate, erode, getStructuringElement
        ///  @note The number of iterations is the number of times erosion or dilatation operation will be applied.
        ///  For instance, an opening operation (#MORPH_OPEN) with two iterations is equivalent to apply
        ///  successively: erode -&gt; erode -&gt; dilate -&gt; dilate (and not erode -&gt; dilate -&gt; erode -&gt; dilate).
        /// </param>
        public static void morphologyEx(Mat src, Mat dst, int op, Mat kernel, Point anchor, int iterations)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            kernel?.ThrowIfDisposed();

            imgproc_Imgproc_morphologyEx_12(src._nativeObj, dst._nativeObj, op, kernel._nativeObj, anchor.x, anchor.y, iterations);

        }

        /// <summary>
        ///  Performs advanced morphological transformations.
        /// </summary>
        /// <remarks>
        ///  The function cv::morphologyEx can perform advanced morphological transformations using an erosion and dilation as
        ///  basic operations.
        ///  
        ///  Any of the operations can be done in-place. In case of multi-channel images, each channel is
        ///  processed independently.
        /// </remarks>
        /// <param name="src">
        /// Source image. The number of channels can be arbitrary. The depth should be one of
        ///  CV_8U, CV_16U, CV_16S, CV_32F or CV_64F.
        /// </param>
        /// <param name="dst">
        /// Destination image of the same size and type as source image.
        /// </param>
        /// <param name="op">
        /// Type of a morphological operation, see #MorphTypes
        /// </param>
        /// <param name="kernel">
        /// Structuring element. It can be created using #getStructuringElement.
        /// </param>
        /// <param name="anchor">
        /// Anchor position with the kernel. Negative values mean that the anchor is at the
        ///  kernel center.
        /// </param>
        /// <param name="iterations">
        /// Number of times erosion and dilation are applied.
        /// </param>
        /// <param name="borderType">
        /// Pixel extrapolation method, see #BorderTypes. #BORDER_WRAP is not supported.
        /// </param>
        /// <param name="borderValue">
        /// Border value in case of a constant border. The default value has a special
        ///  meaning.
        ///  @sa  dilate, erode, getStructuringElement
        ///  @note The number of iterations is the number of times erosion or dilatation operation will be applied.
        ///  For instance, an opening operation (#MORPH_OPEN) with two iterations is equivalent to apply
        ///  successively: erode -&gt; erode -&gt; dilate -&gt; dilate (and not erode -&gt; dilate -&gt; erode -&gt; dilate).
        /// </param>
        public static void morphologyEx(Mat src, Mat dst, int op, Mat kernel, Point anchor)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            kernel?.ThrowIfDisposed();

            imgproc_Imgproc_morphologyEx_13(src._nativeObj, dst._nativeObj, op, kernel._nativeObj, anchor.x, anchor.y);

        }

        /// <summary>
        ///  Performs advanced morphological transformations.
        /// </summary>
        /// <remarks>
        ///  The function cv::morphologyEx can perform advanced morphological transformations using an erosion and dilation as
        ///  basic operations.
        ///  
        ///  Any of the operations can be done in-place. In case of multi-channel images, each channel is
        ///  processed independently.
        /// </remarks>
        /// <param name="src">
        /// Source image. The number of channels can be arbitrary. The depth should be one of
        ///  CV_8U, CV_16U, CV_16S, CV_32F or CV_64F.
        /// </param>
        /// <param name="dst">
        /// Destination image of the same size and type as source image.
        /// </param>
        /// <param name="op">
        /// Type of a morphological operation, see #MorphTypes
        /// </param>
        /// <param name="kernel">
        /// Structuring element. It can be created using #getStructuringElement.
        /// </param>
        /// <param name="anchor">
        /// Anchor position with the kernel. Negative values mean that the anchor is at the
        ///  kernel center.
        /// </param>
        /// <param name="iterations">
        /// Number of times erosion and dilation are applied.
        /// </param>
        /// <param name="borderType">
        /// Pixel extrapolation method, see #BorderTypes. #BORDER_WRAP is not supported.
        /// </param>
        /// <param name="borderValue">
        /// Border value in case of a constant border. The default value has a special
        ///  meaning.
        ///  @sa  dilate, erode, getStructuringElement
        ///  @note The number of iterations is the number of times erosion or dilatation operation will be applied.
        ///  For instance, an opening operation (#MORPH_OPEN) with two iterations is equivalent to apply
        ///  successively: erode -&gt; erode -&gt; dilate -&gt; dilate (and not erode -&gt; dilate -&gt; erode -&gt; dilate).
        /// </param>
        public static void morphologyEx(Mat src, Mat dst, int op, Mat kernel)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            kernel?.ThrowIfDisposed();

            imgproc_Imgproc_morphologyEx_14(src._nativeObj, dst._nativeObj, op, kernel._nativeObj);

        }

        //
        // C++:  void cv::resize(Mat src, Mat& dst, Size dsize, double fx = 0, double fy = 0, int interpolation = INTER_LINEAR)
        //

        /// <summary>
        ///  Resizes an image.
        /// </summary>
        /// <remarks>
        ///  The function resize resizes the image src down to or up to the specified size. Note that the
        ///  initial dst type or size are not taken into account. Instead, the size and type are derived from
        ///  the `src`,`dsize`,`fx`, and `fy`. If you want to resize src so that it fits the pre-created dst,
        ///  you may call the function as follows:
        /// </remarks>
        /// <code language="c++">
        ///      // explicitly specify dsize=dst.size(); fx and fy will be computed from that.
        ///      resize(src, dst, dst.size(), 0, 0, interpolation);
        /// </code>
        /// <remarks>
        ///  If you want to decimate the image by factor of 2 in each direction, you can call the function this
        ///  way:
        /// </remarks>
        /// <code language="c++">
        ///      // specify fx and fy and let the function compute the destination image size.
        ///      resize(src, dst, Size(), 0.5, 0.5, interpolation);
        /// </code>
        /// <remarks>
        ///  To shrink an image, it will generally look best with #INTER_AREA interpolation, whereas to
        ///  enlarge an image, it will generally look best with #INTER_CUBIC (slow) or #INTER_LINEAR
        ///  (faster but still looks OK).
        /// </remarks>
        /// <param name="src">
        /// input image.
        /// </param>
        /// <param name="dst">
        /// output image; it has the size dsize (when it is non-zero) or the size computed from
        ///  src.size(), fx, and fy; the type of dst is the same as of src.
        /// </param>
        /// <param name="dsize">
        /// output image size; if it equals zero (`None` in Python), it is computed as:
        ///   \f[\texttt{dsize = Size(round(fx*src.cols), round(fy*src.rows))}\f]
        ///   Either dsize or both fx and fy must be non-zero.
        /// </param>
        /// <param name="fx">
        /// scale factor along the horizontal axis; when it equals 0, it is computed as
        ///  \f[\texttt{(double)dsize.width/src.cols}\f]
        /// </param>
        /// <param name="fy">
        /// scale factor along the vertical axis; when it equals 0, it is computed as
        ///  \f[\texttt{(double)dsize.height/src.rows}\f]
        /// </param>
        /// <param name="interpolation">
        /// interpolation method, see #InterpolationFlags
        /// </param>
        /// <remarks>
        ///  @sa  warpAffine, warpPerspective, remap
        /// </remarks>
        public static void resize(Mat src, Mat dst, Size dsize, double fx, double fy, int interpolation)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_resize_10(src._nativeObj, dst._nativeObj, dsize.width, dsize.height, fx, fy, interpolation);

        }

        /// <summary>
        ///  Resizes an image.
        /// </summary>
        /// <remarks>
        ///  The function resize resizes the image src down to or up to the specified size. Note that the
        ///  initial dst type or size are not taken into account. Instead, the size and type are derived from
        ///  the `src`,`dsize`,`fx`, and `fy`. If you want to resize src so that it fits the pre-created dst,
        ///  you may call the function as follows:
        /// </remarks>
        /// <code language="c++">
        ///      // explicitly specify dsize=dst.size(); fx and fy will be computed from that.
        ///      resize(src, dst, dst.size(), 0, 0, interpolation);
        /// </code>
        /// <remarks>
        ///  If you want to decimate the image by factor of 2 in each direction, you can call the function this
        ///  way:
        /// </remarks>
        /// <code language="c++">
        ///      // specify fx and fy and let the function compute the destination image size.
        ///      resize(src, dst, Size(), 0.5, 0.5, interpolation);
        /// </code>
        /// <remarks>
        ///  To shrink an image, it will generally look best with #INTER_AREA interpolation, whereas to
        ///  enlarge an image, it will generally look best with #INTER_CUBIC (slow) or #INTER_LINEAR
        ///  (faster but still looks OK).
        /// </remarks>
        /// <param name="src">
        /// input image.
        /// </param>
        /// <param name="dst">
        /// output image; it has the size dsize (when it is non-zero) or the size computed from
        ///  src.size(), fx, and fy; the type of dst is the same as of src.
        /// </param>
        /// <param name="dsize">
        /// output image size; if it equals zero (`None` in Python), it is computed as:
        ///   \f[\texttt{dsize = Size(round(fx*src.cols), round(fy*src.rows))}\f]
        ///   Either dsize or both fx and fy must be non-zero.
        /// </param>
        /// <param name="fx">
        /// scale factor along the horizontal axis; when it equals 0, it is computed as
        ///  \f[\texttt{(double)dsize.width/src.cols}\f]
        /// </param>
        /// <param name="fy">
        /// scale factor along the vertical axis; when it equals 0, it is computed as
        ///  \f[\texttt{(double)dsize.height/src.rows}\f]
        /// </param>
        /// <param name="interpolation">
        /// interpolation method, see #InterpolationFlags
        /// </param>
        /// <remarks>
        ///  @sa  warpAffine, warpPerspective, remap
        /// </remarks>
        public static void resize(Mat src, Mat dst, Size dsize, double fx, double fy)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_resize_11(src._nativeObj, dst._nativeObj, dsize.width, dsize.height, fx, fy);

        }

        /// <summary>
        ///  Resizes an image.
        /// </summary>
        /// <remarks>
        ///  The function resize resizes the image src down to or up to the specified size. Note that the
        ///  initial dst type or size are not taken into account. Instead, the size and type are derived from
        ///  the `src`,`dsize`,`fx`, and `fy`. If you want to resize src so that it fits the pre-created dst,
        ///  you may call the function as follows:
        /// </remarks>
        /// <code language="c++">
        ///      // explicitly specify dsize=dst.size(); fx and fy will be computed from that.
        ///      resize(src, dst, dst.size(), 0, 0, interpolation);
        /// </code>
        /// <remarks>
        ///  If you want to decimate the image by factor of 2 in each direction, you can call the function this
        ///  way:
        /// </remarks>
        /// <code language="c++">
        ///      // specify fx and fy and let the function compute the destination image size.
        ///      resize(src, dst, Size(), 0.5, 0.5, interpolation);
        /// </code>
        /// <remarks>
        ///  To shrink an image, it will generally look best with #INTER_AREA interpolation, whereas to
        ///  enlarge an image, it will generally look best with #INTER_CUBIC (slow) or #INTER_LINEAR
        ///  (faster but still looks OK).
        /// </remarks>
        /// <param name="src">
        /// input image.
        /// </param>
        /// <param name="dst">
        /// output image; it has the size dsize (when it is non-zero) or the size computed from
        ///  src.size(), fx, and fy; the type of dst is the same as of src.
        /// </param>
        /// <param name="dsize">
        /// output image size; if it equals zero (`None` in Python), it is computed as:
        ///   \f[\texttt{dsize = Size(round(fx*src.cols), round(fy*src.rows))}\f]
        ///   Either dsize or both fx and fy must be non-zero.
        /// </param>
        /// <param name="fx">
        /// scale factor along the horizontal axis; when it equals 0, it is computed as
        ///  \f[\texttt{(double)dsize.width/src.cols}\f]
        /// </param>
        /// <param name="fy">
        /// scale factor along the vertical axis; when it equals 0, it is computed as
        ///  \f[\texttt{(double)dsize.height/src.rows}\f]
        /// </param>
        /// <param name="interpolation">
        /// interpolation method, see #InterpolationFlags
        /// </param>
        /// <remarks>
        ///  @sa  warpAffine, warpPerspective, remap
        /// </remarks>
        public static void resize(Mat src, Mat dst, Size dsize, double fx)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_resize_12(src._nativeObj, dst._nativeObj, dsize.width, dsize.height, fx);

        }

        /// <summary>
        ///  Resizes an image.
        /// </summary>
        /// <remarks>
        ///  The function resize resizes the image src down to or up to the specified size. Note that the
        ///  initial dst type or size are not taken into account. Instead, the size and type are derived from
        ///  the `src`,`dsize`,`fx`, and `fy`. If you want to resize src so that it fits the pre-created dst,
        ///  you may call the function as follows:
        /// </remarks>
        /// <code language="c++">
        ///      // explicitly specify dsize=dst.size(); fx and fy will be computed from that.
        ///      resize(src, dst, dst.size(), 0, 0, interpolation);
        /// </code>
        /// <remarks>
        ///  If you want to decimate the image by factor of 2 in each direction, you can call the function this
        ///  way:
        /// </remarks>
        /// <code language="c++">
        ///      // specify fx and fy and let the function compute the destination image size.
        ///      resize(src, dst, Size(), 0.5, 0.5, interpolation);
        /// </code>
        /// <remarks>
        ///  To shrink an image, it will generally look best with #INTER_AREA interpolation, whereas to
        ///  enlarge an image, it will generally look best with #INTER_CUBIC (slow) or #INTER_LINEAR
        ///  (faster but still looks OK).
        /// </remarks>
        /// <param name="src">
        /// input image.
        /// </param>
        /// <param name="dst">
        /// output image; it has the size dsize (when it is non-zero) or the size computed from
        ///  src.size(), fx, and fy; the type of dst is the same as of src.
        /// </param>
        /// <param name="dsize">
        /// output image size; if it equals zero (`None` in Python), it is computed as:
        ///   \f[\texttt{dsize = Size(round(fx*src.cols), round(fy*src.rows))}\f]
        ///   Either dsize or both fx and fy must be non-zero.
        /// </param>
        /// <param name="fx">
        /// scale factor along the horizontal axis; when it equals 0, it is computed as
        ///  \f[\texttt{(double)dsize.width/src.cols}\f]
        /// </param>
        /// <param name="fy">
        /// scale factor along the vertical axis; when it equals 0, it is computed as
        ///  \f[\texttt{(double)dsize.height/src.rows}\f]
        /// </param>
        /// <param name="interpolation">
        /// interpolation method, see #InterpolationFlags
        /// </param>
        /// <remarks>
        ///  @sa  warpAffine, warpPerspective, remap
        /// </remarks>
        public static void resize(Mat src, Mat dst, Size dsize)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_resize_13(src._nativeObj, dst._nativeObj, dsize.width, dsize.height);

        }

        //
        // C++:  void cv::warpAffine(Mat src, Mat& dst, Mat M, Size dsize, int flags = INTER_LINEAR, int borderMode = BORDER_CONSTANT, Scalar borderValue = Scalar(), AlgorithmHint hint = cv::ALGO_HINT_DEFAULT)
        //

        /// <summary>
        ///  Applies an affine transformation to an image.
        /// </summary>
        /// <remarks>
        ///  The function warpAffine transforms the source image using the specified matrix:
        ///  
        ///  \f[\texttt{dst} (x,y) =  \texttt{src} ( \texttt{M} _{11} x +  \texttt{M} _{12} y +  \texttt{M} _{13}, \texttt{M} _{21} x +  \texttt{M} _{22} y +  \texttt{M} _{23})\f]
        ///  
        ///  when the flag #WARP_INVERSE_MAP is set. Otherwise, the transformation is first inverted
        ///  with #invertAffineTransform and then put in the formula above instead of M. The function cannot
        ///  operate in-place.
        /// </remarks>
        /// <param name="src">
        /// input image.
        /// </param>
        /// <param name="dst">
        /// output image that has the size dsize and the same type as src .
        /// </param>
        /// <param name="M">
        /// \f$2\times 3\f$ transformation matrix.
        /// </param>
        /// <param name="dsize">
        /// size of the output image.
        /// </param>
        /// <param name="flags">
        /// combination of interpolation methods (see #InterpolationFlags) and the optional
        ///  flag #WARP_INVERSE_MAP that means that M is the inverse transformation (
        ///  \f$\texttt{dst}\rightarrow\texttt{src}\f$ ).
        /// </param>
        /// <param name="borderMode">
        /// pixel extrapolation method (see #BorderTypes); when
        ///  borderMode=#BORDER_TRANSPARENT, it means that the pixels in the destination image corresponding to
        ///  the "outliers" in the source image are not modified by the function.
        /// </param>
        /// <param name="borderValue">
        /// value used in case of a constant border; by default, it is 0.
        /// </param>
        /// <param name="hint">
        /// Implementation modification flags. Set #ALGO_HINT_APPROX to use FP16 precision (if available)
        ///  for linear calculation for faster speed. See #AlgorithmHint.
        /// </param>
        /// <remarks>
        ///  @sa  warpPerspective, resize, remap, getRectSubPix, transform
        /// </remarks>
        public static void warpAffine(Mat src, Mat dst, Mat M, Size dsize, int flags, int borderMode, Scalar borderValue, int hint)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            M?.ThrowIfDisposed();

            imgproc_Imgproc_warpAffine_10(src._nativeObj, dst._nativeObj, M._nativeObj, dsize.width, dsize.height, flags, borderMode, borderValue.val[0], borderValue.val[1], borderValue.val[2], borderValue.val[3], hint);

        }

        /// <summary>
        ///  Applies an affine transformation to an image.
        /// </summary>
        /// <remarks>
        ///  The function warpAffine transforms the source image using the specified matrix:
        ///  
        ///  \f[\texttt{dst} (x,y) =  \texttt{src} ( \texttt{M} _{11} x +  \texttt{M} _{12} y +  \texttt{M} _{13}, \texttt{M} _{21} x +  \texttt{M} _{22} y +  \texttt{M} _{23})\f]
        ///  
        ///  when the flag #WARP_INVERSE_MAP is set. Otherwise, the transformation is first inverted
        ///  with #invertAffineTransform and then put in the formula above instead of M. The function cannot
        ///  operate in-place.
        /// </remarks>
        /// <param name="src">
        /// input image.
        /// </param>
        /// <param name="dst">
        /// output image that has the size dsize and the same type as src .
        /// </param>
        /// <param name="M">
        /// \f$2\times 3\f$ transformation matrix.
        /// </param>
        /// <param name="dsize">
        /// size of the output image.
        /// </param>
        /// <param name="flags">
        /// combination of interpolation methods (see #InterpolationFlags) and the optional
        ///  flag #WARP_INVERSE_MAP that means that M is the inverse transformation (
        ///  \f$\texttt{dst}\rightarrow\texttt{src}\f$ ).
        /// </param>
        /// <param name="borderMode">
        /// pixel extrapolation method (see #BorderTypes); when
        ///  borderMode=#BORDER_TRANSPARENT, it means that the pixels in the destination image corresponding to
        ///  the "outliers" in the source image are not modified by the function.
        /// </param>
        /// <param name="borderValue">
        /// value used in case of a constant border; by default, it is 0.
        /// </param>
        /// <param name="hint">
        /// Implementation modification flags. Set #ALGO_HINT_APPROX to use FP16 precision (if available)
        ///  for linear calculation for faster speed. See #AlgorithmHint.
        /// </param>
        /// <remarks>
        ///  @sa  warpPerspective, resize, remap, getRectSubPix, transform
        /// </remarks>
        public static void warpAffine(Mat src, Mat dst, Mat M, Size dsize, int flags, int borderMode, Scalar borderValue)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            M?.ThrowIfDisposed();

            imgproc_Imgproc_warpAffine_11(src._nativeObj, dst._nativeObj, M._nativeObj, dsize.width, dsize.height, flags, borderMode, borderValue.val[0], borderValue.val[1], borderValue.val[2], borderValue.val[3]);

        }

        /// <summary>
        ///  Applies an affine transformation to an image.
        /// </summary>
        /// <remarks>
        ///  The function warpAffine transforms the source image using the specified matrix:
        ///  
        ///  \f[\texttt{dst} (x,y) =  \texttt{src} ( \texttt{M} _{11} x +  \texttt{M} _{12} y +  \texttt{M} _{13}, \texttt{M} _{21} x +  \texttt{M} _{22} y +  \texttt{M} _{23})\f]
        ///  
        ///  when the flag #WARP_INVERSE_MAP is set. Otherwise, the transformation is first inverted
        ///  with #invertAffineTransform and then put in the formula above instead of M. The function cannot
        ///  operate in-place.
        /// </remarks>
        /// <param name="src">
        /// input image.
        /// </param>
        /// <param name="dst">
        /// output image that has the size dsize and the same type as src .
        /// </param>
        /// <param name="M">
        /// \f$2\times 3\f$ transformation matrix.
        /// </param>
        /// <param name="dsize">
        /// size of the output image.
        /// </param>
        /// <param name="flags">
        /// combination of interpolation methods (see #InterpolationFlags) and the optional
        ///  flag #WARP_INVERSE_MAP that means that M is the inverse transformation (
        ///  \f$\texttt{dst}\rightarrow\texttt{src}\f$ ).
        /// </param>
        /// <param name="borderMode">
        /// pixel extrapolation method (see #BorderTypes); when
        ///  borderMode=#BORDER_TRANSPARENT, it means that the pixels in the destination image corresponding to
        ///  the "outliers" in the source image are not modified by the function.
        /// </param>
        /// <param name="borderValue">
        /// value used in case of a constant border; by default, it is 0.
        /// </param>
        /// <param name="hint">
        /// Implementation modification flags. Set #ALGO_HINT_APPROX to use FP16 precision (if available)
        ///  for linear calculation for faster speed. See #AlgorithmHint.
        /// </param>
        /// <remarks>
        ///  @sa  warpPerspective, resize, remap, getRectSubPix, transform
        /// </remarks>
        public static void warpAffine(Mat src, Mat dst, Mat M, Size dsize, int flags, int borderMode)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            M?.ThrowIfDisposed();

            imgproc_Imgproc_warpAffine_12(src._nativeObj, dst._nativeObj, M._nativeObj, dsize.width, dsize.height, flags, borderMode);

        }

        /// <summary>
        ///  Applies an affine transformation to an image.
        /// </summary>
        /// <remarks>
        ///  The function warpAffine transforms the source image using the specified matrix:
        ///  
        ///  \f[\texttt{dst} (x,y) =  \texttt{src} ( \texttt{M} _{11} x +  \texttt{M} _{12} y +  \texttt{M} _{13}, \texttt{M} _{21} x +  \texttt{M} _{22} y +  \texttt{M} _{23})\f]
        ///  
        ///  when the flag #WARP_INVERSE_MAP is set. Otherwise, the transformation is first inverted
        ///  with #invertAffineTransform and then put in the formula above instead of M. The function cannot
        ///  operate in-place.
        /// </remarks>
        /// <param name="src">
        /// input image.
        /// </param>
        /// <param name="dst">
        /// output image that has the size dsize and the same type as src .
        /// </param>
        /// <param name="M">
        /// \f$2\times 3\f$ transformation matrix.
        /// </param>
        /// <param name="dsize">
        /// size of the output image.
        /// </param>
        /// <param name="flags">
        /// combination of interpolation methods (see #InterpolationFlags) and the optional
        ///  flag #WARP_INVERSE_MAP that means that M is the inverse transformation (
        ///  \f$\texttt{dst}\rightarrow\texttt{src}\f$ ).
        /// </param>
        /// <param name="borderMode">
        /// pixel extrapolation method (see #BorderTypes); when
        ///  borderMode=#BORDER_TRANSPARENT, it means that the pixels in the destination image corresponding to
        ///  the "outliers" in the source image are not modified by the function.
        /// </param>
        /// <param name="borderValue">
        /// value used in case of a constant border; by default, it is 0.
        /// </param>
        /// <param name="hint">
        /// Implementation modification flags. Set #ALGO_HINT_APPROX to use FP16 precision (if available)
        ///  for linear calculation for faster speed. See #AlgorithmHint.
        /// </param>
        /// <remarks>
        ///  @sa  warpPerspective, resize, remap, getRectSubPix, transform
        /// </remarks>
        public static void warpAffine(Mat src, Mat dst, Mat M, Size dsize, int flags)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            M?.ThrowIfDisposed();

            imgproc_Imgproc_warpAffine_13(src._nativeObj, dst._nativeObj, M._nativeObj, dsize.width, dsize.height, flags);

        }

        /// <summary>
        ///  Applies an affine transformation to an image.
        /// </summary>
        /// <remarks>
        ///  The function warpAffine transforms the source image using the specified matrix:
        ///  
        ///  \f[\texttt{dst} (x,y) =  \texttt{src} ( \texttt{M} _{11} x +  \texttt{M} _{12} y +  \texttt{M} _{13}, \texttt{M} _{21} x +  \texttt{M} _{22} y +  \texttt{M} _{23})\f]
        ///  
        ///  when the flag #WARP_INVERSE_MAP is set. Otherwise, the transformation is first inverted
        ///  with #invertAffineTransform and then put in the formula above instead of M. The function cannot
        ///  operate in-place.
        /// </remarks>
        /// <param name="src">
        /// input image.
        /// </param>
        /// <param name="dst">
        /// output image that has the size dsize and the same type as src .
        /// </param>
        /// <param name="M">
        /// \f$2\times 3\f$ transformation matrix.
        /// </param>
        /// <param name="dsize">
        /// size of the output image.
        /// </param>
        /// <param name="flags">
        /// combination of interpolation methods (see #InterpolationFlags) and the optional
        ///  flag #WARP_INVERSE_MAP that means that M is the inverse transformation (
        ///  \f$\texttt{dst}\rightarrow\texttt{src}\f$ ).
        /// </param>
        /// <param name="borderMode">
        /// pixel extrapolation method (see #BorderTypes); when
        ///  borderMode=#BORDER_TRANSPARENT, it means that the pixels in the destination image corresponding to
        ///  the "outliers" in the source image are not modified by the function.
        /// </param>
        /// <param name="borderValue">
        /// value used in case of a constant border; by default, it is 0.
        /// </param>
        /// <param name="hint">
        /// Implementation modification flags. Set #ALGO_HINT_APPROX to use FP16 precision (if available)
        ///  for linear calculation for faster speed. See #AlgorithmHint.
        /// </param>
        /// <remarks>
        ///  @sa  warpPerspective, resize, remap, getRectSubPix, transform
        /// </remarks>
        public static void warpAffine(Mat src, Mat dst, Mat M, Size dsize)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            M?.ThrowIfDisposed();

            imgproc_Imgproc_warpAffine_14(src._nativeObj, dst._nativeObj, M._nativeObj, dsize.width, dsize.height);

        }

        //
        // C++:  void cv::warpPerspective(Mat src, Mat& dst, Mat M, Size dsize, int flags = INTER_LINEAR, int borderMode = BORDER_CONSTANT, Scalar borderValue = Scalar(), AlgorithmHint hint = cv::ALGO_HINT_DEFAULT)
        //

        /// <summary>
        ///  Applies a perspective transformation to an image.
        /// </summary>
        /// <remarks>
        ///  The function warpPerspective transforms the source image using the specified matrix:
        ///  
        ///  \f[\texttt{dst} (x,y) =  \texttt{src} \left ( \frac{M_{11} x + M_{12} y + M_{13}}{M_{31} x + M_{32} y + M_{33}} ,
        ///       \frac{M_{21} x + M_{22} y + M_{23}}{M_{31} x + M_{32} y + M_{33}} \right )\f]
        ///  
        ///  when the flag #WARP_INVERSE_MAP is set. Otherwise, the transformation is first inverted with invert
        ///  and then put in the formula above instead of M. The function cannot operate in-place.
        /// </remarks>
        /// <param name="src">
        /// input image.
        /// </param>
        /// <param name="dst">
        /// output image that has the size dsize and the same type as src .
        /// </param>
        /// <param name="M">
        /// \f$3\times 3\f$ transformation matrix.
        /// </param>
        /// <param name="dsize">
        /// size of the output image.
        /// </param>
        /// <param name="flags">
        /// combination of interpolation methods (#INTER_LINEAR or #INTER_NEAREST) and the
        ///  optional flag #WARP_INVERSE_MAP, that sets M as the inverse transformation (
        ///  \f$\texttt{dst}\rightarrow\texttt{src}\f$ ).
        /// </param>
        /// <param name="borderMode">
        /// pixel extrapolation method (#BORDER_CONSTANT or #BORDER_REPLICATE).
        /// </param>
        /// <param name="borderValue">
        /// value used in case of a constant border; by default, it equals 0.
        /// </param>
        /// <param name="hint">
        /// Implementation modification flags. Set #ALGO_HINT_APPROX to use FP16 precision (if available)
        ///  for linear calculation for faster speed. See #AlgorithmHint.
        /// </param>
        /// <remarks>
        ///  @sa  warpAffine, resize, remap, getRectSubPix, perspectiveTransform
        /// </remarks>
        public static void warpPerspective(Mat src, Mat dst, Mat M, Size dsize, int flags, int borderMode, Scalar borderValue, int hint)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            M?.ThrowIfDisposed();

            imgproc_Imgproc_warpPerspective_10(src._nativeObj, dst._nativeObj, M._nativeObj, dsize.width, dsize.height, flags, borderMode, borderValue.val[0], borderValue.val[1], borderValue.val[2], borderValue.val[3], hint);

        }

        /// <summary>
        ///  Applies a perspective transformation to an image.
        /// </summary>
        /// <remarks>
        ///  The function warpPerspective transforms the source image using the specified matrix:
        ///  
        ///  \f[\texttt{dst} (x,y) =  \texttt{src} \left ( \frac{M_{11} x + M_{12} y + M_{13}}{M_{31} x + M_{32} y + M_{33}} ,
        ///       \frac{M_{21} x + M_{22} y + M_{23}}{M_{31} x + M_{32} y + M_{33}} \right )\f]
        ///  
        ///  when the flag #WARP_INVERSE_MAP is set. Otherwise, the transformation is first inverted with invert
        ///  and then put in the formula above instead of M. The function cannot operate in-place.
        /// </remarks>
        /// <param name="src">
        /// input image.
        /// </param>
        /// <param name="dst">
        /// output image that has the size dsize and the same type as src .
        /// </param>
        /// <param name="M">
        /// \f$3\times 3\f$ transformation matrix.
        /// </param>
        /// <param name="dsize">
        /// size of the output image.
        /// </param>
        /// <param name="flags">
        /// combination of interpolation methods (#INTER_LINEAR or #INTER_NEAREST) and the
        ///  optional flag #WARP_INVERSE_MAP, that sets M as the inverse transformation (
        ///  \f$\texttt{dst}\rightarrow\texttt{src}\f$ ).
        /// </param>
        /// <param name="borderMode">
        /// pixel extrapolation method (#BORDER_CONSTANT or #BORDER_REPLICATE).
        /// </param>
        /// <param name="borderValue">
        /// value used in case of a constant border; by default, it equals 0.
        /// </param>
        /// <param name="hint">
        /// Implementation modification flags. Set #ALGO_HINT_APPROX to use FP16 precision (if available)
        ///  for linear calculation for faster speed. See #AlgorithmHint.
        /// </param>
        /// <remarks>
        ///  @sa  warpAffine, resize, remap, getRectSubPix, perspectiveTransform
        /// </remarks>
        public static void warpPerspective(Mat src, Mat dst, Mat M, Size dsize, int flags, int borderMode, Scalar borderValue)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            M?.ThrowIfDisposed();

            imgproc_Imgproc_warpPerspective_11(src._nativeObj, dst._nativeObj, M._nativeObj, dsize.width, dsize.height, flags, borderMode, borderValue.val[0], borderValue.val[1], borderValue.val[2], borderValue.val[3]);

        }

        /// <summary>
        ///  Applies a perspective transformation to an image.
        /// </summary>
        /// <remarks>
        ///  The function warpPerspective transforms the source image using the specified matrix:
        ///  
        ///  \f[\texttt{dst} (x,y) =  \texttt{src} \left ( \frac{M_{11} x + M_{12} y + M_{13}}{M_{31} x + M_{32} y + M_{33}} ,
        ///       \frac{M_{21} x + M_{22} y + M_{23}}{M_{31} x + M_{32} y + M_{33}} \right )\f]
        ///  
        ///  when the flag #WARP_INVERSE_MAP is set. Otherwise, the transformation is first inverted with invert
        ///  and then put in the formula above instead of M. The function cannot operate in-place.
        /// </remarks>
        /// <param name="src">
        /// input image.
        /// </param>
        /// <param name="dst">
        /// output image that has the size dsize and the same type as src .
        /// </param>
        /// <param name="M">
        /// \f$3\times 3\f$ transformation matrix.
        /// </param>
        /// <param name="dsize">
        /// size of the output image.
        /// </param>
        /// <param name="flags">
        /// combination of interpolation methods (#INTER_LINEAR or #INTER_NEAREST) and the
        ///  optional flag #WARP_INVERSE_MAP, that sets M as the inverse transformation (
        ///  \f$\texttt{dst}\rightarrow\texttt{src}\f$ ).
        /// </param>
        /// <param name="borderMode">
        /// pixel extrapolation method (#BORDER_CONSTANT or #BORDER_REPLICATE).
        /// </param>
        /// <param name="borderValue">
        /// value used in case of a constant border; by default, it equals 0.
        /// </param>
        /// <param name="hint">
        /// Implementation modification flags. Set #ALGO_HINT_APPROX to use FP16 precision (if available)
        ///  for linear calculation for faster speed. See #AlgorithmHint.
        /// </param>
        /// <remarks>
        ///  @sa  warpAffine, resize, remap, getRectSubPix, perspectiveTransform
        /// </remarks>
        public static void warpPerspective(Mat src, Mat dst, Mat M, Size dsize, int flags, int borderMode)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            M?.ThrowIfDisposed();

            imgproc_Imgproc_warpPerspective_12(src._nativeObj, dst._nativeObj, M._nativeObj, dsize.width, dsize.height, flags, borderMode);

        }

        /// <summary>
        ///  Applies a perspective transformation to an image.
        /// </summary>
        /// <remarks>
        ///  The function warpPerspective transforms the source image using the specified matrix:
        ///  
        ///  \f[\texttt{dst} (x,y) =  \texttt{src} \left ( \frac{M_{11} x + M_{12} y + M_{13}}{M_{31} x + M_{32} y + M_{33}} ,
        ///       \frac{M_{21} x + M_{22} y + M_{23}}{M_{31} x + M_{32} y + M_{33}} \right )\f]
        ///  
        ///  when the flag #WARP_INVERSE_MAP is set. Otherwise, the transformation is first inverted with invert
        ///  and then put in the formula above instead of M. The function cannot operate in-place.
        /// </remarks>
        /// <param name="src">
        /// input image.
        /// </param>
        /// <param name="dst">
        /// output image that has the size dsize and the same type as src .
        /// </param>
        /// <param name="M">
        /// \f$3\times 3\f$ transformation matrix.
        /// </param>
        /// <param name="dsize">
        /// size of the output image.
        /// </param>
        /// <param name="flags">
        /// combination of interpolation methods (#INTER_LINEAR or #INTER_NEAREST) and the
        ///  optional flag #WARP_INVERSE_MAP, that sets M as the inverse transformation (
        ///  \f$\texttt{dst}\rightarrow\texttt{src}\f$ ).
        /// </param>
        /// <param name="borderMode">
        /// pixel extrapolation method (#BORDER_CONSTANT or #BORDER_REPLICATE).
        /// </param>
        /// <param name="borderValue">
        /// value used in case of a constant border; by default, it equals 0.
        /// </param>
        /// <param name="hint">
        /// Implementation modification flags. Set #ALGO_HINT_APPROX to use FP16 precision (if available)
        ///  for linear calculation for faster speed. See #AlgorithmHint.
        /// </param>
        /// <remarks>
        ///  @sa  warpAffine, resize, remap, getRectSubPix, perspectiveTransform
        /// </remarks>
        public static void warpPerspective(Mat src, Mat dst, Mat M, Size dsize, int flags)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            M?.ThrowIfDisposed();

            imgproc_Imgproc_warpPerspective_13(src._nativeObj, dst._nativeObj, M._nativeObj, dsize.width, dsize.height, flags);

        }

        /// <summary>
        ///  Applies a perspective transformation to an image.
        /// </summary>
        /// <remarks>
        ///  The function warpPerspective transforms the source image using the specified matrix:
        ///  
        ///  \f[\texttt{dst} (x,y) =  \texttt{src} \left ( \frac{M_{11} x + M_{12} y + M_{13}}{M_{31} x + M_{32} y + M_{33}} ,
        ///       \frac{M_{21} x + M_{22} y + M_{23}}{M_{31} x + M_{32} y + M_{33}} \right )\f]
        ///  
        ///  when the flag #WARP_INVERSE_MAP is set. Otherwise, the transformation is first inverted with invert
        ///  and then put in the formula above instead of M. The function cannot operate in-place.
        /// </remarks>
        /// <param name="src">
        /// input image.
        /// </param>
        /// <param name="dst">
        /// output image that has the size dsize and the same type as src .
        /// </param>
        /// <param name="M">
        /// \f$3\times 3\f$ transformation matrix.
        /// </param>
        /// <param name="dsize">
        /// size of the output image.
        /// </param>
        /// <param name="flags">
        /// combination of interpolation methods (#INTER_LINEAR or #INTER_NEAREST) and the
        ///  optional flag #WARP_INVERSE_MAP, that sets M as the inverse transformation (
        ///  \f$\texttt{dst}\rightarrow\texttt{src}\f$ ).
        /// </param>
        /// <param name="borderMode">
        /// pixel extrapolation method (#BORDER_CONSTANT or #BORDER_REPLICATE).
        /// </param>
        /// <param name="borderValue">
        /// value used in case of a constant border; by default, it equals 0.
        /// </param>
        /// <param name="hint">
        /// Implementation modification flags. Set #ALGO_HINT_APPROX to use FP16 precision (if available)
        ///  for linear calculation for faster speed. See #AlgorithmHint.
        /// </param>
        /// <remarks>
        ///  @sa  warpAffine, resize, remap, getRectSubPix, perspectiveTransform
        /// </remarks>
        public static void warpPerspective(Mat src, Mat dst, Mat M, Size dsize)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            M?.ThrowIfDisposed();

            imgproc_Imgproc_warpPerspective_14(src._nativeObj, dst._nativeObj, M._nativeObj, dsize.width, dsize.height);

        }

        //
        // C++:  void cv::remap(Mat src, Mat& dst, Mat map1, Mat map2, int interpolation, int borderMode = BORDER_CONSTANT, Scalar borderValue = Scalar(), AlgorithmHint hint = cv::ALGO_HINT_DEFAULT)
        //

        /// <summary>
        ///  Applies a generic geometrical transformation to an image.
        /// </summary>
        /// <remarks>
        ///  The function remap transforms the source image using the specified map:
        ///  
        ///  \f[\texttt{dst} (x,y) =  \texttt{src} (map_x(x,y),map_y(x,y))\f]
        ///  
        ///  with the WARP_RELATIVE_MAP flag :
        ///  
        ///  \f[\texttt{dst} (x,y) =  \texttt{src} (x+map_x(x,y),y+map_y(x,y))\f]
        ///  
        ///  where values of pixels with non-integer coordinates are computed using one of available
        ///  interpolation methods. \f$map_x\f$ and \f$map_y\f$ can be encoded as separate floating-point maps
        ///  in \f$map_1\f$ and \f$map_2\f$ respectively, or interleaved floating-point maps of \f$(x,y)\f$ in
        ///  \f$map_1\f$, or fixed-point maps created by using #convertMaps. Fixed-point maps
        ///  use a more compact representation, which can reduce memory bandwidth and benefit
        ///  repeated remap calls that reuse the same map. Performance gains vary by hardware
        ///  and are typically modest; measure before converting. In the converted case,
        ///  \f$map_1\f$ contains pairs (cvFloor(x),
        ///  cvFloor(y)) and \f$map_2\f$ contains indices in a table of interpolation coefficients.
        ///  
        ///  This function cannot operate in-place.
        /// </remarks>
        /// <param name="src">
        /// Source image.
        /// </param>
        /// <param name="dst">
        /// Destination image. It has the same size as map1 and the same type as src .
        /// </param>
        /// <param name="map1">
        /// The first map of either (x,y) points or just x values having the type CV_16SC2 ,
        ///  CV_32FC1, or CV_32FC2. See #convertMaps for details on converting a floating point
        ///  representation to fixed-point.
        /// </param>
        /// <param name="map2">
        /// The second map of y values having the type CV_16UC1, CV_32FC1, or none (empty map
        ///  if map1 is (x,y) points), respectively.
        /// </param>
        /// <param name="interpolation">
        /// Interpolation method (see #InterpolationFlags). The methods #INTER_AREA
        ///  #INTER_LINEAR_EXACT and #INTER_NEAREST_EXACT are not supported by this function.
        ///  The extra flag WARP_RELATIVE_MAP can be ORed to the interpolation method
        ///  (e.g. INTER_LINEAR | WARP_RELATIVE_MAP)
        /// </param>
        /// <param name="borderMode">
        /// Pixel extrapolation method (see #BorderTypes). When
        ///  borderMode=#BORDER_TRANSPARENT, it means that the pixels in the destination image that
        ///  corresponds to the "outliers" in the source image are not modified by the function.
        /// </param>
        /// <param name="borderValue">
        /// Value used in case of a constant border. By default, it is 0.
        /// </param>
        /// <param name="hint">
        /// Implementation modification flags. Set #ALGO_HINT_APPROX to use FP16 precision (if available)
        ///  for linear calculation for faster speed. See #AlgorithmHint.
        ///  @note
        ///  Due to current implementation limitations the size of an input and output images should be less than 32767x32767.
        /// </param>
        public static void remap(Mat src, Mat dst, Mat map1, Mat map2, int interpolation, int borderMode, Scalar borderValue, int hint)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            map1?.ThrowIfDisposed();
            map2?.ThrowIfDisposed();

            imgproc_Imgproc_remap_10(src._nativeObj, dst._nativeObj, map1._nativeObj, map2._nativeObj, interpolation, borderMode, borderValue.val[0], borderValue.val[1], borderValue.val[2], borderValue.val[3], hint);

        }

        /// <summary>
        ///  Applies a generic geometrical transformation to an image.
        /// </summary>
        /// <remarks>
        ///  The function remap transforms the source image using the specified map:
        ///  
        ///  \f[\texttt{dst} (x,y) =  \texttt{src} (map_x(x,y),map_y(x,y))\f]
        ///  
        ///  with the WARP_RELATIVE_MAP flag :
        ///  
        ///  \f[\texttt{dst} (x,y) =  \texttt{src} (x+map_x(x,y),y+map_y(x,y))\f]
        ///  
        ///  where values of pixels with non-integer coordinates are computed using one of available
        ///  interpolation methods. \f$map_x\f$ and \f$map_y\f$ can be encoded as separate floating-point maps
        ///  in \f$map_1\f$ and \f$map_2\f$ respectively, or interleaved floating-point maps of \f$(x,y)\f$ in
        ///  \f$map_1\f$, or fixed-point maps created by using #convertMaps. Fixed-point maps
        ///  use a more compact representation, which can reduce memory bandwidth and benefit
        ///  repeated remap calls that reuse the same map. Performance gains vary by hardware
        ///  and are typically modest; measure before converting. In the converted case,
        ///  \f$map_1\f$ contains pairs (cvFloor(x),
        ///  cvFloor(y)) and \f$map_2\f$ contains indices in a table of interpolation coefficients.
        ///  
        ///  This function cannot operate in-place.
        /// </remarks>
        /// <param name="src">
        /// Source image.
        /// </param>
        /// <param name="dst">
        /// Destination image. It has the same size as map1 and the same type as src .
        /// </param>
        /// <param name="map1">
        /// The first map of either (x,y) points or just x values having the type CV_16SC2 ,
        ///  CV_32FC1, or CV_32FC2. See #convertMaps for details on converting a floating point
        ///  representation to fixed-point.
        /// </param>
        /// <param name="map2">
        /// The second map of y values having the type CV_16UC1, CV_32FC1, or none (empty map
        ///  if map1 is (x,y) points), respectively.
        /// </param>
        /// <param name="interpolation">
        /// Interpolation method (see #InterpolationFlags). The methods #INTER_AREA
        ///  #INTER_LINEAR_EXACT and #INTER_NEAREST_EXACT are not supported by this function.
        ///  The extra flag WARP_RELATIVE_MAP can be ORed to the interpolation method
        ///  (e.g. INTER_LINEAR | WARP_RELATIVE_MAP)
        /// </param>
        /// <param name="borderMode">
        /// Pixel extrapolation method (see #BorderTypes). When
        ///  borderMode=#BORDER_TRANSPARENT, it means that the pixels in the destination image that
        ///  corresponds to the "outliers" in the source image are not modified by the function.
        /// </param>
        /// <param name="borderValue">
        /// Value used in case of a constant border. By default, it is 0.
        /// </param>
        /// <param name="hint">
        /// Implementation modification flags. Set #ALGO_HINT_APPROX to use FP16 precision (if available)
        ///  for linear calculation for faster speed. See #AlgorithmHint.
        ///  @note
        ///  Due to current implementation limitations the size of an input and output images should be less than 32767x32767.
        /// </param>
        public static void remap(Mat src, Mat dst, Mat map1, Mat map2, int interpolation, int borderMode, Scalar borderValue)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            map1?.ThrowIfDisposed();
            map2?.ThrowIfDisposed();

            imgproc_Imgproc_remap_11(src._nativeObj, dst._nativeObj, map1._nativeObj, map2._nativeObj, interpolation, borderMode, borderValue.val[0], borderValue.val[1], borderValue.val[2], borderValue.val[3]);

        }

        /// <summary>
        ///  Applies a generic geometrical transformation to an image.
        /// </summary>
        /// <remarks>
        ///  The function remap transforms the source image using the specified map:
        ///  
        ///  \f[\texttt{dst} (x,y) =  \texttt{src} (map_x(x,y),map_y(x,y))\f]
        ///  
        ///  with the WARP_RELATIVE_MAP flag :
        ///  
        ///  \f[\texttt{dst} (x,y) =  \texttt{src} (x+map_x(x,y),y+map_y(x,y))\f]
        ///  
        ///  where values of pixels with non-integer coordinates are computed using one of available
        ///  interpolation methods. \f$map_x\f$ and \f$map_y\f$ can be encoded as separate floating-point maps
        ///  in \f$map_1\f$ and \f$map_2\f$ respectively, or interleaved floating-point maps of \f$(x,y)\f$ in
        ///  \f$map_1\f$, or fixed-point maps created by using #convertMaps. Fixed-point maps
        ///  use a more compact representation, which can reduce memory bandwidth and benefit
        ///  repeated remap calls that reuse the same map. Performance gains vary by hardware
        ///  and are typically modest; measure before converting. In the converted case,
        ///  \f$map_1\f$ contains pairs (cvFloor(x),
        ///  cvFloor(y)) and \f$map_2\f$ contains indices in a table of interpolation coefficients.
        ///  
        ///  This function cannot operate in-place.
        /// </remarks>
        /// <param name="src">
        /// Source image.
        /// </param>
        /// <param name="dst">
        /// Destination image. It has the same size as map1 and the same type as src .
        /// </param>
        /// <param name="map1">
        /// The first map of either (x,y) points or just x values having the type CV_16SC2 ,
        ///  CV_32FC1, or CV_32FC2. See #convertMaps for details on converting a floating point
        ///  representation to fixed-point.
        /// </param>
        /// <param name="map2">
        /// The second map of y values having the type CV_16UC1, CV_32FC1, or none (empty map
        ///  if map1 is (x,y) points), respectively.
        /// </param>
        /// <param name="interpolation">
        /// Interpolation method (see #InterpolationFlags). The methods #INTER_AREA
        ///  #INTER_LINEAR_EXACT and #INTER_NEAREST_EXACT are not supported by this function.
        ///  The extra flag WARP_RELATIVE_MAP can be ORed to the interpolation method
        ///  (e.g. INTER_LINEAR | WARP_RELATIVE_MAP)
        /// </param>
        /// <param name="borderMode">
        /// Pixel extrapolation method (see #BorderTypes). When
        ///  borderMode=#BORDER_TRANSPARENT, it means that the pixels in the destination image that
        ///  corresponds to the "outliers" in the source image are not modified by the function.
        /// </param>
        /// <param name="borderValue">
        /// Value used in case of a constant border. By default, it is 0.
        /// </param>
        /// <param name="hint">
        /// Implementation modification flags. Set #ALGO_HINT_APPROX to use FP16 precision (if available)
        ///  for linear calculation for faster speed. See #AlgorithmHint.
        ///  @note
        ///  Due to current implementation limitations the size of an input and output images should be less than 32767x32767.
        /// </param>
        public static void remap(Mat src, Mat dst, Mat map1, Mat map2, int interpolation, int borderMode)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            map1?.ThrowIfDisposed();
            map2?.ThrowIfDisposed();

            imgproc_Imgproc_remap_12(src._nativeObj, dst._nativeObj, map1._nativeObj, map2._nativeObj, interpolation, borderMode);

        }

        /// <summary>
        ///  Applies a generic geometrical transformation to an image.
        /// </summary>
        /// <remarks>
        ///  The function remap transforms the source image using the specified map:
        ///  
        ///  \f[\texttt{dst} (x,y) =  \texttt{src} (map_x(x,y),map_y(x,y))\f]
        ///  
        ///  with the WARP_RELATIVE_MAP flag :
        ///  
        ///  \f[\texttt{dst} (x,y) =  \texttt{src} (x+map_x(x,y),y+map_y(x,y))\f]
        ///  
        ///  where values of pixels with non-integer coordinates are computed using one of available
        ///  interpolation methods. \f$map_x\f$ and \f$map_y\f$ can be encoded as separate floating-point maps
        ///  in \f$map_1\f$ and \f$map_2\f$ respectively, or interleaved floating-point maps of \f$(x,y)\f$ in
        ///  \f$map_1\f$, or fixed-point maps created by using #convertMaps. Fixed-point maps
        ///  use a more compact representation, which can reduce memory bandwidth and benefit
        ///  repeated remap calls that reuse the same map. Performance gains vary by hardware
        ///  and are typically modest; measure before converting. In the converted case,
        ///  \f$map_1\f$ contains pairs (cvFloor(x),
        ///  cvFloor(y)) and \f$map_2\f$ contains indices in a table of interpolation coefficients.
        ///  
        ///  This function cannot operate in-place.
        /// </remarks>
        /// <param name="src">
        /// Source image.
        /// </param>
        /// <param name="dst">
        /// Destination image. It has the same size as map1 and the same type as src .
        /// </param>
        /// <param name="map1">
        /// The first map of either (x,y) points or just x values having the type CV_16SC2 ,
        ///  CV_32FC1, or CV_32FC2. See #convertMaps for details on converting a floating point
        ///  representation to fixed-point.
        /// </param>
        /// <param name="map2">
        /// The second map of y values having the type CV_16UC1, CV_32FC1, or none (empty map
        ///  if map1 is (x,y) points), respectively.
        /// </param>
        /// <param name="interpolation">
        /// Interpolation method (see #InterpolationFlags). The methods #INTER_AREA
        ///  #INTER_LINEAR_EXACT and #INTER_NEAREST_EXACT are not supported by this function.
        ///  The extra flag WARP_RELATIVE_MAP can be ORed to the interpolation method
        ///  (e.g. INTER_LINEAR | WARP_RELATIVE_MAP)
        /// </param>
        /// <param name="borderMode">
        /// Pixel extrapolation method (see #BorderTypes). When
        ///  borderMode=#BORDER_TRANSPARENT, it means that the pixels in the destination image that
        ///  corresponds to the "outliers" in the source image are not modified by the function.
        /// </param>
        /// <param name="borderValue">
        /// Value used in case of a constant border. By default, it is 0.
        /// </param>
        /// <param name="hint">
        /// Implementation modification flags. Set #ALGO_HINT_APPROX to use FP16 precision (if available)
        ///  for linear calculation for faster speed. See #AlgorithmHint.
        ///  @note
        ///  Due to current implementation limitations the size of an input and output images should be less than 32767x32767.
        /// </param>
        public static void remap(Mat src, Mat dst, Mat map1, Mat map2, int interpolation)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            map1?.ThrowIfDisposed();
            map2?.ThrowIfDisposed();

            imgproc_Imgproc_remap_13(src._nativeObj, dst._nativeObj, map1._nativeObj, map2._nativeObj, interpolation);

        }

        //
        // C++:  void cv::convertMaps(Mat map1, Mat map2, Mat& dstmap1, Mat& dstmap2, int dstmap1type, bool nninterpolation = false)
        //

        /// <summary>
        ///  Converts image transformation maps from one representation to another.
        /// </summary>
        /// <remarks>
        ///  The function converts a pair of maps for remap from one representation to another. The following
        ///  options ( (map1.type(), map2.type()) \f$\rightarrow\f$ (dstmap1.type(), dstmap2.type()) ) are
        ///  supported:
        ///  
        ///  - \f$\texttt{(CV_32FC1, CV_32FC1)} \rightarrow \texttt{(CV_16SC2, CV_16UC1)}\f$. This is the
        ///  most frequently used conversion operation, in which the original floating-point maps (see #remap)
        ///  are converted to a more compact and much faster fixed-point representation. The first output array
        ///  contains the rounded coordinates and the second array (created only when nninterpolation=false )
        ///  contains indices in the interpolation tables.
        ///  
        ///  - \f$\texttt{(CV_32FC2)} \rightarrow \texttt{(CV_16SC2, CV_16UC1)}\f$. The same as above but
        ///  the original maps are stored in one 2-channel matrix.
        ///  
        ///  - Reverse conversion. Obviously, the reconstructed floating-point maps will not be exactly the same
        ///  as the originals.
        /// </remarks>
        /// <param name="map1">
        /// The first input map of type CV_16SC2, CV_32FC1, or CV_32FC2 .
        /// </param>
        /// <param name="map2">
        /// The second input map of type CV_16UC1, CV_32FC1, or none (empty matrix),
        ///  respectively.
        /// </param>
        /// <param name="dstmap1">
        /// The first output map that has the type dstmap1type and the same size as src .
        /// </param>
        /// <param name="dstmap2">
        /// The second output map.
        /// </param>
        /// <param name="dstmap1type">
        /// Type of the first output map that should be CV_16SC2, CV_32FC1, or
        ///  CV_32FC2 .
        /// </param>
        /// <param name="nninterpolation">
        /// Flag indicating whether the fixed-point maps are used for the
        ///  nearest-neighbor or for a more complex interpolation.
        /// </param>
        /// <remarks>
        ///  @sa  remap, undistort, initUndistortRectifyMap
        /// </remarks>
        public static void convertMaps(Mat map1, Mat map2, Mat dstmap1, Mat dstmap2, int dstmap1type, bool nninterpolation)
        {
            map1?.ThrowIfDisposed();
            map2?.ThrowIfDisposed();
            dstmap1?.ThrowIfDisposed();
            dstmap2?.ThrowIfDisposed();

            imgproc_Imgproc_convertMaps_10(map1._nativeObj, map2._nativeObj, dstmap1._nativeObj, dstmap2._nativeObj, dstmap1type, nninterpolation);

        }

        /// <summary>
        ///  Converts image transformation maps from one representation to another.
        /// </summary>
        /// <remarks>
        ///  The function converts a pair of maps for remap from one representation to another. The following
        ///  options ( (map1.type(), map2.type()) \f$\rightarrow\f$ (dstmap1.type(), dstmap2.type()) ) are
        ///  supported:
        ///  
        ///  - \f$\texttt{(CV_32FC1, CV_32FC1)} \rightarrow \texttt{(CV_16SC2, CV_16UC1)}\f$. This is the
        ///  most frequently used conversion operation, in which the original floating-point maps (see #remap)
        ///  are converted to a more compact and much faster fixed-point representation. The first output array
        ///  contains the rounded coordinates and the second array (created only when nninterpolation=false )
        ///  contains indices in the interpolation tables.
        ///  
        ///  - \f$\texttt{(CV_32FC2)} \rightarrow \texttt{(CV_16SC2, CV_16UC1)}\f$. The same as above but
        ///  the original maps are stored in one 2-channel matrix.
        ///  
        ///  - Reverse conversion. Obviously, the reconstructed floating-point maps will not be exactly the same
        ///  as the originals.
        /// </remarks>
        /// <param name="map1">
        /// The first input map of type CV_16SC2, CV_32FC1, or CV_32FC2 .
        /// </param>
        /// <param name="map2">
        /// The second input map of type CV_16UC1, CV_32FC1, or none (empty matrix),
        ///  respectively.
        /// </param>
        /// <param name="dstmap1">
        /// The first output map that has the type dstmap1type and the same size as src .
        /// </param>
        /// <param name="dstmap2">
        /// The second output map.
        /// </param>
        /// <param name="dstmap1type">
        /// Type of the first output map that should be CV_16SC2, CV_32FC1, or
        ///  CV_32FC2 .
        /// </param>
        /// <param name="nninterpolation">
        /// Flag indicating whether the fixed-point maps are used for the
        ///  nearest-neighbor or for a more complex interpolation.
        /// </param>
        /// <remarks>
        ///  @sa  remap, undistort, initUndistortRectifyMap
        /// </remarks>
        public static void convertMaps(Mat map1, Mat map2, Mat dstmap1, Mat dstmap2, int dstmap1type)
        {
            map1?.ThrowIfDisposed();
            map2?.ThrowIfDisposed();
            dstmap1?.ThrowIfDisposed();
            dstmap2?.ThrowIfDisposed();

            imgproc_Imgproc_convertMaps_11(map1._nativeObj, map2._nativeObj, dstmap1._nativeObj, dstmap2._nativeObj, dstmap1type);

        }

        //
        // C++:  void cv::undistort(Mat src, Mat& dst, Mat cameraMatrix, Mat distCoeffs, Mat newCameraMatrix = Mat())
        //

        /// <summary>
        ///  Transforms an image to compensate for lens distortion.
        /// </summary>
        /// <remarks>
        ///  The function transforms an image to compensate radial and tangential lens distortion.
        ///  
        ///  The function is simply a combination of #initUndistortRectifyMap (with unity R ) and #remap
        ///  (with bilinear interpolation). See the former function for details of the transformation being
        ///  performed.
        ///  
        ///  Those pixels in the destination image, for which there is no correspondent pixels in the source
        ///  image, are filled with zeros (black color).
        ///  
        ///  A particular subset of the source image that will be visible in the corrected image can be regulated
        ///  by newCameraMatrix. You can use #getOptimalNewCameraMatrix to compute the appropriate
        ///  newCameraMatrix depending on your requirements.
        ///  
        ///  The camera matrix and the distortion parameters can be determined using #calibrateCamera. If
        ///  the resolution of images is different from the resolution used at the calibration stage, \f$f_x,
        ///  f_y, c_x\f$ and \f$c_y\f$ need to be scaled accordingly, while the distortion coefficients remain
        ///  the same.
        /// </remarks>
        /// <param name="src">
        /// Input (distorted) image.
        /// </param>
        /// <param name="dst">
        /// Output (corrected) image that has the same size and type as src .
        /// </param>
        /// <param name="cameraMatrix">
        /// Input camera matrix \f$A = \vecthreethree{f_x}{0}{c_x}{0}{f_y}{c_y}{0}{0}{1}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients
        ///  \f$(k_1, k_2, p_1, p_2[, k_3[, k_4, k_5, k_6[, s_1, s_2, s_3, s_4[, \tau_x, \tau_y]]]])\f$
        ///  of 4, 5, 8, 12 or 14 elements. If the vector is NULL/empty, the zero distortion coefficients are assumed.
        /// </param>
        /// <param name="newCameraMatrix">
        /// Camera matrix of the distorted image. By default, it is the same as
        ///  cameraMatrix but you may additionally scale and shift the result by using a different matrix.
        /// </param>
        public static void undistort(Mat src, Mat dst, Mat cameraMatrix, Mat distCoeffs, Mat newCameraMatrix)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            newCameraMatrix?.ThrowIfDisposed();

            imgproc_Imgproc_undistort_10(src._nativeObj, dst._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, newCameraMatrix._nativeObj);

        }

        /// <summary>
        ///  Transforms an image to compensate for lens distortion.
        /// </summary>
        /// <remarks>
        ///  The function transforms an image to compensate radial and tangential lens distortion.
        ///  
        ///  The function is simply a combination of #initUndistortRectifyMap (with unity R ) and #remap
        ///  (with bilinear interpolation). See the former function for details of the transformation being
        ///  performed.
        ///  
        ///  Those pixels in the destination image, for which there is no correspondent pixels in the source
        ///  image, are filled with zeros (black color).
        ///  
        ///  A particular subset of the source image that will be visible in the corrected image can be regulated
        ///  by newCameraMatrix. You can use #getOptimalNewCameraMatrix to compute the appropriate
        ///  newCameraMatrix depending on your requirements.
        ///  
        ///  The camera matrix and the distortion parameters can be determined using #calibrateCamera. If
        ///  the resolution of images is different from the resolution used at the calibration stage, \f$f_x,
        ///  f_y, c_x\f$ and \f$c_y\f$ need to be scaled accordingly, while the distortion coefficients remain
        ///  the same.
        /// </remarks>
        /// <param name="src">
        /// Input (distorted) image.
        /// </param>
        /// <param name="dst">
        /// Output (corrected) image that has the same size and type as src .
        /// </param>
        /// <param name="cameraMatrix">
        /// Input camera matrix \f$A = \vecthreethree{f_x}{0}{c_x}{0}{f_y}{c_y}{0}{0}{1}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients
        ///  \f$(k_1, k_2, p_1, p_2[, k_3[, k_4, k_5, k_6[, s_1, s_2, s_3, s_4[, \tau_x, \tau_y]]]])\f$
        ///  of 4, 5, 8, 12 or 14 elements. If the vector is NULL/empty, the zero distortion coefficients are assumed.
        /// </param>
        /// <param name="newCameraMatrix">
        /// Camera matrix of the distorted image. By default, it is the same as
        ///  cameraMatrix but you may additionally scale and shift the result by using a different matrix.
        /// </param>
        public static void undistort(Mat src, Mat dst, Mat cameraMatrix, Mat distCoeffs)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();

            imgproc_Imgproc_undistort_11(src._nativeObj, dst._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj);

        }

        //
        // C++:  void cv::initUndistortRectifyMap(Mat cameraMatrix, Mat distCoeffs, Mat R, Mat newCameraMatrix, Size size, int m1type, Mat& map1, Mat& map2)
        //

        /// <summary>
        ///  Computes the undistortion and rectification transformation map.
        /// </summary>
        /// <remarks>
        ///  The function computes the joint undistortion and rectification transformation and represents the
        ///  result in the form of maps for #remap. The undistorted image looks like original, as if it is
        ///  captured with a camera using the camera matrix =newCameraMatrix and zero distortion. In case of a
        ///  monocular camera, newCameraMatrix is usually equal to cameraMatrix, or it can be computed by
        ///  #getOptimalNewCameraMatrix for a better control over scaling. In case of a stereo camera,
        ///  newCameraMatrix is normally set to P1 or P2 computed by #stereoRectify .
        ///  
        ///  Also, this new camera is oriented differently in the coordinate space, according to R. That, for
        ///  example, helps to align two heads of a stereo camera so that the epipolar lines on both images
        ///  become horizontal and have the same y- coordinate (in case of a horizontally aligned stereo camera).
        ///  
        ///  The function actually builds the maps for the inverse mapping algorithm that is used by #remap. That
        ///  is, for each pixel \f$(u, v)\f$ in the destination (corrected and rectified) image, the function
        ///  computes the corresponding coordinates in the source image (that is, in the original image from
        ///  camera). The following process is applied:
        ///  \f[
        ///  \begin{array}{l}
        ///  x  \leftarrow (u - {c'}_x)/{f'}_x  \\
        ///  y  \leftarrow (v - {c'}_y)/{f'}_y  \\
        ///  {[X\,Y\,W]} ^T  \leftarrow R^{-1}*[x \, y \, 1]^T  \\
        ///  x'  \leftarrow X/W  \\
        ///  y'  \leftarrow Y/W  \\
        ///  r^2  \leftarrow x'^2 + y'^2 \\
        ///  x''  \leftarrow x' \frac{1 + k_1 r^2 + k_2 r^4 + k_3 r^6}{1 + k_4 r^2 + k_5 r^4 + k_6 r^6}
        ///  + 2p_1 x' y' + p_2(r^2 + 2 x'^2)  + s_1 r^2 + s_2 r^4\\
        ///  y''  \leftarrow y' \frac{1 + k_1 r^2 + k_2 r^4 + k_3 r^6}{1 + k_4 r^2 + k_5 r^4 + k_6 r^6}
        ///  + p_1 (r^2 + 2 y'^2) + 2 p_2 x' y' + s_3 r^2 + s_4 r^4 \\
        ///  s\vecthree{x'''}{y'''}{1} =
        ///  \vecthreethree{R_{33}(\tau_x, \tau_y)}{0}{-R_{13}((\tau_x, \tau_y)}
        ///  {0}{R_{33}(\tau_x, \tau_y)}{-R_{23}(\tau_x, \tau_y)}
        ///  {0}{0}{1} R(\tau_x, \tau_y) \vecthree{x''}{y''}{1}\\
        ///  map_x(u,v)  \leftarrow x''' f_x + c_x  \\
        ///  map_y(u,v)  \leftarrow y''' f_y + c_y
        ///  \end{array}
        ///  \f]
        ///  where \f$(k_1, k_2, p_1, p_2[, k_3[, k_4, k_5, k_6[, s_1, s_2, s_3, s_4[, \tau_x, \tau_y]]]])\f$
        ///  are the distortion coefficients.
        ///  
        ///  In case of a stereo camera, this function is called twice: once for each camera head, after
        ///  #stereoRectify, which in its turn is called after #stereoCalibrate. But if the stereo camera
        ///  was not calibrated, it is still possible to compute the rectification transformations directly from
        ///  the fundamental matrix using #stereoRectifyUncalibrated. For each camera, the function computes
        ///  homography H as the rectification transformation in a pixel domain, not a rotation matrix R in 3D
        ///  space. R can be computed from H as
        ///  \f[\texttt{R} = \texttt{cameraMatrix} ^{-1} \cdot \texttt{H} \cdot \texttt{cameraMatrix}\f]
        ///  where cameraMatrix can be chosen arbitrarily.
        /// </remarks>
        /// <param name="cameraMatrix">
        /// Input camera matrix \f$A=\vecthreethree{f_x}{0}{c_x}{0}{f_y}{c_y}{0}{0}{1}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients
        ///  \f$(k_1, k_2, p_1, p_2[, k_3[, k_4, k_5, k_6[, s_1, s_2, s_3, s_4[, \tau_x, \tau_y]]]])\f$
        ///  of 4, 5, 8, 12 or 14 elements. If the vector is NULL/empty, the zero distortion coefficients are assumed.
        /// </param>
        /// <param name="R">
        /// Optional rectification transformation in the object space (3x3 matrix). R1 or R2 ,
        ///  computed by #stereoRectify can be passed here. If the matrix is empty, the identity transformation
        ///  is assumed. In #initUndistortRectifyMap R assumed to be an identity matrix.
        /// </param>
        /// <param name="newCameraMatrix">
        /// New camera matrix \f$A'=\vecthreethree{f_x'}{0}{c_x'}{0}{f_y'}{c_y'}{0}{0}{1}\f$.
        /// </param>
        /// <param name="size">
        /// Undistorted image size.
        /// </param>
        /// <param name="m1type">
        /// Type of the first output map that can be CV_32FC1, CV_32FC2 or CV_16SC2, see #convertMaps
        /// </param>
        /// <param name="map1">
        /// The first output map.
        /// </param>
        /// <param name="map2">
        /// The second output map.
        /// </param>
        public static void initUndistortRectifyMap(Mat cameraMatrix, Mat distCoeffs, Mat R, Mat newCameraMatrix, Size size, int m1type, Mat map1, Mat map2)
        {
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            newCameraMatrix?.ThrowIfDisposed();
            map1?.ThrowIfDisposed();
            map2?.ThrowIfDisposed();

            imgproc_Imgproc_initUndistortRectifyMap_10(cameraMatrix._nativeObj, distCoeffs._nativeObj, R._nativeObj, newCameraMatrix._nativeObj, size.width, size.height, m1type, map1._nativeObj, map2._nativeObj);

        }

        //
        // C++:  void cv::initInverseRectificationMap(Mat cameraMatrix, Mat distCoeffs, Mat R, Mat newCameraMatrix, Size size, int m1type, Mat& map1, Mat& map2)
        //

        /// <summary>
        ///  Computes the projection and inverse-rectification transformation map. In essense, this is the inverse of
        ///  #initUndistortRectifyMap to accomodate stereo-rectification of projectors ('inverse-cameras') in projector-camera pairs.
        /// </summary>
        /// <remarks>
        ///  The function computes the joint projection and inverse rectification transformation and represents the
        ///  result in the form of maps for #remap. The projected image looks like a distorted version of the original which,
        ///  once projected by a projector, should visually match the original. In case of a monocular camera, newCameraMatrix
        ///  is usually equal to cameraMatrix, or it can be computed by
        ///  #getOptimalNewCameraMatrix for a better control over scaling. In case of a projector-camera pair,
        ///  newCameraMatrix is normally set to P1 or P2 computed by #stereoRectify .
        ///  
        ///  The projector is oriented differently in the coordinate space, according to R. In case of projector-camera pairs,
        ///  this helps align the projector (in the same manner as #initUndistortRectifyMap for the camera) to create a stereo-rectified pair. This
        ///  allows epipolar lines on both images to become horizontal and have the same y-coordinate (in case of a horizontally aligned projector-camera pair).
        ///  
        ///  The function builds the maps for the inverse mapping algorithm that is used by #remap. That
        ///  is, for each pixel \f$(u, v)\f$ in the destination (projected and inverse-rectified) image, the function
        ///  computes the corresponding coordinates in the source image (that is, in the original digital image). The following process is applied:
        ///  
        ///  \f[
        ///  \begin{array}{l}
        ///  \text{newCameraMatrix}\\
        ///  x  \leftarrow (u - {c'}_x)/{f'}_x  \\
        ///  y  \leftarrow (v - {c'}_y)/{f'}_y  \\
        ///  \\\text{Undistortion}
        ///  \\\scriptsize{\textit{though equation shown is for radial undistortion, function implements cv::undistortPoints()}}\\
        ///  r^2  \leftarrow x^2 + y^2 \\
        ///  \theta \leftarrow \frac{1 + k_1 r^2 + k_2 r^4 + k_3 r^6}{1 + k_4 r^2 + k_5 r^4 + k_6 r^6}\\
        ///  x' \leftarrow \frac{x}{\theta} \\
        ///  y'  \leftarrow \frac{y}{\theta} \\
        ///  \\\text{Rectification}\\
        ///  {[X\,Y\,W]} ^T  \leftarrow R*[x' \, y' \, 1]^T  \\
        ///  x''  \leftarrow X/W  \\
        ///  y''  \leftarrow Y/W  \\
        ///  \\\text{cameraMatrix}\\
        ///  map_x(u,v)  \leftarrow x'' f_x + c_x  \\
        ///  map_y(u,v)  \leftarrow y'' f_y + c_y
        ///  \end{array}
        ///  \f]
        ///  where \f$(k_1, k_2, p_1, p_2[, k_3[, k_4, k_5, k_6[, s_1, s_2, s_3, s_4[, \tau_x, \tau_y]]]])\f$
        ///  are the distortion coefficients vector distCoeffs.
        ///  
        ///  In case of a stereo-rectified projector-camera pair, this function is called for the projector while #initUndistortRectifyMap is called for the camera head.
        ///  This is done after #stereoRectify, which in turn is called after #stereoCalibrate. If the projector-camera pair
        ///  is not calibrated, it is still possible to compute the rectification transformations directly from
        ///  the fundamental matrix using #stereoRectifyUncalibrated. For the projector and camera, the function computes
        ///  homography H as the rectification transformation in a pixel domain, not a rotation matrix R in 3D
        ///  space. R can be computed from H as
        ///  \f[\texttt{R} = \texttt{cameraMatrix} ^{-1} \cdot \texttt{H} \cdot \texttt{cameraMatrix}\f]
        ///  where cameraMatrix can be chosen arbitrarily.
        /// </remarks>
        /// <param name="cameraMatrix">
        /// Input camera matrix \f$A=\vecthreethree{f_x}{0}{c_x}{0}{f_y}{c_y}{0}{0}{1}\f$ .
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients
        ///  \f$(k_1, k_2, p_1, p_2[, k_3[, k_4, k_5, k_6[, s_1, s_2, s_3, s_4[, \tau_x, \tau_y]]]])\f$
        ///  of 4, 5, 8, 12 or 14 elements. If the vector is NULL/empty, the zero distortion coefficients are assumed.
        /// </param>
        /// <param name="R">
        /// Optional rectification transformation in the object space (3x3 matrix). R1 or R2,
        ///  computed by #stereoRectify can be passed here. If the matrix is empty, the identity transformation
        ///  is assumed.
        /// </param>
        /// <param name="newCameraMatrix">
        /// New camera matrix \f$A'=\vecthreethree{f_x'}{0}{c_x'}{0}{f_y'}{c_y'}{0}{0}{1}\f$.
        /// </param>
        /// <param name="size">
        /// Distorted image size.
        /// </param>
        /// <param name="m1type">
        /// Type of the first output map. Can be CV_32FC1, CV_32FC2 or CV_16SC2, see #convertMaps
        /// </param>
        /// <param name="map1">
        /// The first output map for #remap.
        /// </param>
        /// <param name="map2">
        /// The second output map for #remap.
        /// </param>
        public static void initInverseRectificationMap(Mat cameraMatrix, Mat distCoeffs, Mat R, Mat newCameraMatrix, Size size, int m1type, Mat map1, Mat map2)
        {
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            newCameraMatrix?.ThrowIfDisposed();
            map1?.ThrowIfDisposed();
            map2?.ThrowIfDisposed();

            imgproc_Imgproc_initInverseRectificationMap_10(cameraMatrix._nativeObj, distCoeffs._nativeObj, R._nativeObj, newCameraMatrix._nativeObj, size.width, size.height, m1type, map1._nativeObj, map2._nativeObj);

        }

        //
        // C++:  void cv::fisheye::initUndistortRectifyMap(Mat K, Mat D, Mat R, Mat P, Size size, int m1type, Mat& map1, Mat& map2)
        //

        /// <summary>
        ///  Computes undistortion and rectification maps for image transform by cv::remap(). If D is empty zero
        ///  distortion is used, if R or P is empty identity matrixes are used.
        /// </summary>
        /// <param name="K">
        /// Camera intrinsic matrix \f$cameramatrix{K}\f$.
        /// </param>
        /// <param name="D">
        /// Input vector of distortion coefficients \f$\distcoeffsfisheye\f$.
        /// </param>
        /// <param name="R">
        /// Rectification transformation in the object space: 3x3 1-channel, or vector: 3x1/1x3
        ///  1-channel or 1x1 3-channel
        /// </param>
        /// <param name="P">
        /// New camera intrinsic matrix (3x3) or new projection matrix (3x4)
        /// </param>
        /// <param name="size">
        /// Undistorted image size.
        /// </param>
        /// <param name="m1type">
        /// Type of the first output map that can be CV_32FC1 or CV_16SC2 . See convertMaps()
        ///  for details.
        /// </param>
        /// <param name="map1">
        /// The first output map.
        /// </param>
        /// <param name="map2">
        /// The second output map.
        /// </param>
        public static void fisheye_initUndistortRectifyMap(Mat K, Mat D, Mat R, Mat P, Size size, int m1type, Mat map1, Mat map2)
        {
            K?.ThrowIfDisposed();
            D?.ThrowIfDisposed();
            R?.ThrowIfDisposed();
            P?.ThrowIfDisposed();
            map1?.ThrowIfDisposed();
            map2?.ThrowIfDisposed();

            imgproc_Imgproc_fisheye_1initUndistortRectifyMap_10(K._nativeObj, D._nativeObj, R._nativeObj, P._nativeObj, size.width, size.height, m1type, map1._nativeObj, map2._nativeObj);

        }

        //
        // C++:  void cv::fisheye::undistortImage(Mat distorted, Mat& undistorted, Mat K, Mat D, Mat Knew = cv::Mat(), Size new_size = Size())
        //

        /// <summary>
        ///  Transforms an image to compensate for fisheye lens distortion.
        /// </summary>
        /// <param name="distorted">
        /// image with fisheye lens distortion.
        /// </param>
        /// <param name="undistorted">
        /// Output image with compensated fisheye lens distortion.
        /// </param>
        /// <param name="K">
        /// Camera intrinsic matrix \f$cameramatrix{K}\f$.
        /// </param>
        /// <param name="D">
        /// Input vector of distortion coefficients \f$\distcoeffsfisheye\f$.
        /// </param>
        /// <param name="Knew">
        /// Camera intrinsic matrix of the distorted image. By default, it is the identity matrix but you
        ///  may additionally scale and shift the result by using a different matrix.
        /// </param>
        /// <param name="new_size">
        /// the new size
        /// </param>
        /// <remarks>
        ///  The function transforms an image to compensate radial and tangential lens distortion.
        ///  
        ///  The function is simply a combination of #cv::fisheye::initUndistortRectifyMap (with unity R ) and remap
        ///  (with bilinear interpolation). See the former function for details of the transformation being
        ///  performed.
        ///  
        ///  See below the results of undistortImage.
        ///     -   a\) result of undistort of perspective camera model (all possible coefficients (k_1, k_2, k_3,
        ///          k_4, k_5, k_6) of distortion were optimized under calibration)
        ///      -   b\) result of #cv::fisheye::undistortImage of fisheye camera model (all possible coefficients (k_1, k_2,
        ///          k_3, k_4) of fisheye distortion were optimized under calibration)
        ///      -   c\) original image was captured with fisheye lens
        ///  
        ///  Pictures a) and b) almost the same. But if we consider points of image located far from the center
        ///  of image, we can notice that on image a) these points are distorted.
        ///  
        ///  ![image](pics/fisheye_undistorted.jpg)
        /// </remarks>
        public static void fisheye_undistortImage(Mat distorted, Mat undistorted, Mat K, Mat D, Mat Knew, Size new_size)
        {
            distorted?.ThrowIfDisposed();
            undistorted?.ThrowIfDisposed();
            K?.ThrowIfDisposed();
            D?.ThrowIfDisposed();
            Knew?.ThrowIfDisposed();

            imgproc_Imgproc_fisheye_1undistortImage_10(distorted._nativeObj, undistorted._nativeObj, K._nativeObj, D._nativeObj, Knew._nativeObj, new_size.width, new_size.height);

        }

        /// <summary>
        ///  Transforms an image to compensate for fisheye lens distortion.
        /// </summary>
        /// <param name="distorted">
        /// image with fisheye lens distortion.
        /// </param>
        /// <param name="undistorted">
        /// Output image with compensated fisheye lens distortion.
        /// </param>
        /// <param name="K">
        /// Camera intrinsic matrix \f$cameramatrix{K}\f$.
        /// </param>
        /// <param name="D">
        /// Input vector of distortion coefficients \f$\distcoeffsfisheye\f$.
        /// </param>
        /// <param name="Knew">
        /// Camera intrinsic matrix of the distorted image. By default, it is the identity matrix but you
        ///  may additionally scale and shift the result by using a different matrix.
        /// </param>
        /// <param name="new_size">
        /// the new size
        /// </param>
        /// <remarks>
        ///  The function transforms an image to compensate radial and tangential lens distortion.
        ///  
        ///  The function is simply a combination of #cv::fisheye::initUndistortRectifyMap (with unity R ) and remap
        ///  (with bilinear interpolation). See the former function for details of the transformation being
        ///  performed.
        ///  
        ///  See below the results of undistortImage.
        ///     -   a\) result of undistort of perspective camera model (all possible coefficients (k_1, k_2, k_3,
        ///          k_4, k_5, k_6) of distortion were optimized under calibration)
        ///      -   b\) result of #cv::fisheye::undistortImage of fisheye camera model (all possible coefficients (k_1, k_2,
        ///          k_3, k_4) of fisheye distortion were optimized under calibration)
        ///      -   c\) original image was captured with fisheye lens
        ///  
        ///  Pictures a) and b) almost the same. But if we consider points of image located far from the center
        ///  of image, we can notice that on image a) these points are distorted.
        ///  
        ///  ![image](pics/fisheye_undistorted.jpg)
        /// </remarks>
        public static void fisheye_undistortImage(Mat distorted, Mat undistorted, Mat K, Mat D, Mat Knew)
        {
            distorted?.ThrowIfDisposed();
            undistorted?.ThrowIfDisposed();
            K?.ThrowIfDisposed();
            D?.ThrowIfDisposed();
            Knew?.ThrowIfDisposed();

            imgproc_Imgproc_fisheye_1undistortImage_11(distorted._nativeObj, undistorted._nativeObj, K._nativeObj, D._nativeObj, Knew._nativeObj);

        }

        /// <summary>
        ///  Transforms an image to compensate for fisheye lens distortion.
        /// </summary>
        /// <param name="distorted">
        /// image with fisheye lens distortion.
        /// </param>
        /// <param name="undistorted">
        /// Output image with compensated fisheye lens distortion.
        /// </param>
        /// <param name="K">
        /// Camera intrinsic matrix \f$cameramatrix{K}\f$.
        /// </param>
        /// <param name="D">
        /// Input vector of distortion coefficients \f$\distcoeffsfisheye\f$.
        /// </param>
        /// <param name="Knew">
        /// Camera intrinsic matrix of the distorted image. By default, it is the identity matrix but you
        ///  may additionally scale and shift the result by using a different matrix.
        /// </param>
        /// <param name="new_size">
        /// the new size
        /// </param>
        /// <remarks>
        ///  The function transforms an image to compensate radial and tangential lens distortion.
        ///  
        ///  The function is simply a combination of #cv::fisheye::initUndistortRectifyMap (with unity R ) and remap
        ///  (with bilinear interpolation). See the former function for details of the transformation being
        ///  performed.
        ///  
        ///  See below the results of undistortImage.
        ///     -   a\) result of undistort of perspective camera model (all possible coefficients (k_1, k_2, k_3,
        ///          k_4, k_5, k_6) of distortion were optimized under calibration)
        ///      -   b\) result of #cv::fisheye::undistortImage of fisheye camera model (all possible coefficients (k_1, k_2,
        ///          k_3, k_4) of fisheye distortion were optimized under calibration)
        ///      -   c\) original image was captured with fisheye lens
        ///  
        ///  Pictures a) and b) almost the same. But if we consider points of image located far from the center
        ///  of image, we can notice that on image a) these points are distorted.
        ///  
        ///  ![image](pics/fisheye_undistorted.jpg)
        /// </remarks>
        public static void fisheye_undistortImage(Mat distorted, Mat undistorted, Mat K, Mat D)
        {
            distorted?.ThrowIfDisposed();
            undistorted?.ThrowIfDisposed();
            K?.ThrowIfDisposed();
            D?.ThrowIfDisposed();

            imgproc_Imgproc_fisheye_1undistortImage_12(distorted._nativeObj, undistorted._nativeObj, K._nativeObj, D._nativeObj);

        }

        //
        // C++:  void cv::getRectSubPix(Mat image, Size patchSize, Point2f center, Mat& patch, int patchType = -1)
        //

        /// <summary>
        ///  Retrieves a pixel rectangle from an image with sub-pixel accuracy.
        /// </summary>
        /// <remarks>
        ///  The function getRectSubPix extracts pixels from src:
        ///  
        ///  \f[patch(x, y) = src(x +  \texttt{center.x} - ( \texttt{dst.cols} -1)*0.5, y +  \texttt{center.y} - ( \texttt{dst.rows} -1)*0.5)\f]
        ///  
        ///  where the values of the pixels at non-integer coordinates are retrieved using bilinear
        ///  interpolation. Every channel of multi-channel images is processed independently. Also
        ///  the image should be a single channel or three channel image. While the center of the
        ///  rectangle must be inside the image, parts of the rectangle may be outside.
        /// </remarks>
        /// <param name="image">
        /// Source image.
        /// </param>
        /// <param name="patchSize">
        /// Size of the extracted patch.
        /// </param>
        /// <param name="center">
        /// Floating point coordinates of the center of the extracted rectangle within the
        ///  source image. The center must be inside the image.
        /// </param>
        /// <param name="patch">
        /// Extracted patch that has the size patchSize and the same number of channels as src .
        /// </param>
        /// <param name="patchType">
        /// Depth of the extracted pixels. By default, they have the same depth as src .
        /// </param>
        /// <remarks>
        ///  @sa  warpAffine, warpPerspective
        /// </remarks>
        public static void getRectSubPix(Mat image, Size patchSize, Point center, Mat patch, int patchType)
        {
            image?.ThrowIfDisposed();
            patch?.ThrowIfDisposed();

            imgproc_Imgproc_getRectSubPix_10(image._nativeObj, patchSize.width, patchSize.height, center.x, center.y, patch._nativeObj, patchType);

        }

        /// <summary>
        ///  Retrieves a pixel rectangle from an image with sub-pixel accuracy.
        /// </summary>
        /// <remarks>
        ///  The function getRectSubPix extracts pixels from src:
        ///  
        ///  \f[patch(x, y) = src(x +  \texttt{center.x} - ( \texttt{dst.cols} -1)*0.5, y +  \texttt{center.y} - ( \texttt{dst.rows} -1)*0.5)\f]
        ///  
        ///  where the values of the pixels at non-integer coordinates are retrieved using bilinear
        ///  interpolation. Every channel of multi-channel images is processed independently. Also
        ///  the image should be a single channel or three channel image. While the center of the
        ///  rectangle must be inside the image, parts of the rectangle may be outside.
        /// </remarks>
        /// <param name="image">
        /// Source image.
        /// </param>
        /// <param name="patchSize">
        /// Size of the extracted patch.
        /// </param>
        /// <param name="center">
        /// Floating point coordinates of the center of the extracted rectangle within the
        ///  source image. The center must be inside the image.
        /// </param>
        /// <param name="patch">
        /// Extracted patch that has the size patchSize and the same number of channels as src .
        /// </param>
        /// <param name="patchType">
        /// Depth of the extracted pixels. By default, they have the same depth as src .
        /// </param>
        /// <remarks>
        ///  @sa  warpAffine, warpPerspective
        /// </remarks>
        public static void getRectSubPix(Mat image, Size patchSize, Point center, Mat patch)
        {
            image?.ThrowIfDisposed();
            patch?.ThrowIfDisposed();

            imgproc_Imgproc_getRectSubPix_11(image._nativeObj, patchSize.width, patchSize.height, center.x, center.y, patch._nativeObj);

        }

        //
        // C++:  void cv::warpPolar(Mat src, Mat& dst, Size dsize, Point2f center, double maxRadius, int flags)
        //

        /// <remarks>
        ///  \brief Remaps an image to polar or semilog-polar coordinates space
        ///  
        ///  @anchor polar_remaps_reference_image
        ///  ![Polar remaps reference](pics/polar_remap_doc.png)
        ///  
        ///  Transform the source image using the following transformation:
        ///  \f[
        ///  dst(\rho , \phi ) = src(x,y)
        ///  \f]
        ///  
        ///  where
        ///  \f[
        ///  \begin{array}{l}
        ///  \vec{I} = (x - center.x, \;y - center.y) \\
        ///  \phi = Kangle \cdot \texttt{angle} (\vec{I}) \\
        ///  \rho = \left\{\begin{matrix}
        ///  Klin \cdot \texttt{magnitude} (\vec{I}) & default \\
        ///  Klog \cdot log_e(\texttt{magnitude} (\vec{I})) & if \; semilog \\
        ///  \end{matrix}\right.
        ///  \end{array}
        ///  \f]
        ///  
        ///  and
        ///  \f[
        ///  \begin{array}{l}
        ///  Kangle = dsize.height / 2\Pi \\
        ///  Klin = dsize.width / maxRadius \\
        ///  Klog = dsize.width / log_e(maxRadius) \\
        ///  \end{array}
        ///  \f]
        ///  
        ///  
        ///  \par Linear vs semilog mapping
        ///  
        ///  Polar mapping can be linear or semi-log. Add one of #WarpPolarMode to `flags` to specify the polar mapping mode.
        ///  
        ///  Linear is the default mode.
        ///  
        ///  The semilog mapping emulates the human "foveal" vision that permit very high acuity on the line of sight (central vision)
        ///  in contrast to peripheral vision where acuity is minor.
        ///  
        ///  \par Option on `dsize`:
        ///  
        ///  - if both values in `dsize <=0 ` (default),
        ///  the destination image will have (almost) same area of source bounding circle:
        ///  \f[\begin{array}{l}
        ///  dsize.area  \leftarrow (maxRadius^2 \cdot \Pi) \\
        ///  dsize.width = \texttt{cvRound}(maxRadius) \\
        ///  dsize.height = \texttt{cvRound}(maxRadius \cdot \Pi) \\
        ///  \end{array}\f]
        ///  
        ///  
        ///  - if only `dsize.height <= 0`,
        ///  the destination image area will be proportional to the bounding circle area but scaled by `Kx * Kx`:
        ///  \f[\begin{array}{l}
        ///  dsize.height = \texttt{cvRound}(dsize.width \cdot \Pi) \\
        ///  \end{array}
        ///  \f]
        ///  
        ///  - if both values in `dsize > 0 `,
        ///  the destination image will have the given size therefore the area of the bounding circle will be scaled to `dsize`.
        ///  
        ///  
        ///  \par Reverse mapping
        ///  
        ///  You can get reverse mapping adding #WARP_INVERSE_MAP to `flags`
        ///  \snippet polar_transforms.cpp InverseMap
        ///  
        ///  In addition, to calculate the original coordinate from a polar mapped coordinate \f$(rho, phi)->(x, y)\f$:
        ///  \snippet polar_transforms.cpp InverseCoordinate
        /// </remarks>
        /// <param name="src">
        /// Source image.
        /// </param>
        /// <param name="dst">
        /// Destination image. It will have same type as src.
        /// </param>
        /// <param name="dsize">
        /// The destination image size (see description for valid options).
        /// </param>
        /// <param name="center">
        /// The transformation center.
        /// </param>
        /// <param name="maxRadius">
        /// The radius of the bounding circle to transform. It determines the inverse magnitude scale parameter too.
        /// </param>
        /// <param name="flags">
        /// A combination of interpolation methods, #InterpolationFlags + #WarpPolarMode.
        ///              - Add #WARP_POLAR_LINEAR to select linear polar mapping (default)
        ///              - Add #WARP_POLAR_LOG to select semilog polar mapping
        ///              - Add #WARP_INVERSE_MAP for reverse mapping.
        ///  @note
        ///  -  The function can not operate in-place.
        ///  -  To calculate magnitude and angle in degrees #cartToPolar is used internally thus angles are measured from 0 to 360 with accuracy about 0.3 degrees.
        ///  -  This function uses #remap. Due to current implementation limitations the size of an input and output images should be less than 32767x32767.
        /// </param>
        /// <remarks>
        ///  @sa cv::remap
        /// </remarks>
        public static void warpPolar(Mat src, Mat dst, Size dsize, Point center, double maxRadius, int flags)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_warpPolar_10(src._nativeObj, dst._nativeObj, dsize.width, dsize.height, center.x, center.y, maxRadius, flags);

        }

        //
        // C++:  void cv::integral(Mat src, Mat& sum, Mat& sqsum, Mat& tilted, int sdepth = -1, int sqdepth = -1)
        //

        /// <summary>
        ///  Calculates the integral of an image.
        /// </summary>
        /// <remarks>
        ///  The function calculates one or more integral images for the source image as follows:
        ///  
        ///  \f[\texttt{sum} (X,Y) =  \sum _{x<X,y<Y}  \texttt{image} (x,y)\f]
        ///  
        ///  \f[\texttt{sqsum} (X,Y) =  \sum _{x<X,y<Y}  \texttt{image} (x,y)^2\f]
        ///  
        ///  \f[\texttt{tilted} (X,Y) =  \sum _{y<Y,abs(x-X+1) \leq Y-y-1}  \texttt{image} (x,y)\f]
        ///  
        ///  Using these integral images, you can calculate sum, mean, and standard deviation over a specific
        ///  up-right or rotated rectangular region of the image in a constant time, for example:
        ///  
        ///  \f[\sum _{x_1 \leq x < x_2,  \, y_1  \leq y < y_2}  \texttt{image} (x,y) =  \texttt{sum} (x_2,y_2)- \texttt{sum} (x_1,y_2)- \texttt{sum} (x_2,y_1)+ \texttt{sum} (x_1,y_1)\f]
        ///  
        ///  It makes possible to do a fast blurring or fast block correlation with a variable window size, for
        ///  example. In case of multi-channel images, sums for each channel are accumulated independently.
        ///  
        ///  As a practical example, the next figure shows the calculation of the integral of a straight
        ///  rectangle Rect(4,4,3,2) and of a tilted rectangle Rect(5,1,2,3) . The selected pixels in the
        ///  original image are shown, as well as the relative pixels in the integral images sum and tilted .
        ///  
        ///  ![integral calculation example](pics/integral.png)
        /// </remarks>
        /// <param name="src">
        /// input image as \f$W \times H\f$, 8-bit or floating-point (32f or 64f).
        /// </param>
        /// <param name="sum">
        /// integral image as \f$(W+1)\times (H+1)\f$ , 32-bit integer or floating-point (32f or 64f).
        /// </param>
        /// <param name="sqsum">
        /// integral image for squared pixel values; it is \f$(W+1)\times (H+1)\f$, double-precision
        ///  floating-point (64f) array.
        /// </param>
        /// <param name="tilted">
        /// integral for the image rotated by 45 degrees; it is \f$(W+1)\times (H+1)\f$ array with
        ///  the same data type as sum.
        /// </param>
        /// <param name="sdepth">
        /// desired depth of the integral and the tilted integral images, CV_32S, CV_32F, or
        ///  CV_64F.
        /// </param>
        /// <param name="sqdepth">
        /// desired depth of the integral image of squared pixel values, CV_32F or CV_64F.
        /// </param>
        public static void integral3(Mat src, Mat sum, Mat sqsum, Mat tilted, int sdepth, int sqdepth)
        {
            src?.ThrowIfDisposed();
            sum?.ThrowIfDisposed();
            sqsum?.ThrowIfDisposed();
            tilted?.ThrowIfDisposed();

            imgproc_Imgproc_integral3_10(src._nativeObj, sum._nativeObj, sqsum._nativeObj, tilted._nativeObj, sdepth, sqdepth);

        }

        /// <summary>
        ///  Calculates the integral of an image.
        /// </summary>
        /// <remarks>
        ///  The function calculates one or more integral images for the source image as follows:
        ///  
        ///  \f[\texttt{sum} (X,Y) =  \sum _{x<X,y<Y}  \texttt{image} (x,y)\f]
        ///  
        ///  \f[\texttt{sqsum} (X,Y) =  \sum _{x<X,y<Y}  \texttt{image} (x,y)^2\f]
        ///  
        ///  \f[\texttt{tilted} (X,Y) =  \sum _{y<Y,abs(x-X+1) \leq Y-y-1}  \texttt{image} (x,y)\f]
        ///  
        ///  Using these integral images, you can calculate sum, mean, and standard deviation over a specific
        ///  up-right or rotated rectangular region of the image in a constant time, for example:
        ///  
        ///  \f[\sum _{x_1 \leq x < x_2,  \, y_1  \leq y < y_2}  \texttt{image} (x,y) =  \texttt{sum} (x_2,y_2)- \texttt{sum} (x_1,y_2)- \texttt{sum} (x_2,y_1)+ \texttt{sum} (x_1,y_1)\f]
        ///  
        ///  It makes possible to do a fast blurring or fast block correlation with a variable window size, for
        ///  example. In case of multi-channel images, sums for each channel are accumulated independently.
        ///  
        ///  As a practical example, the next figure shows the calculation of the integral of a straight
        ///  rectangle Rect(4,4,3,2) and of a tilted rectangle Rect(5,1,2,3) . The selected pixels in the
        ///  original image are shown, as well as the relative pixels in the integral images sum and tilted .
        ///  
        ///  ![integral calculation example](pics/integral.png)
        /// </remarks>
        /// <param name="src">
        /// input image as \f$W \times H\f$, 8-bit or floating-point (32f or 64f).
        /// </param>
        /// <param name="sum">
        /// integral image as \f$(W+1)\times (H+1)\f$ , 32-bit integer or floating-point (32f or 64f).
        /// </param>
        /// <param name="sqsum">
        /// integral image for squared pixel values; it is \f$(W+1)\times (H+1)\f$, double-precision
        ///  floating-point (64f) array.
        /// </param>
        /// <param name="tilted">
        /// integral for the image rotated by 45 degrees; it is \f$(W+1)\times (H+1)\f$ array with
        ///  the same data type as sum.
        /// </param>
        /// <param name="sdepth">
        /// desired depth of the integral and the tilted integral images, CV_32S, CV_32F, or
        ///  CV_64F.
        /// </param>
        /// <param name="sqdepth">
        /// desired depth of the integral image of squared pixel values, CV_32F or CV_64F.
        /// </param>
        public static void integral3(Mat src, Mat sum, Mat sqsum, Mat tilted, int sdepth)
        {
            src?.ThrowIfDisposed();
            sum?.ThrowIfDisposed();
            sqsum?.ThrowIfDisposed();
            tilted?.ThrowIfDisposed();

            imgproc_Imgproc_integral3_11(src._nativeObj, sum._nativeObj, sqsum._nativeObj, tilted._nativeObj, sdepth);

        }

        /// <summary>
        ///  Calculates the integral of an image.
        /// </summary>
        /// <remarks>
        ///  The function calculates one or more integral images for the source image as follows:
        ///  
        ///  \f[\texttt{sum} (X,Y) =  \sum _{x<X,y<Y}  \texttt{image} (x,y)\f]
        ///  
        ///  \f[\texttt{sqsum} (X,Y) =  \sum _{x<X,y<Y}  \texttt{image} (x,y)^2\f]
        ///  
        ///  \f[\texttt{tilted} (X,Y) =  \sum _{y<Y,abs(x-X+1) \leq Y-y-1}  \texttt{image} (x,y)\f]
        ///  
        ///  Using these integral images, you can calculate sum, mean, and standard deviation over a specific
        ///  up-right or rotated rectangular region of the image in a constant time, for example:
        ///  
        ///  \f[\sum _{x_1 \leq x < x_2,  \, y_1  \leq y < y_2}  \texttt{image} (x,y) =  \texttt{sum} (x_2,y_2)- \texttt{sum} (x_1,y_2)- \texttt{sum} (x_2,y_1)+ \texttt{sum} (x_1,y_1)\f]
        ///  
        ///  It makes possible to do a fast blurring or fast block correlation with a variable window size, for
        ///  example. In case of multi-channel images, sums for each channel are accumulated independently.
        ///  
        ///  As a practical example, the next figure shows the calculation of the integral of a straight
        ///  rectangle Rect(4,4,3,2) and of a tilted rectangle Rect(5,1,2,3) . The selected pixels in the
        ///  original image are shown, as well as the relative pixels in the integral images sum and tilted .
        ///  
        ///  ![integral calculation example](pics/integral.png)
        /// </remarks>
        /// <param name="src">
        /// input image as \f$W \times H\f$, 8-bit or floating-point (32f or 64f).
        /// </param>
        /// <param name="sum">
        /// integral image as \f$(W+1)\times (H+1)\f$ , 32-bit integer or floating-point (32f or 64f).
        /// </param>
        /// <param name="sqsum">
        /// integral image for squared pixel values; it is \f$(W+1)\times (H+1)\f$, double-precision
        ///  floating-point (64f) array.
        /// </param>
        /// <param name="tilted">
        /// integral for the image rotated by 45 degrees; it is \f$(W+1)\times (H+1)\f$ array with
        ///  the same data type as sum.
        /// </param>
        /// <param name="sdepth">
        /// desired depth of the integral and the tilted integral images, CV_32S, CV_32F, or
        ///  CV_64F.
        /// </param>
        /// <param name="sqdepth">
        /// desired depth of the integral image of squared pixel values, CV_32F or CV_64F.
        /// </param>
        public static void integral3(Mat src, Mat sum, Mat sqsum, Mat tilted)
        {
            src?.ThrowIfDisposed();
            sum?.ThrowIfDisposed();
            sqsum?.ThrowIfDisposed();
            tilted?.ThrowIfDisposed();

            imgproc_Imgproc_integral3_12(src._nativeObj, sum._nativeObj, sqsum._nativeObj, tilted._nativeObj);

        }

        //
        // C++:  void cv::integral(Mat src, Mat& sum, int sdepth = -1)
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static void integral(Mat src, Mat sum, int sdepth)
        {
            src?.ThrowIfDisposed();
            sum?.ThrowIfDisposed();

            imgproc_Imgproc_integral_10(src._nativeObj, sum._nativeObj, sdepth);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static void integral(Mat src, Mat sum)
        {
            src?.ThrowIfDisposed();
            sum?.ThrowIfDisposed();

            imgproc_Imgproc_integral_11(src._nativeObj, sum._nativeObj);

        }

        //
        // C++:  void cv::integral(Mat src, Mat& sum, Mat& sqsum, int sdepth = -1, int sqdepth = -1)
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static void integral2(Mat src, Mat sum, Mat sqsum, int sdepth, int sqdepth)
        {
            src?.ThrowIfDisposed();
            sum?.ThrowIfDisposed();
            sqsum?.ThrowIfDisposed();

            imgproc_Imgproc_integral2_10(src._nativeObj, sum._nativeObj, sqsum._nativeObj, sdepth, sqdepth);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static void integral2(Mat src, Mat sum, Mat sqsum, int sdepth)
        {
            src?.ThrowIfDisposed();
            sum?.ThrowIfDisposed();
            sqsum?.ThrowIfDisposed();

            imgproc_Imgproc_integral2_11(src._nativeObj, sum._nativeObj, sqsum._nativeObj, sdepth);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static void integral2(Mat src, Mat sum, Mat sqsum)
        {
            src?.ThrowIfDisposed();
            sum?.ThrowIfDisposed();
            sqsum?.ThrowIfDisposed();

            imgproc_Imgproc_integral2_12(src._nativeObj, sum._nativeObj, sqsum._nativeObj);

        }

        //
        // C++:  void cv::accumulate(Mat src, Mat& dst, Mat mask = Mat())
        //

        /// <summary>
        ///  Adds an image to the accumulator image.
        /// </summary>
        /// <remarks>
        ///  The function adds src or some of its elements to dst :
        ///  
        ///  \f[\texttt{dst} (x,y)  \leftarrow \texttt{dst} (x,y) +  \texttt{src} (x,y)  \quad \text{if} \quad \texttt{mask} (x,y)  \ne 0\f]
        ///  
        ///  The function supports multi-channel images. Each channel is processed independently.
        ///  
        ///  The function cv::accumulate can be used, for example, to collect statistics of a scene background
        ///  viewed by a still camera and for the further foreground-background segmentation.
        /// </remarks>
        /// <param name="src">
        /// Input image of type CV_8UC(n), CV_16UC(n), CV_32FC(n) or CV_64FC(n), where n is a positive integer.
        /// </param>
        /// <param name="dst">
        /// %Accumulator image with the same number of channels as input image, and a depth of CV_32F or CV_64F.
        /// </param>
        /// <param name="mask">
        /// Optional operation mask.
        /// </param>
        /// <remarks>
        ///  @sa  accumulateSquare, accumulateProduct, accumulateWeighted
        /// </remarks>
        public static void accumulate(Mat src, Mat dst, Mat mask)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();

            imgproc_Imgproc_accumulate_10(src._nativeObj, dst._nativeObj, mask._nativeObj);

        }

        /// <summary>
        ///  Adds an image to the accumulator image.
        /// </summary>
        /// <remarks>
        ///  The function adds src or some of its elements to dst :
        ///  
        ///  \f[\texttt{dst} (x,y)  \leftarrow \texttt{dst} (x,y) +  \texttt{src} (x,y)  \quad \text{if} \quad \texttt{mask} (x,y)  \ne 0\f]
        ///  
        ///  The function supports multi-channel images. Each channel is processed independently.
        ///  
        ///  The function cv::accumulate can be used, for example, to collect statistics of a scene background
        ///  viewed by a still camera and for the further foreground-background segmentation.
        /// </remarks>
        /// <param name="src">
        /// Input image of type CV_8UC(n), CV_16UC(n), CV_32FC(n) or CV_64FC(n), where n is a positive integer.
        /// </param>
        /// <param name="dst">
        /// %Accumulator image with the same number of channels as input image, and a depth of CV_32F or CV_64F.
        /// </param>
        /// <param name="mask">
        /// Optional operation mask.
        /// </param>
        /// <remarks>
        ///  @sa  accumulateSquare, accumulateProduct, accumulateWeighted
        /// </remarks>
        public static void accumulate(Mat src, Mat dst)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_accumulate_11(src._nativeObj, dst._nativeObj);

        }

        //
        // C++:  void cv::accumulateSquare(Mat src, Mat& dst, Mat mask = Mat())
        //

        /// <summary>
        ///  Adds the square of a source image to the accumulator image.
        /// </summary>
        /// <remarks>
        ///  The function adds the input image src or its selected region, raised to a power of 2, to the
        ///  accumulator dst :
        ///  
        ///  \f[\texttt{dst} (x,y)  \leftarrow \texttt{dst} (x,y) +  \texttt{src} (x,y)^2  \quad \text{if} \quad \texttt{mask} (x,y)  \ne 0\f]
        ///  
        ///  The function supports multi-channel images. Each channel is processed independently.
        /// </remarks>
        /// <param name="src">
        /// Input image as 1- or 3-channel, 8-bit or 32-bit floating point.
        /// </param>
        /// <param name="dst">
        /// %Accumulator image with the same number of channels as input image, 32-bit or 64-bit
        ///  floating-point.
        /// </param>
        /// <param name="mask">
        /// Optional operation mask.
        /// </param>
        /// <remarks>
        ///  @sa  accumulateSquare, accumulateProduct, accumulateWeighted
        /// </remarks>
        public static void accumulateSquare(Mat src, Mat dst, Mat mask)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();

            imgproc_Imgproc_accumulateSquare_10(src._nativeObj, dst._nativeObj, mask._nativeObj);

        }

        /// <summary>
        ///  Adds the square of a source image to the accumulator image.
        /// </summary>
        /// <remarks>
        ///  The function adds the input image src or its selected region, raised to a power of 2, to the
        ///  accumulator dst :
        ///  
        ///  \f[\texttt{dst} (x,y)  \leftarrow \texttt{dst} (x,y) +  \texttt{src} (x,y)^2  \quad \text{if} \quad \texttt{mask} (x,y)  \ne 0\f]
        ///  
        ///  The function supports multi-channel images. Each channel is processed independently.
        /// </remarks>
        /// <param name="src">
        /// Input image as 1- or 3-channel, 8-bit or 32-bit floating point.
        /// </param>
        /// <param name="dst">
        /// %Accumulator image with the same number of channels as input image, 32-bit or 64-bit
        ///  floating-point.
        /// </param>
        /// <param name="mask">
        /// Optional operation mask.
        /// </param>
        /// <remarks>
        ///  @sa  accumulateSquare, accumulateProduct, accumulateWeighted
        /// </remarks>
        public static void accumulateSquare(Mat src, Mat dst)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_accumulateSquare_11(src._nativeObj, dst._nativeObj);

        }

        //
        // C++:  void cv::accumulateProduct(Mat src1, Mat src2, Mat& dst, Mat mask = Mat())
        //

        /// <summary>
        ///  Adds the per-element product of two input images to the accumulator image.
        /// </summary>
        /// <remarks>
        ///  The function adds the product of two images or their selected regions to the accumulator dst :
        ///  
        ///  \f[\texttt{dst} (x,y)  \leftarrow \texttt{dst} (x,y) +  \texttt{src1} (x,y)  \cdot \texttt{src2} (x,y)  \quad \text{if} \quad \texttt{mask} (x,y)  \ne 0\f]
        ///  
        ///  The function supports multi-channel images. Each channel is processed independently.
        /// </remarks>
        /// <param name="src1">
        /// First input image, 1- or 3-channel, 8-bit or 32-bit floating point.
        /// </param>
        /// <param name="src2">
        /// Second input image of the same type and the same size as src1 .
        /// </param>
        /// <param name="dst">
        /// %Accumulator image with the same number of channels as input images, 32-bit or 64-bit
        ///  floating-point.
        /// </param>
        /// <param name="mask">
        /// Optional operation mask.
        /// </param>
        /// <remarks>
        ///  @sa  accumulate, accumulateSquare, accumulateWeighted
        /// </remarks>
        public static void accumulateProduct(Mat src1, Mat src2, Mat dst, Mat mask)
        {
            src1?.ThrowIfDisposed();
            src2?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();

            imgproc_Imgproc_accumulateProduct_10(src1._nativeObj, src2._nativeObj, dst._nativeObj, mask._nativeObj);

        }

        /// <summary>
        ///  Adds the per-element product of two input images to the accumulator image.
        /// </summary>
        /// <remarks>
        ///  The function adds the product of two images or their selected regions to the accumulator dst :
        ///  
        ///  \f[\texttt{dst} (x,y)  \leftarrow \texttt{dst} (x,y) +  \texttt{src1} (x,y)  \cdot \texttt{src2} (x,y)  \quad \text{if} \quad \texttt{mask} (x,y)  \ne 0\f]
        ///  
        ///  The function supports multi-channel images. Each channel is processed independently.
        /// </remarks>
        /// <param name="src1">
        /// First input image, 1- or 3-channel, 8-bit or 32-bit floating point.
        /// </param>
        /// <param name="src2">
        /// Second input image of the same type and the same size as src1 .
        /// </param>
        /// <param name="dst">
        /// %Accumulator image with the same number of channels as input images, 32-bit or 64-bit
        ///  floating-point.
        /// </param>
        /// <param name="mask">
        /// Optional operation mask.
        /// </param>
        /// <remarks>
        ///  @sa  accumulate, accumulateSquare, accumulateWeighted
        /// </remarks>
        public static void accumulateProduct(Mat src1, Mat src2, Mat dst)
        {
            src1?.ThrowIfDisposed();
            src2?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_accumulateProduct_11(src1._nativeObj, src2._nativeObj, dst._nativeObj);

        }

        //
        // C++:  void cv::accumulateWeighted(Mat src, Mat& dst, double alpha, Mat mask = Mat())
        //

        /// <summary>
        ///  Updates a running average.
        /// </summary>
        /// <remarks>
        ///  The function calculates the weighted sum of the input image src and the accumulator dst so that dst
        ///  becomes a running average of a frame sequence:
        ///  
        ///  \f[\texttt{dst} (x,y)  \leftarrow (1- \texttt{alpha} )  \cdot \texttt{dst} (x,y) +  \texttt{alpha} \cdot \texttt{src} (x,y)  \quad \text{if} \quad \texttt{mask} (x,y)  \ne 0\f]
        ///  
        ///  That is, alpha regulates the update speed (how fast the accumulator "forgets" about earlier images).
        ///  The function supports multi-channel images. Each channel is processed independently.
        /// </remarks>
        /// <param name="src">
        /// Input image as 1- or 3-channel, 8-bit or 32-bit floating point.
        /// </param>
        /// <param name="dst">
        /// %Accumulator image with the same number of channels as input image, 32-bit or 64-bit
        ///  floating-point.
        /// </param>
        /// <param name="alpha">
        /// Weight of the input image.
        /// </param>
        /// <param name="mask">
        /// Optional operation mask.
        /// </param>
        /// <remarks>
        ///  @sa  accumulate, accumulateSquare, accumulateProduct
        /// </remarks>
        public static void accumulateWeighted(Mat src, Mat dst, double alpha, Mat mask)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();

            imgproc_Imgproc_accumulateWeighted_10(src._nativeObj, dst._nativeObj, alpha, mask._nativeObj);

        }

        /// <summary>
        ///  Updates a running average.
        /// </summary>
        /// <remarks>
        ///  The function calculates the weighted sum of the input image src and the accumulator dst so that dst
        ///  becomes a running average of a frame sequence:
        ///  
        ///  \f[\texttt{dst} (x,y)  \leftarrow (1- \texttt{alpha} )  \cdot \texttt{dst} (x,y) +  \texttt{alpha} \cdot \texttt{src} (x,y)  \quad \text{if} \quad \texttt{mask} (x,y)  \ne 0\f]
        ///  
        ///  That is, alpha regulates the update speed (how fast the accumulator "forgets" about earlier images).
        ///  The function supports multi-channel images. Each channel is processed independently.
        /// </remarks>
        /// <param name="src">
        /// Input image as 1- or 3-channel, 8-bit or 32-bit floating point.
        /// </param>
        /// <param name="dst">
        /// %Accumulator image with the same number of channels as input image, 32-bit or 64-bit
        ///  floating-point.
        /// </param>
        /// <param name="alpha">
        /// Weight of the input image.
        /// </param>
        /// <param name="mask">
        /// Optional operation mask.
        /// </param>
        /// <remarks>
        ///  @sa  accumulate, accumulateSquare, accumulateProduct
        /// </remarks>
        public static void accumulateWeighted(Mat src, Mat dst, double alpha)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_accumulateWeighted_11(src._nativeObj, dst._nativeObj, alpha);

        }

        //
        // C++:  Point2d cv::phaseCorrelate(Mat src1, Mat src2, Mat window = Mat(), double* response = 0)
        //

        /// <summary>
        ///  The function is used to detect translational shifts that occur between two images.
        /// </summary>
        /// <remarks>
        ///  The operation takes advantage of the Fourier shift theorem for detecting the translational shift in
        ///  the frequency domain. It can be used for fast image registration as well as motion estimation. For
        ///  more information please see &lt;https://en.wikipedia.org/wiki/Phase_correlation&gt;
        ///  
        ///  Calculates the cross-power spectrum of two supplied source arrays. The arrays are padded if needed
        ///  with getOptimalDFTSize.
        ///  
        ///  The function performs the following equations:
        ///  - First it applies a Hanning window to each image to remove possible edge effects, if it's provided
        ///  by user. See @ref createHanningWindow and &lt;https://en.wikipedia.org/wiki/Hann_function&gt;. This window may
        ///  be cached until the array size changes to speed up processing time.
        ///  - Next it computes the forward DFTs of each source array:
        ///  \f[\mathbf{G}_a = \mathcal{F}\{src_1\}, \; \mathbf{G}_b = \mathcal{F}\{src_2\}\f]
        ///  where \f$\mathcal{F}\f$ is the forward DFT.
        ///  - It then computes the cross-power spectrum of each frequency domain array:
        ///  \f[R = \frac{ \mathbf{G}_a \mathbf{G}_b^*}{|\mathbf{G}_a \mathbf{G}_b^*|}\f]
        ///  - Next the cross-correlation is converted back into the time domain via the inverse DFT:
        ///  \f[r = \mathcal{F}^{-1}\{R\}\f]
        ///  - Finally, it computes the peak location and computes a 5x5 weighted centroid around the peak to
        ///  achieve sub-pixel accuracy.
        ///  \f[(\Delta x, \Delta y) = \texttt{weightedCentroid} \{\arg \max_{(x, y)}\{r\}\}\f]
        ///  - If non-zero, the response parameter is computed as the sum of the elements of r within the 5x5
        ///  centroid around the peak location. It is normalized to a maximum of 1 (meaning there is a single
        ///  peak) and will be smaller when there are multiple peaks.
        /// </remarks>
        /// <param name="src1">
        /// Source floating point array (CV_32FC1 or CV_64FC1)
        /// </param>
        /// <param name="src2">
        /// Source floating point array (CV_32FC1 or CV_64FC1)
        /// </param>
        /// <param name="window">
        /// Floating point array with windowing coefficients to reduce edge effects (optional).
        /// </param>
        /// <param name="response">
        /// Signal power within the 5x5 centroid around the peak, between 0 and 1 (optional).
        /// </param>
        /// <returns>
        ///  detected phase shift (sub-pixel) between the two arrays.
        /// </returns>
        /// <remarks>
        ///  @sa dft, getOptimalDFTSize, idft, mulSpectrums createHanningWindow
        /// </remarks>
        public static Point phaseCorrelate(Mat src1, Mat src2, Mat window, double[] response)
        {
            src1?.ThrowIfDisposed();
            src2?.ThrowIfDisposed();
            window?.ThrowIfDisposed();
            double[] response_out = new double[1];
            double[] tmpArray = new double[2];
            imgproc_Imgproc_phaseCorrelate_10(src1._nativeObj, src2._nativeObj, window._nativeObj, response_out, tmpArray);
            Point retVal = new Point(tmpArray);
            if (response != null)
            {
                response[0] = (double)response_out[0];
            }

            return retVal;
        }

        /// <summary>
        ///  The function is used to detect translational shifts that occur between two images.
        /// </summary>
        /// <remarks>
        ///  The operation takes advantage of the Fourier shift theorem for detecting the translational shift in
        ///  the frequency domain. It can be used for fast image registration as well as motion estimation. For
        ///  more information please see &lt;https://en.wikipedia.org/wiki/Phase_correlation&gt;
        ///  
        ///  Calculates the cross-power spectrum of two supplied source arrays. The arrays are padded if needed
        ///  with getOptimalDFTSize.
        ///  
        ///  The function performs the following equations:
        ///  - First it applies a Hanning window to each image to remove possible edge effects, if it's provided
        ///  by user. See @ref createHanningWindow and &lt;https://en.wikipedia.org/wiki/Hann_function&gt;. This window may
        ///  be cached until the array size changes to speed up processing time.
        ///  - Next it computes the forward DFTs of each source array:
        ///  \f[\mathbf{G}_a = \mathcal{F}\{src_1\}, \; \mathbf{G}_b = \mathcal{F}\{src_2\}\f]
        ///  where \f$\mathcal{F}\f$ is the forward DFT.
        ///  - It then computes the cross-power spectrum of each frequency domain array:
        ///  \f[R = \frac{ \mathbf{G}_a \mathbf{G}_b^*}{|\mathbf{G}_a \mathbf{G}_b^*|}\f]
        ///  - Next the cross-correlation is converted back into the time domain via the inverse DFT:
        ///  \f[r = \mathcal{F}^{-1}\{R\}\f]
        ///  - Finally, it computes the peak location and computes a 5x5 weighted centroid around the peak to
        ///  achieve sub-pixel accuracy.
        ///  \f[(\Delta x, \Delta y) = \texttt{weightedCentroid} \{\arg \max_{(x, y)}\{r\}\}\f]
        ///  - If non-zero, the response parameter is computed as the sum of the elements of r within the 5x5
        ///  centroid around the peak location. It is normalized to a maximum of 1 (meaning there is a single
        ///  peak) and will be smaller when there are multiple peaks.
        /// </remarks>
        /// <param name="src1">
        /// Source floating point array (CV_32FC1 or CV_64FC1)
        /// </param>
        /// <param name="src2">
        /// Source floating point array (CV_32FC1 or CV_64FC1)
        /// </param>
        /// <param name="window">
        /// Floating point array with windowing coefficients to reduce edge effects (optional).
        /// </param>
        /// <param name="response">
        /// Signal power within the 5x5 centroid around the peak, between 0 and 1 (optional).
        /// </param>
        /// <returns>
        ///  detected phase shift (sub-pixel) between the two arrays.
        /// </returns>
        /// <remarks>
        ///  @sa dft, getOptimalDFTSize, idft, mulSpectrums createHanningWindow
        /// </remarks>
        public static Point phaseCorrelate(Mat src1, Mat src2, Mat window)
        {
            src1?.ThrowIfDisposed();
            src2?.ThrowIfDisposed();
            window?.ThrowIfDisposed();

            double[] tmpArray = new double[2];
            imgproc_Imgproc_phaseCorrelate_11(src1._nativeObj, src2._nativeObj, window._nativeObj, tmpArray);
            Point retVal = new Point(tmpArray);

            return retVal;
        }

        /// <summary>
        ///  The function is used to detect translational shifts that occur between two images.
        /// </summary>
        /// <remarks>
        ///  The operation takes advantage of the Fourier shift theorem for detecting the translational shift in
        ///  the frequency domain. It can be used for fast image registration as well as motion estimation. For
        ///  more information please see &lt;https://en.wikipedia.org/wiki/Phase_correlation&gt;
        ///  
        ///  Calculates the cross-power spectrum of two supplied source arrays. The arrays are padded if needed
        ///  with getOptimalDFTSize.
        ///  
        ///  The function performs the following equations:
        ///  - First it applies a Hanning window to each image to remove possible edge effects, if it's provided
        ///  by user. See @ref createHanningWindow and &lt;https://en.wikipedia.org/wiki/Hann_function&gt;. This window may
        ///  be cached until the array size changes to speed up processing time.
        ///  - Next it computes the forward DFTs of each source array:
        ///  \f[\mathbf{G}_a = \mathcal{F}\{src_1\}, \; \mathbf{G}_b = \mathcal{F}\{src_2\}\f]
        ///  where \f$\mathcal{F}\f$ is the forward DFT.
        ///  - It then computes the cross-power spectrum of each frequency domain array:
        ///  \f[R = \frac{ \mathbf{G}_a \mathbf{G}_b^*}{|\mathbf{G}_a \mathbf{G}_b^*|}\f]
        ///  - Next the cross-correlation is converted back into the time domain via the inverse DFT:
        ///  \f[r = \mathcal{F}^{-1}\{R\}\f]
        ///  - Finally, it computes the peak location and computes a 5x5 weighted centroid around the peak to
        ///  achieve sub-pixel accuracy.
        ///  \f[(\Delta x, \Delta y) = \texttt{weightedCentroid} \{\arg \max_{(x, y)}\{r\}\}\f]
        ///  - If non-zero, the response parameter is computed as the sum of the elements of r within the 5x5
        ///  centroid around the peak location. It is normalized to a maximum of 1 (meaning there is a single
        ///  peak) and will be smaller when there are multiple peaks.
        /// </remarks>
        /// <param name="src1">
        /// Source floating point array (CV_32FC1 or CV_64FC1)
        /// </param>
        /// <param name="src2">
        /// Source floating point array (CV_32FC1 or CV_64FC1)
        /// </param>
        /// <param name="window">
        /// Floating point array with windowing coefficients to reduce edge effects (optional).
        /// </param>
        /// <param name="response">
        /// Signal power within the 5x5 centroid around the peak, between 0 and 1 (optional).
        /// </param>
        /// <returns>
        ///  detected phase shift (sub-pixel) between the two arrays.
        /// </returns>
        /// <remarks>
        ///  @sa dft, getOptimalDFTSize, idft, mulSpectrums createHanningWindow
        /// </remarks>
        public static Point phaseCorrelate(Mat src1, Mat src2)
        {
            src1?.ThrowIfDisposed();
            src2?.ThrowIfDisposed();

            double[] tmpArray = new double[2];
            imgproc_Imgproc_phaseCorrelate_12(src1._nativeObj, src2._nativeObj, tmpArray);
            Point retVal = new Point(tmpArray);

            return retVal;
        }

        //
        // C++:  Point2d cv::phaseCorrelateIterative(Mat src1, Mat src2, int L2size = 7, int maxIters = 10)
        //

        /// <summary>
        ///  Detects translational shifts between two images.
        /// </summary>
        /// <remarks>
        ///  This function extends the standard @ref phaseCorrelate method by improving sub-pixel accuracy
        ///  through iterative shift refinement in the phase-correlation space, as described in
        ///  @cite hrazdira2020iterative.
        /// </remarks>
        /// <param name="src1">
        /// Source floating point array (CV_32FC1 or CV_64FC1)
        /// </param>
        /// <param name="src2">
        /// Source floating point array (CV_32FC1 or CV_64FC1)
        /// </param>
        /// <param name="L2size">
        /// The size of the correlation neighborhood used by the iterative shift refinement algorithm.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of iterations the iterative refinement algorithm will run.
        /// </param>
        /// <returns>
        ///  detected sub-pixel shift between the two arrays.
        /// </returns>
        /// <remarks>
        ///  @sa phaseCorrelate, dft, idft, createHanningWindow
        /// </remarks>
        public static Point phaseCorrelateIterative(Mat src1, Mat src2, int L2size, int maxIters)
        {
            src1?.ThrowIfDisposed();
            src2?.ThrowIfDisposed();

            double[] tmpArray = new double[2];
            imgproc_Imgproc_phaseCorrelateIterative_10(src1._nativeObj, src2._nativeObj, L2size, maxIters, tmpArray);
            Point retVal = new Point(tmpArray);

            return retVal;
        }

        /// <summary>
        ///  Detects translational shifts between two images.
        /// </summary>
        /// <remarks>
        ///  This function extends the standard @ref phaseCorrelate method by improving sub-pixel accuracy
        ///  through iterative shift refinement in the phase-correlation space, as described in
        ///  @cite hrazdira2020iterative.
        /// </remarks>
        /// <param name="src1">
        /// Source floating point array (CV_32FC1 or CV_64FC1)
        /// </param>
        /// <param name="src2">
        /// Source floating point array (CV_32FC1 or CV_64FC1)
        /// </param>
        /// <param name="L2size">
        /// The size of the correlation neighborhood used by the iterative shift refinement algorithm.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of iterations the iterative refinement algorithm will run.
        /// </param>
        /// <returns>
        ///  detected sub-pixel shift between the two arrays.
        /// </returns>
        /// <remarks>
        ///  @sa phaseCorrelate, dft, idft, createHanningWindow
        /// </remarks>
        public static Point phaseCorrelateIterative(Mat src1, Mat src2, int L2size)
        {
            src1?.ThrowIfDisposed();
            src2?.ThrowIfDisposed();

            double[] tmpArray = new double[2];
            imgproc_Imgproc_phaseCorrelateIterative_11(src1._nativeObj, src2._nativeObj, L2size, tmpArray);
            Point retVal = new Point(tmpArray);

            return retVal;
        }

        /// <summary>
        ///  Detects translational shifts between two images.
        /// </summary>
        /// <remarks>
        ///  This function extends the standard @ref phaseCorrelate method by improving sub-pixel accuracy
        ///  through iterative shift refinement in the phase-correlation space, as described in
        ///  @cite hrazdira2020iterative.
        /// </remarks>
        /// <param name="src1">
        /// Source floating point array (CV_32FC1 or CV_64FC1)
        /// </param>
        /// <param name="src2">
        /// Source floating point array (CV_32FC1 or CV_64FC1)
        /// </param>
        /// <param name="L2size">
        /// The size of the correlation neighborhood used by the iterative shift refinement algorithm.
        /// </param>
        /// <param name="maxIters">
        /// The maximum number of iterations the iterative refinement algorithm will run.
        /// </param>
        /// <returns>
        ///  detected sub-pixel shift between the two arrays.
        /// </returns>
        /// <remarks>
        ///  @sa phaseCorrelate, dft, idft, createHanningWindow
        /// </remarks>
        public static Point phaseCorrelateIterative(Mat src1, Mat src2)
        {
            src1?.ThrowIfDisposed();
            src2?.ThrowIfDisposed();

            double[] tmpArray = new double[2];
            imgproc_Imgproc_phaseCorrelateIterative_12(src1._nativeObj, src2._nativeObj, tmpArray);
            Point retVal = new Point(tmpArray);

            return retVal;
        }

        //
        // C++:  void cv::createHanningWindow(Mat& dst, Size winSize, int type)
        //

        /// <summary>
        ///  This function computes a Hanning window coefficients in two dimensions.
        /// </summary>
        /// <remarks>
        ///  See (https://en.wikipedia.org/wiki/Hann_function) and (https://en.wikipedia.org/wiki/Window_function)
        ///  for more information.
        ///  
        ///  An example is shown below:
        /// </remarks>
        /// <code language="c++">
        ///      // create hanning window of size 100x100 and type CV_32F
        ///      Mat hann;
        ///      createHanningWindow(hann, Size(100, 100), CV_32F);
        /// </code>
        /// <param name="dst">
        /// Destination array to place Hann coefficients in
        /// </param>
        /// <param name="winSize">
        /// The window size specifications (both width and height must be &gt; 1)
        /// </param>
        /// <param name="type">
        /// Created array type
        /// </param>
        public static void createHanningWindow(Mat dst, Size winSize, int type)
        {
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_createHanningWindow_10(dst._nativeObj, winSize.width, winSize.height, type);

        }

        //
        // C++:  double cv::threshold(Mat src, Mat& dst, double thresh, double maxval, int type)
        //

        /// <summary>
        ///  Applies a fixed-level threshold to each array element.
        /// </summary>
        /// <remarks>
        ///  The function applies fixed-level thresholding to a multiple-channel array. The function is typically
        ///  used to get a bi-level (binary) image out of a grayscale image ( #compare could be also used for
        ///  this purpose) or for removing a noise, that is, filtering out pixels with too small or too large
        ///  values. There are several types of thresholding supported by the function. They are determined by
        ///  type parameter.
        ///  
        ///  Also, the special values #THRESH_OTSU or #THRESH_TRIANGLE may be combined with one of the
        ///  above values. In these cases, the function determines the optimal threshold value using the Otsu's
        ///  or Triangle algorithm and uses it instead of the specified thresh.
        ///  
        ///  @note Currently, the Otsu's method is implemented only for CV_8UC1 and CV_16UC1 images,
        ///  and the Triangle's method is implemented only for CV_8UC1 images.
        /// </remarks>
        /// <param name="src">
        /// input array (multiple-channel, CV_8U, CV_16S, CV_16U, CV_32F or CV_64F).
        /// </param>
        /// <param name="dst">
        /// output array of the same size  and type and the same number of channels as src.
        /// </param>
        /// <param name="thresh">
        /// threshold value.
        /// </param>
        /// <param name="maxval">
        /// maximum value to use with the #THRESH_BINARY and #THRESH_BINARY_INV thresholding
        ///  types.
        /// </param>
        /// <param name="type">
        /// thresholding type (see #ThresholdTypes).
        /// </param>
        /// <returns>
        ///  the computed threshold value if Otsu's or Triangle methods used.
        /// </returns>
        /// <remarks>
        ///  @sa  thresholdWithMask, adaptiveThreshold, findContours, compare, min, max
        /// </remarks>
        public static double threshold(Mat src, Mat dst, double thresh, double maxval, int type)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            return imgproc_Imgproc_threshold_10(src._nativeObj, dst._nativeObj, thresh, maxval, type);

        }

        //
        // C++:  double cv::thresholdWithMask(Mat src, Mat& dst, Mat mask, double thresh, double maxval, int type)
        //

        /// <summary>
        ///  Same as #threshold, but with an optional mask
        /// </summary>
        /// <remarks>
        ///  @note If the mask is empty, #thresholdWithMask is equivalent to #threshold.
        ///  If the mask is not empty, dst *must* be of the same size and type as src, so that
        ///  outliers pixels are left as-is
        /// </remarks>
        /// <param name="src">
        /// input array (multiple-channel, 8-bit or 32-bit floating point).
        /// </param>
        /// <param name="dst">
        /// output array of the same size  and type and the same number of channels as src.
        /// </param>
        /// <param name="mask">
        /// optional mask (same size as src, 8-bit).
        /// </param>
        /// <param name="thresh">
        /// threshold value.
        /// </param>
        /// <param name="maxval">
        /// maximum value to use with the #THRESH_BINARY and #THRESH_BINARY_INV thresholding
        ///  types.
        /// </param>
        /// <param name="type">
        /// thresholding type (see #ThresholdTypes).
        /// </param>
        /// <returns>
        ///  the computed threshold value if Otsu's or Triangle methods used.
        /// </returns>
        /// <remarks>
        ///  @sa  threshold, adaptiveThreshold, findContours, compare, min, max
        /// </remarks>
        public static double thresholdWithMask(Mat src, Mat dst, Mat mask, double thresh, double maxval, int type)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();

            return imgproc_Imgproc_thresholdWithMask_10(src._nativeObj, dst._nativeObj, mask._nativeObj, thresh, maxval, type);

        }

        //
        // C++:  void cv::adaptiveThreshold(Mat src, Mat& dst, double maxValue, int adaptiveMethod, int thresholdType, int blockSize, double C)
        //

        /// <summary>
        ///  Applies an adaptive threshold to an array.
        /// </summary>
        /// <remarks>
        ///  The function transforms a grayscale image to a binary image according to the formulae:
        ///  -   **THRESH_BINARY**
        ///      \f[dst(x,y) =  \fork{\texttt{maxValue}}{if \(src(x,y) > T(x,y)\)}{0}{otherwise}\f]
        ///  -   **THRESH_BINARY_INV**
        ///      \f[dst(x,y) =  \fork{0}{if \(src(x,y) > T(x,y)\)}{\texttt{maxValue}}{otherwise}\f]
        ///  where \f$T(x,y)\f$ is a threshold calculated individually for each pixel (see adaptiveMethod parameter).
        ///  
        ///  The function can process the image in-place.
        /// </remarks>
        /// <param name="src">
        /// Source 8-bit single-channel image.
        /// </param>
        /// <param name="dst">
        /// Destination image of the same size and the same type as src.
        /// </param>
        /// <param name="maxValue">
        /// Non-zero value assigned to the pixels for which the condition is satisfied
        /// </param>
        /// <param name="adaptiveMethod">
        /// Adaptive thresholding algorithm to use, see #AdaptiveThresholdTypes.
        ///  The #BORDER_REPLICATE | #BORDER_ISOLATED is used to process boundaries.
        /// </param>
        /// <param name="thresholdType">
        /// Thresholding type that must be either #THRESH_BINARY or #THRESH_BINARY_INV,
        ///  see #ThresholdTypes.
        /// </param>
        /// <param name="blockSize">
        /// Size of a pixel neighborhood that is used to calculate a threshold value for the
        ///  pixel: 3, 5, 7, and so on.
        /// </param>
        /// <param name="C">
        /// Constant subtracted from the mean or weighted mean (see the details below). Normally, it
        ///  is positive but may be zero or negative as well.
        /// </param>
        /// <remarks>
        ///  @sa  threshold, blur, GaussianBlur
        /// </remarks>
        public static void adaptiveThreshold(Mat src, Mat dst, double maxValue, int adaptiveMethod, int thresholdType, int blockSize, double C)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_adaptiveThreshold_10(src._nativeObj, dst._nativeObj, maxValue, adaptiveMethod, thresholdType, blockSize, C);

        }

        //
        // C++:  void cv::pyrDown(Mat src, Mat& dst, Size dstsize = Size(), int borderType = BORDER_DEFAULT)
        //

        /// <summary>
        ///  Blurs an image and downsamples it.
        /// </summary>
        /// <remarks>
        ///  By default, size of the output image is computed as `Size((src.cols+1)/2, (src.rows+1)/2)`, but in
        ///  any case, the following conditions should be satisfied:
        ///  
        ///  \f[\begin{array}{l} | \texttt{dstsize.width} *2-src.cols| \leq 2 \\ | \texttt{dstsize.height} *2-src.rows| \leq 2 \end{array}\f]
        ///  
        ///  The function performs the downsampling step of the Gaussian pyramid construction. First, it
        ///  convolves the source image with the kernel:
        ///  
        ///  \f[\frac{1}{256} \begin{bmatrix} 1 & 4 & 6 & 4 & 1  \\ 4 & 16 & 24 & 16 & 4  \\ 6 & 24 & 36 & 24 & 6  \\ 4 & 16 & 24 & 16 & 4  \\ 1 & 4 & 6 & 4 & 1 \end{bmatrix}\f]
        ///  
        ///  Then, it downsamples the image by rejecting even rows and columns.
        /// </remarks>
        /// <param name="src">
        /// input image.
        /// </param>
        /// <param name="dst">
        /// output image; it has the specified size and the same type as src.
        /// </param>
        /// <param name="dstsize">
        /// size of the output image.
        /// </param>
        /// <param name="borderType">
        /// Pixel extrapolation method, see #BorderTypes (#BORDER_CONSTANT isn't supported)
        /// </param>
        public static void pyrDown(Mat src, Mat dst, Size dstsize, int borderType)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_pyrDown_10(src._nativeObj, dst._nativeObj, dstsize.width, dstsize.height, borderType);

        }

        /// <summary>
        ///  Blurs an image and downsamples it.
        /// </summary>
        /// <remarks>
        ///  By default, size of the output image is computed as `Size((src.cols+1)/2, (src.rows+1)/2)`, but in
        ///  any case, the following conditions should be satisfied:
        ///  
        ///  \f[\begin{array}{l} | \texttt{dstsize.width} *2-src.cols| \leq 2 \\ | \texttt{dstsize.height} *2-src.rows| \leq 2 \end{array}\f]
        ///  
        ///  The function performs the downsampling step of the Gaussian pyramid construction. First, it
        ///  convolves the source image with the kernel:
        ///  
        ///  \f[\frac{1}{256} \begin{bmatrix} 1 & 4 & 6 & 4 & 1  \\ 4 & 16 & 24 & 16 & 4  \\ 6 & 24 & 36 & 24 & 6  \\ 4 & 16 & 24 & 16 & 4  \\ 1 & 4 & 6 & 4 & 1 \end{bmatrix}\f]
        ///  
        ///  Then, it downsamples the image by rejecting even rows and columns.
        /// </remarks>
        /// <param name="src">
        /// input image.
        /// </param>
        /// <param name="dst">
        /// output image; it has the specified size and the same type as src.
        /// </param>
        /// <param name="dstsize">
        /// size of the output image.
        /// </param>
        /// <param name="borderType">
        /// Pixel extrapolation method, see #BorderTypes (#BORDER_CONSTANT isn't supported)
        /// </param>
        public static void pyrDown(Mat src, Mat dst, Size dstsize)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_pyrDown_11(src._nativeObj, dst._nativeObj, dstsize.width, dstsize.height);

        }

        /// <summary>
        ///  Blurs an image and downsamples it.
        /// </summary>
        /// <remarks>
        ///  By default, size of the output image is computed as `Size((src.cols+1)/2, (src.rows+1)/2)`, but in
        ///  any case, the following conditions should be satisfied:
        ///  
        ///  \f[\begin{array}{l} | \texttt{dstsize.width} *2-src.cols| \leq 2 \\ | \texttt{dstsize.height} *2-src.rows| \leq 2 \end{array}\f]
        ///  
        ///  The function performs the downsampling step of the Gaussian pyramid construction. First, it
        ///  convolves the source image with the kernel:
        ///  
        ///  \f[\frac{1}{256} \begin{bmatrix} 1 & 4 & 6 & 4 & 1  \\ 4 & 16 & 24 & 16 & 4  \\ 6 & 24 & 36 & 24 & 6  \\ 4 & 16 & 24 & 16 & 4  \\ 1 & 4 & 6 & 4 & 1 \end{bmatrix}\f]
        ///  
        ///  Then, it downsamples the image by rejecting even rows and columns.
        /// </remarks>
        /// <param name="src">
        /// input image.
        /// </param>
        /// <param name="dst">
        /// output image; it has the specified size and the same type as src.
        /// </param>
        /// <param name="dstsize">
        /// size of the output image.
        /// </param>
        /// <param name="borderType">
        /// Pixel extrapolation method, see #BorderTypes (#BORDER_CONSTANT isn't supported)
        /// </param>
        public static void pyrDown(Mat src, Mat dst)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_pyrDown_12(src._nativeObj, dst._nativeObj);

        }

        //
        // C++:  void cv::pyrUp(Mat src, Mat& dst, Size dstsize = Size(), int borderType = BORDER_DEFAULT)
        //

        /// <summary>
        ///  Upsamples an image and then blurs it.
        /// </summary>
        /// <remarks>
        ///  By default, size of the output image is computed as `Size(src.cols\*2, (src.rows\*2)`, but in any
        ///  case, the following conditions should be satisfied:
        ///  
        ///  \f[\begin{array}{l} | \texttt{dstsize.width} -src.cols*2| \leq  ( \texttt{dstsize.width}   \mod  2)  \\ | \texttt{dstsize.height} -src.rows*2| \leq  ( \texttt{dstsize.height}   \mod  2) \end{array}\f]
        ///  
        ///  The function performs the upsampling step of the Gaussian pyramid construction, though it can
        ///  actually be used to construct the Laplacian pyramid. First, it upsamples the source image by
        ///  injecting even zero rows and columns and then convolves the result with the same kernel as in
        ///  pyrDown multiplied by 4.
        /// </remarks>
        /// <param name="src">
        /// input image.
        /// </param>
        /// <param name="dst">
        /// output image. It has the specified size and the same type as src .
        /// </param>
        /// <param name="dstsize">
        /// size of the output image.
        /// </param>
        /// <param name="borderType">
        /// Pixel extrapolation method, see #BorderTypes (only #BORDER_DEFAULT is supported)
        /// </param>
        public static void pyrUp(Mat src, Mat dst, Size dstsize, int borderType)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_pyrUp_10(src._nativeObj, dst._nativeObj, dstsize.width, dstsize.height, borderType);

        }

        /// <summary>
        ///  Upsamples an image and then blurs it.
        /// </summary>
        /// <remarks>
        ///  By default, size of the output image is computed as `Size(src.cols\*2, (src.rows\*2)`, but in any
        ///  case, the following conditions should be satisfied:
        ///  
        ///  \f[\begin{array}{l} | \texttt{dstsize.width} -src.cols*2| \leq  ( \texttt{dstsize.width}   \mod  2)  \\ | \texttt{dstsize.height} -src.rows*2| \leq  ( \texttt{dstsize.height}   \mod  2) \end{array}\f]
        ///  
        ///  The function performs the upsampling step of the Gaussian pyramid construction, though it can
        ///  actually be used to construct the Laplacian pyramid. First, it upsamples the source image by
        ///  injecting even zero rows and columns and then convolves the result with the same kernel as in
        ///  pyrDown multiplied by 4.
        /// </remarks>
        /// <param name="src">
        /// input image.
        /// </param>
        /// <param name="dst">
        /// output image. It has the specified size and the same type as src .
        /// </param>
        /// <param name="dstsize">
        /// size of the output image.
        /// </param>
        /// <param name="borderType">
        /// Pixel extrapolation method, see #BorderTypes (only #BORDER_DEFAULT is supported)
        /// </param>
        public static void pyrUp(Mat src, Mat dst, Size dstsize)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_pyrUp_11(src._nativeObj, dst._nativeObj, dstsize.width, dstsize.height);

        }

        /// <summary>
        ///  Upsamples an image and then blurs it.
        /// </summary>
        /// <remarks>
        ///  By default, size of the output image is computed as `Size(src.cols\*2, (src.rows\*2)`, but in any
        ///  case, the following conditions should be satisfied:
        ///  
        ///  \f[\begin{array}{l} | \texttt{dstsize.width} -src.cols*2| \leq  ( \texttt{dstsize.width}   \mod  2)  \\ | \texttt{dstsize.height} -src.rows*2| \leq  ( \texttt{dstsize.height}   \mod  2) \end{array}\f]
        ///  
        ///  The function performs the upsampling step of the Gaussian pyramid construction, though it can
        ///  actually be used to construct the Laplacian pyramid. First, it upsamples the source image by
        ///  injecting even zero rows and columns and then convolves the result with the same kernel as in
        ///  pyrDown multiplied by 4.
        /// </remarks>
        /// <param name="src">
        /// input image.
        /// </param>
        /// <param name="dst">
        /// output image. It has the specified size and the same type as src .
        /// </param>
        /// <param name="dstsize">
        /// size of the output image.
        /// </param>
        /// <param name="borderType">
        /// Pixel extrapolation method, see #BorderTypes (only #BORDER_DEFAULT is supported)
        /// </param>
        public static void pyrUp(Mat src, Mat dst)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_pyrUp_12(src._nativeObj, dst._nativeObj);

        }

        //
        // C++:  void cv::calcHist(vector_Mat images, vector_int channels, Mat mask, Mat& hist, vector_int histSize, vector_float ranges, bool accumulate = false)
        //

        /// <remarks>
        ///  @overload
        ///  
        ///  this variant supports only uniform histograms.
        ///  
        ///  ranges argument is either empty vector or a flattened vector of histSize.size()*2 elements
        ///  (histSize.size() element pairs). The first and second elements of each pair specify the lower and
        ///  upper boundaries.
        /// </remarks>
        public static void calcHist(List<Mat> images, MatOfInt channels, Mat mask, Mat hist, MatOfInt histSize, MatOfFloat ranges, bool accumulate)
        {
            channels?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            hist?.ThrowIfDisposed();
            histSize?.ThrowIfDisposed();
            ranges?.ThrowIfDisposed();
            using Mat images_mat = Converters.vector_Mat_to_Mat(images);
            Mat channels_mat = channels;
            Mat histSize_mat = histSize;
            Mat ranges_mat = ranges;
            imgproc_Imgproc_calcHist_10(images_mat._nativeObj, channels_mat._nativeObj, mask._nativeObj, hist._nativeObj, histSize_mat._nativeObj, ranges_mat._nativeObj, accumulate);

        }

        /// <remarks>
        ///  @overload
        ///  
        ///  this variant supports only uniform histograms.
        ///  
        ///  ranges argument is either empty vector or a flattened vector of histSize.size()*2 elements
        ///  (histSize.size() element pairs). The first and second elements of each pair specify the lower and
        ///  upper boundaries.
        /// </remarks>
        public static void calcHist(List<Mat> images, MatOfInt channels, Mat mask, Mat hist, MatOfInt histSize, MatOfFloat ranges)
        {
            channels?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            hist?.ThrowIfDisposed();
            histSize?.ThrowIfDisposed();
            ranges?.ThrowIfDisposed();
            using Mat images_mat = Converters.vector_Mat_to_Mat(images);
            Mat channels_mat = channels;
            Mat histSize_mat = histSize;
            Mat ranges_mat = ranges;
            imgproc_Imgproc_calcHist_11(images_mat._nativeObj, channels_mat._nativeObj, mask._nativeObj, hist._nativeObj, histSize_mat._nativeObj, ranges_mat._nativeObj);

        }

        //
        // C++:  void cv::calcBackProject(vector_Mat images, vector_int channels, Mat hist, Mat& dst, vector_float ranges, double scale)
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static void calcBackProject(List<Mat> images, MatOfInt channels, Mat hist, Mat dst, MatOfFloat ranges, double scale)
        {
            channels?.ThrowIfDisposed();
            hist?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            ranges?.ThrowIfDisposed();
            using Mat images_mat = Converters.vector_Mat_to_Mat(images);
            Mat channels_mat = channels;
            Mat ranges_mat = ranges;
            imgproc_Imgproc_calcBackProject_10(images_mat._nativeObj, channels_mat._nativeObj, hist._nativeObj, dst._nativeObj, ranges_mat._nativeObj, scale);

        }

        //
        // C++:  double cv::compareHist(Mat H1, Mat H2, int method)
        //

        /// <summary>
        ///  Compares two histograms.
        /// </summary>
        /// <remarks>
        ///  The function cv::compareHist compares two dense or two sparse histograms using the specified method.
        ///  
        ///  The function returns \f$d(H_1, H_2)\f$ .
        ///  
        ///  While the function works well with 1-, 2-, 3-dimensional dense histograms, it may not be suitable
        ///  for high-dimensional sparse histograms. In such histograms, because of aliasing and sampling
        ///  problems, the coordinates of non-zero histogram bins can slightly shift. To compare such histograms
        ///  or more general sparse configurations of weighted points, consider using the #EMD function.
        /// </remarks>
        /// <param name="H1">
        /// First compared histogram.
        /// </param>
        /// <param name="H2">
        /// Second compared histogram of the same size as H1 .
        /// </param>
        /// <param name="method">
        /// Comparison method, see #HistCompMethods
        /// </param>
        public static double compareHist(Mat H1, Mat H2, int method)
        {
            H1?.ThrowIfDisposed();
            H2?.ThrowIfDisposed();

            return imgproc_Imgproc_compareHist_10(H1._nativeObj, H2._nativeObj, method);

        }

        //
        // C++:  void cv::equalizeHist(Mat src, Mat& dst)
        //

        /// <summary>
        ///  Equalizes the histogram of a grayscale image.
        /// </summary>
        /// <remarks>
        ///  The function equalizes the histogram of the input image using the following algorithm:
        ///  
        ///  - Calculate the histogram \f$H\f$ for src .
        ///  - Normalize the histogram so that the sum of histogram bins is 255.
        ///  - Compute the integral of the histogram:
        ///  \f[H'_i =  \sum _{0  \le j < i} H(j)\f]
        ///  - Transform the image using \f$H'\f$ as a look-up table: \f$\texttt{dst}(x,y) = H'(\texttt{src}(x,y))\f$
        ///  
        ///  The algorithm normalizes the brightness and increases the contrast of the image.
        /// </remarks>
        /// <param name="src">
        /// Source 8-bit single channel image.
        /// </param>
        /// <param name="dst">
        /// Destination image of the same size and type as src .
        /// </param>
        public static void equalizeHist(Mat src, Mat dst)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_equalizeHist_10(src._nativeObj, dst._nativeObj);

        }

        //
        // C++:  Ptr_CLAHE cv::createCLAHE(double clipLimit = 40.0, Size tileGridSize = Size(8, 8))
        //

        /// <summary>
        ///  Creates a smart pointer to a cv::CLAHE class and initializes it.
        /// </summary>
        /// <param name="clipLimit">
        /// Threshold for contrast limiting.
        /// </param>
        /// <param name="tileGridSize">
        /// Size of grid for histogram equalization. Input image will be divided into
        ///  equally sized rectangular tiles. tileGridSize defines the number of tiles in row and column.
        /// </param>
        public static CLAHE createCLAHE(double clipLimit, Size tileGridSize)
        {

            return CLAHE.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(imgproc_Imgproc_createCLAHE_10(clipLimit, tileGridSize.width, tileGridSize.height)));

        }

        /// <summary>
        ///  Creates a smart pointer to a cv::CLAHE class and initializes it.
        /// </summary>
        /// <param name="clipLimit">
        /// Threshold for contrast limiting.
        /// </param>
        /// <param name="tileGridSize">
        /// Size of grid for histogram equalization. Input image will be divided into
        ///  equally sized rectangular tiles. tileGridSize defines the number of tiles in row and column.
        /// </param>
        public static CLAHE createCLAHE(double clipLimit)
        {

            return CLAHE.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(imgproc_Imgproc_createCLAHE_11(clipLimit)));

        }

        /// <summary>
        ///  Creates a smart pointer to a cv::CLAHE class and initializes it.
        /// </summary>
        /// <param name="clipLimit">
        /// Threshold for contrast limiting.
        /// </param>
        /// <param name="tileGridSize">
        /// Size of grid for histogram equalization. Input image will be divided into
        ///  equally sized rectangular tiles. tileGridSize defines the number of tiles in row and column.
        /// </param>
        public static CLAHE createCLAHE()
        {

            return CLAHE.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(imgproc_Imgproc_createCLAHE_12()));

        }

        //
        // C++:  float cv::wrapperEMD(Mat signature1, Mat signature2, int distType, Mat cost = Mat(), Ptr_float& lowerBound = Ptr<float>(), Mat& flow = Mat())
        //

        /// <summary>
        ///  Computes the "minimal work" distance between two weighted point configurations.
        /// </summary>
        /// <remarks>
        ///  The function computes the earth mover distance and/or a lower boundary of the distance between the
        ///  two weighted point configurations. One of the applications described in @cite RubnerSept98,
        ///  @cite Rubner2000 is multi-dimensional histogram comparison for image retrieval. EMD is a transportation
        ///  problem that is solved using some modification of a simplex algorithm, thus the complexity is
        ///  exponential in the worst case, though, on average it is much faster. In the case of a real metric
        ///  the lower boundary can be calculated even faster (using linear-time algorithm) and it can be used
        ///  to determine roughly whether the two signatures are far enough so that they cannot relate to the
        ///  same object.
        /// </remarks>
        /// <param name="signature1">
        /// First signature, a \f$\texttt{size1}\times \texttt{dims}+1\f$ floating-point matrix.
        ///  Each row stores the point weight followed by the point coordinates. The matrix is allowed to have
        ///  a single column (weights only) if the user-defined cost matrix is used. The weights must be
        ///  non-negative and have at least one non-zero value.
        /// </param>
        /// <param name="signature2">
        /// Second signature of the same format as signature1 , though the number of rows
        ///  may be different. The total weights may be different. In this case an extra "dummy" point is added
        ///  to either signature1 or signature2. The weights must be non-negative and have at least one non-zero
        ///  value.
        /// </param>
        /// <param name="distType">
        /// Used metric. See #DistanceTypes.
        /// </param>
        /// <param name="cost">
        /// User-defined \f$\texttt{size1}\times \texttt{size2}\f$ cost matrix. Also, if a cost matrix
        ///  is used, lower boundary lowerBound cannot be calculated because it needs a metric function.
        /// </param>
        /// <param name="lowerBound">
        /// Optional input/output parameter: lower boundary of a distance between the two
        ///  signatures that is a distance between mass centers. The lower boundary may not be calculated if
        ///  the user-defined cost matrix is used, the total weights of point configurations are not equal, or
        ///  if the signatures consist of weights only (the signature matrices have a single column). You
        ///   *must** initialize \*lowerBound . If the calculated distance between mass centers is greater or
        ///  equal to \*lowerBound (it means that the signatures are far enough), the function does not
        ///  calculate EMD. In any case \*lowerBound is set to the calculated distance between mass centers on
        ///  return. Thus, if you want to calculate both distance between mass centers and EMD, \*lowerBound
        ///  should be set to 0.
        /// </param>
        /// <param name="flow">
        /// Resultant \f$\texttt{size1} \times \texttt{size2}\f$ flow matrix: \f$\texttt{flow}_{i,j}\f$ is
        ///  a flow from \f$i\f$ -th point of signature1 to \f$j\f$ -th point of signature2 .
        /// </param>
        public static float EMD(Mat signature1, Mat signature2, int distType, Mat cost, Mat flow)
        {
            signature1?.ThrowIfDisposed();
            signature2?.ThrowIfDisposed();
            cost?.ThrowIfDisposed();
            flow?.ThrowIfDisposed();

            return imgproc_Imgproc_EMD_10(signature1._nativeObj, signature2._nativeObj, distType, cost._nativeObj, flow._nativeObj);

        }

        /// <summary>
        ///  Computes the "minimal work" distance between two weighted point configurations.
        /// </summary>
        /// <remarks>
        ///  The function computes the earth mover distance and/or a lower boundary of the distance between the
        ///  two weighted point configurations. One of the applications described in @cite RubnerSept98,
        ///  @cite Rubner2000 is multi-dimensional histogram comparison for image retrieval. EMD is a transportation
        ///  problem that is solved using some modification of a simplex algorithm, thus the complexity is
        ///  exponential in the worst case, though, on average it is much faster. In the case of a real metric
        ///  the lower boundary can be calculated even faster (using linear-time algorithm) and it can be used
        ///  to determine roughly whether the two signatures are far enough so that they cannot relate to the
        ///  same object.
        /// </remarks>
        /// <param name="signature1">
        /// First signature, a \f$\texttt{size1}\times \texttt{dims}+1\f$ floating-point matrix.
        ///  Each row stores the point weight followed by the point coordinates. The matrix is allowed to have
        ///  a single column (weights only) if the user-defined cost matrix is used. The weights must be
        ///  non-negative and have at least one non-zero value.
        /// </param>
        /// <param name="signature2">
        /// Second signature of the same format as signature1 , though the number of rows
        ///  may be different. The total weights may be different. In this case an extra "dummy" point is added
        ///  to either signature1 or signature2. The weights must be non-negative and have at least one non-zero
        ///  value.
        /// </param>
        /// <param name="distType">
        /// Used metric. See #DistanceTypes.
        /// </param>
        /// <param name="cost">
        /// User-defined \f$\texttt{size1}\times \texttt{size2}\f$ cost matrix. Also, if a cost matrix
        ///  is used, lower boundary lowerBound cannot be calculated because it needs a metric function.
        /// </param>
        /// <param name="lowerBound">
        /// Optional input/output parameter: lower boundary of a distance between the two
        ///  signatures that is a distance between mass centers. The lower boundary may not be calculated if
        ///  the user-defined cost matrix is used, the total weights of point configurations are not equal, or
        ///  if the signatures consist of weights only (the signature matrices have a single column). You
        ///   *must** initialize \*lowerBound . If the calculated distance between mass centers is greater or
        ///  equal to \*lowerBound (it means that the signatures are far enough), the function does not
        ///  calculate EMD. In any case \*lowerBound is set to the calculated distance between mass centers on
        ///  return. Thus, if you want to calculate both distance between mass centers and EMD, \*lowerBound
        ///  should be set to 0.
        /// </param>
        /// <param name="flow">
        /// Resultant \f$\texttt{size1} \times \texttt{size2}\f$ flow matrix: \f$\texttt{flow}_{i,j}\f$ is
        ///  a flow from \f$i\f$ -th point of signature1 to \f$j\f$ -th point of signature2 .
        /// </param>
        public static float EMD(Mat signature1, Mat signature2, int distType, Mat cost)
        {
            signature1?.ThrowIfDisposed();
            signature2?.ThrowIfDisposed();
            cost?.ThrowIfDisposed();

            return imgproc_Imgproc_EMD_11(signature1._nativeObj, signature2._nativeObj, distType, cost._nativeObj);

        }

        /// <summary>
        ///  Computes the "minimal work" distance between two weighted point configurations.
        /// </summary>
        /// <remarks>
        ///  The function computes the earth mover distance and/or a lower boundary of the distance between the
        ///  two weighted point configurations. One of the applications described in @cite RubnerSept98,
        ///  @cite Rubner2000 is multi-dimensional histogram comparison for image retrieval. EMD is a transportation
        ///  problem that is solved using some modification of a simplex algorithm, thus the complexity is
        ///  exponential in the worst case, though, on average it is much faster. In the case of a real metric
        ///  the lower boundary can be calculated even faster (using linear-time algorithm) and it can be used
        ///  to determine roughly whether the two signatures are far enough so that they cannot relate to the
        ///  same object.
        /// </remarks>
        /// <param name="signature1">
        /// First signature, a \f$\texttt{size1}\times \texttt{dims}+1\f$ floating-point matrix.
        ///  Each row stores the point weight followed by the point coordinates. The matrix is allowed to have
        ///  a single column (weights only) if the user-defined cost matrix is used. The weights must be
        ///  non-negative and have at least one non-zero value.
        /// </param>
        /// <param name="signature2">
        /// Second signature of the same format as signature1 , though the number of rows
        ///  may be different. The total weights may be different. In this case an extra "dummy" point is added
        ///  to either signature1 or signature2. The weights must be non-negative and have at least one non-zero
        ///  value.
        /// </param>
        /// <param name="distType">
        /// Used metric. See #DistanceTypes.
        /// </param>
        /// <param name="cost">
        /// User-defined \f$\texttt{size1}\times \texttt{size2}\f$ cost matrix. Also, if a cost matrix
        ///  is used, lower boundary lowerBound cannot be calculated because it needs a metric function.
        /// </param>
        /// <param name="lowerBound">
        /// Optional input/output parameter: lower boundary of a distance between the two
        ///  signatures that is a distance between mass centers. The lower boundary may not be calculated if
        ///  the user-defined cost matrix is used, the total weights of point configurations are not equal, or
        ///  if the signatures consist of weights only (the signature matrices have a single column). You
        ///   *must** initialize \*lowerBound . If the calculated distance between mass centers is greater or
        ///  equal to \*lowerBound (it means that the signatures are far enough), the function does not
        ///  calculate EMD. In any case \*lowerBound is set to the calculated distance between mass centers on
        ///  return. Thus, if you want to calculate both distance between mass centers and EMD, \*lowerBound
        ///  should be set to 0.
        /// </param>
        /// <param name="flow">
        /// Resultant \f$\texttt{size1} \times \texttt{size2}\f$ flow matrix: \f$\texttt{flow}_{i,j}\f$ is
        ///  a flow from \f$i\f$ -th point of signature1 to \f$j\f$ -th point of signature2 .
        /// </param>
        public static float EMD(Mat signature1, Mat signature2, int distType)
        {
            signature1?.ThrowIfDisposed();
            signature2?.ThrowIfDisposed();

            return imgproc_Imgproc_EMD_13(signature1._nativeObj, signature2._nativeObj, distType);

        }

        //
        // C++:  void cv::watershed(Mat image, Mat& markers)
        //

        /// <summary>
        ///  Performs a marker-based image segmentation using the watershed algorithm.
        /// </summary>
        /// <remarks>
        ///  The function implements one of the variants of watershed, non-parametric marker-based segmentation
        ///  algorithm, described in @cite Meyer92 .
        ///  
        ///  Before passing the image to the function, you have to roughly outline the desired regions in the
        ///  image markers with positive (&gt;0) indices. So, every region is represented as one or more connected
        ///  components with the pixel values 1, 2, 3, and so on. Such markers can be retrieved from a binary
        ///  mask using #findContours and #drawContours (see the watershed.cpp demo). The markers are "seeds" of
        ///  the future image regions. All the other pixels in markers , whose relation to the outlined regions
        ///  is not known and should be defined by the algorithm, should be set to 0's. In the function output,
        ///  each pixel in markers is set to a value of the "seed" components or to -1 at boundaries between the
        ///  regions.
        ///  
        ///  @note Any two neighbor connected components are not necessarily separated by a watershed boundary
        ///  (-1's pixels); for example, they can touch each other in the initial marker image passed to the
        ///  function.
        /// </remarks>
        /// <param name="image">
        /// Input 8-bit 3-channel image.
        /// </param>
        /// <param name="markers">
        /// Input/output 32-bit single-channel image (map) of markers. It should have the same
        ///  size as image .
        /// </param>
        /// <remarks>
        ///  @sa findContours
        /// </remarks>
        public static void watershed(Mat image, Mat markers)
        {
            image?.ThrowIfDisposed();
            markers?.ThrowIfDisposed();

            imgproc_Imgproc_watershed_10(image._nativeObj, markers._nativeObj);

        }

        //
        // C++:  void cv::pyrMeanShiftFiltering(Mat src, Mat& dst, double sp, double sr, int maxLevel = 1, TermCriteria termcrit = TermCriteria(TermCriteria::MAX_ITER+TermCriteria::EPS,5,1))
        //

        /// <summary>
        ///  Performs initial step of meanshift segmentation of an image.
        /// </summary>
        /// <remarks>
        ///  The function implements the filtering stage of meanshift segmentation, that is, the output of the
        ///  function is the filtered "posterized" image with color gradients and fine-grain texture flattened.
        ///  At every pixel (X,Y) of the input image (or down-sized input image, see below) the function executes
        ///  meanshift iterations, that is, the pixel (X,Y) neighborhood in the joint space-color hyperspace is
        ///  considered:
        ///  
        ///  \f[(x,y): X- \texttt{sp} \le x  \le X+ \texttt{sp} , Y- \texttt{sp} \le y  \le Y+ \texttt{sp} , ||(R,G,B)-(r,g,b)||   \le \texttt{sr}\f]
        ///  
        ///  where (R,G,B) and (r,g,b) are the vectors of color components at (X,Y) and (x,y), respectively
        ///  (though, the algorithm does not depend on the color space used, so any 3-component color space can
        ///  be used instead). Over the neighborhood the average spatial value (X',Y') and average color vector
        ///  (R',G',B') are found and they act as the neighborhood center on the next iteration:
        ///  
        ///  \f[(X,Y)~(X',Y'), (R,G,B)~(R',G',B').\f]
        ///  
        ///  After the iterations over, the color components of the initial pixel (that is, the pixel from where
        ///  the iterations started) are set to the final value (average color at the last iteration):
        ///  
        ///  \f[I(X,Y) <- (R*,G*,B*)\f]
        ///  
        ///  When maxLevel &gt; 0, the gaussian pyramid of maxLevel+1 levels is built, and the above procedure is
        ///  run on the smallest layer first. After that, the results are propagated to the larger layer and the
        ///  iterations are run again only on those pixels where the layer colors differ by more than sr from the
        ///  lower-resolution layer of the pyramid. That makes boundaries of color regions sharper. Note that the
        ///  results will be actually different from the ones obtained by running the meanshift procedure on the
        ///  whole original image (i.e. when maxLevel==0).
        /// </remarks>
        /// <param name="src">
        /// The source 8-bit, 3-channel image.
        /// </param>
        /// <param name="dst">
        /// The destination image of the same format and the same size as the source.
        /// </param>
        /// <param name="sp">
        /// The spatial window radius.
        /// </param>
        /// <param name="sr">
        /// The color window radius.
        /// </param>
        /// <param name="maxLevel">
        /// Maximum level of the pyramid for the segmentation.
        /// </param>
        /// <param name="termcrit">
        /// Termination criteria: when to stop meanshift iterations.
        /// </param>
        public static void pyrMeanShiftFiltering(Mat src, Mat dst, double sp, double sr, int maxLevel, TermCriteria termcrit)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_pyrMeanShiftFiltering_10(src._nativeObj, dst._nativeObj, sp, sr, maxLevel, termcrit.type, termcrit.maxCount, termcrit.epsilon);

        }

        /// <summary>
        ///  Performs initial step of meanshift segmentation of an image.
        /// </summary>
        /// <remarks>
        ///  The function implements the filtering stage of meanshift segmentation, that is, the output of the
        ///  function is the filtered "posterized" image with color gradients and fine-grain texture flattened.
        ///  At every pixel (X,Y) of the input image (or down-sized input image, see below) the function executes
        ///  meanshift iterations, that is, the pixel (X,Y) neighborhood in the joint space-color hyperspace is
        ///  considered:
        ///  
        ///  \f[(x,y): X- \texttt{sp} \le x  \le X+ \texttt{sp} , Y- \texttt{sp} \le y  \le Y+ \texttt{sp} , ||(R,G,B)-(r,g,b)||   \le \texttt{sr}\f]
        ///  
        ///  where (R,G,B) and (r,g,b) are the vectors of color components at (X,Y) and (x,y), respectively
        ///  (though, the algorithm does not depend on the color space used, so any 3-component color space can
        ///  be used instead). Over the neighborhood the average spatial value (X',Y') and average color vector
        ///  (R',G',B') are found and they act as the neighborhood center on the next iteration:
        ///  
        ///  \f[(X,Y)~(X',Y'), (R,G,B)~(R',G',B').\f]
        ///  
        ///  After the iterations over, the color components of the initial pixel (that is, the pixel from where
        ///  the iterations started) are set to the final value (average color at the last iteration):
        ///  
        ///  \f[I(X,Y) <- (R*,G*,B*)\f]
        ///  
        ///  When maxLevel &gt; 0, the gaussian pyramid of maxLevel+1 levels is built, and the above procedure is
        ///  run on the smallest layer first. After that, the results are propagated to the larger layer and the
        ///  iterations are run again only on those pixels where the layer colors differ by more than sr from the
        ///  lower-resolution layer of the pyramid. That makes boundaries of color regions sharper. Note that the
        ///  results will be actually different from the ones obtained by running the meanshift procedure on the
        ///  whole original image (i.e. when maxLevel==0).
        /// </remarks>
        /// <param name="src">
        /// The source 8-bit, 3-channel image.
        /// </param>
        /// <param name="dst">
        /// The destination image of the same format and the same size as the source.
        /// </param>
        /// <param name="sp">
        /// The spatial window radius.
        /// </param>
        /// <param name="sr">
        /// The color window radius.
        /// </param>
        /// <param name="maxLevel">
        /// Maximum level of the pyramid for the segmentation.
        /// </param>
        /// <param name="termcrit">
        /// Termination criteria: when to stop meanshift iterations.
        /// </param>
        public static void pyrMeanShiftFiltering(Mat src, Mat dst, double sp, double sr, int maxLevel)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_pyrMeanShiftFiltering_11(src._nativeObj, dst._nativeObj, sp, sr, maxLevel);

        }

        /// <summary>
        ///  Performs initial step of meanshift segmentation of an image.
        /// </summary>
        /// <remarks>
        ///  The function implements the filtering stage of meanshift segmentation, that is, the output of the
        ///  function is the filtered "posterized" image with color gradients and fine-grain texture flattened.
        ///  At every pixel (X,Y) of the input image (or down-sized input image, see below) the function executes
        ///  meanshift iterations, that is, the pixel (X,Y) neighborhood in the joint space-color hyperspace is
        ///  considered:
        ///  
        ///  \f[(x,y): X- \texttt{sp} \le x  \le X+ \texttt{sp} , Y- \texttt{sp} \le y  \le Y+ \texttt{sp} , ||(R,G,B)-(r,g,b)||   \le \texttt{sr}\f]
        ///  
        ///  where (R,G,B) and (r,g,b) are the vectors of color components at (X,Y) and (x,y), respectively
        ///  (though, the algorithm does not depend on the color space used, so any 3-component color space can
        ///  be used instead). Over the neighborhood the average spatial value (X',Y') and average color vector
        ///  (R',G',B') are found and they act as the neighborhood center on the next iteration:
        ///  
        ///  \f[(X,Y)~(X',Y'), (R,G,B)~(R',G',B').\f]
        ///  
        ///  After the iterations over, the color components of the initial pixel (that is, the pixel from where
        ///  the iterations started) are set to the final value (average color at the last iteration):
        ///  
        ///  \f[I(X,Y) <- (R*,G*,B*)\f]
        ///  
        ///  When maxLevel &gt; 0, the gaussian pyramid of maxLevel+1 levels is built, and the above procedure is
        ///  run on the smallest layer first. After that, the results are propagated to the larger layer and the
        ///  iterations are run again only on those pixels where the layer colors differ by more than sr from the
        ///  lower-resolution layer of the pyramid. That makes boundaries of color regions sharper. Note that the
        ///  results will be actually different from the ones obtained by running the meanshift procedure on the
        ///  whole original image (i.e. when maxLevel==0).
        /// </remarks>
        /// <param name="src">
        /// The source 8-bit, 3-channel image.
        /// </param>
        /// <param name="dst">
        /// The destination image of the same format and the same size as the source.
        /// </param>
        /// <param name="sp">
        /// The spatial window radius.
        /// </param>
        /// <param name="sr">
        /// The color window radius.
        /// </param>
        /// <param name="maxLevel">
        /// Maximum level of the pyramid for the segmentation.
        /// </param>
        /// <param name="termcrit">
        /// Termination criteria: when to stop meanshift iterations.
        /// </param>
        public static void pyrMeanShiftFiltering(Mat src, Mat dst, double sp, double sr)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_pyrMeanShiftFiltering_12(src._nativeObj, dst._nativeObj, sp, sr);

        }

        //
        // C++:  void cv::grabCut(Mat img, Mat& mask, Rect rect, Mat& bgdModel, Mat& fgdModel, int iterCount, int mode = GC_EVAL)
        //

        /// <summary>
        ///  Runs the GrabCut algorithm.
        /// </summary>
        /// <remarks>
        ///  The function implements the [GrabCut image segmentation algorithm](https://en.wikipedia.org/wiki/GrabCut).
        /// </remarks>
        /// <param name="img">
        /// Input 8-bit 3-channel image.
        /// </param>
        /// <param name="mask">
        /// Input/output 8-bit single-channel mask. The mask is initialized by the function when
        ///  mode is set to #GC_INIT_WITH_RECT. Its elements may have one of the #GrabCutClasses.
        /// </param>
        /// <param name="rect">
        /// ROI containing a segmented object. The pixels outside of the ROI are marked as
        ///  "obvious background". The parameter is only used when mode==#GC_INIT_WITH_RECT .
        /// </param>
        /// <param name="bgdModel">
        /// Temporary array for the background model. Do not modify it while you are
        ///  processing the same image.
        /// </param>
        /// <param name="fgdModel">
        /// Temporary arrays for the foreground model. Do not modify it while you are
        ///  processing the same image.
        /// </param>
        /// <param name="iterCount">
        /// Number of iterations the algorithm should make before returning the result. Note
        ///  that the result can be refined with further calls with mode==#GC_INIT_WITH_MASK or
        ///  mode==GC_EVAL .
        /// </param>
        /// <param name="mode">
        /// Operation mode that could be one of the #GrabCutModes
        /// </param>
        public static void grabCut(Mat img, Mat mask, Rect rect, Mat bgdModel, Mat fgdModel, int iterCount, int mode)
        {
            img?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            bgdModel?.ThrowIfDisposed();
            fgdModel?.ThrowIfDisposed();

            imgproc_Imgproc_grabCut_10(img._nativeObj, mask._nativeObj, rect.x, rect.y, rect.width, rect.height, bgdModel._nativeObj, fgdModel._nativeObj, iterCount, mode);

        }

        /// <summary>
        ///  Runs the GrabCut algorithm.
        /// </summary>
        /// <remarks>
        ///  The function implements the [GrabCut image segmentation algorithm](https://en.wikipedia.org/wiki/GrabCut).
        /// </remarks>
        /// <param name="img">
        /// Input 8-bit 3-channel image.
        /// </param>
        /// <param name="mask">
        /// Input/output 8-bit single-channel mask. The mask is initialized by the function when
        ///  mode is set to #GC_INIT_WITH_RECT. Its elements may have one of the #GrabCutClasses.
        /// </param>
        /// <param name="rect">
        /// ROI containing a segmented object. The pixels outside of the ROI are marked as
        ///  "obvious background". The parameter is only used when mode==#GC_INIT_WITH_RECT .
        /// </param>
        /// <param name="bgdModel">
        /// Temporary array for the background model. Do not modify it while you are
        ///  processing the same image.
        /// </param>
        /// <param name="fgdModel">
        /// Temporary arrays for the foreground model. Do not modify it while you are
        ///  processing the same image.
        /// </param>
        /// <param name="iterCount">
        /// Number of iterations the algorithm should make before returning the result. Note
        ///  that the result can be refined with further calls with mode==#GC_INIT_WITH_MASK or
        ///  mode==GC_EVAL .
        /// </param>
        /// <param name="mode">
        /// Operation mode that could be one of the #GrabCutModes
        /// </param>
        public static void grabCut(Mat img, Mat mask, Rect rect, Mat bgdModel, Mat fgdModel, int iterCount)
        {
            img?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            bgdModel?.ThrowIfDisposed();
            fgdModel?.ThrowIfDisposed();

            imgproc_Imgproc_grabCut_11(img._nativeObj, mask._nativeObj, rect.x, rect.y, rect.width, rect.height, bgdModel._nativeObj, fgdModel._nativeObj, iterCount);

        }

        //
        // C++:  void cv::distanceTransform(Mat src, Mat& dst, Mat& labels, int distanceType, int maskSize, int labelType = DIST_LABEL_CCOMP)
        //

        /// <summary>
        ///  Calculates the distance to the closest zero pixel for each pixel of the source image.
        /// </summary>
        /// <remarks>
        ///  The function cv::distanceTransform calculates the approximate or precise distance from every binary
        ///  image pixel to the nearest zero pixel. For zero image pixels, the distance will obviously be zero.
        ///  
        ///  When maskSize == #DIST_MASK_PRECISE and distanceType == #DIST_L2 , the function runs the
        ///  algorithm described in @cite Felzenszwalb04 . This algorithm is parallelized with the TBB library.
        ///  
        ///  In other cases, the algorithm @cite Borgefors86 is used. This means that for a pixel the function
        ///  finds the shortest path to the nearest zero pixel consisting of basic shifts: horizontal, vertical,
        ///  diagonal, or knight's move (the latest is available for a \f$5\times 5\f$ mask). The overall
        ///  distance is calculated as a sum of these basic distances. Since the distance function should be
        ///  symmetric, all of the horizontal and vertical shifts must have the same cost (denoted as a ), all
        ///  the diagonal shifts must have the same cost (denoted as `b`), and all knight's moves must have the
        ///  same cost (denoted as `c`). For the #DIST_C and #DIST_L1 types, the distance is calculated
        ///  precisely, whereas for #DIST_L2 (Euclidean distance) the distance can be calculated only with a
        ///  relative error (a \f$5\times 5\f$ mask gives more accurate results). For `a`,`b`, and `c`, OpenCV
        ///  uses the values suggested in the original paper:
        ///  - DIST_L1: `a = 1, b = 2`
        ///  - DIST_L2:
        ///      - `3 x 3`: `a=0.955, b=1.3693`
        ///      - `5 x 5`: `a=1, b=1.4, c=2.1969`
        ///  - DIST_C: `a = 1, b = 1`
        ///  
        ///  Typically, for a fast, coarse distance estimation #DIST_L2, a \f$3\times 3\f$ mask is used. For a
        ///  more accurate distance estimation #DIST_L2, a \f$5\times 5\f$ mask or the precise algorithm is used.
        ///  Note that both the precise and the approximate algorithms are linear on the number of pixels.
        ///  
        ///  This variant of the function does not only compute the minimum distance for each pixel \f$(x, y)\f$
        ///  but also identifies the nearest connected component consisting of zero pixels
        ///  (labelType==#DIST_LABEL_CCOMP) or the nearest zero pixel (labelType==#DIST_LABEL_PIXEL). Index of the
        ///  component/pixel is stored in `labels(x, y)`. When labelType==#DIST_LABEL_CCOMP, the function
        ///  automatically finds connected components of zero pixels in the input image and marks them with
        ///  distinct labels. When labelType==#DIST_LABEL_PIXEL, the function scans through the input image and
        ///  marks all the zero pixels with distinct labels.
        ///  
        ///  In this mode, the complexity is still linear. That is, the function provides a very fast way to
        ///  compute the Voronoi diagram for a binary image. Currently, the second variant can use only the
        ///  approximate distance transform algorithm, i.e. maskSize=#DIST_MASK_PRECISE is not supported
        ///  yet.
        /// </remarks>
        /// <param name="src">
        /// 8-bit, single-channel (binary) source image.
        /// </param>
        /// <param name="dst">
        /// Output image with calculated distances. It is a 8-bit or 32-bit floating-point,
        ///  single-channel image of the same size as src.
        /// </param>
        /// <param name="labels">
        /// Output 2D array of labels (the discrete Voronoi diagram). It has the type
        ///  CV_32SC1 and the same size as src.
        /// </param>
        /// <param name="distanceType">
        /// Type of distance, see #DistanceTypes
        /// </param>
        /// <param name="maskSize">
        /// Size of the distance transform mask, see #DistanceTransformMasks.
        ///  #DIST_MASK_PRECISE is not supported by this variant. In case of the #DIST_L1 or #DIST_C distance type,
        ///  the parameter is forced to 3 because a \f$3\times 3\f$ mask gives the same result as \f$5\times
        ///  5\f$ or any larger aperture.
        /// </param>
        /// <param name="labelType">
        /// Type of the label array to build, see #DistanceTransformLabelTypes.
        /// </param>
        public static void distanceTransformWithLabels(Mat src, Mat dst, Mat labels, int distanceType, int maskSize, int labelType)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            labels?.ThrowIfDisposed();

            imgproc_Imgproc_distanceTransformWithLabels_10(src._nativeObj, dst._nativeObj, labels._nativeObj, distanceType, maskSize, labelType);

        }

        /// <summary>
        ///  Calculates the distance to the closest zero pixel for each pixel of the source image.
        /// </summary>
        /// <remarks>
        ///  The function cv::distanceTransform calculates the approximate or precise distance from every binary
        ///  image pixel to the nearest zero pixel. For zero image pixels, the distance will obviously be zero.
        ///  
        ///  When maskSize == #DIST_MASK_PRECISE and distanceType == #DIST_L2 , the function runs the
        ///  algorithm described in @cite Felzenszwalb04 . This algorithm is parallelized with the TBB library.
        ///  
        ///  In other cases, the algorithm @cite Borgefors86 is used. This means that for a pixel the function
        ///  finds the shortest path to the nearest zero pixel consisting of basic shifts: horizontal, vertical,
        ///  diagonal, or knight's move (the latest is available for a \f$5\times 5\f$ mask). The overall
        ///  distance is calculated as a sum of these basic distances. Since the distance function should be
        ///  symmetric, all of the horizontal and vertical shifts must have the same cost (denoted as a ), all
        ///  the diagonal shifts must have the same cost (denoted as `b`), and all knight's moves must have the
        ///  same cost (denoted as `c`). For the #DIST_C and #DIST_L1 types, the distance is calculated
        ///  precisely, whereas for #DIST_L2 (Euclidean distance) the distance can be calculated only with a
        ///  relative error (a \f$5\times 5\f$ mask gives more accurate results). For `a`,`b`, and `c`, OpenCV
        ///  uses the values suggested in the original paper:
        ///  - DIST_L1: `a = 1, b = 2`
        ///  - DIST_L2:
        ///      - `3 x 3`: `a=0.955, b=1.3693`
        ///      - `5 x 5`: `a=1, b=1.4, c=2.1969`
        ///  - DIST_C: `a = 1, b = 1`
        ///  
        ///  Typically, for a fast, coarse distance estimation #DIST_L2, a \f$3\times 3\f$ mask is used. For a
        ///  more accurate distance estimation #DIST_L2, a \f$5\times 5\f$ mask or the precise algorithm is used.
        ///  Note that both the precise and the approximate algorithms are linear on the number of pixels.
        ///  
        ///  This variant of the function does not only compute the minimum distance for each pixel \f$(x, y)\f$
        ///  but also identifies the nearest connected component consisting of zero pixels
        ///  (labelType==#DIST_LABEL_CCOMP) or the nearest zero pixel (labelType==#DIST_LABEL_PIXEL). Index of the
        ///  component/pixel is stored in `labels(x, y)`. When labelType==#DIST_LABEL_CCOMP, the function
        ///  automatically finds connected components of zero pixels in the input image and marks them with
        ///  distinct labels. When labelType==#DIST_LABEL_PIXEL, the function scans through the input image and
        ///  marks all the zero pixels with distinct labels.
        ///  
        ///  In this mode, the complexity is still linear. That is, the function provides a very fast way to
        ///  compute the Voronoi diagram for a binary image. Currently, the second variant can use only the
        ///  approximate distance transform algorithm, i.e. maskSize=#DIST_MASK_PRECISE is not supported
        ///  yet.
        /// </remarks>
        /// <param name="src">
        /// 8-bit, single-channel (binary) source image.
        /// </param>
        /// <param name="dst">
        /// Output image with calculated distances. It is a 8-bit or 32-bit floating-point,
        ///  single-channel image of the same size as src.
        /// </param>
        /// <param name="labels">
        /// Output 2D array of labels (the discrete Voronoi diagram). It has the type
        ///  CV_32SC1 and the same size as src.
        /// </param>
        /// <param name="distanceType">
        /// Type of distance, see #DistanceTypes
        /// </param>
        /// <param name="maskSize">
        /// Size of the distance transform mask, see #DistanceTransformMasks.
        ///  #DIST_MASK_PRECISE is not supported by this variant. In case of the #DIST_L1 or #DIST_C distance type,
        ///  the parameter is forced to 3 because a \f$3\times 3\f$ mask gives the same result as \f$5\times
        ///  5\f$ or any larger aperture.
        /// </param>
        /// <param name="labelType">
        /// Type of the label array to build, see #DistanceTransformLabelTypes.
        /// </param>
        public static void distanceTransformWithLabels(Mat src, Mat dst, Mat labels, int distanceType, int maskSize)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            labels?.ThrowIfDisposed();

            imgproc_Imgproc_distanceTransformWithLabels_11(src._nativeObj, dst._nativeObj, labels._nativeObj, distanceType, maskSize);

        }

        //
        // C++:  void cv::distanceTransform(Mat src, Mat& dst, int distanceType, int maskSize, int dstType = CV_32F)
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="src">
        /// 8-bit, single-channel (binary) source image.
        /// </param>
        /// <param name="dst">
        /// Output image with calculated distances. It is a 8-bit or 32-bit floating-point,
        ///  single-channel image of the same size as src .
        /// </param>
        /// <param name="distanceType">
        /// Type of distance, see #DistanceTypes
        /// </param>
        /// <param name="maskSize">
        /// Size of the distance transform mask, see #DistanceTransformMasks. In case of the
        ///  #DIST_L1 or #DIST_C distance type, the parameter is forced to 3 because a \f$3\times 3\f$ mask gives
        ///  the same result as \f$5\times 5\f$ or any larger aperture.
        /// </param>
        /// <param name="dstType">
        /// Type of output image. It can be CV_8U or CV_32F. Type CV_8U can be used only for
        ///  the first variant of the function and distanceType == #DIST_L1.
        /// </param>
        public static void distanceTransform(Mat src, Mat dst, int distanceType, int maskSize, int dstType)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_distanceTransform_10(src._nativeObj, dst._nativeObj, distanceType, maskSize, dstType);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="src">
        /// 8-bit, single-channel (binary) source image.
        /// </param>
        /// <param name="dst">
        /// Output image with calculated distances. It is a 8-bit or 32-bit floating-point,
        ///  single-channel image of the same size as src .
        /// </param>
        /// <param name="distanceType">
        /// Type of distance, see #DistanceTypes
        /// </param>
        /// <param name="maskSize">
        /// Size of the distance transform mask, see #DistanceTransformMasks. In case of the
        ///  #DIST_L1 or #DIST_C distance type, the parameter is forced to 3 because a \f$3\times 3\f$ mask gives
        ///  the same result as \f$5\times 5\f$ or any larger aperture.
        /// </param>
        /// <param name="dstType">
        /// Type of output image. It can be CV_8U or CV_32F. Type CV_8U can be used only for
        ///  the first variant of the function and distanceType == #DIST_L1.
        /// </param>
        public static void distanceTransform(Mat src, Mat dst, int distanceType, int maskSize)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_distanceTransform_11(src._nativeObj, dst._nativeObj, distanceType, maskSize);

        }

        //
        // C++:  int cv::floodFill(Mat& image, Mat& mask, Point seedPoint, Scalar newVal, Rect* rect = 0, Scalar loDiff = Scalar(), Scalar upDiff = Scalar(), int flags = 4)
        //

        /// <summary>
        ///  Fills a connected component with the given color.
        /// </summary>
        /// <remarks>
        ///  The function cv::floodFill fills a connected component starting from the seed point with the specified
        ///  color. The connectivity is determined by the color/brightness closeness of the neighbor pixels. The
        ///  pixel at \f$(x,y)\f$ is considered to belong to the repainted domain if:
        ///  
        ///  - in case of a grayscale image and floating range
        ///  \f[\texttt{src} (x',y')- \texttt{loDiff} \leq \texttt{src} (x,y)  \leq \texttt{src} (x',y')+ \texttt{upDiff}\f]
        ///  
        ///  
        ///  - in case of a grayscale image and fixed range
        ///  \f[\texttt{src} ( \texttt{seedPoint} .x, \texttt{seedPoint} .y)- \texttt{loDiff} \leq \texttt{src} (x,y)  \leq \texttt{src} ( \texttt{seedPoint} .x, \texttt{seedPoint} .y)+ \texttt{upDiff}\f]
        ///  
        ///  
        ///  - in case of a color image and floating range
        ///  \f[\texttt{src} (x',y')_r- \texttt{loDiff} _r \leq \texttt{src} (x,y)_r \leq \texttt{src} (x',y')_r+ \texttt{upDiff} _r,\f]
        ///  \f[\texttt{src} (x',y')_g- \texttt{loDiff} _g \leq \texttt{src} (x,y)_g \leq \texttt{src} (x',y')_g+ \texttt{upDiff} _g\f]
        ///  and
        ///  \f[\texttt{src} (x',y')_b- \texttt{loDiff} _b \leq \texttt{src} (x,y)_b \leq \texttt{src} (x',y')_b+ \texttt{upDiff} _b\f]
        ///  
        ///  
        ///  - in case of a color image and fixed range
        ///  \f[\texttt{src} ( \texttt{seedPoint} .x, \texttt{seedPoint} .y)_r- \texttt{loDiff} _r \leq \texttt{src} (x,y)_r \leq \texttt{src} ( \texttt{seedPoint} .x, \texttt{seedPoint} .y)_r+ \texttt{upDiff} _r,\f]
        ///  \f[\texttt{src} ( \texttt{seedPoint} .x, \texttt{seedPoint} .y)_g- \texttt{loDiff} _g \leq \texttt{src} (x,y)_g \leq \texttt{src} ( \texttt{seedPoint} .x, \texttt{seedPoint} .y)_g+ \texttt{upDiff} _g\f]
        ///  and
        ///  \f[\texttt{src} ( \texttt{seedPoint} .x, \texttt{seedPoint} .y)_b- \texttt{loDiff} _b \leq \texttt{src} (x,y)_b \leq \texttt{src} ( \texttt{seedPoint} .x, \texttt{seedPoint} .y)_b+ \texttt{upDiff} _b\f]
        ///  
        ///  
        ///  where \f$src(x',y')\f$ is the value of one of pixel neighbors that is already known to belong to the
        ///  component. That is, to be added to the connected component, a color/brightness of the pixel should
        ///  be close enough to:
        ///  - Color/brightness of one of its neighbors that already belong to the connected component in case
        ///  of a floating range.
        ///  - Color/brightness of the seed point in case of a fixed range.
        ///  
        ///  Use these functions to either mark a connected component with the specified color in-place, or build
        ///  a mask and then extract the contour, or copy the region to another image, and so on.
        /// </remarks>
        /// <param name="image">
        /// Input/output 1- or 3-channel, 8-bit, or floating-point image. It is modified by the
        ///  function unless the #FLOODFILL_MASK_ONLY flag is set in the second variant of the function. See
        ///  the details below.
        /// </param>
        /// <param name="mask">
        /// Operation mask that should be a single-channel 8-bit image, 2 pixels wider and 2 pixels
        ///  taller than image. If an empty Mat is passed it will be created automatically. Since this is both an
        ///  input and output parameter, you must take responsibility of initializing it.
        ///  Flood-filling cannot go across non-zero pixels in the input mask. For example,
        ///  an edge detector output can be used as a mask to stop filling at edges. On output, pixels in the
        ///  mask corresponding to filled pixels in the image are set to 1 or to the specified value in flags
        ///  as described below. Additionally, the function fills the border of the mask with ones to simplify
        ///  internal processing. It is therefore possible to use the same mask in multiple calls to the function
        ///  to make sure the filled areas do not overlap.
        /// </param>
        /// <param name="seedPoint">
        /// Starting point.
        /// </param>
        /// <param name="newVal">
        /// New value of the repainted domain pixels.
        /// </param>
        /// <param name="loDiff">
        /// Maximal lower brightness/color difference between the currently observed pixel and
        ///  one of its neighbors belonging to the component, or a seed pixel being added to the component.
        /// </param>
        /// <param name="upDiff">
        /// Maximal upper brightness/color difference between the currently observed pixel and
        ///  one of its neighbors belonging to the component, or a seed pixel being added to the component.
        /// </param>
        /// <param name="rect">
        /// Optional output parameter set by the function to the minimum bounding rectangle of the
        ///  repainted domain.
        /// </param>
        /// <param name="flags">
        /// Operation flags. The first 8 bits contain a connectivity value. The default value of
        ///  4 means that only the four nearest neighbor pixels (those that share an edge) are considered. A
        ///  connectivity value of 8 means that the eight nearest neighbor pixels (those that share a corner)
        ///  will be considered. The next 8 bits (8-16) contain a value between 1 and 255 with which to fill
        ///  the mask (the default value is 1). For example, 4 | ( 255 &lt;&lt; 8 ) will consider 4 nearest
        ///  neighbours and fill the mask with a value of 255. The following additional options occupy higher
        ///  bits and therefore may be further combined with the connectivity and mask fill values using
        ///  bit-wise or (|), see #FloodFillFlags.
        /// </param>
        /// <remarks>
        ///  @note Since the mask is larger than the filled image, a pixel \f$(x, y)\f$ in image corresponds to the
        ///  pixel \f$(x+1, y+1)\f$ in the mask .
        ///  
        ///  @sa findContours
        /// </remarks>
        public static int floodFill(Mat image, Mat mask, Point seedPoint, Scalar newVal, Rect rect, Scalar loDiff, Scalar upDiff, int flags)
        {
            image?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            double[] rect_out = new double[4];
            int retVal = imgproc_Imgproc_floodFill_10(image._nativeObj, mask._nativeObj, seedPoint.x, seedPoint.y, newVal.val[0], newVal.val[1], newVal.val[2], newVal.val[3], rect_out, loDiff.val[0], loDiff.val[1], loDiff.val[2], loDiff.val[3], upDiff.val[0], upDiff.val[1], upDiff.val[2], upDiff.val[3], flags);
            if (rect != null) { rect.x = (int)rect_out[0]; rect.y = (int)rect_out[1]; rect.width = (int)rect_out[2]; rect.height = (int)rect_out[3]; }
            return retVal;
        }

        /// <summary>
        ///  Fills a connected component with the given color.
        /// </summary>
        /// <remarks>
        ///  The function cv::floodFill fills a connected component starting from the seed point with the specified
        ///  color. The connectivity is determined by the color/brightness closeness of the neighbor pixels. The
        ///  pixel at \f$(x,y)\f$ is considered to belong to the repainted domain if:
        ///  
        ///  - in case of a grayscale image and floating range
        ///  \f[\texttt{src} (x',y')- \texttt{loDiff} \leq \texttt{src} (x,y)  \leq \texttt{src} (x',y')+ \texttt{upDiff}\f]
        ///  
        ///  
        ///  - in case of a grayscale image and fixed range
        ///  \f[\texttt{src} ( \texttt{seedPoint} .x, \texttt{seedPoint} .y)- \texttt{loDiff} \leq \texttt{src} (x,y)  \leq \texttt{src} ( \texttt{seedPoint} .x, \texttt{seedPoint} .y)+ \texttt{upDiff}\f]
        ///  
        ///  
        ///  - in case of a color image and floating range
        ///  \f[\texttt{src} (x',y')_r- \texttt{loDiff} _r \leq \texttt{src} (x,y)_r \leq \texttt{src} (x',y')_r+ \texttt{upDiff} _r,\f]
        ///  \f[\texttt{src} (x',y')_g- \texttt{loDiff} _g \leq \texttt{src} (x,y)_g \leq \texttt{src} (x',y')_g+ \texttt{upDiff} _g\f]
        ///  and
        ///  \f[\texttt{src} (x',y')_b- \texttt{loDiff} _b \leq \texttt{src} (x,y)_b \leq \texttt{src} (x',y')_b+ \texttt{upDiff} _b\f]
        ///  
        ///  
        ///  - in case of a color image and fixed range
        ///  \f[\texttt{src} ( \texttt{seedPoint} .x, \texttt{seedPoint} .y)_r- \texttt{loDiff} _r \leq \texttt{src} (x,y)_r \leq \texttt{src} ( \texttt{seedPoint} .x, \texttt{seedPoint} .y)_r+ \texttt{upDiff} _r,\f]
        ///  \f[\texttt{src} ( \texttt{seedPoint} .x, \texttt{seedPoint} .y)_g- \texttt{loDiff} _g \leq \texttt{src} (x,y)_g \leq \texttt{src} ( \texttt{seedPoint} .x, \texttt{seedPoint} .y)_g+ \texttt{upDiff} _g\f]
        ///  and
        ///  \f[\texttt{src} ( \texttt{seedPoint} .x, \texttt{seedPoint} .y)_b- \texttt{loDiff} _b \leq \texttt{src} (x,y)_b \leq \texttt{src} ( \texttt{seedPoint} .x, \texttt{seedPoint} .y)_b+ \texttt{upDiff} _b\f]
        ///  
        ///  
        ///  where \f$src(x',y')\f$ is the value of one of pixel neighbors that is already known to belong to the
        ///  component. That is, to be added to the connected component, a color/brightness of the pixel should
        ///  be close enough to:
        ///  - Color/brightness of one of its neighbors that already belong to the connected component in case
        ///  of a floating range.
        ///  - Color/brightness of the seed point in case of a fixed range.
        ///  
        ///  Use these functions to either mark a connected component with the specified color in-place, or build
        ///  a mask and then extract the contour, or copy the region to another image, and so on.
        /// </remarks>
        /// <param name="image">
        /// Input/output 1- or 3-channel, 8-bit, or floating-point image. It is modified by the
        ///  function unless the #FLOODFILL_MASK_ONLY flag is set in the second variant of the function. See
        ///  the details below.
        /// </param>
        /// <param name="mask">
        /// Operation mask that should be a single-channel 8-bit image, 2 pixels wider and 2 pixels
        ///  taller than image. If an empty Mat is passed it will be created automatically. Since this is both an
        ///  input and output parameter, you must take responsibility of initializing it.
        ///  Flood-filling cannot go across non-zero pixels in the input mask. For example,
        ///  an edge detector output can be used as a mask to stop filling at edges. On output, pixels in the
        ///  mask corresponding to filled pixels in the image are set to 1 or to the specified value in flags
        ///  as described below. Additionally, the function fills the border of the mask with ones to simplify
        ///  internal processing. It is therefore possible to use the same mask in multiple calls to the function
        ///  to make sure the filled areas do not overlap.
        /// </param>
        /// <param name="seedPoint">
        /// Starting point.
        /// </param>
        /// <param name="newVal">
        /// New value of the repainted domain pixels.
        /// </param>
        /// <param name="loDiff">
        /// Maximal lower brightness/color difference between the currently observed pixel and
        ///  one of its neighbors belonging to the component, or a seed pixel being added to the component.
        /// </param>
        /// <param name="upDiff">
        /// Maximal upper brightness/color difference between the currently observed pixel and
        ///  one of its neighbors belonging to the component, or a seed pixel being added to the component.
        /// </param>
        /// <param name="rect">
        /// Optional output parameter set by the function to the minimum bounding rectangle of the
        ///  repainted domain.
        /// </param>
        /// <param name="flags">
        /// Operation flags. The first 8 bits contain a connectivity value. The default value of
        ///  4 means that only the four nearest neighbor pixels (those that share an edge) are considered. A
        ///  connectivity value of 8 means that the eight nearest neighbor pixels (those that share a corner)
        ///  will be considered. The next 8 bits (8-16) contain a value between 1 and 255 with which to fill
        ///  the mask (the default value is 1). For example, 4 | ( 255 &lt;&lt; 8 ) will consider 4 nearest
        ///  neighbours and fill the mask with a value of 255. The following additional options occupy higher
        ///  bits and therefore may be further combined with the connectivity and mask fill values using
        ///  bit-wise or (|), see #FloodFillFlags.
        /// </param>
        /// <remarks>
        ///  @note Since the mask is larger than the filled image, a pixel \f$(x, y)\f$ in image corresponds to the
        ///  pixel \f$(x+1, y+1)\f$ in the mask .
        ///  
        ///  @sa findContours
        /// </remarks>
        public static int floodFill(Mat image, Mat mask, Point seedPoint, Scalar newVal, Rect rect, Scalar loDiff, Scalar upDiff)
        {
            image?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            double[] rect_out = new double[4];
            int retVal = imgproc_Imgproc_floodFill_11(image._nativeObj, mask._nativeObj, seedPoint.x, seedPoint.y, newVal.val[0], newVal.val[1], newVal.val[2], newVal.val[3], rect_out, loDiff.val[0], loDiff.val[1], loDiff.val[2], loDiff.val[3], upDiff.val[0], upDiff.val[1], upDiff.val[2], upDiff.val[3]);
            if (rect != null) { rect.x = (int)rect_out[0]; rect.y = (int)rect_out[1]; rect.width = (int)rect_out[2]; rect.height = (int)rect_out[3]; }
            return retVal;
        }

        /// <summary>
        ///  Fills a connected component with the given color.
        /// </summary>
        /// <remarks>
        ///  The function cv::floodFill fills a connected component starting from the seed point with the specified
        ///  color. The connectivity is determined by the color/brightness closeness of the neighbor pixels. The
        ///  pixel at \f$(x,y)\f$ is considered to belong to the repainted domain if:
        ///  
        ///  - in case of a grayscale image and floating range
        ///  \f[\texttt{src} (x',y')- \texttt{loDiff} \leq \texttt{src} (x,y)  \leq \texttt{src} (x',y')+ \texttt{upDiff}\f]
        ///  
        ///  
        ///  - in case of a grayscale image and fixed range
        ///  \f[\texttt{src} ( \texttt{seedPoint} .x, \texttt{seedPoint} .y)- \texttt{loDiff} \leq \texttt{src} (x,y)  \leq \texttt{src} ( \texttt{seedPoint} .x, \texttt{seedPoint} .y)+ \texttt{upDiff}\f]
        ///  
        ///  
        ///  - in case of a color image and floating range
        ///  \f[\texttt{src} (x',y')_r- \texttt{loDiff} _r \leq \texttt{src} (x,y)_r \leq \texttt{src} (x',y')_r+ \texttt{upDiff} _r,\f]
        ///  \f[\texttt{src} (x',y')_g- \texttt{loDiff} _g \leq \texttt{src} (x,y)_g \leq \texttt{src} (x',y')_g+ \texttt{upDiff} _g\f]
        ///  and
        ///  \f[\texttt{src} (x',y')_b- \texttt{loDiff} _b \leq \texttt{src} (x,y)_b \leq \texttt{src} (x',y')_b+ \texttt{upDiff} _b\f]
        ///  
        ///  
        ///  - in case of a color image and fixed range
        ///  \f[\texttt{src} ( \texttt{seedPoint} .x, \texttt{seedPoint} .y)_r- \texttt{loDiff} _r \leq \texttt{src} (x,y)_r \leq \texttt{src} ( \texttt{seedPoint} .x, \texttt{seedPoint} .y)_r+ \texttt{upDiff} _r,\f]
        ///  \f[\texttt{src} ( \texttt{seedPoint} .x, \texttt{seedPoint} .y)_g- \texttt{loDiff} _g \leq \texttt{src} (x,y)_g \leq \texttt{src} ( \texttt{seedPoint} .x, \texttt{seedPoint} .y)_g+ \texttt{upDiff} _g\f]
        ///  and
        ///  \f[\texttt{src} ( \texttt{seedPoint} .x, \texttt{seedPoint} .y)_b- \texttt{loDiff} _b \leq \texttt{src} (x,y)_b \leq \texttt{src} ( \texttt{seedPoint} .x, \texttt{seedPoint} .y)_b+ \texttt{upDiff} _b\f]
        ///  
        ///  
        ///  where \f$src(x',y')\f$ is the value of one of pixel neighbors that is already known to belong to the
        ///  component. That is, to be added to the connected component, a color/brightness of the pixel should
        ///  be close enough to:
        ///  - Color/brightness of one of its neighbors that already belong to the connected component in case
        ///  of a floating range.
        ///  - Color/brightness of the seed point in case of a fixed range.
        ///  
        ///  Use these functions to either mark a connected component with the specified color in-place, or build
        ///  a mask and then extract the contour, or copy the region to another image, and so on.
        /// </remarks>
        /// <param name="image">
        /// Input/output 1- or 3-channel, 8-bit, or floating-point image. It is modified by the
        ///  function unless the #FLOODFILL_MASK_ONLY flag is set in the second variant of the function. See
        ///  the details below.
        /// </param>
        /// <param name="mask">
        /// Operation mask that should be a single-channel 8-bit image, 2 pixels wider and 2 pixels
        ///  taller than image. If an empty Mat is passed it will be created automatically. Since this is both an
        ///  input and output parameter, you must take responsibility of initializing it.
        ///  Flood-filling cannot go across non-zero pixels in the input mask. For example,
        ///  an edge detector output can be used as a mask to stop filling at edges. On output, pixels in the
        ///  mask corresponding to filled pixels in the image are set to 1 or to the specified value in flags
        ///  as described below. Additionally, the function fills the border of the mask with ones to simplify
        ///  internal processing. It is therefore possible to use the same mask in multiple calls to the function
        ///  to make sure the filled areas do not overlap.
        /// </param>
        /// <param name="seedPoint">
        /// Starting point.
        /// </param>
        /// <param name="newVal">
        /// New value of the repainted domain pixels.
        /// </param>
        /// <param name="loDiff">
        /// Maximal lower brightness/color difference between the currently observed pixel and
        ///  one of its neighbors belonging to the component, or a seed pixel being added to the component.
        /// </param>
        /// <param name="upDiff">
        /// Maximal upper brightness/color difference between the currently observed pixel and
        ///  one of its neighbors belonging to the component, or a seed pixel being added to the component.
        /// </param>
        /// <param name="rect">
        /// Optional output parameter set by the function to the minimum bounding rectangle of the
        ///  repainted domain.
        /// </param>
        /// <param name="flags">
        /// Operation flags. The first 8 bits contain a connectivity value. The default value of
        ///  4 means that only the four nearest neighbor pixels (those that share an edge) are considered. A
        ///  connectivity value of 8 means that the eight nearest neighbor pixels (those that share a corner)
        ///  will be considered. The next 8 bits (8-16) contain a value between 1 and 255 with which to fill
        ///  the mask (the default value is 1). For example, 4 | ( 255 &lt;&lt; 8 ) will consider 4 nearest
        ///  neighbours and fill the mask with a value of 255. The following additional options occupy higher
        ///  bits and therefore may be further combined with the connectivity and mask fill values using
        ///  bit-wise or (|), see #FloodFillFlags.
        /// </param>
        /// <remarks>
        ///  @note Since the mask is larger than the filled image, a pixel \f$(x, y)\f$ in image corresponds to the
        ///  pixel \f$(x+1, y+1)\f$ in the mask .
        ///  
        ///  @sa findContours
        /// </remarks>
        public static int floodFill(Mat image, Mat mask, Point seedPoint, Scalar newVal, Rect rect, Scalar loDiff)
        {
            image?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            double[] rect_out = new double[4];
            int retVal = imgproc_Imgproc_floodFill_12(image._nativeObj, mask._nativeObj, seedPoint.x, seedPoint.y, newVal.val[0], newVal.val[1], newVal.val[2], newVal.val[3], rect_out, loDiff.val[0], loDiff.val[1], loDiff.val[2], loDiff.val[3]);
            if (rect != null) { rect.x = (int)rect_out[0]; rect.y = (int)rect_out[1]; rect.width = (int)rect_out[2]; rect.height = (int)rect_out[3]; }
            return retVal;
        }

        /// <summary>
        ///  Fills a connected component with the given color.
        /// </summary>
        /// <remarks>
        ///  The function cv::floodFill fills a connected component starting from the seed point with the specified
        ///  color. The connectivity is determined by the color/brightness closeness of the neighbor pixels. The
        ///  pixel at \f$(x,y)\f$ is considered to belong to the repainted domain if:
        ///  
        ///  - in case of a grayscale image and floating range
        ///  \f[\texttt{src} (x',y')- \texttt{loDiff} \leq \texttt{src} (x,y)  \leq \texttt{src} (x',y')+ \texttt{upDiff}\f]
        ///  
        ///  
        ///  - in case of a grayscale image and fixed range
        ///  \f[\texttt{src} ( \texttt{seedPoint} .x, \texttt{seedPoint} .y)- \texttt{loDiff} \leq \texttt{src} (x,y)  \leq \texttt{src} ( \texttt{seedPoint} .x, \texttt{seedPoint} .y)+ \texttt{upDiff}\f]
        ///  
        ///  
        ///  - in case of a color image and floating range
        ///  \f[\texttt{src} (x',y')_r- \texttt{loDiff} _r \leq \texttt{src} (x,y)_r \leq \texttt{src} (x',y')_r+ \texttt{upDiff} _r,\f]
        ///  \f[\texttt{src} (x',y')_g- \texttt{loDiff} _g \leq \texttt{src} (x,y)_g \leq \texttt{src} (x',y')_g+ \texttt{upDiff} _g\f]
        ///  and
        ///  \f[\texttt{src} (x',y')_b- \texttt{loDiff} _b \leq \texttt{src} (x,y)_b \leq \texttt{src} (x',y')_b+ \texttt{upDiff} _b\f]
        ///  
        ///  
        ///  - in case of a color image and fixed range
        ///  \f[\texttt{src} ( \texttt{seedPoint} .x, \texttt{seedPoint} .y)_r- \texttt{loDiff} _r \leq \texttt{src} (x,y)_r \leq \texttt{src} ( \texttt{seedPoint} .x, \texttt{seedPoint} .y)_r+ \texttt{upDiff} _r,\f]
        ///  \f[\texttt{src} ( \texttt{seedPoint} .x, \texttt{seedPoint} .y)_g- \texttt{loDiff} _g \leq \texttt{src} (x,y)_g \leq \texttt{src} ( \texttt{seedPoint} .x, \texttt{seedPoint} .y)_g+ \texttt{upDiff} _g\f]
        ///  and
        ///  \f[\texttt{src} ( \texttt{seedPoint} .x, \texttt{seedPoint} .y)_b- \texttt{loDiff} _b \leq \texttt{src} (x,y)_b \leq \texttt{src} ( \texttt{seedPoint} .x, \texttt{seedPoint} .y)_b+ \texttt{upDiff} _b\f]
        ///  
        ///  
        ///  where \f$src(x',y')\f$ is the value of one of pixel neighbors that is already known to belong to the
        ///  component. That is, to be added to the connected component, a color/brightness of the pixel should
        ///  be close enough to:
        ///  - Color/brightness of one of its neighbors that already belong to the connected component in case
        ///  of a floating range.
        ///  - Color/brightness of the seed point in case of a fixed range.
        ///  
        ///  Use these functions to either mark a connected component with the specified color in-place, or build
        ///  a mask and then extract the contour, or copy the region to another image, and so on.
        /// </remarks>
        /// <param name="image">
        /// Input/output 1- or 3-channel, 8-bit, or floating-point image. It is modified by the
        ///  function unless the #FLOODFILL_MASK_ONLY flag is set in the second variant of the function. See
        ///  the details below.
        /// </param>
        /// <param name="mask">
        /// Operation mask that should be a single-channel 8-bit image, 2 pixels wider and 2 pixels
        ///  taller than image. If an empty Mat is passed it will be created automatically. Since this is both an
        ///  input and output parameter, you must take responsibility of initializing it.
        ///  Flood-filling cannot go across non-zero pixels in the input mask. For example,
        ///  an edge detector output can be used as a mask to stop filling at edges. On output, pixels in the
        ///  mask corresponding to filled pixels in the image are set to 1 or to the specified value in flags
        ///  as described below. Additionally, the function fills the border of the mask with ones to simplify
        ///  internal processing. It is therefore possible to use the same mask in multiple calls to the function
        ///  to make sure the filled areas do not overlap.
        /// </param>
        /// <param name="seedPoint">
        /// Starting point.
        /// </param>
        /// <param name="newVal">
        /// New value of the repainted domain pixels.
        /// </param>
        /// <param name="loDiff">
        /// Maximal lower brightness/color difference between the currently observed pixel and
        ///  one of its neighbors belonging to the component, or a seed pixel being added to the component.
        /// </param>
        /// <param name="upDiff">
        /// Maximal upper brightness/color difference between the currently observed pixel and
        ///  one of its neighbors belonging to the component, or a seed pixel being added to the component.
        /// </param>
        /// <param name="rect">
        /// Optional output parameter set by the function to the minimum bounding rectangle of the
        ///  repainted domain.
        /// </param>
        /// <param name="flags">
        /// Operation flags. The first 8 bits contain a connectivity value. The default value of
        ///  4 means that only the four nearest neighbor pixels (those that share an edge) are considered. A
        ///  connectivity value of 8 means that the eight nearest neighbor pixels (those that share a corner)
        ///  will be considered. The next 8 bits (8-16) contain a value between 1 and 255 with which to fill
        ///  the mask (the default value is 1). For example, 4 | ( 255 &lt;&lt; 8 ) will consider 4 nearest
        ///  neighbours and fill the mask with a value of 255. The following additional options occupy higher
        ///  bits and therefore may be further combined with the connectivity and mask fill values using
        ///  bit-wise or (|), see #FloodFillFlags.
        /// </param>
        /// <remarks>
        ///  @note Since the mask is larger than the filled image, a pixel \f$(x, y)\f$ in image corresponds to the
        ///  pixel \f$(x+1, y+1)\f$ in the mask .
        ///  
        ///  @sa findContours
        /// </remarks>
        public static int floodFill(Mat image, Mat mask, Point seedPoint, Scalar newVal, Rect rect)
        {
            image?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();
            double[] rect_out = new double[4];
            int retVal = imgproc_Imgproc_floodFill_13(image._nativeObj, mask._nativeObj, seedPoint.x, seedPoint.y, newVal.val[0], newVal.val[1], newVal.val[2], newVal.val[3], rect_out);
            if (rect != null) { rect.x = (int)rect_out[0]; rect.y = (int)rect_out[1]; rect.width = (int)rect_out[2]; rect.height = (int)rect_out[3]; }
            return retVal;
        }

        /// <summary>
        ///  Fills a connected component with the given color.
        /// </summary>
        /// <remarks>
        ///  The function cv::floodFill fills a connected component starting from the seed point with the specified
        ///  color. The connectivity is determined by the color/brightness closeness of the neighbor pixels. The
        ///  pixel at \f$(x,y)\f$ is considered to belong to the repainted domain if:
        ///  
        ///  - in case of a grayscale image and floating range
        ///  \f[\texttt{src} (x',y')- \texttt{loDiff} \leq \texttt{src} (x,y)  \leq \texttt{src} (x',y')+ \texttt{upDiff}\f]
        ///  
        ///  
        ///  - in case of a grayscale image and fixed range
        ///  \f[\texttt{src} ( \texttt{seedPoint} .x, \texttt{seedPoint} .y)- \texttt{loDiff} \leq \texttt{src} (x,y)  \leq \texttt{src} ( \texttt{seedPoint} .x, \texttt{seedPoint} .y)+ \texttt{upDiff}\f]
        ///  
        ///  
        ///  - in case of a color image and floating range
        ///  \f[\texttt{src} (x',y')_r- \texttt{loDiff} _r \leq \texttt{src} (x,y)_r \leq \texttt{src} (x',y')_r+ \texttt{upDiff} _r,\f]
        ///  \f[\texttt{src} (x',y')_g- \texttt{loDiff} _g \leq \texttt{src} (x,y)_g \leq \texttt{src} (x',y')_g+ \texttt{upDiff} _g\f]
        ///  and
        ///  \f[\texttt{src} (x',y')_b- \texttt{loDiff} _b \leq \texttt{src} (x,y)_b \leq \texttt{src} (x',y')_b+ \texttt{upDiff} _b\f]
        ///  
        ///  
        ///  - in case of a color image and fixed range
        ///  \f[\texttt{src} ( \texttt{seedPoint} .x, \texttt{seedPoint} .y)_r- \texttt{loDiff} _r \leq \texttt{src} (x,y)_r \leq \texttt{src} ( \texttt{seedPoint} .x, \texttt{seedPoint} .y)_r+ \texttt{upDiff} _r,\f]
        ///  \f[\texttt{src} ( \texttt{seedPoint} .x, \texttt{seedPoint} .y)_g- \texttt{loDiff} _g \leq \texttt{src} (x,y)_g \leq \texttt{src} ( \texttt{seedPoint} .x, \texttt{seedPoint} .y)_g+ \texttt{upDiff} _g\f]
        ///  and
        ///  \f[\texttt{src} ( \texttt{seedPoint} .x, \texttt{seedPoint} .y)_b- \texttt{loDiff} _b \leq \texttt{src} (x,y)_b \leq \texttt{src} ( \texttt{seedPoint} .x, \texttt{seedPoint} .y)_b+ \texttt{upDiff} _b\f]
        ///  
        ///  
        ///  where \f$src(x',y')\f$ is the value of one of pixel neighbors that is already known to belong to the
        ///  component. That is, to be added to the connected component, a color/brightness of the pixel should
        ///  be close enough to:
        ///  - Color/brightness of one of its neighbors that already belong to the connected component in case
        ///  of a floating range.
        ///  - Color/brightness of the seed point in case of a fixed range.
        ///  
        ///  Use these functions to either mark a connected component with the specified color in-place, or build
        ///  a mask and then extract the contour, or copy the region to another image, and so on.
        /// </remarks>
        /// <param name="image">
        /// Input/output 1- or 3-channel, 8-bit, or floating-point image. It is modified by the
        ///  function unless the #FLOODFILL_MASK_ONLY flag is set in the second variant of the function. See
        ///  the details below.
        /// </param>
        /// <param name="mask">
        /// Operation mask that should be a single-channel 8-bit image, 2 pixels wider and 2 pixels
        ///  taller than image. If an empty Mat is passed it will be created automatically. Since this is both an
        ///  input and output parameter, you must take responsibility of initializing it.
        ///  Flood-filling cannot go across non-zero pixels in the input mask. For example,
        ///  an edge detector output can be used as a mask to stop filling at edges. On output, pixels in the
        ///  mask corresponding to filled pixels in the image are set to 1 or to the specified value in flags
        ///  as described below. Additionally, the function fills the border of the mask with ones to simplify
        ///  internal processing. It is therefore possible to use the same mask in multiple calls to the function
        ///  to make sure the filled areas do not overlap.
        /// </param>
        /// <param name="seedPoint">
        /// Starting point.
        /// </param>
        /// <param name="newVal">
        /// New value of the repainted domain pixels.
        /// </param>
        /// <param name="loDiff">
        /// Maximal lower brightness/color difference between the currently observed pixel and
        ///  one of its neighbors belonging to the component, or a seed pixel being added to the component.
        /// </param>
        /// <param name="upDiff">
        /// Maximal upper brightness/color difference between the currently observed pixel and
        ///  one of its neighbors belonging to the component, or a seed pixel being added to the component.
        /// </param>
        /// <param name="rect">
        /// Optional output parameter set by the function to the minimum bounding rectangle of the
        ///  repainted domain.
        /// </param>
        /// <param name="flags">
        /// Operation flags. The first 8 bits contain a connectivity value. The default value of
        ///  4 means that only the four nearest neighbor pixels (those that share an edge) are considered. A
        ///  connectivity value of 8 means that the eight nearest neighbor pixels (those that share a corner)
        ///  will be considered. The next 8 bits (8-16) contain a value between 1 and 255 with which to fill
        ///  the mask (the default value is 1). For example, 4 | ( 255 &lt;&lt; 8 ) will consider 4 nearest
        ///  neighbours and fill the mask with a value of 255. The following additional options occupy higher
        ///  bits and therefore may be further combined with the connectivity and mask fill values using
        ///  bit-wise or (|), see #FloodFillFlags.
        /// </param>
        /// <remarks>
        ///  @note Since the mask is larger than the filled image, a pixel \f$(x, y)\f$ in image corresponds to the
        ///  pixel \f$(x+1, y+1)\f$ in the mask .
        ///  
        ///  @sa findContours
        /// </remarks>
        public static int floodFill(Mat image, Mat mask, Point seedPoint, Scalar newVal)
        {
            image?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();

            return imgproc_Imgproc_floodFill_14(image._nativeObj, mask._nativeObj, seedPoint.x, seedPoint.y, newVal.val[0], newVal.val[1], newVal.val[2], newVal.val[3]);

        }

        //
        // C++:  void cv::blendLinear(Mat src1, Mat src2, Mat weights1, Mat weights2, Mat& dst)
        //

        /// <remarks>
        ///  @overload
        ///  
        ///  variant without `mask` parameter
        /// </remarks>
        public static void blendLinear(Mat src1, Mat src2, Mat weights1, Mat weights2, Mat dst)
        {
            src1?.ThrowIfDisposed();
            src2?.ThrowIfDisposed();
            weights1?.ThrowIfDisposed();
            weights2?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_blendLinear_10(src1._nativeObj, src2._nativeObj, weights1._nativeObj, weights2._nativeObj, dst._nativeObj);

        }

        //
        // C++:  void cv::alphaComposite(Mat overlay, Mat background, Mat& dst, int op = ALPHA_COMPOSITE_OVER, bool premultiplied = false)
        //

        /// <summary>
        ///  Composites two images according to their alpha channels, using a Porter-Duff operator.
        /// </summary>
        /// <remarks>
        ///  The default operator, #ALPHA_COMPOSITE_OVER, draws overlay on top of background and blends the two
        ///  according to overlay's alpha channel, so that partially-transparent pixels mix smoothly into the
        ///  background with no fringing at the edges. This is what is usually wanted when pasting an RGBA
        ///  sprite, an antialiased glyph or a segmentation mask onto a picture. The other operators of
        ///  #AlphaCompositeOperations select the rest of the Porter-Duff set, for instance
        ///  #ALPHA_COMPOSITE_ATOP to clip the overlay to the background's shape, or #ALPHA_COMPOSITE_DEST_OUT
        ///  to punch a hole in the background.
        ///  
        ///  Only the compositing operator is configurable. The blend mode is always *normal*: the overlay's
        ///  color is taken as-is and is never mixed with the background's color the way the separable blend
        ///  modes of the same specification (multiply, screen, overlay, darken, and so on) do. Blend modes are
        ///  a separate axis and are not implemented here.
        ///  
        ///  All operators are evaluated in premultiplied alpha space, where each one reduces to a pair of
        ///  per-pixel weights \f$F_a\f$, \f$F_b\f$ listed in #AlphaCompositeOperations:
        ///  \f[C_o = C_s F_a + C_b F_b, \qquad \alpha_o = \alpha_s F_a + \alpha_b F_b\f]
        ///  with \f$C_s, \alpha_s\f$ taken from overlay and \f$C_b, \alpha_b\f$ from background. Inputs that
        ///  carry straight (unassociated) alpha are premultiplied on entry and the result is un-premultiplied
        ///  on exit. Both steps reuse #cvtColor with #COLOR_RGBA2mRGBA and #COLOR_mRGBA2RGBA, so alphaComposite
        ///  follows exactly the same alpha conventions as those conversions.
        /// </remarks>
        /// <param name="overlay">
        /// 8-bit 4-channel image (RGBA or BGRA; channel order does not matter as long as it
        ///  matches background) acting as the source of the operator; must be the same size as background.
        /// </param>
        /// <param name="background">
        /// 8-bit 3-channel or 4-channel image acting as the destination of the operator. A
        ///  4-channel background contributes its own alpha to the blend, using the same straight/premultiplied
        ///  convention as overlay, and dst has 4 channels holding the composited alpha \f$\alpha_o\f$. A
        ///  3-channel background is taken to be fully opaque (\f$\alpha_b = 1\f$) and dst has 3 channels;
        ///  since such a dst cannot store \f$\alpha_o\f$, the alpha is dropped and the premultiplied color is
        ///  written, which is what Cairo does when the target surface has no alpha channel. Operators whose
        ///  result is not opaque (#ALPHA_COMPOSITE_CLEAR, #ALPHA_COMPOSITE_OUT, #ALPHA_COMPOSITE_XOR and
        ///  others) therefore darken toward black on a 3-channel background; pass a 4-channel background to
        ///  keep the alpha.
        /// </param>
        /// <param name="dst">
        /// output image, created with the same size and type as background. It may be the same
        ///  array as background.
        /// </param>
        /// <param name="op">
        /// compositing operator, one of #AlphaCompositeOperations.
        /// </param>
        /// <param name="premultiplied">
        /// false (the default) if overlay's alpha (and background's, when it has one) is
        ///  straight/unassociated, as produced by e.g. `imread(..., IMREAD_UNCHANGED)`; true if it is already
        ///  premultiplied, which skips the internal conversion.
        /// </param>
        /// <remarks>
        ///  @sa cvtColor, COLOR_RGBA2mRGBA, COLOR_mRGBA2RGBA, blendLinear, addWeighted
        /// </remarks>
        public static void alphaComposite(Mat overlay, Mat background, Mat dst, int op, bool premultiplied)
        {
            overlay?.ThrowIfDisposed();
            background?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_alphaComposite_10(overlay._nativeObj, background._nativeObj, dst._nativeObj, op, premultiplied);

        }

        /// <summary>
        ///  Composites two images according to their alpha channels, using a Porter-Duff operator.
        /// </summary>
        /// <remarks>
        ///  The default operator, #ALPHA_COMPOSITE_OVER, draws overlay on top of background and blends the two
        ///  according to overlay's alpha channel, so that partially-transparent pixels mix smoothly into the
        ///  background with no fringing at the edges. This is what is usually wanted when pasting an RGBA
        ///  sprite, an antialiased glyph or a segmentation mask onto a picture. The other operators of
        ///  #AlphaCompositeOperations select the rest of the Porter-Duff set, for instance
        ///  #ALPHA_COMPOSITE_ATOP to clip the overlay to the background's shape, or #ALPHA_COMPOSITE_DEST_OUT
        ///  to punch a hole in the background.
        ///  
        ///  Only the compositing operator is configurable. The blend mode is always *normal*: the overlay's
        ///  color is taken as-is and is never mixed with the background's color the way the separable blend
        ///  modes of the same specification (multiply, screen, overlay, darken, and so on) do. Blend modes are
        ///  a separate axis and are not implemented here.
        ///  
        ///  All operators are evaluated in premultiplied alpha space, where each one reduces to a pair of
        ///  per-pixel weights \f$F_a\f$, \f$F_b\f$ listed in #AlphaCompositeOperations:
        ///  \f[C_o = C_s F_a + C_b F_b, \qquad \alpha_o = \alpha_s F_a + \alpha_b F_b\f]
        ///  with \f$C_s, \alpha_s\f$ taken from overlay and \f$C_b, \alpha_b\f$ from background. Inputs that
        ///  carry straight (unassociated) alpha are premultiplied on entry and the result is un-premultiplied
        ///  on exit. Both steps reuse #cvtColor with #COLOR_RGBA2mRGBA and #COLOR_mRGBA2RGBA, so alphaComposite
        ///  follows exactly the same alpha conventions as those conversions.
        /// </remarks>
        /// <param name="overlay">
        /// 8-bit 4-channel image (RGBA or BGRA; channel order does not matter as long as it
        ///  matches background) acting as the source of the operator; must be the same size as background.
        /// </param>
        /// <param name="background">
        /// 8-bit 3-channel or 4-channel image acting as the destination of the operator. A
        ///  4-channel background contributes its own alpha to the blend, using the same straight/premultiplied
        ///  convention as overlay, and dst has 4 channels holding the composited alpha \f$\alpha_o\f$. A
        ///  3-channel background is taken to be fully opaque (\f$\alpha_b = 1\f$) and dst has 3 channels;
        ///  since such a dst cannot store \f$\alpha_o\f$, the alpha is dropped and the premultiplied color is
        ///  written, which is what Cairo does when the target surface has no alpha channel. Operators whose
        ///  result is not opaque (#ALPHA_COMPOSITE_CLEAR, #ALPHA_COMPOSITE_OUT, #ALPHA_COMPOSITE_XOR and
        ///  others) therefore darken toward black on a 3-channel background; pass a 4-channel background to
        ///  keep the alpha.
        /// </param>
        /// <param name="dst">
        /// output image, created with the same size and type as background. It may be the same
        ///  array as background.
        /// </param>
        /// <param name="op">
        /// compositing operator, one of #AlphaCompositeOperations.
        /// </param>
        /// <param name="premultiplied">
        /// false (the default) if overlay's alpha (and background's, when it has one) is
        ///  straight/unassociated, as produced by e.g. `imread(..., IMREAD_UNCHANGED)`; true if it is already
        ///  premultiplied, which skips the internal conversion.
        /// </param>
        /// <remarks>
        ///  @sa cvtColor, COLOR_RGBA2mRGBA, COLOR_mRGBA2RGBA, blendLinear, addWeighted
        /// </remarks>
        public static void alphaComposite(Mat overlay, Mat background, Mat dst, int op)
        {
            overlay?.ThrowIfDisposed();
            background?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_alphaComposite_11(overlay._nativeObj, background._nativeObj, dst._nativeObj, op);

        }

        /// <summary>
        ///  Composites two images according to their alpha channels, using a Porter-Duff operator.
        /// </summary>
        /// <remarks>
        ///  The default operator, #ALPHA_COMPOSITE_OVER, draws overlay on top of background and blends the two
        ///  according to overlay's alpha channel, so that partially-transparent pixels mix smoothly into the
        ///  background with no fringing at the edges. This is what is usually wanted when pasting an RGBA
        ///  sprite, an antialiased glyph or a segmentation mask onto a picture. The other operators of
        ///  #AlphaCompositeOperations select the rest of the Porter-Duff set, for instance
        ///  #ALPHA_COMPOSITE_ATOP to clip the overlay to the background's shape, or #ALPHA_COMPOSITE_DEST_OUT
        ///  to punch a hole in the background.
        ///  
        ///  Only the compositing operator is configurable. The blend mode is always *normal*: the overlay's
        ///  color is taken as-is and is never mixed with the background's color the way the separable blend
        ///  modes of the same specification (multiply, screen, overlay, darken, and so on) do. Blend modes are
        ///  a separate axis and are not implemented here.
        ///  
        ///  All operators are evaluated in premultiplied alpha space, where each one reduces to a pair of
        ///  per-pixel weights \f$F_a\f$, \f$F_b\f$ listed in #AlphaCompositeOperations:
        ///  \f[C_o = C_s F_a + C_b F_b, \qquad \alpha_o = \alpha_s F_a + \alpha_b F_b\f]
        ///  with \f$C_s, \alpha_s\f$ taken from overlay and \f$C_b, \alpha_b\f$ from background. Inputs that
        ///  carry straight (unassociated) alpha are premultiplied on entry and the result is un-premultiplied
        ///  on exit. Both steps reuse #cvtColor with #COLOR_RGBA2mRGBA and #COLOR_mRGBA2RGBA, so alphaComposite
        ///  follows exactly the same alpha conventions as those conversions.
        /// </remarks>
        /// <param name="overlay">
        /// 8-bit 4-channel image (RGBA or BGRA; channel order does not matter as long as it
        ///  matches background) acting as the source of the operator; must be the same size as background.
        /// </param>
        /// <param name="background">
        /// 8-bit 3-channel or 4-channel image acting as the destination of the operator. A
        ///  4-channel background contributes its own alpha to the blend, using the same straight/premultiplied
        ///  convention as overlay, and dst has 4 channels holding the composited alpha \f$\alpha_o\f$. A
        ///  3-channel background is taken to be fully opaque (\f$\alpha_b = 1\f$) and dst has 3 channels;
        ///  since such a dst cannot store \f$\alpha_o\f$, the alpha is dropped and the premultiplied color is
        ///  written, which is what Cairo does when the target surface has no alpha channel. Operators whose
        ///  result is not opaque (#ALPHA_COMPOSITE_CLEAR, #ALPHA_COMPOSITE_OUT, #ALPHA_COMPOSITE_XOR and
        ///  others) therefore darken toward black on a 3-channel background; pass a 4-channel background to
        ///  keep the alpha.
        /// </param>
        /// <param name="dst">
        /// output image, created with the same size and type as background. It may be the same
        ///  array as background.
        /// </param>
        /// <param name="op">
        /// compositing operator, one of #AlphaCompositeOperations.
        /// </param>
        /// <param name="premultiplied">
        /// false (the default) if overlay's alpha (and background's, when it has one) is
        ///  straight/unassociated, as produced by e.g. `imread(..., IMREAD_UNCHANGED)`; true if it is already
        ///  premultiplied, which skips the internal conversion.
        /// </param>
        /// <remarks>
        ///  @sa cvtColor, COLOR_RGBA2mRGBA, COLOR_mRGBA2RGBA, blendLinear, addWeighted
        /// </remarks>
        public static void alphaComposite(Mat overlay, Mat background, Mat dst)
        {
            overlay?.ThrowIfDisposed();
            background?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_alphaComposite_12(overlay._nativeObj, background._nativeObj, dst._nativeObj);

        }

        //
        // C++:  void cv::cvtColor(Mat src, Mat& dst, int code, int dstCn = 0, AlgorithmHint hint = cv::ALGO_HINT_DEFAULT)
        //

        /// <summary>
        ///  Converts an image from one color space to another.
        /// </summary>
        /// <remarks>
        ///  The function converts an input image from one color space to another. In case of a transformation
        ///  to-from RGB color space, the order of the channels should be specified explicitly (RGB or BGR). Note
        ///  that the default color format in OpenCV is often referred to as RGB but it is actually BGR (the
        ///  bytes are reversed). So the first byte in a standard (24-bit) color image will be an 8-bit Blue
        ///  component, the second byte will be Green, and the third byte will be Red. The fourth, fifth, and
        ///  sixth bytes would then be the second pixel (Blue, then Green, then Red), and so on.
        ///  
        ///  The conventional ranges for R, G, and B channel values are:
        ///  -   0 to 255 for CV_8U images
        ///  -   0 to 65535 for CV_16U images
        ///  -   0 to 1 for CV_32F images
        ///  
        ///  In case of linear transformations, the range does not matter. But in case of a non-linear
        ///  transformation, an input RGB image should be normalized to the proper value range to get the correct
        ///  results, for example, for RGB \f$\rightarrow\f$ L\*u\*v\* transformation. For example, if you have a
        ///  32-bit floating-point image directly converted from an 8-bit image without any scaling, then it will
        ///  have the 0..255 value range instead of 0..1 assumed by the function. So, before calling #cvtColor ,
        ///  you need first to scale the image down:
        /// </remarks>
        /// <code language="c++">
        ///      img *= 1./255;
        ///      cvtColor(img, img, COLOR_BGR2Luv);
        /// </code>
        /// <remarks>
        ///  If you use #cvtColor with 8-bit images, the conversion will have some information lost. For many
        ///  applications, this will not be noticeable but it is recommended to use 32-bit images in applications
        ///  that need the full range of colors or that convert an image before an operation and then convert
        ///  back.
        ///  
        ///  If conversion adds the alpha channel, its value will set to the maximum of corresponding channel
        ///  range: 255 for CV_8U, 65535 for CV_16U, 1 for CV_32F.
        /// </remarks>
        /// <param name="src">
        /// input image: 8-bit unsigned, 16-bit unsigned ( CV_16UC... ), or single-precision
        ///  floating-point.
        /// </param>
        /// <param name="dst">
        /// output image of the same size and depth as src.
        /// </param>
        /// <param name="code">
        /// color space conversion code (see #ColorConversionCodes).
        /// </param>
        /// <param name="dstCn">
        /// number of channels in the destination image; if the parameter is 0, the number of the
        ///  channels is derived automatically from src and code.
        /// </param>
        /// <param name="hint">
        /// Implementation modification flags. See #AlgorithmHint
        /// </param>
        /// <remarks>
        ///  @note The source image (src) must be of an appropriate type for the desired color conversion. see ColorConversionCodes
        ///  @see @ref imgproc_color_conversions
        /// </remarks>
        public static void cvtColor(Mat src, Mat dst, int code, int dstCn, int hint)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_cvtColor_10(src._nativeObj, dst._nativeObj, code, dstCn, hint);

        }

        /// <summary>
        ///  Converts an image from one color space to another.
        /// </summary>
        /// <remarks>
        ///  The function converts an input image from one color space to another. In case of a transformation
        ///  to-from RGB color space, the order of the channels should be specified explicitly (RGB or BGR). Note
        ///  that the default color format in OpenCV is often referred to as RGB but it is actually BGR (the
        ///  bytes are reversed). So the first byte in a standard (24-bit) color image will be an 8-bit Blue
        ///  component, the second byte will be Green, and the third byte will be Red. The fourth, fifth, and
        ///  sixth bytes would then be the second pixel (Blue, then Green, then Red), and so on.
        ///  
        ///  The conventional ranges for R, G, and B channel values are:
        ///  -   0 to 255 for CV_8U images
        ///  -   0 to 65535 for CV_16U images
        ///  -   0 to 1 for CV_32F images
        ///  
        ///  In case of linear transformations, the range does not matter. But in case of a non-linear
        ///  transformation, an input RGB image should be normalized to the proper value range to get the correct
        ///  results, for example, for RGB \f$\rightarrow\f$ L\*u\*v\* transformation. For example, if you have a
        ///  32-bit floating-point image directly converted from an 8-bit image without any scaling, then it will
        ///  have the 0..255 value range instead of 0..1 assumed by the function. So, before calling #cvtColor ,
        ///  you need first to scale the image down:
        /// </remarks>
        /// <code language="c++">
        ///      img *= 1./255;
        ///      cvtColor(img, img, COLOR_BGR2Luv);
        /// </code>
        /// <remarks>
        ///  If you use #cvtColor with 8-bit images, the conversion will have some information lost. For many
        ///  applications, this will not be noticeable but it is recommended to use 32-bit images in applications
        ///  that need the full range of colors or that convert an image before an operation and then convert
        ///  back.
        ///  
        ///  If conversion adds the alpha channel, its value will set to the maximum of corresponding channel
        ///  range: 255 for CV_8U, 65535 for CV_16U, 1 for CV_32F.
        /// </remarks>
        /// <param name="src">
        /// input image: 8-bit unsigned, 16-bit unsigned ( CV_16UC... ), or single-precision
        ///  floating-point.
        /// </param>
        /// <param name="dst">
        /// output image of the same size and depth as src.
        /// </param>
        /// <param name="code">
        /// color space conversion code (see #ColorConversionCodes).
        /// </param>
        /// <param name="dstCn">
        /// number of channels in the destination image; if the parameter is 0, the number of the
        ///  channels is derived automatically from src and code.
        /// </param>
        /// <param name="hint">
        /// Implementation modification flags. See #AlgorithmHint
        /// </param>
        /// <remarks>
        ///  @note The source image (src) must be of an appropriate type for the desired color conversion. see ColorConversionCodes
        ///  @see @ref imgproc_color_conversions
        /// </remarks>
        public static void cvtColor(Mat src, Mat dst, int code, int dstCn)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_cvtColor_11(src._nativeObj, dst._nativeObj, code, dstCn);

        }

        /// <summary>
        ///  Converts an image from one color space to another.
        /// </summary>
        /// <remarks>
        ///  The function converts an input image from one color space to another. In case of a transformation
        ///  to-from RGB color space, the order of the channels should be specified explicitly (RGB or BGR). Note
        ///  that the default color format in OpenCV is often referred to as RGB but it is actually BGR (the
        ///  bytes are reversed). So the first byte in a standard (24-bit) color image will be an 8-bit Blue
        ///  component, the second byte will be Green, and the third byte will be Red. The fourth, fifth, and
        ///  sixth bytes would then be the second pixel (Blue, then Green, then Red), and so on.
        ///  
        ///  The conventional ranges for R, G, and B channel values are:
        ///  -   0 to 255 for CV_8U images
        ///  -   0 to 65535 for CV_16U images
        ///  -   0 to 1 for CV_32F images
        ///  
        ///  In case of linear transformations, the range does not matter. But in case of a non-linear
        ///  transformation, an input RGB image should be normalized to the proper value range to get the correct
        ///  results, for example, for RGB \f$\rightarrow\f$ L\*u\*v\* transformation. For example, if you have a
        ///  32-bit floating-point image directly converted from an 8-bit image without any scaling, then it will
        ///  have the 0..255 value range instead of 0..1 assumed by the function. So, before calling #cvtColor ,
        ///  you need first to scale the image down:
        /// </remarks>
        /// <code language="c++">
        ///      img *= 1./255;
        ///      cvtColor(img, img, COLOR_BGR2Luv);
        /// </code>
        /// <remarks>
        ///  If you use #cvtColor with 8-bit images, the conversion will have some information lost. For many
        ///  applications, this will not be noticeable but it is recommended to use 32-bit images in applications
        ///  that need the full range of colors or that convert an image before an operation and then convert
        ///  back.
        ///  
        ///  If conversion adds the alpha channel, its value will set to the maximum of corresponding channel
        ///  range: 255 for CV_8U, 65535 for CV_16U, 1 for CV_32F.
        /// </remarks>
        /// <param name="src">
        /// input image: 8-bit unsigned, 16-bit unsigned ( CV_16UC... ), or single-precision
        ///  floating-point.
        /// </param>
        /// <param name="dst">
        /// output image of the same size and depth as src.
        /// </param>
        /// <param name="code">
        /// color space conversion code (see #ColorConversionCodes).
        /// </param>
        /// <param name="dstCn">
        /// number of channels in the destination image; if the parameter is 0, the number of the
        ///  channels is derived automatically from src and code.
        /// </param>
        /// <param name="hint">
        /// Implementation modification flags. See #AlgorithmHint
        /// </param>
        /// <remarks>
        ///  @note The source image (src) must be of an appropriate type for the desired color conversion. see ColorConversionCodes
        ///  @see @ref imgproc_color_conversions
        /// </remarks>
        public static void cvtColor(Mat src, Mat dst, int code)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_cvtColor_12(src._nativeObj, dst._nativeObj, code);

        }

        //
        // C++:  void cv::cvtColorTwoPlane(Mat src1, Mat src2, Mat& dst, int code, AlgorithmHint hint = cv::ALGO_HINT_DEFAULT)
        //

        /// <summary>
        ///  Converts an image from one color space to another where the source image is
        ///  stored in two planes.
        /// </summary>
        /// <remarks>
        ///  This function only supports YUV420 to RGB conversion as of now.
        /// </remarks>
        /// <param name="src1">
        /// 8-bit image (#CV_8U) of the Y plane.
        /// </param>
        /// <param name="src2">
        /// image containing interleaved U/V plane.
        /// </param>
        /// <param name="dst">
        /// output image.
        /// </param>
        /// <param name="code">
        /// Specifies the type of conversion. It can take any of the following values:
        ///  - #COLOR_YUV2BGR_NV12
        ///  - #COLOR_YUV2RGB_NV12
        ///  - #COLOR_YUV2BGRA_NV12
        ///  - #COLOR_YUV2RGBA_NV12
        ///  - #COLOR_YUV2BGR_NV21
        ///  - #COLOR_YUV2RGB_NV21
        ///  - #COLOR_YUV2BGRA_NV21
        ///  - #COLOR_YUV2RGBA_NV21
        /// </param>
        /// <param name="hint">
        /// Implementation modification flags. See #AlgorithmHint
        /// </param>
        public static void cvtColorTwoPlane(Mat src1, Mat src2, Mat dst, int code, int hint)
        {
            src1?.ThrowIfDisposed();
            src2?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_cvtColorTwoPlane_10(src1._nativeObj, src2._nativeObj, dst._nativeObj, code, hint);

        }

        /// <summary>
        ///  Converts an image from one color space to another where the source image is
        ///  stored in two planes.
        /// </summary>
        /// <remarks>
        ///  This function only supports YUV420 to RGB conversion as of now.
        /// </remarks>
        /// <param name="src1">
        /// 8-bit image (#CV_8U) of the Y plane.
        /// </param>
        /// <param name="src2">
        /// image containing interleaved U/V plane.
        /// </param>
        /// <param name="dst">
        /// output image.
        /// </param>
        /// <param name="code">
        /// Specifies the type of conversion. It can take any of the following values:
        ///  - #COLOR_YUV2BGR_NV12
        ///  - #COLOR_YUV2RGB_NV12
        ///  - #COLOR_YUV2BGRA_NV12
        ///  - #COLOR_YUV2RGBA_NV12
        ///  - #COLOR_YUV2BGR_NV21
        ///  - #COLOR_YUV2RGB_NV21
        ///  - #COLOR_YUV2BGRA_NV21
        ///  - #COLOR_YUV2RGBA_NV21
        /// </param>
        /// <param name="hint">
        /// Implementation modification flags. See #AlgorithmHint
        /// </param>
        public static void cvtColorTwoPlane(Mat src1, Mat src2, Mat dst, int code)
        {
            src1?.ThrowIfDisposed();
            src2?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_cvtColorTwoPlane_11(src1._nativeObj, src2._nativeObj, dst._nativeObj, code);

        }

        //
        // C++:  void cv::demosaicing(Mat src, Mat& dst, int code, int dstCn = 0)
        //

        /// <summary>
        ///  main function for all demosaicing processes
        /// </summary>
        /// <param name="src">
        /// input image: 8-bit unsigned or 16-bit unsigned.
        /// </param>
        /// <param name="dst">
        /// output image of the same size and depth as src.
        /// </param>
        /// <param name="code">
        /// Color space conversion code (see the description below).
        /// </param>
        /// <param name="dstCn">
        /// number of channels in the destination image; if the parameter is 0, the number of the
        ///  channels is derived automatically from src and code.
        /// </param>
        /// <remarks>
        ///  The function can do the following transformations:
        ///  
        ///  -   Demosaicing using bilinear interpolation
        ///  
        ///      #COLOR_BayerBG2BGR , #COLOR_BayerGB2BGR , #COLOR_BayerRG2BGR , #COLOR_BayerGR2BGR
        ///  
        ///      #COLOR_BayerBG2GRAY , #COLOR_BayerGB2GRAY , #COLOR_BayerRG2GRAY , #COLOR_BayerGR2GRAY
        ///  
        ///  -   Demosaicing using Variable Number of Gradients.
        ///  
        ///      #COLOR_BayerBG2BGR_VNG , #COLOR_BayerGB2BGR_VNG , #COLOR_BayerRG2BGR_VNG , #COLOR_BayerGR2BGR_VNG
        ///  
        ///  -   Edge-Aware Demosaicing.
        ///  
        ///      #COLOR_BayerBG2BGR_EA , #COLOR_BayerGB2BGR_EA , #COLOR_BayerRG2BGR_EA , #COLOR_BayerGR2BGR_EA
        ///  
        ///  -   Demosaicing with alpha channel
        ///  
        ///      #COLOR_BayerBG2BGRA , #COLOR_BayerGB2BGRA , #COLOR_BayerRG2BGRA , #COLOR_BayerGR2BGRA
        ///  
        ///  @note The source image (src) must be of an appropriate type for the desired color conversion. see ColorConversionCodes
        ///  @sa cvtColor
        /// </remarks>
        public static void demosaicing(Mat src, Mat dst, int code, int dstCn)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_demosaicing_10(src._nativeObj, dst._nativeObj, code, dstCn);

        }

        /// <summary>
        ///  main function for all demosaicing processes
        /// </summary>
        /// <param name="src">
        /// input image: 8-bit unsigned or 16-bit unsigned.
        /// </param>
        /// <param name="dst">
        /// output image of the same size and depth as src.
        /// </param>
        /// <param name="code">
        /// Color space conversion code (see the description below).
        /// </param>
        /// <param name="dstCn">
        /// number of channels in the destination image; if the parameter is 0, the number of the
        ///  channels is derived automatically from src and code.
        /// </param>
        /// <remarks>
        ///  The function can do the following transformations:
        ///  
        ///  -   Demosaicing using bilinear interpolation
        ///  
        ///      #COLOR_BayerBG2BGR , #COLOR_BayerGB2BGR , #COLOR_BayerRG2BGR , #COLOR_BayerGR2BGR
        ///  
        ///      #COLOR_BayerBG2GRAY , #COLOR_BayerGB2GRAY , #COLOR_BayerRG2GRAY , #COLOR_BayerGR2GRAY
        ///  
        ///  -   Demosaicing using Variable Number of Gradients.
        ///  
        ///      #COLOR_BayerBG2BGR_VNG , #COLOR_BayerGB2BGR_VNG , #COLOR_BayerRG2BGR_VNG , #COLOR_BayerGR2BGR_VNG
        ///  
        ///  -   Edge-Aware Demosaicing.
        ///  
        ///      #COLOR_BayerBG2BGR_EA , #COLOR_BayerGB2BGR_EA , #COLOR_BayerRG2BGR_EA , #COLOR_BayerGR2BGR_EA
        ///  
        ///  -   Demosaicing with alpha channel
        ///  
        ///      #COLOR_BayerBG2BGRA , #COLOR_BayerGB2BGRA , #COLOR_BayerRG2BGRA , #COLOR_BayerGR2BGRA
        ///  
        ///  @note The source image (src) must be of an appropriate type for the desired color conversion. see ColorConversionCodes
        ///  @sa cvtColor
        /// </remarks>
        public static void demosaicing(Mat src, Mat dst, int code)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_demosaicing_11(src._nativeObj, dst._nativeObj, code);

        }

        //
        // C++:  void cv::matchTemplate(Mat image, Mat templ, Mat& result, int method, Mat mask = Mat())
        //

        /// <summary>
        ///  Compares a template against overlapped image regions.
        /// </summary>
        /// <remarks>
        ///  The function slides through image , compares the overlapped patches of size \f$w \times h\f$ against
        ///  templ using the specified method and stores the comparison results in result . #TemplateMatchModes
        ///  describes the formulae for the available comparison methods ( \f$I\f$ denotes image, \f$T\f$
        ///  template, \f$R\f$ result, \f$M\f$ the optional mask ). The summation is done over template and/or
        ///  the image patch: \f$x' = 0...w-1, y' = 0...h-1\f$
        ///  
        ///  After the function finishes the comparison, the best matches can be found as global minimums (when
        ///  #TM_SQDIFF was used) or maximums (when #TM_CCORR or #TM_CCOEFF was used) using the
        ///  #minMaxLoc function. In case of a color image, template summation in the numerator and each sum in
        ///  the denominator is done over all of the channels and separate mean values are used for each channel.
        ///  That is, the function can take a color template and a color image. The result will still be a
        ///  single-channel image, which is easier to analyze.
        /// </remarks>
        /// <param name="image">
        /// Image where the search is running. It must be 8-bit or 32-bit floating-point.
        /// </param>
        /// <param name="templ">
        /// Searched template. It must be not greater than the source image and have the same
        ///  data type.
        /// </param>
        /// <param name="result">
        /// Map of comparison results. It must be single-channel 32-bit floating-point. If image
        ///  is \f$W \times H\f$ and templ is \f$w \times h\f$ , then result is \f$(W-w+1) \times (H-h+1)\f$ .
        /// </param>
        /// <param name="method">
        /// Parameter specifying the comparison method, see #TemplateMatchModes
        /// </param>
        /// <param name="mask">
        /// Optional mask. It must have the same size as templ. It must either have the same number
        ///              of channels as template or only one channel, which is then used for all template and
        ///              image channels. If the data type is #CV_8U, the mask is interpreted as a binary mask,
        ///              meaning only elements where mask is nonzero are used and are kept unchanged independent
        ///              of the actual mask value (weight equals 1). For data type #CV_32F, the mask values are
        ///              used as weights. The exact formulas are documented in #TemplateMatchModes.
        /// </param>
        public static void matchTemplate(Mat image, Mat templ, Mat result, int method, Mat mask)
        {
            image?.ThrowIfDisposed();
            templ?.ThrowIfDisposed();
            result?.ThrowIfDisposed();
            mask?.ThrowIfDisposed();

            imgproc_Imgproc_matchTemplate_10(image._nativeObj, templ._nativeObj, result._nativeObj, method, mask._nativeObj);

        }

        /// <summary>
        ///  Compares a template against overlapped image regions.
        /// </summary>
        /// <remarks>
        ///  The function slides through image , compares the overlapped patches of size \f$w \times h\f$ against
        ///  templ using the specified method and stores the comparison results in result . #TemplateMatchModes
        ///  describes the formulae for the available comparison methods ( \f$I\f$ denotes image, \f$T\f$
        ///  template, \f$R\f$ result, \f$M\f$ the optional mask ). The summation is done over template and/or
        ///  the image patch: \f$x' = 0...w-1, y' = 0...h-1\f$
        ///  
        ///  After the function finishes the comparison, the best matches can be found as global minimums (when
        ///  #TM_SQDIFF was used) or maximums (when #TM_CCORR or #TM_CCOEFF was used) using the
        ///  #minMaxLoc function. In case of a color image, template summation in the numerator and each sum in
        ///  the denominator is done over all of the channels and separate mean values are used for each channel.
        ///  That is, the function can take a color template and a color image. The result will still be a
        ///  single-channel image, which is easier to analyze.
        /// </remarks>
        /// <param name="image">
        /// Image where the search is running. It must be 8-bit or 32-bit floating-point.
        /// </param>
        /// <param name="templ">
        /// Searched template. It must be not greater than the source image and have the same
        ///  data type.
        /// </param>
        /// <param name="result">
        /// Map of comparison results. It must be single-channel 32-bit floating-point. If image
        ///  is \f$W \times H\f$ and templ is \f$w \times h\f$ , then result is \f$(W-w+1) \times (H-h+1)\f$ .
        /// </param>
        /// <param name="method">
        /// Parameter specifying the comparison method, see #TemplateMatchModes
        /// </param>
        /// <param name="mask">
        /// Optional mask. It must have the same size as templ. It must either have the same number
        ///              of channels as template or only one channel, which is then used for all template and
        ///              image channels. If the data type is #CV_8U, the mask is interpreted as a binary mask,
        ///              meaning only elements where mask is nonzero are used and are kept unchanged independent
        ///              of the actual mask value (weight equals 1). For data type #CV_32F, the mask values are
        ///              used as weights. The exact formulas are documented in #TemplateMatchModes.
        /// </param>
        public static void matchTemplate(Mat image, Mat templ, Mat result, int method)
        {
            image?.ThrowIfDisposed();
            templ?.ThrowIfDisposed();
            result?.ThrowIfDisposed();

            imgproc_Imgproc_matchTemplate_11(image._nativeObj, templ._nativeObj, result._nativeObj, method);

        }

        //
        // C++:  int cv::connectedComponents(Mat image, Mat& labels, int connectivity, int ltype, int ccltype)
        //

        /// <summary>
        ///  computes the connected components labeled image of boolean image
        /// </summary>
        /// <remarks>
        ///  image with 4 or 8 way connectivity - returns N, the total number of labels [0, N-1] where 0
        ///  represents the background label. ltype specifies the output label image type, an important
        ///  consideration based on the total number of labels or alternatively the total number of pixels in
        ///  the source image. ccltype specifies the connected components labeling algorithm to use, currently
        ///  Bolelli (Spaghetti) @cite Bolelli2019, Grana (BBDT) @cite Grana2010 and Wu's (SAUF) @cite Wu2009 algorithms
        ///  are supported, see the #ConnectedComponentsAlgorithmsTypes for details. Note that SAUF algorithm forces
        ///  a row major ordering of labels while Spaghetti and BBDT do not.
        ///  This function uses parallel version of the algorithms if at least one allowed
        ///  parallel framework is enabled and if the rows of the image are at least twice the number returned by #getNumberOfCPUs.
        /// </remarks>
        /// <param name="image">
        /// the 8-bit single-channel image to be labeled
        /// </param>
        /// <param name="labels">
        /// destination labeled image
        /// </param>
        /// <param name="connectivity">
        /// 8 or 4 for 8-way or 4-way connectivity respectively
        /// </param>
        /// <param name="ltype">
        /// output image label type. Currently CV_32S and CV_16U are supported.
        /// </param>
        /// <param name="ccltype">
        /// connected components algorithm type (see the #ConnectedComponentsAlgorithmsTypes).
        /// </param>
        public static int connectedComponentsWithAlgorithm(Mat image, Mat labels, int connectivity, int ltype, int ccltype)
        {
            image?.ThrowIfDisposed();
            labels?.ThrowIfDisposed();

            return imgproc_Imgproc_connectedComponentsWithAlgorithm_10(image._nativeObj, labels._nativeObj, connectivity, ltype, ccltype);

        }

        //
        // C++:  int cv::connectedComponents(Mat image, Mat& labels, int connectivity = 8, int ltype = CV_32S)
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="image">
        /// the 8-bit single-channel image to be labeled
        /// </param>
        /// <param name="labels">
        /// destination labeled image
        /// </param>
        /// <param name="connectivity">
        /// 8 or 4 for 8-way or 4-way connectivity respectively
        /// </param>
        /// <param name="ltype">
        /// output image label type. Currently CV_32S and CV_16U are supported.
        /// </param>
        public static int connectedComponents(Mat image, Mat labels, int connectivity, int ltype)
        {
            image?.ThrowIfDisposed();
            labels?.ThrowIfDisposed();

            return imgproc_Imgproc_connectedComponents_10(image._nativeObj, labels._nativeObj, connectivity, ltype);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="image">
        /// the 8-bit single-channel image to be labeled
        /// </param>
        /// <param name="labels">
        /// destination labeled image
        /// </param>
        /// <param name="connectivity">
        /// 8 or 4 for 8-way or 4-way connectivity respectively
        /// </param>
        /// <param name="ltype">
        /// output image label type. Currently CV_32S and CV_16U are supported.
        /// </param>
        public static int connectedComponents(Mat image, Mat labels, int connectivity)
        {
            image?.ThrowIfDisposed();
            labels?.ThrowIfDisposed();

            return imgproc_Imgproc_connectedComponents_11(image._nativeObj, labels._nativeObj, connectivity);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="image">
        /// the 8-bit single-channel image to be labeled
        /// </param>
        /// <param name="labels">
        /// destination labeled image
        /// </param>
        /// <param name="connectivity">
        /// 8 or 4 for 8-way or 4-way connectivity respectively
        /// </param>
        /// <param name="ltype">
        /// output image label type. Currently CV_32S and CV_16U are supported.
        /// </param>
        public static int connectedComponents(Mat image, Mat labels)
        {
            image?.ThrowIfDisposed();
            labels?.ThrowIfDisposed();

            return imgproc_Imgproc_connectedComponents_12(image._nativeObj, labels._nativeObj);

        }

        //
        // C++:  int cv::connectedComponentsWithStats(Mat image, Mat& labels, Mat& stats, Mat& centroids, int connectivity, int ltype, int ccltype)
        //

        /// <summary>
        ///  computes the connected components labeled image of boolean image and also produces a statistics output for each label
        /// </summary>
        /// <remarks>
        ///  image with 4 or 8 way connectivity - returns N, the total number of labels [0, N-1] where 0
        ///  represents the background label. ltype specifies the output label image type, an important
        ///  consideration based on the total number of labels or alternatively the total number of pixels in
        ///  the source image. ccltype specifies the connected components labeling algorithm to use, currently
        ///  Bolelli (Spaghetti) @cite Bolelli2019, Grana (BBDT) @cite Grana2010 and Wu's (SAUF) @cite Wu2009 algorithms
        ///  are supported, see the #ConnectedComponentsAlgorithmsTypes for details. Note that SAUF algorithm forces
        ///  a row major ordering of labels while Spaghetti and BBDT do not.
        ///  This function uses parallel version of the algorithms (statistics included) if at least one allowed
        ///  parallel framework is enabled and if the rows of the image are at least twice the number returned by #getNumberOfCPUs.
        /// </remarks>
        /// <param name="image">
        /// the 8-bit single-channel image to be labeled
        /// </param>
        /// <param name="labels">
        /// destination labeled image
        /// </param>
        /// <param name="stats">
        /// statistics output for each label, including the background label.
        ///  Statistics are accessed via stats(label, COLUMN) where COLUMN is one of
        ///  #ConnectedComponentsTypes, selecting the statistic. The data type is CV_32S.
        /// </param>
        /// <param name="centroids">
        /// centroid output for each label, including the background label. Centroids are
        ///  accessed via centroids(label, 0) for x and centroids(label, 1) for y. The data type CV_64F.
        /// </param>
        /// <param name="connectivity">
        /// 8 or 4 for 8-way or 4-way connectivity respectively
        /// </param>
        /// <param name="ltype">
        /// output image label type. Currently CV_32S and CV_16U are supported.
        /// </param>
        /// <param name="ccltype">
        /// connected components algorithm type (see #ConnectedComponentsAlgorithmsTypes).
        /// </param>
        public static int connectedComponentsWithStatsWithAlgorithm(Mat image, Mat labels, Mat stats, Mat centroids, int connectivity, int ltype, int ccltype)
        {
            image?.ThrowIfDisposed();
            labels?.ThrowIfDisposed();
            stats?.ThrowIfDisposed();
            centroids?.ThrowIfDisposed();

            return imgproc_Imgproc_connectedComponentsWithStatsWithAlgorithm_10(image._nativeObj, labels._nativeObj, stats._nativeObj, centroids._nativeObj, connectivity, ltype, ccltype);

        }

        //
        // C++:  int cv::connectedComponentsWithStats(Mat image, Mat& labels, Mat& stats, Mat& centroids, int connectivity = 8, int ltype = CV_32S)
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="image">
        /// the 8-bit single-channel image to be labeled
        /// </param>
        /// <param name="labels">
        /// destination labeled image
        /// </param>
        /// <param name="stats">
        /// statistics output for each label, including the background label.
        ///  Statistics are accessed via stats(label, COLUMN) where COLUMN is one of
        ///  #ConnectedComponentsTypes, selecting the statistic. The data type is CV_32S.
        /// </param>
        /// <param name="centroids">
        /// centroid output for each label, including the background label. Centroids are
        ///  accessed via centroids(label, 0) for x and centroids(label, 1) for y. The data type CV_64F.
        /// </param>
        /// <param name="connectivity">
        /// 8 or 4 for 8-way or 4-way connectivity respectively
        /// </param>
        /// <param name="ltype">
        /// output image label type. Currently CV_32S and CV_16U are supported.
        /// </param>
        public static int connectedComponentsWithStats(Mat image, Mat labels, Mat stats, Mat centroids, int connectivity, int ltype)
        {
            image?.ThrowIfDisposed();
            labels?.ThrowIfDisposed();
            stats?.ThrowIfDisposed();
            centroids?.ThrowIfDisposed();

            return imgproc_Imgproc_connectedComponentsWithStats_10(image._nativeObj, labels._nativeObj, stats._nativeObj, centroids._nativeObj, connectivity, ltype);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="image">
        /// the 8-bit single-channel image to be labeled
        /// </param>
        /// <param name="labels">
        /// destination labeled image
        /// </param>
        /// <param name="stats">
        /// statistics output for each label, including the background label.
        ///  Statistics are accessed via stats(label, COLUMN) where COLUMN is one of
        ///  #ConnectedComponentsTypes, selecting the statistic. The data type is CV_32S.
        /// </param>
        /// <param name="centroids">
        /// centroid output for each label, including the background label. Centroids are
        ///  accessed via centroids(label, 0) for x and centroids(label, 1) for y. The data type CV_64F.
        /// </param>
        /// <param name="connectivity">
        /// 8 or 4 for 8-way or 4-way connectivity respectively
        /// </param>
        /// <param name="ltype">
        /// output image label type. Currently CV_32S and CV_16U are supported.
        /// </param>
        public static int connectedComponentsWithStats(Mat image, Mat labels, Mat stats, Mat centroids, int connectivity)
        {
            image?.ThrowIfDisposed();
            labels?.ThrowIfDisposed();
            stats?.ThrowIfDisposed();
            centroids?.ThrowIfDisposed();

            return imgproc_Imgproc_connectedComponentsWithStats_11(image._nativeObj, labels._nativeObj, stats._nativeObj, centroids._nativeObj, connectivity);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="image">
        /// the 8-bit single-channel image to be labeled
        /// </param>
        /// <param name="labels">
        /// destination labeled image
        /// </param>
        /// <param name="stats">
        /// statistics output for each label, including the background label.
        ///  Statistics are accessed via stats(label, COLUMN) where COLUMN is one of
        ///  #ConnectedComponentsTypes, selecting the statistic. The data type is CV_32S.
        /// </param>
        /// <param name="centroids">
        /// centroid output for each label, including the background label. Centroids are
        ///  accessed via centroids(label, 0) for x and centroids(label, 1) for y. The data type CV_64F.
        /// </param>
        /// <param name="connectivity">
        /// 8 or 4 for 8-way or 4-way connectivity respectively
        /// </param>
        /// <param name="ltype">
        /// output image label type. Currently CV_32S and CV_16U are supported.
        /// </param>
        public static int connectedComponentsWithStats(Mat image, Mat labels, Mat stats, Mat centroids)
        {
            image?.ThrowIfDisposed();
            labels?.ThrowIfDisposed();
            stats?.ThrowIfDisposed();
            centroids?.ThrowIfDisposed();

            return imgproc_Imgproc_connectedComponentsWithStats_12(image._nativeObj, labels._nativeObj, stats._nativeObj, centroids._nativeObj);

        }

        //
        // C++:  void cv::findContours(Mat image, vector_vector_Point& contours, Mat& hierarchy, int mode, int method, Point offset = Point())
        //

        /// <summary>
        ///  Finds contours in a binary image.
        /// </summary>
        /// <remarks>
        ///  The function retrieves contours from the binary image. The contours
        ///  are a useful tool for shape analysis and object detection and recognition. See squares.cpp in the
        ///  OpenCV sample directory.
        ///  
        ///  @note Since OpenCV 4.14, when mode is #RETR_LIST and no hierarchy is requested, this function
        ///  automatically uses the TRUCO parallel algorithm @cite TRUCO2026, a scalable lock-free method for
        ///  contour extraction. In all other cases, the sequential @cite Suzuki85 algorithm is used.
        ///  
        ///  @note Since opencv 3.2 source image is not modified by this function.
        /// </remarks>
        /// <param name="image">
        /// Source, an 8-bit single-channel image. Non-zero pixels are treated as 1's. Zero
        ///  pixels remain 0's, so the image is treated as binary . You can use #compare, #inRange, #threshold ,
        ///  #adaptiveThreshold, #Canny, and others to create a binary image out of a grayscale or color one.
        ///  If mode equals to #RETR_CCOMP or #RETR_FLOODFILL, the input can also be a 32-bit integer image of labels (CV_32SC1).
        /// </param>
        /// <param name="contours">
        /// Detected contours. Each contour is stored as a vector of points (e.g.
        ///  std::vector&lt;std::vector&lt;cv::Point&gt; &gt;).
        /// </param>
        /// <param name="hierarchy">
        /// Optional output vector (e.g. std::vector&lt;cv::Vec4i&gt;), containing information about the image topology. It has
        ///  as many elements as the number of contours. For each i-th contour contours[i], the elements
        ///  hierarchy[i][0] , hierarchy[i][1] , hierarchy[i][2] , and hierarchy[i][3] are set to 0-based indices
        ///  in contours of the next and previous contours at the same hierarchical level, the first child
        ///  contour and the parent contour, respectively. If for the contour i there are no next, previous,
        ///  parent, or nested contours, the corresponding elements of hierarchy[i] will be negative.
        ///  @note In Python, hierarchy is nested inside a top level array. Use hierarchy[0][i] to access hierarchical elements of i-th contour.
        /// </param>
        /// <param name="mode">
        /// Contour retrieval mode, see #RetrievalModes
        /// </param>
        /// <param name="method">
        /// Contour approximation method, see #ContourApproximationModes
        /// </param>
        /// <param name="offset">
        /// Optional offset by which every contour point is shifted. This is useful if the
        ///  contours are extracted from the image ROI and then they should be analyzed in the whole image
        ///  context.
        /// </param>
        public static void findContours(Mat image, List<MatOfPoint> contours, Mat hierarchy, int mode, int method, Point offset)
        {
            image?.ThrowIfDisposed();
            hierarchy?.ThrowIfDisposed();
            using Mat contours_mat = new Mat();
            imgproc_Imgproc_findContours_10(image._nativeObj, contours_mat._nativeObj, hierarchy._nativeObj, mode, method, offset.x, offset.y);
            Converters.Mat_to_vector_vector_Point(contours_mat, contours);

        }

        /// <summary>
        ///  Finds contours in a binary image.
        /// </summary>
        /// <remarks>
        ///  The function retrieves contours from the binary image. The contours
        ///  are a useful tool for shape analysis and object detection and recognition. See squares.cpp in the
        ///  OpenCV sample directory.
        ///  
        ///  @note Since OpenCV 4.14, when mode is #RETR_LIST and no hierarchy is requested, this function
        ///  automatically uses the TRUCO parallel algorithm @cite TRUCO2026, a scalable lock-free method for
        ///  contour extraction. In all other cases, the sequential @cite Suzuki85 algorithm is used.
        ///  
        ///  @note Since opencv 3.2 source image is not modified by this function.
        /// </remarks>
        /// <param name="image">
        /// Source, an 8-bit single-channel image. Non-zero pixels are treated as 1's. Zero
        ///  pixels remain 0's, so the image is treated as binary . You can use #compare, #inRange, #threshold ,
        ///  #adaptiveThreshold, #Canny, and others to create a binary image out of a grayscale or color one.
        ///  If mode equals to #RETR_CCOMP or #RETR_FLOODFILL, the input can also be a 32-bit integer image of labels (CV_32SC1).
        /// </param>
        /// <param name="contours">
        /// Detected contours. Each contour is stored as a vector of points (e.g.
        ///  std::vector&lt;std::vector&lt;cv::Point&gt; &gt;).
        /// </param>
        /// <param name="hierarchy">
        /// Optional output vector (e.g. std::vector&lt;cv::Vec4i&gt;), containing information about the image topology. It has
        ///  as many elements as the number of contours. For each i-th contour contours[i], the elements
        ///  hierarchy[i][0] , hierarchy[i][1] , hierarchy[i][2] , and hierarchy[i][3] are set to 0-based indices
        ///  in contours of the next and previous contours at the same hierarchical level, the first child
        ///  contour and the parent contour, respectively. If for the contour i there are no next, previous,
        ///  parent, or nested contours, the corresponding elements of hierarchy[i] will be negative.
        ///  @note In Python, hierarchy is nested inside a top level array. Use hierarchy[0][i] to access hierarchical elements of i-th contour.
        /// </param>
        /// <param name="mode">
        /// Contour retrieval mode, see #RetrievalModes
        /// </param>
        /// <param name="method">
        /// Contour approximation method, see #ContourApproximationModes
        /// </param>
        /// <param name="offset">
        /// Optional offset by which every contour point is shifted. This is useful if the
        ///  contours are extracted from the image ROI and then they should be analyzed in the whole image
        ///  context.
        /// </param>
        public static void findContours(Mat image, List<MatOfPoint> contours, Mat hierarchy, int mode, int method)
        {
            image?.ThrowIfDisposed();
            hierarchy?.ThrowIfDisposed();
            using Mat contours_mat = new Mat();
            imgproc_Imgproc_findContours_11(image._nativeObj, contours_mat._nativeObj, hierarchy._nativeObj, mode, method);
            Converters.Mat_to_vector_vector_Point(contours_mat, contours);

        }

        //
        // C++:  void cv::findContoursLinkRuns(Mat image, vector_Mat& contours, Mat& hierarchy)
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static void findContoursLinkRuns(Mat image, List<Mat> contours, Mat hierarchy)
        {
            image?.ThrowIfDisposed();
            hierarchy?.ThrowIfDisposed();
            using Mat contours_mat = new Mat();
            imgproc_Imgproc_findContoursLinkRuns_10(image._nativeObj, contours_mat._nativeObj, hierarchy._nativeObj);
            Converters.Mat_to_vector_Mat(contours_mat, contours);

        }

        //
        // C++:  void cv::findContoursLinkRuns(Mat image, vector_Mat& contours)
        //

        public static void findContoursLinkRuns(Mat image, List<Mat> contours)
        {
            image?.ThrowIfDisposed();
            using Mat contours_mat = new Mat();
            imgproc_Imgproc_findContoursLinkRuns_11(image._nativeObj, contours_mat._nativeObj);
            Converters.Mat_to_vector_Mat(contours_mat, contours);

        }

        //
        // C++:  Ptr_GeneralizedHoughBallard cv::createGeneralizedHoughBallard()
        //

        /// <summary>
        ///  Creates a smart pointer to a cv::GeneralizedHoughBallard class and initializes it.
        /// </summary>
        public static GeneralizedHoughBallard createGeneralizedHoughBallard()
        {

            return GeneralizedHoughBallard.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(imgproc_Imgproc_createGeneralizedHoughBallard_10()));

        }

        //
        // C++:  Ptr_GeneralizedHoughGuil cv::createGeneralizedHoughGuil()
        //

        /// <summary>
        ///  Creates a smart pointer to a cv::GeneralizedHoughGuil class and initializes it.
        /// </summary>
        public static GeneralizedHoughGuil createGeneralizedHoughGuil()
        {

            return GeneralizedHoughGuil.__fromPtr__(DisposableObject.ThrowIfNullIntPtr(imgproc_Imgproc_createGeneralizedHoughGuil_10()));

        }

        //
        // C++:  void cv::applyColorMap(Mat src, Mat& dst, int colormap)
        //

        /// <summary>
        ///  Applies a GNU Octave/MATLAB equivalent colormap on a given image.
        /// </summary>
        /// <param name="src">
        /// The source image, grayscale or colored of type CV_8UC1 or CV_8UC3. If CV_8UC3, then the CV_8UC1 image is generated internally using cv::COLOR_BGR2GRAY.
        /// </param>
        /// <param name="dst">
        /// The result is the colormapped source image. Note: Mat::create is called on dst.
        /// </param>
        /// <param name="colormap">
        /// The colormap to apply, see #ColormapTypes
        /// </param>
        public static void applyColorMap(Mat src, Mat dst, int colormap)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();

            imgproc_Imgproc_applyColorMap_10(src._nativeObj, dst._nativeObj, colormap);

        }

        //
        // C++:  void cv::applyColorMap(Mat src, Mat& dst, Mat userColor)
        //

        /// <summary>
        ///  Applies a user colormap on a given image.
        /// </summary>
        /// <param name="src">
        /// The source image, grayscale or colored of type CV_8UC1 or CV_8UC3. If CV_8UC3, then the CV_8UC1 image is generated internally using cv::COLOR_BGR2GRAY.
        /// </param>
        /// <param name="dst">
        /// The result is the colormapped source image of the same number of channels as userColor. Note: Mat::create is called on dst.
        /// </param>
        /// <param name="userColor">
        /// The colormap to apply of type CV_8UC1 or CV_8UC3 and size 256
        /// </param>
        public static void applyColorMap(Mat src, Mat dst, Mat userColor)
        {
            src?.ThrowIfDisposed();
            dst?.ThrowIfDisposed();
            userColor?.ThrowIfDisposed();

            imgproc_Imgproc_applyColorMap_11(src._nativeObj, dst._nativeObj, userColor._nativeObj);

        }

        //
        // C++:  void cv::line(Mat& img, Point pt1, Point pt2, Scalar color, int thickness = 1, int lineType = LINE_8, int shift = 0)
        //

        /// <summary>
        ///  Draws a line segment connecting two points.
        /// </summary>
        /// <remarks>
        ///  The function line draws the line segment between pt1 and pt2 points in the image. The line is
        ///  clipped by the image boundaries. For non-antialiased lines with integer coordinates, the 8-connected
        ///  or 4-connected Bresenham algorithm is used. Thick lines are drawn with rounding endings. Antialiased
        ///  lines are drawn using Gaussian filtering.
        /// </remarks>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="pt1">
        /// First point of the line segment.
        /// </param>
        /// <param name="pt2">
        /// Second point of the line segment.
        /// </param>
        /// <param name="color">
        /// Line color.
        /// </param>
        /// <param name="thickness">
        /// Line thickness.
        /// </param>
        /// <param name="lineType">
        /// Type of the line. See #LineTypes.
        /// </param>
        /// <param name="shift">
        /// Number of fractional bits in the point coordinates.
        /// </param>
        public static void line(Mat img, Point pt1, Point pt2, Scalar color, int thickness, int lineType, int shift)
        {
            img?.ThrowIfDisposed();

            imgproc_Imgproc_line_10(img._nativeObj, pt1.x, pt1.y, pt2.x, pt2.y, color.val[0], color.val[1], color.val[2], color.val[3], thickness, lineType, shift);

        }

        /// <summary>
        ///  Draws a line segment connecting two points.
        /// </summary>
        /// <remarks>
        ///  The function line draws the line segment between pt1 and pt2 points in the image. The line is
        ///  clipped by the image boundaries. For non-antialiased lines with integer coordinates, the 8-connected
        ///  or 4-connected Bresenham algorithm is used. Thick lines are drawn with rounding endings. Antialiased
        ///  lines are drawn using Gaussian filtering.
        /// </remarks>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="pt1">
        /// First point of the line segment.
        /// </param>
        /// <param name="pt2">
        /// Second point of the line segment.
        /// </param>
        /// <param name="color">
        /// Line color.
        /// </param>
        /// <param name="thickness">
        /// Line thickness.
        /// </param>
        /// <param name="lineType">
        /// Type of the line. See #LineTypes.
        /// </param>
        /// <param name="shift">
        /// Number of fractional bits in the point coordinates.
        /// </param>
        public static void line(Mat img, Point pt1, Point pt2, Scalar color, int thickness, int lineType)
        {
            img?.ThrowIfDisposed();

            imgproc_Imgproc_line_11(img._nativeObj, pt1.x, pt1.y, pt2.x, pt2.y, color.val[0], color.val[1], color.val[2], color.val[3], thickness, lineType);

        }

        /// <summary>
        ///  Draws a line segment connecting two points.
        /// </summary>
        /// <remarks>
        ///  The function line draws the line segment between pt1 and pt2 points in the image. The line is
        ///  clipped by the image boundaries. For non-antialiased lines with integer coordinates, the 8-connected
        ///  or 4-connected Bresenham algorithm is used. Thick lines are drawn with rounding endings. Antialiased
        ///  lines are drawn using Gaussian filtering.
        /// </remarks>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="pt1">
        /// First point of the line segment.
        /// </param>
        /// <param name="pt2">
        /// Second point of the line segment.
        /// </param>
        /// <param name="color">
        /// Line color.
        /// </param>
        /// <param name="thickness">
        /// Line thickness.
        /// </param>
        /// <param name="lineType">
        /// Type of the line. See #LineTypes.
        /// </param>
        /// <param name="shift">
        /// Number of fractional bits in the point coordinates.
        /// </param>
        public static void line(Mat img, Point pt1, Point pt2, Scalar color, int thickness)
        {
            img?.ThrowIfDisposed();

            imgproc_Imgproc_line_12(img._nativeObj, pt1.x, pt1.y, pt2.x, pt2.y, color.val[0], color.val[1], color.val[2], color.val[3], thickness);

        }

        /// <summary>
        ///  Draws a line segment connecting two points.
        /// </summary>
        /// <remarks>
        ///  The function line draws the line segment between pt1 and pt2 points in the image. The line is
        ///  clipped by the image boundaries. For non-antialiased lines with integer coordinates, the 8-connected
        ///  or 4-connected Bresenham algorithm is used. Thick lines are drawn with rounding endings. Antialiased
        ///  lines are drawn using Gaussian filtering.
        /// </remarks>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="pt1">
        /// First point of the line segment.
        /// </param>
        /// <param name="pt2">
        /// Second point of the line segment.
        /// </param>
        /// <param name="color">
        /// Line color.
        /// </param>
        /// <param name="thickness">
        /// Line thickness.
        /// </param>
        /// <param name="lineType">
        /// Type of the line. See #LineTypes.
        /// </param>
        /// <param name="shift">
        /// Number of fractional bits in the point coordinates.
        /// </param>
        public static void line(Mat img, Point pt1, Point pt2, Scalar color)
        {
            img?.ThrowIfDisposed();

            imgproc_Imgproc_line_13(img._nativeObj, pt1.x, pt1.y, pt2.x, pt2.y, color.val[0], color.val[1], color.val[2], color.val[3]);

        }

        //
        // C++:  void cv::arrowedLine(Mat& img, Point pt1, Point pt2, Scalar color, int thickness = 1, int line_type = 8, int shift = 0, double tipLength = 0.1)
        //

        /// <summary>
        ///  Draws an arrow segment pointing from the first point to the second one.
        /// </summary>
        /// <remarks>
        ///  The function cv::arrowedLine draws an arrow between pt1 and pt2 points in the image. See also #line.
        /// </remarks>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="pt1">
        /// The point the arrow starts from.
        /// </param>
        /// <param name="pt2">
        /// The point the arrow points to.
        /// </param>
        /// <param name="color">
        /// Line color.
        /// </param>
        /// <param name="thickness">
        /// Line thickness.
        /// </param>
        /// <param name="line_type">
        /// Type of the line. See #LineTypes
        /// </param>
        /// <param name="shift">
        /// Number of fractional bits in the point coordinates.
        /// </param>
        /// <param name="tipLength">
        /// The length of the arrow tip in relation to the arrow length
        /// </param>
        public static void arrowedLine(Mat img, Point pt1, Point pt2, Scalar color, int thickness, int line_type, int shift, double tipLength)
        {
            img?.ThrowIfDisposed();

            imgproc_Imgproc_arrowedLine_10(img._nativeObj, pt1.x, pt1.y, pt2.x, pt2.y, color.val[0], color.val[1], color.val[2], color.val[3], thickness, line_type, shift, tipLength);

        }

        /// <summary>
        ///  Draws an arrow segment pointing from the first point to the second one.
        /// </summary>
        /// <remarks>
        ///  The function cv::arrowedLine draws an arrow between pt1 and pt2 points in the image. See also #line.
        /// </remarks>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="pt1">
        /// The point the arrow starts from.
        /// </param>
        /// <param name="pt2">
        /// The point the arrow points to.
        /// </param>
        /// <param name="color">
        /// Line color.
        /// </param>
        /// <param name="thickness">
        /// Line thickness.
        /// </param>
        /// <param name="line_type">
        /// Type of the line. See #LineTypes
        /// </param>
        /// <param name="shift">
        /// Number of fractional bits in the point coordinates.
        /// </param>
        /// <param name="tipLength">
        /// The length of the arrow tip in relation to the arrow length
        /// </param>
        public static void arrowedLine(Mat img, Point pt1, Point pt2, Scalar color, int thickness, int line_type, int shift)
        {
            img?.ThrowIfDisposed();

            imgproc_Imgproc_arrowedLine_11(img._nativeObj, pt1.x, pt1.y, pt2.x, pt2.y, color.val[0], color.val[1], color.val[2], color.val[3], thickness, line_type, shift);

        }

        /// <summary>
        ///  Draws an arrow segment pointing from the first point to the second one.
        /// </summary>
        /// <remarks>
        ///  The function cv::arrowedLine draws an arrow between pt1 and pt2 points in the image. See also #line.
        /// </remarks>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="pt1">
        /// The point the arrow starts from.
        /// </param>
        /// <param name="pt2">
        /// The point the arrow points to.
        /// </param>
        /// <param name="color">
        /// Line color.
        /// </param>
        /// <param name="thickness">
        /// Line thickness.
        /// </param>
        /// <param name="line_type">
        /// Type of the line. See #LineTypes
        /// </param>
        /// <param name="shift">
        /// Number of fractional bits in the point coordinates.
        /// </param>
        /// <param name="tipLength">
        /// The length of the arrow tip in relation to the arrow length
        /// </param>
        public static void arrowedLine(Mat img, Point pt1, Point pt2, Scalar color, int thickness, int line_type)
        {
            img?.ThrowIfDisposed();

            imgproc_Imgproc_arrowedLine_12(img._nativeObj, pt1.x, pt1.y, pt2.x, pt2.y, color.val[0], color.val[1], color.val[2], color.val[3], thickness, line_type);

        }

        /// <summary>
        ///  Draws an arrow segment pointing from the first point to the second one.
        /// </summary>
        /// <remarks>
        ///  The function cv::arrowedLine draws an arrow between pt1 and pt2 points in the image. See also #line.
        /// </remarks>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="pt1">
        /// The point the arrow starts from.
        /// </param>
        /// <param name="pt2">
        /// The point the arrow points to.
        /// </param>
        /// <param name="color">
        /// Line color.
        /// </param>
        /// <param name="thickness">
        /// Line thickness.
        /// </param>
        /// <param name="line_type">
        /// Type of the line. See #LineTypes
        /// </param>
        /// <param name="shift">
        /// Number of fractional bits in the point coordinates.
        /// </param>
        /// <param name="tipLength">
        /// The length of the arrow tip in relation to the arrow length
        /// </param>
        public static void arrowedLine(Mat img, Point pt1, Point pt2, Scalar color, int thickness)
        {
            img?.ThrowIfDisposed();

            imgproc_Imgproc_arrowedLine_13(img._nativeObj, pt1.x, pt1.y, pt2.x, pt2.y, color.val[0], color.val[1], color.val[2], color.val[3], thickness);

        }

        /// <summary>
        ///  Draws an arrow segment pointing from the first point to the second one.
        /// </summary>
        /// <remarks>
        ///  The function cv::arrowedLine draws an arrow between pt1 and pt2 points in the image. See also #line.
        /// </remarks>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="pt1">
        /// The point the arrow starts from.
        /// </param>
        /// <param name="pt2">
        /// The point the arrow points to.
        /// </param>
        /// <param name="color">
        /// Line color.
        /// </param>
        /// <param name="thickness">
        /// Line thickness.
        /// </param>
        /// <param name="line_type">
        /// Type of the line. See #LineTypes
        /// </param>
        /// <param name="shift">
        /// Number of fractional bits in the point coordinates.
        /// </param>
        /// <param name="tipLength">
        /// The length of the arrow tip in relation to the arrow length
        /// </param>
        public static void arrowedLine(Mat img, Point pt1, Point pt2, Scalar color)
        {
            img?.ThrowIfDisposed();

            imgproc_Imgproc_arrowedLine_14(img._nativeObj, pt1.x, pt1.y, pt2.x, pt2.y, color.val[0], color.val[1], color.val[2], color.val[3]);

        }

        //
        // C++:  void cv::drawFrameAxes(Mat& image, Mat cameraMatrix, Mat distCoeffs, Mat rvec, Mat tvec, float length, int thickness = 3)
        //

        /// <summary>
        ///  Draw axes of the world/object coordinate system from pose estimation. @sa solvePnP
        /// </summary>
        /// <param name="image">
        /// Input/output image. It must have 1 or 3 channels. The number of channels is not altered.
        /// </param>
        /// <param name="cameraMatrix">
        /// Input 3x3 floating-point matrix of camera intrinsic parameters.
        ///     \f$\cameramatrix{A}\f$
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients
        ///     \f$\distcoeffs\f$. If the vector is empty, the zero distortion coefficients are assumed.
        /// </param>
        /// <param name="rvec">
        /// Rotation vector (see @ref Rodrigues ) that, together with tvec, brings points from
        ///     the model coordinate system to the camera coordinate system.
        /// </param>
        /// <param name="tvec">
        /// Translation vector.
        /// </param>
        /// <param name="length">
        /// Length of the painted axes in the same unit than tvec (usually in meters).
        /// </param>
        /// <param name="thickness">
        /// Line thickness of the painted axes.
        /// </param>
        /// <remarks>
        ///     This function draws the axes of the world/object coordinate system w.r.t. to the camera frame.
        ///     OX is drawn in red, OY in green and OZ in blue.
        /// </remarks>
        public static void drawFrameAxes(Mat image, Mat cameraMatrix, Mat distCoeffs, Mat rvec, Mat tvec, float length, int thickness)
        {
            image?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();

            imgproc_Imgproc_drawFrameAxes_10(image._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvec._nativeObj, tvec._nativeObj, length, thickness);

        }

        /// <summary>
        ///  Draw axes of the world/object coordinate system from pose estimation. @sa solvePnP
        /// </summary>
        /// <param name="image">
        /// Input/output image. It must have 1 or 3 channels. The number of channels is not altered.
        /// </param>
        /// <param name="cameraMatrix">
        /// Input 3x3 floating-point matrix of camera intrinsic parameters.
        ///     \f$\cameramatrix{A}\f$
        /// </param>
        /// <param name="distCoeffs">
        /// Input vector of distortion coefficients
        ///     \f$\distcoeffs\f$. If the vector is empty, the zero distortion coefficients are assumed.
        /// </param>
        /// <param name="rvec">
        /// Rotation vector (see @ref Rodrigues ) that, together with tvec, brings points from
        ///     the model coordinate system to the camera coordinate system.
        /// </param>
        /// <param name="tvec">
        /// Translation vector.
        /// </param>
        /// <param name="length">
        /// Length of the painted axes in the same unit than tvec (usually in meters).
        /// </param>
        /// <param name="thickness">
        /// Line thickness of the painted axes.
        /// </param>
        /// <remarks>
        ///     This function draws the axes of the world/object coordinate system w.r.t. to the camera frame.
        ///     OX is drawn in red, OY in green and OZ in blue.
        /// </remarks>
        public static void drawFrameAxes(Mat image, Mat cameraMatrix, Mat distCoeffs, Mat rvec, Mat tvec, float length)
        {
            image?.ThrowIfDisposed();
            cameraMatrix?.ThrowIfDisposed();
            distCoeffs?.ThrowIfDisposed();
            rvec?.ThrowIfDisposed();
            tvec?.ThrowIfDisposed();

            imgproc_Imgproc_drawFrameAxes_11(image._nativeObj, cameraMatrix._nativeObj, distCoeffs._nativeObj, rvec._nativeObj, tvec._nativeObj, length);

        }

        //
        // C++:  void cv::rectangle(Mat& img, Point pt1, Point pt2, Scalar color, int thickness = 1, int lineType = LINE_8, int shift = 0)
        //

        /// <summary>
        ///  Draws a simple, thick, or filled up-right rectangle.
        /// </summary>
        /// <remarks>
        ///  The function cv::rectangle draws a rectangle outline or a filled rectangle whose two opposite corners
        ///  are pt1 and pt2.
        /// </remarks>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="pt1">
        /// Vertex of the rectangle.
        /// </param>
        /// <param name="pt2">
        /// Vertex of the rectangle opposite to pt1 .
        /// </param>
        /// <param name="color">
        /// Rectangle color or brightness (grayscale image).
        /// </param>
        /// <param name="thickness">
        /// Thickness of lines that make up the rectangle. Negative values, like #FILLED,
        ///  mean that the function has to draw a filled rectangle.
        /// </param>
        /// <param name="lineType">
        /// Type of the line. See #LineTypes
        /// </param>
        /// <param name="shift">
        /// Number of fractional bits in the point coordinates.
        /// </param>
        public static void rectangle(Mat img, Point pt1, Point pt2, Scalar color, int thickness, int lineType, int shift)
        {
            img?.ThrowIfDisposed();

            imgproc_Imgproc_rectangle_10(img._nativeObj, pt1.x, pt1.y, pt2.x, pt2.y, color.val[0], color.val[1], color.val[2], color.val[3], thickness, lineType, shift);

        }

        /// <summary>
        ///  Draws a simple, thick, or filled up-right rectangle.
        /// </summary>
        /// <remarks>
        ///  The function cv::rectangle draws a rectangle outline or a filled rectangle whose two opposite corners
        ///  are pt1 and pt2.
        /// </remarks>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="pt1">
        /// Vertex of the rectangle.
        /// </param>
        /// <param name="pt2">
        /// Vertex of the rectangle opposite to pt1 .
        /// </param>
        /// <param name="color">
        /// Rectangle color or brightness (grayscale image).
        /// </param>
        /// <param name="thickness">
        /// Thickness of lines that make up the rectangle. Negative values, like #FILLED,
        ///  mean that the function has to draw a filled rectangle.
        /// </param>
        /// <param name="lineType">
        /// Type of the line. See #LineTypes
        /// </param>
        /// <param name="shift">
        /// Number of fractional bits in the point coordinates.
        /// </param>
        public static void rectangle(Mat img, Point pt1, Point pt2, Scalar color, int thickness, int lineType)
        {
            img?.ThrowIfDisposed();

            imgproc_Imgproc_rectangle_11(img._nativeObj, pt1.x, pt1.y, pt2.x, pt2.y, color.val[0], color.val[1], color.val[2], color.val[3], thickness, lineType);

        }

        /// <summary>
        ///  Draws a simple, thick, or filled up-right rectangle.
        /// </summary>
        /// <remarks>
        ///  The function cv::rectangle draws a rectangle outline or a filled rectangle whose two opposite corners
        ///  are pt1 and pt2.
        /// </remarks>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="pt1">
        /// Vertex of the rectangle.
        /// </param>
        /// <param name="pt2">
        /// Vertex of the rectangle opposite to pt1 .
        /// </param>
        /// <param name="color">
        /// Rectangle color or brightness (grayscale image).
        /// </param>
        /// <param name="thickness">
        /// Thickness of lines that make up the rectangle. Negative values, like #FILLED,
        ///  mean that the function has to draw a filled rectangle.
        /// </param>
        /// <param name="lineType">
        /// Type of the line. See #LineTypes
        /// </param>
        /// <param name="shift">
        /// Number of fractional bits in the point coordinates.
        /// </param>
        public static void rectangle(Mat img, Point pt1, Point pt2, Scalar color, int thickness)
        {
            img?.ThrowIfDisposed();

            imgproc_Imgproc_rectangle_12(img._nativeObj, pt1.x, pt1.y, pt2.x, pt2.y, color.val[0], color.val[1], color.val[2], color.val[3], thickness);

        }

        /// <summary>
        ///  Draws a simple, thick, or filled up-right rectangle.
        /// </summary>
        /// <remarks>
        ///  The function cv::rectangle draws a rectangle outline or a filled rectangle whose two opposite corners
        ///  are pt1 and pt2.
        /// </remarks>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="pt1">
        /// Vertex of the rectangle.
        /// </param>
        /// <param name="pt2">
        /// Vertex of the rectangle opposite to pt1 .
        /// </param>
        /// <param name="color">
        /// Rectangle color or brightness (grayscale image).
        /// </param>
        /// <param name="thickness">
        /// Thickness of lines that make up the rectangle. Negative values, like #FILLED,
        ///  mean that the function has to draw a filled rectangle.
        /// </param>
        /// <param name="lineType">
        /// Type of the line. See #LineTypes
        /// </param>
        /// <param name="shift">
        /// Number of fractional bits in the point coordinates.
        /// </param>
        public static void rectangle(Mat img, Point pt1, Point pt2, Scalar color)
        {
            img?.ThrowIfDisposed();

            imgproc_Imgproc_rectangle_13(img._nativeObj, pt1.x, pt1.y, pt2.x, pt2.y, color.val[0], color.val[1], color.val[2], color.val[3]);

        }

        //
        // C++:  void cv::rectangle(Mat& img, Rect rec, Scalar color, int thickness = 1, int lineType = LINE_8, int shift = 0)
        //

        /// <remarks>
        ///  @overload
        ///  
        ///  use `rec` parameter as alternative specification of the drawn rectangle: `r.tl() and
        ///  r.br()-Point(1,1)` are opposite corners
        /// </remarks>
        public static void rectangle(Mat img, Rect rec, Scalar color, int thickness, int lineType, int shift)
        {
            img?.ThrowIfDisposed();

            imgproc_Imgproc_rectangle_14(img._nativeObj, rec.x, rec.y, rec.width, rec.height, color.val[0], color.val[1], color.val[2], color.val[3], thickness, lineType, shift);

        }

        /// <remarks>
        ///  @overload
        ///  
        ///  use `rec` parameter as alternative specification of the drawn rectangle: `r.tl() and
        ///  r.br()-Point(1,1)` are opposite corners
        /// </remarks>
        public static void rectangle(Mat img, Rect rec, Scalar color, int thickness, int lineType)
        {
            img?.ThrowIfDisposed();

            imgproc_Imgproc_rectangle_15(img._nativeObj, rec.x, rec.y, rec.width, rec.height, color.val[0], color.val[1], color.val[2], color.val[3], thickness, lineType);

        }

        /// <remarks>
        ///  @overload
        ///  
        ///  use `rec` parameter as alternative specification of the drawn rectangle: `r.tl() and
        ///  r.br()-Point(1,1)` are opposite corners
        /// </remarks>
        public static void rectangle(Mat img, Rect rec, Scalar color, int thickness)
        {
            img?.ThrowIfDisposed();

            imgproc_Imgproc_rectangle_16(img._nativeObj, rec.x, rec.y, rec.width, rec.height, color.val[0], color.val[1], color.val[2], color.val[3], thickness);

        }

        /// <remarks>
        ///  @overload
        ///  
        ///  use `rec` parameter as alternative specification of the drawn rectangle: `r.tl() and
        ///  r.br()-Point(1,1)` are opposite corners
        /// </remarks>
        public static void rectangle(Mat img, Rect rec, Scalar color)
        {
            img?.ThrowIfDisposed();

            imgproc_Imgproc_rectangle_17(img._nativeObj, rec.x, rec.y, rec.width, rec.height, color.val[0], color.val[1], color.val[2], color.val[3]);

        }

        //
        // C++:  void cv::circle(Mat& img, Point center, int radius, Scalar color, int thickness = 1, int lineType = LINE_8, int shift = 0)
        //

        /// <summary>
        ///  Draws a circle.
        /// </summary>
        /// <remarks>
        ///  The function cv::circle draws a simple or filled circle with a given center and radius.
        /// </remarks>
        /// <param name="img">
        /// Image where the circle is drawn.
        /// </param>
        /// <param name="center">
        /// Center of the circle.
        /// </param>
        /// <param name="radius">
        /// Radius of the circle.
        /// </param>
        /// <param name="color">
        /// Circle color.
        /// </param>
        /// <param name="thickness">
        /// Thickness of the circle outline, if positive. Negative values, like #FILLED,
        ///  mean that a filled circle is to be drawn.
        /// </param>
        /// <param name="lineType">
        /// Type of the circle boundary. See #LineTypes
        /// </param>
        /// <param name="shift">
        /// Number of fractional bits in the coordinates of the center and in the radius value.
        /// </param>
        public static void circle(Mat img, Point center, int radius, Scalar color, int thickness, int lineType, int shift)
        {
            img?.ThrowIfDisposed();

            imgproc_Imgproc_circle_10(img._nativeObj, center.x, center.y, radius, color.val[0], color.val[1], color.val[2], color.val[3], thickness, lineType, shift);

        }

        /// <summary>
        ///  Draws a circle.
        /// </summary>
        /// <remarks>
        ///  The function cv::circle draws a simple or filled circle with a given center and radius.
        /// </remarks>
        /// <param name="img">
        /// Image where the circle is drawn.
        /// </param>
        /// <param name="center">
        /// Center of the circle.
        /// </param>
        /// <param name="radius">
        /// Radius of the circle.
        /// </param>
        /// <param name="color">
        /// Circle color.
        /// </param>
        /// <param name="thickness">
        /// Thickness of the circle outline, if positive. Negative values, like #FILLED,
        ///  mean that a filled circle is to be drawn.
        /// </param>
        /// <param name="lineType">
        /// Type of the circle boundary. See #LineTypes
        /// </param>
        /// <param name="shift">
        /// Number of fractional bits in the coordinates of the center and in the radius value.
        /// </param>
        public static void circle(Mat img, Point center, int radius, Scalar color, int thickness, int lineType)
        {
            img?.ThrowIfDisposed();

            imgproc_Imgproc_circle_11(img._nativeObj, center.x, center.y, radius, color.val[0], color.val[1], color.val[2], color.val[3], thickness, lineType);

        }

        /// <summary>
        ///  Draws a circle.
        /// </summary>
        /// <remarks>
        ///  The function cv::circle draws a simple or filled circle with a given center and radius.
        /// </remarks>
        /// <param name="img">
        /// Image where the circle is drawn.
        /// </param>
        /// <param name="center">
        /// Center of the circle.
        /// </param>
        /// <param name="radius">
        /// Radius of the circle.
        /// </param>
        /// <param name="color">
        /// Circle color.
        /// </param>
        /// <param name="thickness">
        /// Thickness of the circle outline, if positive. Negative values, like #FILLED,
        ///  mean that a filled circle is to be drawn.
        /// </param>
        /// <param name="lineType">
        /// Type of the circle boundary. See #LineTypes
        /// </param>
        /// <param name="shift">
        /// Number of fractional bits in the coordinates of the center and in the radius value.
        /// </param>
        public static void circle(Mat img, Point center, int radius, Scalar color, int thickness)
        {
            img?.ThrowIfDisposed();

            imgproc_Imgproc_circle_12(img._nativeObj, center.x, center.y, radius, color.val[0], color.val[1], color.val[2], color.val[3], thickness);

        }

        /// <summary>
        ///  Draws a circle.
        /// </summary>
        /// <remarks>
        ///  The function cv::circle draws a simple or filled circle with a given center and radius.
        /// </remarks>
        /// <param name="img">
        /// Image where the circle is drawn.
        /// </param>
        /// <param name="center">
        /// Center of the circle.
        /// </param>
        /// <param name="radius">
        /// Radius of the circle.
        /// </param>
        /// <param name="color">
        /// Circle color.
        /// </param>
        /// <param name="thickness">
        /// Thickness of the circle outline, if positive. Negative values, like #FILLED,
        ///  mean that a filled circle is to be drawn.
        /// </param>
        /// <param name="lineType">
        /// Type of the circle boundary. See #LineTypes
        /// </param>
        /// <param name="shift">
        /// Number of fractional bits in the coordinates of the center and in the radius value.
        /// </param>
        public static void circle(Mat img, Point center, int radius, Scalar color)
        {
            img?.ThrowIfDisposed();

            imgproc_Imgproc_circle_13(img._nativeObj, center.x, center.y, radius, color.val[0], color.val[1], color.val[2], color.val[3]);

        }

        //
        // C++:  void cv::ellipse(Mat& img, Point center, Size axes, double angle, double startAngle, double endAngle, Scalar color, int thickness = 1, int lineType = LINE_8, int shift = 0)
        //

        /// <summary>
        ///  Draws a simple or thick elliptic arc or fills an ellipse sector.
        /// </summary>
        /// <remarks>
        ///  The function cv::ellipse with more parameters draws an ellipse outline, a filled ellipse, an elliptic
        ///  arc, or a filled ellipse sector. The drawing code uses general parametric form.
        ///  A piecewise-linear curve is used to approximate the elliptic arc
        ///  boundary. If you need more control of the ellipse rendering, you can retrieve the curve using
        ///  #ellipse2Poly and then render it with #polylines or fill it with #fillPoly. If you use the first
        ///  variant of the function and want to draw the whole ellipse, not an arc, pass `startAngle=0` and
        ///  `endAngle=360`. If `startAngle` is greater than `endAngle`, they are swapped. The figure below explains
        ///  the meaning of the parameters to draw the blue arc.
        ///  
        ///  ![Parameters of Elliptic Arc](pics/ellipse.svg)
        /// </remarks>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="center">
        /// Center of the ellipse.
        /// </param>
        /// <param name="axes">
        /// Half of the size of the ellipse main axes.
        /// </param>
        /// <param name="angle">
        /// Ellipse rotation angle in degrees.
        /// </param>
        /// <param name="startAngle">
        /// Starting angle of the elliptic arc in degrees.
        /// </param>
        /// <param name="endAngle">
        /// Ending angle of the elliptic arc in degrees.
        /// </param>
        /// <param name="color">
        /// Ellipse color.
        /// </param>
        /// <param name="thickness">
        /// Thickness of the ellipse arc outline, if positive. Otherwise, this indicates that
        ///  a filled ellipse sector is to be drawn.
        /// </param>
        /// <param name="lineType">
        /// Type of the ellipse boundary. See #LineTypes
        /// </param>
        /// <param name="shift">
        /// Number of fractional bits in the coordinates of the center and values of axes.
        /// </param>
        public static void ellipse(Mat img, Point center, Size axes, double angle, double startAngle, double endAngle, Scalar color, int thickness, int lineType, int shift)
        {
            img?.ThrowIfDisposed();

            imgproc_Imgproc_ellipse_10(img._nativeObj, center.x, center.y, axes.width, axes.height, angle, startAngle, endAngle, color.val[0], color.val[1], color.val[2], color.val[3], thickness, lineType, shift);

        }

        /// <summary>
        ///  Draws a simple or thick elliptic arc or fills an ellipse sector.
        /// </summary>
        /// <remarks>
        ///  The function cv::ellipse with more parameters draws an ellipse outline, a filled ellipse, an elliptic
        ///  arc, or a filled ellipse sector. The drawing code uses general parametric form.
        ///  A piecewise-linear curve is used to approximate the elliptic arc
        ///  boundary. If you need more control of the ellipse rendering, you can retrieve the curve using
        ///  #ellipse2Poly and then render it with #polylines or fill it with #fillPoly. If you use the first
        ///  variant of the function and want to draw the whole ellipse, not an arc, pass `startAngle=0` and
        ///  `endAngle=360`. If `startAngle` is greater than `endAngle`, they are swapped. The figure below explains
        ///  the meaning of the parameters to draw the blue arc.
        ///  
        ///  ![Parameters of Elliptic Arc](pics/ellipse.svg)
        /// </remarks>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="center">
        /// Center of the ellipse.
        /// </param>
        /// <param name="axes">
        /// Half of the size of the ellipse main axes.
        /// </param>
        /// <param name="angle">
        /// Ellipse rotation angle in degrees.
        /// </param>
        /// <param name="startAngle">
        /// Starting angle of the elliptic arc in degrees.
        /// </param>
        /// <param name="endAngle">
        /// Ending angle of the elliptic arc in degrees.
        /// </param>
        /// <param name="color">
        /// Ellipse color.
        /// </param>
        /// <param name="thickness">
        /// Thickness of the ellipse arc outline, if positive. Otherwise, this indicates that
        ///  a filled ellipse sector is to be drawn.
        /// </param>
        /// <param name="lineType">
        /// Type of the ellipse boundary. See #LineTypes
        /// </param>
        /// <param name="shift">
        /// Number of fractional bits in the coordinates of the center and values of axes.
        /// </param>
        public static void ellipse(Mat img, Point center, Size axes, double angle, double startAngle, double endAngle, Scalar color, int thickness, int lineType)
        {
            img?.ThrowIfDisposed();

            imgproc_Imgproc_ellipse_11(img._nativeObj, center.x, center.y, axes.width, axes.height, angle, startAngle, endAngle, color.val[0], color.val[1], color.val[2], color.val[3], thickness, lineType);

        }

        /// <summary>
        ///  Draws a simple or thick elliptic arc or fills an ellipse sector.
        /// </summary>
        /// <remarks>
        ///  The function cv::ellipse with more parameters draws an ellipse outline, a filled ellipse, an elliptic
        ///  arc, or a filled ellipse sector. The drawing code uses general parametric form.
        ///  A piecewise-linear curve is used to approximate the elliptic arc
        ///  boundary. If you need more control of the ellipse rendering, you can retrieve the curve using
        ///  #ellipse2Poly and then render it with #polylines or fill it with #fillPoly. If you use the first
        ///  variant of the function and want to draw the whole ellipse, not an arc, pass `startAngle=0` and
        ///  `endAngle=360`. If `startAngle` is greater than `endAngle`, they are swapped. The figure below explains
        ///  the meaning of the parameters to draw the blue arc.
        ///  
        ///  ![Parameters of Elliptic Arc](pics/ellipse.svg)
        /// </remarks>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="center">
        /// Center of the ellipse.
        /// </param>
        /// <param name="axes">
        /// Half of the size of the ellipse main axes.
        /// </param>
        /// <param name="angle">
        /// Ellipse rotation angle in degrees.
        /// </param>
        /// <param name="startAngle">
        /// Starting angle of the elliptic arc in degrees.
        /// </param>
        /// <param name="endAngle">
        /// Ending angle of the elliptic arc in degrees.
        /// </param>
        /// <param name="color">
        /// Ellipse color.
        /// </param>
        /// <param name="thickness">
        /// Thickness of the ellipse arc outline, if positive. Otherwise, this indicates that
        ///  a filled ellipse sector is to be drawn.
        /// </param>
        /// <param name="lineType">
        /// Type of the ellipse boundary. See #LineTypes
        /// </param>
        /// <param name="shift">
        /// Number of fractional bits in the coordinates of the center and values of axes.
        /// </param>
        public static void ellipse(Mat img, Point center, Size axes, double angle, double startAngle, double endAngle, Scalar color, int thickness)
        {
            img?.ThrowIfDisposed();

            imgproc_Imgproc_ellipse_12(img._nativeObj, center.x, center.y, axes.width, axes.height, angle, startAngle, endAngle, color.val[0], color.val[1], color.val[2], color.val[3], thickness);

        }

        /// <summary>
        ///  Draws a simple or thick elliptic arc or fills an ellipse sector.
        /// </summary>
        /// <remarks>
        ///  The function cv::ellipse with more parameters draws an ellipse outline, a filled ellipse, an elliptic
        ///  arc, or a filled ellipse sector. The drawing code uses general parametric form.
        ///  A piecewise-linear curve is used to approximate the elliptic arc
        ///  boundary. If you need more control of the ellipse rendering, you can retrieve the curve using
        ///  #ellipse2Poly and then render it with #polylines or fill it with #fillPoly. If you use the first
        ///  variant of the function and want to draw the whole ellipse, not an arc, pass `startAngle=0` and
        ///  `endAngle=360`. If `startAngle` is greater than `endAngle`, they are swapped. The figure below explains
        ///  the meaning of the parameters to draw the blue arc.
        ///  
        ///  ![Parameters of Elliptic Arc](pics/ellipse.svg)
        /// </remarks>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="center">
        /// Center of the ellipse.
        /// </param>
        /// <param name="axes">
        /// Half of the size of the ellipse main axes.
        /// </param>
        /// <param name="angle">
        /// Ellipse rotation angle in degrees.
        /// </param>
        /// <param name="startAngle">
        /// Starting angle of the elliptic arc in degrees.
        /// </param>
        /// <param name="endAngle">
        /// Ending angle of the elliptic arc in degrees.
        /// </param>
        /// <param name="color">
        /// Ellipse color.
        /// </param>
        /// <param name="thickness">
        /// Thickness of the ellipse arc outline, if positive. Otherwise, this indicates that
        ///  a filled ellipse sector is to be drawn.
        /// </param>
        /// <param name="lineType">
        /// Type of the ellipse boundary. See #LineTypes
        /// </param>
        /// <param name="shift">
        /// Number of fractional bits in the coordinates of the center and values of axes.
        /// </param>
        public static void ellipse(Mat img, Point center, Size axes, double angle, double startAngle, double endAngle, Scalar color)
        {
            img?.ThrowIfDisposed();

            imgproc_Imgproc_ellipse_13(img._nativeObj, center.x, center.y, axes.width, axes.height, angle, startAngle, endAngle, color.val[0], color.val[1], color.val[2], color.val[3]);

        }

        //
        // C++:  void cv::ellipse(Mat& img, RotatedRect box, Scalar color, int thickness = 1, int lineType = LINE_8)
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="box">
        /// Alternative ellipse representation via RotatedRect. This means that the function draws
        ///  an ellipse inscribed in the rotated rectangle.
        /// </param>
        /// <param name="color">
        /// Ellipse color.
        /// </param>
        /// <param name="thickness">
        /// Thickness of the ellipse arc outline, if positive. Otherwise, this indicates that
        ///  a filled ellipse sector is to be drawn.
        /// </param>
        /// <param name="lineType">
        /// Type of the ellipse boundary. See #LineTypes
        /// </param>
        public static void ellipse(Mat img, RotatedRect box, Scalar color, int thickness, int lineType)
        {
            img?.ThrowIfDisposed();

            imgproc_Imgproc_ellipse_14(img._nativeObj, box.center.x, box.center.y, box.size.width, box.size.height, box.angle, color.val[0], color.val[1], color.val[2], color.val[3], thickness, lineType);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="box">
        /// Alternative ellipse representation via RotatedRect. This means that the function draws
        ///  an ellipse inscribed in the rotated rectangle.
        /// </param>
        /// <param name="color">
        /// Ellipse color.
        /// </param>
        /// <param name="thickness">
        /// Thickness of the ellipse arc outline, if positive. Otherwise, this indicates that
        ///  a filled ellipse sector is to be drawn.
        /// </param>
        /// <param name="lineType">
        /// Type of the ellipse boundary. See #LineTypes
        /// </param>
        public static void ellipse(Mat img, RotatedRect box, Scalar color, int thickness)
        {
            img?.ThrowIfDisposed();

            imgproc_Imgproc_ellipse_15(img._nativeObj, box.center.x, box.center.y, box.size.width, box.size.height, box.angle, color.val[0], color.val[1], color.val[2], color.val[3], thickness);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="box">
        /// Alternative ellipse representation via RotatedRect. This means that the function draws
        ///  an ellipse inscribed in the rotated rectangle.
        /// </param>
        /// <param name="color">
        /// Ellipse color.
        /// </param>
        /// <param name="thickness">
        /// Thickness of the ellipse arc outline, if positive. Otherwise, this indicates that
        ///  a filled ellipse sector is to be drawn.
        /// </param>
        /// <param name="lineType">
        /// Type of the ellipse boundary. See #LineTypes
        /// </param>
        public static void ellipse(Mat img, RotatedRect box, Scalar color)
        {
            img?.ThrowIfDisposed();

            imgproc_Imgproc_ellipse_16(img._nativeObj, box.center.x, box.center.y, box.size.width, box.size.height, box.angle, color.val[0], color.val[1], color.val[2], color.val[3]);

        }

        //
        // C++:  void cv::drawMarker(Mat& img, Point position, Scalar color, int markerType = MARKER_CROSS, int markerSize = 20, int thickness = 1, int line_type = 8)
        //

        /// <summary>
        ///  Draws a marker on a predefined position in an image.
        /// </summary>
        /// <remarks>
        ///  The function cv::drawMarker draws a marker on a given position in the image. For the moment several
        ///  marker types are supported, see #MarkerTypes for more information.
        /// </remarks>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="position">
        /// The point where the crosshair is positioned.
        /// </param>
        /// <param name="color">
        /// Line color.
        /// </param>
        /// <param name="markerType">
        /// The specific type of marker you want to use, see #MarkerTypes
        /// </param>
        /// <param name="thickness">
        /// Line thickness.
        /// </param>
        /// <param name="line_type">
        /// Type of the line, See #LineTypes
        /// </param>
        /// <param name="markerSize">
        /// The length of the marker axis [default = 20 pixels]
        /// </param>
        public static void drawMarker(Mat img, Point position, Scalar color, int markerType, int markerSize, int thickness, int line_type)
        {
            img?.ThrowIfDisposed();

            imgproc_Imgproc_drawMarker_10(img._nativeObj, position.x, position.y, color.val[0], color.val[1], color.val[2], color.val[3], markerType, markerSize, thickness, line_type);

        }

        /// <summary>
        ///  Draws a marker on a predefined position in an image.
        /// </summary>
        /// <remarks>
        ///  The function cv::drawMarker draws a marker on a given position in the image. For the moment several
        ///  marker types are supported, see #MarkerTypes for more information.
        /// </remarks>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="position">
        /// The point where the crosshair is positioned.
        /// </param>
        /// <param name="color">
        /// Line color.
        /// </param>
        /// <param name="markerType">
        /// The specific type of marker you want to use, see #MarkerTypes
        /// </param>
        /// <param name="thickness">
        /// Line thickness.
        /// </param>
        /// <param name="line_type">
        /// Type of the line, See #LineTypes
        /// </param>
        /// <param name="markerSize">
        /// The length of the marker axis [default = 20 pixels]
        /// </param>
        public static void drawMarker(Mat img, Point position, Scalar color, int markerType, int markerSize, int thickness)
        {
            img?.ThrowIfDisposed();

            imgproc_Imgproc_drawMarker_11(img._nativeObj, position.x, position.y, color.val[0], color.val[1], color.val[2], color.val[3], markerType, markerSize, thickness);

        }

        /// <summary>
        ///  Draws a marker on a predefined position in an image.
        /// </summary>
        /// <remarks>
        ///  The function cv::drawMarker draws a marker on a given position in the image. For the moment several
        ///  marker types are supported, see #MarkerTypes for more information.
        /// </remarks>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="position">
        /// The point where the crosshair is positioned.
        /// </param>
        /// <param name="color">
        /// Line color.
        /// </param>
        /// <param name="markerType">
        /// The specific type of marker you want to use, see #MarkerTypes
        /// </param>
        /// <param name="thickness">
        /// Line thickness.
        /// </param>
        /// <param name="line_type">
        /// Type of the line, See #LineTypes
        /// </param>
        /// <param name="markerSize">
        /// The length of the marker axis [default = 20 pixels]
        /// </param>
        public static void drawMarker(Mat img, Point position, Scalar color, int markerType, int markerSize)
        {
            img?.ThrowIfDisposed();

            imgproc_Imgproc_drawMarker_12(img._nativeObj, position.x, position.y, color.val[0], color.val[1], color.val[2], color.val[3], markerType, markerSize);

        }

        /// <summary>
        ///  Draws a marker on a predefined position in an image.
        /// </summary>
        /// <remarks>
        ///  The function cv::drawMarker draws a marker on a given position in the image. For the moment several
        ///  marker types are supported, see #MarkerTypes for more information.
        /// </remarks>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="position">
        /// The point where the crosshair is positioned.
        /// </param>
        /// <param name="color">
        /// Line color.
        /// </param>
        /// <param name="markerType">
        /// The specific type of marker you want to use, see #MarkerTypes
        /// </param>
        /// <param name="thickness">
        /// Line thickness.
        /// </param>
        /// <param name="line_type">
        /// Type of the line, See #LineTypes
        /// </param>
        /// <param name="markerSize">
        /// The length of the marker axis [default = 20 pixels]
        /// </param>
        public static void drawMarker(Mat img, Point position, Scalar color, int markerType)
        {
            img?.ThrowIfDisposed();

            imgproc_Imgproc_drawMarker_13(img._nativeObj, position.x, position.y, color.val[0], color.val[1], color.val[2], color.val[3], markerType);

        }

        /// <summary>
        ///  Draws a marker on a predefined position in an image.
        /// </summary>
        /// <remarks>
        ///  The function cv::drawMarker draws a marker on a given position in the image. For the moment several
        ///  marker types are supported, see #MarkerTypes for more information.
        /// </remarks>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="position">
        /// The point where the crosshair is positioned.
        /// </param>
        /// <param name="color">
        /// Line color.
        /// </param>
        /// <param name="markerType">
        /// The specific type of marker you want to use, see #MarkerTypes
        /// </param>
        /// <param name="thickness">
        /// Line thickness.
        /// </param>
        /// <param name="line_type">
        /// Type of the line, See #LineTypes
        /// </param>
        /// <param name="markerSize">
        /// The length of the marker axis [default = 20 pixels]
        /// </param>
        public static void drawMarker(Mat img, Point position, Scalar color)
        {
            img?.ThrowIfDisposed();

            imgproc_Imgproc_drawMarker_14(img._nativeObj, position.x, position.y, color.val[0], color.val[1], color.val[2], color.val[3]);

        }

        //
        // C++:  void cv::fillConvexPoly(Mat& img, vector_Point points, Scalar color, int lineType = LINE_8, int shift = 0)
        //

        /// <summary>
        ///  Fills a convex polygon.
        /// </summary>
        /// <remarks>
        ///  The function cv::fillConvexPoly draws a filled convex polygon. This function is much faster than the
        ///  function #fillPoly . It can fill not only convex polygons but any monotonic polygon without
        ///  self-intersections, that is, a polygon whose contour intersects every horizontal line (scan line)
        ///  twice at the most (though, its top-most and/or the bottom edge could be horizontal).
        /// </remarks>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="points">
        /// Polygon vertices.
        /// </param>
        /// <param name="color">
        /// Polygon color.
        /// </param>
        /// <param name="lineType">
        /// Type of the polygon boundaries. See #LineTypes
        /// </param>
        /// <param name="shift">
        /// Number of fractional bits in the vertex coordinates.
        /// </param>
        public static void fillConvexPoly(Mat img, MatOfPoint points, Scalar color, int lineType, int shift)
        {
            img?.ThrowIfDisposed();
            points?.ThrowIfDisposed();
            Mat points_mat = points;
            imgproc_Imgproc_fillConvexPoly_10(img._nativeObj, points_mat._nativeObj, color.val[0], color.val[1], color.val[2], color.val[3], lineType, shift);

        }

        /// <summary>
        ///  Fills a convex polygon.
        /// </summary>
        /// <remarks>
        ///  The function cv::fillConvexPoly draws a filled convex polygon. This function is much faster than the
        ///  function #fillPoly . It can fill not only convex polygons but any monotonic polygon without
        ///  self-intersections, that is, a polygon whose contour intersects every horizontal line (scan line)
        ///  twice at the most (though, its top-most and/or the bottom edge could be horizontal).
        /// </remarks>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="points">
        /// Polygon vertices.
        /// </param>
        /// <param name="color">
        /// Polygon color.
        /// </param>
        /// <param name="lineType">
        /// Type of the polygon boundaries. See #LineTypes
        /// </param>
        /// <param name="shift">
        /// Number of fractional bits in the vertex coordinates.
        /// </param>
        public static void fillConvexPoly(Mat img, MatOfPoint points, Scalar color, int lineType)
        {
            img?.ThrowIfDisposed();
            points?.ThrowIfDisposed();
            Mat points_mat = points;
            imgproc_Imgproc_fillConvexPoly_11(img._nativeObj, points_mat._nativeObj, color.val[0], color.val[1], color.val[2], color.val[3], lineType);

        }

        /// <summary>
        ///  Fills a convex polygon.
        /// </summary>
        /// <remarks>
        ///  The function cv::fillConvexPoly draws a filled convex polygon. This function is much faster than the
        ///  function #fillPoly . It can fill not only convex polygons but any monotonic polygon without
        ///  self-intersections, that is, a polygon whose contour intersects every horizontal line (scan line)
        ///  twice at the most (though, its top-most and/or the bottom edge could be horizontal).
        /// </remarks>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="points">
        /// Polygon vertices.
        /// </param>
        /// <param name="color">
        /// Polygon color.
        /// </param>
        /// <param name="lineType">
        /// Type of the polygon boundaries. See #LineTypes
        /// </param>
        /// <param name="shift">
        /// Number of fractional bits in the vertex coordinates.
        /// </param>
        public static void fillConvexPoly(Mat img, MatOfPoint points, Scalar color)
        {
            img?.ThrowIfDisposed();
            points?.ThrowIfDisposed();
            Mat points_mat = points;
            imgproc_Imgproc_fillConvexPoly_12(img._nativeObj, points_mat._nativeObj, color.val[0], color.val[1], color.val[2], color.val[3]);

        }

        //
        // C++:  void cv::fillPoly(Mat& img, vector_vector_Point pts, Scalar color, int lineType = LINE_8, int shift = 0, Point offset = Point())
        //

        /// <summary>
        ///  Fills the area bounded by one or more polygons.
        /// </summary>
        /// <remarks>
        ///  The function cv::fillPoly fills an area bounded by several polygonal contours. The function can fill
        ///  complex areas, for example, areas with holes, contours with self-intersections (some of their
        ///  parts), and so forth.
        /// </remarks>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="pts">
        /// Array of polygons where each polygon is represented as an array of points.
        /// </param>
        /// <param name="color">
        /// Polygon color.
        /// </param>
        /// <param name="lineType">
        /// Type of the polygon boundaries. See #LineTypes
        /// </param>
        /// <param name="shift">
        /// Number of fractional bits in the vertex coordinates.
        /// </param>
        /// <param name="offset">
        /// Optional offset of all points of the contours.
        /// </param>
        public static void fillPoly(Mat img, List<MatOfPoint> pts, Scalar color, int lineType, int shift, Point offset)
        {
            img?.ThrowIfDisposed();
            using Mat pts_mat = Converters.vector_vector_Point_to_Mat(pts);
            imgproc_Imgproc_fillPoly_10(img._nativeObj, pts_mat._nativeObj, color.val[0], color.val[1], color.val[2], color.val[3], lineType, shift, offset.x, offset.y);

        }

        /// <summary>
        ///  Fills the area bounded by one or more polygons.
        /// </summary>
        /// <remarks>
        ///  The function cv::fillPoly fills an area bounded by several polygonal contours. The function can fill
        ///  complex areas, for example, areas with holes, contours with self-intersections (some of their
        ///  parts), and so forth.
        /// </remarks>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="pts">
        /// Array of polygons where each polygon is represented as an array of points.
        /// </param>
        /// <param name="color">
        /// Polygon color.
        /// </param>
        /// <param name="lineType">
        /// Type of the polygon boundaries. See #LineTypes
        /// </param>
        /// <param name="shift">
        /// Number of fractional bits in the vertex coordinates.
        /// </param>
        /// <param name="offset">
        /// Optional offset of all points of the contours.
        /// </param>
        public static void fillPoly(Mat img, List<MatOfPoint> pts, Scalar color, int lineType, int shift)
        {
            img?.ThrowIfDisposed();
            using Mat pts_mat = Converters.vector_vector_Point_to_Mat(pts);
            imgproc_Imgproc_fillPoly_11(img._nativeObj, pts_mat._nativeObj, color.val[0], color.val[1], color.val[2], color.val[3], lineType, shift);

        }

        /// <summary>
        ///  Fills the area bounded by one or more polygons.
        /// </summary>
        /// <remarks>
        ///  The function cv::fillPoly fills an area bounded by several polygonal contours. The function can fill
        ///  complex areas, for example, areas with holes, contours with self-intersections (some of their
        ///  parts), and so forth.
        /// </remarks>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="pts">
        /// Array of polygons where each polygon is represented as an array of points.
        /// </param>
        /// <param name="color">
        /// Polygon color.
        /// </param>
        /// <param name="lineType">
        /// Type of the polygon boundaries. See #LineTypes
        /// </param>
        /// <param name="shift">
        /// Number of fractional bits in the vertex coordinates.
        /// </param>
        /// <param name="offset">
        /// Optional offset of all points of the contours.
        /// </param>
        public static void fillPoly(Mat img, List<MatOfPoint> pts, Scalar color, int lineType)
        {
            img?.ThrowIfDisposed();
            using Mat pts_mat = Converters.vector_vector_Point_to_Mat(pts);
            imgproc_Imgproc_fillPoly_12(img._nativeObj, pts_mat._nativeObj, color.val[0], color.val[1], color.val[2], color.val[3], lineType);

        }

        /// <summary>
        ///  Fills the area bounded by one or more polygons.
        /// </summary>
        /// <remarks>
        ///  The function cv::fillPoly fills an area bounded by several polygonal contours. The function can fill
        ///  complex areas, for example, areas with holes, contours with self-intersections (some of their
        ///  parts), and so forth.
        /// </remarks>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="pts">
        /// Array of polygons where each polygon is represented as an array of points.
        /// </param>
        /// <param name="color">
        /// Polygon color.
        /// </param>
        /// <param name="lineType">
        /// Type of the polygon boundaries. See #LineTypes
        /// </param>
        /// <param name="shift">
        /// Number of fractional bits in the vertex coordinates.
        /// </param>
        /// <param name="offset">
        /// Optional offset of all points of the contours.
        /// </param>
        public static void fillPoly(Mat img, List<MatOfPoint> pts, Scalar color)
        {
            img?.ThrowIfDisposed();
            using Mat pts_mat = Converters.vector_vector_Point_to_Mat(pts);
            imgproc_Imgproc_fillPoly_13(img._nativeObj, pts_mat._nativeObj, color.val[0], color.val[1], color.val[2], color.val[3]);

        }

        //
        // C++:  void cv::polylines(Mat& img, vector_vector_Point pts, bool isClosed, Scalar color, int thickness = 1, int lineType = LINE_8, int shift = 0)
        //

        /// <summary>
        ///  Draws several polygonal curves.
        /// </summary>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="pts">
        /// Array of polygonal curves.
        /// </param>
        /// <param name="isClosed">
        /// Flag indicating whether the drawn polylines are closed or not. If they are closed,
        ///  the function draws a line from the last vertex of each curve to its first vertex.
        /// </param>
        /// <param name="color">
        /// Polyline color.
        /// </param>
        /// <param name="thickness">
        /// Thickness of the polyline edges.
        /// </param>
        /// <param name="lineType">
        /// Type of the line segments. See #LineTypes
        /// </param>
        /// <param name="shift">
        /// Number of fractional bits in the vertex coordinates.
        /// </param>
        /// <remarks>
        ///  The function cv::polylines draws one or more polygonal curves.
        /// </remarks>
        public static void polylines(Mat img, List<MatOfPoint> pts, bool isClosed, Scalar color, int thickness, int lineType, int shift)
        {
            img?.ThrowIfDisposed();
            using Mat pts_mat = Converters.vector_vector_Point_to_Mat(pts);
            imgproc_Imgproc_polylines_10(img._nativeObj, pts_mat._nativeObj, isClosed, color.val[0], color.val[1], color.val[2], color.val[3], thickness, lineType, shift);

        }

        /// <summary>
        ///  Draws several polygonal curves.
        /// </summary>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="pts">
        /// Array of polygonal curves.
        /// </param>
        /// <param name="isClosed">
        /// Flag indicating whether the drawn polylines are closed or not. If they are closed,
        ///  the function draws a line from the last vertex of each curve to its first vertex.
        /// </param>
        /// <param name="color">
        /// Polyline color.
        /// </param>
        /// <param name="thickness">
        /// Thickness of the polyline edges.
        /// </param>
        /// <param name="lineType">
        /// Type of the line segments. See #LineTypes
        /// </param>
        /// <param name="shift">
        /// Number of fractional bits in the vertex coordinates.
        /// </param>
        /// <remarks>
        ///  The function cv::polylines draws one or more polygonal curves.
        /// </remarks>
        public static void polylines(Mat img, List<MatOfPoint> pts, bool isClosed, Scalar color, int thickness, int lineType)
        {
            img?.ThrowIfDisposed();
            using Mat pts_mat = Converters.vector_vector_Point_to_Mat(pts);
            imgproc_Imgproc_polylines_11(img._nativeObj, pts_mat._nativeObj, isClosed, color.val[0], color.val[1], color.val[2], color.val[3], thickness, lineType);

        }

        /// <summary>
        ///  Draws several polygonal curves.
        /// </summary>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="pts">
        /// Array of polygonal curves.
        /// </param>
        /// <param name="isClosed">
        /// Flag indicating whether the drawn polylines are closed or not. If they are closed,
        ///  the function draws a line from the last vertex of each curve to its first vertex.
        /// </param>
        /// <param name="color">
        /// Polyline color.
        /// </param>
        /// <param name="thickness">
        /// Thickness of the polyline edges.
        /// </param>
        /// <param name="lineType">
        /// Type of the line segments. See #LineTypes
        /// </param>
        /// <param name="shift">
        /// Number of fractional bits in the vertex coordinates.
        /// </param>
        /// <remarks>
        ///  The function cv::polylines draws one or more polygonal curves.
        /// </remarks>
        public static void polylines(Mat img, List<MatOfPoint> pts, bool isClosed, Scalar color, int thickness)
        {
            img?.ThrowIfDisposed();
            using Mat pts_mat = Converters.vector_vector_Point_to_Mat(pts);
            imgproc_Imgproc_polylines_12(img._nativeObj, pts_mat._nativeObj, isClosed, color.val[0], color.val[1], color.val[2], color.val[3], thickness);

        }

        /// <summary>
        ///  Draws several polygonal curves.
        /// </summary>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="pts">
        /// Array of polygonal curves.
        /// </param>
        /// <param name="isClosed">
        /// Flag indicating whether the drawn polylines are closed or not. If they are closed,
        ///  the function draws a line from the last vertex of each curve to its first vertex.
        /// </param>
        /// <param name="color">
        /// Polyline color.
        /// </param>
        /// <param name="thickness">
        /// Thickness of the polyline edges.
        /// </param>
        /// <param name="lineType">
        /// Type of the line segments. See #LineTypes
        /// </param>
        /// <param name="shift">
        /// Number of fractional bits in the vertex coordinates.
        /// </param>
        /// <remarks>
        ///  The function cv::polylines draws one or more polygonal curves.
        /// </remarks>
        public static void polylines(Mat img, List<MatOfPoint> pts, bool isClosed, Scalar color)
        {
            img?.ThrowIfDisposed();
            using Mat pts_mat = Converters.vector_vector_Point_to_Mat(pts);
            imgproc_Imgproc_polylines_13(img._nativeObj, pts_mat._nativeObj, isClosed, color.val[0], color.val[1], color.val[2], color.val[3]);

        }

        //
        // C++:  void cv::drawContours(Mat& image, vector_vector_Point contours, int contourIdx, Scalar color, int thickness = 1, int lineType = LINE_8, Mat hierarchy = Mat(), int maxLevel = INT_MAX, Point offset = Point())
        //

        /// <summary>
        ///  Draws contours outlines or filled contours.
        /// </summary>
        /// <remarks>
        ///  The function draws contour outlines in the image if \f$\texttt{thickness} \ge 0\f$ or fills the area
        ///  bounded by the contours if \f$\texttt{thickness}<0\f$ . The example below shows how to retrieve
        ///  connected components from the binary image and label them: :
        ///  @include snippets/imgproc_drawContours.cpp
        /// </remarks>
        /// <param name="image">
        /// Destination image.
        /// </param>
        /// <param name="contours">
        /// All the input contours. Each contour is stored as a point vector.
        /// </param>
        /// <param name="contourIdx">
        /// Parameter indicating a contour to draw. If it is negative, all the contours are drawn.
        /// </param>
        /// <param name="color">
        /// Color of the contours.
        /// </param>
        /// <param name="thickness">
        /// Thickness of lines the contours are drawn with. If it is negative (for example,
        ///  thickness=#FILLED ), the contour interiors are drawn.
        /// </param>
        /// <param name="lineType">
        /// Line connectivity. See #LineTypes
        /// </param>
        /// <param name="hierarchy">
        /// Optional information about hierarchy. It is only needed if you want to draw only
        ///  some of the contours (see maxLevel ).
        /// </param>
        /// <param name="maxLevel">
        /// Maximal level for drawn contours. If it is 0, only the specified contour is drawn.
        ///  If it is 1, the function draws the contour(s) and all the nested contours. If it is 2, the function
        ///  draws the contours, all the nested contours, all the nested-to-nested contours, and so on. This
        ///  parameter is only taken into account when there is hierarchy available.
        /// </param>
        /// <param name="offset">
        /// Optional contour shift parameter. Shift all the drawn contours by the specified
        ///  \f$\texttt{offset}=(dx,dy)\f$ .
        ///  @note When thickness=#FILLED, the function is designed to handle connected components with holes correctly
        ///  even when no hierarchy data is provided. This is done by analyzing all the outlines together
        ///  using even-odd rule. This may give incorrect results if you have a joint collection of separately retrieved
        ///  contours. In order to solve this problem, you need to call #drawContours separately for each sub-group
        ///  of contours, or iterate over the collection using contourIdx parameter.
        /// </param>
        public static void drawContours(Mat image, List<MatOfPoint> contours, int contourIdx, Scalar color, int thickness, int lineType, Mat hierarchy, int maxLevel, Point offset)
        {
            image?.ThrowIfDisposed();
            hierarchy?.ThrowIfDisposed();
            using Mat contours_mat = Converters.vector_vector_Point_to_Mat(contours);
            imgproc_Imgproc_drawContours_10(image._nativeObj, contours_mat._nativeObj, contourIdx, color.val[0], color.val[1], color.val[2], color.val[3], thickness, lineType, hierarchy._nativeObj, maxLevel, offset.x, offset.y);

        }

        /// <summary>
        ///  Draws contours outlines or filled contours.
        /// </summary>
        /// <remarks>
        ///  The function draws contour outlines in the image if \f$\texttt{thickness} \ge 0\f$ or fills the area
        ///  bounded by the contours if \f$\texttt{thickness}<0\f$ . The example below shows how to retrieve
        ///  connected components from the binary image and label them: :
        ///  @include snippets/imgproc_drawContours.cpp
        /// </remarks>
        /// <param name="image">
        /// Destination image.
        /// </param>
        /// <param name="contours">
        /// All the input contours. Each contour is stored as a point vector.
        /// </param>
        /// <param name="contourIdx">
        /// Parameter indicating a contour to draw. If it is negative, all the contours are drawn.
        /// </param>
        /// <param name="color">
        /// Color of the contours.
        /// </param>
        /// <param name="thickness">
        /// Thickness of lines the contours are drawn with. If it is negative (for example,
        ///  thickness=#FILLED ), the contour interiors are drawn.
        /// </param>
        /// <param name="lineType">
        /// Line connectivity. See #LineTypes
        /// </param>
        /// <param name="hierarchy">
        /// Optional information about hierarchy. It is only needed if you want to draw only
        ///  some of the contours (see maxLevel ).
        /// </param>
        /// <param name="maxLevel">
        /// Maximal level for drawn contours. If it is 0, only the specified contour is drawn.
        ///  If it is 1, the function draws the contour(s) and all the nested contours. If it is 2, the function
        ///  draws the contours, all the nested contours, all the nested-to-nested contours, and so on. This
        ///  parameter is only taken into account when there is hierarchy available.
        /// </param>
        /// <param name="offset">
        /// Optional contour shift parameter. Shift all the drawn contours by the specified
        ///  \f$\texttt{offset}=(dx,dy)\f$ .
        ///  @note When thickness=#FILLED, the function is designed to handle connected components with holes correctly
        ///  even when no hierarchy data is provided. This is done by analyzing all the outlines together
        ///  using even-odd rule. This may give incorrect results if you have a joint collection of separately retrieved
        ///  contours. In order to solve this problem, you need to call #drawContours separately for each sub-group
        ///  of contours, or iterate over the collection using contourIdx parameter.
        /// </param>
        public static void drawContours(Mat image, List<MatOfPoint> contours, int contourIdx, Scalar color, int thickness, int lineType, Mat hierarchy, int maxLevel)
        {
            image?.ThrowIfDisposed();
            hierarchy?.ThrowIfDisposed();
            using Mat contours_mat = Converters.vector_vector_Point_to_Mat(contours);
            imgproc_Imgproc_drawContours_11(image._nativeObj, contours_mat._nativeObj, contourIdx, color.val[0], color.val[1], color.val[2], color.val[3], thickness, lineType, hierarchy._nativeObj, maxLevel);

        }

        /// <summary>
        ///  Draws contours outlines or filled contours.
        /// </summary>
        /// <remarks>
        ///  The function draws contour outlines in the image if \f$\texttt{thickness} \ge 0\f$ or fills the area
        ///  bounded by the contours if \f$\texttt{thickness}<0\f$ . The example below shows how to retrieve
        ///  connected components from the binary image and label them: :
        ///  @include snippets/imgproc_drawContours.cpp
        /// </remarks>
        /// <param name="image">
        /// Destination image.
        /// </param>
        /// <param name="contours">
        /// All the input contours. Each contour is stored as a point vector.
        /// </param>
        /// <param name="contourIdx">
        /// Parameter indicating a contour to draw. If it is negative, all the contours are drawn.
        /// </param>
        /// <param name="color">
        /// Color of the contours.
        /// </param>
        /// <param name="thickness">
        /// Thickness of lines the contours are drawn with. If it is negative (for example,
        ///  thickness=#FILLED ), the contour interiors are drawn.
        /// </param>
        /// <param name="lineType">
        /// Line connectivity. See #LineTypes
        /// </param>
        /// <param name="hierarchy">
        /// Optional information about hierarchy. It is only needed if you want to draw only
        ///  some of the contours (see maxLevel ).
        /// </param>
        /// <param name="maxLevel">
        /// Maximal level for drawn contours. If it is 0, only the specified contour is drawn.
        ///  If it is 1, the function draws the contour(s) and all the nested contours. If it is 2, the function
        ///  draws the contours, all the nested contours, all the nested-to-nested contours, and so on. This
        ///  parameter is only taken into account when there is hierarchy available.
        /// </param>
        /// <param name="offset">
        /// Optional contour shift parameter. Shift all the drawn contours by the specified
        ///  \f$\texttt{offset}=(dx,dy)\f$ .
        ///  @note When thickness=#FILLED, the function is designed to handle connected components with holes correctly
        ///  even when no hierarchy data is provided. This is done by analyzing all the outlines together
        ///  using even-odd rule. This may give incorrect results if you have a joint collection of separately retrieved
        ///  contours. In order to solve this problem, you need to call #drawContours separately for each sub-group
        ///  of contours, or iterate over the collection using contourIdx parameter.
        /// </param>
        public static void drawContours(Mat image, List<MatOfPoint> contours, int contourIdx, Scalar color, int thickness, int lineType, Mat hierarchy)
        {
            image?.ThrowIfDisposed();
            hierarchy?.ThrowIfDisposed();
            using Mat contours_mat = Converters.vector_vector_Point_to_Mat(contours);
            imgproc_Imgproc_drawContours_12(image._nativeObj, contours_mat._nativeObj, contourIdx, color.val[0], color.val[1], color.val[2], color.val[3], thickness, lineType, hierarchy._nativeObj);

        }

        /// <summary>
        ///  Draws contours outlines or filled contours.
        /// </summary>
        /// <remarks>
        ///  The function draws contour outlines in the image if \f$\texttt{thickness} \ge 0\f$ or fills the area
        ///  bounded by the contours if \f$\texttt{thickness}<0\f$ . The example below shows how to retrieve
        ///  connected components from the binary image and label them: :
        ///  @include snippets/imgproc_drawContours.cpp
        /// </remarks>
        /// <param name="image">
        /// Destination image.
        /// </param>
        /// <param name="contours">
        /// All the input contours. Each contour is stored as a point vector.
        /// </param>
        /// <param name="contourIdx">
        /// Parameter indicating a contour to draw. If it is negative, all the contours are drawn.
        /// </param>
        /// <param name="color">
        /// Color of the contours.
        /// </param>
        /// <param name="thickness">
        /// Thickness of lines the contours are drawn with. If it is negative (for example,
        ///  thickness=#FILLED ), the contour interiors are drawn.
        /// </param>
        /// <param name="lineType">
        /// Line connectivity. See #LineTypes
        /// </param>
        /// <param name="hierarchy">
        /// Optional information about hierarchy. It is only needed if you want to draw only
        ///  some of the contours (see maxLevel ).
        /// </param>
        /// <param name="maxLevel">
        /// Maximal level for drawn contours. If it is 0, only the specified contour is drawn.
        ///  If it is 1, the function draws the contour(s) and all the nested contours. If it is 2, the function
        ///  draws the contours, all the nested contours, all the nested-to-nested contours, and so on. This
        ///  parameter is only taken into account when there is hierarchy available.
        /// </param>
        /// <param name="offset">
        /// Optional contour shift parameter. Shift all the drawn contours by the specified
        ///  \f$\texttt{offset}=(dx,dy)\f$ .
        ///  @note When thickness=#FILLED, the function is designed to handle connected components with holes correctly
        ///  even when no hierarchy data is provided. This is done by analyzing all the outlines together
        ///  using even-odd rule. This may give incorrect results if you have a joint collection of separately retrieved
        ///  contours. In order to solve this problem, you need to call #drawContours separately for each sub-group
        ///  of contours, or iterate over the collection using contourIdx parameter.
        /// </param>
        public static void drawContours(Mat image, List<MatOfPoint> contours, int contourIdx, Scalar color, int thickness, int lineType)
        {
            image?.ThrowIfDisposed();
            using Mat contours_mat = Converters.vector_vector_Point_to_Mat(contours);
            imgproc_Imgproc_drawContours_13(image._nativeObj, contours_mat._nativeObj, contourIdx, color.val[0], color.val[1], color.val[2], color.val[3], thickness, lineType);

        }

        /// <summary>
        ///  Draws contours outlines or filled contours.
        /// </summary>
        /// <remarks>
        ///  The function draws contour outlines in the image if \f$\texttt{thickness} \ge 0\f$ or fills the area
        ///  bounded by the contours if \f$\texttt{thickness}<0\f$ . The example below shows how to retrieve
        ///  connected components from the binary image and label them: :
        ///  @include snippets/imgproc_drawContours.cpp
        /// </remarks>
        /// <param name="image">
        /// Destination image.
        /// </param>
        /// <param name="contours">
        /// All the input contours. Each contour is stored as a point vector.
        /// </param>
        /// <param name="contourIdx">
        /// Parameter indicating a contour to draw. If it is negative, all the contours are drawn.
        /// </param>
        /// <param name="color">
        /// Color of the contours.
        /// </param>
        /// <param name="thickness">
        /// Thickness of lines the contours are drawn with. If it is negative (for example,
        ///  thickness=#FILLED ), the contour interiors are drawn.
        /// </param>
        /// <param name="lineType">
        /// Line connectivity. See #LineTypes
        /// </param>
        /// <param name="hierarchy">
        /// Optional information about hierarchy. It is only needed if you want to draw only
        ///  some of the contours (see maxLevel ).
        /// </param>
        /// <param name="maxLevel">
        /// Maximal level for drawn contours. If it is 0, only the specified contour is drawn.
        ///  If it is 1, the function draws the contour(s) and all the nested contours. If it is 2, the function
        ///  draws the contours, all the nested contours, all the nested-to-nested contours, and so on. This
        ///  parameter is only taken into account when there is hierarchy available.
        /// </param>
        /// <param name="offset">
        /// Optional contour shift parameter. Shift all the drawn contours by the specified
        ///  \f$\texttt{offset}=(dx,dy)\f$ .
        ///  @note When thickness=#FILLED, the function is designed to handle connected components with holes correctly
        ///  even when no hierarchy data is provided. This is done by analyzing all the outlines together
        ///  using even-odd rule. This may give incorrect results if you have a joint collection of separately retrieved
        ///  contours. In order to solve this problem, you need to call #drawContours separately for each sub-group
        ///  of contours, or iterate over the collection using contourIdx parameter.
        /// </param>
        public static void drawContours(Mat image, List<MatOfPoint> contours, int contourIdx, Scalar color, int thickness)
        {
            image?.ThrowIfDisposed();
            using Mat contours_mat = Converters.vector_vector_Point_to_Mat(contours);
            imgproc_Imgproc_drawContours_14(image._nativeObj, contours_mat._nativeObj, contourIdx, color.val[0], color.val[1], color.val[2], color.val[3], thickness);

        }

        /// <summary>
        ///  Draws contours outlines or filled contours.
        /// </summary>
        /// <remarks>
        ///  The function draws contour outlines in the image if \f$\texttt{thickness} \ge 0\f$ or fills the area
        ///  bounded by the contours if \f$\texttt{thickness}<0\f$ . The example below shows how to retrieve
        ///  connected components from the binary image and label them: :
        ///  @include snippets/imgproc_drawContours.cpp
        /// </remarks>
        /// <param name="image">
        /// Destination image.
        /// </param>
        /// <param name="contours">
        /// All the input contours. Each contour is stored as a point vector.
        /// </param>
        /// <param name="contourIdx">
        /// Parameter indicating a contour to draw. If it is negative, all the contours are drawn.
        /// </param>
        /// <param name="color">
        /// Color of the contours.
        /// </param>
        /// <param name="thickness">
        /// Thickness of lines the contours are drawn with. If it is negative (for example,
        ///  thickness=#FILLED ), the contour interiors are drawn.
        /// </param>
        /// <param name="lineType">
        /// Line connectivity. See #LineTypes
        /// </param>
        /// <param name="hierarchy">
        /// Optional information about hierarchy. It is only needed if you want to draw only
        ///  some of the contours (see maxLevel ).
        /// </param>
        /// <param name="maxLevel">
        /// Maximal level for drawn contours. If it is 0, only the specified contour is drawn.
        ///  If it is 1, the function draws the contour(s) and all the nested contours. If it is 2, the function
        ///  draws the contours, all the nested contours, all the nested-to-nested contours, and so on. This
        ///  parameter is only taken into account when there is hierarchy available.
        /// </param>
        /// <param name="offset">
        /// Optional contour shift parameter. Shift all the drawn contours by the specified
        ///  \f$\texttt{offset}=(dx,dy)\f$ .
        ///  @note When thickness=#FILLED, the function is designed to handle connected components with holes correctly
        ///  even when no hierarchy data is provided. This is done by analyzing all the outlines together
        ///  using even-odd rule. This may give incorrect results if you have a joint collection of separately retrieved
        ///  contours. In order to solve this problem, you need to call #drawContours separately for each sub-group
        ///  of contours, or iterate over the collection using contourIdx parameter.
        /// </param>
        public static void drawContours(Mat image, List<MatOfPoint> contours, int contourIdx, Scalar color)
        {
            image?.ThrowIfDisposed();
            using Mat contours_mat = Converters.vector_vector_Point_to_Mat(contours);
            imgproc_Imgproc_drawContours_15(image._nativeObj, contours_mat._nativeObj, contourIdx, color.val[0], color.val[1], color.val[2], color.val[3]);

        }

        //
        // C++:  bool cv::clipLine(Rect imgRect, Point& pt1, Point& pt2)
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        /// <param name="imgRect">
        /// Image rectangle.
        /// </param>
        /// <param name="pt1">
        /// First line point.
        /// </param>
        /// <param name="pt2">
        /// Second line point.
        /// </param>
        public static bool clipLine(Rect imgRect, Point pt1, Point pt2)
        {

            double[] pt1_out = new double[2];
            double[] pt2_out = new double[2];
            bool retVal = imgproc_Imgproc_clipLine_10(imgRect.x, imgRect.y, imgRect.width, imgRect.height, pt1.x, pt1.y, pt1_out, pt2.x, pt2.y, pt2_out);
            if (pt1 != null) { pt1.x = pt1_out[0]; pt1.y = pt1_out[1]; }
            if (pt2 != null) { pt2.x = pt2_out[0]; pt2.y = pt2_out[1]; }
            return retVal;
        }

        //
        // C++:  void cv::ellipse2Poly(Point center, Size axes, int angle, int arcStart, int arcEnd, int delta, vector_Point& pts)
        //

        /// <summary>
        ///  Approximates an elliptic arc with a polyline.
        /// </summary>
        /// <remarks>
        ///  The function ellipse2Poly computes the vertices of a polyline that approximates the specified
        ///  elliptic arc. It is used by #ellipse. If `arcStart` is greater than `arcEnd`, they are swapped.
        /// </remarks>
        /// <param name="center">
        /// Center of the arc.
        /// </param>
        /// <param name="axes">
        /// Half of the size of the ellipse main axes. See #ellipse for details.
        /// </param>
        /// <param name="angle">
        /// Rotation angle of the ellipse in degrees. See #ellipse for details.
        /// </param>
        /// <param name="arcStart">
        /// Starting angle of the elliptic arc in degrees.
        /// </param>
        /// <param name="arcEnd">
        /// Ending angle of the elliptic arc in degrees.
        /// </param>
        /// <param name="delta">
        /// Angle between the subsequent polyline vertices. It defines the approximation
        ///  accuracy.
        /// </param>
        /// <param name="pts">
        /// Output vector of polyline vertices.
        /// </param>
        public static void ellipse2Poly(Point center, Size axes, int angle, int arcStart, int arcEnd, int delta, MatOfPoint pts)
        {
            pts?.ThrowIfDisposed();
            Mat pts_mat = pts;
            imgproc_Imgproc_ellipse2Poly_10(center.x, center.y, axes.width, axes.height, angle, arcStart, arcEnd, delta, pts_mat._nativeObj);

        }

        //
        // C++:  void cv::putText(Mat& img, String text, Point org, int fontFace, double fontScale, Scalar color, int thickness = 1, int lineType = LINE_8, bool bottomLeftOrigin = false)
        //

        /// <summary>
        ///  Draws a text string.
        /// </summary>
        /// <remarks>
        ///  The function cv::putText renders the specified text string in the image. Symbols that cannot be rendered
        ///  using the specified font are replaced by question marks. See #getTextSize for a text rendering code
        ///  example.
        ///  
        ///  The `fontScale` parameter is a scale factor that is multiplied by the base font size:
        ///  - When scale &gt; 1, the text is magnified.
        ///  - When 0 &lt; scale &lt; 1, the text is minimized.
        ///  - When scale &lt; 0, the text is mirrored or reversed.
        /// </remarks>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="text">
        /// Text string to be drawn.
        /// </param>
        /// <param name="org">
        /// Bottom-left corner of the text string in the image.
        /// </param>
        /// <param name="fontFace">
        /// Font type, see #HersheyFonts.
        /// </param>
        /// <param name="fontScale">
        /// Font scale factor that is multiplied by the font-specific base size.
        /// </param>
        /// <param name="color">
        /// Text color.
        /// </param>
        /// <param name="thickness">
        /// Thickness of the lines used to draw a text.
        /// </param>
        /// <param name="lineType">
        /// Line type. See #LineTypes
        /// </param>
        /// <param name="bottomLeftOrigin">
        /// When true, the image data origin is at the bottom-left corner. Otherwise,
        ///  it is at the top-left corner.
        /// </param>
        public static void putText(Mat img, string text, Point org, int fontFace, double fontScale, Scalar color, int thickness, int lineType, bool bottomLeftOrigin)
        {
            img?.ThrowIfDisposed();

            imgproc_Imgproc_putText_10(img._nativeObj, text, org.x, org.y, fontFace, fontScale, color.val[0], color.val[1], color.val[2], color.val[3], thickness, lineType, bottomLeftOrigin);

        }

        /// <summary>
        ///  Draws a text string.
        /// </summary>
        /// <remarks>
        ///  The function cv::putText renders the specified text string in the image. Symbols that cannot be rendered
        ///  using the specified font are replaced by question marks. See #getTextSize for a text rendering code
        ///  example.
        ///  
        ///  The `fontScale` parameter is a scale factor that is multiplied by the base font size:
        ///  - When scale &gt; 1, the text is magnified.
        ///  - When 0 &lt; scale &lt; 1, the text is minimized.
        ///  - When scale &lt; 0, the text is mirrored or reversed.
        /// </remarks>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="text">
        /// Text string to be drawn.
        /// </param>
        /// <param name="org">
        /// Bottom-left corner of the text string in the image.
        /// </param>
        /// <param name="fontFace">
        /// Font type, see #HersheyFonts.
        /// </param>
        /// <param name="fontScale">
        /// Font scale factor that is multiplied by the font-specific base size.
        /// </param>
        /// <param name="color">
        /// Text color.
        /// </param>
        /// <param name="thickness">
        /// Thickness of the lines used to draw a text.
        /// </param>
        /// <param name="lineType">
        /// Line type. See #LineTypes
        /// </param>
        /// <param name="bottomLeftOrigin">
        /// When true, the image data origin is at the bottom-left corner. Otherwise,
        ///  it is at the top-left corner.
        /// </param>
        public static void putText(Mat img, string text, Point org, int fontFace, double fontScale, Scalar color, int thickness, int lineType)
        {
            img?.ThrowIfDisposed();

            imgproc_Imgproc_putText_11(img._nativeObj, text, org.x, org.y, fontFace, fontScale, color.val[0], color.val[1], color.val[2], color.val[3], thickness, lineType);

        }

        /// <summary>
        ///  Draws a text string.
        /// </summary>
        /// <remarks>
        ///  The function cv::putText renders the specified text string in the image. Symbols that cannot be rendered
        ///  using the specified font are replaced by question marks. See #getTextSize for a text rendering code
        ///  example.
        ///  
        ///  The `fontScale` parameter is a scale factor that is multiplied by the base font size:
        ///  - When scale &gt; 1, the text is magnified.
        ///  - When 0 &lt; scale &lt; 1, the text is minimized.
        ///  - When scale &lt; 0, the text is mirrored or reversed.
        /// </remarks>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="text">
        /// Text string to be drawn.
        /// </param>
        /// <param name="org">
        /// Bottom-left corner of the text string in the image.
        /// </param>
        /// <param name="fontFace">
        /// Font type, see #HersheyFonts.
        /// </param>
        /// <param name="fontScale">
        /// Font scale factor that is multiplied by the font-specific base size.
        /// </param>
        /// <param name="color">
        /// Text color.
        /// </param>
        /// <param name="thickness">
        /// Thickness of the lines used to draw a text.
        /// </param>
        /// <param name="lineType">
        /// Line type. See #LineTypes
        /// </param>
        /// <param name="bottomLeftOrigin">
        /// When true, the image data origin is at the bottom-left corner. Otherwise,
        ///  it is at the top-left corner.
        /// </param>
        public static void putText(Mat img, string text, Point org, int fontFace, double fontScale, Scalar color, int thickness)
        {
            img?.ThrowIfDisposed();

            imgproc_Imgproc_putText_12(img._nativeObj, text, org.x, org.y, fontFace, fontScale, color.val[0], color.val[1], color.val[2], color.val[3], thickness);

        }

        /// <summary>
        ///  Draws a text string.
        /// </summary>
        /// <remarks>
        ///  The function cv::putText renders the specified text string in the image. Symbols that cannot be rendered
        ///  using the specified font are replaced by question marks. See #getTextSize for a text rendering code
        ///  example.
        ///  
        ///  The `fontScale` parameter is a scale factor that is multiplied by the base font size:
        ///  - When scale &gt; 1, the text is magnified.
        ///  - When 0 &lt; scale &lt; 1, the text is minimized.
        ///  - When scale &lt; 0, the text is mirrored or reversed.
        /// </remarks>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="text">
        /// Text string to be drawn.
        /// </param>
        /// <param name="org">
        /// Bottom-left corner of the text string in the image.
        /// </param>
        /// <param name="fontFace">
        /// Font type, see #HersheyFonts.
        /// </param>
        /// <param name="fontScale">
        /// Font scale factor that is multiplied by the font-specific base size.
        /// </param>
        /// <param name="color">
        /// Text color.
        /// </param>
        /// <param name="thickness">
        /// Thickness of the lines used to draw a text.
        /// </param>
        /// <param name="lineType">
        /// Line type. See #LineTypes
        /// </param>
        /// <param name="bottomLeftOrigin">
        /// When true, the image data origin is at the bottom-left corner. Otherwise,
        ///  it is at the top-left corner.
        /// </param>
        public static void putText(Mat img, string text, Point org, int fontFace, double fontScale, Scalar color)
        {
            img?.ThrowIfDisposed();

            imgproc_Imgproc_putText_13(img._nativeObj, text, org.x, org.y, fontFace, fontScale, color.val[0], color.val[1], color.val[2], color.val[3]);

        }

        //
        // C++:  double cv::getFontScaleFromHeight(int fontFace, int pixelHeight, int thickness = 1)
        //

        /// <summary>
        ///  Calculates the font-specific size to use to achieve a given height in pixels.
        /// </summary>
        /// <param name="fontFace">
        /// Font to use, see cv::HersheyFonts.
        /// </param>
        /// <param name="pixelHeight">
        /// Pixel height to compute the fontScale for
        /// </param>
        /// <param name="thickness">
        /// Thickness of lines used to render the text.See putText for details.
        /// </param>
        /// <returns>
        ///  The fontSize to use for cv::putText
        /// </returns>
        /// <remarks>
        ///  @see cv::putText
        /// </remarks>
        public static double getFontScaleFromHeight(int fontFace, int pixelHeight, int thickness)
        {

            return imgproc_Imgproc_getFontScaleFromHeight_10(fontFace, pixelHeight, thickness);

        }

        /// <summary>
        ///  Calculates the font-specific size to use to achieve a given height in pixels.
        /// </summary>
        /// <param name="fontFace">
        /// Font to use, see cv::HersheyFonts.
        /// </param>
        /// <param name="pixelHeight">
        /// Pixel height to compute the fontScale for
        /// </param>
        /// <param name="thickness">
        /// Thickness of lines used to render the text.See putText for details.
        /// </param>
        /// <returns>
        ///  The fontSize to use for cv::putText
        /// </returns>
        /// <remarks>
        ///  @see cv::putText
        /// </remarks>
        public static double getFontScaleFromHeight(int fontFace, int pixelHeight)
        {

            return imgproc_Imgproc_getFontScaleFromHeight_11(fontFace, pixelHeight);

        }

        //
        // C++:  Point cv::putText(Mat& img, String text, Point org, Scalar color, FontFace fface, int size, int weight = 0, PutTextFlags flags = PUT_TEXT_ALIGN_LEFT, Range wrap = Range())
        //

        /// <summary>
        ///  Draws a text string using specified font.
        /// </summary>
        /// <remarks>
        ///  The function cv::putText renders the specified text string in the image. Symbols that cannot be rendered
        ///  using the specified font are replaced by question marks. See #getTextSize for a text rendering code
        ///  example. The function returns the coordinates in pixels from where the text can be continued.
        /// </remarks>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="text">
        /// Text string to be drawn.
        /// </param>
        /// <param name="org">
        /// Bottom-left corner of the first character of the printed text
        ///             (see PUT_TEXT_ALIGN_... though)
        /// </param>
        /// <param name="color">
        /// Text color.
        /// </param>
        /// <param name="fface">
        /// The font to use for the text
        /// </param>
        /// <param name="size">
        /// Font size in pixels (by default) or pts
        /// </param>
        /// <param name="weight">
        /// Font weight, 100..1000,
        ///         where 100 is "thin" font, 400 is "regular",
        ///         600 is "semibold", 800 is "bold" and beyond that is "black".
        ///         The parameter is ignored if the font is not a variable font or if it does not provide variation along 'wght' axis.
        ///         If the weight is 0, then the weight, currently set via setInstance(), is used.
        /// </param>
        /// <param name="flags">
        /// Various flags, see PUT_TEXT_...
        /// </param>
        /// <param name="wrap">
        /// The optional text wrapping range:
        ///         In the case of left-to-right (LTR) text if the printed character would cross wrap.end boundary,
        ///         the "cursor" is set to wrap.start.
        ///         In the case of right-to-left (RTL) text it's vice versa.
        ///         If the parameters is not set,
        ///         [org.x, img.cols] is used for LTR text and
        ///         [0, org.x] is for RTL one.
        /// </param>
        public static Point putText(Mat img, string text, Point org, Scalar color, FontFace fface, int size, int weight, int flags, Range wrap)
        {
            img?.ThrowIfDisposed();
            fface?.ThrowIfDisposed();

            double[] tmpArray = new double[2];
            imgproc_Imgproc_putText_14(img._nativeObj, text, org.x, org.y, color.val[0], color.val[1], color.val[2], color.val[3], fface.getNativeObjAddr(), size, weight, flags, wrap.start, wrap.end, tmpArray);
            Point retVal = new Point(tmpArray);

            return retVal;
        }

        /// <summary>
        ///  Draws a text string using specified font.
        /// </summary>
        /// <remarks>
        ///  The function cv::putText renders the specified text string in the image. Symbols that cannot be rendered
        ///  using the specified font are replaced by question marks. See #getTextSize for a text rendering code
        ///  example. The function returns the coordinates in pixels from where the text can be continued.
        /// </remarks>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="text">
        /// Text string to be drawn.
        /// </param>
        /// <param name="org">
        /// Bottom-left corner of the first character of the printed text
        ///             (see PUT_TEXT_ALIGN_... though)
        /// </param>
        /// <param name="color">
        /// Text color.
        /// </param>
        /// <param name="fface">
        /// The font to use for the text
        /// </param>
        /// <param name="size">
        /// Font size in pixels (by default) or pts
        /// </param>
        /// <param name="weight">
        /// Font weight, 100..1000,
        ///         where 100 is "thin" font, 400 is "regular",
        ///         600 is "semibold", 800 is "bold" and beyond that is "black".
        ///         The parameter is ignored if the font is not a variable font or if it does not provide variation along 'wght' axis.
        ///         If the weight is 0, then the weight, currently set via setInstance(), is used.
        /// </param>
        /// <param name="flags">
        /// Various flags, see PUT_TEXT_...
        /// </param>
        /// <param name="wrap">
        /// The optional text wrapping range:
        ///         In the case of left-to-right (LTR) text if the printed character would cross wrap.end boundary,
        ///         the "cursor" is set to wrap.start.
        ///         In the case of right-to-left (RTL) text it's vice versa.
        ///         If the parameters is not set,
        ///         [org.x, img.cols] is used for LTR text and
        ///         [0, org.x] is for RTL one.
        /// </param>
        public static Point putText(Mat img, string text, Point org, Scalar color, FontFace fface, int size, int weight, int flags)
        {
            img?.ThrowIfDisposed();
            fface?.ThrowIfDisposed();

            double[] tmpArray = new double[2];
            imgproc_Imgproc_putText_15(img._nativeObj, text, org.x, org.y, color.val[0], color.val[1], color.val[2], color.val[3], fface.getNativeObjAddr(), size, weight, flags, tmpArray);
            Point retVal = new Point(tmpArray);

            return retVal;
        }

        /// <summary>
        ///  Draws a text string using specified font.
        /// </summary>
        /// <remarks>
        ///  The function cv::putText renders the specified text string in the image. Symbols that cannot be rendered
        ///  using the specified font are replaced by question marks. See #getTextSize for a text rendering code
        ///  example. The function returns the coordinates in pixels from where the text can be continued.
        /// </remarks>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="text">
        /// Text string to be drawn.
        /// </param>
        /// <param name="org">
        /// Bottom-left corner of the first character of the printed text
        ///             (see PUT_TEXT_ALIGN_... though)
        /// </param>
        /// <param name="color">
        /// Text color.
        /// </param>
        /// <param name="fface">
        /// The font to use for the text
        /// </param>
        /// <param name="size">
        /// Font size in pixels (by default) or pts
        /// </param>
        /// <param name="weight">
        /// Font weight, 100..1000,
        ///         where 100 is "thin" font, 400 is "regular",
        ///         600 is "semibold", 800 is "bold" and beyond that is "black".
        ///         The parameter is ignored if the font is not a variable font or if it does not provide variation along 'wght' axis.
        ///         If the weight is 0, then the weight, currently set via setInstance(), is used.
        /// </param>
        /// <param name="flags">
        /// Various flags, see PUT_TEXT_...
        /// </param>
        /// <param name="wrap">
        /// The optional text wrapping range:
        ///         In the case of left-to-right (LTR) text if the printed character would cross wrap.end boundary,
        ///         the "cursor" is set to wrap.start.
        ///         In the case of right-to-left (RTL) text it's vice versa.
        ///         If the parameters is not set,
        ///         [org.x, img.cols] is used for LTR text and
        ///         [0, org.x] is for RTL one.
        /// </param>
        public static Point putText(Mat img, string text, Point org, Scalar color, FontFace fface, int size, int weight)
        {
            img?.ThrowIfDisposed();
            fface?.ThrowIfDisposed();

            double[] tmpArray = new double[2];
            imgproc_Imgproc_putText_16(img._nativeObj, text, org.x, org.y, color.val[0], color.val[1], color.val[2], color.val[3], fface.getNativeObjAddr(), size, weight, tmpArray);
            Point retVal = new Point(tmpArray);

            return retVal;
        }

        /// <summary>
        ///  Draws a text string using specified font.
        /// </summary>
        /// <remarks>
        ///  The function cv::putText renders the specified text string in the image. Symbols that cannot be rendered
        ///  using the specified font are replaced by question marks. See #getTextSize for a text rendering code
        ///  example. The function returns the coordinates in pixels from where the text can be continued.
        /// </remarks>
        /// <param name="img">
        /// Image.
        /// </param>
        /// <param name="text">
        /// Text string to be drawn.
        /// </param>
        /// <param name="org">
        /// Bottom-left corner of the first character of the printed text
        ///             (see PUT_TEXT_ALIGN_... though)
        /// </param>
        /// <param name="color">
        /// Text color.
        /// </param>
        /// <param name="fface">
        /// The font to use for the text
        /// </param>
        /// <param name="size">
        /// Font size in pixels (by default) or pts
        /// </param>
        /// <param name="weight">
        /// Font weight, 100..1000,
        ///         where 100 is "thin" font, 400 is "regular",
        ///         600 is "semibold", 800 is "bold" and beyond that is "black".
        ///         The parameter is ignored if the font is not a variable font or if it does not provide variation along 'wght' axis.
        ///         If the weight is 0, then the weight, currently set via setInstance(), is used.
        /// </param>
        /// <param name="flags">
        /// Various flags, see PUT_TEXT_...
        /// </param>
        /// <param name="wrap">
        /// The optional text wrapping range:
        ///         In the case of left-to-right (LTR) text if the printed character would cross wrap.end boundary,
        ///         the "cursor" is set to wrap.start.
        ///         In the case of right-to-left (RTL) text it's vice versa.
        ///         If the parameters is not set,
        ///         [org.x, img.cols] is used for LTR text and
        ///         [0, org.x] is for RTL one.
        /// </param>
        public static Point putText(Mat img, string text, Point org, Scalar color, FontFace fface, int size)
        {
            img?.ThrowIfDisposed();
            fface?.ThrowIfDisposed();

            double[] tmpArray = new double[2];
            imgproc_Imgproc_putText_17(img._nativeObj, text, org.x, org.y, color.val[0], color.val[1], color.val[2], color.val[3], fface.getNativeObjAddr(), size, tmpArray);
            Point retVal = new Point(tmpArray);

            return retVal;
        }

        //
        // C++:  void cv::HoughLinesWithAccumulator(Mat image, Mat& lines, double rho, double theta, int threshold, double srn = 0, double stn = 0, double min_theta = 0, double max_theta = CV_PI, bool use_edgeval = false)
        //

        /// <summary>
        ///  Finds lines in a binary image using the standard Hough transform and get accumulator.
        /// </summary>
        /// <remarks>
        ///     @note This function is for bindings use only. Use original function in C++ code
        ///    
        ///     @sa HoughLines
        /// </remarks>
        public static void HoughLinesWithAccumulator(Mat image, Mat lines, double rho, double theta, int threshold, double srn, double stn, double min_theta, double max_theta, bool use_edgeval)
        {
            image?.ThrowIfDisposed();
            lines?.ThrowIfDisposed();

            imgproc_Imgproc_HoughLinesWithAccumulator_10(image._nativeObj, lines._nativeObj, rho, theta, threshold, srn, stn, min_theta, max_theta, use_edgeval);

        }

        /// <summary>
        ///  Finds lines in a binary image using the standard Hough transform and get accumulator.
        /// </summary>
        /// <remarks>
        ///     @note This function is for bindings use only. Use original function in C++ code
        ///    
        ///     @sa HoughLines
        /// </remarks>
        public static void HoughLinesWithAccumulator(Mat image, Mat lines, double rho, double theta, int threshold, double srn, double stn, double min_theta, double max_theta)
        {
            image?.ThrowIfDisposed();
            lines?.ThrowIfDisposed();

            imgproc_Imgproc_HoughLinesWithAccumulator_11(image._nativeObj, lines._nativeObj, rho, theta, threshold, srn, stn, min_theta, max_theta);

        }

        /// <summary>
        ///  Finds lines in a binary image using the standard Hough transform and get accumulator.
        /// </summary>
        /// <remarks>
        ///     @note This function is for bindings use only. Use original function in C++ code
        ///    
        ///     @sa HoughLines
        /// </remarks>
        public static void HoughLinesWithAccumulator(Mat image, Mat lines, double rho, double theta, int threshold, double srn, double stn, double min_theta)
        {
            image?.ThrowIfDisposed();
            lines?.ThrowIfDisposed();

            imgproc_Imgproc_HoughLinesWithAccumulator_12(image._nativeObj, lines._nativeObj, rho, theta, threshold, srn, stn, min_theta);

        }

        /// <summary>
        ///  Finds lines in a binary image using the standard Hough transform and get accumulator.
        /// </summary>
        /// <remarks>
        ///     @note This function is for bindings use only. Use original function in C++ code
        ///    
        ///     @sa HoughLines
        /// </remarks>
        public static void HoughLinesWithAccumulator(Mat image, Mat lines, double rho, double theta, int threshold, double srn, double stn)
        {
            image?.ThrowIfDisposed();
            lines?.ThrowIfDisposed();

            imgproc_Imgproc_HoughLinesWithAccumulator_13(image._nativeObj, lines._nativeObj, rho, theta, threshold, srn, stn);

        }

        /// <summary>
        ///  Finds lines in a binary image using the standard Hough transform and get accumulator.
        /// </summary>
        /// <remarks>
        ///     @note This function is for bindings use only. Use original function in C++ code
        ///    
        ///     @sa HoughLines
        /// </remarks>
        public static void HoughLinesWithAccumulator(Mat image, Mat lines, double rho, double theta, int threshold, double srn)
        {
            image?.ThrowIfDisposed();
            lines?.ThrowIfDisposed();

            imgproc_Imgproc_HoughLinesWithAccumulator_14(image._nativeObj, lines._nativeObj, rho, theta, threshold, srn);

        }

        /// <summary>
        ///  Finds lines in a binary image using the standard Hough transform and get accumulator.
        /// </summary>
        /// <remarks>
        ///     @note This function is for bindings use only. Use original function in C++ code
        ///    
        ///     @sa HoughLines
        /// </remarks>
        public static void HoughLinesWithAccumulator(Mat image, Mat lines, double rho, double theta, int threshold)
        {
            image?.ThrowIfDisposed();
            lines?.ThrowIfDisposed();

            imgproc_Imgproc_HoughLinesWithAccumulator_15(image._nativeObj, lines._nativeObj, rho, theta, threshold);

        }

        //
        // C++:  void cv::HoughCirclesWithAccumulator(Mat image, Mat& circles, int method, double dp, double minDist, double param1 = 100, double param2 = 100, int minRadius = 0, int maxRadius = 0)
        //

        /// <summary>
        ///  Finds circles in a grayscale image using the Hough transform and get accumulator.
        /// </summary>
        /// <remarks>
        ///     @note This function is for bindings use only. Use original function in C++ code
        ///    
        ///     @sa HoughCircles
        /// </remarks>
        public static void HoughCirclesWithAccumulator(Mat image, Mat circles, int method, double dp, double minDist, double param1, double param2, int minRadius, int maxRadius)
        {
            image?.ThrowIfDisposed();
            circles?.ThrowIfDisposed();

            imgproc_Imgproc_HoughCirclesWithAccumulator_10(image._nativeObj, circles._nativeObj, method, dp, minDist, param1, param2, minRadius, maxRadius);

        }

        /// <summary>
        ///  Finds circles in a grayscale image using the Hough transform and get accumulator.
        /// </summary>
        /// <remarks>
        ///     @note This function is for bindings use only. Use original function in C++ code
        ///    
        ///     @sa HoughCircles
        /// </remarks>
        public static void HoughCirclesWithAccumulator(Mat image, Mat circles, int method, double dp, double minDist, double param1, double param2, int minRadius)
        {
            image?.ThrowIfDisposed();
            circles?.ThrowIfDisposed();

            imgproc_Imgproc_HoughCirclesWithAccumulator_11(image._nativeObj, circles._nativeObj, method, dp, minDist, param1, param2, minRadius);

        }

        /// <summary>
        ///  Finds circles in a grayscale image using the Hough transform and get accumulator.
        /// </summary>
        /// <remarks>
        ///     @note This function is for bindings use only. Use original function in C++ code
        ///    
        ///     @sa HoughCircles
        /// </remarks>
        public static void HoughCirclesWithAccumulator(Mat image, Mat circles, int method, double dp, double minDist, double param1, double param2)
        {
            image?.ThrowIfDisposed();
            circles?.ThrowIfDisposed();

            imgproc_Imgproc_HoughCirclesWithAccumulator_12(image._nativeObj, circles._nativeObj, method, dp, minDist, param1, param2);

        }

        /// <summary>
        ///  Finds circles in a grayscale image using the Hough transform and get accumulator.
        /// </summary>
        /// <remarks>
        ///     @note This function is for bindings use only. Use original function in C++ code
        ///    
        ///     @sa HoughCircles
        /// </remarks>
        public static void HoughCirclesWithAccumulator(Mat image, Mat circles, int method, double dp, double minDist, double param1)
        {
            image?.ThrowIfDisposed();
            circles?.ThrowIfDisposed();

            imgproc_Imgproc_HoughCirclesWithAccumulator_13(image._nativeObj, circles._nativeObj, method, dp, minDist, param1);

        }

        /// <summary>
        ///  Finds circles in a grayscale image using the Hough transform and get accumulator.
        /// </summary>
        /// <remarks>
        ///     @note This function is for bindings use only. Use original function in C++ code
        ///    
        ///     @sa HoughCircles
        /// </remarks>
        public static void HoughCirclesWithAccumulator(Mat image, Mat circles, int method, double dp, double minDist)
        {
            image?.ThrowIfDisposed();
            circles?.ThrowIfDisposed();

            imgproc_Imgproc_HoughCirclesWithAccumulator_14(image._nativeObj, circles._nativeObj, method, dp, minDist);

        }

        // C++: Size getTextSize(const String& text, int fontFace, double fontScale, int thickness, int* baseLine);
        //javadoc:getTextSize(text, fontFace, fontScale, thickness, baseLine)
        public static Size getTextSize(string text, int fontFace, double fontScale, int thickness, int[] baseLine)
        {
            if (baseLine != null && baseLine.Length != 1)
            {
                throw new CvException("'baseLine' must be 'int[1]' or 'null'.");
            }
            double[] tmpArray = new double[2];
            imgproc_Imgproc_n_1getTextSize(text, fontFace, fontScale, thickness, baseLine, tmpArray);
            Size retVal = new Size(tmpArray);
            return retVal;
        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:  Ptr_LineSegmentDetector cv::createLineSegmentDetector(LineSegmentDetectorModes refine = LSD_REFINE_STD, double scale = 0.8, double sigma_scale = 0.6, double quant = 2.0, double ang_th = 22.5, double log_eps = 0, double density_th = 0.7, int n_bins = 1024)
        [DllImport(LIBNAME)]
        private static extern IntPtr imgproc_Imgproc_createLineSegmentDetector_10(int refine, double scale, double sigma_scale, double quant, double ang_th, double log_eps, double density_th, int n_bins);
        [DllImport(LIBNAME)]
        private static extern IntPtr imgproc_Imgproc_createLineSegmentDetector_11(int refine, double scale, double sigma_scale, double quant, double ang_th, double log_eps, double density_th);
        [DllImport(LIBNAME)]
        private static extern IntPtr imgproc_Imgproc_createLineSegmentDetector_12(int refine, double scale, double sigma_scale, double quant, double ang_th, double log_eps);
        [DllImport(LIBNAME)]
        private static extern IntPtr imgproc_Imgproc_createLineSegmentDetector_13(int refine, double scale, double sigma_scale, double quant, double ang_th);
        [DllImport(LIBNAME)]
        private static extern IntPtr imgproc_Imgproc_createLineSegmentDetector_14(int refine, double scale, double sigma_scale, double quant);
        [DllImport(LIBNAME)]
        private static extern IntPtr imgproc_Imgproc_createLineSegmentDetector_15(int refine, double scale, double sigma_scale);
        [DllImport(LIBNAME)]
        private static extern IntPtr imgproc_Imgproc_createLineSegmentDetector_16(int refine, double scale);
        [DllImport(LIBNAME)]
        private static extern IntPtr imgproc_Imgproc_createLineSegmentDetector_17(int refine);
        [DllImport(LIBNAME)]
        private static extern IntPtr imgproc_Imgproc_createLineSegmentDetector_18();

        // C++:  Mat cv::getGaussianKernel(int ksize, double sigma, int ktype = CV_64F)
        [DllImport(LIBNAME)]
        private static extern IntPtr imgproc_Imgproc_getGaussianKernel_10(int ksize, double sigma, int ktype);
        [DllImport(LIBNAME)]
        private static extern IntPtr imgproc_Imgproc_getGaussianKernel_11(int ksize, double sigma);

        // C++:  void cv::getDerivKernels(Mat& kx, Mat& ky, int dx, int dy, int ksize, bool normalize = false, int ktype = CV_32F)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_getDerivKernels_10(IntPtr kx_nativeObj, IntPtr ky_nativeObj, int dx, int dy, int ksize, [MarshalAs(UnmanagedType.U1)] bool normalize, int ktype);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_getDerivKernels_11(IntPtr kx_nativeObj, IntPtr ky_nativeObj, int dx, int dy, int ksize, [MarshalAs(UnmanagedType.U1)] bool normalize);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_getDerivKernels_12(IntPtr kx_nativeObj, IntPtr ky_nativeObj, int dx, int dy, int ksize);

        // C++:  Mat cv::getGaborKernel(Size ksize, double sigma, double theta, double lambd, double gamma, double psi = CV_PI*0.5, int ktype = CV_64F)
        [DllImport(LIBNAME)]
        private static extern IntPtr imgproc_Imgproc_getGaborKernel_10(double ksize_width, double ksize_height, double sigma, double theta, double lambd, double gamma, double psi, int ktype);
        [DllImport(LIBNAME)]
        private static extern IntPtr imgproc_Imgproc_getGaborKernel_11(double ksize_width, double ksize_height, double sigma, double theta, double lambd, double gamma, double psi);
        [DllImport(LIBNAME)]
        private static extern IntPtr imgproc_Imgproc_getGaborKernel_12(double ksize_width, double ksize_height, double sigma, double theta, double lambd, double gamma);

        // C++:  Mat cv::getStructuringElement(int shape, Size ksize, Point anchor = Point(-1,-1))
        [DllImport(LIBNAME)]
        private static extern IntPtr imgproc_Imgproc_getStructuringElement_10(int shape, double ksize_width, double ksize_height, double anchor_x, double anchor_y);
        [DllImport(LIBNAME)]
        private static extern IntPtr imgproc_Imgproc_getStructuringElement_11(int shape, double ksize_width, double ksize_height);

        // C++:  void cv::medianBlur(Mat src, Mat& dst, int ksize)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_medianBlur_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, int ksize);

        // C++:  void cv::GaussianBlur(Mat src, Mat& dst, Size ksize, double sigmaX, double sigmaY = 0, int borderType = BORDER_DEFAULT, AlgorithmHint hint = cv::ALGO_HINT_DEFAULT)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_GaussianBlur_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, double ksize_width, double ksize_height, double sigmaX, double sigmaY, int borderType, int hint);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_GaussianBlur_11(IntPtr src_nativeObj, IntPtr dst_nativeObj, double ksize_width, double ksize_height, double sigmaX, double sigmaY, int borderType);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_GaussianBlur_12(IntPtr src_nativeObj, IntPtr dst_nativeObj, double ksize_width, double ksize_height, double sigmaX, double sigmaY);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_GaussianBlur_13(IntPtr src_nativeObj, IntPtr dst_nativeObj, double ksize_width, double ksize_height, double sigmaX);

        // C++:  void cv::bilateralFilter(Mat src, Mat& dst, int d, double sigmaColor, double sigmaSpace, int borderType = BORDER_DEFAULT)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_bilateralFilter_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, int d, double sigmaColor, double sigmaSpace, int borderType);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_bilateralFilter_11(IntPtr src_nativeObj, IntPtr dst_nativeObj, int d, double sigmaColor, double sigmaSpace);

        // C++:  void cv::boxFilter(Mat src, Mat& dst, int ddepth, Size ksize, Point anchor = Point(-1,-1), bool normalize = true, int borderType = BORDER_DEFAULT)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_boxFilter_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, int ddepth, double ksize_width, double ksize_height, double anchor_x, double anchor_y, [MarshalAs(UnmanagedType.U1)] bool normalize, int borderType);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_boxFilter_11(IntPtr src_nativeObj, IntPtr dst_nativeObj, int ddepth, double ksize_width, double ksize_height, double anchor_x, double anchor_y, [MarshalAs(UnmanagedType.U1)] bool normalize);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_boxFilter_12(IntPtr src_nativeObj, IntPtr dst_nativeObj, int ddepth, double ksize_width, double ksize_height, double anchor_x, double anchor_y);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_boxFilter_13(IntPtr src_nativeObj, IntPtr dst_nativeObj, int ddepth, double ksize_width, double ksize_height);

        // C++:  void cv::sqrBoxFilter(Mat src, Mat& dst, int ddepth, Size ksize, Point anchor = Point(-1, -1), bool normalize = true, int borderType = BORDER_DEFAULT)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_sqrBoxFilter_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, int ddepth, double ksize_width, double ksize_height, double anchor_x, double anchor_y, [MarshalAs(UnmanagedType.U1)] bool normalize, int borderType);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_sqrBoxFilter_11(IntPtr src_nativeObj, IntPtr dst_nativeObj, int ddepth, double ksize_width, double ksize_height, double anchor_x, double anchor_y, [MarshalAs(UnmanagedType.U1)] bool normalize);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_sqrBoxFilter_12(IntPtr src_nativeObj, IntPtr dst_nativeObj, int ddepth, double ksize_width, double ksize_height, double anchor_x, double anchor_y);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_sqrBoxFilter_13(IntPtr src_nativeObj, IntPtr dst_nativeObj, int ddepth, double ksize_width, double ksize_height);

        // C++:  void cv::blur(Mat src, Mat& dst, Size ksize, Point anchor = Point(-1,-1), int borderType = BORDER_DEFAULT)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_blur_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, double ksize_width, double ksize_height, double anchor_x, double anchor_y, int borderType);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_blur_11(IntPtr src_nativeObj, IntPtr dst_nativeObj, double ksize_width, double ksize_height, double anchor_x, double anchor_y);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_blur_12(IntPtr src_nativeObj, IntPtr dst_nativeObj, double ksize_width, double ksize_height);

        // C++:  void cv::stackBlur(Mat src, Mat& dst, Size ksize)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_stackBlur_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, double ksize_width, double ksize_height);

        // C++:  void cv::filter2D(Mat src, Mat& dst, int ddepth, Mat kernel, Point anchor = Point(-1,-1), double delta = 0, int borderType = BORDER_DEFAULT)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_filter2D_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, int ddepth, IntPtr kernel_nativeObj, double anchor_x, double anchor_y, double delta, int borderType);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_filter2D_11(IntPtr src_nativeObj, IntPtr dst_nativeObj, int ddepth, IntPtr kernel_nativeObj, double anchor_x, double anchor_y, double delta);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_filter2D_12(IntPtr src_nativeObj, IntPtr dst_nativeObj, int ddepth, IntPtr kernel_nativeObj, double anchor_x, double anchor_y);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_filter2D_13(IntPtr src_nativeObj, IntPtr dst_nativeObj, int ddepth, IntPtr kernel_nativeObj);

        // C++:  void cv::filter2D(Mat src, Mat& dst, Mat kernel, Filter2DParams _params = Filter2DParams())
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_filter2Dp_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr kernel_nativeObj, IntPtr _params_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_filter2Dp_11(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr kernel_nativeObj);

        // C++:  void cv::sepFilter2D(Mat src, Mat& dst, int ddepth, Mat kernelX, Mat kernelY, Point anchor = Point(-1,-1), double delta = 0, int borderType = BORDER_DEFAULT)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_sepFilter2D_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, int ddepth, IntPtr kernelX_nativeObj, IntPtr kernelY_nativeObj, double anchor_x, double anchor_y, double delta, int borderType);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_sepFilter2D_11(IntPtr src_nativeObj, IntPtr dst_nativeObj, int ddepth, IntPtr kernelX_nativeObj, IntPtr kernelY_nativeObj, double anchor_x, double anchor_y, double delta);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_sepFilter2D_12(IntPtr src_nativeObj, IntPtr dst_nativeObj, int ddepth, IntPtr kernelX_nativeObj, IntPtr kernelY_nativeObj, double anchor_x, double anchor_y);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_sepFilter2D_13(IntPtr src_nativeObj, IntPtr dst_nativeObj, int ddepth, IntPtr kernelX_nativeObj, IntPtr kernelY_nativeObj);

        // C++:  void cv::Sobel(Mat src, Mat& dst, int ddepth, int dx, int dy, int ksize = 3, double scale = 1, double delta = 0, int borderType = BORDER_DEFAULT)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_Sobel_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, int ddepth, int dx, int dy, int ksize, double scale, double delta, int borderType);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_Sobel_11(IntPtr src_nativeObj, IntPtr dst_nativeObj, int ddepth, int dx, int dy, int ksize, double scale, double delta);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_Sobel_12(IntPtr src_nativeObj, IntPtr dst_nativeObj, int ddepth, int dx, int dy, int ksize, double scale);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_Sobel_13(IntPtr src_nativeObj, IntPtr dst_nativeObj, int ddepth, int dx, int dy, int ksize);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_Sobel_14(IntPtr src_nativeObj, IntPtr dst_nativeObj, int ddepth, int dx, int dy);

        // C++:  void cv::spatialGradient(Mat src, Mat& dx, Mat& dy, int ksize = 3, int borderType = BORDER_DEFAULT)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_spatialGradient_10(IntPtr src_nativeObj, IntPtr dx_nativeObj, IntPtr dy_nativeObj, int ksize, int borderType);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_spatialGradient_11(IntPtr src_nativeObj, IntPtr dx_nativeObj, IntPtr dy_nativeObj, int ksize);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_spatialGradient_12(IntPtr src_nativeObj, IntPtr dx_nativeObj, IntPtr dy_nativeObj);

        // C++:  void cv::Scharr(Mat src, Mat& dst, int ddepth, int dx, int dy, double scale = 1, double delta = 0, int borderType = BORDER_DEFAULT)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_Scharr_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, int ddepth, int dx, int dy, double scale, double delta, int borderType);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_Scharr_11(IntPtr src_nativeObj, IntPtr dst_nativeObj, int ddepth, int dx, int dy, double scale, double delta);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_Scharr_12(IntPtr src_nativeObj, IntPtr dst_nativeObj, int ddepth, int dx, int dy, double scale);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_Scharr_13(IntPtr src_nativeObj, IntPtr dst_nativeObj, int ddepth, int dx, int dy);

        // C++:  void cv::Laplacian(Mat src, Mat& dst, int ddepth, int ksize = 1, double scale = 1, double delta = 0, int borderType = BORDER_DEFAULT)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_Laplacian_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, int ddepth, int ksize, double scale, double delta, int borderType);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_Laplacian_11(IntPtr src_nativeObj, IntPtr dst_nativeObj, int ddepth, int ksize, double scale, double delta);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_Laplacian_12(IntPtr src_nativeObj, IntPtr dst_nativeObj, int ddepth, int ksize, double scale);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_Laplacian_13(IntPtr src_nativeObj, IntPtr dst_nativeObj, int ddepth, int ksize);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_Laplacian_14(IntPtr src_nativeObj, IntPtr dst_nativeObj, int ddepth);

        // C++:  void cv::Canny(Mat image, Mat& edges, double threshold1, double threshold2, int apertureSize = 3, bool L2gradient = false)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_Canny_10(IntPtr image_nativeObj, IntPtr edges_nativeObj, double threshold1, double threshold2, int apertureSize, [MarshalAs(UnmanagedType.U1)] bool L2gradient);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_Canny_11(IntPtr image_nativeObj, IntPtr edges_nativeObj, double threshold1, double threshold2, int apertureSize);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_Canny_12(IntPtr image_nativeObj, IntPtr edges_nativeObj, double threshold1, double threshold2);

        // C++:  void cv::Canny(Mat dx, Mat dy, Mat& edges, double threshold1, double threshold2, bool L2gradient = false)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_Canny_13(IntPtr dx_nativeObj, IntPtr dy_nativeObj, IntPtr edges_nativeObj, double threshold1, double threshold2, [MarshalAs(UnmanagedType.U1)] bool L2gradient);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_Canny_14(IntPtr dx_nativeObj, IntPtr dy_nativeObj, IntPtr edges_nativeObj, double threshold1, double threshold2);

        // C++:  void cv::cornerMinEigenVal(Mat src, Mat& dst, int blockSize, int ksize = 3, int borderType = BORDER_DEFAULT)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_cornerMinEigenVal_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, int blockSize, int ksize, int borderType);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_cornerMinEigenVal_11(IntPtr src_nativeObj, IntPtr dst_nativeObj, int blockSize, int ksize);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_cornerMinEigenVal_12(IntPtr src_nativeObj, IntPtr dst_nativeObj, int blockSize);

        // C++:  void cv::cornerHarris(Mat src, Mat& dst, int blockSize, int ksize, double k, int borderType = BORDER_DEFAULT)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_cornerHarris_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, int blockSize, int ksize, double k, int borderType);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_cornerHarris_11(IntPtr src_nativeObj, IntPtr dst_nativeObj, int blockSize, int ksize, double k);

        // C++:  void cv::cornerEigenValsAndVecs(Mat src, Mat& dst, int blockSize, int ksize, int borderType = BORDER_DEFAULT)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_cornerEigenValsAndVecs_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, int blockSize, int ksize, int borderType);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_cornerEigenValsAndVecs_11(IntPtr src_nativeObj, IntPtr dst_nativeObj, int blockSize, int ksize);

        // C++:  void cv::preCornerDetect(Mat src, Mat& dst, int ksize, int borderType = BORDER_DEFAULT)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_preCornerDetect_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, int ksize, int borderType);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_preCornerDetect_11(IntPtr src_nativeObj, IntPtr dst_nativeObj, int ksize);

        // C++:  void cv::cornerSubPix(Mat image, Mat& corners, Size winSize, Size zeroZone, TermCriteria criteria)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_cornerSubPix_10(IntPtr image_nativeObj, IntPtr corners_nativeObj, double winSize_width, double winSize_height, double zeroZone_width, double zeroZone_height, int criteria_type, int criteria_maxCount, double criteria_epsilon);

        // C++:  void cv::HoughLines(Mat image, Mat& lines, double rho, double theta, int threshold, double srn = 0, double stn = 0, double min_theta = 0, double max_theta = CV_PI, bool use_edgeval = false)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_HoughLines_10(IntPtr image_nativeObj, IntPtr lines_nativeObj, double rho, double theta, int threshold, double srn, double stn, double min_theta, double max_theta, [MarshalAs(UnmanagedType.U1)] bool use_edgeval);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_HoughLines_11(IntPtr image_nativeObj, IntPtr lines_nativeObj, double rho, double theta, int threshold, double srn, double stn, double min_theta, double max_theta);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_HoughLines_12(IntPtr image_nativeObj, IntPtr lines_nativeObj, double rho, double theta, int threshold, double srn, double stn, double min_theta);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_HoughLines_13(IntPtr image_nativeObj, IntPtr lines_nativeObj, double rho, double theta, int threshold, double srn, double stn);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_HoughLines_14(IntPtr image_nativeObj, IntPtr lines_nativeObj, double rho, double theta, int threshold, double srn);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_HoughLines_15(IntPtr image_nativeObj, IntPtr lines_nativeObj, double rho, double theta, int threshold);

        // C++:  void cv::HoughLinesP(Mat image, Mat& lines, double rho, double theta, int threshold, double minLineLength = 0, double maxLineGap = 0)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_HoughLinesP_10(IntPtr image_nativeObj, IntPtr lines_nativeObj, double rho, double theta, int threshold, double minLineLength, double maxLineGap);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_HoughLinesP_11(IntPtr image_nativeObj, IntPtr lines_nativeObj, double rho, double theta, int threshold, double minLineLength);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_HoughLinesP_12(IntPtr image_nativeObj, IntPtr lines_nativeObj, double rho, double theta, int threshold);

        // C++:  void cv::HoughLinesPointSet(Mat point, Mat& lines, int lines_max, int threshold, double min_rho, double max_rho, double rho_step, double min_theta, double max_theta, double theta_step)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_HoughLinesPointSet_10(IntPtr point_nativeObj, IntPtr lines_nativeObj, int lines_max, int threshold, double min_rho, double max_rho, double rho_step, double min_theta, double max_theta, double theta_step);

        // C++:  void cv::HoughCircles(Mat image, Mat& circles, int method, double dp, double minDist, double param1 = 100, double param2 = 100, int minRadius = 0, int maxRadius = 0)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_HoughCircles_10(IntPtr image_nativeObj, IntPtr circles_nativeObj, int method, double dp, double minDist, double param1, double param2, int minRadius, int maxRadius);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_HoughCircles_11(IntPtr image_nativeObj, IntPtr circles_nativeObj, int method, double dp, double minDist, double param1, double param2, int minRadius);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_HoughCircles_12(IntPtr image_nativeObj, IntPtr circles_nativeObj, int method, double dp, double minDist, double param1, double param2);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_HoughCircles_13(IntPtr image_nativeObj, IntPtr circles_nativeObj, int method, double dp, double minDist, double param1);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_HoughCircles_14(IntPtr image_nativeObj, IntPtr circles_nativeObj, int method, double dp, double minDist);

        // C++:  void cv::erode(Mat src, Mat& dst, Mat kernel, Point anchor = Point(-1,-1), int iterations = 1, int borderType = BORDER_CONSTANT, Scalar borderValue = morphologyDefaultBorderValue())
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_erode_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr kernel_nativeObj, double anchor_x, double anchor_y, int iterations, int borderType, double borderValue_val0, double borderValue_val1, double borderValue_val2, double borderValue_val3);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_erode_11(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr kernel_nativeObj, double anchor_x, double anchor_y, int iterations, int borderType);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_erode_12(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr kernel_nativeObj, double anchor_x, double anchor_y, int iterations);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_erode_13(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr kernel_nativeObj, double anchor_x, double anchor_y);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_erode_14(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr kernel_nativeObj);

        // C++:  void cv::dilate(Mat src, Mat& dst, Mat kernel, Point anchor = Point(-1,-1), int iterations = 1, int borderType = BORDER_CONSTANT, Scalar borderValue = morphologyDefaultBorderValue())
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_dilate_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr kernel_nativeObj, double anchor_x, double anchor_y, int iterations, int borderType, double borderValue_val0, double borderValue_val1, double borderValue_val2, double borderValue_val3);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_dilate_11(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr kernel_nativeObj, double anchor_x, double anchor_y, int iterations, int borderType);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_dilate_12(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr kernel_nativeObj, double anchor_x, double anchor_y, int iterations);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_dilate_13(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr kernel_nativeObj, double anchor_x, double anchor_y);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_dilate_14(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr kernel_nativeObj);

        // C++:  void cv::morphologyEx(Mat src, Mat& dst, int op, Mat kernel, Point anchor = Point(-1,-1), int iterations = 1, int borderType = BORDER_CONSTANT, Scalar borderValue = morphologyDefaultBorderValue())
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_morphologyEx_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, int op, IntPtr kernel_nativeObj, double anchor_x, double anchor_y, int iterations, int borderType, double borderValue_val0, double borderValue_val1, double borderValue_val2, double borderValue_val3);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_morphologyEx_11(IntPtr src_nativeObj, IntPtr dst_nativeObj, int op, IntPtr kernel_nativeObj, double anchor_x, double anchor_y, int iterations, int borderType);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_morphologyEx_12(IntPtr src_nativeObj, IntPtr dst_nativeObj, int op, IntPtr kernel_nativeObj, double anchor_x, double anchor_y, int iterations);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_morphologyEx_13(IntPtr src_nativeObj, IntPtr dst_nativeObj, int op, IntPtr kernel_nativeObj, double anchor_x, double anchor_y);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_morphologyEx_14(IntPtr src_nativeObj, IntPtr dst_nativeObj, int op, IntPtr kernel_nativeObj);

        // C++:  void cv::resize(Mat src, Mat& dst, Size dsize, double fx = 0, double fy = 0, int interpolation = INTER_LINEAR)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_resize_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, double dsize_width, double dsize_height, double fx, double fy, int interpolation);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_resize_11(IntPtr src_nativeObj, IntPtr dst_nativeObj, double dsize_width, double dsize_height, double fx, double fy);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_resize_12(IntPtr src_nativeObj, IntPtr dst_nativeObj, double dsize_width, double dsize_height, double fx);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_resize_13(IntPtr src_nativeObj, IntPtr dst_nativeObj, double dsize_width, double dsize_height);

        // C++:  void cv::warpAffine(Mat src, Mat& dst, Mat M, Size dsize, int flags = INTER_LINEAR, int borderMode = BORDER_CONSTANT, Scalar borderValue = Scalar(), AlgorithmHint hint = cv::ALGO_HINT_DEFAULT)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_warpAffine_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr M_nativeObj, double dsize_width, double dsize_height, int flags, int borderMode, double borderValue_val0, double borderValue_val1, double borderValue_val2, double borderValue_val3, int hint);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_warpAffine_11(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr M_nativeObj, double dsize_width, double dsize_height, int flags, int borderMode, double borderValue_val0, double borderValue_val1, double borderValue_val2, double borderValue_val3);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_warpAffine_12(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr M_nativeObj, double dsize_width, double dsize_height, int flags, int borderMode);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_warpAffine_13(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr M_nativeObj, double dsize_width, double dsize_height, int flags);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_warpAffine_14(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr M_nativeObj, double dsize_width, double dsize_height);

        // C++:  void cv::warpPerspective(Mat src, Mat& dst, Mat M, Size dsize, int flags = INTER_LINEAR, int borderMode = BORDER_CONSTANT, Scalar borderValue = Scalar(), AlgorithmHint hint = cv::ALGO_HINT_DEFAULT)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_warpPerspective_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr M_nativeObj, double dsize_width, double dsize_height, int flags, int borderMode, double borderValue_val0, double borderValue_val1, double borderValue_val2, double borderValue_val3, int hint);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_warpPerspective_11(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr M_nativeObj, double dsize_width, double dsize_height, int flags, int borderMode, double borderValue_val0, double borderValue_val1, double borderValue_val2, double borderValue_val3);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_warpPerspective_12(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr M_nativeObj, double dsize_width, double dsize_height, int flags, int borderMode);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_warpPerspective_13(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr M_nativeObj, double dsize_width, double dsize_height, int flags);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_warpPerspective_14(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr M_nativeObj, double dsize_width, double dsize_height);

        // C++:  void cv::remap(Mat src, Mat& dst, Mat map1, Mat map2, int interpolation, int borderMode = BORDER_CONSTANT, Scalar borderValue = Scalar(), AlgorithmHint hint = cv::ALGO_HINT_DEFAULT)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_remap_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr map1_nativeObj, IntPtr map2_nativeObj, int interpolation, int borderMode, double borderValue_val0, double borderValue_val1, double borderValue_val2, double borderValue_val3, int hint);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_remap_11(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr map1_nativeObj, IntPtr map2_nativeObj, int interpolation, int borderMode, double borderValue_val0, double borderValue_val1, double borderValue_val2, double borderValue_val3);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_remap_12(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr map1_nativeObj, IntPtr map2_nativeObj, int interpolation, int borderMode);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_remap_13(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr map1_nativeObj, IntPtr map2_nativeObj, int interpolation);

        // C++:  void cv::convertMaps(Mat map1, Mat map2, Mat& dstmap1, Mat& dstmap2, int dstmap1type, bool nninterpolation = false)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_convertMaps_10(IntPtr map1_nativeObj, IntPtr map2_nativeObj, IntPtr dstmap1_nativeObj, IntPtr dstmap2_nativeObj, int dstmap1type, [MarshalAs(UnmanagedType.U1)] bool nninterpolation);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_convertMaps_11(IntPtr map1_nativeObj, IntPtr map2_nativeObj, IntPtr dstmap1_nativeObj, IntPtr dstmap2_nativeObj, int dstmap1type);

        // C++:  void cv::undistort(Mat src, Mat& dst, Mat cameraMatrix, Mat distCoeffs, Mat newCameraMatrix = Mat())
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_undistort_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr newCameraMatrix_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_undistort_11(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj);

        // C++:  void cv::initUndistortRectifyMap(Mat cameraMatrix, Mat distCoeffs, Mat R, Mat newCameraMatrix, Size size, int m1type, Mat& map1, Mat& map2)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_initUndistortRectifyMap_10(IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr R_nativeObj, IntPtr newCameraMatrix_nativeObj, double size_width, double size_height, int m1type, IntPtr map1_nativeObj, IntPtr map2_nativeObj);

        // C++:  void cv::initInverseRectificationMap(Mat cameraMatrix, Mat distCoeffs, Mat R, Mat newCameraMatrix, Size size, int m1type, Mat& map1, Mat& map2)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_initInverseRectificationMap_10(IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr R_nativeObj, IntPtr newCameraMatrix_nativeObj, double size_width, double size_height, int m1type, IntPtr map1_nativeObj, IntPtr map2_nativeObj);

        // C++:  void cv::fisheye::initUndistortRectifyMap(Mat K, Mat D, Mat R, Mat P, Size size, int m1type, Mat& map1, Mat& map2)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_fisheye_1initUndistortRectifyMap_10(IntPtr K_nativeObj, IntPtr D_nativeObj, IntPtr R_nativeObj, IntPtr P_nativeObj, double size_width, double size_height, int m1type, IntPtr map1_nativeObj, IntPtr map2_nativeObj);

        // C++:  void cv::fisheye::undistortImage(Mat distorted, Mat& undistorted, Mat K, Mat D, Mat Knew = cv::Mat(), Size new_size = Size())
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_fisheye_1undistortImage_10(IntPtr distorted_nativeObj, IntPtr undistorted_nativeObj, IntPtr K_nativeObj, IntPtr D_nativeObj, IntPtr Knew_nativeObj, double new_size_width, double new_size_height);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_fisheye_1undistortImage_11(IntPtr distorted_nativeObj, IntPtr undistorted_nativeObj, IntPtr K_nativeObj, IntPtr D_nativeObj, IntPtr Knew_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_fisheye_1undistortImage_12(IntPtr distorted_nativeObj, IntPtr undistorted_nativeObj, IntPtr K_nativeObj, IntPtr D_nativeObj);

        // C++:  void cv::getRectSubPix(Mat image, Size patchSize, Point2f center, Mat& patch, int patchType = -1)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_getRectSubPix_10(IntPtr image_nativeObj, double patchSize_width, double patchSize_height, double center_x, double center_y, IntPtr patch_nativeObj, int patchType);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_getRectSubPix_11(IntPtr image_nativeObj, double patchSize_width, double patchSize_height, double center_x, double center_y, IntPtr patch_nativeObj);

        // C++:  void cv::warpPolar(Mat src, Mat& dst, Size dsize, Point2f center, double maxRadius, int flags)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_warpPolar_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, double dsize_width, double dsize_height, double center_x, double center_y, double maxRadius, int flags);

        // C++:  void cv::integral(Mat src, Mat& sum, Mat& sqsum, Mat& tilted, int sdepth = -1, int sqdepth = -1)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_integral3_10(IntPtr src_nativeObj, IntPtr sum_nativeObj, IntPtr sqsum_nativeObj, IntPtr tilted_nativeObj, int sdepth, int sqdepth);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_integral3_11(IntPtr src_nativeObj, IntPtr sum_nativeObj, IntPtr sqsum_nativeObj, IntPtr tilted_nativeObj, int sdepth);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_integral3_12(IntPtr src_nativeObj, IntPtr sum_nativeObj, IntPtr sqsum_nativeObj, IntPtr tilted_nativeObj);

        // C++:  void cv::integral(Mat src, Mat& sum, int sdepth = -1)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_integral_10(IntPtr src_nativeObj, IntPtr sum_nativeObj, int sdepth);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_integral_11(IntPtr src_nativeObj, IntPtr sum_nativeObj);

        // C++:  void cv::integral(Mat src, Mat& sum, Mat& sqsum, int sdepth = -1, int sqdepth = -1)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_integral2_10(IntPtr src_nativeObj, IntPtr sum_nativeObj, IntPtr sqsum_nativeObj, int sdepth, int sqdepth);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_integral2_11(IntPtr src_nativeObj, IntPtr sum_nativeObj, IntPtr sqsum_nativeObj, int sdepth);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_integral2_12(IntPtr src_nativeObj, IntPtr sum_nativeObj, IntPtr sqsum_nativeObj);

        // C++:  void cv::accumulate(Mat src, Mat& dst, Mat mask = Mat())
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_accumulate_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr mask_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_accumulate_11(IntPtr src_nativeObj, IntPtr dst_nativeObj);

        // C++:  void cv::accumulateSquare(Mat src, Mat& dst, Mat mask = Mat())
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_accumulateSquare_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr mask_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_accumulateSquare_11(IntPtr src_nativeObj, IntPtr dst_nativeObj);

        // C++:  void cv::accumulateProduct(Mat src1, Mat src2, Mat& dst, Mat mask = Mat())
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_accumulateProduct_10(IntPtr src1_nativeObj, IntPtr src2_nativeObj, IntPtr dst_nativeObj, IntPtr mask_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_accumulateProduct_11(IntPtr src1_nativeObj, IntPtr src2_nativeObj, IntPtr dst_nativeObj);

        // C++:  void cv::accumulateWeighted(Mat src, Mat& dst, double alpha, Mat mask = Mat())
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_accumulateWeighted_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, double alpha, IntPtr mask_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_accumulateWeighted_11(IntPtr src_nativeObj, IntPtr dst_nativeObj, double alpha);

        // C++:  Point2d cv::phaseCorrelate(Mat src1, Mat src2, Mat window = Mat(), double* response = 0)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_phaseCorrelate_10(IntPtr src1_nativeObj, IntPtr src2_nativeObj, IntPtr window_nativeObj, double[] response_out, double[] retVal);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_phaseCorrelate_11(IntPtr src1_nativeObj, IntPtr src2_nativeObj, IntPtr window_nativeObj, double[] retVal);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_phaseCorrelate_12(IntPtr src1_nativeObj, IntPtr src2_nativeObj, double[] retVal);

        // C++:  Point2d cv::phaseCorrelateIterative(Mat src1, Mat src2, int L2size = 7, int maxIters = 10)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_phaseCorrelateIterative_10(IntPtr src1_nativeObj, IntPtr src2_nativeObj, int L2size, int maxIters, double[] retVal);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_phaseCorrelateIterative_11(IntPtr src1_nativeObj, IntPtr src2_nativeObj, int L2size, double[] retVal);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_phaseCorrelateIterative_12(IntPtr src1_nativeObj, IntPtr src2_nativeObj, double[] retVal);

        // C++:  void cv::createHanningWindow(Mat& dst, Size winSize, int type)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_createHanningWindow_10(IntPtr dst_nativeObj, double winSize_width, double winSize_height, int type);

        // C++:  double cv::threshold(Mat src, Mat& dst, double thresh, double maxval, int type)
        [DllImport(LIBNAME)]
        private static extern double imgproc_Imgproc_threshold_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, double thresh, double maxval, int type);

        // C++:  double cv::thresholdWithMask(Mat src, Mat& dst, Mat mask, double thresh, double maxval, int type)
        [DllImport(LIBNAME)]
        private static extern double imgproc_Imgproc_thresholdWithMask_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr mask_nativeObj, double thresh, double maxval, int type);

        // C++:  void cv::adaptiveThreshold(Mat src, Mat& dst, double maxValue, int adaptiveMethod, int thresholdType, int blockSize, double C)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_adaptiveThreshold_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, double maxValue, int adaptiveMethod, int thresholdType, int blockSize, double C);

        // C++:  void cv::pyrDown(Mat src, Mat& dst, Size dstsize = Size(), int borderType = BORDER_DEFAULT)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_pyrDown_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, double dstsize_width, double dstsize_height, int borderType);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_pyrDown_11(IntPtr src_nativeObj, IntPtr dst_nativeObj, double dstsize_width, double dstsize_height);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_pyrDown_12(IntPtr src_nativeObj, IntPtr dst_nativeObj);

        // C++:  void cv::pyrUp(Mat src, Mat& dst, Size dstsize = Size(), int borderType = BORDER_DEFAULT)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_pyrUp_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, double dstsize_width, double dstsize_height, int borderType);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_pyrUp_11(IntPtr src_nativeObj, IntPtr dst_nativeObj, double dstsize_width, double dstsize_height);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_pyrUp_12(IntPtr src_nativeObj, IntPtr dst_nativeObj);

        // C++:  void cv::calcHist(vector_Mat images, vector_int channels, Mat mask, Mat& hist, vector_int histSize, vector_float ranges, bool accumulate = false)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_calcHist_10(IntPtr images_mat_nativeObj, IntPtr channels_mat_nativeObj, IntPtr mask_nativeObj, IntPtr hist_nativeObj, IntPtr histSize_mat_nativeObj, IntPtr ranges_mat_nativeObj, [MarshalAs(UnmanagedType.U1)] bool accumulate);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_calcHist_11(IntPtr images_mat_nativeObj, IntPtr channels_mat_nativeObj, IntPtr mask_nativeObj, IntPtr hist_nativeObj, IntPtr histSize_mat_nativeObj, IntPtr ranges_mat_nativeObj);

        // C++:  void cv::calcBackProject(vector_Mat images, vector_int channels, Mat hist, Mat& dst, vector_float ranges, double scale)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_calcBackProject_10(IntPtr images_mat_nativeObj, IntPtr channels_mat_nativeObj, IntPtr hist_nativeObj, IntPtr dst_nativeObj, IntPtr ranges_mat_nativeObj, double scale);

        // C++:  double cv::compareHist(Mat H1, Mat H2, int method)
        [DllImport(LIBNAME)]
        private static extern double imgproc_Imgproc_compareHist_10(IntPtr H1_nativeObj, IntPtr H2_nativeObj, int method);

        // C++:  void cv::equalizeHist(Mat src, Mat& dst)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_equalizeHist_10(IntPtr src_nativeObj, IntPtr dst_nativeObj);

        // C++:  Ptr_CLAHE cv::createCLAHE(double clipLimit = 40.0, Size tileGridSize = Size(8, 8))
        [DllImport(LIBNAME)]
        private static extern IntPtr imgproc_Imgproc_createCLAHE_10(double clipLimit, double tileGridSize_width, double tileGridSize_height);
        [DllImport(LIBNAME)]
        private static extern IntPtr imgproc_Imgproc_createCLAHE_11(double clipLimit);
        [DllImport(LIBNAME)]
        private static extern IntPtr imgproc_Imgproc_createCLAHE_12();

        // C++:  float cv::wrapperEMD(Mat signature1, Mat signature2, int distType, Mat cost = Mat(), Ptr_float& lowerBound = Ptr<float>(), Mat& flow = Mat())
        [DllImport(LIBNAME)]
        private static extern float imgproc_Imgproc_EMD_10(IntPtr signature1_nativeObj, IntPtr signature2_nativeObj, int distType, IntPtr cost_nativeObj, IntPtr flow_nativeObj);
        [DllImport(LIBNAME)]
        private static extern float imgproc_Imgproc_EMD_11(IntPtr signature1_nativeObj, IntPtr signature2_nativeObj, int distType, IntPtr cost_nativeObj);
        [DllImport(LIBNAME)]
        private static extern float imgproc_Imgproc_EMD_13(IntPtr signature1_nativeObj, IntPtr signature2_nativeObj, int distType);

        // C++:  void cv::watershed(Mat image, Mat& markers)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_watershed_10(IntPtr image_nativeObj, IntPtr markers_nativeObj);

        // C++:  void cv::pyrMeanShiftFiltering(Mat src, Mat& dst, double sp, double sr, int maxLevel = 1, TermCriteria termcrit = TermCriteria(TermCriteria::MAX_ITER+TermCriteria::EPS,5,1))
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_pyrMeanShiftFiltering_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, double sp, double sr, int maxLevel, int termcrit_type, int termcrit_maxCount, double termcrit_epsilon);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_pyrMeanShiftFiltering_11(IntPtr src_nativeObj, IntPtr dst_nativeObj, double sp, double sr, int maxLevel);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_pyrMeanShiftFiltering_12(IntPtr src_nativeObj, IntPtr dst_nativeObj, double sp, double sr);

        // C++:  void cv::grabCut(Mat img, Mat& mask, Rect rect, Mat& bgdModel, Mat& fgdModel, int iterCount, int mode = GC_EVAL)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_grabCut_10(IntPtr img_nativeObj, IntPtr mask_nativeObj, int rect_x, int rect_y, int rect_width, int rect_height, IntPtr bgdModel_nativeObj, IntPtr fgdModel_nativeObj, int iterCount, int mode);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_grabCut_11(IntPtr img_nativeObj, IntPtr mask_nativeObj, int rect_x, int rect_y, int rect_width, int rect_height, IntPtr bgdModel_nativeObj, IntPtr fgdModel_nativeObj, int iterCount);

        // C++:  void cv::distanceTransform(Mat src, Mat& dst, Mat& labels, int distanceType, int maskSize, int labelType = DIST_LABEL_CCOMP)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_distanceTransformWithLabels_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr labels_nativeObj, int distanceType, int maskSize, int labelType);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_distanceTransformWithLabels_11(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr labels_nativeObj, int distanceType, int maskSize);

        // C++:  void cv::distanceTransform(Mat src, Mat& dst, int distanceType, int maskSize, int dstType = CV_32F)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_distanceTransform_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, int distanceType, int maskSize, int dstType);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_distanceTransform_11(IntPtr src_nativeObj, IntPtr dst_nativeObj, int distanceType, int maskSize);

        // C++:  int cv::floodFill(Mat& image, Mat& mask, Point seedPoint, Scalar newVal, Rect* rect = 0, Scalar loDiff = Scalar(), Scalar upDiff = Scalar(), int flags = 4)
        [DllImport(LIBNAME)]
        private static extern int imgproc_Imgproc_floodFill_10(IntPtr image_nativeObj, IntPtr mask_nativeObj, double seedPoint_x, double seedPoint_y, double newVal_val0, double newVal_val1, double newVal_val2, double newVal_val3, double[] rect_out, double loDiff_val0, double loDiff_val1, double loDiff_val2, double loDiff_val3, double upDiff_val0, double upDiff_val1, double upDiff_val2, double upDiff_val3, int flags);
        [DllImport(LIBNAME)]
        private static extern int imgproc_Imgproc_floodFill_11(IntPtr image_nativeObj, IntPtr mask_nativeObj, double seedPoint_x, double seedPoint_y, double newVal_val0, double newVal_val1, double newVal_val2, double newVal_val3, double[] rect_out, double loDiff_val0, double loDiff_val1, double loDiff_val2, double loDiff_val3, double upDiff_val0, double upDiff_val1, double upDiff_val2, double upDiff_val3);
        [DllImport(LIBNAME)]
        private static extern int imgproc_Imgproc_floodFill_12(IntPtr image_nativeObj, IntPtr mask_nativeObj, double seedPoint_x, double seedPoint_y, double newVal_val0, double newVal_val1, double newVal_val2, double newVal_val3, double[] rect_out, double loDiff_val0, double loDiff_val1, double loDiff_val2, double loDiff_val3);
        [DllImport(LIBNAME)]
        private static extern int imgproc_Imgproc_floodFill_13(IntPtr image_nativeObj, IntPtr mask_nativeObj, double seedPoint_x, double seedPoint_y, double newVal_val0, double newVal_val1, double newVal_val2, double newVal_val3, double[] rect_out);
        [DllImport(LIBNAME)]
        private static extern int imgproc_Imgproc_floodFill_14(IntPtr image_nativeObj, IntPtr mask_nativeObj, double seedPoint_x, double seedPoint_y, double newVal_val0, double newVal_val1, double newVal_val2, double newVal_val3);

        // C++:  void cv::blendLinear(Mat src1, Mat src2, Mat weights1, Mat weights2, Mat& dst)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_blendLinear_10(IntPtr src1_nativeObj, IntPtr src2_nativeObj, IntPtr weights1_nativeObj, IntPtr weights2_nativeObj, IntPtr dst_nativeObj);

        // C++:  void cv::alphaComposite(Mat overlay, Mat background, Mat& dst, int op = ALPHA_COMPOSITE_OVER, bool premultiplied = false)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_alphaComposite_10(IntPtr overlay_nativeObj, IntPtr background_nativeObj, IntPtr dst_nativeObj, int op, [MarshalAs(UnmanagedType.U1)] bool premultiplied);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_alphaComposite_11(IntPtr overlay_nativeObj, IntPtr background_nativeObj, IntPtr dst_nativeObj, int op);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_alphaComposite_12(IntPtr overlay_nativeObj, IntPtr background_nativeObj, IntPtr dst_nativeObj);

        // C++:  void cv::cvtColor(Mat src, Mat& dst, int code, int dstCn = 0, AlgorithmHint hint = cv::ALGO_HINT_DEFAULT)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_cvtColor_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, int code, int dstCn, int hint);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_cvtColor_11(IntPtr src_nativeObj, IntPtr dst_nativeObj, int code, int dstCn);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_cvtColor_12(IntPtr src_nativeObj, IntPtr dst_nativeObj, int code);

        // C++:  void cv::cvtColorTwoPlane(Mat src1, Mat src2, Mat& dst, int code, AlgorithmHint hint = cv::ALGO_HINT_DEFAULT)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_cvtColorTwoPlane_10(IntPtr src1_nativeObj, IntPtr src2_nativeObj, IntPtr dst_nativeObj, int code, int hint);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_cvtColorTwoPlane_11(IntPtr src1_nativeObj, IntPtr src2_nativeObj, IntPtr dst_nativeObj, int code);

        // C++:  void cv::demosaicing(Mat src, Mat& dst, int code, int dstCn = 0)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_demosaicing_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, int code, int dstCn);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_demosaicing_11(IntPtr src_nativeObj, IntPtr dst_nativeObj, int code);

        // C++:  void cv::matchTemplate(Mat image, Mat templ, Mat& result, int method, Mat mask = Mat())
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_matchTemplate_10(IntPtr image_nativeObj, IntPtr templ_nativeObj, IntPtr result_nativeObj, int method, IntPtr mask_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_matchTemplate_11(IntPtr image_nativeObj, IntPtr templ_nativeObj, IntPtr result_nativeObj, int method);

        // C++:  int cv::connectedComponents(Mat image, Mat& labels, int connectivity, int ltype, int ccltype)
        [DllImport(LIBNAME)]
        private static extern int imgproc_Imgproc_connectedComponentsWithAlgorithm_10(IntPtr image_nativeObj, IntPtr labels_nativeObj, int connectivity, int ltype, int ccltype);

        // C++:  int cv::connectedComponents(Mat image, Mat& labels, int connectivity = 8, int ltype = CV_32S)
        [DllImport(LIBNAME)]
        private static extern int imgproc_Imgproc_connectedComponents_10(IntPtr image_nativeObj, IntPtr labels_nativeObj, int connectivity, int ltype);
        [DllImport(LIBNAME)]
        private static extern int imgproc_Imgproc_connectedComponents_11(IntPtr image_nativeObj, IntPtr labels_nativeObj, int connectivity);
        [DllImport(LIBNAME)]
        private static extern int imgproc_Imgproc_connectedComponents_12(IntPtr image_nativeObj, IntPtr labels_nativeObj);

        // C++:  int cv::connectedComponentsWithStats(Mat image, Mat& labels, Mat& stats, Mat& centroids, int connectivity, int ltype, int ccltype)
        [DllImport(LIBNAME)]
        private static extern int imgproc_Imgproc_connectedComponentsWithStatsWithAlgorithm_10(IntPtr image_nativeObj, IntPtr labels_nativeObj, IntPtr stats_nativeObj, IntPtr centroids_nativeObj, int connectivity, int ltype, int ccltype);

        // C++:  int cv::connectedComponentsWithStats(Mat image, Mat& labels, Mat& stats, Mat& centroids, int connectivity = 8, int ltype = CV_32S)
        [DllImport(LIBNAME)]
        private static extern int imgproc_Imgproc_connectedComponentsWithStats_10(IntPtr image_nativeObj, IntPtr labels_nativeObj, IntPtr stats_nativeObj, IntPtr centroids_nativeObj, int connectivity, int ltype);
        [DllImport(LIBNAME)]
        private static extern int imgproc_Imgproc_connectedComponentsWithStats_11(IntPtr image_nativeObj, IntPtr labels_nativeObj, IntPtr stats_nativeObj, IntPtr centroids_nativeObj, int connectivity);
        [DllImport(LIBNAME)]
        private static extern int imgproc_Imgproc_connectedComponentsWithStats_12(IntPtr image_nativeObj, IntPtr labels_nativeObj, IntPtr stats_nativeObj, IntPtr centroids_nativeObj);

        // C++:  void cv::findContours(Mat image, vector_vector_Point& contours, Mat& hierarchy, int mode, int method, Point offset = Point())
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_findContours_10(IntPtr image_nativeObj, IntPtr contours_mat_nativeObj, IntPtr hierarchy_nativeObj, int mode, int method, double offset_x, double offset_y);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_findContours_11(IntPtr image_nativeObj, IntPtr contours_mat_nativeObj, IntPtr hierarchy_nativeObj, int mode, int method);

        // C++:  void cv::findContoursLinkRuns(Mat image, vector_Mat& contours, Mat& hierarchy)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_findContoursLinkRuns_10(IntPtr image_nativeObj, IntPtr contours_mat_nativeObj, IntPtr hierarchy_nativeObj);

        // C++:  void cv::findContoursLinkRuns(Mat image, vector_Mat& contours)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_findContoursLinkRuns_11(IntPtr image_nativeObj, IntPtr contours_mat_nativeObj);

        // C++:  Ptr_GeneralizedHoughBallard cv::createGeneralizedHoughBallard()
        [DllImport(LIBNAME)]
        private static extern IntPtr imgproc_Imgproc_createGeneralizedHoughBallard_10();

        // C++:  Ptr_GeneralizedHoughGuil cv::createGeneralizedHoughGuil()
        [DllImport(LIBNAME)]
        private static extern IntPtr imgproc_Imgproc_createGeneralizedHoughGuil_10();

        // C++:  void cv::applyColorMap(Mat src, Mat& dst, int colormap)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_applyColorMap_10(IntPtr src_nativeObj, IntPtr dst_nativeObj, int colormap);

        // C++:  void cv::applyColorMap(Mat src, Mat& dst, Mat userColor)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_applyColorMap_11(IntPtr src_nativeObj, IntPtr dst_nativeObj, IntPtr userColor_nativeObj);

        // C++:  void cv::line(Mat& img, Point pt1, Point pt2, Scalar color, int thickness = 1, int lineType = LINE_8, int shift = 0)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_line_10(IntPtr img_nativeObj, double pt1_x, double pt1_y, double pt2_x, double pt2_y, double color_val0, double color_val1, double color_val2, double color_val3, int thickness, int lineType, int shift);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_line_11(IntPtr img_nativeObj, double pt1_x, double pt1_y, double pt2_x, double pt2_y, double color_val0, double color_val1, double color_val2, double color_val3, int thickness, int lineType);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_line_12(IntPtr img_nativeObj, double pt1_x, double pt1_y, double pt2_x, double pt2_y, double color_val0, double color_val1, double color_val2, double color_val3, int thickness);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_line_13(IntPtr img_nativeObj, double pt1_x, double pt1_y, double pt2_x, double pt2_y, double color_val0, double color_val1, double color_val2, double color_val3);

        // C++:  void cv::arrowedLine(Mat& img, Point pt1, Point pt2, Scalar color, int thickness = 1, int line_type = 8, int shift = 0, double tipLength = 0.1)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_arrowedLine_10(IntPtr img_nativeObj, double pt1_x, double pt1_y, double pt2_x, double pt2_y, double color_val0, double color_val1, double color_val2, double color_val3, int thickness, int line_type, int shift, double tipLength);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_arrowedLine_11(IntPtr img_nativeObj, double pt1_x, double pt1_y, double pt2_x, double pt2_y, double color_val0, double color_val1, double color_val2, double color_val3, int thickness, int line_type, int shift);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_arrowedLine_12(IntPtr img_nativeObj, double pt1_x, double pt1_y, double pt2_x, double pt2_y, double color_val0, double color_val1, double color_val2, double color_val3, int thickness, int line_type);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_arrowedLine_13(IntPtr img_nativeObj, double pt1_x, double pt1_y, double pt2_x, double pt2_y, double color_val0, double color_val1, double color_val2, double color_val3, int thickness);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_arrowedLine_14(IntPtr img_nativeObj, double pt1_x, double pt1_y, double pt2_x, double pt2_y, double color_val0, double color_val1, double color_val2, double color_val3);

        // C++:  void cv::drawFrameAxes(Mat& image, Mat cameraMatrix, Mat distCoeffs, Mat rvec, Mat tvec, float length, int thickness = 3)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_drawFrameAxes_10(IntPtr image_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj, float length, int thickness);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_drawFrameAxes_11(IntPtr image_nativeObj, IntPtr cameraMatrix_nativeObj, IntPtr distCoeffs_nativeObj, IntPtr rvec_nativeObj, IntPtr tvec_nativeObj, float length);

        // C++:  void cv::rectangle(Mat& img, Point pt1, Point pt2, Scalar color, int thickness = 1, int lineType = LINE_8, int shift = 0)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_rectangle_10(IntPtr img_nativeObj, double pt1_x, double pt1_y, double pt2_x, double pt2_y, double color_val0, double color_val1, double color_val2, double color_val3, int thickness, int lineType, int shift);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_rectangle_11(IntPtr img_nativeObj, double pt1_x, double pt1_y, double pt2_x, double pt2_y, double color_val0, double color_val1, double color_val2, double color_val3, int thickness, int lineType);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_rectangle_12(IntPtr img_nativeObj, double pt1_x, double pt1_y, double pt2_x, double pt2_y, double color_val0, double color_val1, double color_val2, double color_val3, int thickness);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_rectangle_13(IntPtr img_nativeObj, double pt1_x, double pt1_y, double pt2_x, double pt2_y, double color_val0, double color_val1, double color_val2, double color_val3);

        // C++:  void cv::rectangle(Mat& img, Rect rec, Scalar color, int thickness = 1, int lineType = LINE_8, int shift = 0)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_rectangle_14(IntPtr img_nativeObj, int rec_x, int rec_y, int rec_width, int rec_height, double color_val0, double color_val1, double color_val2, double color_val3, int thickness, int lineType, int shift);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_rectangle_15(IntPtr img_nativeObj, int rec_x, int rec_y, int rec_width, int rec_height, double color_val0, double color_val1, double color_val2, double color_val3, int thickness, int lineType);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_rectangle_16(IntPtr img_nativeObj, int rec_x, int rec_y, int rec_width, int rec_height, double color_val0, double color_val1, double color_val2, double color_val3, int thickness);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_rectangle_17(IntPtr img_nativeObj, int rec_x, int rec_y, int rec_width, int rec_height, double color_val0, double color_val1, double color_val2, double color_val3);

        // C++:  void cv::circle(Mat& img, Point center, int radius, Scalar color, int thickness = 1, int lineType = LINE_8, int shift = 0)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_circle_10(IntPtr img_nativeObj, double center_x, double center_y, int radius, double color_val0, double color_val1, double color_val2, double color_val3, int thickness, int lineType, int shift);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_circle_11(IntPtr img_nativeObj, double center_x, double center_y, int radius, double color_val0, double color_val1, double color_val2, double color_val3, int thickness, int lineType);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_circle_12(IntPtr img_nativeObj, double center_x, double center_y, int radius, double color_val0, double color_val1, double color_val2, double color_val3, int thickness);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_circle_13(IntPtr img_nativeObj, double center_x, double center_y, int radius, double color_val0, double color_val1, double color_val2, double color_val3);

        // C++:  void cv::ellipse(Mat& img, Point center, Size axes, double angle, double startAngle, double endAngle, Scalar color, int thickness = 1, int lineType = LINE_8, int shift = 0)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_ellipse_10(IntPtr img_nativeObj, double center_x, double center_y, double axes_width, double axes_height, double angle, double startAngle, double endAngle, double color_val0, double color_val1, double color_val2, double color_val3, int thickness, int lineType, int shift);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_ellipse_11(IntPtr img_nativeObj, double center_x, double center_y, double axes_width, double axes_height, double angle, double startAngle, double endAngle, double color_val0, double color_val1, double color_val2, double color_val3, int thickness, int lineType);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_ellipse_12(IntPtr img_nativeObj, double center_x, double center_y, double axes_width, double axes_height, double angle, double startAngle, double endAngle, double color_val0, double color_val1, double color_val2, double color_val3, int thickness);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_ellipse_13(IntPtr img_nativeObj, double center_x, double center_y, double axes_width, double axes_height, double angle, double startAngle, double endAngle, double color_val0, double color_val1, double color_val2, double color_val3);

        // C++:  void cv::ellipse(Mat& img, RotatedRect box, Scalar color, int thickness = 1, int lineType = LINE_8)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_ellipse_14(IntPtr img_nativeObj, double box_center_x, double box_center_y, double box_size_width, double box_size_height, double box_angle, double color_val0, double color_val1, double color_val2, double color_val3, int thickness, int lineType);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_ellipse_15(IntPtr img_nativeObj, double box_center_x, double box_center_y, double box_size_width, double box_size_height, double box_angle, double color_val0, double color_val1, double color_val2, double color_val3, int thickness);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_ellipse_16(IntPtr img_nativeObj, double box_center_x, double box_center_y, double box_size_width, double box_size_height, double box_angle, double color_val0, double color_val1, double color_val2, double color_val3);

        // C++:  void cv::drawMarker(Mat& img, Point position, Scalar color, int markerType = MARKER_CROSS, int markerSize = 20, int thickness = 1, int line_type = 8)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_drawMarker_10(IntPtr img_nativeObj, double position_x, double position_y, double color_val0, double color_val1, double color_val2, double color_val3, int markerType, int markerSize, int thickness, int line_type);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_drawMarker_11(IntPtr img_nativeObj, double position_x, double position_y, double color_val0, double color_val1, double color_val2, double color_val3, int markerType, int markerSize, int thickness);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_drawMarker_12(IntPtr img_nativeObj, double position_x, double position_y, double color_val0, double color_val1, double color_val2, double color_val3, int markerType, int markerSize);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_drawMarker_13(IntPtr img_nativeObj, double position_x, double position_y, double color_val0, double color_val1, double color_val2, double color_val3, int markerType);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_drawMarker_14(IntPtr img_nativeObj, double position_x, double position_y, double color_val0, double color_val1, double color_val2, double color_val3);

        // C++:  void cv::fillConvexPoly(Mat& img, vector_Point points, Scalar color, int lineType = LINE_8, int shift = 0)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_fillConvexPoly_10(IntPtr img_nativeObj, IntPtr points_mat_nativeObj, double color_val0, double color_val1, double color_val2, double color_val3, int lineType, int shift);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_fillConvexPoly_11(IntPtr img_nativeObj, IntPtr points_mat_nativeObj, double color_val0, double color_val1, double color_val2, double color_val3, int lineType);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_fillConvexPoly_12(IntPtr img_nativeObj, IntPtr points_mat_nativeObj, double color_val0, double color_val1, double color_val2, double color_val3);

        // C++:  void cv::fillPoly(Mat& img, vector_vector_Point pts, Scalar color, int lineType = LINE_8, int shift = 0, Point offset = Point())
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_fillPoly_10(IntPtr img_nativeObj, IntPtr pts_mat_nativeObj, double color_val0, double color_val1, double color_val2, double color_val3, int lineType, int shift, double offset_x, double offset_y);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_fillPoly_11(IntPtr img_nativeObj, IntPtr pts_mat_nativeObj, double color_val0, double color_val1, double color_val2, double color_val3, int lineType, int shift);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_fillPoly_12(IntPtr img_nativeObj, IntPtr pts_mat_nativeObj, double color_val0, double color_val1, double color_val2, double color_val3, int lineType);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_fillPoly_13(IntPtr img_nativeObj, IntPtr pts_mat_nativeObj, double color_val0, double color_val1, double color_val2, double color_val3);

        // C++:  void cv::polylines(Mat& img, vector_vector_Point pts, bool isClosed, Scalar color, int thickness = 1, int lineType = LINE_8, int shift = 0)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_polylines_10(IntPtr img_nativeObj, IntPtr pts_mat_nativeObj, [MarshalAs(UnmanagedType.U1)] bool isClosed, double color_val0, double color_val1, double color_val2, double color_val3, int thickness, int lineType, int shift);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_polylines_11(IntPtr img_nativeObj, IntPtr pts_mat_nativeObj, [MarshalAs(UnmanagedType.U1)] bool isClosed, double color_val0, double color_val1, double color_val2, double color_val3, int thickness, int lineType);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_polylines_12(IntPtr img_nativeObj, IntPtr pts_mat_nativeObj, [MarshalAs(UnmanagedType.U1)] bool isClosed, double color_val0, double color_val1, double color_val2, double color_val3, int thickness);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_polylines_13(IntPtr img_nativeObj, IntPtr pts_mat_nativeObj, [MarshalAs(UnmanagedType.U1)] bool isClosed, double color_val0, double color_val1, double color_val2, double color_val3);

        // C++:  void cv::drawContours(Mat& image, vector_vector_Point contours, int contourIdx, Scalar color, int thickness = 1, int lineType = LINE_8, Mat hierarchy = Mat(), int maxLevel = INT_MAX, Point offset = Point())
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_drawContours_10(IntPtr image_nativeObj, IntPtr contours_mat_nativeObj, int contourIdx, double color_val0, double color_val1, double color_val2, double color_val3, int thickness, int lineType, IntPtr hierarchy_nativeObj, int maxLevel, double offset_x, double offset_y);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_drawContours_11(IntPtr image_nativeObj, IntPtr contours_mat_nativeObj, int contourIdx, double color_val0, double color_val1, double color_val2, double color_val3, int thickness, int lineType, IntPtr hierarchy_nativeObj, int maxLevel);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_drawContours_12(IntPtr image_nativeObj, IntPtr contours_mat_nativeObj, int contourIdx, double color_val0, double color_val1, double color_val2, double color_val3, int thickness, int lineType, IntPtr hierarchy_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_drawContours_13(IntPtr image_nativeObj, IntPtr contours_mat_nativeObj, int contourIdx, double color_val0, double color_val1, double color_val2, double color_val3, int thickness, int lineType);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_drawContours_14(IntPtr image_nativeObj, IntPtr contours_mat_nativeObj, int contourIdx, double color_val0, double color_val1, double color_val2, double color_val3, int thickness);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_drawContours_15(IntPtr image_nativeObj, IntPtr contours_mat_nativeObj, int contourIdx, double color_val0, double color_val1, double color_val2, double color_val3);

        // C++:  bool cv::clipLine(Rect imgRect, Point& pt1, Point& pt2)
        [DllImport(LIBNAME)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool imgproc_Imgproc_clipLine_10(int imgRect_x, int imgRect_y, int imgRect_width, int imgRect_height, double pt1_x, double pt1_y, double[] pt1_out, double pt2_x, double pt2_y, double[] pt2_out);

        // C++:  void cv::ellipse2Poly(Point center, Size axes, int angle, int arcStart, int arcEnd, int delta, vector_Point& pts)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_ellipse2Poly_10(double center_x, double center_y, double axes_width, double axes_height, int angle, int arcStart, int arcEnd, int delta, IntPtr pts_mat_nativeObj);

        // C++:  void cv::putText(Mat& img, String text, Point org, int fontFace, double fontScale, Scalar color, int thickness = 1, int lineType = LINE_8, bool bottomLeftOrigin = false)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_putText_10(IntPtr img_nativeObj, string text, double org_x, double org_y, int fontFace, double fontScale, double color_val0, double color_val1, double color_val2, double color_val3, int thickness, int lineType, [MarshalAs(UnmanagedType.U1)] bool bottomLeftOrigin);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_putText_11(IntPtr img_nativeObj, string text, double org_x, double org_y, int fontFace, double fontScale, double color_val0, double color_val1, double color_val2, double color_val3, int thickness, int lineType);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_putText_12(IntPtr img_nativeObj, string text, double org_x, double org_y, int fontFace, double fontScale, double color_val0, double color_val1, double color_val2, double color_val3, int thickness);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_putText_13(IntPtr img_nativeObj, string text, double org_x, double org_y, int fontFace, double fontScale, double color_val0, double color_val1, double color_val2, double color_val3);

        // C++:  double cv::getFontScaleFromHeight(int fontFace, int pixelHeight, int thickness = 1)
        [DllImport(LIBNAME)]
        private static extern double imgproc_Imgproc_getFontScaleFromHeight_10(int fontFace, int pixelHeight, int thickness);
        [DllImport(LIBNAME)]
        private static extern double imgproc_Imgproc_getFontScaleFromHeight_11(int fontFace, int pixelHeight);

        // C++:  Point cv::putText(Mat& img, String text, Point org, Scalar color, FontFace fface, int size, int weight = 0, PutTextFlags flags = PUT_TEXT_ALIGN_LEFT, Range wrap = Range())
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_putText_14(IntPtr img_nativeObj, string text, double org_x, double org_y, double color_val0, double color_val1, double color_val2, double color_val3, IntPtr fface_nativeObj, int size, int weight, int flags, int wrap_start, int wrap_end, double[] retVal);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_putText_15(IntPtr img_nativeObj, string text, double org_x, double org_y, double color_val0, double color_val1, double color_val2, double color_val3, IntPtr fface_nativeObj, int size, int weight, int flags, double[] retVal);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_putText_16(IntPtr img_nativeObj, string text, double org_x, double org_y, double color_val0, double color_val1, double color_val2, double color_val3, IntPtr fface_nativeObj, int size, int weight, double[] retVal);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_putText_17(IntPtr img_nativeObj, string text, double org_x, double org_y, double color_val0, double color_val1, double color_val2, double color_val3, IntPtr fface_nativeObj, int size, double[] retVal);

        // C++:  void cv::HoughLinesWithAccumulator(Mat image, Mat& lines, double rho, double theta, int threshold, double srn = 0, double stn = 0, double min_theta = 0, double max_theta = CV_PI, bool use_edgeval = false)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_HoughLinesWithAccumulator_10(IntPtr image_nativeObj, IntPtr lines_nativeObj, double rho, double theta, int threshold, double srn, double stn, double min_theta, double max_theta, [MarshalAs(UnmanagedType.U1)] bool use_edgeval);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_HoughLinesWithAccumulator_11(IntPtr image_nativeObj, IntPtr lines_nativeObj, double rho, double theta, int threshold, double srn, double stn, double min_theta, double max_theta);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_HoughLinesWithAccumulator_12(IntPtr image_nativeObj, IntPtr lines_nativeObj, double rho, double theta, int threshold, double srn, double stn, double min_theta);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_HoughLinesWithAccumulator_13(IntPtr image_nativeObj, IntPtr lines_nativeObj, double rho, double theta, int threshold, double srn, double stn);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_HoughLinesWithAccumulator_14(IntPtr image_nativeObj, IntPtr lines_nativeObj, double rho, double theta, int threshold, double srn);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_HoughLinesWithAccumulator_15(IntPtr image_nativeObj, IntPtr lines_nativeObj, double rho, double theta, int threshold);

        // C++:  void cv::HoughCirclesWithAccumulator(Mat image, Mat& circles, int method, double dp, double minDist, double param1 = 100, double param2 = 100, int minRadius = 0, int maxRadius = 0)
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_HoughCirclesWithAccumulator_10(IntPtr image_nativeObj, IntPtr circles_nativeObj, int method, double dp, double minDist, double param1, double param2, int minRadius, int maxRadius);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_HoughCirclesWithAccumulator_11(IntPtr image_nativeObj, IntPtr circles_nativeObj, int method, double dp, double minDist, double param1, double param2, int minRadius);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_HoughCirclesWithAccumulator_12(IntPtr image_nativeObj, IntPtr circles_nativeObj, int method, double dp, double minDist, double param1, double param2);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_HoughCirclesWithAccumulator_13(IntPtr image_nativeObj, IntPtr circles_nativeObj, int method, double dp, double minDist, double param1);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_HoughCirclesWithAccumulator_14(IntPtr image_nativeObj, IntPtr circles_nativeObj, int method, double dp, double minDist);
        [DllImport(LIBNAME)]
        private static extern void imgproc_Imgproc_n_1getTextSize(string text, int fontFace, double fontScale, int thickness, int[] baseLine, double[] vals);
    }
}
