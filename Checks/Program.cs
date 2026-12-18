using AnimalRPG.Core;

var rules = new LineageRules();
var random = new Random(1987);
var parent = rules.Founder(random);
var original = new LineageSave { Current = parent }.ToJson();
for (var i = 0; i < 500; i++)
{
    var child = rules.Child(parent, random);
    Check(child.ParentId == parent.Id && child.Id != parent.Id && child.Generation == 2, "Lineage identity");
    Check(child.Affinities.Concat(child.Features).All(v => v is >= 0 and <= 100), "Trait bounds");
    Check(child.Affinities.Zip(parent.Affinities).All(p => Math.Abs(p.First - p.Second) <= rules.MutationRange + .001f), "Biological inheritance");
    Check(child.Skills.All(s => s.Value >= parent.Skills[s.Key] * rules.SkillRetentionMin && s.Value <= parent.Skills[s.Key] * rules.SkillRetentionMax), "Partial learned skill inheritance");
}
Check(new LineageSave { Current = parent }.ToJson() == original, "Parent remains unchanged");
Check(rules.Adjust(100, 40) == 48 && rules.Adjust(0, 40) == 32 && rules.Adjust(100, 98) == 100, "Heir adjustment limits");
var mutant = parent.Copy();
mutant.Affinities = new float[9]; mutant.Affinities[(int)Family.Canine] = 100;
mutant.Features[(int)Feature.Flight] = 100;
var mutantChild = rules.Child(mutant, random);
Check(mutantChild.Get(Feature.Flight) >= 86, "No ancestry gate on mutant flight");
var baseline = rules.Child(parent, random);
var edited = baseline.Copy();
edited.Features[0] = rules.Adjust(100, baseline.Features[0]);
var save = new LineageSave { Ancestors = [parent], Current = edited, CustomizationBaseline = baseline };
var loaded = LineageSave.FromJson(save.ToJson());
Check(loaded.ToJson() == save.ToJson(), "Save round trip preserves ancestry and customization limits");
Check(loaded.CustomizationBaseline!.Features[0] == baseline.Features[0], "Save preserves original customization baseline");
Reject("{}", "Incomplete save");
try { LineageSave.FromJson(save.ToJson().Replace($"\"Version\": {LineageSave.CurrentVersion}", "\"Version\": 999")); throw new Exception("FAIL: Future save version"); }
catch (NotSupportedException) { }
var malformed = new LineageSave { Current = new Character { Affinities = [1, 2] } };
Reject(malformed.ToJson(), "Malformed ancestry");
SaveChecks.Run(save);
BiologyChecks.Run();
Console.WriteLine("PASS: 500 inheritance samples, mutant freedom, adjustment bounds, parent isolation, strict save validation, atomic save/backup recovery and future-version preservation.");

static void Check(bool pass, string name) { if (!pass) throw new Exception("FAIL: " + name); }
static void Reject(string json, string name)
{
    try { LineageSave.FromJson(json); }
    catch (InvalidDataException) { return; }
    throw new Exception("FAIL: " + name);
}
