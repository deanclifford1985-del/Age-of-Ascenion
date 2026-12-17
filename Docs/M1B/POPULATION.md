# Crownmere population and food

[Task 10.1](../../Task%20Progress.md#task-10-1) defines the rules that tasks 10.2–10.4 must support. The five-founder game still counts delivered food without consuming any. Day length, appetite, safe reserve, housing limits, recruitment cost and duration are balance inputs. This document sets no live values.

## Count people once

* Population equals living named residents plus welcomed residents who have no person record yet. Idle people, each deployed soldier, a hero, a general and their staff each eat once per person. A title, mount, model, command appointment, scouting absence or job change creates no extra mouth. Dead records stay in history and stop eating.
* A discovered family still awaiting a decision costs nothing. Accepting the existing refugee choice adds the three residents once. The current build keeps them in the household count. With roster expansion, enrolling a welcomed resident creates one named idle career, reduces the household count by one and keeps total population unchanged. Households never reserve work or receive background XP.
* A new recruit from outside the settlement adds one living person on arrival. Training, enrolling an existing resident, recall and returning from military service are career changes. Dismissal from a job returns the person to idle.
* For new named residents, allocate persistent IDs above the highest ID ever issued, including deceased residents. Persist the allocator, enrollment identity, name history and attributes. Show Potential before confirming recruitment. Use the same stat distribution and selection rules on both banks. The next role is always the player's choice.

## Account for food

Use fixed simulation ticks. Carry forward integer person-ticks so rounding never creates free food. For an interval of constant population, add population × elapsed ticks to the previous remainder. Divide by the configurable person-ticks per food unit. The quotient is demand and the remainder carries over. Split at every change to the population. Pause accrues no demand. The same elapsed simulation time owes the same amount at every rendering speed.

Only delivered food in shared storage is available. Food growing in the world, promised by an open ticket or in a worker's basket cannot pay demand. At each accounting boundary apply deposits once, settle existing dues and then evaluate discretionary growth. Never spend reserved food twice. Record unmet demand separately and cap consumption at available stock. Do not allow a negative stock counter. A shortage event must be visible even if a later delivery restores coverage.

| Condition | Player information | Permitted effects |
| --- | --- | --- |
| Covered | Residents, available food, projected demand and reserve horizon | Recheck intake, capacity and reserve before any new recruitment. |
| Low reserve | How long the stock lasts and why growth is blocked | Pause discretionary growth. Continue work and delivery. |
| Shortage | Missing portions and current supply | Charge available stock only. Keep essential work and refugee choice available. No unapproved death, movement, production or XP penalty. |
| Recovered | Current balance and restored coverage | Resume eligible work once. Do not repeat past payouts or add catch-up recruits. |

## Growth and recruitment

1. Show an outside candidate only for a founded settlement. Preview the all-in cost, capacity, resulting demand and food remaining. Include every accepted intake reservation once in those totals.
2. An accepted request must fit the approved housing capacity and leave enough delivered food to cover the existing residents and candidate for the reserve horizon, including the accrued fraction. Block intake during shortages. A welcomed family may temporarily exceed housing capacity. Existing residents still count and remain eligible for roles.
3. Reserve the quoted cost and capacity against a stable request ID. At completion recheck projected coverage and a reachable open arrival point. If blocked, show the reason. Cancel once and release only unspent reservations. A successful admission spends the reservation once and creates exactly one named person. Store the consumed admission ID with the save.
4. Population can grow only from an accepted family, a confirmed admission or a future explicitly enabled growth event that passes the same gate. Idle time and a food surplus alone never spawn workers in the prototype.

## Verification boundaries

[SupplyForecast](../../Assets/LivingSettlement/Core/SupplyForecast.cs) is a read-only calculator with explicit test inputs. [QA](../../Assets/LivingSettlement/Editor/QAPopulation.cs) checks rounding, split intervals, household enrollment, death, scarcity, reserved stock and growth projections against the real settlement model. The forecast does not mutate a save or spend stock.

## 10.2 · Existing saves and additional people

The [resident ledger](../../Assets/LivingSettlement/Core/ResidentLedger.cs) upgrades the original five records in memory. Reading never changes a file. Missing roster metadata is accepted only for the five-founder shape. The allocator starts at 6. All subsequent IDs remain allocated for the life of the settlement, including deceased records. The save validator rejects missing or duplicated IDs, duplicate admission keys, unsupported versions and a rolled-back allocator.

An internal admission call models the final step **after** payment and housing approval. The positive key identifies the original admission. The allocator, career, key and household status are persisted together. A blocked entrance or repeated key consumes nothing. The new resident starts idle on a known, reachable tile near the camp and cannot displace another resident, a reserved next step or a door. Enrolling a member of a welcomed family subtracts one from the unassigned household count. An outside arrival increases population by one. The same sequence of starting attributes and potential is used on both banks.

The [migration tests](../../Assets/LivingSettlement/Editor/QAMigration.cs) cover prior slots, a working founder with cargo, both kinds of arrival, reassignment, death, repeat claims and invalid records. The [Game view test](../../Tools/SettlementChecks/Roster.cs) adds two people in a disposable session. Additional IDs temporarily reuse the five existing looks, including portraits. Their careers and selection stay separate. Normal play still starts and works with the original five. A welcomed family counts toward population without generating three extra workers.

## Next dependencies

Task 10.3 must persist the remainder, accounting time and historical consumption. Replace the current validator's equality between pantry and cumulative deliveries with a reconciliation of deliveries, spending, consumption, reservations and remaining food. Task 10.4 must connect the recruitment queue and housing checks, then prove reload during intake, cancellation, capacity loss and blocked arrivals. Task 10.12 repeats these checks for both banks.
