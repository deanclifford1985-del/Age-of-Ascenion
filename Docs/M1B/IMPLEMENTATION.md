# Age of Ascension  Crownmere M1B

## Owner decision

Players decide who does what. People decide where to go and how to do it. This overrides the right-click survey instructions in M1B. Keep M1A separately runnable. Reuse its maps, camera, fog, terrain, encounters and minimap. Block move, waypoint, target-tree, harvest, build and scout orders for civilians, settlers and scouts at both UI and command layers. Clicking a person inspects and assigns. Never require a work target.

## First playable demo

- Start with exactly five named idle settlers. Five overrides ten for this demo. No separate survey pawn. Use a founded campsite for quick testing. Preserve wagon to campsite founding for the broader scenario without duplicate spawns.
- Roster rows and individual clicks share one role selector. Proposed opening set is Idle, Lumber, Gatherer, Builder and Scout. Allow duplicates. Show role, intent, destination, cargo, waiting reason, Intelligence, level and proficiency. Keep identity, history, XP and stats when changing roles. Swap only the visual child. Release reservations and safely deliver outstanding cargo once.
- Lumber workers autonomously compare reachable known tree and storage pairs by estimated delivered wood per second. Include actual path cost, cutting time, capacity, haul time and congestion. Intelligence improves candidate breadth and estimate quality within a bounded budget. Log choices for QA. Reserve, walk, cut, deplete, carry, deposit and repeat. Credit only delivered stock. Gatherers do the same for berries and food.
- Let players place a settlement-level Lumber Shed blueprint. Builders automatically claim queued sites, reserve and spend wood once, travel, build and find the next project. Show missing funds or blocked sites. Only completed reachable sheds accept wood. Start with shared stock and local deliveries. Recalculate at the next safe decision after completion or loss. A nearby shed should improve throughput by shortening trips without a flat rate bonus. Campsite or Keep remains fallback.
- Scouts choose reachable edges of explored terrain by expected new visible area, travel cost, known danger and overlap. Intelligence improves planning and scouting experience improves routing and avoidance of revisits. Reserve distinct frontiers. Reveal through actual sight. Never score hidden rewards. Resume automatically after discovery choices. When exhausted, return home and wait. Award XP once for new terrain and discoveries.
- Replan on changes with staggered retries. Handle blocked paths, exhausted nodes, cancellations, missing storage and map resets without lost goods, repeated rewards or per-frame global searches.

## Art and progression

Follow the art pack README. Preview Human (Crown) and Nature (Grove) separately. Integrate real Civilian, Lumberjack, Gatherer and Builder models into gameplay. Create a distinctive lightweight Scout variant from the civilian with a mantle and travel pack. No block placeholders. Check silhouettes, team colors, selection, facing, ground contact and shadows at actual and distant zoom. Preview rigs need idle, walk, carry and work animation. Report missing clips. Profile LODs before large battles.

Preserve each person from civilian through army service and command. Award XP for productive contributions. Lumber develops cutting speed, Strength and Agility. Gathering develops Wisdom and Intelligence. See ASCENSION_RULES.md and HeroOffers.cs for proposed tuning, deeds, potential, Luck, Development and six hero paths. Implement eligibility after the core loop and test promotion persistence. Prevent rerolls on reload.

## Follow-on sequence

- Expand population, food consumption, founding, Keep, soil-driven farming, fishing, mining and storage. Sort roster by level, rank, Strength, speed and skills.
- Add melee, ranged and caster training, one to four star promotions, Field Generals, leadership meetings, loyalty and delegation. Players give strategic objectives. Generals choose timing and composition. Preview five swordsmen, five archers and an archmage against five centaurs, five elven archers and a treewalker.
- Preserve refugees, abandoned settlements, chests, guarded crypts, relics, rich fishing and rare island opportunities as exploration goals.

## Acceptance evidence

Use the pinned Unity version. Verify five idle people on fresh start and reset. Assign two Lumber, one Gatherer, one Builder and one Scout via both UI paths. Verify right-click on terrain, trees and minimap issues no unit orders. Observe real deliveries and honest fog reveal. Compare equal timed runs on the same seed and stats with and without a completed nearby shed. Report wood/min and average haul distance. Compare Intelligence levels with a misleading nearby tree across a barrier and novice vs experienced scout coverage. Test two scouts, reassignment while carrying, unreachable jobs and storage loss. Confirm no duplicate credits or stale reservations. Recheck M1A. Provide Console results, gameplay screenshots, measurements, remaining issues and launch steps. Update project status and next-phase notes. Keep main unchanged.



Art pack location is ArtPacks/Ascension. Copy only Models and Editor into Assets/AscensionRoster. The standalone archive also provides the Blender scene, renders and comparison sheets. The rules are in Docs/M1B.
