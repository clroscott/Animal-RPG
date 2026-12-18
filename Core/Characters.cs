using System.Text.Json;
using System.Text.Json.Serialization;

namespace AnimalRPG.Core;

public enum Family { Avian, Feline, Canine, Rodent, Tusker, Ursine, Horned, Reptilian, Aquatic }
public enum Feature { Build, Flight, Water, Protection, Vision }

// All values and ranges in this lab are experiments, not approved game balance.
// Affinities are independent, not percentages, identities or trait restrictions.
public sealed class Character
{
    [JsonRequired] public Guid Id { get; set; } = Guid.NewGuid();
    [JsonRequired] public Guid? ParentId { get; set; }
    [JsonRequired] public string Name { get; set; } = "New founder";
    [JsonRequired] public int Generation { get; set; } = 1;
    [JsonRequired] public int AppearanceSeed { get; set; }
    [JsonRequired] public float Hue { get; set; } = .10f;
    [JsonRequired] public float[] Affinities { get; set; } = new float[9];
    [JsonRequired] public float[] Features { get; set; } = [45, 20, 20, 30, 50];
    [JsonRequired] public Dictionary<string, float> Skills { get; set; } = new()
    {
        ["Weapon proficiency"] = 35,
        ["Navigation"] = 20,
        ["Medicine"] = 10
    };
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public BiologyProfile? Biology { get; set; }

    public Character Copy() => new()
    {
        Id = Id, ParentId = ParentId, Name = Name, Generation = Generation,
        AppearanceSeed = AppearanceSeed, Hue = Hue,
        Affinities = (float[])Affinities.Clone(), Features = (float[])Features.Clone(),
        Skills = new Dictionary<string, float>(Skills), Biology = Biology?.Copy()
    };

    public Family StrongestFamily => (Family)Array.IndexOf(Affinities, Affinities.Max());
    public float Get(Family family) => Affinities[(int)family];
    public float Get(Feature feature) => Features[(int)feature];
}

public sealed class LineageRules
{
    // Named tunables intentionally keep provisional balance out of presentation.
    public float MutationRange { get; init; } = 14;
    public float HeirAdjustment { get; init; } = 8;
    public float HueAdjustment { get; init; } = .08f;
    public float SkillRetentionMin { get; init; } = .45f;
    public float SkillRetentionMax { get; init; } = .70f;

    public Character Founder(Random random)
    {
        var c = new Character { Name = Name(random), AppearanceSeed = random.Next(), Hue = random.NextSingle() };
        for (var i = 0; i < c.Affinities.Length; i++) c.Affinities[i] = random.Next(0, 30);
        c.Affinities[random.Next(9)] = random.Next(65, 101);
        c.Affinities[random.Next(9)] = random.Next(30, 80);
        for (var i = 0; i < c.Features.Length; i++) c.Features[i] = random.Next(10, 91);
        return c;
    }

    // This only previews the established solo continuation route. Partner benefits
    // and the no-heir death fallback are deliberately not assigned rules here.
    public Character Child(Character parent, Random random)
    {
        var c = parent.Copy();
        c.Id = Guid.NewGuid();
        c.ParentId = parent.Id;
        c.Generation++;
        c.Name = Name(random);
        c.AppearanceSeed = random.Next();
        c.Hue = Math.Clamp(parent.Hue + Between(random, -.06f, .06f), 0, 1);
        for (var i = 0; i < c.Affinities.Length; i++)
            c.Affinities[i] = Math.Clamp(parent.Affinities[i] + Between(random, -MutationRange, MutationRange), 0, 100);
        for (var i = 0; i < c.Features.Length; i++)
            c.Features[i] = Math.Clamp(parent.Features[i] + Between(random, -MutationRange, MutationRange), 0, 100);
        if (c.Biology is not null)
            foreach (var blend in c.Biology.Traits.Values)
            {
                var point = HexBlend.Project(blend.Point + new System.Numerics.Vector2(Between(random, -MutationRange, MutationRange), Between(random, -MutationRange, MutationRange)) / 100);
                blend.X = point.X; blend.Y = point.Y;
            }
        foreach (var key in c.Skills.Keys.ToArray())
            c.Skills[key] = parent.Skills[key] * Between(random, SkillRetentionMin, SkillRetentionMax);
        return c;
    }

    // Always clamp against the original generated child, preventing repeated
    // slider edits from gradually bypassing the customization allowance.
    public float Adjust(float requested, float baseline) => Math.Clamp(requested,
        Math.Max(0, baseline - HeirAdjustment), Math.Min(100, baseline + HeirAdjustment));

    private static float Between(Random r, float min, float max) => min + r.NextSingle() * (max - min);
    private static string Name(Random r)
    {
        string[] first = ["Ash", "Bri", "Cor", "Fen", "Kel", "Mor", "Nim", "Or", "Re", "Tal", "Ves", "Wren"];
        string[] last = ["a", "en", "is", "o", "ra", "rin", "wyn", "ek"];
        return first[r.Next(first.Length)] + last[r.Next(last.Length)];
    }
}

public sealed class LineageSave
{
    public const int CurrentVersion = 2;
    public const int MaxAncestors = 1000;
    public const int MaxJsonLength = 8 * 1024 * 1024;
    [JsonRequired] public int Version { get; set; } = CurrentVersion;
    [JsonRequired] public List<Character> Ancestors { get; set; } = [];
    [JsonRequired] public Character Current { get; set; } = new();
    [JsonRequired] public Character? CustomizationBaseline { get; set; }

    public string ToJson() => JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });

    public static LineageSave FromJson(string json, LineageRules? rules = null)
    {
        if (string.IsNullOrWhiteSpace(json) || json.Length > MaxJsonLength)
            throw new InvalidDataException("Empty or oversized lineage save.");
        try
        {
            using var document = JsonDocument.Parse(json);
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty("Version", out var version) ||
                version.ValueKind != JsonValueKind.Number || !version.TryGetInt32(out var versionNumber))
                throw new InvalidDataException("Missing or invalid save version.");
            // Check this before reading the current schema. Never mistake a newer
            // format for corruption and replace it with an older backup.
            if (versionNumber is not (1 or CurrentVersion)) throw new NotSupportedException($"Unsupported lineage save version: {versionNumber}.");
            var save = root.Deserialize<LineageSave>() ?? throw new InvalidDataException("Empty save.");
            save.Version = CurrentVersion;
            save.Validate(rules ?? new LineageRules());
            return save;
        }
        catch (JsonException e) { throw new InvalidDataException("Malformed or incomplete lineage save.", e); }
    }

    private void Validate(LineageRules rules)
    {
        if (Current is null || Ancestors is null || Ancestors.Count > MaxAncestors)
            throw new InvalidDataException("Invalid lineage save.");
        var ids = new HashSet<Guid>();
        Character? previous = null;
        var generation = 1;
        foreach (var c in Ancestors.Append(Current))
        {
            ValidateCharacter(c);
            if (!ids.Add(c.Id) || c.Generation != generation++ || c.ParentId != previous?.Id)
                throw new InvalidDataException("Broken lineage history.");
            previous = c;
        }
        if (Current.Generation == 1)
        {
            if (CustomizationBaseline is not null) throw new InvalidDataException("A founder cannot have an heir baseline.");
            return;
        }
        var baseline = CustomizationBaseline ?? throw new InvalidDataException("Missing heir customization baseline.");
        ValidateCharacter(baseline);
        if (baseline.Id != Current.Id || baseline.ParentId != Current.ParentId || baseline.Generation != Current.Generation)
            throw new InvalidDataException("Heir customization baseline does not match.");
        if (Current.Affinities.Zip(baseline.Affinities).Concat(Current.Features.Zip(baseline.Features))
                .Any(pair => Math.Abs(pair.First - pair.Second) > rules.HeirAdjustment + .001f) ||
            Math.Abs(Current.Hue - baseline.Hue) > rules.HueAdjustment + .00001f)
            throw new InvalidDataException("Heir customization exceeds its allowed range.");
        if ((Current.Biology is null) != (baseline.Biology is null)) throw new InvalidDataException("Heir biology does not match its baseline.");
        if (Current.Biology is not null && baseline.Biology is not null)
            foreach (var category in BiologyCatalog.Categories)
                if (System.Numerics.Vector2.Distance(Current.Biology.Traits[category.Id].Point, baseline.Biology.Traits[category.Id].Point) > rules.HeirAdjustment / 100 + .0001f)
                    throw new InvalidDataException("Heir biological edits exceed their allowed range.");
    }

    private static void ValidateCharacter(Character c)
    {
        if (c is null || c.Id == Guid.Empty || string.IsNullOrWhiteSpace(c.Name) || c.Name.Length > 40 || c.Generation < 1 || c.AppearanceSeed < 0 ||
            c.Affinities is null || c.Affinities.Length != 9 || c.Features is null || c.Features.Length != 5 ||
            c.Skills is null || c.Skills.Count > 30 || !float.IsFinite(c.Hue) || c.Hue is < 0 or > 1 ||
            c.Skills.Keys.Any(key => string.IsNullOrWhiteSpace(key) || key.Length > 80) ||
            c.Affinities.Concat(c.Features).Concat(c.Skills.Values).Any(v => !float.IsFinite(v) || v is < 0 or > 100))
            throw new InvalidDataException("Invalid character data.");
        c.Biology?.Validate();
    }
}
