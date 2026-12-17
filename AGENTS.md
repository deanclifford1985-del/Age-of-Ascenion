# Age of Ascension • Unity collaboration

## Working agreement

The project owner requests game features and reviews the result. The development chat delivers code via GitHub branches. Local Codex integrates and tests changes on the Windows PC using Unity and, when needed, Blender. Local changes may include valuable work from a previous session.

## Permanent design rule for Age of Ascension

Players decide **who does what**. Each person chooses how to do the job. This applies to settlers, lumberjacks, gatherers, builders, scouts and every future civilian profession. The roster and unit inspector assign responsibilities through the same command. A player can place a settlement blueprint or resolve an encounter. A civilian independently chooses its work site, route, tools, storage and next task. Never expose direct movement, waypoint or target orders for these people, including through the minimap or the command layer.

The separate M1A exploration sandbox preserves its historical direct controls for regression testing. The owner authorized M1B systems on `m1b-systems` from `m1b-role-based-settlers` with five idle people at a founded camp. Read `Docs/M1B/IMPLEMENTATION.md` and `Docs/M1B/ASCENSION_RULES.md` before changing the settlement.

**Art hold.** Keep the existing in-game visuals and temporary role labels. Do not run the roster importer or bring art assets into Unity while the owner reviews concept sheets. Presentation subscribes to stable person IDs and role changes.

## Before a requested build or playtest

1. Inspect the current branch, working tree including untracked files, and the remote repository identity. Never print credentials. Confirm the project remote is deanclifford1985-del/Age-of-Ascenion. Preserve this spelling for Git operations.
2. Fetch origin and check for the assigned development branch. Use the branch supplied in the latest task. The initial Milestone 1A branch is milestone-1-exploration. Do not presume these changes exist on main. Compare HEAD and the remote tip and inspect incoming file changes before syncing.
3. If already on the requested branch and clean, fast-forward to its remote tip when behind. If clean on main with no pending local commits, switch to the requested branch, tracking the remote when needed. Keep main unchanged. Preserve unsaved editor state before a checkout. Never automatically switch an unrelated work branch.
4. If local work exists, compare first, including any files from the original M1 zip. Preserve local fixes, scenes, Unity GUID references and untracked files. Avoid destructive resets, forced checkouts, automatic stashes and duplicate imports. A separate worktree is appropriate for isolated testing if needed. Confirm the live Unity project path before issuing commands. Do not claim remote code was tested if running a different copy. If branches diverge or the remote is unavailable, report that clearly.
5. For the survey prototype, follow Tools/AscensionWorld/README.md. Use the editor version pinned in ProjectSettings. Compile, inspect the Console, and playtest the requested behavior. Record actual results and failures.
6. Report branch, short HEAD, fetched target, local modifications, Unity project path, and observed tests. When fixes are needed, preserve them locally and summarize the diff. Publish changes or merge into main only when the owner asks.

This is an instruction for requested work. It does not install a watcher or background sync. No automatic deployments.
