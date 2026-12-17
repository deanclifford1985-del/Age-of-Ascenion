# Age of Ascension • Unity collaboration

## Working agreement

The project owner requests game features and reviews the result. The development chat delivers code via GitHub branches. Local Codex integrates and tests changes on the Windows PC using Unity and, when needed, Blender. Local changes may include valuable work from a previous session.

## Settlement controls • 17 December 2026

Read [the playtest corrections](Docs/M1B/PLAYTEST_CORRECTIONS.md) first. They supersede older M1B decisions wherever they conflict. Players choose **who does what**. The roster and inspector share a role command. Workers choose routes, tasks, tools, resources, delivery sites and work positions. Players place buildings and designate clearing at settlement level. Never send a civilian directly to move, follow a waypoint, gather from a node or build on command.

**Scouts alone can receive exploration objectives.** Offer a visit, an investigation of a known encounter or a circular search from the terrain or minimap context menu. Prefer a selected eligible Scout. Otherwise queue the marker for a free Scout. Ordinary left-click on the minimap still pans. Preserve fog, reservations, progress and deferred choices. Never reveal hidden content through a menu or silently spend a key, accept a family or choose a reward. Keep safe automatic scouting available after cancellation or completion.

The separate M1A exploration sandbox preserves its historical direct controls for regression testing. The owner authorized M1B systems on `m1b-systems` from `m1b-role-based-settlers` with five idle people at a founded camp. Read `Docs/M1B/IMPLEMENTATION.md` and `Docs/M1B/ASCENSION_RULES.md` before changing the settlement.

**Visual production approved.** Task 1.8 authorizes Phase 11. Review the current Task Progress.md and UNIT_ASSET_STATUS.md before production. The M1A environment decision remains open under 1.6. Presentation subscribes to stable person IDs and role changes.

## Before a requested build or playtest

1. Inspect the current branch, working tree including untracked files, and the remote repository identity. Never print credentials. Confirm the project remote is deanclifford1985-del/Age-of-Ascenion. Preserve this spelling for Git operations.
2. Fetch origin and check for the assigned development branch. Use the branch supplied in the latest task. The initial Milestone 1A branch is milestone-1-exploration. Do not presume these changes exist on main. Compare HEAD and the remote tip and inspect incoming file changes before syncing.
3. If already on the requested branch and clean, fast-forward to its remote tip when behind. If clean on main with no pending local commits, switch to the requested branch, tracking the remote when needed. Keep main unchanged. Preserve unsaved editor state before a checkout. Never automatically switch an unrelated work branch.
4. If local work exists, compare first, including any files from the original M1 zip. Preserve local fixes, scenes, Unity GUID references and untracked files. Avoid destructive resets, forced checkouts, automatic stashes and duplicate imports. A separate worktree is appropriate for isolated testing if needed. Confirm the live Unity project path before issuing commands. Do not claim remote code was tested if running a different copy. If branches diverge or the remote is unavailable, report that clearly.
5. For the survey prototype, follow Tools/AscensionWorld/README.md. Use the editor version pinned in ProjectSettings. Compile, inspect the Console, and playtest the requested behavior. Record actual results and failures.
6. Report branch, short HEAD, fetched target, local modifications, Unity project path, and observed tests. When fixes are needed, preserve them locally and summarize the diff. Publish changes or merge into main only when the owner asks.

This is an instruction for requested work. It does not install a watcher or background sync. No automatic deployments.

## Approved visual direction • 16 December 2026

The development branch records [these references](https://github.com/deanclifford1985-del/Age-of-Ascenion/tree/53c08e0c395db94609f249ab4a414f0f25a85113/Docs/UnitConcepts) as approved. The twelve sheets at the linked commit are the permanent visual foundation. Read ART_DIRECTION.md and inspect the relevant PNG sheets first. Grove cavalry are Centaurs and ranged infantry are Dryads. Preserve existing scene references and unit identity. Never reintroduce the retired pack from older branches.

For settlement and building work, read the [Crown and Grove architecture brief](Docs/Production/BUILDINGS.md) before tasks 10.5, 10.6, 11.7 and 11.8. Use the paired building IDs when recording new art references.
