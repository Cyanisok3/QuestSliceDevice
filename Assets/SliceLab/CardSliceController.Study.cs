using System;
using System.IO;
using UnityEngine;
using OpenCVForUnity.ImgprocModule;

namespace SliceLab
{
    public sealed partial class CardSliceController
    {
        public bool LockedForStudy=>desk!=null && desk.Locked;
        SectionStudy study;
        GuidePanel plot;
        StreamWriter trialWriter;
        bool logFailed;
        double studyTime;
        int trialNumber;
        readonly TrialTiming timing=new TrialTiming();
        string markerTool;
        Quaternion baseRotation;
        double Clock=>Time.realtimeSinceStartupAsDouble;

        void StudyLog(string action)
        {
            var s=study;
            if(s==null || logFailed)return;
            double now=Clock;
            try
            {
                if(trialWriter==null)
                {
                    string folder=Path.Combine(Application.persistentDataPath,"Trials");
                    Directory.CreateDirectory(folder);
                    string file=Path.Combine(folder,"section_"+Path.GetFileNameWithoutExtension(session.FileName)+"_"+DateTime.UtcNow.ToString("HHmmssfff")+".csv");
                    trialWriter=new StreamWriter(new FileStream(file,FileMode.CreateNew,FileAccess.Write,FileShare.Read));
                    trialWriter.WriteLine("elapsed_s,run,question,event,stage,source,card_available,phone_available,travel_cm,assumed_mm,projected_mm,split,target_mm,cut_mm,cut_error_mm,cursor_z_mm,marked_z_mm,marked_y_mm,mark_error_mm,mark_ok,A_gap_mm,B_gap_mm,answer_yes,answer_ok,duration_s,losses,lost_s,switches,rotation_deg,measured_mm,app_fps,config_s,mark_source,interval_count,active_s,update_fps,max_interval_ms,over_33ms,selection,rule_version,command,desk_action,block_reason,command_gain,secondary_gain");
                }
                if(action=="begin"){trialNumber++;timing.Begin(now);markerTool=null;}
                if(action=="mark")markerTool=s.Pen?"pen":s.Desk.Source;
                if(action=="submit" || action=="practice" || action=="exit")timing.Stop();
                bool result=action=="submit";
                float? markError=result?Mathf.Abs(s.Picked.Value-s.Q.Thick)*1000:(float?)null;
                bool? markOK=result?s.MarkOK:(bool?)null,answerOK=result?s.Answer==s.Q.Above:(bool?)null;
                double? duration=s.Step==SectionStep.Setup?null:(double?)(now-s.StartTime);
                double? config=(action=="begin" || action=="resume_slice")?now-studyTime:(double?)null;
                var d=s.Desk;
                var binding=s.Binding;
                bool mapped=s.NeedsTracking || s.Step==SectionStep.Setup;
                string plan=mapped?FormattableString.Invariant($"{binding.Command},{binding.Tool.Action},{binding.Block},{binding.Gain:F4},{binding.GainY:F4}"):",,,,";
                string metrics=duration.HasValue?FormattableString.Invariant($"{markerTool},{timing.Intervals},{timing.Active:F5},{timing.Hz:F2},{timing.LongestMs:F2},{timing.Over33}"):",,,,,";
                trialWriter.WriteLine(FormattableString.Invariant($"{now:F3},{trialNumber},{s.Index},{action},{s.Step},{s.Source},{d.Card},{d.Phone},{d.TravelCm},,,False,{s.Q.Target*1000:F0},{s.Cut*1000:F2},{(s.Cut-s.Q.Target)*1000:F2},{s.Cursor*1000:F2},{s.Picked*1000:F2},{s.MarkY:F2},{markError:F2},{markOK},{s.Q.Gap(SectionQuestion.A):F3},{s.Q.Gap(SectionQuestion.B):F3},{s.Answer},{answerOK},{duration:F3},{s.Losses},{s.Lost:F3},{s.Changes},{s.Rotation:F1},{s.Distance:F1},{renderHz:F1},{config:F3},{metrics},{d.Selection},{SectionPlanner.Version},{plan}"));
                trialWriter.Flush();
            }
            catch(Exception e){logFailed=true;Debug.LogError("[Study] "+e.Message);}
        }
        void CloseStudy()
        {
            if(study!=null)StudyLog("exit");
            study=null;plot?.Dispose();plot=null;
            try{trialWriter?.Dispose();}catch(IOException e){Debug.LogWarning(e.Message);}
            trialWriter=null;
        }

        void StudyState(string action)
        {
            var s=study;
            if(s.Step==SectionStep.Setup && action!="configure")studyTime=Clock;
            string next=s.NeedsTracking?s.Source:"idle";
            if(next!=mode)
            {
                EndMode();mode=next;marker.Reset();tools.Zero();useMarker=mode=="bottle";
            }
            phase="TASK_"+s.Step;paintAt=retryUntil=0;
            preview.enabled=false;
            cloud.gameObject.SetActive(s.Sliding || s.Step==SectionStep.Turn);
            cloud.transform.rotation=Quaternion.AngleAxis(s.Rotation,Vector3.up)*baseRotation;
            cloud.SetClippingPlaneOffset(s.Cut);
            Record("task_"+action);StudyLog(action);
        }

        bool StudyInput()
        {
            if(panel==null || paused)return study!=null;
            bool a=OVRInput.GetDown(OVRInput.RawButton.A);
            if(study==null)
            {
                if(!a)return false;
                study=new SectionStudy();plot=new GuidePanel();logFailed=false;trialNumber=0;
                baseRotation=cloud.transform.rotation;
                StudyState("open");return true;
            }
            var s=study;var d=s.Desk;
            var r=OVRInput.Get(OVRInput.RawAxis2D.RThumbstick);
            var l=OVRInput.Get(OVRInput.RawAxis2D.LThumbstick);
            var axis=r.sqrMagnitude>l.sqrMagnitude?r:l;
            if(axis.sqrMagnitude<.09f)stickNeutral=true;
            bool flick=stickNeutral && axis.sqrMagnitude>.56f;
            if(flick)stickNeutral=false;
            bool x=OVRInput.GetDown(OVRInput.RawButton.X),y=OVRInput.GetDown(OVRInput.RawButton.Y);
            bool confirm=a || OVRInput.GetDown(OVRInput.RawButton.RThumbstick) || OVRInput.GetDown(OVRInput.RawButton.LThumbstick);
            double now=Clock;
            if(s.NeedsTracking && (!online || !CameraFeed.IsPlaying || Time.unscaledTime-lastFrame>.24f))
                s.Hold(now,true);
            if(s.Step==SectionStep.Setup && (x || y || flick))
            {
                if(x && !d.TogglePreference())
                {
                    StudyLog("choice_unavailable");
                    Prompt("Stick up toggles card, down toggles phone.");
                    return true;
                }
                if(y)d.TravelCm=30-d.TravelCm;
                if(flick && axis.y>.68f)d.Card=!d.Card;
                if(flick && axis.y<-.68f)d.Phone=!d.Phone;
                StudyState("configure");
            }
            else if(s.Step==SectionStep.Decide && flick && Mathf.Abs(axis.x)>.68f)
            {s.Answer=axis.x>0;StudyState("choose_answer");}
            else if(x && s.Sliding){StudyLog("reject");s.Reconfigure(now);StudyState("reselect");}
            else if(x && s.Step==SectionStep.Pick){s.TogglePen(now);StudyState("change_pointer");}
            else if(y && (s.Sliding || s.Graph || s.Step==SectionStep.Turn))
            {s.Extra(now);StudyState("extra");}
            else if(confirm && s.Step!=SectionStep.Done)
            {
                string action=s.Confirm(now);
                if(action=="hold" || action=="outside" || action=="choose" || action=="none")
                {
                    StudyLog(action);
                    Prompt(action=="hold"?"Wait for stable tracking.":action=="outside"?"Move into the target range first.":action=="choose"?"Move the stick left or right to choose.":"Select an available proxy first.");
                }
                else StudyState(action);
            }
            return true;
        }
        void StudySample(CommandInput v)
        {
            var s=study;bool ready=s.Ready;
            s.Sample(v,Clock);
            if(ready!=s.Ready)StudyLog(s.Ready?"track":"lost");
            if(s.Sliding)cloud.SetClippingPlaneOffset(s.Cut);
            if(s.Step==SectionStep.Turn)cloud.transform.rotation=Quaternion.AngleAxis(s.Rotation,Vector3.up)*baseRotation;
        }
        void PhoneFrame()
        {
            Imgproc.cvtColor(rgba,gray,Imgproc.COLOR_RGBA2GRAY);
            // Read returns yaw readiness for the bottle. The phone needs the validated
            // corners and the position gate below, without a second yaw warm-up.
            marker.Read(gray,RayFor,desk.Right,seconds);
            bool found=marker.Visible;
            string reason=found?"edge_size":marker.State;
            ObserveBox(found?marker.Box:null);
            Vector2 center=default;
            // Approximate screen height over the calibrated card plane.
            if(found)
            {
                Vector2 previous=default,first=default;
                for(int i=0;i<4;i++)
                {
                    if(!DeskTools.Plane(RayFor(marker.Box[i]),desk.Origin+Vector3.up*.008f,desk.Right,out var point))
                    {found=false;reason="plane_fail";break;}
                    if(i==0)first=point;
                    else if(!PhoneEdge((previous-point).magnitude)){found=false;break;}
                    previous=point;center+=point*.25f;
                }
                found&=PhoneEdge((previous-first).magnitude);
            }
            bool valid=gate.Step(found && !motion.Moving,center,seconds);
            Measured?.Invoke(new CommandInput("phone",CardSlice.Frame,seconds,valid,valid?center.x:(float?)null));
            if(found)reason=valid?"phone":motion.Moving?"head_hold":"reacquire";
            Record("frame",found,valid,reason,null,found?center:(Vector2?)null);
        }
        public static bool PhoneEdge(float metres)=>metres>=.039f && metres<=.059f;
    }
}
