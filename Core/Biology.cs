using System.Numerics;
using System.Text.Json.Serialization;

namespace AnimalRPG.Core;

public sealed record TraitCategory(string Id, string Name, string Description, string[] Options);

public static class BiologyCatalog
{
    // First prototype vocabulary, not a finalized biological taxonomy.
    public static IReadOnlyList<TraitCategory> Categories { get; } = [
        new("covering", "Body covering", "Mix the materials that make up the creature's covering.", ["Fur", "Feathers", "Scales", "Smooth skin", "Quills", "Shell"]),
        new("frame", "Body frame", "Shape the overall silhouette and proportions.", ["Slender", "Compact", "Stocky", "Heavy", "Long-bodied", "Leggy"]),
        new("face", "Head & face", "Blend broad facial anatomy.", ["Muzzle", "Short face", "Beak", "Broad jaw", "Long snout", "Flat face"]),
        new("ears", "Ears & crest", "Shape the head's outer silhouette.", ["Pointed ears", "Round ears", "Long ears", "Feather crest", "Fin frills", "Low profile"]),
        new("forelimbs", "Arms & wings", "Shape weapon-capable forelimbs. Their covering comes from the covering mix.", ["Grasping", "Broad wings", "Long wings", "Swimming", "Broad paws", "Long reach"]),
        new("feet", "Legs & feet", "Mix foot structure and movement adaptations.", ["Paws", "Talons", "Hooves", "Webbed", "Heavy pads", "Springing"]),
        new("tail", "Tail", "Shape the tail and its adaptations.", ["Brush", "Long tail", "Feather fan", "Swimming", "Grasping", "Short tail"]),
        new("senses", "Senses", "Explore a mixture of sensory adaptations.", ["Vision", "Hearing", "Scent", "Night vision", "Touch", "Echolocation"]),
        new("defenses", "Natural features", "Explore innate weapons and protective features.", ["Claws", "Horns", "Tusks", "Thick hide", "Venom", "Regrowth"])
    ];
}

public sealed class TraitBlend
{
    [JsonRequired] public float X { get; set; }
    [JsonRequired] public float Y { get; set; }
    [JsonIgnore] public Vector2 Point => new(X, Y);
    public static TraitBlend At(Vector2 point) { point = HexBlend.Project(point); return new() { X = point.X, Y = point.Y }; }
    public TraitBlend Copy() => new() { X = X, Y = Y };
}

public sealed class BiologyProfile
{
    [JsonRequired] public Dictionary<string, TraitBlend> Traits { get; set; } = [];
    public BiologyProfile Copy() => new() { Traits = Traits.ToDictionary(p => p.Key, p => p.Value.Copy()) };
    public float[] Mix(string category) => HexBlend.Weights(Traits[category].Point);
    public string Dominant(string category)
    {
        var definition = BiologyCatalog.Categories.First(c => c.Id == category);
        var weights = Mix(category);
        return definition.Options[Array.IndexOf(weights, weights.Max())];
    }

    public static BiologyProfile Random(Random random)
    {
        var profile = new BiologyProfile();
        foreach (var category in BiologyCatalog.Categories)
            profile.Traits[category.Id] = TraitBlend.At(HexBlend.Corner(random.Next(6)) * (.65f + random.NextSingle() * .3f));
        return profile;
    }

    public static BiologyProfile FromLegacy(Character c)
    {
        var profile = new BiologyProfile();
        int[] anchors = [c.Get(Family.Avian) > c.Get(Family.Reptilian) && c.Get(Family.Avian) > c.Get(Family.Canine) ? 1 : c.Get(Family.Reptilian) > c.Get(Family.Canine) ? 2 : 0,
            c.Get(Feature.Build) > 65 ? 3 : c.Get(Feature.Build) < 35 ? 0 : 2,
            c.Get(Family.Avian) > 50 ? 2 : 0, c.Get(Family.Ursine) > 50 ? 1 : 0,
            c.Get(Feature.Flight) > 50 ? 1 : 0, c.Get(Feature.Water) > 50 ? 3 : 0,
            c.Get(Feature.Water) > 50 ? 3 : 0, 0, c.Get(Family.Horned) > 50 ? 1 : 0];
        for (var i = 0; i < BiologyCatalog.Categories.Count; i++) profile.Traits[BiologyCatalog.Categories[i].Id] = TraitBlend.At(HexBlend.Corner(anchors[i]) * .85f);
        return profile;
    }

    public void Validate()
    {
        if (Traits is null || Traits.Count != BiologyCatalog.Categories.Count) throw new InvalidDataException("Invalid biological profile.");
        foreach (var category in BiologyCatalog.Categories)
        {
            if (!Traits.TryGetValue(category.Id, out var blend) || blend is null || !float.IsFinite(blend.X) || !float.IsFinite(blend.Y) ||
                Vector2.Distance(blend.Point, HexBlend.Project(blend.Point)) > .0001f)
                throw new InvalidDataException("Invalid biological trait mix.");
        }
    }
}
