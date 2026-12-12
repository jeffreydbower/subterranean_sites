using XRL.World;

namespace SubterraneanSites
{
    internal static class SubterraneanSitesStaticCompat
    {
        public static void AddPluckAction(
            GetInventoryActionsEvent E,
            string command
        )
        {
            E.AddAction(
                "Pluck",
                "pluck",
                command,
                null,
                'p',
                FireOnActor: false,
                Default: 50
            );
        }

        public static void ShowPluckMessage(
            GameObject actor,
            GameObject polyp
        )
        {
            IComponent<GameObject>.XDidY(
                actor,
                "pluck",
                polyp.an() +
                " free and " +
                actor.GetVerb("toss") +
                " it aside"
            );
        }

        public static void ShowRevealMessage(
            GameObject actor,
            GameObject revealed
        )
        {
            IComponent<GameObject>.XDidYToZ(
                actor,
                "reveal",
                revealed,
                ColorAsGoodFor: actor,
                IndefiniteObject: true,
                UsePopup: actor.IsPlayer()
            );
        }
    }
}