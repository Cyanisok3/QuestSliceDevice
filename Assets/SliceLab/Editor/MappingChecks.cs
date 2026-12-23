using System;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace SliceLab
{
    public static class MappingChecks
    {
        static void Require(bool test,string message)
        {
            if(!test)throw new InvalidOperationException("Mapping: "+message);
        }

        [MenuItem("SliceLab/Check configuration and runtime")]
        static void Run()=>Debug.Log(Check());

        public static string Check()
        {
            var d=new SectionDesk{Phone=true};
            Require(d.Source=="card" && d.TogglePreference() && d.Source=="phone","user choice");
            d.PhoneSupported=false;
            Require(d.Source=="card" && d.Selection=="card_fallback","constrained phone");
            d.CardSupported=false;
            Require(d.Propose().Block==BlockReason.Unsupported,"no desk support");
            d.PhoneSupported=true;d.ReferenceReady=false;
            Require(d.Propose().Block==BlockReason.NoReference,"missing desk frame");
            d.ReferenceReady=true;d.TravelCm=0;
            Require(d.Propose().Block==BlockReason.NoTravel,"zero travel");
            d.TravelCm=10;
            Require(d.Source=="phone" && d.Gain==6 && d.Selection=="phone_fallback","short slide");
            var tip=new DeskCapability("pen",DeskAction.TipOnPlane,ObservedAxis.X,true,true);
            var cap=new DeskCapability("bottle",DeskAction.TurnUpright,ObservedAxis.None,true,true);
            SectionBinding Plan(SectionCommand c,DeskCapability input)=>SectionPlanner.Bind(c,input,true,20);
            Require(Plan(SectionCommand.Point,tip).Block==BlockReason.MissingAxis,"point needs simultaneous x,y");
            Require(Plan(SectionCommand.Rotate,cap).Block==BlockReason.MissingAxis,"no yaw");
            Require(Plan(SectionCommand.Rotate,d.PhoneInput).Block==BlockReason.WrongAction,"wrong action");
            var point=Plan(SectionCommand.Point,SectionDesk.PenInput);
            Require(!point.Accepts(new CommandInput("pen",CardSlice.Frame,1,true,.03f)) &&
                !point.Accepts(new CommandInput("pen",CardSlice.Frame,2,false,.03f,.02f,trigger:"release")) &&
                point.Accepts(new CommandInput("pen",CardSlice.Frame,3,true,.03f,.02f)),"partial or gated point");
            var turn=Plan(SectionCommand.Rotate,SectionDesk.BottleInput);
            Require(turn.Accepts(new CommandInput("bottle",CardSlice.Frame,1,true,yaw:1f)) &&
                !turn.Accepts(new CommandInput("bottle","world",2,true,yaw:1f)),"angle frame");
            var s=new SectionStudy();
            Require(s.Confirm(0)=="begin","initial binding");
            s.Desk.Card=false;s.Desk.Phone=true;s.Desk.TravelCm=10;
            Require(s.Source=="card" && s.Gain==3,"unconfirmed edits must not change active binding");
            s.Reconfigure(1);
            Require(s.Confirm(2)=="resume_slice" && s.Source=="phone" && s.Gain==6,"commit confirmed edit");
            return "PASS mapping constraints, input validity, explicit reconfiguration. "+SectionChecks.Check();
        }

        // Replay a single practice using the measured adapter outputs, never the recorded
        // cut as input. Trial decisions are supplied by the operator event stream.
        public static string ReplayHandoff(string trialPath,string trackingPath)
        {
            var trials=File.ReadAllLines(trialPath);
            var tracks=File.ReadAllLines(trackingPath);
            var th=trials[0].Split(',');
            var fh=tracks[0].Split(',');
            int Col(string[] h,string key)=>Array.IndexOf(h,key);
            float Number(string x)=>float.Parse(x,CultureInfo.InvariantCulture);
            double TimeOf(string x)=>double.Parse(x,CultureInfo.InvariantCulture);
            int cursor=1,card=0,phone=0;
            var s=new SectionStudy();
            bool blocked=false,resumed=false,done=false;
            float max=0;
            string run=null;
            foreach(var line in trials.Skip(1))
            {
                var r=line.Split(',');
                string Field(string key)=>r[Col(th,key)];
                string action=Field("event");
                double time=TimeOf(Field("elapsed_s"));
                if(action=="begin")
                {
                    Require(run==null && Field("question")=="0","expected one practice");
                    run=Field("run");
                    s.Desk.TravelCm=int.Parse(Field("travel_cm"),CultureInfo.InvariantCulture);
                }
                while(cursor<tracks.Length)
                {
                    var f=tracks[cursor].Split(',');
                    string Frame(string key)=>f[Col(fh,key)];
                    double t=TimeOf(Frame("elapsed_s"));
                    if(t>time)break;
                    cursor++;
                    if(!s.Sliding || Frame("event")!="frame" || Frame("phase")!="TASK_Slide")continue;
                    string source=Frame("mode");
                    Require(source==s.Source,"source mismatch");
                    bool valid=bool.Parse(Frame("valid"));
                    float? x=valid?Number(Frame("x_mm"))*.001f:(float?)null;
                    s.Sample(new CommandInput(source,CardSlice.Frame,t,valid,x),t);
                    if(valid){if(source=="card")card++;else if(source=="phone")phone++;}
                    max=Mathf.Max(max,Mathf.Abs(s.Cut*1000-Number(Frame("cut_mm"))));
                }
                if(action=="configure" || action=="begin")
                {
                    s.Desk.Card=bool.Parse(Field("card_available"));
                    s.Desk.Phone=bool.Parse(Field("phone_available"));
                }
                if(action=="reject")s.Reconfigure(time);
                if(action=="begin" || action=="none" || action=="resume_slice" || action=="practice")
                {
                    Require(s.Confirm(time)==action && Field("run")==run,action);
                    Require(Mathf.Abs(s.Cut*1000-Number(Field("cut_mm")))<.05f,"event depth "+action);
                    if(action=="none")blocked=!s.Desk.Card && !s.Desk.Phone;
                    if(action=="resume_slice")resumed=blocked && s.Desk.Selection=="phone_only" && s.Changes==1;
                    if(action=="practice"){done=resumed;break;}
                }
            }
            Require(done && card>0 && phone>0 && max<.05f,"incomplete or inconsistent replay");
            return FormattableString.Invariant($"PASS one practice, card={card} phone={phone} max_delta_mm={max:F4} cut_mm={s.Cut*1000:F3} switches={s.Changes} losses={s.Losses}");
        }
    }
}
