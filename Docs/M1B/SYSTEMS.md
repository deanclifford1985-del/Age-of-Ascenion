# Crownmere settlement playtest

This slice starts on Crownmere, the west bank of seed 12. The opening has a founded campsite, Ada, Bram, Cora, Edric and Linn. Everyone starts idle. There is no survey pawn. The historical M1A sandbox remains a separate scene with its original controls.

[Current gameplay and tests](../../Review/Production/Acceptance/README.md) · [Unit Showcase](../../Review/Production/Gallery/README.md) · [Windows performance](../../Review/Production/Performance/README.md)

## Open the match

- In Unity **6000.6.9f1**, select **Ascension → Open living settlement**, then press Play. The saved scene is [M1B Living Settlement](../../Assets/Scenes/M1B%20Living%20Settlement.unity).
- For Windows x64 use **Ascension → Build Windows settlement** in Edit mode. This packages the living settlement and the [Unit Showcase](../../Assets/Scenes/Unit%20Showcase.unity) in a new timestamped folder under `Builds/M1B`. The project-wide scene list stays unchanged. Keep the executable beside its data folder and Unity libraries.
- Run `Age of Ascension.exe` for the standard game. Use `-showcase` for the [interactive gallery](../../Review/Production/Gallery/README.md), `-wagon` for a founding party or `-training` for the reserve careers. The supplied Windows ZIP includes a launcher for each mode. Use the separate `-force-d3d11` launcher if the default graphics driver has trouble starting.
- Select **Ascension → Open exploration sandbox** in Edit mode to replay M1A.

## First run

1. Click **Pause** for setup. Choose a roster row or click a visible person or their role label. Both open the same selector. Assign Ada and Bram to **Lumber**, Cora to **Gatherer**, Edric to **Builder** and Linn to **Scout**.
2. Choose **Place Lumber Shed** and point to the clearing west of camp just north of the first trees. The benchmark uses tile **(14, 81)**. Click when the preview shows nine green cells and a gold door. The door faces south. Press **Esc** to leave placement.
3. Resume. A blueprint can wait for funds. Wood becomes spendable at a real storage entrance. When 24 wood is available a Builder can claim the funded project. The reserved amount remains separate until the shed opens. Cancel an unfinished site to release it. Removing a completed shed gives no refund.
4. Follow a worker and check their destination, current activity, cargo batch, trade skill and XP. Change a loaded worker to Idle and watch them finish that delivery. The original profession receives the XP.
5. **Activity log** shows the latest paths, delivered quantities, and average loaded trip length. **Career** shows the selected person's history, all four trade records and the nomination hooks.
6. The Scout searches known reachable edges. At chests, ruins, refugees and unlocked crypts choose a response in the bottom panel. Only the discoverer waits. Informational sites are recorded automatically. Welcoming three refugees increases population, while the five-person workforce remains unchanged.

| Control | Effect |
| --- | --- |
| Left click a person, label, distant shield or roster row | Inspect and choose a role |
| Left click the minimap | Pan without revealing terrain |
| WASD, Q / E, mouse wheel | Pan, rotate, zoom |
| Space or Follow | Center on and follow the selected person |
| Home, F, P | Center on camp, toggle soil, toggle pause |
| H, F2 | Toggle names and profession shields, or toggle the panels |
| Pause, 1x, 2x, 4x | Set simulation speed |
| Esc | Close a panel or cancel placement |
| Save, Load, Reset | Save locally, confirm a load or confirm a new match |

Beyond orthographic size 18, the shield symbols show the worker’s job. Look for an axe, berries, a mallet or a compass. Select a shield to open that person’s usual inspector. **H** hides them with the labels.

Right-click has no civilian command. There is no waypoint or targeted harvest, movement, construction or exploration mode. A blueprint supplies a site to the settlement. No worker is selected for that site.

## State and simulation

The fixed step is 0.1 simulation seconds. People retain stable integer IDs, names, aptitude, potential, chronological role history, XP per trade and total XP. The four active professions have independent proficiency. The presentation keeps one actor and portrait per founder ID. On `Settlement.RoleChanged` the actor changes clothing, tools and motion. Hair, stature, complexion and personal ornaments identify each founder. Skills below 25 use outfit I. At 25, 50 and 75 the profession unlocks outfits II, III and IV. An idle founder displays the highest civilian trade tier. This has no effect on command, hero status or career eligibility.

Harvesting, unloading, site progress and movement feed animations at render time. The axe targets the trunk and the mallet targets the workbench. Hands follow the handles of a loaded basket or timber sling. During reassignment, cargo continues to be visible until the original stack is paid. B02 stores camp supplies. The B06 work site changes from a plan through five construction stages to an open Lumber Shed. These visual changes use the existing map, 3 × 3 footprint, south entrance and 24-wood cost.

The queue is indexed by stable ticket IDs. Trees and berries enter the queue on first sight. A claim covers the node and the adjacent work tile. A role change releases the claim and cancels the route. A sealed stack, identified by owner and monotonically increasing batch number, takes priority over the next assignment. Only an active, compatible store at the actual arrival cell can settle it. Each person has at most one outstanding stack. The last settled batch and the next available unloading tick are saved.

Path costs use the shipped four-neighbor grid and known walkable terrain. Cleared timber cells become traversable. The reverse store fields charge the same tile costs as the outward search. Intelligence changes the number of reachable alternatives examined and the weight of navigable distance and congestion in place of a straight grid estimate. The decision log includes outward and loaded costs, work time and projected production. Carry speed is lower than unloaded speed. A depot serves one batch per six ticks. A short detour can avoid a working neighbor. When a route closes or storage disappears, replanning preserves the cargo. One worker may request a route plan or local detour per simulation tick. Blocked jobs back off and the planning turn rotates.

Blueprints protect occupied cells, existing doors and camp access. A payment belongs to the site. Changing Builders preserves the work already done. On completion, contributors earn Builder training in proportion to work. The shared stock is available across the settlement. A Lumber Shed adds one physical wood destination, with no production multiplier. Food continues to go to camp.

Scouts compare the unexplored portion of circular sight at reachable known cells. Prefix counts read the fog mask alone. Previously observed terrain, known guarded sites, travel, recent stops and other Scouts' destinations affect scoring. Intelligence and scouting proficiency broaden the comparison. The selected destination doubles as a temporary reservation. Sight reveals ground along actual routes. Unique encounter IDs prevent duplicate rewards. A ruins beacon is a deliberate exception that maps surrounding ground as memory. A key opens a crypt for either 18-tile sight or speed 74 in place of 52. An exhausted Scout returns to camp and rests.

## Save policy and career hooks

The Windows and Editor save location is `Application.persistentDataPath/Crownmere-M1B.json`. Consecutive saves keep the previous generation at `.json.bak`. The optional wagon and training scenarios use `Crownmere-Wagon.json` and `Crownmere-Training.json`. If both switches are supplied, the slot is `Crownmere-Wagon-Training.json`. A load constructs a separate simulation, rebuilds transient path fields and checks match identity, inventory, batches, ownership, routes, construction and choices before replacing live state. Reset leaves the disk slot intact. Saved positions and progress resume at tick precision. The camera, UI selection, temporary notifications and speed are local view state.

`Career.training`, `Career.stars` and `Career.title` are independent. Command appointments, recall and standing down use `Settlement.ChangeCommand`. Active command suspends routine work. Future objective systems must supply verified, distinct deed identifiers through `Council.Record`. Nominees can pursue a qualifying title at career thresholds. Match seed, potential, Luck, Development, checks, failures, offers and decisions travel with the save. The supplied odds helper remains separate from job execution. The combat-specific paths are data and eligibility hooks. The [optional training scenario](SERVICE.md) now lets founders qualify for military careers. Command AI, combat, new hero visuals and signature powers remain deferred.

The [optional wagon opening](../../Review/Production/Founding/README.md) preserves the existing people, stock, plot and delivery entrance. An expanded workforce needs new IDs and a versioned migration of the five-founder save checks. Food currently tracks delivered stock. Growth, consumption, starvation, farming, mining and fishing work are follow-on systems.

See the [controlled site comparisons](../../Review/Production/Balance/README.md), [gallery](../../Review/Production/Gallery/README.md) and [original systems tests](../../Review/M1B/README.md).
