using System;
using System.Collections.Generic;
using System.Linq;
using TangibleInput;

static class ScanChecks
{
    public static void Run()
    {
        var registry = new Dictionary<int,string> { [0] = "phone", [1] = "bottle" };
        var patch = (from u in new[] { .26f, .38f, .62f, .74f }
                     from v in new[] { .26f, .74f }
                     select (u, v, y: .70f)).ToArray();
        var tag = (id: 0, u: .5f, v: .5f, y: (float?).71f);
        SceneSnapshot Scan(float? height, IEnumerable<(float,float,float)> hits) =>
            SceneScan.Capture(null, 0, registry, new[] { (0, .5f, .5f, height) }, hits);
        RelationState Near(SceneSnapshot shot) =>
            shot.Relations.Single(r => r.Subject == "phone" && r.Predicate == "markerNearPlane").State;
        int count = 0;
        void Require(bool pass, string why)
        {
            if (!pass) throw new InvalidOperationException(why);
            count++;
        }

        var rest = Scan(tag.y, patch);
        Require(Near(rest) == RelationState.Present && rest.Relations.All(x => x.Predicate != "supportedBy"), "no contact inference");
        Require(Near(Scan(.79f, patch)) == RelationState.Absent, "lift");
        Require(Near(Scan(.733f, patch)) == RelationState.Unknown, "dead band");
        Require(Near(Scan(null, patch)) == RelationState.Unknown, "no tag depth");
        Require(Near(Scan(.71f, patch.Take(6))) == RelationState.Unknown, "sparse");
        Require(Near(Scan(.71f, patch.Concat(patch.Select(p => (p.u, p.v, 0f))))) == RelationState.Unknown, "competing heights");
        Require(Near(Scan(.71f, patch.Select(p => (p.u, .5f, p.y)))) == RelationState.Unknown, "one row");
        Require(Near(Scan(.71f, patch.Concat(new[] { (.6f, .5f, -.4f) }))) == RelationState.Present, "outlier");
        var edge = SceneScan.Capture(null, 0, registry, new[] { (0, .9f, .4f, tag.y) }, patch);
        Require(Near(edge) == RelationState.Unknown, "outside observed patch");
        var duplicate = SceneScan.Capture(rest, 10, registry, new[] { tag, tag, (1, .5f, .5f, tag.y) }, patch);
        Require(duplicate.Entities["phone"].Observation.Source == "duplicate-id" && Near(duplicate) == RelationState.Unknown &&
                duplicate.Entities["bottle"].Observation.Visibility == Visibility.Visible, "ambiguous ID isolated");
        var lost = SceneScan.Capture(duplicate, 20, registry, new[] { (2, .5f, .5f, tag.y) }, patch);
        Require(lost.Entities.Count == 3 && lost.Entities["phone"].LastSeenAtMs == 0 &&
                lost.Entities["phone"].Observation.Measurements.Count == 0, "unknown tag and loss");
        var back = SceneScan.Capture(lost, 30, registry, new[] { (0, .5f, .5f, (float?)null) }, patch.Take(0));
        Require(back.Entities["phone"].LastSeenAtMs == 30 && Near(back) == RelationState.Unknown &&
                back.Entities["phone"].Observation.Measurements.Count == 2, "RGB-only recovery");
        Require(Near(Scan(float.NaN, patch)) == RelationState.Unknown, "invalid depth");
        var isolated = Scan(tag.y, patch.Take(0));
        Require(Near(isolated) == RelationState.Unknown && isolated.Entities["phone"].Observation.Measurements.Count == 3,
                "marker depth alone does not establish a surface");
        Console.WriteLine($"Scene scan · {count} synthetic checks");
    }
}
