# Job skills and the Harvester • 17 December 2026

Owner correction for playable M1B. This supersedes separate Gatherer and Farmer assignments in earlier briefs. Keep the five-founder start, automatic job execution and optional Scout directives. Preserve the existing military, hero and career systems. No new background producers.

## What players see

- Main job buttons are Builder, Harvester, Miner, Lumberjack and Scout. Idle remains available. Show the current job's effective skill out of 100 beside its name in the selected unit pane and in the roster. Keep the portrait ring for character level XP. Switching jobs must never move that ring.
- Put five small labeled-on-hover, keyboard-focusable icon buttons immediately beneath the roster heading and above the first person. Use hammer, food basket, pickaxe, axe and spyglass. Click once to rank the entire roster by that job's effective skill, highest first, regardless of assignment. Show the chosen job, descending indicator, and its score on every row while preserving each actual role and action. Click again to restore normal order. Sort before pagination, return to page one, break ties by persistent person ID and preserve selection by ID. Never change an assignment on sort. Keep Compare and filters available. Let an optional Harvester sub-menu rank Gathering, Farming, Hunting or Fishing.
- On hover or keyboard focus, explain natural aptitude, contributing attributes, practiced skill, base effort until the next practice point and resulting bonuses. Career shows all main skills including unassigned jobs and four food specialties. Include the exact work method on the activity line. Use full labels for accessibility. Keep the compact HUD readable at 720p.

## Proposed starting weights and performance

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

1. Compute natural aptitude from fixed civilian attributes. Retain earned trade XP separately. Award practice for verified base effort. Interpolate between 0, 15, 35, 54, 84 and 100 points at 0, 1, 3, 5, 10 and 15 productive minutes. See the [matched comparisons](../../Review/Production/ConsolidatedM1B/Evidence/Practice/README.md). Proposed effective skill = 0.40 × natural + 0.60 × practiced. Round once to nearest whole number, halves up. Example: aptitude 80 and practice 30 give skill 50. Use fixed-point math for deterministic results. Never save a derived score as earned proficiency. Preserve existing training and hero proficiency gates unless explicitly changed.
2. Use the main Harvesting score for the roster. For an individual food task use 75% Harvesting + 25% relevant specialty. Show both the main and task score in the detail view. Split one productive food practice budget 75/25 between Harvesting and its method. Carry integer remainders, award character XP once, and test low-yield trips. Normalize practice per productive work completed so travel, deliberate delays and tool speed cannot farm XP. No civilian attribute growth occurs. [First graduation](SERVICE.md) uses only eligible earned proficiency from each of eight trades. Generic Harvesting adds no second bonus. Only grant credit for delivered batches, verified construction contributions or newly surveyed terrain and discoveries. No idle, repeated delivery, cancellation, reassignment or reload exploits.
3. Work rate = base rate × (1 + 0.005 × effective skill). Divide duration by this multiplier. Skill 50 means 25% more productive work per second. Only accelerate active labor, never travel, fixed crop growth or payout amounts. Replace overlapping speed modifiers rather than multiplying bonuses twice. Keep depletion and stock conserved.
4. Trial raw labor for the same nominal work batch: 6 seconds for wood or berries, 18 for stone, 24 for gold. Keep actual yield, extraction progress, carrying and deposit separate. Even at maximum skill, stone takes 12 seconds and gold 16. Compare actual delivered units/minute at matched distances. Maintain the current opening economy as a comparison preset.
5. Carry capacity = configured base capacity for that resource + floor(Strength / 10). Strength 9, 10, 59, 60 and 100 add 0, 1, 5, 6 and 10. Apply once to carried quantity, never extraction yield. Respect remaining stock, avoid creating goods and preserve sealed cargo across changes. Use actual capacity in planning.
6. Scout walking multiplier = 1 + 0.003 × Scouting. Sight radius = base radius × (1 + 0.002 × Scouting). At 100 that is +30% speed and +20% radius. Use the real fog visibility calculation, terrain occlusion, detection during travel and sweep spacing. Do not apply the speed boost outside Scouting. Compare old and new progression under the same inputs.

## One food assignment

Harvester automatically considers reachable known berry trios, ready or workable farms, huntable deer and accessible fishing spots. Implement all four paths. No extra job assignment required. Never consult unrevealed information. Score expected delivered food per second using travel, work, return, compatible storage, cargo, competing claims and known risk. Intelligence improves candidate evaluation. Respect method-specific equipment and site requirements and explain blocked methods.

Plant or tend a field, work elsewhere during growth, and return at harvest. Avoid oscillation with a switching threshold and reservations. Reserve deer and fishing access safely. Respect food stock and actual catches. Do not award food for an escaped animal. Deposit at the best reachable Granary or camp. Wake waiting people when scouts report new sources, stores open or crops mature. Keep settlement-level farm placement. An optional right-click sets the first task, even if another method is usually more efficient. Every method belongs to the same profession. Changing method preserves the original five-minute expiry. The worker chooses their route, storage and following jobs.

## Migration and proof

Keep stable serialized job IDs. Convert old Gatherer and Farmer assignments to Harvester. Preserve histories, active routes, reservations, delivery IDs, stored XP and attribute values. Split legacy XP once into the general and matching method ledgers with exact total conservation. Preserve old records for history and eligibility. Reject repeated migration and test already expanded rosters. Keep any displayed score changes explainable.

Run a controlled 10-minute trial on each bank. Compare low, middle and high skill at fixed routes, log work times, quantities, trips, scout distances and real visible tiles. Test a Harvester switching when berries run out, waiting crops, deer, fish, inaccessible food, a new Scout report and a destroyed Granary. Verify no duplicate food or XP. Sort seven or more people including ties, non-specialists and a hidden page-two expert. Test every icon, tooltips, reassignment with cargo, skill changes, save/load and role persistence. Capture the standard Windows build and update Task Progress.md with actual results. Keep the Scout Report modal and all unrelated playtest fixes.
