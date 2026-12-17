# Lumber delivery and placement

Crownmere 12 · Two Lumberjacks · 24 wood per shed · Prices and times are playtest settings.

**Trial decision for 9.6** — Keep the 24-wood cost, job timing and reachable-store selection for this build. A shed next to productive trees paid for itself on both banks. A shed on the wrong side of camp never saved a trip. The eastern shortfall calls for a separate access and placement test before changing a common price.

## Paired delivery throughput

Both copies start when the same Builder finishes the shed. One copy removes it without a refund. Both workers keep their progress, cargo, routes and commitments. Results cover 600 more seconds from that checkpoint. Distances count actual steps while loaded.

| Bank and site | Wood/min, camp → shed | Loaded steps/trip, camp → shed |
|---|---:|---:|
| West (14, 81) | 59.20 → 92.80 | 12.50 → 5.97 |
| East (146, 79) | 49.60 → 75.20 | 16.15 → 8.48 |
| West (28, 81) | 60.00 → 60.00 | 12.47 → 12.47 |
| East (132, 79) | 50.40 → 50.40 | 16.10 → 16.10 |

[All 32 throughput samples](Throughput.csv) cover eight sites, camp versus shed and both 180 and 600 seconds.

## Investment from founding

A separate pair starts before any work. One settlement places a blueprint and pays for construction. The other keeps camp storage. At 10:00, the productive shed left **288 more wood west** and **216 more east** after cost. The first break-even points were 65.4 and 83.3 seconds. The stock advantage persisted from 73.6 and 105.3 seconds, respectively. The poor pair ended 24 wood behind on each bank.

[Investment and queue measurements](Investment.csv) include payment, use, break-even and the lowest stock difference. [Scout comparisons](Scouts.csv) are separate crew and skill controls. [Source](../../../../../Assets/LivingSettlement/Editor/QABalance.cs) shows both designs. The wagon opening experiments use the productive pair.
