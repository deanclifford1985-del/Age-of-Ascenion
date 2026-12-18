# Age of Ascension | People, command and ascension

Design brief for playtesting · initial tuning values · Human and Nature

[M1C](../M1C/README.md) governs movement and battle controls. The [playtest corrections](PLAYTEST_CORRECTIONS.md) govern settlement payment and encounter rules. The selected pane shows six attributes. Career progression can use additional attributes internally. A Scout directive, a family admission and a training enrollment each have separate effects. Directing a Scout, deferring a discovery, waiting for a crop and spending tuition do not award XP. Preserve role skills, command rank and hero eligibility independently. The named abilities and wider combat systems below remain design targets.

## From worker to hero

A person keeps their unit ID, experience, name history, attributes and trade skills through every career change. Store the model separately from the person's career. A Nature civilian promoted to centaur guard bonds with a grove spirit in the training ceremony. The lower body changes, and the person retains their history. A treewalker is an awakened tree and uses a creature record.

A civilian begins idle. A new profession commits the person for 300 simulation seconds. Contextual right-click can also choose the first work priority. Labor never raises attributes. Award character XP and practiced skill for deliveries, completed building shares and new discoveries. Keep identity, natural attributes and practice through civilian reassignment. The first successful [military graduation](SERVICE.md) converts earned trade proficiency into permanent attribute bonuses once. Reserve duty is military service. Military XP begins at zero and is independent of the civilian ledger.

A veteran can take command through earned promotion, and a named hero can emerge in any supported career. Hero rarity and military rank are independent. A Legendary wizard commands troops only if the player also appoints them as a general.

## Field command

In [Crownmere Crossing](../M1C/FIRST_BLOOD.md), use **R** to inspect and appoint officers and **O** to give orders. At military level 5 and Leadership 35, the roster offers appointment to one star. Subsequent ranks require level 10/15/20, Leadership 50/65/80 and 2/5/9 successful distinct objectives. The command capacities are 8/16/24/36 subordinates. Display the general's original portrait, field standard and one to four white pips. Promotion preserves the person's career and excludes them from routine labor while in command. The player can stand them down.

For an order such as "Defend the ford", show the assigned force, target, route, rally time and retreat threshold. Leadership determines how many units form up. Intelligence improves route estimates using explored information. Loyalty below 30 flags a morale concern and requests confirmation before accepting optional reinforcements. Direct retreat and recall always take priority. Never reveal unseen enemies or silently disobey a player. A general's death releases surviving troops to the player with a visible regroup order.

## Who gets a chance

The player nominates up to three people in the roster for free. Eligibility and odds remain visible. A new qualifying career milestone generates an offer check only for a nominated, living person. Store one check per unit and threshold on the authoritative match state. Switching jobs or nominees, loading a save and gaining several levels at once cannot repeat a check. Process crossed thresholds in ascending order, stop at an offer, and retain further earned checks until the offer resolves.

Start with all scored inputs on a 0-100 scale. Luck and Development belong to the player. Potential is a persistent individual value, visible from recruitment. The prototype gives each starting side the same distribution of Potential. Skill is current career proficiency. Affinity is the mean of the two attributes listed in the hero table. A candidate must meet the hero's career and deed requirement. Record unique deed IDs. Credits follow the contributor even if their career changes.

| Rarity | First eligible level | Skill | Potential | Repeat checks |
|---|---:|---:|---:|---|
| Epic | 5 | 35 | 30 | 10, 15, 20 |
| Legendary | 10 | 60 | 55 | 15, 20 |

At each check choose one eligible target in advance. Offer chance in percentage points is base + 0.06 x Luck + 0.08 x Development + 0.08 x Skill + 0.06 x Potential + 0.06 x Affinity + 5 x previous failed checks of that rarity for that person. Base is 8 for Epic and 1 for Legendary. Cap random chances at 50% and 35% respectively. Round once to the nearest basis point and compare an unbiased match-seeded integer from 0 through 9999 with the result in basis points. Persist the result and offer. An eligible level-20 nominee who has failed twice at that rarity earns the offer automatically. Declining consumes that threshold and gives no failure credit.

Example: A level-10 mage has 50 Luck, 60 Development, 80 spell proficiency, 70 Potential and 75 Affinity. His first eligible Orin check is 1 + 3 + 4.8 + 6.4 + 4.2 + 4.5 = 23.9%. A first failure adds five percentage points for his next Legendary check. A second failure leads to a guaranteed offer at level 20 if he still qualifies.

### Competitive settings

Use matched opportunity windows for ranked play. Each player may earn one Epic offer from level 5 and one Legendary from level 10. Fill a visible meter through eligible nominee deeds. Each distinct qualifying deed adds 20 points plus one fifth of the calculated chance in percentage points, without failure bonuses. At 100, choose an eligible hero. Cap credit at one deed per objective per person and one meter contribution per 30 seconds per player. No hidden roll decides the timing in ranked. The chance rules above are the default for casual matches.

Reserve one active Epic and one active Legendary slot per player. A single person can carry one title. Each hero identity can appear once per player per match, allowing mirrored teams fair access. Accepting an offer changes the model, portrait, title and signature ability. Show "Orin Stormglass · formerly Alden, founding gatherer" in the roster. Keep training, prior stats and total population. Spending an offer requires an open slot. Ignore checks for full slots. Legendary death is permanent for that match. Release their slot after 120 seconds. Replacements require a different qualifying identity and a new earned offer. In ranked the one-offer cap still applies.

## First six named heroes

| Hero and model | Eligibility and deed | New rule, tell and counterplay |
|---|---|---|
| Human Epic · Elara Venn, Last Standard · Crown_Elara | Melee or General, Leadership + Constitution. Hold a contested friendly objective for 30 seconds. | **Hold the Line** anchors a gold arc within 6 m for 6 s. Up to eight allies inside resist displacement and intercept the first hit aimed at a nearby worker. Each protector can intercept once. Project the arc for 1 s, then lock its facing. Flank or delay. 75 s cooldown. |
| Human Legendary · Orin Stormglass · Crown_Orin | Caster, Intelligence + Wisdom. Interrupt two distinct enemy casts. | **Call of Lightning** marks three visible positions inside a 7 m target area within 18 m. After 2 s, three bolts strike 0.45 s apart for 70 magic damage in 2 m. Each unit takes at most two hits. One struck spellcaster per bolt loses its current channel. Blue-white floor rings remain fixed. Scatter or interrupt Orin during the wind-up. 90 mana, 105 s cooldown. |
| Nature Epic · Thorn Ashstride · Grove_Thorn | Centaur guard or General, Leadership + Agility. Escort three civilians through a contested crossing alive. | **The Green Road** opens a glowing 12 m passage through ordinary forest for up to eight allies for 8 s. Both exits bloom 1.5 s early. Cliffs, water, buildings and walls remain solid. Guard the exits. Units inside when it closes complete their passage to a valid exit. 85 s cooldown. |
| Nature Legendary · Ilyon of the Rain · Grove_Ilyon | Caster, Wisdom + Intelligence. Protect a living grove through two separate enemy attacks. | **Awaken the Grove** animates a mature, unclaimed tree within 12 m into one temporary Treewalker for 22 s. A flowering crown and 3 s channel reveal the origin. Interrupt or leave its slow reach. Restore the source tree at expiry, reserve its harvest while active and award no timber for the summon. One per caster. 100 mana, 120 s cooldown. |
| Universal Epic · Mira Wayfinder · Free_Mira | Harvester, Scout or Builder, Wisdom + Agility. Resolve three different discovery types. | **Open Passage** links two explored friendly depots up to 35 m apart for 20 s. Each of the next six completed worker deliveries may deposit at either linked depot. Each cargo ID can pay once. Lit compass beacons mark both endpoints. Contest either endpoint to break the link. 90 s cooldown. |
| Universal Legendary · Michael the Archangel · Free_Michael | Any career, Willpower + Leadership. Save five distinct allies across two defensive objectives. | **Sanctuary** opens a 6 m winged circle after 2 s. For 5 s up to eight allied nonhero units inside survive their first lethal hit at 1 HP and withdraw. A saved unit loses attack and casting for 3 s. No resurrection. Displace units or wait out the circle. 150 s cooldown. |

Only count a save when the protected ally survives the encounter. Exclude friendly fire, repeated training targets and summoned allies. For contested objectives require an opposing combat unit and log the encounter start and end. Resolve ties by stable unit ID. Consume cooldown on activation. Interrupted channels refund half the mana. Keep all values data-driven for playtests.

## Implementation and verification

Show a roster filter for career, rank, level, potential and eligibility. A hover card must explain unmet conditions, current chance or ranked progress and the next threshold. Keep offers nonblocking during combat. Broadcast a short hero arrival cue to opponents without exposing the hero's map position. Ring and banner shapes carry rarity when color is unavailable.

Test both factions with the same seed. Verify exact chance math, threshold crossing, save/load, decline, death and slot limits. Test worker-to-Mira retention, two lightning hits maximum, closed forest paths, duplicate cargo IDs and Michael's one-save limit. Record first hero minute, encounter win rate before and after ascension, faction pick rates and missed counterplay cues. All tuning here is proposed. Implement after the exploration and economy milestones supply these events.
