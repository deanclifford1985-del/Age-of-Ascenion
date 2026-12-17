# Crownmere · Rebuild and sustained play

[Windows performance](../README.md) · [Player acceptance](../../Acceptance/README.md) · [Offline player worksheet](../../Readability/README.md#offline-player-worksheet) · [Diagnostic script](../../../../Tools/SettlementChecks/SoakQA.cs)

## Clean Unity archive

A separate project extracted from [6b5159b](https://github.com/deanclifford1985-del/Age-of-Ascenion/commit/6b5159bd3f19f3d252876fe6ebc7fee9bed6043a) passed all six Edit Mode cases in 1.054 seconds with no failures or skips. The extended .NET repeat passed 98 checks and 1,200 simulated seconds including 108 role changes, 15 reloads and 200 inventory audits. That simulation advances without a renderer.

Unity 6000.6.9f1 rebuilt both Windows scenes with zero build errors or warnings. Both rebuilt graphics backends passed the 100-second check at 4×. Each opened with five idle people, delivered 192 wood, retained 168 after construction, stored 80 food, built one shed, uncovered 6,739 new tiles, answered three choices and restored a snapshot. Both checks verified the rendered forest.

The distributed [8834698 player](../../Acceptance/README.md) and the rebuild matched on 183 of 188 runtime file hashes. Build metadata, global game manager data, built-in resources, the Burst library and the managed game assembly differed. All 772 managed game method entries matched on name, signature and intermediate language body hash in order. These checks establish repeated gameplay results and method agreement. The two builds have distinct binary hashes.

## Sustained graphics test

I added the [test driver](../../../../Tools/SettlementChecks/SoakQA.cs) only to the disposable project after completing the clean rebuild. Its instrumented player ran the live settlement on the [same laptop](Hardware.txt) with Direct3D 12, VSync off and a **60 fps target**. The hidden 1080p window used the existing URP camera and one-pixel readback after the frame. Timing includes work between draws and the frame limiter. The [uncapped player trials](../README.md) measure throughput separately. Neither test measures display presentation.

The driver assigned Ada and Bram to Lumber, Cora to Gatherer, Edric to Builder and Linn to Scout. It placed the west shed at (14, 81) and answered exploration choices immediately. It repeated the camp, close Lumber worker, full map, close Scout and camp sequence twice. Each row in [Observations.csv](Observations.csv) covers a minute of play or a batch of reset and reload cycles. Memory and engine object counts are snapshots taken at the end of the interval. The driver does no forced garbage collection. The first measured frame includes initial rendering. Still captures and writing the previous row occur between intervals.

### Results

[The player passed](Outcome.txt) after **6,000 live ticks**, 35,923 live frames and 1,800 further frames across 30 reset and reload cycles. It delivered 1,390 wood, spent 24 on one shed, held 1,366 wood and 144 food, answered six choices and opened 22,679 cells. Every reload reproduced the serialized snapshot exactly, including inventory, XP, in-flight shipments, queues and fog. The final render left it unchanged.

| Measurement | Ten minutes at 1× | 30 reset and reload cycles |
| --- | ---: | ---: |
| Frame p95 across intervals | 18.31–18.93 ms | 18.43–18.92 ms |
| Intervals over 33.33 ms | 5 / 35,923 | 30 / 1,800 |
| Longest interval | 308.81 ms in minute one | 117.98 ms |
| Unity allocated | 304–312 MiB | 311 MiB |
| Unity reserved | 538 MiB | 544 MiB |
| Windows working set | 598–611 MiB | 624–626 MiB |
| Meshes | 109 in minute one, 191 for the last three | 191 throughout |

**Two timing issues remain.** The largest live interval came in the first minute, which included first use of the camera and building. The summary does not identify its exact cause. Minutes two through ten peaked at 36.05 ms. Each batch of reloads also included long frames. The reset timings include reading the file, recreating the view and serializing the result for verification. Measure those operations separately before attributing the delay to any one of them.

The run introduced new equipment ranks and camera distances. [Equipment](../../../../Assets/LivingSettlement/Workshop/Outfit.cs) and [vegetation](../../../../Assets/LivingSettlement/Workshop/Woodland.cs) cache meshes by type, costume or detail. The test counts loaded meshes in aggregate. It cannot attribute each addition. Every checkpoint had 81 materials, 112 two-dimensional textures and 10 skinned renderers. No increasing count appeared during repeated restores.

The player logged the existing Direct3D 12 info-queue diagnostic. No exception, rendering stop, assertion or `JobTempAlloc` warning appeared. The fresh Edit Mode run and clean rebuild also lacked the allocation warning. The earlier long Editor shutdown warning still has no confirmed cause. These observations apply to one laptop. Human interaction in the foreground and a second hardware check remain open under 8.10 and 8.9.

## Repeat in a test project

1. Use a separate extracted project or a clean test checkout. Copy `Tools/SettlementChecks/SoakQA.cs` into `Assets/LivingSettlement/Presentation` in that copy only. The driver compiles into acceptance players and requires the explicit flag below. Ordinary game builds exclude the file.
2. In Unity 6000.6.9f1, choose **Ascension → Build Windows settlement**. The diagnostic build succeeds with both scenes and the existing acceptance define.
3. Open PowerShell in the generated player directory and run the following command.

```powershell
& '.\Age of Ascension.exe' -force-d3d12 -durationTrial -diag-job-temp-memory-leak-validation -screen-fullscreen 0 -screen-width 1920 -screen-height 1080 -logFile .\Duration.log
```

The test creates a unique `Sustained-*` directory beside the player. It uses a disposable save inside that directory. Leave the game running without input until it exits. The original run launched with the Windows process window hidden. A visible run will have different timing. Check for `TRIAL PASS`, the outcome file, 10 live windows and 7 reset checkpoints. The script reports a failed run on an exception, failed assertion, inconsistent inventory or snapshot mismatch.
