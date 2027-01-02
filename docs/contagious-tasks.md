# Tasks: the contagious option (C3)

The design and what was checked in the game are in [PRD.md](PRD.md), section 7.3.

## Phase 1: the option

- [x] T1 Setting `contagious`, off by default, saved with the others and covered by `ResetToDefaults`.
- [x] T2 A patch operation of our own in the DLL that applies the operation inside it only when the setting is on and `CheaterEater.Contagion` is active, and otherwise counts as successful without changing anything. The game makes the mod's settings before it applies patches, so the setting can be read there; confirm it in the game.
- [x] T3 `Patches/Contagious.xml`: the description for Contagion inside T2's operation, with the suggested numbers of PRD 7.3. Skip it if the infection already has one, in case Contagion adds its own. No seeders.
- [x] T4 Options page: a checkbox with a short explanation. Greyed out, with "needs the Contagion mod", when Contagion isn't active. A line saying a restart is needed while the setting differs from what the game started with. All text in Keyed.
- [x] T5 `About.xml` (load after Contagion, description), `README.md`, `CHANGELOG.md`, `CLAUDE.md` and `docs/connected-mods.md`.

## Phase 2: tests

- [x] T6 The mod's own tests: loads cleanly and shows the options page without Contagion, with the option greyed out.
- [x] T7 Harness, with Contagion, option off: the infection has no description for Contagion, and nobody in a closed room with an ill person catches it in a day.
- [x] T8 Harness, with Contagion, option on (needs a restart, so a run of its own with a prepared options file): the description is there with the PRD's numbers; someone close to an ill person catches it; a person who recovered can't catch it but a monster's hit infects them; the vaccine cures; an animal can catch it.
- [x] T9 Harness, without Contagion, option on in the options file: no errors at startup.
- [x] T10 Every existing scenario again, with Contagion and the option off.

Passed on 2027-01-01: 37 rule cases; the mod's own 11 scenarios without Contagion, and its load and look scenarios with it; in the local harness 9 with the option on, 5 with it off, 2 with Contagion removed, and the 21 earlier ones with Contagion, with the balance patch and without either. Look check: the option's five page states all read correctly.

## Phase 3: numbers

- [x] T11 The customer's answer (2027-01-02): use the suggested values. `Patches/Contagious.xml` and the tests already have them; PRD 7.3 updated.
