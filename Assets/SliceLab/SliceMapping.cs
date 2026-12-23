using System;
using System.Collections.Generic;
using UnityEngine;

namespace SliceLab
{
    [Serializable] public class ProfileList { public Profile[] profiles; }

    [Serializable] public class Profile
    {
        public string proxyId, surfaceId, relation, command;
        public Vector3 axis;
        public float travelM, gain, limitM;
        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(proxyId) || string.IsNullOrWhiteSpace(surfaceId)
                || proxyId == surfaceId || relation != "supportedBy" || command != "SetClippingPlaneOffset"
                || !(axis.sqrMagnitude > 1e-8f && axis.sqrMagnitude < float.MaxValue)
                || !(travelM > 0 && gain > 0 && limitM > 0 && limitM <= 0.6f)
                || !Mathf.Approximately(travelM * gain, limitM))
                throw new ArgumentException("Invalid phone / surface / axis / travel configuration");
        }
    }

    // Position and rotation in a calibrated world frame. Seconds since session start.
    [Serializable] public struct PoseSample
    {
        public string id;
        public Vector3 position;
        public Quaternion rotation;
        public double seconds;
        public bool tracked;
    }

    public interface IPoseSource { event Action<PoseSample> Sampled; }

    public class SimulatedPhone : IPoseSource
    {
        public event Action<PoseSample> Sampled;
        public void Move(Profile profile, float along, float across, double seconds, bool tracked)
        {
            Vector3 axis = profile.axis.normalized;
            Vector3 transverse = Vector3.Cross(Mathf.Abs(axis.y) > .95f ? Vector3.forward : Vector3.up, axis).normalized;
            Sampled?.Invoke(new PoseSample { id=profile.proxyId, seconds=seconds, tracked=tracked,
                position=axis * along + transverse * across, rotation=Quaternion.identity });
        }
    }

    public class SliceMapping
    {
        public readonly Profile Config;
        public float OffsetM { get; private set; }
        public bool Tracking { get; private set; }
        double lastTime = -1;
        float baseOffset;
        Vector3 origin;
        public SliceMapping(Profile config) { config.Validate(); Config = config; }

        public bool Apply(PoseSample p)
        {
            if (p.id != Config.proxyId || !(p.seconds >= 0 && p.seconds >= lastTime && p.seconds < double.MaxValue)
                || (p.tracked && !(p.position.sqrMagnitude < float.MaxValue))) return false;
            lastTime = p.seconds;
            if (!p.tracked) { Tracking = false; return true; }
            // A new observation after occlusion establishes a fresh origin without jumping.
            if (!Tracking) { origin = p.position; baseOffset = OffsetM; Tracking = true; }
            float delta = Vector3.Dot(p.position - origin, Config.axis.normalized);
            OffsetM = Mathf.Clamp(baseOffset + Config.gain * delta, 0f, Config.limitM);
            return true;
        }
    }

    [Serializable] public struct TraceFrame
    {
        public PoseSample input;
        public float offsetM;
    }

    [Serializable] public class SliceTrace
    {
        public Profile config;
        public List<TraceFrame> frames = new List<TraceFrame>();
        public bool Verify()
        {
            var check = new SliceMapping(config);
            foreach (var frame in frames)
                if (!check.Apply(frame.input) || !(Mathf.Abs(frame.offsetM - check.OffsetM) < 1e-5f))
                    return false;
            return frames.Count > 0;
        }
    }
}