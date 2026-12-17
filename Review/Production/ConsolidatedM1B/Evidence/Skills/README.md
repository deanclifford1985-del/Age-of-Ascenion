# Job skills and scouting

These are measured ten-minute runs of [the production simulation](../../../../../Assets/LivingSettlement/Editor/QAJobTrials.cs) at ten ticks per second. Use the settlement checks executable with `--skills <output-directory>` to reproduce [48 delivery runs](Labor.csv) and [12 Scout runs](Visibility.csv).

## Matched trips

Each bank used a test copy of map 12 with a level, five-step approach, one productive stand and 2,000 units at the source. Each grade began with identical attributes at 50. Low, middle and high initial practice gave starting effective scores of 20, 50 and 80. Practice and permanent attributes grew normally during each run. The middle food case uses 60 Harvesting and 20 Gathering practice, which blend to 50.

| Product at middle starting practice | Earlier units/min | Current units/min | First eight units, current labor | Current trips |
| --- | ---: | ---: | ---: | ---: |
| Wood | 70.9 | 58.4 | 4.8 s | 68 |
| Berries | 70.1 | 54.4 | 4.8 s | 68 |
| Stone | 66.4 | 27.3 | 14.4 s | 34 |
| Gold | 66.4 | 20.8 | 19.2 s | 26 |

Both banks produced identical figures. Each pickup and completed trip used normal pathfinding, labor, carrying, unloading and XP. Only deposits count. Every run checked for missing or extra goods, ETA drift and repeated credit. The closing remainder includes stock still at the source. The in-transit column is separate.

The [example settings](../../../../../Tools/SettlementChecks/Crownmere-trials.example.json) use eight units as a nominal batch. Partial or larger loads cost proportionate labor. Carry capacity starts at three per resource and gains one per ten Strength. Trial work times for eight units before bonuses are 6 seconds for timber and berries, 18 for stone and 24 for gold. At 100 Mining the last two take 12 and 16 seconds. A 50-point effective score raises active work per second by 25%. The bonus never accelerates fixed crop growth or buys extra produce.

Set `work.comparisonRates` to true to compare the earlier work, carrying, building and Scout rates under the current planner. This setting preserves the current assignments, queue and fog protections. The earlier released game and its opening observations remain separately archived. The nine attribute weight arrays follow the order in [the approved brief](../../../../../Docs/M1B/JOB_SKILLS.md). All calculations use [one scoring function](../../../../../Assets/LivingSettlement/Progression/JobSkills.cs). The practice ledger allocates three quarters to Harvesting and one quarter to the matching method with integer carry. Only the performance blend is adjustable.

## Surveying under fog

One Scout on the original terrain swept the same 26-tile circle, then chose frontiers freely. Each encounter was deferred. The table shows the middle initial practice case. A visible total includes overlapping camp and resident sight only once. Newly discovered tiles include explored memory.

| Bank | Rates | Sweep | Steps | Visible at 600 s | New tiles |
| --- | --- | ---: | ---: | ---: | ---: |
| West | Earlier | 76.1 s | 2,519 | 746 | 23,735 |
| West | Current | 74.3 s | 3,238 | 890 | 24,624 |
| East | Earlier | 113.9 s | 2,530 | 746 | 23,088 |
| East | Current | 54.7 s | 3,260 | 890 | 24,747 |

A solo west Scout originally stalled at 1,870 of 2,121 cells between (55, 60) and (55, 59). The last gain came at 35 seconds. Scouts now remember each observed viewpoint and its reach. New sight can justify a return. The [regression](../../../../../Assets/LivingSettlement/Editor/QAOrders.cs) repeats this search through a save and reload. A separate ridge fixture hid six cells on each bank. All twelve ten-minute runs completed their circles. These measures describe a specific route and map. Higher starting practice does not guarantee more coverage on every route.

## Earlier campaigns

[Six original campaigns](Legacy.txt) verified the old compact and expanded formats. The expanded test used the actual 9870aa3 writer, a completed Farm, Cottage, a sixth person carrying grain and an active berry reservation. The updated loader retained all food XP and paid the outstanding delivery once. V4 saves and backups occupy a separate directory.
