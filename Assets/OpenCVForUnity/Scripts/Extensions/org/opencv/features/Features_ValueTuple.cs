
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.FeaturesModule
{
    public partial class Features
    {

        //
        // C++:  void cv::drawKeypoints(Mat image, vector_KeyPoint keypoints, Mat& outImage, Scalar color = Scalar::all(-1), DrawMatchesFlags flags = DrawMatchesFlags::DEFAULT)
        //

        /// <summary>
        ///  Draws keypoints.
        /// </summary>
        /// <param name="image">
        /// Source image.
        /// </param>
        /// <param name="keypoints">
        /// Keypoints from the source image.
        /// </param>
        /// <param name="outImage">
        /// Output image. Its content depends on the flags value defining what is drawn in the
        ///  output image. See possible flags bit values below.
        /// </param>
        /// <param name="color">
        /// Color of keypoints.
        /// </param>
        /// <param name="flags">
        /// Flags setting drawing features. Possible flags bit values are defined by
        ///  DrawMatchesFlags. See details above in drawMatches .
        /// </param>
        /// <remarks>
        ///  @note
        ///  For Python API, flags are modified as cv.DRAW_MATCHES_FLAGS_DEFAULT,
        ///  cv.DRAW_MATCHES_FLAGS_DRAW_RICH_KEYPOINTS, cv.DRAW_MATCHES_FLAGS_DRAW_OVER_OUTIMG,
        ///  cv.DRAW_MATCHES_FLAGS_NOT_DRAW_SINGLE_POINTS
        /// </remarks>
        public static void drawKeypoints(Mat image, MatOfKeyPoint keypoints, Mat outImage, in (double v0, double v1, double v2, double v3) color, int flags)
        {
            image?.ThrowIfDisposed();
            keypoints?.ThrowIfDisposed();
            outImage?.ThrowIfDisposed();
            Mat keypoints_mat = keypoints;
            features_Features_drawKeypoints_10(image._nativeObj, keypoints_mat._nativeObj, outImage._nativeObj, color.v0, color.v1, color.v2, color.v3, flags);

        }

        /// <summary>
        ///  Draws keypoints.
        /// </summary>
        /// <param name="image">
        /// Source image.
        /// </param>
        /// <param name="keypoints">
        /// Keypoints from the source image.
        /// </param>
        /// <param name="outImage">
        /// Output image. Its content depends on the flags value defining what is drawn in the
        ///  output image. See possible flags bit values below.
        /// </param>
        /// <param name="color">
        /// Color of keypoints.
        /// </param>
        /// <param name="flags">
        /// Flags setting drawing features. Possible flags bit values are defined by
        ///  DrawMatchesFlags. See details above in drawMatches .
        /// </param>
        /// <remarks>
        ///  @note
        ///  For Python API, flags are modified as cv.DRAW_MATCHES_FLAGS_DEFAULT,
        ///  cv.DRAW_MATCHES_FLAGS_DRAW_RICH_KEYPOINTS, cv.DRAW_MATCHES_FLAGS_DRAW_OVER_OUTIMG,
        ///  cv.DRAW_MATCHES_FLAGS_NOT_DRAW_SINGLE_POINTS
        /// </remarks>
        public static void drawKeypoints(Mat image, MatOfKeyPoint keypoints, Mat outImage, in (double v0, double v1, double v2, double v3) color)
        {
            image?.ThrowIfDisposed();
            keypoints?.ThrowIfDisposed();
            outImage?.ThrowIfDisposed();
            Mat keypoints_mat = keypoints;
            features_Features_drawKeypoints_11(image._nativeObj, keypoints_mat._nativeObj, outImage._nativeObj, color.v0, color.v1, color.v2, color.v3);

        }

        //
        // C++:  void cv::drawMatches(Mat img1, vector_KeyPoint keypoints1, Mat img2, vector_KeyPoint keypoints2, vector_DMatch matches1to2, Mat& outImg, Scalar matchColor = Scalar::all(-1), Scalar singlePointColor = Scalar::all(-1), vector_char matchesMask = std::vector<char>(), DrawMatchesFlags flags = DrawMatchesFlags::DEFAULT)
        //

        /// <summary>
        ///  Draws the found matches of keypoints from two images.
        /// </summary>
        /// <param name="img1">
        /// First source image.
        /// </param>
        /// <param name="keypoints1">
        /// Keypoints from the first source image.
        /// </param>
        /// <param name="img2">
        /// Second source image.
        /// </param>
        /// <param name="keypoints2">
        /// Keypoints from the second source image.
        /// </param>
        /// <param name="matches1to2">
        /// Matches from the first image to the second one, which means that keypoints1[i]
        ///  has a corresponding point in keypoints2[matches[i]] .
        /// </param>
        /// <param name="outImg">
        /// Output image. Its content depends on the flags value defining what is drawn in the
        ///  output image. See possible flags bit values below.
        /// </param>
        /// <param name="matchColor">
        /// Color of matches (lines and connected keypoints). If matchColor==Scalar::all(-1)
        ///  , the color is generated randomly.
        /// </param>
        /// <param name="singlePointColor">
        /// Color of single keypoints (circles), which means that keypoints do not
        ///  have the matches. If singlePointColor==Scalar::all(-1) , the color is generated randomly.
        /// </param>
        /// <param name="matchesMask">
        /// Mask determining which matches are drawn. If the mask is empty, all matches are
        ///  drawn.
        /// </param>
        /// <param name="flags">
        /// Flags setting drawing features. Possible flags bit values are defined by
        ///  DrawMatchesFlags.
        /// </param>
        /// <remarks>
        ///  This function draws matches of keypoints from two images in the output image. Match is a line
        ///  connecting two keypoints (circles). See cv::DrawMatchesFlags.
        /// </remarks>
        public static void drawMatches(Mat img1, MatOfKeyPoint keypoints1, Mat img2, MatOfKeyPoint keypoints2, MatOfDMatch matches1to2, Mat outImg, in (double v0, double v1, double v2, double v3) matchColor, in (double v0, double v1, double v2, double v3) singlePointColor, MatOfByte matchesMask, int flags)
        {
            img1?.ThrowIfDisposed();
            keypoints1?.ThrowIfDisposed();
            img2?.ThrowIfDisposed();
            keypoints2?.ThrowIfDisposed();
            matches1to2?.ThrowIfDisposed();
            outImg?.ThrowIfDisposed();
            matchesMask?.ThrowIfDisposed();
            Mat keypoints1_mat = keypoints1;
            Mat keypoints2_mat = keypoints2;
            Mat matches1to2_mat = matches1to2;
            Mat matchesMask_mat = matchesMask;
            features_Features_drawMatches_10(img1._nativeObj, keypoints1_mat._nativeObj, img2._nativeObj, keypoints2_mat._nativeObj, matches1to2_mat._nativeObj, outImg._nativeObj, matchColor.v0, matchColor.v1, matchColor.v2, matchColor.v3, singlePointColor.v0, singlePointColor.v1, singlePointColor.v2, singlePointColor.v3, matchesMask_mat._nativeObj, flags);

        }

        /// <summary>
        ///  Draws the found matches of keypoints from two images.
        /// </summary>
        /// <param name="img1">
        /// First source image.
        /// </param>
        /// <param name="keypoints1">
        /// Keypoints from the first source image.
        /// </param>
        /// <param name="img2">
        /// Second source image.
        /// </param>
        /// <param name="keypoints2">
        /// Keypoints from the second source image.
        /// </param>
        /// <param name="matches1to2">
        /// Matches from the first image to the second one, which means that keypoints1[i]
        ///  has a corresponding point in keypoints2[matches[i]] .
        /// </param>
        /// <param name="outImg">
        /// Output image. Its content depends on the flags value defining what is drawn in the
        ///  output image. See possible flags bit values below.
        /// </param>
        /// <param name="matchColor">
        /// Color of matches (lines and connected keypoints). If matchColor==Scalar::all(-1)
        ///  , the color is generated randomly.
        /// </param>
        /// <param name="singlePointColor">
        /// Color of single keypoints (circles), which means that keypoints do not
        ///  have the matches. If singlePointColor==Scalar::all(-1) , the color is generated randomly.
        /// </param>
        /// <param name="matchesMask">
        /// Mask determining which matches are drawn. If the mask is empty, all matches are
        ///  drawn.
        /// </param>
        /// <param name="flags">
        /// Flags setting drawing features. Possible flags bit values are defined by
        ///  DrawMatchesFlags.
        /// </param>
        /// <remarks>
        ///  This function draws matches of keypoints from two images in the output image. Match is a line
        ///  connecting two keypoints (circles). See cv::DrawMatchesFlags.
        /// </remarks>
        public static void drawMatches(Mat img1, MatOfKeyPoint keypoints1, Mat img2, MatOfKeyPoint keypoints2, MatOfDMatch matches1to2, Mat outImg, in (double v0, double v1, double v2, double v3) matchColor, in (double v0, double v1, double v2, double v3) singlePointColor, MatOfByte matchesMask)
        {
            img1?.ThrowIfDisposed();
            keypoints1?.ThrowIfDisposed();
            img2?.ThrowIfDisposed();
            keypoints2?.ThrowIfDisposed();
            matches1to2?.ThrowIfDisposed();
            outImg?.ThrowIfDisposed();
            matchesMask?.ThrowIfDisposed();
            Mat keypoints1_mat = keypoints1;
            Mat keypoints2_mat = keypoints2;
            Mat matches1to2_mat = matches1to2;
            Mat matchesMask_mat = matchesMask;
            features_Features_drawMatches_11(img1._nativeObj, keypoints1_mat._nativeObj, img2._nativeObj, keypoints2_mat._nativeObj, matches1to2_mat._nativeObj, outImg._nativeObj, matchColor.v0, matchColor.v1, matchColor.v2, matchColor.v3, singlePointColor.v0, singlePointColor.v1, singlePointColor.v2, singlePointColor.v3, matchesMask_mat._nativeObj);

        }

        /// <summary>
        ///  Draws the found matches of keypoints from two images.
        /// </summary>
        /// <param name="img1">
        /// First source image.
        /// </param>
        /// <param name="keypoints1">
        /// Keypoints from the first source image.
        /// </param>
        /// <param name="img2">
        /// Second source image.
        /// </param>
        /// <param name="keypoints2">
        /// Keypoints from the second source image.
        /// </param>
        /// <param name="matches1to2">
        /// Matches from the first image to the second one, which means that keypoints1[i]
        ///  has a corresponding point in keypoints2[matches[i]] .
        /// </param>
        /// <param name="outImg">
        /// Output image. Its content depends on the flags value defining what is drawn in the
        ///  output image. See possible flags bit values below.
        /// </param>
        /// <param name="matchColor">
        /// Color of matches (lines and connected keypoints). If matchColor==Scalar::all(-1)
        ///  , the color is generated randomly.
        /// </param>
        /// <param name="singlePointColor">
        /// Color of single keypoints (circles), which means that keypoints do not
        ///  have the matches. If singlePointColor==Scalar::all(-1) , the color is generated randomly.
        /// </param>
        /// <param name="matchesMask">
        /// Mask determining which matches are drawn. If the mask is empty, all matches are
        ///  drawn.
        /// </param>
        /// <param name="flags">
        /// Flags setting drawing features. Possible flags bit values are defined by
        ///  DrawMatchesFlags.
        /// </param>
        /// <remarks>
        ///  This function draws matches of keypoints from two images in the output image. Match is a line
        ///  connecting two keypoints (circles). See cv::DrawMatchesFlags.
        /// </remarks>
        public static void drawMatches(Mat img1, MatOfKeyPoint keypoints1, Mat img2, MatOfKeyPoint keypoints2, MatOfDMatch matches1to2, Mat outImg, in (double v0, double v1, double v2, double v3) matchColor, in (double v0, double v1, double v2, double v3) singlePointColor)
        {
            img1?.ThrowIfDisposed();
            keypoints1?.ThrowIfDisposed();
            img2?.ThrowIfDisposed();
            keypoints2?.ThrowIfDisposed();
            matches1to2?.ThrowIfDisposed();
            outImg?.ThrowIfDisposed();
            Mat keypoints1_mat = keypoints1;
            Mat keypoints2_mat = keypoints2;
            Mat matches1to2_mat = matches1to2;
            features_Features_drawMatches_12(img1._nativeObj, keypoints1_mat._nativeObj, img2._nativeObj, keypoints2_mat._nativeObj, matches1to2_mat._nativeObj, outImg._nativeObj, matchColor.v0, matchColor.v1, matchColor.v2, matchColor.v3, singlePointColor.v0, singlePointColor.v1, singlePointColor.v2, singlePointColor.v3);

        }

        /// <summary>
        ///  Draws the found matches of keypoints from two images.
        /// </summary>
        /// <param name="img1">
        /// First source image.
        /// </param>
        /// <param name="keypoints1">
        /// Keypoints from the first source image.
        /// </param>
        /// <param name="img2">
        /// Second source image.
        /// </param>
        /// <param name="keypoints2">
        /// Keypoints from the second source image.
        /// </param>
        /// <param name="matches1to2">
        /// Matches from the first image to the second one, which means that keypoints1[i]
        ///  has a corresponding point in keypoints2[matches[i]] .
        /// </param>
        /// <param name="outImg">
        /// Output image. Its content depends on the flags value defining what is drawn in the
        ///  output image. See possible flags bit values below.
        /// </param>
        /// <param name="matchColor">
        /// Color of matches (lines and connected keypoints). If matchColor==Scalar::all(-1)
        ///  , the color is generated randomly.
        /// </param>
        /// <param name="singlePointColor">
        /// Color of single keypoints (circles), which means that keypoints do not
        ///  have the matches. If singlePointColor==Scalar::all(-1) , the color is generated randomly.
        /// </param>
        /// <param name="matchesMask">
        /// Mask determining which matches are drawn. If the mask is empty, all matches are
        ///  drawn.
        /// </param>
        /// <param name="flags">
        /// Flags setting drawing features. Possible flags bit values are defined by
        ///  DrawMatchesFlags.
        /// </param>
        /// <remarks>
        ///  This function draws matches of keypoints from two images in the output image. Match is a line
        ///  connecting two keypoints (circles). See cv::DrawMatchesFlags.
        /// </remarks>
        public static void drawMatches(Mat img1, MatOfKeyPoint keypoints1, Mat img2, MatOfKeyPoint keypoints2, MatOfDMatch matches1to2, Mat outImg, in (double v0, double v1, double v2, double v3) matchColor)
        {
            img1?.ThrowIfDisposed();
            keypoints1?.ThrowIfDisposed();
            img2?.ThrowIfDisposed();
            keypoints2?.ThrowIfDisposed();
            matches1to2?.ThrowIfDisposed();
            outImg?.ThrowIfDisposed();
            Mat keypoints1_mat = keypoints1;
            Mat keypoints2_mat = keypoints2;
            Mat matches1to2_mat = matches1to2;
            features_Features_drawMatches_13(img1._nativeObj, keypoints1_mat._nativeObj, img2._nativeObj, keypoints2_mat._nativeObj, matches1to2_mat._nativeObj, outImg._nativeObj, matchColor.v0, matchColor.v1, matchColor.v2, matchColor.v3);

        }

        //
        // C++:  void cv::drawMatches(Mat img1, vector_KeyPoint keypoints1, Mat img2, vector_KeyPoint keypoints2, vector_DMatch matches1to2, Mat& outImg, int matchesThickness, Scalar matchColor = Scalar::all(-1), Scalar singlePointColor = Scalar::all(-1), vector_char matchesMask = std::vector<char>(), DrawMatchesFlags flags = DrawMatchesFlags::DEFAULT)
        //

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static void drawMatches(Mat img1, MatOfKeyPoint keypoints1, Mat img2, MatOfKeyPoint keypoints2, MatOfDMatch matches1to2, Mat outImg, int matchesThickness, in (double v0, double v1, double v2, double v3) matchColor, in (double v0, double v1, double v2, double v3) singlePointColor, MatOfByte matchesMask, int flags)
        {
            img1?.ThrowIfDisposed();
            keypoints1?.ThrowIfDisposed();
            img2?.ThrowIfDisposed();
            keypoints2?.ThrowIfDisposed();
            matches1to2?.ThrowIfDisposed();
            outImg?.ThrowIfDisposed();
            matchesMask?.ThrowIfDisposed();
            Mat keypoints1_mat = keypoints1;
            Mat keypoints2_mat = keypoints2;
            Mat matches1to2_mat = matches1to2;
            Mat matchesMask_mat = matchesMask;
            features_Features_drawMatches_15(img1._nativeObj, keypoints1_mat._nativeObj, img2._nativeObj, keypoints2_mat._nativeObj, matches1to2_mat._nativeObj, outImg._nativeObj, matchesThickness, matchColor.v0, matchColor.v1, matchColor.v2, matchColor.v3, singlePointColor.v0, singlePointColor.v1, singlePointColor.v2, singlePointColor.v3, matchesMask_mat._nativeObj, flags);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static void drawMatches(Mat img1, MatOfKeyPoint keypoints1, Mat img2, MatOfKeyPoint keypoints2, MatOfDMatch matches1to2, Mat outImg, int matchesThickness, in (double v0, double v1, double v2, double v3) matchColor, in (double v0, double v1, double v2, double v3) singlePointColor, MatOfByte matchesMask)
        {
            img1?.ThrowIfDisposed();
            keypoints1?.ThrowIfDisposed();
            img2?.ThrowIfDisposed();
            keypoints2?.ThrowIfDisposed();
            matches1to2?.ThrowIfDisposed();
            outImg?.ThrowIfDisposed();
            matchesMask?.ThrowIfDisposed();
            Mat keypoints1_mat = keypoints1;
            Mat keypoints2_mat = keypoints2;
            Mat matches1to2_mat = matches1to2;
            Mat matchesMask_mat = matchesMask;
            features_Features_drawMatches_16(img1._nativeObj, keypoints1_mat._nativeObj, img2._nativeObj, keypoints2_mat._nativeObj, matches1to2_mat._nativeObj, outImg._nativeObj, matchesThickness, matchColor.v0, matchColor.v1, matchColor.v2, matchColor.v3, singlePointColor.v0, singlePointColor.v1, singlePointColor.v2, singlePointColor.v3, matchesMask_mat._nativeObj);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static void drawMatches(Mat img1, MatOfKeyPoint keypoints1, Mat img2, MatOfKeyPoint keypoints2, MatOfDMatch matches1to2, Mat outImg, int matchesThickness, in (double v0, double v1, double v2, double v3) matchColor, in (double v0, double v1, double v2, double v3) singlePointColor)
        {
            img1?.ThrowIfDisposed();
            keypoints1?.ThrowIfDisposed();
            img2?.ThrowIfDisposed();
            keypoints2?.ThrowIfDisposed();
            matches1to2?.ThrowIfDisposed();
            outImg?.ThrowIfDisposed();
            Mat keypoints1_mat = keypoints1;
            Mat keypoints2_mat = keypoints2;
            Mat matches1to2_mat = matches1to2;
            features_Features_drawMatches_17(img1._nativeObj, keypoints1_mat._nativeObj, img2._nativeObj, keypoints2_mat._nativeObj, matches1to2_mat._nativeObj, outImg._nativeObj, matchesThickness, matchColor.v0, matchColor.v1, matchColor.v2, matchColor.v3, singlePointColor.v0, singlePointColor.v1, singlePointColor.v2, singlePointColor.v3);

        }

        /// <remarks>
        ///  @overload
        /// </remarks>
        public static void drawMatches(Mat img1, MatOfKeyPoint keypoints1, Mat img2, MatOfKeyPoint keypoints2, MatOfDMatch matches1to2, Mat outImg, int matchesThickness, in (double v0, double v1, double v2, double v3) matchColor)
        {
            img1?.ThrowIfDisposed();
            keypoints1?.ThrowIfDisposed();
            img2?.ThrowIfDisposed();
            keypoints2?.ThrowIfDisposed();
            matches1to2?.ThrowIfDisposed();
            outImg?.ThrowIfDisposed();
            Mat keypoints1_mat = keypoints1;
            Mat keypoints2_mat = keypoints2;
            Mat matches1to2_mat = matches1to2;
            features_Features_drawMatches_18(img1._nativeObj, keypoints1_mat._nativeObj, img2._nativeObj, keypoints2_mat._nativeObj, matches1to2_mat._nativeObj, outImg._nativeObj, matchesThickness, matchColor.v0, matchColor.v1, matchColor.v2, matchColor.v3);

        }

        //
        // C++:  void cv::drawMatches(Mat img1, vector_KeyPoint keypoints1, Mat img2, vector_KeyPoint keypoints2, vector_vector_DMatch matches1to2, Mat& outImg, Scalar matchColor = Scalar::all(-1), Scalar singlePointColor = Scalar::all(-1), vector_vector_char matchesMask = std::vector<std::vector<char> >(), DrawMatchesFlags flags = DrawMatchesFlags::DEFAULT)
        //

        public static void drawMatchesKnn(Mat img1, MatOfKeyPoint keypoints1, Mat img2, MatOfKeyPoint keypoints2, List<MatOfDMatch> matches1to2, Mat outImg, in (double v0, double v1, double v2, double v3) matchColor, in (double v0, double v1, double v2, double v3) singlePointColor, List<MatOfByte> matchesMask, int flags)
        {
            img1?.ThrowIfDisposed();
            keypoints1?.ThrowIfDisposed();
            img2?.ThrowIfDisposed();
            keypoints2?.ThrowIfDisposed();
            outImg?.ThrowIfDisposed();
            Mat keypoints1_mat = keypoints1;
            Mat keypoints2_mat = keypoints2;
            using Mat matches1to2_mat = Converters.vector_vector_DMatch_to_Mat(matches1to2);
            using Mat matchesMask_mat = Converters.vector_vector_char_to_Mat(matchesMask);
            features_Features_drawMatchesKnn_10(img1._nativeObj, keypoints1_mat._nativeObj, img2._nativeObj, keypoints2_mat._nativeObj, matches1to2_mat._nativeObj, outImg._nativeObj, matchColor.v0, matchColor.v1, matchColor.v2, matchColor.v3, singlePointColor.v0, singlePointColor.v1, singlePointColor.v2, singlePointColor.v3, matchesMask_mat._nativeObj, flags);

        }

        public static void drawMatchesKnn(Mat img1, MatOfKeyPoint keypoints1, Mat img2, MatOfKeyPoint keypoints2, List<MatOfDMatch> matches1to2, Mat outImg, in (double v0, double v1, double v2, double v3) matchColor, in (double v0, double v1, double v2, double v3) singlePointColor, List<MatOfByte> matchesMask)
        {
            img1?.ThrowIfDisposed();
            keypoints1?.ThrowIfDisposed();
            img2?.ThrowIfDisposed();
            keypoints2?.ThrowIfDisposed();
            outImg?.ThrowIfDisposed();
            Mat keypoints1_mat = keypoints1;
            Mat keypoints2_mat = keypoints2;
            using Mat matches1to2_mat = Converters.vector_vector_DMatch_to_Mat(matches1to2);
            using Mat matchesMask_mat = Converters.vector_vector_char_to_Mat(matchesMask);
            features_Features_drawMatchesKnn_11(img1._nativeObj, keypoints1_mat._nativeObj, img2._nativeObj, keypoints2_mat._nativeObj, matches1to2_mat._nativeObj, outImg._nativeObj, matchColor.v0, matchColor.v1, matchColor.v2, matchColor.v3, singlePointColor.v0, singlePointColor.v1, singlePointColor.v2, singlePointColor.v3, matchesMask_mat._nativeObj);

        }

        public static void drawMatchesKnn(Mat img1, MatOfKeyPoint keypoints1, Mat img2, MatOfKeyPoint keypoints2, List<MatOfDMatch> matches1to2, Mat outImg, in (double v0, double v1, double v2, double v3) matchColor, in (double v0, double v1, double v2, double v3) singlePointColor)
        {
            img1?.ThrowIfDisposed();
            keypoints1?.ThrowIfDisposed();
            img2?.ThrowIfDisposed();
            keypoints2?.ThrowIfDisposed();
            outImg?.ThrowIfDisposed();
            Mat keypoints1_mat = keypoints1;
            Mat keypoints2_mat = keypoints2;
            using Mat matches1to2_mat = Converters.vector_vector_DMatch_to_Mat(matches1to2);
            features_Features_drawMatchesKnn_12(img1._nativeObj, keypoints1_mat._nativeObj, img2._nativeObj, keypoints2_mat._nativeObj, matches1to2_mat._nativeObj, outImg._nativeObj, matchColor.v0, matchColor.v1, matchColor.v2, matchColor.v3, singlePointColor.v0, singlePointColor.v1, singlePointColor.v2, singlePointColor.v3);

        }

        public static void drawMatchesKnn(Mat img1, MatOfKeyPoint keypoints1, Mat img2, MatOfKeyPoint keypoints2, List<MatOfDMatch> matches1to2, Mat outImg, in (double v0, double v1, double v2, double v3) matchColor)
        {
            img1?.ThrowIfDisposed();
            keypoints1?.ThrowIfDisposed();
            img2?.ThrowIfDisposed();
            keypoints2?.ThrowIfDisposed();
            outImg?.ThrowIfDisposed();
            Mat keypoints1_mat = keypoints1;
            Mat keypoints2_mat = keypoints2;
            using Mat matches1to2_mat = Converters.vector_vector_DMatch_to_Mat(matches1to2);
            features_Features_drawMatchesKnn_13(img1._nativeObj, keypoints1_mat._nativeObj, img2._nativeObj, keypoints2_mat._nativeObj, matches1to2_mat._nativeObj, outImg._nativeObj, matchColor.v0, matchColor.v1, matchColor.v2, matchColor.v3);

        }
    }
}
