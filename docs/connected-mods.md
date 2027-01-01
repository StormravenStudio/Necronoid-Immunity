# Connected mods: Army of Fetid Corpses: Tweaks

Every other mod this one touches: needs, supports, adds content for, or was checked against. One place to look when one of them updates or a player reports a clash. Public file: never say whose game a mod came from, and never copy another author's code here.

**Last checked:** 2027-01-01, with RimWorld 1.7

| Mod | Workshop | Needed? | What we rely on | Official? | Version checked | What was tested |
|---|---|---|---|---|---|---|
| The Army Of Fetid Corpses (Continued) (`zal.taofc`) | https://steamcommunity.com/sharedfiles/filedetails/?id=3597124120 | Required | HediffDef `Necronoid_InfectionOne`: its description, `lethalSeverity`, the `statFactors` in its stages, and `severityPerDayNotImmune`, `severityPerDayTended` and `immunityPerDaySick` in its comps. IncidentDefs `Necronoid_Horde`, `Necronoid_CenterDropRaid`, `HowlingSpiders_SilentRaid`, `Wendigo_SilentRaid` and `Chupacabras_SilentRaid`: their `baseChance`, `minRefireDays`, `tags` and `refireCheckTags` (see below) | No | 1.0.7, download of 2026-12-29 | Loads cleanly. Immunity builds in bed, tended or not, and up and about; a patient who is kept tended recovers, one who is tended once, poorly, late or never dies; the vaccine still cures at once. The raid changes and the two options. All passed on 2026-12-31 with growth at 0.60, in the local test harness with other authors' mods and in the mod's own folder |
| Necro Infection Balance Patch (`lavarius.necroinf.balance`) | https://steamcommunity.com/sharedfiles/filedetails/?id=3677497017 | Optional | Nothing. It replaces the same HediffDef with its own copy, and we change that copy too, so we load after it | No | Download of 2026-12-30, lists only 1.6 | All the harness scenarios with it on and with it off, with the same results |
| Contagion (`CheaterEater.Contagion`) | https://steamcommunity.com/sharedfiles/filedetails/?id=3739856426 | Optional, for the contagious option | Its `Contagion.TransmissionProfile` extension on HediffDef `Necronoid_InfectionOne`, with `Contagion.Vector_Proximity` and `Contagion.Vector_Social` and their fields | It uses this extension for another author's diseases itself; no written promise to other mods found | 1.04, download of 2026-12-31 | A trial description on 2027-01-01: spreading, masks, the vaccine, recovering, a monster's hit, animals, and switching it off mid-outbreak. Results in PRD section 7.3. The built option on 2027-01-01: off, on, and on with Contagion removed; spreading to a person and an animal, masks and a sealed helmet, recovering, a monster's hit and the vaccine |
| Longer Days (`concrete.longerdays`) | https://steamcommunity.com/sharedfiles/filedetails/?id=3816845390 | No | Nothing. It changes how long a day is, and keeps severity and immunity the same per day | No | 1.3, lists only 1.6 | Not tested in the game: it did not load in the test setup. Checked by reading its code only |

- **What we rely on:** the exact things that would break us if they changed: Def names, public classes and methods, a setting, a texture path.
- **Official?** "Yes" when the author offers it for other mods (a public API, a documented Def), "No" when we found it by reading their mod and it could change without notice.
- **What was tested:** the scenario or the look, in a few words, or "Not tested" and why.

## The five swarm raids
With the rarer swarm raids option on (the default), each raid gets the `baseChance` and `minRefireDays` of PRD section 7.1, and the `Raid` tag is added to its `tags` and `refireCheckTags`. With it off, all four fields hold what they held when the game started.

**To watch:** we change only `baseChance`, not `baseChanceWithRoyalty`. None of the five sets it in Fetid Corpses for 1.7. If an update gives one of them that value, the game would use it instead of ours when Royalty is active.

## If one of them changes
- **Fetid Corpses renames or removes one of the five raids:** the game logs one warning for it, and that raid is left alone.
- **Fetid Corpses renames or rebuilds the infection:** the game logs a patch error for this mod at startup, and the infection goes back to needing the vaccine, wholly or partly. We update the patch.
- **Fetid Corpses makes the infection survivable itself:** this mod isn't needed any more.

## Known clashes
None known. Necro Infection Balance Patch can stay on or be removed; this mod sets the same numbers either way.
