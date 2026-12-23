using System;
using System.Collections.Generic;
using UnityEngine;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.GeometryModule;
using OpenCVForUnity.ImgprocModule;
using Point = OpenCVForUnity.CoreModule.Point;

namespace SliceLab
{
    // All OpenCV coordinates use a top-left origin. The desk normal is world up.
    public sealed class DeskCard : IDisposable
    {
        readonly Mat edges=new Mat(), hierarchy=new Mat(), flat=new Mat(), scores=new Mat();
        readonly List<MatOfPoint> contours=new List<MatOfPoint>();
        readonly MatOfPoint2f approx=new MatOfPoint2f();
        Mat pattern;
        const int W=440,H=260, U=110,V=130; // 1 mm per rectified pixel
        public Vector3 Origin { get; private set; }
        public Vector3 Right { get; private set; }
        public Vector3 Forward => Vector3.Cross(Right,Vector3.up);
        public Point[] Outline {get;private set;}
        public bool Locked => pattern!=null;
        public double Score {get; private set;}
        public float ShortEdge {get;private set;}
        readonly Vector3[] corners=new Vector3[4];
        float seenUntil=-1;
        bool fresh;
        public string Match {get;private set;}="none";
        public Vector2 Travel {get;private set;}
        public string Status {get;private set;}="CENTER CARD";
        public void Reset()
        {
            pattern?.Dispose(); pattern=null; Outline=null; Score=0; Travel=default;
            seenUntil=-1; fresh=false; Match="none"; Status="CENTER CARD";
        }

        public bool Find(Mat gray, Func<Point,Ray> ray, float width,Func<Vector3,Point> project=null,float now=0)
        {
            if (Locked) throw new InvalidOperationException("Release template before calibration");
            Outline=null; fresh=false;
            Status="CENTER CARD";
            Imgproc.GaussianBlur(gray,edges,new Size(5,5),1);
            Imgproc.Canny(edges,edges,32,85);
            Imgproc.dilate(edges,edges,kernel);
            Imgproc.findContours(edges,contours,hierarchy,Imgproc.RETR_LIST,Imgproc.CHAIN_APPROX_SIMPLE);
            float best=0;
            try
            {
                foreach(var contour in contours)
                {
                    var bounds=Geometry.boundingRect(contour);
                    if (bounds.width<gray.cols()*.060 || bounds.height<gray.rows()*.030 ||
                        bounds.width>gray.cols()*.58 || bounds.x<3 || bounds.y<3 ||
                        bounds.x+bounds.width>=gray.cols()-3 || bounds.y+bounds.height>=gray.rows()-3) continue;
                    float dx=(bounds.x+bounds.width*.5f)/gray.cols()-.5f;
                    float dy=(bounds.y+bounds.height*.5f)/gray.rows()-.5f;
                    if (Mathf.Abs(dx)>.46f || Mathf.Abs(dy)>.46f) continue;
                    using var curve=new MatOfPoint2f(contour.toArray());
                    Geometry.approxPolyDP(curve,approx,.023*Geometry.arcLength(curve,true),true);
                    if (approx.total()!=4) continue;
                    var pts=approx.toArray();
                    Vector3[] q=new Vector3[4];
                    bool ok=true;
                    for(int j=0;j<4;j++)
                    {
                        var d=ray(pts[j]).direction;
                        if(d.y>-.23f){ok=false;break;}
                        q[j]=d/(-d.y); // intersection with plane one metre below the camera
                    }
                    if(!ok) continue;
                    var a=q[1]-q[0]; var b=q[2]-q[1]; var c=q[3]-q[2]; var e=q[0]-q[3];
                    if(Vector3.Dot(a.normalized,c.normalized)>-.94f || Vector3.Dot(b.normalized,e.normalized)>-.94f ||
                       Mathf.Abs(Vector3.Dot(a.normalized,b.normalized))>.23f) continue;
                    var side1=(a-c)*.5f; var side2=(b-e)*.5f;
                    var major=side1.magnitude>side2.magnitude?side1:side2;
                    float ratio=Mathf.Min(side1.magnitude,side2.magnitude)/major.magnitude;
                    float height=width/major.magnitude;
                    if (!(ratio>.42f && ratio<.88f && height>.12f && height<.90f)) continue;
                    var center=(q[0]+q[1]+q[2]+q[3])*.25f;
                    if ((q[0]+q[2]-q[1]-q[3]).magnitude>major.magnitude*.14f) continue;
                    float merit=bounds.width*bounds.height/(1+50*(dx*dx+dy*dy)+4*Mathf.Abs(.63f-ratio));
                    if(merit<=best) continue;
                    var direction=major.normalized;
                    var rightRay=ray(new Point(gray.cols()*.7,gray.rows()*.5)).direction;
                    var leftRay=ray(new Point(gray.cols()*.3,gray.rows()*.5)).direction;
                    if(Vector3.Dot(direction,rightRay-leftRay)<0) direction=-direction;
                    best=merit; Outline=pts; Right=direction;
                    Origin=ray(pts[0]).origin+center*height;
                    for(int j=0;j<4;j++) corners[j]=ray(pts[j]).origin+q[j]*height;
                    ShortEdge=width*ratio;
                    Status="B  LOCK CARD";
                }
            }
            finally { foreach(var contour in contours) contour.Dispose(); contours.Clear(); }
            if(Outline!=null) {fresh=true;seenUntil=now+.30f;return true;}
            if(project!=null && now<seenUntil)
            {
                var held=new Point[4];
                for(int i=0;i<4;i++)
                {
                    var p=project(corners[i]);
                    if(p==null || p.x<0 || p.y<0 || p.x>=gray.cols() || p.y>=gray.rows()) return false;
                    held[i]=p;
                }
                Outline=held; Status="B  WAIT FOR GREEN";
            }
            return false;
        }

        readonly Mat kernel=Imgproc.getStructuringElement(Imgproc.MORPH_RECT,new Size(3,3));
        readonly MatOfPoint2f dst=new MatOfPoint2f(new Point(0,0),new Point(W,0),new Point(W,H),new Point(0,H));
        readonly MatOfPoint2f src=new MatOfPoint2f();
        bool Rectify(Mat gray,Func<Vector3,Point> project)
        {
            Point At(int x,int y)=>project(Origin+Right*((x-U)*.001f)+Forward*((V-y)*.001f));
            var pts=new[]{At(0,0),At(W,0),At(W,H),At(0,H)};
            foreach(var p in pts) if(p==null || !(Math.Abs(p.x)<gray.cols()*5 && Math.Abs(p.y)<gray.rows()*5)) return false;
            src.fromArray(pts);
            using var warp=Geometry.getPerspectiveTransform(src,dst);
            Imgproc.warpPerspective(gray,flat,warp,new Size(W,H),Imgproc.INTER_LINEAR,Core.BORDER_CONSTANT,new Scalar(0));
            return true;
        }

        public bool Lock(Mat gray, Func<Vector3,Point> project, float width)
        {
            if(Locked || !fresh || Outline==null || !Rectify(gray,project)) return false;
            int x=Mathf.RoundToInt(width*365), y=Mathf.RoundToInt(ShortEdge*360);
            using var patch=flat.submat(V-y,V+y+1,U-x,U+x+1);
            using var mean=new MatOfDouble();
            using var sd=new MatOfDouble();
            Core.meanStdDev(patch,mean,sd);
            if(sd.toArray()[0]<12) {Status="NEED MORE TEXTURE";return false;}
            pattern=patch.clone();
            Score=1; Travel=default; Match="lock"; Status="TRACKING";
            return true;
        }

        static bool Unique(Mat map,int x,int y,double limit,int radius)
        {
            using(var region=map.submat(Math.Max(0,y-radius),Math.Min(map.rows(),y+radius+1),
                Math.Max(0,x-radius),Math.Min(map.cols(),x+radius+1))) region.setTo(new Scalar(-1));
            return Core.minMaxLoc(map).maxVal<=limit;
        }

        // Only bridge a small occlusion near the previous position. A full
        // template must return before we can reacquire after loss.
        readonly Vector2Int[] votes=new Vector2Int[4];
        readonly double[] strengths=new double[4];
        bool Local(out int x,out int y)
        {
            int w=pattern.cols()/2,h=pattern.rows()/2;
            int px=U+Mathf.RoundToInt(Travel.x*1000)-w,py=V-Mathf.RoundToInt(Travel.y*1000)-h;
            int n=0;
            x=y=0;
            for(int i=0;i<4;i++)
            {
                int ox=(i%2)*(w+1),oy=(i/2)*(h+1);
                int l=Math.Max(0,px+ox-18),t=Math.Max(0,py+oy-18);
                int r=Math.Min(W,px+ox+w+18),b=Math.Min(H,py+oy+h+18);
                if(r-l<w || b-t<h) continue;
                using var tile=pattern.submat(oy,oy+h,ox,ox+w);
                using var roi=flat.submat(t,b,l,r);
                Imgproc.matchTemplate(roi,tile,scores,Imgproc.TM_CCOEFF_NORMED);
                var pk=Core.minMaxLoc(scores);
                int u=(int)pk.maxLoc.x,v=(int)pk.maxLoc.y;
                if(pk.maxVal<.78 || !Unique(scores,u,v,pk.maxVal-.06,5)) continue;
                votes[n]=new Vector2Int(l+u-ox,t+v-oy); strengths[n++]=pk.maxVal;
            }
            int best=1;
            for(int i=0;i<n;i++)
            {
                int count=0; var sum=Vector2Int.zero; double strength=0;
                for(int j=0;j<n;j++) if((votes[i]-votes[j]).sqrMagnitude<=9)
                { count++; sum+=votes[j]; strength+=strengths[j]; }
                if(count<=best) continue;
                best=count; x=Mathf.RoundToInt((float)sum.x/count); y=Mathf.RoundToInt((float)sum.y/count);
                Score=strength/count;
            }
            return best>=2 && best*2>n && x>=0 && y>=0 && x+pattern.cols()<=W && y+pattern.rows()<=H;
        }

        public bool Track(Mat gray, Func<Vector3,Point> project,bool allowLocal=false)
        {
            Status="LOST - HOLD"; Score=0; Match="none";
            if(!Locked || !Rectify(gray,project)) return false;
            Imgproc.matchTemplate(flat,pattern,scores,Imgproc.TM_CCOEFF_NORMED);
            var peak=Core.minMaxLoc(scores);
            Score=peak.maxVal;
            int x=(int)peak.maxLoc.x, y=(int)peak.maxLoc.y;
            bool full=Score>=.68 && Unique(scores,x,y,Score-.07,10);
            if(!full && (!allowLocal || !Local(out x,out y))) return false;
            // Reject peaks whose template extends outside the current camera image.
            foreach(int i in new[]{x,x+pattern.cols()-1})
            foreach(int j in new[]{y,y+pattern.rows()-1})
            {
                var p=project(Origin+Right*((i-U)*.001f)+Forward*((V-j)*.001f));
                if(p==null || p.x<1 || p.y<1 || p.x>=gray.cols()-1 || p.y>=gray.rows()-1) return false;
            }
            Travel=new Vector2(x+pattern.cols()/2-U,V-y-pattern.rows()/2)*.001f;
            Match=full?"full":"partial"; Status="TRACKING";
            return true;
        }

        public void Dispose()
        {
            Reset(); edges.Dispose(); hierarchy.Dispose(); flat.Dispose(); scores.Dispose();
            approx.Dispose(); kernel.Dispose(); src.Dispose(); dst.Dispose();
        }
    }
}
