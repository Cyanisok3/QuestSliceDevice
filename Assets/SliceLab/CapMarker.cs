using System;
using System.Collections.Generic;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.ObjdetectModule;
using UnityEngine;
using Point=OpenCVForUnity.CoreModule.Point;

namespace SliceLab
{
    // Corners are ordered by decoded marker orientation. Intersect all four rays
    // with one horizontal plane. Its unknown distance scales both axes equally.
    public sealed class CapMarker:IDisposable
    {
        public const float BlackMm=13.7f; // Recorded for reproducibility. Yaw uses normalized rays.
        readonly OpenCVForUnity.ObjdetectModule.Dictionary dict=Objdetect.getPredefinedDictionary(Objdetect.DICT_4X4_50);
        readonly DetectorParameters options=new DetectorParameters();
        readonly RefineParameters refine=new RefineParameters(10,3,true);
        readonly ArucoDetector detector;
        readonly Mat ids=new Mat();
        readonly List<Mat> corners=new List<Mat>(),rejects=new List<Mat>();
        readonly float[] data=new float[8];
        readonly int[] codes=new int[32];
        readonly Vector3[] plane=new Vector3[4];
        public readonly Point[] Box=new Point[4];
        public string State {get;private set;}
        public bool Visible {get;private set;}
        public float Side {get;private set;}
        public float Degrees {get;private set;}
        public bool Zeroed {get;private set;}
        int streak;
        float previous,zero;
        double lastTime=-1;
        public CapMarker()
        {
            options.set_cornerRefinementMethod(Objdetect.CORNER_REFINE_SUBPIX);
            options.set_cornerRefinementWinSize(3);
            options.set_minMarkerPerimeterRate(.055);
            detector=new ArucoDetector(dict,options,refine);
        }
        public void Reset(){Hold();Zeroed=false;Degrees=0;}
        bool oneMiss;
        public void Hold(){streak=0;Visible=false;State="FIND ID0";lastTime=-1;Side=0;oneMiss=false;}
        bool Reject(string reason)
        {
            if(reason=="FIND ID0" && !oneMiss && Zeroed && streak>=3)
            {
                oneMiss=true;Side=0;Visible=false;State=reason;return false;
            }
            Hold();State=reason;return false;
        }
        static void Clear(List<Mat> a){foreach(var m in a)m.Dispose();a.Clear();}
        public bool Read(Mat gray,Func<Point,Ray> ray,Vector3 right,double t,Point hint=null)
        {
            try
            {
                ids.create(0,1,CvType.CV_32S);
                int dx=0,dy=0;
                if(Zeroed && hint!=null && gray.cols()>352 && gray.rows()>352)
                {
                    dx=Mathf.Clamp((int)hint.x-176,0,gray.cols()-352);
                    dy=Mathf.Clamp((int)hint.y-176,0,gray.rows()-352);
                    using var near=gray.submat(dy,dy+352,dx,dx+352);
                    detector.detectMarkers(near,corners,ids,rejects);
                }
                if(corners.Count==0)
                {
                    Clear(rejects);dx=dy=0;
                    ids.create(0,1,CvType.CV_32S);
                    detector.detectMarkers(gray,corners,ids,rejects);
                }
                int count=corners.Count;
                if(count==0 || ids.empty() || ids.total()!=count || ids.type()!=CvType.CV_32SC1 ||
                    count>codes.Length || ids.get(0,0,codes)<count)return Reject("FIND ID0");
                int index=-1;
                for(int i=0;i<count;i++)
                {
                    if(codes[i]!=0)continue;
                    if(index>=0)return Reject("TWO ID0");
                    index=i;
                }
                if(index<0)return Reject("WRONG ID");
                if(corners[index].get(0,0,data)<8)return Reject("CHECK CAP");
                for(int i=0;i<8;i+=2){data[i]+=dx;data[i+1]+=dy;}
                float perimeter=0;
                for(int i=0;i<4;i++)
                {
                    var p=Box[i]=new Point(data[2*i],data[2*i+1]);
                    Ray r=ray(p);
                    if(r.direction.y>-.40f)return Reject("LOOK DOWN");
                    plane[i]=r.direction/(-r.direction.y);
                    int j=(i+1)%4;
                    perimeter+=new Vector2(data[j*2]-data[2*i],data[j*2+1]-data[2*i+1]).magnitude;
                }
                var x=(plane[1]-plane[0]+plane[2]-plane[3])*.5f;
                var z=(plane[0]-plane[3]+plane[1]-plane[2])*.5f;
                if(perimeter<64 || x.magnitude<.003f || z.magnitude<.003f ||
                    Mathf.Abs(Vector3.Dot(x.normalized,z.normalized))>.26f ||
                    Mathf.Min(x.magnitude,z.magnitude)<.72f*Mathf.Max(x.magnitude,z.magnitude))return Reject("CHECK CAP");
                // Fuse both edges to reduce angular noise.
                var axis=x+Vector3.Cross(Vector3.up,z);
                if(axis.magnitude<x.magnitude)return Reject("CHECK CAP");
                var forward=Vector3.Cross(right,Vector3.up);
                float angle=Mathf.Atan2(Vector3.Dot(axis,forward),Vector3.Dot(axis,right))*Mathf.Rad2Deg;
                Visible=true;Side=perimeter*.25f;
                if(oneMiss && (t-lastTime>.15 || Mathf.Abs(Mathf.DeltaAngle(previous,angle))>6))streak=0;
                oneMiss=false;
                if(t-lastTime>.25 || t<=lastTime || Mathf.Abs(Mathf.DeltaAngle(previous,angle))>(Zeroed?40:6))streak=0;
                previous=angle;lastTime=t;
                if(++streak<3){State="CHECKING";return false;}
                if(!Zeroed){zero=angle;Zeroed=true;}
                Degrees=Mathf.DeltaAngle(zero,angle);
                State="ARUCO ID0";return true;
            }
            finally{Clear(corners);Clear(rejects);}
        }
        public void Dispose()
        {Clear(corners);Clear(rejects);ids.Dispose();detector.Dispose();options.Dispose();refine.Dispose();dict.Dispose();}
    }
}
