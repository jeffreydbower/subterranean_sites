//v1.1.0
using System;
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
            MutationEntry entry;

            if (!MutationFactory.TryGetFirstMutationEntryByClass(
                mutationClass,
                out entry))
            {
                return null;
            }

            return BaseMutation.Create(entry);
        }

        public static void AddMutation(
            Mutations mutations,
            string mutationClass,
            int level)
        {
            MutationEntry entry;

            if (!MutationFactory.TryGetFirstMutationEntryByClass(
                mutationClass,
                out entry))
            {
                throw new InvalidOperationException(
                    "Unknown mutation class: " + mutationClass
                );
            }

            mutations.AddMutation(entry, level);
        }

        public static bool IsRandomPurchaseCompatible(
            GameObject creature,
            Mutations mutations,
            MutationEntry candidate
        )
        {
            // Preserve the actual mechanical dependency of
            // Prehensile Tail on the Tail mutation.
            if (candidate.Class == "PrehensileTail")
            {
                Tail tail = creature.GetPart<Tail>();

                if (
                    tail == null ||
                    tail.BodyPart == null ||
                    tail.BaseLevel + tail.InherentLevel < 2
                )
                {
                    return false;
                }
            }

            foreach (BaseMutation owned in mutations.MutationList)
            {
                if (owned == null)
                    continue;

                MutationEntry existing = owned.Entry;

                if (existing == null)
                    continue;

                if (
                    existing.Class == "Esper" ||
                    existing.Class == "Chimera"
                )
                {
                    continue;
                }

                // Respect explicit mutation-to-mutation exclusions
                // without evaluating creature eligibility.
                if (
                    candidate.Exclusions.Contains(existing) ||
                    existing.Exclusions.Contains(candidate) ||
                    (
                        existing.Category != null &&
                        candidate.Exclusions.Contains(existing.Category)
                    ) ||
                    (
                        candidate.Category != null &&
                        existing.Exclusions.Contains(candidate.Category)
                    )
                )
                {
                    return false;
                }
            }

            return true;
        }
    }
}