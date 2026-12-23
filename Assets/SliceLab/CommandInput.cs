using System;
using UnityEngine;

namespace SliceLab
{
    // Metres and radians in a named frame. Null means unobserved, even when valid.
    public readonly struct CommandInput
    {
        public readonly string Source, Frame;
        public readonly double Seconds;
        public readonly bool Valid;
        public readonly float? X, Y, Z, Yaw;
        public readonly string Trigger;
        public CommandInput(string source, string frame, double seconds, bool valid,
            float? x=null, float? y=null, float? z=null, float? yaw=null, string trigger=null)
        {
            Source=source; Frame=frame; Seconds=seconds; Valid=valid;
            X=x; Y=y; Z=z; Yaw=yaw; Trigger=trigger;
            if (string.IsNullOrWhiteSpace(source) || string.IsNullOrWhiteSpace(frame)
                || !(seconds>=0 && seconds<double.MaxValue) || !Finite(x) || !Finite(y)
                || !Finite(z) || !Finite(yaw) || (valid && x==null && y==null && z==null
                && yaw==null && string.IsNullOrWhiteSpace(trigger)))
                throw new ArgumentException("Missing input identity, valid time or measured channel");
        }
        static bool Finite(float? v) => !v.HasValue || Mathf.Abs(v.Value)<=float.MaxValue;
    }

    public interface ICommandInputSource { event Action<CommandInput> Measured; }

    public sealed class CardSlice
    {
        public const string Frame = "desk.card.long-edge";
        double time = -1;
        float origin, held;
        public float Cut { get; private set; }
        public bool Tracking { get; private set; }
        public bool Apply(CommandInput input)
        {
            if (input.Source!="card" || input.Frame!=Frame || input.Seconds<=time) return false;
            time = input.Seconds;
            if (!input.Valid || !input.X.HasValue) { Tracking=false; return false; }
            // Re-anchor after occlusion. The cut remains at its last valid depth.
            if (!Tracking) { origin=input.X.Value; held=Cut; Tracking=true; }
            Cut=Mathf.Clamp(held + 3f*(input.X.Value-origin),0,.6f);
            return true;
        }
    }
}
