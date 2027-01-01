using Verse;

namespace NecronoidImmunity
{
    public class NecronoidImmunitySettings : ModSettings
    {
        public bool rarerSwarmRaids = true;
        public int immunitySpeedPercent = ImmunitySpeed.DefaultPercent;

        /// <summary>Read while the game loads, so a change needs a restart.</summary>
        public bool contagious;

        public void ResetToDefaults()
        {
            contagious = false;
            rarerSwarmRaids = true;
            immunitySpeedPercent = ImmunitySpeed.DefaultPercent;
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref rarerSwarmRaids, "rarerSwarmRaids", true);
            Scribe_Values.Look(ref immunitySpeedPercent, "immunitySpeedPercent", ImmunitySpeed.DefaultPercent);
            Scribe_Values.Look(ref contagious, "contagious", false);
            if (Scribe.mode == LoadSaveMode.LoadingVars)
            {
                immunitySpeedPercent = ImmunitySpeed.ClampPercent(immunitySpeedPercent);
            }
        }
    }
}
