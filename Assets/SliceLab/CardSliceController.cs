using System;
using UnityEngine;
using Meta.XR;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.ImgprocModule;
using OpenCVForUnity.UnityIntegration;
using Point = OpenCVForUnity.CoreModule.Point;

namespace SliceLab
{
    // Attached only to the preview quad in build scene 0. No image is saved or sent to PC.
    public sealed partial class CardSliceController : MonoBehaviour, ICommandInputSource
    {
        public event Action<CommandInput> Measured;
        public PassthroughCameraAccess CameraFeed {get;set;}
        const int Width=800;
        int height;
        float edgeMm=85.6f;
        DateTime capture;
        float lastFrame,nextFrame,nextReport;
        bool pending, stickReady=true, online;
        readonly Scalar mint=new Scalar(43,246,178,255), amber=new Scalar(255,200,75,255);
        readonly Scalar navy=new Scalar(11,26,44,255);
        Texture2D pixels,banner;
        Mat rgba,gray,strip;
        RenderTexture reduced;
        Material display;
        DeskCard desk;
        CardSlice mapping;
        StrataCloud cloud;
        Pose pose;
        string notice;
        float noticeUntil;
        double seconds;
        float lastBanner;
        bool lastTracked;

        void Start()
        {
            display=GetComponent<MeshRenderer>().material;
            desk=new DeskCard();
            tools=new DeskTools();
            session=new TrackingSession(Application.persistentDataPath);
            InitGuide();
            SetupLive();
            marker=new CapMarker();
            Measured+=Apply;
            banner=new Texture2D(720,78,TextureFormat.RGBA32,false);
            strip=new Mat(78,720,CvType.CV_8UC4);
#if UNITY_ANDROID && !UNITY_EDITOR
            using var player=new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            using var activity=player.GetStatic<AndroidJavaObject>("currentActivity");
            using var intent=activity.Call<AndroidJavaObject>("getIntent");
            edgeMm=Mathf.Clamp(intent.Call<float>("getFloatExtra","card_mm",edgeMm),50,150);
#endif
        }

        void Allocate(int h)
        {
            if(reduced) { reduced.Release(); Destroy(reduced); }
            if(pixels) Destroy(pixels);
            rgba?.Dispose(); gray?.Dispose();
            height=h;
            reduced=new RenderTexture(Width,h,0,RenderTextureFormat.ARGB32);
            pixels=new Texture2D(Width,h,TextureFormat.RGBA32,false);
            rgba=new Mat(h,Width,CvType.CV_8UC4); gray=new Mat();
            display.mainTexture=pixels;
        }

        Ray RayFor(Point p)
        {
            var uv=Sensor(p);
            return CameraFeed.ViewportPointToRay(new Vector2(uv.x,1-uv.y),pose);
        }
        Point Project(Vector3 point)
        {
            if(Vector3.Dot(point-pose.position,pose.rotation*Vector3.forward)<.025f) return null;
            var uv=CameraFeed.WorldToViewportPoint(point,pose);
            return Local(new Vector2(uv.x,1-uv.y));
        }

        void Update()
        {
            if (!CameraFeed || desk==null) return;
            float now=Time.unscaledTime;
            if(study!=null && !paused)timing.Frame(Clock);
            Present();
            if(OVRInput.GetDown(OVRInput.RawButton.B))
            {
                if(desk.Locked) { Record("reset"); ResetCard(); return; }
                pending=true;
                Record("B");
                noticeUntil=now+1.3f;
            }
            if(!desk.Locked || !StudyInput())
            {
                if(desk.Locked) ToolButtons();
                GuideInput();
            }
            if(!desk.Locked)
            {
                float stick=OVRInput.Get(OVRInput.RawAxis2D.RThumbstick).x;
                if(Mathf.Abs(stick)<.3f) stickReady=true;
                if(stickReady && Mathf.Abs(stick)>.7f)
                {
                    edgeMm=Mathf.Clamp(Mathf.Round(edgeMm+Mathf.Sign(stick)),50,150);
                    stickReady=false;
                }
                if(OVRInput.GetDown(OVRInput.RawButton.RThumbstick)) edgeMm=85.6f;
            }
            if(!CameraFeed.IsPlaying || CameraFeed.Timestamp<=capture)
            {
                if(online && now-lastFrame>.3f)
                {
                    online=false;
                    SuspendTracking();
                }
                return;
            }
            if(now<nextFrame && !pending) return;
            nextFrame=now+(desk.Locked ? .042f : .078f);
            frameStart=Time.realtimeSinceStartup;
            capture=CameraFeed.Timestamp;
            var tex=CameraFeed.GetTexture();
            if(!tex) { if(online) SuspendTracking(); online=false;return; }
            lastFrame=now; online=true;
            seconds=capture.Ticks/(double)TimeSpan.TicksPerSecond;
            pose=CameraFeed.GetCameraPose();
            if(study!=null && !study.NeedsTracking)return;
            int h=Mathf.RoundToInt((float)Width*tex.height/tex.width);
            if(h!=height) { ResetCard(); Allocate(h); }
            motion.Sample(pose.rotation,seconds);
            search.Begin(tex.width,tex.height,Width,desk.Locked && mode!="card" && nativeView);
            Graphics.Blit(tex,reduced,Vector2.one*search.Span,search.BlitOffset);
            var prev=RenderTexture.active;
            try { RenderTexture.active=reduced; pixels.ReadPixels(new UnityEngine.Rect(0,0,Width,h),0,0,false); }
            finally { RenderTexture.active=prev; }
            OpenCVMatUtils.Texture2DToMat(pixels,rgba);
            if(mode=="phone"){PhoneFrame();return;}
            if(desk.Locked && mode!="card"){ToolFrame();return;}
            Imgproc.cvtColor(rgba,gray,Imgproc.COLOR_RGBA2GRAY);

            if(!desk.Locked)
            {
                bool candidate=desk.Find(gray,RayFor,edgeMm*.001f,Project,now);
                ObserveBox(candidate?desk.Outline:null);
                if(pending && now<=noticeUntil && candidate && desk.Lock(gray,Project,edgeMm*.001f))
                {
                    pending=false;
                    mapping=new CardSlice();
                    if(!cloud)
                    {
                        cloud=new GameObject("Card-driven slice").AddComponent<StrataCloud>();
                        cloud.Build();
                    }
                    cloud.gameObject.SetActive(true);
                    cloud.transform.SetPositionAndRotation(desk.Origin+desk.Forward*.35f+Vector3.up*.22f+desk.Right*.10f,
                        Quaternion.LookRotation(desk.Forward)*Quaternion.Euler(0,-28,0));
                    cloud.transform.localScale=Vector3.one*.60f;
                    Debug.Log($"[Card] locked edge_mm={edgeMm:F1} short_mm={desk.ShortEdge*1000:F1} height_m={pose.position.y-desk.Origin.y:F3}");
                    gate.Reset(true);
                    Emit(true,seconds,true,"lock");
                    StartGuide();
                    return;
                }
                if(pending && now>noticeUntil){pending=false;notice="NO LOCK - CHECK EDGE / PRINT";noticeUntil=now+1.5f; Record("timeout");}
                Record("frame",candidate,false,desk.Status);
                if(nativeView){Outline(candidate,desk.Outline);return;}
                if(desk.Outline!=null)
                    for(int i=0;i<4;i++) Imgproc.line(rgba,desk.Outline[i],desk.Outline[(i+1)%4],candidate?mint:amber,3);
                if(panel==null)
                {
                var color=candidate?mint:amber;
                int yTop=Math.Max(6,h/2-192);
                Imgproc.rectangle(rgba,new Point(145,yTop),new Point(655,yTop+79),navy,-1);
                string title=(!pending && now<noticeUntil && notice!=null)?notice:desk.Status;
                Imgproc.putText(rgba,title,new Point(164,yTop+31),0,.79,color,2);
                Imgproc.putText(rgba,$"EDGE {edgeMm:F1} mm   STICK +/-    A  ARUCO",new Point(164,yTop+62),0,.55,new Scalar(236,242,255,255),1);
                }
                OpenCVMatUtils.MatToTexture2D(rgba,pixels);
                display.mainTexture=pixels;
                if(now>=nextReport) { Debug.Log($"[Card] scan candidate={candidate} width_mm={edgeMm:F1} status={desk.Status}"); nextReport=now+2; }
                return;
            }
            bool raw=desk.Track(gray,Project,gate.Ready && !motion.Moving);
            var center=raw?Project(desk.Origin+desk.Travel.x*desk.Right+desk.Travel.y*desk.Forward):null;
            if(center!=null)search.Observe(Sensor(center));else search.Miss();
            Emit(gate.Step(raw && !motion.Moving,desk.Travel,seconds),seconds,raw);
        }

        void Emit(bool valid,double t,bool raw,string action="frame")
        {
            Measured?.Invoke(new CommandInput("card",CardSlice.Frame,t,valid,valid?desk.Travel.x:(float?)null));
            Record(action,raw,valid,motion.Moving && !valid?"head_hold":raw?desk.Match:"none",desk.Score,raw?desk.Travel:(Vector2?)null);
            if(study!=null)return;
            float now=Time.unscaledTime;
            if(valid!=lastTracked || now>=nextReport)
            {
                Debug.Log($"[Card] tracked={valid} ticks={capture.Ticks} x_cm={(valid?desk.Travel.x*100:float.NaN):F2} cross_cm={(valid?desk.Travel.y*100:float.NaN):F2} cut_cm={mapping.Cut*100:F2} score={desk.Score:F2} proc_ms={(Time.realtimeSinceStartup-frameStart)*1000:F1}");
                nextReport=now+.25f;
            }
            if(panel!=null)
            {
                good=valid;
                string state=valid?(desk.Match=="partial"?"Partial":"Tracking"):motion.Moving?"Head turn":raw?"Checking":"On hold";
                reading=$"{state}   Depth {mapping.Cut*100:F1} cm";
            }
            else if(now>lastBanner || valid!=lastTracked)
            {
                strip.setTo(navy);
                string label=valid?(desk.Match=="partial"?"PARTIAL":"TRACKING"):raw?"CHECKING":"LOST - HOLD";
                Imgproc.putText(strip,label,new Point(18,34),0,.84,valid?mint:amber,2);
                Imgproc.putText(strip,$"CUT {mapping.Cut*100:F1} cm    {phase}",new Point(245,34),0,.80,new Scalar(230,241,249,255),2);
                Imgproc.putText(strip,"R CLICK  PHASE    X  PEN    Y  BOTTLE    B  RESET",new Point(20,65),0,.60,mint,1);
                OpenCVMatUtils.MatToTexture2D(strip,banner);
                display.mainTexture=banner;
                lastBanner=now+.1f;
            }
            lastTracked=valid;
        }
        float frameStart;
        void Apply(CommandInput sample)
        {
            if(study!=null){StudySample(sample);return;}
            if(mapping.Apply(sample)) cloud.SetClippingPlaneOffset(mapping.Cut);
        }

        void LateUpdate()
        {
            if(panel!=null){PaintGuide();return;}
            if(desk==null || !desk.Locked || mode!="card" || !Camera.main) return;
            var head=Camera.main.transform;
            transform.SetPositionAndRotation(head.TransformPoint(new Vector3(0,-.165f,.56f)),head.rotation);
            transform.localScale=new Vector3(.36f,.039f,1);
        }
        void ResetCard()
        {
            if(desk.Locked) EndMode();
            CloseStudy();
            desk.Reset(); pending=false; lastTracked=false; lastBanner=nextReport=noticeUntil=0;
            mapping=null; gate.Reset(); mode="card"; phase="BASE";
            search.Reset();motion.Reset();DrawTarget(false);
            if(preview)preview.enabled=true;
            paintAt=0;
            if(cloud) cloud.gameObject.SetActive(false);
            if(pixels) display.mainTexture=pixels;
        }

        void OnDestroy()
        {
            CloseStudy();
            Record("end"); session?.Dispose(); tools?.Dispose();
            panel?.Dispose();
            ReleaseLive();marker?.Dispose();
            desk?.Dispose(); rgba?.Dispose(); gray?.Dispose(); strip?.Dispose();
            if(reduced) { reduced.Release(); Destroy(reduced); }
            if(pixels) Destroy(pixels);
            if(display) Destroy(display);
            if(banner) Destroy(banner);
            if(cloud) Destroy(cloud.gameObject);
        }
    }
}
