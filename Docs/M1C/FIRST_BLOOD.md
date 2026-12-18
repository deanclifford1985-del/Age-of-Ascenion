# First Blood · Combat and command

[Task Progress](../../Task%20Progress.md#phase-19) · [Individual orders](INTELLIGENCE.md) · [Production](INDUSTRY.md) · [Permanent service](../M1B/SERVICE.md)

## Battle for Crownmere Crossing

Start a settlement and use **Menu → Play Crown** or **Play Grove**. In the Windows package, **Crownmere Crossing.cmd** and **Crownmere Crossing Grove.cmd** are direct shortcuts. The exercise opens paused. You can look around with **C** for the keep, **Home** for your bank and **Alt + WASD** to pan. Press **P** to start or pause. The top bar also has speed controls. Both armies begin with all twelve troops on their own bank.

- Crown deploys five Swordsmen, five Archers, an Archmage and a Field General.
- Grove deploys five Centaurs, five Dryads, a Treewalker and a Grove Warden.
- Victory requires eliminating all opposition or holding the central circle for 180 cumulative uncontested seconds. Empty and contested time adds nothing. Both sides keep earned time. Simultaneous annihilation is a draw.
- The terrain, objective and two control totals are public. The opposing roster, military statistics and equipment losses are sealed until the result. Only current shared vision reveals enemy positions. The original Crownmere keep is solid. Try taking a flank if the two armies are holding opposite sides of the island.

Right-click ground to move and a visible enemy to attack. Press **A** then click to advance and engage on the way. Use **Shift** to queue. **H** holds, **S** stops and **Retreat** withdraws to the bank. Click a roster name for one unit, a company button for a line, or select directly on the map. Press **R** to inspect veterans for command. Use **O** to issue a strategic order or recall a company. Keep an eye on the top of the screen for a fallen officer.

Open **Record** for a running total. A final report shows the outcome and each army's control, survivors, kills, damage, military XP, lost items and attack totals. Save before leaving to resume later. The battle menu can restart, switch banks or restore the town and its camera. The settlement menu can also load a battle.

Each match has its own people. The exercise never advances the town clock or transfers units, equipment, XP or casualties to it. Both armies use one local battle slot under `Application.persistentDataPath/Crownmere-Crossing/Battle.sav` with `.bak` on replacement. Settlements use `Crownmere-v10` and can still read earlier slots. The Armory practice file in the package remains the played Checkpoint B town. In the settlement, inspect a military graduate under **Career → Combat** to see the effect of issued equipment.

## Personal combat statistics

A unit has a fighting style, its own attributes and its issued gear. A title or a rank does not change the style. A graduate keeps the values on the graduation record, including its one-time inheritance. The equipment ledger supplies the currently worn weapon and armor bonuses. An item in the Armory, on another soldier or lost in the field has no effect. Civilians have health but no damaging attack.

The [trial configuration](../../Tools/SettlementChecks/Crownmere-trials.example.json) contains the `combat` section. Each saved V10 settlement takes its own copy. Older saves keep their careers, issued items, duties and prior files. These trial values can change with playtesting.

| Statistic | Default calculation |
| --- | --- |
| Maximum health | Style + 110% of Constitution |
| Physical attack | Physical style + 12% of Strength + issued weapon |
| Magic attack | Magic style + 16% of Intelligence |
| Armor | Style + 4% of Constitution + issued armor and helmet |
| Resistance | Style + 7% of Wisdom |
| Attack period | Style less 5% of Agility in tenths of a second, always longer than the windup |
| Range | Style in tenths of a map cell |
| Movement | Style + 70% of Agility in hundredths of a cell per second on standard ground |
| Accuracy and evasion | Style + 16% of Dexterity or 9% of Agility respectively |
| Morale | Style + 26% of Will + one point per ten Loyalty |

Attribute contributions round to the nearest integer. A zero attack channel stays zero. Accuracy minus target evasion gives a hit chance bounded by 15% and 98%. Each nonzero channel loses 90% of the matching defense, rounded, with a minimum of one point on a hit.

[Combat checks](../../Assets/LivingSettlement/Editor/QACombatStats.cs) graduate three professions, load a played Checkpoint B settlement, make a Bronze Sword and follow the bonus between two people.

## Engagements

Each fixed step is 100 ms. A unit reserves the far end of its step before moving and releases the previous cell on arrival. Groups assign a separate destination to each member. The two armies know the terrain within the battle boundary. A surveyed cell in the mist does not reveal the troops occupying it. Sight follows living members of the same force. Losing sight of a designated target ends live pursuit at the last observed position.

A melee strike needs the target to remain in reach through windup. An arrow or spell launches before its impact and can miss a moving target. Death during flight does not erase an arrow already loosed. Damage is capped at the health left. All attacks due on a tick leave their sources before impacts resolve. Morale responds to injury, nearby casualties, the loss of an officer and recovery time. A shaken soldier with no direct instruction can withdraw. Move, Hold and direct retreat have priority.

A fallen person leaves the active roster, vacates their bed and releases work, enrollment and group claims. The identity and its career remain available to the match. Unpaid cargo yields no stock. The equipment ledger records loss with the wearer's ID.

## Service awards

Military XP uses the existing 100 points per level. An effective hit grants its actual damage in service XP. The killing blow grants another 35. Stopping a caster during its windup grants another 20. Misses, excess damage, aiming, movement, promotion and changing orders grant nothing. Each person records their own strike numbers and unique enemy IDs. A missile already launched can complete a fallen archer's record, with no new hero offer.

The circle has a six-cell radius. A soldier holding the contested circle continuously for 30 seconds earns 100 XP once. After both sides have challenged the circle, the residents who personally occupy it for ten cumulative seconds of uncontested control earn one distinct objective and 80 XP. A second capture of this same island is still one objective. The victory clock runs separately.

[Service verification](../../Assets/LivingSettlement/Editor/QAFieldService.cs) repeats a save during an arrow's flight, a simultaneous lethal exchange and a challenged objective. The loader checks distinct receipts, total inflicted and received damage, casualties, equipment ownership, pending missiles, movement and experience. The disk save has a checksum and a previous copy.

## Companies and silhouettes

The scenario reuses the workshop rigs, cloth, tools, skinning and contact shadows. The references below describe the visual stages chosen for the field. They have no bearing on earned command rank or weapon bonuses. The Crown Archer wears the Longbowman kit.

| Faction | Rig | Stage | Approved row |
| --- | --- | --- | --- |
| Crown | Swordsman | II | [Crown-Foundations · 3/II](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/53c08e0c395db94609f249ab4a414f0f25a85113/Docs/UnitConcepts/Crown-Foundations.png) |
| Crown | Longbowman | II | [Crown-Cavalry · 1/II](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/53c08e0c395db94609f249ab4a414f0f25a85113/Docs/UnitConcepts/Crown-Cavalry.png) |
| Crown | Archmage | III | [Crown-Command · 1/III](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/53c08e0c395db94609f249ab4a414f0f25a85113/Docs/UnitConcepts/Crown-Command.png) |
| Crown | Field General | IV | [Crown-Command · 3/IV](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/53c08e0c395db94609f249ab4a414f0f25a85113/Docs/UnitConcepts/Crown-Command.png) |
| Grove | Centaur | II | [Grove-Cavalry · 2/II](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/53c08e0c395db94609f249ab4a414f0f25a85113/Docs/UnitConcepts/Grove-Cavalry.png) |
| Grove | Dryad | II | [Grove-Cavalry · 1/II](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/53c08e0c395db94609f249ab4a414f0f25a85113/Docs/UnitConcepts/Grove-Cavalry.png) |
| Grove | Treewalker | III | [Grove-Siege · 1/III](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/53c08e0c395db94609f249ab4a414f0f25a85113/Docs/UnitConcepts/Grove-Siege.png) |
| Grove | Grove Warden | IV | [Grove-Command · 3/IV](https://github.com/deanclifford1985-del/Age-of-Ascenion/blob/53c08e0c395db94609f249ab4a414f0f25a85113/Docs/UnitConcepts/Grove-Command.png) |

The simulation drives the attack phase of the existing hand and foot solvers. Bow hands draw and release, infantry follows through behind the shield, the Archmage raises a staff, the Centaur leans from planted hooves and the Treewalker swings its branches. The field camera shows projectile arcs and health bars. A unit out of sight is absent from the view, minimap and hit tests. The central keep on the original island occupies five by five cells. Missiles and walking routes respect its footprint.

Each side has a cached in-engine portrait per deployed outfit. People with the same outfit share its portrait. Selection, names and military careers always use IDs. The settlement's original portrait preferences are unaffected.

## Officer appointments

Open **Roster** with **R** and inspect a living member. **Promotion** marks a qualified candidate. Choose **Promote** in the record. Stand down a serving officer or recall an officer in reserve from that same record. Rank and service XP are preserved. The company uses military levels. The original portrait stays with the officer. A command standard and one through four white pips mark active appointments.

| Appointment | Service level | Leadership | Distinct objectives | Subordinates |
| --- | ---: | ---: | ---: | ---: |
| Sergeant | 5 | 35 | 0 | 8 |
| Lieutenant | 10 | 50 | 2 | 16 |
| Captain | 15 | 65 | 5 | 24 |
| Field General | 20 | 80 | 9 | 36 |

Each scenario company includes one active Field General and veterans with established service histories. The first two melee troops and second and fourth bow troops can demonstrate the four successive promotions immediately. Military service earned before deployment and the objectives in those records are separate from the XP and deeds reported for this engagement. One crossing can supply only one new distinct objective per person. There is no XP or attribute grant for an appointment. The exercise does not write back to a settlement.

[Promotion checks](../../Assets/LivingSettlement/Editor/QAOfficers.cs) exercise each prerequisite, active and reserve states, permanent service, save continuity and protection against a repeated award.

## Council of war

Press **O** or choose **Orders** in battle. The council pauses play while open. It uses your selected officer, the commander of the selected soldier, or the highest-capacity officer available. Use **Next officer** to cycle. With no active officers, the roster opens so you can recall or promote a veteran.

| Order | Action |
| --- | --- |
| Defend | Take a guard position near your marker. Hold the line and answer threats in reach. |
| Patrol | Move between the present rally point and a second marker. Turn back after each sweep. |
| Capture | Enter the marked area and hold it. Only the circle around the keep scores control. |
| Raid | Strike near the marker, prefer vulnerable bows and withdraw after the attack. |
| Assault | Advance on the marker. Engage local resistance and press toward visible enemies. |
| Escort | Keep close to the chosen ally. Cover the ally when it moves and engage threats nearby. |
| Retreat | Break contact immediately, move to the marker and hold at the fallback position. |
| Regroup | Bring the living company together at the marker and restore the formation. |

1. Choose a mission. Select a point on the map, a preset landmark or **Pick on field**. The last option returns you to play until you click the ground or minimap. **Escort** instead offers a living ally to protect. Their own orders remain independent.
2. Use **Recommend** for a proposed mix of troops or toggle people by name. The count excludes the officer. Fallen soldiers, officers, the protected ally and troops already serving another commander are unavailable. Low Loyalty reduces morale and recommendation priority. Adding a soldier below 30 Loyalty needs explicit consent, except for an emergency retreat. Changing a proposal clears that consent.
3. Choose a maximum wait of 0, 3, 5, 10 or 30 seconds. Leadership, Intelligence and the size of the force determine the actual muster time within this limit. Retreat and Regroup leave immediately. A route shows the commander's plan and the estimate assumes clear lanes. Intelligence improves assessment of slow troops and alternative paths. Wisdom sets the safety margin around observed enemies and affects target assessment. Traffic, contact and moving targets can change the march.
4. Choose a withdrawal threshold. This compares the remaining health of the whole force with the starting maximum, including the fallen. The default is 30%. **Off** disables this automatic withdrawal. The commander can help restore nearby morale. Losing an escort target sends its guard back to the bank.
5. Select **Issue order**. Once underway, **Replace order** revises the mission. Direct orders to a soldier detach only that person. A direct order to the officer or **Recall** ends the mission. Troops hold for new instructions. A fallen commander triggers a single visible rally, then the player can take over or appoint a replacement.

[Command checks](../../Assets/LivingSettlement/Editor/QATactics.cs) cover all eight orders, force limits, route changes around visible threats, delayed departures, loyalty, overrides, lost officers and escorts, withdrawals and replay. The opponent uses the same planning, paths, sight and command limits. It can recall reserve officers, make a fresh approach around the keep when neither side is advancing and return after withdrawal.
