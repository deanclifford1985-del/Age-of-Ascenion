# Crownmere M1B verification

**Systems only** · Unity 6000.6.9f1 · Crownmere seed 12 · NVIDIA GeForce RTX 3070 Laptop GPU

[Launch and controls](../../Docs/M1B/SYSTEMS.md) · [Simulation report](Unity-checks.txt) · [Unity Test Framework](UnityEditMode.json) · [Game view replay](Playtest.txt) · [Extended run](Endurance.txt)

## What the player sees

| Fresh start | Construction |
| --- | --- |
| [![Five idle founders and camp](01-Founders.png)](01-Founders.png) | [![Five roles active with 24 wood reserved](02-Construction.png)](02-Construction.png) |
| **Physical delivery** | **Career and proficiency** |
| [![Loaded worker approaching the finished shed](03-Delivery.png)](03-Delivery.png) | [![Career record for the selected person](04-Career.png)](04-Career.png) |
| **An encounter awaiting a choice** | **Two autonomous Scouts** |
| [![One Scout waiting while other work continues](05-Discovery.png)](05-Discovery.png) | [![Exploration under normal fog](06-Exploration.png)](06-Exploration.png) |

These are unedited Unity Game view captures at 1920 × 1080. The replay pauses for inspection and advances production ticks between several events. The simulation times in the log are match times. The replay uses left clicks for both role selection paths, project placement, save, load, decisions and reset. It answers earlier encounters to reach the scheduled checks. It sends right-clicks to the terrain, a tree and the minimap, then compares serialized match state. It also calls the old survey movement API to check the guard.

## Controlled measurements

The test pays 24 wood from real deliveries, completes a shed at **(14, 81)** with its door at **(14, 79)** and then forks that saved state. The camp-only clone removes the completed shed without a refund. Both copies retain the same people, levels, depleted nodes, stock and explored cells. Only Ada and Bram work during the measurement. Each copy runs 1,800 fixed ticks. Construction time and payments precede the sample. Measurements count only newly deposited wood and loaded grid edges of trips completed in the sample. No rate modifier is applied.

| Destination option | Simulated time | Delivered wood | Deposits | Loaded tiles | Wood / min | Loaded tiles / trip |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Camp only | 180 s | 216 | 27 | 263 | 72.00 | 9.74 |
| Camp and shed | 180 s | 432 | 54 | 137 | 144.00 | 2.54 |

The shed doubled gross delivery throughput and cut mean loaded distance by about 74% in this clearing. This is one controlled location and starting state. It cannot establish a universal balance target or the payback time across other placements.

| Comparison | Outcome |
| --- | --- |
| Same carrier, engineered wall on a private map copy | INT 10 chose (16, 80), path cost 190, first eight wood at 12.2 s. INT 95 chose (24, 78), cost 90, first delivery at 8.1 s. A separate store-choice test checks the same principle. |
| Same Scout, starting INT 84, 120 seconds after initial sight, no beacon or relic bonus | Skill 0 revealed 7,777 new cells. Skill 75 revealed 8,140, an increase of 363. Both could gain training during play. |
| Two Scouts for 60 seconds | 7,376 additional cells. The Scouts made 21 and 23 plans respectively. Their active destinations stayed distinct. Replacing all unseen rewards and hidden terrain left the first route unchanged. |
| Five occupations running together | At 153.0 s, 320 wood delivered, 24 spent, 296 free, 120 food, one shed, 10,813 new tiles. All five earned XP. A saved mid-haul match agreed with its uninterrupted twin after 120 additional seconds. |
| Extended deterministic run in both Unity and .NET | 1,200 simulated seconds, 200 inventories reconciled, 108 role changes, 24 blueprints, eight completed sheds, 20 cancellations or removals and 15 reloads. All 856 wood and 128 food delivered reconciled to node losses and trade XP. The role rotation and project sites are scripted stress inputs. |

## Verification record

The Editor, Play mode and standalone runs used the sources in `ee19cd7`. The later development update `11c1217` was integrated at `4ce62f0`. Git confirmed identical Assets, Packages, ProjectSettings and Tools across that merge. The 65 simulation checks and extended run also passed again after the merge with Unity's bundled .NET SDK.

- **65 simulation checks** passed in Unity. The same checks passed through the bundled .NET SDK. **Six Edit Mode cases** group those checks under Unity Test Framework. They are the same tests counted at two levels.
- **30 Play mode checks** passed in the Game view. The observed Console had zero compiler errors, runtime errors or warnings.
- **M1A** passed all [12 map audits](M1A/Catalog.csv), [62 exploration checks](M1A/Exploration.txt), [12 Crownmere crossing runs](M1A/Crownmere.txt), [seven HUD checks](M1A/HUD.txt) and [11 input checks](M1A/Controls.txt). The [starting survey](M1A/Starts.txt) also records the two banks. The original fixtures ran against the historical scene with results redirected away from its saved evidence.

## Windows player

The [strict Windows x64 build](BuildSummary.txt) completed with zero errors and zero warnings from the systems source at `ee19cd7`. The local ZIP is `Builds/M1B/Age-of-Ascension-M1B-Windows-x64.zip`. It contains a launch guide and 185 runtime files verified against the built player. The ZIP is 41,820,404 bytes. Its SHA-256 is `69e846c5e727720f6200133c94de0a1fcaac84aaea194176fe24cfab33b930fb`. Extract it in full and start **Age of Ascension.exe**. The binary distribution stays outside Git.

The [Direct3D 12 run](Windows.txt) used the original build. The [Direct3D 11 run](Windows-DX11.txt) used a fresh extraction of the ZIP. Both exited with code 0 after 100 simulated seconds at 4×. Each started with five idle founders, delivered 192 wood and 80 food, spent 24 wood on one shed, discovered 6,739 new tiles, handled three encounter decisions and restored a snapshot. Both observed 222 of 361 canopy samples and produced byte-identical PNGs. These logs excerpt the test results and omit hidden-window timing data.

[![The Windows player's 3D camera during a delivery](07-Windows-World.png)](07-Windows-World.png)

The standalone checks run with a hidden window. Screen capture initially produced no usable image. The verification flag now requests a frame from the game camera into a separate render target. This revealed that Unity stripped the runtime instancing variants for the forest in an early build. The build command now retains those passes for this player and restores the original project settings afterward. The final camera image excludes the HUD. The six Game view captures above show the HUD and input replay. Neither hidden-window run measures interactive frame rate.

The Direct3D 12 log includes `failed to query info queue interface (0x80004002)`. The renderer still passed. The extracted copy ran without this diagnostic with `-force-d3d11`. The two tests ran on one Windows machine.

## Current limits

- This historical systems build predates the Phase 11 authorization. Characters share the existing Crownmere body and use role labels. The finished shed uses an existing chest and flag. No roster art is in the build.
- Food counts deposits. No consumption, starvation or population growth loop runs yet. Welcoming refugees increases population while the five founders remain the active workforce.
- Career and promotion records are live. Advanced combat, general AI and title-specific abilities are deferred. The [systems guide](../../Docs/M1B/SYSTEMS.md) describes extension points and save constraints.

## Repeat the checks

1. Open the settlement in the pinned Editor. In Test Runner, choose Edit Mode and run `Ascension.SettlementTests`. From the Unity CLI, use `unity command test run --mode editor --filter Ascension.SettlementTests --filter-type Assembly --json`.
2. For the measurement text, run `unity command script eval --code 'return Ascension.Settlers.QualityChecks.RunAll();' --json` in PowerShell. The extended check is `./Tools/SettlementChecks/Check.ps1 -Extended`. Its SDK path is configurable through `-UnityData` and it needs no package download.
3. For the Play mode replay, use a fresh M1B scene at 1920 × 1080. Leave it running with the Game view focused. Run `unity command script eval --file Tools/SettlementChecks/Play.cs --json`. The returned folder under `Builds/SettlementChecks/Play` receives screenshots, a separate test save and a log. Wait for the final COMPLETE line. The replay uses the local Editor toolbar offset and may need recalibration in another layout. Never run it on a match you want to keep.
4. The [original M1A fixtures](../M1A/Tests/README.md) use the exploration scene. Copy their output paths to a fresh test folder to preserve previous review evidence.
5. For a new player, choose **Ascension → Build Windows settlement** outside Play mode. From its output directory run `& '.\Age of Ascension.exe' -verifySettlement -screen-fullscreen 0 -screen-width 1920 -screen-height 1080 -logFile "$PWD\Verification.log"` in PowerShell. Use a fresh log path each time. Add `-force-d3d11` to check the fallback. A normal launch skips the scripted run.
