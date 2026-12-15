# M1A exploration · Crownmere, Island #12

Reviewed 15 December 2026 in Unity 6000.6.9f1, Windows Editor Play mode, 1920 × 1080.

## Build reviewed

The local project was on `main` at `d77f0fb` (Initial check-in) plus uncommitted work. No commit fully reproduces this session. The saved scene `Assets/Scenes/M1A Exploration.unity` (Git blob `64903aa`), AscensionWorld source and Review fixtures were untracked. The working tree also contained recovery files and deletions of HubForceResolve and associated metadata.

The milestone branch at `40c6fa0` has identical AOAMap12 data (`7edf73f`) but a different Survey.cs (local `3fc10e4`, branch `66b6875`) and lacks the saved scene. These results apply to the local build. Reconcile the scene, source, Unity metadata and fixtures before using the branch for visual comparisons.

## Playtest

The local `Review/M1A/Tests/Crownmere.cs` route checks passed **12 of 12** in Play mode. The fixture ran in memory with its report write omitted. Both starts reached the opposite bank via the center and the two bypasses, each with normal fog and QA reveal. The center route crossed 17 dry island cells and 22 deck cells. Each bypass used seven deck cells and avoided the center. The Unity Console showed zero warnings and errors. Manual input, other maps, performance and a standalone player build were outside this review.

## West bank at gameplay zoom

![West bank scout under normal fog](images/crownmere-gameplay.png)

At the default orthographic size of 10, the blue scout and selection ring stand out against the clearing. Fog limits the view to nearby trees and berries. The minimap shows the small explored area. Repeated conical trees, nearly uniform grass and the stepped fog edge still look provisional.

## Full map with QA reveal

![Entire Crownmere map with four bridge crossings](images/crownmere-overview.png)

At size 103, centered on (80, 80), the lake, two island bridges and north and south bypasses are easy to trace. The island reads as an empty disk with a generic diamond. The straight pale bridge strips, rectangular rock fields and repeated site symbols look like placeholders. A distinctive island landmark and bridge approaches would make the central route easier to recognize while preserving the tested paths.

