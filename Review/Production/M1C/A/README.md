# Checkpoint A · Intelligent Settlers

[Task Progress](../../../../Task%20Progress.md) · [Player guide](../../../../Tools/SettlementChecks/PLAY.txt) · [Source cea7627](https://github.com/deanclifford1985-del/Age-of-Ascenion/commit/cea76276b3eadb072b5a10f0de12c5b51e8f6234) · [Windows build summary](Evidence/BuildSummary.txt) · [Archive and launch check](Evidence/Package.txt)

## Windows playtest

Launch `Builds/Crownmere-M1C-A/Windows/Age of Ascension/Age of Ascension.exe` on the development PC. To move the build, extract the entire `Age-of-Ascension-M1C-A-Intelligent-Settlers.zip` from the same checkpoint directory. Keep the libraries and data directory with the executable. The local archive is separate from the GitHub evidence.

SHA-256 `b6512fbfdf7518e33596153e3fd9830953a95de24ad6ddfe70810ae0ef31c1f4`

Unity 6000.6.9f1 compiled the two existing scenes in a project copy at `Builds/P15Lab`. The [source comparison](Evidence/ACheckInputs.txt) checks file content after restoring the build inputs in that copy. The Editor had serialized [importer whitespace and two rendering settings files](Evidence/AAfterEditor.txt) including pipeline shader filtering. Those generated edits stayed in the test copy. The packaged files matched the [individual SHA-256 entries](Evidence/ArchiveSHA256A.csv) in both extracts. A standard launch on the isolated copy remained responsive for twelve seconds and shut down normally.

The [Unity test names and M1A results](Evidence/Unity.txt), [simulation assertions](Evidence/AChecks.txt) and [Windows player logs](Evidence/Player.txt) cover different paths and share test cases. The input tests use Unity input events on an isolated copy with separate test files. The captures are [unaltered PNGs](Evidence/Captures.csv) from that live camera and canvas. A Direct3D 12 diagnostic about the info queue appeared during startup on this machine. The player still rendered and exited successfully.

## Try the controls

Select people with a box or Shift + click. Ctrl + click matches a type. Double-click matches visible units. Store a group with Ctrl + 1, press 1 to recall it and press twice to center. Right-click the ground or minimap. Shift adds orders. S stops and H holds position. Choose Resume work to release a hold. Use L for labels. Select a Scout and choose Explore Area before clicking the center. See [all controls](../../../../Docs/M1B/SYSTEMS.md) and [how workers choose](../../../../Docs/M1C/INTELLIGENCE.md).

| Live player | Selection and orders | Autonomy | Inspect a person |
| --- | --- | --- | --- |
| [West · 720p · Direct3D 12](Evidence/West720.txt) | [Opening](Gameplay/West720-Opening.png) · [Group](Gameplay/West720-Formation.png) | [Scout](Gameplay/West720-Scout.png) · [Work](Gameplay/West720-Productive.png) | [Current Thought](Gameplay/West720-CurrentThought.png) |
| [East · 1080p · Direct3D 11](Evidence/East1080.txt) | [Opening](Gameplay/East1080-Opening.png) · [Group](Gameplay/East1080-Formation.png) | [Scout](Gameplay/East1080-Scout.png) · [Work](Gameplay/East1080-Productive.png) | [Current Thought](Gameplay/East1080-CurrentThought.png) |

The Windows checks passed 40 assertions per bank, including all four interface scales. The existing [Campfire run](Evidence/Campfire.txt) passed 64 through [Keep](Gameplay/Campfire-KeepSettlement.png). The campaign writes to Crownmere-v8 and searches earlier slots if the current save is absent. All 54 original V7 openings loaded in the new simulation. Each was saved to a disposable slot, reloaded through Menu and compared with the migrated state before and after 150 ticks. [West](Evidence/MigrationWest.txt) and [East](Evidence/MigrationEast.txt) each passed 81 checks. This tests deterministic continuation under the new rules. The new planning logic can change future choices relative to Phase 15.

All 36 EditMode tests and 970 extended simulation assertions passed. See [orders](Evidence/Control.txt), [planning](Evidence/Utility.txt) and [population replays](Evidence/Scale.txt).

## Population measurement

[Rendered dataset](Evidence/Performance.csv) · [System](Evidence/Machine.txt) · [Delays](Evidence/Delays.txt) · [Method and settings](../../../../Docs/M1C/INTELLIGENCE.md#reproduce-the-checks)

The Windows player sampled 200 rendered frames per size after warmup with one simulation tick per frame. The GPU was an RTX 3070 Laptop at 1920 × 1080. Path time is total CPU time in searches over 20 simulated seconds, included in the simulation timing. Memory is Unity's allocation at the end. The command column measures submission for five people. See the CSV for worst times, search counts, cell visits, managed memory and delivery receipts.

| Residents | Tick ms | Mean frame ms | 95th percentile ms | Path ms | Decisions/s | MiB | Command ms | Delays ≥5s |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| [50](Gameplay/Profile-Residents-50.png) | 0.480 | 7.20 | 12.62 | 30.75 | 3.20 | 227.83 | 6.678 | 0 |
| [100](Gameplay/Profile-Residents-100.png) | 0.556 | 6.86 | 13.08 | 29.19 | 5.85 | 304.66 | 3.199 | 0 |
| [250](Gameplay/Profile-Residents-250.png) | 1.555 | 12.91 | 20.50 | 34.99 | 13.15 | 318.38 | 2.314 | 2 |
| [500](Gameplay/Profile-Residents-500.png) | 3.970 | 21.28 | 32.65 | 60.99 | 23.80 | 345.49 | 4.306 | 20 |

At 500 the mean frame time fell from [45.44 ms in an earlier candidate](Evidence/Before.csv) to 21.28 ms after grouping distant profession markers and staggering pose updates. These are single samples on one machine. The deliberate one-door test still backed up at 250 and 500. All long delays were waiting to unload. Extra local stores are useful. The runs found no stalled routes and matched the next 30 ticks after reload at every size. This is a stress test of a timber-heavy settlement, separate from the ten-minute economic openings.
