using System;
using System.Collections.Generic;
using UnityEngine;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.GeometryModule;
using OpenCVForUnity.ImgprocModule;
using Point=OpenCVForUnity.CoreModule.Point;

namespace SliceLab
{
    public sealed class DeskTools : IDisposable
    {
        readonly Mat hsv=new Mat(),mask=new Mat(),tree=new Mat();
        readonly List<MatOfPoint> contours=new List<MatOfPoint>();
        readonly Scalar lo=new Scalar(91,60,34),hi=new Scalar(158,255,255);
        public Point Blue {get;private set;}
        public Point LineEnd {get;private set;}
        public string Reason {get;private set;}
        public double? Score {get;private set;}
        const int N=72,R=10;
        readonly float[] basis=new float[N*R], signal=new float[N*R], scores=new float[N];
        readonly Mat patch=new Mat();
        readonly byte[] data=new byte[64*64*3];
        readonly byte[] color=new byte[3];
        bool initialized;
        int diameter;
        Point lastTip;
        int stale=10;
        public void Zero(){initialized=false;lastTip=null;stale=10;}
        public void SetTipHint(Point point){lastTip=point;stale=point==null?10:0;}
        public bool Detect(Mat rgba,bool pen)
        {
            Blue=LineEnd=null;Score=null;
            Imgproc.cvtColor(rgba,hsv,Imgproc.COLOR_RGB2HSV);
            Core.inRange(hsv,lo,hi,mask);
            Imgproc.findContours(mask,contours,tree,Imgproc.RETR_EXTERNAL,Imgproc.CHAIN_APPROX_SIMPLE);
            int n=0;
            double first=double.MaxValue,second=double.MaxValue;
            Point best=null;
            bool follow=pen && lastTip!=null && stale<3;
            Reason=pen?"SHOW BLUE SHAFT":"CENTER CAP";
            try
            {
                foreach(var c in contours)
                {
                    var b=Geometry.boundingRect(c);
                    int w=b.width,h=b.height;
                    if(w<4 || h<8 || w>180 || h>hsv.rows()*.72) continue;
                    double x=b.x+(w-1)*.5,y=b.y+(h-1)*.5;
                    if(pen)
                    {
                        if(w>148 || h<w*1.1 || h<12 || Geometry.contourArea(c)<35) continue;
                        int bottom=b.y+h-1;
                        if(bottom+3>=hsv.rows() || b.x<2 || b.x+w>=hsv.cols()-2)continue;
                        int l=b.x+w,r=b.x;
                        foreach(var p in c.toArray()) if(p.y>=bottom-3)
                        {l=Math.Min(l,(int)p.x);r=Math.Max(r,(int)p.x);}
                        if(l>r || r-l>40) continue;
                        x=(l+r)*.5;
                        Reason="SHOW WHITE RING";
                        int count=0;
                        for(int j=1;j<=10 && bottom+j<hsv.rows();j++)
                        {
                            int white=0;
                            for(int k=-1;k<=1;k++)
                            {
                                hsv.get(bottom+j,(int)x+k,color);
                                if(color[1]<85 && color[2]>105)white++;
                            }
                            if(white>=2){if(count==0)y=bottom+j;count++;}
                            else if(count>0)break;
                        }
                        if(count<1)continue;
                        y+=(count-1)*.5;
                    }
                    else
                    {
                        if(b.x<2 || b.y<2 || b.x+w>=hsv.cols()-2 || b.y+h>=hsv.rows()-2)continue;
                        if(w<24 || h<24 || h>w*1.40 || w>h*1.40 ||
                            Geometry.contourArea(c)<.56*w*h || Geometry.contourArea(c)>.92*w*h)continue;
                        diameter=Math.Min(w,h);
                    }
                    Blue=new Point(x,y);n++;
                    if(follow)
                    {
                        double dist=Math.Sqrt((x-lastTip.x)*(x-lastTip.x)+(y-lastTip.y)*(y-lastTip.y));
                        if(dist<first){second=first;first=dist;best=Blue;}
                        else second=Math.Min(second,dist);
                    }
                }
            }
            finally {foreach(var c in contours)c.Dispose(); contours.Clear();}
            if(n>1 && follow && first<26 && second>first+18){Blue=best;n=1;}
            if(pen){if(n==1){lastTip=Blue;stale=0;}else stale++;}
            if(n>1){Reason="MULTIPLE OBJECTS";Blue=null;}
            if(n!=1)return false;
            Reason=pen?"ring":"cap";return true;
        }

        // Normalize perspective to the horizontal cap. Height cancels at a common ray depth.
        public bool CapAngle(Func<Point,Ray> ray,Func<Vector3,Point> project,Vector3 right,out float degrees)
        {
            degrees=0; Reason="LOOK DOWN";
            if(Blue==null) return false;
            var center=ray(Blue);
            if(center.direction.y>-.72f)return false;
            var offset=ray(new Point(Blue.x+diameter*.5,Blue.y));
            if(offset.direction.y>-.55f)return false;
            var middle=center.GetPoint(-1/center.direction.y);
            float radius=(offset.GetPoint(-1/offset.direction.y)-middle).magnitude;
            if(radius<.009f || radius>.25f)return false;
            Vector3 forward=Vector3.Cross(right,Vector3.up);
            Point Corner(float x,float y)=>project(middle+(right*x+forward*y)*radius);
            var a=Corner(-1,1);var b=Corner(1,1);var c=Corner(1,-1);var d=Corner(-1,-1);
            if(a==null || b==null || c==null || d==null)return false;
            using var from=new MatOfPoint2f(a,b,c,d);
            using var to=new MatOfPoint2f(new Point(0,0),new Point(64,0),new Point(64,64),new Point(0,64));
            using var warp=Geometry.getPerspectiveTransform(from,to);
            Imgproc.warpPerspective(hsv,patch,warp,new Size(64,64));
            patch.get(0,0,data);
            float energy=0;
            int chromatic=0;
            for(int j=0;j<R;j++)
            {
                float mean=0;
                for(int i=0;i<N;i++)
                {
                    float t=i*2*Mathf.PI/N;
                    int x=Mathf.RoundToInt(32+(3+j*2.45f)*Mathf.Cos(t));
                    int y=Mathf.RoundToInt(32-(3+j*2.45f)*Mathf.Sin(t));
                    int k=(64*y+x)*3;
                    if(data[k]>=91 && data[k]<=158 && data[k+1]>=60)chromatic++;
                    float v=-data[k+1]+.25f*data[k+2];
                    signal[j*N+i]=v;mean+=v/N;
                }
                for(int i=0;i<N;i++){float v=signal[j*N+i]-=mean;energy+=v*v;}
            }
            Reason="SHOW CAP PRINT";
            if(chromatic<N*R*.35f || energy<N*R*12*12)return false;
            float norm=1/Mathf.Sqrt(energy);
            for(int i=0;i<signal.Length;i++)signal[i]*=norm;
            if(!initialized)Array.Copy(signal,basis,signal.Length);
            int peak=0;
            for(int s=0;s<N;s++)
            {
                float sum=0;
                for(int j=0;j<R;j++)
                for(int i=0;i<N;i++)sum+=basis[j*N+i]*signal[j*N+(i+s)%N];
                scores[s]=sum;if(sum>scores[peak])peak=s;
            }
            Score=scores[peak];
            Reason="UNCLEAR ANGLE";
            if(scores[peak]<.58f)return false;
            for(int i=0;i<N;i++)
            {
                int diff=Math.Abs(peak-i);
                if(Math.Min(diff,N-diff)>4 && scores[i]>scores[peak]-.085f)return false;
            }
            initialized=true; Reason="print";
            float left=scores[(peak+N-1)%N],rightScore=scores[(peak+1)%N];
            float shift=.5f*(rightScore-left)/Mathf.Max(.0001f,2*scores[peak]-left-rightScore);
            degrees=(peak+shift)*360/N;
            float rad=degrees*Mathf.Deg2Rad;
            LineEnd=Corner(.9f*Mathf.Cos(rad),.9f*Mathf.Sin(rad));
            return true;
        }
        public static bool Plane(Ray ray,Vector3 origin,Vector3 right,out Vector2 xy)
        {
            xy=default;
            if(ray.direction.y>=-.20f)return false;
            float t=(origin.y-ray.origin.y)/ray.direction.y;
            if(t<=0 || t>1.3f)return false;
            var d=ray.GetPoint(t)-origin;
            xy=new Vector2(Vector3.Dot(d,right),Vector3.Dot(d,Vector3.Cross(right,Vector3.up)));
            return xy.magnitude<=.40f;
        }
        public void Dispose(){patch.Dispose();hsv.Dispose();mask.Dispose();tree.Dispose();}
    }

    public sealed class BottleTurn
    {
        public float Degrees {get;private set;}
        public int Count {get;private set;}
        float prev;
        double last=-1;
        public void Hold(){Count=0; last=-1;}
        public bool Step(float angle,double now)
        {
            float delta=Mathf.DeltaAngle(prev,angle);
            if(now-last>.25 || now<=last || Mathf.Abs(delta)>30) Hold();
            if(Count==3) Degrees+=delta;
            Count=Math.Min(3,Count+1); prev=angle; last=now;
            return Count==3;
        }
    }
}
