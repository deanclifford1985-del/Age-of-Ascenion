# Checkpoint B · Industrial Economy

[Task Progress](../../../../Task%20Progress.md) · [Player guide](../../../../Tools/SettlementChecks/PLAY.txt) · [Source edd6701](https://github.com/deanclifford1985-del/Age-of-Ascenion/commit/edd670175235d2416bf28ab30f61725454350748) · [Windows build summary](Evidence/BuildSummary.txt) · [Archive and launch check](Evidence/Package.txt)

## Windows playtest

Launch `Builds/Crownmere-M1C-B/Windows/Age of Ascension/Age of Ascension.exe` on the development PC. To move the build, extract the entire `Age-of-Ascension-M1C-B-Industrial-Economy.zip` from the same checkpoint directory. Keep the libraries and data directory with the executable. The local archive is separate from the GitHub evidence.

SHA-256 `18252693b20578f439b20cbf6e630d917a911c4fefdbb5435c7f66a9f421aa4a`

Unity 6000.6.9f1 compiled the two existing scenes in a project copy at `Builds/P15Lab`. The [source comparison](Evidence/BCheckInputs.txt) checks file content after restoring the build inputs in that copy. The Editor had serialized [importer whitespace and two rendering settings files](Evidence/BAfterEditor.txt) including pipeline shader filtering. Those generated edits stayed in the test copy. The packaged files matched the [individual SHA-256 entries](Evidence/ArchiveSHA256B.csv) in both extracts. A standard launch on the isolated copy remained responsive for twelve seconds and shut down normally.

The [Unity test names and M1A results](Evidence/Unity.txt), [simulation assertions](Evidence/BChecks.txt) and [Windows player logs](Evidence/Player.txt) cover different paths and share test cases. The input tests use Unity input events on an isolated copy with separate test files. The captures are [unaltered PNGs](Evidence/Captures.csv) from that live camera and canvas. A Direct3D 12 diagnostic about the info queue appeared during startup on this machine. The player still rendered and exited successfully.

## From five founders to the first sword

Open **Build → Workshops** for the four functional buildings. B23 stays reserved for siege production. Select a settler and right-click a workshop to assign an Artisan. Press **I** for research, refining, production and distribution. **Armory Practice.cmd** starts at the first sword with two Artisans and three graduates. **P** resumes time. Reset reopens the exercise. The [industry guide](../../../../Docs/M1C/INDUSTRY.md) lists input costs, timing and the return policy.

| Gameplay | 1280 × 720 · west | 1920 × 1080 · east |
| --- | --- | --- |
| Workshop catalog | [West](Gameplay/West720-Workshops.png) | [East](Gameplay/East1080-Workshops.png) |
| Research and refining | [West](Gameplay/West720-Study.png) | [East](Gameplay/East1080-Study.png) |
| Bench reservations | [West](Gameplay/West720-Orders.png) | [East](Gameplay/East1080-Orders.png) |
| Artisan techniques | [West](Gameplay/West720-Techniques.png) | [East](Gameplay/East1080-Techniques.png) |
| Completed settlement | [West](Gameplay/West720-District.png) | [East](Gameplay/East1080-District.png) |
| Army priority | [West](Gameplay/West720-Priority.png) | [East](Gameplay/East1080-Priority.png) |
| Production and demand | [West](Gameplay/West720-Supply.png) | [East](Gameplay/East1080-Supply.png) |
| Manual transfer | [West](Gameplay/West720-Issue.png) | [East](Gameplay/East1080-Issue.png) |
| Graduate’s record | [West](Gameplay/West720-Veteran.png) | [East](Gameplay/East1080-Veteran.png) |

## Scarcity tests

| Controlled comparison | Measured outcome |
| --- | --- |
| Bronze unlocked before forging | All 100 basic Swordsmen kept their starting weapon bonus of zero |
| Three Bronze Swords among 100 | 3 upgraded and 97 basic, +9 Attack combined |
| Five among four groups of five, balanced | 2 / 1 / 1 / 1 |
| Same stock, group 3 first | 0 / 0 / 5 / 0 |
| Sixteen upgrades across four equipment types | 55 Metal consumed, 1 left, all 20 basic and improved pieces accounted for |

The [100 and 20 tests](Evidence/Distribution.txt) use a controlled barracks roster and normal craft work. Soldiers were supplied for those two benchmarks. The [tier test](Evidence/Tiers.txt) starts with basic gear and checks each item independently after reload. It also fills 32 order slots, refuses the next order, refunds the 32 once each, then uses those resources. A second Blacksmith finishes the same interrupted commission when the first building is removed. [Manufacturing](Evidence/Manufacturing.txt) also covers losing the only workshop or Armory, a mid-job Hold and six inconsistent receipts. The casualty test marks a person fallen and exercises the equipment loss path. Live casualties arrive in Checkpoint C.

## Playthrough results

[West at 720p](Evidence/West720.txt) and [east at 1080p](Evidence/East1080.txt) each begin at 40 Food with no Wood, Stone or Metal. Input events select roles, recruit, place buildings, sort by skill, fund jobs, save a partial commission, train the same people and transfer a sword. The exact same queue and ownership survive **Menu → Save → Load**. All four scales exercise the Armory, the specializations and the soldier's record. Screenshots use 90%.

The first run with a single Harvester ran out of Food. A second Harvester alone still exhausted nearby wild food. The final opening uses a Farm, an adjacent Granary, a second Harvester after the first commitment and 175 Food before ordering five residents. No starting inventory, commitment or price was changed. The validation loop advances fixed ticks while deferring optional discoveries. Timings are simulation time.

The first Windows pass revealed that the Scout log and workshops shared a cancellation action. The Armory now dispatches its own action and checks both the returned materials and the unchanged marker list. An 85% pass exposed truncated captions in the population display, distribution help, crop label, equipment and service record. Those captions were shortened and rechecked with the 14-pixel minimum.

| Trial | First sword ready to order | Food | Wood | Stone | Metal | Missed food | After manual issue | Gear pieces |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| West | 23:53.4 | 272 | 102 | 212 | 4 | 0 | 24:32.0 | 9 |
| East | 24:03.7 | 339 | 102 | 212 | 4 | 0 | 24:40.0 | 9 |

The shipped Armory-Practice.json matches the west playthrough at its first commission. It is a played V9 campaign, isolated from personal campaigns.

## Regression and migration

- [Campfire](Evidence/Campfire.txt) rechecks the opening, payments, queue, new residents, housing, automatic orders, upgrade, save and reset.
- [Intelligent Settlers](Evidence/Settlers.txt) covers movement, group controls, scouting and Current Thought. [Armory practice](Evidence/Practice.txt) starts from a played settlement with no new funding, makes one upgrade, saves, reloads and resets.
- [West](Evidence/MigrationWest.txt) and [east](Evidence/MigrationEast.txt) load 54 real V7 campaigns, all combinations of opening, trial settings and 10/20/30 minutes. Every migrated state passes the in-game load and 150 further ticks of comparison.
- [Prior west](Evidence/PriorWest.txt) and [prior east](Evidence/PriorEast.txt) open Checkpoint A files directly in the current menu. The new slot survives a second load and 150 ticks. The original file is compared again to ensure it was left intact.
- [Real-time loop](Evidence/LegacyLoop.txt) repeats the five-founder start, deliveries, shed construction, exploration, choices and snapshot restoration.

## Population measurement

[Raw measurements](Evidence/Performance.csv) · [Machine](Evidence/Machine.txt) · [Long waits](Evidence/Delays.txt)

The Windows player rendered at 1920 × 1080 with Direct3D 12. Each row covers 200 measured frames and 200 fixed simulation ticks in a controlled population fixture. Tick cost measures elapsed simulation time per step. A frame also includes presentation and scheduling. Paths are cumulative wall time inside searches. The last column counts people with no measured progress for five seconds, excluding those in explicit Waiting. Verify the causes in the long-wait log. Other CPU work on the PC during this session makes cross-build frame comparisons sensitive to load.

| Residents | Tick ms | Mean frame ms | p95 frame ms | Path ms | Decisions/s | Unity allocated MiB | 5s delays |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 50 | 0.749 | 15.22 | 34.81 | 47.22 | 3.20 | 224.40 | 0 |
| 100 | 1.309 | 16.98 | 30.97 | 75.00 | 5.85 | 310.16 | 0 |
| 250 | 3.594 | 28.78 | 44.13 | 74.66 | 13.15 | 324.63 | 2 |
| 500 | 9.740 | 55.48 | 88.47 | 135.14 | 23.80 | 358.05 | 20 |

Every size includes 30 ticks of deterministic continuation followed by a measured five-person order. The simulation benchmark checks the command and replay separately from the rendered frames.

## Limits

- The large settlement has a single camp entrance. The measured delays were unloading queues, with 0, 0, 2, 20 residents delayed at the four sizes. Multiple depots can reduce pressure. The 500-person view is a stress case.
- Initial recipes use one alloy from existing Stone. The full metallurgy chain, battlefield recovery and siege production remain future work. Artisan borrows the Builder outfit. The two new Grove workshop names are provisional. Basic weapons and armor are supplied at graduation.
- This checkpoint verifies industry and inventory. Live combat and field orders belong to First Blood. This PC is the only tested machine.
