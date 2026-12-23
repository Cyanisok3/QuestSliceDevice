using System;
using UnityEngine;
using Point=OpenCVForUnity.CoreModule.Point;

namespace SliceLab
{
    public sealed partial class CardSliceController
    {
        Material live;
        RenderTexture native;
        DateTime shown;
        readonly ViewSearch search=new ViewSearch();
        readonly HeadMotion motion=new HeadMotion();
        float perfStart,renderHz;
        int frames;
        UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset mobile;
        float oldScale=1;
        int slowSeconds;
        bool nativeView=>live && panel!=null;

        void SetupLive()
        {
            var shader=Resources.Load<Shader>("LiveView");
            if(shader && shader.isSupported && panel!=null)
                live=new Material(shader);
#if UNITY_ANDROID && !UNITY_EDITOR
            mobile=UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline as UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset;
            if(mobile && live)
            {
                oldScale=mobile.renderScale;
                if(oldScale<1)mobile.renderScale=1;
            }
#endif
            perfStart=Time.realtimeSinceStartup;
        }
        void Present()
        {
            frames++;
            float dt=Time.realtimeSinceStartup-perfStart;
            if(dt>=1)
            {
                renderHz=frames/dt;frames=0;perfStart=Time.realtimeSinceStartup;
                slowSeconds=online && dt<1.5f && renderHz<58?slowSeconds+1:0;
                if(slowSeconds==4 && mobile && mobile.renderScale>oldScale)
                {
                    mobile.renderScale=oldScale;
                    Debug.Log("[Live] sustained slow frames, restored render scale "+oldScale);
                }
            }
            if(study!=null || !nativeView || !CameraFeed.IsPlaying || shown==CameraFeed.Timestamp || (desk.Locked && mode=="card"))return;
            var tex=CameraFeed.GetTexture();if(!tex)return;
            if(!native || native.width!=tex.width || native.height!=tex.height)
            {
                if(native){native.Release();Destroy(native);}
                native=new RenderTexture(tex.width,tex.height,0,RenderTextureFormat.ARGB32){filterMode=FilterMode.Bilinear};
                live.mainTexture=native;preview.sharedMaterial=live;
                Debug.Log($"[Live] preview={tex.width}x{tex.height} trackingWidth={Width}");
            }
            shown=CameraFeed.Timestamp;
            Graphics.Blit(tex,native);
        }
        Vector2 Sensor(Point p)=>search.ToSensor(new Vector2((float)p.x/Width,(float)p.y/height));
        Point Local(Vector2 uv)
        {
            Vector2 v=search.ToLocal(uv);
            return new Point(v.x*Width,v.y*height);
        }
        void ObserveBox(Point[] pts)
        {
            if(pts==null){search.Miss();return;}
            Vector2 middle=Vector2.zero;
            for(int i=0;i<4;i++)middle+=Sensor(pts[i])*.25f;
            float radius=0;
            for(int i=0;i<4;i++)
            {
                Vector2 v=Sensor(pts[i])-middle;
                radius=Mathf.Max(radius,Mathf.Max(Mathf.Abs(v.x),Mathf.Abs(v.y)));
            }
            search.Observe(middle,radius);
        }
        void DrawTarget(bool ok,Point a=null,Point b=null,Point c=null,Point d=null)
        {
            if(!nativeView || !native)return;
            Vector2 Pixel(Point p)=>p==null?default:Vector2.Scale(Sensor(p),new Vector2(native.width,native.height));
            var p0=Pixel(a);var p1=Pixel(b);var p2=Pixel(c);var p3=Pixel(d);
            live.SetVector("_Params",new Vector4(native.width,native.height,a==null?0:b==null?1:c==null?2:3,0));
            live.SetVector("_AB",new Vector4(p0.x,p0.y,p1.x,p1.y));
            live.SetVector("_CD",new Vector4(p2.x,p2.y,p3.x,p3.y));
            live.SetColor("_Tint",ok?new Color(.05f,.94f,.51f):new Color(1,.54f,.05f));
        }
        void Outline(bool ok,Point[] points)
        {
            if(points==null || points.Length!=4)DrawTarget(false);
            else DrawTarget(ok,points[0],points[1],points[2],points[3]);
        }
        void ReleaseLive()
        {
            if(mobile)mobile.renderScale=oldScale;
            if(native){native.Release();Destroy(native);}
            if(live)Destroy(live);
        }
    }
}
