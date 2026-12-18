# GitHub setup

Reference: `clroscott/BudgetApp` and its Budget App project (#3). Target: `clroscott/Animal-RPG` and Animal RPG project (#5).

## Repository

Existing merge settings already match BudgetApp: merge commits, squash and rebase are allowed; auto-merge, automatic branch deletion and the update-branch button are disabled. Issues and Projects are enabled; wiki and discussions are disabled. Actions allow all actions with default read-only token permissions and no workflow approval of pull requests.

Animal RPG is **public**, as explicitly authorized by the user. The associated project remains private, matching the Budget App project.

Dependabot vulnerability alerts and automated security fixes are enabled. Weekly dependency-update configuration covers NuGet and GitHub Actions. A PR Build workflow builds the actual C# solution, checks inheritance and runs the Godot scene headlessly using the portable .NET editor. The Dependency Review workflow matches BudgetApp and rejects new high/critical vulnerable dependencies.

The active Main Ruleset (ID 29874663) matches BudgetApp: default-branch deletion and force-pushes are blocked, pull requests are required, zero mandatory approvals, no bypass actors. Its definition is in `.github/main-ruleset.json`. Making the repository public resolved the previous plan restriction.

Secret scanning and secret-scanning push protection are enabled, matching BudgetApp. Non-provider-pattern scanning and validity checks remain disabled to match the reference. No plan upgrade or paid security product was enabled. `tools/Match-RepositorySettings.ps1` applies these repository settings; its `-MakePublic` switch is deliberately explicit.

## Project

The project remains private and is linked to `clroscott/Animal-RPG`.

- Status: Mikaela Feedback, Future Ideas, Planned, Backlog, Ready, In progress, Blocked, Testing/Review, Done. Names, order, colours and descriptions match BudgetApp; existing work and status IDs are preserved where possible.
- Fields: Priority (P0/P1/P2), Size (XS/S/M/L/XL), Estimate, Iteration, Start date, Target date, plus the standard built-ins.
- Views in reference order: Backlog, Board, Current iteration (`iteration:@current`), Roadmap, My items (`assignee:@me`). Visible fields are mapped from BudgetApp by name to the game's own field IDs on supported layouts.
- Remaining browser-only adjustments: Backlog grouping by Status, Current iteration grouping by Priority, and Roadmap field/timeline controls. GitHub's API does not expose these edits. The in-app browser needs GitHub sign-in; the native Chrome window failed activation even after recovering its binding. These controls must be completed in a signed-in browser before claiming an exact visual match.
- The two-week iteration field has no scheduled iterations, matching the source's lack of upcoming iterations. No sprint commitments or delivery dates were invented.
- The six existing enabled workflows match BudgetApp by name: auto-add sub-issues, auto-close issue, item added, item closed, pull request linked, pull request merged. Existing Todo was renamed to Backlog while preserving its option ID so item-added automation can keep its target. Workflow-specific behavior beyond the exposed configuration has not been changed.

`tools/Configure-GitHub.ps1` configures the board fields/views and repository link. It does not change privacy or remove items. `tools/Seed-ProjectBoard.ps1` adds missing starter draft items from `docs/starter-backlog.json` and never resets existing work statuses. Both require an authenticated GitHub CLI with project/repository access.

The development review expands the nine starter drafts into a source-controlled, dependency-aware backlog. `docs/development-plan.md` describes the sequence; `docs/development-backlog.json` contains task evidence and acceptance criteria. `tools/Sync-DevelopmentBoard.ps1` validates it offline and synchronizes planning drafts with stable markers. Existing board field values are preserved unless `-Reprioritize` is explicitly supplied. No dates or iterations are assigned automatically. Drafts can be converted to repository issues as implementation work is picked up.
