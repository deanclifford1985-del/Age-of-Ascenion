# Recognising a unit without labels

[Playable map](../PlayReview/Interface/01b-Map.png) · [Compare all ranks](../Gallery/README.md) · [Capture script](../../../Tools/SettlementChecks/Recognition.cs)

At normal zoom I could identify at least 35 of 36 roles on every pass. At maximum zoom the result ranged from 8 to 32. A worker may occupy only about 15 pixels at this distance. The playable settlement now shows a small inspection shield for each founder when the camera zooms past size 18. H hides the shields and the nearby names. The owner review remains open.

![Five separate profession controls when the map is fully zoomed out](../PlayReview/Interface/01b-Map.png)

## What the numbers mean

One roster-aware AI reviewer identified the faction and role in each slot before opening the answer key. The reviewer had already seen the designs. There were three separate shuffles with randomly sampled ranks. Every distance included all 36 roles once per pass. The test covers 136 distinct combinations of role and rank across all passes. Rank recognition was not scored. The [showcase checks](../Gallery/Gallery.txt) separately cover all 144 variants at three detail levels.

Each cell gives **faction / exact faction and role**, out of 36. Repeated exposure, rank, silhouette and shuffle all affect the scores. These are diagnostic observations from one reviewer. They cannot establish improvement or predict first-time player performance.

| Pass | Near | Normal | Maximum | Observations |
| --- | ---: | ---: | ---: | --- |
| [First](First/Assessment.csv) | 36 / 36 | 36 / 35 | 36 / 21 | Ancient Treewalker IV read as a regular Treewalker at normal zoom |
| [Second](Second/Assessment.csv) | 36 / 34 | 36 / 36 | 33 / 8 | Ancient I and Treewalker III were confused up close. Ranger I, Field General I and Grove Farmer I lost their team read at maximum |
| [Third](Third/Assessment.csv) | 36 / 36 | 36 / 36 | 35 / 32 | Builder I, Fisher IV, Settler III and Lumberjack II were missed at maximum. Only Builder I was assigned to the wrong faction |

The later models have revised clothing, tool crests, rank trim and a different bark crown. Between the second and third captures I extended the hanging blooms to every Ancient rank to complement the deeper beard. The [final Grove pair](../Gallery/Grove-Siege.png) shows both silhouettes side by side across the ranks.

## Try the exercise

Open each sheet at native size, beginning at maximum distance. Record faction and profession from left to right on the upper row, then repeat for the lower row. A guess needs both correct to count. Only open the key after all 108 entries. The CSV files also include the rank and active mesh level.

| Pass | Maximum | Normal | Near | Answers |
| --- | --- | --- | --- | --- |
| First | [1](First/Maximum-1.png) · [2](First/Maximum-2.png) · [3](First/Maximum-3.png) | [1](First/Normal-1.png) · [2](First/Normal-2.png) · [3](First/Normal-3.png) | [1](First/Near-1.png) · [2](First/Near-2.png) · [3](First/Near-3.png) | [Key](First/Key.csv) · [Seed](First/Seed.txt) |
| Second | [1](Second/Maximum-1.png) · [2](Second/Maximum-2.png) · [3](Second/Maximum-3.png) | [1](Second/Normal-1.png) · [2](Second/Normal-2.png) · [3](Second/Normal-3.png) | [1](Second/Near-1.png) · [2](Second/Near-2.png) · [3](Second/Near-3.png) | [Key](Second/Key.csv) · [Seed](Second/Seed.txt) |
| Third | [1](Third/Maximum-1.png) · [2](Third/Maximum-2.png) · [3](Third/Maximum-3.png) | [1](Third/Normal-1.png) · [2](Third/Normal-2.png) · [3](Third/Normal-3.png) | [1](Third/Near-1.png) · [2](Third/Near-2.png) · [3](Third/Near-3.png) | [Key](Third/Key.csv) · [Seed](Third/Seed.txt) |

Unity rendered 1920 × 1080 stills on a neutral stage with a fixed idle pose and facing. Near uses orthographic size 4.75 at 26°, normal uses 9 at 45°, and maximum uses 103 at 45° with the settlement’s 2.1× scale. The test deliberately excludes terrain, movement and all HUD cues. Other shots show [work in the scene](../Acceptance/Gameplay/10-Play.png), [actual routes](../PlayReview/Interface/06-Exploration.png) and [unlabelled Windows views](../Performance/README.md).

## Offline player worksheet

Use **Playtest.html** in the desktop folder `Builds/Crownmere-Review` or generate a fresh copy from this checkout with Git LFS present.

```powershell
python -B Tools/SettlementChecks/package_playtest.py Builds/Playtest.html
```

The [packager](../../../Tools/SettlementChecks/package_playtest.py) embeds the nine 1080p images in a [fourth shuffle](../PlayReview/Recognition) for independent review and ten archived M1A views. Open the generated file in a browser. It works on its own. The [template](../../../Tools/SettlementChecks/Playtest.html) needs the images and answer key that the packager supplies.

1. **First play** covers tasks 9.1 and 9.5. Open **First Play West.cmd** or **First Play East.cmd** in the Windows folder. Observe an uncoached attempt. Use the other bank for a second session. Write down what the player expected before comparing notes with any F8 report. A crossing describes a Scout’s movement. Only the observer can say what the player intended. The worksheet keeps the two banks separate and rejects scripted reports. [Session guide](../PlayReview/README.md#first-play)
2. **Unit recognition** starts at maximum distance. It shows one unlabelled figure alongside its position in the group. The isolated view targets one source pixel per display pixel using the browser’s device pixel ratio. Record any display scaling or pinch zoom. Choose “Unsure” for a guess you cannot make. The page scores faction and exact faction plus role separately after 108 responses. A dropdown and repeat exposure can affect responses. The key is embedded and can be read in the file. This exercise measures recognition in the reviewed stills.
3. **M1A landscape** pairs the Scout, keep, bridges and clearing for the owner’s separate review under 1.6. The four decisions default to open.

**Save notes** exports the observations to a local text file. Saving a partial session keeps the recorded answers without revealing the key. Reloading starts a new session. The worksheet has no network calls, persistent storage, automatic submission or project approval action.

A scripted browser check exercised all 108 positions, the five image pairs, notes export content and the score for both a perfect key and one deliberate miss. The new bank checks also cover notes from both starts, rejection of scripted data and mismatched banks. These checks contain no human responses. The three recognition passes above remain historical evidence.

## What still needs a player

For task 9.1, test a first-time player with the HUD visible and then hidden. Ask which founder is idle, who has a load, what blocks a Builder and which distant person is exploring. Test clutter on top of woods and at two nearby store doors. Check the badge shapes at smaller window sizes and with colour-vision differences. The [interface checks](../PlayReview/Interface/Playtest.txt) verify placement, selection, hiding and order safety. They cannot measure whether a new player understands the symbols.
