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
            if (State.vengeancePawns.Contains(___pawn))
            {
                State.RemoveVengeancePawn(___pawn);
                ___pawn.GetVengeanceData().isFleeingVengeance = false;
                ___pawn.GetVengeanceData().vengeanceCount = 0;
                var hediff = ___pawn.health.hediffSet.GetFirstHediffOfDef(DefsOf.Vengeance_VengefulRage);
                if (hediff != null)
                {
                    ___pawn.health.RemoveHediff(hediff);
                }
            }
        }
    }
}
