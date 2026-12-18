using AnimalRPG.Core;
using Godot;

namespace AnimalRPG;

public partial class CharacterCreation : Control
{
    private readonly Random _random = new();
    private CharacterCreationSession _session = null!;
    private LineageFileStore _store = null!;
    private string _category = "covering";
    private VBoxContainer _page = null!;
    private readonly Dictionary<string, Button> _categories = [];
    private readonly List<Button> _mixtureButtons = [];
    private Label _categoryTitle = null!, _description = null!, _status = null!, _summary = null!, _identity = null!;
    private LineEdit _name = null!;
    private HexTraitControl _hex = null!;
    private BiologicalCreaturePreview _preview = null!;
    private HSlider _hue = null!;
    private bool _refreshing;
    private ConfirmationDialog _replaceDialog = null!;

    public override void _Ready()
    {
        if (OS.GetCmdlineUserArgs().Contains("--lineage-lab"))
        { GetTree().CallDeferred(SceneTree.MethodName.ChangeSceneToFile, "res://Scenes/LineageLab.tscn"); return; }
        Theme = CreatorTheme.Make();
        GetWindow().Title = "Animal RPG — Create Character";
        _session = new CharacterCreationSession(_random);
        // Start with a readable creature; Randomize explores the full prototype vocabulary.
        foreach (var category in BiologyCatalog.Categories) _session.SetMix(category.Id, HexBlend.Corner(category.Id == "frame" ? 1 : 0));
        var smoke = OS.GetCmdlineUserArgs().Contains("--smoke-test");
        if (smoke) DirAccess.MakeDirRecursiveAbsolute(ProjectSettings.GlobalizePath("res://artifacts"));
        _store = new LineageFileStore(ProjectSettings.GlobalizePath(smoke ? "res://artifacts/creator-smoke.json" : "user://character.json"));
        Build(); Refresh();
        if (smoke) CallDeferred(MethodName.SmokeTest);
        if (OS.GetCmdlineUserArgs().Contains("--render-check")) CallDeferred(MethodName.RenderCheck);
        if (OS.GetCmdlineUserArgs().Contains("--write-preview")) CallDeferred(MethodName.WritePreview);
    }

    private void Build()
    {
        var margin = new MarginContainer(); AddChild(margin); margin.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        foreach (var side in new[] { "left", "right", "top", "bottom" }) margin.AddThemeConstantOverride("margin_" + side, 28);
        _page = Column(margin, 16);
        var header = Row(_page, 16);
        var titles = Column(header, 4); titles.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        Label(titles, "ANIMAL RPG  /  A NEW LINEAGE", 13, CreatorTheme.Gold);
        Label(titles, "Create your character", 30);
        if (_store.Exists) Button(header, "Continue saved character", ContinueSaved);
        Button(header, "Randomize", () => { _session.Randomize(_random); Refresh(); });
        _status = Label(_page, "Shape the creature through its biological features.", 15, CreatorTheme.Muted);
        _status.AutowrapMode = TextServer.AutowrapMode.WordSmart;

        var body = Row(_page, 20); body.SizeFlagsVertical = SizeFlags.ExpandFill;
        var navigation = Panel(body); navigation.CustomMinimumSize = new Vector2(250, 0);
        var nav = Column(navigation, 7);
        Label(nav, "BIOLOGICAL FEATURES", 13, CreatorTheme.Gold);
        foreach (var category in BiologyCatalog.Categories)
        {
            var id = category.Id;
            var button = Button(nav, category.Name, () => { _category = id; Refresh(); });
            button.Alignment = HorizontalAlignment.Left; button.ToggleMode = true;
            button.CustomMinimumSize = new Vector2(0, 46);
            _categories[id] = button;
        }

        var controlsPanel = Panel(body); controlsPanel.CustomMinimumSize = new Vector2(400, 0);
        var controls = Column(controlsPanel, 10);
        _categoryTitle = Label(controls, "", 24);
        _description = Label(controls, "", 15, CreatorTheme.Muted); _description.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        _hex = new HexTraitControl(); controls.AddChild(_hex);
        _hex.Changed += point => { if (!_refreshing && _session.IsEditing) { _session.SetMix(_category, point); Refresh(); } };
        Label(controls, "Drag inside the hex · Arrow keys to adjust", 13, CreatorTheme.Muted);
        var choices = new GridContainer { Columns = 2 }; choices.AddThemeConstantOverride("h_separation", 8); choices.AddThemeConstantOverride("v_separation", 8); controls.AddChild(choices);
        for (var i = 0; i < 6; i++)
        {
            var index = i;
            var button = Button(choices, "", () => { _session.SetMix(_category, HexBlend.Corner(index)); Refresh(); });
            button.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            _mixtureButtons.Add(button);
        }
        var note = Label(controls, "Percentages describe the feature mix. Anatomy rules shape how it appears.", 13, CreatorTheme.Muted);
        note.AutowrapMode = TextServer.AutowrapMode.WordSmart;

        var portrait = Column(body, 9); portrait.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        _identity = Label(portrait, "", 24);
        var previewPanel = Panel(portrait); previewPanel.SizeFlagsVertical = SizeFlags.ExpandFill;
        _preview = new BiologicalCreaturePreview { CustomMinimumSize = new Vector2(340, 410), SizeFlagsHorizontal = SizeFlags.ExpandFill, SizeFlagsVertical = SizeFlags.ExpandFill };
        previewPanel.AddChild(_preview);
        _summary = Label(portrait, "", 15, CreatorTheme.Muted); _summary.AutowrapMode = TextServer.AutowrapMode.WordSmart;

        var footer = Row(_page, 14);
        Label(footer, "Name", 16);
        _name = new LineEdit { MaxLength = 40, PlaceholderText = "Your character's name", CustomMinimumSize = new Vector2(210, 0) }; footer.AddChild(_name);
        _name.TextChanged += text => { if (!_refreshing) { _session.Draft.Name = text; _identity.Text = string.IsNullOrWhiteSpace(text) ? "Your creature" : text; } };
        Label(footer, "Colour", 16);
        _hue = new HSlider { MinValue = 0, MaxValue = 1, Step = .005, CustomMinimumSize = new Vector2(160, 30) }; footer.AddChild(_hue);
        _hue.ValueChanged += value => { if (!_refreshing) { _session.Draft.Hue = (float)value; _preview.QueueRedraw(); } };
        Button(footer, "Vary pattern", () => { _session.Draft.AppearanceSeed = _random.Next(); _preview.QueueRedraw(); });
        var spacer = new Control { SizeFlagsHorizontal = SizeFlags.ExpandFill }; footer.AddChild(spacer);
        var confirm = Button(footer, "Create character", RequestConfirm);
        confirm.AddThemeColorOverride("font_color", CreatorTheme.Gold);

        _replaceDialog = new ConfirmationDialog { Title = "Replace saved character?", DialogText = "A character is already saved. Create this new character instead? The previous save will be retained as a backup." };
        AddChild(_replaceDialog); _replaceDialog.GetOkButton().Text = "Replace and create";
        _replaceDialog.Confirmed += Confirm;
    }

    private void Refresh()
    {
        _refreshing = true;
        var definition = BiologyCatalog.Categories.First(c => c.Id == _category);
        var biology = _session.Draft.Biology!;
        _categoryTitle.Text = definition.Name;
        _description.Text = definition.Description;
        _hex.Labels = definition.Options; _hex.Point = biology.Traits[_category].Point; _hex.QueueRedraw();
        var percentages = HexBlend.Percentages(_hex.Point);
        for (var i = 0; i < 6; i++) _mixtureButtons[i].Text = $"{definition.Options[i]}  {percentages[i]}%";
        foreach (var pair in _categories) pair.Value.SetPressedNoSignal(pair.Key == _category);
        _name.Text = _session.Draft.Name; _hue.SetValueNoSignal(_session.Draft.Hue);
        _identity.Text = _session.Draft.Name;
        _preview.Character = _session.Draft; _preview.QueueRedraw();
        _summary.Text = $"{biology.Dominant("covering")} · {biology.Dominant("frame")} frame\n{biology.Dominant("forelimbs")} forelimbs · {biology.Dominant("feet")} feet";
        _refreshing = false;
    }

    private void RequestConfirm()
    {
        if (string.IsNullOrWhiteSpace(_session.Draft.Name)) { _status.Text = "Give your character a name first."; _name.GrabFocus(); return; }
        if (_store.Exists) _replaceDialog.PopupCentered(new Vector2I(480, 180)); else Confirm();
    }

    private void Confirm()
    {
        try { _session.Confirm(_store.Save); ShowReady(); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or InvalidDataException or NotSupportedException)
        { _status.Text = "The character could not be saved. Your draft is still here."; }
    }

    private void ContinueSaved()
    {
        try { var loaded = _store.Load(); _session.Continue(loaded.Save); ShowReady(); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or InvalidDataException or NotSupportedException)
        { _status.Text = "The saved character could not be loaded. Your draft is unchanged."; }
    }

    private void ShowReady()
    {
        foreach (var child in _page.GetChildren()) { _page.RemoveChild(child); child.QueueFree(); }
        var character = _session.StartedLineage!.Current;
        Label(_page, "YOUR CHARACTER", 14, CreatorTheme.Gold);
        Label(_page, character.Name, 32);
        Label(_page, "Your character is saved.", 18);
        var panel = Panel(_page); panel.SizeFlagsVertical = SizeFlags.ExpandFill;
        panel.AddChild(new BiologicalCreaturePreview { Character = character, CustomMinimumSize = new Vector2(400, 400), SizeFlagsVertical = SizeFlags.ExpandFill, SizeFlagsHorizontal = SizeFlags.ExpandFill });
        Label(_page, "This prototype currently ends at character creation. Combat is the next stage to build.", 16, CreatorTheme.Muted);
        Button(_page, "Close demo", () => GetTree().Quit());
    }

    private void SmokeTest()
    {
        try
        {
            _hex.Size = new Vector2(360, 320);
            var before = _session.Draft.Biology!.Traits["covering"].Point;
            _hex._GuiInput(new InputEventKey { Keycode = Key.Right, Pressed = true });
            if (_session.Draft.Biology.Traits["covering"].Point == before) throw new Exception("Hex keyboard input did not update the model.");
            _hex._GuiInput(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = true, Position = _hex.Size / 2 });
            if (_session.Draft.Biology.Traits["covering"].Point.Length() > .0001f) throw new Exception("Hex mouse input did not select the centre.");
            _hex._GuiInput(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = false, Position = _hex.Size / 2 });
            _category = "feet"; Refresh(); _category = "covering"; Refresh();
            if (_hex.Point.Length() > .0001f) throw new Exception("Switching categories changed the stored mix.");
            _session.Draft.Name = "Creator check"; Confirm();
            if (_session.IsEditing || _store.Load().Save.Current.Biology is null) throw new Exception("Character confirmation did not persist biology.");
            GD.Print("PASS: opening creator, hex input, biological save and one-time character confirmation."); GetTree().Quit();
        }
        catch (Exception e) { GD.PushError(e.ToString()); GetTree().Quit(1); }
    }

    private async void WritePreview()
    {
        var previewArgs = OS.GetCmdlineUserArgs();
        var sampleIndex = Array.IndexOf(previewArgs, "--preview-sample");
        if (sampleIndex >= 0 && sampleIndex + 1 < previewArgs.Length)
        {
            var feathered = previewArgs[sampleIndex + 1] == "feathers";
            _session.SetMix("covering", HexBlend.Corner(feathered ? 1 : 2) * .85f);
            _session.SetMix("face", HexBlend.Corner(feathered ? 2 : 4) * .9f);
            _session.SetMix("ears", HexBlend.Corner(feathered ? 3 : 4) * .9f);
            _session.SetMix("forelimbs", HexBlend.Corner(feathered ? 1 : 3) * .9f);
            _session.SetMix("feet", HexBlend.Corner(feathered ? 1 : 3) * .9f);
            _session.SetMix("tail", HexBlend.Corner(feathered ? 2 : 3) * .9f);
            _session.Draft.Hue = feathered ? .54f : .35f;
            Refresh();
        }
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
        var args = OS.GetCmdlineUserArgs(); var i = Array.IndexOf(args, "--write-preview");
        var path = i + 1 < args.Length ? args[i + 1] : "res://artifacts/character-creator.png";
        var result = GetViewport().GetTexture().GetImage().SavePng(ProjectSettings.GlobalizePath(path));
        GetTree().Quit(result == Error.Ok ? 0 : 1);
    }

    private async void RenderCheck()
    {
        var renderRandom = new Random(42);
        var before = _session.Draft.Biology!.Copy();
        foreach (var category in BiologyCatalog.Categories)
        {
            for (var i = 0; i < 6; i++)
            {
                _session.SetMix(category.Id, HexBlend.Corner(i)); Refresh();
                await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            }
            _session.SetMix(category.Id, before.Traits[category.Id].Point);
        }
        for (var i = 0; i < 20; i++)
        {
            _session.Randomize(renderRandom); Refresh();
            await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
        }
        GD.Print("PASS: rendered all 54 category endpoints and 20 generated creatures."); GetTree().Quit();
    }

    private static VBoxContainer Column(Node parent, int gap) { var box = new VBoxContainer(); box.AddThemeConstantOverride("separation", gap); parent.AddChild(box); return box; }
    private static HBoxContainer Row(Node parent, int gap) { var box = new HBoxContainer(); box.AddThemeConstantOverride("separation", gap); parent.AddChild(box); return box; }
    private static Label Label(Node parent, string text, int size, Color? color = null) { var label = new Label { Text = text }; label.AddThemeFontSizeOverride("font_size", size); label.AddThemeColorOverride("font_color", color ?? CreatorTheme.Text); parent.AddChild(label); return label; }
    private static Button Button(Node parent, string text, Action action) { var button = new Button { Text = text }; button.Pressed += action; parent.AddChild(button); return button; }
    private static PanelContainer Panel(Node parent) { var panel = new PanelContainer(); parent.AddChild(panel); return panel; }
}
