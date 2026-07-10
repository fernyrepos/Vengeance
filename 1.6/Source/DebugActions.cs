using System.Linq;
using LudeonTK;
using RimWorld;
using RimWorld.Planet;
using Verse;
using Verse.AI.Group;

namespace Vengeance
{
    public static class DebugActions
    {
        [DebugAction("Vengeance", "Force trigger vengeance", false, false, actionType = DebugActionType.ToolMapForPawns, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        public static void ForceTriggerVengeance(Pawn p)
        {
            if (!p.RaceProps.Humanlike || !p.HostileTo(Faction.OfPlayer))
            {
                Log.Message(p + " is not a hostile humanlike pawn");
                return;
            }
            var lord = p.GetLord();
            if (lord == null)
            {
                Log.Message(p + " has no lord");
                return;
            }
            if (!State.activeVengeanceLords.Contains(lord))
            {
                State.activeVengeanceLords.Add(lord);
            }
            State.TriggerVengeance(lord);
            Log.Message("Forced vengeance trigger on lord of " + p);
        }

        [DebugAction("Vengeance", "Make vengeance pawn", false, false, actionType = DebugActionType.ToolMapForPawns, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        public static void MakeVengeancePawn(Pawn p)
        {
            if (!p.RaceProps.Humanlike)
            {
                Log.Message(p + " is not humanlike");
                return;
            }
            var data = p.GetVengeanceData();
            data.vengeanceCount = 1;
            data.isFleeingVengeance = false;
            if (!State.vengeancePawns.Contains(p))
            {
                State.vengeancePawns.Add(p);
            }
            if (p.Spawned)
            {
                p.GetLord()?.RemovePawn(p);
                p.DeSpawn();
                Find.WorldPawns.PassToWorld(p);
            }
            Log.Message(p + " is now a stored vengeance pawn (vengeanceCount=1)");
        }

        [DebugAction("Vengeance", "Show vengeance status", false, false, actionType = DebugActionType.ToolMapForPawns, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        public static void ShowVengeanceStatus(Pawn p)
        {
            if (!p.RaceProps.Humanlike)
            {
                return;
            }
            var data = p.GetVengeanceData();
            Log.Message(p + ": vengeanceCount=" + data.vengeanceCount + ", isFleeingVengeance=" + data.isFleeingVengeance + ", inVengeanceList=" + State.vengeancePawns.Contains(p) + ", isWorldPawn=" + p.IsWorldPawn() + ", hasRageHediff=" + p.health.hediffSet.HasHediff(DefsOf.Vengeance_VengefulRage));
        }

        [DebugAction("Vengeance", "Force return raid", false, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        public static void ForceReturnRaid()
        {
            if (!State.vengeancePawns.Any())
            {
                Log.Message("No stored vengeance pawns");
                return;
            }
            var pawn = State.vengeancePawns.First();
            var faction = pawn.Faction;
            if (faction == null || !faction.HostileTo(Faction.OfPlayer))
            {
                Log.Message("Vengeance pawn has no hostile faction");
                return;
            }
            var parms = StorytellerUtility.DefaultParmsNow(IncidentCategoryDefOf.ThreatBig, Find.CurrentMap);
            parms.faction = faction;
            parms.raidStrategy = RaidStrategyDefOf.ImmediateAttack;
            parms.raidArrivalMode = PawnsArrivalModeDefOf.EdgeWalkIn;
            parms.points = StorytellerUtility.DefaultThreatPointsNow(Find.CurrentMap);
            parms.target = Find.CurrentMap;
            State.generatingRaid = true;
            var incident = IncidentDefOf.RaidEnemy;
            if (incident.Worker.TryExecute(parms))
            {
                Log.Message("Forced return raid with vengeance pawn " + pawn);
            }
            else
            {
                State.generatingRaid = false;
                Log.Message("Failed to execute return raid");
            }
        }

        [DebugAction("Vengeance", "List all vengeance pawns", false, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        public static void ListVengeancePawns()
        {
            if (!State.vengeancePawns.Any())
            {
                Log.Message("No stored vengeance pawns");
                return;
            }
            foreach (var p in State.vengeancePawns)
            {
                var data = p.GetVengeanceData();
                Log.Message("  " + p + " (faction=" + p.Faction + ", count=" + data.vengeanceCount + ", fleeing=" + data.isFleeingVengeance + ", worldPawn=" + p.IsWorldPawn() + ")");
            }
        }

        [DebugAction("Vengeance", "Clear all vengeance state", false, false, actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        public static void ClearVengeanceState()
        {
            foreach (var p in State.vengeancePawns.ToList())
            {
                var data = p.GetVengeanceData();
                data.vengeanceCount = 0;
                data.isFleeingVengeance = false;
                var hediff = p.health.hediffSet.GetFirstHediffOfDef(DefsOf.Vengeance_VengefulRage);
                if (hediff != null)
                {
                    p.health.RemoveHediff(hediff);
                }
            }
            State.vengeancePawns.Clear();
            State.activeVengeanceLords.Clear();
            State.triggeredLords.Clear();
            Log.Message("Cleared all vengeance state");
        }
    }
}
