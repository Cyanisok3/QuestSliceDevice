
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;
using Range = OpenCVForUnity.CoreModule.Range;

namespace OpenCVForUnity.ImgprocModule
{

    // C++: class LineSegmentDetector
    /// <summary>
    ///  Line segment detector class
    /// </summary>
    /// <remarks>
    ///  following the algorithm described at @cite Rafael12 .
    ///  
    ///  @note Implementation has been removed from OpenCV version 3.4.6 to 3.4.15 and version 4.1.0 to 4.5.3 due original code license conflict.
    ///  restored again after [Computation of a NFA](https://github.com/rafael-grompone-von-gioi/binomial_nfa) code published under the MIT license.
    /// </remarks>
    public partial class LineSegmentDetector : Algorithm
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
                        imgproc_LineSegmentDetector_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal LineSegmentDetector(IntPtr addr) : base(addr)
        {

        }

        // internal usage only
        public static new LineSegmentDetector __fromPtr__(IntPtr addr)
        {
            return new LineSegmentDetector(addr);
        }

        //
        // C++:  void cv::LineSegmentDetector::detect(Mat image, Mat& lines, Mat& width = Mat(), Mat& prec = Mat(), Mat& nfa = Mat())
        //

        /// <summary>
        ///  Finds lines in the input image.
        /// </summary>
        /// <remarks>
        ///      This is the output of the default parameters of the algorithm on the above shown image.
        ///  
        ///      ![image](pics/building_lsd.png)
        /// </remarks>
        /// <param name="image">
        /// A grayscale (CV_8UC1) input image. If only a roi needs to be selected, use:
        ///      `lsd_ptr-\>detect(image(roi), lines, ...); lines += Scalar(roi.x, roi.y, roi.x, roi.y);`
        /// </param>
        /// <param name="lines">
        /// A vector of Vec4f elements specifying the beginning and ending point of a line. Where
        ///      Vec4f is (x1, y1, x2, y2), point 1 is the start, point 2 - end. Returned lines are strictly
        ///      oriented depending on the gradient.
        /// </param>
        /// <param name="width">
        /// Vector of widths of the regions, where the lines are found. E.g. Width of line.
        /// </param>
        /// <param name="prec">
        /// Vector of precisions with which the lines are found.
        /// </param>
        /// <param name="nfa">
        /// Vector containing number of false alarms in the line region, with precision of 10%. The
        ///      bigger the value, logarithmically better the detection.
        ///      - -1 corresponds to 10 mean false alarms
        ///      - 0 corresponds to 1 mean false alarm
        ///      - 1 corresponds to 0.1 mean false alarms
        ///      This vector will be calculated only when the objects type is #LSD_REFINE_ADV.
        /// </param>
        public void detect(Mat image, Mat lines, Mat width, Mat prec, Mat nfa)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            lines?.ThrowIfDisposed();
            width?.ThrowIfDisposed();
            prec?.ThrowIfDisposed();
            nfa?.ThrowIfDisposed();

            imgproc_LineSegmentDetector_detect_10(_nativeObj, image._nativeObj, lines._nativeObj, width._nativeObj, prec._nativeObj, nfa._nativeObj);

        }

        /// <summary>
        ///  Finds lines in the input image.
        /// </summary>
        /// <remarks>
        ///      This is the output of the default parameters of the algorithm on the above shown image.
        ///  
        ///      ![image](pics/building_lsd.png)
        /// </remarks>
        /// <param name="image">
        /// A grayscale (CV_8UC1) input image. If only a roi needs to be selected, use:
        ///      `lsd_ptr-\>detect(image(roi), lines, ...); lines += Scalar(roi.x, roi.y, roi.x, roi.y);`
        /// </param>
        /// <param name="lines">
        /// A vector of Vec4f elements specifying the beginning and ending point of a line. Where
        ///      Vec4f is (x1, y1, x2, y2), point 1 is the start, point 2 - end. Returned lines are strictly
        ///      oriented depending on the gradient.
        /// </param>
        /// <param name="width">
        /// Vector of widths of the regions, where the lines are found. E.g. Width of line.
        /// </param>
        /// <param name="prec">
        /// Vector of precisions with which the lines are found.
        /// </param>
        /// <param name="nfa">
        /// Vector containing number of false alarms in the line region, with precision of 10%. The
        ///      bigger the value, logarithmically better the detection.
        ///      - -1 corresponds to 10 mean false alarms
        ///      - 0 corresponds to 1 mean false alarm
        ///      - 1 corresponds to 0.1 mean false alarms
        ///      This vector will be calculated only when the objects type is #LSD_REFINE_ADV.
        /// </param>
        public void detect(Mat image, Mat lines, Mat width, Mat prec)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            lines?.ThrowIfDisposed();
            width?.ThrowIfDisposed();
            prec?.ThrowIfDisposed();

            imgproc_LineSegmentDetector_detect_11(_nativeObj, image._nativeObj, lines._nativeObj, width._nativeObj, prec._nativeObj);

        }

        /// <summary>
        ///  Finds lines in the input image.
        /// </summary>
        /// <remarks>
        ///      This is the output of the default parameters of the algorithm on the above shown image.
        ///  
        ///      ![image](pics/building_lsd.png)
        /// </remarks>
        /// <param name="image">
        /// A grayscale (CV_8UC1) input image. If only a roi needs to be selected, use:
        ///      `lsd_ptr-\>detect(image(roi), lines, ...); lines += Scalar(roi.x, roi.y, roi.x, roi.y);`
        /// </param>
        /// <param name="lines">
        /// A vector of Vec4f elements specifying the beginning and ending point of a line. Where
        ///      Vec4f is (x1, y1, x2, y2), point 1 is the start, point 2 - end. Returned lines are strictly
        ///      oriented depending on the gradient.
        /// </param>
        /// <param name="width">
        /// Vector of widths of the regions, where the lines are found. E.g. Width of line.
        /// </param>
        /// <param name="prec">
        /// Vector of precisions with which the lines are found.
        /// </param>
        /// <param name="nfa">
        /// Vector containing number of false alarms in the line region, with precision of 10%. The
        ///      bigger the value, logarithmically better the detection.
        ///      - -1 corresponds to 10 mean false alarms
        ///      - 0 corresponds to 1 mean false alarm
        ///      - 1 corresponds to 0.1 mean false alarms
        ///      This vector will be calculated only when the objects type is #LSD_REFINE_ADV.
        /// </param>
        public void detect(Mat image, Mat lines, Mat width)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            lines?.ThrowIfDisposed();
            width?.ThrowIfDisposed();

            imgproc_LineSegmentDetector_detect_12(_nativeObj, image._nativeObj, lines._nativeObj, width._nativeObj);

        }

        /// <summary>
        ///  Finds lines in the input image.
        /// </summary>
        /// <remarks>
        ///      This is the output of the default parameters of the algorithm on the above shown image.
        ///  
        ///      ![image](pics/building_lsd.png)
        /// </remarks>
        /// <param name="image">
        /// A grayscale (CV_8UC1) input image. If only a roi needs to be selected, use:
        ///      `lsd_ptr-\>detect(image(roi), lines, ...); lines += Scalar(roi.x, roi.y, roi.x, roi.y);`
        /// </param>
        /// <param name="lines">
        /// A vector of Vec4f elements specifying the beginning and ending point of a line. Where
        ///      Vec4f is (x1, y1, x2, y2), point 1 is the start, point 2 - end. Returned lines are strictly
        ///      oriented depending on the gradient.
        /// </param>
        /// <param name="width">
        /// Vector of widths of the regions, where the lines are found. E.g. Width of line.
        /// </param>
        /// <param name="prec">
        /// Vector of precisions with which the lines are found.
        /// </param>
        /// <param name="nfa">
        /// Vector containing number of false alarms in the line region, with precision of 10%. The
        ///      bigger the value, logarithmically better the detection.
        ///      - -1 corresponds to 10 mean false alarms
        ///      - 0 corresponds to 1 mean false alarm
        ///      - 1 corresponds to 0.1 mean false alarms
        ///      This vector will be calculated only when the objects type is #LSD_REFINE_ADV.
        /// </param>
        public void detect(Mat image, Mat lines)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            lines?.ThrowIfDisposed();

            imgproc_LineSegmentDetector_detect_13(_nativeObj, image._nativeObj, lines._nativeObj);

        }

        //
        // C++:  void cv::LineSegmentDetector::drawSegments(Mat& image, Mat lines)
        //

        /// <summary>
        ///  Draws the line segments on a given image.
        /// </summary>
        /// <param name="image">
        /// The image, where the lines will be drawn. Should be bigger or equal to the image,
        ///      where the lines were found.
        /// </param>
        /// <param name="lines">
        /// A vector of the lines that needed to be drawn.
        /// </param>
        public void drawSegments(Mat image, Mat lines)
        {
            ThrowIfDisposed();
            image?.ThrowIfDisposed();
            lines?.ThrowIfDisposed();

            imgproc_LineSegmentDetector_drawSegments_10(_nativeObj, image._nativeObj, lines._nativeObj);

        }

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
        public int compareSegments(Size size, Mat lines1, Mat lines2, Mat image)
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
        public int compareSegments(Size size, Mat lines1, Mat lines2)
        {
            ThrowIfDisposed();
            lines1?.ThrowIfDisposed();
            lines2?.ThrowIfDisposed();

            return imgproc_LineSegmentDetector_compareSegments_11(_nativeObj, size.width, size.height, lines1._nativeObj, lines2._nativeObj);

        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++:  void cv::LineSegmentDetector::detect(Mat image, Mat& lines, Mat& width = Mat(), Mat& prec = Mat(), Mat& nfa = Mat())
        [DllImport(LIBNAME)]
        private static extern void imgproc_LineSegmentDetector_detect_10(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr lines_nativeObj, IntPtr width_nativeObj, IntPtr prec_nativeObj, IntPtr nfa_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void imgproc_LineSegmentDetector_detect_11(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr lines_nativeObj, IntPtr width_nativeObj, IntPtr prec_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void imgproc_LineSegmentDetector_detect_12(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr lines_nativeObj, IntPtr width_nativeObj);
        [DllImport(LIBNAME)]
        private static extern void imgproc_LineSegmentDetector_detect_13(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr lines_nativeObj);

        // C++:  void cv::LineSegmentDetector::drawSegments(Mat& image, Mat lines)
        [DllImport(LIBNAME)]
        private static extern void imgproc_LineSegmentDetector_drawSegments_10(IntPtr nativeObj, IntPtr image_nativeObj, IntPtr lines_nativeObj);

        // C++:  int cv::LineSegmentDetector::compareSegments(Size size, Mat lines1, Mat lines2, Mat& image = Mat())
        [DllImport(LIBNAME)]
        private static extern int imgproc_LineSegmentDetector_compareSegments_10(IntPtr nativeObj, double size_width, double size_height, IntPtr lines1_nativeObj, IntPtr lines2_nativeObj, IntPtr image_nativeObj);
        [DllImport(LIBNAME)]
        private static extern int imgproc_LineSegmentDetector_compareSegments_11(IntPtr nativeObj, double size_width, double size_height, IntPtr lines1_nativeObj, IntPtr lines2_nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void imgproc_LineSegmentDetector_delete(IntPtr nativeObj);

    }
}
