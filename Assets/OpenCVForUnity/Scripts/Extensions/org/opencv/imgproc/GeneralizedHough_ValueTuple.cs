
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;
using Range = OpenCVForUnity.CoreModule.Range;

namespace OpenCVForUnity.ImgprocModule
{
    public partial class GeneralizedHough : Algorithm
    {

        //
        // C++:  void cv::GeneralizedHough::setTemplate(Mat templ, Point templCenter = Point(-1, -1))
        //

        public void setTemplate(Mat templ, in (double x, double y) templCenter)
        {
            ThrowIfDisposed();
            templ?.ThrowIfDisposed();

            imgproc_GeneralizedHough_setTemplate_10(_nativeObj, templ._nativeObj, templCenter.x, templCenter.y);

        }

        //
        // C++:  void cv::GeneralizedHough::setTemplate(Mat edges, Mat dx, Mat dy, Point templCenter = Point(-1, -1))
        //

        public void setTemplate(Mat edges, Mat dx, Mat dy, in (double x, double y) templCenter)
        {
            ThrowIfDisposed();
            edges?.ThrowIfDisposed();
            dx?.ThrowIfDisposed();
            dy?.ThrowIfDisposed();

            imgproc_GeneralizedHough_setTemplate_12(_nativeObj, edges._nativeObj, dx._nativeObj, dy._nativeObj, templCenter.x, templCenter.y);

        }
    }
}
