//v1.1.0
using System;
using System.Collections.Generic;
using System.Text;
using Genkit;
using XRL;
using XRL.Rules;
using XRL.World;
using XRL.World.Parts;
using XRL.World.ZoneBuilders.Utility;
using XRL.Core;
using XRL.UI;

namespace XRL.Liquids
{
    [IsLiquid]
    [Serializable]
    public class SubterraneanSitesFireAsphalt : LiquidAsphalt
    {
        public const string LiquidID = global::SubterraneanSites.SubterraneanSitesLiquidIds.FireAsphalt;

        public SubterraneanSitesFireAsphalt()
            : base()
        {
            // LiquidAsphalt's constructor creates ordinary asphalt,
            // whose BaseLiquid temperature otherwise remains the
            // default 25 degrees.
            //
            // Give this subclass its own liquid ID so vanilla asphalt
            // is completely untouched.
            ((BaseLiquid)this).ID = LiquidID;

            // Fire EP ambient temperature.
            Temperature = 200;
        }

        public override bool Drank(
            LiquidVolume Liquid,
            int Volume,
            GameObject Target,
            StringBuilder Message,
            ref bool ExitInterface)
        {
            Message.Compound("{{K|It burns!}}");
            Target.TemperatureChange(500, Target);

            // Vanilla LiquidAsphalt hard-codes "asphalt" here.
            // Our custom liquid has a different ID, so reproduce the
            // vanilla behavior using our own liquid ID.
            Damage damage = new Damage(
                Stat.Roll(
                    (Liquid.Proportion(LiquidID) / 100 + 1).ToString() + "d6"
                )
            );

            Event E = Event.New("TakeDamage");
            E.AddParameter("Damage", damage);
            E.AddParameter("Owner", Liquid);
            E.AddParameter("Attacker", Liquid);
            E.AddParameter("Message", "from {{K|drinking asphalt}}!");

            Target.FireEvent(E);

            ExitInterface = true;
            return true;
        }
    }


    [IsLiquid]
    [Serializable]
    public class SubterraneanSitesFireOil : LiquidOil
    {
        public const string LiquidID = global::SubterraneanSites.SubterraneanSitesLiquidIds.FireOil;

        public SubterraneanSitesFireOil()
            : base()
        {
            // Give this subclass its own liquid ID.
            ((BaseLiquid)this).ID = LiquidID;

            //Fire EP ambient temperature.
            Temperature = 200;
        }
    }

    /// <summary>
    /// Cold-EP convalessence.
    ///
    /// The liquid keeps the vanilla convalessence implementation but has its
    /// own registry ID so the Cold theme can give it the same intrinsic
    /// temperature as the dimension without changing vanilla convalessence.
    ///
    /// First test target: -85T. The inherited freeze threshold remains vanilla.
    /// </summary>
    [IsLiquid]
    [Serializable]
    public class SubterraneanSitesColdConvalessence : LiquidConvalessence
    {
        public const string LiquidID =
            global::SubterraneanSites.SubterraneanSitesLiquidIds.ColdConvalessence;

        public SubterraneanSitesColdConvalessence()
            : base()
        {
            ((BaseLiquid)this).ID = LiquidID;
            Temperature = -85;
        }
    }
}