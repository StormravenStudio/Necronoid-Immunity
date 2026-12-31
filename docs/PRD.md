# Necronoid Immunity: Product Requirements Document

**Status:** Approved by the owner on 2026-12-30, from the findings of an investigation the customer asked for. The customer sees the plan and tests the result before any release.

## 1. Summary

A small mod with no code that lets colonists survive the Necronoid infection from The Army Of Fetid Corpses (Continued) without the vaccine. Immunity builds over time, as with flu, and tending keeps the patient alive until it's complete.

## 2. Why

The customer wants the infection to be survivable without the vaccine. Fetid Corpses switches a patient's immunity gain off completely while they have it, so only the vaccine works. Another mod, Necro Infection Balance Patch, sets out to change that, but it left the switch off, and immunity stays at 0%. We reproduced this in the game with only those two mods.

## 3. Goals

- An infected colonist builds immunity, in bed or up and about.
- A colonist who is tended reasonably well survives without the vaccine.
- The infection stays dangerous: a patient nobody tends dies.
- It works the same with or without Necro Infection Balance Patch.
- The infection's description no longer says only a vaccine can cure it.

## 4. Non-goals

- No change to the vaccine: it still works as in Fetid Corpses.
- No change to how often Fetid Corpses' raids come. The customer has been asked whether she wants that; it isn't part of this version.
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

Severity is how far the infection has come. At 87% the parasites hatch and the patient dies.

| | Fetid Corpses | This mod |
|---|---|---|
| Immunity gain while sick | switched off | on, 35% a day before the patient's own speed and luck |
| Infection grows, per day | 84% | 45% |
| Tending takes off, per day, at 100% quality | 53% | 85% |

What a trial version did in the game, with the patient in a hospital bed:

| Patient | Result |
|---|---|
| Steady 40% tending, infection at 30% to start | cured after 61 hours |
| The same, with the unluckiest immunity roll | cured after 84 hours |
| Steady 20% tending, infection at 13% to start | cured after 68 hours |
| The same, with the unluckiest immunity roll | dies after 63 hours |
| Never tended, infection at 13% to start | dies after about 40 hours |

The final numbers depend on the customer's playtest.

## 7. Other authors' work

Nothing is copied from either mod. This one changes Fetid Corpses' infection while the game loads. Two of the numbers (45% and 85%) are the same as in Necro Infection Balance Patch; the text is our own.

## 8. Risks

If Fetid Corpses changes this infection, the mod has to be checked again. See [connected-mods.md](connected-mods.md).
