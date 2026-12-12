//v1.1.0
using System.Collections.Generic;
using XRL.World;
using XRL.World.Anatomy;
using XRL.World.Effects;

namespace SubterraneanSites
{
    internal static class SubterraneanSitesFungusCompat
    {
        public static bool ChooseLimbForInfection(
            GameObject actor,
            List<BodyPart> parts,
            string fungusName,
            out BodyPart target,
            out string name
        )
        {
            return FungalSporeInfection.ChooseLimbForInfection(
                actor,
                fungusName,
                out target,
                out name,
                IgnoreBodyPartCategory: false,
                Parts: parts
            );
        }
    }

    [System.AttributeUsage(System.AttributeTargets.Field)]
    internal sealed class SubterraneanSitesFungusCopyAttribute :
        XRL.Formatting.CopyAttribute
    {
        public SubterraneanSitesFungusCopyAttribute()
            : base(XRL.Formatting.CopyType.Populate)
        {
        }
    }
}