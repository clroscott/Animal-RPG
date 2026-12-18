using System.Numerics;
using System.Text.Json.Nodes;
using AnimalRPG.Core;

internal static class BiologyChecks
{
    public static void Run()
    {
        Check(HexBlend.Weights(Vector2.Zero).All(v => Math.Abs(v - 1f / 6) < .0001f), "Even centre mixture");
        for (var i = 0; i < 6; i++)
        {
            var w = HexBlend.Weights(HexBlend.Corner(i));
            Check(w[i] == 1 && w.Sum() == 1, "Pure corner");
            var middle = (HexBlend.Corner(i) + HexBlend.Corner((i + 1) % 6)) / 2;
            var edge = HexBlend.Weights(middle);
            Check(Math.Abs(edge[i] - .5f) < .0001f && Math.Abs(edge[(i + 1) % 6] - .5f) < .0001f, "Edge mixture");
        }
        var random = new Random(42);
        for (var sample = 0; sample < 1500; sample++)
        {
            var point = HexBlend.Project(new Vector2(random.NextSingle() * 4 - 2, random.NextSingle() * 4 - 2));
            var weights = HexBlend.Weights(point);
            Check(weights.All(v => float.IsFinite(v) && v >= 0) && Math.Abs(weights.Sum() - 1) < .0001f, "Finite normalized mix");
            var reconstructed = Vector2.Zero;
            for (var i = 0; i < 6; i++) reconstructed += HexBlend.Corner(i) * weights[i];
            Check(Vector2.Distance(point, reconstructed) < .001f, "Hex position round trip");
            Check(HexBlend.Percentages(point).Sum() == 100, "Percent readout totals 100");
        }
        var oldPoint = AncestryPlane.Position(90, 60);
        var oldMix = AncestryPlane.Influences(oldPoint.X, oldPoint.Y);
        Check(Math.Abs(oldMix.Horizontal - 90) < .001f && Math.Abs(oldMix.Vertical - 60) < .001f, "Legacy plane no-op round trip");

        var session = new CharacterCreationSession(random);
        session.SetMix("covering", HexBlend.Corner(1));
        Check(session.Draft.Biology!.Mix("covering")[1] == 1, "Direct biological control");
        try { session.Confirm(_ => throw new IOException("Simulated write failure")); throw new Exception("FAIL: failed save accepted"); }
        catch (IOException) { Check(session.IsEditing, "Failed confirmation retains draft"); }
        session.Confirm(_ => { });
        Check(!session.IsEditing, "One-time founder confirmation");
        var saved = session.StartedLineage!;
        var value = saved.Current.Biology!.Traits["covering"].Y;
        session.Draft.Biology.Traits["covering"].Y = 0;
        Check(saved.Current.Biology.Traits["covering"].Y == value, "Confirmed snapshot isolated from draft");
        try { session.Randomize(random); throw new Exception("FAIL: confirmed founder randomized"); }
        catch (InvalidOperationException) { }
        var restored = LineageSave.FromJson(saved.ToJson());
        Check(restored.Current.Biology!.Mix("covering")[1] == 1, "Biology survives save/load");
        var child = new LineageRules().Child(restored.Current, random);
        child.Biology!.Validate();
        Check(!ReferenceEquals(child.Biology, restored.Current.Biology) && restored.Current.Biology.Mix("covering")[1] == 1, "Inherited biology is independent");
        var heirSave = new LineageSave { Ancestors = [restored.Current], Current = child, CustomizationBaseline = child.Copy() };
        LineageSave.FromJson(heirSave.ToJson());
        var broken = JsonNode.Parse(saved.ToJson())!.AsObject();
        broken["Current"]!["Biology"]!["Traits"]!["covering"]!["X"] = 99;
        try { LineageSave.FromJson(broken.ToJsonString()); throw new Exception("FAIL: invalid biology accepted"); }
        catch (InvalidDataException) { }
        var legacy = new LineageSave { Current = new LineageRules().Founder(random) }.ToJson().Replace($"\"Version\": {LineageSave.CurrentVersion}", "\"Version\": 1");
        var migrated = LineageSave.FromJson(legacy);
        Check(migrated.Version == 2 && migrated.Current.Biology is null, "Complete v1 save migrates without fabricating biology");
        Console.WriteLine("PASS: 1500 hex mixtures, exact corners/edges, percent totals, creator lifecycle, biology inheritance and v1 compatibility.");
    }

    private static void Check(bool pass, string name) { if (!pass) throw new Exception("FAIL: " + name); }
}
