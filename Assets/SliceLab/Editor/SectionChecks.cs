using System;
using UnityEngine;

namespace SliceLab
{
    public static class SectionChecks
    {
        static void Must(bool ok,string msg){if(!ok)throw new InvalidOperationException("Study "+msg);}
        public static string Check()
        {
            using var ui=new GuidePanel();
            var timing=new TrialTiming();
            timing.Begin(0);
            for(int i=1;i<=72;i++)timing.Frame(i/72.0);
            Must(timing.Hz==72 && timing.Over33==0,"update rate");
            timing.Break();timing.Frame(8);timing.Frame(8.06);timing.Stop();timing.Frame(20);
            Must(timing.Intervals==73 && timing.Over33==1 && Math.Abs(timing.Active-1.06)<.0001,"pause");
            timing.Begin(25);Must(timing.Hz==null,"timer reset");
            var s=new SectionStudy();var d=s.Desk;
            int states=0;double now=10;
            void Draw()
            {
                ui.DrawStudy(s,true,null);if(s.Graph)ui.DrawPlot(s);
                Must(ui.Missing==0,"glyphs "+s.Step+" "+ui.Missing);
                states++;
            }
            void Click(string expected)
            {
                string action=s.Confirm(now+=.01);
                Must(action==expected,action+" vs "+expected);Draw();
            }
            void Feed(float x,bool valid=true,float y=0)
            {
                now+=.05;
                s.Sample(new CommandInput(s.Source,CardSlice.Frame,now,valid,x,y,yaw:x),now);Draw();
            }
            Draw();Must(d.Gain==3 && d.Propose().Required==ObservedAxis.X,"default");
            d.Card=false;Click("none");d.Phone=true;
            Must(d.Source=="phone" && CardSliceController.PhoneEdge(.049f) && !CardSliceController.PhoneEdge(.0137f),"phone");
            d.TravelCm=10;Must(d.Feasible && d.Gain==6,"short travel");
            Click("begin");Click("hold");Feed(0);Feed(.02f);Click("outside");Feed(.045f);
            Click("outside");Feed(.050f);
            Must(Mathf.Abs(s.Cut-.3f)<1e-5,"direct");Click("practice");Click("next");
            d.TravelCm=20;d.Card=true;d.Phone=false;
            for(int i=1;i<=2;i++)
            {
                var q=s.Q;
                Must(q.Above==(i==1) && (i==1?q.Thick==SectionQuestion.A:q.Thick==SectionQuestion.B),"key");
                Must(Mathf.Abs(q.Gap(SectionQuestion.A)-(i==1?69.449f:53.392f))<.01f &&
                    Mathf.Abs(q.Gap(SectionQuestion.B)-(i==1?55.240f:70.436f))<.01f,"profile");
                Click("begin");Feed(0);Feed(.02f);Feed(0,false);Feed(0);
                Must(s.Losses==1 && s.Lost>0 && Mathf.Abs(s.Cut-.06f)<1e-5,"freeze");
                s.Sample(new CommandInput("card",CardSlice.Frame,now-1,true,.3f),now);
                Must(Mathf.Abs(s.Cut-.06f)<1e-5,"order");
                s.Extra(now);Feed(0);Feed(1);
                Must(Mathf.Abs(s.Rotation-Mathf.Rad2Deg)<.01f,"rotation");
                Click("turn_end");Feed(0);Feed((q.Target-.06f)/3);
                Click("lock_plane");Feed(0);
                if(i==2){s.TogglePen(now);Feed(0);}
                Feed((q.Thick-.025f)/4);
                s.Extra(now);Feed(0);Click("endpoint");Feed(0);Feed(.04f);Click("measure");
                Must(Mathf.Abs(s.Distance.Value-60)<.01f,"ruler");
                Feed(0);Click("mark");Click("choose");
                s.Answer=q.Above;Draw();Click("submit");Must(s.MarkOK && s.Correct==i,"scoring");
                Click(i==1?"next":"complete");
            }
            Must(s.Step==SectionStep.Done && s.Correct==2,"complete");
            s=new SectionStudy();d=s.Desk;
            Click("begin");s.Reconfigure(now);d.TravelCm=10;
            Must(d.Feasible && d.Gain==6,"sensitivity");
            Click("resume_slice");Feed(0);Feed(.05f);Click("practice");Click("next");
            Click("begin");Feed(0);Feed(.034f);Click("lock_plane");Feed(0);
            Click("mark");s.Answer=false;Click("submit");
            Must(!s.MarkOK && s.Correct==0 && Mathf.Abs(s.Cut-.204f)<.00001f,"incorrect trial and measured cut");
            s=new SectionStudy();d=s.Desk;
            Click("begin");double start=s.StartTime;Feed(0);Feed(.064f);
            Feed(0,false);Feed(.1f);
            s.Reconfigure(now);d.Card=false;Click("none");
            Must(s.Reselecting && d.Selection=="none" && !s.Ready,"pending handoff");
            Must(!d.TogglePreference() && !d.Feasible,"X cannot add tools");
            d.Phone=true;Must(d.Selection=="phone_only","only phone");Draw();
            Must(!d.TogglePreference() && !d.Card && d.Source=="phone","single option");
            Click("resume_slice");Click("hold");
            s.Sample(new CommandInput("card",CardSlice.Frame,now,true,.5f),now);
            Must(!s.Ready,"stale card");
            Feed(.18322f);
            Must(Mathf.Abs(s.Cut-.192f)<1e-5 && s.Changes==1 && s.StartTime==start &&
                s.Losses==1 && s.Lost>0 && !s.Reselecting,"preserve depth and trial");
            Feed(.21922f);Click("practice");Click("next");
            d.Card=true;Must(d.TogglePreference(),"choose phone");d.TravelCm=10;
            Must(d.Selection=="manual_phone","manual preference");
            Click("begin");Must(s.Cut==0 && s.Changes==0 && s.Losses==0,"fresh question");
            Feed(0);Feed(.03f);Click("outside");s.Reconfigure(now);
            d.Phone=false;Click("resume_slice");Feed(-.05f);
            Must(s.Step==SectionStep.Slide && s.Changes==1 && Mathf.Abs(s.Cut-.18f)<1e-5,"short handoff");
            Feed(-.04667f);Click("lock_plane");
            Must(ui.Smallest>=33,"minimum text size "+ui.Smallest);
            return $"PASS study states={states} glyphs={ui.Missing} min={ui.Smallest:F1} phone, card, loss, direct gains, rotation, pen, ruler, 2 submissions";
        }
    }
}
