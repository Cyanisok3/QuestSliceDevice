using System;
using UnityEditor;
using UnityEngine;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.ImgprocModule;
using OpenCVForUnity.GeometryModule;
using Point=OpenCVForUnity.CoreModule.Point;

namespace SliceLab
{
    public static class CardChecks
    {
        [MenuItem("SliceLab/Run card checks")]
        public static void Run() => Debug.Log(Check());
        static void Require(bool value,string message)
        {
            if (!value) throw new InvalidOperationException(message);
        }
        public static string Check()
        {
            var m=new CardSlice();
            CommandInput X(float x,double t)=>new CommandInput("card",CardSlice.Frame,t,true,x);
            var angle=new CommandInput("bottle","desk",1,true,yaw:.4f);
            var evt=new CommandInput("pen","desk",1,true,trigger:"release");
            Require(angle.X==null && evt.Yaw==null && evt.Trigger=="release","missing axes");
            Require(m.Apply(X(.04f,0)) && m.Apply(X(.14f,1)) && Mathf.Abs(m.Cut-.30f)<1e-5f,"gain");
            Require(!m.Apply(X(.11f,.5)) && !m.Apply(angle),"out of order or wrong device");
            Require(!m.Apply(new CommandInput("card",CardSlice.Frame,2,false)) && !m.Tracking,"invalid");
            Require(m.Apply(X(.18f,3)) && Mathf.Abs(m.Cut-.30f)<1e-5f,"jump after loss");
            Require(m.Apply(X(.30f,4)) && m.Cut==.6f,"clamp");
            Require(!m.Apply(new CommandInput("card",CardSlice.Frame,5,true,y:.3f)) && m.Cut==.6f,"missing x");
            var prior=new SliceMapping(new Profile{proxyId="phone",surfaceId="desk",relation="supportedBy",
                command="SetClippingPlaneOffset",travelM=.2f,axis=Vector3.right,gain=3,limitM=.6f});
            prior.Apply(new PoseSample{id="phone",tracked=true});
            prior.Apply(new PoseSample{id="phone",tracked=true,position=new Vector3(.1f,0,.1f),seconds=1});
            Require(Mathf.Abs(prior.OffsetM-.30f)<1e-5f,"phone regression");

            using var card=new Mat(108,171,CvType.CV_8UC1,new Scalar(237));
            using var frame=new Mat(800,800,CvType.CV_8UC1);
            var pos=new Vector3(0,.36f,-.18f);
            var camera=Quaternion.LookRotation(-pos,Vector3.up);
            Ray RayFor(Point p)=>new Ray(pos,camera*new Vector3(((float)p.x-400)/540,(400-(float)p.y)/540,1));
            Point Project(Vector3 v)
            {
                var a=Quaternion.Inverse(camera)*(v-pos);
                return new Point(400+540*a.x/a.z,400-540*a.y/a.z);
            }
            void Draw(float x,float z)
            {
                Point Corner(float dx,float dz)=>Project(new Vector3(x+dx*.0428f,0,z+dz*.027f));
                using var from=new MatOfPoint2f(new Point(0,0),new Point(170,0),new Point(170,107),new Point(0,107));
                using var to=new MatOfPoint2f(Corner(-1,1),Corner(1,1),Corner(1,-1),Corner(-1,-1));
                using var warp=Geometry.getPerspectiveTransform(from,to);
                Imgproc.warpPerspective(card,frame,warp,new Size(800,800),Imgproc.INTER_LINEAR,Core.BORDER_CONSTANT,new Scalar(42));
            }
            using var desk=new DeskCard();
            Draw(0,0);
            Require(desk.Find(frame,RayFor,.0856f),"No initial quad");
            frame.setTo(new Scalar(42));
            Require(!desk.Find(frame,RayFor,.0856f,Project,.1f) && desk.Outline!=null &&
                !desk.Lock(frame,Project,.0856f),"stale candidate");
            Require(!desk.Find(frame,RayFor,.0856f,Project,.4f) && desk.Outline==null,"stale outline");
            Draw(0,0);
            Require(desk.Find(frame,RayFor,.0856f),"re-detect");
            Require(!desk.Lock(frame,Project,.0856f),"plain card accepted");
            Imgproc.circle(card,new Point(59,58),21,new Scalar(10),-1);
            Imgproc.putText(card,"5K",new Point(68,76),0,1.4,new Scalar(65),4);
            Imgproc.line(card,new Point(20,18),new Point(150,24),new Scalar(30),6);
            Draw(0,0);
            Require(desk.Find(frame,RayFor,.0856f) && desk.Lock(frame,Project,.0856f),"template lock");
            Require(desk.Track(frame,Project) && desk.Travel.magnitude<.002f,"origin");
            Imgproc.rectangle(frame,new Point(320,330),new Point(398,470),new Scalar(12),-1);
            Require(desk.Track(frame,Project,true) && desk.Match=="partial" && desk.Travel.magnitude<.004f,
                "partial match "+desk.Match+" "+desk.Score+" "+desk.Travel);
            frame.setTo(new Scalar(42));
            Require(!desk.Track(frame,Project,true),"partial on blank");
            Draw(.10f,0);
            Require(desk.Track(frame,Project),"10cm match "+desk.Score);
            float x1=desk.Travel.x;
            Require(Mathf.Abs(x1-.1f)<.005f,"10cm error "+x1);
            Draw(.10f,.06f);
            Require(desk.Track(frame,Project) && Mathf.Abs(desk.Travel.x-x1)<.003f,"cross-talk");
            pos=new Vector3(.04f,.38f,-.22f);
            camera=Quaternion.LookRotation(new Vector3(.1f,0,.04f)-pos,Vector3.up);
            Draw(.1f,.06f);
            Require(desk.Track(frame,Project) && Mathf.Abs(desk.Travel.x-x1)<.004f,"head movement "+desk.Travel);
            float head=desk.Travel.x;
            frame.setTo(new Scalar(42));
            Require(!desk.Track(frame,Project),"occlusion");
            Draw(.18f,0);
            Require(desk.Track(frame,Project) && Mathf.Abs(desk.Travel.x-.18f)<.006f,"recovery "+desk.Travel+" "+desk.Score);
            CheckTools();
            return $"PASS input, phone, acquisition, partial, blank, recovery gate, pen, bottle, CSV. mm: x1={1000*x1:F1}, head+cross={1000*head:F1}, x2={desk.Travel.x*1000:F1}";
        }
        static void CheckTools()
        {
            var gate=new RecoveryGate();gate.Reset(true);
            Vector2 p=Vector2.right*.1f;
            Require(!gate.Step(false,p,1) && !gate.Step(true,p,1.04) && !gate.Step(false,p,1.081),"41ms spike");
            Require(!gate.Step(true,p,2) && !gate.Step(true,p,2.04) && gate.Step(true,p,2.08)
                && !gate.Step(true,-p,2.12) && !gate.Step(true,-p,3),"three frames / gap");
            using var tools=new DeskTools();
            using var f=new Mat(800,800,CvType.CV_8UC4,new Scalar(235,235,235,255));
            Require(!tools.Detect(f,true),"blank pen");
            var blue=new Scalar(75,46,185,255);
            f.setTo(new Scalar(42,42,42,255));
            Imgproc.rectangle(f,new Point(394,310),new Point(406,396),blue,-1);
            Require(!tools.Detect(f,true),"missing ring");
            Imgproc.rectangle(f,new Point(394,397),new Point(406,403),new Scalar(225,225,225,255),-1);
            Require(tools.Detect(f,true) && tools.Blue.y==400 && !tools.Detect(f,false),"white ring");
            Imgproc.rectangle(f,new Point(430,310),new Point(442,396),blue,-1);
            Imgproc.rectangle(f,new Point(430,397),new Point(442,403),new Scalar(225,225,225,255),-1);
            Require(tools.Detect(f,true) && Math.Abs(tools.Blue.x-400)<2,"nearby ring continuity");
            tools.Zero();
            Require(!tools.Detect(f,true),"ambiguous pen");
            var eye=new Vector3(0,.5f,0);
            Ray Down(Point p)=>new Ray(eye,new Vector3(((float)p.x-400)/600,-1,(400-(float)p.y)/600));
            Point Project(Vector3 v)=>new Point(400+600*v.x/(eye.y-v.y),400-600*v.z/(eye.y-v.y));
            bool Cap(out float angle)
            {
                angle=0;return tools.Detect(f,false) && tools.CapAngle(Down,Project,Vector3.right,out angle);
            }
            void DrawCap(int x,int y)
            {
                f.setTo(new Scalar(42,42,42,255));
                Imgproc.circle(f,new Point(400,400),34,blue,-1);
                if(x!=0 || y!=0)Imgproc.circle(f,new Point(400+x,400+y),7,new Scalar(160,160,160,255),-1);
            }
            DrawCap(0,0);Require(!Cap(out _),"plain cap");
            DrawCap(14,0);Require(Cap(out float a) && Mathf.Abs(Mathf.DeltaAngle(0,a))<1,"cap origin "+tools.Reason);
            DrawCap(0,-14);Require(Cap(out float b) && Mathf.Abs(Mathf.DeltaAngle(90,b))<3,"cap turn "+b+" "+tools.Reason);
            DrawCap(0,0);Require(!Cap(out _),"missing print");
            DrawCap(14,0);Require(Cap(out float back) && Mathf.Abs(Mathf.DeltaAngle(0,back))<1,"return");
            tools.Zero();
            Imgproc.circle(f,new Point(386,400),7,new Scalar(160,160,160,255),-1);
            Require(!Cap(out _),"symmetric print");
            foreach(var o in new[]{new Vector3(.1f,.55f,-.2f),new Vector3(-.13f,.52f,-.14f)})
            {
                Ray To(float x,float y,float z)=>new Ray(o,new Vector3(x,y,z)-o);
                Require(DeskTools.Plane(To(.1f,0,.07f),Vector3.zero,Vector3.right,out var xy)
                    && (xy-new Vector2(.1f,.07f)).magnitude<.0001f,"pen geometry");
            }
            var turn=new BottleTurn();
            Require(!turn.Step(179,0) && !turn.Step(179,.05) && turn.Step(179,.1)
                && turn.Step(-177,.15) && Mathf.Abs(turn.Degrees-4)<.001f,"wrap");
            turn.Hold();turn.Step(90,.4);turn.Step(90,.45);
            Require(turn.Step(90,.5) && Mathf.Abs(turn.Degrees-4)<.001f,"bottle rebase");
            using var log=new TrackingSession(Application.temporaryCachePath);
            log.Row(1,123,"card","HAND","lock",true,true,"full",.9,.01f,0,.03f,null,null,Vector3.zero,85.6f,2);
            string[] lines;
            using(var file=new System.IO.FileStream(log.FileName,System.IO.FileMode.Open,System.IO.FileAccess.Read,System.IO.FileShare.ReadWrite))
            using(var reader=new System.IO.StreamReader(file))
                lines=reader.ReadToEnd().TrimEnd().Split('\n');
            Require(lines.Length==2 && lines[1].Split(',').Length==33 && lines[1].Contains(",30.00,"),"csv");
            log.Dispose();System.IO.File.Delete(log.FileName);
        }
    }
}
