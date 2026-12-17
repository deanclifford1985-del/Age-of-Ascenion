# Age of Ascension · Crownmere settlement review

**17 December 2026 UTC** · [m1b-role-based-settlers](https://github.com/deanclifford1985-del/Age-of-Ascenion/tree/m1b-role-based-settlers) · [Windows player source deb0caa](https://github.com/deanclifford1985-del/Age-of-Ascenion/commit/deb0caa43944672734010b12e7222e090f8be452) · Unity 6000.6.9f1

The desktop checkout is `C:\Users\DeanC\Documents\ChatGPT\Age of Ascension`. Open **Ascension → Open living settlement** and press Play. Extract the Windows ZIP under `Builds/Crownmere-UI` and run **Age of Ascension.exe**. Open `Review/Compare.html` there to compare [matched gameplay screenshots](../Review/Production/CrownmereUI/README.md#screen-coverage). The [earlier review](../Review/Production/PlayReview/README.md) and paired map worksheet under `Builds/Crownmere-Review` remain available.

- [Crownmere's interface](../Review/Production/CrownmereUI/README.md) uses the approved illustrations and skins from [25664e8](https://github.com/deanclifford1985-del/Age-of-Ascenion/commit/25664e83099ca2735ba76a6bbf2ebf6a56bec1b3). **Menu** holds saves, reset, portraits and scale. At the default 90% scale, the panels occupy 25.62% of a 1080p screen with a person selected. The gameplay camera is unchanged.
- Crownmere starts with five idle founders and one camp. Select a person in the world, via **Settlers** or through **Compare**. The bottom panel assigns professions. Choose **Career record** for details and **Build** for construction. Players choose responsibilities and sites. Each civilian chooses where to work and how to reach storage.
- [Task 10.2](../Docs/M1B/POPULATION.md) upgrades five-founder saves, preserves IDs and records future arrivals without changing today's population. An isolated seven-person test verified paging, household counts, individual assignments and save recovery. The standard game has no recruitment command.
- **First Play West** and **First Play East** have separate practice slots and optional F8 reports. Standard campaign writes use a new folder. Older saves and their backups are retained. [Thirty repeat loads](../Review/Production/PlayReview/Restore) preserved the original jobs, fog, careers and ledger values. A current compact save requires this version or newer.
- The [gallery](../Review/Production/Gallery/README.md) contains 36 roles and 144 visual variants. Revised mounted motion, equipment, founder cues and renderer handling are covered in [Unit asset status](../UNIT_ASSET_STATUS.md). The playable workforce remains the five Crown roles. The training scenario is optional.
- **Review gates** remain separate. [Task Progress](../Task%20Progress.md) records technical checks, the owner decision on M1A under 1.6, independent feedback under 9.1 and 9.5 and another Windows machine under 8.9. [Next actions](NEXT_PHASE.md)

The development branch preserves the M1B systems work. The M1A exploration controls are unchanged. The six [new map views](../Review/Production/PlayReview/M1A) use Crownmere at start (22, 81). The main branch and other local worktrees are outside this update. Counts and build paths below refer to historical checkpoints.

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
