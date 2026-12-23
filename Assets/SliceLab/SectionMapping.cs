using System;

namespace SliceLab
{
    // Prototype vocabulary, independent of the eventual taxonomy and scoring weights.
    public enum SectionCommand { Slice, SelectStation, Point, Rotate, MeasureHeight }
    public enum DeskAction { Slide, TipOnPlane, TurnUpright }
    [Flags] public enum ObservedAxis { None=0, X=1, Y=2, Yaw=4 }
    public enum BlockReason { None, Unavailable, NoReference, Unsupported, WrongAction, MissingAxis, NoTravel }

    // A capability describes channels an adapter can deliver under a declared relation.
    // Per-frame validity is checked separately. Supported is a setup assumption.
    public readonly struct DeskCapability
    {
        public readonly string Source;
        public readonly DeskAction Action;
        public readonly ObservedAxis Axes;
        public readonly bool Available, Supported;
        public DeskCapability(string source,DeskAction action,ObservedAxis axes,bool available,bool supported)
        {
            Source=source;Action=action;Axes=axes;Available=available;Supported=supported;
        }
    }

    public readonly struct SectionBinding
    {
        public readonly SectionCommand Command;
        public readonly DeskCapability Tool;
        public readonly ObservedAxis Required;
        public readonly BlockReason Block;
        public readonly float Gain,GainY;
        public bool Valid=>Block==BlockReason.None && !string.IsNullOrEmpty(Tool.Source);
        public string Source=>Valid?Tool.Source:null;
        internal SectionBinding(SectionCommand command,DeskCapability tool,ObservedAxis required,
            BlockReason block,float gain,float gainY)
        {
            Command=command;Tool=tool;Required=required;Block=block;Gain=gain;GainY=gainY;
        }
        public bool Accepts(CommandInput input)=>Valid && input.Valid && input.Source==Source &&
            input.Frame==CardSlice.Frame &&
            ((Required & ObservedAxis.X)==0 || input.X.HasValue) &&
            ((Required & ObservedAxis.Y)==0 || input.Y.HasValue) &&
            ((Required & ObservedAxis.Yaw)==0 || input.Yaw.HasValue);
    }

    public static class SectionPlanner
    {
        public const string Version="desk-direct-v1";

        // Gains convert metres to model metres (slice, station), metres to displayed
        // millimetres (height), or radians to view degrees (rotation).
        public static SectionBinding Bind(SectionCommand command,DeskCapability tool,bool reference,int travelCm)
        {
            DeskAction action=DeskAction.Slide;
            ObservedAxis axes=ObservedAxis.X;
            float gain,gainY=0;
            switch(command)
            {
                case SectionCommand.Slice: gain=travelCm>0?(float)DataContext.SpanCm/travelCm:0;break;
                case SectionCommand.SelectStation: gain=4;break;
                case SectionCommand.MeasureHeight: gain=1500;break;
                case SectionCommand.Point:
                    action=DeskAction.TipOnPlane;axes|=ObservedAxis.Y;gain=4;gainY=3000;break;
                case SectionCommand.Rotate:
                    action=DeskAction.TurnUpright;axes=ObservedAxis.Yaw;gain=UnityEngine.Mathf.Rad2Deg;break;
                default: throw new ArgumentOutOfRangeException(nameof(command));
            }
            BlockReason reason=!tool.Available || string.IsNullOrEmpty(tool.Source)?BlockReason.Unavailable:
                !reference?BlockReason.NoReference:!tool.Supported?BlockReason.Unsupported:
                tool.Action!=action?BlockReason.WrongAction:
                (tool.Axes & axes)!=axes?BlockReason.MissingAxis:
                gain<=0?BlockReason.NoTravel:BlockReason.None;
            return new SectionBinding(command,tool,axes,reason,gain,gainY);
        }
    }

    // The current scene is declared by the operator after desk calibration.
    // X/Y button requests for the pen/bottle explicitly opt in to those adapters.
    public sealed class SectionDesk
    {
        public bool Card=true,Phone,PreferPhone;
        public int TravelCm=20;
        public bool ReferenceReady=true,CardSupported=true,PhoneSupported=true;
        public DeskCapability CardInput=>new DeskCapability("card",DeskAction.Slide,ObservedAxis.X,Card,CardSupported);
        public DeskCapability PhoneInput=>new DeskCapability("phone",DeskAction.Slide,ObservedAxis.X,Phone,PhoneSupported);
        public static readonly DeskCapability PenInput=new DeskCapability("pen",DeskAction.TipOnPlane,ObservedAxis.X|ObservedAxis.Y,true,true);
        public static readonly DeskCapability BottleInput=new DeskCapability("bottle",DeskAction.TurnUpright,ObservedAxis.Yaw,true,true);
        public SectionBinding Propose()
        {
            var card=SectionPlanner.Bind(SectionCommand.Slice,CardInput,ReferenceReady,TravelCm);
            var phone=SectionPlanner.Bind(SectionCommand.Slice,PhoneInput,ReferenceReady,TravelCm);
            if(card.Valid && phone.Valid)return PreferPhone?phone:card;
            if(card.Valid)return card;
            if(phone.Valid)return phone;
            // Prefer the reason from a supported object when both bindings fail.
            return Card && (CardSupported || !Phone)?card:phone;
        }
        public string Source=>Propose().Source;
        public string Selection=>Source==null?"none":!Card?"phone_only":!Phone?"card_only":
            !CardSupported?"phone_fallback":!PhoneSupported?"card_fallback":PreferPhone?"manual_phone":"both_card";
        public bool TogglePreference()
        {
            if(!Card || !Phone || !CardSupported || !PhoneSupported || !Feasible)return false;
            PreferPhone=!PreferPhone;
            return true;
        }
        public bool Feasible=>Propose().Valid;
        public float Gain=>Propose().Gain;
    }
}
