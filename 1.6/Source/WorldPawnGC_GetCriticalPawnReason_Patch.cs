using HarmonyLib;
using RimWorld.Planet;
using Verse;

namespace Vengeance
{
    [HarmonyPatch(typeof(WorldPawnGC), "GetCriticalPawnReason")]
    public static class WorldPawnGC_GetCriticalPawnReason_Patch
    {
        public static void Postfix(Pawn pawn, ref string __result)
        {
            if (__result == null)
            {
                if (State.vengeancePawns.Contains(pawn))
                {
                    __result = "Vengeance";
                }
            }
        }
    }
}
