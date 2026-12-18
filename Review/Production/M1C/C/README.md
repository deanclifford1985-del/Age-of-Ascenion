# Checkpoint C · First Blood

[Task Progress](../../../../Task%20Progress.md) · [Player guide](../../../../Tools/SettlementChecks/PLAY.txt) · [Source e13f362](https://github.com/deanclifford1985-del/Age-of-Ascenion/commit/e13f36284d77346c37508c759702aa5b5d04bfeb) · [Windows build summary](Evidence/BuildSummary.txt) · [Archive and launch check](Evidence/Package.txt)

## Windows playtest

Launch `Builds/Crownmere-M1C-C/Windows/Age of Ascension/Age of Ascension.exe` on the development PC. To move the build, extract the entire `Age-of-Ascension-M1C-C-First-Blood.zip` from the same checkpoint directory. Keep the libraries and data directory with the executable. The local archive is separate from the GitHub evidence.

SHA-256 `a7e70ba787a7fd98fdd11ae0eaa1dea51c02c1e71f1107206a77e53686d7c9d0`

Unity 6000.6.9f1 compiled the two existing scenes in a project copy at `Builds/P15Lab`. The [source comparison](Evidence/CCheckInputs.txt) checks file content after restoring the build inputs in that copy. The Editor had serialized [importer whitespace and two rendering settings files](Evidence/CAfterEditor.txt) including pipeline shader filtering. Those generated edits stayed in the test copy. The packaged files matched the [individual SHA-256 entries](Evidence/ArchiveSHA256C.csv) in both extracts. A standard launch on the isolated copy remained responsive for twelve seconds and shut down normally.

The [Unity test names and M1A results](Evidence/Unity.txt), [simulation assertions](Evidence/CChecks.txt) and [Windows player logs](Evidence/Player.txt) cover different paths and share test cases. The input tests use Unity input events on an isolated copy with separate test files. The captures are [unaltered PNGs](Evidence/Captures.csv) from that live camera and canvas. A Direct3D 12 diagnostic about the info queue appeared during startup on this machine. The player still rendered and exited successfully.

Open [Compare.html](Compare.html) from the local review folder for a side-by-side gallery of original captures. Choose a scene, switch banks or use the left and right arrow keys. Select an image to open the unscaled PNG. On GitHub use the linked frames below. The gallery is a separate offline viewer and contains no gameplay logic. All 32 PNGs loaded at their original dimensions across the 21 views in local browser checks at 1424 × 805 and 500 × 844.

## Try the crossing

In the same folder as the game, open **Crownmere Crossing.cmd** for the Crown, or **Crownmere Crossing Grove.cmd** for the Grove. The standard settlement **Menu** also offers both factions. The [launcher checks](Evidence/Launchers.txt) verify the shortcuts' arguments and both normal Windows starts. [Earlier builds](Evidence/EarlierReleases.txt) and the previous settlement slots remain separate.

Pause or start with **P**, pan to the keep with **C** and send a group using **A** then click. **O** opens the [Council of War](../../../../Docs/M1C/FIRST_BLOOD.md#council-of-war). Try **Capture**, use **Recommend**, then confirm the optional low-loyalty member or remove them. **R** opens the company. Watch for the withdrawal threshold, the death of an officer and the rally of survivors. Save before leaving a battle. Both factions share the local battle slot. Returning to the suspended town preserves the town and its camera.

The two battle runs passed **107 checks at 1280 × 720** and **107 at 1920 × 1080**. Each includes 47 sampled views. The principal panels were inspected at 85%, 90%, 100% and 110%. The diagnostics check a 14-pixel text floor, clipping, screen bounds and overlapping controls. A shot saved mid-flight, its 90-tick continuation, delegated orders, the result, a return to town and switching sides are checked through the player.

[Settlement menu](Gameplay/West720-Menu.png) · [Windows input, Crown](Evidence/West720.txt) · [Grove](Evidence/East1080.txt) · [Crown layouts](Evidence/Crown-HUD.txt) · [Grove layouts](Evidence/Grove-HUD.txt) · [Crown rigs](Evidence/Crown-Company.txt) · [Grove rigs](Evidence/Grove-Company.txt)

| Actual game view | Crown · 720p | Grove · 1080p |
| --- | --- | --- |
| Opening | [West](Gameplay/West720-Field.png) | [East](Gameplay/East1080-Field.png) |
| Service | [West](Gameplay/West720-Service.png) | [East](Gameplay/East1080-Service.png) |
| Promotion | [West](Gameplay/West720-Promotion.png) | [East](Gameplay/East1080-Promotion.png) |
| Council | [West](Gameplay/West720-Council.png) | [East](Gameplay/East1080-Council.png) |
| Escort | [West](Gameplay/West720-Escort.png) | [East](Gameplay/East1080-Escort.png) |
| First contact | [West](Gameplay/West720-Contact.png) | [East](Gameplay/East1080-Contact.png) |
| Mid-battle | [West](Gameplay/West720-Clash.png) | [East](Gameplay/East1080-Clash.png) |
| Delegation | [West](Gameplay/West720-Delegation.png) | [East](Gameplay/East1080-Delegation.png) |
| Officer lost | [West](Gameplay/West720-Regroup.png) | [East](Gameplay/East1080-Regroup.png) |
| Victory by elimination | [West](Gameplay/West720-Victory.png) | [East](Gameplay/East1080-Victory.png) |
| Defeat by control | [West](Gameplay/West720-Defeat.png) | [East](Gameplay/East1080-Defeat.png) |

[Field roster](Gameplay/West720-Roster.png) · [Loyalty warning](Gameplay/West720-Loyalty.png) · [Advance](Gameplay/West720-March.png) · [Battle menu](Gameplay/West720-BattleMenu.png) · [Skirmish](Gameplay/East1080-Skirmish.png) · [Workshop district](Gameplay/Industry-District.png) · [Issue](Gameplay/Industry-Issue.png) · [Veteran combat stats](Gameplay/Industry-Combat.png)

[Inputs before compilation](Evidence/BeforeBuild.txt) · [Personal stats](Evidence/CombatStats.txt) · [Combat](Evidence/Combat.txt) · [Military XP](Evidence/FieldService.txt) · [Officers](Evidence/Officers.txt) · [Delegation](Evidence/Tactics.txt) · [Earlier gameplay loop](Evidence/LegacyLoop.txt)

[EditMode](Evidence/Unity.txt) passed 48 cases. The [long simulation run](Evidence/CChecks.txt) passed 1,256 assertions. These totals share coverage. Targeted checks include rank thresholds, two simultaneous lethal attacks, effective damage, the loss of a troop's own kit, sight, low Loyalty, rally time, a withdrawn order, dropping a single subordinate from a group, a moving escort, loss of a leader and two approaches around the same defended position.

## Battle results

[Sixteen matches](Evidence/Matches.csv) · [Repeatable commands](../../../../Assets/LivingSettlement/Editor/QACrossing.cs) · [Assertions](Evidence/Crossing.txt)

Each row starts from a fresh twelve-on-twelve match on Crownmere. The player column uses fixed orders. The other faction chooses its own actions. Each match resumed from a mid-battle save and reached the same serialized result as an uninterrupted run. The loader checked the final save a second time. All times are in simulation seconds. Control lists Crown then Grove. Troops remaining are also in Crown then Grove order.

| Player | Plan | Winner | Condition | Seconds | Control | Remaining |
| --- | --- | --- | --- | ---: | ---: | ---: |
| Crown | Bank | Grove | Control | 191.5 | 0.0 / 180.0 | 12 / 12 |
| Crown | Capture | Grove | Elimination | 67.8 | 9.3 / 3.1 | 0 / 7 |
| Crown | Assault | Grove | Elimination | 90.1 | 43.0 / 3.1 | 0 / 2 |
| Crown | Defend | Grove | Control | 275.6 | 0.0 / 180.0 | 5 / 5 |
| Crown | Advance | Grove | Control | 262.7 | 16.5 / 180.0 | 1 / 3 |
| Crown | Pass | Grove | Elimination | 168.9 | 25.5 / 29.6 | 0 / 1 |
| Crown | Flank | Crown | Elimination | 151.5 | 7.9 / 6.5 | 2 / 0 |
| Crown | Counter | Crown | Elimination | 202.8 | 33.4 / 29.4 | 2 / 0 |
| Grove | Bank | Crown | Control | 194.7 | 180.0 / 0.0 | 12 / 12 |
| Grove | Capture | Crown | Control | 224.0 | 180.0 / 3.3 | 7 / 5 |
| Grove | Assault | Crown | Control | 229.9 | 180.0 / 3.3 | 5 / 4 |
| Grove | Defend | Grove | Elimination | 70.8 | 0.0 / 12.8 | 0 / 10 |
| Grove | Advance | Crown | Elimination | 73.9 | 9.5 / 3.9 | 5 / 0 |
| Grove | Pass | Crown | Elimination | 135.2 | 31.3 / 3.9 | 5 / 0 |
| Grove | Flank | Grove | Elimination | 89.2 | 48.2 / 3.0 | 0 / 7 |
| Grove | Counter | Grove | Elimination | 99.9 | 0.0 / 28.4 | 0 / 5 |

- **Bank** leaves the army at home. **Capture** delegates the keep. **Assault** targets the far bank. **Defend** places the marker six cells toward home from the center. All three delegated cases accept the recommendation, a three-second maximum rally and 30% withdrawal.
- **Advance** sends the full group on attack-move to the keep. **Pass** goes seven cells beyond the center. **Flank** uses a hand-picked approach on each side. The earlier western defense and push beyond the keep exposed stalemates. The opponent now reviews extended inactivity and can return from a withdrawal. Both runs reached a result.
- **Counter** attacks toward the far bank for the Crown or the keep for the Grove. The player selects all survivors and issues a second attack-move to the keep at 45 seconds or 10 seconds respectively. The Windows input trials independently reproduced both results through the player controls.

The 16 cases produced 10 eliminations and 6 wins by control. Crown players won 2 of eight, Grove players 3 of eight. The exercise includes passive losses and successful responses selected for regression coverage. Timing and position matter. This small set cannot estimate a faction win rate. The two starting companies have distinct styles and initiative changes every tick.

A separate boundary test holds the circle for 93 seconds, leaves it vacant for five, allows 60 seconds of Grove control and then contests for 30 seconds. Crown still needs 87 seconds. At 179.9 seconds the battle can be saved. One more tick wins and the clocks stop.

## Battle performance

Each packaged Windows player advanced one fixed 100 ms simulation step per measured frame after first contact. Every row covers 120 consecutive samples. Frame time includes the step and elapsed time to the end of the frame. Tick time covers the live simulation call alone. Memory is the peak Unity allocation during the sample. These runs use the same PC, with distinct graphics backends, resolutions and armies. They cannot isolate backend speed.

| Player and data | Ticks | Mean tick ms | p95 tick ms | Mean frame ms | p95 frame ms | Peak MiB |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| [Crown · 720p D3D12](Evidence/Crown-Performance.csv) | 266–385 | 0.1533 | 0.2796 | 16.876 | 22.235 | 338.22 |
| [Grove · 1080p D3D11](Evidence/Grove-Performance.csv) | 250–369 | 0.1445 | 0.265 | 16.623 | 20.557 | 332.43 |

## Regression and migration

The [100-second settlement run](Evidence/LegacyLoop.txt) at 4× delivered 152 Wood, finished one shed, retained 128 available Wood and 79 Food, discovered 7,621 tiles, reached three decisions and restored its snapshot. This was a separate 720p Direct3D 11 run.

- [Campfire](Evidence/Campfire.txt) rechecks the opening, payments, queue, new residents, housing, automatic orders, upgrade, save and reset.
- [Intelligent Settlers](Evidence/Settlers.txt) covers movement, group controls, scouting and Current Thought. [Armory practice](Evidence/Practice.txt) starts from a played settlement with no new funding, makes one upgrade, saves, reloads and resets. [Industry](Evidence/Industry.txt) builds the workshops from five founders.
- [West](Evidence/MigrationWest.txt) and [east](Evidence/MigrationEast.txt) load 54 real V7 campaigns, all combinations of opening, trial settings and 10/20/30 minutes. Every migrated state passes the in-game load and 150 further ticks of comparison.
- [Prior west](Evidence/PriorWest.txt) and [prior east](Evidence/PriorEast.txt) open Checkpoint A and B files directly in the current menu. The new slot survives a second load and 150 ticks. The original files remained intact.
- The [58 source hashes](Evidence/PreviousSaves.csv) match the isolated inputs after play. For the 54 V7 files, the migration routine loads the original, writes V10 into the test slot and reopens that file through the menu. The four prior M1C files were placed in the test slot as their original V8 or V9 bytes and opened directly.

## Population measurement

[Raw measurements](Evidence/Performance.csv) · [Machine](Evidence/Machine.txt) · [Long waits](Evidence/Delays.txt)

The Windows player rendered at 1920 × 1080 with Direct3D 12. Each row covers 200 measured frames and 200 fixed simulation ticks in a controlled population fixture. Tick cost measures elapsed simulation time per step. A frame also includes presentation and scheduling. Paths are cumulative wall time inside searches. The last column counts people with no measured progress for five seconds, excluding those in explicit Waiting. Verify the causes in the long-wait log. Other CPU work on the PC during this session makes cross-build frame comparisons sensitive to load.

| Residents | Tick ms | Mean frame ms | p95 frame ms | Path ms | Decisions/s | Unity allocated MiB | 5s delays |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 50 | 0.493 | 9.64 | 18.95 | 29.44 | 3.20 | 232.14 | 0 |
| 100 | 0.940 | 13.24 | 21.03 | 43.63 | 5.85 | 293.33 | 0 |
| 250 | 2.189 | 21.56 | 33.96 | 46.37 | 13.15 | 303.44 | 2 |
| 500 | 5.270 | 34.87 | 57.98 | 77.48 | 23.80 | 334.24 | 20 |

Every size includes 30 ticks of deterministic continuation followed by a measured five-person order. The simulation benchmark checks the command and replay separately from the rendered frames.

## Scope and observations

- This single-player exercise suspends the town. Recruit training and item production belong to the town. Combat, officer selection, tactical control and battle records belong to the exercise. The starting veterans have prior service for promotion testing. No practice losses or earned XP are copied to the town. Both bank choices use the same battle slot and previous-file backup.
- The two forces reuse existing workshop rigs. Deployed troops with the same outfit share a rendered portrait, while names, IDs, orders, XP and equipment are individual. The settlement keeps its own portraits. The Artisan still borrows the Builder outfit. Full metallurgy, field recovery, siege production and hero signature abilities remain outside this checkpoint.
- The enemy can replace fallen commanders. A player who leaves the army indefinitely after one order often loses. Try designating a flank, calling a reserve officer or redirecting archers. The bridge and the keep limit the space available to larger formations.
- One storage entrance caused every five-second delay in the large settlement fixture. The counts at 50, 100, 250 and 500 were 0, 0, 2, 20. A nearby Lumber Shed can help. The stress fixture and the two small field armies test different loads.
- Testing used this development laptop. CPU contention and graphics settings affect frame times. The recorded Direct3D 12 info-queue message did not prevent play. A second PC remains an open check under [8.9](../../../../Task%20Progress.md#task-8-9).
