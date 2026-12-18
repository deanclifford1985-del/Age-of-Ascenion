# Military careers in Crownmere

## Standard settlement

Task [12.2](../../Task%20Progress.md#task-12-2) now runs through buildings. Open **Build** to see requirements and wood shortages. The first Cottage unlocks **B19 Training Grounds** for melee careers. The Cottage and Lumber Shed unlock **B21 Archery Range** for archers. Each costs 140 wood in this trial. Either route can be first. A Keep is unnecessary.

Select an idle arrival or a resident with an expired commitment. Open **Training**, then select a course. A new civilian profession lasts at least 300 simulation seconds. The inspector shows the time left. Courses stay locked through 299.9 seconds. At 300 seconds enrollment is legal if the person is eligible and a funded, reachable yard is available.

The confirmation shows the person's profession and level, all eight earned trade scores, the eligible portion of each score and the before, bonus and final attributes. The staffing count excludes the trainee, dead residents, commanders and anyone else already training. Output loss estimates use actual deposits from the preceding minute, separated by resource. At least two matching loads and a minute of elapsed play are required. Scouts, Builders, idle people and insufficient samples show **Unavailable**. The estimate is a recent rate, with no prediction of work other residents will take over.

Choose **Cancel** or press Esc to return without spending anything. **Begin Training** reserves 40 wood. Tab cycles the controls and Enter activates the focused button. A trainee settles cargo before entering the yard. If a deposit changes the projected bonuses, **Updated inheritance** shows the new values. Confirm to continue or cancel to refund the single reservation. Local play pauses while reviewing, then returns to the previous speed. A shared match does not pause other players.

The trainee walks to an unclaimed drill position at the corresponding finished building. The drill itself takes 400 simulation ticks (40 seconds). Enrollment keeps population and identity. The previous profession stays on record until the final tick. Cancel, reassign or remove that facility before graduation to release the tuition once. Graduation spends the reservation. The same person enters permanent military service and cannot return to civilian work, even in reserve. Select **Service record** or **Career → Career history → Graduation record** to review the award.

### Career Inheritance

The [calculator](../../Assets/LivingSettlement/Progression/Inheritance.cs) uses the original earned proficiency of each method. General Harvesting, aptitude, equipment, level, hero title, service class and current job give no additional credit.

| Trade | +12 at 100 | +6 at 100 | +3 at 100 |
|---|---|---|---|
| Chopping | Strength | Agility | Constitution |
| Mining | Strength | Constitution | Dexterity |
| Building | Intelligence | Dexterity | Strength |
| Scouting | Intelligence | Agility | Wisdom |
| Gathering | Wisdom | Intelligence | Agility |
| Farming | Constitution | Wisdom | Strength |
| Hunting | Dexterity | Agility | Wisdom |
| Fishing | Dexterity | Wisdom | Constitution |

For each column multiply the weight by earned points to obtain hundredths. Sum by attribute. Apply the lower of +25 and the room left to 100. If the capped sum exceeds 45, scale proportionally. Floor each result and distribute the remaining points up to the nearest whole total, rounding halves up. Largest fractional remainders win. Ties use Strength, Agility, Constitution, Intelligence, Dexterity, then Wisdom.

Chopping 100 and Mining 50 give **+18 Strength, +6 Agility, +6 Constitution and +2 Dexterity** with sufficient headroom. Eight mastered skills give **+8, +6, +7, +8, +8, +8** in attribute order. Zero earned practice produces zero bonuses at any aptitude.

The first successful graduation stores the civilian attributes, XP, eligible skill vector, raw hundredths, applied result, person ID, first class, tick and tuition. Civilian history stays readable and closed to further work credit. Character level and XP remain on the original person. Military XP starts at zero. Reclassification, a command change, title, demotion or load cannot reopen inheritance. Existing soldiers, identifiable former graduates and hired military records never receive a retrospective conversion. Older civilian performance remains usable. Only practice above a grandfathered baseline contributes to a later conversion. See [save migration](SYSTEMS.md#save-policy-and-career-hooks).

A resident cannot become a soldier via the general role API. Every course validates its building, eligibility and stock. These costs and unlocks are [experimental](../../Tools/SettlementChecks/Crownmere-trials.example.json). [Course checks](../../Assets/LivingSettlement/Editor/QACourses.cs) and the [earlier Windows playtest](../../Review/Production/PlaytestCorrections/README.md) exercise the standard route. Hiring an outside military group for gold remains future work.

## Separate practice yard

Use `-training` or the Editor’s **Training Yard** toggle to exercise free practice at camp. It has its own **Crownmere-Training.json** save. Combining it with `-wagon` uses **Crownmere-Wagon-Training.json**. These scenarios retain an 80-tick drill and include caster practice.

1. Select a person from the roster or by clicking the person in the world. Choose **Training** in the inspector.
2. Select **Train Melee**, **Train Archer** or **Train Caster** and confirm the preview. The worker completes any sealed delivery first, then finds a reachable unclaimed spot around camp. They never take the storage door. No movement or targeting input is needed.
3. Watch the drill or choose **Cancel training**. The current career remains on record until the course completes. Returning through the ordinary role selector also cancels a pending course.
4. A completed course puts the same person on reserve. Retrain in another military class to change duty. Trade XP, name history, identity and earned command or hero status persist.

| Course | Crown presentation | Grove career hook |
| --- | --- | --- |
| Melee | Swordsman | Wood Elf Warrior |
| Archer | Longbowman | Dryad |
| Caster | Archmage | Druid |
| Spirit bond | Unavailable | Centaur, explicit ceremony only |

The Crown is playable in this scenario. The Grove ceremony is exercised in simulation. Treewalkers remain a separate creature type. Personal headwear, body type and the existing founder portrait can make reserve variants look different from the gallery figure. The inspector shows the assigned profession's skill. During a drill, the actor tries the new kit while the recorded trade is unchanged.

## Boundaries for future development

* `BeginCourse` takes a person and a career. Military jobs cannot bypass training through the civilian order API. Normal play uses the facility and economy rules above. The practice interval is confined to the separate scenario.
* Arrival, drill progress and cancellation share the normal simulation, save and path systems. A sealed batch belongs to its original delivery and credits the original trade once. A role change event fires only on completion or actual reassignment.
* A drill awards no combat XP, kill credit, damage, command star or hero roll. Effective military contributions and their idempotent event records belong to 12.3. A title never grants troop capacity. Promotions, appointment, recall and stand-down operate on the independent career record. The [Crossing roster and Council of War](../M1C/FIRST_BLOOD.md#officer-appointments) implement 12.4–12.7 for the battle scenario. See the **Combat** tab in a settlement veteran’s career for personal stats and issued bonuses.
* [Historical play mode evidence](../../Review/Production/Training/README.md) and [simulation tests](../../Assets/LivingSettlement/Editor/QAService.cs) cover the handoff, full and cancelled courses, concurrent students and save continuity.

## Future Scout to Spy path

An experienced Scout may eventually enter permanent service as a Spy. Preserve the original scouting ledger and one-time conversion when that career is enabled. Once stealth and siege exist, test infiltration and target marking under actual observation. Catapults can improve accuracy, rams can improve structural damage and mortars can reduce dispersion. Check loss of observation, expiry, non-stacking and detection by towers, patrols or Sentinels. Exact percentages, ranks and sabotage remain open. Espionage and siege are deferred.
