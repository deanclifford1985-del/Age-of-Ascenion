# Crownmere population and food

The [17 December rules](PLAYTEST_CORRECTIONS.md) replace household-only enrollment. See [the opening trials](../../Review/Production/PlaytestCorrections/README.md#opening-results) for measured timings. The numbers here are editable playtest defaults.

## Residents and capacity

Five idle founders start at one camp. Each living person counts once, regardless of profession, duty, training, title or location. The campsite supplies five beds. A completed **B17 Cottage** adds three for 80 wood. Losing housing blocks further intake above capacity. Existing people keep their work, identity, food requirement and place on the roster.

The top bar shows residents and beds. Hover **Food** for current demand, portions eaten, missed meals and food shared with arrivals. A low stock warns the player. Workers keep gathering, planting and delivering during shortages.

## Welcoming a family

1. Scout under fog. A family in interaction range opens a **Scout Report**. Only confirmed admission spends food. **Decide later** or Escape keeps the decision in the log and frees the Scout. Return through **Review choice** or **Scouts** to see the updated terms. **Decline** closes the offer without payment.
2. Supply beds for everyone and enough delivered food for the whole group plus the required coverage. The offer shows both the proposed payment and the remaining pantry. With three arrivals, the welcome costs 3 × 12 = 36. Eight people eat 8 × 3 = 24 per minute. The first group therefore needs eight beds and at least 60 food.
3. **Welcome** rechecks the offer and finds all three reachable, unoccupied arrival tiles before spending. A blocked entrance, insufficient beds or insufficient food leaves the choice available. Each person receives a unique admission key, persistent ID, individual name and career, attributes, an actor and a portrait. No gold changes hands. The three start idle and appear in the normal selection and comparison flows.
4. Save on either side of admission. The settlement persists the decision or consumed site, charge, people and discovery XP. It never charges the original welcome again when upgrading an earlier household save.

## Food ledger

The [pantry](../../Assets/LivingSettlement/Core/Pantry.cs) starts with eight food in a new match. Every 0.1 simulated seconds after deliveries, add population × the per-minute rate to the saved remainder. Each 600 units of that accumulator owes one portion. Keep the fraction. A pause stops demand. Unloaded berries and grain are fungible. Crops, fruit in the field and goods in transit cannot cover meals or admissions.

`Opening food + delivered food = stored food + food eaten + food shared`

Servings beyond available food count as missed. There is no negative stock, catch-up debt, death or automatic XP penalty. A later deposit restores supply. The welcome reserve rounds projected demand up to whole portions for the configured coverage window. It is a gate at the time of acceptance, so the remaining food can feed residents immediately.

## Compatibility and later systems

The [resident ledger](../../Assets/LivingSettlement/Core/ResidentLedger.cs) keeps founder IDs 1–5 and allocates above the highest ID ever issued. A legacy household becomes individual idle workers without changing population, charging again or granting historical XP. An older village can remain over capacity. Original resource layouts, remaining stock and depleted nodes survive loading. See [migration](../../Assets/LivingSettlement/Editor/QAMigration.cs), [intake tests](../../Assets/LivingSettlement/Editor/QAWelcome.cs) and [real older save checks](../../Tools/SettlementChecks/LegacyTrials.cs).

Outside recruitment remains separate. The [supply forecast](../../Assets/LivingSettlement/Core/SupplyForecast.cs) models possible future recruitment reservations. It does not charge the live pantry. A future military group would use **Hire** for gold. Training an existing person costs wood and adds no resident. Automatic population growth, military encounters and starvation deaths are outside this playtest.
