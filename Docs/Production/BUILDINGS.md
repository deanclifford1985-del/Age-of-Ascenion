# Age of Ascension • Crown and Grove architecture

Design brief for Codex · 41 paired entries · 82 faction concepts including mobile founders and settlement stages. These are proposed names and functions. The pairs describe equivalent gameplay purposes. The count includes upgrades and does not imply 82 separate build-menu choices.

## Start here

- Use the [approved visual direction](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/53c08e0c395db94609f249ab4a414f0f25a85113/Docs/UnitConcepts/ART_DIRECTION.md) and its faction sheets. Inspect the existing [Crown Camp](Sources/Crown-Camp.png) and [Crown Shed](Sources/Crown-Shed.png) modeling references with Git LFS. Camp corresponds to B02 and Shed to B06. This catalog adds design guidance only. Track new concept sheets, models, prefabs and tested builds separately.
- For [task 11.7](../../Task%20Progress.md#task-11-7), prioritize the playable campsite and Lumber Shed. Show blueprint, construction and completed states. Keep door clearance, pathfinding, storage access, the 24-wood reservation and cancellation logic intact. Builders choose jobs autonomously. Test delivery, storage loss, save and reload. Review at near, gameplay and far zoom without labels under 11.8.
- For [10.5](../../Task%20Progress.md#task-10-5) and [10.6](../../Task%20Progress.md#task-10-6), preserve the five-founder quick start. In the wider scenario, the wagon deploys or the seed plants itself. Carry identity, inventory and delivery access through the camp and Keep upgrades. Avoid duplicate founders.
- For new concept sheets, compare the two settlement lines first, then starting economy, military, knowledge and magic, and defenses. Record the building ID, faction and stage with each reference. Keep future gameplay rules separate from visual production.

## Architectural language

**Crown** uses ivory limestone, timber framing, royal blue tiles, gold edging, lion banners and rounded towers. Show the job through moving elements such as mill wheels, sails and working chimneys. Add height and defensive mass as the settlement prospers.

**Grove** grows structures around warm living trunks. Use branching gold supports, white stag motifs, purple blossoms, turquoise windows, vines and waterfalls. Show roots anchoring, boughs unfurling and canopies flowering during construction. Preserve a visible entrance and a clear delivery point.

Match function through silhouettes. An open yard and practice targets identify training. A working timber stockpile marks a wood drop-off. Give the University a broad library silhouette and the Mage Tower a tall magical focus.

## Settlement progression

| ID | Crown | Grove | Function |
|---|---|---|---|
| B01 | Settlement Wagon | Wandering Seed | Mobile founding unit. A walking root creature carries the Grove seed. |
| B02 | Encampment | Sacred Clearing | Founded camp, workforce hub and initial storage |
| B03 | Keep | Heartwood Sanctuary | Fortified settlement center with continuous storage access |
| B04 | Royal Castle | Ancient World Tree | Advanced fortified seat of power |
| B05 | Imperial Citadel | Eternal Tree of Life | Final capital silhouette |

## Economy

| ID | Crown | Grove | Function |
|---|---|---|---|
| B06 | Lumber Shed | Timber Hollow | Local wood deliveries |
| B07 | Lumber Mill | Living Sawmill | Advanced wood processing |
| B08 | Farm | Enchanted Orchard | Food production |
| B09 | Granary | Harvest Hollow | Food storage |
| B10 | Fishing Dock | Lily Pier | Waterfront fishing |
| B11 | Mining Camp | Crystal Hollow | Mineral extraction |
| B12 | Quarry | Stone Grove | Stone production |
| B13 | Warehouse | Root Vault | General storage |
| B14 | Marketplace | Gathering Glade | Trade |
| B15 | Blacksmith | Thornforge | Equipment production |
| B16 | Windmill | Windblossom | Food processing |
| B17 | Cottage | Woodland Dwelling | Housing and population capacity |
| B18 | Well | Sacred Spring | Water supply |

## Military

| ID | Crown | Grove | Function |
|---|---|---|---|
| B19 | Training Grounds | Warrior’s Glade | Basic military training |
| B20 | Barracks | Guardian Hollow | Infantry development |
| B21 | Archery Range | Dryad Sanctuary | Longbowmen and Dryads |
| B22 | Stables | Centaur Enclave | Mounted knights and Centaurs |
| B23 | Siege Workshop | Awakening Grove | Siege engines and Treewalkers |
| B24 | Armory | Barkforge | Weapons and armor upgrades |
| B25 | Military Academy | Warden’s Circle | General development |
| B26 | Command Hall | Elder Council | Military leadership |

## Knowledge, magic and faith

| ID | Crown | Grove | Function |
|---|---|---|---|
| B27 | Mage Tower | Druidic Spire | Caster training |
| B28 | University | Ancient Library Tree | Research |
| B29 | Chapel | Moonwell | Healing and faith |
| B30 | Cathedral | Temple of Nature | Advanced spiritual abilities |
| B31 | Alchemist | Bloom Laboratory | Potions and enhancements |
| B32 | Hero’s Hall | Hall of Ancestors | Legendary hero development |
| B33 | Observatory | Celestial Canopy | Advanced knowledge |

## Defense

| ID | Crown | Grove | Function |
|---|---|---|---|
| B34 | Wooden Palisade | Thorn Wall | First barrier |
| B35 | Stone Wall | Living Root Wall | Improved barrier |
| B36 | Reinforced Wall | Ancient Bark Wall | Heavy fortification |
| B37 | Gatehouse | Living Archway | Controlled passage |
| B38 | Watchtower | Sentinel Tree | Observation |
| B39 | Archer Tower | Thorn Spire | Ranged defense |
| B40 | Mage Tower Defense | Spirit Spire | Magical defense, visually distinct from caster training |
| B41 | Fortress | Elderwood Bastion | Defensive stronghold |

## Additional workshops · M1C

The first 41 pairs retain their IDs. The two newly approved trades use the next two free IDs. The Grove names for these two additions are working names. B15 handles ore and swords, B24 houses improved gear and B23 has a preview in the construction menu for a later siege phase.

| ID | Crown | Grove | Work |
| --- | --- | --- | --- |
| B42 | Fletcher | Bowyer’s Bower | Bows and ranged weapons |
| B43 | Armorsmith | Barkweaver | Armor and helmets |

## Proposed trade building upgrades

The five settlement stages above are separate from the four visual stages proposed for most production buildings. For timber, B06 and B07 are milestones on this example line. Do not charge twice or create duplicate build options from the table alone.

| Stage | Crown | Grove |
|---|---|---|
| I | Lumber Shed | Timber Hollow |
| II | Lumber Yard | Root Workshop |
| III | Lumber Mill | Living Sawmill |
| IV | Royal Timberworks | Elderwood Mill |

Use a larger working area, better tools and more elaborate materials to communicate upgrades. Keep the delivery approach readable throughout.
