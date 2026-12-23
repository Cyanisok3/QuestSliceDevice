using System;
using System.Text.RegularExpressions;

namespace SliceLab
{
    // A local, read-only view of the visualization. Contains no point samples,
    // landmark values, user identifiers, study responses, or scoring functions.
    public readonly struct DataContext
    {
        public const int SpanCm=60;
        public readonly float? SliceDepthCm;
        public readonly bool CanSlice,CanSelectStation;
        public DataContext(float? depthCm,bool canSlice,bool canSelectStation)
        {
            if(depthCm.HasValue && !(depthCm.Value>=0 && depthCm.Value<=SpanCm))
                throw new ArgumentOutOfRangeException(nameof(depthCm));
            SliceDepthCm=depthCm;CanSlice=canSlice;CanSelectStation=canSelectStation;
        }
        public static DataContext Preview=>new DataContext(null,true,true);
        public string Summary=>"Strata / local X / 0-"+SpanCm+" cm"+
            (SliceDepthCm.HasValue?$" / current slice {SliceDepthCm:F1} cm":" / preview")+
            (CanSlice?" / slice":"")+(CanSelectStation?" / mark":"");
    }

    public enum DialogueState { Ask, Clarify, NoMatch, Recommend, AwaitReference, Ready }
    public enum TaskMode { Exploration, Study }

    // Local rule-based dialogue. A recommendation is never a tracking command.
    public sealed class TaskDialogue
    {
        public readonly TaskMode Mode;
        public readonly DataContext Data;
        public DialogueState State {get;private set;}
        public string Reply {get;private set;}="What would you like to explore?";
        public int DepthCm {get;private set;}
        public string Source {get;private set;}
        public bool NeedsDepth=>Mode==TaskMode.Study && comparison && threshold && DepthCm==0;
        public string Steps=>Mode==TaskMode.Exploration?
            (explore?"Move through slices. Inspect changes in layer thickness.":""):
            DepthCm==0 || !comparison || !threshold?"":$"Lock the {DepthCm} cm slice. Compare A and B. Mark the thicker location. Decide whether thickness at A exceeds 62 mm.";
        public SectionBinding Slice {get;private set;}
        public SectionBinding Station {get;private set;}
        bool comparison,threshold,explore,skipCard,skipPhone,awaitThreshold;
        int proposedTravel;

        public TaskDialogue():this(TaskMode.Study,DataContext.Preview){}
        public TaskDialogue(TaskMode mode,DataContext data){Mode=mode;Data=data;}
        static bool Has(string s,string pattern)=>Regex.IsMatch(s,pattern,RegexOptions.CultureInvariant);
        static string Name(string id)=>id=="card"?"card":"phone";
        void Respond(DialogueState state,string text)
        {
            State=state;Reply=text;
            if(state!=DialogueState.Ready){Slice=default;Station=default;}
        }

        // English UI; retain the original Chinese input phrases for earlier trials.
        public void Say(string text,SectionDesk scene)
        {
            string words=(text??"").Normalize(System.Text.NormalizationForm.FormKC).ToLowerInvariant()
                .Trim().TrimEnd('.','!','?','。','！','？').Replace("三十五","35").Replace("二十","20").Replace("六十二","62");
            string s=Regex.Replace(words,@"\s+","");
            if(s.Length==0)return;
            if(Has(s,"^(confirm|ok|accept|acceptproxy|yes|start|确认|可以|好|就用这个|开始|同意|是|是的|需要|对)$"))
            {
                if(!awaitThreshold){Confirm(scene);return;}
                s="aexceeds62mm";
            }
            if(Has(s,"^(cancel|reset|stop|取消|重新开始|重来|停止)$"))
            {
                Source=null;DepthCm=0;comparison=threshold=explore=skipCard=skipPhone=awaitThreshold=false;
                Respond(DialogueState.Ask,"Cancelled. What would you like to explore?");return;
            }
            if(Has(s,"^(tryanother(proxy|one)?|anotherproxy|switchproxy|changeproxy|换一个|换工具|换个工具|不用这个|不行)$"))
            {
                if(Source==null){Respond(DialogueState.Clarify,"Describe your task before changing proxies.");return;}
                if(Source=="card")skipCard=true;else skipPhone=true;
                Propose(scene,null);return;
            }
            Source=null;Slice=default;Station=default;awaitThreshold=false;
            bool rejectCard=Has(s,"(不想用|不用|不要用|没有|别用)卡片?|卡片?(不可用|不能用|用不了)|(no|without|avoid|donotuse|don'tuse)(the|a)?card|card(is)?unavailable");
            bool rejectPhone=Has(s,"(不想用|不用|不要用|没有|别用)手机|手机(不可用|不能用|用不了)|(no|without|avoid|donotuse|don'tuse)(the|a)?phone|phone(is)?unavailable");
            skipCard|=rejectCard;skipPhone|=rejectPhone;
            string requested=null;
            if(!rejectCard && Has(s,"(用|换成|换回)卡|(use|switchto|switchbackto)(the|a)?card|^card$"))
            {requested="card";skipCard=false;}
            if(!rejectPhone && Has(s,"(用|换成|换回)手机|(use|switchto|switchbackto)(the|a)?phone|^phone$"))
            {requested="phone";skipPhone=false;}
            bool preference=requested!=null || rejectPhone || rejectCard;

            if(Mode==TaskMode.Exploration)
            {
                if(Has(s,"which(is|one|location)|givemetheanswer|tellmewhere|哪.*厚|告诉我答案"))
                {Respond(DialogueState.Clarify,"I can suggest how to inspect the layers. You decide where the pattern changes.");return;}
                bool browse=Has(s,"slice|section|sweep|scan|剖面|切片|切深") && Has(s,"thick|layer|strata|explore|inspect|browse|厚|地层|浏览");
                if(!browse && !(explore && preference))
                {Respond(DialogueState.Clarify,"This preview supports exploring layer thickness across slices. What would you like to inspect?");return;}
                explore=true;Propose(scene,requested);return;
            }

            var depths=TangibleInput.Quantities.FindCentimetres(s);
            var limits=TangibleInput.Quantities.FindMillimetres(s);
            bool comparing=Has(s,"厚|层间距|thick") && Has(s,"比较|哪|更厚|较厚|对比|标出|compare|which|thicker|mark");
            comparison|=comparing;
            if(limits.Count>1 || (limits.Count==1 && limits[0].Groups[1].Value!="62") ||
                Has(s,"小于|低于|不超过|至少|不低于|大于等于|below|lessthan|atleast|doesnotexceed|notexceed|b处?(的厚度|的层间距)?(是否|有没有|会不会)?(超过|大于|高于)|b(is)?(above|over|exceed|greaterthan)"))
            {
                threshold=false;Respond(DialogueState.Clarify,"The study checks whether thickness at A exceeds 62 mm. Please restate the condition.");return;
            }
            threshold|=limits.Count==1 && Has(s,"a处?(的厚度|的层间距)?(是否|有没有|会不会)?(超过|大于|高于)|a(is)?(above|over|exceed|greaterthan)|athickness(exceed|above)");
            if(depths.Count>1 || (depths.Count==1 && !Has(depths[0].Groups[1].Value,"^(20|35)$")))
            {
                DepthCm=0;Respond(DialogueState.Clarify,"Choose one study slice, 20 cm or 35 cm.");return;
            }
            if(depths.Count==1)DepthCm=int.Parse(depths[0].Groups[1].Value);
            if(!comparison){Respond(DialogueState.Clarify,"The study compares layer thickness at A and B. What would you like to compare?");return;}
            if(!threshold){awaitThreshold=true;Respond(DialogueState.Clarify,"The study also asks whether thickness at A exceeds 62 mm. Include this step? Reply Yes or Cancel.");return;}
            if(DepthCm==0){Respond(DialogueState.Clarify,"Which slice would you like to inspect, 20 cm or 35 cm?");return;}
            if(!comparing && depths.Count==0 && limits.Count==0 && !preference)
            {Respond(DialogueState.Clarify,"Please specify a slice depth or a proxy.");return;}
            Propose(scene,requested);
        }

        void Propose(SectionDesk scene,string requested)
        {
            if(!Data.CanSlice || (Mode==TaskMode.Study && !Data.CanSelectStation))
            {Source=null;Respond(DialogueState.NoMatch,"The current view lacks a required operation. Choose a compatible view.");return;}
            var preview=new SectionDesk{
                Card=scene.Card && !skipCard, Phone=scene.Phone && !skipPhone,
                CardSupported=scene.CardSupported,PhoneSupported=scene.PhoneSupported,
                TravelCm=scene.TravelCm,ReferenceReady=true,
                PreferPhone=requested==null?scene.PreferPhone:requested=="phone"};
            var pick=preview.Propose();
            Source=pick.Source;proposedTravel=scene.TravelCm;
            if(!pick.Valid || (proposedTravel!=10 && proposedTravel!=20))
            {
                Source=null;
                Respond(DialogueState.NoMatch,"No compatible proxy. Check desk support, the card or marked phone, and 10 or 20 cm of travel.");
                return;
            }
            string reason=requested!=null && requested!=Source?"That proxy is unavailable. ":"";
            string setup=scene.ReferenceReady?"":!scene.Card || !scene.CardSupported?
                "A calibration card is missing. Execution is blocked. ":"Calibrate the desk with the card first. ";
            string why=Mode==TaskMode.Exploration?"Slide left or right to explore the slices. ":"The same slide controls slice depth and marking. ";
            Respond(DialogueState.Recommend,reason+"Try the "+Name(Source)+". "+why+
                $"{proposedTravel} cm of travel covers {DataContext.SpanCm} cm at {pick.Gain:F0}x gain. "+setup+"Accept or try another proxy.");
        }

        public void Confirm(SectionDesk scene)
        {
            if(Source==null || (State!=DialogueState.Recommend && State!=DialogueState.AwaitReference))return;
            var tool=Source=="card"?scene.CardInput:scene.PhoneInput;
            if(!tool.Available || !tool.Supported || proposedTravel!=scene.TravelCm)
            {
                Propose(scene,null);
                Reply="Conditions changed. Check the recommendation again. "+Reply;return;
            }
            if(!scene.ReferenceReady)
            {
                Respond(DialogueState.AwaitReference,scene.Card && scene.CardSupported?
                    "Proxy accepted. Calibrate the desk with the card, then recheck.":"Proxy saved. A calibration card is required to start.");
                return;
            }
            var slice=SectionPlanner.Bind(SectionCommand.Slice,tool,scene.ReferenceReady,scene.TravelCm);
            var station=Mode==TaskMode.Study?SectionPlanner.Bind(SectionCommand.SelectStation,tool,scene.ReferenceReady,scene.TravelCm):default;
            if(!slice.Valid || (Mode==TaskMode.Study && !station.Valid))
            {Source=null;Respond(DialogueState.NoMatch,"Configuration blocked. Check the desk and proxy.");return;}
            Slice=slice;Station=station;
            Respond(DialogueState.Ready,Mode==TaskMode.Study?"Ready. Slide the "+Name(Source)+" to the target depth. Lock the slice, mark a location and submit your judgment.":
                "Ready. Slide the "+Name(Source)+(Data.SliceDepthCm.HasValue?$" from the current slice at {Data.SliceDepthCm:F1} cm.":" to explore the layers."));
        }
    }
}
