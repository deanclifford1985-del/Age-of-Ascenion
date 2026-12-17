# Crownmere · Next review

Use [Task Progress](../Task%20Progress.md) for prerequisites. The [current Windows player](../Review/Production/CrownmereUI/README.md) on `m1b-role-based-settlers` includes the approved interface. Use the new copy under `Builds/Crownmere-UI` for live trials and the [matched screenshots](../Review/Production/CrownmereUI/README.md#screen-coverage) for visual comparisons. Continue to keep [M1A](../Tools/AscensionWorld/README.md) separate.

1. **1.6 · Owner environment review.** Compare the [Crownmere views](../Review/Production/PlayReview/M1A) with the earlier sandbox in the offline worksheet. Record a decision on the keep, bridge approaches, clearing and Scout scale before applying changes to other maps.
2. **9.1 and 9.5 · Independent player sessions.** Give a new player the two First Play launchers and the worksheet. Keep the answers private until they finish each start. Alternate which bank goes first across players. Record the display resolution and preferred interface scale. Let players try finding a blocked worker, opening the career record and placing a shed without hints. Save their account of the route they intended before comparing with the Scout’s actual crossing. F8 is optional. Record misunderstandings about blocked work, reserved wood, cargo, storage and visibility. The [focused Windows checks](../Review/Production/PlayReview/README.md#windows-timing) supply timing evidence for 8.10. They cannot establish comprehension.
3. **8.9 · Second machine.** Try Direct3D 12 on other hardware and repeat on 11. Record driver, GPU, display, frame time and any visible symptoms alongside the info-queue diagnostic. The existing measurements all used the same laptop.
4. **9.6–9.8 · Balance review.** Keep 24 wood and current timing while evaluating [both-bank results](../Review/Production/Balance/README.md). Decide on any Scout incentives only after observing real exploration choices. Repeat controlled measurements after agreed changes.
5. **10.3 and 10.7 · Settlement expansion.** The [migration and comparison checks](../Review/Production/PlayReview/Roster/Results.txt) cover 10.2 and 10.11. Next, validate actual food demand and shortage rules against the [population proposal](../Docs/M1B/POPULATION.md) before enabling 10.4. Define store compatibility, physical delivery and loss handling before adding farms, fishing or mining. Keep military command work separate.

For visual feedback, record faction, role, stage, viewing distance and action in [Unit asset status](../UNIT_ASSET_STATUS.md). Inspect the [rear silhouettes and mounted cycles](../Review/Production/PlayReview/Angles), maximum zoom and the Ancient Treewalker IV. Preserve all twelve approved sheets and exclude the retired preview pack.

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
