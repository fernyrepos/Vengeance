using HarmonyLib;
using Verse;

namespace Vengeance
{
    [HarmonyPatch(typeof(Pawn), "ExposeData")]
    public static class Pawn_ExposeData_Patch
    {
        public static void Postfix(Pawn __instance)
        {
            if (__instance.RaceProps.Humanlike)
            {
                __instance.GetVengeanceData().ExposeData();
            }
        }
    }
}
