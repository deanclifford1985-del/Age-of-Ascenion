# Crownmere · Next review

Use [Task Progress](../Task%20Progress.md) for prerequisites. Launch the [current Windows build](../Review/Production/PlaytestCorrections/README.md#windows-playtest) from `Builds/Crownmere-Playtest`. Start the normal settlement to test all seven building types. The two optional First Play modes record review observations locally. Continue to keep [M1A](../Tools/AscensionWorld/README.md) separate.

1. **1.6 · Owner environment review.** Compare the [Crownmere views](../Review/Production/PlayReview/M1A) with the earlier sandbox in the offline worksheet. Record a decision on the keep, bridge approaches, clearing and Scout scale before applying changes to other maps.
2. **9.1 and 9.5 · Independent player sessions.** Use `Builds/Crownmere-Playtest/Playtest.html` with the two First Play launchers. Keep the optional Phase 14 questions for after both attempts. Keep the answers private until they finish each start. Alternate which bank goes first across players. Record the display resolution and preferred interface scale. Let players try finding a blocked worker, opening the career record and placing a shed without hints. Save their account of the route they intended before comparing with the Scout’s actual crossing. F8 is optional. Record misunderstandings about blocked work, reserved wood, cargo, storage and visibility. The [focused Windows checks](../Review/Production/PlayReview/README.md#windows-timing) supply timing evidence for 8.10. They cannot establish comprehension.
3. **8.9 · Second machine.** Try Direct3D 12 on other hardware and repeat on 11. Record driver, GPU, display, frame time and any visible symptoms alongside the info-queue diagnostic. The existing measurements all used the same laptop.
4. **9.6–9.8 · Balance review.** Review the [opening trials](../Review/Production/PlaytestCorrections/README.md#opening-results), including the east-bank delay. In an isolated experiment a mirrored camp entrance advanced the east balanced welcome by 57 seconds. Compare physical door placement, travel time and faction symmetry before changing terrain or prices. Recheck both banks with the same settings and watch whether players use the island.
5. **Settlement follow-up.** In a fresh start, have a player investigate a site, cancel a sweep, identify a waiting worker, clear trees, welcome a family and train a graduate. Record how they interpret the XP ring, food coverage and course reservations. The [phase 14 checks](../Task%20Progress.md#phase-14) cover automation. Keep fishing and the Keep upgrade separate under 10.9 and 10.6 before finishing 10.12.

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
