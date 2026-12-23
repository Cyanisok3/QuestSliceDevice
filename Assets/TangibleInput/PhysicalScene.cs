using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace TangibleInput
{
    public enum EntityKind { Object, Surface }
    public enum Visibility { Unknown, Visible, OutOfView }
    public enum RelationState { Unknown, Present, Absent }

    // Optional measured attributes in a named coordinate frame. No derived capabilities.
    public sealed class Measurement
    {
        public string Channel { get; }
        public double Value { get; }
        public string Unit { get; }
        public string Frame { get; }

        public Measurement(string channel, double value, string unit, string frame)
        {
            if (string.IsNullOrWhiteSpace(channel) || string.IsNullOrWhiteSpace(unit) ||
                string.IsNullOrWhiteSpace(frame) || double.IsNaN(value) || double.IsInfinity(value))
                throw new ArgumentException("Measurements require a channel, a finite value, a unit and a frame.");
            Channel = channel;
            Value = value;
            Unit = unit;
            Frame = frame;
        }
    }

    public sealed class Observation
    {
        public string Id { get; }
        public EntityKind Kind { get; }
        public Visibility Visibility { get; }
        public string Source { get; }
        public int? MarkerId { get; }
        public IReadOnlyList<Measurement> Measurements { get; }

        public Observation(string id, EntityKind kind, Visibility visibility, string source, int? markerId = null,
            IReadOnlyList<Measurement> measurements = null)
        {
            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(source) || markerId < 0 ||
                !Enum.IsDefined(typeof(EntityKind), kind) || !Enum.IsDefined(typeof(Visibility), visibility))
                throw new ArgumentException("Invalid scene observation.");
            Id = id;
            Kind = kind;
            Visibility = visibility;
            Source = source;
            MarkerId = markerId;
            var values = new List<Measurement>(measurements ?? Array.Empty<Measurement>());
            if (values.Contains(null) || (values.Count != 0 && visibility != Visibility.Visible))
                throw new ArgumentException("Only visible observations carry current measurements.");
            Measurements = values.AsReadOnly();
        }
    }

    public sealed class SceneEntity
    {
        public Observation Observation { get; }
        public long? LastSeenAtMs { get; }

        internal SceneEntity(Observation observation, long? lastSeenAtMs)
        {
            Observation = observation;
            LastSeenAtMs = lastSeenAtMs;
        }
    }

    public sealed class Relation
    {
        public string Subject { get; }
        public string Predicate { get; }
        public string Target { get; }
        public RelationState State { get; }
        public string Source { get; }

        public Relation(string subject, string predicate, string target, RelationState state, string source)
        {
            if (string.IsNullOrWhiteSpace(subject) || string.IsNullOrWhiteSpace(predicate) ||
                string.IsNullOrWhiteSpace(target) || subject == target || string.IsNullOrWhiteSpace(source) ||
                !Enum.IsDefined(typeof(RelationState), state))
                throw new ArgumentException("Invalid relation.");
            Subject = subject;
            Predicate = predicate;
            Target = target;
            State = state;
            Source = source;
        }
    }

    public sealed class SceneSnapshot
    {
        public long AtMs { get; }
        public IReadOnlyDictionary<string, SceneEntity> Entities { get; }
        public IReadOnlyList<Relation> Relations { get; }

        internal SceneSnapshot(long atMs, Dictionary<string, SceneEntity> entities, List<Relation> relations)
        {
            AtMs = atMs;
            Entities = new ReadOnlyDictionary<string, SceneEntity>(entities);
            Relations = relations.AsReadOnly();
        }
    }

    public static class PhysicalScene
    {
        // One complete observation batch, in session milliseconds. Missing evidence expires.
        public static SceneSnapshot Capture(SceneSnapshot previous, long atMs,
            IEnumerable<Observation> observations, IEnumerable<Relation> relations)
        {
            if (observations == null || relations == null) throw new ArgumentException("Expected a full observation batch.");
            if (atMs < 0 || (previous != null && atMs <= previous.AtMs))
                throw new ArgumentOutOfRangeException(nameof(atMs));
            var entities = new Dictionary<string, SceneEntity>();
            foreach (var item in observations)
            {
                if (item == null) throw new ArgumentException("Missing observation.");
                SceneEntity old = null;
                if (previous != null) previous.Entities.TryGetValue(item.Id, out old);
                if (old != null && old.Observation.Kind != item.Kind)
                    throw new ArgumentException("Entity kind changed for " + item.Id);
                long? lastSeen = item.Visibility == Visibility.Visible ? atMs : old?.LastSeenAtMs;
                entities.Add(item.Id, new SceneEntity(item, lastSeen));
            }
            if (previous != null)
            {
                foreach (var pair in previous.Entities)
                {
                    if (entities.ContainsKey(pair.Key)) continue;
                    var old = pair.Value.Observation;
                    var missing = new Observation(old.Id, old.Kind, Visibility.Unknown, "unobserved");
                    entities.Add(old.Id, new SceneEntity(missing, pair.Value.LastSeenAtMs));
                }
            }

            var edges = new List<Relation>();
            var seen = new HashSet<(string, string, string)>();
            foreach (var link in relations)
            {
                if (link == null) throw new ArgumentException("Missing relation.");
                if (!entities.TryGetValue(link.Subject, out var from) ||
                    !entities.TryGetValue(link.Target, out var to) ||
                    !seen.Add((link.Subject, link.Predicate, link.Target)))
                    throw new ArgumentException("Missing endpoint or duplicate relation.");
                if (from.Observation.Visibility == Visibility.Visible && to.Observation.Visibility == Visibility.Visible)
                    edges.Add(link);
                else
                    edges.Add(Unknown(link));
            }
            if (previous != null)
                foreach (var link in previous.Relations)
                    if (seen.Add((link.Subject, link.Predicate, link.Target))) edges.Add(Unknown(link));
            return new SceneSnapshot(atMs, entities, edges);
        }

        static Relation Unknown(Relation link) =>
            new Relation(link.Subject, link.Predicate, link.Target, RelationState.Unknown, "unobserved");
    }
}
