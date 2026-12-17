# M1A sandbox regression

17 December 2026 · Unity 6000.6.9f1 · Isolated copy

The M1A scene and its map data are unchanged. The two conditional geometry changes since the UI checkpoint apply only when the settlement controller is present. The standalone survey still uses its own tree batches, site rendering and direct controls.

| Coverage | Observed |
|---|---|
| [Catalog](Catalog.csv) | All 12 maps passed the audit. |
| [Exploration](Exploration.txt) | 62 controller checks passed. |
| [Crownmere routes](Crownmere.txt) | 12 crossings passed across both directions, all three route choices, normal fog and QA reveal. |
| [Starts](Starts.txt) | Recorded starting sight, travel costs, known sites and soil. |

The [original fixtures](../../../../M1A/Tests/README.md) ran inside a temporary Play mode wrapper in a disposable project. The wrapper compiled with four unused local helper warnings. It was removed from that copy after the run and excluded from the game. The separate data verifier also passed for all 12 slots.

This regression does not settle the owner's M1A visual review. It did not repeat the historical Game view mouse calibration, performance benchmark or standalone sandbox sign-off.
