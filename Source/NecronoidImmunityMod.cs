using UnityEngine;
using Verse;

namespace NecronoidImmunity
{
    /// <summary>Loads the settings and draws the options page (PRD section 7).</summary>
    public class NecronoidImmunityMod : Mod
    {
        private const float SliderHeight = 30f;

        public NecronoidImmunityMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<NecronoidImmunitySettings>();
        }

        /// <summary>The settings in use.</summary>
        public static NecronoidImmunitySettings Settings { get; private set; }

        public override string SettingsCategory() => "NI_Title".Translate();

        public override void DoSettingsWindowContents(Rect inRect)
        {
            bool raidsBefore = Settings.rarerSwarmRaids;
            int speedBefore = Settings.immunitySpeedPercent;

            var listing = new Listing_Standard();
            listing.Begin(inRect);

            listing.CheckboxLabeled("NI_RarerRaids".Translate(), ref Settings.rarerSwarmRaids);
            Explanation(listing, "NI_RarerRaidsExplanation".Translate());

            listing.GapLine();

            listing.Label("NI_ImmunitySpeed".Translate(Settings.immunitySpeedPercent));
            float slid = Widgets.HorizontalSlider(listing.GetRect(SliderHeight), Settings.immunitySpeedPercent,
                ImmunitySpeed.MinPercent, ImmunitySpeed.MaxPercent, middleAlignment: true,
                roundTo: ImmunitySpeed.StepPercent);
            Settings.immunitySpeedPercent = ImmunitySpeed.ClampPercent(slid);
            Explanation(listing, "NI_ImmunitySpeedExplanation".Translate());

            listing.End();

            if (Settings.rarerSwarmRaids != raidsBefore || Settings.immunitySpeedPercent != speedBefore)
            {
                DefSettings.Apply();
            }
        }

        public override void WriteSettings()
        {
            base.WriteSettings();
            DefSettings.Apply();
        }

        private static void Explanation(Listing_Standard listing, string text)
        {
            GUI.color = Color.gray;
            listing.Label(text);
            GUI.color = Color.white;
        }
    }
}
