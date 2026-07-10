using HarmonyLib;
using RimWorld;
using Verse;

namespace Vengeance
{
    [HarmonyPatch(typeof(Pawn_GuestTracker), "CapturedBy")]
    public static class Pawn_GuestTracker_CapturedBy_Patch
    {
        public static void Postfix(Pawn ___pawn)
        {
            var data = ___pawn.GetVengeanceData();
            if (data.vengeanceCount > 0)
            {
                State.RemoveVengeancePawn(___pawn);
                data.isFleeingVengeance = false;
                data.vengeanceCount = 0;
                var hediff = ___pawn.health.hediffSet.GetFirstHediffOfDef(DefsOf.Vengeance_VengefulRage);
                if (hediff != null)
                {
                    ___pawn.health.RemoveHediff(hediff);
                }
            }
        }
    }
}
