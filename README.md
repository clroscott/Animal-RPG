# Animal RPG

The first runnable experiment for an original 2D tactical roguelite about an evolving mutant lineage. Built with **Godot 4.8 .NET and C#**, targeting Windows first.

## Run

### Visual Studio

1. Open `AnimalRPG.sln` in Visual Studio 2026 (with .NET desktop development support).
2. Right-click the **AnimalRPG** project and choose **Set as Startup Project**.
3. Select **Animal RPG Demo** beside the green Run button and press **F5**, or **Ctrl+F5** to run without debugging.

The checked-in launch profile builds the C# project and starts the portable Godot executable in the project folder. The game appears in its own window. Select **Godot Editor** to open the scene editor, or **Lineage Lab (development)** to experiment with inheritance separately. These profiles do not use the PowerShell launcher.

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

1. Choose a biological feature category: covering, frame, face, ears, forelimbs, feet, tail, senses or natural features.
2. Drag the point inside its hex to mix six traits. Covering mixes fur, feathers, scales, smooth skin, quills and shell. The readout totals 100%; the percentages describe biological influence, not literal surface area.
3. Use arrow keys to adjust the focused hex, Home for an even mix, or the buttons for pure traits. Switching categories preserves each mix.
4. Watch the creature change. Broad anatomy and covering rules determine placement across the whole character; there is no individual limb editor. Wing-arms retain a grip for weapons.
5. Randomize a creature, vary its pattern, choose a colour and name, then create it once. The saved-character recap is currently the end of the demo; combat is still to build.
6. Reopen the demo and choose **Continue saved character** to inspect the saved creature.

The separate development lab retains the older ancestry controls, child previews and limited heir edits. Biological mixtures are inherited in the core model. Mutation amounts, child count, skill retention and customization allowances are **prototype values**, not approved balance. Reproduction timing, the death fallback, partner bonuses and retirement remain open. No training mechanic, combat or skill progression is implemented.

The procedural creature is original placeholder concept art. It is not the selected production art style. The character model is independent of the renderer so sprites, commissioned art or another animation approach can replace it.

## Checks

```powershell
./scripts/run.ps1 -Mode Check
```

Runs hex-mixture geometry, character lifecycle, inheritance and save checks, plus Godot smoke tests for the opening creator and the separate development lab. This includes mouse/keyboard input, category persistence, saved biology and limited heir edits.

To check the rules without Godot:

```powershell
dotnet run --project Checks/AnimalRPG.Checks.csproj
```

## Layout

- `Core/`: engine-independent character model, provisional inheritance rules and versioned save data.
- `Scripts/`: Godot creator, keyboard/mouse hex controls, development lab and replaceable creature previews.
- `Scenes/`: opening creator and separate development lab.
- `Checks/`: repeatable checks with no testing-package dependencies.
- `docs/`: original supplied design document and decisions from this conversation.

The creator saves to `user://character.json`; the development lab uses `user://lineage-lab.json`. On Windows these normally live under `%APPDATA%/Godot/app_userdata/Animal RPG — Lineage Lab/`. The app-data directory name is retained for existing saves. Format v2 stores biological mixtures and still reads complete v1 saves. See [creator implementation notes](docs/character-creator.md).

The full game still needs tactical hex combat, generated recruitment, travel, events, relationships and the campaign. This first build focuses on the character creator and succession.

## Repository and planning

[GitHub repository](https://github.com/clroscott/Animal-RPG) · [Animal RPG board](https://github.com/users/clroscott/projects/5)

The GitHub setup follows BudgetApp, with Godot-specific PR checks, dependency review and a prioritized development backlog. The repository is public; its project remains private like BudgetApp's project. See the [development plan](docs/development-plan.md), [code review](docs/code-review-2026-12-18.md) and [setup details](docs/github-setup.md). Build output, downloaded engines, caches and local artifacts are excluded from Git.

Saves are validated before replacement, with the previous valid copy retained as `.bak`. Loading can recover that backup if the main copy is missing or corrupt. Unsupported future formats are not silently downgraded or overwritten.
