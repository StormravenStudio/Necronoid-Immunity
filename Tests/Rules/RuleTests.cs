using System.Collections.Generic;
using NecronoidImmunity;

namespace RuleTests
{
    public static class Cases
    {
        private const double Tolerance = 0.0001;

        // Settings and immunity speed

        [Case("R1")]
        static void Defaults()
        {
            var settings = new NecronoidImmunitySettings();
            Check.True(settings.rarerSwarmRaids, "rarer swarm raids should be on");
            Check.Equal(50, settings.immunitySpeedPercent, "immunity speed");
        }

        [Case("R2")]
        static void GainAtDefault() => Speed(50, 50, 0.175);

        [Case("R3")]
        static void LowestSetting() => Speed(20, 20, 0.07);

        [Case("R4")]
        static void HighestSetting() => Speed(200, 200, 0.70);

        [Case("R5")]
        static void SettingInBetween() => Speed(150, 150, 0.525);

        [Case("R6")]
        static void OneStepAboveFull() => Speed(110, 110, 0.385);

        [Case("R7")]
        static void JustUnderLowest() => Speed(19, 20, 0.07);

        [Case("R8")]
        static void Zero() => Speed(0, 20, 0.07);

        [Case("R9")]
        static void Negative() => Speed(-100, 20, 0.07);

        [Case("R10")]
        static void JustOverHighest() => Speed(201, 200, 0.70);

        [Case("R11")]
        static void FarOverHighest() => Speed(1000, 200, 0.70);

        [Case("R12")]
        static void StepDown() => Speed(54, 50, 0.175);

        [Case("R13")]
        static void StepUp() => Speed(56, 60, 0.21);

        [Case("R14")]
        static void StepJustAboveFull() => Speed(104, 100, 0.35);

        [Case("R15")]
        static void StepUpPastFull() => Speed(106, 110, 0.385);

        [Case("R16")]
        static void StepUpToHighest() => Speed(196, 200, 0.70);

        [Case("R31")]
        static void FullGain() => Speed(100, 100, 0.35);

        // The contagious option

        [Case("R32")]
        static void ContagiousOffByDefault() =>
            Check.True(!new NecronoidImmunitySettings().contagious, "contagious should be off");

        [Case("R33")]
        static void ResetTurnsContagiousOff()
        {
            var settings = new NecronoidImmunitySettings { contagious = true };
            settings.ResetToDefaults();
            Check.True(!settings.contagious, "contagious should be off after reset");
        }

        [Case("R34")]
        static void OnWithContagion() => Check.True(Contagious.Added(true, true), "should be added");

        [Case("R35")]
        static void OnWithoutContagion() => Check.True(!Contagious.Added(true, false), "should not be added");

        [Case("R36")]
        static void OffWithContagion() => Check.True(!Contagious.Added(false, true), "should not be added");

        [Case("R37")]
        static void OffWithoutContagion() => Check.True(!Contagious.Added(false, false), "should not be added");

        // Swarm raids, switch on

        [Case("R17")]
        static void HordeOn() => On("Necronoid_Horde", 5f, 1f, 1.5, 8);

        [Case("R18")]
        static void CenterDropOn() => On("Necronoid_CenterDropRaid", 5f, 1f, 1.5, 8);

        [Case("R19")]
        static void HowlingSpidersOn() => On("HowlingSpiders_SilentRaid", 5f, 0f, 1.0, 8);

        [Case("R20")]
        static void WendigoOn() => On("Wendigo_SilentRaid", 2f, 0f, 0.8, 10);

        [Case("R21")]
        static void ChupacabrasOn() => On("Chupacabras_SilentRaid", 1.2f, 0f, 0.5, 10);

        [Case("R22")]
        static void OnWhateverTheOriginals()
        {
            RaidValues raid = SwarmRaids.Wanted("Necronoid_Horde", Original(7f, 3f), true);
            Numbers(raid, 1.5, 8);
        }

        // Swarm raids, switch off

        [Case("R23")]
        static void HordeOff() => Off("Necronoid_Horde", 5f, 1f);

        [Case("R24")]
        static void CenterDropOff() => Off("Necronoid_CenterDropRaid", 5f, 1f);

        [Case("R25")]
        static void HowlingSpidersOff() => Off("HowlingSpiders_SilentRaid", 5f, 0f);

        [Case("R26")]
        static void WendigoOff() => Off("Wendigo_SilentRaid", 2f, 0f);

        [Case("R27")]
        static void ChupacabrasOff() => Off("Chupacabras_SilentRaid", 1.2f, 0f);

        [Case("R28")]
        static void OffGivesBackWhatWasRead()
        {
            RaidValues raid = SwarmRaids.Wanted("Necronoid_Horde", Original(7f, 3f), false);
            Numbers(raid, 7.0, 3);
        }

        // Only what the spec says

        [Case("R29")]
        static void ExistingTagsKept()
        {
            RaidValues original = Original(2f, 0f);
            original.tags = new List<string> { "Other" };
            original.refireCheckTags = new List<string> { "Other" };

            RaidValues on = SwarmRaids.Wanted("Wendigo_SilentRaid", original, true);
            Tags(on.tags, "on, carried", "Other", "Raid");
            Tags(on.refireCheckTags, "on, checked", "Other", "Raid");

            RaidValues off = SwarmRaids.Wanted("Wendigo_SilentRaid", original, false);
            Tags(off.tags, "off, carried", "Other");
            Tags(off.refireCheckTags, "off, checked", "Other");
        }

        [Case("R30")]
        static void NoOtherRaidTouched()
        {
            RaidValues raid = SwarmRaids.Wanted("RaidEnemy", Original(7.4f, 0f), true);
            Numbers(raid, 7.4, 0);
            Tags(raid.tags, "carried");
            Tags(raid.refireCheckTags, "checked");
        }

        private static void Speed(float slider, int percent, double gain)
        {
            Check.Equal(percent, ImmunitySpeed.ClampPercent(slider), "setting");
            Check.Near(gain, ImmunitySpeed.GainPerDay(0.35f, slider), Tolerance, "gain per day");
        }

        private static RaidValues Original(float chance, float wait) =>
            new RaidValues { baseChance = chance, minRefireDays = wait };

        private static void On(string defName, float chance, float wait, double newChance, double newWait)
        {
            RaidValues raid = SwarmRaids.Wanted(defName, Original(chance, wait), true);
            Numbers(raid, newChance, newWait);
            Tags(raid.tags, "carried", "Raid");
            Tags(raid.refireCheckTags, "checked", "Raid");
        }

        private static void Off(string defName, float chance, float wait)
        {
            RaidValues raid = SwarmRaids.Wanted(defName, Original(chance, wait), false);
            Numbers(raid, chance, wait);
            Tags(raid.tags, "carried");
            Tags(raid.refireCheckTags, "checked");
        }

        private static void Numbers(RaidValues raid, double chance, double wait)
        {
            Check.Near(chance, raid.baseChance, Tolerance, "chance");
            Check.Near(wait, raid.minRefireDays, Tolerance, "wait");
        }

        /// <summary>Exactly these tags, each once, in any order; null counts as none.</summary>
        private static void Tags(List<string> actual, string what, params string[] expected)
        {
            var sorted = new List<string>(actual ?? new List<string>());
            sorted.Sort(System.StringComparer.Ordinal);
            Check.Equal(string.Join(",", expected), string.Join(",", sorted), "tags " + what);
        }
    }
}
