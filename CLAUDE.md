# Necronoid Immunity

Studio rules come from `E:\RimWorldDev\CLAUDE.md` (loaded automatically). This file only adds facts about this mod.

- **Product docs:** `docs/PRD.md` (living), `docs/connected-mods.md`, `docs/updates/` (progress reports).
- **Version:** RimWorld 1.7 only. No `LoadFolders.xml`, no 1.6 folder.
- **Code:** XML patches for the infection, plus a small C# DLL for the two options (PRD section 7), built by `dotnet build` in `Source/`, which also copies the mod into the game's Mods folder. No Harmony in the mod.
- **Rule tests:** `dotnet run --project Tests/Rules -c Release`.
- **Pickle steps:** the options page steps are in `Pickle/Steps/` (build `Source/` first). The harness loads them too, so never register the same step there.
- **Hard dependency:** The Army Of Fetid Corpses (Continued), `zal.taofc`. Loads after it, and after `lavarius.necroinf.balance` when that's present.
- **It must work the same with and without `lavarius.necroinf.balance`:** set every number we depend on, never rely on that mod's values.
- **Tests:** the mod's own Pickle folder checks that it loads cleanly and shows the options page. The scenarios with a patient or the raids are in the studio's local test harness, because they need other authors' mods.
