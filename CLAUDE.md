# Necronoid Immunity

Studio rules come from `E:\RimWorldDev\CLAUDE.md` (loaded automatically). This file only adds facts about this mod.

- **Product docs:** `docs/PRD.md` (living), `docs/connected-mods.md`, `docs/updates/` (progress reports).
- **Version:** RimWorld 1.7 only. No `LoadFolders.xml`, no 1.6 folder.
- **No code:** XML patches only. No `Assemblies/`, no Harmony, no rule tests. The project in `Source/` only copies the mod into the game's Mods folder (`dotnet build`).
- **Hard dependency:** The Army Of Fetid Corpses (Continued), `zal.taofc`. Loads after it, and after `lavarius.necroinf.balance` when that's present.
- **It must work the same with and without `lavarius.necroinf.balance`:** set every number we depend on, never rely on that mod's values.
- **Tests:** the mod's own Pickle folder checks that it loads cleanly. The scenarios with a patient are in the studio's local test harness, because they need other authors' mods.
