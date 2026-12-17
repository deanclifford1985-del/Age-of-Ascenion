# Crownmere · Settlement review

[Windows player source 1c06b2b](https://github.com/deanclifford1985-del/Age-of-Ascenion/commit/1c06b2b46a2b2df3c10dbffdd5c784240e54130f) · [Task Progress](../../../Task%20Progress.md) · [Unit asset status](../../../UNIT_ASSET_STATUS.md) · [Controls](../../../Tools/SettlementChecks/PLAY.txt)

**17 December 2026 UTC** · Unity 6000.6.9f1 · Windows x64 · `m1b-role-based-settlers`

Crownmere opens with Ada, Bram, Cora, Edric and Linn idle at a single camp. Choose professions and place a building. The workers plan routes, find resources and deliver them. Even the Scout chooses the route. The two practice starts, new comparison table and revised save format leave that opening intact.

[Play footage](Crownmere.mp4) · [Showcase footage](Workshop.mp4) · [Settlement chapters](Crownmere.tsv) · [Showcase chapters](Workshop.tsv) · [All 12 comparison sheets](../Gallery/README.md) · [Original M1A views](M1A)

![Four workers around the completed shed and campsite while the Scout is away](Windows/DX12.png)

## Launch

The local handoff is in `Builds/Crownmere-Review`. Open **Crownmere.html** for the films and gallery. Run **Age of Ascension/Age of Ascension.exe** for the standard settlement. To move the game, extract **Age-of-Ascension-Crownmere-Windows-x64.zip** into a new folder. Keep the whole folder together. Windows builds and editable archives stay on the development PC. GitHub holds the source, review images, measurements and recordings.

| Open | Purpose |
| --- | --- |
| First Play West.cmd or First Play East.cmd | A practice session with its own save. Use the offline worksheet before showing the controls to a new player. |
| Unit Showcase.cmd | Inspect either faction. Click a figure. Up and down change role, left and right change action, Q and E turn the models, H hides labels, L changes detail and Home returns to the full cast. |
| Wagon Opening.cmd | Deploy the wagon. The regular camp remains available. |
| Career Training.cmd | Try an optional military course and return to civilian work. |
| Direct3D 11.cmd or Unit Showcase Direct3D 11.cmd | Use the alternate graphics API for play or the gallery. |
| Age-of-Ascension-Unity.zip | Extract into a fresh directory and open in Unity 6000.6.9f1. Choose **Ascension → Open living settlement** and press Play. The second scene is [Unit Showcase](../../../Assets/Scenes/Unit%20Showcase.unity). |
| Age-of-Ascension-Blender.zip | Editable source assets and audit. These base assets are unchanged. Unity supplies the fitted equipment, person-specific details and live motion. |

From a Git checkout, fetch Git LFS objects before opening Unity. For source builds, use [the editor build entry](../../../Assets/LivingSettlement/Editor/SettlementBuild.cs) and the [packaging script](../../../Tools/SettlementChecks/package_player.py). The Windows zip excludes test files, old campaigns, logs and imported caches. [The extracted copy](Windows/Extracted.txt) passed the same Windows check after all 196 files were compared with the archive.

## First play

Give a new player the worksheet and a First Play launcher. Let them play before showing the suggested assignments below. Alternate which bank starts first across participants. Record any assistance. Save their account of the intended route and their understanding of the island, bypasses and settlement sites. Compare that with what the autonomous Scout actually did. The second bank includes experience gained on the first one.

While in a practice session press **F8** to write an optional local text file to **Review Reports** beside the game. Import it on the matching bank in **Playtest.html**. The worksheet separates observations from in-game events. It rejects scripted QA reports. Neither the worksheet nor the game sends the report automatically. Save notes before closing the worksheet.

The worksheet also contains [nine new unlabeled views](Recognition) with 108 positions, plus ten historical environment views. Use them before looking at the answer key. No new human scores or environmental approval are inferred. [Instructions and earlier findings](../Readability/README.md)

### A guided run

1. Press **P** to pause. Assign Ada and Bram to Lumber, Cora to Gatherer, Edric to Builder and Linn to Scout. Select people from the roster or the map. Both open the same role selector.
2. Open **Compare** beside Settlers. Select a column to sort it and select it again to reverse the order. Use **Role** for current work and **Skill** to inspect a prior trade. Click a name to inspect the same person. Eligibility reports requirements. The comparison does not promote anyone.
3. Place a Lumber Shed in a clear 3 × 3 site with access on the south side. On the west opening try (14, 81). Resume at 1×. Watch cargo, reserved stock and Edric’s reason for waiting. The next 24 available wood pay for construction. Only deposited cargo becomes stock.
4. Press **Space** to follow a person and use the wheel to zoom. At maximum distance hover a shield to identify someone. Click to inspect. **H** hides labels. **F2** hides the interface. **Home** returns to camp.
5. Make an exploration decision, save and reload. Try changing a loaded worker’s profession. The delivery remains linked to the original trade.

![The new comparison table ranks the original five settlers by potential](Roster/01-Roster.png)

[Maximum zoom](Interface/01b-Map.png) · [Hover and inspect](Interface/01c-Pin.png) · [Construction](Interface/02-Construction.png) · [Delivery](Interface/03-Delivery.png) · [Discovery](Interface/05-Discovery.png) · [Earlier skill](Roster/03-Skills.png)

## Saved games

The first load checks the current scenario in `Crownmere-v2` under Unity’s persistent data folder. When no current file exists it can read the previous campaign. The first save writes a new file. The next save keeps the prior V2 with a `.bak` extension. The earlier campaign and its backup are preserved. An invalid current file reports an error and leaves the session intact. An earlier build cannot load the new format. Each practice start also has its own slot.

The compact envelope stores fog and ordinary resource tickets together and checks that block with SHA-256. It retains exceptional records, construction, job order and the underlying simulation state. [Resident migration](../../../Docs/M1B/POPULATION.md) initializes the ledger for a legacy five-person campaign. A future admission uses a unique transaction and a fresh person ID. An arrival from within the household is already counted. The seven-person [roster test](Roster/Results.txt) used test-only arrivals. Recruitment, growth and food consumption are inactive in regular play.

### Paired restore measurements

All runs used the [same scripted V1 fixture](Restore/Fixture.json), tick 6,002, with a completed shed and 5,596 tickets. Each Windows test performed 30 saves, fresh resets and full loads, checked the backup and matched another 1,200 ticks. The [runner](../../../Tools/SettlementChecks/RestoreTrial.cs) used a disposable file next to the player, 1920 × 1080, Direct3D 12 and a 60 fps target. Times below are milliseconds. The 95th percentile is the 29th sorted observation out of 30.

| Run | Bytes | Median save | Median simulation restore | Median load including view | p95 load | Median frame with load |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| [Earlier player format](Restore/Phase11.csv) | 928,306 | 39.00 | 31.74 | 39.86 | 46.74 | 41.79 |
| [Compact format before migration](Restore/Compact.csv) | 105,885 | 25.31 | 5.41 | 10.54 | 12.15 | 17.78 |
| [Current format with resident ledger](Restore/Current.csv) | 106,115 | 24.42 | 4.95 | 9.91 | 11.25 | 17.81 |

This fixture is 88.6% smaller. Loading the original V1 file for the first time in the final instrumented run still took 92.77 ms. A save can still take more than a 60 Hz frame. The numbers describe this one state and machine. [Player results](Restore/Player.txt) · [Independent field check](Restore/Validation.txt)

An independent decoder compared every original value, including 25,921 fog cells and the ordered job list, with both the latest file and its backup. To repeat the comparison with the retained conversion, run this from the repository root.

```powershell
python -B Tools/SettlementChecks/verify_migration.py Review/Production/PlayReview/Restore/Fixture.json Review/Production/PlayReview/Restore/Converted.json
```

## Test record

The clean project archive expanded 1,078 files including the generic Search index. [Six Unity Edit Mode cases](Windows/EditMode.txt) passed in that extraction. [The Windows build](Windows/BuildSummary.txt) contains the settlement and Unit Showcase and reported zero errors and zero warnings. The disposable tests used a separate copy of the project with matching game files. Windows release trials were run from the clean extraction without the extra test components.

| Evidence | What passed |
| --- | --- |
| [Core and soak](Simulation.txt) | 159 checks, then 1,200 simulated seconds with 200 inventory audits, 108 role changes, 15 reloads, 856 wood and 128 food. The controlled lumber test still measured 72 wood/min and 9.74 loaded tiles per trip at camp against 144 and 2.54 with a completed shed. [Experiment design](../Balance/README.md) |
| [Settlement interface](Interface/Playtest.txt) | 42 checks covering the role selector, marker interaction, civilian order safeguards, construction, exploration and reset. |
| [Comparisons](Roster/Results.txt) | 21 checks including empty results, sorting, old skills, shared inspector, enrollment, paging, reload and reset. |
| [Working settlement](Gameplay/Results.txt) | 22 checks in the actual Crownmere scene with the five-person crew. |
| [Progression](Progression/Results.txt) | 32 checks. Bram returned to visual stage IV with 624 XP, 312 wood from 39 trips and no duplicate credit after reassignment and reload. |
| [Founding](Founding/Results.txt) and [training](Training/Results.txt) | 11 checks each. The optional scenarios retained identities and existing careers. |
| [Reload during play](Reload/Results.txt) | 21 more checks. Recompiled twice at tick 305 with eight wood in transit. The original trade received one credit. Construction and every saved value matched a 600-tick control. |
| [Historical M1A](M1A) | All 12 map audits, 62 exploration, 12 crossing, seven HUD and 11 control checks passed. The direct controls in this separate sandbox are intentional. [Keep](M1A/keep.png) · [Bridge](M1A/bridge.png) · [Clearing](M1A/island.png) · [Overview](M1A/overview.png) |

The six Game view rows from settlement interface through training total **139 checks**. Reload, stress, Edit Mode and standalone trials are counted separately. Tests exercise overlapping behavior.

## Movement and visibility

- [Gallery](../Gallery/Gallery.txt) · 144 role and stage combinations, three detail levels each, 432 in-frame checks. No offscreen actors sampled at the culling check. All 144 returned. Inspect the [founders](Angles/Founders.png), [rear view](Angles/Reverse.png) and [regalia](Angles/Regalia.png).
- [Role changes](Wardrobe/Results.txt) · Earlier tests exposed Unity vertex-stride failures in clothes and cast shadows during rapid reassignment. Separate fitted renderers now stay with each person and outfit. The repeat covered 99 changes, 300 active clothing observations and 200 visible shadow observations, with zero errors. [Observation table](Wardrobe/Swaps.csv)
- [Hooves before](Contact/MountedBefore.csv) and [after](Contact/MountedAfter.csv) · Mounted Knight, Royal Paladin, Centaur and Elder Centaur at stage IV, three mesh levels, [walk](Angles/Walk.png) and [run](Angles/Run.png). Over 3,168 samples the maximum planted joint drift dropped from 54.8381 to 0.0002 mm per metre of model height. The final vertical contact range was −0.0001 to 1.0168 mm per metre. These are sampled flat, straight strides. Turns, slopes, reins and clearance still need visual review.
- [Foot placement](Contact/Soles.csv) and [slide](Contact/Slide.csv) · 3,780 sole samples. Maximum foot slide was 0.150% of body height. [Axe and hammer](Contact/Impacts.csv) · 3,780 contacts, maximum error 1.827 and 0.863 mm respectively. [Cargo grips](Contact/Grips.csv) · 50,400 samples, maximum deviations of 0.093 mm in carry, 0.559 during deposit and 0.341 during changes.

## Windows timing

Windows 11, Core i7-11800H, RTX 3070 Laptop GPU, driver 32.0.16.1060. Release runs used a hidden 1920 × 1080 window, vertical sync off and no frame cap. All figures below use elapsed frame intervals. **p95** means that 95% of observed intervals were at or below the value shown. Each row represents one run per API.

| Release trial | Direct3D 12 | Direct3D 11 |
| --- | --- | --- |
| Fixed 100 seconds at 4× | [Gameplay and image](Windows/DX12.txt) · [PNG](Windows/DX12.png) | [Gameplay and image](Windows/DX11.txt) · [PNG](Windows/DX11.png) |
| Settlement at 1×, normal / near / maximum / delivery p95 in ms | [4.556 / 4.568 / 5.143 / 4.728](Profiles/Field12/Summary.csv) | [3.347 / 3.286 / 3.936 / 3.519](Profiles/Field11/Summary.csv) |
| 50 / 100 / 250 / 500 visible figures, p95 in ms | [2.400 / 3.627 / 7.389 / 10.541](Profiles/Workshop12/Summary.csv) | [2.629 / 2.634 / 5.010 / 5.219](Profiles/Workshop11/Summary.csv) |
| Resident process memory, 500 figures | 723 MiB | 449 MiB |

Both 4× trials delivered 192 wood with 168 free, 80 food, one shed, 6,739 newly visible tiles, three decisions and a restored snapshot. Each 1× trial ran for 55.2 seconds of simulation and delivered 72 wood, leaving 48 free plus 40 food. The shed opened at 42.0 seconds. The [independent summary check](Profiles/Verification.txt) verified 32,097 intervals. One Direct3D 12 field interval exceeded 16.67 ms, reaching 26.71 ms. The formation tests measure rendering and scheduled animation with 60 warmup and 180 sampled frames per size. The 500-figure test used a coarser mesh level than the smaller sets. It excludes battle AI, physics and command processing.

### Focused window checks during development

[West](Foreground/West/Summary.csv) used Direct3D 12 at 1280 × 720. [East](Foreground/East/Summary.csv) used Direct3D 11 at 1600 × 900. These were intermediate builds before final resident and wardrobe changes. Each sampled camp, maximum, near and work for approximately 12, 12, 12 and 24 seconds at 1×. All 19,366 west and 16,000 east samples retained focus. The longest intervals were 26.489 and 31.456 ms. None exceeded 33.33 ms.

The [14 west](Foreground/West/Controls.csv) and [15 east](Foreground/East/Controls.csv) scripted keyboard and wheel events reached the expected game state in one frame each. F8 on the east run took 11.625 ms. Input came from Unity virtual devices. Physical latency and player understanding require an independent test. After scene initialization the first update took about 717 and 770 ms. The first end of frame took a further 613 and 618 ms. Those startup measurements are separate from steady play. [West display](Foreground/West/Display.txt) · [East display](Foreground/East/Display.txt)

## Reproduce

Run the following from the checkout after pulling the Git LFS content. The local [review page packager](../../../Tools/SettlementChecks/package_review.py) copies the evidence and creates a page for this specific build alongside the archives, extracted player, worksheet, comparison viewer, verification summary and checksums. The Windows profiling options use the game executable. Use a separate **disposable** copy when adding the extra Unity test components under Tools. Keep those files out of the production Assets folder.

```powershell
python -B Tools/SettlementChecks/verify_profiles.py Review/Production/PlayReview/Profiles
python -B Tools/SettlementChecks/package_playtest.py Builds/MyPlaytest.html --revision 1c06b2b
python -B Tools/SettlementChecks/compare_sheets.py Builds/MyComparison.html
```

- Run [Check.ps1](../../../Tools/SettlementChecks/Check.ps1) for the simulation and soak suite. Use Unity Test Runner for the Edit Mode assembly `Ascension.SettlementTests`.
- Use the Unity CLI script evaluator on the [Game view checks](../../../Tools/SettlementChecks) in a saved, isolated project. Run [Play](../../../Tools/SettlementChecks/Play.cs) and [Roster](../../../Tools/SettlementChecks/Roster.cs) in separate fresh Play sessions. [SkinSwaps](../../../Tools/SettlementChecks/SkinSwaps.cs) exercises rapid role changes. [HoofReview](../../../Tools/SettlementChecks/HoofReview.cs) runs from the disposable editor copy.
- Choose **Ascension → Build Windows settlement**. Run separate player sessions with `-verifySettlement`, `-profileSettlement` and `-profileWorkshop`. Repeat each with `-force-d3d11`. Use `-screen-fullscreen 0 -screen-width 1920 -screen-height 1080`. [EncodeFilm.ps1](../../../Tools/SettlementChecks/EncodeFilm.ps1) accepts the complete frame directories from `-recordSettlement` and `-recordWorkshop`.
- In a disposable build only, copy [RestoreTrial.cs](../../../Tools/SettlementChecks/RestoreTrial.cs) and [WindowTrial.cs](../../../Tools/SettlementChecks/WindowTrial.cs) under Assets before building. Copy [Fixture.json](Restore/Fixture.json) beside that executable. Use `-restoreTrial` for the disk run. Use `-firstPlay -reviewTrial` for west and add `-east` for east. Replace `-reviewTrial` with `-screenTrial` for focused checks.

## Remaining decisions

The Direct3D 12 info-queue query logged `0x80004002` on this machine. The same gameplay passed on both APIs. A second machine is still needed for 8.9. The cold load, save stalls, distant silhouettes and close turns deserve further testing. Additional arrivals reuse the founders’ visual options in the test fixture. The owner’s M1A environment decision, independent first-play evidence and route intentions remain open. No economy or competitive map change was made. [Next steps](../../../docs/NEXT_PHASE.md)
