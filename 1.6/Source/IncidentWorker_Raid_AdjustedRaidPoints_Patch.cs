using HarmonyLib;
using RimWorld;

namespace Vengeance
{
    [HarmonyPatch(typeof(IncidentWorker_Raid), "AdjustedRaidPoints")]
    public static class IncidentWorker_Raid_AdjustedRaidPoints_Patch
    {
        public static void Postfix(ref float __result, Faction faction)
        {
            if (faction.GetVengeancePawn() != null)
            {
                __result *= 1.5f;
            }
        }
    }
}
