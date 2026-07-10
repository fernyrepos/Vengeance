using HarmonyLib;
using RimWorld;
using Verse;

namespace Vengeance
{
    [HarmonyPatch(typeof(IncidentWorker_RaidEnemy), "GetLetterLabel")]
    public static class IncidentWorker_Raid_GetLetterLabel_Patch
    {
        public static bool Prefix(IncidentParms parms, ref string __result)
        {
            if (!State.activeRaidParms.TryGetValue(parms, out var pawn) || pawn == null) return true;
            var index = pawn.GetVengeanceData().vengeanceCount;
            __result = $"Vengeance_Returns{index}".Translate(pawn.LabelShort);
            return false;
        }
    }
}
