# Age of Ascension · Crownmere Phase 15

**Ready for the owner playtest.** 18 December 2026 UTC · Windows x64 · Unity 6000.6.9f1 · [m1b-role-based-settlers](https://github.com/deanclifford1985-del/Age-of-Ascenion/tree/m1b-role-based-settlers)

[Player source 3c386d260b9ff01a4aebaa63c57754a3d6650142](https://github.com/deanclifford1985-del/Age-of-Ascenion/commit/3c386d260b9ff01a4aebaa63c57754a3d6650142) · [Approved instructions 2522ae5](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/2522ae59725ae02247d380f789ec19be22e77843/Docs/M1B/PLAYTEST_CORRECTIONS.md) · [Task Progress](../../../Task%20Progress.md#phase-15) · [Economic results](Evidence/Openings/README.md)

![The Campfire at founding, with five founders and three beds available](Gameplay/West/Campfire.png)

## Windows playtest

Open the **new EXE** in the folder below. This release has its own directory. The original Crownmere-M1B EXE still runs the earlier rules. The portable build lives on the development PC. GitHub holds the source, selected screenshots, measurements and verification records.

```text
C:\Users\DeanC\Documents\ChatGPT\Age of Ascension\Builds\Crownmere-Phase15\Windows\Age of Ascension\Age of Ascension.exe
```

| Purpose | Path inside `Builds/Crownmere-Phase15` |
|---|---|
| Standard game, preset A | `Windows/Age of Ascension/Age of Ascension.exe` |
| Graphics fallback | `Windows/Age of Ascension/Direct3D 11.cmd` |
| Optional separate test sessions | `Windows/Age of Ascension/First Play West.cmd` and `First Play East.cmd` |
| Portable build | `Age-of-Ascension-Phase15-Windows-x64.zip` |
| Offline worksheet and game guide | `Playtest.html` and `Windows/Age of Ascension/PLAY.txt` |
| Captures and measurements | `Review/West`, `Review/East`, `Review/QHD`, `Review/Ultrawide` and `Results` |

Extract the complete ZIP if moving it to another location. The [package record](Evidence/Windows/Package.txt) covers the 263,321,708-byte archive and both extractions. [SHA-256 per file](Evidence/Windows/ArchiveSHA256.csv) covers the 197 entries. The previous ZIP retained its checksum, and all 197 previous player files matched it.

```text
a9f9bd4d571e16979141b544bb678b99c264f390bc59cbf3b18e41df7accdf0c
```

### What to try first

1. Press **P** to pause. Click **Campfire** or the camp in the world. A fresh settlement has five idle founders, eight beds and 40 Food. Try **Recruit +1**. You should see 25 Food held for Greta, one reserved bed and 15 Food left for meals. No mine or Gold is needed.
2. Give one founder the Harvester profession. Resume with **P**. Select the new idle resident 30 game seconds after ordering. A low pantry warns you while keeping manual recruitment available.
3. Use a Builder and Lumberjacks to complete a 60-Wood Cottage. Capacity advances from 8 to 13, then 18 with a second Cottage. Try **Recruit +5**. The queue takes as many orders as you can fund and house, up to five total. Orders run one at a time.
4. Try **Auto**. It starts off. Its reserve defaults to 60 seconds of projected demand, including pending orders and the proposed arrival. With just the founders, Auto needs 43 Food for its first order. Adjust the reserve in 30-second steps. Cancelling a row refunds it and turns Auto off so the game cannot immediately spend the refund again.
5. Finish a Cottage and two distinct non-housing building types, then start the Builder-led Keep upgrade. An existing order keeps its old quote. New orders cost **22 Food for 27 seconds**. Use **Menu → Save** and **Load** while the line is running.

[Controls](../../../Tools/SettlementChecks/PLAY.txt) · [Housing and recruitment](../../../Docs/M1B/POPULATION.md) · [Commitments and permanent service](../../../Docs/M1B/SERVICE.md)

## Economic results

Each cell below gives **mean population / spendable Food** across six matched runs. The [detailed comparison](Evidence/Openings/README.md) includes staffing, soldier timing, housing stalls, queue downtime, Keep upgrades, discounted orders, hauling and early versus delayed enlistment. [Openings.csv](Evidence/Openings/Openings.csv) contains all 54 checkpoints.

| Trial | Food / duration | 10 min | 20 min | 30 min | Missed meals |
|---|---:|---:|---:|---:|---:|
| A | 25 / 30s | 14.7 / 236.0 | 14.7 / 366.5 | 14.7 / 334.5 | 0 |
| B | 25 / 45s | 14.5 / 220.5 | 14.7 / 397.7 | 14.7 / 389.0 | 0 |
| C | 35 / 30s | 14.3 / 145.7 | 14.7 / 274.0 | 14.7 / 268.7 | 0 |

A remains the playtest default. It filled all planned housing by 10 minutes in all six starts. B took 15 seconds longer per Campfire order and finished with more Food on average. C fell to just two Food on the eastern bank. At 20 and 30 minutes each Balanced opening had 18 people, including two graduates. Aggressive had 13 with four graduates and Conservative had 13 with one. These totals reflect the one- and two-Cottage construction plans.

## Gameplay captures

The extracted player rendered the live settlement and interface from the gameplay camera. Tests used an offscreen target at the window's client size so a hidden window could capture the HUD. The report uses actual game frames. The balance images include 2.4 seconds of wagon deployment on the game clock.

| View | West | East |
|---|---|---|
| Founding | [Recruitment panel](Gameplay/West/Campfire.png) | [Starting settlement](Gameplay/East/Settlement.png) |
| Queue | [Partial batch](Gameplay/West/Partial.png) · [Automatic refill](Gameplay/West/Automatic.png) | [Five orders](Gameplay/East/FullQueue.png) |
| Arrival and building | [Midpoint reload](Gameplay/West/Restored.png) · [New Harvester](Gameplay/West/NewResident.png) | [Completed Cottage](Gameplay/East/Cottage.png) |
| Keep | [Balanced at 30 minutes](Gameplay/West/A-West-Balanced-30.png) | [Original and discounted prices](Gameplay/East/Keep.png) · [Two arrivals](Gameplay/East/KeepSettlement.png) |
| A Aggressive, 10 minutes | [West](Gameplay/West/A-West-Aggressive-10.png) | [East](Gameplay/East/A-East-Aggressive-10.png) |
| A Balanced, 30 minutes | [West](Gameplay/West/A-West-Balanced-30.png) | [East](Gameplay/East/A-East-Balanced-30.png) |

## Verification

- [Source inputs](Evidence/Windows/SourceInputs.txt) matched all 753 files in Assets, Packages and ProjectSettings at [3c386d2](https://github.com/deanclifford1985-del/Age-of-Ascenion/commit/3c386d260b9ff01a4aebaa63c57754a3d6650142). The [strict Unity build](Evidence/Windows/BuildSummary.txt) succeeded with zero warnings and zero errors in a separate Unity project under `Builds/P15Lab`. It did not change the active scenes or the M1A sandbox.
- All [34 Unity EditMode tests](Evidence/Regression/UnityTests.txt) and [888 settlement assertions](Evidence/Regression/Settlement.txt) passed. The separate 1,200-second endurance run performed 200 inventory checks and 15 reloads. The M1A regression verified [12 map slots](Evidence/Survey/MapCheck.txt), [62 exploration checks](Evidence/Survey/Exploration.txt) and [12 crossings](Evidence/Survey/Crownmere.txt).
- [Default launch](Evidence/Windows/StandardLaunch.txt) used the extracted EXE without gameplay flags. Its own window remained responsive after 12 seconds and closed normally. A separate QA extraction protected the playable copy.
- The [Windows input trials](Evidence/Windows/PlayerRuns.txt) passed [64 checks west](Evidence/Windows/WestChecks.txt) at 1280 × 720 on Direct3D 12 and [64 east](Evidence/Windows/EastChecks.txt) at 1920 × 1080 on Direct3D 11. The real controls placed a shed and a Cottage, assigned a new resident, saved at 15 seconds, confirmed no arrival at tick 299 and one at tick 300, cancelled a middle order, refilled it automatically, upgraded, trained consecutive orders on both rates and reset. The test harness used temporary saves and advanced the normal fixed-step controller.
- [West](Evidence/Windows/WestViews.txt) and [east](Evidence/Windows/EastViews.txt) cover five panel states at 85%, 90%, 100% and 110% UI scale. No text clipping or overlapping controls were detected. The laptop capped the larger requested window sizes at 1080p. A [disposable test player](Evidence/Windows/Layout/Log.txt) used [HudResolution](../../../Tools/SettlementChecks/HudResolution.cs) to resize its own client area. Both [2560 × 1440](Evidence/Windows/Layout/QHDViews.txt) and [3440 × 1440](Evidence/Windows/Layout/UltrawideViews.txt) passed all 64 checks and 20 views each. The helper is excluded from the shipping ZIP.
- The extracted player loaded all 54 measured saves through the menu, checked the residents and continued each for 150 simulation ticks. [West](Evidence/Windows/WestReplays.txt) and [east](Evidence/Windows/EastReplays.txt) each passed 81 checks. [Unity and the standalone simulator](Evidence/Openings/CrossCheck.txt) also agreed on all economic rows, events and graduates.
- [Direct3D 12](Evidence/Windows/ZipSmoke12.txt) and [Direct3D 11](Evidence/Windows/ZipSmoke11.txt) each passed 100 simulated seconds at 4× with a completed shed, 152 Wood delivered, 128 available, 79 Food, three decisions, a rendered frame and a restored snapshot. At 1×, [Direct3D 12](Evidence/Windows/Speed1x12/Verified.txt) and [Direct3D 11](Evidence/Windows/Speed1x11/Verified.txt) each passed 12 inputs and 55.1 seconds of autonomous work. The frame audit verified 4,193 samples across those two runs.
- [Legacy checks](Evidence/Regression/EarlierSaves.txt) covered earlier V2 and V3 campaigns. The full suite also exercised V4 veteran and in-training saves, V5 commitments and [V6 receipts](Fixtures/GenerateV6.cs.txt) from the previous development tip. V7 writes a separate slot. Old paid orders keep their exact price and remaining time. Tests include refund, no repeated stock grants, titles, carryover of the civilian record and no second inheritance.
- [Revision checks](Evidence/RevisionChecks.csv) matched the pinned brief at session start and all five boundaries. No design branch was merged. The earlier [V6 build](../ConsolidatedM1B/README.md) and measurements remain available.

## Limits and owner review

- Direct3D 12 still logs `failed to query info queue interface (0x80004002)` on the RTX 3070 Laptop GPU. It did not block the launch, rendering or tests. The [second-machine check](../../../Task%20Progress.md#task-8-9) remains open. The hidden timing runs perform extra rendering and the Direct3D 11 run overlapped an editor simulation. They cannot establish a foreground frame rate or rank the two graphics modes.
- Only four orders in the 18 openings used the Keep rate, all in C Balanced. The dedicated upgrade check separately confirmed the discounted duration and Food charge. West and east resource output differs even with mirrored priorities. The [hauling comparison](Evidence/Openings/README.md#hauling-control) gives the measured travel distances.
- The owner playtest and independent player feedback remain outstanding. **Stop at Phase 15.** No combat development, military repricing or new expansion is included.
