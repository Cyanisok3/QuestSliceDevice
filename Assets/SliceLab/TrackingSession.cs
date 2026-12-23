using System;
using System.IO;
using System.Globalization;
using System.Text;
using UnityEngine;

namespace SliceLab
{
    public sealed class RecoveryGate
    {
        public bool Ready {get;private set;}
        public int Count {get;private set;}
        Vector2 prior;
        double time=-1;
        public void Reset(bool locked=false)
        {
            Ready=locked; Count=locked?3:0; time=-1; prior=default;
        }
        public bool Step(bool seen,Vector2 point,double seconds)
        {
            if(!seen || seconds<=time) {Reset();return false;}
            if((time>=0 && seconds-time>.25) || (point-prior).magnitude>(Ready?.035f:.012f)) Reset();
            time=seconds; prior=point; Count=Math.Min(3,Count+1);
            return Ready=Count>=3;
        }
    }

    // Session-local, numeric telemetry only. Never serialize pixels or templates.
    public sealed class TrackingSession : IDisposable
    {
        StreamWriter writer;
        double flushAt;
        string previous;
        public string FileName {get;private set;}
        public TrackingSession(string root)
        {
            try
            {
                string dir=Path.Combine(root,"Tracking");
                Directory.CreateDirectory(dir);
                FileName=Path.Combine(dir,"desk_"+DateTime.UtcNow.ToString("yyyyMMdd_HHmmss_fff",CultureInfo.InvariantCulture)+"_"+Guid.NewGuid().ToString("N").Substring(0,6)+".csv");
                writer=new StreamWriter(new FileStream(FileName,FileMode.CreateNew,FileAccess.Write,FileShare.Read),new UTF8Encoding(false));
                writer.WriteLine("utc,elapsed_s,camera_ticks,mode,phase,event,raw,valid,match,score,x_mm,y_mm,cut_mm,yaw_deg,contact,head_yaw_deg,head_pitch_deg,card_mm,proc_ms,pen_scale,adjusted_x_mm,adjusted_y_mm,marker_px,app_fps,render_scale,marker_mm,guide,search_pass,target_u,target_v,margin_norm,beyond_center_crop,head_dps");
                writer.Flush();
                Debug.Log("[Tools] session "+FileName);
            }
            catch(Exception e){Fail(e);}
        }
        public void Row(double clock,long ticks,string mode,string phase,string action,bool raw,bool valid,string match,
            double? score,float? x,float? y,float? cut,float? yaw,bool? contact,Vector3 head,float edge,float ms,
            float gain=1,Vector2? adjusted=null,float? side=null,float fps=0,float render=1,float? marker=null,string guide="",
            ViewSearch view=null,float headDps=0)
        {
            if(writer==null) return;
            try
            {
                string state=mode+phase+action+valid;
                bool has=view!=null && view.Target.HasValue && (action=="frame" || action=="press" || action=="release" || action=="lock");
                Vector2? target=has?view.Target:null;
                float? margin=has?view.Margin:(float?)null;
                bool? beyond=has?view.OutsideOld:(bool?)null;
                writer.WriteLine(FormattableString.Invariant($"{DateTime.UtcNow:O},{clock:F4},{ticks},{mode},{phase},{action},{raw},{valid},{match},{score:F3},{x*1000:F2},{y*1000:F2},{cut*1000:F2},{yaw:F2},{contact},{head.y:F2},{head.x:F2},{edge:F1},{ms:F2},{gain:F5},{adjusted?.x*1000:F2},{adjusted?.y*1000:F2},{side:F1},{fps:F1},{render:F2},{marker:F1},{guide},{view?.Pass},{target?.x:F4},{target?.y:F4},{margin:F4},{beyond},{headDps:F1}"));
                if(clock>=flushAt || previous!=state || action!="frame")
                {writer.Flush(); flushAt=clock+1; previous=state;}
            }
            catch(Exception e){Fail(e);}
        }
        void Fail(Exception e){Debug.LogWarning("[Tools] CSV disabled: "+e.Message); Dispose();}
        public void Dispose()
        {
            try {writer?.Dispose();} catch(Exception e){Debug.LogWarning("[Tools] CSV close: "+e.Message);}
            writer=null;
        }
    }
}
