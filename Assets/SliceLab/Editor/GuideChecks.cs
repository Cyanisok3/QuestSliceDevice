using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace SliceLab
{
    public static class GuideChecks
    {
        static void Require(bool ok,string why){if(!ok)throw new InvalidOperationException(why);}
        public static string Check()
        {
            var g=new ExperimentGuide();
            int stages=0;
            using var panel=new GuidePanel();
            Require(!UnityEditor.ShaderUtil.ShaderHasError(Resources.Load<Shader>("GuidePanel")),"guide shader");
            foreach(string mode in new[]{"card","pen","bottle"})
            {
                g.Select(mode);
                Require(!g.Back() && !g.Tick(20),"idle");
                for(int i=0;i<g.Steps.Length;i++)
                {
                    Require(g.Index==i && g.Period==0,"step order");
                    var s=g.Current;
                    void Draw()=>panel.Draw(g.Heading,g.Title,g.Hint,g.Nav,"Tracking   Depth 12.3 cm",true,g.Fraction,Mathf.CeilToInt(g.Left));
                    Draw();stages++;
                    if(g.Done){Require(!g.Next() && s.Phase=="END","end");break;}
                    Require(g.Next(),"next");
                    if(s.Seconds>0)
                    {
                        Require(!g.Next() && g.Back() && g.Index==i && g.Next(),"cancel timer");
                        Draw();stages++;
                        Require(!g.Tick(s.Seconds-.25f) && !g.Tick(0) && g.Tick(.25f),"hold duration");
                        if(s.Return.Length!=0)
                        {
                            Require(g.Period==2 && g.Left==3,"return countdown");
                            Draw();stages++;
                            Require(!g.Tick(2.75f) && g.Tick(.25f),"return duration");
                        }
                    }
                }
                Require(g.Back() && !g.Done,"back from end");
            }
            Require(panel.Missing==0 && panel.Smallest>=38,"glyphs "+panel.Missing+" size "+panel.Smallest);
            panel.Draw("Calibration   85.6 mm","Center the card horizontally","Pattern up, about 35 cm away. Press B on green.","B Calibrate    Up/Down Zoom    A Marker mode","Found. Press B",true,0,0);
            Require(panel.Missing==0,"scan glyphs");
            return $"PASS {stages} guide states, timer, cancel, return, pause, shader. Missing={panel.Missing}, minimum size {panel.Smallest:F1}";
        }

        public static string Preview(bool plot=false)
        {
            using var panel=new GuidePanel();
            var g=new ExperimentGuide();
            g.Next();g.Tick(3);
            panel.Draw(g.Heading,g.Title,g.Hint,g.Nav,"Tracking   Depth 15.3 cm",true,g.Fraction,0);
            if(plot)
            {
                var s=new SectionStudy();
                for(int i=0;i<2;i++)
                {
                    s.Confirm(i);
                    s.Sample(new CommandInput("card",CardSlice.Frame,i,true,0),i);
                    s.Sample(new CommandInput("card",CardSlice.Frame,i+.05,true,s.Q.Target/3),i+.05);
                    s.Confirm(i+.06);
                    if(i==0)s.Confirm(i+.07);
                }
                panel.DrawPlot(s);
            }
            var go=GameObject.Find("SliceLab instructions");
            var rt=RenderTexture.GetTemporary(1088,plot?464:288,0,RenderTextureFormat.ARGB32);
            var original=RenderTexture.active;
            var img=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
            try
            {
                using var cmd=new CommandBuffer();
                cmd.SetRenderTarget(rt);
                cmd.ClearRenderTarget(true,true,Color.black);
                float hh=plot?290:180;
                cmd.SetViewProjectionMatrices(Matrix4x4.identity,GL.GetGPUProjectionMatrix(Matrix4x4.Ortho(-680,680,-hh,hh,-2,2),false));
                cmd.DrawMesh(go.GetComponent<MeshFilter>().sharedMesh,Matrix4x4.identity,go.GetComponent<MeshRenderer>().sharedMaterial);
                Graphics.ExecuteCommandBuffer(cmd);
                RenderTexture.active=rt;
                img.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);
                img.Apply();
                var path=System.IO.Path.GetFullPath(Application.dataPath+"/../Logs/"+(plot?"Section":"Guide")+"Preview.png");
                System.IO.File.WriteAllBytes(path,img.EncodeToPNG());return path;
            }
            finally
            {
                RenderTexture.active=original;RenderTexture.ReleaseTemporary(rt);UnityEngine.Object.DestroyImmediate(img);
            }
        }
    }
}
