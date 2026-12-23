using System;
using UnityEditor;
using UnityEngine;

namespace SliceLab
{
    public sealed class TaskDialogueWindow:EditorWindow
    {
        const string StudyExample="Compare layer thickness at A and B, mark the thicker location and check whether thickness at A exceeds 62 mm.";
        const string ExploreExample="I want to explore how layer thickness changes across slices.";
        readonly SectionDesk scene=new SectionDesk{ReferenceReady=false,Phone=true};
        TaskMode mode=TaskMode.Exploration;
        TaskDialogue dialogue=new TaskDialogue(TaskMode.Exploration,DataContext.Preview);
        string text=ExploreExample;
        Vector2 scroll;
        DataContext context=DataContext.Preview;

        [MenuItem("SliceLab/Task Dialogue")]
        static void Open()=>GetWindow<TaskDialogueWindow>("SliceLab - Task Dialogue");

        void ResetDialogue()
        {
            dialogue=new TaskDialogue(mode,context);
            text=mode==TaskMode.Study?StudyExample:ExploreExample;
            GUI.FocusControl(null);
        }
        void OnGUI()
        {
            scroll=EditorGUILayout.BeginScrollView(scroll);
            GUILayout.Label("SliceLab / Interaction Agent",EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Local rule-based preview. The physical scene is declared manually. No headset connection.",MessageType.Info);
            var next=(TaskMode)EditorGUILayout.EnumPopup("Task mode",mode);
            if(next!=mode){mode=next;ResetDialogue();}
            GUILayout.Label("3D Data Context",EditorStyles.boldLabel);
            GUILayout.Label(context.Summary,EditorStyles.wordWrappedLabel);
            var cloud=Application.isPlaying?UnityEngine.Object.FindAnyObjectByType<StrataCloud>():null;
            using(new EditorGUI.DisabledScope(!cloud || cloud.Count==0))
                if(GUILayout.Button("Read slice depth from Play Mode"))
                {context=cloud.DescribeView();ResetDialogue();}
            if(context.SliceDepthCm.HasValue && GUILayout.Button("Clear snapshot"))
            {context=DataContext.Preview;ResetDialogue();}
            GUILayout.Label("Physical Scene",EditorStyles.boldLabel);
            EditorGUI.BeginChangeCheck();
            scene.Card=EditorGUILayout.Toggle("Card available",scene.Card);
            scene.Phone=EditorGUILayout.Toggle("Marked phone available",scene.Phone);
            scene.TravelCm=EditorGUILayout.IntPopup("Desk travel",scene.TravelCm,new[]{"10 cm","20 cm"},new[]{10,20});
            scene.ReferenceReady=EditorGUILayout.Toggle("Desk calibrated",scene.ReferenceReady);
            if(EditorGUI.EndChangeCheck() && dialogue.State==DialogueState.Ready)ResetDialogue();
            GUILayout.Space(8);
            GUILayout.Label("Exploration goal",EditorStyles.boldLabel);
            text=EditorGUILayout.TextArea(text,new GUIStyle(EditorStyles.textArea){wordWrap=true},GUILayout.MinHeight(64));
            EditorGUILayout.BeginHorizontal();
            if(GUILayout.Button("Send")){dialogue.Say(text,scene);text="";GUI.FocusControl(null);}
            if(GUILayout.Button("Reset dialogue"))ResetDialogue();
            EditorGUILayout.EndHorizontal();
            if(dialogue.NeedsDepth)
            {
                EditorGUILayout.BeginHorizontal();
                if(GUILayout.Button("20 cm"))dialogue.Say("20 cm",scene);
                if(GUILayout.Button("35 cm"))dialogue.Say("35 cm",scene);
                EditorGUILayout.EndHorizontal();
            }
            GUILayout.Space(8);
            if(dialogue.Steps.Length>0)GUILayout.Label(dialogue.Steps,EditorStyles.wordWrappedLabel);
            EditorGUILayout.HelpBox(dialogue.Reply,dialogue.State==DialogueState.NoMatch?MessageType.Warning:MessageType.Info);
            if(dialogue.State==DialogueState.Recommend || dialogue.State==DialogueState.AwaitReference)
            {
                EditorGUILayout.BeginHorizontal();
                if(GUILayout.Button(dialogue.State==DialogueState.Recommend?"Accept":"Recheck"))dialogue.Confirm(scene);
                if(GUILayout.Button("Try another proxy"))dialogue.Say("Try another proxy",scene);
                EditorGUILayout.EndHorizontal();
            }
            if(dialogue.State==DialogueState.Ready)
                GUILayout.Label($"Proxy: {dialogue.Source}   /   Slice gain {dialogue.Slice.Gain:F0}x"+
                    (dialogue.Station.Valid?$"   /   Marking gain {dialogue.Station.Gain:F0}x":""),EditorStyles.wordWrappedLabel);
            EditorGUILayout.EndScrollView();
        }
    }

    public static class DialogueChecks
    {
        [MenuItem("SliceLab/Check task dialogue")]
        static void Run()=>Debug.Log(Check());

        public static string Check()
        {
            const string task="我想比较 A、B 两处的厚度，标出较厚的一处，再判断 A 是否超过 62 毫米。";
            var scene=new SectionDesk{Phone=true,ReferenceReady=false};
            var d=new TaskDialogue();
            int count=0;
            void Expect(bool ok,string label)
            {
                if(!ok)throw new InvalidOperationException(label+" "+d.Reply);
                count++;
            }
            d.Say(task,scene);Expect(d.State==DialogueState.Clarify && d.Source==null,"ask depth");
            d.Say("二十厘米",scene);Expect(d.Source=="card" && !d.Slice.Valid && d.DepthCm==20,"provisional");
            d.Say("换一个",scene);Expect(d.Source=="phone" && !scene.PreferPhone,"refuse");
            d.Say("确认",scene);Expect(d.State==DialogueState.AwaitReference && !d.Slice.Valid,"reference");
            scene.ReferenceReady=true;d.Confirm(scene);
            Expect(d.State==DialogueState.Ready && d.Slice.Source=="phone" && d.Slice.Gain==3 && d.Station.Gain==4,"commit");
            d=new TaskDialogue();d.Say("35 cm "+task,scene);scene.Card=false;d.Confirm(scene);
            Expect(d.State==DialogueState.Recommend && d.Source=="phone" && !d.Slice.Valid,"scene changed");
            scene.TravelCm=10;d.Confirm(scene);Expect(d.State==DialogueState.Recommend,"travel changed");
            d.Confirm(scene);Expect(d.Slice.Gain==6 && d.DepthCm==35,"short travel");
            d.Say("换一个",scene);Expect(d.State==DialogueState.NoMatch && !d.Slice.Valid,"no proxy");
            d=new TaskDialogue();d.Say("25 厘米 "+task,scene);Expect(d.State==DialogueState.Clarify,"unsupported depth");
            d.Say("35 厘米 "+task.Replace("62","65"),scene);Expect(d.State==DialogueState.Clarify,"unsupported threshold");
            d=new TaskDialogue();d.Say("我要旋转水瓶",scene);Expect(d.Source==null,"unsupported task");
            scene.ReferenceReady=false;d=new TaskDialogue();d.Say("20cm "+task,scene);d.Confirm(scene);
            Expect(d.State==DialogueState.AwaitReference && !d.Slice.Valid && d.Source=="phone","cold start");
            d.Say("取消",scene);Expect(d.State==DialogueState.Ask && d.Source==null && d.DepthCm==0,"cancel");
            scene.Card=true;d.Say("想看35厘米的剖面，哪一处更厚？",scene);
            Expect(d.Source==null && d.Steps=="","no invented threshold");
            d.Say("是",scene);Expect(d.State==DialogueState.Recommend && d.DepthCm==35,"confirm task only");
            d.Say("换一个",scene);d.Say("换回卡片",scene);Expect(d.Source=="card","change preference");
            const string english="Compare layer thickness at A and B, mark the thicker location and check whether thickness at A exceeds 62 mm.";
            d=new TaskDialogue();d.Say(english,scene);Expect(d.NeedsDepth,"English clarification");
            d.Say("20 cm",scene);Expect(d.Source=="card" && !d.Slice.Valid,"English recommendation");
            d.Say("Try another proxy",scene);Expect(d.Source=="phone","English replacement");
            d.Say("Accept",scene);Expect(d.State==DialogueState.AwaitReference,"English confirmation");
            scene.ReferenceReady=true;d.Confirm(scene);Expect(d.Station.Valid && d.Slice.Valid,"study commands");
            d.Say("Switch to 35 cm",scene);Expect(d.DepthCm==35 && !d.Slice.Valid,"change slice");
            const string browse="I want to explore how layer thickness changes across slices.";
            d=new TaskDialogue(TaskMode.Exploration,new DataContext(12,true,false));d.Say(browse,scene);
            Expect(d.Source=="card" && !d.Steps.Contains("62") && !d.NeedsDepth,"no quiz in exploration");
            d.Say("Use the phone",scene);d.Say("Confirm",scene);
            Expect(d.Slice.Source=="phone" && !d.Station.Valid && d.Reply.Contains("12"),"view snapshot");
            d.Say("Which location is thicker?",scene);Expect(!d.Slice.Valid && d.State==DialogueState.Clarify,"avoid answer");
            d=new TaskDialogue(TaskMode.Exploration,new DataContext(null,false,true));d.Say(browse,scene);
            Expect(d.State==DialogueState.NoMatch && d.Source==null,"slicing unavailable");
            d=new TaskDialogue(TaskMode.Study,new DataContext(null,true,false));d.Say(english+" 35 cm",scene);
            Expect(d.State==DialogueState.NoMatch && d.Source==null,"marking unavailable");
            return $"PASS dialogue {count}";
        }
    }
}
