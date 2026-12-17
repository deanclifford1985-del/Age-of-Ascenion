# Crownmere · Next review

Use [Task Progress](../Task%20Progress.md) for dependencies. The owner approved 1.8 and the Phase 11 technical pass is available on `m1b-role-based-settlers`. Keep the [M1A sandbox](../Tools/AscensionWorld/README.md) separate. Preserve the twelve approved references and exclude the retired preview assets.

1. **1.6 · Owner environment review.** Judge the keep, bridge approaches, clearing and Scout scale in the original [M1A views](PROJECT_STATUS.md). Record the decision before changing those landmarks or applying them to the other maps.
2. **8.10 and 9.1 · First play.** Use a foreground Windows session. Give a new player the [settlement](../Review/Production/Acceptance/README.md) without coaching. Record whether they can assign from either view, explain a blocked worker, find cargo in transit, account for reserved wood and predict the next store. Check keyboard and mouse response on the real display. Compare names and shields on and off with **H**, especially at maximum zoom. Check the Direct3D 12 diagnostic on a second machine under 8.9.
3. **Visual review.** Inspect the [four stages of each role](../Review/Production/Gallery/README.md) alongside the approved illustrations. Review the Ancient Treewalker IV, similar silhouettes, mounted poses, founder variation and close turns. Record feedback against [individual ranks](../UNIT_ASSET_STATUS.md). Technical testing leaves final visual approval with the owner.
4. **9.5–9.8 · Competitive decisions.** Observe real island and bypass choices from both banks. Use the [completed tests for 9.2–9.4](../Review/Production/Balance/README.md) alongside player evidence before deciding on the shed price or Scout incentives. Retest approved changes only.
5. **Next systems brief.** [Food requirements](../Docs/M1B/POPULATION.md), [wagon founding](../Review/Production/Founding/README.md) and [reserve training](../Docs/M1B/SERVICE.md) cover 10.1, 10.5 and 12.2. Plan save migration under 10.2 before adding recruits. Live food consumption, growth, military command and combat remain separate work.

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
