# Industrial Economy

[Task Progress](../../Task%20Progress.md#phase-18) · [Buildings](../Production/BUILDINGS.md#additional-workshops--m1c) · [Trial settings](../../Tools/SettlementChecks/Crownmere-trials.example.json)

To start at the first sword, run **Armory Practice.cmd**. This is a paused, normally developed settlement with 11 residents, two Artisans, three graduates, Metal and the Bronze Sword recipe. Press **I**, make a sword and press **P** to start the clock. The practice slot is separate. Reset restores this example. The town has a Farm and Granary as well as all four workshops. The Miner has already delivered the first batches of Stone.

## First commission

In a new settlement, put two founders on timber, one on harvesting, one on building and one on scouting. Recruit a Miner at the Campfire. Once your Scout has found Stone, prioritize it. Build a Cottage for extra beds and a Farm beside a Granary on fertile land. Save at least one minute of food before placing a large recruitment order. As the town expands, move the second Lumberjack to food when their first commitment ends. The existing lumber and stone delivery routes supply industry.

1. Open **Build → Workshops**. Place a Blacksmith and an Armory. Each needs a free south entrance and a Builder. Assign a new resident to Artisan or select one and right-click the finished Blacksmith. The ordinary five-minute commitment applies. Switching workshops is free.
2. Press **I** or choose **Campfire → Armory**. Refine 4 Stone and 2 Wood for 4 Metal. Select Sword and study Bronze for 8 Wood. Research and refining both require the Blacksmith.
3. Use **Make one** to reserve 3 Wood and 1 Metal for a single sword. **Up to five** admits only the quantity you can fund. The queue supports 32 open orders. Open **Orders** for the workers, progress, reservations and cancellation controls.
4. Build Training Grounds and put a free civilian through the normal graduation confirmation. The unit enters permanent service with basic gear. The Armory automatically issues a compatible upgrade if one is available. An Archery Range trains bow users. Add the Fletcher to produce their bows.
5. Open **Distribution** to change priority. Control groups use Ctrl + 1 through Ctrl + 9 in the field. **Soldiers** shows individual gear, attack and armor bonuses. Choose **Manage manually**, return a piece from its present wearer, then select the recipient and issue the available upgrade. Restore automatic issue when finished.

## Buildings and work

| Catalog | Crown | Grove | Wood | Base construction | Function |
| --- | --- | --- | ---: | ---: | --- |
| B15 | Blacksmith | Thornforge | 60 | 24s | Refine Metal, research and make swords |
| B42 | Fletcher | Bowyer’s Bower | 48 | 24s | Research and make bows |
| B43 | Armorsmith | Barkweaver | 60 | 24s | Research and make armor and helmets |
| B24 | Armory | Barkforge | 72 | 30s | Hold finished equipment and manage issue |
| B23 | Siege Workshop | Awakening Grove | — | — | Locked preview pending siege production |

B42 and B43 extend the original 41 pairs. Their Grove names are provisional. Crown workshops use the existing royal roofs, timber and stone palette. The Grove variants use flowering branches and turquoise inlays. They use the same yard, blueprint, map geometry and rendering code as the other buildings. Artisans share the Builder outfit and strike pose from row 3, stages I–IV of [Crown Trades](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/53c08e0c395db94609f249ab4a414f0f25a85113/Docs/UnitConcepts/Crown-Trades.png) and [Grove Trades](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/53c08e0c395db94609f249ab4a414f0f25a85113/Docs/UnitConcepts/Grove-Trades.png). The Artisan’s anvil pin, role, skills and production job remain distinct.

Artisan aptitude uses 40% Intelligence, 40% Dexterity and 20% Strength. The normal natural and earned skill blend determines work rate. Blacksmithing, Fletching and Armorsmithing also improve the corresponding technique. One completed job splits the underlying labor and XP among actual contributors. Waiting, interrupted work and cancellations pay nothing. Technique is a record of that labor and creates no second character payment. Civilian attributes stay fixed. Career Inheritance retains the approved eight conversion rows. A future Artisan conversion would need explicit weights and a versioned graduation record.

## Trial recipes

Each item type advances independently. A study unlocks one tier at its workshop. The base kit includes a sword, bow or caster staff and body armor. Helmets are optional. Staff upgrades and siege production are outside this test.

| Tier | Sword / bow attack | Body / head armor | Study Wood / time | Sword / bow / armor or helmet Wood | Metal per item | Time per item |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Basic | 0 | 0 / 0 | — | — | — | — |
| Bronze | 3 | 2 / 1 | 8 / 10s | 3 / 5 / 2 | 1 | 12s |
| Iron | 6 | 4 / 2 | 12 / 15s | 4 / 6 / 3 | 2 | 16s |
| Steel | 10 | 7 / 3 | 18 / 20s | 6 / 8 / 4 | 3 | 20s |
| Masterwork | 15 | 10 / 5 | 24 / 30s | 8 / 10 / 6 | 5 | 25s |

Body armor costs twice the listed Metal. Refining takes 8 base seconds. Metal represents a usable alloy refined from the current mineral deliveries. Copper, Tin, Bronze, Iron and Steel have reserved material identities. The table uses the single obtainable alloy for all improved tiers. Actual times include travel, available labor and skill. Trial settings are copied at founding and saved with the match.

## Reservations and equipment

Artisans compare jobs using order age, remaining labor, distance, congestion, known hazards, specialization, stock and demand. A worker claims a workshop and one funded order before walking to its door. Multiple workers can serve different workshops. The queue shows open orders in submission order. A workshop priority can change which runs first.

A hold or reassignment releases the bench. Partial work and the reserved inputs stay with the order. Cancellation returns those inputs once. If the last matching workshop is removed, unfinished orders refund. A second suitable workshop can continue an interrupted order. Losing the last Armory suspends item production and issue. Rebuilding reconnects stored items. Research and refining can continue while the Armory is unavailable.

Every piece has one serial. An upgrade returns the displaced piece to storage. Death records the wearer and loss. Battle recovery is a future rule. The save audit checks ownership, jobs, completed item serials, lost pieces and the conservation of delivered wood and stone and refined metal. The displayed rate counts pieces completed in the previous 60 simulation seconds. The time estimate deducts ready stock and assumes the same rate. It ignores future recruitment.

Automatic issue favors the highest tier in stock. A change to priorities affects future issues. It leaves issued equipment with its wearer.

| Policy | Priority |
| --- | --- |
| Balanced | Lowest share of this tier or better, then fewest upgrades. The lowest numbered matching control group counts. Ungrouped troops share the reserve. |
| Elite | Higher command rank, then military XP |
| Strongest | Current Strength, including inherited Strength |
| Frontline | Melee troops, then progress toward the opposing bank |
| Army | Members of the chosen control group first |

Equal candidates resolve by stable person ID. The production counter shows the exact tier equipped. Demand counts eligible soldiers below that tier, so a better item satisfies it too.
