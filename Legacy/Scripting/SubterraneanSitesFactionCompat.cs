using XRL;
using XRL.Rules;

namespace SubterraneanSites
{
    internal static class SubterraneanSitesFactionCompat
    {
        public static int RollPartySize(string faction)
        {
            string numberText;

            if (!Data.TryGetText(
                "FactionEncounterNumber_" + faction,
                out numberText))
            {
                numberText = Data.GetText(
                    "FactionEncounterNumber_*Default"
                );
            }

            return Stat.RollCached(numberText);
        }
    }
}