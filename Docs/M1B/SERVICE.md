# Military career practice

Task [12.2](../../Task%20Progress.md#task-12-2) adds an optional training yard to the settlement. Use `-training` in the Windows player or enable **Training Yard** on LivingSettlement before entering Play mode. It has its own **Crownmere-Training.json** save. Combining it with `-wagon` uses **Crownmere-Wagon-Training.json**. The standard opening and controls stay unchanged.

1. Select a person from the roster or by clicking the person in the world. Choose **Training** in the inspector.
2. Select **Train Melee**, **Train Archer** or **Train Caster**. The worker completes any sealed delivery first, then finds a reachable unclaimed spot around camp. They never take the storage door. No movement or targeting input is needed.
3. Watch the drill or choose **Cancel training**. The current career remains on record until the course completes. Returning through the ordinary role selector also cancels a pending course.
4. A completed course puts the same person on reserve. Select any civilian profession to resume work. Trade XP, name history, identity and earned command or hero status persist.

| Course | Crown presentation | Grove career hook |
| --- | --- | --- |
| Melee | Swordsman | Wood Elf Warrior |
| Archer | Longbowman | Dryad |
| Caster | Archmage | Druid |
| Spirit bond | Unavailable | Centaur, explicit ceremony only |

The Crown is playable in this scenario. The Grove ceremony is exercised in simulation. Treewalkers remain a separate creature type. Personal headwear, body type and the existing founder portrait can make reserve variants look different from the gallery figure. The inspector shows the assigned profession's skill. During a drill, the actor tries the new kit while the recorded trade is unchanged.

## Boundaries for future development

* `BeginCourse` takes a person and a career. Military jobs cannot bypass training through the civilian order API. A course takes 80 practice ticks at a reachable place. This is a test interval with no live economic price. Future training buildings can supply duration, access and cost after design review.
* Arrival, drill progress and cancellation share the normal simulation, save and path systems. A sealed batch belongs to its original delivery and credits the original trade once. A role change event fires only on completion or actual reassignment.
* There is no practice XP, kill credit, damage, promotion or hero roll. Effective military contributions and their idempotent event records belong to 12.3. A title never grants troop capacity. Promotions, appointment, recall and stand-down operate on the independent career record. The player-facing command flow starts at 12.4.
* [Play mode evidence](../../Review/Production/Training/README.md) and [simulation tests](../../Assets/LivingSettlement/Editor/QAService.cs) cover the handoff, full and cancelled courses, concurrent students and save continuity.
