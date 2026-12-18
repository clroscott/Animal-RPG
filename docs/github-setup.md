# GitHub setup

Reference: `clroscott/BudgetApp` and its Budget App project (#3). Target: `clroscott/Animal-RPG` and Animal RPG project (#5).

## Repository

Existing merge settings already match BudgetApp: merge commits, squash and rebase are allowed; auto-merge, automatic branch deletion and the update-branch button are disabled. Issues and Projects are enabled; wiki and discussions are disabled. Actions allow all actions with default read-only token permissions and no workflow approval of pull requests.

Animal RPG remains **private**. BudgetApp is public; matching a workflow is not permission to publish the game repository.

Dependabot vulnerability alerts and automated security fixes are enabled. Weekly dependency-update configuration covers NuGet and GitHub Actions. A PR Build workflow builds the actual C# solution, checks inheritance and runs the Godot scene headlessly using the portable .NET editor.

BudgetApp's Main Ruleset prevents deletion/force-pushes and requires pull requests, with zero mandatory approvals and no bypass actors. GitHub returned HTTP 403 for Animal RPG rulesets: **“Upgrade to GitHub Pro or make this repository public to enable this feature.”** The matching definition is preserved in `.github/main-ruleset.json`, but is **not enforced**. Use feature branches and pull requests in the meantime.

BudgetApp also exposes secret scanning/push protection. Animal RPG's private-repository API does not expose those settings under the current plan. They are not claimed as enabled. The paid/public-repository dependency-review workflow was not copied blindly into this private repository. No plan upgrade, paid security product or visibility change was made.

## Project

The project remains private and is linked to `clroscott/Animal-RPG`.

- Status: Feedback, Future Ideas, Planned, Backlog, Ready, In progress, Blocked, Testing/Review, Done. BudgetApp's person-specific feedback label is generalized for the game.
- Fields: Priority (P0/P1/P2), Size (XS/S/M/L/XL), Estimate, Iteration, Start date, Target date, plus the standard built-ins.
- Views: Board, Backlog, Current iteration (`iteration:@current`), Roadmap, My items (`assignee:@me`). Visible fields are mapped from BudgetApp by name to the game's own field IDs on supported layouts; GitHub does not support updating visible fields on Roadmap views. BudgetApp-specific custom grouping is not copied by the API, which exposes layout, filters and visible-field configuration for updates.
- The two-week iteration field has no scheduled iterations, matching the source's lack of upcoming iterations. No sprint commitments or delivery dates were invented.
- The six existing enabled workflows match BudgetApp by name: auto-add sub-issues, auto-close issue, item added, item closed, pull request linked, pull request merged. Existing Todo was renamed to Backlog while preserving its option ID so item-added automation can keep its target. Workflow-specific behavior beyond the exposed configuration has not been changed.

`tools/Configure-GitHub.ps1` configures the board fields/views and repository link. It does not change privacy or remove items. `tools/Seed-ProjectBoard.ps1` adds missing starter draft items from `docs/starter-backlog.json` and never resets existing work statuses. Both require an authenticated GitHub CLI with project/repository access.

The small starter backlog distinguishes the implemented prototype awaiting feedback, next combat work and longer-term ideas. It is not a claim that the full design has been specified or scheduled. Drafts can be converted to repository issues as implementation work is picked up.
