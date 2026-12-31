# Tasks: the two options (C1, C2)

The design is in [PRD.md](PRD.md), section 7. One build phase.

- [x] T1 Add the C# project that builds `Assemblies/` (RimWorld 1.7, no Harmony), keeping the copy into the game's Mods folder.
- [x] T2 The rules as methods that take plain values: the immunity gain for a slider position (clamped to 50-200%, steps of 10%), and each raid's chance, wait and shared tag with the switch on or off.
- [x] T3 `Tests/Rules` for T2, from `Tests/Rules/cases.md`.
- [x] T4 Settings and options page (two settings, a short explanation of each), all text in Keyed.
- [x] T5 Apply the settings to the Defs: keep the original values from startup, apply at startup and when settings change. Skip a missing Def with one warning.
- [x] T6 Update `README.md`, the `About.xml` description, `CHANGELOG.md`, `docs/connected-mods.md` (the five IncidentDefs and the fields we change) and `CLAUDE.md` (the mod now has code and rule tests).
