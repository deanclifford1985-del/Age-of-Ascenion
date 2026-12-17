# What slows east-bank timber deliveries?

Crownmere 12 · 17 December 2026 · [Original opening results](../Openings/README.md) · [Two-worker shed controls](../Hauling/README.md)

**The east Lumber Shed entrance made the largest difference in this test.** Both banks normally place delivery doors two tiles south of each building. The two test locations are related by a 180° rotation. The delivery doors face the same way. In a separate simulation, turning only the eastern shed entrance north raised deliveries from 560 to 704. That recovered 144 of the 160 missing wood. The release still uses the original south entrances.

## Current rules and actual placement

The [48 opening measurements](Placement.csv) are eight site pairs × two banks × three plans. The first row repeats the six published starts. The next three repeat the placement coordinates from the [haul comparison](../Hauling/README.md). The final four move the first shed by one tile in each cardinal direction. Every pair passed the normal placement rules.

| Shed centers, west / east | Wood west | Wood east | West lead | Loaded steps per trip, west / east | Conservative Keep, west / east |
|---|---:|---:|---:|---:|---:|
| (14, 81) / (146, 79) | 720 | 560 | 160 | 5.422 / 8.357 | 12:48.2 / 17:24.5 |
| (17, 83) / (143, 77) | 536 | 520 | 16 | 9.239 / 9.569 | 18:34.2 / 19:27.6 |
| (22, 85) / (138, 75) | 464 | 440 | 24 | 11.690 / 11.945 | — / — |
| (28, 81) / (132, 79) | 464 | 392 | 72 | 11.690 / 14.592 | — / — |
| (13, 81) / (147, 79) | 736 | 584 | 152 | 5.033 / 7.685 | 12:21.8 / 16:30.3 |
| (15, 81) / (145, 79) | 680 | 536 | 144 | 5.988 / 8.970 | 13:46.5 / 18:14.6 |
| (14, 80) / (146, 80) | 760 | 560 | 200 | 4.684 / 8.471 | 11:51.5 / 17:25.0 |
| (14, 82) / (146, 78) | 672 | 576 | 96 | 6.238 / 7.833 | 14:01.5 / 16:50.2 |

Wood is cumulative physical delivery at ten minutes. Each plan delivered the same wood at a given site. Loaded steps show Balanced. They count movement with wood on completed trips from founding, including the time before the shed opened. The Keep column uses the separate 20-minute continuation. A dash means the Keep had yet to finish at that cutoff.

Moving to (13, 81) and (147, 79) added 16 and 24 wood respectively. The smallest observed gap was 16 at (17, 83) and (143, 77). That placement sacrificed 184 wood west and 40 east. Every plan still recruited at least once by ten minutes. None missed a meal in twenty minutes.

## Experimental entrances

These [12 east-only comparisons](Entrances.csv) use the standard (146, 79) site. South / south is the shipping control. The other nine scenarios changed only the specified doors and their corresponding access, validation and save checks in an isolated copy. They kept the 3 × 3 footprint, map, visible-site checks, seed, starting stock, profession timers, work rates, prices, assignments and decision policy. Later buildings still use their original entrance rules.

| Camp / shed | Wood east | Gap to west | Loaded steps per trip | Balanced soldier | Aggressive soldier | Conservative Keep |
|---|---:|---:|---:|---:|---:|---:|
| South / South | 560 | 160 | 8.357 | 8:54.3 | 6:26.9 | 17:24.5 |
| South / North | 704 | 16 | 5.545 | 8:34.7 | 6:47.9 | 13:03.7 |
| North / South | 576 | 144 | 8.056 | 8:34.7 | 6:25.9 | 17:00.5 |
| North / North | 712 | 8 | 5.449 | 8:35.8 | 6:43.2 | 12:58.9 |

With the stock camp entrance and a north-facing shed, the average loaded trip fell by 2.812 steps. The Conservative Keep finished 260.8 seconds sooner. Reversing only the camp gained 16 wood. Turning both recovered 152 of the missing 160, and the Conservative Keep finished 10.7 seconds after the west.

Improved wood output did not guarantee an earlier soldier. With only the shed turned, the first Aggressive graduation moved from 6:26.9 to 6:47.9. The simulations measure the full downstream effects of worker routing, construction, staffing and admission decisions.

**Recommendation.** Keep the 24-wood trial price. Test a visible choice of shed entrance or a mirrored default on additional seeds before changing live placement. Check the approach tile during blueprint placement, tree clearing, access loss, congestion and save migration. Preserve the door recorded in older saves. These single-map measurements cannot establish a general competitive advantage.

## Reproduction

From the repository root with the pinned Unity 6000.6.9f1 SDK installed, run these commands separately.

```powershell
python -B Review/Production/ConsolidatedM1B/Evidence/Placement/placement.py
python -B Review/Production/ConsolidatedM1B/Evidence/Placement/placement.py --entrances
```

[placement.py](placement.py) copies the production simulation and [opening harness](../../../../../Assets/LivingSettlement/Editor/QAOpenings.cs) to a new folder under `Builds/SettlementChecks`. Its default mode parameterizes the test’s initial shed coordinate only. The optional mode changes [camp access](../../../../../Assets/LivingSettlement/Core/WorkQueue.cs), [door and plot validation](../../../../../Assets/LivingSettlement/Core/Construction.cs) and the corresponding [save check](../../../../../Assets/LivingSettlement/Core/SaveGame.cs) only in that disposable copy. [Probe.cs](Probe.cs) records outcomes and rejects diverging snapshots, events, training receipts and admission states.

All 60 records had identical replays with seven loads in the first ten minutes and four more in the continuation. The default site reproduced the six original economic outcomes. All three experimental south / south controls matched the corresponding placement rows in every field. These extra runs use the .NET simulation. The original [Unity measurements and captures](../Openings/README.md#windows-screenshots-from-the-measured-saves) remain the evidence for gameplay in the Windows player.
