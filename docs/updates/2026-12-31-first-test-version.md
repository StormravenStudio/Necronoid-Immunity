# Necronoid Immunity: the first test version (2026-12-31)

## What we're building
A small mod so a colonist can survive the Necronoid infection without the vaccine. Immunity builds over time, as it does with flu, and tending keeps the patient alive until it's complete.

## What we tested today
In the game, with a patient in a hospital bed, both with and without Necro Infection Balance Patch:

| Patient | Result |
|---|---|
| Tended at 40%, infection at 30% to start | cured after about 3 days |
| Tended at only 20%, infection at 13% to start | cured after a little over 3 days |
| Never tended | dies after under 2 days |
| Given the vaccine | cured at once, as before |

With the slowest possible immunity (it varies from patient to patient), 40% tending still cures, in about three and a half days. 20% tending does not.

## Issues we found (and fixed)
- The other immunity mod left the infection's immunity gain switched off, so no patient ever gained any.
- The health tab showed the parasites hatching at different figures depending on the mods. The figure you see is now the real one: they hatch at 87%.

## Decisions you made today
- You'd like the swarm raids made rarer too. That isn't in this test version yet; it's waiting to be confirmed.

## Where this leaves Necronoid Immunity
The test version is ready to try. If you use Longer Days: from reading its code, it should not change how an infection turns out, but we haven't been able to test that in the game.
