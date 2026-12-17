# Crownmere · Windows performance

**What to try** · For the five-person settlement, launch the standard player. Try **Direct3D 11.cmd** if the default backend stutters. For large formations, the Direct3D 11 showcase ran more consistently on this laptop. The extracted local handoff has a **Unit Showcase Direct3D 11.cmd** shortcut. The ZIP includes the standard showcase launcher. From a PowerShell window in the extracted game directory, the alternate gallery command is `& '.\Age of Ascension.exe' -force-d3d11 -showcase`.

[Player source 8834698](https://github.com/deanclifford1985-del/Age-of-Ascenion/commit/8834698f7414332d61b7772c389bf499661ee032) · [Gameplay](../Acceptance/README.md) · [Recognition](../Readability/README.md) · [Verify recorded data](../../../Tools/SettlementChecks/verify_profiles.py)

The separate [ten-minute test](Sustained/README.md) used a 60 fps target and repeated 30 reset and reload cycles. Every snapshot matched. The results include memory, the first-minute delay and the additional cost of checking each reload.

## Five workers at normal speed

Four 1× Windows runs each began with an idle crew and one camp. The script assigned two Lumber workers, a Gatherer, a Builder and a Scout, placed a shed at (14, 81) and answered a discovery. Each run completed **55.2 simulation seconds**, delivered 72 wood, retained 48 after construction, collected 40 food, completed one shed and uncovered 4,546 new tiles. The counts are deliberately separate from the [100-second 4× smoke test](../Acceptance/Windows/Release12.txt).

These are elapsed frame intervals in milliseconds. Each range gives the lowest and highest result among three Direct3D 12 runs. The last column is one Direct3D 11 run. A p95 of 8 ms means 95% of intervals took 8 ms or less.

| Camera · orthographic size | D3D12 samples | D3D12 median | D3D12 p95 | D3D12 p99 | D3D11 p95 |
| --- | ---: | ---: | ---: | ---: | ---: |
| [Normal · 9](Field1/Normal.png) | 6,257 | 6.60–6.79 | 7.98–8.33 | 9.00–10.10 | 5.75 |
| [Near · 1.8](Field1/Near.png) | 4,986 | 6.23–6.88 | 7.84–8.16 | 8.62–9.45 | 5.14 |
| [Maximum · 103](Field1/Maximum.png) | 3,007 | 6.72–7.37 | 8.34–9.07 | 9.02–9.76 | 6.17 |
| [Delivery and opening · 9](Field1/Delivery.png) | 8,426 | 6.57–6.89 | 7.77–8.35 | 8.44–9.38 | 5.79 |

One of 22,676 Direct3D 12 intervals exceeded 16.67 ms, reaching 18.59 ms in the normal view. All 10,960 Direct3D 11 intervals were below 16.67 ms. Direct3D 12 working set snapshots ranged from 590 to 604 MiB, with Unity reporting 300–304 MiB allocated and 538 MiB reserved. Direct3D 11 recorded 340–349 MiB resident and 297 MiB allocated with the same reserve.

### First completed building

The initial trial exposed an isolated delay that p95 missed. At **42.0 simulation seconds** the Lumber Shed became a working store. The [load-time change](https://github.com/deanclifford1985-del/Age-of-Ascenion/commit/8834698f7414332d61b7772c389bf499661ee032) prepares the workforce, camp and timber storage rigs and materials when the scene opens. It moves asset preparation earlier. These tests do not measure total application startup cost.

| Run | Before, first interval at 42.0 s | After, first completed-store interval |
| --- | ---: | ---: |
| Direct3D 12 A | [34.93 ms](Settlement/Frames.csv) | [12.34 ms](Field1/Opening.csv) |
| Direct3D 12 B | [20.97 ms](Baseline/D12-B/Frames.csv) | [12.90 ms](Field2/Opening.csv) |
| Direct3D 12 C | [24.69 ms](Baseline/D12-C/Frames.csv) | [13.31 ms](Field3/Opening.csv) |
| Direct3D 11 | [18.36 ms](Baseline/D11/Frames.csv) | [9.93 ms](Field11/Opening.csv) |

[The earlier build](https://github.com/deanclifford1985-del/Age-of-Ascenion/commit/63a4a9807df00d18b90000cbe9a4cd24ca8a4710) recorded simulation time on every frame. This build also records the first observed completion. In all eight logs, the first frame at 42.0 seconds was the longest within that tick. The four earlier trials ended at 55.1 seconds with 4,462 new tiles, one 0.1-second tick earlier. Inventory and building totals matched. Use equal tick counts for exploration comparisons.

### Controls

The real input handling received 12 events per run through virtual Unity keyboard and mouse devices. Pause, labels, follow, home, soil on and off, panels, both zoom directions, rotation, placement cancel and resume all changed state on the next frame. Across the 36 Direct3D 12 events, the median queue-to-state time was 0.848 ms and the range was 0.484–29.135 ms. The one-frame delay can include startup or role assignment work. The hidden process temporarily allowed unfocused input. Assignments, placement and decisions came from the simulation interface. Separate [Game view checks](../Acceptance/Interface/Playtest.txt) cover mouse selection and controls.

[Field 1 inputs](Field1/Input.csv) · [Field 2](Field2/Input.csv) · [Field 3](Field3/Input.csv) · [Direct3D 11](Field11/Input.csv)

## Mixed formations

The packaged player rendered 50, 100, 250 and 500 walking actors on the same stage. Both factions alternate. The larger two formations contain all 144 role and rank combinations. Each count had 60 warm-up frames followed by 180 measured frames. The six extracted runs used Direct3D 11, 12, 11, 12, 12 and 11 in that order. Each table entry spans three runs per backend. **This measures presentation only.** There is no 500-unit pathfinding, combat or battlefield simulation in this test.

| Actors | Variants | LOD | Meshes | Triangles | Materials | D3D12 p95 ms | D3D11 p95 ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| [50](DefaultA/Formation-50.png) | 50 | 1 | 299 | 749,230 | 27 | 5.96–7.66 | 2.96–9.54 |
| [100](DefaultA/Formation-100.png) | 100 | 1 | 573 | 1,434,168 | 28 | 7.72–9.37 | 3.41–9.26 |
| [250](DefaultA/Formation-250.png) | 144 | 1 | 1,458 | 3,634,688 | 28 | 11.65–19.37 | 7.07–12.42 |
| [500](DefaultA/Formation-500.png) | 144 | 2 | 2,353 | 1,459,204 | 28 | 20.05–30.33 | 6.79–13.78 |

| Actors | D3D12 median ms | D3D11 median ms | D3D12 resident MiB | D3D11 resident MiB | Frames over 1/60 s in 540, D3D12 / D3D11 |
| --- | ---: | ---: | ---: | ---: | ---: |
| 50 | 3.21–4.94 | 2.04–7.05 | 619 | 344–349 | 0 / 0 |
| 100 | 4.96–7.40 | 2.98–6.13 | 644–648 | 384–390 | 0 / 0 |
| 250 | 10.10–14.34 | 5.93–7.18 | 676–680 | 408–414 | 55 / 1 |
| 500 | 15.88–20.67 | 6.06–9.61 | 723–725 | 438–444 | 350 / 2 |

![500 actors in the Direct3D 11 player at the distant mesh level](AlternateA/Formation-500.png)

### Where the time goes

The larger crowd switches to the lightest bodies, simplified equipment and two-bone weights. It still has more active mesh renderers than the 250 group. On the packaged Direct3D 12 runs, 500 actors needed a median 12.38–16.37 ms for animation and the fenced render together. Direct3D 11 recorded 4.82–7.59 ms. The interval also includes the rest of Unity’s player loop. The sample cannot identify a single driver, shader or CPU cause.

The gallery advances visible poses on the same clock at up to 30 Hz at middle distance and 15 Hz at far distance. Slower frames update more poses per sample. At 500 actors, Direct3D 12 averaged 127–168 pose updates per frame and Direct3D 11 averaged 46–73. The [gallery test](../Gallery/Gallery.txt) started with 144 actors, sampled 31 after 7 ms, hid all off camera, restored 144 on return and checked all 432 focused mesh settings. Reported triangles include active skinned bodies and gear. They exclude the contact planes, background and projection renderers. Counts require active roots and projected centers in frame. They do not prove every pixel of every figure is unobstructed.

The first 50-actor assembly took 559–1,005 ms across the six runs, including initial loading. Setup and capture time are outside the frame statistics. At 500 actors the Unity allocator held 416–431 MiB on Direct3D 12 or 399–411 MiB on Direct3D 11, with 542 MiB reserved. The Windows working set includes resident process pages. It can differ substantially from Unity’s memory counters and excludes dedicated VRAM as a separate measurement.

The **earlier tests varied**. Direct3D 12 at 500 actors recorded 14.77–17.11 ms p95 before preloading, 19.41–26.70 ms on the new build before packaging and 20.05–30.33 ms after extraction. The ZIP verification matched every runtime file. The gallery did not change between the two source revisions. Load, clocks and thermals were uncontrolled. The evidence supports offering the Direct3D 11 option on this laptop. Leave the project default unchanged pending a foreground pass on other hardware.

## Reproduce the tests

[Hardware](Field1/Hardware.txt) · Windows 11 · i7-11800H · 32,429 MiB RAM · RTX 3070 Laptop GPU, 8,018 MiB graphics · Unity 6000.6.9f1 · URP

Run one command at a time in a writable Windows player directory. Each process creates a timestamped `Settlement-*` or `Workshop-*` output directory and exits. Use a fresh process per repeat.

```powershell
& '.\Age of Ascension.exe' -profileSettlement -screen-fullscreen 0 -screen-width 1920 -screen-height 1080
& '.\Age of Ascension.exe' -profileWorkshop -screen-fullscreen 0 -screen-width 1920 -screen-height 1080
& '.\Age of Ascension.exe' -force-d3d11 -profileSettlement -screen-fullscreen 0 -screen-width 1920 -screen-height 1080
& '.\Age of Ascension.exe' -force-d3d11 -profileWorkshop -screen-fullscreen 0 -screen-width 1920 -screen-height 1080
```

- The recorded tests used hidden windows, no VSync or frame cap, 1920 × 1080 single-sample render textures with 24-bit depth, a URP camera request and a synchronous one-pixel readback on every measured render. The readback waits for GPU completion. This method omits display presentation and adds synchronization overhead. The reported intervals cannot predict display FPS or input-to-photon latency.
- [Field trial](../../../Assets/LivingSettlement/Presentation/FieldTrial.cs) draws the current world at frame end after skinning. The audience sees an unlabelled frame. Four views run for roughly 15, 12, 8 and 20 in-game seconds. The first 0.75 seconds and a still capture per view are excluded. The interval spans successive submissions, including work between draws.
- [Formation trial](../../../Assets/LivingSettlement/Workshop/RenderTrial.cs) times pose updates and draw separately. The complete interval includes the player loop between samples. The first recorded interval follows a warm-up boundary. Both trials store individual frames, nearest-rank percentiles and end-of-stage snapshots of Unity memory and Windows process working set.
- The [Direct3D 12 smoke test](../Acceptance/Windows/Release12.txt) logged an info queue query failure, 0x80004002. Both backends rendered and restored state. That accelerated check measures a different loop. Use the tables above for real-time comparison.
- From the project root, run `python -B Tools/SettlementChecks/verify_profiles.py` to recompute checks on all **20 trials and 75,433 recorded frames**. Pass another folder to examine additional trials. It checks order, sample counts, percentiles, input changes, visibility, variant count and the marked shed frame against the raw data.

## Raw evidence

Each folder contains the timing summary, frame rows and hardware record. The field folders include control and outcome logs. The first run of each group includes images.

| Player and test | Runs |
| --- | --- |
| 8834698 · Settlement | [D12 A](Field1) · [D12 B](Field2) · [D12 C](Field3) · [D11](Field11) |
| 8834698 · ZIP gallery, D12 | [A](DefaultA) · [B](DefaultB) · [C](DefaultC) |
| 8834698 · ZIP gallery, D11 | [A](AlternateA) · [B](AlternateB) · [C](AlternateC) |
| 8834698 · Before packing, D12 | [A](GalleryA) · [B](GalleryB) · [C](GalleryC) |
| 63a4a98 · Settlement | [D12 A](Settlement) · [D12 B](Baseline/D12-B) · [D12 C](Baseline/D12-C) · [D11](Baseline/D11) |
| 63a4a98 · Gallery, D12 | [A](RunA) · [B](RunB) · [C](RunC) |

[Task 8.10](../../../Task%20Progress.md#task-8-10) stays open for physical input and human readability in a foreground session. [Task 8.9](../../../Task%20Progress.md#task-8-9) needs a second machine. [Task 9.1](../../../Task%20Progress.md#task-9-1) needs an independent player.
