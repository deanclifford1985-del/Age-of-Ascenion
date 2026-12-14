# Age of Ascension • Milestone 1A

A standalone single-scout exploration prototype for Unity 6 with URP and the Input System. Twelve precomputed maps are included. A local checkout needs no Python installation to run in Unity.

## Play

After Unity imports the assets, check for compilation errors. Save any open scene changes. Use **Ascension → Open exploration sandbox**. This opens a fresh unsaved scene. Press Play to spawn the survey camera, terrain, and interface. Save under a new name if desired. Leave the original SampleScene alone.

Right-click revealed open land near the edge of visibility to explore. A discovered site interrupts the route. Choose an action or right-click a different destination. Use WASD to pan, Q/E to turn, the wheel to zoom, Space to recenter and F to show soil fertility. Click the minimap to move the camera. Use Next map or Swap & reset for a new expedition. QA reveal is a developer aid for inspection. Reset before testing an honest exploration run.

## Local acceptance checks

- Compare map 1 and map 4 from both starts. Confirm that panning never reveals unseen sites. Check the minimap and controls at multiple zooms.
- Welcome refugees once, revisit, and confirm there is no duplicate reward. Try a chest for gold, then on a fresh run take the key and claim a crypt relic. Check whether the selected effect changes the survey.
- Open Island #12, Crownmere, and verify the center and both mainland bypasses are accessible from each start. Test a map reset during movement.
- Record Game view screenshots, warnings, shader errors, and frame time before and after map changes. Report what's still unverified. Use an actual Play mode capture for design review.

## Scope

The scout and several encounters use schematic markers. Rewards are counters. Fishery yield is informational. A key stands in for a guardian challenge. Fog uses distance. The island has fixed crossings. This prototype does not implement a full economy, a movable settlement, drawbridges, combat, networked play or ranked balance. The map set is a symmetric baseline for testing route costs. The visible terrain is an early study.

## Map tooling

Run `python Tools/AscensionWorld/verify.py` from the project root for a read-only check of the shipped data. This only needs standard Python 3. It tests terrain and site pairs, weighted route costs from opposite starts, fish placement, and Crownmere's central plot.

Optional offline regeneration uses Python 3 with numpy and scipy. In a disposable copy run `python Tools/AscensionWorld/worlds.py 120`. This rewrites the twelve examples and produces Tools/AscensionWorld/Audit.csv. The number selects how many accepted worlds to audit. Use ordinary Python with assertions enabled. The first twelve accepted slots are bundled. Rejected seeds are replaced deterministically. The distances use four neighbors and the movement cost of entering a tile. These checks do not establish balance under actual play.
