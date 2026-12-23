using System;
using UnityEngine;

namespace SliceLab
{
    // A click marks the start of a hold. Only holds and their recovery periods
    // advance on a timer. Motion, setup and tool changes stay under user control.
    public sealed class ExperimentGuide
    {
        public readonly struct Step
        {
            public readonly string Phase,Action,Hint,Hold,Return;
            public readonly int Seconds;
            public Step(string phase,string action,string hint,string hold="",int seconds=0,string back="")
            {Phase=phase;Action=action;Hint=hint;Hold=hold;Seconds=seconds;Return=back;}
        }

        public static readonly Step[] Card={
            new Step("BASE","Slide the card 5 cm right","Move along its long edge. Stop, then click the stick.","Hold the card still",3),
            new Step("HEAD","Look away from the card","Keep the card still. Look away, then click the stick.","Keep looking away",2,"Look back at the card"),
            new Step("HAND","Cover one third of the card","Keep still. Cover the card, then click the stick.","Keep it partly covered",2,"Uncover the card and look at it"),
            new Step("HAND","Cover the whole card","Keep still. Cover the card, then click the stick.","Keep it fully covered",2,"Uncover the card and look at it"),
            new Step("HAND","Slide the card 3 cm farther right","Continue even if tracking stops. Click when still.","Hold the card still",3),
            new Step("VIEW","Hold the card still and look up","Look ahead. Click the stick, then slide the card.","Look ahead and slide slowly",5,"Stop and look down at the card"),
            new Step("END","Card test complete","Press X for the pen or Y for the bottle.")
        };
        public static readonly Step[] Pen={
            new Step("BASE","Set out the three test points","Remove card. AB 35 mm, AC 50 mm. Show white ring."),
            new Step("BASE","Place the pen tip on A","Keep pen upright. Hold left trigger and click stick.","Keep tip down and hold trigger",2),
            new Step("BASE","Move to B, 35 mm from A","Keep grip and trigger steady. Click when still.","Keep tip down and hold trigger",2),
            new Step("BASE","Release trigger and return to A","Touch A, hold left trigger, then click the stick.","Keep tip down and hold trigger",2),
            new Step("BASE","Move to C, 50 mm from A","Keep grip and trigger steady. Click when still.","Keep tip down and hold trigger",2),
            new Step("BASE","Keep tip down and cover ring","Hold left trigger. Cover ring, then click stick.","Keep ring covered and trigger held",2,"Uncover ring. Keep tip down."),
            new Step("REPEAT","Return the tip to A","Release before lifting. Touch A, hold trigger, click.","Keep tip down and hold trigger",2),
            new Step("VIEW","Keep tip on A and look ahead","Hold trigger. Look ahead, click, then move pen.","Look ahead and slide tip slowly",5,"Keep tip down and look back"),
            new Step("END","Pen test done. Release trigger.","Press Y for the bottle or X to repeat the pen test.")
        };
        public static readonly Step[] Bottle={
            new Step("BASE","Set the bottle upright","Remove pen. Look down at cap from 25 to 35 cm."),
            new Step("BASE","Center the cap marker","Show the white border. Click when angle appears.","Keep the cap facing up",2),
            new Step("BASE","Turn the bottle slowly by 90 deg","Rotate in place, then click the stick.","Hold the bottle still",3),
            new Step("BASE","Slowly turn the bottle back","Click the stick. Check if the angle is near zero.","Hold the bottle still",3),
            new Step("BASE","Cover the entire cap","Keep bottle still. Cover cap, then click the stick.","Keep the cap covered",2,"Uncover the cap and look at it"),
            new Step("BASE","Turn the bottle a little more","Check for an angle change. Click the stick."),
            new Step("VIEW","Hold the bottle and look ahead","Look ahead. Click the stick, then turn the bottle.","Look ahead and turn 45 deg",5,"Stop and look down at the cap"),
            new Step("END","Bottle test complete","Wait 2 s before exiting. Press Y to repeat.")
        };
        public Step[] Steps {get;private set;}=Card;
        public int Index {get;private set;}
        public int Period {get;private set;}
        public float Left {get;private set;}
        public bool Done=>Index==Steps.Length-1;
        public Step Current=>Steps[Index];
        public string Key=> (Steps==Card?"card":Steps==Pen?"pen":"bottle")+"_"+(Index+1)+"_"+(Period==0?"ready":Period==1?"hold":"return");
        public string Heading=>(Steps==Card?"Card":Steps==Pen?"Pen":"Bottle")+(Done?"  Done":$"  {Index+1}/{Steps.Length-1}")+(Steps==Card?"   "+Current.Phase:"");
        public string Title=>Period==1?Current.Hold:Period==2?Current.Return:Current.Action;
        public string Hint=>Period==0?Current.Hint:Period==2?(Steps==Pen?"Keep holding the left trigger. Check tracking.":"Hold still and check if tracking resumes."):"Wait for the next instruction.";
        public string Nav=>Period!=0?"Timer running    Stick left to retry":Done?"Left Back    X Pen    Y Bottle    B Reset":
            (Current.Seconds>0?$"Click stick to start {Current.Seconds} s":"Click stick to continue")+(Index>0?"   Left Back":"   Either hand")+(Steps==Card?"   X Pen   Y Bottle":Steps==Pen?"   Y Bottle":"   Y Reset");
        public float Fraction=>Period==0?(float)Index/(Steps.Length-1):1-Left/(Period==1?Current.Seconds:3);
        public void Select(string mode)
        {
            Steps=mode=="pen"?Pen:mode=="bottle"?Bottle:Card;
            Index=0;Period=0;Left=0;
        }
        public void JumpToView(){Index=Steps.Length-2;Period=0;Left=0;}
        public bool Next()
        {
            if(Period!=0 || Done)return false;
            if(Current.Seconds==0)Index++;
            else {Period=1;Left=Current.Seconds;}
            return true;
        }
        public bool Back()
        {
            if(Period==0 && Index==0)return false;
            if(Period==0)Index--;
            Period=0;Left=0;return true;
        }
        public bool Tick(float dt)
        {
            if(Period==0 || dt<=0)return false;
            Left=Mathf.Max(0,Left-dt);
            if(Left>0)return false;
            if(Period==1 && Current.Return.Length>0){Period=2;Left=3;}
            else {Index++;Period=0;}
            return true;
        }
    }
}
