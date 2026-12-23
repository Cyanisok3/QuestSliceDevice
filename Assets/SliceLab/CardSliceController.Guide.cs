using System;
using UnityEngine;

namespace SliceLab
{
    public sealed partial class CardSliceController
    {
        readonly ExperimentGuide guide=new ExperimentGuide();
        GuidePanel panel;
        MeshRenderer preview;
        bool stickNeutral=true,paused;
        string reading="";
        bool good;
        float paintAt;
        string retry;
        float retryUntil;
        void Prompt(string reason)
        {
            retry=reason;retryUntil=Time.unscaledTime+2.5f;paintAt=0;
        }

        void InitGuide()
        {
            preview=GetComponent<MeshRenderer>();
            try
            {
                panel=new GuidePanel();
                Debug.Log("[Guide] Chinese walkthrough ready");
            }
            catch(Exception ex){Debug.LogError("[Guide] "+ex.Message);}
        }
        void SyncStep()
        {
            string prior=phase;
            phase=guide.Current.Phase;
            if(phase!=prior) Record("phase");
            Record("guide_"+guide.Key);
            paintAt=0;
            Debug.Log("[Guide] "+guide.Key+" "+phase);
        }
        void StartGuide()
        {
            guide.Select(mode);
            retryUntil=0;
            if(panel==null)return;
            preview.enabled=mode!="card";
            reading="Scanning";good=false;
            SyncStep();
        }
        void GuideInput()
        {
            if(panel==null || paused)return;
            var r=OVRInput.Get(OVRInput.RawAxis2D.RThumbstick);
            var l=OVRInput.Get(OVRInput.RawAxis2D.LThumbstick);
            var axis=r.sqrMagnitude>l.sqrMagnitude?r:l;
            if(axis.sqrMagnitude<.09f)stickNeutral=true;
            bool back=false,jump=false;
            if(stickNeutral && axis.sqrMagnitude>.56f)
            {
                stickNeutral=false;
                if(Mathf.Abs(axis.y)>.68f)panel.Large=axis.y>0;
                else {back=axis.x<-.7f;jump=axis.x>.7f;}
            }
            if(!desk.Locked || !online)return;
            bool click=OVRInput.GetDown(OVRInput.RawButton.RThumbstick) ||
                OVRInput.GetDown(OVRInput.RawButton.LThumbstick);
            bool pen=mode=="pen";
            int stage=guide.Index;
            bool penSample=pen && (stage>=1 && stage<=4 || stage==6);
            if(jump && guide.Period==0 && (!pen || scale.Completed==4))
            {
                guide.JumpToView();retryUntil=0;SyncStep();return;
            }
            if(back && guide.Back())
            {
                if(pen)scale.Begin(Mathf.Max(1,guide.Index));
                retryUntil=0;SyncStep();return;
            }
            if(click && guide.Period==0 && !guide.Done)
            {
                if(pen && stage>0 && !pressed){Prompt("Hold the left trigger.");return;}
                if(penSample)
                {
                    if(!lastTracked){Prompt("Center the white ring. Wait for contact.");return;}
                    scale.Begin(stage);
                }
                if(mode=="bottle" && stage==1 && !lastTracked){Prompt("Center the cap and wait for the angle.");return;}
                retryUntil=0;
                if(guide.Next())SyncStep();
                return;
            }
            if(guide.Tick(Mathf.Min(.1f,Time.unscaledDeltaTime)))
            {
                if(penSample)
                {
                    if(!scale.Finish(stage))
                    {
                        guide.Back();Record("pen_retry");Prompt(scale.Failure);
                    }
                    else if(stage==6)Record("pen_return",match:FormattableString.Invariant($"return_{scale.ReturnOffset*1000:F2}mm"));
                    else if(stage==2)Record("pen_calibrated");
                    else if(stage==4)Record("pen_validated",match:FormattableString.Invariant($"AC_{scale.Validation*1000:F2}mm"));
                }
                SyncStep();
            }
        }
        void PaintGuide()
        {
            if(panel==null || !Camera.main)return;
            panel.Follow(Camera.main.transform);
            if(study!=null)
            {
                plot.Large=panel.Large;
                plot.ShowPlot(Camera.main.transform,study.Graph);
                if(Time.unscaledTime>=paintAt)
                {
                    paintAt=Time.unscaledTime+.055f;
                    panel.DrawStudy(study,online,logFailed?"Log error. Exit and check storage.":Time.unscaledTime<retryUntil?retry:null);
                    if(study.Graph)plot.DrawPlot(study);
                }
                return;
            }
            float now=Time.unscaledTime;
            if(now<paintAt)return;
            paintAt=now+.06f;
            if(!desk.Locked)
            {
                bool found=desk.Status=="B  LOCK CARD";
                bool failed=!pending && now<noticeUntil && notice!=null;
                string title=failed?"Try again from 20 to 25 cm":"Center the card horizontally";
                string scanHint=failed?"Face up, avoid glare. Press B on green.":"Pattern up, about 35 cm away. Press B on green.";
                string state=!online?"Waiting for camera":pending?"Calibrating":found?"Found. Press B":desk.Outline!=null?"Wait for green":"Finding card";
                panel.Draw($"Calibration   {edgeMm:F1} mm",title,scanHint,
                    "B Calibrate    Up/Down Zoom    A Marker mode",state,online && found,0,0);
                return;
            }
            string hint=guide.Hint;
            if(mode=="pen" && scale.Completed==4 && guide.Period==0 && (guide.Index==5 || guide.Done))
                hint=$"Check {scale.Validation*1000:F1} mm   "+(guide.Done?"Y Bottle, X Retry":"Hold trigger, cover ring, click.");
            if(mode=="bottle" && !useMarker && guide.Index==1 && guide.Period==0)hint="Cap pattern only. Click when the angle appears.";
            if(guide.Current.Phase=="VIEW" && guide.Period==1)
                hint=search.Target.HasValue?(search.Edge.Length>0?"Near the edge. Keep looking ahead.":search.OutsideOld?"Still visible outside the old frame.":"Target within camera view."):"Target missing. Keep looking ahead.";
            if(guide.Done && mode=="pen" && scale.ReturnOffset.HasValue)
                hint=$"Check {scale.Validation*1000:F1} mm   Return error {scale.ReturnOffset*1000:F1} mm";
            if(now<retryUntil)hint=retry;
            panel.Draw(guide.Heading,guide.Title,hint,mode=="card" && guide.Index==0?"A Task   Stick Test   X Pen   Y Bottle   B Reset":guide.Nav,
                online?reading:"Camera paused",online && good,guide.Fraction,Mathf.CeilToInt(guide.Left));
        }

        void ShowReading(string label,bool valid,Vector2? xy=null)
        {
            if(panel==null)return;
            good=valid;
            if(valid && xy.HasValue)
                reading=$"Tip   X {xy.Value.x*1000:F0}   Y {xy.Value.y*1000:F0} mm";
            else if(valid)reading=$"Angle  {(useMarker?marker.Degrees:turn.Degrees):F1} deg";
            else reading=label switch
            {
                "FIND ID0"=>marker.Zeroed?$"On hold  {marker.Degrees:F1} deg":"Center cap marker",
                "TWO ID0"=>"Show one marker",
                "WRONG ID"=>"Use marker ID 0",
                "CHECK CAP"=>"Look down closer",
                "SHOW BLUE SHAFT"=>"Show pen barrel",
                "SHOW WHITE RING"=>"Show white ring",
                "MULTIPLE OBJECTS"=>"Remove similar colors",
                "CENTER CAP"=>"Center cap",
                "SHOW CAP PRINT"=>"Show cap pattern",
                "LOOK DOWN"=>"Look down",
                "UNCLEAR ANGLE"=>"Angle on hold",
                "CHECK DESK"=>"Aim at the desk",
                "READY - L TRIGGER"=>"Hold left trigger",
                "CHECKING"=>"Checking",
                _=>"On hold"
            };
        }
    }
}
