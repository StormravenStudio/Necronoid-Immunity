# Connected mods: Necronoid Immunity

Every other mod this one touches: needs, supports, adds content for, or was checked against. One place to look when one of them updates or a player reports a clash. Public file: never say whose game a mod came from, and never copy another author's code here.

**Last checked:** 2026-12-31, with RimWorld 1.7

| Mod | Workshop | Needed? | What we rely on | Official? | Version checked | What was tested |
|---|---|---|---|---|---|---|
| The Army Of Fetid Corpses (Continued) (`zal.taofc`) | https://steamcommunity.com/sharedfiles/filedetails/?id=3597124120 | Required | HediffDef `Necronoid_InfectionOne`: its description, `lethalSeverity`, the `statFactors` in its stages, and `severityPerDayNotImmune`, `severityPerDayTended` and `immunityPerDaySick` in its comps | No | 1.0.7, download of 2026-12-29 | Loads cleanly. Immunity builds in bed, tended or not, and up and about; tended patients recover, an untended one dies; the vaccine still cures at once |
| Necro Infection Balance Patch (`lavarius.necroinf.balance`) | https://steamcommunity.com/sharedfiles/filedetails/?id=3677497017 | Optional | Nothing. It replaces the same HediffDef with its own copy, and we change that copy too, so we load after it | No | Download of 2026-12-30, lists only 1.6 | The same tests with it on, with the same results |
| Longer Days (`concrete.longerdays`) | https://steamcommunity.com/sharedfiles/filedetails/?id=3816845390 | No | Nothing. It changes how long a day is, and keeps severity and immunity the same per day | No | 1.3, lists only 1.6 | Not tested in the game: it did not load in the test setup. Checked by reading its code only |

- **What we rely on:** the exact things that would break us if they changed: Def names, public classes and methods, a setting, a texture path.
- **Official?** "Yes" when the author offers it for other mods (a public API, a documented Def), "No" when we found it by reading their mod and it could change without notice.
- **What was tested:** the scenario or the look, in a few words, or "Not tested" and why.

## If one of them changes
- **Fetid Corpses renames or rebuilds the infection:** the game logs a patch error for this mod at startup, and the infection goes back to needing the vaccine, wholly or partly. We update the patch.
- **Fetid Corpses makes the infection survivable itself:** this mod isn't needed any more.

## Known clashes
None known. Necro Infection Balance Patch can stay on or be removed; this mod sets the same numbers either way.
