# Crownmere settlement playtest

This slice starts on Crownmere, the west bank of seed 12. The opening has a founded campsite, Ada, Bram, Cora, Edric and Linn. Everyone starts idle. There is no survey pawn. The historical M1A sandbox remains a separate scene with its original controls.

[M1C delivery](../M1C/README.md) · [Armory and Artisan guide](../M1C/INDUSTRY.md) · [Phase 15 Windows](../../Review/Production/Phase15/README.md) · [Earlier M1B verification](../../Review/Production/ConsolidatedM1B/README.md) · [Earlier Windows trial and screenshots](../../Review/Production/PlaytestCorrections/README.md) · [Launch guide](../../Tools/SettlementChecks/PLAY.txt) · [Earlier interface](../../Review/Production/CrownmereUI/README.md) · [Unit Showcase](../../Review/Production/Gallery/README.md)

## Open the match

- In Unity **6000.6.9f1**, select **Ascension → Open living settlement**, then press Play. The saved scene is [M1B Living Settlement](../../Assets/Scenes/M1B%20Living%20Settlement.unity).
- For Windows x64 use **Ascension → Build Windows settlement** in Edit mode. This packages the living settlement and the [Unit Showcase](../../Assets/Scenes/Unit%20Showcase.unity) in a new timestamped folder under `Builds/M1B`. The project-wide scene list stays unchanged. Keep the executable beside its data folder and Unity libraries.
- Run `Age of Ascension.exe` for the standard settlement, including both building-based training courses. Use `-showcase` for the [interactive gallery](../../Review/Production/Gallery/README.md), `-wagon` for a founding party or `-training` for separate free drills. The Windows ZIP includes these launchers and a Direct3D 11 fallback.
- Choose a faction in the settlement **Menu** for [Crownmere Crossing](../M1C/FIRST_BLOOD.md). In Windows, `-battle` starts the Crown and `-battle -grove` starts the Grove. Save the operation from the battle menu in `Crownmere-Crossing/Battle.sav`. Leaving restores the suspended town.
- Select **Ascension → Open exploration sandbox** in Edit mode to replay M1A.

## Individual decisions

Open **Career → Current Thought**. It shows the resident's action, reason and next step. The estimate describes the chosen trip at decision time. A new obstruction, detour or storage queue can change the actual time. At strategic zoom, settlements above 32 residents use local shields by profession. Select a numbered shield to inspect that group. [Decision settings and verification](../M1C/INTELLIGENCE.md) cover planning, traits, delays and measurement.

## First run

1. Click **Pause** for setup. Choose a roster row or click a visible person or their role label. Both open the same bottom-center profession selector. Click empty terrain or the close button to clear selection. Assign Ada and Bram to **Lumberjack**, Cora to **Harvester**, Edric to **Builder** and Linn to **Scout**.
2. Open **Build** at the lower right. Choose **Lumber Shed → Place blueprint**. The west benchmark uses **(14, 81)**. Click a legal 3 × 3 plot with a clear south door. Use **Clear trees** before placement on a forest plot. Press **Esc** to leave placement.
3. Resume. A blueprint can wait for funds. Wood becomes spendable at a real storage entrance. When 24 wood is available a Builder can claim the funded project. The reserved amount remains separate until the shed opens. Reopen Build to check progress, view a site, switch projects or confirm cancellation. Cancel an unfinished site to release its reserve. Removing a completed shed gives no refund.
4. Follow a worker and open **Career** to check destination, activity, cargo, attributes, trade proficiency and XP. After the 05:00 commitment expires, change a loaded worker to Idle and watch them finish that delivery. The original profession receives the XP. The clockwise yellow ring around the portrait measures progress in the current level. Hover or use Tab to read the ring and each attribute.
5. **Activity log** shows recent events, deliveries and average loaded trip length. **Career history** includes lifetime accomplishments. In **Hero eligibility**, use **Next path** to change the preferred title and view its requirements before nomination.
6. The Scout explores without instructions. Select **Explore Area** and click a center on the ground or minimap. **R 24** cycles between 12, 24 and 40 tiles. Right-click a known encounter to investigate it. A selected Scout takes the request. With anyone else selected, an available Scout claims it. Open **Scouts** below the minimap to review choices and active orders. A new decision opens a **Scout Report**. Choose **Decide later** or press Escape to release its Scout. Open **Review choice** or **Scouts** to return to it.
7. Build a **Cottage**, meet the welcome price and reserve shown on the report and welcome a family. Select the new residents from the roster or on the map. Choose **Miner** and Auto, Stone or Gold. A **Harvester** can farm fertile land, gather berries, hunt deer or fish on a known shore. Right-click a completed Farm to make its field the next priority. Check **F** for fertility. See [population and food](POPULATION.md).
8. A Cottage unlocks Training Grounds. A Cottage and a Shed unlock Archery Range. Open **Training** on an idle arrival or a worker who has finished their five minutes. The [two courses](SERVICE.md) are independent. Review the worker count, last minute of deposits and projected award. Cancel for free or choose **Begin Training**. Reconfirm if the last delivery changes the award. The first graduation grants [Career Inheritance](SERVICE.md#career-inheritance) and military service is permanent. A veteran can retrain in another military class.

| Control | Effect |
| --- | --- |
| Left click a person, label, distant shield or roster row | Inspect and choose a role |
| Left-click or drag the minimap | Pan without revealing terrain |
| Right-click a visible resource, field or work site with a civilian selected | Preview on hover, then assign the job and first task in one click |
| Right-click ground or minimap | Move. Unknown terrain keeps the current profession. Select **Move** first to bypass contextual work. |
| Shift + right-click | Add a waypoint or task. A dotted bearing in fog shows intent. The unit plans its route over observed land. |
| Drag on ground, Shift-click, Ctrl-click or double-click | Select a rectangle, add to selection, match the type, or match visible units |
| Ctrl + 1–9, single or double number tap | Store a group, recall it, or recall and center |
| S, H, Resume work or Auto Explore | Stop briefly, hold indefinitely, or release the current instruction |
| Explore Area, Investigate or Return Home | Choose a search center, choose a known encounter, or move to camp |
| Scouts or the marker alert’s Log button | View, cancel and retry orders or return to a deferred choice |
| Alt + WASD, Q / E, mouse wheel | Pan, rotate, zoom |
| Space or Follow | Center on and follow the selected person |
| Home, F, P | Center on camp, toggle soil, toggle pause |
| L, F2 | Toggle names and profession shields, or toggle the panels |
| Pause, 1x, 2x, 4x | Set simulation speed |
| Esc | Dismiss the top confirmation, filter or panel, cancel placement, then clear focus or selection |
| Hide, Show, wheel, Page Up and Page Down | Collapse, expand or scroll the roster |
| Tab, Shift + Tab or arrows, Enter or Space | Move keyboard focus and activate the focused control |
| F3 | Developer details and planning log, including batch IDs, cells and internal routing costs |
| Menu → Save, Load, Reset | Save locally. Click twice within six seconds to load or reset |
| Menu → Interface scale | 85%, 90% by default, 100% or 110%. The camera zoom stays fixed |
| Menu → Portraits | Switch between illustrated and original founders. Faces follow persistent IDs |

The interface preferences stay local across sessions and resets. Ordinary menus leave time running. Scout Reports and military confirmations pause single-player time. Press **P** to pause and press it again to resume the previous speed.

Beyond orthographic size 18, the shield symbols show the worker’s job. Hover to see the name and active profession. Select a shield to open that person’s usual inspector. **L** hides them with the labels.

Hover a shield to link its action with the roster. The top bar shows **Available wood** after reservations. **Reserved wood** is the portion already held for construction and training. The activity log counts goods in transit separately from both balances. A Builder’s wait message follows available wood even between job searches.

Choose **Compare** in the roster. A column heading sorts in either direction. The row below the headings sets minimum values. **Role** means the current profession. **Skill** can show a previous profession. For example, select Harvester under Role, Chopping under Skill and a minimum skill of 1 to find former woodcutters currently gathering. **Clear filters** restores all living named residents. Clicking a result selects that person in the same inspector. The simulation and planner keep their original order.

Speed is terrain cost per second under the current load and activity. Stars are command rank. A title qualification uses the preferred path shown on the career card. The eligibility column never grants an appointment, nomination or title. Readiness can change with skills, deliveries and new decisions.

### Choosing a profession

The first choice is immediate. Each new working profession lasts at least **five simulation minutes**. Pause freezes the clock. The timer beside the name counts down at the selected speed. Work continues after expiry. Idle, another profession and military enrollment remain unavailable during the commitment, even if a site is exhausted or a project is cancelled. Try keeping a Harvester and a woodcutter on duty. Five Miners at an unexplored camp may have nothing to mine.

Select a civilian and hover a world target to see the proposed job or why a switch is blocked. Right-click a known tree, food source, mineral, unfinished blueprint or camp upgrade. The resident delivers any loaded goods before taking that first priority. Choosing another target in the same profession is free. Harvesters can change methods, Miners can switch minerals and Builders can switch sites. Right-clicking a deposit suggests that mineral while it remains available. The explicit Stone or Gold buttons set persistent filters. A worksite must be observed, available and reachable. A new blueprint on forest land needs its trees cleared first.

Movement interrupts the route and releases work reservations. A sealed load keeps its original receipt until actual deposit. A normal arrival pauses for two seconds by default. Set `resumeDelayTicks` in `Crownmere-trials.json` to 0–300 ticks of 0.1 seconds. Hold waits for a new instruction. The commitment timer keeps running in every mode while game time advances.

The worker chooses the approach, tools and drop-off. A group job uses one qualified member per available resource. Queued jobs recheck access and commitments when they reach the front. Each delivery to an outlying store adds one point of handling wear, capped at 100. Right-click the building with a Builder or an eligible civilian to repair it. Wear has no effect on existing storage capacity or goods.

## State and simulation

The fixed step is 0.1 simulation seconds. People retain stable integer IDs, names, aptitude, potential, chronological role history, XP per trade and total XP. Natural civilian attributes stay fixed. Completed base effort earns proficiency independently of character XP. A full practice run reaches 15, 35, 54, 84 and 100 after 1, 3, 5, 10 and 15 productive minutes. Travel, growth, waiting and time alone earn nothing. The job score combines 40% natural aptitude with 60% practice. Food deliveries split credit across the general job and the actual method. The presentation keeps one actor and portrait per founder ID. On `Settlement.RoleChanged` the actor changes clothing, tools and motion. Hair, stature, complexion and personal ornaments identify each founder. Skills below 25 use outfit I. At 25, 50 and 75 the profession unlocks outfits II, III and IV. An idle founder displays the highest civilian trade tier. This has no effect on command, hero status or career eligibility.

Harvesting, unloading, site progress and movement feed animations at render time. The axe targets the trunk and the mallet targets the workbench. Hands follow the handles of a loaded basket or timber sling. During reassignment, cargo continues to be visible until the original stack is paid. B02 stores camp supplies. The B06 work site changes from a plan through five construction stages to an open Lumber Shed. These visual changes use the existing map, 3 × 3 footprint, south entrance and 24-wood cost.

The queue is indexed by stable ticket IDs. Finite nodes enter shared knowledge on first sight. New berry patches contain three harvestable bushes. Fishing needs tackle and a known shore. Hunting needs a bow. A failed catch leaves the herd temporarily unavailable. A claim covers the node and the adjacent work tile. A role change releases the claim and cancels the route. A sealed stack, identified by owner and monotonically increasing batch number, takes priority over the next assignment. Only an active, compatible store at the actual arrival cell can settle it. Each person has at most one outstanding stack. The last settled batch and the next available unloading tick are saved.

Path costs use the shipped four-neighbor grid and known walkable terrain. Cleared timber cells become traversable. The reverse store fields charge the same tile costs as the outward search. Intelligence changes the number of reachable alternatives examined and the weight of navigable distance and congestion in place of a straight grid estimate. The decision log includes outward and loaded costs, work time and projected production. Carry speed is lower than unloaded speed. A depot serves one batch per six ticks. A short detour can avoid a working neighbor. When a route closes or storage disappears, replanning preserves the cargo. One worker may request a route plan or local detour per simulation tick. Blocked jobs back off and the planning turn rotates.

Blueprints protect occupied cells, existing doors and camp access. Clearing reserves no funds and grants no instant wood. Lumber workers harvest marked trees. A new inspection checks the entire plot before work starts. Changing Builders preserves progress. On completion, contributors earn proportional Builder skill. The camp accepts all goods, a Lumber Shed takes wood, a Granary takes food and an Excavation Site takes stone and gold. Opening or losing a store changes routes without changing the value of a load.

### Scout Reports

A decision starts when the Scout reaches interaction range. A passive sighting or a crypt without an available key stays in the log. Simultaneous decisions are presented one at a time. The single-player clock stops on the producing tick and resumes only after the queue closes. A previous manual pause remains in force. Camera, zoom and selected person stay put. The report cannot spend food, take a reward or consume a key through a timeout, a backdrop click or Escape.

Each report captures the actual site once. The observation mask combines current faction sight with the Scout’s line over the terrain. The clock below the view shows when the Scout observed the site. A saved report never follows a hidden unit. After load the known map replaces the in-memory image. The observation, timing, known defender counts and pending or deferred state persist. Older saves without a timestamp show **Time unknown**. Crypt locations have a guarded entrance. No individual defenders are placed on the normal Crownmere map. Their numbers remain unknown until actors are visible.

**Welcome** rechecks housing, food, reserve and arrival space at confirmation. Either relic consumes one key, subject to current availability. Each case closes once. Deferral leaves its pin and delays any payment, discovery credit or reward.

### Automatic exploration

Scouts compare the unexplored portion of circular sight at reachable known cells. Prefix counts read the fog mask alone. Previously observed terrain, known guarded sites, travel, recent stops and other Scouts' destinations affect scoring. Intelligence and scouting proficiency broaden the comparison. The selected destination doubles as a temporary reservation. Sight reveals ground along actual routes. Unique encounter IDs prevent duplicate rewards. A ruins beacon is a deliberate exception that maps surrounding ground as memory. A key opens a crypt for either 18-tile sight or speed 74 in place of 52. An exhausted Scout returns to camp and rests.

## Campfire and Keep

[Phase 15](POPULATION.md) starts with 5/8 residents and 40 Food. Manual orders reserve Food and one bed. **Recruit +1** and **Recruit +5** share the five-slot queue. The next hire costs 25 Food and takes 30 seconds at camp, or 22 Food and 27 seconds after the Keep completes. Every completed 60-Wood Cottage adds five beds. Auto starts off and reserves a minute of projected upkeep by default. Refugee admission uses its own coverage rule. Prior Gold payments remain on their original receipts.

## Save policy and career hooks

Campaign, wagon, training and First Play saves now use `Application.persistentDataPath/Crownmere-v10`. The campaign uses `Crownmere-M1B.json`. Separate scenarios use `Crownmere-Wagon.json`, `Crownmere-Training.json` or `Crownmere-Wagon-Training.json`. Armory practice uses its own ArmoryPractice root. When a V10 slot is absent, Load checks the matching V9, V8, V7, V6, V5, V4, V3, V2 and original paths in order. Repeated saves leave the old files intact. The previous contents of the V10 slot become a `.json.bak`. A corrupt current slot reports a failure and cannot silently roll you back.

A pre-commitment worker keeps their current job with no retroactive timer. Older job XP and attributes are retained at their original values. The former method and trade scores become floors for performance and are excluded from inherited practice. V5 commitments and base-effort records continue without conversion. A former graduate who returned to civilian life enters reserve in the last recorded military class. Outstanding cargo still reaches stock once. The military record is closed to civilian XP. Ambiguous records stay in their recorded job and the Activity log flags them for review. Earlier service cannot grant another attribute award. The V6 file retains the graduation record, separate military XP, current offers, outstanding commitments and pending confirmation.

The [V7 disk envelope](../../Assets/LivingSettlement/Core/DiskSave.cs) holds a V1 simulation snapshot with a versioned resident ledger. The fog bytes and ordinary resource records share a block with a SHA-256 checksum. Each ordinary node takes eight bytes. Exceptional records and blueprints stay in the detailed list. Reconstruction uses persistent job IDs. The checksum covers the map block only. A load constructs a separate simulation, rebuilds transient path fields and checks match identity, inventory, batches, ownership, routes, construction and choices before replacing live state. Reset leaves the disk slot intact. Saved positions and progress resume at tick precision. The camera, UI selection, filters, temporary notifications and speed are local view state.

The Windows `-firstPlay` option starts a practice slot on the west bank. Add `-east` for its counterpart. These use `Crownmere-Review-West.json` and `Crownmere-Review-East.json` in the same V10 directory, separate from campaign and training files. **F8** writes the practice report to `Review Reports` beside the executable. Reports are local and voluntary.

`Career.training`, `Career.stars` and `Career.title` are independent. Command appointments, recall and standing down use `Settlement.ChangeCommand`. Active command suspends routine work. Future objective systems must supply verified, distinct deed identifiers through `Council.Record`. Nominees can pursue a qualifying title at career thresholds. Match seed, potential, Luck, Development, checks, failures, offers and decisions travel with the save. The supplied odds helper remains separate from job execution. The combat-specific paths are data and eligibility hooks. The [optional training scenario](SERVICE.md) now lets founders qualify for military careers. The [separate battle](../M1C/FIRST_BLOOD.md) uses individual combat, verified military deeds and tactical orders. Hero visuals and signature powers remain deferred.

The [optional wagon opening](../../Review/Production/Founding/README.md) retains people, plot and entrance. A new wagon grants its stock once upon deployment. [Food, housing and admissions](POPULATION.md) work at founded camps. See the [trial settings example](../../Tools/SettlementChecks/Crownmere-trials.example.json). Rename a copy to `Crownmere-trials.json` beside the executable or in the Unity project root. New games and resets read the file. Saves retain their own prices and yields. Edit whole numbers only. See [range checks](../../Assets/LivingSettlement/Core/PlaytestSettings.cs).

See the [controlled site comparisons](../../Review/Production/Balance/README.md), [gallery](../../Review/Production/Gallery/README.md) and [original systems tests](../../Review/M1B/README.md).
