using System.Xml;
using Verse;

namespace NecronoidImmunity
{
    /// <summary>The contagious option (PRD section 7.3). Contagion does the spreading; this mod only
    /// decides, while the game loads, whether to describe the infection to it.</summary>
    public static class Contagious
    {
        private const string ContagionPackageId = "CheaterEater.Contagion";

        public static bool ContagionActive => ModsConfig.IsActive(ContagionPackageId);

        /// <summary>Whether the description for Contagion is added.</summary>
        public static bool Added(bool optionOn, bool contagionActive) => optionOn && contagionActive;
    }

    /// <summary>Used in Patches/: applies the operation inside it only when the description is wanted,
    /// and otherwise succeeds without changing anything. The game makes the mod classes, and so reads
    /// the settings, before it applies patches.</summary>
    public class PatchOperationContagious : PatchOperation
    {
        /// <summary>Filled from the patch file.</summary>
        private PatchOperation operation = null;

        protected override bool ApplyWorker(XmlDocument xml)
        {
            if (!Contagious.Added(NecronoidImmunityMod.Settings.contagious, Contagious.ContagionActive))
            {
                return true;
            }

            return operation.Apply(xml);
        }
    }
}
