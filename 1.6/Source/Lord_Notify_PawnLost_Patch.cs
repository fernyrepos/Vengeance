using System;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI.Group;

namespace Vengeance
{
    [HarmonyPatch(typeof(Lord), "Notify_PawnLost", new Type[] { typeof(Pawn), typeof(PawnLostCondition), typeof(DamageInfo?) })]
    public static class Lord_Notify_PawnLost_Patch
    {
        public static void Postfix(Lord __instance)
        {
            if (__instance.faction.HostileTo(Faction.OfPlayer))
            {
                if (State.activeVengeanceLords.Contains(__instance))
                {
                    var lostFraction = (float)__instance.numPawnsLostViolently / __instance.numPawnsEverGained;
                    if (lostFraction >= 0.6f) State.TriggerVengeance(__instance);
                }
            }
        }
    }
}
