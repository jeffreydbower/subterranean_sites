using System;
using System.Collections.Generic;
using System.Text;
using XRL.UI;
using XRL.Wish;
using XRL.World.Parts;

namespace SubterraneanSites
{
    [HasWishCommand]
    public static class SubterraneanSitesLiquidAudit
    {
        [WishCommand("subsites:liquidaudit", null)]
        public static void Audit()
        {
            string[] tags =
            {
                "FungalCureIngredient",
                "GlotrotCureIngredient",
                "GlotrotCureBaseIngredient",
                "IronshankCureIngredient",
                "MonochromeCureIngredient"
            };

            StringBuilder report = new StringBuilder();
            report.AppendLine("Subterranean Sites Liquid Audit");
            report.AppendLine();

            int failures = 0;

            foreach (string tag in tags)
            {
                List<string> liquids = new List<string>();

                LiquidVolume.AddLiquidsWithProperty(
                    liquids, tag
                );

                report.AppendLine(
                    tag + ": " + liquids.Count
                );

                foreach (string id in liquids)
                {
                    if (id.StartsWith(
                        "SubterraneanSites",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        report.AppendLine("FAIL: " + id);
                        failures++;
                    }
                }
            }

            report.AppendLine();
            report.AppendLine(
                "EP cure candidates: " + failures
            );

            UnityEngine.Debug.Log(report.ToString());
            Popup.Show(report.ToString());
        }
    }
}