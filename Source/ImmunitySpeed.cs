using System;

namespace NecronoidImmunity
{
    /// <summary>The immunity speed slider (PRD 7.2), as plain values.</summary>
    public static class ImmunitySpeed
    {
        public const int MinPercent = 50;
        public const int MaxPercent = 200;
        public const int StepPercent = 10;
        public const int DefaultPercent = 100;

        /// <summary>Immunity gain per day at 100%, the figure of PRD section 6 and of the XML patch.</summary>
        public const float BaseGainPerDay = 0.35f;

        /// <summary>A slider position as a setting: within 50-200%, on the nearest step of 10.</summary>
        public static int ClampPercent(float percent)
        {
            float clamped = Math.Max(MinPercent, Math.Min(MaxPercent, percent));
            return (int)Math.Round(clamped / StepPercent, MidpointRounding.AwayFromZero) * StepPercent;
        }

        /// <summary>Immunity gain per day while sick for a slider position.</summary>
        public static float GainPerDay(float percent) => BaseGainPerDay * ClampPercent(percent) / 100f;
    }
}
