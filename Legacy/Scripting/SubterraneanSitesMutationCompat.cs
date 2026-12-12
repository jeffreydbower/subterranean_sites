//v1.1.0
using XRL;
using XRL.World;
using XRL.World.Parts;
using XRL.World.Parts.Mutation;

namespace SubterraneanSites
{
    internal static class SubterraneanSitesMutationCompat
    {
        public static BaseMutation Create(string mutationClass)
        {
            return BaseMutation.Create(mutationClass);
        }

        public static void AddMutation(
            Mutations mutations,
            string mutationClass,
            int level)
        {
            mutations.AddMutation(mutationClass, level);
        }

        public static bool IsRandomPurchaseCompatible(
            GameObject creature,
            Mutations mutations,
            MutationEntry candidate
        )
        {
            foreach (BaseMutation owned in mutations.MutationList)
            {
                if (owned == null)
                    continue;

                MutationEntry existing = owned.GetMutationEntry();

                if (existing == null)
                    continue;

                // Extradimensional creatures are not restricted
                // by Esper or Chimera mutation eligibility.
                if (
                    existing.Class == "Esper" ||
                    existing.Class == "Chimera"
                )
                {
                    continue;
                }

                if (!candidate.OkWith(existing, CheckOther: true))
                {
                    return false;
                }
            }

            return true;
        }

    }
}