using System.Collections.Generic;

namespace NecronoidImmunity
{
    /// <summary>The fields of one raid's IncidentDef that the mod changes.</summary>
    public sealed class RaidValues
    {
        public float baseChance;
        public float minRefireDays;

        /// <summary>Null when the Def has no tags.</summary>
        public List<string> tags;

        /// <summary>Null when the Def checks no tags.</summary>
        public List<string> refireCheckTags;
    }

    /// <summary>The rarer swarm raids switch (PRD 7.1), as plain values.</summary>
    public static class SwarmRaids
    {
        public const string SharedTag = "Raid";

        private readonly struct Rarer
        {
            public readonly float chance;
            public readonly float wait;

            public Rarer(float chance, float wait)
            {
                this.chance = chance;
                this.wait = wait;
            }
        }

        private static readonly Dictionary<string, Rarer> Table = new Dictionary<string, Rarer>
        {
            { "Necronoid_Horde", new Rarer(1.5f, 8f) },
            { "Necronoid_CenterDropRaid", new Rarer(1.5f, 8f) },
            { "HowlingSpiders_SilentRaid", new Rarer(1.0f, 8f) },
            { "Wendigo_SilentRaid", new Rarer(0.8f, 10f) },
            { "Chupacabras_SilentRaid", new Rarer(0.5f, 10f) }
        };

        /// <summary>The defNames of the swarm raids.</summary>
        public static IEnumerable<string> DefNames => Table.Keys;

        /// <summary>What a raid's Def should hold, given what it held at startup. Always new lists, so
        /// the originals are never changed. Any other incident keeps its originals.</summary>
        public static RaidValues Wanted(string defName, RaidValues original, bool rarer)
        {
            var wanted = new RaidValues
            {
                baseChance = original.baseChance,
                minRefireDays = original.minRefireDays,
                tags = Copy(original.tags),
                refireCheckTags = Copy(original.refireCheckTags)
            };

            if (rarer && Table.TryGetValue(defName, out Rarer values))
            {
                wanted.baseChance = values.chance;
                wanted.minRefireDays = values.wait;
                wanted.tags = WithSharedTag(wanted.tags);
                wanted.refireCheckTags = WithSharedTag(wanted.refireCheckTags);
            }

            return wanted;
        }

        private static List<string> Copy(List<string> list) => list == null ? null : new List<string>(list);

        private static List<string> WithSharedTag(List<string> list)
        {
            list = list ?? new List<string>();
            if (!list.Contains(SharedTag))
            {
                list.Add(SharedTag);
            }

            return list;
        }
    }
}
