using UnityEngine;

namespace SliceLab
{
    // All sensor coordinates are top-left normalized UVs, unaffected by preview size.
    public sealed class ViewSearch
    {
        public Vector2 Origin {get;private set;}
        public float Span {get;private set;}=1;
        public Vector2? Target {get;private set;}
        public float Margin {get;private set;}=1;
        public bool OutsideOld {get;private set;}
        public string Pass {get;private set;}="wide";
        public string Edge {get;private set;}="";
        public Vector2? Prior {get;private set;}
        int misses=0;
        float native=1;
        public Vector2 BlitOffset=>new Vector2(Origin.x,1-Origin.y-Span);
        public Vector2 ToSensor(Vector2 local)=>Origin+local*Span;
        public Vector2 ToLocal(Vector2 sensor)=>(sensor-Origin)/Span;
        public void Reset()
        {
            Origin=Vector2.zero;Span=1;misses=0;Target=Prior=null;Margin=1;Edge="";OutsideOld=false;Pass="wide";
        }
        public void Begin(int width,int height,int inputWidth,bool follow)
        {
            Target=null;OutsideOld=false;Margin=1;
            Span=1;Origin=Vector2.zero;Pass="wide";
            native=Mathf.Min(1f,(float)inputWidth/width);
            if(!follow || native>=1)return;
            if(Prior.HasValue && misses==0)
            {
                Span=native;
                float offset=(1-Span);
                float Pixel(float v,int n)=>Mathf.Clamp(Mathf.Round((v-Span*.5f)*n)/n,0,offset);
                Origin=new Vector2(Pixel(Prior.Value.x,width),Pixel(Prior.Value.y,height));
                Pass="follow";
            }
            else if(misses>=2 && misses%2==0)
            {
                // Between wide searches, revisit overlapping native-resolution tiles.
                int tile=(misses/2-1)%4;
                Span=native;
                Origin=new Vector2((tile%2)*(1-Span),tile<2?1-Span:0);
                Pass="tile";
            }
        }
        public void Miss()
        {
            Target=null;misses++;
            if(misses>4)Prior=null;
            if(misses>18)Edge="";
        }
        public void Observe(Vector2 sensor,float radius=0)
        {
            misses=0;Target=Prior=sensor;
            float mx=Mathf.Min(sensor.x,1-sensor.x),my=Mathf.Min(sensor.y,1-sensor.y);
            Margin=Mathf.Min(mx,my)-radius;
            OutsideOld=Margin<(1-native)*.5f;
            Edge=Margin>.09f?"":my<mx?(sensor.y>.5f?"bottom":"top"):(sensor.x>.5f?"right":"left");
        }
    }

    public sealed class HeadMotion
    {
        Quaternion prior;
        double last=-1,until=-1;
        public float Speed {get;private set;}
        public bool Moving {get;private set;}
        public void Reset(){Speed=0;last=until=-1;Moving=false;}
        public void Sample(Quaternion pose,double time)
        {
            double dt=time-last;
            Speed=last<0 || dt<=0 || dt>.25?0:Quaternion.Angle(pose,prior)/(float)dt;
            if(Speed>50)until=time+.12;
            Moving=time<until;prior=pose;last=time;
        }
    }
}
