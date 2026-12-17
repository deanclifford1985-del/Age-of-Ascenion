# Crownmere • First settlement playtest

**Historical baseline for f37e5e1.** These captures and results precede the automatic reports and consolidated economy. The original trial used separate Gatherer and Farmer roles, could accept a family and included discovery rewards. See [Task Progress](../../../Task%20Progress.md) for the current scope.

**17 December 2026** · Windows x64 · Unity 6000.6.9f1 · [Phase 14](../../../Task%20Progress.md#phase-14) · [Owner brief](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/f37e5e1823652a3ecef196a2b7b5d7c26fe870c1/Docs/M1B/PLAYTEST_CORRECTIONS.md) · [Playable source bdc2dfd](https://github.com/deanclifford1985-del/Age-of-Ascenion/commit/bdc2dfd97bedc65a039c30851c71b09d9e3772dc)

**All six openings produced eight people, a melee graduate and an archer without a missed meal.** The main competitive concern is the later start on the east bank. The first soldier took 30.6 to 38.8 seconds longer there. The [entrance experiment](#opening-results) isolates one contributor.

[![An eight-person settlement with farms, storage and military facilities](Gameplay/Settlement.png)](Gameplay/Settlement.png)

[Scout search](Gameplay/Exploration.png) · [Cleared site](Gameplay/ClearedCottage.png) · [Welcome](Gameplay/Welcome.png) · [New resident](Gameplay/Newcomer.png) · [Both drills](Gameplay/Drills.png) · [Ultrawide](Gameplay/Wide.png) · [All captures](Gameplay)

## Windows playtest

Run `Builds/Crownmere-Playtest/Windows/Age of Ascension/Age of Ascension.exe` in the active development checkout. The earlier Crownmere-UI folder still launches its own older build. To copy the new game, extract the entire `Builds/Crownmere-Playtest/Age-of-Ascension-Crownmere-Windows-x64.zip` into a fresh location. Keep the DLLs and data folders beside the executable. Use `Direct3D 11.cmd` for the fallback renderer.

- **Standard game.** Start with five idle people. Pause with **P**, select people through the roster or in the world and assign two Lumber workers, a Gatherer, a Builder and a Scout. A [right-click](Gameplay/Context.png) on terrain or the minimap gives Scout objectives. Left-clicking the minimap still moves the camera. Use **Scouts** to review work and decisions. Visit **Build** for projects and **Training** for courses.
- **Review.** Open `Builds/Crownmere-Playtest/Review/Compare.html` locally. Use the arrows to step through gameplay and open **Opening results** to compare both banks. With a Git LFS checkout, [index.html](index.html) works offline beside Gameplay and Evidence. Original PNGs are linked at full resolution.
- **Saves.** The new slot is Crownmere-v3. Older saves are read through a fallback. No owner save was used as test input. The extra scenario launchers have separate slots. The [launch guide](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/bdc2dfd97bedc65a039c30851c71b09d9e3772dc/Tools/SettlementChecks/PLAY.txt) covers controls, portraits, display scale, reset and backup files.
- **Trials.** Copy [Crownmere-trials.example.json](../../../Tools/SettlementChecks/Crownmere-trials.example.json) beside the executable as `Crownmere-trials.json`. Edit values and start a new match. Existing saves keep their own rules. An invalid override shows a notice and falls back to defaults. [Partial and invalid file checks](Evidence/Configuration.txt) used a scratch build with the same settings loader.

The ZIP and extracted game live on the Windows development machine. The repository contains the build source, reproduction tools and review files.

## Opening results

[Full results](Evidence/Openings.csv) · [Time series and decisions](Evidence/Trace.csv) · [Per-person downtime](Evidence/Downtime.csv) · [Policy code](../../../Assets/LivingSettlement/Editor/QAOpenings.cs)

Six **observed simulation runs** on seed 12, under fog, with a fixed displacement for the first Scout search. The planner used the regular role, blueprint, discovery and training commands. It reviewed decisions once a second and considered the next building every five seconds. Each 600-second run used 6,000 simulation ticks. Each was repeated with reloads at 73.1, 256.7, 300.0 and 474.9 seconds. All six replay snapshots matched the uninterrupted final states, for 72,000 ticks across the twelve runs. This tests reproducibility on one map. A human player's timing and decisions will vary.

- **Balanced** started with two Lumber workers and a Builder. A Shed, Cottage and Granary preceded the Range. The first graduate was an archer.
- **Aggressive** used three Lumber workers until 24 wood arrived, then moved the third to Builder. Training Grounds came before the Range. A melee graduate arrived first. The Excavation Site was still outstanding at the ten-minute cutoff.
- **Conservative** opened storage and a Farm ahead of the Cottage. It required an extra minute of food coverage before admission and two minutes of rations for enrollment. An archer graduated first.

### Elapsed seconds

Food means the first deposit. The first tree and first bush count at the final cut or pick. Trio means all three opening bushes are empty. The first resident is the group’s successful admission. Soldier time includes construction, travel and the full drill.

| Bank | Opening | Food | Tree | Bush | Trio | Resident | Soldier |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |
| West | Balanced | 9.6 | 32.9 | 55.5 | 140.3 | 101.0 | 235.0 |
| West | Aggressive | 9.6 | 32.9 | 55.5 | 154.9 | 101.0 | 198.4 |
| West | Conservative | 9.6 | 32.9 | 55.5 | 130.4 | 197.0 | 352.2 |
| East | Balanced | 11.6 | 40.0 | 73.2 | 180.5 | 158.0 | 265.6 |
| East | Aggressive | 11.6 | 40.0 | 73.1 | 238.1 | 162.0 | 236.7 |
| East | Conservative | 11.6 | 40.0 | 73.2 | 159.8 | 225.0 | 391.0 |

### Inventory at ten minutes

No pantry reached zero. Everyone was housed. Wood excludes reserves, which were zero in all six final states. Gold includes discoveries and mined gold. Civilian downtime includes idle time, waiting, decisions, unloading and interrupted movement, divided by all living civilian seconds. The total includes time with a player decision open.

| Bank | Opening | People | Missed | Food | Wood | Stone | Gold | Buildings | Downtime % |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| West | Balanced | 8 | 0 | 267 | 138 | 144 | 166 | 7 | 14.58 |
| West | Aggressive | 8 | 0 | 236 | 92 | 144 | 210 | 6 | 14.71 |
| West | Conservative | 8 | 0 | 290 | 138 | 144 | 150 | 7 | 18.39 |
| East | Balanced | 8 | 0 | 222 | 82 | 144 | 150 | 7 | 15.33 |
| East | Aggressive | 8 | 0 | 163 | 44 | 144 | 202 | 6 | 14.75 |
| East | Conservative | 8 | 0 | 286 | 98 | 144 | 142 | 7 | 17.26 |

**Interpretation.** The aggressive plan produced the first graduate soonest on each side. In the east it finished with just 44 free wood and 163 food. Conservative play left 286 food and 98 wood there, with a 154.3-second delay to the first graduate compared with aggressive play. These are single-seed trade-offs.

**Separate experiment.** Mirroring just the east camp entrance from (138, 77) to (138, 81) in a disposable simulation reduced its first food time to 9.6 seconds. The balanced welcome went from 158 to 101 seconds and first graduation from 265.6 to 243.4. The east side still trained later. [Experimental rows](Evidence/Experiment-EastDoor.csv) are excluded from the table above. Review camp access, travel distances and first-player observations before changing the playable map or permanent prices.

## Scouts and discoveries

The [old build](Evidence/Baseline.txt) let the Scout see the chest at (153, 61) and crypt at (34, 135) from either bank, then finish ten minutes with no offer for either. The west Scout first saw them at ticks 3,339 and 364. Both banks could reach 11 population with only five people on the roster.

The [same-site replay](Evidence/EncounterReplay.csv) preserves the real map coordinates. Both sites produced decisions in all eight combinations of west/east, free exploration/directed searches and one/four simulation ticks per decision update. The [driver](Evidence/EncounterReplay.cs) reloaded at 140 and 320 seconds, checked interaction distance, chose explicitly and attempted a second claim. Guarded entries are recorded separately. The four search centers are fixed test inputs. Scouts do not read hidden encounter data to choose a destination.

- [Visit or sweep](Gameplay/Context.png) with a selected Scout or leave the request pending. A [second Scout](Gameplay/Exploration.png) can share the search. The radius-26 coverage test reached all 2,121 cells in 55.3 seconds west and 65.5 east. The in-game menu offers radii 12, 24 and 40.
- A [blocked pair](Evidence/Retry-Regression.txt) used to alternate claims endlessly. The original captured failure recorded 160 plans with one claim still active. The fixed test stopped with three failures, zero claims and 22 plans, and finished after explicit retry when the route reopened. [Additional blocked cases](Evidence/Blocked-Scouts.txt) exercise loss and reassignment.
- Safe encounters are approached in free exploration. A marked chest opens its [choice](Gameplay/Choice-Chest.png) in range. A [crypt](Gameplay/Choice-Crypt.png) still requires the player to authorize use of a key. Simultaneous offers, Later, reloading and answering out of order have dedicated [regressions](../../../Assets/LivingSettlement/Editor/QAOrders.cs).
- Intelligence and proficiency expand route evaluation within known terrain. In the 120-second west test at Intelligence 84, Scout skill 75 uncovered 7,948 new cells against 7,508 for skill 0. The same pairing in the east uncovered 151 fewer cells with higher skill. [Route trials](Evidence/RouteComparison.csv) compare alternatives. The selected factors are the row beginning 64, 230, 0, 0. Better route evaluation does not guarantee more visible cells at every cutoff.

## Resources and clearing

The old opening showed one bush and no felled trees in the first minute. Trees did run out later, so the original symptoms alone could not establish why individual models remained. The replacement tests track the actual node, both render paths, the ground mark, colliders, travel cost, cargo and the proposed plot together.

| West tree 13 at (14, 77) | Tick | Wood on tree | Wood in transit | Travel cost | Tree blockers |
| --- | ---: | ---: | ---: | ---: | ---: |
| [Standing](Gameplay/Tree-Standing-Near.png) | 0 | 24 | 0 | 0, blocked | 1 |
| [First cut](Gameplay/Tree-PartCut-Near.png) | 72 | 16 | 8 | 0, blocked | 1 |
| [Felled](Gameplay/Tree-Felled-Near.png) | 329 | 0 | 8 | 12, open | 0 |
| [Reloaded](Gameplay/Tree-Reload-Near.png) | 329 | 0 | 8 | 12, open | 0 |

[West](Evidence/Felling-West.csv) · [East](Evidence/Felling-East.csv) · [Ultrawide](Evidence/Felling-Wide.csv)

The other tracked tree was east ID 0 at (146, 83), exhausted at tick 399. Each recorded state was sampled at zoom sizes 1.8, 4.5, 9, 13.99, 14, 20 and 103. At exhaustion both the detailed model and distant instance were absent. The ground mark dropped from 236 to 0, with zero residual colliders. Each [Cottage](Gameplay/ClearedCottage.png) needed the tree cut, the footprint, doorway and access checked again, sufficient wood and real Builder work. In the controlled clearing test they opened after 60.0 and 63.7 seconds respectively.

Each new map has twelve three-bush patches with one trio known at each opening. The starting trio yielded 3 × 48 food. In an exhaustion test the Gatherer waited at 144 delivered, then resumed without a role change after new observations. The total reached 152 at 198.4 seconds west and 264.9 east. Fish and deer enter shared knowledge but do not unlock civilian jobs. Old saves retain their historical node layout and depletion.

### Delivery comparisons

[Controlled measurements](Evidence/Checks.txt) include physical pickup, travel and deposit. The Granary test compares the same number of loads. The timber test holds duration fixed with construction outside the window.

| Trial | Camp only | Local store |
| --- | ---: | ---: |
| West food, 12 loads and 96 units | 6.50 loaded steps, 3.35 s per trip | 0.58 steps, 0.29 s |
| East food, 12 loads and 96 units | 10.50 loaded steps, 5.35 s per trip | 1.50 steps, 0.85 s |
| West wood, two workers, 180 s | 200 delivered, 25 trips | 368 delivered, 46 trips |
| West wood per minute | 66.67 | 122.67 |
| West loaded tiles per timber trip | 10.84 | 3.87 |
| East wood per minute | 53.33 | 85.33 |
| East loaded tiles per timber trip | 14.55 | 7.19 |

The [eight-site comparison](Evidence/Balance/Throughput.csv) places the west Shed at (14, 81) and its counterpart at (146, 79) for these rows. [Including the 24-wood cost](Evidence/Balance/Investment.csv), the better two sites per bank left 104 to 392 additional wood at ten minutes. The other four locations each left 24 less than the matched control. Storage placement matters. The [separate Scout comparison](Evidence/Balance/Scouts.csv) observed zero simultaneous duplicate destination ticks for the ordinary pair on either bank. Over 180 seconds that pair uncovered 19,269 cells west and 16,131 east.

[Granary](Gameplay/Built-Granary.png) deliveries accept berries and grain. [Farm](Gameplay/Ripe.png) checks covered fertility, an exclusive field, planting, growth, repeated harvesting, delivery and field loss. The [Excavation Site](Gameplay/Preview-Excavation.png) accepts stone and gold. [Miner](Gameplay/Miner.png) priorities are Auto, Stone and Gold. In a reduced-yield test, four loads provided 15 stone and 13 gold for 56 Miner XP. Switching profession and losing the destination preserved the cargo. Treasury gold increased once on delivery.

## People and training

[Food and capacity](../../../Docs/M1B/POPULATION.md) · [Service](../../../Docs/M1B/SERVICE.md) · [Career rules](../../../Docs/M1B/ASCENSION_RULES.md) · [Default settings](../../../Assets/LivingSettlement/Core/PlaytestSettings.cs)

The values are provisional. A new campsite supplies five beds and eight portions. A solo Gatherer delivered after 9.4 seconds west and 11.4 east. Starting at zero missed two portions before delivery on each bank. Starting at eight missed none. An idle population still consumes food. No starvation death rule was introduced.

| Building | Wood | Effect or unlock |
| --- | ---: | --- |
| Lumber Shed | 24 | Timber delivery |
| B09 Granary | 60 | Food delivery |
| B11 Excavation Site | 90 | Stone and gold delivery, no mineral prerequisite |
| B08 Farm | 120 | Fertile ground, Farmer required for production |
| B17 Cottage | 80 | Three more beds on completion |
| B19 Training Grounds | 140 | Requires a finished Cottage, trains melee |
| B21 Archery Range | 140 | Requires a finished Cottage and Shed, trains archers independently |

**Construction total** · 654 wood for one of each. Two courses cost another 80, for 734. A blueprint can reserve available wood at placement. Underfunded projects wait. Completion spends the reservation. Cancellation returns unspent wood once. Removing a completed building cannot refund the construction cost.

The [first offer](Gameplay/Family.png) requires 60 food and eight beds. **Welcome** pays 36 for three arrivals, leaving at least 24 for one minute of demand. Later, refusal and failed admission spend nothing. No gold is involved. Losing a Cottage blocks additional admission while existing residents stay. [Four original V2 fixtures](Evidence/Legacy.txt) moved from five roster entries to eight or eleven while keeping the same population, food, removed trees and in-transit wood. Previously welcomed people join without a second bill.

[West training](Evidence/Training-West.csv) · [East training](Evidence/Training-East.csv) · [Wide training](Evidence/Training-Wide.csv)

Each course holds 40 wood. A trainee finishes delivery, walks to a free drill position, then trains for 400 ticks. In the east input trial, person 6 was carrying eight units when enrolled. Person 8 graduated at tick 4,807 while person 6 was still hauling. The latter started drilling at 5,145 and graduated at 5,545. The first test expected both drills to overlap. The corrected check follows each person's real progress separately. The west run demonstrates [concurrent training](Gameplay/Drills.png). Cancellation, facility loss, return to work and mid-course reload preserve the underlying person and earned career history.

## Verification

**Runtime and checkout.** Development branch `m1b-role-based-settlers` includes design [f37e5e1](https://github.com/deanclifford1985-del/Age-of-Ascenion/commit/f37e5e1823652a3ecef196a2b7b5d7c26fe870c1). [272cabd](https://github.com/deanclifford1985-del/Age-of-Ascenion/commit/272cabd25a158881fa1b3a7eb5f05a3a9c77d226) covers Scout objectives through berry clusters. [bdc2dfd](https://github.com/deanclifford1985-del/Age-of-Ascenion/commit/bdc2dfd97bedc65a039c30851c71b09d9e3772dc) adds the settlement expansion, training, HUD and checks. The evidence in this folder describes that source snapshot.

The Windows player was built from a separate extraction of that exact commit. The original project, its Editor session, prior builds and main were preserved. The isolated source ZIP includes 1,480 files, including 586 materialized Git LFS objects. The package build contains the living settlement and Unit Showcase scenes. The ordinary launch needs no test, training or other gameplay flag.

| Check | Result | Evidence |
| --- | --- | --- |
| Unity Edit Mode | 21 passed, zero failed or skipped | [Per-test results](Evidence/Unity.txt) |
| Settlement rules | 367 passed, zero failed | [Checks and measurements](Evidence/Checks.txt) |
| 20-minute run | 200 inventory audits, 108 reassignments, 24 blueprints, 20 completions, 20 cancellations or removals, 15 reloads and 6 choices | [Endurance test](../../../Assets/LivingSettlement/Editor/QALongRun.cs) |
| Windows x64 | Build succeeded, zero build errors and warnings. All 197 files in both extractions matched SHA-256. | [Build summary](Evidence/Windows/BuildSummary.txt) · [Package](Evidence/Windows/Package.txt) · [File hashes](Evidence/Windows/Files.csv) |
| Ordinary startup | Unity window loaded from the verified test copy. It stayed open for another 12 seconds, accepted a normal close request and exited with code 0. | [Launch log](Evidence/Windows/Standard.txt) |
| Packaged game at 4× | Both graphics APIs reached 100 seconds with 176 wood delivered, 152 free, 55 food, a completed Shed, 6,594 new cells, one decision and a restored snapshot. | [DX12 log](Evidence/Windows/DX12/Gameplay.txt) · [DX11 log](Evidence/Windows/DX11/Gameplay.txt) · [Game camera](Gameplay/Player-DX12.png) |
| Packaged game at 1× | Both reached 55.1 seconds with 72 wood delivered, 35 food, a finished Shed and 3,742 new tiles. Each of the 12 input events changed state on the following frame. | [DX12 input](Evidence/Windows/DX12/Input.csv) · [DX11 input](Evidence/Windows/DX11/Input.csv) · [Timing check](Evidence/Windows/Timing.txt) |
| Windows interaction replays | 115 checks passed at each of 720p east, 1080p west and 3440 × 1440 west. Placement, admission, every new resident, drills, forced reloads, choices and reset used settlement controls. | [720p](Evidence/Results-East.txt) · [1080p](Evidence/Results-West.txt) · [Ultrawide](Evidence/Results-Wide.txt) |
| Additional interface replay | 110 passes, including keyboard input, camera, selection, control blocking and menu behavior | [Actions](Evidence/HUD-Interactions.txt) |
| Display matrix | 160 views over 1280 × 720, 1920 × 1080, 2560 × 1440 and 3440 × 1440 at 85%, 90%, 100% and 110%. Minimum measured text 14 pixels, zero shortened labels, overflows or intersections in the matrix. | [Matrix](Evidence/Readability.csv) · [Camera poses](Evidence/Camera.csv) · [Panel bounds](Evidence/Panels.csv) |
| M1A sandbox | 12 maps, 62 exploration checks, 12 Crownmere routes, 11 controls and 7 HUD checks passed | [Play Mode](Evidence/M1A/Results.txt) · [Maps](Evidence/M1A/Catalog.csv) · [Fog and discovery](Evidence/M1A/Exploration.txt) · [Crossings](Evidence/M1A/Crownmere.txt) · [Controls](Evidence/M1A/Controls.txt) · [HUD](Evidence/M1A/HUD.txt) |

### Reading the screenshots

The [42 original views](Evidence/Captures.csv) came from Windows players compiled with the [input and capture tools](../../../Tools/SettlementChecks/HUD.md) in a disposable project. They render the Unity game, live controls, fog and camera. The test controls can pause, position the camera, advance the simulation and use isolated saves. The tools are excluded from the delivered player. The [two additional frames](Evidence/Windows/Captures.csv) are direct game-camera renders from the verified ZIP on [Direct3D 12](Gameplay/Player-DX12.png) and [Direct3D 11](Gameplay/Player-DX11.png), without HUD overlays.

The [selected person](Gameplay/Newcomer.png) uses live scores and a level badge. The test sampled the thin clockwise yellow ring at 32 of 100 XP. All 100 angular samples agreed. Hover and keyboard [attribute descriptions](Gameplay/Attribute.png), [career details](Gameplay/Career.png), the role row and deselection were checked separately. [720p](Gameplay/East-720.png) and [ultrawide](Gameplay/Wide.png) show the eight-person game. The [1440p frame](Gameplay/Layout-1440.png) uses the saved comparison position. Scaling did not alter camera zoom.

### Performance and diagnostics

Windows 11, i7-11800H, RTX 3070 Laptop GPU, driver 32.0.16.1060. These are 95th-percentile wall intervals in milliseconds at 1×. The harness submitted the camera to a 1920 × 1080 render target with overlays hidden and vertical sync disabled. The numbers describe this render workload. They cannot establish foreground input latency, full-screen performance or sustained 60 fps.

| Backend | Normal | Near | Maximum | Delivery | Frames |
| --- | ---: | ---: | ---: | ---: | ---: |
| [Direct3D 12](Evidence/Windows/DX12/Summary.csv) | 19.181 | 22.500 | 25.078 | 23.402 | 3,662 |
| [Direct3D 11](Evidence/Windows/DX11/Summary.csv) | 10.245 | 10.405 | 24.312 | 25.526 | 6,407 |

[Raw DX12 frames](Evidence/Windows/DX12/Frames.csv) · [Raw DX11 frames](Evidence/Windows/DX11/Frames.csv)

The first pause took 68.55 ms on DX12 and 106.06 ms on DX11 despite taking just one frame. Maximum zoom and delivery exceeded the 16.67 ms frame budget in both trials. DX12 repeated `0x80004002` when querying its info queue. DX11 ran without that message. Both produced valid frames and exited with code 0. Compare the same sequence on another PC before making a renderer decision.

Unity logged an unavailable licensing access token at batch startup. Tests and builds still completed. The separate M1A run required adjusting the hidden Game view and keeping the fixture from recompiling mid-run. Earlier attempts missed the minimap or toolbar clicks. Replaying with the measured target rectangle at 0.85 scale hit (80, 80) exactly and preserved fog. Only the disposable test wrapper changed. Its archived helpers produced unused-local-function warnings. Neither the wrapper nor those warnings were part of the player build.
