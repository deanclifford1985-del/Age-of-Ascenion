# Crownmere playtest corrections • 17 December 2026

Implement in the active M1B Unity project. This owner feedback supersedes conflicting earlier design rules. Read AGENTS.md, Task Progress.md, Docs/M1B/POPULATION.md, Docs/M1B/SERVICE.md and Docs/Production/BUILDINGS.md. Inspect local changes and branch divergence first. Preserve ongoing work, scene GUIDs, existing saves, the five-founder opening and separate M1A sandbox. No reset, force push or main changes. Work in the normal playable settlement, not just test flags or an isolated demo.

## Job skills update

Read [Job skills and the Harvester](JOB_SKILLS.md) before implementation. It governs job names, automatic food sourcing, progression, hauling and one-click skill ranking. Gathering and Farming are specialties under Harvester.

## 1. Scout directives and missed encounters

Update AGENTS.md, the command layer, UI and tests for the new exception to tasks 6 and 7.2. Keep role assignment and autonomous execution. No direct movement or harvesting orders for other civilian jobs.

- A player may mark a destination, click an already discovered chest, crypt or other encounter to mark it for investigation, or right-click terrain or minimap and choose Explore around here. A destination means visit the point. An area means search the surrounding region. Offer clear feedback, cancel, replace and resume automatic scouting. Preserve ordinary left-click minimap camera navigation. Never leak hidden targets via the context menu.
- Route to the selected Scout when specified. Otherwise let one available Scout claim the marker. Show pending when no Scout is available. Release and requeue on reassignment, loss or path failure. Report inaccessible objectives and use bounded retries. Persist orders and progress. Avoid duplicated claims.
- Search from the marked center in widening circular sweeps. Space adjacent passes using actual sight range, route around terrain and patch reachable missed pockets. Divide sectors among Scouts. Intelligence and experience improve path choice without bypassing fog. Display radius and completion. Resume ordinary exploration when finished.
- Reproduce walking past a chest and crypt. Check detection during movement, including fast simulation, not only at waypoints. Record every newly visible encounter and keep unresolved choices reachable even if several appear together. Automatically approach safe reachable discoveries during free scouting. Preserve explicit orders and interrupt for decisions when needed. Marked chests should be approached and claimed once in interaction range under existing reward rules. Never silently commit a Scout to dangerous crypt entry, spend resources or decide a player choice. Alert the player, retain deferred sites, resume after resolution. No repeated XP or rewards on reload.

### Automatic Scout Report modal • owner playtest correction

Every newly prompted player choice must open a centered modal automatically. The small top-right Review choice control is a secondary inbox only. Trigger on a new pending decision ID, not on every sighting or frame. Include refugee camps, chests requiring choices, guarded crypts, ruins and relics. Routine resource sightings and already resolved actions do not interrupt play.

- Show the reporting Scout, location type, a direct question and the actual available choices. Use a compact navy and gold panel with a dim backdrop, a small framed location view at left and observed facts at right. Show site size, visible group count, and visible guard count and types when known. Distinguish “No guards in sight” from “Visibility limited” or “Unknown.” Never guarantee safety from partial information.
- Capture the actual site from an elevated camera into a small render texture at discovery, framing its footprint plus nearby approaches, the Scout for scale if visible, and any visible defenders. Respect faction visibility, fog and terrain occlusion. No stock illustration or omniscient camera. Preserve main camera, selection and zoom. For stale sightings label the last observation and time. Never show current hidden units. If imagery is unavailable, show the known map area and a visibility label without blocking the choice.
- For Ada finding three refugees with 5/5 housing and 12 food, show Welcome disabled with exact missing beds and food, recruitment cost and required reserve from live settings. Offer Decide later and Decline. For a crypt, show observed defenders before offering the applicable risk decision. Revalidate eligibility and site state on confirmation.
- Suggested single-player default: pause while the decision queue is open, visibly indicate pause, then restore the prior pause and speed exactly. Never force a global multiplayer pause. Capture focus, suppress gameplay click-through and ignore the input that opened the modal. Never let timeout, Escape or backdrop clicks spend resources, accept danger or decline an encounter.
- Queue simultaneous choices one at a time with a counter. Decide later releases the Scout to resume work, retains a map pin and inbox entry and does not immediately reopen. Reopen on request with updated eligibility. Preserve deferred and pending states across save/load. Avoid duplicate charges or rewards. Test two Scouts discovering different sites together, a deferred camp after housing and food improve, a partially hidden guarded crypt, 4× play and an already paused game. Capture Windows evidence at 720p and 1080p.

## 2. Shared discoveries and real depletion

- Scouts record observed forests, berries, fish, deer, stone and gold deposits in persistent faction knowledge. Store location, type, last observed availability and access state. Show discovered resources on the map with tooltips. Respect fog and stale information. Do not expose undiscovered nodes or give workers omniscience.
- Eligible workers use shared knowledge to calculate the best reachable source and compatible store by complete delivery trip. Replan when a source runs dry, a Scout finds another patch, a store opens or a path changes. If none exists show the actual reason, e.g. “No known food — scouting needed.” Automatically wake waiting workers. A Harvester may use discovered fishing spots and deer when reachable and eligible.
- Generate new berry patches as three separate finite bushes close together on valid, reachable ground. Start with one accessible trio on each opening side. Preserve old map saves and depletion. Test that a waiting Harvester restarts without reassignment after discovering another trio.
- Reopen task 4.1 as a regression. Trace actual tree ID, amount harvested, remaining yield, render instances at every zoom, colliders, navigation and placement occupancy. Reduce stock at harvest, credit only delivered cargo. A finished tree must visibly disappear from all render paths and remain gone after reload. Clear its path and footprint. Decorative stumps must not block placement. Retire stale reservations without losing carried goods. Exhaust berries and deposits consistently. Check partial harvest and simultaneous workers.
- Make land clearing intentional. Let the player designate a settlement clearing area or propose a blocked blueprint with a clear-first option. Lumber workers autonomously fell trees and deliver wood. No instant free bulldozing. Show remaining blockers. Revalidate the whole footprint, doorway, access and unrelated terrain restrictions before construction. Prove a previously tree-blocked legal site can be built on afterward.

## 3. Jobs, logistics and Build menu

Complete storage compatibility and delivery changes under 10.7. Keep the existing Lumber Shed. Show costs, prerequisites, shortages, placement, progress, cancellation and valid storage types. Apply reservations and refunds once. Builders autonomously claim construction. All new options must be reachable in the standard Windows game.

| Building | Playable result |
|---|---|
| B09 Granary | Near berries or farms, accepts food locally. Harvesters choose it where efficient. Camp remains fallback. Compare haul time before and after. |
| B11 Excavation Site | Use the Mining Camp slot for the initial site serving both stone and gold. Show deposit access at placement. Accept local mineral deliveries. Preserve a later Quarry specialization. |
| B08 Farm | Implement automatic Harvester farm work, fertile soil, planting, growth, harvest, repeat production and physical food deliveries. No passive free food. |
| B17 Cottage / House | Increases population capacity only when finished. Show current and maximum population. Losing housing blocks new intake without deleting existing people. |
| B19 Training Grounds | Unlock and construct a melee training facility. Connect to existing military career logic. |
| B21 Archery Range | Unlock and construct a separate ranged training facility. Connect to archer careers. |

Add Miner and Harvester to both roster and inspector through the shared role system. Miner priorities are Auto, Stone and Gold. Route, extract, carry, deposit and earn trade XP. Track stone separately. Gold joins the existing treasury once. Preserve Intelligence, role proficiency, cargo, storage loss handling and save compatibility. No manual node clicking required. Keep the role strip readable using an expanded role menu if needed.

## 4. Welcoming hungry settlers

Replace the household-only behavior under 7.4. Complete the relevant food and enrollment rules in 10.3–10.4. Show group size, food required, stock remaining, housing and projected demand before confirmation. Offer Welcome, Later and Decline. Insufficient food or space keeps a deferred encounter available and explains the shortage. Never charge on discovery or deferral.

On success, charge food once. Each arrival gets a unique persistent person ID, name, attributes, portrait, selectable world actor at an accessible arrival point and an immediately assignable idle roster entry. Count each person once. Five founders plus three arrivals must yield eight residents and eight controllable people. Migrate previously welcomed households without charging again or incrementing population twice. Save and reload before and after acceptance. Prevent duplicate rewards, charges, people or background XP.

Future discovered military groups use a separate gold Hire transaction. Do not charge gold for rescued civilians or confuse hiring an outsider with training an existing resident. No need to spawn military encounters yet.

## 4A. Camp upgrades and paid settlers • tasks 10.3, 10.4 and 10.6

Owner direction: let the player recruit settlers at the founded camp for a substantial Gold AND Food cost. Unlock in-place upgrades through settlement progress. An assigned Builder must physically complete each upgrade. Later upgrades reduce both recruitment costs. Implement the camp-to-Keep loop first in normal gameplay. Keep later tiers data-driven. These rules supersede the older food-only outside recruitment forecast. Found families still cost food only. Hiring discovered military units remains a separate gold transaction.

**Proposed playtest settings.** Separate settlement level from individual career levels and building tier. Begin at settlement level 1. First completed Cottage reaches 2. Reach 3 with the Cottage milestone and two distinct completed non-housing building types, e.g. Lumber Shed and Granary. Count each type once per settlement, not each construction or rebuild. Show exact remaining milestones. Preserve earned milestones. Reconstruct known completed types on legacy saves without awarding duplicates.

| Building tier | Price per new settler | Queue time |
|---|---|---|
| B02 Encampment / Sacred Clearing | 40 Gold + 40 Food | 60 s |
| B03 Keep / Heartwood Sanctuary | 32 Gold + 32 Food | 60 s |
| B04 Royal Castle / Ancient World Tree | 26 Gold + 26 Food | 60 s |
| B05 Imperial Citadel / Eternal Tree of Life | 20 Gold + 20 Food | 60 s |

- Starting camp can recruit before level 3 if funded and housed. Five founders fill five beds. Show Build a Cottage when full. Keep normal non-military sources of gold available without requiring a sixth worker, expensive upgrade or lucky discovery. Prove a founder can switch to Miner, mine and deposit gold without a recruitment dependency.
- At level 3 offer Upgrade to Keep for a trial 360 wood and 100 seconds of base Builder labor, consistent with the earlier opening model. Show the price reduction before the player commits. Reserve materials once, allow an autonomous Builder to claim the job, apply Building skill to labor, and pause without losing work when no Builder is working there. No completion by timer alone. Preserve storage, access routes, site identity, deliveries and existing recruitment during construction. Validate any expanded footprint before charging. On completion change the visual and tier once. Later-tier unlocks and construction costs remain open.
- Selecting camp opens Recruit Settler and Upgrade. Show candidate potential, current and upgraded cost, spendable balances, projected demand, remaining beds and progress. One confirmed recruitment at a time per settlement. No automatic purchases. Reserve Gold, Food and one bed atomically against an admission ID. Use POPULATION.md coverage checks for paid recruitment. Trial reserve = one minute of demand at 3 food per resident per minute. With five residents and free housing, the first recruit needs 40 available Gold and 58 available Food. Only 40 food is charged. The rest is a buffer, not a second fee.
- At arrival recheck the reserve, housing, shortage and safe access. Show a blocked reason and resume when resolved. Settle once, spawn one named, controllable idle person and update population and roster together. Keep the quoted price for active orders. Discounts apply only to orders placed after upgrade completion. Cancellation releases outstanding reservations exactly once. Save queued candidates, progress, prices, milestones and transaction IDs. No duplicate arrivals or free rerolls.
- Test full housing, insufficient Gold, inadequate reserve, simultaneous refugee intake, blocked entrance, lost housing, Builder reassignment, cancel/reload, recruitment spanning an upgrade and continued hauling. Repeat ten-minute openings on both banks without windfalls. Record first paid arrival, Keep timing, Gold per miner-minute, food shortages and workforce sacrificed to mining. Do not reuse old population forecasts as expected results.

## 5. Training and the selected-unit HUD

Reuse 12.2 training, without requiring -training in normal play. Show locked facilities and their unlock conditions. Require the appropriate completed building for each course. Walk autonomously to an available drill position. Preserve ID, existing cargo delivery, civilian XP and history through training, cancellation, destroyed facilities, return to work and reload. Avoid an instant military job bypass.

Use the latest chosen compact design. One connected bottom pane with identity, current activity, Career and Follow at left. Center the selected person's portrait within the stat cluster. Strength, Intelligence and Leadership curve down the left. Agility, Wisdom and Potential curve down the right. Use existing icons and live numbers with hover and keyboard descriptions. Wrap a thin clockwise yellow current-level XP ring around the portrait, with level badge below. Remove the redundant linear XP bar. Use actual level thresholds. Put roles at right. Keep the minimap clear, default 90% scale and check 720p, 1080p and ultrawide. Hide together on deselection. No baked-in example values.

## Trial tuning only

Expose the following as experimental settings for the opening playtest. Reuse established live rules where they exist and document conflicts. These are proposals for measurement, not approved permanent balance.

- Camp capacity 5. Cottage +3 for 80 wood. Granary 60 wood. Farm 120 wood. Excavation Site 90 wood. No mineral prerequisite for the first site.
- Start with 12 food per welcomed person, or 36 for three, plus one minute of food coverage after admission at a trial 3 food per resident per minute. At eight residents that requires 60 stored food before the offer, leaving 24. Test opening supply and first delivery to avoid unavoidable starvation. Tune separately from ordinary outside recruitment.
- Try unlocking Training Grounds after one Cottage for 140 wood. Unlock Archery Range after a Cottage and Lumber Shed for 140 wood. Both may be pursued independently. Avoid requiring a Keep or mandatory melee training before archers. Test 40 wood and 40 seconds per trainee as a separate trial setting.

## Evidence and handoff

Reproduce the reported bugs first. Implement in testable increments and continue through the remaining work. Test fixed seeds from both banks, fog enabled, normal and accelerated play, save/load mid-task, exhausted resources, two competing Scouts and no Scout. Test the same chest and crypt during ordinary exploration and directed sweeps. Verify worker recovery, resource conservation, legal building placement after felling, all six buildings, food admission, roster control and both courses. Run the existing regression suite. Verify a fresh normal Windows build with screenshots and logs, not only simulation tests.

Replay balanced, aggressive and conservative ten-minute openings. Record first food, depletion, first new resident, time to first soldier, population, food shortfalls, wood, stone, gold and worker downtime. Keep modeled forecasts separate from observed results. Update Task Progress.md and superseded documentation, preserve numbered history, record the build path and commit, and list anything not tested. Do not mark first-time player review complete on the basis of automated checks.