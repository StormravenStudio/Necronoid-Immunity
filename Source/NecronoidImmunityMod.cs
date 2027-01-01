using UnityEngine;
using Verse;

namespace NecronoidImmunity
{
    /// <summary>Loads the settings and draws the options page (PRD section 7).</summary>
    public class NecronoidImmunityMod : Mod
    {
        private const float SliderHeight = 30f;

        /// <summary>The contagious option as the game's patches saw it.</summary>
        private readonly bool contagiousAtStart;

        public NecronoidImmunityMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<NecronoidImmunitySettings>();
            contagiousAtStart = Settings.contagious;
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

            listing.GapLine();

            ContagiousOption(listing);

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

        /// <summary>Without Contagion the box is greyed out and shows unticked; the saved value is
        /// kept for when Contagion is back.</summary>
        private void ContagiousOption(Listing_Standard listing)
        {
            bool available = Contagious.ContagionActive;
            bool ticked = available && Settings.contagious;

            GUI.color = available ? Color.white : Color.gray;
            Widgets.CheckboxLabeled(listing.GetRect(Text.LineHeight), "NI_Contagious".Translate(), ref ticked,
                disabled: !available);
            GUI.color = Color.white;
            listing.Gap(listing.verticalSpacing);

            if (available)
            {
                Settings.contagious = ticked;
            }

            Explanation(listing, "NI_ContagiousExplanation".Translate());
            if (!available)
            {
                listing.Label("NI_ContagiousNeedsContagion".Translate());
            }
            else if (Settings.contagious != contagiousAtStart)
            {
                listing.Label("NI_ContagiousRestart".Translate());
            }
        }

        private static void Explanation(Listing_Standard listing, string text)
        {
            GUI.color = Color.gray;
            listing.Label(text);
            GUI.color = Color.white;
        }
    }
}
