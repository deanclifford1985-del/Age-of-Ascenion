# Crownmere · Windows playtest

**Age of Ascension** · Legacy Defined Games · 17 December 2026 UTC

[Player source 8834698](https://github.com/deanclifford1985-del/Age-of-Ascenion/commit/8834698f7414332d61b7772c389bf499661ee032) · [Launch guide](../../../Tools/SettlementChecks/PLAY.txt) · [Unit comparisons](../Gallery/README.md) · [Performance](../Performance/README.md) · [Readability](../Readability/README.md) · [Balance](../Balance/README.md)

![Ada and Bram at the timber line while Cora works among the berries](Gameplay/05-Cutting.png)

## Try the five-person settlement

Extract the whole **Age-of-Ascension-Crownmere-Windows-x64.zip** folder. Run **Age of Ascension.exe**. The desktop handoff is under `Builds/Crownmere-Phase-11`. This repository carries the Unity source, build instructions and evidence. Use Git LFS to get the assets and recordings.

The verified ZIP is 258,030,285 bytes. Its SHA-256 is `ddb5a5a7825f7cfb49f256ec81221ef21ea64b1a9c1a6bdfa4df784bf391a29f`. A copy of the checksum sits beside the archive. If you have the earlier `63a4a98` player, use a fresh folder for this revision.

1. Pause with **P**. Select a founder on the map or in the roster. Assign Ada and Bram to **Lumber**, Cora to **Gatherer**, Edric to **Builder** and Linn to **Scout** in the shared inspector. The Ranger outfit represents Scout.
2. Select **Place Lumber Shed** and left-click a clear 3 × 3 site. The west bank at **(14, 81)** has a short route to the trees. The door faces south. Resume with **P**.
3. Follow a worker with **Space**. Zoom with the wheel and turn with **Q / E**. The first 24 delivered wood funds the shed. Watch a worker deposit a load before the stock changes. The crew chooses its own routes and stores.
4. Resolve Linn’s exploration choice. Use **Home** to return, **H** to toggle names and distant profession shields, and **F2** to hide panels. Open **Career** to inspect a person. The minimap pans the camera. Civilian right-click orders remain disabled.

The ordinary game starts with five idle people, one working campsite and no extra Scout. Use **Unit Showcase.cmd** to see all ranks and both factions. **Wagon Opening.cmd** and **Career Training.cmd** open opt-in tests with independent saves. **Direct3D 11.cmd** starts the ordinary game on the alternate graphics backend.

## Watch the game

| Video | Content | Recording |
| --- | --- | --- |
| [Crownmere](Crownmere.mp4) | Five founders take jobs, gather, explore, build and deliver to the new store | 59 s · 1,770 frames · [Chapters](Crownmere.tsv) |
| [Unit workshop](Workshop.mp4) | Twelve action states, four Lumberjack ranks, Grove cavalry, both Treewalkers and two siege rigs | 39.2 s · 1,176 frames · [Chapters](Workshop.tsv) |

Both videos use the Windows build at 1920 × 1080 and 30 fps. They have silent H.264 video and an added caption strip. The gameplay camera follows a scripted sequence with 550 production simulation ticks and the real inventory, path and work systems. The workshop is staged for inspection. The [interface captures](Interface/Playtest.txt) separately exercise the player controls. Each video decoded to its expected frame count. In the gameplay recording, 65 axe samples had a maximum gap of 0.455 mm and 24 mallet samples had a maximum gap of 0.492 mm.

| In the settlement | Evidence |
| --- | --- |
| Idle and assigned | [Opening roster](Interface/01-Founders.png) · [Camp](Gameplay/01-Camp.png) · [Strategic map](Interface/01b-Map.png) · [First plan](Gameplay/02-Survey.png) |
| Harvest and transport | [Forestry](Gameplay/03-Felling.png) · [Picking berries](Gameplay/04-Picking.png) · [Axe swing](Gameplay/05-Cutting.png) · [Carrying timber](Gameplay/06-Hauling.png) · [Cleared stump](Gameplay/12-Clearing.png) |
| Construction | [Foundation](Gameplay/07-Frame-1.png) · [Posts](Gameplay/07-Frame-2.png) · [Frame](Gameplay/07-Frame-3.png) · [Joinery](Gameplay/07-Joinery.png) · [Roof](Gameplay/07-Frame-4.png) · [Finishing](Gameplay/07-Frame-5.png) · [Completed shed](Gameplay/08-Shed.png) |
| Finished settlement | [Deposit](Interface/03-Delivery.png) · [Trade route](Gameplay/09-Trade.png) · [Play view](Gameplay/10-Play.png) · [Overview](Gameplay/11-Overview.png) |
| Scouting | [Ranger](Gameplay/05-Scout.png) · [Choice](Interface/05-Discovery.png) · [Two Scouts](Interface/06-Exploration.png) |
| Optional scenarios | [Wagon](Founding/02-Wagon.png) · [Unpacking](Founding/03-Unpacking.png) · [Campsite](Founding/04-Encampment.png) · [Training](Training/03-Training.png) · [Reserve](Training/04-Reserve.png) |

![The builder works on the funded shed](Gameplay/07-Joinery.png)

## Identity, progression and safe delivery

[Five founders in five jobs](Founders.png) shows ID order across each row. Each founder keeps their face, height, colour accents and portrait. Shared body bases, skins and modular sockets allow job changes without replacing the simulation person. Rank changes affect appearance. They confer no command stars or hero status.

In the [live progression check](Progression/Results.txt), Bram earns each stage through deliveries. XP, skill, batch and stock are captured in the log. These are simulation seconds.

| Appearance | Time | Paid loads | Lumber skill | XP | Stored wood |
| --- | ---: | ---: | ---: | ---: | ---: |
| [I](Progression/01-Lumber.png) | 8.1 | 0 | 0 | 0 | 0 |
| [II](Progression/02-Lumber.png) | 172.5 | 13 | 26 | 208 | 104 |
| [III](Progression/03-Lumber.png) | 321.2 | 25 | 50 | 400 | 200 |
| [IV](Progression/04-Lumber.png) | 480.3 | 38 | 76 | 608 | 304 |
| [Returned to Lumber IV](Progression/07-Returned.png) | 489.7 | 39 | 78 | 624 | 312 |

Bram [switched to Gatherer](Progression/05-Gatherer.png) with eight wood in his hands. [Reloading in transit](Progression/06-Restored.png) restored his clothing, sealed cargo and trade history. The depot paid exactly once to the original trade. Changing back restored his fourth Lumber outfit.

![Bram back in his earned Lumber outfit](Progression/07-Returned.png)

## Motion and contact

Each sample exercises real animated joints or mesh vertices. The tests cover selected poses and surfaces. They cannot guarantee that every contour clears a moving cloak, tool or animal at every slope.

| Check | Result | Limits |
| --- | --- | --- |
| [Roster motion](../Gallery/Poses.csv) | 18,000 samples, 144 variants, three detail levels and five role changes with cargo | Twelve action poses on the civilian bodies. Role-specific tests for other units |
| [Grip sockets](Grips.csv) | 50,400 samples across five founders, five roles, four ranks, two loads and three detail levels | Maximum hand-to-handle offset 0.093 mm carrying, 0.559 mm depositing, 0.341 mm in transition |
| [Tool impacts](Impacts.csv) | 3,780 samples on all five founders | Maximum error 1.827 mm for the axe, 0.863 mm for the mallet and 0.254 mm at the grip |
| [Foot contact](Soles.csv) | 3,780 baked mesh samples across twelve actions | Lowest point −0.496 mm per metre of height. Maximum non-running lift 1.039 mm per metre. The run includes a flight phase |
| Planted foot drift | Maximum [before](SlideBefore.csv) 25.135% of body height, [after](Slide.csv) 0.150% | Straight, level reference travel |
| [Blender audit](BlenderAudit.csv) | 37 editable scenes, 35 armatures, 111 packed textures, matching Unity rig hashes | Modular gear and live motion are in Unity |

Wood and berry loads use two hand sockets. An axe meets a real tree. Edric works at the plan’s trestle as the frame changes. [Frame 1](Gameplay/07-Frame-1.png) through [frame 5](Gameplay/07-Frame-5.png) retain the same plot and 24 reserved wood. The live presentation uses soft foot shadows, projected silhouettes and distances for culling and mesh selection. Trees near workers fade. The yard material follows the terrain and fog. The M1A survey scene keeps its own renderer and controls.

## Test record

The checks below overlap in scope. Do not add every row into a single test count.

| Where | Result |
| --- | --- |
| [Edit Mode](Results/EditMode.jsonl) | 6 out of 6 NUnit cases passed. The [simulation suite](Results/Checks.txt) records 98 checks across careers, jobs, harvesting, construction, exploration and integration |
| [Visual gameplay](Gameplay/Results.txt) | 22 passed, including materials prepared before placement, construction, cancellation, storage removal, rebuilding, stumps and save restoration |
| [Career replay](Progression/Results.txt) | 32 passed, including a real Rank IV progression, reassignment, save and deposit |
| [Game view UI](Interface/Playtest.txt) | 34 passed, including selection at two distances, blocked direct commands, two scouts, delivery, reload and reset |
| [Founding](Founding/Results.txt) and [training](Training/Results.txt) | 11 passed in each optional opening. The five Game view scripts above total 110 checks |
| [Endurance](Results/Endurance.txt) | 1,200 simulation seconds, 200 inventory audits, 108 role changes, 24 plans, 8 completed buildings, 20 cancellations or removals, 15 reloads and 6 encounter responses |
| [Paired site tests](Results/Comparisons.txt) | 32 throughput, 16 investment and 24 exploration observations. [Detailed results and controls](../Balance/README.md) |
| [Editor script reloads](Reload/README.md) | 21 settlement checks, 8 M1A checks and 7 showcase checks. The 104 historical map and input checks also repeated cleanly. The recovery code is Editor-only. |
| [Windows build](Results/ReleaseSummary.txt) | StandaloneWindows64, zero warnings and errors. The editor also reported zero current Console errors or warnings |
| Extracted [Direct3D 12](Windows/Release12.txt) and [Direct3D 11](Windows/Release11.txt) | 100 seconds at 4×, 192 wood delivered, 168 free, 80 food, one shed, 6,739 new tiles, three decisions and successful snapshot restoration. [D3D12 frame](Windows/Release12.png) · [D3D11 frame](Windows/Release11.png) |

The package contains two build scenes, **M1B Living Settlement** and **Unit Showcase**. The isolated [Production Review](../../../Assets/Scenes/Production%20Review.unity) remains in the Unity project. The [first comparison build at 63a4a98](Results/BuildSummary.txt) used the same character art and simulation. Its [D3D12](Windows/Extracted12.txt) and [D3D11](Windows/Extracted11.txt) results remain available to compare the load-time change.

### Reproduction

Use Unity 6000.6.9f1. Open **Ascension → Open living settlement**, press Play and run the scripts under [Tools/SettlementChecks](../../../Tools/SettlementChecks) with the Unity CLI targeted at the correct project. Production, Progression, Play, Founding and Training use Play mode. Each returns its results directory. Wait for COMPLETE in its report before the next test. Use a separate clean test session. These checks use disposable slots. Return to Edit mode for the NUnit assembly `Ascension.SettlementTests`, Gallery, ContactSheets, Recognition, Founders, Grips, Impact, Soles and Stride.

For Windows, select **Ascension → Build Windows settlement**. The profile flags, renderer conditions and results are in the [performance report](../Performance/README.md). Use `-verifySettlement` to run the short player check. Use `-recordSettlement` or `-recordWorkshop` for deterministic camera tracks. [EncodeFilm.ps1](../../../Tools/SettlementChecks/EncodeFilm.ps1) uses the recorded JPEGs and chapter table. The [packaging tool](../../../Tools/SettlementChecks/package_player.py) excludes test logs, footage, debug folders and all game saves.

## Sources and production tools

The [28 isolated inputs](../../../Docs/Production/PROMPTS.md) and glTF files are preserved. Higgsfield supplied textured Tripo H3.1 meshes for 12 credits each, 336 credits in total. The separate Tripo command was unavailable. Blender 5.3 ran in isolated processes to protect the open desktop scene. The [export guide](../../../Tools/ArtProduction/README.md) covers the editable rigs and Unity importer. Materials, modular outfits and the job-driven motion code are included in the project. The offline comparison page places each reference and its Unity capture side by side.

The local handoff also includes `Age-of-Ascension-Unity.zip` and `Age-of-Ascension-Blender.zip`. Each archive includes a source manifest. Use the [source packager](../../../Tools/SettlementChecks/package_sources.py) with a clean checkout to reproduce the Unity archive. A Blender export and its audit are required to package the Blender sources.

## Remaining work

- The 36 roles share rigs and some body bases. Five Crown civilian professions are live. Training can equip three additional kits. The remaining roles, including Grove and siege, are gallery studies. The catapult and trebuchet have mechanical rehearsal motion. Combat, command AI and projectile damage remain separate work.
- The source illustrations are richer in layered cloth, boot shape and trim than several high ranks. The founder pool shares two base body shapes. Tools and coats can overlap in short turns. Check the capes, headdresses, creels, hooves, reins and beard in motion before final approval. [Per-rank notes](../../../UNIT_ASSET_STATUS.md) preserve those follow-ups.
- [Maximum zoom](../Readability/README.md) remains the weakest for identifying a profession by silhouette. [Performance](../Performance/README.md) is from one laptop in hidden windows. Foreground hardware input and independent player comprehension are still open. Direct3D 12 logged an info-queue diagnostic on launch. Direct3D 11 completed without it.
- The development Editor printed two outstanding `JobTempAlloc` messages at shutdown after the long interactive session. No such message appeared in the 18 Windows logs from this revision. The [clean rebuild and ten-minute Windows test](../Performance/Sustained/README.md) did not reproduce the warning. A first-minute delay and reload hitches still need investigation.
- Food tracking is live. Food consumption, growth, extra resource work and advanced combat remain outside this player. The 24-wood price, XP rates, path costs and spawns are unchanged. [Task 1.6](../../../Task%20Progress.md#task-1-6) still needs the owner’s environment review.
