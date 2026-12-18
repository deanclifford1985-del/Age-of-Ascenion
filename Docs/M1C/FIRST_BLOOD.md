# First Blood · Combat and command

[Task Progress](../../Task%20Progress.md#phase-19) · [Individual orders](INTELLIGENCE.md) · [Production](INDUSTRY.md) · [Permanent service](../M1B/SERVICE.md)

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
