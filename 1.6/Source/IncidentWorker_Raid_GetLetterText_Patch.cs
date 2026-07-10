using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Vengeance
{
    [HarmonyPatch(typeof(IncidentWorker_RaidEnemy), "GetLetterText")]
    public static class IncidentWorker_Raid_GetLetterText_Patch
    {
        public static bool Prefix(IncidentParms parms, List<Pawn> pawns, ref string __result)
        {
            if (!State.activeRaidParms.TryGetValue(parms, out var pawn) || pawn == null) return true;
            var index = pawn.GetVengeanceData().vengeanceCount;
            __result = $"Vengeance_ReturnsDesc{index}".Translate(pawn.Named("PAWN"));
            return false;
        }
    }
}
