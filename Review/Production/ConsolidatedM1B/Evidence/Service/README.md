# Permanent service and Career Inheritance

Crownmere · seed 12 · Unity 6000.6.9f1 · 17 December 2026

The same resident can take several military courses. Only the first successful graduation converts civilian practice. See the [player guide and eight-trade table](../../../../../Docs/M1B/SERVICE.md) and [implementation](../../../../../Assets/LivingSettlement/Progression/Inheritance.cs).

## What changed during one enlistment

| West bank | Chopping | Strength | Agility | Constitution | Total |
|---|---:|---:|---:|---:|---:|
| [Before delivering the last load](PaidPreview.png) | 30 | +3 | +2 | +1 | +6 |
| [After depositing eight wood](RevisedPreview.png) | 31 | +4 | +2 | +1 | +7 |
| [First graduation](Graduation.png) | 31 | 55 | 62 | 69 | +7 |

Ada carried wood into the confirmation. One other Lumberjack would remain. Her last minute of deposits supplied the 32 wood/min estimate. When her final load changed the award, the game requested a second confirmation. It held the original 40 wood once. At graduation the record showed 416 character XP and zero military XP. She stayed in [permanent service](PermanentService.png) through a second course as an Archer and another reload.

## Windows player checks

These are original captures and test records from a Windows player instrumented for review. The checks use the settlement HUD, real delivery, travel and course ticks, isolated save slots and a fixed test camera. Controls include pointer cancellation, Esc, keyboard focus and Enter, a changed quote, a saved drill, receipt review and reclassification. The ordinary player ships separately.

| Resolution | Bank | Checks passed |
|---|---|---:|
| 1280 × 720 | [West](West720.txt) | 40 |
| 1920 × 1080 | [West](West1080.txt) | 40 |
| 1920 × 1080 | [East](East1080.txt) · [Preview](East1080.png) | 40 |

## Regression records

- [43 inheritance checks](Inheritance.txt) cover mastery, mixed food methods, ties, headroom, total caps, hired soldiers, interrupted courses, identity, history and repeated events. Chopping 100 and Mining 50 produce +18 Strength, +6 Agility, +6 Constitution and +2 Dexterity.
- [22 course checks](Courses.txt) exercise two yards, independent unlocks, simultaneous trainees, cancellation, building loss, preserved cargo, 399 versus 400 drill ticks and both paid qualifications.
- [53 recruitment checks](PaidIntake.txt) include a separate fork for each course from the same purchased, rehoused resident on each bank. The admissions fixture has controlled funding. Both routes produce an unchanged admission ID, one 40-wood tuition and an award of zero for a resident with no civilian work. The independent five-founder gold checks use no free stock or hiring.
- [Save tests](ServiceSaves.txt) and [fixtures](../Migration/README.md) cover migration, interruption and resumption. No personal saves are part of the fixtures.
- [32 Unity EditMode tests](UnityTests.txt) and [739 simulation assertions](Simulation.txt) passed. The additional paid intake branches brought the [simulation total to 751](AllChecks.txt), followed by a 1,200-second stress run with 15 reloads and 200 inventory audits. Group totals overlap the full run. Early component tests use prepared states. Opening trials use the full civilian timers.

The first current-format migration check exposed a simulated pre-practice file inside a V6 envelope. The test now supplies legacy state directly and checks separately that the loader rejects an incomplete V6 ledger. The loader retains the stricter check.
