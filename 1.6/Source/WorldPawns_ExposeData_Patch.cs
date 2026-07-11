using HarmonyLib;
using RimWorld.Planet;

namespace Vengeance
{
    [HarmonyPatch(typeof(WorldPawns), nameof(WorldPawns.ExposeData))]
    public static class WorldPawns_ExposeData_Patch
    {
        public static void Postfix()
        {
            State.ExposeData();
        }
    }
}
