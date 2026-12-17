# Crown workforce · first model review

[Asset tracker](../../../UNIT_ASSET_STATUS.md) · [Approved Crown Foundations](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/53c08e0c395db94609f249ab4a414f0f25a85113/Docs/UnitConcepts/Crown-Foundations.png) · [Approved Crown Trades](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/53c08e0c395db94609f249ab4a414f0f25a85113/Docs/UnitConcepts/Crown-Trades.png)

## Rank I in Unity

![Five textured models with modular equipment in the Production Review scene](review-I.png)

These are Unity camera captures in the separate [Production Review scene](../../../Assets/Scenes/Production%20Review.unity). The source sheets stay in the approved art branch. The full [Blender lineup](line.png) shows the geometry before equipping and posing.

| Left to right | Approved design and comparison | Triangle counts, body only |
| --- | --- | --- |
| [Settler](../../../Docs/Production/Sources/Settler-I.png) | Retains cream rolled sleeves, head wrap, satchel, blue trousers and folded boots. Hands are free per art direction. | 22,978 / 7,200 / 1,850 |
| [Lumberjack](../../../Docs/Production/Sources/Lumberjack-I.png) | Blue checks, kerchief and braces distinguish the trade. The revised shoulder pose exposes the silver edge. Logs appear only on collection. | 23,722 / 7,200 / 1,850 |
| [Gatherer](../../../Docs/Production/Sources/Gatherer-I.png) | Blue hood and ivory apron, separate woven basket and harvest sprig. The basket fills when a real consignment exists. | 23,946 / 7,200 / 1,850 |
| [Builder](../../../Docs/Production/Sources/Builder-I.png) | Leather apron and belt tools, wooden mallet and rolled plans. Tool head and grain are individually modeled. | 23,900 / 7,200 / 1,848 |
| [Ranger](../../../Docs/Production/Sources/Ranger-I.png) | Forest-green cowl, separate mantle, quiver, fletching and curved bow. This is the visual name of the Scout. | 23,892 / 7,200 / 1,850 |

## Motion checks

![Working poses in the isolated Unity scene](review-work.png)

![Moving from the side at the intermediate mesh resolution](review-run.png)

The first running pass revealed a skirt fold influenced by the wrist. The Blender weighting pass now excludes the hem and spreads its movement across both thighs. We moved the axe and mallet up while carrying to avoid dragging them on the ground. The finger grips are approximate. The isolated screen has no interaction targets. Check contact with trees, shrubs, doors and construction in the settlement separately.

The first Editor capture with post-processing enabled failed on a later camera request because the URP color lookup volume had been unloaded. The review camera now renders without post-processing. The three frames on this page were captured after that fix. These are development comparisons, independent of the owner's environment review in Task 1.6.
