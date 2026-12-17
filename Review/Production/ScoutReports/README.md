# Scout Reports · first acceptance

[Source 9870aa3](https://github.com/deanclifford1985-del/Age-of-Ascenion/commit/9870aa35156265e266ce3d2b23e732dbb435fcf7) · [Tracker](../../../Task%20Progress.md#task-6-6) · [Consolidated brief](../../../Docs/M1B/PLAYTEST_CORRECTIONS.md)

In the two-Scout replay, Ada's camp and Linn's ruins arrived on the same tick at 4×. Time stopped at tick 1. Deferral released Ada, kept the pin and opened the second report. The same camp became affordable after workers finished a Cottage and delivered food. The terms changed from 5 beds and 12 food to enough room and food for all three people. One confirmation consumed 36 food.

| Captured in the Windows player | 1280 × 720 east | 1920 × 1080 west |
|---|---|---|
| Two discoveries, first report | [Camp](East/Report-Ada.png) | [Camp](West/Report-Ada.png) |
| Second report | [Ruins](East/Report-Ruins.png) | [Ruins](West/Report-Ruins.png) |
| Pending plus deferred after load | [Map](East/Report-Reload.png) | [Map](West/Report-Reload.png) |
| Updated terms | [Ready](East/Report-Ready.png) | [Ready](West/Report-Ready.png) |
| Partial observation | [One defender](East/Report-Crypt.png) | [One defender](West/Report-Crypt.png) |
| Earlier sighting | [Last seen](East/Report-Stale.png) | [Last seen](West/Report-Stale.png) |
| Standard Scout encounter | [Chest](East/Choice-Chest.png) | [Chest](West/Choice-Chest.png) |
| Standard guarded entrance | [Crypt](East/Choice-Crypt.png) | [Crypt](West/Choice-Crypt.png) |
| Standard refugee encounter | [Family](East/Family.png) | [Family](West/Family.png) |

The first six rows use controlled starting positions in a disposable Windows replay. Only the partial crypt fixture adds a visible swordsman and a hidden archer. A saved view never revealed the archer. Unloading a report discards its image. The map and observation time remain available after loading. The standard map has guarded crypts without individual defender actors. The shared-clock check exercises local pause isolation only.

The probes use genuine Unity Input System devices and native gameplay frames. A missed placement and a missed training Close in earlier attempts led to an isolated test-device update before each game frame, explicit pointer assertions and an additional placement-mode check. The game uses its normal input loop. The replays verified [160 checks west](West.txt), [160 east](East.txt), [112 general interactions](Interactions.txt), [384 simulation checks and a twenty-minute audit](Checks.txt) and [22 Unity tests](Unity.txt). The early role names and opening economy here identify the state before job consolidation. Later playtests should use the latest build linked from the tracker.
