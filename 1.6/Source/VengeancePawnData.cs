using Verse;

namespace Vengeance
{
    public class VengeancePawnData : IExposable
    {
        public int vengeanceCount;
        public bool isFleeingVengeance;

        public void ExposeData()
        {
            Scribe_Values.Look(ref vengeanceCount, "vengeanceCount", 0);
            Scribe_Values.Look(ref isFleeingVengeance, "isFleeingVengeance", false);
        }
    }
}
