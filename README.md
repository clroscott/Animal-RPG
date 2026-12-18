# Animal RPG — Lineage Lab

The first runnable experiment for an original 2D tactical roguelite about an evolving mutant lineage. Built with **Godot 4.8 .NET and C#**, targeting Windows first.

## Run

The portable .NET editor is available locally under `.tools/godot` (ignored by Git). From this folder:

```powershell
./scripts/run.ps1
```

To work in the Godot editor:

```powershell
./scripts/run.ps1 -Mode Editor
```

Alternatively, import `project.godot` into the **.NET edition** of Godot, build the C# project, then press F6/F5 to run. The project requires the .NET 10 SDK. On a new machine, download the editor from https://godotengine.org/download/windows/ and extract it under `.tools/godot`, or pass `-GodotPath 'C:/path/to/Godot_console.exe'` to the script.

## Try this

1. Randomize a founder or adjust all nine ancestry influences. These are independent values, not percentages or nation membership.
2. Switch between sliders and a two-dimensional blend field. The field blends two chosen influences horizontally and body build vertically; other ancestry influences remain unchanged.
3. Adjust physical traits independently of ancestry. A canine-heavy mutant can be flight-adapted or aquatic. The broad controls produce the whole appearance.
4. Vary the founder's appearance to explore feathered, membrane or mixed wing-arms. There are two forelimbs, with gripping functionality; wings are not an additional pair of limbs.
5. Preview three children and choose one. Children inherit biological characteristics with variation and some reduced learned proficiency. You can make limited changes to an heir's broad traits and colour.
6. Continue through more generations. Save and load the chosen lineage locally.

The numbers, flight/water descriptor thresholds, child count and customization allowance are **prototype values**, not approved game balance. Rerolling children is an experimentation tool. This lab does not establish reproduction timing, the death fallback, partner bonuses or a voluntary retirement feature. No training mechanic is implemented. The proficiency values exercise inheritance only; there is no combat or skill progression yet.

The procedural creature is original placeholder concept art. It is not the selected production art style. The character model is independent of the renderer so sprites, commissioned art or another animation approach can replace it.

## Checks

```powershell
./scripts/run.ps1 -Mode Check
```

Runs deterministic character/inheritance checks and a Godot scene smoke test, including live slider updates, selecting an heir and enforcing customization limits.

To check the rules without Godot:

```powershell
dotnet run --project Checks/AnimalRPG.Checks.csproj
```

## Layout

- `Core/`: engine-independent character model, provisional inheritance rules and versioned save data.
- `Scripts/`: Godot interface, keyboard/mouse blend field and replaceable creature preview.
- `Scenes/`: startup scene.
- `Checks/`: repeatable checks with no testing-package dependencies.
- `docs/`: original supplied design document and decisions from this conversation.

Saves use Godot's `user://lineage-lab.json`, normally `%APPDATA%/Godot/app_userdata/Animal RPG — Lineage Lab/lineage-lab.json` on Windows. Choosing an heir retains a copy of the parent, and saves preserve the original adjustment baseline.

The full game still needs tactical hex combat, generated recruitment, travel, events, relationships and the campaign. This first build focuses on the character creator and succession.

## Repository and planning

[GitHub repository](https://github.com/clroscott/Animal-RPG) · [Animal RPG board](https://github.com/users/clroscott/projects/5)

The GitHub setup follows BudgetApp, with Godot-specific PR checks, dependency review and a prioritized development backlog. The repository is public; its project remains private like BudgetApp's project. See the [development plan](docs/development-plan.md), [code review](docs/code-review-2026-12-18.md) and [setup details](docs/github-setup.md). Build output, downloaded engines, caches and local artifacts are excluded from Git.

Saves are validated before replacement, with the previous valid copy retained as `.bak`. Loading can recover that backup if the main copy is missing or corrupt. Unsupported future formats are not silently downgraded or overwritten.
