
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;
using Range = OpenCVForUnity.CoreModule.Range;

namespace OpenCVForUnity.ImgprocModule
{
    public partial class LineSegmentDetector : Algorithm
    {

        //
        // C++:  int cv::LineSegmentDetector::compareSegments(Size size, Mat lines1, Mat lines2, Mat& image = Mat())
        //

        /// <summary>
        ///  Draws two groups of lines in blue and red, counting the non overlapping (mismatching) pixels.
        /// </summary>
        /// <param name="size">
        /// The size of the image, where lines1 and lines2 were found.
        /// </param>
        /// <param name="lines1">
        /// The first group of lines that needs to be drawn. It is visualized in blue color.
        /// </param>
        /// <param name="lines2">
        /// The second group of lines. They visualized in red color.
        /// </param>
        /// <param name="image">
        /// Optional image, where the lines will be drawn. The image should be color(3-channel)
        ///      in order for lines1 and lines2 to be drawn in the above mentioned colors.
        /// </param>
        public int compareSegments(in (double width, double height) size, Mat lines1, Mat lines2, Mat image)
        {
            ThrowIfDisposed();
            lines1?.ThrowIfDisposed();
            lines2?.ThrowIfDisposed();
            image?.ThrowIfDisposed();

            return imgproc_LineSegmentDetector_compareSegments_10(_nativeObj, size.width, size.height, lines1._nativeObj, lines2._nativeObj, image._nativeObj);

        }

        /// <summary>
        ///  Draws two groups of lines in blue and red, counting the non overlapping (mismatching) pixels.
        /// </summary>
        /// <param name="size">
        /// The size of the image, where lines1 and lines2 were found.
        /// </param>
        /// <param name="lines1">
        /// The first group of lines that needs to be drawn. It is visualized in blue color.
        /// </param>
        /// <param name="lines2">
        /// The second group of lines. They visualized in red color.
        /// </param>
        /// <param name="image">
        /// Optional image, where the lines will be drawn. The image should be color(3-channel)
        ///      in order for lines1 and lines2 to be drawn in the above mentioned colors.
        /// </param>
        public int compareSegments(in (double width, double height) size, Mat lines1, Mat lines2)
        {
            ThrowIfDisposed();
            lines1?.ThrowIfDisposed();
            lines2?.ThrowIfDisposed();

            return imgproc_LineSegmentDetector_compareSegments_11(_nativeObj, size.width, size.height, lines1._nativeObj, lines2._nativeObj);

        }
    }
}
