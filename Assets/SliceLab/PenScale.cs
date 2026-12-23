using System.Collections.Generic;
using UnityEngine;

namespace SliceLab
{
    // Coordinates in metres. Calibrate with A and B only; A' and C are held out.
    public sealed class PenScale
    {
        readonly List<float> xs=new List<float>(),ys=new List<float>();
        readonly List<Vector2> samples=new List<Vector2>();
        Vector2 a,check;
        int total;
        public int Completed {get;private set;}
        public float Gain {get;private set;}=1;
        public float RawLength {get;private set;}
        public float Validation {get;private set;}
        public float? ReturnOffset {get;private set;}
        public string Failure {get;private set;}
        public void Reset(){Completed=0;Gain=1;Validation=RawLength=0;Begin(1);}
        public void Begin(int stage)
        {
            samples.Clear();xs.Clear();ys.Clear();total=0;Failure=null;
            Completed=Mathf.Min(Completed,stage-1);
            if(stage<=2){Gain=1;RawLength=0;}
            if(stage<=4)Validation=0;
            if(stage<=5)ReturnOffset=null;
        }
        public void Push(bool valid,Vector2 position)
        {
            total++;
            if(!valid)return;
            samples.Add(position);xs.Add(position.x);ys.Add(position.y);
        }
        static float Median(List<float> values)
        {
            values.Sort();int i=values.Count/2;return (values[i]+values[(values.Count-1)/2])*.5f;
        }
        public Vector2 Correct(Vector2 raw)=>Completed>=2?a+(raw-a)*Gain:raw;
        public bool Finish(int stage)
        {
            Failure="Too few samples. Click the stick to retry.";
            if(Completed!=(stage==6?4:stage-1) || samples.Count<10 || samples.Count*2<total)return false;
            var m=new Vector2(Median(xs),Median(ys));
            int near=0;
            foreach(var p in samples)if((p-m).sqrMagnitude<=.003f*.003f)near++;
            if(near<samples.Count*.8f){Failure="Unsteady pen tip. Try again.";return false;}
            if(stage==1)a=m;
            if(stage==2)
            {
                float length=(m-a).magnitude;
                if(length<.025f || length>.046f){Failure="Check the distance between points.";return false;}
                RawLength=length;Gain=.035f/length;
            }
            if(stage==3)check=m;
            if(stage==4)Validation=(m-check).magnitude*Gain;
            if(stage==6)
            {
                ReturnOffset=(m-check).magnitude*Gain;
                Failure=null;return true;
            }
            Completed=stage;Failure=null;return true;
        }
    }
}
