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
                new InventoryAction
                {
                    Name = "Pluck",
                    Display = "pluck",
                    Command = command,
                    Key = 'p',
                    FireOnActor = false,
                    Default = 50,
                    AsMinEvent = true
                }
            );
        }

        public static void ShowPluckMessage(
            GameObject actor,
            GameObject polyp
        )
        {
            IComponent<GameObject>._T(
                "SubterraneanSites Static Polyp Pluck Message",
                "=subject.Does:pluck= =object.a.name:withTitles= free and =subject.verb:toss= it aside."
            )
            .SetSubject(actor)
            .SetObject(polyp)
            .EmitMessage();
        }

        public static void ShowRevealMessage(
            GameObject actor,
            GameObject revealed
        )
        {
            IComponent<GameObject>._T(
                "SubterraneanSites Static Polyp Reveal Message",
                "=subject.Does:reveal= =object.a.name=."
            )
            .SetSubject(actor)
            .SetObject(revealed)
            .EmitMessage(
                UsePopup: actor.IsPlayer(),
                ColorAsGoodFor: actor
            );
        }
    }
}