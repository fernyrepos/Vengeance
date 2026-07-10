using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Vengeance
{
    [HarmonyPatch(typeof(IncidentWorker_Raid), "TryGenerateRaidInfo")]
    public static class IncidentWorker_Raid_TryGenerateRaidInfo_Patch
    {
        public static void Prefix(out bool __state)
        {
            __state = State.generatingRaid;
            State.generatingRaid = true;
        }

        public static void Postfix(IncidentParms parms, ref List<Pawn> pawns, bool __result, bool __state)
        {
            State.generatingRaid = __state;
            if (__result)
            {
                var pawn = pawns.FirstOrDefault(p => p.GetVengeanceData().vengeanceCount > 0);
                if (pawn != null)
                {
                    State.activeRaidParms.Remove(parms);
                    State.activeRaidParms.Add(parms, pawn);
                }
            }
        }
    }
}
