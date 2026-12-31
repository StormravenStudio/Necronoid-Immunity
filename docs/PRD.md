# Necronoid Immunity: Product Requirements Document

**Status:** Approved by the owner on 2026-12-30, from the findings of an investigation. A playtest comes before any release.

## 1. Summary

A small mod with no code that lets colonists survive the Necronoid infection from The Army Of Fetid Corpses (Continued) without the vaccine. Immunity builds over time, as with flu, and tending keeps the patient alive until it's complete.

## 2. Why

The goal is an infection that can be survived without the vaccine. Fetid Corpses switches a patient's immunity gain off completely while they have it, so only the vaccine works. Another mod, Necro Infection Balance Patch, sets out to change that, but it left the switch off, and immunity stays at 0%. We reproduced this in the game with only those two mods.

## 3. Goals

- An infected colonist builds immunity, in bed or up and about.
- A colonist who is tended reasonably well survives without the vaccine.
- The infection stays dangerous: a patient nobody tends almost always dies. (By calculation, a super-immune colonist in a hospital bed can just make it.)
- It works the same with or without Necro Infection Balance Patch.
- The infection's description no longer says only a vaccine can cure it.

## 4. Non-goals

- No change to the vaccine: it still works as in Fetid Corpses.
- No change to how often Fetid Corpses' raids come in this version.
- Better tending doesn't make immunity itself rise faster. It only slows the infection.
- No options page and no code.

## 5. Platform and dependencies

| Item | Decision |
|---|---|
| RimWorld version | 1.7 only (studio policy) |
| Hard dependency | The Army Of Fetid Corpses (Continued), `zal.taofc` |
| Soft dependency | Loads after Necro Infection Balance Patch, `lavarius.necroinf.balance`, when it's present |
| Harmony | Not needed (no code) |
| DLC | None required |

## 6. The numbers

Severity is how far the infection has come. At 0.87 the parasites hatch and the patient dies.

The health tab shows severity as a share of the infection's "lethal severity". Fetid Corpses sets that to 1.5, so the parasites hatched at a displayed 58%. This mod sets it to 1, so what the health tab shows is the real severity and they hatch at 87%. As the infection grows day by day, hatching still comes first. One big hit from a fetid monster can take a badly infected colonist straight past 100%; they die of the infection itself, without parasites.

| | Fetid Corpses | This mod |
|---|---|---|
| Immunity gain while sick | switched off | on, 35% a day before the patient's own speed and luck |
| Infection grows, per day | 84% | 45% |
| Tending takes off, per day, at 100% quality | 53% | 85% |
| Lethal severity (what 100% on the health tab means) | 1.5 | 1 |

What the finished patch did in the game on 2026-12-31, with the patient in a hospital bed, with and without Necro Infection Balance Patch:

| Patient | Result |
|---|---|
| Steady 40% tending, infection at 30% to start | cured after 69 to 71 hours |
| The same, with the unluckiest immunity roll | cured after about 85 hours |
| Steady 20% tending, infection at 13% to start | cured after 78 to 81 hours |
| The same, with the unluckiest immunity roll | dies after 63 hours |
| Never tended, infection at 13% to start | dies after about 40 hours |

The final numbers depend on the playtest.

## 7. Other authors' work

Nothing is copied from either mod. This one changes Fetid Corpses' infection while the game loads. Two of the numbers (45% and 85%) are the same as in Necro Infection Balance Patch; the text is our own.

## 8. Risks

If Fetid Corpses changes this infection, the mod has to be checked again. See [connected-mods.md](connected-mods.md).
