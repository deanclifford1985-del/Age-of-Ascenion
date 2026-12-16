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
