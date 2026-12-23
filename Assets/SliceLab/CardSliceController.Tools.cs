using UnityEngine;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.ImgprocModule;
using Point=OpenCVForUnity.CoreModule.Point;

namespace SliceLab
{
    public sealed partial class CardSliceController
    {
        readonly RecoveryGate gate=new RecoveryGate();
        TrackingSession session;
        DeskTools tools;
        CapMarker marker;
        readonly PenScale scale=new PenScale();
        bool useMarker;
        BottleTurn turn=new BottleTurn();
        string mode="card",phase="BASE";
        bool pressed;

        void Record(string action,bool raw=false,bool valid=false,string match="",double? score=null,
            Vector2? xy=null,float? yaw=null,bool? contact=null)
        {
            bool locked=desk!=null && desk.Locked;
            session?.Row(Time.realtimeSinceStartupAsDouble,capture.Ticks,locked?mode:"scan",phase,action,
                raw,valid,match,score,xy?.x,xy?.y,study!=null?study.Cut:locked && mode=="card"?mapping?.Cut:null,
                yaw,contact,pose.rotation.eulerAngles,edgeMm,action=="frame"?(Time.realtimeSinceStartup-frameStart)*1000:0,
                mode=="pen"?scale.Gain:1,mode=="pen" && xy.HasValue?scale.Correct(xy.Value):(Vector2?)null,
                (mode=="phone" || mode=="bottle" && useMarker)?marker.Side*search.Span*(native?native.width:Width)/Width:(float?)null,renderHz,mobile?mobile.renderScale:1,
                mode=="phone"?49:mode=="bottle" && useMarker?CapMarker.BlackMm:(float?)null,study!=null?"task_"+study.Index:locked?guide.Key:"scan",
                search,motion.Speed);
        }
        void EndMode()
        {
            Measured?.Invoke(new CommandInput(mode,CardSlice.Frame,seconds+.0001,false));
            pressed=false; gate.Reset(); turn.Hold();
            marker.Hold();DrawTarget(false);
            search.Reset();motion.Reset();
        }
        void SuspendTracking()
        {
            if(desk==null || !desk.Locked)return;
            EndMode();
            if(mode=="card") Emit(false,seconds+.0002,false,"no_camera");
            else
            {
                Record("no_camera");
                if(rgba!=null && !rgba.empty())
                {
                    rgba.setTo(navy);
                    ToolOverlay("NO CAMERA","HOLD",false);
                }
            }
        }
        void OnApplicationPause(bool paused)
        {
            this.paused=paused;
            timing.Break();
            if(study==null && paused && mode=="pen" && guide.Period!=0){guide.Back();SyncStep();}
            if(study!=null){study.Hold(Clock,paused);StudyLog(paused?"pause":"resume");}
            if(paused && online) {online=false;SuspendTracking();}
            Record(paused?"pause":"resume");
        }
        void OnApplicationQuit(){Record("quit");session?.Dispose();}

        void ToolButtons()
        {
            if(OVRInput.GetDown(OVRInput.RawButton.X)) Switch("pen");
            else if(OVRInput.GetDown(OVRInput.RawButton.Y)) Switch("bottle");
            else if(panel==null && mode=="card" && OVRInput.GetDown(OVRInput.RawButton.RThumbstick))
            {
                phase=phase=="BASE"?"HEAD":phase=="HEAD"?"HAND":phase=="HAND"?"END":"BASE";
                Record("phase"); lastBanner=0;
                Debug.Log("[Card] phase "+phase);
            }
        }
        void Switch(string next)
        {
            EndMode();mode=next;phase="BASE";
            useMarker=next=="bottle" && OVRInput.Get(OVRInput.RawAxis1D.LHandTrigger)<.8f;
            marker.Reset();scale.Reset();
            tools.Zero();turn=new BottleTurn();lastTracked=false;nextReport=0;
            if(cloud)cloud.gameObject.SetActive(false);
            Record("select");
            StartGuide();
            Debug.Log("[Tools] selected "+mode);
        }
        void ToolFrame()
        {
            bool pen=mode=="pen";
            if(!pen && useMarker)
            {
                Imgproc.cvtColor(rgba,gray,Imgproc.COLOR_RGBA2GRAY);
                Point hint=search.Pass=="follow" && search.Prior.HasValue?Local(search.Prior.Value):null;
                bool tracked=marker.Read(gray,RayFor,desk.Right,seconds,hint);
                ObserveBox(marker.Visible?marker.Box:null);
                Measured?.Invoke(new CommandInput(mode,CardSlice.Frame,seconds,tracked,
                    yaw:tracked?marker.Degrees*Mathf.Deg2Rad:(float?)null));
                Record("frame",marker.Visible,tracked,marker.State,null,null,marker.Zeroed?marker.Degrees:(float?)null);
                ShowReading(marker.State,tracked);
                if(nativeView)Outline(tracked,marker.Visible?marker.Box:null);
                else
                {
                    if(marker.Visible)for(int i=0;i<4;i++)Imgproc.line(rgba,marker.Box[i],marker.Box[(i+1)%4],tracked?mint:amber,2);
                    ToolOverlay(marker.State,$"{marker.Degrees:F1} deg",tracked);
                }
                lastTracked=tracked;
                return;
            }
            if(pen)tools.SetTipHint(search.Prior.HasValue?Local(search.Prior.Value):null);
            bool seen=tools.Detect(rgba,pen);
            if(seen)search.Observe(Sensor(tools.Blue));else search.Miss();
            string reason=tools.Reason;
            bool valid;
            string label,value;
            if(pen)
            {
                bool down=OVRInput.Get(OVRInput.RawAxis1D.LIndexTrigger)>.55f;
                Vector2 xy=default;
                bool located=seen && DeskTools.Plane(RayFor(tools.Blue),desk.Origin+Vector3.up*.005f,desk.Right,out xy);
                valid=gate.Step(down && located,xy,seconds);
                string change=pressed==down?null:down?"press":"release";
                pressed=down;
                if(study==null && guide.Period==1 && ((guide.Index>=1 && guide.Index<=4) || guide.Index==6))scale.Push(valid,xy);
                var corrected=scale.Correct(xy);
                Measured?.Invoke(new CommandInput(mode,CardSlice.Frame,seconds,valid,
                    valid?corrected.x:(float?)null,valid?corrected.y:(float?)null,trigger:change));
                label=!seen?reason:!located?"CHECK DESK":!down?"READY - L TRIGGER":valid?"CONTACT":"CHECKING";
                value=valid?$"X {xy.x*1000:F0}   Y {xy.y*1000:F0} mm":"HOLD";
                Record(change??"frame",located,valid,label,null,located?xy:(Vector2?)null,null,down);
                ShowReading(label,valid,corrected);
            }
            else
            {
                float angle=0;
                bool pair=seen && tools.CapAngle(RayFor,Project,desk.Right,out angle);
                if(!pair)turn.Hold();
                valid=pair && turn.Step(angle,seconds);
                Measured?.Invoke(new CommandInput(mode,CardSlice.Frame,seconds,valid,
                    yaw:valid?turn.Degrees*Mathf.Deg2Rad:(float?)null));
                label=!pair?tools.Reason:valid?"ROTATION":"CHECKING";
                value=$"{turn.Degrees:F1} deg   Y ZERO";
                Record("frame",pair,valid,label,tools.Score,null,turn.Degrees);
                ShowReading(label,valid);
            }
            if(nativeView)DrawTarget(valid,seen?tools.Blue:null,seen?tools.LineEnd:null);
            else if(seen)
            {
                if(!pen && tools.LineEnd!=null) Imgproc.line(rgba,tools.Blue,tools.LineEnd,mint,2);
                Imgproc.circle(rgba,tools.Blue,10,valid?mint:amber,2);
            }
            ToolOverlay(label,value,valid);
            if(valid!=lastTracked || Time.unscaledTime>=nextReport)
            {
                Debug.Log($"[Tools] {mode} {label} {value}"); nextReport=Time.unscaledTime+.5f;
            }
            lastTracked=valid;
        }
        void ToolOverlay(string label,string value,bool valid)
        {
            if(nativeView)return;
            if(panel==null)
            {
            int top=Mathf.Max(4,height/2-225);
            Imgproc.rectangle(rgba,new Point(95,top),new Point(705,top+87),navy,-1);
            Imgproc.putText(rgba,label,new Point(109,top+32),0,.75,valid?mint:amber,2);
            Imgproc.putText(rgba,value,new Point(389,top+32),0,.68,mint,2);
            Imgproc.putText(rgba,"X  PEN      Y  BOTTLE      B  RESET",new Point(110,top+68),0,.68,mint,1);
            }
            OpenCVForUnity.UnityIntegration.OpenCVMatUtils.MatToTexture2D(rgba,pixels);
            display.mainTexture=pixels;
        }
    }
}
