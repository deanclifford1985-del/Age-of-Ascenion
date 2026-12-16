# Age of Ascension • Systems-only coding prompt

Start M1B now. Fetch origin/m1b-role-based-settlers from deanclifford1985-del/Age-of-Ascenion. Read AGENTS.md, Docs/M1B/IMPLEMENTATION.md and ASCENSION_RULES.md. Preserve local changes, scenes and GUIDs. Work on m1b-systems from the development tip, continuing existing systems work if already present. Keep main and the M1A exploration sandbox intact.

**Art hold overrides all previous visual upgrade instructions.** Until Dean explicitly approves the artwork, use existing in-game visuals and temporary role labels. Skip model import, the roster importer, visual prefab changes, rigging, materials, animation and portraits. Do not merge the art branch. Keep visual presentation replaceable through stable IDs and role-change events. Continue coding and testing independently.

## Implement and test in order

1. Start a separate Crownmere scenario with a campsite and exactly five idle named settlers. No extra scout. Track identity, attributes, level, potential, career history and per-role proficiency. Keep command rank and legendary status distinct. Preserve XP through role changes. Award productive work once.
2. Roster and left-click inspection share one assignment system for Idle, Lumber, Gatherer, Builder and Scout. Allow duplicates. Show intent, destination, cargo, XP, attributes and waiting reason. Disable direct movement, right-click orders, waypoints and manual work targets for civilians, including scouts.
3. Implement shared jobs, reservations, reachable paths, bounded retries and safe cancellation. Workers select known nodes and storage by expected delivery rate. Intelligence improves search breadth and estimates. Cut wood or gather berries, deplete actual nodes, carry and deposit once. Handle reassignment mid-haul. Track food and population.
4. Player places a Lumber Shed blueprint. Builders independently reserve materials, claim jobs and complete construction. Support cancellation and storage loss. Completed sheds accept wood locally and shorten real trips. Keep campsite or Keep fallback.
5. Scouts plan distinct reachable fog frontiers using Intelligence, scouting experience, known threats and expected visibility. Respect hidden information. Resume after discovery choices. Return when done.
6. Save, load and reset without duplication. Keep hero, army and future trade integration points documented. Defer advanced combat.

## Deliver evidence

Run pinned Unity tests and playtest two Lumber, one Gatherer, one Builder and one Scout. Compare wood/min and haul distance with and without a shed using matching seeds, durations and stats. Compare low and high Intelligence route choices and novice and experienced scout coverage. Test both assignment paths, forbidden commands, two scouts, blocked jobs, cargo reassignment, destroyed storage and save/load. Report actual results, failures, screenshots, branch, commit, project path and launch steps. Update project status and next phase. Continue through implementation and verification without waiting for artwork.