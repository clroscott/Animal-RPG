# Code review — 18 December 2026

Baseline: `3748d1d` on `codex/lineage-lab`, draft PR #1. Reviewed all source projects, the Godot scene/controller/rendering/input code, save model and checks, launch/CI scripts, board scripts, the supplied design and conversation decisions. This is a source and targeted behavior review, not a penetration test, production art review or full-game balance claim.

## Findings and disposition

| Severity | Finding | Evidence and action |
| --- | --- | --- |
| High | Incomplete save data can fabricate a default character | `Character` property initializers and `LineageSave.FromJson` only required root Version/Current. A v1 object with an empty Current could become a newly generated identity. Fixed: require persisted fields, validate identities/history and normalize malformed-data failures. AR-002 |
| High | A save overwrites/truncates its only copy before the operation is complete | The old Godot `FileAccess` Write path had no safe replacement or backup. Fixed: engine-independent `LineageFileStore`, validated/flushed same-directory temp files, replacement with a prior-copy backup and recovery reporting. AR-002 |
| Medium | Valid numeric ranges did not imply a valid lineage | Duplicate IDs, unrelated parents, generation gaps and baseline edits outside the UI allowance were accepted. Fixed: validate chain order, identity, baseline relationship, trait/hue edit limits and bounded input. AR-002 |
| Medium | An unsupported future save could be treated as corruption during recovery | Addressed while adding backups: check the format version before the current schema; refuse automatic fallback/overwrite for an unsupported format. AR-002 |
| Medium | The blend field can change ancestry without moving its blend position | At Canine 90/Avian 60, SyncPad shows x=0.4, but its callback writes 60/40 when touched. Tracked with reproduction and a no-op round-trip acceptance check. AR-006 |
| Medium | Some physical controls imply more behavior than exists | Vision is not consumed by `CreaturePreview`; flight/water only affect artwork/descriptors and have no tactical semantics yet. Clarify the creator and build actual adaptation effects in combat. AR-006 / AR-015 |
| Medium | Presentation controller owns several domain transitions | `LineageLab` mixes layout, editing/candidate state, inheritance transitions and persistence calls. Persistence is now delegated; a small session-model extraction is queued for integration rather than a wholesale framework rewrite. AR-003 |
| Medium | Balancing inheritance now would optimize an incomplete loop | Skills repeatedly shrink in `Child`, while there is no within-life skill/ability/gear progression. Keep percentages provisional; add actual development before multi-generation balance work. AR-024 / AR-029 / AR-026 |
| Medium | Procedural choices cannot be reproduced from a user report | UI Random is unseeded/unrecorded and visual seed/identity creation is independent. Define run/content reproducibility, not an elaborate replay architecture. AR-005 |
| Medium | The intended downloadable product has no exported-build path | The current launch script needs the Godot .NET editor and SDK. Add a Windows test artifact and test saves outside the development folder. AR-007 |
| Low | Board tooling only knew starter titles and lacked dependency planning | Added a stable-key, paginated, preflighted sync path with an offline manifest/DAG check. Existing progress is preserved unless an explicit reprioritization is requested. AR-037 |
| Low | Hosted actions warn about deprecated Node 20 runtimes | Current jobs pass because the runner forces Node 24. Track supported Actions/engine alignment without presenting this as a failing build. AR-038 |

Also guarded heir selection against an empty current name, preventing an ordinary UI sequence from inserting an invalid ancestor after generating child candidates.

## Strengths to preserve

The core model already has no Godot dependency, copies biological arrays and skills rather than sharing mutable collections, and distinguishes physical traits from animal affinity. A numeric ancestry maximum is only used as a preview label; it must not become a finalized nation/identity rule.

The current tests exercise inheritance and a real Godot scene instead of only compiling. The new storage checks exercise actual files: initial write, replacement, backup contents, invalid-write preservation, truncated/missing-primary recovery, preserving a valid backup after recovery, unsupported future formats, temporary-file cleanup, oversized files and both-copies-invalid failure. The Godot smoke path now uses the same store as the UI.

## Practical limits and remaining work

Safe replacement and a backup protect normal local-file failure scenarios, not every hardware/filesystem failure. The two size limits and ancestor cap are technical bounds of this prototype, not game progression decisions. Future schema changes need explicit migration/version work.

This pass does not implement combat, fix the blend-field design, build every class/species, add NPC mutation rules, settle reproduction/rescue or choose production art. Those are explicitly scoped board cards. The next gameplay increment should be AR-009 hex geometry/picking, while AR-006 addresses the creator defect and AR-002 is reviewed.
