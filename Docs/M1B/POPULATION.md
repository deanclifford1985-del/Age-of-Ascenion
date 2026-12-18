# Crownmere population and food

[Phase 15](PLAYTEST_CORRECTIONS.md) changes settlement recruitment and housing. Families still have separate admission terms. The [initial opening trials](../../Review/Production/PlaytestCorrections/README.md#opening-results) predate paid recruitment. The numbers below are configurable playtest defaults.

## Residents and capacity

Five idle founders start at one camp. Each living person counts once, regardless of profession, duty, training, title or location. The Campfire supplies eight permanent beds from founding onward. A **B17 Cottage** costs 60 Wood and adds five beds on completion. Two finished Cottages bring the total to 18. A plan, work in progress or demolished building contributes none. A trainee or soldier keeps the same bed through training and promotion. A death frees one bed. Losing housing blocks new orders until there is space again. Existing people keep their work, identity, food requirement and place on the roster.

The top bar shows residents and beds. Hover **Food** for current demand, portions eaten, missed meals and food shared with arrivals. A low stock warns the player. Workers keep gathering, planting and delivering during shortages.

## Welcoming a family

1. Scout under fog. A family in interaction range opens a **Scout Report**. Only confirmed admission spends food. **Decide later** or Escape keeps the decision in the log and frees the Scout. Return through **Review choice** or **Scouts** to see the updated terms. **Decline** closes the offer without payment.
2. Supply beds for everyone and enough delivered food for the whole group plus the required coverage. The offer shows both the proposed payment and the remaining pantry. With three arrivals, the welcome costs 3 × 12 = 36. Eight people eat 8 × 3 = 24 per minute. With five founders and an empty queue, the first group therefore needs eight beds and at least 60 Food. Each pending order adds its bed and future demand. One queued resident raises the requirement to nine beds and 63 spendable Food.
3. **Welcome** rechecks the offer and finds all three reachable, unoccupied arrival tiles before spending. A blocked entrance, insufficient beds or insufficient food leaves the choice available. Each person receives a unique admission key, persistent ID, individual name and career, attributes, an actor and a portrait. No gold changes hands. The three start idle and appear in the normal selection and comparison flows.
4. Save on either side of admission. The settlement persists the decision or consumed site, charge, people and discovery XP. It never charges the original welcome again when upgrading an earlier household save.

## Campfire recruitment

Select the Campfire in the world or use its button above **Build**. Start with five idle founders, 40 Food, zero Gold and three free beds. You can recruit immediately. The panel shows spendable Food, actual deposits during the last 60 game seconds, current upkeep, beds and reservations. The projected coverage assumes no further deliveries and includes residents already in line.

| Order | Food | Gold | Seconds | Availability |
| --- | ---: | ---: | ---: | --- |
| Campfire | 25 | 0 | 30 | From founding |
| Keep | 22 | 0 | 27 | On upgrade completion |
| Castle | 20 | 0 | 24 | Future data only |
| Citadel | 18 | 0 | 20 | Future data only |

- **Recruit +1** reserves the price and one bed immediately. With 40 Food this leaves 15 available for meals. Six people need 18 per minute. Low coverage is a warning for manual orders. You can use the last 25 Food.
- **Recruit +5** accepts as many as stock, beds and the five slots allow. The result explains any shortfall. The queue trains one resident at a time in acceptance order. **P** pauses both production and upkeep. All timers use game time.
- **Cancel** on any row releases that reservation once and turns automatic orders off. Cancelling the first order discards its progress. Other residents retain their terms and place in line. A replacement gets a new order key. The cancelled name and potential return to the applicant pool.
- **Auto off** is the default. Turn it on to queue at most one order per simulation tick, subject to space and the reserve. Use **−** or **+** for 30-second adjustments. By default payment must leave 60 seconds of upkeep for everyone living, everyone queued and the proposed arrival. Five founders need 25 + 18 = 43 Food to place the first automatic order. Turning auto off leaves existing orders intact. Changing the auto reserve never changes family admission.
- When housing is lost, the first order has priority for any surviving bed. The queue holds progress if no bed or entrance is available. A ready candidate waits for a reachable, unoccupied arrival tile. Each arrival takes a permanent ID and becomes a selectable idle resident. The payment transfers from reserved to spent once. The next order starts at zero progress.

See the [queue](../../Assets/LivingSettlement/Core/Recruitment.cs), [admission tests](../../Assets/LivingSettlement/Editor/QARecruitment.cs) and [Campfire checks](../../Assets/LivingSettlement/Editor/QACampfire.cs).

## Upgrading the hub

Select the camp to see the settlement’s level, remaining milestones and the next price. Founding starts level 1. Completing a Cottage earns level 2. Finish two distinct non-housing types to reach level 3. A Watchtower counts once, as does each other eligible type. The settlement remembers completed types even after demolition. Existing construction records restore this progress on older saves.

Confirm **Upgrade** with an assigned Builder and 360 available wood. The Builder claims a reachable work position on the original perimeter. The camp remains the same depot with the same delivery entrance. Work takes 100 seconds of base labor, modified by Building skill. Progress pauses without an active Builder. Cancelling before completion returns the reservation once. The finished Keep or Heartwood Sanctuary cannot be removed or rebuilt.

All queued residents keep the price and duration they were promised. Only new orders receive the Keep terms. The eight base beds stay open. See [upgrade checks](../../Assets/LivingSettlement/Editor/QAUpgrades.cs) and [B38 visibility tests](../../Assets/LivingSettlement/Editor/QATowers.cs).

## Food ledger

The [pantry](../../Assets/LivingSettlement/Core/Pantry.cs) receives 40 Food once when founding completes. A new packed wagon has no grant until it deploys. Every 0.1 simulated seconds after deliveries, add population × the per-minute rate to the saved remainder. Each 600 units of that accumulator owes one portion. Keep the fraction. A pause stops demand. All delivered food, including meat, berries and crops, supplies the same pantry. Crops, fruit in the field and goods in transit cannot cover meals or admissions.

`Opening food + delivered food = spendable food + meals + family payments + paid admissions + pending food`

`Mined gold delivered + other gold received = spendable gold + legacy Gold payments + legacy Gold held`

Servings beyond available food count as missed. There is no negative stock, catch-up debt, death or automatic XP penalty. A later deposit restores supply. The welcome reserve rounds projected demand up to whole portions for the configured coverage window. It is a gate at the time of acceptance, so the remaining food can feed residents immediately.

## Compatibility and later systems

[V7 migration](../../Assets/LivingSettlement/Core/RecruitMigration.cs) preserves V6 and earlier slots. It applies the new bed counts to surviving buildings once. Existing Food, Gold, residents, commitments, work receipts, quotes and paid Cottage costs survive. A previously stocked wagon cannot claim more Food. A legacy 40 Gold and 40 Food order can finish on its original 60-second schedule or be refunded in both currencies. New orders use the table above. A migrated campaign retains its existing resource and service history.

The [resident ledger](../../Assets/LivingSettlement/Core/ResidentLedger.cs) keeps founder IDs 1–5 and allocates above the highest ID ever issued. A legacy household becomes individual idle workers without changing population, charging again or granting historical XP. An older village can remain over capacity. Original resource layouts, remaining stock and depleted nodes survive loading. See [migration](../../Assets/LivingSettlement/Editor/QAMigration.cs), [intake tests](../../Assets/LivingSettlement/Editor/QAWelcome.cs) and [real older save checks](../../Tools/SettlementChecks/LegacyTrials.cs).

The older [supply forecast](../../Assets/LivingSettlement/Core/SupplyForecast.cs) is historical. Its estimates never charge the live pantry. A future military group would use **Hire** for gold. Training an existing person costs wood and adds no resident. Houses, Manors, Barracks, military encounters and starvation deaths are outside this playtest.
