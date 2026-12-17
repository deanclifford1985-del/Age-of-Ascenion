# Settlement regression before the opening trials

Crownmere · Unity 6000.6.9f1 · Windows x64 · 17 December 2026

## Results

| Test | West | East |
|---|---|---|
| Full gameplay | [161 at 1920 × 1080](West1080.txt) and [161 at 3440 × 1440](Ultrawide.txt) | [161 at 1280 × 720](East720.txt) |
| Commitment and context | [33 at 720p](LockWest.txt) | [35 at 1080p](LockEast.txt) |
| Recruitment through Keep | [43 at 1080p](KeepWest.txt) | [43 at 720p](KeepEast.txt) |
| Watchtower | [13 at 720p](TowerWest.txt) | [13 at 1080p](TowerEast.txt) |
| Scout Reports | [35 at 1080p](ReportWest.txt) | [35 at 720p](ReportEast.txt) |
| Inheritance and military careers | [40 each at 720p and 1080p](../Service/README.md) | [40 at 1080p](../Service/East1080.txt) |

All listed player checks passed. The [32 Unity EditMode groups](UnityTests.txt) and the [751 simulation assertions and endurance run](../Service/AllChecks.txt) also passed. Player interaction coverage includes [135 checks at 720p](Controls720.txt) and [135 at 1080p](Controls1080.txt). The full gameplay run includes physical depletion, [construction on cleared land](ClearedCottage.png), housing and refugee decisions, delivered resources, saves and [both military courses](Drills.png).

## Display regression

At 1280 × 720, the final help line in Menu was [shortened at 85% and 90%](BeforeMenuFix.csv). A shorter instruction retained both mouse gestures without shrinking the font. The [repeat measurement](Readability.csv) tested 1280 × 720, 1920 × 1080, 2560 × 1440 and 3440 × 1440 at 85%, 90%, 100% and 110%. All 208 views passed. The 9,756 measured labels had zero truncations, overflows or intersections. Minimum size was 14 pixels.

[Compact HUD](Compact.png) · [Ultrawide HUD](Ultrawide.png) · [Enrollment lock](TrainingLock.png) · [Keep discount](Keep.png) · [Watchtower](Watchtower.png) · [Crypt report](Report.png)

## Scope

Instrumented players exercise real HUD actions and simulation updates in isolated slots. Some focused scenarios start near an encounter, provide controlled stock, or represent workers whose commitments have already expired. These runs establish interaction and recovery behavior. The [commitment tests](../Commitments/README.md) and timed opening scenarios enforce real timers. First-time player reviews and an independent second-machine test remain open.
