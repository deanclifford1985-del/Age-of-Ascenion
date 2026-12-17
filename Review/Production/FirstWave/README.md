# First workforce and Grove review

These are Unity renders and Play mode captures. The [Rank I comparison](../Crown/README.md) preceded the expanded gallery. [The approved references](https://github.com/deanclifford1985-del/Age-of-Ascenion/tree/53c08e0c395db94609f249ab4a414f0f25a85113/Docs/UnitConcepts) remain unchanged.

| Check | Evidence | Result |
| --- | --- | --- |
| Founders | [HUD](01-Founders.png) · [close camera](01-Camp.png) | Five idle people with the new camp, supplies and no free Scout. |
| Building | [Site and stock](02-Construction.png) · [workbench](07-Frame-4.png) | Builder claimed a real 24-wood project and worked at the southern access tile. |
| Delivery | [Ada delivers eight wood](03-Delivery.png) · [shed](08-Shed.png) | A completed shed receives a loaded worker. No stock credited at cutting. |
| Four civilian ranks | [Crown](rank-wall.png) | Five professions with equipment changes, visible insignia and trim. |
| Grove | [First seven](grove-first.png) · [Centaurs](grove-horse.png) · [forest roles](grove-folk.png) · [Ancient Treewalker](ancient-row.png) | Four legs and a torso for cavalry, Dryads carry bows. Ancient IV has its own canopy, bark beard, antlers and stag livery. |
| Unlabelled mixed formations | [Middle distance](mixed-mid.png) · [far](mixed-far.png) | Color, canopy and four-legged silhouettes remain distinct further back. Small tools and rank trim become hard to distinguish. Independent recognition testing remains open. |

### Scope and limits

* [30 Game view checks](Playtest.txt) and [19 production checks](Results.txt) passed on Unity 6000.6.9f1. Each starts in a fresh settlement. The first sends UI events and uses a disposable save slot. The second selects roles and a site, then advances real ticks between camera samples. It checks all construction stages, cancellation before and after opening, reuse, escrow, snapshot and person IDs. Neither measures interactive frame rate.
* [8,100 sampled poses](Poses.csv) passed topology, material, joint bounds, motion and three-level detail checks across 48 variants. The five civilian professions exercised all twelve actions and five additional swaps with wood cargo. Other roles exercise idle, walk and run. These checks do not prove hand contact, realistic gait or silhouette recognition.
* Skills 0, 25, 50 and 75 select visual ranks I–IV. An idle person uses their strongest current civilian skill. These are adjustable presentation thresholds. The simulation retains independent profession, command and hero state. The same person keeps a stable actor, name, stature and complexion. Female trade variations share a body with different dyes and tools, while male roles currently use related sculpted heads.
* The initial camera pass showed canopy overlap, a gap behind a basket, close clothing intersections and repeated faces. The current lighting uses painted relief and contact shadows. The isolated gallery has no battle simulation.
* Run `Tools/SettlementChecks/Play.cs` and `Tools/SettlementChecks/Production.cs` via Unity CLI script eval in the 1920×1080 Game view, starting each on a fresh M1B settlement. Use `Ascension.Workshop.WorkshopChecks.Check()` in Edit mode. Later revisions may add gallery rows.
