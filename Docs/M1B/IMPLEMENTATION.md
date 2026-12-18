# Age of Ascension · Crownmere M1B

## Owner decision

[Checkpoint C](../M1C/FIRST_BLOOD.md) adds a separate Crownmere Crossing exercise. The settlement menu can open either bank. Keep combat losses, XP, items and results local to the exercise. The settlement career screen includes the soldier’s actual equipment and combat statistics.

[Checkpoint B](../M1C/INDUSTRY.md) adds Artisan, specialty practice, research and individual equipment. The first military outfit is basic. Only a compatible piece actually worn by its owner changes that person's bonus. Keep workshop commands separate from Scout cancellation.

A newly available choice automatically opens a [Scout Report](SYSTEMS.md#scout-reports) with a field view and observed facts. The inbox lets a player reconsider a deferred offer. Never decide an encounter through a sighting, timeout, navigation input or automatic investigation.

[M1C](../M1C/README.md) supersedes earlier control restrictions. Players can move any controllable unit, queue orders, issue explicit Scout searches and right-click known jobs. Ground movement preserves profession, cargo and commitment. The 300-second profession gate still applies to job changes. Keep automatic work and the separate M1A sandbox.

## First playable demo

- Start with exactly five named idle settlers. Five overrides ten for this demo. No separate survey pawn. Use a founded campsite for quick testing. Preserve wagon to campsite founding for the broader scenario without duplicate spawns.
- The roster and world inspector share one role selector for Idle, Lumberjack, Harvester, Builder, Scout, Miner and Artisan. The connected pane shows the person’s portrait, attributes, level and live XP. Identity, history, attributes, training and cargo persist through a change. Keep the worker’s real work and destination in Career. [Training](SERVICE.md) offers two military routes in the main settlement.
- Lumber workers autonomously compare reachable known tree and storage pairs by estimated delivered wood per second. Include actual path cost, cutting time, capacity, haul time and congestion. Intelligence improves candidate breadth and estimate quality within a bounded budget. Log choices for QA. Reserve, walk, cut, deplete, carry, deposit and repeat. Credit only delivered stock. Harvesters choose berries, crops, deer or fish. Miners extract stone or gold. Camp takes every resource. A Granary takes food and an Excavation Site takes stone and gold.
- Let players place a settlement-level Lumber Shed blueprint. Builders automatically claim queued sites, reserve and spend wood once, travel, build and find the next project. Show missing funds or blocked sites. Only completed reachable sheds accept wood. Start with shared stock and local deliveries. Recalculate at the next safe decision after completion or loss. A nearby shed should improve throughput by shortening trips without a flat rate bonus. The campsite remains the fallback. Apply the same construction lifecycle to the other projects, workshops and an in-place camp upgrade. A forest plot can be cleared before it becomes a construction site.
- Scouts choose reachable edges of explored terrain by expected new visible area, travel cost, known danger and overlap. Intelligence improves planning and scouting experience improves routing and avoidance of revisits. Reserve distinct frontiers. Reveal through actual sight. Never score hidden rewards. Resume automatically after discovery choices. When exhausted, return home and wait. Award XP once for new terrain and discoveries. Choose Explore Area before clicking a search center. Right-click ground or the minimap to move. Shift queues the order. Use Investigate on a known encounter. Detect discoveries along routes. Keep simultaneous and deferred decisions available through the Scout log.
- Replan on changes with staggered retries. Handle blocked paths, exhausted nodes, cancellations, missing storage and map resets without lost goods, repeated rewards or per-frame global searches.

## Art and progression

Follow [the approved art direction](https://github.com/deanclifford1985-del/Age-of-Ascenion/tree/53c08e0c395db94609f249ab4a414f0f25a85113/Docs/UnitConcepts). Use Crown Foundations and Crown Trades for the first five settlers and their jobs. Miner and Farmer use Crown Resources. Scout uses the Ranger reference. Keep gameplay operational with existing visuals until new models are tested in an isolated scene.

Preserve each person from civilian through army service and command. Award XP for productive contributions. Each trade gains earned proficiency while civilian attributes remain fixed. A graduate keeps their civilian record, earns [Career Inheritance](SERVICE.md) once and starts permanent service with separate military XP. See ASCENSION_RULES.md and HeroOffers.cs for proposed tuning, deeds, potential, Luck, Development and six hero paths. Implement eligibility after the core loop and test promotion persistence. Prevent rerolls on reload.

## Follow-on sequence

- The current build includes the [population and food rules](POPULATION.md), housing, shared storage, mining, farming and roster comparison. Phase 15 replaces earlier intake costs. The Campfire offers a five-order Food-only queue, optional automatic recruitment and a Builder-led Keep upgrade. Start with eight beds and 40 Food. Each completed Cottage adds five beds. Harvesters can fish. Later tiers are data only.
- Continue service from the normal melee and archer courses and the caster practice scenario. [Crownmere Crossing](../M1C/FIRST_BLOOD.md#council-of-war) supports one-to-four-star promotions, Field Generals, leadership meetings, loyalty and delegation. Players give strategic objectives. Generals choose timing and composition. Each side fields a commander. Five Swordsmen, five Archers and an Archmage face five Centaurs, five Dryads and a Treewalker.
- Preserve refugees, abandoned settlements, chests, guarded crypts, relics, rich fishing and rare island opportunities as exploration goals.

## Acceptance evidence

Use the pinned Unity version. Verify five idle people on fresh start and reset. Assign two Lumberjacks, one Harvester, one Builder and one Scout via both UI paths. Verify contextual assignment, the five-minute lock, same-job retargeting and Scout objectives without revealing hidden rewards. Verify left-click map navigation. Observe real deliveries and honest fog reveal. Compare equal timed runs on the same seed and stats with and without a completed nearby shed. Report wood/min and average haul distance. Compare Intelligence levels with a misleading nearby tree across a barrier and novice vs experienced scout coverage. Test two scouts, reassignment while carrying, unreachable jobs and storage loss. Confirm no duplicate credits or stale reservations. Recheck M1A. Provide Console results, gameplay screenshots, measurements, remaining issues and launch steps. Update project status and next-phase notes. Keep main unchanged.

Use the live [hero offer implementation](../../Assets/LivingSettlement/Progression/HeroOffers.cs) alongside [the design rules](ASCENSION_RULES.md). Check [the current evidence](../../Review/Production/PlaytestCorrections/README.md) before tuning.
