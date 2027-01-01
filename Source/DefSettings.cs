using System.Collections.Generic;
using System.Reflection;
using RimWorld;
using Verse;

namespace NecronoidImmunity
{
    /// <summary>Puts the settings into the game's Defs. Safe to call again and again: every value is
    /// worked out from the originals, never from what the Def holds now.</summary>
    public static class DefSettings
    {
        private const string InfectionDefName = "Necronoid_InfectionOne";

        /// <summary>The raids as Fetid Corpses had them, read before this mod first changed them.</summary>
        private static readonly Dictionary<IncidentDef, RaidValues> Originals = new Dictionary<IncidentDef, RaidValues>();

        /// <summary>The infection's immunity gain at 100%, read before this mod first changed it.</summary>
        private static readonly Dictionary<HediffCompProperties_Immunizable, float> OriginalGains =
            new Dictionary<HediffCompProperties_Immunizable, float>();

        private static readonly HashSet<string> Warned = new HashSet<string>();

        /// <summary>The game works out once which incidents a Def's refireCheckTags point at.</summary>
        private static readonly FieldInfo RefireCache = typeof(IncidentDef).GetField(
            "cachedRefireCheckIncidents", BindingFlags.Instance | BindingFlags.NonPublic);

        public static void Apply()
        {
            NecronoidImmunitySettings settings = NecronoidImmunityMod.Settings;
            ApplyImmunitySpeed(settings.immunitySpeedPercent);
            ApplyRaids(settings.rarerSwarmRaids);
        }

        /// <summary>The game reads this figure every time it moves a patient's immunity on, so a change
        /// reaches colonists who are already infected.</summary>
        private static void ApplyImmunitySpeed(int percent)
        {
            HediffCompProperties_Immunizable immunizable = DefDatabase<HediffDef>
                .GetNamedSilentFail(InfectionDefName)?.CompProps<HediffCompProperties_Immunizable>();
            if (immunizable == null)
            {
                WarnOnce(InfectionDefName, "so the immunity speed setting does nothing");
                return;
            }

            if (!OriginalGains.TryGetValue(immunizable, out float original))
            {
                original = immunizable.immunityPerDaySick;
                OriginalGains.Add(immunizable, original);
            }

            immunizable.immunityPerDaySick = ImmunitySpeed.GainPerDay(original, percent);
        }

        private static void ApplyRaids(bool rarer)
        {
            foreach (string defName in SwarmRaids.DefNames)
            {
                IncidentDef def = DefDatabase<IncidentDef>.GetNamedSilentFail(defName);
                if (def == null)
                {
                    WarnOnce(defName, "so that raid is left alone");
                    continue;
                }

                if (!Originals.TryGetValue(def, out RaidValues original))
                {
                    original = new RaidValues
                    {
                        baseChance = def.baseChance,
                        minRefireDays = def.minRefireDays,
                        tags = def.tags,
                        refireCheckTags = def.refireCheckTags
                    };
                    Originals.Add(def, original);
                }

                RaidValues wanted = SwarmRaids.Wanted(defName, original, rarer);
                def.baseChance = wanted.baseChance;
                def.minRefireDays = wanted.minRefireDays;
                def.tags = wanted.tags;
                def.refireCheckTags = wanted.refireCheckTags;
            }

            ForgetRefireChecks();
        }

        /// <summary>Every incident's list, not only the five: any of them may check the tag we add.</summary>
        private static void ForgetRefireChecks()
        {
            if (RefireCache == null)
            {
                WarnOnce("IncidentDef.cachedRefireCheckIncidents", "so a changed raid switch needs a restart");
                return;
            }

            foreach (IncidentDef def in DefDatabase<IncidentDef>.AllDefsListForReading)
            {
                RefireCache.SetValue(def, null);
            }
        }

        private static void WarnOnce(string missing, string consequence)
        {
            if (Warned.Add(missing))
            {
                Log.Warning($"[Army of Fetid Corpses: Tweaks] {missing} was not found, {consequence}.");
            }
        }
    }

    /// <summary>Applies the saved settings once the Defs are loaded.</summary>
    [StaticConstructorOnStartup]
    internal static class ApplyAtStartup
    {
        static ApplyAtStartup() => DefSettings.Apply();
    }
}
