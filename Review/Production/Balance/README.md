# Crownmere measurements · Tasks 9.2–9.4

**A shed pays for shorter delivery routes.** The western site at (14, 81) doubled early throughput. Four of eight sites gave no delivery benefit over ten minutes. The owner still decides tuning under 9.6 and 9.7. These runs change no prices, worker speeds, XP awards, starting locations or map data.

## Lumber and storage

The [Unity experiment](../../../Assets/LivingSettlement/Editor/QABalance.cs) runs on Crownmere map 12 with Ada and Bram cutting timber, and Edric as Builder. Cora and Linn remain idle to exclude additional path and discovery effects. Each site has a paired control on its own bank. Prices, depletion, queues, reservations and actual movement all run through the production simulation at 10 ticks per second.

* [Throughput](Throughput.csv) starts from a save made after funding and completion, with initial loads delivered. One copy retains storage. The other removes it with no refund. Both start the workers again from the same positions and skills. Steps per trip are the change in cumulative loaded tile steps divided by delivered trips. Stock and trips count only deposits. Rates below cover the first three minutes.
* [Investment](Investment.csv) starts at founding, with and without a blueprint. Net stock includes the actual 24 wood paid. Break-even is the first nonnegative lead after opening. The next column starts the last interval without a deficit through the ten-minute cut. It can begin later because deposits arrive in batches.

| Bank, site | Wood/min camp → shed | Loaded tiles/trip camp → shed | First break-even (s) | Stayed level or ahead from (s) | Net wood at 600 s |
| --- | ---: | ---: | ---: | ---: | ---: |
| West (14, 81) | 72 → 144 | 9.74 → 2.54 | 57.9 | 62.9 | +630 |
| West (17, 83) | 72 → 88 | 9.74 → 6.94 | 98.2 | 125.5 | +144 |
| West (22, 85) | 72 → 72 | 9.74 → 9.74 | — | — | −24 |
| West (28, 81) | 72 → 72 | 9.74 → 9.74 | — | — | −24 |
| East (146, 79) | 56 → 90.67 | 13.67 → 6.56 | 91.4 | 101.3 | +328 |
| East (143, 77) | 56 → 82.67 | 13.67 → 7.61 | 93.8 | 104.5 | +248 |
| East (138, 75) | 56 → 56 | 13.67 → 13.67 | — | — | −24 |
| East (132, 79) | 56 → 56 | 13.67 → 13.67 | — | — | −24 |

At (14, 81), depletion stretched the ten-minute mean to 4.16 loaded tiles per trip with 15 trees exhausted. The control reached 10.93 with nine exhausted. Total waiting in the unloading state peaked at 0.3 worker-seconds in the founding runs. This two-person crew cannot establish congestion at larger population sizes. The two banks differ even in the controls. Investigate accessible timber and approach distances on both banks before adjusting the price.

## Scouts and worker progression

[Scout trials](Scouts.csv) use two Lumber workers and Cora gathering. Edric and Linn scout alone, together or with one explicit test override. Each pair variation changes either one Scout’s initial role training to 600 units (skill 75) or both Scouts’ Intelligence to 84. XP is the gain over the trial. First choice measures the first encounter requiring a response. New terrain starts appearing at tick one. Test choices are resolved immediately.

| Bank, Scout | First choice (s) | New cells in 180 s | Recorded sites | Edric XP | Linn XP | Ada / Bram / Cora XP |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| West, Linn | 41.3 | 11,831 | 12 | 0 | 1,272 | 224 / 208 / 256 |
| West, Edric | 81.4 | 12,954 | 9 | 1,293 | 0 | 224 / 208 / 256 |
| West, both | 72.5 | 20,483 | 18 | 959 | 1,177 | 224 / 208 / 256 |
| East, Linn | 42.6 | 11,574 | 9 | 0 | 1,177 | 176 / 160 / 208 |
| East, Edric | 83.6 | 11,086 | 7 | 1,088 | 0 | 176 / 160 / 208 |
| East, both | 55.9 | 19,385 | 17 | 1,038 | 982 | 176 / 160 / 208 |

No concurrent pair targeted the same cell. More Scouts expanded coverage but did not guarantee an earlier first decision. A trained Edric in the pair reached a first choice at 9.0 seconds on both banks, with fewer total cells than each baseline pair. XP for unmodified solo Scouts ran roughly five to seven times worker XP. Test a broader set of starts and real player choices before treating this gap as a balance target.

## Reproduction and limits

Run `Ascension.Settlers.QualityChecks.Balance("Builds/Production/BalanceUnity")` in the Unity 6000.6.9f1 Editor or `.\Tools\SettlementChecks\Check.ps1 -Balance` in PowerShell. Both returned 32 throughput, 16 investment and 24 exploration observations, with stock and individual ledgers reconciled at each checkpoint. Both shed CSVs were byte-identical across runtimes. [The .NET comparison](DotNet/Scouts.csv) recorded 1,788 ticks of concurrent exploration for the west pair at 180 seconds versus 1,789 in Unity. All other values matched, including XP and discovered cells. Cross-runtime tick identity remains unproven. Each case uses one deterministic start, so these are scenarios rather than estimates of player win rates.
