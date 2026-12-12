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
                parts,
                fungusName,
                out target,
                out name
            );
        }
    }

    [System.AttributeUsage(System.AttributeTargets.Field)]
    internal sealed class SubterraneanSitesFungusCopyAttribute :
        System.Attribute
    {
    }
}

namespace XRL.World.Effects
{
    public partial class SubterraneanSitesEPFungusAttunementEffect
    {
        public override Effect DeepCopy(GameObject Parent)
        {
            var copy =
                (SubterraneanSitesEPFungusAttunementEffect)
                base.DeepCopy(Parent);

            copy.TemporaryInfectionObject = null;

            return copy;
        }
    }
}