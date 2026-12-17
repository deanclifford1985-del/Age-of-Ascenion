# Crownmere interface checks

Use Unity 6000.6.9f1 with Windows x64 support. The input and screenshot probes here belong only in **disposable copies** of the Unity project. Keep the owner's editor and campaign slots separate. The ordinary Windows build includes neither these probes nor the test window resizer.

## Reproduce the comparison

1. Prepare a clean copy of the project at [25664e8](https://github.com/deanclifford1985-del/Age-of-Ascenion/commit/25664e83099ca2735ba76a6bbf2ebf6a56bec1b3) and a separate copy at the player revision in [the review](../../Review/Production/CrownmereUI/README.md). Obtain actual LFS binaries. Check the pinned editor in both. The project package includes a clean default search index.
2. Copy `HudResolution.cs` and `HudBefore.cs` into the **earlier** copy's Assets directory. Use **Ascension → Build Windows settlement**. Launch the resulting player with `-beforeHud -popupwindow -screen-fullscreen 0 -screen-width 1920 -screen-height 1080`. The player creates an `OldHud-*` directory, including its own `Comparison.json` save, PNGs, panel bounds and camera state.
3. In the **new** copy add `HudResolution.cs`, `HudSamples.cs` and `HudExercise.cs` to Assets. Build with the same menu. Copy only the earlier `Comparison.json` beside the new executable. Use the same window options with `-hudSamples` in place of `-beforeHud`. The trial reads the earlier save, writes a private round trip, verifies the simulation and records a `NewHud-*` directory.
4. Run `python Tools/SettlementChecks/measure_hud.py <OldHud-folder> <NewHud-folder>` from the repository. The script checks actual PNG dimensions, camera and economy parity, panel bounds, the area of their union, all four scales and nine views per resolution. Its CSV reports the area at default scale. A verification error returns a nonzero status.
5. Inspect screenshots at native resolution. Look for markers overlapping text, missing portraits, unreadable contrast, ambiguous balances and blocked choices. The geometry checks alone cannot judge these.

The resolution probe requests windowed mode. For sizes larger than the monitor it checks the process ID before resizing only its own client area. It leaves the desktop resolution alone. Capture requires a working graphics device. Run a single player at a time.

## Exercise real controls

Use the new disposable executable with the same window flags and `-hudExercise`. The trial sends button presses and releases through virtual Unity Input System devices. It uses the normal simulation while advancing some waits by fixed ticks. The 12-person roster and late hero offer use explicit fixtures. No player campaign file is read. The test instance uses a separate preference prefix and saves to its timestamped `Interactions-*` directory. Each run should exit with code 0, log `TRIAL PASS` and produce `Results.txt`. Run the second command after a successful full interaction run, before starting another scenario.

| Additional arguments | Check |
| --- | --- |
| `-hudExercise` | Standard opening and full interaction sequence |
| `-hudExercise -hudResume` | 110% and original portraits survive relaunch. Clear only the two test keys |
| `-hudExercise -hudSmall` | Standard opening at 720p, including 85% and 110% |
| `-hudExercise -hudWide` | Standard opening at 3440 × 1440 |
| `-hudExercise -hudWide -delayedLoad` | Repeat with a 12 fps target while restoring a hero offer. Compare the exact save at replacement, then independently replay the elapsed ticks before testing acceptance |
| `-hudExercise -firstPlay -reviewTrial` | West practice bank and automated local F8 report |
| `-hudExercise -firstPlay -east -reviewTrial` | East practice bank with a mirrored building site |
| `-hudExercise -wagon` | Unpack the wagon before assigning professions |
| `-hudExercise -training` | Start, cancel, complete and return from training |
| `-hudExercise -wagon -training` | Both optional openings together |

Loading returns the simulation to 1×. During slow frames a Scout can earn experience before the next pause. The test records both ticks and XP, verifies the full state immediately on replacement and compares the paused state to an independent replay. It checks title acceptance at the paused XP and command rank.

For continuous checks, also copy `HudTiming.cs` to the disposable player project and build. Use `-hudTiming` for 2560 × 1440 or `-hudTiming -hudSmall` for 1280 × 720. The first minute runs at 1× with the HUD visible and a 60 fps target. The trial records frame intervals, focus state, short labels and stock conservation. Screenshot capture and later speed and camera changes occur outside the timed interval. These hidden-window samples do not establish foreground performance on another machine.

Use the scripts in this guide for the redesigned HUD. The fixed-coordinate editor snippets in `Play.cs`, `Roster.cs`, `Founding.cs` and `Training.cs` document the earlier IMGUI interface. Their old button positions apply to the earlier revision only.

## Release checks

Run Edit Mode assembly `Ascension.SettlementTests`, then `Tools/SettlementChecks/Check.ps1 -Extended`. Build the verified project again **without** disposable scripts. The existing `-verifySettlement` and `-profileSettlement` switches work in the ordinary Windows development player. Repeat with `-force-d3d11`. Package the clean Windows payload with `package_player.py` and verify its hashes before distribution. First-time player feedback remains a separate exercise under task 9.1.
