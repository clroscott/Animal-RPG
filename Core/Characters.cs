using System.Text.Json;

namespace AnimalRPG.Core;

public enum Family { Avian, Feline, Canine, Rodent, Tusker, Ursine, Horned, Reptilian, Aquatic }
public enum Feature { Build, Flight, Water, Protection, Vision }

// All values and ranges in this lab are experiments, not approved game balance.
// Affinities are independent, not percentages, identities or trait restrictions.
public sealed class Character
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid? ParentId { get; set; }
    public string Name { get; set; } = "New founder";
    public int Generation { get; set; } = 1;
    public int AppearanceSeed { get; set; }
    public float Hue { get; set; } = .10f;
    public float[] Affinities { get; set; } = new float[9];
    public float[] Features { get; set; } = [45, 20, 20, 30, 50];
    public Dictionary<string, float> Skills { get; set; } = new()
    {
        ["Weapon proficiency"] = 35,
        ["Navigation"] = 20,
        ["Medicine"] = 10
    };

    public Character Copy() => new()
    {
        Id = Id, ParentId = ParentId, Name = Name, Generation = Generation,
        AppearanceSeed = AppearanceSeed, Hue = Hue,
        Affinities = (float[])Affinities.Clone(), Features = (float[])Features.Clone(),
        Skills = new Dictionary<string, float>(Skills)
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
    public int Version { get; set; } = 1;
    public List<Character> Ancestors { get; set; } = [];
    public Character Current { get; set; } = new();
    public Character? CustomizationBaseline { get; set; }

    public string ToJson() => JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });

    public static LineageSave FromJson(string json)
    {
        using var document = JsonDocument.Parse(json);
        if (document.RootElement.ValueKind != JsonValueKind.Object ||
            !document.RootElement.TryGetProperty("Version", out _) ||
            !document.RootElement.TryGetProperty("Current", out _))
            throw new InvalidDataException("Missing lineage data.");
        var save = JsonSerializer.Deserialize<LineageSave>(json) ?? throw new InvalidDataException("Empty save.");
        if (save.Version != 1 || save.Current is null || save.Ancestors is null || save.Ancestors.Count > 1000)
            throw new InvalidDataException("Unsupported or invalid lineage save.");
        foreach (var c in save.Ancestors.Append(save.Current).Concat(save.CustomizationBaseline is null ? [] : new[] { save.CustomizationBaseline }))
            Validate(c);
        if (save.CustomizationBaseline is { } baseline && (baseline.Id != save.Current.Id || baseline.Generation != save.Current.Generation))
            throw new InvalidDataException("Heir customization baseline does not match.");
        if (save.Current.Generation > 1 && save.CustomizationBaseline is null)
            throw new InvalidDataException("Missing heir customization baseline.");
        return save;
    }

    private static void Validate(Character c)
    {
        if (c is null || string.IsNullOrWhiteSpace(c.Name) || c.Name.Length > 40 || c.Generation < 1 ||
            c.Affinities is null || c.Affinities.Length != 9 || c.Features is null || c.Features.Length != 5 ||
            c.Skills is null || c.Skills.Count > 30 || !float.IsFinite(c.Hue) || c.Hue is < 0 or > 1 ||
            c.Affinities.Concat(c.Features).Concat(c.Skills.Values).Any(v => !float.IsFinite(v) || v is < 0 or > 100))
            throw new InvalidDataException("Invalid character data.");
    }
}
