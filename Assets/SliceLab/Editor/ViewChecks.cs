using System;
using UnityEngine;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.ImgprocModule;
using OpenCVForUnity.ObjdetectModule;
using Point=OpenCVForUnity.CoreModule.Point;

namespace SliceLab
{
    public static class ViewChecks
    {
        static void CheckThat(bool ok,string why){if(!ok)throw new InvalidOperationException(why);}
        public static string Check()
        {
            var s=new ViewSearch();
            using var cap=new CapMarker();
            using var frame=new Mat(1280,1280,CvType.CV_8UC1);
            using var crop=new Mat();
            using var dict=Objdetect.getPredefinedDictionary(Objdetect.DICT_4X4_50);
            using var tag=new Mat();
            Objdetect.generateImageMarker(dict,0,42,tag,1);
            double t=0;
            Ray RayAt(Point p)
            {
                Vector2 sensor=s.ToSensor(new Vector2((float)p.x/800,(float)p.y/800));
                return new Ray(new Vector3(0,.4f,0),new Vector3(sensor.x-.5f,-.6f,.5f-sensor.y));
            }
            bool Read(int x,int y)
            {
                frame.setTo(new Scalar(238));
                if(x>0)
                {
                    using var region=frame.submat(y-21,y+21,x-21,x+21);
                    tag.copyTo(region);
                }
                s.Begin(1280,1280,800,true);
                int w=Mathf.RoundToInt(s.Span*1280),left=Mathf.RoundToInt(s.Origin.x*1280);
                int top=Mathf.RoundToInt((1-s.BlitOffset.y-s.Span)*1280);
                using var sample=frame.submat(top,top+w,left,left+w);
                Imgproc.resize(sample,crop,new Size(800,800),0,0,Imgproc.INTER_AREA);
                Vector2 hint=s.ToLocal(s.Prior??Vector2.zero)*800;
                bool valid=cap.Read(crop,RayAt,Vector3.right,t+=.05,s.Pass=="follow"?new Point(hint.x,hint.y):null);
                if(!cap.Visible){s.Miss();return false;}
                var center=Vector2.zero;
                foreach(var pt in cap.Box)center+=s.ToSensor(new Vector2((float)pt.x/800,(float)pt.y/800))*.25f;
                s.Observe(center);
                CheckThat((center*1280-new Vector2(x,y)).magnitude<2,"crop translation");
                return valid;
            }
            CheckThat(!Read(640,640) && !Read(640,640) && Read(640,640),"center");
            int n=0;
            for(int y=665;y<=1215;y+=25)
            {
                CheckThat(Read(640,y) && Mathf.Abs(cap.Degrees)<1,"slide "+y+" "+cap.State);n++;
            }
            CheckThat(s.OutsideOld && s.Edge=="bottom","edge");
            CheckThat(!Read(-1,-1) && !s.Target.HasValue,"blank");
            CheckThat(Read(640,1215),"one missed frame");
            for(int j=0;j<4;j++)CheckThat(!Read(-1,-1),"prolonged loss");
            int found=0;
            for(int i=0;i<8 && found==0;i++)if(Read(1140,1140))found=i+1;
            CheckThat(found>=3 && found<=5,"wide reacquire "+found);
            using var rgba=new Mat(800,800,CvType.CV_8UC4,new Scalar(31,31,31,255));
            using var tools=new DeskTools();
            Imgproc.rectangle(rgba,new Point(698,679),new Point(710,749),new Scalar(75,46,185,255),-1);
            Imgproc.rectangle(rgba,new Point(698,750),new Point(710,756),new Scalar(216,216,216,255),-1);
            CheckThat(tools.Detect(rgba,true) && tools.Blue.y==753,"peripheral pen");
            var guard=new HeadMotion();guard.Sample(Quaternion.identity,0);
            guard.Sample(Quaternion.Euler(0,8,0),.05);CheckThat(guard.Moving,"turn");
            guard.Sample(Quaternion.Euler(0,8,0),.23);CheckThat(!guard.Moving,"settled");
            var guide=new ExperimentGuide();
            foreach(var m in new[]{"pen","bottle","card"})
            {
                guide.Select(m);guide.JumpToView();
                CheckThat(guide.Current.Phase=="VIEW" && guide.Next() && guide.Tick(5) && guide.Tick(3) && guide.Done,"jump");
            }
            return $"PASS tag {n} frames to 1215/1280, loss/return in {found} frames, peripheral pen, turn guard, three view trials";
        }
    }
}
