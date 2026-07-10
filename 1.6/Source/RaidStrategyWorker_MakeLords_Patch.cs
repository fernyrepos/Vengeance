using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI.Group;

namespace Vengeance
{
    [HarmonyPatch(typeof(RaidStrategyWorker), "MakeLords")]
    public static class RaidStrategyWorker_MakeLords_Patch
    {
        public static void Postfix(IncidentParms parms, List<Pawn> pawns)
        {
            if (parms.faction.HostileTo(Faction.OfPlayer))
            {
                var hasReturning = pawns.Any(p => p.GetVengeanceData().vengeanceCount > 0);
                if (!hasReturning && !Rand.Chance(VengeanceMod.settings.revengeChance))
                {
                    return;
                }
                if (hasReturning && !VengeanceMod.settings.repeatedVengeance)
                {
                    return;
                }
                foreach (var pawn in pawns)
                {
                    var lord = pawn.GetLord();
                    if (lord != null && !State.activeVengeanceLords.Contains(lord))
                    {
                        State.activeVengeanceLords.Add(lord);
                        foreach (var trans in lord.Graph.transitions)
                        {
                            foreach (var trigger in trans.triggers)
                            {
                                if (trigger is Trigger_FractionPawnsLost frac && frac.fraction < 0.65f)
                                {
                                    frac.fraction = 0.65f;
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}
