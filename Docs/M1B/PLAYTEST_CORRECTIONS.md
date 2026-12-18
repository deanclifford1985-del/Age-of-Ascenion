# Crownmere playtest corrections • 18 December 2026

## First Blood playtest feedback • follow-up to Phases 16–20

Use the latest m1b-role-based-settlers work, including tracker 1f347d2 and Windows baseline e13f362. Preserve all intervening M1C systems. Phase 15 below is historical. The following playtest corrections supersede earlier conflicting controls. Leave recruitment, resource rates, housing and profession commitments unchanged. No ideas from the brainstorming board are part of this pass.

1. **Camera always owns WASD during gameplay.** In settlement and Crossing, plain WASD pans with no selection, a single unit, a group, a Builder, troops or a building selected. S never stops an order and A never arms attack-move. Keep selection, movement, cargo, queues, follow cancellation on manual pan and current work intact. Preserve Alt+WASD as an optional alias. Give Stop and Attack Move conflict-free shortcuts after auditing bindings, plus labeled command buttons. Preserve H for Hold. Respect focused text inputs and blocking menus. Update hints, PLAY.txt and tests. Verify a player can select a walking soldier, pan down and left, then right-click the destination without reselecting.
2. **Simplify the Builder pane.** Remove the settlement-wide building history and previous/next building controls from the Builder view. Show current assignment, progress, blocking reason if applicable and the Build action. With no assignment show a short idle state. Keep the construction palette and direct selection of individual structures for inspection, upgrades and cancellation. Test with zero, one and many structures.
3. **Make enemy combat easy to find and test.** Surface the existing Crownmere Crossing battle prominently at launch or in the main settlement menu. Label its preset armies and faction choice. Also let players test the actual soldiers and issued gear they trained. Suggested minimum is an explicit opt-in skirmish using a disposable copy of the current settlement with a reachable hostile force, using existing combat AI. Provide a clear start, enemy direction, end and return. Explain missing troops. Protect the original settlement, equipment, XP, population and battle save. No surprise attacks or full enemy economy required. Verify actual engagement and safe return.
4. **Swordsman posture and movement.** Inspect the animation and weapon attachment transforms in motion. While walking, keep the sword beside the thigh, blade angled down and slightly back, with the shield to the opposite side. Add restrained alternating arm swing, shield weight, shoulder rotation and footfall-driven body motion. Blend to a raised guard only when engaged and recover after attack. Keep grips fixed, avoid blade, shield, leg and ground intersections, and check both turns and stops. Validate settlement and Crossing at gameplay zoom and close range. Capture short moving footage or consecutive frames of idle, walk, turn, attack and recovery.

Track these corrections against the existing controls, construction UI and combat tasks. Preserve the original Windows build. Provide a separate tested Windows playtest build with controls, launch instructions and evidence at 720p and 1080p. Keep main untouched.

Implement in the active M1B Unity project. This owner feedback supersedes conflicting earlier design rules. Read AGENTS.md, Task Progress.md, Docs/M1B/POPULATION.md, Docs/M1B/SERVICE.md and Docs/Production/BUILDINGS.md. Inspect local changes and branch divergence first. Preserve ongoing work, scene GUIDs, existing saves, the five-founder opening and separate M1A sandbox. No reset, force push or main changes. Work in the normal playable settlement, not just test flags or an isolated demo.

## One implementation brief for M1B

Continue on m1b-role-based-settlers from the verified e29d766 tracker or newer local work. Preserve the existing Windows build and saves. Phase 15 below is the completed economic baseline. It supersedes prior civilian recruitment, reserve and housing values. Keep the earlier completed milestones as regression coverage.

## Phase 15 • Campfire recruitment and Cottage playtest

### Codex continuation prompt

Implement 15.1–15.5 in the normal settlement on both banks. Keep the five founders, professions, five-minute commitments, permanent service, Career Inheritance and refugee rules. Update Task Progress.md with linked dependencies, tests and actual status. Provide a separately named verified Windows x64 ZIP and launch path for Dean to playtest. Report the exact build commit, active settings, checks, known issues and balance findings. Pause here for owner playtesting before combat, new military pricing or further expansion. Keep main untouched.

### 15.1 • Starting economy and housing

- Start a fresh founded settlement with five idle settlers, eight permanent Campfire beds and 40 Food. The founding transaction grants the stock exactly once. Keep the same base beds through an in-place Keep upgrade. Show 5/8 immediately.
- B17 Cottage costs 60 wood and provides exactly five beds on completion. Verify capacity 8 → 13 → 18. A blueprint or unfinished Cottage provides zero. Each living civilian, trainee and soldier uses one bed. Promotion preserves that person's bed. Death frees it once. Losing a Cottage removes five beds with no evictions or deaths. Block new intake when full or over capacity and resume safely after recovery.
- Count reserved beds separately and include them in all admission checks. Never allow a refugee group and the queue to claim the same beds. Future Houses, Manors and Barracks remain deferred.

### 15.2 • Food-only production queue (after 15.1)

- From the moment the camp is founded, allow manual recruitment for 25 Food and one free bed, zero gold, 30 simulation seconds. No level, additional building, Builder, mine or discovery prerequisite. Five orders maximum including the active one. Train sequentially, one at a time. No free automatic orders at founding.
- Manual orders require available food for the price and a bed. Show projected coverage and warn about low food. Do not block manual orders on the old extra minute of rations. Five founders with 40 Food must be able to order immediately, leaving 15 spendable. Production must protect reserved food while residents consume available stock. Keep the existing 3 Food/person/minute upkeep. The separate refugee intake still requires its existing reserve.
- Atomically reserve the quoted Food and bed per accepted order. Respect other reservations, commit exactly once on arrival and release once on cancellation. Never deduct again at spawn. Retain progress if housing is lost or access is blocked. Honor queue order for remaining viable beds. Complete to one named, selectable, idle resident on an accessible tile with a permanent ID. Normal pause and speed settings apply.
- The Keep trial costs 22 Food and takes 27 seconds per new order. Preserve existing price and duration quotes through upgrade. Future data only for Castle at 24 seconds and 20 Food, Citadel at 20 seconds and 18 Food. No new tier construction in this phase.

### 15.3 • Campfire controls (after 15.2)

Show live population, reserved beds, food available, income, upkeep, recruitment cost, countdown, progress and queue out of five. Include Recruit +1, Recruit +5, individual cancellation, Upgrade and optional auto-recruitment off by default. Batch orders take only the affordable and housed quantity. Show the number accepted and why any were skipped. Auto-recruit only when a slot and bed exist and payment leaves a configurable minimum food reserve. Default to one minute of projected demand including queued residents. Explain blocked states and point to Cottage construction. Preserve explicit player control.

### 15.4 • Migration and proof (after 15.2 and 15.3)

Persist settings, queue, prices, durations, IDs, reservations, auto state and progress. Keep previous saves playable. Preserve old paid orders at their original terms without duplicate charges, stock grants or lost residents. Recompute housing from existing structures once and preserve identities. Test full queue, partial batch, simultaneous rescue, interruption, cancellation, loss and recovery of housing, military conversion, access, upgrade and reload. With an unobstructed entrance, verify no early spawn and exactly one arrival at 30 seconds from immediate confirmation without mining. Check UI at 720p and 1080p.

### 15.5 • Balance and Windows handoff (after 15.4)

Run A (25 Food, 30 s, shipping default), B (25 Food, 45 s) and C (35 Food, 30 s) as Campfire trials. Keep other settings matched. Compare balanced, aggressive and conservative on both banks of Crownmere 12 without windfalls or refugees. Record at 10, 20 and 30 minutes. Include first order and arrival, first soldier, civilian and military counts, food shortages, housing stalls, queue downtime, Keep timing and worker allocation. Report any Keep upgrades separately. Retain e29d766 evidence as the historical comparison. Mining is optional. Never script a mandatory switch at five minutes. Keep A for owner testing unless directed otherwise. Verify the extracted Windows build by playing through recruitment, a Cottage, save/load and recruitment after upgrade. Separate observed results from goals.

**Standing direction for the coding agent**

- At session start and each major phase boundary, check this file on design/crownmere-playtest-corrections. Finish the current task safely, compare the SHA with the last applied revision, reconcile approved changes and pin the revision for that phase. Record it in the tracker. Honor explicit owner pins. Read the document directly without merging the design branch.
- Treat design/crownmere-openings at 606775b as historical reference only. Leave that branch intact. Its food-only outside hires, automatic intake, old building prerequisites and population forecasts are retired. The Watchtower and Keep are in scope here.
- An unrelated branch or commit alone does not change the active task. Record relevant differences in the handoff and continue. Do not repeatedly ask whether to incorporate them. Resolve routine implementation details and trial settings locally. Ask only for genuinely blocking owner decisions, missing authorization or risk of losing work. Continue independent tasks while blocked.
- Update the active project's AGENTS.md with this handoff rule and the contextual assignment and permanent service rules. Reconcile Task Progress.md and related docs with verified local work. Preserve existing IDs, history, clickable Waiting on links and accurate phase totals. Add missing rows below. If an ID is already occupied locally, reuse an equivalent task or take the next free number in that phase and document the mapping. Never mark work complete based on this plan alone.

## Continuation • civilian work and permanent military service

### Development sequence

Extend Task Progress.md on the development branch. Keep 3.6 as historical evidence. Harvester is 10.15 there. Reuse matching work, avoid duplicate tasks and preserve current 7.9 and 11.29 work. Add linked prerequisites and refreshed totals.

| Task | Scope | Prerequisites |
|---|---|---|
| 3.7 | Fixed civilian attributes and faster earned practice | 3.6, 10.15 |
| 3.8 | Context orders and five-minute profession commitment | Existing work queue and Scout orders |
| 12.10 | One-time Career Inheritance and permanent service | 3.7, 3.8, 12.2 |
| 11.30 | Commitment feedback and promotion preview | 3.8, 12.10 |
| 7.10 | Versioned saves, migration and replay proof | 3.7, 3.8, 12.10 |

Design save changes alongside the simulation. Retest 7.9 and 11.29 against 3.7. Revalidate 12.8 and 12.9 with 12.10. Add 7.10 and 11.30 to 10.12 before 9.10 and 8.12. Continue the rest of the approved roadmap. Update SERVICE.md, SYSTEMS.md, AGENTS.md, in-game help and superseded test expectations together.

### 3.7 • Civilian development

- Keep each civilian's natural attributes fixed. Remove work-driven attribute gains, including the 54-credit increments and automatic Leadership from civilian level-ups. Continue character levels, career history, nomination checks and earned practice. Preserve permanent identity and use separate military XP starting at zero for new graduates. Civilian XP grants no combat proficiency or command stars.
- Retain the 40/60 natural/practiced job formula and performance rules in section 6. Faster practice must never feed back into base attributes, hauling capacity or duplicate XP. Keep character XP accounting separate from practice tuning. Verify output and growth for different natural aptitudes.
- Tune earned proficiency from zero toward 10–15 at 1 productive minute, 25–35 at 3, 45–55 at 5, 75–85 at 10 and 95–100 at 15. These are trial targets with diminishing returns. Measure every trade including slower stone and gold. Weight verified work by its base effort. Do not grant practice for elapsed time alone. Compare with 4555fe1 and report deviations. Avoid slowing already faster early progression without recording the tradeoff.

### 3.8 • One click assigns a profession and its first target

Select a civilian and right-click a valid world target. Use the same validation and state transition as the roster and unit pane. Show the proposed job and any lock reason before committing. Keep autonomy after the first priority. Never require a second job selection.

| Target | Assignment |
|---|---|
| Tree or forest | Lumberjack |
| Farm, berry bush, deer or fishing spot | Harvester using the indicated method |
| Stone or gold deposit | Miner prioritizing that mineral |
| Unfinished building or upgrade | Builder at that site |
| Damaged friendly building | Builder repair where repair is supported |
| Unexplored ground | Scout and explore around this point under normal fog rules |

Keep the Scout marker, chest, crypt and circular exploration controls. Respect UI input, ownership, visibility and reachability. Invalid orders cost nothing and leave prior work intact. Retarget autonomously after depletion or completion. Preserve valid cargo and credit the original trade once.

- First assignment is immediate. Each successful new profession starts 300 simulation seconds of commitment. Switching targets or food methods within the job is free and never restarts the clock. Pausing freezes it and game speed scales it. Expiry allows change and never stops work.
- Enforce centrally across every command path. Idle, cancellation, depleted nodes, interrupted work, reassignment shortcuts and reload cannot clear the lock. Show remaining mm:ss and explain disabled choices. For the enrollment trial, block starting military training until the civilian commitment expires. Newly arrived idle residents may enlist directly if eligible. Canceled training never shortens a commitment.
- Test 299.9 versus 300 seconds, pause, accelerated play, mid-lock reload, same-job orders and all five founders committed to the same trade. Measure stranded openings before proposing exceptions.

### 12.10 • Career Inheritance

Use only the earned 0–100 proficiency of each row below. Combine every trade the person practiced, regardless of final job or military class. Exclude natural aptitude, effective scores, temporary modifiers and generic Harvesting. For food use the earned method proficiency reconstructed from that method's original credit, once. Keep the general Harvesting ledger for civilian performance. No double counting.

| Earned trade | +12 at mastery | +6 at mastery | +3 at mastery |
|---|---|---|---|
| Chopping | Strength | Agility | Constitution |
| Mining | Strength | Constitution | Dexterity |
| Building | Intelligence | Dexterity | Strength |
| Scouting | Intelligence | Agility | Wisdom |
| Gathering | Wisdom | Intelligence | Agility |
| Farming | Constitution | Wisdom | Strength |
| Hunting | Dexterity | Agility | Wisdom |
| Fishing | Dexterity | Wisdom | Constitution |

- Multiply each contribution by earned proficiency / 100. Sum by attribute before rounding. Limit each bonus to +25 and available headroom to 100. Limit the whole award to +45. For deterministic allocation, proportionally scale capped amounts if over budget, floor each and distribute remaining points to the nearest whole total (halves up) by largest fractional remainder, with stable attribute ID breaking ties. Use fixed-point math. Preserve the raw breakdown and applied result.
- Acceptance example with room under all caps, Chopping 100 and Mining 50 yield +18 Strength, +6 Agility, +6 Constitution and +2 Dexterity. No practice yields no bonus even at maximum aptitude. Test all skills maxed, near-cap attributes, mixed food methods and ties.
- On successful first graduation only, atomically consume tuition, record the civilian snapshot, applied bonuses and persistent inheritance flag, and change service status on the same person ID. No award on preview, enrollment, cancellation, facility loss or failed completion. Settle outstanding deliveries before finalizing the snapshot. Refresh confirmation if a delivery changes the quoted bonuses. Preserve civilian history as read-only.
- Graduates including reserves may never resume civilian work or accept civilian orders. Reclassification, command promotions, hero changes, demotion, save/load and repeated completion events never pay again. Enforce in simulation, UI and AI. Hired soldiers cannot claim a civilian conversion. Apply to active melee and archer courses and reuse for future cavalry and other careers when enabled. Preserve military advancement independent of civilian practice.

### 11.30 and 7.10 • Player feedback and verification

- Preserve the compact portrait HUD and character XP ring. Before enrollment show the recruit's name, level, course, tuition, time, earned skills and attributes before/bonus/after. Warn that service is permanent. Show remaining workers in the job and estimated production lost using recent measured deliveries when available. Label estimates and show unavailable if data is insufficient. Offer Cancel and Begin Training. Use the exact same calculator for preview and graduation. Test keyboard, 720p and 1080p.
- Persist locks, practice, civilian baseline, service status, inheritance receipt and military XP. For legacy saves preserve current attributes, history, cargo and progress. Use saved values as a grandfathered baseline. Where past trade growth already counted, retain old skills for performance and only count further proficiency gains toward inheritance unless an exact pre-growth baseline can be recovered safely. Mark existing soldiers and identifiable prior graduates as already converted without retroactive awards. Preserve ambiguous records and report them. Avoid retroactive timers and duplicate migration. Test before, during and after graduation including interrupted saves.
- Rerun both banks, three openings and reloads with real restrictions. Report first legal role switch, idle time due to locks, first gold delivery, paid arrival, graduation time, inherited stats, economic loss and shortages. Include a separate comparison of immediate versus delayed enlistment. Keep older runs as historical controls.

### Future military design • deferred until stealth and siege exist

Preserve the Scout to Spy career path. Experienced Scouts can eventually enter permanent service, infiltrate under stealth and mark observed targets for friendly siege. Prototype accuracy for catapults, structural damage for rams and reduced dispersion for mortars. Test loss of observation, mark expiry, non-stacking and defensive detection by towers, patrols or Sentinels. Keep this outside current M1B acceptance. Proposed spy ranks, sabotage, bonus percentages and additional units remain design options.

## Earlier roadmap and tracker assignments

Numbers identify tracker phases and tasks. Work down the table, advancing prerequisites as needed. New rows extend the published tracker at 86e26bc. A previously completed feature needs regression coverage where the rules changed.

| Order | Phase and task | Deliverable | Depends on |
|---|---|---|---|
| 1 | 6.6 new | Automatic Scout Reports, queue, preview and speed restoration | Existing discovery decisions |
| 2 | 6.7 new | Scout markers, circular sweeps, chest and crypt detection | 6.6 |
| 3 | 6.8 new and 4.1 regression | Shared resource records, worker recovery, real depletion and cleared plots | Scout observations and harvesting |
| 4 | 10.7 and 10.10 | Compatible storage, Granary, Excavation Site, Miner and mineral deliveries | 4.1 and 6.8, storage before mining |
| 5 | 10.8, 10.9 and 10.13 new | Farm, fishing and unified Harvester including gathering and hunting | 10.7 and 6.8 |
| 6 | 3.6 new, 7.9 new and 11.29 new | Skill model, five roster sorts and connected portrait HUD respectively | Five job definitions, then skill model before UI |
| 7 | 10.3, 10.14 new and 10.4 | Food demand, Cottage capacity, refugee workforce and paid camp queue | 10.2, housing and demand before admission, verify gold via 10.10. Supersede 7.4 household-only result |
| 8 | 5.6 new | B38 Watchtower and fog tests | Existing construction and sight systems |
| 9 | 10.6 | B02 to B03 in-place upgrade and discount | 10.14 and two distinct eligible structures. Verify discount with 10.4 |
| 10 | 12.8 and 12.9 new | Playable melee and ranged facilities respectively | 12.2, Cottage for both, Lumber Shed also for ranged |
| 11 | 10.12, 9.10 new and 8.12 new | Settlement regression, revised openings, Windows build and evidence respectively | All affected gameplay above, then replay before packaging |

Phase 11 tasks 11.24–11.28 and roster task 10.11 remain regression references. Keep approved faction art, accessible controls and existing working presentation. Use available approved equivalents for the Grove. Record missing art separately so simulation work can proceed. No new combat AI, tower attacks, Castle construction or Citadel construction in this pass.

## 1. Scout directives and missed encounters

Keep direct Scout objectives and the contextual profession assignments above. All jobs retain autonomous execution after the initial order.

- A player may mark a destination, click an already discovered chest, crypt or other encounter to mark it for investigation, or right-click terrain or minimap and choose Explore around here. A destination means visit the point. An area means search the surrounding region. Offer clear feedback, cancel, replace and resume automatic scouting. Preserve ordinary left-click minimap camera navigation. Never leak hidden targets via the context menu.
- Route to the selected Scout when specified. Otherwise let one available Scout claim the marker. Show pending when no Scout is available. Release and requeue on reassignment, loss or path failure. Report inaccessible objectives and use bounded retries. Persist orders and progress. Avoid duplicated claims.
- Search from the marked center in widening circular sweeps. Space adjacent passes using actual sight range, route around terrain and patch reachable missed pockets. Divide sectors among Scouts. Intelligence and experience improve path choice without bypassing fog. Display radius and completion. Resume ordinary exploration when finished.
- Reproduce walking past a chest and crypt. Check detection during movement, including fast simulation, not only at waypoints. Record every newly visible encounter and keep unresolved choices reachable even if several appear together. Automatically approach safe reachable discoveries during free scouting. Preserve explicit orders and interrupt for decisions when needed. Marked chests should be approached and claimed once in interaction range under existing reward rules. Never silently commit a Scout to dangerous crypt entry, spend resources or decide a player choice. Alert the player, retain deferred sites, resume after resolution. No repeated XP or rewards on reload.

### Automatic Scout Report modal • owner playtest correction

Every newly prompted player choice must open a centered modal automatically. The small top-right Review choice control is a secondary inbox only. Trigger on a new pending decision ID, not on every sighting or frame. Include refugee camps, chests requiring choices, guarded crypts, ruins and relics. Routine resource sightings and already resolved actions do not interrupt play.

- Show the reporting Scout, location type, a direct question and the actual available choices. Use a compact navy and gold panel with a dim backdrop, a small framed location view at left and observed facts at right. Show site size, visible group count, and visible guard count and types when known. Distinguish “No guards in sight” from “Visibility limited” or “Unknown.” Never guarantee safety from partial information.
- Capture the actual site from an elevated camera into a small render texture at discovery, framing its footprint plus nearby approaches, the Scout for scale if visible, and any visible defenders. Respect faction visibility, fog and terrain occlusion. No stock illustration or omniscient camera. Preserve main camera, selection and zoom. For stale sightings label the last observation and time. Never show current hidden units. If imagery is unavailable, show the known map area and a visibility label without blocking the choice.
- For Ada finding three refugees in a full-capacity test fixture with 5/5 housing and 12 food, show Welcome disabled with exact missing beds and food, recruitment cost and required reserve from live settings. Offer Decide later and Decline. For a crypt, show observed defenders before offering the applicable risk decision. Revalidate eligibility and site state on confirmation.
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
| B17 Cottage / House | 60 wood, adds five beds only when finished. Show current and maximum population. Losing housing blocks new intake without deleting existing people. |
| B38 Watchtower / Sentinel Tree | Founded settlement and Builder. Trial 95 wood and 35 s of base labor. Give passive line of sight under normal fog and terrain rules only while complete. No attacks or automatic claims. Remove its vision on destruction, retaining other observers and explored memory. Count once toward settlement milestones. |
| B03 Keep / Heartwood Sanctuary | Show the upgrade through the selected camp. See 4A. Never place a duplicate camp. |
| B19 Training Grounds | Unlock and construct a melee training facility. Connect to existing military career logic. |
| B21 Archery Range | Unlock and construct a separate ranged training facility. Connect to archer careers. |

Add Miner and Harvester to both roster and inspector through the shared role system. Miner priorities are Auto, Stone and Gold. Route, extract, carry, deposit and earn trade XP. Track stone separately. Gold joins the existing treasury once. Preserve Intelligence, role proficiency, cargo, storage loss handling and save compatibility. No manual node clicking required. Keep the role strip readable using an expanded role menu if needed.

## 4. Welcoming hungry settlers

Replace the household-only behavior under 7.4. Complete the relevant food and enrollment rules in 10.3–10.4. Show group size, food required, stock remaining, housing and projected demand before confirmation. Offer Welcome, Later and Decline. Insufficient food or space keeps a deferred encounter available and explains the shortage. Never charge on discovery or deferral.

On success, charge food once. Each arrival gets a unique persistent person ID, name, attributes, portrait, selectable world actor at an accessible arrival point and an immediately assignable idle roster entry. Count each person once. Five founders plus three arrivals must yield eight residents and eight controllable people. Migrate previously welcomed households without charging again or incrementing population twice. Save and reload before and after acceptance. Prevent duplicate rewards, charges, people or background XP.

Future discovered military groups use a separate gold Hire transaction. Do not charge gold for rescued civilians or confuse hiring an outsider with training an existing resident. No need to spawn military encounters yet.

## 4A. Camp upgrades and paid settlers • tasks 10.3, 10.4 and 10.6

Use Phase 15 Food-only orders for settlers. Preserve Builder-dependent in-place upgrades. Found families retain their own admission rules. Hiring discovered military units remains a separate future gold transaction.

**Proposed playtest settings.** Separate settlement level from individual career levels and building tier. Begin at settlement level 1. First completed Cottage reaches 2. Reach 3 with the Cottage milestone and two distinct completed non-housing building types, e.g. Lumber Shed and Granary. Count each type once per settlement, not each construction or rebuild. Show exact remaining milestones. Preserve earned milestones. Reconstruct known completed types on legacy saves without awarding duplicates.

| Building tier | Price per new settler | Queue time |
|---|---|---|
| B02 Encampment / Sacred Clearing | 25 Food | 30 s |
| B03 Keep / Heartwood Sanctuary | 22 Food | 27 s |
| B04 Royal Castle / Ancient World Tree | 20 Food | 24 s |
| B05 Imperial Citadel / Eternal Tree of Life | 18 Food | 20 s |

- Five founders occupy five of eight beds. Show Build a Cottage when full. No gold required for civilian recruitment.
- At level 3 offer Upgrade to Keep for a trial 360 wood and 100 seconds of base Builder labor, consistent with the earlier opening model. Show the price reduction before the player commits. Reserve materials once, allow an autonomous Builder to claim the job, apply Building skill to labor, and pause without losing work when no Builder is working there. No completion by timer alone. Preserve storage, access routes, site identity, deliveries and existing recruitment during construction. Validate any expanded footprint before charging. On completion change the visual and tier once. Later-tier unlocks and construction costs remain open.
- Use the Phase 15 queue and reserve rules. Show candidate potential and upgraded pricing.
- At arrival recheck reserved goods, housing and safe access. Show a blocked reason and resume when resolved. Settle once, spawn one named, controllable idle person and update population and roster together. Keep the quoted price for active orders. Discounts apply only to orders placed after upgrade completion. Cancellation releases outstanding reservations exactly once. Save queued candidates, progress, prices, milestones and transaction IDs. No duplicate arrivals or free rerolls.
- Test the Phase 15 matrix. Confirm zero-gold recruitment and preserve historical mining evidence.

## 5. Training and the selected-unit HUD

Reuse 12.2 training, without requiring -training in normal play. Show locked facilities and their unlock conditions. Require the appropriate completed building for each course. Walk autonomously to an available drill position. Preserve ID, existing cargo delivery, civilian XP and history through training, cancellation, destroyed facilities, pre-graduation return to work and reload. Successful graduates remain in military service permanently. Avoid an instant military job bypass.

Use the latest chosen compact design. One connected bottom pane with identity, current activity, Career and Follow at left. Center the selected person's portrait within the stat cluster. Strength, Intelligence and Leadership curve down the left. Agility, Wisdom and Potential curve down the right. Use existing icons and live numbers with hover and keyboard descriptions. Wrap a thin clockwise yellow current-level XP ring around the portrait, with level badge below. Remove the redundant linear XP bar. Use actual level thresholds. Put roles at right. Keep the minimap clear, default 90% scale and check 720p, 1080p and ultrawide. Hide together on deselection. No baked-in example values.

## 6. Job skills and the Harvester

Owner correction for playable M1B. This supersedes separate Gatherer and Farmer assignments in earlier briefs. Keep the five-founder start, automatic job execution and optional Scout directives. Preserve the existing military, hero and career systems. No new background producers.

### What players see

- Main job buttons are Builder, Harvester, Miner, Lumberjack and Scout. Idle remains available. Show the current job's effective skill out of 100 beside its name in the selected unit pane and in the roster. Keep the portrait ring for character level XP. Switching jobs must never move that ring.
- Put five small labeled-on-hover, keyboard-focusable icon buttons immediately beneath the roster heading and above the first person. Use hammer, food basket, pickaxe, axe and spyglass. Click once to rank the entire roster by that job's effective skill, highest first, regardless of assignment. Show the chosen job, descending indicator, and its score on every row while preserving each actual role and action. Click again to restore normal order. Sort before pagination, return to page one, break ties by persistent person ID and preserve selection by ID. Never change an assignment on sort. Keep Compare and filters available. Let an optional Harvester sub-menu rank Gathering, Farming, Hunting or Fishing.
- On hover or keyboard focus, explain natural aptitude, contributing attributes, practiced skill, XP until next practice point and resulting bonuses. Career shows all main skills including unassigned jobs and four food specialties. Include the exact work method on the activity line. Use full labels for accessibility. Keep the compact HUD readable at 720p.

### Proposed starting weights and performance

Owner rules are natural aptitude plus practice, one extra unit carried per ten Strength, faster work at higher skill, faster walking and wider vision for Scouts and substantially slower mining. All other coefficients below are adjustable playtest defaults. Use one shared calculation for simulation, ETA prediction, tooltips and ranking.

| Skill | Natural aptitude, attributes on 0–100 | Applies to |
|---|---|---|
| Building | 40% Intelligence + 35% Dexterity + 25% Strength | Construction work |
| Chopping | 55% Strength + 30% Agility + 15% Constitution | Tree cutting |
| Mining | 50% Strength + 35% Constitution + 15% Dexterity | Stone and gold extraction |
| Scouting | 40% Intelligence + 35% Agility + 25% Wisdom | Scout walking speed, sight and planning |
| Harvesting | 40% Agility + 35% Intelligence + 25% Wisdom | General food work |
| Gathering | 45% Agility + 30% Dexterity + 25% Wisdom | Berries and wild plants |
| Farming | 40% Wisdom + 35% Constitution + 25% Intelligence | Planting, tending and collecting crops |
| Hunting | 40% Agility + 35% Dexterity + 25% Intelligence | Tracking and gathering meat |
| Fishing | 45% Dexterity + 35% Wisdom + 20% Intelligence | Catching fish |

1. Compute natural aptitude from fixed civilian attributes. Retain earned trade XP separately. Use the revised trade-specific progression curve for practiced skill, clamped to 0–100. Proposed effective skill = 0.40 × natural + 0.60 × practiced. Round once to nearest whole number, halves up. Example: aptitude 80 and practice 30 give skill 50. Use fixed-point math for deterministic results. Never save a derived score as earned proficiency. Preserve existing training and hero proficiency gates unless explicitly changed.
2. Use the main Harvesting score for the roster. For an individual food task use 75% Harvesting + 25% relevant specialty. Show both the main and task score in the detail view. Split one productive food practice budget 75/25 between Harvesting and its method. Carry integer remainders, award character XP once, and test low-yield trips. Normalize practice per productive work completed so travel, deliberate delays and tool speed cannot farm XP. Civilian practice never raises attributes. Only grant credit for delivered batches, verified construction contributions or newly surveyed terrain and discoveries. No idle, repeated delivery, cancellation, reassignment or reload exploits.
3. Work rate = base rate × (1 + 0.005 × effective skill). Divide duration by this multiplier. Skill 50 means 25% more productive work per second. Only accelerate active labor, never travel, fixed crop growth or payout amounts. Replace overlapping speed modifiers rather than multiplying bonuses twice. Keep depletion and stock conserved.
4. Trial raw labor for the same nominal work batch: 6 seconds for wood or berries, 18 for stone, 24 for gold. Keep actual yield, extraction progress, carrying and deposit separate. Even at maximum skill, stone takes 12 seconds and gold 16. Compare actual delivered units/minute at matched distances. Maintain the current opening economy as a comparison preset.
5. Carry capacity = configured base capacity for that resource + floor(Strength / 10). Strength 9, 10, 59, 60 and 100 add 0, 1, 5, 6 and 10. Apply once to carried quantity, never extraction yield. Respect remaining stock, avoid creating goods and preserve sealed cargo across changes. Use actual capacity in planning.
6. Scout walking multiplier = 1 + 0.003 × Scouting. Sight radius = base radius × (1 + 0.002 × Scouting). At 100 that is +30% speed and +20% radius. Use the real fog visibility calculation, terrain occlusion, detection during travel and sweep spacing. Do not apply the speed boost outside Scouting. Compare old and new progression under the same inputs.

### One food assignment

Harvester automatically considers reachable known berry trios, ready or workable farms, huntable deer and accessible fishing spots. Implement all four paths. No extra job assignment required. Never consult unrevealed information. Score expected delivered food per second using travel, work, return, compatible storage, cargo, competing claims and known risk. Intelligence improves candidate evaluation. Respect method-specific equipment and site requirements and explain blocked methods.

Plant or tend a field, work elsewhere during growth, and return at harvest. Avoid oscillation with a switching threshold and reservations. Reserve deer and fishing access safely. Respect food stock and actual catches. Do not award food for an escaped animal. Deposit at the best reachable Granary or camp. Wake waiting people when scouts report new sources, stores open or crops mature. Keep settlement-level farm placement. Preserve no-direct-order rules.

### Migration and proof

Keep stable serialized job IDs. Convert old Gatherer and Farmer assignments to Harvester. Preserve histories, active routes, reservations, delivery IDs, stored XP and attribute values. Split legacy XP once into the general and matching method ledgers with exact total conservation. Preserve old records for history and eligibility. Reject repeated migration and test already expanded rosters. Keep any displayed score changes explainable.

Run a controlled 10-minute trial on each bank. Compare low, middle and high skill at fixed routes, log work times, quantities, trips, scout distances and real visible tiles. Test a Harvester switching when berries run out, waiting crops, deer, fish, inaccessible food, a new Scout report and a destroyed Granary. Verify no duplicate food or XP. Sort seven or more people including ties, non-specialists and a hidden page-two expert. Test every icon, tooltips, reassignment with cargo, skill changes, save/load and role persistence. Capture the standard Windows build and update Task Progress.md with actual results. Keep the Scout Report modal and all unrelated playtest fixes.

## Trial tuning only

Expose the following as experimental settings for the opening playtest. Reuse established live rules where they exist and document conflicts. These are proposals for measurement, not approved permanent balance.

- Camp capacity 8. Cottage +5 for 60 wood. Granary 60 wood. Farm 120 wood. Excavation Site 90 wood. No mineral prerequisite for the first site.
- Start with 12 food per welcomed person, or 36 for three, plus one minute of food coverage after admission at a trial 3 food per resident per minute. At eight residents that requires 60 stored food before the offer, leaving 24. Test opening supply and first delivery to avoid unavoidable starvation. Tune separately from ordinary outside recruitment.
- Try unlocking Training Grounds after one Cottage for 140 wood. Unlock Archery Range after a Cottage and Lumber Shed for 140 wood. Both may be pursued independently. Avoid requiring a Keep or mandatory melee training before archers. Test 40 wood and 40 seconds per trainee as a separate trial setting.

## Phase 9.10 • ten-minute opening trials

On Crownmere map 12, deploy the wagon first. Start the clock at founding. Use five people, two Lumberjacks, one Harvester, one Builder and one Scout. Log actual starting stocks. Match seed, stock, speed and routes where practical across plans. Use no windfalls, refugees or combat for the comparison. Use a productive B06 Lumber Shed first when it saves travel. Compare against a deliberately poor placement separately. Keep the existing 24 wood shed baseline if unchanged. Trial base labor times are 30 s for Cottage, 45 s for Farm and 50 s for Training Grounds.

| Plan | Construction priorities after the shed | Workforce decision |
|---|---|---|
| Balanced | Cottage → Farm → Excavation Site → Training Grounds → second Cottage as needed → Watchtower → Keep | Retain Scout. Aim to train two arrivals when affordable. |
| Aggressive | Cottage → Training Grounds → Excavation Site → Farm → Watchtower → Keep | Secure food before converting the Scout to melee. Aim for three more trainees from arrivals. Move Farm forward if food is unsafe. |
| Conservative | Watchtower → Farm → Cottage → Excavation Site → Keep → Training Grounds | Keep Scout active. Protect food coverage and aim to train one arrival. |

Use the Phase 15 trials and preserve the 300-second profession commitment. Keep mining optional. Compare bank, opening and recruitment preset under matched conditions.

## Evidence and handoff

Reproduce the reported bugs first. Implement in testable increments and continue through the remaining work. Test fixed seeds from both banks, fog enabled, normal and accelerated play, save/load mid-task, exhausted resources, two competing Scouts and no Scout. Test the same chest and crypt during ordinary exploration and directed sweeps. Verify worker recovery, resource conservation, legal building placement after felling, the Lumber Shed, all seven added structures and the in-place Keep upgrade, food admission, roster control and both courses. Run the existing regression suite. Verify a fresh normal Windows build with screenshots and logs, not only simulation tests.

Replay balanced, aggressive and conservative ten-minute openings. Record first food, depletion, first new resident, time to first soldier, population, food shortfalls, wood, stone, gold and worker downtime. Keep modeled forecasts separate from observed results. Update Task Progress.md and superseded documentation, preserve numbered history, record the build path and commit, and list anything not tested. Do not mark first-time player review complete on the basis of automated checks.