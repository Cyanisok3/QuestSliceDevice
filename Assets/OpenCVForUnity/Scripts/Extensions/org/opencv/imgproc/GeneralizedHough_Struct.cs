
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.Extensions;
using OpenCVForUnity.UtilsModule;
using Range = OpenCVForUnity.CoreModule.Range;

namespace OpenCVForUnity.ImgprocModule
{
    public partial class GeneralizedHough : Algorithm
    {

        //
        // C++:  void cv::GeneralizedHough::setTemplate(Mat templ, Point templCenter = Point(-1, -1))
        //

        public void setTemplate(Mat templ, in Vec2d templCenter)
        {
            ThrowIfDisposed();
            templ?.ThrowIfDisposed();

            imgproc_GeneralizedHough_setTemplate_10(_nativeObj, templ._nativeObj, templCenter.Item1, templCenter.Item2);

        }

        //
        // C++:  void cv::GeneralizedHough::setTemplate(Mat edges, Mat dx, Mat dy, Point templCenter = Point(-1, -1))
        //

        public void setTemplate(Mat edges, Mat dx, Mat dy, in Vec2d templCenter)
        {
            ThrowIfDisposed();
            edges?.ThrowIfDisposed();
            dx?.ThrowIfDisposed();
            dy?.ThrowIfDisposed();

            imgproc_GeneralizedHough_setTemplate_12(_nativeObj, edges._nativeObj, dx._nativeObj, dy._nativeObj, templCenter.Item1, templCenter.Item2);

        }
    }
}
