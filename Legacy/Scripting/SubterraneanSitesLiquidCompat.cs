using System;
using System.Collections.Generic;

namespace SubterraneanSites
{
    internal static class SubterraneanSitesLiquidCompat
    {
        public static List<Type> RandomEffects
        {
            get
            {
                return XRL.Liquids.LiquidWarmStatic.RandomEffects;
            }
        }
    }
}