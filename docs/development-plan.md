# Development plan — 18 December 2026

Build a small, enjoyable mutant-lineage journey before expanding the world. The first useful product gate is a downloadable build in which someone can create a mutant, travel, recruit, fight, develop, die and continue as an heir. One settlement, a short route and a small encounter set are enough to test that idea.

This is an implementation proposal based on the supplied design v0.14, the subsequent conversation, a source scan at `3748d1d`, and the existing ten-item project. It does not finalize the open combat formulas, art style, inheritance balance, campaign plot or reproduction mechanics.

## What exists

The opening Godot C# scene now has nine biological feature hexes, a replaceable procedural preview, random generation and one-time founder confirmation with local persistence. The separate development lab retains the earlier ancestry controls, child previews, limited heir edits and partial skill inheritance. Core character rules and the founder session are independent of Godot. Build, rule checks, dependency review and both scene smoke checks run on PRs. See [creator notes](character-creator.md) for the current model and its limitations.

There is no tactical board, combat state, enemy behavior, generated recruitment, travel, actual death/run transition or within-life progression. Current flight/water labels are descriptors, not playable capabilities. The old board's broad combat card therefore should not be a single Ready task.

The current source is on draft PR #1. Testing/Review means implemented or available to inspect; it does not mean merged, polished or accepted as a final game system.

## Priorities and work limits

| Priority | Meaning | Current use |
| --- | --- | --- |
| P0 | A concrete reliability defect can lose or invalidate player progress | Save validation and safe replacement, fixed in this review and awaiting PR review |
| P1 | Needed to test the core experience or address a major feasibility risk | Creator coherence, hex combat, generated party, lifetime development, succession, original replaceable art, Windows playtest build |
| P2 | Adds depth, production scale or maintenance after a useful prototype exists | Richer relationships, reproduction detail, heirlooms, ageing, broad campaign content and tooling |

**AR-006 creator coherence** is implemented and in Testing/Review alongside AR-001's feedback. **AR-009 hex coordinates/picking** remains Ready for the next gameplay increment. Finish one small playable result at a time and review AR-002's save fix before exporting a playtest build.

Most P1 cards are intentionally Backlog or Planned. High product importance does not make a task dependency-free. Relative sizes are rough scope signals, not estimates of hours or delivery promises. Do not fill the Iteration or date fields until there is a useful commitment.

## Delivery stages and exit gates

| Stage | Deliverable | Exit evidence |
| --- | --- | --- |
| M0 — Reliable prototype | Trustworthy saves, coherent creator controls, an early art/animation feasibility check, reproducible content and a Windows export path | A tester can use the creator outside the editor and retain a valid lineage; important control changes are understandable |
| M1 — One good battle | Hex selection, legal movement, individual initiative, a few attacks, one simple enemy, terrain adaptations and an authored challenge | A created mutant can finish one encounter; choices and consequences are readable; changes in adaptation matter |
| M2 — A short journey | Generated companion recruitment, travelling versus active roster, one settlement/route and one contextual non-combat event | Travel, party selection and tactical encounters share consistent character/run state |
| M3 — The lineage loop | Within-life mutation and learned/equipment progress, actual death, heir selection and a restarted run | Several generations show meaningful loss and opportunity; players generally want to survive; save/load preserves the transition |
| M4 — Depth after the loop | Broader relationships, roles, heirlooms, reproduction variations, ageing, kingdom routing, authored story/content workflow | Add depth in response to playtest evidence rather than assuming the whole campaign is specified |

M0 work should support the playable loop, not become an architecture project. A short premise and a few original art concepts can be explored alongside gameplay. They need not block hex selection or a basic attack.

## Concrete build order

1. **AR-002:** review the implemented save fix and its regression checks. Keep AR-001 creator feedback open.
2. **AR-009 → AR-010 / AR-011 → AR-012:** build hex geometry, movement and turn/attack state in the engine-independent core. An early Godot scene should render and exercise those rules.
3. **AR-013 / AR-014 / AR-015 → AR-016:** add clear tactical intent, a simple opponent, actual terrain adaptation effects and one encounter. AR-008 is the integration gate for those small cards.
4. **AR-003 / AR-004 / AR-005 → AR-017 / AR-018 → AR-019:** extract only the session/data boundaries needed for generated companions, a roster and a short journey. Keep the UI a consumer of rules.
5. **AR-024 / AR-029 → AR-025 → AR-026 / AR-035:** develop during a life, then connect death and inheritance. Evaluate retention numbers after there is something to retain from play.
6. Expand into the M4 cards when the small loop shows where more content or social depth helps.

AR-006 creator coherence, AR-007 export and AR-031 art feasibility are supporting tracks. A full species-animation library, full nine-kingdom roster or polished city is not a prerequisite for the first battle.

## Code quality direction

- Keep rules, validations and stable identifiers in `Core`; let Godot own rendering, input and scene presentation.
- Keep persistent characters/lineage separate from temporary combat health, position, turn state and run progress.
- Represent player and enemy actions through the same validation and application path. Invalid actions must not partially mutate state or award rewards twice.
- Prefer small explicit types and data definitions over generic event buses, large plugin architectures, databases or speculative editors.
- Add tests at boundaries where mistakes matter: hex rounding/paths, illegal actions, turn transitions, reproducible generation, save integrity, succession, reward duplication and meaningful terrain effects. Do not replace playtesting with tests of UI copy or every drawing primitive.
- Record a build/seed with reproducible bugs. Keep visual randomization separate from gameplay content randomness.
- Budget/inheritance values should be configurable experiments. Do not hard-code a finalized class roster, universal resource, training mechanic or species gate.
- Change the save version and provide migration fixtures when future identifier/schema work actually changes the format. The current fix still reads valid complete v1 saves.
- The current baseline limits describe the lab's heir-editing phase. When lifetime play is introduced, separate those creation limits from legitimate later mutations rather than applying editor bounds to an evolved character.

## Design boundaries to preserve

The protagonist is a mutant lineage. The opening creator mixes biological features; animal identity emerges from the result, without restricting flight to an avian percentage. Generated companions can share useful data without assuming the same special mutation capabilities. Culture, visible characteristics and ancestry are separate concepts.

Death restarts stage progression; the new start follows the heir's ancestry. A rescue opportunity is possible, but its details remain open. The lab's child-preview button is not a voluntary-retirement design. Asexual continuation has no direct debuff, partner benefits and heir quantities remain open, and some learned proficiency can carry at reduced strength without implying a training system.

No traditional explicit character levels are required. Keep biological development, learned abilities and gear distinguishable. Heirlooms are selective. Relationships should normally use qualitative information. Original wing-arms must support gripping weapons; production art and animation remain replaceable.

## Board operation

`docs/development-backlog.json` is the proposed backlog with stable keys AR-001 through AR-038. Each entry has a stage, why it matters, source evidence, dependencies, priority, relative size, acceptance checks and a design boundary. The project keeps drafts private while the implementation/design is still evolving; converting selected cards to repository issues can happen when useful.

Run `./tools/Sync-DevelopmentBoard.ps1` to validate the manifest and dependency graph without contacting GitHub. `-Apply` synchronizes descriptions and adds missing cards while preserving existing fields. `-Apply -Reprioritize` explicitly applies the manifest's planning statuses/priority/size; this review uses it once to replace the broad starter ordering. Stable body markers and old-title matching preserve the original nine drafts and unrelated cards, including PR #1. No cards are deleted.

AR-037 is Done because the plan and board expansion are delivered. AR-002 remains Testing/Review until its implementation is reviewed. AR-036 records the known browser-only grouping blocker without holding up game work or asking for authentication in this pass.

The initial list is a map, not permission to turn every speculative example into a requirement. Reassess priorities after the first creator feedback, one good battle, and the small complete lineage loop.
