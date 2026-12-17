# Crownmere • Ten minutes after founding

Experimental design for playtesting. No live changes. Start the clock at a founded camp on map 12 with no stock, five residents, two Lumber workers, one Gatherer, one Builder and one Scout. Deploy the wagon before timing. Keep normal role assignment and autonomous movement. No discovery rewards, refugees or combat in this comparison.

## First buildings

| ID | Crown / Grove | Wood | Seconds | Proposed use |
|---|---|---:|---:|---|
| B06 | Lumber Shed / Timber Hollow | 24 | Measured from founding | Local wood drop-off, no rate bonus |
| B17 | Cottage / Woodland Dwelling | 80 | 30 | +3 resident capacity above camp capacity 5 |
| B08 | Farm / Enchanted Orchard | 120 | 45 | One grower replaces the berry job |
| B19 | Training Grounds / Warrior’s Glade | 140 | 50 | One training slot. Use existing career practice code |
| B38 | Watchtower / Sentinel Tree | 95 | 35 | Passive sight at one crossing under normal fog rules. No attack |
| B03 | Keep / Heartwood Sanctuary | 360 | 100 | Fortify the camp in place. Preserve storage access and IDs |

Except for the shed, prices and times are trial values. Build in the listed plan order with one Builder. Each plan starts with a productive shed. Show estimated travel savings before placement. Skip a shed that cannot shorten a route in real play. The Poor run deliberately makes this mistake.

- **Balanced** prioritizes growth. Cottage → Farm → Yard → second Cottage → Tower → Keep. Keep the Scout and train two arrivals.
- **Aggressive** prioritizes early force. Yard → Cottage → Farm → Tower → Keep. Convert the Scout first, then train three arrivals. If food looks unsafe, move Farm ahead of further drills.
- **Conservative** prioritizes warning and reserves. Tower → Farm → Cottage → Keep → Yard. Retain the Scout and train one arrival. Warning and fortification have no measured combat value yet.

## Model assumptions

Run `node openings.cjs` for all nine forecasts. [Unity investment data](../../Review/Production/Balance/Investment.csv) provides funding, opening and net stock at 180 and 600 seconds for West (14,81), East (146,79) and Poor (138,75). Interpolate from zero net wood at opening. Subtract later commitments once. This approximates batch deliveries and ignores new obstructions. Treat times as targets.

One food worker supplies 36/min until 180 berries run out or the farm opens, then 42/min on the farm. Demand is 3 per resident/min including soldiers. One outside recruitment slot costs 24 food and 60 seconds with one minute of projected food left at order time. The model assumes immediate player acceptance, safe arrivals, fixed yields and no travel delays outside the measured timber curve. Live implementation must enforce [population rules](POPULATION.md), including rechecking on arrival. Use the [existing training system](SERVICE.md) with a trial cost of 40 wood and 40 seconds per person. Construction spends first. Intake and training can overlap construction. Extra civilian output is excluded to isolate the choices. Stock is free stock, including deductions for unfinished orders. Reserves are part of population. No battle outcomes are inferred.

## Forecast at 10:00

| Plan | Site | Population | Reserves | First trained | Keep | Wood | Food | Shortage (s) |
|---|---|---:|---:|---|---|---:|---:|---:|
| Balanced | West | 10 | 2 | 4:23 | 8:49 | 411 | 41 | 0 |
| Balanced | East | 10 | 2 | 6:05 | — | 317 | 39 | 0 |
| Balanced | Poor | 8 | 2 | 7:48 | — | 60 | 97 | 0 |
| Aggressive | West | 8 | 4 | 3:06 | 8:49 | 411 | 128 | 0 |
| Aggressive | East | 8 | 4 | 4:02 | — | 317 | 98 | 0 |
| Aggressive | Poor | 7 | 3 | 4:27 | — | 5 | 19 | 48 |
| Conservative | West | 8 | 1 | 8:14 | 6:44 | 531 | 138 | 0 |
| Conservative | East | 8 | 0 | — | 9:04 | 77 | 142 | 0 |
| Conservative | Poor | 8 | 0 | — | — | 265 | 150 | 0 |

## Completion timeline

- **Balanced · West** 0:42 Shed → 1:43 Cottage → 2:44 Farm → 3:00 Resident 6 → 3:43 Yard → 4:11 Resident 7 → 4:13 Cottage → 4:23 Reserve 1 → 4:57 Tower → 5:19 Reserve 2 → 5:20 Resident 8 → 6:40 Resident 9 → 8:16 Resident 10 → 8:49 Keep

- **Balanced · East** 0:50 Shed → 2:07 Cottage → 3:07 Resident 6 → 3:32 Farm → 4:19 Resident 7 → 5:01 Yard → 5:31 Cottage → 5:32 Resident 8 → 6:05 Reserve 1 → 6:45 Reserve 2 → 6:52 Resident 9 → 7:22 Tower → 8:28 Resident 10

- **Balanced · Poor** 0:49 Shed → 2:32 Cottage → 3:32 Resident 6 → 4:32 Resident 7 → 4:42 Farm → 5:46 Resident 8 → 7:08 Yard → 7:48 Reserve 1 → 8:28 Reserve 2 → 9:30 Cottage

- **Aggressive · West** 0:42 Shed → 2:26 Yard → 2:26 Scout leaves → 2:56 Cottage → 3:06 Reserve 1 → 3:54 Farm → 3:56 Resident 6 → 4:29 Tower → 4:45 Reserve 2 → 4:56 Resident 7 → 5:36 Reserve 3 → 5:56 Resident 8 → 6:36 Reserve 4 → 8:49 Keep

- **Aggressive · East** 0:50 Shed → 3:02 Yard → 3:22 Scout leaves → 3:32 Cottage → 4:02 Reserve 1 → 4:32 Resident 6 → 5:12 Reserve 2 → 5:32 Resident 7 → 5:45 Farm → 6:12 Reserve 3 → 6:58 Tower → 7:02 Resident 8 → 7:42 Reserve 4

- **Aggressive · Poor** 0:49 Shed → 3:47 Yard → 3:47 Scout leaves → 4:27 Reserve 1 → 5:28 Cottage → 6:28 Resident 6 → 7:08 Reserve 2 → 7:28 Resident 7 → 8:08 Reserve 3 → 9:05 Farm

- **Conservative · West** 0:42 Shed → 1:54 Tower → 2:50 Farm → 3:20 Cottage → 4:20 Resident 6 → 5:20 Resident 7 → 6:20 Resident 8 → 6:44 Keep → 7:34 Yard → 8:14 Reserve 1

- **Conservative · East** 0:50 Shed → 2:20 Tower → 3:40 Farm → 4:14 Cottage → 5:14 Resident 6 → 6:14 Resident 7 → 7:14 Resident 8 → 9:04 Keep → 9:54 Yard

- **Conservative · Poor** 0:49 Shed → 2:51 Tower → 4:57 Farm → 6:03 Cottage → 7:03 Resident 6 → 8:03 Resident 7 → 9:03 Resident 8

## Unity test directive

Implement as an opt-in opening trial. Preserve current quick start, training mode, saves and controls. Complete food demand and intake (10.3–10.4), storage and farming (10.7–10.8), Keep upgrade (10.6), and reuse the construction and training pipelines. Support cancellation, refunds and save/load. Use data-driven prices. Log actual event times, shortages, idle time, capacity, travel, scouting loss and spendable stock. Compare identical seeds, swap banks and repeat with a poor site. Test the impact of the extra residents actually working. Separate the effect of bank layout from strategy. Do not declare a winner until combat, warning time and the opportunity cost of losing a scout are tested. Keep task 9.6 and live tuning open.
