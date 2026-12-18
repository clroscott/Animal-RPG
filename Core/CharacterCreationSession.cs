namespace AnimalRPG.Core;

// A founder is edited once. Confirmed/loaded lineage snapshots are kept separate
// from the editable draft; later heir creation belongs to a different flow.
public sealed class CharacterCreationSession
{
    public Character Draft { get; private set; }
    public LineageSave? StartedLineage { get; private set; }
    public bool IsEditing => StartedLineage is null;

    public CharacterCreationSession(Random random) => Draft = NewDraft(random);

    public void Randomize(Random random)
    {
        RequireEditing();
        Draft = NewDraft(random);
    }

    public void SetMix(string category, System.Numerics.Vector2 point)
    {
        RequireEditing();
        if (!Draft.Biology!.Traits.ContainsKey(category)) throw new ArgumentException("Unknown trait category.");
        Draft.Biology.Traits[category] = TraitBlend.At(point);
    }

    public void Confirm(Action<LineageSave> persist)
    {
        RequireEditing();
        var snapshot = new LineageSave { Current = Draft.Copy() };
        snapshot = LineageSave.FromJson(snapshot.ToJson());
        persist(snapshot);
        StartedLineage = LineageSave.FromJson(snapshot.ToJson());
    }

    public void Continue(LineageSave save) => StartedLineage = LineageSave.FromJson(save.ToJson());

    private void RequireEditing()
    {
        if (!IsEditing) throw new InvalidOperationException("This character has already been created.");
    }

    private static Character NewDraft(Random random)
    {
        var c = new LineageRules().Founder(random);
        c.Biology = BiologyProfile.Random(random);
        c.Hue = new[] { .075f, .10f, .14f, .34f, .48f, .57f, .68f }[random.Next(7)];
        return c;
    }
}
