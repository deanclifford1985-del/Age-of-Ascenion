# Windows gameplay regression

Crownmere · 17 December 2026 · [Opening trials](../Openings/README.md) · [Windows release](../../README.md)

**1,083 assertions passed** across fifteen runs of the Windows test player. These include repeats at different resolutions and banks. The sixteenth run checked layout. The instrumented player used the final simulation after the [timing fixes](../Determinism/README.md). Verification of the distributed ZIP uses [separate logs](../../README.md#verification).

| Scenario | Runs | Passed |
|---|---|---:|
| Five founders, Scout orders, building, depletion, admissions, training and saves | [West 1080p](StandardWest.txt) · [East 720p](StandardEast.txt) · [West ultrawide](Wide.txt) | 483 |
| Profession assignments, locks and cargo | [West](CommitmentWest.txt) · [East](CommitmentEast.txt) | 68 |
| Training preview, graduation, reclassification and reload | [West 720p](Career720.txt) · [East 1080p](Career1080.txt) | 80 |
| Paid intake and the Builder’s Keep upgrade | [West](UpgradeWest.txt) · [East](UpgradeEast.txt) | 86 |
| Watchtower construction, sight and removal | [West](TowerWest.txt) · [East](TowerEast.txt) | 26 |
| Queued Scout Reports, returning to a choice and pause state | [West](ReportWest.txt) · [East](ReportEast.txt) | 70 |
| Roster, HUD, hotkeys, placement, menus and persistence | [720p](Keys720.txt) · [1080p](Keys1080.txt) | 270 |

The [west](StandardWestFelling.csv) and [east](StandardEastFelling.csv) tree records follow actual removal. Training records for [west](StandardWestTraining.csv) and [east](StandardEastTraining.csv) cover melee and archery. Each interaction log contains one extra informational line about restoration. Only rows beginning with PASS count.

## Display

Each of 13 views ran at 85%, 90%, 100% and 110% at 1280 × 720, 1920 × 1080, 2560 × 1440 and 3440 × 1440. The [208 measurements](Readability.csv) found zero shortened, overflowing or intersecting labels across 9,756 checks. The smallest measured text was 14 pixels. [Panels](Panels.csv) and [camera settings](Camera.csv) record the test conditions. The [earlier menu correction](../Regression/README.md#display-regression) held.

## Captures

| Stage | Original Windows frames |
|---|---|
| First assignments | [Five founders](Start.png) · [Right-click job](ProposedJob.png) · [Ultrawide](3440x1440-90.png) |
| Land and exploration | [Cleared Cottage site](ClearedCottage.png) · [Crypt report](Report-Crypt.png) · [Watchtower](Tower-Finished.png) |
| Settlement | [Confirm recruitment](Camp-Confirm.png) · [Completed Keep](Keep-Finished.png) |
| Service | [Course preview](PaidPreview.png) · [Two trainees](Drills.png) · [Permanent service](Settlement.png) |

These are actual gameplay frames. Focused scenarios can supply stock, position encounters or start with commitments already served. Their stocks and clocks do not describe the [unassisted openings](../Openings/README.md). The packaged player runs without the instrumented scenario scripts. Independent player feedback and a second PC still require separate evidence.
