using XRL;
using XRL.Rules;

namespace SubterraneanSites
{
    internal static class SubterraneanSitesFactionCompat
    {
        public static int RollPartySize(string faction)
        {
            PopulationInfo population =
                PopulationManager.ResolvePopulation(
                    "FactionEncounterNumber"
                );

            PopulationGroup group;

            if (!population.GroupLookup.TryGetValue(
                faction,
                out group))
            {
                group = population.GroupLookup["*Default"];
            }

            return Stat.RollCached(group.Number);
        }
    }
}