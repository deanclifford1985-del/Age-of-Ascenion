# Campfire balance on Crownmere 12

[Phase 15 handoff](../../README.md) · [All 54 observations](Openings.csv) · [Event log](Trace.csv) · [Replay checks](Replays.csv) · [Earlier e29d766 comparison](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/e29d7662db4ea850e5759f274c0bb89d953e0871/Review/Production/ConsolidatedM1B/Evidence/Openings/README.md)

**Keep A for the owner playtest.** At 10 minutes A filled the planned housing in six of six openings, B in five and C in five. A averaged 236 spendable Food and 446 available Wood. The higher price in C left just 58 Food in the eastern Balanced opening at 10 minutes. By 20 minutes housing capped all three settings. Further growth needs more construction than these plans include.

These are deterministic simulation results from [3c386d2](https://github.com/deanclifford1985-del/Age-of-Ascenion/commit/3c386d260b9ff01a4aebaa63c57754a3d6650142). Eighteen starts produced 174 new residents and 42 graduations. Nobody missed a meal. The earlier release recorded six or seven residents at 10 minutes under its own hiring rules. Its different prices, housing and staffing policy make it a historical reference.

## Matched openings

The clock starts when the wagon finishes founding, 24 ticks into the game. Screenshots include the 2.4 seconds of deployment. Each camp started with 40 Food, 0 Wood, 0 Gold, 0 Stone, five idle founders and eight beds. Fog was active. All optional encounters were deferred. No refugees, outside grants or combat entered the comparison.

- Each opening assigned two Lumberjacks, one Harvester, one Builder and one Scout. The Scout received an edge visit. The first order was manual at founding. The trial then enabled Auto with its 60-second reserve. Normal games start with Auto off.
- Each camp placed the 24-Wood B06 Lumber Shed first, at (14,81) west or (146,79) east. Projects proceeded one at a time. Placement considered known terrain. The same policy ran on both banks with mirrored priorities.
- Even-numbered arrivals became Harvesters and odd-numbered arrivals became Lumberjacks. Resident 11 could mine if an Excavation Site and a known accessible gold vein were ready. Nobody had to switch jobs at five minutes.
- Training used the current 40-Wood, 40-second course. A Lumberjack became eligible for service only after the 300-second profession commitment. A last cargo delivery could change the inheritance preview. The trial confirmed a refreshed award before continuing.

| Opening | Construction priorities after the shed | Service |
|---|---|---|
| Balanced | Cottage → Farm → Excavation Site → Training Grounds → second Cottage when full → Watchtower → Keep | Keep Scout, train two arrivals |
| Aggressive | Cottage → Training Grounds → Excavation Site → Farm → Watchtower → Keep. Bring the Farm forward if food is unsafe. | Train Scout after commitment and a minute of food, then seek three trained arrivals |
| Conservative | Watchtower → Farm → Cottage → Excavation Site → Keep → Training Grounds | Keep Scout, train one arrival |

The second Balanced Cottage depends on demand. In some runs the Watchtower was already under way when the first Cottage filled. The [event log](Trace.csv) records actual starts and completions. All banks first received Food between 10.7 and 12.7 seconds. Exhausting the original three bushes took 120.5 to 395.0 seconds.

## Results at each checkpoint

A costs **25 Food for 30 seconds**, B costs **25 Food for 45 seconds**, and C costs **35 Food for 30 seconds**. No new admission costs Gold. The Keep terms are identical across all settings. Each mean gives equal weight to the six bank and strategy combinations. Stocks exclude reservations. No trainees were still on a course at the three cutoffs. No run hit zero Food.

| Trial | Time | People | Civilians | Soldiers | Food | Wood | Stone | Gold | Housing stall s | Queue idle s | Worker wait % | Keeps |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| A | 10 min | 14.7 | 12.5 | 2.2 | 236.0 | 446.0 | 78.0 | 0.0 | 269.8 | 310.0 | 5.6 | 6/6 |
| B | 10 min | 14.5 | 12.5 | 2.0 | 220.5 | 331.8 | 79.5 | 0.0 | 246.2 | 167.8 | 5.6 | 6/6 |
| C | 10 min | 14.3 | 12.3 | 2.0 | 145.7 | 311.8 | 76.5 | 0.0 | 118.4 | 321.0 | 5.8 | 5/6 |
| A | 20 min | 14.7 | 12.3 | 2.3 | 366.5 | 1541.2 | 120.0 | 104.0 | 869.8 | 910.0 | 9.0 | 6/6 |
| B | 20 min | 14.7 | 12.3 | 2.3 | 397.7 | 1409.5 | 144.0 | 118.5 | 846.2 | 765.0 | 9.1 | 6/6 |
| C | 20 min | 14.7 | 12.3 | 2.3 | 274.0 | 1403.3 | 144.0 | 114.0 | 705.9 | 912.0 | 9.2 | 6/6 |
| A | 30 min | 14.7 | 12.3 | 2.3 | 334.5 | 2483.3 | 124.5 | 160.0 | 1469.8 | 1510.0 | 10.6 | 6/6 |
| B | 30 min | 14.7 | 12.3 | 2.3 | 389.0 | 2330.7 | 147.0 | 192.0 | 1446.2 | 1365.0 | 10.7 | 6/6 |
| C | 30 min | 14.7 | 12.3 | 2.3 | 268.7 | 2317.0 | 144.0 | 192.0 | 1305.9 | 1512.0 | 10.8 | 6/6 |

**Housing stall** counts seconds when a new Auto order could be funded above the reserve and a queue slot was open, but all beds were occupied or reserved. This can overlap a running order. **Queue idle** counts seconds with no progress. Do not sum the two. [Openings.csv](Openings.csv) splits idle time into housing, price, reserve and other reasons in that priority order. Once a plan reaches its housing goal, this includes deliberate inactivity.

**Worker wait** is the average share of civilian time spent waiting, idle, discovering, unloading or blocked en route. It excludes trainees, soldiers and dead people. [Downtime.csv](Downtime.csv) has the reasons by person, cumulative to each cutoff. Delivery and discovery time are included, so the figure is broader than time lost to blocked jobs.

## Recruitment and Keep upgrades

The first two times are exact seconds. First soldier, Keep completion and time below a minute of current upkeep are six-run means through 30 minutes. Minimum Food and peak queue are extremes. Keep arrivals count all six openings in each trial.

| Trial | First order s | First arrival s | First soldier | Keep complete | Under 1 min of Food, s | Minimum Food | Peak queue | Keep arrivals |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| A | 0.0 | 30.0 | 7:36.5 | 7:56.6 | 9.4 | 12 | 4 | 0 |
| B | 0.0 | 45.0 | 7:48.1 | 8:27.5 | 7.7 | 12 | 5 | 0 |
| C | 0.0 | 30.0 | 7:44.3 | 8:31.4 | 39.3 | 2 | 2 | 4 |

Seventeen Keeps finished by 10 minutes. C Balanced east finished at 10:03.1. **Only C Balanced booked new Keep orders**, two per bank. Each cost 22 Food and took 27 seconds. They arrived at 8:46.6 and 9:15.6 west, and 10:32.2 and 10:59.2 east. Elsewhere the available beds were already committed. A separate [mixed queue in the Windows player](../../Gameplay/East/Keep.png) shows one earlier 25-Food quote beside a new 22-Food quote. The two orders kept their own durations.

The longer timer in B reduced idle queue time by keeping the production slot busy longer. It ended with the most Food. C spent about 39 seconds below a minute of upkeep, against about nine for A. This is stock pressure even though the meal counter stayed at zero. Our trials measure this map and staffing policy only.

## Both banks and all three strategies

Population columns show **civilians + soldiers**. Food is spendable stock at 10 / 20 / 30 minutes. The final column gives civilian assignments at 30 minutes in the order **Lumberjack / Harvester / Builder / Scout / Miner**. The [full data](Openings.csv) records each profession, military headcount, queue, stock and timing at every cutoff.

| Trial | Bank | Strategy | First soldier | Keep | 10 min | 20 min | 30 min | Food | Workforce |
|---|---|---|---:|---:|---:|---:|---:|---:|---:|
| A | West | Balanced | 7:10.0 | 7:25.5 | 16 + 2 | 16 + 2 | 16 + 2 | 252 / 335 / 296 | 5 / 8 / 1 / 1 / 1 |
| A | West | Aggressive | 6:23.1 | 6:58.5 | 9 + 4 | 9 + 4 | 9 + 4 | 279 / 490 / 469 | 3 / 5 / 1 / 0 / 0 |
| A | West | Conservative | 8:28.7 | 6:55.2 | 12 + 1 | 12 + 1 | 12 + 1 | 310 / 544 / 542 | 4 / 5 / 1 / 1 / 1 |
| A | East | Balanced | 7:21.4 | 8:59.6 | 16 + 2 | 16 + 2 | 16 + 2 | 170 / 274 / 219 | 5 / 8 / 1 / 1 / 1 |
| A | East | Aggressive | 6:31.5 | 9:07.4 | 10 + 3 | 9 + 4 | 9 + 4 | 164 / 185 / 151 | 2 / 5 / 1 / 0 / 1 |
| A | East | Conservative | 9:44.1 | 8:13.6 | 12 + 1 | 12 + 1 | 12 + 1 | 241 / 371 / 330 | 4 / 5 / 1 / 1 / 1 |
| B | West | Balanced | 7:33.0 | 8:00.6 | 16 + 2 | 16 + 2 | 16 + 2 | 225 / 455 / 460 | 5 / 8 / 1 / 1 / 1 |
| B | West | Aggressive | 6:20.4 | 7:59.5 | 10 + 3 | 9 + 4 | 9 + 4 | 273 / 498 / 479 | 2 / 5 / 1 / 0 / 1 |
| B | West | Conservative | 8:40.6 | 7:06.1 | 12 + 1 | 12 + 1 | 12 + 1 | 281 / 520 / 544 | 4 / 5 / 1 / 1 / 1 |
| B | East | Balanced | 7:48.2 | 9:37.5 | 15 + 2 | 16 + 2 | 16 + 2 | 147 / 245 / 199 | 5 / 8 / 1 / 1 / 1 |
| B | East | Aggressive | 6:26.8 | 9:31.4 | 10 + 3 | 9 + 4 | 9 + 4 | 176 / 210 / 158 | 2 / 5 / 1 / 0 / 1 |
| B | East | Conservative | 9:59.4 | 8:29.6 | 12 + 1 | 12 + 1 | 12 + 1 | 221 / 458 / 494 | 4 / 5 / 1 / 1 / 1 |
| C | West | Balanced | 7:25.7 | 7:53.1 | 16 + 2 | 16 + 2 | 16 + 2 | 132 / 249 / 227 | 5 / 8 / 1 / 1 / 1 |
| C | West | Aggressive | 6:23.6 | 7:53.1 | 10 + 3 | 9 + 4 | 9 + 4 | 219 / 348 / 377 | 2 / 5 / 1 / 0 / 1 |
| C | West | Conservative | 8:36.9 | 7:02.1 | 12 + 1 | 12 + 1 | 12 + 1 | 188 / 338 / 358 | 4 / 5 / 1 / 1 / 1 |
| C | East | Balanced | 7:44.9 | 10:03.1 | 14 + 2 | 16 + 2 | 16 + 2 | 58 / 156 / 105 | 5 / 8 / 1 / 1 / 1 |
| C | East | Aggressive | 6:26.8 | 9:58.4 | 10 + 3 | 9 + 4 | 9 + 4 | 114 / 164 / 140 | 2 / 5 / 1 / 0 / 1 |
| C | East | Conservative | 9:48.0 | 8:18.6 | 12 + 1 | 12 + 1 | 12 + 1 | 163 / 389 / 405 | 4 / 5 / 1 / 1 / 1 |

Balanced filled 18 beds with two Cottages. Aggressive and Conservative filled 13 with one. By minute 20, each strategy met its training target on both banks. At 10 minutes only A Aggressive west had all four soldiers. The Scout conversion also reduced exploration. At 30 minutes A Aggressive had 21,046 known tiles west and 20,046 east. A Balanced and Conservative reached 25,157 on both banks.

## Early versus delayed service

These [six separate controls](Enlistment.csv) wait for a finished yard before recruiting the sixth person. Each branch starts from the same arrival on its bank and runs 420 seconds. No later purchase, construction or discovery payout changes the comparison. The timings below start at that arrival, which came 211.5 seconds after founding west and 258.0 seconds east.

| Bank | Choice | Time to soldier | Worker Wood | Available Wood at end | Inherited points |
|---|---|---:|---:|---:|---:|
| West | Immediate enrollment | 40.1s | 0 | 696 | 0 |
| West | Lumber for 300s, then enroll | 347.7s | 224 | 880 | 7 |
| West | Keep working | — | 295 | 989 | 0 |
| East | Immediate enrollment | 40.9s | 0 | 560 | 0 |
| East | Lumber for 300s, then enroll | 344.1s | 187 | 733 | 6 |
| East | Keep working | — | 252 | 833 | 0 |

Delaying service added 184 available Wood west and 173 east relative to immediate enrollment. The same graduates received seven or six inherited attribute points, respectively. Immediate enrollment produced a soldier about five minutes sooner with no civilian inheritance. [Graduates.csv](Graduates.csv) records the separate 42 awards in the main runs.

## Hauling control

[Throughput](../Hauling/Throughput.csv) compares pairs with or without a working shed over 600 seconds. The separate [investment runs](../Hauling/Investment.csv) include construction and the 24-Wood cost. Shorter trips improved both banks. The poor shed placements left delivery rates unchanged and cost 24 available Wood.

| Bank and shed | Wood/min before → after | Loaded steps/trip before → after | Net Wood after building |
|---|---:|---:|---:|
| West (14,81) | 59.20 → 92.80 | 12.50 → 5.97 | +288 |
| East (146,79) | 49.60 → 75.20 | 16.15 → 8.48 | +216 |
| West (28,81) | 60.00 → 60.00 | 12.47 → 12.47 | −24 |
| East (132,79) | 50.40 → 50.40 | 16.10 → 16.10 | −24 |

## Reproducibility

- [Unity results](UnityRun.txt) and [standalone results](SDKRun.txt) each include 18 original runs, 18 replay runs and six independent enlistment controls. The replay reloaded 10 times through 10 minutes, 14 through 20 and 18 through 30. Every matching snapshot, receipt, event and result agreed within each runtime.
- The [independent audit](CrossCheck.txt) compared 54 records, 1,085 events, 1,873 downtime records, 42 graduations and six controls across runtimes. [Unity hashes](Replays.csv) and [standalone hashes](SDKReplays.csv) refer to each runtime's own serialization. The cross-runtime comparison excludes those two hash fields.
- The extracted Windows game opened [27 west](../Windows/WestReplays.txt) and [27 east](../Windows/EastReplays.txt) checkpoints with its Load control. All resident views matched. Each continuation matched another 150 ticks. The player captures show the A trials at 10 and 30 minutes.
- Use [QAOpenings.cs](../../../../../Assets/LivingSettlement/Editor/QAOpenings.cs) via Unity batch entry point `Ascension.Settlers.QualityChecks.MeasureOpenings`. Run the [standalone harness](../../../../../Tools/SettlementChecks/Program.cs) with `--openings <new-output-directory>`. Run [verify_openings.py](../../../../../Tools/SettlementChecks/verify_openings.py) with the Unity results folder followed by the standalone folder. It can also validate this folder alone.
