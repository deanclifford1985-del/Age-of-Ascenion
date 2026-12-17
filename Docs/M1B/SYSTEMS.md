# Crownmere settlement playtest

This slice starts on Crownmere, the west bank of seed 12. The opening has a founded campsite, Ada, Bram, Cora, Edric and Linn. Everyone starts idle. There is no survey pawn. The historical M1A sandbox remains a separate scene with its original controls.

[Crownmere interface and tests](../../Review/Production/CrownmereUI/README.md) · [Earlier gameplay checks](../../Review/Production/Acceptance/README.md) · [Unit Showcase](../../Review/Production/Gallery/README.md) · [Windows performance](../../Review/Production/Performance/README.md)

## Open the match

- In Unity **6000.6.9f1**, select **Ascension → Open living settlement**, then press Play. The saved scene is [M1B Living Settlement](../../Assets/Scenes/M1B%20Living%20Settlement.unity).
- For Windows x64 use **Ascension → Build Windows settlement** in Edit mode. This packages the living settlement and the [Unit Showcase](../../Assets/Scenes/Unit%20Showcase.unity) in a new timestamped folder under `Builds/M1B`. The project-wide scene list stays unchanged. Keep the executable beside its data folder and Unity libraries.
- Run `Age of Ascension.exe` for the standard game. Use `-showcase` for the [interactive gallery](../../Review/Production/Gallery/README.md), `-wagon` for a founding party or `-training` for the reserve careers. The supplied Windows ZIP includes a launcher for each mode. Use the separate `-force-d3d11` launcher if the default graphics driver has trouble starting.
- Select **Ascension → Open exploration sandbox** in Edit mode to replay M1A.

## First run

1. Click **Pause** for setup. Choose a roster row or click a visible person or their role label. Both open the same bottom-center profession selector. Click empty terrain or the close button to clear selection. Assign Ada and Bram to **Lumber**, Cora to **Gatherer**, Edric to **Builder** and Linn to **Scout**.
2. Open **Build** at the lower right and choose **Place Lumber Shed** and point to the clearing west of camp just north of the first trees. The benchmark uses tile **(14, 81)**. Click when the preview shows nine green cells and a gold door. The door faces south. Press **Esc** to leave placement.
3. Resume. A blueprint can wait for funds. Wood becomes spendable at a real storage entrance. When 24 wood is available a Builder can claim the funded project. The reserved amount remains separate until the shed opens. Reopen Build to check progress, view a site, switch projects or confirm cancellation. Cancel an unfinished site to release its reserve. Removing a completed shed gives no refund.
4. Follow a worker and open **Career record** to check destination, activity, cargo, attributes, trade proficiency and XP. Change a loaded worker to Idle and watch them finish that delivery. The original profession receives the XP.
5. **Activity log** shows recent events, deliveries and average loaded trip length. **Career history** includes lifetime accomplishments. In **Hero eligibility**, use **Next path** to change the preferred title and view its requirements before nomination.
6. The Scout searches known reachable edges. At chests, ruins, refugees and unlocked crypts choose **Review choice** and select a response. Escape leaves the decision available. Only the discoverer waits. Informational sites are recorded automatically. Welcoming three refugees increases population, while the five-person workforce remains unchanged.

| Control | Effect |
| --- | --- |
| Left click a person, label, distant shield or roster row | Inspect and choose a role |
| Click or drag the minimap | Pan without revealing terrain |
| WASD, Q / E, mouse wheel | Pan, rotate, zoom |
| Space or Follow | Center on and follow the selected person |
| Home, F, P | Center on camp, toggle soil, toggle pause |
| H, F2 | Toggle names and profession shields, or toggle the panels |
| Pause, 1x, 2x, 4x | Set simulation speed |
| Esc | Dismiss the top confirmation, filter or panel, cancel placement, then clear focus or selection |
| Hide, Show, wheel, Page Up and Page Down | Collapse, expand or scroll the roster |
| Tab, Shift + Tab or arrows, Enter or Space | Move keyboard focus and activate the focused control |
| F3 | Developer details and planning log, including batch IDs, cells and internal routing costs |
| Menu → Save, Load, Reset | Save locally. Click twice within six seconds to load or reset |
| Menu → Interface scale | 85%, 90% by default, 100% or 110%. The camera zoom stays fixed |
| Menu → Portraits | Switch between illustrated and original founders. Faces follow persistent IDs |

The interface preferences stay local across sessions and resets. Menus leave time running. Press **P** to pause and press it again to resume the previous speed.

Beyond orthographic size 18, the shield symbols show the worker’s job. Look for an axe, berries, a mallet or a compass. Select a shield to open that person’s usual inspector. **H** hides them with the labels.

Hover a shield to link its action with the roster. The top bar shows **Available wood** after reservations. **Reserved wood** is the portion already held for construction. The activity log counts goods in transit separately from both balances. A Builder’s wait message follows available wood even between job searches.

Choose **Compare** in the roster. A column heading sorts in either direction. The row below the headings sets minimum values. **Role** means the current profession. **Skill** can show a previous profession. For example, select Gatherer under Role, Lumber under Skill and a minimum skill of 1 to find former woodcutters currently gathering. **Clear filters** restores all living named residents. Clicking a result selects that person in the same inspector. The simulation and planner keep their original order.

Speed is terrain cost per second under the current load and activity. Stars are command rank. A title qualification uses the preferred path shown on the career card. The eligibility column never grants an appointment, nomination or title. Readiness can change with skills, deliveries and new decisions.

Right-click has no civilian command. There is no waypoint or targeted harvest, movement, construction or exploration mode. A blueprint supplies a site to the settlement. No worker is selected for that site.

## State and simulation

The fixed step is 0.1 simulation seconds. People retain stable integer IDs, names, aptitude, potential, chronological role history, XP per trade and total XP. The four active professions have independent proficiency. The presentation keeps one actor and portrait per founder ID. On `Settlement.RoleChanged` the actor changes clothing, tools and motion. Hair, stature, complexion and personal ornaments identify each founder. Skills below 25 use outfit I. At 25, 50 and 75 the profession unlocks outfits II, III and IV. An idle founder displays the highest civilian trade tier. This has no effect on command, hero status or career eligibility.

Harvesting, unloading, site progress and movement feed animations at render time. The axe targets the trunk and the mallet targets the workbench. Hands follow the handles of a loaded basket or timber sling. During reassignment, cargo continues to be visible until the original stack is paid. B02 stores camp supplies. The B06 work site changes from a plan through five construction stages to an open Lumber Shed. These visual changes use the existing map, 3 × 3 footprint, south entrance and 24-wood cost.

The queue is indexed by stable ticket IDs. Trees and berries enter the queue on first sight. A claim covers the node and the adjacent work tile. A role change releases the claim and cancels the route. A sealed stack, identified by owner and monotonically increasing batch number, takes priority over the next assignment. Only an active, compatible store at the actual arrival cell can settle it. Each person has at most one outstanding stack. The last settled batch and the next available unloading tick are saved.

Path costs use the shipped four-neighbor grid and known walkable terrain. Cleared timber cells become traversable. The reverse store fields charge the same tile costs as the outward search. Intelligence changes the number of reachable alternatives examined and the weight of navigable distance and congestion in place of a straight grid estimate. The decision log includes outward and loaded costs, work time and projected production. Carry speed is lower than unloaded speed. A depot serves one batch per six ticks. A short detour can avoid a working neighbor. When a route closes or storage disappears, replanning preserves the cargo. One worker may request a route plan or local detour per simulation tick. Blocked jobs back off and the planning turn rotates.

Blueprints protect occupied cells, existing doors and camp access. A payment belongs to the site. Changing Builders preserves the work already done. On completion, contributors earn Builder training in proportion to work. The shared stock is available across the settlement. A Lumber Shed adds one physical wood destination, with no production multiplier. Food continues to go to camp.

Scouts compare the unexplored portion of circular sight at reachable known cells. Prefix counts read the fog mask alone. Previously observed terrain, known guarded sites, travel, recent stops and other Scouts' destinations affect scoring. Intelligence and scouting proficiency broaden the comparison. The selected destination doubles as a temporary reservation. Sight reveals ground along actual routes. Unique encounter IDs prevent duplicate rewards. A ruins beacon is a deliberate exception that maps surrounding ground as memory. A key opens a crypt for either 18-tile sight or speed 74 in place of 52. An exhausted Scout returns to camp and rests.

## Save policy and career hooks

Windows and Editor campaigns now write under `Application.persistentDataPath/Crownmere-v2`. The default slot is `Crownmere-M1B.json`. The optional wagon and training scenarios use `Crownmere-Wagon.json` and `Crownmere-Training.json`. If both switches are supplied, the slot is `Crownmere-Wagon-Training.json`. Consecutive saves keep the previous compact generation at `.json.bak`. The earlier Phase 11 player cannot read the new file. When a compact slot is absent, Load reads the matching legacy file from the parent directory. Even repeated saves leave that file and its backup untouched. An invalid compact slot reports a failure so the game cannot silently load older progress.

The [V2 disk envelope](../../Assets/LivingSettlement/Core/DiskSave.cs) holds a V1 simulation snapshot with a versioned resident ledger. The fog bytes and ordinary resource records share a block with a SHA-256 checksum. Each ordinary node takes eight bytes. Exceptional records and blueprints stay in the detailed list. Reconstruction uses persistent job IDs. The checksum covers the map block only. A load constructs a separate simulation, rebuilds transient path fields and checks match identity, inventory, batches, ownership, routes, construction and choices before replacing live state. Reset leaves the disk slot intact. Saved positions and progress resume at tick precision. The camera, UI selection, filters, temporary notifications and speed are local view state.

The Windows `-firstPlay` option starts a practice slot on the west bank. Add `-east` for its counterpart. These use `Crownmere-Review-West.json` and `Crownmere-Review-East.json` in the original persistent data directory, separate from campaign and training files. **F8** writes the practice report to `Review Reports` beside the executable. Reports are local and voluntary.

`Career.training`, `Career.stars` and `Career.title` are independent. Command appointments, recall and standing down use `Settlement.ChangeCommand`. Active command suspends routine work. Future objective systems must supply verified, distinct deed identifiers through `Council.Record`. Nominees can pursue a qualifying title at career thresholds. Match seed, potential, Luck, Development, checks, failures, offers and decisions travel with the save. The supplied odds helper remains separate from job execution. The combat-specific paths are data and eligibility hooks. The [optional training scenario](SERVICE.md) now lets founders qualify for military careers. Command AI, combat, new hero visuals and signature powers remain deferred.

The [optional wagon opening](../../Review/Production/Founding/README.md) preserves the existing people, stock, plot and delivery entrance. The [resident ledger](POPULATION.md) supports larger saves and household enrollment in isolated tests. Food currently tracks delivered stock. Live growth, consumption, starvation, farming, mining and fishing remain future work.

See the [controlled site comparisons](../../Review/Production/Balance/README.md), [gallery](../../Review/Production/Gallery/README.md) and [original systems tests](../../Review/M1B/README.md).
