# Military careers in Crownmere

## Standard settlement

Task [12.2](../../Task%20Progress.md#task-12-2) now runs through buildings. Open **Build** to see requirements and wood shortages. The first Cottage unlocks **B19 Training Grounds** for melee careers. The Cottage and Lumber Shed unlock **B21 Archery Range** for archers. Each costs 140 wood in this trial. Either route can be first. A Keep is unnecessary.

Select a resident and choose **Training**. A working civilian must finish their 300-second profession commitment first. A newly arrived idle resident may enroll immediately if the building, price and route requirements are met. **Train Melee** and **Train Archer** each reserve 40 wood. The trainee completes existing deliveries, walks to an unclaimed place around the corresponding finished building and drills for 400 simulation ticks (40 seconds). Travel and unloading add to that time. Enrollment does not increase population. The prior job remains on record during the drill. Cancel, reassign or remove that facility to stop the course and release the single reservation. Graduation spends tuition and changes that person's role. A graduate goes on reserve. Military service is permanent. Reclassification leaves the civilian career closed.

A resident cannot become a soldier via the general role API. Every course validates its building, eligibility and stock. These costs and unlocks are [experimental](../../Tools/SettlementChecks/Crownmere-trials.example.json). [Course checks](../../Assets/LivingSettlement/Editor/QACourses.cs) and the [Windows playtest](../../Review/Production/PlaytestCorrections/README.md) exercise the standard route. Hiring an outside military group for gold remains future work.

## Separate practice yard

Use `-training` or the Editor’s **Training Yard** toggle to exercise free practice at camp. It has its own **Crownmere-Training.json** save. Combining it with `-wagon` uses **Crownmere-Wagon-Training.json**. These scenarios retain an 80-tick drill and include caster practice.

1. Select a person from the roster or by clicking the person in the world. Choose **Training** in the inspector.
2. Select **Train Melee**, **Train Archer** or **Train Caster**. The worker completes any sealed delivery first, then finds a reachable unclaimed spot around camp. They never take the storage door. No movement or targeting input is needed.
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
* There is no practice XP, kill credit, damage, promotion or hero roll. Effective military contributions and their idempotent event records belong to 12.3. A title never grants troop capacity. Promotions, appointment, recall and stand-down operate on the independent career record. The player-facing command flow starts at 12.4.
* [Historical play mode evidence](../../Review/Production/Training/README.md) and [simulation tests](../../Assets/LivingSettlement/Editor/QAService.cs) cover the handoff, full and cancelled courses, concurrent students and save continuity.
