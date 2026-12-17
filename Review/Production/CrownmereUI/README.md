# Crownmere · Windows interface review

[Task Progress](../../../Task%20Progress.md#phase-11) · [Play guide](../../../Docs/M1B/SYSTEMS.md) · [Approved interface](../../../Docs/Production/Crownmere-UI/README.md) · [Reproduce the tests](../../../Tools/SettlementChecks/HUD.md)

Run **Age of Ascension.exe** from the extracted Windows folder. Crownmere opens with five idle settlers and a founded campsite. Press **P**, pick a person on the map or in the roster and choose a profession at the bottom. Decide where to build with **Build → Place Lumber Shed**. Press **P** again to watch the settlers choose their own tasks.

Use **Menu** to save, load, reset or change the local interface scale. The default is **90%**. Choose **85%**, **100%** or **110%** without changing camera zoom. Select **Portraits** to see the [earlier founder renders](../Founders/README.md). Both portrait sets follow the same IDs through changes of profession.

## What to try

- Give Ada and Bram axes, Cora the gathering basket, Edric the mallet and Linn the scouting glass. Select a worker by name, model, roster or distant profession shield. Each selection opens the same role buttons.
- Choose **Career record** for cargo, destination, attributes and training. Check **Career history** for completed work, or **Hero eligibility** to review the next preferred title. Command rank, professional experience and hero titles remain independent. Combat deeds and signature powers still belong to later work.
- Place a shed on clear ground west of camp. A green preview marks the plot and a gold diamond marks its south entrance. The plan can wait for wood. **Available wood** already excludes the **24 reserved wood**. A second plan can wait while the first builds. An unfinished project can release its reserve once. Removing a completed shed reroutes carriers without a refund.
- Open **Review choice** to resolve a discovery. Escape leaves the decision available. **Activity log** shows the settlement's deliveries and travel. **F3** opens developer details and the original planning trace.
- Clear selection and hide the roster for a wider view. **H** toggles nameplates. **F2** toggles the interface. **Home** or **Center on camp** returns the camera to the settlement.

## Screen coverage

[![Crownmere one minute into a live settlement run, with two Lumber workers, a Gatherer, a Builder and a Scout](Gameplay/Settlement.png)](Gameplay/Settlement.png)

Open [Compare.html](Compare.html) locally beside the **Before**, **After**, **Gameplay** and **Evidence** folders. Drag the divider or use its arrow keys. On GitHub use the PNG links below. The viewer compares 20 native captures and shows 22 further gameplay views. The Windows interface uses Unity UI, the live game camera and live settlement data. The browser study and illustrated background stay outside the player.

| Screen | Previous HUD | New HUD at 90% | Reduction in panel area | Other UI scales |
| --- | ---: | ---: | ---: | --- |
| 1280 × 720 | [45.68%](Before/1280x720.png) | [26.01%](After/1280x720-90.png) | 43.07% | [85%](After/1280x720-85.png) · [100%](After/1280x720-100.png) · [110%](After/1280x720-110.png) |
| 1920 × 1080 | [45.69%](Before/1920x1080.png) | [25.62%](After/1920x1080-90.png) | 43.93% | [85%](After/1920x1080-85.png) · [100%](After/1920x1080-100.png) · [110%](After/1920x1080-110.png) |
| 2560 × 1440 | [45.70%](Before/2560x1440.png) | [25.62%](After/2560x1440-90.png) | 43.94% | [85%](After/2560x1440-85.png) · [100%](After/2560x1440-100.png) · [110%](After/2560x1440-110.png) |
| 3440 × 1440 | [37.85%](Before/3440x1440.png) | [19.56%](After/3440x1440-90.png) | 48.31% | [85%](After/3440x1440-85.png) · [100%](After/3440x1440-100.png) · [110%](After/3440x1440-110.png) |

**How to read this.** At 1080p the persistent panels now cover 531,218 of 2,073,600 pixels, down from 947,500. That frees 416,282 pixels, or 20.07 percentage points of the screen. The relative reduction is 43.93%. The [calculation](../../../Tools/SettlementChecks/measure_hud.py) counts the union of [eight old](Before/Panels.csv) or [five new](After/Panels.csv) panel rectangles once per pixel. Floating unit labels, world markers, temporary notices, shadows and open dialogs are outside that measure. See [raw coverage](Evidence/Coverage.csv).

**Matched scene.** Both Windows builds used the same saved west bank at tick 86, with Ada selected and carrying eight wood. [Original camera](Before/Camera.csv) and [current camera](After/Camera.csv) agree byte for byte at each size, including orthographic size 9. The source of the baseline is [25664e8](https://github.com/deanclifford1985-del/Age-of-Ascenion/commit/25664e83099ca2735ba76a6bbf2ebf6a56bec1b3). Save SHA-256 `cc1c85141df36a1964c0dc0586d72961d0dd691579ebad498d78d9b41910d028`.

**Readability.** [144 measured views](After/Readability.csv) cover four resolutions, four scales and nine screens per combination. The checks counted 5,584 labels and 1,600 controls. They found no shortened labels in the standard fixture, overflowing text or intersecting controls. The minimum was 14 px at 720p. At 1080p and 90%, the smallest secondary labels were 16 px on the map and 17 px on the detailed sheets. Longer generated names can shorten in the dock or roster. [Career record](Gameplay/LongCareer.png) gives the full name in the 12-person test.

### In play

- [Five idle founders](Gameplay/Morning.png) · [Original portraits](Gameplay/OriginalPortraits.png) · [Compare skills](Gameplay/Compare.png) · [Saved preferences](Gameplay/Menu.png)
- [Proficiency](Gameplay/Progression.png) · [Career history](Gameplay/Lifetime.png) · [Hero path](Gameplay/Eligibility.png) · [Delivery log](Gameplay/Log.png) · [F3 diagnostics](Gameplay/Developer.png)
- [Place the shed](Gameplay/Blueprint.png) · [Reserve 24 wood](Gameplay/Reservation.png) · [Construction](Gameplay/Construction.png) · [Working storage](Gameplay/Storage.png) · [Blocked Builder](Gameplay/Blocked.png)
- [Scout discovery](Gameplay/Discovery.png) · [Simultaneous notices](Gameplay/CompetingPanels.png) · [Follow Ada](Gameplay/Follow.png) · [Strategic shields](Gameplay/Shields.png) · [Nameplates off](Gameplay/SettlementQuiet.png) · [Unselected](Gameplay/Field.png)

## Verification

**Build.** Unity 6000.6.9f1 produced the Windows x64 development player at [deb0caa](https://github.com/deanclifford1985-del/Age-of-Ascenion/commit/deb0caa43944672734010b12e7222e090f8be452) from a clean extraction. The build report recorded **0 warnings and 0 errors**. The later review changes are confined to tests, documentation and evidence. No changes to the simulation, M1A controls, gameplay camera or character models were required.

**On the development PC.** Open `Builds/Crownmere-UI/Age of Ascension/Age of Ascension.exe` or extract the entire `Age-of-Ascension-Crownmere-Windows-x64.zip` from the same release directory. Keep the runtime files together. The [Windows log](Evidence/Windows.txt) covers the ZIP checksum and two verified extractions of all 196 files. It includes both scenes, seven launchers and a player guide. Use `Direct3D 11.cmd` for the compatibility path.

| Verification | Result |
| --- | --- |
| [Unity Edit Mode](Evidence/Unity.txt) | 13 passed, 0 failed, 0 skipped. Coverage includes the import settings, both portrait sets, older activity records and all six settlement suites. |
| [Settlement checks](Evidence/Settlement.txt) | 159 passed and 0 failed. The additional 1,200-second simulation reconciled inventory 200 times through 108 role changes, 15 reloads and 24 blueprints. |
| [Controlled hauling](Evidence/Settlement.txt) | With two Lumber workers on seed 12, the camp averaged 72 wood/minute and 9.74 loaded tiles/trip. The finished shed yielded 144 wood/minute and 2.54 tiles/trip. Both trials ran for 180 seconds. |
| [Live controls](Evidence/Controls.csv) | 795 passed checks across 11 launches, including repeated scenarios. [1080p](Evidence/Controls/Normal.txt), [720p](Evidence/Controls/Minimum.txt), [ultrawide](Evidence/Controls/Wide.txt), [Direct3D 11](Evidence/Controls/Compatibility.txt) and [local settings after restart](Evidence/Controls/Settings.txt). |
| Practice and optional openings | [West](Evidence/Controls/West.txt), [East](Evidence/Controls/East.txt), [wagon](Evidence/Controls/Wagon.txt), [training](Evidence/Controls/Training.txt) and [both](Evidence/Controls/Both.txt) passed. The two bank runs used automated F8 reports. |
| [Packaged player](Evidence/Windows.txt) | Both renderers started with exactly five idle founders, delivered 192 wood and 80 food, completed one shed, spent 24 wood, explored 6,739 tiles, resolved three decisions and restored the snapshot at 100 simulated seconds. [D3D12 camera frame](Evidence/Windows/Player-20261217-152118.png) · [D3D11 camera frame](Evidence/Windows/Player-20261217-152154.png) |
| Packaged controls | All 12 injected controls took effect in the next frame on [D3D12](Evidence/Windows/D3D12-Input.csv) and [D3D11](Evidence/Windows/D3D11-Input.csv). Both 1× runs passed delivery, discovery and camera checks. The internal camera captures exclude the overlay. |
| Visible HUD timing | In one minute at a 60 fps target, [1440p](Evidence/1440p.csv) logged a median of 16.67 ms and a 95th percentile of 18.01 ms. At [720p](Evidence/720p.csv) these were 16.71 and 21.08 ms, with 14 frames over 33 ms during other disk work. These were hidden windows on one laptop. |

**Control coverage.** Virtual Unity input clicked the same on-screen controls used in play. The tests covered keyboard focus, minimap and camera input, blocked click-through, follow, the five roles, cargo at save and reassignment, one credit per delivery, cancellation, storage loss, separate Scout frontiers, discovery choices and reset. The 12-person roster and council offer use test fixtures. The [initial capture run](Evidence/Interactions.txt) and additional timing checks ran in disposable Windows builds. Those probes and their private saves are excluded from the shipped project’s Assets and Windows player.

**Timing regression.** An early ultrawide check compared XP before loading with XP after pausing. Loading resumes play at 1×, so a Scout can earn exploration XP between these inputs. In the [12 fps rerun](Evidence/Controls/Delayed.txt), the restored snapshot matched at tick 0 with 2,072 XP. Two ticks later the pause caught 2,079 XP. An independent replay from the save produced exactly the same state. Accepting the title preserved identity, portrait, XP and command rank. The game rules stayed unchanged.

**Artwork.** The project imports [24 sprites and six skins](../../../Assets/LivingSettlement/Resources/CrownmereUI) with 36 px slice borders on the skins. The three additional reference PNGs stay in [the approved directory](../../../Docs/Production/Crownmere-UI). Its 33 PNGs were brought under the repository's existing Git LFS rules without changing the image bytes. The two founder sets cover five distinct people. A larger test population reuses portraits while selection and saves remain keyed by person ID.

### Remaining checks

- Direct3D 12 logged `0x80004002` when querying the graphics diagnostics interface. The [D3D12](Evidence/Windows/D3D12-Summary.csv) and [D3D11](Evidence/Windows/D3D11-Summary.csv) gameplay and render tests passed on the same RTX 3070 laptop. [8.9](../../../Task%20Progress.md#task-8-9) still requires a different machine.
- The [first-time player review](../../../Task%20Progress.md#task-9-1) and [route comprehension trial](../../../Task%20Progress.md#task-9-5) require independent players. The automated sessions cannot answer those questions. The [M1A environment decision](../../../Task%20Progress.md#task-1-6) remains with the owner.
