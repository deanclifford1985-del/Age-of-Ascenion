# Age of Ascension • Unity collaboration

## Working agreement

The project owner requests game features and reviews the result. The development chat delivers code via GitHub branches. Local Codex integrates and tests changes on the Windows PC using Unity and, when needed, Blender. Local changes may include valuable work from a previous session.

## Active approval • M1C Intelligent Kingdoms

The owner approved Phases 16–20 on `m1b-role-based-settlers` after the Phase 15 playtest. Follow [the M1C guide](Docs/M1C/README.md) and [Task Progress](Task%20Progress.md#phase-16). Only [Idea 01](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/1b6cc35eacae786e907a72df3a5bec970af9dbca/Docs/IDEA_BOARD.md) is incorporated from the idea board. Deliver, verify and preserve **A Intelligent Settlers**, **B Industrial Economy**, then **C First Blood** separately. Notify the owner at each playable checkpoint and continue. Keep main, previous builds, M1A, personal saves and approved artwork intact. Continue the design file checks below. The M1C directive supersedes conflicting older controls.

Follow [Industrial Economy](Docs/M1C/INDUSTRY.md) for workshop changes. Keep gear tied to serials, distinct from research and paid for exactly once. V10 reads V9 and older saves. Preserve the original slots and the played V9 Armory practice file. Use only isolated test slots during verification.

Follow [First Blood](Docs/M1C/FIRST_BLOOD.md) for combat, officers, direct intervention and the Council of War. The normal Menu offers both factions in Crownmere Crossing. Keep the exercise separate from the suspended settlement. Field saves use `Crownmere-Crossing/Battle.sav` with a backup. Never advance a paused town or transfer exercise losses, items or XP into it. Preserve shared sight, rank qualifications, observed routes, effective contributions and individual equipment. Recheck both factions, movement overrides, fallen officers, cumulative control, elimination, final results and in-flight saves alongside settlement and M1A regression checks.

## Phase 15 baseline

The owner pinned [2522ae5](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/2522ae59725ae02247d380f789ec19be22e77843/Docs/M1B/PLAYTEST_CORRECTIONS.md) for this delivery. Phase 15 supersedes the earlier Gold and Food civilian pricing and bed counts. A new settlement receives 40 Food once on founding and has eight base beds, including after a Keep upgrade. Each completed Cottage costs 60 Wood and adds five beds. Reserve one bed and 25 Food per new Campfire order. Train sequentially for 30 simulation seconds, with at most five orders. Only automatic orders require a configurable reserve. Automatic recruitment starts off. Preserve the separate family reserve, paid legacy receipts, every career rule and the previous playable build.

The previous owner review stop was satisfied by the M1C approval.

## Standing M1B workflow

The owner approved the full consolidated cycle at [2de1d17](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/2de1d177c0f3adb080ba42d49fe9020f870fafc7/Docs/M1B/PLAYTEST_CORRECTIONS.md). The [d2b296f continuation](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/d2b296f728b947c68d26885399a02489c6696bd8/Docs/M1B/PLAYTEST_CORRECTIONS.md) adds profession commitments and permanent military service. Continue on `m1b-role-based-settlers`. Keep main untouched.

1. At the beginning of every development session and after completing each major phase, fetch `design/crownmere-playtest-corrections` from the verified origin. Read the complete `Docs/M1B/PLAYTEST_CORRECTIONS.md` directly from that branch. Honor explicit owner pins. Record each applied phase revision in the tracker and compare it at the next phase boundary. Never merge a whole design branch to copy instructions.
2. Finish the current task safely. Compare any newer authoritative **document** with the pinned revision and the live implementation. Automatically incorporate its requirements into the appropriate phases, update [Task Progress](Task%20Progress.md) and clickable dependencies, record differences and continue without an approval pause. Preserve history, local work, saves, art, task numbers and verified features unless explicitly superseded. Use the next free number in a phase for collisions and record the mapping.
3. Other design branches are references unless the owner explicitly designates them authoritative. Leave `design/crownmere-openings` at `606775b` historical. Its outside hiring and forecasts are retired. The consolidated Watchtower and Keep remain approved. Phase 15 defines the settler queue. Unrelated commits do not change the task.
4. Make routine implementation and trial tuning decisions locally. Only interrupt the owner for an unresolved gameplay conflict, missing authorization, a destructive action or concrete risk of losing work. Continue independent work. Commit verified increments, run the settlement and M1A checks and record observed evidence. No watcher, background sync or deployment.

## Player controls • M1C

Any controlled unit may move immediately by right-clicking ground or the minimap, including in fog. Shift queues orders. Resolve a known contextual target first, preserve sealed loads, hold when instructed and resume useful work after directed movement. Never change jobs on empty ground. The roster and inspector share the contextual profession gate. Keep player instructions ahead of autonomous preferences. Use local deterministic decisions and explain only observations and scores available to that player.

Each new working profession commits the civilian for 300 simulation seconds. Enforce the lock in the simulation, including Idle and enrollment. Same-job priorities are free. Preserve it on interruption and reload. Keep civilian attributes fixed and earned practice separate from character XP. Successful graduation converts the same person to permanent military service, applies Career Inheritance once and starts separate military XP. Preserve the civilian record. A reserve soldier remains military. Cancellation and site loss before graduation grant no award. The training forecast must use the simulation calculator. Require fresh confirmation if the last delivery changes the inheritance. Preserve earlier save slots. Verify both pre-graduation and veteran saves before accepting a migration.

Keep the Scout-to-Spy direction in [the service guide](Docs/M1B/SERVICE.md#future-scout-to-spy-path). Stealth, infiltration, observed siege targets and defensive detection depend on later stealth and siege systems. Do not add them to M1B.

Scout area exploration is explicit. Retain circular searches, investigation, automatic exploration, shared knowledge and fog-safe decisions. Ordinary movement never opens a visit prompt. Left-click minimap pans. A right-click on a known encounter can direct an investigation but must never buy, decline or choose a reward.

A new player decision opens one automatic Scout Report per site, with a fog-safe observation, a single-player pause and a safe way to defer. Sightings alone never interrupt. Recheck the live terms before confirming. Deferred encounters remain in the Scout log and on the map through saves. Keep the camera, selection and prior speed intact.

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
