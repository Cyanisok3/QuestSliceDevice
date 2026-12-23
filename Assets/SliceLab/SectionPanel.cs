using UnityEngine;

namespace SliceLab
{
    public sealed partial class GuidePanel
    {
        public void ShowPlot(Transform head,bool visible)
        {
            root.SetActive(visible);
            if(!visible)return;
            root.transform.SetPositionAndRotation(head.TransformPoint(new Vector3(0,-.087f,1f)),
                head.rotation*Quaternion.Euler(5,0,0));
            root.transform.localScale=Vector3.one*((Large?.76f:.68f)/W);
        }
        void Segment(float x,float y,float u,float v,float w,Color tint)
        {
            var n=new Vector2(v-y,x-u).normalized*(w/2);
            int k=pos.Count;
            Quad(x,y,1,1,tint);
            pos[k]=new Vector3(x-W/2+n.x,H/2-y-n.y);
            pos[k+1]=new Vector3(u-W/2+n.x,H/2-v-n.y);
            pos[k+2]=new Vector3(u-W/2-n.x,H/2-v+n.y);
            pos[k+3]=new Vector3(x-W/2-n.x,H/2-y+n.y);
        }
        public void DrawPlot(SectionStudy s)
        {
            prior=null;pos.Clear();uv.Clear();colors.Clear();ids.Clear();
            Quad(0,-110,W,580,ink);
            var q=s.Q;
            float X(float z)=>715+z*2675;
            float Y(float mm)=>148-1.52f*mm;
            Text($"Slice {q.Target*100:F0} cm",42,-65,384,42,mint);
            Text("Height   mm",985,-65,332,40,light,true);
            for(int i=-150;i<=100;i+=50)
            {
                Text(i.ToString(),10,Y(i),90,33,light,true);
                Quad(118,Y(i),1190,3,line);
            }
            for(int i=-22;i<22;i++)
            {
                float a=i*.01f,b=(i+1)*.01f;
                for(int l=1;l<=2;l++)
                    Segment(X(a),Y(q.Height(a,l)),X(b),Y(q.Height(b,l)),7,l==1?mint:new Color(.28f,.63f,1));
            }
            void Station(float z,string name)
            {
                float x=X(z);
                for(int i=0;i<17;i++)Quad(x-2,-12+24*i,4,12,light);
                Text(name,x-16,431,105,52,Color.white);
            }
            Station(SectionQuestion.A,"A");Station(SectionQuestion.B,"B");
            // The threshold is about station A, even after marking B. Keep the
            // actual mark as a separate tick; never change the scored position.
            bool deciding=s.Step==SectionStep.Decide;
            float zRead=deciding?SectionQuestion.A:s.Cursor;
            float c=X(zRead),top=Y(q.Height(zRead,2)),bottom=Y(q.Height(zRead,1));
            if(deciding && s.Picked.HasValue)
            {
                float tick=X(s.Picked.Value);
                Quad(tick-5,378,10,21,mint);
                Text("Marked",64,427,225,36,mint);
                Quad(38,418,10,20,mint);
            }
            Quad(c-4,top,8,bottom-top,warm);
            Quad(c-21,top-4,42,8,warm);Quad(c-21,bottom-4,42,8,warm);
            if(!deciding && s.Pen && !s.Ruler)Quad(c-10,Y(s.PenY)-10,20,20,Color.white);
            if(s.Ruler)
            {
                if(s.Step==SectionStep.Second)Quad(119,Y(s.First)-2,1180,4,Color.white);
                Quad(119,Y(s.Line)-3,1180,6,warm);
            }
            string value=s.Ruler?$"Height {s.Line:F1} mm":(deciding?"A  ":"")+$"Thickness {q.Gap(zRead):F1} mm";
            Text(value,440,-65,530,42,warm);
            if(!deciding && s.Distance.HasValue && !s.Ruler)Text($"Ruler {s.Distance:F1} mm",560,430,395,38,light);
            mesh.Clear();mesh.SetVertices(pos);mesh.SetUVs(0,uv);mesh.SetColors(colors);
            mesh.SetTriangles(ids,0,true);
        }

        public void DrawStudy(SectionStudy s,bool online,string warning)
        {
            var d=s.Desk;
            string name=s.Index==0?"Slice practice":$"Strata task   {s.Index}/2";
            string tool=d.Source=="phone"?"Phone":d.Source=="card"?"Card":"None";
            string title="",hint="",nav="A or stick click to confirm    B Exit",status=tool;
            bool ok=online && (!s.NeedsTracking || s.Ready);
            switch(s.Step)
            {
                case SectionStep.Setup:
                    title=d.Feasible?$"{tool}    Travel {d.TravelCm} cm":"No proxy available";
                    status=d.Feasible?$"Gain {d.Gain:F1}x   +/-15 mm":"No proxy available";
                    hint=d.Source=="phone"?"Remove bottle. Lay phone flat, 49 mm marker up.":"Reset card position. Press A and wait for tracking.";
                    if(s.Reselecting)hint=$"Depth held at {s.Cut*100:F1} cm. Press A and wait for tracking.";
                    if(!d.Feasible)hint="Stick up to add card, down to add phone.";
                    name=d.Card && d.Phone?"Card + Phone":tool+" available";
                    if(!d.Feasible)name="Add a proxy";
                    nav=(s.Reselecting?"A Resume":"A Start")+"   X Proxy   Y Travel   Up Card   Down Phone";
                    ok=d.Feasible;break;
                case SectionStep.Slide:
                    title=$"Target {s.Q.Target*100:F0} cm    Depth {s.Cut*100:F1} cm";
                    status=tool+$"   Gain {s.Gain:F1}x";
                    hint=s.Inside?"Hold still. Press A to lock the slice.":
                        s.Cut<s.Q.Target?$"Slide the {tool.ToLowerInvariant()} right slowly. Press A in range.":$"Slide the {tool.ToLowerInvariant()} left slowly. Press A in range.";
                    nav="A Lock   X Change proxy   Y Rotate view   B Exit";
                    ok&=s.Inside;break;
                case SectionStep.Turn:
                    title="Turn the bottle to rotate the view";
                    hint="Remove phone. Show only the cap marker. Y to return.";
                    status=$"Bottle   {s.Rotation:F0} deg";nav="Y Back to slice    B Exit";break;
                case SectionStep.Pick:
                    title="Mark the thicker location, A or B";
                    status=s.Pen?"Pen":tool;
                    hint=s.Pen?"Keep tip down. Hold left trigger and align the line.":"Slide the "+tool.ToLowerInvariant()+". Align the orange line and press A.";
                    nav="A Mark    X Toggle pen    Y Ruler    B Exit";break;
                case SectionStep.First:
                case SectionStep.Second:
                    title=s.Step==SectionStep.First?"Align with the lower boundary":"Align with the upper boundary";
                    hint="Slide the "+tool.ToLowerInvariant()+" right to raise, left to lower.";
                    nav="A Set endpoint    Y Cancel    B Exit";break;
                case SectionStep.Decide:
                    title="Does thickness at A exceed 62 mm?";
                    status=s.Answer.HasValue?(s.Answer.Value?"Selected Yes":"Selected No"):"Choose an answer";
                    hint="Read the orange line at A. Left for No, right for Yes.";
                    nav="A Submit    Y Mark again    B Exit";break;
                case SectionStep.Review:
                    title=s.Index==0?"Practice complete":"Answer submitted";
                    hint=s.Index==2?"Press A to view results.":"Reset "+tool.ToLowerInvariant()+" position. Press A for the next task.";
                    status=$"Depth error {Mathf.Abs(s.Cut-s.Q.Target)*1000:F1} mm";break;
                case SectionStep.Done:
                    title=$"Tasks correct   {s.Correct}/2";
                    hint="Press B to return to desk calibration.";
                    status="Complete";nav="You can exit the app now.";break;
            }
            if(s.NeedsTracking && !s.Ready)
            {
                status=online?"Waiting for tracking":"Camera paused";
                if(s.Step==SectionStep.Turn)hint="Center the cap. Press Y to return.";
                else if(s.Source=="pen")hint="Show the white ring. Tip down, left trigger held.";
                else hint="Center the "+tool.ToLowerInvariant()+" and hold still until tracking resumes.";
            }
            if(!string.IsNullOrEmpty(warning))hint=warning;
            Draw(name,title,hint,nav,status,ok,s.Step==SectionStep.Done?1:s.Index/3f,0);
        }
    }
}
