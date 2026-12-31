# Necronoid Immunity: a harder infection and two options (2026-12-31)

## What we're building
A small mod so a colonist can survive the Necronoid infection without the vaccine. You found the first test version too easy, so this one is harder. It also has the two options you asked for.

## What we tested today
In the game, with a patient in a hospital bed, both with and without Necro Infection Balance Patch. Except for the late case, each infection started at 1%:

| Patient | Result |
|---|---|
| Never tended, even with the best luck | dies after about a day and a half |
| One 56% tend, then nothing | dies after a little under 2 days |
| Kept tended at 42% (a skill 5 doctor's average with herbal medicine) | cured after a little under 3 days |
| The same, with the worst luck | cured after about three and a half days |
| Kept tended at 42%, but the infection was already at 40% | dies after a little under 2 days |
| Kept tended at only 20% | dies after 2 days |
| Given the vaccine | cured at once, as before |

"Luck" is how fast a patient builds immunity; the game varies it from one infection to the next. Every tend in these tests had the same quality. In your game each one can come out up to 25 points better or worse.

The options, under Options, Mod settings, Necronoid Immunity:
- **Rarer swarm raids**, on to start with. Turn it off to get the original raids back.
- **Immunity speed**, from 50% to 200%. It also works on colonists who are already infected.

## Issues we found (and fixed)
- In the first version, any tend above 53% shrank the infection by itself. That's why one tend could cure a colonist. The infection now grows faster, and tending has to average above 71% to do that. Herbal medicine can't go over 70%.
- Your tend quality looks normal for the unmodded game. A skill 5 doctor with herbal medicine averages 42%, and each tend can land anywhere from 17% to 67%. The 20% you remember fits tending without any medicine.

## Decisions you made today
- One tend only buys time. Getting through takes several tends over 2 to 3 days, even when the infection is caught early.
- An average medic with herbal medicine can do it. With no tending, the colonist dies.
- Preach Health and Immunity Tea help, but don't replace a doctor. We worked this one out on paper and haven't tested it in the game: with both, one good early tend is about a coin flip.

## Where this leaves Necronoid Immunity
The harder infection and both options are in the next test version. A good doctor with better medicine than herbal can still clear an infection quickly. We left that in as a fair reward; tell us if you'd rather not have it.
