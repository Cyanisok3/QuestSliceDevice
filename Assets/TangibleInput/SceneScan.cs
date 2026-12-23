using System;
using System.Collections.Generic;
using System.Linq;

namespace TangibleInput
{
    // One stationary view. UV uses the camera's bottom-left viewport; Y is in world metres.
    public static class SceneScan
    {
        public static SceneSnapshot Capture(SceneSnapshot previous, long atMs,
            IReadOnlyDictionary<int, string> objects,
            IEnumerable<(int id, float u, float v, float? y)> detections,
            IEnumerable<(float u, float v, float y)> horizontalHits)
        {
            const string surface = "horizontal-patch";
            var observations = new List<Observation>();
            var relations = new List<Relation>();
            var hits = horizontalHits.Where(p => Valid(p.u, p.v) && Finite(p.y)).ToArray();
            // Require broad spatial coverage, and abstain when two levels compete.
            var plane = hits.Select(seed => hits.Where(p => Math.Abs(p.y - seed.y) <= .015f).ToArray())
                .Where(g => g.Length >= 7 && g.Max(p => p.u) - g.Min(p => p.u) >= .20f &&
                            g.Max(p => p.v) - g.Min(p => p.v) >= .20f)
                .OrderByDescending(g => g.Length).FirstOrDefault();
            if (plane != null && plane.Length * 2 <= hits.Length) plane = null;
            float? height = plane?.OrderBy(p => p.y).ElementAt(plane.Length / 2).y;
            observations.Add(new Observation(surface, EntityKind.Surface,
                height.HasValue ? Visibility.Visible : Visibility.Unknown, "depth",
                measurements: height.HasValue ? new[] { WorldY(height.Value) } : null));

            var groups = detections.ToLookup(d => d.id);
            foreach (var pair in objects)
            {
                if (pair.Key < 0 || pair.Key >= 50) throw new ArgumentException("Expected a 4x4_50 marker ID.");
                var matches = groups[pair.Key].ToArray();
                var tag = matches.FirstOrDefault();
                bool unique = matches.Length == 1 && Valid(tag.u, tag.v);
                string source = matches.Length > 1 ? "duplicate-id" : "undetected";
                var measures = new List<Measurement>();
                var near = RelationState.Unknown;
                if (unique)
                {
                    source = "aruco";
                    measures.Add(new Measurement("u", tag.u, "normalized", "camera"));
                    measures.Add(new Measurement("v", tag.v, "normalized", "camera"));
                    if (tag.y.HasValue && Finite(tag.y.Value))
                    {
                        source = "aruco+depth";
                        measures.Add(WorldY(tag.y.Value));
                        // Use only a locally bracketed patch. Never extrapolate to a distant table.
                        if (height.HasValue && plane.Any(p => p.u < tag.u && p.v < tag.v) &&
                            plane.Any(p => p.u < tag.u && p.v > tag.v) &&
                            plane.Any(p => p.u > tag.u && p.v < tag.v) &&
                            plane.Any(p => p.u > tag.u && p.v > tag.v))
                        {
                            float gap = tag.y.Value - height.Value;
                            measures.Add(new Measurement("markerHeight", gap, "m", surface));
                            if (Math.Abs(gap) <= .02f) near = RelationState.Present;
                            else if (Math.Abs(gap) >= .05f) near = RelationState.Absent;
                        }
                    }
                }
                observations.Add(new Observation(pair.Value, EntityKind.Object,
                    unique ? Visibility.Visible : Visibility.Unknown,
                    source, pair.Key, measures));
                relations.Add(new Relation(pair.Value, "markerNearPlane", surface, near, "depth"));
            }
            return PhysicalScene.Capture(previous, atMs, observations, relations);
        }

        static Measurement WorldY(float y) => new Measurement("y", y, "m", "world");
        static bool Valid(float u, float v) => u >= 0 && u <= 1 && v >= 0 && v <= 1;
        static bool Finite(float x) => !float.IsNaN(x) && !float.IsInfinity(x);
    }
}
