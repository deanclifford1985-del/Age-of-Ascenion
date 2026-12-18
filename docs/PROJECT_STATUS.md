# Age of Ascension · M1C Intelligent Kingdoms

**First Blood is ready for Windows playtesting.** 18 December 2026 UTC · [Source e13f362](https://github.com/deanclifford1985-del/Age-of-Ascenion/commit/e13f36284d77346c37508c759702aa5b5d04bfeb) · Unity 6000.6.9f1

Launch `Builds/Crownmere-M1C-C/Windows/Age of Ascension/Age of Ascension.exe`. The standard game keeps the five founders, Campfire, direct orders, local AI, workshop production and permanent military service. Choose **Menu → Play Crown** or **Play Grove** to suspend the settlement for a separate Crownmere Crossing match. Both sides field twelve troops. Win by elimination or 180 cumulative uncontested seconds. Use **O** to delegate and **R** for promotions. The regular and battle saves are separate.

- [A · Intelligent Settlers](../Review/Production/M1C/A/README.md) covers selection, orders, autonomy, traits and performance.
- [B · Industrial Economy](../Review/Production/M1C/B/README.md) covers Artisan production, equipment research, item ownership and distribution.
- [C · First Blood](../Review/Production/M1C/C/README.md) covers live combat, orders, both factions, the verified ZIP and migration of earlier saves.
- [Current review](NEXT_PHASE.md) · [Task Progress](../Task%20Progress.md#phase-20) · [Controls](../Tools/SettlementChecks/PLAY.txt)

## Phase 15 baseline · Crownmere M1B

**Preserved Phase 15 release.** 18 December 2026 UTC · [m1b-role-based-settlers](https://github.com/deanclifford1985-del/Age-of-Ascenion/tree/m1b-role-based-settlers) · Windows source [3c386d2](https://github.com/deanclifford1985-del/Age-of-Ascenion/commit/3c386d260b9ff01a4aebaa63c57754a3d6650142) · Unity 6000.6.9f1

Launch `Builds/Crownmere-Phase15/Windows/Age of Ascension/Age of Ascension.exe` from the project root. Use the [Phase 15 release guide](../Review/Production/Phase15/README.md) for the ZIP, screenshots, graphics fallback and test evidence. Keep the prior build for comparisons.

- **Starting economy.** Five idle founders have eight beds and 40 Food. Recruit +1 reserves 25 Food and one bed for 30 seconds. Recruit +5 accepts a partial batch. No Gold is required. A 60-Wood Cottage adds five beds on completion. The Keep changes only new orders to 22 Food for 27 seconds.
- **Automatic orders.** Off by default. With Auto on, the default reserve keeps a minute of demand after the next order, counting everyone already booked. Cancelling a row refunds it and turns Auto off. Family offers still use their own rules. See [population and food](../Docs/M1B/POPULATION.md).
- **Saves and careers.** V7 reads earlier slots and keeps the originals. Older paid orders keep their original terms. Commitments, proficiency, permanent service and one-time Career Inheritance remain active. See [controls and saves](../Docs/M1B/SYSTEMS.md).
- **Observed results.** The [three configurations](../Review/Production/Phase15/Evidence/Openings/README.md) covered both banks, three openings and three checkpoints. All 18 starts had zero missed meals. All reached their planned housing limits by minute 20. Preset A remains the default.
- **Review gate.** [Task Progress](../Task%20Progress.md#phase-15) records 15.1 through 15.5 as complete. The owner subsequently approved M1C. The separate M1A review remains open.

## Previous release · V6 rules and evidence

**17 December 2026 UTC** · [m1b-role-based-settlers](https://github.com/deanclifford1985-del/Age-of-Ascenion/tree/m1b-role-based-settlers) · [Windows source ea1ad72](https://github.com/deanclifford1985-del/Age-of-Ascenion/commit/ea1ad722dd11f78f37d4f06c2b0afdc32b9bd58d) · Unity 6000.6.9f1

Run `Builds/Crownmere-M1B/Windows/Age of Ascension/Age of Ascension.exe` under `C:\Users\DeanC\Documents\ChatGPT\Age of Ascension`. The [Windows guide](../Review/Production/ConsolidatedM1B/README.md) covers the verified ZIP, separate launchers, screenshots and logs. In Unity choose **Ascension → Open living settlement**. Earlier Windows builds and the separate M1A project remain available.

- **Opening and controls.** The standard game starts at 1× with a campsite, five idle founders and five beds. Press **P** to pause for setup. Choose a profession in the roster or portrait panel, or right-click a known job to set the first priority. A new job lasts five game minutes. Retargeting within that profession is free. The worker chooses the route and later tasks. Scouts accept optional survey areas, visits and investigations. Local Scout Reports pause for a decision. See [controls and saves](../Docs/M1B/SYSTEMS.md).
- **Settlement.** Harvester covers wild fruit, crops, deer and fishing. Miner delivers stone or gold. Lumberjacks can clear forest for construction. A Builder can add a Watchtower and upgrade a qualified camp into a Keep. Housing and food coverage gate [welcomes and paid recruitment](../Docs/M1B/POPULATION.md). The first qualifying training yard can be melee or ranged.
- **People.** Civilian work develops character XP and practiced skills while natural attributes stay fixed. The [service preview](../Review/Production/ConsolidatedM1B/Evidence/Player/PaidPreview.png) lists tradeoffs. A successful first graduation converts eligible practice once and ends civilian employment permanently. Military XP starts separately. [V6 migration](../Review/Production/ConsolidatedM1B/Evidence/Migration/README.md) keeps prior saves, identity, history and existing gains.
- **Economy.** [Six ten-minute starts](../Review/Production/ConsolidatedM1B/Evidence/Openings/README.md) finished with six or seven residents including the founders without windfalls or missed meals. Aggressive graduated two soldiers by 10:00, Balanced one and Conservative none. Conservative finished the Keep at 12:48.2 west and 17:24.5 east. In a [separate simulation](../Review/Production/ConsolidatedM1B/Evidence/Placement/README.md), turning the eastern shed door recovered 144 of the 160 missing wood. The release keeps the original entrances. Prices remain configurable.
- **Verification.** See the [Windows test matrix](../Review/Production/ConsolidatedM1B/Evidence/Player/README.md), [cross-runtime replay checks](../Review/Production/ConsolidatedM1B/Evidence/Determinism/README.md) and [M1A regression](../Review/Production/ConsolidatedM1B/Evidence/Survey/README.md). The [tracker](../Task%20Progress.md) and [next review](NEXT_PHASE.md) keep independent feedback, owner approval and second-machine testing separate.

## Earlier corrections player

The following entry records the older build, its original save format and its opening rules.

**17 December 2026 UTC** · [m1b-role-based-settlers](https://github.com/deanclifford1985-del/Age-of-Ascenion/tree/m1b-role-based-settlers) · [Windows source bdc2dfd](https://github.com/deanclifford1985-del/Age-of-Ascenion/commit/bdc2dfd97bedc65a039c30851c71b09d9e3772dc) · Unity 6000.6.9f1

The active project is `C:\Users\DeanC\Documents\ChatGPT\Age of Ascension`. In Unity use **Ascension → Open living settlement**. For the Windows game run `Builds/Crownmere-Playtest/Windows/Age of Ascension/Age of Ascension.exe`. The sibling ZIP contains the same player and seven launchers. Use the [original guide](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/bdc2dfd97bedc65a039c30851c71b09d9e3772dc/Tools/SettlementChecks/PLAY.txt) and [gameplay evidence](../Review/Production/PlaytestCorrections/README.md). All older packages stay separate.

- The [earlier corrections](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/f37e5e1823652a3ecef196a2b7b5d7c26fe870c1/Docs/M1B/PLAYTEST_CORRECTIONS.md) replace blanket Scout restrictions. Only Scouts can take a point, investigation or search area. Unassigned workers still choose jobs and routes automatically. Dangerous choices, welcomes and key spending remain player decisions.
- The camp starts with five idle people, five beds and a trial pantry of eight. Trees physically disappear, new fruit comes in threes and a resource sighting can restart work. Build offers seven projects including a clear-first option. [Miner, Farmer and the other roles](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/bdc2dfd97bedc65a039c30851c71b09d9e3772dc/Docs/M1B/SYSTEMS.md) share the same selection controls.
- [Welcomed residents](../Docs/M1B/POPULATION.md) join the roster and can train at a [finished military facility](../Docs/M1B/SERVICE.md). Saves under Crownmere-v3 preserve older files, original resource layouts, partial cargo, active projects and paid or deferred decisions.
- [Six ten-minute openings](../Review/Production/PlaytestCorrections/README.md#opening-results) produced eight active people with both military careers and no missed meals in each run. The east side reached its first soldier later in all three strategies. The separate entrance trial leaves the original map intact.
- [Task Progress](../Task%20Progress.md) preserves the original numbered work. [Next actions](NEXT_PHASE.md) distinguish machine checks and independent review. The M1A scene, its map data, other worktrees and main remain separate.

## Earlier interface review

The older [UI delivery](../Review/Production/CrownmereUI/README.md) used [deb0caa](https://github.com/deanclifford1985-del/Age-of-Ascenion/commit/deb0caa43944672734010b12e7222e090f8be452). Its coverage figures, five-role limits and old save path belong to that revision. The [gallery](../Review/Production/Gallery/README.md) and [M1A comparison](../Review/Production/PlayReview/M1A) remain available. The following material is historical.

---

## M1B systems archive

**16 December 2026 · Windows x64 and Unity 6000.6.9f1**

The systems project was `C:\Users\DeanC\Documents\ChatGPT\Age of Ascension` on **m1b-systems**. The Windows player was built from the systems sources at `ee19cd7`. Work started from `93b5bf5`. The development branch advanced while the build ran. Merge `4ce62f0` includes `origin/m1b-role-based-settlers` at `11c1217`, which retired the preview pack and moved the reference hero helper. Assets, Packages, ProjectSettings and Tools match the tested commit. The evidence commit changes only reports, captures and handoff notes. The systems source and evidence are integrated on the development branch. Main, the M1A scene, the other working copies and their local changes are preserved.

Use **Ascension → Open living settlement** and press Play. The Windows package is in `Builds/M1B/Age-of-Ascension-M1B-Windows-x64.zip` on this machine. Extract the entire folder. Run **Age of Ascension.exe**. See [controls and system details](../Docs/M1B/SYSTEMS.md) and [measured results, logs and seven captures](../Review/M1B/README.md).

- Crownmere opens with a campsite and five idle people. Roles assigned from the roster or an individual inspection run autonomously. The settlement accepts blueprints. Civilian movement and direct work orders are disabled.
- Stable identities, progression, reservations, finite resources, deliveries, building sites, exploration, decisions and saves are working. A completed Lumber Shed at (14, 81) raised delivery from 72 to 144 wood/min in a controlled three-minute comparison. Mean loaded distance fell from 9.74 to 2.54 tiles.
- All six Edit Mode cases covering 65 checks, 30 Play mode checks, a 20-minute simulated stress run and the M1A regression fixtures passed. The Windows build reported zero warnings and errors. Both graphics backends passed. Direct3D 12 logged an info queue diagnostic. Direct3D 11 ran without it.
- The owner approved Task 1.8. [Phase 11](../Task%20Progress.md#phase-11) was beginning. Previous local art experiments are isolated outside Assets and excluded from the branch. Use the 12 approved sheets as the permanent visual foundation. Food consumption, expanding the workforce and advanced combat remain open. See [next steps](NEXT_PHASE.md).

---

The following M1A record is historical. Its approval status and visual notes apply to the separate exploration scene.

# Milestone 1A · Crownmere art review

**The latest Island #12 revision is ready for visual review.** The new landmark is a single keep with five blue roofs, crenellations, a gold-edged banner and a stepped entrance. The scout wears a plumed helmet and a pleated blue mantle. A winding footpath meets the new stone bridges. Pale shores, teal water, grass tufts and small clusters of pines follow the supplied village reference.

These are native procedural Unity meshes. The keep marks the existing Island discovery. It does not produce resources or establish a settlement. The scene maintains the existing bridge elevations, route costs and visibility rules.

## Matched Game views

| View | Previous review · f58c22d | Current build · 6ebca1b |
| --- | --- | --- |
| West start | ![Previous west](images/after/west.png) | ![West under fog](images/royal/west.png) |
| Crossing | ![Previous bridge](images/after/bridge.png) | ![Scout on the bridge](images/royal/bridge.png) |
| Island | ![Previous clearing](images/after/island.png) | ![Keep and paths](images/royal/island.png) |
| Full reveal | ![Previous overview](images/after/overview.png) | ![Full Crownmere map](images/royal/overview.png) |

| Scout at 5 | Keep at 5 |
| --- | --- |
| ![Herald](images/royal/herald.png) | ![Crownmere keep](images/royal/keep.png) |

## Current test record

The review worktree at `C:\Users\DeanC\Ascension-M1-Verify` used `crownmere-review` on top of fetched `ebb0088`. Publication targets `deanclifford1985-del/Age-of-Ascenion`, branch `milestone-1-exploration`. The original worktree and baseline branch remain intact. The Editor removed its Hub bootstrap scripts again and generated a local route report. Neither change is staged.

[Complete route log](images/royal/routes.txt) · [Camera positions, equipment and frame timings](images/royal/frames.txt)

**12 of 12 passed** in Unity 6000.6.9f1 on Windows using the saved M1A Exploration scene. The generated report matches the baseline byte for byte. Both starts reached the opposite bank via all three crossings with fog and with QA reveal. The center still has 22 deck steps and 17 core steps. Bypasses have seven deck steps and no core steps.

The first Play entry after script compilation logged an ArgumentOutOfRangeException in UnityEditor.Search.SearchDatabase. A second full Play cycle completed without new errors or warnings. The underlying Editor indexing issue remains reproducible after reload. No player build was tested in this visual pass.

| Game view | Median ms | p95 ms |
| --- | ---: | ---: |
| West | 3.34 | 4.85 |
| Bridge | 3.03 | 4.31 |
| Island | 3.60 | 5.63 |
| Overview | 4.93 | 6.62 |
| Scout | 5.11 | 8.00 |
| Keep | 6.81 | 9.92 |

The first four views match the earlier camera setup. The detail views use size 5 with yaw −53° and 22°. Timing uses 120 unscaled frame intervals per view after 45 warmup frames at 1920 × 1080 on an RTX 3070 Laptop GPU and i7-11800H. The samples reflect Editor load and can vary substantially between runs.

## Outstanding

The stylized models are still faceted. Roof and wall detailing, character articulation, shadow quality, the squared rock fields and HUD remain less developed than the reference. The village, villagers, farms and economy in that reference are outside this exploration pass.

The step 2 review concerns the character scale, keep silhouette, bridge readability and open meadow. Step 3 covers broader application, both starts across all 12 maps and the Windows player.

---

<details>
<summary>Earlier baseline and first visual review</summary>


# Crownmere · Milestone 1A visual review

**Steps 1 and 2 complete. Waiting for Dean’s visual approval before step 3.** Review the beacon, scout contrast on the deck, bridge approaches and space around the island center. The ring of trees and worn ground are decorative. No settlement system is active.

| Game view | Baseline · ce94998 | Crownmere · f58c22d |
| --- | --- | --- |
| West start, normal fog | ![Before west](images/before/west.png) | ![After west](images/after/west.png) |
| West bridge, QA reveal | ![Before bridge](images/before/bridge.png) | ![After bridge](images/after/bridge.png) |
| Settlement clearing, QA reveal | ![Before island](images/before/island.png) | ![After island](images/after/island.png) |
| Entire map, QA reveal | ![Before overview](images/before/overview.png) | ![After overview](images/after/overview.png) |

## What changed

Island #12 has a gold crown beacon with a turquoise spire, timber decks and paired lanterns. The shore now transitions from deep blue to teal and sand. Mixed fir and broadleaf clusters frame open grass, with more angular stone outcrops. The fog fades inward and discovered sites get category icons at distance. Existing visibility checks still gate markers and site meshes. The scout, route costs, discovery logic and map files are unchanged.

The brief’s silhouette and color guidance drove this pass. The numbered concept images were not confirmed as Age of Ascension assets. Rock fields still follow rectangular map boundaries, the scout remains schematic and the fog contour retains some grid steps. No wider art rollout has been made.

## Reproduction and results

Unity 6000.6.9f1 on Windows. The saved scene is `Assets/Scenes/M1A Exploration.unity`. The fresh checkout ran at `C:\Users\DeanC\Ascension-M1-Verify` on `crownmere-review`. The publication branch is `milestone-1-exploration` in `deanclifford1985-del/Age-of-Ascenion`.

- Fetched brief **df86f76**. Preserved the local split Survey implementation, saved scene, GUIDs and fixtures in **ce94998** on `crownmere-baseline` at `C:\Users\DeanC\Ascension-M1-Baseline`. The earlier branch used a single Survey script and lacked the saved scene. **3023f2a** adds baseline evidence and review scripts.
- Original `C:\Users\DeanC\Age of Ascenion` remains on `main` at **d77f0fb** with its existing untracked scene, sources, recovery files, Review and docs, and deleted HubForceResolve files. The recovery scene matched the saved scene. The Hub bootstrap also deleted itself on fresh import. Its deletions and the generated local Crownmere.txt remain outside the published changes.
- **12/12 passed before and 12/12 after.** [Baseline routes](images/before/routes.txt) and [final routes](images/after/routes.txt) match. From either bank, under normal fog and QA reveal, the center route crossed 22 deck cells and 17 dry core cells. North and south each crossed seven deck cells and zero core cells. The fixture drives movement in Play mode using scripted orders.
- The final full Play mode run at **f58c22d** started and ended with zero Console errors and warnings. The baseline retest also finished clean. First import and recompilation produced a UnityEditor.Search.SearchDatabase indexing exception. Entering Play during the initial reload also invalidated transient Basin state. Waiting for compilation and restarting Play resolved the session. The indexing issue may recur on reload. Two C# naming conflicts were fixed before the final run. A background pause invalidated the first timing sample, so both runs were repeated with continuous rendering.

## Matched Game views and timings

Run the saved scene with the Full HD preset. In Play mode use Unity script eval on `Review/M1A/Tests/Crownmere.cs`, then `CaptureReview.cs` from the review revision. Wait for frames.txt before exiting. This overwrites the corresponding evidence folder. The first shot uses west start with normal fog. The script then reveals the map and moves the scout to (64, 80). All views use yaw 0. The [baseline log](images/before/frames.txt) and [final log](images/after/frames.txt) include camera positions, means and percentiles.

1920 × 1080, RTX 3070 Laptop GPU, i7-11800H. Each view warmed up for 45 frames before sampling 120 unscaled Editor frame intervals with background rendering enabled. Values are median / 95th percentile in milliseconds. These short samples do not establish standalone performance.

| View | Focus XYZ | Ortho size | Before | After |
| --- | --- | ---: | ---: | ---: |
| West | 22, 0.5, 81 | 10 | 3.90 / 5.09 | 3.80 / 5.37 |
| Bridge | 69, 0, 80 | 10 | 3.17 / 3.86 | 3.16 / 3.78 |
| Island | 80, 0, 80 | 10 | 3.50 / 4.17 | 3.43 / 4.90 |
| Overview | 80, 0, 80 | 103 | 3.50 / 4.34 | 4.35 / 5.71 |

The overview median rose by 0.85 ms. Profile the icon drawing if this persists during wider testing.

**Next action** · Wait for Dean’s decision on these views. Step 3 covers broader validation and a Windows build. Milestone 1B remains proposed.

</details>
