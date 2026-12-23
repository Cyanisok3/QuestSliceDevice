using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using TangibleInput;

static class Program
{
    record InputCase(string Name, JsonElement Events, int Count = 0, bool Active = false, bool Reject = false);
    record Expected(Visibility Visibility, RelationState State, long LastSeenAtMs);
    record Frame(long AtMs, Observation[] Observations, Relation[] Relations, Expected Expected);
    record Batch(long AtMs, Observation[] Observations, Relation[] Relations);
    record ParseCase(string Name, TaskEvent[] Events, string[] Expected, string[] Stale = null);

    static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
        RespectRequiredConstructorParameters = true,
        Converters = { new JsonStringEnumConverter(allowIntegerValues: false) }
    };

    static T[] Read<T>(string name) => JsonSerializer.Deserialize<T[]>(File.ReadAllText(
        Path.Combine(AppContext.BaseDirectory, "Fixtures", name + ".json")), Json);

    static int failures;
    static void Check(bool condition, string label)
    {
        if (condition) return;
        Console.Error.WriteLine("FAIL " + label);
        failures++;
    }

    static void Reject(Action operation, string label)
    {
        try { operation(); }
        catch (ArgumentException) { return; }
        Check(false, label);
    }

    static void Input()
    {
        var cases = Read<InputCase>("input");
        foreach (var c in cases)
        {
            if (c.Reject)
            {
                Reject(() => TaskInput.Replay(c.Events.Deserialize<TaskEvent[]>(Json)), c.Name);
                continue;
            }
            var events = c.Events.Deserialize<TaskEvent[]>(Json);
            var log = TaskInput.Replay(events);
            string saved = JsonSerializer.Serialize(log.History, Json);
            var restored = TaskInput.Replay(JsonSerializer.Deserialize<TaskEvent[]>(saved, Json));
            Check(restored.Active == c.Active && restored.History.Count == c.Count &&
                  saved == JsonSerializer.Serialize(restored.History, Json) &&
                  restored.History[0].Text == events[0].Text, c.Name);
        }
        Console.WriteLine($"Input · {cases.Length} histories");
    }

    static void Scene()
    {
        var frames = Read<Frame>("scene");
        SceneSnapshot snapshot = null;
        var snapshots = new List<SceneSnapshot>();
        foreach (var f in frames)
        {
            snapshot = PhysicalScene.Capture(snapshot, f.AtMs, f.Observations, f.Relations);
            snapshots.Add(snapshot);
            var phone = snapshot.Entities["phone"];
            var link = snapshot.Relations.Single();
            Check(phone.LastSeenAtMs == f.Expected.LastSeenAtMs &&
                  phone.Observation.Visibility == f.Expected.Visibility &&
                  link.State == f.Expected.State && link.Subject == "phone" && link.Target == "desk" &&
                  link.Predicate == "supportedBy", "scene @ " + f.AtMs);
        }
        var first = frames.First();
        Check(snapshots[0].Entities["phone"].Observation.MarkerId == null &&
              snapshots[1].Entities["phone"].Observation.MarkerId == 0 &&
              snapshots[1].Entities["phone"].Observation.Source == "camera" &&
              snapshots[1].Relations[0].Source == "manual", "marker and provenance");
        Reject(() => PhysicalScene.Capture(snapshot, snapshot.AtMs, first.Observations, first.Relations), "old time");
        Reject(() => PhysicalScene.Capture(null, 0, first.Observations.Take(1), first.Relations), "dangling edge");
        Reject(() => PhysicalScene.Capture(null, 0, first.Observations.Concat(first.Observations), first.Relations), "duplicate ID");
        var hidden = PhysicalScene.Capture(null, 0, frames[2].Observations, first.Relations);
        Check(hidden.Entities["phone"].LastSeenAtMs == null &&
              hidden.Relations[0].State == RelationState.Unknown, "no invented first sighting or support");
        var x = new Measurement("x", 0, "m", "desk");
        var card = new Observation("card", EntityKind.Object, Visibility.Visible, "camera", null, new[] { x });
        var seen = PhysicalScene.Capture(null, 0, new[] { card }, Array.Empty<Relation>());
        var lost = PhysicalScene.Capture(seen, 1, Array.Empty<Observation>(), Array.Empty<Relation>());
        Check(seen.Entities["card"].Observation.Measurements.Single().Value == 0 &&
              lost.Entities["card"].Observation.Measurements.Count == 0, "zero differs from missing");
        Reject(() => new Measurement("x", double.NaN, "m", "desk"), "nonfinite value");
        Reject(() => new Measurement("x", 1, "m", ""), "missing frame");
        Reject(() => new Observation("card", EntityKind.Object, Visibility.Unknown, "camera", null, new[] { x }), "stale measurement");
        Console.WriteLine($"Scene · {frames.Length} frames + 9 identity / validity checks");
    }

    static string Key(Claim c) => c.Field + "=" + (c.Operator == null ? "" : c.Operator + " ") +
                                   c.Value + (c.Unit == null ? "" : " " + c.Unit);

    static void Parse()
    {
        var cases = Read<ParseCase>("parser");
        ITaskParser parser = new RuleTaskParser();
        int missing = 0, invented = 0, stale = 0;
        foreach (var c in cases)
        {
            var result = parser.Parse(c.Events);
            var last = c.Events.Last();
            Check(last.Kind == EditKind.Cancel ? result == null :
                result?.Revision == last.Revision && result.RequestId == last.RequestId, c.Name + " identity");
            var claims = result?.Claims ?? Array.Empty<Claim>();
            foreach (var claim in claims)
            {
                string source = c.Events.Single(e => e.Revision == claim.Revision).Text;
                Check(claim.Length > 0 && source.Substring(claim.Start, claim.Length) == claim.Quote, c.Name + " evidence");
            }
            var actual = claims.Select(Key).ToList();
            foreach (var key in c.Expected)
                if (!actual.Remove(key)) { missing++; Check(false, c.Name + " missing " + key); }
            foreach (var key in actual)
            {
                bool old = c.Stale?.Contains(key) == true;
                if (old) stale++; else invented++;
                Check(false, c.Name + (old ? " stale " : " invented ") + key);
            }
            Check(JsonSerializer.Serialize(result, Json) == JsonSerializer.Serialize(parser.Parse(c.Events), Json),
                c.Name + " deterministic replay");
        }
        Console.WriteLine($"Parser · {cases.Length} cases · missing {missing}, invented {invented}, stale {stale}");
    }

    static void Write(object value) => Console.WriteLine(JsonSerializer.Serialize(value, Json));

    static void ReplayFile(string module, string path)
    {
        var raw = File.ReadAllText(path);
        if (module == "scene")
        {
            var snapshots = new List<SceneSnapshot>();
            if (Path.GetExtension(path).Equals(".jsonl", StringComparison.OrdinalIgnoreCase))
                raw = "[" + string.Join(",", raw.Split('\n').Where(line => !string.IsNullOrWhiteSpace(line))) + "]";
            foreach (var frame in JsonSerializer.Deserialize<Batch[]>(raw, Json) ?? throw new JsonException("Missing frames"))
            {
                if (frame == null) throw new JsonException("Missing frame.");
                snapshots.Add(PhysicalScene.Capture(snapshots.LastOrDefault(), frame.AtMs, frame.Observations, frame.Relations));
            }
            Write(snapshots);
            return;
        }
        var events = JsonSerializer.Deserialize<TaskEvent[]>(raw, Json) ?? throw new JsonException("Missing events");
        if (module == "parser") Write(new RuleTaskParser().Parse(events));
        else
        {
            var log = TaskInput.Replay(events);
            Write(new { log.Active, log.History });
        }
    }

    static int Main(string[] args)
    {
        if (args.Length == 2 && (args[0] == "scene" || args[0] == "input" || args[0] == "parser"))
        {
            try { ReplayFile(args[0], args[1]); return 0; }
            catch (Exception e) when (e is ArgumentException || e is JsonException || e is IOException)
            {
                Console.Error.WriteLine(e.Message);
                return 2;
            }
        }
        switch (args.FirstOrDefault() ?? "all")
        {
            case "input": Input(); break;
            case "scene": Scene(); break;
            case "scan": ScanChecks.Run(); break;
            case "parser": Parse(); break;
            case "all": Input(); Scene(); Parse(); ScanChecks.Run(); break;
            case "inspect" when args.Length > 1:
                var events = args.Skip(1).Select((s, i) => new TaskEvent("preview", i + 1,
                    i == 0 ? EditKind.Submit : EditKind.Amend, s));
                Write(new RuleTaskParser().Parse(events));
                return 0;
            default:
                Console.Error.WriteLine("Use all | scan | input [path] | scene [path] | parser [path] | inspect <text> [amendment ...]");
                return 2;
        }
        Console.WriteLine(failures == 0 ? "PASS" : $"FAIL · {failures} checks");
        return failures == 0 ? 0 : 1;
    }
}
