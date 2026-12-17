# Cross-runtime movement and visibility

The initial 10-minute Unity and .NET results agreed on stock, admissions and military count. The east aggressive Scout nevertheless earned one fewer XP in Unity. Eight fewer explored tiles appeared in that result. In a longer west run the Builder could start the Keep four tenths of a second earlier. Replaying in either runtime alone hid the discrepancy.

## Reproduction and fix

1. A half-tile ray could round to different cover tiles after a single-precision calculation. [Observation](../../../../../Assets/LivingSettlement/Core/Observation.cs) now divides exact integer coordinates with even tie breaking. Mirroring a ray or sampling it backwards preserves its cells.
2. A worker could reach the end of a tile at progress 0.999996 on one runtime and cross it on the other. [Movement](../../../../../Assets/LivingSettlement/Core/WorkQueue.cs) advances by whole units of 0.0001 travel cost per tick. It preserves residual travel on the next tile and the fractional save field. Travel speeds, terrain costs and paths use the existing rules.
3. After 1,024 seconds, adjacent float times could differ by more than the old retry tolerance. Queue and unloading checks now use the original hundredth-of-a-second resolution. A 1,034.6-second retry occurs at tick 10,346. A 1,034.61-second retry still waits.

[Grid and scheduling tests](../../../../../Assets/LivingSettlement/Editor/QASkills.cs) passed within [754 simulation assertions and a 1,200-second stress run](Extended.txt). Timing values and economic prices remain experimental.

## Independent check

The [tick comparison](TickComparison.csv) counts frames of simulation with a difference in each measured field, once per tick even if multiple founders differ. Before and Grid cover 6,000 ticks on east Aggressive and 11,200 on west Balanced. Grid includes the first two changes. Final extends both runs to **12,000 ticks each**.

All 24,000 final ticks agree on explored-cell count, delivered wood, food and gold, and the five founders' positions, next cells, actions, tickets, cargo and XP. Decimal display rounding of sub-tile progress, work durations and retry times can still differ between runtimes. The comparison uses discrete gameplay results. Replay tests compare full snapshots within each runtime.

[Trace.cs](Trace.cs) is an optional diagnostic from the disposable checkout. It extends the Editor partial class or can replace the console entry point in a test copy. It is outside Assets and excluded from normal builds.
