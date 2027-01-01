# Rule cases: Necronoid Immunity

The rules that can be checked by calling the built mod, without opening RimWorld. Written from the spec, before the code. Each row has one test in `RuleTests.cs`, with the same ID; the runner fails when a row has no test.

Spec: `docs/PRD.md`, sections 6 and 7. Immunity gain is per day, before the patient's own speed and luck (0.35 is "35% a day"). The rule is handed the gain at 100% as read from the game; every case hands it 0.35. "Wait" is the shortest time, in days, before the raid can come again; 0 is no wait. Compare decimals within 0.0001.

"Tagged and checking `Raid`" means both halves the game needs for one raid to hold back another: the raid carries the tag `Raid` once, and it is one of the tags the raid checks before it comes.

"Originals" are the values handed to the rule as read from the game at startup.

## Settings and immunity speed

| ID | Rule | Given | Expected | Spec |
|---|---|---|---|---|
| R1 | Defaults | A new settings instance | Rarer swarm raids on; immunity speed 50% | 7.1, 7.2 |
| R2 | Gain at the default | Slider 50% | 0.175 | 6, 7.2 |
| R3 | Lowest setting | Slider 20% | 0.07 | 7.2 |
| R4 | Highest setting | Slider 200% | 0.70 | 7.2 |
| R5 | A setting in between | Slider 150% | 0.525 | 7.2 |
| R6 | One step above 100% | Slider 110% | 0.385 | 7.2 |
| R7 | Just under the lowest is clamped | Slider 19% | 20%, gain 0.07 | 7.2 |
| R8 | Zero is clamped | Slider 0% | 20%, gain 0.07 | 7.2 |
| R9 | A negative value is clamped | Slider -100% | 20%, gain 0.07 | 7.2 |
| R10 | Just over the highest is clamped | Slider 201% | 200%, gain 0.70 | 7.2 |
| R11 | Far over the highest is clamped | Slider 1000% | 200%, gain 0.70 | 7.2 |
| R12 | Steps of 10: down to the nearest | Slider 54% | 50%, gain 0.175 | 7.2 |
| R13 | Steps of 10: up to the nearest | Slider 56% | 60%, gain 0.21 | 7.2 |
| R14 | Steps of 10: just above 100% | Slider 104% | 100%, gain 0.35 | 7.2 |
| R15 | Steps of 10: up past 100% | Slider 106% | 110%, gain 0.385 | 7.2 |
| R16 | Steps of 10: up to the highest | Slider 196% | 200%, gain 0.70 | 7.2 |
| R31 | 100% is the full gain | Slider 100% | 0.35 | 6, 7.2 |

## The contagious option

Whether the description for Contagion is added while the game loads: only with the option on and Contagion (`CheaterEater.Contagion`) active. "Added" is the pure decision; the game run shows it is used.

| ID | Rule | Given | Expected | Spec |
|---|---|---|---|---|
| R32 | Off by default | A new settings instance | Contagious off | 7.3 |
| R33 | Reset turns it off | Contagious on, then reset to defaults | Contagious off | 7.3 |
| R34 | On with Contagion | Option on, Contagion active | Added | 7.3 |
| R35 | On without Contagion | Option on, Contagion not active | Not added | 7.3 |
| R36 | Off with Contagion | Option off, Contagion active | Not added | 7.3 |
| R37 | Off without Contagion | Option off, Contagion not active | Not added | 7.3 |

## Swarm raids, switch on

| ID | Rule | Given | Expected | Spec |
|---|---|---|---|---|
| R17 | Horde | `Necronoid_Horde`, originals 5.0 / 1, no tags; on | Chance 1.5, wait 8, tagged and checking `Raid` | 7.1 |
| R18 | Center drop | `Necronoid_CenterDropRaid`, originals 5.0 / 1, no tags; on | Chance 1.5, wait 8, tagged and checking `Raid` | 7.1 |
| R19 | Howling spiders | `HowlingSpiders_SilentRaid`, originals 5.0 / 0, no tags; on | Chance 1.0, wait 8, tagged and checking `Raid` | 7.1 |
| R20 | Wendigo | `Wendigo_SilentRaid`, originals 2.0 / 0, no tags; on | Chance 0.8, wait 10, tagged and checking `Raid` | 7.1 |
| R21 | Chupacabras | `Chupacabras_SilentRaid`, originals 1.2 / 0, no tags; on | Chance 0.5, wait 10, tagged and checking `Raid` | 7.1 |
| R22 | The table applies whatever the originals are | `Necronoid_Horde`, originals 7.0 / 3; on | Chance 1.5, wait 8 | 7.1 |

## Swarm raids, switch off

| ID | Rule | Given | Expected | Spec |
|---|---|---|---|---|
| R23 | Horde | `Necronoid_Horde`, originals 5.0 / 1, no tags; off | Chance 5.0, wait 1, no tags, checks none | 7.1 |
| R24 | Center drop | `Necronoid_CenterDropRaid`, originals 5.0 / 1, no tags; off | Chance 5.0, wait 1, no tags, checks none | 7.1 |
| R25 | Howling spiders | `HowlingSpiders_SilentRaid`, originals 5.0 / 0, no tags; off | Chance 5.0, wait 0, no tags, checks none | 7.1 |
| R26 | Wendigo | `Wendigo_SilentRaid`, originals 2.0 / 0, no tags; off | Chance 2.0, wait 0, no tags, checks none | 7.1 |
| R27 | Chupacabras | `Chupacabras_SilentRaid`, originals 1.2 / 0, no tags; off | Chance 1.2, wait 0, no tags, checks none | 7.1 |
| R28 | Off gives back what was read, not written-in numbers | `Necronoid_Horde`, originals 7.0 / 3; off | Chance 7.0, wait 3 | 7.1 |

## Only what the spec says

| ID | Rule | Given | Expected | Spec |
|---|---|---|---|---|
| R29 | Tags a raid already had are kept, and come back alone | `Wendigo_SilentRaid` whose originals carry and check the tag `Other`; on, then off with the same originals | On: `Other` and `Raid`, both carried and checked. Off: `Other` only | 7.1 |
| R30 | No other raid is touched | `RaidEnemy`, originals 7.4 / 0, no tags; on | Chance 7.4, wait 0, no tags, checks none | 4, 7.1 |
