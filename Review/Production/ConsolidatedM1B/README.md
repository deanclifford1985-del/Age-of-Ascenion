# Crownmere M1B · Windows playtest

17 December 2026 · [Player source ea1ad72](https://github.com/deanclifford1985-del/Age-of-Ascenion/commit/ea1ad722dd11f78f37d4f06c2b0afdc32b9bd58d) · [Approved directive d2b296f](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/d2b296f728b947c68d26885399a02489c6696bd8/Docs/M1B/PLAYTEST_CORRECTIONS.md) · [Task Progress](../../../Task%20Progress.md)

**Play the new build in `Builds/Crownmere-M1B`.** The earlier Crownmere-Playtest EXE still runs the previous rules. GitHub contains the source, results and selected screenshots. The playable files, portable ZIP and complete review are on the development PC.

[Opening results](Evidence/Openings/README.md) · [Early or delayed training](Evidence/Openings/README.md#early-versus-delayed-service) · [Bank and shed comparison](Evidence/Placement/README.md) · [Gameplay screenshots](Evidence/Player/README.md#captures) · [Controls](../../../Tools/SettlementChecks/PLAY.txt)

![West bank after ten minutes of the Balanced opening](Evidence/Openings/West-Balanced-10.png)

## Windows playtest

Project folder on the development PC

```text
C:\Users\DeanC\Documents\ChatGPT\Age of Ascension
```

| Purpose | Path from the project folder |
|---|---|
| Start the settlement | `Builds/Crownmere-M1B/Windows/Age of Ascension/Age of Ascension.exe` |
| Transfer the game | `Builds/Crownmere-M1B/Age-of-Ascension-Crownmere-Windows-x64.zip` |
| Compare six openings | `Builds/Crownmere-M1B/Review/Compare.html` |
| Browse other gameplay frames | `Builds/Crownmere-M1B/Review/Gameplay.html` |
| Take observer notes | `Builds/Crownmere-M1B/Playtest.html` |
| Transfer all 47 screenshots, local pages, worksheet and measurements | `Builds/Crownmere-M1B/Crownmere-Review.zip` |
| Reproduce the Unity source | `Builds/Corrections-QA/Age-of-Ascension-Unity-ea1ad72.zip` |

The [263,306,578-byte game archive](Evidence/Windows/Package.txt) contains the executable, its data, runtime libraries, [launch instructions](../../../Tools/SettlementChecks/PLAY.txt), trial example and seven launchers. Extract the whole archive before starting the game. Keep the data and DLLs beside the executable. For an independent playtest, run **First Play West.cmd** or **First Play East.cmd** and give the observer the worksheet. Each practice bank has a separate slot. F8 writes observations locally.

| Archive | SHA-256 |
|---|---|
| Windows x64 | `a4512e540653e3c7d7205163de143d8b06e96b296096740ccd83e5705b967369` |
| Offline review | `fd01f7bbec8d3ae1241edf32b41a5a206d37d2eb17b384a55ed77063ff2e966d` |
| Unity source | `37941e0227a0606a8a7725df5d5947a5ab9dbeb7c368e5cad47dc79f96b91269` |

### First decisions

1. Press **P** to pause. The campsite starts with five idle founders. Assign Ada and Bram to Lumberjack, Cora to Harvester, Edric to Builder and Linn to Scout. The roster and portrait use the same role controls. Right-click a visible job to set a first priority. The person chooses the route and subsequent work.
2. New professions last five game minutes. Retargeting in the same job is immediate. The commitment timer survives cancellation, depletion and reload. Mark unexplored land to assign a Scout. Survey visits and circular searches remain optional. Decide or defer queued Scout Reports.
3. Place a Lumber Shed near trees. Only deposited cargo becomes available. Expand housing, secure food, mine gold and use **Camp** for paid recruitment. A Cottage adds three beds. A funded Builder can upgrade an eligible camp in place. The Keep lowers a new hire from 40 gold and 40 food to 32 of each. These are trial prices.
4. After building Training Grounds or an Archery Range, select an eligible person and open **Training**. Compare current and projected attributes, staffing, lost production where measurable, time and cost. Successful graduation ends civilian employment permanently. [Career Inheritance](../../../Docs/M1B/SERVICE.md) converts eligible earned skills once, capped at 25 per attribute, 45 combined and 100 final. Military XP starts at zero.
5. Use **Menu** for Save, Load, Reset, portraits and UI scale. A reset leaves the disk save alone. V6 reads earlier campaigns when a matching new slot is absent. The [migration tests](Evidence/Migration/README.md) cover earlier work, cargo, choices, records, prior graduates and duplicate awards. The older M1A sandbox remains separate.

## Results

All [six ten-minute starts](Evidence/Openings/README.md) hired residents with mined gold. None missed a meal or finished a Keep in the first ten minutes. Aggressive graduated two soldiers on either bank, Balanced one and Conservative none. All six openings started from the wagon at normal fog with five settlers. No rewards, free resources or rescued families entered those results.

| At 10:00 | People | Food | Available / held wood | Gold | First soldier | Graduated / training |
|---|---:|---:|---:|---:|---:|---:|
| West Balanced | 7 | 75 | 91 / 40 | 16 | 8:35.3 | 1 / 1 |
| West Aggressive | 7 | 67 | 51 / 40 | 16 | 6:29.0 | 2 / 1 |
| West Conservative | 6 | 108 | 311 / 0 | 56 | — | 0 / 0 |
| East Balanced | 7 | 27 | 26 / 40 | 16 | 8:54.3 | 1 / 1 |
| East Aggressive | 7 | 27 | 26 / 120 | 16 | 6:26.9 | 2 / 0 |
| East Conservative | 6 | 70 | 151 / 0 | 56 | — | 0 / 0 |

The first Miner started at 5:00 and delivered 96 gold in each run. A paid recruit who chopped for five minutes before training left the camp with 184 more wood west and 170 more east after seven minutes. Graduation came 302.1 and 306.6 seconds later, with seven and six inherited points respectively. Immediate enlistment yielded no inherited points for this new arrival.

The west received 720 wood and the east 560. The [48 site runs and 12 entrance tests](Evidence/Placement/README.md) traced much of the gap to the eastern shed’s approach. A north-facing shed raised eastern deliveries to 704 with the same camp orientation. The first Aggressive soldier came 21 seconds later in that test. This was a separate simulation. Both banks retain their existing doors, 24-wood shed price and [configurable trial values](../../../Tools/SettlementChecks/Crownmere-trials.example.json) in this player.

## Verification

- **Source and build.** [1,845 inputs](Evidence/Windows/Source.txt) matched their checksums. A long Windows extraction path caused two URP editor files to exceed 260 characters. A new short-path extraction restored both. [All 32 Unity Edit Mode tests](Evidence/Windows/UnityTests.txt) passed there. [Unity 6000.6.9f1 built Windows x64](Evidence/Windows/BuildSummary.txt) with no build warnings or errors. The Editor logged an access-token update diagnostic. The build and tests exited successfully.
- **Package.** Two extractions matched [all 197 file checksums](Evidence/Windows/Files.csv). The separate test copy [opened and closed normally](Evidence/Windows/StandardLaunch.txt) with the default game mode. The user copy contains no test logs or trial overrides.
- **4× gameplay.** The extracted player passed a 100-second scenario at 1920 × 1080 on [Direct3D 12](Evidence/Windows/DX12/Gameplay.txt) and [Direct3D 11](Evidence/Windows/DX11/Gameplay.txt). Both delivered 152 wood, retained 128 available wood and 47 food, built one shed, revealed 7,308 tiles, handled three decisions and restored a snapshot. [DX12](Gameplay/Player-DX12.png) and [DX11](Gameplay/Player-DX11.png) are gameplay camera renders from the packaged game without the HUD.
- **1× controls.** Both runs received 12 queued keyboard or wheel events through Unity’s Input System and passed 55.2 game seconds at normal speed. Each delivered 64 wood, completed a shed, retained 40 available wood and 35 food, and revealed 4,267 new tiles. The [frame verifier](Evidence/Windows/Timing.txt) recomputed the percentiles from 14,521 samples across four views. The normal-view 95th percentile frame interval was 10.110 ms on [DX12](Evidence/Windows/DX12/Summary.csv) and 7.391 ms on [DX11](Evidence/Windows/DX11/Summary.csv). [DX12 events](Evidence/Windows/DX12/Input.csv) and [DX11 events](Evidence/Windows/DX11/Input.csv) measure the time from queuing a test input until the expected state change.
- **Gameplay regression.** The Windows test player passed [1,083 assertions and a 208-view HUD sweep](Evidence/Player/README.md) including both courses and both starting banks. The 9,756 label measurements had no shortening, overflow or intersections. The [opening replay captures](Evidence/Openings/README.md#windows-screenshots-from-the-measured-saves) show the measured saves in the live HUD. The [local capture manifest](Evidence/Windows/ReviewCaptures.csv) identifies the source and checksum of every image.
- **Simulation.** [754 assertions, 20 minutes of stress and 24,000 matched ticks](Evidence/Determinism/README.md) cover conservation and replay consistency. All ten opening and control replays matched after seven reloads each. [M1A](Evidence/Survey/README.md) retains its own scene, map data and controls.

### Remaining checks

The Direct3D 12 log reports an [info-queue diagnostic](Evidence/Windows/StandardLog.txt) on this RTX 3070 Laptop GPU. The automated runs found no rendering failure. Use **Direct3D 11.cmd** if needed. Task 8.9 remains open for another PC. The machine tests used hidden player windows. They do not establish first-time player comprehension or foreground latency. Tasks 9.1 and 9.5 need independent play. The owner’s M1A environment review remains open under 1.6.

Prioritize a [multi-map entrance comparison](../../../docs/NEXT_PHASE.md) before adjusting common prices. Keep the Scout-to-Spy path, advanced command and hero work on the future roadmap.
