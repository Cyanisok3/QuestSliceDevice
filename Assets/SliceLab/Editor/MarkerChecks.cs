using System;
using UnityEngine;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.ImgprocModule;
using OpenCVForUnity.ImgcodecsModule;
using OpenCVForUnity.ObjdetectModule;
using Point=OpenCVForUnity.CoreModule.Point;

namespace SliceLab
{
    public static class MarkerChecks
    {
        static void Must(bool ok,string why){if(!ok)throw new InvalidOperationException(why);}
        public static string Check()
        {
            var shader=Resources.Load<Shader>("LiveView");
            Must(shader && shader.isSupported && !UnityEditor.ShaderUtil.ShaderHasError(shader),"LiveView");
            var scale=new PenScale();
            scale.Reset();
            void Add(int i,float mm)
            {
                scale.Begin(i);
                for(int j=0;j<32;j++) scale.Push(j%6!=0,new Vector2((mm+j%3*.1f)*.001f,0));
                Must(scale.Finish(i),scale.Failure);
            }
            Add(1,0);Add(2,29.2f);
            Must(Mathf.Abs(scale.Gain-35/29.2f)<.002f,"gain");
            Add(3,1);Add(4,42.7f);
            Must(Mathf.Abs(scale.Validation*1000-50)<.1f,"held out measurement");
            float test=scale.Validation*1000;
            Add(6,3);
            Must(scale.ReturnOffset.HasValue && Mathf.Abs(scale.ReturnOffset.Value-.002f*scale.Gain)<.0001f && scale.Completed==4,"return point");
            scale.Begin(2);Must(!scale.Finish(2) && scale.Gain==1,"missing calibration");
            for(int k=0;k<30;k++)scale.Push(true,new Vector2(.1f,0));
            Must(!scale.Finish(2),"reject bad length");
            using var cap=new CapMarker();
            using var frame=new Mat(800,800,CvType.CV_8UC1,new Scalar(230));
            using var dict=Objdetect.getPredefinedDictionary(Objdetect.DICT_4X4_50);
            using var art=new Mat();
            Objdetect.generateImageMarker(dict,0,144,art,1);
            using var patch=frame.submat(385,415,385,415);
            Imgproc.resize(art,patch,new Size(30,30),0,0,Imgproc.INTER_AREA);
            double t=0;
            Ray Down(Point p)=>new Ray(new Vector3(0,.3f,0),new Vector3(((float)p.x-400)/650,-1,(400-(float)p.y)/650));
            bool Read()=>cap.Read(frame,Down,Vector3.right,t+=.05);
            Must(!Read() && !Read() && Read() && cap.Zeroed && Mathf.Abs(cap.Degrees)<1,"zero "+cap.State);
            frame.setTo(new Scalar(220));
            Must(!Read(),"occluded");
            using var rot=new Mat();
            Core.rotate(art,rot,Core.ROTATE_90_COUNTERCLOCKWISE);
            Imgproc.resize(rot,patch,new Size(30,30),0,0,Imgproc.INTER_AREA);
            Must(!Read() && !Read() && Read() && Mathf.Abs(cap.Degrees-90)<1,"rotation through loss "+cap.Degrees+" "+cap.State);
            float angle=cap.Degrees;
            Imgproc.resize(art,patch,new Size(30,30),0,0,Imgproc.INTER_AREA);
            Must(!Read() && !Read() && Read() && Mathf.Abs(cap.Degrees)<1,"return");
            Objdetect.generateImageMarker(dict,1,144,art,1);
            Imgproc.resize(art,patch,new Size(30,30),0,0,Imgproc.INTER_AREA);
            Must(!Read(),"wrong id");
            string path=System.IO.Path.GetFullPath(Application.dataPath+"/../Logs/PrintLab/marker.png");
            string verified="";
            if(System.IO.File.Exists(path))
            {
                using var file=Imgcodecs.imread(path,Imgcodecs.IMREAD_GRAYSCALE);
                using var box=frame.submat(379,421,379,421);
                Imgproc.resize(file,box,new Size(42,42),0,0,Imgproc.INTER_AREA);
                cap.Reset();
                Must(!Read() && !Read() && Read(),"printed marker "+cap.State);
                verified=" PDF ID0";
            }
            return $"PASS{verified} yaw={angle:F1} after cover, return, wrong ID, pen AC={test:F2} mm, live shader";
        }
    }
}
