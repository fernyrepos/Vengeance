using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Vengeance
{
    [HarmonyPatch(typeof(PawnGroupMakerUtility), "GeneratePawns")]
    public static class PawnGroupMakerUtility_GeneratePawns_Patch
    {
        public static IEnumerable<Pawn> Postfix(IEnumerable<Pawn> __result, PawnGroupMakerParms parms)
        {
            var yieldedAny = false;
            foreach (var p in __result) { yieldedAny = true; yield return p; }
            if (yieldedAny && parms.groupKind == PawnGroupKindDefOf.Combat && State.generatingRaid)
            {
                var pawn = parms.faction.GetVengeancePawn();
                if (pawn != null)
                {
                    State.RemoveVengeancePawn(pawn);
                    Find.WorldPawns.RemovePawn(pawn);
                    pawn.GetVengeanceData().isFleeingVengeance = false;
                    if (!pawn.health.hediffSet.HasHediff(DefsOf.Vengeance_VengefulRage))
                    {
                        pawn.health.AddHediff(DefsOf.Vengeance_VengefulRage);
                    }
                    yield return pawn;
                }
            }
        }
    }
}
