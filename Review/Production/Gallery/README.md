# Unit Showcase

[Unity scene](../../../Assets/Scenes/Unit%20Showcase.unity) · [Unit tracker](../../../UNIT_ASSET_STATUS.md) · [Isolated modeling references](../../../Docs/Production/PROMPTS.md)

All 36 professions and four stages per profession appear in the same gallery. Each sheet below is a fresh Unity camera view with the approved row order and ranks I, II, III and IV from left to right. Use the paired links to compare with the original images at the approved commit. The concept artwork is separate from the meshes and textures in the player.

[Player 1c06b2b](../PlayReview/README.md) adds a [rear inspection](../PlayReview/Angles/Reverse.png), [founder comparison](../PlayReview/Angles/Founders.png), [equipment detail](../PlayReview/Angles/Regalia.png), [walk](../PlayReview/Angles/Walk.png) and [run](../PlayReview/Angles/Run.png). The current [visibility check](Gallery.txt) covers all 432 mesh views. The pose table records the earlier animation inventory.

![144 visible figures in Unity](Overview.png)

## How to inspect a role

Launch the Windows player with `-showcase` or open **Ascension → Art → Open unit showcase** in Unity and press Play. Click a model to focus its four ranks. Use **Previous** or **Next** to change role and **All ranks** to return. The gallery does not load a campaign save.

| Control | What changes |
| --- | --- |
| Up and Down | Focus the previous or next profession |
| Left and Right | Select a pose or the default cycle |
| Q and E | Rotate the figures |
| WASD and wheel | Move the camera and zoom |
| L | Cycle automatic, close, middle and distant mesh levels |
| H and Space | Hide labels and pause motion respectively |
| Home or Escape | Frame the gallery |

## Compare the illustrations and meshes

Open `Crownmere-Comparison.html` in the local handoff folder. Pick a faction, role and rank for an enlarged pair, or switch to the full sheet. The viewer embeds all twelve original PNGs and twelve [Unity captures](../../../Tools/SettlementChecks/ContactSheets.cs). It works offline.

To rebuild the viewer from the Git repository, fetch `art/roster-review-01` and pull the development branch’s Git LFS assets. Run [the comparison script](../../../Tools/SettlementChecks/compare_sheets.py) from the project root with a new output path.

```powershell
python -B Tools/SettlementChecks/compare_sheets.py Builds/Comparison.html
```

## Unity checks

- [18,000 samples](Poses.csv) across 144 variants with three mesh levels and five swaps while carrying wood. The five live civilian roles and the Grove trades use twelve poses each. Other models use three general pose samples or mechanical travel checks. The triangle counts in this table cover the body alone.
- [432 focused checks](Gallery.txt) cover the position, rank group and three detail levels of every actor. [Replay](../../../Tools/SettlementChecks/Gallery.cs) also moves the camera away and returns to verify culling.
- Ranks may share bodies, materials and motion. Visual levels have no influence on hero status, combat or command. Occupations listed for future gameplay are gallery exhibits. The [military career test](../../../Docs/M1B/SERVICE.md) is optional.

## Approved references and Unity results

| Original | Unity | Read from top to bottom |
| --- | --- | --- |
| [Crown-Foundations](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/53c08e0c395db94609f249ab4a414f0f25a85113/Docs/UnitConcepts/Crown-Foundations.png) | [All four ranks](Crown-Foundations.png) | Settler · Ranger · Swordsman · Royal Guard |
| [Crown-Trades](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/53c08e0c395db94609f249ab4a414f0f25a85113/Docs/UnitConcepts/Crown-Trades.png) | [All four ranks](Crown-Trades.png) | Lumberjack · Gatherer · Builder |
| [Crown-Resources](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/53c08e0c395db94609f249ab4a414f0f25a85113/Docs/UnitConcepts/Crown-Resources.png) | [All four ranks](Crown-Resources.png) | Farmer · Fisher · Miner |
| [Crown-Cavalry](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/53c08e0c395db94609f249ab4a414f0f25a85113/Docs/UnitConcepts/Crown-Cavalry.png) | [All four ranks](Crown-Cavalry.png) | Longbowman · Mounted Knight · Royal Paladin |
| [Crown-Command](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/53c08e0c395db94609f249ab4a414f0f25a85113/Docs/UnitConcepts/Crown-Command.png) | [All four ranks](Crown-Command.png) | Archmage · Cleric · Field General |
| [Crown-Siege](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/53c08e0c395db94609f249ab4a414f0f25a85113/Docs/UnitConcepts/Crown-Siege.png) | [All four ranks](Crown-Siege.png) | Catapult · Trebuchet |
| [Grove-Foundations](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/53c08e0c395db94609f249ab4a414f0f25a85113/Docs/UnitConcepts/Grove-Foundations.png) | [All four ranks](Grove-Foundations.png) | Grove Tender · Sprite · Wood Elf Warrior · Bark Guardian |
| [Grove-Cavalry](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/53c08e0c395db94609f249ab4a414f0f25a85113/Docs/UnitConcepts/Grove-Cavalry.png) | [All four ranks](Grove-Cavalry.png) | Dryad · Centaur · Elder Centaur |
| [Grove-Siege](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/53c08e0c395db94609f249ab4a414f0f25a85113/Docs/UnitConcepts/Grove-Siege.png) | [All four ranks](Grove-Siege.png) | Treewalker · Ancient Treewalker |
| [Grove-Command](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/53c08e0c395db94609f249ab4a414f0f25a85113/Docs/UnitConcepts/Grove-Command.png) | [All four ranks](Grove-Command.png) | Druid · Nymph · Grove Warden |
| [Grove-Trades](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/53c08e0c395db94609f249ab4a414f0f25a85113/Docs/UnitConcepts/Grove-Trades.png) | [All four ranks](Grove-Trades.png) | Lumberjack · Gatherer · Builder |
| [Grove-Resources](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/53c08e0c395db94609f249ab4a414f0f25a85113/Docs/UnitConcepts/Grove-Resources.png) | [All four ranks](Grove-Resources.png) | Farmer · Fisher · Miner |

### Crown · Foundations

[Compare with the approved sheet](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/53c08e0c395db94609f249ab4a414f0f25a85113/Docs/UnitConcepts/Crown-Foundations.png). The Settler has empty hands. The Scout wears a hood and carries a bow. Sword and guard kits use different shields.

![Unity models of Settler, Ranger, Swordsman, Royal Guard](Crown-Foundations.png)

### Crown · Trades

[Compare with the approved sheet](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/53c08e0c395db94609f249ab4a414f0f25a85113/Docs/UnitConcepts/Crown-Trades.png). The axe, basket and mallet are separate from the body. Live cargo is driven by the simulation.

![Unity models of Lumberjack, Gatherer, Builder](Crown-Trades.png)

### Crown · Resources

[Compare with the approved sheet](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/53c08e0c395db94609f249ab4a414f0f25a85113/Docs/UnitConcepts/Crown-Resources.png). A wheat sheaf, line and float, and an ore bag distinguish occupations. Straw brims obscure part of the face from above.

![Unity models of Farmer, Fisher, Miner](Crown-Resources.png)

### Crown · Cavalry

[Compare with the approved sheet](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/53c08e0c395db94609f249ab4a414f0f25a85113/Docs/UnitConcepts/Crown-Cavalry.png). Compare the Longbowman and the two types of cavalry. Horses use a separate quadruped chain with a rider.

![Unity models of Longbowman, Mounted Knight, Royal Paladin](Crown-Cavalry.png)

### Crown · Command

[Compare with the approved sheet](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/53c08e0c395db94609f249ab4a414f0f25a85113/Docs/UnitConcepts/Crown-Command.png). Staves, a book and a banner separate the three careers. Robes and cloaks may intersect during a turn.

![Unity models of Archmage, Cleric, Field General](Crown-Command.png)

### Crown · Siege

[Compare with the approved sheet](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/53c08e0c395db94609f249ab4a414f0f25a85113/Docs/UnitConcepts/Crown-Siege.png). Both engines have independent wheels and throwing arms. These are mechanical demonstrations.

![Unity models of Catapult, Trebuchet](Crown-Siege.png)

### Grove · Foundations

[Compare with the approved sheet](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/53c08e0c395db94609f249ab4a414f0f25a85113/Docs/UnitConcepts/Grove-Foundations.png). The smaller Sprite hovers. Its wings distinguish it from the ground troops. Wing tips can overlap nearby figures.

![Unity models of Grove Tender, Sprite, Wood Elf Warrior, Bark Guardian](Grove-Foundations.png)

### Grove · Cavalry

[Compare with the approved sheet](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/53c08e0c395db94609f249ab4a414f0f25a85113/Docs/UnitConcepts/Grove-Cavalry.png). The Dryad is a bow infantry unit. Both cavalry rows have four legs. There is no rider mesh on a Centaur.

![Unity models of Dryad, Centaur, Elder Centaur](Grove-Cavalry.png)

### Grove · Siege

[Compare with the approved sheet](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/53c08e0c395db94609f249ab4a414f0f25a85113/Docs/UnitConcepts/Grove-Siege.png). The Treewalkers wear fitted chest banners and articulated forearm guards. Ancient IV has its own flowering canopy, armor and turquoise details.

![Unity models of Treewalker, Ancient Treewalker](Grove-Siege.png)

### Grove · Command

[Compare with the approved sheet](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/53c08e0c395db94609f249ab4a414f0f25a85113/Docs/UnitConcepts/Grove-Command.png). Druid, Nymph and Warden use different silhouettes. Personal ornaments are easiest to inspect in the focused view.

![Unity models of Druid, Nymph, Grove Warden](Grove-Command.png)

### Grove · Trades

[Compare with the approved sheet](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/53c08e0c395db94609f249ab4a414f0f25a85113/Docs/UnitConcepts/Grove-Trades.png). The male workers share an elven body. The apron and the mallet change the Builder silhouette. The hood and basket identify the Gatherer.

![Unity models of Lumberjack, Gatherer, Builder](Grove-Trades.png)

### Grove · Resources

[Compare with the approved sheet](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/53c08e0c395db94609f249ab4a414f0f25a85113/Docs/UnitConcepts/Grove-Resources.png). The Grove wears floral sprigs and stag livery over a shared elven rig. The fishing rod can disappear behind the figure from some angles.

![Unity models of Farmer, Fisher, Miner](Grove-Resources.png)
