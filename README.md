# Animal RPG — Lineage Lab

The first runnable experiment for an original 2D tactical roguelite about an evolving mutant lineage. Built with **Godot 4.8 .NET and C#**, targeting Windows first.

## Run

### Visual Studio

1. Open `AnimalRPG.sln` in Visual Studio 2026 (with .NET desktop development support).
2. Right-click the **AnimalRPG** project and choose **Set as Startup Project**.
3. Select **Animal RPG Demo** beside the green Run button and press **F5**, or **Ctrl+F5** to run without debugging.

The checked-in launch profile builds the C# project and starts the portable Godot executable in the project folder. The game appears in its own window. Select **Godot Editor** instead to open the scene editor. Neither profile uses the PowerShell launcher.

The profiles use the Godot 4.8 .NET editor already extracted under `.tools/godot` (ignored by Git). On another machine, extract the matching editor there or update `Properties/launchSettings.json` to its location. The project requires the .NET 10 SDK.

### Godot editor or command line

Alternatively, import `project.godot` into the **.NET edition** of Godot, build the C# project, then press F5 to run.

The optional PowerShell helper, when scripts are permitted, runs from this folder:

```powershell
./scripts/run.ps1
```

To work in the Godot editor:

```powershell
./scripts/run.ps1 -Mode Editor
```

If Windows blocks `.ps1` files, use the Visual Studio profiles above or run these native commands in PowerShell:

```powershell
dotnet build AnimalRPG.csproj
& ".\.tools\godot\Godot_v4.8-stable_mono_win64\Godot_v4.8-stable_mono_win64.exe" --path .
```

On a new machine, download the .NET editor from https://godotengine.org/download/windows/. The optional helper also accepts `-GodotPath 'C:/path/to/Godot_console.exe'`.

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
