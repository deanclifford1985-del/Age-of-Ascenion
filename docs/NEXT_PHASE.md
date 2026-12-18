# Crownmere · Next review

**Playtest the three M1C checkpoints.** Start with [First Blood](../Review/Production/M1C/C/README.md). Use the two earlier builds to compare movement and manufacturing in isolation. See [Task Progress](../Task%20Progress.md#phase-20) for delivery evidence and the earlier backlog.

1. Launch the standard settlement and move two workers as a group. Try Hold, a queued waypoint, a same-job target and a role change during a commitment. Check the selected person's Current Thought.
2. Open **Armory Practice.cmd**, research and make a Bronze Sword. Track the wearer in **Soldiers** and **Career → Combat**. Compare the logistics of producing gear in a fresh settlement.
3. Enter the Crossing from the menu. Try **O** to give an order and **R** to change officers. Take over a single soldier without disrupting the others. Observe the circle when the enemy arrives. Save during a skirmish, load and finish. Return to town and check the same workers and inventory.
4. Play the opposite bank. Record where the keep hides an attacker, whether the reason for a withdrawal is clear, and how easily you recover when your commander falls. The [measured scenarios](../Review/Production/M1C/C/README.md#battle-results) include both victories and defeats.
5. Keep the separate M1A decision under [1.6](../Task%20Progress.md#task-1-6). The unapproved hero powers, outside hiring and siege work remain in the backlog.

## Earlier Phase 15 review

The owner authorized M1C after this release. Use the [verified Phase 15 Windows player](../Review/Production/Phase15/README.md#windows-playtest) from `Builds/Crownmere-Phase15`. The [tracker](../Task%20Progress.md#phase-15) links the results to each task. Phase 15 itself ended before combat development.

For a fresh start, pause with **P**, open **Campfire** and try **Recruit +1**. The panel should show 15 available Food and one reserved bed. Resume and watch for the new idle resident at 30 seconds. Try a Cottage, a partial batch and the optional automatic reserve when you have enough food. The [measured openings](../Review/Production/Phase15/Evidence/Openings/README.md) are available for comparison. Save writes the new V7 slot. An earlier version stays in its original slot.

## Earlier review backlog

These items remain open outside Phase 15. The original worksheet and its historical measurements below belong to the earlier release. Use `Builds/Crownmere-Phase15/Playtest.html` with this release's First Play launchers for comparable independent observations. The earlier M1A sandbox remains separate.

1. **1.6 · Owner environment review.** Compare the [Crownmere views](../Review/Production/PlayReview/M1A) with the earlier sandbox in the offline worksheet. Record a decision on the keep, bridge approaches, clearing and Scout scale before applying changes to other maps.
2. **9.1 and 9.5 · Independent player sessions.** Use `Builds/Crownmere-M1B/Playtest.html` with the two First Play launchers. Keep the optional settlement and service questions for after both attempts. Keep the answers private until they finish each start. Alternate which bank goes first across players. Record the display resolution and preferred interface scale. Let players try finding a blocked worker, opening the career record and placing a shed without hints. Save their account of the route they intended before comparing with the Scout’s actual crossing. F8 is optional. Record misunderstandings about blocked work, reserved wood, cargo, storage and visibility. The [focused Windows checks](../Review/Production/PlayReview/README.md#windows-timing) supply timing evidence for 8.10. They cannot establish comprehension.
3. **8.9 · Second machine.** Try Direct3D 12 on other hardware and repeat on 11. Record driver, GPU, display, frame time and any visible symptoms alongside the info-queue diagnostic. The existing measurements all used the same laptop.
4. **9.7 and 9.8 · Review the map.** Compare [the six openings](../Review/Production/ConsolidatedM1B/Evidence/Openings/README.md) with the [first-shed variants](../Review/Production/ConsolidatedM1B/Evidence/Placement/README.md). Hold trial prices fixed while checking the paths players choose to the forest, gold and island. Check a mirrored shed entrance across more starting locations before changing terrain. In a separate east-bank trial it recovered 144 wood without changing the camp, stock or prices. Preserve old store access points and confirm the approach in the placement preview. The [older entrance experiment](../Review/Production/PlaytestCorrections/README.md#opening-results) used different rules.
5. **Profession and service follow-up.** After both uncoached starts, observe right-click job previews, changing targets while committed, sorting by skill, hiring a paid settler and upgrading the camp. Before confirming a course, ask what work will stop and which attributes will change. Compare the prediction with the graduate’s record. After a reload, reselect the same person to compare records. Save the notes separately. An independent reviewer must supply the observations.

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
