# Civilian assignments and profession commitment

Task [3.8](../../../../../Task%20Progress.md#task-3-8) implements the [approved continuation](../../../../../Docs/M1B/PLAYTEST_CORRECTIONS.md). See [controls](../../../../../Docs/M1B/SYSTEMS.md#choosing-a-profession), [command logic](../../../../../Assets/LivingSettlement/Core/ContextOrders.cs) and the [52 recorded checks](Commitments.txt).

The five-minute rule begins with an actual profession change. Both banks rejected the switch at 299.9 seconds and accepted it at exactly 300.0 seconds. At the first legal switch the west founder had delivered 168 wood in 21 trips and the east founder 136 in 17 trips, counting any load carried into the new job. The load retained its original profession. Retries, project cancellation, reservation conflicts, scout cancellation, training, blocked tasks, invalid terrain, missing tools and reload did not shorten a commitment.

## All five founders choose one job

These five-minute runs on Crownmere seed 12 use the [production command gate](../../../../../Assets/LivingSettlement/Editor/QACommitments.cs), no buildings or starting-stock grants, a mid-lock reload, and immediate deferral of reports. Waiting includes unavailable jobs and exhausted sites. This measures time in Idle or Waiting during the lock, without attributing every wait to the lock. Each bank has 1,500 worker-seconds. Shortfalls are individual food units missed. The trial does not impose starvation deaths.

| Job | West wait | East wait | Delivered west / east | Missed food on each bank |
|---|---:|---:|---|---:|
| Builder | 1,498.5 s | 1,498.5 s | None | 67 |
| Miner | 1,498.5 s | 1,498.5 s | None | 67 |
| Lumberjack | 0.0 s | 0.0 s | 722 / 602 wood | 67 |
| Harvester | 1,269.9 s | 1,205.8 s | 144 / 144 food | 0 |
| Scout | 194.7 s | 264.6 s | No goods, 25,031 known cells each | 67 |

Without a blueprint or timber, Builders have no job. Miners see no starting deposit. Five Harvesters exhaust the known fruit without a Scout. All five cases allowed a new trade after 300 seconds. The player receives a warning before assigning everyone to one trade. There is no exemption.

Older component tests deliberately place a worker in an eligible pre-timer state to preserve short mid-cargo, report and career-history fixtures. This is confined to test code. The timed commitment suite, randomized 20-minute endurance run and timed openings use live restrictions. There is no health or repair system in this milestone, so repair has no valid target yet.

## Windows verification

- [1280×720](Small.txt) and [1920×1080](Large.txt) each passed 27 checks against the live HUD. The quarter-second 4× test exposed a floating-point tick undercount. The player now accumulates fractional ticks. The rerun also verifies the countdown and skill control no longer overlap.
- Final runs with the [last-worker warning](LastWorker.png) passed [33 west 720p](West-720.txt), [33 west 1080p](West-1080.txt) and [35 east 1080p](East-1080.txt) checks. On the east bank, H hid two labels over the intended targets. The same terrain was used throughout.
- Original HUD regression passed 135 checks at [720p](Interactions.txt) and [1080p](Interactions-1080.txt) and [expanded settlement playthrough](Settlement.txt) passed 159 at 1080p. The latter includes both military buildings, settlement reset, clearing, family intake, charts, encounters and paused reports. Separate enrollment confirmation and inheritance have their own later milestones.
- Unity 6000.6.9f1 passed all 30 EditMode cases. The settlement checker passed 651 checks. The extended run audited inventory 200 times across 1,200 simulated seconds with 15 role changes and 15 reloads.

| Before a change | During a commitment | At expiry |
|---|---|---|
| [Tree offer](ProposedJob.png) | [Different job blocked](Committed.png) | [Retain the load](DeliveryFirst.png) |
| [Scout into fog](SurveyCircle.png) | [Same job, new tree](FreeRetarget.png) | [Training restriction](TrainingLock.png) |
