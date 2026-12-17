# Crownmere interface checks

Use Unity 6000.6.9f1 with Windows x64 support. The input and screenshot probes here belong only in **disposable copies** of the Unity project. Keep the owner's editor and campaign slots separate. The ordinary Windows build includes neither these probes nor the test window resizer.

## Permanent service and commitments

- Run `-checkCorrections -dutyProbe` with `-probeSmall` and separately with `-east`. Check right-click priorities, Shift for survey requests, exact 4× ticks, the 299.9-second boundary, mid-lock reload, sealed loads and the final-worker warning.
- Run `-checkCorrections -promotionProbe` at 720p and 1080p. Use original (unmodified) costs and normal facilities. Verify the keyboard, pointer cancellation, a changed quote after a real delivery, both drill yards, mid-course reload, the read-only receipt and permanent reclassification.
- The original first-load and simultaneously arriving report fixtures model residents with a pre-existing profession. These short fixtures are separate from the timed commitment and opening tests.

## Settlement expansion

Use a disposable project matching the [corrections player](../../Review/Production/PlaytestCorrections/README.md). Copy `HudResolution.cs`, `HudSamples.cs`, `HudExercise.cs` and `PlaytestExercise.cs` from this directory into that copy's Assets folder. Build with **Ascension → Build Windows settlement**. Put the historical V1 Comparison.json described below beside this temporary player for the comparison tests. Use a writable output folder. Do not use personal saves.

- Run `-checkCorrections` at 1080p, `-checkCorrections -east -probeSmall` at 720p and `-checkCorrections -probeWide` at 3440 × 1440. Each writes a new Corrections folder with the input checks, screenshots, tree and training records. The test uses production simulation steps, the Unity Input System and an isolated temporary slot. It sets review camera poses while recording.
- Add `-reportsOnly` to a corrections run for just the report cases. The disposable player queues real Input System events once per rendered frame, scoped to its own test devices. Its controlled setup places two Scouts one step before actual sites. It includes Ada’s 12-food example, deferred terms after a real Cottage and deliveries, prior pause, 4×, blocked input, mixed save states and a partial crypt. Only the test scene supplies a swordsman in sight and an archer behind fog. The shared clock test exercises the local pause switch, without a network session.
- Use `-hudSamples` and `-hudExercise` as below. The current matrix includes the Scout log, orders and training panels. **Views.txt** also includes any shortened labels at capture time. The long-name case is intentional.
- In a separate scratch player only, `-checkCorrections -settingsProbe` expects a partial Crownmere-trials.json with campCapacity 6, openingFood 18, welcomePerPerson 11, farmWood 73, traineeWood 28 and trainingSeconds 37. `-checkCorrections -invalidProbe` checks the warning and safe defaults with a negative duration.
- Use the original source without these four extra scripts to build the distributable player. Run `-verifySettlement` and `-profileSettlement` on a fresh extraction. Keep measured timings separate from accelerated tests.

## Original interface comparison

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
| `-hudExercise -training` | Preview, cancel, complete and verify permanent reserve duty |
| `-hudExercise -wagon -training` | Both optional openings together |

Loading returns the simulation to 1×. During slow frames a Scout can earn experience before the next pause. The test records both ticks and XP, verifies the full state immediately on replacement and compares the paused state to an independent replay. It checks title acceptance at the paused XP and command rank.

For continuous checks, also copy `HudTiming.cs` to the disposable player project and build. Use `-hudTiming` for 2560 × 1440 or `-hudTiming -hudSmall` for 1280 × 720. The first minute runs at 1× with the HUD visible and a 60 fps target. The trial records frame intervals, focus state, short labels and stock conservation. Screenshot capture and later speed and camera changes occur outside the timed interval. These hidden-window samples do not establish foreground performance on another machine.

Use the scripts in this guide for the redesigned HUD. The fixed-coordinate editor snippets in `Play.cs`, `Roster.cs`, `Founding.cs` and `Training.cs` document the earlier IMGUI interface. Their old button positions apply to the earlier revision only.

## Release checks

Run Edit Mode assembly `Ascension.SettlementTests`, then `Tools/SettlementChecks/Check.ps1 -Extended`. Build the verified project again **without** disposable scripts. The existing `-verifySettlement` and `-profileSettlement` switches work in the ordinary Windows development player. Repeat with `-force-d3d11`. Package the clean Windows payload with `package_player.py` and verify its hashes before distribution. First-time player feedback remains a separate exercise under task 9.1.
