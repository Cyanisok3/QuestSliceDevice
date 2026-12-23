using System;
using UnityEngine;

namespace SliceLab
{
    // Measure Update-to-Update intervals from the begin button through submit.
    // Ignore OS suspension but include ordinary slow frames and decision time.
    public sealed class TrialTiming
    {
        double previous;
        bool running;
        public int Intervals {get;private set;}
        public int Over33 {get;private set;}
        public double Active {get;private set;}
        public double LongestMs {get;private set;}
        public double? Hz=>Active>0?Intervals/Active:(double?)null;
        public void Begin(double now)
        {
            Intervals=Over33=0;Active=LongestMs=0;previous=now;running=true;
        }
        public void Break(){previous=double.NaN;}
        public void Stop(){running=false;}
        public void Frame(double now)
        {
            if(!running)return;
            if(double.IsNaN(previous)){previous=now;return;}
            if(now<=previous)return;
            double dt=now-previous;previous=now;
            Intervals++;Active+=dt;LongestMs=Math.Max(LongestMs,dt*1000);
            if(dt>1.0/30)Over33++;
        }
    }

    public readonly struct SectionQuestion
    {
        public const float Span=.60f, Tolerance=.015f, A=-.10f, B=.15f, Threshold=62;
        public readonly float Target;
        public SectionQuestion(int index){Target=index==0?.30f:index==1?.20f:.35f;}
        public float Height(float z,int layer)=>1000*StrataCloud.Horizon(Target-.30f,z,layer,out _);
        public float Gap(float z)=>Height(z,2)-Height(z,1);
        public float Thick=>Gap(A)>Gap(B)?A:B;
        public bool Above=>Gap(A)>Threshold;
    }

    public enum SectionStep { Setup, Slide, Turn, Pick, First, Second, Decide, Review, Done }
    public sealed class SectionStudy
    {
        public readonly SectionDesk Desk=new SectionDesk();
        public SectionStep Step {get;private set;}
        public int Index {get;private set;}
        public SectionQuestion Q=>new SectionQuestion(Index);
        public bool Sliding=>Step==SectionStep.Slide;
        public bool Ruler=>Step==SectionStep.First || Step==SectionStep.Second;
        public bool Graph=>Step==SectionStep.Pick || Ruler || Step==SectionStep.Decide;
        public bool NeedsTracking=>Sliding || Step==SectionStep.Pick || Ruler || Step==SectionStep.Turn;
        public bool Pen {get;private set;}
        SectionBinding slice,active;
        public SectionBinding Binding=>Step==SectionStep.Setup?Desk.Propose():active;
        public string Source=>Binding.Source;
        public float Gain=>slice.Gain;
        SectionBinding ForStep(SectionStep step)
        {
            if(step==SectionStep.Turn)
                return SectionPlanner.Bind(SectionCommand.Rotate,SectionDesk.BottleInput,Desk.ReferenceReady,Desk.TravelCm);
            if(step==SectionStep.Pick && Pen)
                return SectionPlanner.Bind(SectionCommand.Point,SectionDesk.PenInput,Desk.ReferenceReady,Desk.TravelCm);
            if(step==SectionStep.Pick || step==SectionStep.First || step==SectionStep.Second)
                return SectionPlanner.Bind(step==SectionStep.Pick?SectionCommand.SelectStation:SectionCommand.MeasureHeight,
                    slice.Tool,Desk.ReferenceReady,Desk.TravelCm);
            return slice;
        }
        public float Cut {get;private set;}
        public float Cursor {get;private set;}
        public float PenY {get;private set;}
        public float Rotation {get;private set;}
        public float Line {get;private set;}
        public float First {get;private set;}
        public float? Distance {get;private set;}
        public float? Picked {get;private set;}
        public float? MarkY {get;private set;}
        public bool? Answer;
        public int Correct {get;private set;}
        public bool MarkOK=>Picked.HasValue && Mathf.Abs(Picked.Value-Q.Thick)<=.025f;
        public bool Inside=>Mathf.Abs(Cut-Q.Target)<=SectionQuestion.Tolerance+.000001f;
        public bool Ready {get;private set;}
        public int Changes {get;private set;}
        public int Losses {get;private set;}
        public double Lost {get;private set;}
        public double StartTime {get;private set;}
        double lostAt=-1,last=-1;
        float origin,held,originY,heldY;
        SectionStep beforeTurn;
        string previousTool;
        public bool Reselecting=>previousTool!=null;
        public void Hold(double now,bool miss)
        {
            if(Ready && miss && lostAt<0){lostAt=now;Losses++;}
            Ready=false;
            if(!miss && lostAt>=0){Lost+=Math.Max(0,now-lostAt);lostAt=-1;}
        }
        void Move(SectionStep step,double now)
        {
            string old=Source;
            Hold(now,false);Step=step;active=ForStep(step);
            if(Source!=old)Changes++;
        }
        public void Sample(CommandInput v,double now)
        {
            if(!NeedsTracking || v.Source!=Source || v.Frame!=CardSlice.Frame || v.Seconds<=last)return;
            if(v.Seconds-last>.25)Hold(now,true);
            last=v.Seconds;
            float? data=Step==SectionStep.Turn?v.Yaw:v.X;
            if(!active.Accepts(v)){Hold(now,true);return;}
            if(!Ready)
            {
                Hold(now,false);Ready=true;origin=data.Value;
                held=Sliding?Cut:Step==SectionStep.Turn?Rotation:Ruler?Line:Cursor;
                originY=v.Y??0;heldY=PenY;
            }
            float dx=data.Value-origin;
            if(Sliding)Cut=Mathf.Clamp(held+dx*Gain,0,SectionQuestion.Span);
            else if(Step==SectionStep.Turn)Rotation=held+Mathf.DeltaAngle(origin*active.Gain,data.Value*active.Gain);
            else if(Ruler)Line=Mathf.Clamp(held+dx*active.Gain,-160,120);
            else
            {
                Cursor=Mathf.Clamp(held+dx*active.Gain,-.22f,.22f);
                if(Pen)PenY=Mathf.Clamp(heldY+active.GainY*(v.Y.Value-originY),-160,120);
            }
        }
        public void Reconfigure(double now)
        {
            if(!Sliding)return;
            previousTool=Source;
            Move(SectionStep.Setup,now);
        }
        public void TogglePen(double now)
        {
            if(Step!=SectionStep.Pick)return;
            Hold(now,false);Pen=!Pen;active=ForStep(Step);Changes++;
            PenY=(Q.Height(Cursor,1)+Q.Height(Cursor,2))/2;
        }
        public void Extra(double now)
        {
            if(Sliding){beforeTurn=Step;Move(SectionStep.Turn,now);}
            else if(Step==SectionStep.Turn)Move(beforeTurn,now);
            else if(Step==SectionStep.Pick && Ready)
            {
                Line=(Q.Height(Cursor,1)+Q.Height(Cursor,2))*.5f;Distance=null;
                Move(SectionStep.First,now);
            }
            else if(Ruler || Step==SectionStep.Decide){Answer=null;Move(SectionStep.Pick,now);}
        }
        public string Confirm(double now)
        {
            if(NeedsTracking && !Ready && Step!=SectionStep.Turn)return "hold";
            switch(Step)
            {
                case SectionStep.Setup:
                    var proposal=Desk.Propose();
                    if(!proposal.Valid)return "none";
                    slice=proposal;
                    if(Reselecting)
                    {
                        // Setup edits the inventory in place. Count only the confirmed change.
                        if(previousTool!=slice.Source)Changes++;
                        previousTool=null;
                        // The first accepted position anchors the new tool at the held depth.
                        Move(SectionStep.Slide,now);
                        return "resume_slice";
                    }
                    Cut=Rotation=0;Cursor=.025f;Pen=false;Picked=MarkY=Distance=null;Answer=null;
                    Losses=Changes=0;Lost=0;StartTime=now;
                    Move(SectionStep.Slide,now);return "begin";
                case SectionStep.Turn: Extra(now);return "turn_end";
                case SectionStep.Slide:
                    if(!Inside)return "outside";
                    // Keep measured cut for error logging, sample the exact requested plane.
                    Move(Index==0?SectionStep.Review:SectionStep.Pick,now);
                    return Index==0?"practice":"lock_plane";
                case SectionStep.First: First=Line;Move(SectionStep.Second,now);return "endpoint";
                case SectionStep.Second:
                    Distance=Mathf.Abs(First-Line);Move(SectionStep.Pick,now);return "measure";
                case SectionStep.Pick:
                    Picked=Cursor;MarkY=Pen?PenY:(float?)null;Answer=null;
                    Move(SectionStep.Decide,now);return "mark";
                case SectionStep.Decide:
                    if(!Answer.HasValue)return "choose";
                    if(MarkOK && Answer==Q.Above)Correct++;
                    Move(SectionStep.Review,now);return "submit";
                case SectionStep.Review:
                    if(Index==2){Move(SectionStep.Done,now);return "complete";}
                    Index++;Move(SectionStep.Setup,now);return "next";
                default:return "done";
            }
        }
    }
}
