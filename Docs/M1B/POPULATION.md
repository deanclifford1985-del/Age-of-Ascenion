# Crownmere population and food

The [17 December rules](PLAYTEST_CORRECTIONS.md) cover both rescued families and paid settlers. The [initial opening trials](../../Review/Production/PlaytestCorrections/README.md#opening-results) predate paid recruitment. The numbers below are configurable playtest defaults.

## Residents and capacity

Five idle founders start at one camp. Each living person counts once, regardless of profession, duty, training, title or location. The campsite supplies five beds. A completed **B17 Cottage** adds three for 80 wood. Losing housing blocks further intake above capacity. Existing people keep their work, identity, food requirement and place on the roster.

The top bar shows residents and beds. Hover **Food** for current demand, portions eaten, missed meals and food shared with arrivals. A low stock warns the player. Workers keep gathering, planting and delivering during shortages.

## Welcoming a family

1. Scout under fog. A family in interaction range opens a **Scout Report**. Only confirmed admission spends food. **Decide later** or Escape keeps the decision in the log and frees the Scout. Return through **Review choice** or **Scouts** to see the updated terms. **Decline** closes the offer without payment.
2. Supply beds for everyone and enough delivered food for the whole group plus the required coverage. The offer shows both the proposed payment and the remaining pantry. With three arrivals, the welcome costs 3 × 12 = 36. Eight people eat 8 × 3 = 24 per minute. The first group therefore needs eight beds and at least 60 food.
3. **Welcome** rechecks the offer and finds all three reachable, unoccupied arrival tiles before spending. A blocked entrance, insufficient beds or insufficient food leaves the choice available. Each person receives a unique admission key, persistent ID, individual name and career, attributes, an actor and a portrait. No gold changes hands. The three start idle and appear in the normal selection and comparison flows.
4. Save on either side of admission. The settlement persists the decision or consumed site, charge, people and discovery XP. It never charges the original welcome again when upgrading an earlier household save.

## Recruiting at the camp

1. Select the camp or open **Camp** above **Build**. Review the next settler’s name, potential, cost, time, available stock, projected demand and free beds. Build a Cottage to make space. Send a Scout to reveal resources, assign a founder as Miner and choose **Gold**. A Miner can deliver to the camp before any additional building is complete.
2. Choose **Recruit settler** and confirm. A first arrival at the Encampment costs 40 gold and 40 food. Six residents need 18 food per minute. With one minute of coverage, the camp needs at least 58 food to accept the order. Only 40 leaves spendable stock. The other 18 remains available for meals.
3. One [order](../../Assets/LivingSettlement/Core/Recruitment.cs) holds its price and one bed for the quoted 60 seconds of play. A simultaneous family offer includes the held bed and its future demand. Current meal costs change only on arrival. Cancelling before arrival returns both payments and releases the bed once. Reopening the offer keeps the same candidate.
4. If housing, food coverage or the entrance becomes unavailable, the candidate waits. Resolve the displayed reason to resume. On admission the new resident appears idle near the camp, ready to select, train or assign. A saved game keeps the same order, progress and transaction ID. The [admission tests](../../Assets/LivingSettlement/Editor/QARecruitment.cs) cover blocked arrival, payment, deferral and recovery.

## Upgrading the hub

Select the camp to see the settlement’s level, remaining milestones and the next price. Founding starts level 1. Completing a Cottage earns level 2. Finish two distinct non-housing types to reach level 3. A Watchtower counts once, as does each other eligible type. The settlement remembers completed types even after demolition. Existing construction records restore this progress on older saves.

Confirm **Upgrade** with an assigned Builder and 360 available wood. The Builder claims a reachable work position on the original perimeter. The camp remains the same depot with the same delivery entrance. Work takes 100 seconds of base labor, modified by Building skill. Progress pauses without an active Builder. Cancelling before completion returns the reservation once. The finished Keep or Heartwood Sanctuary cannot be removed or rebuilt.

A pending recruit keeps the original quote. A fresh order at tier 2 costs 32 gold and 32 food. With six residents and one spare bed, the new order requires at least 53 food in the pantry. Castle and Citadel prices are reserved for future tuning. See [upgrade checks](../../Assets/LivingSettlement/Editor/QAUpgrades.cs) and [B38 visibility tests](../../Assets/LivingSettlement/Editor/QATowers.cs).

## Food ledger

The [pantry](../../Assets/LivingSettlement/Core/Pantry.cs) starts with eight food in a new match. Every 0.1 simulated seconds after deliveries, add population × the per-minute rate to the saved remainder. Each 600 units of that accumulator owes one portion. Keep the fraction. A pause stops demand. All delivered food, including meat, berries and crops, supplies the same pantry. Crops, fruit in the field and goods in transit cannot cover meals or admissions.

`Opening food + delivered food = spendable food + meals + family payments + paid admissions + pending food`

`Mined gold delivered + other gold received = spendable gold + paid admissions + pending gold`

Servings beyond available food count as missed. There is no negative stock, catch-up debt, death or automatic XP penalty. A later deposit restores supply. The welcome reserve rounds projected demand up to whole portions for the configured coverage window. It is a gate at the time of acceptance, so the remaining food can feed residents immediately.

## Compatibility and later systems

The [resident ledger](../../Assets/LivingSettlement/Core/ResidentLedger.cs) keeps founder IDs 1–5 and allocates above the highest ID ever issued. A legacy household becomes individual idle workers without changing population, charging again or granting historical XP. An older village can remain over capacity. Original resource layouts, remaining stock and depleted nodes survive loading. See [migration](../../Assets/LivingSettlement/Editor/QAMigration.cs), [intake tests](../../Assets/LivingSettlement/Editor/QAWelcome.cs) and [real older save checks](../../Tools/SettlementChecks/LegacyTrials.cs).

The older [supply forecast](../../Assets/LivingSettlement/Core/SupplyForecast.cs) is historical. Its estimates never charge the live pantry. A future military group would use **Hire** for gold. Training an existing person costs wood and adds no resident. Automatic population growth, military encounters and starvation deaths are outside this playtest.
