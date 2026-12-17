# Civilian practice on Crownmere

Task [3.7](../../../../../Task%20Progress.md#task-3-7) follows [d2b296f](../../../../../Docs/M1B/PLAYTEST_CORRECTIONS.md). The [prior matched trials](../Skills/README.md) remain available. These are instrumented simulation measurements. The first table isolates progression from the economy. The delivery experiment below includes travel and congestion.

## Matched practice receipts

[PracticeTrials.cs](../../../../../Tools/SettlementChecks/PracticeTrials.cs) ran against [4555fe1](https://github.com/deanclifford1985-del/Age-of-Ascenion/tree/4555fe171fb630d79dde62a4bcddd4fae7bf3d72) with HISTORICAL defined, then against the new calculator. Nine streams × three starting attribute sets × five checkpoints gave **135 paired observations**. Each row has exactly the same work quantity and character XP in [the baseline](Historical.csv) and [the revision](Practice.csv).

| Earned proficiency after productive minutes | 1 | 3 | 5 | 10 | 15 |
|---|---:|---:|---:|---:|---:|
| New curve for every measured trade | 15 | 35 | 54 | 84 | 100 |
| Previous Chopping, Gathering or Farming | 20 | 60 | 100 | 100 | 100 |
| Previous Mining, stone | 6 | 20 | 33 | 66 | 100 |
| Previous Mining, gold | 5 | 15 | 25 | 50 | 75 |
| Previous Hunting | 13 | 40 | 66 | 100 | 100 |
| Previous Fishing | 15 | 45 | 75 | 100 | 100 |
| Previous Building or Scouting | 37 | 100 | 100 | 100 | 100 |

**Tradeoff.** Gold and stone Mining advance faster early on. Wood, berries, grain, Builder and Scout progress is deliberately slower to keep the five-minute and ten-minute checkpoints meaningful. Fishing starts at the same point. Hunting begins slightly faster. Both food specialties then take longer to reach mastery. Natural aptitude still affects work output. Across the 135 revised observations the total change in civilian attributes was zero.

The sampler uses completed eight-unit work batches with partial final loads rounded to whole units, finished 12-second sheds and 60 new tiles per productive second as the survey reference. Hunting and stone mining can finish slightly either side of an exact time mark. Farming measures delivered grain. Crop growth, planting alone, failed hunts, walking, cancelled projects, blocked jobs and elapsed time cannot grant XP. A discovered site is worth its existing 24 character XP and 4.8 seconds of equivalent survey work. The full campaign retains traversal and discovery delays.

[Practice accounting](../../../../../Assets/LivingSettlement/Progression/Practice.cs) records a single budget in quarter milliseconds. Each food method contributes one quarter to its own ledger and three quarters to Harvesting. Each score reads the appropriate fraction of its original work. Generic Harvesting contributes no inheritance. Delivery IDs, recorded construction shares and new fog cells gate awards. A civilian level cannot award Leadership, combat proficiency or command stars. The next-point display uses the same rounded curve as the simulation.

## Ten-minute deliveries

[64 fixed-route trials](Labor.csv) ran on both banks of seed 12. Five loaded steps and five unloaded steps per trip, no stock windfalls. The **current** rows are the proposed work rules. The **prior** rows use the older work-rate setting with today's progression. They are separate from the historical source comparison above. The aptitude pair starts unpracticed and fixes Strength and Agility at 50 for the same capacity and walking speed. Only Intelligence, Constitution, Wisdom and Dexterity change.

| Delivered per minute on either bank | Other attributes 10 | 50 | 90 |
|---|---:|---:|---:|
| Wood | 51.2 | 52.0 | 52.0 |
| Berries | 50.4 | 52.0 | 52.8 |
| Stone | 24.8 | 24.8 | 25.6 |
| Gold | 19.2 | 20.0 | 20.8 |

Each higher-aptitude pair had a shorter first labor estimate. A partial last trip explains tied delivery totals in some columns. [12 additional fog trials](Visibility.csv) tracked step counts, sight and actual discovered tiles through ten minutes. [Practice checks](NextPoint.txt) cover fixed attributes, mixed methods, migration, repeated credit and reload. [Household](Households.txt), [depletion](Depletion.txt) and [farm](Farm.txt) files record six real V2 and V3 imports with cargo.

Run the settlement checker with `--practice output.csv` for the receipt controls and `--skills output-directory` for live routes. Use empty output locations for a new run.

## Player verification

29 Unity EditMode cases passed. The instrumented Windows player passed 134 interaction checks at [1280×720](Small.txt) and [1920×1080](Large.txt), including the roster and connected portrait. [208 measurements](Readability.csv) across four resolutions and four scales had a minimum font size of 14 pixels. These captures precede the follow-up next-point tooltip calculation covered in NextPoint.txt.
