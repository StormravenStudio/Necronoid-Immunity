# Necronoid Immunity: Product Requirements Document

**Status:** Approved by the owner on 2026-12-30, from the findings of an investigation. A playtest comes before any release. The two options in section 7 were added on 2026-12-31 (change requests C1 and C2, approved by the owner); they are built and going through testing before the next test version. On 2027-01-01, after a playtest, the immunity speed slider was widened to 20% to 200% and its default lowered from 100% to 50%.

## 1. Summary

A small mod that lets colonists survive the Necronoid infection from The Army Of Fetid Corpses (Continued) without the vaccine. Immunity builds over time, as with flu, and tending keeps the patient alive until it's complete. It can also make the Fetid Corpses swarm raids rarer, and both things can be adjusted on its options page.

## 2. Why

The goal is an infection that can be survived without the vaccine. Fetid Corpses switches a patient's immunity gain off completely while they have it, so only the vaccine works. Another mod, Necro Infection Balance Patch, sets out to change that, but it left the switch off, and immunity stays at 0%. We reproduced this in the game with only those two mods.

## 3. Goals

- An infected colonist builds immunity, in bed or up and about.
- A colonist can be brought through without the vaccine, but only by good tending kept up for 4 days or more. At the default, an average doctor (Medical skill 5) with herbal medicine (42% tends) loses the patient; tends averaging around 50% or better are just enough. One tend only buys time, even when the infection is caught early.
- The infection stays dangerous: a patient nobody tends dies. (By calculation, at the default settings even a super-immune colonist in a hospital bed does.)
- What speeds up immunity, such as a good bed or a moral guide's Preach Health, improves the odds but doesn't replace a doctor.
- It works the same with or without Necro Infection Balance Patch.
- The infection's description no longer says only a vaccine can cure it.
- The five swarm raids come less often, with a switch to get the original raids back.
- The player can set how fast immunity builds.

## 4. Non-goals

- No change to the vaccine: it still works as in Fetid Corpses.
- No change to what the swarm raids bring, and no change to the game's normal raids.
- No change to Fetid Corpses' other events (ships, flesh pits, fallout) or to its scenario that sends a horde every 7 days.
- Better tending doesn't make immunity itself rise faster. It only slows the infection.
- No Harmony.

## 5. Platform and dependencies

| Item | Decision |
|---|---|
| RimWorld version | 1.7 only (studio policy) |
| Hard dependency | The Army Of Fetid Corpses (Continued), `zal.taofc` |
| Soft dependency | Loads after Necro Infection Balance Patch, `lavarius.necroinf.balance`, when it's present |
| Harmony | Not needed |
| Code | The options page and applying its two settings to the Defs. The infection changes stay XML |
| DLC | None required |

## 6. The numbers

Severity is how far the infection has come. At 0.87 the parasites hatch and the patient dies.

The health tab shows severity as a share of the infection's "lethal severity". Fetid Corpses sets that to 1.5, so the parasites hatched at a displayed 58%. This mod sets it to 1, so what the health tab shows is the real severity and they hatch at 87%. As the infection grows day by day, hatching still comes first. One big hit from a fetid monster can take a badly infected colonist straight past 100%; they die of the infection itself, without parasites.

| | Fetid Corpses | This mod |
|---|---|---|
| Immunity gain while sick | switched off | on, 17.5% a day at the default setting (35% at 100%, section 7.2), before the patient's own speed and luck |
| Infection grows, per day | 84% | 60% |
| Tending takes off, per day, at 100% quality | 53% | 85% |
| Lethal severity (what 100% on the health tab means) | 1.5 | 1 |

Growth was 45% in the first test version. That was too easy: any tend above 53% quality shrank the infection, so one tend cured a case caught early (with immunity at the 100% setting, then the default). At 60%, tending alone has to average above 71%, and herbal medicine can't go over 70%. Better medicine with a good doctor still can.

At the default setting immunity is half as fast as at 100%, so tending has to be better: the patient has to be held for 4 days or more.

"Average tending" is 42%: Medical skill 5 gives 70%, times herbal medicine's 60%. Each real tend lands up to 25 points above or below, and lasts 15 hours.

What to expect at the default setting (50%), with the patient in a hospital bed and every tend held at the same quality. "Luck" is the game's own 0.8 to 1.2 on each patient's immunity. The times are calculated with our checked formulas. The outcomes in the rows with a hospital bed, best, average or worst luck, were checked in the game on 2027-01-01, with and without Necro Infection Balance Patch:

| Patient | Infection at the start | Luck | Result |
|---|---|---|---|
| Never tended | 1% | any | dies after about 35 hours |
| One 56% tend, then nothing | 1% | average | dies after about 47 hours |
| Kept tended at 42% | 1% | average | dies after about 85 hours |
| Kept tended at 56% | 1% | average | cured after about 125 hours |
| Kept tended at 62% | 1% | worst | cured after about 150 hours |
| Kept tended at 42% | 40% (caught late) | average | dies after about 46 hours |
| Kept tended at only 20% | 1% | average | dies after about 48 hours |

The final numbers depend on the playtest.

## 7. Options

Under Options, Mod settings, Necronoid Immunity. A change applies at once, without restarting.

### 7.1 Rarer swarm raids (on/off, on by default)

| Raid | Original chance / wait | With the option on |
|---|---|---|
| `Necronoid_Horde` | 5.0 / 1 day | 1.5 / 8 days |
| `Necronoid_CenterDropRaid` | 5.0 / 1 day | 1.5 / 8 days |
| `HowlingSpiders_SilentRaid` | 5.0 / none | 1.0 / 8 days |
| `Wendigo_SilentRaid` | 2.0 / none | 0.8 / 10 days |
| `Chupacabras_SilentRaid` | 1.2 / none | 0.5 / 10 days |

"Chance" is the weight the storyteller gives the raid against its other events. "Wait" is the shortest time before the same raid can come again.

With the option on, the five also share the `Raid` tag, so none of them comes while another of the five is within its wait. A raid waits its own number of days after any of the five.

The other mod's page also says these raids won't come during a normal raid's cooldown. In the game, normal raids don't carry that tag, so the tag alone doesn't do that. We leave normal raids out: counting them would make swarm raids wait 8 to 10 days after every normal raid, and they would hardly come at all (question 3 for the customer).

Off puts every value back to Fetid Corpses' own. The originals are read from the game when it starts, not written into our code.

### 7.2 Immunity speed (slider, 20% to 200%, in steps of 10%, 50% by default)

It multiplies the immunity gain in section 6 (35% a day at 100%, so 17.5% at the default). It applies to colonists who are already infected. The page says (all by calculation):

- 50% is the normal setting: only good tending saves a colonist, and an average doctor with herbal medicine is often not enough. Preach Health and Immunity Tea help.
- From about 140% even an untended colonist can survive with luck.
- At 20% it takes a very good doctor, better medicine or the vaccine.

At release, the mod page should explain how deadly the normal setting is, what helps (good tending, Preach Health, Immunity Tea) and what the slider does down to 20%.

## 8. Other authors' work

Nothing is copied from either mod. This one changes Fetid Corpses' infection while the game loads, and its swarm raid numbers while the game runs. One of the infection numbers (tending, 85%) and the raid numbers with the option on are the same as on Necro Infection Balance Patch's page; the text is our own.

## 9. Risks

If Fetid Corpses changes this infection or these raids, the mod has to be checked again. A raid that's gone is skipped with one warning in the log. See [connected-mods.md](connected-mods.md).
