using UnityEngine;
using Verse;

namespace Vengeance
{
    public class VengeanceSettings : ModSettings
    {
        public float revengeChance = 0.07f;
        public bool repeatedVengeance = true;
        public int maxVengeancePawns = 1;

        public override void ExposeData()
        {
            Scribe_Values.Look(ref revengeChance, "revengeChance", 0.07f);
            Scribe_Values.Look(ref repeatedVengeance, "repeatedVengeance", true);
            Scribe_Values.Look(ref maxVengeancePawns, "maxVengeancePawns", 1);
            base.ExposeData();
        }

        public void DoSettingsWindowContents(Rect inRect)
        {
            var listing = new Listing_Standard();
            listing.Begin(inRect);

            listing.Label("Vengeance_Chance".Translate(revengeChance.ToStringPercent()));
            revengeChance = listing.Slider(revengeChance, 0f, 1f);

            listing.CheckboxLabeled("Vengeance_Repeated".Translate(), ref repeatedVengeance);

            listing.Label("Vengeance_Max".Translate(maxVengeancePawns));
            maxVengeancePawns = (int)listing.Slider(maxVengeancePawns, 1, 10);

            listing.End();
        }
    }
}
