# Intelligent Settlers

[Controls](../M1B/SYSTEMS.md) · [Roadmap](../../Task%20Progress.md#phase-17) · [Trial settings](../../Tools/SettlementChecks/Crownmere-trials.example.json)

## How a decision works

1. Read the person's live instructions. A decision report blocks new orders. Hold retains cargo in place. Stop drops the queue and starts a brief pause. Move immediately plots the reachable part of a route, even when all routine decision slots are busy.
2. On release, deliver a sealed batch before seeking new work. Keep its profession, quantity and receipt intact. Stores compare return cost and expected unload delays. The oldest arrival unloads first, with person ID breaking a tie.
3. A specific job sets the first priority. Check the original target and its reservation again before accepting a queued task. A civilian changing profession uses the ordinary 300-second gate. A player can replace a target without resetting that timer.
4. Idle residents await instructions. Workers compare observed, accessible options in their own profession. A productive assignment keeps its reservation until completion or interruption. A failed approach retries after a delay. A newly observed source can wake workers waiting for materials.
5. A settled score includes predicted work, travel and hauling time. Shorter deliveries matter more during a food shortage. Miners consider stocks and remaining loads. Builders compare remaining labor, walking time, funded sites and pressing housing or food needs before reserving materials. Scouts check mapped encounters, guarded crypts, overlap and useful new sight. Artisans compare funded [orders and workshop availability](INDUSTRY.md#reservations-and-equipment), including specific shortages, proficiency, work remaining and travel.

Strength changes batch size. Intelligence affects how many routes are compared and the balance of measured travel against a short distance estimate. Agility changes speed. Dexterity and Constitution contribute to the existing natural skill formulas. Constitution also limits the penalty on longer jobs. Wisdom increases caution around known hazards. Will supports persistence. Leadership and Loyalty shape congestion estimates. Explicit orders take precedence. No trait changes a profession, teleports a worker, creates resources or awards attributes.

## Trial settings

Edit a copy named `Crownmere-trials.json` next to the executable before starting a new game. Existing saves retain their own tuning. The controller runs at ten ticks per second and saves decisions in stable resident order. Wall-clock timings stay outside game state.

| Setting | Default | Meaning |
| --- | ---: | --- |
| `resumeDelayTicks` | 20 | Pause after moving, configurable from 0 to 300 ticks |
| `decisions.cooldownTicks` | 4 | Minimum gap before another ordinary planning decision |
| `decisions.improvement` | 7 | Percentage preference for the last successful source, plus up to four points from Will |
| `decisions.localTicks` | 100 | Favor suitable work near a recent movement destination |
| `decisions.shortageSeconds` | 60 | Upkeep horizon for food urgency |
| `decisions.mineralBuffer` | 48 | Stock target for automatic mineral comparison |
| `decisions.knownDangerRadius` | 7 | Attention radius around a recorded guarded site |
| `decisions.unitsPerPlanner` | 32 | One routine planning slot per started group of this size, round-robin each tick |

Traits have fixed identities across mirrored starts, recruitment, saves and promotion. `decisions.traits` sets seven preference strengths in order, each from 0 to 10. Set them all to zero to compare against a neutral population.

| Trait | Default | Initial effect |
| --- | ---: | --- |
| Courageous | 4 | Smaller penalty near an observed danger |
| Cautious | 5 | Larger penalty near an observed danger |
| Ambitious | 3 | Prefers longer work and settlement upgrades |
| Industrious | 4 | Prefers prompt productive cycles |
| Protective | 5 | Prioritizes food security |
| Curious | 4 | Values new territory and observed discoveries |
| Resourceful | 5 | Values the last usable batch at a source |

## Reproduce the checks

The `Utility` and `Control` groups run in Unity EditMode and through SettlementChecks. The optional `Scale` group exercises the simulation with 50, 100, 250 and 500 residents. In an isolated Windows player directory, run with `-verifyCampfire -trialA` for input checks or `-verifyCampfire -profileKingdoms` for the rendered benchmark. These runs create their own dated evidence and temporary slots beside the player. They do not use the campaign menu's normal files.

The benchmark gives the test settlement room for its population, 10,000 Food and remembered ground within 60 tiles of camp. It distributes actual residents across reachable land. Three Harvesters, one Miner and one Scout work beside a deliberately large timber crew. Everyone shares the camp entrance. The Scout defers encounters. Each run warms up for 40 ticks, samples 200 ticks, compares 30 more ticks against a restored copy and submits a five-person command. The rendered run samples one tick per frame at strategic zoom. A five-second stall counts an unchanged work state, cell and labor progress, including a worker waiting at a busy entrance. Ordinary Waiting states are reported separately. Timings depend on the machine and rendering conditions.
