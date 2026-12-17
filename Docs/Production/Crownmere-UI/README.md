# Crownmere HUD • Unity implementation

Apply this presentation upgrade to the existing playable M1B settlement. Keep the separate M1A sandbox unchanged. Preserve newer local work, Unity GUIDs, saves, gameplay and the existing simulation. Review AGENTS.md, Task Progress.md, UNIT_ASSET_STATUS.md and Review/Production/Founders/README.md. Use the current Unity version pinned by the project.

## Compact layout

Start with 90% of the previous 1600 × 900 reference panel dimensions. Shrink borders, margins, icons and redundant spacing first. Keep labels at least 14 screen pixels at 720p and aim for 17–19 at 1080p. Use live text, readable contrast, wrapping or responsive layouts, keyboard focus, a check and outline for selected roles, and words alongside color for blocked work. Offer 85%, 90%, 100% and 110% UI scale with 90% default and persist locally. Reflow before overlapping. Do not zoom the camera to fake extra room.

- Slim top bar. Population, Food, Available Wood, Reserved Wood, Gold, Keys, time, pause and speed. Group Save, Load and Reset under Menu. Confirm reset. Label available versus held wood so players never subtract a reservation twice.
- Collapsible left roster. Show portraits, names, roles and one short status. Preserve idle count, level, follow and activity log. Scroll larger populations. Selection works from roster or world.
- Lower left live minimap and center-on-camp action. Preserve fog and camera controls.
- Bottom center dock only while selected. Show portrait, XP, level, current role and action. Idle, Lumber, Gatherer, Builder and Scout are labeled buttons. Reuse the same assignment event. No civilian movement or right-click work orders. Keep career, cargo, destination and reasons for waiting accessible.
- Bottom right compact Build control. Expand on demand with actual costs, valid placement, progress, view, removal and cancellation. Preserve storage and refunds. Collapse on dismissal.
- Open Career on request. Group trade proficiency, attributes, lifetime totals and nominations. Show progress toward requirements and reasons for ineligibility using actual rules. Preserve next path and nomination actions. Escape dismisses the top layer first. Prevent clicks passing through panels. Keep debug batch IDs and coordinates in optional detail.
- Avoid stacked permanent dialogs. Keep the central play area clear and use short-lived event notifications.

## Assets

Copy only needed PNGs into a dedicated Unity UI folder and commit their .meta files. The 24 Sprites include five portrait alternatives, the Crown emblem, trade, resource, building and attribute icons. Keep the current founder portraits as a fallback, preserve ID mappings and never change portrait on reassignment. Use navy masks for the opaque sprite backgrounds. The six Skin textures use 36 px nine-slice borders. Use Sprite (2D and UI), Single, sRGB, Full Rect, bilinear, no mipmaps. Match the royal blue, ivory and gold palette. Reference imagery and any browser example are illustrative only. Use the real game camera, minimap, people, economy and clock.

## Verification

Capture matched before/after gameplay at the same camera, resolution and save. Compare HUD coverage with the same selected settler. Aim for at least 10% relative reduction in normal HUD area at default scale. Report actual measurements. Test 1280×720, 1920×1080, 2560×1440 and ultrawide. Check long labels, scaled controls, career, construction, pause and speed, input blocking, save/load, and reassignment with cargo. Confirm a 24-wood reservation and cancellation change available wood exactly once. Run project tests and a Windows build. Record evidence and outstanding issues in Task Progress.md. Keep player review 9.1 open until a real first-time player tests it. Keep main untouched.

## Reference files

Open Compact.html from the checkout with its neighboring images for a smaller interactive layout study. Try the scale selector, roster, assignments, Career and Build. This is a mockup with static terrain and example data. The original full browser prototype and source package remain in the owner's Library. All 30 PNG pieces are provided individually here along with the source atlases and sample scene. If files use Git LFS, ensure they are present as actual PNGs before importing.
