# Age of Ascension | Current M1B handoff

The owner authorized the five-founder systems slice on `m1b-systems`. The [current status](PROJECT_STATUS.md), [playtest guide](../Docs/M1B/SYSTEMS.md) and [verification record](../Review/M1B/README.md) cover the Windows and Editor runs. Keep the separate M1A sandbox available for regression testing. Task 1.8 is approved. Follow [Phase 11](../Task%20Progress.md#phase-11) and [unit production](../UNIT_ASSET_STATUS.md). Keep the retired art pack out of Unity.

## Recommended next review

1. Play the five-person opening on the west bank. Compare assigning roles through the roster and clicking a person. Check whether a player can explain blocked actions, the difference between reserved and available wood, and the reason a worker chose a store.
2. Before tuning the 24-wood cost, repeat timed runs on both banks with several shed positions. Measure construction payback, unloading queues and depletion across longer matches. The current benchmark isolates haul distance at one location.
3. Check coverage and time to discovery with different Scout pairs. Review how early Scout XP compares with economic roles. Keep revisits and duplicate choices unrewarded.
4. Under a future population brief, define food demand, recruitment and save migration before expanding the five-person workforce. Keep professional progression, appointments and hero eligibility separate. Advanced combat remains deferred.

---

The M1A checklist and the original ten-civilian proposal below are archived for context. The current settlement starts with exactly five idle settlers, one established campsite and no additional scout.

# Age of Ascension | Milestone 1A exploration

Read AGENTS.md, docs/PROJECT_STATUS.md and Tools/AscensionWorld/README.md. Begin at the first unfinished step. Update the status at each stopping point with the exact project path, branch, build commit, local differences, evidence, outstanding issues and next action.

## 1. Preserve and reproduce Crownmere

- Confirm the Unity project path, remote, working tree including untracked files, and fetched branch tip. The handoff at ddc158a describes a locally modified main at d77f0fb. Inspect current differences before integrating.
- Use a separate worktree based on origin/milestone-1-exploration for a dedicated baseline branch. Preserve the original workspace. Compare both Survey.cs versions and retain the reviewed behavior. Include M1A Exploration.unity, dependencies, AscensionWorld sources, needed assets and .meta files, and the Review fixtures. Review recovery files and unrelated deletions separately.
- Commit the baseline locally. Open a fresh checkout of that commit in the pinned Unity version. Run the saved scene in Play mode. Check the Console and repeat the full Crownmere matrix from both banks via center, north and south, each with normal fog and QA reveal. Require 12 passes, zero errors and a record of any warnings. Investigate differences from the recorded crossing counts.
- Save 1920 × 1080 Game views of the west start at orthographic size 10, the island from the bridge at gameplay zoom, and the revealed overview at size 103 centered on (80, 80). Record reproducible camera positions. Resolve baseline failures before visual edits.

## 2. Crownmere visual review

- Keep the tested paths, discovery rules and map data intact. Use the crisp silhouettes of concept 4 and moody colors of concept 5. Keep terrain quiet under units. Vary tree clusters and rock shapes, blend ground materials, refine water and shoreline edges, and give bridge approaches distinctive detail.
- Frame a clear settlement area with one recognizable island landmark. Improve site markers and soften visible fog steps while preserving hidden information.
- Repeat the same captures and 12 route checks. Record frame times under the same conditions. Present before and after views for Dean to judge the landmark, scout visibility, crossings and clearing at gameplay zoom. Pause for visual review before wider rollout.

## 3. Exploration sign-off after visual approval

- Apply approved shared art changes. Test all 12 maps from both starts and log 24 results. Verify navigation, fog, discoveries, rewards, minimap and camera controls. Test reset during movement, refugee reward duplication, chest choices and crypt effects. Check that panning cannot reveal hidden sites.
- Build and launch a standalone Windows player. Record build commit, hardware, resolution, frame times, map transitions, Console findings and failures. Document any remaining gaps before sign-off.

## 4. Proposed Milestone 1B after sign-off

Start with the wagon and ten idle civilians, founding a campsite, assigning gatherers and lumberjacks, and depositing resources. Then scope food consumption, population growth, construction and a balanced benefit for island control. Confirm the settlement brief before implementation.
