using Verse;

namespace NecronoidImmunity
{
    public class NecronoidImmunitySettings : ModSettings
    {
        public bool rarerSwarmRaids = true;
        public int immunitySpeedPercent = ImmunitySpeed.DefaultPercent;

        public void ResetToDefaults()
        {
            rarerSwarmRaids = true;
            immunitySpeedPercent = ImmunitySpeed.DefaultPercent;
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref rarerSwarmRaids, "rarerSwarmRaids", true);
            Scribe_Values.Look(ref immunitySpeedPercent, "immunitySpeedPercent", ImmunitySpeed.DefaultPercent);
            if (Scribe.mode == LoadSaveMode.LoadingVars)
            {
                immunitySpeedPercent = ImmunitySpeed.ClampPercent(immunitySpeedPercent);
            }
        }
    }
}
