# Age of Ascension / Milestone 1A replay notes

The review gallery is [one folder up](../index.html). The source samples remain unmodified on the Desktop. These fixtures live outside Assets so Unity will leave them out of the player and the project assemblies.

## Run in the live Editor

1. Open **Ascension → Open exploration sandbox**. The saved scene is `Assets/Scenes/M1A Exploration.unity`. Enter Play mode and wait until the first map appears.
2. Run one file at a time using the Unity MCP **script_eval** tool. Use its **file** argument with the project-relative paths below. These C# scripts use the Editor's script evaluation context. Each fixture starts a new survey or changes its current state. Replay overwrites its corresponding result file.
3. For input checks, focus the Game view first. Use the 1920 × 1080 Game view preset. The HUD fixture uses the measured Game view scaling and toolbar offset in this Editor layout. A different layout may require recalibration. Leave the Game view focused until the output updates.
4. Wait for any asynchronous fixture to finish before starting another. Exit Play mode when done. No scene save is needed.

| File under `Review/M1A/Tests/` | Coverage | Output under `Review/M1A/` |
| --- | --- | --- |
| Catalog.cs | Loads the 12 shipped samples, checks Audit12.csv, computes reachability and independent shortest path costs, records SHA-256 | Catalog.csv |
| Exploration.cs | Fog, terrain, side swaps, route safety, map changes, all discovery branches and one-time claims | Exploration.txt |
| Crownmere.cs | Prescribed center and bypass routes, both directions with and without QA reveal | Crownmere.txt |
| Starts.cs | Starting sight, rich cells, center access and island soil | Starts.txt |
| Controls.cs | Asynchronous input events on temporary keyboard and mouse devices, up to 1,401 frames | Controls.txt |
| HUD.cs | Asynchronous mouse events sent to the Game view over 165 frames | HUD.txt |
| Performance.cs | Asynchronous benchmark over 915 render callbacks including warmup and ten resets | final.txt |

The catalog fixture reads the header and first 12 entries copied from the supplied Audit.csv. All gameplay results refer to this local sample set. The route tests call the actual Survey controller in Play mode and step the simulation to accelerate checks. The timing comparison uses rendered frames. No timing claim depends on the accelerated route tests.

The initial `before.txt` was measured on the supplied implementation before the rendering pass. The final performance fixture configures the revised camera and QA controls. The code uses the upper middle sample for its median and the nearest rank for p95. Editor-wide memory and managed live memory have different scopes. Never add them together.

The `Iterations` folder contains intermediate visual checks with the previous indicator alignment and an intermediate benchmark. The numbered Game view PNGs at the review root are the comparison set. Images 00 and 01 are the original prototype. Images 02–21 are the revised scene.
