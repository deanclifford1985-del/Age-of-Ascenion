# Script reload and map regression

**Result** · Six in-play assembly reloads across three scenes in Unity 6000.6.9f1. The final runs passed all 36 explicit checks. The five M1A regression reports also matched the archived systems results line for line. The owner’s [environment review](../../../../Task%20Progress.md#task-1-6) remains open.

## Failure and correction

Recompiling during Play left the serialized world alive while Unity discarded the elevation table, job dictionary, renderer batches and event subscriptions. Subsequent frames repeatedly failed in `Basin.Pos` and `Settlement.Node`. A new play session cleared the symptom. Earlier camera tests also reported a skinned mesh stride error when a camera rendered before a detail change was ready. The field timing test now submits its camera at frame end.

The [Editor-only recovery code](../../../../Assets/LivingSettlement/Presentation/PlayReload.cs) keeps the live meshes and camera. It reconnects the survey’s landmark references, rebuilds terrain lookups and restores the settlement from an in-memory snapshot. It recreates the generated actors and sites and reconnects role changes. The showcase reconstructs its performers under the existing camera settings. No campaign slot, saved scene or player rule changes during this operation. The temporary data covers a normal script reload, with the same map, save format and compatible types.

## Tests

| Session | Checks | Observations |
| --- | ---: | --- |
| [Living Settlement](Settlement.txt) | 21 | At tick 391 Bram carried 8 wood in batch 2, the first batch was paid and 24 wood was reserved. The first reload kept that state. Reassignment changed his outfit. The next reload kept that state too. The load paid once and the finished shed consumed exactly 24 wood. After 600 ticks the entire snapshot still matched the control. |
| [M1A Exploration](Exploration.txt) | 8 | Retained the east bank, exact fog mask, 50 gold, a claimed chest and an open refugee choice. The pending reference pointed at the real map entry. Two responses awarded the group once. Restart cleared the state. |
| [Unit Showcase](Showcase.txt) | 7 | Kept the selected Ancient Treewalker group, walk pose, angle, label and middle detail settings. The four ranks had skinned meshes and materials. Returning to the full view restored 144 visible actors. |

A second fresh settlement repeated the two reloads at a different starting tick. The first version of the diagnostic compared the numeric application domain ID. Unity reused that number. The retained fixture writes a temporary in-memory marker and requires it to disappear, while the Editor session marker survives.

After the M1A reload, the original [12 map audits](../../../M1B/M1A/Catalog.csv), [62 exploration checks](../../../M1B/M1A/Exploration.txt), [12 crossings](../../../M1B/M1A/Crownmere.txt), [7 interface checks](../../../M1B/M1A/HUD.txt) and [11 controls](../../../M1B/M1A/Controls.txt) were rerun. The harness redirected output to a separate test directory. The original scripts and published baselines are intact.

The final Editor Console reported zero current errors and zero warnings. Historical buffer entries remained. The local Editor log after the last Windows build contained six requested assembly reloads and zero occurrences of `NullReferenceException`, `Rendering stopped`, `ArgumentOutOfRangeException` or `SearchDatabase`. This is a clean repeat for the old Unity indexing issue. Its original cause remains unconfirmed.

## Repeat

Use a fresh disposable Play session in each scene. Wait for compilation, for the scene to resume and for several frames to draw between script invocations. Target the intended Editor explicitly.

- Run [PlayReload.cs](../../../../Tools/SettlementChecks/PlayReload.cs) three times in **M1B Living Settlement**. The first two calls request a real script reload. The third compares outcomes.
- Run [SceneReload.cs](../../../../Tools/SettlementChecks/SceneReload.cs) twice in **M1A Exploration**. The fixture seeds two encounters to exercise consumed and pending references. Run it twice in a new **Unit Showcase** session.
- Use `unity command script eval --file Tools/SettlementChecks/PlayReload.cs --project-path .` from the project root, substituting the second filename as appropriate. The reports go under `Builds/Production/PlayReload`. Only plain test results are published here.
