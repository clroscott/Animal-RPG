using AnimalRPG.Core;
using Godot;

namespace AnimalRPG;

public partial class LineageLab : Control
{
    private readonly LineageRules _rules = new();
    private readonly Random _random = new();
    private LineageSave _save = new();
    private LineageFileStore _fileStore = null!;
    private Character[] _candidates = [];
    private readonly List<(HSlider Slider, Label Value, int Index, bool Physical)> _sliders = [];
    private readonly List<Button> _candidateButtons = [];
    private CreaturePreview _preview = null!;
    private Label _identity = null!, _ancestry = null!, _capabilities = null!, _history = null!, _status = null!, _skills = null!, _phase = null!;
    private LineEdit _name = null!;
    private HSlider _hue = null!;
    private Button _randomize = null!, _appearance = null!;
    private BlendPad _pad = null!;
    private OptionButton _leftFamily = null!, _rightFamily = null!;
    private OptionButton _controlStyle = null!;
    private VBoxContainer _ancestrySliders = null!, _map = null!;
    private bool _refreshing;
    private const string SavePath = "user://lineage-lab.json";
    private static readonly Color TextColor = new("e1e7dc"), Muted = new("a1b3ad"), Accent = new("c1d69b");

    public override void _Ready()
    {
        Theme = MakeTheme();
        _fileStore = new LineageFileStore(ProjectSettings.GlobalizePath(SavePath), _rules);
        _save.Current = _rules.Founder(_random);
        Build();
        Refresh();
        if (OS.GetCmdlineUserArgs().Contains("--smoke-test")) CallDeferred(MethodName.SmokeTest);
        if (OS.GetCmdlineUserArgs().Contains("--write-preview")) CallDeferred(MethodName.WritePreview);
    }

    private void Build()
    {
        var margin = new MarginContainer(); AddChild(margin);
        margin.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        foreach (var side in new[] { "left", "right", "top", "bottom" }) margin.AddThemeConstantOverride("margin_" + side, 28);
        var page = Column(margin, 16);
        var header = Row(page, 20);
        var heading = Column(header, 3); heading.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        Label(heading, "ANIMAL RPG  /  FIRST EXPERIMENT", 13, Accent);
        Label(heading, "A creature. A lineage. A different next life.", 27);
        var save = Button(header, "Save lineage", Save);
        save.TooltipText = "Save the current character, their adjustment limits and ancestry history locally.";
        Button(header, "Load lineage", Load);
        _status = Label(page, "Character and inheritance lab · placeholder art · provisional values", 14, Muted);
        _status.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        var content = Row(page, 20); content.SizeFlagsVertical = SizeFlags.ExpandFill;

        var leftPanel = Panel(content); leftPanel.CustomMinimumSize = new Vector2(350, 0);
        var scroll = new ScrollContainer { HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled, SizeFlagsVertical = SizeFlags.ExpandFill };
        leftPanel.AddChild(scroll);
        var left = Column(scroll, 12); left.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        _phase = Label(left, "CREATE YOUR FOUNDER", 14, Accent);
        _name = new LineEdit { PlaceholderText = "Character name", MaxLength = 40 };
        left.AddChild(_name);
        _name.TextChanged += text => { if (!_refreshing) { _save.Current.Name = text; UpdateSummary(); } };
        var generationActions = Row(left, 8);
        _randomize = Button(generationActions, "Random founder", () =>
        {
            _save.Current = _rules.Founder(_random); _save.CustomizationBaseline = null;
            _candidates = []; Refresh(); SetStatus("New random founder. All broad traits are editable.");
        });
        _appearance = Button(generationActions, "Vary appearance", () =>
        {
            _save.Current.AppearanceSeed = _random.Next(); Refresh();
        });
        _appearance.TooltipText = "Vary markings and wing construction without changing abilities or ancestry.";
        Label(left, "ANCESTRY INFLUENCES", 14, Accent);
        _controlStyle = new OptionButton(); _controlStyle.AddItem("Individual sliders"); _controlStyle.AddItem("Two-dimensional blend"); left.AddChild(_controlStyle);
        _controlStyle.ItemSelected += index => { _ancestrySliders.Visible = index == 0; _map.Visible = index == 1; };
        _ancestrySliders = Column(left, 7);
        foreach (var family in Enum.GetValues<Family>()) AddTraitSlider(_ancestrySliders, family.ToString(), (int)family, false);

        _map = Column(left, 7); _map.Visible = false;
        var familyRow = Row(_map, 8);
        _leftFamily = FamilyPicker(familyRow, Family.Canine); _rightFamily = FamilyPicker(familyRow, Family.Avian);
        _leftFamily.ItemSelected += _ => SyncPad(); _rightFamily.ItemSelected += _ => SyncPad();
        Label(_map, "Top: lighter build · Bottom: heavier build", 13, Muted);
        _pad = new BlendPad(); _map.AddChild(_pad);
        _pad.Changed += (x, y) =>
        {
            var a = _leftFamily.Selected; var b = _rightFamily.Selected;
            if (a == b) { SetStatus("Choose two different ancestry influences for blending."); return; }
            _save.Current.Affinities[a] = Adjust((1 - x) * 100, a, false);
            _save.Current.Affinities[b] = Adjust(x * 100, b, false);
            _save.Current.Features[(int)Feature.Build] = Adjust(y * 100, (int)Feature.Build, true);
            _candidates = []; Refresh();
        };
        Label(_map, "Other ancestry influences stay as they are.", 13, Muted);
        left.AddChild(new HSeparator());
        Label(left, "PHYSICAL TRAITS", 14, Accent);
        foreach (var feature in Enum.GetValues<Feature>())
            AddTraitSlider(left, feature == Feature.Water ? "Water adaptation" : feature == Feature.Flight ? "Flight adaptation" : feature.ToString(), (int)feature, true);
        left.AddChild(new HSeparator());
        var hueHeader = Row(left, 8); Label(hueHeader, "Colour", 15);
        _hue = new HSlider { MinValue = 0, MaxValue = 1, Step = .005, CustomMinimumSize = new Vector2(150, 25), SizeFlagsHorizontal = SizeFlags.ExpandFill };
        hueHeader.AddChild(_hue);
        _hue.ValueChanged += value =>
        {
            if (_refreshing) return;
            _save.Current.Hue = (float)value; _candidates = []; Refresh();
        };

        var middle = Column(content, 12); middle.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        _identity = Label(middle, "", 24);
        _identity.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        _ancestry = Label(middle, "", 15, Muted); _ancestry.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        var previewPanel = Panel(middle); previewPanel.SizeFlagsVertical = SizeFlags.ExpandFill;
        _preview = new CreaturePreview { CustomMinimumSize = new Vector2(300, 360), SizeFlagsHorizontal = SizeFlags.ExpandFill, SizeFlagsVertical = SizeFlags.ExpandFill };
        previewPanel.AddChild(_preview);
        _capabilities = Label(middle, "", 16); _capabilities.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        Label(middle, "Procedural concept silhouette · replaceable art", 13, Muted);

        var rightPanel = Panel(content); rightPanel.CustomMinimumSize = new Vector2(310, 0);
        var rightScroll = new ScrollContainer { HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled, SizeFlagsVertical = SizeFlags.ExpandFill };
        rightPanel.AddChild(rightScroll);
        var right = Column(rightScroll, 14); right.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        Label(right, "THE NEXT GENERATION", 16, Accent);
        var explanation = Label(right, "Preview possible children, then choose an heir to explore. This lab simulates succession; the campaign's death rules are still open.", 15, Muted);
        explanation.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        Button(right, "Preview three children", () =>
        {
            if (string.IsNullOrWhiteSpace(_save.Current.Name)) { SetStatus("Give this character a name first."); return; }
            _candidates = Enumerable.Range(0, 3).Select(_ => _rules.Child(_save.Current, _random)).ToArray();
            Refresh(); SetStatus("Three possible children. Choosing one advances only this prototype lineage.");
        });
        for (var i = 0; i < 3; i++)
        {
            var index = i;
            var button = Button(right, "", () => ChooseHeir(index));
            button.Alignment = HorizontalAlignment.Left;
            button.CustomMinimumSize = new Vector2(0, 88);
            _candidateButtons.Add(button);
        }
        right.AddChild(new HSeparator());
        Label(right, "LEARNED PROFICIENCIES", 14, Accent);
        _skills = Label(right, "", 15); _skills.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        var skillNote = Label(right, "Heirs retain some proficiency at a lower strength. No training mechanic is introduced here.", 13, Muted);
        skillNote.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        right.AddChild(new HSeparator());
        Label(right, "LINEAGE", 14, Accent);
        _history = Label(right, "", 14, Muted); _history.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        _history.AutowrapMode = TextServer.AutowrapMode.WordSmart;
    }

    private void AddTraitSlider(Node parent, string title, int index, bool physical)
    {
        var group = Column(parent, 1);
        var header = Row(group, 8);
        var label = Label(header, title, 15); label.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        var value = Label(header, "", 14, Muted);
        var slider = new HSlider { MinValue = 0, MaxValue = 100, Step = 1, CustomMinimumSize = new Vector2(0, 23), SizeFlagsHorizontal = SizeFlags.ExpandFill };
        slider.TooltipText = title;
        group.AddChild(slider);
        _sliders.Add((slider, value, index, physical));
        slider.ValueChanged += requested =>
        {
            if (_refreshing) return;
            var v = Adjust((float)requested, index, physical);
            if (physical) _save.Current.Features[index] = v; else _save.Current.Affinities[index] = v;
            _candidates = []; Refresh();
        };
    }

    private float Adjust(float requested, int index, bool physical)
    {
        if (_save.CustomizationBaseline is not { } baseline) return Math.Clamp(requested, 0, 100);
        return _rules.Adjust(requested, physical ? baseline.Features[index] : baseline.Affinities[index]);
    }

    private void ChooseHeir(int index)
    {
        if (index < 0 || index >= _candidates.Length) return;
        if (string.IsNullOrWhiteSpace(_save.Current.Name)) { SetStatus("Give this character a name before choosing an heir."); return; }
        if (_save.Ancestors.Count >= LineageSave.MaxAncestors) { SetStatus("This lineage has reached the prototype save limit."); return; }
        _save.Ancestors.Add(_save.Current.Copy());
        _save.Current = _candidates[index].Copy();
        _save.CustomizationBaseline = _save.Current.Copy();
        _candidates = []; Refresh();
        SetStatus("Heir selected. Broad traits can shift up to 8 points from their inherited values; colours can shift slightly. Experimental limits.");
    }

    private void Refresh()
    {
        _refreshing = true;
        _name.Text = _save.Current.Name;
        var baseline = _save.CustomizationBaseline;
        foreach (var item in _sliders)
        {
            var v = item.Physical ? _save.Current.Features[item.Index] : _save.Current.Affinities[item.Index];
            var b = baseline is null ? 0 : item.Physical ? baseline.Features[item.Index] : baseline.Affinities[item.Index];
            item.Slider.MinValue = baseline is null ? 0 : Math.Max(0, b - _rules.HeirAdjustment);
            item.Slider.MaxValue = baseline is null ? 100 : Math.Min(100, b + _rules.HeirAdjustment);
            item.Slider.SetValueNoSignal(v);
            item.Value.Text = baseline is null ? $"{v:0}" : $"{v:0}  ({v - b:+0;-0;0})";
        }
        _hue.MinValue = baseline is null ? 0 : Math.Max(0, baseline.Hue - _rules.HueAdjustment);
        _hue.MaxValue = baseline is null ? 1 : Math.Min(1, baseline.Hue + _rules.HueAdjustment);
        _hue.SetValueNoSignal(_save.Current.Hue);
        _randomize.Disabled = baseline is not null;
        _appearance.Disabled = baseline is not null;
        _phase.Text = baseline is null ? "CREATE YOUR FOUNDER" : "REFINE YOUR HEIR · LIMITED CHANGES";
        for (var i = 0; i < _candidateButtons.Count; i++)
        {
            var button = _candidateButtons[i]; button.Visible = i < _candidates.Length;
            if (i < _candidates.Length)
            {
                var child = _candidates[i];
                button.Text = $"{child.Name} · generation {child.Generation}\n{child.StrongestFamily} influence\nFlight {child.Get(Feature.Flight):0} · water {child.Get(Feature.Water):0}";
                button.TooltipText = "Select this child. Their generated values become the fixed baseline for limited customization.";
            }
        }
        SyncPad(); UpdateSummary();
        _refreshing = false;
    }

    private void SyncPad()
    {
        var a = _save.Current.Affinities[_leftFamily.Selected];
        var b = _save.Current.Affinities[_rightFamily.Selected];
        _pad.Selection = new Vector2(a + b == 0 ? .5f : b / (a + b), _save.Current.Get(Feature.Build) / 100);
        _pad.QueueRedraw();
    }

    private void UpdateSummary()
    {
        var c = _save.Current;
        _identity.Text = $"{(string.IsNullOrWhiteSpace(c.Name) ? "Unnamed" : c.Name)}  /  Generation {c.Generation}";
        var influences = Enum.GetValues<Family>().OrderByDescending(c.Get).Take(3);
        _ancestry.Text = string.Join(" · ", influences.Select(f => $"{f} {c.Get(f):0}")) + "\nIndependent influences, not ancestry percentages";
        _preview.Character = c; _preview.QueueRedraw();
        var flight = c.Get(Feature.Flight);
        var water = c.Get(Feature.Water);
        var wings = (c.AppearanceSeed % 3) switch { 0 => "feathered", 1 => "membrane", _ => "mixed" };
        _capabilities.Text = $"{(flight < 30 ? "Grounded" : flight < 65 ? "Gliding" : "Flight-adapted")} · {wings} wing-arms\n" +
            $"{(water < 30 ? "Land-adapted" : water < 65 ? "Semi-aquatic" : "Aquatic-adapted")} · {(c.Get(Feature.Build) < 40 ? "Light" : c.Get(Feature.Build) < 70 ? "Medium" : "Heavy")} build";
        _skills.Text = string.Join("\n", c.Skills.Select(s => $"{s.Key}   {s.Value:0.#}"));
        _history.Text = string.Join("\n", _save.Ancestors.Select(a => $"{a.Generation}. {a.Name} · {a.StrongestFamily}")) +
            (_save.Ancestors.Count > 0 ? "\n" : "") + $"{c.Generation}. {c.Name} · current";
    }

    private void Save()
    {
        if (string.IsNullOrWhiteSpace(_save.Current.Name)) { SetStatus("Give this character a name first."); return; }
        try { _fileStore.Save(_save); SetStatus("Lineage saved."); }
        catch (NotSupportedException) { SetStatus("The existing save needs a compatible version of the game."); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or InvalidDataException)
        { SetStatus("Could not save this lineage."); }
    }

    private void Load()
    {
        if (!_fileStore.Exists) { SetStatus("No saved lineage yet. Create a founder and save first."); return; }
        try
        {
            var loaded = _fileStore.Load();
            _save = loaded.Save; _candidates = []; Refresh();
            SetStatus(loaded.RecoveredFromBackup ? "Recovered your previous lineage from its backup." : "Loaded your saved lineage.");
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or InvalidDataException or NotSupportedException)
        { SetStatus("Could not read this lineage save. Your current character is unchanged."); }
    }

    private void SetStatus(string text) => _status.Text = text;

    private static OptionButton FamilyPicker(Node parent, Family selected)
    {
        var picker = new OptionButton { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        foreach (var f in Enum.GetValues<Family>()) picker.AddItem(f.ToString());
        picker.Selected = (int)selected; parent.AddChild(picker); return picker;
    }

    private static VBoxContainer Column(Node parent, int gap)
    {
        var box = new VBoxContainer(); box.AddThemeConstantOverride("separation", gap); parent.AddChild(box); return box;
    }
    private static HBoxContainer Row(Node parent, int gap)
    {
        var box = new HBoxContainer(); box.AddThemeConstantOverride("separation", gap); parent.AddChild(box); return box;
    }
    private static Label Label(Node parent, string text, int size, Color? color = null)
    {
        var label = new Label { Text = text }; label.AddThemeFontSizeOverride("font_size", size);
        label.AddThemeColorOverride("font_color", color ?? TextColor); parent.AddChild(label); return label;
    }
    private static Button Button(Node parent, string text, Action action)
    {
        var button = new Button { Text = text }; button.Pressed += action; parent.AddChild(button); return button;
    }
    private static PanelContainer Panel(Node parent)
    {
        var panel = new PanelContainer { SizeFlagsVertical = SizeFlags.ExpandFill };
        parent.AddChild(panel); return panel;
    }

    private static Theme MakeTheme()
    {
        var theme = new Theme { DefaultFontSize = 16 };
        static StyleBoxFlat Box(string color, int inset = 12) => new()
        {
            BgColor = new Color(color), CornerRadiusTopLeft = 9, CornerRadiusTopRight = 9,
            CornerRadiusBottomLeft = 9, CornerRadiusBottomRight = 9,
            ContentMarginLeft = inset, ContentMarginRight = inset, ContentMarginTop = inset, ContentMarginBottom = inset
        };
        theme.SetStylebox("panel", "PanelContainer", Box("122227", 18));
        foreach (var type in new[] { "Button", "OptionButton" })
        {
            theme.SetStylebox("normal", type, Box("253b3d"));
            theme.SetStylebox("hover", type, Box("36534e"));
            theme.SetStylebox("pressed", type, Box("48644e"));
            theme.SetStylebox("disabled", type, Box("1c2b2e"));
            theme.SetColor("font_color", type, TextColor);
            theme.SetColor("font_disabled_color", type, new Color("71817c"));
            var focus = Box("00000000"); focus.SetBorderWidthAll(2); focus.BorderColor = Accent;
            theme.SetStylebox("focus", type, focus);
        }
        theme.SetStylebox("normal", "LineEdit", Box("203337"));
        theme.SetColor("font_color", "LineEdit", TextColor);
        theme.SetColor("font_color", "Label", TextColor);
        theme.SetStylebox("slider", "HSlider", Box("304548", 3));
        theme.SetStylebox("grabber_area", "HSlider", Box("a8c58b", 3));
        theme.SetStylebox("grabber_area_highlight", "HSlider", Box("ccdea9", 3));
        return theme;
    }

    // Exercises real Godot controls and signals without driving a desktop UI.
    private void SmokeTest()
    {
        try
        {
            var slider = _sliders.First(x => x.Physical && x.Index == (int)Feature.Flight).Slider;
            slider.Value = 97;
            if (_save.Current.Get(Feature.Flight) != 97) throw new Exception("Slider did not update the model.");
            _pad.Size = new Vector2(300, 200);
            _pad._GuiInput(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = true, Position = new Vector2(288, 188) });
            _pad._GuiInput(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = false });
            if (_save.Current.Get(Family.Avian) != 100 || _save.Current.Get(Family.Canine) != 0 || _save.Current.Get(Feature.Build) != 100)
                throw new Exception("Two-dimensional blend did not update ancestry and build.");
            var parent = _save.Current.Copy();
            _candidates = [_rules.Child(parent, new Random(42))];
            _save.Current.Name = " ";
            ChooseHeir(0);
            if (_save.Current.Id != parent.Id || _save.Ancestors.Count != 0)
                throw new Exception("An unnamed parent entered the lineage history.");
            _save.Current.Name = parent.Name;
            ChooseHeir(0);
            var baseline = _save.CustomizationBaseline!.Get(Feature.Flight);
            slider.Value = 0;
            if (Math.Abs(_save.Current.Get(Feature.Flight) - baseline) > _rules.HeirAdjustment + .01f)
                throw new Exception("UI exceeded heir customization limit.");
            _save = LineageSave.FromJson(_save.ToJson()); Refresh();
            // Use a separate test file; never overwrite the player's actual save.
            DirAccess.MakeDirRecursiveAbsolute(ProjectSettings.GlobalizePath("res://artifacts"));
            var store = new LineageFileStore(ProjectSettings.GlobalizePath("res://artifacts/smoke-save.json"), _rules);
            store.Save(_save);
            if (store.Load().Save.Current.Id != _save.Current.Id) throw new Exception("Local save round trip failed.");
            GD.Print("PASS: Godot scene, live slider signals, heir selection, limited customization and local save round trip.");
            GetTree().Quit();
        }
        catch (Exception e) { GD.PushError(e.ToString()); GetTree().Quit(1); }
    }

    private async void WritePreview()
    {
        if (OS.GetCmdlineUserArgs().Contains("--preview-heirs"))
        {
            _candidates = Enumerable.Range(0, 3).Select(_ => _rules.Child(_save.Current, _random)).ToArray();
            Refresh();
            _controlStyle.Select(1);
            _ancestrySliders.Visible = false; _map.Visible = true;
        }
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
        var args = OS.GetCmdlineUserArgs();
        var index = Array.IndexOf(args, "--write-preview");
        var path = index + 1 < args.Length ? args[index + 1] : "res://artifacts/lineage-lab.png";
        var image = GetViewport().GetTexture().GetImage();
        var result = image.SavePng(ProjectSettings.GlobalizePath(path));
        GD.Print("Preview: " + result);
        GetTree().Quit(result == Error.Ok ? 0 : 1);
    }
}
