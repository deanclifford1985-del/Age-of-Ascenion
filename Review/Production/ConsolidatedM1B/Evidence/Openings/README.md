# Crownmere economic balance

Crownmere 12 · 17 December 2026 · [Approved rules](../../../../../Docs/M1B/PLAYTEST_CORRECTIONS.md) · [Gameplay and save checks](../Regression/README.md)

**Paid recruitment worked on both banks without a lucky discovery.** Aggressive graduated the first soldier just before 6:30. Balanced retained its Scout and graduated a paid arrival by 8:55. Conservative saved for the Keep before building its training yard. No opening missed a meal or finished the Keep in ten minutes.

## Results at 10:00

Times start when the wagon finishes founding. The game clock in screenshots includes 2.4 seconds of deployment. A dash means the milestone had not occurred by the cutoff. Soldiers count graduates only. Wood is spendable stock after reservations.

| Bank and plan | First gold | Paid arrival | First soldier | Residents | Soldiers / goal | In training | Food | Wood | Held | Gold | Idle or waiting |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| West Balanced | 5:28.3 | 7:52.5 | 8:35.3 | 7/8 | 1/2 | 1 | 75 | 91 | 40 | 16 | 12.81% |
| West Aggressive | 5:28.3 | 7:52.7 | 6:29.0 | 7/8 | 2/4 | 1 | 67 | 51 | 40 | 16 | 14.46% |
| West Conservative | 5:28.3 | 7:52.5 | — | 6/8 | 0/1 | 0 | 108 | 311 | 0 | 56 | 17.91% |
| East Balanced | 5:29.9 | 7:54.3 | 8:54.3 | 7/8 | 1/2 | 1 | 27 | 26 | 40 | 16 | 14.31% |
| East Aggressive | 5:29.9 | 7:54.2 | 6:26.9 | 7/8 | 2/4 | 0 | 27 | 26 | 120 | 16 | 16.45% |
| East Conservative | 5:41.4 | 8:37.7 | — | 6/8 | 0/1 | 0 | 70 | 151 | 0 | 56 | 16.53% |

Each camp started with five idle founders, five beds, 8 food, 0 wood, 0 stone and 0 gold. Every plan switched one founder from Lumber to gold mining at exactly **5:00**. One Miner worked for 300 seconds and delivered 96 gold, averaging 19.2 gold per assigned minute. The first order reserved 40 gold, 40 food and one bed while keeping a minute of coverage. All arrivals took 60 seconds. Stone stayed at zero because the Miner prioritized gold. The separate [regression](../Regression/README.md) covers stone, Granaries, rescue and ranged training.

### Supply, depletion and work

| Measurement | West | East |
|---|---:|---:|
| First food delivered | 0:10.7 | 0:12.7 |
| Lowest food | 6 | 5 |
| First tree felled | 0:34.7 | 0:41.7 |
| First berry bush exhausted | 1:02.8 | 1:20.3 |
| Opening trio exhausted | 3:23.8–3:24.0 | 4:23.2–4:23.3 |
| Trees felled / bushes emptied at 10:00 | 30 / 6 | 23 / 5 |
| Wood delivered at 10:00 | 720 | 560 |
| Harvester deliveries, food units | 296–304 | 256 |

The east bank delivered **160 less wood** with the same assignments and mirrored first shed. East Balanced finished five structures and was waiting for Watchtower timber. East Aggressive was still building the Farm, with 120 wood reserved. West Balanced and Aggressive finished six structures each. Both needed more wood for a Keep. Conservative reached the Keep gate on both banks and lacked 49 wood west and 209 east. Aggressive needed 24 more gold for a third intake, plus another 37 food on the east bank.

[All six records](Openings.csv) include stock, tuition, construction, demand and completion counts. [Worker-level waits](Downtime.csv) include idle, waiting, discovery pauses, unloading and blocked movement. The denominator excludes soldiers and active trainees. The reported rate includes workers waiting for blueprints or funding. It is not a measure of lost production from the five-minute commitment alone.

### What the commitment changed

The first accessible gold was known at 0:04.3 west and 0:04.1 east. The switch was blocked for 295.7 and 295.9 seconds. Bram kept working on wood throughout. He was still locked at 4:59.9, then switched at 5:00 while preserving any sealed load. His observed rate before switching was 40 wood/min on both sides.

In the [two no-mining controls](Controls.csv), both settlements stayed at five residents, with no gold and no soldier. Keeping the second Lumberjack raised total wood delivered from 720 to 920 west and 560 to 736 east. This measures the opportunity cost of the switch, including interactions with other workers.

The aggressive Scout met the other tested enrollment gates while locked for a cumulative 55.0 seconds west and 21.7 east. The clock prevented those orders, but neither the blocked Scout nor the blocked Miner candidate was idle during the affected time. Unrelated waits while committed still occurred. The [single-trade tests](../Commitments/README.md) show how a poor opening can strand the workforce.

## Early versus delayed service

**Founder Scout.** Both aggressive openings gave Linn +4 Agility, +7 Intelligence and +2 Wisdom. Waiting at least 120 more seconds before confirming raised that to +4, +8 and +2. Total explored area increased by 2,718 tiles west and 3,984 east. West graduation moved from 6:29.0 to 8:26.6. East moved from 6:26.9 to 8:06.7. The delay changed travel distance as well as practice. [Graduation records](Graduates.csv) list XP, earned trades, applied points, final attributes and tuition. The six bonuses follow Strength, Agility, Constitution, Intelligence, Dexterity and Wisdom.

**Paid arrival.** A separate test branched from the first real Aggressive arrival on each bank. Each copy ran seven minutes after admission with no new purchases or building orders. Existing work continued. Immediate means the first funded opportunity. West needed 3.6 seconds to reach 40 wood. East could enroll on arrival. All six copies passed their reload checks.

| Bank and action | Soldier after arrival | Time in service | Wood from recruit | Total wood delivered | Final available wood | Inheritance |
|---|---:|---:|---:|---:|---:|---|
| West · Enlist immediately | 0:46.8 | 6:13.2 | 0 | 296 | 291 | 0 |
| West · Chop for five minutes | 5:48.9 | 1:11.1 | 204 | 480 | 475 | +4 STR, +2 AGI, +1 CON |
| West · Keep chopping | — | 0:00.0 | 282 | 556 | 591 | No graduation |
| East · Enlist immediately | 0:42.8 | 6:17.2 | 0 | 256 | 202 | 0 |
| East · Chop for five minutes | 5:49.4 | 1:10.6 | 178 | 426 | 372 | +3 STR, +2 AGI, +1 CON |
| East · Keep chopping | — | 0:00.0 | 242 | 490 | 476 | No graduation |

Waiting five minutes retained **184 more wood west and 170 east**, including changes to shared hauling. It cost 302.1 and 306.6 seconds of service. Against continuing to work, immediate enrollment reduced available wood by 300 west and 274 east, including tuition. Neither path missed any food. [Enlistment data](Enlistment.csv) separate personal deposits, settlement output, measured pre-course rates and earned points.

## Separate continuation to 20:00

The [same six plans](BeyondTenMinutes.csv) ran another ten minutes after recording the initial results. No extra stock, Builder or new policy was introduced.

| Bank and plan | Started Keep | Finished Keep | First soldier | Paid residents added | Soldiers | Food | Unmet rations |
|---|---:|---:|---:|---:|---:|---:|---:|
| West Balanced | 16:36.0 | 18:04.9 | 8:35.3 | 2 | 2 | 121 | 0 |
| West Aggressive | 18:39.1 | — | 6:29.0 | 3 | 4 | 54 | 0 |
| West Conservative | 11:16.1 | 12:48.2 | 16:17.9 | 1 | 1 | 184 | 0 |
| East Balanced | — | — | 8:54.3 | 2 | 2 | 17 | 0 |
| East Aggressive | — | — | 6:26.9 | 2 | 3 | 17 | 0 |
| East Conservative | 15:52.9 | 17:24.5 | — | 1 | 0 | 90 | 0 |

Conservative reached the Keep first, with a 276.3-second east-bank delay. West Aggressive reached four soldiers and was upgrading. East Aggressive stopped at three soldiers. East Balanced had two. East Conservative had a Keep and 140 wood reserved for a yard. It had no graduate by 20:00.

## Windows screenshots from the measured saves

Each plan links to the original 1920 × 1080 frame after loading the ten-minute save. The second view shows a career receipt or the twenty-minute Keep.

| Bank | Balanced | Aggressive | Conservative | Additional views |
|---|---|---|---|---|
| West | [Builder](West-Balanced-10.png) | [Scout graduate](West-Aggressive-10.png) | [Food and stock](West-Conservative-10.png) | [Linn’s receipt](West-Aggressive-10-Linn.png) · [Keep](West-Conservative-20-Overview.png) |
| East | [Builder](East-Balanced-10.png) | [Scout graduate](East-Aggressive-10.png) | [Food and stock](East-Conservative-10.png) | [Linn’s receipt](East-Aggressive-10-Linn.png) · [Keep](East-Conservative-20-Overview.png) |

The Windows review player loaded twelve Unity saves through Menu, checked exact tick, roster, admissions and ownership, ran another 150 ticks against a separate simulation and saved and reloaded again. [West](WestPlayer.txt) and [East](EastPlayer.txt) each passed 37 checks. The review player uses separate slots. These are recorded results from the live game. The normal download starts a fresh settlement.

## Reproduction and limits

Run `Tools/SettlementChecks/Check.ps1 -Openings` from Windows PowerShell with Unity 6000.6.9f1 installed. The runner creates a timestamped output directory. For the Editor run, use the batch entry point `Ascension.Settlers.QualityChecks.MeasureOpenings`. The [scenario runner](../../../../../Assets/LivingSettlement/Editor/QAOpenings.cs) and [comparison code](../../../../../Assets/LivingSettlement/Editor/QAOpeningComparisons.cs) use live production ticks.

- Every opening uses two Lumberjacks, one Harvester, one Builder and one Scout, a productive 24-wood shed, one fixed edge visit and normal fog. All reports are deferred. No refugees, chest rewards, combat, grants or bonus income enter these runs.
- Balanced builds Cottage, Farm, Excavation, Training Grounds and Watchtower before the Keep. Eight beds covered both paid arrivals, so no second Cottage was needed. Aggressive prioritizes Cottage and Training Grounds before Excavation and Farm. Food stayed safe at the decision point. Conservative builds Watchtower, Farm, Cottage and Excavation before the Keep and training yard.
- Ten runs were replayed with seven reloads apiece, including 299.9 and 300 seconds. The [Unity hashes](Replays.csv) and [console hashes](SdkReplays.csv) match within each runtime. The runtimes serialize bytes and empty fields differently. All measured fields in [eight tables](RuntimeComparison.csv) agree, including [1,011 event and sample rows](Trace.csv). All six longer runs and the six recruit forks also compare full snapshots. See [timing corrections](../Determinism/README.md).
- Each bank and policy is one deterministic seed, with replays for integrity. This measures the tested routes and building positions. It cannot establish a faction-wide advantage, human win rate or player comprehension.

**Follow-up.** [Eight mirrored site pairs and four east-bank entrance configurations](../Placement/README.md) isolated a major delivery cost on this seed. Turning only the eastern shed entrance in a separate simulation recovered 144 of the 160 missing wood. The Windows build retains its original doors and prices. Repeat the test on other maps before changing placement rules.
